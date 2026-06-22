# not_working.md — UmaViewer live10129 / song 1083: still-broken / incomplete

Living list of what is NOT working, deferred, or pending verification, as of 2026-06-20. Companion to
`CLAUDE.md` (which records what WAS fixed + provenance). Severity: 🔴 broken/wrong · 🟡 incomplete/unverified ·
⚪ deferred (missing content or out of scope).

## 🔴 Active bugs (reported, not yet fixed)
- **"Shaders WRONG most of the time" — DIAGNOSED 2026-06-20 (frame-compare vs `D:/ppap/frames`): it's UNDER-BLOOM /
  dim atmosphere, NOT shaders or camera.** A 10-frame compare (UmaViewer F ↔ official frame_(F+24)) settled it:
  (1) the camera CUT MATCHES (e.g. uma_600 ↔ frame_624 is the same taiko-platform wide shot; offset is fine — the
  workflow's "camera desync" was overstated framing-drift). (2) The real, consistent gap is **UmaViewer reads
  notably DIMMER / less-saturated; the festival lights (lanterns, LED edge-rail, city skyline, beams) don't GLOW /
  POP like the official.** That's the "wrong most frames, nailed sometimes" — when a cut lands on a tight subject
  it looks fine; on wides the missing glow reads as dark/flat. (3) DIRECTIONAL: wides under-bloom, the rare flat
  close-ups (f3000) over-bloom — so a global intensity bump can't fix both; the likely lever is the bloom
  bright-pass THRESHOLD (so dimmer festival lights also bloom) + iterations(spread), tested carefully against both.
  `IntensityScale 0.35` (set earlier to tame close-up wash) is a suspect — it over-dimmed the wides. Bloom
  iter5/IS0.55 test helped modestly but did NOT close the gap → it's broader than one knob (threshold + emission +
  grade). NEEDS a careful bloom/grade tuning pass (avoid eyeballing exposure — re-check the grade neutralization).
- **Spotlight3d beams + the "white line" STILL not showing (user-reported 2026-06-20).** After the billboard+
  z-roll fix the spotlight beams are authored warm/low-power/t≈21.7–41.7s so they read faint; the user still
  doesn't see them (nor the white focus-line / syuchusen stripe). Both are additive + subtle and the user isn't
  seeing them in real play — needs the frame compare to confirm whether they render at all at their windows, and
  likely a visibility boost (`Spotlight3dIntensity` for the beams; a scale/closer-z for the syuchusen). See the
  spotlight3d + syuchusen entries below.
- **`paper_lantern_a` blink — VERIFIED FUNCTIONALLY CORRECT 2026-06-20 (not a logic bug); the look-difference is
  the under-bloom above.** In-engine: the authored `blinkLightList` palette for `paper_lantern_a` ALTERNATES per
  key between warm-uniform (k0/1/3-6/11 etc.) and RAINBOW (k2@f517, k7@f3364, k10@f5213, k12@f6867 = orange/blue/
  green/pink). At a warm key (f3000) the globes are authentically warm+white — so the "same colour" the user saw
  is REAL authored data, not a bug. At a rainbow key (f600) the rainbow palette DOES reach the controller
  (`_color0Array` = orange/blue/pink/green) AND `_currentColorArray` carries varied per-container colours (pink/
  green/white at staggered powers) — the 10 containers de-phase correctly (`waitTime 0.40×index`). So the colours
  are computed right; they just don't POP because they're applied via additive `_AddColor` over the warm lantern
  base and then under-bloomed (see the atmosphere item above). **Do NOT invent per-lantern colours (no-hardcode).**
  The residual gap folds into the bloom/atmosphere fix; a possible legit lever is whether `_AddColor` is the right
  property vs a tint that lets the hue dominate the warm base — verify against the decoded globe shader first.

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
- **Multicam split-screen — BUILT + ON (2026-06-22); face-in-wedge the one open item.** The faithful
  `MultiCameraComposite` (RT-per-inset + rolled fan-wedge mask + AA divider) IS ported & registered, driven by
  the binary-exact `BuildMultiCameraTransform`; insets render char-on-`BgColor`. The sub-cams are char-relative
  FACE-CAMS locked on `Place12`/`Place13` (real Head bone, centred), the authored camera **roll** is re-applied
  after `LookAt` (was dropped → upright), and the framing distance is **dynamic** (no hardcode:
  `(|Face−Waist|/2)/tan(fov/2)`). Main camera untouched. ✅ those are done & verified.
  🔴 **OPEN: the FACE only fills ONE of the two wedges.** The wedges are in OPPOSITE corners; the composite
  samples `suv = screenUV + maskOffset` and the wedge fans from its apex (= RT centre = the lookat face), so the
  wedge BODY shows the char AWAY from the face (ears / torso). Measured `_Transform` @t36: inset0 `(-0.23,0,0.07,
  0.14)`, inset1 `(0.23,0,-0.41,0.14)`. Fix = offset the char in each RT toward the wedge body (bisector
  `≈(sin(z·2π),cos(z·2π))`) as a **post-roll** world lookat offset (what the decoded `lookAtKey.position` does, in
  game-coords too large here). Full recipe + captures (`_mccap/r3_t36|tight22|facelow|facetight.png`) in CLAUDE.md
  §"MultiCamera split-screen — IMPLEMENTED" + the plan `STATUS/HANDOFF (2026-06-22)`.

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
