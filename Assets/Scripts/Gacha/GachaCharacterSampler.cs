using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop;
using Gallop.CutIn.Cutt;
using UnityEngine;

public sealed class GachaCharacterSampler : IDisposable
{
    public UmaContainerCharacter Character { get; }
    private TimelineKeyCharacterMotionData _motion;
    private float _facialFixedTime;
    private readonly GachaEyeHighlight _eyes;
    private readonly GachaFaceBasis _faceBasis;
    private readonly GachaAnimationOwnership _animationOwnership;
    private bool _resetSprings;
    private readonly bool _savedExternalClock, _savedEyeTracking, _savedAnimatorControl;
    private bool _disposed;
    private readonly AnimatorOverrideController _body;
    private readonly AnimatorOverrideController _face;
    private readonly AnimationClip _emptyBody, _emptyPosition, _emptyFace, _emptyEar;

    public GachaCharacterSampler(UmaContainerCharacter character, Action<string> warn = null)
    {
        Character = character;
        _eyes = new GachaEyeHighlight(character, warn);
        _faceBasis = new GachaFaceBasis(character, warn);
        _body = character.OverrideController;
        _face = character.FaceOverrideController;
        _emptyBody = _body["clip_2"];
        _emptyPosition = _body["clip_p"];
        _emptyFace = _face != null ? _face["clip_2"] : null;
        _emptyEar = _face != null ? _face["clip_2_ear"] : null;
        _savedExternalClock = character.ExternalAnimationClock;
        _savedEyeTracking = character.EnableEyeTracking;
        _savedAnimatorControl = character.isAnimatorControl;
        character.EnableEyeTracking = false;
        character.ExternalAnimationClock = true;
        character.isAnimatorControl = true;
        _animationOwnership = new GachaAnimationOwnership(character);
        character.UmaAnimator.SetLayerWeight(2, 1);
    }

    public IEnumerable<string> RequiredEyeAnimationKeys(IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
    {
        if (!_eyes.IsAvailable || Character?.Head == null || assets == null) return Array.Empty<string>();
        string leaf = Character.Head.name.Replace("(Clone)", "");
        var head = Character.GetAssetsList().SingleOrDefault(asset => Path.GetFileName(asset.Name) == leaf);
        return head == null ? Array.Empty<string>() : _eyes.RequiredAnimationAssets(head, assets).Select(asset => asset.Name);
    }

    public void PrepareEyeAnimations(IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
        IReadOnlyDictionary<int, Vector2> interpolationTimes)
    {
        if (!_eyes.IsAvailable) return;
        // Use the actual loaded head, including mob face/head overrides, not the selected dress ID.
        string leaf = Character.Head.name.Replace("(Clone)", "");
        var head = Character.GetAssetsList().SingleOrDefault(asset => Path.GetFileName(asset.Name) == leaf);
        if (head == null) throw new InvalidOperationException("Loaded head asset could not be identified: " + leaf);
        var errors = new List<string>();
        var required = GachaReplayCatalog.GetDependencies(_eyes.RequiredAnimationAssets(head, assets), assets, errors);
        foreach (var asset in required)
            if (!File.Exists(asset.Path)) errors.Add("Highlight asset is not local: " + asset.Name);
        if (errors.Count != 0) throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
        _eyes.PrepareAnimations(head, assets, interpolationTimes, asset =>
        {
            string clipName = Path.GetFileName(asset.Name);
            return UmaAssetManager.LoadAssetBundle(asset).LoadAllAssets<AnimationClip>()
                .Single(clip => string.Equals(clip.name, clipName, StringComparison.OrdinalIgnoreCase));
        });
    }

    public GachaEyeHighlight EyeHighlight => _eyes;

    public void Sample(TimelineKeyCharacterMotionData key, float time, float modelDelta = 0, float interpolationDelta = 0)
    {
        if (key == null) return;
        AnimationClip body = key._bodyClips.Count > 0 ? key._bodyClips[0] : key._bodyClip;
        var facialAnimation = key._facialClip as DrivenKeyAnimation;
        AnimationClip face = facialAnimation?.clip;
        AnimationClip ear = (key._earClip as DrivenKeyAnimation)?.clip;
        if (_motion != key)
        {
            _motion = key;
            _body["clip_2"] = body != null ? body : _emptyBody;
            _body["clip_p"] = key._positionClip != null ? key._positionClip : _emptyPosition;
            if (_face != null)
            {
                _face["clip_2"] = face != null ? face : _emptyFace;
                _face["clip_2_ear"] = ear != null ? ear : _emptyEar;
            }
            Character.FaceDrivenKeyTarget?.ResetLocator(facialAnimation);
            if (key._isResetCyspring) _resetSprings = true;
            if (key._facialAdditiveMotionAsset != null)
            {
                if (Character.FacialAdditiveController == null)
                    Character.FacialAdditiveController = new Gallop.Model.Component.FacialAdditiveMotionController(
                        Character.HeadBone.transform, Character.name, 0);
                Character.FacialAdditiveController.StartPlay(key._facialAdditiveMotionAsset.AnimationClip);
                Character.FacialAdditiveController.SetSpeed(0);
            }
            else Character.FacialAdditiveController?.StartPlay(null);
        }
        Play(Character.UmaAnimator, "motion_2", 0, body, key, time, key._isBodyClipHeadTime, key._bodyClipHeadTime, key._bodyClipPlaySpeed);
        Play(Character.UmaAnimator, "motion_p", 2, key._positionClip, key, time,
            key._isPositionClipHeadTime, key._positionClipHeadTime, key._positionClipPlaySpeed);
        Character.UmaAnimator.Update(0);
        if (Character.UmaFaceAnimator != null)
        {
            Play(Character.UmaFaceAnimator, "motion_2", 0, face, key, time, key._isFacialClipHeadTime, key._facialClipHeadTime, key._facialClipPlaySpeed);
            Play(Character.UmaFaceAnimator, "motion_2", 1, ear, key, time, key._isEarClipHeadTime, key._earClipHeadTime, key._earClipPlaySpeed);
            Character.UmaFaceAnimator.Update(0);
        }
        // UpdateAnimation_Facial0x480EE80 writes the fixed eye time before eye Update's
        // completion check and AfterUpdate0x4B15790's model-clock advance. Keep the
        // evaluated facial time for WaitTap/WaitVoiceEnd; presentation time is not cut time.
        _facialFixedTime = FacialFixedTime(key, face, time);
        _eyes.ApplyTimeline(key, _facialFixedTime);
        _eyes.AdvanceAnimation(modelDelta);
        _eyes.BeforeDrivenKeys(interpolationDelta);
        // ProcessLocator resets facial bones before applying driven keys. Additive facial
        // motion follows that reset; ApplyEyeParameters publishes after presentation.
        Character.FaceDrivenKeyTarget?.ProcessLocator(facialAnimation);
        if (key._facialAdditiveMotionAsset != null && Character.FacialAdditiveController != null)
        {
            var clip = key._facialAdditiveMotionAsset.AnimationClip;
            float local = GachaTimelineMath.MotionTime(time, key._frame, key._motionHeadTime, key._playSpeed,
                key._isFacialClipHeadTime, key._facialClipHeadTime, key._facialClipPlaySpeed, clip.length, key._loop);
            Character.FacialAdditiveController.SetTime(clip.length > 0 ? local / clip.length : 0);
            Character.FacialAdditiveController.Update(0);
        }
    }

    public static float FacialFixedTime(TimelineKeyCharacterMotionData key, AnimationClip clip, float time)
    {
        if (key == null || clip == null) return 0;
        // UpdateAnimation_Facial0x480EE80 -> SetFaceTime0x454F300 retains raw fixed time;
        // looping time is NOT wrapped and negative head-offset time is NOT clamped.
        float head = key._facialClipHeadTime?._isValid == true ? key._facialClipHeadTime._value : key._motionHeadTime;
        float speed = key._facialClipPlaySpeed?._isValid == true ? key._facialClipPlaySpeed._value : key._playSpeed;
        float local = time - GachaTimelineMath.Seconds(key._frame) - head;
        if (key._isFacialClipHeadTime?._isValid == true && key._isFacialClipHeadTime._value) local += clip.length;
        local *= speed;
        return !clip.isLooping && local >= clip.length ? clip.length - 0.001f : local;
    }

    private static void Play(Animator animator, string state, int layer, AnimationClip clip,
        TimelineKeyCharacterMotionData key, float time, KeyBool fromEnd, KeyFloat head, KeyFloat speed)
    {
        if (animator == null || clip == null || clip.length <= 0) return;
        float local = GachaTimelineMath.MotionTime(time, key._frame, key._motionHeadTime, key._playSpeed,
            fromEnd, head, speed, clip.length, key._loop);
        animator.Play(state, layer, local / clip.length);
    }

    public void ApplyEyeParameters(bool pupilEnabled) => _eyes.AfterDrivenKeys(pupilEnabled);

    // Session calls after formation/height placement and SolveFrame; no dependency
    // on FixedUpdate, which deliberately does not run this external-clock actor.
    public void PublishFaceBasis(float totalScale = 1f, bool adjustHeadCenter = false)
    {
        if (!_disposed) _faceBasis.Publish(totalScale, adjustHeadCenter);
    }

    public void RefreshHeldEyes(float modelDelta, float interpolationDelta, bool pupilEnabled)
    {
        if (_disposed || _motion == null || !_eyes.AnimationsPrepared) return;
        // Native waits still evaluate the held motion key, but do not resample body/face
        // Animators, ProcessLocator or springs. Reapply only the seven cached raw eye poses.
        _eyes.RefreshHeldFrame(_motion, _facialFixedTime, modelDelta, interpolationDelta, pupilEnabled);
    }

    public bool ConsumeSpringReset()
    {
        bool reset = _resetSprings;
        _resetSprings = false;
        return reset;
    }

    public void Reset() { _motion = null; _facialFixedTime = 0; _eyes.Reset(); _resetSprings = true; }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _faceBasis.Dispose();
        _eyes.Dispose();
        _animationOwnership.Dispose();
        if (Character != null)
        {
            Character.ExternalAnimationClock = _savedExternalClock;
            Character.EnableEyeTracking = _savedEyeTracking;
            Character.isAnimatorControl = _savedAnimatorControl;
        }
    }
}
