using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

public class LiveDofNativeTests
{
    private const int Size = 65;
    private const int Center = Size / 2;

    [TestCase(0, 1f / 7f)]
    [TestCase(2, 1f / 7f)]
    [TestCase(5, 1f / 7f)]
    [TestCase(8, 1f / 7f)]
    [TestCase(10, 0f)]
    public void HorizontalWeightedBlurRetainsNativeTapOffsets(int offset, float expected)
    {
        using (var gpu = new BlurFixture())
        {
            gpu.Pattern((x, y) => new Color(x == Center ? 1f : 0f, 0f, 0f, 1f));
            gpu.Render(2);
            Assert.That(gpu.Pixel(Center + offset, Center).r, Is.EqualTo(expected).Within(0.0001f));
        }
    }

    [TestCase(0, 1f / 7f)]
    [TestCase(2, 3f / 7f)]
    [TestCase(-2, 3f / 7f)]
    [TestCase(5, 0f)]
    [TestCase(8, 0f)]
    public void VerticalWeightedBlurRepeatsTheSamePairThreeTimes(int offset, float expected)
    {
        // WeightedBlur.0 VS emits uv +/- step. PS .1/.2 multiply the loop delta
        // by (1.5, 0, -1.5, 0), so a vertical step never expands to 2.5x or 4x.
        using (var gpu = new BlurFixture())
        {
            gpu.Pattern((x, y) => new Color(y == Center ? 1f : 0f, 0f, 0f, 1f));
            gpu.Render(3);
            Assert.That(gpu.Pixel(Center, Center + offset).r, Is.EqualTo(expected).Within(0.0001f));
        }
    }

    [TestCase(2, 0.375f)]
    [TestCase(3, 1f)]
    public void HorizontalPreservesCoCAndVerticalWritesOne(int pass, float expectedAlpha)
    {
        using (var gpu = new BlurFixture())
        {
            gpu.Pattern((x, y) => new Color(0.25f, 0.5f, 0.75f, 0.375f));
            gpu.Render(pass);
            Color result = gpu.Pixel(Center, Center);
            Assert.That(result.a, Is.EqualTo(expectedAlpha).Within(0.0001f));
            Assert.That(result.g, Is.EqualTo(0.5f).Within(0.0001f));
        }
    }

    [TestCase(2)]
    [TestCase(3)]
    public void SharpCenterIsNotBlurredByDefocusedNeighbors(int pass)
    {
        using (var gpu = new BlurFixture())
        {
            gpu.Pattern((x, y) => x == Center && y == Center ? new Color(0.2f, 0f, 0f, 0f) : Color.white);
            gpu.Render(pass);
            Assert.That(gpu.Pixel(Center, Center).r, Is.EqualTo(0.2f).Within(0.0001f));
        }
    }

    [TestCase(2)]
    [TestCase(3)]
    public void EverySampleIsWeightedByItsOwnCoC(int pass)
    {
        using (var gpu = new BlurFixture())
        {
            gpu.Pattern((x, y) => x == Center && y == Center ? new Color(0f, 0f, 0f, 0.5f) : new Color(1f, 1f, 1f, 0.25f));
            gpu.Render(pass);
            float expected = (6f * 0.25f) / (0.5f + 6f * 0.25f + 0.00001f) * 0.5f;
            Assert.That(gpu.Pixel(Center, Center).r, Is.EqualTo(expected).Within(0.0001f));
        }
    }

    private sealed class BlurFixture : IDisposable
    {
        private readonly Material _material;
        private readonly Texture2D _source;
        private readonly Texture2D _readback;
        private readonly RenderTexture _target;

        public BlurFixture()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null
                || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)
                || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat))
                Assert.Ignore("Requires an Editor graphics device and float textures.");
            var shader = Shader.Find("Hidden/Gallop/LiveDof");
            Assert.That(shader, Is.Not.Null);
            Assert.That(shader.isSupported, Is.True);
            _material = new Material(shader);
            _source = new Texture2D(Size, Size, TextureFormat.RGBAFloat, false, true)
                { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            _readback = new Texture2D(Size, Size, TextureFormat.RGBAFloat, false, true);
            _target = new RenderTexture(Size, Size, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            _target.Create();
        }

        public void Pattern(Func<int, int, Color> color)
        {
            var pixels = new Color[Size * Size];
            for (int y = 0; y < Size; y++) for (int x = 0; x < Size; x++) pixels[y * Size + x] = color(x, y);
            _source.SetPixels(pixels);
            _source.Apply(false);
        }

        public void Render(int pass)
        {
            var properties = new MaterialPropertyBlock();
            properties.SetTexture("_BlitTexture", _source);
            properties.SetVector("_BlitScaleBias", new Vector4(1f, 1f, 0f, 0f));
            properties.SetVector("_BlurStepHV", new Vector4(2f / Size, 2f / Size, 0f, 0f));
            using (var cmd = new CommandBuffer())
            {
                cmd.SetRenderTarget(_target);
                cmd.SetViewport(new Rect(0, 0, Size, Size));
                CoreUtils.DrawFullScreen(cmd, _material, properties, pass);
                Graphics.ExecuteCommandBuffer(cmd);
            }
            var previous = RenderTexture.active;
            try
            {
                RenderTexture.active = _target;
                _readback.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
                _readback.Apply(false);
            }
            finally { RenderTexture.active = previous; }
        }

        public Color Pixel(int x, int y) => _readback.GetPixel(x, y);

        public void Dispose()
        {
            _target.Release();
            UnityEngine.Object.DestroyImmediate(_target);
            UnityEngine.Object.DestroyImmediate(_readback);
            UnityEngine.Object.DestroyImmediate(_source);
            UnityEngine.Object.DestroyImmediate(_material);
        }
    }
}
