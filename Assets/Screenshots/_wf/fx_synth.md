I have everything verified against the actual source. The `attribute`, `frame`, `interpolateType` fields are inherited from `LiveTimelineKeyWithInterpolate` (the code already uses `curKey.attribute`, `curKey.frame`, and `interpolateType` elsewhere). Here is the consolidated deliverable.

---

# UmaViewer Live-FX Fix Specs (song 1083 / live10129)

Verified against the live source. Two corrections to the input reports up front:
- **HANDSHAKE:** the live code is NOT raw `power*rate` — it already has `HandShakeAmplitudeScale = 0.03f` (`LiveTimelineControl.cs:2112`) and drives the perlin phase from `currentLiveTime`, not `currentFrame`. So the "100× too intense" claim is stale; the real fix is replacing the eyeballed `0.03` with the decoded `0.01` and folding in the `_position` Vec3.
- **EMOJI:** all fields the fix needs (`attribute`, `frame`, `offset`, `interpolateType`) are inherited from `LiveTimelineKeyWithInterpolate` and already accessed in this codebase — no new plumbing required.

---

## 1. EMOJI FIX

File to edit: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\LiveEffectController.cs`

### Authentic lifecycle (from `Effect.Update` RVA 0x498F0E0 + `AlterUpdate_Effect` RVA 0x49E1100)
- **Show/hide window = the CURRENT key's PLAY bit only.** An effect emits iff `FindKeyCached(curFrame)` returns a key whose PLAY bit (`0x80000`) is set. It is **edge-triggered**: `Play()` once on the rising edge (`info.isPlay && !_isPlay`), and `Stop(StopEmittingAndClear)` immediately on the falling edge (`!info.isPlay && _isPlay`) — `Effect.Update` line 676. **No cluster window, no fade tail, no look-ahead, no `nextKey==null` special case.**
- **Disabled-key skip:** a key with `(attribute & 1) != 0` is skipped entirely (`AlterUpdate_Effect` line 106, `sub_180F4FCE0(key,1)`). Treat as "no active key."
- **Per-frame transform = current key's offset/angle/scale (snap).** Interpolated toward `nextKey` ONLY by the key's own `interpolateType` (1=linear, 2/3=canned ease, 0=hold/snap) and only when `nextKey != null`. The lerp covers offset/angle/scale/colorPower — the *placement* values, not a per-frame animation. For 1083 the emoji keys carry equal offsets, so the authentic result is a SNAP; the visible "float" is the prefab's own particle animation.
- **No ease-in glide.** The game never does `Vector3.Lerp(curKey, nextKey)` with a forced linear `t` for the emoji — that is UmaViewer's invention and is the source of the visible drift.

### Symptom → root cause → fix
| Symptom | Cause in current code | Fix |
|---|---|---|
| Lingers too long | `FadeTailFrames=120` + `ClusterGapFrames=240` keep the GO alive ~2s past the last play key (lines 34–37, 121–125) | Delete both consts + the `clusterEnded`/fade-tail branch; stop on the falling edge of the PLAY bit |
| Appears too early | retriggers on any play key / cluster look-ahead; ignores the disabled-key bit | Show only while the CURRENT key's PLAY bit is set; add `(attribute & 1)` skip |
| Wrong ease | unconditional `Vector3.Lerp(curKey.offset, nextKey.offset, t)` glide every frame (lines 99–107) | Snap to `curKey` offset; lerp toward `nextKey` only when `curKey.interpolateType != 0` |

### Exact diff (replace the body of `Drive`, lines 48–127)
```csharp
public void Drive(int groupIndex, string effectName, LiveTimelineKeyEffectData curKey,
                  LiveTimelineKeyEffectData nextKey, float currentFrame)
{
    if (curKey == null || string.IsNullOrEmpty(effectName)) return;

    string id = groupIndex + ":" + effectName;
    _instances.TryGetValue(id, out var inst);

    // Disabled-key bit (game: sub_180F4FCE0(key,1) @ AlterUpdate_Effect line 106) -> no active key.
    bool disabled = ((int)curKey.attribute & 1) != 0;
    bool isPlay = !disabled && ((int)curKey.attribute & FLAG_PLAY) != 0;

    if (inst == null)
    {
        if (!isPlay) return;                 // nothing spawned, not a play key
        inst = new Inst();
        _instances[id] = inst;
    }
    if (inst.failed) return;

    // Edge-triggered play/stop (Effect.Update @0x498F0E0 line 676). NO fade tail, NO cluster.
    bool isPlaying = inst.go != null && inst.go.activeSelf;
    if (isPlay && !isPlaying)
    {
        PlayBurst(inst, effectName, curKey);       // Play() once on the rising edge
    }
    else if (!isPlay && isPlaying)
    {
        // game: particleSystem.Stop(1,1) == StopEmittingAndClear, immediately.
        bool clear = ((int)curKey.attribute & 0x100000) != 0;   // CLEAR bit
        if (inst.particles != null)
            foreach (var ps in inst.particles)
                if (ps != null)
                    ps.Stop(true, clear ? ParticleSystemStopBehavior.StopEmittingAndClear
                                        : ParticleSystemStopBehavior.StopEmitting);
        if (inst.go != null) inst.go.SetActive(false);
        return;
    }

    if (inst.go == null) return;

    Transform parent = ResolveOwner(curKey.owner);
    if (parent != null && inst.go.transform.parent != parent)
        inst.go.transform.SetParent(parent, false);

    // Per-frame transform = current key (snap); lerp toward nextKey only by the key's own interp type.
    Vector3 pos = curKey.offset, ang = curKey.offsetAngle;
    Vector3 scl = (curKey.offsetScale == Vector3.zero) ? Vector3.one : curKey.offsetScale;
    if (nextKey != null && curKey.interpolateType != 0)
    {
        float t = LiveTimelineControl.CalculateInterpolationValue(curKey, nextKey, currentFrame); // 1=lin,2/3=ease
        pos = Vector3.LerpUnclamped(curKey.offset, nextKey.offset, t);
        ang = Vector3.LerpUnclamped(curKey.offsetAngle, nextKey.offsetAngle, t);
        Vector3 ns = (nextKey.offsetScale == Vector3.zero) ? Vector3.one : nextKey.offsetScale;
        scl = Vector3.LerpUnclamped(scl, ns, t);
    }
    var tr = inst.go.transform;
    tr.localPosition = pos; tr.localEulerAngles = ang; tr.localScale = scl;
}
```
Notes:
- Delete `ClusterGapFrames`, `FadeTailFrames`, and `Inst.lastPlayedFrame` (no longer used).
- `CalculateInterpolationValue` is a method on `LiveTimelineControl`; either expose it `internal static` or pass a precomputed `t` from `AlterUpdate_Effect` (line 2358) — cleanest is to compute `t` in the dispatcher and add a `float t` param. The game's factor body is `sub_1849F7980` (0x49F7980): type 1 = `(curFrame−left.frame)/(right.frame−left.frame)` clamped [0,1]; type 2/3 = canned ease table; type 0 = 0 (hold).
- Optional pop-in fix: feed `PlayBurst` an elapsed offset `Mathf.Max(0, currentLiveTime − curKey.frame/60f)` and call `ps.Simulate(elapsed, true, true)` before `ps.Play()` (matches `Effect.Play` 0x498E480 + `AlterUpdate_Effect` lines 247–250).
- `PlayBurst`'s rainbow-confetti `preserveStartColor` guard (lines 215–228) is already correct — keep it.

---

## 2. HANDSHAKE FIX

File: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineControl.cs`, `AlterUpdate_HandShakeCamera` (lines 2084–2128).

### Authentic math (`HandShakeCamera.UpdateHandShakeCamera` → `sub_18499FF50`, RVA 0x499FF50)
- First op: `v6 = _power * 0.0099999998` → **`power` carries a hard `×0.01` factor.** It bounds a unit-magnitude 2D random walk (NOT a world distance).
- Output to camera = `_position.{x,y,z} * direction * _rate`, where `direction` is unit-ish and `_position` is the `frequency`-derived per-axis Vec3.
- `power=1.0` (1083 peak) → effective walk magnitude `0.01` ≈ **1 cm of camera travel**, then scaled by `_position` and `_rate=1.0`.

### Fix
Replace the eyeballed `0.03f` with the decoded `0.01f`:
```csharp
// Authentic: sub_18499FF50 first op is _power * 0.0099999998. The eyeballed 0.03 was ~3x too hot.
const float HandShakeAmplitudeScale = 0.01f;
float amp = power * (rate <= 0f ? 1f : rate) * HandShakeAmplitudeScale;
```
That is the only required change (`0.03f → 0.01f` at line 2112). The existing perlin-in-`[-1,1]` × `tr.right`/`tr.up` displacement is the right shape — do NOT rescale `sx/sy`. If still slightly hot, the only remaining authentic factor is the per-axis `_position` Vec3 (frequency-derived), but `0.01` is the dominant correction.

### 1083 verification data (`son1083_camera.full.json` → `handShakeCameraKeys`, 4 keys)
`power=0` everywhere except a single short burst: frame 6602→0, **6644→1.0**, 6693→0; `frequency=10`, `Rate=1.0` throughout. So the shake is a **brief ~1 cm jolt around frame 6644 (~110.7s)**, not continuous. A still frame anywhere else should show zero shake — that is correct.

---

## 3. CONFETTI — NOT A BUG (authored gaps)

The confetti rendering is already correct (the `preserveStartColor` guard in `PlayBurst` gives the 7-colour rainbow). The only question is timing, and the absence of confetti outside its windows is **authored-correct, not a bug.**

`son1083_camera.full.json` → `effectList` (19 groups). Confetti = `eff_live_bazooka_03`, two groups (left/right cannon), identical schedule:

| group | prefab | PLAY-bit frames (60fps) | seconds |
|---|---|---|---|
| [5] | `eff_live_bazooka_03` | f3348, f3393, f4069 | ≈55.8, 56.6, 67.8 |
| [6] | `eff_live_bazooka_03` | f3348, f3393, f4069 (mirrored) | ≈55.8, 56.6, 67.8 |

Frame 0 = `0x100000` init/hold (not a burst). So **confetti fires only in two clusters: ~55.8–56.6s (twin burst) and ~67.8s.** Before ~55s, between ~57–67s, or after ~68s there is **no authored confetti — a clean frame there is correct.**

Other spectacle, for context:
- Fireworks (`eff_live_firework_gray_02` ×3, `_kiku_02` ×2): finale only, **~f6815–8341 (~113.6–139s)**, many staggered keys.
- `syuchusen` (focus lines) + `emoji_01`: early **f1124–1301 (~18.7–21.7s)** and again ~f6200–6870.
- `attack_01`/`piyo_01` + `emoji_02/03`: gag section **~f6200–6870 (~103–114.5s)**.

Action: none required for confetti rendering. Use the table only to validate captures.

---

## 4. MULTICAMERA — minimal authentic split-screen path

Files: `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\MultiCamera.cs`, `MultiCameraComposite.cs` (currently just the `DivideLineType` enum), `Cutt\LiveTimelineControl.cs` (`AlterUpdate_MultiCameraPosition` :1538, `EnableMultiCameraPanel` :1646, gate `_enableMultiCameraSplit` :1644).

### Headline finding (decisive simplification)
The Live multicam is NOT the stencil-mask-mesh system the current `MultiCamera.cs` was ported from (that `_maskTransform`/`_maskRenderer`/`OnPreCull`/`AttachMask` code is the **Race**-mode `Gallop/3D/Race/MultiCamera/CameraMask` stencil path). The **Live** path (`MultiCamera/MultiCameraComposite`, channel 56, what 1083 uses) is an **analytic screen-space blit** — the mask shape is computed in the pixel shader from a single `_Transform` Vector4. **No mask mesh, no stencil, no prefab to load.** So the rotated-inset mis-framing noted at lines 1638–1642 is fixed by porting the blit, not by loading a mask asset.

### How it works (decoded)
- `MultiCamera.Initialize` (RVA 0x37E9EE0): N cameras (`cameraNum`), each its own Camera + RenderTexture, culling layer 10. No mask object instantiated.
- `MultiCameraComposite.AfterRenderingCallback` (RVA 0x49A6440): runs `AfterRendering` when `_isInitialize` and `_fadeValue>0`. Sets on `_material`: `_FadeValue`, `_Transform` (the mask geometry), `_LineColor`, `_LineThickness`, `_LineAntialiasing`; then **blits the inset camera RT through `_material` onto the composite RT** (pass index = Fade vs Color).
- `MultiCameraFinalComposite` blits the combined RT to screen as `rgb = sample, a = sample.a * _FadeValue`.

### Mask math (from `MultiCamera__MultiCameraComposite.dxasm.txt`)
- `_Transform = (scaleX, scaleY, offsetX, offsetY)` — UV scale (`.xy`) + offset (`.zw`). `maskOffset` → `.zw`; inset normalized size → `.xy`.
- Vertex builds 3 UV sets: base = `uv*_Transform.xy + _Transform.zw`; two edge UVs rotated by `±angle` about (0.5,0.5), `angle = (CB2[2].w ± CB2[2].z)*2π` — `maskRoll`/`MaskCentralAngle` packed into the second cbuffer slot. `_Transform[3].y < 0` flips V.
- Pixel (Fade variant): `t = _LineThickness*0.5+0.5`; line-band alpha = `(t − min(edgeDistA, edgeDistB))/t` clamped (antialiased divide line); × hard box-crop `uv.xy ∈ [0,1]`; `alpha = lineBand * insideRect * _FadeValue`.
- Pixel (Color variant): same crop, but draws `_LineColor` in the band with smoothstep falloff over `_LineAntialiasing`.
- **`maskType` in the key is the Race MaskType {Default,AutoPlayAgent,ExcludeLog}=0/1/2 — NOT a Live shape selector.** Live shape comes entirely from `maskOffset`/`maskRoll`/`MaskCentralAngle`/`lineThickness`/`fov`.

### Minimal implementation
1. **Per inset → own RT** (replace `camera.rect`): in `MultiCamera.Setup`, give each `_multiCamera[i]._camera` a screen/half-res `targetTexture` (ARGB32, no MSAA), `clearFlags=SolidColor` transparent, `renderPostProcessing=true`, and **enable the camera** (currently force-disabled at `Initialize` line 64 / `EnableMultiCameraPanel` line 1649).
2. **`MultiCameraCompositeFeature` (ScriptableRendererFeature)** at `RenderPassEvent.AfterRenderingPostProcessing` on the MAIN live cam. Per active inset: build `_Transform = (insetScaleX, insetScaleY, offsetX, offsetY)` from `maskOffset` + inset size; set `_LineThickness`/`_LineColor`/`_LineAntialiasing`/`_FadeValue` + roll angle from the lerped key values (the dispatcher already lerps these at lines 1574–1607); `Blit(insetRT[i], cameraColorTarget, compositeMaterial, passIndex)` with passIndex = Fade(0)/Color(1). The shader's box-crop + line-band does the masking.
3. **Port two shaders to URP HLSL** (DXBC unportable, math above fully decoded; ~30 ALU ops): `MultiCamera/MultiCameraComposite` (Fade + Color pixel variants; props `_MainTex`,`_FadeValue`,`_LineThickness`,`_LineColor`,`_LineAntialiasing`,`_Transform`; ZTest/ZWrite Off, Overlay queue) and the trivial `MultiCamera/MultiCameraFinalComposite` (skippable — blit the composite RT directly if you don't need global fade).
4. **Derive `_Transform`** from the existing `MultiCameraPanelRect` (rect → scale+offset) for a first pass, then layer in `maskRoll`/`MaskCentralAngle` rotation — keeps the tuned placement but renders a rotatable masked inset with a proper divide line, fixing the "frames the wrong thing when rolled" problem.
5. Flip `_enableMultiCameraSplit = true` (line 1644); register the feature in `Director.SetupLivePostProcessing`, gate it off in `ExitLive` like the bloom feature.

### Risk / effort (honest)
- **Highest effort of the four** — new ScriptableRendererFeature + render pass + RT lifecycle + 2 hand-authored URP shaders. Days, not hours; the others are line-edits.
- **Risk:** RT alloc/release each frame (use a pooled `RTHandle`/transient RT, release in `ExitLive`); insets through URP post double-apply bloom/DOF unless you give them their own post settings; the `_Transform`↔rect mapping and the roll-angle packing slot need in-engine tuning to match the official frame_2164 composition.
- **Only authored 2× in 1083** (`multiCameraPosKeys`, 2 keys) — low payoff for the effort. The existing gate-off (raw insets hidden) already avoids the mis-framed-inset regression, so this is safely **deferrable** unless split-screen fidelity is a priority. Keep `_enableMultiCameraSplit = false` until the composite feature lands.

---

### Reference paths
- Authentic bodies: `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\Common\Effect__tdi26363.cs`, `Live\HandShakeCamera.cs`, `Live\MultiCamera.cs`, `Live\MultiCameraComposite.cs`, `Live\MultiCameraFinalComposite.cs`, `LiveTimeline\LiveTimelineKeyEffectData.cs`, `LiveTimeline\LiveTimelineKeyMultiCameraPositionData.cs`.
- Decoded shader math: `_assets\shaders_disasm\MultiCamera__MultiCameraComposite.dxasm.txt`.
- 1083 data: `...\Android\decoded\MaybeUseful\extracted_1083\son1083_camera.full.json` (`effectList` [5]/[6] = bazooka; `handShakeCameraKeys`).
- UmaViewer edits: `LiveEffectController.cs` (rewrite `Drive`), `Cutt\LiveTimelineControl.cs` line 2112 (`0.03f→0.01f`), lines 1538/1644/1646 (multicam), `MultiCamera.cs` + `MultiCameraComposite.cs` (multicam port).

Key RVAs: Effect.Update 0x498F0E0, Effect.Play 0x498E480, AlterUpdate_Effect 0x49E1100, interp factor 0x49F7980; HandShakeCamera apply 0x499FF50; MultiCameraComposite.AfterRenderingCallback 0x49A6440, MultiCamera.Initialize 0x37E9EE0.
