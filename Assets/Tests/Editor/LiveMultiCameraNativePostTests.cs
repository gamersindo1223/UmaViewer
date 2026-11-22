using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

public sealed class LiveMultiCameraNativePostTests
{
    private static LivePostQuality Quality(bool bloom = true, bool dof = true, bool diffusion = true, bool film = true,
        LiveGraphics3DQuality q = LiveGraphics3DQuality.Normal, bool vertical = false)
        => new LivePostQuality(q, vertical, bloom, dof, diffusion, film, true, true, true, true);

    [TestCase(false, false, false, false, LivePostDrawType.None)]
    [TestCase(false, false, true, false, LivePostDrawType.None)]
    [TestCase(false, true, false, false, LivePostDrawType.Bloom)]
    [TestCase(false, true, true, false, LivePostDrawType.DiffusionBloom)]
    [TestCase(true, false, false, false, LivePostDrawType.Dof)]
    [TestCase(true, true, false, false, LivePostDrawType.DofBloom)]
    [TestCase(true, false, true, false, LivePostDrawType.DiffusionDofBloom)]
    [TestCase(true, true, true, false, LivePostDrawType.DiffusionDofBloom)]
    [TestCase(true, false, true, true, LivePostDrawType.OldDof)]
    [TestCase(true, true, true, true, LivePostDrawType.OldDofFastBloom)]
    public void OctoberDecideDrawType(bool dof, bool bloom, bool diffusion, bool old, LivePostDrawType expected)
    {
        var s = new LiveCameraPostState(LivePostCameraRole.Inset, 0, Quality());
        s.Dof.Enabled = dof; s.Dof.OldDof = old; s.Bloom.IsEnableBloom = bloom; s.Bloom.isEnabledDiffusion = diffusion;
        Assert.That(s.DrawType, Is.EqualTo(expected), "October0x511CA90 truth table");
    }
    [Test]
    public void MainStartupAndInsetDefaultsAreDistinctAndFilmSurvivesDofCulling()
    {
        var main = new LiveCameraPostState(LivePostCameraRole.Main, -1, Quality());
        var inset = new LiveCameraPostState(LivePostCameraRole.Inset, 0, Quality());
        LiveNativePostStartup.InitializeMain(main, true, true, 45);
        Assert.That(main.Dof.AutoDisable, Is.True); Assert.That(inset.Dof.AutoDisable, Is.False);
        Assert.That(main.Dof.MaxFocalSize, Is.EqualTo(45)); Assert.That(main.Bloom.threshold, Is.EqualTo(.25f));
        Assert.That(main.Bloom.isEnabledDiffusion, Is.False);
        main.Dof.FocalSize = 45; main.Bloom.IsEnableBloom = false;
        main.Films[2] = Film(PostFilmMode.VignetteMul, 0);
        Assert.That(main.DrawType, Is.EqualTo(LivePostDrawType.OverlayOnly));
        main.Quality = Quality(film:false); Assert.That(main.DrawType, Is.EqualTo(LivePostDrawType.None));
    }
    [Test]
    public void ExactQualityDimensionsAndMaxCocDoNotUseHdrOrInventedBlurMode()
    {
        var normal = Quality(); var high = Quality(q:LiveGraphics3DQuality.Resolution4k);
        Assert.That(normal.DofSize(113, 77), Is.EqualTo(new Vector2Int(56, 38)));
        Assert.That(normal.BloomSize(113, 77), Is.EqualTo(new Vector2Int(28, 19)));
        Assert.That(high.DofSize(113, 77), Is.EqualTo(new Vector2Int(640, 360)));
        Assert.That(high.BloomSize(113, 77), Is.EqualTo(new Vector2Int(14, 9)));
        Assert.That(high.BloomSize(113, 77, new Vector2Int(640, 360)), Is.EqualTo(new Vector2Int(320, 180)));
        Assert.That(Quality(q:LiveGraphics3DQuality.Resolution4k, vertical:true).DofSize(113, 77), Is.EqualTo(new Vector2Int(360, 640)));
        Assert.That(LiveNativePostParameters.MaxCoc(1.75f, 360), Is.EqualTo((1.75f / 50 * 4 + 6) / 360).Within(1e-8f));
        Assert.That(LiveNativePostParameters.MaxCoc(1000, 10), Is.EqualTo(.05f));
    }
    [Test]
    public void FocalPointSubtractsNearButWorldPositionDoesNotAndSignedBandSurvives()
    {
        var go = new GameObject("Focal native test", typeof(Camera));
        try
        {
            var c = go.GetComponent<Camera>(); c.transform.SetPositionAndRotation(new Vector3(13, 7, -21), Quaternion.Euler(9, 25, 3));
            c.nearClipPlane = 2; c.farClipPlane = 102;
            var d = LivePostDof.NativeDefault(); d.FocalType = LiveDofFocalType.Point; d.FocalPoint = 22;
            Assert.That(d.Focal01(c), Is.EqualTo(.2f).Within(1e-5));
            d.FocalType = LiveDofFocalType.Position; d.FocalPosition = c.transform.position + c.transform.forward * 22;
            Assert.That(d.Focal01(c), Is.EqualTo(.22f).Within(1e-5));
            d.FocalSize = -10; d.Smoothness = 0;
            Assert.That(d.Curve(c).z, Is.EqualTo(.17f).Within(1e-5));
            Assert.That(d.Curve(c).x, Is.EqualTo(1 / (.22f * .1f)).Within(1e-3));
        }
        finally { Object.DestroyImmediate(go); }
    }
    [Test]
    public void RegistryRetainsHiddenIdentityRejectsAliasesAndReleasesAllCameraResources()
    {
        var root = new GameObject("post registry owner"); var a = new GameObject("a", typeof(Camera)); var b = new GameObject("b", typeof(Camera));
        var registry = new LiveCameraPostRegistry(root, Quality());
        try
        {
            var ca = a.GetComponent<Camera>(); var cb = b.GetComponent<Camera>();
            ca.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var marker = registry.Bind(ca, LivePostCameraRole.Inset, 3); registry.Bind(cb, LivePostCameraRole.Monitor);
            var s = registry.State(ca); int released = 0; s.Releasing += () => released++;
            s.Bloom.intensity = 19; ca.targetTexture = null; a.SetActive(false);
            Assert.That(marker.TryGetPostState(out var retained), Is.True); Assert.That(retained.Bloom.intensity, Is.EqualTo(19));
            Assert.Throws<InvalidOperationException>(() => registry.Bind(ca, LivePostCameraRole.Inset, 4));
            Assert.Throws<InvalidOperationException>(() => registry.ApplyMainFog(cb, new LivePostFog { Height = true }));
            Assert.That(registry.State(cb).HasWork, Is.False);
            registry.Dispose(); Assert.That(released, Is.EqualTo(1));
            Assert.That(ca.GetUniversalAdditionalCameraData().renderPostProcessing, Is.True);
            Assert.That(marker.TryGetPostState(out _), Is.False); Assert.That(LiveCameraBloomOwner.OwnsPostIdentity(ca), Is.True);
            Assert.That(LiveBloomRenderFeature.TryGetRenderParameters(ca, true, out _, out _), Is.False);
            using (var next = new LiveCameraPostRegistry(root, Quality()))
            { next.Bind(ca, LivePostCameraRole.Inset, 0); Assert.That(next.State(ca), Is.Not.SameAs(s)); Assert.That(next.State(ca).Bloom.intensity, Is.EqualTo(.75f)); }
        }
        finally { registry.Dispose(); Object.DestroyImmediate(a); Object.DestroyImmediate(b); Object.DestroyImmediate(root); }
    }
    [Test]
    public void FilmCornerExpansionAndMovieTimeUseIntegerFrameAndHeldFields()
    {
        var c = new LiveTimelineKeyPostFilmData { frame = 10, colorType = PostColorType.Color2TopBottom, color0 = Color.red, color1 = Color.blue,
            color2 = Color.green, color3 = Color.white, FilmScale = new Vector2(2, 4), movieSpeed = -2, movieResId = 7, movieFrameOffset = 13,
            filmMode = PostFilmMode.Lerp, filmPower = .25f };
        var n = new LiveTimelineKeyPostFilmData { frame = 70, interpolateType = LiveCameraInterpolateType.Linear, color0 = Color.white,
            color1 = Color.black, FilmScale = Vector2.one, movieSpeed = -4, movieResId = 1, movieFrameOffset = 99, filmPower = .75f };
        var f = LiveMultiCameraPostEvaluator.Film(c, n, 40);
        Assert.That(f.Value.color0, Is.EqualTo(new Color(1, .5f, .5f, 1))); Assert.That(f.Value.color1, Is.EqualTo(f.Value.color0));
        Assert.That(f.Value.color2, Is.EqualTo(new Color(0, 0, .5f, 1))); Assert.That(f.Value.color3, Is.EqualTo(f.Value.color2));
        Assert.That(f.MovieTime, Is.EqualTo(-1.5f)); Assert.That(f.MovieResourceId, Is.EqualTo(7)); Assert.That(f.MovieFrameOffset, Is.EqualTo(13));
    }
    [Test]
    public void DofGroupOrdinalLookAtAndDestinationIdAreDifferentAxes()
    {
        var owner = new GameObject("ordinal owner"); var a = new GameObject("a", typeof(Camera)); var b = new GameObject("b", typeof(Camera));
        using (var registry = new LiveCameraPostRegistry(owner, Quality()))
        try
        {
            registry.Bind(a.GetComponent<Camera>(), LivePostCameraRole.Inset, 0); registry.Bind(b.GetComponent<Camera>(), LivePostCameraRole.Inset, 1);
            var k = new LiveTimelineKeyMultiCameraPostEffectDOFData { frame = 0, attribute = (LiveTimelineKeyAttribute)(LiveTimelineKeyPostEffectDOFData.ATTR_USE_LOOKAT | LiveTimelineKeyPostEffectDOFData.ATTR_ENABLE_DOF) };
            var g = new LiveTimelineMultiCameraPostEffectDOFData { MultiCameraNo = 1, keys = new LiveTimelineKeyMultiCameraPostEffectDOFDataList() }; g.keys.thisList.Add(k);
            LiveMultiCameraPostEvaluator.DispatchDof(new[] { g }, 0, TimelinePlayerMode.Default, new[] { new Vector3(9, 8, 7) }, _ => Vector3.zero, registry);
            Assert.That(registry.State(b.GetComponent<Camera>()).Dof.FocalPosition, Is.EqualTo(new Vector3(9, 8, 7)));
            Assert.That(registry.State(a.GetComponent<Camera>()).Dof.Enabled, Is.False);
        }
        finally { Object.DestroyImmediate(a); Object.DestroyImmediate(b); Object.DestroyImmediate(owner); }
    }
    [Test]
    public void CurvesUseIOver256AndTruncationAndKeepFourthRowZero()
    {
        var c = LiveNativeColorCurves.NativeDefault(); c.Enabled = true;
        var rgb = new Color32[1024]; var depth = new Color32[1024]; var z = new Color32[256];
        LiveNativeColorCurves.WritePixels(c, rgb, depth, z);
        Assert.That(rgb[255].r, Is.EqualTo(254)); Assert.That(rgb[128].r, Is.EqualTo(127)); Assert.That(rgb[1023], Is.EqualTo(default(Color32)));
        c.BlendRate = .5f; c.BlendRed = AnimationCurve.Linear(0, 1, 1, 1);
        LiveNativeColorCurves.WritePixels(c, rgb, depth, z); Assert.That(rgb[0].r, Is.EqualTo(127));
    }
    [Test]
    public void ResolvedTargetsRebindOnlyTheirQueuedCameraAndRejectForeignIdentity()
    {
        var owner = new GameObject("post resolve owner");
        var mainObject = new GameObject("post resolve main", typeof(Camera));
        var insetObject = new GameObject("post resolve inset", typeof(Camera));
        var foreignObject = new GameObject("post resolve foreign", typeof(Camera));
        var feature = ScriptableObject.CreateInstance<LiveCameraPostRenderFeature>();
        var color = new RenderTexture(13, 9, 0); color.Create();
        var depth = new RenderTexture(13, 9, 24, RenderTextureFormat.Depth); depth.Create();
        var colorHandle = UnityEngine.Rendering.RTHandles.Alloc(color);
        var depthHandle = UnityEngine.Rendering.RTHandles.Alloc(depth);
        var registry = new LiveCameraPostRegistry(owner, Quality());
        try
        {
            var main = mainObject.GetComponent<Camera>(); var inset = insetObject.GetComponent<Camera>();
            main.enabled = inset.enabled = foreignObject.GetComponent<Camera>().enabled = false;
            registry.Bind(main, LivePostCameraRole.Main); registry.Bind(inset, LivePostCameraRole.Inset, 0);
            registry.State(main).Bloom.IsEnableBloom = true; registry.State(inset).Bloom.IsEnableBloom = true;
            feature.Bind(registry);
            var get = typeof(LiveCameraPostRenderFeature).GetMethod("Get", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var mainArguments = new object[] { main, null }; var insetArguments = new object[] { inset, null };
            Assert.That(get.Invoke(feature, mainArguments), Is.True);
            Assert.That(get.Invoke(feature, insetArguments), Is.True);
            feature.RebindTargets(main, colorHandle, depthHandle);
            var type = mainArguments[1].GetType();
            Assert.That(type.GetField("Source").GetValue(mainArguments[1]), Is.SameAs(colorHandle));
            Assert.That(type.GetField("Depth").GetValue(mainArguments[1]), Is.SameAs(depthHandle));
            Assert.That(type.GetField("HasResolvedDepth").GetValue(mainArguments[1]), Is.True);
            Assert.That(type.GetField("Source").GetValue(insetArguments[1]), Is.Null);
            Assert.Throws<InvalidOperationException>(() => feature.RebindTargets(foreignObject.GetComponent<Camera>(), colorHandle, depthHandle));
            registry.Dispose();
            Assert.Throws<InvalidOperationException>(() => feature.RebindTargets(main, colorHandle, depthHandle));
        }
        finally
        {
            registry.Dispose(); feature.Dispose(); Object.DestroyImmediate(feature);
            colorHandle.Release(); depthHandle.Release();
            Object.DestroyImmediate(mainObject); Object.DestroyImmediate(insetObject); Object.DestroyImmediate(foreignObject); Object.DestroyImmediate(owner);
        }
    }
    private static LivePostFilm Film(PostFilmMode mode, float power) => new LivePostFilm
    { Value = new PostFilmUpdateInfo { filmMode = mode, filmPower = power, FilmScale = Vector2.one } };
}
