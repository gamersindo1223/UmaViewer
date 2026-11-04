# Native fog, DOF dispatch and film brightness — 2026-11-03

Scope: excessive blur and lower brightness in the actual selected-cast song1083/stage10129 live.
These are source-confirmed repairs with bounded evidence, **not complete scene parity**.

## 1. Fog exponential base

Fresh extraction from `D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle` found actual GlobalFog
programs. Bundle SHA-256: `7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3`.
Height-only PS program3 SHA-256:
`09f60bde67e1b24f275c9af4e8930737f58b3b4627318bdce9644daaa00b1c8b`.

Native setup `GlobalFogPass.Execute` **0x4B9F4A0** uploads density×1.442695 and density×1.2011224.
DXBC program3 lines55–58 use `exp`, whose assembly meaning is **2^x**, not HLSL's e^x
([Microsoft instruction reference](https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/exp--sm4---asm-)).
The port mistakenly applied HLSL `exp` after the native base conversion. It now uses `exp2` for both
exponential modes, without changing fog color, density or authored height parameters.

Production GPU tests reproduced seven failures on the old shader. At density×distance=1, expected
visibility0.36787945 but measured0.23629004. Corrected fog plus existing tests passed **192/192**;
linear fog, zero density and far-plane bypass were already correct in those fixtures.

At paused118.555962 s, alternating archived old shader / current shader / repeats returned identical
same-variant images. Full mean luma57.4448→57.9511; RGB MAE5.18083. This is a small, real correction,
not a fix for the large brightness deficit. That frozen seek lacked the reference's accumulated
fireworks, which reappeared during sequential playback; absolute cross-session means are not a
calibration target.

Evidence root `perframe/fog_native_nov03_4khiggwu/`: extraction manifest, DXBC/asm, archived old source,
old seven-failure GPU result and engine-tests-192. Live A/B: `fog_live_nov03_6kjon9vk/exponent-ab/`.

## 2. Authored maximum focal size disables DOF in the game

At official119.052757 s, the actual active camera's embedded render parameter has:
- `IsEnableDof=true`, `IsEnableDofAutoDisable=true`, `IsDisableDofTemporary=true`;
- focalSize30, maximumFocalSize30, blurSpread1.75;
- selected draw type4=`DiffusionBloom`, **without DOF**.

This is not a recommendation to reduce blur spread. The missing condition is decoded:
- `LiveImageEffect.Initialize` **0x3BABC20** enables live auto-disable (`Parameter+459`).
- `Director.GetMaxForcalSize` **0x493F500** returns the authored `LiveTimelineData.maxForcalSize`, with
  native minimum30; live camera initialization assigns that value to DofMaxFocalSize.
- `CameraData.UpdateImageEffectParameter` **0x4B756D0**, also in `OnBeforeRendering` **0x4B74F50**,
  sets temporary disable when `DofMaxFocalSize <= DofFocalSize`, then calls `DecideDrawType` **0x4B9C8B0**.

The viewer already deserialized the maximum but never read it. `Director.ApplyDOF` now applies this
boundary before dispatch, keeping bloom/diffusion enabled. No per-song threshold table was added.
16 new tests cover the native floor, boundary, larger authored limits, re-enable and existing disabled/
TiltShift guards; combined engine result **208/208**, no failures/skips. All50 loaded authored DOF keys
were dispatched against the actual timeline maximum:34 below-limit enabled,16 at-limit bypassed.

Clean sequential118–119 s before/after runs contain61 valid1080p frames each, no missing/cadence/clock
errors. At119 s, RGB MAE7.4101 and sharpness6.3888→9.3034; firework trails and side towers are sharp.
A same-state forced-bypass isolation gave MAE7.4116 with exact repeated images, corroborating the clean
replay. This does not establish every focus/quality mode or combined DOF/bloom chain.

Evidence: `main_ab_nov02_ewe15yr4/` (before and reversible isolation),
`main_ab_nov02_5fso671w/` (corrected, comparison and authored-key readbacks),
`official_natural_nov03_3wu_21sx/` (native values, method bodies, engine-tests-208).

## 3. Three inverse/depth color-vignette layers were missing

The official same-beat camera carries **three VignetteAdd layers** with inverse masks, depth gating,
radial option parameters and authored film scale. The legacy viewer instead kept at most two colors,
used `saturate(uv.y+offset)` as a lerp weight, multiplied power by `PostVigStrength=0.15`, and dropped
the third Add layer. The old program49 justification referred to a different variant and is retracted.

The verified color-only vignette path now:
1. Carries inverse flag `attribute&0x100000` and layer mode through the timeline update.
2. Uses floored show-frame PostFilm interpolation, matching native integer-frame dispatch.
3. Preserves all three layers in authored order, separately from unsupported legacy film modes.
4. Uses aspect-correct roll, reciprocal authored scale, radial mask, inverse selection and raw-depth
   mask from the actual shader. `DepthClip` uploads as `max(1.5-authoredClip,0)`.
5. Applies native Add=`scene+saturate(mask*power*color0)`, Lerp and Mul without the0.15 trim. Vignette
   color0 alpha is not an extra opacity term in these native variants.

### Shader/math provenance

- `ScreenOverlayRender.Render.Blit` **0x4BC3AC0**: uploaded fields, inverse flag, depth-enable flag,
  viewport aspect and DepthClip transform. Actual x64 `movss xmm2` operands were inspected, not the
  incomplete Hex-Rays float argument rendering.
- `SetRollAngle` **0x4BBE840**: degree sine/cosine; `SetScale` **0x4BBE8C0**: reciprocal x/y.
- `Parameter.Default` **0x4BBE540** enables depth; `Parameter.IsValidity` **0x4BBE9C0** keeps Lerp/Mul
  valid and gates Add on positive power.
- `SetupPostFilmUpdateDataInfo` **0x4A01DB0**, dispatcher **0x49EC840**, update **0x4954FD0**, and three
  Director subscribers **0x4946C50/0x4946A70/0x4946BA0** establish flags, timings and slot order.
- Fresh PostBlit_Rich subprograms129/134/139 (color-only vignette Lerp/Add/Mul) from the bundle above.
  Subprogram134 SHA-256=`d474715fec8e2013864c5093868a1cc291f6afc9baf483f27744b7cad4983676`;
  it is byte-identical to PostDiffusionBloom_Rich subprogram136 (subsequent film layer).
- First combined diffusion/bloom/Add program79 adds the same film term **after** bloom/diffusion color
  math; SHA-256=`564d8b95c9070952cdf3c28c937bede466463af33072492ca0ae10402ae352e2`.
- `Gallop/Utils/DepthCopy` samples/copies raw depth unchanged. No eye-depth substitution was made.

The parser was corrected to use actual entry-table extents and player subprogram references. The
installed UnityPy generic parser misread metadata-only entries as keywords; those failed outputs are
not bytecode evidence. Subprogram indices above are **not** old carved DXBC filenames.

### Measurements

Initial new film GPU/dispatch suite and all existing tests: **228/228 passed**, no skips. Cases cover
native blends, additive saturation (not lerp), alpha preservation, depth clipping, inverse mask, roll/
scale parameters, all three slots and unsupported movie/non-vignette exclusion. Final run including
the integer-frame regression: **229/229 passed**, zero failures/skips,5.4186 s
(`film_native_nov03_l61iziw2/engine-tests-229.json`). These are separate executions, not summed counts.

Clean61-frame118–119 s film-before/after replay has no validity gaps. At119 s, luma71.2498→112.3774;
film-change RGB MAE43.9745. These are viewer A/B, not equality scores.

Same reported119.052757 s, verified RGBA official reference, matching selected18-member cast:

| Diagnostic region | Official luma | Before film | After film | RGB MAE before→after |
|---|---:|---:|---:|---:|
| Full frame (official HUD/lyrics included) | 122.6759 | 70.9666 | 111.6427 | 63.9438→30.0087 |
| UI-free rectangle x0,y150,w1740,h730 | 121.2369 | 71.2027 | 111.1648 | 61.9302→28.2705 |

The UI-free luma deficit fell from50.0342 to10.0721 (~80%); RGB error fell~54%. No exposure/light boost
was used. The scene still differs in lighting colors, particles, skin/shading and details.

Same-state layer isolation, with four **byte-identical** full repeats:
none70.7295; layer1 only82.8187; layer2 only76.7980; layer3 only93.4601; all111.6307 mean luma.
All layers contribute, rather than merely shifting a global gain.

Evidence: `film_native_nov03_l61iziw2/` for native variants/bodies, engine-tests-228/229 and source hashes;
`main_ab_nov02_1d7kud51/` for sequential film replay, exact-clock pair, layer isolation and metrics.
Final corrected-source replay `main_ab_nov02__1xhwou6/port/` also has61 complete frames, no issues.
Its comparison against the preceding film run has mean RGB MAE0.287490, worst0.581169, and at119 s
MAE0.061723 versus43.97445 for the film change. Luma at119 s112.37843 versus prior112.37743.
This repeat includes the integer-frame interpolation change; both sequences use integer capture times,
so the timing change has no expected semantic effect on these rows. No claim of zero playback noise.

## Limits and further work

- The official snapshot was reached by natural playback, then paused; Director and timeline readings
  bracket the screenshot at119.052757. The bridge still provides **no atomic render-frame timestamp**.
- Viewer sequential footage ends119.0. Exact-clock PNGs use a separate short evaluated seek after that
  playback (audio5714532/48000=119.05275), not a fabricated official frame manifest. Particles are not
  asserted identical. Masks are diagnostic only.
- Color-vignette geometry is verified. Movie overlays, non-vignette modes, blink-synchronized color,
  independent inset-film routing and combined DOF variants remain open. Main-camera film tracks are
  not applied to inset/showcase cameras without their own authored routing.
- The first native film layer power differed by~0.000912 in fractional-frame diagnostics; native
  integer-frame interpolation is now implemented and covered by the229-test run and final sequential
  replay. The final exact fractional-time screenshot was not repeated after that timing-only change.
- The film pass follows the existing port bloom pass. Native combined first-film arithmetic and the
  port's separate full-resolution target can differ in LDR quantization; no all-variant equality claim.
- Clothing capsule geometry is separately repaired, but native SkirtController/spring fidelity and
  complete clipping elimination remain open (`CLOTHING_COLLISION_VERIFICATION.md`).
- The exhaustive import/every-frame objective remains paused and unachieved. No commit or push.

## Cleanup state

The final61-frame recording completed before editor MCP pings stopped answering. No forced close,
blind UI input or original-editor restart was performed. The task-created temporary
`umaviewer_liveid.txt=0` file was inspected and removed. The last live's temporary
`DownloadMissingResources=false` remains runtime-only: restoring it from
`SessionState["UmaViewer.Fidelity.SavedDownloadMissing"]` and exiting the paused diagnostic requires
editor command access. Earlier diagnostic runs restored it before exiting Play; no saved Config.json
or scene settings were changed. Official overlay visibility was restored after the natural capture,
and the official game remains paused at119.052757 s.
