# Official capture byte order — verified 2026-11-03

## Result

The measured official game's raw backbuffer bytes are **RGBA**, not BGRA. The old automatic red/blue
swap was wrong. This is a byte-order verification, not a measurement of the full DXGI format, HDR mode,
or transfer function, and does not give the screenshot an atomic timeline timestamp.

The injected `DoCapture` routine copies backbuffer rows unchanged after rendering the ImGui overlay.
Its legacy file header stores only little-endian width and height; there is no pixel-format tag.

## Independent control

Known **opaque**, asymmetric UI colors were rendered through the same swapchain capture path:

| Control | Authored RGBA8 | Exact raw RGBA matches | Reversed BGRA matches |
|---|---|---:|---:|
| TitleBgActive | (41, 74, 122, 255) | 14,901 | 0 |
| TabActive | (51, 105, 173, 255) | 1,141 | 0 |

This does not depend on an expectation about skin, blue lighting, lantern hue or scene brightness.
The tab check was repeated after the official game restarted: 1,141 RGBA matches, zero BGRA matches.

Source provenance:
- `D:/il2cppdumper/_autodump/imgui/imgui_draw.cpp:190,214`: authored title and tab colors.
- `D:/il2cppdumper/_autodump/imgui/imgui.h:2521–2533`: packed-color channel layout.
- `D:/il2cppdumper/_autodump/imgui/backends/imgui_impl_dx11.cpp:431`: R8G8B8A8_UNORM vertex color input.
- `D:/il2cppdumper/_autodump/main.cpp`: `DoCapture` row copy and capture after overlay rendering.

Evidence under `D:/il2cppdumper/_dump_oct/perframe/`:
- `capture_format_zumok941/format-verification.json`, `overlay.raw`, `overlay-RGBA.png`,
  `overlay-BGRA.png`; overlay state was restored after the controlled check.
- Raw SHA-256: `f3b75028461027d5b579bb072ffe43c106ab5ebf3002759d5ee02378ddbcbfdf`.
- `live_restarted_nov03_f8_m16k7/`: restarted-process raw/PNG control and runtime evidence.
- `capture_format_zumok941/reconverted-references.json`: historical same-process references converted
  non-destructively; original raw and incorrectly converted PNGs were retained.

## Tool changes and remaining boundary

`tools/fidelity/game_bridge.py` now has one shared, explicit-format decoder used by `game_shot.py`.
Both screenshot CLIs require `--channel-order RGBA|BGRA`. Omission fails before network/capture.
The decoder checks header length, positive dimensions, pixel-allocation bound and exact payload size;
it preserves RGBA in memory and writes RGB PNGs without overwriting raw/previous output files.
Metadata records the caller's explicit format choice and `formatReportedByBridge=false`.

The external `D:/il2cppdumper/_dump_oct/mcp/game_mcp.py` still uses `px[:, :, [2,1,0]]` for its PNG
conversion and its running tool description still says BGRA. It has **not** been changed/reloaded by
this patch. Until corrected, use the repository decoder or request raw-only Game MCP captures; do not
trust that external converter's PNG hues. This is a known wrong converter, not an unresolved RGBA guess.

The Python fidelity suite passed **73/73** tests on 2026-11-03, including asymmetric red/blue fixtures,
explicit BGRA support, alpha preservation, malformed capture rejection and no-overwrite behavior.
Tests do not replace the independent swapchain control above.

## Reinterpretation of image evidence

Old swapped screenshots cannot establish hue errors or color-weighted luma differences. Use the
corrected `*-rgba.png` references and their metadata, not a retrospective assumption about all builds.
A subsequent same-clock diagnostic at **118.555962 s** used verified RGBA and the same checked 18-member
cast: UI-excluded official luma **118.9920**, viewer **78.3150** (byte luma units). That deficit is real
for the sampled pair, but the official capture remains non-atomic and fireworks/particle history differ.
It does not justify a global exposure gain or certify the whole frame as a lighting-only difference.
