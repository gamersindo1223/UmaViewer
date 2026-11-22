using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AnimateToUnity;
using Gallop.CutIn.Cutt;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synchronous lifecycle regressions, not pixel tests. The stub renderer uses the real URP 14
    // ScriptableRenderer constructor/Dispose and asset GetRenderer/SetDirty paths. The event bridge
    // dispatches the real beginCameraRendering event, but never renders or advances a player loop.
    public class GachaRendererLifecycleTests
    {
        const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        [TestCase(false)]
        [TestCase(true)]
        public void RendererReplacementPreservesPayloadAndRebindsBeforeTargetPasses(bool destroyAllRenderers)
        {
            using (var f = new Fixture(shaderOverride: true))
            {
                var old = f.Renderer;
                var oldFeatures = f.RuntimeFeatures(old);
                var oldFilm = f.Film(old);
                var oldOverlay = f.OverlayFeature(old);
                var projection = f.Overlay.ProjectionCamera;
                var draws = Field<IList>(f.Overlay, "draws");
                var state = f.Presentation.PostProcessing;
                var film = state.GetFilm(0);
                var redCurve = state.ColorCorrection.Red;

                // CreatePipeline starts with this exact DestroyRenderers call. The other case
                // exercises a real per-renderer invalidation without constructing a global pipeline.
                if (destroyAllRenderers) f.Pipeline.ReleaseOwnedRenderers();
                else f.FirstData.SetDirty();
                var replacement = f.Renderer;
                Assert.That(replacement, Is.Not.SameAs(old));
                Assert.That(old.Disposed, Is.True);
                Assert.That(oldFilm.IsInstalled, Is.False);
                Assert.That(Field<object>(oldOverlay, "owner"), Is.Null);
                Assert.That(Field<object>(oldOverlay, "pass"), Is.Null);
                Assert.That(f.Presentation.IsPostProcessingInstalled, Is.False);
                Assert.That(f.RuntimeFeatures(replacement).Count, Is.EqualTo(2));

                EventBridge.Notify(f.Camera);

                f.AssertInstalled(replacement);
                Assert.That(f.Film(replacement), Is.Not.SameAs(oldFilm));
                Assert.That(f.OverlayFeature(replacement), Is.Not.SameAs(oldOverlay));
                Assert.That(oldFeatures.Count, Is.EqualTo(2), "Detach stale entries outside renderer.Dispose's iteration.");
                Assert.That(f.Overlay.ProjectionCamera, Is.SameAs(projection));
                Assert.That(f.Overlay.Visible, Is.True);
                Assert.That(Field<IList>(f.Overlay, "draws"), Is.SameAs(draws));
                Assert.That(draws.Count, Is.EqualTo(1));
                Assert.That(Field<Mesh>(draws[0], "Mesh"), Is.SameAs(f.Mesh));
                Assert.That(Field<MaterialPropertyBlock>(draws[0], "Properties"), Is.SameAs(f.DrawProperties));
                Assert.That(f.Presentation.PostProcessing, Is.SameAs(state));
                Assert.That(state.GetFilm(0), Is.EqualTo(film));
                Assert.That(state.ColorCorrection.Red, Is.SameAs(redCurve));
                Assert.That(state.ColorCorrection.Saturation, Is.EqualTo(0.7f));
                foreach (var feature in f.PostFeatures(replacement))
                    Assert.That(Field<Material>(feature, "_material").shader, Is.SameAs(f.PostShader),
                        "Rebinding must retain the explicitly supplied shader.");
            }
        }

        [Test]
        public void SwitchingRendererWhileOldRemainsAliveMovesExactlyThreeFeatures()
        {
            using (var f = new Fixture())
            {
                var old = f.Renderer;
                var oldFilm = f.Film(old);
                f.CameraData.SetRenderer(1);
                var replacement = f.Renderer;
                Assert.That(old.Disposed, Is.False);
                Assert.That(oldFilm.IsInstalled, Is.True, "The old list is still alive; health alone is insufficient.");
                Assert.That(oldFilm.IsInstalledOn(replacement), Is.False);

                EventBridge.Notify(f.Camera);

                f.AssertInstalled(replacement);
                Assert.That(old.Disposed, Is.False, "Changing a camera's renderer does not dispose the other renderer.");
                Assert.That(f.RuntimeFeatures(old).Count, Is.EqualTo(2));
                Assert.That(f.Film(replacement), Is.Not.SameAs(oldFilm));
                Assert.That(f.FirstData.rendererFeatures, Is.Empty);
                Assert.That(f.SecondData.rendererFeatures, Is.Empty, "Runtime installation must not edit renderer data.");
            }
        }

        [Test]
        public void UnrelatedCameraDoesNotRepairAndRepeatedTargetCallbacksDoNotDuplicate()
        {
            using (var f = new Fixture())
            {
                f.FirstData.SetDirty();
                var replacement = f.Renderer;
                EventBridge.Notify(f.OtherCamera);
                Assert.That(f.RuntimeFeatures(replacement).Count, Is.EqualTo(2));
                Assert.That(f.Presentation.IsPostProcessingInstalled, Is.False);

                EventBridge.Notify(f.Camera);
                var expected = f.RuntimeFeatures(replacement).ToArray();
                for (int i = 0; i < 3; i++) EventBridge.Notify(f.Camera);
                f.AssertInstalled(replacement);
                CollectionAssert.AreEqual(expected, f.RuntimeFeatures(replacement));
            }
        }

        [Test]
        public void OwnerDisposalUnsubscribesAndCannotRecreateFeatures()
        {
            using (var f = new Fixture())
            {
                var renderer = f.Renderer;
                f.Overlay.Dispose(); f.Overlay.Dispose();
                f.Presentation.Dispose(); f.Presentation.Dispose();
                Assert.That(f.RuntimeFeatures(renderer).Count, Is.EqualTo(2));
                f.FirstData.SetDirty();
                renderer = f.Renderer;
                EventBridge.Notify(f.Camera);
                EventBridge.Notify(f.OtherCamera);
                Assert.That(f.RuntimeFeatures(renderer).Count, Is.EqualTo(2));
                Assert.That(f.Presentation.IsPostProcessingInstalled, Is.False);
                Assert.That(f.Overlay.ProjectionCamera == null, Is.True);
                Assert.Throws<ObjectDisposedException>(() => f.Overlay.BeginFrame(Vector2.one));
                Assert.Throws<ObjectDisposedException>(() => f.Presentation.InstallPostProcessing());
            }
        }

        [Test]
        public void RendererDisposalDoesNotMutateEnumerationOrSkipFollowingFeatures()
        {
            using (var f = new Fixture())
            {
                var old = f.Renderer;
                var list = f.RuntimeFeatures(old);
                var probes = new List<DisposalProbe>();
                foreach (var feature in list.Where(x => x is GachaPostProcessingRenderFeature || x == f.OverlayFeature(old)).ToArray())
                {
                    var probe = f.Own(ScriptableObject.CreateInstance<DisposalProbe>());
                    probes.Add(probe);
                    list.Insert(list.IndexOf(feature) + 1, probe);
                }
                Assert.That(probes.Count, Is.EqualTo(3));
                var before = list.ToArray();
                f.FirstData.SetDirty();
                var replacement = f.Renderer;
                Assert.That(old.Disposed, Is.True);
                Assert.That(replacement, Is.Not.SameAs(old));
                CollectionAssert.AreEqual(before, list, "Dispose(bool) must not remove a feature during URP's indexed loop.");
                foreach (var probe in probes) Assert.That(probe.DisposeCount, Is.EqualTo(1));
                Assert.That(f.Overlay.Visible, Is.True, "Renderer lifetime must not dispose the presentation owner.");
                Assert.That(f.Presentation.PostProcessing.HasWork, Is.True);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void EvaluateRepairsBeforeFallbackAndMissingAdapterWarning(bool switchToLiveRenderer)
        {
            using (var f = new Fixture())
            {
                var sheet = f.PostSheet();
                f.Presentation.Evaluate(null, sheet, 0, Array.Empty<UmaContainerCharacter>());
                var old = f.Renderer;
                if (switchToLiveRenderer) f.CameraData.SetRenderer(1);
                else f.FirstData.SetDirty();
                var replacement = f.Renderer;
                Assert.That(replacement, Is.Not.SameAs(old));
                LiveFilmLayer.Set(0, f.SyntheticFilm);
                Assert.That(LiveFilmLayer.Enabled[0], Is.True);
                f.Warnings.Clear();

                // No begin-camera event: session evaluation itself must repair before testing
                // IsPostProcessingInstalled or publishing the legacy live-film fallback.
                f.Presentation.Evaluate(null, sheet, 0.1f, Array.Empty<UmaContainerCharacter>());

                Assert.That(f.Presentation.IsPostProcessingInstalled, Is.True);
                Assert.That(f.PostFeatures(replacement).Length, Is.EqualTo(2));
                Assert.That(f.Film(replacement).IsInstalledOn(replacement), Is.True);
                Assert.That(LiveFilmLayer.Enabled, Is.EqualTo(new[] { false, false, false }));
                Assert.That(f.Presentation.PostProcessing.HasFilm, Is.True);
                Assert.That(f.Presentation.PostProcessing.HasColorCorrection, Is.True);
                Assert.That(f.Warnings.Any(w => w.Contains("InstallPostProcessing") || w.Contains("not rendered by LiveFilmLayer")), Is.False);
            }
        }

        [Test]
        public void UnrequestedPostProcessingIsNotActivatedByEvaluateOrRendering()
        {
            using (var f = new Fixture(optIn: false))
            {
                f.Presentation.Evaluate(null, null, 0, Array.Empty<UmaContainerCharacter>());
                EventBridge.Notify(f.Camera);
                Assert.That(f.PostFeatures(f.Renderer), Is.Empty);
                f.FirstData.SetDirty();
                var replacement = f.Renderer;
                f.Presentation.Evaluate(null, null, 0, Array.Empty<UmaContainerCharacter>());
                EventBridge.Notify(f.Camera);
                Assert.That(f.PostFeatures(replacement), Is.Empty);
                Assert.That(f.RuntimeFeatures(replacement).Count, Is.EqualTo(3), "Only the opted-in overlay returns.");
                Assert.That(f.Presentation.IsPostProcessingInstalled, Is.False);
            }
        }

        [Test]
        public void DisposedFeaturesOnSameRendererAreReplacedNotResurrected()
        {
            using (var f = new Fixture())
            {
                var renderer = f.Renderer;
                var film = f.Film(renderer);
                var overlay = f.OverlayFeature(renderer);
                film.Dispose(); overlay.Dispose();
                Assert.That(renderer.Disposed, Is.False);
                Assert.That(film.IsInstalled, Is.False);
                EventBridge.Notify(f.Camera);
                f.AssertInstalled(renderer);
                Assert.That(f.Renderer, Is.SameAs(renderer));
                Assert.That(f.Film(renderer), Is.Not.SameAs(film));
                Assert.That(f.OverlayFeature(renderer), Is.Not.SameAs(overlay));
            }
        }

        [Test]
        public void IsInstalledOnDoesNotCreateOrInvalidateARenderer()
        {
            using (var f = new Fixture())
            {
                var renderer = f.Renderer;
                var film = f.Film(renderer);
                int creations = f.FirstData.Created.Count;
                f.FirstData.SetDirty();
                Assert.That(film.IsInstalledOn(renderer), Is.True);
                Assert.That(film.IsInstalledOn(null), Is.False);
                Assert.That(f.FirstData.Created.Count, Is.EqualTo(creations));
                Assert.That(renderer.Disposed, Is.False, "A health query must not call camera.scriptableRenderer/GetRenderer.");
            }
        }

        static T Field<T>(object owner, string name)
        {
            var field = owner.GetType().GetField(name, InstanceFields);
            Assert.That(field, Is.Not.Null, "Fixture field missing: " + name);
            return (T)field.GetValue(owner);
        }

        sealed class Fixture : IDisposable
        {
            readonly RenderPipelineAsset previousGraphics = GraphicsSettings.defaultRenderPipeline;
            readonly RenderPipelineAsset previousQuality = QualitySettings.renderPipeline;
            readonly List<Object> owned = new List<Object>();
            bool disposed;
            public OwnedPipelineAsset Pipeline;
            public StubRendererData FirstData, SecondData;
            public Camera Camera, OtherCamera;
            public UniversalAdditionalCameraData CameraData;
            public AnCameraOverlay Overlay;
            public GachaPresentation Presentation;
            public Shader PostShader;
            public Mesh Mesh;
            public readonly MaterialPropertyBlock DrawProperties = new MaterialPropertyBlock();
            public readonly List<string> Warnings = new List<string>();
            public StubRenderer Renderer => (StubRenderer)CameraData.scriptableRenderer;
            public readonly PostFilmUpdateInfo SyntheticFilm = new PostFilmUpdateInfo
            {
                filmMode = PostFilmMode.VignetteLerp, filmPower = 0.6f, FilmScale = Vector2.one,
                color0 = Color.red, color1 = Color.green, color2 = Color.blue, color3 = Color.white
            };

            public Fixture(bool optIn = true, bool shaderOverride = false)
            {
                try
                {
                    FirstData = Own(ScriptableObject.CreateInstance<StubRendererData>());
                    SecondData = Own(ScriptableObject.CreateInstance<StubRendererData>());
                    SecondData.ReverseCompositeOrder = true;
                    FirstData.debugShaders = new ScriptableRendererData.DebugShaderResources();
                    SecondData.debugShaders = new ScriptableRendererData.DebugShaderResources();
                    Pipeline = Own(ScriptableObject.CreateInstance<OwnedPipelineAsset>());
                    typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", InstanceFields)
                        .SetValue(Pipeline, new ScriptableRendererData[] { FirstData, SecondData });
                    QualitySettings.renderPipeline = null;
                    GraphicsSettings.defaultRenderPipeline = Pipeline;
                    Assert.That(UniversalRenderPipeline.asset, Is.SameAs(Pipeline));

                    Camera = Own(new GameObject("Owned gacha lifecycle camera", typeof(Camera))).GetComponent<Camera>();
                    Camera.enabled = false; Camera.aspect = 16f / 9f;
                    CameraData = Camera.GetUniversalAdditionalCameraData();
                    CameraData.SetRenderer(0); CameraData.renderPostProcessing = true;
                    OtherCamera = Own(new GameObject("Unrelated lifecycle camera", typeof(Camera))).GetComponent<Camera>();
                    OtherCamera.enabled = false;
                    var light = Own(new GameObject("Owned lifecycle light", typeof(Light))).GetComponent<Light>();
                    light.type = LightType.Directional;
                    Presentation = new GachaPresentation(Camera, Warnings.Add, light);
                    PostShader = shaderOverride ? Shader.Find("Sprites/Default")
                        : Resources.Load<Shader>(GachaPostProcessingRenderFeature.ShaderResourcePath);
                    Assert.That(PostShader, Is.Not.Null);
                    Assert.That(PostShader.isSupported, Is.True, "Lifecycle fixture requires a supported shader, not native game data.");
                    if (optIn) Assert.That(Presentation.InstallPostProcessing(PostShader), Is.True);
                    Presentation.PostProcessing.SetFilm(0, SyntheticFilm);
                    var curve = AnimationCurve.Linear(0, 0, 1, 1);
                    Presentation.PostProcessing.SetColorCorrection(new GachaPostProcessingState.ColorCorrectionSample(true, 0.7f, curve, curve, curve));

                    // Deliberately synthetic projection: these tests verify lifetime, not authored camera values.
                    var settings = new AnNativeUiCameraSettings();
                    Set(settings, nameof(settings.Near), 0.1f); Set(settings, nameof(settings.Far), 50f);
                    Set(settings, nameof(settings.OrthographicSize), 3f); Set(settings, nameof(settings.CullingMask), -1);
                    Set(settings, nameof(settings.LocalPosition), new Vector3(2, 3, -10));
                    Set(settings, nameof(settings.LocalRotation), Quaternion.identity);
                    Overlay = new AnCameraOverlay(Camera, settings);
                    Mesh = Own(new Mesh());
                    Mesh.vertices = new[] { Vector3.zero, Vector3.right, Vector3.up };
                    Mesh.triangles = new[] { 0, 1, 2 };
                    var material = Own(new Material(PostShader));
                    DrawProperties.SetFloat("_LifecycleSentinel", 0.4f);
                    Overlay.BeginFrame(new Vector2(160, 90));
                    Overlay.Add(Mesh, material, Matrix4x4.identity, 0, 0, DrawProperties);
                    Overlay.Visible = true;
                }
                catch { Dispose(); throw; }
            }

            static void Set<T>(AnNativeUiCameraSettings settings, string property, T value)
                => typeof(AnNativeUiCameraSettings).GetProperty(property).GetSetMethod(true).Invoke(settings, new object[] { value });

            public T Own<T>(T value) where T : Object
            {
                value.hideFlags = HideFlags.HideAndDontSave;
                owned.Add(value);
                return value;
            }

            public List<ScriptableRendererFeature> RuntimeFeatures(ScriptableRenderer renderer)
                => (List<ScriptableRendererFeature>)typeof(ScriptableRenderer).GetProperty("rendererFeatures", InstanceFields).GetValue(renderer);
            public GachaPostProcessingRenderFeature[] PostFeatures(ScriptableRenderer renderer)
                => RuntimeFeatures(renderer).OfType<GachaPostProcessingRenderFeature>().ToArray();
            public GachaPostProcessingRenderFeature Film(ScriptableRenderer renderer)
                => PostFeatures(renderer).Single(x => !Field<bool>(x, "_correctionOnly"));
            public ScriptableRendererFeature OverlayFeature(ScriptableRenderer renderer)
                => RuntimeFeatures(renderer).Single(x => x.GetType().DeclaringType == typeof(AnCameraOverlay));

            public void AssertInstalled(ScriptableRenderer renderer)
            {
                var list = RuntimeFeatures(renderer);
                Assert.That(list.Count, Is.EqualTo(5));
                var post = PostFeatures(renderer);
                Assert.That(post.Length, Is.EqualTo(2));
                var film = Film(renderer);
                var correction = post.Single(x => Field<bool>(x, "_correctionOnly"));
                Assert.That(Presentation.IsPostProcessingInstalled, Is.True);
                Assert.That(film.IsInstalledOn(renderer), Is.True);
                foreach (var feature in post)
                {
                    Assert.That(feature.TargetCamera, Is.SameAs(Camera));
                    Assert.That(Field<object>(feature, "_state"), Is.SameAs(Presentation.PostProcessing));
                    Assert.That(Field<ScriptableRenderPass>(feature, "_pass").renderPassEvent,
                        Is.EqualTo(RenderPassEvent.BeforeRenderingPostProcessing));
                }
                int composite = list.FindLastIndex(x => x is LiveBloomRenderFeature || x is LiveDofRenderFeature);
                Assert.That(list.IndexOf(film), Is.EqualTo(composite + 1));
                Assert.That(list.IndexOf(correction), Is.GreaterThan(list.IndexOf(film)));
                var overlay = OverlayFeature(renderer);
                Assert.That(Field<object>(overlay, "owner"), Is.SameAs(Overlay));
                Assert.That(Field<ScriptableRenderPass>(overlay, "pass").renderPassEvent,
                    Is.EqualTo(RenderPassEvent.AfterRenderingPostProcessing));
                Assert.That(FirstData.rendererFeatures, Is.Empty);
                Assert.That(SecondData.rendererFeatures, Is.Empty);
            }

            public CutInTimelineWorkSheet PostSheet()
            {
                var sheet = Own(ScriptableObject.CreateInstance<CutInTimelineWorkSheet>());
                sheet._postEffectList.Add(new TimelinePostEffectData { _keys = new TimelineKeyPostEffectDataList
                {
                    _type = 5, thisList = new List<TimelineKeyPostEffectData> { new TimelineKeyPostEffectData
                    {
                        _colorCorrectionEnable = true, _colorCorrectionSaturation = 0.7f,
                        _colorCorrectionRedChannel = AnimationCurve.Linear(0, 0, 1, 1),
                        _colorCorrectionGreenChannel = AnimationCurve.Linear(0, 0, 1, 1),
                        _colorCorrectionBlueChannel = AnimationCurve.Linear(0, 0, 1, 1)
                    } }
                } });
                sheet._postEffectList.Add(new TimelinePostEffectData { _keys = new TimelineKeyPostEffectDataList
                {
                    _type = 6, thisList = new List<TimelineKeyPostEffectData> { new TimelineKeyPostEffectData
                    {
                        _postFilmParam = new List<PostFilmParam> { new PostFilmParam
                        {
                            _blendMode = (int)SyntheticFilm.filmMode, _postFilmPower = SyntheticFilm.filmPower,
                            FilmScale = SyntheticFilm.FilmScale,
                            _color = new List<Color> { Color.red, Color.green, Color.blue, Color.white }
                        } }
                    } }
                } });
                return sheet;
            }

            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                try
                {
                    try { Overlay?.Dispose(); }
                    finally { Presentation?.Dispose(); }
                }
                finally
                {
                    try
                    {
                        if (Pipeline != null) Pipeline.ReleaseOwnedRenderers();
                        foreach (var data in new[] { FirstData, SecondData })
                            if (data != null)
                                foreach (var renderer in data.Created)
                                {
                                    if (!renderer.Disposed) renderer.Dispose();
                                    foreach (var feature in renderer.Baseline)
                                        if (feature != null) Object.DestroyImmediate(feature);
                                }
                        for (int i = owned.Count - 1; i >= 0; i--)
                            if (owned[i] != null) Object.DestroyImmediate(owned[i]);
                    }
                    finally
                    {
                        GraphicsSettings.defaultRenderPipeline = previousGraphics;
                        QualitySettings.renderPipeline = previousQuality;
                    }
                }
            }
        }

        public sealed class OwnedPipelineAsset : UniversalRenderPipelineAsset
        {
            static readonly MethodInfo DestroyOwned = typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", InstanceFields);
            public void ReleaseOwnedRenderers() => DestroyOwned.Invoke(this, null);
            // The stock OnDisable calls global RenderPipelineManager.CleanupRenderPipeline even
            // for an unregistered temporary asset. Never dispose the user's live pipeline in a test.
            protected override void OnDisable() => ReleaseOwnedRenderers();
            protected override void OnValidate() { }
            protected override RenderPipeline CreatePipeline() => null;
        }

        public sealed class StubRendererData : ScriptableRendererData
        {
            public readonly List<StubRenderer> Created = new List<StubRenderer>();
            public bool ReverseCompositeOrder;
            protected override ScriptableRenderer Create()
            {
                var renderer = new StubRenderer(this);
                Created.Add(renderer);
                return renderer;
            }
        }

        public sealed class StubRenderer : ScriptableRenderer
        {
            public bool Disposed { get; private set; }
            public readonly ScriptableRendererFeature[] Baseline;
            public StubRenderer(StubRendererData data) : base(data)
            {
                // Each stub owns its baseline features; none are shared with renderer-data assets.
                // Add after the base constructor so CreateInstance's OnEnable creates resources once.
                var bloom = ScriptableObject.CreateInstance<LiveBloomRenderFeature>();
                var dof = ScriptableObject.CreateInstance<LiveDofRenderFeature>();
                bloom.hideFlags = dof.hideFlags = HideFlags.HideAndDontSave;
                Baseline = data.ReverseCompositeOrder ? new ScriptableRendererFeature[] { dof, bloom }
                    : new ScriptableRendererFeature[] { bloom, dof };
                rendererFeatures.AddRange(Baseline);
            }
            public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData) { }
            protected override void Dispose(bool disposing) { Disposed = true; base.Dispose(disposing); }
        }

        public sealed class DisposalProbe : ScriptableRendererFeature
        {
            public int DisposeCount;
            public override void Create() { }
            public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }
            protected override void Dispose(bool disposing) { DisposeCount++; }
        }

        sealed class EventBridge : RenderPipeline
        {
            public static void Notify(Camera camera) => BeginCameraRendering(default(ScriptableRenderContext), camera);
            protected override void Render(ScriptableRenderContext context, Camera[] cameras)
                => throw new InvalidOperationException("This fixture dispatches callbacks only; it never renders.");
        }
    }
}
