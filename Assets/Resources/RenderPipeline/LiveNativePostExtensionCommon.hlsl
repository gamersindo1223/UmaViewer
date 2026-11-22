// Logical viewport/semantic transport only; all extension arithmetic is in native-derived family source.
// Native DXBC shader model 4.0, October bundle SHA256
// 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
#ifndef UMAVIEWER_LIVE_NATIVE_POST_EXTENSION_SOURCE_COMMON_INCLUDED
#define UMAVIEWER_LIVE_NATIVE_POST_EXTENSION_SOURCE_COMMON_INCLUDED
// Do not include Core.hlsl: its SAMPLE_TEXTURE2D_BIAS macro adds _GlobalMipBias
// a second time. Direct .Sample/.SampleBias calls below preserve each DXBC operand.
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInput.hlsl"

// Native registers may pack two semantic fields in one register. Transport them by
// semantic, not register number; repacking is undone before the fragment instructions.
struct LiveNativePostExtensionVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 texcoord2 : TEXCOORD2;
    float4 texcoord3 : TEXCOORD3;
    float4 texcoord4 : TEXCOORD4;
    float4 texcoord5 : TEXCOORD5;
    float4 texcoord6 : TEXCOORD6;
    float4 texcoord7 : TEXCOORD7;
    float4 texcoord8 : TEXCOORD8;
    float4 texcoord9 : TEXCOORD9;
    float4 texcoord10 : TEXCOORD10;
    float4 color0 : COLOR0;
};

uint4 LiveNativePostExtensionSelect(uint4 condition, uint4 whenTrue, uint4 whenFalse)
{
    uint4 mask = uint4(condition != 0u) * 0xffffffffu;
    return (whenTrue & mask) | (whenFalse & ~mask);
}
#endif
