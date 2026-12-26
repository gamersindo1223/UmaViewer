// DebugOverlay — a READ-ONLY runtime monitor for the live post-processing state.
//
// It deliberately has NO feature toggles. An earlier revision carried checkboxes that called
// LiveBloomRenderFeature.DiffusionEnabled / GlobalFogRenderFeature.Active / TiltShiftRenderFeature.Active
// at runtime, and an F8 key that flipped every one of them. That is not safe: the features' statics are
// re-derived from the timeline every frame (Director.ApplyDOF -> LiveDofRenderFeature.SetParams,
// LiveBloomRenderFeature.SetParams, ...), so a toggle either did nothing or fought the timeline and left
// a stale value that silently corrupted the next measurement. Those toggles are gone.
// To disable a feature, change the AUTHORED data (or the feature's own static default) — not this overlay.
//
// F8 shows/hides the overlay panel itself. That affects only this HUD's visibility, never a render feature.
using System;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using Gallop.RenderPipeline;  // RenderFeature classes
using Gallop.Live.Cutt;       // LiveTimelineControl

namespace Gallop.Live
{
    public class DebugOverlay : MonoBehaviour
    {
        private const KeyCode ToggleKey = KeyCode.F8;

        private bool _visible = false;

        // Read-only status, refreshed once per frame in Update().
        private bool   _dofActive;
        private bool   _dofSubscribed;
        private float  _dofMaxCoC;
        private float  _dofFocus;
        private int    _dofLevels;
        private string _dofSteps = "";
        private bool   _bloomActive;
        private bool   _bloomDiffusion;
        private float  _bloomBlurSize;
        private bool   _fogActive;
        private bool   _tiltActive;
        private bool   _radialActive;
        private float  _liveTime = -1f;

        // Frame cost. These are measurements only; nothing here feeds back into the render path.
        private float _frameMs;
        private float _frameMsPeak;
        private float _frameWindow;
        private long  _gcBytes;
        private ProfilerRecorder _gcRecorder;

        private LiveTimelineControl _timelineControl;
        private Director _director;

        private static readonly System.Reflection.FieldInfo DoOfEventField =
            typeof(LiveTimelineControl).GetField(
                "OnUpdatePostEffectDOF",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic);

        private static readonly System.Reflection.FieldInfo LiveTimeField =
            typeof(Director).GetField(
                "_liveCurrentTime",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic);

        private void Awake()
        {
#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
            enabled = false;
#endif
        }

        private void OnEnable()
        {
#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
            enabled = false;
            return;
#endif
            DontDestroyOnLoad(gameObject);
            // Built-in marker on Unity 2021+; if this platform does not publish it the recorder
            // stays invalid and the overlay prints n/a instead of failing.
            try { _gcRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame"); }
            catch (Exception) { _gcRecorder = default; }
        }

        private void OnDisable()
        {
            if (_gcRecorder.Valid) _gcRecorder.Dispose();
        }

        private void TrackFrameCost()
        {
            float ms = Time.unscaledDeltaTime * 1000f;
            // One-pole smoothing hides the per-frame jitter; the peak keeps single hitches visible.
            _frameMs = _frameMs <= 0f ? ms : _frameMs + (ms - _frameMs) * 0.1f;
            if (ms > _frameMsPeak) _frameMsPeak = ms;
            _frameWindow += Time.unscaledDeltaTime;
            if (_frameWindow >= 1f) { _frameWindow = 0f; _frameMsPeak = ms; }
            _gcBytes = _gcRecorder.Valid ? _gcRecorder.LastValue : -1L;
        }

        private void RefreshRefs()
        {
            if (_timelineControl == null) _timelineControl = FindObjectOfType<LiveTimelineControl>();
            if (_director == null) _director = FindObjectOfType<Director>();
        }

        private void Update()
        {
            RefreshRefs();
            TrackFrameCost();

            _dofActive    = LiveDofRenderFeature.Active;
            _dofMaxCoC    = LiveDofRenderFeature.MaxCoC;
            _dofFocus     = LiveDofRenderFeature.FocusDistance;
            _dofLevels    = LiveDofRenderFeature.BlurLevels;
            _bloomActive  = LiveBloomRenderFeature.Active;
            _bloomDiffusion = LiveBloomRenderFeature.DiffusionEnabled;
            _bloomBlurSize  = LiveBloomRenderFeature.BlurSize;
            _fogActive    = GlobalFogRenderFeature.Active;
            _tiltActive   = TiltShiftRenderFeature.Active;
            _radialActive = RadialBlurRenderFeature.Active;

            // Reading an INSTANCE field/event requires a target object. Calling GetValue(null) on a
            // non-static member throws TargetException (the crash this method previously produced ~every
            // frame). Guard on the instance, and guard the whole read — it runs every frame in play mode,
            // so a throw here spams the console and buries real errors.
            try
            {
                _dofSubscribed = _timelineControl != null &&
                                 DoOfEventField != null &&
                                 DoOfEventField.GetValue(_timelineControl) != null;
                _liveTime = _director != null && LiveTimeField != null
                    ? (float)LiveTimeField.GetValue(_director)
                    : -1f;
            }
            catch (Exception)
            {
                _dofSubscribed = false;
                _liveTime = -1f;
            }
        }

        private void OnGUI()
        {
#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
            return;
#endif
            Event e = Event.current;
            if (e.type == EventType.KeyDown && e.keyCode == ToggleKey)
            {
                _visible = !_visible;   // overlay visibility only — never a render feature
                e.Use();
            }
            if (!_visible) return;

            GUILayout.BeginArea(new Rect(10, 10, 460, Screen.height - 20));
            GUILayout.BeginVertical("box");
            GUILayout.Label($"LIVE POST-PROCESS MONITOR (read-only) — {ToggleKey} to hide");
            GUILayout.Label($"t={_liveTime:F3}s  frame={Time.frameCount}");
            GUILayout.Label(_gcBytes >= 0
                ? $"frame={_frameMs:F1}ms  peak={_frameMsPeak:F1}ms  gc={_gcBytes / 1024f:F1}KB"
                : $"frame={_frameMs:F1}ms  peak={_frameMsPeak:F1}ms  gc=n/a");
            GUILayout.Space(6);

            GUILayout.Label($"DOF       : Active={_dofActive}  Subscribed={_dofSubscribed}");
            GUILayout.Label($"            focus={_dofFocus:F2}m  maxCoC={_dofMaxCoC:F0}px  levels={_dofLevels}");
            if (!string.IsNullOrEmpty(_dofSteps)) GUILayout.Label($"            {_dofSteps}");
            GUILayout.Label($"Bloom     : Active={_bloomActive}  Diffusion={_bloomDiffusion}  blurSize={_bloomBlurSize:F2}");
            GUILayout.Label($"Fog       : Active={_fogActive}");
            GUILayout.Label($"TiltShift : Active={_tiltActive}");
            GUILayout.Label($"RadialBlur: Active={_radialActive}");

            GUILayout.Space(6);
            GUILayout.Label("Values are read from the feature statics; nothing here can change them.");
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }
    }
}
