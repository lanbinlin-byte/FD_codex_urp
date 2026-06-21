Shader "FlightDreamer/UI/FlightEnergyAdditive"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Intensity ("Intensity", Range(0, 4)) = 1.65
        _InnerFlowSpeed ("Inner Flow Speed", Range(0, 12)) = 4.5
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
        }

        Pass
        {
            ZWrite Off
            ZTest [unity_GUIZTestMode]
            Cull Off
            Blend One One
            ColorMask RGB

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            half4 _Color;
            float _Intensity;
            float _InnerFlowSpeed;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 effectData : TEXCOORD1;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 effectData : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.effectData = input.effectData;
                output.color = input.color;
                return output;
            }

            float Hash11(float value)
            {
                return frac(sin(value * 127.1) * 43758.5453);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float effectType = input.effectData.x;
                float alphaMask = 0.0;
                half3 energyColor = input.color.rgb;

                if (effectType < 0.5)
                {
                    float horizontal = abs(input.uv.x * 2.0 - 1.0);
                    float softEdge = 1.0 - smoothstep(0.54, 1.0, horizontal);
                    float verticalFade = 1.0 - smoothstep(0.42, 1.0, input.uv.y);
                    float coreGlow = pow(saturate(1.0 - horizontal), 2.2);
                    alphaMask = softEdge * verticalFade;

                    float column = floor(input.uv.x * 5.0);
                    float localX = abs(frac(input.uv.x * 5.0) - 0.5);
                    float columnMask = 1.0 - smoothstep(0.14, 0.34, localX);
                    float flow = frac(
                        input.uv.y * 2.6
                        - _Time.y * _InnerFlowSpeed * 0.22
                        + Hash11(column) * 1.7);
                    float flowSegment = smoothstep(0.02, 0.14, flow)
                        * (1.0 - smoothstep(0.5, 0.92, flow));
                    float innerLine = columnMask
                        * flowSegment
                        * input.effectData.y
                        * verticalFade;
                    energyColor += half3(innerLine, innerLine, innerLine) * 0.75;
                    alphaMask += coreGlow * verticalFade * 0.28;
                }
                else if (effectType < 1.5)
                {
                    float horizontal = abs(input.uv.x * 2.0 - 1.0);
                    float taper = pow(saturate(sin(input.uv.y * PI)), 0.58);
                    float lineBody = 1.0 - smoothstep(
                        taper * 0.48 + 0.04,
                        taper + 0.05,
                        horizontal);
                    float endFade = pow(saturate(sin(input.uv.y * PI)), 0.7);
                    alphaMask = lineBody * endFade;
                }
                else
                {
                    float radial = length(input.uv - 0.5) * 2.0;
                    float particleGlow = 1.0 - smoothstep(0.08, 1.0, radial);
                    float particleCore = 1.0 - smoothstep(0.0, 0.25, radial);
                    alphaMask = particleGlow * 0.58 + particleCore;
                }

                half3 energy = energyColor
                    * input.color.a
                    * alphaMask
                    * _Color.rgb
                    * _Color.a
                    * _Intensity;
                return half4(energy, 0);
            }
            ENDHLSL
        }
    }
}
