Shader "Hidden/UmaViewer/Tests/LiveBodyTextures"
{
    Properties
    {
        _MainTex ("Diffuse", 2D) = "white" {}
        _TripleMaskMap ("Base", 2D) = "white" {}
        _OptionMaskMap ("Control", 2D) = "white" {}
        _ToonMap ("Shadow color", 2D) = "white" {}
        _MaskColorTex ("Unrelated area", 2D) = "white" {}
        _MaskColorR1 ("Unrelated palette", Color) = (1,1,1,1)
        _MaskColorR2 ("Palette R2", Color) = (1,1,1,1)
        _MaskColorG1 ("Palette G1", Color) = (1,1,1,1)
        _MaskColorG2 ("Palette G2", Color) = (1,1,1,1)
        _MaskColorB1 ("Palette B1", Color) = (1,1,1,1)
        _MaskColorB2 ("Palette B2", Color) = (1,1,1,1)
        _MaskToonColorR1 ("Toon R1", Color) = (1,1,1,1)
        _MaskToonColorR2 ("Toon R2", Color) = (1,1,1,1)
        _MaskToonColorG1 ("Toon G1", Color) = (1,1,1,1)
        _MaskToonColorG2 ("Toon G2", Color) = (1,1,1,1)
        _MaskToonColorB1 ("Toon B1", Color) = (1,1,1,1)
        _MaskToonColorB2 ("Toon B2", Color) = (1,1,1,1)
        _UseOptionMaskMap ("Use native option", Float) = 0
        _EmissiveTex ("Emissive", 2D) = "black" {}
        _EmissiveColor ("Emissive color", Color) = (1,1,1,1)
        _EmissiveIntensity ("Intensity", Float) = 1
        _EmissiveRimPower ("Rim power", Float) = 1
        _EmissiveRimIntensity ("Rim intensity", Float) = 1
        _IsEmissiveRimCenter ("Rim center", Float) = 0
        _UVEmissiveScroll ("Scroll", Vector) = (0,0,0,0)
        _UVEmissivePower ("Power", Float) = 0
    }
    SubShader
    {
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct V { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 position : POSITION, float2 uv : TEXCOORD0)
            { V o; o.position = UnityObjectToClipPos(position); o.uv = uv; return o; }
            float4 frag(V input) : SV_Target { return tex2D(_MainTex, input.uv); }
            ENDHLSL
        }
    }
}
