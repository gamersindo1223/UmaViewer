using System;
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    [TestMustExpectAllLogs]
    public class GachaAnimationOwnershipTests
    {
        private const float Tolerance = 0.0001f;
        private const string PoseState = "Base Layer.Pose", OtherState = "Base Layer.Other";

        [TestCase(true, true, true, false)]
        [TestCase(false, false, false, false)]
        [TestCase(true, false, false, true)]
        [TestCase(false, true, true, true)]
        public void RestoresOriginalSettings(bool bodyEnabled, bool faceEnabled, bool ikEnabled, bool keepBodyState)
        {
            using (var rig = new Rig())
            {
                rig.Body.speed = 1.5f;
                rig.Body.cullingMode = AnimatorCullingMode.CullCompletely;
                rig.Body.fireEvents = true;
                rig.Body.applyRootMotion = true;
                rig.Body.keepAnimatorStateOnDisable = keepBodyState;
                rig.Body.enabled = bodyEnabled;
                rig.Face.speed = 0.75f;
                rig.Face.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                rig.Face.fireEvents = false;
                rig.Face.keepAnimatorStateOnDisable = !keepBodyState;
                rig.Face.enabled = faceEnabled;
                rig.Ik.enabled = ikEnabled;
                using (new GachaAnimationOwnership(rig.Body, rig.Face, rig.Ik))
                {
                    AssertOwned(rig);
                    Assert.That(rig.Body.applyRootMotion, Is.True, "Root-motion policy is not owned.");
                    Assert.That(rig.Face.applyRootMotion, Is.False);
                    rig.Root.SetActive(false);
                    rig.Root.SetActive(true);
                    AssertOwned(rig);
                }
                Assert.That(rig.Body.enabled, Is.EqualTo(bodyEnabled));
                Assert.That(rig.Body.speed, Is.EqualTo(1.5f));
                Assert.That(rig.Body.cullingMode, Is.EqualTo(AnimatorCullingMode.CullCompletely));
                Assert.That(rig.Body.fireEvents, Is.True);
                Assert.That(rig.Body.keepAnimatorStateOnDisable, Is.EqualTo(keepBodyState));
                Assert.That(rig.Body.applyRootMotion, Is.True);
                Assert.That(rig.Face.enabled, Is.EqualTo(faceEnabled));
                Assert.That(rig.Face.speed, Is.EqualTo(0.75f));
                Assert.That(rig.Face.cullingMode, Is.EqualTo(AnimatorCullingMode.CullUpdateTransforms));
                Assert.That(rig.Face.fireEvents, Is.False);
                Assert.That(rig.Face.keepAnimatorStateOnDisable, Is.EqualTo(!keepBodyState));
                Assert.That(rig.Face.applyRootMotion, Is.False);
                Assert.That(rig.Ik.enabled, Is.EqualTo(ikEnabled));
            }
        }

        [Test]
        public void ManualPlayAndUpdateMatchEnabledAnimatorsIncludingBackwardSeeks()
        {
            using (var reference = new Rig())
            using (var manual = new Rig())
            {
                Sample(reference, 0.375f, 0.625f);
                Sample(manual, 0.375f, 0.625f);
                using (new GachaAnimationOwnership(manual.Body, manual.Face, manual.Ik))
                {
                    AssertPose(manual.BodyBone, reference.BodyBone);
                    AssertPose(manual.FaceBone, reference.FaceBone);
                    AssertState(manual.Body, OtherState, 0.375f);
                    AssertState(manual.Face, PoseState, 0.625f);
                    foreach (float time in new[] { 0.75f, 0.125f, 1f, 0f, 0.5f, 0.5f })
                    {
                        Sample(reference, time, 1 - time);
                        Sample(manual, time, 1 - time);
                        AssertExpected(reference.BodyBone, true, time);
                        AssertExpected(reference.FaceBone, false, 1 - time);
                        AssertPose(manual.BodyBone, reference.BodyBone);
                        AssertPose(manual.FaceBone, reference.FaceBone);
                        AssertState(manual.Body, OtherState, time);
                        AssertState(manual.Face, PoseState, 1 - time);
                        AssertOwned(manual);
                    }
                }
                manual.Body.Update(0);
                manual.Face.Update(0);
                AssertPose(manual.BodyBone, reference.BodyBone);
                AssertPose(manual.FaceBone, reference.FaceBone);
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ActorTogglesAndDisposalRetainLastManualState(bool initiallyEnabled)
        {
            using (var rig = new Rig())
            {
                // Seed a retained state even for the initially disabled case, then use
                // different original preservation policies for the body and face.
                rig.Body.keepAnimatorStateOnDisable = true;
                rig.Face.keepAnimatorStateOnDisable = true;
                Sample(rig, 0.125f, 0.875f);
                rig.Body.enabled = initiallyEnabled;
                rig.Face.enabled = initiallyEnabled;
                rig.Body.keepAnimatorStateOnDisable = false;
                using (new GachaAnimationOwnership(rig.Body, rig.Face, rig.Ik))
                {
                    Sample(rig, 0.625f, 0.375f);
                    for (int i = 0; i < 2; i++)
                    {
                        rig.Root.SetActive(false);
                        rig.Root.SetActive(true);
                        AssertOwned(rig);
                        // No Play: a lost state would sample the default state's start.
                        AssertRetained(rig, 0.625f, 0.375f);
                    }
                }
                Assert.That(rig.Body.enabled, Is.EqualTo(initiallyEnabled));
                Assert.That(rig.Face.enabled, Is.EqualTo(initiallyEnabled));
                Assert.That(rig.Body.keepAnimatorStateOnDisable, Is.False);
                Assert.That(rig.Face.keepAnimatorStateOnDisable, Is.True);
                AssertRetained(rig, 0.625f, 0.375f);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void CharacterConstructorOwnsOnlyGenericIkNotCharacterFlags(bool externalClock)
        {
            using (var rig = new Rig())
            {
                var character = rig.Root.AddComponent<UmaContainerCharacter>();
                character.UmaAnimator = rig.Body;
                character.UmaFaceAnimator = rig.Face;
                character.ExternalAnimationClock = externalClock;
                character.EnableEyeTracking = true;
                character.isAnimatorControl = false;
                // The Editor test asmdef has no direct RootMotionsScript reference. Use the
                // actual component type without adding an assembly dependency or file asset.
                var genericIk = (Behaviour)rig.Root.AddComponent(
                    Type.GetType("RootMotion.FinalIK.BipedIK, RootMotionsScript", true));
                using (new GachaAnimationOwnership(character))
                {
                    AssertOwned(rig.Body);
                    AssertOwned(rig.Face);
                    Assert.That(genericIk.enabled, Is.False);
                    Assert.That(rig.Ik.enabled, Is.True, "Unrelated Behaviours are not owned.");
                    Assert.That(character.ExternalAnimationClock, Is.EqualTo(externalClock));
                    Assert.That(character.EnableEyeTracking, Is.True);
                    Assert.That(character.isAnimatorControl, Is.False);
                    character.ExternalAnimationClock = !externalClock;
                    character.EnableEyeTracking = false;
                    character.isAnimatorControl = true;
                }
                Assert.That(genericIk.enabled, Is.True);
                Assert.That(character.ExternalAnimationClock, Is.EqualTo(!externalClock));
                Assert.That(character.EnableEyeTracking, Is.False);
                Assert.That(character.isAnimatorControl, Is.True);
            }
        }

        [Test]
        public void DoesNotOwnControllersParametersOrSourceClipEvents()
        {
            using (var rig = new Rig(root => new[]
            {
                new AnimationEvent { time = 0.25f, functionName = "SyntheticEventA", intParameter = 7,
                    floatParameter = 1.25f, stringParameter = "keep me", objectReferenceParameter = root,
                    messageOptions = SendMessageOptions.RequireReceiver },
                new AnimationEvent { time = 1.75f, functionName = "SyntheticEventB", intParameter = -3,
                    floatParameter = -0.5f, stringParameter = "also keep me",
                    messageOptions = SendMessageOptions.DontRequireReceiver }
            }))
            using (var replacement = new Rig())
            {
                // Author events BEFORE binding: editing bound clips invalidated the original
                // fixture's Animators in engine5, before ownership had touched any settings.
                var events = rig.SourceEvents;
                Assert.That(rig.Body.isInitialized, Is.True);
                Assert.That(rig.Face.isInitialized, Is.True);
                rig.Body.fireEvents = true;
                rig.Face.fireEvents = true;
                rig.Body.SetFloat("Blend", 0.375f);
                rig.Face.SetInteger("Choice", 3);
                rig.Face.SetBool("Flag", true);
                Assert.That(rig.Body.GetFloat("Blend"), Is.EqualTo(0.375f), "Fixture float before acquisition");
                Assert.That(rig.Face.GetInteger("Choice"), Is.EqualTo(3), "Fixture int before acquisition");
                Assert.That(rig.Face.GetBool("Flag"), Is.True, "Fixture bool before acquisition");
                using (new GachaAnimationOwnership(rig.Body, rig.Face, rig.Ik))
                {
                    Assert.That(rig.Body.GetFloat("Blend"), Is.EqualTo(0.375f), "Float after acquisition");
                    Assert.That(rig.Face.GetInteger("Choice"), Is.EqualTo(3), "Int after acquisition");
                    Assert.That(rig.Face.GetBool("Flag"), Is.True, "Bool after acquisition");
                    foreach (float time in new[] { 0f, 0.875f, 0.25f, 1f, 0f }) Sample(rig, time, 1 - time);
                    Assert.That(rig.Body.runtimeAnimatorController, Is.SameAs(rig.Controller));
                    Assert.That(rig.Face.runtimeAnimatorController, Is.SameAs(rig.Controller));
                    AssertEvents(rig.PoseClip, events);
                    AssertEvents(rig.OtherClip, events);
                    // Sampler-owned changes must survive disposal, not be snapshot-restored.
                    rig.Body.runtimeAnimatorController = replacement.Controller;
                    rig.Face.runtimeAnimatorController = replacement.Controller;
                    rig.Body.Update(0);
                    rig.Face.Update(0);
                    rig.Body.SetFloat("Blend", 0.625f);
                    rig.Face.SetInteger("Choice", 7);
                    rig.Face.SetBool("Flag", true);
                }
                Assert.That(rig.Body.runtimeAnimatorController, Is.SameAs(replacement.Controller));
                Assert.That(rig.Face.runtimeAnimatorController, Is.SameAs(replacement.Controller));
                Assert.That(rig.Body.GetFloat("Blend"), Is.EqualTo(0.625f));
                Assert.That(rig.Face.GetInteger("Choice"), Is.EqualTo(7));
                Assert.That(rig.Face.GetBool("Flag"), Is.True);
                AssertEvents(rig.PoseClip, events);
                AssertEvents(rig.OtherClip, events);
                Assert.That(rig.PoseClip.name, Is.EqualTo("Synthetic pose"));
                Assert.That(rig.OtherClip.name, Is.EqualTo("Synthetic other pose"));
                rig.Body.runtimeAnimatorController = rig.Controller;
                rig.Face.runtimeAnimatorController = rig.Controller;
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AcquisitionSetterSequencePreservesParameterBaseline(bool editSourceClipEvents)
        {
            // engine5 isolated the failure to source-event edits invalidating the fixture,
            // not an ownership setter. Reinitialize only fixture setup, before parameters
            // and the measured sequence; no Rebind/Update inside acquisition or restoration.
            using (var rig = new Rig())
            {
                var events = new[] { new AnimationEvent { time = 0.25f,
                    functionName = "SyntheticDiagnosticEvent", messageOptions = SendMessageOptions.DontRequireReceiver } };
                Assert.That(rig.Body.isInitialized, Is.True);
                Assert.That(rig.Face.isInitialized, Is.True);
                if (editSourceClipEvents)
                {
                    AnimationUtility.SetAnimationEvents(rig.PoseClip, events);
                    AnimationUtility.SetAnimationEvents(rig.OtherClip, events);
                    Assert.That(rig.Body.isInitialized, Is.False, "Source edits invalidate the body before acquisition");
                    Assert.That(rig.Face.isInitialized, Is.False, "Source edits invalidate the face before acquisition");
                    foreach (var animator in new[] { rig.Body, rig.Face })
                    {
                        animator.fireEvents = false;
                        animator.Update(0); // Fixture-only initialization; events remain authored.
                        Assert.That(animator.isInitialized, Is.True);
                    }
                    AssertEvents(rig.PoseClip, events);
                    AssertEvents(rig.OtherClip, events);
                }
                rig.Body.fireEvents = rig.Face.fireEvents = true;
                foreach (var animator in new[] { rig.Body, rig.Face })
                {
                    animator.SetFloat("Blend", 0.375f);
                    animator.SetInteger("Choice", 3);
                    animator.SetBool("Flag", true);
                }
                void Check(string stage)
                {
                    foreach (var animator in new[] { rig.Body, rig.Face })
                    {
                        string context = stage + " / " + animator.name + " / initialized=" + animator.isInitialized;
                        Assert.That(animator.GetFloat("Blend"), Is.EqualTo(0.375f), context + " float");
                        Assert.That(animator.GetInteger("Choice"), Is.EqualTo(3), context + " int");
                        Assert.That(animator.GetBool("Flag"), Is.True, context + " bool");
                    }
                }
                Check("Before any acquisition writes");
                rig.Ik.enabled = false;
                Check("After IK.enabled=false");
                foreach (var animator in new[] { rig.Body, rig.Face })
                {
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    Check("After " + animator.name + ".cullingMode=AlwaysAnimate");
                    animator.fireEvents = false;
                    Check("After " + animator.name + ".fireEvents=false");
                    animator.speed = 0;
                    Check("After " + animator.name + ".speed=0");
                    animator.keepAnimatorStateOnDisable = true;
                    Check("After " + animator.name + ".keepAnimatorStateOnDisable=true");
                    animator.enabled = false;
                    Check("After " + animator.name + ".enabled=false");
                }
                if (editSourceClipEvents)
                {
                    AssertEvents(rig.PoseClip, events);
                    AssertEvents(rig.OtherClip, events);
                }
            }
        }

        [Test]
        public void MissingOrAliasedComponentsAreSafeAndRepeatedDisposeIsANoOp()
        {
            using (new GachaAnimationOwnership((UmaContainerCharacter)null)) { }
            using (new GachaAnimationOwnership(null, null, null)) { }
            using (var rig = new Rig())
            {
                rig.Body.speed = 1.25f;
                using (var ownership = new GachaAnimationOwnership(rig.Body, rig.Body, null))
                {
                    AssertOwned(rig.Body);
                    ownership.Dispose();
                    Assert.That(rig.Body.enabled, Is.True);
                    Assert.That(rig.Body.speed, Is.EqualTo(1.25f));
                    rig.Body.enabled = false;
                    rig.Body.speed = 0.25f;
                    ownership.Dispose();
                    Assert.That(rig.Body.enabled, Is.False);
                    Assert.That(rig.Body.speed, Is.EqualTo(0.25f));
                }
            }
        }

        [Test]
        public void DestroyedUnityComponentsDoNotPreventRestoringSurvivors()
        {
            using (var rig = new Rig())
            using (var ownership = new GachaAnimationOwnership(rig.Body, rig.Face, rig.Ik))
            {
                Object.DestroyImmediate(rig.Body.gameObject);
                Object.DestroyImmediate(rig.Ik);
                Assert.That(rig.Body == null, Is.True);
                Assert.That(rig.Ik == null, Is.True);
                ownership.Dispose();
                Assert.That(rig.Face.enabled, Is.True);
                Assert.That(rig.Face.keepAnimatorStateOnDisable, Is.False);
                Object.DestroyImmediate(rig.Root);
                Assert.DoesNotThrow(ownership.Dispose);
                using (new GachaAnimationOwnership(rig.Body, rig.Face, rig.Ik)) { }
            }
        }

        [UnityTest]
        public IEnumerator PlayerLoopReevaluatesEnabledSpeedZeroAnimatorsButNotManualAnimators()
        {
            yield return new EnterPlayMode();
            // Build after the domain reload; no controller or clip is saved as a file asset.
            using (var rig = new Rig())
            {
                rig.Body.updateMode = AnimatorUpdateMode.UnscaledTime;
                rig.Face.updateMode = AnimatorUpdateMode.UnscaledTime;
                Sample(rig, 0.375f, 0.625f);
                Vector3 solvedBody = new Vector3(31, -27, 19);
                Vector3 solvedFace = new Vector3(-13, 23, 29);
                rig.BodyBone.localPosition = solvedBody;
                rig.FaceBone.localPosition = solvedFace;
                // EditModeRunner advances this coroutine on editor updates, even after
                // EnterPlayMode. Null yields alone can all occur in the same player frame.
                foreach (var wait in PlayerFrames(2)) yield return wait;
                Assert.That(rig.Body.speed, Is.Zero);
                Assert.That(rig.Face.speed, Is.Zero);
                AssertExpected(rig.BodyBone, true, 0.375f);
                AssertExpected(rig.FaceBone, false, 0.625f);
                using (new GachaAnimationOwnership(rig.Body, rig.Face, rig.Ik))
                {
                    Sample(rig, 0.375f, 0.625f);
                    rig.BodyBone.localPosition = solvedBody;
                    rig.FaceBone.localPosition = solvedFace;
                    foreach (var wait in PlayerFrames(2)) yield return wait;
                    AssertVector(rig.BodyBone.localPosition, solvedBody);
                    AssertVector(rig.FaceBone.localPosition, solvedFace);
                    AssertOwned(rig);
                    rig.Root.SetActive(false);
                    foreach (var wait in PlayerFrames(1)) yield return wait;
                    rig.Root.SetActive(true);
                    foreach (var wait in PlayerFrames(2)) yield return wait;
                    AssertOwned(rig);
                    AssertVector(rig.BodyBone.localPosition, solvedBody);
                    AssertVector(rig.FaceBone.localPosition, solvedFace);
                    AssertRetained(rig, 0.375f, 0.625f);
                    rig.BodyBone.localPosition = solvedBody;
                    rig.FaceBone.localPosition = solvedFace;
                    foreach (var wait in PlayerFrames(2)) yield return wait;
                    AssertVector(rig.BodyBone.localPosition, solvedBody);
                    AssertVector(rig.FaceBone.localPosition, solvedFace);
                }
                rig.BodyBone.localPosition = solvedBody;
                rig.FaceBone.localPosition = solvedFace;
                foreach (var wait in PlayerFrames(2)) yield return wait;
                Assert.That(rig.Body.enabled, Is.True);
                Assert.That(rig.Face.enabled, Is.True);
                AssertExpected(rig.BodyBone, true, 0.375f);
                AssertExpected(rig.FaceBone, false, 0.625f);
            }
        }

        private static System.Collections.Generic.IEnumerable<object> PlayerFrames(int count)
        {
            int before = Time.frameCount;
            double deadline = EditorApplication.timeSinceStartup + 10;
            while (Time.frameCount - before < count)
            {
                Assert.That(Application.isPlaying && !EditorApplication.isPaused, Is.True);
                Assert.That(EditorApplication.timeSinceStartup, Is.LessThan(deadline),
                    "PlayerLoop did not advance the required frames: " + before + " -> " + Time.frameCount);
                yield return null;
            }
        }

        [UnityTearDown]
        public IEnumerator LeavePlayMode()
        {
            // Also runs on failure, after using blocks have released the synthetic objects.
            if (Application.isPlaying) yield return new ExitPlayMode();
        }

        private static void Sample(Rig rig, float bodyTime, float faceTime)
        {
            rig.Body.Play(OtherState, 0, bodyTime);
            rig.Body.Update(0);
            rig.Face.Play(PoseState, 0, faceTime);
            rig.Face.Update(0);
        }

        private static void AssertRetained(Rig rig, float bodyTime, float faceTime)
        {
            rig.Body.Update(0);
            rig.Face.Update(0);
            AssertState(rig.Body, OtherState, bodyTime);
            AssertState(rig.Face, PoseState, faceTime);
            AssertExpected(rig.BodyBone, true, bodyTime);
            AssertExpected(rig.FaceBone, false, faceTime);
        }

        private static void AssertOwned(Rig rig)
        {
            AssertOwned(rig.Body);
            AssertOwned(rig.Face);
            Assert.That(rig.Ik.enabled, Is.False);
        }

        private static void AssertOwned(Animator animator)
        {
            Assert.That(animator.enabled, Is.False);
            Assert.That(animator.speed, Is.Zero);
            Assert.That(animator.fireEvents, Is.False);
            Assert.That(animator.cullingMode, Is.EqualTo(AnimatorCullingMode.AlwaysAnimate));
            Assert.That(animator.keepAnimatorStateOnDisable, Is.True);
        }

        private static void AssertState(Animator animator, string name, float time)
        {
            var state = animator.GetCurrentAnimatorStateInfo(0);
            Assert.That(state.fullPathHash, Is.EqualTo(Animator.StringToHash(name)));
            Assert.That(state.normalizedTime, Is.EqualTo(time).Within(Tolerance));
        }

        private static void AssertVector(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(Tolerance));
        }

        private static void AssertPose(Transform actual, Transform expected)
        {
            AssertVector(actual.localPosition, expected.localPosition);
            AssertVector(actual.localScale, expected.localScale);
            Assert.That(Quaternion.Angle(actual.localRotation, expected.localRotation), Is.LessThan(0.01f));
        }

        private static void AssertExpected(Transform bone, bool other, float time)
        {
            AssertVector(bone.localPosition, Vector3.Lerp(Rig.Start(other), Rig.End(other), time));
            AssertVector(bone.localScale, Vector3.Lerp(Vector3.one, new Vector3(2, 3, 4), time));
            Assert.That(Quaternion.Angle(bone.localRotation, Rig.Rotation(other)), Is.LessThan(0.01f));
        }

        private static void AssertEvents(AnimationClip clip, AnimationEvent[] expected)
        {
            var actual = clip.events;
            Assert.That(actual.Length, Is.EqualTo(expected.Length));
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.That(actual[i].time, Is.EqualTo(expected[i].time));
                Assert.That(actual[i].functionName, Is.EqualTo(expected[i].functionName));
                Assert.That(actual[i].intParameter, Is.EqualTo(expected[i].intParameter));
                Assert.That(actual[i].floatParameter, Is.EqualTo(expected[i].floatParameter));
                Assert.That(actual[i].stringParameter, Is.EqualTo(expected[i].stringParameter));
                Assert.That(actual[i].objectReferenceParameter, Is.EqualTo(expected[i].objectReferenceParameter));
                Assert.That(actual[i].messageOptions, Is.EqualTo(expected[i].messageOptions));
            }
        }

        private sealed class Rig : IDisposable
        {
            public readonly GameObject Root;
            public readonly Animator Body, Face;
            public readonly Transform BodyBone, FaceBone;
            public readonly Behaviour Ik;
            public readonly AnimatorController Controller;
            public readonly AnimationClip PoseClip, OtherClip;
            public readonly AnimationEvent[] SourceEvents;

            public Rig(Func<GameObject, AnimationEvent[]> sourceEvents = null)
            {
                Root = new GameObject("Synthetic animation ownership actor");
                PoseClip = Clip("Synthetic pose", false);
                OtherClip = Clip("Synthetic other pose", true);
                SourceEvents = sourceEvents?.Invoke(Root) ?? Array.Empty<AnimationEvent>();
                if (SourceEvents.Length > 0)
                {
                    AnimationUtility.SetAnimationEvents(PoseClip, SourceEvents);
                    AnimationUtility.SetAnimationEvents(OtherClip, SourceEvents);
                }
                Controller = new AnimatorController { name = "In-memory ownership controller" };
                Controller.AddLayer("Base Layer");
                Controller.AddParameter("Blend", AnimatorControllerParameterType.Float);
                Controller.AddParameter("Choice", AnimatorControllerParameterType.Int);
                Controller.AddParameter("Flag", AnimatorControllerParameterType.Bool);
                var machine = Controller.layers[0].stateMachine;
                var pose = machine.AddState("Pose");
                pose.motion = PoseClip;
                var other = machine.AddState("Other");
                other.motion = OtherClip;
                machine.defaultState = pose;
                Body = NewAnimator("Body", out BodyBone);
                Face = NewAnimator("Face", out FaceBone);
                // A harmless native Behaviour exercises the explicit IK seam without needing
                // an actual biped skeleton, solver initialization or game assets.
                Ik = Root.AddComponent<Light>();
            }

            private Animator NewAnimator(string name, out Transform bone)
            {
                var target = new GameObject(name);
                target.transform.SetParent(Root.transform, false);
                bone = new GameObject("bone").transform;
                bone.SetParent(target.transform, false);
                var animator = target.AddComponent<Animator>();
                animator.runtimeAnimatorController = Controller;
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.fireEvents = false;
                animator.speed = 0;
                animator.Update(0);
                return animator;
            }

            public static Vector3 Start(bool other) => other ? new Vector3(-6, 4, 2) : new Vector3(2, -3, 4);
            public static Vector3 End(bool other) => other ? new Vector3(-2, 8, -6) : new Vector3(10, 5, -4);
            public static Quaternion Rotation(bool other) => Quaternion.Euler(0, other ? 75 : 30, 0);

            private static AnimationClip Clip(string name, bool other)
            {
                // All curves and times are synthetic fixture data, not game constants.
                var clip = new AnimationClip { name = name, frameRate = 30 };
                Vector3 start = Start(other), end = End(other);
                Quaternion rotation = Rotation(other);
                string[] axes = { "x", "y", "z", "w" };
                for (int i = 0; i < 3; i++)
                {
                    clip.SetCurve("bone", typeof(Transform), "m_LocalPosition." + axes[i],
                        AnimationCurve.Linear(0, start[i], 2, end[i]));
                    clip.SetCurve("bone", typeof(Transform), "m_LocalScale." + axes[i],
                        AnimationCurve.Linear(0, 1, 2, i + 2));
                }
                for (int i = 0; i < 4; i++)
                    clip.SetCurve("bone", typeof(Transform), "m_LocalRotation." + axes[i],
                        AnimationCurve.Constant(0, 2, rotation[i]));
                return clip;
            }

            public void Dispose()
            {
                if (Root != null) Object.DestroyImmediate(Root);
                if (Controller != null)
                {
                    foreach (var layer in Controller.layers)
                    {
                        foreach (var state in layer.stateMachine.states) Object.DestroyImmediate(state.state);
                        Object.DestroyImmediate(layer.stateMachine);
                    }
                    Object.DestroyImmediate(Controller);
                }
                if (PoseClip != null) Object.DestroyImmediate(PoseClip);
                if (OtherClip != null) Object.DestroyImmediate(OtherClip);
            }
        }
    }
}
