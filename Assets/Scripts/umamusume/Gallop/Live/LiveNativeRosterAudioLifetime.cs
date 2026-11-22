using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Lifetime of only the streams/clips created for one exact native bank.
    /// Scene teardown destroys the root; it never changes cached source assets.</summary>
    public sealed class LiveNativeRosterAudioLifetime : MonoBehaviour
    {
        readonly List<AudioClip> clips = new List<AudioClip>();
        readonly List<IDisposable> streams = new List<IDisposable>();
        public object AudioLock { get; } = new object();
        public bool IsDisposed => disposed;
        bool disposed;
        Action onCompletedRelease;
        Func<bool> releaseCompleted;
        public void DrainRelease(Func<bool> completed, Action dispose)
        { releaseCompleted = completed; onCompletedRelease = dispose; }
        void Update()
        {
            if (disposed || releaseCompleted == null || !releaseCompleted()) return;
            var finish = onCompletedRelease; releaseCompleted = null; onCompletedRelease = null; finish?.Invoke();
        }
        public void Own(AudioClip clip) { if (clip) clips.Add(clip); }
        public void Own(IDisposable stream) { if (stream != null) streams.Add(stream); }
        public void Dispose()
        {
            lock (AudioLock)
            {
                if (disposed) return;
                // Park subsequent PCM callbacks first, but do not hold this lock while Unity
                // waits for the audio thread during Stop/clip release.
                disposed = true;
            }
            foreach (var source in GetComponents<AudioSource>()) if (source) { source.Stop(); source.clip = null; }
            foreach (var clip in clips) if (clip)
            {
                if (Application.isPlaying) Destroy(clip); else DestroyImmediate(clip);
            }
            lock (AudioLock)
            {
                // Decoders precede their containing AWB/FileStream in reverse registration order.
                for (int i = streams.Count - 1; i >= 0; i--) streams[i].Dispose();
                clips.Clear(); streams.Clear();
            }
        }
        void OnDestroy() => Dispose();
    }
}
