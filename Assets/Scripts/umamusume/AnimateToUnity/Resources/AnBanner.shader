Shader "UmaViewer/AnimateToUnity/Banner"
{
    Properties
    {
        _MainTex ("Native atlas", 2D) = "white" {}
        _MultiplyColor ("Multiply", Color) = (1,1,1,1)
        _ColorOffset ("Offset", Color) = (0,0,0,0)
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination blend", Float) = 10
        _TextMode ("Text alpha only", Float) = 0
        _ColorMask ("Color mask", Float) = 15
        _StencilAlphaMask ("Native stencil alpha writer", Float) = 0
        _Stencil ("Stencil ID", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil comparison", Float) = 0
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil operation", Float) = 0
        _StencilReadMask ("Stencil read mask", Float) = 255
        _StencilWriteMask ("Stencil write mask", Float) = 255
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest LEqual
        Blend SrcAlpha [_DstBlend], Zero One
        ColorMask [_ColorMask]
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MultiplyColor, _ColorOffset;
            float _TextMode, _StencilAlphaMask;
            float4x4 _TextMatrix;
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            v2f vert(appdata v)
            {
                v2f o;
                float4 vertex = _TextMode != 0 ? mul(_TextMatrix, v.vertex) : v.vertex;
                o.vertex = UnityObjectToClipPos(vertex); o.color = v.color; o.uv = v.uv; return o;
            }
            float4 frag(v2f i) : SV_Target
            {
                // Exact DXBC arithmetic from installed resources.assets, path IDs 341/522/633:
                // Plane_NoTexAlpha_Normal, Plane_NoTexAlpha_Add, Text_Main_Normal.
                // RGB = tex.rgb * multiplier + offset; alpha = tex.a * (multiplier.a + offset.a).
                // Do NOT add offset after alpha sampling or premultiply the normal/additive RGB.
                float4 tex = tex2D(_MainTex, i.uv);
                if (_StencilAlphaMask != 0)
                {
                    // resources.assets path 736, Plane_NoTexAlpha_StencilAlphaMask ps_4_0:
                    // sample; lt tex.a, 0.5; discard_nz. Vertex/multiply/offset alpha is NOT used.
                    // DXBC SHA256 2a4c8c50c6044563d033f22b4b1e5869e97a7933c4a55d3bc2ae6c0837f3a12e.
                    clip(tex.a - 0.5);
                    return tex;
                }
                if (_TextMode != 0) tex.rgb = 1;
                float4 multiplier = i.color * _MultiplyColor;
                return float4(tex.rgb * multiplier.rgb + _ColorOffset.rgb,
                    tex.a * (multiplier.a + _ColorOffset.a));
            }
            ENDCG
        }
    }
}
