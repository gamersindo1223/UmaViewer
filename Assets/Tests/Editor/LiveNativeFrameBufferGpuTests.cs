using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

// Actual GPU/URP integration sources, NOT executed by the author. Native reference bundle
// is test-only and pinned to October; production always resolves editable FlipScreen source.
public sealed class LiveNativeFrameBufferGpuTests
{
    [Test]
    public void AllTenFlipScreenSourcePassesMatchDistinctPinnedNativeShader()
    {
        RequireGpu();
        const string bundlePath = "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
        if (!File.Exists(bundlePath)) Assert.Ignore("Pinned native shader oracle unavailable; this skip is not acceptance.");
        using (var file = File.OpenRead(bundlePath)) using (var sha = SHA256.Create())
            Assert.That(BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant(), Is.EqualTo("7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3"));
        AssetBundle bundle = null; Material native = null, source = null; Texture2D texture = null; RenderTexture a = null, b = null;
        var globals = new Dictionary<string, float>();
        try
        {
            bundle = AssetBundle.LoadFromFile(bundlePath); Assert.That(bundle, Is.Not.Null);
            var shader = bundle.LoadAllAssets<Shader>().Single(x => x.name == "Gallop/ImageEffects/FlipScreen");
            var port = Resources.Load<Shader>(LiveNativeCopySurfaceRenderFeature.SourceResource); Assert.That(port, Is.Not.Null); Assert.That(port, Is.Not.SameAs(shader));
            Assert.That(port.passCount, Is.EqualTo(10)); Assert.That(port.isSupported, Is.True);
            native = new Material(shader); source = new Material(port); texture = Pattern(17, 13);
            a = Target(47, 61); b = Target(47, 61);
            foreach (var pair in new Dictionary<string, float> { { "_fixScale", 1.73f }, { "_lowResFixScaleX", 1.21f }, { "_lowResFixScaleY", 1.39f }, { "_lowResOffsetX", .17f }, { "_lowResOffsetY", .21f }, { "_ScreenScale", .43f } })
            { globals[pair.Key] = Shader.GetGlobalFloat(pair.Key); Shader.SetGlobalFloat(pair.Key, pair.Value); }
            native.mainTextureScale = source.mainTextureScale = new Vector2(.83f, 1.17f);
            native.mainTextureOffset = source.mainTextureOffset = new Vector2(.13f, -.09f);
            for (int pass = 0; pass < 10; pass++)
            {
                Clear(a); Clear(b);
                Graphics.Blit(texture, a, native, pass); Graphics.Blit(texture, b, source, pass);
                Compare(Read(b), Read(a), .004f, "native FlipScreen pass" + pass);
                var first = Read(a); Clear(a); Graphics.Blit(texture, a, native, pass);
                Compare(Read(a), first, .0003f, "repeat identical native noise");
            }
        }
        finally
        {
            foreach (var p in globals) Shader.SetGlobalFloat(p.Key, p.Value);
            if (a != null) Object.DestroyImmediate(a); if (b != null) Object.DestroyImmediate(b); if (texture != null) Object.DestroyImmediate(texture);
            if (native != null) Object.DestroyImmediate(native); if (source != null) Object.DestroyImmediate(source); if (bundle != null) bundle.Unload(true);
        }
    }

    [Test]
    public void CopySurfaceLogicalCropAndPortraitGeometryIgnorePaddingAndPriorCameraState()
    {
        RequireGpu(); var feature = ScriptableObject.CreateInstance<LiveNativeCopySurfaceRenderFeature>();
        var texture = Pattern(61, 79); var src = Target(61, 79); var a = Target(87, 73); var b = Target(87, 73);
        try
        {
            Graphics.Blit(texture, src); var viewport = new Rect(9, 7, 57, 49); var rect = new RectInt(11, 13, 39, 53);
            var parameters = new LiveNativeFrameBuffer.PresentationParameters(true, LiveNativeFrameBuffer.DrawDirection.Portrait, 7, default, 0, 1.2f, 1.3f, .31f, .17f, .4f);
            using (var cmd = new CommandBuffer())
            {
                Clear(a); Clear(b);
                feature.RecordCopy(cmd, src, rect, a, viewport, parameters); Graphics.ExecuteCommandBuffer(cmd); cmd.Clear();
                var original = Read(a);
                feature.RecordCopy(cmd, src, rect, b, viewport, parameters); Graphics.ExecuteCommandBuffer(cmd); cmd.Clear();
                Compare(Read(b), original, .0002f, "queued per-draw crop/state");
                Assert.That(original[0], Is.EqualTo(new Color(.09f, .17f, .23f, .61f)).Using(ColorComparer(.004f)), "outside destination viewport is preserved");
                var portrait = new LiveNativeFrameBuffer.PresentationParameters(true, LiveNativeFrameBuffer.DrawDirection.PortraitWithBack, 8, new Vector2Int(43, 65), 0, 1, 1, 0, 0, .43f);
                feature.RecordCopy(cmd, src, rect, a, viewport, portrait); Graphics.ExecuteCommandBuffer(cmd); cmd.Clear();
                var image = Read(a);
                // Geometry-scaled native pass9 must leave both upper/lower black bands,
                // not the one-sided coverage of an incorrectly scaled fullscreen triangle.
                Assert.That(image[(int)(viewport.y + 2) * a.width + (int)viewport.center.x].r, Is.LessThan(.005f));
                Assert.That(image[(int)(viewport.yMax - 3) * a.width + (int)viewport.center.x].r, Is.LessThan(.005f));
                Assert.That(image[(int)viewport.center.y * a.width + (int)viewport.center.x].r, Is.GreaterThan(.02f));
                Assert.Throws<ArgumentException>(() => feature.RecordCopy(cmd, src, rect, src, viewport, parameters));
            }
        }
        finally { feature.Dispose(); Object.DestroyImmediate(feature); Object.DestroyImmediate(src); Object.DestroyImmediate(texture); Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
    }

    [UnityTest]
    public IEnumerator RealUrp549RebindAnd1000PublishKeepNormalImageAndCaptureAgeSeparate()
    {
        RequireGpu(); using (var f = new LiveNativeFrameBufferPipelineFixture())
        {
            yield return null;
            f.Owner.BeginFrame(1, 30); f.RenderMain();
            Assert.That(f.RebindCount, Is.EqualTo(1)); Assert.That(f.Owner.NormalStamp.Valid, Is.True);
            Assert.That(f.Owner.NormalStamp.Frame, Is.EqualTo(1));
            var normal = Read(f.Owner.NormalColor); Assert.That(normal.Max(x => x.r) - normal.Min(x => x.r), Is.GreaterThan(.005f));
            var normalStamp = f.Owner.NormalStamp;
            f.RenderUi(); Assert.That(f.RebindCount, Is.EqualTo(1), "UI must not recursively render/capture main.");
            var screen = Read(f.Output); Assert.That(screen.Max(x => x.r) - screen.Min(x => x.r), Is.GreaterThan(.005f));
            using (f.Owner.RedirectMain(f.Capture))
            {
                f.Owner.BeginFrame(2, 60); f.Actor.transform.position += new Vector3(.27f, .11f, 0); f.RenderMain();
                Compare(Read(f.Owner.NormalColor), normal, .0002f, "CaptureFrame retained normal color");
                Assert.That(f.Owner.NormalStamp.Sequence, Is.EqualTo(normalStamp.Sequence));
                Assert.That(f.SavedStamp.Sequence, Is.EqualTo(normalStamp.Sequence));
            }
            f.Owner.BeginFrame(3, 90); f.Rebuild(); f.RenderMain();
            Assert.That(f.Owner.NormalStamp.Frame, Is.EqualTo(3));
            Assert.That(f.RebindCount, Is.EqualTo(3));
            f.Owner.Dispose(); Assert.That(f.Main.targetTexture, Is.Null); Assert.That(f.Capture.IsCreated(), Is.True);
        }
    }
    static IEqualityComparer<Color> ColorComparer(float tolerance) => new ApproxColor(tolerance);
    sealed class ApproxColor : IEqualityComparer<Color>
    {
        readonly float t; internal ApproxColor(float t) { this.t = t; }
        public bool Equals(Color a, Color b) => Mathf.Abs(a.r - b.r) <= t && Mathf.Abs(a.g - b.g) <= t && Mathf.Abs(a.b - b.b) <= t && Mathf.Abs(a.a - b.a) <= t;
        public int GetHashCode(Color x) => 0;
    }
    internal static void RequireGpu()
    { if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)) Assert.Ignore("Requires a GPU; skip is not native acceptance."); }
    internal static RenderTexture Target(int w, int h)
    { var t = new RenderTexture(w, h, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear) { hideFlags = HideFlags.HideAndDontSave }; Assert.That(t.Create(), Is.True); return t; }
    internal static Texture2D Pattern(int w, int h)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        var p = new Color[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) p[y * w + x] = new Color((x + .5f) / w, (y + .5f) / h, ((x * 3 + y * 5) % 17) / 18f, .2f + .6f * x / w);
        t.SetPixels(p); t.Apply(false); return t;
    }
    internal static void Clear(RenderTexture t) { var old = RenderTexture.active; try { RenderTexture.active = t; GL.Clear(true, true, new Color(.09f, .17f, .23f, .61f)); } finally { RenderTexture.active = old; } }
    internal static Color[] Read(RenderTexture t)
    {
        var old = RenderTexture.active; var tex = new Texture2D(t.width, t.height, TextureFormat.RGBAFloat, false, true);
        try { RenderTexture.active = t; tex.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); tex.Apply(false); return tex.GetPixels(); }
        finally { RenderTexture.active = old; Object.DestroyImmediate(tex); }
    }
    internal static void Compare(Color[] actual, Color[] expected, float tolerance, string label) => LiveModelSourceShaderGpuFixture.AssertImage(actual, expected, tolerance, label);
}

internal sealed class LiveNativeFrameBufferPipelineFixture : IDisposable
{
    readonly RenderPipelineAsset oldDefault = GraphicsSettings.defaultRenderPipeline, oldQuality = QualitySettings.renderPipeline;
    readonly List<Object> owned = new List<Object>(); readonly Scene scene; readonly UniversalRenderPipelineAsset pipeline;
    internal readonly Camera Main, Ui; internal readonly Renderer Actor; internal readonly LiveNativeFrameBuffer Owner;
    internal readonly RenderTexture Output, Capture; readonly LiveCameraPostRegistry registry;
    internal LiveCameraPostRegistry Registry => registry;
    internal int RebindCount; internal LiveNativeFrameBuffer.CaptureStamp SavedStamp;
    internal T Own<T>(T o) where T : Object { o.hideFlags = HideFlags.HideAndDontSave; owned.Add(o); return o; }
    internal LiveNativeFrameBufferPipelineFixture()
    {
        scene = EditorSceneManager.NewPreviewScene();
        try
        {
            var template = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            var listField = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic);
            var source = ((ScriptableRendererData[])listField.GetValue(template)).OfType<UniversalRendererData>().First();
            var sourceData = Own(Object.Instantiate(source)); var uiData = Own(Object.Instantiate(source));
            foreach (var d in new[] { sourceData, uiData }) { d.rendererFeatures.Clear(); d.opaqueLayerMask = 0; d.transparentLayerMask = 0; d.depthPrimingMode = DepthPrimingMode.Disabled; d.copyDepthMode = CopyDepthMode.AfterTransparents; d.renderingMode = RenderingMode.Forward; d.intermediateTextureMode = IntermediateTextureMode.Always; d.useNativeRenderPass = false; }
            Owner = new LiveNativeFrameBuffer(LiveNativeFrameBufferTestData.Quality(new Vector2Int(67, 53)), LiveNativeFrameBufferTestData.Settings());
            Main = Go("Main").AddComponent<Camera>(); Main.enabled = false; Main.transform.position = new Vector3(0, 0, -3); Main.nearClipPlane = .1f; Main.farClipPlane = 20;
            Main.clearFlags = CameraClearFlags.Color; Main.backgroundColor = new Color(.1f, .2f, .3f, 1); Main.allowMSAA = false;
            Ui = Go("Explicit UI").AddComponent<Camera>(); Owner.Settings.Apply(Ui);
            Output = Own(LiveNativeFrameBufferGpuTests.Target(83, 71)); Capture = Own(LiveNativeFrameBufferTestData.Target(67, 53)); Ui.targetTexture = Output;
            foreach (var camera in new[] { Main, Ui }) { camera.scene = scene; camera.overrideSceneCullingMask = EditorSceneManager.GetSceneCullingMask(scene); camera.GetUniversalAdditionalCameraData().renderPostProcessing = false; }
            Main.GetUniversalAdditionalCameraData().SetRenderer(0); Main.GetUniversalAdditionalCameraData().requiresDepthTexture = true; Ui.GetUniversalAdditionalCameraData().SetRenderer(1);
            registry = new LiveCameraPostRegistry(Go("Registry owner"), default); registry.Bind(Main, LivePostCameraRole.Main); registry.Bind(Ui, LivePostCameraRole.Other);
            Owner.BindSource(Main, LiveNativeFrameBuffer.SourceRole.Main, Owner.NormalColor, LiveNativeFrameBuffer.AntiAliasRequest.None); Owner.SetMain(Main);
            Owner.AfterPublish = (cmd, camera, normal, stamp) => { Assert.That(normal, Is.SameAs(Owner.NormalColor)); SavedStamp = stamp; };
            Action<Camera, RTHandle, RTHandle> rebind = (camera, color, depth) => { Assert.That(camera, Is.SameAs(Main)); Assert.That(color.rt.antiAliasing, Is.EqualTo(1)); Assert.That(depth.rt.antiAliasing, Is.EqualTo(1)); RebindCount++; };
            var first = Own(ScriptableObject.CreateInstance<LiveNativeCopySurfaceRenderFeature>()); first.Bind(registry, Owner, Ui, rebind); sourceData.rendererFeatures.Add(first);
            var draw = Own(ScriptableObject.CreateInstance<LiveNativeCharacterRenderFeature>()); draw.Bind(registry, _ => new LiveNativeCharacterRenderFeature.CameraContext(1)); sourceData.rendererFeatures.Add(draw);
            var display = Own(ScriptableObject.CreateInstance<LiveNativeCopySurfaceRenderFeature>()); display.Bind(registry, Owner, Ui, rebind); uiData.rendererFeatures.Add(display);
            pipeline = Own(Object.Instantiate(template)); typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pipeline, null);
            listField.SetValue(pipeline, new ScriptableRendererData[] { sourceData, uiData }); typeof(UniversalRenderPipelineAsset).GetField("m_DefaultRendererIndex", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pipeline, 0);
            pipeline.renderScale = 1; pipeline.msaaSampleCount = 1; pipeline.supportsCameraDepthTexture = true;
            GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
            var go = Go("Asymmetric geometry"); var mesh = Own(new Mesh());
            mesh.vertices = new[] { new Vector3(-.8f, -.5f, 0), new Vector3(-.4f, .7f, .2f), new Vector3(.7f, -.3f, -.1f) }; mesh.uv = new[] { Vector2.zero, Vector2.up, Vector2.right }; mesh.triangles = new[] { 0, 1, 2, 0, 2, 1 }; mesh.RecalculateNormals(); mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh; Actor = go.AddComponent<MeshRenderer>();
            var mat = Own(new Material(Resources.Load<Shader>("LiveModelShaders/Gallop__3D__Chara__Unlit"))); mat.mainTexture = Own(LiveNativeFrameBufferGpuTests.Pattern(17, 13)); Actor.sharedMaterial = mat; Actor.renderingLayerMask = 1;
        }
        catch { Dispose(); throw; }
    }
    GameObject Go(string name) { var go = Own(new GameObject(name)); SceneManager.MoveGameObjectToScene(go, scene); return go; }
    void Render(Camera camera) { var req = new UniversalRenderPipeline.SingleCameraRequest { destination = camera.targetTexture }; Assert.That(RenderPipeline.SupportsRenderRequest(camera, req), Is.True); RenderPipeline.SubmitRenderRequest(camera, req); }
    internal void RenderMain() => Render(Main);
    internal void RenderUi() => Render(Ui);
    internal void Rebuild() => typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pipeline, null);
    public void Dispose()
    {
        Owner?.Dispose(); registry?.Dispose();
        if (pipeline != null) typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pipeline, null);
        GraphicsSettings.defaultRenderPipeline = oldDefault; QualitySettings.renderPipeline = oldQuality;
        for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]); owned.Clear(); if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
    }
}
