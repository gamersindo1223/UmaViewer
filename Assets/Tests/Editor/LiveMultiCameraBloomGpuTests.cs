using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

// Isolated synthetic GPU contracts, not live/native reference-pixel acceptance.
// The production test temporarily installs ONLY in-memory pipeline clones and restores them.
// These tests prove camera delivery/bindings, NOT native combined DOF/film/quality parity.
// Uses the project's sequential runner; Unity's bundled NUnit lacks NonParallelizable.
public sealed class LiveMultiCameraBloomGpuTests
{
    [UnityTest]
    public IEnumerator ProductionFeatureUsesEachCameraOwnerAcrossRenderOrderResizeAndTeardown()
    {
        RequireGpu();
        using (var fixture = new PipelineFixture())
        {
            // Let the Editor create the temporary in-memory render pipeline. Main runs this in
            // an isolated test job; the audit agent must not invoke it in the occupied editor.
            yield return null;
            Assert.That(GraphicsSettings.currentRenderPipeline, Is.SameAs(fixture.Pipeline));
            var sourceA = fixture.Camera("Source A");
            var sourceB = fixture.Camera("Source B");
            var monitor = fixture.Camera("Unowned monitor sentinel");
            var destinationA = fixture.Target(32, 24);
            var destinationB = fixture.Target(27, 19);
            var originalA = sourceA.targetTexture;
            Color input = new Color(.5f, .375f, .25f, 1f);
            fixture.ClearColor(sourceA, input);
            fixture.ClearColor(sourceB, input);
            fixture.ClearColor(monitor, input);
            LiveBloomRenderFeature.Active = false;
            var baseline = fixture.Render(sourceA, destinationA);
            AssertRgb(baseline[baseline.Length / 2], input, .003f);

            // Global volume grade is deliberately hostile. A registered inset's custom post
            // still runs while native-independent URP volume post is disabled.
            fixture.PoisonVolume();
            using (var context = new LiveMultiCameraBloomContext(fixture.Owner, new[] { sourceA, sourceB }))
            {
                var a = Sample(.25f);
                var b = Sample(1f);
                context.Apply(ref a, 0); context.Apply(ref b, 1);
                LiveBloomRenderFeature.Active = true;
                LiveBloomRenderFeature.Threshold = 100;
                LiveBloomRenderFeature.Intensity = 0;
                LiveBloomRenderFeature.Dimmer = Color.black;
                LiveBloomRenderFeature.PostVigAdd = Color.magenta;
                LiveBloomRenderFeature.PostVigStrength = 100;
                LiveFilmLayer.Set(0, new PostFilmUpdateInfo
                {
                    filmMode = PostFilmMode.VignetteAdd, filmPower = 1, color0 = Color.red,
                    inverseVignette = true, FilmScale = Vector2.one, DepthClip = 2,
                    filmOptionParam = new Vector4(1, 1, 0, 0)
                });
                Assert.That(sourceA.GetUniversalAdditionalCameraData().renderPostProcessing, Is.False);
                Assert.That(sourceB.GetUniversalAdditionalCameraData().renderPostProcessing, Is.False);
                Assert.That(sourceA.enabled, Is.False, "Manual capture does not make source visibility a delivery gate.");

                var aFirst = fixture.Render(sourceA, destinationA);
                var bFirst = fixture.Render(sourceB, destinationB);
                // Reverse order with radically changed legacy statics; neither owner may read them.
                LiveBloomRenderFeature.Threshold = -50;
                LiveBloomRenderFeature.Intensity = 200;
                var bAgain = fixture.Render(sourceB, destinationB);
                var aAgain = fixture.Render(sourceA, destinationA);
                AssertUniform(aFirst, BloomOnly(input, a), .007f);
                AssertUniform(bFirst, BloomOnly(input, b), .007f);
                AssertImages(aAgain, aFirst, .0001f);
                AssertImages(bAgain, bFirst, .0001f);
                Assert.That(aFirst[0].r, Is.LessThan(bFirst[0].r - .05f));
                Assert.That(sourceA.targetTexture, Is.SameAs(originalA), "URP request restores the source target.");

                // No-main/default effect sampling for an unowned monitor with post disabled.
                AssertUniform(fixture.Render(monitor, destinationB), input, .003f);
                a.IsEnableBloom = false;
                a.isEnabledDiffusion = true; // Native non-DOF diffusion-alone selects None, not diffusion.
                context.Apply(ref a, 0);
                AssertUniform(fixture.Render(sourceA, destinationA), input, .003f);
                AssertUniform(fixture.Render(sourceB, destinationB), BloomOnly(input, b), .007f);
            }
            Assert.That(sourceA.GetComponent<LiveCameraBloomOwner>().TryGetSnapshot(out _), Is.False);
            AssertUniform(fixture.Render(sourceA, destinationA), input, .003f);
            using (var fresh = new LiveMultiCameraBloomContext(fixture.Owner, new[] { sourceA }))
            {
                AssertUniform(fixture.Render(sourceA, destinationA), input, .003f);
                Assert.That(sourceA.GetComponent<LiveCameraBloomOwner>().TryGetSnapshot(out var initial), Is.True);
                Assert.That(initial.IsEnableBloom, Is.False);
                Assert.That(initial.bloomDofWeight, Is.Zero);
            }
        }
    }

    [Test]
    public void QueuedDrawsSnapshotCameraWeightsModesAndNoLegacyFilmWithOneMaterial()
    {
        RequireGpu();
        using (var saved = new SavedBloomState())
        using (var fixture = new DrawFixture())
        {
            Color scene = new Color(.2f, .3f, .4f, .6f);
            Color bloom = new Color(.125f, .25f, .5f, .2f);
            var input = fixture.Solid(scene);
            var light = fixture.Solid(bloom);
            var targetA = fixture.Target(4, 4);
            var targetB = fixture.Target(4, 4);
            var properties = new MaterialPropertyBlock();
            properties.SetTexture("_BlitTexture", input);
            properties.SetTexture("_Bloom", light);
            properties.SetVector("_BlitScaleBias", new Vector4(1, 1, 0, 0));
            properties.SetVector("_SourceScaleBias", new Vector4(1, 1, 0, 0));
            properties.SetVector("_SourceTexelSize", new Vector4(.25f, .25f, 4, 4));
            LiveBloomRenderFeature.Dimmer = Color.black;
            LiveBloomRenderFeature.PostVigAdd = Color.magenta;
            LiveBloomRenderFeature.PostVigStrength = 100;
            var a = Sample(.25f); a.BloomBlendMode = 0;
            var b = Sample(1f); b.BloomBlendMode = 1;
            using (var command = new CommandBuffer())
            {
                LiveBloomRenderFeature.SetCompositeProperties(properties, a, true);
                fixture.Record(command, targetA, properties);
                LiveBloomRenderFeature.SetCompositeProperties(properties, b, true);
                fixture.Record(command, targetB, properties);
                properties.Clear();
                Graphics.ExecuteCommandBuffer(command);
            }
            var expectedA = scene;
            var expectedB = scene;
            for (int c = 0; c < 4; c++)
            {
                expectedA[c] = 1 - (1 - scene[c]) * (1 - bloom[c] * .25f);
                expectedB[c] = scene[c] + bloom[c];
            }
            AssertUniform(fixture.Read(targetA), expectedA, .0005f);
            AssertUniform(fixture.Read(targetB), expectedB, .0005f);
        }
    }

    private static PostEffectUpdateInfo_BloomDiffusion Sample(float weight)
    {
        var result = LiveMultiCameraBloomEvaluator.NativeDefault();
        result.IsEnableBloom = true;
        result.bloomDofWeight = weight;
        result.threshold = .125f;
        result.intensity = .5f;
        result.BloomBlurSize = 0;
        result.BloomBlendMode = 1;
        return result;
    }

    private static Color BloomOnly(Color scene, PostEffectUpdateInfo_BloomDiffusion value)
    {
        var result = scene;
        for (int c = 0; c < 3; c++)
            result[c] += Mathf.Max(scene[c] - value.threshold, 0) * value.intensity * value.bloomDofWeight;
        // The production feature uses a native LDR quarter target: allow <=.007 rounding,
        // not a pixel-fidelity tolerance against the game. The queued arithmetic test is tighter.
        return result;
    }

    private static void RequireGpu()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null
            || !SystemInfo.SupportsTextureFormat(TextureFormat.RGBAFloat)
            || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)
            || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))
            Assert.Ignore("Requires float/half GPU render targets; do not claim success from this skip.");
    }

    private static void AssertRgb(Color actual, Color expected, float tolerance)
    {
        for (int c = 0; c < 3; c++) Assert.That(actual[c], Is.EqualTo(expected[c]).Within(tolerance), "RGB channel " + c);
    }

    private static void AssertUniform(Color[] image, Color value, float tolerance)
    {
        foreach (var pixel in image) AssertRgb(pixel, value, tolerance);
    }

    private static void AssertImages(Color[] actual, Color[] expected, float tolerance)
    {
        Assert.That(actual.Length, Is.EqualTo(expected.Length));
        for (int i = 0; i < actual.Length; i++) AssertRgb(actual[i], expected[i], tolerance);
    }

    private sealed class SavedBloomState : IDisposable
    {
        private readonly Dictionary<FieldInfo, object> _fields = new Dictionary<FieldInfo, object>();
        private readonly PostFilmUpdateInfo[] _film = (PostFilmUpdateInfo[])LiveFilmLayer.Layers.Clone();
        private readonly bool[] _filmEnabled = (bool[])LiveFilmLayer.Enabled.Clone();
        public SavedBloomState()
        {
            foreach (var field in typeof(LiveBloomRenderFeature).GetFields(BindingFlags.Public | BindingFlags.Static))
                if (!field.IsLiteral && !field.IsInitOnly) _fields[field] = field.GetValue(null);
        }
        public void Dispose()
        {
            foreach (var field in _fields) field.Key.SetValue(null, field.Value);
            Array.Copy(_film, LiveFilmLayer.Layers, _film.Length);
            Array.Copy(_filmEnabled, LiveFilmLayer.Enabled, _filmEnabled.Length);
        }
    }

    private sealed class PipelineFixture : IDisposable
    {
        private readonly RenderPipelineAsset _previousDefault = GraphicsSettings.defaultRenderPipeline;
        private readonly RenderPipelineAsset _previousQuality = QualitySettings.renderPipeline;
        private readonly SavedBloomState _saved = new SavedBloomState();
        private readonly List<Object> _objects = new List<Object>();
        public readonly UniversalRenderPipelineAsset Pipeline;
        public readonly GameObject Owner;

        public PipelineFixture()
        {
            try
            {
                var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                Assert.That(template, Is.Not.Null, "Integration GPU test requires URP14.");
                var field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.That(field, Is.Not.Null);
                var templates = (ScriptableRendererData[])field.GetValue(template);
                UniversalRendererData source = null;
                foreach (var candidate in templates) if (candidate is UniversalRendererData found) { source = found; break; }
                Assert.That(source, Is.Not.Null);
                var data = Own(Object.Instantiate(source));
                data.rendererFeatures.Clear(); // Cloned serialized list only; never mutate source asset.
                data.intermediateTextureMode = IntermediateTextureMode.Always;
                var feature = Own(ScriptableObject.CreateInstance<LiveBloomRenderFeature>());
                feature.SetActive(true);
                data.rendererFeatures.Add(feature);
                Pipeline = Own(Object.Instantiate(template));
                // Instantiate may have built a renderer before the list replacement. Dispose
                // only renderers cached by this new clone, never template runtime instances.
                var destroyRenderers = typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.That(destroyRenderers, Is.Not.Null);
                destroyRenderers.Invoke(Pipeline, null);
                field.SetValue(Pipeline, new ScriptableRendererData[] { data });
                // Source asset may select a nonzero default renderer; clone contains just index0.
                var defaultIndex = typeof(UniversalRenderPipelineAsset).GetField("m_DefaultRendererIndex", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.That(defaultIndex, Is.Not.Null);
                defaultIndex.SetValue(Pipeline, 0);
                Pipeline.renderScale = 1f;
                QualitySettings.renderPipeline = Pipeline;
                GraphicsSettings.defaultRenderPipeline = Pipeline;
                Owner = Own(new GameObject("Temporary bloom GPU owner"));
                LiveFilmLayer.Clear();
            }
            catch { Dispose(); throw; }
        }

        private T Own<T>(T value) where T : Object
        {
            value.hideFlags = HideFlags.HideAndDontSave;
            _objects.Add(value);
            return value;
        }

        public Camera Camera(string name)
        {
            var camera = Own(new GameObject(name, typeof(Camera))).GetComponent<Camera>();
            camera.enabled = false;
            camera.cullingMask = 0;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.allowHDR = true;
            camera.allowMSAA = false;
            var additional = camera.GetUniversalAdditionalCameraData();
            additional.SetRenderer(0);
            additional.renderPostProcessing = false;
            return camera;
        }

        public void ClearColor(Camera camera, Color linear)
        {
            camera.backgroundColor = QualitySettings.activeColorSpace == ColorSpace.Linear ? linear.gamma : linear;
        }

        public void PoisonVolume()
        {
            var go = Own(new GameObject("Hostile main grade sentinel"));
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true; volume.priority = 1000000;
            var profile = Own(ScriptableObject.CreateInstance<VolumeProfile>());
            volume.sharedProfile = profile;
            var grade = profile.Add<ColorAdjustments>(true);
            grade.postExposure.Override(4);
            grade.colorFilter.Override(Color.red);
        }

        public RenderTexture Target(int width, int height)
        {
            var result = Own(new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear));
            Assert.That(result.Create(), Is.True);
            return result;
        }

        public Color[] Render(Camera camera, RenderTexture target)
        {
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
            Assert.That(RenderPipeline.SupportsRenderRequest(camera, request), Is.True);
            RenderPipeline.SubmitRenderRequest(camera, request);
            return ReadPixels(target);
        }

        public void Dispose()
        {
            QualitySettings.renderPipeline = _previousQuality;
            GraphicsSettings.defaultRenderPipeline = _previousDefault;
            for (int i = _objects.Count - 1; i >= 0; i--)
            {
                if (_objects[i] is RenderTexture texture) texture.Release();
                if (_objects[i] != null) Object.DestroyImmediate(_objects[i]);
            }
            _objects.Clear();
            _saved.Dispose();
        }
    }

    private sealed class DrawFixture : IDisposable
    {
        private readonly List<Object> _objects = new List<Object>();
        private readonly Material _material;
        public DrawFixture()
        {
            var shader = Shader.Find("Hidden/Gallop/LiveBloom");
            Assert.That(shader, Is.Not.Null); Assert.That(shader.isSupported, Is.True);
            _material = new Material(shader); _objects.Add(_material);
        }
        public Texture2D Solid(Color value)
        {
            var result = new Texture2D(4, 4, TextureFormat.RGBAFloat, false, true);
            _objects.Add(result);
            var pixels = new Color[16]; for (int i = 0; i < pixels.Length; i++) pixels[i] = value;
            result.SetPixels(pixels); result.Apply(false); return result;
        }
        public RenderTexture Target(int width, int height)
        {
            var result = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            _objects.Add(result); Assert.That(result.Create(), Is.True); return result;
        }
        public void Record(CommandBuffer command, RenderTexture target, MaterialPropertyBlock properties)
        {
            command.SetRenderTarget(target); command.SetViewport(new Rect(0, 0, target.width, target.height));
            CoreUtils.DrawFullScreen(command, _material, properties, (int)LiveBloomRenderFeature.NativePass.CompositeBloom);
        }
        public Color[] Read(RenderTexture target) { return ReadPixels(target); }
        public void Dispose()
        {
            for (int i = _objects.Count - 1; i >= 0; i--)
            {
                if (_objects[i] is RenderTexture texture) texture.Release();
                Object.DestroyImmediate(_objects[i]);
            }
        }
    }

    private static Color[] ReadPixels(RenderTexture target)
    {
        var old = RenderTexture.active;
        var texture = new Texture2D(target.width, target.height, TextureFormat.RGBAFloat, false, true);
        try
        {
            RenderTexture.active = target;
            texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); texture.Apply(false);
            return texture.GetPixels();
        }
        finally { RenderTexture.active = old; Object.DestroyImmediate(texture); }
    }
}
