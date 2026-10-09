// DebugOverlay — runtime debugging of post-processing state with toggles for each feature.
// Accessible via F8 key (distinct from the [LiveTime] logging keys F1/F9). Overlay shows:
//   - Each feature's active state and whether its event is subscribed
//   - Key parameters: DOF focus/forcal/maxCoC, bloom blurSize/iterations, etc.
//   - Toggle buttons to enable/disable each feature in real time
// Toggled values persist across loads; set defaults in the public ToggleXXX fields below.
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using Gallop.RenderPipeline;  // Added: needed for RenderFeature classes
using Gallop.Live.Cutt;       // Added: needed for LiveTimelineControl

namespace Gallop.Live
{
    public class DebugOverlay : MonoBehaviour
    {
        // Toggle switches — these persist as statics so they survive reloads until changed at runtime
        public bool ShowDOF = true;
        public bool ShowBloom = true;
        public bool ShowFog = false;  // fog often too weak; disable by default
        public bool ShowTiltShift = true;
        public bool ShowRadialBlur = false;

        // Runtime toggles (the actual feature controls)
        private static bool _showDOF = true;
        private static bool _showBloom = true;
        private static bool _showFog = false;
        private static bool _showTiltShift = true;
        private static bool _showRadialBlur = false;

        // Persistent toggle storage (saved in PlayerPrefs if you want it persistent across sessions)
        private const string KEY_SHOW_DOF = "DEBUG_DOF";
        private const string KEY_SHOW_BLOOM = "DEBUG_BLOOM";
        private const string KEY_SHOW_FOG = "DEBUG_FOG";
        private const string KEY_SHOW_TILT = "DEBUG_TILT";
        private const string KEY_SHOW_RADIAL = "DEBUG_RADIAL";

        private void Start()
        {
            LoadToggle(KEY_SHOW_DOF, ref _showDOF);
            LoadToggle(KEY_SHOW_BLOOM, ref _showBloom);
            LoadToggle(KEY_SHOW_FOG, ref _showFog);
            LoadToggle(KEY_SHOW_TILT, ref _showTiltShift);
            LoadToggle(KEY_SHOW_RADIAL, ref _showRadialBlur);

            // Apply the toggles immediately - sync public fields to statics
            ShowDOF = _showDOF;
            ShowBloom = _showBloom;
            ShowFog = _showFog;
            ShowTiltShift = _showTiltShift;
            ShowRadialBlur = _showRadialBlur;

            // Keyboard trigger: F8 to show/hide the entire overlay
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            // Re-load toggles on every scene switch/reload
            LoadToggle(KEY_SHOW_DOF, ref _showDOF);
            LoadToggle(KEY_SHOW_BLOOM, ref _showBloom);
            LoadToggle(KEY_SHOW_FOG, ref _showFog);
            LoadToggle(KEY_SHOW_TILT, ref _showTiltShift);
            LoadToggle(KEY_SHOW_RADIAL, ref _showRadialBlur);

            // Sync public fields to statics
            ShowDOF = _showDOF;
            ShowBloom = _showBloom;
            ShowFog = _showFog;
            ShowTiltShift = _showTiltShift;
            ShowRadialBlur = _showRadialBlur;
        }

        private void OnGUI()
        {
            // F8 toggle whole overlay
            Event e = Event.current;
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.F8)
            {
                ShowDOF = !ShowDOF;
                ShowBloom = !ShowBloom;
                ShowFog = !ShowFog;
                ShowTiltShift = !ShowTiltShift;
                ShowRadialBlur = !ShowRadialBlur;
                SaveToggle(KEY_SHOW_DOF, ShowDOF);
                SaveToggle(KEY_SHOW_BLOOM, ShowBloom);
                SaveToggle(KEY_SHOW_FOG, ShowFog);
                SaveToggle(KEY_SHOW_TILT, ShowTiltShift);
                SaveToggle(KEY_SHOW_RADIAL, ShowRadialBlur);
                Event.current.Use();
                return;
            }

            // Show overlay if ANY feature is enabled
            if (!ShowDOF && !ShowBloom && !ShowFog && !ShowTiltShift && !ShowRadialBlur) return;

            GUILayout.BeginArea(new Rect(10, 10, 450, Screen.height - 20));
            GUILayout.BeginVertical("box");

            GUILayout.Label($"DEVELOPMENT DEBUG (F8 to toggle)", GUIStyle.none, GUILayout.ExpandWidth(false));
            GUILayout.Space(5);

            DrawToggleLine(ref _showDOF, ReflowDOF());
            DrawToggleLine(ref _showBloom, ReflowBloom());
            DrawToggleLine(ref _showFog, ReflowFog());
            DrawToggleLine(ref _showTiltShift, ReflowTiltShift());
            DrawToggleLine(ref _showRadialBlur, ReflowRadialBlur());

            GUILayout.Space(10);

            // Feature statuses
            GUILayout.Label($"DOF: Active={_dofActive} Subscribed={_dofSub}", GUIStyle.none, GUILayout.ExpandWidth(false));
            GUILayout.Label($"Bloom: Active={_bloomActive} Diffusion={_bloomDiffusion} BlurSize={_blurSize:F2}", GUIStyle.none, GUILayout.ExpandWidth(false));
            GUILayout.Label($"Fog: Active={_fogActive}", GUIStyle.none, GUILayout.ExpandWidth(false));
            GUILayout.Label($"TiltShift: Active={_tiltActive}", GUIStyle.none, GUILayout.ExpandWidth(false));
            GUILayout.Space(5);

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void DrawToggleLine(ref bool enabled, string label)
        {
            bool newState = GUILayout.Toggle(enabled, label, GUILayout.Width(300));
            if (newState != enabled)
            {
                enabled = newState;
                if (label.Contains("DOF")) { EnableFeature(LiveDofRenderFeature.Active, newState); SaveToggle(KEY_SHOW_DOF, newState); }
                else if (label.Contains("Bloom")) { LiveBloomRenderFeature.DiffusionEnabled = newState; SaveToggle(KEY_SHOW_BLOOM, newState); }
                else if (label.Contains("Fog")) { GlobalFogRenderFeature.Active = newState; SaveToggle(KEY_SHOW_FOG, newState); }
                else if (label.Contains("Tilt")) { TiltShiftRenderFeature.Active = newState; SaveToggle(KEY_SHOW_TILT, newState); }
                else if (label.Contains("Radial")) { RadialBlurRenderFeature.Active = newState; SaveToggle(KEY_SHOW_RADIAL, newState); }
            }
        }

        // Feature toggles via reflection or direct access
        private bool _dofActive = true;
        private bool _dofSub = false;
        private bool _bloomActive = true;
        private bool _bloomDiffusion = true;
        private float _blurSize = 0f;
        private bool _fogActive = false;
        private bool _tiltActive = false;
        private bool _radialActive = false;

        private void Update()
        {
            // Refresh statuses once per frame
            _dofActive = LiveDofRenderFeature.Active;
            var tcField = typeof(LiveTimelineControl).GetField("OnUpdatePostEffectDOF", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            _dofSub = (tcField?.GetValue(null) != null);
            _bloomActive = LiveBloomRenderFeature.Active;
            _bloomDiffusion = LiveBloomRenderFeature.DiffusionEnabled;
            _blurSize = LiveBloomRenderFeature.BlurSize;
            _fogActive = GlobalFogRenderFeature.Active;
            _tiltActive = TiltShiftRenderFeature.Active;
            _radialActive = RadialBlurRenderFeature.Active;
        }

        private void ApplyAll()
        {
            _showDOF = ShowDOF;
            _showBloom = ShowBloom;
            _showFog = ShowFog;
            _showTiltShift = ShowTiltShift;
            _showRadialBlur = ShowRadialBlur;
        }

        private string ReflowDOF()
        {
            return "DOF (depth-of-field): " + (_showDOF ? "ON" : "OFF");
        }

        private string ReflowBloom()
        {
            return "Bloom (diffusion+bloom): " + (_bloomDiffusion ? "ON" : "OFF");
        }

        private string ReflowFog()
        {
            return "Fog: " + (_showFog ? "ON" : "OFF");
        }

        private string ReflowTiltShift()
        {
            return "TiltShift: " + (_showTiltShift ? "ON" : "OFF");
        }

        private string ReflowRadialBlur()
        {
            return "RadialBlur: " + (_showRadialBlur ? "ON" : "OFF");
        }

        private void EnableFeature(bool current, bool next)
        {
            // NO-OP since we can't directly toggle DOF from here without breaking things
            Debug.Log($"DOF toggle requested: {current} -> {next}");
        }

        private void SaveToggle(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void LoadToggle(string key, ref bool value)
        {
            value = PlayerPrefs.GetInt(key, value ? 1 : 0) == 1;
        }
    }
}
