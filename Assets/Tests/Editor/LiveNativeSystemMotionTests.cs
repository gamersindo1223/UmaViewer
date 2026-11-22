using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeSystemMotionTests
    {
        readonly List<Object> owned = new List<Object>();
        AnimationClip Clip(string name, float length)
        {
            var clip = new AnimationClip { name = name, legacy = true };
            clip.SetCurve("", typeof(Transform), "localPosition.x", AnimationCurve.Linear(0, 0, length, length));
            owned.Add(clip); return clip;
        }
        LiveNativeSystemMotionPlayer.BodySet Set(int type, params float[] lengths)
        {
            var clips = new List<AnimationClip>();
            for (int i = 0; i < lengths.Length; i++) clips.Add(Clip(type + "_" + i + "_" + owned.Count, lengths[i]));
            return new LiveNativeSystemMotionPlayer.BodySet(new LiveNativeMotionSet { BodyMotionPlayType = type }, clips);
        }
        [TearDown] public void Cleanup() { foreach (var value in owned) Object.DestroyImmediate(value); owned.Clear(); }
        [Test]
        public void NativeBodyPathsUseTypeZeroAndExactMirrorSuffixWithoutCharacterGuess()
        {
            var set = new LiveNativeMotionSet { BodyMotion = "wave_mirror", BodyMotionType = 1, BodyMotionPathSegment = 2, BodyMotionPlayType = 2 };
            Assert.That(LiveNativeSystemMotionPaths.Body(set, 1001), Is.EqualTo(new[] {
                "3d/Motion/TrainingMenu/Body/Type00/anm_trm_type00_wave_S_mirror",
                "3d/Motion/TrainingMenu/Body/Type00/anm_trm_type00_wave_loop_mirror",
                "3d/Motion/TrainingMenu/Body/Type00/anm_trm_type00_wave_E_mirror" }));
            set.BodyMotionType = 2; set.BodyMotionPlayType = 1;
            Assert.That(LiveNativeSystemMotionPaths.Body(set, 1052), Is.EqualTo(new[] {
                "3d/Motion/Event/Body/Chara/chr1052_00/anm_eve_chr1052_00_wave_mirror",
                "3d/Motion/Event/Body/Chara/chr1052_00/anm_eve_chr1052_00_wave_pose_mirror" }));
        }
        [Test]
        public void TripleStateUsesStartThenLoopAndExactSecondaryEndDelay()
        {
            var first = Set(2, 1, 2, .73f); var second = Set(4, 2);
            var player = new LiveNativeSystemMotionPlayer(first, second, 4f);
            var start = player.Sample(.5f); Assert.That(start.Clip, Is.SameAs(first.Clips[0])); Assert.That(start.Loop, Is.False);
            var loop = player.Sample(2f); Assert.That(loop.Clip, Is.SameAs(first.Clips[1])); Assert.That(loop.Time, Is.EqualTo(1)); Assert.That(loop.Loop, Is.True);
            var ending = player.Sample(4.25f); Assert.That(ending.Clip, Is.SameAs(first.Clips[2])); Assert.That(ending.IsSecond, Is.False);
            var incoming = player.Sample(4.6f); Assert.That(incoming.IsSecond, Is.True); Assert.That(incoming.Clip, Is.SameAs(second.Clips[0]));
            Assert.That(incoming.Time, Is.EqualTo(.1f).Within(1e-5)); Assert.That(incoming.BlendSource, Is.SameAs(first.Clips[2]));
            Assert.That(player.Sample(5f).Weight, Is.EqualTo(1));
        }
        [Test]
        public void NativeIkRatesPreserveNoneOutsideAndNonNormalizedMixSemantics()
        {
            Assert.That(LiveNativeMotionIkMath.Outside(.8f, .2f), Is.EqualTo(new Vector3(1, 0, 0)));
            Assert.That(LiveNativeMotionIkMath.Outside(.2f, .8f).x, Is.EqualTo(.4f).Within(1e-6));
            var mix = LiveNativeMotionIkMath.Mix(.5f, .8f, .2f);
            Assert.That(mix.y, Is.EqualTo(.64f).Within(1e-6)); Assert.That(mix.z, Is.EqualTo(.95f).Within(1e-6));
            Assert.That(mix.x, Is.EqualTo(.205f).Within(1e-6));
            Assert.Throws<InvalidOperationException>(() => LiveNativeMotionIkMath.Mix(.5f, null, null));
        }
        [Test]
        public void NativeTwoBoneSolverUsesAuthoredLengthsAndHonorsDisabledWeight()
        {
            var root = new GameObject("root"); owned.Add(root);
            var center = new GameObject("center").transform; center.SetParent(root.transform, false); center.localPosition = Vector3.right;
            var end = new GameObject("end").transform; end.SetParent(center, false); end.localPosition = Vector3.right;
            var solver = new LiveNativeMotionTwoBoneIk(end);
            solver.Solve(new Vector3(1, 1, 0), Vector3.up, 0, Quaternion.identity);
            Assert.That(end.position, Is.EqualTo(new Vector3(2, 0, 0)));
            solver.Solve(new Vector3(1, 1, 0), Vector3.up, 1, Quaternion.identity, 0);
            Assert.That(Vector3.Distance(end.position, new Vector3(1, 1, 0)), Is.LessThan(1e-4));
            Assert.That(Vector3.Distance(center.position, root.transform.position), Is.EqualTo(1).Within(1e-5));
            Assert.That(Vector3.Distance(center.position, end.position), Is.EqualTo(1).Within(1e-5));
        }
    }
}
