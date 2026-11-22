Shader "Hidden/UmaViewer/BgColor2BindingTest"
{
    Properties
    {
        _MulColor0 ("First", Color) = (1,1,1,1)
        _MulColor1 ("Second", Color) = (1,1,1,1)
        _ColorPower ("Power", Float) = 1
        _RandomValue ("Random", Float) = 0
        _Sentinel ("Unrelated", Float) = 0
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _MulColor0, _MulColor1;
            float _ColorPower;
            float4 vert(float4 vertex : POSITION) : SV_POSITION { return UnityObjectToClipPos(vertex); }
            float4 frag() : SV_Target { return (_MulColor0 + _MulColor1) * _ColorPower; }
            ENDCG
        }
    }
}
