using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveSettingsIntegrationTests
    {
        static readonly string Header = "id,type,param1,param2,param3,param4,param5" + ((char)10).ToString();
        [Test]
        public void OrderedLeadSelectsWholeSheetAndItsMusicResource()
        {
            var settings = LiveSettingsParser.Parse(Header + @"1,0,cutt_son1155
2,1,10154,0
3,23,1,1080,8
4,23,1,1100,5
5,15,3155,0,8
");
            var plan = LiveResourceResolver.Resolve(settings, 1155, new LiveResourceIndex(Array.Empty<string>()),
                new LiveResourceContext(false, new[] { new LivePerformer(1080), new LivePerformer(1100) }));
            Assert.That(plan.SheetVariationId, Is.EqualTo(8), "Rules use their authored position, not any cast member.");
            Assert.That(plan.MusicResourceId, Is.EqualTo(3155));
        }

        [TestCase("【編集不可】【第1話サウンド用】Dance")]
        [TestCase("【編集不可】【写真撮影機能用】Dance")]
        [TestCase("【MCパート】Dance")]
        public void JacketParentRequiresUniqueUntaggedTitleStageAndCastSize(string title)
        {
            LiveEntry Show(int id, string name, int stage = 42, int count = 2) =>
                new LiveEntry(Header + $"1,0,Cutt_son{id}\n2,1,{stage},0\n")
                    { MusicId = id, SongName = name, MemberCount = count };
            var variant = Show(3, title);
            var parent = Show(1, "Dance");
            var shows = new List<LiveEntry> { variant, Show(4, "Dance", 43), Show(5, "Dance", count: 3) };
            Assert.That(UmaViewerMain.FindJacketParent(variant, shows), Is.Null);
            shows.Add(parent);
            Assert.That(UmaViewerMain.FindJacketParent(variant, shows), Is.SameAs(parent));
            shows.Add(Show(6, "Dance"));
            Assert.That(UmaViewerMain.FindJacketParent(variant, shows), Is.Null);
            Assert.That(UmaViewerMain.FindJacketParent(parent, shows), Is.Null);
        }

        [Test]
        public void ViewerLiveEntryUsesNativeKindAndBackgroundVariation()
        {
            var entry = new LiveEntry(Header + @"9,3,CameraB
5,0,Cutt_son1180
2,1,10154,1
") { MusicId = 3180 };
            Assert.That(entry.BackGroundId, Is.EqualTo("10154"));
            Assert.That(entry.AuthoredSettings.CuttName, Is.EqualTo("Cutt_son1180"));
            var plan = LiveResourceResolver.Resolve(entry.AuthoredSettings, entry.MusicId,
                new LiveResourceIndex(new[] { "cutt/cutt_son1180/cutt_son1180", "3d/env/live/live10154/pfb_env_live10154_controller001" }),
                new LiveResourceContext(false));
            Assert.That(Director.RequireRootResource(plan, "Cutt"), Is.EqualTo("cutt/cutt_son1180/cutt_son1180"));
            Assert.That(Director.RequireRootResource(plan, "Background"), Is.EqualTo("3d/env/live/live10154/pfb_env_live10154_controller001"));
            Assert.Throws<InvalidOperationException>(() => Director.RequireRootResource(plan, "Camera"));
        }

        [Test]
        public void SongPartTargetCarrierKeepsExactNestedNativeTypesAndEmptyConstructorList()
        {
            var nested = typeof(LiveTimelineKeyLipSyncData.SongPartVariationLipSyncTarget);
            Assert.That(nested.DeclaringType, Is.EqualTo(typeof(LiveTimelineKeyLipSyncData)));
            Assert.That(nested.IsDefined(typeof(SerializableAttribute), false), Is.True);
            Assert.That(nested.GetField("SongPartVariationId").FieldType, Is.EqualTo(typeof(int)));
            Assert.That(nested.GetField("PositionFlag").FieldType, Is.EqualTo(typeof(LiveCharaPositionFlag)));
            Assert.That(typeof(LiveTimelineKeyLipSyncData).GetField("SongPartVariationTargetFlagList").FieldType,
                Is.EqualTo(typeof(List<LiveTimelineKeyLipSyncData.SongPartVariationLipSyncTarget>)));
            var key = new LiveTimelineKeyLipSyncData { character = LiveCharaPositionFlag.Place01 };
            Assert.That(key.SongPartVariationTargetFlagList, Is.Not.Null.And.Empty);
            Assert.That(key.HasSongPartVariationTargetFlag, Is.False);
            Assert.That(key.GetCharacterFlag(1), Is.EqualTo(key.character));
        }

        [Test]
        public void AuthoredSongPartTargetSubsetSurvivesUnityJsonRoundtrip()
        {
            // son1193_Camera / CAB-920bdb2156dd4571b95197e9c1e6758c, pathID -4803364284715948623.
            const string json = "{\"character\":1,\"SongPartVariationTargetFlagList\":[{\"SongPartVariationId\":1,\"PositionFlag\":7}]}";
            var key = JsonUtility.FromJson<LiveTimelineKeyLipSyncData>(json);
            var restored = JsonUtility.FromJson<LiveTimelineKeyLipSyncData>(JsonUtility.ToJson(key));
            Assert.That(restored.SongPartVariationTargetFlagList.Count, Is.EqualTo(1));
            Assert.That(restored.SongPartVariationTargetFlagList[0].SongPartVariationId, Is.EqualTo(1));
            Assert.That((int)restored.SongPartVariationTargetFlagList[0].PositionFlag, Is.EqualTo(7));
            Assert.That((int)restored.GetCharacterFlag(0), Is.EqualTo(1));
            Assert.That((int)restored.GetCharacterFlag(1), Is.EqualTo(7));
            Assert.That((int)restored.GetCharacterFlag(2), Is.EqualTo(1));
            Assert.That((int)restored.character, Is.EqualTo(1));
        }

        [Test]
        public void SongPartSelectorUsesFirstExactMatchAndReplacesRatherThanMerges()
        {
            var key = new LiveTimelineKeyLipSyncData { character = LiveCharaPositionFlag.Place01 };
            key.SongPartVariationTargetFlagList.Add(Target(0, LiveCharaPositionFlag.All));
            key.SongPartVariationTargetFlagList.Add(Target(2, LiveCharaPositionFlag.Place02));
            key.SongPartVariationTargetFlagList.Add(Target(2, LiveCharaPositionFlag.Place03));
            key.SongPartVariationTargetFlagList.Add(Target(3, (LiveCharaPositionFlag)0));
            key.SongPartVariationTargetFlagList.Add(Target(-1, LiveCharaPositionFlag.Place20));
            Assert.That(key.HasSongPartVariationTargetFlag, Is.True);
            Assert.That(key.GetCharacterFlag(0), Is.EqualTo(LiveCharaPositionFlag.Place01));
            Assert.That(key.GetCharacterFlag(2), Is.EqualTo(LiveCharaPositionFlag.Place02));
            Assert.That((int)key.GetCharacterFlag(3), Is.Zero);
            Assert.That(key.GetCharacterFlag(-1), Is.EqualTo(LiveCharaPositionFlag.Place20));
            Assert.That(key.GetCharacterFlag(-2), Is.EqualTo(key.character));
            Assert.That(LiveCharaSlots.Contains(key.GetCharacterFlag(-1), 19), Is.True);
            Assert.That(LiveCharaSlots.Contains(key.GetCharacterFlag(-1), 18), Is.False);
            Assert.That(key.character, Is.EqualTo(LiveCharaPositionFlag.Place01));
        }

        [Test]
        public void SongPartSelectorPreservesNativeMalformedListAndVisitedNullEntrySemantics()
        {
            var key = new LiveTimelineKeyLipSyncData
                { character = LiveCharaPositionFlag.Place01, SongPartVariationTargetFlagList = null };
            Assert.That(key.GetCharacterFlag(0), Is.EqualTo(key.character));
            Assert.Throws<NullReferenceException>(() => key.GetCharacterFlag(1));
            Assert.Throws<NullReferenceException>(() => { bool hasTargets = key.HasSongPartVariationTargetFlag; });
            key.SongPartVariationTargetFlagList = new List<LiveTimelineKeyLipSyncData.SongPartVariationLipSyncTarget> { null };
            Assert.That(key.HasSongPartVariationTargetFlag, Is.True);
            Assert.That(key.GetCharacterFlag(0), Is.EqualTo(key.character));
            Assert.Throws<NullReferenceException>(() => key.GetCharacterFlag(1));
            key.SongPartVariationTargetFlagList.Insert(0, Target(1, LiveCharaPositionFlag.Place02));
            Assert.That(key.GetCharacterFlag(1), Is.EqualTo(LiveCharaPositionFlag.Place02));
            Assert.Throws<NullReferenceException>(() => key.GetCharacterFlag(2));
        }

        [Test]
        public void BuilderKeepsExistingLoadArgumentsAndAppendsNativeOrdinaryDefault()
        {
            var parameters = typeof(UmaViewerBuilder).GetMethod("LoadLive").GetParameters();
            CollectionAssert.AreEqual(new[] { "live", "characters", "requireExactRoster", "initialSheetVariation", "songPartVariationId" },
                parameters.Take(5).Select(parameter => parameter.Name).ToArray());
            Assert.That(parameters[2].DefaultValue, Is.EqualTo(false));
            Assert.That(parameters[3].DefaultValue, Is.EqualTo(0));
            Assert.That(parameters[4].ParameterType, Is.EqualTo(typeof(int)));
            Assert.That(parameters[4].IsOptional, Is.True);
            Assert.That(parameters[4].DefaultValue, Is.EqualTo(0));
        }

        [TestCase(0, "live/musicscores/m1193/m1193_part")]
        [TestCase(1, "live/musicscores/m1193/m1193_part_01")]
        public void IndexedNativeSongPartsFollowExplicitContextNotSongIdentity(int variation, string expected)
        {
            // Installed catalog records281159/281160, not a production song rule.
            var settings = LiveSettingsParser.Parse(Header + "1,0,Cutt_son1193\n2,1,10154,0\n");
            var index = new LiveResourceIndex(new[]
                { "live/musicscores/m1193/m1193_part", "live/musicscores/m1193/m1193_part_01" });
            var plan = LiveResourceResolver.Resolve(settings, 1193, index,
                new LiveResourceContext(false, songPartVariationId: variation));
            Assert.That(plan.SongPartVariationId, Is.EqualTo(variation));
            Assert.That(Director.RequireRootResource(plan, "SongPart"), Is.EqualTo(expected));
        }

        private static LiveTimelineKeyLipSyncData.SongPartVariationLipSyncTarget Target(int id, LiveCharaPositionFlag flags)
        {
            return new LiveTimelineKeyLipSyncData.SongPartVariationLipSyncTarget
                { SongPartVariationId = id, PositionFlag = flags };
        }
    }
}
