using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

// Test source only. Central runner owns the actual native/GPU comparison and memory gate.
public sealed class LiveNativeEffectGpuTests
{
    [TestCaseSource(typeof(LiveNativeEffectShaderTests), nameof(LiveNativeEffectShaderTests.Families))]
    public void EveryPassAndAuthoredKeywordMatchesPinnedNativeOnAsymmetricColorAndRealDepth(string identity)
    {
        using (var native = new LiveNativeEffectShaderReference())
        using (var fixture = new LiveStageSourceShaderGpuFixture())
        {
            var family = LiveNativeEffectShaderCatalog.Families.Single(x => x.NativeName == identity);
            var source = fixture.Material(new LiveNativeEffectShaderLibrary().Resolve(identity, family.NativePathId));
            var original = fixture.Material(native.Load(family));
            var schema = new LiveStageSourceShaderCensus.Family(identity, family.NativeAssetPath, family.NativePathId, source.renderQueue,
                Array.Empty<LiveStageSourceShaderCensus.Pass>(), family.Properties.ToArray(), family.Properties.ToArray());
            fixture.Bind(source, schema, 0); fixture.Bind(original, schema, 0);
            var a = fixture.Target(83, 109); var b = fixture.Target(83, 109); var viewport = new Rect(7, 11, 59, 83);
            int compared = 0;
            var oldOpaque = Shader.GetGlobalTexture("_CameraOpaqueTexture");
            var oldScroll = Shader.GetGlobalFloat("_EnableScrollAppTime");
            var oldLight = Shader.GetGlobalVector("_WorldSpaceLightPos0");
            var oldBias = Shader.GetGlobalVector("unity_LightShadowBias");
            try
            {
                Shader.SetGlobalFloat("_EnableScrollAppTime", 1);
                Shader.SetGlobalVector("_WorldSpaceLightPos0", new Vector4(.23f, .71f, -.61f, 0));
                Shader.SetGlobalVector("unity_LightShadowBias", new Vector4(.001f, .31f, .007f, 0));
                // A rasterized color source, not an equal uniform clear. BlurCD samples it;
                // texture-distortion families retain their own native texture UV inputs.
                var grab = fixture.Target(67, 43); fixture.Render(grab, new Rect(0, 0, 67, 43), null, -1, 0, 0);
                Shader.SetGlobalTexture("_CameraOpaqueTexture", grab.Color);
                for (int pass = 0; pass < family.LightModes.Count; pass++)
                {
                    var keys = family.Variants.Where(x => x.Pass == pass).Select(x => x.Keywords.ToArray())
                        .GroupBy(x => string.Join(" ", x)).Select(x => x.First()).ToArray();
                    foreach (var keywords in keys)
                    {
                        foreach (var material in new[] { source, original })
                        {
                            material.shaderKeywords = keywords;
                            material.SetFloat("_GroundFade", .71f); material.SetFloat("_Height", -.31f);
                            material.SetColor("_LightProbeColor", new Color(.73f, .81f, .61f, .91f));
                            material.SetFloat("_Timer", .47f); material.SetFloat("_DistortionPower", .031f);
                        }
                        if (keywords.Contains("INSTANCING_ON") || keywords.Contains("PROCEDURAL_INSTANCING_ON"))
                        {
                            // Do not claim an instanced program was tested by DrawMesh with
                            // an unbound instance buffer. Separate true instancing fixture below.
                            LiveNativeEffectInstancedGpu.Compare(fixture, a, b, viewport, original, source, pass, keywords);
                        }
                        else
                        {
                            if ((compared & 1) == 0)
                            { fixture.Render(a, viewport, original, pass, 0, 0); fixture.Render(b, viewport, source, pass, 0, 0); }
                            else
                            { fixture.Render(b, viewport, source, pass, 0, 0); fixture.Render(a, viewport, original, pass, 0, 0); }
                        }
                        string label = identity + " pass" + pass + " [" + string.Join(",", keywords) + "]";
                        LiveStageSourceShaderGpuFixture.AssertImage(fixture.Read(b.Color), fixture.Read(a.Color), .006f, label + " color");
                        LiveStageSourceShaderGpuFixture.AssertImage(fixture.Compose(b, viewport, true), fixture.Compose(a, viewport, true), .001f, label + " real depth");
                        LiveStageSourceShaderGpuFixture.AssertImage(fixture.ReadStencil(b, viewport), fixture.ReadStencil(a, viewport), 0, label + " stencil");
                        compared++;
                    }
                }
                Assert.That(compared, Is.GreaterThanOrEqualTo(family.LightModes.Count));
                fixture.Render(a, viewport, null, -1, 0, 0);
                var depth = fixture.Compose(a, viewport, true);
                Assert.That(depth.Max(c => c.b) - depth.Min(c => c.b), Is.GreaterThan(.005f));
            }
            finally
            {
                Shader.SetGlobalTexture("_CameraOpaqueTexture", oldOpaque); Shader.SetGlobalFloat("_EnableScrollAppTime", oldScroll);
                Shader.SetGlobalVector("_WorldSpaceLightPos0", oldLight); Shader.SetGlobalVector("unity_LightShadowBias", oldBias);
            }
        }
    }
}

internal static class LiveNativeEffectInstancedGpu
{
    // Exact Unity particle stride56 from native SM5 DXBC; TEST data, never a runtime substitute.
    struct Particle
    {
        public Vector3 C0, C1, C2, C3;
        public uint Color;
        public float Frame;
    }
    internal static void Compare(LiveStageSourceShaderGpuFixture fixture, LiveStageSourceShaderGpuFixture.DrawTarget a,
        LiveStageSourceShaderGpuFixture.DrawTarget b, Rect viewport, Material native, Material source, int pass, string[] keywords)
    {
        Assert.That(SystemInfo.supportsInstancing, Is.True);
        bool procedural = keywords.Contains("PROCEDURAL_INSTANCING_ON");
        // Reuse the inspected hostile scene geometry, but submit it with REAL instance buffers.
        var field = typeof(LiveStageSourceShaderGpuFixture).GetField("surface", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        var mesh = (Mesh)field.GetValue(fixture);
        var matrices = new[] { Matrix4x4.TRS(new Vector3(-.17f, .11f, .09f), Quaternion.Euler(7, -13, 3), new Vector3(.73f, .81f, .91f)),
            Matrix4x4.TRS(new Vector3(.37f, -.13f, .27f), Quaternion.Euler(-5, 19, -7), new Vector3(.43f, .57f, .69f)) };
        ComputeBuffer particles = null;
        try
        {
            var block = new MaterialPropertyBlock();
            block.SetVectorArray("_Color", new[] { new Vector4(.71f, .33f, .51f, .83f), new Vector4(.29f, .77f, .43f, .61f) });
            if (procedural)
            {
                var data = new Particle[matrices.Length];
                for (int i = 0; i < data.Length; i++)
                    data[i] = new Particle { C0 = matrices[i].GetColumn(0), C1 = matrices[i].GetColumn(1), C2 = matrices[i].GetColumn(2),
                        C3 = matrices[i].GetColumn(3), Color = i == 0 ? 0xd39753b1u : 0x9b4dd379u, Frame = .3f + i * .2f };
                particles = new ComputeBuffer(data.Length, 56); particles.SetData(data); block.SetBuffer("unity_ParticleInstanceData", particles);
                block.SetFloat("unity_ParticleUseMeshColors", .73f);
            }
            foreach (var pair in new[] { (a, native), (b, source) })
            {
                fixture.Render(pair.Item1, viewport, null, -1, 0, 0); pair.Item2.enableInstancing = true;
                var position = new Vector3(.17f, .13f, -3.1f);
                var view = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(position,
                    Quaternion.LookRotation(new Vector3(.03f, .01f, .02f) - position, Vector3.up), Vector3.one).inverse;
                var projection = GL.GetGPUProjectionMatrix(Matrix4x4.Perspective(41, viewport.width / viewport.height, .13f, 13), true);
                using (var command = new CommandBuffer { name = "Native EFFECT actual instanced variant" })
                {
                    command.SetRenderTarget(pair.Item1.ColorHandle.nameID, pair.Item1.DepthHandle.nameID); command.SetViewport(viewport);
                    command.SetViewProjectionMatrices(view, projection); command.SetGlobalMatrix("unity_MatrixVP", projection * view);
                    if (procedural) command.DrawMeshInstancedProcedural(mesh, 0, pair.Item2, pass, matrices.Length, block);
                    else command.DrawMeshInstanced(mesh, 0, pair.Item2, pass, matrices, matrices.Length, block);
                    Graphics.ExecuteCommandBuffer(command);
                }
            }
        }
        finally { particles?.Dispose(); }
    }
}
