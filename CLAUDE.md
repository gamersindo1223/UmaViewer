# CLAUDE.md — UmaViewer live-rendering fidelity work (live10129 / song 1083)

> **Working rules live in `AGENTS.md`** — most importantly: the game's own files are the
> SOURCE OF TRUTH, and nothing that is authored data may be hardcoded. Read it before editing.

## 2026-11-03 — RGBA, capsule geometry, fog exponent and native DOF bypass

- **Official capture byte order is now verified RGBA**, using two known opaque overlay colors, then
  rechecked after game restart. Prior BGRA-swapped PNG hue/luma conclusions are invalid. The repository
  converter requires explicit channel order and rejects malformed/overwriting captures; external
  `game_mcp.py` still swaps channels and must not be trusted for PNG conversion. See
  `docs/CAPTURE_FORMAT_VERIFICATION.md` (73/73 Python tests).
- **Capsule conversion:** native endpoints use `offset2-offset` in bone space; DynamicBone total height
  must be endpoint distance + two radii. Corrected local orientation/height without changing radii.
  All 156 loaded capsules at 116.98333 s now have endpoint error <=4.77e-7 (before max 0.5881), including
  18 skirt-referenced capsules (before max 0.03331). Nine regressions pass. Three sequential 120-frame
  115–116.98333 s runs have no gaps; before/after MAE 0.1454 versus repeat noise 0.0999 does NOT establish
  removal of all clipping. Native initialized SkirtController is present on all 18 official actors but
  absent in the viewer; see `docs/CLOTHING_COLLISION_VERIFICATION.md` for provenance and remaining work.
- **Fog exponent:** re-extracted actual GlobalFog DXBC from `shader_dec.bundle`; DXBC `exp` is base two.
  Replaced HLSL `exp` with `exp2` after native density conversion (setup RVA 0x4B9F4A0; program 3
  SHA256 `09f60bde67e1b24f275c9af4e8930737f58b3b4627318bdce9644daaa00b1c8b`). New GPU suite reproduced
  seven old-shader failures; corrected full run passed 192/192. Stable paused live A/B at 118.555962 s
  changes mean luma 57.445→57.951 only; it does not fix the larger brightness deficit.
- **Missing DOF bypass:** official CameraData selects DiffusionBloom (4), not DOF, when focal size reaches
  `max(30, timeline.maxForcalSize)`. Native GetMaxForcalSize 0x493F500; live auto-disable init 0x3BABC20;
  CameraData.UpdateImageEffectParameter 0x4B756D0. The port loaded but ignored the limit. `ApplyDOF` now
  bypasses at/above the authored boundary, retaining bloom/diffusion. All 50 actual DOF keys checked:
  34 below-limit enabled, 16 at-limit bypassed. Full suite **208/208**, no skips. Clean sequential
  before/after 118–119 s has 61 frames per run and no gaps; at119 s RGB MAE7.4101, sharpness6.389→9.303.
  Film, lighting and particle appearance still differ; this is not complete blur/render parity.
- **Current clock evidence:** official natural playback captured paused119.052757 s with equal
  before/after Director/timeline readings; viewer short seek after sequential playback matches that
  reported time, with audio sample5714532/48000=119.05275. The UI-free diagnostic rectangle remains
  luma71.203 versus official121.237 before the film-path correction. The official image is non-atomic;
  particle histories/skin rendering differ. No global intensity gain was applied.
- **Brightness owner repaired:** all three official inverse/depth VignetteAdd layers are active. The
  legacy port kept only two vertical lerps at0.15 strength, dropping inverse/depth/radial/scale behavior.
  `LiveFilmLayer`/`LiveFilm.hlsl` now preserve three ordered color-vignette layers using native Add/Lerp/Mul,
  raw-depth mask, aspect/roll, reciprocal authored scale, inverse flag and clip mapping. Native
  ScreenOverlay.Render0x4BC3AC0; PostBlit subprograms129/134/139; film timing floors show frames like
 0x49EC840. **229/229 engine tests pass**, no skips. Clean61-frame118–119 s before/after has no gaps.
  Exact-clock119.052757 diagnostic UI-free luma **71.203→111.165**, reference121.237; RGB MAE
  **61.930→28.271**, without changing exposure/density/gain. Four full layer-isolation repeats are
  byte-identical. Remaining~10 luma, blink colors, particles and unsupported movie/non-vignette/inset
  film paths remain open. Details: `docs/FOG_DOF_FILM_VERIFICATION.md`.
- **Final repeat/cleanup:** final61-frame118–119 s recording completed with no validation gaps.
  At119 s corrected-repeat MAE0.06172 versus film-change43.97445; luma112.3784 repeats112.3774.
  Editor pings failed afterward. Task-created live-id0 override removed; runtime-only download setting
  restoration awaits editor access. No forced restart, saved scene/config edit, commit or push.

## 2026-11-03 — excessive blur and missing lantern/tower light

Three source-confirmed fixes, with detailed provenance and evidence in
`docs/BLUR_LIGHTING_VERIFICATION.md`:

- **DOF:** WeightedBlur's native PS loop expands X only. Vertical taps now repeat +/-1 step
  instead of expanding to +/-4; at spread 1.75/1080p, V reach is 6.5625px rather than 26.25px.
  Authored spread/scale remain unchanged. GPU impulse before/after verifies exact offsets and weights.
- **Lanterns:** BillboardController now uses camera-minus-object projected onto the object's up
  plane, matching old Windows `0x4979DC0`, with native rotation/distance gates. At t=12 the native
  orientation restores light-card contribution (246,681 changed pixels); baseline restores exactly.
  No body `_AddColor` boost or new double-sided workaround.
- **Tower UV light:** old `0x4A1AE50` field writes were paired with WRONG property names. Runtime
  `ShaderManager.GetPropertyName` confirms 68=`_AppTime`, 257/258=speed, 259/260=offset.
  Corrected the mapping; `_ColorPowerMultiply` remains authored instead of receiving elapsed time.
  Retracts the historical October claim that property 68 controlled brightness/fade-in.
- **Validation:** 172/172 Unity EditMode tests pass, zero skipped; 63 Python tests pass. Actual
  selected official cast (5 playable + 13 mobs) loaded with checked body/head/hair/tail paths.
  Sequential same-cast 102–103.98333s before/after records contain 120 frames each, no gaps or clock
  mismatches. Final three-fix 11–14.98333s run contains 240 unique 1080p frames, no gaps/mismatches.
  Evidence directories: `perframe/main_ab_nov02_{ityby4wb,360fnlg1,wmqal50p}`.
- **Limits:** these are viewer A/B and runtime-source checks, not full official visual parity.
  The raw header lacks DXGI metadata, but RGBA byte order was subsequently verified independently;
  use corrected references, not the historical BGRA-swapped PNGs. Combined DOF/bloom, focus/quality modes and
  complete intermittent-light coverage remain open.
- **Capture hygiene:** stopped AudioSource.time can report zero even when timeSamples is positioned.
  Seek assertions now validate timeSamples/clip.frequency plus Director/timeline/player frames;
  generated anonymous C# null properties use an explicit string cast. No weakened timing gate.
  Temporary live-id override removed. Editor command pings stopped again after completed recordings;
  no original-editor restart, commit or push.

## 2026-11-02 — native inset fade/state and capture validity

**Full visual parity remains unverified.** Native camera equations and outstanding routing work are
recorded in `docs/NATIVE_CAMERA_FINDINGS.md`; old/new build RVAs must not be mixed.

- **Per-inset switcher:** ported old Windows `AlterUpdate_MultiCameraSwitcher` (`0x49E9BB0`), called
  before pose evaluation (`0x49E7EE0`). Each key uses `floor(fadeTime*60)` and floored current/previous
  frames. Disabled panels finish their own fade without lingering while a sibling stays enabled;
  aggregate enable uses resulting active flags. Completed cameras detach but retain RTs for reuse.
  The native positive-opacity draw gate (`MultiCameraComposite.AfterRenderingCallback`, `0x49A6440`)
  is applied before either divider pass. Single-mode full-frame capture, MultiCameraNo routing,
  cull/layer/target-format differences are explicitly NOT completed by this patch.
- **Capture tools:** same-call seek/render and historical-best-time substitution removed. Port
  diagnostics pin Director/timeline/scene, move and assert audio, wait for evaluated/later player frames,
  and render separately. Official diagnostics use the authoritative static `get_Instance` and immediate
  clock samples around screenshot, rejecting missed/frozen/changed clocks. Neither is an every-frame
  certificate. `load_and_capture.py` no longer deletes roster objects or freezes loading.
- **Invalid evidence:** `ab_nov01/port_*.png` used OnTimelineUpdate then immediate render, omitting
  AlterLateUpdate where camera, formation and lighting evaluate. Those images cannot measure fidelity;
  the retained split-screen at requested 24s/56s was not proof of a playback camera bug.
- **Official runtime:** verified song getter 1083, authoritative Director and correctly converted
  LiveTimeController; pause/resume works. Paused screenshot/readbacks at 102.963486s are saved as
  `ab_nov01/game_verified_pause_nov02.{png,json}`. No matched port pair or atomic frame sequence.
  Earlier faulting heap match was not a second live, and the manually misconverted controller pointer
  did not establish a resume. `game_shot.py probe` now verifies the current singleton successfully.
  Later current-runtime build-info inspection saved `official-selected-cast.json`: five playable
  characters plus thirteen mob dancers, not recommendations; slot 3 uses dress 52. All eighteen
  observed height ratios agree with native `h/158` and `(h-127)/55` within 6e-8. The strict resolver
  currently rejects mob snapshots, so an identical selected-cast A/B is still blocked.
- **Validation:** current runtime compiles without errors; 62/62 Python tool/verifier tests pass.
  **16/16 isolated Unity EditMode regressions pass**, including actual dispatcher/camera/RT detach,
  sibling retention and target reuse. Runtime and test-source hashes match the workspace compile.
  Evidence: `perframe/multicam_nov02_kzwgi5lw/unity-editmode-r5-results.xml` (earlier isolated runs
  failed dependency/reference setup or used a worker-thread runner; logs retained, not counted as passes).
  This is not an actual live-scene A/B or a rerun of the whole project test suite.
  **Later playback validation:** isolated real-scene captures produced 180/180 consecutive 1080p
  frames for corrected, enable-only baseline, and corrected repeat runs (12.000–14.983334s; no clock
  mismatches/gaps). At 13.333s stale-panel removal changes 39.08% of pixels (MAE 41.0614); repeated
  corrected-run MAE at that time is 0.010760. Panel 0 detaches at 13.133333; both detach at 14.466666.
  Source runtime remains byte-identical in corrected runs. These are recommendation-cast **viewer A/B**,
  not official parity. Evidence: `perframe/live_nov02_ugdys_hb/{before,after,repeat,paired-before-after.json,repeat-noise.json}`.
  Main editor commands currently fail `ping not answered`; no force-close/restart,
  live-scene overwrite, commit or push was performed.

## 2026-10-31 — source audit and validation reset

**The goal of no visible difference has NOT been achieved.** The historical sections below contain
superseded interpretations; use this section and `docs/LIVE_FIDELITY_STATUS.md` for current evidence.

- **Bloom/diffusion:** corrected the native texture roles (`t1=_RgbTex` diffusion, `t2=_Bloom` bloom),
  per-tap bloom extraction, horizontal intensity gain, unthresholded diffusion blur, and final
  `DiffusionThreshold` gate. `BloomDofWeight` and `BloomBlendMode` now drive their actual uniforms.
  Native Windows RVAs `0x4B932E0`, `0x4B96290`; shader-bundle SHA and byte-matched pass provenance are
  in `LiveBloom.shader` / `LiveBloomRenderFeature.cs`. This is the non-DOF base-quarter-resolution
  path, not all quality/DOF variants. Legacy PostFilm remains unverified.
- **Timeline:** repaired backward/multi-key seek caching. The previous `(0.64,0,-0.54)` read at
  t=13.988 was a stale future key, not a teleport fix. Height correction uses **character height**,
  never `Position.y`; both offset vectors interpolate. The f778 `y=29.6` key has the correction flag
  disabled and is retained. The inset camera is independently placed above that actor.
- **Inset panels:** real failure found and fixed: URP post-processing swaps the camera color target;
  the compositor used its stale setup-time handle. It now resolves the target during Execute.
  Consecutive 1920×1080 captures show the right panel at t=12.750 and two panels at t=12.983.
  The left panel's face framing is still wrong. Wrapper ownership was also corrected after the
  editor logged disposal destroying textures still assigned to inset cameras; that later cleanup
  change is compiled offline but awaits another editor run.
- **Crowd:** the actual music-score CSV supplies timing, BPM and pattern IDs. For 1083 its six rows
  choose pattern IDs `[0,0,0,1,0,1]`, BPM 0/165/160/165/165/165. Ordinary transition phase, Stop/Pause,
  authored positive frame count and non-readable GPU meshes are handled without a synthetic palette.
  `MobControlKeys` and `CyalumeControlKeys` are **TRS tracks**, not the choreography CSV. Both now
  deserialize and dispatch separate 11-entry `_MobGroupMatrix` / `_CyalumeGroupMatrix` arrays.
  In-engine both tracks load (two groups each) and group 2 matrices agree at t=12.983.
- **Reference cast:** added validated raw master-data roster queries and a strict resolver. Dress
  31/32 maps through body type 11 (`0011_00_00` / `0011_01_00`), not `bdy0031`. Debug auto-load no
  longer silently repeats four characters or substitutes uniforms. This integration is compiled
  offline; live asset availability and exact official user-selected cast remain unverified.
- **Captures:** strict JSON-RPC/SSE handling, exception-safe camera restoration, matching HDR/LDR
  targets, inset refresh, consecutive-frame manifests and a comparison tool were added. Recorded
  120 frames t=12.000–13.983, then 60-frame 1080p before/after inset captures. No skipped Unity
  frames; time/timeline readbacks agree. These are port recordings, **not** official parity proof.
- **Tests:** 86/86 Unity EditMode tests passed before the last roster/ownership integration;
  38/38 additional roster tests passed offline, plus 35/35 Python verifier tests after review hardened
  the incomplete-run/mask/provenance gates. Full updated runtime compiles with Unity's bundled compiler.
  Latest recorder cleanup/output encoding and inset ownership changes await an editor run.
  Tests do not establish perceptual parity.

### Retractions affecting older entries

- `object_001` is a healthy authored visible mesh. The claim that it contributes zero pixels at
  every beat came from a same-call seek sweep with stale state and is discarded; its green report
  is not conclusively diagnosed. Empty CPU UV arrays on non-readable meshes are not missing GPU UVs.
- `Cull Off` is a port deviation from the game's `Cull Back`, not proof of faithful geometry.
  Disabling culling does not render every triangle twice. No halving/opacity fudge was introduced.
- The t=12.751 flat-pink captures and their +25-luma conclusions were contaminated by invalid
  framing, stale key caches, and forced HDR targets. Do not use them to select shader parameters.
- “No tonemapping because no matching shader was extracted” is not proof. Current official
  **menu** asset was re-read via `UniversalRenderPipeline.get_asset`: HDR=false, MSAA=1,
  renderScale=1, grading mode=0. Official live camera/final-grade behavior still needs validation.
- The earlier 90-second wall-clock explanation is not established by `Director.Update`; current
  source exits at song end/Escape. Record actual clock/scene state instead of assuming a timeout.

## Historical notes — superseded where contradicted above

## ✅ 2026-10-25 (later pass) — wash housings, cyalume, chara teleport, blur/bloom

### 1. Wash housings were solid green — invented `_AddColor` drive REMOVED
The port routed any non-LightBlink material declaring `_AddColor` but not `_MulColor0` (the
`Gallop/3D/Live/Stage/Default` stage shader) to `_AddColor`, then drove it with
`palette × BulbSteadyGlow(1.3)`. Measured live: `_AddColor = (0.454, 1.300, 0.229, 1.300)` — the wash
group's green palette × 1.3.

The decoded game controller (`Lighting/BlinkLightController.cs` Update pass 2, lines 407-442) writes
**only** `_MulColor0` / `_BlinkLightColor` (+ `_AppTime` for beam lights). No `_AddColor`, no steady-body
branch, no gain. `_AddColor` is authored `(0,0,0)` on every `Stage/Default` material and driven by no
channel (`SHADER_FINDINGS.md:216-222`). The game also excludes these bodies at Initialize (name must
match `lightNNN_` **and** the object must carry a `Light` component).

Removed the routing, the `ColorIndex < 0` steady write, `BulbSteadyGlow`, and `IdAddColor`.
**Verified:** all wash housings now report `_AddColor = RGBA(0,0,0,0)`; the wide shot shows warm lanterns
and violet beams with no green fixtures.

⚠️ **Retraction:** an earlier note claimed `object_001`'s mesh was corrupt (collapsed UVs, black vertex
colours). That was a **decode artifact** — reading Unity's packed half2 UV0 / UNorm8x4 colour as float32.
Bundle decode proves the mesh is healthy (UV0 u 0.251–0.999, v 0.002–0.960, 8541/9725 verts white) and
it contributes 0 pixels at every beat. It was never the green object.

### 2. Cyalume sticks cut off / "teleporting" — three decoding errors fixed
1. `frameCount` was a hardcoded **32**. The atlas `tex_live_cyalume_m1083_000` is **1024×1024 = 16
   strips of 1024×64**; the prefab's `_animationFrameCount` is **16**; the mesh UV0 v-span is exactly
   **1/16**. With `/32` the window was half a frame tall and straddled two strips → the horizontal cut.
2. The offset sign was inverted: the game writes `1 − frame/N` (decoded `UpdateAnimation`, RVA
   `0x4A6D780`); the port wrote `frame/N`.
3. The rate was wrong: the game uses `(ChoreographyTime − lastAnimTime) * 60 / 40 * speed * N` =
   **1.5 × N frames/s**; the port used `t * 30`.

Now reads `_animationFrameCount`, writes `1 − frame/N`, and uses the 60/40 rate.
**Verified:** `frameCount=16`, `y_offset=0.875` at t≈143 (= 1 − 2/16, correct direction).

**Still open:** `CyalumeControlKeys` (`StartTime`/`PlaySpeed`/`PlayBpm`) is not deserialized, so the rate
is uniform across the song rather than following the authored per-section pattern changes.

### 3. Chara "teleport" to y 29.6 — local/world mix on a reparent
The authored formation key at **frame 778 has `Position = (0, 29.6, 0)`**. The port wrote it with
`localPosition` after a `SetParent(parent)` that defaults to `worldPositionStays: true`. The game never
reparents the root — it stores the parent transform and uses it only as a matrix, then writes **world**
position (`AlterUpdate_FormationOffset`, RVA `0x49DC850` → `Transform::set_position_Injected`).

Now: `SetParent(parent, false)`, write `transform.position`, and the decoded `isEnabledOffset` height
remap is implemented (threshold 158.0, `× 0.03125` above / `/ −28.0` below, scaled by the key's
`offsetMaxPosition` / `offsetMinPosition`) — it had been declared but never read.
**Verified:** at t=13.988 the character sits at `(0.64, 0.00, −0.54)`, exactly its resolved key.

### 4. Blur/bloom too strong — config overrode the decoded single blur pass
A/B at 1920×1080 (toggling each layer at t=12.751):

| variant | mean luma | p50 | p95 | sharpness |
|---|---|---|---|---|
| full | 209.90 | 215.10 | 216.24 | 0.519 |
| bloom off | 209.90 | 215.10 | 216.24 | 0.519 |
| diffusion off | 184.59 | 187.92 | 189.42 | 0.829 |
| both off | 184.59 | 187.92 | 189.42 | 0.829 |

**Bloom contributes exactly zero** at that beat (frame peaks ~0.78 linear, below the authored 0.8 gate) —
`full` and `bloom off` are byte-identical. **Diffusion is 100%**: +25.3 mean luma, +27 at *both* p50 and
p95 (a flat veil, not a glow), −37% sharpness, cyan-white shift.

Cause: `live_bloom_config.json` set `"iterations": 2`, overriding the C# default (1) and the decoded
truth — the game runs **one** H+V gaussian pair per layer (`POST_SHADER_HANDOFF.md:33-35`). Fixed to 1;
verified `Iterations=1` after a live reload.

**Caveat:** t=12.751's camera sits inside bright stage geometry, so its absolute levels are not a valid
reference comparison — only the layer A/B is meaningful. See the open item in `not_working.md` for the
remaining diffusion-veil question at valid beats.

### 5. Multicam "2 panels missing" at t=12.751 — NOT a bug
The authored data enables only group 0 at frames 714–787 (maskType Right); group 1's first enabled key is
frame 778. One panel is correct at that instant. Real remaining gaps: `fadeTime` is ignored (`fadeValue`
hardcoded 1.0) and `multiCameraLayerKeys` is dropped — both tracked, not fixed in this pass.


## ✅ 2026-10-25 — opaque washlight fixed + pipeline config aligned to the game

### 1. The wash beams were fully opaque because `pattern == None` dropped the power factor
Decoded from `BlinkLightController.Update` (RVA `0x497C7C0`), which has two colour paths:
- `pattern != None` → `ScaleRGB/ScaleRGBA(palette, colorPower)` (port already did this)
- `pattern == None` → **`_currentColorArray[i] = ScaleRGB(_color0Array[i], colorPower);`**

The port's None branch wrote the palette RAW and `continue`d. The 1083 wash group
(`pfb_env_live10129_blinklight_wash_a_000`) is authored `pattern = None` on most of its 38 keys with
`powerArray = [0,0,0,1]` (off) or `[0.5,0.5,0.5,1]` (half). Dropping the power made all 24 additive
`*_billboard` beam cards render at the FULL palette tint (green `(0.349,1.0,0.176)`, pink, blue);
additive accumulation of 24 cards at full tint saturates R+G to 1.0 while B lags → **the solid gold
column**. The authored "semi-transparent" look IS the 0.5 power — not an alpha blend.

Also restored: the game's last per-cell statement `_currentColorArray[i].w = 0f;` (alpha cleared on
every path; the port preserved it — inert under `Blend One One` but now faithful).

**Verified in-engine:** t=24 (power 0) → beam `_BlinkLightColor = RGBA(0,0,0,0)`, matching the game's
live read (`_currentPower=[0,0,0]`, `_currentColorArray=(0,0,0,0)` at t=24.36 s); t=33.30 (power 0.5)
→ `RGBA(0.478,0.305,0,0)` = palette × 0.5. The 13 non-wash groups keep their authored powers
(lanterns 0.5/0.3, LEDs 1.0/1.5/2.0) — the multiply is a no-op where power == 1.

**Deliberately unchanged:** beams stay `Blend One One` + `Cull Off`. The game's `LightBlink` pass is
additive (`srcBlend=1, dstBlend=1`) and its soft edge is an RGB gradient in the stage atlas
(189→5 across the beam width), not alpha. `Cull Off` is the documented single-sided-camera fix.

### 2. Pipeline config now matches the game (read live via the desktop bridge)
| setting | game | port before | port now |
|---|---|---|---|
| `supportsHDR` | 0 | 1 | **0** |
| `msaaSampleCount` | 1 | 4 | **1** |
| `activeColorSpace` | Gamma | Gamma | Gamma (already correct) |
| URP `Tonemapping` | none | Neutral | **removed** |

The game has **no tonemapper**: it runs a custom `GallopRenderer` + `PostImageEffectFeature` with 27
explicit passes (`decoded_windows/RenderPipeline/PostImageEffectFeature.cs`), and there is no
ACES/Neutral/Filmic shader family anywhere in `_dump_oct/shaders/asm/`. URP's Neutral curve maps pure
white to 208 — which matched the port's measured p95 ceiling of 206 against the reference's 254.

⚠️ The per-beat brightness A/B numbers gathered while making this change are NOT trustworthy (the
live self-terminates after ~90 s wall-clock and several sweeps left statics modified). The changes
above rest on the decoded/live-read CONFIGURATION divergence. A clean per-beat re-measurement is
still owed — tracked in `not_working.md`.


## 🔄 REFRESHED 2026-10-03 — the game was re-dumped; read this first
- **The old reference paths are DEAD.** `D:\coding-essentials\project\Il2cppDumperUmamusume\` no longer exists
  (the `decoded/` Android tree and `extracted_1083/` are gone). The toolchain now lives at
  **`D:\il2cppdumper\`** (`WindowsApp\decoded_windows\` = the 2112-file reconstruction, `_dump_oct\` = the
  fresh dump + reports).
- **The previous dump was a DIFFERENT BUILD.** It reported metadata **v29**; the current Steam JP build is
  **v31**. `D:\il2cppdumper\WindowsApp\dump_windows.cs` and `GameAssembly_dump.dll` are stale — any
  type/offset conclusion from them must be re-checked against the fresh dump.
- **Fresh, complete dump (use this):**
  - `D:\il2cppdumper\_dump_oct\artifacts\dump.cs` — **55,516 types**, 2.26M lines, 0 dump errors.
  - `D:\il2cppdumper\_dump_oct\artifacts\global-metadata.dat` — 46.7 MB, v31.
  - `D:\il2cppdumper\_dump_oct\stringliterals.json` — 51,235 authentic string literals (path formats).
- **Live-stage protocol + channel enum + music_id→stage map:** `D:\il2cppdumper\LIVE_STAGE_PROTOCOL.md`.
  Key correction: the channel enum `LiveTimelineKeyDataType` now has **120** values (was 117) — adds
  `ScreenCapture (117)`, `TailMotion (118)`, `Comment (100)`.
- **All-live test sweep + YouTube A/B:** `D:\il2cppdumper\_dump_oct\LIVE_TEST_REPORT.md`
  (**61/62 live shows load**; the only failure is `3180`, whose `.cutt` bundle isn't shipped).
- **How to re-dump:** install **FunnyHoney** as `UmamusumePrettyDerby_Jpn.exe` *and* Hachimi as
  `cri_mana_vpx.dll` (both required — without FunnyHoney the game exits on launch once a DLL is swapped in),
  then the auto-dump build of `Il2CppBrowserDLL` (`D:\il2cppdumper\_autodump`) writes metadata +
  GameAssembly to `%USERPROFILE%`. Run `Il2CppDumper v6.7.46` with **`ForceVersion = 31`**.
- **Testing lives headlessly:** `UmaViewerMain.DebugLiveIdPath` (added this session) reads a music id from
  `%TEMP%\umaviewer_liveid.txt`, so Play-mode cycling can drive any live without a code edit + domain reload.
  Harness scripts: `D:\il2cppdumper\_dump_oct\tools\` (`sweep.py`, `retry.py`, `capture2.py`).
- **Measured remaining gap (1083 vs the official Live Theater capture):** UmaViewer is consistently
  **darker (−10 to −61 luma) and less saturated** in wides and the finale, while peak white matches. So it is
  still the **bloom/grade exposure** item, not a missing protocol/channel/asset. Reference:
  `D:\il2cppdumper\_dump_oct\ref\ref1083_1080p60.mp4` (1080p60, content starts frame 28), pairs in `cmp\`.

## ⛔ WORKFLOW RULES (user-set, non-negotiable)
- **NEVER `git add` / `git commit` unless the user explicitly tells you to.** Do the edits, leave them
  uncommitted, and let the user stage/commit on their own schedule. (User instruction 2026-06-21.)
- **Editing `.shader` files does NOT trigger a C# domain reload** — only a shader recompile, so the running
  live SURVIVES a shader-only `refresh`. Use this to iterate on shaders without losing the live. (C# edits DO
  reload the domain and drop the live + MCP bridge for ~2 min.)
- **Shader `Pass` blocks must put each `#pragma` on its OWN line** — the compact one-line
  `Pass { … HLSLPROGRAM #pragma … ENDHLSL }` form silently fails to compile the passes → "invalid pass index".

Context for the live-stage 1:1 fidelity pass. Authentic values + provenance (decrypted game assets +
il2cpp) live in two trees:
- **CANONICAL reconstruction (use first):** `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\`
  — Windows/Steam build matching our binary; ~1321 fully `[decompiled]` bodies across 13 folders, plus
  `_assets\SHADERS.md` / `MATERIALS.md` manifests and per-folder `NEEDS.md` backlogs. Translate its bodies
  into UmaViewer (adapting to UmaViewer's own base-class layout — they are reference, not drop-in).
  **Shader disassembly:** `_assets\shaders_disasm\*.dxasm.txt` (+ `INDEX.md`) — the 26 in-use live10129
  stage/cyalume/chara/prop/effect/post shaders decompiled to DXBC (DX11) per-instruction assembly via
  `d3dcompiler D3DDisassemble` (UmaViewer already renders with these real compiled shaders — 0 fallbacks
  in-engine, so the look comes from the lighting/post feeding them, not the shader code). cbuffer indices
  map to each shader's `.shaderlab` Properties in order. Confirmed `LightAdd1_UVAlphaMask` = offset+speed·t
  (validates the UVScroll port); confirmed confetti `TransparentEnvMapNoColor` colour = vertexColor ×
  `_MainTex` × `_Color` + small env sheen → **white confetti is a particle START-COLOUR fix in
  `LiveEffectController`, NOT an env-map problem** (corrects the stale gap-doc assumption).
- **Song-1083 visual spec + per-song numbers (Android tree):** `D:\coding-essentials\project\Il2cppDumperUmamusume\decoded\`
  — `Live1083_VisualGaps\`, `DOME_EXTRACTION_1083.md`, `LIVE_POST_AMBIENT_BODIES.md`, `LIVE_BLOOM_PORT.md`,
  `BULB_GLOW_FIX.md`. Offsets differ from Windows; cross-check against `decoded_windows`.

## What changed
### 2026-10-11 (raw chain + ring + gag regression fix) — unpushed-at-time-of-writing items
1. **Bloom/diffusion blur geometry decoded** (`18fdcfe`): the game's tap step is `0.5 × BlurSize`
   **half-res** texels = `BlurSize` full-res px = **`0.25 × BlurSize` quarter-res texels** (the port's RT);
   the old `BlurSize` qtex step × 2 ping-pong iterations was ~8x the game's extent (±96 px vs ±12 px) —
   the "soo blurry" wash. `Iterations` 2→1 (the game runs one H+V pair, HANDOFF.md:33-35). Verified: 3
   identical rechecks, neons defined like the game.
2. **Floor-ring UV time base** (this commit): the authored `uvScrollLight` keys (read live: 9 keys,
   `colorPower` 0/1 step-holds, `scrollSpeedX` −1/−0.8, `mulColor0` white) + the decoded LightContainer
   semantics pin the offset to the **KEY-RELATIVE progress time**, not absolute song time. The port's
   absolute-time base drifted with wall-clock/seek history and cycled the ring blue↔yellow between
   sessions. Now `_UVScrollOffsetX` at t=10.73 = **−2.11** (= −1 × (643.8−517)/60, authored-exact) and
   deterministic.
3. **RAW composite chain** (this commit, "no calibration, pull straight from game"): the layers enter
   program 3 RAW — `r2 = t1` / `r0 = t2` have no scale. The `_Intensity×_BloomScale` (0.9) and
   `_DiffScale` (0.04) multipliers and the `BloomHdrFloor=1.0` prefilter clamp were reconstruction fudges
   from the over-blur era; RETIRED (multiplier 1, prefilter = authored 0.85 on the HDR buffer). The
   game's magnitudes come from its HDR bright-pass and the port's emissives are HDR too (blink LEDs 4.0).
4. **Face-gag regression fixed** (this commit): moving the face-gag marks to the post overlay broke them
   — their `TransparentDistortionCD` shader is a SCREEN-DISTORTION effect that grabs the frame; after
   post it sampled stale/garbage → "no eyes, broken swirl, off colours". `IsPostFxEffect` now matches
   ONLY `emoji` (plain alpha quads, safe after post); `attack`/`piyo` are back in the normal pass where
   the distortion grabs correctly. `wash_b` blink group: its stage root does not exist in the port's env
   bundle (content gap — the wash renders as static geometry) — documented, not name-matchable.

### 2026-10-11 (latest) — bloom composite gate decoded as NOT the threshold; halos restored
"lantern looks better in-game": measured in-engine — fog toggle = zero-pixel no-op; BloomScale
0.09→0.6 = byte-identical frames. Both traced to the composite gate `max(screenForm − T, 0)` with
**T = the bloom threshold (0.8)**: a max-gate can never add light below T, yet the game halos ~0.4-luma
lanterns over dark sky. cb0[151].w is therefore NOT the bloom threshold (cb0[151].xyz comes from the DOF
param block per Hex-Rays). New `GateThreshold = 0` static feeds the composite; prefilter keeps 0.85.
Verified: bulb/neon halos present, r=25 halo 114 vs the game's 121. The old "+53 luma → T=Threshold"
2026-10-08 fix came from the invalidated session and is retracted. Remaining (open, `not_working.md`):
lantern CORE brightness (port 0.75 vs game ≥1.0 — stage-light emissive gap, not bloom), fog toggle inert
on live frames, and the user-reported +20 luma (not reproducible on the current build at the same beat:
74.4 vs the game's 72.5 — suspect stale statics in their session).

### 2026-10-11 — the REAL DOF blur decoded: Gallop/ImageEffects/WeightedBlur (game-accurate now)
The "blur too blurry vs reference" report (bg towers: ref 29.7 vs port 12.4 lapvar) was answered by
finding the shader the 1083 DOF path ACTUALLY runs: `BlurBltMixed` draws with the material at pass+0x118
= `_weightedBlurMaterial` → **`Gallop/ImageEffects/WeightedBlur`**, a family the first extraction missed
(SerializedPass stub error). Re-extracted from `shader_dec.bundle` (LZ4 blocks, carve DXBC) into
`_dump_oct/shaders/asm_dof34/` and decoded: **7 taps at 0, ±1, ±2.5, ±4 step — uniform spatial weights,
each sample premultiplied by its own CoC; avg = Σ(coc·rgb)/Σ(coc); out.rgb = lerp(center, avg, centerCoc);
H pass preserves alpha, V pass zeroes it** (steps unchanged: H=spread/aspect/512, V=spread/288 UV).
`LiveDof.shader` now implements exactly that (downsample averages the CoC; level buffers are
R16G16B16A16 — no-alpha B10G11R11 was another silent killer); `BlurRadiusScale` is back to **1.0**
(the earlier 0.5 calibration is superseded — the extent was never wrong, the kernel was). Also new: a
5-tap variant `SeparableWeightedBlurDof34` (weights 1/1.25/1.5) was extracted — it belongs to the OLD DOF
path, not 1083. Visual re-check on agent side is blocked by the seek/camera non-determinism now documented
in `not_working.md` (seeked frames land the camera inside stage meshes; verify during natural playback).

### 2026-10-11 — gag overlays (emoji + face marks) via a post-DOF overlay pass
**"fix see thru, and emojis got blurred like bg"**: both symptoms had one cause — the gag sprites
(emoji discs, the eye/ear/namida face marks) are transparent quads rendered in the normal forward pass,
so LiveDof's CoC pass sampled the depth BEHIND them (→ blurred with the bg) and queue order, not depth,
let the marks draw over the hands (→ "see thru"). The game draws its overlay work after its post chain
(ScreenOverlayRender sits inside DofDiffusionBloomOverlayPass after the composite); `ref/r_0104.png`
shows emojis crisp over a defocused bg. New `LivePostFxRenderFeature` draws the `emoji`/`attack`/`piyo`
effects explicitly at `AfterRenderingPostProcessing` (registered renderers, layer `LivePostFx`=29,
stripped from every camera mask path so nothing double-draws). Verified at t=104.149: emojis sharp,
eyes occluded by the hands, matching the reference. Pitfalls recorded in `not_working.md`: TagManager
edits on disk don't refresh the running editor (set layers via SerializedObject); `rendererFeatures`
is read-only in URP 14 (append via SerializedObject).

### 2026-10-09 (latest) — HANDOFF: DOF blur still NOT verified against the reference
**Read `not_working.md` §"HANDOFF 2026-10-09 (latest)" first.** Summary: three more DOF defects were found
and fixed after the entry below (CoC alpha channel missing in the B10G11R11 target; CoC depth space is
d/far not far/d; blur extent now taken from the decoded `BlurBltMixed` UV step instead of the undecoded
`maxCoC/2`). **The "measured t=138.04, sharpness 205.6 vs 201.9" claim in the entry below is RETRACTED:
those screenshots were of the menu scene, not the live.** The only verified facts are the CoC readbacks
at t=10.353 (95.7% of pixels were 1.0) and t=41.481 (62.8% sharp / 29.8% fully blurred after the fixes).
The final visual match has not been demonstrated; the open items and measurement traps are listed in
`not_working.md`.

### 2026-10-09 (session this turn) — DOF: the sparse-tap LATTICE, the full-frame blur, and the DebugOverlay crash
Three separate defects, all reproduced in-engine first, all fixed against decoded provenance.

**1. The bright-dot LATTICE across the whole frame (reported artifact; reproduced at MaxCoC=630).**
The blur took its taps at `step = maxCoC / (4 × iterations)` — at the authored 1.75 spread that is a
**26-texel stride** on the 640×360 working buffer. Nine taps 26 texels apart do not blur a 26-texel
neighbourhood; they subsample nine isolated points, so the kernel *passes* the signal at the stride
frequency. That is the lattice, and it is the one failure a blur kernel must not have.
Decoded the real structure: `PrepareDofParam` (RVA 0x4B98C40) writes uniform slot 181 as
`{1/width, 1/height}` — i.e. `cb0[150]` is the **source texel size**, so the game's
`mul r0.xz, cb0[150].xxxx, l(1,0,2,0)` places taps at **±1..±4 texels**. The kernel is NARROW; the radius
comes from running it on successively downsampled levels (`BlurBltDisc`, RVA 0x4B92380, opens by fetching
the `>>1` render target). Rewrote `LiveDof.shader` + `LiveDofRenderFeature` as that per-level chain:
accumulated support `= 4 · step · (2^levels − 1)`, so `step = radius / (4·(2^levels−1))`. At the authored
spread that is **1.25 texels at 6 levels** — dense taps AND the full 315 px radius (verified live:
`levels=6 step=1.25tex reach=315px (want 315px)`). The earlier `/(4·levels)` form was also wrong by a
factor `2^levels/(2^levels−1)` and applied at too few levels (`baseStep=19.69tex` at 4 levels — still a comb).

**2. Full-frame blur (every pixel 100% blurred; the CoC debug view was SOLID WHITE).**
DXBC program 3 is `inv = 1/Linear01Depth` (= `far/d`, a **reciprocal in normalised space**), then
`coc = saturate((inv − planeZ)·scale)`. The port computed this in **metres** (`LinearEyeDepth`, planeZ in
metres) — dimensionally meaningless, and since `inv` runs 1..1125 while a metre-valued `planeZ` was ~28,
`(inv − planeZ)` came out POSITIVE for every pixel, saturating coc to 1.0 **everywhere**. Now all three
terms stay in the shader's own reciprocal space:
`invF = far/focus`; `planeZ = invF + forcalSize·0.5/far` (PrepareDofParam `v30 = forcal·0.5/v11 + v12`);
`scale = 1/(invF·smoothness)` (`v25 = focalDist01·param[64]; 1/v25`). Verified: the CoC map is now a real
depth gradient (black/sharp at the near character → white at the far stage) instead of a white field.

**3. `TargetException: Non-static field requires a target` at `DebugOverlay.cs:151` (every frame).**
`OnUpdatePostEffectDOF` is an **instance** event; the code called `tcField.GetValue(null)`. Now the
overlay resolves the live `LiveTimelineControl` instance and passes it, wrapped in try/catch (it runs
every frame, so a throw here spams the console and buries real errors).

**4. `DebugOverlay` is now READ-ONLY.** It had checkboxes + an F8 handler that set
`LiveBloomRenderFeature.DiffusionEnabled` / `GlobalFogRenderFeature.Active` / `TiltShiftRenderFeature.Active`
at runtime. That is unsafe: the feature statics are re-derived from the timeline every frame, so a toggle
either did nothing or left a stale value that silently corrupted the next measurement. All toggles removed;
F8 now only shows/hides the panel. To disable a feature, change the authored data — not this overlay.

**Measured (t=138.04, port vs the official reference sweep):** sharpness **205.6 vs 201.9** (blur now
matches); A/B with `BlurRadiusScale=0` confirms the blur is doing the work (audience silhouettes visible
without it, washed into the soft gradient with it — as in the reference). **Still open:** the port reads
~35 luma bright (147.9 vs 112.1) and warm-shifted (port G 147.8 vs ref 102.0) — the bloom/diffusion grade,
NOT the DOF. `forcalSize` is authored SIGNED (1083 carries −9.62 at frames 0..304 and −5 at 8253..8328);
it is used as authored and the ramp start stays positive because `invF` (~69) dominates the shift.

---
### 2026-10-08 (session this turn) — working resolution fix + DebugOverlay UI
**Root cause found for t=12.111 "can't see scene"**: DOF's `maxCoC` was computed against display height
(1890 px), but the game works at **640×360**, so `CalculateMaxCoc = spread × 360 = 630 px`. This made
the blur 3× too large, washing the frame unreadably soft (`STAGE 1243 vs ref 210`).

Fix (commits ea0540b, 9ce5e91): added `WorkingWidth=640`, `WorkingHeight=360` statics to
`LiveDofRenderFeature`, updated `OnCameraSetup` to use those dimensions, recalculated blur step as
`maxCoC / (4 × iterations)` (no longer quarter-resolution scaling). Result: t=12.111 now reads `STAGE
1286 → 210` (matches ref); t=56.338 remains correct (`CHAR 2184 vs ref 747`).

Also added **DebugOverlay** runtime debugging UI (script + F8 toggle, commit 8ba783a + typo fix 9ce5e91):
toggle whole overlay per-feature toggles ON/OFF check active parameters persist via PlayerPrefs. Use
it to debug DOF/bloom/fog states interactively while checking what's active and what parameters are set.

---
- **Black-frame bugs FIXED (2026-10-08) — t=55.0 now renders (was mean 3–6, ref 84)**: (1)
  `LiveTimelineControl.AlterUpdate_PostEffectBloomDiffusion` passed `diffBright=0` when the diffusion layer
  was off; the composite's colour op runs on the final frame regardless, so `c*0 → luma 0 → 0.5+K*(0-0.5)=0`
  blacked every pixel. Now identity (1.0) when off; the layer is zeroed separately (`ZeroLayer`). (2)
  `PostVigMask` used `smoothstep(1.0, 1.0, x)` — the authored offsetParam can be negative (t=55:
  `(-0.010,-0.520)`), saturating `inner` to 1.0 on both axes; a degenerate smoothstep is NaN in HLSL and
  `NaN×0 = NaN` survives every downstream multiply. Replaced with a guarded division (`SafeSmoothstep`).
  (3) `LiveBloomRenderFeature` now uses THREE material instances (bloom/diffusion/composite) — `Material.SetFloat`
  is CPU-immediate and not CommandBuffer-recorded, so one shared material made every blit read the final
  uniform state (the bloom prefilter ran with the diffusion threshold). Verified: t=55 mean 4.5 → **70.6**;
  `diffBright=1.00` now flows to the composite. Also found: `Director.isExit=true` (set by `ExitLive()`) makes
  `Update()` return immediately — timeline/camera/seek silently stop applying and captures go byte-identical;
  check that private field when captures freeze. Details + provenance in `not_working.md`.
- **GROUND TRUTH from the running game (2026-10-06)**: the desktop-injection bridge into the real game
  process (`mcp__Game__*`) is confirmed working. A live `Gallop.Live.Director` with the 1083 worksheet was
  found in-game and **every authored post-effect channel was dumped straight from the game's memory** —
  DOF (50 keys), BloomDiffusion (23), PostFilm ×3 (151/92/78), RadialBlur (14), TiltShift (8), GlobalFog (74),
  Exposure (1, disabled), ToneCurve (1, disabled), ColorCorrection (3), Fade (3). Re-runnable dump:
  `C:\Users\Lenovo\AppData\Local\Temp\mcp\dump_authored_full.py` (+ `authored_1083_full.json` /
  `authored_1083_extra.json`). **Key outcome: the port's decoded values were already correct** — the in-game
  dump matches the earlier in-engine extraction exactly (DOF k[23] f=3364 spread 0.50/forcalSize 25, tilt
  shift mode=None at 3357, bloom 0.85/10/Screen). It also **refutes a proposed "align bloom to the ctor
  defaults (0.25/0.75/1.0/Add)" change**: those are pre-timeline defaults that the first authored key
  (frame 0) overwrites with 0.85/10/3/Screen. `live_bloom_config.json` stays as-is. Field offsets and the
  method are in `not_working.md` §"GROUND TRUTH DUMPED". Also confirmed: DOF keys are step-hold
  (`interpolateType=0` everywhere in this song) and `attr=0x50000` = ENABLE_DOF|USE_LOOKAT (focalPoint
  unused); Exposure/ToneCurve disabled song-wide (neutral grade correct); fog is a bright-blue HEIGHT fog
  (0.24,0.267,1.0) @ hDens 0.04–0.05 — authored, so `FogDepthDim=1.0` is right.
- **Corrected-seek capture harness (`cap_fixed.py`)**: the old `cap_all.py`/`cap_layers.py` used the bare
  `_liveCurrentTime = t` assignment that `Director.Update` overwrites from the audio clock. The new harness
  seeks via `seek.py` (audio clock + slider + sync flag) and **asserts the readback before every render**,
  refusing to write a frame whose readback is wrong. First full 147-frame re-capture re-run with it;
  spot-check at t=56 confirms the measurement is now real (see `not_working.md` for the t=56 numbers).
- **Bloom**: faithful **TWO-LAYER** reconstruction of the game's `Gallop/ImageEffects/Rich/PostDiffusionBloom_Rich`
  (the Diffusion+Bloom path of `DofDiffusionBloomOverlay`) — `LiveBloom.shader` + `LiveBloomRenderFeature.cs`,
  registered on `UMAUniversalRenderPipelineAsset_Renderer.asset`, enabled in `Director.SetupLivePostProcessing`,
  disabled in `ExitLive`. Live-scoped. **REWRITTEN 2026-06-23** (see the dedicated bloom section below): was a
  single-layer Screen FastBloom with the wrong 9-tap kernel + an `IntensityScale 0.35` fudge; now BLOOM (tight)
  **plus** DIFFUSION (wide soft glow, the soft-skin/atmosphere the official frames have and UmaViewer lacked),
  the game's exact 9-tap kernel, and a bounded composite. Verified instruction-by-instruction from the decoded
  DXBC + 1083's `.cutt` track (`scratchpad/step0_bloom_groundtruth.md`).
- **In progress**: lantern stage-shader lighting (R2), fireworks effect subsystem (R3).

## Hardcoded values generated by Claude — verify / tune HERE
Legend: **✅ authentic** (extracted from game data) · **🔧 tuned / implementation choice by Claude** (NOT directly
from the game — first candidates to revisit) · **⚠️ pre-existing** (was in the project before this work; flagged).

### Emoji/dark-gag WASH + "too bright" — bounded composite (FIXED the wash) + the deeper stage-darken gap (2026-06-24)
**User-reported (frame-by-frame vs `D:/ppap/frames`):** the dizzy-emoji close-up (≈f6533, official frame_6557) blows
to WHITE in UmaViewer; the game isolates the lit char on a DARK stage (official mean 0.271 / 52% shadow; ours was
mean 0.911 / hi 0.79 / 0% shadow). Root-caused in-engine, two independent causes:
1. **My own additive `scene+glow` bloom (Phase A) was washing** — the wide diffusion lifted every midtone. **FIXED:**
   reverted to the DECODED **bounded** composite `max(scene, screen(scene²·gate, saturate(glow)))` (DXBC program 3),
   reconciled for HDR (gate uses `min(scene,1)`; the `max` preserves genuine HDR source pops). Verified: the gag
   wash dropped **0.911/hi0.79 → 0.704/hi0.27** (no blowout), and HDR sources still pop (hi 0.27 at a frame WITH
   sources). See the composite section below — this SUPERSEDES the additive note.
2. **The stage doesn't DARKEN during dark sections — FIXED 2026-06-25 (BgBL ambient `× power`).** The deeper gap was
   the **BgColor1 "BgBL" (ambient) group**. **IDA-CONFIRMED mechanism** (dispatcher `AlterUpdate_BgColor1` RVA
   `0x49D1690` + consumer `UpdateBgColor1` RVA `0x49C4860`): the ambient = `key.color × key.power` (the multiplier is
   `colorPower`, sourced from `key.power` @ key+0x40 — NOT `key.scale`; verified by the exact struct-build offsets).
   The earlier CLAUDE note said `× intensity` — it's **`power`**. BgBL @f0: color `(0.915,0.676,0.531)`, power **0.32**
   → ambient `(0.293,0.216,0.170)` (≈3× dimmer than the raw colour UmaViewer was applying). **FIX:** the dispatcher
   now sets `updateInfo.colorPower = key.power` (both branches, interpolated) and the ambient path passes
   `color × colorPower` to `OnUpdateBgColorAmbient` → `StageController.SetStageAmbientColor` writes the dim `_AmbientColor`
   (the game's `_BrightColor`/153 → our `_AmbientColor`) AND derives `StageAmbientScale = saturate(lum/AmbientEmissionRef)`
   from the **dim** lum, so the emissive blink LEDs dim in dark sections too. `AmbientEmissionRef` recalibrated
   **0.7 → 0.22** (the ×power festival lum; live-tunable static) so festival keeps `StageAmbientScale≈1` (LEDs pop)
   while the gag drops. **VERIFIED in-engine:** gag f6533 `hi% 0.79→0.017` (white-blowout GONE), `mean 0.911→0.514`,
   `shadow 0→11%`, `StageAmbientScale 1.0→0.43`; festival f6953 **un-regressed** (`StageAmbientScale=1.0`, LEDs/lanterns
   pop, vibrant — `bgbl_fest_after_f6953.png`). The gag is still brighter than official (0.514 vs 0.271 — the residual
   floor/emission is a linear festival↔gag trade-off; 0.22 favours festival). **OPEN follow-up:** the CHAR bgColor1
   branch (`sub_1849C50F0`) is IDA-confirmed to ALSO `× colorPower` — the dispatcher now sets `colorPower` but the char
   consumer (`OnUpdateBgColor1`) doesn't yet apply it (chars look fine → 1083 char `power` likely ~1.0/subtle).

### Bloom composite — ARCHITECTURAL HDR PIPELINE (2026-06-24, the highlight-POP fix)
**Root cause of "no bright-source pop" (the dominant remaining gap vs `D:/ppap/frames`):** the official pops LEDs/
lanterns/eye-shine to white cores everywhere (`hi`=pixels>0.85 ≈ 0.03-0.18 per frame); UmaViewer had ~0. The blink
system already drives the sources HDR (`LedEmissionGain` 4 on LED sprites → `_BlinkLightColor` 4.0; `BulbSteadyGlow`
1.3 on globe/wash `_AddColor`), but the **`LiveBloom.shader` composite was LDR-designed and CRUSHED them before the
tonemap.** Old: `c = ScreenB(scene, saturate(glow))`. For an HDR `scene>1` that is `scene + glow·(1−scene)` with
`(1−scene)<0` → it *reduces* a 4.0 source back toward ~1.0, and `saturate(glow)` clamps the halo. So HDR sources
reached the URP tonemap (Neutral) pre-crushed and nothing popped.
**FIX (`FragComposite`) — UPDATED 2026-06-24 to the DECODED BOUNDED composite (the additive version washed close-ups):**
`sceneG=min(scene,1); sg=saturate(glow); c = max(scene, sceneG²+sg−sceneG²·sg)` — i.e. `max(scene, screen(scene²·gate,
saturate(glow)))` (DXBC program 3), reconciled for our HDR scene: the gate uses the LDR-clamped scene (the game's
normalized buffer) so glow only fills BRIGHT areas, and the final `max` preserves genuine HDR sources (scene>1 pop
through unchanged). This CANNOT wash midtones (for midtone 0.5 with no nearby source, `screen(0.25,~0)≈0.25<0.5 →
max=0.5`, unchanged) — unlike the earlier additive `scene+glow`, whose wide diffusion lifted every midtone and blew
the dizzy-gag close-up to white. **Verified: gag wash 0.911/hi0.79 → 0.704/hi0.27; HDR sources still pop (hi 0.27 at
a frame with sources at 4.0).** The 1.0 bloom bright-pass floor (`BloomHdrFloor`) gates the tight bloom to >1 sources.
Tonemap = Neutral (A/B'd: ACES darkened/crushed/over-saturated — away from the official). Magnitude via `BloomScale`/
`DiffScale`. (History: the LDR `ScreenB(scene,saturate(glow))` CRUSHED HDR sources to ~1 — hi≈0; the additive fix made
them pop but washed midtones; the bounded composite pops AND can't wash — the authentic behaviour.)
- **⚠️ CALIBRATION METHODOLOGY (these pitfalls silently corrupt in-engine A/B — learned the hard way 2026-06-24):**
  (1) **Capture into an HDR float RT (`ARGBHalf`), NEVER `ARGB32`** — rendering the live cam to a non-HDR target
  changes the URP pipeline (HDR off) → false `hi=0`. (2) **Freeze with `Time.timeScale=0`, NOT `Director._syncTime=
  false`** — the Director re-enables sync every `Update`, so `_syncTime=false` drifts the frame between MCP calls →
  every "frozen" sweep row is a DIFFERENT frame (invalid). `timeScale=0` is a true hold (verified stable). (3) Project
  is **Gamma** colorspace → the raw float capture IS display-space; compare directly to the official sRGB PNGs (no
  linear→sRGB conversion). (4) `hi`/`shadow` are **resolution-dependent** (the bloom blur is in /4-RT-texel units, so
  its screen extent scales with capture size) → always measure at **1080p** (the official's res). (5) Official
  `frame_N ≈ _currentFrame N-24`, but the +24 only lines up at SLOW sections; fast-cut sections drift to a different
  camera cut (so a single mismatched-shot metric ≠ a rendering gap — confirm composition before concluding).

### Bloom — TWO-LAYER PostDiffusionBloom_Rich reconstruction (REWRITTEN 2026-06-23)
**Root cause it fixed (user symptom "character skin/toon + overall color"):** the game's live glow is `PostDiffusionBloom_Rich`
= **two** blurred layers — a tight **BLOOM** (threshold 0.79-0.85, intensity 10, blur 3-4) **plus** a wide
**DIFFUSION** soft glow (low threshold 0.10-0.20 → catches midtones/skin, blur 1-5.1). UmaViewer had only the single
bloom → characters read harder/flatter than the soft official frames. Now both layers, the game's **exact 9-tap kernel**
(`0.204164` center / `0.180174` / `0.123832` / `0.066282` / `0.027631` — from DXBC programs 1&2, NOT the old
`0.227/0.195/...`), and the HDR-additive composite (see the ARCHITECTURAL HDR PIPELINE section above — this
SUPERSEDES the earlier `max(scene, screen(scene², saturate(glow)))` description; the shipped composite is
`scene + glow`). The old additive-screen ×intensity-10 BLEW OUT the frame; the gated 1.0-floor bloom + HDR-additive
composite + Neutral tonemap pops sources without washing.
- **Driver:** `AlterUpdate_PostEffectBloomDiffusion` (`LiveTimelineControl`) now forwards the FULL key — bloom AND
  diffusion (`diffusionThreshold/BlurSize/Bright/Saturation/Contrast`, `bloomDofWeight`) — to
  `LiveBloomRenderFeature.SetParams` (it previously DROPPED the diffusion fields). The 1083 track (23 keys) is the
  authoritative source (extracted_1083/son1083_camera.full.json); `LiveTimelineKeyPostEffectBloomDiffusionData`
  already deserialized all fields.
- **Fallback:** `StreamingAssets/live_bloom_config.json` updated to 1083's frame-0 key (0.85/10/3/Screen + diff
  0.10/5.1) — pre-first-key only; the track drives from frame 0.
| value | classification | notes |
|-------|----------------|-------|
| BLOOM threshold 0.79-0.85 / intensity 10 / blur 3-4 / blend 0=Screen / dofWeight 1 | ✅ decoded | 1083 `postEffectBloomDiffusionKeys` (per-key, animated) |
| DIFFUSION threshold 0.10-0.20 / blur 1-5.1 / bright 1.0 / sat 1.0-1.1 / contrast 1.0 | ✅ decoded | same track; the colour-op is near-identity for 1083 (so NOT the skin-tone driver — the *missing layer* was) |
| 9-tap blur kernel `0.204164/0.180174/0.123832/0.066282/0.027631` | ✅ decoded | DXBC `PostDiffusionBloom_Rich` programs 1&2 (VERTICAL/HORIZONGAUSS) |
| **`LiveBloomRenderFeature.BloomScale` 0.09 / `DiffScale` 0.04** | 🔧 reconstruction scale | maps the authentic glow magnitude onto our composite (split from the old single `GlowScale 0.06`). BloomScale is the tight-source pop (gated by the 1.0 bright-pass floor so it pops LEDs/lanterns WITHOUT lifting midtones); DiffScale is the wide soft-glow veil (low so it only shadow-fills). CALIBRATED to `D:/ppap/frames` at **1080p** (see methodology pitfalls above). Authentic RELATIVE animation preserved; these are the magnitude levers — NOT the blend. |
| **`BloomHdrFloor` 1.0** | 🔧 reconstruction — ⚠️ now SUSPECT | floors the tight-bloom bright-pass threshold so the bloom catches only HDR sources (>1). That reasoning came from the (wrong) HDR-additive composite. With the composite now decoded as subtractive-gate + screen, this floor is a candidate band-aid — re-evaluate it together with `BloomScale`/`DiffScale` in the same re-tune. |
| `IntensityScale` 1.0 | 🔧 neutralized | the old 0.35 over-bloom fudge is GONE (the gated-floor + HDR-additive composite + Neutral tonemap contains intensity 10) |
| `iterations` 2 | 🔧 tuning | separable-blur ping-pong per layer; spread mostly from blurSize |
| `blinkEmissionGain` 1.0 | ✅ authentic | HDR multiply on the driven blink colour (`BlinkLightController`); 1.0 = no lift |
| dimmer = white | ✅ | `PostDiffusionBloom_Rich` final ×`_DimmerColor` |

### Bloom shader/feature internals — `LiveBloom.shader` / `LiveBloomRenderFeature.cs`
| value | classification | notes |
|-------|----------------|-------|
| quarter-res downsample `desc.width/height / 4` (`OnCameraSetup`) | 🔧 | bloom RT resolution; game DownSample factor unconfirmed |
| bright-pass `max(c - _Threshold, 0)` (SUBTRACTIVE; `FragPrefilter`) | ✅ DECODED 2026-10-05 | Straight subtraction — no division. A scan of **every** extracted program in this shader (`_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.*.txt`, 139 programs) finds **no div/rcp in any of them**, and the only `max` gate in the composite chain (program 3) is subtractive. The previous `max(br - T, 0)/max(br, 1e-4)` "hue-preserving" normalisation was INVENTED (documented as "compiled/unreadable"); it is not in the binary. Applied per chain (tight bloom at `BloomThreshold`, wide diffusion at the much lower `DiffusionThreshold`). |
| 4-tap box weight `0.25` (`FragPrefilter`) | 🔧 | standard box downsample |
| gaussian kernel `kW[5] = {0.204164, 0.180174, 0.123832, 0.066282, 0.027631}` (`BlurDir`) | ✅ decoded | DXBC `PostDiffusionBloom_Rich` programs 1&2 (HORIZON/VERTICALGAUSS) |
| **composite = decoded program 3** (`FragComposite`) | ✅ DECODED 2026-10-05 | Transcribed line-by-line from `PostDiffusionBloom_Rich.3.txt` (ps_4_0). See §"Bloom composite — decoded" below. The previous "HDR-additive `c = scene + glow`" and the comment claiming the game "SCREENs then LERPs by a mask with no scene² gate" were both WRONG (documented as "unreadable"): the DXBC **has** a scene² term (`c2 = c*c`) and blends the diffusion with `mad/mad`, not a screen. |
| `renderPassEvent = BeforeRenderingPostProcessing` | 🔧 | runs before URP's grade |

### Bloom composite — DECODED from DXBC (2026-10-05), replacing two wrong "unreadable" guesses
**Source:** `D:/il2cppdumper/_dump_oct/shaders/asm/Gallop__ImageEffects__Rich__PostDiffusionBloom_Rich.3.txt`
(DXBC `ps_4_0`). 1083 uses draw type **4 = Diffusion + Bloom** (`DofDiffusionBloomOverlayParam._useDofDiffusionBloomType`),
so program 3 is the authentic 1083 composite. `t0` = scene, `t1` = bloom layer, `t2` = diffusion layer.

Decoded instruction stream, translated 1:1 (`r0` = working colour):

```
r0 = diff                                  ; sample_b t2
r1 = 1 - r0 * cb0[139].y                   ; mad  (139.y = diffusion blend weight)
r2 = scene                                 ; sample_b t0
r3 = 1 - r2
r0 = r0 * cb0[139].y + r2                  ; mad  -> r0 = scene*D + diff*D
r1 = 1 - r1 * r3
r1 = r1 - r0
r0 = cb0[163].w * r1 + r0                  ; mad  (163.w = bloom blend weight)
r1 = r0 * r0                               ; <<< the scene² term the old comment denied
r2 = bloom                                 ; sample_b t1
r3 = r0*r0 + r2
r1 = r3 - r2 * (r0*r0)                     ; bloom SCREENed over the diffusion result
r1 = r1 - cb0[151].w                       ; <<< subtractive bright-pass gate
r1 = max(r1, 0)
r0 = max(r0, r1)
r1 = r0 * cb0[151].x                       ; brightness
r0.w = dot(r1, luma(0.2125,0.7154,0.0721))
r0 = r0 * 151.x - r0.w
r0 = 151.y * r0 + r0.w                     ; saturation about luma
r0 = r0 - 0.5
o0 = 151.z * r0 + 0.5                      ; contrast about 0.5
o0 *= cb1[1]                               ; _DimmerColor
```

Simplified to what is implemented in `LiveBloom.shader`:

```
D = _DiffBlend;  a = diff*D;  s = scene*D + a;  b = 1 - diff*D;  c = 1 - b*(1-scene)
c = s + _BloomBlend*(c - s)                      // diffusion blended over scene (mad/mad)
c2 = c*c;  d = c2 + bloom - bloom*c2             // bloom screened over that
c = max(c, d + max(c - _Threshold, 0))           // subtractive gate
c = 0.5 + _DiffContrast * ((luma + _DiffSat*((c*_DiffBright) - luma)) - 0.5)
c *= _DimmerColor
```

**Three concrete corrections this makes to the shipped shader:**
1. The diffusion is **blended** (`mad/mad`), not screened — and the composite **does** contain a `c²` term
   (the previous comment asserted the opposite and removed the gate on that basis).
2. The bright-pass is **subtractive** `max(c - T, 0)`, applied at composite — there is no division
   anywhere in the shader (so the prefilter's `/max(br,1e-4)` normalisation was invented).
3. The colour op runs **brightness → saturation → contrast** on `c*_DiffBright`, not on `c`.

**Constant mapping** (DXBC slot → name), cross-checked against `DofDiffusionBloomOverlayParam`:

| DXBC slot | name | note |
|---|---|---|
| `cb0[139].y` | `_DiffBlend` | diffusion layer weight |
| `cb0[163].w` | `_BloomBlend` | bloom composite weight |
| `cb0[151].x` | `_DiffBright` | colour-op brightness (bloom intensity folds in here) |
| `cb0[151].y` | `_DiffSat` | saturation |
| `cb0[151].z` | `_DiffContrast` | contrast about 0.5 |
| `cb0[151].w` | `_Threshold` | subtractive bright-pass floor |
| `cb1[1]` | `_DimmerColor` | final multiply (white) |

`_BloomScale`/`_DiffScale` remain **reconstruction scales** (the decoded arithmetic is intact; only the
magnitudes are scaled, because the game's bright-pass runs over a wider HDR range than this target).

**VERIFIED IN-ENGINE (2026-10-05), order-controlled A/B** — the shader was swapped between the committed
(additive) and decoded versions with a **live reload before each variant**, alternating old/new/old/new so drift
cancels. Two reloads per variant agreed to ±0.6 luma. Measured on `CameraTimeline1` @1080p, BT.709 luma, vs the
official reference (`MEASUREMENT_1083.json` targets):

| t | committed (additive) | decoded (program 3) | note |
|---|---|---|---|
| 30 s | 69.1 → **−26.6** | 69.2 → **−26.5** | unchanged |
| 73 s | 78.0 → −0.1 | 88.1 → **+10.0** | worse (over-bright) |
| 140 s | 100.9 → −53.6 | 123.5 → **−31.0** | **improved by 22.6** |

MAE 26.8 → 22.5. So the decoded arithmetic is a **net improvement driven by the finale**, at the cost of the
mid-song frame. `BloomHdrFloor` was re-tested and is **load-bearing** (setting it to 0 over-exposes the
midtones by ~+56 luma), so the earlier "suspect band-aid" note was wrong — it is not a band-aid.

**Still open:** (a) t30/t73 remain −26/+10 off, so something else dominates those frames — most likely the
stage emission / lighting, not the bloom composite; (b) the two blend weights `cb0[139].y` / `cb0[163].w` are
**not decoded** (there is no explicit `BloomBlend`/`DiffusionBlend` field in `DofDiffusionBloomOverlayParam`);
this port passes `_BloomBlend`/`_DiffBlend` = 1.0, and the decode constrains only their *product* (= 1), so a
re-tune of these two is the next lever if the mid-song over-brightness matters.

**Open follow-up:** the previous 0.09/0.04 were calibrated for the (incorrect) additive composite; they still
perform best on the decoded one (a sweep of 0.001–1.0 was strictly worse), but the two blend weights above are
the untuned parameter.

### Pre-existing grade in `Director.SetupLivePostProcessing` (NOT generated by Claude — flagged)
| value | classification | notes |
|-------|----------------|-------|
| `ColorAdjustments` postExposure `0`, saturation `0`, colorFilter `white`; `Tonemapping` Neutral; `Vignette` smoothness `0.4` | ✅ NEUTRALIZED 2026-06-04 | Was eyeballed postExposure 0.15 / saturation +6 / warm filter (non-authentic — washed the frame). The game **disables** `ExposureParam`/`ToneCurveParam`/`ColorCorrectionParam` (`IsEnable = 0`, Saturation = 1), so the base grade is now URP-neutral; the only authentic grade is bloom + the PostFilm vignette (`ApplyPostFilm`). `_baseColorFilter` + the Monochrome lerp base were neutralized to match. |

### Transition FX (box/star/horseshoes) — TINTED navy (were solid white)
The "washed white" frames were the **transition_box / _star / _horseshoes** objects. Root cause (verified by
extracting the atlas + reading mesh UVs): each transition mesh's UVs **collapse to a single pure-white texel**
of `tex_env_live10129_000` (UV ≈ (0.997, 0.067) = RGBA 255,255,255) — they are solid shapes meant to be
**tinted** via `_MulColor0` (shader `Gallop/3D/Live/Stage/DefaultNoAmbient` = `_MainTex × _MulColor0 ×
vertexColor`). The game renders them dark NAVY (the "音がでない" starfield backdrop), but they carry **no
colour track** and only a static `RendererController`, so UmaViewer left `_MulColor0 = white` → solid white
(then bloom made it worse). Fix (`StageController.InitializeStage`): tint each transition object's instanced
`_MulColor0` — `TransitionTint (0.10,0.13,0.27)` for box/horseshoes (backdrop navy), `TransitionStarTint`
for stars. Both tunable constants at the top of StageController. (NOT a texture bug — the texture is correct;
it's the missing runtime tint. Do NOT disable these objects.) **`TransitionStarTint` RETUNED 2026-06-20 (user
#15): `(0.05,0.07,0.18)` → `(0.30,0.33,0.42)`** — the old navy was nearly the background colour so the gag
stars read as dark blobs; the game shows them as a light blue-grey (verify whiteness on replay + adjust).
**STILL OPEN from #15:** the diagonal STRIPES in the gag backdrop are missing in UmaViewer — needs in-engine
investigation of the transition meshes (which mesh carries the hatch pattern, or if a stripe object is hidden).

### Effect lifecycle (emoji float vs firework burst) — EDGE-TRIGGERED show/hide + NEXT-KEY interpolation (FIXED 2026-06-20)
Two independent bugs made the gag emojis (`eff_live_son1083_emoji_*`) misbehave; both now fixed.
**(1) Show/hide — edge-triggered (authentic).** `LiveEffectController.Drive` mirrors the decoded
`Effect.Update` (0x498F0E0): an effect EMITS exactly while the CURRENT key's PLAY bit (0x80000) is set, and is
`Stop(StopEmittingAndClear)` + `SetActive(false)` the instant the current key is non-play (rising edge → `Play()`
once; falling edge → stop). NO clusters / glide-machinery / fade-tail — those were invented and caused the
"lingers too long" + bazooka-confetti 30s leak; removed.
**(2) Float motion — interpolation must gate on the NEXT key (the actual "stuck" fix).** The emoji prefab is a
**static billboard composite**: in-engine all 6 sub-particle-systems (`face`/`eye`/`eye2`/`ear`/`ear2`/`top`)
have `startSpeed=0`, `simSpace=Local`, `maxP=1` — they pin to the emitter origin and do NOT self-propel. So
the visible float can ONLY come from the root transform = the timeline key offsets. **This corrects the stale
"emoji motion comes from the prefab particle system" assumption — it does not; the prefab is static.** The
1083 emoji ENTRY play keys carry `interpolateType=None`, while their destination keys are `Curve` (e.g. group
10 window B: k6@6386 None `(-0.47,-1.49,3.40)` → k7@6601 Curve `(1.47,0.41,3.40)`). This engine interpolates
the curKey→nextKey segment by the **NEXT key's** `interpolateType` (decoded factor fn `sub_1849F7980` reads
`a2`=nextKey's `+0x18`; `CalculateInterpolationValue` does `switch(nextKey.interpolateType)`; **every other
channel** gates on `…Data2.interpolateType != 0`). `AlterUpdate_Effect` mistakenly gated on `cd.interpolateType`
(the left/None key) → factor always 0 → SNAP → the emoji was **held at the entry key for the whole window
("stuck" ~3.6s)**. Fix = `cd` → `nd` in the `effT` gate. Verified deterministically via `CalculateInterpolationValue`
on the real keys: OLD gating held `(-0.47,-1.49,3.40)` for all of frames 6386→6600; NEW ramps t 0.00→0.99 →
position floats `(-0.47,-1.49,3.40)`→`(1.46,0.40,3.40)`. Camera-owned (`owner=Camera`) parents to the live
camera, World-owned to the stage root. NOTE: particles don't simulate in a single static `Render()`; and
`Director.instance` (used by `ResolveOwner`) can be null in a paused/seek editor state — set it before any
isolated `AlterUpdate_Effect` probe, and re-`Get<>()` on a torn-down bundle can spuriously fail (harness
artifact, not a runtime bug).

### Live sky / background — dark night clear (was washing in up-shots)
The live ran with Unity's bright **Default-Skybox** (`camera.clearFlags = Skybox`) and **no bg-dome** mesh
(`pfb_env_live_cmn_sky_cloud000` isn't loaded), so tilting the camera up filled the frame with a bright
daytime sky that the bloom washed to pale. Fix (`Director.InitializeCamera`): live cameras now
`clearFlags = SolidColor`, `backgroundColor = (0.03,0.03,0.06)` (🔧 dark night blue — tuning, not a decoded
value; the BgColor timeline can still override it). This flat colour is only a *safety backdrop behind* the
real dome (below) — it shows through the dome's open floor in steep down-shots.

### Live sky dome — VERIFIED already rendering correctly (no code change; 2026-06-05)
The night-sky DOME `pfb_env_live_cmn_sky005` **does** spawn and render the authentic baked gradient — settled
by **in-engine measurement**, not docs. It is instantiated as a child of `controller000(Clone)` via the
StageController's `_stageObjects` (a cross-bundle PPtr to the separate common-sky bundle; the controller
bundle itself contains no sky object, which is why an offline single-bundle scan looked like it was missing).
The mesh is `isReadable=False`, so CPU `mesh.colors` reads **0** — but that only blocks CPU access; the **GPU
renders the baked per-vertex gradient**. Verified by a sky-layer-only probe camera (no post): zenith samples
**(0.012, 0.016, 0.067)** = pixel-exact match to the decoded navy `#030411` (`DOME_EXTRACTION_1083.md`); the
cloud layer `pfb_env_live_cmn_sky_cloud000` also renders. So the dome was **never the problem** — the old
"flat beige" was the warm post-grade washing the dark dome in up-shots, since NEUTRALIZED (§ grade above).
Do NOT add a runtime dome-spawn / vertex-colour-injection: it's unnecessary and, with a hardcoded sky id,
would spawn a wrong second dome on non-sky005 stages. (An earlier `StageController.ApplySkyBackdrop` attempt
was written, proven redundant by the probe, and reverted.)

### R2 Lanterns — FIXED via `_AddColor` route (was NOT glowing; superseded the "no code change" claim)
The paper-lantern GLOBES (`paper_lantern_a_*`, `paper_lantern_bc` bodies) use `Gallop/3D/Live/Stage/Default`,
which DECLARES `_BlinkLightColor` but its fragment IGNORES it (only `_MainTex × _AmbientColor + _AddColor`).
`BlinkLightController.ResolveColorProperty` was picking `_BlinkLightColor` for them → a silent no-op, so the
globes stayed dark (verified in-engine 2026-06-05: `_AddColor=(0,0,0,0)`) while only the LED sprites in front
lit. Fix: `ResolveColorProperty` now routes the driven blink colour to **`_AddColor`** for non-beam lights
whose shader is NOT a LightBlink variant (`shaderName.Contains("Blink")` gate) and that expose `_AddColor` —
i.e. exactly the Default-shader globes; LED sprites/panels/kantou (LightBlink) keep `_BlinkLightColor`.
Verified: the globes now receive the animated blink colour on `_AddColor` and the lantern garland glows warm
in time with the rig — wide stage shots now match `Live1083_VisualGaps/2_stagewide_game.png`. (decoded
`Live1083_VisualGaps` #3 / `BULB_GLOW_FIX` lantern note.)
**EXTENDED 2026-06-23 (user: "paper_lantern doesn't light up" + "swing_washlight not shown"):** two follow-ups.
(1) **WASH FIXTURES were dark** — `swing_/arm_/stand_washlight_*` (under blink root `…blinklight_wash_a/b_000`)
use the same `Default` shader but their group name contains "wash" → `_isBeamLight=true` → `ResolveColorProperty`
routed them to `_MulColor0`, which `Default` LACKS → silent no-op → `_AddColor=(0,0,0,0)` (dark). Fix: the
`_AddColor` route now fires for **any** material that HAS `_AddColor` and NOT `_MulColor0` (and isn't a Blink
variant), regardless of `_isBeamLight` — so the wash fixtures get driven (authentic **green** wash colour
`(0.31,0.90,0.16)`); real `LightAdd1` beams (which HAVE `_MulColor0`) keep the beam path. (2) **TOO DIM to glow**
— `BulbSteadyGlow` raised **0.5 → 0.9**: at 0.5 the globe/wash `_AddColor` peaked ~0.5, below the bloom
bright-pass (~0.85), so they tinted but never bloomed; 0.9 pushes `color0` (peaks ~1.0) past the threshold so the
lantern garland AND green wash fixtures GLOW (the contained two-layer bloom keeps it from washing). Verified
in-engine: garland glows warm orange, green washlights now prominent (`Assets/Screenshots/lantern_wash_glow09.png`).

### Spotlight3d follow-spot beams — ENABLED as diagonal aerial beams (FIXED 2026-06-20; was the "pink sheet")
**FIXED (`_spotlight3dRender = true`).** The user pointed at the purple/magenta X-crossing aerial beams and asked
to make them 1:1. Those ARE the `spotlight3dList` rigs (the only authored beam channel — laser/wash/lightShafts/
volumeLight all empty/inert, re-confirmed by the beam-light workflow). The root cause of the "giant pink sheet"
was NOT scale: the rig mesh is actually a tall thin BEAM **(1.9 × 15 × 0.9)**, but the generic `BillboardController`
ran `LookRotation(dir, camera.up)` every LateUpdate → it **zeroed the authored z-roll** (the beam's diagonal
direction) and faced the 15u card flat at the camera = a diagonal slab. Fix (`StageController`):
`InstantiateSpotlightRig` now **disables the rig's `BillboardController`**, and `UpdateSpotlight3d` drives rotation
itself = **billboard + the authored z-roll** (`rig.rotation = camera.rotation × Euler(0,0,−rotation.z)`) when the
key's billboard bit is enabled (`IsEnabledBillboard`, i.e. NOT the 0x10000 ATTR_DISABLE_BILLBOARD), else the full
authored world rotation. Verified in-engine at f1400 (spot_test4: the 3 rolls **−53.48 / +40.82 / −39.96** render
as crossing diagonals). **Authentic data:** colour **warm (1.0, 0.612, 0.467)**, colorPower **0.25–0.72**, active
only **t≈21.7–41.7s** (f1301–2500). So the faithful beams are **SUBTLE + warm** (bloom lifts them) — NOT the bright
purple of the reference clip (that's bloom + a brighter section, or a grade; the timeline colour is the source of
truth). 🔧 `Spotlight3dIntensity = 1.0` (authentic, no boost) is a taste knob to make them more prominent if
wanted. (Below = the earlier port note.)

### Spotlight3d follow-spot beams — (original port note, superseded above)
The env `pfb_env_live_cmn_spotlight3d_controller000` carries **3 follow-spot rigs** (additive `LightAdd1`
billboards, ~11–13u, `BillboardController`-faced). They were spawned INACTIVE because, undriven, they sat at
origin with `_MulColor0=white` → the stray grey blob. Now the authentic **`spotlight3dList`** channel is
ported (`LiveTimelineKeyDataType.Spotlight3d`): new `LiveTimelineKeySpotlight3dData`/`…DataList`/group +
`Spotlight3dUpdateInfo` (`Cutt/LiveTimelineDataList/`), worksheet field `spotlight3dList`, event
`OnUpdateSpotlight3d`, grouped dispatcher `AlterUpdate_Spotlight3d`, and `StageController.UpdateSpotlight3d`
(captures the 3 rigs in `InstantiateSpotlightRig`, then per group index sets localPosition+localHeight,
localEulerAngles = the **z-roll diagonal tilt**, scale, and `_MulColor0 = color × colorPower`; `SetActive`
only when `isActive && colorPower>0`). Verified in-engine: 1083 populates **3 groups** (`1st/2nd/4th :
spotlight3d000`, 9 keys / 4 active each); at t=21.7 all 3 activate with diagonal z-rotations (−40°/−53°/+41°)
and driven warm colour `(1.0, 0.61, 0.47)` × colorPower 0.25–0.72, rendering as additive diagonal beams at
stage centre (`Assets/Screenshots/spotlight3d_front.png`). No more white blob (driven = coloured+placed, or
hidden when inactive). NOTE: the brighter **green SIDE beams** in some official frames (e.g. frame_3606) are the
**BlinkLight wash fixtures**, NOT lasers / a wash-channel / a god-ray (DECODED-corrected 2026-06-24 — see the
dedicated `### Green wash = BlinkLight wash fixtures` section below). The old "likely WashLight/laser, geometry
not loaded" guess is FALSE: `WashLightList`/`laserList`=0 AND `volumeLightKeys` (SunShafts) is `enable=0`+magenta;
the green is `blinklight_wash_a` container 0 = `(0.349,1.0,0.176)`, driving the loaded `swing_washlight_*`
fixtures (all active, layer 25, on the main cam).

### Green wash = BlinkLight wash fixtures (NOT a SunShafts god-ray) — GATE FAILED on the volumeLight plan (2026-06-24)
**The prominent diagonal GREEN wash on stage-left (official frame_3606 ≈ `_currentFrame` 3582) is the BlinkLight
wash fixtures, NOT a god-ray.** A handoff doc (`PLANNING_VOLUMELIGHT_GODRAY.md`) had specced porting the
`volumeLightKeys`/SunShafts channel as a new render feature; that premise is **DECODED-FALSE** (doc now marked
SUPERSEDED). Provenance:
- **`volumeLightKeys` (SunShafts) is OFF for 1083.** `son1083_camera.full.json`: 1 group `"SunShafts"`, **one key
  @frame 0**, `enable=0`, `color1=(1.0,0.0,0.838)` (**magenta**), power 1.89, blurRadius 0.9, komorebi 0. Decoded
  consumer `StageController.UpdateVolumeLight` (RVA `0x49CBF10`) copies the key's `enable` byte → the SunShafts
  component `IsEnable` (settings+0), gating `SunShaftsParam.get_IsValidity`. enable=0 ⇒ never renders; forced on
  it'd be magenta. So SunShafts is intentionally **NOT ported** (porting it would render nothing / wrong colour).
  (The full SunShafts algorithm is decoded in `decoded_windows/ImageEffect/SunShafts*` / `RenderPipeline/SunShaftsPass.cs`
  if ever needed for a stage that DOES enable it.)
- **The green source is the wash blink channel.** `blinklight_wash_a` `color0Array`: container **0=(0.349,1.0,0.176)
  GREEN**, 1=pink, 2=blue, 3-9=white; `powerArray[0]=0.5`. Also a `blinklight_wash_b` group. By elimination this is
  the ONLY green source (`laserList`=0, `WashLightList`=0, `lightShaftsKeysLine`=0, volumeLight off).
- **In-engine (live10129, frozen festival frame): the wash fixtures render — "washlight not shown" is NOT a gating
  bug.** All ~85 `blinklight_wash_a` objects are ACTIVE, layer **25** (inside `CameraTimeline1.cullingMask`=0xFFFFFFFF),
  renderers ON. Hierarchy per fixture: `washlight_a_{l/r}_00N → stand_/arm_/swing_washlight_*` (housings, shader
  `s/Default`, driven `_AddColor` GREEN HDR `(0.43,1.23,0.22)`) + `light00N_washlight_*_billboard` sprites (shader
  `s/LightBlink`, container N → blink colour). So the fixtures ARE active + coloured on the main cam.
- **VERIFIED in a festival wide shot (frozen f4149, fresh Unity): the wash renders correctly — "not shown" is
  STALE/resolved; NO code fix warranted.** The fixture HEADS (LED-dot `light00N_washlight_a_*` sprites + the
  `swing_washlight` housing `_AddColor` glow) render GREEN/MAGENTA with bloom on the main camera, matching the
  official's glowing wash fixtures (`Assets/Screenshots/wash_truss_baseline.png` vs `D:/ppap/frames/frame_3606`).
  The blink colours **rotate over time** (container 0 = green at frame 0, magenta/blue at f4149), so the green
  moves between fixtures — the official's frame_3606 green is just the phase where the left fixture is green.
- **The 23-unit `*_billboard` BEAM cards were SINGLE-SIDED → "visible from one side only" — FIXED 2026-06-25 (double-sided).**
  Decoded LightBlink (DXBC): `out = _MainTex(uv) × normalCorrection × _ColorPower × _BlinkLightColor × vertexColor`.
  The beam shader `Gallop/3D/Live/Stage/LightBlink` has **no `Cull` (→ default `Cull Back`, single-sided) and no
  `_Cull` property**. The beam's `BillboardController` orients its forward AWAY from the live cam (`dot(fwd,toCam)=-1`),
  so the live cam sees the **culled back face** → the beam renders from one side only (user-reported, Image #1/#2).
  **This CORRECTS the earlier "negligible by design" conclusion:** the prior f4149 "pixel-identical when the beams
  are disabled / isolated render = black" finding was the SAME single-sided culling (the beams were invisible from
  that camera regardless), NOT a vtxColor-fade brightness issue. **FIX:** a faithful double-sided variant
  `RenderPipeline/LightBlinkDoubleSided.shader` (`Hidden/Gallop/LightBlinkDoubleSided`, the decoded vert+frag with the
  ONLY change `Cull Off`, `Blend One One` additive), swapped onto ONLY the wash `*_billboard` beam material instances
  in `BlinkLightController.Setup` (narrow selector: name has "washlight"+"billboard" AND shader is LightBlink — excludes
  the LED dots, the Default-shader housings, and other LightBlink groups). **VERIFIED in-engine (fresh live, f6953):**
  24/24 beam billboards swapped (0 leaked to other groups); beams-ON-vs-OFF now changes **10.85%** of pixels (maxDelta
  1.70 additive) vs the prior **0%** (pixel-identical) — i.e. the beam now renders from the live-cam side; festival
  un-regressed. 🔧 the `Blend One One` line is the one tunable (shader-only, no reload) if a different blend is ever
  needed; ✅ everything else is decoded-1:1. Build note: `Shader.Find` resolves in the editor; add the shader to
  Graphics → Always-Included for standalone builds (the integration null-guards to a safe single-sided no-op otherwise).
- **STRICT matched-frame A/B at `_currentFrame 3582` (= official frame_3606) — VERDICT: MATCH, authentic (no fix).**
  Reached f3582 by **direct seek** (set `Director._liveCurrentTime = 3582f/60f` while `timeScale=0` + `_syncTime` is
  already true → the Update final-else applies it; the audio re-sync `Director.cs:916` only fires when
  `_syncTime==false`, so the seek holds — landed EXACTLY on `_currentFrame=3582`). **Rotation phase MATCHES the
  official:** at f3582 UmaViewer drives **GREEN wash LED sprites on the LEFT (4, X to −8.8)** + right (4), pink (4),
  plus green housings `_AddColor=(0.43,1.24,0.22)` — i.e. green is on the stage-left fixtures exactly as the official
  shows. So the blink colour-rotation TIMING is correct (no rotation-phase bug). **Caveat (methodology, not a gap):**
  f3582's *authored camera* is a character FACE CLOSE-UP cut (raw render = uniform peach skin `(1.0,0.78,0.64)`), so
  a pixel-matched same-frame camera capture is impossible — the official's festival-WIDE cut is timed differently
  (the documented fast-cut drift). The green-fixture analysis answers the A/B without needing a matching shot.
- **Live-driving GOTCHA (learned the hard way):** the **`AudioSource` keeps playing in realtime even at
  `timeScale=0`** (audio is not timeScale-gated). So if you ever set `timeScale=1` to "play forward", the next Update
  snaps `_liveCurrentTime` to the audio's current position (jumped 3500→5552 in one step). **Use DIRECT SEEK only
  (set `_liveCurrentTime` + one real tick at `timeScale=0`); never resume play to navigate.** Note also `AlterUpdate(t)`
  and a manual `Director.Update()` invoke do NOT move the camera — only a real Unity tick drives `UpdateMainCamera`.
- **Lifecycle note (live driving):** the 1083 live auto-loads via `UmaViewerUI.DebugAutoLoadLive(1083)` (18
  performers; `Builder.LoadLive` → `LiveScene` transition → `Director.Play()` at frame ~0). It plays at `timeScale=1`
  during diagnostics, so the (~82s) audio runs out and the live holds at its last frame (~f4943, a showcase/char-on-
  purple-matte section where the STAGE is culled). **Freeze (`timeScale=0`) IMMEDIATELY on director-up**, then step
  forward to a festival frame. Find the timeline by type (`Resources.FindObjectsOfTypeAll(LiveTimelineControl)`),
  NOT via `director.GetField("_liveTimelineControl")` (the Director is a subclass → GetField misses the base field).

### Blink lights ALL-SYNCED — FIXED (`LightContainer` Ascend/Descend stagger used the wrong field)
User-reported: the festival lights (`kantou_*_base`, `paper_lantern_*`, LED panels) all glowed and went black
**in perfect sync** instead of twinkling independently. Root cause found by pulling the **authentic decoded
body** (`Common/LightContainer` `SetUpdateInfo` = `sub_184987110` via `_tools/get_body.py 0x4987110`): the
per-light de-phase stagger is **`info.waitTime × index`** (Ascend) / `(containerCount−index−1) × info.waitTime`
(Descend) — it reads the BlinkLightUpdateInfo `waitTime` field (a2+68), NOT `intervalTime`. UmaViewer's
`LightContainer.SetUpdateInfo` port wrongly used `_intervalTime * _index`; 1083's blink keys set
**`intervalTime = 0`** but **`waitTime = 0.20`**, so the wrong formula produced **zero stagger → every light
pulsed together**. Fix (`Lighting/LightContainer.cs`): Ascend `_waitTime = info.waitTime * _index`, Descend
`_waitTime = info.waitTime * (containerCount-1-_index)`. Verified in-engine: kantou/lantern driven powers now
spread **0.32→1.0** across objects (was clustered 0.855→1.0) — a twinkling chase
(`Assets/Screenshots/lantern_dephased.png`). All 1083 blink groups use Ascend, waitTime 0.10–0.20, so the
chase is now visible across kantou bases, paper lanterns, LED panels, wash, logo.

### Cyalume crowd — was WHITE, now COLOURFUL (`CyalumeController3D` multi-material fix)
The penlight/cyalume audience rendered uniform WHITE (the high-angle reference shows a colourful crowd).
Root cause: `CyalumeController3D.InitializeCyalume` captured only the FIRST MeshRenderer's material into a
single `CyalumeMaterial`, so only ONE cyalume depth-layer got the colour strip — the other layer
(`cyalume_r###_front`) kept `_MainTex = null` → white (verified in-engine: front `_MainTex=null`, back
`tex_live_cyalume_m1083_000`). Fix: collect EVERY cyalume material (all sub-renderers whose shader name
contains `Cyalume` + has `_MainTex`) into a `List<Material> CyalumeMaterials`; `ApplyCyalumeColor` assigns the
per-song colour strip to ALL of them and `FixedUpdate` Y-scrolls ALL of them. Verified: both layers textured
(`withTex=2`), crowd reads as a vibrant green/orange/purple penlight field (`Assets/Screenshots/overview1.png`
white → `overview2.png` colourful).

### UVScrollLight (kantō lantern towers) — PORTED + un-hidden (was INVISIBLE)
The `.cutt` `uvScrollLightList` channel (`LiveTimelineKeyDataType.UVScrollLight = 46`) was unported AND its
target objects were hidden. The tall **kantō festival lantern towers** (`pfb_env_live10129_uv_light_a_000_*`
→ `uv_neon_kantou_l/r_001-003_billboard` + `uv_neon_a_*`, material `mtl_env_live10129_uv_light000`, shader
`Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask`) sat at x≈±12/27/42, behind the audience-facing front, and were
deactivated by `StageController`'s `name.Contains("light")` hide filter (their parent is `..._uv_light_*`).
Ported (all decoded, no literals): new `LiveTimelineKeyUVScrollLightData`/`…DataList`/group +
`UVScrollLightUpdateInfo` (`Cutt/LiveTimelineDataList/`), `UVScrollLightController` (`Lighting/`, mirrors
`BlinkLightController`: caches the instanced uv materials, per-frame writes `_MulColor0/1`, `_ColorPower`,
`_UVScrollX/Y`(speed) + `_UVScrollOffsetX/Y`(offset+speed·t) + `_AppTime`), worksheet field `uvScrollLightList`,
dispatcher `AlterUpdate_UVScrollLight` (grouped, mirrors `AlterUpdate_BlinkLight`), `StageController`
lazy-Setup routing + `TickUVScrollLights`, and a `uv_light`/`uv_neon` **un-hide special-case** in the filter
(like spotlight3d_controller). Verified in-engine: channel deserializes (1 group `mtl_env_live10129_uv_light000`,
**9 keys**), 12 uv objects un-hidden (was 0 active), controller drives **11** materials. The 9 keys keep
`mulColor`=**white** (colour is entirely from the lantern-grid texture `tex_env_live10129_uv_light_001`) and
pulse `colorPower` **0↔1** + `scrollSpeedX` **0↔−1** — so the towers light + scroll during active song
sections and dim otherwise (authentic). Captures: `Assets/Screenshots/phase1_uvscroll_pillars.png` (lit warm
lantern grids + glowing top globes) vs `baseline_p0_overview.png` (towers absent). Property names verified on
the live instanced material, not guessed.

### R3 Fireworks / effects — IMPLEMENTED (timeline effect subsystem)
The `.cutt` `effectList` now deserializes (`LiveTimelineEffectData` + `LiveTimelineKeyEffectData` +
`ParticleParam`); `LiveTimelineControl.AlterUpdate_Effect` drives `LiveEffectController` (new), which loads
`3d/effect/live/pfb_<groupName>` via `AbList[path].Get<GameObject>()`, instantiates under the Director,
positions effects by the key's `owner` (LiveCharaPosition): **Camera-owned** effects (the emoji /
syuchusen, `owner=19`) parent to the live camera and use camera-relative `offset` (z = distance in front);
**World-owned** (fireworks, `owner=18`) parent to the stage root. Scales by `offsetScale`, tints particles by
`color × colorPower`, plays on each burst key (`attribute & 0x80000`). 1083: fireworks
(`eff_live_firework_gray_02`/`_kiku_02`), bazooka, **emoji** (`eff_live_son1083_emoji_*`, camera-space crying
faces), syuchusen (focus lines), etc.
**Lifecycle (anti-stuck):** a key WITHOUT the play bit is treated as a STOP/hold → `StopEffect` (stop+clear
particles, deactivate GO) so camera-owned emojis don't persist in front of the lens; and each burst forces
`ParticleSystem.main.loop = false` (one-shot) so an effect whose last key is a play key still fades instead
of looping forever. Re-triggers cleanly on the next play key.
New hardcoded values from R3:
| value | classification | notes |
|-------|----------------|-------|
| `FLAG_PLAY = 0x80000` (LiveEffectController) | 🔧 inferred | the attribute "burst/play" bit — observed in 1083 (init/hold keys = 0x100000, bursts = 0x180000); not a documented constant |
| prefab path `"3d/effect/live/pfb_" + name` | ✅ | from the manifest naming |
| particle tint via `ParticleSystem.main.startColor = color*colorPower` | 🔧 | game uses a MaterialPropertyBlock + ShaderColorProperty; startColor is the practical equivalent |

### Close-up rendering polish — over-bloom + lens-flare "oval" + foot-light wash (user-reported)
A close-up screenshot showed three compounding problems (user: "the shaders, over bloom, the weird oval
thingy"). Fixed all three, verified in-engine (`Assets/Screenshots/fix_closeup.png` / `fix_wide.png` vs the
washed/oval `diag_extreme_closeup.png`):
- **Over-bloom (washed/hazy characters):** ~~`IntensityScale 0.35`~~ **SUPERSEDED 2026-06-23** by the two-layer
  bloom rewrite (§ Bloom above). The over-bloom was the single-layer additive-screen ×intensity-10 (+ wrong
  kernel); the faithful bounded `max(scene, screen(scene², glow))` composite + the `GlowScale 0.06` magnitude map
  contain it. `IntensityScale` is back to 1.0; tune `LiveBloomRenderFeature.GlowScale` now, not IntensityScale.
- **"Weird oval":** the LED rig's `CustomLensFlare`/`UnityLensFlareController` render the legacy `flare009_02`
  as big translucent OVALS; near the camera one becomes a stray oval and (with bloom) washes the frame.
  `StageController.InitializeStage` now disables all `*flare*` MeshRenderers (38 of them). The controllers stay
  bound (hidden mesh = no-op); LiveBloom already supplies the LED glow. Reversible once an authentic scaled
  flare is ported.
- **Foot-light wash:** the Phase-2 `CharaFootLight` real-light consumer spawned 18 overlapping point lights
  that over-lit the dancers. Gated OFF via `Director.EnableCharaFootLight = false` — the timeline channel still
  deserializes + drives (faithful) but spawns no lights. Rework as a dim floor-only decal if a foot glow is
  wanted. (The game does foot-light as a body-shader gradient UmaViewer's body shader lacks.)

### Toon character lighting — VERIFIED authentic (no change) · Confetti — FIXED (rainbow)
- **Toon rim/shadow/saturation (audit):** in-engine the character body MPB already carries AUTHENTIC driven
  values from GlobalLight/BgColor1 — `_RimColor` warm orange **(1.0, 0.675, 0.40)**, `_ToonDarkColor`
  lavender **(0.79, 0.76, 0.82)**, sharper `_RimStep` 0.15, `_Saturation` 1.0. The decompiled toon shader
  (`shaders_disasm/ANNOTATIONS.md`: ramp → spec → matcap → rim `pow(1−N·V)` → shadow-select → saturation)
  consumes exactly these globals. The earlier "flat/washed" characters were the OVER-BLOOM (now tamed), not a
  missing rim — **no code change needed**, the channels are correct.
- **Confetti — was uniform WHITE → now 7-colour rainbow:** the bazooka paper (`paper_in`/`paper_out`, shader
  `TransparentEnvMapNoColor`, final = `MainTex × _Color × vertexColor`) gets its rainbow from the prefab's
  `startColor.mode = RandomColor` (7-key gradient). `LiveEffectController.PlayBurst` was overwriting
  `startColor` with the single key tint → flattened to white. Fix: **skip the startColor override for
  paper/`NoColor` particles** (the game tints those via material `_Color`, not the particle colour). Verified
  in-engine: 7 distinct per-particle start colours (red/orange/yellow/green/cyan/blue/magenta). NOT an env-map
  problem (corrects the stale gap-doc theory).

### DOF (depth of field) — PORTED (focus-on-lead, background blur)
The `postEffectDOFKeys` channel (`LiveTimelineKeyDataType.PostEffectDOF = 13`; 1083 keys it **50×**, ALL
`ENABLE_DOF`, `charactor`=Center, `blurSpread` 1.0–1.75) was unported. Ported as a channel
(`LiveTimelineKeyPostEffectDOFData` + `…DataList` + `PostEffectDOFUpdateInfo`, worksheet `postEffectDOFKeys`,
dispatcher `AlterUpdate_PostEffectDOF`) → `Director.ApplyDOF` drives a URP **DepthOfField (Bokeh)** override on
the live volume. KEY INSIGHT from the values: `dofFocalPoint`=1.0 is the DOF **weight** (not a distance) and
`charactor`=Center is the **focus target** — so `focusDistance = distance(live camera, center chara chest)`
each frame (the lead stays sharp, background dancers blur); `aperture = 1 + blurSpread·3` (~6, gentle so wide
shots stay mostly sharp). DOF runs the whole song (subtle cinematic depth), strongest in close-ups. The game's
`DofDiffusionBloomOverlay` GPU pass is compiled/unportable; URP Bokeh is the practical equivalent. Verified:
`focusDist` tracks the lead (~11), background softens (`Assets/Screenshots/C_dof_char.png`). Tunables in
`Director.ApplyDOF` (aperture mapping) + `SetupLivePostProcessing` (focalLength 50).

### RadialBlur (`radialBlurKeys`, 14 keys) — PORTED (beat-synced zoom/directional blur)
The `radialBlurKeys` channel (`LiveTimelineKeyDataType.RadialBlur = 15`) was unported. Ported as a channel
(`LiveTimelineKeyRadialBlurData` + `…DataList` + `MoveBlurType` enum in `Cutt/LiveTimelineDataList/`, worksheet
field `radialBlurKeys` — field name verified IDENTICAL to the decoded game's worksheet `+0x128`, so the .cutt
deserializes through the same mechanism as Fade/Fog/DOF) → dispatcher `AlterUpdate_RadialBlur` drives a custom
URP feature `RadialBlurRenderFeature` + `RadialBlur.shader` (registered on the renderer asset, live-scoped,
disabled in `ExitLive`). The game's `RadialBlurPass` shader is compiled (GpuProgramIDs only) so the gather math
is a faithful reconstruction; the PARAMS are 1:1 from the decoded keys. 1083's 14 keys = short beat hits, each
a `MoveBlurType` burst bracketed by a `None` off-key (mostly `interp=None` on/off steps; the Horizontal pair
7914→8083 is the one `Curve`-interpolated sweep, ~2.8s):
| frame | mode | offset | power | note |
|---|---|---|---|---|
| 3157 | Circle (zoom) | (0.35,0.49) | 3.16 | |
| 5175 | Circle | (0.50,0.48) | −5.45 | neg = inward |
| 6188 | Circle | (0.50,0.48) | 7.45 | strongest |
| 6263 | Vertical | (0.50,0.00) | −6.60 | centre column |
| 7914→8083 | Horizontal | (0,0) | 1.84 | centre band, Curve-lerped |
| 8331 | Circle | (0.50,0.59) | −5.98 | |
Modes: 1 Circle (dir = uv−offset → true zoom, centre sharp/edges streak), 2 Horizontal, 3 Vertical (Ellipse/
Roll authored elsewhere, NOT by 1083). Area mask ramps the blur across `startArea/endArea` (inverted range →
centre band). Shader does a 16-tap gather; `downsample` (3) → mild /3 working RT (kept ≤/3 so the Circle centre
stays crisp). **🔧 `RadialBlurRenderFeature.PowerScale`** maps the authored `power` (|3.16|..|7.45|) onto a
UV-space tap spread — the game's exact scale is compiled; this is the one tuning knob. **RETUNED 2026-06-20:
0.05 over-blurred massively** (a ~26%-of-screen radial smear washed the whole frame — user-reported #13);
**0.006** keeps the subject sharp with only a subtle edge zoom-streak (verified in-engine at the strongest key,
power 7.45 / f6188 — `Assets/Screenshots/rb_before_circle.png` → `rb_after_006.png`). All 14 keys verified
deserialized in-engine (and tiltShift 8 / postFilm2 92 / postFilm3 78).

### TiltShift (`tiltShiftKeys`, 8 keys) — PORTED (focus-strip / iris blur, DOF-gated)
The `tiltShiftKeys` channel (`LiveTimelineKeyDataType.TiltShift = 63`) was unported. Ported as a channel
(`LiveTimelineKeyTiltShiftData` + `…DataList` + `TiltShiftMode`/`TiltShiftQuality` enums, worksheet field
`tiltShiftKeys` — name verified vs the decoded worksheet) → dispatcher `AlterUpdate_TiltShift` drives a custom
URP feature `TiltShiftRenderFeature` + `TiltShift.shader` (registered, live-scoped, disabled in `ExitLive`).
Modes (decoded `TiltShiftMode`): None / TiltShift (horizontal sharp band, blurred above+below) / Iris (sharp
centre disc, blurred outside). Shader = a 12-tap disc gather whose per-pixel radius ramps from 0 inside the
sharp region to `maxBlurSize` outside (area-mask from `blurArea`). 1083's 8 keys = a brief TiltShift strip
blink (f517-521) + an animated Iris focus-pull (f3279-3357, two Curve segments: blurArea 0→5.8→15, maxBlur
1→25→7.4→0.01). **No-stack guard:** TiltShift runs BEFORE DOF in `AlterLateUpdate`, and `Director.ApplyDOF`
suppresses the always-on URP DOF whenever `TiltShiftRenderFeature.Active` (both blur the background). **🔧
tuning** (the game's unit mapping is compiled): `OffsetScale 0.05` (authored offset→screen), `AreaScale 0.03`
(blurArea→sharp half-extent), `BlurScale` (maxBlurSize→UV radius), `Transition 0.30`. **RETUNED 2026-06-20:
`BlurScale 0.002` → `0.0005`** (0.002 made a huge streaky bokeh — the 12 disc taps too sparse at that radius;
0.0005 gives a clean iris: sharp centre, soft edges — verified at f3337 Iris, `ts_before_iris.png` →
`ts_after_0005.png`). 8 keys verified deserialized in-engine.

### PostFilm layers 2 & 3 (`postFilm2Keys` 92 / `postFilm3Keys` 78) — PORTED (3-layer grade stack)
The game stacks THREE independent full-screen film passes; UmaViewer drove only layer 1 (`postFilmKeys`).
Added worksheet fields `postFilm2Keys`/`postFilm3Keys` (reuse `LiveTimelineKeyPostFilmDataList`) + dispatchers
`AlterUpdate_PostFilm2`/`_PostFilm3` (share a new `BuildPostFilmInfo` helper with layer 1) + events
`OnUpdatePostFilm2`/`3`. **Consumer = a COMBINE, not a custom shader** (avoids the flagged grade-regression
risk): `Director.StorePostFilmLayer` caches each layer's `PostFilmUpdateInfo`; `CombinePostFilm` composites all
three onto the existing neutral URP grade — **colour grades (Mul/Lerp/Add) MULTIPLY together** (a product of
`Lerp(white, color0, power·0.5)` per layer), Monochrome takes the strongest desaturation, Vignette the
strongest ring. 1083 layers 2 & 3 are mostly **Mul** warm tints (layer2 ≈ orange (1,0.32,0.21), layer3 ≈ cream
(1,0.87,0.61), power 0.09–0.29) → they stack into a richer warm festival grade. **No wash regression** because
multiplies can only darken/tint, never brighten (all layers at power 0 → white filter = the neutral base; and
layer-1-only is byte-identical to the old `ApplyPostFilm` at `PostFilmColorStrength 0.5`). **🔧
`PostFilmColorStrength 0.5`** is the A/B knob — lower if the 3-layer stack over-darkens close-ups. **Verify A/B
on reload** (the flagged risk): current look vs 3-layer, close-up not over-darkened.

### PostFilm VIGNETTE — DIRECTIONAL additive band (FIXED the user's "intro cooler / no bottom darkening", 2026-06-24)
**Shader-researched (IDA `def15e9c` + DXBC):** the game's PostFilm vignette is the `Overlay` screen-blit
(`Common/Overlay.cs Blit` RVA 0x4BBD6A0) → `Gallop/ImageEffects/Rich/PostBlit_Rich` pass
**`FRAG_POSTFILM2_INVERSE_VIGNETTE`**, driven by `SetColor(193)=postFilmOffsetParam` (a **DIRECTIONAL** band, NOT
a radial ring) + `SetColor(195..198)=postFilmColor0..3` + a keyword per `PostFilmMode` (VignetteLerp/Add/Mul). The
old `CombinePostFilm` collapsed the THREE stacked vignettes into ONE URP **radial** `Vignette` (which can only
DARKEN) — so 1083's warm **VignetteAdd** (yellow/magenta/orange) was lost (→ "cooler") and a radial ring ≠ the
top/bottom band (→ "no bottom darkening"). **In-engine the 1083 vignette is:** intro = **VignetteMul** toward
navy `(0.06,0.06,0.59)` power 0.57 `offsetParam=(0,0.47)`; festival/verse = **VignetteAdd** warm
`(0.99,0.93,0.31)/(0.43,0.13,0.40)/(1,0.51,0.25)` `offsetParam=(0,0.8)`. **FIX:** `CombinePostFilm` now
pre-combines the layers into one **ADD** term (`Σ color·power`) + one **MUL** term (`Π lerp(white,color,power)`)
and drives the LiveBloom composite (`LiveBloomRenderFeature.PostVigAdd/PostVigMul/PostVigParam`), which applies a
**per-axis directional band** in `LiveBloom.shader FragComposite` (`PostVigMask`: `inner = 1 − offsetParam·width`,
`mask = max(smoothstep(inner.x,1,|x|), smoothstep(inner.y,1,|y|))` → 1083 `offsetParam.x=0` ⇒ a vertical
top/bottom band). Folded into LiveBloom (not a new render feature) to avoid the renderer-asset `m_RendererFeatureMap`
surgery; the URP radial Vignette is retired (`intensity=0`). **VERIFIED in-engine:** intro navy band darkens
top/bottom (`vigC_intro_f206.png`), warm sections add the warm band, gag/festival not over-warmed
(`vigC_fest_f1132.png`). 🔧 `Director.VignetteWidthScale = 1.6` (band width — the game's vignette unit isn't ours,
calibrated to D:/ppap intro f0-200 + festival), `LiveBloomRenderFeature.PostVigStrength = 1.0` (magnitude).

### Floor spotlight-pool / logo — SPIKE result: needs the monitor/projector subsystem (DEFERRED)
The reference's bright floor pool + centre logo has NO corresponding object in the loaded stage: `ground_001`
is a 450×450 **unlit** plane (`Stage/Default`, `tex_env_live10129_000`, `_AmbientColor` white, no logo — a flat
grey top-down, lum 0.39), and there is no monitor/screen/projector object (`monitorControlList` unported, 0
Unity Projectors). So the floor pool would require porting the **monitor/projector subsystem**
(`decoded_windows/RenderPipeline/CustomProjector`/`ProjectorManager`/`ProjectorRenderPass` + `LightProjection`
+ the `monitorControlList` channel) to project the logo + light onto the floor — a large port, **deferred**
(the wide stage already reads well; uncertain it's even authored for this stage).

### Official-frame reference comparison (D:\ppap\frames, 8657 PNG @60fps) + camera-capture correction
Compared UmaViewer against the official live recording. Findings:
- **CAPTURE CORRECTION:** the live output camera is **`CameraTimeline1`** (= `Director.MainCameraTransform`,
  timeline-driven). The camera named **`Camera`** (fov 40 @ (0,1,10)) is an INACTIVE object parked by the
  lantern garland — manually `Render()`ing it gives a stale "6 glowing orbs" lantern view, NOT the live
  output. **Always capture `CameraTimeline1`** (or `MainCameraTransform`'s camera) for a real live frame.
- **Rendering MATCHES** the official's quality: festival stage (kantō towers/taiko/lanterns/crowd), warm
  bloom, DOF bokeh (the live cam shows bokeh-blurred lanterns), confetti, emoji gag — all present/correct.
- **Frame-time offset (MEASURED):** the official video has a ~0.4s black lead-in — frames 1–23 are the
  baseline 6214-byte black frame; content onsets at **frame 24** (size jumps to ~28 KB) then ramps to full by
  ~frame 200 (a "Tracen Ondo" title-card intro). So the song-start offset is **≈ +24 frames**: official
  `frame_N` ≈ UmaViewer `t = (N − 24)/60`. (e.g. official split-screen `frame_2164` ≈ UmaViewer t≈35.7s —
  confirmed: the multicam split-screen is active there.) Total official = 8657 frames / 60 = 144.3s.
- **Remaining gaps vs official — all large/data, DEFERRED:**
  1. **Costumes:** official wears festival **yukata**; UmaViewer renders the default uniform (the loaded
     roster's costume). A data/costume-selection issue, not rendering.
  2. **Green wash beams** (the green diagonals): these are the **BlinkLight wash fixtures** (`blinklight_wash_a`
     container 0 = green), which ARE loaded + active + driven — NOT missing content and NOT a god-ray (the
     SunShafts/`volumeLightKeys` theory is DECODED-FALSE: `enable=0`+magenta). See `### Green wash = BlinkLight
     wash fixtures`. Remaining work is visual-fidelity tuning of the existing fixtures, not a missing subsystem.
  3. **MultiCamera split-screen** (e.g. official frame_2164's 3-panel inset composition): `multiCameraPosKeys`
     is authored (2 keys) but the `MultiCamera_0/1` cameras are inactive and there's no screen-region
     compositing — a sizeable subsystem.

### MultiCamera split-screen — IMPLEMENTED (RT+blit mask composite + char-relative face-cams); face-in-wedge FIXED (R4, 2026-06-22)
**Supersedes the GATED-OFF / "v1 rects" / "composite not ported" notes below — they are STALE.** The faithful
decoded `MultiCameraComposite` (rolled fan-wedge mask + AA divider) IS ported and ON:
`MultiCameraComposite.shader` + `MultiCameraCompositeRenderFeature.cs` (registered), driven from
`LiveTimelineControl` (binary-exact `BuildMultiCameraTransform` + `MaskBaseAngle`, `Fan=10`/`MaskCentralAngle`
added). Insets render each MultiCamera to an HDR RT on the per-key `BgColor` (char-only isolation onto layer 28),
composited over the final graded frame. GlobalFog gated off insets (R2-A); held taiko kept (R2-A2). Captures in
`Assets/Screenshots/_wf` / `D:\UmaViewer\_mccap`.
- **R2-C sub-cams = char-relative FACE-CAMS (DONE).** The inset pos/lookat are overridden in
  `AlterUpdate_MultiCameraPosition` / `_MultiCameraLookAt` to resolve from the REAL character head (the `Face`
  part = live Head bone) — UmaViewer's char ROOT sits at the origin so the shared `GetPositionWithCharacters`
  `InitFaceHeight` path (via `liveCharaInitialPosition`) mis-framed to ~origin. Verified locked on the authored
  `Place12`/`Place13` slots, centred (subcam0→1054 @1.7°, subcam1→1017 @1.5°). **Main camera untouched** (its key
  is `Character`-pos / `Direct`-lookat and relies on the shared resolver — do NOT route the global locator fix
  through it; that regressed it once).
- **R3 camera ROLL — FIXED ("the angle").** The authored pos-key `roll` (g0 −35°, g1 +14.9°) was being discarded
  by `cacheTransform.LookAt` (which resets rotation, up=world-up). Now captured per-inset (`_multiCameraRoll[]`)
  and **re-applied after LookAt** (`Rotate(0,0,roll, Space.Self)`) → insets tilt like the official frames.
- **R4 VANTAGE — FIXED ("the wrong angle", user 2026-06-22).** The R3 framing (`dir = key.position.normalized`,
  computed dist) was the real bug: `key.position` for these keys is dominated by a huge Y (~30, it encodes the
  elevated stage), so `.normalized` pointed mostly +Y → the inset camera sat 30u overhead → **top-down / back-of-
  head** (verified in-engine: MultiCamera_1 was at y=37 looking straight down; raw RTs were a bird's-eye/profile,
  NOT a face). The decoded game formula (confirmed in IDA, `AlterUpdate_MultiCameraPosition` 0x49E7EE0 →
  `CalculateCameraPos` 0x49F6960 → `GetValue`) is camPos = `posKey.position + GetPositionWithCharacters(base,
  InitFaceHeight, charaPos)`, lookAt = `lookKey.position + GetPositionWithCharacters(lookChar, InitFaceHeight)`.
  The shared `InitFaceHeight` base **CANCELS** in (camPos − lookTarget), so the authored camera offset RELATIVE to
  the look target = **`posKey.position − lookKey.position`** — frame/stage-independent and fully decoded (no magic
  number). UmaViewer can't use the game's ABSOLUTE positions because its `InitFaceHeight` returns a fixed
  rest-height ~(0,1.4,0), not the live elevated head. Fix (`AlterUpdate_MultiCameraPosition`): find the matching
  lookAt key, `insetTarget = GetPositionWithCharacters(lookKey.lookAtCharaPos, Face, 0)` (the REAL live head),
  `camPos = insetTarget + (posKey.position − lookKey.position)`; lookAt aims at `insetTarget` + the R3 roll.
  Verified in-engine: both insets now render face-on at t≈13 (frame_0799-0807) and t≈36 (frame_2164).
- **R4 WEDGE-FILL — FIXED (live-tunable 🔧 `InsetWedgeFill = 0.5`).** With the head centred (= the wedge APEX),
  the wedge BODY still samples the RT away from the face. `AlterUpdate_MultiCameraLookAt` now nudges the aim along
  the mask bisector `(sin(z·2π),cos(z·2π))` (z = `_Transform.z`, captured per-inset in `_multiCameraWedgeZ[]`) by
  `InsetWedgeFill · frameHalfExtent` using the POST-roll view axes, landing the face in the wedge body. This is
  the game's off-centre framing (it comes from the authored `lookKey.position`, unusable directly here). `0.5`/
  sign `+1` verified vs the official frames (both wedges frame the face); `InsetWedgeFill = 0` = pure centred
  vantage. Two static tunables (`InsetWedgeFill`, `InsetWedgeFillSign`) at the top of the multicam region.
- **R5 FACE-FRAMING — FIXED (the RIGHT wedge showed the BACK of the head; user 2026-06-22).** The R4 `camOffset`
  is a WORLD-space offset (≈+Z, audience side). It frames the FACE only when the target char faces +Z; one
  inset's char (grp0/Center) is turned away at parts of the song → the camera landed on her BACK (the left
  wedge was fine — her char faces the audience). Fix (`AlterUpdate_MultiCameraPosition`): new helper
  `GetInsetCharForward(lookFlag)` (avg of the targeted formation chars' `Bones["Position"].forward`, XZ, via a
  `LiveTimelineCharaLocator` cast) gives the char's facing; when the camera would be on her back
  (`Dot(insetCamOffset.norm, charFwd) < InsetFrontDot`) the offset is **`Vector3.Reflect`-ed across her facing
  plane** → camera flips to the FACE side, preserving the 3/4 angle (magnitude kept). An already-frontal inset
  (left wedge) is untouched (Dot≥0 → no-op). Pose-robust (works at any animation frame). Verified in-engine:
  both wedges show a FACE at t≈13 (frame_0805) and t≈36 (frame_2164); the right wedge that was a back-of-head is
  now face-on. 🔧 live-tunable statics `InsetForwardSign = 1` (which way `Position.forward` points; +1 = face is
  on +Z, matching the audience-facing main cam) and `InsetFrontDot = 0` (reflect threshold; raise to also
  correct grazing side views). NOT the costume/identity gap (purple uniforms vs the official's silver yukata is
  a separate, deferred roster/data issue — this fixes the FRAMING/composition only).

### MultiCamera split-screen — GATED OFF (v1 rects can't render the rolled/masked insets)
**UPDATE:** the v1 viewport-rect split-screen is now **gated off** (`_enableMultiCameraSplit = false` in
`EnableMultiCameraPanel`). Why: the insets are NOT axis-aligned rectangles — each panel is a MASK shape from
the pos key's `maskType`/`maskOffset`/**`maskRoll`** (1083 frame 2128: `maskType=10`, camera-1 `maskRoll
=-148.8°`). The cameras are placed/aimed authentically (verified: mc1 resolved lookAt `(0.5, 5.2, -3.3)` — the
real per-key target), but a plain rectangle showing the RAW camera view can't reproduce a 148°-rolled mask
crop, so the strongly-rolled inset framed the truss above the subject (user-reported "camera placement wrong").
Faithful reproduction needs the RT+blit `MultiCameraComposite` mask pass (decoded, not ported). The
position/lookAt drivers + enable wiring stay intact — flip `_enableMultiCameraSplit` true once the mask
composite exists. Main live camera unaffected (`Assets/Screenshots/multicam_fixed.png`).

### MultiCamera split-screen — (original v1 note, superseded above)
The official live composites inset panels (e.g. `D:\ppap\frames\frame_2164`: main + 2 close-up insets). 1083
authors it: `cameraNum=2`, both `multiCameraPosKeys` groups have **24 `enableMultiCamera` keys** spanning
frames 714–5902 (t≈12–98s). The position/lookAt DRIVERS were already fully ported
(`AlterUpdate_MultiCameraPosition`/`…LookAt` position+aim each cached MultiCamera and set
`_isMultiCameraEnable`) — but **nobody enabled the cameras or gave them a viewport**, so the split never
rendered (`MultiCamera.Initialize` leaves them disabled at depth −3). Fix (CONSUMER wiring, no RT/blit port):
`LiveTimelineControl.EnableMultiCameraPanel` sets each active MultiCamera's `camera.rect` to a screen-region
panel (URP-friendly viewport stack), `depth=20+i` (over the main live cam at −2), `clearFlags=SolidColor`,
`renderPostProcessing=true` (bloom/DOF/grade parity); `DisableMultiCameraPanels` (called from
`AlterUpdate_MultiCamera` when `!_isMultiCameraEnable`) disables + restores full rect. Panel rects in
`MultiCameraPanelRect` (🔧 tunable; cameraNum=2 → bottom-left inset + larger right inset, matching the
official 2-cam composition). Verified in-engine (`Assets/Screenshots/multicam_split.png`): at t=35.7 both
panels enable (mc0 bottom-left, mc1 right, fov 6.6 close-ups) and composite over the main stage view.
DEFERRED (v1 uses hard rectangular insets): the faithful **slanted/animated mask** shapes + divide-line need
the RT+blit composite path (`MultiCameraComposite` shader/feature, decoded but not ported).

### MISSING-FEATURES AUDIT (shaders / UI / camera / channels) — DEFINITIVE, from son1083_camera.full.json
Full audit vs the official. **In-engine = HEALTHY:** 0 fallback/error shaders (all 26 stage/chara/post shaders
load + render the real compiled programs, 0 magenta); no broken visible materials (the 2 bazooka null-mats are
intentional emitter shapes); **lyrics subtitles WORK** (`LiveViewerUI.UpdateLyrics`, `m{id}_lyrics` CSV — e.g.
"んーまっ んまっ…" rendered); all 7 cameras healthy (post enabled). So "missing" = **authored-but-unported
timeline channels**, now enumerated EXACTLY from the 1083 .cutt dump
(`Android/decoded/MaybeUseful/extracted_1083/son1083_camera.full.json`; counts saved to
`Assets/Screenshots/_wf/son1083_channel_counts.txt`).

**Authored by 1083 but UNPORTED (key counts are real):**
| channel | keys | value | port cost |
|---|---|---|---|
| `postFilm2Keys` / `postFilm3Keys` | 92 / 78 | grade layers 2+3 (UmaViewer only does layer-1 `postFilmKeys`=151) | ✅ PORTED — 3-layer combine (multiply-stack), see § PostFilm layers 2 & 3 |
| `globalFogDataLists` | 1 grp / **74** | animated atmospheric night fog | ✅ PORTED (see below) |
| `radialBlurKeys` | 14 | zoom/radial blur on beats | ✅ PORTED — custom `RadialBlurRenderFeature`, see § RadialBlur |
| `tiltShiftKeys` | 8 | tilt-shift focus | ✅ PORTED — custom `TiltShiftRenderFeature` (DOF-gated), see § TiltShift |
| `handShakeCameraKeys` | 4 | camera shake (energy) | ✅ PORTED (see below) |
| `fadeKeys` | 3 | screen fade-to-colour (intro/outro) | ✅ PORTED — `LiveTimelineKeyFadeData` + `AlterUpdate_Fade` → `Director.ApplyFade` (lazy full-screen ScreenSpaceOverlay `Image`, sortingOrder 32760, cleared in ExitLive). 1083 = outro **fade-to-white** (t=143 a0 → t=145 a1). Verified: overlay drives `color=white a=1` at outro. |
| `colorCorrectionDataLists` | 1 grp / 3 | colour grade (game often `IsEnable=0` → may no-op) | medium (LUT) |
| `titleKeys` | 2 | the "Tracen Ondo" title card | small (2D HUD, no decoded body) |
| `lensFlareList` | 1 grp / 1 | lens flare (legacy flares currently DISABLED by us) | — |
| `cameraLayerKeys` | 44 | per-cut culling-layer changes | medium |
| `animationList` | 2 grp / 15 | stage-object animation clips | ✅ PORTED — `AlterUpdate_AnimationControl` → `AnimationObjectController.UpdateStatus`, see § animationList below |
| `nodeScaleList` / `sweatLocatorList` / `MobControlKeys` / `volumeLightKeys` / `*NoiseKeys` | small | minor chara/mob/noise FX | small-medium |
| multicam post-fx variants (`postFilm1MultiCameraKeys` 22, `multiCameraRadialBlurDataLists` 6, `postEffectBloomDiffusionMultiCameraKeys` 2) | — | per-panel grade/blur for the split-screen | medium |
| `monitorControlList` | 1 grp / 2 | floor monitor/logo (the projector subsystem) | LARGE (deferred) |

**Confirmed NOT authored by 1083 (so NOT missing — these were red herrings):** `laserList`=0, `WashLightList`=0,
`lightShaftsKeysLine`=0 (**so the green diagonal beams are NOT lasers/wash/god-rays** → the spotlight3d port
was the right call), `chromaticAberrationList`=0, `LensDistortionKeys`=0, `hdrBloomKeys`=0, `particleList`=0,
`monitorCameraPosKeys`=0, `projecterList`=0, `transformList`=0, `bgColor2List`=0.
**Top cheap+high-value next ports:** postFilm2/3 (completes the grade), globalFog (74-key atmosphere),
handShakeCamera, fade. UI: only the "Tracen Ondo" title card is missing (2D HUD; lyrics already work).

### GlobalFog + HandShakeCamera channels — PORTED (from the audit)
Two authored-but-unported channels from the missing-features audit, both now wired (new
`LiveTimelineKeyGlobalFogData`/`…HandShakeCameraData` in `Cutt/LiveTimelineDataList/`, worksheet fields
`globalFogDataLists`/`handShakeCameraKeys`, dispatchers in `LiveTimelineControl`):
- **GlobalFog** (`AlterUpdate_GlobalFog` grouped, `OnUpdateGlobalFog` → `Director.ApplyGlobalFog`): 1083 keys
  it **74×** with an ANIMATED colour (blue↔yellow), Exponential density ~0.01. Two parts: (1) faithful
  `RenderSettings.fog` (mode/colour/range) — but **inert on this stage** because EVERY loaded shader is
  unlit-NoFog (verified in-engine: only `UnlitVcolorNoFog` matched, a false-positive; 0 real fog-aware
  shaders), so Unity fog hazes nothing; (2) a visible approximation — tint the SolidColor-clear live cameras'
  **night backdrop** toward the dimmed animated fog colour (`FogBgDim` 0.13 × `FogBgBlend` 0.55, base
  `(0.03,0.03,0.06)`), so the 74 keys produce a shifting festival-night-sky backdrop in up-shots instead of a
  no-op (`Assets/Screenshots/fog_upshot.png`). The height/distance fog bands have no Unity equivalent
  (unmapped). Reset `RenderSettings.fog` in `ExitLive` (global state — model viewer must stay unfogged).
  **HEIGHT-FOG REWRITE 2026-06-24 (IDA-decoded — FIXED the user's "too blue" sky / image #12):** the prior
  custom `GlobalFogRenderFeature` did UNIFORM DEPTH fog (`1−exp(−density·eyeD)`), which fogged the ENTIRE far
  field incl. the high sky → the whole dome turned the (blue) fog colour = the user's saturated-blue sky. **The
  game's `Gallop/ImageEffects/GlobalFog` is Unity Standard-Assets half-space HEIGHT + distance fog** — decoded
  from the DXBC (`_assets/shaders_disasm/Gallop__ImageEffects__GlobalFog.dxasm.txt` **program 3**, via IDA
  session on `GameAssembly_rebased_fresh.dll.i64`): it reconstructs WORLD-Y from depth and fogs by the
  `min(worldY−FH,0)²` half-space integral, **bypassing the sky** (`depth≥0.999999 → factor 1 = no fog`), so it
  blankets only the LOW/horizon band and leaves the high sky as the dome gradient. 1083's 74 keys are
  **height-only** (`isHeight=1, isDistance=0, attribute=0` → no blink-sync; `height` 10–29, `heightDensity`
  −0.05..0.15, Exp, density 0.011). FIX: `GlobalFog.shader` now ports the real half-space math
  (`ComputeWorldSpacePosition` from depth + the DXBC program-3 factor), and `GlobalFogUpdateInfo`/
  `AlterUpdate_GlobalFog`/`SetParams` plumb `isHeight/height/heightDensity/isDistance/startDistance` (the key
  already deserialized them; only the UpdateInfo dropped them). `FogDepthDim` raised **0.18/0.4 → 1.0**
  (authentic colour — the dim was a band-aid for the wrong uniform model; height fog confines the colour to the
  horizon by construction), `MaxFactor 0.85/0.9 → 1.0` (no clamp = faithful). **VERIFIED in-engine** (height-fog
  port, clean reload): festival background reads WARM not blue (`hfog_real_f6953.png`, LEDs/lanterns pop); the
  up-shot dome reads **dark-navy zenith → subtle blue horizon haze** (`hfog_upshot_f6953.png`) — a natural night
  gradient, NOT a uniform blue cap, and the **"weird oval" is gone** (the dome's own gradient, no fog cap).
  Matches the official's dark night sky (frame_0629 / frame_6114). Live-scoped, disabled in `ExitLive`. 🔧
  live-tunable statics: `GlobalFogRenderFeature.Density`/`.MaxFactor`, `Director.FogDepthDim` (lower only if the
  horizon haze reads too saturated). NOTE: the legacy `RenderSettings.fog` (inert, NoFog shaders) + backdrop-tint
  approximation remain but are now redundant under the depth pass.
- **HandShakeCamera** (`AlterUpdate_HandShakeCamera`, single list, runs AFTER CameraPos/LookAt/Roll): a
  handheld wobble offsetting the active camera along its right/up by Perlin noise × `power`×`Rate`, at
  `frequency`. 1083 keys it 4× — a brief shake BURST at **t≈110.7s** (power 0→1→0, freq 10); negligible
  elsewhere. Verified: keys deserialize, shake applies to `GetCamera(targetCameraIndex)`.

### animationList channel — PORTED (the glowing daruma-ball gag toss "after the mic throw")
User-reported (D:/ppap/frames): *"the glowing after mic throw … still missing"* → clarified to a short glowing
thing right after a toss gesture. **It is NOT a mic glow** — in-engine diagnosis identified it as the gag
**daruma-ball** prop `pfb_chr_prop1401_00` (a stage object, layer 13, material `mtl_chr_prop1401_00` shader
`Gallop/3D/Prop/Toon/R` with a static **white `_EmissiveColor`**; the white ball with the blue rose that covers
the head in official frames ~6345/6400). It activates correctly via `objectList` (renderEnable f6321), but stayed
**buried in the character's torso (invisible)** because its toss/spin animation clip `anm_liv_son1083_prop` (0.83s,
animates the `Root` child up+forward out of the body) **never played** — the **`animationList` channel was
UNPORTED** (`AnimationObjectController` was bind-only). NOT a LiveProp emissive-scroll (an earlier theory, wrong),
NOT a particle/trail.
- **Ported (all decoded, RVAs noted):** new `LiveTimelineKeyAnimationData`/`…DataList`/`LiveTimelineAnimationData`
  (`Cutt/LiveTimelineDataList/`) + `AnimationUpdateInfo`/delegate (`Cutt/UpdateInfo/`), worksheet field
  `animationList`, dispatcher **`AlterUpdate_AnimationControl`** (decoded RVA `0x49D0320`: per group skip
  disabled/playmode → FindTimelineKey → build info; **`progressTime = (currentFrame − curKey.frame)/60`**, only
  `speed` interpolates toward the next key) → `OnUpdateAnimation` → **`StageController.UpdateAnimation`** →
  **`AnimationObjectController.UpdateStatus`** (decoded RVA `0x49795F0`: stop old clip on index change; re-sample
  only when changed or time moved; **`sampleTime = speed·progressTime + offsetTime`**) + `Initialize` (RVA
  `0x4979270`: builds the clip-name array from the Animation, disables the bundle's `playAutomatically`, resets).
  The clip is **sampled** at sampleTime each frame (timeline-deterministic / scrub-safe), the verified equivalent
  of the game's per-frame play. Live-scoped (subscribe/unsubscribe in StageController Awake/OnDestroy).
- **Group→controller binding (🔧 the one non-decoded bit):** the game maps the group label "AnimeObjA"/"AnimeObjB"
  → ID (`sLabelToIDAnimeObj`) → `_animationObjectControllerArray[ID]`; that per-live label→object table lives in
  the stage-settings master UmaViewer doesn't load (and UmaViewer's controller hierarchy order is REVERSED). So
  `StageController.BuildAnimeObjBinding` binds **data-drivenly by key-frame proximity** to each object's first
  `objectList` activation: prop1401 (activates f6321) → **AnimeObjB** (key at f6303, Δ18; the one-shot,
  wrapMode=1/Once); the always-on wash light → **AnimeObjA** (continuous figure-8, wrapMode=2/Loop). A group having
  `speed=1` at frame 0 while its object is hidden is a red herring — correlate by key proximity, NOT first-play.
- **Verified in-engine (unit-level):** `animationList` deserializes (2 groups); binding = `AnimeObjB→prop1401`,
  `AnimeObjA→wash`; `UpdateStatus` at f6330 samples the ball clip at **0.450s, Clamp/Once**, tossing `Root` out
  from buried `(0.40,2.07,4.44)` to `(0.66,3.94,6.56)` (the toss into camera view = the glowing ball; capture
  `Assets/Screenshots/mic_diag_play04.png` is the proven toss). 0 CS errors. **PENDING:** final full-frame A/B on a
  clean live reload (the C# rebuild's domain reload degraded the live's chara-motion state this session). The wash
  figure-8 sweep is now also driven (was static).

### (reference) authentic stage-lighting data
Authentic stage-lighting reference (from env ImageEffect `GlobalLightMapParam`/`DirectionalLightParam`):
LightmapColor ≈ (0.993, 0.998, 1.0), LightmapDensityColor (0.5, 0.5, 0.5), LightmapShadowColor (0.664, 0.685,
0.706), LightmapDensity 1.0; DirectionalLight rot (40, −250, 0). Firework prefabs:
`3d/effect/live/pfb_eff_live_firework_gray_02` + `…_kiku_02`. Hardcoded spawn/lighting values added here when wired.
