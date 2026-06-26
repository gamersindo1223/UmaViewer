using Gallop.Live.Cutt;
using System;
using System.Collections.Generic;
using UnityEngine;


namespace Gallop.Live
{
    [Serializable]
    public class StageObjectUnit
    {
        public string UnitName;
        public GameObject[] ChildObjects;
        public string[] _childObjectNames;
    }

    public class StageController : MonoBehaviour
    {
        public List<GameObject> _stageObjects;
        public StageObjectUnit[] _stageObjectUnits;
        public Dictionary<string, StageObjectUnit> StageObjectUnitMap = new Dictionary<string, StageObjectUnit>();
        public Dictionary<string, GameObject> StageObjectMap = new Dictionary<string, GameObject>();
        public Dictionary<string, Transform> StageParentMap = new Dictionary<string, Transform>();

        // Authored base local-TRS of each mapped stage object, captured at InitializeStage BEFORE the
        // timeline first touches it. objectList keys with OffsetValueType==Add are OFFSETS applied on
        // top of this base (localPos = base + offset, rot composed, scale multiplied) — matching the
        // game's CalculateStageTRS. Without it, an object whose base pose is non-origin (e.g. balloon_b,
        // base (0,8.09,1.61)) has its base overwritten by the (0,0,0) offset and teleports to the floor
        // origin, vanishing.
        private readonly Dictionary<string, TransformBaseData> _objectBaseTrs = new Dictionary<string, TransformBaseData>();

        // Blink-light roots (lanterns / kantou / wash / LED / lens-flares) registered during
        // InitializeStage and driven each frame from the timeline (OnUpdateBlinkLight ->
        // UpdateBlinkLight) + Director.TickBlinkLights. Keyed by Animator.StringToHash(root.name)
        // so the timeline group name resolves to its controller.
        private readonly Dictionary<int, BlinkLightController> _blinkLightControllerDictionary = new Dictionary<int, BlinkLightController>();
        // UVScroll-light controllers (scrolling additive neon panels), keyed by the timeline group's
        // name hash. Created lazily on first OnUpdateUVScrollLight dispatch (the uv_light objects are
        // un-hidden in InitializeStage so their materials can be found + instanced) and ticked each frame.
        private readonly Dictionary<int, UVScrollLightController> _uvScrollLightControllerDictionary = new Dictionary<int, UVScrollLightController>();
        // Floor light-pool (reference-calibrated; the visible Tier-3 element). Single instance (1083 has 1
        // monitorControl group "MonitorA"). Created lazily on the first tick; ticked with the bgColor1 ambient.
        private FloorMonitorController _floorMonitor;
        // Latest bgColor1 stage-ambient colour (color x power) — drives the floor pool's section-tracking tint.
        private Color _lastAmbientColor = new Color(0.3f, 0.25f, 0.2f);
        // Festival LIT-decoration renderers (the yagura drum-tower + its red/white kohaku-maku banner) — kept bright
        // instead of dimmed by the bgColor1 ambient (which rendered the banner ~texture x 0.55 = dull).
        private List<Renderer> _litStageRenderers;
        // 🔧 fixed bright warm ambient for yagura_001's red/white banner (calibrated to reference Image #5; NOT decoded).
        // The bgColor1 ambient darkens the rest of the stage in dark sections, but this festival banner is a lit
        // decoration that stays vivid (the official keeps it lit even in the dark daruma gag).
        public static Color YaguraBannerAmbient = new Color(1.3f, 1.2f, 1.18f);
        // The 3 spotlight3d follow-spot rigs (additive LightAdd1 billboards), indexed to match the timeline's
        // 3 spotlight3dList groups. Spawned inactive; placed/aimed/coloured/activated by UpdateSpotlight3d.
        private readonly List<GameObject> _spotlightRigs = new List<GameObject>();
        private static readonly int IdSpotMulColor0 = Shader.PropertyToID("_MulColor0");
        // Name tokens used to keep a light visible (and register it) when there is no timeline
        // blink data to match against — a diagnostic fallback so the rig isn't fully dark.
        private static readonly string[] BlinkLightTokens = { "lantern", "kantou", "wash", "led", "lens_flare", "lensflare", "blinklight", "blink_light", "penlight" };

        // The transition_box / _star / _horseshoes FX are solid-WHITE shapes (their mesh UVs collapse
        // to a single pure-white texel of tex_env_live10129_000 — verified) meant to be TINTED at
        // runtime via _MulColor0. The game renders them dark NAVY (the stylized starfield backdrop in
        // the "音がでない" gag); they carry no colour track + only a static RendererController, so we
        // tint the instanced material here. Box/horseshoes are the navy backdrop fill; stars a darker
        // navy so they read as silhouettes against it (matches the reference). Tunable.
        private static readonly int IdMulColor0 = Shader.PropertyToID("_MulColor0");
        private static readonly Color TransitionTint = new Color(0.10f, 0.13f, 0.27f, 1f);     // box / horseshoes backdrop navy
        // RETUNED 2026-06-20 (user #15): the game's gag-backdrop stars read as a light blue-grey against the
        // navy, not a dark silhouette — the old (0.05,0.07,0.18) was nearly the background colour (too dark).
        private static readonly Color TransitionStarTint = new Color(0.30f, 0.33f, 0.42f, 1f); // light blue-grey stars

        // BgColor1 "BgBL" AMBIENT port (decoded StageController.UpdateBgColor1 RVA 0x49C4860). The background
        // env colour is driven onto the stage every frame: the non-emissive stage renderers get it as
        // _AmbientColor (the game writes _BrightColor/153 to its ambient renderers; UmaViewer's stage shaders use
        // _AmbientColor), and the EMISSIVE blink lights are dimmed by its brightness (StageAmbientScale, read by
        // BlinkLightController) so the whole stage darkens in dark sections (dizzy gag: BgBL lum 0.13 -> stage
        // near-black, only the spotlit char stays lit) and tints with the festival mood otherwise.
        private static readonly int IdAmbientColor = Shader.PropertyToID("_AmbientColor");
        private List<Renderer> _stageAmbientRenderers;
        // Emissive dim = saturate(BgBL_lum / ref). 🔧 ref 0.7 = the typical festival BgBL brightness, so festival
        // LEDs read ~full (the validated look) while the dark gag (lum 0.13) dims them to ~0.19. Calibrated to
        // D:/ppap/frames (festival pops preserved + dark-gag stage darkened). Read by BlinkLightController.Update.
        // 🔧 RECALIBRATED 0.7 → 0.22 (2026-06-25) for the BgBL `× power` ambient fix: the ambient lum is now the
        // authentic ×0.32-dimmed value (~0.22 at festival) instead of the raw colour (~0.7), so the emission-dim
        // reference must drop to ~the festival ×power lum to keep festival LEDs popping (scale≈1) while the dark gag
        // (even lower lum) still dims. Live-tunable static; calibrate to D:/ppap/frames.
        public static float AmbientEmissionRef = 0.22f;
        public static float StageAmbientScale = 1f;

        private void Awake()
        {
            InitializeStage();
            if (Director.instance)
            {
                Director.instance._stageController = this;
                Director.instance._liveTimelineControl.OnUpdateTransform += UpdateTransform;
                Director.instance._liveTimelineControl.OnUpdateObject += UpdateObject;
                Director.instance._liveTimelineControl.OnUpdateAnimation += UpdateAnimation;
                Director.instance._liveTimelineControl.OnUpdateBlinkLight += UpdateBlinkLight;
                Director.instance._liveTimelineControl.OnUpdateUVScrollLight += UpdateUVScrollLight;
                Director.instance._liveTimelineControl.OnUpdateMonitorControl += UpdateMonitorControl;
                Director.instance._liveTimelineControl.OnUpdateSpotlight3d += UpdateSpotlight3d;
                Director.instance._liveTimelineControl.OnUpdateBgColorAmbient += SetStageAmbientColor;
            }
        }

        private void OnDestroy()
        {
            if (Director.instance)
            {
                Director.instance._liveTimelineControl.OnUpdateTransform -= UpdateTransform;
                Director.instance._liveTimelineControl.OnUpdateObject -= UpdateObject;
                Director.instance._liveTimelineControl.OnUpdateAnimation -= UpdateAnimation;
                Director.instance._liveTimelineControl.OnUpdateBlinkLight -= UpdateBlinkLight;
                Director.instance._liveTimelineControl.OnUpdateUVScrollLight -= UpdateUVScrollLight;
                Director.instance._liveTimelineControl.OnUpdateMonitorControl -= UpdateMonitorControl;
                Director.instance._liveTimelineControl.OnUpdateSpotlight3d -= UpdateSpotlight3d;
                Director.instance._liveTimelineControl.OnUpdateBgColorAmbient -= SetStageAmbientColor;
            }
            _floorMonitor?.Release();
            _floorMonitor = null;
        }

        // Decoded BgColor1 ambient branch (StageController.UpdateBgColor1, RVA 0x49C4860): write the background
        // env colour to every stage ambient renderer's _AmbientColor (via a merged MPB so it doesn't clobber the
        // blink/transition blocks), and set StageAmbientScale = saturate(lum/ref) so BlinkLightController dims the
        // emissive lights in dark sections. Lazily collects the ambient renderers on first call (the stage is
        // built in Awake before the first BgColor key fires).
        private void SetStageAmbientColor(Color c)
        {
            _lastAmbientColor = c;
            if (_stageAmbientRenderers == null)
            {
                _stageAmbientRenderers = new List<Renderer>();
                _litStageRenderers = new List<Renderer>();
                foreach (var r in GetComponentsInChildren<Renderer>(true))
                {
                    if (r == null) continue;
                    var m = r.sharedMaterial;
                    // non-emissive stage surfaces (floor/structures/globes) read _AmbientColor; the LightBlink
                    // emissive sprites don't (they're dimmed via StageAmbientScale instead). Exclude characters
                    // (not under StageController) and the transition gag meshes (driven by _MulColor0).
                    if (m != null && m.HasProperty(IdAmbientColor) && m.shader != null
                        && m.shader.name.Contains("Stage") && !r.name.StartsWith("transition_"))
                    {
                        // LIT festival decorations that share yagura's structure material (mtl_env_live10129_default000)
                        // and should stay bright (reference Image #5) rather than dim with the section ambient: the
                        // yagura drum-tower + banner, the uchiwa paper fans, the kantou tower bases, the balloons, the
                        // tree, and object_001. (Audit critic: dimming these is the same yagura-class bug for its
                        // siblings.) NOTE: scoped to these decoration NAMES, NOT a blanket material match — ground_001,
                        // the speakers, and the washlight housings also share the material but SHOULD dim / are
                        // _AddColor-driven, so they stay in the normal ambient-dim path. mountain/fence dim (background).
                        string rn = r.name.ToLowerInvariant();
                        bool litDecoration = rn.Contains("yagura") || rn.Contains("uchiwa") || rn.Contains("balloon")
                            || rn.Contains("tree_001") || rn.Contains("object_001")
                            || (rn.Contains("kantou") && rn.Contains("base"));
                        if (litDecoration)
                        {
                            _litStageRenderers.Add(r);
                        }
                        else
                        {
                            _stageAmbientRenderers.Add(r);
                        }
                    }
                }
            }
            var mpb = new MaterialPropertyBlock();
            for (int i = 0; i < _stageAmbientRenderers.Count; i++)
            {
                var r = _stageAmbientRenderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(mpb);
                mpb.SetColor(IdAmbientColor, c);
                r.SetPropertyBlock(mpb);
            }
            // Lit festival decorations (the yagura banner): fixed bright warm ambient so the red/white kohaku-maku reads
            // vivid in every section (the bgColor1 dim made it ~texture x 0.55 = dull). 🔧 calibrated (NOT decoded).
            for (int i = 0; i < _litStageRenderers.Count; i++)
            {
                var r = _litStageRenderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(mpb);
                mpb.SetColor(IdAmbientColor, YaguraBannerAmbient);
                r.SetPropertyBlock(mpb);
            }
            float lum = 0.2125f * c.r + 0.7154f * c.g + 0.0721f * c.b;
            StageAmbientScale = Mathf.Clamp01(lum / AmbientEmissionRef);
        }

        public void InitializeStage()
        {
            // Names of the timeline's blink-light groups. Stage objects matching these stay
            // visible (and get a pulse driver) instead of being blanket-hidden with the rest
            // of the "light" rig. The cutt is loaded before the stage in Director.Initialize,
            // so the timeline data is available here.
            var blinkNames = new HashSet<string>();
            var data = Director.instance ? Director.instance._liveTimelineControl?.data : null;
            if (data != null && data.worksheetList != null && data.worksheetList.Count > 0)
            {
                var sheet = data.worksheetList[0];
                if (sheet != null && sheet.blinkLightList != null)
                {
                    foreach (var g in sheet.blinkLightList)
                    {
                        if (g != null && !string.IsNullOrEmpty(g.name))
                        {
                            blinkNames.Add(g.name);
                        }
                    }
                }
            }
            bool useTokenFallback = blinkNames.Count == 0;

            var blinkRoots = new List<GameObject>();
            // Collect the 3D follow-spot controllers (pfb_env_live_cmn_spotlight3d_controller000) so their
            // never-spawned rigs get instantiated after the hide pass (spawned INACTIVE — see InstantiateSpotlightRig).
            var spotlightControllers = new List<GameObject>();

            foreach (GameObject stage_part in _stageObjects)
            {
                var instance = Instantiate(stage_part, transform);
                var all = instance.GetComponentsInChildren<Transform>(true);

                // Pass 1: find blink-light roots and protect their whole subtree from the hide.
                var protectedSet = new HashSet<Transform>();
                foreach (var child in all)
                {
                    var cleaned = child.name.Replace("(Clone)", "");
                    if (IsBlinkRootName(cleaned, blinkNames, useTokenFallback))
                    {
                        blinkRoots.Add(child.gameObject);
                        foreach (var t in child.GetComponentsInChildren<Transform>(true))
                        {
                            protectedSet.Add(t);
                        }
                    }
                }

                // Pass 2: hide remaining "light" objects, map the rest.
                foreach (var child in all)
                {
                    var tmp_name = child.name.Replace("(Clone)", "");
                    // SPIKE: the 3D follow-spot controller's name contains "light" (spot*light*) so the filter
                    // below would hide it — but it's an AssetHolder whose rigs we WANT to spawn. Keep it active
                    // and remember it; its rigs are instantiated after this loop.
                    if (tmp_name.Contains("spotlight3d_controller"))
                    {
                        spotlightControllers.Add(child.gameObject);
                    }
                    else if (child.name.Contains("uv_light") || child.name.Contains("uv_neon"))
                    {
                        // UV-scroll neon (pfb_env_live10129_uv_light_* + uv_neon_* children, material
                        // mtl_env_live10129_uv_light000): their parent name contains "light" so the filter
                        // below would hide them — but they ARE driven now (UVScrollLight channel ->
                        // UVScrollLightController). Keep active so they render the scrolling additive neon.
                    }
                    else if (child.name.Contains("light") && !protectedSet.Contains(child))
                    {
                        // Undriven light objects still block the view, so keep hiding them
                        // until per-object light parsing exists (wash/foot/spot).
                        child.gameObject.SetActive(false);
                        continue;
                    }
                    // Transition FX (box/star/horseshoes): tint the solid-white swatch to navy (see the
                    // field comment). Stars get the darker silhouette navy; box/horseshoes the backdrop navy.
                    if (tmp_name.StartsWith("transition_"))
                    {
                        Color tint = tmp_name.StartsWith("transition_star") ? TransitionStarTint : TransitionTint;
                        var rend = child.GetComponent<Renderer>();
                        if (rend != null)
                        {
                            var mat = rend.material; // instanced copy; never the shared bundle material
                            if (mat != null && mat.HasProperty(IdMulColor0))
                            {
                                mat.SetColor(IdMulColor0, tint);
                            }
                        }
                    }
                    if (!StageObjectMap.ContainsKey(tmp_name))
                    {
                        StageObjectMap.Add(tmp_name, child.gameObject);
                        StageParentMap.TryAdd(tmp_name, child.gameObject.transform.parent);
                        // Snapshot the authored local pose for OffsetValueType==Add objects (see field doc).
                        _objectBaseTrs[tmp_name] = new TransformBaseData
                        {
                            position = child.localPosition,
                            rotation = child.localRotation,
                            scale = child.localScale
                        };
                    }
                }
            }

            // Register the blink roots so the timeline can drive them by name hash.
            if (blinkRoots.Count > 0)
            {
                AddBlinkLightRootObjectArray(0, blinkRoots.ToArray(), "");
                Debug.Log($"[BlinkLight] registered {_blinkLightControllerDictionary.Count} blink-light controllers from {blinkRoots.Count} roots (timeline groups: {blinkNames.Count}).");
            }

            // SPIKE: spawn the 3D follow-spot rigs (the reference's diagonal-beam candidate).
            foreach (var ctrl in spotlightControllers)
            {
                InstantiateSpotlightRig(ctrl);
            }
            if (spotlightControllers.Count > 0)
            {
                Debug.Log($"[Spotlight3D] spike: instantiated rigs for {spotlightControllers.Count} controller(s).");
            }

            // Lens flares: the LED rig's CustomLensFlare/UnityLensFlareController render the legacy
            // flare009_02 as large translucent OVALS. Near the camera in close-ups they read as a stray
            // "weird oval" and (compounded by bloom) wash the frame — user-reported. Our reconstructed flare
            // is NOT the game's subtle flare, and the LED glow is already supplied by LiveBloom. Disable the
            // flare meshes (the controllers stay for colour binding; a hidden mesh is a harmless no-op).
            // Reversible: re-enable here once an authentic, scaled flare is ported.
            //
            // EXEMPTION: the timeline-driven sparkle pfb_env_live10129_blinklight_lens_flare_000 is the
            // authentic 4-pointed STAR "blink" (shader Gallop/3D/Bg/LensFlare; song-1083 objectList drives it
            // renderEnable f1264->f1301 + a scale POP 0->0.5->0 at f1264/1277/1297, pos (1.95,5.3,8.35)). It is
            // owned by the objectList channel (active only ~0.6s, scale 0 otherwise), so it can never linger as a
            // wash — but objectList.SetActive(true) can't revive a disabled MeshRenderer, so the blanket disable
            // here was hiding the star. Keep it (distinguished from the static flare009 ovals by the decoded
            // blinklight_lens_flare token), disable the rest.
            int flaresDisabled = 0;
            int sparklesKept = 0;
            foreach (var mr in GetComponentsInChildren<MeshRenderer>(true))
            {
                if (mr == null || !mr.gameObject.name.ToLower().Contains("flare"))
                {
                    continue;
                }
                if (IsTimelineDrivenSparkle(mr.transform))
                {
                    sparklesKept++;
                    continue;
                }
                mr.enabled = false;
                flaresDisabled++;
            }
            if (flaresDisabled > 0 || sparklesKept > 0)
            {
                Debug.Log($"[LensFlare] disabled {flaresDisabled} flare meshes (over-bright legacy ovals); kept {sparklesKept} timeline-driven sparkle mesh(es).");
            }

            foreach (var unit in _stageObjectUnits)
            {
                if (!StageObjectUnitMap.ContainsKey(unit.UnitName))
                {
                    StageObjectUnitMap.Add(unit.UnitName, unit);
                }
            }
        }

        // The authentic lens-flare STAR sparkle is the objectList-driven blinklight_lens_flare object
        // (decoded name pfb_env_live10129_blinklight_lens_flare_000). Distinguish it from the static
        // flare009 LED-rig ovals by walking the renderer's parent chain for that decoded token, so it is
        // exempted from the blanket flare-disable (its visibility/scale is owned by the timeline objectList).
        private const string TimelineSparkleToken = "blinklight_lens_flare";
        private static bool IsTimelineDrivenSparkle(Transform t)
        {
            for (var cur = t; cur != null; cur = cur.parent)
            {
                if (cur.name.IndexOf(TimelineSparkleToken, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsBlinkRootName(string cleanedName, HashSet<string> blinkNames, bool useTokenFallback)
        {
            if (string.IsNullOrEmpty(cleanedName))
            {
                return false;
            }
            if (blinkNames.Contains(cleanedName))
            {
                return true;
            }
            if (useTokenFallback)
            {
                var lower = cleanedName.ToLowerInvariant();
                foreach (var token in BlinkLightTokens)
                {
                    if (lower.Contains(token))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Port of StageController.AddBlinkLightRootObjectArray (decoded/Stage/StageController.cs:238):
        // build one BlinkLightController per root and store it keyed by the root's name hash.
        public void AddBlinkLightRootObjectArray(int index, GameObject[] rootObjectArray, string nameSuffixToken)
        {
            if (rootObjectArray == null)
            {
                return;
            }
            foreach (var root in rootObjectArray)
            {
                if (root == null)
                {
                    continue;
                }
                var controller = new BlinkLightController();
                controller.Initialize();
                if (!controller.Setup(index, root, BlinkLightController.SharedRandomTable))
                {
                    continue;
                }
                // The timeline dispatches OnUpdateBlinkLight by the blink GROUP name (no "(Clone)"),
                // but these roots are separately Instantiated so root.name carries "(Clone)". Strip it
                // so the registration hash matches the dispatch hash — otherwise UpdateBlinkLight never
                // finds the controller and every blink group stays black (unlit).
                int hash = Animator.StringToHash(root.name.Replace("(Clone)", "") + nameSuffixToken);
                if (!_blinkLightControllerDictionary.ContainsKey(hash))
                {
                    _blinkLightControllerDictionary.Add(hash, controller);
                }
            }
        }

        // The env's pfb_env_live_cmn_spotlight3d_controller000 is an AssetHolder carrying 3 follow-spot rigs
        // (additive LightAdd1 billboards). UmaViewer never instantiated them; an earlier spike spawned them
        // to check whether they were the reference's diagonal beams. VERIFIED NOT (decoded/Live1083_VisualGaps
        // #6): each rig sits at the controller origin (0,0,0) with _MulColor0 = white, so the additive
        // billboard reads as the stray grey/white rectangle at stage centre the user reported. Their
        // authentic placement / aim / colour comes from the timeline's spotlight3dList (3 entries), which
        // UmaViewer doesn't drive yet. Until that channel is ported, spawn the rigs INACTIVE so they bind
        // (for the eventual driver) but don't render the centre blob. To show them: port spotlight3dList ->
        // place + aim (BillboardController) + drive _MulColor0, then activate here.
        private void InstantiateSpotlightRig(GameObject controller)
        {
            if (controller == null)
            {
                return;
            }
            controller.SetActive(true);
            var holder = controller.GetComponent<AssetHolder>();
            if (holder == null || holder._assetTable == null || holder._assetTable.list == null)
            {
                return;
            }
            foreach (var pair in holder._assetTable.list)
            {
                var prefab = pair.Value as GameObject;
                if (prefab == null)
                {
                    continue;
                }
                var inst = Instantiate(prefab, controller.transform, false);
                inst.SetActive(false); // hidden until spotlight3dList places/aims/colours it (was the centre blob)
                // We drive the beam's rotation in UpdateSpotlight3d (billboard + the authored z-roll). Disable
                // the generic BillboardController so it doesn't overwrite the roll every LateUpdate — that
                // overwrite zeroed the diagonal tilt and flattened the 15u beam into a camera-facing slab.
                foreach (var bc in inst.GetComponentsInChildren<BillboardController>(true)) bc.enabled = false;
                _spotlightRigs.Add(inst);
            }
        }

        // ENABLED 2026-06-20: the rig mesh is actually a tall thin BEAM (1.9 x 15 x 0.9), not a square — the
        // "giant pink sheet" was the generic BillboardController doing LookRotation(dir, camera.up), which
        // ZEROED the authored z-roll (the beam's diagonal direction) and faced the 15u card flat at the camera.
        // Fix: disable that BillboardController (InstantiateSpotlightRig) and drive rotation in UpdateSpotlight3d
        // as billboard + the authored z-roll -> a diagonal additive shaft (the X-crossing aerial beams). Verified
        // in-engine at f1400 (spot_test4: the rolls -53/+41/-40 render as crossing diagonals). NOTE the authored
        // colour is WARM (1.0,0.61,0.47) and power is low (0.25-0.72), so the faithful beams are SUBTLE (bloom
        // lifts them) — not the bright purple of the reference clip (that's bloom + a brighter section).
        private const bool _spotlight3dRender = true;
        // 🔧 1.0 = authentic emission (no boost). Raise to make the beams more prominent (NON-authentic — the
        // timeline colour/power is the source of truth; this is a taste knob, like the other reconstruction lifts).
        private const float Spotlight3dIntensity = 1.0f;

        // Timeline -> stage routing for the 3D follow-spots. Drives the rig matching the group index:
        // place (localPosition + height), aim (z-roll tilt = the diagonal beam), colour the additive
        // LightAdd1 billboard (_MulColor0 = colour x colorPower), and activate only when the key is active.
        public void UpdateSpotlight3d(ref Spotlight3dUpdateInfo info)
        {
            int idx = info.timelineIndex;
            if (idx < 0 || idx >= _spotlightRigs.Count)
            {
                return;
            }
            var rig = _spotlightRigs[idx];
            if (rig == null)
            {
                return;
            }
            bool show = _spotlight3dRender && info.isActive && info.colorPower > 0.001f;
            if (rig.activeSelf != show)
            {
                rig.SetActive(show);
            }
            if (!show)
            {
                return;
            }
            var t = rig.transform;
            t.localPosition = info.position + new Vector3(0f, info.localHeight, 0f);
            t.localScale = (info.scale == Vector3.zero) ? Vector3.one : info.scale;
            // Rotation: when billboard is ENABLED (most keys) face the camera + apply the authored z-roll as a
            // screen-space roll, so the additive beam reads as a DIAGONAL shaft (the X-crossing aerial beams)
            // rather than a flat facing slab. When DISABLED (key's 0x10000 bit) use the full authored world
            // rotation. (The rig's own BillboardController is disabled in InstantiateSpotlightRig.)
            var camT = Director.instance != null ? Director.instance.MainCameraTransform : null;
            if (info.IsEnabledBillboard && camT != null)
            {
                t.rotation = camT.rotation * Quaternion.Euler(0f, 0f, -info.rotation.z);
            }
            else
            {
                t.localEulerAngles = info.rotation;
            }
            Color emit = info.color * (Mathf.Max(info.colorPower, 0f) * Spotlight3dIntensity);
            emit.a = info.color.a;
            foreach (var r in rig.GetComponentsInChildren<Renderer>(true))
            {
                if (r == null) continue;
                var m = r.material; // instanced copy
                if (m != null && m.HasProperty(IdSpotMulColor0))
                {
                    m.SetColor(IdSpotMulColor0, emit);
                }
            }
        }

        // Timeline -> stage routing: store the per-frame info on the matching controller.
        public void UpdateBlinkLight(ref BlinkLightUpdateInfo info, int nameHash)
        {
            if (_blinkLightControllerDictionary.TryGetValue(nameHash, out var controller))
            {
                controller.UpdateInfo(ref info);
            }
        }

        // Per-frame apply, called by Director after the timeline's AlterLateUpdate has pushed
        // the latest BlinkLightUpdateInfo into each controller.
        public void TickBlinkLights(float currentTime)
        {
            foreach (var controller in _blinkLightControllerDictionary.Values)
            {
                controller.Update(currentTime);
            }
        }

        // Timeline -> stage routing for UVScrollLight. Lazily creates a controller for an unseen group:
        // Setup walks the whole stage root and the shader/name token gate restricts it to the uv_light
        // material(s). 1083 has 1 group on 1 material, so a single root-wide controller is correct.
        public void UpdateUVScrollLight(ref UVScrollLightUpdateInfo info, int nameHash)
        {
            if (!_uvScrollLightControllerDictionary.TryGetValue(nameHash, out var controller))
            {
                controller = new UVScrollLightController();
                if (controller.Setup(gameObject))
                {
                    _uvScrollLightControllerDictionary.Add(nameHash, controller);
                }
                else
                {
                    return;
                }
            }
            controller.UpdateInfo(ref info);
        }

        // Timeline -> floor monitor/logo routing. Routes the monitorControl channel to the FloorMonitorController
        // (the visible floor light-pool). For 1083 the channel is intro-only/inert, so this mostly no-ops; the pool
        // is driven by its calibrated ambient-tracked base in TickUVScrollLights. Lazily creates the controller.
        public void UpdateMonitorControl(ref MonitorControlUpdateInfo info, int nameHash)
        {
            if (_floorMonitor == null)
            {
                var fm = new FloorMonitorController();
                if (!fm.Setup(transform))
                {
                    return;
                }
                _floorMonitor = fm;
            }
            _floorMonitor.UpdateInfo(ref info);
        }

        // Per-frame apply, called by Director after AlterLateUpdate has pushed the latest info.
        public void TickUVScrollLights(float currentTime)
        {
            foreach (var controller in _uvScrollLightControllerDictionary.Values)
            {
                controller.Update(currentTime);
            }
            // Floor light-pool: always-on during the live (the 1083 monitorControl channel is intro-only/inert, so
            // the visible festival pool is the calibrated base x the bgColor1 ambient). Created lazily once.
            if (_floorMonitor == null)
            {
                var fm = new FloorMonitorController();
                if (fm.Setup(transform))
                {
                    _floorMonitor = fm;
                }
            }
            _floorMonitor?.Tick(_lastAmbientColor);
        }

        public void UpdateObject(ref ObjectUpdateInfo updateInfo) {

            if (updateInfo.data == null)
            {
                return;
            }
            if (StageObjectMap.TryGetValue(updateInfo.data.name, out GameObject gameObject))
            {
                gameObject.SetActive(updateInfo.renderEnable);

                Transform attach_transform = null;
                switch (updateInfo.AttachTarget)
                {
                    case AttachType.None:
                        if(StageParentMap.TryGetValue(updateInfo.data.name, out Transform parentTransform))
                        {
                            attach_transform = parentTransform;
                        }
                        break;
                    case AttachType.Character:
                        var chara = Director.instance.CharaContainerScript[updateInfo.CharacterPosition];
                        if (chara)
                        {
                            attach_transform = chara.transform;
                        }
                        break;
                    case AttachType.Camera:
                        attach_transform = Director.instance.MainCameraTransform;
                        break;
                }
                if (gameObject.transform.parent != attach_transform)
                {
                    gameObject.transform.SetParent(attach_transform);
                }

                // OffsetValueType==Add => the key TRS is an offset on top of the authored base pose
                // (game CalculateStageTRS). Direct => absolute. balloon_b relies on Add (base (0,8.09,1.61)).
                TransformBaseData baseTrs = default;
                bool additive = updateInfo.OffsetType == OffsetType.Add
                    && _objectBaseTrs.TryGetValue(updateInfo.data.name, out baseTrs);

                if (updateInfo.data.enablePosition)
                {
                    gameObject.transform.localPosition = additive
                        ? baseTrs.position + updateInfo.updateData.position
                        : updateInfo.updateData.position;
                }
                if (updateInfo.data.enableRotate)
                {
                    gameObject.transform.localRotation = additive
                        ? baseTrs.rotation * updateInfo.updateData.rotation
                        : updateInfo.updateData.rotation;
                }
                if (updateInfo.data.enableScale)
                {
                    gameObject.transform.localScale = additive
                        ? Vector3.Scale(baseTrs.scale, updateInfo.updateData.scale)
                        : updateInfo.updateData.scale;
                }
            }
        }

        // ----- Timeline ANIMATION channel (animationList) routing -----
        // animationList groups are labelled "AnimeObjA"/"AnimeObjB" (NOT by object name). The game maps
        // label -> ID (sLabelToIDAnimeObj) -> _animationObjectControllerArray[ID]; that per-live label->object
        // binding lives in the stage-settings master, which UmaViewer doesn't load (and the hierarchy order is
        // reversed). So bind data-drivenly: pair each group (sorted by its first speed!=0 "play" frame) with each
        // AnimationObjectController (sorted by its object's first objectList renderEnable frame). For 1083 this
        // yields AnimeObjA -> wash figure-8, AnimeObjB -> the gag daruma-ball toss (verified in-engine).
        private Dictionary<string, AnimationObjectController> _animeObjBinding;
        private bool _animeObjBindingBuilt;

        public void UpdateAnimation(ref AnimationUpdateInfo info)
        {
            if (info.data == null || string.IsNullOrEmpty(info.data.name)) return;
            if (!_animeObjBindingBuilt) BuildAnimeObjBinding();
            if (_animeObjBinding == null) return;
            if (!_animeObjBinding.TryGetValue(info.data.name, out var ctrl) || ctrl == null) return;
            if (!ctrl.IsInitialized && !ctrl.Initialize()) return;
            ctrl.UpdateStatus(info);
        }

        private void BuildAnimeObjBinding()
        {
            _animeObjBindingBuilt = true;
            _animeObjBinding = new Dictionary<string, AnimationObjectController>();
            var lc = Director.instance != null ? Director.instance._liveTimelineControl : null;
            var data = lc != null ? lc.data : null;
            var sheet = (data != null && data.worksheetList != null && data.worksheetList.Count > 0) ? data.worksheetList[0] : null;
            if (sheet == null || sheet.animationList == null) return;
            var controllers = GetComponentsInChildren<AnimationObjectController>(true);
            if (controllers == null || controllers.Length == 0) return;

            // controllers -> first objectList renderEnable frame (0 if always active / not in objectList)
            var ctrls = new List<KeyValuePair<AnimationObjectController, int>>();
            foreach (var c in controllers)
            {
                if (c == null) continue;
                string objName = c.gameObject.name.Replace("(Clone)", "");
                ctrls.Add(new KeyValuePair<AnimationObjectController, int>(c, FirstObjectActiveFrame(sheet, objName)));
            }

            // Bind greedily by KEY-FRAME PROXIMITY to each object's activation: process controllers
            // latest-activating first (they carry a specific trigger key — e.g. the gag ball's AnimeObjB key
            // sits at f6303, right at its f6321 activation), and give each the unused group whose nearest
            // key-frame is closest to that activation. NOTE: a group having speed!=0 at frame 0 while its
            // object is still hidden is a red herring (AnimeObjB does), so correlate by key-frame proximity,
            // NOT by the group's first play frame. For 1083: prop1401(f6321) -> AnimeObjB(f6303 key, Δ18);
            // wash(always-on, f0) -> the remaining AnimeObjA. Verified in-engine.
            ctrls.Sort((a, b) => b.Value.CompareTo(a.Value));
            var usedGroups = new HashSet<string>();
            foreach (var cv in ctrls)
            {
                string best = null; int bestScore = int.MaxValue;
                foreach (var g in sheet.animationList)
                {
                    if (g == null || string.IsNullOrEmpty(g.name) || usedGroups.Contains(g.name) || g.keys == null || g.keys.thisList == null) continue;
                    int score = int.MaxValue;
                    foreach (var k in g.keys.thisList) if (k != null) score = Mathf.Min(score, Mathf.Abs(k.frame - cv.Value));
                    if (score < bestScore) { bestScore = score; best = g.name; }
                }
                if (best != null) { _animeObjBinding[best] = cv.Key; usedGroups.Add(best); }
            }
        }

        private int FirstObjectActiveFrame(LiveTimelineWorkSheet sheet, string objName)
        {
            if (sheet.objectList == null) return 0;
            foreach (var og in sheet.objectList)
            {
                if (og == null || og.name != objName || og.keys == null || og.keys.thisList == null) continue;
                foreach (var k in og.keys.thisList) if (k != null && k.renderEnable) return k.frame;
                return 0;
            }
            return 0;
        }

        public void UpdateTransform(ref TransformUpdateInfo updateInfo)
        {
            if (updateInfo.data == null)
            {
                return;
            }
            if (StageObjectUnitMap.TryGetValue(updateInfo.data.name, out StageObjectUnit objectUnit))
            {
                foreach(var child in objectUnit.ChildObjects)
                {
                    if (StageObjectMap.TryGetValue(child.name, out GameObject gameObject))
                    {
                        if (updateInfo.data.enablePosition)
                        {
                            gameObject.transform.localPosition = updateInfo.updateData.position;
                        }
                        if (updateInfo.data.enableRotate)
                        {
                            gameObject.transform.localRotation = updateInfo.updateData.rotation;
                        }
                        if (updateInfo.data.enableScale)
                        {
                            gameObject.transform.localScale = updateInfo.updateData.scale;
                        }
                    }
                }
            }
        }
    }
}