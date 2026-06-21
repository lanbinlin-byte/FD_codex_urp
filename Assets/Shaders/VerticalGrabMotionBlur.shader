Shader "FlightDreamer/UI/VerticalGrabMotionBlur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Speed Line Color", Color) = (0.72, 0.92, 1, 1)
        _BlurStrength ("Boost Intensity", Range(0, 0.05)) = 0.014
        _SampleCount ("Streak Density", Range(1, 16)) = 8
        _CenterClearWidth ("Center Clear Width", Range(0.05, 0.45)) = 0.2
        _EdgeDarkness ("Edge Darkness", Range(0, 1)) = 0.3
        _ChromaticShift ("Chromatic Shift", Range(0, 1)) = 0.12
        _FlowSpeed ("Downward Flow Speed", Range(0, 30)) = 16
        _BoostAmount ("Boost Amount", Range(0, 1)) = 0
        _CloudAmount ("Cloud Distortion Amount", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "RenderPipeline"="UniversalPipeline"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Pass
        {
            ZWrite Off
            ZTest [unity_GUIZTestMode]
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            half4 _Color;
            float _BlurStrength;
            float _SampleCount;
            float _CenterClearWidth;
            float _EdgeDarkness;
            float _ChromaticShift;
            float _FlowSpeed;
            float _BoostAmount;
            float _CloudAmount;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            float Hash11(float value)
            {
                return frac(sin(value * 127.1) * 43758.5453);
            }

            float VerticalStreak(float2 uv, float columns, float verticalScale, float timeOffset)
            {
                float column = floor(uv.x * columns);
                float random = Hash11(column + timeOffset * 19.0);
                float localX = frac(uv.x * columns) - 0.5;
                float lineWidth = lerp(0.025, 0.085, random);
                float horizontalLine = 1.0 - smoothstep(lineWidth, lineWidth * 2.0, abs(localX));

                // Upward flight makes the environment streak downward on screen.
                float flow = frac(uv.y * verticalScale + _Time.y * _FlowSpeed * 0.1 + random + timeOffset);
                float streakHead = smoothstep(0.01, 0.08, flow);
                float streakTail = 1.0 - smoothstep(0.18, 0.72, flow);
                float verticalLine = streakHead * streakTail;

                return horizontalLine * verticalLine * step(0.42, random);
            }

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = TransformObjectToHClip(input.vertex.xyz);
                output.uv = input.uv;
                output.color = input.color * _Color;
                return output;
            }

            half4 frag(v2f input) : SV_Target
            {
                float intensity = saturate(_BlurStrength / 0.05);
                float boost = saturate(_BoostAmount);
                float cloud = saturate(_CloudAmount);
                float distanceFromCenter = abs(input.uv.x - 0.5);
                float centerMask = smoothstep(lerp(_CenterClearWidth, _CenterClearWidth * 0.55, boost), 0.5, distanceFromCenter);
                float edgeMask = smoothstep(0.18, 0.5, distanceFromCenter);
                float topBottomFade = smoothstep(0.02, 0.12, input.uv.y)
                    * (1.0 - smoothstep(0.9, 1.0, input.uv.y));
                float density = lerp(28.0, 62.0, saturate((_SampleCount - 1.0) / 15.0)) * lerp(1.0, 1.35, boost);

                float2 tiltedUv = input.uv;
                tiltedUv.x += (input.uv.y - 0.5)
                    * (input.uv.x < 0.5 ? -0.018 : 0.018)
                    * intensity
                    * lerp(1.0, 2.4, boost);

                float streakA = VerticalStreak(tiltedUv, density, 3.2, 0.0);
                float streakB = VerticalStreak(tiltedUv + float2(0.007, 0.0), density * 0.61, 5.1, 2.3);
                float streakC = VerticalStreak(tiltedUv - float2(0.005, 0.0), density * 1.31, 2.4, 4.9);
                float streak = saturate(streakA + streakB * 0.65 + streakC * 0.4);
                streak *= centerMask * topBottomFade * (1.0 - cloud);

                float edgePulse = 0.88 + 0.12 * sin(_Time.y * 10.0 + input.uv.y * 24.0);
                float darkAlpha = edgeMask * _EdgeDarkness * intensity * edgePulse * lerp(0.22, 0.48, boost);
                float baselineVisibility = lerp(0.52, 0.72, edgeMask);
                float streakAlpha = streak * intensity * baselineVisibility * lerp(1.0, 1.65, boost);

                // Broad translucent vertical bands provide a stronger high-speed smear without sampling the UI behind it.
                float broadColumns = lerp(10.0, 16.0, boost);
                float broadSmear = VerticalStreak(tiltedUv + float2(0.017, 0.0), broadColumns, 1.45, 7.2);
                broadSmear *= topBottomFade * smoothstep(0.05, 0.45, distanceFromCenter);
                float broadSmearAlpha = broadSmear * boost * intensity * (1.0 - cloud) * 0.18;

                float chroma = _ChromaticShift * intensity * lerp(0.35, 1.6, boost);
                float colorNoise = Hash11(floor(input.uv.x * density));
                half3 cyan = half3(0.35, 0.86, 1.0);
                half3 magenta = half3(1.0, 0.28, 0.72);
                half3 streakColor = lerp(input.color.rgb, lerp(cyan, magenta, colorNoise), chroma);

                float totalAlpha = saturate((darkAlpha + streakAlpha + broadSmearAlpha) * (1.0 - cloud));
                half3 speedColor = lerp(
                    half3(0.015, 0.025, 0.055),
                    streakColor,
                    saturate((streakAlpha + broadSmearAlpha) * 5.0));
                return half4(speedColor, totalAlpha * input.color.a);
            }
            ENDHLSL
        }
    }
}
