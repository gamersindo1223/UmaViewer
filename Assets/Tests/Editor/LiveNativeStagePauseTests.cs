using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.Live.ShaderParam;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// These tests exercise the concrete native state producer and real Animation/ParticleSystem
// consumers. They are written for main's engine run; authoring them is not playback acceptance.
// Unity Test Framework 1.1.33 CompositeWorkItem.RunChildren completes each child (including
// teardown) before the next; com.unity.ext.nunit 1.0.6 has no NonParallelizable attribute.
// Keep global/scene restoration in the existing fixture cleanup, as in LiveMultiCameraBloomTests.
public sealed class LiveNativeStagePauseTests
{
    private readonly List<Object> objects = new List<Object>();
    private readonly List<LiveNativeStagePause> helpers = new List<LiveNativeStagePause>();
    private T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    private GameObject Root(string name, Transform parent = null)
    {
        var root = Own(new GameObject(name));
        if (parent != null) root.transform.SetParent(parent, false);
        return root;
    }
    private Animation Animation(GameObject root, params string[] names)
    {
        var animation = root.AddComponent<Animation>(); animation.playAutomatically = false;
        foreach (var name in names)
        {
            var clip = Own(new AnimationClip { name = name, legacy = true });
            clip.SetCurve("", typeof(Transform), "localPosition.x", AnimationCurve.Linear(0, 0, 1, 1));
            animation.AddClip(clip, name);
        }
        return animation;
    }
    private ParticleSystem System(GameObject root, float emission = 5)
    {
        var obj = root.AddComponent<ParticleSystem>();
        var main = obj.main; main.playOnAwake = false; main.loop = true;
        var rate = obj.emission; rate.rateOverTime = emission;
        obj.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return obj;
    }
    private LiveNativeStagePause Helper(Animation[][] stage, Animation[] background, params ParticleController[] particles)
    {
        var helper = new LiveNativeStagePause(stage, background, particles); helpers.Add(helper); return helper;
    }
    [TearDown]
    public void Cleanup()
    {
        for (int i = helpers.Count - 1; i >= 0; i--) helpers[i].Dispose(); helpers.Clear();
        // Dispose owned controller materials before destroying their renderers.
        foreach (var value in objects)
            if (value is GameObject root && root != null)
                foreach (var controller in root.GetComponents<ParticleController>()) controller.Dispose();
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        objects.Clear();
    }

    [Test]
    public void BothAnimationPhasesUseNativeZeroOneOnEveryStateWithoutRestoringOldSpeed()
    {
        var stage = Animation(Root("stage"), "first", "disabled");
        var background = Animation(Root("background"), "loop");
        var unrelated = Animation(Root("unrelated"), "keep");
        stage["first"].speed = .4f; stage["disabled"].speed = -.8f; stage["disabled"].enabled = false;
        background["loop"].speed = 1.7f; unrelated["keep"].speed = .3f;
        var helper = Helper(new[] { (Animation[])null, new[] { stage } }, new[] { background });
        helper.BeforeEffects(true);
        Assert.That(stage["first"].speed, Is.Zero); Assert.That(stage["disabled"].speed, Is.Zero);
        Assert.That(background["loop"].speed, Is.EqualTo(1.7f), "Native auto-animation phase is AFTER EFFECT/global pause.");
        helper.AfterEffects(true); Assert.That(background["loop"].speed, Is.Zero);
        helper.BeforeEffects(false); helper.AfterEffects(false);
        Assert.That(stage["first"].speed, Is.EqualTo(1)); Assert.That(stage["disabled"].speed, Is.EqualTo(1));
        Assert.That(background["loop"].speed, Is.EqualTo(1)); Assert.That(unrelated["keep"].speed, Is.EqualTo(.3f));
        stage["first"].speed = 4; helper.BeforeEffects(true); Assert.That(stage["first"].speed, Is.Zero);
        stage["first"].speed = 8; helper.BeforeEffects(true); Assert.That(stage["first"].speed, Is.Zero, "Repeated native calls still visit animation states.");
    }

    [Test]
    public void StageAndBackgroundDiscoveryUseDifferentNativeMembershipRules()
    {
        var root = Root("admitted prefab"); var rootAnimation = Animation(root, "root");
        var activeChild = Root("active child", root.transform); var activeAnimation = Animation(activeChild, "active");
        var inactiveChild = Root("inactive child", root.transform); var inactiveAnimation = Animation(inactiveChild, "inactive");
        inactiveChild.SetActive(false);
        var foreign = Animation(Root("not an admitted prefab"), "foreign");
        var helper = LiveNativeStagePause.FromStageInstances(new[] { root, null }, Array.Empty<ParticleController>()); helpers.Add(helper);
        rootAnimation["root"].speed = 3; activeAnimation["active"].speed = 4; inactiveAnimation["inactive"].speed = 5; foreign["foreign"].speed = 6;
        helper.BeforeEffects(true);
        Assert.That(rootAnimation["root"].speed, Is.EqualTo(3), "GetChildren(true) excludes the source root.");
        Assert.That(activeAnimation["active"].speed, Is.Zero); Assert.That(inactiveAnimation["inactive"].speed, Is.Zero);
        helper.AfterEffects(true); Assert.That(rootAnimation["root"].speed, Is.Zero);
        inactiveAnimation["inactive"].speed = 9; helper.AfterEffects(false);
        Assert.That(rootAnimation["root"].speed, Is.EqualTo(1)); Assert.That(activeAnimation["active"].speed, Is.EqualTo(1));
        Assert.That(inactiveAnimation["inactive"].speed, Is.EqualTo(9), "Background capture is active-only.");
        Assert.That(foreign["foreign"].speed, Is.EqualTo(6));
    }

    [Test]
    public void ParticleInitializationUsesSharedSlotLeaseAndReleasesOnlyItsOwnClone()
    {
        var root = Root("leased particle group"); var system = System(root);
        var renderer = system.GetComponent<Renderer>();
        var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveStageRuntimeProperties"); Assert.That(shader, Is.Not.Null);
        var source = Own(new Material(shader)); renderer.sharedMaterial = source;
        var controller = root.AddComponent<ParticleController>(); controller.PauseOnStart = false;
        int translations = 0;
        controller.Initialize(material => { Assert.That(material, Is.Not.SameAs(source)); translations++; });
        Assert.That(translations, Is.EqualTo(1)); Assert.That(renderer.sharedMaterial, Is.Not.SameAs(source));
        var shared = renderer.sharedMaterial;
        using (var anotherOwner = Gallop.RendererMaterialLease.Acquire(renderer, 0))
        {
            Assert.That(anotherOwner.Material, Is.SameAs(shared)); controller.Dispose();
            Assert.That(renderer.sharedMaterial, Is.SameAs(shared), "Other source-slot owner remains valid.");
        }
        Assert.That(renderer.sharedMaterial, Is.SameAs(source));
    }

    [Test]
    public void NativeConstructorAndInitializeCreateEmissionPauseNotPlaybackPause()
    {
        var root = Root("particleGroup(Clone)"); var system = System(root, 7);
        var controller = root.AddComponent<ParticleController>();
        Assert.That(controller.PlaySpeed, Is.EqualTo(1)); Assert.That(controller.PauseOnStart, Is.True);
        Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Stop)); Assert.That(controller.IsPaused, Is.False);
        controller.Initialize();
        Assert.That(controller.IsInitialized, Is.True); Assert.That(controller.ParticleCount, Is.EqualTo(1));
        Assert.That(controller.NameHash, Is.EqualTo(LiveBgColor2Evaluator.NameHash("particleGroup")));
        Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Pause));
        Assert.That(controller.IsPaused, Is.False); Assert.That(system.isPlaying, Is.True);
        Assert.That(system.emission.rateOverTime.constant, Is.Zero);
        controller.ResumeEmit();
        Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Playing)); Assert.That(system.emission.rateOverTime.constant, Is.EqualTo(7));
    }

    [Test]
    public void NativeEmissionPauseOnlyChangesConstantMaxNotCurveModeOrMinimum()
    {
        var root = Root("two constants"); var system = System(root);
        var emission = system.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(2f, 9f);
        var before = emission.rateOverTime;
        var controller = root.AddComponent<ParticleController>(); controller.Initialize();
        var paused = system.emission.rateOverTime;
        Assert.That(paused.mode, Is.EqualTo(before.mode)); Assert.That(paused.constantMin, Is.EqualTo(before.constantMin));
        Assert.That(paused.curveMultiplier, Is.EqualTo(before.curveMultiplier)); Assert.That(paused.constantMax, Is.Zero);
        controller.ResumeEmit(); var resumed = system.emission.rateOverTime;
        Assert.That(resumed.mode, Is.EqualTo(before.mode)); Assert.That(resumed.constantMin, Is.EqualTo(2f));
        Assert.That(resumed.constantMax, Is.EqualTo(9f));
    }

    [Test]
    public void StageParticleGateAndTransitionFlagAreNotInferredFromUnityPlayingState()
    {
        var root = Root("group"); var system = System(root);
        var controller = root.AddComponent<ParticleController>(); controller.PauseOnStart = false;
        var helper = Helper(Array.Empty<Animation[]>(), Array.Empty<Animation>(), controller);
        helper.BeforeEffects(true); Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Stop));
        helper.InitializeParticleControllers(); helper.BeforeEffects(true);
        Assert.That(controller.IsPaused, Is.False, "_isEnabledParticle is still false before SetupParticle.");
        helper.SetupParticle(); helper.BeforeEffects(true);
        Assert.That(controller.IsPaused, Is.True); Assert.That(system.isPaused, Is.True);
        system.Play(); helper.BeforeEffects(true);
        Assert.That(system.isPlaying, Is.True, "Native repeated pause does not bypass _isPause transition guard.");
        helper.BeforeEffects(false); Assert.That(controller.IsPaused, Is.False);
        controller.StopEmit(); system.Play(); helper.BeforeEffects(true);
        Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Stop));
        Assert.That(controller.IsPaused, Is.False); Assert.That(system.isPlaying, Is.True, "Group Stop gate wins over Unity isPlaying.");
    }

    [Test]
    public void EmptyNativeGroupIsNotReplacedByAnUnrelatedParticleSystem()
    {
        var unrelated = System(Root("unrelated emitter")); unrelated.Play();
        var empty = Root("empty group").AddComponent<ParticleController>();
        var helper = Helper(Array.Empty<Animation[]>(), Array.Empty<Animation>(), empty);
        helper.InitializeParticleControllers(); helper.SetupParticle(); helper.BeforeEffects(true);
        Assert.That(empty.IsInitialized, Is.False); Assert.That(empty.ParticleCount, Is.Zero);
        Assert.That(empty.playStatus, Is.EqualTo(ParticleController.Status.Stop)); Assert.That(unrelated.isPlaying, Is.True);
    }

    [Test]
    public void InitializedParticleSubtreeUsesNativeActiveOnlySearch()
    {
        var root = Root("group"); var active = System(Root("active emitter", root.transform));
        var inactiveRoot = Root("inactive emitter", root.transform); var inactive = System(inactiveRoot); inactiveRoot.SetActive(false);
        var controller = root.AddComponent<ParticleController>(); controller.PauseOnStart = false; controller.Initialize();
        Assert.That(controller.ParticleCount, Is.EqualTo(1)); Assert.That(active.isPlaying, Is.True);
        controller.Pause(); Assert.That(active.isPaused, Is.True); Assert.That(inactive.isPaused, Is.False);
    }

    [Test]
    public void DuplicateNativeParticleNamesFailBeforeReplacingExistingOwnerState()
    {
        var root = Root("duplicate group"); System(Root("same", root.transform)); System(Root("same", root.transform));
        var controller = root.AddComponent<ParticleController>();
        Assert.Throws<ArgumentException>(() => controller.Initialize());
        Assert.That(controller.IsInitialized, Is.False); Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Stop));
    }

    [Test]
    public void AlreadyPlayingEmitterPreservesNativeUncapturedInitialEmissionQuirk()
    {
        var root = Root("already playing"); var system = System(root, 13); system.Play();
        var controller = root.AddComponent<ParticleController>(); controller.Initialize(); controller.ResumeEmit();
        //0x4D98F15 skips StartEmissionRate capture for an already-playing system. Its
        // ParticleData is zero-initialized; do not invent a capture outside that branch.
        Assert.That(system.emission.rateOverTime.constant, Is.Zero);
        Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Playing));
    }

    [Test]
    public void StopDuringPlaybackPauseDoesNotSilentlyResetTheNativePauseFlag()
    {
        var root = Root("group"); var system = System(root);
        var controller = root.AddComponent<ParticleController>(); controller.PauseOnStart = false; controller.Initialize();
        controller.Pause(); controller.StopEmit(); controller.Resume();
        Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Stop)); Assert.That(controller.IsPaused, Is.True);
        Assert.That(system.isPaused, Is.True, "StopEmit only Stops systems whose isPlaying is true; no inferred reset.");
    }

    [Test]
    public void EmissionTimelineAndFlickerTimerUseExactGroupAndChildNamesWithoutChangingStatus()
    {
        var root = Root("group(Clone)"); var left = System(Root("left", root.transform), 3); var right = System(Root("right", root.transform), 4);
        var controller = root.AddComponent<ParticleController>(); controller.PauseOnStart = false; controller.Initialize();
        var group = new ParticleUpdateInfo { TimelineNameHash = controller.NameHash, EmissionRate = 8 };
        controller.UpdateFromTimeline(ref group);
        Assert.That(left.emission.rateOverTime.constant, Is.EqualTo(8)); Assert.That(right.emission.rateOverTime.constant, Is.EqualTo(8));
        var single = new ParticleUpdateInfo { TimelineNameHash = LiveBgColor2Evaluator.NameHash("left"), EmissionRate = 2 };
        controller.UpdateFromTimeline(ref single);
        Assert.That(left.emission.rateOverTime.constant, Is.EqualTo(2)); Assert.That(right.emission.rateOverTime.constant, Is.EqualTo(8));
        var flicker = new ParticleGroupUpdateInfo { TimelineNameHash = controller.NameHash, FlickerLightRate = .3f, FlickerDarkRate = .7f };
        controller.UpdateGroupFromTimeline(ref flicker); controller.AlterUpdate(.25f);
        var block = new UnityEngine.MaterialPropertyBlock(); left.GetComponent<Renderer>().GetPropertyBlock(block);
        Assert.That(block.GetFloat("_Timer"), Is.EqualTo(.25f)); Assert.That(block.GetFloat("_FlickerLightRate"), Is.EqualTo(.3f));
        Assert.That(block.GetFloat("_FlickerDarkRate"), Is.EqualTo(.7f));
        controller.Pause(); controller.AlterUpdate(.5f); Assert.That(controller.Timer, Is.EqualTo(.25f));
        controller.Resume(); controller.AlterUpdate(.5f); Assert.That(controller.Timer, Is.EqualTo(.75f));
        Assert.That(controller.playStatus, Is.EqualTo(ParticleController.Status.Playing));
    }

    [Test]
    public void TimelineEffectOwnershipIsRejectedInsteadOfPausedTwice()
    {
        var effectRoot = Root("separate EFFECT"); effectRoot.AddComponent<LiveNativeEffectRoot>();
        var system = System(effectRoot); var controller = effectRoot.AddComponent<ParticleController>();
        Assert.Throws<InvalidOperationException>(() => controller.Initialize());
        Assert.Throws<InvalidOperationException>(() => LiveNativeStagePause.CaptureParticleControllers(effectRoot));
        Assert.Throws<InvalidOperationException>(() => new LiveNativeStagePause(Array.Empty<Animation[]>(), Array.Empty<Animation>(), new[] { controller }));
        Assert.That(system.isPaused, Is.False);
    }

    [Test]
    public void PublicStagePauseAndDirectorSetterUseInitializedCollectionsOnEffectFreeLive()
    {
        using (var fixture = new StagePauseIntegrationFixture(this))
        {
            fixture.Initialize();
            Assert.That(fixture.Particles.IsInitialized, Is.True);
            Assert.That(fixture.Particles.playStatus, Is.EqualTo(ParticleController.Status.Pause));
            fixture.Foreground["foreground"].speed = .4f;
            fixture.Background["background"].speed = .7f;
            fixture.Store.OnFloat = (id, value) =>
            {
                Assert.That(id, Is.EqualTo(Shader.PropertyToID("_GlobalTimeScale")));
                Assert.That(value, Is.Zero);
                Assert.That(fixture.Foreground["foreground"].speed, Is.Zero);
                Assert.That(fixture.Particles.IsPaused, Is.True);
                Assert.That(fixture.Background["background"].speed, Is.EqualTo(.7f), "AfterEffects must follow global publication.");
            };
            // Direct compile-time call guards the reported Director.cs CS1061 regression.
            fixture.Stage.PauseNativeLive(true);
            Assert.That(fixture.Background["background"].speed, Is.Zero);
            fixture.Store.OnFloat = (id, value) =>
            {
                Assert.That(value, Is.EqualTo(1f));
                Assert.That(fixture.Foreground["foreground"].speed, Is.EqualTo(1f));
                Assert.That(fixture.Particles.IsPaused, Is.False);
                Assert.That(fixture.Background["background"].speed, Is.Zero);
            };
            fixture.Director.NativePlaybackPaused = false;
            Assert.That(fixture.Background["background"].speed, Is.EqualTo(1f));
            Assert.That(fixture.Director.NativeIsCalcElapsedTime, Is.True);
        }
    }

    [Test]
    public void StagePauseUsesDirectorsRealEffectSessionBetweenTheTwoAnimationPhases()
    {
        using (var fixture = new StagePauseIntegrationFixture(this, withEffect: true))
        {
            fixture.Initialize();
            fixture.EffectAnimator.speed = 3f;
            fixture.Background["background"].speed = .8f;
            fixture.Store.OnFloat = (id, value) =>
            {
                Assert.That(value, Is.Zero);
                Assert.That(fixture.Foreground["foreground"].speed, Is.Zero);
                Assert.That(fixture.EffectAnimator.speed, Is.Zero, "The actual Director-owned EFFECT must pause before globals.");
                Assert.That(fixture.Background["background"].speed, Is.EqualTo(.8f));
                fixture.EffectAnimator.speed = .625f;
            };
            fixture.Stage.PauseNativeLive(true);
            Assert.That(fixture.EffectAnimator.speed, Is.EqualTo(.625f), "No duplicate EFFECT pause after the global step.");
            Assert.That(fixture.Background["background"].speed, Is.Zero);
            fixture.Store.OnFloat = (id, value) =>
            {
                Assert.That(value, Is.EqualTo(1));
                Assert.That(fixture.EffectAnimator.speed, Is.EqualTo(1));
                Assert.That(fixture.Background["background"].speed, Is.Zero);
            };
            fixture.Director.NativePlaybackPaused = false;
            Assert.That(fixture.Background["background"].speed, Is.EqualTo(1));
        }
    }

    [Test]
    public void OriginalStageRootCaptureRetainsNullOrdinalWithoutDuplicatingAppendedMirror()
    {
        using (var fixture = new StagePauseIntegrationFixture(this))
        {
            fixture.Initialize();
            var pause = GetField<LiveNativeStagePause>(fixture.Stage, "_nativePause");
            var perStage = GetField<Animation[][]>(pause, "stageObjectAnimations");
            var background = GetField<Animation[]>(pause, "backgroundAnimations");
            Assert.That(perStage.Length, Is.EqualTo(3)); Assert.That(perStage[1], Is.Null);
            Assert.That(perStage[2], Is.Null);
            Assert.That(perStage.SelectMany(values => values ?? Array.Empty<Animation>()).Count(value => value == fixture.Mirror), Is.EqualTo(1));
            Assert.That(background.Count(value => value == fixture.Mirror), Is.EqualTo(1));
            Assert.That(background.Count(value => value == fixture.Background), Is.EqualTo(1));
            // Simulate a later runtime addition. Pause must use the captured native collection.
            var later = Animation(Root("later props", fixture.Stage.transform), "keep"); later["keep"].speed = .3f;
            fixture.Stage.PauseNativeLive(true);
            Assert.That(later["keep"].speed, Is.EqualTo(.3f));
        }
    }

    [Test]
    public void StagePauseRejectsMissingOrForeignOwnershipBeforeChangingProducers()
    {
        using (var fixture = new StagePauseIntegrationFixture(this))
        {
            Assert.Throws<InvalidOperationException>(() => fixture.Stage.PauseNativeLive(true));
            fixture.Initialize(); fixture.Foreground["foreground"].speed = .4f;
            var currentStage = fixture.Director._stageController;
            fixture.Director._stageController = null;
            try { Assert.Throws<InvalidOperationException>(() => fixture.Stage.PauseNativeLive(true)); }
            finally { fixture.Director._stageController = currentStage; }
            Assert.That(fixture.Foreground["foreground"].speed, Is.EqualTo(.4f));
            Assert.That(fixture.Particles.IsPaused, Is.False);
            Assert.That(fixture.Store.GetFloat(Shader.PropertyToID("_GlobalTimeScale")), Is.EqualTo(1));
            var ownerScope = fixture.Director.NativeShaderGlobals;
            using (var foreignScope = new LiveShaderGlobalScope(fixture.Store))
            {
                SetField(fixture.Director, "<NativeShaderGlobals>k__BackingField", foreignScope);
                try { Assert.Throws<InvalidOperationException>(() => fixture.Stage.PauseNativeLive(true)); }
                finally { SetField(fixture.Director, "<NativeShaderGlobals>k__BackingField", ownerScope); }
            }
            Assert.That(fixture.Foreground["foreground"].speed, Is.EqualTo(.4f));
            Assert.That(fixture.Particles.IsPaused, Is.False);
        }
    }

    [Test]
    public void StagePauseTeardownStopsAndDisposesExactGroupsBeforeGlobalRestoration()
    {
        using (var fixture = new StagePauseIntegrationFixture(this))
        {
            fixture.Initialize(); fixture.Stage.PauseNativeLive(true);
            var pause = GetField<LiveNativeStagePause>(fixture.Stage, "_nativePause");
            fixture.Stage.DisposeNativeRendering();
            Assert.That(pause.IsDisposed, Is.True); Assert.That(fixture.Particles.IsDisposed, Is.True);
            Assert.That(fixture.Particles.gameObject.activeSelf, Is.False);
            Assert.That(GetField<GameObject[]>(fixture.Stage, "_nativePauseStageRoots"), Is.Null);
            Assert.Throws<InvalidOperationException>(() => fixture.Stage.PauseNativeLive(false));
            Assert.That(fixture.Store.GetFloat(Shader.PropertyToID("_GlobalTimeScale")), Is.Zero, "Stage cleanup must not fabricate a Resume.");
            fixture.Scope.Dispose();
            Assert.That(fixture.Store.GetFloat(Shader.PropertyToID("_GlobalTimeScale")), Is.EqualTo(.42f));
            fixture.Stage.DisposeNativeRendering();
        }
    }

    [Test]
    public void StagePauseInitializationFailureRetiresPartialOwnerAndPreservesOriginalFailure()
    {
        using (var fixture = new StagePauseIntegrationFixture(this))
        {
            fixture.Particles.Dispose();
            Assert.Throws<ObjectDisposedException>(fixture.Initialize);
            Assert.That(GetField<LiveNativeStagePause>(fixture.Stage, "_nativePause"), Is.Null);
            Assert.That(GetField<GameObject[]>(fixture.Stage, "_nativePauseStageRoots"), Is.Null);
            Assert.That(fixture.Store.GetFloat(Shader.PropertyToID("_GlobalTimeScale")), Is.EqualTo(1));
            Assert.Throws<InvalidOperationException>(() => fixture.Stage.PauseNativeLive(false));
        }
    }

    private SliderControl PlaybackControl(StagePauseIntegrationFixture fixture)
    {
        var root = Root("Playback control"); root.SetActive(false);
        root.AddComponent<UnityEngine.UI.Slider>();
        var button = Root("Pause", root.transform).AddComponent<UnityEngine.UI.Button>();
        var label = Root("Label", button.transform).AddComponent<UnityEngine.UI.Text>(); label.text = "unchanged";
        var control = root.AddComponent<SliderControl>(); control.PauseButton = button;
        fixture.Director.sliderControl = control;
        control.Bind(fixture.Director);
        return control;
    }

    [Test]
    public void SliderRejectsUnpreparedOwnerWithoutChangingNativeClockOrUiState()
    {
        using (var fixture = new StagePauseIntegrationFixture(this))
        {
            var control = PlaybackControl(fixture);
            control.OnPointerDown(null); control.OnPointerUp(null);
            Assert.That(control.is_Touched || control.is_Outed, Is.False);
            Assert.That(fixture.Director.NativePlaybackPaused || fixture.Director.NativeIsCalcElapsedTime, Is.False);
            Assert.That(control.PauseButton.GetComponentInChildren<UnityEngine.UI.Text>(true).text, Is.EqualTo("unchanged"));
            Assert.That(control.PauseButton.interactable, Is.False);
            Assert.That(control.GetComponent<UnityEngine.UI.Slider>().interactable, Is.False);
            Assert.Throws<InvalidOperationException>(() => fixture.Stage.PauseNativeLive(true));
        }
    }

    [Test]
    public void SliderUsesExactReadyOwnerAndDisposalRetiresAdmissionWithoutNativeResume()
    {
        using (var fixture = new StagePauseIntegrationFixture(this))
        {
            fixture.Initialize();
            var control = PlaybackControl(fixture);
            var singleton = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
            var previous = singleton.GetValue(null);
            try
            {
                singleton.SetValue(null, fixture.Director);
                fixture.Director.gameObject.SetActive(true);
                fixture.Director._isLiveSetup = true;
                SetField(fixture.Director, "_playbackInputReady", true);
                control.gameObject.SetActive(true); control.RefreshAdmission();
                Assert.That(control.PauseButton.interactable, Is.True);
                control.OnPointerDown(null);
                Assert.That(control.is_Touched, Is.True);
                Assert.That(fixture.Director.NativePlaybackPaused, Is.True);
                Assert.That(fixture.Background["background"].speed, Is.Zero);
                singleton.SetValue(null, null);
                control.OnPointerUp(null);
                Assert.That(control.is_Touched, Is.True); Assert.That(control.is_Outed, Is.False);
                singleton.SetValue(null, fixture.Director);
                typeof(Director).GetMethod("DisposeLiveRuntime", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(fixture.Director, null);
                Assert.That(fixture.Director.CanAcceptPlaybackInput, Is.False);
                Assert.That(control.PauseButton.interactable, Is.False);
                control.OnPointerUp(null);
                Assert.That(control.is_Touched, Is.True); Assert.That(control.is_Outed, Is.False);
                Assert.That(fixture.Background["background"].speed, Is.Zero, "Teardown must not synthesize Stage.Resume.");
                Assert.Throws<InvalidOperationException>(fixture.Director.Play);
            }
            finally { singleton.SetValue(null, previous); }
        }
    }

    private static T GetField<T>(object owner, string name) => (T)owner.GetType()
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(owner);
    private static void SetField(object owner, string name, object value) => owner.GetType()
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(owner, value);
    private static void InitializePause(StageController stage, Director director)
    {
        try { typeof(StageController).GetMethod("InitializeNativePause", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(stage, new object[] { director }); }
        catch (TargetInvocationException exception)
        { global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw(); throw; }
    }

    // Uses the production private startup boundary with exact instantiated roots; no native
    // bundles, scene transition, render-session startup or Config access is needed for this test.
    private sealed class StagePauseIntegrationFixture : IDisposable
    {
        internal readonly Director Director;
        internal readonly StageController Stage;
        internal readonly ParticleController Particles;
        internal readonly Animation Background, Foreground, Mirror;
        internal readonly ObservingGlobalStore Store = new ObservingGlobalStore();
        internal readonly LiveShaderGlobalScope Scope;
        internal Animator EffectAnimator;
        private LiveNativeEffectSession effects;
        private LiveCameraPostRegistry cameras;
        private LiveNativeFrameBuffer framebuffer;
        internal StagePauseIntegrationFixture(LiveNativeStagePauseTests test, bool withEffect = false)
        {
            var directorRoot = test.Root("pause integration Director"); directorRoot.SetActive(false);
            Director = directorRoot.AddComponent<Director>(); Director.NativeRenderingRequested = true;
            var stageRoot = test.Root("pause integration Stage"); stageRoot.SetActive(false);
            Stage = stageRoot.AddComponent<StageController>(); Director._stageController = Stage;
            // Let the fixture's empty Awake run once before particle Setup can activate the
            // root. No live/catalog loader or another scene's singleton is involved.
            SetField(Stage, "_stageInitialized", true);
            var singleton = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
            var previousDirector = singleton.GetValue(null);
            try { singleton.SetValue(null, null); stageRoot.SetActive(true); }
            finally { singleton.SetValue(null, previousDirector); }
            SetField(Stage, "_nativeRequested", true);
            Store.SetFloat(Shader.PropertyToID("_GlobalTimeScale"), .42f);
            Scope = new LiveShaderGlobalScope(Store); Scope.InitializeEffectTimeScale();
            SetField(Director, "<NativeShaderGlobals>k__BackingField", Scope);
            var root = test.Root("original admitted stage");
            Background = test.Animation(root, "background");
            Foreground = test.Animation(test.Root("foreground", root.transform), "foreground");
            var mirrorRoot = test.Root("nested mirror scan", root.transform); Mirror = test.Animation(mirrorRoot, "mirror");
            SetField(Stage, "_nativePauseStageRoots", new GameObject[] { root, null, null });
            var expanded = GetField<List<(GameObject prefab, GameObject instance)>>(Stage, "_nativeStageInstances");
            expanded.Add((root, root)); expanded.Add((mirrorRoot, mirrorRoot));
            // This explicit stage-root controller is the only group in the fixture; the
            // capture boundary must not adopt EFFECT/props created outside it later.
            var particle = test.System(stageRoot); particle.GetComponent<Renderer>().sharedMaterial = null;
            Particles = stageRoot.AddComponent<ParticleController>();
            if (withEffect) CreateEffect(test, directorRoot);
        }
        private void CreateEffect(LiveNativeStagePauseTests test, GameObject owner)
        {
            var template = test.Root("native pause EFFECT template");
            var particle = test.System(template); particle.GetComponent<Renderer>().sharedMaterials = new Material[] { null };
            template.AddComponent<Animator>();
            var index = new LiveResourceIndex(new[] { "3d/effect/live/pfb_pause" });
            var source = index.Resolve("3d/effect/live/pfb_pause").Location;
            var prefab = LiveNativeEffectResources.Prefab.FromExplicitBindings(template, source, 847, new[]
            {
                new LiveNativeEffectResources.RendererSource(Array.Empty<int>(), Array.Empty<string>(),
                    typeof(ParticleSystemRenderer), 0, new LiveNativeEffectResources.MaterialSlot[] { null }, 911)
            });
            var plan = LiveNativeEffectPlan.Build(new object(), new[] { new LiveTimelineEffectData
                { name = "pause", _folder = "", keys = new LiveTimelineKeyEffectDataList() } },
                index, Array.Empty<int>(), TimelinePlayerMode.Default, true);
            var layers = new LiveNativeModelLayerMap(Enumerable.Range(0, 25).ToArray(), new[] { 1, 15, 16 });
            cameras = new LiveCameraPostRegistry(owner, default);
            framebuffer = new LiveNativeFrameBuffer(LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29)), LiveNativeFrameBufferTestData.Settings());
            var attachments = new LiveNativeEffectAttachments(Array.Empty<LiveActiveOutfitOwner>(), null, () => owner.transform,
                (int hash, string name, out LiveNativeEffectAttachment value) => { value = default; return false; });
            effects = new LiveNativeEffectSession(plan, owner.transform, new ExplicitPauseEffectResources(prefab), attachments,
                new LiveNativeEffectShaderLibrary(), layers, cameras, framebuffer);
            SetField(Director, "_nativeEffects", effects);
            Assert.That(effects.TryGetState(0, out var state), Is.True);
            EffectAnimator = state.Root.GetComponent<Animator>();
        }
        internal void Initialize() => InitializePause(Stage, Director);
        public void Dispose()
        {
            Store.OnFloat = null;
            try { Stage.DisposeNativeRendering(); }
            finally
            {
                effects?.Dispose(); framebuffer?.Dispose(); cameras?.Dispose(); Scope.Dispose();
                SetField(Director, "_nativeEffects", null);
                SetField(Director, "_runtimeDisposed", true); // Fixture never started audio, actors or a render session.
                Director._stageController = null;
                var singleton = typeof(Director).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
                var previousDirector = singleton.GetValue(null);
                try { singleton.SetValue(null, null); Object.DestroyImmediate(Stage.gameObject); }
                finally { singleton.SetValue(null, previousDirector); }
            }
        }
    }
    private sealed class ExplicitPauseEffectResources : ILiveNativeEffectResources
    {
        private readonly LiveNativeEffectResources.Prefab prefab;
        internal ExplicitPauseEffectResources(LiveNativeEffectResources.Prefab prefab) { this.prefab = prefab; }
        public LiveNativeEffectResources.Prefab Acquire(LiveNativeEffectPlan.Entry entry) => prefab;
        public void Dispose() { }
    }
    private sealed class ObservingGlobalStore : ILiveShaderGlobalStore
    {
        private readonly ShaderParamTestStore values = new ShaderParamTestStore();
        internal Action<int, float> OnFloat;
        public float GetFloat(int id) => values.GetFloat(id);
        public Vector4 GetVector(int id) => values.GetVector(id);
        public void SetFloat(int id, float value) { OnFloat?.Invoke(id, value); values.SetFloat(id, value); }
        public void SetInt(int id, int value) => values.SetInt(id, value);
        public void SetVector(int id, Vector4 value) => values.SetVector(id, value);
    }

    [Test]
    public void ConcreteControllerDiscoveryIsScopedToExactStageRootAndDisposalDoesNotResume()
    {
        var stage = Root("stage root"); var child = Root("group", stage.transform); var system = System(child);
        var controller = child.AddComponent<ParticleController>(); controller.PauseOnStart = false;
        var outside = Root("outside").AddComponent<ParticleController>();
        var captured = LiveNativeStagePause.CaptureParticleControllers(stage);
        Assert.That(captured, Is.EqualTo(new[] { controller }));
        var helper = Helper(Array.Empty<Animation[]>(), Array.Empty<Animation>(), captured);
        helper.InitializeParticleControllers(); helper.SetupParticle(); helper.BeforeEffects(true); helper.Dispose();
        Assert.That(controller.IsPaused, Is.True); Assert.That(system.isPaused, Is.True);
        Assert.That(outside.IsInitialized, Is.False);
        Assert.Throws<ObjectDisposedException>(() => helper.BeforeEffects(false));
    }

    [Test]
    public void StageShaderResolverLinksParticleFlickerAndEffectPortsIdempotently()
    {
        var library = new LiveNativeEffectShaderLibrary();
        Assert.That(library.TryResolveByName("Gallop/3D/Live/Particle/Flicker", out var flicker), Is.True);
        Assert.That(flicker, Is.Not.Null);
        Assert.That(flicker.name, Is.EqualTo("Hidden/UmaViewer/LiveNativeEffect/Gallop/3D/Live/Particle/Flicker"));
        Assert.That(StageController.ResolveNativeShader(flicker), Is.SameAs(flicker));

        Assert.That(library.TryResolveByName("Cygames/Effect/Additive/Additive", out var additive), Is.True);
        Assert.That(StageController.ResolveNativeShader(additive), Is.SameAs(additive));
        Assert.That(library.TryResolveByName("Gallop/3D/Live/Particle/Unknown", out _), Is.False);
    }
}
