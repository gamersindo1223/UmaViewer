I have everything needed for the complete integration map. Here is the deliverable.

---

# UmaViewer Integration Map — adding `UVScrollLight` & `CharaFootLight` timeline channels

All paths absolute. Line numbers are from the current working tree.

---

## 0. CRITICAL CORRECTION — enum values already exist, with DIFFERENT numbers

The prompt assumed `UVScrollLight = 47` and `CharaFootLight = 80`. Both are WRONG. The enum already exists and assigns different values. Do NOT add new entries or renumber — match the existing values, or the `.cutt` `dataType` discriminator will mis-deserialize.

File: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDefine.cs`, enum `LiveTimelineKeyDataType` (decl line 446):
- Line 494: `UVScrollLight = 46,`  (NOT 47 — 47 is `FacialToon`)
- Line 520: `CharaFootLight = 72,` (NOT 80 — 80 is `MultiCameraRadialBlur`)

So the `LiveTimelineKeyDataType` member already contains both. No edit to this enum is needed/wanted.

---

## 1. EXISTS / MISSING type table
(Grep over `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live`)

| Type | Status | Location / note |
|------|--------|-----------------|
| `LiveTimelineKeyDataType` (enum) | EXISTS | `LiveTimelineDefine.cs:446`. Already has `UVScrollLight=46` (L494) and `CharaFootLight=72` (L520). |
| `LiveTimelineKeyLoopType` (enum) | EXISTS | `Cutt\LiveTimelineDataList\LiveTimelineBgColor1Data.cs:9`. Reused by GlobalLight/BgColor/PostFilm key-lists. |
| `ColorType` (enum) | EXISTS | `LiveTimelineDefine.cs:427` (nested in `LiveTimelineDefine`; values Main=0…Speech2=14). Access via `using static Gallop.Live.Cutt.LiveTimelineDefine;`. |
| `Easing` (enum) | EXISTS but named `LiveTimelineEasing.Type` | `Cutt\Enumeration\LiveTimelineEasing.cs:7` — `public enum Type` (Linear=0…BackEaseOutIn). There is no bare `Easing` type. Interp keys carry `easingType` of this type; resolved via `LiveTimelineEasing.GetValue(Type, t, b, c, d)` (L120). |
| `LiveCharaPositionFlag` (enum) | EXISTS | `Cutt\LiveTimelineWorkSheet.cs:51` (`[Flags]`, Place01=1…All=262143). Helper extensions `hasFlag(...)` at `LiveTimelineWorkSheet.cs:985+`. |
| `HightLightBlendMode` (enum) | MISSING (no such type, any spelling) | Grep over `Gallop` returns nothing for `HightLightBlendMode`/`HighLightBlendMode`. The closest existing type is `LightBlendMode` (`LiveTimelineDefine.cs:417`, values `Addition=0, Multiply=1, SoftAddition=2, AlphaBlend=3, Multiply0=4, Multiply2x=5`). If a channel genuinely needs a `HightLightBlendMode`, it must be CREATED (or the code must use the existing `LightBlendMode`). |

MISSING and must be created by the channel authors (none exist yet — confirmed by Grep returning no `UVScrollLight`/`CharaFootLight` outside the enum):
- Key class `LiveTimelineKeyUVScrollLightData` + key-list `LiveTimelineKeyUVScrollLightDataList` (+ group wrapper if grouped, see §6).
- Key class `LiveTimelineKeyCharaFootLightData` + key-list `LiveTimelineKeyCharaFootLightDataList` (+ group wrapper).
- `UVScrollLightUpdateInfo` / `CharaFootLightUpdateInfo` structs + their `…Delegate` (only if you route through `OnUpdate*`; see §5 note).
- Worksheet fields `uvScrollLightList` / `charaFootLightList` (§6).
- A consumer (controller + apply path) in `StageController` and/or `Director` (§3, §4).

---

## 2. `LiveTimelineControl.cs` — dispatcher insertion + reusable helpers
File: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineControl.cs`

### 2a. Master dispatch sites

There are TWO master methods. New per-frame light channels belong in `AlterLateUpdate` (where all the other light/post channels are dispatched). `AlterUpdate` is only chara-motion/facial/lipsync (runs in the pre-late pass).

`AlterUpdate` (L318–334) — NOT the place for these channels, shown for completeness:
```csharp
        public void AlterUpdate(float liveTime)
        {
            ...
            AlterUpdate_CharaMotionSequence(liveTime);
            AlterUpdate_FacialData(liveTime);
            AlterUpdate_LipSync(liveTime);
            AlterUpdate_LipSync2(liveTime);
            _isNowAlterUpdate = false;
        }
```

`AlterLateUpdate` (L336–399) — INSERT here. Exact current block with the recommended anchor (insert right after `AlterUpdate_BlinkLight`, line 349, since these are light channels and BlinkLight is the analogous per-object light dispatcher):
```csharp
            AlterUpdate_GlobalLight(workSheet, _currentFrame);
            AlterUpdate_BlinkLight(workSheet, _currentFrame);
            // <<< INSERT: AlterUpdate_UVScrollLight(workSheet, _currentFrame);
            // <<< INSERT: AlterUpdate_CharaFootLight(workSheet, _currentFrame);
            AlterUpdate_BgColor1(workSheet, _currentFrame);
            AlterUpdate_TransformControl(workSheet, _currentFrame);
            AlterUpdate_ObjectControl(workSheet, _currentFrame);
            AlterUpdate_Props(workSheet, _currentFrame);
            AlterUpdate_PropsAttach(workSheet, _currentFrame);
            AlterUpdate_PostFilm(workSheet, _currentFrame);
```
(Lines 348–355. `workSheet` = `data.worksheetList[0]`, captured at L338; `_currentFrame` is the frame, set in `AlterUpdate`.)

### 2b. Copy-template dispatcher A — post-fx single key-list: `AlterUpdate_PostEffectBloomDiffusion` (L1882–1909, full)
```csharp
        private void AlterUpdate_PostEffectBloomDiffusion(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            var keys = sheet.postEffectBloomDiffusionKeys;
            if (keys == null)
            {
                return;
            }
            if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
            var d = curKey as LiveTimelineKeyPostEffectBloomDiffusionData;
            if (d == null)
            {
                return;
            }
            var d2 = nextKey as LiveTimelineKeyPostEffectBloomDiffusionData;
            float threshold = d.threshold, intensity = d.intensity, blurSize = d.BloomBlurSize;
            if (d2 != null && d2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(d, d2, currentFrame);
                threshold = LerpWithoutClamp(d.threshold, d2.threshold, t);
                intensity = LerpWithoutClamp(d.intensity, d2.intensity, t);
                blurSize = LerpWithoutClamp(d.BloomBlurSize, d2.BloomBlurSize, t);
            }
            Gallop.RenderPipeline.LiveBloomRenderFeature.SetParams(threshold, intensity, blurSize, d.BloomBlendMode);
        }
```
This is the template for a SINGLE (ungrouped) key-list channel that pushes to a static/global consumer directly (no `OnUpdate*` event). `AlterUpdate_PostFilm` (L1820–1871) is the same shape but fires an event (`OnUpdatePostFilm.Invoke(ref info)`).

### 2c. Copy-template dispatcher B — per-object groups + name-hash routing: `AlterUpdate_BlinkLight` (L1725–1789, full)
```csharp
        private void AlterUpdate_BlinkLight(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.blinkLightList == null || OnUpdateBlinkLight == null)
            {
                return;
            }
            int count = sheet.blinkLightList.Count;
            for (int i = 0; i < count; i++)
            {
                var group = sheet.blinkLightList[i];
                if (group == null || group.keys == null)
                {
                    continue;
                }
                LiveTimelineKeyBlinkLightDataList keys = group.keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null)
                {
                    continue;
                }
                var data = curKey as LiveTimelineKeyBlinkLightData;
                var data2 = nextKey as LiveTimelineKeyBlinkLightData;

                BlinkLightUpdateInfo info = default;
                info.keyIndex = i;
                info.progressTime = Mathf.Max(0f, (currentFrame - curKey.frame) / 60f);
                info.LightBlendMode = data.LightBlendMode;
                info.pattern = data.pattern;
                info.colorType = data.colorType;
                info.powerMin = data.powerMin;
                info.powerMax = data.powerMax;
                info.loopCount = data.loopCount;
                info.waitTime = data.waitTime;
                info.turnOnTime = data.turnOnTime;
                info.turnOffTime = data.turnOffTime;
                info.keepTime = data.keepTime;
                info.intervalTime = data.intervalTime;
                info.isReverseHueArray = data.isReverseHueArray;

                if (data2 != null && data2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(data, data2, currentFrame);
                    info.color0Array = LerpColorArray(data.color0Array, data2.color0Array, t);
                    info.color1Array = LerpColorArray(data.color1Array, data2.color1Array, t);
                    info.powerArray = LerpFloatArray(data.powerArray, data2.powerArray, t);
                    info.powerMin = LerpWithoutClamp(data.powerMin, data2.powerMin, t);
                    info.powerMax = LerpWithoutClamp(data.powerMax, data2.powerMax, t);
                }
                else
                {
                    info.color0Array = data.color0Array;
                    info.color1Array = data.color1Array;
                    info.powerArray = data.powerArray;
                }

                int nameHash = Animator.StringToHash(group.name);
                OnUpdateBlinkLight.Invoke(ref info, nameHash);
            }
        }
```
Use this when the channel is a `List<…GroupData>` with each group carrying `.name` + `.keys`, routed to a per-object controller by `Animator.StringToHash(group.name)`. The companion array-lerp helpers are immediately below it:
- `LerpColorArray(Color[] a, Color[] b, float t)` — L1791
- `LerpFloatArray(float[] a, float[] b, float t)` — L1804

### 2d. Reusable key-finding / interpolation helper signatures (all in this file; reuse verbatim)
- `public static void FindTimelineKey(out LiveTimelineKey curKey, out LiveTimelineKey nextKey, ILiveTimelineKeyDataList keys, float curFrame)` — L575. (Backed by `keys.FindKeyCached(curFrame, availableFindKeyCache)` returning a `FindKeyResult { key, index }`; `nextKey = keys.At(index+1)`.) This is the canonical finder all the light/post dispatchers use.
- `public static void FindTimelineKeyCurrent(out LiveTimelineKey curKey, ILiveTimelineKeyDataList keys, float curFrame)` — L740 (single-key variant).
- `public static LiveTimelineKeyIndex AlterUpdate_Key(ILiveTimelineKeyDataList keys, float curTime)` — L756 (cached prev/cur/next variant; used by facial/lipsync only).
- `public static float CalculateInterpolationValue(LiveTimelineKey curKey, LiveTimelineKeyWithInterpolate nextKey, float frame)` — L1071. Dispatches on `nextKey.interpolateType` (`LiveCameraInterpolateType` Linear/Curve/Ease) to:
  - `LinearInterpolateKeyframes(from, to, curFrame)` — L606
  - `CurveInterpolateKeyframes(from, to, curFrame)` — L612 (uses `nextKey.curve.Evaluate`)
  - `EaseInterpolateKeyframes(from, to, curFrame)` — L629 → calls `LiveTimelineEasing.GetValue(nextKey.easingType, …)`
- Scalar/vector/color lerps (overloaded `LerpWithoutClamp`): L2186 (float), L2191 (Vector2), L2196 (Vector3), L2201 (Vector4), L2206 (Color).
- Gate idiom used by every dispatcher: `keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode)` → return/continue.

Standard `interpolateType != 0` check (`0` == `LiveCameraInterpolateType.None`) guards whether to lerp at all.

### 2e. Where to declare the two new dispatchers
Add them as `private void AlterUpdate_UVScrollLight(LiveTimelineWorkSheet sheet, float currentFrame)` / `…CharaFootLight…` alongside the others (e.g. immediately after `AlterUpdate_BlinkLight`, before `LerpColorArray` at L1791, or anywhere in the class body). They must be called from `AlterLateUpdate` (§2a anchor).

---

## 3. All `OnUpdate*` delegate fields — declaration + invocation + subscription
File: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineControl.cs` (declarations); subscribers in `Director.cs` / `StageController.cs`.

| Event field | Declared | Delegate type (file) | Invoked in (dispatcher) | Subscribed in |
|---|---|---|---|---|
| `OnUpdateLipSync` (`Action<LiveTimelineKeyIndex,float>`) | L49 | `System.Action` | `AlterUpdate_LipSync` L559 / `AlterUpdate_LipSync2` L571 | `Director.InitializeTimeline` L184 |
| `OnUpdateFacial` (`Action<FacialDataUpdateInfo,float,int>`) | L51 | `System.Action` | `AlterUpdate_FacialData` L421, L433 | `Director` L199 |
| `OnUpdateCameraSwitcher` (`Action<int>`) | L53 | `System.Action` | `AlterUpdate_CameraSwitcher` L1129 | `Director` L308 |
| `OnUpdateGlobalLight` | L55 | `GlobalLightUpdateInfoDelegate` (`UpdateInfo\GlobalLightUpdateInfo.cs:29`) | `AlterUpdate_GlobalLight` L1715 | `Director` L208 |
| `OnUpdateBgColor1` | L57 | `BgColor1UpdateInfoDelegate` (`UpdateInfo\BgColorUpdateInfo.cs:44`) | `AlterUpdate_BgColor1` L1986 | `Director` L254 |
| `OnUpdateBgColor2` | L59 | `BgColor2UpdateInfoDelegate` (`UpdateInfo\BgColorUpdateInfo.cs:56`) | (none active) | (none) |
| `OnUpdateTransform` | L61 | `TransformUpdateInfoDelegate` (`UpdateInfo\TransformUpdateInfo.cs:15`) | `AlterUpdate_TransformControl` L2022 | `StageController.Awake` L58 |
| `OnUpdateObject` | L63 | `ObjectUpdateInfoDelegate` (`UpdateInfo\ObjectUpdateInfo.cs:29`) | `AlterUpdate_ObjectControl` L2069 | `StageController.Awake` L59 |
| `OnUpdateProps` | L65 | `PropsUpdateInfoDelegate` (`Props\PropsSupport.cs:68`) | `AlterUpdate_Props` L2132 | `Director` L293 |
| `OnUpdatePropsAttach` | L67 | `PropsAttachUpdateInfoDelegate` (`Props\PropsSupport.cs:69`) | `AlterUpdate_PropsAttach` L2182 | `Director` L294 |
| `OnUpdateBlinkLight` | L69 | `BlinkLightUpdateInfoDelegate` (`UpdateInfo\BlinkLightUpdateInfo.cs:35`) | `AlterUpdate_BlinkLight` L1787 | `StageController.Awake` L60 |
| `OnUpdatePostFilm` | L71 | `PostFilmUpdateInfoDelegate` (`UpdateInfo\PostFilmUpdateInfo.cs:25`) | `AlterUpdate_PostFilm` L1870 | `Director` L282 |
| `OnUpdateCameraPos` | L132 | `CameraPosUpdateInfoDelegate` (`LiveTimelineWorkSheet.cs:883`) | (commented out, L1195) | (none) |

Delegate signature pattern (BlinkLight, the two-arg name-hash variant — `UpdateInfo\BlinkLightUpdateInfo.cs:35`):
```csharp
public delegate void BlinkLightUpdateInfoDelegate(ref BlinkLightUpdateInfo updateInfo, int nameHash);
```
All other `…UpdateInfoDelegate`s are single-arg `(ref XxxUpdateInfo updateInfo)`.

To add events for the new channels: declare `public event UVScrollLightUpdateInfoDelegate OnUpdateUVScrollLight;` (and CharaFootLight) next to L71, define the matching delegate + struct in a new file under `Cutt\UpdateInfo\`, invoke from the new dispatchers, and subscribe in the consumer (§4). NOTE: a simpler path that avoids an event entirely is to call a static consumer directly like `AlterUpdate_PostEffectBloomDiffusion` does (L1908) — recommended if the consumer is a single global controller.

---

## 4. `StageController.cs` — blink-light create/register + per-frame tick
File: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\StageController.cs`

### 4a. Subscription / unsubscription (the wiring the new channels mirror)
`Awake` (L52–62):
```csharp
        private void Awake()
        {
            InitializeStage();
            if (Director.instance)
            {
                Director.instance._stageController = this;
                Director.instance._liveTimelineControl.OnUpdateTransform += UpdateTransform;
                Director.instance._liveTimelineControl.OnUpdateObject += UpdateObject;
                Director.instance._liveTimelineControl.OnUpdateBlinkLight += UpdateBlinkLight;
            }
        }
```
`OnDestroy` (L64–72) detaches the same three. Add `+= UpdateUVScrollLight` / `+= UpdateCharaFootLight` here (and `-=` in `OnDestroy`) if routing those channels into the stage.

### 4b. Controller creation / registration — `InitializeStage` (L74–195)
Key registration region (the blink-controller dictionary is `_blinkLightControllerDictionary`, declared L37; `IdMulColor0` etc. are unrelated transition tint):
- L98 collects `blinkRoots`; L103–169 instantiate the stage prefabs and (Pass 1, L108–121) identify blink-root subtrees, (Pass 2, L124–168) hide other lights / map objects.
- Registration call, L171–176:
```csharp
            // Register the blink roots so the timeline can drive them by name hash.
            if (blinkRoots.Count > 0)
            {
                AddBlinkLightRootObjectArray(0, blinkRoots.ToArray(), "");
                Debug.Log($"[BlinkLight] registered {_blinkLightControllerDictionary.Count} blink-light controllers from {blinkRoots.Count} roots (timeline groups: {blinkNames.Count}).");
            }
```
- `AddBlinkLightRootObjectArray(int index, GameObject[] rootObjectArray, string nameSuffixToken)` — L223–251: builds one `BlinkLightController` per root (`new BlinkLightController(); controller.Initialize(); controller.Setup(index, root, BlinkLightController.SharedRandomTable);`) and stores it keyed by `Animator.StringToHash(root.name.Replace("(Clone)","") + nameSuffixToken)` (L245). This hash MUST match the dispatch hash from §2c.
- Routing method `UpdateBlinkLight(ref BlinkLightUpdateInfo info, int nameHash)` — L287–293: `_blinkLightControllerDictionary.TryGetValue(nameHash, out controller); controller.UpdateInfo(ref info);`

### 4c. Per-frame tick — `TickBlinkLights` (L297–303)
```csharp
        public void TickBlinkLights(float currentTime)
        {
            foreach (var controller in _blinkLightControllerDictionary.Values)
            {
                controller.Update(currentTime);
            }
        }
```
Called from `Director.LateUpdate` L689 and from the record path `Director.Update` L627 (both `_stageController?.TickBlinkLights(_liveCurrentTime)`). A new per-object light channel that needs a per-frame apply should add an analogous `TickXxx(float)` and a matching call site in Director (§4 of Director below), OR fold its update into `TickBlinkLights`.

---

## 5. `Director.cs` — post-processing setup/teardown + timeline delegate wiring + tick sites
File: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Director.cs`

### 5a. `SetupLivePostProcessing` (L374–425, full body)
```csharp
        private void SetupLivePostProcessing()
        {
            if (_livePostVolume != null)
            {
                return;
            }

            var go = new GameObject("LivePostProcessing");
            go.transform.SetParent(transform, false);

            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1000f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.profile = profile;

            Gallop.RenderPipeline.LiveBloomRenderFeature.EnableFromConfig();

            var tonemapping = profile.Add<Tonemapping>(false);
            tonemapping.mode.Override(TonemappingMode.Neutral);

            var colorAdjustments = profile.Add<ColorAdjustments>(false);
            colorAdjustments.postExposure.Override(0f);
            colorAdjustments.saturation.Override(0f);
            _baseColorFilter = Color.white;
            colorAdjustments.colorFilter.Override(_baseColorFilter);
            _liveColorAdjustments = colorAdjustments;

            var vignette = profile.Add<Vignette>(false);
            vignette.color.Override(Color.black);
            vignette.intensity.Override(0f);
            vignette.smoothness.Override(0.4f);
            _liveVignette = vignette;

            _livePostVolume = volume;
        }
```
Called once from `InitializeCamera` (L361). Backing fields at L369–372 (`_livePostVolume`, `_liveColorAdjustments`, `_liveVignette`, `_baseColorFilter`). This is the model for any new GLOBAL post/render-feature consumer that must be created on live-start and torn down on exit (e.g. a UVScrollLight render feature). Note the static-enable pattern `LiveBloomRenderFeature.EnableFromConfig()` (L397) — mirror it for a render-feature-style consumer.

### 5b. `ExitLive` teardown (L702–717, relevant lines)
```csharp
        private void ExitLive()
        {
            isExit = true;
            // Custom live bloom is global to the URP renderer; turn it off so it never affects the
            // model viewer after the live ends.
            Gallop.RenderPipeline.LiveBloomRenderFeature.Disable();
            ...
            UmaSceneController.LoadScene("Version2");
            UmaAssetManager.UnloadAllBundle(true);
        }
```
Any globally-scoped consumer enabled in `SetupLivePostProcessing` MUST be disabled here (insert `…LiveUVScrollLightFeature.Disable();` next to L707). Volume-based consumers are auto-destroyed with the Director GameObject so they need no explicit teardown.

### 5c. Timeline delegate wiring — `InitializeTimeline` (L162–319)
This is where `Director` subscribes its `OnUpdate*` handlers. Relevant existing subscriptions:
- `OnUpdateLipSync +=` L184; `OnUpdateFacial +=` L199; `OnUpdateGlobalLight +=` L208; `OnUpdateBgColor1 +=` L254; `OnUpdatePostFilm +=` L282–285:
```csharp
            _liveTimelineControl.OnUpdatePostFilm += delegate (ref PostFilmUpdateInfo info)
            {
                ApplyPostFilm(ref info);
            };
```
- Props: L291–294 (`propsManager` init + `OnUpdateProps`/`OnUpdatePropsAttach +=`).
- `OnUpdateCameraSwitcher +=` L308.

To wire a Director-owned consumer for a new channel: add `_liveTimelineControl.OnUpdateUVScrollLight += delegate(ref UVScrollLightUpdateInfo info){ ApplyUVScrollLight(ref info); };` in this method (mirroring the PostFilm block at L282), and add the `ApplyXxx` method (model: `ApplyPostFilm`, L430–462). If the channel is stage-object-bound (likely for foot-lights / UV-scroll on stage meshes), wire it in `StageController` instead (§4a).

### 5d. Per-frame apply model — `ApplyPostFilm` (L430–462)
Maps `PostFilmUpdateInfo` onto the live Volume; `switch (info.filmMode)`. This is the template for a Director-side per-info apply that mutates a Volume override or material.

### 5e. Tick call sites (where `TickBlinkLights` is invoked)
- `Director.Update` record branch L627: `_stageController?.TickBlinkLights(_liveCurrentTime);`
- `Director.LateUpdate` L683–691:
```csharp
        private void LateUpdate()
        {
            if (_isLiveSetup && _syncTime && !IsRecordVMD)
            {
                _liveTimelineControl.AlterLateUpdate();
                propsManager.AlterLateUpdate();
                _stageController?.TickBlinkLights(_liveCurrentTime);
            }
        }
```
Note order: `AlterLateUpdate()` (which runs the new `AlterUpdate_*` dispatchers and pushes info into controllers) runs BEFORE the tick — so a controller-buffered "set info then tick" pattern (like BlinkLight) works. Add any new `TickXxx` call adjacent to L627 and L689.

---

## 6. Worksheet deserialization fields (where the `.cutt` lands)
File: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineWorkSheet.cs`, class field block L915–960.

Two shapes exist; pick by whether the channel is grouped per-object:
- Grouped (per-object, like BlinkLight/Effect/GlobalLight) — `List<…Data>` where each element is a group with `.name` + `.keys`:
  - `[SerializeField] public List<LiveTimelineBlinkLightData> blinkLightList;` (L946)
  - `[SerializeField] public List<LiveTimelineEffectData> effectList;` (L951)
  - `[SerializeField] public List<LiveTimelineGlobalLightData> globalLightDataLists;` (L933)
- Single key-list (like PostFilm/Bloom) — one `…KeyDataList`:
  - `[SerializeField] public LiveTimelineKeyPostFilmDataList postFilmKeys;` (L955)
  - `[SerializeField] public LiveTimelineKeyPostEffectBloomDiffusionDataList postEffectBloomDiffusionKeys;` (L960)

CRITICAL: the field NAME must EXACTLY match the game's serialized field name for the channel (the existing comments at L943–960 stress this — Unity's `JsonUtility`/serializer drops unmatched fields silently). Add `uvScrollLightList` / `charaFootLightList` (or the single-list equivalents) here with the exact game name; the channel authors must confirm the authentic field name from the decoded dump. `CharaFootLight` being per-character strongly implies a grouped `List<…>` shape (route by `LiveCharaPositionFlag` like GlobalLight does, see `AlterUpdate_GlobalLight` L1649–1718 which reads `lightData.flags` of type `LiveCharaPositionFlag`).

---

## 7. Summary of edits each channel needs (glue checklist)
1. Confirm/reuse `LiveTimelineKeyDataType.UVScrollLight = 46` / `CharaFootLight = 72` (already present — do not change).
2. Create key class + key-list (+ group wrapper if grouped) under `Cutt\LiveTimelineDataList\`. Key class extends `LiveTimelineKeyWithInterpolate` so `interpolateType`/`easingType`/`curve` are available to `CalculateInterpolationValue`.
3. Add worksheet field(s) (§6) with the EXACT game field name.
4. Add `AlterUpdate_UVScrollLight` / `AlterUpdate_CharaFootLight` dispatcher(s) modeled on §2b (single-list) or §2c (grouped); reuse `FindTimelineKey` + `CalculateInterpolationValue` + `LerpWithoutClamp`/`LerpColorArray` verbatim.
5. Call them from `AlterLateUpdate` at the §2a anchor (after `AlterUpdate_BlinkLight`, L349).
6. Consumer: either (a) a static global feature called directly from the dispatcher (Bloom model — add `Enable/Disable` to `SetupLivePostProcessing` L397 / `ExitLive` L707), or (b) an `OnUpdate*` event (declare L71-area, delegate+struct in `Cutt\UpdateInfo\`) subscribed in `StageController.Awake` L60 (stage-bound) or `Director.InitializeTimeline` L282 (camera/post-bound), with a `Tick…`/`Apply…` mirror of §4c/§5d if per-frame apply is needed.
7. `HightLightBlendMode` does not exist — create it, or use the existing `LightBlendMode` (`LiveTimelineDefine.cs:417`).
