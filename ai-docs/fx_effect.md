I have a complete, verified picture. Let me write up the deliverable.

---

# AUTHENTIC Uma Musume Timeline EFFECT Subsystem — reverse-engineered, with diff vs UmaViewer

## Provenance / what I pulled
- `decoded_windows/Live/LiveEffectController.cs`, `Common/Effect__tdi26363.cs` (the real `Global.Effect`, field layout confirmed: `+0x70 _isPlay`, `+0xD4 TimelineIndex`, `+0xD8 _isInitialized`), `LiveTimeline/LiveTimelineKeyEffectData.cs`, `EffectUpdateInfo.cs`, `LiveTimelineEffectData.cs`.
- Hex-Rays bodies pulled via `get_body.py`: **AlterUpdate_Effect `0x49E1100`**, **Effect.Update `0x498F0E0`**, **Effect.Play `0x498E480`**, **Effect.Stop `0x498E810`**, **Effect.UpdatePosition `0x498EDC0`**, **Effect.UpdateScale `0x498EF00`**, **Effect.Initialize `0x498D9B0`**, the interp-factor **`0x49F7980`**, frame→time **`0x49FC3A0`**, FindKey helpers **`0xF4FA20 / 0xF4F5D0`**, flag tests **`0xF4FCE0 / 0xF4F7B0`**, **Effect.StopAnimator `0x498E780`**.

The single most important finding: **the authentic system does NOT interpolate or "glide" effect position between keys, has no concept of "clusters", and does NOT keep an effect alive on a fade tail. Show/hide is driven *purely by the per-key flag bits*, and position is the *current key's* offset (snap), with interpolation ONLY for the color/scale family — never for the emoji float.** UmaViewer invented the cluster/lerp/fade-tail machinery, and that is the source of all three symptoms.

---

## 1. The attribute bits (verified, from `LiveTimelineKeyEffectData.cs` + the get_Is* RVAs)

The flags int is at **key+0x14** (`this.flags`, inherited from `LiveTimelineKeyWithInterpolate`). Each accessor masks it:

| Bit | Mask | Accessor | Meaning in lifecycle |
|---|---|---|---|
| **PLAY** | **0x80000** | `get_IsPlay` (RVA 0x4A14920) | trigger/keep-emitting this key |
| **LOOP** | 0x40000 | `get_IsLoop` | particle loop on/off |
| **CLEAR** | 0x100000 | `get_IsClear` (RVA 0x4A148B0) | when stopping, also clear existing particles |
| TRANSPARENT_FX | 0x400000 | `get_IsTransparentFX` | layer routing |
| COLOR_POWER_RGB | 0x800000 | `get_IsColorPowerRGB` | color-power applies to RGB |
| PARTICLE_PARAM | 0x1000000 | `get_IsParticleParam` | apply ParticleParamArray |
| CANCEL_OWNER_SCALE_X/Y/Z | 0x2/4/8000000 | `get_IsLinkOwnerScaleX/Y/Z` | **note: linked when bit is CLEAR** |
| SIMULATE | 0x10000000 | `get_IsSimulated` | |
| IGNORE_COLOR_CORRECTION | 0x20000000 | `get_IsIgnoreColorCorrection` | |
| DISABLE_TIMESCALE | 0x40000000 | `get_IsTimescaleDisabled` | |

There is also a **bit 0 = "key disabled"** test: `AlterUpdate_Effect` calls `sub_180F4FCE0(key, 1)` = `(flags & 1) == 1`; **if set, the whole key is skipped** (line 106: `if (!sub_180F4FCE0(v14, 1))`). UmaViewer ignores this.

UmaViewer's comment "init key = 0x100000, burst = 0x180000" is consistent: 0x180000 = PLAY(0x80000)|CLEAR(0x100000), 0x100000 = CLEAR-only (a hold/stop key). So **`IsPlay` (0x80000) alone is the correct show/emit gate** — UmaViewer's `FLAG_PLAY` constant is right; what's wrong is what it *does* with non-play keys.

---

## 2. AUTHENTIC lifecycle — when it shows, transforms, hides

### a) Dispatcher `AlterUpdate_Effect` (RVA 0x49E1100) — builds `EffectUpdateInfo` per key

For each key index in the channel (`v73 = keyCount`, line 91), per frame:
1. Skip if `(flags & 1)` set (disabled key) — line 106.
2. Gate on conductor/transparent-camera via `sub_180F4F7B0` (line 111).
3. `v22 = curKey = FindKeyCached(list, curFrame)` (`sub_180F4FA20`, line 118); `v23 = nextKey = list[idx+1]` (`sub_180F4F5D0`, line 125). **(Same curKey/nextKey selection UmaViewer already uses — that part matches.)**
4. **Interp factor `v35 = sub_1849F7980(curKey, nextKey, curFrame)`** (line 176) — see §3.
5. **Position/rotation/scale are written into the UpdateInfo by lerping curKey↔nextKey by `v35` ONLY when `nextKey` exists AND a curve condition holds** (lines 199-225). Otherwise (`LABEL_40`, lines 229-240) it **snaps to curKey's values** (raw copy). The lerped fields are: `offset` (a5+12..20), `offsetAngle` (a5+40..48), `offsetScale` (a5+76..84), and `colorPower` (a5+92). **Note what it lerps: position/angle/scale/colorPower — these are the *static* effect-placement values, not a per-frame float animation. For the 1083 emoji the keys carry the SAME offset, so this lerp is a no-op; the emoji's motion comes from the prefab's own particle system, not from key-to-key position lerp.**
6. Crucially it sets two timing fields:
   - **`a5+4 = ProgressTime-as-frames = curFrame − curKey.frame`** (line 243), and
   - **`a5+8 = ProgressTime (sec) = currentTime − (curKey.frame / 60)`, clamped ≥ 0** (lines 247-250, `sub_1849FC3A0 = frame/60`). This is the *elapsed time since the current key*, fed to `Effect.Play` as the simulate offset.
7. The bool flags are copied straight onto the UpdateInfo: **`isEnable = a2+7`, `isPlay = a2+8`** etc. — these are read by `Effect.Update` next.
8. Invokes the `OnUpdateEffect` delegate (line 262) → `LiveEffectController.Update(info)` → `Effect.Update(info)`.

### b) `Effect.Update(info)` (RVA 0x498F0E0) — THE actual show/hide state machine

This is the authority. Field offsets are on the Effect instance (`a1`), info struct is `a2`:

- **Line 393:** `if (!Effect._isInitialized /*+216*/) return;`
- **Lines 395-403 — STOP path:** `if (info.isLoop /*a2+7*/ && info.isClear /*a2+8*/) { particleSystem.Clear(); StopAnimator(); _isPlay=0; }`. (Note: those two info bytes are the loop/clear pair — this is the "reset" guard.)
- **Lines 540-595 — position/rotation EVERY frame:** owner==18 (World) uses `info.offset + _basePosition` (the seeded default, lines 542-552 → `UpdatePosition`); else uses `info.offset` directly. Rotation similarly. **So position = the UpdateInfo's offset (already curKey-snapped or curKey↔nextKey-lerped by the dispatcher), applied raw every frame.** No easing happens here.
- **Lines 676-742 — THE PLAY/STOP TOGGLE (this is the lifecycle core):**
  ```
  if (info.isPlay /*a2+5*/ != _isPlay /*a1+112*/ && _isInitialized)
  {
      if (info.isPlay) {           // rising edge → PLAY
          particleSystem.Simulate(... , true, true, 0);   // sub_1858CB780
          particleSystem.Play(1);                          // sub_1858CB5F0
          ...restart child particle systems...
          _isPlay = 1;
      } else {                      // falling edge → STOP
          particleSystem.Stop(1, 1);   // sub_1858CB950(ps,1,1)  == StopEmittingAndClear
          StopAnimator();
          _isPlay = 0;
      }
  }
  ```
  **This is edge-triggered on `info.isPlay` vs the cached `_isPlay`.** When the current key's PLAY bit is set → Play once; the instant the current key's PLAY bit is clear (i.e. curFrame crosses into a non-play key) → **immediate `Stop(StopEmittingAndClear)`**. There is **no fade tail, no cluster gap, no `nextKey==null` special-case** — the effect stops the moment the timeline's current key is a non-play key.

So: `info.isPlay` is just `curKey.IsPlay` (0x80000) copied through the dispatcher. The effect is **VISIBLE/EMITTING exactly while the current key has the PLAY bit, and STOPPED+CLEARED the frame the current key doesn't.** That is the entire show/hide rule.

### c) `Effect.Play` (0x498E480) / `Effect.Stop` (0x498E810)
- `Play`: `Simulate(elapsedTime, withChildren, restart)` then `Play` — the `elapsedTime` is the `a5+8` ProgressTime from the dispatcher, so a burst seeked mid-key starts already advanced (no pop-in).
- `Stop(isClear)`: `particleSystem.Stop(1, isClear==0 ? ...)` → `StopEmittingAndClear`. Hard clear, not a soft fade.

---

## 3. The interpolation factor `sub_1849F7980` (0x49F7980) — and the ease

`a2[6]` is **key+0x18 = the interpolation-type enum** (on `LiveTimelineKeyWithInterpolate`). The body:
- **type == 1 (Linear):** `t = (curFrame − leftKey.frame) / (rightKey.frame − leftKey.frame)`, clamped to [0,1] (lines: `v21 = (a3−a1[4]) / (a2[4]−a1[4])`; `if t<0 → 0; if t>1 → 1`). `a1[4]`/`a2[4]` = key+0x10 = frame.
- **type == 2 / 3 (eased):** routes through an easing table `sub_184A40B50(v13)` where `v13 = key+0x28` is the ease-type id; this is the game's **canned easing-curve evaluator**, NOT a hand-rolled smoothstep.
- **type == 0, or no right key, or out of conductor range → factor = 0** (holds left key).

**Critical:** this factor is only ever used to blend curKey↔nextKey *placement* values. There is **no `Mathf.SmoothStep`/ease-in applied to the emoji's screen position** — the emoji's visible motion is the prefab particle animation. UmaViewer's "ease-in interpolation looks wrong" symptom comes from UmaViewer *inventing* a `Vector3.Lerp(curKey.offset, nextKey.offset, t)` glide that the game never does (the game's keys hold the same offset, so the game shows zero glide).

---

## 4. WHERE UmaViewer DIVERGES (file `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\LiveEffectController.cs`)

UmaViewer replaced the authentic edge-triggered `info.isPlay` state machine with a **frame-distance heuristic** (`ClusterGapFrames=240`, `FadeTailFrames=120`) plus a **position glide** (`Vector3.Lerp` between keys). All three of your symptoms map directly to these inventions:

### Symptom (a) "lingers too long"
- **`FadeTailFrames = 120` (lines 37, 121-125)** keeps the GO alive for 2 s after the cluster, and `ClusterGapFrames = 240` means a non-play key within 240 frames does NOT stop it.
- Authentic: `Effect.Update` (0x498F0E0, line 676) stops **the frame `curKey.IsPlay` goes false** — i.e. as soon as the current key is a non-play (`CLEAR`-only) key. **No tail.**

### Symptom (b) "appears before it should"
- UmaViewer triggers a burst on **any** play key and re-parents/repositions on every frame the GO exists, and its "cluster" logic spawns as soon as it sees a play key in the lookahead. It also never honours the **bit-0 disabled-key** skip.
- Authentic: the effect is shown **only while `FindKeyCached(curFrame)` returns a key whose PLAY bit is set right now** — strictly the current key, never a look-ahead. And a key with `(flags & 1)` is skipped entirely.
- Also note the **owner default is 18 (World)**, not 19 — `LiveTimelineKeyEffectData()` ctor sets `owner = 18`. UmaViewer's ResolveOwner treats 19 as camera; fine, but the show timing must come from the current key only.

### Symptom (c) "ease-in interpolation looks wrong"
- UmaViewer (lines 96-107) does `Vector3.Lerp(curKey.offset, nextKey.offset, t)` with linear `t` for **position/angle/scale every frame** — a glide the game never performs for these emoji keys (their offsets are equal, so the game is a no-op snap). UmaViewer's glide makes the emoji visibly drift, which reads as a wrong ease.
- Authentic: position = current key's offset (snap), lerped to nextKey **only via the key's own interp-type enum** (1=linear, 2/3=canned ease table) and only for placement — and only if nextKey exists; otherwise raw snap to curKey (`LABEL_40`).

---

## 5. CONCRETE FIX (make UmaViewer's `Drive` mirror `Effect.Update`)

Replace the cluster/fade-tail/glide block with the authentic edge-triggered rule. Pseudocode for `LiveEffectController.Drive`:

```csharp
// 0. Honor the disabled-key bit (game: sub_180F4FCE0(key,1)).
if (((int)curKey.attribute & 1) != 0) { /* treat as no active key */ HideNow(inst); return; }

bool isPlay = ((int)curKey.attribute & FLAG_PLAY) != 0;     // 0x80000, current key ONLY

// 1. Edge-triggered play/stop, exactly like Effect.Update @0x498F0E0 line 676:
if (isPlay && !inst.isPlaying) {
    PlayBurst(inst, ...);          // Play once on the rising edge
    inst.isPlaying = true;
}
else if (!isPlay && inst.isPlaying) {
    // game: particleSystem.Stop(1,1) == StopEmittingAndClear, immediately. NO fade tail.
    bool clear = ((int)curKey.attribute & 0x100000) != 0;   // CLEAR bit
    foreach (var ps in inst.particles)
        ps.Stop(true, clear ? ParticleSystemStopBehavior.StopEmittingAndClear
                            : ParticleSystemStopBehavior.StopEmitting);
    inst.go.SetActive(false);
    inst.isPlaying = false;
}

// 2. Position EVERY frame = current key's offset (snap), with the game's interp ONLY between keys
//    of the SAME group when nextKey != null, using the key's own interp type — NOT a forced linear lerp.
Vector3 pos = curKey.offset, ang = curKey.offsetAngle, scl = SafeScale(curKey.offsetScale);
if (nextKey != null && curKey.interpolateType != 0) {     // 0 = hold/snap
    float t = ComputeFactor(curKey, nextKey, currentFrame); // 1=linear; 2/3=eased table; clamp[0,1]
    pos = Vector3.LerpUnclamped(curKey.offset,      nextKey.offset,      t);
    ang = Vector3.LerpUnclamped(curKey.offsetAngle, nextKey.offsetAngle, t);
    scl = Vector3.LerpUnclamped(SafeScale(curKey.offsetScale), SafeScale(nextKey.offsetScale), t);
}
// (For 1083 emoji curKey.offset==nextKey.offset, so this is a snap — matching the game's no-glide look.)
inst.go.transform.localPosition = pos;  // World owner: add a base offset if you seed one
inst.go.transform.localEulerAngles = ang;
inst.go.transform.localScale = scl;
```

Specifically, in the current file:
- **Delete** `ClusterGapFrames` (line 34) and `FadeTailFrames` (line 37) and the whole `clusterEnded` branch (lines 94-126) — fixes (a) lingering and (b) "shows up when it shouldn't".
- **Replace** `lastPlayedFrame != curKey.frame` retrigger (line 71) with an **edge** test `isPlay && !inst.isPlaying` so it doesn't re-fire across a cluster of play keys (the game re-plays only on the false→true transition of the PLAY bit).
- **Replace** the unconditional linear `Vector3.Lerp(...)` glide (lines 99-107) with the snap+`interpolateType`-gated blend above — fixes (c). The key's interp-type field is `curKey.interpolateType` (key+0x18 in the dump); `0` ⇒ hold/snap. Use `1` ⇒ linear, `2/3` ⇒ ease — but for 1083 the emoji keys hold the same offset, so the correct visible result is **a snap, no glide**.
- **Add** the `(attribute & 1)` disabled-key skip (the game's `sub_180F4FCE0(key,1)` at AlterUpdate_Effect line 106).
- Optionally feed `Play` a simulate offset = `currentTime − curKey.frame/60` (clamped ≥0) to match `Effect.Play`'s seeded elapsed-time (`AlterUpdate_Effect` lines 247-250), so scrubbing into a burst doesn't pop from t=0. `ParticleSystem.Simulate(elapsed, true, true)` then `Play()`.

### Summary of the authentic algorithm in one line
**An effect is emitting iff the timeline's *current* key (FindKeyCached(curFrame), bit-0 not set) has the PLAY bit 0x80000; it Plays on the rising edge of that bit and `Stop(StopEmittingAndClear)`s on the falling edge — no cluster, no fade tail. Its transform each frame is the current key's offset/angle/scale, blended toward the next key only by the key's own `interpolateType` (1=linear, 2/3=canned ease table, 0=hold), and the elapsed-since-key time seeds the particle Simulate. The emoji "float" is the prefab's particle animation, not a key-to-key position lerp.**

Key files: authentic `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\Common\Effect__tdi26363.cs` (+ the Hex-Rays at RVAs above) and `...\LiveTimeline\LiveTimelineKeyEffectData.cs`; the broken port is `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\LiveEffectController.cs` (lines 34-37, 71, 94-126) fed by `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineControl.cs` `AlterUpdate_Effect` (line 2335).
