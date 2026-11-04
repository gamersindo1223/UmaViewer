using System;
using System.Reflection;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

public class LiveFilmLayerTests
{
    private PostFilmUpdateInfo[] _savedLayers;
    private bool[] _savedEnabled;

    [SetUp]
    public void SetUp()
    {
        _savedLayers = (PostFilmUpdateInfo[])LiveFilmLayer.Layers.Clone();
        _savedEnabled = (bool[])LiveFilmLayer.Enabled.Clone();
        LiveFilmLayer.Clear();
    }

    [TearDown]
    public void TearDown()
    {
        Array.Copy(_savedLayers, LiveFilmLayer.Layers, LiveFilmLayer.Count);
        Array.Copy(_savedEnabled, LiveFilmLayer.Enabled, LiveFilmLayer.Count);
    }

    private static PostFilmUpdateInfo Layer(PostFilmMode mode = PostFilmMode.VignetteAdd)
    {
        return new PostFilmUpdateInfo
        {
            filmMode = mode, color0 = new Color(0.2f, 0.5f, 0.8f, 0.25f), filmPower = 0.7f,
            filmOptionParam = new Vector4(0.8f, 0.3f, 0f, 0f), FilmScale = Vector2.one,
            DepthClip = 2f, inverseVignette = true
        };
    }

    [Test]
    public void AllThreeAuthoredSlotsAreRetainedInOrder()
    {
        for (int i = 0; i < LiveFilmLayer.Count; i++)
        {
            var layer = Layer();
            layer.filmPower = 0.2f + i * 0.1f;
            LiveFilmLayer.Set(i, layer);
        }
        for (int i = 0; i < LiveFilmLayer.Count; i++)
        {
            Assert.That(LiveFilmLayer.Enabled[i], Is.True);
            Assert.That(LiveFilmLayer.Layers[i].filmPower, Is.EqualTo(0.2f + i * 0.1f));
        }
        var off = Layer(); off.filmPower = 0f;
        LiveFilmLayer.Set(1, off);
        Assert.That(LiveFilmLayer.Enabled, Is.EqualTo(new[] { true, false, true }));
    }

    [TestCase(PostFilmMode.VignetteAdd, 0f, false)]
    [TestCase(PostFilmMode.VignetteAdd, -1f, false)]
    [TestCase(PostFilmMode.VignetteAdd, 0.1f, true)]
    [TestCase(PostFilmMode.VignetteLerp, 0f, true)]
    [TestCase(PostFilmMode.VignetteMul, 0f, true)]
    public void ValidityMatchesNativeVignetteModes(PostFilmMode mode, float power, bool enabled)
    {
        var info = Layer(mode); info.filmPower = power;
        LiveFilmLayer.Set(0, info);
        Assert.That(LiveFilmLayer.Enabled[0], Is.EqualTo(enabled));
    }

    [Test]
    public void MovieAndOtherModesAreNotSilentlyClaimedAsNativeColorVignettes()
    {
        var info = Layer(); info.layerMode = LiveTimelineKeyPostFilmData.LayerMode.UVMovie;
        Assert.That(LiveFilmLayer.Supports(info), Is.False);
        info.layerMode = LiveTimelineKeyPostFilmData.LayerMode.Color;
        info.filmMode = PostFilmMode.Monochrome;
        Assert.That(LiveFilmLayer.Supports(info), Is.False);
    }

    [Test]
    public void DispatcherPreservesInverseAndMovieFlags()
    {
        var go = new GameObject("Film key dispatch");
        go.SetActive(false);
        try
        {
            var control = go.AddComponent<LiveTimelineControl>();
            var keys = new LiveTimelineKeyPostFilmDataList();
            keys.Add(new LiveTimelineKeyPostFilmData
            {
                frame = 0, attribute = (LiveTimelineKeyAttribute)0x100000,
                filmMode = PostFilmMode.VignetteAdd, filmPower = 0.5f,
                layerMode = LiveTimelineKeyPostFilmData.LayerMode.UVMovie, FilmScale = Vector2.one
            });
            var method = typeof(LiveTimelineControl).GetMethod("BuildPostFilmInfo", BindingFlags.Instance | BindingFlags.NonPublic);
            var args = new object[] { keys, 0f, default(PostFilmUpdateInfo) };
            Assert.That(method.Invoke(control, args), Is.EqualTo(true));
            var info = (PostFilmUpdateInfo)args[2];
            Assert.That(info.inverseVignette, Is.True);
            Assert.That(info.layerMode, Is.EqualTo(LiveTimelineKeyPostFilmData.LayerMode.UVMovie));
        }
        finally { UnityEngine.Object.DestroyImmediate(go); }
    }

    [Test]
    public void PostFilmInterpolationUsesIntegerShowFrames()
    {
        var go = new GameObject("Film interpolation test");
        go.SetActive(false);
        try
        {
            var control = go.AddComponent<LiveTimelineControl>();
            var keys = new LiveTimelineKeyPostFilmDataList();
            keys.Add(new LiveTimelineKeyPostFilmData { frame = 0, filmPower = 0f, FilmScale = Vector2.one });
            keys.Add(new LiveTimelineKeyPostFilmData { frame = 10, filmPower = 1f, FilmScale = Vector2.one,
                interpolateType = LiveCameraInterpolateType.Linear });
            var method = typeof(LiveTimelineControl).GetMethod("BuildPostFilmInfo", BindingFlags.Instance | BindingFlags.NonPublic);
            var args = new object[] { keys, 5.9f, default(PostFilmUpdateInfo) };
            Assert.That(method.Invoke(control, args), Is.EqualTo(true));
            Assert.That(((PostFilmUpdateInfo)args[2]).filmPower, Is.EqualTo(0.5f).Within(0.00001f));
        }
        finally { UnityEngine.Object.DestroyImmediate(go); }
    }

    [Test]
    public void ParametersUseAuthoredPowerReciprocalScaleAndNativeClipTransform()
    {
        var info = Layer(); info.filmPower = 1.3f; info.depthPower = 4f; info.DepthClip = 0.25f;
        info.FilmScale = new Vector2(2f, 4f); info.RollAngle = 90f;
        var block = new MaterialPropertyBlock();
        LiveFilmLayer.SetProperties(block, info, 1920, 1080);
        Assert.That(block.GetVector("_FilmPowerDepth"), Is.EqualTo(new Vector4(1.3f, 4f, 1.25f, 0f)));
        Assert.That(block.GetVector("_FilmScale"), Is.EqualTo(new Vector4(0.5f, 0.25f, 1f, 1f)));
        var roll = block.GetVector("_FilmRoll");
        Assert.That(roll.x, Is.EqualTo(1f).Within(0.00001f));
        Assert.That(roll.y, Is.EqualTo(0f).Within(0.00001f));
        Assert.That(roll.z, Is.EqualTo(16f / 9f).Within(0.00001f));
    }

    [TestCase(PostFilmMode.VignetteLerp, false)]
    [TestCase(PostFilmMode.VignetteLerp, true)]
    [TestCase(PostFilmMode.VignetteAdd, false)]
    [TestCase(PostFilmMode.VignetteAdd, true)]
    [TestCase(PostFilmMode.VignetteMul, false)]
    [TestCase(PostFilmMode.VignetteMul, true)]
    public void GpuMaskAndBlendMatchDecodedVariant(PostFilmMode mode, bool inverse)
    {
        var info = Layer(mode); info.inverseVignette = inverse;
        info.filmOffsetParam = new Vector2(0.15f, -0.2f);
        info.FilmScale = new Vector2(1.3f, 0.7f); info.RollAngle = 35f;
        info.depthPower = 2f;
        using (var gpu = new FilmFixture())
        {
            Color scene = new Color(0.3f, 0.4f, 0.5f, 0.6f);
            Color expected = Reference(scene, info, new Vector2(0.5f, 0.5f), 0.2f);
            AssertColor(gpu.Render(scene, info, 0.2f), expected);
        }
    }

    [Test]
    public void AddIsNotLerpAndSaturatesContributionNotScene()
    {
        var info = Layer(); info.filmPower = 2f; info.color0 = new Color(0.2f, 0.6f, 0.9f, 0f);
        using (var gpu = new FilmFixture())
            AssertColor(gpu.Render(new Color(0.5f, 0.5f, 0.5f, 0.6f), info, 0f), new Color(0.9f, 1.5f, 1.5f, 0.6f));
    }

    [TestCase(0.25f)]
    [TestCase(1.25f)]
    [TestCase(2f)]
    public void RawDepthClipUsesNativeComplementComparison(float depthClip)
    {
        var info = Layer(); info.depthPower = 2f; info.DepthClip = depthClip;
        Color scene = new Color(0.3f, 0.4f, 0.5f, 0.6f);
        using (var gpu = new FilmFixture())
            AssertColor(gpu.Render(scene, info, 0.25f), Reference(scene, info, new Vector2(0.5f, 0.5f), 0.25f));
    }

    [Test]
    public void ZeroOptionYUsesNativeFiniteRadialSentinel()
    {
        var info = Layer(); info.filmOptionParam.y = 0f;
        using (var gpu = new FilmFixture())
            AssertColor(gpu.Render(Color.black, info, 0f), Color.black);
    }

    private static Color Reference(Color scene, PostFilmUpdateInfo p, Vector2 uv, float rawDepth)
    {
        float sin = Mathf.Sin(p.RollAngle * Mathf.Deg2Rad), cos = Mathf.Cos(p.RollAngle * Mathf.Deg2Rad);
        Vector2 q = new Vector2((uv.x - 0.5f) / p.FilmScale.x, (uv.y - 0.5f) / p.FilmScale.y);
        q = new Vector2(q.x * cos - q.y * sin, q.x * sin + q.y * cos) + p.filmOffsetParam;
        float r = Mathf.Clamp01(4f * q.sqrMagnitude * p.filmOptionParam.x);
        if (p.filmOptionParam.y <= 0f) r = 0.0001f;
        r /= r + p.filmOptionParam.y * (1f - r);
        float depth = Mathf.Max(1f - rawDepth * p.depthPower, 0f);
        if (1f - depth < Mathf.Max(1.5f - p.DepthClip, 0f)) depth = 1f;
        float weight = (p.inverseVignette ? 1f - r : r) * depth * p.filmPower;
        for (int c = 0; c < 3; c++)
        {
            if (p.filmMode == PostFilmMode.VignetteAdd) scene[c] += Mathf.Clamp01(weight * p.color0[c]);
            else if (p.filmMode == PostFilmMode.VignetteMul) scene[c] += weight * (scene[c] * p.color0[c] - scene[c]);
            else scene[c] += weight * (p.color0[c] - scene[c]);
        }
        return scene;
    }

    private static void AssertColor(Color actual, Color expected)
    {
        for (int c = 0; c < 4; c++) Assert.That(actual[c], Is.EqualTo(expected[c]).Within(0.0003f), "channel " + c);
    }

    private sealed class FilmFixture : IDisposable
    {
        private readonly Material _material;
        private readonly Texture2D _source, _depth, _readback;
        private readonly RenderTexture _target;

        public FilmFixture()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)
                || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)) Assert.Ignore("Requires GPU float textures.");
            var shader = Shader.Find("Hidden/Gallop/LiveBloom");
            Assert.That(shader, Is.Not.Null);
            Assert.That(shader.isSupported, Is.True);
            _material = new Material(shader);
            _source = new Texture2D(3, 3, TextureFormat.RGBAFloat, false, true);
            _depth = new Texture2D(3, 3, TextureFormat.RGBAFloat, false, true);
            _readback = new Texture2D(3, 3, TextureFormat.RGBAFloat, false, true);
            _target = new RenderTexture(3, 3, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            _target.Create();
        }

        public Color Render(Color scene, PostFilmUpdateInfo info, float depth)
        {
            var colors = new Color[9]; var depths = new Color[9];
            for (int j = 0; j < 9; j++) { colors[j] = scene; depths[j] = new Color(depth, depth, depth, depth); }
            _source.SetPixels(colors); _source.Apply(false);
            _depth.SetPixels(depths); _depth.Apply(false);
            var properties = new MaterialPropertyBlock();
            properties.SetTexture("_BlitTexture", _source);
            properties.SetVector("_BlitScaleBias", new Vector4(1, 1, 0, 0));
            properties.SetVector("_SourceScaleBias", new Vector4(1, 1, 0, 0));
            properties.SetVector("_SourceTexelSize", new Vector4(1f / 3, 1f / 3, 3, 3));
            LiveFilmLayer.SetProperties(properties, info, 3, 3);
            var previousDepth = Shader.GetGlobalTexture("_CameraDepthTexture");
            var previousTarget = RenderTexture.active;
            try
            {
                using (var cmd = new CommandBuffer())
                {
                    cmd.SetRenderTarget(_target);
                    cmd.SetViewport(new Rect(0, 0, 3, 3));
                    cmd.SetGlobalTexture("_CameraDepthTexture", _depth);
                    CoreUtils.DrawFullScreen(cmd, _material, properties, (int)LiveBloomRenderFeature.NativePass.ColorVignette);
                    Graphics.ExecuteCommandBuffer(cmd);
                }
                RenderTexture.active = _target;
                _readback.ReadPixels(new Rect(0, 0, 3, 3), 0, 0); _readback.Apply(false);
                return _readback.GetPixel(1, 1);
            }
            finally { RenderTexture.active = previousTarget; Shader.SetGlobalTexture("_CameraDepthTexture", previousDepth); }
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
