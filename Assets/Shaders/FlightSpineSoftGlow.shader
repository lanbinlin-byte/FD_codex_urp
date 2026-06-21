Shader "FlightDreamer/UI/SpineSoftGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [Toggle(_STRAIGHT_ALPHA_INPUT)] _StraightAlphaInput ("Straight Alpha Texture", Int) = 1
        [Toggle(_CANVAS_GROUP_COMPATIBLE)] _CanvasGroupCompatible ("CanvasGroup Compatible", Int) = 0
        _Color ("Tint", Color) = (1,1,1,1)

        [HideInInspector][Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector][Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0

        _OutlineWidth ("Glow Width", Range(0,8)) = 0
        _OutlineColor ("Glow Color", Color) = (1,1,1,0)
        _OutlineReferenceTexWidth ("Reference Texture Width", Int) = 1024
        _ThresholdEnd ("Glow Threshold", Range(0,1)) = 0.2
        _OutlineSmoothness ("Glow Smoothness", Range(0,1)) = 1
        _OutlineOpaqueAlpha ("Opaque Alpha", Range(0,1)) = 1
        _OutlineMipLevel ("Mip Level", Range(0,3)) = 0
        _GlowIntensity ("Glow Intensity", Range(0,3)) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "GlowOuterUp"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(0.0, 1.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 1.0
            #define FLIGHT_GLOW_ALPHA_SCALE 0.17
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowOuterDown"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(0.0, -1.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 1.0
            #define FLIGHT_GLOW_ALPHA_SCALE 0.17
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowOuterLeft"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(-1.0, 0.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 1.0
            #define FLIGHT_GLOW_ALPHA_SCALE 0.17
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowOuterRight"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(1.0, 0.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 1.0
            #define FLIGHT_GLOW_ALPHA_SCALE 0.17
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowOuterUpLeft"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(-0.7071, 0.7071)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.86
            #define FLIGHT_GLOW_ALPHA_SCALE 0.14
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowOuterUpRight"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(0.7071, 0.7071)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.86
            #define FLIGHT_GLOW_ALPHA_SCALE 0.14
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowOuterDownLeft"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(-0.7071, -0.7071)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.86
            #define FLIGHT_GLOW_ALPHA_SCALE 0.14
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowOuterDownRight"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(0.7071, -0.7071)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.86
            #define FLIGHT_GLOW_ALPHA_SCALE 0.14
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowInnerUp"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(0.0, 1.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.48
            #define FLIGHT_GLOW_ALPHA_SCALE 0.28
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowInnerDown"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(0.0, -1.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.48
            #define FLIGHT_GLOW_ALPHA_SCALE 0.28
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowInnerLeft"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(-1.0, 0.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.48
            #define FLIGHT_GLOW_ALPHA_SCALE 0.28
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        Pass
        {
            Name "GlowInnerRight"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertFlightGlow
            #pragma fragment fragFlightGlow
            #define FLIGHT_GLOW_DIRECTION float2(1.0, 0.0)
            #define FLIGHT_GLOW_RADIUS_SCALE 0.48
            #define FLIGHT_GLOW_ALPHA_SCALE 0.28
            #include "FlightSpineSoftGlowPass.cginc"
            ENDCG
        }

        UsePass "Spine/SkeletonGraphic/NORMAL"
    }

    FallBack "Spine/Outline/SkeletonGraphic"
}
