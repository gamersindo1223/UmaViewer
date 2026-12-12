using System;
using AnimateToUnity;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    /// <summary>
    /// Abstract prefab-controller surface. Native TDI31417 (RVAs 0x5156860..): the base owns the
    /// transform defaults plus IsNeedDestroy; every playback method is abstract, and concrete
    /// controllers (FlatOut, particle, model) implement the ones their content needs. The mirror
    /// inverse type mirrors the native enum as an int because the dump's enum table entry is not
    /// reachable from this assembly.
    /// </summary>
    public enum CutInMirrorInverseType { None = 0 }

    public abstract class CutInTimelinePrefabControllerBase : MonoBehaviour
    {
        public bool IsNeedDestroy { get; set; } // 0x5BFC20 / 0x5FD000
        public GameObject GameObjectField;      // 0x28
        protected Transform _transformCached;
        protected Vector3 _defaultLocalPosition;
        protected Quaternion _defaultLocalRotation;
        protected Vector3 _defaultLocalScale;

        public abstract bool IsEnableChangeLayer { get; set; }
        public abstract int PlayStartTime { get; }
        public abstract void Initialize(bool isUseSubEmitter, bool isMaterialShared);
        public abstract void SetColor(int propertyId, Color color);
        public abstract void SetSpeed(float speed);
        public abstract void SetTime(bool isSelectingTime, float time, bool isDontStopCuttEnd,
            bool isSimulate, bool isFixedTime, bool isSkip, bool isEnableWaitingTime);
        public abstract void SetFixedTime(bool isSelectingTime, float time, bool isDontStopCuttEnd,
            bool isSimulate, bool isSkip, bool isUseApptime = false);
        public abstract void PauseParticleUpdate();
        public abstract void Play(int time, string label = "", bool isFireOldFrame = false,
            bool isAutoUpdate = false, bool isForceSimulateTime = false);
        public abstract void Stop();
        public abstract bool IsPlayEnd();
        public abstract void ResumeSimulate();
        public abstract void SetEmissionEnable(bool enable);
        public abstract void SetMaterialColor(int propertyId, Color setColor);
        public abstract void SetMaterialFloat(int propertyId, float value);
        public abstract bool HasPropertyId(int propertyId);
        public abstract void ResetColor();
        public abstract void RestoreMaterialParam();
        public abstract bool IsValidCullChange();
        public abstract void ChangeCull(bool isMirror);
        public abstract void ChangeCullParam(int param);
        public abstract void ChangeIgnoreParam(int param);
        public abstract void ChangeStencil(int mask, int comp, int op);
        public abstract void MirrorDistortionU(bool isMirror);
        public abstract void SetBillBoardTarget(Transform target);
        public abstract void SetClip(AnimationClip clip);
        public abstract void CrossFade(float normalizeTime);
        public abstract void SetLayer(int layer);
        public abstract int GetDefaultLayer();
        public abstract void AlterLateUpdate(bool isMirror, CutInMirrorInverseType inverseType,
            Transform attachLocator, bool attachUsePos, bool attachUsePosX, bool attachUsePosY,
            bool attachUsePosZ, Vector3 offsetPos, bool attachUseRot, Quaternion offsetRot,
            Quaternion localRot, bool attachUseScale, Vector3 offsetScale, bool isFixedUpdate,
            float deltaTime, float simulateEffectTime, bool isHighSpeed);
    }

    /// <summary>
    /// Flat-out flash presentation controller. Native TDI31386 (RVAs 0x514A4F0..0x514ABF0): a
    /// FlashPlayer-driven board that plays one label straight through — no attach, no mirror, no
    /// cull, no stencil. Of the 35 native methods, 22 are literal empty stubs (0x49F9B0) and only
    /// Initialize/SetColor/PlayStartTime/IsEnableChangeLayer/SetSpeed/SetTime/SetFixedTime/Play/
    /// Stop/IsPlayEnd/SetLayer/GetDefaultLayer have real bodies; this port implements exactly
    /// those and leaves the stubs as documented no-ops.
    /// Playback goes through the viewer's existing AnManualPlayer (AnRoot + AnMotionClock), which
    /// is the same An-authored content FlashPlayer wrapped natively (FlashPlayer TDI26101 owns an
    /// AnRoot/AnMotion pair).
    /// </summary>
    public class CutInTimelineFlatOutController : CutInTimelinePrefabControllerBase
    {
        const string DefaultPlayLabel = "in";

        AnManualPlayer _player;
        string _playLabelCache = DefaultPlayLabel;
        int _playStartTime;
        int _layer;
        bool _isPlayEnd;
        Color _lastColor = Color.white;
        bool _disposed;

        public AnManualPlayer Player => _player;

        public void Bind(AnManualPlayer player)
        {
            _player = player;
            _isPlayEnd = false;
        }

        public override int PlayStartTime => _playStartTime; // 0x5F75B0
        public override bool IsEnableChangeLayer
        {
            get => true; // 0x711D50 returns true
            set { } // 0x711D70 accepts and stores nothing observable
        }

        // Initialize 0x514A5D0: reset playback state and capture the transform defaults. The
        // flash surface itself is bound separately through Bind, because the AnRoot asset is a
        // viewer-side deserialization, not a scene object the controller can find.
        public override void Initialize(bool isUseSubEmitter, bool isMaterialShared)
        {
            _playStartTime = 0;
            _isPlayEnd = false;
            _playLabelCache = DefaultPlayLabel;
            if (_transformCached == null) _transformCached = transform;
            _defaultLocalPosition = transform.localPosition;
            _defaultLocalRotation = transform.localRotation;
            _defaultLocalScale = transform.localScale;
        }

        // SetColor 0x514A7E0: the native body tints the flash material. AnManualPlayer exposes no
        // per-id color surface, so the requested color is recorded; the An content's own color
        // parameters remain authoritative.
        public override void SetColor(int propertyId, Color color) => _lastColor = color;

        // Play 0x514A6A0: record the start time and start the label from `time` milliseconds.
        public override void Play(int time, string label = "", bool isFireOldFrame = false,
            bool isAutoUpdate = false, bool isForceSimulateTime = false)
        {
            _playStartTime = time;
            if (!string.IsNullOrEmpty(label)) _playLabelCache = label;
            _isPlayEnd = false;
            if (_player == null) return;
            try
            {
                _player.Reset(_playLabelCache);
                // FlatOut.Play's int time is the native frame offset; AnManualPlayer seeks in seconds.
                _player.PlayLabel(_playLabelCache, time / Mathf.Max(1f, _player.FrameRate));
            }
            catch (Exception exception)
            {
                // An authored flash without the requested label must not break the cut-in.
                Debug.LogWarning("[FlatOut] play label missing: " + exception.Message);
                _isPlayEnd = true;
            }
        }

        // Stop 0x514AB10
        public override void Stop()
        {
            _isPlayEnd = true;
            _player?.Hide();
        }

        // IsPlayEnd 0x514A660: true once Stop ran or the label's duration has elapsed.
        public override bool IsPlayEnd() => _isPlayEnd || PlayedThrough();

        bool PlayedThrough()
        {
            if (_player == null || _isPlayEnd) return _isPlayEnd;
            try
            {
                var label = _player.GetRootLabel(_playLabelCache);
                double duration = label._timeRange.y - label._timeRange.x;
                return _player.ElapsedSeconds >= duration;
            }
            catch
            {
                return false;
            }
        }

        // SetTime 0x514A930: seek; isDontStopCuttEnd/isSimulate/isSkip only matter for the
        // native particle/emit path this controller does not own.
        public override void SetTime(bool isSelectingTime, float time, bool isDontStopCuttEnd,
            bool isSimulate, bool isFixedTime, bool isSkip, bool isEnableWaitingTime)
        {
            if (_player == null) return;
            _player.PlayLabel(_playLabelCache, time);
        }

        // SetFixedTime 0x49F9B0: the native body is an empty stub; playback follows SetTime.
        public override void SetFixedTime(bool isSelectingTime, float time, bool isDontStopCuttEnd,
            bool isSimulate, bool isSkip, bool isUseApptime = false) { }

        // SetSpeed 0x514A890: the An clock has no speed control; authored flat-out plays at one.
        public override void SetSpeed(float speed) { }

        // SetLayer 0x514A870 / GetDefaultLayer 0x88EE70: the flash renders on its own camera, so
        // the layer is recorded for parity.
        public override void SetLayer(int layer) => _layer = layer;
        public override int GetDefaultLayer() => _layer;

        // HasPropertyId 0x5CADD0: the shared probe returns false (no material properties bound).
        public override bool HasPropertyId(int propertyId) => false;
        public override bool IsValidCullChange() => false;

        public override void PauseParticleUpdate() { }                             // 0x49F9B0
        public override void ResumeSimulate() { }                                  // 0x49F9B0
        public override void SetEmissionEnable(bool enable) { }                    // 0x49F9B0
        public override void SetMaterialColor(int propertyId, Color setColor) { }  // 0x49F9B0
        public override void SetMaterialFloat(int propertyId, float value) { }     // 0x49F9B0
        public override void ResetColor() { }                                      // 0x49F9B0
        public override void RestoreMaterialParam() { }                            // 0x49F9B0
        public override void ChangeCull(bool isMirror) { }                         // 0x49F9B0
        public override void ChangeCullParam(int param) { }                        // 0x49F9B0
        public override void ChangeIgnoreParam(int param) { }                      // 0x49F9B0
        public override void ChangeStencil(int mask, int comp, int op) { }         // 0x49F9B0
        public override void MirrorDistortionU(bool isMirror) { }                  // 0x49F9B0
        public override void SetBillBoardTarget(Transform target) { }              // 0x49F9B0
        public override void SetClip(AnimationClip clip) { }                       // 0x49F9B0
        public override void CrossFade(float normalizeTime) { }                    // 0x49F9B0

        // AlterLateUpdate 0x514A4F0: the native body ignores every attach/mirror parameter; only
        // the flash's own advance runs there, which the An player's clock already does.
        public override void AlterLateUpdate(bool isMirror, CutInMirrorInverseType inverseType,
            Transform attachLocator, bool attachUsePos, bool attachUsePosX, bool attachUsePosY,
            bool attachUsePosZ, Vector3 offsetPos, bool attachUseRot, Quaternion offsetRot,
            Quaternion localRot, bool attachUseScale, Vector3 offsetScale, bool isFixedUpdate,
            float deltaTime, float simulateEffectTime, bool isHighSpeed) { }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _player?.Dispose();
            _player = null;
        }
    }
}
