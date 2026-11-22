using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Gallop;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AnimationId = GachaEyeHighlight.AnimationId;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic fixtures, not authored game timings/poses. Transform/Playable tests
    // require Unity; compiling them offline is NOT an engine test run.
    public class GachaEyeWaitTests
    {
        const float Tolerance = 0.0001f;
        const string BigKey = "eye_big_info_l";
        static readonly string[] Keys =
        {
            "eye_base_info_l", BigKey, "eye_small_info_l", "eye_base_info_r",
            "eye_big_info_r", "eye_small_info_r", "eye_kira_info"
        };
        static readonly string[] Nodes =
        {
            "Eye_base_info_L", "Eye_big_info_L", "Eye_small_info_L", "Eye_base_info_R",
            "Eye_big_info_R", "Eye_small_info_R", "Eye_kira_info"
        };
        readonly List<Object> objects = new List<Object>();
        readonly List<GachaEyeHighlight> controllers = new List<GachaEyeHighlight>();
        readonly List<GachaCharacterSampler> characterSamplers = new List<GachaCharacterSampler>();
        readonly List<AnimatorController> animatorControllers = new List<AnimatorController>();

        sealed class Rig
        {
            public GameObject Root;
            public Transform Control;
            public readonly Transform[] Parts = new Transform[Keys.Length];
            public Transform Big => Parts[1];
            public GachaEyeHighlight Eyes;
        }

        GameObject New(string name, Transform parent = null)
        {
            var go = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave };
            if (parent != null) go.transform.SetParent(parent, false);
            objects.Add(go);
            return go;
        }

        AnimationClip Clip(string name)
        {
            var clip = new AnimationClip { name = name, hideFlags = HideFlags.HideAndDontSave };
            objects.Add(clip);
            void Curve(string property, float from, float to)
                => AnimationUtility.SetEditorCurve(clip,
                    EditorCurveBinding.FloatCurve(Nodes[1], typeof(Transform), property),
                    AnimationCurve.Linear(0, from, 4, to));
            Curve("m_LocalPosition.x", 0.1f, 0.5f);
            Curve("m_LocalPosition.z", 0.4f, 0.8f);
            Curve("m_LocalScale.x", 2, 6);
            // Deliberately non-looping: the helper must not invent a looping policy.
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = false;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return clip;
        }

        Rig MakeRig()
        {
            var rig = new Rig { Root = New("Synthetic gacha eye wait") };
            var holder = rig.Root.AddComponent<AssetHolder>();
            holder._assetTable = new AssetTable { list = new List<StringObjectPair>() };
            var root = New("Eyes", rig.Root.transform).transform;
            for (int i = 0; i < Keys.Length; i++)
            {
                var node = New(Nodes[i], root).transform;
                node.localPosition = new Vector3(0.02f, -0.03f, 0);
                node.localScale = new Vector3(1, 0.2f, 0.3f);
                rig.Parts[i] = node;
                holder._assetTable.list.Add(new StringObjectPair { Key = Keys[i], Value = node });
            }
            rig.Control = New("Cheek_Ctrl", rig.Root.transform).transform;
            rig.Eyes = new GachaEyeHighlight(holder, rig.Control, Array.Empty<Renderer>());
            controllers.Add(rig.Eyes);
            rig.Eyes.ConfigureAnimations(Clip("Synthetic eye00"), Clip("Synthetic eye01"),
                new Dictionary<int, Vector2>
                {
                    [(int)AnimationId.Teary] = new Vector2(1, 1),
                    [(int)AnimationId.Twinkle] = new Vector2(1, 1)
                });
            return rig;
        }

        static void WriteRawEyes(Rig rig)
        {
            for (int i = 0; i < rig.Parts.Length; i++)
            {
                rig.Parts[i].localPosition = new Vector3(0.06f + i * 0.01f, -0.08f, 1.4f);
                rig.Parts[i].localScale = new Vector3(0.5f, 0.6f + i * 0.01f, 0.7f);
                rig.Parts[i].localRotation = Quaternion.Euler(10 + i, 20, 30);
            }
        }

        static void NormalFrame(Rig rig, Action driven, float modelDelta = 0, float interpolationDelta = 0)
        {
            rig.Eyes.ApplyTimeline(new TimelineKeyCharacterMotionData(), 0);
            rig.Eyes.AdvanceAnimation(modelDelta);
            rig.Eyes.BeforeDrivenKeys(interpolationDelta);
            driven();
            rig.Eyes.AfterDrivenKeys(true);
        }

        static void AssertVector(Vector3 actual, Vector3 expected)
            => Assert.That(Vector3.Distance(actual, expected), Is.LessThan(Tolerance));

        static void SetPrivate(object target, string name, object value)
            => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

        // Exercise REAL ChangeMorph/FacialReset/ProcessMorph, not a guessed subtraction
        // of BeforeDrivenKeys' sampled eye pose. No scene or bundle initialization.
        FaceDrivenKeyTarget FacialResetRig(Rig rig, float baseScale)
        {
            var face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            objects.Add(face);
            face.Container = rig.Root.AddComponent<UmaContainerCharacter>();
            face.Container.EnablePhysics = false;
            foreach (string field in new[]
            {
                "BaseLEarMorph", "BaseREarMorph", "BaseLEyeBrowMorph", "BaseREyeBrowMorph",
                "BaseLEyeMorph", "BaseREyeMorph", "BaseMouthMorph"
            }) SetPrivate(face, field, new FacialMorph { trsArray = new List<TrsArray>() });
            SetPrivate(face, "BaseLEyeMorph", new FacialMorph
            {
                trsArray = new List<TrsArray>
                {
                    new TrsArray { transform = rig.Big, _position = new Vector3(0.02f, -0.03f, 0.04f),
                        _scale = new Vector3(baseScale, 0.7f, 0.8f), _rotation = new Vector3(10, 20, 30) }
                }
            });
            face.EyeMorphs.Add(new FacialMorph
            {
                weight = 0.5f,
                trsArray = new List<TrsArray>
                {
                    new TrsArray { transform = rig.Big, _position = new Vector3(0.08f, -0.04f, 0.12f),
                        _scale = new Vector3(0.2f, 0.4f, 0.6f), _rotation = new Vector3(6, 8, 10) }
                }
            });
            return face;
        }

        [TearDown]
        public void Cleanup()
        {
            foreach (var sampler in characterSamplers) sampler.Dispose();
            characterSamplers.Clear();
            foreach (var eyes in controllers) eyes.Dispose();
            controllers.Clear();
            for (int i = objects.Count - 1; i >= 0; i--)
                if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            objects.Clear();
            foreach (var controller in animatorControllers)
            {
                foreach (var layer in controller.layers)
                {
                    foreach (var state in layer.stateMachine.states) Object.DestroyImmediate(state.state);
                    Object.DestroyImmediate(layer.stateMachine);
                }
                Object.DestroyImmediate(controller);
            }
            animatorControllers.Clear();
        }

        [TestCase(1f)]
        [TestCase(2f)]
        public void HeldCutAdvancesIndependentModelAndInterpolationClocks(float eyeSpeed)
        {
            var rig = MakeRig();
            rig.Eyes.PlayAnimation(AnimationId.Teary, false, eyeSpeed);
            NormalFrame(rig, () => WriteRawEyes(rig));
            const float heldFacialTime = 3.25f;
            for (int i = 1; i <= 4; i++)
            {
                rig.Eyes.RefreshHeldFrame(new TimelineKeyCharacterMotionData(), heldFacialTime, 0.1f, 0.05f, true);
                float modelTime = i * 0.1f * eyeSpeed;
                float ratio = i * 0.05f;
                Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(modelTime).Within(Tolerance));
                Assert.That(rig.Eyes.InterpolationRatio, Is.EqualTo(ratio).Within(Tolerance));
                var value = rig.Eyes.GetParameter(BigKey);
                Assert.That(value.x, Is.EqualTo(7).Within(Tolerance));
                Assert.That(value.y, Is.EqualTo(8).Within(Tolerance));
                Assert.That(value.w, Is.EqualTo(Mathf.Lerp(1, 2 + modelTime, ratio)).Within(Tolerance));
                Assert.That(value.z, Is.EqualTo(GachaEyeHighlight.MakeParameter(
                    new Vector3(0, 0, (0.4f + modelTime * 0.1f) * ratio), Vector3.one).z).Within(Tolerance));
            }
        }

        [Test]
        public void ResetMarkedHeldKeyRunsEveryFrameWithoutRearmingLocator()
        {
            var rig = MakeRig();
            rig.Control.localPosition = new Vector3(0, 0, 0.01f);
            NormalFrame(rig, () => WriteRawEyes(rig));
            var key = new TimelineKeyCharacterMotionData { ResetEyeHighlightAnimation = true };
            for (int i = 0; i < 3; i++)
            {
                rig.Eyes.PlayAnimation(AnimationId.Teary, true);
                rig.Eyes.RefreshHeldFrame(key, 0.75f, 0.25f, 0.1f, true);
                Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
                Assert.That(rig.Eyes.AnimationTime, Is.Zero);
                Assert.That(rig.Eyes.IsInterpolating, Is.False);
                Assert.That(rig.Big.localPosition.x, Is.EqualTo(0.07f).Within(Tolerance));
            }
        }

        [Test]
        public void FixedTimeFlagOverwritesEveryHeldFrameBeforeModelDeltaIsAdded()
        {
            var rig = MakeRig();
            rig.Eyes.PlayAnimation(AnimationId.Teary, true, 2);
            NormalFrame(rig, () => WriteRawEyes(rig));
            var key = new TimelineKeyCharacterMotionData { IsNeedUpdateEyeHighlightFromTimeline = true };
            for (int i = 0; i < 4; i++)
            {
                rig.Eyes.RefreshHeldFrame(key, 1.25f, 0.125f, 0.05f, true, timeScale: 2);
                Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(2.75f).Within(Tolerance));
                Assert.That(rig.Eyes.GetParameter(BigKey).w, Is.EqualTo(4.75f).Within(Tolerance));
            }
            rig.Eyes.RefreshHeldFrame(new TimelineKeyCharacterMotionData(), 1.25f, 0.125f, 0.05f, true);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(3).Within(Tolerance));
        }

        [Test]
        public void TimelineWritePrecedesOneShotCompletionCheck()
        {
            var rig = MakeRig();
            rig.Eyes.PlayAnimation(AnimationId.Twinkle, true);
            NormalFrame(rig, () => WriteRawEyes(rig));
            rig.Eyes.SetAnimationTime(4);
            rig.Eyes.RefreshHeldFrame(new TimelineKeyCharacterMotionData
                { IsNeedUpdateEyeHighlightFromTimeline = true }, 0.5f, 0.25f, 0, true);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.75f).Within(Tolerance));
        }

        [Test]
        public void HeldAbsoluteEndTimeCompletesShotAndHeldLocatorDoesNotRestartIt()
        {
            var rig = MakeRig();
            rig.Control.localPosition = new Vector3(0, 0, 0.02f);
            NormalFrame(rig, () => WriteRawEyes(rig));
            rig.Eyes.RefreshHeldFrame(null, 0, 0.25f, 1.1f, true);
            var key = new TimelineKeyCharacterMotionData { IsNeedUpdateEyeHighlightFromTimeline = true };
            for (int i = 0; i < 3; i++)
            {
                rig.Eyes.RefreshHeldFrame(key, 4, 0.25f, 0.1f, true);
                Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.NoAnim));
            }
        }

        [Test]
        public void RequestIsRewrittenEachHeldFrameButOnlySeedsNewLocatorEdges()
        {
            var rig = MakeRig();
            NormalFrame(rig, () => WriteRawEyes(rig));
            var key = new TimelineKeyCharacterMotionData { IsEyeHighlightPlayTime = true };
            rig.Control.localPosition = new Vector3(0, 0, 0.01f);
            rig.Eyes.RefreshHeldFrame(key, 0.75f, 0.25f, 0.1f, true);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.75f)); // selection AFTER publish/advance
            Assert.That(rig.Eyes.GetParameter(BigKey).w, Is.EqualTo(1));
            rig.Eyes.RefreshHeldFrame(key, 0.75f, 0.25f, 0.1f, true);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(1));
            rig.Eyes.RefreshHeldFrame(key, 0.75f, 0.25f, 0.1f, true);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(1.25f));
            rig.Control.localPosition = new Vector3(0, 0, 0.02f);
            rig.Eyes.RefreshHeldFrame(key, 0.75f, 0.25f, 0.1f, true);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.75f));
            // Without another timeline evaluation, After's consumed request is zero.
            rig.Control.localPosition = new Vector3(0, 0, 0.01f);
            rig.Eyes.BeforeDrivenKeys();
            rig.Eyes.ReapplyHeldDrivenKeys();
            rig.Eyes.AfterDrivenKeys(true);
            Assert.That(rig.Eyes.AnimationTime, Is.Zero);
        }

        [TestCase(0f)]
        [TestCase(5f)]
        public void FirstRequestPublishesOldPoseThenSamplesIncludingZeroOrLateStart(float start)
        {
            var rig = MakeRig();
            rig.Control.localPosition = new Vector3(0, 0, 0.02f);
            var key = new TimelineKeyCharacterMotionData { IsEyeHighlightPlayTime = true };
            rig.Eyes.RefreshHeldFrame(key, start, 0, 0, true);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(start));
            Assert.That(rig.Eyes.GetParameter(BigKey).w, Is.EqualTo(1));
            rig.Eyes.RefreshHeldFrame(key, start, 0, 1.1f, true);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(rig.Eyes.GetParameter(BigKey).w, Is.EqualTo(start == 0 ? 2 : 6).Within(Tolerance));
            rig.Eyes.RefreshHeldFrame(key, start, 0.25f, 0.1f, true);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(start >= 4 ? AnimationId.NoAnim : AnimationId.Twinkle));
            if (start == 0) Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.25f));
        }

        [TestCase(0.6f)]
        [TestCase(8f)]
        public void CachedRawPoseMatchesRealFacialResetWithoutDoubleBlending(float baseScale)
        {
            var held = MakeRig();
            var normal = MakeRig();
            var heldFace = FacialResetRig(held, baseScale);
            var normalFace = FacialResetRig(normal, baseScale);
            foreach (var rig in new[] { held, normal }) rig.Eyes.PlayAnimation(AnimationId.Teary);
            NormalFrame(held, heldFace.ChangeMorph, 0, 0.1f);
            NormalFrame(normal, normalFace.ChangeMorph, 0, 0.1f);
            var rawPosition = new Vector3(0.06f, -0.05f, 0.1f);
            var rawScale = new Vector3(baseScale + 0.1f, 0.9f, 1.1f);
            var rawRotation = held.Big.localRotation;
            AssertVector(held.Big.localPosition, rawPosition);
            AssertVector(held.Big.localScale, rawScale);
            Assert.That(held.Eyes.GetParameter(BigKey).w, Is.Not.EqualTo(rawScale.x));
            for (int frame = 0; frame < 10; frame++)
            {
                held.Eyes.RefreshHeldFrame(null, 2, 0.125f, 0.125f, true);
                NormalFrame(normal, normalFace.ChangeMorph, 0.125f, 0.125f);
                AssertVector(held.Big.localPosition, rawPosition);
                AssertVector(held.Big.localScale, rawScale);
                Assert.That(Quaternion.Angle(held.Big.localRotation, rawRotation), Is.LessThan(0.01f));
                for (int i = 0; i < Keys.Length; i++)
                    Assert.That(Vector4.Distance(held.Eyes.GetParameter(Keys[i]), normal.Eyes.GetParameter(Keys[i])),
                        Is.LessThan(Tolerance), Keys[i] + " frame " + frame);
            }
        }

        [Test]
        public void CallbackReappliesAdditiveInputAgainstFreshPoseRatherThanCachedAbsolutePose()
        {
            var rig = MakeRig();
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            NormalFrame(rig, () => WriteRawEyes(rig));
            int calls = 0;
            for (int frame = 1; frame <= 4; frame++)
            {
                float time = frame * 0.25f;
                rig.Eyes.RefreshHeldFrame(null, 3, 0.25f, 0, true, () =>
                {
                    calls++;
                    Assert.That(rig.Big.localScale.x, Is.EqualTo(2 + time).Within(Tolerance));
                    Assert.That(rig.Big.localPosition.x, Is.EqualTo(0.1f + time * 0.1f).Within(Tolerance));
                    rig.Big.localPosition += new Vector3(0.03f, 0, 0);
                    rig.Big.localScale += new Vector3(0.5f, 0, 0);
                });
                Assert.That(rig.Eyes.GetParameter(BigKey).w, Is.EqualTo(2.5f + time).Within(Tolerance));
                Assert.That(rig.Big.localPosition.x, Is.EqualTo(0.13f + time * 0.1f).Within(Tolerance));
            }
            Assert.That(calls, Is.EqualTo(4));
        }

        [Test]
        public void CacheReplaysAllRawComponentsAndNeverTouchesOtherBonesOrSpringState()
        {
            var rig = MakeRig();
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            NormalFrame(rig, () => WriteRawEyes(rig));
            var body = New("Body", rig.Root.transform).transform;
            var ear = New("Ear", rig.Root.transform).transform;
            var unrelated = New(Nodes[1], rig.Root.transform).transform; // same name, NOT an eye binding
            var animator = body.gameObject.AddComponent<Animator>();
            animator.speed = 0.7f;
            foreach (var node in new[] { rig.Root.transform, body, ear, unrelated })
            {
                node.localPosition = new Vector3(8, 9, 10);
                node.localScale = new Vector3(2, 3, 4);
                node.localRotation = Quaternion.Euler(20, 30, 40);
            }
            var particle = new DynamicBone.Particle
            {
                m_Transform = ear, m_InitLocalPosition = Vector3.up,
                m_InitLocalRotation = Quaternion.Euler(2, 3, 4),
                m_Position = new Vector3(5, 6, 7), m_PrevPosition = new Vector3(1, 2, 3)
            };
            for (int frame = 0; frame < 3; frame++)
            {
                rig.Eyes.RefreshHeldFrame(null, 0, 0.25f, 0.1f, true);
                rig.Eyes.ReapplyHeldDrivenKeys(); // idempotent: must not add the pose twice
                for (int i = 0; i < rig.Parts.Length; i++)
                {
                    AssertVector(rig.Parts[i].localPosition, new Vector3(0.06f + i * 0.01f, -0.08f, 1.4f));
                    AssertVector(rig.Parts[i].localScale, new Vector3(0.5f, 0.6f + i * 0.01f, 0.7f));
                    Assert.That(Quaternion.Angle(rig.Parts[i].localRotation, Quaternion.Euler(10 + i, 20, 30)), Is.LessThan(0.01f));
                }
            }
            foreach (var node in new[] { rig.Root.transform, body, ear, unrelated })
            {
                AssertVector(node.localPosition, new Vector3(8, 9, 10));
                AssertVector(node.localScale, new Vector3(2, 3, 4));
                Assert.That(Quaternion.Angle(node.localRotation, Quaternion.Euler(20, 30, 40)), Is.LessThan(0.01f));
            }
            Assert.That(animator.speed, Is.EqualTo(0.7f));
            Assert.That(particle.m_Transform, Is.SameAs(ear));
            AssertVector(particle.m_InitLocalPosition, Vector3.up);
            Assert.That(Quaternion.Angle(particle.m_InitLocalRotation, Quaternion.Euler(2, 3, 4)), Is.LessThan(0.01f));
            AssertVector(particle.m_Position, new Vector3(5, 6, 7));
            AssertVector(particle.m_PrevPosition, new Vector3(1, 2, 3));
        }

        [Test]
        public void ReplayResetInvalidatesCacheButAnimationResetKeepsHeldFacialInput()
        {
            var rig = MakeRig();
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            NormalFrame(rig, () => WriteRawEyes(rig));
            rig.Eyes.ResetAnimation();
            rig.Eyes.BeforeDrivenKeys();
            rig.Eyes.ReapplyHeldDrivenKeys();
            Assert.That(rig.Big.localScale.x, Is.EqualTo(0.5f));
            rig.Eyes.Reset();
            rig.Eyes.PlayAnimation(AnimationId.Teary, true);
            rig.Eyes.AdvanceAnimation(0);
            rig.Eyes.BeforeDrivenKeys();
            rig.Eyes.ReapplyHeldDrivenKeys();
            Assert.That(rig.Big.localScale.x, Is.EqualTo(2).Within(Tolerance));
            Assert.That(rig.Big.localPosition.x, Is.EqualTo(0.1f).Within(Tolerance));
        }

        [Test]
        public void HelperAnimationPauseStillAllowsTimelineSeekAndInterpolationButDefersLocator()
        {
            var rig = MakeRig();
            rig.Eyes.PlayAnimation(AnimationId.Teary);
            NormalFrame(rig, () => WriteRawEyes(rig));
            rig.Eyes.IsPaused = true; // native animation pause, NOT the viewer UI pause
            rig.Control.localPosition = new Vector3(0, 0, 0.02f);
            rig.Eyes.RefreshHeldFrame(null, 0, 0.5f, 0.2f, true);
            Assert.That(rig.Eyes.AnimationTime, Is.Zero);
            Assert.That(rig.Eyes.InterpolationRatio, Is.EqualTo(0.2f).Within(Tolerance));
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Teary));
            rig.Eyes.RefreshHeldFrame(new TimelineKeyCharacterMotionData
                { IsNeedUpdateEyeHighlightFromTimeline = true }, 0.75f, 0.5f, 0.2f, true);
            Assert.That(rig.Eyes.AnimationTime, Is.EqualTo(0.75f));
            Assert.That(rig.Eyes.InterpolationRatio, Is.EqualTo(0.4f).Within(Tolerance));
            rig.Eyes.IsPaused = false;
            rig.Eyes.RefreshHeldFrame(null, 0, 0, 0, true);
            Assert.That(rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
        }

        sealed class PlaybackActor
        {
            public Rig Rig;
            public UmaContainerCharacter Character;
            public GachaCharacterSampler Sampler;
            public TimelineKeyCharacterMotionData Motion;
            public TimelineCharacterGroupData Group;
        }

        PlaybackActor MakePlaybackActor()
        {
            // Real Animators/controllers and the production sampler; no uninitialized
            // sampler/session objects and no bundles, asset files or loader singletons.
            var rig = MakeRig();
            rig.Eyes.Dispose();
            var character = rig.Root.AddComponent<UmaContainerCharacter>();
            character.EnablePhysics = false;
            character.Head = rig.Root;
            var face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            objects.Add(face);
            face.Container = character;
            face.DrivenKeyLocator = rig.Root.transform;
            character.FaceDrivenKeyTarget = face;
            var controller = new AnimatorController { name = "Synthetic eye playback controller" };
            animatorControllers.Add(controller);
            foreach (string layer in new[] { "Body", "Unused", "Position" }) controller.AddLayer(layer);
            var body = Clip("clip_2");
            var position = Clip("clip_p");
            var state = controller.layers[0].stateMachine.AddState("motion_2");
            state.motion = body;
            controller.layers[0].stateMachine.defaultState = state;
            state = controller.layers[2].stateMachine.AddState("motion_p");
            state.motion = position;
            controller.layers[2].stateMachine.defaultState = state;
            character.UmaAnimator = New("Body animator", rig.Root.transform).AddComponent<Animator>();
            var overrides = new AnimatorOverrideController(controller);
            objects.Add(overrides);
            character.OverrideController = overrides;
            character.UmaAnimator.runtimeAnimatorController = overrides;
            character.UmaAnimator.Update(0);
            var sampler = new GachaCharacterSampler(character);
            characterSamplers.Add(sampler);
            rig.Eyes = sampler.EyeHighlight;
            // Constructor bound the actual head/control. A null driven target now isolates
            // the ordering under test; held cache tests above cover actual FacialReset input.
            character.FaceDrivenKeyTarget = null;
            rig.Eyes.ConfigureAnimations(Clip("Playback eye00"), Clip("Playback eye01"),
                new Dictionary<int, Vector2>
                {
                    [(int)AnimationId.Teary] = new Vector2(1, 1),
                    [(int)AnimationId.Twinkle] = new Vector2(1, 1)
                });
            var facial = ScriptableObject.CreateInstance<DrivenKeyAnimation>();
            objects.Add(facial);
            facial.clip = Clip("Playback facial clock");
            var motion = new TimelineKeyCharacterMotionData { _playSpeed = 1, _facialClip = facial };
            var group = new TimelineCharacterGroupData
            {
                _characterKeys = new TimelineKeyCharacterDataList(),
                _characterMotionKeys = new TimelineKeyCharacterMotionDataList()
            };
            group._characterKeys.thisList.Add(new TimelineKeyCharacterData { _visible = true, IsEyePupli = true });
            group._characterMotionKeys.thisList.Add(motion);
            return new PlaybackActor { Rig = rig, Character = character, Sampler = sampler, Motion = motion, Group = group };
        }

        static void PublishActor(PlaybackActor actor, float time)
        {
            actor.Sampler.Sample(actor.Motion, time);
            WriteRawEyes(actor.Rig);
            actor.Sampler.ApplyEyeParameters(true);
        }

        GachaReplaySession WaitingSession(params PlaybackActor[] actors)
        {
            var session = New("Eye wait session").AddComponent<GachaReplaySession>();
            var type = typeof(GachaReplaySession);
            var cutType = type.GetNestedType("Cut", BindingFlags.NonPublic);
            var actorType = type.GetNestedType("Actor", BindingFlags.NonPublic);
            var rigType = type.GetNestedType("ActorRig", BindingFlags.NonPublic);
            var cut = Activator.CreateInstance(cutType, true);
            var sheet = ScriptableObject.CreateInstance<CutInTimelineWorkSheet>();
            objects.Add(sheet);
            sheet._eventKeys = new TimelineKeyEventDataList();
            sheet._eventKeys.thisList.Add(new TimelineKeyEventData
            {
                eventList = new List<EventData> { new EventData { eventId = 99,
                    serializedParamter = "{\"StringParam\":\"EyeWaitFixture\",\"FloatParam\":0}" } }
            });
            var spec = (GachaPreviewCut)Activator.CreateInstance(typeof(GachaPreviewCut),
                BindingFlags.NonPublic | BindingFlags.Instance, null,
                new object[] { 0, GachaPreviewPhase.CharacterReveal, -1, "fixture", 0, 0 }, null);
            cutType.GetField("Spec").SetValue(cut, spec);
            cutType.GetField("Sheet").SetValue(cut, sheet);
            cutType.GetField("Duration").SetValue(cut, 8f);
            var cutActors = (IList)cutType.GetField("Actors").GetValue(cut);
            foreach (var actor in actors)
            {
                var rig = Activator.CreateInstance(rigType, true);
                rigType.GetField("Character").SetValue(rig, actor.Character);
                rigType.GetField("Sampler").SetValue(rig, actor.Sampler);
                var binding = Activator.CreateInstance(actorType, true);
                actorType.GetField("Group").SetValue(binding, actor.Group);
                actorType.GetField("Rig").SetValue(binding, rig);
                cutActors.Add(binding);
            }
            ((IList)type.GetField("_cuts", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(session)).Add(cut);
            SetPrivate(session, "_currentCut", 0);
            SetPrivate(session, "<TimeSeconds>k__BackingField", 1.25f);
            SetPrivate(session, "<IsWaiting>k__BackingField", true);
            return session;
        }

        static void ReleaseFixtureSession(GachaReplaySession session)
        {
            // The fixture, not the session loader, owns these actors and worksheets.
            ((IList)typeof(GachaReplaySession).GetField("_cuts", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(session)).Clear();
            session.Stop();
        }

        [Test]
        public void ProductionSamplerWritesTimelineBeforeCompletionAndModelAdvance()
        {
            var actor = MakePlaybackActor();
            actor.Sampler.Sample(actor.Motion, 0);
            actor.Rig.Eyes.PlayAnimation(AnimationId.Twinkle, true);
            actor.Rig.Eyes.SetAnimationTime(4);
            actor.Motion.IsNeedUpdateEyeHighlightFromTimeline = true;
            actor.Sampler.Sample(actor.Motion, 0.5f, 0.25f, 0.1f);
            WriteRawEyes(actor.Rig);
            actor.Sampler.ApplyEyeParameters(true);
            Assert.That(actor.Rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Twinkle));
            Assert.That(actor.Rig.Eyes.AnimationTime, Is.EqualTo(0.75f).Within(Tolerance));
            Assert.That(actor.Rig.Eyes.GetParameter(BigKey).w, Is.EqualTo(2.75f).Within(Tolerance));
        }

        [TestCase(0.5f)]
        [TestCase(2f)]
        public void RealSessionWaitRefreshesOnlyCurrentVisiblePreparedEyesAndPauseFreezesThem(float speed)
        {
            var active = MakePlaybackActor();
            var hidden = MakePlaybackActor();
            var notVisible = MakePlaybackActor();
            var unprepared = MakePlaybackActor();
            var otherCut = MakePlaybackActor();
            foreach (var actor in new[] { active, hidden, notVisible, unprepared, otherCut })
            {
                actor.Rig.Eyes.PlayAnimation(AnimationId.Teary);
                PublishActor(actor, 1.25f);
            }
            hidden.Rig.Root.SetActive(false);
            notVisible.Group._characterKeys.thisList[0]._visible = false;
            unprepared.Rig.Eyes.Dispose();
            var session = WaitingSession(active, hidden, notVisible, unprepared);
            session.SetSpeed(speed);
            int commands = 0;
            session.PresentationCommand += (_, __, ___) => commands++;
            var body = active.Character.UmaAnimator;
            body.transform.localPosition = new Vector3(8, 9, 10);
            // A full ProcessLocator would dereference this intentionally uninitialized
            // driven target; a spring solve would consume the pending reset marker.
            var forbiddenFace = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            objects.Add(forbiddenFace);
            active.Character.FaceDrivenKeyTarget = forbiddenFace;
            SetPrivate(active.Sampler, "_resetSprings", true);
            try
            {
                session.Advance(0.1f);
                Assert.That(session.Error, Is.Empty);
                Assert.That(active.Rig.Eyes.AnimationTime, Is.EqualTo(0.1f * speed).Within(Tolerance));
                Assert.That(active.Rig.Eyes.InterpolationRatio, Is.EqualTo(0.1f).Within(Tolerance));
                Assert.That(active.Rig.Eyes.GetParameter(BigKey).w,
                    Is.EqualTo(Mathf.Lerp(1, 2 + 0.1f * speed, 0.1f)).Within(Tolerance));
                AssertVector(active.Rig.Big.localPosition, new Vector3(0.07f, -0.08f, 1.4f));
                foreach (var actor in new[] { hidden, notVisible, otherCut })
                    Assert.That(actor.Rig.Eyes.AnimationTime, Is.Zero);
                Assert.That(session.TimeSeconds, Is.EqualTo(1.25f));
                Assert.That(session.PresentationSeconds, Is.EqualTo(0.1f * speed).Within(Tolerance));
                Assert.That(body.enabled, Is.False);
                AssertVector(body.transform.localPosition, new Vector3(8, 9, 10));
                Assert.That(active.Sampler.ConsumeSpringReset(), Is.True);
                session.PlayPause();
                session.Advance(2);
                Assert.That(active.Rig.Eyes.AnimationTime, Is.EqualTo(0.1f * speed).Within(Tolerance));
                Assert.That(active.Rig.Eyes.InterpolationRatio, Is.EqualTo(0.1f).Within(Tolerance));
                session.PlayPause();
                session.Advance(0.1f);
                Assert.That(active.Rig.Eyes.AnimationTime, Is.EqualTo(0.2f * speed).Within(Tolerance));
                Assert.That(active.Rig.Eyes.InterpolationRatio, Is.EqualTo(0.2f).Within(Tolerance));
                Assert.That(commands, Is.EqualTo(1));
                Assert.That(session.IsWaiting, Is.True);
            }
            finally { ReleaseFixtureSession(session); }
        }

        [Test]
        public void RealSessionWaitKeepsFacialFixedTimeAndRefreshesBeforeVoiceCompletion()
        {
            var actor = MakePlaybackActor();
            actor.Rig.Eyes.PlayAnimation(AnimationId.Teary, true, 2);
            actor.Motion._facialClipHeadTime = new KeyFloat { _isValid = true, _value = 0.25f };
            actor.Motion._facialClipPlaySpeed = new KeyFloat { _isValid = true, _value = 1.5f };
            actor.Motion.IsNeedUpdateEyeHighlightFromTimeline = true;
            PublishActor(actor, 1.25f); // Native facial fixed time is (1.25-.25)*1.5 = 1.5.
            var session = WaitingSession(actor);
            session.SetSpeed(2);
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    session.Advance(0.125f);
                    Assert.That(session.Error, Is.Empty);
                    Assert.That(actor.Rig.Eyes.AnimationTime, Is.EqualTo(2).Within(Tolerance));
                    Assert.That(session.TimeSeconds, Is.EqualTo(1.25f));
                }
                actor.Motion.IsNeedUpdateEyeHighlightFromTimeline = false;
                SetPrivate(session, "_waitingForVoice", true); // No pending voice: completes this tick.
                session.Advance(0.125f);
                Assert.That(actor.Rig.Eyes.AnimationTime, Is.EqualTo(2.5f).Within(Tolerance));
                Assert.That(session.IsWaiting, Is.False);
                Assert.That(session.IsPlaying, Is.True);
            }
            finally { ReleaseFixtureSession(session); }
        }

        sealed class PlayingSessionFixture : IDisposable
        {
            public readonly GachaReplaySession Session;
            public readonly float WaitTime, StartTime;
            readonly UmaViewerBuilder previousBuilder;
            readonly GachaPresentation presentation;
            readonly CharacterSpringOwner springs;

            public PlayingSessionFixture(GachaEyeWaitTests owner, PlaybackActor actor, float prefix = 0.04f,
                float precedingCutDuration = 0)
            {
                previousBuilder = UmaViewerBuilder.Instance;
                UmaViewerBuilder.Instance = owner.New("Eye boundary fixture builder").AddComponent<UmaViewerBuilder>();
                Session = owner.WaitingSession(actor);
                var cuts = (IList)typeof(GachaReplaySession).GetField("_cuts", BindingFlags.Instance | BindingFlags.NonPublic)
                    .GetValue(Session);
                var cut = cuts[0];
                var cutType = cut.GetType();
                var sheet = (CutInTimelineWorkSheet)cutType.GetField("Sheet").GetValue(cut);
                sheet._cameraMotionKeys = new TimelineKeyCameraMotionDataList();
                sheet._cameraParamKeys = new TimelineKeyCameraParamDataList();
                sheet._characterList.Add(actor.Group);
                int waitFrame = precedingCutDuration > 0 ? 3 : 30;
                WaitTime = precedingCutDuration + GachaTimelineMath.Seconds(waitFrame);
                StartTime = (precedingCutDuration > 0 ? precedingCutDuration : WaitTime) - prefix;
                sheet._eventKeys.thisList.Add(new TimelineKeyEventData { _frame = waitFrame,
                    eventList = new List<EventData> { new EventData { eventId = 7 } } });
                cutType.GetField("Entry").SetValue(cut, new UmaDatabaseEntry { Name = "fixture" });
                var binding = ((IList)cutType.GetField("Actors").GetValue(cut))[0];
                var rig = binding.GetType().GetField("Rig").GetValue(binding);
                springs = new CharacterSpringOwner(actor.Character);
                rig.GetType().GetField("SpringOwner").SetValue(rig, springs);
                ((IList)typeof(GachaReplaySession).GetField("_actors", BindingFlags.Instance | BindingFlags.NonPublic)
                    .GetValue(Session)).Add(rig);
                if (precedingCutDuration > 0)
                {
                    // Preserve the existing cut-boundary substep/reset semantics. The final
                    // wait budget must exclude time already consumed before this boundary.
                    var preceding = Activator.CreateInstance(cutType, true);
                    var precedingSheet = ScriptableObject.CreateInstance<CutInTimelineWorkSheet>();
                    owner.objects.Add(precedingSheet);
                    precedingSheet._eventKeys = new TimelineKeyEventDataList();
                    precedingSheet._cameraMotionKeys = new TimelineKeyCameraMotionDataList();
                    precedingSheet._cameraParamKeys = new TimelineKeyCameraParamDataList();
                    cutType.GetField("Spec").SetValue(preceding, cutType.GetField("Spec").GetValue(cut));
                    cutType.GetField("Sheet").SetValue(preceding, precedingSheet);
                    cutType.GetField("Entry").SetValue(preceding, new UmaDatabaseEntry { Name = "preceding" });
                    cutType.GetField("Duration").SetValue(preceding, precedingCutDuration);
                    ((IList)cutType.GetField("Actors").GetValue(preceding)).Add(binding);
                    cutType.GetField("Start").SetValue(cut, precedingCutDuration);
                    cuts.Insert(0, preceding);
                }
                var camera = owner.New("Eye boundary fixture camera", Session.transform).AddComponent<Camera>();
                camera.enabled = false;
                var light = owner.New("Eye boundary fixture light", Session.transform).AddComponent<Light>();
                light.type = LightType.Directional;
                presentation = new GachaPresentation(camera, null, light);
                SetPrivate(Session, "_camera", camera);
                SetPrivate(Session, "_presentation", presentation);
                SetPrivate(Session, "_clock", (double)StartTime);
                SetPrivate(Session, "<TimeSeconds>k__BackingField", StartTime);
                SetPrivate(Session, "<PresentationSeconds>k__BackingField", StartTime);
                SetPrivate(Session, "<Duration>k__BackingField", 8f);
                SetPrivate(Session, "<IsWaiting>k__BackingField", false);
                SetPrivate(Session, "<IsPlaying>k__BackingField", true);
            }

            public void Dispose()
            {
                // Fixture objects are destroyed synchronously by TearDown, not Session's
                // deferred Destroy path. Release the real ownership/presentation leases now.
                SetPrivate(Session, "_camera", null);
                SetPrivate(Session, "_presentation", null);
                ((IList)typeof(GachaReplaySession).GetField("_actors", BindingFlags.Instance | BindingFlags.NonPublic)
                    .GetValue(Session)).Clear();
                try { ReleaseFixtureSession(Session); }
                finally
                {
                    springs.Dispose();
                    presentation.Dispose();
                    UmaViewerBuilder.Instance = previousBuilder;
                }
            }
        }

        [TestCase(true, 1f, 0.1f)]
        [TestCase(false, 1f, 0.1f)]
        [TestCase(true, 2f, 0.05f)]
        [TestCase(false, 2f, 0.05f)]
        [TestCase(true, 1f, 0.04f)]
        public void PlayingToWaitConsumesWholeSegmentEyeBudgetOnce(bool absolute, float speed, float delta)
        {
            var actor = MakePlaybackActor();
            actor.Rig.Eyes.PlayAnimation(AnimationId.Teary, false, 2);
            actor.Rig.Eyes.SetAnimationTime(0.25f);
            using (var fixture = new PlayingSessionFixture(this, actor))
            {
                PublishActor(actor, fixture.StartTime);
                actor.Motion.IsNeedUpdateEyeHighlightFromTimeline = absolute;
                fixture.Session.SetSpeed(speed);
                int commands = 0;
                fixture.Session.PresentationCommand += (_, __, ___) => commands++;
                fixture.Session.Advance(delta);
                Assert.That(fixture.Session.Error, Is.Empty);
                Assert.That(fixture.Session.IsWaiting, Is.True);
                Assert.That(fixture.Session.TimeSeconds, Is.EqualTo(fixture.WaitTime).Within(Tolerance));
                Assert.That(fixture.Session.PresentationSeconds - fixture.StartTime,
                    Is.EqualTo(delta * speed).Within(Tolerance));
                float fixedTime = GachaCharacterSampler.FacialFixedTime(actor.Motion,
                    ((DrivenKeyAnimation)actor.Motion._facialClip).clip, fixture.WaitTime);
                float expected = (absolute ? fixedTime : 0.25f) + delta * speed * 2;
                Assert.That(actor.Rig.Eyes.AnimationTime, Is.EqualTo(expected).Within(Tolerance));
                Assert.That(actor.Rig.Eyes.InterpolationRatio, Is.EqualTo(delta).Within(Tolerance));
                Assert.That(actor.Rig.Eyes.GetParameter(BigKey).w,
                    Is.EqualTo(Mathf.Lerp(1, 2 + expected, delta)).Within(Tolerance));
                int tick = (int)typeof(GachaReplaySession).GetField("_simulationTick", BindingFlags.Instance | BindingFlags.NonPublic)
                    .GetValue(fixture.Session);
                Assert.That(tick, Is.EqualTo(1), "Must enter real Evaluate, not just the held helper");
                fixture.Session.Advance(0.02f);
                Assert.That(actor.Rig.Eyes.AnimationTime,
                    Is.EqualTo((absolute ? fixedTime : expected) + 0.02f * speed * 2).Within(Tolerance));
                Assert.That(actor.Rig.Eyes.InterpolationRatio, Is.EqualTo(delta + 0.02f).Within(Tolerance));
                Assert.That(commands, Is.EqualTo(1));
                Assert.That((int)typeof(GachaReplaySession).GetField("_simulationTick", BindingFlags.Instance | BindingFlags.NonPublic)
                    .GetValue(fixture.Session), Is.EqualTo(tick), "Held refresh must not solve springs again");
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WaitEntryDoesNotDispatchOrResetNewLocatorTwice(bool reset)
        {
            var actor = MakePlaybackActor();
            using (var fixture = new PlayingSessionFixture(this, actor))
            {
                PublishActor(actor, fixture.StartTime);
                actor.Motion.ResetEyeHighlightAnimation = reset;
                actor.Motion.IsEyeHighlightPlayTime = true;
                actor.Rig.Control.localPosition = new Vector3(0, 0, 0.01f);
                fixture.Session.Advance(0.1f);
                Assert.That(fixture.Session.Error, Is.Empty);
                Assert.That(fixture.Session.IsWaiting, Is.True);
                Assert.That(actor.Rig.Eyes.CurrentAnimation, Is.EqualTo(AnimationId.Teary));
                Assert.That(actor.Rig.Eyes.AnimationTime, Is.EqualTo(fixture.WaitTime).Within(Tolerance));
                Assert.That(actor.Rig.Eyes.InterpolationRatio, Is.Zero, "Selection follows publication, not the prefix substep");
                Assert.That(actor.Rig.Eyes.GetParameter(BigKey).w, Is.EqualTo(1));
                fixture.Session.Advance(0.1f);
                Assert.That(actor.Rig.Eyes.CurrentAnimation, Is.EqualTo(reset ? AnimationId.NoAnim : AnimationId.Teary));
                Assert.That(actor.Rig.Eyes.AnimationTime,
                    Is.EqualTo(reset ? 0 : fixture.WaitTime + 0.1f).Within(Tolerance));
                if (reset) Assert.That(actor.Rig.Eyes.IsInterpolating, Is.False);
            }
        }

        [Test]
        public void CutThenWaitKeepsExistingSubstepsButDoesNotSpendEarlierSegmentAgain()
        {
            var actor = MakePlaybackActor();
            using (var fixture = new PlayingSessionFixture(this, actor, precedingCutDuration: 1))
            {
                PublishActor(actor, fixture.StartTime);
                actor.Motion.IsNeedUpdateEyeHighlightFromTimeline = true;
                actor.Rig.Control.localPosition = new Vector3(0, 0, 0.01f);
                fixture.Session.Advance(0.2f);
                Assert.That(fixture.Session.Error, Is.Empty);
                Assert.That(fixture.Session.IsWaiting, Is.True);
                Assert.That(fixture.Session.TimeSeconds, Is.EqualTo(fixture.WaitTime).Within(Tolerance));
                float remainingSegment = 0.2f - (1 - fixture.StartTime);
                float fixedTime = GachaCharacterSampler.FacialFixedTime(actor.Motion,
                    ((DrivenKeyAnimation)actor.Motion._facialClip).clip, fixture.WaitTime - 1);
                Assert.That(actor.Rig.Eyes.AnimationTime, Is.EqualTo(fixedTime + remainingSegment).Within(Tolerance));
                Assert.That((int)typeof(GachaReplaySession).GetField("_simulationTick", BindingFlags.Instance | BindingFlags.NonPublic)
                    .GetValue(fixture.Session), Is.EqualTo(2), "Existing cross-cut evaluation count is unchanged");
                fixture.Session.Advance(0.02f);
                Assert.That(actor.Rig.Eyes.AnimationTime, Is.EqualTo(fixedTime + 0.02f).Within(Tolerance));
            }
        }

        [Test]
        public void ExplicitViewerPauseReturnsBeforeAnyHeldFrameEvaluation()
        {
            // Pure managed, uninitialized session: the pause guard must return before
            // touching Unity state, actors, clocks or even validating deltaTime.
            var session = (GachaReplaySession)System.Runtime.Serialization.FormatterServices
                .GetUninitializedObject(typeof(GachaReplaySession));
            SetPrivate(session, "_paused", true);
            SetPrivate(session, "<IsWaiting>k__BackingField", true);
            session.Advance(0.5f);
            session.Advance(float.NaN);
            Assert.That(session.IsPaused, Is.True);
            Assert.That(session.IsWaiting, Is.True);
            Assert.That(session.TimeSeconds, Is.Zero);
            Assert.That(session.PresentationSeconds, Is.Zero);
            Assert.That(session.Error, Is.Null);
        }
    }
}
