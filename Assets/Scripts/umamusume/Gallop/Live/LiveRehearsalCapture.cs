#if UNITY_EDITOR
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Gallop.Live
{
    // Record the Game view and final listener mix without taking ownership of either clock.
    public sealed class LiveRehearsalCapture : MonoBehaviour
    {
        readonly object audioLock = new object();
        FileStream audio;
        byte[] bytes;
        int channels;
        double firstDsp;
        string folder;
        int rate;

        public static bool Begin(Director director, string output)
        {
            if (!Config.LocalRehearsal || !Application.isPlaying || !Directory.Exists(output)) return false;
            var listener = FindObjectOfType<AudioListener>();
            if (!listener || !listener.isActiveAndEnabled) return false;
            if (listener.GetComponent<LiveRehearsalCapture>()) return true;
            var capture = listener.gameObject.AddComponent<LiveRehearsalCapture>();
            capture.folder = output;
            capture.rate = AudioSettings.outputSampleRate;
            capture.audio = new FileStream(Path.Combine(output,"mix.f32"), FileMode.CreateNew, FileAccess.Write, FileShare.Read, 65536);
            capture.StartCoroutine(capture.Frames(director));
            return true;
        }

        void OnAudioFilterRead(float[] data, int count)
        {
            lock (audioLock)
            {
                if (audio == null) return;
                if (channels == 0) { channels = count; firstDsp = AudioSettings.dspTime; }
                int size = data.Length * sizeof(float);
                if (bytes == null || bytes.Length != size) bytes = new byte[size];
                Buffer.BlockCopy(data, 0, bytes, 0, size);
                audio.Write(bytes, 0, size);
            }
        }

        IEnumerator Frames(Director director)
        {
            var end = new WaitForEndOfFrame();
            var full = new RenderTexture(Screen.width, Screen.height, 0);
            var small = new RenderTexture(1280, 720, 0);
            var tex = new Texture2D(small.width, small.height, TextureFormat.RGB24, false);
            var rect = new Rect(0, 0, small.width, small.height);
            var imageDir = Path.Combine(folder,"frames");
            Directory.CreateDirectory(imageDir);
            var pending = System.Threading.Tasks.Task.CompletedTask;
            var format = tex.graphicsFormat;
            var pixels = new byte[tex.GetRawTextureData<byte>().Length];
            try
            {
                float next = 0;
                while (director)
                {
                    yield return end;
                    if (!director || !director._isLiveSetup) break;
                    float time = director._liveCurrentTime;
                    if (time < next) continue;
                    next = time + 1f / 20;
                    var source = director.liveMusic.sourceList[0];
                    var stamp = string.Format(CultureInfo.InvariantCulture, "{0},{1:R},{2:R},{3:R}\n",
                        Time.frameCount, time, source.time, AudioSettings.dspTime);
                    var previous = RenderTexture.active;
                    try
                    {
                        ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
                        Graphics.Blit(full, small);
                        RenderTexture.active = small;
                        tex.ReadPixels(rect, 0, 0, false);
                    }
                    finally { RenderTexture.active = previous; }
                    // Single bounded buffer: overlap JPEG work with the next render, never queue a song in RAM.
                    pending.GetAwaiter().GetResult();
                    tex.GetRawTextureData<byte>().CopyTo(pixels);
                    string file = Path.Combine(imageDir, Time.frameCount + ".jpg");
                    pending = System.Threading.Tasks.Task.Run(() =>
                    {
                        File.WriteAllBytes(file,ImageConversion.EncodeArrayToJPG(pixels,format,1280,720,0,92));
                        File.AppendAllText(Path.Combine(folder,"frames.csv"),stamp);
                    });
                }
            }
            finally
            {
                Destroy(tex); Destroy(full); Destroy(small);
                Close();
                pending.GetAwaiter().GetResult();
            }
        }

        void OnDisable() => Close();
        void Close()
        {
            lock (audioLock)
            {
                if (audio == null) return;
                audio.Dispose(); audio = null;
                File.WriteAllText(Path.Combine(folder,"mix.csv"),string.Format(CultureInfo.InvariantCulture,
                    "{0},{1},{2:R}",rate,channels,firstDsp));
            }
        }
    }
}
#endif
