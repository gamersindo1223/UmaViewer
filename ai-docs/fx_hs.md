I have everything. Let me read UmaViewer's current confetti effect handling briefly to confirm the FLAG_PLAY value matches, then I have a complete picture. I already saw the AlterUpdate_HandShakeCamera. Let me verify the bazooka prefab is the confetti by checking the LiveEffectController note — already confirmed in CLAUDE.md (`eff_live_bazooka` = paper/confetti). 

I now have a complete answer for both items.

---

## (1) HandShakeCamera — authentic amplitude & the scale UmaViewer should use

**The game's apply math** (`HandShakeCamera.UpdateHandShakeCamera` → `sub_18499FF50`, the non-fixed/perlin path that matches UmaViewer's approach), RVA `0x499FF50`:

- The first line of the math is `v6 = _power * 0.0099999998` — i.e. **`power` is multiplied by 0.01**. This `v6` is the walk-step magnitude used to drive a 2D random-walk that is re-seeded when it exceeds `power*0.01`. So **`power` is NOT a world distance** — it is a magnitude in units of `0.01 * power` that bounds a *normalized direction* walk.
- The walk produces a **unit-ish 2D direction** `(a1+32, a1+36)`, which is then scaled by `_position` (the per-axis Vec3 at offsets +12/+16/+20, which is `frequency`-derived `_position.x/.y/.z`) and finally by `_rate` = `*(a1+8)`. The output written to the camera (`a2`) is `_position.{x,y,z} * direction * _rate`.
- **Units summary:**
  - `power` → controls the **step/displacement magnitude, scaled by 0.01** (a unit-magnitude walk, not a meter distance). With `power=1.0` (the 1083 peak) the effective walk magnitude is `0.01`, i.e. **1 cm of camera travel**, not 1 meter.
  - `frequency` → temporal rate (perlin/walk speed); 1083 uses `10`. Units are Hz-like (cycles), unchanged.
  - `Rate` → a **final output multiplier** (`_rate`); default/1083 = `1.0`. `amp = power * (rate<=0?1:rate)` in UmaViewer is the same idea, but it's missing the `0.01`.

**The bug:** UmaViewer's `AlterUpdate_HandShakeCamera` (LiveTimelineControl.cs lines 2084–2124) does:
```
float amp = power * (rate <= 0f ? 1f : rate);   // amp = 1.0 at peak
...
tr.position += tr.right * (sx * amp) + tr.up * (sy * amp);
```
With `sx,sy ∈ [−1,1]` and `amp` up to **1.0**, the camera is displaced up to **±1 world unit (~1 m)** per axis. The game's equivalent magnitude is `power * 0.01 * _position * _rate` ≈ **±0.01 m**. UmaViewer is therefore ~**100× too intense** in the raw worst case (the `_position`/Vec3 factor in 1083 is small, so the practical authentic displacement is on the order of 1–3 cm).

**Exact fix / scale factor:** introduce the missing `0.01` constant. Change:
```
float amp = power * (rate <= 0f ? 1f : rate) * 0.01f;
```
That is the **authentic scale** straight from `sub_18499FF50` (`_power * 0.0099999998`). `amp` at the 1083 peak (`power=1, Rate=1`) becomes `0.01` → ~1 cm shake, matching the game. (If anything still looks slightly off, the only other multiplier is the game's per-axis `_position` Vec3, but `0.01` is the dominant correction — start there. Do **not** scale `sx/sy` differently; keep the perlin in `[−1,1]`.)

**Authentic 1083 handshake key values** (from `son1083_camera.full.json` → `handShakeCameraKeys`, 4 keys): `power` is `0` everywhere except a **single short burst** at frame 6644 where `power=1.0` (frame 6602→0, 6644→1.0, 6693→0), with `frequency=10`, `Rate=1.0` throughout. So the shake should only be a brief jolt around frame 6644 (~110.7s), not constant — and even at its peak it's a ~1 cm nudge.

---

## (2) Confetti / bazooka effect groups in 1083 — frame ranges for verification

From `son1083_camera.full.json` → `effectList` (19 groups total). The **confetti/paper bazooka** is `eff_live_bazooka_03` (per CLAUDE.md, the bazooka `paper_in/paper_out` rainbow confetti). There are **2 bazooka groups (left/right cannons)**, both with the identical schedule:

| group | prefab | PLAY-bit frames (60fps → sec) | offset (x,y,z) / angle.z |
|---|---|---|---|
| [5] | `eff_live_bazooka_03` | **f3348 (≈55.8s)**, **f3393 (≈56.6s)**, **f4069 (≈67.8s)** | (4.6, 0, 4.79→8.84), z-angle +16.8° |
| [6] | `eff_live_bazooka_03` | same: **f3348, f3393, f4069** | mirrored cannon |

Frame 0 is the `0x100000` init/hold (not a burst). Bursts carry the play bit (`0x180000` and the `0x080000` = FLAG_PLAY at f3393). So **confetti fires only in two clusters: ~55.8–56.6s (twin burst) and again at ~67.8s**, from both cannons. Outside those windows there is **no authored confetti** — so a shot with no confetti before ~55s or between ~57–67s or after ~68s is **correct, not a bug**.

The **firework** groups (also paper-burst spectacle, `eff_live_firework_gray_02` ×3 and `eff_live_firework_kiku_02` ×2) fire much later, only in the **finale ~f6815–f8341 (≈113.6–139s)** — many staggered PLAY keys per group. If a mid-song shot lacks fireworks, that's also authored-correct.

Other (non-confetti) effects for context: `syuchusen` (focus lines) and `emoji_01` fire early (f1124–f1301, ~18.7–21.7s) and again ~f6200–6870; `attack_01`/`piyo_01` and `emoji_02/03` cluster in the ~f6200–6870 (~103–114.5s) gag section.

**Files:** UmaViewer shake code is at `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineControl.cs` lines 2084–2124 (apply the `* 0.01f`). Authentic apply math: `D:\coding-essentials\project\Il2cppDumperUmamusume\WindowsApp\decoded_windows\Live\HandShakeCamera.cs` (RVA 0x4992090 → 0x499FF50, the `*0.01` constant). Effect/confetti data: `D:\coding-essentials\project\Il2cppDumperUmamusume\Android\decoded\MaybeUseful\extracted_1083\son1083_camera.full.json` (`effectList` groups [5]/[6] = bazooka confetti; `handShakeCameraKeys` = the 4 shake keys).
