# Gacha-scene rebuild — Step 1 in-engine asset enumeration (2026-06-27, play mode, AbList=353,663)

## Environment (single set `gacha_chara00`)
- `3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_corridor00`  — INTRO corridor (red doors; materials incl.
  `mtl_..._corridor00_door00_ssr` ⇒ the doors have Normal + SSR variants = decoded `GachaRarityType_CorridorDoorFlag {Normal,SSR}`)
- `…/pfb_env_gacha_chara00_gate00_{normal|sr|ssr}`  — the REVEAL gate (silver/gold/rainbow; the "Long-Shot Star" themed gate)
- `…/pfb_env_gacha_chara00_base00`  — grass/ground base
- `…/pfb_env_gacha_chara00_cloud00`  — sky/clouds
- (support-card gacha env also present: `gacha_support_card00/*` — NOT used for the chara summon)
- **There is NO separate "race starting gate" env** — the `gate00_{rarity}` IS the themed gate. One env set covers
  corridor + gate + grass + sky.

## Motions `3d/motion/gacha/{body|camera|facial|position|bg|prop}/type{N}/...` (126)
- **INTRO / start**: `body type00 chr_start_001_01` (len 3.33s) + `chr_start_002_01`; matching `_cam`, `_face(/_driven)`,
  `_pos`, and **`bg/...chr_start_001_01_bg`** (drives the bg/doors). `chr_start_002` also has a `prop`.
- **GATE approach cameras** (type00): `chr_gate_001_00_cam / _01_cam / _02_cam / _02b_cam`; **single** pull
  `chr_gate_single_001_01_cam / _02_cam`; **multi (5/10)** `chr_gate_5ren_001_01_cam / _02_cam`; `chr_gate_more_001_cam`.
- **EMERGE (run/step out)**: `body chr_gate_out1_001` (len 1.13s) + `chr_gate_out2_001` + `chr_gate_sudachi01` +
  `chr_gate_more_001`; each with `_cam`, `_pos`, `_face`.
- **REVEAL pose**: `body type00 chr_get_ssr1_001_01` (SSR) ; `body type01..07 chr_get_r_sr_001_01` (R/SR per personality)
  + matching `_cam` (the r_sr cam is shared `type00`), `_face`, `_pos`.
- **RESULT camera**: `camera type00 chr_result_001_01_cam`.
- **10-PULL positions**: `position type00 chr_gate_001_pos00 … pos09` (10 stall positions) — the 10-pull layout.
- spt_* cameras + prop motions = the SUPPORT-card gacha (separate).
- NOTE: `AnimationUtility.GetCurveBindings` returns 0 on these (compressed/streamed clips) — inspect by PLAYING, not by
  binding scan. They drive fine via the proven `UmaContainerCharacter.LoadAnimation` path.

## Effects / audio
- `3d/effect/gacha/pfb_eff_gacha_{002..048}` (38 prefabs) — gate-burst / sparkle set (rarity→id is encrypted master data).
- Gacha voice: `lipsync/system/{charaId}/snd_voi_gacha_{...}` (790) ; SFX `sound/s/snd_sfx_gacha_*`.

## The CORRIDOR-WALK GUIDE (Class Rep) — it's a baked MOVIE, not 3D
- **0 mob/guide models** in the asset set (`3d/chara` categories = body/head/mini/common/prop/… only; `Characters` =
  169, all uma, 0 mob). No gacha walk/corridor/door 3D motion.
- **51 gacha intro MOVIES**: `movie/m/gacha/{bannerId}/gacha_{id}_1.usm` ⇒ the corridor + Class-Rep + doors-open + rush
  intro is a **pre-rendered USM (CRI Sofdec) movie**, per banner.
- **UmaViewer has NO USM/CriMana/VideoPlayer playback** (codebase only has the `movie` asset-type enum + PostFilm
  `movieResId` field names — no decoder). So the literal Class-Rep corridor movie is NOT playable.
- **0 gacha `.cutt`** (`cutt/*gacha` empty) — confirms the gacha reveal has no dedicated timeline; it composes from the
  3D motions above (+ reuses skill cut-ins for SSR).

## Decision (intro approach — approved fallback)
- **Intro = 3D corridor dolly**: spawn `corridor00`, dolly the camera down the hall toward `door00`, open the door leaves
  (Normal vs SSR material), light burst, motion-blur rush → gate. Optionally drive the game's own `chr_start_001_01`
  sequence (its `_cam`/`_bg`) on the lead char if it reads as a corridor approach (verify by playing in Step 4); else the
  dolly carries the corridor beat. The Class-Rep WALKER is only in the baked USM → omitted (documented; no model exists).
- **Gate + reveal = fully 3D-faithful using the game's own cameras**: KEY UNLOCK of doing this as a real scene — place
  the char at the gacha-scene gate via the `_pos` clip (honor it now, don't suppress) so the baked `_cam` clips
  (`chr_gate_*`, `chr_gate_out*`, `chr_get_*`, `chr_result_*`) frame correctly (the prior origin-anchor hack was only
  needed because the char was at origin with no scene). 1-pull = single cams; 10-pull = pos00..09 + 5ren cams.

## UI / flash (result card)
- An2U flash cards exist (`uianimation/flash/gacha/pf_fl_gacha_chara_name0{0,1,2}_00`, `_chara_comment00`, `_icon_new00`)
  — runtime still DEFERRED (data layer ported). Keep the Unity-overlay nameplate/result stand-in.
