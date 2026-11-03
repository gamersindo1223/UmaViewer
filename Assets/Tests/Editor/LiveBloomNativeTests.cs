using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using Gallop.RenderPipeline;
using Parameters = Gallop.RenderPipeline.LiveBloomRenderFeature.NativeParameters;
using Pass = Gallop.RenderPipeline.LiveBloomRenderFeature.NativePass;

// Parent supplies the Editor test asmdef referencing umamusume and the test assemblies.
// GPU tests allocate only disposable test textures; they do not load a live or change project settings.
public sealed class LiveBloomNativeTests
{
    [TestCase(false, false, Pass.PostFilmOnly)]
    [TestCase(false, true, Pass.PostFilmOnly)]
    [TestCase(true, false, Pass.CompositeBloom)]
    [TestCase(true, true, Pass.CompositeDiffusionBloom)]
    public void LayerFlagsFollowNativeNonDofDispatch(bool bloom, bool diffusion, Pass expected)
    {
        Assert.That(Parameters.CompositePass(bloom, diffusion), Is.EqualTo(expected));
    }

    [TestCase(1920, 1080)]
    [TestCase(1080, 1920)]
    [TestCase(1919, 1079)]
    public void StepsAndAuthoredFieldsMatchNative(int width, int height)
    {
        var bloom = Parameters.Bloom(width, height, 3f, 0.83f, 10f);
        Assert.That(bloom.x, Is.EqualTo((3f / ((float)width / height)) / 512f).Within(1e-8f));
        Assert.That(bloom.y, Is.EqualTo(3f / 512f));
        Assert.That(bloom.z, Is.EqualTo(0.83f));
        Assert.That(bloom.w, Is.EqualTo(10f));
        var diffusion = Parameters.Diffusion(width, height, 5.1f);
        Assert.That(diffusion.x, Is.EqualTo(2.55f / (width / 2)).Within(1e-8f));
        Assert.That(diffusion.y, Is.EqualTo(2.55f / (height / 2)).Within(1e-8f));
        Assert.That(Parameters.Color(1.1f, 0.8f, 1.2f, 0.15f), Is.EqualTo(new Vector4(1.1f, 0.8f, 1.2f, 0.15f)));
    }

    [Test]
    public void DownsampleThresholdAndGainOnlyApplyWithoutBlur()
    {
        Assert.That(Parameters.Downsample(3, 0.8f, 10), Is.EqualTo(new Vector4(0, 0, 0, 1)));
        Assert.That(Parameters.Downsample(0, 0.8f, 10), Is.EqualTo(new Vector4(0, 0, 0.8f, 10)));
        Assert.That(Parameters.Downsample(-1, 0.8f, 10), Is.EqualTo(new Vector4(0, 0, 0.8f, 10)));
        Assert.That(Parameters.ScreenBlend(0), Is.EqualTo(1));
        Assert.That(Parameters.ScreenBlend(1), Is.Zero);
        Assert.That(Parameters.ScreenBlend(2), Is.Zero);
    }

    [Test]
    public void ScratchDescriptorsKeepFinalFormatAndDoNotMutateCamera()
    {
        var source = new RenderTextureDescriptor(1919, 1079, GraphicsFormat.R16G16B16A16_SFloat, 24)
        {
            msaaSamples = 4, bindMS = true
        };
        // Unity may normalize the requested depth format (e.g. 24 bits to 32 bits).
        int originalDepthBufferBits = source.depthBufferBits;
        var low = Parameters.ColorTarget(source, GraphicsFormat.R8G8B8A8_UNorm, true);
        var full = Parameters.ColorTarget(source, source.graphicsFormat, false);
        Assert.That(low.width, Is.EqualTo(479));
        Assert.That(low.height, Is.EqualTo(269));
        Assert.That(low.graphicsFormat, Is.EqualTo(GraphicsFormat.R8G8B8A8_UNorm));
        Assert.That(low.msaaSamples, Is.EqualTo(1));
        Assert.That(low.depthBufferBits, Is.Zero);
        Assert.That(low.bindMS, Is.False);
        Assert.That(low.useMipMap, Is.False);
        Assert.That(low.memoryless, Is.EqualTo(RenderTextureMemoryless.None));
        Assert.That(full.graphicsFormat, Is.EqualTo(source.graphicsFormat));
        Assert.That(full.width, Is.EqualTo(source.width));
        Assert.That(full.height, Is.EqualTo(source.height));
        Assert.That(source.msaaSamples, Is.EqualTo(4));
        Assert.That(source.bindMS, Is.True);
        Assert.That(source.depthBufferBits, Is.EqualTo(originalDepthBufferBits));
    }

    [Test]
    public void GpuPassOrderMatchesPublicContract()
    {
        var material = NewMaterial();
        try
        {
            foreach (Pass pass in Enum.GetValues(typeof(Pass)))
                Assert.That(material.FindPass(pass.ToString()), Is.EqualTo((int)pass));
        }
        finally { UnityEngine.Object.DestroyImmediate(material); }
    }

    [TestCase(0)]
    [TestCase(1)]
    public void GpuCompositeUsesBloomWeightDiffusionGateAndNativeColorOrder(int mode)
    {
        Color scene = new Color(0.12f, 0.25f, 0.4f, 0.7f);
        Color bloom = new Color(0.2f, 0.1f, 0.05f, 0.2f);
        Color diffusion = new Color(0.65f, 0.55f, 0.35f, 0.8f);
        Vector4 color = new Vector4(1.1f, 0.8f, 1.2f, 0.1f);
        using (var gpu = new GpuFixture())
        {
            var s = gpu.Solid(scene); var b = gpu.Solid(bloom); var d = gpu.Solid(diffusion);
            var block = gpu.Block(s);
            block.SetTexture("_Bloom", b);
            block.SetTexture("_RgbTex", d);
            block.SetFloat("_bloomDofWeight", 0.6f);
            block.SetFloat("_BloomIsScreenBlend", Parameters.ScreenBlend(mode));
            block.SetVector("_ColorParam", color);
            Color actual = gpu.Render(Pass.CompositeDiffusionBloom, block);
            Color expected = BloomReference(scene, bloom, 0.6f, mode);
            for (int c = 0; c < 3; c++)
            {
                float squared = expected[c] * expected[c];
                expected[c] = Mathf.Max(expected[c], Mathf.Max(squared + diffusion[c] - diffusion[c] * squared - color.w, 0));
                expected[c] *= color.x;
            }
            float luma = expected.r * 0.2125f + expected.g * 0.7154f + expected.b * 0.0721f;
            for (int c = 0; c < 3; c++) expected[c] = color.z * (color.y * (expected[c] - luma) + luma - 0.5f) + 0.5f;
            AssertColor(actual, expected);
        }
    }

    [Test]
    public void GpuDisabledVariantsIgnorePoisonedUnusedLayersAndColorParameters()
    {
        using (var gpu = new GpuFixture())
        {
            Color scene = new Color(1.5f, 0.2f, 0.35f, 0.6f);
            Color bloom = new Color(0.1f, 0.15f, 0.3f, 0.2f);
            var s = gpu.Solid(scene); var b = gpu.Solid(bloom); var poison = gpu.Solid(new Color(4, 8, 16, 32));
            var block = gpu.Block(s);
            block.SetTexture("_Bloom", b); block.SetTexture("_RgbTex", poison);
            block.SetFloat("_bloomDofWeight", 0.5f); block.SetFloat("_BloomIsScreenBlend", 0);
            block.SetVector("_ColorParam", new Vector4(8, 4, 9, -5));
            AssertColor(gpu.Render(Pass.CompositeBloom, block), BloomReference(scene, bloom, 0.5f, 1));
            block.SetTexture("_Bloom", poison);
            AssertColor(gpu.Render(Pass.PostFilmOnly, block), scene);
        }
    }

    [Test]
    public void GpuBloomExtractsPerTapAndOnlyHorizontalAppliesGain()
    {
        using (var gpu = new GpuFixture())
        {
            // Center sample 1, all other rows 0. Mean-then-threshold would incorrectly return zero.
            var source = gpu.Pattern(17, (x, y) => y == 8 ? Color.white : Color.black);
            var block = gpu.Block(source);
            block.SetVector("_Parameter", new Vector4(1f / 17, 1f / 17, 0.5f, 7));
            Assert.That(gpu.Render(Pass.BloomVertical, block, 17, 8, 8).r, Is.EqualTo(0.225f * 0.5f).Within(0.0002f));
            source = gpu.Pattern(17, (x, y) => x == 8 ? Color.white : Color.black);
            block = gpu.Block(source);
            block.SetVector("_Parameter", new Vector4(1f / 17, 1f / 17, 0.9f, 2));
            Assert.That(gpu.Render(Pass.BloomHorizontal, block, 17, 8, 8).r, Is.EqualTo(0.225f * 2).Within(0.0002f));
        }
    }

    [TestCase(Pass.DiffusionX)]
    [TestCase(Pass.DiffusionY)]
    public void GpuDiffusionHasNoThresholdOrGain(Pass pass)
    {
        using (var gpu = new GpuFixture())
        {
            Color input = new Color(0.2f, 0.3f, 0.4f, 0.7f);
            var block = gpu.Block(gpu.Solid(input));
            block.SetVector("_PixelSize", new Vector4(0.01f, 0.02f, 0, 0));
            block.SetVector("_Parameter", new Vector4(0, 0, 100, 0));
            block.SetVector("_ColorParam", new Vector4(0, 0, 0, 100));
            AssertColor(gpu.Render(pass, block), input * 1.000002f);
        }
    }

    [Test]
    public void GpuDownsampleUsesExplicitSourceDimensionsAndNativeAsymmetricOffsets()
    {
        using (var gpu = new GpuFixture())
        {
            var block = gpu.Block(gpu.Pattern(9, (x, y) => new Color(x / 9f, y / 9f, 0, 1)));
            block.SetVector("_Parameter", new Vector4(0, 0, 0, 1));
            // The odd-sized target's center is invariant under render-target Y inversion.
            // Mean source index = 4 + (1-.5+.5-.5)/4 = 4.125, in both axes.
            Color result = gpu.Render(Pass.BloomDownsample, block, 9, 4, 4);
            Assert.That(result.r, Is.EqualTo(4.125f / 9).Within(0.0002f));
            Assert.That(result.g, Is.EqualTo(4.125f / 9).Within(0.0002f));
        }
    }

    [Test]
    public void GpuQueuedPropertyBlocksKeepDistinctThresholdsOnOneMaterial()
    {
        using (var gpu = new GpuFixture())
        {
            var block = gpu.Block(gpu.Solid(new Color(0.75f, 0.75f, 0.75f, 1)));
            var first = gpu.Target(4); var second = gpu.Target(4);
            using (var cmd = new CommandBuffer())
            {
                block.SetVector("_Parameter", new Vector4(0, 0, 0.5f, 2));
                gpu.Record(cmd, first, Pass.BloomDownsample, block);
                block.SetVector("_Parameter", new Vector4(0, 0, 0.7f, 1));
                gpu.Record(cmd, second, Pass.BloomDownsample, block);
                block.Clear(); // Queued draws must retain both the texture and parameters.
                Graphics.ExecuteCommandBuffer(cmd);
            }
            Assert.That(gpu.Read(first, 1, 1).r, Is.EqualTo(0.5f).Within(0.0002f));
            Assert.That(gpu.Read(second, 1, 1).r, Is.EqualTo(0.05f).Within(0.0002f));
        }
    }

    private static Color BloomReference(Color scene, Color bloom, float weight, int mode)
    {
        Color result = scene;
        for (int c = 0; c < 4; c++)
            result[c] = mode == 0 ? 1 - (1 - bloom[c] * weight) * (1 - scene[c]) : scene[c] + bloom[c] * weight;
        return result;
    }

    private static void AssertColor(Color actual, Color expected)
    {
        for (int c = 0; c < 4; c++) Assert.That(actual[c], Is.EqualTo(expected[c]).Within(0.002f), "channel " + c);
    }

    private static Material NewMaterial()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Requires an Editor graphics device (do not use -nographics).");
        var shader = Shader.Find("Hidden/Gallop/LiveBloom");
        Assert.That(shader, Is.Not.Null);
        Assert.That(shader.isSupported, Is.True, "LiveBloom shader must compile on the test device.");
        return new Material(shader);
    }

    private sealed class GpuFixture : IDisposable
    {
        private readonly System.Collections.Generic.List<UnityEngine.Object> _objects = new System.Collections.Generic.List<UnityEngine.Object>();
        private readonly Material _material;

        public GpuFixture()
        {
            if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat) || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat))
                Assert.Ignore("Floating-point test textures unsupported.");
            _material = NewMaterial(); _objects.Add(_material);
        }

        public Texture2D Solid(Color color) { return Pattern(4, (x, y) => color); }
        public Texture2D Pattern(int size, Func<int, int, Color> pixel)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            _objects.Add(texture);
            var colors = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) colors[y * size + x] = pixel(x, y);
            texture.SetPixels(colors); texture.Apply(false);
            return texture;
        }

        public MaterialPropertyBlock Block(Texture texture)
        {
            var block = new MaterialPropertyBlock();
            block.SetTexture("_BlitTexture", texture);
            block.SetVector("_BlitScaleBias", new Vector4(1, 1, 0, 0));
            block.SetVector("_SourceScaleBias", new Vector4(1, 1, 0, 0));
            block.SetVector("_SourceTexelSize", new Vector4(1f / texture.width, 1f / texture.height, texture.width, texture.height));
            block.SetColor("_DimmerColor", Color.white);
            block.SetColor("_PostVigAdd", Color.clear); block.SetColor("_PostVigAdd2", Color.clear); block.SetColor("_PostVigMul", Color.clear);
            block.SetVector("_PostVigParam", Vector4.zero);
            return block;
        }

        public RenderTexture Target(int size)
        {
            var rt = new RenderTexture(size, size, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            _objects.Add(rt); rt.Create(); return rt;
        }

        public void Record(CommandBuffer cmd, RenderTexture destination, Pass pass, MaterialPropertyBlock block)
        {
            cmd.SetRenderTarget(destination);
            cmd.SetViewport(new Rect(0, 0, destination.width, destination.height));
            CoreUtils.DrawFullScreen(cmd, _material, block, (int)pass);
        }

        public Color Render(Pass pass, MaterialPropertyBlock block, int size = 4, int x = 1, int y = 1)
        {
            var target = Target(size);
            using (var cmd = new CommandBuffer())
            {
                Record(cmd, target, pass, block);
                Graphics.ExecuteCommandBuffer(cmd);
            }
            return Read(target, x, y);
        }

        public Color Read(RenderTexture target, int x, int y)
        {
            var previous = RenderTexture.active;
            var readback = new Texture2D(target.width, target.height, TextureFormat.RGBAFloat, false, true);
            try
            {
                RenderTexture.active = target;
                readback.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                readback.Apply(false);
                return readback.GetPixel(x, y);
            }
            finally
            {
                RenderTexture.active = previous;
                UnityEngine.Object.DestroyImmediate(readback);
            }
        }

        public void Dispose()
        {
            foreach (var obj in _objects)
            {
                if (obj is RenderTexture rt) rt.Release();
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }
    }
}
