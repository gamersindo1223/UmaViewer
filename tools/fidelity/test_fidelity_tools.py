import itertools
import json
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

import numpy as np
from PIL import Image

from compare_frames import check_pair, compare, load_sequence, metrics
from unity_mcp import McpError, UnityMcp, read_sse_response, response_for, tool_result


class OpenSseResponse:
    """Fail if the client waits for EOF or buffers a stream with a completed RPC."""
    def __init__(self, text):
        self.lines = iter(text.encode().splitlines(keepends=True))
        self.headers = {"Content-Type": "text/event-stream; charset=utf-8", "Mcp-Session-Id": "test-session"}
        self.closed = False

    def readline(self):
        try:
            return next(self.lines)
        except StopIteration:
            raise AssertionError("Client read past the matching SSE event instead of returning")

    def read(self):
        raise AssertionError("Client waited for SSE EOF")

    def __enter__(self):
        return self

    def __exit__(self, *args):
        self.closed = True


class McpResponseTests(unittest.TestCase):
    def test_skips_notifications_before_response(self):
        raw = 'event: message\ndata: {"method":"notifications/message","params":{}}\n\nevent: message\ndata: {"id":7,"result":{"ok":true}}\n\n'
        self.assertEqual(response_for(raw, 7), {"ok": True})

    def test_missing_response_is_not_success(self):
        with self.assertRaises(McpError):
            response_for('data: {"method":"notification"}\n\n', 7)

    def test_nested_compile_failure_raises(self):
        with self.assertRaises(McpError):
            tool_result({"content": [{"type": "text", "text": '{"success":false,"message":"Compilation failed"}'}]})

    def test_incremental_multiline_response_ignores_unrelated_events(self):
        stream = OpenSseResponse(': ping\r\nevent: message\r\ndata: {"method":"notification"}\r\n\r\n'
                                 'data: {"id":9,"result":false}\r\n\r\n'
                                 'data: {"id":7,\r\ndata: "result":{"ok":true}}\r\n\r\n')
        self.assertEqual(read_sse_response(stream, 7), {"ok": True})

    def test_matching_null_result_returns_before_eof(self):
        self.assertIsNone(read_sse_response(OpenSseResponse('data: {"id":7,"result":null}\n\n'), 7))

    def test_matching_error_returns_before_eof(self):
        with self.assertRaises(McpError):
            read_sse_response(OpenSseResponse('data: {"id":7,"error":{"code":-1}}\n\n'), 7)

    def test_http_request_uses_incremental_sse_and_closes_connection(self):
        client = UnityMcp.__new__(UnityMcp)
        client.url, client.timeout, client.session_id, client.ids = "http://unused.invalid/mcp", 1, None, itertools.count(1)
        stream = OpenSseResponse('data: {"id":1,"result":{"ok":true}}\n\n')
        with patch("unity_mcp.urllib.request.urlopen", return_value=stream):
            self.assertEqual(client.request("ping"), {"ok": True})
        self.assertEqual(client.session_id, "test-session")
        self.assertTrue(stream.closed)

    def test_notification_does_not_read_response_body(self):
        client = UnityMcp.__new__(UnityMcp)
        client.url, client.timeout, client.session_id, client.ids = "http://unused.invalid/mcp", 1, None, itertools.count(1)
        stream = OpenSseResponse("")
        with patch("unity_mcp.urllib.request.urlopen", return_value=stream):
            self.assertIsNone(client.request("notifications/initialized", notification=True))
        self.assertTrue(stream.closed)

    def test_json_response_and_batch_still_supported(self):
        self.assertEqual(response_for('[{"id":8,"result":false},{"id":7,"result":0}]', 7), 0)


class FrameComparisonTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name)

    def write_sequence(self, root, times, cast=None, first=0, requested=None, scope="interval", total=1.0):
        root.mkdir()
        rows = []
        names = cast or ["test"]
        for index, time in enumerate(times):
            filename = f"frame_{index:06}.png"
            Image.fromarray(np.zeros((8, 8, 3), dtype=np.uint8)).save(root / filename)
            rows.append({"schema": "umaviewer-live-frame/v1", "sequence": index, "unityFrame": 100 + index,
                         "time": time, "timelineTime": time, "musicId": 1083, "stage": "10129", "width": 8, "height": 8,
                         "image": filename, "colorSpace": "Gamma", "characterNames": names,
                         "characterPositions": [{"x": 0, "y": 0, "z": 0} for _ in names],
                         "scene": "Live", "camera": "CameraTimeline1", "cameraPosition": {"x": 0, "y": 0, "z": 0},
                         "cameraRotation": {"x": 0, "y": 0, "z": 0, "w": 1}, "fieldOfView": 60,
                         "hdr": False, "captureMode": "fixed-step-camera:R8G8B8A8_UNorm", "sourceFormat": "R8G8B8A8_UNorm",
                         "readbackEncoding": "Gamma", "includesHud": False, "includesLyrics": False,
                         "includesFade": True, "validationErrors": []})
        path = root / "frames.jsonl"
        self.write_rows(path, rows)
        count = len(rows) if requested is None else requested
        metadata = {"schema": "umaviewer-live-recording/v1", "status": "completed", "scope": scope,
                    "firstFrame": first, "requestedFrameCount": count, "completedFrameCount": len(rows),
                    "fps": 60, "width": 8, "height": 8, "musicId": 1083, "stage": "10129", "totalTime": total}
        if scope == "full_live":
            metadata["terminalFrame"] = first + count - 1
        (root / "recording.json").write_text(json.dumps(metadata), encoding="utf-8")
        return path

    def write_rows(self, path, rows):
        path.write_text("\n".join(json.dumps(row) for row in rows), encoding="utf-8")

    def update_rows(self, path, edit):
        rows = [json.loads(line) for line in path.read_text().splitlines()]
        edit(rows)
        self.write_rows(path, rows)

    def update_recording(self, path, edit):
        metadata_path = path.parent / "recording.json"
        metadata = json.loads(metadata_path.read_text())
        edit(metadata)
        metadata_path.write_text(json.dumps(metadata), encoding="utf-8")

    def pair(self, **kwargs):
        times = kwargs.pop("times", [0, 1 / 60, 2 / 60])
        return (self.write_sequence(self.root / "a", times, **kwargs),
                self.write_sequence(self.root / "b", times, **kwargs))

    def assert_no_parity(self, report):
        for field in ("requestedIntervalExactMatch", "fullScopeExactMatch", "completeExactMatch"):
            self.assertFalse(report[field], field)

    def test_complete_interval_is_not_full_live_parity(self):
        a, b = self.pair()
        report = compare(a, b)
        self.assertTrue(report["requestedIntervalExactMatch"])
        self.assertFalse(report["completeExactMatch"])
        self.assertFalse(report["fullScopeExactMatch"])

    def test_nonzero_requested_interval_matches_only_its_interval(self):
        a, b = self.pair(times=[1, 61 / 60, 62 / 60], first=60, total=2)
        report = compare(a, b)
        self.assertTrue(report["requestedIntervalExactMatch"])
        self.assertFalse(report["completeExactMatch"])

    def test_full_live_requires_every_known_frame(self):
        a, b = self.pair(scope="full_live", total=2 / 60)
        report = compare(a, b)
        self.assertTrue(report["requestedIntervalExactMatch"])
        self.assertTrue(report["fullScopeExactMatch"])
        self.assertTrue(report["completeExactMatch"])

    def test_identical_prefixes_do_not_pass(self):
        a, b = self.pair(requested=60)
        report = compare(a, b)
        self.assert_no_parity(report)
        self.assertTrue(report["referenceIssues"])

    def test_single_black_interval_never_certifies_full_live(self):
        a, b = self.pair(times=[0])
        report = compare(a, b)
        self.assertTrue(report["requestedIntervalExactMatch"])
        self.assertFalse(report["completeExactMatch"])

    def test_missing_recording_metadata_returns_invalid_report(self):
        a, b = self.pair()
        (a.parent / "recording.json").unlink()
        (b.parent / "recording.json").unlink()
        report = compare(a, b)
        self.assert_no_parity(report)
        self.assertTrue(any("recording.json" in issue for issue in report["referenceIssues"]))

    def test_missing_and_mistyped_recording_fields_rejected(self):
        a, b = self.pair()
        original = (a.parent / "recording.json").read_text()
        metadata = json.loads(original)
        for key in metadata:
            for bad in ("missing", None, True, [], {}):
                with self.subTest(key=key, bad=bad):
                    invalid = dict(metadata)
                    if bad == "missing":
                        invalid.pop(key)
                    else:
                        invalid[key] = bad
                    for path in (a, b):
                        (path.parent / "recording.json").write_text(json.dumps(invalid))
                    self.assert_no_parity(compare(a, b))
        for path in (a, b):
            (path.parent / "recording.json").write_text(original)

    def test_missing_frame_provenance_on_both_sides_is_rejected(self):
        a, b = self.pair(times=[0])
        baseline = a.read_text()
        original = json.loads(baseline)
        for key in original:
            with self.subTest(key=key):
                invalid = dict(original)
                invalid.pop(key)
                self.write_rows(a, [invalid])
                self.write_rows(b, [invalid])
                report = compare(a, b)
                self.assert_no_parity(report)
                self.assertTrue(report["referenceIssues"])

    def test_noncompleted_statuses_rejected(self):
        a, b = self.pair()
        for status in ("recording", "failed", "cancelled"):
            with self.subTest(status=status):
                for path in (a, b):
                    self.update_recording(path, lambda r: r.update(status=status))
                self.assert_no_parity(compare(a, b))

    def test_missing_frames_cannot_pass(self):
        a = self.write_sequence(self.root / "a", [0, 1 / 60, 2 / 60])
        b = self.write_sequence(self.root / "b", [0, 2 / 60], requested=3)
        result = compare(a, b)
        self.assert_no_parity(result)
        self.assertEqual(result["missingCandidateFrames"], [1])

    def test_render_sequence_and_time_gaps_rejected_even_when_both_match(self):
        a, b = self.pair()
        baseline = a.read_text()
        for edit in (lambda rows: rows[1].update(sequence=0),
                     lambda rows: rows[1].update(unityFrame=110),
                     lambda rows: rows[1].update(time=0, timelineTime=0),
                     lambda rows: rows[2].update(time=1, timelineTime=1)):
            for path in (a, b):
                path.write_text(baseline)
                self.update_rows(path, edit)
            self.assert_no_parity(compare(a, b))

    def test_matching_one_second_steps_cannot_claim_sixty_fps(self):
        a, b = self.pair(times=[0, 1, 2], total=3)
        report = compare(a, b)
        self.assert_no_parity(report)
        self.assertTrue(any("cadence" in issue for issue in report["referenceIssues"]))

    def test_matching_wrong_start_time_rejected(self):
        a, b = self.pair(times=[1, 61 / 60, 62 / 60], first=0, total=2)
        self.assert_no_parity(compare(a, b))

    def test_nonfinite_times_and_metadata_rejected(self):
        a, b = self.pair()
        baseline = a.read_text()
        for bad in (float("nan"), float("inf"), -float("inf")):
            for key in ("time", "timelineTime", "fieldOfView"):
                with self.subTest(key=key, bad=bad):
                    for path in (a, b):
                        path.write_text(baseline)
                        self.update_rows(path, lambda rows: rows[1].update({key: bad}))
                    self.assert_no_parity(compare(a, b))
            for path in (a, b):
                path.write_text(baseline)
                self.update_recording(path, lambda r: r.update(totalTime=bad))
            self.assert_no_parity(compare(a, b))
            for path in (a, b):
                self.update_recording(path, lambda r: r.update(totalTime=1))
            self.assert_no_parity(compare(a, b, time_tolerance=bad))

    def test_malformed_documents_produce_issues(self):
        a, b = self.pair()
        for invalid in ("null", "[]", "{broken"):
            with self.subTest(invalid=invalid):
                a.write_text(invalid)
                self.assert_no_parity(compare(a, b))
                (b.parent / "recording.json").write_text(invalid)
                self.assert_no_parity(compare(a, b))

    def test_clock_mismatch_is_rejected(self):
        path = self.write_sequence(self.root / "a", [0])
        self.update_rows(path, lambda rows: rows[0].update(timelineTime=99))
        _, errors = load_sequence(path)
        self.assertTrue(any("Clock mismatch" in error for error in errors))

    def test_pairing_rejects_cast_and_capture_provenance_changes(self):
        a, b = self.pair(times=[0])
        baseline = b.read_text()
        changes = {"characterNames": ["placeholder"], "captureMode": "win", "hdr": True,
                   "sourceFormat": "R16G16B16A16_SFloat", "readbackEncoding": "sRGB", "includesFade": False}
        for key, value in changes.items():
            with self.subTest(key=key):
                b.write_text(baseline)
                self.update_rows(b, lambda rows: rows[0].update({key: value}))
                report = compare(a, b)
                self.assert_no_parity(report)
                self.assertIn(key, report["pairs"][0]["incompatible"])
                self.assertNotIn("metrics", report["pairs"][0])

    def test_pairing_does_not_accept_missing_fields(self):
        self.assertTrue(check_pair({"time": 0}, {"time": 0}, 0.001))

    def test_png_dimensions_are_validated_against_manifest(self):
        a, b = self.pair(times=[0])
        for path in (a, b):
            Image.fromarray(np.zeros((2, 2, 3), dtype=np.uint8)).save(path.parent / "frame_000000.png")
        report = compare(a, b)
        self.assert_no_parity(report)
        self.assertTrue(any("PNG dimensions" in issue for issue in report["referenceIssues"]))

    def test_frame_dimensions_must_agree_with_recording(self):
        a, b = self.pair(times=[0])
        for path in (a, b):
            self.update_recording(path, lambda r: r.update(width=16))
        self.assert_no_parity(compare(a, b))

    def test_missing_image_and_reused_image_path_rejected(self):
        a, b = self.pair()
        for path in (a, b):
            self.update_rows(path, lambda rows: rows[1].update(image=rows[0]["image"]))
        self.assert_no_parity(compare(a, b))
        (a.parent / "frame_000000.png").unlink()
        self.assert_no_parity(compare(a, b))

    def test_masks_never_certify_exact_interval_or_full_live(self):
        a, b = self.pair(scope="full_live", total=2 / 60)
        changed = np.zeros((8, 8, 3), dtype=np.uint8)
        changed[7, 7] = 255
        Image.fromarray(changed).save(b.parent / "frame_000000.png")
        for size in ("one", "all", "empty"):
            with self.subTest(mask=size):
                mask = np.zeros((8, 8), dtype=np.uint8)
                if size == "one":
                    mask[0, 0] = 255
                elif size == "all":
                    mask[:] = 255
                mask_path = self.root / "mask.png"
                Image.fromarray(mask).save(mask_path)
                report = compare(a, b, mask_path=mask_path)
                self.assert_no_parity(report)
                if size == "one":
                    self.assertEqual(report["pairs"][0]["metrics"]["differentPixels"], 0)
                    self.assertEqual(report["pairs"][0]["metrics"]["pixelsCompared"], 1)
        self.assert_no_parity(compare(a, b, mask_path=self.root / "missing.png"))

    def test_alpha_difference_is_not_exact_parity(self):
        a, b = self.pair(scope="full_live", total=2 / 60)
        changed = np.zeros((8, 8, 4), dtype=np.uint8)
        changed[:, :, 3] = 255
        changed[0, 0, 3] = 0
        Image.fromarray(changed).save(b.parent / "frame_000000.png")
        report = compare(a, b)
        self.assert_no_parity(report)
        self.assertEqual(report["pairs"][0]["metrics"]["differentPixels"], 0)
        self.assertEqual(report["pairs"][0]["metrics"]["differentAlphaPixels"], 1)

    def test_full_live_requires_known_terminal_and_full_extent(self):
        a, b = self.pair(scope="full_live", total=2 / 60)
        baseline = (a.parent / "recording.json").read_text()
        for edit in (lambda r: r.pop("terminalFrame"), lambda r: r.update(terminalFrame=60),
                     lambda r: r.update(firstFrame=1), lambda r: r.update(totalTime=1),
                     lambda r: r.update(totalTime=0.001)):
            for path in (a, b):
                (path.parent / "recording.json").write_text(baseline)
                self.update_recording(path, edit)
            self.assert_no_parity(compare(a, b))

    def test_different_interval_or_total_extent_cannot_certify_parity(self):
        a, b = self.pair()
        self.update_recording(b, lambda r: r.update(totalTime=2))
        self.assert_no_parity(compare(a, b))

    def test_pixel_error_not_hidden_by_equal_means(self):
        a = np.zeros((8, 8, 3), dtype=np.uint8)
        b = a.copy()
        a[0, 0] = 255
        b[1, 1] = 255
        result = metrics(a, b)
        self.assertEqual(result["differentPixels"], 2)
        self.assertGreater(result["maeRgb"], 0)


if __name__ == "__main__":
    unittest.main()
