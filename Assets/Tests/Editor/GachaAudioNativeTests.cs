using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Reflection;
using Gallop.CutIn.Cutt;
using UnityEngine;
using Object = UnityEngine.Object;
using Mono.Data.Sqlite;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaAudioNativeTests
    {
        [TestCase(0, 0.5f)]
        [TestCase(1, 0.125f)]
        [TestCase(2, 0.875f)]
        [TestCase(3, 0.5f)]
        [TestCase(4, 0.03125f)]
        [TestCase(5, 0.96875f)]
        [TestCase(6, 0.5f)]
        public void NativeFadeCurvesKeepDecodedMidpoints(int curve, float expected)
        {
            Assert.That(GachaAudioFade.Sample(0, 1, 0.5f, curve), Is.EqualTo(expected).Within(0.000001f));
            Assert.That(GachaAudioFade.Sample(0, 1, 0, curve), Is.Zero);
            Assert.That(GachaAudioFade.Sample(0, 1, 1, curve), Is.EqualTo(1));
        }

        [Test]
        public void RetargetedFadeStartsAtItsCurrentValue()
        {
            var fade = new GachaAudioFade(1);
            fade.Set(0, 0, 1000, 0);
            Assert.That(fade.Evaluate(0.5), Is.EqualTo(0.5f));
            fade.Set(1, 0.5, 1000, 0);
            Assert.That(fade.Evaluate(0.5), Is.EqualTo(0.5f));
            Assert.That(fade.Evaluate(1), Is.EqualTo(0.75f));
            Assert.That(fade.Evaluate(1.5), Is.EqualTo(1));
        }

        [Test]
        public void VoiceUsesCardFilteredMaximumPriorityAndExplicitCueId()
        {
            using var connection = new SqliteConnection("Data Source=:memory:;Version=3;New=True;");
            connection.Open();
            using(var command = connection.CreateCommand())
            {
                command.CommandText = @"CREATE TABLE character_system_lottery(id INTEGER, per INTEGER, priority INTEGER,
                    sys_text_id INTEGER, trigger INTEGER, chara_id INTEGER, card_id INTEGER);
                    CREATE TABLE character_system_text(character_id INTEGER, voice_id INTEGER, cue_sheet TEXT, cue_id INTEGER, gender INTEGER);
                    INSERT INTO character_system_lottery VALUES(1,100,0,8001,8000,0,0),(2,10,2,8002,8000,1089,108902),(3,100,9,8003,8000,1089,108901);
                    INSERT INTO character_system_text VALUES(1089,8001,'common_sheet',17,0),(1089,8002,'card_sheet',43,0),(1089,8003,'other_card',99,0);
                    PRAGMA query_only=ON;";
                command.ExecuteNonQuery();
            }
            var voice = GachaVoiceResolver.Resolve(connection, 108902, 1089, total => { Assert.That(total, Is.EqualTo(10)); return 0; });
            Assert.That(voice.LotteryId, Is.EqualTo(2));
            Assert.That(voice.CueId, Is.EqualTo(43));
            Assert.That(voice.SheetName, Is.EqualTo("card_sheet"));
            using var readOnly = connection.CreateCommand(); readOnly.CommandText = "PRAGMA query_only";
            Assert.That(Convert.ToInt32(readOnly.ExecuteScalar()), Is.EqualTo(1));
        }

        [Test]
        public void CompoundCuePreservesDelaysOccurrencesAndGainWithoutNormalization()
        {
            var pcm = new GachaAcbCueSheet.Pcm { Channels = 1, SamplingRate = 1000, Samples = new[] { 1f, 1f } };
            var plan = new GachaAcbCueSheet.Plan { Parts = new List<GachaAcbCueSheet.Part>
            {
                new GachaAcbCueSheet.Part { Channels=1, SamplingRate=1000, NumSamples=2, StartMicroseconds=0, Gain=0.5f, LoopFlag=1 },
                new GachaAcbCueSheet.Part { Channels=1, SamplingRate=1000, NumSamples=2, StartMicroseconds=1000, Gain=0.75f, LoopFlag=1 }
            }};
            var mixed = GachaAcbCueSheet.Mix(plan, new[] { pcm, pcm });
            Assert.That(mixed.Samples, Is.EqualTo(new[] { 0.5f, 1.25f, 0.75f }));
            Assert.That(mixed.Loop, Is.False);
        }

        [Test]
        public void DelayedCueKeepsLeadingSilenceAndDelayInItsCompletionLength()
        {
            var pcm = new GachaAcbCueSheet.Pcm { Channels = 1, SamplingRate = 1000, Samples = new[] { 1f, 1f } };
            var plan = new GachaAcbCueSheet.Plan { Parts = new[] { new GachaAcbCueSheet.Part
                { Channels = 1, SamplingRate = 1000, NumSamples = 2, StartMicroseconds = 3000, Gain = 1, LoopFlag = 1 } } };
            var mixed = GachaAcbCueSheet.Mix(plan, new[] { pcm });
            Assert.That(mixed.Samples, Is.EqualTo(new[] { 0f, 0f, 0f, 1f, 1f }));
            Assert.That(mixed.Frames, Is.EqualTo(5));
        }

        [Test]
        public void CompoundCueRejectsMismatchedFormatsInsteadOfInventingResampling()
        {
            var plan = new GachaAcbCueSheet.Plan { Parts = new[] { new GachaAcbCueSheet.Part
                { Channels=1, SamplingRate=48000, NumSamples=2, Gain=1, LoopFlag=1 } } };
            var pcm = new GachaAcbCueSheet.Pcm { Channels=1, SamplingRate=44100, Samples=new[]{0f,1f} };
            Assert.Throws<System.IO.InvalidDataException>(() => GachaAcbCueSheet.Mix(plan, new[] { pcm }));
        }
    }
}

namespace UmaViewer.Fidelity.Tests
{
    // Prepared PCM fixtures exercise the real owner/scheduler without database, ACB, HCA or files.
    // Reflection seeds ONLY play events; authored control keys go through the public preparation API.
    public class GachaAudioOwnershipTests
    {
        const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        GameObject owner;
        GachaAudioTrack audio;
        List<string> warnings;

        [SetUp]
        public void SetUp()
        {
            owner = new GameObject("AudioOwnershipFixture");
            warnings = new List<string>();
            audio = new GachaAudioTrack(owner.transform, new Dictionary<string, UmaDatabaseEntry>(), warnings.Add);
        }

        [TearDown]
        public void TearDown()
        {
            audio?.Dispose();
            if (owner) Object.DestroyImmediate(owner);
        }

        static object Read(object value, string field) => value.GetType().GetField(field, Fields).GetValue(value);
        static void Write(object value, string field, object data) => value.GetType().GetField(field, Fields).SetValue(value, data);
        IList Active => (IList)Read(audio, "active");
        IList Cuts => (IList)Read(audio, "cuts");
        static object Create(string type) => Activator.CreateInstance(typeof(GachaAudioTrack).GetNestedType(type, BindingFlags.NonPublic), true);
        static TimelineSoundData Track(params TimelineKeySoundData[] keys) => new TimelineSoundData
        {
            _keys = new TimelineKeySoundDataList { thisList = keys.ToList() }
        };
        static SoundData Control(string sheet = null, string cue = null, int stop = 0) =>
            new SoundData { _enable = true, _sheetName = sheet, _id = cue, _stopFadeDurationMilliseconds = stop };
        static SoundData Volume(float value, int duration, string sheet = null, string cue = null) =>
            new SoundData { _enable = true, _isVolume = true, _volume = value,
                _fadeDurationMilliseconds = duration, _sheetName = sheet, _id = cue };

        void Cut(int id, float start, float duration, int entryFrame = 0, bool stopVoice = false,
            params TimelineSoundData[] tracks) =>
            audio.PrepareCut(id, start, entryFrame, duration, tracks, 1, 1, stopVoice);
        object CutData(int id) => Cuts.Cast<object>().Single(c => (int)Read(c, "InstanceId") == id);
        void Evaluate(float time, bool seek = false, bool waiting = false) => audio.Evaluate(time, false, 1, seek, waiting);
        object[] States(string channel) => Active.Cast<object>().Where(s => Read(Read(s, "Event"), "Channel").ToString() == channel).ToArray();
        static double StartedAt(object state) => (double)Read(state, "StartTime");
        static double StoppedAt(object state) => (double)Read(state, "StopTime");
        static AudioSource Source(object state) => (AudioSource)Read(state, "Source");
        float Gain(object state) => ((GachaAudioFade)Read(state, "Volume")).Evaluate(audio.AudioTimeSeconds);

        SoundData Play(int cut, int frame, string channel, string name = "cue", float seconds = 10,
            int stop = 0, bool loop = false)
        {
            string identity = "fixture/" + channel + "/" + name;
            var cache = (IDictionary)Read(audio, "clips");
            object cue = cache[identity];
            if (cue == null)
            {
                cue = Create("Cue");
                // Silence: even tests that exercise Play/Pause must not emit test tones in the editor.
                var clip = AudioClip.Create(identity, (int)(seconds * 48000), 1, 48000, false);
                Write(cue, "Identity", identity); Write(cue, "Clip", clip);
                cache.Add(identity, cue);
            }
            var data = new SoundData { _enable = true, _play = true, _sheetName = "fixture", _id = name,
                _loop = loop, _stopFadeDurationMilliseconds = stop };
            object key = Create("Event");
            Write(key, "Frame", frame); Write(key, "Order", -1); Write(key, "Data", data);
            Write(key, "Channel", Enum.Parse(typeof(GachaAudioTrack).GetNestedType("Channel", BindingFlags.NonPublic), channel));
            Write(key, "Play", true); Write(key, "Cue", cue);
            var events = (IList)Read(CutData(cut), "Events");
            events.Add(key);
            var ordered = events.Cast<object>().OrderBy(e => (int)Read(e, "Frame")).ThenBy(e => (int)Read(e, "Order")).ToArray();
            events.Clear(); foreach (object item in ordered) events.Add(item);
            return data;
        }

        [Test]
        public void EnvironmentHandleSurvivesCutEntryAndIdenticalCueDoesNotRestart()
        {
            Cut(0, 0, 1); Cut(1, 1, 2);
            Play(0, 0, "Environment", loop: true); Play(1, 0, "Environment", loop: true);
            Evaluate(0); object state = States("Environment").Single(); var source = Source(state);
            Evaluate(1.25f);
            Assert.That(States("Environment"), Is.EqualTo(new[] { state }));
            Assert.That(Source(state), Is.SameAs(source));
            Assert.That(StartedAt(state), Is.Zero);
            Assert.That(StoppedAt(state), Is.EqualTo(double.PositiveInfinity));
        }

        [Test]
        public void CutEndKeepsAuthoredSeTailButNotFutureKeys()
        {
            Cut(0, 0, 1); Cut(1, 1, 0.1f); Cut(2, 1.1f, 2);
            Play(0, 15, "Se", "tail", stop: 1200); Play(0, 60, "Se", "unreachable");
            Evaluate(0.5f); object state = States("Se").Single();
            Evaluate(1.25f);
            Assert.That(States("Se"), Is.EqualTo(new[] { state }));
            Assert.That(StoppedAt(state), Is.EqualTo(2.2).Within(0.00001));
            Assert.That(Gain(state), Is.EqualTo(1f - 0.25f / 1.2f).Within(0.00001));
            Evaluate(2.21f); Assert.That(States("Se"), Is.Empty);
        }

        [Test]
        public void GachaBgmUsesNativeCleanupFadeEvenWhenKeepBgmIsSet()
        {
            Cut(0, 0, 1); Cut(1, 1, 2);
            Play(0, 0, "Bgm", loop: true, stop: 9000)._keepBgm = true;
            Evaluate(1.25f); object state = States("Bgm").Single();
            Assert.That(StoppedAt(state), Is.EqualTo(1.5));
            Assert.That(Gain(state), Is.EqualTo(0.5f));
            Evaluate(1.5f); Assert.That(States("Bgm"), Is.Empty);
        }

        [Test]
        public void EnvironmentReplacementFadesOldHandleAndVolumeControlsOnlyCurrentHandle()
        {
            Cut(0, 0, 1);
            Cut(1, 1, 3, tracks: new[] { Track(new TimelineKeySoundData
                { _frame = 3, _envData = Volume(0.25f, 0, "unrelated", "ignored") }) });
            Play(0, 0, "Environment", "old", loop: true);
            Play(1, 0, "Environment", "new", loop: true);
            Evaluate(0); var old = States("Environment").Single();
            Evaluate(1.25f);
            var current = States("Environment").Single(s => !ReferenceEquals(s, old));
            Assert.That(Gain(old), Is.EqualTo(0.5f).Within(0.00001));
            Assert.That(StoppedAt(old), Is.EqualTo(1.5));
            Assert.That(Gain(current), Is.EqualTo(0.25f));
            Evaluate(1.5f); Assert.That(States("Environment"), Is.EqualTo(new[] { current }));
        }

        [Test]
        public void EnvironmentStopUsesNativeHalfSecondNotAuthoredSeStopDuration()
        {
            Cut(0, 0, 1);
            Cut(1, 1, 3, tracks: new[] { Track(new TimelineKeySoundData
                { _frame = 0, _envData = Control("unused", "not-a-selector", 7000) }) });
            Play(0, 0, "Environment", loop: true);
            Evaluate(1.25f); var state = States("Environment").Single();
            Assert.That(StoppedAt(state), Is.EqualTo(1.5));
            Assert.That(Gain(state), Is.EqualTo(0.5f));
            Assert.That(warnings, Is.Empty, "Environment controls must not try loading their unused selectors.");
            Evaluate(1.5f); Assert.That(States("Environment"), Is.Empty);
        }

        [Test]
        public void SeStopMatchesAcrossWorksheetTracksAndDoesNotAcquireChannelWildcardMeaning()
        {
            Cut(0, 0, 5, tracks: new[] {
                Track(),
                Track(new TimelineKeySoundData { _frame = 15, _seData = Control("fixture", "wanted", 1000) },
                      new TimelineKeySoundData { _frame = 30, _seData = Control() }) });
            Play(0, 0, "Se", "wanted"); Play(0, 0, "Se", "untouched");
            Evaluate(0.75f);
            var states = States("Se");
            Assert.That(states.Length, Is.EqualTo(2));
            Assert.That(states.Count(state => Math.Abs(Gain(state) - 0.75f) < 0.00001), Is.EqualTo(1));
            Assert.That(states.Count(state => Gain(state) == 1), Is.EqualTo(1));
            Evaluate(1.6f);
            Assert.That(States("Se").Length, Is.EqualTo(1));
            Assert.That(warnings.Any(w => w.Contains("without sheet/cue")), Is.True);
        }

        [Test]
        public void VolumeOnlySeKeyStillDispatchesNativeStopNotVolume()
        {
            var control = Volume(0.9f, 8000, "fixture", "cue");
            control._stopFadeDurationMilliseconds = 1000;
            Cut(0, 0, 5, tracks: new[] { Track(new TimelineKeySoundData { _frame = 15, _seData = control }) });
            Play(0, 0, "Se"); Evaluate(0.75f);
            var state = States("Se").Single();
            Assert.That(StoppedAt(state), Is.EqualTo(1.5));
            Assert.That(Gain(state), Is.EqualTo(0.75f).Within(0.00001));
        }

        [Test]
        public void ExplicitStopTailIsDetachedAndIsNotRestartedByNextCutCleanup()
        {
            Cut(0, 0, 1, tracks: new[] { Track(new TimelineKeySoundData
                { _frame = 15, _seData = Control("fixture", "cue", 2000) }) });
            Cut(1, 1, 3);
            Play(0, 0, "Se", stop: 0);
            Evaluate(1.25f);
            var state = States("Se").Single();
            Assert.That(StoppedAt(state), Is.EqualTo(2.5));
            Assert.That(Gain(state), Is.EqualTo(0.625f).Within(0.00001));
        }

        [Test]
        public void WaitAdvancesRetainedFadesAndVoiceButNeverFutureKeysOrPausedTime()
        {
            Cut(0, 0, 4, tracks: new[] { Track(new TimelineKeySoundData
                { _frame = 0, _envData = Volume(0, 2000) }) });
            Play(0, 0, "Environment", loop: true); Play(0, 0, "Voice", seconds: 3);
            Play(0, 30, "Voice", "future", seconds: 5);
            Evaluate(0);
            var env = States("Environment").Single();
            audio.EvaluateDuringWait(1, true, 1);
            Assert.That(audio.AudioTimeSeconds, Is.EqualTo(1));
            Assert.That(Gain(env), Is.EqualTo(0.5f));
            Assert.That(States("Voice").Single(), Is.Not.Null);
            audio.EvaluateDuringWait(4, false, 1);
            Assert.That(audio.AudioTimeSeconds, Is.EqualTo(1));
            Assert.That(Gain(env), Is.EqualTo(0.5f));
            Evaluate(0); // Resume at the held timeline time must not resubmit its frame-zero voice.
            Assert.That(StartedAt(States("Voice").Single()), Is.Zero);
            Evaluate(1);
            Assert.That(StartedAt(States("Voice").Single()), Is.EqualTo(2));
            Assert.That(audio.RemainingVoiceTime, Is.EqualTo(5).Within(0.0001));
        }

        [Test]
        public void WaitAtCutEndDefersExitAndIncomingKeysUntilContinue()
        {
            Cut(0, 0, 1, stopVoice: true); Cut(1, 1, 2);
            Play(0, 0, "Environment", loop: true); Play(0, 0, "Voice", seconds: 5);
            Play(1, 0, "Se"); Evaluate(0);
            Evaluate(1, waiting: true);
            Assert.That(audio.HasPendingVoice, Is.True);
            Assert.That(States("Se"), Is.Empty);
            audio.EvaluateDuringWait(0.25f, true, 1);
            Evaluate(1);
            Assert.That(audio.HasPendingVoice, Is.False);
            Assert.That(StartedAt(States("Se").Single()), Is.EqualTo(1.25));
            Assert.That(StartedAt(States("Environment").Single()), Is.Zero);
        }

        [Test]
        public void SeekRebuildsPrecedingCutsWithoutOldWaitOffsetAndRestartKeepsPreparedClips()
        {
            Cut(0, 0, 1); Cut(1, 1, 2);
            Play(0, 0, "Environment", loop: true); Play(0, 0, "Voice", seconds: 4);
            Evaluate(0); var originalSource = Source(States("Environment").Single());
            var clip = originalSource.clip;
            audio.EvaluateDuringWait(2, true, 1);
            Evaluate(1.25f, seek: true);
            Assert.That(audio.AudioTimeSeconds, Is.EqualTo(1.25));
            Assert.That(audio.RemainingVoiceTime, Is.EqualTo(2.75f).Within(0.0001));
            Assert.That(originalSource == null, Is.True);
            Assert.That(Source(States("Environment").Single()).clip, Is.SameAs(clip));
            Assert.That(StartedAt(States("Environment").Single()), Is.Zero);
            Evaluate(0, seek: true);
            Assert.That(audio.AudioTimeSeconds, Is.Zero);
            Assert.That(audio.HasPendingVoice, Is.True);
            Assert.That(Source(States("Environment").Single()).clip, Is.SameAs(clip));
        }

        [Test]
        public void SingleLargeAdvanceMatchesIncrementalCutCleanupAndFinalKeys()
        {
            Cut(0, 0, 1, tracks: new[] { Track(new TimelineKeySoundData
                { _frame = 30, _envData = Volume(0.25f, 0) }) });
            Cut(1, 1, 1); Cut(2, 2, 3);
            Play(0, 0, "Environment", loop: true); Play(0, 0, "Se", stop: 2000);
            Play(1, 0, "Se", "second", stop: 1000);
            Evaluate(0); Evaluate(0.5f); Evaluate(1); Evaluate(1.5f); Evaluate(2); Evaluate(2.25f);
            var expected = Active.Cast<object>().Select(s => new[] { StartedAt(s), StoppedAt(s), Gain(s) }).ToArray();
            Evaluate(2.25f, seek: true);
            var rebuilt = Active.Cast<object>().Select(s => new[] { StartedAt(s), StoppedAt(s), Gain(s) }).ToArray();
            Assert.That(rebuilt, Is.EqualTo(expected));
            Assert.That(Gain(States("Environment").Single()), Is.EqualTo(0.25f));
        }

        [Test]
        public void RepeatedCutInstancesReplaySeButReplaceOnlyPreviousSystemVoice()
        {
            Cut(0, 0, 1); Cut(1, 1, 2);
            Play(0, 0, "Se", stop: 2000); Play(1, 0, "Se", stop: 2000);
            Play(0, 0, "Voice", seconds: 8); Play(1, 0, "Voice", seconds: 8);
            Evaluate(0); var source = Source(States("Voice").Single());
            Evaluate(1.25f);
            Assert.That(States("Se").Length, Is.EqualTo(2));
            Assert.That(States("Voice").Length, Is.EqualTo(1));
            Assert.That(source == null, Is.True);
            Assert.That(StartedAt(States("Voice").Single()), Is.EqualTo(1));
            Assert.That(audio.HasPendingVoice, Is.True);
        }

        [Test]
        public void OnlyExplicitNativeRevealExitStopsRetainedSystemVoice()
        {
            Cut(0, 0, 1); Cut(1, 1, 1, stopVoice: true); Cut(2, 2, 1);
            Play(0, 0, "Voice", seconds: 10); Evaluate(1.5f);
            Assert.That(audio.HasPendingVoice, Is.True);
            Evaluate(2);
            Assert.That(audio.HasPendingVoice, Is.False);
        }

        [Test]
        public void MissingOrFutureVoiceDoesNotBlockWait()
        {
            Cut(0, 0, 3);
            Play(0, 30, "Voice"); Evaluate(0);
            Assert.That(audio.HasPendingVoice, Is.False);
            Assert.That(audio.RemainingVoiceTime, Is.Zero);
            Assert.That(States("Voice"), Is.Empty);
        }

        [Test]
        public void CompletedSourceDoesNotBlockOnItsLongPcmEstimateAndPausedSourceIsNotCompleted()
        {
            Cut(0, 0, 20); Play(0, 0, "Voice", seconds: 10); Evaluate(0);
            var state = States("Voice").Single();
            // Simulate the observed-start latch; no real player loop or audible playback needed.
            Write(state, "ObservedPlaying", true); Write(state, "Running", true);
            Source(state).Stop();
            Assert.That(audio.HasPendingVoice, Is.False);
            Write(state, "Running", false);
            Assert.That(audio.HasPendingVoice, Is.True, "Pause is not a native completion event.");
            Write(state, "Running", true);
            audio.SetPlaybackState(false, 1);
            Assert.That(States("Voice"), Is.Empty);
        }

        [Test]
        public void PreparedDelayedVoiceCountsSilenceAndExpiresWithoutASourceStart()
        {
            Cut(0, 0, 10); Play(0, 0, "Voice", seconds: 3); Evaluate(0);
            // All fixture PCM is silence, including the same leading silence used by ACB Mix.
            Assert.That(audio.HasPendingVoice, Is.True);
            Evaluate(2.5f); Assert.That(audio.RemainingVoiceTime, Is.EqualTo(0.5f));
            Evaluate(3); Assert.That(audio.HasPendingVoice, Is.False);
        }

        [Test]
        public void EntryFramePrefixIsNotAudibleAndLaterKeysUseSessionClock()
        {
            Cut(0, 0, 1);
            // Invalid pre-entry selector would warn if preparation incorrectly decoded skipped keys.
            Cut(1, 1, 2, entryFrame: 6, tracks: new[] { Track(new TimelineKeySoundData
                { _frame = 0, _seData = new SoundData { _enable = true, _play = true } }, new TimelineKeySoundData
                { _frame = 6, _seData = new SoundData { _enable = true, _play = true } }) });
            Assert.That(warnings, Is.Empty);
            Play(1, 7, "Voice", seconds: 3);
            Evaluate(1.5f);
            double start = 1 + (double)(GachaTimelineMath.Seconds(7) - GachaTimelineMath.Seconds(6));
            Assert.That(StartedAt(States("Voice").Single()), Is.EqualTo(start));
            Assert.That(audio.RemainingVoiceTime, Is.EqualTo(start + 3 - 1.5).Within(0.0001));
        }

        [Test]
        public void ResetStopsAllHandlesButDisposeAloneReleasesPcmAndRoot()
        {
            Cut(0, 0, 1); Cut(1, 1, 2);
            Play(0, 0, "Environment", loop: true); Play(0, 0, "Se", stop: 3000);
            Evaluate(1.1f); var sources = Active.Cast<object>().Select(Source).ToArray();
            var clips = sources.Select(s => s.clip).ToArray();
            audio.Reset();
            Assert.That(Active, Is.Empty);
            Assert.That(sources.All(s => s == null), Is.True);
            Assert.That(clips.All(c => c != null), Is.True);
            Evaluate(0); Assert.That(Active.Count, Is.EqualTo(2));
            audio.Dispose(); audio.Dispose();
            Assert.That(owner.transform.childCount, Is.Zero);
            Assert.That(clips.All(c => c == null), Is.True);
        }

        [Test]
        public void PreparationRejectsDuplicateOrOverlappingCutInstances()
        {
            Cut(4, 0, 1);
            Assert.Throws<ArgumentException>(() => Cut(4, 1, 1));
            Assert.Throws<ArgumentException>(() => Cut(5, 0.5f, 1));
            Evaluate(0);
            Assert.Throws<InvalidOperationException>(() => Cut(5, 1, 1));
        }

        [Test]
        public void NaturalCompletionFadesPersistentEnvironmentAndExplicitResetIsImmediate()
        {
            Cut(0, 0, 1); Play(0, 0, "Environment", loop: true); Play(0, 0, "Se", stop: 2000);
            Evaluate(1); audio.Complete();
            audio.EvaluateDuringWait(0.25f, true, 1); audio.Complete();
            Assert.That(Gain(States("Environment").Single()), Is.EqualTo(0.5f));
            Assert.That(StoppedAt(States("Environment").Single()), Is.EqualTo(1.5));
            audio.EvaluateDuringWait(0.25f, true, 1);
            Assert.That(States("Environment"), Is.Empty);
            Assert.That(audio.HasPendingAudio, Is.True, "The authored two-second SE tail must still drain.");
            audio.Reset(); Assert.That(audio.HasPendingAudio, Is.False);
        }

        [Test]
        public void TerminalSeekKeepsAudioPausedUntilResumeWithoutRestartingTheCut()
        {
            Cut(0, 0, 1);
            Play(0, 0, "Environment", loop: true);
            Play(0, 0, "Se", stop: 2000);
            // Seed the scheduler's final-cut state; this fixture has no scene camera or assets.
            Evaluate(1, seek: true);
            var environment = States("Environment").Single();
            var session = owner.AddComponent<GachaReplaySession>();
            Write(session, "_audio", audio);
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Duration))
                .GetSetMethod(true).Invoke(session, new object[] { 1f });
            try
            {
                session.Seek(1);
                Assert.That(session.IsComplete, Is.True);
                Assert.That(session.IsPaused, Is.True);
                Assert.That(session.IsPlaying, Is.False);
                Assert.That(session.HasPendingAudio, Is.True);
                Assert.That(StoppedAt(environment), Is.EqualTo(1.5));
                session.Advance(10);
                Assert.That(audio.AudioTimeSeconds, Is.EqualTo(1), "Explicit endpoint pause must not consume audio time.");

                session.PlayPause();
                Assert.That(session.IsComplete, Is.True, "Resume must not restart a completed cut with retained audio.");
                Assert.That(session.IsPaused, Is.False);
                Assert.That(session.IsPlaying, Is.False);
                Assert.That(session.TimeSeconds, Is.EqualTo(1));
                session.Advance(0.25f);
                Assert.That(Gain(environment), Is.EqualTo(0.5f));
                session.Advance(0.25f);
                Assert.That(States("Environment"), Is.Empty);
                Assert.That(session.HasPendingAudio, Is.True, "The authored SE tail still owns its remaining time.");

                session.PlayPause();
                session.Advance(10);
                Assert.That(audio.AudioTimeSeconds, Is.EqualTo(1.5));
                session.PlayPause();
                session.Advance(1.5f);
                Assert.That(session.HasPendingAudio, Is.False);
                Assert.That(session.TimeSeconds, Is.EqualTo(1));
            }
            finally { session.Stop(); }
        }

        [Test]
        public void CompletedReplayWithoutAudioStillRestartsFromPlayPause()
        {
            var session = owner.AddComponent<GachaReplaySession>();
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Duration))
                .GetSetMethod(true).Invoke(session, new object[] { 1f });
            try
            {
                session.Seek(1);
                Assert.That(session.IsComplete, Is.True);
                Assert.That(session.HasPendingAudio, Is.False);
                session.PlayPause();
                Assert.That(session.IsComplete, Is.False);
                Assert.That(session.IsPaused, Is.False);
                Assert.That(session.IsPlaying, Is.True);
                Assert.That(session.TimeSeconds, Is.Zero);
            }
            finally { session.Stop(); }
        }

        [Test]
        public void ActualPauseDoesNotSeekOrRestartRetainedSources()
        {
            Cut(0, 0, 1); Cut(1, 1, 5); Play(0, 0, "Environment", loop: true);
            Evaluate(1.25f); var state = States("Environment").Single(); var source = Source(state);
            audio.SetPlaybackState(true, 1); audio.SetPlaybackState(false, 1);
            int sample = source.timeSamples;
            audio.EvaluateDuringWait(10, false, 1);
            Assert.That(audio.AudioTimeSeconds, Is.EqualTo(1.25));
            Assert.That(source.timeSamples, Is.EqualTo(sample));
            audio.SetPlaybackState(true, 1);
            Assert.That(States("Environment").Single(), Is.SameAs(state));
            Assert.That(Source(state), Is.SameAs(source));
        }
    }
}
