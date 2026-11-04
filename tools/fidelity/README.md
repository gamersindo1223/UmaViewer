# Fidelity tools

These tools provide evidence for a render comparison; they do not certify the whole game by themselves.
Run commands from the workspace root. Captures should be stored outside `Assets` to avoid large import
queues. The current evidence directory is documented in `docs/LIVE_FIDELITY_STATUS.md`.

## Unity bridge

```bash
python tools/fidelity/unity_mcp.py resource mcpforunity://editor/state
python tools/fidelity/unity_mcp.py tool read_console --arguments '{"action":"get","types":["error"],"count":20}'
python tools/fidelity/unity_mcp.py code < inspection.cs.txt
```

The client handles SSE notifications separately from responses, returns as soon as its response event
arrives, and treats nested Unity `success:false` as an error. A transport connection is not proof that
Unity's main-thread command pump responds.

## Consecutive viewer frames

In the Editor, with the next live not yet running:

```csharp
Gallop.Live.LiveFrameRecorder.Arm(
    "D:/captures/unique-session/port", 120, 1920, 1080, 60, 720);
```

Then enter Play. This example simulates from the start and records two seconds starting at show frame
720 (12 seconds). Parameters are requested count, width, height, FPS and first frame. The recorder
checks every render-frame ID, expected show time and timeline readback. Successful capture pauses the
editor so the scene remains available for inspection. `LiveFrameRecorder.Cancel()` restores state.

Outputs:

- `frame_000000.png`, ...: stage plus authored fade, without lyrics/HUD.
- `frames.jsonl`: per-frame time, scene, cast, camera, render format and validation details.
- `recording.json`: requested interval/cadence/count and terminal completion status.

The current recorder declares `scope: interval`; it does not assert complete-live coverage. The current
integer clock, cleanup/output path and evaluated timeline checks have been exercised by bounded live
recordings, including the61-frame118–119 s before/after/repeat runs documented in
`docs/FOG_DOF_FILM_VERIFICATION.md`. They are not a complete official/viewer sequence.

## Official bridge

```bash
python tools/fidelity/game_bridge.py status
python tools/fidelity/game_bridge.py screenshot --channel-order RGBA --arguments '{"path":"D:/captures/unique-frame.png"}'
python tools/fidelity/game_bridge.py convert-raw --channel-order RGBA --arguments '{"path":"D:/captures/existing.raw","output":"D:/captures/new-corrected.png"}'
```

The client uses the existing injected bridge; it does not install or replace it. Raw captures contain
an eight-byte little-endian width/height header followed by four bytes per pixel, **without a format
tag**. `screenshot` and `convert-raw` therefore require explicit `RGBA` or `BGRA`; omission fails before
a capture request. Both validate dimensions and exact payload length and refuse output overwrites.
The decoder preserves alpha; the saved comparison PNG is RGB. Conversion does not modify the raw file.

**RGBA was independently verified on 2026-11-03**, using two known opaque ImGui colors rendered into
the captured swapchain, and rechecked after restarting the game. Title/tab controls matched 14,901 /
1,141 RGBA pixels and zero reversed-BGRA pixels. This establishes byte order for the measured processes,
not the DXGI enum, HDR mode or transfer function. See `docs/CAPTURE_FORMAT_VERIFICATION.md`.
The external `game_mcp.py` PNG converter still swaps red/blue; use this repository converter or request
raw-only output until that external server is corrected. Do not infer a format from scene appearance.

Screenshots have **no atomic show clock or consecutive-frame guarantee**. Do not manufacture a full
reference manifest from independent screenshots. Metadata must come from the matching runtime build;
do not reuse old raw offsets.

## Explicit seek diagnostics (not playback evidence)

```bash
python tools/fidelity/live_seek.py state
python tools/fidelity/live_seek.py shot 12.751 D:/captures/new-port.png --diagnostic
python tools/fidelity/game_shot.py probe
python tools/fidelity/game_shot.py shoot 12.751 D:/captures/new-official.png --channel-order RGBA --window 30 --tolerance 0.05 --diagnostic
python tools/fidelity/load_and_capture.py --music-id 1083 --times 12.751 24 --outdir D:/captures/new-session --diagnostic
```

The port must be in unpaused Play mode. Its shot helper stops/moves the audio clock, pins the live
identity, waits for evaluated timeline and later player frames, and renders in a separate request.
It deliberately leaves the scene frozen. The loader refuses an existing live or roster instead of
clearing it. Use `LiveFrameRecorder`, not independent seeks, for animation/playback comparisons.

Official shots pin `Director.get_Instance`, wait for an advancing clock, and take fresh samples
immediately around the screenshot request. Both residuals must be within the requested tolerance;
missed, frozen, expired or changed-Director captures fail. **Tolerance constrains the clock samples,
not the swapchain image's true time.** The bridge can return an earlier presented image. Output is
explicitly non-atomic/unverified and cannot become a full-live manifest. Both helpers reject overwrites
and discard unpublished files after a failed readback. Nested `ERR:` results fail even inside a
successful MCP execution envelope.

## Compare paired manifests

```bash
python tools/fidelity/compare_frames.py reference/frames.jsonl port/frames.jsonl --output comparison.json
python -m unittest discover -s tools/fidelity -p 'test_*.py' -v
```

Metadata, cast, image size, format/encoding, UI-layer choices, time and cadence must be compatible.
Missing metadata or unmatched frames invalidate certification, even when images happen to be identical.
Masks are diagnostic only: they cannot certify full-frame equality. Interval equality is separate from
full-live equality. Complete-live certification additionally requires explicitly complete `full_live`
recordings with a known terminal frame. Old evidence recorded before `recording.json` was introduced is
useful for visual inspection but intentionally cannot pass the stricter completeness gate.

## Tests

`Assets/Tests/Editor/UmaViewer.Fidelity.Editor.Tests.asmdef` contains Unity regression/GPU tests.
Offline roster tests are additional and do not replace scene loading or visual comparison.
Do not combine pass counts from separate executions into a fictitious single green engine run.
