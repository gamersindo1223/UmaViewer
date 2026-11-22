using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWareFormats;
using Mono.Data.Sqlite;
using Gallop.CutIn.Cutt;
using NAudio.Wave;
using UmaMusumeAudio;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Local-only, session-owned cut-in audio. Prepared cuts share playback handles and predecoded PCM.
/// Decodes authored ACB note schedules and gains, native gacha voice dispatch and cut-in fades.
/// Native ACF/DSP mixing and unsupported programs are reported, never replaced by arbitrary waves.
/// </summary>
public sealed class GachaAudioTrack : IDisposable
{
    private enum Channel { Bgm, Se, Environment, Voice }

    private sealed class Bank : IDisposable
    {
        public string Name;
        public UmaDatabaseEntry Acb;
        public UmaDatabaseEntry Awb;
        public byte[] Metadata;
        public bool Loaded;
        public GachaAcbCueSheet Sheet;
        public void Dispose() { Sheet?.Dispose(); Sheet = null; Metadata = null; }
    }

    private sealed class Cue
    {
        public string Identity;
        public AudioClip Clip;
        public bool IntrinsicLoop;
        public bool PartialLoop;
    }

    private sealed class Cut
    {
        public int InstanceId, EntryFrame;
        public float Start, EntryTime, Duration;
        public bool StopVoiceOnEnd;
        public GachaVoiceCue Voice;
        public readonly List<Event> Events = new List<Event>();
        // Session cut starts are accumulated as floats too; do not introduce a tiny gap/overlap here.
        public float End => Start + Duration;
    }

    private sealed class Event
    {
        public int Frame;
        public int Order;
        public Channel Channel;
        public bool Play, SetVolume, Stop;
        public SoundData Data;
        public Cue Cue;
    }

    private sealed class Playback
    {
        public Event Event;
        public GachaAudioFade Volume;
        public double StartTime;
        public double StopTime = double.PositiveInfinity;
        public AudioSource Source;
        public bool Started;
        public bool Running;
        public bool ObservedPlaying;
        public double PausedAt;
        // StopSe drops its control handle immediately, even while its native stop fade still sounds.
        public bool Detached;
        public bool Loop => (Event.Channel != Channel.Se && Event.Data._loop) || Event.Cue.IntrinsicLoop;
    }

    private readonly IReadOnlyDictionary<string, UmaDatabaseEntry> assets;
    private readonly Action<string> warn;
    private readonly GameObject root;
    private readonly List<Cut> cuts = new List<Cut>();
    private readonly List<Playback> active = new List<Playback>();
    private readonly Dictionary<string, Cue> clips = new Dictionary<string, Cue>(StringComparer.Ordinal);
    private readonly HashSet<string> warnings = new HashSet<string>(StringComparer.Ordinal);
    private int nextCut, nextEvent;
    private float previousTime;
    private double audioTime;
    private double waitOffset;
    private bool evaluated, completed;
    private bool disposed;

    public GachaAudioTrack(Transform owner, IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
        Action<string> warn)
    {
        if (!owner) throw new ArgumentNullException(nameof(owner));
        this.assets = assets ?? throw new ArgumentNullException(nameof(assets));
        this.warn = warn;
        root = new GameObject("GachaAudio");
        root.transform.SetParent(owner, false);
    }

    public void Prepare(IEnumerable<TimelineSoundData> tracks, int cardId, int charaId, GachaVoiceCue preparedVoice = null)
    {
        ThrowIfDisposed();
        Reset();
        ReleaseClips();
        cuts.Clear();
        warnings.Clear();
        PreparedVoice = null;
        var cut = new Cut { Duration = float.PositiveInfinity };
        cuts.Add(cut);
        PrepareEvents(cut, tracks, cardId, charaId, preparedVoice);
    }

    /// <summary>
    /// Append one unique cut in sequence order BEFORE evaluation. Times are session seconds;
    /// duration excludes the native entry-frame prefix. Unlike Prepare, this retains other cuts/PCM.
    /// stopVoiceOnEnd represents R3_1/R3SkillCutIn.OnEnd StopVoiceAll (0x3204060/0x32031E0),
    /// NOT a general cut-exit policy. R1/R2.OnEnd 0x3202BE0 does not stop voice.
    /// </summary>
    public void PrepareCut(int instanceId, float startSeconds, int entryFrame, float durationSeconds,
        IEnumerable<TimelineSoundData> tracks, int cardId, int charaId, bool stopVoiceOnEnd = false,
        GachaVoiceCue preparedVoice = null)
    {
        ThrowIfDisposed();
        if (evaluated) throw new InvalidOperationException("Prepare all audio cuts before evaluating the session.");
        if (instanceId < 0 || cuts.Any(c => c.InstanceId == instanceId))
            throw new ArgumentException("Audio cut instance IDs must be unique and nonnegative.", nameof(instanceId));
        if (!Finite(startSeconds) || startSeconds < 0 || entryFrame < 0 ||
            !Finite(durationSeconds) || durationSeconds <= 0 || !Finite(startSeconds + durationSeconds))
            throw new ArgumentOutOfRangeException(nameof(startSeconds));
        if (cuts.Count != 0 && startSeconds < cuts[cuts.Count - 1].End)
            throw new ArgumentException("Audio cuts must be supplied in non-overlapping sequence order.", nameof(startSeconds));
        var cut = new Cut { InstanceId = instanceId, Start = startSeconds, EntryFrame = entryFrame,
            EntryTime = GachaTimelineMath.Seconds(entryFrame), Duration = durationSeconds,
            StopVoiceOnEnd = stopVoiceOnEnd };
        cuts.Add(cut);
        PrepareEvents(cut, tracks, cardId, charaId, preparedVoice);
    }

    private void PrepareEvents(Cut cut, IEnumerable<TimelineSoundData> tracks, int cardId, int charaId,
        GachaVoiceCue preparedVoice)
    {
        if (tracks == null) return;
        var authoredTracks = tracks.ToList();
        if (authoredTracks.Any(t => t?._keys?.thisList?.Any(k =>
            k != null && !SkippedAtEntry(cut, k._frame) && k._voiceData?._enable == true &&
            k._voiceData._play && k._voiceData._type == 1) == true))
        {
            try { cut.Voice = preparedVoice ?? ResolveLocalVoice(cardId, charaId); }
            catch (Exception ex) { Warning($"voice card={cardId}, chara={charaId}: {ex.Message}"); }
        }
        PreparedVoice = cut.Voice;

        var banks = new Dictionary<string, Bank>(StringComparer.Ordinal);
        foreach (var entry in assets.Values)
        {
            if (entry == null || string.IsNullOrEmpty(entry.Name)) continue;
            string name = entry.Name.Replace('\\', '/');
            string extension = Path.GetExtension(name);
            if (extension != ".acb" && extension != ".awb") continue;
            string stem = name.Substring(0, name.Length - extension.Length);
            if (!banks.TryGetValue(stem, out var bank))
                banks.Add(stem, bank = new Bank { Name = stem });
            if (extension == ".acb") bank.Acb = entry;
            else bank.Awb = entry;
        }

        try
        {
            foreach (var track in authoredTracks)
            {
                if (track?._keys?.thisList != null)
                {
                    foreach (var key in track._keys.thisList)
                    {
                        // SkipRuntime 0x483C770 advances entry poses through 0x48114D0 without
                        // audio; the next GetRange 0x1155E00 emits oldFrame < key <= currentFrame.
                        if (key == null || SkippedAtEntry(cut, key._frame)) continue;
                        AddEvent(cut, key._bgmData, Channel.Bgm, key._frame, banks);
                        bool seSupported = true;
                        if (key._seData?._play == true && key._seCharaTypeData?._enabledSpecificChara == true)
                            seSupported = key._seCharaTypeData._specificCharaIdList?.Contains(charaId) == true;
                        if (key._seData?._play == true && (key._seCharaTypeData?._enabledCharaType == true ||
                            key._seCharaLinkSettings?._enable == true || key._se3DPanningSettings?._enable == true))
                        {
                            Warning($"frame {key._frame}: character-linked/type-filtered/3D SE is unsupported; SE omitted.");
                            seSupported = false;
                        }
                        if (key._motionSeSettings?._enable == true)
                            Warning($"frame {key._frame}: authored motion SE is unsupported.");
                        if (seSupported) AddEvent(cut, key._seData, Channel.Se, key._frame, banks);
                        if (key._voiceData?._enable == true && key._voiceData._play)
                        {
                            if (key._voiceData._type == 1 && cut.Voice != null)
                                AddEvent(cut, new SoundData { _enable = true, _play = true,
                                    _sheetName = cut.Voice.SheetName,
                                    _id = cut.Voice.CueId.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                                    Channel.Voice, key._frame, banks);
                            else if (key._voiceData._type != 1)
                                Warning($"frame {key._frame}: gacha voice type {key._voiceData._type} is not dispatched by native 0x4704690.");
                        }
                        // Native AlterUpdate_Sound 0x48220F0 dispatches BGM, SE, voice, then environment.
                        AddEvent(cut, key._envData, Channel.Environment, key._frame, banks);
                    }
                }
            }
        }
        finally { foreach (var bank in banks.Values) bank.Dispose(); }
        cut.Events.Sort((a, b) => a.Frame != b.Frame ? a.Frame.CompareTo(b.Frame) : a.Order.CompareTo(b.Order));
        // Only PCM clips survive preparation. No file, ACB/AWB reader, decoder or streaming callback is retained.
    }

    /// <summary>Legacy single-cut selection. Multi-cut callers use GetPreparedVoice(instanceId).</summary>
    public GachaVoiceCue PreparedVoice { get; private set; }
    public int PreparedVoiceCount => cuts.Sum(c => c.Events.Count(e => e.Channel == Channel.Voice && e.Cue != null));
    public GachaVoiceCue GetPreparedVoice(int instanceId) => cuts.Find(c => c.InstanceId == instanceId)?.Voice;
    public double AudioTimeSeconds => audioTime;
    /// <summary>Triggered handles/tails remaining after the last tick, never future keys.</summary>
    public bool HasPendingAudio => active.Count != 0;

    private static GachaVoiceCue ResolveLocalVoice(int cardId, int charaId)
    {
        // Same local master choice as UmaDatabaseController. Do not access account data or FilePath.
        string file = Config.Instance.WorkMode == WorkMode.Standalone ? "master_umaviewer.mdb" : "master.mdb";
        string path = Path.Combine(Config.Instance.MainPath, "master", file);
        if (!File.Exists(path)) throw new FileNotFoundException("local master database missing", path);
        var settings = new SqliteConnectionStringBuilder { DataSource = path, ReadOnly = true, FailIfMissing = true };
        using (var connection = new SqliteConnection(settings.ConnectionString))
        {
            connection.Open();
            return GachaVoiceResolver.Resolve(connection, cardId, charaId);
        }
    }

    private static bool SkippedAtEntry(Cut cut, int frame) =>
        frame < 0 || (cut.EntryFrame > 0 && frame <= cut.EntryFrame);

    private void AddEvent(Cut cut, SoundData data, Channel channel, int frame, Dictionary<string, Bank> banks)
    {
        if (data == null || !data._enable) return;
        // AlterUpdate_Sound 0x48220F0: SE has play/stop only. Race-only/keep-BGM switches
        // belong to BGM, not a universal policy applied to every sound channel.
        var item = new Event { Frame = frame, Order = cut.Events.Count, Channel = channel, Data = data,
            Play = data._play && !(channel == Channel.Bgm && data._playRaceOnly),
            SetVolume = channel != Channel.Se && data._isVolume,
            Stop = !data._play && (channel == Channel.Se || !data._isVolume) };
        if (channel == Channel.Environment && item.Play &&
            (string.IsNullOrEmpty(data._sheetName) || string.IsNullOrEmpty(data._id)))
        {
            // RaceSkillCutInHelper.OnPlayEnvSound 0x4713540: empty play selector means StopEnv.
            item.Play = false; item.Stop = true;
        }
        if (!item.Play && !item.SetVolume && !item.Stop) return;
        if (item.SetVolume && (!Finite(data._volume) || data._volume < 0f || data._volume > 1f ||
            data._fadeDurationMilliseconds < 0 || !GachaAudioFade.Supports(data._fadeCurveId)))
        {
            Warning($"frame {frame}: invalid/undecoded {channel} volume fade for '{data._id}'; key omitted.");
            return;
        }
        if (channel == Channel.Se && data._stopFadeDurationMilliseconds < 0)
        {
            Warning($"frame {frame}: invalid SE stop fade for '{data._id}'; key omitted.");
            return;
        }
        if (!item.Play)
        {
            // Native BGM/SE controls match exact selectors over the helper's handle list (not
            // worksheet track numbers); environment controls address its single current handle.
            // Control keys need no ACB lookup and must not acquire a guessed wildcard meaning.
            if (channel != Channel.Environment &&
                (string.IsNullOrEmpty(data._sheetName) || string.IsNullOrEmpty(data._id)))
            {
                Warning($"frame {frame}: {channel} control without sheet/cue requires native global routing; omitted.");
                return;
            }
            cut.Events.Add(item);
            return;
        }
        if (string.IsNullOrEmpty(data._sheetName) || string.IsNullOrEmpty(data._id))
        {
            Warning($"frame {frame}: {channel} play requires an authored sheet and cue " +
                $"(sheet='{data._sheetName}', cue='{data._id}'); omitted.");
            return;
        }
        if ((channel == Channel.Bgm || channel == Channel.Environment) &&
            int.TryParse(data._id, out _))
        {
            // 0x4803370 treats numeric BGM as a GLOBAL Bgm enum; 0x4713540 treats environment
            // as a NAME. GachaAcbCueSheet.ResolveName's numeric CueId path is not either mapping.
            Warning($"frame {frame}: numeric {channel} selector '{data._id}' requires native routing, not ACB CueId; omitted.");
            return;
        }
        Bank bank = ResolveBank(data._sheetName, channel, banks.Values);
        if (bank == null || !LoadMetadata(bank)) return;
        string cueName = ResolveCue(bank, data._id);
        if (cueName == null) return;
        item.Cue = LoadCue(bank, cueName, bank.Name + "\n" + cueName);
        if (item.Cue == null) return;
        if (((channel != Channel.Se && data._loop) || item.Cue.IntrinsicLoop) &&
            (item.Cue.PartialLoop || channel == Channel.Voice))
        {
            Warning($"{bank.Name} / {cueName}: subrange/voice looping unsupported; cue omitted.");
            return;
        }
        cut.Events.Add(item);
    }

    private Bank ResolveBank(string sheet, Channel channel, IEnumerable<Bank> banks)
    {
        string selector = sheet.Replace('\\', '/');
        if (selector.EndsWith(".acb", StringComparison.Ordinal) || selector.EndsWith(".awb", StringComparison.Ordinal))
            selector = selector.Substring(0, selector.Length - 4);
        var all = banks.ToList();
        var matches = all.Where(b => b.Name == selector || Path.GetFileName(b.Name) == selector).ToList();
        if (matches.Count == 0 && channel == Channel.Se)
        {
            // Authentic _dump_oct/stringliterals.json: "snd_sfx_{0}". The asset index,
            // including AWB-only banks, determines availability. Never fall through to a voice ACB.
            string native = string.Format("snd_sfx_{0}", selector);
            matches = all.Where(b => Path.GetFileName(b.Name) == native).ToList();
        }
        else if (matches.Count == 0)
        {
            // Unknown prefix is accepted only when the entire asset index has one matching bank.
            matches = all.Where(b => Path.GetFileName(b.Name).EndsWith("_" + selector, StringComparison.Ordinal)).ToList();
        }
        if (matches.Count != 1)
        {
            Warning($"{channel} sheet '{sheet}': expected one indexed bank, found {matches.Count}" +
                (matches.Count == 0 ? "." : " (" + string.Join(", ", matches.Select(b => b.Name)) + ")."));
            return null;
        }
        if (matches[0].Acb == null)
        {
            // The inspected gacha_100101 SFX bank has an indexed AWB but no indexed ACB.
            // An AWB's wave order does not identify its cue, even when only one wave exists.
            Warning($"{matches[0].Name}: indexed AWB has no indexed ACB cue metadata; cue playback unsupported.");
            return null;
        }
        return matches[0];
    }

    private bool LoadMetadata(Bank bank)
    {
        if (bank.Loaded) return bank.Sheet != null;
        bank.Loaded = true;
        try
        {
            bank.Metadata = File.ReadAllBytes(LocalPath(bank.Acb));
            bank.Sheet = new GachaAcbCueSheet(bank.Metadata);
            return true;
        }
        catch (Exception ex)
        {
            bank.Dispose();
            Warning($"ACB metadata '{bank.Acb?.Name}': {ex.Message}");
            return false;
        }
    }

    private string ResolveCue(Bank bank, string authored)
    {
        try { return bank.Sheet.ResolveName(authored); }
        catch (Exception ex) { Warning($"{bank.Name}: {ex.Message}"); return null; }
    }

    private Cue LoadCue(Bank bank, string name, string identity)
    {
        if (clips.TryGetValue(identity, out var cached)) return cached;
        clips.Add(identity, null); // Cache failure too; never decode or warn on every key.
        AudioClip clip = null;
        try
        {
            var plan = bank.Sheet.Compile(name);
            foreach (string gap in plan.Limitations) Warning(gap);
            var decoded = new Dictionary<string, GachaAcbCueSheet.Pcm>(StringComparer.Ordinal);
            var waves = new List<GachaAcbCueSheet.Pcm>();
            foreach (var part in plan.Parts)
            {
                if (!decoded.TryGetValue(part.Identity, out var pcm))
                {
                    if (part.Memory)
                    {
                        using (var stream = new MemoryStream(bank.Metadata, false))
                        using (var acb = new AcbReader(stream))
                        using (var awb = acb.GetAwb()) pcm = Decode(awb, part.Id);
                    }
                    else
                    {
                        if (bank.Awb == null) throw new FileNotFoundException("no indexed external AWB");
                        using (var stream = File.OpenRead(LocalPath(bank.Awb)))
                        using (var awb = new AwbReader(stream)) pcm = Decode(awb, part.Id);
                    }
                    decoded.Add(part.Identity, pcm);
                }
                waves.Add(pcm); // An occurrence, not a set: repeated notes retain their order/delay.
            }
            var mixed = GachaAcbCueSheet.Mix(plan, waves);
            clip = AudioClip.Create(identity.Replace('\n', '/'), mixed.Frames, mixed.Channels, mixed.SamplingRate, false);
            if (!clip.SetData(mixed.Samples, 0)) throw new InvalidDataException("AudioClip rejected decoded PCM");
            var result = new Cue
            {
                Identity = identity, Clip = clip, IntrinsicLoop = mixed.Loop,
                PartialLoop = mixed.Loop && (mixed.LoopStart != 0 || mixed.LoopEnd != mixed.Frames)
            };
            clips[identity] = result;
            return result;
        }
        catch (Exception ex)
        {
            DestroyOwned(clip);
            Warning($"audio '{bank.Name}' / '{name}': {ex.Message}");
            return null;
        }
    }

    private static GachaAcbCueSheet.Pcm Decode(AwbReader awb, int waveId)
    {
        if (!awb.Waves.Any(w => w.WaveId == waveId))
            throw new InvalidDataException($"ACB-referenced wave {waveId} is absent from AWB");
        // Same game HCA conversion as UmaViewerBuilder.LoadAudio. Only finite PCM survives.
        // The owning ACB/AWB is also disposed: UmaWaveStream does not close its nested stream.
        using (var stream = new UmaWaveStream(awb, waveId))
        {
            bool loop = stream.Loop;
            long loopStart = stream.LoopStartSample, loopEnd = stream.LoopEndSample;
            stream.Loop = false;
            int channels = stream.WaveFormat.Channels;
            int bytesPerSample = stream.WaveFormat.BitsPerSample / 8;
            int sampleRate = stream.WaveFormat.SampleRate;
            if (channels <= 0 || bytesPerSample <= 0 || sampleRate <= 0)
                throw new InvalidDataException("invalid HCA PCM format");
            long frames = stream.Length / channels / bytesPerSample;
            if (frames <= 0 || frames > int.MaxValue / channels)
                throw new InvalidDataException("PCM length exceeds supported AudioClip dimensions");
            var samples = new float[checked((int)frames * channels)];
            var provider = stream.ToSampleProvider();
            int offset = 0;
            while (offset < samples.Length)
            {
                int read = provider.Read(samples, offset, Math.Min(samples.Length - offset, 8192));
                if (read <= 0) throw new EndOfStreamException("HCA ended before its declared sample count");
                offset += read;
            }
            return new GachaAcbCueSheet.Pcm
            {
                Samples = samples, Channels = channels, SamplingRate = sampleRate,
                Loop = loop, LoopStart = loopStart, LoopEnd = loopEnd
            };
        }
    }

    private static string LocalPath(UmaDatabaseEntry entry)
    {
        // Path is pure/local; FilePath may synchronously auto-download and MUST NOT be used here.
        string path = entry.Path;
        if (!File.Exists(path)) throw new FileNotFoundException($"local resource missing: {entry.Name} ({path})");
        return path;
    }

    /// <summary>
    /// Advance using SESSION time, not the selected cut's local clock. A normal cut change does not
    /// Reset. An explicit seek rebuilds ALL preceding cut entries/exits silently (wait history is
    /// intentionally discarded), then starts only survivors. Pass waiting=true on the frame a wait
    /// is entered, so a wait AT a cut end defers cleanup/next-cut keys until Continue. Prepare
    /// retains the single-cut API (its session clock is its local clock).
    /// </summary>
    public void Evaluate(float sessionSeconds, bool playing, float speed, bool seeking) =>
        Evaluate(sessionSeconds, playing, speed, seeking, false);

    public void Evaluate(float sessionSeconds, bool playing, float speed, bool seeking, bool waiting)
    {
        ThrowIfDisposed();
        if (!root) return;
        if (!Finite(sessionSeconds) || !Finite(speed))
        {
            Warning("non-finite playback time/speed; audio paused.");
            PauseSources(); return;
        }
        float time = Mathf.Max(0f, sessionSeconds);
        if (!evaluated || seeking || time < previousTime) Reset();
        audioTime = time + waitOffset;
        while (nextCut < cuts.Count)
        {
            Cut cut = cuts[nextCut];
            if (time < cut.Start) break;
            float local = cut.EntryTime + Mathf.Clamp(time - cut.Start, 0f, cut.Duration);
            int frame = GachaTimelineMath.Frame(local);
            while (nextEvent < cut.Events.Count && cut.Events[nextEvent].Frame <= frame)
            {
                Event item = cut.Events[nextEvent++];
                Apply(item, cut.Start + (double)(GachaTimelineMath.Seconds(item.Frame) - cut.EntryTime) + waitOffset);
            }
            if (time < cut.End || (waiting && time == cut.End)) break;
            // Deliver the outgoing cut's final keys BEFORE native cleanup and the incoming keys.
            EndCut(cut, cut.End + waitOffset);
            nextCut++; nextEvent = 0;
        }
        evaluated = true; previousTime = time;
        SetPlaybackState(playing, speed);
    }

    /// <summary>Pause/resume ALL retained handles without consuming keys or resetting their clocks.</summary>
    public void SetPlaybackState(bool playing, float speed)
    {
        ThrowIfDisposed();
        if (!root) return;
        bool supported = Finite(speed) && speed >= 0f && speed <= 3f;
        if (!supported) Warning($"audio speed {speed} unsupported; audio muted at this rate.");
        UpdateSources(playing && supported && speed > 0f, supported ? speed : 0f);
    }

    /// <summary>
    /// WaitTap/WaitVoiceEnd advances existing audio, delays and fades, NEVER future cut keys.
    /// Pass the presentation delta ALREADY scaled by speed. Explicit Pause consumes no time.
    /// </summary>
    public void EvaluateDuringWait(float presentationDeltaSeconds, bool playing, float speed)
    {
        ThrowIfDisposed();
        if (!evaluated || !root) return;
        if (!Finite(presentationDeltaSeconds) || presentationDeltaSeconds < 0 || !Finite(speed))
        {
            Warning("invalid wait audio delta/speed; audio paused.");
            PauseSources(); return;
        }
        if (playing && speed > 0f && speed <= 3f) waitOffset += presentationDeltaSeconds;
        audioTime = previousTime + waitOffset;
        SetPlaybackState(playing, speed);
    }

    /// <summary>
    /// Native gacha waits query AudioManager.IsPlayVoice 0x44A9470 -> 0x8435A0 (Prep OR Playing),
    /// not future keys, the current cut, or all SE. Retained voices and their scheduled silence count;
    /// after Unity playback has actually started, its completion status wins over a PCM estimate.
    /// </summary>
    public bool HasPendingVoice => active.Any(IsPendingVoice);

    private bool IsPendingVoice(Playback state)
    {
        if (state.Event.Channel != Channel.Voice || audioTime >= state.StopTime) return false;
        if (state.ObservedPlaying)
            return state.Source && (!state.Running || state.Source.isPlaying); // paused is not completed
        return audioTime < state.StartTime + ClipSeconds(state);
    }

    /// <summary>Estimated presentation seconds at 1x. Use HasPendingVoice for actual completion gating.</summary>
    public float RemainingVoiceTime
    {
        get
        {
            double remaining = 0;
            foreach (var state in active)
            {
                if (!IsPendingVoice(state)) continue;
                double end = state.StartTime + ClipSeconds(state);
                if (state.ObservedPlaying && state.Source)
                    end = audioTime + (double)(state.Source.clip.samples - state.Source.timeSamples) / state.Source.clip.frequency;
                remaining = Math.Max(remaining, Math.Min(end, state.StopTime) - audioTime);
            }
            return (float)Math.Max(0, remaining);
        }
    }

    private static double ClipSeconds(Playback state) =>
        (double)state.Event.Cue.Clip.samples / state.Event.Cue.Clip.frequency;

    private void UpdateSources(bool audible, float speed)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Playback state = active[i];
            AudioClip clip = state.Event.Cue.Clip;
            bool sourcePlaying = state.Source && state.Source.isPlaying;
            if (state.Running && sourcePlaying) state.ObservedPlaying = true;
            double elapsedSamples = Math.Max(0d, audioTime - state.StartTime) * clip.frequency;
            bool nativeVoice = state.Event.Channel == Channel.Voice && state.ObservedPlaying;
            bool finished = nativeVoice ? (!state.Source || (state.Running && !sourcePlaying)) :
                (!state.Loop && elapsedSamples >= clip.samples);
            if (audioTime >= state.StopTime || finished)
            {
                RemoveAt(i); continue;
            }
            if (!state.Source)
            {
                state.Source = root.AddComponent<AudioSource>();
                state.Source.playOnAwake = false;
                state.Source.spatialBlend = 0f;
                state.Source.clip = clip;
                state.Source.loop = state.Loop;
                state.Source.timeSamples = (int)(elapsedSamples % clip.samples);
            }
            state.Source.volume = state.Volume.Evaluate(audioTime);
            if (speed > 0f) state.Source.pitch = speed;
            // Keys trigger on native rounded frames. ACB note delays are retained as PCM silence.
            bool ready = audible;
            if (ready && !state.Running)
            {
                if (state.Started)
                {
                    // Explicit Pause holds the clock. Muted/unsupported playback may advance it:
                    // resume those surviving handles at the new clock, without re-firing keys.
                    if (audioTime > state.PausedAt) state.Source.timeSamples = (int)(elapsedSamples % clip.samples);
                    state.Source.UnPause();
                }
                else
                {
                    int sample = (int)(elapsedSamples % clip.samples);
                    state.Source.timeSamples = sample;
                    state.Source.Play();
                    state.Source.timeSamples = sample;
                    state.Started = true;
                }
                state.Running = true;
                state.ObservedPlaying |= state.Source.isPlaying;
            }
            else if (!ready && state.Running)
            {
                state.Source.Pause(); state.Running = false; state.PausedAt = audioTime;
            }
        }
    }

    private void Apply(Event item, double time)
    {
        // Expire at the EVENT's time, not the final evaluation time: one call may cross many cuts.
        PruneAt(time);
        if (item.Play)
        {
            bool alreadyPlaying = false;
            if (item.Channel == Channel.Voice)
            {
                // Native gacha system voice (0x4704690 -> 0x44B0FC0), not cut-owned voice.
                StopVoices();
            }
            else if (item.Channel == Channel.Environment)
            {
                // Gacha overrides CutInSoundController's environment route. The helper owns ONE
                // persistent _envPlayback at +0x2F0 (0x4713540/0x4713980), outside cut cleanup.
                foreach (var state in active)
                {
                    if (state.Event.Channel != Channel.Environment || state.Detached) continue;
                    if (SameSelector(state.Event.Data, item.Data)) alreadyPlaying = true;
                    else BeginStop(state, time, GachaAudioNative.DefaultStopMilliseconds, true);
                }
            }
            else if (item.Channel == Channel.Bgm)
            {
                // 0x4802B30 reuses a live identical sheet/id and retains other BGM handles.
                // Do not impose a guessed monophonic replacement/ACF voice limit here.
                alreadyPlaying = active.Any(state => state.Event.Channel == Channel.Bgm &&
                    !state.Detached && SameSelector(state.Event.Data, item.Data));
            }
            if (!alreadyPlaying)
            {
                float initial = item.Channel == Channel.Environment && item.SetVolume &&
                    item.Data._fadeDurationMilliseconds == 0 ? item.Data._volume : 1f;
                active.Add(new Playback { Event = item, StartTime = time, Volume = new GachaAudioFade(initial) });
            }
        }
        if (item.Stop)
        {
            foreach (var state in active)
            {
                if (!Matches(state, item) || state.StopTime <= time) continue;
                int duration = item.Channel == Channel.Se ? item.Data._stopFadeDurationMilliseconds :
                    GachaAudioNative.DefaultStopMilliseconds;
                BeginStop(state, time, duration, item.Channel != Channel.Bgm);
            }
        }
        if (item.SetVolume)
        {
            foreach (var state in active)
                if (Matches(state, item) && state.StopTime > time)
                    state.Volume.Set(item.Data._volume, time, item.Data._fadeDurationMilliseconds, item.Data._fadeCurveId);
        }
    }

    private void EndCut(Cut cut, double time)
    {
        PruneAt(time);
        // RaceSkillCutInHelper.OnEndCutIn 0x47130E0 -> CutInHelper.EndCutIn_impl 0x46F1CA0
        // -> CutInSoundController.Cleanup 0x4802550 / CleanupBgm 0x48020D0. BGM always
        // fades here in gacha (_keepBgm is a RACE-only exception); SE uses its PLAY key's
        // authored stop fade. Already-detached stop tails must not be stopped a second time.
        foreach (var state in active)
        {
            if (state.Detached) continue;
            if (state.Event.Channel == Channel.Bgm)
                BeginStop(state, time, GachaAudioNative.DefaultStopMilliseconds, true);
            else if (state.Event.Channel == Channel.Se)
                BeginStop(state, time, state.Event.Data._stopFadeDurationMilliseconds, true);
        }
        // The helper's separate environment and AudioManager system voice are NOT in that list.
        if (cut.StopVoiceOnEnd) StopVoices();
    }

    private static void BeginStop(Playback state, double time, int milliseconds, bool detach)
    {
        // StopSe 0x4805460 and native environment/BGM Stop use Linear, not _fadeCurveId.
        state.Volume.Set(0f, time, milliseconds, 0);
        state.StopTime = time + milliseconds / 1000d;
        state.Detached |= detach;
    }

    private void StopVoices()
    {
        for (int i = active.Count - 1; i >= 0; i--)
            if (active[i].Event.Channel == Channel.Voice) RemoveAt(i);
    }

    private void PruneAt(double time)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Playback state = active[i];
            bool nativeVoice = state.Event.Channel == Channel.Voice && state.ObservedPlaying;
            bool finished = nativeVoice ? (!state.Source || (state.Running && !state.Source.isPlaying)) :
                (!state.Loop && time >= state.StartTime + ClipSeconds(state));
            if (time >= state.StopTime || finished)
                RemoveAt(i);
        }
    }

    private static bool SameSelector(SoundData left, SoundData right) =>
        string.Equals(left._sheetName, right._sheetName, StringComparison.Ordinal) &&
        string.Equals(left._id, right._id, StringComparison.Ordinal);

    private static bool Matches(Playback state, Event item)
    {
        if (state.Detached || state.Event.Channel != item.Channel) return false;
        if (item.Channel == Channel.Environment) return true; // 0x4713980 ignores selectors.
        if (item.Channel == Channel.Se && int.TryParse(state.Event.Data._id, out int played) &&
            int.TryParse(item.Data._id, out int stopped))
            return played == stopped && string.Equals(state.Event.Data._sheetName, item.Data._sheetName, StringComparison.Ordinal);
        return SameSelector(state.Event.Data, item.Data); // 0x4805460 / 0x4804F00, not waveform IDs.
    }

    /// <summary>
    /// Natural helper teardown AFTER evaluating the final cut. RaceSkillCutInHelper.Cleanup
    /// 0x470F760 fades its separate environment handle by 0.5s; this is not cut-exit cleanup.
    /// Keep ticking EvaluateDuringWait while HasPendingAudio to drain tails. User Stop/Cancel
    /// uses Reset/Dispose instead and immediately releases all playback. Safe to call repeatedly.
    /// </summary>
    public void Complete()
    {
        ThrowIfDisposed();
        if (completed) return;
        if (!evaluated || nextCut < cuts.Count)
            throw new InvalidOperationException("Evaluate the final cut before completing audio.");
        completed = true;
        foreach (var state in active)
            if (!state.Detached && state.Event.Channel == Channel.Environment)
                BeginStop(state, audioTime, GachaAudioNative.DefaultStopMilliseconds, true);
    }

    private void PauseSources()
    {
        foreach (var state in active)
        {
            if (state.Source && state.Running) { state.Source.Pause(); state.PausedAt = audioTime; }
            state.Running = false;
        }
    }

    private void RemoveAt(int index)
    {
        var source = active[index].Source;
        if (source)
        {
            source.Stop();
            source.clip = null;
            DestroyOwned(source);
        }
        active.RemoveAt(index);
    }

    private void ClearActive()
    {
        for (int i = active.Count - 1; i >= 0; i--) RemoveAt(i);
    }

    /// <summary>Stop and rewind event state, retaining prepared clips for replay.</summary>
    public void Reset()
    {
        ClearActive();
        nextCut = nextEvent = 0;
        evaluated = completed = false;
        previousTime = 0f; audioTime = waitOffset = 0d;
    }

    private void ReleaseClips()
    {
        foreach (var cue in clips.Values) if (cue != null) DestroyOwned(cue.Clip);
        clips.Clear();
    }

    public void Dispose()
    {
        if (disposed) return;
        Reset();
        ReleaseClips();
        cuts.Clear();
        DestroyOwned(root);
        disposed = true;
    }

    private static void DestroyOwned(Object value)
    {
        if (!value) return;
        if (Application.isPlaying) Object.Destroy(value);
        else Object.DestroyImmediate(value);
    }

    private void Warning(string message)
    {
        if (warnings.Add(message)) warn?.Invoke("Gacha audio: " + message);
    }

    private void ThrowIfDisposed()
    {
        if (disposed) throw new ObjectDisposedException(nameof(GachaAudioTrack));
    }

    private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
}
