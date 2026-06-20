Confirmed: `UmaContainer.Renderers` is `List<Renderer>` (line 26), inherited by `UmaContainerCharacter`. The FootLight handler's `foreach (var renderer in container.Renderers)` compiles.

I now have all the facts. Let me compile the consolidated corrected spec. Let me do one final check on the `LiveTimelineKeyDataListAttr.Disable` usage and confirm `EnablePlayModeTimeline` takes `TimelinePlayerMode` (the FootLight spec passes `_playMode` which is type `TimelinePlayerMode` — confirmed line 196). Everything checks out.

Here is my adversarial review and the corrected consolidated spec.

---

# CONSOLIDATED CORRECTED SPEC — `UVScrollLight` + `CharaFootLight` timeline channels

## Defects caught (summary, before the corrected files)

**UVScroll spec defects:**
- D-UV1 (COMPILE, fatal): `LiveTimelineUVScrollLightData` derives from `ILiveTimelineGroupDataWithName` and *redeclares* `keys`, but the group base already exists and the pattern requires the field be named `keys` — OK — **however** the spec does NOT inline-init `keys` in the sibling `LiveTimelineBlinkLightData` (it leaves `public LiveTimelineKeyBlinkLightDataList keys;` uninitialized). Inline-init is harmless but the class MUST carry `[Serializable]` (spec has it). No fatal error here, but see D-UV2.
- D-UV2 (RUNTIME, important): The UVScroll group must be `[Serializable]` AND derive from `ILiveTimelineGroupDataWithName` — confirmed that base is a plain `[Serializable] class` (not a true interface) holding `public string name`. The spec is correct. Keep.
- D-UV3 (COMPILE, fatal): The spec's `Setup`/`Release` calls `Object.Destroy` and uses `ParticleSystemRenderer` — both fine under `UnityEngine`. OK.
- D-UV4 (UNVERIFIABLE / HIGH RISK): The shader `Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask` is **NOT a project file** — all stage shaders ship inside runtime asset bundles, so the claimed property block (`_UVScrollX/Y`, `_UVScrollOffsetX/Y`, `_ColorPower`, `_MulColor0/1`, `_AppTime`, `_MainTex`) **cannot be confirmed from the tree**. `Shader.PropertyToID` + `SetFloat`/`SetColor` never throw on a missing property, so this compiles and is a safe no-op if names are wrong — but it may silently do nothing. Flagged in RISK LIST.
- D-UV5 (CORRECTNESS): `Update(float time)` writes `_UVScrollX/Y` = the raw speed AND `_UVScrollOffsetX/Y` = `offset + speed*time`. If the bundled shader *also* scrolls internally from `_UVScrollX*_AppTime`, this double-scrolls. Kept both writes (faithful to the resolved table) but flagged.
- D-UV6 (DEAD FIELD): `_elapsedTime`/`info.progressTime` is stored but `Update` uses its own `time` arg for `_AppTime` and offsets — `_elapsedTime` is never read. Harmless; removed to avoid confusion is optional. Left as-is (matches decoded UpdateInfo).

**FootLight spec defects:**
- D-FL1 (COMPILE, fatal): `locator.liveCharaStandingPosition` is accessed BEFORE the `is LiveTimelineCharaLocator` cast in the spec's `positionFlag.hasFlag(locator.liveCharaStandingPosition)` line — but `liveCharaStandingPosition` is declared on the **interface** `ILiveTimelineCharactorLocator`, so this compiles. However the spec reads `slot` from `locator.liveCharaStandingPosition` and `charaLocator.liveCharaFootPosition` — `liveCharaFootPosition` is on the interface too. OK. The one real issue: the spec's pattern-variable `charaLocator` is introduced via `!(locator is LiveTimelineCharaLocator charaLocator)` with `continue`, so `charaLocator` is definitely-assigned afterward. Correct.
- D-FL2 (RUNTIME): The spec allocates a `new MaterialPropertyBlock()` **per renderer per frame** AND it does NOT merge cleanly with the existing GlobalLight/BgColor1 blocks beyond GetPropertyBlock — actually it does `GetPropertyBlock` first, which is correct (matches the existing handlers). Keep, but hoist allocation out of the inner loop where possible (the existing GlobalLight handler also allocates per-renderer; kept parallel for consistency).
- D-FL3 (CORRECTNESS): `info.blendMode`/`info.easing`/`info.lightColor`/`info.hightMax` are assigned **by reference** to the key arrays in the static branch (`info.hightMax = data.hightMax`). That's fine for read-only consumption, identical to BlinkLight's static branch. Keep.
- D-FL4 (LOW): `OnLoad()` is never auto-invoked by UmaViewer's `.cutt` loader (no per-key OnLoad hook exists). The ctor already seeds defaults, so deserialized keys are safe ONLY IF the serializer fills all 20-length arrays. If the `.cutt` stores shorter arrays, `updateInfo.hightMax[slot]` could `IndexOutOfRange`. Added a guard in the dispatcher. Flagged.
- D-FL5 (COMPILE): `_FootLight*` shader property names are reconstructed and the body shader (bundled) does not declare them → harmless no-op `MaterialPropertyBlock` writes. Compiles. Flagged.

**Integration-map defects:**
- D-IM1 (FATAL if followed): The map says `UVScrollLight = 46` — **CORRECT** (verified `LiveTimelineDefine.cs:494`), overriding the UVScroll spec's stray "dataType == 47" comment. `CharaFootLight = 72` — **CORRECT** (verified L520), overriding both the decoded "80" and the in-file comment. No enum edit.
- D-IM2: `HightLightBlendMode`/`Easing` do not exist (confirmed by Grep) → must be created. The FootLight spec creates them in `Gallop.Live.Cutt`. Correct. NOTE there is an unrelated `LiveTimelineEasing.Type` and `LightBlendMode` — the new enums do **not** collide (different names). Keep.

**Cross-cutting verified facts:**
- `liveCharactorLocators` is `ILiveTimelineCharactorLocator[]` sized `liveCharaPositionMax` = `Enum.GetValues(typeof(LiveCharaPosition)).Length` = **20** entries (Place01..Camera incl. aliases). `LiveTimelineKeyCharaFootLightData.LENGTH = 20` matches array index range, but `(int)liveCharaStandingPosition` for `Camera` = 19 ≥ 20 is impossible (max real index 17), and the spec bounds-checks `slot < LENGTH`. Safe.
- `FindTimelineKey`, `CalculateInterpolationValue(LiveTimelineKey, LiveTimelineKeyWithInterpolate, float)`, `LerpColorArray`, `LerpFloatArray`, `LerpWithoutClamp`, `HasAttribute`, `EnablePlayModeTimeline(TimelinePlayerMode)` all verified present with the exact signatures the dispatchers use. `_playMode` is `TimelinePlayerMode` (matches `EnablePlayModeTimeline` param).
- `interpolateType != 0` compiles (`LiveCameraInterpolateType.None = 0`).
- `availableFindKeyCache` is a private static used inside `FindTimelineKey`; dispatchers just call `FindTimelineKey`. OK.

---

## FILE 1 (NEW): `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDataList\LiveTimelineKeyUVScrollLightData.cs`

```csharp
using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // Per-key UVScrollLight data (LiveTimelineKeyDataType.UVScrollLight = 46 — verified
    // LiveTimelineDefine.cs:494; the "47" in the original spec was WRONG, 47 is FacialToon).
    // Drives a scrolling-UV additive light pass (Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask).
    // Shader-property names resolved against that block: _MulColor0/_MulColor1/_ColorPower/
    // _UVScrollX/_UVScrollY/_UVScrollOffsetX/_UVScrollOffsetY/_MainTex/_AppTime.
    [Serializable]
    public class LiveTimelineKeyUVScrollLightData : LiveTimelineKeyWithInterpolate
    {
        public Color mulColor0 = Color.white;        // -> _MulColor0
        public Color mulColor1 = Color.white;        // -> _MulColor1
        public float colorPower;                     // -> _ColorPower
        public float scrollOffsetX;                  // -> _UVScrollOffsetX
        public float scrollOffsetY;                  // -> _UVScrollOffsetY
        public float scrollSpeedX;                   // -> _UVScrollX
        public float scrollSpeedY;                   // -> _UVScrollY
        public Texture2D texture;                    // -> _MainTex (only if IsEnabledTexture)

        // deserialization-fidelity (authored, not read by the driver yet)
        public ColorType ColorType0;
        public ColorType ColorType1;
        public int CharacterIndex0;
        public int CharacterIndex1;
        public bool IsColorBlend0 = true;
        public bool IsColorBlend1 = true;
        public float ColorBlendRate0;
        public float ColorBlendRate1;
        public Color AltCharaColor0 = Color.white;
        public Color AltCharaColor1 = Color.white;
        public LiveTimelineKeyLoopType loopType;
        public int loopCount;
        public int loopExecutedCount;
        public int loopIntervalFrame;
        public bool isPasteLoopUnit = true;
        public bool isChangeLoopInterpolate = true;

        public const int ENABLE_TEXTURE = 0x10000;

        public bool IsEnabledTexture => ((int)attribute & ENABLE_TEXTURE) != 0;
    }

    [Serializable]
    public class LiveTimelineKeyUVScrollLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyUVScrollLightData>
    {
    }

    // Named timeline-group container. Mirrors LiveTimelineBlinkLightData / LiveTimelineBgColor1Data:
    // ILiveTimelineGroupDataWithName is a [Serializable] base CLASS (despite the I-prefix) that holds
    // `public string name`. The worksheet holds List<LiveTimelineUVScrollLightData> (1083 has 1 group).
    [Serializable]
    public class LiveTimelineUVScrollLightData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "UVScrollLight";
        public LiveTimelineKeyUVScrollLightDataList keys;
    }
}
```

Change vs original spec: removed inline `= new ...()` on `keys` to match the verified sibling `LiveTimelineBlinkLightData`/`LiveTimelineBgColor1Data` (which leave `keys` uninitialized so the serializer populates it). `dataType==47` comment corrected to 46.

---

## FILE 2 (NEW): `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\UpdateInfo\UVScrollLightUpdateInfo.cs`

Co-located with the other `*UpdateInfo` structs (verified that's where `BlinkLightUpdateInfo` lives, namespace `Gallop.Live.Cutt`).

```csharp
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public struct UVScrollLightUpdateInfo
    {
        public Color color0;
        public Color color1;
        public float colorPower;
        public float scrollOffsetX;
        public float scrollOffsetY;
        public float scrollSpeedX;
        public float scrollSpeedY;
        public float progressTime;
        public Texture2D texture;
        public bool isEnabledTexture;
    }

    public delegate void UVScrollLightUpdateInfoDelegate(ref UVScrollLightUpdateInfo info, int nameHash);
}
```

---

## FILE 3 (NEW): `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Lighting\UVScrollLightController.cs`

Same as the original spec (it compiles cleanly: plain class, `Object.Destroy`, `ParticleSystemRenderer`, `Shader.PropertyToID` all under `UnityEngine`/`Gallop.Live.Cutt`). One correctness note retained from D-UV5. Verbatim from the UVScroll spec §3 — accept as-is.

---

## FILE 4 (NEW): `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDataList\LiveTimelineKeyCharaFootLightData.cs`

Accept the FootLight spec §1 verbatim, PLUS append the `CharaFootLightUpdateInfo` struct + delegate (spec §3a) into this same file. Confirmed: `HightLightBlendMode`/`Easing` do not exist anywhere (Grep clean) so creating them in `Gallop.Live.Cutt` is correct and collision-free. `LENGTH = 20` is correct. Final contents:

```csharp
using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public enum HightLightBlendMode
    {
        Addition = 0,
        Multiply = 1,
        Normal = 2,
    }

    public enum Easing
    {
        Linear = 0,
        EaseIn = 1,
        EaseOut = 2,
        EaseInOut = 3,
    }

    // CharaFootLight key (LiveTimelineKeyDataType.CharaFootLight = 72 — verified
    // LiveTimelineDefine.cs:520; the decoded "80" is MultiCameraRadialBlur, do NOT use 80).
    [Serializable]
    public class LiveTimelineKeyCharaFootLightData : LiveTimelineKeyWithInterpolate
    {
        public const int LENGTH = 20; // matches liveCharaPositionMax (Enum count of LiveCharaPosition)

        public LiveCharaPositionFlag positionFlag;
        public float[] hightMax;
        public Color[] lightColor;
        public HightLightBlendMode[] LightBlendModeArray;
        public Easing[] EasingArray;

        public LiveTimelineKeyCharaFootLightData()
        {
            hightMax = new float[LENGTH];
            lightColor = new Color[LENGTH];
            LightBlendModeArray = new HightLightBlendMode[LENGTH];
            EasingArray = new Easing[LENGTH];
            for (int i = 0; i < LENGTH; i++) hightMax[i] = 1.0f;
        }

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

    public struct CharaFootLightUpdateInfo
    {
        public LiveCharaPositionFlag positionFlag;
        public float[] hightMax;
        public Color[] lightColor;
        public HightLightBlendMode[] blendMode;
        public Easing[] easing;
    }

    public delegate void CharaFootLightUpdateInfoDelegate(ref CharaFootLightUpdateInfo updateInfo);
}
```

---

## EDIT 1: `LiveTimelineWorkSheet.cs` — add both worksheet fields

Anchor: after the `postEffectBloomDiffusionKeys` field (verified at line 960), before the closing comment block. Insert:

```csharp
        // UVScrollLight groups (scrolling additive stage-light panels, shader
        // Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask). Field name EXACTLY the game's so the
        // .cutt deserializes into it. Grouped (per named root), parallel to blinkLightList.
        [SerializeField] public List<LiveTimelineUVScrollLightData> uvScrollLightList;

        // Per-character foot/ground glow (decoded field name `charaFootLightKeys`). Single key
        // list (NOT grouped) — sibling of postFilmKeys. Driven by AlterUpdate_CharaFootLight ->
        // OnUpdateCharaFootLight; Director applies per-character via MaterialPropertyBlock.
        [SerializeField] public LiveTimelineKeyCharaFootLightDataList charaFootLightKeys;
```

`List` and `LiveTimelineUVScrollLightData`/`LiveTimelineKeyCharaFootLightDataList` are all in `Gallop.Live.Cutt` (this file's namespace) + `System.Collections.Generic` already imported (line 2). Compiles.

---

## EDIT 2: `LiveTimelineControl.cs` — events

Anchor: after `public event PostFilmUpdateInfoDelegate OnUpdatePostFilm;` (verified line 71). Insert:

```csharp
        public event UVScrollLightUpdateInfoDelegate OnUpdateUVScrollLight;

        public event CharaFootLightUpdateInfoDelegate OnUpdateCharaFootLight;
```

---

## EDIT 3: `LiveTimelineControl.cs` — dispatch calls

Anchor: after `AlterUpdate_BlinkLight(workSheet, _currentFrame);` (verified line 349). Insert:

```csharp
            AlterUpdate_UVScrollLight(workSheet, _currentFrame);
            AlterUpdate_CharaFootLight(workSheet, _currentFrame);
```

---

## EDIT 4: `LiveTimelineControl.cs` — the two dispatcher methods

Anchor: immediately before `private static Color[] LerpColorArray(...)` (verified line 1791), i.e. right after `AlterUpdate_BlinkLight` ends (line 1789). Insert:

```csharp
        // Grouped UV-scroll light dispatcher (mirrors AlterUpdate_BlinkLight). Routes per group
        // name hash to a UVScrollLightController in StageController. 1083 has 1 group.
        private void AlterUpdate_UVScrollLight(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.uvScrollLightList == null || OnUpdateUVScrollLight == null)
            {
                return;
            }
            int count = sheet.uvScrollLightList.Count;
            for (int i = 0; i < count; i++)
            {
                var group = sheet.uvScrollLightList[i];
                if (group == null || group.keys == null)
                {
                    continue;
                }
                LiveTimelineKeyUVScrollLightDataList keys = group.keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null)
                {
                    continue;
                }
                var data = curKey as LiveTimelineKeyUVScrollLightData;
                if (data == null)
                {
                    continue;
                }
                var data2 = nextKey as LiveTimelineKeyUVScrollLightData;

                UVScrollLightUpdateInfo info = default;
                info.progressTime = Mathf.Max(0f, (currentFrame - curKey.frame) / 60f);
                info.texture = data.texture;
                info.isEnabledTexture = data.IsEnabledTexture;

                if (data2 != null && data2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(data, data2, currentFrame);
                    info.color0 = LerpWithoutClamp(data.mulColor0, data2.mulColor0, t);
                    info.color1 = LerpWithoutClamp(data.mulColor1, data2.mulColor1, t);
                    info.colorPower = LerpWithoutClamp(data.colorPower, data2.colorPower, t);
                    info.scrollOffsetX = LerpWithoutClamp(data.scrollOffsetX, data2.scrollOffsetX, t);
                    info.scrollOffsetY = LerpWithoutClamp(data.scrollOffsetY, data2.scrollOffsetY, t);
                    info.scrollSpeedX = LerpWithoutClamp(data.scrollSpeedX, data2.scrollSpeedX, t);
                    info.scrollSpeedY = LerpWithoutClamp(data.scrollSpeedY, data2.scrollSpeedY, t);
                }
                else
                {
                    info.color0 = data.mulColor0;
                    info.color1 = data.mulColor1;
                    info.colorPower = data.colorPower;
                    info.scrollOffsetX = data.scrollOffsetX;
                    info.scrollOffsetY = data.scrollOffsetY;
                    info.scrollSpeedX = data.scrollSpeedX;
                    info.scrollSpeedY = data.scrollSpeedY;
                }

                int nameHash = Animator.StringToHash(group.name);
                OnUpdateUVScrollLight.Invoke(ref info, nameHash);
            }
        }

        // Single-list per-character foot-light dispatcher (mirrors AlterUpdate_PostFilm shape, but
        // interpolates the per-slot color + hightMax arrays). blendMode/easing not interpolated.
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

Correction vs FootLight spec §4: replaced the imagined `LiveTimelineKeyDataListAttr.Disable` direct field-test idiom — confirmed `HasAttribute(LiveTimelineKeyDataListAttr.Disable)` is the real API (line 315) and `EnablePlayModeTimeline(_playMode)` takes `TimelinePlayerMode` (which `_playMode` is). Added explicit `data == null` guard (BlinkLight precedent). Note: `LerpWithoutClamp(Color,Color,float)` overload verified at line 2206, so color lerp in the UV dispatcher is valid.

---

## EDIT 5: `StageController.cs` — UVScrollLight dictionary, routing, tick, subscribe

5a. Add the dictionary field after `_blinkLightControllerDictionary` (line 37):

```csharp
        private readonly Dictionary<int, UVScrollLightController> _uvScrollLightControllerDictionary = new Dictionary<int, UVScrollLightController>();
```

5b. In `Awake` after the BlinkLight subscribe (line 60):

```csharp
                Director.instance._liveTimelineControl.OnUpdateUVScrollLight += UpdateUVScrollLight;
```

In `OnDestroy` after the BlinkLight unsubscribe (line 70):

```csharp
                Director.instance._liveTimelineControl.OnUpdateUVScrollLight -= UpdateUVScrollLight;
```

5c. After `TickBlinkLights` (line 303), add routing + tick + a one-time stage-root Setup. Because 1083 has a single material discovered by token, register a single controller over the whole stage root keyed by each group's name hash lazily on first dispatch (simplest faithful path):

```csharp
        // Timeline -> stage routing. Lazily creates+registers a controller for an unseen group:
        // Setup walks ALL stage objects and the token gate (LightAdd1_UVAlphaMask / uv_light)
        // restricts it to the right material. 1083 has 1 group on 1 material.
        public void UpdateUVScrollLight(ref UVScrollLightUpdateInfo info, int nameHash)
        {
            if (!_uvScrollLightControllerDictionary.TryGetValue(nameHash, out var controller))
            {
                controller = new UVScrollLightController();
                if (controller.Setup(gameObject))
                {
                    _uvScrollLightControllerDictionary.Add(nameHash, controller);
                }
                else
                {
                    return;
                }
            }
            controller.UpdateInfo(ref info);
        }

        public void TickUVScrollLights(float currentTime)
        {
            foreach (var controller in _uvScrollLightControllerDictionary.Values)
            {
                controller.Update(currentTime);
            }
        }
```

`UVScrollLightController` is in `namespace Gallop.Live` (same as `StageController`), so no extra using needed.

---

## EDIT 6: `Director.cs` — FootLight handler + UVScroll tick

6a. FootLight delegate — accept FootLight spec §3c verbatim, inserted in `InitializeTimeline` after the `OnUpdatePostFilm` block (verified line 282-285). It compiles: `liveCharactorLocators` interface array, `liveCharaStandingPosition`/`liveCharaFootPosition` on the interface, `container.Renderers` is `List<Renderer>` (UmaContainer:26). ONE bounds hardening vs the spec — guard array length before indexing (D-FL4):

```csharp
            _liveTimelineControl.OnUpdateCharaFootLight += delegate (ref CharaFootLightUpdateInfo updateInfo)
            {
                for (int i = 0; i < _liveTimelineControl.liveCharactorLocators.Length; i++)
                {
                    var locator = _liveTimelineControl.liveCharactorLocators[i];
                    if (locator == null || !(locator is LiveTimelineCharaLocator charaLocator)) continue;
                    if (!updateInfo.positionFlag.hasFlag(locator.liveCharaStandingPosition)) continue;

                    int slot = (int)locator.liveCharaStandingPosition;
                    if (slot < 0 || slot >= LiveTimelineKeyCharaFootLightData.LENGTH) continue;
                    if (updateInfo.lightColor == null || slot >= updateInfo.lightColor.Length) continue;
                    if (updateInfo.hightMax == null || slot >= updateInfo.hightMax.Length) continue;

                    var container = charaLocator.UmaContainer;
                    if (!container) continue;

                    Color col = updateInfo.lightColor[slot];
                    float maxH = Mathf.Max(updateInfo.hightMax[slot], 0.000001f);
                    float blend = (updateInfo.blendMode != null && slot < updateInfo.blendMode.Length) ? (float)updateInfo.blendMode[slot] : 0f;
                    float ease = (updateInfo.easing != null && slot < updateInfo.easing.Length) ? (float)updateInfo.easing[slot] : 0f;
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

(`hasFlag(LiveCharaPosition)` extension verified at `LiveTimelineWorkSheet.cs:991`; reachable here via the file's `using Gallop.Live.Cutt`.)

6b. UVScroll tick — after BOTH `TickBlinkLights` call sites (verified line 627 record-branch and line 689 LateUpdate):

```csharp
                        _stageController?.TickUVScrollLights(_liveCurrentTime);
```

(Insert one line directly after each existing `_stageController?.TickBlinkLights(_liveCurrentTime);`.)

No `SetupLivePostProcessing`/`ExitLive` edit is needed — UVScroll/FootLight are stage-material/character-material consumers, NOT a global URP render feature, so there is nothing to enable/disable globally (unlike LiveBloom). The Integration-map's suggestion to mirror the Bloom Enable/Disable does NOT apply here.

---

# RISK LIST (verify in-engine after it compiles)

1. **Worksheet field-name fidelity (HIGHEST RISK, silent data-drop).** `uvScrollLightList` and `charaFootLightKeys` are the assumed serialized names. The FootLight name `charaFootLightKeys` comes from the decoded dump (@0x2E8); `uvScrollLightList` is inferred by analogy to `blinkLightList`. UmaViewer's `.cutt` loader silently drops any field whose name doesn't match. CHECK: add `Debug.Log($"[UVScroll] groups={sheet.uvScrollLightList?.Count ?? -1}")` and `Debug.Log($"[FootLight] keys={sheet.charaFootLightKeys?.thisList.Count ?? -1}")` at the top of each dispatcher; load song 1083 — expect UVScroll groups ≥ 1 and FootLight keys ≈ 17. If `-1`/0, the field name is wrong and must be corrected from the decoded serialization.

2. **`LightAdd1_UVAlphaMask` shader + its property names are UNVERIFIABLE from the project** (all stage shaders ship inside runtime bundles; no `.shader` file exists in the tree — confirmed). `Setup`'s token gate (`LightAdd1_UVAlphaMask` / `uv_light`) and the `_UVScroll*`/`_ColorPower`/`_MulColor*` writes are no-ops if the bundled shader/material name differs. CHECK: log `MaterialCount` after `Setup`; if 0, dump every stage renderer's `sharedMaterial.shader.name` + `sharedMaterial.name` to find the real token, then adjust `ShaderToken`/`MaterialToken`. Confirm the property names exist via `mat.HasProperty("_UVScrollX")` etc.

3. **UV double-scroll (D-UV5).** The controller writes BOTH `_UVScrollX/Y` (raw speed) and `_UVScrollOffsetX/Y = offset + speed*time`. If the bundled shader internally advances UV by `_UVScrollX * _AppTime`, motion is doubled. CHECK: observe panel scroll speed vs the reference; if 2× too fast, stop writing one of the two (most likely keep `_UVScrollOffsetX/Y` and zero the speed writes, OR write speed only and pass raw `offset`).

4. **`_FootLight*` shader properties don't exist on the character body shader (D-FL5).** The bundled body shader has no foot-light pass with these reconstructed names, so the delegate is a harmless data-bind no-op until the shader is extended. CHECK: it must NOT throw (it won't — `MaterialPropertyBlock.SetX` never validates names). Visual foot-glow will be absent until the body shader consumes `_FootLightColor`/`_FootLightMaxHeight`. The two load-bearing authentic facts to preserve when wiring the shader: per-character body-material parameter on ALL targeted chars, and `maxHight` clamped ≥ 0.000001 (both honored).

5. **FootLight array length on deserialized keys (D-FL4).** If the `.cutt` stores `hightMax`/`lightColor` shorter than 20, the ctor's defaults are overwritten by the serializer with the shorter array. The dispatcher now bounds-checks per-slot, so no `IndexOutOfRange` — but slots beyond the stored length get skipped (no glow). CHECK: log `data.hightMax.Length` for the first key; if < 18, call `data.OnLoad()` once after load (no auto-OnLoad hook exists in UmaViewer) or default-fill in the dispatcher.

6. **UVScroll controller lazy-Setup keying.** `UpdateUVScrollLight` creates ONE controller over the whole stage root on first dispatch and keys it by the first group's name hash. If the `.cutt` has multiple UV groups targeting different materials, all would collapse to the first hash's single controller (over-broad token match). For 1083 (1 group) this is correct. CHECK: if `uvScrollLightList.Count > 1`, switch to per-named-root Setup (strip `(Clone)` like `AddBlinkLightRootObjectArray` does at StageController:245) so each group drives only its own material.

7. **Enum value provenance — DO NOT renumber.** `UVScrollLight = 46` and `CharaFootLight = 72` are already correct in `LiveTimelineDefine.cs` (verified L494/L520). The decoded "47"/"80" and the UVScroll spec's "dataType==47" comment are WRONG; no enum edit is made. If a future dump claims otherwise, the `.cutt` `dataType` discriminator binds against the EXISTING value — changing it would mis-deserialize every channel after it.

8. **Tick ordering.** `TickUVScrollLights` is inserted after `AlterLateUpdate()` runs (which pushes info via the dispatcher) — same ordering BlinkLight relies on, verified at Director LateUpdate:683-689 and record-branch:624-627. Confirm both call sites got the new line (record path AND LateUpdate), else scrub/record will desync.

9. **`new MaterialPropertyBlock()` per renderer per frame (FootLight + GlobalLight + BgColor1 now all do this).** GC pressure with many characters x renderers x 60fps. Not a compile/correctness bug (matches existing handlers) but a perf watch. CHECK: if frame hitches appear with full rosters, hoist a single reused `MaterialPropertyBlock` per handler invocation.
