Shader "FlightDreamer/UI/FlightAirflow"
{
    Properties
    {
        _Color ("Airflow Color", Color) = (0.72, 0.92, 1, 1)
        _Intensity ("Intensity", Range(0, 1)) = 0.38
        _FlowSpeed ("Flow Speed", Range(0, 12)) = 4
        _LineDensity ("Line Density", Range(2, 20)) = 9
        _CoreWidth ("Core Width", Range(0.02, 0.5)) = 0.18
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
        }

        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Cull Off
        Blend SrcAlpha One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Intensity;
            float _FlowSpeed;
            float _LineDensity;
            float _CoreWidth;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float centeredX = abs(i.uv.x - 0.5);
                float edgeFade = 1 - smoothstep(0.12, 0.5, centeredX);
                float verticalFade = smoothstep(0, 0.12, i.uv.y) * (1 - smoothstep(0.72, 1, i.uv.y));

                float flow = i.uv.y * _LineDensity - _Time.y * _FlowSpeed;
                float streakA = pow(saturate(1 - abs(frac(flow + i.uv.x * 2.7) - 0.5) * 7), 2);
                float streakB = pow(saturate(1 - abs(frac(flow * 0.63 - i.uv.x * 4.1 + 0.31) - 0.5) * 9), 2);
                float sideLines = (streakA + streakB * 0.65) * edgeFade;

                float core = exp(-centeredX * centeredX / max(0.001, _CoreWidth * _CoreWidth));
                core *= 1 - smoothstep(0.25, 1, i.uv.y);

                float alpha = (sideLines * 0.6 + core * 0.7) * verticalFade * _Intensity;
                fixed4 color = _Color * i.color;
                color.rgb *= 0.8 + core * 0.7;
                color.a *= alpha;
                return color;
            }
            ENDCG
        }
    }
}
