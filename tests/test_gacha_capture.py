"""Offline contracts only. Fake bridge/PNGs, plus optional compile-only API check; never starts Unity."""
import copy
import hashlib
import importlib.util
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location("record_gacha", ROOT / "tools/fidelity/record_gacha.py")
capture = importlib.util.module_from_spec(spec)
spec.loader.exec_module(capture)


class Clock:
    def __init__(self):
        self.now = 0.0

    def __call__(self):
        return self.now

    def sleep(self, seconds):
        self.now += seconds


def frame(request, sequence, *, t=None, kind="none", elapsed=None, complete=False, cut=0, result=0):
    dt = 1 / capture.FPS
    return dict(schema=capture.SCHEMA, runId=request["runId"], sequence=sequence, unityFrame=400 + sequence,
        time=sequence * dt if t is None else t, presentationTime=sequence * dt, duration=3 * dt,
        cut="test_cut", cutInstanceId=cut, resultIndex=result, cardId=request["cards"][result],
        isWaiting=kind != "none", isWaitingForVoice=kind == "voice", isPaused=sequence == 0, isComplete=complete,
        waitKind=kind, waitTapElapsedFrames=elapsed, captureDeltaTime=dt, deltaTime=dt, clockJump=False,
        image=f"frame_{sequence:06d}.png", imageSha256="0" * 64, imageBytes=0,
        width=request["width"], height=request["height"], cameraId=55, targetId=56,
        camera=[1, 2, 3], rotation=[0, 0, 0], cameraRotation=[0, 0, 0, 1], fieldOfView=40, aspect=1,
        format="R8G8B8A8_UNorm", depthBits=24, renderTargetSRGB=False,
        actors=[dict(id=71, name="synthetic", active=True, activeInHierarchy=True, root=[0, 0, 0],
                     position=[0, 0, 0], head=[0, 1, 0], positionRotation=[0, 0, 0, 1], headRotation=[0, 0, 0, 1],
                     blink=[0, 0], eyes=[])],
        props=dict(source="synthetic", roots=[]), nameplate=dict(available=False, visible=False),
        comment=dict(available=False, reason="No public API", observedCommands=[]), audio=[],
        audioDspTime=0, audioListenerPaused=False, warningCount=0, commandCount=0, captureMode=capture.MODE)


def fixture(directory, request):
    """Tap held for two player intervals; native voice auto-continues without recorder intervention."""
    dt = 1 / capture.FPS
    rows = [frame(request, 0), frame(request, 1, t=dt, kind="tap", elapsed=0),
            frame(request, 2, t=dt, kind="tap", elapsed=1), frame(request, 3, t=dt, kind="tap", elapsed=2),
            frame(request, 4, t=2 * dt, kind="voice"), frame(request, 5, t=2 * dt, kind="voice"),
            frame(request, 6, t=2 * dt), frame(request, 7, t=3 * dt, complete=True)]
    for row in rows:
        path = directory / row["image"]
        Image.new("RGBA", (request["width"], request["height"]), (row["sequence"], 71, 126, 255)).save(path)
        data = path.read_bytes()
        row.update(imageSha256=hashlib.sha256(data).hexdigest(), imageBytes=len(data))
    commands = [dict(schema=capture.SCHEMA, runId=request["runId"], kind="control", command="resume-after-frame-zero",
                     afterSequence=0, unityFrame=400, context="editor-update"),
                dict(schema=capture.SCHEMA, runId=request["runId"], kind="control", command="continue-tap",
                     afterSequence=3, unityFrame=403, context="editor-update", cutInstanceId=0, time=dt, isWaitingForVoice=False)]
    settings = dict(captureDeltaTime=0, timeScale=1, runInBackground=False)
    info = dict(schema=capture.SCHEMA, runId=request["runId"], status="completed", scope="local-preview-sequence",
        officialParity=False, captureMode=capture.MODE, includesScreenSpaceOverlay=False, audioWaveformCaptured=False,
        cards=request["cards"], includeIntroduction=request["includeIntroduction"], width=request["width"], height=request["height"],
        fps=30, waitTapHoldFrames=2, errors=[], warnings=[], terminalComplete=True, audioDrainCompleted=True, audioDrainSeconds=0.5,
        sourceSha256=request["sourceSha256"], templateSha256=request["templateSha256"],
        format="R8G8B8A8_UNorm", depthBits=24, renderTargetSRGB=False,
        cleanup=dict(**{key: True for key in capture.CLEANUP_FLAGS}, errors=[], context="editor-update"),
        savedSettings=settings.copy(), finalSettings=dict(**settings, editorPaused=False, playing=True), duration=3 * dt,
        cameraId=55, sessionId=80, cuts=[dict(cutInstanceId=0, phase="CharacterReveal", resultIndex=0, assetKey="test/test_cut")],
        resolvedResults=[dict(cardId=card) for card in request["cards"]], frames=8, firstUnityFrame=400, lastUnityFrame=407,
        lastFrame=copy.deepcopy(rows[-1]), observedCutInstances=[0], observedResults=[0])
    write_fixture(directory, rows, info, commands)
    return rows, info, commands


def write_fixture(directory, rows, info, commands, logs=()):
    for name, values in (("frames.jsonl", rows), ("commands.jsonl", commands), ("console.jsonl", logs)):
        (directory / name).write_text("".join(json.dumps(value) + "\n" for value in values), encoding="utf-8")
    capture.atomic_json(directory / "recording.json", info)


class CaptureTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory(prefix="gacha-offline-test-")
        self.addCleanup(temp.cleanup)
        self.parent = Path(temp.name)
        self.directory = self.parent / "capture"
        self.request = capture.prepare(self.directory, [123456], width=2, height=2,
                                       include_introduction=False, wait_tap_hold_frames=2)
        self.rows, self.info, self.commands = fixture(self.directory, self.request)

    def write(self, logs=()):
        write_fixture(self.directory, self.rows, self.info, self.commands, logs)

    def invalid(self):
        self.write()
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)

    def test_complete_wait_clocks_and_cleanup_validate(self):
        result = capture.validate_recording(self.directory)
        self.assertTrue(result["valid"])
        self.assertFalse(result["officialParity"])
        self.assertEqual((result["frames"], result["tapWaitFrames"], result["voiceWaitFrames"]), (8, 3, 2))

    def test_truncated_completion_audio_is_not_success(self):
        self.info["audioDrainCompleted"] = False
        self.invalid()

    def test_comment_exit_wait_is_automatic_not_a_tap(self):
        self.rows[5].update(isWaitingForVoice=False, isWaitingForPresentation=True, waitKind="presentation")
        self.write()
        result = capture.validate_recording(self.directory)
        self.assertEqual(result["presentationWaitFrames"], 1)
        self.assertEqual(result["voiceWaitFrames"], 1)

    def test_presentation_wait_cannot_be_resolved_by_recorder_continue(self):
        self.rows[5].update(isWaitingForVoice=False, isWaitingForPresentation=True, waitKind="presentation")
        self.commands.append(dict(schema=capture.SCHEMA, runId=self.request["runId"], kind="control",
            command="continue-tap", afterSequence=5, unityFrame=405, context="editor-update",
            cutInstanceId=0, time=self.rows[5]["time"], isWaitingForVoice=False, isWaitingForPresentation=True))
        self.invalid()

    def test_output_must_be_new_even_when_empty(self):
        other = self.parent / "empty"
        other.mkdir()
        for path in (other, self.directory):
            with self.subTest(path=path), self.assertRaises(capture.CaptureError):
                capture.prepare(path, [123456])
        self.assertEqual(capture.load_request(self.directory), self.request)

    def test_explicit_slots_intro_and_source_retained_offline(self):
        for size in (1, 10):
            out = self.parent / str(size)
            with patch.object(capture, "UnityMcp", side_effect=AssertionError("Unexpected bridge")):
                request = capture.prepare(out, [123456] * size, include_introduction=True)
            self.assertEqual(request["cards"], [123456] * size)
            self.assertTrue(request["includeIntroduction"])
            self.assertEqual(request["fps"], 30)
            self.assertEqual(capture.load_request(out), request)
            self.assertNotIn("__OUTPUT_DIRECTORY__", (out / "request.cs.txt").read_text())
            self.assertEqual(capture.read_json(out / "schema.json")["$id"], capture.SCHEMA)

    def test_invalid_requests_do_not_create_output(self):
        cases = [([], {}), ([1, 2], {}), ([True], {}), ([0], {}), ([1] * 9, {}), ([1], {"width": 0}),
                 ([1], {"width": 2**31}), ([1], {"width": 4097, "height": 4097}),
                 ([1], {"wait_tap_hold_frames": -1}), ([1], {"timeout": float("nan")}),
                 ([1], {"load_timeout": 1000}), ([1], {"include_introduction": 1})]
        for cards, settings in cases:
            out = self.parent / "invalid"
            with self.subTest(cards=cards, settings=settings), self.assertRaises(capture.CaptureError):
                capture.prepare(out, cards, **settings)
            self.assertFalse(out.exists())

    def test_no_failure_or_unconfirmed_cleanup_can_be_success(self):
        original = copy.deepcopy(self.info)
        for status in ("failed", "cancelled", "timed_out", "loading", "recording", None):
            self.info = copy.deepcopy(original); self.info["status"] = status
            self.invalid()
        for flag in capture.CLEANUP_FLAGS:
            self.info = copy.deepcopy(original); self.info["cleanup"][flag] = False
            self.invalid()
        for key, value in (("errors", ["late exception"]), ("terminalComplete", False), ("officialParity", True),
                           ("scope", "full_live"), ("cleanup", None)):
            self.info = copy.deepcopy(original); self.info[key] = value
            self.invalid()

    def test_cadence_and_frame_zero_fail_closed(self):
        original = copy.deepcopy(self.rows)
        for index, key, value in ((0, "time", .01), (0, "presentationTime", .1), (0, "isPaused", False),
                                  (2, "unityFrame", 401), (2, "unityFrame", 404), (2, "sequence", 9),
                                  (2, "captureDeltaTime", 1 / 60), (2, "deltaTime", .1),
                                  (2, "presentationTime", 0), (2, "presentationTime", float("nan")),
                                  (2, "time", .2), (2, "isPaused", True), (2, "cardId", 999),
                                  (2, "cameraId", 0), (2, "targetId", 999), (2, "resultIndex", 1),
                                  (2, "cutInstanceId", 1), (2, "clockJump", True)):
            with self.subTest(index=index, key=key, value=value):
                self.rows = copy.deepcopy(original); self.rows[index][key] = value
                self.invalid()

    def test_missing_or_nonfinite_visual_readbacks_rejected(self):
        original = copy.deepcopy(self.rows)
        for key in ("camera", "fieldOfView", "actors", "props", "nameplate", "comment", "audio", "imageSha256"):
            self.rows = copy.deepcopy(original); self.rows[2].pop(key)
            self.invalid()
        self.rows = copy.deepcopy(original)
        self.rows[2]["actors"][0]["position"][1] = float("inf")
        self.invalid()

    def test_no_continue_on_voice_and_tap_hold_checked(self):
        original = copy.deepcopy(self.commands)
        for index, changes in ((1, {"isWaitingForVoice": True}), (1, {"afterSequence": 5}),
                                (1, {"context": "endCameraRendering"}), (1, {"afterSequence": 2}),
                                (1, {"unityFrame": 900}), (1, {"cutInstanceId": 99})):
            self.commands = copy.deepcopy(original); self.commands[index].update(changes)
            self.invalid()
        self.commands = original[:1]
        self.invalid()

    def test_png_digest_missing_extra_and_path_escape_rejected(self):
        path = self.directory / self.rows[2]["image"]
        original = path.read_bytes()
        path.write_bytes(original + b"changed")
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)
        path.write_bytes(original)
        extra = self.directory / "frame_999999.png"
        extra.write_bytes(original)
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)
        extra.unlink(); path.unlink()
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)
        self.rows[2]["image"] = "../outside.png"
        self.invalid()

    def test_warning_retained_and_any_console_error_fails(self):
        warning = dict(schema=capture.SCHEMA, runId=self.request["runId"], type="Warning", message="missing native layer")
        self.info["warnings"] = [warning["message"]]
        self.write([warning])
        self.assertEqual(capture.validate_recording(self.directory)["warningCount"], 1)
        self.info["warnings"] = []
        self.write([warning])
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)
        for kind in ("Error", "Exception", "Assert"):
            self.write([dict(warning, type=kind)])
            with self.subTest(kind=kind), self.assertRaises(capture.CaptureError):
                capture.validate_recording(self.directory)

    def test_no_missing_terminal_or_coverage_and_settings_not_restored(self):
        original = copy.deepcopy(self.info)
        for field, value in (("frames", 7), ("lastUnityFrame", 900), ("observedResults", []),
                             ("observedCutInstances", []), ("resolvedResults", [])):
            self.info = copy.deepcopy(original); self.info[field] = value
            self.invalid()
        self.info = copy.deepcopy(original)
        self.info["finalSettings"]["captureDeltaTime"] = 1 / 30
        self.invalid()
        self.info = original
        self.rows[-1]["isComplete"] = False
        self.invalid()

    def test_manifest_truncation_and_source_tamper_rejected(self):
        frames = self.directory / "frames.jsonl"
        frames.write_text(frames.read_text().rstrip(), encoding="utf-8")
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)
        self.write()
        with (self.directory / "request.cs.txt").open("a") as stream:
            stream.write("// changed")
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)

    def test_cancel_is_offline_idempotent_and_never_valid_success(self):
        with patch.object(capture, "UnityMcp", side_effect=AssertionError("No bridge")):
            capture.cancel(self.directory); capture.cancel(self.directory)
        with self.assertRaises(capture.CaptureError):
            capture.validate_recording(self.directory)
        self.assertEqual(capture.read_json(self.directory / "cancel.json")["runId"], self.request["runId"])

    def test_late_driver_failure_and_failed_revalidation_never_leave_success(self):
        self.assertTrue(capture.validate_and_write(self.directory)["valid"])
        capture.atomic_json(self.directory / "driver.json", dict(schema=capture.SCHEMA,
            runId=self.request["runId"], status="failed", error="transport ambiguity"))
        with self.assertRaises(capture.CaptureError):
            capture.validate_and_write(self.directory)
        self.assertFalse(capture.read_json(self.directory / "validation.json")["valid"])

    def test_repeated_cut_names_keep_distinct_ten_slot_identities(self):
        directory = self.parent / "ten-result-fixture"
        request = capture.prepare(directory, [123456] * 10, include_introduction=False, width=2, height=2, wait_tap_hold_frames=2)
        rows, info, _ = fixture(directory, request)
        info["duration"] = 10 / capture.FPS
        info["cuts"] = [dict(cutInstanceId=i, phase="CharacterReveal", resultIndex=i, assetKey="test/test_cut") for i in range(10)]
        previous = None
        for i in range(11):
            row = frame(request, i, cut=min(i, 9), result=min(i, 9), complete=i == 10)
            row["duration"] = info["duration"]
            capture.validate_frame(row, previous, request, info, i)
            previous = row
        wrong = frame(request, 9, cut=9, result=0)
        wrong["duration"] = info["duration"]
        before = frame(request, 8, cut=8, result=8)
        before["duration"] = info["duration"]
        with self.assertRaises(capture.CaptureError):
            capture.validate_frame(wrong, before, request, info, 9)

    def test_nested_mcp_failures_and_wrong_acknowledgement(self):
        for value in ({"success": False}, {"success": True, "data": {"result": "ERR: nope"}},
                      {"success": True, "data": {"result": {"success": False}}},
                      {"content": [{"type": "text", "text": '{"ok":false}'}]},
                      {"success": True, "data": {"result": "ERROR missing API"}},
                      {"success": True, "data": {"result": "not a structured result"}}):
            with self.subTest(value=value), self.assertRaises(capture.McpError):
                capture.execution_result(value)
        class Fake:
            def execute(other, code):
                return {"success": True, "data": {"result": dict(schema=capture.SCHEMA, status="accepted", runId="wrong")}}
        with self.assertRaises(capture.CaptureError):
            capture.submit(Fake(), self.request)

    def test_timeout_requests_cancel_and_does_not_invent_engine_cleanup(self):
        (self.directory / "recording.json").unlink()
        clock = Clock()
        with self.assertRaises(TimeoutError):
            capture.wait_terminal(self.directory, .3, clock=clock, sleep=clock.sleep)
        value = capture.abort(self.directory, TimeoutError("test timeout"), cleanup_timeout=.2, clock=clock, sleep=clock.sleep)
        self.assertFalse(value["cleanupConfirmed"])
        self.assertEqual(value["status"], "failed")
        self.assertTrue((self.directory / "cancel.json").exists())
        self.assertFalse((self.directory / "recording.json").exists())
        self.assertLess(clock.now, 1)

    def test_abort_acknowledges_cleanup_but_remains_failure(self):
        clock = Clock()
        self.info["status"] = "cancelled"; self.info["errors"] = ["cancelled"]
        self.write()
        value = capture.abort(self.directory, RuntimeError("transport lost"), cleanup_timeout=.2, clock=clock, sleep=clock.sleep)
        self.assertTrue(value["cleanupConfirmed"])
        self.assertEqual(value["status"], "failed")
        self.assertEqual(capture.read_json(self.directory / "recording.json")["status"], "cancelled")

    def test_record_success_with_fake_engine_checks_manifest_before_success(self):
        directory = self.parent / "driver-success"
        calls = []
        class Fake:
            def __init__(other, **kwargs):
                pass
            def execute(other, code):
                calls.append(code)
                request = capture.load_request(directory)
                fixture(directory, request)
                return {"success": True, "data": {"result": dict(schema=capture.SCHEMA,
                    runId=request["runId"], status="accepted", directory=str(directory), sessionId=80)}}
        result = capture.record(directory, [123456], client_factory=Fake, width=2, height=2,
                                include_introduction=False, wait_tap_hold_frames=2)
        self.assertTrue(result["valid"])
        self.assertEqual(len(calls), 1)
        self.assertEqual(capture.read_json(directory / "driver.json")["status"], "completed")
        self.assertFalse((directory / "cancel.json").exists())

    def test_new_output_rejects_assets_and_atomic_overwrite(self):
        forbidden = ROOT / "Assets" / ("offline-capture-" + self.request["runId"])
        with self.assertRaises(capture.CaptureError):
            capture.prepare(forbidden, [123456])
        self.assertFalse(forbidden.exists())
        path = self.parent / "exclusive.json"
        capture.atomic_json(path, {"sentinel": 1}, exclusive=True)
        with self.assertRaises(FileExistsError):
            capture.atomic_json(path, {"sentinel": 2}, exclusive=True)
        self.assertEqual(capture.read_json(path), {"sentinel": 1})

    def test_submission_exception_and_interrupt_fail_and_request_cleanup(self):
        for failure in (capture.McpError("nested failure"), KeyboardInterrupt()):
            path = self.parent / ("failure" if isinstance(failure, capture.McpError) else "interrupt")
            class Fake:
                def __init__(other, **kwargs):
                    pass
                def execute(other, code):
                    raise failure
            clock = Clock()
            with self.assertRaises(type(failure)):
                capture.record(path, [123456], client_factory=Fake, cleanup_timeout=.2, clock=clock, sleep=clock.sleep)
            value = capture.read_json(path / "driver.json")
            self.assertEqual(value["status"], "failed")
            self.assertFalse(value["cleanupConfirmed"])
            self.assertTrue((path / "cancel.json").exists())
            self.assertFalse((path / "recording.json").exists())


class TemplateContracts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = capture.TEMPLATE.read_text(encoding="utf-8")
        cls.rendered = cls.source.split("    // RENDERED:", 1)[1].split("    // EDITOR UPDATE:", 1)[0]
        cls.controls = cls.source.split("    // EDITOR UPDATE:", 1)[1]
        cls.cleanup = cls.source.split("// CLEANUP:", 1)[1].split("// LOADER:", 1)[0]
        cls.loader = cls.source.split("// LOADER:", 1)[1].split("    // PREFLIGHT:", 1)[0]

    def test_no_recursive_render_or_end_of_frame_stall(self):
        for forbidden in (".Render(", "LiveCaptureUtility", "WaitForEndOfFrame", "beginCameraRendering",
                          ".Advance(", ".Seek(", ".Restart(", "SetValue(", "BindingFlags", "GetField("):
            self.assertNotIn(forbidden, self.source)
        self.assertIn("RenderPipelineManager.endCameraRendering += rendered", self.source)
        self.assertIn("pixels.ReadPixels(", self.rendered)
        self.assertIn("finally { RenderTexture.active = previousActive; }", self.rendered)

    def test_render_callback_only_reads_and_queues(self):
        for forbidden in (".Continue(", ".PlayPause(", ".Stop(", "Destroy", ".Release(", "Finish(",
                          "EditorApplication.isPaused =", "targetTexture =", "endCameraRendering -=", "EditorApplication.update -="):
            body = self.rendered.replace("RequestFinish(", "EnqueueTerminal(")
            self.assertNotIn(forbidden, body)
        self.assertIn("tapPending = true", self.rendered)
        self.assertIn("resumePending = true", self.rendered)
        self.assertIn("session.IsWaitingForVoice", self.controls)
        self.assertIn("session.Continue()", self.controls)
        self.assertEqual(self.source.count("session.Continue()"), 1)
        self.assertIn('if (pending != null) { Finish("editor-update"); return; }', self.controls)

    def test_after_load_fps_and_pause_before_first_render(self):
        self.assertIn("session.LoadPreview(request)", self.loader)
        self.assertLess(self.loader.index("loader.MoveNext()"), self.loader.index("session.PlayPause()"))
        self.assertLess(self.loader.index("session.PlayPause()"), self.loader.index("Time.captureDeltaTime = 1f / fps"))
        self.assertLess(self.source.index("endCameraRendering += rendered"), self.source.index("session.StartCoroutine(LoadAndArm())"))
        self.assertIn("more = loader.MoveNext(); AttachTarget();", self.loader)
        self.assertNotRegex(self.source, r"Time[.]timeScale[ ]*=(?!=)")
        self.assertNotRegex(self.source, r"EditorApplication[.]isPaused[ ]*=(?!=)")
        self.assertIn("GraphicsFormat.R8G8B8A8_UNorm, 24", self.source)
        self.assertIn("if (!session.IsPaused || time != 0f || ptime != 0f)", self.rendered)

    def test_explicit_d24_stencil_contract_checks_support_and_actual_allocation(self):
        selection = "var depthStencilFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.D24_UNorm_S8_UInt;"
        support = "SystemInfo.IsFormatSupported(depthStencilFormat, UnityEngine.Experimental.Rendering.FormatUsage.Render)"
        assignment = "descriptor.depthStencilFormat = depthStencilFormat;"
        for expression in (selection, support, assignment, "bool targetCreated = target.Create();",
                           "!targetCreated", "target.depth != 24", "target.depthStencilFormat != depthStencilFormat",
                           "target.graphicsFormat != UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm",
                           "target.sRGB", "target.antiAliasing != 1"):
            self.assertIn(expression, self.source)
        self.assertLess(self.source.index(selection), self.source.index(support))
        self.assertLess(self.source.index(support), self.source.index("target = new RenderTexture(descriptor)"))
        self.assertLess(self.source.index("msaaSamples = 1, sRGB = false"), self.source.index(assignment))
        self.assertLess(self.source.index(assignment), self.source.index("target.Create()"))
        self.assertLess(self.source.index("target.Create()"), self.source.index("target.depthStencilFormat != depthStencilFormat"))
        self.assertLess(self.source.index("target.depthStencilFormat != depthStencilFormat"), self.source.index('new GameObject("Gacha capture " + runId)'))
        for detail in ('", color=" + target.graphicsFormat', '", depthBits=" + target.depth',
                       '", depthStencil=" + target.depthStencilFormat', '", sRGB=" + target.sRGB',
                       '", samples=" + target.antiAliasing'):
            self.assertIn(detail, self.source)
        self.assertIn('format = "R8G8B8A8_UNorm", depthBits = 24', self.source)

    def test_refuse_existing_owners_and_dirty_edit_scenes(self):
        for guard in (".isDirty", "GachaReplaySession.Active != null", "Gallop.Live.Director.instance != null",
                      "UmaAssetManager.LoadCoroutine != null", "ui.LiveTime", "AutoLiveSelect", "CavansInstance",
                      "LoadingProgressPanel", "PendingCapture", "FindObjectsOfTypeAll<GachaReplaySession>"):
            self.assertIn(guard, self.source)
        self.assertNotIn("EditorApplication.isPlaying =", self.source)
        self.assertNotIn("StopAllCoroutines", self.source)
        self.assertEqual(self.source.count("session.Stop()"), 1)
        self.assertIn("GachaReplayCatalog.Build", self.source)
        self.assertIn("GachaPreviewRequest.Single", self.source)
        self.assertIn("GachaPreviewRequest.Ten", self.source)
        for forbidden in ("UnityWebRequest", "DownloadAsset", ".FilePath", "Random.Range", "LoadScene("):
            self.assertNotIn(forbidden, self.source)

    def test_cleanup_detaches_and_restores_before_terminal(self):
        for expression in ("endCameraRendering -= rendered", "EditorApplication.update -= update",
                           "beforeAssemblyReload -= reload", "playModeStateChanged -= playMode",
                           "quitting -= quitting", "logMessageReceivedThreaded -= logged",
                           "session.PresentationCommand -= presentation", "camera.targetTexture = savedTarget",
                           "Time.captureDeltaTime = savedDelta", "Application.runInBackground = savedBackground",
                           "session.Stop()", "target.Release()", "frames?.Dispose()", "claim.Dispose()"):
            self.assertIn(expression, self.cleanup)
            self.assertLess(self.cleanup.index(expression), self.cleanup.index('WriteJson("recording.json", document)'))
        self.assertIn('next == "failed"', self.source)
        self.assertIn('finalStatus == "completed" && (!terminalComplete || failures.Count != 0)', self.cleanup)
        self.assertIn("wall.Elapsed.TotalSeconds >= timeout", self.controls)
        self.assertIn("wall.Elapsed.TotalSeconds - lastRenderWall >= stallTimeout", self.controls)

    def test_optional_offline_compile_checks_actual_engine_api(self):
        # Opt-in, compile ONLY with existing Unity assemblies. Never invoke Unity.exe or the bridge.
        base = os.environ.get("UMAVIEWER_OFFLINE_UNITY_DATA")
        if not base:
            self.skipTest("Set UMAVIEWER_OFFLINE_UNITY_DATA for compile-only API validation")
        base = Path(base)
        compiler = base / "MonoBleedingEdge/lib/mono/4.5/csc.exe"
        mono = base / "MonoBleedingEdge/bin/mono.exe"
        self.assertTrue(compiler.is_file() and mono.is_file(), "Offline compiler missing")
        refs = {}
        for folder in (base / "MonoBleedingEdge/lib/mono/4.5/Facades", base / "Managed", base / "Managed/UnityEngine", ROOT / "Library/ScriptAssemblies"):
            for path in folder.glob("*.dll"):
                refs[path.name] = path
        for path in (ROOT / "Library/PackageCache").glob("com.unity.nuget.newtonsoft-json*/Runtime/Newtonsoft.Json.dll"):
            refs[path.name] = path
        self.assertIn("umamusume.dll", refs)
        with tempfile.TemporaryDirectory(prefix="gacha-api-compile-") as temporary:
            work = Path(temporary)
            source = work / "Capture.cs"
            source.write_text("using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing UnityEngine;\nusing UnityEditor;\n"
                "public static class MCPDynamicCode { public static object Execute() {\n"
                + capture.render_source(work, "0" * 32) + "\n} }\n", encoding="utf-8")
            response = work / "compile.rsp"
            response.write_text("\n".join(["/nologo", "/target:library", "/langversion:latest", f'/out:"{work / "Capture.dll"}"']
                + [f'/r:"{path}"' for path in refs.values()] + [f'"{source}"']), encoding="utf-8")
            result = subprocess.run([str(mono), str(compiler), "@" + str(response)], cwd=ROOT,
                                    capture_output=True, text=True, timeout=90)
            self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
            self.assertTrue((work / "Capture.dll").is_file())


if __name__ == "__main__":
    unittest.main()
