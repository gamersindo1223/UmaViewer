using System.IO;
using System.Linq;
using System.Reflection;
using Mono.Data.Sqlite;
using UnityEngine;

// Plays a faithful GACHA SUMMON reveal on the currently-loaded UmaViewer character — the authentic
// GATE-OPEN EMERGENCE (rebuilt 2026-06-27, replacing the earlier skill-cut-in-as-reveal shortcut).
//
// The real gacha summon (decoded GachaCutInGateStartBase -> GachaCutInR1/R2/R3_1 + GachaCutInR3SkillCutIn)
// is: the ornate rarity gate opens and the character is revealed playing a personality-typed gacha reveal
// motion, then (SSR only) the per-character skill cut-in plays afterward. The previous build played only that
// final SSR skill-cut-in fragment for ALL rarities, with no gate — which is why it didn't resemble the game.
//
// Verified in-engine (chr1003, 2026-06-27 — captures in Assets/Screenshots/gacha_test_*.png):
//   * Reveal body  = 3d/motion/gacha/body/type{P}/anm_gac_type{P}_chr_get_r_sr_001_01  (R/SR, personality P=1..7)
//                  | 3d/motion/gacha/body/type00/anm_gac_type00_chr_get_ssr1_001_01     (SSR, shared)
//     loaded via UmaContainerCharacter.LoadAnimation -> auto-derives the matching gacha _cam + facial (same
//     /body->/camera + _cam naming as cut-ins). The gacha cameras frame the char dead-on at the origin.
//   * The R/SR camera is shared type00 (an auto-derive from a type01..07 body misses), so it is loaded explicitly.
//   * The sibling _pos clip places the char at the gacha-SCENE position (z~14.46) where the camera no longer
//     sees it -> it is SUPPRESSED (position layer weight 0 + origin re-anchor in GachaRevealSequencer).
//   * Gate = the corridor prefab's ornate doors; door_{rarity} leaves slide open (see GachaRevealSequencer).
//   * Personality P = chara_type.value (master DB; the DefaultPersonalityType source), default 1.
//
// Asset scheme (all enumerated from the live AbList — no guessing):
//   gate/corridor = 3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_corridor00  (children: door_normal, door_ssr, corridor, floor)
//   reveal body   = 3d/motion/gacha/body/type{NN}/anm_gac_type{NN}_chr_get_{r_sr|ssr1}_001_01  (+ auto facial/cam)
//   r/sr camera   = 3d/motion/gacha/camera/type00/anm_gac_type00_chr_get_r_sr_001_01_cam
//   skill cut-in  = 3d/motion/cutin/chara/body/chr{id}_001/anm_cti_chr{id}_001  (SSR chain)
//   voice         = sound/s/snd_sfx_gacha_{id}01
// DEFERRED (no guessing): the per-character swap-override (CutInSwapMotionPathFinder — bespoke chars like Gold
//   Ship) uses the standard personality-typed motion here; the door-burst effect id (pfb_eff_gacha_NNN) is
//   encrypted gacha-master data so the reveal uses the cut-in effect channel; the An2U flash name-plate cards
//   remain the Unity-overlay stand-in.
public enum GachaCutInSequence { SingleSummon, R1, R2, R3Skill }

public static class GachaCutInController
{
    static GameObject _corridor;    // gacha gate/corridor backdrop (ornate doors)
    static GameObject _envRoot;     // fallback cut-in sky backdrop (only when the gate is off)
    static GameObject _namePlate;   // name-plate overlay (Canvas)
    static GachaCutInDriver _driver;
    static GachaRevealSequencer _seq;
    static UmaViewerMain Main => UmaViewerMain.Instance;
    static UmaViewerBuilder Builder => UmaViewerBuilder.Instance;

    // ---- feature toggles (each gacha-reveal layer independently switchable) ----
    // EnableGate default ON: the gate now actually OPENS (door leaves slide apart) and frames the authentic
    // gacha reveal — unlike the earlier broken static doors that were dropped on 2026-06-27.
    public static bool EnableGate = true;          // ornate rarity gate (corridor) + door-open animation
    public static bool EnableSceneBackdrop = true; // fallback cut-in sky backdrop (used only when the gate is off)
    public static bool EnableEffects = true;       // the cut-in timeline effect channel
    public static bool EnableNamePlate = true;     // the name-plate overlay (An2U flash card stand-in)
    public static bool EnableAudio = true;         // the gacha reveal SE/voice

    public static void PlayGachaCutIn(GachaCutInSequence seq)
    {
        var chara = Builder ? Builder.CurrentUMAContainer : null;
        if (chara == null || chara.CharaEntry == null)
        {
            Debug.LogWarning("[Gacha] Load a character first (Characters tab), then play a Gacha cut-in.");
            return;
        }
        if (Main == null) return;
        int id = chara.CharaEntry.Id;

        CleanupAll();
        string rarity = RarityOf(seq);
        bool ssr = rarity == "ssr";

        // 1) the ornate rarity gate (corridor backdrop) + the door that will open
        GameObject corridor = null; string doorName = null;
        if (EnableGate) corridor = LoadCorridor(rarity, out doorName);
        // 2) fallback sky backdrop only when the gate is off (the corridor IS the backdrop otherwise)
        if (EnableSceneBackdrop && corridor == null) LoadEnv(id);
        // 3) the authentic gacha reveal (body + facial + gacha camera, _pos suppressed); fall back to the
        //    self-contained skill cut-in if the gacha reveal motion isn't available for this install
        if (!PlayReveal(chara, ssr, id))
        {
            string skill = $"3d/motion/cutin/chara/body/chr{id}_001/anm_cti_chr{id}_001";
            if (Main.AbList.TryGetValue(skill, out var se)) chara.LoadAnimation(se);
            else { Debug.LogWarning($"[Gacha] No gacha reveal or skill cut-in motion for chr{id}."); }
        }
        // 4) the cut-in timeline EFFECT channel
        if (EnableEffects) StartEffectChannel(id, chara.transform);
        // 5) name-plate overlay
        if (EnableNamePlate) ShowNamePlate(chara.CharaEntry.GetName(), rarity);
        // 6) gacha audio (best-effort)
        if (EnableAudio) PlayAudio(id);
        // 7) sequencer: opens the gate doors and (SSR) chains the skill cut-in after the reveal holds
        var go = new GameObject("_GachaRevealSequencer");
        _seq = go.AddComponent<GachaRevealSequencer>();
        _seq.Begin(chara, corridor, doorName, ssr, id);

        Debug.Log($"[Gacha] Playing {seq} (rarity={rarity}) chr{id}: gate={(corridor != null)} door={doorName} ssrChain={ssr}");
    }

    static string RarityOf(GachaCutInSequence seq)
    {
        switch (seq)
        {
            case GachaCutInSequence.R3Skill: return "ssr";
            case GachaCutInSequence.R2: return "sr";
            default: return "normal";
        }
    }

    // ---- the authentic gacha reveal body + camera (with _pos suppressed so it frames at the origin) ----
    static bool PlayReveal(UmaContainerCharacter chara, bool ssr, int id)
    {
        string body;
        bool sharedCam = ssr; // SSR body is type00 -> its _cam auto-derives; R/SR body is type01..07 -> cam is type00
        if (ssr)
        {
            body = "3d/motion/gacha/body/type00/anm_gac_type00_chr_get_ssr1_001_01";
        }
        else
        {
            int p = ResolvePersonality(id);                 // 1..7 (DefaultPersonalityType from chara_type)
            body = $"3d/motion/gacha/body/type{p:00}/anm_gac_type{p:00}_chr_get_r_sr_001_01";
        }
        if (!Main.AbList.TryGetValue(body, out var be)) return false;

        chara.LoadAnimation(be);                            // body + facial + (auto) camera + scene _pos
        // suppress the scene-space position clip so the char stays at the origin where the gacha camera frames it
        chara.OverrideController["clip_p"] = null;
        if (chara.UmaAnimator) chara.UmaAnimator.SetLayerWeight(2, 0f);
        chara.transform.position = Vector3.zero;

        // the R/SR reveal camera is the shared type00 clip (a type01..07 body's auto-derive misses) -> load it
        if (!sharedCam)
        {
            const string cam = "3d/motion/gacha/camera/type00/anm_gac_type00_chr_get_r_sr_001_01_cam";
            if (Main.AbList.TryGetValue(cam, out var ce)) chara.LoadAnimation(ce);
        }
        return true;
    }

    // DefaultPersonalityType (1..7) — chara_type.value (the master-data field GetDefaultPersonalityType reads).
    static int ResolvePersonality(int charaId)
    {
        try
        {
            var ctrl = UmaDatabaseController.Instance;
            var fi = typeof(UmaDatabaseController).GetField("masterDb", BindingFlags.NonPublic | BindingFlags.Instance);
            if (fi != null && fi.GetValue(ctrl) is SqliteConnection db && db.State == System.Data.ConnectionState.Open)
            {
                using var cmd = db.CreateCommand();
                cmd.CommandText = $"SELECT value FROM chara_type WHERE chara_id={charaId} AND target_scene=0 AND target_cut=0 AND target_type=0 LIMIT 1";
                var o = cmd.ExecuteScalar();
                if (o != null && int.TryParse(o.ToString(), out int v) && v >= 1 && v <= 7) return v;
            }
        }
        catch (System.Exception ex) { Debug.Log("[Gacha] personality lookup failed, default 1: " + ex.Message); }
        return 1;
    }

    // ---- the ornate gacha gate (corridor prefab) + per-rarity door ----
    static GameObject LoadCorridor(string rarity, out string doorName)
    {
        doorName = rarity == "ssr" ? "door_ssr" : "door_normal"; // corridor00 carries door_normal + door_ssr (no door_sr)
        const string key = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_corridor00";
        if (!Main.AbList.TryGetValue(key, out var e)) return null;
        GameObject prefab = null;
        try { prefab = e.Get<GameObject>(); } catch { return null; }
        if (prefab == null) return null;
        _corridor = Object.Instantiate(prefab);
        _corridor.name = "_GachaGate_" + rarity;
        // show only the rarity door (the sequencer slides its leaves open)
        var dn = _corridor.transform.Find("door_normal"); if (dn) dn.gameObject.SetActive(doorName == "door_normal");
        var ds = _corridor.transform.Find("door_ssr"); if (ds) ds.gameObject.SetActive(doorName == "door_ssr");
        return _corridor;
    }

    static void LoadEnv(int id)
    {
        if (Main == null) return;
        string envKey = Main.AbList.Keys.FirstOrDefault(k =>
            k.StartsWith($"3d/env/cutin/cutin{id}_") &&
            Path.GetFileName(k).StartsWith($"pfb_env_cutin{id}_") &&
            Path.GetFileName(k).EndsWith("_00") &&
            !Path.GetFileName(k).Contains("_sky"));
        if (envKey == null || !Main.AbList.TryGetValue(envKey, out var envEntry)) return;
        GameObject prefab = null;
        try { prefab = envEntry.Get<GameObject>(); } catch { return; }
        if (prefab == null) return;
        _envRoot = Object.Instantiate(prefab);
        _envRoot.name = "_GachaCutInEnv";
    }

    static void StartEffectChannel(int id, Transform owner)
    {
        if (Main == null) return;
        string cuttPath = $"cutt/cutin/skill/chr{id}_001/chr{id}_001";
        if (!Main.AbList.TryGetValue(cuttPath, out var e)) return;
        GameObject prefab = null;
        try { prefab = e.Get<GameObject>(); } catch { return; }
        if (prefab == null) return;
        var ctrl = prefab.GetComponentInChildren<Gallop.CutIn.Cutt.CutInTimelineController>(true);
        if (ctrl == null || ctrl._data == null) return;
        var sheets = ctrl._data.GetWorkSheetList();
        if (sheets == null || sheets.Count == 0) return;
        if (_driver == null)
        {
            var go = new GameObject("_GachaCutInDriver");
            _driver = go.AddComponent<GachaCutInDriver>();
        }
        _driver.Play(sheets[0], owner);
    }

    // ---- name-plate overlay: approximates the Cygames FlashPlayer name-plate (a 2D vector-anim subsystem
    //      UmaViewer does not have). Shows chara name + rarity tier. ----
    static void ShowNamePlate(string charaName, string rarity)
    {
        var canvasGo = new GameObject("_GachaNamePlate");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30000;
        canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>().uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        ((UnityEngine.UI.CanvasScaler)canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>()).referenceResolution = new Vector2(1920, 1080);

        var panel = new GameObject("plate");
        panel.transform.SetParent(canvasGo.transform, false);
        var img = panel.AddComponent<UnityEngine.UI.Image>();
        Color tier = rarity == "ssr" ? new Color(1f, 0.84f, 0.2f, 0.85f) : rarity == "sr" ? new Color(0.8f, 0.6f, 1f, 0.85f) : new Color(0.6f, 0.75f, 1f, 0.8f);
        img.color = tier;
        var prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = new Vector2(0.5f, 0.08f); prt.anchorMax = new Vector2(0.5f, 0.08f);
        prt.pivot = new Vector2(0.5f, 0.5f); prt.sizeDelta = new Vector2(720, 96);

        var textGo = new GameObject("text");
        textGo.transform.SetParent(panel.transform, false);
        var txt = textGo.AddComponent<UnityEngine.UI.Text>();
        txt.font = Font.CreateDynamicFontFromOSFont("Arial", 40);
        txt.fontSize = 40; txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white;
        txt.text = charaName + "   [" + rarity.ToUpper() + "]";
        var trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

        _namePlate = canvasGo;
    }

    static void PlayAudio(int id)
    {
        try
        {
            string cue = $"snd_sfx_gacha_{id}01";
            if (Main != null && Main.AbList.ContainsKey($"sound/s/{cue}.awb"))
            {
                var src = UmaViewerAudio.ApplySound(cue, 0);
                if (src != null) UmaViewerAudio.Play(src);
            }
        }
        catch (System.Exception ex) { Debug.Log("[Gacha] audio skipped: " + ex.Message); }
    }

    public static void CleanupEnv() { CleanupAll(); }

    public static void CleanupAll()
    {
        if (_seq != null) { Object.Destroy(_seq.gameObject); _seq = null; }
        // restore the character's position layer so normal animations work after a gacha reveal
        var chara = Builder ? Builder.CurrentUMAContainer : null;
        if (chara != null && chara.UmaAnimator != null) chara.UmaAnimator.SetLayerWeight(2, 1f);
        if (_envRoot != null) { Object.Destroy(_envRoot); _envRoot = null; }
        if (_corridor != null) { Object.Destroy(_corridor); _corridor = null; }
        if (_namePlate != null) { Object.Destroy(_namePlate); _namePlate = null; }
        if (_driver != null) _driver.Cleanup();
    }
}
