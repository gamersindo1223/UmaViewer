"""Offline capture contracts. All bridge calls/files are fake; no engine is contacted."""

import json
import re
import struct
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from PIL import Image

import game_shot
import live_seek
import load_and_capture
from game_bridge import GameBridgeError
from unity_mcp import McpError


class Clock:
    def __init__(self):
        self.now = 0.0

    def __call__(self):
        return self.now

    def sleep(self, seconds):
        self.now += seconds


class FakeGame:
    def __init__(self, times=(0.97, 0.999, 1.0, 1.001), pointers=("1000",)):
        self.timeout = 30
        self.clock = Clock()
        self.times, self.pointers = list(times), list(pointers)
        self.total = 10.0
        self.calls = []
        self.missing = set()
        self.objects = [{"ptr": "1000", "type": game_shot.DIRECTOR}]
        self.delay = 0.0001
        self.shot_delay = 0
        self.bad_raw = None
        self.bad_instance = None
        self.fail_method = None
        self.shot_error = False

    @staticmethod
    def take(values):
        return values.pop(0) if len(values) > 1 else values[0]

    def request(self, command, **arguments):
        self.calls.append((command, arguments, self.timeout))
        self.clock.sleep(self.delay)
        if command == "il2cpp_find":
            return {"ok": True, "count": len(self.objects), "objects": self.objects}
        if command == "screenshot":
            self.clock.sleep(self.shot_delay)
            Path(arguments["path"]).write_bytes(self.bad_raw if self.bad_raw is not None else
                                                 struct.pack("<ii", 2, 1) + b"\x00\x00\x00\xff" * 2)
            if self.shot_error:
                raise GameBridgeError("screenshot failed")
            return {"ok": True}
        if command != "il2cpp_invoke":
            raise AssertionError(command)
        method = arguments["method"]
        if method in self.missing:
            raise GameBridgeError(json.dumps({"ok": False, "error": "method not found", "method": method}))
        if method == self.fail_method:
            raise GameBridgeError(json.dumps({"ok": False, "error": "main-thread timeout", "method": method}))
        result = {"ok": True, "method": method, "params": 0, "instance": self.bad_instance or arguments["instance"]}
        if method in ("get_Instance", "get_instance"):
            value = self.take(self.pointers)
            result["ret_i"] = int(value, 16) if isinstance(value, str) else value
        elif method == "get_LiveTotalTime":
            result["ret_f"] = self.total
        elif method == "get_LiveCurrentTime":
            result["ret_f"] = self.take(self.times)
        else:
            raise AssertionError(method)
        return result


def state(**changes):
    value = {"schema": live_seek.SCHEMA, "status": "ready", "operation": "state", "director": -10,
             "timeline": -20, "sceneHandle": 1, "scene": "Live", "scenePath": "Assets/Live.unity",
             "activeSceneHandle": 1, "musicId": 1083, "stage": "10129", "characters": 18,
             "totalTime": 90.0, "time": 0.0, "timelineTime": 0.0, "audioTime": 0.0,
             "timeScale": 1.0, "sync": True, "frame": 10, "camera": -30, "written": None,
             "audioTimeSamples": 0, "audioFrequency": 48000, "audioReportedTime": 0.0}
    value.update(changes)
    return value


def frozen(**changes):
    return state(**{"time": 1.0, "timelineTime": 1.0, "audioTime": 1.0,
                    "audioTimeSamples": 48000, "timeScale": 0.0, **changes})


def seek_responses():
    return [state(), frozen(operation="seek", timelineTime=0), frozen(timelineTime=0),
            frozen(frame=11), frozen(frame=12), frozen(frame=13)]


class FakeUnity:
    def __init__(self, responses):
        self.timeout = 30
        self.responses = list(responses)
        self.clock = Clock()
        self.calls = []
        self.repeat = False

    def execute(self, code):
        self.calls.append((code, self.timeout))
        self.clock.sleep(0.001)
        response = self.responses[0] if self.repeat and len(self.responses) == 1 else self.responses.pop(0)
        if isinstance(response, Exception):
            raise response
        if callable(response):
            response = response(code)
        return {"success": True, "message": "Code executed successfully.", "data": {"result": response}}


def render_response(**changes):
    def render(code):
        match = re.search(r'string path = ("(?:\\.|[^"\\])*");', code)
        if not match:
            raise AssertionError("render request has no quoted staged path")
        path = json.loads(match.group(1))
        Image.new("RGB", (2, 2)).save(path)
        return frozen(operation="render", frame=14, written=path, **changes)
    return render


class CaptureTestCase(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name)
        self.path = self.root / "frame.png"

    def shoot(self, bridge, **kwargs):
        kwargs.setdefault("channel_order", "RGBA")
        return game_shot.shoot(bridge, self.path, 1.0, window=1, tolerance=0.01, diagnostic=True,
                               clock=bridge.clock, sleep=bridge.clock.sleep, **kwargs)

    def capture(self, client, **kwargs):
        return live_seek.capture(client, 1, self.path, width=2, height=2, timeout=1, diagnostic=True,
                                 clock=client.clock, sleep=client.clock.sleep, **kwargs)

    def assert_empty(self):
        self.assertEqual(list(self.root.iterdir()), [])


class GameShotTests(CaptureTestCase):
    def test_fresh_clock_immediately_brackets_screenshot_and_is_not_a_timestamp(self):
        bridge = FakeGame()
        result = self.shoot(bridge)
        self.assertEqual(result["clock_before"], 1.0)
        self.assertEqual(result["clock_after"], 1.001)
        self.assertIsNone(result["capturedTime"])
        self.assertFalse(result["atomic"])
        self.assertFalse(result["verified"])
        self.assertFalse(result["fullLiveCertificate"])
        self.assertIn("not an atomic", result["pairing"])
        index = next(i for i, call in enumerate(bridge.calls) if call[0] == "screenshot")
        for offset in (-1, 1):
            self.assertEqual(bridge.calls[index + offset][1]["method"], "get_LiveCurrentTime")
            self.assertEqual(bridge.calls[index + offset][1]["ret"], "float")
            self.assertEqual(bridge.calls[index + offset][1]["instance"], "1000")
        self.assertFalse(any(call[0] == "il2cpp_find" for call in bridge.calls))
        self.assertEqual(bridge.calls[0][1]["instance"], "static")
        self.assertEqual(bridge.timeout, 30)
        self.assertTrue(self.path.exists())
        self.assertTrue(self.path.with_suffix(".raw").exists())

    def test_explicit_channel_order_preserves_asymmetric_colors(self):
        for order, payload in (("RGBA", bytes([255, 0, 0, 255, 41, 74, 122, 255])),
                               ("BGRA", bytes([0, 0, 255, 255, 122, 74, 41, 255]))):
            bridge = FakeGame()
            bridge.bad_raw = struct.pack("<ii", 2, 1) + payload
            result = self.shoot(bridge, channel_order=order)
            with Image.open(self.path) as image:
                self.assertEqual(list(image.getdata()), [(255, 0, 0), (41, 74, 122)])
            self.assertEqual(result["channelOrder"], order)
            self.assertFalse(result["formatReportedByBridge"])
            self.path.unlink()
            self.path.with_suffix(".raw").unlink()

    def test_channel_order_is_required_before_any_capture_request(self):
        for order in (None, "ARGB", "rgba", True, 28):
            bridge = FakeGame()
            with self.subTest(order=order), self.assertRaises(ValueError):
                self.shoot(bridge, channel_order=order)
            self.assertEqual(bridge.calls, [])
            self.assert_empty()

    def test_target_missed_never_substitutes_historical_best(self):
        for times in ((1.1,), (0.97, 1.02), (0.97, 1.0, 1.02)):
            with self.subTest(times=times):
                bridge = FakeGame(times)
                with self.assertRaises(GameBridgeError):
                    self.shoot(bridge)
                self.assertFalse(any(call[0] == "screenshot" for call in bridge.calls))
                self.assert_empty()

    def test_frozen_and_unreached_clocks_timeout_without_screenshot(self):
        for times in ((1.0,), (0.0,), (0.0, 0.1)):
            with self.subTest(times=times):
                bridge = FakeGame(times)
                with self.assertRaises(TimeoutError):
                    self.shoot(bridge)
                self.assertFalse(any(call[0] == "screenshot" for call in bridge.calls))
                self.assert_empty()

    def test_pointer_switch_before_or_after_screenshot_never_rebinds(self):
        for pointers in (("1000", "2000"), ("1000", "1000", "1000", "1000", "2000"), ("1000", 0)):
            with self.subTest(pointers=pointers):
                bridge = FakeGame(pointers=pointers)
                with self.assertRaises(GameBridgeError):
                    self.shoot(bridge)
                self.assertFalse(any(call[0] == "il2cpp_find" for call in bridge.calls))
                self.assert_empty()

    def test_invalid_invoke_pointer_and_accessor_timeout_never_fallback(self):
        for change in ("bad_instance", "fail_method"):
            bridge = FakeGame()
            setattr(bridge, change, "2000" if change == "bad_instance" else "get_Instance")
            with self.assertRaises(GameBridgeError):
                self.shoot(bridge)
            self.assertFalse(any(call[0] == "il2cpp_find" for call in bridge.calls))
            self.assert_empty()

    def test_fallback_requires_both_accessors_absent_and_exactly_one_candidate(self):
        bridge = FakeGame()
        bridge.missing = {"get_Instance"}
        self.assertEqual(game_shot.probe(bridge, clock=bridge.clock)["authority"], "get_instance")
        self.assertFalse(any(call[0] == "il2cpp_find" for call in bridge.calls))
        for objects in ([], [{"ptr": "1000", "type": game_shot.DIRECTOR}, {"ptr": "2000", "type": game_shot.DIRECTOR}],
                        [{"ptr": "auto", "type": game_shot.DIRECTOR}], [{"ptr": "1000", "type": "faulted"}]):
            bridge = FakeGame()
            bridge.missing = {"get_Instance", "get_instance"}
            bridge.objects = objects
            with self.assertRaises(GameBridgeError):
                self.shoot(bridge)
            self.assert_empty()
        bridge = FakeGame()
        bridge.missing = {"get_Instance", "get_instance"}
        result = self.shoot(bridge)
        self.assertIn("unique heap candidate", result["authority"])
        self.assertFalse(result["verified"])

    def test_post_screenshot_failure_discards_staged_files(self):
        for times in ((0.97, 0.999, 1, 1), (0.97, 0.999, 1, 0.9), (0.97, 0.999, 1, 1.2),
                      (0.97, 0.999, 1, float("nan"))):
            with self.subTest(times=times):
                with self.assertRaises(GameBridgeError):
                    self.shoot(FakeGame(times))
                self.assert_empty()
        for attribute, value in (("shot_delay", 2), ("shot_error", True)):
            bridge = FakeGame()
            setattr(bridge, attribute, value)
            with self.assertRaises((GameBridgeError, TimeoutError)):
                self.shoot(bridge)
            self.assert_empty()

    def test_slow_requests_expire_before_screenshot(self):
        bridge = FakeGame()
        bridge.delay = 2
        with self.assertRaises(TimeoutError):
            self.shoot(bridge)
        self.assertFalse(any(call[0] == "screenshot" for call in bridge.calls))
        self.assertEqual(bridge.timeout, 30)
        self.assert_empty()

    def test_raw_payload_rejected_before_image_publication(self):
        for raw in (b"", b"bad", struct.pack("<ii", 1, 1), struct.pack("<ii", -1, 1),
                    struct.pack("<ii", 2**30, 2**30), struct.pack("<ii", 1, 1) + b"extra"):
            bridge = FakeGame()
            bridge.bad_raw = raw
            with self.assertRaises(GameBridgeError):
                self.shoot(bridge)
            self.assert_empty()

    def test_native_clock_and_duration_bounds(self):
        for value in (None, True, "1", -1, float("nan"), float("inf"), -float("inf"), 10):
            bridge = FakeGame(times=(value,))
            with self.subTest(value=value), self.assertRaises(GameBridgeError):
                self.shoot(bridge)
            self.assert_empty()
        for value in (0, -1, float("nan"), float("inf"), True):
            bridge = FakeGame()
            bridge.total = value
            with self.subTest(total=value), self.assertRaises(GameBridgeError):
                self.shoot(bridge)
            self.assert_empty()

    def test_exact_live_end_rejected(self):
        bridge = FakeGame()
        with self.assertRaises(ValueError):
            game_shot.shoot(bridge, self.path, 10, diagnostic=True, channel_order="RGBA",
                            clock=bridge.clock, sleep=bridge.clock.sleep)
        self.assert_empty()

    def test_invalid_inputs_rejected_before_requests(self):
        for key in ("target", "window", "tolerance"):
            for value in (float("nan"), float("inf"), -1, True):
                bridge = FakeGame()
                args = {"target": 1, "window": 1, "tolerance": 0.01, key: value}
                with self.subTest(key=key, value=value), self.assertRaises(ValueError):
                    game_shot.shoot(bridge, self.path, diagnostic=True, channel_order="RGBA", **args)
                self.assertEqual(bridge.calls, [])
        with self.assertRaises(ValueError):
            game_shot.shoot(FakeGame(), self.path, 1)
        self.assert_empty()

    def test_no_overwrite_of_png_or_raw(self):
        for path in (self.path, self.path.with_suffix(".raw")):
            path.write_bytes(b"existing")
            bridge = FakeGame()
            with self.assertRaises(FileExistsError):
                self.shoot(bridge)
            self.assertEqual(path.read_bytes(), b"existing")
            self.assertEqual(bridge.calls, [])
            path.unlink()


class SeekTests(CaptureTestCase):
    def test_successful_mcp_wrapper_cannot_hide_error_string(self):
        for result in ("ERR: no Director", {"success": True, "data": {"result": "ERR: seek failed"}},
                       {"result": {"success": True, "data": {"result": "ERR: no camera"}}},
                       {"structuredContent": {"success": True, "data": {"result": "ERR: failed"}}},
                       {"content": [{"type": "text", "text": '{"success":true,"data":{"result":"ERR: failed"}}'}]},
                       {"success": False}, {"ok": False}, "success"):
            with self.subTest(result=result), self.assertRaises(McpError):
                live_seek.execution_result(result)
        self.assertEqual(live_seek.execution_result({"success": True, "data": {"result": state()}}), state())

    def test_capture_uses_separate_requests_and_later_evaluated_player_frames(self):
        client = FakeUnity(seek_responses() + [render_response()])
        result = self.capture(client)
        self.assertEqual(result["seekFrame"], 10)
        self.assertEqual(result["evaluatedFrame"], 11)
        self.assertEqual(result["readback"]["frame"], 14)
        self.assertFalse(result["fullLiveCertificate"])
        self.assertFalse(result["playbackValidated"])
        self.assertFalse(result["verified"])
        self.assertTrue(result["leftFrozen"])
        seek_code, render_code = client.calls[1][0], client.calls[-1][0]
        self.assertIn("UmaViewerAudio.SetTime", seek_code)
        self.assertNotIn("RenderToPng", seek_code)
        self.assertNotIn("d._liveCurrentTime =", render_code)
        self.assertIn("timeline.currentLiveTime", render_code)
        self.assertIn("Time.frameCount", render_code)
        for code, _ in client.calls:
            self.assertNotIn("OnTimelineUpdate", code)
            self.assertNotIn(".AlterUpdate(", code)
            self.assertNotIn(".AlterLateUpdate(", code)
            self.assertNotIn("FindLiveCamera()", code)
        self.assertEqual(client.timeout, 30)
        self.assertEqual(list(self.root.iterdir()), [self.path])

    def test_stopped_audio_uses_sample_cursor_not_zero_reported_time(self):
        result = frozen(audioReportedTime=0.0)
        live_seek.assert_seek(live_seek.validate_state(result), 1.0)
        self.assertIn("timeSamples", live_seek.STATE)
        self.assertIn("written = (string)null", live_seek.STATE)
        for changes in ({"audioTimeSamples": 0}, {"audioTimeSamples": -1},
                        {"audioFrequency": 0}, {"audioFrequency": True}, {"audioReportedTime": float("nan")}):
            with self.subTest(changes=changes), self.assertRaises(McpError):
                live_seek.validate_state(frozen(**changes))

    def test_identity_and_clock_changes_fail_before_render(self):
        for changes in ({"director": -11}, {"timeline": -21}, {"musicId": 1}, {"sceneHandle": 2},
                        {"scene": "Other"}, {"stage": "other"}, {"frame": 9}, {"audioTime": 0},
                        {"time": 0.2}, {"sync": False}, {"timeScale": 1}, {"time": float("nan")}):
            client = FakeUnity([state(), frozen(timelineTime=0), frozen(**{"frame": 11, **changes})])
            with self.subTest(changes=changes), self.assertRaises(McpError):
                self.capture(client)
            self.assertFalse(any("RenderToPng" in code for code, _ in client.calls))
            self.assert_empty()

    def test_timeline_must_be_evaluated_and_player_frames_must_advance(self):
        for repeated in (frozen(), frozen(frame=11, timelineTime=0)):
            client = FakeUnity([state(), frozen(timelineTime=0), repeated])
            client.repeat = True
            with self.assertRaises(TimeoutError):
                self.capture(client)
            self.assertFalse(any("RenderToPng" in code for code, _ in client.calls))
            self.assert_empty()

    def test_render_readback_or_error_discards_staging(self):
        for response in ("ERR: camera missing", render_response(director=-11), render_response(timelineTime=0),
                         render_response(camera=-31), frozen(operation="render", frame=14, written="wrong.png")):
            client = FakeUnity(seek_responses() + [response])
            with self.assertRaises(McpError):
                self.capture(client)
            self.assert_empty()

    def test_identity_is_pinned_across_loader_and_seek(self):
        client = FakeUnity([state(director=-11)])
        with self.assertRaises(McpError):
            self.capture(client, expected=state())
        self.assertEqual(len(client.calls), 1)
        self.assert_empty()

    def test_invalid_targets_options_and_sizes_do_not_call_bridge(self):
        for target in (-1, float("nan"), float("inf"), 1e100, True):
            client = FakeUnity([])
            with self.assertRaises(ValueError):
                live_seek.capture(client, target, self.path, diagnostic=True)
            self.assertEqual(client.calls, [])
        for values in ({"width": 0}, {"height": -1}, {"width": True}, {"width": 2**31},
                       {"width": 100000, "height": 100000}, {"options": "Clean; injected"}):
            client = FakeUnity([])
            with self.subTest(values=values), self.assertRaises(ValueError):
                live_seek.capture(client, 1, self.path, diagnostic=True, **values)
            self.assertEqual(client.calls, [])
        with self.assertRaises(ValueError):
            live_seek.capture(FakeUnity([]), 1, self.path)
        self.assert_empty()

    def test_authored_terminal_boundary_rejected_before_seek(self):
        client = FakeUnity([state(totalTime=1)])
        with self.assertRaises(ValueError):
            self.capture(client)
        self.assertEqual(len(client.calls), 1)
        self.assert_empty()

    def test_corrupt_state_missing_fields_nonfinite_and_bool_values(self):
        for key in ("director", "timeline", "sceneHandle", "scene", "frame", "time", "timelineTime", "audioTime", "totalTime"):
            invalid = state()
            invalid.pop(key)
            with self.subTest(key=key), self.assertRaises(McpError):
                live_seek.validate_state(invalid)
        for key in ("time", "timelineTime", "audioTime", "totalTime", "timeScale"):
            for value in (float("nan"), float("inf"), True, "1"):
                with self.subTest(key=key, value=value), self.assertRaises(McpError):
                    live_seek.validate_state(state(**{key: value}))

    def test_no_overwrite_and_exclusive_publication_race(self):
        self.path.write_bytes(b"existing")
        client = FakeUnity([])
        with self.assertRaises(FileExistsError):
            self.capture(client)
        self.assertEqual(client.calls, [])
        self.assertEqual(self.path.read_bytes(), b"existing")
        self.path.unlink()
        def raced_render(code):
            result = render_response()(code)
            self.path.write_bytes(b"another writer")
            return result
        client = FakeUnity(seek_responses() + [raced_render])
        with self.assertRaises(FileExistsError):
            self.capture(client)
        self.assertEqual(self.path.read_bytes(), b"another writer")
        self.assertEqual(list(self.root.iterdir()), [self.path])


class LoaderTests(CaptureTestCase):
    def test_active_live_err_is_fatal_and_loader_never_clears_or_freezes(self):
        client = FakeUnity(["ERR: an active live cannot be reloaded"])
        with self.assertRaises(McpError):
            load_and_capture.load_and_capture(client, 1083, [1], self.root / "new", diagnostic=True)
        self.assertEqual(len(client.calls), 1)
        code = client.calls[0][0]
        self.assertLess(code.index("Director.instance != null"), code.index("ui.DebugAutoLoadLive(1083)"))
        self.assertIn("ui.LiveTime", code)
        self.assertIn("AutoLiveSelect", code)
        self.assertNotIn("Object.Destroy(", code)
        self.assertNotIn("UnityEngine.Time.timeScale =", code)
        self.assertNotIn("UmaViewerAudio.Stop", code)
        self.assert_empty()

    def test_waits_for_full_setup_then_reuses_capture_with_pinned_identity(self):
        waiting = {"schema": live_seek.SCHEMA, "status": "waiting", "director": -10, "sceneHandle": 1}
        client = FakeUnity([{"schema": live_seek.SCHEMA, "status": "loading", "musicId": 1083}, waiting, state()])
        with patch("load_and_capture.capture", return_value={"ok": True, "diagnosticOnly": True}) as capture:
            result = load_and_capture.load_and_capture(client, 1083, [1, 1.00001], self.root / "new",
                                                       diagnostic=True, clock=client.clock, sleep=client.clock.sleep)
        self.assertEqual(capture.call_count, 2)
        self.assertNotEqual(capture.call_args_list[0].args[2], capture.call_args_list[1].args[2])
        self.assertEqual(capture.call_args.kwargs["expected"], state())
        self.assertTrue(capture.call_args.kwargs["diagnostic"])
        self.assertFalse(result["fullLiveCertificate"])
        self.assertFalse(result["playbackValidated"])

    def test_load_timeout_pointer_switch_and_wrong_music_fail(self):
        loading = {"schema": live_seek.SCHEMA, "status": "loading", "musicId": 1083}
        waiting = {"schema": live_seek.SCHEMA, "status": "waiting", "director": -10, "sceneHandle": 1}
        for responses in ([loading, waiting], [loading, waiting, state(director=-11)],
                          [loading, state(musicId=1)], [loading, state(timeScale=0)]):
            client = FakeUnity(responses)
            client.repeat = True
            with self.assertRaises((McpError, TimeoutError)):
                load_and_capture.load(client, 1083, 0.2, client.clock, client.clock.sleep)
            self.assert_empty()

    def test_existing_directory_and_invalid_times_fail_before_loading(self):
        for outdir, targets in ((self.root, [1]), (self.root / "new", [float("nan")]),
                                (self.root / "new", [1, 1]), (self.root / "new", [])):
            client = FakeUnity([])
            with self.assertRaises((FileExistsError, ValueError)):
                load_and_capture.load_and_capture(client, 1083, targets, outdir, diagnostic=True)
            self.assertEqual(client.calls, [])
        self.assert_empty()


if __name__ == "__main__":
    unittest.main()
