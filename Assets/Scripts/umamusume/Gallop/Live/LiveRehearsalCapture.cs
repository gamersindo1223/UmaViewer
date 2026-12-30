using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    public readonly struct StandaloneRecordRequest
    {
        public readonly int MusicId;
        public readonly string OutputDir;
        public readonly string FfmpegPath;
        public readonly float MaxSeconds;

        public StandaloneRecordRequest(int musicId, string outputDir, string ffmpegPath, float maxSeconds)
        {
            MusicId = musicId;
            OutputDir = outputDir;
            FfmpegPath = ffmpegPath;
            MaxSeconds = maxSeconds;
        }
    }

    // Realtime observes the listener. Fixed export asks Unity to mix one exact block per picture.
    public sealed class LiveRehearsalCapture : MonoBehaviour
    {
        const int Fps = 30;
        static readonly int[] StandaloneRefFrames = { 60, 150, 900, 2100 };

        int width, height;
        public static string FixedOutput;
        public static string FixedEncoder;
        public static int[] FixedSamples;
        static bool standaloneArmed;
        static float standaloneMaxSeconds;
        static LiveRehearsalCapture activeCapture;

        int[] samples;
        System.Diagnostics.Process encoder;
        internal static Director FixedOwner { get; private set; }
        internal static bool IsStandaloneArmed => standaloneArmed;
        internal static float FrameTime => frame / (float)Fps;
        static int frame;
        readonly object audioLock = new object();
        FileStream audioFile;
        byte[] bytes;
        int channels;
        double firstDsp;
        string folder;
        int rate;
        bool offline;
        bool standaloneSession;
        bool finished;
        float savedDelta;
        float maxSeconds;
        int writtenFrames;
        Task pending = Task.CompletedTask;
        byte[] pixels;
        RenderTexture captureRt;
        AsyncGPUReadbackRequest pendingReadback;
        string pendingStamp;
        int pendingId;
        bool hasPendingReadback;
        Coroutine captureLoop;

        public static bool TryParseStandaloneArgs(IReadOnlyList<string> args, out StandaloneRecordRequest request, out string error)
        {
            request = default;
            error = null;
            if (args == null) return false;
            int? musicId = null;
            string outDir = null;
            string ffmpeg = null;
            float maxSec = 0f;
            bool sawAny = false;

            for (int i = 0; i < args.Count; i++)
            {
                string arg = args[i];
                if (string.Equals(arg, "--record-live", StringComparison.Ordinal))
                {
                    sawAny = true;
                    if (i + 1 >= args.Count || !int.TryParse(args[++i], NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id <= 0)
                    { error = "Expected positive integer after --record-live."; return false; }
                    musicId = id;
                }
                else if (string.Equals(arg, "--record-out", StringComparison.Ordinal))
                {
                    sawAny = true;
                    if (i + 1 >= args.Count) { error = "Expected rooted directory path after --record-out."; return false; }
                    outDir = args[++i];
                }
                else if (string.Equals(arg, "--record-ffmpeg", StringComparison.Ordinal))
                {
                    sawAny = true;
                    if (i + 1 >= args.Count) { error = "Expected rooted path to ffmpeg.exe after --record-ffmpeg."; return false; }
                    ffmpeg = args[++i];
                }
                else if (string.Equals(arg, "--record-seconds", StringComparison.Ordinal))
                {
                    sawAny = true;
                    if (i + 1 >= args.Count || !float.TryParse(args[++i], NumberStyles.Float, CultureInfo.InvariantCulture, out float sec) || !(sec > 0f))
                    { error = "Expected positive seconds after --record-seconds."; return false; }
                    maxSec = sec;
                }
            }

            if (!sawAny) return false;
            if (!musicId.HasValue || string.IsNullOrWhiteSpace(outDir) || string.IsNullOrWhiteSpace(ffmpeg))
            {
                error = "Standalone recording requires --record-live <id>, --record-out <dir>, and --record-ffmpeg <ffmpeg.exe>.";
                return false;
            }
            if (!Path.IsPathRooted(outDir))
            {
                error = "--record-out must be an absolute directory path.";
                return false;
            }
            if (!Path.IsPathRooted(ffmpeg) || !File.Exists(ffmpeg) || !string.Equals(Path.GetFileName(ffmpeg), "ffmpeg.exe", StringComparison.OrdinalIgnoreCase))
            {
                error = "--record-ffmpeg must point to an existing ffmpeg.exe.";
                return false;
            }
            Directory.CreateDirectory(outDir);
            if (File.Exists(Path.Combine(outDir, "picture.mp4")) || File.Exists(Path.Combine(outDir, "mix.f32")))
            {
                error = "--record-out must be a fresh folder without existing picture.mp4 or mix.f32.";
                return false;
            }
            request = new StandaloneRecordRequest(musicId.Value, Path.GetFullPath(outDir), Path.GetFullPath(ffmpeg), maxSec);
            return true;
        }

        public static void ArmStandalone(StandaloneRecordRequest request)
        {
            standaloneArmed = true;
            standaloneMaxSeconds = request.MaxSeconds;
            FixedOutput = request.OutputDir;
            FixedEncoder = request.FfmpegPath;
            FixedSamples = null;
            Debug.Log($"[Record] Armed standalone 30fps capture: live={request.MusicId} out={request.OutputDir} maxSeconds={request.MaxSeconds:F2}");
        }

        internal static bool ShouldStop(Director director)
        {
            if (director == null || FixedOwner != director || activeCapture == null) return false;
            return activeCapture.maxSeconds > 0f && director._liveCurrentTime >= activeCapture.maxSeconds;
        }

        internal static bool FinishOwner(Director director)
        {
            if (director == null || FixedOwner != director || activeCapture == null) return false;
            var capture = activeCapture;
            bool quit = capture.standaloneSession;
            capture.FinalizeRecording(director);
            return quit;
        }

        static bool IsLocalRehearsal =>
#if UNITY_EDITOR
            Config.LocalRehearsal;
#else
            false;
#endif

        internal static void BeginFixed(Director director)
        {
            bool standalone = standaloneArmed;
            if ((!IsLocalRehearsal && !standalone) || string.IsNullOrEmpty(FixedOutput)) return;
            string output = FixedOutput;
            FixedOutput = null;
            standaloneArmed = false;
            float limit = standalone ? standaloneMaxSeconds : 0f;
            standaloneMaxSeconds = 0f;

            if (!Directory.Exists(output) || AudioSettings.speakerMode != AudioSpeakerMode.Stereo)
                throw new InvalidOperationException("Fixed rehearsal needs a private output and stereo mixer.");
            var capture = director.gameObject.AddComponent<LiveRehearsalCapture>();
            capture.savedDelta = Time.captureDeltaTime;
            Time.captureFramerate = Fps;
            if (!AudioRenderer.Start())
            {
                Time.captureDeltaTime = capture.savedDelta;
                throw new InvalidOperationException("Unity offline audio renderer unavailable.");
            }
            capture.offline = true;
            capture.standaloneSession = standalone;
            capture.maxSeconds = limit;
            capture.samples = FixedSamples;
            FixedSamples = null;
            capture.channels = 2;
            FixedOwner = director;
            activeCapture = capture;
            frame = 0;

            if (standalone && director.HasVrmActors)
            {
                foreach (var vrm in director.VrmActors)
                    if (vrm != null && !vrm.IsDisposed) vrm.MonitorSprings(checkSkirt: true);
            }

            try { capture.Open(director, output); }
            catch { capture.Close(); throw; }
        }

        public static bool Begin(Director director, string output)
        {
            if (!IsLocalRehearsal || !Application.isPlaying || !Directory.Exists(output)) return false;
            var listener = FindObjectOfType<AudioListener>();
            if (!listener || !listener.isActiveAndEnabled) return false;
            if (listener.GetComponent<LiveRehearsalCapture>()) return true;
            listener.gameObject.AddComponent<LiveRehearsalCapture>().Open(director, output);
            return true;
        }

        void Open(Director director, string output)
        {
            folder = output;
            rate = AudioSettings.outputSampleRate;
            width = Screen.width; height = Screen.height;
            if (offline && !string.IsNullOrEmpty(FixedEncoder))
            {
                var exe = FixedEncoder;
                FixedEncoder = null;
                if (!Path.IsPathRooted(exe) || !File.Exists(exe) || !string.Equals(Path.GetFileName(exe), "ffmpeg.exe", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Expected the installed FFmpeg executable.");
                // exFAT can reserve a whole MiB per JPEG. Bound the video size and carry
                // the actual Game-view pixels straight into the encoder instead.
                encoder = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = exe,
                    WorkingDirectory = folder,
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    CreateNoWindow = true,
                    Arguments = $"-nostdin -loglevel error -f rawvideo -pix_fmt rgba -s {width}x{height} -r {Fps} -i pipe:0 " +
                        "-pix_fmt yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 16 -maxrate 16M -bufsize 32M -bf 0 -g 30 -n picture.mp4"
                });
                if (encoder == null) throw new IOException("Could not start FFmpeg");
                Debug.Log($"[Record] Started FFmpeg {width}x{height}@{Fps}fps rate={rate}Hz live={director.live.MusicId} totalTime={director.totalTime:F3}s");
            }
            audioFile = new FileStream(Path.Combine(output, "mix.f32"), FileMode.CreateNew, FileAccess.Write, FileShare.Read, 65536);
            captureLoop = StartCoroutine(Frames(director));
        }

        void OnAudioFilterRead(float[] data, int count)
        {
            lock (audioLock)
            {
                if (audioFile == null || offline) return;
                if (channels == 0) { channels = count; firstDsp = AudioSettings.dspTime; }
                int size = data.Length * sizeof(float);
                if (bytes == null || bytes.Length != size) bytes = new byte[size];
                Buffer.BlockCopy(data, 0, bytes, 0, size);
                audioFile.Write(bytes, 0, size);
            }
        }

        void MixFrame()
        {
            int count = AudioRenderer.GetSampleCountForCaptureFrame() * channels;
            using var data = new NativeArray<float>(count, Allocator.Temp);
            if (count == 0 || !AudioRenderer.Render(data)) throw new IOException("Missing offline audio block.");
            if (bytes == null || bytes.Length != count * sizeof(float)) bytes = new byte[count * sizeof(float)];
            data.Reinterpret<byte>(sizeof(float)).CopyTo(bytes);
            audioFile.Write(bytes, 0, bytes.Length);
        }

        IEnumerator Frames(Director director)
        {
            var end = new WaitForEndOfFrame();
            pixels = new byte[checked(width * height * 4)];
            captureRt = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
            if (encoder == null) Directory.CreateDirectory(Path.Combine(folder, "frames"));
            try
            {
                float next = 0;
                while (director && !finished)
                {
                    yield return end;
                    if (!director || !director._isLiveSetup || finished) break;
                    float time = director._liveCurrentTime;
                    if (offline) MixFrame();
                    FlushPendingReadback();
                    if (samples != null && Array.IndexOf(samples, frame) < 0) { frame++; continue; }
                    if (!offline && time < next) continue;
                    next = time + 1f / 20;
                    float musicTime = (director.liveMusic?.sourceList != null && director.liveMusic.sourceList.Count > 0 && director.liveMusic.sourceList[0])
                        ? director.liveMusic.sourceList[0].time : time;
                    pendingId = Time.frameCount;
                    var active = RenderTexture.active;
                    try
                    {
                        ScreenCapture.CaptureScreenshotIntoRenderTexture(captureRt);
                        pendingReadback = AsyncGPUReadback.Request(captureRt, 0, TextureFormat.RGBA32);
                        hasPendingReadback = true;
                    }
                    finally { RenderTexture.active = active; }
                    if (standaloneSession && Array.IndexOf(StandaloneRefFrames, frame) >= 0)
                        ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"ref-{frame:D5}.png"));
                    pendingStamp = string.Format(CultureInfo.InvariantCulture, "{0},{1:R},{2:R},{3:R}\n",
                        pendingId, time, musicTime, offline ? FrameTime : AudioSettings.dspTime);
                    if (offline)
                    {
                        frame++;
                        if (standaloneSession && frame % 300 == 0)
                            Debug.Log($"[Record] Progress frame={frame} t={time:F2}s/{director.totalTime:F2}s");
                    }
                }
            }
            finally
            {
                try
                {
                    FlushPendingReadback();
                    pending.GetAwaiter().GetResult();
                }
                finally
                {
                    if (captureRt) { Destroy(captureRt); captureRt = null; }
                    Close();
                }
            }
        }

        void FlushPendingReadback()
        {
            if (!hasPendingReadback || pendingStamp == null) return;
            var request = pendingReadback;
            int id = pendingId;
            string stamp = pendingStamp;
            hasPendingReadback = false;
            pendingStamp = null;
            Write(request, id, stamp);
        }

        void Write(AsyncGPUReadbackRequest request, int id, string stamp)
        {
            // Let the GPU copy the previous frame while Unity prepares the next one.
            if (!request.done) request.WaitForCompletion();
            if (request.hasError) throw new IOException("Game view readback failed at " + id);
            pending.GetAwaiter().GetResult();
            request.GetData<byte>().CopyTo(pixels);
            writtenFrames++;
            pending = Task.Run(() =>
            {
                if (encoder != null) encoder.StandardInput.BaseStream.Write(pixels, 0, pixels.Length);
                else
                {
                    var format = UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
                    File.WriteAllBytes(Path.Combine(folder, "frames", id + ".jpg"), ImageConversion.EncodeArrayToJPG(pixels, format, (uint)width, (uint)height, 0, 92));
                }
                File.AppendAllText(Path.Combine(folder, "frames.csv"), stamp);
            });
        }

        void FinalizeRecording(Director director)
        {
            if (finished) return;
            finished = true;
            if (captureLoop != null) { StopCoroutine(captureLoop); captureLoop = null; }

            if (standaloneSession && director != null && director.HasVrmActors)
            {
                var sb = new StringBuilder();
                sb.Append("{\"musicId\":").Append(director.live.MusicId)
                  .Append(",\"totalTime\":").Append(director.totalTime.ToString("F3", CultureInfo.InvariantCulture))
                  .Append(",\"endTime\":").Append(director._liveCurrentTime.ToString("F3", CultureInfo.InvariantCulture))
                  .Append(",\"frames\":").Append(frame)
                  .Append(",\"actors\":[");
                bool first = true;
                foreach (var vrm in director.VrmActors)
                {
                    if (vrm == null || vrm.IsDisposed) continue;
                    vrm.ReportSprings(expectedTransport: 0);
                    if (!first) sb.Append(',');
                    first = false;
                    sb.Append(vrm.BuildTelemetryJson());
                }
                sb.Append("]}");
                File.WriteAllText(Path.Combine(folder, "vrm_report.json"), sb.ToString());
            }

            try
            {
                FlushPendingReadback();
                pending.GetAwaiter().GetResult();
            }
            finally
            {
                if (captureRt) { Destroy(captureRt); captureRt = null; }
                Close();
            }

            if (standaloneSession && director != null)
            {
                string summary = string.Format(CultureInfo.InvariantCulture,
                    "{{\"musicId\":{0},\"width\":{1},\"height\":{2},\"fps\":{3},\"sampleRate\":{4},\"channels\":{5},\"frames\":{6},\"writtenFrames\":{7},\"endTime\":{8:F3},\"totalTime\":{9:F3},\"vrmCount\":{10}}}",
                    director.live.MusicId, width, height, Fps, rate, channels, frame, writtenFrames,
                    director._liveCurrentTime, director.totalTime, director.VrmActors.Count);
                File.WriteAllText(Path.Combine(folder, "record_summary.json"), summary);
                Debug.Log($"[Record] Complete: {summary}");
            }
        }

        void OnDisable() => Close();
        void Close()
        {
            lock (audioLock)
            {
                if (audioFile == null && !offline) return;
                audioFile?.Dispose(); audioFile = null;
            }
            if (offline)
            {
                AudioRenderer.Stop();
                Time.captureDeltaTime = savedDelta;
                if (activeCapture == this) activeCapture = null;
                FixedOwner = null;
                offline = false;
                if (encoder != null)
                {
                    using (encoder)
                    {
                        try { pending.GetAwaiter().GetResult(); }
                        finally { encoder.StandardInput.Close(); }
                        if (!encoder.WaitForExit(60000) || encoder.ExitCode != 0)
                            throw new IOException("Could not finalize recorded video");
                    }
                    encoder = null;
                }
                File.WriteAllText(Path.Combine(folder, "fixed-fps.txt"), Fps.ToString());
            }
            File.WriteAllText(Path.Combine(folder, "mix.csv"), string.Format(CultureInfo.InvariantCulture,
                "{0},{1},{2:R}", rate, channels, firstDsp));
        }
    }
}
