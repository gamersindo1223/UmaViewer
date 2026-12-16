#if UNITY_EDITOR
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Realtime observes the listener. Fixed export asks Unity to mix one exact block per picture.
    public sealed class LiveRehearsalCapture : MonoBehaviour
    {
        const int Fps = 30;
        int width, height;
        public static string FixedOutput;
        public static string FixedEncoder;
        public static int[] FixedSamples;
        int[] samples;
        System.Diagnostics.Process encoder;
        internal static Director FixedOwner { get; private set; }
        internal static float FrameTime => frame / (float)Fps;
        static int frame;
        readonly object audioLock = new object();
        FileStream audio;
        byte[] bytes;
        int channels;
        double firstDsp;
        string folder;
        int rate;
        bool offline;
        float savedDelta;
        Task pending = Task.CompletedTask;
        byte[] pixels;

        internal static void BeginFixed(Director director)
        {
            if (!Config.LocalRehearsal || string.IsNullOrEmpty(FixedOutput)) return;
            string output = FixedOutput;
            FixedOutput = null;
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
            capture.samples = FixedSamples;
            FixedSamples = null;
            capture.channels = 2;
            FixedOwner = director;
            frame = 0;
            try { capture.Open(director,output); }
            catch { capture.Close(); throw; }
        }

        public static bool Begin(Director director, string output)
        {
            if (!Config.LocalRehearsal || !Application.isPlaying || !Directory.Exists(output)) return false;
            var listener = FindObjectOfType<AudioListener>();
            if (!listener || !listener.isActiveAndEnabled) return false;
            if (listener.GetComponent<LiveRehearsalCapture>()) return true;
            listener.gameObject.AddComponent<LiveRehearsalCapture>().Open(director,output);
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
                encoder = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                    FileName = exe, WorkingDirectory = folder, UseShellExecute = false,
                    RedirectStandardInput = true, CreateNoWindow = true,
                    Arguments = $"-nostdin -loglevel error -f rawvideo -pix_fmt rgba -s {width}x{height} -r {Fps} -i pipe:0 " +
                        "-pix_fmt yuv420p -c:v libx264 -threads 4 -preset veryfast -crf 16 -maxrate 16M -bufsize 32M -bf 0 -g 30 -n picture.mp4"
                });
                if (encoder == null) throw new IOException("Could not start FFmpeg");
            }
            audio = new FileStream(Path.Combine(output,"mix.f32"), FileMode.CreateNew, FileAccess.Write, FileShare.Read, 65536);
            StartCoroutine(Frames(director));
        }

        void OnAudioFilterRead(float[] data, int count)
        {
            lock (audioLock)
            {
                if (audio == null || offline) return;
                if (channels == 0) { channels = count; firstDsp = AudioSettings.dspTime; }
                int size = data.Length * sizeof(float);
                if (bytes == null || bytes.Length != size) bytes = new byte[size];
                Buffer.BlockCopy(data, 0, bytes, 0, size);
                audio.Write(bytes, 0, size);
            }
        }

        void MixFrame()
        {
            int count = AudioRenderer.GetSampleCountForCaptureFrame() * channels;
            using var data = new NativeArray<float>(count,Allocator.Temp);
            if (count == 0 || !AudioRenderer.Render(data)) throw new IOException("Missing offline audio block.");
            if (bytes == null || bytes.Length != count*sizeof(float)) bytes = new byte[count*sizeof(float)];
            data.Reinterpret<byte>(sizeof(float)).CopyTo(bytes);
            audio.Write(bytes,0,bytes.Length);
        }

        IEnumerator Frames(Director director)
        {
            var end = new WaitForEndOfFrame();
            pixels = new byte[checked(width*height*4)];
            var full = new RenderTexture(width,height,0,RenderTextureFormat.ARGB32);
            if (encoder == null) Directory.CreateDirectory(Path.Combine(folder,"frames"));
            AsyncGPUReadbackRequest previous = default;
            string lastStamp = null;
            int lastId = 0;
            try
            {
                float next = 0;
                while (director)
                {
                    yield return end;
                    if (!director || !director._isLiveSetup) break;
                    float time = director._liveCurrentTime;
                    if (offline) MixFrame();
                    if (lastStamp != null)
                    {
                        Write(previous,lastId,lastStamp);
                        lastStamp = null;
                    }
                    if (samples != null && Array.IndexOf(samples, frame) < 0) { frame++; continue; }
                    if (!offline && time < next) continue;
                    next = time + 1f / 20;
                    var source = director.liveMusic.sourceList[0];
                    lastId = Time.frameCount;
                    var active = RenderTexture.active;
                    try
                    {
                        ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
                        previous = AsyncGPUReadback.Request(full,0,TextureFormat.RGBA32);
                    }
                    finally { RenderTexture.active = active; }
                    lastStamp = string.Format(CultureInfo.InvariantCulture, "{0},{1:R},{2:R},{3:R}\n",
                        lastId,time,source.time,offline ? FrameTime : AudioSettings.dspTime);
                    if (offline) frame++;
                }
            }
            finally
            {
                try
                {
                    if (lastStamp != null) Write(previous,lastId,lastStamp);
                    pending.GetAwaiter().GetResult();
                }
                finally { Destroy(full); Close(); }
            }
        }

        void Write(AsyncGPUReadbackRequest request, int id, string stamp)
        {
            // Let the GPU copy the previous frame while Unity prepares the next one.
            if (!request.done) request.WaitForCompletion();
            if (request.hasError) throw new IOException("Game view readback failed at " + id);
            pending.GetAwaiter().GetResult();
            request.GetData<byte>().CopyTo(pixels);
            pending = Task.Run(() =>
            {
                if (encoder != null) encoder.StandardInput.BaseStream.Write(pixels,0,pixels.Length);
                else
                {
                    var format = UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
                    File.WriteAllBytes(Path.Combine(folder,"frames",id+".jpg"),ImageConversion.EncodeArrayToJPG(pixels,format,(uint)width,(uint)height,0,92));
                }
                File.AppendAllText(Path.Combine(folder,"frames.csv"),stamp);
            });
        }

        void OnDisable() => Close();
        void Close()
        {
            lock (audioLock)
            {
                if (audio == null && !offline) return;
                audio?.Dispose(); audio = null;
            }
            if (offline)
            {
                AudioRenderer.Stop();
                Time.captureDeltaTime = savedDelta;
                FixedOwner = null;
                offline = false;
                if (encoder != null)
                {
                    using (encoder)
                    {
                        try { pending.GetAwaiter().GetResult(); }
                        finally { encoder.StandardInput.Close(); }
                        if (!encoder.WaitForExit(30000) || encoder.ExitCode != 0)
                            throw new IOException("Could not finalize recorded video");
                    }
                }
                File.WriteAllText(Path.Combine(folder,"fixed-fps.txt"), Fps.ToString());
            }
            File.WriteAllText(Path.Combine(folder,"mix.csv"),string.Format(CultureInfo.InvariantCulture,
                "{0},{1},{2:R}",rate,channels,firstDsp));
        }
    }
}
#endif
