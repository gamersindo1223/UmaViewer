using System;
using System.IO;
using System.Linq;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// Source only in this change: central owner runs under the protected engine harness.
public sealed class LiveNativeEffectTests
{
    [Test]
    public void NativeClearPlayAndSimulateAreIndependentFlagsNotSongHeuristics()
    {
        int play = LiveNativeEffectFlags.Play | LiveNativeEffectFlags.Clear;
        Assert.That(LiveNativeEffectFlags.InitialProgress(play, 600, 13, 2), Is.Zero,
            "Failing-before: legacy always simulated elapsed time even without native SIMULATE.");
        Assert.That(LiveNativeEffectFlags.InitialProgress(play | LiveNativeEffectFlags.Simulate, 600, 13, 2), Is.EqualTo(6));
        Assert.That(LiveNativeEffectFlags.InitialProgress(play | LiveNativeEffectFlags.Simulate, 600, 9, 2), Is.Zero);
        Assert.That(LiveNativeEffectFlags.Speed(play, .25f), Is.EqualTo(.25f));
        Assert.That(LiveNativeEffectFlags.Speed(play | LiveNativeEffectFlags.DisableTimescale, .25f), Is.EqualTo(1));
        Assert.That(LiveNativeEffectFlags.Transparent, Is.EqualTo(4194304));
    }
    [Test]
    public void ExactFolderAndVariationRetainEveryGroupOccurrenceAndNeverPickFirstBasename()
    {
        var a = Group("arbitrary_burst", "folder_a", 29);
        var b = Group("arbitrary_burst", "folder_b", 29);
        var c = Group("unselected", "folder_c", 701); c._applyVariation = true; c._variationId = 19;
        var empty = Group("empty", "different", 0); empty.keys.thisList.Clear();
        var keys = new[] { "3d/effect/live/folder_a/pfb_arbitrary_burst", "3d/effect/live/folder_b/pfb_arbitrary_burst", "3d/effect/live/different/pfb_empty" };
        var plan = LiveNativeEffectPlan.Build(new object(), new[] { a, b, c, empty }, new LiveResourceIndex(keys), new[] { 7 }, TimelinePlayerMode.Default, true);
        Assert.That(plan.Entries.Count, Is.EqualTo(4));
        Assert.That(plan.Entries[0].Resolution.Location.CatalogKey, Is.EqualTo(keys[0]));
        Assert.That(plan.Entries[1].Resolution.Location.CatalogKey, Is.EqualTo(keys[1]));
        Assert.That(plan.Entries[2].Selected, Is.False); Assert.That(plan.Entries[2].Resolution.Status, Is.EqualTo(LiveResourceStatus.Missing));
        Assert.That(plan.Entries[3].Selected, Is.True, "Empty track is retained; no content-dependent count filter.");
        Assert.Throws<InvalidOperationException>(() => plan.Require(0, b));
        var bad = Group("arbitrary_burst", "missing_folder", 4);
        var missing = LiveNativeEffectPlan.Build(new object(), new[] { bad }, new LiveResourceIndex(keys), Array.Empty<int>(), TimelinePlayerMode.Default, true);
        Assert.That(missing.Entries[0].Resolution.Status, Is.EqualTo(LiveResourceStatus.Missing), "Failing-before: legacy ignored Folder then chose first basename.");
        Assert.That(LiveNativeEffectPlan.ResourcePath("name", "", false), Is.EqualTo("3d/Effect/Live/name"));
    }
    [Test]
    public void NativeListQualityAndPlayModeGateResourceAdmissionNotParticleName()
    {
        var disabled = Group("a", "", 1); disabled.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        var light = Group("b", "", 2); light.keys.playMode = TimelineKeyPlayMode.LightOnly;
        var normal = Group("c", "", 3); normal.keys.playMode = TimelineKeyPlayMode.DefaultOver;
        var index = new LiveResourceIndex(new[] { "3d/effect/live/pfb_a", "3d/effect/live/pfb_b", "3d/effect/live/pfb_c" });
        var groups = new[] { disabled, light, normal };
        var plan = LiveNativeEffectPlan.Build(new object(), groups, index, Array.Empty<int>(), TimelinePlayerMode.Light, true);
        CollectionAssert.AreEqual(new[] { false, true, false }, plan.Entries.Select(x => x.Selected).ToArray());
        var off = LiveNativeEffectPlan.Build(new object(), groups, index, Array.Empty<int>(), TimelinePlayerMode.Default, false);
        Assert.That(off.Entries.All(x => !x.Selected), Is.True);
    }
    [Test]
    public void PartialPositionLinkUsesWorldAxesAndRotationIsIndependentAndZeroScaleStaysZero()
    {
        var parent = new GameObject("rotated source"); var child = new GameObject("owned FX");
        try
        {
            parent.transform.position = new Vector3(7, -3, 11); parent.transform.rotation = Quaternion.Euler(17, 39, -13);
            parent.transform.localScale = new Vector3(2, -3, 4); child.transform.SetParent(parent.transform, false);
            Vector3 offset = new Vector3(1, 2, 3), angles = new Vector3(11, -31, 7);
            Vector3 linked = parent.transform.TransformPoint(offset);
            LiveNativeEffectTransform.Apply(child.transform, offset, angles, Vector3.zero, true, false, true, false);
            Assert.That(Vector3.Distance(child.transform.position, new Vector3(linked.x, offset.y, linked.z)), Is.LessThan(.00001f));
            Assert.That(Quaternion.Angle(child.transform.rotation, Quaternion.Euler(angles)), Is.LessThan(.001f));
            Assert.That(child.transform.localScale, Is.EqualTo(Vector3.zero), "Failing-before: legacy invented scale0->1.");
            LiveNativeEffectTransform.Apply(child.transform, offset, angles, new Vector3(2, 6, 8), false, true, false, true);
            Assert.That(Quaternion.Angle(child.transform.localRotation, Quaternion.Euler(angles)), Is.LessThan(.001f));
            LiveNativeEffectTransform.CancelOwnerScale(child.transform, parent.transform.localScale,
                LiveNativeEffectFlags.CancelOwnerScaleX | LiveNativeEffectFlags.CancelOwnerScaleY);
            Assert.That(child.transform.localScale, Is.EqualTo(new Vector3(1, -2, 8)));
            Assert.That(LiveNativeEffectTransform.Divide(3, .0000001f), Is.Zero);
            Assert.That(LiveNativeEffectTransform.Divide(3, -.00001f), Is.EqualTo(-300000f).Within(.1f));
        }
        finally { Object.DestroyImmediate(child); Object.DestroyImmediate(parent); }
    }
    [Test]
    public void NativeColorPowerAffectsAlphaOnlyWhenRgbFlagIsAbsentAndNeverClamps()
    {
        var color = new Color(.2f, .4f, .6f, .3f);
        Assert.That(LiveNativeEffectTransform.Power(color, -2, false), Is.EqualTo(new Color(-.4f, -.8f, -1.2f, -.6f)));
        Assert.That(LiveNativeEffectTransform.Power(color, 2, true), Is.EqualTo(new Color(.4f, .8f, 1.2f, .3f)));
    }
    [Test]
    public void NativePacketRejectsCaptureDeltaAndPreservesExplicitHistoryIdentity()
    {
        Assert.Throws<ArgumentException>(() => new LiveNativeEffectClock(1, 0, 22, .03f, 1, true));
        Assert.Throws<ArgumentException>(() => new LiveNativeEffectClock(1, 0, 22, .03f, 1, false, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LiveNativeEffectClock(1, 0, float.NaN, 0, 1, true));
        var reverse = new LiveNativeEffectClock(2, 0, 22, 0, -2.75f, false);
        Assert.That(reverse.TimelineSpeed, Is.EqualTo(-2.75f));
        Assert.That(LiveNativeEffectFlags.Speed(0, reverse.TimelineSpeed), Is.EqualTo(-2.75f));
        Assert.That(LiveNativeEffectFlags.InitialProgress(LiveNativeEffectFlags.Simulate, 600, 13, reverse.TimelineSpeed), Is.Zero);
        Assert.Throws<ArgumentOutOfRangeException>(() => new LiveNativeEffectClock(1, 0, 22, -.03f, 1, false));
        var a = new LiveNativeEffectClock(91, 3, 20, .01f, .5f, false);
        var b = new LiveNativeEffectClock(91, 3, 20, .01f, .5f, false);
        Assert.That(a.Equals(b), Is.True); Assert.That(a.NativeDeltaTime, Is.Not.EqualTo(a.TimelineTime));
    }
    [Test]
    public void SourceOccurrenceResolvesDuplicateSiblingNamesByOrdinalAndRejectsWrongHierarchy()
    {
        var root = new GameObject("root"); var first = new GameObject("same"); var second = new GameObject("same");
        try
        {
            first.transform.SetParent(root.transform); second.transform.SetParent(root.transform);
            var a = first.AddComponent<ParticleSystem>().GetComponent<ParticleSystemRenderer>();
            var b = second.AddComponent<ParticleSystem>().GetComponent<ParticleSystemRenderer>();
            var record = new LiveNativeEffectResources.RendererSource(new[] { 1 }, new[] { "same" }, typeof(ParticleSystemRenderer), 0,
                new LiveNativeEffectResources.MaterialSlot[0], 847);
            Assert.That(record.Resolve(root), Is.SameAs(b)); Assert.That(record.Resolve(root), Is.Not.SameAs(a));
            second.name = "wrong"; Assert.Throws<InvalidDataException>(() => record.Resolve(root));
        }
        finally { Object.DestroyImmediate(root); }
    }
    [Test]
    public void OwnedMarkerExcludesEvenInactiveOutfitChildrenWithoutInventingLayer29()
    {
        var root = new GameObject("ownership"); var child = new GameObject("child");
        try
        {
            root.layer = 3; root.AddComponent<LiveNativeEffectRoot>(); child.transform.SetParent(root.transform);
            var renderer = child.AddComponent<MeshRenderer>(); root.SetActive(false);
            Assert.That(LiveNativeEffectSession.IsOwnedRenderer(renderer), Is.True);
            Assert.That(root.layer, Is.EqualTo(3)); Assert.That(LiveNativeEffectSession.IsOwnedRenderer(null), Is.False);
        }
        finally { Object.DestroyImmediate(root); }
    }
    [Test]
    public void DormantCompiledSourceNeverBecomesProductionFallbackOnEmissionOrAnimation()
    {
        var root = new GameObject("controller");
        try
        {
            var particle = root.AddComponent<ParticleSystem>(); particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var emission = particle.emission; emission.enabled = false;
            var renderer = particle.GetComponent<ParticleSystemRenderer>();
            Assert.DoesNotThrow(() => LiveNativeEffectDormant.Validate(renderer, root));
            emission.enabled = true; Assert.Throws<NotSupportedException>(() => LiveNativeEffectDormant.Validate(renderer, root));
            emission.enabled = false; var animator = root.AddComponent<Animator>();
            Assert.Throws<NotSupportedException>(() => LiveNativeEffectDormant.Validate(renderer, root)); Object.DestroyImmediate(animator);
            particle.Emit(1); Assert.Throws<NotSupportedException>(() => LiveNativeEffectDormant.Validate(renderer, root));
        }
        finally { Object.DestroyImmediate(root); }
    }
    [TestCase(191, 107, .25f, 47, 26)]
    [TestCase(107, 191, .9f, 53, 95)]
    [TestCase(111, 97, .01f, 11, 9)]
    public void NativeOpaqueSizeUsesFloatMultiplyTruncationAndNativeClamp(int width, int height, float rate, int x, int y)
        => Assert.That(LiveNativeEffectRenderFeature.NativeSize(width, height, rate), Is.EqualTo(new Vector2Int(x, y)));

    static LiveTimelineEffectData Group(string name, string folder, int frame)
    {
        var group = new LiveTimelineEffectData { name = name, _folder = folder, keys = new LiveTimelineKeyEffectDataList() };
        group.keys.thisList.Add(new LiveTimelineKeyEffectData { frame = frame, offsetScale = Vector3.one }); return group;
    }
}
