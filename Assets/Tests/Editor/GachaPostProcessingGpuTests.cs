using System;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

// Analytic regression vectors from the decoded programs, not an engine/reference fidelity claim.
// Main owns execution and reference-frame comparisons; these tests are not run by the implementation agent.
public class GachaPostProcessingGpuTests
{
    [TestCase(1)]
    [TestCase(2)]
    public void GradientUsesAllFourRgbaCornersRotationAndSquaredDepthForAdd(int mode)
    {
        using (var gpu = new Fixture())
        {
            var film = Film(mode); film.RollAngle = 31; film.filmOffsetParam = new Vector2(-0.11f, 0.18f);
            film.FilmScale = new Vector2(9, 0.17f); // Modes 1/2 deliberately do not read scale or aspect.
            film.depthPower = 1.5f;
            var source = new Color(0.27f, 0.51f, 0.83f, 0.37f);
            var actual = gpu.RenderFilm(source, film, 0.23f);
            AssertImage(actual, (uv) => FilmReference(source, film, uv, 0.23f, Fixture.Width / (float)Fixture.Height));
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void ModeNineIsPiecewiseOverlayNotScreenAndDoesNotUseColorAlpha(bool inverse)
    {
        using (var gpu = new Fixture())
        {
            var film = Film(9); film.inverseVignette = inverse; film.filmPower = 3.5f;
            film.color0 = new Color(0.17f, 0.73f, 0.29f, 0); // Real gate timelines use alpha=0 here.
            film.filmOffsetParam = new Vector2(0.23f, -0.34f); film.RollAngle = 27;
            film.FilmScale = new Vector2(1.7f, 0.63f); film.depthPower = 0.6f;
            var source = new Color(0.21f, 0.5f, 0.81f, 0.43f);
            var actual = gpu.RenderFilm(source, film, 0.31f);
            AssertImage(actual, (uv) => FilmReference(source, film, uv, 0.31f, Fixture.Width / (float)Fixture.Height));
        }
    }

    [TestCase(4)]
    [TestCase(5)]
    [TestCase(6)]
    public void ExistingVignetteModesStayInTheSameOrderedGachaAdapter(int mode)
    {
        using (var gpu = new Fixture())
        {
            var film = Film(mode); film.inverseVignette = true;
            film.FilmScale = new Vector2(1.2f, 0.8f); film.RollAngle = 18; film.depthPower = 1.1f;
            var source = new Color(0.18f, 0.47f, 0.71f, 0.39f);
            AssertImage(gpu.RenderFilm(source, film, 0.22f),
                (uv) => FilmReference(source, film, uv, 0.22f, Fixture.Width / (float)Fixture.Height));
        }
    }

    [Test]
    public void AddSaturatesContributionNotSourceAndVignettePowerIsNotClamped()
    {
        using (var gpu = new Fixture())
        {
            var film = Film(2); film.filmPower = 8;
            film.color0 = film.color1 = film.color2 = film.color3 = new Color(1.7f, -2, 0.07f, 1);
            var source = new Color(0.2f, 0.6f, 0.4f, 0.5f);
            AssertImage(gpu.RenderFilm(source, film, 0), _ => new Color(1.2f, 0.6f, 0.96f, 0.5f));
            film = Film(9); film.color0 = new Color(0.9f, 0.8f, 0.7f, 0); film.filmPower = 4;
            film.inverseVignette = true;
            AssertImage(gpu.RenderFilm(source, film, 0),
                uv => FilmReference(source, film, uv, 0, Fixture.Width / (float)Fixture.Height));
        }
    }

    [TestCase(0.25f)]
    [TestCase(2f)]
    public void DepthClipUsesStrictComplementTestAndRawDepth(float clip)
    {
        using (var gpu = new Fixture())
        {
            var film = Film(1); film.depthPower = 2; film.DepthClip = clip;
            var scene = new Color(0.3f, 0.4f, 0.5f, 0.6f);
            AssertImage(gpu.RenderFilm(scene, film, 0.2f),
                uv => FilmReference(scene, film, uv, 0.2f, Fixture.Width / (float)Fixture.Height));
        }
    }

    [TestCase(0f)]
    [TestCase(1f)]
    [TestCase(1.7f)]
    public void CurveLookupUsesByteLutAtNativeCoordinatesBeforeSaturation(float saturation)
    {
        using (var gpu = new Fixture())
        {
            var sample = new GachaPostProcessingState.ColorCorrectionSample(true, saturation,
                AnimationCurve.Linear(0, 0, 1, 1), AnimationCurve.Linear(0, 1, 1, 0),
                new AnimationCurve(new Keyframe(0, 0, 0.2f, 0.2f), new Keyframe(1, 1, 0.4f, 0.4f)));
            var source = new Color(0.5f, 0.23f, 0.73f, 0.41f);
            var pixels = new Color32[1024]; GachaPostProcessingState.WriteCurvePixels(sample, pixels);
            var expected = CorrectionReference(source, pixels, saturation);
            AssertImage(gpu.RenderCorrection(source, sample), _ => expected);
        }
    }

    [Test]
    public void IdentityLutDoesNotBypassNativeQuantizationAndClampsHdrLookupOnly()
    {
        using (var gpu = new Fixture())
        {
            var identity = AnimationCurve.Linear(0, 0, 1, 1);
            var sample = new GachaPostProcessingState.ColorCorrectionSample(true, 1, identity, identity, identity);
            var scene = new Color(2, -0.3f, 0.5f, 0.37f);
            var expected = new Color(254f / 255, 0, 126.5f / 255, 0.37f);
            AssertImage(gpu.RenderCorrection(scene, sample), _ => expected);
        }
    }

    [Test]
    public void ThreeSlotsThenCorrectionCaptureIndependentBindingsInOneCommandBuffer()
    {
        using (var gpu = new Fixture())
        {
            var films = new[] { Film(1), Film(9), Film(2) };
            films[1].inverseVignette = true;
            var identity = AnimationCurve.Linear(0, 0, 1, 1);
            var correction = new GachaPostProcessingState.ColorCorrectionSample(true, 0.73f, identity, identity, identity);
            var scene = new Color(0.17f, 0.31f, 0.49f, 0.63f);
            var lut = new Color32[1024]; GachaPostProcessingState.WriteCurvePixels(correction, lut);
            AssertImage(gpu.RenderChain(scene, films, correction), uv =>
            {
                Color c = scene;
                foreach (var film in films) c = FilmReference(c, film, uv, 0, Fixture.Width / (float)Fixture.Height);
                return CorrectionReference(c, lut, correction.Saturation);
            });
        }
    }

    private static Color CorrectionReference(Color scene, Color32[] lut, float saturation)
    {
        var corrected = new Color(SampleLut(scene.r, 0, lut), SampleLut(scene.g, 1, lut), SampleLut(scene.b, 2, lut), scene.a);
        float lum = corrected.r * 0.2126729041337967f + corrected.g * 0.7151522040367126f + corrected.b * 0.07217500358819962f;
        for (int c = 0; c < 3; c++) corrected[c] = lum + saturation * (corrected[c] - lum);
        return corrected;
    }

    private static float SampleLut(float channel, int row, Color32[] lut)
    {
        float x = channel * 256 - 0.5f;
        int lo = Mathf.FloorToInt(x);
        float a = lut[row * 256 + Mathf.Clamp(lo, 0, 255)].r / 255f;
        float b = lut[row * 256 + Mathf.Clamp(lo + 1, 0, 255)].r / 255f;
        return Mathf.LerpUnclamped(a, b, x - lo);
    }

    private static Color FilmReference(Color scene, PostFilmUpdateInfo film, Vector2 uv, float rawDepth, float aspect)
    {
        // Direct translation of PS 114/119/154 arithmetic; different structure from the HLSL branches.
        float depth = Mathf.Max(1 - rawDepth * film.depthPower, 0);
        if (1 - depth < Mathf.Max(1.5f - film.DepthClip, 0)) depth = 1;
        float sin = Mathf.Sin(film.RollAngle * Mathf.Deg2Rad), cos = Mathf.Cos(film.RollAngle * Mathf.Deg2Rad);
        if ((int)film.filmMode == 1 || (int)film.filmMode == 2)
        {
            var p = uv - Vector2.one * 0.5f;
            float x = Mathf.Clamp01(p.x * cos - p.y * sin + 0.5f + film.filmOffsetParam.x);
            float y = Mathf.Clamp01(p.x * sin + p.y * cos + 0.5f + film.filmOffsetParam.y);
            var top = Color.LerpUnclamped(film.color0, film.color1, x);
            var bottom = Color.LerpUnclamped(film.color2, film.color3, x);
            var gradient = Color.LerpUnclamped(bottom, top, y);
            for (int c = 0; c < 3; c++)
            {
                float contribution = gradient[c] * depth;
                float weight = gradient.a * depth * film.filmPower;
                scene[c] = (int)film.filmMode == 1 ? scene[c] + weight * (contribution - scene[c])
                    : scene[c] + Mathf.Clamp01(contribution * weight);
            }
            return scene;
        }
        var scaled = new Vector2((uv.x - 0.5f) * aspect / film.FilmScale.x, (uv.y - 0.5f) / film.FilmScale.y);
        var q = new Vector2((scaled.x * cos - scaled.y * sin) / aspect, scaled.x * sin + scaled.y * cos) + film.filmOffsetParam;
        float radial = Mathf.Clamp01(q.sqrMagnitude * 4 * film.filmOptionParam.x);
        if (film.filmOptionParam.y <= 0) radial = 0.0001f;
        radial /= radial + film.filmOptionParam.y * (1 - radial);
        float amount = (film.inverseVignette ? 1 - radial : radial) * depth * film.filmPower;
        for (int c = 0; c < 3; c++)
        {
            float before = scene[c];
            switch ((int)film.filmMode)
            {
                case 4: scene[c] += amount * (film.color0[c] - before); break;
                case 5: scene[c] += Mathf.Clamp01(amount * film.color0[c]); break;
                case 6: scene[c] += amount * (before * film.color0[c] - before); break;
                case 9:
                    float blend = before < 0.5f ? 2 * before * film.color0[c] : 1 - 2 * (1 - before) * (1 - film.color0[c]);
                    scene[c] += amount * (blend - before); break;
            }
        }
        return scene;
    }

    private static PostFilmUpdateInfo Film(int mode) => new PostFilmUpdateInfo
    {
        filmMode = (PostFilmMode)mode, filmPower = 0.8f, FilmScale = Vector2.one, DepthClip = 2,
        color0 = new Color(0.2f, 0.8f, 0.3f, 0.7f), color1 = new Color(0.7f, 0.3f, 0.9f, 0.2f),
        color2 = new Color(0.6f, 0.1f, 0.2f, 0.4f), color3 = new Color(0.1f, 0.6f, 0.4f, 0.9f),
        filmOptionParam = new Vector4(0.7f, 0.4f, 0, 0)
    };

    private static void AssertImage(Color[] actual, Func<Vector2, Color> expected)
    {
        for (int y = 0; y < Fixture.Height; y++) for (int x = 0; x < Fixture.Width; x++)
        {
            var uv = new Vector2((x + 0.5f) / Fixture.Width, (y + 0.5f) / Fixture.Height);
            // Core's full-screen triangle and RenderTexture readback already agree in this
            // DrawFullScreen fixture. An extra API-based Y flip inverted the analytic reference
            // (D3D11 observed first-row u=.5/7,v=.5/5), not the shader output.
            var wanted = expected(uv);
            for (int c = 0; c < 4; c++)
                Assert.That(actual[y * Fixture.Width + x][c], Is.EqualTo(wanted[c]).Within(0.0004f), $"pixel {x},{y}, channel {c}");
        }
    }

    private sealed class Fixture : IDisposable
    {
        public const int Width = 7, Height = 5;
        private readonly Material _material;
        private readonly Texture2D _scene, _depth, _readback, _curves;
        private readonly RenderTexture _a, _b;
        private readonly MaterialPropertyBlock _properties = new MaterialPropertyBlock();

        public Fixture()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)
                || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)) Assert.Ignore("Requires GPU float textures.");
            var shader = Resources.Load<Shader>(GachaPostProcessingRenderFeature.ShaderResourcePath);
            Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
            _material = new Material(shader);
            _scene = new Texture2D(Width, Height, TextureFormat.RGBAFloat, false, true);
            _depth = new Texture2D(Width, Height, TextureFormat.RGBAFloat, false, true);
            _readback = new Texture2D(Width, Height, TextureFormat.RGBAFloat, false, true);
            _curves = GachaPostProcessingState.CreateCurveTexture();
            // Float targets isolate shader arithmetic; adapter target-format behavior has a separate test.
            _a = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            _b = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            _a.Create(); _b.Create();
        }

        public Color[] RenderFilm(Color scene, PostFilmUpdateInfo film, float depth)
            => Render(scene, new[] { film }, null, depth);
        public Color[] RenderCorrection(Color scene, GachaPostProcessingState.ColorCorrectionSample correction)
            => Render(scene, Array.Empty<PostFilmUpdateInfo>(), correction, 0);
        public Color[] RenderChain(Color scene, PostFilmUpdateInfo[] films, GachaPostProcessingState.ColorCorrectionSample correction)
            => Render(scene, films, correction, 0);

        private void Bind(Texture source)
        {
            _properties.Clear();
            _properties.SetTexture("_BlitTexture", source);
            _properties.SetVector("_BlitScaleBias", new Vector4(1, 1, 0, 0));
            _properties.SetVector("_GachaSourceScaleBias", new Vector4(1, 1, 0, 0));
            _properties.SetVector("_GachaDepthScaleBias", new Vector4(1, 1, 0, 0));
            _properties.SetVector("_GlobalScreenUVScrollParam", Vector4.zero);
            _properties.SetVector("_GachaSourceTexelSize", new Vector4(1f / Width, 1f / Height, Width, Height));
        }

        private Color[] Render(Color scene, PostFilmUpdateInfo[] films,
            GachaPostProcessingState.ColorCorrectionSample? correction, float depth)
        {
            var colors = new Color[Width * Height]; var depths = new Color[colors.Length];
            for (int i = 0; i < colors.Length; i++) { colors[i] = scene; depths[i] = new Color(depth, depth, depth, depth); }
            _scene.SetPixels(colors); _scene.Apply(false); _depth.SetPixels(depths); _depth.Apply(false);
            if (correction.HasValue)
            {
                var lut = new Color32[1024]; GachaPostProcessingState.WriteCurvePixels(correction.Value, lut);
                _curves.SetPixels32(lut); _curves.Apply(false);
            }
            var oldDepth = Shader.GetGlobalTexture("_CameraDepthTexture");
            var oldTarget = RenderTexture.active;
            Texture source = _scene;
            try
            {
                using (var cmd = new CommandBuffer())
                {
                    cmd.SetGlobalTexture("_CameraDepthTexture", _depth);
                    foreach (var film in films)
                    {
                        var target = source == _a ? _b : _a;
                        Bind(source);
                        GachaPostProcessingState.SetFilmProperties(_properties, film, Width, Height);
                        cmd.SetRenderTarget(target); cmd.SetViewport(new Rect(0, 0, Width, Height));
                        CoreUtils.DrawFullScreen(cmd, _material, _properties, GachaPostProcessingRenderFeature.FilmShaderPass);
                        source = target;
                    }
                    if (correction.HasValue)
                    {
                        var target = source == _a ? _b : _a;
                        Bind(source); _properties.SetTexture("_GachaRgbCurves", _curves);
                        _properties.SetFloat("_GachaSaturation", correction.Value.Saturation);
                        cmd.SetRenderTarget(target); cmd.SetViewport(new Rect(0, 0, Width, Height));
                        CoreUtils.DrawFullScreen(cmd, _material, _properties, GachaPostProcessingRenderFeature.ColorCorrectionShaderPass);
                        source = target;
                    }
                    Graphics.ExecuteCommandBuffer(cmd);
                }
                RenderTexture.active = (RenderTexture)source;
                _readback.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); _readback.Apply(false);
                return _readback.GetPixels();
            }
            finally { RenderTexture.active = oldTarget; Shader.SetGlobalTexture("_CameraDepthTexture", oldDepth); }
        }

        public void Dispose()
        {
            _a.Release(); _b.Release();
            UnityEngine.Object.DestroyImmediate(_a); UnityEngine.Object.DestroyImmediate(_b);
            UnityEngine.Object.DestroyImmediate(_scene); UnityEngine.Object.DestroyImmediate(_depth);
            UnityEngine.Object.DestroyImmediate(_readback); UnityEngine.Object.DestroyImmediate(_curves);
            UnityEngine.Object.DestroyImmediate(_material);
        }
    }
}
