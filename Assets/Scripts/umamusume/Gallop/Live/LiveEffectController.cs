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
        // Main's native render session binds the same controller already owned by the
        // timeline. A bound native route must never fall through to the historical name,
        // material, synthetic layer or owner-root heuristics below.
        private LiveNativeEffectSession _native;
        public bool IsNativeBound => _native != null && !_native.IsDisposed;
        public LiveNativeEffectSession NativeSession => IsNativeBound ? _native : null;
        public void BindNative(LiveNativeEffectSession session)
        {
            if (session == null || session.IsDisposed) throw new System.ArgumentException("A live native EFFECT session is required.", nameof(session));
            if (ReferenceEquals(_native, session)) return;
            Clear();
            _native = session;
        }
        public bool BeginNativeFrame(in LiveNativeEffectClock clock)
            => (_native ?? throw new System.InvalidOperationException("Native EFFECT session is not bound.")).BeginFrame(clock);
        public void DriveNative(int groupIndex, LiveTimelineEffectData group, LiveTimelineKeyEffectData current,
            LiveTimelineKeyEffectData next, float currentFrame, float interpolation)
            => (_native ?? throw new System.InvalidOperationException("Native EFFECT session is not bound.")).Drive(groupIndex, group, current, next, currentFrame, interpolation);
        public void ApplyNativeScale(int groupIndex, LiveTimelineEffectData group, LiveTimelineKeyEffectData current)
            => (_native ?? throw new System.InvalidOperationException("Native EFFECT session is not bound.")).ApplyScale(groupIndex, group, current);
        public void EndNativeFrame()
            => (_native ?? throw new System.InvalidOperationException("Native EFFECT session is not bound.")).EndFrame();
        public void PauseNative(bool paused)
            => (_native ?? throw new System.InvalidOperationException("Native EFFECT session is not bound.")).Pause(paused);

        private const int FLAG_PLAY = 0x80000;

        // ---- Post-DOF overlay effects (emoji discs, the face-gag marks) --------------------------
        // The game keeps these SHARP over a defocused background (ref/r_0104.png: emojis crisp while the
        // bg is DOF-blurred) and the face-gag marks are occluded by the hands (the "see thru" report).
        // They are transparent quads, so the DOF CoC pass reads the depth BEHIND them — they must be
        // drawn AFTER the post chain instead. LivePostFxRenderFeature draws this registry at
        // AfterRenderingPostProcessing; GameCullingMask strips the LivePostFx layer (29) from every
        // camera key's mask so the normal forward pass never draws them.
        public static readonly List<Renderer> PostFxRenderers = new List<Renderer>();
        // Authored effect-name substrings that render as post overlays. "emoji" = the yellow gag discs —
        // plain alpha-blend quads, safe to draw after post. The face-gag marks ("attack"/"piyo": the
        // eye/eye2/ear/ear2/namida_L/R/face prefab roots) use Cygames/Effect/TransparentCustom/
        // TransparentDistortionCD — a SCREEN-DISTORTION shader that grabs the frame; drawn after post it
        // samples stale/garbage input and rendered "no eyes + broken swirl + off colours" (user report
        // 2026-10-11). They stay in the normal pass: at the character's depth the DOF blur on them is
        // ~the character's, and the hands occlude them through the depth buffer (verified at t=104).
        // World FX (firework/bazooka/syuchusen) also stay in the normal pass.
        private static readonly string[] PostFxNameHints = { "emoji" };

        public static bool IsPostFxEffect(string effectName)
        {
            if (string.IsNullOrEmpty(effectName)) return false;
            for (int i = 0; i < PostFxNameHints.Length; i++)
                if (effectName.Contains(PostFxNameHints[i])) return true;
            return false;
        }

        public static void ClearPostFxRegistry()
        {
            PostFxRenderers.Clear();
        }

        private static void RegisterPostFx(GameObject go)
        {
            int layer = LayerMask.NameToLayer("LivePostFx");
            if (layer < 0) return;
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                if (!PostFxRenderers.Contains(r)) PostFxRenderers.Add(r);
        }

        // Resolve an effect prefab's asset path from just its authored name.
        //
        // The game builds live effect paths with Gallop.ResourcePath.GetLiveEffectPath(name, folder,
        // withPrefix), which has FOUR accepted shapes (see LIVE_STAGE_PROTOCOL.md §2):
        //     3d/Effect/Live/{folder}/{name}
        //     3d/Effect/Live/{folder}/pfb_{name}
        //     3d/Effect/Live/{name}
        //     3d/Effect/Live/pfb_{name}
        // The timeline key does not always carry `folder`, so guessing the folder is what made effects
        // silently go missing (the old code only ever tried the last form). Instead of guessing, search
        // the loaded asset index for any key whose file name matches — the index is authoritative.
        private static readonly Dictionary<string, string> _effectPathCache = new Dictionary<string, string>();
        private static readonly List<string> _effectPathCandidates = new List<string>();

        private static string ResolveEffectPath(string effectName)
        {
            if (string.IsNullOrEmpty(effectName)) return null;
            if (_effectPathCache.TryGetValue(effectName, out var hit)) return hit; // "" = known-missing

            var main = UmaViewerMain.Instance;
            if (main == null || main.AbList == null) return null;

            _effectPathCandidates.Clear();
            // Prefer the documented shapes, in order; the bare/pfb forms are the common case.
            _effectPathCandidates.Add("3d/effect/live/pfb_" + effectName);
            _effectPathCandidates.Add("3d/effect/live/" + effectName);
            foreach (var cand in _effectPathCandidates)
            {
                if (main.AbList.ContainsKey(cand)) { _effectPathCache[effectName] = cand; return cand; }
            }

            // Fall back to a name search: the prefab lives in some folder under 3d/effect/live/.
            // Match the FILE name exactly (the key is the path, the value the entry).
            string needle = "pfb_" + effectName.ToLowerInvariant();
            string needleBare = effectName.ToLowerInvariant();
            string best = null;
            foreach (var k in main.AbList.Keys)
            {
                if (string.IsNullOrEmpty(k)) continue;
                string lower = k.ToLowerInvariant();
                if (!lower.StartsWith("3d/effect/live/")) continue;
                int slash = lower.LastIndexOf('/');
                string file = (slash >= 0) ? lower.Substring(slash + 1) : lower;
                if (file == needle || file == needleBare) { best = k; break; }
            }
            _effectPathCache[effectName] = best ?? "";   // cache negatives too
            return best;
        }

        private sealed class Inst
        {
            public GameObject prefab;
            public GameObject go;
            public ParticleSystem[] particles;
            public bool failed; // prefab unavailable — don't retry every frame
            public int lastPlayedFrame = -1; // last burst-START key frame already (re)played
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
            if (_native != null)
                throw new System.InvalidOperationException("A bound native EFFECT controller requires DriveNative with exact group/worksheet identity.");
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
            // The game re-arms + REPLAYS the effect on each fresh BURST/ENTRY key, not just the first. The
            // burst-start bit is 0x100000 (decoded Effect.Update 0x498F0E0 has a reset path that clears the
            // "playing" latch so the next play-flag re-Plays): bazooka bursts (k1 f3348, k3 f4069) + every
            // firework burst carry PLAY|0x100000 (0x180000); the emoji/syuchusen FLOAT keys are PLAY|0x400000
            // WITHOUT 0x100000 (0x480000) so they must NOT re-fire (continuous float, driven by the transform).
            // Firing only on the rising edge dropped every bazooka/firework burst after the first -> "confetti
            // missing". So: (re)play on the rising edge OR on a NEW 0x100000 burst-start key while already active.
            bool burstStart = isPlay && ((int)curKey.attribute & 0x100000) != 0;
            bool newKey = curKey.frame != inst.lastPlayedFrame;
            if (isPlay && (!isPlaying || (burstStart && newKey)))
            {
                PlayBurst(inst, effectName, curKey, currentFrame); // (re)play at this burst key's position
                inst.lastPlayedFrame = curKey.frame;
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
                inst.lastPlayedFrame = -1;
                return;
            }

            if (inst.go == null)
            {
                return;
            }

            // Re-parent if the owner changed (camera-space vs world-space vs character-bone).
            Transform parent = ResolveOwnerTransform(curKey);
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

        // The occurrenceSpot index -> Uma skeleton bone name. Mirrors the decoded
        // Gallop.Live.Cutt.EffectOccurrenceSpot enum (Head=0 .. Position=25); the enum member names ARE the
        // bone names (CharacterObject.EffectOccurrenceSpotNames), so a character-owned effect attaches to
        // e.g. "Head". (Song 1083's piyo dizzy "seeing-stars": owner=Center, occurrenceSpot=Head.)
        private static readonly string[] OccurrenceSpotBones =
        {
            "Head","Nose","Eye_middle_01_L","Eye_bottom_01_L","Eye_middle_01_R","Eye_bottom_01_R",
            "Neck","Chest","Waist","Hand_Attach_L","Thumb_03_L","Index_03_L","Middle_03_L","Ring_03_L","Pinky_03_L",
            "Hand_Attach_R","Thumb_03_R","Index_03_R","Middle_03_R","Ring_03_R","Pinky_03_R",
            "Ankle_L","Toe_L","Ankle_R","Toe_R","Position",
        };

        // Resolve the spawn/parent transform for an effect key by its `owner` (LiveCharaPosition):
        //  - Camera-owned (e.g. the emoji / syuchusen, owner=19): the live camera (camera-space offsets,
        //    z = distance in front of the lens) — not the world root, or they spawn near origin off-screen.
        //  - World-owned (fireworks, owner=18): the stage root.
        //  - CHARACTER-owned (0..17): the performer's `occurrenceSpot` BONE (the game attaches the piyo
        //    dizzy-stars to the lead's Head). The prefab self-animates (piyopiyo_star orbits via its particle
        //    velocityOverLifetime), so parenting to the head + the key offset is all that's needed; the
        //    IsLinkOwnerPosition*/IsLinkOwnerRotate flags are satisfied by parenting (piyo links all + rotate).
        //    Falls back to the chara root, then the world root, when unavailable.
        private Transform ResolveOwnerTransform(LiveTimelineKeyEffectData key)
        {
            var dir = Director.instance;
            if (dir == null) return null;
            LiveCharaPosition owner = key.owner;
            if (owner == LiveCharaPosition.Camera)
            {
                return dir.MainCameraTransform != null ? dir.MainCameraTransform : dir.transform;
            }
            if (owner == LiveCharaPosition.World)
            {
                return dir.transform;
            }
            // Character-owned: index into the formation, attach to the occurrenceSpot bone.
            int idx = LiveCharaSlots.Index(owner);
            var chars = dir.CharaContainerScript;
            if (chars == null || idx < 0 || idx >= chars.Count || chars[idx] == null)
            {
                return dir.transform; // formation slot not loaded — safe world fallback
            }
            var chara = chars[idx];
            int spot = key.occurrenceSpot;
            if (spot >= 0 && spot < OccurrenceSpotBones.Length)
            {
                var bone = chara.FindBoneByName(OccurrenceSpotBones[spot]);
                if (bone != null) return bone;
            }
            return chara.transform; // bone missing — fall back to the chara root
        }

        private void PlayBurst(Inst inst, string effectName, LiveTimelineKeyEffectData key, float currentFrame)
        {
            Transform parent = ResolveOwnerTransform(key);
            if (parent == null)
            {
                return;
            }
            if (inst.prefab == null)
            {
                string path = ResolveEffectPath(effectName);
                var main = UmaViewerMain.Instance;
                if (path != null && main != null && main.AbList != null
                    && main.AbList.TryGetValue(path, out var entry) && entry != null)
                {
                    try { inst.prefab = entry.Get<GameObject>(); }
                    catch { inst.prefab = null; }
                }
                if (inst.prefab == null)
                {
                    inst.failed = true;
                    Debug.LogWarning($"[LiveEffect] effect prefab not found for '{effectName}' (tried the documented "
                                     + $"3d/effect/live/ forms + a name search)");
                    return;
                }
            }
            if (inst.go == null)
            {
                inst.go = Object.Instantiate(inst.prefab, parent);
                inst.particles = inst.go.GetComponentsInChildren<ParticleSystem>(true);
                RestoreShineParticles(inst, effectName); // re-supply the syuchusen 'top' shine/star (lost dependency material)
                if (IsPostFxEffect(effectName)) RegisterPostFx(inst.go); // post-DOF overlay path (see the class header)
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

        // The syuchusen ("音がでない" gag) speed-lines prefab has a 'top' billboard sub-particle = the bright
        // 4-point SHINE/star. Its ParticleSystemRenderer ships with a NULL material + disabled renderer because
        // the prefab's AB dependency manifest only lists mtl_eff_com_shucyusen (the line material) and dropped
        // the shine material — so the "shining light" never drew. The original material name is unrecoverable
        // (a broken reference is just null at runtime), so re-supply the closest common-effect additive shine
        // and enable the renderer. Live-tunable for A/B (mtl_eff_com_shine_01 / flare_01 / light_01).
        public static string ShineMaterialPath = "sourceresources/3d/effect/common/materials/mtl_eff_com_shine_01";
        private static Material _shineMat;
        private static string _shineMatLoadedPath;
        private static Material GetShineMaterial()
        {
            if (_shineMat != null && _shineMatLoadedPath == ShineMaterialPath) return _shineMat;
            _shineMatLoadedPath = ShineMaterialPath;
            var main = UmaViewerMain.Instance;
            if (main != null && main.AbList != null && main.AbList.TryGetValue(ShineMaterialPath, out var e) && e != null)
            { try { _shineMat = e.Get<Material>(); } catch { _shineMat = null; } }
            return _shineMat;
        }
        // Scoped to the SYUCHUSEN 'top' particle with a null material so the INTENTIONAL null-material emitter
        // shapes (the bazooka 'paper' confetti emitters, and the piyo dizzy-effect's 'top' controller) are
        // left untouched — only the syuchusen genuinely lost its shine-material dependency.
        private void RestoreShineParticles(Inst inst, string effectName)
        {
            if (inst.particles == null) return;
            if (string.IsNullOrEmpty(effectName) || effectName.IndexOf("syuchusen", System.StringComparison.OrdinalIgnoreCase) < 0) return;
            foreach (var ps in inst.particles)
            {
                if (ps == null || ps.name != "top") continue;
                var psr = ps.GetComponent<ParticleSystemRenderer>();
                if (psr == null || psr.sharedMaterial != null) continue; // only the lost-material shine
                var mat = GetShineMaterial();
                if (mat != null) { psr.sharedMaterial = mat; psr.enabled = true; }
            }
        }

        public void Clear()
        {
            var native = _native; _native = null; native?.Dispose();
            foreach (var kv in _instances)
            {
                if (kv.Value.go != null)
                {
                    foreach (var renderer in kv.Value.go.GetComponentsInChildren<Renderer>(true)) PostFxRenderers.Remove(renderer);
                    Object.Destroy(kv.Value.go);
                }
            }
            _instances.Clear();
        }
    }
}
