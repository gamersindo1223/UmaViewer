using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveRosterNativeSelectionTests
    {
        static DataRow Member(int position, int id, int type = 1, int second = -1, int vocal = 0, int set = 0)
            => LiveModelPlanTests.Row("id", position, "music_id", 1157, "position_id", position,
                "chara_type", type, "chara_id", id, "dress_id", 55, "dress_color", 0,
                "second_dress_id", second, "second_dress_color", 3, "vocal_chara_id", vocal, "set_id", set);
        static DataRow Fixed(int id, int order, int character)
            => LiveModelPlanTests.Row("id", id, "music_id", 1157, "order", order, "chara_id", character,
                "dress_id1", character * 100 + 1, "dress_id2", -1, "dress_color1", 0, "dress_color2", 0);
        [Test]
        public void NativeFixedQueryOrderAppendsWithoutUsingOrderAsInsertionIndex()
        {
            var rows = new[] { Member(1, 1080), Member(2, 1100) };
            var fixedRows = new[] { Fixed(3, 8, 9050), Fixed(2, 7, 9051) };
            var roster = LiveNativeRosterSelection.Resolve(LiveReferenceRosterRequest.Recommended(1157, 4), rows, fixedRows);
            Assert.That(roster.Select(member => member.IdentityId), Is.EqualTo(new[] { 1080, 1100, 9050, 9051 }));
            Assert.That(roster.Skip(2).Select(member => member.SourceOrder), Is.EqualTo(new[] { 8, 7 }));
            Assert.That(roster[2].DressIds[1], Is.EqualTo(-1));
        }
        [Test]
        public void StoryPacksExplicitSetPreservingVocalMobAndSecondOutfit()
        {
            var rows = new[] { Member(7, 8000, 2, 7, 1001, 21), Member(2, 1001, second: 100102, vocal: 1002, set: 21) };
            var roster = LiveNativeRosterSelection.Resolve(LiveReferenceRosterRequest.Story(1157, 2, 21), rows, new[] { Fixed(1, 1, 9050) });
            Assert.That(roster.Select(member => member.SourcePositionId), Is.EqualTo(new[] { 2, 7 }));
            Assert.That(roster[1].CharacterId, Is.EqualTo(1)); Assert.That(roster[1].MobId, Is.EqualTo(8000));
            Assert.That(roster[1].VocalCharacterId, Is.EqualTo(1001));
            Assert.That(roster[0].DressIds[1], Is.EqualTo(100102)); Assert.That(roster[0].DressColors[1], Is.EqualTo(3));
        }
        [Test]
        public void IncompleteRecommendationNeverPadsNativeMemberCount()
        {
            var rows = Enumerable.Range(1, 18).Select(i => Member(i, 1000 + i)).ToArray();
            Assert.Throws<InvalidOperationException>(() => LiveNativeRosterSelection.Resolve(LiveReferenceRosterRequest.Recommended(1157, 20), rows, Array.Empty<DataRow>()));
        }
        [Test]
        public void FreeChoiceCarriesExplicitColorsBothHeadsAndVocalWithoutRecommendations()
        {
            var request = LiveReferenceRosterRequest.FreeChoice(1157, 1, "explicit user cast", new[] {
                new LiveReferenceRosterSnapshotMember(1, 1, 1001, 7, 2, 100102, 3, 1001, 0, 2, 1002, 340001, 350001) });
            var roster = LiveNativeRosterSelection.Resolve(request, Array.Empty<DataRow>(), Array.Empty<DataRow>());
            Assert.That(roster[0].DressColors, Is.EqualTo(new[] { 2, 3 }));
            Assert.That(roster[0].HeadSubIds, Is.EqualTo(new[] { 0, 2 }));
            Assert.That(roster[0].ColorSetIds, Is.EqualTo(new[] { 340001, 350001 }));
            Assert.That(roster[0].VocalCharacterId, Is.EqualTo(1002));
        }
        [Test]
        public void EmptyExplicitCastNeverUsesRecommendationRows()
        {
            var request = LiveReferenceRosterRequest.FreeChoice(1157, 1, "deliberately empty", Array.Empty<LiveReferenceRosterSnapshotMember>());
            Assert.Throws<InvalidOperationException>(() => LiveNativeRosterSelection.Resolve(request, new[] { Member(1, 1080) }, Array.Empty<DataRow>()));
        }
        [Test]
        public void NativeColorSetFallbackPreservesQueryOrderAndOnlyFallsBackOnMissingId()
        {
            var first = LiveModelPlanTests.Row("id", 340002, "dress_id", 34, "area_map_id", 2);
            var second = LiveModelPlanTests.Row("id", 340001, "dress_id", 34, "area_map_id", 1);
            var defaults = LiveModelPlanTests.Row("id", 1, "chara_id", 1001, "color_set_id", 340001);
            var source = new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() },
                LiveModelPlanTests.BaseAssets(), colorSets: new[] { first, second }, defaultColorSets: new[] { defaults });
            Assert.That(source.ResolveColorSet(1001, 34, 0).Int("id"), Is.EqualTo(340001));
            Assert.That(source.ResolveColorSet(1002, 34, 0).Int("id"), Is.EqualTo(340002));
            Assert.That(source.ResolveColorSet(1001, 99, 340001).Int("id"), Is.EqualTo(340001), "An existing explicit ID is not silently substituted on dress mismatch.");
        }
        [Test]
        public void Native1157RecommendationSelectsEightRegardlessOfSuppliedZeroOrSeven()
        {
            // Native Settings1157 line rules, not a fabricated reachable cast for Type07.
            var settings = LiveSettingsParser.Parse("id,type,param1,param2,param3\n1,23,1,1080,8\n");
            var source = Member(1, 1080); var before = source.ItemArray.ToArray();
            var roster = LiveNativeRosterSelection.Resolve(LiveReferenceRosterRequest.Recommended(1157, 1), new[] { source }, Array.Empty<DataRow>());
            foreach (int initial in new[] { 0, 7 })
            {
                var resources = LiveResourceResolver.Resolve(settings, 1157, new LiveResourceIndex(Array.Empty<string>()),
                    new LiveResourceContext(false, roster.Select(member => new LivePerformer(member.CharacterId, member.DressIds)), sheetVariationId: initial));
                Assert.That(resources.SheetVariationId, Is.EqualTo(8));
            }
            Assert.That(source.ItemArray, Is.EqualTo(before));
        }
    }
}
