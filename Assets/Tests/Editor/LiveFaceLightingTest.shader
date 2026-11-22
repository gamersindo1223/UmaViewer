Shader "Gallop/3D/Chara/ToonFace/FidelityTest"
{
    Properties
    {
        _UseOriginalDirectionalLight ("Original light", Float) = 0
        _OriginalDirectionalLightDir ("Direction", Vector) = (0,0,1,0)
        _CheekPretenseThreshold ("Cheek", Float) = 0
        _NosePretenseThreshold ("Nose", Float) = 0
        _NoseVisibility ("Nose visibility", Float) = 0
        _CylinderBlend ("Cylinder", Float) = 0
        _HairNormalBlend ("Hair normal", Float) = 0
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
            float4 frag() : SV_Target { return float4(1,1,1,1); }
            ENDHLSL
        }
    }
}
