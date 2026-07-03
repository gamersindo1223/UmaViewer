using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// GACHA SUMMON as a dedicated screen/scene (like the Live stage) — rebuilt 2026-06-27.
//
// The user asked for the gacha to "be like the live stage which uses other screen/scene", to reproduce the
// official intro (corridor -> race-themed gate) with a SKIP option, to SELECT character+costume, and a 1/10
// pull toggle (10-pull slots individually selectable; unfilled = random).
//
// Architecture (no-guess, all asset paths enumerated from the live AbList — scratchpad/gacha_scene_step1_enum.md):
//   * A real separate additive Scene "GachaScene" holds all gacha content (clean teardown on exit). The Version2
//     menu stays loaded but its viewer camera + UI canvases + current model are hidden during the gacha
//     (full-screen takeover), then restored on exit — far lower risk than the Live-style Version2 unload, while
//     still genuinely "using another scene".
//   * The gate+reveal is fully faithful using the GAME'S OWN baked cameras: the env (gate00_{rarity}) sits at the
//     gacha-scene origin and the character's reveal motion is played with its sibling _pos clip HONORED, so the
//     baked _cam clip (auto-derived by UmaContainerCharacter.LoadAnimation) frames the char emerging through the
//     gate exactly as the game does. (Verified in-engine: gx_reveal_gateopen.png — the rainbow SSR gate opens and
//     the char is framed dead-on, matching official frame_1200.)
//   * The corridor-walk GUIDE (Class Rep) intro is a pre-rendered USM movie in the game (no 3D guide model / walk
//     motion exists, and UmaViewer has no USM playback) -> the intro is reproduced as a 3D corridor dolly + door
//     open (the corridor00 env IS in 3D), which is the approved fallback.
//
// Asset scheme (gacha_chara00 env set):
//   base/sky   = 3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_{base00,cloud00}
//   reveal gate= .../pfb_env_gacha_chara00_gate00_{normal|sr|ssr}   (leaf children *_l / *_r slide apart to open)
//   intro      = .../pfb_env_gacha_chara00_corridor00               (red door00, normal/ssr variants)
//   reveal body= 3d/motion/gacha/body/type{NN}/anm_gac_type{NN}_chr_get_{ssr1|r_sr}_001_01 (+ auto _cam/_face/_pos)
//   r/sr cam   = 3d/motion/gacha/camera/type00/anm_gac_type00_chr_get_r_sr_001_01_cam (shared; type01..07 body misses it)

public class GachaSummonConfig
{
    public bool TenPull = false;
    public bool SkipIntro = false;
}

public class GachaDirector : MonoBehaviour
{
    public static GachaDirector Instance;

    const string EnvBase     = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_base00";
    const string EnvCloud    = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_cloud00";
    const string EnvGateFmt  = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_gate00_{0}"; // normal|sr|ssr

    // ---- tunables (verified in-engine) ----
    // The corridor (intro) door leaves SLIDE (rest ±1.10) — used by PlayIntro only.
    public static float DoorOpenX   = 1.10f;  // corridor intro door leaf slide offset
    public static float DoorOpenTime = 0.55f;
    public static float PreOpenHold = 0.7f;   // low-angle approach beat before the gate opens
    public static float RevealHold  = 1.6f;   // hold on the revealed pose before showing the nameplate
    // The REVEAL gate (gate00_{rarity}) doors SWING on a Y-hinge — the authentic open is the baked clip
    // anm_gac_type00_chr_gate_001_bg_gate_open01 (verified in-engine: it rotates the leaves ~0°→-45° on Y, NOT a
    // slide; the leaves rest at localPos ±0.28). We play that clip; GateSwingAngle is only the no-clip fallback.
    const string GateOpenClip = "3d/motion/gacha/bg/type00/anm_gac_type00_chr_gate_001_bg_gate_open01";
    public static float GateSwingAngle = 48f;  // fallback hinge swing (deg) if the baked clip is missing
    // Low upward emerge camera for the gate open (official f0980-f1200 is a low up-shot at the gate). The reveal
    // POSE then cuts to the baked frontal cam. Tunables verified by capture.
    public static Vector3 GateCamPos  = new Vector3(0f, 0.45f, 3.4f);
    public static Vector3 GateCamLook = new Vector3(0f, 1.7f, 0.4f);
    public static float   GateCamFov  = 42f;
    public static float   GateChangeTeaseTime = 0.6f; // 3★ gold->rainbow "IsChangeGate" tease duration (low-cam hold)
    // Per-rarity gate tint (DefaultCutoff _AmbientColor = the only colour lever; the gold/rainbow effect-prefab id is
    // encrypted gacha master-data, so the rarity colour is reconstructed here from the reference frames — 🔧).
    static readonly Color GateTintNormal = new Color(0.86f, 0.89f, 0.97f, 1f); // silver
    static readonly Color GateTintGold   = new Color(1.00f, 0.78f, 0.28f, 1f); // gold (sr + 3★ tease start)
    // ---- emerge-run beat (official f1000-f1400: the char RUNS out of the gate toward a TRACKING camera, grandstand
    //      behind). Replaces the old static origin-anchored frontal pose (the "hard-coded camera"). The baked emerge
    //      _cam is authored in gacha-scene master coords the viewer can't place (it looks away, dot=-0.91 — see
    //      gacha_FINAL_STATUS.md), so the follow camera is a procedural reconstruction that tracks the char's chest. ----
    const string EmergeBody = "3d/motion/gacha/body/type00/anm_gac_type00_chr_gate_out1_001"; // run/step-out (1.13s; verified AbList key)
    public static float EmergeRunTime = 1.6f;   // run-out beat duration
    public static float RunSpeed      = 2.6f;   // forward m/s during the emerge run
    public static float FollowDist    = 4.0f;   // tracking-cam distance ahead of the char (she runs toward it)
    public static float FollowCamRise = 0.15f;  // cam height above the chest (slightly raised; <0 = low up-shot)
    public static float FollowCamFov  = 38f;
    public static float FollowCamSign = 1f;     // world run axis sign (+z/-z) — picks which way the background faces
    public static float FollowFaceYaw = 0f;     // extra yaw applied to the char (set 180 in-engine if we see her BACK)

    GachaSummonConfig _config;
    List<LiveCharacterSelect> _chars;
    Scene _scene; bool _sceneCreated;
    static int _sceneCounter;
    GameObject _root, _env, _gate;
    Transform _leafL, _leafR;
    readonly List<Material> _gateMats = new List<Material>();  // gate leaf material instances (for _AmbientColor tint)
    Camera _gateCam;                    // low up-shot camera for the gate open
    Camera _followCam;                  // procedural tracking camera for the emerge-run beat
    bool _gateRainbow;                  // 3★: cycle the gate _AmbientColor through a flowing rainbow (post-tease)
    float _gateRainbowT0;
    UmaContainerCharacter _model;       // currently revealed model
    UmaContainerCharacter _prevModel;   // pre-gacha viewer model (restored on exit)
    Camera _orbitCam;                   // version2 orbit cam (disabled during gacha)
    CameraClearFlags _savedClear; Color _savedBg; bool _camSaved;  // AnimationCamera clear (restored on exit)
    readonly List<Canvas> _hiddenCanvases = new List<Canvas>();
    GameObject _namePlate;
    GameObject _skipBtn;
    UmaViewerAudio.CuteAudioSource _audio;  // gacha voice line
    UmaViewerAudio.CuteAudioSource _sfx;    // character's themed gacha SE sting (the reveal "song")
    bool _running, _advance;

    static UmaViewerMain Main => UmaViewerMain.Instance;
    static UmaViewerBuilder Builder => UmaViewerBuilder.Instance;

    public static void Begin(GachaSummonConfig cfg, List<LiveCharacterSelect> chars)
    {
        if (Instance != null) Instance.ForceExit();
        // random-fill empty/unfilled slots (the 1/10-pull "unfilled = random" behaviour, mirroring LoadLive)
        if (chars != null && Main != null && Main.Characters != null)
        {
            var pool = Main.Characters.Where(c => !c.IsMob && !string.IsNullOrEmpty(c.Name)).ToList();
            for (int i = 0; i < chars.Count; i++)
            {
                if (chars[i] == null) continue;
                // unfilled = no CharaEntry OR the prefab's default placeholder (Id<=0) -> randomize it
                if ((chars[i].CharaEntry == null || chars[i].CharaEntry.Id <= 0) && pool.Count > 0)
                {
                    chars[i].CharaEntry = pool[Random.Range(0, pool.Count)];
                    if (string.IsNullOrEmpty(chars[i].CostumeId) || chars[i].CostumeId.Length < 2) chars[i].CostumeId = "00";
                }
            }
        }
        var go = new GameObject("_GachaDirector");
        Instance = go.AddComponent<GachaDirector>();
        Instance.StartCoroutine(Instance.Run(cfg, chars));
    }

    IEnumerator Run(GachaSummonConfig cfg, List<LiveCharacterSelect> chars)
    {
        _running = true;
        _config = cfg ?? new GachaSummonConfig();
        _chars = chars ?? new List<LiveCharacterSelect>();
        if (_chars.Count == 0) { Debug.LogWarning("[Gacha] no characters to summon"); _running = false; yield break; }

        HideViewer();

        // dedicated scene for all gacha content. Use a unique name so a rapid re-summon (before a prior gacha
        // scene finishes its async unload) never collides with "scene already exists".
        _scene = SceneManager.CreateScene("GachaScene_" + (++_sceneCounter));
        _sceneCreated = true;
        var prevActive = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(_scene);   // new objects (env, char) land in GachaScene

        _root = new GameObject("GachaRoot");
        CreateSkipButton();   // in-scene >>| (bottom-right) — skips the intro / dismisses the reveal

        // persistent environment (grass/sky); the per-reveal gate is spawned per character
        _env = new GameObject("GachaEnv"); _env.transform.SetParent(_root.transform, false);
        SpawnEnv(EnvBase, _env.transform);
        SpawnEnv(EnvCloud, _env.transform);

        // INTRO (skippable): corridor dolly toward the red doors -> doors open -> white flash -> reveal.
        if (!_config.SkipIntro) yield return PlayIntro();

        // REVEAL — single (or each of the 10)
        int count = _config.TenPull ? _chars.Count : 1;
        for (int i = 0; i < count && _running; i++)
        {
            yield return RevealOne(_chars[i], i, count);
            if (!_running) break;
        }

        // wait for the user to dismiss, then exit back to the viewer
        yield return WaitForDismiss();
        if (prevActive.IsValid()) { /* restored in Exit */ }
        Exit();
    }

    // ---------- intro (corridor dolly toward the doors; the Class-Rep WALKER is a baked USM movie we can't play,
    //            so this is the approved 3D corridor-dolly fallback) ----------
    const string EnvCorridor = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_corridor00";
    public static float IntroDollyTime = 2.8f;
    public static float IntroCamStartZ = 15f, IntroCamEndZ = 2.6f, IntroCamHeight = 1.25f;
    GameObject _corridor, _flash; Camera _introCam;

    IEnumerator PlayIntro()
    {
        // hide the grass/sky race env so the intro shows a clean corridor (the racetrack gate must not bleed through)
        if (_env != null) _env.SetActive(false);

        // spawn the corridor (doors at z=0, hall extends +z)
        bool anySsr = false; for (int i = 0; i < (_config.TenPull ? _chars.Count : 1); i++) if (RarityForSlot(i) == "ssr") { anySsr = true; break; }
        _corridor = SpawnEnv(EnvCorridor, _root.transform);
        Transform leafL = null, leafR = null;
        Vector3 leafL0 = Vector3.zero, leafR0 = Vector3.zero;
        if (_corridor != null)
        {
            string door = anySsr ? "door_ssr" : "door_normal";
            var dn = _corridor.transform.Find("door_normal"); if (dn) dn.gameObject.SetActive(door == "door_normal");
            var ds = _corridor.transform.Find("door_ssr"); if (ds) ds.gameObject.SetActive(door == "door_ssr");
            var d = _corridor.transform.Find(door);
            if (d) { leafL = d.Find(door + "_L"); leafR = d.Find(door + "_R"); }
            // corridor door leaves REST at localPos ±1.10 (the hinge) — open by ADDING an offset, not setting absolute
            if (leafL) leafL0 = leafL.localPosition;
            if (leafR) leafR0 = leafR.localPosition;
        }

        // dedicated intro camera (fully controlled dolly), above the AnimationCamera
        var camGo = new GameObject("GachaIntroCam");
        SceneManager.MoveGameObjectToScene(camGo, _scene);
        _introCam = camGo.AddComponent<Camera>();
        _introCam.depth = 5; _introCam.fieldOfView = 46f;
        _introCam.clearFlags = CameraClearFlags.SolidColor; _introCam.backgroundColor = new Color(0.55f, 0.78f, 0.95f, 1f);

        Vector3 lookTarget = new Vector3(0, 1.05f, -2.5f);   // the doors (door centre ~1.23 high, at z=0) — level view
        float t = 0f;
        bool opened = false;
        while (t < IntroDollyTime && _running)
        {
            if (_advance || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)) { _advance = false; break; } // skip (>>| button / click)
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / IntroDollyTime));
            float z = Mathf.Lerp(IntroCamStartZ, IntroCamEndZ, k);
            camGo.transform.position = new Vector3(0, IntroCamHeight, z);
            camGo.transform.LookAt(lookTarget);
            // open the doors over the last third of the dolly (slide each leaf outward from its rest hinge)
            if (k > 0.6f)
            {
                float dk = Mathf.SmoothStep(0f, 1f, (k - 0.6f) / 0.4f);
                if (leafL) leafL.localPosition = leafL0 + new Vector3(DoorOpenX * dk, 0, 0);
                if (leafR) leafR.localPosition = leafR0 + new Vector3(-DoorOpenX * dk, 0, 0);
                opened = true;
            }
            yield return null;
        }
        if (leafL) leafL.localPosition = leafL0 + new Vector3(DoorOpenX, 0, 0);
        if (leafR) leafR.localPosition = leafR0 + new Vector3(-DoorOpenX, 0, 0);

        // white flash to cover the cut into the reveal
        yield return Flash(0.35f);

        // restore the race env (grass/sky) for the reveal
        if (_env != null) _env.SetActive(true);

        // tear down the intro (corridor + intro cam); the reveal uses the AnimationCamera
        if (_introCam != null) { Object.Destroy(_introCam.gameObject); _introCam = null; }
        if (_corridor != null) { Object.Destroy(_corridor); _corridor = null; }
    }

    IEnumerator Flash(float dur)
    {
        var go = new GameObject("_GachaFlash"); go.transform.SetParent(transform, false);
        var canvas = go.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 29000;
        var img = go.AddComponent<UnityEngine.UI.Image>(); img.color = new Color(1, 1, 1, 0);
        var rt = img.GetComponent<RectTransform>(); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        _flash = go;
        float t = 0f;
        while (t < dur) { t += Time.deltaTime; img.color = new Color(1, 1, 1, Mathf.Clamp01(t / dur)); yield return null; }   // up to white
        img.color = Color.white;
        // hold one frame at white (the reveal env swaps under it), then the reveal fades it out
        StartCoroutine(FadeOutFlash(go, img, 0.5f));
    }

    IEnumerator FadeOutFlash(GameObject go, UnityEngine.UI.Image img, float dur)
    {
        yield return null;
        float t = 0f;
        while (t < dur && go != null) { t += Time.deltaTime; img.color = new Color(1, 1, 1, 1f - Mathf.Clamp01(t / dur)); yield return null; }
        if (go != null) Object.Destroy(go);
        if (_flash == go) _flash = null;
    }

    // ---------- reveal ----------
    IEnumerator RevealOne(LiveCharacterSelect sel, int index, int total)
    {
        if (sel == null || sel.CharaEntry == null || sel.CharaEntry.Id <= 0) yield break;
        int id = sel.CharaEntry.Id;
        string rarity = RarityForSlot(index);
        bool ssr = rarity == "ssr";

        // tear down the previous reveal's model + gate (sequential 10-pull)
        ClearReveal();

        // 1) the ornate rarity gate (closed)
        _gate = SpawnGate(rarity);

        // 2) load the selected character+costume into the gacha scene
        yield return Builder.LoadUma(sel.CharaEntry, string.IsNullOrEmpty(sel.CostumeId) ? "00" : sel.CostumeId, false);
        _model = Builder.CurrentUMAContainer;
        if (_model == null) { Debug.LogWarning($"[Gacha] failed to load chr{id} costume {sel.CostumeId}"); yield break; }
        if (_model.gameObject.scene != _scene) SceneManager.MoveGameObjectToScene(_model.gameObject, _scene);
        _model.transform.position = Vector3.zero;

        // 3) play the authentic reveal body+facial+camera, HONORING the _pos clip (places the char at the gate;
        //    the baked _cam then frames it). type01..07 r/sr body misses the shared type00 cam -> load it explicitly.
        if (!PlayRevealMotion(_model, ssr, id))
        {
            Debug.LogWarning($"[Gacha] no gacha reveal motion for chr{id}; rarity={rarity}");
        }

        // 4) low up-shot of the closed gate (official f0980-f1200) -> [3★ gold->rainbow tease] -> doors SWING open
        CreateGateCam();
        if (ssr) yield return GateChangeTease();           // 3★: hold gold, then flip to the rainbow cycle
        else     yield return new WaitForSeconds(PreOpenHold);
        yield return OpenGate();                            // authentic hinge swing (baked clip)
        // 5) EMERGE-RUN: the char runs out through the open gate toward a tracking camera (official f1000-f1400),
        //    revealing the grass course + grandstand crowd behind her. Replaces the old static frontal pose.
        DestroyGateCam();
        yield return EmergeRun(_model);
        // 6) voice + result card + hold (the follow cam stays on the final framing under the card)
        PlayRevealAudio(id);   // the character's gacha voice line
        int tier = rarity == "ssr" ? 3 : rarity == "sr" ? 2 : 1;
        if (GachaFlashCard.UseFlashCard)
            GachaFlashCard.Show(sel.CharaEntry.GetName(), GetDressTitle(id, sel.CostumeId), tier, index, total);
        else
            ShowNamePlate(sel.CharaEntry.GetName(), rarity, index, total);
        yield return new WaitForSeconds(RevealHold);
    }

    // The frontal reveal camera (verified z=+3.76 looking back at the char/gate at origin) — it frames the char
    // dead-on THROUGH the opening gate. The per-personality r_sr camera is a close side-pose cam that does NOT
    // frame through the gate, so we always drive this frontal cam and only vary the POSE by rarity/personality
    // (so non-SSR chars still get their own reveal pose — not "just the SSR animation").
    const string FrontalRevealCam = "3d/motion/gacha/camera/type00/anm_gac_type00_chr_get_ssr1_001_01_cam";

    bool PlayRevealMotion(UmaContainerCharacter chara, bool ssr, int id)
    {
        string body = ssr
            ? "3d/motion/gacha/body/type00/anm_gac_type00_chr_get_ssr1_001_01"
            : $"3d/motion/gacha/body/type{ResolvePersonality(id):00}/anm_gac_type{ResolvePersonality(id):00}_chr_get_r_sr_001_01";
        if (!Main.AbList.TryGetValue(body, out var be)) return false;
        chara.LoadAnimation(be);                                   // body + facial + auto _cam + _pos
        // SUPPRESS the scene-space _pos clip: the ssr reveal keeps the char at origin but the r_sr reveal's _pos
        // throws it to z~38 (a different scene layout we don't reconstruct). Anchoring at origin + the frontal cam
        // frames EVERY rarity/personality identically (pose still varies). _anchorModel keeps it pinned each frame.
        chara.OverrideController["clip_p"] = null;
        if (chara.UmaAnimator) chara.UmaAnimator.SetLayerWeight(2, 0f);
        chara.transform.position = Vector3.zero;
        _anchorModel = chara;
        // drive the validated frontal gate-reveal camera (consistent framing through the opening gate)
        if (Main.AbList.TryGetValue(FrontalRevealCam, out var ce)) chara.LoadAnimation(ce);
        return true;
    }

    UmaContainerCharacter _anchorModel;
    void LateUpdate()
    {
        if (_anchorModel != null)
        {
            _anchorModel.transform.position = Vector3.zero;
            if (_anchorModel.UmaAnimator) _anchorModel.UmaAnimator.SetLayerWeight(2, 0f);
        }
        if (_gateRainbow && _gateMats.Count > 0)
        {
            // flowing rainbow on the gate filigree (uniform-hue reconstruction of the 3★ rainbow gate)
            Color c = Color.HSVToRGB(Mathf.Repeat((Time.time - _gateRainbowT0) * 0.35f, 1f), 0.6f, 1f);
            SetGateTint(c);
        }
    }

    IEnumerator OpenGate()
    {
        if (_gate == null) yield break;
        AnimationClip clip = null;
        if (Main != null && Main.AbList.TryGetValue(GateOpenClip, out var ce)) { try { clip = ce.Get<AnimationClip>(); } catch { } }
        if (clip != null)
        {
            // AUTHENTIC: the baked clip rotates the leaves on their Y-hinge (verified in-engine — a swing, not a slide)
            float len = clip.length > 0.01f ? clip.length : DoorOpenTime;
            float t = 0f;
            while (t < len) { t += Time.deltaTime; clip.SampleAnimation(_gate, Mathf.Min(t, len)); yield return null; }
            clip.SampleAnimation(_gate, len);
        }
        else if (_leafL != null || _leafR != null)
        {
            // FALLBACK (clip missing): swing the leaves open on their Y-hinge (NOT a slide)
            Vector3 l0 = _leafL ? _leafL.localEulerAngles : Vector3.zero;
            Vector3 r0 = _leafR ? _leafR.localEulerAngles : Vector3.zero;
            float t = 0f;
            while (t < DoorOpenTime)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / DoorOpenTime));
                if (_leafL) _leafL.localEulerAngles = l0 + new Vector3(0, -GateSwingAngle * k, 0);
                if (_leafR) _leafR.localEulerAngles = r0 + new Vector3(0,  GateSwingAngle * k, 0);
                yield return null;
            }
        }
    }

    // low up-shot camera for the gate-open beat (official f0980-f1200), above the AnimationCamera; the reveal POSE
    // cuts back to the baked frontal cam when this is destroyed.
    void CreateGateCam()
    {
        if (_gateCam != null) return;
        var camGo = new GameObject("GachaGateCam");
        SceneManager.MoveGameObjectToScene(camGo, _scene);
        _gateCam = camGo.AddComponent<Camera>();
        _gateCam.depth = 6;   // above the AnimationCamera (depth 2)
        _gateCam.fieldOfView = GateCamFov;
        _gateCam.clearFlags = CameraClearFlags.SolidColor;
        _gateCam.backgroundColor = new Color(0.55f, 0.78f, 0.95f, 1f);
        camGo.transform.position = GateCamPos;
        camGo.transform.LookAt(GateCamLook);
    }
    void DestroyGateCam() { if (_gateCam != null) { Object.Destroy(_gateCam.gameObject); _gateCam = null; } }

    // ---------- emerge-run: the char runs out of the gate toward a procedural tracking camera (official f1000-f1400) ----------
    IEnumerator EmergeRun(UmaContainerCharacter chara)
    {
        if (chara == null) yield break;
        // switch to the authentic run/step-out motion (legs); suppress its _pos clip and root motion — the scripted
        // forward translate below owns the displacement (dependable regardless of the rig's baked root motion).
        if (Main != null && Main.AbList.TryGetValue(EmergeBody, out var be)) chara.LoadAnimation(be);
        if (chara.OverrideController != null) chara.OverrideController["clip_p"] = null;
        if (chara.UmaAnimator) { chara.UmaAnimator.SetLayerWeight(2, 0f); chara.UmaAnimator.applyRootMotion = false; }
        _anchorModel = null;   // stop the origin-pin (LateUpdate) so the run translate sticks

        // face the camera side (+z·sign) and run toward it; the follow cam retreats ahead so she stays framed full-body
        float s = FollowCamSign >= 0f ? 1f : -1f;
        Vector3 runDir = new Vector3(0, 0, s);
        Vector3 startPos = new Vector3(0, chara.transform.position.y, 0);
        chara.transform.position = startPos;
        chara.transform.rotation = Quaternion.LookRotation(runDir, Vector3.up) * Quaternion.Euler(0, FollowFaceYaw, 0);

        // cache foot bones — the run clip sits ~0.26m above the floor, so plant the lowest foot on the grass each frame
        var feet = new System.Collections.Generic.List<Transform>();
        foreach (var tr in chara.GetComponentsInChildren<Transform>())
        { var n = tr.name; if (n.Contains("Toe") || n.Contains("Foot") || n.Contains("Ankle")) feet.Add(tr); }

        CreateFollowCam();
        GroundAndFollow(chara, startPos, runDir, feet, 0f);
        float t = 0f;
        while (t < EmergeRunTime && _running)
        {
            if (_advance || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)) { _advance = false; break; }
            t += Time.deltaTime;
            GroundAndFollow(chara, startPos, runDir, feet, RunSpeed * Mathf.Min(t, EmergeRunTime));
            yield return null;
        }
        GroundAndFollow(chara, startPos, runDir, feet, RunSpeed * Mathf.Min(t, EmergeRunTime));
    }

    // position the char along the run axis, plant the lowest foot on the grass (y = startPos.y), then track with the cam
    void GroundAndFollow(UmaContainerCharacter chara, Vector3 startPos, Vector3 runDir, System.Collections.Generic.List<Transform> feet, float dist)
    {
        chara.transform.position = startPos + runDir * dist;
        if (feet != null && feet.Count > 0)
        {
            float lowest = float.MaxValue;
            foreach (var f in feet) if (f != null && f.position.y < lowest) lowest = f.position.y;
            if (lowest < float.MaxValue)
            {
                var p = chara.transform.position; p.y += (startPos.y - lowest); chara.transform.position = p;
            }
        }
        UpdateFollowCam(chara, runDir);
    }

    void CreateFollowCam()
    {
        if (_followCam != null) return;
        var camGo = new GameObject("GachaRevealFollowCam");
        SceneManager.MoveGameObjectToScene(camGo, _scene);
        _followCam = camGo.AddComponent<Camera>();
        _followCam.depth = 6;   // above the AnimationCamera (depth 2)
        _followCam.fieldOfView = FollowCamFov;
        _followCam.clearFlags = CameraClearFlags.SolidColor;
        _followCam.backgroundColor = new Color(0.55f, 0.78f, 0.95f, 1f);
    }
    void DestroyFollowCam() { if (_followCam != null) { Object.Destroy(_followCam.gameObject); _followCam = null; } }

    void UpdateFollowCam(UmaContainerCharacter chara, Vector3 runDir)
    {
        if (_followCam == null || chara == null) return;
        Vector3 chest = ChestPoint(chara);
        Vector3 pos = chest + runDir * FollowDist;   // ahead of her along the run axis -> she runs toward the cam
        pos.y = chest.y + FollowCamRise;
        _followCam.transform.position = pos;
        _followCam.transform.LookAt(chest);
    }

    Vector3 ChestPoint(UmaContainerCharacter chara)
    {
        if (chara == null) return Vector3.zero;
        if (chara.UpBodyBone != null) return chara.UpBodyBone.transform.position;
        return chara.transform.position + Vector3.up * 1.2f;
    }

    // 3★ gold->rainbow "IsChangeGate" tease: hold gold on the low cam, then flip into the flowing rainbow cycle
    IEnumerator GateChangeTease()
    {
        float t = 0f;
        while (t < GateChangeTeaseTime) { t += Time.deltaTime; yield return null; }
        _gateRainbow = true; _gateRainbowT0 = Time.time;
    }

    GameObject SpawnGate(string rarity)
    {
        string key = string.Format(EnvGateFmt, rarity);
        var go = SpawnEnv(key, _root.transform);
        if (go == null && rarity != "normal") go = SpawnEnv(string.Format(EnvGateFmt, "normal"), _root.transform);
        _leafL = _leafR = null;
        _gateMats.Clear();
        _gateRainbow = false;
        if (go != null)
        {
            foreach (Transform t in go.transform)
            {
                if (t.name.EndsWith("_l")) _leafL = t;
                else if (t.name.EndsWith("_r")) _leafR = t;
            }
            // capture instanced leaf materials so we can tint _AmbientColor without touching the shared asset
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                foreach (var m in r.materials) if (m != null && m.HasProperty("_AmbientColor")) _gateMats.Add(m);
            // base rarity colour (3★ starts gold, then teases to rainbow in OpenGate)
            Color baseTint = rarity == "normal" ? GateTintNormal : GateTintGold;
            SetGateTint(baseTint);
        }
        return go;
    }

    void SetGateTint(Color c) { foreach (var m in _gateMats) if (m != null) m.SetColor("_AmbientColor", c); }

    // ---------- environment / viewer hide ----------
    GameObject SpawnEnv(string key, Transform parent)
    {
        if (Main == null || !Main.AbList.TryGetValue(key, out var e)) return null;
        GameObject pf = null;
        try { pf = e.Get<GameObject>(); } catch { return null; }
        if (pf == null) return null;
        var go = Object.Instantiate(pf, parent);
        go.name = System.IO.Path.GetFileName(key);
        return go;
    }

    void HideViewer()
    {
        // capture + hide the pre-gacha viewer model (LoadUma will overwrite CurrentUMAContainer)
        _prevModel = Builder ? Builder.CurrentUMAContainer : null;
        if (_prevModel != null) _prevModel.gameObject.SetActive(false);

        // disable the orbit camera so the gacha (AnimationCamera, depth 2) is the only view
        var mainCam = Camera.main;
        if (mainCam != null && mainCam.gameObject.scene.name == "Version2") { _orbitCam = mainCam; _orbitCam.enabled = false; }

        // the AnimationCamera clears to chroma-key GREEN (clearFlags=Skybox, skybox=null) for screenshots — that
        // shows through above the cloud/grass env. Clear to sky-blue during the gacha; restore on exit.
        if (Builder != null && Builder.AnimationCamera != null)
        {
            var ac = Builder.AnimationCamera;
            _savedClear = ac.clearFlags; _savedBg = ac.backgroundColor; _camSaved = true;
            ac.clearFlags = CameraClearFlags.SolidColor;
            ac.backgroundColor = new Color(0.55f, 0.78f, 0.95f, 1f);
        }

        // hide the model-viewer UI canvases (our nameplate canvas is created afterwards, so it stays visible)
        _hiddenCanvases.Clear();
        foreach (var c in Resources.FindObjectsOfTypeAll<Canvas>())
        {
            if (!c.gameObject.scene.IsValid() || c.gameObject.scene.name != "Version2") continue;
            if (c.isRootCanvas && c.enabled) { c.enabled = false; _hiddenCanvases.Add(c); }
        }
    }

    void RestoreViewer()
    {
        foreach (var c in _hiddenCanvases) if (c != null) c.enabled = true;
        _hiddenCanvases.Clear();
        if (_orbitCam != null) { _orbitCam.enabled = true; _orbitCam = null; }
        if (Builder != null && Builder.AnimationCamera != null)
        {
            if (_camSaved) { Builder.AnimationCamera.clearFlags = _savedClear; Builder.AnimationCamera.backgroundColor = _savedBg; _camSaved = false; }
            Builder.AnimationCamera.enabled = false;
        }
        if (_prevModel != null) { _prevModel.gameObject.SetActive(true); Builder.CurrentUMAContainer = _prevModel; }
    }

    // ---------- dismiss / exit ----------
    IEnumerator WaitForDismiss()
    {
        _advance = false;
        // dismiss on click/space/esc
        while (_running && !_advance)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
                _advance = true;
            yield return null;
        }
    }

    public void RequestSkipOrAdvance() { _advance = true; }

    // in-scene >>| skip/advance button (bottom-right, like the official) — persists through the whole gacha
    void CreateSkipButton()
    {
        var canvasGo = new GameObject("_GachaSkipBtn"); canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 29500;
        canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>().uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        ((UnityEngine.UI.CanvasScaler)canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>()).referenceResolution = new Vector2(1920, 1080);
        canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        var btnGo = new GameObject("skip"); btnGo.transform.SetParent(canvasGo.transform, false);
        var img = btnGo.AddComponent<UnityEngine.UI.Image>(); img.color = new Color(0f, 0f, 0f, 0.5f);
        var rt = btnGo.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f); rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-40, 40); rt.sizeDelta = new Vector2(120, 70);
        var btn = btnGo.AddComponent<UnityEngine.UI.Button>(); btn.onClick.AddListener(RequestSkipOrAdvance);

        var tgo = new GameObject("t"); tgo.transform.SetParent(btnGo.transform, false);
        var txt = tgo.AddComponent<UnityEngine.UI.Text>();
        txt.font = Font.CreateDynamicFontFromOSFont("Arial", 34); txt.fontSize = 34;
        txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white; txt.text = "»|";
        var trt = tgo.GetComponent<RectTransform>(); trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
        _skipBtn = canvasGo;
    }

    void ClearReveal()
    {
        _anchorModel = null;
        StopAudio();
        DestroyGateCam();
        DestroyFollowCam();
        _gateRainbow = false; _gateMats.Clear();
        GachaFlashCard.Hide();
        if (_namePlate != null) { Object.Destroy(_namePlate); _namePlate = null; }
        if (_model != null) { Object.Destroy(_model.gameObject); _model = null; }
        if (_gate != null) { Object.Destroy(_gate); _gate = null; _leafL = _leafR = null; }
    }

    void Exit()
    {
        _running = false;
        ClearReveal();
        if (_introCam != null) { Object.Destroy(_introCam.gameObject); _introCam = null; }
        if (_corridor != null) { Object.Destroy(_corridor); _corridor = null; }
        if (_flash != null) { Object.Destroy(_flash); _flash = null; }
        if (_skipBtn != null) { Object.Destroy(_skipBtn); _skipBtn = null; }
        RestoreViewer();
        if (_root != null) Object.Destroy(_root);
        // restore active scene + unload the gacha scene
        var v2 = SceneManager.GetSceneByName("Version2");
        if (v2.IsValid() && v2.isLoaded) SceneManager.SetActiveScene(v2);
        if (_sceneCreated && _scene.IsValid() && _scene.isLoaded) SceneManager.UnloadSceneAsync(_scene);
        _sceneCreated = false;
        if (Instance == this) Instance = null;
        Object.Destroy(gameObject);
    }

    public void ForceExit() { StopAllCoroutines(); Exit(); }

    // ---------- audio: the character's gacha voice line ----------
    void PlayRevealAudio(int id)
    {
        try
        {
            StopAudio();
            string voi = $"snd_voi_gacha_{id}01";              // voice line
            if (HasAwb(voi)) { _audio = UmaViewerAudio.ApplySound(voi, 0); if (_audio != null) UmaViewerAudio.Play(_audio); }
            string sfx = $"snd_sfx_gacha_{id}01";              // character's themed reveal SE sting (the "song")
            if (HasAwb(sfx)) { _sfx = UmaViewerAudio.ApplySound(sfx, 0); if (_sfx != null) UmaViewerAudio.Play(_sfx); }
        }
        catch (System.Exception ex) { Debug.Log("[Gacha] audio skipped: " + ex.Message); }
    }

    static bool HasAwb(string cue) => Main != null && Main.AbSounds != null && Main.AbSounds.Any(a => a.Name.Contains(cue) && a.Name.EndsWith("awb"));

    void StopAudio() { StopOne(ref _audio); StopOne(ref _sfx); }
    void StopOne(ref UmaViewerAudio.CuteAudioSource a)
    {
        if (a != null)
        {
            try { UmaViewerAudio.Stop(a); } catch { }
            if (a.sourceList != null) foreach (var s in a.sourceList) if (s != null) Object.Destroy(s.gameObject);
            a = null;
        }
    }

    // ---------- nameplate (An2U flash-card stand-in) ----------
    void ShowNamePlate(string charaName, string rarity, int index, int total)
    {
        if (_namePlate != null) Object.Destroy(_namePlate);
        var canvasGo = new GameObject("_GachaNamePlate");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30000;
        var scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        var panel = new GameObject("plate"); panel.transform.SetParent(canvasGo.transform, false);
        var img = panel.AddComponent<UnityEngine.UI.Image>();
        img.color = rarity == "ssr" ? new Color(1f, 0.84f, 0.2f, 0.88f)
                  : rarity == "sr"  ? new Color(0.8f, 0.6f, 1f, 0.88f)
                                    : new Color(0.6f, 0.75f, 1f, 0.85f);
        var prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.10f);
        prt.pivot = new Vector2(0.5f, 0.5f); prt.sizeDelta = new Vector2(760, 104);

        var textGo = new GameObject("text"); textGo.transform.SetParent(panel.transform, false);
        var txt = textGo.AddComponent<UnityEngine.UI.Text>();
        txt.font = Font.CreateDynamicFontFromOSFont("Arial", 42);
        txt.fontSize = 42; txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white;
        string stars = rarity == "ssr" ? "★★★" : rarity == "sr" ? "★★" : "★";
        string idx = total > 1 ? $"  ({index + 1}/{total})" : "";
        txt.text = $"{charaName}  {stars}{idx}";
        var trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
        _namePlate = canvasGo;
    }

    // ---------- helpers ----------
    string RarityForSlot(int index)
    {
        // user-selected per slot (★ button): 3=SSR(rainbow) / 2=SR(gold) / 1=R(silver). Empty/default -> 3★.
        int stars = 3;
        if (_chars != null && index >= 0 && index < _chars.Count && _chars[index] != null)
            stars = Mathf.Clamp(_chars[index].GachaRarity, 1, 3);
        return stars >= 3 ? "ssr" : stars == 2 ? "sr" : "normal";
    }

    // the costume's dress name -> the card's bracketed [title] (same lookup the costume picker uses)
    static string GetDressTitle(int charaId, string costumeId)
    {
        try
        {
            if (Main == null || Main.Costumes == null) return null;
            int sub = 0; int.TryParse(string.IsNullOrEmpty(costumeId) ? "0" : costumeId, out sub);
            var d = Main.Costumes.FirstOrDefault(a => a.CharaId == charaId && a.BodyTypeSub == sub);
            return d != null ? d.DressName : null;
        }
        catch { return null; }
    }

    static int ResolvePersonality(int charaId)
    {
        try
        {
            var ctrl = UmaDatabaseController.Instance;
            var fi = typeof(UmaDatabaseController).GetField("masterDb", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (fi != null && fi.GetValue(ctrl) is Mono.Data.Sqlite.SqliteConnection db && db.State == System.Data.ConnectionState.Open)
            {
                using var cmd = db.CreateCommand();
                cmd.CommandText = $"SELECT value FROM chara_type WHERE chara_id={charaId} AND target_scene=0 AND target_cut=0 AND target_type=0 LIMIT 1";
                var o = cmd.ExecuteScalar();
                if (o != null && int.TryParse(o.ToString(), out int v) && v >= 1 && v <= 7) return v;
            }
        }
        catch { }
        return 1;
    }
}
