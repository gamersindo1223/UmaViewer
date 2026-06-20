# not_working.md — UmaViewer live10129 / song 1083: still-broken / incomplete

Living list of what is NOT working, deferred, or pending verification, as of 2026-06-20. Companion to
`CLAUDE.md` (which records what WAS fixed + provenance). Severity: 🔴 broken/wrong · 🟡 incomplete/unverified ·
⚪ deferred (missing content or out of scope).

## 🔴 Active bugs (reported, not yet fixed)
- **Shaders / overall render WRONG most of the time, but NAILED 100% in some frames (user-reported 2026-06-20).**
  The look is inconsistent frame-to-frame: a minority of frames match the game perfectly, most don't. Strongly
  suggests a FRAME-DEPENDENT cause (post-FX state per camera cut, a grade/bloom/fog that's right only at certain
  keys, or playback glitches) rather than a static shader bug — the compiled stage/chara shaders themselves load
  fine (0 fallbacks). **Diagnose via the frame-by-frame compare vs `D:/ppap/frames`** (find which frames are
  "nailed" vs "wrong" and what differs — grade? bloom? a missing element?). UNDIAGNOSED until that runs.
- **Spotlight3d beams + the "white line" STILL not showing (user-reported 2026-06-20).** After the billboard+
  z-roll fix the spotlight beams are authored warm/low-power/t≈21.7–41.7s so they read faint; the user still
  doesn't see them (nor the white focus-line / syuchusen stripe). Both are additive + subtle and the user isn't
  seeing them in real play — needs the frame compare to confirm whether they render at all at their windows, and
  likely a visibility boost (`Spotlight3dIntensity` for the beams; a scale/closer-z for the syuchusen). See the
  spotlight3d + syuchusen entries below.
- **`paper_lantern_a_*_*` blink in sync + same colour (sometimes).** The paper-lantern globes light up at the
  same time and share a colour intermittently, instead of twinkling independently with per-light colour
  variance. Earlier fixes (`LightContainer` Ascend/Descend stagger = `waitTime × index`; R2 `_AddColor` route
  for the Default-shader globes) did NOT fully resolve it for `paper_lantern_a`. Hypotheses to check in-engine:
  (a) paper_lantern_a is a separate blink group whose `waitTime`/`intervalTime` give no stagger; (b) the
  per-light HSV jitter (`RandomRatioTable` H/S/V ratios) isn't reaching the `_AddColor` globes, so colour is
  uniform; (c) the container count/index mapping collapses the stagger. NEEDS live + frame compare vs the game.

## 🟡 Built but PENDING in-engine verification / tuning (need a live replay)
- **Depth fog (`GlobalFogRenderFeature`)** — compiles + registered; the dark-distance look + `Density`/
  `MaxFactor`/`FogDepthDim` tuning is unverified on a running live.
- **RadialBlur / TiltShift / PostFilm 2&3** — channels deserialize (14 / 8 / 92 / 78 confirmed) and the blur
  scales were retuned once (RadialBlur 0.006, TiltShift 0.0005), but the full A/B grade check (PostFilm
  3-layer not over-darkening; blurs subtle) on a running song is pending.
- **Spotlight3d beams** — now render as diagonal crossing beams (billboard + z-roll fix), but the authentic
  data is warm + low-power + only t≈21.7–41.7s, so they're SUBTLE — not the bright purple of the reference.
  `Spotlight3dIntensity` (1.0 = authentic) can boost them (non-authentic). Confirm look on replay.
- **Syuchusen focus-lines (stripes/light-lines)** — `eff_live_son1083_syuchusen_01` spawns + emits (40
  stretched particles) during its windows, but reads faint (additive; small Circle ring radius 4 at the
  authored z≈14–52). Particles don't render in static editor captures, so on-screen size is UNVERIFIED —
  needs real play. May need a scale boost for the camera-owned line effect.

## 🔴/🟡 Known-missing visuals (root cause identified, fix not done)
- **Gag-backdrop diagonal STRIPES** — in the "音がでない" close-up the game shows faint diagonal hatch
  stripes; UmaViewer doesn't. The syuchusen is the leading candidate but is faint/uncertain. Unresolved —
  needs in-engine identification of the exact mesh/effect.
- **Multicam split-screen** — GATED OFF (`_enableMultiCameraSplit = false`). The cameras aim correctly, but
  the insets are rolled MASK shapes (`maskType`/`maskRoll` ±14.7/±24/±148.8), not rects, so a plain viewport
  frames the wrong region. The faithful fix = port `MultiCameraComposite` (render each cam to an RT + a rolled
  wedge-mask composite shader + AA divider line). The decoded bodies to pull: `set_TransformParameter`
  (RVA 0x49A71C0) + `AfterRenderingCallback` (0x49A6440) + the `MultiCameraComposite.dxasm` (analysed:
  vertex shader rotates centred UV by `(z±w)·2π` → two half-plane lines = the wedge). NOT built.

## ⚪ Deferred — missing content (not authored / no geometry loaded)
- **Green diagonal wing-beams** — confirmed by the beam-light workflow: NOT authored as any beam channel
  (laser/wash/lightShafts/volumeLight all empty/inert) and NO green-beam geometry ships in the live10129
  bundle. Reproducing = authoring new geometry + an invented green track (all eyeballed). Deferred.
- **Volumetric wash-light beams** — no `StageBeamLight`/`Laser`/wash renderer instantiated for live10129.
- **Floor spotlight-pool + centre logo** — needs the monitor/projector subsystem (`monitorControlList` +
  `CustomProjector`/`ProjectorManager`/`ProjectorRenderPass`). Large port, deferred.
- **"Tracen Ondo" title card** (`titleKeys`, 2 keys) — unported 2D HUD (no decoded body).
- **Costume** — official wears the festival yukata; UmaViewer renders the user-selected outfit. OUT OF SCOPE
  (UmaViewer lets the user pick the character + costume).

## ⚪ Pre-existing (not from this work) — playback-only, reset on timeline scrub
- **Giant character model** on play-from-start — CySpring dynamic-bone physics explosion (1092 spring
  components); settles / corrects when scrubbing the timeline.
- **Wrong face** at some frames — facial-animation desync on continuous playback; correct when scrubbed.

## 🔧 Hardcoded / eyeballed values to revisit (the "deal with it later" list)
The compiled game shaders (DXBC) hide the exact scales, so these are reconstruction/taste, not decoded:
| value | file | note |
|---|---|---|
| `PowerScale 0.006` | RadialBlurRenderFeature | authored power → UV smear |
| `OffsetScale 0.05` / `AreaScale 0.03` / `BlurScale 0.0005` / `Transition 0.30` | TiltShiftRenderFeature | unit mappings |
| `PostFilmColorStrength 0.5` | Director | 3-layer multiply strength |
| `FogDepthDim 0.18` / `MaxFactor 0.85` | Director / GlobalFogRenderFeature | fog haze darkness / clamp |
| `TransitionStarTint (0.30,0.33,0.42)` | StageController | gag-star colour (eyeballed) |
| `Spotlight3dIntensity 1.0` | StageController | beam boost knob (1.0 = authentic) |
| `RB_TAPS 16` / `kDisc[12]` / disc + falloff weights | RadialBlur/TiltShift shaders | gather reconstruction |
The proper fix: read the compiled shaders' `cbuffer` layouts (`_assets/shaders_disasm/*.dxasm.txt`) and back
out the real scales.
