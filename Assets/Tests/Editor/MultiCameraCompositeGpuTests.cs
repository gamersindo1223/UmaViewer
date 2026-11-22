using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

public class MultiCameraCompositeGpuTests
{
    [TestCase(0, 0f)]
    [TestCase(0, .5f)]
    [TestCase(0, 1f)]
    [TestCase(1, 0f)]
    [TestCase(1, .5f)]
    [TestCase(1, 1f)]
    public void NativeNoMaskThicknessBlendsBothHalves(int pass, float opacity)
    {
        using (var fixture = new Fixture())
        {
            var pixels = fixture.Render(-1, opacity, pass);
            for (int i = 0; i < pixels.Length; i++)
            {
                Assert.That(pixels[i].r, Is.EqualTo(opacity).Within(.0005f), "red " + i);
                Assert.That(pixels[i].b, Is.EqualTo(1 - opacity).Within(.0005f), "blue " + i);
            }
        }
    }

    [Test]
    public void NativeDividedMaskStillKeepsItsOppositeHalf()
    {
        using (var fixture = new Fixture())
        {
            var pixels = fixture.Render(.001f, 1, 0);
            for (int x = 0; x < Fixture.Width; x++)
            {
                Assert.That(pixels[x].b, Is.EqualTo(1).Within(.0005f));
                Assert.That(pixels[(Fixture.Height - 1) * Fixture.Width + x].r, Is.EqualTo(1).Within(.0005f));
            }
        }
    }

    sealed class Fixture : IDisposable
    {
        public const int Width = 8, Height = 8;
        readonly Material material;
        readonly Texture2D source, readback;
        readonly RenderTexture target;

        public Fixture()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null
                || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)
                || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)) Assert.Ignore("Requires float GPU targets.");
            var shader = Shader.Find("Hidden/Gallop/MultiCameraComposite");
            Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
            material = new Material(shader);
            source = new Texture2D(Width, Height, TextureFormat.RGBAFloat, false, true);
            readback = new Texture2D(Width, Height, TextureFormat.RGBAFloat, false, true);
            var pixels = new Color[Width * Height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.red;
            source.SetPixels(pixels); source.Apply(false);
            target = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            target.Create();
        }

        public Color[] Render(float thickness, float opacity, int pass)
        {
            var previous = RenderTexture.active;
            try
            {
                var properties = new MaterialPropertyBlock();
                properties.SetTexture("_BlitTexture", source);
                properties.SetVector("_BlitScaleBias", new Vector4(1, 1, 0, 0));
                properties.SetVector("_Transform", Vector4.zero);
                // October AfterRenderingCallback0x4D95CD9 supplies -1 for !IsScreenDivide.
                properties.SetFloat("_LineThickness", thickness);
                properties.SetFloat("_LineAntialiasing", .1f);
                properties.SetColor("_LineColor", Color.green);
                properties.SetFloat("_FadeValue", opacity);
                using (var command = new CommandBuffer())
                {
                    command.SetRenderTarget(target); command.SetViewport(new Rect(0, 0, Width, Height));
                    command.ClearRenderTarget(false, true, Color.blue);
                    CoreUtils.DrawFullScreen(command, material, properties, pass);
                    Graphics.ExecuteCommandBuffer(command);
                }
                RenderTexture.active = target;
                readback.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); readback.Apply(false);
                return readback.GetPixels();
            }
            finally { RenderTexture.active = previous; }
        }

        public void Dispose()
        {
            target.Release(); UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(material); UnityEngine.Object.DestroyImmediate(source);
            UnityEngine.Object.DestroyImmediate(readback);
        }
    }
}
