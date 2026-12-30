# Session findings, model attribution and change inventory — 2026-11-22

## Attribution

This handoff preserves the **session-reported model labels** requested by the user. They are attribution
labels, not independent verification of an underlying model or provider.

| Scope | Attribution |
|---|---|
| Earlier findings and implementation summarized below | **Claude Opus 5.5** and **GPT-6-Astra** |
| Other intermediate routing labels observed in this continued session | `GLM-5.3-Flash`; `qwen-4-max` / `qwen4-max:free` |
| This handoff and the accompanying documentation updates | **`kimi-k3.1-pro` (`k3.1-pro`)** |

The user explicitly corrected the current attribution from `qwen-4-max` to **`k3.1-pro`**. Accordingly,
`qwen-4-max` is retained only as a superseded intermediate label and is **not** the author attribution for
these newer documents. No attempt is made here to assign individual earlier lines between Claude Opus 5.5
and GPT-6-Astra.

## Repository snapshot that was committed and pushed

- Branch: `broken`; upstream: `origin/broken`.
- Commit: `1710afb878cc38a7875579b30d58c0ce9df6cdf1` (`1710afb`).
- Subject: `Live fidelity: crowd registration, gacha underlay, effect-shader varyings, all-live sweep tooling`.
- Commit timestamp: `2026-11-22T17:32:49+07:00`.
- Remote: `https://github.com/gamersindo1223/UmaViewer`.
- Exact inventory: **2,588 paths — 2,474 added, 114 modified**. A commit/push is not a runtime or visual
  acceptance result; the pending verification below remains pending.

For the complete path-by-path inventory, run:

```bash
git show --name-status --format=fuller 1710afb
```

### Complete inventory by file type

| Type | Paths |
|---|---:|
| C# (`.cs`), including 194 editor-test files | 631 |
| ShaderLab (`.shader`) | 355 |
| HLSL (`.hlsl`) | 318 |
| Unity metadata (`.meta`) | 1,218 |
| Markdown (`.md`) | 23 |
| Python (`.py`) | 23 |
| Python cache (`.pyc`, under `tests/__pycache__`) | 6 |
| JSON | 5 |
| Text | 3 |
| PNG | 2 |
| Unity assets | 2 |
| Assembly reference/definition (`.asmref` / `.asmdef`) | 2 |
| **Total** | **2,588** |

### Complete inventory by area

| Area | Paths |
|---|---:|
| `Assets/Resources` | 1,305 |
| `Assets/Scripts` | 801 |
| `Assets/Tests` | 413 |
| `tools/fidelity` | 20 |
| `Assets/Editor` | 6 |
| `tests/__pycache__` | 6 |
| `Assets/Screenshots` | 4 |
| `.zcode/plans` | 3 |
| `.agents/skills` | 2 |
| Root documentation/reports and `README.md` | 5 |
| `docs` verification/status reports | 12 |
| Python tests directly under `tests` | 7 |
| `Assets/TextMesh Pro`, `Packages`, `ProjectSettings`, `tools/code_helper.py` | 4 |
| **Total** | **2,588** |

The 673 shader/HLSL sources are the whole pushed shader snapshot, **not** 673 files changed by the varyings
repair. That specific repair rewrote 86 effect shaders plus their common include (87 files), with per-shader
transport widths of at most seven interpolators.

## Functional changes included in the pushed snapshot

### Native crowd source resolution and ordinary Play

- `LiveNativeCrowdProfile` resolves an explicit native GameAssembly/metadata pair, then viewer registration,
  then installed sources. Partial source overrides are rejected; no fabricated palette fallback is used.
- `LiveNativeCrowdSourceRegistration` stores installation-owned, hash-validated receipts under
  `Application.persistentDataPath/NativeSources`; writes are atomic and receipt JSON is bounded/strict.
- `Uma/Register Native Crowd Sources` registers the matching October PE and `global-metadata.dat` pair.
- `StageController` uses the playback resolver. Ordinary no-override Play was verified after registration:
  18 actors, advancing natural playback, moving Chest samples, one AudioListener, clean teardown and native
  preservation. This was bounded startup evidence, not full-song/catalog parity.
- The native palette E8 scan uses signed wide arithmetic and `Graphics.CopyTexture` handles non-readable
  native textures without CPU readback.

### Models, props and native resources

- Native models copy their pre-effect bone inventory, avoiding the duplicate `top` binding seen with manga
  prefabs.
- Movie and prop bundle reads share the render-session asset provider, avoiding duplicate CAB loading.
- Native borrowed-material property reads use owned scratch copies instead of mutating serialized sources;
  the installed material diagnostic reported `borrowedUnchanged=true`, 74/74.

### Animation and export state

- Nonlegacy native body motion samples original clips through an explicit Playables graph/mixer rather than
  a legacy-flipped clone. Current/previous clips receive native weights; suspend removes the output weight.
  Focused tests passed 45/45; the installed clip comparison reported exact error 0 across 25 bones.
- PMX export scopes and restores poses, physics, eye tracking, active flags, Animator clocks, facial weights,
  mesh references and owned temporary resources. Billboard/texture exporters clean up owned resources and
  preserve shared materials/meshes. The actual export workflow passed its readback and post-export playback
  checks; 22/22 focused tests passed.
- These results do not establish facial/ear/tail DrivenKey parity or all-model export fidelity.

### Gacha dark-blue background

- `GachaCameraBackground` evaluates authored `CameraBackGroundKeys`; `GachaReplaySession` owns a solid-clear
  camera and restores the fresh engine default before `CopyFrom` can import the template's Skybox/green clear.
- The default is read from a fresh Unity camera, not hardcoded. Authored per-cut overrides still apply.
- Verified: 604/604 gacha tests with native inputs, an actual full single replay with 28 clean samples, and
  an isolated raw underlay measuring exactly **#314D79**. Graded dark-blue output is expected; it is not the
  old Unity sky/ground horizon.
- Still open: ten-gacha replay with this fix, `BackGround2DList`/orthographic composition and native
  split/wide composition. No official-pixel parity is claimed.

### LiveNativeEffect X4571 repair

- `tools/fidelity/live_native_effect_varyings.py` removes the shared over-wide varyings declaration and gives
  each effect shader exactly the fields its own native vertex/fragment programs transport.
- Applied to 86 shaders plus `LiveNativeEffectCommon.hlsl`; maximum generated width is seven interpolators,
  below the D3D11 `vs_4_0` limit of 16. The generator is idempotent and supports `--check`.
- **This source transformation is not yet Unity-compile-verified.** See pending item 1.

### All-live test and comparison tooling

- `tools/fidelity/live_sweep.py` adds guarded, sequential ordinary-Play runs, resume support and transport
  retries. It evaluates eight independent predicates: startup, native rendering, actor count, advancing
  clock, moving bones, one listener, zero runtime diagnostics and confirmed cleanup.
- It produces per-live fingerprints plus `summary` and `compare` output, distinguishing regressions,
  improvements, unchanged failures and harness/transport faults.
- `tools/fidelity/test_live_sweep.py` contains 17 offline tests, including real-template binding and
  transport classification. Passing these tests does not mean any live has passed in Unity.
- The viewer catalog observation contained 63 lives, 62 with local CUTT data after excluding the internal
  placeholder. The complete 62-live run has not happened.

### Broader snapshot content

The pushed commit also contains the accumulated native live/gacha/runtime work already present in the dirty
tree: render-pipeline features and shaders, timeline data/evaluators, lighting/props/crowd support, roster and
selection adapters, spring/face/pose bindings, editor tests, Python fidelity tools, verification reports and
project/package metadata. The inventory above describes the entire snapshot; it must not be read as a claim
that every included system is complete or engine-verified.

## Post-push working-tree addition

`tools/fidelity/native_body_disasm.py` was created **after** `1710afb` and therefore was not included in that
push. It is an offline, read-only PE/capstone disassembler for October method RVAs. It resolves relative branch
targets and annotates RIP-relative addresses with their PE section/RVA. Its first successful use decoded
`BgLiveWave.Initialize`/`OnDestroy` instructions; it is not itself a completed `BgLiveWave` port and has no
dedicated unit suite yet.

## Current findings and pending work

### 1. Effect shader X4571 verification — live 1025

The fix is applied: 86 shaders, at most seven interpolators each against the 16-interpolator limit. Unity's
own per-shader compile result is **not confirmed**. The first guarded check forced imports and the MCP plugin
session disconnected while the driver was awaiting its result; its receipt explicitly requires reconciliation
before repeating execution. Config preservation was reported, but the code result was not obtained.

At the last observation the editor was in **Play mode**. The check requires idle EditMode and must not
interrupt a user-owned preview. After reconciliation, use a read-only query of already imported shaders
(without another blanket `ForceUpdate`) and report `ShaderUtil.ShaderHasError` / `GetShaderMessages` per
shader. The earlier "~1 minute" estimate is not a measured guarantee. A clean editor log alone is not the
requested per-shader receipt.

### 2. `Gallop.BgLiveWave` / `BgLiveWaveDistortion` — live 1037

Port status: **in progress, approximately 40% decoded; not implemented and not engine-verified.**

Confirmed directly from the running game's `Gallop.ShaderManager.GetPropertyName`:

| Native property ordinal | Authentic shader property |
|---:|---|
| 68 | `_AppTime` |
| 105 | `_IsWorldWave` |
| 106 | `_WaveDir` |
| 107 | `_WaveFreq` |
| 108 | `_WaveSpeed` |
| 109 | `_WaveSize` |

Decoded `Initialize`/`OnDestroy` contract: acquire the renderer, instantiate the wave material, hash the
GameObject name into `_nameHash` for matching timeline `TimelineNameHash`, set initialization state, and
release the owned material on destroy.

The authored timeline side is channel **`WaveObject = 96`**, whose keys carry `IsWorldDir`, `WaveDir`,
`WaveFreq`, `WaveSpeed` and `WaveSize`. The native route is
`StageController.AlterUpdate_WaveObject` → `BgLiveWave.UpdateParam`; `AlterUpdate` supplies `_AppTime`.
`WaveObjectUpdateInfo` uses `KeyIndex = -1` as `ALWAYS_UPDATE_KEY_INDEX`.

Still required before a faithful port: finish decoding `UpdateParam`, `BgLiveWaveDistortion.AlterUpdate`,
`TextureScroll.Update` and the StageController/timeline callers; implement deserialization, name-hash binding,
material ownership, distortion/scroll updates and cleanup; add data-driven tests and run live 1037 in Unity.
The older Windows reference has the same broad layout but is not a substitute for the October bodies.

### 3. BoxCollider negative scale — live 1082

The warning comes from the authored `pfb_env_live10128_blinklight_drone/drone_00N_base` transform scale.
The port does not author or repair that scale. **Do not clamp/flip the transform or hide the warning** merely
to make the sweep green. Document it as an authored-data/runtime-physics compatibility issue, identify the
native admission behavior if a code change is proposed, and keep the diagnostic visible until measured.

### 4. Pilot and full 62-live sweep

Tooling is ready, but the pilot is incomplete and the full sweep is **not run**. Existing pilot observations:
live 1004 had a transport/harness fault; live 1025 exposed X4571; live 1037 exposed the missing `BgLiveWave`
script; live 1082 exposed the negative-scale warning. Rerun the pilot after reconciliation, then run all 62
locally runnable lives sequentially with diagnostics observed through teardown. Report every live and retain
unrun/blocked cases; use `live_sweep.py compare` for subsequent regression diffs.

### 5. Smaller pending items

- Facial/ear/tail DrivenKey rigs still use `LiveNativeSystemTextResources.SamplingClip`'s legacy-flipped
  clone. Measure a real installed DrivenKey clip before changing that route.
- Natural full-duration system-text playback through an authored live is not yet run.
- Ten-gacha replay with the underlay fix is not yet run; 2D/orthographic and split/wide composition remain
  open as noted above.
- Resolve the 36 compiler warnings without suppression.
- Complete documentation/README synchronization as tools and verification results change.

## Acceptance boundary

No all-live completion, full-song coverage, zero-warning catalog run, native-pixel equivalence or complete
`BgLiveWave` implementation is claimed by this document. Compile success, unit-test success and a pushed
commit are separate from measured engine/visual acceptance, per `AGENTS.md`.
