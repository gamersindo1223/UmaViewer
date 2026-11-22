using System;
using System.Collections.Generic;
using Gallop;
using Gallop.CutIn.Cutt;
using Mono.Data.Sqlite;
using NUnit.Framework;
using UnityEditor;
using Object = UnityEngine.Object;
using AnimationId = GachaEyeHighlight.AnimationId;
using UnityEngine;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaEyeHighlightTests
    {
        [Test]
        public void UsesPositionZForRotationAndScaleXForSize()
        {
            var value = GachaEyeHighlight.MakeParameter(new Vector3(0.012f, -0.034f, 0.5f), new Vector3(0.7f, 4f, 9f));
            Assert.That(value.x, Is.EqualTo(1.2f).Within(0.000001f));
            Assert.That(value.y, Is.EqualTo(3.4f).Within(0.000001f));
            Assert.That(value.z, Is.EqualTo(0.8726646304130554f).Within(0.000001f));
            Assert.That(value.w, Is.EqualTo(0.7f));
        }

        [Test]
        public void KeepsAnimationRotationAndScaleButDrivenPosition()
        {
            var value = GachaEyeHighlight.PreserveAnimationScale(new Vector4(1, 2, 3, 4), new Vector4(5, 6, 7, 2));
            Assert.That(value, Is.EqualTo(new Vector4(5, 6, 3, 4)));
        }

        [Test]
        public void LargerDrivenScaleRefreshesTheAnimatedPose()
        {
            var driven = new Vector4(5, 6, 7, 8);
            Assert.That(GachaEyeHighlight.PreserveAnimationScale(new Vector4(1, 2, 3, 4), driven), Is.EqualTo(driven));
        }
        readonly List<Object> objects = new List<Object>();
        readonly List<GachaEyeHighlight> controllers = new List<GachaEyeHighlight>();
        static readonly string[] HolderKeys =
        {
            "eye_base_info_l", "eye_big_info_l", "eye_small_info_l", "eye_base_info_r",
            "eye_big_info_r", "eye_small_info_r", "eye_kira_info"
        };
        // This is a synthetic rig using native binding names, not a copy of a character's authored values.
        static readonly string[] NodeNames =
        {
            "Eye_base_info_L", "Eye_big_info_L", "Eye_small_info_L", "Eye_base_info_R",
            "Eye_big_info_R", "Eye_small_info_R", "Eye_kira_info"
        };

        sealed class Rig
        {
            public AssetHolder Holder;
            public Transform Control, Big, Root;
            public GachaEyeHighlight Eyes;
        }

        GameObject New(string name, Transform parent = null)
        {
            var go = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave };
            if (parent != null) go.transform.SetParent(parent, false);
            objects.Add(go);
            return go;
        }

        Rig MakeRig(Action<string> warn = null)
        {
            var rig = new Rig();
            rig.Holder = New("Head metadata").AddComponent<AssetHolder>();
            rig.Holder._assetTable = new AssetTable { list = new List<StringObjectPair>() };
            rig.Holder._assetTableValue = new AssetTableValue { list = new List<StringValuePair>() };
            rig.Root = New("Eyes").transform;
            for (int i = 0; i < HolderKeys.Length; i++)
            {
                var node = New(NodeNames[i], rig.Root).transform;
                node.localPosition = new Vector3(0.02f, -0.03f, 0);
                node.localScale = new Vector3(1, 0.2f, 0.3f);
                // Exercise BOTH native-supported AssetHolder object representations.
                rig.Holder._assetTable.list.Add(new StringObjectPair
                    { Key = HolderKeys[i], Value = i % 2 == 0 ? (Object)node : node.gameObject });
                if (i == 1) rig.Big = node;
            }
            rig.Control = New("Cheek_Ctrl").transform;
            rig.Eyes = new GachaEyeHighlight(rig.Holder, rig.Control, Array.Empty<Renderer>(), warn);
            controllers.Add(rig.Eyes);
            Assert.That(rig.Eyes.IsAvailable, Is.True);
            return rig;
        }

        AnimationClip Clip(string name, float length, bool loop, float fromScale = 2, float toScale = 6,
            float z = 0.4f, string node = "Eye_big_info_L")
        {
            var clip = new AnimationClip { name = name, frameRate = 24, hideFlags = HideFlags.HideAndDontSave };
            objects.Add(clip);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(node, typeof(Transform), "m_LocalScale.x"),
                AnimationCurve.Linear(0, fromScale, length, toScale));
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(node, typeof(Transform), "m_LocalPosition.z"),
                AnimationCurve.Constant(0, length, z));
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return clip;
        }

        static Dictionary<int, Vector2> Times(float inTime = 0, float outTime = 0)
            => new Dictionary<int, Vector2> { [(int)AnimationId.Teary] = new Vector2(inTime, outTime) };

        static void Publish(Rig rig, float interpolationDelta = 0)
        {
            rig.Eyes.BeforeDrivenKeys(interpolationDelta);
            rig.Eyes.AfterDrivenKeys(true);
        }

        [TearDown]
        public void Cleanup()
        {
            foreach (var eyes in controllers) eyes.Dispose();
            controllers.Clear();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            objects.Clear();
        }

        [Test]
        public void InterpolatingNeverAdoptsLargerDrivenRotationOrScale()
        {
            var value = GachaEyeHighlight.PreserveAnimationScale(new Vector4(1, 2, 3, 4), new Vector4(5, 6, 7, 8), true);
            Assert.That(value, Is.EqualTo(new Vector4(5, 6, 3, 4)));
        }

        [TestCase(AnimationId.Teary, "anm_eye01")]
        [TestCase(AnimationId.Twinkle, "anm_eye00")]
        public void PublicAnimationIdsDoNotEqualClipSuffixes(AnimationId animation, string key)
        {
            Assert.That(GachaEyeHighlight.ClipKey(animation), Is.EqualTo(key));
        }

        [Test]
        public void MasterTimesAreFixedPointNotMillisecondsAndAreReadOnly()
        {
            using var db = new SqliteConnection("Data Source=:memory:;Version=3;New=True;");
            db.Open();
            using (var command = db.CreateCommand())
            {
                command.CommandText = @"CREATE TABLE highlight_interpolate(id INTEGER PRIMARY KEY, in_time INTEGER, out_time INTEGER);
                    INSERT INTO highlight_interpolate VALUES(0,1700,2300),(1,4100,6700),(2,900,1100);
                    PRAGMA query_only=ON;";
                command.ExecuteNonQuery();
            }
            var times = GachaEyeHighlight.ReadInterpolationTimes(db);
            Assert.That(times.Count, Is.EqualTo(3));
            Assert.That(times[1].x, Is.EqualTo(0.41f).Within(0.000001f));
            Assert.That(times[1].y, Is.EqualTo(0.67f).Within(0.000001f));
            Assert.That(times[2].x, Is.EqualTo(0.09f).Within(0.000001f));
            using var query = db.CreateCommand(); query.CommandText = "PRAGMA query_only";
            Assert.That(Convert.ToInt32(query.ExecuteScalar()), Is.EqualTo(1));
        }

        [Test]
        public void MissingMasterTableIsNotReplacedByGuessedTransitionTimes()
        {
            using var db = new SqliteConnection("Data Source=:memory:;Version=3;New=True;");
            Assert.Throws<InvalidOperationException>(() => GachaEyeHighlight.ReadInterpolationTimes(db));
            db.Open();
            Assert.Throws<SqliteException>(() => GachaEyeHighlight.ReadInterpolationTimes(db));
        }

        [Test]
        public void ResolverUsesActualHeadAndIndexedPathWithoutDefaultHeadFallback()
        {
            var head = new UmaDatabaseEntry { Name = "indexed/head/pfb_chr2468_42" };
            var wanted = new UmaDatabaseEntry { Name = "relocated/clips/anm_chr2468_42_facial_eye01" };
            var other = new UmaDatabaseEntry { Name = "other/clips/anm_chr2468_00_facial_eye01" };
            var index = new Dictionary<string, UmaDatabaseEntry> { [wanted.Name] = wanted, [other.Name] = other };
            Assert.That(GachaEyeHighlight.ResolveClipAsset(head, index, AnimationId.Teary), Is.SameAs(wanted));
            index.Remove(wanted.Name);
            Assert.Throws<InvalidOperationException>(() => GachaEyeHighlight.ResolveClipAsset(head, index, AnimationId.Teary));
            index[wanted.Name] = wanted;
            var duplicate = new UmaDatabaseEntry { Name = "duplicate/anm_chr2468_42_facial_eye01" };
            index[duplicate.Name] = duplicate;
            Assert.Throws<InvalidOperationException>(() => GachaEyeHighlight.ResolveClipAsset(head, index, AnimationId.Teary));
        }

        [Test]
        public void ResolverPreservesAuthoredFaceVariant()
        {
            var head = new UmaDatabaseEntry { Name = "head/pfb_chr0001_00_face007" };
            var wanted = new UmaDatabaseEntry { Name = "elsewhere/anm_chr0001_00_face007_facial_eye00" };
            var index = new Dictionary<string, UmaDatabaseEntry> { [wanted.Name] = wanted };
            Assert.That(GachaEyeHighlight.ResolveClipAsset(head, index, AnimationId.Twinkle), Is.SameAs(wanted));
        }

        [Test]
        public void HolderValueSelectsExternalClipOnlyWhenStrictlyAboveHalf()
        {
            var rig = MakeRig();
            var direct = Clip("direct eye00", 2, false, 4, 4);
            var external = Clip("external eye01", 3, true, 8, 8);
            rig.Holder._assetTable.list.Add(new StringObjectPair { Key = "anm_eye00", Value = direct });
            rig.Holder._assetTableValue.list.Add(new StringValuePair { Key = "anm_eye00", Value = 0.5f });
            rig.Holder._assetTableValue.list.Add(new StringValuePair { Key = "anm_eye01", Value = 0.51f });
            var head = new UmaDatabaseEntry { Name = "heads/pfb_chr2468_42" };
            var entry = new UmaDatabaseEntry { Name = "native/index/anm_chr2468_42_facial_eye01" };
            var index = new Dictionary<string, UmaDatabaseEntry> { [entry.Name] = entry };
            CollectionAssert.AreEqual(new[] { entry }, rig.Eyes.RequiredAnimationAssets(head, index));
            int loads = 0;
            rig.Eyes.PrepareAnimations(head, index, Times(), e => { loads++; Assert.That(e, Is.SameAs(entry)); return external; });
            Assert.That(loads, Is.EqualTo(1));
            rig.Eyes.PlayAnimation(AnimationId.Twinkle, true);
            rig.Eyes.AdvanceAnimation(0); Publish(rig);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(4).Within(0.0001f));
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.AdvanceAnimation(0); Publish(rig);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(8).Within(0.0001f));
        }

        [Test]
        public void MissingClipWarnsOnceWithoutSubstitutingTheOtherState()
        {
            var messages = new List<string>();
            var rig = MakeRig(messages.Add);
            rig.Eyes.ConfigureAnimations(null, Clip("teary only", 2, true), Times());
            Assert.That(rig.Eyes.PlayAnimation(AnimationId.Twinkle), Is.False);
            Assert.That(rig.Eyes.PlayAnimation(AnimationId.Twinkle), Is.False);
            Assert.That(messages.Count, Is.EqualTo(1));
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            Assert.That(rig.Eyes.PlayAnimation(AnimationId.Teary), Is.True);
        }

        [Test]
        public void SamplesAuthoredClipWithoutTouchingBodyAnimatorOrMutatingTheClip()
        {
            var rig = MakeRig();
            var clip = Clip("fixture eye01", 2, true);
            var sibling = New("Body", rig.Root.parent).transform;
            sibling.localPosition = new Vector3(8, 9, 10);
            var animator = sibling.gameObject.AddComponent<Animator>();
            animator.speed = 0.7f;
            rig.Eyes.ConfigureAnimations(null, clip, Times());
            Assert.That(rig.Eyes.PlayAnimation(AnimationId.Teary, true), Is.True);
            rig.Eyes.SetAnimationTime(0.5f);
            rig.Eyes.BeforeDrivenKeys(0);
            rig.Big.localPosition = new Vector3(0.05f, -0.07f, 9);
            rig.Big.localScale = new Vector3(0.25f, 1, 1);
            rig.Eyes.AfterDrivenKeys(true);
            var value = rig.Eyes.GetParameter("eye_big_info_l");
            Assert.That(value.x, Is.EqualTo(5).Within(0.00001f));
            Assert.That(value.y, Is.EqualTo(7).Within(0.00001f));
            Assert.That(value.z, Is.EqualTo(0.4f * 1.7453292608261108f).Within(0.00001f));
            Assert.That(value.w, Is.EqualTo(3).Within(0.0001f));
            Assert.That(sibling.localPosition, Is.EqualTo(new Vector3(8, 9, 10)));
            Assert.That(animator.speed, Is.EqualTo(0.7f));
            Assert.That(clip.name, Is.EqualTo("fixture eye01"));
            Assert.That(clip.frameRate, Is.EqualTo(24));
            Assert.That(AnimationUtility.GetAnimationClipSettings(clip).loopTime, Is.True);
        }

        [Test]
        public void LoopingClipRetainsUnwrappedClockAndUsesAuthoredPeriod()
        {
            var rig = MakeRig();
            var clip = Clip("arbitrary authored period", 2.5f, true);
            rig.Eyes.ConfigureAnimations(null, clip, Times());
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.SetAnimationTime(0.375f); Publish(rig);
            var first = rig.Eyes.GetParameter("eye_big_info_l");
            rig.Eyes.SetAnimationTime(clip.length + 0.375f); Publish(rig);
            Assert.That(Vector4.Distance(first, rig.Eyes.GetParameter("eye_big_info_l")), Is.LessThan(0.0001f));
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(clip.length + 0.375f));
            rig.Eyes.AdvanceAnimation(clip.length * 3);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Teary));
        }

        [Test]
        public void TearyDoesNotForceLoopOnAClipAuthoredWithoutLoopTime()
        {
            var rig = MakeRig();
            var clip = Clip("non-looping authored variant", 2, false);
            rig.Eyes.ConfigureAnimations(null, clip, Times());
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.SetAnimationTime(0.5f); Publish(rig);
            float first = rig.Eyes.GetParameter("eye_big_info_l").w;
            rig.Eyes.SetAnimationTime(clip.length + 0.5f); Publish(rig);
            Assert.That(first, Is.EqualTo(3).Within(0.0001f));
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(6).Within(0.0001f));
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Teary));
        }

        [Test]
        public void PartialClipBindingsCannotInheritPreviousAnimationOrDrivenScale()
        {
            var rig = MakeRig();
            var first = Clip("writes big", 2, false, 8, 8);
            var second = Clip("writes small only", 3, true, 3, 3, 0.8f, "Eye_small_info_L");
            rig.Eyes.ConfigureAnimations(first, second, Times());
            rig.Eyes.PlayAnimation(AnimationId.Twinkle, true);
            rig.Eyes.SetAnimationTime(0.5f); Publish(rig);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(8).Within(0.0001f));
            rig.Big.localScale = Vector3.one * 99;
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.SetAnimationTime(0.5f); Publish(rig);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(1).Within(0.0001f));
            Assert.That(rig.Eyes.GetParameter("eye_small_info_l").w, Is.EqualTo(3).Within(0.0001f));
        }

        [Test]
        public void TransitionBaselineIsFixedAndLargerDrivenScaleIsIgnoredUntilItEnds()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("constant", 3, true, 5, 5), Times(1, 2));
            rig.Eyes.PlayAnimation(AnimationId.Teary);
            rig.Eyes.AdvanceAnimation(0);
            rig.Eyes.BeforeDrivenKeys(0.25f);
            rig.Big.localScale = Vector3.one * 99;
            rig.Eyes.AfterDrivenKeys(true);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(2).Within(0.0001f));
            rig.Eyes.AdvanceAnimation(0); Publish(rig, 0.25f);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(3).Within(0.0001f));
            rig.Eyes.AdvanceAnimation(0); Publish(rig, 0.5f);
            Assert.That(rig.Eyes.IsInterpolating, Is.True); // native uses >, not >=.
            rig.Eyes.AdvanceAnimation(0);
            rig.Eyes.BeforeDrivenKeys(0.01f);
            rig.Big.localScale = Vector3.one * 7;
            rig.Eyes.AfterDrivenKeys(true);
            Assert.That(rig.Eyes.IsInterpolating, Is.False);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(7).Within(0.0001f));
            rig.Eyes.StopAnimation();
            rig.Eyes.AdvanceAnimation(0); Publish(rig, 1);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(4).Within(0.0001f));
        }

        [Test]
        public void AnimationClockSpeedAndPauseDoNotScaleInterpolationClock()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("clock", 8, true), Times(1, 2));
            rig.Eyes.PlayAnimation(AnimationId.Teary, false, 2);
            rig.Eyes.AdvanceAnimation(0.25f); Publish(rig, 0.1f);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.5f));
            Assert.That(rig.Eyes.InterpolationRatio, Is.EqualTo(0.1f).Within(0.00001f));
            rig.Eyes.IsPaused = true;
            rig.Eyes.AdvanceAnimation(1); Publish(rig, 0.2f);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.5f));
            Assert.That(rig.Eyes.InterpolationRatio, Is.EqualTo(0.3f).Within(0.00001f));
            rig.Eyes.SetAnimationTime(1.75f);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(1.75f)); // Explicit timeline seeks also work while paused.
        }

        [Test]
        public void SwitchingActiveStatesIsImmediateAndSameStateOnlyChangesSpeed()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(Clip("twinkle", 4, false), Clip("teary", 6, true), Times(1, 2));
            rig.Eyes.PlayAnimation(AnimationId.Teary);
            rig.Eyes.SetAnimationTime(0.7f);
            rig.Eyes.PlayAnimation(AnimationId.Teary, true, 3);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.7f));
            Assert.That(rig.Eyes.IsInterpolating, Is.True);
            Assert.That(rig.Eyes.PlaySpeed, Is.EqualTo(3));
            rig.Eyes.PlayAnimation(AnimationId.Twinkle);
            Assert.That(rig.Eyes.IsInterpolating, Is.False);
            Assert.That(rig.Eyes.AnimationTime, Is.Zero);
            Assert.That(rig.Eyes.SuppressEyeBlink, Is.True);
            rig.Eyes.PlayAnimation(AnimationId.Teary);
            Assert.That(rig.Eyes.SuppressEyeBlink, Is.False);
        }

        [Test]
        public void InterruptedFadeInStopsImmediatelyButNormalStopUsesAuthoredOutTime()
        {
            var rig = MakeRig();
            var times = Times(0.8f, 1.7f);
            times[0] = new Vector2(0.6f, 1.2f);
            rig.Eyes.ConfigureAnimations(null, Clip("transition", 5, true), times);
            rig.Eyes.PlayAnimation(AnimationId.Teary);
            Assert.That(rig.Eyes.InterpolationDuration, Is.EqualTo(1.2f)); // max(next.in, previous.out)
            rig.Eyes.StopAnimation();
            Assert.That(rig.Eyes.IsInterpolating, Is.False);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.SetAnimationTime(0.1f); Publish(rig);
            rig.Eyes.StopAnimation();
            Assert.That(rig.Eyes.IsInterpolating, Is.True);
            Assert.That(rig.Eyes.InterpolationDuration, Is.EqualTo(1.7f));
        }

        [TestCase(GachaEyeHighlight.TimeComparison.GreaterThan, true)]
        [TestCase(GachaEyeHighlight.TimeComparison.ApproximatelyGreaterThan, false)]
        public void ZeroDurationKeepsNativeComparisonBehavior(GachaEyeHighlight.TimeComparison comparison, bool stillInterpolating)
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("zero transition", 2, true), Times());
            rig.Eyes.ComparisonType = comparison;
            rig.Eyes.PlayAnimation(AnimationId.Teary);
            rig.Eyes.AdvanceAnimation(0); Publish(rig, 1);
            Assert.That(rig.Eyes.InterpolationRatio, Is.EqualTo(1));
            Assert.That(rig.Eyes.IsInterpolating, Is.EqualTo(stillInterpolating));
        }

        [Test]
        public void LocatorDispatchOccursAfterThisFramesParametersAndDoesNotRestartHeldTwinkle()
        {
            var rig = MakeRig();
            var clip = Clip("short single shot", 0.7f, false, 4, 4);
            rig.Eyes.ConfigureAnimations(clip, null, Times());
            rig.Control.localPosition = new Vector3(0, 0, 0.02f);
            rig.Eyes.AdvanceAnimation(0); Publish(rig);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(1));
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            rig.Eyes.AdvanceAnimation(0.1f); Publish(rig);
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(4).Within(0.0001f));
            rig.Eyes.SetAnimationTime(clip.length);
            rig.Eyes.AdvanceAnimation(0); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            rig.Eyes.AdvanceAnimation(1); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            rig.Control.localPosition = Vector3.zero; Publish(rig);
            rig.Control.localPosition = new Vector3(0, 0, 0.02f); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(rig.Eyes.AnimationTime, Is.Zero);
        }

        [TestCase(-1f, AnimationId.NoAnim)]
        [TestCase(0.005f, AnimationId.NoAnim)]
        [TestCase(0.01f, AnimationId.Teary)]
        [TestCase(0.015f, AnimationId.Twinkle)]
        [TestCase(0.025f, AnimationId.Twinkle)]
        [TestCase(0.03f, AnimationId.NoAnim)]
        public void LocatorUsesNonnegativeScaleAndTiesToEvenWithoutUnknownFallback(float z, AnimationId expected)
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(Clip("eye00", 2, false), Clip("eye01", 3, true), Times());
            rig.Control.localPosition = new Vector3(0, 0, z);
            Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(expected));
        }

        [Test]
        public void TimelineRequestTimeOnlySeedsNewStateAndIsConsumedOnce()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(Clip("eye00", 5, false), Clip("eye01", 7, true), Times());
            var key = new TimelineKeyCharacterMotionData { IsEyeHighlightPlayTime = true };
            rig.Eyes.ApplyTimeline(key, 0.35f, 2);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            rig.Control.localPosition = new Vector3(0, 0, 0.01f); Publish(rig);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.7f).Within(0.00001f));
            rig.Eyes.AdvanceAnimation(0.1f);
            rig.Eyes.ApplyTimeline(key, 3);
            Publish(rig);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.8f).Within(0.00001f));
            rig.Control.localPosition = new Vector3(0, 0, 0.02f); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(rig.Eyes.AnimationTime, Is.Zero);
        }

        [Test]
        public void InitialTwinkleEndTimeRequestIsEvaluatedBeforeAutoStop()
        {
            var rig = MakeRig();
            var clip = Clip("late initial request", 2, false, 4, 4);
            rig.Eyes.ConfigureAnimations(clip, null, Times());
            rig.Eyes.ApplyTimeline(new TimelineKeyCharacterMotionData { IsEyeHighlightPlayTime = true }, clip.length + 1);
            rig.Control.localPosition = new Vector3(0, 0, 0.02f); Publish(rig);
            rig.Eyes.AdvanceAnimation(0); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(rig.Eyes.GetParameter("eye_big_info_l").w, Is.EqualTo(4).Within(0.0001f));
            rig.Eyes.AdvanceAnimation(0); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
        }

        [Test]
        public void TimelineSeekFlagIsIndependentOfNewStateRequestFlag()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("eye01", 7, true), Times());
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.SetAnimationTime(0.2f);
            rig.Eyes.ApplyTimeline(new TimelineKeyCharacterMotionData(), 9);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.2f));
            rig.Eyes.ApplyTimeline(new TimelineKeyCharacterMotionData { IsNeedUpdateEyeHighlightFromTimeline = true }, 1.25f, 2);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(2.5f));
            // Seeking while NoAnim must NOT arm the next state unless IsEyeHighlightPlayTime is set.
            rig.Eyes.Reset();
            rig.Eyes.ApplyTimeline(new TimelineKeyCharacterMotionData { IsNeedUpdateEyeHighlightFromTimeline = true }, 3);
            rig.Control.localPosition = new Vector3(0, 0, 0.01f); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Teary));
            Assert.That(rig.Eyes.AnimationTime, Is.Zero);
        }

        [Test]
        public void AuthoredResetAppliesEveryEvaluationAndDoesNotRearmTheHeldLocator()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("eye01", 7, true), Times());
            rig.Control.localPosition = new Vector3(0, 0, 0.01f); Publish(rig);
            var key = new TimelineKeyCharacterMotionData { ResetEyeHighlightAnimation = true };
            rig.Eyes.ApplyTimeline(key, 0); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.ApplyTimeline(key, 1); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim)); // Same motion still resets.
            rig.Eyes.Reset(); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Teary)); // Replay reset clears remembered edge.
        }

        [Test]
        public void ResetRestoresDefaultPoseAndRepeatedSeekDoesNotAccumulateDrivenState()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("eye01", 3, true), Times());
            Vector4 Run()
            {
                rig.Eyes.Reset(); rig.Eyes.PlayAnimation(AnimationId.Teary, true);
                rig.Eyes.SetAnimationTime(0.8f); Publish(rig);
                return rig.Eyes.GetParameter("eye_big_info_l");
            }
            var first = Run();
            rig.Big.localScale = Vector3.one * 90;
            rig.Big.localPosition = Vector3.one * 70;
            Assert.That(Vector4.Distance(first, Run()), Is.LessThan(0.00001f));
            rig.Eyes.Reset(); Publish(rig);
            Assert.That(rig.Big.localScale, Is.EqualTo(new Vector3(1, 0.2f, 0.3f)));
            Assert.That(rig.Big.localPosition, Is.EqualTo(new Vector3(0.02f, -0.03f, 0)));
        }

        [Test]
        public void PauseDefersLocatorEdgeUntilResume()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("eye01", 3, true), Times());
            rig.Eyes.IsPaused = true;
            rig.Control.localPosition = new Vector3(0, 0, 0.01f); Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            rig.Eyes.IsPaused = false; Publish(rig);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Teary));
        }

        [Test]
        public void TransitionComparisonIsCapturedWhenTransitionStarts()
        {
            var rig = MakeRig();
            rig.Eyes.ConfigureAnimations(null, Clip("eye01", 3, true), Times(1, 2));
            rig.Eyes.ComparisonType = GachaEyeHighlight.TimeComparison.GreaterThan;
            rig.Eyes.PlayAnimation(AnimationId.Teary);
            rig.Eyes.ComparisonType = GachaEyeHighlight.TimeComparison.ApproximatelyGreaterThan;
            rig.Eyes.AdvanceAnimation(0); Publish(rig, 1);
            Assert.That(rig.Eyes.IsInterpolating, Is.True);
        }

        [Test]
        public void DisposeRestoresLocatorsAndReleasesOnlyOwnedSampler()
        {
            var rig = MakeRig();
            var clip = Clip("borrowed", 3, true);
            rig.Eyes.ConfigureAnimations(null, clip, Times());
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.SetAnimationTime(1); Publish(rig);
            rig.Eyes.Dispose(); rig.Eyes.Dispose();
            Assert.That(rig.Eyes.AnimationsPrepared, Is.False);
            Assert.That(clip != null, Is.True);
            Assert.That(rig.Big.localScale, Is.EqualTo(new Vector3(1, 0.2f, 0.3f)));
            Assert.That(rig.Big.localPosition, Is.EqualTo(new Vector3(0.02f, -0.03f, 0)));
        }
    }
}
