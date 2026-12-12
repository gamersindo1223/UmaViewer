# What UmaViewer has NOT ported — re-verified

**Historical inventory baseline, not a current completion verdict.** Rewritten 2026-11-20 after a full recheck; it supersedes the 2026-11-17 version and `UMAVIEWER_GAP_REPORT.md`.

**Current status (2026-12-03):** `ROADMAP.md` now marks Phases 2 and 5 partial because story-still prefab art is not rasterized; the other phase statuses are unchanged. Later source work supersedes matching-name and “nothing implemented” claims below; see the newest entry in `not_working.md`. The named Live classes now have source counterparts: Cyalume/UvMovie/OkeSwap are routed; board polygons are wired through Gacha replay; FlatOut has no production track binder; MiniChara has a typed resolver but no renderer. Story still rows are 133 sets / 140 page IDs / 175 ordered prefab layers (174 asset names present); the bundles contain GameObject prefabs and the project has no Spine renderer, so Gallery/Story still artwork is not rasterized. Support Gacha presentation source exists, while full album/effect and native fidelity items remain open in §2 and `not_working.md`.

Every number here was re-measured, and every port verdict was checked by reading code,
not by matching class names. Commands to reproduce are at the end.

---

## 0. What the earlier versions got wrong

| earlier claim | actual | evidence |
|---|---|---|
| "The port has NO `WashLightController`" — the "single highest-value port" | **Ported and wired.** | `Assets/Scripts/umamusume/Gallop/Live/Lighting/WashLightController.cs` (197 lines, from October RVAs) is published per camera at `LiveStageLightingSession.cs:106`. `CLAUDE.md:91-98` and `not_working.md` (11-19) reconcile this. Beam motion parity is unmeasured, which is a fidelity question, not a missing port. |
| The gacha dark-blue background comes from `GachaMainViewController.InitializeView` / `InitializeImageEffect` and needs RE | **Wrong cause, and now fixed.** | The game's `CutInHelper.CreateBackgroundOrthoCamera` (June `0x46F13E0`) calls `set_orthographic`, `set_orthographicSize`, `set_near/farClipPlane`, `set_cullingMask`, `set_allowHDR(0)` and `set_clearFlags(2)` = SolidColor, and **never** `Camera.set_backgroundColor` (`0x5822570`). The colour is therefore Unity's camera default **#314D79**. `InitializeImageEffect` only recreates a `GallopFrameBuffer`. The viewer fixed this on 2026-11-20 (`not_working.md` top entry; `GachaReplaySession.cs:359-367`; `GachaCameraBackground.cs:14`). |
| ~850 methods "READY, portable now" (`RenderUtils`, `DofDiffusionBloomOverlayPass`, `RenderingManager`, `ColorCorrectionPass`, `CharacterObject`, `Live3DSettings`, `LiveFaceController`, `CutInTimelineEasing`, …) | **Nearly all are ported under other names.** Several of the "reconstructed" bodies are pseudocode or stubs. | §3 below. |
| ~2,300 methods need RE (Gacha 549, Stage 431, Camera 530, …) | **~478 in scope.** The rest is race, home, training, UI dialogs and server code, which a model viewer does not port. | §4 |
| Nonlegacy body clips 0/27 bones; borrowed material reads; PMX physics disabled | **Cleared** on 11-17 and 11-19. | `not_working.md` entries dated 11-17 and 11-19 |
| 59,118 production lines; 1,474 tests; 288 gacha tests | **125,929** lines in the working tree (639 files), of which git tracks 302 files / 63,165 lines. **2,659** test attributes (1,463 `[Test]` + 1,176 `[TestCase]` + 20 `[UnityTest]`). 583 test attributes in gacha-named test files. | §6 |
| The Nov 3 dump has 36,331 types / 87,618 methods | **56,540 types / 350,474 methods.** The earlier dump came from a broken decoder. | `D:\il2cppdumper\_rea\NOV3_MIGRATION_STATUS.md` |
| `gapfinal.py` PORTED/READY verdicts | **Not usable.** They were based on the broken dump, keyed types by short name, and treated a missing class name as a missing port. | The script now exits; it is replaced by `_rea/verify/gapverify.py` |

---

## 1. Gaps the port itself declares open (newest entries in `not_working.md` / `CLAUDE.md`)

Read on 2026-11-20 06:00, with the result-UI status updated on 2026-11-24. The top of
`not_working.md` is the newest entry. It is edited frequently, so re-read it before acting
on this list.

- **Gacha 2D background composition** — `BackGround2DList` / orthographic-size
  composition (e.g. `crd108101_001`) and native split/wide-view composition.
- **Ten-gacha** replay not yet run with the 11-20 background fix.
- **Gacha session warnings (12)** — sorting layers, dry audio envelope, DSP, category,
  cue limit, priority, fog variant.
- **Facial/ear/tail DrivenKey rig** still samples through a legacy-flipped clone
  (`LiveNativeSystemTextResources.SamplingClip`); needs a real installed DrivenKey clip
  measured first.
- **Playable body adapter** evaluates with Manual scheduling (native uses GameTime);
  natural full-duration system-text playback through an authored live is not yet run.
- **Washlight beam motion parity** — unmeasured (see §0).
- **Workflow acceptance** — full duration, catalog, pixel comparison, custom/recommended
  casts, pause/seek/resize, live-to-live transitions.
- **36 compiler warnings** in the offline compile.

## 2. Gacha — what the viewer covers, and what it doesn't

The viewer covers **the character gacha** and now has a **support-card gacha presentation**
(`SupportGachaPanel`, `SupportGachaSequence`, `SupportGachaStage`). This remains a deterministic
viewer preview, not the game's draw/account/pity flow. The entries below are the 2026-11-20 audit;
update them from the current `not_working.md` status before treating them as current verdicts.

### Covered (renamed)

| game type | viewer | coverage |
|---|---|---|
| `GachaBGController` (74 methods) | `GachaStageController.cs`, `GachaStageGate.cs` | character path **19 of 21**; support/album path 0 of ~50 |
| `GachaBGController.GateDoor` | `GachaStageGate.cs` | all except its sound effects |
| `GachaCutContext` | `GachaPreviewRequest.cs`, `GachaBgmResolver.cs` | presentation inputs only. Draw logic is deliberately excluded (`GachaPreviewRequest.cs:5,25`) |
| `GachaCutIn*` (character cuts) | `GachaPreviewSequence.cs:45-78` | Opening, Cmn/SingleCmn, StepUp, R1R2/R3 GateStart, R1/R2, R3_1, R3SkillCutIn, CharaResult |
| `CutInOwnerGacha` | `GachaReplaySession.cs`, `GachaStageCamera.cs`, `GachaPreviewConditions.cs` | mostly |
| `GachaCutInHelper` | `GachaReplaySession.cs:811-825,1018`, `GachaAudioNative.cs:41`, `GachaStageCamera.cs` | mostly |
| `GachaMainViewController` (36 methods) | `LoadCore`, `GachaBgmPlayer.cs`, `GachaReplaySession.cs` | about half (character path) |
| `GachaFlashCharaNamePlate` | `GachaNameplatePresenter.cs` | texture, title, action |
| `GachaFlashCharaComment` | `GachaCommentOverlay.cs` | in/out, companion animator |
| Master data | direct queries in `UmaDatabaseController.cs:559-593` | the tables a viewer needs |
| Background colour | `GachaReplaySession.cs:359-367`, `GachaCameraBackground.cs` | **fixed 2026-11-20** |
| Normal single/multi results | `GachaResultOverlay.cs`, `GachaReplayHud.cs` | **implemented in source 2026-11-24**; ordered cards, titles, rarities and Continue. Focused tests compiled, not executed; actual replay unverified |

### Not ported — presentation (a viewer would want these)

1. **Support-card gacha native parity remains incomplete.** The preview presentation and
   deterministic draw flow now exist in `SupportGachaPanel`, `SupportGachaSequence`, and
   `SupportGachaStage` (see the 2026-11-28 `not_working.md` entry). Remaining work is concentrated
   in the native album/bookmark/photo-frame/card-effect paths and their nested `AlbumPage`/`Effect`
   behaviors. The older missing-cut/flash checklist below this inventory is not a current verdict.
2. **Native cut-in easing.** `GachaTimelineMath.cs:46` and `GachaMirrorTrack.cs:240`
   throw `NotSupportedException` for native easing types. The implementation already
   exists in the live path: `Gallop/Live/Cutt/Enumeration/LiveTimelineEasing.cs` has
   the same 41-value enum in the same order and all 41 functions. Gacha references it
   0 times. **This is the cheapest real port in this document — no RE needed.**
3. **Character-gacha sound effects** — gate door `snd_sfx_gacha_015/016/017`, nameplate
   004/005/006, comment 003/025 remain separate from the support-draw cue map. Support draw cues
   are mapped in `SupportGachaSfx`; the old “no `snd_sfx_gacha` literal” scan is stale.
4. **Nameplate extras** — piece flashes, the "new" label/icon,
   TAT `tat_gacha_eff_chara_complete00`.
5. **Five-draw** (`GachaCutInFiveCmn`). Only 1 or 10 draws are accepted
   (`GachaPreviewRequest.cs:20`).
6. **All-gates open** (`GachaBGController.SetGateOpen()`, called by
   `GachaCutCharaResult.Play`). There is no Completion-phase handling.
7. **`OnSimpleCommand`**. Only CharaNameFlashIn/Out are handled
   (`GachaReplaySession.cs:1028-1037`). GachaEffectPlay/Clear, Album\*, Photo\*,
   SupportCardFlash\* and ResultStart are raised as an event that only tests subscribe to.
8. **Non-comment Flash tracks** throw `NotSupportedException` (`GachaReplaySession.cs:424`).
9. Card cameras (`_cardBGCamera` / `_cardCamera`, depth 16/17);
    `R3SkillCutIn.SetupRuntimeFade`; `IsInPauseModelAnimation`.

### Not ported — and correctly so (game client, not presentation)

`MasterGachaDatabase` (80 methods), `GachaHomeTopUI` (75), `PartsGacha*` (51 classes),
`DialogGacha*` (31 classes), `GachaExecutor`, `GachaExecutableUnit`,
`GachaExchangeableUnit`, `GachaResultSet`, `TempData.GachaTempData`,
`TutorialGachaTopViewController`. These are purchase dialogs, server executors,
banner/draw master tables and tutorial flow. The viewer excludes them on purpose: "never a
request to the game's draw/account API" (`GachaPreviewRequest.cs:5`). Counting them as a
gap is what inflated the earlier figure to "549 Gacha methods".

## 3. The earlier "READY, portable now" list, checked type by type

| game type | verdict | viewer evidence |
|---|---|---|
| `WashLightController` | **ported, same name** | see §0 |
| `RenderUtils` | ported, split across files | `RendererMaterialLease.cs:81-88`, `PoolWater.cs:406-442`, `LiveNativeCharacterRenderFeature.cs:32,354`, `LiveNativePostRenderer.cs:46` |
| `DofDiffusionBloomOverlayPass` | ported, renamed | `RenderPipeline/LiveNativePostRenderer.cs` — CoC `:35`, bloom `:302-322`, blur `:324-358`, diffusion `:360-371`, old DOF `:524-569` |
| `ColorCorrectionPass` | ported, renamed | `LiveNativeColorCurves.cs:9-60` (corrects the reconstruction's `i/255` to `i/256`) |
| `RenderingManager` | replaced by a different design | `PoolWater.cs:12`, `LensFlareManager.cs`, `LiveRenderSession.cs:512-520`, `LiveNativeFrameBuffer.cs:27` |
| `CascadeShadow(ForRace)` | not applicable (race) | live shadows: `LiveNativeShadowRenderFeature.cs:157-183` |
| `Live3DSettings`, `Live3dData` | ported, renamed | `Live/LiveSettingsParser.cs` |
| `LiveFaceController` | ported, renamed | `FaceDrivenKeyTarget.cs:1017,1159,1211`, `Live/LiveNativeEyeBlink.cs`, `LiveNativeSystemTextEyes.cs:10` |
| `CutInTimelineEasing` | ported for live, **not wired into gacha** | §2 item 2 |
| `CharacterObject` | **partial** | missing `SetEmissiveScale`, sweat locator, motion noise. Most of the rest is in `LiveActiveOutfitOwner.cs`, `LiveTimelineCharaLocator.cs`, `LiveNativeCharacterShadowOwner.cs`. 25 of the 35 claimed "reconstructed" bodies exist only as raw Hex-Rays. |
| `TimelineCharacter` | **partial** | missing: CySpring cloth disable/warm-up, body blend, run-motion speed, dirt/wet flags |
| `CutInBgModel` | **partial** | missing: mul-colour, audience/glowstick control, billboard targets, cross-fade |

The reconstruction itself is less ready than the old report said, too:

- `decoded_windows/Lighting/WashLightController.cs` covers only 10 of 69 bodies (its own
  header says so). Its projection methods call placeholder helpers. It mislabels a
  constant: `1106247680` is 30.0f, not 32.0f.
- `DofDiffusionBloomOverlayPass`: 5 of 8 bodies are pseudocode.
- `CutInTimelineEasing`: 12 `NotImplementedException` throws.
- `CutInBgModel`: 12 of 16 bodies are pseudocode.

The viewer's own versions are better than the reconstruction in each of these.

## 4. What is left in scope, measured

In-scope types are those in `Gallop.Live*`, `Gallop.CutIn*`, `Gallop.RenderPipeline`,
`Gallop.ImageEffect`, `Gallop.LightProbe`, `Gallop.MotionSe`, `KeyframeCamera`, plus gacha
presentation types. Counts are of methods with an implementation in the Nov 3 build:

| verdict (by name / RVA citation — a **floor** for ported) | types | methods |
|---|---:|---:|
| ported under the same class name | 789 | 4,945 |
| named in code and an RVA cited | 55 | 1,021 |
| named in code only | 178 | 1,118 |
| not named in the viewer, reconstruction exists | 468 | 2,075 |
| not named, no reconstruction | 318 | **478** |

These counts and the table below are the 2026-11-20 snapshot; subsequent work changed several
rows. §3 shows why name-only counts are an **upper bound**, not a measurement of current unported
code. The list is retained as a historical lead set; consult the 2026-12-03 status at the top and
`not_working.md` before treating any row as a live gap. Largest types with no viewer mention and
no reconstruction at the time of that snapshot:

| methods | type |
|---:|---|
| 35 | `Gallop.CutIn.Cutt.CutInTimelineFlatOutController` |
| 24 | `Gallop.Live.Director.LiveLoadSettings.RaceInfo` (race; likely not applicable) |
| 20 | `Gallop.GachaBGController.AlbumPage` (support gacha, §2) |
| 19 | `Gallop.CutIn.Cutt.CharacterBoardPolygonShadowController` |
| 16 | `Gallop.CutIn.Cutt.CutInTimelineCharacterBoardPolygon` |
| 15 | `Gallop.GachaCutBase` |
| 14 | `Gallop.Live.FakeLightSource` |
| 12 / 11 | `Gallop.GachaFlashCharaNamePlate` (extras), `Gallop.GachaFlashSupportCard` |
| 11 / 11 / 9 / 9 / 8 | `Live3dData.CyalumeOverrideData`, `.MiniCharaData`, `Live3DSettings.UvMovieData`, `Live3dData.OkeSwapData`, `.MusicResourceOverrideData` |
| 8 | `Gallop.Live.LiveScreenCaptureController`, `Gallop.Live.Props.CySpringOwnerImpl` |

None of these has been checked line by line the way §2 and §3 were. Treat them as
leads, not verdicts.

## 5. Why matching on names is not enough

- **The viewer renames.** Examples: `GachaBGController` → `GachaStageController`,
  `DofDiffusionBloomOverlayPass` → `LiveNativePostRenderer`, `LiveFaceController` →
  `LiveNativeEyeBlink` + `FaceDrivenKeyTarget`. A name scan can only give a floor.
- **The viewer cites the October build.** Of 335 `Type.Method 0xRVA` provenance
  comments, 178 resolve inside the named method in October, 53 in June, and **0 in
  Nov 3**. An RVA-citation scan must use the October dump (`_dump_oct`, read-only),
  and must accept addresses *inside* a method, since comments often point at a
  specific instruction.
- **Most of the viewer is uncommitted.** All 38 `Assets/Scripts/Gacha/*.cs` files and
  190 of 207 test files are untracked, and 102 tracked files have local changes; HEAD
  is from 2026-11-04. A scan of the git tree alone sees about half the code.

## 6. What is implemented (measured 2026-11-20)

| | value | how measured |
|---|---:|---|
| production C# in `Assets/Scripts` (excl. Plugins) | **639 files / 125,929 lines** (109,349 non-blank, non-comment) | `find … -name '*.cs' -not -path '*/Plugins/*' \| xargs cat \| wc -l` |
| of which tracked by git | 302 files / 63,165 lines | `git ls-files` |
| tests (`Assets/Tests`) | 207 files / 50,696 lines | |
| test attributes | 1,463 `[Test]`, 1,176 `[TestCase]`, 20 `[UnityTest]` | regex `\[\s*Test\s*[\]\(]` etc. |
| Python tests (`tests/`) | 7 files / 190 test functions | |
| shaders | 406 `.shader` + 326 `.hlsl`/`.cginc` | |
| gacha production | 38 files / 9,749 lines | |
| gacha-named test files | 35 files / 10,291 lines / 583 test attributes | `not_working.md` 11-20 reports 604 gacha tests passing |

## Reproducing

```bash
# corrected dump + in-scope verdicts (floor for PORTED; see §5)
python -I D:\il2cppdumper\_rea\verify\gapverify.py --subsystem Gacha --json gv_gacha.json
# which build the viewer's RVA comments cite
#   (inline script in this session; see NOV3_MIGRATION_STATUS.md §7 for the result)
```

`gapverify.py` verdicts: PORTED (same class name), CITED (named + RVA cited), MENTIONED,
READY (reconstruction exists, not named), NEEDS_RE. Only the hand-checked rows in §2 and
§3 are verdicts. Everything else from the script is a lead.
