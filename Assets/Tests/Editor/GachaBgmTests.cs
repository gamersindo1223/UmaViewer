using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    // Pure metadata/PCM fixtures only: no game files, Config initialization, decoder, Unity playback
    // or audible test tones. The parent integration tests own in-engine transport validation.
    public class GachaBgmTests
    {
        private static Dictionary<string, UmaDatabaseEntry> Index(params string[] names)
        {
            var entries = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
            foreach (var name in names) entries.Add(name, new UmaDatabaseEntry { Name = name });
            return entries;
        }

        [TestCase(9001, 100000002, "snd_bgm_GM025_gacha_01")]
        [TestCase(9002, 100000003, "snd_bgm_GM025_gacha_02")]
        public void NativeOpenerChoosesExactCueAndCaseNormalizedIndexedBank(int opener, int audioId, string cue)
        {
            var index = Index("sound/b/snd_bgm_gm025.acb", "sound/b/snd_bgm_gm025.awb");
            var result = GachaBgmResolver.Resolve(index, opener);
            Assert.That(result.AudioId, Is.EqualTo(audioId));
            Assert.That(result.CueName, Is.EqualTo(cue));
            Assert.That(result.SheetName, Is.EqualTo("snd_bgm_GM025"));
            Assert.That(result.Acb, Is.SameAs(index["sound/b/snd_bgm_gm025.acb"]));
            Assert.That(result.Awb, Is.SameAs(index["sound/b/snd_bgm_gm025.awb"]));
        }

        [Test]
        public void ResolverDoesNotInventFoldersOrUseUnrelatedSuffixes()
        {
            var index = Index("local/actual/SND_BGM_GM025.acb", "local/actual/SND_BGM_GM025.awb",
                "other/not_snd_bgm_gm025.acb", "other/not_snd_bgm_gm025.awb");
            Assert.That(GachaBgmResolver.Resolve(index, 9001).Acb, Is.SameAs(index["local/actual/SND_BGM_GM025.acb"]));
            Assert.Throws<InvalidDataException>(() => GachaBgmResolver.Resolve(
                Index("other/not_snd_bgm_gm025.acb", "other/not_snd_bgm_gm025.awb"), 9001));
        }

        [Test]
        public void MissingAmbiguousOrCrossBankResourcesFailClosed()
        {
            Assert.Throws<InvalidDataException>(() => GachaBgmResolver.Resolve(Index("sound/b/snd_bgm_gm025.awb"), 9001));
            Assert.Throws<InvalidDataException>(() => GachaBgmResolver.Resolve(Index("sound/b/snd_bgm_gm025.acb"), 9001));
            Assert.Throws<InvalidDataException>(() => GachaBgmResolver.Resolve(
                Index("a/snd_bgm_gm025.acb", "b/snd_bgm_gm025.awb"), 9001));
            Assert.Throws<InvalidDataException>(() => GachaBgmResolver.Resolve(
                Index("a/snd_bgm_gm025.acb", "a/snd_bgm_gm025.awb", "b/snd_bgm_gm025.acb"), 9001));
            Assert.Throws<ArgumentOutOfRangeException>(() => GachaBgmResolver.Resolve(new Dictionary<string, UmaDatabaseEntry>(), 1089));
        }

        private static GachaAcbCueSheet.Plan Plan(int channels = 1, int frames = 5, long delay = 0,
            long loopStart = 2, long loopEnd = 5, float gain = 1)
        {
            return new GachaAcbCueSheet.Plan
            {
                Parts = new[] { new GachaAcbCueSheet.Part { Channels = channels, SamplingRate = 1000,
                    NumSamples = (uint)frames, StartMicroseconds = delay, LoopFlag = 2,
                    LoopStart = loopStart, LoopEnd = loopEnd, Gain = gain } }
            };
        }

        private static GachaAcbCueSheet.Pcm Wave(float[] samples = null, int channels = 1)
        {
            return new GachaAcbCueSheet.Pcm { Channels = channels, SamplingRate = 1000,
                Samples = samples ?? new[] { 1f, 2f, 3f, 4f, 5f }, Loop = true, LoopStart = 0,
                LoopEnd = (samples?.Length ?? 5) / channels };
        }

        private static float[] Read(GachaBgmPcm pcm, long frame, int frames)
        {
            var result = new float[frames * pcm.Channels];
            pcm.Read(frame, result);
            return result;
        }

        [Test]
        public void IntroPlaysOnceThenExactPartialLoopWrapsWithinOneRead()
        {
            var pcm = GachaBgmPcm.FromDecoded(Plan(), Wave());
            Assert.That(Read(pcm, 0, 12), Is.EqualTo(new[] { 1f, 2f, 3f, 4f, 5f, 3f, 4f, 5f, 3f, 4f, 5f, 3f }));
            Assert.That(Read(pcm, 4, 5), Is.EqualTo(new[] { 5f, 3f, 4f, 5f, 3f }));
            Assert.That(pcm.LoopStartFrame, Is.EqualTo(2));
            Assert.That(pcm.LoopEndFrame, Is.EqualTo(5));
        }

        [Test]
        public void MatchingAuthoredAndHcaLoopEndExcludesDecodedPostLoopTail()
        {
            var plan = Plan(frames: 5, loopStart: 2, loopEnd: 5);
            var wave = Wave(new[] { 1f, 2f, 3f, 4f, 5f, 91f, 92f });
            wave.LoopStart = 2; wave.LoopEnd = 5;
            var pcm = GachaBgmPcm.FromDecoded(plan, wave);
            Assert.That(pcm.WaveFrames, Is.EqualTo(5));
            Assert.That(Read(pcm, 0, 10), Is.EqualTo(new[] { 1f, 2f, 3f, 4f, 5f, 3f, 4f, 5f, 3f, 4f }));
            Assert.That(wave.Samples.Length, Is.EqualTo(7), "The decoder buffer remains unchanged; only authored frames are scheduled.");
            Assert.Throws<InvalidDataException>(() => GachaAcbCueSheet.Mix(plan, new[] { wave }),
                "The bounded scene-loop exception must not weaken generic cut-in validation.");
        }

        [Test]
        public void TailAllowanceRequiresMatchingExplicitLoopMetadataAndNeverPadsShortPcm()
        {
            var plan = Plan(frames: 5, loopStart: 2, loopEnd: 5);
            var wave = Wave(new[] { 1f, 2f, 3f, 4f, 5f, 91f });
            wave.LoopStart = 2; wave.LoopEnd = 5;
            wave.Loop = false;
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(plan, wave));
            wave.Loop = true; wave.LoopStart = 1;
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(plan, wave));
            wave.LoopStart = 2; wave.LoopEnd = 6;
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(plan, wave));
            wave.LoopEnd = 5; plan.Parts[0].LoopFlag = 0;
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(plan, wave));
            plan.Parts[0].LoopFlag = 2; plan.Parts[0].NumSamples = 6;
            plan.Parts[0].LoopEnd = 7;
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(plan, wave));
            plan.Parts[0].NumSamples = 7;
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(plan, wave));
            plan.Parts[0].NumSamples = 0;
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(plan, wave));
        }

        [Test]
        public void AuthoredDelayIsOneTimeAndNeverPaddedIntoLoop()
        {
            var pcm = GachaBgmPcm.FromDecoded(Plan(delay: 3000), Wave());
            Assert.That(pcm.NoteStartFrame, Is.EqualTo(3));
            Assert.That(Read(pcm, 0, 14), Is.EqualTo(new[] { 0f, 0f, 0f, 1f, 2f, 3f, 4f, 5f, 3f, 4f, 5f, 3f, 4f, 5f }));
            Assert.That(Read(pcm, 2, 3), Is.EqualTo(new[] { 0f, 1f, 2f }));
            Assert.That(Read(pcm, 8, 3), Is.EqualTo(new[] { 3f, 4f, 5f }));
        }

        [Test]
        public void StereoLoopPreservesChannelsGainAndAuthoritativeAcbBounds()
        {
            var pcm = GachaBgmPcm.FromDecoded(Plan(channels: 2, frames: 4, loopStart: 1, loopEnd: 3, gain: .5f),
                Wave(new[] { 2f, 20f, 4f, 40f, 6f, 60f, 8f, 80f }, 2));
            Assert.That(Read(pcm, 0, 6), Is.EqualTo(new[] { 1f, 10f, 2f, 20f, 3f, 30f, 2f, 20f, 3f, 30f, 2f, 20f }));
            Assert.That(pcm.WaveFrames, Is.EqualTo(4), "Unplayed waveform tail is not mistaken for the loop end.");
        }

        [Test]
        public void CursorReadsAcrossMultipleCarrierWrapsWithoutReplayingIntro()
        {
            var pcm = GachaBgmPcm.FromDecoded(Plan(delay: 1000), Wave());
            using var cursor = new GachaBgmPcmCursor(pcm);
            var first = new float[5]; cursor.Read(first);
            Assert.That(first, Is.EqualTo(new[] { 0f, 1f, 2f, 3f, 4f }));
            cursor.OnCarrierPositionChanged(0);
            var second = new float[5]; cursor.Read(second);
            Assert.That(second, Is.EqualTo(new[] { 5f, 3f, 4f, 5f, 3f }));
            cursor.OnCarrierPositionChanged(0);
            var third = new float[3]; cursor.Read(third);
            Assert.That(third, Is.EqualTo(new[] { 4f, 5f, 3f }));
            Assert.That(cursor.FramePosition, Is.EqualTo(13));
        }

        [Test]
        public void ExplicitSeekAndRestartControlTheirOwnTransportNotCarrierZero()
        {
            var pcm = GachaBgmPcm.FromDecoded(Plan(delay: 2000), Wave());
            using var cursor = new GachaBgmPcmCursor(pcm, 7);
            var result = new float[4]; cursor.Read(result);
            Assert.That(result, Is.EqualTo(new[] { 3f, 4f, 5f, 3f }));
            cursor.Seek(1); cursor.OnCarrierPositionChanged(0); cursor.Read(result);
            Assert.That(result, Is.EqualTo(new[] { 0f, 1f, 2f, 3f }));
            cursor.Seek(0); cursor.Read(result);
            Assert.That(result, Is.EqualTo(new[] { 0f, 0f, 1f, 2f }));
        }

        [Test]
        public void ChunkedCallbackReadsMatchOneReadAndFarFutureSeek()
        {
            var pcm = GachaBgmPcm.FromDecoded(Plan(delay: 3000), Wave());
            const long start = 10000000000;
            using var cursor = new GachaBgmPcmCursor(pcm, start);
            var chunked = new List<float>();
            foreach (int count in new[] { 1, 7, 2, 23 })
            {
                var chunk = new float[count]; cursor.Read(chunk); chunked.AddRange(chunk);
                cursor.OnCarrierPositionChanged(0);
            }
            Assert.That(chunked.ToArray(), Is.EqualTo(Read(pcm, start, 33)));
            Assert.That(cursor.FramePosition, Is.EqualTo(start + 33));
        }

        [Test]
        public void DisposedCursorDetachesPcmAndLateCallbackReturnsSilence()
        {
            var cursor = new GachaBgmPcmCursor(GachaBgmPcm.FromDecoded(Plan(), Wave()));
            cursor.Dispose(); cursor.Dispose();
            var result = new[] { 1f, 1f, 1f };
            cursor.Read(result);
            Assert.That(result, Is.EqualTo(new[] { 0f, 0f, 0f }));
            Assert.Throws<ObjectDisposedException>(() => cursor.Seek(0));
        }

        [Test]
        public void InvalidFormatsLoopsSchedulesAndCompoundProgramsFailClosed()
        {
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(Plan(frames: 4), Wave()));
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(Plan(loopStart: 5), Wave()));
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(Plan(loopEnd: 6), Wave()));
            Assert.Throws<InvalidDataException>(() => GachaBgmPcm.FromDecoded(Plan(gain: float.NaN), Wave()));
            Assert.Throws<NotSupportedException>(() => GachaBgmPcm.FromDecoded(Plan(delay: -1), Wave()));
            var compound = Plan(); compound.Parts = new[] { compound.Parts[0], compound.Parts[0] };
            Assert.Throws<NotSupportedException>(() => GachaBgmPcm.FromDecoded(compound, Wave()));
            var disabled = Plan(); disabled.Parts[0].LoopFlag = 1;
            Assert.Throws<NotSupportedException>(() => GachaBgmPcm.FromDecoded(disabled, Wave()));
            var stereo = GachaBgmPcm.FromDecoded(Plan(channels: 2, frames: 3, loopStart: 1, loopEnd: 3),
                Wave(new[] { 1f, 2f, 3f, 4f, 5f, 6f }, 2));
            Assert.Throws<ArgumentException>(() => stereo.Read(0, new float[3]));
            Assert.Throws<ArgumentOutOfRangeException>(() => stereo.FrameAt(double.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => stereo.FrameAt(double.PositiveInfinity));
            Assert.Throws<ArgumentOutOfRangeException>(() => stereo.FrameAt(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => stereo.Read(long.MaxValue, new float[2]));
        }

        [Test]
        public void SceneLoopSchedulerDoesNotWeakenGeneralCutInMixRejection()
        {
            var plan = Plan(delay: 3000); var wave = Wave();
            Assert.Throws<NotSupportedException>(() => GachaAcbCueSheet.Mix(plan, new[] { wave }));
            Assert.That(GachaBgmPcm.FromDecoded(plan, wave).NoteStartFrame, Is.EqualTo(3));
        }
    }
}
