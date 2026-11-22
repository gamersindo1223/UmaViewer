using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic in-memory fixtures only: no master database, asset bundles, scene loads or player loop.
    public class GachaReplayLifecycleTests
    {
        const float Tolerance = 0.0001f;
        readonly List<Object> objects = new List<Object>();
        readonly List<GachaClipSampler> samplers = new List<GachaClipSampler>();
        readonly List<GachaPrefabTrack> tracks = new List<GachaPrefabTrack>();
        readonly List<GachaReplaySession> sessions = new List<GachaReplaySession>();
        UmaViewerBuilder previousBuilder;
        GachaReplaySession previousSession;

        [SetUp]
        public void SetUp()
        {
            previousBuilder = UmaViewerBuilder.Instance;
            previousSession = GachaReplaySession.Active;
            // Never let Load stop a session belonging to an open user scene.
            SetActiveSession(null);
            UmaViewerBuilder.Instance = null;
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                foreach (var session in sessions) if (session != null) session.Stop();
                foreach (var sampler in samplers) sampler.Dispose();
                foreach (var track in tracks)
                {
                    // Production Dispose uses delayed Destroy; these synchronous EditMode fixtures
                    // destroy their own clones immediately, before disposing any graph resources.
                    if (track.Root != null) Object.DestroyImmediate(track.Root);
                    track.Dispose();
                }
                for (int i = objects.Count - 1; i >= 0; i--)
                    if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            }
            finally
            {
                sessions.Clear();
                samplers.Clear();
                tracks.Clear();
                objects.Clear();
                UmaViewerBuilder.Instance = previousBuilder;
                SetActiveSession(previousSession);
            }
        }

        [Test]
        public void ClipSamplerRepeatedSamplingAndSwitchingPreservesSourceEvents()
        {
            var target = NewObject("Synthetic animated camera");
            var clip = CameraClip("Synthetic authored clip");
            UnityEditor.AnimationUtility.SetAnimationEvents(clip, new[]
            {
                new AnimationEvent
                {
                    time = 0.25f, functionName = "SyntheticEventA", intParameter = 7,
                    floatParameter = 1.25f, stringParameter = "keep me",
                    objectReferenceParameter = target, messageOptions = SendMessageOptions.DontRequireReceiver
                },
                new AnimationEvent
                {
                    time = 2.25f, functionName = "SyntheticEventB", intParameter = -3,
                    floatParameter = -0.5f, stringParameter = "also keep me",
                    messageOptions = SendMessageOptions.RequireReceiver
                }
            });
            var alternate = Own(Object.Instantiate(clip));
            alternate.name = "Synthetic alternate clip";
            var expected = clip.events;
            var alternateExpected = alternate.events;
            var animator = target.AddComponent<Animator>();
            var sampler = NewSampler(animator);

            foreach (float seconds in new[] { 0f, 1.5f, 0.5f, 3f, 0f })
            {
                sampler.Sample(clip, seconds);
                sampler.Sample(clip, seconds);
                sampler.Sample(alternate, seconds);
                sampler.Sample(clip, seconds);
                AssertEvents(clip, expected);
                AssertEvents(alternate, alternateExpected);
            }
            Assert.That(animator.fireEvents, Is.False);
            sampler.Dispose();
            sampler.Dispose();
            AssertEvents(clip, expected);
            AssertEvents(alternate, alternateExpected);
            Assert.That(clip.name, Is.EqualTo("Synthetic authored clip"));
            Assert.That(alternate.name, Is.EqualTo("Synthetic alternate clip"));
        }

        [TestCase(0.5f)]
        [TestCase(2.5f)]
        public void ClipSamplerCameraRootCurvesUseExplicitSecondsIncludingBackwardSeek(float seconds)
        {
            var parent = NewObject("Synthetic camera parent");
            parent.transform.position = new Vector3(20, 30, 40);
            var target = NewObject("Synthetic camera motion", parent.transform);
            var clip = CameraClip("Four second camera clip");
            var sampler = NewSampler(target.AddComponent<Animator>());
            Assert.That(clip.length, Is.EqualTo(4f).Within(Tolerance));

            sampler.Sample(clip, 3.5f);
            sampler.Sample(clip, seconds);
            AssertVector(target.transform.localPosition,
                Vector3.LerpUnclamped(new Vector3(2, -3, 4), new Vector3(10, 5, -4), seconds / 4f));
            AssertVector(target.transform.localScale,
                Vector3.LerpUnclamped(new Vector3(1, 2, 3), new Vector3(3, 6, 7), seconds / 4f));
            AssertRotation(target.transform.localRotation, Quaternion.Euler(0, 30, 0));

            sampler.Sample(clip, 0f);
            AssertVector(target.transform.localPosition, new Vector3(2, -3, 4));
            AssertVector(target.transform.localScale, new Vector3(1, 2, 3));
        }

        [Test]
        public void PrefabResetRestoresSessionParentAndTransformAfterAttachment()
        {
            var parent = NewObject("Synthetic replay root");
            var bone = NewObject("Synthetic attachment bone");
            bone.transform.position = new Vector3(50, 60, 70);
            var source = NewObject("Synthetic effect source");
            source.transform.localPosition = new Vector3(2, 3, 4);
            source.transform.localRotation = Quaternion.Euler(10, 20, 30);
            source.transform.localScale = new Vector3(1, 2, 3);
            var effect = Effect(source,
                new TimelineKeyEffectData { _frame = 0, _play = true },
                new TimelineKeyEffectData
                {
                    _frame = 30, _attach = true, _attachCharacterIndex = 2, _attachLocator = "hand",
                    _usePosition = true, _pos = new Vector3(8, 9, 10),
                    _useRotation = true, _rot = new Vector3(40, 50, 60),
                    _useScale = true, _scale = Vector3.one * 4
                });
            var track = new GachaPrefabTrack(effect, parent.transform, (index, locator) =>
            {
                Assert.That(index, Is.EqualTo(2));
                Assert.That(locator, Is.EqualTo("hand"));
                return bone.transform;
            });
            tracks.Add(track);
            Vector3 position = track.Root.transform.localPosition;
            Quaternion rotation = track.Root.transform.localRotation;
            Vector3 scale = track.Root.transform.localScale;

            track.Evaluate(GachaTimelineMath.Seconds(30));
            Assert.That(track.Root.transform.parent, Is.SameAs(bone.transform));
            AssertVector(track.Root.transform.localPosition, new Vector3(8, 9, 10));
            track.Reset();
            track.Reset();
            track.Evaluate(0);
            Assert.That(track.Root.transform.parent, Is.SameAs(parent.transform));
            AssertVector(track.Root.transform.localPosition, position);
            AssertRotation(track.Root.transform.localRotation, rotation);
            AssertVector(track.Root.transform.localScale, scale);
            AssertVector(source.transform.localPosition, position);
            AssertRotation(source.transform.localRotation, rotation);
            AssertVector(source.transform.localScale, scale);
        }

        [Test]
        public void PrefabResetRestoresInactiveChildVisibilityAndLocalTransform()
        {
            var parent = NewObject("Synthetic background parent");
            var source = NewObject("Synthetic background");
            var child = NewObject("Initially hidden child", source.transform);
            child.transform.localPosition = new Vector3(3, 2, 1);
            child.transform.localRotation = Quaternion.Euler(5, 15, 25);
            child.transform.localScale = new Vector3(2, 3, 4);
            child.SetActive(false);
            var background = new TimelineBackGroundData
            {
                _keys = new TimelineKeyBackGroundDataList { _prefab = source }
            };
            var track = new GachaPrefabTrack(background, parent.transform);
            tracks.Add(track);
            var instanceChild = track.Root.transform.Find(child.name);
            Assert.That(instanceChild, Is.Not.Null);
            instanceChild.gameObject.SetActive(true);
            instanceChild.localPosition = Vector3.one * 20;
            instanceChild.localRotation = Quaternion.Euler(80, 70, 60);
            instanceChild.localScale = Vector3.one * 10;
            track.Root.SetActive(false);

            track.Reset();
            Assert.That(track.Root.activeSelf, Is.EqualTo(source.activeSelf));
            Assert.That(instanceChild.gameObject.activeSelf, Is.False);
            AssertVector(instanceChild.localPosition, child.transform.localPosition);
            AssertRotation(instanceChild.localRotation, child.transform.localRotation);
            AssertVector(instanceChild.localScale, child.transform.localScale);
            Assert.That(child.activeSelf, Is.False);
        }

        [Test]
        public void PrefabFillColorDoesNotMutateSharedMaterialAndResetClearsInstanceOverride()
        {
            var parent = NewObject("Synthetic effect parent");
            var source = NewObject("Synthetic colored effect");
            var shader = Shader.Find("Sprites/Default");
            Assert.That(shader, Is.Not.Null, "Fixture uses Unity's built-in shader, not a game asset.");
            var material = Own(new Material(shader));
            Color original = new Color(0.2f, 0.4f, 0.6f, 1);
            material.SetColor("_Color", original);
            var sourceRenderer = source.AddComponent<MeshRenderer>();
            sourceRenderer.sharedMaterial = material;
            var track = new GachaPrefabTrack(Effect(source,
                new TimelineKeyEffectData { _frame = 0, _play = true, _useFillColor = true, _fillColor = Color.red }),
                parent.transform, null);
            tracks.Add(track);
            var renderer = track.Root.GetComponent<MeshRenderer>();
            var block = new MaterialPropertyBlock();

            track.Evaluate(0);
            track.Evaluate(0);
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetColor("_Color"), Is.EqualTo(Color.red));
            Assert.That(renderer.sharedMaterial, Is.SameAs(material));
            Assert.That(sourceRenderer.sharedMaterial, Is.SameAs(material));
            Assert.That(material.GetColor("_Color"), Is.EqualTo(original));
            sourceRenderer.GetPropertyBlock(block);
            Assert.That(block.isEmpty, Is.True, "The source renderer must not receive instance overrides.");

            track.Reset();
            track.Reset();
            renderer.GetPropertyBlock(block);
            Assert.That(block.isEmpty, Is.True);
            Assert.That(renderer.sharedMaterial, Is.SameAs(material));
            Assert.That(material.GetColor("_Color"), Is.EqualTo(original));
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void RejectedLoadPreservesExistingModelAndCamera(bool nullEntry, bool initiallyActive)
        {
            var builderObject = NewObject("Synthetic builder");
            builderObject.SetActive(false);
            var builder = builderObject.AddComponent<UmaViewerBuilder>();
            UmaViewerBuilder.Instance = builder;
            var character = NewObject("Existing synthetic character").AddComponent<UmaContainerCharacter>();
            character.gameObject.SetActive(initiallyActive);
            builder.CurrentUMAContainer = character;
            var camera = NewObject("Existing synthetic camera").AddComponent<Camera>();
            camera.enabled = initiallyActive;
            var session = NewObject("Rejected replay").AddComponent<GachaReplaySession>();
            sessions.Add(session);
            const string unavailable = "Synthetic reveal is unavailable";
            var entry = nullEntry ? null : UnavailableEntry(unavailable);
            string expected = nullEntry ? "Select a replay." : unavailable;
            var load = session.Load(entry);
            try
            {
                LogAssert.Expect(LogType.Error,
                    new Regex("^\\[GachaReplay\\] System\\.InvalidOperationException: " + Regex.Escape(expected)));
                Assert.That(load.MoveNext(), Is.False, "Unavailable entries must fail before loading/yielding assets.");
                Assert.That(session.Error, Is.EqualTo(expected));
                Assert.That(session.IsLoading, Is.False);
                Assert.That(session.IsPlaying, Is.False);
                Assert.That(session.OutputCamera, Is.Null);
                Assert.That(GachaReplaySession.Active, Is.Null);
                Assert.That(builder.CurrentUMAContainer, Is.SameAs(character));
                Assert.That(character.gameObject.activeSelf, Is.EqualTo(initiallyActive));
                Assert.That(camera.enabled, Is.EqualTo(initiallyActive));
                session.Stop();
                session.Stop();
                Assert.That(builder.CurrentUMAContainer, Is.SameAs(character), "Repeated cleanup must not erase the model.");
                Assert.That(character.gameObject.activeSelf, Is.EqualTo(initiallyActive));
                Assert.That(camera.enabled, Is.EqualTo(initiallyActive));
            }
            finally
            {
                (load as IDisposable)?.Dispose();
                session.Stop();
            }
        }

        [Test]
        public void RejectedPreviewRequestDoesNotStopAnotherActiveSession()
        {
            var existing = NewObject("Existing replay").AddComponent<GachaReplaySession>();
            sessions.Add(existing);
            SetActiveSession(existing);
            var rejected = NewObject("Rejected request").AddComponent<GachaReplaySession>();
            sessions.Add(rejected);
            var load = rejected.LoadPreview(null);
            LogAssert.Expect(LogType.Error, new Regex(@"^\[GachaReplay\] System\.InvalidOperationException: Select a replay\."));
            try
            {
                Assert.That(load.MoveNext(), Is.False);
                Assert.That(rejected.Request, Is.Null);
                Assert.That(rejected.IsLoading, Is.False);
                Assert.That(rejected.OutputCamera, Is.Null);
                Assert.That(GachaReplaySession.Active, Is.SameAs(existing));
                rejected.Stop(); rejected.Stop();
                Assert.That(GachaReplaySession.Active, Is.SameAs(existing));
            }
            finally { (load as IDisposable)?.Dispose(); }
        }

        [Test]
        public void ManualPauseFreezesPresentationAndCutClocksWhileWaitOnlyFreezesCut()
        {
            var session = NewObject("Synthetic clock session").AddComponent<GachaReplaySession>();
            sessions.Add(session);
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Duration))
                .GetSetMethod(true).Invoke(session, new object[] { 10f });
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.IsWaiting))
                .GetSetMethod(true).Invoke(session, new object[] { true });
            session.Advance(0.25f);
            Assert.That(session.TimeSeconds, Is.Zero);
            Assert.That(session.PresentationSeconds, Is.EqualTo(0.25f));
            session.PlayPause();
            Assert.That(session.IsPaused, Is.True);
            session.Advance(1f);
            Assert.That(session.PresentationSeconds, Is.EqualTo(0.25f));
            Assert.That(session.IsWaiting, Is.True);
            session.PlayPause();
            session.Advance(0.5f);
            Assert.That(session.PresentationSeconds, Is.EqualTo(0.75f));
            session.Continue();
            session.Advance(0.25f);
            Assert.That(session.TimeSeconds, Is.EqualTo(0.25f));
            Assert.That(session.PresentationSeconds, Is.EqualTo(1f));
            session.Seek(0.5f);
            session.Advance(1f);
            Assert.That(session.TimeSeconds, Is.EqualTo(0.5f));
            Assert.That(session.PresentationSeconds, Is.EqualTo(0.5f));
            session.PlayPause(); session.Advance(0.25f);
            Assert.That(session.TimeSeconds, Is.EqualTo(0.75f));
            session.Restart();
            Assert.That(session.TimeSeconds, Is.Zero);
            Assert.That(session.PresentationSeconds, Is.Zero);
            Assert.That(session.IsPlaying, Is.True);
        }

        [Test]
        public void CutBoundaryWaitOvershootMatchesPartitionedAdvances()
        {
            var session = NewObject("Boundary clock session").AddComponent<GachaReplaySession>();
            sessions.Add(session);
            var cutType = typeof(GachaReplaySession).GetNestedType("Cut", BindingFlags.NonPublic);
            var cuts = (System.Collections.IList)typeof(GachaReplaySession).GetField("_cuts", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(session);
            var specificationType = typeof(GachaPreviewCut);
            var firstSheet = Own(ScriptableObject.CreateInstance<CutInTimelineWorkSheet>());
            firstSheet._eventKeys = new TimelineKeyEventDataList();
            var secondSheet = Own(ScriptableObject.CreateInstance<CutInTimelineWorkSheet>());
            secondSheet._eventKeys = new TimelineKeyEventDataList();
            secondSheet._eventKeys.thisList.Add(new TimelineKeyEventData { _frame = 3,
                eventList = new List<EventData> { new EventData { eventId = 7 } } });
            for (int i = 0; i < 2; i++)
            {
                var spec = (GachaPreviewCut)Activator.CreateInstance(specificationType, BindingFlags.NonPublic | BindingFlags.Instance,
                    null, new object[] { i, GachaPreviewPhase.CharacterReveal, i, "same", 0, 0 }, null);
                var cut = Activator.CreateInstance(cutType, true);
                cutType.GetField("Spec").SetValue(cut, spec);
                cutType.GetField("Sheet").SetValue(cut, i == 0 ? firstSheet : secondSheet);
                cutType.GetField("Start").SetValue(cut, (float)i);
                cutType.GetField("Duration").SetValue(cut, 1f);
                cutType.GetField("EntryTime").SetValue(cut, 0f);
                cuts.Add(cut);
            }
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Duration)).GetSetMethod(true).Invoke(session, new object[] { 2f });
            session.Seek(0.9f); session.PlayPause(); session.Advance(1.1f);
            Assert.That(session.TimeSeconds, Is.EqualTo(1.1f).Within(Tolerance));
            Assert.That(session.PresentationSeconds, Is.EqualTo(2f).Within(Tolerance));
            Assert.That(session.IsWaiting, Is.True);
            float largeStepTime = session.PresentationSeconds;
            session.Seek(0.9f); session.PlayPause();
            for (int i = 0; i < 11; i++) session.Advance(0.1f);
            Assert.That(session.TimeSeconds, Is.EqualTo(1.1f).Within(Tolerance));
            Assert.That(session.PresentationSeconds, Is.EqualTo(largeStepTime).Within(Tolerance));
            // The fixture owns its ScriptableObjects and destroys them synchronously.
            foreach (var cut in cuts) cutType.GetField("Sheet").SetValue(cut, null);
            cuts.Clear();
        }

        [TestCase(@"Gacha\pf_fl_gacha_chara_comment00", true)]
        [TestCase("gacha/pf_fl_gacha_chara_comment00", true)]
        [TestCase("pf_fl_gacha_chara_comment00", true)]
        [TestCase("Gacha/pf_fl_gacha_chara_name00", false)]
        public void CommentFlashMatchesItsNativeIdentityAcrossPathSeparators(string path, bool expected)
        {
            var effect = new TimelineEffectData { _keys = new TimelineKeyEffectDataList { IsFlash = true, FlashName = path } };
            var match = typeof(GachaReplaySession).GetMethod("IsCommentTrack", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(match.Invoke(null, new object[] { effect }), Is.EqualTo(expected));
            effect._keys.IsFlash = false;
            Assert.That(match.Invoke(null, new object[] { effect }), Is.False);
        }

        [Test]
        public void ReleasedSessionCannotRestartOrRetainWaitFlags()
        {
            var session = NewObject("Released lifecycle fixture").AddComponent<GachaReplaySession>();
            sessions.Add(session);
            foreach (string name in new[] { "IsWaiting", "IsComplete" })
                typeof(GachaReplaySession).GetProperty(name).GetSetMethod(true).Invoke(session, new object[] { true });
            foreach (string name in new[] { "_paused", "_waitingForVoice" })
                typeof(GachaReplaySession).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(session, true);
            session.Stop(); session.Restart(); session.Continue(); session.PlayPause();
            Assert.That(session.IsPlaying, Is.False);
            Assert.That(session.IsWaiting, Is.False);
            Assert.That(session.IsPaused, Is.False);
            Assert.That(session.IsWaitingForVoice, Is.False);
            Assert.That(session.IsWaitingForPresentation, Is.False);
            Assert.That(session.HasPendingAudio, Is.False);
            Assert.That(session.IsComplete, Is.False);
        }

        [Test]
        public void EyeHighlightFixedTimeRetainsNegativeAndUnwrappedLoopTime()
        {
            var clip = CameraClip("Raw facial clock");
            var key = new TimelineKeyCharacterMotionData { _frame = 30, _motionHeadTime = 2, _playSpeed = 2 };
            Assert.That(GachaCharacterSampler.FacialFixedTime(key, clip, 1), Is.EqualTo(-4));
            Assert.That(GachaCharacterSampler.FacialFixedTime(key, clip, 9), Is.EqualTo(clip.length - 0.001f).Within(Tolerance));
            var settings = UnityEditor.AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            UnityEditor.AnimationUtility.SetAnimationClipSettings(clip, settings);
            Assert.That(GachaCharacterSampler.FacialFixedTime(key, clip, 9), Is.EqualTo(12));
            key._facialClipHeadTime = new KeyFloat { _isValid = true, _value = 1 };
            key._facialClipPlaySpeed = new KeyFloat { _isValid = true, _value = 3 };
            Assert.That(GachaCharacterSampler.FacialFixedTime(key, clip, 9), Is.EqualTo(21));
        }

        [Test]
        public void ReleasingRejectedCandidateRestoresCameraControlEnabledState()
        {
            var enabledControl = NewObject("Enabled camera controller").AddComponent<CameraOrbit>();
            var disabledControl = NewObject("Disabled camera controller").AddComponent<CameraOrbit>();
            disabledControl.enabled = false;
            var session = NewObject("Rejected camera candidate").AddComponent<GachaReplaySession>();
            sessions.Add(session);
            var saved = (List<(CameraOrbit controller, bool enabled)>)typeof(GachaReplaySession)
                .GetField("_savedCameraControls", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(session);
            saved.Add((enabledControl, true)); saved.Add((disabledControl, false));
            enabledControl.enabled = false; disabledControl.enabled = true;
            session.Stop(); session.Stop();
            Assert.That(enabledControl.enabled, Is.True);
            Assert.That(disabledControl.enabled, Is.False);
        }

        [TestCase(DynamicBone.UpdateMode.Normal)]
        [TestCase(DynamicBone.UpdateMode.AnimatePhysics)]
        [TestCase(DynamicBone.UpdateMode.UnscaledTime)]
        [TestCase(DynamicBone.UpdateMode.Default)]
        public void ExternalClockSuppressesAutomaticCallbacksButAllowsManualSpringUpdates(DynamicBone.UpdateMode mode)
        {
            var owner = NewObject("Synthetic spring owner");
            var root = NewObject("Spring root", owner.transform);
            var tip = NewObject("Spring tip", root.transform);
            tip.transform.localPosition = Vector3.down;
            var spring = owner.AddComponent<DynamicBone>();
            spring.m_Root = root.transform;
            spring.m_UpdateMode = mode;
            spring.m_UpdateRate = 0; // No accumulated editor frame time is needed for this ownership test.
            spring.ExternalClock = true;
            spring.SetupParticles();
            Assert.That(spring.Particles.Count, Is.EqualTo(2));
            Vector3 initialParticle = spring.Particles[0].m_Position;
            Vector3 changedTip = new Vector3(1, -2, 3);
            tip.transform.localPosition = changedTip;
            owner.transform.position = new Vector3(4, 5, 6);

            InvokeCallback(spring, "Update");
            InvokeCallback(spring, "FixedUpdate");
            InvokeCallback(spring, "LateUpdate");
            AssertVector(tip.transform.localPosition, changedTip);
            AssertVector(spring.Particles[0].m_Position, initialParticle);

            spring.PrepareExternalUpdate();
            AssertVector(tip.transform.localPosition, Vector3.down);
            spring.SimulateExternalUpdate(1f / 60f);
            AssertVector(spring.Particles[0].m_Position, root.transform.position);
            Assert.That(Vector3.Distance(spring.Particles[0].m_Position, initialParticle), Is.GreaterThan(1f));

            // Positive controls: callbacks really do prepare/simulate when ownership is returned.
            spring.ExternalClock = false;
            tip.transform.localPosition = changedTip;
            InvokeCallback(spring, mode == DynamicBone.UpdateMode.AnimatePhysics ? "FixedUpdate" : "Update");
            AssertVector(tip.transform.localPosition, Vector3.down);
            Vector3 simulated = spring.Particles[0].m_Position;
            owner.transform.position += new Vector3(7, 8, 9);
            float automaticDelta = mode == DynamicBone.UpdateMode.UnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            InvokeCallback(spring, "LateUpdate");
            AssertVector(spring.Particles[0].m_Position, automaticDelta > 0 ? root.transform.position : simulated);
        }

        GameObject NewObject(string name, Transform parent = null)
        {
            var value = Own(new GameObject(name));
            if (parent != null) value.transform.SetParent(parent, false);
            return value;
        }

        T Own<T>(T value) where T : Object
        {
            value.hideFlags = HideFlags.HideAndDontSave;
            objects.Add(value);
            return value;
        }

        GachaClipSampler NewSampler(Animator animator)
        {
            var sampler = new GachaClipSampler(animator, "Synthetic replay sampler");
            samplers.Add(sampler);
            return sampler;
        }

        AnimationClip CameraClip(string name)
        {
            var clip = Own(new AnimationClip { name = name, legacy = false, frameRate = 60 });
            string[] axes = { "x", "y", "z" };
            Vector3 fromPosition = new Vector3(2, -3, 4), toPosition = new Vector3(10, 5, -4);
            Vector3 fromScale = new Vector3(1, 2, 3), toScale = new Vector3(3, 6, 7);
            for (int i = 0; i < axes.Length; i++)
            {
                clip.SetCurve("", typeof(Transform), "m_LocalPosition." + axes[i],
                    AnimationCurve.Linear(0, fromPosition[i], 4, toPosition[i]));
                clip.SetCurve("", typeof(Transform), "m_LocalScale." + axes[i],
                    AnimationCurve.Linear(0, fromScale[i], 4, toScale[i]));
            }
            Quaternion rotation = Quaternion.Euler(0, 30, 0);
            string[] components = { "x", "y", "z", "w" };
            for (int i = 0; i < components.Length; i++)
                clip.SetCurve("", typeof(Transform), "m_LocalRotation." + components[i],
                    AnimationCurve.Constant(0, 4, rotation[i]));
            clip.EnsureQuaternionContinuity();
            return clip;
        }

        static TimelineEffectData Effect(GameObject source, params TimelineKeyEffectData[] keys)
        {
            return new TimelineEffectData
            {
                _keys = new TimelineKeyEffectDataList
                {
                    _prefab = source, thisList = new List<TimelineKeyEffectData>(keys)
                }
            };
        }

        static GachaReplayEntry UnavailableEntry(string reason)
        {
            // Entry's internal constructor has no database dependency; no production visibility changes needed.
            return (GachaReplayEntry)Activator.CreateInstance(typeof(GachaReplayEntry),
                BindingFlags.Instance | BindingFlags.NonPublic, null,
                new object[] { 1, 1, 1, 1, null, null, "Synthetic unavailable reveal", null, null, null,
                    Array.Empty<UmaDatabaseEntry>(), new[] { reason }, null }, null);
        }

        static void SetActiveSession(GachaReplaySession value)
        {
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Active))
                .GetSetMethod(true).Invoke(null, new object[] { value });
        }

        static void InvokeCallback(DynamicBone spring, string name)
        {
            var method = typeof(DynamicBone).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null);
            method.Invoke(spring, null);
        }

        static void AssertVector(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(Tolerance), $"Expected {expected}, got {actual}.");
        }

        static void AssertRotation(Quaternion actual, Quaternion expected)
        {
            Assert.That(Quaternion.Angle(actual, expected), Is.LessThan(0.01f));
        }

        static void AssertEvents(AnimationClip clip, AnimationEvent[] expected)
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
                Assert.That(actual[i].objectReferenceParameter, Is.SameAs(expected[i].objectReferenceParameter));
                Assert.That(actual[i].messageOptions, Is.EqualTo(expected[i].messageOptions));
            }
        }
    }
}
