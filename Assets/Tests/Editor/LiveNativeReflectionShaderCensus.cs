using System;
using System.Collections.Generic;
using NUnit.Framework;

// Pinned October reflection-only TEST oracle; no compiled native shader in production.
internal static class LiveNativeReflectionShaderCensus
{
    internal static readonly LiveStageSourceShaderCensus.Family[] Families =
    {
        new LiveStageSourceShaderCensus.Family("Cygames/MirrorAndShadow/ReceiveDistortionMirror", "assets/_gallop/resources/shader/3d/mirrorandshadow/receivedistortionmirror.shader", 8225955281679274070L, 0, new[] {
            new LiveStageSourceShaderCensus.Pass("", "UniversalForward", 14, 2.0f, 0.0f, 4.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("Projector", "Projector", 14, 2.0f, 0.0f, 4.0f, Array.Empty<string>(), ""),
        }, new[] { "_MainTex", "_ReflectionTex", "_Color", "_ReflectionRate", "_MaskTex", "_DistMap", "_IsDistPowerXYOrigin", "_DistPower", "_DistSpeedX", "_DistSpeedY", "_AppTime" }, new[] { "_AppTime", "_Color", "_DistMap_ST", "_DistPower", "_DistSpeedX", "_DistSpeedY", "_GlobalMipBias", "_GlobalTimeScale", "_IsDistPowerXYOrigin", "_MainTex_ST", "_MaskTex_ST", "_ProjectionParams", "_ReflectionRate", "unity_MatrixVP", "unity_ObjectToWorld" }),
        new LiveStageSourceShaderCensus.Family("Cygames/MirrorAndShadow/ReceiveMirror", "assets/_gallop/resources/shader/3d/mirrorandshadow/receivemirror.shader", 3533273912761235053L, 0, new[] {
            new LiveStageSourceShaderCensus.Pass("", "UniversalForward", 14, 2.0f, 0.0f, 4.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("Projector", "Projector", 14, 2.0f, 0.0f, 4.0f, Array.Empty<string>(), ""),
        }, new[] { "_MainTex", "_ReflectionTex", "_Color", "_ReflectionRate" }, new[] { "_Color", "_GlobalMipBias", "_MainTex_ST", "_ProjectionParams", "_ReflectionRate", "unity_MatrixVP", "unity_ObjectToWorld" }),
        new LiveStageSourceShaderCensus.Family("Cygames/MirrorAndShadow/ReceiveWater", "assets/_gallop/resources/shader/3d/mirrorandshadow/receivewater.shader", -7952092574202975727L, 0, new[] {
            new LiveStageSourceShaderCensus.Pass("", "UniversalForward", 14, 2.0f, 0.0f, 4.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("Projector", "Projector", 14, 2.0f, 0.0f, 4.0f, Array.Empty<string>(), ""),
        }, new[] { "_NormalTex", "_UCross", "_VCross", "_U", "_V", "_NormalPower", "_Distortion", "_Speed", "_VOffset", "_ReflectionTex", "_Color", "_ReflectionRate", "_FootTex", "_WaveDistortionPower", "_WaveClearly" }, new[] { "_Color", "_Distortion", "_GlobalMipBias", "_NormalPower", "_ProjectionParams", "_ReflectionRate", "_ReflectionTex_ST", "_Speed", "_U", "_UCross", "_V", "_VCross", "_VOffset", "_WaveClearly", "_WaveDistortionPower", "unity_MatrixVP", "unity_ObjectToWorld" }),
        new LiveStageSourceShaderCensus.Family("Cygames/MirrorAndShadow/WaterWave", "assets/_gallop/resources/shader/3d/mirrorandshadow/waterwave.shader", 4485274506869871360L, 0, new[] {
            new LiveStageSourceShaderCensus.Pass("", "", 15, 2.0f, 1.0f, 4.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("Projector", "Projector", 15, 2.0f, 1.0f, 4.0f, Array.Empty<string>(), ""),
        }, new[] { "_InputTex", "_PrevTex", "_Prev2Tex", "_WaveDiffusion", "_WaveDecline" }, new[] { "_GlobalMipBias", "_PrevTex_TexelSize", "_WaveDecline", "_WaveDiffusion", "unity_MatrixVP", "unity_ObjectToWorld" }),
        new LiveStageSourceShaderCensus.Family("Gallop/3D/Bg/UnlitMirrorNoFog", "assets/_gallop/resources/shader/3d/bg/bgunlitmirrornofog.shader", -6786875260299126344L, 0, new[] {
            new LiveStageSourceShaderCensus.Pass("", "", 15, 0.0f, 1.0f, 4.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("SimpleMirrorCaster", "SimpleMirrorCaster", 15, 2.0f, 1.0f, 4.0f, Array.Empty<string>(), ""),
        }, new[] { "_MainTex", "_Cull" }, new[] { "_GlobalMipBias", "_MainTex_ST", "unity_MatrixVP", "unity_ObjectToWorld" }),
        new LiveStageSourceShaderCensus.Family("Gallop/MirrorAndShadow/SimplePaint", "assets/_gallop/resources/shader/3d/mirrorandshadow/simplepaint.shader", -7140594502145170266L, 0, new[] {
            new LiveStageSourceShaderCensus.Pass("", "", 15, 2.0f, 1.0f, 4.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("Projector", "Projector", 15, 2.0f, 1.0f, 4.0f, Array.Empty<string>(), ""),
        }, new[] { "_MainTex", "_Brush", "_BrushScale", "_ControlColor", "_PaintUV" }, new[] { "_BrushScale", "_GlobalMipBias", "_PaintUV", "unity_MatrixVP", "unity_ObjectToWorld" }),
        new LiveStageSourceShaderCensus.Family("Hidden/FastBlurCustom", "assets/_gallop/resources/shader/2d/mobileblurcustom.shader", -8485953749844585191L, 0, new[] {
            new LiveStageSourceShaderCensus.Pass("", "", 15, 0.0f, 0.0f, 0.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("", "", 15, 0.0f, 0.0f, 8.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("", "", 15, 0.0f, 0.0f, 8.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("", "", 15, 0.0f, 0.0f, 8.0f, Array.Empty<string>(), ""),
            new LiveStageSourceShaderCensus.Pass("", "", 15, 0.0f, 0.0f, 8.0f, Array.Empty<string>(), ""),
        }, new[] { "_MainTex", "_Bloom", "_Parameter" }, new[] { "_MainTex_TexelSize", "_Parameter", "unity_MatrixVP", "unity_ObjectToWorld" }),
    };
    internal static IEnumerable<TestCaseData> Cases { get { foreach(var family in Families) yield return new TestCaseData(family.Name); } }
    internal static LiveStageSourceShaderCensus.Family Find(string name) => Array.Find(Families,f=>f.Name==name) ?? throw new ArgumentException(name);
}
