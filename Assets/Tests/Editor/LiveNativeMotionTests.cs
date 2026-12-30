using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeMotionTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<IDisposable> owners = new List<IDisposable>();
        T Keep<T>(T value) where T : Object { objects.Add(value); return value; }
        T Own<T>(T value) where T : IDisposable { owners.Add(value); return value; }
        Transform Root(string name)
        {
            var root = Keep(new GameObject(name)).transform;
            var position = new GameObject("Position").transform; position.SetParent(root, false);
            return root;
        }
        AnimationClip Clip(string name, float slope = 1f, bool legacy = true)
        {
            var clip = Keep(new AnimationClip { name = name, legacy = true, frameRate = 60f });
            clip.SetCurve("Position", typeof(Transform), "localPosition.x", AnimationCurve.Linear(0, 0, 10, 10 * slope));
            clip.legacy = legacy; return clip;
        }
        static LiveTimelineKeyCharaMotionData Key(AnimationClip clip, int start = 0, int length = 600)
            => new LiveTimelineKeyCharaMotionData { frame = start, playFrameLength = length, clip = clip,
                isMotionHeadFrameAll = true, playSpeed = 1f };
        [TearDown]
        public void Cleanup()
        {
            for (int i = owners.Count - 1; i >= 0; i--) owners[i]?.Dispose(); owners.Clear();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]); objects.Clear();
        }
        [Test]
        public void DisabledMotionGroupDoesNotResolveUnusedSwapsOrOverrideResources()
        {
            var root = Root("disabled native outfit");
            int reads = 0;
            var library = Own(new LiveNativeMotionClipLibrary(new Dictionary<string, UmaDatabaseEntry>(), entry => { reads++; return null; }));
            var sequence = Own(new LiveNativeMotionSequence(0, .5f, new[] { root }, library));
            var keys = new LiveTimelineKeyCharaMotionSeqDataList { attribute = LiveTimelineKeyDataListAttr.Disable };
            var key = Key(null);
            key.motionName = "missing_disabled_motion";
            key.SwapMotionDataArray = new[] { new LiveTimelineKeyCharaMotionData.SwapMotionData { SwapMotionName = "missing_disabled_swap" } };
            key.overrideMotionSysTextId = 42;
            keys.Add(key);
            // Reproduces the old SetKeys blanket preflight: it threw here before list admission.
            Assert.DoesNotThrow(() => sequence.SetKeys(keys));
            Assert.That(sequence.Sample(0, 0, 60, null), Is.False);
            Assert.That(reads, Is.Zero);
        }
        [Test]
        public void FutureUnusedMotionIntervalDoesNotInvokeItsSwapResolverDuringSetKeys()
        {
            var root = Root("future native outfit");
            var library = Own(new LiveNativeMotionClipLibrary(new Dictionary<string, UmaDatabaseEntry>()));
            var sequence = Own(new LiveNativeMotionSequence(0, .5f, new[] { root }, library));
            var keys = new LiveTimelineKeyCharaMotionSeqDataList();
            keys.Add(Key(Clip("present"), 0, 60));
            var future = Key(null, 600, 60); future.motionName = "missing_future_motion";
            future.SwapMotionDataArray = new[] { new LiveTimelineKeyCharaMotionData.SwapMotionData { TargetOrder = 19, ActiveCharaId = true, CharaId = 999999, SwapMotionName = "unused_future_swap" } };
            keys.Add(future);
            Assert.DoesNotThrow(() => sequence.SetKeys(keys));
            Assert.That(sequence.Sample(30, .5f, 60, null), Is.True);
            Assert.That(sequence.EvaluationCount, Is.EqualTo(1));
        }
        [Test]
        public void RaceOverrideSkipsOnlyItsIntervalAndResumesOrdinaryMotion()
        {
            var library = Own(new LiveNativeMotionClipLibrary(new Dictionary<string, UmaDatabaseEntry>()));
            var sequence = Own(new LiveNativeMotionSequence(0, .5f, new[] { Root("race") }, library));
            var keys = new LiveTimelineKeyCharaMotionSeqDataList();
            keys.Add(Key(Clip("before"), 0, 59));
            var race = Key(null, 60, 59);
            JsonUtility.FromJsonOverwrite("{\"_isUseRunMode\":true}", race);
            race.motionName = "not_an_ordinary_clip";
            keys.Add(race);
            keys.Add(Key(Clip("after"), 120, 60));
            sequence.SetKeys(keys);
            Assert.That(sequence.Sample(30, .5f, 60, null), Is.True);
            UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, "[LiveMotion] Race override unavailable for actor 0 at frame 60; skipping only this body interval.");
            Assert.That(sequence.Sample(60, 1, 60, null), Is.False);
            Assert.That(sequence.Sample(90, 1.5f, 60, null), Is.False);
            Assert.That(sequence.Sample(150, 2.5f, 60, null), Is.True);
            Assert.That(sequence.Sample(75, 1.25f, 60, null), Is.False);
            Assert.That(sequence.Sample(30, .5f, 60, null), Is.True);
        }
        [Test]
        public void NativeKeySchemaAndDefaultsAreSerializedWithoutLosingFlags()
        {
            var key = JsonUtility.FromJson<LiveTimelineKeyCharaMotionData>("{\"frame\":60,\"playFrameLength\":40,\"playSpeed\":0.5,\"_isTimescaleDisabled\":true,\"UseSecondMotion\":false,\"_isUseRunMode\":true,\"_cancelFixPos\":{\"x\":1,\"y\":2,\"z\":3},\"interpolateType\":1}");
            Assert.That(key, Is.InstanceOf<LiveTimelineKeyWithInterpolate>());
            Assert.That(key.IsTimescaleDisabled, Is.True); Assert.That(key.UseSecondMotion, Is.False);
            Assert.That(key.IsUseRunMode, Is.True); Assert.That(key.CancelFixPos, Is.EqualTo(new Vector3(1, 2, 3)));
            Assert.That(key.interpolateType, Is.EqualTo(LiveCameraInterpolateType.Linear));
            var defaults = new LiveTimelineKeyCharaMotionData();
            Assert.That(defaults.playFrameLength, Is.EqualTo(1)); Assert.That(defaults.playSpeed, Is.EqualTo(1));
            Assert.That(defaults.motionHeadFrameSeparetes.Length, Is.EqualTo(LiveCharaSlots.Count));
        }
        [Test]
        public void NativeSelectsFirstInclusivePlayingIntervalNotLatestPrecedingKey()
        {
            var keys = new LiveTimelineKeyCharaMotionSeqDataList();
            var first = Key(null, 0, 100); var second = Key(null, 60, 100);
            keys.Add(first); keys.Add(second);
            Assert.That(LiveNativeMotionClock.FindPlayingKey(keys, 100), Is.SameAs(first));
            Assert.That(LiveNativeMotionClock.FindPlayingKey(keys, 101), Is.SameAs(second));
            Assert.That(LiveNativeMotionClock.FindPlayingKey(keys, 161), Is.Null);
            keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            Assert.That(LiveNativeMotionClock.FindPlayingKey(keys, 100), Is.Null);
        }
        [Test]
        public void NativeClockRetainsIntegerIntegrationAndRepeatedFrameSubframeRule()
        {
            var key = Key(null); key.motionHeadFrame = 30; key.playSpeed = 2f;
            var keys = new LiveTimelineKeyTimescaleDataList();
            keys.Add(new LiveTimelineKeyTimescaleData { frame = 60, Timescale = .25f });
            var clock = new LiveNativeMotionClock();
            //0x4E2F510 advance integrates frames0..59 (scale1); repeat uses frame60(scale.25).
            Assert.That(clock.Evaluate(key, 0, 60, 1.005f, 60f, keys), Is.EqualTo(2.51f).Within(2e-5));
            Assert.That(clock.Evaluate(key, 0, 60, 1.005f, 60f, keys), Is.EqualTo(2.5025f).Within(2e-5));
            clock.Reset();
            Assert.That(clock.Evaluate(key, 0, 59, 59f / 60, 60f, keys), Is.EqualTo(.5f + 59f / 30).Within(2e-5));
        }
        [Test]
        public void PerActorHeadOffsetAndTimescaleDisableUseNativeFields()
        {
            var key = JsonUtility.FromJson<LiveTimelineKeyCharaMotionData>("{\"frame\":0,\"playFrameLength\":300,\"playSpeed\":2,\"_isTimescaleDisabled\":true,\"isMotionHeadFrameAll\":false,\"motionHeadFrameSeparetes\":[30,90]}");
            var scales = new LiveTimelineKeyTimescaleDataList(); scales.Add(new LiveTimelineKeyTimescaleData { frame = 0, Timescale = 0 });
            Assert.That(new LiveNativeMotionClock().Evaluate(key, 1, 60, 1, 60, scales), Is.EqualTo(3.5f).Within(2e-5));
        }
        [Test]
        public void OneActorClockSamplesEveryReservedRootIncludingHiddenRenderer()
        {
            var first = Root("outfit0"); var second = Root("outfit1");
            var hidden = second.gameObject.AddComponent<MeshRenderer>(); hidden.forceRenderingOff = true;
            var clip = Clip("native_motion");
            var library = Own(new LiveNativeMotionClipLibrary(null));
            var sequence = Own(new LiveNativeMotionSequence(0, .5f, new[] { first, second }, library));
            var keys = new LiveTimelineKeyCharaMotionSeqDataList(); keys.Add(Key(clip)); sequence.SetKeys(keys);
            Assert.That(sequence.Sample(120, 2f, 60f, new LiveTimelineKeyTimescaleDataList()), Is.True);
            Assert.That(sequence.EvaluationCount, Is.EqualTo(1), "One clock evaluation, not once per outfit.");
            Assert.That(first.Find("Position").localPosition.x, Is.EqualTo(2f).Within(1e-4));
            Assert.That(second.Find("Position").localPosition.x, Is.EqualTo(2f).Within(1e-4));
            Assert.That(hidden.forceRenderingOff, Is.True); Assert.That(second.gameObject.activeSelf, Is.True);
            sequence.Sample(60, 1f, 60f, new LiveTimelineKeyTimescaleDataList());
            Assert.That(first.Find("Position").localPosition.x, Is.EqualTo(1f).Within(1e-4));
            Assert.That(second.Find("Position").localPosition.x, Is.EqualTo(1f).Within(1e-4));
        }
        [Test]
        public void NativeSamplerRestoresExistingClockAndDoesNotDisableChildEffects()
        {
            var root = Root("outfit"); var animation = root.gameObject.AddComponent<Animation>();
            animation.enabled = true; animation.playAutomatically = true;
            var body = Keep(new GameObject("body_wrapper")).AddComponent<Animator>(); body.enabled = true;
            var child = new GameObject("independent_facial_effect").transform; child.SetParent(root, false);
            var effect = child.gameObject.AddComponent<Animator>(); effect.enabled = true;
            var clip = Clip("nonlegacy_source", legacy: false);
            // Production passes the merged model-root UmaAnimator (UmaContainerCharacter.cs:750).
            var rootAnimator = root.gameObject.AddComponent<Animator>();
            rootAnimator.avatar = Keep(AvatarBuilder.BuildGenericAvatar(root.gameObject, root.name));
            rootAnimator.cullingMode = AnimatorCullingMode.CullCompletely;
            rootAnimator.keepAnimatorStateOnDisable = false;
            var library = Own(new LiveNativeMotionClipLibrary(null));
            var target = Own(new LiveNativeMotionTarget(root, library, rootAnimator));
            target.Register(clip);
            Assert.That(animation.GetClip(clip.name), Is.Null, "Nonlegacy clips must not be converted into legacy Animation states.");
            Assert.That(library.SamplingClip(clip), Is.SameAs(clip)); Assert.That(clip.legacy, Is.False);
            Assert.That(rootAnimator.enabled, Is.False); Assert.That(body.enabled, Is.True, "An unrelated wrapper Animator is not the body owner.");
            Assert.That(effect.enabled, Is.True);
            Assert.Throws<InvalidOperationException>(() => target.Sample(new[] { clip, null, null }, new Vector3(1, 0, 0), 1, false));
            target.SampleSystem(new LiveNativeSystemMotionSample(clip, 1f, false, false));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(1f).Within(1e-4));
            Assert.That(rootAnimator.enabled, Is.False);
            Assert.That(rootAnimator.cullingMode, Is.EqualTo(AnimatorCullingMode.CullCompletely));
            Assert.That(rootAnimator.keepAnimatorStateOnDisable, Is.True, "Disabled sampling must retain the evaluated pose.");
            Assert.That(effect.enabled, Is.True);
            target.Dispose();
            Assert.That(animation.enabled, Is.True); Assert.That(animation.playAutomatically, Is.True);
            Assert.That(body.enabled && rootAnimator.enabled, Is.True); Assert.That(effect.enabled, Is.True);
            Assert.That(rootAnimator.keepAnimatorStateOnDisable, Is.False);
            Assert.That(animation.GetClip(clip.name), Is.Null);
            // Disposal releases playable ownership: a fresh owner (timeline reinitialization)
            // may bind the same body Animator again.
            var reacquired = Own(new LiveNativeMotionTarget(root, library, rootAnimator));
            reacquired.SampleSystem(new LiveNativeSystemMotionSample(clip, 2f, false, false));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(2f).Within(1e-4));
            reacquired.Dispose();
            library.Dispose(); Assert.That(clip != null && !clip.legacy, Is.True);
        }
        [Test]
        public void SystemPlayableUsesIndependentTimesCurrentWeightAndPreservesBorrowedClips()
        {
            var root = Root("playable outfit");
            var animator = root.gameObject.AddComponent<Animator>();
            animator.avatar = Keep(AvatarBuilder.BuildGenericAvatar(root.gameObject, root.name));
            animator.enabled = false;
            var current = Clip("current", 2f, false); var previous = Clip("previous", 1f, false);
            // Editor-authored clips populate their binding cache on first sample of ANY kind
            // (measured: SampleAnimation does too). Prime it so the assertion isolates whether
            // the playable path itself rewrites the borrowed clip.
            current.SampleAnimation(root.gameObject, 0f); previous.SampleAnimation(root.gameObject, 0f);
            var currentJson = UnityEditor.EditorJsonUtility.ToJson(current);
            var previousJson = UnityEditor.EditorJsonUtility.ToJson(previous);
            var library = Own(new LiveNativeMotionClipLibrary(null));
            var target = Own(new LiveNativeMotionTarget(root, library, animator));
            target.SampleSystem(new LiveNativeSystemMotionSample(current, 1f, false, false, previous, 3f, false, .25f));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(2.75f).Within(1e-4));
            Assert.That(animator.enabled, Is.False);
            // Repeated keys and backward seeks explicitly resample, without graph-time advancement.
            target.SampleSystem(new LiveNativeSystemMotionSample(current, .25f, false, false));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(.5f).Within(1e-4));
            target.SampleSystem(new LiveNativeSystemMotionSample(current, .25f, false, false, current, 4f, false, 0f));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(.5f).Within(1e-4), "Native same-clip blend uses the current clip only.");
            target.SampleSystem(new LiveNativeSystemMotionSample(current, .25f, false, false, previous, 3f, false, 1f));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(.5f).Within(1e-4));
            var legacy = Clip("legacy live", 4f);
            target.Sample(new[] { legacy, null, null }, Vector3.right, .5f, false);
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(2f).Within(1e-4));
            target.SampleSystem(new LiveNativeSystemMotionSample(current, .5f, false, false));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(1f).Within(1e-4));
            Assert.That(UnityEditor.EditorJsonUtility.ToJson(current), Is.EqualTo(currentJson));
            Assert.That(UnityEditor.EditorJsonUtility.ToJson(previous), Is.EqualTo(previousJson));
            Assert.That(current.legacy || previous.legacy, Is.False);
            target.Dispose(); Assert.That(animator.enabled, Is.False);
        }

        [Test]
        public void SystemPlayableRejectsInactiveRootAndMixedRepresentationsWithoutSampling()
        {
            var root = Root("inactive playable outfit");
            var animator = root.gameObject.AddComponent<Animator>();
            animator.avatar = Keep(AvatarBuilder.BuildGenericAvatar(root.gameObject, root.name)); animator.enabled = false;
            var current = Clip("current", legacy: false); var legacy = Clip("legacy");
            var library = Own(new LiveNativeMotionClipLibrary(null));
            var target = Own(new LiveNativeMotionTarget(root, library, animator));
            var original = root.Find("Position").localPosition;
            Assert.Throws<InvalidOperationException>(() => target.SampleSystem(
                new LiveNativeSystemMotionSample(current, 1f, false, false, legacy, 2f, false, .5f)));
            root.gameObject.SetActive(false);
            Assert.Throws<InvalidOperationException>(() => target.SampleSystem(new LiveNativeSystemMotionSample(current, 1f, false, false)));
            Assert.That(root.Find("Position").localPosition, Is.EqualTo(original)); Assert.That(animator.enabled, Is.False);
            root.gameObject.SetActive(true);
            target.SampleSystem(new LiveNativeSystemMotionSample(current, 1f, false, false));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(1f).Within(1e-4));
        }

        [Test]
        public void ConcurrentPlayableOwnersOnOneBodyAnimatorAreRejectedUntilRelease()
        {
            var root = Root("shared body");
            var animator = root.gameObject.AddComponent<Animator>();
            animator.avatar = Keep(AvatarBuilder.BuildGenericAvatar(root.gameObject, root.name)); animator.enabled = false;
            var clip = Clip("shared", legacy: false);
            var library = Own(new LiveNativeMotionClipLibrary(null));
            var first = Own(new LiveNativeMotionTarget(root, library, animator));
            first.SampleSystem(new LiveNativeSystemMotionSample(clip, 1f, false, false));
            // A distinct sampling root that names the SAME body Animator is a competing writer.
            var other = Root("other owner root");
            var second = Own(new LiveNativeMotionTarget(other, library, animator));
            Assert.Throws<InvalidOperationException>(() => second.SampleSystem(new LiveNativeSystemMotionSample(clip, 3f, false, false)));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(1f).Within(1e-4), "A rejected owner must not write a pose.");
            second.Dispose();
            // Production reinitialization disposes the old owner before binding the next.
            first.Dispose();
            var next = Own(new LiveNativeMotionTarget(root, library, animator));
            next.SampleSystem(new LiveNativeSystemMotionSample(clip, 3f, false, false));
            Assert.That(root.Find("Position").localPosition.x, Is.EqualTo(3f).Within(1e-4));
        }

        [Test]
        public void NativeClipLookupUsesExactAuthoredPathAndRejectsSuffixRecovery()
        {
            var clip = Clip("body_motion"); int reads = 0;
            var entry = new UmaDatabaseEntry { Name = "3d/motion/live/body/authored" };
            var library = Own(new LiveNativeMotionClipLibrary(new Dictionary<string, UmaDatabaseEntry> { { entry.Name, entry } }, e => { reads++; return clip; }));
            Assert.That(library.Resolve(null, "authored"), Is.SameAs(clip));
            Assert.That(library.Resolve(null, "authored"), Is.SameAs(clip)); Assert.That(reads, Is.EqualTo(1));
            Assert.Throws<InvalidOperationException>(() => library.Resolve(null, "other/authored"));
            Assert.That(library.Resolve(clip, "missing"), Is.SameAs(clip), "A serialized native clip is already resolved.");
        }
        [Test]
        public void NativeTwoClipBlendUsesCachedModelHeightNotTransformScale()
        {
            var first = Root("outfit0"); var second = Root("outfit1"); second.localScale = Vector3.one * 9;
            var key = Key(Clip("tall", 1)); key.clip2 = Clip("short", 3);
            var keys = new LiveTimelineKeyCharaMotionSeqDataList(); keys.Add(key);
            var library = Own(new LiveNativeMotionClipLibrary(null));
            var sequence = Own(new LiveNativeMotionSequence(0, .25f, new[] { first, second }, library)); sequence.SetKeys(keys);
            sequence.Sample(60, 1, 60, new LiveTimelineKeyTimescaleDataList());
            Assert.That(first.Find("Position").localPosition.x, Is.EqualTo(2.5f).Within(1e-4));
            Assert.That(second.Find("Position").localPosition.x, Is.EqualTo(2.5f).Within(1e-4));
            Assert.That(LiveNativeMotionClock.HeightRate(.8270000219345093f, 1), Is.EqualTo(0));
        }
    }
}
