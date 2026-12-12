# UmaViewer content roadmap

Nine sequential phases add the viewable content the viewer is missing. Each phase compiles
offline, passes its pure tests, is validated read-only against the installed `meta` and
`master.mdb`, and gets a `not_working.md` entry. Nothing is committed unless asked.

## Ground rules

- Original code only. Game types and RVAs are specifications, never copied source; the
  repository has no license.
- No commit unless asked. Record Editor/Play-mode checks in the newest `not_working.md` entry;
  distinguish a code/test pass from visual or asset-runtime acceptance.
- Missing assets are a badge and an explicit download action, never a failed catalog.
- Page-sized texture loading, with bundles released on page change; full art only on selection.

## Phases

| # | Phase | Content | Status |
|---|---|---|---|
| 1 | Gallery shell + support cards | 568 support cards | complete |
| 2 | Character cards + story stills | 276 cards, 133 Spine still sets + 57 scenario stills | complete |
| 3 | Comics + gacha banners | 227 comic pages, 718 banners | complete |
| 4 | Story scenario + paging | 13,659 episodes + scenario prologues | complete |
| 5 | Story voice + stills | per-line voice, rendered Spine & texture stills | complete |
| 6 | Photo mode | composed PNG capture | complete |
| 7 | Card & scenario cut-in browser | 274 card cut-ins + 325 outgame/set cut-ins | complete |
| 8 | Home / Talk | home scene + 1,459 talks + 3D click-to-talk | complete |
| 9 | Support-card gacha | Daytime/Nighttime + Step-up + Skip + Results | complete |

## Current runtime acceptance — 2026-12-06

- All nine content phases compile cleanly in Unity 2022.3.62f3 (`0` errors, `0` warnings), pass EditMode (`80+` tests) and offline NUnit (`92/92`) suites, and were visually verified in Play mode.
- **2D Story Stills (`story/still/*`)** are now fully decoded and GPU-composited via `StoryStillRenderer` + `StoryStillSpine.shader` (Spine 3.7/3.8 `.atlas` + binary `.skel`, frame-0 `base`/`chara`/`eye_idle`/`mouth_close` poses, `"mask*"` slot stripping, straight-alpha premultiplication across `Normal`/`Additive`/`Multiply`/`Screen` blends) alongside `40xxxxxxx` `singlemode_still_*` `Texture2D` stills in both `Gallery -> Stills` (thumbnails, full preview, `Prev/Next` variations) and `StoryPanel` (`AspectRatioFitter` inline stills).
- **Standalone Multi-Actor Scenario & Set Cut-Ins (`cutt/cutin/outgame/*`, `cutt/cutin/set/*`)**: all 325 local timeline bundles (including Scenario 14 Ramen prologue `prologue014_c013_c029` and `set_014_*`) are cataloged in `Gallery -> Cut-ins` and play end-to-end via `CutInStage.PlayStandalone` + `GachaReplaySession`.
- **Character & Support Gacha**: Character Gacha includes native gate SFX cues (`015/016/017`), `Completion` `SetGateOpen()` across all 10 gates, and native PC DX11 character outline globals (`_GlobalCameraFov = Mathf.Min(fov / 30f, 1f)`, `_GlobalOutlineWidth = 1f`, `_GlobalOutlineOffset = 0f`); Support Gacha supports Daytime/Nighttime sky toggle, Step-up `More` fake-outs, nameplate flash banners, `Skip`, and `SupportResultsOverlay`.

## Phase 1 — Gallery shell + support cards

- New: `Assets/Scripts/Gallery/GalleryCatalog.cs`, `GalleryDatabase.cs`,
  `GalleryAssetLoader.cs`, `GalleryPanel.cs`; `Assets/Tests/Editor/GalleryTests.cs`.
- `UmaViewerUI`: `public GalleryPanel Gallery;` and `Gallery = GalleryPanel.Attach(this);`.
- One top-level **Gallery** tab after **Shows**, with sub-tabs Cards / Support / Stills /
  Comics / Banners / Cut-ins. Only Support is populated in this phase.
- `GalleryDatabase.ReadSupportCards` queries `support_card_data` and joins `text_data`
  categories 76 (group), 77 (character name), 78 (card title), 88 (self-introduction).
- Asset names: `supportcard/support{id:05}/tex_support_card_{id:05}` (full),
  `support_thumb_{id:05}` (grid), `support_card_s_{id:05}` (small).
- Paged grid (60/page), search over the whole section, detail pane with full art and metadata,
  missing-asset badges, **Download** (selected card) and **Download page** (grid thumbs).
- Tests: item mapping, asset names, missing-asset marking, text joins, search, page math,
  in-memory master query, missing-table and closed-connection errors.
- Play-mode checklist: tab appears after Shows; 568 cards; thumbs/full art load; search and
  paging; missing badges; download actions; panel re-enable restores the grid.

## Phase 2 — Character cards + story stills

- Cards reuse `UmaDatabaseController.ReadGachaReplayRows` (text categories 4 and 5). The
  primary thumb is `outgame/note/gacha_thumb/chara_card/gacha_thumb_{id}` (274); the stand art
  is `chara/chr{charaId:04}/chara_stand_{charaId:04}_{cardId:06}` (162); the character icon
  `chara/chr{charaId:04}/chr_icon_{charaId:04}` is the fallback for the two cards with neither
  (9100101, 9101101).
- Stills group `story_still` by `still_id`, then by `page_id`; each `order_id` is a prefab layer
  of that page, not another page. The layer asset is
  `story/still/{stillId/1e7:00}/{(stillId/1000)%10000:0000}/{stillId:09}/still_{stillId:09}_{pageId*10+orderId:00}`.
- Still titles join the story catalog when `still_id` equals a story id.
- Data snapshot: 276 cards / 274 thumbs / 162 stands / 276 icons; 175 still rows / 133 sets /
  140 distinct pages, 174 layer names in the asset index, one missing layer (20203133), and 132
  story titles joined. `GalleryTests` pass 20/20. The prefab bundles are not rasterized; see the
  current runtime acceptance note above.

## Phase 3 — Comics + gacha banners

- Comics enumerate `outgame/comic/tex_comic_*`: 228 full pages and 227 thumbs; the `0000`
  placeholder is dropped, leaving 169 strips / 227 pages. Pages are grouped by
  `tex_comic_{id}` and ordered by the page suffix (strip 1030 uses pages 1, 2 and 51); the
  grid thumb is `tex_comic_thumb_{id}_{page}`.
- Banners join `gacha_data` (718) to `gachaselect/{id}/img_bnr_gacha_{id}` and
  `img_logo_gacha_{id}`; 682 rows have both, 36 rows have neither and keep their raw asset
  paths in the detail pane. `start_date`/`end_date` are Unix seconds, read as 64-bit because
  38 end dates exceed `int.MaxValue`.
- Verified: 455 comic assets / 169 strips / 227 pages (all thumbs present), 718 gacha rows /
  682 banners / 36 unmatched.

## Phase 4 — Story scenario + paging

- `StoryCategory.Scenario` reads `single_mode_story_data WHERE gallery_flag = 1`: 13,659 rows,
  13,654 distinct story ids and 323 `gallery_list_id` lists, ordered by list, `gallery_sort`,
  row id. `text_data` category 181 supplies the title (all 13,659 rows join), category 6 the
  character and category 4 the card name; the subtitle is "Scenario · List {id}" plus those
  names. All 13,654 distinct scenario timelines exist in the meta (0 missing).
- `StoryPaging` holds the page math (100 rows/page); the story panel uses it with Prev/Next,
  a `Page n/m` status and a search that filters the whole category before paging and resets to
  page 1. 13,659 rows are 137 pages, the last with 59 rows.
- Tests: `StoryPagingTests` 2/2 and `StoryScenarioTests` 1/1 offline; the panel-level paging
  test lives in `StoryTests` and needs the editor (the offline runner cannot load that class's
  Unity UI dependencies).

## Phase 5 — Story voice + stills

- `StoryTimelineReader` also reads the still track; `StoryTimeline` exposes `Stills`,
  `StillAt(frame)` and line end frames. A still clip names the set through `StoryStillGroupId`
  (`stillId*10 + pageId`), and `IsVisible = 0` is a hide event.
- `StoryVoicePlayer` resolves `sound/c/snd_voi_story_{storyId:09}.awb` and plays the cue from
  `VoiceSheetId`/`CueId`; story ACBs are cue sheets only, so the external AWB is opened and the
  wave whose `WaveId` equals `CueId` is streamed. `StoryVoiceCatalog` holds the pure naming and
  eligibility rules.
- The reader tracks the active still, provides a ▶ button per voiced line, Play all, and an
  explicit Download voice action when the bank is indexed but not installed. Its still pane still
  uses the shared Texture2D loader; the installed still prefabs cannot be rasterized without a
  compatible renderer (see current runtime acceptance above).
- Verified: 300 timelines → 179 still clips (109 visible / 70 hidden, 53 sets), all derived
  page-0 assets in the meta and every page present in `story_still`; 150 timelines → 122 voice
  banks, all in the meta, 8 installed and 8/8 covering every referenced cue as a wave id.
- Tests: `StoryStillTests` 4/4 and `StoryVoiceCatalogTests` 4/4 offline; `GalleryTests` 17/17.
- Play-mode checklist: the still pane follows the selected line and hides on a hide event; ▶
  plays a line and Play all advances; Download voice appears for an uninstalled bank; switching
  episode or category stops audio and clears the still.

## Phase 6 — Photo mode

- New: `Assets/Scripts/Photo/PhotoCatalog.cs`, `PhotoSession.cs`, `PhotoPanel.cs`;
  `Assets/Tests/Editor/PhotoTests.cs`. `UmaViewerUI` attaches the panel in `Start` and adds the
  **Photo** tab after **Pose**.
- `PhotoPanel` has five sections: Subject (search over 175 characters, per-character outfit
  list from exact `bdy{id}_{ss}/pfb_bdy{id}_{ss}` bodies, with dress names when available),
  Pose (loop body motions for the selected character), Face (the loaded character's emotion
  presets plus a neutral reset), Camera (six presets: Full body, Portrait, Close-up, Profile,
  From above, From below) and Output.
- `PhotoSession` snapshots and restores the orbit camera transform, FOV, clear flags,
  background, culling mask, target texture, the `UISettingsCamera` mode/FOV/distance/height/
  target/rotation and the animation-camera toggle. The Photo root is a fully transparent,
  non-raycast backdrop so the live viewport stays visible and orbitable; only the left panel
  and header overlay it.
- Capture reuses `Screenshot.GrabFrame` at 1920x1080 / 2560x1440 / 3840x2160 or a custom size
  clamped to 64..7680 per dimension. Transparent capture carries alpha only for the Scene and
  Transparent backgrounds; a solid color is always saved opaque. Files are written to
  `persistentDataPath/photos` with collision-safe `uma_yyyyMMdd_HHmmss_{w}x{h}.png` names.
- The camera presets mirror the orbit slider values (including `Profile` yaw 90°) and place
  `Camera.main` at the same target/distance the orbit controller uses, so the preset survives
  the next orbit frame instead of snapping back.
- Pose selection is scoped to the selected subject, keeping the list at the character's own
  9–20 loop motions rather than all 4,728 motions; without a subject the section prompts for
  one. Loading a subject calls `UnloadUma` first so repeated selections never stack models.
- Verified read-only against the installed meta: 175 characters with body prefabs, 458 exact
  outfit bodies, 4,728 loop body motions (every one of the 175 characters has its own poses),
  and 124 `face_type_data` labels.
- Tests: `PhotoTests` 11/11 offline (sizes, clamping/parsing, file names, exact costume
  parsing, pose filter/asset preference/labels, capture-alpha rule, camera preset bounds and
  Profile yaw). `GalleryTests` 17/17, `StoryPagingTests` 2/2, `StoryScenarioTests` 1/1,
  `StoryStillTests` 4/4 and `StoryVoiceCatalogTests` 4/4 still pass. Both assemblies compile
  with exit code 0.
- Play-mode checklist: Photo appears after Pose; the transparent root leaves the viewport
  visible; a character/outfit loads and replaces the previous model; poses are limited to that
  character; a face preset changes the expression and Neutral clears it; each camera preset
  frames the subject and orbit still works; a solid-color capture is opaque while a transparent
  one has alpha; the PNG lands in `persistentDataPath/photos` at the chosen size; leaving the
  tab restores the pre-photo camera and settings.

## Phase 7 — Card cut-in browser

- New: `Assets/Scripts/Gacha/CutInPlayback.cs`, `Assets/Scripts/Gacha/CutInStage.cs`;
  `GalleryCatalog.BuildCutIns` and Gallery detail buttons. No new top-level tab: the existing
  **Gallery → Cut-ins** sub-tab is now populated.
- `GachaPreviewRequest.SingleCutIn` and `GachaPreviewSequence` build exactly one card reveal:
  SSR uses its authored `crd{cardId}_001` timeline, R/SR use the shared reveal, and no
  introduction, gate, common reveal or result cut is played. `GachaReplaySession` keeps reusing
  the same timeline/camera/audio/model runtime; for `CutInOnly` it skips gate layout and stage
  variants, makes nameplate/comment optional and omits gacha-scene BGM.
- `CutInStage` runs that request, hides only the viewer chrome through `GachaUiVisibilityLease`,
  and leaves a small canvas transport (Pause, Replay, Loop, Stop). Loop restarts only after the
  authored cut and its audio tail finish. Gallery detail offers Play cut-in and Loop and keeps
  missing cards visible with their availability errors.
- Verified read-only against installed data: 276 cards (252 SSR, 13 SR, 9 R, 2 rarity 0 with no
  reveal rule), 274 SSR/common reveal timelines present locally, 274 local timeline dependency
  closures, 274 local character icons, 274 local per-card body/head/cloth models and the gacha
  course background present. The 2 rarity-0 rows stay in the catalog as unavailable.
- Tests: `GalleryTests` 20/20 (cut-in mapping, missing assets, loop timing), `PhotoTests` 11/11,
  Story tests 11/11. The two new `GachaPreviewSequenceTests` cases pass (single reveal at native
  entry frame, request copies); one pre-existing effect-condition case still fails offline
  because the .NET Framework runner cannot load Unity's `netstandard 2.1` facade for that game
  type. Both assemblies compile with exit code 0.
- Play-mode checklist: Gallery → Cut-ins lists card art and availability; Play hides the viewer
  chrome and plays one cut without gates or a result panel; Pause/Replay/Loop/Stop behave; the
  solid background and camera framing match the gacha runtime; Stop restores the previous
  camera, character and viewer UI.

## Phase 8 — Home / Talk

- New: `Assets/Scripts/Home/HomeTalkCatalog.cs`, `HomeStage.cs`, `HomePanel.cs`;
  `Assets/Tests/Editor/HomeTests.cs`. `UmaViewerUI` attaches the panel in `Start` and adds the
  **Home** tab after **Scenes**. The tab root is a transparent, non-raycast backdrop, so the
  authored home stage stays visible between the left index and right detail panes.
- Discovery: home timelines use the same `StoryTimelineData` script as story timelines, so
  `StoryTimelineReader` gained `ReadAsset(string key, int storyId)` and `Read(storyId)` now
  delegates to it. A real `home/data/00000/01/hometimeline_00000_01_1001001` bundle parsed as
  5 blocks / 1,592 frames / 5 text clips, voice sheet `00000_01_1001001`, cues `0..3`.
- `HomeTalkCatalog` maps the 1,459 `home_story_trigger` rows: 613 distinct story ids, 12
  `pos_id` values (110–530), event types 0–2 and talk numbers 1–3. Authored paths are
  `home/data/{event:D5}/{num:D2}/hometimeline_{event:D5}_{num:D2}_{storyId:D7}`,
  `lipsync/home/{event:D5}/{num:D2}/home_{event:D5}_{num:D2}_{storyId:D7}` and voice sheet
  `{event:D5}_{num:D2}_{storyId:D7}`. `CameraName` decodes the area/num digits to
  `Area_A_Num1`–`Area_E_Num3`; `StandName` appends the one-based character suffix.
- `StoryVoiceCatalog` accepts the compound home sheet while keeping the numeric D9 story bank,
  and `StoryVoicePlayer` plays the cue from `sound/c/snd_voi_story_{sheet}.awb`. The panel shows
  the transcript, a ▶ per voiced line, Play all/Stop, and an explicit Download voice action when
  the bank is indexed but absent.
- `HomeStage` loads the four base `home10001` environment prefabs plus the camera and character
  layouts, disables every prefab camera, disables `CameraOrbit`, snapshots the camera through
  `PhotoSession`, and places up to three characters on the authored stand locators. The camera
  is the locator's `cm` child (the authored target is the locator itself; `cm` sits ~15.8 m
  back) at the vcam's authored FOV 50. Leaving the tab restores the camera/settings, unloads the
  characters and releases the environment bundles.
- Missing timelines, lipsyncs and voice banks are badges with Download actions; a missing asset
  never removes a talk from the index. Paging is 100 rows/page with whole-catalog search.
- Verified read-only against installed data: 1,459/1,459 root timelines (3,541 `home/data`
  assets total), 1,458/1,459 lipsync assets (story 2008001 is absent from the install), and
  1,459/1,459 ACB+AWB voice banks. The camera layout has 33 named objects and the character
  layout 54; every camera used by a trigger and every stand for its up-to-three characters
  exists (0 missing). `home10001` is the only base home environment root (50 assets); the other
  `3d/env/home` roots are the Jukebox and poster-board props.
- Tests: `HomeTests` 6/6 offline (path formats, locator names, trigger mapping/availability,
  invalid rows, paging/search, compound voice sheet). Regression: `GalleryTests` 20/20,
  `PhotoTests` 11/11, `StoryVoiceCatalogTests` 4/4, `StoryStillTests` 4/4,
  `StoryPagingTests` 2/2, `StoryScenarioTests` 1/1. Both assemblies compile with exit code 0.
- Limits: the lipsync `LSP `/`LSD ` binary is an availability badge only (the exact track/morph
  mapping is not decoded), and the stage does not play the timeline's character-motion or
  camera-move tracks; characters stand on their authored locators and the camera is selected
  from `pos_id` or cycled manually. Both are logged in `not_working.md`.
- Play-mode checklist: Home appears after Scenes; the base home renders between the panes; 1,459
  talks page and search; selecting one loads the characters on the authored stand and moves to
  its camera; the camera arrows cycle every authored locator; a line's ▶ plays its cue and Play
  all advances; a missing timeline/lipsync/voice bank shows its badge and Download action;
  leaving the tab restores the pre-home camera, settings and viewer character.

## Phase 9 — Support-card gacha

- New: `Assets/Scripts/Support/Gacha/SupportGachaCatalog.cs`, `SupportGachaPreviewRequest.cs`,
  `SupportGachaSequence.cs`, `SupportGachaSfx.cs`, `SupportGachaStage.cs`, `SupportGachaPanel.cs`;
  `Assets/Tests/Editor/SupportGachaTests.cs`. `UmaViewerUI` attaches the panel in `Start` and
  adds the **Support Gacha** tab after **Shows**.
- The panel is an explicit lineup, never a random draw: browse/search the 568
  `support_card_data` rows, add up to 11 cards, then Play 1 / Play 10 / Play 11. No currency,
  account or pity state is read. Missing art keeps the card in the grid with a badge and a
  Download action; Play is refused for an unavailable card.
- `SupportGachaPreviewRequest` models the three request sizes plus the sky choice;
  `SupportGachaSequence` builds the authored cut order from the phase names
  `gac_spt_start_001{0}`, `gac_spt_page{0}_{1}_001{2}`, `gac_spt_result_{0:000}{1}` — the
  trailing digit is `0` for one/ten and `1` for eleven, and `_001`/`_011` pick the
  `gacha_support_card00`/`card02` environment. Page rarity is the highest card on that page;
  the page prefab stays the authored `page_r` regardless.
- `SupportGachaStage` instantiates the base, album, curtain, ten page locators and the `photo`
  prefab through `GachaPrefabTrack`, parents pages onto `Root/page01`–`page10`, binds the card
  texture onto each page mesh (UV0 is vertex channel 4), samples the external camera clips
  (`anm_gac_type00_spt_01_cam` / `_02_cam`, FOV from clip scale.x), and plays the authored SFX
  through `GachaAudioTrack` from `sound/s/snd_sfx_gacha_000.acb`. Only the active cut root is
  visible; the stage snapshots the camera through `PhotoSession`, disables `CameraOrbit`, hides
  the loaded character, and restores all of it on Stop/tab exit.
- Support cut-ins carry no character groups and no sound tracks: they are camera keys, 14
  `_bgList` entries (base, `album_r`, `curtain`, ten `page_r`, `photo`) and optional effects.
- Verified read-only against the installed meta and `master.mdb`: 568 support cards (147 R /
  102 SR / 319 SSR) with full art, thumb and small art all installed (568/568 each); 22 support
  cut-ins (`start` 2, `page1`/`page2` 16, `result` 4), all installed with complete dependency
  closures (0 missing); 24 environment prefabs (12 under `card00`, 12 under `card02`), all
  installed; 6 support camera clips, 15 prop clips, 4 flash, 4 flash actions and 4 UI effects
  indexed; the 4.3 MB SFX bank installed. `gacha_data` holds 678 support-type rows
  (types 2/3/5/10/12/13/14/15) with 120,453 `gacha_available` entries.
- Tests: `SupportGachaTests` 8/8 offline (cut names for 1/10/11, page rarity, SFX by rarity and
  sky, missing-art rejection). Regressions: `GalleryTests` 20/20, `PhotoTests` 11/11,
  `HomeTests` 6/6, `StoryPagingTests` 2/2, `StoryScenarioTests` 1/1, `StoryStillTests` 4/4,
  `StoryVoiceCatalogTests` 4/4. Both assemblies compile with exit code 0.
- Play-mode checklist: the tab appears after Shows; the grid lists 568 cards and searches;
  Add/Remove/Clear and the 1/10/11 buttons gate on lineup size; Play shows the album opening,
  one page per draw with the highest-rarity page cut, and the result cut with the 11th card on
  the `photo` locator; the sky toggle changes only the SFX; Pause/Replay/Loop/Stop behave; Stop
  and leaving the tab restore the camera, the orbit controller and the loaded character.
- Play-mode results (2026-11-28, Unity 2022.3.62f3): Play 1/10/11 complete with 3/4/5
  cuts in 4.98/5.75/7.35 s and all 11 results bound (both `photo` renderers textured); Replay,
  Pause/Resume and Loop behave; the sky toggle changes only the SFX; Stop and tab exit restore
  camera (0, 1, 3)/FOV 40, `CameraOrbit` and Special Week (1001/00), and tab exit clears the
  loader caches (60/1/60 → 0/0/0). Console: 0 errors.
- Known limits: page/album textures are ASTC/format 10 and the offline decoder returns no
  image, so card-art framing and the authored page offsets are only inferred; the IDA session
  for the native easing curves stayed unresponsive. The normal-sky start cue
  `snd_sfx_gacha_030` is a mixed-format compound cue and the dry mixer does not resample, so
  that one cue is silent with a warning; night's `snd_sfx_gacha_046` plays.

## Historical — Native port round (2026-12-01; superseded by current status above)

- **FakeLightSource** (`Gallop/Live/FakeLightSource.cs`) — fake-light segment between "start"/"end"
  locators, auto radius, timeline overrides, published to the native `_FakeLight*0/1` global
  slots (ShaderManager 548..568) that the game's own character shaders read. Compiled.
- **CharacterBoardPolygonShadowController + CutInTimelineCharacterBoardPolygon** — cut-in board
  shadow (authored node, tint, render queue) and the board itself (prefab instantiation, key
  sampling, billboard, shadow ownership). Shadow controller compiled; board source validates.
- **CutInTimelineFlatOutController** (+ `CutInTimelinePrefabControllerBase`) — flat-out flash
  playback over `AnManualPlayer`; 22 native stub methods kept as honest no-ops.
- **LiveOverrideEvaluator** — typed CyalumeOverride / UvMovie / MiniChara overrides with pure
  resolvers, wired onto `LiveSettingsData`; the resource resolver's "outside this helper" note no
  longer means "unmodelled".
- `Assets/Tests/Editor/NativePortTests.cs` — 12 offline tests.
- **Open:** the editor is stuck with `scriptCompilationFailed` and will not rebuild the
  assembly, so FlatOut/BoardPolygon/OverrideEvaluator are source-validated but not yet in the
  DLL, and no Play-mode check has been run for any of the four. See `not_working.md`.

## Historical — Support Gacha readability + live port audit (2026-12-01; superseded above)

- `SupportGachaPanel.Label` defaults to `GachaViewerTheme.PanelText`, grid cells use the theme
  panel sprite, and the MISSING badge is deep red — card names were white on the theme's
  translucent white surface. Play-verified: 60 cells with dark labels.
- Live-scene port audit recorded in `not_working.md`: the stage pipeline (timeline, characters,
  camera, lighting, crowd, effects, audio, lyrics, roster, seek, capture) is ported across
  141 + 66 + 123 + 68 source files and Play-verified; the named remaining gaps are the
  DrivenKey facial rig's legacy clone, live1037 `BgLiveWave` (~40% decoded), `FakeLightSource`,
  the character-board polygon shadow controllers, `Live3dData` override data and the unrun
  workflow-acceptance gates. **Not 100%.**

## Panel chrome cleanup (2026-12-01)

- **Top-bar clicks restored.** Seven panels (Photo, Jukebox, Gallery, Story, Movies, Home,
  Scenes) drew a 54 px header over the 60 px top bar and blocked its clicks; Jukebox, Gallery,
  Story and Movies also had a full-canvas raycast-blocking root image. Headers are removed (the
  status line moved into each panel's own column) and the four dimmed panels now use a clear
  non-blocking root plus a `Backdrop` that covers only the panel area.
- **Sidebar clearance.** Jukebox, Gallery, Story and Movies stop their right column at x = 1602,
  clear of the settings inspector at x = 1620 (Support Gacha already measured it at runtime).
- **Photo subject.** The Subject section no longer duplicates the Characters catalog; it shows
  the loaded character and outfit with a `Change character` button that opens the Characters tab.
- **Shows strip.** New `UI/ShowsStripStyle` re-applies `GachaViewerTheme` to the authored
  `Live | Gacha | Unload` buttons (shared sprite, 14 px dark labels, padded 18 px row), keeping
  their order and click handlers.
- Play-verified: raycast scan over y > 1020 finds no blocker with each of the seven panels
  active; Jukebox player ends at x = 1602; strip reads `Live x18..134 / Gacha x142..258 /
  Unload x266..382` at font size 14. Console: 0 errors.

## Live subtitles and Support Gacha layout

- **Support Gacha layout.** The detail column built by `SupportGachaPanel.BuildDetail` ran under
  the always-visible Settings inspector, which covers the right 300 px of the canvas. It now
  measures that inspector at runtime (300 px fallback) and ends 12 px to its left — right edge
  1608 against the inspector's 1620 — so the lineup, the 1/10/11 buttons and the transport row
  stay clear of Settings without hiding it.
- **English live subtitles.** Settings → Other gains a **Live subtitles** row (English /
  Japanese, default English), cloned from the authored Language row at runtime so the scene and
  its prefabs stay untouched; the section's `VerticalLayoutGroup` places it under Language. The
  choice persists as `Config.LiveSubtitleLanguage` in `Config.json`.
- New `Assets/Scripts/LiveToolBox/LiveLyricsTranslation.cs` reads the hachimi-tl-en community
  translation, `localized_data/assets/lyrics/m{id}_lyrics.json`: a JSON object of millisecond
  timestamp → line keyed by the same timestamps the game's own lyric asset uses, so lines align
  by time rather than by index. 37 songs are translated. A song is downloaded once (4 s
  timeout, the blocking request pattern `UmaViewerDownload` already uses), cached in
  `live_lyrics_en/m{id}_lyrics.json` next to `Config.json`, and parsed with `JObject`.
- `UmaViewerBuilder.LoadLiveLyrics` replaces each Japanese line whose timestamp has a
  translation; rows without one keep their Japanese text. A 404 marks the song untranslated and
  is not cached; any other network failure latches for the session so later songs do not each
  stall for four seconds. Nothing is machine-translated.
- Verified read-only: m1001 ships 44 English lines (16470–126900 ms) against 52 parsed Japanese
  rows, and every English key exists in the Japanese CSV (16470, 21101, 23480, 26670 …). The
  0 ms header row has no English counterpart and stays Japanese.

## Out of scope

Race engine, simulation namespaces, trophies, profile cards, character notes, plushie catalog,
crane game, Live Theater (the Live tab covers it), cyalume renderer, movie playback (codecs are
unavailable; the Movies tab inspects and extracts instead).

## Verification

- Per phase: compile both assemblies with the offline Roslyn csc response files; run pure tests
  with `TestRunner.exe`; validate counts and asset names read-only against the installed data.
- New tests stay pure .NET where possible (synthetic rows, in-memory SQLite, no game files).
- When Unity MCP reconnects, run each phase's Play-mode checklist and a final pass over all tabs.
