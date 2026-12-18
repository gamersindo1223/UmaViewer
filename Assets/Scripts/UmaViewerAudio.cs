using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using CriWareFormats;
using Gallop.Live;
using NAudio.Wave;
using UmaMusumeAudio;
using UnityEngine;

public class UmaViewerAudio
{

    static UmaViewerMain Main => UmaViewerMain.Instance;
    public static int LastAudioPartIndex = -1;

    public struct UmaSoundInfo
    {
        public UmaDatabaseEntry awb;
    }

    public class CuteAudioSource
    {
        public string tag;
        public bool enable;
        public float volume;
        public float pan;
        public int cur_active_source = - 1;
        public AudioSource activeSource;
        public List<AudioSource> sourceList;
        internal LiveNativeRosterCueProgram NativeProgram;
        internal bool NativeMusic;
        public double? NativeBeatPosition { get; private set; }
        internal LiveNativeRosterBeatGrid NativeBeatGrid;
        internal LiveNativeRosterAudioLifetime NativeLifetime;
        internal GameObject NativeRoot;
        internal LiveNativeRosterNoteOff NativeNoteOff;
        internal bool NativeStarted;
        internal bool NativePaused;
        internal bool NativeReleased;
        internal bool[] NativeExhausted;
        internal bool[] NativeObservedPlaying;
        internal bool[] NativeResumeSources;
        internal double[] NativeExpectedEnds;
        internal double NativePauseDspTime;

        internal void UpdateNativeBeat(float seconds)
        {
            if (NativeProgram == null) return;
            NativeBeatPosition = NativeBeatGrid?.BeatAtMicroseconds((long)(seconds * 1000000d));
        }

        void RefreshNativeMix()
        {
            if (NativeProgram == null) return;
            activeSource = null;
            for (int i = 0; i < sourceList.Count; i++)
            {
                var source = sourceList[i];
                if (!source) continue;
                bool active = NativeMusic || cur_active_source > 0;
                var note = NativeProgram.Notes[i];
                if (active && note.SelectorLabel != null)
                    active = NativeProgram.Context != null
                        && note.SelectorLabel == NativeProgram.Context.SelectorLabel(NativeMusic ? 1 : cur_active_source);
                source.volume = active ? volume : 0; // Per-note authored gain is applied to its PCM.
                // Project the authored CRI azimuth onto the viewer's stereo axis, not a full 3D bus.
                source.panStereo = Mathf.Clamp(pan + Mathf.Sin(note.PanDegrees * Mathf.Deg2Rad), -1f, 1f);
                if (activeSource == null && active) activeSource = source;
            }
        }

        public void SwitchActiveSource(int index, bool forceUpdate = false)
        {
            if (NativeProgram != null)
            {
                if (cur_active_source == index && !forceUpdate) return;
                cur_active_source = index;
                RefreshNativeMix();
                return;
            }
            if (cur_active_source == index && !forceUpdate) return;
            cur_active_source = index;
            for(int i = 0; i < sourceList.Count; i++)
            {
                if (i + 1 == index)
                {
                    activeSource = sourceList[i];
                    sourceList[i].volume = volume;
                    sourceList[i].panStereo = pan;
                }
                else
                {
                    sourceList[i].volume = 0;
                }
            }
        }

        public void SetVolume(float volume)
        {
            if (NativeProgram != null) { this.volume = volume; RefreshNativeMix(); return; }
            if (volume == this.volume || !activeSource) return;
            this.volume = volume;
            activeSource.volume = volume;
        }

        public void SetPanStereo(float pan)
        {
            if (NativeProgram != null) { this.pan = pan; RefreshNativeMix(); return; }
            if (pan == this.pan || !activeSource) return;
            this.pan = pan;
            activeSource.panStereo = pan;
        }
    }

    static public UmaSoundInfo getSoundPath(string name)
    {
        UmaSoundInfo info;
        info.awb = Main.AbSounds.FirstOrDefault(a => a.Name.Contains(name) && a.Name.EndsWith("awb"));
        return info;
    }

    static public CuteAudioSource ApplySound(string cueName, int part)
    {
        UmaSoundInfo soundInfo = getSoundPath(cueName);

        GameObject sourceRoot = new GameObject("CuteAudioSource");
        sourceRoot.transform.SetParent(GameObject.Find("AudioManager/AudioControllerBgm").transform);

        List<AudioSource> sourceList = new List<AudioSource>();

        List<AudioClip> sounds = UmaViewerBuilder.LoadAudio(soundInfo.awb);
        foreach(var clip in sounds)
        {
            AudioSource source = sourceRoot.AddComponent<AudioSource>();
            source.clip = clip;
            sourceList.Add(source);
        }

        Debug.Log(sourceList);

        CuteAudioSource cute = new CuteAudioSource
        {
            tag = ((PartForm)part).ToString(),
            enable = false,
            volume = 1,
            pan = 0,
            sourceList = sourceList
        };

        return cute;
    }

    /// <summary>Native exact-bank overload. The resolver already applied original actor/vocal
    /// eligibility and ACB resource selection. Do not route it through getSoundPath or FilePath.</summary>
    public static CuteAudioSource ApplySound(LiveNativeRosterSoundBank bank, int part)
    {
        if (bank == null) throw new ArgumentNullException(nameof(bank));
        if (!bank.CanPlay) throw new InvalidOperationException("Native cue program is unresolved: "
            + (bank.Program == null ? "voice metadata must be bound to an explicit cue schedule" : string.Join("; ", bank.Program.Issues)));
        var parent = GameObject.Find("AudioManager/AudioControllerBgm");
        if (!parent) throw new InvalidOperationException("Live audio owner is absent.");
        var root = new GameObject("NativeLiveSound_" + bank.CueName);
        root.transform.SetParent(parent.transform, false);
        var lifetime = root.AddComponent<LiveNativeRosterAudioLifetime>();
        var readers = new Dictionary<string, AwbReader>(StringComparer.Ordinal);
        var sources = new List<AudioSource>();
        var noteOff = new LiveNativeRosterNoteOff(bank.Program);
        try
        {
            for (int noteIndex = 0; noteIndex < bank.Program.Notes.Count; noteIndex++)
            {
                int currentNoteIndex = noteIndex;
                var note = bank.Program.Notes[noteIndex];
                var binding = bank.Waves.Single(wave => wave.WaveformIndex == note.WaveformIndex);
                string identity = binding.Memory ? bank.Acb.Name + ":memory" : binding.Entry.Name;
                if (!readers.TryGetValue(identity, out var reader))
                {
                    Stream input = binding.Memory ? bank.OpenEmbeddedBank()
                        : new FileStream(LiveNativeRosterSoundBank.LocalPath(binding.Entry), FileMode.Open,
                            FileAccess.Read, FileShare.Read);
                    try { reader = new AwbReader(input, binding.Memory); }
                    catch { input.Dispose(); throw; }
                    readers.Add(identity, reader); lifetime.Own(reader);
                }
                if (reader.Waves.Count(wave => wave.WaveId == binding.WaveId) != 1)
                    throw new InvalidDataException("ACB waveform has no unique exact AWB ID " + binding.WaveId + " in " + binding.Entry.Name);
                var decoder = new UmaWaveStream(reader, binding.WaveId);
                decoder.Loop = false; // Supported CueProgram requires authored LoopFlag1 (one-shot).
                lifetime.Own(decoder);
                int channels = decoder.WaveFormat.Channels;
                int bytesPerSample = decoder.WaveFormat.BitsPerSample / 8;
                int rate = decoder.WaveFormat.SampleRate;
                long frames = decoder.Length / channels / bytesPerSample;
                if (channels != binding.Channels || rate != binding.SamplingRate || frames != binding.NumSamples || frames > int.MaxValue)
                    throw new InvalidDataException("Decoded HCA differs from the authored ACB waveform dimensions.");
                var samples = decoder.ToSampleProvider();
                // All per-part sources share the same live clock. Materialize authored wait/
                // preroll as streaming PCM position, without buffering a whole song in RAM.
                long startFrame = checked(note.StartMicroseconds * rate) / 1000000;
                long outputFrames = checked(frames + startFrame);
                if (outputFrames <= 0 || outputFrames > int.MaxValue) throw new InvalidDataException("Native cue duration is outside AudioClip bounds.");
                long samplePosition = 0;
                var clip = AudioClip.Create(bank.CueName + "/waveform" + binding.WaveformIndex, (int)outputFrames,
                    channels, rate, true, data =>
                    {
                        lock (lifetime.AudioLock)
                        {
                            Array.Clear(data, 0, data.Length);
                            if (lifetime.IsDisposed) return;
                            int silence = checked((int)Math.Min(data.Length, Math.Max(0, startFrame * channels - samplePosition)));
                            long sourceSample = Math.Max(0, samplePosition + silence - startFrame * channels);
                            if (sourceSample < frames * channels)
                            {
                                if (decoder.Position != sourceSample * bytesPerSample) decoder.Position = sourceSample * bytesPerSample;
                                int read = samples.Read(data, silence, data.Length - silence);
                                for (int i = silence; i < silence + read; i++)
                                {
                                    // Native control type2 is elapsed sequence microseconds/1000
                                    // (CRI0x9468C..94769). Audio sample position owns this clock,
                                    // including seeks/preroll; never per-camera Time.deltaTime.
                                    float milliseconds = (float)((samplePosition + i) / channels) * (1000f / rate);
                                    data[i] *= note.GainAtMilliseconds(milliseconds) * noteOff.Gain(currentNoteIndex, milliseconds);
                                }
                            }
                            samplePosition += data.Length;
                        }
                    }, position =>
                    {
                        lock (lifetime.AudioLock)
                        {
                            if (lifetime.IsDisposed) return;
                            samplePosition = (long)position * channels;
                            long sourceSample = Math.Max(0, samplePosition - startFrame * channels);
                            if (sourceSample < frames * channels) decoder.Position = sourceSample * bytesPerSample;
                        }
                    });
                lifetime.Own(clip);
                var source = root.AddComponent<AudioSource>();
                source.playOnAwake = false; source.clip = clip;
                source.volume = part < 0 ? 1 : 0;
                sources.Add(source);
            }
            return new CuteAudioSource { tag = ((PartForm)part).ToString(), enable = false, volume = 1,
                pan = 0, sourceList = sources, activeSource = part < 0 && sources.Count != 0 ? sources[0] : null,
                NativeProgram = bank.Program, NativeMusic = part < 0, NativeLifetime = lifetime, NativeRoot = root, NativeNoteOff = noteOff,
                NativeExhausted = new bool[sources.Count],
                NativeBeatGrid = bank.Program.Notes.Select(note => note.BeatGrid).FirstOrDefault(grid => grid != null) };
        }
        catch
        {
            lifetime.Dispose();
            UnityEngine.Object.Destroy(root);
            throw;
        }
    }

    /// <summary>Explicit natural note-off: retain only this native owner's authored release
    /// envelope until it drains. Pause/scrub uses Stop; failure/scene disposal uses Release.</summary>
    public static void ReleaseWithEnvelope(CuteAudioSource sound)
    {
        if (sound == null) return;
        if (sound.NativeProgram == null || !sound.NativeLifetime) { Release(sound); return; }
        // Read Unity state on the main thread before publishing the envelope request to PCM.
        double[] times = sound.sourceList.Select(source => source && source.clip ? source.timeSamples * 1000d / source.clip.frequency : 0).ToArray();
        lock (sound.NativeLifetime.AudioLock) sound.NativeNoteOff.Request(times);
        sound.NativeLifetime.DrainRelease(() => sound.NativeNoteOff.Complete(sound.sourceList), () => Release(sound));
    }

    /// <summary>Release only the root/streams/clips owned by this native sound instance.
    /// Stop remains pause/seek-compatible; teardown must call Release, not destroy every
    /// persistent AudioManager child or leave native stream leases alive.</summary>
    public static void Release(CuteAudioSource sound)
    {
        if (sound == null) return;
        if (sound.NativeProgram == null) { Stop(sound); return; }
        sound.NativeReleased = true; sound.NativeStarted = false; sound.NativePaused = false;
        if (sound.NativeLifetime) sound.NativeLifetime.Dispose();
        if (sound.NativeRoot)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(sound.NativeRoot);
            else UnityEngine.Object.DestroyImmediate(sound.NativeRoot);
        }
        sound.NativeLifetime = null; sound.NativeRoot = null;
        sound.sourceList?.Clear(); sound.activeSource = null;
    }

    static void EnsureNativeTransport(CuteAudioSource sound)
    {
        int count = sound.sourceList?.Count ?? 0;
        if (sound.NativeExhausted == null || sound.NativeExhausted.Length != count) sound.NativeExhausted = new bool[count];
        if (sound.NativeObservedPlaying == null || sound.NativeObservedPlaying.Length != count) sound.NativeObservedPlaying = new bool[count];
        if (sound.NativeResumeSources == null || sound.NativeResumeSources.Length != count) sound.NativeResumeSources = new bool[count];
        if (sound.NativeExpectedEnds == null || sound.NativeExpectedEnds.Length != count) sound.NativeExpectedEnds = new double[count];
    }

    /// <summary>Completion of only a started native cue. Pause is never completion; initial
    /// AudioSource startup latency cannot reap a voice before it has produced a frame.</summary>
    public static bool IsNativeComplete(CuteAudioSource sound)
    {
        if (sound == null || sound.NativeReleased) return true;
        if (sound.NativeProgram == null) throw new ArgumentException("Native cue transport is required.", nameof(sound));
        if (!sound.NativeStarted || sound.NativePaused) return false;
        EnsureNativeTransport(sound);
        bool complete = true;
        for (int i = 0; i < sound.sourceList.Count; i++)
        {
            if (sound.NativeExhausted[i]) continue;
            var source = sound.sourceList[i];
            if (!source || !source.clip) { sound.NativeExhausted[i] = true; continue; }
            if (source.isPlaying)
            {
                sound.NativeObservedPlaying[i] = true; complete = false; continue;
            }
            // A source observed running is finished once it stops (PauseNative records the
            // paused state first). A never-started/short source may finish between polls;
            // its exact remaining sample duration supplies a DSP-clock upper bound.
            if (sound.NativeObservedPlaying[i] || AudioSettings.dspTime >= sound.NativeExpectedEnds[i])
                sound.NativeExhausted[i] = true;
            else complete = false;
        }
        return complete;
    }

    public static void PauseNative(CuteAudioSource sound)
    {
        if (sound == null || sound.NativeReleased) return;
        if (sound.NativeProgram == null) throw new ArgumentException("Native cue transport is required.", nameof(sound));
        if (sound.NativePaused || !sound.NativeStarted) return;
        IsNativeComplete(sound);
        sound.NativePaused = true;
        sound.NativePauseDspTime = AudioSettings.dspTime;
        EnsureNativeTransport(sound);
        for (int i = 0; i < sound.sourceList.Count; i++)
        {
            var source = sound.sourceList[i];
            sound.NativeResumeSources[i] = !sound.NativeExhausted[i] && source && source.clip;
            if (sound.NativeResumeSources[i]) source.Pause();
        }
    }

    public static void ResumeNative(CuteAudioSource sound)
    {
        if (sound == null || sound.NativeReleased) return;
        if (sound.NativeProgram == null) throw new ArgumentException("Native cue transport is required.", nameof(sound));
        if (!sound.NativePaused) return;
        double pausedSeconds = Math.Max(0, AudioSettings.dspTime - sound.NativePauseDspTime);
        for (int i = 0; i < sound.sourceList.Count; i++)
        {
            if (!sound.NativeResumeSources[i] || sound.NativeExhausted[i]) continue;
            var source = sound.sourceList[i];
            if (!source || !source.clip) continue;
            sound.NativeExpectedEnds[i] += pausedSeconds;
            source.UnPause(); // Do not Play(), rewind or resurrect a completed note.
        }
        sound.NativePaused = false;
    }

    public static void Play(CuteAudioSource sourceList)
    {
        if (sourceList == null || sourceList.sourceList == null) return;
        if (sourceList.NativeProgram != null)
        {
            if (sourceList.NativeReleased) throw new ObjectDisposedException("Native live sound");
            if (sourceList.NativePaused) { ResumeNative(sourceList); return; }
            EnsureNativeTransport(sourceList);
            sourceList.NativeStarted = true;
            double startedAt = AudioSettings.dspTime;
            for (int i = 0; i < sourceList.sourceList.Count; i++)
            {
                var source = sourceList.sourceList[i];
                if (sourceList.NativeExhausted[i] || !source || !source.clip) continue;
                if (source.isPlaying) { sourceList.NativeObservedPlaying[i] = true; continue; }
                if (sourceList.NativeObservedPlaying[i]) { sourceList.NativeExhausted[i] = true; continue; }
                double remaining = (source.clip.samples - source.timeSamples) / (double)source.clip.frequency;
                sourceList.NativeExpectedEnds[i] = startedAt + Math.Max(0, remaining);
                sourceList.NativeObservedPlaying[i] = false;
                source.Play();
            }
            return;
        }
        foreach(var source in sourceList.sourceList)
        {
            if (source == null) continue;
            source.Play();
        }
    }

    public static void Stop(CuteAudioSource sourceList)
    {
        // Null-safe: a live's music/vocal source list can hold null entries, which used to throw
        // and break the timeline seek the capture harness depends on. Skipping a null source is
        // harmless — there is nothing to stop.
        if (sourceList == null || sourceList.sourceList == null) return;
        if (sourceList.NativeProgram != null)
        {
            sourceList.NativeStarted = false; sourceList.NativePaused = false;
            EnsureNativeTransport(sourceList);
            Array.Clear(sourceList.NativeObservedPlaying, 0, sourceList.NativeObservedPlaying.Length);
        }
        foreach (var source in sourceList.sourceList)
        {
            if (source == null) continue;
            source.Stop();
        }
    }

    public static void SetTime(CuteAudioSource sourceList, float time)
    {
        if (sourceList == null || sourceList.sourceList == null) return;
        if (sourceList.NativeProgram != null)
        {
            if (sourceList.NativeReleased) throw new ObjectDisposedException("Native live sound");
            if (float.IsNaN(time) || float.IsInfinity(time) || time < 0) throw new ArgumentOutOfRangeException(nameof(time));
            EnsureNativeTransport(sourceList);
            if (sourceList.NativePaused) sourceList.NativePauseDspTime = AudioSettings.dspTime;
            for (int i = 0; i < sourceList.sourceList.Count; i++)
            {
                var source = sourceList.sourceList[i];
                if (!source || !source.clip) { sourceList.NativeExhausted[i] = true; continue; }
                double sample = (double)time * source.clip.frequency;
                bool exhausted = sample >= source.clip.samples;
                sourceList.NativeExhausted[i] = exhausted;
                sourceList.NativeObservedPlaying[i] = false;
                sourceList.NativeResumeSources[i] = !exhausted;
                // Seeking beyond one shorter commentary note must not clamp/play its last
                // sample or wrap to zero while later notes in the same cue still remain.
                if (exhausted) source.Stop();
                else source.timeSamples = (int)sample;
                sourceList.NativeExpectedEnds[i] = AudioSettings.dspTime + Math.Max(0, (source.clip.samples - sample) / source.clip.frequency);
            }
            sourceList.UpdateNativeBeat(time);
            return;
        }
        foreach (var source in sourceList.sourceList)
        {
            if (source == null) continue;
            source.time = time;
        }
    }

    public enum PartForm
    {
        center = 0,
        left = 1,
        right = 2,
        left2 = 3,
        right2 = 4,
        left3 = 5,
        right3 = 6,
    }

    static public void AlterUpdate(float _liveCurrentTime, PartEntry partInfo, List<CuteAudioSource> liveVocal, bool forceUpdate = false)
    {
        foreach (var vocal in liveVocal) vocal?.UpdateNativeBeat(_liveCurrentTime);
        var timeLineData = partInfo.PartSettings["time"];

        var targetIndex = 0;
        for (int i = timeLineData.Count - 1; i >= 0; i--)
        {
            if (_liveCurrentTime >= (double)timeLineData[i] / 1000)
            {
                targetIndex = i;
                break;
            }
        }

        if (LastAudioPartIndex == targetIndex) return;
        LastAudioPartIndex = targetIndex;


        float volume_rate = 1;
        if (partInfo.PartSettings.ContainsKey("volume_rate"))
        {
            volume_rate = partInfo.PartSettings["volume_rate"][targetIndex];
        }
        
        if (volume_rate == 999) //chorus
        {
            var activeVocal = new List<CuteAudioSource>();
            for (int i = 0; i < liveVocal.Count; i++)
            {
                var vocal = liveVocal[i];
                var partName = vocal.tag;
                var active_index = (int)partInfo.PartSettings[partName][targetIndex];
                vocal.SwitchActiveSource(active_index, forceUpdate);

                if (partInfo.PartSettings.ContainsKey(partName + "_pan"))
                {
                    var part = partInfo.PartSettings[partName + "_pan"];
                    var pan = part[targetIndex];
                    vocal.SetPanStereo(pan == 999 ? 0 : pan);
                }

                if (active_index > 0)
                {
                    activeVocal.Add(vocal);
                }
            }

            switch(activeVocal.Count)
            {
                case 1:
                    activeVocal[0].SetVolume(0.9954f);
                    break;
                case 2:
                    activeVocal[0].SetVolume(0.7031f);
                    activeVocal[1].SetVolume(0.7031f);
                    break;
                case 3:
                    activeVocal[0].SetVolume(0.7056f);
                    activeVocal[1].SetVolume(0.56f);
                    activeVocal[1].SetVolume(0.56f);
                    break;
                default:
                    var per_vol = CalculateApproximateDBValues(0.9954f, activeVocal.Count);
                    activeVocal.ForEach(v => v.SetVolume(per_vol));
                    break;
            }
        }
        else
        {
            for (int i = 0; i < liveVocal.Count; i++)
            {
                var vocal = liveVocal[i];
                var partName = vocal.tag;
                var active_index = (int)partInfo.PartSettings[partName][targetIndex];
                vocal.SwitchActiveSource(active_index, forceUpdate);

                if (partInfo.PartSettings.ContainsKey(partName))
                {

                    if (partInfo.PartSettings.ContainsKey(partName + "_vol"))
                    {
                        var part = partInfo.PartSettings[partName + "_vol"];
                        var volume = part[targetIndex];
                        vocal.SetVolume(volume == 999 ? 0 : volume);
                    }

                    if (partInfo.PartSettings.ContainsKey(partName + "_pan"))
                    {
                        var part = partInfo.PartSettings[partName + "_pan"];
                        var pan = part[targetIndex];
                        vocal.SetPanStereo(pan == 999 ? 0 : pan);
                    }
                }
            }
        }

    }

    static public float CalculateApproximateDBValues(float total_volume, int num_sounds)
    {
        var total_db = 15f;
        var P0 = total_volume * (Math.Pow(10, total_db / 10));
        var P_per_sound = P0 / num_sounds;
        var per_volume = 10 * Math.Log10(P_per_sound / total_volume);
        return (float)(per_volume / total_db);
    }
}
