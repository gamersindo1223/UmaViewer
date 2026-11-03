Shader "Hidden/UmaViewer/Tests/UVScrollLight"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _MulColor0 ("Color 0", Color) = (1,1,1,1)
        _MulColor1 ("Color 1", Color) = (1,1,1,1)
        _ColorPower ("Power", Float) = 1
        _ColorPowerMultiply ("Authored multiplier", Float) = 0.625
        _UVScrollX ("Speed X", Float) = 0
        _UVScrollY ("Speed Y", Float) = 0
        _UVScrollOffsetX ("Offset X", Float) = 0
        _UVScrollOffsetY ("Offset Y", Float) = 0
        _AppTime ("Elapsed time", Float) = 0
    }
    SubShader
    {
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 vert(float4 position : POSITION) : SV_POSITION { return UnityObjectToClipPos(position); }
            float4 frag() : SV_Target { return 1; }
            ENDHLSL
        }
    }
}
