using CriWareFormats;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using UmaMusumeAudio;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Streams a jukebox cue from the viewer's AWB banks. The clip is decoded on demand by
/// UmaWaveStream, so a full song is never materialised as a float array in memory.
/// </summary>
public sealed class JukeboxPlayer : MonoBehaviour
{
    AudioSource source;
    AwbReader awb;
    AcbReader acb;
    UmaWaveStream stream;
    AudioClip clip;
    JukeboxMusic current;

    public JukeboxMusic Current => current;
    public string LastError { get; private set; }
    /// <summary>Non-fatal note about how the current song was opened (e.g. a size fallback).</summary>
    public string LastNote { get; private set; }
    public bool IsLoaded => clip != null;
    public bool IsPlaying => source != null && source.isPlaying;
    public float Duration => clip != null ? clip.length : 0f;
    public float Time => source != null ? source.time : 0f;
    public float Volume
    {
        get => source != null ? source.volume : 0f;
        set { if (source != null) source.volume = Mathf.Clamp01(value); }
    }
    public bool Loop
    {
        get => source != null && source.loop;
        set { if (source != null) source.loop = value; }
    }

    /// <summary>
    /// Pick the bank whose asset name contains the authored cue-sheet name. The meta database
    /// stores lower-case paths, and both an .acb and an .awb exist for most songs; prefer the
    /// standalone .awb because the viewer streams it directly.
    /// </summary>
    public static UmaDatabaseEntry FindBank(IEnumerable<UmaDatabaseEntry> banks, string cueSheet)
    {
        if (banks == null || string.IsNullOrEmpty(cueSheet)) return null;
        cueSheet = cueSheet.Trim();
        UmaDatabaseEntry best = null;
        int bestScore = 0;
        foreach (var bank in banks)
        {
            if (bank == null || string.IsNullOrEmpty(bank.Name)) continue;
            bool awb = bank.Name.EndsWith(".awb", StringComparison.OrdinalIgnoreCase);
            bool acb = bank.Name.EndsWith(".acb", StringComparison.OrdinalIgnoreCase);
            if (!awb && !acb) continue;

            string file = bank.Name;
            int slash = file.LastIndexOf('/');
            if (slash >= 0) file = file.Substring(slash + 1);
            int dot = file.LastIndexOf('.');
            if (dot >= 0) file = file.Substring(0, dot);

            int score = string.Equals(file, cueSheet, StringComparison.OrdinalIgnoreCase) ? 30
                : file.IndexOf(cueSheet, StringComparison.OrdinalIgnoreCase) >= 0 ? 20
                : bank.Name.IndexOf(cueSheet, StringComparison.OrdinalIgnoreCase) >= 0 ? 10
                : 0;
            if (score == 0) continue;
            if (awb) score++;
            if (score > bestScore)
            {
                best = bank;
                bestScore = score;
            }
        }
        return best;
    }

    public bool Play(JukeboxMusic music, IEnumerable<UmaDatabaseEntry> banks, bool gameSize, bool loop, float volume)
    {
        Stop();
        LastNote = null;
        if (music == null)
        {
            LastError = "No song selected.";
            return false;
        }
        string cueSheet = music.CueSheet(gameSize);
        var bank = FindBank(banks, cueSheet);
        bool useGameSize = gameSize;
        // Two installed songs ship only the short bank. Play it and say so, rather than
        // refusing a song whose audio is present.
        if (bank == null && gameSize)
        {
            var shortBank = FindBank(banks, music.CueSheet(false));
            if (shortBank != null)
            {
                bank = shortBank;
                useGameSize = false;
                LastNote = "The full-length bank is not installed; playing the short version.";
            }
        }
        if (bank == null)
        {
            LastError = string.IsNullOrEmpty(cueSheet)
                ? "This song has no authored cue sheet."
                : "No sound bank contains " + cueSheet + ".";
            return false;
        }
        if (!Open(bank.FilePath, music.CueName(useGameSize), music.DisplayTitle, loop, volume)) return false;
        current = music;
        return true;
    }

    public bool Open(string path, string cueName, string title, bool loop, float volume)
    {
        Stop();
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            LastError = "Sound bank not found: " + path;
            return false;
        }

        try
        {
            var file = File.OpenRead(path);
            try
            {
                if (IsAcb(file))
                {
                    acb = new AcbReader(file);
                    awb = acb.GetAwb();
                }
                else
                {
                    awb = new AwbReader(file);
                }

                if (awb.Waves == null || awb.Waves.Count == 0)
                    throw new InvalidDataException("The sound bank contains no waveforms.");

                Wave wave = SelectWave(cueName);
                stream = new UmaWaveStream(awb, wave.WaveId);
                var sampleProvider = stream.ToSampleProvider();
                int channels = stream.WaveFormat.Channels;
                int bytesPerSample = Math.Max(1, stream.WaveFormat.BitsPerSample / 8);
                int sampleRate = stream.WaveFormat.SampleRate;
                long lengthSamples = stream.Length / (channels * bytesPerSample);
                if (channels <= 0 || sampleRate <= 0 || lengthSamples <= 0 || lengthSamples > int.MaxValue)
                    throw new InvalidDataException("The sound bank waveform has an unsupported length.");

                var localStream = stream;
                clip = AudioClip.Create(string.IsNullOrEmpty(title) ? "Jukebox" : title,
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
                source.loop = loop;
                source.volume = Mathf.Clamp01(volume);
                source.time = 0;
                source.Play();
                LastError = null;
                return true;
            }
            catch
            {
                if (awb == null && acb == null) file.Dispose();
                throw;
            }
        }
        catch (Exception exception)
        {
            Stop();
            LastError = exception.Message;
            Debug.LogWarning("[Jukebox] Could not open " + path + ": " + exception.Message);
            return false;
        }
    }

    public void SetMusic(JukeboxMusic music) => current = music;

    public void Seek(float seconds)
    {
        if (clip == null || source == null || clip.samples <= 0) return;
        int sample = Mathf.Clamp(Mathf.RoundToInt(seconds * clip.frequency), 0, clip.samples - 1);
        if (stream != null)
            stream.Position = (long)sample * clip.channels * Math.Max(1, stream.WaveFormat.BitsPerSample / 8);
        source.timeSamples = sample;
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
            if (Application.isPlaying) Object.Destroy(clip); else Object.DestroyImmediate(clip);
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
        if (acb != null)
        {
            acb.Dispose();
            acb = null;
        }
        current = null;
    }

    void EnsureSource()
    {
        if (source != null) return;
        var child = new GameObject("Jukebox Audio");
        child.transform.SetParent(transform, false);
        source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
    }

    static bool IsAcb(Stream file)
    {
        long position = file.Position;
        try
        {
            file.Position = 0;
            var magic = new byte[4];
            if (file.Read(magic, 0, 4) != 4) return false;
            return magic[0] == 0x40 && magic[1] == 0x55 && magic[2] == 0x54 && magic[3] == 0x46; // @UTF
        }
        finally
        {
            file.Position = position;
        }
    }

    Wave SelectWave(string cueName)
    {
        if (awb.Waves.Count == 1 || acb == null || string.IsNullOrEmpty(cueName))
        {
            if (awb.Waves.Count > 1)
                Debug.LogWarning("[Jukebox] Multiple waveforms and no resolvable cue name; using the first.");
            return awb.Waves[0];
        }

        foreach (var wave in awb.Waves)
        {
            foreach (bool memory in new[] { false, true })
            {
                string name;
                try { name = acb.GetWaveName(wave.WaveId, 0, memory); }
                catch { continue; }
                if (string.IsNullOrEmpty(name)) continue;
                if (string.Equals(name, cueName, StringComparison.OrdinalIgnoreCase)
                    || name.EndsWith("_" + cueName, StringComparison.OrdinalIgnoreCase))
                    return wave;
            }
        }

        Debug.LogWarning("[Jukebox] Cue " + cueName + " did not match a waveform; using the first.");
        return awb.Waves[0];
    }

    void OnDestroy() => Stop();
}
