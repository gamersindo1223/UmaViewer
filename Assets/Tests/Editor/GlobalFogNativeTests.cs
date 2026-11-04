using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

public class GlobalFogNativeTests
{
    [TestCase(2, 0.1f, 10f)]
    [TestCase(2, 0.03f, 25f)]
    [TestCase(3, 0.1f, 10f)]
    [TestCase(3, 0.03f, 25f)]
    [TestCase(2, 0f, 10f)]
    [TestCase(3, 0f, 10f)]
    public void ExponentialVisibilityUsesNativeBaseTwo(int mode, float density, float distance)
    {
        // GlobalFog PS programs 1/2/3 use DXBC exp (2^x). Native Execute
        // 0x4B9F4A0 uploads density/ln(2) and density/sqrt(ln(2)).
        using (var gpu = new FogFixture(distance))
        {
            float opticalDepth = density * distance;
            float expected = Mathf.Exp(mode == 2 ? -opticalDepth : -opticalDepth * opticalDepth);
            Assert.That(gpu.Render(mode, density).r, Is.EqualTo(expected).Within(0.0002f));
        }
    }

    [TestCase(2)]
    [TestCase(3)]
    public void HeightFogUsesTheSameNativeVisibility(int mode)
    {
        using (var gpu = new FogFixture(10f))
        {
            // Synthetic inverse VP is identity: the center world position is (0,0,.5).
            // Camera Y=0, height=1, heightDensity=2 produce native half-space g=1.
            gpu.Properties.SetFloat("_FogIsHeight", 1f);
            gpu.Properties.SetFloat("_FogHeight", 1f);
            gpu.Properties.SetFloat("_FogHeightDensity", 2f);
            float expected = Mathf.Exp(mode == 2 ? -0.7f : -0.7f * 0.7f);
            Assert.That(gpu.Render(mode, 0.7f).r, Is.EqualTo(expected).Within(0.0002f));
        }
    }

    [Test]
    public void LinearVisibilityIsUnchanged()
    {
        using (var gpu = new FogFixture(10f))
        {
            gpu.Properties.SetFloat("_FogStart", 0f);
            gpu.Properties.SetFloat("_FogEnd", 20f);
            Assert.That(gpu.Render(1, 0.1f).r, Is.EqualTo(0.5f).Within(0.0002f));
        }
    }

    [Test]
    public void FogColorUsesVisibilityNotOpacityAsSceneWeight()
    {
        using (var gpu = new FogFixture(10f))
        {
            Color fog = new Color(0.2f, 0.4f, 0.6f, 1f);
            gpu.Properties.SetColor("_FogColor", fog);
            Color actual = gpu.Render(2, 0.1f);
            Color expected = Color.Lerp(fog, Color.white, Mathf.Exp(-1f));
            for (int channel = 0; channel < 3; channel++)
                Assert.That(actual[channel], Is.EqualTo(expected[channel]).Within(0.0002f));
        }
    }

    [Test]
    public void FarPlaneRemainsUnfogged()
    {
        using (var gpu = new FogFixture(10f))
        {
            gpu.Depth(SystemInfo.usesReversedZBuffer ? 0f : 1f);
            Assert.That(gpu.Render(2, 10f).r, Is.EqualTo(1f).Within(0.0002f));
        }
    }

    private sealed class FogFixture : IDisposable
    {
        private const int Size = 3;
        private readonly Material _material;
        private readonly Texture2D _source;
        private readonly Texture2D _depth;
        private readonly Texture2D _readback;
        private readonly RenderTexture _target;
        private readonly float _distance;
        public readonly MaterialPropertyBlock Properties = new MaterialPropertyBlock();

        public FogFixture(float distance)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null
                || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)
                || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat))
                Assert.Ignore("Requires an Editor graphics device and float textures.");
            var shader = Shader.Find("Hidden/Gallop/GlobalFog");
            Assert.That(shader, Is.Not.Null);
            Assert.That(shader.isSupported, Is.True);
            _material = new Material(shader);
            _source = new Texture2D(Size, Size, TextureFormat.RGBAFloat, false, true);
            _depth = new Texture2D(Size, Size, TextureFormat.RGBAFloat, false, true);
            _readback = new Texture2D(Size, Size, TextureFormat.RGBAFloat, false, true);
            _target = new RenderTexture(Size, Size, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            _target.Create();
            _distance = distance;
            var white = new Color[Size * Size];
            for (int i = 0; i < white.Length; i++) white[i] = Color.white;
            _source.SetPixels(white);
            _source.Apply(false);
            Depth(0.5f);
            Properties.SetTexture("_BlitTexture", _source);
            Properties.SetVector("_BlitScaleBias", new Vector4(1f, 1f, 0f, 0f));
            Properties.SetColor("_FogColor", Color.black);
            Properties.SetFloat("_FogMaxFactor", 1f);
            Properties.SetFloat("_FogIsHeight", 0f);
            Properties.SetFloat("_FogStartDistance", 0f);
            Properties.SetFloat("_FogStart", 0f);
            Properties.SetFloat("_FogEnd", 20f);
        }

        public void Depth(float raw)
        {
            var pixels = new Color[Size * Size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color(raw, raw, raw, raw);
            _depth.SetPixels(pixels);
            _depth.Apply(false);
        }

        public Color Render(int mode, float density)
        {
            Properties.SetFloat("_FogMode", mode);
            Properties.SetFloat("_FogDensity", density);
            var previousDepth = Shader.GetGlobalTexture("_CameraDepthTexture");
            var previousZ = Shader.GetGlobalVector("_ZBufferParams");
            var previousCamera = Shader.GetGlobalVector("_WorldSpaceCameraPos");
            var previousInverse = Shader.GetGlobalMatrix("unity_MatrixInvVP");
            var previousTarget = RenderTexture.active;
            try
            {
                using (var cmd = new CommandBuffer())
                {
                    cmd.SetRenderTarget(_target);
                    cmd.SetViewport(new Rect(0, 0, Size, Size));
                    cmd.SetGlobalTexture("_CameraDepthTexture", _depth);
                    cmd.SetGlobalVector("_ZBufferParams", new Vector4(0f, 1f, 0f, 1f / _distance));
                    cmd.SetGlobalVector("_WorldSpaceCameraPos", Vector4.zero);
                    cmd.SetGlobalMatrix("unity_MatrixInvVP", Matrix4x4.identity);
                    CoreUtils.DrawFullScreen(cmd, _material, Properties, 0);
                    Graphics.ExecuteCommandBuffer(cmd);
                }
                RenderTexture.active = _target;
                _readback.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
                _readback.Apply(false);
                return _readback.GetPixel(Size / 2, Size / 2);
            }
            finally
            {
                RenderTexture.active = previousTarget;
                Shader.SetGlobalTexture("_CameraDepthTexture", previousDepth);
                Shader.SetGlobalVector("_ZBufferParams", previousZ);
                Shader.SetGlobalVector("_WorldSpaceCameraPos", previousCamera);
                Shader.SetGlobalMatrix("unity_MatrixInvVP", previousInverse);
            }
        }

        public void Dispose()
        {
            _target.Release();
            UnityEngine.Object.DestroyImmediate(_target);
            UnityEngine.Object.DestroyImmediate(_readback);
            UnityEngine.Object.DestroyImmediate(_depth);
            UnityEngine.Object.DestroyImmediate(_source);
            UnityEngine.Object.DestroyImmediate(_material);
        }
    }
}
