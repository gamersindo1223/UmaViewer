"""Validate recorded intervals and compare frames without certifying partial coverage as full parity."""

import argparse
import hashlib
import json
import math
from pathlib import Path

import numpy as np
from PIL import Image


FRAME_SCHEMA = "umaviewer-live-frame/v1"
RECORDING_SCHEMA = "umaviewer-live-recording/v1"
CLOCK_TOLERANCE = 0.0001
STEP_TOLERANCE = 0.001


def integer(value, minimum=0):
    return type(value) is int and value >= minimum


def finite(value):
    try:
        return type(value) in (int, float) and math.isfinite(value)
    except OverflowError:
        return False


def text(value):
    return isinstance(value, str) and bool(value.strip())


def strings(value):
    return isinstance(value, list) and all(text(item) for item in value)


def vector(value, components):
    return isinstance(value, dict) and all(finite(value.get(key)) for key in components)


RECORDING_FIELDS = {
    "schema": lambda v: v == RECORDING_SCHEMA,
    "status": lambda v: v in ("recording", "completed", "failed", "cancelled"),
    "scope": lambda v: v in ("interval", "full_live"),
    "firstFrame": integer,
    "requestedFrameCount": lambda v: integer(v, 1),
    "completedFrameCount": integer,
    "fps": lambda v: integer(v, 1),
    "width": lambda v: integer(v, 1),
    "height": lambda v: integer(v, 1),
    "musicId": lambda v: integer(v, 1),
    "stage": text,
    "totalTime": lambda v: finite(v) and v > 0,
}
FRAME_FIELDS = {
    "schema": lambda v: v == FRAME_SCHEMA,
    "sequence": integer,
    "unityFrame": integer,
    "time": lambda v: finite(v) and v >= 0,
    "timelineTime": lambda v: finite(v) and v >= 0,
    "image": text,
    "width": lambda v: integer(v, 1),
    "height": lambda v: integer(v, 1),
    "musicId": lambda v: integer(v, 1),
    "stage": text,
    "scene": text,
    "camera": text,
    "cameraPosition": lambda v: vector(v, "xyz"),
    "cameraRotation": lambda v: vector(v, "xyzw"),
    "fieldOfView": lambda v: finite(v) and 0 < v < 180,
    "colorSpace": lambda v: v in ("Gamma", "Linear"),
    "hdr": lambda v: type(v) is bool,
    "captureMode": text,
    "sourceFormat": text,
    "readbackEncoding": lambda v: v in ("sRGB", "Gamma"),
    "includesHud": lambda v: type(v) is bool,
    "includesLyrics": lambda v: type(v) is bool,
    "includesFade": lambda v: type(v) is bool,
    "characterNames": lambda v: strings(v) and bool(v),
    "characterPositions": lambda v: isinstance(v, list) and all(vector(p, "xyz") for p in v),
    "validationErrors": strings,
}
PAIR_FIELDS = ("schema", "musicId", "stage", "width", "height", "colorSpace", "characterNames",
               "includesHud", "includesLyrics", "includesFade", "hdr", "captureMode",
               "sourceFormat", "readbackEncoding")


def field_errors(value, fields, label):
    if not isinstance(value, dict):
        return [f"{label}: expected an object"]
    return [f"{label}.{key}: missing or invalid" for key, valid in fields.items()
            if key not in value or not valid(value[key])]


def load_recording(manifest):
    path = Path(manifest).parent / "recording.json"
    try:
        recording = json.loads(path.read_text(encoding="utf-8-sig"))
    except (OSError, UnicodeError, ValueError) as error:
        return None, [f"Invalid or missing recording.json: {error}"]
    issues = field_errors(recording, RECORDING_FIELDS, "recording")
    if isinstance(recording, dict) and recording.get("scope") == "full_live":
        if not integer(recording.get("terminalFrame")):
            issues.append("recording.terminalFrame: required integer for full_live")
    if issues:
        return None, issues
    if recording["status"] != "completed":
        issues.append(f"Recording is not completed: {recording['status']}")
    if recording["completedFrameCount"] != recording["requestedFrameCount"]:
        issues.append("Recording completedFrameCount differs from requestedFrameCount")
    first = recording["firstFrame"]
    last = first + recording["requestedFrameCount"] - 1
    fps = recording["fps"]
    if last / fps > recording["totalTime"] + CLOCK_TOLERANCE:
        issues.append("Requested interval extends beyond totalTime")
    if recording["scope"] == "full_live":
        terminal = recording["terminalFrame"]
        if first != 0 or last != terminal:
            issues.append("full_live must cover frame 0 through terminalFrame inclusive")
        # terminalFrame is explicit provenance, not inferred from a possibly truncated manifest.
        if not terminal / fps <= recording["totalTime"] < (terminal + 1) / fps:
            issues.append("terminalFrame does not identify the last frame at totalTime")
    return recording, issues


def image_path(manifest, row):
    relative = Path(row["image"])
    if relative.is_absolute() or ".." in relative.parts or relative.suffix.lower() != ".png":
        raise ValueError("image must be a relative PNG path inside the recording directory")
    return Path(manifest).parent / relative


def load_capture(manifest):
    recording, issues = load_recording(manifest)
    try:
        lines = Path(manifest).read_text(encoding="utf-8-sig").splitlines()
    except (OSError, UnicodeError) as error:
        return [], recording, issues + [f"Cannot read manifest: {error}"]
    rows, seen_images = [], set()
    previous = None
    for line_number, line in enumerate(lines, 1):
        if not line.strip():
            continue
        try:
            row = json.loads(line)
        except ValueError as error:
            issues.append(f"Invalid JSON at line {line_number}: {error}")
            continue
        if not isinstance(row, dict):
            issues.append(f"Frame at line {line_number} is not an object")
            continue
        rows.append(row)
        errors = field_errors(row, FRAME_FIELDS, f"frame[{line_number}]")
        if errors:
            issues.extend(errors)
            continue
        index = row["sequence"]
        if index != len(rows) - 1:
            issues.append(f"Sequence gap or duplicate at {index}; sequence must start at zero")
        if previous is not None:
            if row["unityFrame"] != previous["unityFrame"] + 1:
                issues.append(f"Render-frame gap before {index}")
            if row["time"] <= previous["time"]:
                issues.append(f"Non-increasing time at {index}")
        if abs(row["time"] - row["timelineTime"]) > CLOCK_TOLERANCE:
            issues.append(f"Clock mismatch at {index}")
        if row["validationErrors"]:
            issues.append(f"Invalid source frame {index}: {row['validationErrors']}")
        if len(row["characterNames"]) != len(row["characterPositions"]):
            issues.append(f"Character provenance count mismatch at {index}")
        if recording is not None:
            fps = recording["fps"]
            tolerance = min(STEP_TOLERANCE, 0.25 / fps)
            expected_time = (recording["firstFrame"] + index) / fps
            if abs(row["time"] - expected_time) > tolerance:
                issues.append(f"Expected frame time {expected_time} at {index}, got {row['time']}")
            if previous is not None and abs(row["time"] - previous["time"] - 1 / fps) > tolerance:
                issues.append(f"Capture cadence mismatch at {index}")
            for key in ("musicId", "stage", "width", "height"):
                if row[key] != recording[key]:
                    issues.append(f"Frame {index} disagrees with recording.{key}")
        try:
            path = image_path(manifest, row)
            if path in seen_images:
                issues.append(f"Reused image path at {index}")
            seen_images.add(path)
            with Image.open(path) as image:
                if image.format != "PNG" or image.mode not in ("RGB", "RGBA"):
                    issues.append(f"Expected an RGB/RGBA PNG at {index}")
                if image.size != (row["width"], row["height"]):
                    issues.append(f"PNG dimensions disagree with manifest at {index}")
                image.verify()
        except (OSError, ValueError, SyntaxError) as error:
            issues.append(f"Invalid or missing image at {index}: {error}")
        previous = row
    if not rows:
        issues.append("Empty manifest")
    if recording is not None:
        for key in ("requestedFrameCount", "completedFrameCount"):
            if len(rows) != recording[key]:
                issues.append(f"Manifest frame count {len(rows)} differs from recording.{key}={recording[key]}")
    return rows, recording, issues


def load_sequence(manifest):
    """Backward-compatible pair return; a missing recording.json is an issue, not an exception."""
    rows, _, issues = load_capture(manifest)
    return rows, issues


def check_pair(reference, candidate, tolerance):
    issues = field_errors(reference, FRAME_FIELDS, "reference") + field_errors(candidate, FRAME_FIELDS, "candidate")
    if issues:
        return issues
    if not finite(tolerance) or tolerance < 0 or abs(reference["time"] - candidate["time"]) > tolerance:
        issues.append("time")
    # Keep captureMode/sourceFormat strict. Equal final encoding alone is not an audited mode conversion.
    issues.extend(key for key in PAIR_FIELDS if reference[key] != candidate[key])
    return issues


def metrics(a, b, mask=None):
    if a.shape != b.shape:
        raise ValueError("Image dimensions differ; automatic resizing is not allowed")
    if mask is None:
        mask = np.ones(a.shape[:2], dtype=bool)
    if mask.shape != a.shape[:2] or not mask.any():
        raise ValueError("Comparison mask must match the image and include pixels")
    delta = a.astype(np.float32) - b.astype(np.float32)
    absolute = np.abs(delta[mask])
    luma = np.array([0.2126, 0.7152, 0.0722], dtype=np.float32)
    la, lb = a.astype(np.float32) @ luma, b.astype(np.float32) @ luma
    def sharpness(image):
        lap = 4 * image[1:-1, 1:-1] - image[:-2, 1:-1] - image[2:, 1:-1] - image[1:-1, :-2] - image[1:-1, 2:]
        inner = mask[1:-1, 1:-1] & mask[:-2, 1:-1] & mask[2:, 1:-1] & mask[1:-1, :-2] & mask[1:-1, 2:]
        return float(np.mean(np.abs(lap[inner]))) if inner.any() else None
    return {
        "maeRgb": float(absolute.mean()), "p99AbsoluteError": float(np.percentile(absolute, 99)),
        "maxAbsoluteError": float(absolute.max()),
        "differentPixels": int(np.count_nonzero(np.any(delta != 0, axis=2) & mask)),
        "pixelsCompared": int(mask.sum()), "referenceLuma": float(la[mask].mean()),
        "candidateLuma": float(lb[mask].mean()), "referenceSharpness": sharpness(la),
        "candidateSharpness": sharpness(lb),
    }


def compare(reference_path, candidate_path, time_tolerance=0.001, mask_path=None):
    refs, ref_recording, ref_issues = load_capture(reference_path)
    ports, port_recording, port_issues = load_capture(candidate_path)
    comparison_issues = []
    report = {"referenceManifest": str(reference_path), "candidateManifest": str(candidate_path),
              "referenceRecording": ref_recording, "candidateRecording": port_recording,
              "referenceIssues": ref_issues, "candidateIssues": port_issues,
              "comparisonIssues": comparison_issues,
              "referenceFrames": len(refs), "candidateFrames": len(ports), "pairs": [],
              "missingCandidateFrames": [], "unmatchedCandidateFrames": [],
              "requestedIntervalExactMatch": False, "fullScopeExactMatch": False, "completeExactMatch": False}
    valid_tolerance = finite(time_tolerance) and time_tolerance >= 0
    if not valid_tolerance:
        comparison_issues.append("time_tolerance must be finite and nonnegative")
    if ref_recording is not None and port_recording is not None:
        for key in ("scope", "firstFrame", "requestedFrameCount", "fps", "musicId", "stage", "width", "height", "terminalFrame"):
            if ref_recording.get(key) != port_recording.get(key):
                comparison_issues.append(f"Recording mismatch: {key}")
        if abs(ref_recording["totalTime"] - port_recording["totalTime"]) > CLOCK_TOLERANCE:
            comparison_issues.append("Recording mismatch: totalTime")
    mask = None
    if mask_path is not None:
        path = Path(mask_path)
        try:
            with Image.open(path) as image:
                mask = np.asarray(image.convert("L")) != 0
            report["mask"] = {"path": str(path), "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
                              "diagnosticOnly": True}
        except (OSError, ValueError) as error:
            comparison_issues.append(f"Invalid mask: {error}")
    cursor, used = 0, set()
    usable_ports = [(i, row) for i, row in enumerate(ports)
                    if integer(row.get("sequence")) and finite(row.get("time"))]
    for ref in refs:
        if not integer(ref.get("sequence")) or not finite(ref.get("time")):
            continue
        while cursor + 1 < len(usable_ports) and usable_ports[cursor + 1][1]["time"] <= ref["time"]:
            cursor += 1
        options = [usable_ports[i] for i in (cursor, cursor + 1)
                   if i < len(usable_ports) and usable_ports[i][0] not in used]
        if not options or not valid_tolerance:
            report["missingCandidateFrames"].append(ref["sequence"])
            continue
        index, port = min(options, key=lambda item: abs(item[1]["time"] - ref["time"]))
        if abs(port["time"] - ref["time"]) > time_tolerance:
            report["missingCandidateFrames"].append(ref["sequence"])
            continue
        used.add(index)
        mismatch = check_pair(ref, port, time_tolerance)
        pair = {"referenceSequence": ref["sequence"], "candidateSequence": port["sequence"],
                "referenceTime": ref["time"], "candidateTime": port["time"], "incompatible": mismatch}
        if not mismatch:
            try:
                with Image.open(image_path(reference_path, ref)) as image:
                    a = np.asarray(image.convert("RGBA"))
                with Image.open(image_path(candidate_path, port)) as image:
                    b = np.asarray(image.convert("RGBA"))
                pair["metrics"] = metrics(a[:, :, :3], b[:, :, :3], mask)
                alpha_changed = a[:, :, 3] != b[:, :, 3]
                pair["metrics"]["differentAlphaPixels"] = int(np.count_nonzero(
                    alpha_changed if mask is None else alpha_changed & mask))
            except (OSError, ValueError, SyntaxError) as error:
                mismatch.append(f"Image comparison failed: {error}")
        report["pairs"].append(pair)
    report["unmatchedCandidateFrames"] = [row.get("sequence", i) for i, row in enumerate(ports) if i not in used]
    valid = not any((ref_issues, port_issues, comparison_issues,
                     report["missingCandidateFrames"], report["unmatchedCandidateFrames"]))
    exact = bool(refs) and len(report["pairs"]) == len(refs) == len(ports) and all(
        not pair["incompatible"] and pair["metrics"]["differentPixels"] == 0
        and pair["metrics"]["differentAlphaPixels"] == 0 for pair in report["pairs"])
    report["requestedIntervalExactMatch"] = valid and exact and mask_path is None
    report["fullScopeExactMatch"] = (report["requestedIntervalExactMatch"]
        and ref_recording["scope"] == "full_live" and port_recording["scope"] == "full_live")
    report["completeExactMatch"] = report["fullScopeExactMatch"]
    return report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("reference")
    parser.add_argument("candidate")
    parser.add_argument("--output", required=True)
    parser.add_argument("--time-tolerance", type=float, default=0.001)
    parser.add_argument("--mask", help="Diagnostic-only pixel mask; masked comparisons cannot certify interval/full parity")
    args = parser.parse_args()
    report = compare(args.reference, args.candidate, args.time_tolerance, args.mask)
    Path(args.output).write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(json.dumps({key: value for key, value in report.items() if key != "pairs"}, indent=2))


if __name__ == "__main__":
    main()
