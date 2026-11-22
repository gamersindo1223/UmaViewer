Shader "Hidden/UmaViewer/Tests/LiveStageRuntimeProperties"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _MulColor0 ("Raw color", Color) = (1,1,1,1)
        _ColorPower ("Power", Float) = 1
        _AmbientColor ("Ambient", Vector) = (1,1,1,1)
        _BlinkLightColor ("Blink", Color) = (1,1,1,1)
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _MulColor0;
            float _ColorPower;
            float4 vert(float4 position : POSITION) : SV_POSITION { return UnityObjectToClipPos(position); }
            float4 frag() : SV_Target { return _MulColor0 * _ColorPower; }
            ENDCG
        }
    }
}
