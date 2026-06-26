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
        private static readonly int IdAddColor = Shader.PropertyToID("_AddColor");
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
        // The game leaves the warm GLOBE bodies un-driven (lit by material + the LED bloom). UmaViewer's globe
        // meshes are otherwise unlit, so hold them at a STEADY fraction of the authored warm blink colour
        // (color0Array[0], from the .cutt) — replacing the old pulsing _AddColor drive that made the globes
        // "blink together". 🔧 tunable steady level. RAISED 0.5 -> 0.9 (2026-06-23, user "lanterns don't light
        // up"): at 0.5 the globe/wash _AddColor peaked ~0.5, BELOW the bloom bright-pass threshold (~0.85), so
        // they showed a warm tint but never GLOWED; 0.9 pushes color0 (peaks ~1.0) past the threshold so the
        // paper-lantern garland + the green wash fixtures bloom like the official festival frames. Applies to
        // ALL un-driven (ColorIndex=-1) bodies routed to _AddColor — i.e. the lantern globes AND the wash
        // fixtures (now that they route to _AddColor, see ResolveColorProperty). The contained two-layer bloom
        // (GlowScale 0.06) keeps this from washing the frame.
        public static float BulbSteadyGlow = 1.3f;   // HDR (>1) so the warm globes + green wash fixtures glow past the bloom HDR floor (~1.0) like the official lanterns; the bloom-threshold floor isolates them from the LDR dancers. CALIBRATED to D:/ppap/frames: 1.3 gives a warm lantern glow without washing the dancers — HIGHER (1.6+) blooms hard and the wide halo spreads onto nearby characters (a fundamental LDR-scene + bloom-spread limit; the official's full source-pop needs a true HDR pipeline). (was 0.9 = sub-bloom warm tint.)

        // HDR EMISSION on the pulse-driven LIGHT sprites (ColorIndex>=0: the light000_led_*, light00N_washlight_*
        // billboards = the actual point lights). 2026-06-23: the official frames have bright source POPS
        // everywhere (luma>0.85 = 6-23% of pixels) that UmaViewer entirely lacked (hi~0). Root cause: the blink
        // palette is LDR (peaks ~0.44), so the driven sprite colour never crossed the bloom bright-pass (~0.85)
        // -> the LEDs never bloomed/popped, and the postFilm grade darkened them further. The game's sources are
        // HDR; ours weren't. FIX: multiply the LED-sprite emit by this gain so the sprites go HDR (>1) in the
        // HDR camera buffer -> they cross the bloom threshold, the tight bloom fires + pops them to white cores,
        // and they SURVIVE the grade as bright highlights (like the official). Only the LIGHT sprites get this
        // (the globe/arm BODIES stay at BulbSteadyGlow so metal/paper doesn't over-glow). 🔧 calibrated to
        // D:/ppap/frames; tune with the bloom BloomScale.
        public static float LedEmissionGain = 4.0f;   // CALIBRATED: 4 = mild HDR on the LED/lamp sprites (they glow a touch more); higher pops harder but the wide bloom halo washes neighbours.

        // EMISSION gain for the wash BEAM billboard cards (light00N_washlight_*_billboard) — SEPARATE from
        // LedEmissionGain. 2026-06-26 (user "fix shown where it shouldn't be the light thingy", image #6): the
        // wash beam cards match the light00N_ regex (ColorIndex>=0) so they were getting the SAME 4.0 LED-dot HDR
        // gain. On a tiny LED DOT 4.0 just pops a bright core; on a 15u BEAM CARD, when a timeline camera frames
        // one broad-on (e.g. the stage-left telephoto cut at f1400, card 9.2u away, _BlinkLightColor (4,2.55,0)),
        // it BLAZES into a full-screen yellow column the official never shows (the official's wash beams are SUBTLE
        // everywhere — small floor-edge fixtures + the faint diagonal beam at frame_3606, never a blazing column).
        // The LightBlink shader has NO angular falloff (decoded program 0: normalCorrection is a binary edge-on cull,
        // |N·V|>=0.001?1:0 — full brightness from the front face), so the only lever is the gain. Gain 1.0 stopped the
        // full-frame BLAZE but the beam still read as a hard yellow shaft from telephoto SIDE cuts (image #7, f1830).
        // RE-INVESTIGATED 2026-06-26 (user image #7 + "compare to IDA / investigate the camera"):
        //   (1) IDA — the GAME applies NO emission gain at all. Decoded BlinkLightController.Update (RVA 0x497C7C0,
        //       _work/BlinkLightController.bodies.txt ~L974) writes material.SetColor(propID, currentColorArray[idx])
        //       where currentColorArray = paletteColor × pulsePower. So the decoded beam = color×power (peak ≤1.0);
        //       at BlinkEmissionGain=1 & StageAmbientScale=1, BeamEmissionGain=1.0 already == that. LedEmissionGain 4.0
        //       is a pure UmaViewer bloom-compensation HACK (the LDR palette can't cross our bloom bright-pass else).
        //   (2) The CAMERA is faithful, NOT a bug: UmaViewer's f1830 cam (13.2,2.4,-1.6) == the authored .cutt
        //       cameraPosKeys f1826 (13.09,2.47,-1.57). It reproduces the game's stage-right telephoto cut correctly.
        //   (3) Yet the OFFICIAL recording shows NO hard wash beam ANYWHERE (frames 1340-1480, 1840-1920 incl. frame_1880
        //       — the closest match to that cut under fast-cut drift): only the small floor-edge fixtures glow. So our
        //       beam over-pops vs the official even at the decoded brightness — a bloom-pipeline difference (our 4.0 LED
        //       hack over-blooms the big 15u cards), not a wrong value/camera.
        // FIX: lower the beam-card gain to 0.3 — a deliberate BELOW-decoded deviation, justified because the official's
        // ground-truth rendering shows no hard beam shaft (our bloom over-pops the raw color×power). At 0.3 the f1400/
        // f1830 beam reads as a faint soft glow (in-engine sweep: 0.5 faint, 0.25 ≈ gone), while the frame_3606 green
        // wash still reads (not "missing"). LED dots/panels KEEP 4.0 (their pop is authentic). 🔧 tunable — raise toward
        // 1.0 for the strict-decoded color×power (re-pops the hard beam in our bloom), lower toward 0 to hide entirely.
        public static float BeamEmissionGain = 0.3f;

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
            public bool IsBeamCard; // wash beam billboard card (gets BeamEmissionGain, not the LED-dot LedEmissionGain)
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

        public int LightContainerCount => _lightContainerArray != null ? _lightContainerArray.Length : 0;
        public bool IsInitialized => _isInitialized;

        public void Initialize()
        {
            // Ensure the shared de-phase table exists; per-light state is built in Setup.
            _ = SharedRandomTable;
        }

        // Walk the root's renderers and build the per-light driver. Returns false (and
        // stays uninitialised) if the root has no usable renderer.
        public bool Setup(int index, GameObject root, RandomRatioTable randomTable)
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
                var mat = r.material; // instanced copy — never touch the shared bundle material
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
                rd.HasAppTime = mat.HasProperty(IdAppTime);
                list.Add(rd);

                // WASH BEAM orientation fix (the "beam missing when it should show"): the wash beam billboard
                // cards (light00N_washlight_*_billboard) are single-sided LightBlink whose AUTHORED orientation is
                // the diagonal beam (official frame_3606). UmaViewer's generic BillboardController self-drives them
                // to face the live cam, which points their lit (+Z) face AWAY (dot(fwd,toCam)=-1) -> the cam sees
                // the culled back face -> the beam is invisible. Mirror the spotlight3d fix (StageController
                // InstantiateSpotlightRig): disable the generic billboard on the beam CARDS so they keep their
                // authored diagonal orientation -> single-sided, visible from the audience/front side, culled from
                // behind (no over-show). The LED-dot sprites (no "billboard" in the name) keep their billboard so
                // they still face the camera.
                if (_isBeamLight && r.name.IndexOf("billboard", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    rd.IsBeamCard = true; // big 15u additive beam card -> BeamEmissionGain (not the LED-dot blaze)
                    var bc = r.GetComponentInParent<BillboardController>();
                    if (bc != null)
                    {
                        bc.enabled = false;
                    }
                }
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
        private void ResolveColorProperty(RendererData rd)
        {
            var mat = rd.Material;
            int preferred = _isBeamLight ? IdMulColor0 : IdBlinkLightColor;
            int alternate = _isBeamLight ? IdBlinkLightColor : IdMulColor0;

            // The paper-lantern GLOBES (paper_lantern_a_*, paper_lantern_bc body meshes) use the stage shader
            // Gallop/3D/Live/Stage/Default, which DECLARES _BlinkLightColor but its fragment IGNORES it (it only
            // does _MainTex x _AmbientColor + _AddColor). Writing _BlinkLightColor there is a silent no-op, so
            // the warm globes stay dark while the LED sprites in front light. Route the blink colour to the
            // _AddColor slot the Default shader actually adds, so the globes glow + bloom in time with the rig.
            // (decoded/Live1083_VisualGaps #3 / BULB_GLOW_FIX lantern note.) Gated to NON-beam lights whose
            // shader is NOT a LightBlink variant (those genuinely use _BlinkLightColor) — so the LED sprites,
            // panels, kantou, etc. are unaffected.
            string shaderName = mat.shader != null ? mat.shader.name : string.Empty;
            bool usesBlinkColor = shaderName.Contains("Blink"); // Gallop/3D/Live/Stage/LightBlink[Blend|Simple]
            // Route to _AddColor for ANY material whose shader only ADDS _AddColor (the Default stage shader:
            // _MainTex x _AmbientColor + _AddColor) — i.e. it HAS _AddColor but NOT _MulColor0 and is not a
            // LightBlink variant. This covers BOTH the paper-lantern globes (non-beam) AND the wash-fixture
            // BODIES (swing_/arm_/stand_washlight): those use Gallop/3D/Live/Stage/Default, but their group is
            // flagged _isBeamLight (name "wash") so the old `!_isBeamLight` gate skipped them -> they fell to
            // _MulColor0, which Default LACKS -> a silent no-op -> the fixtures stayed BLACK (user: "washlight
            // not shown"). Real additive BEAM geometry (LightAdd1) HAS _MulColor0, so it keeps the beam path.
            if (!usesBlinkColor && mat.HasProperty(IdAddColor) && !mat.HasProperty(IdMulColor0))
            {
                rd.ColorPropId = IdAddColor;
                return;
            }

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
                    _currentColorArray[i] = SafeColor(_color0Array, i);
                    continue;
                }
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
                    // Unmatched body mesh: the game does not blink it. Hold the warm GLOBE bodies (Default
                    // shader -> _AddColor) at a STEADY fraction of the authored colour so they glow without
                    // the (non-authentic) pulse that read as "all blink together"; leave other bodies
                    // (wash housings, beam mounts) un-driven.
                    if (rd.ColorPropId != IdAddColor)
                    {
                        continue;
                    }
                    col = SafeColor(_color0Array, 0) * BulbSteadyGlow;
                }
                // LIGHT sprites (ColorIndex>=0) get the HDR LED gain so they pop through the bloom + grade like
                // the official's HDR sources; BODIES (globes/arms, -1) stay at BulbSteadyGlow (no over-glow).
                // The wash BEAM CARDS (IsBeamCard) take the lower BeamEmissionGain instead — at 4.0 they blaze into a
                // full-screen column when a camera frames a 15u card broad-on; the official's wash beams are subtle.
                float srcGain = rd.IsBeamCard ? BeamEmissionGain
                                              : ((rd.ColorIndex >= 0) ? LedEmissionGain : 1.0f);
                // Dim the emissive lights by the background ambient level (BgColor1 "BgBL"): festival ~full,
                // dark gag ~0.19 -> the LEDs/lanterns sink into the dark with the rest of the stage (matches the
                // game's spotlit-char-on-dark-stage sections). StageAmbientScale is driven by StageController.
                Color emit = col * blinkGain * srcGain * StageController.StageAmbientScale;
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
