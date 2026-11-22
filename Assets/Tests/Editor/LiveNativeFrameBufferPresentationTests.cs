using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Presentation = Gallop.Live.LiveNativeFrameBufferPresentation;

public sealed class LiveNativeFrameBufferPresentationTests
{
    [Test]
    public void LiveDirectionUsesNativeDisplayModeSixEightAndNoneDoesNotInventVertical()
    {
        var quality = LiveNativeFrameBufferTestData.Quality(new Vector2Int(1080, 1920));
        var ui = new Presentation.UiFrame(new Vector2(1080, 607.5f), true, 1920, true, .93f);
        Assert.That(Presentation.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Landscape, ui).Parameters.Pass, Is.EqualTo(6));
        Assert.That(Presentation.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, ui).Parameters.Pass, Is.EqualTo(8));
        Assert.That(Presentation.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.None, ui).HasTransition, Is.False);
        Assert.That(Presentation.SelectDisplayArea(Presentation.DisplayMode.Landscape, new Vector2(10, 20), new Vector2(30, 40), new Vector2(50, 60), Vector2.zero), Is.EqualTo(new Vector2(50, 60)));
        Assert.That(Presentation.SelectDisplayArea(Presentation.DisplayMode.Portrait, new Vector2(10, 20), new Vector2(30, 40), new Vector2(50, 60), Vector2.zero), Is.EqualTo(new Vector2(30, 40)));
    }
    [Test]
    public void PortraitFittingMatchesNativeFloatOrderForTallUiAndNonWideBranch()
    {
        var tall = new Presentation.UiFrame(new Vector2(901, 511), true, 1973, true, .87f);
        Presentation.FitPortrait(new Vector2Int(1681, 947), new Vector2Int(901, 1973), tall, true, out var x, out var y, out var ox, out var oy, out var fov);
        Assert.That(x, Is.EqualTo(947f * 901 / 1681 / 511));
        Assert.That(y, Is.EqualTo(1973f / 511));
        Assert.That(ox, Is.EqualTo((1973f * 16 / 9 - 901) * .5f / (1973f * 16 / 9)));
        Assert.That(oy, Is.EqualTo((1f - .87f) * y)); Assert.That(fov, Is.EqualTo(1));
        var wide = new Presentation.UiFrame(new Vector2(1080, 713), true, 1080, true, .81f);
        Presentation.FitPortrait(new Vector2Int(1920, 1080), new Vector2Int(1920, 1080), wide, false, out x, out y, out ox, out oy, out fov);
        float factor = (16f / 9) / (1080f / 1920);
        Assert.That(fov, Is.EqualTo(factor)); Assert.That(x, Is.EqualTo((1080f * 1080 / 1920 / 713) / factor));
        Assert.That(oy, Is.EqualTo((713 - 1080f * 1080 / 1920) * .5f / 713));
    }
    [TestCase(0f, true, true)]
    [TestCase(99f, false, true)]
    [TestCase(99f, true, false)]
    public void MissingSmallNativeUiInputsRetainExactOneZeroDefaults(float width, bool canvas, bool contents)
    {
        Presentation.FitPortrait(new Vector2Int(1920, 1080), new Vector2Int(1080, 1920), new Presentation.UiFrame(new Vector2(width, 50), canvas, 1920, contents, .8f), false,
            out var x, out var y, out var ox, out var oy, out var factor);
        Assert.That(x, Is.EqualTo(1)); Assert.That(y, Is.EqualTo(1)); Assert.That(factor, Is.EqualTo(1)); Assert.That(ox, Is.Zero); Assert.That(oy, Is.Zero);
    }
    [Test]
    public void FullPortraitOverridesFitButNotPortraitWithBackDirection()
    {
        var q = LiveNativeFrameBufferTestData.Quality(new Vector2Int(901, 1973));
        var result = Presentation.EvaluateDirection(q, q.VirtualResolution3D, LiveNativeFrameBuffer.DrawDirection.PortraitWithBack,
            new Presentation.UiFrame(new Vector2(901, 511), true, 1973, true, .79f), true);
        Assert.That(result.Parameters.Pass, Is.EqualTo(8)); Assert.That(result.Parameters.LowResFixScaleX, Is.EqualTo(1));
        Assert.That(result.Parameters.LowResFixScaleY, Is.EqualTo(1)); Assert.That(result.Parameters.LowResOffsetY, Is.Zero);
        Assert.That(result.FieldOfViewFactor, Is.EqualTo(q.VirtualResolution3D.y / (q.VirtualResolution3D.x * (16f / 9))));
    }
    [Test]
    public void CameraGlobalAndFovScopesRestorePreviousValuesWithoutClobberingForeignWriters()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("RenderTexture owner requires GPU; skip is not verification.");
        var go = new GameObject("Scoped native camera"); var camera = go.AddComponent<Camera>(); camera.enabled = false; camera.fieldOfView = 31;
        var registry = new LiveCameraPostRegistry(go, default); registry.Bind(camera, LivePostCameraRole.Main);
        var previous = Shader.GetGlobalTexture("_GallopColorBuffer");
        var owner = new LiveNativeFrameBuffer(LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29)), LiveNativeFrameBufferTestData.Settings());
        try
        {
            owner.BindSource(camera, LiveNativeFrameBuffer.SourceRole.Main, owner.NormalColor, LiveNativeFrameBuffer.AntiAliasRequest.None); owner.SetMain(camera);
            owner.BindPresentation((q, size) => new Presentation.Evaluation(owner.ParametersForDirection(LiveNativeFrameBuffer.DrawDirection.Landscape), 1.3f));
            using (owner.BeginGlobalBinding(camera, registry)) Assert.That(Shader.GetGlobalTexture("_GallopColorBuffer"), Is.SameAs(owner.NormalColor));
            Assert.That(Shader.GetGlobalTexture("_GallopColorBuffer"), Is.SameAs(previous));
            using (owner.BeginFieldOfView(camera))
            {
                Assert.That(camera.fieldOfView, Is.EqualTo(31 * 1.3f));
                using (owner.BeginFieldOfView(camera)) Assert.That(camera.fieldOfView, Is.EqualTo(31 * 1.3f), "nested central/capture hooks cannot accumulate fitting");
            }
            Assert.That(camera.fieldOfView, Is.EqualTo(31));
            using (owner.BeginGlobalBinding(camera, registry)) Shader.SetGlobalTexture("_GallopColorBuffer", Texture2D.blackTexture);
            Assert.That(Shader.GetGlobalTexture("_GallopColorBuffer"), Is.SameAs(Texture2D.blackTexture));
        }
        finally { Shader.SetGlobalTexture("_GallopColorBuffer", previous); owner.Dispose(); registry.Dispose(); Object.DestroyImmediate(go); }
    }
}

// Native UI layout input regressions are deliberately independent of framebuffer allocation/GPU.
// The installed-reader test is explicit and uses the existing process-only Persistent path contract.
public sealed class LiveNativePresentationLayoutTests
{
    [Test]
    public void ReleaseRectOffsetsRetainOwnerParentAnchorsPivotLocalZScaleAndRotation()
    {
        var spec = Spec(19, 7, new long[] { 23, 29 }, 4);
        byte[] bytes = Encode(spec); var actual = Parse(spec.Id, bytes);
        Assert.That(bytes.Length, Is.EqualTo(132));
        Assert.That(actual.Id, Is.EqualTo(19)); Assert.That(actual.Owner, Is.EqualTo(spec.Owner));
        Assert.That(actual.Parent, Is.EqualTo(7)); CollectionAssert.AreEqual(spec.Children, actual.Children);
        Assert.That(actual.LocalPosition, Is.EqualTo(spec.Position)); Assert.That(actual.Scale, Is.EqualTo(spec.Scale));
        Assert.That(actual.Rotation, Is.EqualTo(spec.Rotation)); Assert.That(actual.AnchorMin, Is.EqualTo(spec.Min));
        Assert.That(actual.AnchorMax, Is.EqualTo(spec.Max)); Assert.That(actual.AnchoredPosition, Is.EqualTo(spec.Anchored));
        Assert.That(actual.SizeDelta, Is.EqualTo(spec.Size)); Assert.That(actual.Pivot, Is.EqualTo(spec.Pivot));
        bytes[40] ^= 1; Assert.That(actual.Scale, Is.EqualTo(spec.Scale), "parsed immutable values must not alias the input bytes");
    }

    [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
    public void ValidUnitNonunitNonuniformMirroredAndRotatedRecordsAreNotRejected(int profile)
    {
        var spec = Spec(2, 1, Array.Empty<long>(), profile); var actual = Parse(spec.Id, Encode(spec));
        Assert.That(actual.Scale, Is.EqualTo(spec.Scale)); Assert.That(actual.Rotation, Is.EqualTo(spec.Rotation));
        Assert.That(actual.LocalPosition.z, Is.EqualTo(spec.Position.z));
    }

    [Test]
    public void PreviouslyRejectedInstalledPausePayloadKeepsItsScaleTwoWithoutAnIdentitySubstitution()
    {
        // resources.assets SHA2565b149210b7ebef934cf35d2e9f025c903e66f6e09f18348f601cce414c8d054e,
        // path872543,108bytes at108213864: LiveView._landscapePauseButton1359061's RectTransform.
        // This is a pinned regression WITNESS, not a production ID/scale/default.
        byte[] bytes = Hex("0000000011070000000000000000008000000080000000800000803f00000000000000000000000000000040000000400000803f00000000000000003eb20d000000000000000000000000000000803f0000803f000000000000000000000000000000000000003f0000003f");
        var actual = Parse(872543, bytes);
        Assert.That(actual.Scale, Is.EqualTo(new Vector3(2, 2, 1)));
        Assert.That(actual.Owner, Is.EqualTo(1809)); Assert.That(actual.Parent, Is.EqualTo(897598)); Assert.That(actual.Pivot, Is.EqualTo(new Vector2(.5f, .5f)));
    }

    [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
    [TestCase(5)] [TestCase(6)] [TestCase(7)] [TestCase(8)] [TestCase(9)]
    public void MalformedRectDataStillFailsInsteadOfSkippingTheRecord(int fault)
    {
        var spec = Spec(19, 7, new long[] { 23, 29 }, 4); byte[] bytes = Encode(spec);
        switch (fault)
        {
            case 0: Array.Resize(ref bytes, bytes.Length - 1); break;
            case 1: Array.Resize(ref bytes, bytes.Length + 4); break;
            case 2: Put(bytes, 52, BitConverter.GetBytes(-1)); break;
            case 3: Put(bytes, 0, BitConverter.GetBytes(1)); break;
            case 4: Put(bytes, 52, BitConverter.GetBytes(2049)); break;
            case 5: Put(bytes, 56 + 24 + 4, BitConverter.GetBytes(spec.Id)); break;
            case 6: Put(bytes, 56 + 12 + 4, BitConverter.GetBytes(23L)); break;
            case 7: Put(bytes, 56 + 4, BitConverter.GetBytes(spec.Id)); break;
            case 8: Put(bytes, 28, BitConverter.GetBytes(float.NaN)); break;
            case 9: Array.Clear(bytes, 12, 16); break;
        }
        Assert.Throws<InvalidDataException>(() => Parse(spec.Id, bytes));
    }

    [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)] [TestCase(5)]
    public void DisconnectedCyclicMissingOrMisownedLayoutFailsBeforeObjectConstruction(int fault)
    {
        var specs = Chain(0);
        long root = 1, contents = 2, landscape = 4;
        switch (fault)
        {
            case 0: specs.Add(specs[0]); break;
            case 1: specs[0].Parent = 500; break;
            case 2: specs[2].Parent = 6; specs[5].Parent = 3; break;
            case 3: specs[0].Children = Array.Empty<long>(); break;
            case 4: contents = 3; break;
            case 5: landscape = 500; break;
        }
        Assert.Throws<InvalidDataException>(() => Layout(specs, root, contents, landscape));
    }

    [TestCase(0, 0)] [TestCase(1, 0)] [TestCase(2, 0)] [TestCase(3, 0)] [TestCase(4, 0)]
    [TestCase(0, 1)] [TestCase(1, 1)] [TestCase(2, 1)] [TestCase(3, 1)] [TestCase(4, 1)]
    [TestCase(0, 2)] [TestCase(1, 2)] [TestCase(2, 2)] [TestCase(3, 2)] [TestCase(4, 2)]
    public void ParsedAncestorChainsMatchUnityCornersAndProjectionInEveryDisplayMode(int profile, int mode)
    {
        var specs = Chain(profile); var layout = Layout(specs);
        var lifetime = new GameObject("foreign lifetime parent"); var rig = new GameObject("independent UI camera rig");
        var camera = rig.AddComponent<Camera>(); camera.enabled = false; camera.orthographic = true;
        camera.nearClipPlane = .75f; camera.farClipPlane = 127; camera.orthographicSize = 17.25f;
        camera.pixelRect = new Rect(83, 41, 683, 997); camera.aspect = 1.31f;
        rig.transform.SetPositionAndRotation(new Vector3(27, -19, 43), Quaternion.Euler(13, -27, 31));
        lifetime.transform.SetPositionAndRotation(new Vector3(-51, 39, 7), Quaternion.Euler(-21, 37, 46));
        lifetime.transform.localScale = new Vector3(-1.3f, 2.1f, .8f);
        Matrix4x4 originalLifetime = lifetime.transform.localToWorldMatrix, originalCamera = camera.worldToCameraMatrix;
        var expectedCanvas = new GameObject("independent native UI plane", typeof(RectTransform)).GetComponent<RectTransform>();
        var expected = new Dictionary<long, RectTransform>();
        LiveNativeFrameBufferSettings.LayoutInstance instance = null;
        try
        {
            instance = layout.Create(camera, lifetime.transform);
            foreach (var spec in specs)
                expected.Add(spec.Id, new GameObject("independent rect " + spec.Id, typeof(RectTransform)).GetComponent<RectTransform>());
            foreach (var spec in specs)
            {
                var target = expected[spec.Id]; target.SetParent(spec.Id == 1 ? expectedCanvas : expected[spec.Parent], false);
                ApplyIndependent(target, spec);
            }
            var actual = Nodes(instance);
            for (int pass = 0; pass < 2; pass++)
            {
                var logical = mode == 0
                    ? (pass == 0 ? new Vector2Int(2167, 1099) : new Vector2Int(1973, 901))
                    : (pass == 0 ? new Vector2Int(1099, 2167) : new Vector2Int(901, 1973));
                var quality = Quality(logical, mode == 2);
                var safe = mode == 0
                    ? (pass == 0 ? new Rect(91, 37, 1941, 1003) : new Rect(57, 23, 1823, 849))
                    : (pass == 0 ? new Rect(37, 91, 1003, 1941) : new Rect(23, 57, 849, 1823));
                var displayMode = mode == 0 ? Presentation.DisplayMode.Landscape : Presentation.DisplayMode.Portrait;
                camera.pixelRect = pass == 0 ? new Rect(83, 41, 683, 997) : new Rect(117, 73, 739, 1109);
                camera.aspect = pass == 0 ? 1.31f : .79f;
                expectedCanvas.anchorMin = expectedCanvas.anchorMax = expectedCanvas.pivot = new Vector2(.5f, .5f);
                expectedCanvas.sizeDelta = logical;
                expectedCanvas.SetPositionAndRotation(camera.transform.position + camera.transform.forward * camera.nearClipPlane, camera.transform.rotation);
                float yScale = camera.orthographicSize * 2 / logical.y;
                expectedCanvas.localScale = new Vector3(camera.orthographicSize * 2 * camera.aspect / logical.x, yScale, yScale);
                SetIndependentSafeRect(expected[2], expected[1], safe);
                if (mode == 1) expected[6].sizeDelta = new Vector2(0, logical.x / (16f / 9f));
                foreach (var target in expected.Values) target.ForceUpdateRectTransforms();
                var evaluated = instance.Evaluate(quality, quality.VirtualResolution3D, displayMode, safe);
                var a = new Vector3[4]; var b = new Vector3[4];
                foreach (var spec in specs)
                {
                    Assert.That(actual[spec.Id].localScale, Is.EqualTo(spec.Scale), "authored scale " + spec.Id);
                    Assert.That(Quaternion.Angle(actual[spec.Id].localRotation, spec.Rotation), Is.LessThan(.03f), "authored rotation " + spec.Id);
                    Assert.That(actual[spec.Id].localPosition.z, Is.EqualTo(spec.Position.z), "authored Z " + spec.Id);
                    Assert.That(actual[spec.Id].anchorMin, Is.EqualTo(spec.Min)); Assert.That(actual[spec.Id].anchorMax, Is.EqualTo(spec.Max));
                    Assert.That(actual[spec.Id].pivot, Is.EqualTo(spec.Pivot));
                    actual[spec.Id].GetWorldCorners(a); expected[spec.Id].GetWorldCorners(b);
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 transported = expectedCanvas.TransformPoint(instance.GameCanvas.InverseTransformPoint(a[i]));
                        Assert.That(Vector3.Distance(transported, b[i]), Is.LessThan(.0002f), "exact Unity corner " + spec.Id + "/" + i);
                        Assert.That(Vector3.Distance(camera.WorldToViewportPoint(transported), camera.WorldToViewportPoint(b[i])), Is.LessThan(.0002f), "projected corner " + spec.Id + "/" + i);
                    }
                }
                expected[2].GetWorldCorners(b);
                var selected = mode == 0 ? expected[8] : expected[6]; // native full-portrait pause override, NOT the fade RawImage
                var frame = new Presentation.UiFrame(selected.rect.size, true, expectedCanvas.rect.height, true, camera.WorldToViewportPoint(b[1]).y);
                var oracle = Presentation.Evaluate(quality, quality.VirtualResolution3D, displayMode, frame);
                AssertParameters(evaluated, oracle);
                var snapshot = new Presentation.UiBindings(camera, instance.GameCanvas, instance.ContentsRoot, actual[4], actual[6], actual[8])
                    .Snapshot(displayMode, expectedCanvas.localToWorldMatrix * instance.GameCanvas.worldToLocalMatrix);
                Assert.That(snapshot.DisplayArea.x, Is.EqualTo(frame.DisplayArea.x));
                // Protected native-init-layout-diagnostic-01: independent float32 anchor
                // arithmetic gives Y=0x441570F9 vs SetSizeWithCurrentAnchors0x441570F8
                // in landscape pass0 (delta=2^-14 UI units). X/pass1/portrait are exact;
                // all corner/projection assertions above remain unchanged.
                if (mode == 0 && pass == 0)
                {
                    int actualBits = BitConverter.ToInt32(BitConverter.GetBytes(snapshot.DisplayArea.y), 0);
                    int expectedBits = BitConverter.ToInt32(BitConverter.GetBytes(frame.DisplayArea.y), 0);
                    Assert.That(snapshot.DisplayArea.y > 0f && !float.IsInfinity(snapshot.DisplayArea.y), Is.True);
                    Assert.That(frame.DisplayArea.y > 0f && !float.IsInfinity(frame.DisplayArea.y), Is.True);
                    Assert.That(System.Math.Abs((long)actualBits - expectedBits), Is.LessThanOrEqualTo(1L),
                        $"local display Y: actual={snapshot.DisplayArea.y:R} (0x{actualBits:X8}), expected={frame.DisplayArea.y:R} (0x{expectedBits:X8})");
                }
                else Assert.That(snapshot.DisplayArea.y, Is.EqualTo(frame.DisplayArea.y));
                Assert.That(snapshot.ContentsTopViewportY, Is.EqualTo(frame.ContentsTopViewportY).Within(.00002f));
                if (mode == 2) Assert.That(actual[6].sizeDelta, Is.EqualTo(specs.Single(s => s.Id == 6).Size), "full portrait does not initialize ordinary portrait UI");
                Assert.That(instance.ViewRoot, Is.Not.SameAs(instance.GameCanvas), "camera transport must not replace the authored view root");
                Assert.That(lifetime.transform.localToWorldMatrix, Is.EqualTo(originalLifetime));
                Assert.That(camera.worldToCameraMatrix, Is.EqualTo(originalCamera));
            }
        }
        finally
        {
            instance?.Dispose();
            foreach (var target in expected.Values) if (target != null) Object.DestroyImmediate(target.gameObject);
            Object.DestroyImmediate(expectedCanvas.gameObject); Object.DestroyImmediate(rig); Object.DestroyImmediate(lifetime);
        }
    }

    [Test]
    public void MirroredRotatedMeasurementControlsDoNotRotateScaleOrFlipFullscreenBlitParameters()
    {
        var root = new GameObject("UI input lifetime"); var camera = root.AddComponent<Camera>(); camera.enabled = false;
        camera.orthographic = true; camera.orthographicSize = 5; camera.pixelRect = new Rect(47, 23, 600, 900);
        var quality = Quality(new Vector2Int(901, 1973), false); var safe = new Rect(17, 41, 853, 1881);
        using (var instance = Layout(Chain(0)).Create(camera, root.transform))
        {
            try
            {
                var nodes = Nodes(instance);
                var before = instance.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, safe);
                var cornersBefore = new Vector3[4]; nodes[6].GetWorldCorners(cornersBefore);
                nodes[6].localRotation = Quaternion.Euler(0, 0, 63); nodes[6].localScale = new Vector3(-3, 2, .7f);
                nodes[5].localRotation = Quaternion.Euler(17, 0, -19); nodes[5].localScale = new Vector3(1.7f, .4f, 2);
                var after = instance.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, safe);
                AssertParameters(after, before);
                var cornersAfter = new Vector3[4]; nodes[6].GetWorldCorners(cornersAfter);
                Assert.That(Vector3.Distance(cornersAfter[1], cornersBefore[1]), Is.GreaterThan(1), "nonvacuous transformed UI geometry");
                Assert.That(after.Parameters.Pass, Is.EqualTo(8));
            }
            finally { instance.Dispose(); Object.DestroyImmediate(root); }
        }
    }

    [Test]
    public void SnapshotUsesOrderedTopLeftNotRotatedWorldAabbAndNoneRetainsPreviousDisplay()
    {
        var root = new GameObject("native UI snapshot"); var camera = root.AddComponent<Camera>(); camera.enabled = false;
        camera.orthographic = true; camera.orthographicSize = 5; camera.pixelRect = new Rect(71, 37, 800, 1200);
        var canvas = new GameObject("game canvas", typeof(RectTransform)).GetComponent<RectTransform>();
        var contents = new GameObject("contents", typeof(RectTransform)).GetComponent<RectTransform>();
        try
        {
            contents.SetParent(canvas, false); canvas.sizeDelta = new Vector2(6, 9);
            contents.sizeDelta = new Vector2(3, 5); contents.anchoredPosition3D = new Vector3(.3f, -.4f, 5);
            contents.localScale = new Vector3(-1.2f, 1.4f, 1); contents.localRotation = Quaternion.Euler(13, 17, -67);
            var corners = new Vector3[4]; contents.GetWorldCorners(corners);
            var bindings = new Presentation.UiBindings(camera, canvas, contents, contents, null, null);
            var frame = bindings.Snapshot(Presentation.DisplayMode.Landscape);
            Assert.That(frame.DisplayArea, Is.EqualTo(contents.rect.size));
            Assert.That(frame.ContentsTopViewportY, Is.EqualTo(camera.WorldToViewportPoint(corners[1]).y));
            Assert.That(Mathf.Abs(frame.ContentsTopViewportY - corners.Max(c => camera.WorldToViewportPoint(c).y)), Is.GreaterThan(.01f));
            contents.sizeDelta = new Vector2(7, 8);
            Assert.That(bindings.Snapshot(Presentation.DisplayMode.None).DisplayArea, Is.EqualTo(frame.DisplayArea));
        }
        finally { Object.DestroyImmediate(contents.gameObject); Object.DestroyImmediate(canvas.gameObject); Object.DestroyImmediate(root); }
    }

    [TestCase(1)] [TestCase(3)] [TestCase(8)]
    public void PartialConstructionRollsBackEveryAllocatedRectWithoutDestroyingBorrowedObjects(int failAt)
    {
        var parent = new GameObject("foreign parent"); var cameraObject = new GameObject("foreign camera");
        var camera = cameraObject.AddComponent<Camera>(); camera.enabled = false;
        var allocated = new List<RectTransform>();
        Action<RectTransform> fail = target => { allocated.Add(target); if (allocated.Count == failAt) throw new InvalidOperationException("injected allocation boundary"); };
        try
        {
            var constructor = typeof(LiveNativeFrameBufferSettings.LayoutInstance).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null,
                new[] { typeof(LiveNativeFrameBufferSettings.PresentationLayout), typeof(Camera), typeof(Transform), typeof(Action<RectTransform>) }, null);
            var error = Assert.Throws<InvalidOperationException>(() => Invoke(() => constructor.Invoke(new object[] { Layout(Chain(0)), camera, parent.transform, fail })));
            Assert.That(error.Message, Is.EqualTo("injected allocation boundary"));
            Assert.That(allocated.Count, Is.EqualTo(failAt)); Assert.That(allocated.All(t => t == null), Is.True, "no orphaned partial hierarchy");
            Assert.That(parent != null && camera != null, Is.True); Assert.That(parent.transform.childCount, Is.Zero);
        }
        finally { foreach (var target in allocated) if (target != null) Object.DestroyImmediate(target.gameObject); Object.DestroyImmediate(parent); Object.DestroyImmediate(cameraObject); }
    }

    [Test]
    public void ReparentedOwnedRectsAreReleasedButForeignCameraParentAndChildSurvive()
    {
        var parent = new GameObject("borrowed lifetime"); var other = new GameObject("foreign destination");
        var camera = parent.AddComponent<Camera>(); camera.enabled = false; camera.orthographic = true;
        var foreign = new GameObject("not owned by presentation");
        var instance = Layout(Chain(2)).Create(camera, parent.transform); var owned = Nodes(instance).Values.ToArray();
        var canvas = instance.GameCanvas;
        try
        {
            foreign.transform.SetParent(instance.ViewRoot, false); foreign.transform.localPosition = new Vector3(2, 3, 4);
            Vector3 position = foreign.transform.position; Matrix4x4 parentMatrix = parent.transform.localToWorldMatrix;
            instance.ContentsRoot.SetParent(other.transform, false);
            var quality = Quality(new Vector2Int(901, 1973), false);
            Assert.Throws<InvalidOperationException>(() => instance.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, new Rect(0, 0, 901, 1973)));
            instance.Dispose(); instance.Dispose();
            Assert.That(owned.All(t => t == null), Is.True); Assert.That(canvas == null, Is.True);
            Assert.That(foreign != null && camera != null && parent != null && other != null, Is.True);
            Assert.That(foreign.transform.parent, Is.SameAs(parent.transform)); Assert.That(Vector3.Distance(foreign.transform.position, position), Is.LessThan(.001f));
            Assert.That(parent.transform.localToWorldMatrix, Is.EqualTo(parentMatrix));
            Assert.Throws<ObjectDisposedException>(() => instance.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, new Rect(0, 0, 901, 1973)));
        }
        finally { instance.Dispose(); Object.DestroyImmediate(foreign); Object.DestroyImmediate(other); Object.DestroyImmediate(parent); }
    }

    [Test]
    public void DestroyedBorrowedCameraFailsBeforeAnyLayoutWrites()
    {
        var parent = new GameObject("lifetime"); var rig = new GameObject("camera"); var camera = rig.AddComponent<Camera>(); camera.enabled = false;
        var instance = Layout(Chain(1)).Create(camera, parent.transform);
        try
        {
            var before = instance.ContentsRoot.sizeDelta; Object.DestroyImmediate(rig);
            var quality = Quality(new Vector2Int(901, 1973), false);
            Assert.Throws<InvalidOperationException>(() => instance.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, new Rect(0, 0, 901, 1973)));
            Assert.That(instance.ContentsRoot.sizeDelta, Is.EqualTo(before));
        }
        finally { instance.Dispose(); if (rig != null) Object.DestroyImmediate(rig); Object.DestroyImmediate(parent); }
    }

    [Test, Explicit("Read-only installed native presentation input; set UMAVIEWER_NATIVE_PERSISTENT_PATH. No Config or Unity asset import.")]
    public void InstalledReadRetainsExactLiveViewRoleChainsAndSourceFingerprints()
    {
        string persistent = Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_PERSISTENT_PATH");
        Assert.That(string.IsNullOrWhiteSpace(persistent), Is.False, "explicit installed Persistent path required");
        string root = Directory.GetParent(Path.GetFullPath(persistent)).FullName;
        string scriptPath = Path.Combine(root, "globalgamemanagers.assets"), resourcePath = Path.Combine(root, "resources.assets");
        string beforeScripts = Fingerprint(scriptPath), beforeResources = Fingerprint(resourcePath);
        var settings = LiveNativeFrameBufferSettings.ReadInstalled(persistent); var layout = settings.NativePresentationLayout;
        Assert.That(layout, Is.Not.Null);
        using (var scripts = new NativeFile(scriptPath))
        {
            long viewScript = scripts.FindScript("LiveView"), portraitScript = scripts.FindScript("PortraitUIBase"), buttonScript = scripts.FindScript("ButtonCommon");
            using (var views = new NativeFile(resourcePath, viewScript, "globalgamemanagers.assets"))
            using (var portraits = new NativeFile(resourcePath, portraitScript, "globalgamemanagers.assets"))
            {
                var view = views.Components(viewScript, 16).Single(); long owner; long[] fields;
                using (var r = Reader(view.Value))
                {
                    owner = Ptr(r); r.BaseStream.Position = 28; Text(r);
                    int animations = r.ReadInt32(); for (int i = 0; i < animations; i++) { r.ReadInt32(); Ptr(r, true); }
                    Ptr(r, true); fields = Enumerable.Range(0, 14).Select(_ => Ptr(r, true)).ToArray();
                }
                long ComponentRect(long id, long script)
                {
                    using (var r = Reader(views.Read(id, 114)))
                    {
                        long go = Ptr(r); r.BaseStream.Position = 20; Assert.That(r.ReadInt64(), Is.EqualTo(script));
                        return GoRect(views, go, id);
                    }
                }
                Assert.That(layout.RootId, Is.EqualTo(GoRect(views, owner, view.Key)));
                Assert.That(layout.LandscapeId, Is.EqualTo(ComponentRect(fields[1], buttonScript)), "View+0x58 -> controller+0x98, not RawImage+0x60");
                Assert.That(layout.FullPortraitId, Is.EqualTo(ComponentRect(fields[13], buttonScript)), "View+0xB8 -> controller+0xA8");
                Assert.That(fields[1], Is.Not.EqualTo(fields[2]));
                long portrait = 0;
                foreach (var component in portraits.Components(portraitScript, 32))
                    using (var r = Reader(component.Value))
                    {
                        if (Ptr(r) != fields[4]) continue;
                        GoRect(views, fields[4], component.Key); r.BaseStream.Position = 28; Text(r); portrait = Ptr(r);
                    }
                Assert.That(layout.PortraitId, Is.EqualTo(portrait), "View+0x70 -> PortraitUIBase+0x20 -> controller+0xA0");
                foreach (var actual in layout.Rectangles)
                {
                    using (var r = Reader(views.Read(actual.Id, 224)))
                    {
                        Assert.That(actual.Owner, Is.EqualTo(Ptr(r)));
                        var rotation = new Quaternion(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                        var position = V3(r); var scale = V3(r); int childCount = r.ReadInt32();
                        var children = Enumerable.Range(0, childCount).Select(_ => Ptr(r)).ToArray();
                        Assert.That(actual.Rotation, Is.EqualTo(rotation)); Assert.That(actual.LocalPosition, Is.EqualTo(position)); Assert.That(actual.Scale, Is.EqualTo(scale));
                        CollectionAssert.AreEqual(children, actual.Children); Assert.That(actual.Parent, Is.EqualTo(Ptr(r, true)));
                        Assert.That(actual.AnchorMin, Is.EqualTo(V2(r))); Assert.That(actual.AnchorMax, Is.EqualTo(V2(r)));
                        Assert.That(actual.AnchoredPosition, Is.EqualTo(V2(r))); Assert.That(actual.SizeDelta, Is.EqualTo(V2(r))); Assert.That(actual.Pivot, Is.EqualTo(V2(r)));
                        Assert.That(r.BaseStream.Position, Is.EqualTo(r.BaseStream.Length));
                    }
                    Assert.That(GoRect(views, actual.Owner), Is.EqualTo(actual.Id));
                }
                Assert.That(layout.Rectangles.Any(n => n.Scale != Vector3.one), Is.True, "current installed input must exercise the former rejection, not only unit fixtures");
            }
        }
        Assert.That(Fingerprint(scriptPath), Is.EqualTo(beforeScripts)); Assert.That(Fingerprint(resourcePath), Is.EqualTo(beforeResources));
    }


    [TestCase(0)] [TestCase(1)] [TestCase(2)]
    public void InvalidLayoutEvaluationInputsFailWithoutMutatingBorrowedOrAuthoredState(int fault)
    {
        var root = new GameObject("input validation lifetime"); var camera = root.AddComponent<Camera>(); camera.enabled = false; camera.orthographic = true;
        var instance = Layout(Chain(3)).Create(camera, root.transform);
        try
        {
            var quality = Quality(new Vector2Int(901, 1973), false);
            var size = instance.ContentsRoot.sizeDelta; var position = instance.ContentsRoot.localPosition;
            if (fault == 0)
                Assert.Throws<ArgumentException>(() => instance.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, new Rect(float.NaN, 0, 901, 1973)));
            else if (fault == 1)
                Assert.Throws<ArgumentOutOfRangeException>(() => instance.Evaluate(quality, quality.VirtualResolution3D, (Presentation.DisplayMode)99, new Rect(0, 0, 901, 1973)));
            else
            {
                camera.orthographic = false;
                Assert.Throws<NotSupportedException>(() => instance.Evaluate(quality, quality.VirtualResolution3D, Presentation.DisplayMode.Portrait, new Rect(0, 0, 901, 1973)));
            }
            Assert.That(instance.ContentsRoot.sizeDelta, Is.EqualTo(size)); Assert.That(instance.ContentsRoot.localPosition, Is.EqualTo(position));
        }
        finally { instance.Dispose(); Object.DestroyImmediate(root); }
    }

    sealed class RectSpec
    {
        internal long Id, Owner, Parent; internal long[] Children;
        internal Vector3 Position, Scale; internal Quaternion Rotation;
        internal Vector2 Min, Max, Anchored, Size, Pivot;
    }
    static RectSpec Spec(long id, long parent, long[] children, int profile)
    {
        var scales = new[] { Vector3.one, new Vector3(2, 2, 1), new Vector3(1.3f, .7f, 1.9f), new Vector3(-1.4f, 1.7f, .8f), new Vector3(.8f, 1.2f, 1.6f) };
        var rotations = new[] { Quaternion.identity, Quaternion.identity, new Quaternion(0, 0, .6f, .8f), new Quaternion(0, .6f, 0, .8f), new Quaternion(.5f, .5f, .5f, .5f) };
        return new RectSpec { Id = id, Owner = id + 1000, Parent = parent, Children = children, Position = new Vector3(113, -127, id * .25f),
            Scale = scales[profile], Rotation = rotations[profile], Min = new Vector2(.07f, .11f), Max = new Vector2(.92f, .89f),
            Anchored = new Vector2(7, -13), Size = new Vector2(-14, -7), Pivot = new Vector2(.23f, .68f) };
    }
    static List<RectSpec> Chain(int profile)
    {
        var result = new List<RectSpec> {
            Spec(1, 0, new long[] {2}, profile), Spec(2, 1, new long[] {3,5,7}, profile),
            Spec(3, 2, new long[] {4}, (profile + 1) % 5), Spec(4, 3, Array.Empty<long>(), profile),
            Spec(5, 2, new long[] {6}, (profile + 2) % 5), Spec(6, 5, Array.Empty<long>(), profile),
            Spec(7, 2, new long[] {8}, (profile + 3) % 5), Spec(8, 7, Array.Empty<long>(), profile) };
        result[0].Min = Vector2.zero; result[0].Max = Vector2.one;
        result[5].Min = new Vector2(0, .5f); result[5].Max = new Vector2(1, .5f); result[5].Size = new Vector2(0, 417);
        return result;
    }
    static byte[] Encode(RectSpec s)
    {
        using (var stream = new MemoryStream())
        using (var w = new BinaryWriter(stream))
        {
            void P(long id) { w.Write(0); w.Write(id); }
            void Pair(Vector2 value) { w.Write(value.x); w.Write(value.y); }
            void Triple(Vector3 value) { w.Write(value.x); w.Write(value.y); w.Write(value.z); }
            P(s.Owner); w.Write(s.Rotation.x); w.Write(s.Rotation.y); w.Write(s.Rotation.z); w.Write(s.Rotation.w);
            Triple(s.Position); Triple(s.Scale); w.Write(s.Children.Length); foreach (long id in s.Children) P(id);
            P(s.Parent); Pair(s.Min); Pair(s.Max); Pair(s.Anchored); Pair(s.Size); Pair(s.Pivot); return stream.ToArray();
        }
    }
    static LiveNativeFrameBufferSettings.NativeRect Parse(long id, byte[] bytes)
        => (LiveNativeFrameBufferSettings.NativeRect)Invoke(() => Activator.CreateInstance(typeof(LiveNativeFrameBufferSettings.NativeRect), BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { id, bytes }, null));
    static LiveNativeFrameBufferSettings.PresentationLayout Layout(List<RectSpec> specs, long root = 1, long contents = 2, long landscape = 4)
        => (LiveNativeFrameBufferSettings.PresentationLayout)Invoke(() => Activator.CreateInstance(typeof(LiveNativeFrameBufferSettings.PresentationLayout), BindingFlags.Instance | BindingFlags.NonPublic, null,
            new object[] { specs.Select(s => Parse(s.Id, Encode(s))).ToList(), root, contents, landscape, 6L, 8L }, null));
    static object Invoke(Func<object> call)
    {
        try { return call(); }
        catch (TargetInvocationException e) when (e.InnerException != null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; }
    }
    static Dictionary<long, RectTransform> Nodes(LiveNativeFrameBufferSettings.LayoutInstance instance)
        => (Dictionary<long, RectTransform>)typeof(LiveNativeFrameBufferSettings.LayoutInstance).GetField("nodes", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance);
    static LiveNativeQualityContext Quality(Vector2Int size, bool full)
        => LiveNativeQualityContext.Create(LiveNativeGameQuality.Normal, LiveGraphics3DQuality.None, size, size.y >= size.x, false, full,
            new LiveNativeQualityContext.InitializedSettings { LogicalScreenSize = size, ResolutionScale = 1, ResolutionScale2D = 1, FlexibleResolutionScale = 1 });
    static void ApplyIndependent(RectTransform target, RectSpec s)
    {
        target.anchorMin = s.Min; target.anchorMax = s.Max; target.pivot = s.Pivot; target.sizeDelta = s.Size;
        target.localScale = s.Scale; target.localRotation = s.Rotation;
        target.anchoredPosition3D = new Vector3(s.Anchored.x, s.Anchored.y, s.Position.z);
    }
    static void SetIndependentSafeRect(RectTransform target, RectTransform parent, Rect safe)
    {
        Vector2 span = target.anchorMax - target.anchorMin;
        target.sizeDelta = safe.size - Vector2.Scale(parent.rect.size, span);
        Vector2 anchor = parent.rect.min + Vector2.Scale(parent.rect.size, target.anchorMin + Vector2.Scale(span, target.pivot));
        Vector2 pivot = parent.rect.min + safe.position + Vector2.Scale(safe.size, target.pivot);
        Vector2 position = pivot - anchor; target.anchoredPosition3D = new Vector3(position.x, position.y, target.localPosition.z);
    }
    static void AssertParameters(Presentation.Evaluation actual, Presentation.Evaluation expected)
    {
        Assert.That(actual.HasTransition, Is.EqualTo(expected.HasTransition)); Assert.That(actual.Parameters.Direction, Is.EqualTo(expected.Parameters.Direction));
        Assert.That(actual.Parameters.Pass, Is.EqualTo(expected.Parameters.Pass)); Assert.That(actual.Parameters.Resolution, Is.EqualTo(expected.Parameters.Resolution));
        Assert.That(actual.Parameters.FixScale, Is.EqualTo(expected.Parameters.FixScale)); Assert.That(actual.Parameters.ScreenScale, Is.EqualTo(expected.Parameters.ScreenScale));
        Assert.That(actual.Parameters.LowResFixScaleX, Is.EqualTo(expected.Parameters.LowResFixScaleX));
        Assert.That(actual.Parameters.LowResFixScaleY, Is.EqualTo(expected.Parameters.LowResFixScaleY));
        Assert.That(actual.Parameters.LowResOffsetX, Is.EqualTo(expected.Parameters.LowResOffsetX));
        Assert.That(actual.Parameters.LowResOffsetY, Is.EqualTo(expected.Parameters.LowResOffsetY).Within(.0002f));
        Assert.That(actual.FieldOfViewFactor, Is.EqualTo(expected.FieldOfViewFactor));
    }
    static void Put(byte[] bytes, int at, byte[] value) => Buffer.BlockCopy(value, 0, bytes, at, value.Length);
    static byte[] Hex(string value) => Enumerable.Range(0, value.Length / 2).Select(i => Convert.ToByte(value.Substring(i * 2, 2), 16)).ToArray();
    static BinaryReader Reader(byte[] bytes) => new BinaryReader(new MemoryStream(bytes, false));
    static long Ptr(BinaryReader r, bool optional = false) { Assert.That(r.ReadInt32(), Is.Zero); long id = r.ReadInt64(); if (!optional) Assert.That(id, Is.Not.EqualTo(0)); return id; }
    static string Text(BinaryReader r) { int n = r.ReadInt32(); string result = System.Text.Encoding.UTF8.GetString(r.ReadBytes(n)); r.BaseStream.Position = (r.BaseStream.Position + 3) & ~3L; return result; }
    static Vector3 V3(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    static Vector2 V2(BinaryReader r) => new Vector2(r.ReadSingle(), r.ReadSingle());
    static long GoRect(NativeFile file, long go, long component = 0)
    {
        using (var r = Reader(file.Read(go, 1)))
        {
            int count = r.ReadInt32(); var ids = Enumerable.Range(0, count).Select(_ => Ptr(r)).ToArray();
            Assert.That(count, Is.GreaterThan(0)); if (component != 0) CollectionAssert.Contains(ids, component); return ids[0];
        }
    }
    static string Fingerprint(string path)
    {
        var info = new FileInfo(path);
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        using (var sha = System.Security.Cryptography.SHA256.Create())
            return info.Length + ":" + info.LastWriteTimeUtc.Ticks + ":" + BitConverter.ToString(sha.ComputeHash(stream));
    }
    sealed class NativeFile : IDisposable
    {
        readonly object file; readonly Type type;
        internal NativeFile(string path, long script = 0, string scriptFile = null)
        {
            type = typeof(AnimateToUnity.AnNativeFontSettings).GetNestedType("SerializedFile", BindingFlags.NonPublic);
            file = Invoke(() => Activator.CreateInstance(type, new object[] { path, script, scriptFile, 0 }));
        }
        internal long FindScript(string name) => (long)Call("FindScript", name, "Gallop", "umamusume");
        internal byte[] Read(long id, int kind) => (byte[])Call("ReadObjectClass", id, kind);
        internal Dictionary<long, byte[]> Components(long script, int max) => (Dictionary<long, byte[]>)Call("ReadMatchingComponents", script, "globalgamemanagers.assets", max);
        object Call(string name, params object[] args) => Invoke(() => type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(file, args));
        public void Dispose() => ((IDisposable)file).Dispose();
    }
}
