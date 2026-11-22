#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Gallop.Live
{
    public sealed class LiveFrameRecorder : MonoBehaviour
    {
        private const string RequestKey = "UmaViewer.Fidelity.PendingCapture";

        [Serializable]
        public sealed class CaptureRequest
        {
            public string directory;
            public int frameCount;
            public int width;
            public int height;
            public int fps = 60;
            public int firstFrame;
        }

        [Serializable]
        public sealed class RecordingInfo
        {
            public string schema = "umaviewer-live-recording/v1";
            public string status = "recording";
            public string scope = "interval";
            public string error;
            public int firstFrame;
            public int requestedFrameCount;
            public int completedFrameCount;
            public int fps;
            public int width;
            public int height;
            public int musicId;
            public string stage;
            public float totalTime;
        }

        [Serializable]
        public sealed class FrameRecord
        {
            public string schema = "umaviewer-live-frame/v1";
            public int sequence;
            public int unityFrame;
            public float time;
            public float timelineTime;
            public string scene;
            public int musicId;
            public string stage;
            public string image;
            public int width;
            public int height;
            public string camera;
            public Vector3 cameraPosition;
            public Quaternion cameraRotation;
            public float fieldOfView;
            public string colorSpace;
            public bool hdr;
            public string captureMode;
            public string sourceFormat;
            public string readbackEncoding;
            public bool includesHud;
            public bool includesLyrics;
            public bool includesFade;
            public string[] characterNames;
            public Vector3[] characterPositions;
            public string[] validationErrors;
        }

        private sealed class AudioState
        {
            public AudioSource source;
            public bool wasPlaying;
        }

        public static string Status { get; private set; } = "Idle";
        private static LiveFrameRecorder _instance;
        private Director _director;
        private RecordingInfo _info;
        private StreamWriter _manifest;
        private string _directory;
        private int _lastUnityFrame = -1;
        private int _simulationFrame;
        private float _lastTime = -1;
        private float _savedTimeScale;
        private float _savedCaptureDelta;
        private bool _savedRunInBackground;
        private bool _savedAudioPause;
        private int _savedTargetFps;
        private int _savedVsync;
        private bool _savedSliderTouched;
        private bool _savedSliderOuted;
        private bool _savedSync;
        private bool _stateSaved;
        private bool _restored;
        private bool _timelineAdvanced;
        private readonly List<AudioState> _audio = new List<AudioState>();

        public static void Arm(string directory, int frameCount, int width, int height, int fps = 60, int firstFrame = 0)
        {
            ValidateRequest(directory, frameCount, width, height, fps, firstFrame);
            var request = new CaptureRequest { directory = directory, frameCount = frameCount,
                width = width, height = height, fps = fps, firstFrame = firstFrame };
            UnityEditor.SessionState.SetString(RequestKey, JsonUtility.ToJson(request));
            Status = "Armed for the next live";
        }

        public static void OnLiveStarted()
        {
            string json = UnityEditor.SessionState.GetString(RequestKey, "");
            if (string.IsNullOrEmpty(json)) return;
            UnityEditor.SessionState.EraseString(RequestKey);
            var request = JsonUtility.FromJson<CaptureRequest>(json);
            Begin(request.directory, request.frameCount, request.width, request.height, request.fps, request.firstFrame);
        }

        private static void ValidateRequest(string directory, int frameCount, int width, int height, int fps, int firstFrame)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("A recording directory is required.", nameof(directory));
            if (frameCount <= 0 || width <= 0 || height <= 0 || fps <= 0 || firstFrame < 0)
                throw new ArgumentOutOfRangeException(nameof(frameCount));
            if (Directory.Exists(directory)) throw new IOException("Use a new recording directory.");
        }

        public static void Begin(string directory, int frameCount, int width, int height, int fps = 60, int firstFrame = 0)
        {
            if (!Application.isPlaying) throw new InvalidOperationException("Enter Play mode before recording.");
            if (_instance != null) throw new InvalidOperationException("A frame recording is already running.");
            var director = Director.instance;
            if (director == null || !director._isLiveSetup || director._liveTimelineControl == null || director.sliderControl == null)
                throw new InvalidOperationException("A fully loaded live is required.");
            ValidateRequest(directory, frameCount, width, height, fps, firstFrame);
            if (director._liveCurrentTime > (float)firstFrame / fps + 0.0001f)
                throw new InvalidOperationException("The requested interval has already passed; start a fresh live.");
            if ((long)firstFrame + frameCount > Math.Ceiling((double)director.totalTime * fps))
                throw new ArgumentOutOfRangeException(nameof(frameCount), "The interval extends past the authored live duration.");

            Directory.CreateDirectory(directory);
            var recorder = new GameObject("LiveFrameRecorder").AddComponent<LiveFrameRecorder>();
            recorder._director = director;
            recorder._directory = Path.GetFullPath(directory);
            recorder._info = new RecordingInfo { firstFrame = firstFrame, requestedFrameCount = frameCount,
                fps = fps, width = width, height = height, musicId = director.live.MusicId,
                stage = director.live.BackGroundId, totalTime = director.totalTime };
            try
            {
                recorder.SaveState();
                recorder._manifest = new StreamWriter(Path.Combine(directory, "frames.jsonl")) { AutoFlush = true };
                recorder.WriteRecordingInfo();
                director._liveTimelineControl.AlterUpdate(director._liveCurrentTime);
                director._liveTimelineControl.AlterLateUpdate();
                director.sliderControl.is_Touched = false;
                director.sliderControl.is_Outed = false;
                director._syncTime = true;
                recorder._simulationFrame = Mathf.RoundToInt(director._liveCurrentTime * fps);
                Time.captureDeltaTime = 1f / fps;
                Time.timeScale = 1f;
                Application.runInBackground = true;
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                AudioListener.pause = true;
                _instance = recorder;
                Status = "Recording 0/" + frameCount;
                if (firstFrame == 0 && director._liveCurrentTime == 0f && !recorder.TryRecord())
                    throw new IOException("The initial live frame could not be captured.");
                recorder.StartCoroutine(recorder.Record());
            }
            catch (Exception exception)
            {
                recorder.Fail(exception);
                recorder.Restore();
                Destroy(recorder.gameObject);
                throw;
            }
        }

        private void SaveState()
        {
            _savedTimeScale = Time.timeScale;
            _savedCaptureDelta = Time.captureDeltaTime;
            _savedRunInBackground = Application.runInBackground;
            _savedAudioPause = AudioListener.pause;
            _savedTargetFps = Application.targetFrameRate;
            _savedVsync = QualitySettings.vSyncCount;
            _savedSliderTouched = _director.sliderControl.is_Touched;
            _savedSliderOuted = _director.sliderControl.is_Outed;
            _savedSync = _director._syncTime;
            _stateSaved = true;
            RememberAudio(_director.liveMusic);
            foreach (var vocal in _director.liveVocal) RememberAudio(vocal);
        }

        private void RememberAudio(UmaViewerAudio.CuteAudioSource group)
        {
            if (group?.sourceList == null) return;
            foreach (var source in group.sourceList)
                if (source != null && !_audio.Exists(saved => saved.source == source))
                    _audio.Add(new AudioState { source = source, wasPlaying = source.isPlaying });
        }

        public static bool TryAdvanceTime(Director director, out float time)
        {
            var recorder = _instance;
            time = 0f;
            if (recorder == null || recorder._restored || recorder._director != director) return false;
            recorder._simulationFrame++;
            time = (float)((double)recorder._simulationFrame / recorder._info.fps);
            recorder._timelineAdvanced = true;
            return true;
        }

        public static void Cancel()
        {
            // An armed request owns future startup even before a recorder instance exists.
            UnityEditor.SessionState.EraseString(RequestKey);
            if (_instance == null) { Status = "Cancelled"; return; }
            var recorder = _instance;
            recorder._info.status = "cancelled";
            Status = "Cancelled";
            recorder.Restore();
            Destroy(recorder.gameObject);
        }

        private IEnumerator Record()
        {
            try
            {
                while (_info.completedFrameCount < _info.requestedFrameCount)
                {
                    yield return new WaitForEndOfFrame();
                    if (_director == null) { Fail(new InvalidOperationException("Live ended before capture.")); yield break; }
                    if (Time.frameCount == _lastUnityFrame) continue;
                    if (_director._liveCurrentTime * _info.fps < _info.firstFrame - 0.01f) continue;
                    if (!TryRecord()) yield break;
                    Status = "Recording " + _info.completedFrameCount + "/" + _info.requestedFrameCount;
                }
                _info.status = "completed";
                Status = "Completed " + _info.completedFrameCount + " frames: " + _directory;
                UnityEditor.EditorApplication.isPaused = true;
            }
            finally
            {
                Restore();
                Destroy(gameObject);
            }
        }

        private bool TryRecord()
        {
            try
            {
                if (_director == null || !_director._isLiveSetup)
                    throw new InvalidOperationException("The live ended during capture.");
                if (_lastUnityFrame >= 0 && Time.frameCount != _lastUnityFrame + 1)
                    throw new InvalidOperationException("A rendered frame was skipped.");
                float time = _director._liveCurrentTime;
                var timeline = _director._liveTimelineControl;
                int index = _info.completedFrameCount;
                double expected = (double)(_info.firstFrame + index) / _info.fps;
                if (Math.Abs(time - expected) > 0.0001 || Mathf.Abs(timeline.currentLiveTime - time) > 0.0001f)
                    throw new InvalidOperationException("Capture, Director and timeline clocks disagree.");
                if (_lastTime >= 0 && Mathf.Abs(time - _lastTime - Time.captureDeltaTime) > 0.0001f)
                    throw new InvalidOperationException("The show did not advance by one capture step.");
                var camera = LiveCaptureUtility.FindLiveCamera();
                if (camera == null) throw new InvalidOperationException("No live camera for this frame.");
                var descriptor = LiveCaptureUtility.CreateCaptureDescriptor(camera, _info.width, _info.height);

                string filename = "frame_" + index.ToString("D06") + ".png";
                LiveCaptureUtility.RenderToPng(camera, _info.width, _info.height, Path.Combine(_directory, filename),
                    LiveCaptureUtility.Options.StageWithFade);
                var names = new string[_director.CharaContainerScript.Count];
                var positions = new Vector3[names.Length];
                for (int i = 0; i < names.Length; i++)
                {
                    var character = _director.CharaContainerScript[i];
                    if (character == null) throw new InvalidOperationException("A reference character is missing.");
                    names[i] = character.name;
                    positions[i] = character.transform.position;
                }
                var record = new FrameRecord
                {
                    sequence = index, unityFrame = Time.frameCount, time = time,
                    timelineTime = timeline.currentLiveTime, scene = _director.gameObject.scene.name,
                    musicId = _director.live.MusicId, stage = _director.live.BackGroundId,
                    image = filename, width = _info.width, height = _info.height,
                    camera = camera.name, cameraPosition = camera.transform.position,
                    cameraRotation = camera.transform.rotation, fieldOfView = camera.fieldOfView,
                    colorSpace = QualitySettings.activeColorSpace.ToString(),
                    hdr = GraphicsFormatUtility.IsIEEE754Format(descriptor.graphicsFormat)
                        || descriptor.graphicsFormat == GraphicsFormat.B10G11R11_UFloatPack32,
                    captureMode = "fixed-step-camera", sourceFormat = descriptor.graphicsFormat.ToString(),
                    readbackEncoding = "sRGB", includesHud = false, includesLyrics = false, includesFade = true,
                    characterNames = names, characterPositions = positions, validationErrors = Array.Empty<string>()
                };
                _manifest.WriteLine(JsonUtility.ToJson(record));
                _info.completedFrameCount++;
                _lastTime = time;
                _lastUnityFrame = Time.frameCount;
                return true;
            }
            catch (Exception exception) { Fail(exception); return false; }
        }

        private void Fail(Exception exception)
        {
            if (_info != null) { _info.status = "failed"; _info.error = exception.Message; }
            Status = "Failed: " + exception.Message;
            Debug.LogError("[LiveFrameRecorder] " + exception);
        }

        private void WriteRecordingInfo()
        {
            if (_info != null) File.WriteAllText(Path.Combine(_directory, "recording.json"), JsonUtility.ToJson(_info, true));
        }

        private void Restore()
        {
            if (_restored) return;
            _restored = true;
            try { _manifest?.Dispose(); }
            catch (Exception exception) { Fail(exception); }
            finally
            {
                _manifest = null;
                if (_instance == this) _instance = null;
                if (_stateSaved)
                {
                    Time.timeScale = _savedTimeScale;
                    Time.captureDeltaTime = _savedCaptureDelta;
                    Application.runInBackground = _savedRunInBackground;
                    Application.targetFrameRate = _savedTargetFps;
                    QualitySettings.vSyncCount = _savedVsync;
                    try
                    {
                        if (_director != null && _director._isLiveSetup)
                        {
                            if (_timelineAdvanced)
                            {
                                foreach (var saved in _audio)
                                {
                                    var source = saved.source;
                                    if (source == null || source.clip == null) continue;
                                    float t = Mathf.Clamp(_director._liveCurrentTime, 0f,
                                        Mathf.Max(0f, source.clip.length - 1f / source.clip.frequency));
                                    source.time = t;
                                    if (saved.wasPlaying && !source.isPlaying) { source.Play(); source.time = t; }
                                }
                            }
                            _director._syncTime = _savedSync;
                            if (_director.sliderControl != null)
                            {
                                _director.sliderControl.is_Touched = _savedSliderTouched;
                                _director.sliderControl.is_Outed = _savedSliderOuted;
                            }
                            if (_director.UI != null) _director.UI.ProgressBar.SetValueWithoutNotify(_director._liveCurrentTime / _director.totalTime);
                        }
                    }
                    catch (Exception exception) { Fail(exception); }
                    finally { AudioListener.pause = _savedAudioPause; }
                }
                if (_info != null && _info.status == "recording") _info.status = "cancelled";
                try { WriteRecordingInfo(); }
                catch (Exception exception) { Fail(exception); }
            }
        }

        private void OnDestroy() { Restore(); }
    }
}
#endif
