// Shared transport only; native EFFECT shading is in the distinct family source files.
// Native DXBC shader model 4.0, October bundle SHA256
// 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
#ifndef UMAVIEWER_LIVE_NATIVE_EFFECT_SOURCE_COMMON_INCLUDED
#define UMAVIEWER_LIVE_NATIVE_EFFECT_SOURCE_COMMON_INCLUDED
// Do not include Core.hlsl: its SAMPLE_TEXTURE2D_BIAS macro adds _GlobalMipBias
// a second time. Direct .Sample/.SampleBias calls below preserve each DXBC operand.
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInput.hlsl"

// Native registers may pack two semantic fields in one register. Transport them by
// semantic, not register number; repacking is undone before the fragment instructions.

uint4 LiveNativeEffectSelect(uint4 condition, uint4 whenTrue, uint4 whenFalse)
{
    uint4 mask = uint4(condition != 0u) * 0xffffffffu;
    return (whenTrue & mask) | (whenFalse & ~mask);
}
uint4 LiveNativeEffectUbfe(uint4 width, uint4 offset, uint4 value)
{
    width &= 31u; offset &= 31u;
    return (value >> offset) & ((1u << width) - 1u);
}
#if defined(INSTANCING_ON) || defined(PROCEDURAL_INSTANCING_ON)
CBUFFER_START(UnityDrawCallInfo)
int unity_BaseInstanceID;
int unity_InstanceCount;
CBUFFER_END
#endif
#if defined(PROCEDURAL_INSTANCING_ON)
// Unity particle instance data: native DXBC stride56, matrix12 floats + uint color + frame.
struct LiveNativeEffectParticleData { float3x4 transform; uint color; float animFrame; };
StructuredBuffer<LiveNativeEffectParticleData> unity_ParticleInstanceData;
uint LiveNativeEffectParticleWord(LiveNativeEffectParticleData value, uint word)
{
    if (word < 12u) return asuint(value.transform[word % 3u][word / 3u]);
    if (word == 12u) return value.color;
    return asuint(value.animFrame);
}
uint4 LiveNativeEffectLoadParticle(uint index, uint byteOffset)
{
    LiveNativeEffectParticleData value = unity_ParticleInstanceData[index]; uint word = byteOffset / 4u;
    return uint4(LiveNativeEffectParticleWord(value, word), LiveNativeEffectParticleWord(value, word+1u),
        LiveNativeEffectParticleWord(value, word+2u), LiveNativeEffectParticleWord(value, word+3u));
}
#endif
// ParticleSystemRenderer uses the declared procedural variant. Native instructions above
// already load its transform/color; no second instancing matrix setup is allowed.
void LiveNativeEffectParticleSetup() {}
#endif
