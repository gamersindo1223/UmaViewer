"""Take a non-atomic official-game screenshot for diagnostics only.

A fresh pinned Director clock sample immediately precedes the screenshot request and
another immediately follows it. These are NOT the swapchain frame's timestamp and do
not prove even an error bound on that frame. No playback/full-live certificate or
reference manifest is produced. Missed targets, timeouts, stationary/backwards clocks
and lost/changed Director pointers fail without publishing capture files.

Usage:
    python tools/fidelity/game_shot.py probe
    python tools/fidelity/game_shot.py shoot 56.338 D:/captures/new.png --diagnostic
"""

import argparse
import json
import struct
import sys
import tempfile
import time
from pathlib import Path

from game_bridge import GameBridge, GameBridgeError
from live_seek import MAX_PIXELS, number, output_path, publish, remaining

DIRECTOR = "Gallop.Live.Director"
POLL_INTERVAL = 0.001


def pointer(value):
    """The native bridge prints pointers as hex strings, but ret_i is an integer."""
    if type(value) is int:
        result = value
    elif isinstance(value, str) and value and value == value.strip():
        text = value[2:] if value.lower().startswith("0x") else value
        if not text or any(char not in "0123456789abcdefABCDEF" for char in text):
            raise GameBridgeError("Invalid Director pointer; automatic fallback is forbidden")
        result = int(text, 16)
    else:
        raise GameBridgeError("Invalid Director pointer")
    if not 0 < result < 2**64:
        raise GameBridgeError("Null or out-of-range Director pointer")
    return f"{result:X}"


def request(bridge, command, deadline, clock, **arguments):
    saved_timeout = bridge.timeout
    bridge.timeout = min(number(saved_timeout, "bridge timeout", positive=True), remaining(deadline, clock))
    try:
        result = bridge.request(command, **arguments)
    finally:
        bridge.timeout = saved_timeout
    remaining(deadline, clock)
    if not isinstance(result, dict) or result.get("ok") is not True or result.get("error"):
        raise GameBridgeError(json.dumps(result, ensure_ascii=False))
    return result


def invoke(bridge, method, instance, deadline, clock, ret=""):
    # _autodump/main.cpp HandleIl2cppInvoke: instance:"static" selects the static
    # ABI. A numeric/static:true field does NOT do this. Never pass "auto" or "".
    result = request(bridge, "il2cpp_invoke", deadline, clock, **{
        "class": DIRECTOR, "method": method, "instance": instance, "params": 0, "ret": ret})
    if result.get("method") != method or type(result.get("params")) is not int or result["params"] != 0:
        raise GameBridgeError("Native bridge resolved the wrong or unknown method signature")
    if instance != "static" and pointer(result.get("instance")) != instance:
        raise GameBridgeError("Native bridge invoked a different Director; refusing to rebind")
    return result


def missing_method(error, method):
    # Only this exact inspected bridge error proves an accessor absent. A timeout,
    # null result, fault or uncompiled entry must NEVER trigger a heap fallback.
    try:
        response = json.loads(str(error))
    except (ValueError, TypeError):
        return False
    return (isinstance(response, dict) and response.get("ok") is False
            and response.get("error") == "method not found" and response.get("method") == method)


def unique_director(bridge, deadline, clock):
    result = request(bridge, "il2cpp_find", deadline, clock, **{"class": DIRECTOR, "limit": 512})
    objects = result.get("objects")
    if (not isinstance(objects, list) or len(objects) != 1 or result.get("count") != 1
            or not isinstance(objects[0], dict) or objects[0].get("type") != DIRECTOR):
        raise GameBridgeError("No unambiguous Director: refusing to choose a historical/best clock")
    return pointer(objects[0].get("ptr"))


class DirectorClock:
    """Pin the singleton, falling back only when both accessor spellings are absent."""

    def __init__(self, bridge, deadline, clock):
        self.bridge, self.deadline, self.clock = bridge, deadline, clock
        self.accessor = None
        # dump.cs Director TypeDefIndex 28097: get_Instance RVA 0x4D404F0.
        # Lowercase is a compatibility spelling, not the native build's accessor.
        for method in ("get_Instance", "get_instance"):
            try:
                result = invoke(bridge, method, "static", deadline, clock)
            except GameBridgeError as error:
                if not missing_method(error, method):
                    raise
            else:
                self.ptr = pointer(result.get("ret_i"))
                self.accessor = method
                break
        if self.accessor is None:
            self.ptr = unique_director(bridge, deadline, clock)
        # dump.cs: get_LiveTotalTime RVA 0x4D40850; do not invent a duration cap.
        self.total = self.read_float("get_LiveTotalTime", positive=True)

    def read_float(self, method, positive=False):
        result = invoke(self.bridge, method, self.ptr, self.deadline, self.clock, ret="float")
        try:
            return number(result.get("ret_f"), method, positive=positive)
        except ValueError as error:
            raise GameBridgeError(f"Invalid native clock: {error}") from error

    def assert_current(self):
        if self.accessor is None:
            current = unique_director(self.bridge, self.deadline, self.clock)
        else:
            result = invoke(self.bridge, self.accessor, "static", self.deadline, self.clock)
            current = pointer(result.get("ret_i"))
        if current != self.ptr:
            raise GameBridgeError("Authoritative Director changed; pinned pointer cannot be replaced")

    def read_time(self):
        # dump.cs: get_LiveCurrentTime RVA 0x869EF0, returns float (not ret_i).
        value = self.read_float("get_LiveCurrentTime")
        if value >= self.total:
            raise GameBridgeError("Director clock reached/passed the authored live end")
        return value

    def sample(self):
        self.assert_current()
        return self.read_time()


def diagnostic_metadata():
    return {"diagnosticOnly": True, "atomic": False, "verified": False,
            "fullLiveCertificate": False, "capturedTime": None,
            "pairing": "unverified diagnostic-only: clock samples are not an atomic swapchain timestamp or error bound"}


def probe(bridge, timeout=30, clock=None):
    timeout = number(timeout, "timeout", positive=True)
    clock = clock or time.monotonic
    pinned = DirectorClock(bridge, clock() + timeout, clock)
    sampled = pinned.sample()
    return {"ok": True, **diagnostic_metadata(), "director": pinned.ptr,
            "authority": pinned.accessor or "unique heap candidate (no singleton accessor)",
            "clock_sample": sampled, "totalTime": pinned.total}


def shoot(bridge, path, target, window=1.5, tolerance=0.004, diagnostic=False, clock=None, sleep=None):
    if not diagnostic:
        raise ValueError("explicit diagnostic=True / --diagnostic is required; screenshot pairing is unverified")
    target = number(target, "target")
    window = number(window, "window", positive=True)
    tolerance = number(tolerance, "tolerance")
    destination = output_path(path)
    raw_destination = destination.with_suffix(".raw")
    if raw_destination.exists() or raw_destination.is_symlink():
        raise FileExistsError(f"refusing to overwrite {raw_destination}")
    clock, sleep = clock or time.monotonic, sleep or time.sleep
    # Load image support and prepare private output paths BEFORE timing the shot.
    from PIL import Image
    with tempfile.TemporaryDirectory(prefix=".game-diagnostic-", dir=destination.parent) as directory:
        raw_path, png_path = Path(directory) / "frame.raw", Path(directory) / "frame.png"
        deadline = clock() + window
        pinned = DirectorClock(bridge, deadline, clock)
        if target >= pinned.total or tolerance >= pinned.total:
            raise ValueError("target/tolerance must be within the authored live duration")
        last = None
        advanced = False
        while True:
            current = pinned.sample()
            if last is not None:
                if current < last:
                    raise GameBridgeError("Pinned Director clock moved backwards")
                advanced = advanced or current > last
            last = current
            if current - target > tolerance:
                raise GameBridgeError("Target already missed; no screenshot requested")
            if advanced and abs(current - target) <= tolerance:
                # Re-sample, never reuse even the most recent eligible poll as a
                # historical 'best'. No discovery/conversion request may intervene
                # between this getter and screenshot, or screenshot and next getter.
                before = pinned.sample()
                if before < current:
                    raise GameBridgeError("Pinned Director clock moved backwards before capture")
                if abs(before - target) > tolerance:
                    raise GameBridgeError("Target missed before screenshot; no screenshot requested")
                request(bridge, "screenshot", deadline, clock, path=raw_path.as_posix())
                after = pinned.read_time()
                pinned.assert_current()
                if after <= before:
                    raise GameBridgeError("Frozen or backwards screenshot clock; capture discarded")
                if abs(after - target) > tolerance:
                    raise GameBridgeError("Screenshot clock left the requested window; capture discarded")
                if pinned.read_float("get_LiveTotalTime", positive=True) != pinned.total:
                    raise GameBridgeError("Authored duration changed during capture; capture discarded")
                break
            sleep(min(POLL_INTERVAL, remaining(deadline, clock)))

        # The strict bridge's screenshot() converts before returning. Use its raw
        # request instead so conversion does not separate screenshot from readback.
        with raw_path.open("rb") as raw_file:
            header = raw_file.read(8)
            if len(header) != 8:
                raise GameBridgeError("Incomplete raw capture header")
            width, height = struct.unpack("<ii", header)
            if width <= 0 or height <= 0 or width * height > MAX_PIXELS:
                raise GameBridgeError("Invalid/oversized raw capture dimensions")
            expected_size = 8 + width * height * 4
            if raw_path.stat().st_size != expected_size:
                raise GameBridgeError("Incomplete or invalid raw capture payload")
            pixels = raw_file.read(expected_size - 8)
        image = Image.frombytes("RGBA", (width, height), pixels, "raw", "BGRA").convert("RGB")
        image.save(png_path, format="PNG")
        remaining(deadline, clock)
        publish(raw_path, raw_destination)
        try:
            publish(png_path, destination)
        except BaseException:
            raw_destination.unlink()  # Only the raw file this invocation created.
            raise
    return {"ok": True, **diagnostic_metadata(), "target": target, "tolerance": tolerance,
            "clock_before": before, "clock_after": after, "residual_before": before - target,
            "residual_after": after - target, "director": pinned.ptr,
            "authority": pinned.accessor or "unique heap candidate (no singleton accessor)",
            "width": width, "height": height, "image": str(destination), "raw": str(raw_destination)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    commands.add_parser("probe")
    shot = commands.add_parser("shoot")
    shot.add_argument("target", type=float)
    shot.add_argument("path")
    shot.add_argument("--window", type=float, default=1.5)
    shot.add_argument("--tolerance", type=float, default=0.004, help="allowed clock-sample residual, not screenshot accuracy")
    shot.add_argument("--diagnostic", action="store_true", required=True)
    args = parser.parse_args()
    bridge = GameBridge()
    result = (probe(bridge) if args.command == "probe" else
              shoot(bridge, args.path, args.target, args.window, args.tolerance, diagnostic=args.diagnostic))
    print(json.dumps(result, indent=2, allow_nan=False))


if __name__ == "__main__":
    try:
        main()
    except (OSError, RuntimeError, ValueError, ImportError) as error:
        print(json.dumps({"ok": False, **diagnostic_metadata(), "error": f"{type(error).__name__}: {error}"}), file=sys.stderr)
        sys.exit(1)
