# Inset camera: anchor on the char's real (elevated, stable) formation position

> Deferred plan saved for later (per user, 2026-06-22). Resume after the center-showcase-background fix.
> Fully researched + diagnosed in-engine; the `InsetCamMode` A/B harness is already in
> `LiveTimelineControl.cs` (default currently `Faithful`).

## Context — the Faithful inset anchor is broken (mis-placed at the origin)

With the live loaded (18 chars, t≈96.7s / f5802, `InsetMode=Faithful`), an in-engine read-only diagnostic:

| char | rootBone (real formation, w/ elevation) | live head | `liveCharaInitialPosition` | `InitFaceHeight` |
|---|---|---|---|---|
| Place17 | (0.27, **3.50**, 3.35) | (0.18, 4.95, 3.28) | **(0,0,0)** | (0, 1.51, 0) |
| Place02 | (2.28, 2.30, 5.57) | (2.28, 3.67, 5.48) | (0,0,0) | (0, 1.51, 0) |
| Place01 | (0.69, **8.45**, 6.22) | (0.73, 9.85, 6.20) | (0,0,0) | (0, 1.51, 0) |

**Two root causes:**
1. `liveCharaInitialPosition` is **(0,0,0)** for every char — captured in `Director.SetupCharacterLocator`
   (`Director.cs:766`, `= container.transform.position`) *before* the formation is applied → `InitFaceHeight`
   collapses to `(0, 1.51, 0)`.
2. `LiveTimelineCharaLocator.liveCharaInitialHeightHeadPosition` (`= new Vector3(initPos.x, HeadHeght, initPos.z)`,
   `:73`) uses `HeadHeght` (a **local** head offset ~1.45) as the **absolute** Y — ignoring the char's formation
   elevation (Place17 stands at y=3.5, Place01 at y=8.45).

Because the inset `posKey.position` values are small relative offsets (Place17 = (0.32,3.14,9.58)), the broken
origin anchor dominates → the inset camera sits near the origin, not on the char. It only looks roughly OK
because the chars happen to be near origin in XZ.

**Inset-LOCAL fix only:** the **main camera** also resolves through `GetValue`/`InitFaceHeight`, but works
because its position values are near-absolute (the broken origin anchor is negligible there). Globally
repointing `InitFaceHeight` would shift the main camera and risk a regression — so scope the fix to the insets.

**`FaithfulRelative`, not `Faithful`:** `Faithful` (absolute `posKey.position + InitFaceHeight`) double-counts
elevation (UmaViewer's char is at root y=3.5 while the decoded `posKey.position.y≈3.1` is in the game's coord
space). Only the **relative** offset `posKey.position − lookKey.position` is stage-independent.

## The fix (all in `LiveTimelineControl.cs`)

1. **Per-char stable formation anchor (elevation-correct), frozen at song start.** `Vector3[] _insetFormationAnchor`;
   capture once on the first multicam-active frame (after formation applied):
   `_insetFormationAnchor[i] = locator.Bones["Position"].position + new Vector3(0, headHeight_i, 0)`.
   Frozen = static like the game's `InitFaceHeight` (dancer moves *within* the frame). Cast to
   `LiveTimelineCharaLocator` for `Bones` (as `GetInsetCharForward` does).
2. **`GetInsetStableAnchor(LiveCharaPositionFlag)`** — average the frozen anchors of the flagged char(s).
3. **Rewire `FaithfulRelative`** (`AlterUpdate_MultiCameraPosition` ~1670, `AlterUpdate_MultiCameraLookAt` ~2038):
   `anchor = GetInsetStableAnchor(lookFlag)`; `camPos = anchor + (posKey.position − lookKey.position)`;
   `lookAt = anchor` (A/B vs `lookAt = live head`). Keep authored roll/fov/mask.
4. **Default `InsetMode = FaithfulRelative`.** Keep the others for A/B. Don't touch global
   `liveCharaInitialPosition`/`InitFaceHeight`/`GetPositionWithCharacters` (main camera depends on them).

## Verification (live loaded — A/B before the reload)
1. Runtime preview: flip `LiveTimelineControl.InsetMode`, log `GetInsetStableAnchor` vs live head + cam
   `dot(fwd,toHead)` to confirm the anchor lands on the char.
2. After the C# fix + reload: drive f714/f2128/f5029/f5741, capture `CameraTimeline1` + inset RTs to
   `_mccap\ab\`. Pass = anchored ON the char, correct at any elevation, **stable** as the char dances (no
   head-bob swim, unlike `HeadAnchor`). A/B `lookAt=frozen` vs `=live head`; set the winner default.
3. Confirm main camera unchanged + the showcase-background fixes still hold.

## Out of scope
Char identity/costume (roster) gap; the deferred `monitorControlList` floor projector.
