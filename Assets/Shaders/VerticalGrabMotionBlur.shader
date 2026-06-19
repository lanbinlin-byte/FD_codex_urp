Shader "FlightDreamer/UI/VerticalGrabMotionBlur"
{
    Properties
    {
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _BlurStrength ("Blur Strength", Range(0, 0.05)) = 0.014
        _SampleCount ("Sample Count", Range(1, 16)) = 8
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        GrabPass
        {
            "_FlightVerticalBlurGrab"
        }

        Pass
        {
            ZWrite Off
            ZTest [unity_GUIZTestMode]
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _FlightVerticalBlurGrab;
            fixed4 _Color;
            float _BlurStrength;
            float _SampleCount;

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 grabPos : TEXCOORD0;
                fixed4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.grabPos = ComputeGrabScreenPos(o.vertex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                int sampleCount = clamp((int)_SampleCount, 1, 16);
                fixed4 color = fixed4(0, 0, 0, 0);
                float total = 0;

                for (int index = 0; index < 16; index++)
                {
                    if (index >= sampleCount)
                    {
                        break;
                    }

                    float t = sampleCount <= 1 ? 0 : index / (sampleCount - 1.0);
                    float4 samplePos = i.grabPos;
                    samplePos.y += -_BlurStrength * t * samplePos.w;
                    color += tex2Dproj(_FlightVerticalBlurGrab, UNITY_PROJ_COORD(samplePos));
                    total += 1;
                }

                color /= max(total, 1);
                color.rgb *= i.color.rgb;
                color.a *= i.color.a;
                return color;
            }
            ENDCG
        }
    }
}
