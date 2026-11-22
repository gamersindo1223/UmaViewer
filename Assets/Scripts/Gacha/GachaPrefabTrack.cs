using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using UnityEngine;

// Authored prefab tracks; the session owns all instances and supplies elapsed seconds.
public sealed class GachaPrefabTrack : IDisposable
{
    public GameObject Root { get; }
    public bool IsBackground => _background != null;
    private readonly TimelineEffectData _effect;
    private readonly TimelineBackGroundData _background;
    private readonly ParticleSystem[] _particles;
    private readonly Func<int, string, Transform> _findBone;
    private readonly Transform _sessionRoot;
    private GachaClipSampler _animation;
    private readonly bool _ownsRoot = true;
    private readonly bool _ownsAnimation = true;
    private readonly Gallop.Seaside[] _seaside;
    private GachaEffectAttachment _attachment;
    private GachaMirrorTrack _mirrors;
    private readonly GachaPoolWaterTrack _poolWater;
    private readonly GachaBackgroundMaterialClock _materialClock;
    private readonly Action<string> _warn;
    private bool _warnedLoopClock;
    private readonly Dictionary<Transform, (Transform parent, Vector3 position, Quaternion rotation, Vector3 scale, bool active)> _baseline = new Dictionary<Transform, (Transform, Vector3, Quaternion, Vector3, bool)>();
    // October CutInTimelineEffectController.SetFixedTime 0x4FF1270 / ApplyParticleTime
    // 0x4FED1D0: sample a time-zero burst with the native PARTICLE_SEEK_FIXED_TIME.
    private const float ParticleSeekFixedTime = 1e-5f;
    private int _lastPlay = -1;
    private float _lastParticleTime = -1;

    public GachaPrefabTrack(TimelineEffectData effect, Transform parent, Func<int, string, Transform> findBone)
    {
        _effect = effect;
        _findBone = findBone;
        _sessionRoot = parent;
        Root = UnityEngine.Object.Instantiate(effect._keys._prefab, parent);
        Root.name = effect._keys._prefab.name;
        _particles = Root.GetComponentsInChildren<ParticleSystem>(true);
        _seaside = Root.GetComponentsInChildren<Gallop.Seaside>(true);
        foreach (var seaside in _seaside) seaside.ExternalClock = true;
        var animator = Root.GetComponent<Animator>();
        if (animator != null) _animation = new GachaClipSampler(animator, Root.name);
        RememberBaseline();
        foreach (var particle in _particles) { particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); }
        Root.SetActive(false);
    }

    public GachaPrefabTrack(TimelineBackGroundData background, Transform parent, GameObject borrowedRoot = null,
        GachaClipSampler borrowedSampler = null, Action<string> warn = null)
    {
        _background = background;
        _warn = warn;
        _sessionRoot = parent;
        _ownsRoot = borrowedRoot == null;
        _ownsAnimation = borrowedSampler == null;
        _animation = borrowedSampler;
        Root = borrowedRoot != null ? borrowedRoot : UnityEngine.Object.Instantiate(background._keys._prefab, parent);
        if (_ownsRoot) Root.name = background._keys._prefab.name;
        _materialClock = new GachaBackgroundMaterialClock(Root);
        _poolWater = new GachaPoolWaterTrack(Root);
        _particles = Array.Empty<ParticleSystem>();
        _seaside = Root.GetComponentsInChildren<Gallop.Seaside>(true);
        foreach (var seaside in _seaside) seaside.ExternalClock = true;
        RememberBaseline();
        var animator = Root.GetComponent<Animator>();
        if (_ownsRoot && animator != null) _animation = new GachaClipSampler(animator, Root.name);
    }

    public void BindMirrors(Camera camera)
    {
        if (IsBackground) _mirrors = new GachaMirrorTrack(Root, camera);
    }

    public void BindAttachments(GachaAttachmentRegistry registry)
    {
        if (_effect != null)
        {
            _attachment = new GachaEffectAttachment(Root.transform, _sessionRoot, registry);
            registry.RegisterEffect(_effect._keys._searchId, Root.transform);
        }
        if (_background != null) registry.RegisterBackground(_background.SearchId, Root.transform);
    }

    public void Evaluate(float time)
    {
        if (_background != null) { EvaluateBackground(time); return; }
        foreach (var seaside in _seaside) seaside.SetCurrentTime(time);
        var keys = _effect._keys.thisList;
        int frame = GachaTimelineMath.Frame(time) - _effect._keys._delayFrame;
        int index = GachaTimelineMath.Find(keys, frame);
        if (index < 0) { Root.SetActive(false); return; }
        var key = keys[index];
        var next = index + 1 < keys.Count ? keys[index + 1] : null;
        int play = -1;
        bool visible = false;
        for (int i = 0; i <= index; i++)
        {
            if (keys[i]._play) { play = i; visible = true; }
            if (keys[i]._hide || keys[i]._stop) visible = false;
        }
        Root.SetActive(visible);
        if (!visible) return;
        if (_attachment != null)
            _attachment.Evaluate(keys, index, time);
        else
        {
            if (key._attach && _findBone != null)
            {
                Transform target = _findBone(key._attachCharacterIndex, key._attachLocator);
                if (target != null && Root.transform.parent != target) Root.transform.SetParent(target, false);
            }
            else if (key._detach && Root.transform.parent != _sessionRoot)
                Root.transform.SetParent(_sessionRoot, key._detachStayTransform);
            TransformValues(Root.transform, key._pos, key._rot, key._scale,
                next?._pos ?? key._pos, next?._rot ?? key._rot, next?._scale ?? key._scale,
                key._usePosition, key._useRotation, key._useScale, key, next, next?._params, time);
        }
        if (_animation != null && key._clip != null)
        {
            float motionTime = GachaTimelineMath.MotionTime(time, key._frame, 0, 1, null,
                key._motionHeadTime, key._playSpeed, key._clip.length, key._clip.isLooping);
            _animation.Sample(key._clip, motionTime);
        }
        if (key._useFillColor)
            foreach (var renderer in Root.GetComponentsInChildren<Renderer>(true))
            {
                var properties = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(properties);
                properties.SetColor("_Color", key._fillColor);
                renderer.SetPropertyBlock(properties);
            }
        if (play < 0) return;
        var playKey = keys[play];
        // October TimelineEffect.UpdateTime 0x4FC6A00 (0x4FC6C08-0x4FC6C5F):
        // the last PLAY key selects the particle clock, even across later hold keys.
        // Fixed/short-fixed particles use FrameToTime(currentFrame), not raw seconds.
        // Clip head/length/speed belong to the separate animation branch above.
        bool fixedParticleTime = playKey.IsUseFixedTime || playKey.IsUseFixedTimeForShort;
        float elapsed = fixedParticleTime
            ? GachaTimelineMath.Seconds(frame) - GachaTimelineMath.Seconds(playKey._frame)
            : time - GachaTimelineMath.Seconds(playKey._frame + _effect._keys._delayFrame);
        elapsed = Mathf.Max(fixedParticleTime ? ParticleSeekFixedTime : 0f, elapsed);
        bool restart = play != _lastPlay || elapsed < _lastParticleTime;
        float delta = restart ? elapsed : elapsed - _lastParticleTime;
        if (!key.IsPause && (restart || delta > 0f))
            foreach (var particle in _particles)
                if (particle.transform.parent == null || particle.transform.parent.GetComponentInParent<ParticleSystem>() == null)
                    particle.Simulate(delta, true, restart, false);
        _lastPlay = play;
        _lastParticleTime = elapsed;
    }

    private void EvaluateBackground(float time)
    {
        var keys = _background._keys.thisList;
        int index = GachaTimelineMath.Find(keys, GachaTimelineMath.Frame(time));
        var key = index >= 0 ? keys[index] : null;
        // October AlterUpdate0x500A280 updates material time even for hidden/clipless
        // backgrounds. IsTimeAnimationLoop owns a separate wall-delta accumulator,
        // not a clip modulo or the ordinary local timeline clock.
        if (key?.IsTimeAnimationLoop != true) _materialClock.SetTime(time);
        else if (!_warnedLoopClock)
        {
            _warnedLoopClock = true;
            const string message = "Background IsTimeAnimationLoop needs its native pause-aware accumulator; material time is withheld rather than guessed.";
            if (_warn != null) _warn(message); else Debug.LogWarning(message);
        }
        if (index < 0) { Root.SetActive(false); return; }
        var next = index + 1 < keys.Count ? keys[index + 1] : null;
        Root.SetActive(key._visible);
        TransformValues(Root.transform, key._pos, key._rot, key._scale,
            next?._pos ?? key._pos, next?._rot ?? key._rot, next?._scale ?? key._scale,
            key._usePosition, key._useRotation, key._useScale, key, next, next?._params, time);
        foreach (var child in key._childVisibilityArray)
            foreach (var transform in Root.GetComponentsInChildren<Transform>(true))
                if (transform.name == child.GameObjectName) transform.gameObject.SetActive(child.IsVisible);
        _mirrors?.Evaluate(keys, time);
        _poolWater?.Evaluate(keys, time);
        var motion = GachaBackgroundMotion.Evaluate(keys, time);
        if (motion.Clip == null)
        {
            _animation?.Clear();
        }
        else if (motion.IsTimeBound)
        {
            if (_animation == null)
            {
                var animator = Root.GetComponent<Animator>();
                if (animator == null) animator = Root.AddComponent<Animator>();
                _animation = new GachaClipSampler(animator, Root.name);
            }
            _animation.Sample(motion.Clip, motion.Seconds);
        }
    }

    public static void TransformValues(Transform target, Vector3 position, Vector3 rotation, Vector3 scale,
        Vector3 nextPosition, Vector3 nextRotation, Vector3 nextScale, bool usePosition, bool useRotation, bool useScale,
        CutInTimelineKey key, CutInTimelineKey next, IReadOnlyList<InterpolateParameter> parameters, float time)
    {
        if (usePosition) target.localPosition = Vector3.LerpUnclamped(position, nextPosition, GachaTimelineMath.Ratio(key, next, parameters, 0, time));
        if (useRotation) target.localRotation = Quaternion.Euler(Vector3.LerpUnclamped(rotation, nextRotation, GachaTimelineMath.Ratio(key, next, parameters, 1, time)));
        if (useScale) target.localScale = Vector3.LerpUnclamped(scale, nextScale, GachaTimelineMath.Ratio(key, next, parameters, 2, time));
    }

    private void RememberBaseline()
    {
        foreach (var node in Root.GetComponentsInChildren<Transform>(true))
            _baseline[node] = (node.parent, node.localPosition, node.localRotation, node.localScale, node.gameObject.activeSelf);
    }

    public void Reset()
    {
        if (IsBackground) _animation?.Clear();
        if (!_ownsRoot && _ownsAnimation)
        {
            _animation?.Dispose();
            _animation = null;
        }
        Root.transform.SetParent(_sessionRoot, false);
        foreach (var item in _baseline)
        {
            if (item.Key == null) continue;
            item.Key.SetParent(item.Value.parent, false);
            item.Key.localPosition = item.Value.position;
            item.Key.localRotation = item.Value.rotation;
            item.Key.localScale = item.Value.scale;
            item.Key.gameObject.SetActive(item.Value.active);
        }
        if (IsBackground) _materialClock.Reset();
        else foreach (var renderer in Root.GetComponentsInChildren<Renderer>(true)) renderer.SetPropertyBlock(null);
        _attachment?.Reset();
        _mirrors?.Reset();
        _poolWater?.Reset();
        _lastPlay = -1;
        _lastParticleTime = -1;
        foreach (var particle in _particles) particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public void Dispose()
    {
        _materialClock?.Dispose();
        _poolWater?.Reset();
        if (_ownsAnimation) _animation?.Dispose();
        if (_ownsRoot && Root != null) UnityEngine.Object.Destroy(Root);
    }
}
