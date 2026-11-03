"""Fail-closed, frozen seek diagnostics for the UmaViewer port, not playback evidence.

`shot` performs a seek, observes evaluated timeline/player frames in separate MCP
requests, then renders. It cannot validate state accumulated by sequential playback.
The editor must already be playing and unpaused. A seek intentionally leaves the live
frozen; this tool never resumes, reloads or substitutes another Director.

Usage:
    python tools/fidelity/live_seek.py state
    python tools/fidelity/live_seek.py seek 56.338
    python tools/fidelity/live_seek.py shot 56.338 D:/captures/new.png --diagnostic
"""

import argparse
import json
import math
import os
import re
import shutil
import struct
import sys
import tempfile
import time
from pathlib import Path

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from unity_mcp import UnityMcp, McpError, tool_result  # noqa: E402

SCHEMA = "umaviewer-seek-diagnostic/v1"
OPTIONS = ("All", "Clean", "StageWithFade")  # LiveCaptureUtility.Options
CLOCK_TOLERANCE = 0.0001  # Same readback gate as LiveFrameRecorder.TryRecord, not an accuracy claim.
MAX_PIXELS = 64 * 1024 * 1024  # Diagnostic allocation safety limit, not authored game data.
POLL_INTERVAL = 0.05
IDENTITY_FIELDS = ("director", "timeline", "sceneHandle", "scene", "scenePath",
                   "activeSceneHandle", "musicId", "stage", "characters", "totalTime")

# Inspected APIs: Director.instance, _isLiveSetup, _liveTimelineControl,
# MainCameraTransform, live, sliderControl; LiveTimelineControl.currentLiveTime.
# Do not fall back to a heap search or LiveCaptureUtility's camera-name fallback.
READY = r"""
if (!UnityEngine.Application.isPlaying) return "ERR: enter Play mode first";
if (UnityEditor.EditorApplication.isPaused) return "ERR: editor is paused; player frames cannot advance";
var d = Gallop.Live.Director.instance;
if (d == null)
    return new { schema = "umaviewer-seek-diagnostic/v1", status = "waiting", director = 0,
        sceneHandle = 0, reason = "no authoritative Director.instance" };
var scene = d.gameObject.scene;
if (!scene.IsValid() || !scene.isLoaded) return "ERR: Director scene is not loaded";
if (!d._isLiveSetup || d._liveTimelineControl == null || d._liveTimelineControl.data == null
    || d.live == null || d.sliderControl == null || d.CharaContainerScript == null
    || d.CharaContainerScript.Count == 0 || d.MainCameraTransform == null)
    return new { schema = "umaviewer-seek-diagnostic/v1", status = "waiting",
        director = d.GetInstanceID(), sceneHandle = scene.handle, reason = "live setup incomplete" };
var timeline = d._liveTimelineControl;
var camera = d.MainCameraTransform.GetComponent<UnityEngine.Camera>();
if (!d.isActiveAndEnabled || !timeline.isActiveAndEnabled || camera == null || !camera.isActiveAndEnabled)
    return "ERR: inactive Director, timeline or authoritative live camera";
if (camera.gameObject.scene.handle != scene.handle || timeline.gameObject.scene.handle != scene.handle
    || UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle != scene.handle)
    return "ERR: Director, timeline, camera and active scene disagree";
if (d.IsRecordVMD || timeline.IsRecordVMD || d.sliderControl.is_Touched || d.sliderControl.is_Outed)
    return "ERR: VMD recording or slider input owns the live clock";
foreach (var recorder in UnityEngine.Resources.FindObjectsOfTypeAll<Gallop.Live.LiveFrameRecorder>())
    if (recorder != null && recorder.gameObject.scene.IsValid()) return "ERR: a LiveFrameRecorder owns playback";
foreach (var character in d.CharaContainerScript)
    if (character == null) return "ERR: missing live character";
if (d.liveMusic == null || d.liveMusic.sourceList == null || d.liveMusic.sourceList.Count == 0)
    return "ERR: no music clock to seek and assert";
foreach (var source in d.liveMusic.sourceList)
    if (source == null || source.clip == null || source.clip.frequency <= 0 || source.timeSamples < 0)
        return "ERR: missing music source, clip or sample clock";
System.Func<float, bool> finite = value => !float.IsNaN(value) && !float.IsInfinity(value);
if (!finite(d.totalTime) || d.totalTime <= 0f || !finite(d._liveCurrentTime)
    || d._liveCurrentTime < 0f || d._liveCurrentTime >= d.totalTime
    || !finite(timeline.currentLiveTime) || timeline.currentLiveTime < 0f
    || timeline.currentLiveTime >= d.totalTime || !finite(UnityEngine.Time.timeScale))
    return "ERR: invalid live clock or authored duration";
"""

READBACK = r"""
return new {
    schema = "umaviewer-seek-diagnostic/v1", status = "ready", operation = $OPERATION,
    director = d.GetInstanceID(), timeline = timeline.GetInstanceID(),
    sceneHandle = scene.handle, scene = scene.name, scenePath = scene.path,
    activeSceneHandle = UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle,
    musicId = d.live.MusicId, stage = d.live.BackGroundId, characters = d.CharaContainerScript.Count,
    totalTime = d.totalTime, time = d._liveCurrentTime, timelineTime = timeline.currentLiveTime,
    audioTime = (double)d.liveMusic.sourceList[0].timeSamples / d.liveMusic.sourceList[0].clip.frequency,
    audioReportedTime = d.liveMusic.sourceList[0].time,
    audioTimeSamples = d.liveMusic.sourceList[0].timeSamples, audioFrequency = d.liveMusic.sourceList[0].clip.frequency,
    timeScale = UnityEngine.Time.timeScale,
    sync = d._syncTime, frame = UnityEngine.Time.frameCount, camera = camera.GetInstanceID(),
    written = $WRITTEN
};
"""


def number(value, name, minimum=0, positive=False):
    if isinstance(value, bool) or not isinstance(value, (int, float)):
        raise ValueError(f"{name} must be a finite number")
    try:
        result = float(value)
    except OverflowError as error:
        raise ValueError(f"{name} is out of range") from error
    if not math.isfinite(result) or result < minimum or (positive and result == minimum):
        raise ValueError(f"{name} is out of range")
    return result


def target_time(value):
    value = number(value, "target")
    try:
        rounded = struct.unpack("<f", struct.pack("<f", value))[0]
    except (OverflowError, struct.error) as error:
        raise ValueError("target is outside the Director float range") from error
    if not math.isfinite(rounded):
        raise ValueError("target is outside the Director float range")
    return rounded


def dimensions(width, height):
    if any(type(v) is not int or v <= 0 or v > 2**31 - 1 for v in (width, height)):
        raise ValueError("capture dimensions must be positive int32 values")
    if width * height > MAX_PIXELS:
        raise ValueError("capture exceeds the diagnostic pixel limit")


def output_path(path):
    path = Path(path).absolute()
    if path.suffix != ".png":
        raise ValueError("capture path must end in .png")
    if path.exists() or path.is_symlink():
        raise FileExistsError(f"refusing to overwrite {path}")
    if not path.parent.is_dir():
        raise FileNotFoundError(f"create the output directory first: {path.parent}")
    return path


def publish(source, destination):
    """Exclusive creation also protects against a file appearing after preflight."""
    with Path(destination).open("xb") as output:
        try:
            with Path(source).open("rb") as input_file:
                shutil.copyfileobj(input_file, output)
        except BaseException:
            output.close()
            Path(destination).unlink()
            raise


def _reject_errors(value):
    if isinstance(value, str):
        if re.search(r"(?im)^\s*ERR(?:OR)?(?:\b|:)", value):
            raise McpError(value)
        try:
            decoded = json.loads(value)
        except (ValueError, TypeError):
            return
        if decoded != value:
            _reject_errors(decoded)
    elif isinstance(value, dict):
        if value.get("success") is False or value.get("ok") is False or value.get("isError"):
            raise McpError(json.dumps(value, ensure_ascii=False))
        if value.get("error"):
            raise McpError(str(value["error"]))
        for child in value.values():
            _reject_errors(child)
    elif isinstance(value, list):
        for child in value:
            _reject_errors(child)


def execution_result(value):
    """ExecuteCode.cs returns success/data/result even when user code returns ERR."""
    _reject_errors(value)
    for _ in range(12):
        if isinstance(value, str):
            try:
                value = json.loads(value)
            except ValueError as error:
                raise McpError(f"Missing structured capture readback: {value}") from error
        elif isinstance(value, dict):
            if value.get("schema") == SCHEMA:
                return value
            if "content" in value or "structuredContent" in value:
                value = tool_result(value)
            elif value.get("success") is True and isinstance(value.get("data"), dict):
                value = value["data"].get("result")
            elif "result" in value:
                value = value["result"]
            else:
                break
        else:
            break
    raise McpError("Missing or unsupported structured capture readback")


def remaining(deadline, clock):
    budget = deadline - clock()
    if budget <= 0:
        raise TimeoutError("capture deadline expired; no verified image may be published")
    return budget


def execute_checked(client, code, deadline=None, clock=None):
    clock = clock or time.monotonic
    saved_timeout = client.timeout
    if deadline is not None:
        client.timeout = min(number(saved_timeout, "bridge timeout", positive=True), remaining(deadline, clock))
    try:
        result = execution_result(client.execute(code))
    finally:
        client.timeout = saved_timeout
    if deadline is not None:
        remaining(deadline, clock)
    return result


def _readback(operation, written="(string)null"):
    return READBACK.replace("$OPERATION", json.dumps(operation)).replace("$WRITTEN", written)


STATE = READY + _readback("state")


def validate_state(state, ready=True):
    if state.get("status") == "waiting" and not ready:
        for key in ("director", "sceneHandle"):
            if type(state.get(key)) is not int:
                raise McpError(f"Missing waiting identity: {key}")
        return state
    if state.get("status") != "ready":
        raise McpError(f"Live is not ready: {state}")
    try:
        for key in ("director", "timeline", "sceneHandle", "activeSceneHandle", "camera"):
            value = state.get(key)
            if type(value) is not int or value == 0 or not -2**31 <= value < 2**31:
                raise ValueError(f"invalid {key}")
        for key in ("frame", "characters", "musicId"):
            value = state.get(key)
            if type(value) is not int or not (0 if key == "frame" else 1) <= value < 2**31:
                raise ValueError(f"invalid {key}")
        for key in ("scene", "stage", "scenePath"):
            if not isinstance(state.get(key), str) or (key != "scenePath" and not state[key]):
                raise ValueError(f"invalid {key}")
        if state["sceneHandle"] != state["activeSceneHandle"] or type(state.get("sync")) is not bool:
            raise ValueError("invalid active scene or synchronization flag")
        total = number(state.get("totalTime"), "totalTime", positive=True)
        for key in ("time", "timelineTime"):
            if number(state.get(key), key) >= total:
                raise ValueError(f"{key} is outside the authored duration")
        audio_time = number(state.get("audioTime"), "audioTime")
        samples, frequency = state.get("audioTimeSamples"), state.get("audioFrequency")
        if type(samples) is not int or not 0 <= samples < 2**31:
            raise ValueError("invalid audio sample cursor")
        if type(frequency) is not int or not 0 < frequency < 2**31:
            raise ValueError("invalid audio sample frequency")
        if abs(audio_time - samples / frequency) > CLOCK_TOLERANCE:
            raise ValueError("audio time disagrees with sample cursor")
        number(state.get("audioReportedTime"), "audioReportedTime")
        number(state.get("timeScale"), "timeScale")
    except ValueError as error:
        raise McpError(f"Invalid live readback: {error}") from error
    return state


def read_state(client, deadline=None, clock=None, ready=True):
    return validate_state(execute_checked(client, STATE, deadline, clock), ready)


def assert_identity(state, expected):
    if any(state.get(key) != expected.get(key) for key in IDENTITY_FIELDS):
        raise McpError("Director, timeline, scene or live identity changed; refusing to rebind")


def _identity_guard(expected):
    values = {
        "d.GetInstanceID()": expected["director"], "timeline.GetInstanceID()": expected["timeline"],
        "scene.handle": expected["sceneHandle"], "scene.name": expected["scene"],
        "scene.path": expected["scenePath"], "d.live.MusicId": expected["musicId"],
        "d.live.BackGroundId": expected["stage"], "d.CharaContainerScript.Count": expected["characters"],
    }
    tests = [f"{expression} != {json.dumps(value)}" for expression, value in values.items()]
    tests += ["Gallop.Live.Director.instance != d", "d._liveTimelineControl != timeline",
              f"d.totalTime != {expected['totalTime']:.9g}f"]
    return "\nif (" + " || ".join(tests) + ') return "ERR: pinned live identity changed";\n'


def _clock_guard(target):
    return f"""
if (!d._syncTime || UnityEngine.Time.timeScale != 0f
    || !finite(d._liveCurrentTime) || !finite(timeline.currentLiveTime)
    || !finite(d.liveMusic.sourceList[0].time)
    || System.Math.Abs(d._liveCurrentTime - {target:.9g}f) > {CLOCK_TOLERANCE}f
    || System.Math.Abs(timeline.currentLiveTime - {target:.9g}f) > {CLOCK_TOLERANCE}f
    || System.Math.Abs((double)d.liveMusic.sourceList[0].timeSamples / d.liveMusic.sourceList[0].clip.frequency - {target:.9g}f) > {CLOCK_TOLERANCE}f)
    return "ERR: Director, evaluated timeline or audio seek readback mismatch";
"""


def assert_seek(state, target, timeline=True):
    keys = ("time", "audioTime", "timelineTime") if timeline else ("time", "audioTime")
    if not state["sync"] or state["timeScale"] != 0 or any(
            abs(state[key] - target) > CLOCK_TOLERANCE for key in keys):
        raise McpError("Frozen Director, audio and evaluated timeline do not match the requested time")


def seek(client, target, timeout=90, expected=None, clock=None, sleep=None):
    target = target_time(target)
    timeout = number(timeout, "timeout", positive=True)
    clock, sleep = clock or time.monotonic, sleep or time.sleep
    deadline = clock() + timeout
    initial = read_state(client, deadline, clock)
    if expected is not None:
        assert_identity(initial, validate_state(expected))
    if target >= initial["totalTime"]:
        raise ValueError("target must be before the authored live end")
    code = READY + _identity_guard(initial) + f"""
float target = {target:.9g}f;
if (target < 0f || target >= d.totalTime) return "ERR: target outside authored live duration";
foreach (var source in d.liveMusic.sourceList)
    if (!finite(source.clip.length) || target >= source.clip.length)
        return "ERR: target outside a music clip; refusing a clamped audio seek";
UnityEngine.Time.timeScale = 0f;
UmaViewerAudio.Stop(d.liveMusic);
UmaViewerAudio.SetTime(d.liveMusic, target);
if (d.liveVocal != null)
    foreach (var vocal in d.liveVocal) if (vocal != null) UmaViewerAudio.Stop(vocal);
d._liveCurrentTime = target;
d._syncTime = true;
""" + _readback("seek")
    sought = validate_state(execute_checked(client, code, deadline, clock))
    assert_identity(sought, initial)
    assert_seek(sought, target, timeline=False)
    evaluated_frame = None
    previous_frame = sought["frame"]
    while True:
        state = read_state(client, deadline, clock)
        assert_identity(state, sought)
        assert_seek(state, target, timeline=False)
        if state["frame"] < previous_frame:
            raise McpError("Player frame counter moved backwards")
        previous_frame = state["frame"]
        if abs(state["timelineTime"] - target) <= CLOCK_TOLERANCE and state["frame"] > sought["frame"]:
            if evaluated_frame is None:
                evaluated_frame = state["frame"]
            # AlterUpdate sets currentLiveTime, but cameras/formation/lighting are
            # AlterLateUpdate work. UpdateMainCamera consumes its switch next Update.
            # Two later player frames cover both even if MCP ran before LateUpdate.
            if state["frame"] >= evaluated_frame + 2:
                return {**state, "seekFrame": sought["frame"], "evaluatedFrame": evaluated_frame,
                        "target": target, "diagnosticOnly": True, "verified": False,
                        "fullLiveCertificate": False, "leftFrozen": True}
        elif evaluated_frame is not None:
            raise McpError("Evaluated timeline moved away from the pinned seek")
        sleep(min(POLL_INTERVAL, remaining(deadline, clock)))


def capture(client, target, path, options="StageWithFade", width=1920, height=1080,
            timeout=90, expected=None, diagnostic=False, clock=None, sleep=None):
    if not diagnostic:
        raise ValueError("explicit diagnostic=True / --diagnostic is required; seek is not playback evidence")
    dimensions(width, height)
    if options not in OPTIONS:
        raise ValueError(f"options must be one of {OPTIONS}")
    destination = output_path(path)
    target = target_time(target)
    timeout = number(timeout, "timeout", positive=True)
    clock = clock or time.monotonic
    deadline = clock() + timeout
    # Import/validate image support before freezing the live.
    from PIL import Image
    settled = seek(client, target, remaining(deadline, clock), expected, clock, sleep)
    with tempfile.TemporaryDirectory(prefix=".seek-diagnostic-", dir=destination.parent) as directory:
        staged = Path(directory) / "frame.png"
        path_literal = json.dumps(staged.as_posix(), ensure_ascii=True)
        guard = _identity_guard(settled) + _clock_guard(target) + f"""
if (UnityEngine.Time.frameCount < {settled['frame']} || UnityEngine.Time.frameCount < {settled['evaluatedFrame'] + 2}
    || camera.GetInstanceID() != {settled['camera']}) return "ERR: frame or camera changed before capture";
"""
        code = READY + guard + f"""
string path = {path_literal};
if (System.IO.File.Exists(path) || System.IO.Directory.Exists(path)) return "ERR: output already exists";
if (!System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(path))) return "ERR: missing output directory";
if ({width} > UnityEngine.SystemInfo.maxTextureSize || {height} > UnityEngine.SystemInfo.maxTextureSize)
    return "ERR: capture dimensions exceed this device's texture limit";
string written = Gallop.Live.LiveCaptureUtility.RenderToPng(camera, {width}, {height}, path,
    Gallop.Live.LiveCaptureUtility.Options.{options});
if (written != path || !System.IO.File.Exists(path)) return "ERR: renderer produced no image";
""" + guard + _readback("render", "written")
        captured = validate_state(execute_checked(client, code, deadline, clock))
        assert_identity(captured, settled)
        assert_seek(captured, target)
        if captured["frame"] < settled["frame"] or captured["camera"] != settled["camera"]:
            raise McpError("Frame/camera capture readback changed")
        if captured.get("written") != staged.as_posix():
            raise McpError("Renderer did not acknowledge the staged output path")
        with Image.open(staged) as image:
            if image.format != "PNG" or image.size != (width, height):
                raise McpError("Rendered image dimensions/format disagree with the request")
            image.verify()
        remaining(deadline, clock)
        publish(staged, destination)
    return {"ok": True, "schema": SCHEMA, "scope": "seek-diagnostic", "diagnosticOnly": True,
            "verified": False, "fullLiveCertificate": False, "playbackValidated": False,
            "pairing": "unverified diagnostic-only: frozen seek, not sequential or full-live evidence",
            "target": target, "seekFrame": settled["seekFrame"], "evaluatedFrame": settled["evaluatedFrame"],
            "readback": {key: value for key, value in captured.items() if key != "written"},
            "image": str(destination), "width": width, "height": height, "options": options, "leftFrozen": True}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--timeout", type=float, default=90)
    commands = parser.add_subparsers(dest="command", required=True)
    commands.add_parser("state")
    seek_parser = commands.add_parser("seek")
    seek_parser.add_argument("time", type=float)
    shot = commands.add_parser("shot")
    shot.add_argument("time", type=float)
    shot.add_argument("path")
    shot.add_argument("--diagnostic", action="store_true", required=True)
    shot.add_argument("--options", choices=OPTIONS, default="StageWithFade")
    shot.add_argument("--width", type=int, default=1920)
    shot.add_argument("--height", type=int, default=1080)
    args = parser.parse_args()
    number(args.timeout, "timeout", positive=True)
    if args.command != "state":
        target_time(args.time)
    if args.command == "shot":
        output_path(args.path)
        dimensions(args.width, args.height)
    client = UnityMcp(timeout=args.timeout)
    if args.command == "state":
        result = read_state(client, ready=False)
    elif args.command == "seek":
        result = seek(client, args.time, args.timeout)
    else:
        result = capture(client, args.time, args.path, args.options, args.width, args.height,
                         args.timeout, diagnostic=args.diagnostic)
    print(json.dumps(result, ensure_ascii=False, indent=2, allow_nan=False))


if __name__ == "__main__":
    try:
        main()
    except (McpError, TimeoutError, OSError, ValueError, ImportError) as error:
        print(f"{type(error).__name__}: {error}", file=sys.stderr)
        sys.exit(1)
