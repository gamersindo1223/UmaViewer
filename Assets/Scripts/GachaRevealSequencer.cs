using System.Collections;
using UnityEngine;

// Drives the timed GACHA gate-open reveal on the loaded character. Built no-guess from the decoded game data +
// in-engine verification (see GachaCutInController header). The authentic gacha reveal is a gate-open emergence:
// the ornate gate doors open and the character is revealed playing a personality-typed gacha reveal motion.
//
// The two non-obvious mechanics this class encodes (both verified in-engine, 2026-06-27):
//   * The gacha reveal body clips ship a sibling _pos clip that places the char at the gacha-SCENE position
//     (z≈14.46). The matching gacha _cam clip is authored in a near-origin frame, so applying _pos yanks the
//     char out of the camera's view ("looks away"). FIX: suppress the position layer (weight 0) + re-anchor the
//     char at the origin each LateUpdate, so the authentic gacha body+camera frame the char dead-on.
//   * The gate-open BG clip (anm_gac_..._bg_gate_open01) has 0 curve bindings against the corridor prefab's
//     hierarchy (it targets a different scene rig) — it is a no-op. The corridor's door leaves rest at
//     localPosition.x = ±DoorOpenX (open); closed = x 0 (meeting centre). So we drive a real open by sliding
//     the door_{rarity}_L/_R leaves from 0 → ±DoorOpenX over the decoded 0.47s gate-open duration.
public class GachaRevealSequencer : MonoBehaviour
{
    // ---- decoded / verified tunables ----
    public static float DoorOpenX = 1.10f;     // corridor door leaf open offset (prefab rest pose, verified)
    public static float DoorOpenTime = 0.47f;  // gate-open clip length (decoded: anm_gac_..._bg_gate_open01 len=0.47)
    public static float RevealHold = 2.2f;     // hold after the gate reveal before the SSR skill cut-in chains

    UmaContainerCharacter _chara;
    Transform _leafL, _leafR;
    bool _anchor;
    int _ssrChrId = -1;

    public void Begin(UmaContainerCharacter chara, GameObject corridor, string doorName, bool chainSkillCutIn, int chrId)
    {
        _chara = chara;
        _ssrChrId = chainSkillCutIn ? chrId : -1;
        if (corridor != null && !string.IsNullOrEmpty(doorName))
        {
            var door = corridor.transform.Find(doorName);
            if (door != null) { _leafL = door.Find(doorName + "_L"); _leafR = door.Find(doorName + "_R"); }
        }
        _anchor = true;
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        // doors start CLOSED (leaves meet centre)
        if (_leafL) _leafL.localPosition = Vector3.zero;
        if (_leafR) _leafR.localPosition = Vector3.zero;
        yield return null;

        // slide the leaves open (eased) over the decoded gate-open duration
        float t = 0f;
        while (t < DoorOpenTime)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / DoorOpenTime));
            if (_leafL) _leafL.localPosition = new Vector3(DoorOpenX * k, 0f, 0f);
            if (_leafR) _leafR.localPosition = new Vector3(-DoorOpenX * k, 0f, 0f);
            yield return null;
        }

        // SSR: chain the per-character skill cut-in after the gate reveal holds (the authentic
        // GachaCutInR3SkillCutIn step that plays after the gate-start reveal)
        if (_ssrChrId > 0 && _chara != null && UmaViewerMain.Instance != null)
        {
            yield return new WaitForSeconds(RevealHold);
            string skill = $"3d/motion/cutin/chara/body/chr{_ssrChrId}_001/anm_cti_chr{_ssrChrId}_001";
            if (UmaViewerMain.Instance.AbList.TryGetValue(skill, out var e))
            {
                _anchor = false;                                  // the skill cut-in self-frames at the origin
                if (_chara.UmaAnimator != null) _chara.UmaAnimator.SetLayerWeight(2, 1f); // let its own _pos apply
                _chara.LoadAnimation(e);
            }
        }
    }

    void LateUpdate()
    {
        // keep the char anchored at the origin with the gacha scene-space position layer suppressed
        if (_anchor && _chara != null)
        {
            _chara.transform.position = Vector3.zero;
            if (_chara.UmaAnimator != null) _chara.UmaAnimator.SetLayerWeight(2, 0f);
        }
    }
}
