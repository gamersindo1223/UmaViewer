using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Real viewer controllers and synthetic curves; only the indexed clip-read boundary is
    // supplied in memory. No Config, database, bundles, scene transitions or Play-mode entry.
    public sealed class PreviewAnimationTests
    {
        readonly List<Object> owned = new List<Object>();
        readonly List<Animator> animators = new List<Animator>();
        readonly Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>();
        UmaViewerUI previousUi, ui;
        UmaViewerBuilder previousBuilder, builder;
        UmaViewerMain previousMain, main;
        UmaContainerCharacter model;
        UISettingsAnimation settings;
        Transform bone, faceBone, cameraBone;
        Animator body, face, camera;
        int reads;
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        GameObject Go(string name, bool active = true)
        {
            var go = Own(new GameObject(name)); go.SetActive(active); return go;
        }
        Transform Child(GameObject parent, string name)
        {
            var child = Go(name).transform; child.SetParent(parent.transform, false); return child;
        }
        AnimatorOverrideController Controller(string name)
        {
            var source = Resources.Load<AnimatorOverrideController>("Animations/" + name);
            Assert.That(source != null, Is.True, name);
            return Own(Object.Instantiate(source));
        }
        Animator Animator(GameObject root, AnimatorOverrideController controller)
        {
            var animator = root.AddComponent<Animator>(); animators.Add(animator);
            animator.avatar = Own(AvatarBuilder.BuildGenericAvatar(root, root.name));
            animator.runtimeAnimatorController = controller;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; animator.fireEvents = false;
            animator.Update(0); return animator;
        }
        UmaDatabaseEntry Clip(string path, float from = 0, float to = 1, bool loop = false)
        {
            var clip = Own(new AnimationClip { name = path, frameRate = 30 });
            clip.SetCurve("Bone", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, from, 1, to));
            if (loop)
            {
                var config = UnityEditor.AnimationUtility.GetAnimationClipSettings(clip);
                config.loopTime = true; UnityEditor.AnimationUtility.SetAnimationClipSettings(clip, config);
            }
            clips.Add(path, clip);
            var entry = new UmaDatabaseEntry { Name = path, Type = UmaFileType._3d_cutt };
            main.AbList.Add(path, entry); return entry;
        }
        AnimationClip Read(UmaDatabaseEntry entry) { reads++; return clips[entry.Name]; }
        void Invoke(string name, params object[] args)
        {
            try { typeof(UmaContainerCharacter).GetMethod(name, Private).Invoke(model, args); }
            catch (TargetInvocationException error) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw(); }
        }
        void InitializeFaceReset()
        {
            var target = Own(ScriptableObject.CreateInstance<Gallop.FaceDrivenKeyTarget>());
            target.Container = model; model.FaceDrivenKeyTarget = target;
            var root = face.gameObject;
            target.EyeballCtrl_L_Locator = Child(root, "Eye_L");
            target.EyeballCtrl_R_Locator = Child(root, "Eye_R");
            target.EyeballCtrl_All_Locator = Child(root, "Eye_All");
            foreach (var name in new[] { "BaseLEarMorph", "BaseREarMorph", "BaseLEyeBrowMorph", "BaseREyeBrowMorph", "BaseLEyeMorph", "BaseREyeMorph", "BaseMouthMorph" })
            {
                var field = typeof(Gallop.FaceDrivenKeyTarget).GetField(name, Private);
                var morph = Activator.CreateInstance(field.FieldType);
                var trs = field.FieldType.GetField("trsArray"); trs.SetValue(morph, Activator.CreateInstance(trs.FieldType));
                field.SetValue(target, morph);
            }
            foreach (var name in new[] { "LeftEyeXrange", "LeftEyeYrange", "RightEyeXrange", "RightEyeYrange" })
            {
                var field = typeof(Gallop.FaceDrivenKeyTarget).GetField(name);
                field.SetValue(target, Activator.CreateInstance(field.FieldType));
            }
        }

        [SetUp]
        public void SetUp()
        {
            previousUi = UmaViewerUI.Instance; previousBuilder = UmaViewerBuilder.Instance; previousMain = UmaViewerMain.Instance;
            Assert.That(GachaReplaySession.Active == null, Is.True, "Fixture requires no active replay owner.");
            main = Go("Synthetic preview main", false).AddComponent<UmaViewerMain>();
            main.AbList = new Dictionary<string, UmaDatabaseEntry>(); UmaViewerMain.Instance = main;
            builder = Go("Synthetic preview builder", false).AddComponent<UmaViewerBuilder>(); UmaViewerBuilder.Instance = builder;
            ui = Go("Synthetic preview UI", false).AddComponent<UmaViewerUI>(); UmaViewerUI.Instance = ui;
            settings = ui.gameObject.AddComponent<UISettingsAnimation>(); ui.AnimationSettings = settings;
            settings.ProgressSlider = Go("Progress").AddComponent<UnityEngine.UI.Slider>();
            settings.SpeedSlider = Go("Speed").AddComponent<UnityEngine.UI.Slider>();
            settings.SpeedSlider.maxValue = 2; settings.SpeedSlider.SetValueWithoutNotify(.75f);
            settings.SpeedText = Go("Speed label").AddComponent<TextMeshProUGUI>();
            settings.ProgressText = Go("Progress label").AddComponent<TextMeshProUGUI>();
            var root = Go("Synthetic preview model"); model = root.AddComponent<UmaContainerCharacter>();
            builder.CurrentUMAContainer = model; model.Position = Child(root, "Position"); bone = Child(root, "Bone");
            var table = new DataTable(); table.Columns.Add("scale", typeof(int)); model.CharaData = table.Rows.Add(160);
            model.OverrideController = Controller("Override Controller"); builder.OverrideController = model.OverrideController;
            body = Animator(root, model.OverrideController); model.UmaAnimator = body;
            var faceRoot = Go("Synthetic facial locators"); faceBone = Child(faceRoot, "Bone");
            model.FaceOverrideController = Controller("Face Override Controller");
            face = Animator(faceRoot, model.FaceOverrideController); model.UmaFaceAnimator = face;
            var cameraRoot = Go("Synthetic preview camera"); cameraBone = Child(cameraRoot, "Bone");
            builder.CameraOverrideController = Controller("Camera Override Controller");
            camera = Animator(cameraRoot, builder.CameraOverrideController); builder.AnimationCameraAnimator = camera;
            builder.AnimationCamera = cameraRoot.AddComponent<Camera>(); builder.AnimationCamera.enabled = false;
            reads = 0;
        }
        [TearDown]
        public void TearDown()
        {
            foreach (var animator in animators) if (animator != null) { animator.runtimeAnimatorController = null; animator.avatar = null; }
            animators.Clear();
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear(); clips.Clear();
            UmaViewerUI.Instance = previousUi; UmaViewerBuilder.Instance = previousBuilder; UmaViewerMain.Instance = previousMain;
        }

        [TestCase(false)] [TestCase(true)]
        public void PreviewBindsAndMovesWithFreshOrStaleLiveUiFlag(bool stale)
        {
            ui.LiveTime = stale; var entry = Clip("fixture/body/preview_motion");
            settings.ProgressSlider.SetValueWithoutNotify(.6f); body.speed = face.speed = camera.speed = 0;
            Assert.That(ui.TryLoadPreviewAnimation(entry, Read), Is.True);
            Assert.That(reads, Is.EqualTo(1)); Assert.That(model.OverrideController["clip_2"], Is.SameAs(clips[entry.Name]));
            Assert.That(settings.ProgressSlider.value, Is.Zero);
            Assert.That(body.speed, Is.EqualTo(.75f)); Assert.That(face.speed, Is.EqualTo(.75f)); Assert.That(camera.speed, Is.EqualTo(.75f));
            Assert.That(ui.LiveTime, Is.EqualTo(stale), "Admission must not reset unrelated live UI state.");
            body.Update(0); body.Update(.25f);
            Assert.That(bone.localPosition.x, Is.EqualTo(.1875f).Within(.0001f));
        }

        [TestCase(0)] [TestCase(1)]
        public void LiveOrExternalOwnerRejectsBeforeReadAndPreservesTransport(int owner)
        {
            model.IsLive = owner == 0; model.ExternalAnimationClock = owner == 1;
            var entry = Clip("fixture/body/owned_motion"); var original = model.OverrideController["clip_2"];
            body.speed = .25f; face.speed = .5f; camera.speed = 1.25f; settings.ProgressSlider.SetValueWithoutNotify(.6f);
            using (var lease = owner == 1 ? new GachaAnimationOwnership(body, face, null) : null)
            {
                float bodySpeed = body.speed, faceSpeed = face.speed; bool bodyEnabled = body.enabled, faceEnabled = face.enabled;
                Assert.That(ui.TryLoadPreviewAnimation(entry, Read), Is.False);
                Assert.That(reads, Is.Zero); Assert.That(model.OverrideController["clip_2"], Is.SameAs(original));
                Assert.That(body.speed, Is.EqualTo(bodySpeed)); Assert.That(face.speed, Is.EqualTo(faceSpeed));
                Assert.That(body.enabled, Is.EqualTo(bodyEnabled)); Assert.That(face.enabled, Is.EqualTo(faceEnabled));
                Assert.That(camera.speed, Is.EqualTo(1.25f)); Assert.That(settings.ProgressSlider.value, Is.EqualTo(.6f));
                Assert.DoesNotThrow(() => model.LoadAnimation((UmaDatabaseEntry)null), "Legacy void API also rejects before resource access.");
            }
        }

        [Test]
        public void RealNativeInitializedModelRejectsEvenWithoutItsOtherOwnerFlags()
        {
            var fixture = new LiveNativeCharacterInitTests();
            try
            {
                fixture.Setup();
                var method = typeof(LiveNativeCharacterInitTests).GetMethod("Load", Private);
                var parts = (LiveLoadedModelParts)method.Invoke(fixture, new object[] { 0, null, null });
                var native = parts.Container; native.IsLive = false; native.ExternalAnimationClock = false;
                builder.CurrentUMAContainer = native; settings.ProgressSlider.SetValueWithoutNotify(.6f);
                Assert.That(ui.TryLoadPreviewAnimation(new UmaDatabaseEntry { Name = "unused" }, Read), Is.False);
                Assert.That(reads, Is.Zero); Assert.That(native.UmaAnimator.enabled, Is.False);
                Assert.That(native.UmaAnimator.runtimeAnimatorController == null, Is.True);
                Assert.That(settings.ProgressSlider.value, Is.EqualTo(.6f));
            }
            finally { fixture.TearDown(); builder.CurrentUMAContainer = model; }
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)]
        public void RejectedOrFailedRequestNeverPublishesLoadedTransport(int failure)
        {
            var entry = Clip("fixture/body/failure_motion"); var original = model.OverrideController["clip_2"];
            settings.ProgressSlider.SetValueWithoutNotify(.6f); body.speed = .25f; camera.speed = 1.25f;
            if (failure == 0)
            {
                builder.CurrentUMAContainer = null;
                Assert.That(ui.TryLoadPreviewAnimation(entry, Read), Is.False);
            }
            else if (failure == 1) Assert.Throws<ArgumentNullException>(() => ui.TryLoadPreviewAnimation(null, Read));
            else if (failure == 2) Assert.Throws<InvalidOperationException>(() => ui.TryLoadPreviewAnimation(entry, _ => null));
            else
            {
                var exception = new System.IO.InvalidDataException("Synthetic asset-boundary failure");
                Assert.That(Assert.Throws<System.IO.InvalidDataException>(() => ui.TryLoadPreviewAnimation(entry, _ => throw exception)), Is.SameAs(exception));
            }
            Assert.That(model.OverrideController["clip_2"], Is.SameAs(original));
            Assert.That(body.speed, Is.EqualTo(.25f)); Assert.That(camera.speed, Is.EqualTo(1.25f));
            Assert.That(settings.ProgressSlider.value, Is.EqualTo(.6f));
        }

        [Test]
        public void MissingPreviewControllerFailsBeforeResourceRead()
        {
            body.runtimeAnimatorController = null;
            Assert.Throws<InvalidOperationException>(() => ui.TryLoadPreviewAnimation(new UmaDatabaseEntry { Name = "unused" }, Read));
            Assert.That(reads, Is.Zero);
        }

        [TestCase("fixture/tail_motion")] [TestCase("fixture/body/motion_face")]
        [TestCase("fixture/body/motion_ear")] [TestCase("fixture/body/motion_pos")]
        [TestCase("fixture/body/motion_face_additive")]
        public void MiniUnsupportedTrackDoesNotPublishLoadedTransport(string path)
        {
            model.IsMini = true; var entry = Clip(path); var original = model.OverrideController["clip_2"];
            body.speed = .25f; settings.ProgressSlider.SetValueWithoutNotify(.6f);
            Assert.That(ui.TryLoadPreviewAnimation(entry, Read), Is.False);
            Assert.That(model.OverrideController["clip_2"], Is.SameAs(original));
            Assert.That(body.speed, Is.EqualTo(.25f)); Assert.That(settings.ProgressSlider.value, Is.EqualTo(.6f));
        }

        [Test]
        public void AcceptedClipSwitchPauseAndSpeedMoveActualCurveWithoutEnablingOwners()
        {
            var first = Clip("fixture/body/first_motion"); var second = Clip("fixture/body/second_motion", 4, 6);
            Assert.That(ui.TryLoadPreviewAnimation(first, Read), Is.True); body.Update(0); body.Update(.25f);
            Assert.That(bone.localPosition.x, Is.EqualTo(.1875f).Within(.0001f));
            settings.Pause(); float paused = bone.localPosition.x; body.Update(.25f);
            Assert.That(body.speed, Is.Zero); Assert.That(bone.localPosition.x, Is.EqualTo(paused).Within(.0001f));
            settings.Pause(); body.Update(.25f);
            Assert.That(bone.localPosition.x, Is.GreaterThan(paused));
            Assert.That(ui.TryLoadPreviewAnimation(second, Read), Is.True); body.Update(0);
            Assert.That(bone.localPosition.x, Is.EqualTo(4).Within(.0001f));
            settings.ChangeSpeed(0); body.Update(.25f); Assert.That(bone.localPosition.x, Is.EqualTo(4).Within(.0001f));
            settings.ChangeSpeed(1.5f); body.Update(.25f);
            Assert.That(bone.localPosition.x, Is.EqualTo(4.75f).Within(.0001f));
            Assert.That(face.speed, Is.EqualTo(1.5f)); Assert.That(camera.speed, Is.EqualTo(1.5f));
        }

        [Test]
        public void LoopSelectionUsesViewerTransitionAndKeepsItsClipLooping()
        {
            var entry = Clip("fixture/body/preview_loop", loop: true);
            Assert.That(ui.TryLoadPreviewAnimation(entry, Read), Is.True);
            body.Update(0); body.Update(.3f); body.Update(.3f);
            Assert.That(model.OverrideController["clip_2"], Is.SameAs(clips[entry.Name]));
            Assert.That(body.GetCurrentAnimatorStateInfo(0).IsName("motion_2"), Is.True);
            float before = bone.localPosition.x; body.Update(.2f);
            Assert.That(Mathf.Abs(bone.localPosition.x - before), Is.GreaterThan(.01f));
        }

        [Test]
        public void BodyDependenciesUseSameReaderAndBindFacialEarCameraAndPositionControllers()
        {
            InitializeFaceReset();
            var entry = Clip("fixture/body/preview_motion");
            var facial = Clip("fixture/facial/preview_motion_face"); var ear = Clip("fixture/facial/preview_motion_ear");
            var cam = Clip("fixture/camera/preview_motion_cam"); var position = Clip("fixture/position/preview_motion_pos");
            Assert.That(ui.TryLoadPreviewAnimation(entry, Read), Is.True);
            Assert.That(reads, Is.EqualTo(5));
            Assert.That(model.FaceOverrideController["clip_2"], Is.SameAs(clips[facial.Name]));
            Assert.That(model.FaceOverrideController["clip_2_ear"], Is.SameAs(clips[ear.Name]));
            Assert.That(((AnimatorOverrideController)camera.runtimeAnimatorController)["clip_1"], Is.SameAs(clips[cam.Name]));
            Assert.That(model.OverrideController["clip_p"], Is.SameAs(clips[position.Name]));
            Assert.That(model.isAnimatorControl, Is.True); Assert.That(builder.AnimationCamera.enabled, Is.True);
            face.Update(0); face.Update(.25f); camera.Update(0); camera.Update(.25f);
            Assert.That(faceBone.localPosition.x, Is.GreaterThan(0)); Assert.That(cameraBone.localPosition.x, Is.GreaterThan(0));
        }

        [Test]
        public void MissingDependencyErrorDoesNotPublishSuccessTransport()
        {
            var entry = Clip("fixture/body/dependency_failure");
            var dependency = new UmaDatabaseEntry { Name = "fixture/facial/dependency_failure_face", Type = UmaFileType._3d_cutt };
            main.AbList.Add(dependency.Name, dependency);
            body.speed = .25f; camera.speed = 1.25f; settings.ProgressSlider.SetValueWithoutNotify(.6f);
            var failure = new System.IO.InvalidDataException("Synthetic dependent clip read failure");
            Assert.That(Assert.Throws<System.IO.InvalidDataException>(() => ui.TryLoadPreviewAnimation(entry,
                value => value == dependency ? throw failure : Read(value))), Is.SameAs(failure));
            Assert.That(body.speed, Is.EqualTo(.25f)); Assert.That(camera.speed, Is.EqualTo(1.25f));
            Assert.That(settings.ProgressSlider.value, Is.EqualTo(.6f));
        }

        [Test]
        public void TailSelectionBindsOnlyItsExistingBodyLayer()
        {
            var entry = Clip("fixture/tail/preview_tail"); var original = model.OverrideController["clip_2"];
            Assert.That(ui.TryLoadPreviewAnimation(entry, Read), Is.True);
            Assert.That(model.OverrideController["clip_t"], Is.SameAs(clips[entry.Name]));
            Assert.That(model.OverrideController["clip_2"], Is.SameAs(original));
            body.Update(0); body.Update(.25f);
            Assert.That(body.GetCurrentAnimatorStateInfo(1).IsName("motion_t"), Is.True);
            Assert.That(bone.localPosition.x, Is.GreaterThan(0));
        }
    }
}
