I have everything needed. All numeric shader-property indices are resolved against the `LightAdd1_UVAlphaMask` property block. Let me compose the deliverable.

---

# UVScrollLight timeline channel — compile-ready C# port spec for UmaViewer

## 0. Resolved shader-property indices → real names

The controller's numeric indices are positional handles into the engine's global shader-property table. Resolved against the `Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask` property block in `SHADERS.md` (lines 11169-11183), whose declared uniforms are exactly: `_MainTex, _MulColor0, _MulColor1, _ColorPower, _ColorPowerMultiply, _AppTime, _UVScrollX, _UVScrollY, _UVScrollOffsetX, _UVScrollOffsetY`.

| controller index | controller field | resolved shader property | type |
|---|---|---|---|
| #148 | `_mulColor0` | `_MulColor0` | Color |
| #149 | `_mulColor1` | `_MulColor1` | Color |
| #151 | (prime/`_ColorPower` group seed) | `_ColorPower` | Float |
| #68 | `_colorPower` | `_ColorPower` | Float |
| #259 | `_scrollSpeedX` | `_UVScrollX` | Float (speed) |
| #260 | `_scrollSpeedY` | `_UVScrollY` | Float (speed) |
| #257 | `_scrollOffsetX` | `_UVScrollOffsetX` | Float |
| #258 | `_scrollOffsetY` | `_UVScrollOffsetY` | Float |
| #42 | `_texture` | `_MainTex` | Texture |
| (`_elapsedTime`) | progress time | `_AppTime` | Float |

Note on #151 vs #68: the decoded controller "primes" the `_ColorPower` slot (sub_184B857A0) then writes color power via #68. Both target `_ColorPower`; the shader has only one such uniform, so the port writes `_ColorPower` once. `_ColorPowerMultiply` is declared but never written by the controller, so it is left untouched (shader default).

Every numeric index is now resolved — none left as a magic number.

## 1. New file — `LiveTimelineKeyUVScrollLightData.cs`

Place at `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDataList\LiveTimelineKeyUVScrollLightData.cs`.

**Enum status:**
- `LiveTimelineKeyLoopType` — ALREADY EXISTS in UmaViewer (`LiveTimelineBgColor1Data.cs:9`, same members None/CopyStart/CopyEnd/Paste/Max). Do NOT redefine. Reuse.
- `ColorType` — The decoded `LiveTimelineKeyUVScrollLightData` uses a `ColorType` resolved (via `using static LiveTimelineDefine`) to **`LiveTimelineDefine.ColorType`** (Main/Sub/Training1/…), which ALREADY EXISTS (`LiveTimelineDefine.cs:427`). This is the same enum the sibling `LiveTimelineBlinkLightData` consumes. Do NOT add `Global.ColorType` — that's a different two-member enum used elsewhere. No new enum required.
- `ILiveTimelineGroupDataWithName` — ALREADY EXISTS (`LiveTimelineBgColor1Data.cs:83`). Reuse for the group container.

Only the fields the controller actually consumes plus the deserialization-fidelity fields (matching how `LiveTimelineBlinkLightData` keeps the full authored field set). The controller consumes `mulColor0/1`, `colorPower`, `scrollOffsetX/Y`, `scrollSpeedX/Y`, `texture`, and `IsEnabledTexture` (from the attribute flag). The loop/ColorType/AltChara/CharacterIndex/IsColorBlend fields are declared for `.cutt` fidelity (the game seeds them) but the bloom-style driver path doesn't read them, mirroring the BlinkLight precedent.

```csharp
using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // Per-key UVScrollLight data (dump_windows.cs TypeDefIndex 26698, dataType == 47).
    // Drives a scrolling-UV additive light pass (Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask):
    // two multiply tints, a scroll offset + speed, color power and an optional override texture.
    // The chara-colour-source fields (ColorType*/CharacterIndex*/IsColorBlend*/ColorBlendRate*/
    // AltCharaColor*) and the loop unit are declared for .cutt deserialization fidelity; song
    // 1083 drives the single uv_light group from the authored mulColor0/1 + scroll, so those are
    // a later refinement (same approach as LiveTimelineKeyBlinkLightData).
    [Serializable]
    public class LiveTimelineKeyUVScrollLightData : LiveTimelineKeyWithInterpolate
    {
        // ---- consumed by UVScrollLightController ----
        public Color mulColor0 = Color.white;        // 0x30  -> _MulColor0 (#148)
        public Color mulColor1 = Color.white;        // 0x40  -> _MulColor1 (#149)
        public float colorPower;                     // 0x50  -> _ColorPower (#68/#151)
        public float scrollOffsetX;                  // 0x54  -> _UVScrollOffsetX (#257)
        public float scrollOffsetY;                  // 0x58  -> _UVScrollOffsetY (#258)
        public float scrollSpeedX;                   // 0x5C  -> _UVScrollX  (#259)
        public float scrollSpeedY;                   // 0x60  -> _UVScrollY  (#260)
        public Texture2D texture;                    // 0x68  -> _MainTex (#42), only if IsEnabledTexture

        // ---- deserialization-fidelity (authored, not read by the driver yet) ----
        public ColorType ColorType0;                 // 0x70
        public ColorType ColorType1;                 // 0x74
        public int CharacterIndex0;                  // 0x78
        public int CharacterIndex1;                  // 0x7C
        public bool IsColorBlend0 = true;            // 0x80 (ctor seeds 1)
        public bool IsColorBlend1 = true;            // 0x81 (ctor seeds 1)
        public float ColorBlendRate0;                // 0x84
        public float ColorBlendRate1;                // 0x88
        public Color AltCharaColor0 = Color.white;   // 0x8C
        public Color AltCharaColor1 = Color.white;   // 0x9C
        public LiveTimelineKeyLoopType loopType;     // 0xAC
        public int loopCount;                        // 0xB0
        public int loopExecutedCount;                // 0xB4
        public int loopIntervalFrame;                // 0xB8
        public bool isPasteLoopUnit = true;          // 0xBC (ctor seeds 1)
        public bool isChangeLoopInterpolate = true;  // 0xBD (ctor seeds 1)

        // attribute high-word flag: when set, the key supplies an override _MainTex.
        public const int ENABLE_TEXTURE = 0x10000;

        public bool IsEnabledTexture =>
            ((int)attribute & ENABLE_TEXTURE) != 0;
    }

    [Serializable]
    public class LiveTimelineKeyUVScrollLightDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyUVScrollLightData>
    {
    }

    // Named timeline-group container (dump_windows.cs TypeDefIndex 27061). Mirrors
    // LiveTimelineBlinkLightData / LiveTimelineBgColor1Data: a named group whose .keys is the
    // typed DataList. The worksheet holds a List<LiveTimelineUVScrollLightData> (1083 has 1 group).
    [Serializable]
    public class LiveTimelineUVScrollLightData : ILiveTimelineGroupDataWithName
    {
        private const string DEFAULT_NAME = "UVScrollLight";
        public LiveTimelineKeyUVScrollLightDataList keys = new LiveTimelineKeyUVScrollLightDataList();
    }
}
```

Notes:
- `IsEnabledTexture` is a read-only getter here (vs the get/set in the decoded source) because `LiveTimelineKey.attribute` in UmaViewer is the strongly-typed `LiveTimelineKeyAttribute` enum, not a raw int; the driver only needs to read the flag. Cast through `(int)` matches how the existing code bit-tests attributes.
- Field initializers replace the decoded ctor (which seeded white colors + the two bool pairs to true). UmaViewer's serializable key classes use initializers (see `LiveTimelineKeyCameraPositionData`), so this matches the idiom.
- `ColorType` here is `LiveTimelineDefine.ColorType` via the `using static` — identical to how `LiveTimelineKeyBlinkLightData` resolves its `ColorType[]` fields. Both compile against the same existing enum.

## 2. Worksheet field line

The decoded `LiveTimelineWorkSheet.cs:108` declares `public List<LiveTimelineUVScrollLightData> uvScrollLightList; // 0x200` — a **List of named-group containers**, NOT a bare typed DataList. Justification: 1083 has 1 group, but the channel is multi-group by design (the group has a `name` and its own `.keys`), exactly parallel to `blinkLightList`. The field name MUST be `uvScrollLightList` for the `.cutt` to deserialize.

Add to `LiveTimelineWorkSheet.cs`, alongside `blinkLightList` (after line 946):

```csharp
        // UVScrollLight groups (scrolling additive stage-light panels, e.g. mtl_env_live10129_uv_light000
        // on Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask). Field name is EXACTLY the game's
        // `uvScrollLightList` so the .cutt deserializes into it. Driven by AlterUpdate_UVScrollLight ->
        // OnUpdateUVScrollLight -> StageController -> UVScrollLightController (1083 has 1 group).
        [SerializeField] public List<LiveTimelineUVScrollLightData> uvScrollLightList;
```

## 3. New file — `UVScrollLightController.cs`

Place at `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Lighting\UVScrollLightController.cs` (next to `BlinkLightController.cs`). Plain C# class (the decoded `UVScrollLightController` is NOT a MonoBehaviour — it's a plain class holding a `Material[]`), mirroring `BlinkLightController`'s instanced-material caching (`r.material` per renderer, cached `Shader.PropertyToID` ids, name-gated discovery).

```csharp
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Port of the game's UVScrollLightController (decoded Live/UVScrollLightController.cs).
    // Drives the scrolling additive stage-light panels (shader
    // Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask, material mtl_env_live10129_uv_light000) from the
    // timeline's UVScrollLight channel. Magic shader-property indices in the decoded source resolve
    // (against the LightAdd1_UVAlphaMask property block) to:
    //   #148 -> _MulColor0   #149 -> _MulColor1   #68/#151 -> _ColorPower
    //   #259 -> _UVScrollX (speedX)  #260 -> _UVScrollY (speedY)
    //   #257 -> _UVScrollOffsetX     #258 -> _UVScrollOffsetY
    //   #42  -> _MainTex (override)  (_AppTime = elapsed progress time)
    //
    //   * Setup() walks a root's renderers, instances the materials whose shader name contains
    //     "LightAdd1_UVAlphaMask" (or whose name is mtl_env_live10129_uv_light000) and caches them.
    //   * UpdateInfo() takes the timeline's per-frame UVScrollLightUpdateInfo.
    //   * Update(time) is the APPLY: writes mulColor0/1 * colorPower, the scrolling UV offset
    //     (offset + speed * time) and _AppTime onto every cached material.
    public sealed class UVScrollLightController
    {
        private static readonly int IdMulColor0       = Shader.PropertyToID("_MulColor0");
        private static readonly int IdMulColor1       = Shader.PropertyToID("_MulColor1");
        private static readonly int IdColorPower      = Shader.PropertyToID("_ColorPower");
        private static readonly int IdUVScrollX       = Shader.PropertyToID("_UVScrollX");
        private static readonly int IdUVScrollY       = Shader.PropertyToID("_UVScrollY");
        private static readonly int IdUVScrollOffsetX = Shader.PropertyToID("_UVScrollOffsetX");
        private static readonly int IdUVScrollOffsetY = Shader.PropertyToID("_UVScrollOffsetY");
        private static readonly int IdMainTex         = Shader.PropertyToID("_MainTex");
        private static readonly int IdAppTime         = Shader.PropertyToID("_AppTime");

        private const string ShaderToken   = "LightAdd1_UVAlphaMask";
        private const string MaterialToken = "uv_light";

        private bool _isInitialized;
        private Material[] _materialArray;

        // ---- timeline state (from UVScrollLightUpdateInfo) ----
        private Color _mulColor0  = Color.white;
        private Color _mulColor1  = Color.white;
        private float _colorPower;
        private float _scrollOffsetX;
        private float _scrollOffsetY;
        private float _scrollSpeedX;
        private float _scrollSpeedY;
        private float _elapsedTime;
        private Texture2D _texture;
        private bool _isEnabledTexture;

        public bool IsInitialized => _isInitialized;
        public int MaterialCount => _materialArray != null ? _materialArray.Length : 0;

        // Walk the root's renderers, instance + cache every UVScroll-light material. Returns false
        // (stays uninitialised) if the root has no matching renderer. Mirrors BlinkLightController.Setup.
        public bool Setup(GameObject root)
        {
            if (root == null)
            {
                return false;
            }

            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var list = new List<Material>();
            foreach (var r in renderers)
            {
                if (r == null || r is ParticleSystemRenderer)
                {
                    continue;
                }
                var shared = r.sharedMaterial;
                if (shared == null || shared.shader == null)
                {
                    continue;
                }
                bool shaderMatch = shared.shader.name.Contains(ShaderToken);
                bool nameMatch = shared.name.Contains(MaterialToken);
                if (!shaderMatch && !nameMatch)
                {
                    continue;
                }
                var mat = r.material; // instanced copy — never touch the shared bundle material
                if (mat != null)
                {
                    list.Add(mat);
                }
            }

            if (list.Count == 0)
            {
                return false;
            }
            _materialArray = list.ToArray();
            _isInitialized = true;
            return true;
        }

        // Store the timeline's per-frame state (decoded UpdateInfo, RVA 0x4A1ADE0).
        public void UpdateInfo(ref UVScrollLightUpdateInfo info)
        {
            if (!_isInitialized)
            {
                return;
            }
            _mulColor0        = info.color0;
            _mulColor1        = info.color1;
            _colorPower       = info.colorPower;
            _scrollOffsetX    = info.scrollOffsetX;
            _scrollOffsetY    = info.scrollOffsetY;
            _scrollSpeedX     = info.scrollSpeedX;
            _scrollSpeedY     = info.scrollSpeedY;
            _elapsedTime      = info.progressTime;
            _texture          = info.texture;
            _isEnabledTexture = info.isEnabledTexture;
        }

        // Per-frame apply (decoded Update, RVA 0x4A1AE50): push the two tints * colorPower, the
        // scrolling UV (offset + speed * time) and _AppTime onto every cached material.
        public void Update(float time)
        {
            if (!_isInitialized || _materialArray == null)
            {
                return;
            }

            // Color power scales the additive tints, matching the game's #68/#151 -> _ColorPower drive.
            float offsetX = _scrollOffsetX + _scrollSpeedX * time;
            float offsetY = _scrollOffsetY + _scrollSpeedY * time;

            for (int i = 0; i < _materialArray.Length; i++)
            {
                var mat = _materialArray[i];
                if (mat == null)
                {
                    continue;
                }
                mat.SetColor(IdMulColor0, _mulColor0);
                mat.SetColor(IdMulColor1, _mulColor1);
                mat.SetFloat(IdColorPower, _colorPower);
                mat.SetFloat(IdUVScrollX, _scrollSpeedX);
                mat.SetFloat(IdUVScrollY, _scrollSpeedY);
                mat.SetFloat(IdUVScrollOffsetX, offsetX);
                mat.SetFloat(IdUVScrollOffsetY, offsetY);
                mat.SetFloat(IdAppTime, time);
                if (_isEnabledTexture && _texture != null)
                {
                    mat.SetTexture(IdMainTex, _texture);
                }
            }
        }

        public void Release()
        {
            if (_materialArray != null)
            {
                for (int i = 0; i < _materialArray.Length; i++)
                {
                    if (_materialArray[i] != null)
                    {
                        Object.Destroy(_materialArray[i]); // instanced copies — clean up
                    }
                }
                _materialArray = null;
            }
            _isInitialized = false;
        }
    }
}
```

This controller references a small per-frame info struct `UVScrollLightUpdateInfo` (the decoded source's `UVScrollLightUpdateInfo`, fed from the key in `AlterUpdate_UVScrollLight`). It is NOT yet present in UmaViewer — you must add it (mirrors `BlinkLightUpdateInfo` / `PostFilmUpdateInfo`). Minimal shape consumed above:

```csharp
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
}
```

(Put it wherever the other `*UpdateInfo` structs live in UmaViewer — they are referenced unqualified inside `Gallop.Live`, so the existing ones are in `Gallop.Live.Cutt` or a sibling namespace; match that file.)

## 4. How 1083's single key/group drives it + rest-state defaults

**Wiring (parallel to BlinkLight — the precedent to copy exactly):**
1. `LiveTimelineControl` needs an `AlterUpdate_UVScrollLight(sheet, currentFrame)` modeled byte-for-byte on `AlterUpdate_BlinkLight` (`LiveTimelineControl.cs:1725`): iterate `sheet.uvScrollLightList`, skip null/`Disable`/wrong-playmode groups, `FindTimelineKey(out curKey, out nextKey, group.keys, currentFrame)`, build a `UVScrollLightUpdateInfo`, interpolate toward `nextKey` when `data2.interpolateType != 0` (Lerp the two colors + colorPower + the four scroll floats; copy texture/flag straight through), then `OnUpdateUVScrollLight.Invoke(ref info, Animator.StringToHash(group.name))`. Call it from the same `AlterUpdate` block that already calls `AlterUpdate_BlinkLight` (line 349). Add the `UVScrollLightUpdateInfoDelegate OnUpdateUVScrollLight;` event to `LiveTimelineControl` (the decoded control declares both `OnUpdateUVScrollLight` and `OnUpdateUVScrollLight2` — only the primary is needed for the live path).
2. `StageController` mirrors the BlinkLight dictionary pattern: add `Dictionary<int, UVScrollLightController> _uvScrollLightControllerDictionary`, build one `UVScrollLightController` per stage root in `InitializeStage` (call `Setup(root)`; register only if it returns true), keyed by `Animator.StringToHash(root.name.Replace("(Clone)","") + suffix)` — the same `(Clone)`-strip fix that BlinkLight needed. Wire `liveTimelineControl.OnUpdateUVScrollLight = UpdateUVScrollLight;` in the delegate-binding block, where `UpdateUVScrollLight(ref info, nameHash)` does `if (_uvScrollLightControllerDictionary.TryGetValue(nameHash, out var c)) c.UpdateInfo(ref info);`. Add a `TickUVScrollLights(time)` that loops `c.Update(time)`, called from `Director` right after `TickBlinkLights` (so the apply runs after the timeline pushed the info — same ordering BlinkLight uses).
   - Alternative simpler discovery: since 1083 has exactly one group on one material (`mtl_env_live10129_uv_light000`), `Setup` can also be run once over the whole stage root rather than per-named-root; the name-token gate (`LightAdd1_UVAlphaMask` / `uv_light`) restricts it to the right material regardless. Use a single controller keyed by the single group's name hash if per-root registration finds nothing.

**1083 single key/group:** with one group and (typically) one or few keys, `FindTimelineKey` returns that key for the whole song; `nextKey` is null (or non-interpolating), so `AlterUpdate` takes the static branch and copies the key's `mulColor0/1`, `colorPower`, scroll offset/speed and texture/flag straight into the info each frame. The controller then animates the panel continuously because `Update(time)` recomputes `offset + speed * time` every frame — the scroll keeps moving even though the timeline key is static (the motion is time-driven in the shader inputs, not key-driven). `progressTime`/`_AppTime` should be the live elapsed time (use the same `currentTime` Director feeds `TickBlinkLights`), so the additive panel scrolls smoothly for the whole song.

**Rest-state defaults (before the first key / when no group present):**
- Key-data defaults: `mulColor0 = mulColor1 = Color.white`, `colorPower = 0`, all scroll offset/speed `= 0`, `IsEnabledTexture = false` (no `_MainTex` override) — matching the decoded ctor (white tints, the bool pairs true).
- Controller rest state: same field initializers (`_mulColor0/1 = white`, everything else 0). With `colorPower = 0` the additive contribution is zero (panel dark) until a key supplies power — a safe rest that won't wash the frame, consistent with the project's bloom-containment goals. The shader's own defaults for `_UVScrollX/Y/OffsetX/OffsetY/_ColorPower` are all 0 (per the property block), so an un-driven material is inert.
- If `sheet.uvScrollLightList` is null/empty (older `.cutt`s without the channel), `AlterUpdate_UVScrollLight` no-ops and the cached materials keep their bundle defaults — no regression.

**Files (all absolute):**
- NEW: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineDataList\LiveTimelineKeyUVScrollLightData.cs` (key + DataList + group container)
- NEW: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Lighting\UVScrollLightController.cs`
- NEW (struct, co-locate with other `*UpdateInfo`): `UVScrollLightUpdateInfo`
- EDIT: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineWorkSheet.cs` (add `uvScrollLightList` field, §2)
- EDIT: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineControl.cs` (add `OnUpdateUVScrollLight` event + `AlterUpdate_UVScrollLight`, call it from the `AlterUpdate` block near line 349)
- EDIT: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\StageController.cs` (dictionary, Setup in `InitializeStage`, delegate bind, `UpdateUVScrollLight`, `TickUVScrollLights`)
- EDIT: `Director` (call `TickUVScrollLights(currentTime)` after `TickBlinkLights`)

**Enums/types confirmed already present (no additions needed):** `LiveTimelineKeyLoopType`, `LiveTimelineDefine.ColorType`, `ILiveTimelineGroupDataWithName`, `LiveTimelineKeyWithInterpolate`, `LiveTimelineKeyDataListTemplate<T>`. The only genuinely new types are the three key/list/group classes, the `UVScrollLightController`, the `UVScrollLightUpdateInfo` struct, and a `UVScrollLightUpdateInfoDelegate` (declare `public delegate void UVScrollLightUpdateInfoDelegate(ref UVScrollLightUpdateInfo info, int nameHash);` next to the other delegate decls).
