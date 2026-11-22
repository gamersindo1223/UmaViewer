using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWareFormats;
using NAudio.Wave;
using UmaMusumeAudio;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Immutable, one-note scene-BGM PCM program. The decoded array is transferred to this object;
/// callers must not mutate it afterward. No expanded loops or duplicate full-song buffers.
/// </summary>
public sealed class GachaBgmPcm
{
    private readonly float[] samples;
    private readonly float gain;
    public int Channels { get; }
    public int SamplingRate { get; }
    public int WaveFrames { get; }
    public long NoteStartFrame { get; }
    public int LoopStartFrame { get; }
    public int LoopEndFrame { get; }

    private GachaBgmPcm(GachaAcbCueSheet.Part part, GachaAcbCueSheet.Pcm pcm, long start, int loopStart, int loopEnd)
    {
        samples = pcm.Samples;
        gain = part.Gain;
        Channels = pcm.Channels;
        SamplingRate = pcm.SamplingRate;
        WaveFrames = checked((int)part.NumSamples);
        NoteStartFrame = start;
        LoopStartFrame = loopStart;
        LoopEndFrame = loopEnd;
    }

    public static GachaBgmPcm FromDecoded(GachaAcbCueSheet.Plan plan, GachaAcbCueSheet.Pcm pcm)
    {
        if (plan?.Parts == null || plan.Parts.Count != 1)
            throw new NotSupportedException("Scene BGM requires one authored waveform note; compound looping programs are not approximated.");
        var part = plan.Parts[0];
        if (part == null || pcm?.Samples == null || pcm.Channels <= 0 || pcm.SamplingRate <= 0 ||
            pcm.Samples.Length == 0 || pcm.Samples.Length % pcm.Channels != 0)
            throw new InvalidDataException("Invalid scene BGM PCM format.");
        // Installed snd_bgm_GM025 WaveformTable[1] and the HCA loop header agree on
        // [697968, 5114514), while HCA SampleCount is 5114770. Its post-loop tail is
        // never scheduled. Accept that shape only with matching explicit ACB/HCA bounds;
        // do not pad truncated PCM or relax the generic cut-in mixer dimension check.
        bool matchingLoopTail = part.LoopFlag == 2 && pcm.Loop && part.NumSamples < pcm.Frames
            && part.LoopStart == pcm.LoopStart && part.LoopEnd == pcm.LoopEnd
            && part.LoopEnd == part.NumSamples;
        if (part.Channels != pcm.Channels || part.SamplingRate != pcm.SamplingRate || part.NumSamples == 0
            || (part.NumSamples != pcm.Frames && !matchingLoopTail))
            throw new InvalidDataException($"Scene BGM PCM does not match the authored WaveformTable dimensions: "
                + $"ACB {part.NumSamples} frames/{part.Channels} channels/{part.SamplingRate} Hz, "
                + $"PCM {pcm.Frames} frames/{pcm.Channels} channels/{pcm.SamplingRate} Hz.");
        if (part.StartMicroseconds < 0)
            throw new NotSupportedException("Scene BGM preroll is not implemented.");
        if (float.IsNaN(part.Gain) || float.IsInfinity(part.Gain) || part.Gain < 0 || part.LoopFlag > 2)
            throw new InvalidDataException("Invalid scene BGM gain or LoopFlag.");
        bool loop = part.LoopFlag == 2 || (part.LoopFlag == 0 && pcm.Loop);
        if (!loop) throw new NotSupportedException("Scene BGM has no decoded looping waveform program.");
        long loopStart = part.LoopStart >= 0 ? part.LoopStart : pcm.Loop ? pcm.LoopStart : 0;
        long loopEnd = part.LoopEnd >= 0 ? part.LoopEnd : pcm.Loop ? pcm.LoopEnd : pcm.Frames;
        if (loopStart < 0 || loopEnd <= loopStart || loopEnd > part.NumSamples)
            throw new InvalidDataException("Invalid authored scene BGM loop boundaries.");
        long start = checked(part.StartMicroseconds * pcm.SamplingRate) / 1000000;
        return new GachaBgmPcm(part, pcm, start, checked((int)loopStart), checked((int)loopEnd));
    }

    public long FrameAt(double seconds)
    {
        double frames = seconds * SamplingRate;
        if (double.IsNaN(frames) || double.IsInfinity(frames) || frames < 0 || frames >= long.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(seconds));
        return (long)Math.Floor(frames);
    }

    /// <summary>Fills whole interleaved frames; note delay and pre-loop intro happen only once.</summary>
    public void Read(long firstFrame, float[] destination)
    {
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        if (firstFrame < 0 || firstFrame > long.MaxValue - destination.Length / Channels)
            throw new ArgumentOutOfRangeException(nameof(firstFrame));
        if (destination.Length % Channels != 0)
            throw new ArgumentException("Scene BGM reads must contain complete interleaved frames.", nameof(destination));
        int targetFrame = 0, remaining = destination.Length / Channels;
        long frame = firstFrame;
        while (remaining > 0)
        {
            int count;
            if (frame < NoteStartFrame)
            {
                count = (int)Math.Min(remaining, NoteStartFrame - frame);
                Array.Clear(destination, targetFrame * Channels, count * Channels);
            }
            else
            {
                long relative = frame - NoteStartFrame;
                int sourceFrame = relative < LoopEndFrame ? (int)relative :
                    LoopStartFrame + (int)((relative - LoopEndFrame) % (LoopEndFrame - LoopStartFrame));
                count = Math.Min(remaining, LoopEndFrame - sourceFrame);
                int source = sourceFrame * Channels, target = targetFrame * Channels, length = count * Channels;
                if (gain == 1f) Array.Copy(samples, source, destination, target, length);
                else for (int i = 0; i < length; i++) destination[target + i] = samples[source + i] * gain;
            }
            frame += count;
            targetFrame += count;
            remaining -= count;
        }
    }
}

/// <summary>
/// Audio-thread-safe cursor. Callbacks perform no file IO, allocation, decoding or Unity API calls.
/// Its position is the decoder read-head (including prebuffer), NOT an audible completion clock.
/// </summary>
public sealed class GachaBgmPcmCursor : IDisposable
{
    private readonly object sync = new object();
    private GachaBgmPcm pcm;
    private long frame;

    public GachaBgmPcmCursor(GachaBgmPcm pcm, long firstFrame = 0)
    {
        this.pcm = pcm ?? throw new ArgumentNullException(nameof(pcm));
        if (firstFrame < 0) throw new ArgumentOutOfRangeException(nameof(firstFrame));
        frame = firstFrame;
    }

    public long FramePosition { get { lock (sync) return frame; } }

    public void Seek(long firstFrame)
    {
        if (firstFrame < 0) throw new ArgumentOutOfRangeException(nameof(firstFrame));
        lock (sync)
        {
            if (pcm == null) throw new ObjectDisposedException(nameof(GachaBgmPcmCursor));
            frame = firstFrame;
        }
    }

    public void Read(float[] destination)
    {
        lock (sync)
        {
            if (pcm == null) { Array.Clear(destination, 0, destination.Length); return; }
            pcm.Read(frame, destination);
            frame += destination.Length / pcm.Channels;
        }
    }

    public void OnCarrierPositionChanged(int position)
    {
        // Unity resets the finite streaming carrier to zero each loop (also on Play/Stop).
        // Rewinding here would repeat the initial delay/intro. Explicit seeks use a fresh cursor
        // and carrier in GachaBgmPlayer, so stale prebuffer cannot leak across an explicit seek.
    }

    public void Dispose() { lock (sync) pcm = null; }
}

/// <summary>
/// Prepared once per gacha scene, outside cut-in sound keys/EndCut cleanup. Streams only immutable
/// predecoded PCM through an exact subrange loop; ACB/AWB/decoder handles never survive preparation.
/// Native: BeginView 0x35BB7C0 starts this BGM; FinalizeView.MoveNext 0x35C2E30 stops it in 0.5s.
/// Call BeginExit only when the viewer maps completion to view exit, NOT at each cut boundary.
/// </summary>
public sealed class GachaBgmPlayer : IDisposable
{
    private GachaBgmPcm pcm;
    private GachaBgmPcmCursor cursor;
    private GameObject root;
    private AudioSource source;
    private AudioClip clip;
    private readonly Action<string> warn;
    private readonly HashSet<string> warnings = new HashSet<string>(StringComparer.Ordinal);
    private GachaAudioFade fade = new GachaAudioFade(1f);
    private bool evaluated, running, started, exiting, ended, disposed;
    private double time, pausedAt, exitEnd;

    public GachaBgmSelection Selection { get; }
    public uint CueId { get; }
    public double AudioTimeSeconds => time;
    public bool HasPendingAudio => !disposed && evaluated && !ended;

    public GachaBgmPlayer(Transform owner, IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
        int openerCharaId, Action<string> warn)
    {
        if (!owner) throw new ArgumentNullException(nameof(owner));
        this.warn = warn;
        Selection = GachaBgmResolver.Resolve(assets, openerCharaId);
        // Path is a local-only lookup; FilePath can trigger a download and must never be used here.
        string acbPath = LocalPath(Selection.Acb), awbPath = LocalPath(Selection.Awb);
        byte[] metadata = File.ReadAllBytes(acbPath);
        using (var sheet = new GachaAcbCueSheet(metadata))
        {
            // Compile uses an exact name; ResolveName's numeric/suffix fallbacks are inappropriate.
            var plan = sheet.Compile(Selection.CueName);
            CueId = plan.CueId;
            if (plan.Parts.Count != 1)
                throw new NotSupportedException("Scene BGM is not a supported single-note loop.");
            foreach (var limitation in plan.Limitations) Warning(limitation);
            var part = plan.Parts[0];
            GachaAcbCueSheet.Pcm decoded;
            if (part.Memory)
            {
                using (var stream = new MemoryStream(metadata, false))
                using (var acb = new AcbReader(stream))
                using (var awb = acb.GetAwb()) decoded = Decode(awb, part.Id);
            }
            else
            {
                using (var stream = File.OpenRead(awbPath))
                using (var awb = new AwbReader(stream)) decoded = Decode(awb, part.Id);
            }
            // The generic cut-in Mix deliberately rejects delayed loops. This bounded scene player
            // has an actual loop scheduler, so it consumes the decoded plan without weakening Mix.
            pcm = GachaBgmPcm.FromDecoded(plan, decoded);
        }
        try
        {
            root = new GameObject("GachaSceneBgm");
            root.transform.SetParent(owner, false);
            source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.loop = true;
            // No AudioClip/Play or stream callback is created until the first audible Evaluate.
        }
        catch { Dispose(); throw; }
    }

    /// <summary>
    /// Pass the owning GachaAudioTrack.AudioTimeSeconds, including accumulated wait time.
    /// A normal cut change never seeks or restarts BGM. Explicit seek rebuilds only its transport,
    /// retaining the single decoded PCM buffer. Preparation/validation must not call audible Evaluate.
    /// </summary>
    public void Evaluate(double audioTimeSeconds, bool playing, float speed, bool seeking = false)
    {
        ThrowIfDisposed();
        if (double.IsNaN(audioTimeSeconds) || double.IsInfinity(audioTimeSeconds) || audioTimeSeconds < 0)
        {
            Warning("Non-finite/negative scene BGM time; playback paused.");
            Pause();
            return;
        }
        // Reject clocks that cannot be represented before changing any playback state.
        pcm.FrameAt(audioTimeSeconds);
        if (!evaluated || seeking || audioTimeSeconds < time) Reset();
        time = audioTimeSeconds;
        evaluated = true;
        SetPlaybackState(playing, speed);
    }

    public void SetPlaybackState(bool playing, float speed)
    {
        ThrowIfDisposed();
        if (!source || !evaluated || ended) return;
        if (exiting && time >= exitEnd)
        {
            ReleaseStream();
            ended = true;
            return;
        }
        bool supported = !float.IsNaN(speed) && !float.IsInfinity(speed) && speed >= 0 && speed <= 3;
        if (!supported) Warning($"Scene BGM speed {speed} is unsupported; playback paused at this rate.");
        source.volume = fade.Evaluate(time);
        if (!playing || !supported || speed == 0) { Pause(); return; }
        source.pitch = speed; // The viewer speed control, not an authored per-song rate.
        if (running) return;
        if (started && time == pausedAt)
            source.UnPause();
        else
        {
            // New streaming carriers are inexpensive and share PCM. Recreate on explicit seek or
            // muted clock advancement to discard already-buffered audio, not at normal loop wraps.
            ReleaseStream();
            cursor = new GachaBgmPcmCursor(pcm, pcm.FrameAt(time));
            try
            {
                clip = AudioClip.Create(Selection.CueName, pcm.WaveFrames, pcm.Channels, pcm.SamplingRate,
                    true, cursor.Read, cursor.OnCarrierPositionChanged);
                if (!clip) throw new InvalidOperationException("Unity rejected the scene BGM PCM stream.");
                source.clip = clip;
                source.Play();
                started = true;
            }
            catch { ReleaseStream(); throw; }
        }
        running = true;
    }

    /// <summary>
    /// Native view teardown is a 0.5s linear stop, independent of cut-owned BGM/SE fades.
    /// Keep calling Evaluate with the owner's advancing audio clock to drain it. Explicit Stop/Back
    /// uses Reset/Dispose immediately. Calling this on a prepared, never-evaluated candidate is inert.
    /// </summary>
    public void BeginExit()
    {
        ThrowIfDisposed();
        if (!evaluated || exiting || ended) return;
        exiting = true;
        // October GachaMainViewController.FinalizeView.MoveNext @0x35C31E9 reads 0.5 from
        // RVA 0x6150D60; @0x35C3203 calls AudioManager.StopBgm 0x49171D0 with Linear (0).
        fade.Set(0, time, GachaAudioNative.DefaultStopMilliseconds, 0);
        exitEnd = time + GachaAudioNative.DefaultStopMilliseconds / 1000d;
    }

    /// <summary>Immediate stop/rewind; PCM stays prepared for replay and owner replacement rollback.</summary>
    public void Reset()
    {
        ThrowIfDisposed();
        ReleaseStream();
        evaluated = exiting = ended = false;
        time = pausedAt = exitEnd = 0;
        fade = new GachaAudioFade(1f);
    }

    private void Pause()
    {
        if (!running) return;
        if (source) source.Pause();
        running = false;
        pausedAt = time;
    }

    private void ReleaseStream()
    {
        if (source) { source.Stop(); source.clip = null; }
        cursor?.Dispose();
        cursor = null;
        DestroyOwned(clip);
        clip = null;
        running = started = false;
    }

    public void Dispose()
    {
        if (disposed) return;
        ReleaseStream();
        pcm = null;
        DestroyOwned(root);
        root = null;
        source = null;
        disposed = true;
    }

    private static GachaAcbCueSheet.Pcm Decode(AwbReader awb, int waveId)
    {
        if (!awb.Waves.Any(w => w.WaveId == waveId))
            throw new InvalidDataException($"Scene BGM ACB-referenced AWB wave {waveId} is absent.");
        // Same HCA conversion as GachaAudioTrack. Decode only the ACB-referenced wave, once.
        // The caller also disposes AWB and its file: UmaWaveStream does not close its nested stream.
        using (var stream = new UmaWaveStream(awb, waveId))
        {
            bool loop = stream.Loop;
            long loopStart = stream.LoopStartSample, loopEnd = stream.LoopEndSample;
            stream.Loop = false;
            int channels = stream.WaveFormat.Channels, rate = stream.WaveFormat.SampleRate;
            int bytesPerSample = stream.WaveFormat.BitsPerSample / 8;
            if (channels <= 0 || rate <= 0 || bytesPerSample <= 0)
                throw new InvalidDataException("Invalid scene BGM HCA PCM format.");
            long frames = stream.Length / channels / bytesPerSample;
            if (frames <= 0 || frames > int.MaxValue / channels)
                throw new InvalidDataException("Scene BGM PCM length exceeds supported dimensions.");
            var samples = new float[checked((int)frames * channels)];
            var provider = stream.ToSampleProvider();
            int offset = 0;
            while (offset < samples.Length)
            {
                int read = provider.Read(samples, offset, Math.Min(samples.Length - offset, 8192));
                if (read <= 0) throw new EndOfStreamException("Scene BGM HCA ended before its declared sample count.");
                offset += read;
            }
            return new GachaAcbCueSheet.Pcm { Samples = samples, Channels = channels, SamplingRate = rate,
                Loop = loop, LoopStart = loopStart, LoopEnd = loopEnd };
        }
    }

    private static string LocalPath(UmaDatabaseEntry entry)
    {
        string path = entry.Path;
        if (!File.Exists(path)) throw new FileNotFoundException("Scene BGM resource is not local: " + entry.Name, path);
        return path;
    }

    private void Warning(string message)
    {
        if (warnings.Add(message)) warn?.Invoke("Gacha scene BGM: " + message);
    }

    private void ThrowIfDisposed()
    {
        if (disposed) throw new ObjectDisposedException(nameof(GachaBgmPlayer));
    }

    private static void DestroyOwned(Object value)
    {
        if (!value) return;
        if (Application.isPlaying) Object.Destroy(value);
        else Object.DestroyImmediate(value);
    }
}
