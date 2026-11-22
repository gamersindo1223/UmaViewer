using System;
using System.IO;
using Gallop.Live;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Small CPU oracles from the pinned bundle's actual DXBC and parameter blobs.
// These are TEST data, not runtime reconstructions or production fallback defaults.
internal static class LiveStageSourceShaderCpuReference
{
    // DefaultShadow parameters-8.bin: AdditionalLights._AdditionalLightsPosition[256];
    // AdditionalLightShadows._AdditionalShadowParams,SliceUvRanges,WorldToShadow,
    // WorldToLight[256], _CustomLightIndices[8]; common MainLightWorldToShadow[5].
    internal const int AdditionalShadowSlots = 256;
    internal const int AdditionalLightSlots = 256;
    internal const int CustomLightSlots = 8;
    internal const int MainShadowSlots = 5;
    internal static float Bits(uint value) => BitConverter.ToSingle(BitConverter.GetBytes(value), 0);

    // LightBlink / LightBlinkSimple / LightBlinkBlend native VS blob1:
    // ge(abs(dot(normalize(camera-worldPosition), input.normal)),0x3a83126f)
    // selects 1; otherwise ge(0x3f000000,_UseNormalCorrection) selects 1/0.
    // Object-space normal is used as-authored; do NOT transform/normalize it here.
    internal static Color Blink(Color texture, Color vertex, Color light, float power, float normalDot, float useNormalCorrection)
    {
        float visible = Mathf.Abs(normalDot) >= Bits(0x3a83126f) || useNormalCorrection <= Bits(0x3f000000) ? 1 : 0;
        return new Color(texture.r * (power * light.r * vertex.r) * visible,
            texture.g * (power * light.g * vertex.g) * visible,
            texture.b * (power * light.b * vertex.b) * visible, texture.a * vertex.a);
    }

    // StageLightBlinkCutoff PS blob3: lt(worldY,_CutoffHeight), discard_nz.
    // Equality survives (not <=); height is world-space interpolated by VS blob1.
    internal static bool CutoffSurvives(float worldY, float cutoffHeight) => !(worldY < cutoffHeight);

    // StageLightBlinkFadeout PS blob3 (cb1[2].xyz = start,end,length):
    // q=(worldY-end)/length-1; q=(start>=worldY)*q+1;
    // q=(end>=worldY)*(-q)+q. No saturate/clamp. Only RGB is multiplied by q.
    internal static float HeightFade(float worldY, float start, float end, float length)
    {
        float factor = (worldY - end) / length - 1;
        factor = (start >= worldY ? 1 : 0) * factor + 1;
        return (end >= worldY ? 1 : 0) * -factor + factor;
    }
    internal static Color FadeRgb(Color value, float factor) => new Color(value.r * factor, value.g * factor, value.b * factor, value.a);

    // DXBC integer ops use bit patterns. Left shift masks its count to five bits;
    // integer comparisons emit all-ones/zero, not float 1/0 in the temporary register.
    internal static uint ShiftLeft(uint value, uint count) => value << (int)(count & 31);
    internal static uint SignedLess(uint left, uint right) => unchecked((int)left) < unchecked((int)right) ? uint.MaxValue : 0;
}

public sealed class LiveStageSourceShaderCpuTests
{
    [Test]
    public void NativeBlinkNormalThresholdAndCorrectionKeepAlphaIndependent()
    {
        var texture = new Color(.23f, .47f, .71f, .61f);
        var vertex = new Color(.79f, .31f, .53f, .43f);
        var light = new Color(.67f, .83f, .37f, .03f);
        float threshold = LiveStageSourceShaderCpuReference.Bits(0x3a83126f);
        var hidden = LiveStageSourceShaderCpuReference.Blink(texture, vertex, light, .73f, 0, 1);
        Assert.That(hidden.r + hidden.g + hidden.b, Is.Zero);
        Assert.That(hidden.a, Is.EqualTo(texture.a * vertex.a));
        var correctedOff = LiveStageSourceShaderCpuReference.Blink(texture, vertex, light, .73f, 0, .5f);
        var front = LiveStageSourceShaderCpuReference.Blink(texture, vertex, light, .73f, threshold, 1);
        var back = LiveStageSourceShaderCpuReference.Blink(texture, vertex, light, .73f, -threshold, 1);
        Assert.That(front, Is.EqualTo(back), "Native abs(dot) is two-sided illumination, not Cull Off.");
        Assert.That(front, Is.EqualTo(correctedOff));
        Assert.That(front.a, Is.EqualTo(texture.a * vertex.a), "Light alpha/power must not change vertex×texture alpha.");
        var shader = LiveStageSourceShaderLibrary.Require("Gallop/3D/Live/Stage/LightBlink");
        string hlsl = File.ReadAllText(Path.ChangeExtension(AssetDatabase.GetAssetPath(shader), ".hlsl"));
        Assert.That(hlsl, Does.Contain("0x3a83126fu"));
        Assert.That(hlsl, Does.Contain("0x3f000000u"));
        Assert.That(hlsl, Does.Contain("ge r0.x, |r0.x|, l(0x3a83126f)"));
    }

    [Test]
    public void NativeCutoffEqualitySurvivesAndFadeDoesNotClampOrModifyAlpha()
    {
        Assert.That(LiveStageSourceShaderCpuReference.CutoffSurvives(.37f, .37f), Is.True);
        Assert.That(LiveStageSourceShaderCpuReference.CutoffSurvives(.36f, .37f), Is.False);
        Assert.That(LiveStageSourceShaderCpuReference.HeightFade(-.41f, .53f, -.41f, .94f), Is.EqualTo(0));
        Assert.That(LiveStageSourceShaderCpuReference.HeightFade(.06f, .53f, -.41f, .94f), Is.EqualTo(.5f).Within(.000001f));
        Assert.That(LiveStageSourceShaderCpuReference.HeightFade(.7f, .53f, -.41f, .94f), Is.EqualTo(1));
        // Authored inconsistent length still uses exact arithmetic, no invented saturate.
        float unbounded = LiveStageSourceShaderCpuReference.HeightFade(.5f, .53f, -.41f, .2f);
        Assert.That(unbounded, Is.GreaterThan(1));
        var value = new Color(.23f, .37f, .61f, .79f);
        Assert.That(LiveStageSourceShaderCpuReference.FadeRgb(value, .31f).a, Is.EqualTo(value.a));
        var shader = LiveStageSourceShaderLibrary.Require("Gallop/3D/Live/Stage/StageLightBlinkFadeout");
        string hlsl = File.ReadAllText(Path.ChangeExtension(AssetDatabase.GetAssetPath(shader), ".hlsl"));
        Assert.That(hlsl, Does.Contain("mad r0.x, r0.z, -r0.x, r0.x"));
        Assert.That(hlsl, Does.Contain("mov o0.w, r1.w"));
    }

    [Test]
    public void NativeShadowIntegerBitsArraysComparisonSamplingAndLoopsAreNotOmitted()
    {
        Assert.That(LiveStageSourceShaderCpuReference.SignedLess(uint.MaxValue, 0), Is.EqualTo(uint.MaxValue));
        Assert.That(LiveStageSourceShaderCpuReference.SignedLess(1, 0), Is.Zero);
        Assert.That(LiveStageSourceShaderCpuReference.ShiftLeft(7, 34), Is.EqualTo(28));
        Assert.That(LiveStageSourceShaderCpuReference.ShiftLeft(uint.MaxValue, 2), Is.EqualTo(0xfffffffcu));
        foreach (string identity in new[] { "Gallop/3D/Live/Stage/DefaultShadow", "Gallop/3D/Live/Stage/DefaultShadowNoAmbient", "Gallop/3D/Live/Stage/StageDefaultShadowPanel" })
        {
            var shader = LiveStageSourceShaderLibrary.Require(identity);
            string hlsl = File.ReadAllText(Path.ChangeExtension(AssetDatabase.GetAssetPath(shader), ".hlsl"));
            foreach (string fragment in new[] { "SampleCmpLevelZero", "SamplerComparisonState", "[loop] while (true)", "continue;", "break;", "asint(", " & 31u", "_AdditionalLightsWorldToShadow[256]", "_AdditionalLightsWorldToLight[256]", "_AdditionalShadowParams[256]", "_AdditionalShadowSliceUvRanges[256]", "_CustomLightIndices[8]" })
                Assert.That(hlsl, Does.Contain(fragment), identity + " " + fragment);
            Assert.That(hlsl, Does.Not.Contain("saturate(_Additional"));
        }
    }
}
