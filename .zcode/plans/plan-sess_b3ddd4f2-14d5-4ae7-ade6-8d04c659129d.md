## Immediate action (your latest request)

**Swap Hachimi out, put the game dumper in, add a "Game" MCP.**

Current state: game root `cri_mana_vpx.dll` is **Hachimi Edge 0.32.0** (28,816,896 B) and the launcher exe is **FunnyHoney** (1,065,259 B, original preserved as `.exe._`). Our dumper build (713,216 B) is installed nowhere.

### Phase 0 — Dumper in, Hachimi out, Game MCP up
1. Stop the game. Move Hachimi aside (`cri_mana_vpx.dll` → `cri_mana_vpx_hachimi.bak`, and the `hachimi/` config folder → `hachimi.bak/`), so it can be restored in one step.
2. Install the dumper: game root `cri_mana_vpx.dll` = our proxy build, plus `cri_mana_vpx_orig.dll` = the original CRI DLL copied from `Plugins\x86_64\` (the proxy's fallback path hardcodes `umamusume_Data`, which doesn't match this install, so the orig must sit in the root). Keep FunnyHoney as the exe — it's the DRM bypass and is required.
3. Verify: game launches, ImGui overlay appears (INSERT), `%USERPROFILE%\il2cpp_browser.log` is written, and the auto-dump still produces metadata + GameAssembly.
4. Build the **Game MCP**:
   - Add a TCP JSON command server inside the DLL (a new listener thread; a new `g_workKind == 4` branch in `WorkerLoop` is the clean hook). Commands: `status`, `scan`, `types` (filter by name/namespace), `type` (fields with type/offset/static + methods with **RVA**), `dump_meta`, `dump_gameassembly`, and best-effort `static` (read a static field's value).
   - Write a Python MCP **stdio** server that bridges to that socket, exposing those as MCP tools.
   - Register it in `C:\Users\Lenovo\.zcode\cli\config.json` alongside Unity/IDA (`{"mcp":{"servers":{"Game":{...}}}}`).

**Honest scope limit:** the DLL today exposes *metadata only* — names, types, offsets, static flags. Reading live field values needs the `Il2CppClass.static_fields` base (auto-detectable), and enumerating live object instances needs a GC-heap path the source deliberately avoids. So the first version gives you real-time **type/field/method browsing + RVAs + on-demand dumps**; live *value* reading is a follow-on I'll attempt once the socket works, and full object enumeration is a stretch goal I'll report on rather than promise.

---

## Then the fidelity work (unchanged scope)

**Phase 1 — Trustworthy measurement (blocking).** My captures read 2.5× darker than the reference, but a prior-session screenshot of a similar shot looks vibrant, so I must rule out capture bias before tuning. Fix colorimetry (reference is **BT.709 limited-range**, black at Y=16) and the frame offset (content starts at reference **frame 28** → `t=(N−28)/60`). Deliver `tools/measure.py` reporting per-frame mean/median/p05/p95 luma + saturation + RGB balance for both sides, gated on composition matching.

**Phase 2 — Asset / shader / object load audit.** Failures are silent today: `LoadAssetPath` does `AbList[path].Get<GameObject>()` with no guard (a missing bundle throws and aborts `Director.Initialize`, so the stage silently never appears); `Get<T>` throws when no asset of that type exists; no shader-fallback handling (a missing game shader → magenta, unlogged); and `StageController.InitializeStage` hides objects by **name substring** (`child.name.Contains("light")` → `SetActive(false)`, plus every `*flare*` renderer disabled). Add a per-live load report (expected vs loaded bundles; renderers with null shader; objects hidden by each filter), convert silent paths to logged warnings, audit the hide filters against the authored `objectList`.

**Phase 3 — Live lighting 1:1.** Ranked causes: (1) `LiveBloom.shader` composite + `DiffScale 0.04` + `BloomHdrFloor 1.0` — the **diffusion layer contributes ~nothing**, the prime "not vibrant" suspect; (2) camera clear `(0.03,0.03,0.06)` biases the frame cool/dim; (3) the PostFilm 3-layer combine is **multiply-only**, so a cool `color0` yields exactly the dim blue-purple midtones seen; (4) ambient is written only to shaders named `"Stage"` while the global default `_AmbientColor` is **black**; (5) full-strength fog. Note two things I ruled out: `BgBL ambient = color × power` is **decoded-faithful** (decompiled `StageController.UpdateBgColor1` does `colorPower * color`), and `ExposureKeys`/`ToneCurveKeys`/`colorCorrectionDataLists` are genuinely `IsEnable=0` for 1083. Gate: matched-frame A/B at ≥8 timecodes, festival wides not regressed.

**Phase 4 — Cyalume 1:1.** `CyalumeController3D` collects materials only when the shader name contains `"Cyalume"`, then grabs the *first* Texture2D from any `cyalume`+`tex` bundle key — it never uses the authentic path `Live/Cyalume/m{music:d04}/tex_live_cyalume_m{music}_{index:d03}`, and falls back to a 1×64 gradient. That's why `cyalume_r018_front` is wrong. Implement the real per-colour-index atlas + choreography, or adopt upstream's `CyalumeSimpleOfficialLike.shader`.

**Phase 5 — Gacha 1:1.** Your `origin/GACHA-test` branch already has 345 files: `GachaDirector`, gate-open reveal, R/SR/SSR rarity doors, name plate, audio, 4 tabs. Merge it, then close its documented deferrals (authentic gate-out root-motion reveal, personality-typed motions type00–07, door-burst effect, full An2U runtime).

**Phase 6 — Targeted upstream cherry-pick.** Take only what Phases 3–4 need from katboi01 `07f82e9` (CyalumeSimpleOfficialLike, DofDiffusionBloomOverlay pass, lighting fixes, CySpring if wanted) — not the full 525-file merge, which collides with the 25 local fidelity commits.

---

## Already delivered this session (uncommitted, per your rule)
Fresh v31 dump (55,516 types, 0 errors); `E:\il2cppdumper\LIVE_STAGE_PROTOCOL.md`; `_dump_oct\LIVE_TEST_REPORT.md` (**61/62 shows load**; only `3180` fails — its `.cutt` isn't shipped); reference video + comparison pairs; file-driven live-id harness in `UmaViewerMain.cs`.

## Risks
- Swapping the root DLL is the one change that can stop the game launching; I'll keep a one-step restore and verify launch before proceeding.
- C# edits trigger a domain reload (~2 min, drops the live + MCP bridge); shader-only edits don't — so I'll batch C# changes.
- Phase 1 may show my earlier dark readings were partly a capture artifact; if so the lighting scope shrinks and I'll report before changing values.
- The game's post shaders are compiled; local features are reconstructions, so "1:1" is verified by **measured frame match**, not shader identity.