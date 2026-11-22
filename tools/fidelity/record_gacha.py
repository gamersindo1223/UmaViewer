"""Durable local gacha camera-target capture. No draws, network assets or parity claims.

prepare/validate/cancel/wait are offline; ONLY record invokes the existing Unity MCP.
The editor must already be initialized in unpaused Play. Never enters/stops Play.
"""
import argparse
import hashlib
import json
import math
import os
from pathlib import Path
import re
import sys
import time
import uuid

sys.path.insert(0, str(Path(__file__).resolve().parent))
from unity_mcp import McpError, UnityMcp, tool_result

SCHEMA = "umaviewer-gacha-capture/v1"
MODE = "normal-camera-target/endCameraRendering"
FPS = 30
TOLERANCE = 0.0002  # Float readback tolerance, not game timing.
TERMINAL = {"completed", "failed", "cancelled", "timed_out"}
TEMPLATE = Path(__file__).with_suffix(".cs.txt")
ROOT = Path(__file__).resolve().parents[2]
CLEANUP_FLAGS = ("attempted", "confirmed", "callbacksDetached", "sessionStopReturned",
                 "ownedSessionDestroyed", "activeReleased", "cameraTargetRestored",
                 "renderTargetReleased", "camerasRestored", "builderRestored",
                 "settingsRestored", "streamsClosed", "guardReleased")


class CaptureError(RuntimeError):
    pass


def require(condition, message):
    if not condition:
        raise CaptureError(message)


def number(value, name, minimum=0):
    require(type(value) in (int, float), f"{name}: expected number")
    require(math.isfinite(value) and value >= minimum, f"{name}: nonfinite/out of range")
    return value


def integer(value, name, minimum=0, maximum=2**31 - 1):
    require(type(value) is int and minimum <= value <= maximum, f"{name}: expected bounded integer")
    return value


def read_json(path):
    def reject_constant(value):
        raise CaptureError(f"Nonfinite JSON constant: {value}")
    return json.loads(Path(path).read_text(encoding="utf-8"), parse_constant=reject_constant)


def atomic_json(path, value, *, exclusive=False):
    path = Path(path)
    staging = path.with_name(path.name + ".new")
    with staging.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(value, stream, ensure_ascii=False, allow_nan=False, indent=2)
        stream.write("\n")
    if exclusive:
        # Hard link provides atomic no-clobber publication on Windows and POSIX.
        try:
            os.link(staging, path)
        finally:
            staging.unlink()
    else:
        os.replace(staging, path)


def request_settings(cards, *, include_introduction=True, width=960, height=540,
                     wait_tap_hold_frames=6, max_frames=18000, timeout=900,
                     load_timeout=180, stall_timeout=30):
    require(isinstance(cards, (list, tuple)) and len(cards) in (1, 10), "Choose exactly one or ten explicit card IDs")
    for card in cards:
        integer(card, "card ID", 1)
    require(type(include_introduction) is bool, "include_introduction must be boolean")
    integer(width, "width", 1); integer(height, "height", 1)
    require(width * height <= 16 * 1024 * 1024, "Capture allocation safety limit exceeded")
    integer(wait_tap_hold_frames, "WaitTap hold", 0, 300)
    integer(max_frames, "max_frames", 2)
    for value, name in ((timeout, "timeout"), (load_timeout, "load_timeout"), (stall_timeout, "stall_timeout")):
        require(number(value, name) > 0, f"{name} must be positive")
    require(load_timeout <= timeout and stall_timeout <= timeout, "Sub-deadlines exceed capture timeout")
    return dict(schema=SCHEMA, cards=list(cards), includeIntroduction=include_introduction,
                width=width, height=height, fps=FPS, waitTapHoldFrames=wait_tap_hold_frames,
                maxFrames=max_frames, timeoutSeconds=timeout, loadTimeoutSeconds=load_timeout,
                stallTimeoutSeconds=stall_timeout, scope="local-preview-sequence", officialParity=False)


def render_source(directory, run_id):
    text = TEMPLATE.read_text(encoding="utf-8")
    for key, value in (("__OUTPUT_DIRECTORY__", str(Path(directory).resolve()).replace("\\", "/")),
                       ("__RUN_ID__", run_id)):
        require(text.count(key) == 1, f"Template token missing or ambiguous: {key}")
        text = text.replace(key, json.dumps(value, ensure_ascii=True))
    require(len(text) < 50000, "Request exceeds ExecuteCode.cs length limit")
    return text


def prepare(outdir, cards, **settings):
    request = request_settings(cards, **settings)
    path = Path(outdir).absolute()
    require(path.parent.is_dir(), "Create the output parent first")
    require(not path.exists() and not path.is_symlink(), "Use a NEW output directory, not even an existing empty one")
    resolved = path.resolve()
    require(not resolved.is_relative_to(ROOT / "Assets"), "Captures must be outside Assets")
    request.update(directory=resolved.as_posix(), runId=uuid.uuid4().hex)
    source = render_source(resolved, request["runId"])
    request["sourceSha256"] = hashlib.sha256(source.encode()).hexdigest()
    request["templateSha256"] = hashlib.sha256(TEMPLATE.read_bytes()).hexdigest()
    path.mkdir()  # Exclusive: races fail before any engine request.
    with (path / "request.cs.txt").open("x", encoding="utf-8", newline="\n") as stream:
        stream.write(source)
    atomic_json(path / "request.json", request, exclusive=True)
    atomic_json(path / "schema.json", schema_document(), exclusive=True)
    return request


def schema_document():
    """Retained machine-readable outline; validate_recording enforces cross-file invariants."""
    return {"$schema": "https://json-schema.org/draft/2020-12/schema", "$id": SCHEMA,
            "title": "Local gacha camera-target capture, not official parity", "type": "object",
            "required": ["schema", "runId", "status", "scope", "officialParity", "cleanup"],
            "properties": {"schema": {"const": SCHEMA}, "scope": {"const": "local-preview-sequence"},
                           "officialParity": {"const": False},
                           "status": {"enum": ["loading", "recording", "draining-audio", "cleaning", *sorted(TERMINAL)]},
                           "cleanup": {"type": ["object", "null"]}},
            "$defs": {"frame": {"type": "object", "required": [
                "schema", "runId", "sequence", "unityFrame", "time", "presentationTime", "cut",
                "cutInstanceId", "resultIndex", "cardId", "isWaiting", "isWaitingForVoice", "isComplete",
                "image", "imageSha256", "camera", "fieldOfView", "actors", "props", "nameplate", "comment", "audio"]}},
            "x-clock-policy": "Consecutive player frames; 30fps capture delta AFTER load. Cut time freezes at waits; presentation advances.",
            "x-validation": "record_gacha.py validate checks identity, clocks, images, controls, coverage, logs and final cleanup"}


def load_request(directory):
    directory = Path(directory).resolve()
    request = read_json(directory / "request.json")
    require(request.get("schema") == SCHEMA, "Unsupported request schema")
    require(re.fullmatch(r"[a-f0-9]{32}", request.get("runId", "")) is not None, "Invalid run identity")
    require(Path(request.get("directory", "")).resolve() == directory, "Request directory changed")
    expected = request_settings(request.get("cards"), include_introduction=request.get("includeIntroduction"),
        width=request.get("width"), height=request.get("height"), wait_tap_hold_frames=request.get("waitTapHoldFrames"),
        max_frames=request.get("maxFrames"), timeout=request.get("timeoutSeconds"),
        load_timeout=request.get("loadTimeoutSeconds"), stall_timeout=request.get("stallTimeoutSeconds"))
    require(all(request.get(k) == v for k, v in expected.items()), "Request settings changed/unsupported")
    source = (directory / "request.cs.txt").read_bytes()
    require(hashlib.sha256(source).hexdigest() == request.get("sourceSha256"), "Retained request source hash mismatch")
    require(read_json(directory / "schema.json").get("$id") == SCHEMA, "Missing capture schema")
    return request


def execution_result(value):
    """Strict MCP envelopes, including nested ERR and nested success:false."""
    def reject(v):
        if isinstance(v, str):
            if re.search(r"(?im)^\s*ERR(?:OR)?(?:\b|:)", v):
                raise McpError(v)
            try:
                decoded = json.loads(v)
            except ValueError:
                return
            if decoded != v:
                reject(decoded)
        elif isinstance(v, dict):
            if v.get("success") is False or v.get("ok") is False or v.get("isError") or v.get("error"):
                raise McpError(json.dumps(v, ensure_ascii=False))
            for item in v.values():
                reject(item)
        elif isinstance(v, list):
            for item in v:
                reject(item)
    reject(value)
    for _ in range(12):
        if isinstance(value, str):
            try:
                value = json.loads(value)
            except ValueError as error:
                raise McpError("Missing structured capture acknowledgement") from error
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
    raise McpError("Missing structured capture acknowledgement")


def submit(client, request):
    directory = Path(request["directory"])
    require(load_request(directory) == request, "Request changed before submission")
    require(not (directory / "engine.claim").exists() and not (directory / "acknowledgement.json").exists(), "Capture was already submitted")
    response = execution_result(client.execute((directory / "request.cs.txt").read_text(encoding="utf-8")))
    require(response.get("status") == "accepted" and response.get("runId") == request["runId"]
            and Path(response.get("directory", "")).resolve() == directory.resolve(), "Engine did not accept this capture")
    atomic_json(directory / "acknowledgement.json", response, exclusive=True)
    return response


def cancel(directory, reason="Cancelled by capture owner"):
    directory = Path(directory)
    request = load_request(directory)
    require(isinstance(reason, str) and bool(reason.strip()), "Cancellation needs a reason")
    path = directory / "cancel.json"
    value = dict(schema=SCHEMA, runId=request["runId"], reason=reason)
    try:
        atomic_json(path, value, exclusive=True)
    except FileExistsError:
        require(read_json(path).get("runId") == request["runId"], "Existing cancellation identity mismatch")
    return value


def read_lines(path):
    path = Path(path)
    require(path.is_file(), f"Missing manifest: {path.name}")
    with path.open(encoding="utf-8") as stream:
        for index, line in enumerate(stream):
            require(line.endswith("\n") and bool(line.strip()), f"Truncated/empty {path.name}:{index + 1}")
            value = json.loads(line)
            require(isinstance(value, dict), f"Invalid {path.name}:{index + 1}")
            yield value


def validate_frame(row, previous, request, info, sequence):
    require(row.get("schema") == SCHEMA and row.get("runId") == request["runId"], "Frame identity/schema changed")
    require(integer(row.get("sequence"), "sequence") == sequence, "Nonconsecutive sequence")
    frame = integer(row.get("unityFrame"), "unityFrame")
    require(row.get("captureMode") == MODE, "Not a normal-camera target capture")
    for key in ("isWaiting", "isWaitingForVoice", "isPaused", "isComplete", "clockJump", "audioListenerPaused"):
        require(type(row.get(key)) is bool, f"Missing boolean readback: {key}")
    require(not row["audioListenerPaused"], "Audio listener was paused")
    require(row["isWaiting"] or not row["isWaitingForVoice"], "Voice wait without wait state")
    presentation = row.get("isWaitingForPresentation", False)
    require(type(presentation) is bool and (not presentation or (row["isWaiting"] and not row["isWaitingForVoice"])),
            "Invalid presentation completion wait")
    kind = "presentation" if presentation else "voice" if row["isWaitingForVoice"] else "tap" if row["isWaiting"] else "none"
    require(row.get("waitKind") == kind, "Wait kind disagreement")
    if kind == "tap":
        integer(row.get("waitTapElapsedFrames"), "tap elapsed")
    else:
        require(row.get("waitTapElapsedFrames") is None, "Tap hold applied outside tap wait")
    t = number(row.get("time"), "cut time")
    p = number(row.get("presentationTime"), "presentation time")
    duration = number(row.get("duration"), "duration")
    require(abs(duration - info["duration"]) <= TOLERANCE and t <= duration + TOLERANCE, "Duration/cut clock mismatch")
    require(abs(number(row.get("captureDeltaTime"), "capture delta") - 1 / FPS) <= TOLERANCE, "Capture cadence is not 30fps")
    if previous is None:
        require(t == 0 and p == 0 and row["isPaused"] and not row["isComplete"], "Missing paused frame zero at t=0")
    else:
        require(frame == previous["unityFrame"] + 1, "Duplicate/skipped player frame")
        require(not previous["isComplete"] and not row["isPaused"], "Frame after terminal or paused playback")
        require(abs(number(row.get("deltaTime"), "player delta") - 1 / FPS) <= TOLERANCE, "Player delta is not 30fps")
        pd, td = p - previous["presentationTime"], t - previous["time"]
        require(td >= -TOLERANCE and pd >= -TOLERANCE and pd <= 1 / FPS + TOLERANCE, "Backwards/discontinuous clocks")
        require(row["isComplete"] or abs(pd - 1 / FPS) <= TOLERANCE, "Presentation clock skipped/stalled")
        require(td != 0 or previous["isWaiting"] or row["isWaiting"] or row["isComplete"], "Cut clock stalled outside wait")
        require(row["clockJump"] == (td > 1 / FPS + TOLERANCE), "Missing/incorrect authored clock-jump readback")
    cut_id = integer(row.get("cutInstanceId"), "cutInstanceId")
    cuts = info["cuts"]
    require(cut_id < len(cuts), "Unknown cut instance")
    cut = cuts[cut_id]
    require(row.get("cut") == cut["assetKey"].split("/")[-1], "Wrong authored cut name")
    index = integer(row.get("resultIndex"), "resultIndex", -1, len(request["cards"]) - 1)
    require(index == cut["resultIndex"], "Cut/result identity mismatch")
    require(row.get("cardId") == (None if index < 0 else request["cards"][index]), "Wrong card at result slot")
    if previous:
        require(cut_id in (previous["cutInstanceId"], previous["cutInstanceId"] + 1), "Missing/reordered cut instance")
    else:
        require(cut_id == 0, "Initial cut missing")
    for key, value in (("width", request["width"]), ("height", request["height"]), ("depthBits", 24),
                       ("format", "R8G8B8A8_UNorm"), ("renderTargetSRGB", False), ("cameraId", info["cameraId"])):
        require(row.get(key) == value, f"Capture metadata changed: {key}")
    if previous:
        require(row.get("targetId") == previous.get("targetId"), "Render target identity changed")
    require(type(row.get("targetId")) is int and row["targetId"] != 0, "Missing target identity")
    def vector(v, length, name):
        require(isinstance(v, list) and len(v) == length, f"Missing {name}")
        for x in v:
            number(x, name, -float("inf"))
    vector(row.get("camera"), 3, "camera transform")
    vector(row.get("rotation"), 3, "camera rotation")
    vector(row.get("cameraRotation"), 4, "camera quaternion")
    require(0 < number(row.get("fieldOfView"), "fov") < 180, "Invalid camera fov")
    require(number(row.get("aspect"), "aspect") > 0, "Invalid camera aspect")
    require(isinstance(row.get("actors"), list) and row["actors"], "Missing actor readbacks")
    actor_ids = []
    for actor in row["actors"]:
        require(type(actor.get("id")) is int, "Missing actor identity")
        actor_ids.append(actor["id"])
        for key in ("root", "position", "head"):
            vector(actor.get(key), 3, f"actor {key}")
        for key in ("positionRotation", "headRotation"):
            vector(actor.get(key), 4, f"actor {key}")
        require(type(actor.get("active")) is bool and type(actor.get("activeInHierarchy")) is bool, "Missing actor active state")
        require(isinstance(actor.get("blink"), list) and len(actor["blink"]) == 2, "Missing blink readback")
        for blink in actor["blink"]:
            if blink is not None:
                number(blink, "blink", -float("inf"))
        require(isinstance(actor.get("eyes"), list), "Missing eye array observations")
        for eye in actor["eyes"]:
            require(isinstance(eye, dict) and isinstance(eye.get("source"), str), "Missing eye array source")
            for key, length in (("main", 2), ("high1", 3), ("high2", 2)):
                require(key in eye, f"Missing eye array {key}")
                values = eye[key]
                if values is not None:
                    require(isinstance(values, list) and len(values) in (0, length), f"Invalid eye array {key}")
                    for value in values:
                        vector(value, 4, key)
            if eye.get("pupil") is not None:
                number(eye["pupil"], "pupil", -float("inf"))
    require(len(set(actor_ids)) == len(actor_ids), "Duplicate actor identities")
    if previous:
        require(actor_ids == [a["id"] for a in previous["actors"]], "Actor roster changed")
    for key in ("props", "nameplate", "comment"):
        require(isinstance(row.get(key), dict), f"Missing {key} readback")
    require(isinstance(row["props"].get("roots"), list), "Missing prop roots")
    for prop in row["props"]["roots"]:
        require(type(prop.get("active")) is bool and type(prop.get("id")) is int, "Missing prop active/identity state")
        vector(prop.get("position"), 3, "prop position")
        vector(prop.get("rotation"), 4, "prop rotation")
        vector(prop.get("scale"), 3, "prop scale")
    for key in ("visible", "available"):
        require(type(row["nameplate"].get(key)) is bool, f"Missing nameplate {key}")
    if row["nameplate"].get("elapsedSeconds") is not None:
        number(row["nameplate"]["elapsedSeconds"], "nameplate clock")
    require(type(row["comment"].get("available")) is bool, "Comment availability unspecified")
    require(isinstance(row["comment"].get("observedCommands"), list), "Missing comment command observations")
    if not row["comment"]["available"]:
        require(bool(row["comment"].get("reason")), "Unavailable comment state needs a reason")
    require(isinstance(row.get("audio"), list), "Missing audio readbacks")
    for audio in row["audio"]:
        integer(audio.get("timeSamples"), "audio samples")
        integer(audio.get("frequency"), "audio frequency")
        require(type(audio.get("isPlaying")) is bool, "Missing audio state")
        for key in ("time", "volume", "pitch", "spatialBlend"):
            number(audio.get(key), f"audio {key}", -float("inf"))
        require("clip" in audio, "Missing audio clip readback")
        if audio["clip"] is not None:
            require(audio["frequency"] > 0, "Audio clip without sample frequency")
    number(row.get("audioDspTime"), "audio DSP clock")
    return row


def validate_recording(directory, *, images=True):
    directory = Path(directory).resolve()
    request = load_request(directory)
    info = read_json(directory / "recording.json")
    driver_path = directory / "driver.json"
    if driver_path.exists():
        driver = read_json(driver_path)
        require(driver.get("schema") == SCHEMA and driver.get("runId") == request["runId"]
                and driver.get("status") == "completed", "Driver failure cannot become capture success")
    require(info.get("schema") == SCHEMA and info.get("runId") == request["runId"], "Recording identity/schema mismatch")
    require(info.get("status") == "completed", f"Capture not completed: {info.get('status')}; {info.get('errors')}")
    require(info.get("audioDrainCompleted") is True, "Native completion audio was not drained before cleanup")
    number(info.get("audioDrainSeconds"), "audio drain seconds")
    require(info.get("scope") == "local-preview-sequence" and info.get("officialParity") is False, "Invalid scope/parity claim")
    require(info.get("captureMode") == MODE and info.get("includesScreenSpaceOverlay") is False
            and info.get("audioWaveformCaptured") is False, "Unsupported capture/layer/audio claim")
    for key in ("cards", "includeIntroduction", "width", "height", "fps", "waitTapHoldFrames", "sourceSha256", "templateSha256"):
        require(info.get(key) == request[key], f"Recording/request mismatch: {key}")
    require(info.get("errors") == [] and isinstance(info.get("warnings"), list), "Failure or warnings missing from terminal manifest")
    require(info.get("terminalComplete") is True, "Native terminal state absent")
    cleanup = info.get("cleanup")
    require(isinstance(cleanup, dict), "Missing final cleanup state")
    for key in CLEANUP_FLAGS:
        require(cleanup.get(key) is True, f"Cleanup unconfirmed: {key}")
    require(cleanup.get("errors") == [], "Cleanup errors")
    require(cleanup.get("context") in ("editor-update", "editor-update-error"), "Completion inside render/lifecycle interruption")
    for key in ("captureDeltaTime", "timeScale", "runInBackground"):
        require(key in info.get("savedSettings", {}) and key in info.get("finalSettings", {}), f"Missing setting readback: {key}")
        require(info["savedSettings"][key] == info["finalSettings"][key], f"Setting not restored: {key}")
    require(info.get("finalSettings", {}).get("editorPaused") is False, "Capture unexpectedly paused editor")
    require(info.get("finalSettings", {}).get("playing") is True, "Capture unexpectedly left Play")
    for key, expected in (("format", "R8G8B8A8_UNorm"), ("depthBits", 24), ("renderTargetSRGB", False)):
        require(info.get(key) == expected, f"Terminal target metadata mismatch: {key}")
    require(isinstance(info.get("cuts"), list) and info["cuts"], "Missing authored cut schema")
    require([c.get("cutInstanceId") for c in info["cuts"]] == list(range(len(info["cuts"]))), "Invalid cut catalog")
    require(number(info.get("duration"), "duration") > 0, "Invalid duration")
    require(type(info.get("cameraId")) is int and info["cameraId"] != 0, "Missing camera identity")
    require([r.get("cardId") for r in info.get("resolvedResults", [])] == request["cards"], "Resolved slots differ from request")
    controls = {}
    for command in read_lines(directory / "commands.jsonl"):
        require(command.get("schema") == SCHEMA and command.get("runId") == request["runId"], "Command identity mismatch")
        if command.get("kind") == "control":
            require(command.get("context") == "editor-update", "Control ran inside rendering")
            after = integer(command.get("afterSequence"), "control source sequence")
            require(after not in controls, "Multiple controls for one render")
            require(command.get("command") in ("resume-after-frame-zero", "continue-tap"), "Unsupported playback control")
            controls[after] = command
    require(controls.get(0, {}).get("command") == "resume-after-frame-zero", "Missing frame-zero resume")
    log_warnings = []
    for log in read_lines(directory / "console.jsonl"):
        require(log.get("schema") == SCHEMA and log.get("runId") == request["runId"], "Console identity mismatch")
        require(log.get("type") == "Warning", f"Unity error in console: {log.get('message')}")
        log_warnings.append(log.get("message"))
    require(all(w in info["warnings"] for w in log_warnings), "Console warnings omitted from terminal manifest")
    previous, count, seen_cuts, seen_results, used_controls = None, 0, set(), set(), set()
    jumps, voice_frames, tap_frames, presentation_frames = [], 0, 0, 0
    for sequence, row in enumerate(read_lines(directory / "frames.jsonl")):
        validate_frame(row, previous, request, info, sequence)
        require(row.get("image") == f"frame_{sequence:06d}.png", "Invalid image name/path")
        require(re.fullmatch(r"[a-f0-9]{64}", row.get("imageSha256", "")) is not None, "Missing image digest")
        if images:
            from PIL import Image
            path = directory / row["image"]
            require(path.is_file() and not path.is_symlink(), "Image absent or symlinked")
            data = path.read_bytes()
            require(len(data) == row.get("imageBytes") and hashlib.sha256(data).hexdigest() == row["imageSha256"], "PNG digest/length mismatch")
            with Image.open(path) as image:
                require(image.format == "PNG" and image.size == (request["width"], request["height"]), "PNG dimensions/format mismatch")
                image.verify()
        control = controls.get(sequence)
        if control:
            used_controls.add(sequence)
            require(row["unityFrame"] <= control.get("unityFrame", -1) <= row["unityFrame"] + 1, "Control missed next player frame")
            if sequence != 0:
                require(control["command"] == "continue-tap" and row["waitKind"] == "tap"
                        and control.get("isWaitingForVoice") is False and not control.get("isWaitingForPresentation", False), "Continue forced on voice/non-tap wait")
                require(control.get("cutInstanceId") == row["cutInstanceId"] and control.get("time") == row["time"], "Tap identity mismatch")
                require(row["waitTapElapsedFrames"] == request["waitTapHoldFrames"], "Incorrect capture-only tap hold")
        previous_control = controls.get(sequence - 1)
        if previous and previous["isWaiting"] and row["isWaiting"] and previous_control is None:
            require(abs(row["time"] - previous["time"]) <= TOLERANCE, "Cut clock advanced during ongoing wait")
        if previous and previous["waitKind"] == "tap" and previous_control is None:
            require(row["waitKind"] == "tap" and row["cutInstanceId"] == previous["cutInstanceId"], "Tap ended without recorded Continue")
            require(row["waitTapElapsedFrames"] == previous["waitTapElapsedFrames"] + 1, "Tap counter discontinuity")
        if row["waitKind"] == "tap" and (previous is None or previous["waitKind"] != "tap" or previous_control is not None):
            require(row["waitTapElapsedFrames"] == 0, "Tap wait did not start at zero")
        seen_cuts.add(row["cutInstanceId"])
        if row["resultIndex"] >= 0:
            seen_results.add(row["resultIndex"])
        if row["clockJump"]:
            jumps.append(sequence)
        voice_frames += row["waitKind"] == "voice"
        tap_frames += row["waitKind"] == "tap"
        presentation_frames += row["waitKind"] == "presentation"
        previous = row; count += 1
    require(count >= 2 and count == info.get("frames") and count <= request["maxFrames"], "Frame count mismatch")
    require(previous["isComplete"] and abs(previous["time"] - info["duration"]) <= TOLERANCE, "Missing terminal frame")
    integer(info.get("firstUnityFrame"), "firstUnityFrame")
    require(info.get("lastFrame") == previous and previous["unityFrame"] == info.get("lastUnityFrame")
            and info.get("firstUnityFrame") + count - 1 == previous["unityFrame"], "Terminal/cadence manifest mismatch")
    require(seen_cuts == set(range(len(info["cuts"]))) and seen_results == set(range(len(request["cards"]))), "Incomplete cut/result coverage")
    require(sorted(seen_cuts) == info.get("observedCutInstances") and sorted(seen_results) == info.get("observedResults"), "Coverage summary mismatch")
    require(used_controls == set(controls), "Control has no matching rendered frame")
    if images:
        require(len(list(directory.glob("frame_*.png"))) == count, "Unmanifested PNGs")
    require(not (directory / "cancel.json").exists(), "Cancellation requested; never validate as success")
    return dict(schema=SCHEMA, runId=request["runId"], valid=True, scope="local-preview-sequence", officialParity=False,
                frames=count, imagesChecked=images, voiceWaitFrames=voice_frames, tapWaitFrames=tap_frames,
                presentationWaitFrames=presentation_frames,
                clockJumpSequences=jumps, cleanupConfirmed=True, warningCount=len(info["warnings"]))


def wait_terminal(directory, timeout, *, clock=time.monotonic, sleep=time.sleep):
    request = load_request(directory)
    require(number(timeout, "wait timeout") > 0, "Wait timeout must be positive")
    deadline = clock() + timeout
    while clock() < deadline:
        path = Path(directory) / "recording.json"
        if path.exists():
            value = read_json(path)
            require(value.get("schema") == SCHEMA and value.get("runId") == request["runId"], "Terminal identity mismatch")
            if value.get("status") in TERMINAL:
                return value
        sleep(min(.1, max(0, deadline - clock())))
    raise TimeoutError("No engine terminal cleanup acknowledgement before deadline")


def abort(directory, error, *, cleanup_timeout=15, clock=time.monotonic, sleep=time.sleep):
    """Never fabricates recording.json/cleanup success when Unity is dead or unavailable."""
    request = load_request(directory)
    cancelled, cleanup, cleanup_error = False, None, None
    try:
        cancel(directory, str(error) or type(error).__name__)
        cancelled = True
        terminal = wait_terminal(directory, cleanup_timeout, clock=clock, sleep=sleep)
        cleanup = terminal.get("cleanup")
    except (Exception, KeyboardInterrupt) as failure:
        cleanup_error = str(failure)
    result = dict(schema=SCHEMA, runId=request["runId"], status="failed", error=str(error),
                  cancelRequested=cancelled, cleanupConfirmed=isinstance(cleanup, dict) and cleanup.get("confirmed") is True,
                  cleanup=cleanup, cleanupError=cleanup_error, officialParity=False)
    atomic_json(Path(directory) / "driver.json", result)
    return result


def record(outdir, cards, *, client_factory=UnityMcp, cleanup_timeout=15, clock=time.monotonic, sleep=time.sleep, **settings):
    request = prepare(outdir, cards, **settings)
    directory = Path(request["directory"])
    try:
        # Only this explicit entry point contacts Unity. Offline prepare is safe for handoff.
        client = client_factory(timeout=min(60, request["timeoutSeconds"]))
        submit(client, request)
        wait_terminal(directory, request["timeoutSeconds"] + 5, clock=clock, sleep=sleep)
        result = validate_and_write(directory)
        atomic_json(directory / "driver.json", dict(schema=SCHEMA, runId=request["runId"], status="completed", cleanupConfirmed=True))
        return result
    except (Exception, KeyboardInterrupt) as error:
        abort(directory, error, cleanup_timeout=cleanup_timeout, clock=clock, sleep=sleep)
        raise


def validate_and_write(directory, *, images=True):
    directory = Path(directory)
    try:
        result = validate_recording(directory, images=images)
    except Exception as error:
        # Do not leave a stale valid:true report behind after a failed revalidation.
        if directory.is_dir():
            atomic_json(directory / "validation.json", dict(schema=SCHEMA, valid=False,
                scope="local-preview-sequence", officialParity=False, error=str(error)))
        raise
    atomic_json(directory / "validation.json", result)
    return result


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    subs = parser.add_subparsers(dest="command", required=True)
    for name in ("prepare", "record"):
        sub = subs.add_parser(name, help="Prepare offline only" if name == "prepare" else "Record through the existing Unity bridge")
        sub.add_argument("--outdir", required=True)
        sub.add_argument("--cards", nargs="+", type=int, required=True, help="Exactly 1 or 10 explicit card IDs; duplicates allowed")
        sub.add_argument("--include-introduction", action=argparse.BooleanOptionalAction, default=True)
        sub.add_argument("--width", type=int, default=960)
        sub.add_argument("--height", type=int, default=540)
        sub.add_argument("--wait-tap-hold-frames", type=int, default=6, help="Capture interaction setting, not authored wait timing")
        sub.add_argument("--max-frames", type=int, default=18000)
        sub.add_argument("--timeout", type=float, default=900)
        sub.add_argument("--load-timeout", type=float, default=180)
        sub.add_argument("--stall-timeout", type=float, default=30)
    sub = subs.add_parser("validate", help="Offline cross-file validation; no Unity calls")
    sub.add_argument("directory")
    sub.add_argument("--metadata-only", action="store_true", help="Skip PNG checks; does not validate image evidence")
    sub = subs.add_parser("cancel", help="Write an owner-scoped cancellation file; no Unity call")
    sub.add_argument("directory")
    sub.add_argument("--reason", default="Cancelled by capture owner")
    sub = subs.add_parser("wait", help="Wait on filesystem only; timeout requests cleanup")
    sub.add_argument("directory")
    sub.add_argument("--timeout", type=float, default=900)
    args = vars(parser.parse_args(argv))
    command = args.pop("command")
    if command in ("prepare", "record"):
        result = (prepare if command == "prepare" else record)(**args)
    elif command == "cancel":
        result = cancel(**args)
    elif command == "validate":
        result = validate_and_write(args["directory"], images=not args["metadata_only"])
    else:
        try:
            wait_terminal(**args)
            result = validate_and_write(args["directory"])
        except (Exception, KeyboardInterrupt) as error:
            abort(args["directory"], error)
            raise
    print(json.dumps(result, ensure_ascii=False, indent=2))
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except (Exception, KeyboardInterrupt) as error:
        print(f"Capture failed: {error}", file=sys.stderr)
        sys.exit(1)
