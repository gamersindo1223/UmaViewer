using System.Collections.Generic;
using UnityEngine;
using Gallop.CutIn.Cutt;

// Lean per-frame driver for the cut-in timeline EFFECT channel. Mirrors UmaViewer's LiveEffectController.Drive
// (decoded from LiveTimelineControl.AlterUpdate_Effect): time->frame@30fps, per effect group find the current
// key, edge-trigger play/stop. The effect PREFAB is the direct GameObject ref TimelineKeyEffectDataList._prefab.
public class GachaCutInDriver : MonoBehaviour
{
    const int FPS = 30; // CutInTimelineController._targetFps default (DEFAULT_TARGET_FPS)

    CutInTimelineWorkSheet _sheet;
    Transform _owner;
    float _startTime;
    bool _playing;

    class FxInst { public GameObject go; public ParticleSystem[] ps; }
    readonly Dictionary<int, FxInst> _fx = new Dictionary<int, FxInst>();

    public void Play(CutInTimelineWorkSheet sheet, Transform owner)
    {
        Cleanup();
        _sheet = sheet;
        _owner = owner;
        _startTime = Time.time;
        _playing = true;
    }

    void Update()
    {
        if (!_playing || _sheet == null || _sheet._effectList == null) return;
        int frame = Mathf.RoundToInt((Time.time - _startTime) * FPS);
        var groups = _sheet._effectList;
        for (int i = 0; i < groups.Count; i++)
        {
            var g = groups[i];
            if (g == null || g._keys == null) continue;
            var keys = g._keys;
            var cur = FindCurrent(keys, frame);
            bool play = cur != null && cur._play && !cur._stop && !cur._hide;

            if (!_fx.TryGetValue(i, out var inst)) { if (!play) continue; inst = new FxInst(); _fx[i] = inst; }
            bool active = inst.go != null && inst.go.activeSelf;

            if (play && !active)
            {
                if (inst.go == null)
                {
                    if (keys._prefab == null) continue; // no prefab ref bound for this group
                    inst.go = Instantiate(keys._prefab, _owner != null ? _owner : transform);
                    inst.go.name = "_GachaFx_" + (string.IsNullOrEmpty(g._name) ? i.ToString() : g._name);
                    inst.ps = inst.go.GetComponentsInChildren<ParticleSystem>(true);
                    if (cur._usePosition) inst.go.transform.localPosition = cur._pos;
                    if (cur._useScale && cur._scale != Vector3.zero) inst.go.transform.localScale = cur._scale;
                }
                else inst.go.SetActive(true);
                if (inst.ps != null) foreach (var p in inst.ps) { if (p) { p.Clear(true); p.Play(true); } }
            }
            else if (!play && active)
            {
                if (inst.ps != null) foreach (var p in inst.ps) { if (p) p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); }
                inst.go.SetActive(false);
            }
        }
    }

    static TimelineKeyEffectData FindCurrent(TimelineKeyEffectDataList keys, int frame)
    {
        var list = keys.thisList;
        if (list == null) return null;
        TimelineKeyEffectData cur = null;
        for (int i = 0; i < list.Count; i++)
        {
            var k = list[i];
            if (k == null) continue;
            if (k._frame <= frame) cur = k; else break;
        }
        return cur;
    }

    public void Cleanup()
    {
        foreach (var kv in _fx) if (kv.Value != null && kv.Value.go != null) Destroy(kv.Value.go);
        _fx.Clear();
        _playing = false;
        _sheet = null;
    }

    void OnDisable() { Cleanup(); }
}
