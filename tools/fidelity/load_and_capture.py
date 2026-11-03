"""Load a fresh live and orchestrate explicit frozen seek diagnostics only.

For sequential playback use LiveFrameRecorder.Arm + the normal live start instead.
Arbitrary `--times` cannot establish playback continuity or certify a full live.
This command never clears roster objects, reloads an active live or freezes a loader.
It leaves the final diagnostic seek frozen and requires a NEW output directory.

Usage:
    python tools/fidelity/load_and_capture.py --music-id 1083 --times 12 24 \
        --outdir D:/captures/new-session --diagnostic
"""

import argparse
import json
import sys
import time
from pathlib import Path

from unity_mcp import UnityMcp, McpError
from live_seek import (SCHEMA, OPTIONS, capture, dimensions, execute_checked, number,
                       read_state, remaining, target_time)

# UmaViewerUI.DebugAutoLoadLive has a single-flight AutoLiveSelect_* guard and may
# return without loading. Check those existing APIs rather than deleting the guard.
LOAD = r"""
if (!UnityEngine.Application.isPlaying || UnityEditor.EditorApplication.isPaused)
    return "ERR: enter unpaused Play mode before loading";
if (UnityEngine.Time.timeScale <= 0f || float.IsNaN(UnityEngine.Time.timeScale)
    || float.IsInfinity(UnityEngine.Time.timeScale)) return "ERR: loader requires an advancing player clock";
if (Gallop.Live.Director.instance != null) return "ERR: an active live cannot be reloaded";
foreach (var d in UnityEngine.Resources.FindObjectsOfTypeAll<Gallop.Live.Director>())
    if (d != null && d.gameObject.scene.IsValid()) return "ERR: a live exists or is loading; start a fresh Play session";
foreach (var recorder in UnityEngine.Resources.FindObjectsOfTypeAll<Gallop.Live.LiveFrameRecorder>())
    if (recorder != null && recorder.gameObject.scene.IsValid()) return "ERR: a frame recorder is running";
if (!string.IsNullOrEmpty(UnityEditor.SessionState.GetString("UmaViewer.Fidelity.PendingCapture", "")))
    return "ERR: a LiveFrameRecorder request is armed; do not mix recording and seek diagnostics";
foreach (var go in UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.GameObject>())
    if (go != null && go.scene.IsValid() && go.name.StartsWith("AutoLiveSelect"))
        return "ERR: roster/load already exists; start a fresh Play session (nothing was destroyed)";
var ui = UnityEngine.Object.FindObjectOfType<UmaViewerUI>();
if (ui == null) return "ERR: no UmaViewerUI";
if (ui.LiveTime) return "ERR: a live load is already in progress";
ui.DebugAutoLoadLive($MUSIC_ID);
if (!ui.LiveTime) return "ERR: DebugAutoLoadLive rejected the load; inspect the Unity console";
return new { schema = "umaviewer-seek-diagnostic/v1", status = "loading", musicId = $MUSIC_ID };
"""


def load(client, music_id, timeout=120, clock=None, sleep=None):
    if type(music_id) is not int or not 0 < music_id < 2**31:
        raise ValueError("music_id must be a positive int32 value")
    timeout = number(timeout, "load timeout", positive=True)
    clock, sleep = clock or time.monotonic, sleep or time.sleep
    deadline = clock() + timeout
    response = execute_checked(client, LOAD.replace("$MUSIC_ID", str(music_id)), deadline, clock)
    if response.get("status") != "loading" or response.get("musicId") != music_id:
        raise McpError("Loader did not acknowledge the requested live")
    pinned = None
    while True:
        # Readiness is _isLiveSetup, not merely the existence of a Director. No
        # timeScale/audio/clock writes occur until live_seek owns an explicit seek.
        state = read_state(client, deadline, clock, ready=False)
        if state["director"] != 0:
            identity = (state["director"], state["sceneHandle"])
            if pinned is not None and identity != pinned:
                raise McpError("Director/scene changed while loading; refusing to rebind")
            pinned = identity
        elif pinned is not None:
            raise McpError("Director disappeared while loading")
        if state["status"] == "ready":
            if state["musicId"] != music_id:
                raise McpError("A different live finished loading")
            if state["timeScale"] <= 0:
                raise McpError("Live froze while loading; no diagnostics captured")
            return state
        sleep(min(0.1, remaining(deadline, clock)))


def validate_request(music_id, times, outdir, options, width, height, load_timeout, capture_timeout, diagnostic):
    if not diagnostic:
        raise ValueError("--diagnostic is required; targeted seeks are not a playback recording")
    if type(music_id) is not int or not 0 < music_id < 2**31:
        raise ValueError("music_id must be a positive int32 value")
    if not times:
        raise ValueError("provide explicit diagnostic times")
    targets = [target_time(value) for value in times]
    if len(set(targets)) != len(targets):
        raise ValueError("diagnostic times must be distinct at Director float precision")
    if options not in OPTIONS:
        raise ValueError(f"options must be one of {OPTIONS}")
    dimensions(width, height)
    number(load_timeout, "load timeout", positive=True)
    number(capture_timeout, "capture timeout", positive=True)
    root = Path(outdir).absolute()
    if root.exists() or root.is_symlink():
        raise FileExistsError(f"use a new diagnostic output directory: {root}")
    if not root.parent.is_dir():
        raise FileNotFoundError(f"create the output parent first: {root.parent}")
    return targets, root


def load_and_capture(client, music_id, times, outdir, options="StageWithFade", width=1920, height=1080,
                     load_timeout=120, capture_timeout=90, diagnostic=False, clock=None, sleep=None):
    targets, root = validate_request(music_id, times, outdir, options, width, height,
                                     load_timeout, capture_timeout, diagnostic)
    ready = load(client, music_id, load_timeout, clock, sleep)
    if any(target >= ready["totalTime"] for target in targets):
        raise ValueError("a requested diagnostic time reaches/passes the authored live end")
    root.mkdir()  # Exclusive: never combine this run with existing images.
    images = []
    try:
        for index, target in enumerate(targets):
            # An ordinal prevents filenames rounded to milliseconds colliding.
            path = root / f"port_{index:04d}_{target:.6f}.png"
            images.append(capture(client, target, path, options, width, height, capture_timeout,
                                  expected=ready, diagnostic=True, clock=clock, sleep=sleep))
    except BaseException:
        if not any(root.iterdir()):
            root.rmdir()
        # Already completed diagnostics are not overwritten or mislabelled as a
        # completed recording. Errors propagate; do not continue to another live.
        raise
    return {"ok": True, "schema": SCHEMA, "scope": "seek-diagnostic", "diagnosticOnly": True,
            "verified": False, "fullLiveCertificate": False, "playbackValidated": False,
            "musicId": music_id, "images": images, "leftFrozen": True,
            "pairing": "unverified: independent frozen seeks; use LiveFrameRecorder for sequential playback"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--music-id", type=int, required=True)
    parser.add_argument("--times", nargs="+", type=float, required=True)
    parser.add_argument("--outdir", required=True)
    parser.add_argument("--diagnostic", action="store_true", required=True)
    parser.add_argument("--options", choices=OPTIONS, default="StageWithFade")
    parser.add_argument("--width", type=int, default=1920)
    parser.add_argument("--height", type=int, default=1080)
    parser.add_argument("--load-timeout", type=float, default=120)
    parser.add_argument("--capture-timeout", type=float, default=90)
    args = parser.parse_args()
    validate_request(args.music_id, args.times, args.outdir, args.options, args.width, args.height,
                     args.load_timeout, args.capture_timeout, args.diagnostic)
    client = UnityMcp(timeout=max(args.load_timeout, args.capture_timeout))
    result = load_and_capture(client, args.music_id, args.times, args.outdir, args.options, args.width,
                              args.height, args.load_timeout, args.capture_timeout, args.diagnostic)
    print(json.dumps(result, ensure_ascii=False, indent=2, allow_nan=False))


if __name__ == "__main__":
    try:
        main()
    except (McpError, TimeoutError, OSError, ValueError, ImportError) as error:
        print(f"{type(error).__name__}: {error}", file=sys.stderr)
        sys.exit(1)
