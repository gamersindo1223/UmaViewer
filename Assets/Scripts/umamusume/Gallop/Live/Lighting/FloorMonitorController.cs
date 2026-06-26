using UnityEngine;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    // Renders the reference-calibrated floor LIGHT-POOL (the visible Tier-3 deliverable).
    //
    // NOT decoded: investigation found NO authored floor-pool source for 1083 — the monitorControl channel is
    // intro-only/inert (LightImageNo=0, black base, dispID 1->0 by f499), projecterList is empty, and there is no
    // floor-pool object in the bundle (ground_001 is the unlit Stage/Default plane). The official floor reads as
    // warm STAGE-LIGHTING (frames 3500/4000), which UmaViewer's unlit floor doesn't reproduce. So this is a
    // reference-calibrated approximation (🔧, tuned to D:/ppap) — a centered additive radial-glow card laid flat
    // on the floor, tinted by the bgColor1 stage ambient (StageAmbientScale) so it tracks the section (bright
    // festival / dim gag) and never washes a dark close-up.
    //
    // The faithful monitorControl channel (LiveTimelineKeyMonitorControlData) is routed here via UpdateInfo and
    // MODULATES the pool ONLY when it carries a meaningful (non-black) colour — for 1083 its keys are inert, so the
    // visible pool is the calibrated ambient-tracked base.
    public sealed class FloorMonitorController
    {
        // ===== 🔧 reference-calibrated knobs (NOT decoded — tuned to D:/ppap frames 3500/4000) =====
        // The pool glows in the bgColor1 stage-ambient COLOUR (so it tracks the section: warm festival, dim gag),
        // lifted by PoolGain and pushed slightly warm by PoolWarmTint. This is the closest practical match to the
        // official (whose floor colour comes from the section lighting, not a fixed pool).
        public static float PoolGain = 0.6f;          // floor-pool brightness vs the ambient it tracks (calibrated:
                                                       // pool _Color ~(0.55,0.33,0.30) at festival ≈ official floor (0.535,0.325,0.389))
        public static Color PoolWarmTint = new Color(1.0f, 0.92f, 0.80f); // slight warm push (festival floor lights)
        public static float PoolSize = 80f;           // pool diameter (covers the stage-centre floor)
        public static float FloorY = 0.06f;           // just above ground_001 (z-fight-safe)

        private static readonly int IdMainTex = Shader.PropertyToID("_MainTex");
        private static readonly int IdColor = Shader.PropertyToID("_Color");

        private GameObject _go;
        private Material _mat;
        private Texture2D _radial;
        private bool _init;

        // monitorControl channel state (applied only when non-inert)
        private bool _chanActive;
        private Color _chanColor = Color.white;

        public bool IsInitialized => _init;

        public bool Setup(Transform stageRoot)
        {
            if (_init)
            {
                return true;
            }
            var shader = Shader.Find("Hidden/Gallop/FloorPool");
            if (shader == null)
            {
                return false;
            }
            _radial = BuildRadial(256);
            _go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _go.name = "FloorLightPool(Gen)";
            var col = _go.GetComponent<Collider>();
            if (col != null)
            {
                Object.Destroy(col);
            }
            if (stageRoot != null)
            {
                _go.transform.SetParent(stageRoot, false);
            }
            _go.transform.position = new Vector3(0f, FloorY, 0f);
            _go.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // lie flat on the floor (Cull Off -> visible from above)
            _go.transform.localScale = new Vector3(PoolSize, PoolSize, 1f);

            _mat = new Material(shader);
            _mat.SetTexture(IdMainTex, _radial);
            _mat.SetColor(IdColor, Color.black);

            var mr = _go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = _mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;

            _init = true;
            return true;
        }

        // Route the monitorControl channel here. Only modulates the pool when the key carries a meaningful colour;
        // 1083's keys are inert (black BaseColor / LightImageNo=0), so the calibrated base is left untouched.
        public void UpdateInfo(ref MonitorControlUpdateInfo info)
        {
            Color c = info.baseColor * info.colorFade;
            float lum = c.r + c.g + c.b;
            _chanActive = info.IsEnabled && lum > 0.01f;
            _chanColor = _chanActive ? c : Color.white;
        }

        // Per-frame apply. `ambient` = the bgColor1 stage-ambient COLOUR (color x power) from
        // StageController.SetStageAmbientColor: the pool glows in the section's actual lighting colour and dims with
        // it (warm festival -> dim gag), tracking the scene rather than a fixed tint. PoolGain/PoolWarmTint are the
        // 🔧 calibration knobs (NOT decoded). The monitorControl channel multiplies in only when it carries a real
        // colour (other songs; inert for 1083).
        public void Tick(Color ambient)
        {
            if (!_init || _mat == null)
            {
                return;
            }
            Color pool = new Color(ambient.r * PoolWarmTint.r, ambient.g * PoolWarmTint.g, ambient.b * PoolWarmTint.b) * PoolGain;
            if (_chanActive)
            {
                pool *= _chanColor;
            }
            pool.a = 0f;
            _mat.SetColor(IdColor, pool);
        }

        public void Release()
        {
            if (_mat != null)
            {
                Object.Destroy(_mat);
            }
            if (_radial != null)
            {
                Object.Destroy(_radial);
            }
            if (_go != null)
            {
                Object.Destroy(_go);
            }
            _mat = null;
            _radial = null;
            _go = null;
            _init = false;
        }

        // A soft radial gradient (centre alpha 1 -> edge 0, smoothstep) in the alpha channel.
        private static Texture2D BuildRadial(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false, true)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            float c = (n - 1) * 0.5f;
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float dx = (x - c) / c;
                    float dy = (y - c) / c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * (3f - 2f * a); // smoothstep
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            }
            t.SetPixels(px);
            t.Apply(false, false);
            return t;
        }
    }
}
