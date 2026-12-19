# POST-SHADER FIDELITY — PROGRESS (live10129 / song 1083)

_Last updated: 2026-06-23. Scope: the live post-processing shaders (bloom/diffusion/DOF/grade) and the
effort to use the game's REAL post shaders instead of hand reconstructions._

---

## PART A — BLOOM/DIFFUSION RECONSTRUCTION ✅ DONE + FRAME-VALIDATED

The original task ("fix the shaders to match the game 1:1; symptoms = character skin/toon + overall
color") is **complete and verified against `D:/ppap/frames`**.

### Root cause that was fixed
The game's live glow (`Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich`) runs **TWO** blurred layers — a
tight **BLOOM** (threshold 0.79-0.85, intensity 10, blur 3-4) **plus** a wide soft **DIFFUSION** glow (low
threshold 0.10-0.20 → catches midtones/skin, blur 1-5.1). UmaViewer had only the single bloom, so
characters read harder/flatter than the soft official frames. The old code also had the wrong blur kernel
and an `IntensityScale 0.35` over-bloom fudge.

### What was changed (all edits uncommitted, per the no-commit rule)
- **`Assets/Scripts/umamusume/Gallop/RenderPipeline/LiveBloom.shader`** — rewritten as the faithful
  two-layer pass:
  - Game's exact **9-tap Gaussian** (from DXBC programs 1&2): `center 0.204164 / ±1 0.180174 /
    ±2 0.123832 / ±3 0.066282 / ±4 0.027631` (was a wrong/tighter kernel).
  - **Bounded composite** `c = max(scene, screen(scene*scene, saturate(glow)))` where
    `glow = (bloomL*_Intensity + diffL*_DiffBright) * _GlowScale` — verified from DXBC program 3; the
    `scene²` pre-darken + `max()` gate cannot wash (the old additive `screen×intensity` blew out).
  - Diffusion colour operator (bright→saturation about luma 0.2125/0.7154/0.0721→contrast about 0.5);
    near-identity for 1083 but data-driven.
- **`LiveBloomRenderFeature.cs`** — second blur chain (diffusion layer), diffusion static params, removed
  the `IntensityScale 0.35` fudge (now 1.0). **`GlowScale = 0.06`** = the single reconstruction knob that
  maps the authentic glow magnitude onto our ~LDR scene (calibrated to the frames; documented).
- **`LiveTimelineControl.cs`** `AlterUpdate_PostEffectBloomDiffusion` — now forwards the diffusion fields
  (`diffusionThreshold/BlurSize/Bright/Saturation/Contrast`, `bloomDofWeight`) it previously DROPPED.
- **`StreamingAssets/live_bloom_config.json`** — fallback updated to 1083's authentic frame-0 key
  (0.85/10/3/Screen + diff 0.10/5.1). The animated track drives both layers from frame 0.
- **`CLAUDE.md`** — bloom section rewritten to reflect the two-layer reconstruction.

### Verified (in-engine A/B vs the official recording)
`washFrac ≈ 0`, no blowout; crisp opaque characters; soft skin; contained festival glow with bloom halos
on the lanterns. Matches official at: close-ups `frame_5174`/`frame_6881`, multicam `frame_4074`, wides
`frame_3972`/`frame_5338`. Captures in `Assets/Screenshots/` (`sh_*`, `final_cmp_a.png`,
`sh_glow_006.png`). Remaining visual gaps are NOT shader: costume/roster identity (yukata vs uniform), and
wide shots marginally brighter (base-scene/fog; the grade is authentically neutral — verified
`colorCorrectionDataLists.enable=0` all song except a 0.1s flash at f6330).

---

## PART B — REAL-SHADER "IMPORT ONCE FOR ALL" PORT ⏳ SCOPED + ~40% RECOVERED (NOT BUILT)

Goal: stop reconstructing each post shader; instead drive the game's REAL post shaders through a faithful
port of its pass orchestration. **Spike = GO**, but the full build is a multi-session RE effort and is
NOT finished. No external tooling needed — everything is in the dump.

### Confirmed (in-engine + dump)
1. **The real post shaders are ALREADY loaded** in `Builder.ShaderList` (`UmaViewerMain.cs:219` does
   `LoadAllAssets<Shader>()` on shader.bundle = all 496 incl. `PostDiffusionBloom_Rich`,
   `PostDiffusionDofBloom_Rich`, `PostDofBloom_Rich`, `FastBloom`, `RadialBlur`, `TiltShiftHdrLensBlur`,
   `ToneCurve`, `Exposure`, `ColorGrading`…). They are `isSupported`, keep their named passes
   (VERTICALGAUSS/HORIZONGAUSS/DIFFUSIONBLOOM/DOFAPPLYBG/…), and **render through a Blit (0 magenta)**.
2. **Their params are `$Globals` uniforms** (only `_MainTex`/`_DimmerColor` are Properties). Set them with
   `Shader.SetGlobalVector/Float("<name>", packed)`. `Material.HasProperty` does NOT see them;
   `ShaderData.Pass.CompileVariant` FAILS on bundle shaders (no source) — so runtime reflection is out.
3. **The uniform NAMES are fully recovered** — `Android/decoded/MaybeUseful/ShaderPropertyId.cs` =
   `enum Gallop.PropertyId` (529 entries; member name = the real `PropertyToID` string, value = the cached
   index the decompiled passes use). CONFIRMED by driving FastBloom's bright-pass: `_Parameter`(183) with
   `.z`=threshold → downsample avgLum 0.058 (thr0) → 0.0003 (thr0.5) → 0 (thr0.9).

### Diffusion recipe recovered (from `decoded_windows/_work/DofDiffusionBloomOverlayPass.bodies.txt`)
`OnRenderImageDiffusionFastBloom` (sub_184B96290) + `DiffusionFilterProcess` (sub_184B93D10) decompile
cleanly. The chain + recovered globals (idx → name via ShaderPropertyId.cs):
- `_PixelSize`(184), `_ColorParam`(185) = diffusion blur offsets (from DiffusionBlurSize × 0.5/halfRes).
- `_DepthPower`(186) = packed (DiffusionBright @+112, DiffusionSaturation @+120, DiffusionContrast @+124,
  DiffusionThreshold @+116) — the colour op.
- Blit **VERTICALGAUSS (pass 0)** then **HORIZONGAUSS (pass 1)** through `_diffusionBloomMaterial`
  (= `PostDiffusionBloom_Rich`) at half-res → the diffusion-blurred tex.
- `CreateBloomTexture` (sub_184B93BF0) builds the tight bloom tex via `_fastBloomMaterial` (FastBloom).
- Composite: bind `_ZCurve`(172)=diffusion tex, `_Parameter`(183)=bloom tex, `_DepthPower`(186)=colour op,
  `_PostFilmIsWithoutDepth`(225) toggle, then **`ScreenOverlayRender.Render`** (sub_184BC4D20) blits through
  `_diffusionBloomMaterial` **passes 2/3/5** (DIFFUSIONBLOOM + 2 overlay layers; overlays a4+160/+360/+560).

### Why it's NOT done (the blocker — refined after a continuation attempt)
Drove the full chain in-engine (scene→`_Bloom`, diffusion gauss→`_ZCurve`, FastBloom bloom→`_Parameter`,
`_DepthPower` color op) → still **constant flat 0.5** that ignores EVERY global + keyword. Confirmed the
mechanism IS per-name `$Globals` (`sub_1858772F0`=`CommandBuffer.SetGlobalVector`,
`sub_185876DC0`=`SetGlobalFloat`), and `ScreenOverlayRender` (sub_184BC4D20) is just a pass-2/3/5 blit
dispatcher (sets no color globals). **Root blocker:** pass 2's actual compiled program reads DIFFERENT
`cb0[N]` members than the PropertyId names I set (the 86 dxasm keyword-variant "programs" do NOT map 1:1 to
the 7 passes — the color-op math I read is not necessarily pass 2). Unblocking requires matching pass 2's
GpuProgramID (191448) → its exact dxasm program → its `cb0[N]` reads → the C# `SetGlobalVector(idx)` that
writes each slot (the cb-slot↔PropertyId mapping). This is methodical DXBC-program-level recovery, not quick
probing (which was tried and does not converge). Full detail + next steps in `POST_SHADER_HANDOFF.md`.

### ✅ RESOLVED 2026-06-23 (in-engine, supersedes the blocker above) — the grade slot is `_ColorParam`
The flat-0.5 was solved empirically without needing the GpuProgramID→dxasm recovery. Two corrections to the
"ignores EVERY global" attempt:
- **It set `_DepthPower`(186) for the color-op — `_DepthPower` is INERT for pass 2.** Sweeping it (bright,
  threshold, contrast) changed nothing. The composite grade is reached via **`_ColorParam`(185)**: `cp=ZERO`
  → flat 0.5; `cp=(0.3,0.3,1,0)` → a real graded scene (mean 0.21, lum range wide). `.x/.y`≈exposure,
  `.z`≈contrast, `.w`≈threshold. This is THE fix — the grade-collapse `o=contrast·(x−0.5)+0.5` only un-pins
  from 0.5 when `_ColorParam` is non-zero.
- **Scene must reach `t0` as `_MainTex`** (the `Graphics.Blit(scene, dst, mat, 2)` source) — NOT `_Bloom`.
  Bind diffusion→`_ZCurve`, bloom→`_Parameter`, then `_ColorParam`(grade), `_bloomDofWeight`,
  `_BloomIsScreenBlend`(1=Screen).
- **Pass 2 is NOT keyword-gated** (all 13 `MODE_*/BLEND_*` give identical output — they drive overlay passes
  3-6). Verified: pass 2 renders a correct toon-character bloom frame, 0 magenta
  (`Assets/Screenshots/postshader_proto_scene.png` vs `…_real.png`).
- Real shaders confirmed present in `UmaViewerBuilder.Instance.ShaderList` (496); `Shader.Find` can't see them.
**So Part B is UNBLOCKED.** Remaining = authentic per-frame `_ColorParam` values + kernel/RT tuning, then
codify to `LivePostImageEffectFeature.cs` (per `POST_SHADER_HANDOFF.md` Step 3). The grade-global being an
env/shared global is the one caveat for choosing real-shader vs the validated `LiveBloom` reconstruction.

**Faithful A/B + version drift (2026-06-23):** captured at one paused frame —
`Assets/Screenshots/postshader_ab_{scene,recon,real}.png`. The REAL pass-2 composite renders the full
festival scene + bloom, mean-matched to the `LiveBloom` reconstruction (0.34 vs 0.36); residual = slightly
higher black floor. **VERSION DRIFT confirmed:** UmaViewer loads the Android bundle, so the cb-slot↔global
mapping differs from the Windows decode — for UmaViewer's variant, **`_DepthPower`(186) AND `_ZCurve`(172)
are inert** (only `_ColorParam`=grade + `_Parameter`=bloom drive pass 2). The diffusion layer binds via an
unidentified global in this variant; pixel-exact parity needs UmaViewer's own program/cb recovery — OR keep
the `LiveBloom` reconstruction, which already does bloom+diffusion faithfully.

### Key facts / gotchas (carry forward)
- The live's bloom is UNTOUCHED by the spike experiments (those only blitted to scratch RTs) — the
  validated reconstruction is the live's working bloom and the per-pass FALLBACK.
- **Capturing a live frame in-editor:** render `CameraTimeline1` (NOT the parked `Camera`). When the editor
  is unfocused the timeline freezes at frame 0 (`Director._syncTime` waits on audio time); force
  `Director._syncTime = true` + `Application.runInBackground = true` to advance, then pause for a stable
  capture. Official `frame_N` ≈ live `_currentFrame = N − 24`.
- Shader-only edits survive a `refresh` (no domain reload); C# edits reload (~2 min, drops the live → must
  re-enter play mode; `DebugAutoLoadMusicId=1083` auto-loads). Use `mode=if_dirty` NOT `force` (a forced
  full reimport hangs the editor for ~10 min on this project).

### Artifacts
- `scratchpad/spike_realpostshaders.md` (session scratch) — the spike findings + recovered name table.
- `scratchpad/step0_bloom_groundtruth.md` — the DXBC bloom math/values.
- Memories: `umaviewer-shader-uniform-names`, `umaviewer-live-frame-capture`.
- Captures: `Assets/Screenshots/spike_*`, `sh_*`, `final_cmp_*`.

See `POST_SHADER_HANDOFF.md` for the concrete next-AI plan.
