# POST-SHADER HANDOFF — what the next AI should do

## ✅ STATUS 2026-06-23 — Step 1 RESOLVED + Step 2 PROVEN in-engine (read this first)
The blocker is solved and the real-shader bloom is **proven to render in-engine** (0 magenta, scene-driven —
captures `Assets/Screenshots/postshader_proto_scene.png` vs `…_real.png`). Recovery was verified two ways:
my own read of the decompiled bodies/DXBC, then a 5-agent adversarial-verify workflow. Key corrections to the
ORIGINAL premise below (it was partly wrong — keep reading but trust THIS block):

1. **`ScreenOverlayRender.Render` / `PostFilmBlit` (`sub_184BC4D20`) sets NO shader globals.** It is a pure
   pass-selecting blit chain (cmd-buffer twin of `ImageEffect/ScreenOverlay.cs::PostFilmBlit`). The static
   `UsePostFilm` gate (`*(*(qword_18709CF18+184)+6)`) is hard-set to 1 in the `.cctor` and **never cleared →
   reliably ON**. With 1083's overlays all disabled it falls through to `cmd.Blit(source→dest,
   _diffusionBloomMaterial, defaultPass = 2 = DIFFUSIONBLOOM)`. The "remaining globals" were never hidden here.
2. **`cb0[N]` register index ≠ PropertyId enum number** (the dxasm has no `$Globals` reflection names). The
   DIFFUSIONBLOOM composite (pass 2) math is: textures `t0`=scene, `t1`=bloom, `t2`=diffusion → bounded
   composite `max(sceneComposite, screen(scene², bloom)−thr)` → grade `o = contrast·(graded−0.5)+0.5`.
3. **THE GREY-0.5 ROOT CAUSE (confirmed in-engine): the composite's grade vector is zero/unset.** Algebra:
   grade=(0,…) → `o = 0·(x−0.5)+0.5 = 0.5` flat grey, regardless of scene/bloom.
4. **🔑 EMPIRICAL CORRECTION — the grade vector is driven by `_ColorParam` (PropertyId 185), NOT
   `_DepthPower` (186).** Verified in-engine: sweeping `_DepthPower` had **ZERO effect** on pass 2; setting
   `_ColorParam` to identity-ish un-flattens it to a real graded scene (`cp=ZERO`→grey 0.5; `cp=(0.3,0.3,1,0)`
   →scene mean 0.21). So whatever the static decode / `ShaderPropertyId.cs` implies about 185/186, **the port
   must drive the pass-2 composite grade through `_ColorParam`** (`.x/.y`≈exposure, `.z`≈contrast,
   `.w`≈threshold). `_DepthPower` is inert for pass 2.
5. **Pass 2 is NOT keyword-gated** — all 13 `MODE_*/BLEND_*/COLOR_ONLY` local keywords give identical output;
   those keywords belong to the OVERLAY passes (3–6), unused by 1083.
6. **Resolutions/passes confirmed in-engine:** `Builder.ShaderList` (496 shaders, via
   `UmaViewerBuilder.Instance.ShaderList` — `Shader.Find` does NOT see them) holds
   `Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich` (passes 0 VERTICALGAUSS, 1 HORIZONGAUSS, **2
   DIFFUSIONBLOOM composite**, 3-6 overlays) and `Gallop/ImageEffects/FastBloom` (0 Bloom, 1 DownSample, 2
   BlurVertical, 3 BlurHorizontal, 4 DownSampleMask). Diffusion gauss + FastBloom downsample = **/4** (decoded).

**Proven recipe (next instance codifies this):** diffusion blur `scene →[PDB pass0 VERTICALGAUSS]→ temp(/4)
→[pass1 HORIZONGAUSS]→ diffTex` (set `_PixelSize`); bloom `scene →[FastBloom pass1 DownSample]→[pass2
BlurVertical]→[pass3 BlurHorizontal]→ bloomTex`; composite `SetGlobalTexture(_ZCurve,diffTex)` +
`SetGlobalTexture(_Parameter,bloomTex)` + **`SetGlobalVector(_ColorParam, gradeVector)`** + `_bloomDofWeight`,
`_BloomIsScreenBlend` (1=Screen for 1083) → `Blit(scene,dst, PDB, pass 2)`. **Still TODO (next instance):**
the authentic per-frame `_ColorParam` grade values (the in-engine sweep used placeholders), the exact 9-tap
kernel offset packing, HDR RT formats, then codify to C# (Step 3 below) + A/B vs `D:/ppap/frames`.

**FAITHFUL A/B achieved (placeholder grade).** Captured at one paused frame: `postshader_ab_scene.png` (raw),
`postshader_ab_recon.png` (the validated `LiveBloom` bar), `postshader_ab_real.png` (REAL pass-2 composite).
The real composite renders the full festival scene (lanterns/confetti/character + bloom), mean-matched to the
reconstruction (0.34 vs 0.36). Placeholder settings that produced it: FastBloom bright threshold ≈0.92,
`_ColorParam ≈ (0.72, 0.72, 1.05, 0.20)` (exposure.xy / contrast.z / threshold.w), additive blend,
`_bloomDofWeight ≈ 0.25`. Residual gap vs recon: a slightly higher black floor (~0.21 vs 0.04) — pixel-exact
match needs the authentic per-frame values + the version-drift mapping below.

**⚠️ VERSION DRIFT (critical for the next instance):** UmaViewer loads the ANDROID shader bundle; the decode
is from the WINDOWS binary, and the compiled `cb0` slot↔global mapping DIFFERS. Verified in-engine: for
UmaViewer's `PostDiffusionBloom_Rich` pass 2, **`_DepthPower`(186) is inert AND `_ZCurve`(172) is inert**
(blacking the diffusion tex changed nothing). Only **`_ColorParam`(185) = grade** and **`_Parameter`(183) =
bloom tex** are confirmed live drivers. So the diffusion layer binds via some OTHER global in this variant
(unidentified) — the next instance should either (a) recover UmaViewer's bundle variant's exact program/cb
mapping, or (b) accept that the `LiveBloom` reconstruction already does the two-layer (bloom+diffusion) job
faithfully and is the safer path.

> ⚠️ Caveat the next instance MUST weigh: the pass-2 grade global (`_ColorParam`) is, in the game, an
> env/per-frame-driven global shared with other shaders. Driving the real shader means overriding it each
> frame; if that conflicts with other consumers, the **validated `LiveBloom` reconstruction stays the safer
> path** (this is partly why it exists). Decide reconstruction-vs-real-shader per the codify step.

---
_Original handoff below (Step-1 premise partly superseded by the block above — the diagnosis was right that
the composite needs more globals, but they are env grade globals reached via `_ColorParam`, not overlay
globals inside `sub_184BC4D20`)._

_Read `POST_SHADER_PROGRESS.md` first. This file = the concrete plan to FINISH the real-shader post
pipeline port. The bloom RECONSTRUCTION is already done + frame-validated; do NOT regress it — it is the
working live bloom and the per-pass fallback._

## Mission
Replace the hand reconstructions (LiveBloom / RadialBlur / TiltShift / GlobalFog) with a faithful port of
the game's `PostImageEffectFeature` that drives the **real** game post shaders (already loaded in
`Builder.ShaderList`) through their decompiled pass chains, driven by the timeline params UmaViewer already
deserializes. The spike proved this works; the names are recovered; the blocker is recovering the rest of
the composite globals and building it. **No downloads needed — everything is in the dump.**

## The method that WORKS (proven)
1. Resolve a real shader from `Builder.ShaderList` by name (e.g. `Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich`).
   `new Material(shader)`. Pass index = `material.GetPassName(i)` (names are intact:
   VERTICALGAUSS/HORIZONGAUSS/DIFFUSIONBLOOM/…).
2. Set the shader's params as GLOBALS: `Shader.SetGlobalVector/Float/Texture(Shader.PropertyToID("<name>"), v)`.
   The `<name>` comes from `Android/decoded/MaybeUseful/ShaderPropertyId.cs` (index→name; the decompiled
   passes call `GetPropertyId(idx)` = `sub_1845D9A90(idx)`).
3. `Graphics.Blit(src, dst, material, passIndex)` (or `cmd.Blit`) — chain through the passes.
4. PROTOTYPE EVERYTHING IN-ENGINE VIA Unity MCP `execute_code` FIRST (no domain reload, fast iteration,
   blits to scratch RTs — does not touch the live). Only codify to C# once the chain produces a correct
   result. Then one domain reload to integrate.

## FINDINGS FROM THE CONTINUATION ATTEMPT (2026-06-23 — read this first)
Tried to drive `PostDiffusionBloom_Rich` pass 2 (DIFFUSIONBLOOM) end-to-end in-engine. Result: **constant
flat 0.5** that does NOT respond to ANY global I set (`_DepthPower`, `_Bloom`, `_ZCurve`, `_Parameter`,
keywords). New facts established:
- **Mechanism = per-name `$Globals` (confirmed by decompiling the helpers):** `sub_1858772F0` =
  `CommandBuffer.SetGlobalVector_Injected`, `sub_185876DC0` = `CommandBuffer.SetGlobalFloat`,
  `sub_1858770F0` = SetGlobalTexture. So `Shader.SetGlobalVector("<name>", v)` IS the right way (and it
  DEMONSTRABLY drives `FastBloom` via `_Parameter` — threshold test passed). NOT a bound constant buffer.
- **`ScreenOverlayRender.Render` (sub_184BC4D20) sets NO color globals** — it's just a dispatcher that blits
  through the material at pass `a10`/`a11`/`a12` (= 2/3/5) and optionally renders the 3 overlay layers
  (`sub_184BC3AC0`) when each is enabled (`sub_184BBE9C0` = overlay.IsEnable). For 1083 the overlays are
  mostly off, so it's a straight pass-2 blit.
- **Complete composite global set** (from Windows `OnRenderImageDiffusionFastBloom` sub_184B96290, idx→name
  via ShaderPropertyId.cs): `_CurveParams`(179,float), `_PixelSize`(184,vec), `_ColorParam`(185,vec; blur),
  `_DepthPower`(186,vec; bright/sat/contrast/thr), `_Parameter`(183,tex; bloom), `_ZCurve`(172,tex;
  diffusion), `_PostFilmIsWithoutDepth`(225,float), + `_Bloom`(182,tex; the SCENE, set in Execute).
- **THE REMAINING BLOCKER (precise):** even with all of the above, pass 2 outputs constant 0.5 and ignores
  `_DepthPower` → **pass 2's actual compiled program reads DIFFERENT cb members than these names.** The
  86 dxasm "programs" are keyword variants and do NOT line up 1:1 with the 7 passes; "program 3" (the
  color-op math I read earlier) is NOT necessarily pass 2. **NEXT STEP MUST BE:** identify pass 2's exact
  GpuProgramID (191448 per the .shaderlab) → its specific dxasm program → read its `cb0[N]` reads → trace
  which C# `SetGlobalVector(idx)` writes each `cb0[N]` (the cb-slot↔PropertyId mapping). Only then will the
  composite respond. This is methodical DXBC-program-level work, NOT quick probing (quick probing was tried
  and does not converge — do not repeat it).
- Captures of the failed attempts: `Assets/Screenshots/spike_real_diffusion.png`, `spike_real_v2.png`,
  `spike_real_all1.png` (all flat grey 0.5).

## Step 1 — Recover the REMAINING globals (the blocker)
Partial drive of DIFFUSIONBLOOM still outputs grey because the composite reads globals not yet mapped.
Read these decompiled bodies (Windows RVAs; IDA has `GameAssembly_rebased_fresh.dll.i64` loaded — session
`46ce6b10`) in `decoded_windows/_work/DofDiffusionBloomOverlayPass.bodies.txt`, and map every
`sub_1845D9A90(idx)` → name via `ShaderPropertyId.cs`, every `sub_1858772F0/770F0` = SetGlobalVector/Texture,
`sub_185873DD0(cmd,&src,&dst,mat,pass)` = Blit, `sub_184BC4D20` = `ScreenOverlayRender.Render`:
- `OnRenderImageDiffusionFastBloom` (sub_184B96290) — the orchestrator (already mostly recovered; see PROGRESS).
- `DiffusionFilterProcess` (sub_184B93D10) — `_ColorParam`(185)=blur, `_DepthPower`(186)=(bright,sat,contrast,thr). DONE.
- **`ScreenOverlayRender.Render`** (sub_184BC4D20) — NOT yet read. This is the composite + overlays; it sets
  the remaining globals (the DXBC composite reads `cb0[139]`/`cb0[163]`/`cb0[164]`/`cb0[5]`). Decompile it
  in IDA (`decompile` at the function) and extract its `SetGlobal` calls + pass indices (2/3/5). The
  `ScreenOverlay` type is in `decoded_windows/ImageEffect/ScreenOverlay.cs`.
- Cross-check the packed-vector LAYOUTS against the DXBC: `_assets/shaders_disasm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.dxasm.txt`
  (program 3 = the DIFFUSIONBLOOM composite math: luma 0.2125/0.7154/0.0721, bright/sat/contrast about 0.5,
  screen blend, threshold). The cb0[N] index in the DXBC corresponds to a named global — match by which
  param feeds which cb slot.
- The material const tables (`BloomConsts`/`BlurConsts`, the half-texel/canvas constants) are referenced as
  `off_9667440[23]+20/+24/+28/+32` — recover their values from IDA data if the blur sizing looks off.

## Step 2 — Build the real-shader bloom (PostDiffusionBloom_Rich), in-engine first
Drive the full chain via MCP until the composite produces a correct bloom (NOT grey) matching the frames:
half-res diffusion gauss (passes 0/1, `_ColorParam`/`_PixelSize`) → CreateBloomTexture (FastBloom passes
1/2/3, `_Parameter`) → composite (DIFFUSIONBLOOM pass 2 + ScreenOverlay passes 3/5, with `_ZCurve`/
`_Parameter`/`_DepthPower` + the recovered composite globals). Pick the variant from
`DofDiffusionBloomOverlayParam.DecideDrawType` (1083 = Diffusion+Bloom; if DOF is authored, DiffusionDofBloom).
Then port `ScreenOverlayRender` (the 3-layer overlay; 1083's overlays are mostly disabled, so it's mostly a
straight composite — confirm from the timeline).

## Step 3 — Codify to a `LivePostImageEffectFeature`
- New `Assets/Scripts/umamusume/Gallop/RenderPipeline/LivePostShaders.cs` (PropertyId name→id helper +
  ShaderKinds→shader resolver off `Builder.ShaderList`) and `LivePostImageEffectFeature.cs` (the
  `ScriptableRendererFeature` with the sub-passes), mirroring `decoded_windows/RenderPipeline/PostImageEffectFeature.cs`.
- Drive params from the existing timeline dispatchers (the `.cutt` is already deserialized — bloom-diffusion,
  DOF, tiltshift, radialblur, fog, colorCorrection).
- Register on `Assets/Resources/RenderPipeline/UMAUniversalRenderPipelineAsset_Renderer.asset` next to the
  existing features. Enable in `Director.SetupLivePostProcessing`, disable in `ExitLive`. Live-scoped
  (`CameraType.Game && postProcessEnabled`).
- **Per-pass FALLBACK:** if a real shader/pass fails to drive correctly, fall back to its reconstruction
  (`LiveBloom`/`RadialBlur`/`TiltShift`/`GlobalFog`) and `Debug.Log` it — NEVER regress below the validated
  reconstruction. Keep the reconstructions in the project.

## Step 4 — Remaining passes (after bloom works)
Same method for: **RadialBlur** (`Cygames/ImageEffects/RadialBlur`; globals `_BlurParam`(211)/`_BlurParamEx`(212)/
`_BlurStartArea`(214)/`_BlurEndArea`(215)/`_BlurPower`(216) — already seen in the radial pass decompile),
**TiltShift** (`TiltShiftHdrLensBlur`), **GlobalFog**, and the grade passes (`ToneCurve`/`Exposure`/
`ColorCorrectionCurves`/`ColorGrading` — but 1083's grade is authentically OFF except a 0.1s flash, so these
are low priority / mostly no-op). Order per `PostImageEffectFeature.cs`.

## Verification protocol (every step)
- Prototype in MCP `execute_code` (scratch RTs); confirm the result is NOT grey/magenta and responds to the
  authentic params.
- Capture `CameraTimeline1` (force `Director._syncTime=true` + `runInBackground=true` to advance the
  timeline; pause for a stable frame). A/B vs `D:/ppap/frames`: close-ups `frame_0460`/`5174`/`6881`,
  wides `frame_3972`/`5338`, multicam `frame_4074`. Official `frame_N` ≈ `_currentFrame = N−24`.
- Pass criteria: real shaders render (0 magenta), matches OR beats the reconstruction, no full-frame wash,
  `read_console` clean. The reconstruction (`sh_glow_006.png`, `final_cmp_a.png`) is the bar.
- C# edits trigger a domain reload (~2 min, drops the live); batch them and re-enter play mode after.
  `refresh` with `mode=if_dirty` (NEVER `force` — it hangs the editor ~10 min). Do NOT `git commit` (user rule).

## Key files / pointers
- Names: `Android/decoded/MaybeUseful/ShaderPropertyId.cs` (529 uniforms).
- Recipes: `decoded_windows/_work/DofDiffusionBloomOverlayPass.bodies.txt` (raw Hex-Rays, full bodies),
  `Android/decoded/Shaders/PostFx_BloomBlur.cs` (annotated, names INFERRED — trust ShaderPropertyId.cs over it).
- DXBC math: `decoded_windows/_assets/shaders_disasm/*PostDiffusionBloom_Rich*.dxasm.txt`,
  `*FastBloom*`, `*SeparableWeightedBlurDof34*`.
- Pass structure: `decoded_windows/_assets/shaders/*.shaderlab` (Pass names + GpuProgramID).
- Pipeline: `decoded_windows/RenderPipeline/{PostImageEffectFeature,DofDiffusionBloomOverlayPass,*Pass}.cs`,
  `ImageEffect/{DofDiffusionBloomOverlayParam,ScreenOverlay,*Param}.cs`.
- IDA: session `46ce6b10` = `GameAssembly_rebased_fresh.dll` (Windows; VA = 0x180000000 + RVA).
- Working reconstruction (fallback + bar): `LiveBloom.shader`, `LiveBloomRenderFeature.cs`.
- Recovered globals so far (idx=name): 178=`_bloomDofWeight`, 182=`_Bloom`, 183=`_Parameter`,
  184=`_PixelSize`, 185=`_ColorParam`, 186=`_DepthPower`, 172=`_ZCurve`, 224=`_BloomIsScreenBlend`,
  225=`_PostFilmIsWithoutDepth`, 211/212=`_BlurParam`/`_BlurParamEx`, 214/215/216=`_BlurStartArea`/`_BlurEndArea`/`_BlurPower`.

## Definition of done
The live runs with the real game post shaders driving bloom+diffusion (and ideally radial/tiltshift/fog),
A/B-matching `D:/ppap/frames` at parity-or-better with the reconstruction, console clean, reconstructions
retained as fallback, edits uncommitted.
