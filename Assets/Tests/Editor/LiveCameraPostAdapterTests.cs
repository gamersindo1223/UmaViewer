using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

// Adapter contract tests. Synthetic parameters/targets are test inputs, not game defaults.
// These sources do not establish native playback/pixel parity; Main runs the isolated engine gates.
public sealed class LiveCameraPostAdapterTests
{
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static LivePostQuality Quality() => new LivePostQuality(LiveGraphics3DQuality.Normal,
        false, false, false, false, false, false, false, false, true);
    private static LiveNativeQualityContext NativeQuality() => LiveNativeQualityContext.NativeDefault(new Vector2Int(1920, 1080), false, false, false);
    private static LiveNativePostExtensionQuality Gates(bool enabled) => new LiveNativePostExtensionQuality(
        enabled, enabled, enabled, enabled, enabled, enabled, enabled, enabled, enabled);

    [Test]
    public void ExtensionOnlyAdmissionBindsExactStateAndLeavesUnrelatedCamerasAlone()
    {
        using (var f = new Fixture())
        {
            f.MainExtension.Chromatic.Enabled = true;
            Assert.That(f.Registry.State(f.Main).HasWork, Is.False);
            Assert.That(f.Extensions.HasWork(f.Main), Is.True);
            var main = f.Queue(f.Main);
            CollectionAssert.AreEqual(new[] { 550 }, Events(main));
            Assert.That(Native(main[0]).Extensions, Is.SameAs(f.MainExtension));
            Assert.That(Native(main[0]).Exclusion, Is.Null);
            Assert.That(f.Queue(f.Inset), Is.Empty);
            Assert.That(f.Queue(f.Monitor), Is.Empty);
            Assert.That(f.Queue(f.Foreign), Is.Empty);
            Assert.That(f.Queue(f.Main, CameraType.SceneView), Is.Empty);
            Assert.That(f.Queue(f.Main, CameraType.Preview), Is.Empty);
            Assert.That(Native(main[0]).Extensions, Is.SameAs(f.MainExtension));
            f.MainExtension.Chromatic.Enabled = false;
            Assert.That(f.Queue(f.Main), Is.Empty);
            Assert.That(Released(main[0]), Is.True);
            Assert.That(f.Feature.TryGetLastDraws(f.Main, out _), Is.False);
            Assert.That(f.MainExtension.Released, Is.False);
        }
    }

    [Test]
    public void LateQueueUsesAllNativeGatesDeduplicatesEventsAndRetainsOrdinaryMainOrder()
    {
        using (var f = new Fixture())
        {
            var extension = f.MainExtension; var post = f.Registry.State(f.Main);
            extension.LensDistortion.Intensity = 15; extension.Vortex.Enabled = true;
            Assert.That(extension.LensDistortion.RenderEvent, Is.EqualTo(602));
            Assert.That(extension.Vortex.RenderEvent, Is.EqualTo(603));
            Assert.That(post.ColorCorrectionEvent, Is.EqualTo(550), "October default0x5112635, not main callback604.");
            CollectionAssert.AreEqual(new[] { 550, 602, 603 }, Events(f.Queue(f.Main)));
            post.ColorCorrection.Enabled = true; post.ColorCorrectionEvent = 604;
            CollectionAssert.AreEqual(new[] { 550, 602, 603, 604 }, Events(f.Queue(f.Main)));

            extension.LensDistortion.Intensity = 0; extension.Vortex.Enabled = false;
            extension.SunShafts.Enabled = true; extension.SunShafts.RenderEvent = 610;
            extension.LightShafts.Enabled = true; extension.LightShafts.RenderEvent = 611;
            extension.Vortex.Enabled = true; extension.Vortex.RenderEvent = 612;
            extension.Hatching.BlendMode = LiveNativePostExtensionHatchingBlend.Multiply; extension.Hatching.RenderEvent = 613;
            extension.Fluctuation.Enabled = true; extension.Fluctuation.RenderEvent = 614;
            extension.LensDistortion.Intensity = 15; extension.LensDistortion.RenderEvent = 615;
            extension.Chromatic.Enabled = true; extension.Chromatic.RenderEvent = 616;
            extension.ToneCurve.Enabled = true; extension.ToneCurve.RenderEvent = 617;
            extension.Exposure.Enabled = true; extension.Exposure.RenderEvent = 617;
            extension.Edge.Enabled = true; extension.Edge.RenderEvent = 618;
            extension.TransmittedLight.Enabled = true;
            CollectionAssert.AreEqual(new[] { 550, 604, 610, 611, 612, 613, 614, 615, 616, 617, 618 }, Events(f.Queue(f.Main)));
            extension.Quality = Gates(false);
            CollectionAssert.AreEqual(new[] { 550, 604, 612, 613 }, Events(f.Queue(f.Main)), "Vortex and hatching have no GraphicSettings gate.");
            extension.Fluctuation.DisableGraphicSettings = true;
            CollectionAssert.AreEqual(new[] { 550, 604, 612, 613, 614 }, Events(f.Queue(f.Main)));
            extension.Vortex.RenderEvent = extension.Hatching.RenderEvent = extension.Fluctuation.RenderEvent = 604;
            var tied = f.Queue(f.Main);
            CollectionAssert.AreEqual(new[] { 550, 604 }, Events(tied));
            Assert.That(Field<bool>(tied[1], "Extensions"), Is.True);
            Assert.That(Field<bool>(tied[1], "ColorCorrection"), Is.True);
            Assert.That(f.Queue(f.Inset), Is.Empty);
        }
    }

    [Test]
    public void BindRejectsMismatchedOrDeadOwnersAtomicallyAndLegacyBindDetaches()
    {
        using (var f = new Fixture())
        using (var other = new Fixture())
        {
            f.MainExtension.Chromatic.Enabled = true;
            var pass = f.Queue(f.Main)[0]; var native = Native(pass);
            Assert.Throws<ArgumentNullException>(() => f.Feature.Bind(null));
            Assert.Throws<ArgumentException>(() => f.Feature.Bind(f.Registry, other.Extensions));
            Assert.Throws<ArgumentException>(() => f.Feature.Bind(f.Registry, f.Extensions, other.Exclusion));
            using (var dead = LiveNativePostExtensionSession.Bind(f.Registry, () => f.Main, null, NativeQuality()))
            {
                dead.Dispose();
                Assert.Throws<ObjectDisposedException>(() => f.Feature.Bind(f.Registry, dead));
            }
            Assert.That(Released(pass), Is.False);
            Assert.That(Native(f.Queue(f.Main)[0]), Is.SameAs(native));
            Assert.That(native.Extensions, Is.SameAs(f.MainExtension));
            var originalRegistry = f.Feature.Registry;
            other.Registry.Dispose();
            Assert.Throws<ObjectDisposedException>(() => f.Feature.Bind(other.Registry));
            Assert.That(f.Feature.Registry, Is.SameAs(originalRegistry));
            Assert.That(Released(pass), Is.False);

            f.Feature.Bind(f.Registry);
            Assert.That(Released(pass), Is.True);
            Assert.That(f.Queue(f.Main), Is.Empty);
            Assert.That(f.Extensions.IsDisposed, Is.False);
            Assert.That(f.MainExtension.Released, Is.False);
            f.Registry.State(f.Main).ColorCorrection.Enabled = true;
            Assert.That(Native(f.Queue(f.Main)[0]).Extensions, Is.Null);
            using (var replacement = LiveNativePostExtensionSession.Bind(f.Registry, () => f.Main, null, NativeQuality()))
            {
                Assert.That(replacement.TryGet(f.Main, out var replacementState), Is.True);
                f.Feature.Bind(f.Registry, replacement);
                var rebound = f.Queue(f.Main)[0];
                Assert.That(Native(rebound).Extensions, Is.SameAs(replacementState));
                Assert.That(replacementState, Is.Not.SameAs(f.MainExtension));
                f.MainExtension.Dispose();
                Assert.That(Released(rebound), Is.False, "Old extension release must not release the replacement binding.");
                replacement.Dispose(); Assert.That(Released(rebound), Is.True);
                Assert.That(f.Registry.IsDisposed, Is.False);
            }
        }
    }

    [Test]
    public void ExclusionBindsOnlyTheReceiptPublishedByThatCameraAndRebindsAfterCreate()
    {
        using (var f = new Fixture())
        using (var other = new Fixture())
        {
            f.Feature.Bind(f.Registry, f.Extensions, f.Exclusion);
            Assert.That(f.Exclusion.Registry, Is.SameAs(f.Registry));
            f.Registry.State(f.Main).PreColorCorrection.Enabled = true;
            f.MainExtension.Chromatic.Enabled = f.InsetExtension.Chromatic.Enabled = true;
            var queue = f.Queue(f.Main, compose: true);
            CollectionAssert.AreEqual(new[] { 250, 498, 550 }, Events(queue));
            var main = queue[2];
            Assert.That(f.Exclusion.TryGet(f.Main, out var receipt), Is.True);
            Assert.That(Native(main).Exclusion, Is.SameAs(receipt));
            var inset = f.Queue(f.Inset, compose: true).Single();
            Assert.That(f.Exclusion.TryGet(f.Inset, out var insetReceipt), Is.True);
            Assert.That(Native(inset).Exclusion, Is.SameAs(insetReceipt));
            Assert.That(insetReceipt, Is.Not.SameAs(receipt));

            f.Exclusion.Create();
            Assert.That(receipt.Released, Is.True);
            main = f.Queue(f.Main, compose: true)[2];
            Assert.That(f.Exclusion.TryGet(f.Main, out var replacement), Is.True);
            Assert.That(replacement, Is.Not.SameAs(receipt));
            Assert.That(Native(main).Exclusion, Is.SameAs(replacement));
            f.Exclusion.Create(); f.Exclusion.IsPreColorCorrectionCamera = camera => camera == f.Main;
            inset = f.Queue(f.Inset, compose: true).Single();
            Assert.That(Native(inset).Exclusion, Is.Null, "A missing receipt must clear the old binding.");
            f.Exclusion.Bind(other.Registry, other.Actors, other.Layers);
            Assert.Throws<InvalidOperationException>(() => f.Queue(f.Main));
        }
    }

    [Test]
    public void ExactCameraStateChecksRejectAliasedProviderEntries()
    {
        using (var f = new Fixture())
        {
            f.MainExtension.Chromatic.Enabled = f.InsetExtension.Chromatic.Enabled = true;
            var pass = f.Queue(f.Main)[0];
            var states = Field<Dictionary<LiveCameraPostState, LiveNativePostExtensionState>>(f.Extensions, "_states");
            var post = f.Registry.State(f.Main);
            states[post] = f.InsetExtension;
            try { Assert.Throws<InvalidOperationException>(() => f.Queue(f.Main)); }
            finally { states[post] = f.MainExtension; }
            Assert.That(Native(pass).Extensions, Is.SameAs(f.MainExtension));

            f.Feature.Bind(f.Registry, f.Extensions, f.Exclusion);
            pass = f.Queue(f.Main, compose: true).Single(); f.Queue(f.Inset, compose: true);
            var owners = Field<System.Collections.IDictionary>(f.Exclusion, "_owners");
            var original = owners[f.Main]; owners[f.Main] = owners[f.Inset];
            try { Assert.Throws<InvalidOperationException>(() => f.Queue(f.Main)); }
            finally { owners[f.Main] = original; }
            Assert.That(Native(pass).Exclusion.Post, Is.SameAs(post));
            Assert.That(Native(pass).Exclusion.Camera, Is.SameAs(f.Main));
        }
    }

    [Test]
    public void RendererRecreationRetainsOwnersButReleasesOldPassesAndHonorsCallbackOnlyWork()
    {
        using (var f = new Fixture())
        {
            Action<CommandBuffer, Camera, LivePostTarget> callback = (_, __, ___) => { };
            f.Feature.PreScreenMakeup = callback;
            var main = f.Queue(f.Main)[0]; var inset = f.Queue(f.Inset)[0];
            Assert.That(Native(main).PreScreenMakeup, Is.SameAs(callback));
            Assert.That(f.Queue(f.Foreign), Is.Empty); Assert.That(f.Queue(f.Monitor), Is.Empty);
            f.Feature.Dispose(); f.Feature.Create();
            Assert.That(Released(main), Is.True); Assert.That(Released(inset), Is.True);
            Assert.That(f.Registry.IsDisposed, Is.False); Assert.That(f.Extensions.IsDisposed, Is.False);
            var recreated = f.Queue(f.Main)[0];
            Assert.That(recreated, Is.Not.SameAs(main));
            Assert.That(Native(recreated).Extensions, Is.SameAs(f.MainExtension));
            Assert.That(Native(recreated).PreScreenMakeup, Is.SameAs(callback));
            f.Feature.PreScreenMakeup = null;
            Assert.That(f.Queue(f.Main), Is.Empty); Assert.That(Released(recreated), Is.True);

            f.MainExtension.Chromatic.Enabled = true;
            main = f.Queue(f.Main)[0]; f.Extensions.Dispose();
            Assert.That(Released(main), Is.True); Assert.That(f.Registry.IsDisposed, Is.False);
            Assert.That(f.Queue(f.Main), Is.Empty);
            f.Registry.State(f.Main).ColorCorrection.Enabled = true;
            main = f.Queue(f.Main)[0]; Assert.That(Native(main).Extensions, Is.Null);
            f.Registry.Dispose(); Assert.That(Released(main), Is.True);
            Assert.That(f.Queue(f.Main), Is.Empty);
        }
    }

    [Test, Category("GPU")]
    public void Rebind549DefersScratchUsesExactDepthAndSharesOnlyItsCameraScratchThroughResize()
    {
        using (var blitter = new BlitterLease())
        using (var f = new Fixture())
        {
            f.MainExtension.LensDistortion.Intensity = 15; f.MainExtension.Vortex.Enabled = true;
            f.InsetExtension.Chromatic.Enabled = true;
            var main = f.Queue(f.Main); var inset = f.Queue(f.Inset);
            var initial = f.Color(13, 9); var initialDepth = f.Depth(13, 9);
            var resolved = f.Color(19, 31); var depth = f.Depth(19, 31);
            var insetColor = f.Color(11, 7); var insetDepth = f.Depth(11, 7);
            f.Setup(f.Main, initial, initialDepth);
            Assert.That(Field<RTHandle>(main[0], "Source"), Is.SameAs(initial));
            Assert.That(Field<bool>(main[0], "HasResolvedDepth"), Is.False);
            Assert.That(DepthView(main[0]), Is.Null);
            using (var cmd = new CommandBuffer())
            {
                var data = Data(f.Main); main[0].OnCameraSetup(cmd, ref data);
            }
            Assert.That(Scratch(main[0]), Is.Null, "OnCameraSetup precedes resolve549 and must not lock the old size.");
            f.Feature.RebindTargets(f.Main, resolved, depth);
            Assert.That(Field<RTHandle>(main[0], "Source"), Is.SameAs(resolved));
            Assert.That(DepthView(main[0]).Value.Texture, Is.SameAs(depth.rt));
            f.Setup(f.Foreign, initial, initialDepth);
            Assert.That(Field<RTHandle>(main[0], "Source"), Is.SameAs(resolved));
            Assert.That(Field<RTHandle>(main[0], "Depth"), Is.SameAs(depth));
            Assert.That(Field<RTHandle>(inset[0], "Source"), Is.Null);
            Assert.Throws<InvalidOperationException>(() => f.Feature.RebindTargets(f.Foreign, resolved, depth));
            Assert.Throws<ArgumentNullException>(() => f.Feature.RebindTargets(f.Main, null, depth));
            f.Seed(f.Main, resolved, depth); Record(main[0]);
            var scratch = Scratch(main[0]);
            Assert.That(scratch.rt.width, Is.EqualTo(19)); Assert.That(scratch.rt.height, Is.EqualTo(31));
            Record(main[1]); Record(main[2]);
            Assert.That(Scratch(main[0]), Is.SameAs(scratch));

            f.Feature.RebindTargets(f.Inset, insetColor, insetDepth); f.Seed(f.Inset, insetColor, insetDepth);
            Record(inset[0]); var otherScratch = Scratch(inset[0]);
            Assert.That(otherScratch, Is.Not.SameAs(scratch));
            var resized = f.Color(37, 17); var resizedDepth = f.Depth(37, 17);
            f.Feature.RebindTargets(f.Main, resized, resizedDepth); f.Seed(f.Main, resized, resizedDepth);
            Record(main[0]); Record(main[1]);
            Assert.That(Scratch(main[0]).rt.width, Is.EqualTo(37));
            Assert.That(Scratch(main[0]).rt.height, Is.EqualTo(17));
            Assert.That(Scratch(inset[0]), Is.SameAs(otherScratch));
            f.Feature.RebindTargets(f.Main, resized, null);
            Assert.That(Field<RTHandle>(main[0], "Depth"), Is.Null); Assert.That(DepthView(main[0]), Is.Null);
            f.MainExtension.Dispose();
            Assert.That(Released(main[0]), Is.True); Assert.That(Scratch(main[0]), Is.Null);
            Assert.That(Native(main[0]).AllocatedTargetCount, Is.Zero); Assert.That(Native(main[0]).MaterialCount, Is.Zero);
            Assert.That(f.InsetExtension.Released, Is.False); Assert.That(Scratch(inset[0]), Is.SameAs(otherScratch));
            Assert.That(resized.rt, Is.Not.Null, "Borrowed source/depth belong to framebuffer, not the adapter.");
            Assert.That(f.Queue(f.Main), Is.Empty);
            f.InsetExtension.Chromatic.Enabled = false;
            Assert.That(f.Queue(f.Inset), Is.Empty); Assert.That(Released(inset[0]), Is.True);
            Assert.That(Scratch(inset[0]), Is.Null); Assert.That(f.InsetExtension.Released, Is.False);
            Assert.That(Native(inset[0]).AllocatedTargetCount, Is.Zero);
            f.InsetExtension.Chromatic.Enabled = true;
            inset = f.Queue(f.Inset); f.Feature.RebindTargets(f.Inset, insetColor, insetDepth); Record(inset[0]);
            f.Feature.Dispose(); f.Feature.Create();
            Assert.That(Released(inset[0]), Is.True); Assert.That(Scratch(inset[0]), Is.Null);
            Assert.That(Native(inset[0]).MaterialCount, Is.Zero); Assert.That(f.InsetExtension.Released, Is.False);
            inset = f.Queue(f.Inset); f.Feature.RebindTargets(f.Inset, insetColor, insetDepth); Record(inset[0]);
            f.Registry.Dispose(); Assert.That(Released(inset[0]), Is.True); Assert.That(Scratch(inset[0]), Is.Null);
        }
    }

    [TestCase(550, true), TestCase(550, false), TestCase(604, true), TestCase(604, false)]
    [Category("GPU")]
    public void EqualEventExtensionSlotsBracketColorCorrectionWithoutReplayingPreScreenMakeup(int nativeEvent, bool colorEnabled)
    {
        using (var blitter = new BlitterLease())
        using (var f = new Fixture())
        {
            var extension = f.MainExtension; var post = f.Registry.State(f.Main);
            extension.Exposure.Enabled = true; extension.Exposure.RenderEvent = nativeEvent;
            extension.Exposure.Parameter = new Vector4(.2f, -.01f, .3f, .02f);
            extension.Edge.Enabled = true; extension.Edge.RenderEvent = nativeEvent;
            post.ColorCorrection.Enabled = colorEnabled; post.ColorCorrectionEvent = nativeEvent;
            int callbacks = 0;
            f.Feature.PreScreenMakeup = (_, camera, __) => { Assert.That(camera, Is.SameAs(f.Main)); callbacks++; };
            var queue = f.Queue(f.Main);
            CollectionAssert.AreEqual(nativeEvent == 550 ? new[] { 550 } : new[] { 550, 604 }, Events(queue));
            var color = f.Color(37, 53); var depth = f.Depth(37, 53);
            f.Feature.RebindTargets(f.Main, color, depth); f.Seed(f.Main, color, depth);
            foreach (var pass in queue) Record(pass);
            Assert.That(callbacks, Is.EqualTo(1));
            var draws = Native(queue[0]).LastDraws;
            Assert.That(draws.Count(value => value.StartsWith("ExtensionExposure/", StringComparison.Ordinal)), Is.EqualTo(1));
            Assert.That(draws.Count(value => value.StartsWith("ExtensionRainSplash/0", StringComparison.Ordinal)), Is.EqualTo(1));
            int exposure = draws.FindIndex(value => value.StartsWith("ExtensionExposure/", StringComparison.Ordinal));
            int correction = draws.FindIndex(value => value.StartsWith("ColorCorrectionCurves", StringComparison.Ordinal));
            int edge = draws.FindIndex(value => value.StartsWith("ExtensionRainSplash/", StringComparison.Ordinal));
            if (colorEnabled)
            {
                Assert.That(correction, Is.GreaterThan(exposure)); Assert.That(edge, Is.GreaterThan(correction));
                Assert.That(draws.Count(value => value.StartsWith("ColorCorrectionCurves", StringComparison.Ordinal)), Is.EqualTo(1));
            }
            else { Assert.That(correction, Is.EqualTo(-1)); Assert.That(edge, Is.GreaterThan(exposure)); }
        }
    }

    [Test, Category("GPU")]
    public void SlotRangeOverloadPreservesAllSlotApiAndDoesNotMutateTheBoundState()
    {
        using (var f = new Fixture())
        {
            Assert.That(SystemInfo.graphicsDeviceType, Is.Not.EqualTo(GraphicsDeviceType.Null));
            var extension = f.MainExtension; var post = f.Registry.State(f.Main);
            extension.Exposure.Enabled = true; extension.Exposure.Parameter = new Vector4(.15f, .01f, .3f, -.02f);
            extension.Edge.Enabled = true;
            var color = f.Color(37, 53); var depth = f.Depth(37, 53);
            var all = f.Color(37, 53); var first = f.Color(37, 53); var split = f.Color(37, 53);
            f.Seed(f.Main, color, depth);
            using (var renderer = new LiveNativePostRenderer(post))
            {
                renderer.BindExtensions(extension);
                using (var cmd = new CommandBuffer())
                {
                    renderer.RenderExtensions(cmd, f.Main, new LivePostTarget(color.rt), new LivePostTarget(all.rt), 550, new LivePostTarget(depth.rt));
                    Graphics.ExecuteCommandBuffer(cmd);
                }
                var draws = renderer.LastDraws.Where(value => value.StartsWith("Extension", StringComparison.Ordinal)).ToArray();
                renderer.LastDraws.Clear();
                using (var cmd = new CommandBuffer())
                {
                    renderer.RenderExtensions(cmd, f.Main, new LivePostTarget(color.rt), new LivePostTarget(first.rt), 550, new LivePostTarget(depth.rt),
                        LiveNativePostExtensionSlot.BeforeScreenMakeup, LiveNativePostExtensionSlot.AfterRadial);
                    renderer.RenderExtensions(cmd, f.Main, new LivePostTarget(first.rt), new LivePostTarget(split.rt), 550, new LivePostTarget(depth.rt),
                        LiveNativePostExtensionSlot.AfterColor, LiveNativePostExtensionSlot.AfterColor);
                    Graphics.ExecuteCommandBuffer(cmd);
                }
                CollectionAssert.AreEqual(draws, renderer.LastDraws.Where(value => value.StartsWith("Extension", StringComparison.Ordinal)).ToArray());
                Compare(Read(all.rt), Read(split.rt), .0001f, "all-slot API versus explicit slot ranges");
                Assert.That(renderer.Extensions, Is.SameAs(extension));
                Assert.That(extension.Exposure.Enabled, Is.True); Assert.That(extension.Edge.Enabled, Is.True);
                Assert.That(extension.Exposure.RenderEvent, Is.EqualTo(550)); Assert.That(extension.Edge.RenderEvent, Is.EqualTo(550));
                using (var cmd = new CommandBuffer())
                    Assert.Throws<ArgumentOutOfRangeException>(() => renderer.RenderExtensions(cmd, f.Main, new LivePostTarget(color.rt),
                        new LivePostTarget(split.rt), 550, new LivePostTarget(depth.rt), LiveNativePostExtensionSlot.AfterColor, LiveNativePostExtensionSlot.BeforeScreenMakeup));
            }
        }
    }

    [Test, Category("GPU")]
    public void AdapterPixelsMatchExplicitNativeChainAcrossCameraOrderWithResolvedDepth()
    {
        using (var blitter = new BlitterLease())
        using (var f = new Fixture())
        {
            var extension = f.MainExtension; var post = f.Registry.State(f.Main);
            extension.Exposure.Enabled = true; extension.Exposure.Parameter = new Vector4(.1f, -.02f, .2f, .04f); extension.Exposure.DepthMask = .35f;
            extension.LensDistortion.Intensity = 20; extension.Vortex.Enabled = true;
            extension.Vortex.Rotation = .4f; extension.Vortex.DepthClip = .5f;
            post.ColorCorrection.Enabled = true; post.ColorCorrectionEvent = 604; post.ColorCorrection.Saturation = .6f;
            f.InsetExtension.Chromatic.Enabled = true; f.InsetExtension.Chromatic.Power = 1;
            f.InsetExtension.Chromatic.Blue = new Vector2(-2.5f, 1.3f);
            var main = f.Queue(f.Main); var inset = f.Queue(f.Inset);
            var color = f.Color(37, 53); var depth = f.Depth(37, 53); var expected = f.Color(37, 53); var work = f.Color(37, 53);
            var insetColor = f.Color(29, 17); var insetDepth = f.Depth(29, 17);
            f.Feature.RebindTargets(f.Main, color, depth); f.Feature.RebindTargets(f.Inset, insetColor, insetDepth);
            var callbacks = new Dictionary<Camera, int> { [f.Main] = 0, [f.Inset] = 0 };
            f.Feature.PreScreenMakeup = (_, camera, __) => callbacks[camera]++;
            main = f.Queue(f.Main); inset = f.Queue(f.Inset);
            f.Seed(f.Main, color, depth); f.Seed(f.Inset, insetColor, insetDepth);
            var seed = Read(color.rt);
            foreach (var pass in main) Record(pass);
            var mainPixels = Read(color.rt);
            foreach (var pass in inset) Record(pass);
            var insetPixels = Read(insetColor.rt);
            f.Seed(f.Main, color, depth); f.Seed(f.Inset, insetColor, insetDepth);
            foreach (var pass in inset) Record(pass);
            foreach (var pass in main) Record(pass);
            Compare(Read(color.rt), mainPixels, .0001f, "main opposite camera order");
            Compare(Read(insetColor.rt), insetPixels, .0001f, "inset opposite camera order");
            Assert.That(callbacks[f.Main], Is.EqualTo(2)); Assert.That(callbacks[f.Inset], Is.EqualTo(2));

            f.Seed(f.Main, expected, depth);
            using (var oracle = new LiveNativePostRenderer(post))
            using (var cmd = new CommandBuffer())
            {
                oracle.BindExtensions(extension);
                oracle.Render(cmd, f.Main, new LivePostTarget(expected.rt), new LivePostTarget(work.rt), new LivePostTarget(depth.rt), true);
                Blitter.BlitCameraTexture(cmd, work, expected);
                oracle.RenderExtensions(cmd, f.Main, new LivePostTarget(expected.rt), new LivePostTarget(work.rt), 602, new LivePostTarget(depth.rt));
                Blitter.BlitCameraTexture(cmd, work, expected);
                oracle.RenderExtensions(cmd, f.Main, new LivePostTarget(expected.rt), new LivePostTarget(work.rt), 603, new LivePostTarget(depth.rt));
                Blitter.BlitCameraTexture(cmd, work, expected);
                oracle.RenderColorCorrection(cmd, f.Main, new LivePostTarget(expected.rt), new LivePostTarget(work.rt), new LivePostTarget(depth.rt));
                Blitter.BlitCameraTexture(cmd, work, expected); Graphics.ExecuteCommandBuffer(cmd);
            }
            Compare(mainPixels, Read(expected.rt), .0001f, "adapter versus explicit550/602/603/604 transport");
            Assert.That(MaxDifference(mainPixels, seed), Is.GreaterThan(.01f), "The fixture must exercise non-neutral output.");
            var draws = Native(main[0]).LastDraws;
            int lens = draws.FindIndex(value => value.StartsWith("ExtensionLensDistortion/", StringComparison.Ordinal));
            int vortex = draws.FindIndex(value => value.StartsWith("ExtensionVortex/", StringComparison.Ordinal));
            int correction = draws.FindIndex(value => value.StartsWith("ColorCorrectionCurves", StringComparison.Ordinal));
            Assert.That(lens, Is.GreaterThanOrEqualTo(0)); Assert.That(vortex, Is.GreaterThan(lens)); Assert.That(correction, Is.GreaterThan(vortex));
        }
    }

    private static RenderingData Data(Camera camera, CameraType type = CameraType.Game)
    {
        var data = new RenderingData(); data.cameraData.camera = camera; data.cameraData.cameraType = type;
        data.cameraData.cameraTargetDescriptor = new RenderTextureDescriptor(37, 53) { dimension = TextureDimension.Tex2D };
        return data;
    }
    private static int[] Events(IEnumerable<ScriptableRenderPass> passes) => passes.Select(pass => (int)pass.renderPassEvent).ToArray();
    private static T Field<T>(object value, string name) => (T)value.GetType().GetField(name, Fields).GetValue(value);
    private static LiveNativePostRenderer Native(ScriptableRenderPass pass) => Field<LiveNativePostRenderer>(pass, "Renderer");
    private static RTHandle Scratch(ScriptableRenderPass pass) => Field<RTHandle>(pass, "_scratch");
    private static bool Released(ScriptableRenderPass pass) => (bool)pass.GetType().GetProperty("Released").GetValue(pass);
    private static LivePostTarget? DepthView(ScriptableRenderPass pass)
        => (LivePostTarget?)pass.GetType().GetMethod("DepthView", Fields).Invoke(pass, null);
    private static void Record(ScriptableRenderPass pass)
    {
        using (var cmd = new CommandBuffer())
        {
            Assert.That(pass.GetType().GetMethod("Record").Invoke(pass, new object[] { cmd }), Is.True);
            Graphics.ExecuteCommandBuffer(cmd);
        }
    }
    private static Color[] Read(RenderTexture target)
    {
        var previous = RenderTexture.active; var texture = new Texture2D(target.width, target.height, TextureFormat.RGBAFloat, false, true);
        try { RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); texture.Apply(); return texture.GetPixels(); }
        finally { RenderTexture.active = previous; Object.DestroyImmediate(texture); }
    }
    private static float MaxDifference(Color[] a, Color[] b)
    {
        Assert.That(a.Length, Is.EqualTo(b.Length)); float maximum = 0;
        for (int i = 0; i < a.Length; i++) for (int channel = 0; channel < 4; channel++)
        {
            Assert.That(float.IsNaN(a[i][channel]) || float.IsInfinity(a[i][channel]), Is.False);
            maximum = Mathf.Max(maximum, Mathf.Abs(a[i][channel] - b[i][channel]));
        }
        return maximum;
    }
    private static void Compare(Color[] a, Color[] b, float tolerance, string label)
        => Assert.That(MaxDifference(a, b), Is.LessThanOrEqualTo(tolerance), label + " maximum RGBA error");

    public sealed class AdapterRendererData : ScriptableRendererData
    {
        protected override ScriptableRenderer Create() => new AdapterRenderer(this);
    }
    public sealed class AdapterRenderer : ScriptableRenderer
    {
        public List<ScriptableRenderPass> Queue => activeRenderPassQueue;
        public AdapterRenderer(ScriptableRendererData data) : base(data) { }
        public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData) { }
    }
    private sealed class Fixture : IDisposable
    {
        private readonly List<Object> _objects = new List<Object>();
        private readonly List<RTHandle> _targets = new List<RTHandle>();
        public readonly Camera Main, Inset, Monitor, Foreign;
        public readonly LiveCameraPostRegistry Registry;
        public readonly LiveNativePostExtensionSession Extensions;
        public readonly LiveNativePostExtensionState MainExtension, InsetExtension;
        public readonly LiveCameraPostRenderFeature Feature;
        public readonly LivePostExclusionRenderFeature Exclusion;
        public readonly LivePostExclusionActors Actors;
        public readonly LiveNativeModelLayerMap Layers;
        private readonly AdapterRenderer _renderer;
        public Fixture()
        {
            var owner = Own(new GameObject("Central adapter owner"));
            Main = Camera("Central main"); Inset = Camera("Central inset"); Monitor = Camera("Central monitor"); Foreign = Camera("Central foreign");
            Registry = new LiveCameraPostRegistry(owner, Quality());
            Registry.Bind(Main, LivePostCameraRole.Main); Registry.Bind(Inset, LivePostCameraRole.Inset, 0); Registry.Bind(Monitor, LivePostCameraRole.Monitor);
            Extensions = LiveNativePostExtensionSession.Bind(Registry, () => Main, null, NativeQuality());
            Assert.That(Extensions.TryGet(Main, out var main), Is.True); Assert.That(Extensions.TryGet(Inset, out var inset), Is.True);
            MainExtension = main; InsetExtension = inset; Extensions.SetQuality(NativeQuality(), Gates(true));
            Feature = Own(ScriptableObject.CreateInstance<LiveCameraPostRenderFeature>()); Feature.Bind(Registry, Extensions);
            Exclusion = Own(ScriptableObject.CreateInstance<LivePostExclusionRenderFeature>());
            Actors = new LivePostExclusionActors(() => 0, _ => Array.Empty<Renderer>(), _ => Array.Empty<Renderer>());
            Layers = new LiveNativeModelLayerMap(Enumerable.Range(0, 25).ToArray(), new[] { 1, 15, 16 });
            Exclusion.Bind(Registry, Actors, Layers);
            var data = Own(ScriptableObject.CreateInstance<AdapterRendererData>());
            data.debugShaders = new ScriptableRendererData.DebugShaderResources();
            _renderer = new AdapterRenderer(data);
        }
        public ScriptableRenderPass[] Queue(Camera camera, CameraType type = CameraType.Game, bool compose = false)
        {
            _renderer.Queue.Clear(); var data = Data(camera, type);
            if (compose) Exclusion.AddRenderPasses(_renderer, ref data);
            Feature.AddRenderPasses(_renderer, ref data); return _renderer.Queue.ToArray();
        }
        public void Setup(Camera camera, RTHandle color, RTHandle depth)
        {
            var executing = typeof(ScriptableRenderer).GetField("m_IsPipelineExecuting", Fields);
            object previous = executing.GetValue(_renderer); executing.SetValue(_renderer, true);
            try { _renderer.ConfigureCameraTarget(color, depth); var data = Data(camera); Feature.SetupRenderPasses(_renderer, in data); }
            finally { executing.SetValue(_renderer, previous); }
        }
        private Camera Camera(string name)
        {
            var camera = Own(new GameObject(name, typeof(Camera))).GetComponent<Camera>();
            camera.enabled = false; camera.nearClipPlane = 1; camera.farClipPlane = 101; return camera;
        }
        private T Own<T>(T value) where T : Object { value.hideFlags = HideFlags.HideAndDontSave; _objects.Add(value); return value; }
        public RTHandle Color(int width, int height) => Target(new RenderTexture(LiveNativePostParameters.Target(width, height)));
        public RTHandle Depth(int width, int height) => Target(new RenderTexture(width, height, 24, RenderTextureFormat.Depth));
        private RTHandle Target(RenderTexture texture)
        {
            texture.hideFlags = HideFlags.HideAndDontSave; texture.filterMode = FilterMode.Bilinear; texture.wrapMode = TextureWrapMode.Clamp;
            Assert.That(texture.Create(), Is.True); var handle = RTHandles.Alloc(texture); _targets.Add(handle); return handle;
        }
        public void Seed(Camera camera, RTHandle color, RTHandle depth)
        {
            var shader = Shader.Find("Hidden/Gallop/Tests/LivePostAsymmetricDepth"); Assert.That(shader, Is.Not.Null);
            var material = new Material(shader);
            try
            {
                using (var cmd = new CommandBuffer())
                {
                    var properties = new MaterialPropertyBlock(); properties.SetVector("_ZBufferParams", LiveNativePostParameters.ZBuffer(camera));
                    cmd.SetRenderTarget(color.nameID, depth.nameID); cmd.SetViewport(new Rect(0, 0, color.rt.width, color.rt.height));
                    cmd.ClearRenderTarget(true, true, UnityEngine.Color.black); CoreUtils.DrawFullScreen(cmd, material, properties, 0); Graphics.ExecuteCommandBuffer(cmd);
                }
            }
            finally { Object.DestroyImmediate(material); }
        }
        public void Dispose()
        {
            Feature.Dispose(); Exclusion.Dispose(); Extensions.Dispose(); Registry.Dispose(); _renderer.Dispose();
            foreach (var target in _targets) target.Release();
            for (int i = _objects.Count - 1; i >= 0; i--) if (_objects[i] != null) Object.DestroyImmediate(_objects[i]);
        }
    }
    private sealed class BlitterLease : IDisposable
    {
        private readonly bool _owned;
        public BlitterLease()
        {
            Assert.That(SystemInfo.graphicsDeviceType, Is.Not.EqualTo(GraphicsDeviceType.Null), "GPU adapter tests require a graphics device, not a skip.");
            // Borrow a running pipeline's Blitter; initialize/clean only when this fixture owns it.
            var current = (Material)typeof(Blitter).GetField("s_Blit", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            if (current != null) return;
            var blit = Shader.Find("Hidden/Universal/CoreBlit"); var depth = Shader.Find("Hidden/Universal/CoreBlitColorAndDepth");
            Assert.That(blit, Is.Not.Null); Assert.That(depth, Is.Not.Null); Blitter.Initialize(blit, depth); _owned = true;
        }
        public void Dispose() { if (_owned) Blitter.Cleanup(); }
    }
}
