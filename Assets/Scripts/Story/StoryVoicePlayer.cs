using CriWareFormats;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using UmaMusumeAudio;
using UnityEngine;

/// <summary>
/// Plays one StoryTimelineTextClipData voice cue. Story banks are split: the ACB is a tiny cue
/// sheet and the waveform data is the sibling external AWB. The ACB cue ids are authored as
/// snd_voi_story_{sheet}_{cue:00}, and the installed AWBs store those cues as wave ids 0..N-1,
/// so CueId selects the wave directly. Missing banks stay reported for an explicit download.
/// </summary>
public sealed class StoryVoicePlayer : MonoBehaviour
{
    readonly Dictionary<string, UmaDatabaseEntry> banks =
        new Dictionary<string, UmaDatabaseEntry>(StringComparer.OrdinalIgnoreCase);

    AwbReader awb;
    Stream file;
    UmaWaveStream stream;
    AudioClip clip;
    AudioSource source;
    readonly float[] sampleWindow = new float[256];
    bool initialized;

    public string LastError { get; private set; }
    /// <summary>The indexed bank that is not installed, when that is why playback failed.</summary>
    public UmaDatabaseEntry MissingBank { get; private set; }
    public bool IsPlaying => source != null && source.isPlaying;
    public float ClipLength => clip != null ? clip.length : 0f;

    /// <summary>Normalized 0..1 mouth opening sampled from the playing voice waveform.</summary>
    public float GetVoiceOpenAmount()
    {
        if (source == null || !source.isPlaying || clip == null) return 0f;
        try
        {
            source.GetOutputData(sampleWindow, 0);
            float sumSq = 0f;
            for (int i = 0; i < sampleWindow.Length; i++)
            {
                float sample = sampleWindow[i];
                sumSq += sample * sample;
            }
            float rms = Mathf.Sqrt(sumSq / sampleWindow.Length);
            return Mathf.Clamp01(rms * 6.0f);
        }
        catch
        {
            return 0f;
        }
    }

    /// <summary>Indexes only the story voice AWBs once; the catalog itself is not copied.</summary>
    public void Initialize(IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
    {
        banks.Clear();
        initialized = true;
        if (assets == null) return;
        foreach (var pair in assets)
        {
            var entry = pair.Value;
            if (entry == null || string.IsNullOrEmpty(pair.Key)) continue;
            string name = Normalize(pair.Key);
            if (name.StartsWith(StoryVoiceCatalog.BankPrefix, StringComparison.OrdinalIgnoreCase)
                && name.EndsWith(".awb", StringComparison.OrdinalIgnoreCase))
                banks[name] = entry;
        }
        EnsureSource();
    }

    public bool Play(StoryLine line, int storyId, float volume = 1f)
    {
        Stop();
        LastError = null;
        MissingBank = null;
        if (!initialized)
        {
            LastError = "The story voice player has no asset catalog.";
            return false;
        }
        if (line == null)
        {
            LastError = "No line is selected.";
            return false;
        }
        if (!StoryVoiceCatalog.HasVoice(line))
        {
            LastError = "This line has no voice.";
            return false;
        }

        string name = StoryVoiceCatalog.BankName(line.VoiceSheetId, storyId);
        UmaDatabaseEntry entry;
        if (name == null || !banks.TryGetValue(name, out entry) || entry == null)
        {
            LastError = "Voice bank is not in the asset index: " + (name ?? "(no sheet id)");
            return false;
        }

        // Never FilePath: that may download implicitly. The panel offers an explicit download.
        string path = entry.Path;
        if (!File.Exists(path))
        {
            MissingBank = entry;
            LastError = "Voice bank is not installed: " + entry.Name;
            return false;
        }

        try
        {
            file = File.OpenRead(path);
            awb = new AwbReader(file);
            if (awb.Waves == null || awb.Waves.Count == 0)
                throw new InvalidDataException("The voice bank contains no waveforms.");

            int index = awb.Waves.FindIndex(wave => wave.WaveId == line.CueId);
            if (index < 0)
                throw new InvalidDataException("Cue " + line.CueId + " is absent from " + entry.Name + ".");
            Wave selected = awb.Waves[index];

            stream = new UmaWaveStream(awb, selected.WaveId);
            var sampleProvider = stream.ToSampleProvider();
            int channels = stream.WaveFormat.Channels;
            int bytesPerSample = Math.Max(1, stream.WaveFormat.BitsPerSample / 8);
            int sampleRate = stream.WaveFormat.SampleRate;
            long lengthSamples = stream.Length / (channels * bytesPerSample);
            if (channels <= 0 || sampleRate <= 0 || lengthSamples <= 0 || lengthSamples > int.MaxValue)
                throw new InvalidDataException("The voice waveform has an unsupported length.");

            var localStream = stream;
            clip = AudioClip.Create(Path.GetFileNameWithoutExtension(entry.Name) + "_" + line.CueId,
                (int)lengthSamples, channels, sampleRate, true,
                data =>
                {
                    if (localStream == null) { Array.Clear(data, 0, data.Length); return; }
                    int read = sampleProvider.Read(data, 0, data.Length);
                    if (read < data.Length) Array.Clear(data, read, data.Length - read);
                },
                position =>
                {
                    if (localStream != null)
                        localStream.Position = position * channels * bytesPerSample;
                });
            EnsureSource();
            source.clip = clip;
            source.loop = false;
            source.volume = Mathf.Clamp01(volume);
            source.time = 0;
            source.Play();
            return true;
        }
        catch (Exception exception)
        {
            LastError = exception.Message;
            Debug.LogWarning("[Story] Could not play " + path + ": " + exception.Message);
            Stop();
            return false;
        }
    }

    public void Stop()
    {
        if (source != null)
        {
            source.Stop();
            source.clip = null;
        }
        if (clip != null)
        {
            if (Application.isPlaying) Destroy(clip); else DestroyImmediate(clip);
            clip = null;
        }
        if (stream != null)
        {
            stream.Dispose();
            stream = null;
        }
        if (awb != null)
        {
            awb.Dispose();
            awb = null;
        }
        if (file != null)
        {
            file.Dispose();
            file = null;
        }
    }

    void EnsureSource()
    {
        if (source != null) return;
        var child = new GameObject("Story Voice");
        child.transform.SetParent(transform, false);
        source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
    }

    static string Normalize(string name) => (name ?? string.Empty).Replace('\\', '/').Trim('/');

    void OnDestroy() => Stop();
}
