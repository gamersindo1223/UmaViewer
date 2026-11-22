using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveNativeRosterVocalTests
    {
        static DataRow Row(params object[] fields) => LiveModelPlanTests.Row(fields);
        static LiveNativeVocalPolicy Policy(int song = 7331, int kind = 2, params int[] permitted)
            => LiveNativeVocalPolicy.FromRows(Row("music_id", song, "song_chara_type", kind),
                permitted.Select(id => Row("music_id", song, "chara_id", id)),
                new[] { Row("id",1001,"start_date",1483196400L), Row("id",1077,"start_date",2000000000L) }, 1800000000L);
        static LiveActorPlan Actor(int vocal = 0, int sourceIndex = 0)
            => LiveNativeModelResolver.Resolve(new LiveActorSelection(sourceIndex, 1001, 0, new[] { 7, -1 }, new[] { 2, -1 },
                vocalCharacterId: vocal), new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() },
                    new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets()));

        [Test]
        public void NativeOctoberEligibilityTestsOriginalBeforeCarriedVocal()
        {
            // GallopUtil.GetPlaySongRandomCharaId0x4B330B0: original at+0xDA, override at+0xEF.
            var actor = Actor(1077);
            Assert.That(Policy(permitted: new[] { 1001, 1077 }).ResolveCharacter(actor.Context), Is.EqualTo(1001));
            Assert.That(Policy(permitted: new[] { 1077 }).ResolveCharacter(actor.Context), Is.EqualTo(1077));
            Assert.That(Policy().ResolveCharacter(actor.Context), Is.Zero);
            Assert.That(actor.Context.VocalCharacterId, Is.EqualTo(1077));
        }

        [Test]
        public void NativeAvailabilityTimestampAndPermissionFallbackAreIndependentOfAssets()
        {
            // IsExistSongData0x3DE9680; IsAvailableChara0x517B1A0; real master dates use epoch seconds.
            var all = Policy(kind: 1);
            Assert.That(all.IsEligible(1001), Is.True);
            Assert.That(all.IsEligible(1077), Is.False);
            Assert.That(Policy(kind: 1, permitted: new[] {1077}).IsEligible(1077), Is.True);
            Assert.That(Policy(kind: 2, permitted: new[] {1,1001}).IsEligible(1), Is.False);
            Assert.That(Policy(kind: 0, permitted: new[] {1001}).IsEligible(1001), Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(() => LiveNativeVocalPolicy.FromRows(Row("music_id",1,"song_chara_type",1),
                Array.Empty<DataRow>(), Array.Empty<DataRow>(),0));
        }

        [Test]
        public void NativePolicyCopiesSourceRowsAndRejectsMismatchedMusic()
        {
            var live = Row("music_id",7331,"song_chara_type",1);
            var character = Row("id",1001,"start_date",1483196400L);
            var policy = LiveNativeVocalPolicy.FromRows(live, Array.Empty<DataRow>(), new[] { character },1800000000L);
            live["song_chara_type"] = 0; character["start_date"] = long.MaxValue;
            Assert.That(policy.IsEligible(1001), Is.True);
            Assert.Throws<ArgumentException>(() => LiveNativeVocalPolicy.FromRows(live,
                new[] { Row("music_id",7332,"chara_id",1001) },new[] {character},1800000000L));
        }

        [Test]
        public void VocalResourceKeyUsesOctoberFullPathFormattingNeverBasename()
        {
            Assert.That(LiveNativeVocalResolver.VocalAcbKey(37, 9), Is.EqualTo("sound/l/0037/snd_bgm_live_0037_chara_0009_01.acb"));
            Assert.That(LiveNativeVocalResolver.VocalAcbKey(12345,1001), Is.EqualTo("sound/l/12345/snd_bgm_live_12345_chara_1001_01.acb"));
        }

        [Test]
        public void MissingExactBankDoesNotChooseLookalikeOrAnotherPermittedSinger()
        {
            var assets = new Dictionary<string,UmaDatabaseEntry>(StringComparer.Ordinal);
            string wrong = "sound/l/7331/snd_bgm_live_7331_chara_10010_01.acb";
            assets.Add(wrong,new UmaDatabaseEntry {Name=wrong,Type=UmaFileType.sound});
            var resources = LiveResourceResolver.Resolve(LiveSettingsParser.Parse("id,type,param1\n"),7331,
                new LiveResourceIndex(assets.Keys),new LiveResourceContext(true));
            var plan = LiveNativeVocalResolver.Resolve(resources,new[]{Actor(1077)},1,Policy(permitted:new[]{1001,1077}),assets,_=>true,
                _=>throw new AssertionException("No near-name bank should be opened."));
            Assert.That(plan.IsReady,Is.False);
            Assert.That(plan.Vocals.Count,Is.EqualTo(1));
            Assert.That(plan.Vocals[0].VocalCharacterId,Is.EqualTo(1001));
            Assert.That(plan.Issues.Any(issue=>issue.Contains(LiveNativeVocalResolver.VocalAcbKey(7331,1001))),Is.True);
            Assert.Throws<InvalidOperationException>(()=>plan.RequireReady());
        }

        [Test]
        public void MissingAuthoredCommentaryBankIsNotPreloadReadyOrSwallowedByScheduleBinding()
        {
            var assets = new Dictionary<string, UmaDatabaseEntry>();
            // Settings MusicResource native type15 selects audio resource and voice mode.
            var settings = LiveSettingsParser.Parse("id,type,param1,param2,param3\n1,15,7331,1,0\n");
            var resources = LiveResourceResolver.Resolve(settings, 7331, new LiveResourceIndex(assets.Keys), new LiveResourceContext(true));
            if (resources.VoiceResourceMode.GetValueOrDefault() == 0)
                Assert.Fail("Fixture must preserve its authored voice mode.");
            var plan = LiveNativeVocalResolver.Resolve(resources, new[] { Actor() }, 0, Policy(), assets, _ => false);
            Assert.That(plan.CanPreload, Is.False);
            Assert.That(plan.IsReady, Is.False);
            Assert.That(plan.PreloadIssues.Any(issue => issue.Contains("Commentary")), Is.True);
            var empty = new LiveNativeRosterCommentaryTrack("loaded-empty", new Gallop.Live.Cutt.LiveTimelineKeyVoiceDataList(), Array.Empty<int>());
            var bound = plan.BindCommentary(new[] { empty });
            Assert.That(bound.CanPreload, Is.False); Assert.That(bound.IsReady, Is.False);
            Assert.That(bound.PreloadIssues, Is.EqualTo(plan.PreloadIssues));
        }

        [Test]
        public void FewerActorsThanPartsRepeatsNativeLeadContextNotRandomOrModulo()
        {
            var assets = new Dictionary<string,UmaDatabaseEntry>();
            var resources = LiveResourceResolver.Resolve(LiveSettingsParser.Parse("id,type,param1\n"),7331,
                new LiveResourceIndex(assets.Keys),new LiveResourceContext(true));
            var actor = Actor(1077,4);
            var plan = LiveNativeVocalResolver.Resolve(resources,new[]{actor},3,Policy(permitted:new[]{1077}),assets,_=>false);
            Assert.That(plan.Vocals.Select(v=>v.ActorIndex),Is.EqualTo(new[]{0,0,0}));
            Assert.That(plan.Vocals.Select(v=>v.PartIndex),Is.EqualTo(new[]{0,1,2}));
            Assert.That(plan.Vocals.Select(v=>v.SourceIndex),Is.EqualTo(new[]{4,4,4}));
            Assert.That(plan.Vocals.All(v=>ReferenceEquals(v.Actor,actor.Context)),Is.True);
        }
    }
}
