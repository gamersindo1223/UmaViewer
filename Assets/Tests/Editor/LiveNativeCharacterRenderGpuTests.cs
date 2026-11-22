using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Feature = Gallop.RenderPipeline.LiveNativeCharacterRenderFeature;
using UrpDrawObjectsPass = UnityEngine.Rendering.Universal.Internal.DrawObjectsPass;

// Central runner only. The author does NOT execute these tests, import assets or claim
// pixel parity. Real SingleCameraRequest draws, a native shader-bundle oracle, first-match
// witnesses and sampled camera depth are deliberately separate from submission counters.
public sealed class LiveNativeCharacterRenderGpuTests
{
    [UnityTest]
    public IEnumerator NativeFirstMatchGroupsMatchIndependentNativeOracleIncludingDepthAndStencil()
    {
        using (var fixture = new LiveNativeCharacterRenderGpuFixture())
        using (var native = new LiveModelSourceShaderNativeReference())
        using (var input = new LiveModelSourceShaderGpuFixture())
        {
            yield return null;
            var camera = fixture.Camera("Native source", LivePostCameraRole.Main);
            var target = fixture.Target(91, 73);
            camera.rect = new Rect(.07f, .11f, .79f, .73f);
            var meshRenderer = fixture.Actor();
            fixture.Contexts[camera] = new Feature.CameraContext(1);
            fixture.AddLights(); fixture.NativeGlobals();
            var witnessShader = Resources.Load<Shader>("LiveModelShaders/Gallop__3D__Chara__Unlit");
            Assert.That(witnessShader, Is.Not.Null);
            var witness = input.Material(witnessShader); input.Bind(witness, 0);
            var behind = fixture.Actor(); behind.transform.position = new Vector3(.27f, -.11f, .45f);
            behind.transform.localScale = new Vector3(1.13f, .81f, .97f); behind.sharedMaterial = witness;
            var families = new[]
            {
                "Gallop/3D/Chara/Toon/TSER", // forward wins over Outline
                "Gallop/3D/Chara/Toon/TSERA", // PreUniversalForward wins over forward/Outline
                "Gallop/3D/Chara/NolineToon/TSERCf", // independent native default/depth group
                "Gallop/3D/Chara/AlphaNolineToon/TSERACf",
                "Gallop/3D/Chara/ToonMayu/A", // nonzero pass roles/stencil
                "Gallop/3D/Chara/MiniCharaBody" // Bold must NOT auto-run
            };
            foreach (string name in families)
            {
                var family = LiveModelSourceShaderCensus.Find(name);
                var source = input.Material(Resources.Load<Shader>(family.Resource));
                var original = input.Material(native.Load(family));
                Assert.That(source.shader, Is.Not.SameAs(original.shader));
                input.Bind(source, 0); input.Bind(original, 0);
                input.Keywords(source, Array.Empty<string>()); input.Keywords(original, Array.Empty<string>());
                foreach (int queue in new[] { 1999, 3001 })
                {
                    source.renderQueue = original.renderQueue = queue;
                    // Independent oracle uses URP's built-in draw pass with the literal native
                    // before/forward lists, NOT this feature's methods or a foreach-pass draw.
                    meshRenderer.sharedMaterial = original;
                    var reference = fixture.Render(camera, target, oracle: true);
                    var referenceDepth = fixture.ReadDepth(camera);
                    meshRenderer.sharedMaterial = source;
                    var actual = fixture.Render(camera, target);
                    var actualDepth = fixture.ReadDepth(camera);
                    Compare(actual, reference, .006f, name + " queue" + queue + " native color");
                    Compare(actualDepth, referenceDepth, .0005f, name + " real camera depth");
                    Assert.That(fixture.Feature.TryGetLastSubmissions(camera, out var submitted), Is.True);
                    CollectionAssert.AreEqual(new[] { Feature.DrawGroup.Default, Feature.DrawGroup.Forward, Feature.DrawGroup.Default, Feature.DrawGroup.Forward }, submitted.Select(x => x.Group).ToArray());
                    CollectionAssert.AreEqual(new[] { 250, 250, 450, 450 }, submitted.Select(x => x.Event).ToArray());
                    Assert.That(submitted.Any(x => x.Group == Feature.DrawGroup.BoldOutline), Is.False);
                    // Repeat identical source configuration, then native after source (noise).
                    Compare(fixture.Render(camera, target), actual, .0003f, name + " repeated source noise");
                    meshRenderer.sharedMaterial = original;
                    Compare(fixture.Render(camera, target, oracle: true), reference, .0003f, name + " native repeat noise");
                }
            }
            // This sequence includes nonuniform actual geometry depth and is not an equal-clear test.
            Assert.That(fixture.ReadDepth(camera).Max(c => c.b) - fixture.ReadDepth(camera).Min(c => c.b), Is.GreaterThan(.0001f));
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(fixture.Render(camera, target), fixture.ClearReference(camera, target)), Is.GreaterThan(.005f));
        }
    }

    [UnityTest]
    public IEnumerator PreForwardIsAnAlternativeAndOutlineOnlyDrawsWhenEarlierNativeTagsAreDisabled()
    {
        using (var fixture = new LiveNativeCharacterRenderGpuFixture())
        using (var input = new LiveModelSourceShaderGpuFixture())
        {
            yield return null;
            var camera = fixture.Camera("Pass selection", LivePostCameraRole.Main); var target = fixture.Target(81, 67);
            fixture.Contexts[camera] = new Feature.CameraContext(1); fixture.AddLights(); fixture.NativeGlobals();
            var actor = fixture.Actor();
            var alpha = input.Material(Resources.Load<Shader>("LiveModelShaders/Gallop__3D__Chara__Toon__TSERA"));
            input.Bind(alpha, 0); actor.sharedMaterial = alpha;
            var withBothEnabled = fixture.Render(camera, target); var withBothDepth = fixture.ReadDepth(camera);
            alpha.SetShaderPassEnabled("UniversalForward", false); alpha.SetShaderPassEnabled("Outline", false);
            Compare(fixture.Render(camera, target), withBothEnabled, .0002f, "Pre must replace forward, not precede a second color pass");
            Compare(fixture.ReadDepth(camera), withBothDepth, .0002f, "Pre depth remains real camera depth");
            alpha.SetShaderPassEnabled("PreUniversalForward", false);
            fixture.Render(camera, target);
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(fixture.ReadDepth(camera), withBothDepth), Is.GreaterThan(.0001f), "Pre depth actually rasterized.");

            var toon = input.Material(Resources.Load<Shader>("LiveModelShaders/Gallop__3D__Chara__Toon__TSER"));
            input.Bind(toon, 0); actor.sharedMaterial = toon;
            var forwardAndOutline = fixture.Render(camera, target);
            toon.SetShaderPassEnabled("Outline", false);
            Compare(fixture.Render(camera, target), forwardAndOutline, .0002f, "Outline is not an automatic extra overlay");
            toon.SetShaderPassEnabled("UniversalForward", false); toon.SetShaderPassEnabled("Outline", true);
            var outlineOnly = fixture.Render(camera, target);
            toon.SetShaderPassEnabled("Outline", false);
            var noPass = fixture.Render(camera, target);
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(outlineOnly, noPass), Is.GreaterThan(.002f), "Outline fallback must really rasterize when selected.");
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(forwardAndOutline, outlineOnly), Is.GreaterThan(.002f));
        }
    }

    [UnityTest]
    public IEnumerator CameraIdentityFilteringResizeRebuildAndExplicitBoldDoNotLeakAcrossCameras()
    {
        using (var fixture = new LiveNativeCharacterRenderGpuFixture())
        using (var input = new LiveModelSourceShaderGpuFixture())
        {
            yield return null;
            var main = fixture.Camera("Same name", LivePostCameraRole.Main);
            var inset = fixture.Camera("Same name", LivePostCameraRole.Inset);
            var monitor = fixture.Camera("Monitor", LivePostCameraRole.Monitor);
            var foreign = fixture.Camera("Same name", null);
            var final = fixture.Camera("Final", LivePostCameraRole.FinalOutput);
            var a = fixture.Target(69, 93); var b = fixture.Target(97, 61);
            main.rect = new Rect(.05f, .09f, .81f, .77f); inset.rect = new Rect(.11f, .07f, .71f, .79f);
            foreign.rect = final.rect = monitor.rect = main.rect;
            fixture.Contexts[main] = new Feature.CameraContext(1); fixture.Contexts[inset] = new Feature.CameraContext(2);
            fixture.Contexts[monitor] = new Feature.CameraContext(1); fixture.Contexts[foreign] = new Feature.CameraContext(1);
            fixture.Contexts[final] = new Feature.CameraContext(1);
            var material = input.Material(Resources.Load<Shader>("LiveModelShaders/Gallop__3D__Chara__MiniCharaBody")); input.Bind(material, 0);
            var actor = fixture.Actor(); actor.sharedMaterial = material; actor.renderingLayerMask = 1;
            fixture.NativeGlobals(); fixture.AddLights();
            var mainImage = fixture.Render(main, a); var insetClear = fixture.Render(inset, b);
            var empty = fixture.ClearReference(main, a);
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(mainImage, empty), Is.GreaterThan(.003f));
            Compare(fixture.Render(inset, b), insetClear, .0002f, "inset native rendering mask");
            Compare(fixture.Render(main, a), mainImage, .0002f, "reverse camera order");
            Compare(fixture.Render(foreign, a), empty, .0002f, "unregistered camera is not inferred by name");
            Compare(fixture.Render(final, a), empty, .0002f, "registered final output is not a scene draw camera");
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(fixture.Render(monitor, a), empty), Is.GreaterThan(.003f));
            fixture.Contexts[main] = null;
            Compare(fixture.Render(main, a), empty, .0002f, "withdrawn context cannot reuse prior queued work");
            foreach (var blocked in new[] { new Feature.CameraContext(1, skipDrawObjects: true), new Feature.CameraContext(1, isUiRendering: true), new Feature.CameraContext(1, isSimpleMirror: true), new Feature.CameraContext(0) })
            {
                fixture.Contexts[main] = blocked; Compare(fixture.Render(main, a), empty, .0002f, "native explicit camera gate");
            }
            fixture.Contexts[main] = new Feature.CameraContext(1);
            actor.renderingLayerMask = 2;
            Compare(fixture.Render(main, a), empty, .0002f, "renderer rendering-layer bit changes are read by engine culling");
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(fixture.Render(inset, b), insetClear), Is.GreaterThan(.003f));
            actor.renderingLayerMask = 1;
            actor.enabled = false; Compare(fixture.Render(main, a), empty, .0002f, "disabled Renderer stays culled"); actor.enabled = true;
            actor.forceRenderingOff = true; Compare(fixture.Render(main, a), empty, .0002f, "forceRenderingOff stays culled"); actor.forceRenderingOff = false;
            actor.gameObject.SetActive(false); Compare(fixture.Render(main, a), empty, .0002f, "inactive actor stays culled"); actor.gameObject.SetActive(true);
            main.cullingMask = 0; Compare(fixture.Render(main, a), empty, .0002f, "Camera.cullingMask remains authoritative"); main.cullingMask = -1;

            // First-match ordinary forward must NOT activate the mini Bold pass. An explicit
            // custom callback draws Bold before ordinary submission, including with SkipDrawObjects.
            int prepared = 0, finished = 0;
            var bold = new Feature.BoldOutlineContext(camera => { Assert.That(camera, Is.SameAs(main)); prepared++; },
                (cmd, camera, color, depth) => { Assert.That(color, Is.Not.Null); Assert.That(depth, Is.Not.Null); finished++; });
            fixture.Contexts[main] = new Feature.CameraContext(1, skipDrawObjects: true, boldOutline: bold);
            var boldOnly = fixture.Render(main, a);
            Assert.That(prepared, Is.EqualTo(1)); Assert.That(finished, Is.EqualTo(1));
            Assert.That(fixture.Feature.TryGetLastSubmissions(main, out var draws), Is.True);
            Assert.That(draws.Count, Is.EqualTo(2)); Assert.That(draws.All(x => x.Group == Feature.DrawGroup.BoldOutline && x.Event == 250 && x.RenderingLayerMask == 1), Is.True);
            Assert.That(LiveNativeCharacterRenderGpuFixture.Difference(boldOnly, empty), Is.GreaterThan(.002f));
            fixture.Render(inset, b); Assert.That(prepared, Is.EqualTo(1));
            fixture.Contexts[main] = new Feature.CameraContext(1);
            fixture.Rebuild();
            Compare(fixture.Render(main, a), mainImage, .0003f, "durable binding after actual renderer Dispose/Create");
            var larger = fixture.Target(133, 101); fixture.Render(main, larger);
            Compare(fixture.Render(inset, b), insetClear, .0003f, "padded RTHandle resize preserves other camera");
            fixture.Registry.Dispose();
            Compare(fixture.Render(main, a), empty, .0002f, "registry disposal releases queued work");
            Assert.That(fixture.Feature.TryGetLastSubmissions(main, out _), Is.False);
        }
    }

    static void Compare(Color[] actual, Color[] expected, float tolerance, string label)
        => LiveModelSourceShaderGpuFixture.AssertImage(actual, expected, tolerance, label);
}

internal sealed class LiveNativeCharacterRenderGpuFixture : IDisposable
{
    readonly RenderPipelineAsset previousDefault = GraphicsSettings.defaultRenderPipeline;
    readonly RenderPipelineAsset previousQuality = QualitySettings.renderPipeline;
    readonly List<Object> owned = new List<Object>();
    readonly Dictionary<string, Vector4> vectors = new Dictionary<string, Vector4>();
    readonly Dictionary<string, float> floats = new Dictionary<string, float>();
    readonly List<Renderer> renderers = new List<Renderer>();
    readonly Scene scene;
    readonly UniversalRenderPipelineAsset pipeline;
    readonly LiveNativeCharacterRenderOracleFeature oracle;
    readonly LiveNativeCharacterRenderDepthProbeFeature depthProbe;
    internal readonly Feature Feature;
    internal readonly LiveCameraPostRegistry Registry;
    internal readonly Dictionary<Camera, Feature.CameraContext> Contexts = new Dictionary<Camera, Feature.CameraContext>();
    Camera oracleCamera;
    bool disposed;
    int sourceNo;
    internal T Own<T>(T value) where T : Object { value.hideFlags = HideFlags.HideAndDontSave; owned.Add(value); return value; }
    internal LiveNativeCharacterRenderGpuFixture()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat)
            || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth)) Assert.Ignore("A real GPU with sampled depth is required; a skip is NOT native parity acceptance.");
        scene = EditorSceneManager.NewPreviewScene();
        try
        {
            var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(template, Is.Not.Null, "Requires the installed URP14 pipeline.");
            var rendererList = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic);
            var source = ((ScriptableRendererData[])rendererList.GetValue(template)).OfType<UniversalRendererData>().First();
            var data = Own(Object.Instantiate(source)); data.rendererFeatures.Clear();
            data.opaqueLayerMask = 0; data.transparentLayerMask = 0; data.depthPrimingMode = DepthPrimingMode.Disabled;
            data.renderingMode = RenderingMode.Forward; data.useNativeRenderPass = false;
            data.intermediateTextureMode = IntermediateTextureMode.Always; data.copyDepthMode = CopyDepthMode.AfterTransparents;
            Registry = new LiveCameraPostRegistry(GameObject("Scheduler test owner"), default);
            Feature = Own(ScriptableObject.CreateInstance<Feature>());
            Feature.Bind(Registry, camera => camera != oracleCamera && Contexts.TryGetValue(camera, out var value) ? value : null);
            oracle = Own(ScriptableObject.CreateInstance<LiveNativeCharacterRenderOracleFeature>());
            oracle.Applies = camera => camera == oracleCamera;
            oracle.Mask = camera => Contexts.TryGetValue(camera, out var value) ? value.RenderingLayerMask : 1;
            depthProbe = Own(ScriptableObject.CreateInstance<LiveNativeCharacterRenderDepthProbeFeature>());
            data.rendererFeatures.Add(Feature); data.rendererFeatures.Add(oracle); data.rendererFeatures.Add(depthProbe);
            pipeline = Own(Object.Instantiate(template));
            typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pipeline, null);
            rendererList.SetValue(pipeline, new ScriptableRendererData[] { data });
            typeof(UniversalRenderPipelineAsset).GetField("m_DefaultRendererIndex", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pipeline, 0);
            pipeline.renderScale = 1; pipeline.msaaSampleCount = 1; pipeline.supportsCameraDepthTexture = true;
            // Hostile/test lighting, not game quality defaults. Makes DrawRenderer-without-
            // per-object-light-indices substitutions observably fail against the oracle.
            typeof(UniversalRenderPipelineAsset).GetField("m_AdditionalLightsRenderingMode", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pipeline, LightRenderingMode.PerPixel);
            typeof(UniversalRenderPipelineAsset).GetField("m_AdditionalLightsPerObjectLimit", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pipeline, 4);
            GraphicsSettings.defaultRenderPipeline = pipeline; QualitySettings.renderPipeline = pipeline;
        }
        catch { Dispose(); throw; }
    }
    GameObject GameObject(string name)
    {
        var go = Own(new GameObject(name)); SceneManager.MoveGameObjectToScene(go, scene); return go;
    }
    internal Camera Camera(string name, LivePostCameraRole? role)
    {
        var camera = GameObject(name).AddComponent<Camera>(); camera.enabled = false;
        camera.scene = scene; camera.overrideSceneCullingMask = EditorSceneManager.GetSceneCullingMask(scene);
        camera.transform.position = new Vector3(0, 0, -3.4f); camera.fieldOfView = 41;
        camera.nearClipPlane = .13f; camera.farClipPlane = 13; camera.cullingMask = -1;
        camera.clearFlags = CameraClearFlags.Color; camera.backgroundColor = new Color(.03f, .05f, .07f, .61f);
        camera.allowHDR = true; camera.allowMSAA = false; camera.useOcclusionCulling = false;
        var extra = camera.GetUniversalAdditionalCameraData(); extra.SetRenderer(0); extra.renderPostProcessing = false; extra.requiresDepthTexture = true;
        if (role.HasValue) Registry.Bind(camera, role.Value, role.Value == LivePostCameraRole.Inset ? sourceNo++ : -1);
        return camera;
    }
    internal Renderer Actor()
    {
        var go = GameObject("Asymmetric scene geometry"); var mesh = Own(new Mesh());
        mesh.vertices = new[] { new Vector3(-.88f, -.71f, -.08f), new Vector3(.73f, -.59f, .11f), new Vector3(.66f, .82f, -.17f), new Vector3(-.61f, .67f, .19f) };
        mesh.normals = new[] { new Vector3(-.22f, .14f, -.91f), new Vector3(.19f, -.17f, -1.07f), new Vector3(.31f, .25f, -.84f), new Vector3(-.29f, .37f, -.96f) };
        mesh.tangents = new[] { new Vector4(1, .11f, .07f, 1), new Vector4(.83f, .17f, -.09f, -1), new Vector4(.91f, -.13f, .19f, 1), new Vector4(1.07f, .23f, -.11f, -1) };
        mesh.colors = new[] { new Color(.13f, .47f, .79f, .81f), new Color(.71f, .19f, .37f, .63f), new Color(.29f, .83f, .21f, .91f), new Color(.59f, .31f, .67f, .47f) };
        for (int channel = 0; channel < 4; channel++) mesh.SetUVs(channel, new List<Vector4>
        { new Vector4(.03f, .09f, .19f + channel * .03f, 1), new Vector4(.91f, .07f, .31f, 1), new Vector4(.87f, .93f, .47f, 1), new Vector4(.11f, .81f, .63f, 1) });
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2, 0, 1, 2, 0, 2, 3 }; mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh; var renderer = go.AddComponent<MeshRenderer>();
        renderer.renderingLayerMask = 1; renderers.Add(renderer); return renderer;
    }
    internal void AddLights()
    {
        var light = GameObject("Directional native-input light").AddComponent<Light>(); light.type = LightType.Directional;
        light.color = new Color(.81f, .71f, .63f); light.intensity = 1; light.transform.rotation = Quaternion.Euler(19, -31, 0); light.shadows = LightShadows.None;
        var point = GameObject("Per-object native-input point").AddComponent<Light>(); point.type = LightType.Point;
        point.color = new Color(.17f, .43f, .71f); point.intensity = 3; point.range = 5; point.transform.position = new Vector3(.6f, .3f, -1); point.shadows = LightShadows.None;
    }
    internal void NativeGlobals()
    {
        void Vector(string n, Vector4 value) { if (!vectors.ContainsKey(n)) vectors[n] = Shader.GetGlobalVector(n); Shader.SetGlobalVector(n, value); }
        void Float(string n, float value) { if (!floats.ContainsKey(n)) floats[n] = Shader.GetGlobalFloat(n); Shader.SetGlobalFloat(n, value); }
        Vector("_GlobalToonColor", new Vector4(.79f, .73f, .83f, .91f)); Vector("_GlobalRimColor", new Vector4(.67f, .49f, .71f, .83f));
        Vector("_GlobalDirtColor", new Vector4(.21f, .17f, .13f, .71f)); Vector("_GlobalDirtToonColor", new Vector4(.13f, .17f, .09f, .67f));
        Vector("_GlobalDirtRimSpecularColor", new Vector4(.37f, .29f, .17f, .79f));
        Vector("_Global_FogMinDistance", new Vector4(.1f, .2f, .3f, 1.9f)); Vector("_Global_FogLength", new Vector4(7, 8, 9, 7.1f));
        Vector("_Global_FogColor", new Vector4(.17f, .23f, .31f, .47f)); Vector("_Global_FogWorld_Origin", new Vector4(.11f, -.09f, .17f, 1));
        Float("_Global_MaxDensity", .71f); Float("_Global_MaxHeight", 9.3f); Float("_GlobalOutlineWidth", 1.13f); Float("_GlobalOutlineOffset", .007f);
        Float("_GlobalCameraFov", 41); Float("_GlobalInvertCulling", 1);
    }
    internal RenderTexture Target(int width, int height)
    {
        var target = Own(new RenderTexture(width, height, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear));
        Assert.That(target.Create(), Is.True); return target;
    }
    internal Color[] Render(Camera camera, RenderTexture target, bool oracle = false)
    {
        oracleCamera = oracle ? camera : null;
        try
        {
            // SingleCameraRequest intentionally leaves pixels outside a camera's output
            // viewport alone. Seed them identically so history cannot masquerade as a pass.
            var oldTarget = RenderTexture.active;
            try { RenderTexture.active = target; GL.Clear(true, true, new Color(.09f, .17f, .23f, .61f)); }
            finally { RenderTexture.active = oldTarget; }
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
            Assert.That(RenderPipeline.SupportsRenderRequest(camera, request), Is.True);
            RenderPipeline.SubmitRenderRequest(camera, request); return Read(target);
        }
        finally { oracleCamera = null; }
    }
    internal Color[] ReadDepth(Camera camera) => Read(depthProbe.Target(camera));
    internal Color[] ClearReference(Camera camera, RenderTexture target)
    {
        var states = renderers.Select(x => x.enabled).ToArray();
        try { foreach (var renderer in renderers) renderer.enabled = false; return Render(camera, target); }
        finally { for (int i = 0; i < renderers.Count; i++) renderers[i].enabled = states[i]; }
    }
    internal void Rebuild() => typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pipeline, null);
    internal static Color[] Read(RenderTexture target)
    {
        Assert.That(target, Is.Not.Null); var old = RenderTexture.active; var texture = new Texture2D(target.width, target.height, TextureFormat.RGBAFloat, false, true);
        try { RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); texture.Apply(false); return texture.GetPixels(); }
        finally { RenderTexture.active = old; Object.DestroyImmediate(texture); }
    }
    internal static float Difference(Color[] a, Color[] b) => LiveModelSourceShaderGpuFixture.MaxDifference(a, b);
    public void Dispose()
    {
        if (disposed) return; disposed = true;
        Registry?.Dispose(); Feature?.Unbind(); depthProbe?.Dispose();
        // Destroy only this cloned pipeline's renderer caches, never the user's template.
        if (pipeline != null) typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pipeline, null);
        GraphicsSettings.defaultRenderPipeline = previousDefault; QualitySettings.renderPipeline = previousQuality;
        foreach (var p in vectors) Shader.SetGlobalVector(p.Key, p.Value); foreach (var p in floats) Shader.SetGlobalFloat(p.Key, p.Value);
        for (int i = owned.Count - 1; i >= 0; i--) { if (owned[i] is RenderTexture target) target.Release(); if (owned[i] != null) Object.DestroyImmediate(owned[i]); }
        if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); owned.Clear();
    }
}

// TEST-ONLY independent native scheduling oracle. Built-in URP DrawObjectsPass retains
// light-index buffers, batching and shader states, unlike a DrawMesh/DrawRenderer mock.
internal sealed class LiveNativeCharacterRenderOracleFeature : ScriptableRendererFeature
{
    internal Func<Camera, bool> Applies;
    internal Func<Camera, uint> Mask;
    UrpDrawObjectsPass[] passes;
    public override void Create()
    {
        passes = new[]
        {
            Pass(true, new[] { "SRPDefaultUnlit" }),
            Pass(true, new[] { "PreUniversalForward", "UniversalForward", "AfterUniversalForward", "UniversalForwardOnly", "Outline" }),
            Pass(false, new[] { "SRPDefaultUnlit" }),
            Pass(false, new[] { "PreUniversalForward", "UniversalForward", "AfterUniversalForward", "UniversalForwardOnly", "Outline" })
        };
    }
    static UrpDrawObjectsPass Pass(bool opaque, string[] tags) => new UrpDrawObjectsPass("TEST October native group oracle",
        tags.Select(x => new ShaderTagId(x)).ToArray(), opaque, (RenderPassEvent)(opaque ? 250 : 450),
        opaque ? RenderQueueRange.opaque : RenderQueueRange.transparent, -1, StencilState.defaultValue, 0);
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
    {
        if (Applies == null || !Applies(data.cameraData.camera)) return;
        var field = typeof(UrpDrawObjectsPass).GetField("m_FilteringSettings", BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (var pass in passes)
        {
            var filter = (FilteringSettings)field.GetValue(pass); filter.renderingLayerMask = Mask(data.cameraData.camera); field.SetValue(pass, filter);
            renderer.EnqueuePass(pass);
        }
    }
    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
    {
        if (Applies == null || !Applies(data.cameraData.camera)) return;
        var queue = (List<ScriptableRenderPass>)typeof(ScriptableRenderer).GetField("m_ActiveRenderPassQueue", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(renderer);
        for (int i = 0; i < passes.Length; i++)
        {
            var anchor = (ScriptableRenderPass)typeof(UniversalRenderer).GetField(i < 2 ? "m_RenderOpaqueForwardPass" : "m_RenderTransparentForwardPass", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(renderer);
            queue.Remove(passes[i]); queue.Insert(queue.IndexOf(anchor), passes[i]);
        }
    }
}

internal sealed class LiveNativeCharacterRenderDepthProbeFeature : ScriptableRendererFeature
{
    readonly Dictionary<Camera, Probe> probes = new Dictionary<Camera, Probe>();
    public override void Create() { Dispose(true); }
    internal RenderTexture Target(Camera camera) => probes[camera].Output;
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
    {
        var camera = data.cameraData.camera;
        if (!probes.TryGetValue(camera, out var probe)) { probe = new Probe(); probes.Add(camera, probe); }
        renderer.EnqueuePass(probe);
    }
    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
    {
        var probe = probes[data.cameraData.camera]; probe.Color = renderer.cameraColorTargetHandle; probe.Depth = renderer.cameraDepthTargetHandle;
    }
    protected override void Dispose(bool disposing) { foreach (var probe in probes.Values) probe.Dispose(); probes.Clear(); }
    sealed class Probe : ScriptableRenderPass, IDisposable
    {
        internal RTHandle Color, Depth; internal RenderTexture Output;
        readonly Material material;
        internal Probe()
        {
            renderPassEvent = (RenderPassEvent)550; ConfigureInput(ScriptableRenderPassInput.Depth);
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveModelSourceShaderGpuProbe"); Assert.That(shader, Is.Not.Null);
            material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        }
        public override void Execute(ScriptableRenderContext context, ref RenderingData data)
        {
            int width = data.cameraData.cameraTargetDescriptor.width, height = data.cameraData.cameraTargetDescriptor.height;
            if (Output == null || Output.width != width || Output.height != height)
            {
                if (Output != null) { Output.Release(); Object.DestroyImmediate(Output); }
                Output = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear) { hideFlags = HideFlags.HideAndDontSave };
                Assert.That(Output.Create(), Is.True);
            }
            Assert.That(Color.rt, Is.Not.Null); Assert.That(Depth.rt, Is.Not.Null, "Read actual rasterized depth, never a fake scalar texture.");
            var cmd = CommandBufferPool.Get("TEST native scheduler real camera depth");
            try
            {
                cmd.SetRenderTarget(Output); cmd.SetViewport(new Rect(0, 0, width, height));
                var block = new MaterialPropertyBlock(); block.SetTexture("_MainTex", Color.rt); block.SetTexture("_DepthTex", Depth.rt);
                block.SetVector("_SourceScaleBias", new Vector4((float)width / Color.rt.width, (float)height / Color.rt.height, 0, 0));
                cmd.DrawProcedural(Matrix4x4.identity, material, 1, MeshTopology.Triangles, 3, 1, block);
                CoreUtils.SetRenderTarget(cmd, Color, Depth); cmd.SetViewport(new Rect(0, 0, width, height));
                context.ExecuteCommandBuffer(cmd);
            }
            finally { CommandBufferPool.Release(cmd); }
        }
        public void Dispose()
        {
            if (Output != null) { Output.Release(); Object.DestroyImmediate(Output); Output = null; }
            if (material != null) Object.DestroyImmediate(material);
        }
    }
}
