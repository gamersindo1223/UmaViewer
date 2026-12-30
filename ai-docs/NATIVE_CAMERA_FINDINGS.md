# Native camera and multicamera findings — 2026-11-02

Scope: old Windows source decoding plus a small per-inset switcher repair. These findings are not proof
of complete camera, rendering or scene parity. Do not substitute newer-dump offsets into the old bodies.

## Per-inset switcher (implemented in this pass)

Source: `D:/il2cppdumper/WindowsApp/GameAssembly_rebased_fresh.dll.c:23572075–23572190`,
old RVA `0x49E9BB0`; position caller `0x49E7EE0` at lines 23571054–23571058.
Newer dump counterpart `0x4DDA0A0` is a signature cross-check only.

For a valid selected key:

- `N = floor(key.fadeTime * 60)`; `end = key.frame + N`.
- Current and previous fade frames are integers, both floored from seconds × 60. Native producer:
  `decoded_windows/_work/LiveTimelineControl.bodies.txt:775–793`.
- At/after end: active iff enabled and mask is not Single; opacity is enabled ? 1 : 0. The
  crossed-end/isFading flags equal `oldFrame < end`, even when the inset just became inactive.
- Before end: `u = clamp01((frame-key.frame)/N)`; opacity is `u` for enabled non-Single,
  otherwise `1-u`. Set active only when `oldFrame < key.frame`, otherwise retain prior active state.
- Every selected key supplies its own absolute ramp, even consecutive enabled keys. No previous-opacity
  interpolation; no artificial one-frame minimum for zero/subframe durations.
- Switch before calculating pose. Update pose/parameters while enabled, fading, or crossing fade end.
- Aggregate render enable from resulting per-inset active states, not authored enables or crossing flags.
- Skipped disabled/excluded/missing tracks preserve state in the native implementation.
- `MultiCameraComposite.AfterRenderingCallback`, old RVA `0x49A6440`, skips drawing unless fade > 0:
  `decoded_windows/_work/MultiCameraComposite.bodies.txt:415–418`. Divider Color pass intentionally
  does not multiply opacity in every branch; preserve shader behavior and use the callback gate.

Port defect: the individual false path was absent; another enabled group prevented aggregate cleanup.
The correction preserves each switcher's opacity/active values, detaches completed cameras but retains
feature-owned RTs for reuse, and applies the positive-fade draw gate. It does not change framing or HDR.

Still separate/unimplemented: Single-mode full-frame capture, authored `MultiCameraNo` routing, exact
layer/cull/background behavior, shared native ARGB32/depth-0 target architecture and virtual-resolution
sizing. Source for target allocation: old `0x49A7E40`; port cannot simply transplant those buffers into
URP without validating the rendering architecture.

## Locator naming trap (decoded, NOT implemented here)

The shipped adapter is `Gallop.Live.CharacterObject`, not the viewer's `LiveTimelineCharaLocator`.
Old bodies: `decoded_windows/_work/CharacterObject.bodies.txt:1763–2123`.

Let `S` be authored initial standing position, `h` be physical height without heels, and `H` be cached
initial head height. `snap(v)=0` when `abs(v)<0.001`, otherwise `v`:

```
ratioBase = snap(h / 158)
ratio     = snap((h - 127) / 55)  // unclamped; not BodyScale
headY     = H + 0.1 * ratioBase
ConstHeightHead   = (S.x, headY, S.z)
InitialHeightHead = (0,   headY, 0)
```

Waist/chest follow the same XZ distinction, without the head offset. Neither getter adds `S.y` or
reads the current formation parent. Foot/position is the Position node's world position. Animated
head position adds `head.up * (0.1*ratioBase)`, not a fixed world-up displacement.

| Old method | RVA |
|---|---|
| InitialHeightHead / Waist / Chest | `0x49851D0` / `0x49852F0` / `0x49850D0` |
| ConstHeightHead / Waist / Chest | `0x4984C90` / `0x4984D90` / `0x4984BC0` |
| Head / Foot / Position | `0x4984EB0` / `0x4984E60` / `0x4985940` |
| UpdateCharactorLocator / ratios | `0x4A03EE0` |
| GetPositionWithCharacters | `0x49FB640` |
| GetCharacterWorldPos | `0x4A110A0` |
| SetCharactorLocator | `0x49FF280` |
| Formation update | `0x49DC850` |

**Camera `InitFaceHeight=6` calls ConstHeightHead**, whereas `InitialHeightFace=17` calls
InitialHeightHead. Waist/chest analogous. Camera ConstFaceHeight instead uses key.charaPos plus the
zero-XZ initial-height getter. The port's two getters are currently identical, masking its wrong
mapping. Correct dispatch and getters together; do not replace stable anchors with live-head tracking.

Evidence: old main `.c:23584504–23584899`, interface order `dump_windows.cs:516280–516318`, and
`decoded_windows/_work/LiveTimelineKeyCameraLookAtData.bodies.txt:212–334`.

### Initialization and formation

- Physical height comes from `CharacterData.HeightWithoutHeel`, sourced from
  `MasterCharaAndMobAccessor.Scale` (normal `chara_data.scale`, not the categorical height column).
  Native bind `0x497FA50`, CharacterData ctor `0x497E910`, normal accessor init `0x4C000D0`.
  The port's `160*Position.localScale.y` is not equivalent to this authored physical height.
- Cached heights are initial world bone Y plus the optional hip-offset component's `HipOffsetY*bodyScale`;
  `LiveModelController.UpdateCachedTransforms` `0x511B0D0`,
  `decoded_windows/_work/LiveModelController.bodies.txt:363–509`.
- Registration seeds `S` from serialized `characterStandPosLocators[index].position` (main `.c:23587417–23587465`).
- Formation moves the root by `parentMatrix * (S + formation + heightCorrection)` and does not overwrite
  `S` (main `.c:23563712–23563890`). Missing stand locators retain the previous initial value.

Next atomic repair must jointly cover physical height, ratio/cache semantics, authored stand position,
formation base, getter dispatch and camera-layer offsets. Current blanket offset multiplication must
not silently adopt a newly corrected ratio. Validate with native readbacks before judging images.

### Runtime cross-check and selected-cast mismatch

`perframe/multicam_nov02_kzwgi5lw/official-selected-cast.json` records the actual running game's 18
active models via `Director.get_Instance → CharacterObjectList → active LiveModelController →
CharacterBuildInfo`. Field names/offsets are read from the current objects' class metadata, including
inheritance, not copied from the older dump. All 18 physical-height ratios agree with the decoded
formulas: maximum absolute error **5.584e-8** for `h/158`, **2.927e-8** for `(h-127)/55`.

This particular official live has **five playable models plus 13 distinct mob dancers**, not the
master recommendation. The first five `(chara,dress)` pairs are `(1008,31), (1009,32), (1007,52),
(1041,31), (1052,31)`. These are captured evidence for this run, not a roster to bake into code.
Full mob IDs, costume/head/body fields, runtime class metadata, and ordered slots remain in the JSON.
The existing strict roster resolver only accepts playable characters; supporting this custom snapshot
requires a source-backed mob/dress resolver rather than substituting the recommended performers.

## Capture evidence limits

The Nov1 `ab_nov01/port_*.png` batch is invalid for fidelity: the helper called OnTimelineUpdate then
rendered immediately, while formation/cameras/lights are evaluated in AlterLateUpdate. It retained
previous-frame camera state and cannot diagnose 24s/56s visual behavior.

Nov2 official pause diagnostic: `ab_nov01/game_verified_pause_nov02.{png,json}`. Song getter = 1083;
Director time before/after screenshot = 102.963486s, IsPauseLive = true. Singleton `get_Instance`, not
heap scan, identifies the live. This is still a single non-atomic screenshot including lyrics/HUD,
not an every-frame recording or an identical-cast port pair.
