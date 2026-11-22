// URP transport only. All effect arithmetic lives in native-bytecode-derived includes.
#ifndef UMA_LIVE_NATIVE_POST_COMMON
#define UMA_LIVE_NATIVE_POST_COMMON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct NativeVaryings
{
    float4 positionCS : SV_POSITION;
    float4 reg1 : TEXCOORD0;
    float4 reg2 : TEXCOORD1;
    float4 reg3 : TEXCOORD2;
    float4 reg4 : TEXCOORD3;
    float4 reg5 : TEXCOORD4;
    float4 reg6 : TEXCOORD5;
    float4 reg7 : TEXCOORD6;
    float4 reg8 : TEXCOORD7;
};
uint4 NativeSelect(uint4 condition, uint4 yes, uint4 no)
{
    return uint4(condition.x != 0u ? yes.x : no.x, condition.y != 0u ? yes.y : no.y,
        condition.z != 0u ? yes.z : no.z, condition.w != 0u ? yes.w : no.w);
}
#endif
