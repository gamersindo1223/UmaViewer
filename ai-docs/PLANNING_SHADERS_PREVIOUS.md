# PREVIOUS PLANNING — Live post/shader pipeline (HDR bloom) — song 1083 / live10129

Status: **COMPLETE** (the bloom/post pipeline is the decoded reconstruction; superseded only by the 2026-06-24
composite revert noted below). Full provenance lives in `CLAUDE.md`. This file is the high-level index of that work.

## Goal
Make the live's post-processing (esp. the glow/bloom) reproduce the game's
`Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich` (the Diffusion+Bloom path of `DofDiffusionBloomOverlay`) 1:1,
decode-first (DXBC disassembly + the 1083 `.cutt` track), not eyeballed.

## What was built
- **Two-layer bloom** (`LiveBloom.shader` + `LiveBloomRenderFeature.cs`, registered on the URP renderer asset,
  live-scoped — enabled in `Director.SetupLivePostProcessing`, disabled in `ExitLive`):
  - **BLOOM** (tight, threshold 0.79–0.85, intensity 10, blur 3–4) + **DIFFUSION** (wide soft "Orton" glow, low
    threshold 0.10–0.20 → catches midtones/skin). The game's **exact 9-tap kernel** (`0.204164 / 0.180174 /
    0.123832 / 0.066282 / 0.027631`, DXBC programs 1&2).
  - Driver `AlterUpdate_PostEffectBloomDiffusion` forwards the full per-key bloom+diffusion params from the 1083
    track (23 keys) to `LiveBloomRenderFeature.SetParams`. Fallback: `StreamingAssets/live_bloom_config.json`.
- **Composite — FINAL (2026-06-24): the DECODED BOUNDED composite** `c = max(scene, screen(min(scene,1)²,
  saturate(glow)))` (DXBC program 3), HDR-reconciled (gate uses LDR-clamped scene so it can't wash midtones; the
  `max` preserves genuine HDR source pops). This **superseded** an earlier additive `scene+glow` experiment that
  popped HDR sources but **washed close-ups** (the emoji-gag blowout). History of the composite:
  `ScreenB(scene,saturate(glow))` (crushed HDR → no pop) → additive `scene+glow` (pop but washes) → **bounded max()
  (pops AND can't wash — authentic).**
- **Tonemap**: URP **Neutral** (A/B'd vs ACES — ACES darkened/crushed/over-saturated, away from the official).
  Base grade NEUTRALIZED (the game disables Exposure/ToneCurve/ColorCorrection).
- **HDR source emission** (`BlinkLightController`): `LedEmissionGain 4` (LED sprites → `_BlinkLightColor` HDR),
  `BulbSteadyGlow 1.3` (globe/wash bodies → `_AddColor` HDR) so sources pop through the tonemap.

## Reconstruction knobs (documented, frame-calibrated — see CLAUDE.md tables)
`BloomScale 0.09` / `DiffScale 0.04` (glow magnitude), `BloomHdrFloor 1.0` (gate the tight bloom to HDR sources),
`IntensityScale 1.0`, `Iterations 2`. All calibrated to `D:/ppap/frames` at 1080p.

## Calibration methodology (the pitfalls that corrupt in-engine A/B — learned the hard way)
1. Capture into an **HDR float RT (ARGBHalf)**, never ARGB32 (ARGB32 disables the HDR pipeline → false hi=0).
2. Freeze with **`Time.timeScale=0`**, not `Director._syncTime=false` (which drifts the frame). **ALWAYS restore
   `timeScale=1` after** — a stale 0 also freezes the live-scene-transition animation and wedges the loader (see the
   current-planning loader fix).
3. Project is **Gamma** colorspace → the raw float capture IS display-space; compare directly to the official sRGB PNGs.
4. `hi`/`shadow` are resolution-dependent (the bloom blur is in /4-RT-texel units) → always measure at **1080p**.
5. Official `frame_N ≈ _currentFrame N-24`, but the +24 only lines up at SLOW sections; fast cuts drift.

## Also ported in this arc (channels, not bloom — all in CLAUDE.md)
DOF (focus-on-lead), RadialBlur, TiltShift, PostFilm layers 2&3, GlobalFog (+ depth pass), HandShakeCamera, Fade,
Spotlight3d beams, UVScrollLight, BlinkLight de-phasing, Cyalume crowd colour, MultiCamera split-screen composite,
animationList (daruma toss), effect lifecycle (emoji/confetti).
