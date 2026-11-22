using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    // Port of the game's BlinkLightController (dump.cs; chain + apply in
    // LIGHTING_PORT_BODIES.md §A2/§A4). One controller drives one blink-light root
    // (e.g. paper_lantern_a, kantou, wash_a, an LED strip, a lens-flare cluster):
    //   * Setup() walks the root's renderers, instances their materials, and creates the
    //     per-light LightContainers (≤10) sharing a de-phasing RandomRatioTable.
    //   * UpdateInfo() takes the timeline's BlinkLightUpdateInfo each frame.
    //   * Update(time) is the APPLY: it builds each light's colour (× pulse power) and
    //     writes it to the material's _BlinkLightColor / _MulColor0 (and mirrors it into
    //     any child UnityLensFlareController so the flares glow the same colour).
    public sealed class BlinkLightController
    {
        private const int RandomLength = 64;
        private const int MaxLightContainer = 10;

        private static readonly int IdBlinkLightColor = Shader.PropertyToID("_BlinkLightColor");
        private static readonly int IdMulColor0 = Shader.PropertyToID("_MulColor0");
        private static readonly int IdAppTime = Shader.PropertyToID("_AppTime");
        private static readonly int IdEmissionColor = Shader.PropertyToID("_EmissionColor");
        private static readonly int IdEmissiveColor = Shader.PropertyToID("_EmissiveColor");

        // Authentic light -> container mapping. IDA: Gallop.Live.BlinkLightController.Initialize (RVA 0x497B760)
        // parses every light renderer's NAME with this regex and uses the captured 3-digit number as the
        // light's container/colour index (RendererData.ColorIndex). The pattern `light(?<index>\d\d\d)_` is
        // verbatim from the game metadata (Il2CppDumper stringliteral.json). So the LED sprites
        // (light000_led_…, light001_led_…) chase by their authored LAYER, de-phased index×waitTime. Renderers
        // that DON'T match — the lantern GLOBE bodies (paper_lantern_a_l_01), kantou bases, wash housings —
        // are NOT blink-driven by the game (verified in-engine across every 1083 blink group).
        private static readonly System.Text.RegularExpressions.Regex LightContainerIndexRegex =
            new System.Text.RegularExpressions.Regex(@"light(?<index>[0-9][0-9][0-9])_",
                System.Text.RegularExpressions.RegexOptions.Compiled);
        // REMOVED 2026-10-25: `BulbSteadyGlow` (was 1.3f). It existed only to drive `_AddColor` on the
        // un-matched (ColorIndex == -1) body meshes, which the game never drives at all — see the
        // ResolveColorProperty and Update notes below. The housings/globes are lit by the stage ambient
        // channel (_AmbientColor) exactly as in the game.

        // HDR EMISSION on the pulse-driven LIGHT sprites (ColorIndex>=0: the light000_led_*, light00N_washlight_*
        // billboards = the actual point lights). 2026-06-23: the official frames have bright source POPS
        // everywhere (luma>0.85 = 6-23% of pixels) that UmaViewer entirely lacked (hi~0). Root cause: the blink
        // palette is LDR (peaks ~0.44), so the driven sprite colour never crossed the bloom bright-pass (~0.85)
        // -> the LEDs never bloomed/popped, and the postFilm grade darkened them further. The game's sources are
        // HDR; ours weren't. FIX: multiply the LED-sprite emit by this gain so the sprites go HDR (>1) in the
        // HDR camera buffer -> they cross the bloom threshold, the tight bloom fires + pops them to white cores,
        // and they SURVIVE the grade as bright highlights (like the official). Only the LIGHT sprites get this.
        // 🔧 calibrated to D:/ppap/frames; tune with the bloom BloomScale.
        public static float LedEmissionGain = 1.0f;   // LITERAL (2026-10-11): the game writes palette × power raw — no gain. The old 4.0 was a bloom-gate-era fudge; with the raw chain live it over-brightened the LEDs 4x.

        // Shared across every blink light so lights de-phase consistently (§A1).
        private static RandomRatioTable _sharedRandomTable;
        public static RandomRatioTable SharedRandomTable
        {
            get
            {
                if (_sharedRandomTable == null)
                {
                    _sharedRandomTable = new RandomRatioTable();
                    _sharedRandomTable.Generate(RandomLength, 4, 0);
                }
                return _sharedRandomTable;
            }
        }

        private sealed class RendererData
        {
            public Renderer Renderer;
            public Material Material;
            public int ColorIndex;
            public UnityLensFlareController Flare;
            public int ColorPropId;
            public bool UseEmission;
            public bool HasAppTime;
        }

        private bool _isInitialized;
        private bool _isBeamLight;
        private LightBlendMode _lightBlendMode;
        private BlinkLightPattern _pattern;
        private BlinkLightColorType _colorType;
        private Color[] _color0Array;
        private Color[] _color1Array;
        private bool[] _isReverseHueArray;
        private LightContainer[] _lightContainerArray;
        private Color[] _currentColorArray;
        private RendererData[] _rendererDataArray;
        private int _colorGroupCount = 1; // distinct light-layer indices (game's LightContainerCount) — colour-rotation modulus
        private LiveStageRuntimeBlink.ControllerState _native;

        public int LightContainerCount => _native != null ? _native.GroupCount : _lightContainerArray != null ? _lightContainerArray.Length : 0;
        public bool IsInitialized => _native != null ? _native.IsInitialized : _isInitialized;
        public bool SetupNative(int prefabIndex, GameObject root, bool isBeamLight,
            System.Func<int, int, float> random, System.Action<Material> translate)
        {
            if (_native != null) throw new System.InvalidOperationException("Native blink is already bound.");
            var state = new LiveStageRuntimeBlink.ControllerState(root, isBeamLight, random, translate);
            if (!state.IsInitialized) { state.Dispose(); return false; }
            _native = state; return true;
        }
        public void SetupNativeWashLightParams() => _native?.SetupWashLightParams();
        public void ReleaseNative() { var state = _native; _native = null; state?.Dispose(); }

        public bool TryGetCurrentColor(int index, out Color color)
        {
            if (_native != null) return _native.TryGetColor(index, out color);
            // October TryGetCurrentColor 0x4D618A0 returns the bounds-checked current
            // power-applied array, before material gain/ambient. Never divide out pulse power.
            color = default;
            if (_currentColorArray == null || (uint)index >= (uint)_currentColorArray.Length) return false;
            color = _currentColorArray[index];
            return true;
        }

        public void Initialize()
        {
            // Ensure the shared de-phase table exists; per-light state is built in Setup.
            _ = SharedRandomTable;
        }

        // Walk the root's renderers and build the per-light driver. Returns false (and
        // stays uninitialised) if the root has no usable renderer.
        public bool Setup(int index, GameObject root, RandomRatioTable randomTable,
            System.Func<Renderer, Material> borrowedMaterial = null)
        {
            if (root == null)
            {
                return false;
            }
            var table = randomTable ?? SharedRandomTable;
            string lname = root.name.ToLowerInvariant();
            _isBeamLight = lname.Contains("wash") || lname.Contains("beam");

            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var list = new List<RendererData>();
            foreach (var r in renderers)
            {
                if (r == null || (r is ParticleSystemRenderer))
                {
                    continue;
                }
                // A stage may already own the exact runtime first-slot material. Asking Unity
                // for r.material again clones it and disconnects the BgColor2 property holder.
                var mat = borrowedMaterial?.Invoke(r);
                if (mat == null || r.sharedMaterial != mat) mat = r.material;
                if (mat == null)
                {
                    continue;
                }
                var rd = new RendererData
                {
                    Renderer = r,
                    Material = mat,
                    Flare = r.GetComponent<UnityLensFlareController>(),
                };
                ResolveColorProperty(rd);
                // WASH BEAM single-sided fix: the wash beam billboards (light00N_washlight_*_billboard) are
                // single-sided LightBlink cards; their BillboardController orients forward AWAY from the live cam
                // (dot(fwd,toCam)=-1), so default Cull Back makes the live cam see the CULLED face -> the beam is
                // visible from ONE side only (user-reported). Swap ONLY these beam billboards to the double-sided
                // LightBlink variant (Cull Off) so the beam renders from both sides. Changing .shader on the
                // instanced material preserves its property values, and ColorPropId was resolved above against the
                // (still _BlinkLightColor) LightBlink material, so the blink drive is unchanged. Narrow selector:
                // "washlight"+"billboard"+LightBlink shader -> excludes the LED-dot sprites (no "billboard"), the
                // housings (Default shader), and other LightBlink groups (lanterns/kantou/LED -> no "washlight").
                {
                    string rendName = (rd.Renderer != null ? rd.Renderer.name : string.Empty).ToLowerInvariant();
                    string shName = mat.shader != null ? mat.shader.name : string.Empty;
                    if (rendName.Contains("washlight") && rendName.Contains("billboard") && shName.Contains("LightBlink"))
                    {
                        var dsShader = Shader.Find("Hidden/Gallop/LightBlinkDoubleSided");
                        if (dsShader != null) mat.shader = dsShader; // mat == rd.Material (instanced); props preserved
                    }
                }
                rd.HasAppTime = mat.HasProperty(IdAppTime);
                list.Add(rd);
            }

            if (list.Count == 0)
            {
                return false;
            }

            // Authentic container assignment (IDA: BlinkLightController.Initialize @ RVA 0x497B760).
            // ColorIndex = the 3-digit number captured from the renderer's name by LightContainerIndexRegex
            // (the light LAYER: light000_/light001_/…) — the LEDs chase by layer, de-phased index×waitTime.
            // Bodies that don't match get ColorIndex = -1 and are NOT pulsed (the game skips them; see Update).
            // (Replaces the old i % containerCount = raw GetComponentsInChildren order, which scrambled the
            // de-phase so the lanterns pulsed ~together instead of chasing by their authored layer.)
            int maxIndex = -1;
            var distinct = new HashSet<int>();
            foreach (var rd in list)
            {
                string rname = rd.Renderer != null ? rd.Renderer.name : string.Empty;
                var m = LightContainerIndexRegex.Match(rname);
                if (m.Success && int.TryParse(m.Groups["index"].Value, out int li))
                {
                    rd.ColorIndex = Mathf.Clamp(li, 0, MaxLightContainer - 1);
                    if (rd.ColorIndex > maxIndex) maxIndex = rd.ColorIndex;
                    distinct.Add(rd.ColorIndex);
                }
                else
                {
                    rd.ColorIndex = -1; // body mesh (globe/base/housing) — steady, not blink-driven
                }
            }
            _rendererDataArray = list.ToArray();

            // One LightContainer per layer index 0..maxIndex (the game allocates 10 and uses the lower slots;
            // sizing to maxIndex+1 is equivalent — the de-phase of container i is always i×waitTime). The
            // colour-rotation modulus is the count of DISTINCT layers (the game's LightContainerCount).
            int containerCount = Mathf.Clamp(maxIndex + 1, 1, MaxLightContainer);
            _colorGroupCount = Mathf.Clamp(distinct.Count, 1, containerCount);
            _lightContainerArray = new LightContainer[containerCount];
            for (int i = 0; i < containerCount; i++)
            {
                _lightContainerArray[i] = new LightContainer(i, table);
            }
            _currentColorArray = new Color[containerCount];

            _isInitialized = true;
            return true;
        }

        // Pick the material property the blink colour writes to: _BlinkLightColor for
        // normal lights, _MulColor0 for beam/wash, falling back to the emission slot so a
        // material that exposes neither still lights up. Guards keep SetColor from being a
        // silent no-op on materials that lack the authored property (§A4).
        //
        // REMOVED 2026-10-25: the `_AddColor` routing. The port used to send any
        // non-LightBlink material that declares `_AddColor` but not `_MulColor0` (i.e. the
        // `Gallop/3D/Live/Stage/Default` stage shader) to `_AddColor`, so the paper-lantern
        // globes AND the wash-fixture housings (stand_/arm_/swing_washlight_*) were driven
        // with `palette × BulbSteadyGlow(1.3)`.
        //
        // That is invented. The decoded game controller (Lighting/BlinkLightController.cs
        // Update pass 2, lines 407-442) writes ONLY `_MulColor0` / `_BlinkLightColor` (+
        // `_AppTime` for beam lights) — there is no `_AddColor` path anywhere in it, and no
        // steady-body branch. `_AddColor` is authored (0,0,0) on every Stage/Default material
        // and is not driven by any timeline channel (SHADER_FINDINGS.md:216-222).
        //
        // The visible symptom: the wash group's palette container 0 is green
        // (0.349,1.0,0.176), so `× 1.3` produced `_AddColor = (0.454,1.300,0.229,1.300)` —
        // measured in-engine — and every wash housing glowed solid green.
        //
        // The game also never puts these bodies in the controller at all: Initialize requires
        // the name to match `light(?<index>\d\d\d)_` AND the GameObject to carry a `Light`
        // component (decoded lines 138-146). The port's `ColorIndex < 0` branch below now
        // skips them for the same reason.
        private void ResolveColorProperty(RendererData rd)
        {
            var mat = rd.Material;
            int preferred = _isBeamLight ? IdMulColor0 : IdBlinkLightColor;
            int alternate = _isBeamLight ? IdBlinkLightColor : IdMulColor0;

            if (mat.HasProperty(preferred))
            {
                rd.ColorPropId = preferred;
            }
            else if (mat.HasProperty(alternate))
            {
                rd.ColorPropId = alternate;
            }
            else if (mat.HasProperty(IdEmissionColor))
            {
                rd.ColorPropId = IdEmissionColor;
                rd.UseEmission = true;
            }
            else if (mat.HasProperty(IdEmissiveColor))
            {
                rd.ColorPropId = IdEmissiveColor;
                rd.UseEmission = true;
            }
            else
            {
                rd.ColorPropId = preferred; // no match — write anyway (no-op), keeps code uniform
            }
        }

        // RVA 0x7F558B8 — store the timeline state and distribute it to each light.
        public void UpdateInfo(ref BlinkLightUpdateInfo info)
        {
            if (_native != null) { _native.SetInfo(ref info); return; }
            if (!_isInitialized)
            {
                return;
            }
            _lightBlendMode = info.LightBlendMode;
            _pattern = info.pattern;
            _colorType = info.colorType;
            _color0Array = info.color0Array;
            _color1Array = info.color1Array;
            _isReverseHueArray = info.isReverseHueArray;
            for (int i = 0; i < _lightContainerArray.Length; i++)
            {
                _lightContainerArray[i].SetUpdateInfo(ref info, _lightContainerArray.Length);
            }
        }

        // RVA 0x7F554AC — the per-frame apply.
        public void Update(float currentTime)
        {
            if (_native != null) { _native.Publish(currentTime); return; }
            if (!_isInitialized)
            {
                return;
            }
            int cnt = _lightContainerArray.Length;

            // loop 1: per-light colour = palette colour (by colourType) × pulse power.
            for (int i = 0; i < cnt; i++)
            {
                var c = _lightContainerArray[i];
                c.Update();
                float power = c.CurrentPower;
                if (_pattern == BlinkLightPattern.None)
                {
                    // DECODED (BlinkLightController.Update RVA 0x497C7C0, None branch):
                    //     _currentColorArray[i] = ScaleRGB(_color0Array[i], colorPower);
                    // ScaleRGB multiplies RGB by the container power and zeroes alpha.
                    //
                    // The port previously wrote the palette colour RAW here, dropping the power
                    // factor. That is the "opaque washlight" bug: the 1083 wash group
                    // (pfb_env_live10129_blinklight_wash_a_000) is authored pattern=None with
                    // powerArray = 0, so the game renders its beams BLACK (measured live at
                    // t=24.36 s: _currentPower = [0,0,0], _currentColorArray = (0,0,0,0)) while
                    // the port rendered them at full palette brightness — 24 additive beam cards
                    // at ~1.0 tint, which saturate to a solid gold column.
                    _currentColorArray[i] = SafeColor(_color0Array, i) * power;
                }
                else
                {
                    switch (_colorType)
                    {
                        case BlinkLightColorType.Ascend:
                            // Game indexes the palette by (containerIndex + loopCount) % LightContainerCount,
                            // where LightContainerCount = the DISTINCT light-layer count (_colorGroupCount).
                            _currentColorArray[i] = SafeColor(_color0Array, Mod(i + c.LoopCount, _colorGroupCount)) * power;
                            break;
                        case BlinkLightColorType.Descend:
                            _currentColorArray[i] = SafeColor(_color0Array, Mod(i - c.LoopCount, _colorGroupCount)) * power;
                            break;
                        case BlinkLightColorType.Switch:
                            _currentColorArray[i] = ((c.LoopCount & 1) != 0
                                ? SafeColor(_color1Array, i)
                                : SafeColor(_color0Array, i)) * power;
                            break;
                        default: // Blend
                            Color blended = GetColor(SafeColor(_color0Array, i), SafeColor(_color1Array, i),
                                c.CurrentHRatio, c.CurrentSRatio, c.CurrentVRatio, SafeBool(_isReverseHueArray, i));
                            _currentColorArray[i] = blended * power;
                            break;
                    }
                }

                // DECODED (same method, last statement of the per-cell loop):
                //     _currentColorArray[i].w = 0f;
                // The game clears alpha for EVERY pattern/colorType path, after the colour is
                // computed. The beam shaders ignore alpha under `Blend One One`, but the value is
                // still observable (and any future alpha-blended variant would inherit it).
                Color cell = _currentColorArray[i];
                cell.a = 0f;
                _currentColorArray[i] = cell;
            }

            // loop 2: push each light's colour to its renderer material + lens flare.
            // The authored blink palette is LDR (1083 peaks ~0.44), so palette×power never crosses the
            // bloom bright-pass threshold — the bulbs show colour but never GLOW. Lift the driven colour
            // into HDR by the config-driven gain so peaks clip past the threshold and spread the festival
            // halo (decoded/BULB_GLOW_FIX.md FIX B). Sourced from live_bloom_config.json, NOT a literal.
            float blinkGain = Gallop.RenderPipeline.LiveBloomRenderFeature.BlinkEmissionGain;
            for (int i = 0; i < _rendererDataArray.Length; i++)
            {
                var rd = _rendererDataArray[i];
                if (rd.Material == null)
                {
                    continue;
                }
                Color col;
                if (rd.ColorIndex >= 0)
                {
                    col = _currentColorArray[Mod(rd.ColorIndex, _currentColorArray.Length)];
                }
                else
                {
                    // Unmatched body mesh (no `lightNNN_` token in the name) -> the GAME never drives it.
                    // Decoded Initialize (Lighting/BlinkLightController.cs:138-146) skips such renderers
                    // outright: the name must match `light(?<index>\d\d\d)_` AND the GameObject must carry
                    // a `Light` component, otherwise `continue` before the renderer is ever added to
                    // _rendererDataArray. So there is no steady-body path, no _AddColor write, and no
                    // BulbSteadyGlow gain in the game.
                    //
                    // The port used to hold these bodies at `color0Array[0] × 1.3` via `_AddColor`, which
                    // made every wash-fixture housing glow solid green (measured `_AddColor =
                    // (0.454,1.300,0.229,1.300)`). Removed 2026-10-25 — the housings are lit only by the
                    // stage ambient channel (_AmbientColor), exactly as in the game.
                    continue;
                }
                // LIGHT sprites (ColorIndex>=0). DECODED WRITE (BlinkLightController.Update
                // RVA 0x497C7C0, 2026-10-11): the game pushes the computed colour RAW — palette × power, no
                // emission gain, no ambient-scale term (dark sections come from the authored palette), plus
                // SetFloat(_AppTime) for beam lights only. The former LedEmissionGain 4.0 x BlinkEmissionGain
                // x StageAmbientScale stack was a fudge from the era when the bloom gate was closed (bloom did
                // nothing, so brightness was brute-forced into the emissive); with the raw bloom chain live
                // (GateThreshold 0, literal 0.85 prefilter) it over-brightened the LEDs 4x ("fully visible"
                // instead of the game's subtle glow). LedEmissionGain stays as an emergency static, default
                // LITERAL 1.0.
                float srcGain = LedEmissionGain;
                Color emit = col * blinkGain * srcGain;
                emit.a = col.a;
                rd.Material.SetColor(rd.ColorPropId, emit);
                if (rd.UseEmission)
                {
                    rd.Material.EnableKeyword("_EMISSION");
                }
                if (_isBeamLight && rd.HasAppTime)
                {
                    rd.Material.SetFloat(IdAppTime, currentTime);
                }
                if (rd.Flare != null)
                {
                    rd.Flare.Color = col;
                }
                // NOTE: ApplyLightBlendMode (LightBlendMode -> material blend) is intentionally a
                // no-op for now; _BlinkLightColor is the dominant effect (§A4). Revisit if a wash
                // light needs additive vs multiply compositing.
            }
        }

        // HSV blend of two colours by per-light random H/S/V ratios, with optional
        // reverse-hue (§A "GetColor").
        private static Color GetColor(Color c0, Color c1, float hRatio, float sRatio, float vRatio, bool isReverseHue)
        {
            Color.RGBToHSV(c0, out float h0, out float s0, out float v0);
            Color.RGBToHSV(c1, out float _, out float s1, out float v1);
            float revH = isReverseHue ? h0 - 1f : h0;
            float h = Mathf.Lerp(h0, revH, Mathf.Clamp01(hRatio));
            if (h < 0f)
            {
                h += 1f;
            }
            float s = Mathf.Lerp(s0, s1, Mathf.Clamp01(sRatio));
            float v = Mathf.Lerp(v0, v1, Mathf.Clamp01(vRatio));
            Color outc = Color.HSVToRGB(Mathf.Clamp01(h), Mathf.Clamp01(s), Mathf.Clamp01(v));
            outc.a = 1f;
            return outc;
        }

        private static Color SafeColor(Color[] arr, int idx)
        {
            if (arr == null || arr.Length == 0)
            {
                return Color.black;
            }
            return arr[Mod(idx, arr.Length)];
        }

        private static bool SafeBool(bool[] arr, int idx)
        {
            if (arr == null || arr.Length == 0)
            {
                return false;
            }
            return arr[Mod(idx, arr.Length)];
        }

        private static int Mod(int a, int n)
        {
            if (n <= 0)
            {
                return 0;
            }
            return ((a % n) + n) % n;
        }
    }
}
