using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveNativeRosterCommentaryTests
    {
        const string VoiceKey = "sound/l/7331/voice_fixture.acb";
        const string OkeKey = "sound/l/7331/snd_bgm_live_7331_oke_01.acb";
        const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
        static byte[] Note => new byte[] { 7, 0xd0, 4, 0, 2, 0, 0, 0, 0, 0 };
        static byte[] Bytes(string name, int cueId = 7) => LiveNativeRosterCueTests.Header(name, Note, cueId: (uint)cueId);
        static Dictionary<string, UmaDatabaseEntry> Assets(params string[] keys)
            => keys.ToDictionary(key => key, key => new UmaDatabaseEntry { Name = key, Type = UmaFileType.sound }, StringComparer.Ordinal);
        static LiveNativeRosterSoundBank Bank(int cueId = 7)
        {
            var assets = Assets(VoiceKey, VoiceKey.Substring(0, VoiceKey.Length - 4) + ".awb");
            return LiveNativeRosterSoundBank.Preload(VoiceKey, assets, _ => true, _ => Bytes("voice_fixture", cueId));
        }
        static LiveTimelineKeyVoiceData Key(int frame, int cue = 7) => new LiveTimelineKeyVoiceData { frame = frame, CueId = cue };
        static LiveNativeRosterCommentaryTrack Track(string identity, params LiveTimelineKeyVoiceData[] keys)
            => new LiveNativeRosterCommentaryTrack(identity, new LiveTimelineKeyVoiceDataList { thisList = keys.ToList() }, Array.Empty<int>());
        static LiveNativeRosterCommentaryPlan Plan(params LiveNativeRosterCommentaryTrack[] tracks) => new LiveNativeRosterCommentaryPlan(Bank(), tracks);
        static object Get(object target, string name) => target.GetType().GetField(name, Fields).GetValue(target);
        static void Set(object target, string name, object value) => target.GetType().GetField(name, Fields).SetValue(target, value);

        sealed class Playback : LiveNativeRosterCommentarySession.IPlayback
        {
            public bool Complete, Paused;
            public int Pauses, Resumes, Disposals;
            public bool ThrowOnDispose;
            public bool IsComplete => !Paused && Complete;
            public void Pause() { Paused = true; Pauses++; }
            public void Resume() { Paused = false; Resumes++; }
            public void Dispose() { Disposals++; if (ThrowOnDispose) throw new InvalidOperationException("fixture dispose"); }
        }
        sealed class Receiver : LiveNativeRosterCommentarySession.IReceiver
        {
            public readonly List<int> CueIds = new List<int>();
            public readonly List<float> Offsets = new List<float>();
            public readonly List<Playback> Handles = new List<Playback>();
            public bool Succeeds = true, PartialOnFailure;
            public bool TryPlay(LiveNativeRosterSoundBank cue, float offsetSeconds, out LiveNativeRosterCommentarySession.IPlayback playback)
            {
                CueIds.Add(cue.CueId.Value); Offsets.Add(offsetSeconds);
                var handle = new Playback();
                if (Succeeds || PartialOnFailure) { Handles.Add(handle); playback = handle; }
                else playback = null;
                return Succeeds;
            }
        }

        [Test]
        public void VoiceMetadataCannotPlayAndSelectsExactNonzeroCueWithoutCueZeroFallback()
        {
            var metadata = Bank(7);
            Assert.That(metadata.IsMetadataOnly, Is.True);
            Assert.That(metadata.CanPlay, Is.False);
            Assert.That(metadata.CueId, Is.Null);
            Assert.That(metadata.PreloadEntries.Select(entry => entry.Name), Is.EquivalentTo(new[] { VoiceKey, VoiceKey.Substring(0, VoiceKey.Length - 4) + ".awb" }));
            Assert.Throws<InvalidOperationException>(() => UmaViewerAudio.ApplySound(metadata, -1));
            var cue = metadata.SelectCue(7);
            Assert.That(cue.CueId, Is.EqualTo(7));
            Assert.That(cue.CanPlay, Is.True);
            Assert.Throws<InvalidDataException>(() => metadata.SelectCue(0));
            Assert.Throws<InvalidDataException>(() => metadata.SelectCue(8));
        }

        [Test]
        public void PreloadAndFinalReadyAreSeparateAndBindingIsImmutable()
        {
            string okeAwb = OkeKey.Substring(0, OkeKey.Length - 4) + ".awb";
            string voice = "sound/l/7331/snd_bgm_live_7331_vo.acb";
            var assets = Assets(OkeKey, okeAwb, voice, voice.Substring(0, voice.Length - 4) + ".awb");
            var resources = LiveResourceResolver.Resolve(LiveSettingsParser.Parse("id,type,param1,param2,param3\n1,15,7331,1,0\n"),
                7331, new LiveResourceIndex(assets.Keys), new LiveResourceContext(true));
            var policy = LiveNativeVocalPolicy.FromRows(LiveModelPlanTests.Row("music_id", 7331, "song_chara_type", 2),
                Array.Empty<DataRow>(), Array.Empty<DataRow>(), 1);
            var plan = LiveNativeVocalResolver.Resolve(resources, Array.Empty<LiveActorPlan>(), 0, policy, assets, _ => true,
                entry => entry.Name == OkeKey ? Bytes("snd_bgm_live_7331_oke_01", 0) : Bytes("snd_bgm_live_7331_vo", 7));
            Assert.That(plan.CanPreload, Is.True); Assert.That(plan.IsReady, Is.False);
            Assert.DoesNotThrow(() => plan.RequirePreloadReady()); Assert.Throws<InvalidOperationException>(() => plan.RequireReady());
            Assert.That(plan.AdditionalVoices.Single().Program, Is.Null);
            var bound = plan.BindCommentary(new[] { Track("worksheet", Key(60)) });
            Assert.That(bound.IsReady, Is.True); Assert.That(bound.Commentary.Cues.Keys, Is.EqualTo(new[] { 7 }));
            Assert.That(plan.IsReady, Is.False, "Binding returns a new immutable plan, not mutation of an in-flight preload plan.");
            Assert.That(plan.BindCommentary(new[] { Track("bad", Key(60, 8)) }).IsReady, Is.False);
        }

        [Test]
        public void TrackCopiesFirstMatchingVariationOverrideAndKeepsAttributes()
        {
            var key = Key(60, 0);
            key.attribute = LiveTimelineKeyAttribute.Disable;
            key.OverrideCueIdDataList.Add(new LiveTimelineKeyVoiceData.OverrideCueIdData { Type = LiveTimelineKeyVoiceData.OverrideCueIdData.OverrideType.LiveVariationId, TargetId = 2, OverrideCueIdId = 7 });
            key.OverrideCueIdDataList.Add(new LiveTimelineKeyVoiceData.OverrideCueIdData { Type = LiveTimelineKeyVoiceData.OverrideCueIdData.OverrideType.LiveVariationId, TargetId = 2, OverrideCueIdId = 8 });
            var list = new LiveTimelineKeyVoiceDataList { thisList = new List<LiveTimelineKeyVoiceData> { key }, attribute = LiveTimelineKeyDataListAttr.Disable, playMode = TimelineKeyPlayMode.LightOnly };
            var track = new LiveNativeRosterCommentaryTrack("variant", list, new[] { 2 });
            key.CueId = 99; key.frame = 900; key.OverrideCueIdDataList.Clear();
            Assert.That(track.Current(60).CueId, Is.EqualTo(7));
            Assert.That(track.Current(60).OriginalCueId, Is.Zero);
            Assert.That(track.Current(60).Attribute, Is.EqualTo((int)LiveTimelineKeyAttribute.Disable));
            Assert.That(track.ListAttribute, Is.EqualTo((int)LiveTimelineKeyDataListAttr.Disable));
            Assert.That(track.ListPlayMode, Is.EqualTo(TimelineKeyPlayMode.LightOnly));
            Assert.That(track.Current(59), Is.Null);
        }

        [Test]
        public void CurrentKeyOnlyUsesOffsetAndSuccessfulFrameLatchNotEveryCrossedKey()
        {
            var track = Track("sheet", Key(60), Key(120)); var receiver = new Receiver();
            using (var session = new LiveNativeRosterCommentarySession(Plan(track), receiver))
            {
                session.Evaluate(track, 150, 2.5f);
                Assert.That(receiver.CueIds, Is.EqualTo(new[] { 7 }));
                Assert.That(receiver.Offsets.Single(), Is.EqualTo(0.5f));
                Assert.That(session.SuccessfulFrame, Is.EqualTo(120));
                session.Evaluate(track, 180, 3); Assert.That(receiver.CueIds.Count, Is.EqualTo(1));
                receiver.Handles[0].Complete = true; session.Evaluate(track, 180, 3);
                Assert.That(session.ActiveVoiceCount, Is.Zero); Assert.That(receiver.CueIds.Count, Is.EqualTo(1));
                session.Reset(); session.Evaluate(track, 150, 2.5f); Assert.That(receiver.CueIds.Count, Is.EqualTo(2));
            }
        }

        [Test]
        public void FailedAttemptRetainsRetryAndCleansPartialHandle()
        {
            var track = Track("sheet", Key(60)); var receiver = new Receiver { Succeeds = false, PartialOnFailure = true };
            using (var session = new LiveNativeRosterCommentarySession(Plan(track), receiver))
            {
                session.Evaluate(track, 60, 1); Assert.That(session.SuccessfulFrame, Is.EqualTo(-1));
                Assert.That(receiver.Handles.Single().Disposals, Is.EqualTo(1));
                receiver.Succeeds = true; session.Evaluate(track, 75, 1.25f);
                Assert.That(session.SuccessfulFrame, Is.EqualTo(60)); Assert.That(receiver.Offsets.Last(), Is.EqualTo(0.25f));
            }
        }

        [Test]
        public void AbsentListDoesNothingButEmptyListStopsAndPauseNeverAuditionsNewCue()
        {
            var track = Track("sheet", Key(60), Key(120));
            var absent = new LiveNativeRosterCommentaryTrack("absent", null, Array.Empty<int>());
            var empty = Track("empty"); var receiver = new Receiver();
            using (var session = new LiveNativeRosterCommentarySession(Plan(track, absent, empty), receiver))
            {
                session.Evaluate(track, 60, 1); var first = receiver.Handles.Single();
                session.Evaluate(absent, 60, 1); Assert.That(first.Disposals, Is.Zero);
                session.Pause(); session.Pause(); session.Evaluate(track, 120, 2); Assert.That(receiver.CueIds.Count, Is.EqualTo(1));
                Assert.That(first.Paused, Is.True); Assert.That(first.Pauses, Is.EqualTo(1));
                session.Resume(); session.Resume(); session.Evaluate(track, 150, 2.5f); Assert.That(receiver.Offsets.Last(), Is.EqualTo(0.5f));
                Assert.That(first.Resumes, Is.EqualTo(1));
                session.Evaluate(empty, 150, 2.5f); Assert.That(session.ActiveVoiceCount, Is.Zero);
                Assert.That(receiver.Handles.All(handle => handle.Disposals == 1), Is.True);
            }
        }

        [Test]
        public void NoAuthoredVoiceBankIsNativeNoopButMissingScheduledCueFails()
        {
            var track = Track("sheet", Key(60)); var receiver = new Receiver();
            var noVoice = new LiveNativeRosterCommentaryPlan(null, new[] { track });
            Assert.That(noVoice.IsReady, Is.True); Assert.That(noVoice.HasVoiceBank, Is.False);
            using (var session = new LiveNativeRosterCommentarySession(noVoice, receiver))
                session.Evaluate(track, 60, 1);
            Assert.That(receiver.CueIds, Is.Empty);
            Assert.That(new LiveNativeRosterCommentaryPlan(Bank(), new[] { Track("wrong", Key(60, 99)) }).IsReady, Is.False);
        }

        [Test]
        public void DisposalAttemptsEveryHandleAndLeavesNoRetryableLeases()
        {
            var track = Track("sheet", Key(60), Key(120)); var receiver = new Receiver();
            var session = new LiveNativeRosterCommentarySession(Plan(track), receiver);
            session.Evaluate(track, 60, 1); session.Evaluate(track, 120, 2);
            receiver.Handles[0].ThrowOnDispose = true;
            Assert.Throws<AggregateException>(() => session.Dispose());
            Assert.That(receiver.Handles.Select(handle => handle.Disposals), Is.EqualTo(new[] { 1, 1 }));
            Assert.That(session.ActiveVoiceCount, Is.Zero); Assert.DoesNotThrow(() => session.Dispose());
        }

        [Test]
        public void NativeTransportCompletesSilenceAndPastEndWithoutAutoplayOrPauseCompletion()
        {
            var root = new GameObject("NativeTransportSilentFixture");
            var clips = new List<AudioClip>();
            try
            {
                var source = root.AddComponent<AudioSource>(); source.playOnAwake = false;
                var clip = AudioClip.Create("Silence", 480, 1, 48000, false); clips.Add(clip); source.clip = clip;
                var sound = new UmaViewerAudio.CuteAudioSource { sourceList = new List<AudioSource> { source } };
                Set(sound, "NativeProgram", Bank().SelectCue(7).Program);
                Assert.That(UmaViewerAudio.IsNativeComplete(sound), Is.False, "Creation must not count as completed playback.");
                UmaViewerAudio.SetTime(sound, 0.005f);
                int pausedAt = source.timeSamples;
                Set(sound, "NativeStarted", true);
                Set(sound, "NativeExpectedEnds", new[] { AudioSettings.dspTime + 60 });
                UmaViewerAudio.PauseNative(sound);
                Assert.That((bool)Get(sound, "NativePaused"), Is.True);
                Assert.That(source.timeSamples, Is.EqualTo(pausedAt));
                Assert.That(UmaViewerAudio.IsNativeComplete(sound), Is.False);
                UmaViewerAudio.ResumeNative(sound);
                Assert.That((bool)Get(sound, "NativePaused"), Is.False);
                Assert.That(source.timeSamples, Is.EqualTo(pausedAt), "UnPause must not replace the cue with a restart.");
                UmaViewerAudio.Stop(sound);
                UmaViewerAudio.SetTime(sound, 1); UmaViewerAudio.Play(sound);
                Assert.That(source.isPlaying, Is.False, "Past-end cue cannot wrap and autoplay from zero.");
                Assert.That(UmaViewerAudio.IsNativeComplete(sound), Is.True);
                UmaViewerAudio.Stop(sound); UmaViewerAudio.SetTime(sound, 0);
                Set(sound, "NativeStarted", true); Set(sound, "NativePaused", true);
                Set(sound, "NativeObservedPlaying", new[] { true });
                Assert.That(UmaViewerAudio.IsNativeComplete(sound), Is.False, "Pause is not natural completion.");
                Set(sound, "NativePaused", false);
                Assert.That(UmaViewerAudio.IsNativeComplete(sound), Is.True);
                UmaViewerAudio.Release(sound); Assert.That(UmaViewerAudio.IsNativeComplete(sound), Is.True);
            }
            finally { Object.DestroyImmediate(root); foreach (var clip in clips) Object.DestroyImmediate(clip); }
        }
    }
}
