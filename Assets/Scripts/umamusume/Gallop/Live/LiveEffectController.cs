using System.Collections.Generic;
using UnityEngine;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    // Port of the game's timeline EFFECT subsystem (Effect / LiveEffectController, dump.cs:766374 /
    // 766459). Spawns + plays the worksheet's effect prefabs (fireworks eff_live_firework_*, bazooka,
    // emoji, etc.) at their keyframes. For owner=World the burst is placed at the key's world `offset`
    // (the prefab itself shapes the burst); colour = color*colorPower; scale = offsetScale.
    //
    // A key is a "play/burst" when its `attribute` has the play bit (0x80000) — observed in song 1083:
    // the frame-0 init key + holds are 0x100000, the burst keys are 0x180000. Each distinct burst key
    // (re)positions + replays the group's single effect instance (mirrors the game: one Effect per
    // timeline group, repositioned + replayed per key). Provenance: decoded/MaybeUseful effectList probe.
    public class LiveEffectController
    {
        private const int FLAG_PLAY = 0x80000;

        private sealed class Inst
        {
            public GameObject prefab;
            public GameObject go;
            public ParticleSystem[] particles;
            public bool failed; // prefab unavailable — don't retry every frame
        }

        private readonly Dictionary<string, Inst> _instances = new Dictionary<string, Inst>();

        // Per group, per frame — AUTHENTIC edge-triggered lifecycle (decoded Effect.Update 0x498F0E0 +
        // AlterUpdate_Effect 0x49E1100). The game has NO clusters / glide / fade-tail: an effect EMITS exactly
        // while the CURRENT key's PLAY bit (0x80000) is set, and is STOPPED+CLEARED the instant the current
        // key is non-play (edge-triggered: Play once on the rising edge, Stop(StopEmittingAndClear) on the
        // falling edge). Position SNAPS to the current key's offset; it lerps toward nextKey ONLY by the key's
        // own interpolateType (the dispatcher passes the factor `t`; 0 = hold/snap). The visible emoji "float"
        // is the PREFAB's particle animation, NOT key-offset interpolation. UmaViewer's earlier
        // cluster/glide/fade-tail machinery was invented and caused the user-reported symptoms (emoji lingers
        // too long, appears too early, eases-in wrong) AND the bazooka-confetti leak — all fixed by this.
        public void Drive(int groupIndex, string effectName, LiveTimelineKeyEffectData curKey, LiveTimelineKeyEffectData nextKey, float currentFrame, float t)
        {
            if (curKey == null || string.IsNullOrEmpty(effectName))
            {
                return;
            }
            // A key with attribute bit 0 set is DISABLED (game: sub_180F4FCE0(key,1)) — treat as "no active key".
            bool disabled = ((int)curKey.attribute & 1) != 0;
            bool isPlay = !disabled && ((int)curKey.attribute & FLAG_PLAY) != 0;

            string id = groupIndex + ":" + effectName;
            if (!_instances.TryGetValue(id, out var inst))
            {
                if (!isPlay)
                {
                    return; // nothing spawned, and the current key isn't a play key
                }
                inst = new Inst();
                _instances[id] = inst;
            }
            if (inst.failed)
            {
                return;
            }

            bool isPlaying = inst.go != null && inst.go.activeSelf;
            if (isPlay && !isPlaying)
            {
                PlayBurst(inst, effectName, curKey, currentFrame); // Play() once on the rising edge
            }
            else if (!isPlay && isPlaying)
            {
                // Falling edge — the game does ParticleSystem.Stop(StopEmittingAndClear) immediately (no fade).
                bool clear = ((int)curKey.attribute & 0x100000) != 0; // CLEAR bit
                if (inst.particles != null)
                {
                    foreach (var ps in inst.particles)
                    {
                        if (ps != null) ps.Stop(true, clear ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting);
                    }
                }
                if (inst.go != null) inst.go.SetActive(false);
                return;
            }

            if (inst.go == null)
            {
                return;
            }

            // Re-parent if the owner changed (camera-space vs world-space).
            Transform parent = ResolveOwner(curKey.owner);
            if (parent != null && inst.go.transform.parent != parent)
            {
                inst.go.transform.SetParent(parent, false);
            }

            // Per-frame transform = the current key (SNAP); lerp toward nextKey only by the key's interp type
            // (t > 0 only when interpolateType != 0 — the dispatcher passes 0 for hold/snap keys, incl. 1083 emoji).
            Vector3 pos = curKey.offset, ang = curKey.offsetAngle;
            Vector3 scl = (curKey.offsetScale == Vector3.zero) ? Vector3.one : curKey.offsetScale;
            if (nextKey != null && t > 0f)
            {
                pos = Vector3.LerpUnclamped(curKey.offset, nextKey.offset, t);
                ang = Vector3.LerpUnclamped(curKey.offsetAngle, nextKey.offsetAngle, t);
                Vector3 ns = (nextKey.offsetScale == Vector3.zero) ? Vector3.one : nextKey.offsetScale;
                scl = Vector3.LerpUnclamped(scl, ns, t);
            }
            var tr = inst.go.transform;
            tr.localPosition = pos;
            tr.localEulerAngles = ang;
            tr.localScale = scl;
        }

        // Resolve the spawn parent by the key's `owner` (LiveCharaPosition): Camera-owned effects
        // (e.g. the emoji / syuchusen, owner=19) live in CAMERA space with z = distance in front of
        // the lens, so they must parent to the live camera — not the world root, or they spawn near
        // origin off-screen. World-owned effects (fireworks, owner=18) parent to the stage root.
        private Transform ResolveOwner(LiveCharaPosition owner)
        {
            var dir = Director.instance;
            if (dir == null) return null;
            if (owner == LiveCharaPosition.Camera)
            {
                return dir.MainCameraTransform != null ? dir.MainCameraTransform : dir.transform;
            }
            return dir.transform; // World (and a safe fallback for character-owned effects for now)
        }

        private void PlayBurst(Inst inst, string effectName, LiveTimelineKeyEffectData key, float currentFrame)
        {
            Transform parent = ResolveOwner(key.owner);
            if (parent == null)
            {
                return;
            }
            if (inst.prefab == null)
            {
                string path = "3d/effect/live/pfb_" + effectName;
                var main = UmaViewerMain.Instance;
                if (main != null && main.AbList != null && main.AbList.TryGetValue(path, out var entry) && entry != null)
                {
                    try { inst.prefab = entry.Get<GameObject>(); }
                    catch { inst.prefab = null; }
                }
                if (inst.prefab == null)
                {
                    inst.failed = true;
                    Debug.LogWarning($"[LiveEffect] effect prefab not found: {path}");
                    return;
                }
            }
            if (inst.go == null)
            {
                inst.go = Object.Instantiate(inst.prefab, parent);
                inst.particles = inst.go.GetComponentsInChildren<ParticleSystem>(true);
            }
            else
            {
                inst.go.transform.SetParent(parent, false); // re-parent in case owner changed
            }

            inst.go.SetActive(true); // rising edge — (re)activate
            var t = inst.go.transform;
            // Spawn at the current key's offset (Drive refines it per-frame). The visible motion is the
            // prefab's particle animation, not a key-offset glide.
            t.localPosition = key.offset;
            t.localEulerAngles = key.offsetAngle;
            t.localScale = (key.offsetScale == Vector3.zero) ? Vector3.one : key.offsetScale;

            // Authentic Effect.Play (0x498E480): Simulate(elapsed) THEN Play, so a burst entered mid-key
            // (or seeked) starts already advanced instead of popping in from frame 0.
            float elapsed = Mathf.Max(0f, (currentFrame - key.frame) / 60f);
            float p = Mathf.Max(key.colorPower, 0f);
            Color c = new Color(key.color.r * p, key.color.g * p, key.color.b * p, key.color.a);
            if (inst.particles != null)
            {
                foreach (var ps in inst.particles)
                {
                    if (ps == null) continue;
                    // Don't override the start colour of particles whose look comes from the prefab's
                    // per-particle vertex colour — the metallic-paper CONFETTI (shader
                    // TransparentEnvMapNoColor) authors its rainbow via startColor.mode=RandomColor with a
                    // 7-key gradient; final = MainTex × _Color × vertexColor. Overwriting startColor with the
                    // single key tint flattens that rainbow to uniform white. The game tints such effects via
                    // the material _Color, not the particle colour — so leave startColor to the prefab here.
                    var psr = ps.GetComponent<ParticleSystemRenderer>();
                    bool preserveStartColor = psr != null && psr.sharedMaterial != null && psr.sharedMaterial.shader != null
                        && (psr.sharedMaterial.shader.name.Contains("NoColor") || psr.sharedMaterial.name.Contains("paper"));
                    if (!preserveStartColor)
                    {
                        var m = ps.main;
                        m.startColor = c;
                    }
                    ps.Clear(true);
                    if (elapsed > 0.001f) ps.Simulate(elapsed, true, true);
                    ps.Play(true);
                }
            }
        }

        public void Clear()
        {
            foreach (var kv in _instances)
            {
                if (kv.Value.go != null) Object.Destroy(kv.Value.go);
            }
            _instances.Clear();
        }
    }
}
