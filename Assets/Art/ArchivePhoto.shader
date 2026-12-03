Shader "BreakingOrFaking/Archive Photo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Photo", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }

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
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "ArchivePhoto"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct Vertex
            {
                float4 position : POSITION;
                fixed4 tint : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varying
            {
                float4 position : SV_POSITION;
                fixed4 tint : COLOR;
                float2 uv : TEXCOORD0;
                float2 localPosition : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _ClipRect;

            Varying vert(Vertex input)
            {
                Varying output;
                output.position = UnityObjectToClipPos(input.position);
                output.tint = input.tint * _Color;
                output.uv = input.uv;
                output.localPosition = input.position.xy;
                return output;
            }

            fixed4 frag(Varying input) : SV_Target
            {
                fixed4 photo = tex2D(_MainTex, input.uv);
                half luminance = dot(photo.rgb, half3(0.2126, 0.7152, 0.0722));
                photo.rgb = lerp(half3(0.045, 0.024, 0.012), half3(1.0, 0.84, 0.64), luminance);
                photo *= input.tint;

                #ifdef UNITY_UI_CLIP_RECT
                photo.a *= UnityGet2DClipping(input.localPosition, _ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(photo.a - 0.001);
                #endif

                return photo;
            }
            ENDCG
        }
    }
}
