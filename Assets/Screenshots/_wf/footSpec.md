I have everything I need. Note: UmaViewer's `LiveTimelineKeyDataType.CharaFootLight = 72` (the decoded dump said 80, but I must match the existing UmaViewer enum which is already 72). I have all the facts to write an exact, compile-ready spec.

---

# CharaFootLight Timeline Channel — Compile-Ready Port Spec for UmaViewer

## Key findings / decisions

**Apply path (from decoded `CharacterObject.SetFootLightParameter`, RVA 0x49820E0):** the game iterates ALL live characters and, for each character's body material, sets **two shader properties** — property ID 266 = a packed vector `(blendMode_asFloat, easing_asFloat, ?, maxHight)`, property ID 267 = the foot-light `Color`. `maxHight` is clamped to `>= 0.000001`. It is **NOT a real Unity Light** — it is a per-character material parameter (a vertical/height-based ground-glow gradient baked into the character body shader). The faithful and simplest Unity port is therefore a Director-side delegate that writes `MaterialPropertyBlock` properties onto each character's `Renderers`, exactly mirroring the existing `OnUpdateBgColor1` / `OnUpdateGlobalLight` handlers. No new GameObjects, no spot/point light. (A real Light would not reproduce the shader's height-gradient behaviour and would double-light the scene.)

**Enums:** UmaViewer already has `LiveCharaPositionFlag` (a `[Flags]` enum in `LiveTimelineWorkSheet.cs`) and `LiveCharaPosition` (in `LiveTimelineObjectData.cs`) — **do NOT redefine them**. The decoded `HightLightBlendMode` and `Easing` enums do not exist yet and must be added (in `namespace Gallop.Live.Cutt`, not `Global`, to match the project layout and avoid a using-clutter). `LiveTimelineKeyDataType.CharaFootLight` already exists (= 72) in `LiveTimelineDefine.cs`.

**Base class / idiom:** `LiveTimelineKeyWithInterpolate` (matches decoded base and `LiveTimelineKeyPostFilmData`). DataList = `LiveTimelineKeyDataListTemplate<T>`. Worksheet field name MUST be `charaFootLightKeys` (decoded field @0x2E8) so the `.cutt` deserializes into it.

**Foot transform per position:** `LiveTimelineControl.liveCharactorLocators[i]` (indexed by `LiveCharaPosition`), where `liveCharactorLocators[i].liveCharaFootPosition` gives the foot world pos and `((LiveTimelineCharaLocator)locator).UmaContainer.Renderers` gives the body renderers to drive. `locator.liveCharaStandingPosition` is the `LiveCharaPosition` for that slot (set in `Director.SetupCharacterLocator`).

---

## 1. New file: `LiveTimelineKeyCharaFootLightData.cs`

Path: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDataList\LiveTimelineKeyCharaFootLightData.cs`

```csharp
using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Foot-light blend mode (decoded Global.HightLightBlendMode, TypeDefIndex 10733).
    public enum HightLightBlendMode
    {
        Addition = 0,
        Multiply = 1,
        Normal = 2,
    }

    // Easing curve selector for the foot-light per-slot animation
    // (decoded Global.Easing, TypeDefIndex 10734).
    public enum Easing
    {
        Linear = 0,
        EaseIn = 1,
        EaseOut = 2,
        EaseInOut = 3,
    }

    // CharaFootLight key (channel 72 / decoded dataType CharaFootLight). Drives a per-character
    // foot/ground glow: a position-flag plus four parallel arrays (one slot per chara position,
    // length 20): height-max, light colour, blend mode and easing. OnLoad fills any uninitialised
    // slots with their defaults (hightMax = 1.0, the rest = 0/default).
    // Decoded: Gallop.Live.Cutt.LiveTimelineKeyCharaFootLightData (TypeDefIndex 26557).
    [Serializable]
    public class LiveTimelineKeyCharaFootLightData : LiveTimelineKeyWithInterpolate
    {
        public const int LENGTH = 20; // fixed slot count (per chara position)

        public LiveCharaPositionFlag positionFlag;          // 0x30
        public float[] hightMax;                            // 0x38 — default 1.0 per slot
        public Color[] lightColor;                          // 0x40
        public HightLightBlendMode[] LightBlendModeArray;   // 0x48
        public Easing[] EasingArray;                        // 0x50

        public LiveTimelineKeyCharaFootLightData()
        {
            hightMax = new float[LENGTH];
            lightColor = new Color[LENGTH];
            LightBlendModeArray = new HightLightBlendMode[LENGTH];
            EasingArray = new Easing[LENGTH];
            for (int i = 0; i < LENGTH; i++)
            {
                hightMax[i] = 1.0f;
            }
        }

        // Default-fill any null/short arrays (mirrors the decoded OnLoad default-fill helpers).
        public void OnLoad()
        {
            EnsureLength(ref hightMax, LENGTH, 1.0f);
            EnsureLength(ref lightColor, LENGTH, default);
            EnsureLength(ref LightBlendModeArray, LENGTH, default);
            EnsureLength(ref EasingArray, LENGTH, default);
        }

        private static void EnsureLength<T>(ref T[] arr, int len, T fill)
        {
            if (arr == null)
            {
                arr = new T[len];
                for (int i = 0; i < len; i++) arr[i] = fill;
                return;
            }
            if (arr.Length < len)
            {
                var old = arr;
                arr = new T[len];
                for (int i = 0; i < len; i++) arr[i] = (i < old.Length) ? old[i] : fill;
            }
        }
    }

    [Serializable]
    public class LiveTimelineKeyCharaFootLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyCharaFootLightData>
    {
        public bool _isCheckSameFrame;
    }
}
```

Notes:
- `HightLightBlendMode` / `Easing` are placed in this file (same `namespace Gallop.Live.Cutt`) to keep them co-located, matching how `LiveTimelineKeyPostFilmDataList.cs` defines `PostFilmMode`/`PostColorType` alongside the data class. If a `Global` namespace is preferred for parity with the dump, they can be split out — but the dispatcher/controller below reference them unqualified as `Gallop.Live.Cutt`.
- `OnLoad()` is parameterless (UmaViewer's `LiveTimelineKey` has no `OnLoad(timelineControl)` virtual; the decoded signature took the control but never used it for this type). It is optional — only call it if the project's `.cutt` loader runs per-key `OnLoad`. The ctor already seeds defaults, so deserialized keys with full-length arrays are correct without it.

---

## 2. Worksheet field line

In `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineWorkSheet.cs`, add inside `class LiveTimelineWorkSheet` (alongside the other `[SerializeField]` key lists, e.g. after the `effectList`/`postFilmKeys` block ~line 951):

```csharp
        // Per-character foot/ground glow (decoded field charaFootLightKeys @0x2E8). Field name matches
        // the game's so the .cutt deserializes into it. Driven by AlterUpdate_CharaFootLight ->
        // OnUpdateCharaFootLight; Director applies it to each character's body material. 1083 keys it 17x.
        [SerializeField] public LiveTimelineKeyCharaFootLightDataList charaFootLightKeys;
```

---

## 3. `OnUpdateCharaFootLight` — info struct, delegate, and Director apply handler

### 3a. UpdateInfo struct + delegate

Add to `LiveTimelineKeyCharaFootLightData.cs` (or a small shared file). This mirrors `CharaFootLightUpdateInfo` but carries the **per-slot arrays** (the game invokes `SetFootLightParameter` once per character from a single resolved set; here we resolve per slot in the handler, so the info carries the whole interpolated key):

```csharp
namespace Gallop.Live.Cutt
{
    public struct CharaFootLightUpdateInfo
    {
        public LiveCharaPositionFlag positionFlag;
        public float[] hightMax;                 // length 20
        public Color[] lightColor;               // length 20
        public HightLightBlendMode[] blendMode;  // length 20
        public Easing[] easing;                  // length 20
    }

    public delegate void CharaFootLightUpdateInfoDelegate(ref CharaFootLightUpdateInfo updateInfo);
}
```

### 3b. Design (the "controller")

There is no separate MonoBehaviour controller — the apply path is a Director delegate, identical in shape to `OnUpdateBgColor1`/`OnUpdateGlobalLight`. This is the simplest faithful mechanism: the game's foot light IS a per-character body-material parameter. We write 5 shader properties to each targeted character's renderers via a merged `MaterialPropertyBlock`:

- `_FootLightColor` (Color, prop 267)
- `_FootLightMaxHeight` (float, prop 266.w)
- `_FootLightBlendMode` (float)
- `_FootLightEasing` (float)
- `_FootLightCenterPos` (Vector — world foot position, for the shader's height gradient origin)
- `_UseFootLight` (float 1) toggle

These property names are reconstruction (the project's character shader does not currently declare them — first integration step is to add them to the body shader, or, if the body shader has no foot-light pass, treat this as a no-op that simply binds the data for a future shader pass). The `MaterialPropertyBlock`-merge pattern (GetPropertyBlock → set → SetPropertyBlock) is REQUIRED here for the same reason documented in `OnUpdateBgColor1`: GlobalLight/BgColor1 already write blocks to these renderers and `SetPropertyBlock` replaces the whole block.

### 3c. Director registration + handler

In `Director.cs`, in the same block where the other delegates are wired (near `OnUpdateGlobalLight +=`, ~line 208) add:

```csharp
            _liveTimelineControl.OnUpdateCharaFootLight += delegate (ref CharaFootLightUpdateInfo updateInfo)
            {
                for (int i = 0; i < _liveTimelineControl.liveCharactorLocators.Length; i++)
                {
                    var locator = _liveTimelineControl.liveCharactorLocators[i];
                    if (locator == null || !(locator is LiveTimelineCharaLocator charaLocator)) continue;

                    int slot = (int)locator.liveCharaStandingPosition;
                    if (slot < 0 || slot >= LiveTimelineKeyCharaFootLightData.LENGTH) continue;
                    if (!updateInfo.positionFlag.hasFlag(locator.liveCharaStandingPosition)) continue;

                    var container = charaLocator.UmaContainer;
                    if (!container) continue;

                    Color col = updateInfo.lightColor[slot];
                    float maxH = Mathf.Max(updateInfo.hightMax[slot], 0.000001f); // matches native clamp
                    float blend = (float)updateInfo.blendMode[slot];
                    float ease = (float)updateInfo.easing[slot];
                    Vector3 footPos = charaLocator.liveCharaFootPosition;

                    foreach (var renderer in container.Renderers)
                    {
                        MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
                        renderer.GetPropertyBlock(propertyBlock);
                        propertyBlock.SetColor("_FootLightColor", col);
                        propertyBlock.SetFloat("_FootLightMaxHeight", maxH);
                        propertyBlock.SetFloat("_FootLightBlendMode", blend);
                        propertyBlock.SetFloat("_FootLightEasing", ease);
                        propertyBlock.SetVector("_FootLightCenterPos", footPos);
                        propertyBlock.SetFloat("_UseFootLight", 1f);
                        renderer.SetPropertyBlock(propertyBlock);
                    }
                }
            };
```

(If you also need a teardown, no explicit `-=` is required because the Director registers these lambdas once per live setup, the same as the existing `OnUpdateGlobalLight`/`OnUpdateBgColor1` lambdas which are never detached.)

Also add the event declaration in `LiveTimelineControl.cs` next to the other events (~line 71, after `OnUpdatePostFilm`):

```csharp
        public event CharaFootLightUpdateInfoDelegate OnUpdateCharaFootLight;
```

---

## 4. Dispatcher `AlterUpdate_CharaFootLight` (in `LiveTimelineControl.cs`)

Add the call in `AlterLateUpdate()` next to the other lighting dispatchers (after line 349 `AlterUpdate_BlinkLight(...)`):

```csharp
            AlterUpdate_CharaFootLight(workSheet, _currentFrame);
```

Add the method (mirrors `AlterUpdate_PostFilm` / `AlterUpdate_BlinkLight`; interpolates the per-slot color and hightMax arrays toward the next key when the next key requests interpolation; blend/easing come from the current key, matching the decoded `CharaFootLightUpdateInfo.Initialize` which seeds only CharacterIndex/hightMax/lightColor/blend and leaves easing un-interpolated). Place it near `AlterUpdate_PostFilm`, ~line 1871:

```csharp
        // Drives the per-character foot/ground glow (decoded charaFootLightKeys, channel 72). Per the
        // active key, interpolate the per-slot lightColor + hightMax toward the next key (when it requests
        // interpolation), then fire OnUpdateCharaFootLight -> Director applies it to each character's body
        // material. blendMode/easing are taken from the current key (the game does not interpolate them).
        private void AlterUpdate_CharaFootLight(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.charaFootLightKeys == null || OnUpdateCharaFootLight == null)
            {
                return;
            }
            if (sheet.charaFootLightKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) ||
                !sheet.charaFootLightKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            FindTimelineKey(out var curKey, out var nextKey, sheet.charaFootLightKeys, currentFrame);
            if (curKey == null)
            {
                return;
            }
            var data = curKey as LiveTimelineKeyCharaFootLightData;
            if (data == null)
            {
                return;
            }
            var data2 = nextKey as LiveTimelineKeyCharaFootLightData;

            CharaFootLightUpdateInfo info = default;
            info.positionFlag = data.positionFlag;
            info.blendMode = data.LightBlendModeArray;
            info.easing = data.EasingArray;

            if (data2 != null && data2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(data, data2, currentFrame);
                info.lightColor = LerpColorArray(data.lightColor, data2.lightColor, t);
                info.hightMax = LerpFloatArray(data.hightMax, data2.hightMax, t);
            }
            else
            {
                info.lightColor = data.lightColor;
                info.hightMax = data.hightMax;
            }

            OnUpdateCharaFootLight.Invoke(ref info);
        }
```

This reuses the already-present private helpers `FindTimelineKey`, `CalculateInterpolationValue`, `LerpColorArray`, `LerpFloatArray`, and the `hasFlag` extension — all confirmed to exist in the current codebase. The `Easing[]` per-slot field is forwarded raw (not interpolated), matching the decoded `Initialize` which leaves `Easing` unwritten.

---

## Integration checklist / caveats
- `LiveTimelineKeyDataType.CharaFootLight` already = **72** in UmaViewer (`LiveTimelineDefine.cs:520`) — the decoded Windows dump labelled it 80; **use 72** (the value the project already loads against). No enum change needed.
- `LiveCharaPositionFlag` and `LiveCharaPosition` already exist — do not redeclare. The handler keys off `locator.liveCharaStandingPosition` (a `LiveCharaPosition`) and `positionFlag.hasFlag(LiveCharaPosition)` (existing extension in `LiveCharaPositionFlag_Helper`).
- The decoded slot count is 20; UmaViewer's `liveCharaPositionMax` is `Enum.GetValues(typeof(LiveCharaPosition)).Length` (which includes World/Camera aliases, so it may exceed real chara count) — the handler bounds-checks `slot < LENGTH` so it is safe either way.
- The five `_FootLight*` shader properties are reconstructed names (the game uses property IDs 266/267 on the body material; the project's character shader does not yet declare a foot-light pass). Until the body shader consumes them, the delegate is a harmless no-op data bind. The two authentic, load-bearing facts are: (a) it is a per-character body-material parameter set on ALL targeted characters, and (b) `maxHight` clamps to `0.000001` minimum.

### Files referenced
- Source: `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\LiveTimeline\LiveTimelineKeyCharaFootLightData.cs`, `...\CharaFootLightUpdateInfo.cs`, `...\Common\HightLightBlendMode.cs`, `...\Common\Easing.cs`, `...\LiveTimeline\LiveCharaPositionFlag.cs`, `...\_work\CharacterObject.bodies.txt` (SetFootLightParameter RVA 0x49820E0).
- Target: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineWorkSheet.cs` (worksheet + enums), `...\Cutt\LiveTimelineControl.cs` (dispatcher + helpers + events), `...\Cutt\LiveTimelineCharaLocator.cs` (`liveCharaFootPosition`, `UmaContainer`), `...\Live\Director.cs` (delegate wiring ~L208, `SetupCharacterLocator` L499), `...\Cutt\LiveTimelineDataList\LiveTimelineKeyPostFilmDataList.cs` (template), `...\Cutt\LiveTimelineDefine.cs:520` (`CharaFootLight = 72`), `D:\UmaViewer\Assets\Scripts\UmaContainerCharacter.cs` (`Renderers`).
- New file to create: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDataList\LiveTimelineKeyCharaFootLightData.cs`.
