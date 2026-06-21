#ifndef FLIGHT_SPINE_SOFT_GLOW_PASS_INCLUDED
#define FLIGHT_SPINE_SOFT_GLOW_PASS_INCLUDED

#include "UnityCG.cginc"
#include "UnityUI.cginc"

sampler2D _MainTex;
float4 _ClipRect;
float _OutlineWidth;
float4 _OutlineColor;
float _GlowIntensity;

struct FlightGlowVertexInput
{
    float4 vertex : POSITION;
    float2 uv : TEXCOORD0;
    float4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct FlightGlowVertexOutput
{
    float4 position : SV_POSITION;
    float2 uv : TEXCOORD0;
    float alpha : COLOR;
    float4 worldPosition : TEXCOORD1;
    UNITY_VERTEX_OUTPUT_STEREO
};

FlightGlowVertexOutput vertFlightGlow(FlightGlowVertexInput input)
{
    FlightGlowVertexOutput output;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
    output.worldPosition = input.vertex;
    output.position = UnityObjectToClipPos(input.vertex);
    float2 pixelOffset = FLIGHT_GLOW_DIRECTION * (_OutlineWidth * FLIGHT_GLOW_RADIUS_SCALE);
    output.position.xy += pixelOffset * (2.0 / _ScreenParams.xy) * output.position.w;
    output.uv = input.uv;
    output.alpha = input.color.a;
    return output;
}

float4 fragFlightGlow(FlightGlowVertexOutput input) : SV_Target
{
    float textureAlpha = tex2D(_MainTex, input.uv).a;
    float alpha = textureAlpha * input.alpha * _OutlineColor.a * FLIGHT_GLOW_ALPHA_SCALE;
    float4 color = float4(_OutlineColor.rgb * alpha * _GlowIntensity, alpha);
    return color * UnityGet2DClipping(input.worldPosition.xy, _ClipRect);
}

#endif
