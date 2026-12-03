using System;
using System.Linq;
using System.Reflection;
using Gallop.CutIn.Cutt;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaPreviewSequenceTests
    {
        static GachaReplayEntry Entry(int id, int rarity)
        {
            var common = new UmaDatabaseEntry { Name = rarity >= 3
                ? GachaReplayCatalog.SSRCommonRevealTimelineKey : GachaReplayCatalog.CommonRevealTimelineKey };
            var reveal = rarity >= 3 ? new UmaDatabaseEntry { Name = $"cutt/cutin/skill/crd{id}_001/crd{id}_001" } : common;
            return (GachaReplayEntry)Activator.CreateInstance(typeof(GachaReplayEntry),
                BindingFlags.Instance | BindingFlags.NonPublic, null,
                new object[] { id, id, rarity, id, null, null, "Synthetic result", reveal, common, null,
                    Array.Empty<UmaDatabaseEntry>(), Array.Empty<string>(), null }, null);
        }

        [TestCase(1, 1, 5)]
        [TestCase(1, 3, 6)]
        [TestCase(10, 1, 14)]
        [TestCase(10, 3, 24)]
        public void UsesNativeInitialGateAndReusesItForLaterResults(int count, int rarity, int expected)
        {
            var entry = Entry(1234, rarity);
            var request = count == 1 ? GachaPreviewRequest.Single(entry)
                : GachaPreviewRequest.Ten(Enumerable.Repeat(entry, count));
            var cuts = GachaPreviewSequence.Build(request);
            Assert.That(cuts.Count, Is.EqualTo(expected));
            Assert.That(cuts[0].Phase, Is.EqualTo(GachaPreviewPhase.Introduction));
            Assert.That(cuts[1].AssetKey, Does.Contain(count == 1 ? "gate_single_001" : "gate_001"));
            Assert.That(cuts.Count(c => c.Phase == GachaPreviewPhase.GateExit), Is.EqualTo(1));
            Assert.That(cuts.Last().Phase, Is.EqualTo(GachaPreviewPhase.Completion));
            Assert.That(cuts.Select(c => c.InstanceId), Is.EqualTo(Enumerable.Range(0, cuts.Count)));
            Assert.That(cuts.Where(c => c.Phase == GachaPreviewPhase.CharacterReveal).Select(c => c.ResultIndex),
                Is.EqualTo(Enumerable.Range(0, count)));
        }

        [TestCase(1, 6)]
        [TestCase(2, 6)]
        [TestCase(3, 0)]
        public void RevealStartsAtNativeEntryFrame(int rarity, int frame)
        {
            var cut = GachaPreviewSequence.Build(GachaPreviewRequest.Single(Entry(1234, rarity), false)).Last();
            Assert.That(cut.Phase, Is.EqualTo(GachaPreviewPhase.CharacterReveal));
            Assert.That(cut.EntryFrame, Is.EqualTo(frame));
        }

        [TestCase(0, 25)]
        [TestCase(4, 26)]
        public void PromotionAddsOnlyTheRequiredGateCuts(int slot, int expected)
        {
            var request = GachaPreviewRequest.Ten(Enumerable.Repeat(Entry(1234, 3), 10));
            var doors = Enumerable.Repeat(3, 10).ToArray(); doors[slot] = 1;
            var cuts = GachaPreviewSequence.Build(request.WithPresentation(1, 1, doors));
            Assert.That(cuts.Count, Is.EqualTo(expected));
            var promotion = cuts.Single(c => c.Phase == GachaPreviewPhase.Promotion);
            Assert.That(promotion.ResultIndex, Is.EqualTo(slot));
            Assert.That(promotion.EntryFrame, Is.EqualTo(24));
            Assert.That(promotion.DoorRarity, Is.EqualTo(3));
            Assert.That(cuts[promotion.InstanceId + 1].Phase, Is.EqualTo(GachaPreviewPhase.GateExit));
        }

        [Test]
        public void ExplicitNoIntroductionDoesNotInsertGatesEvenForPromotedDoors()
        {
            var request = GachaPreviewRequest.Ten(Enumerable.Repeat(Entry(1234, 3), 10), false)
                .WithPresentation(2, 7, Enumerable.Repeat(1, 10));
            var cuts = GachaPreviewSequence.Build(request);
            Assert.That(cuts.Count, Is.EqualTo(20));
            Assert.That(cuts.All(c => c.Phase == GachaPreviewPhase.CommonReveal || c.Phase == GachaPreviewPhase.CharacterReveal), Is.True);
        }

        [TestCase(1, 6, GachaReplayCatalog.CommonRevealTimelineKey)]
        [TestCase(2, 6, GachaReplayCatalog.CommonRevealTimelineKey)]
        [TestCase(3, 0, "cutt/cutin/skill/crd1234_001/crd1234_001")]
        public void CutInOnlyBuildsExactlyOneRevealAtTheNativeEntryFrame(int rarity, int frame, string assetKey)
        {
            var entry = Entry(1234, rarity);
            var request = GachaPreviewRequest.SingleCutIn(entry);
            Assert.That(request.CutInOnly, Is.True);
            Assert.That(request.IncludeIntroduction, Is.False);
            Assert.That(request.DrawCount, Is.EqualTo(1));
            var cuts = GachaPreviewSequence.Build(request);
            Assert.That(cuts, Has.Count.EqualTo(1));
            Assert.That(cuts[0].Phase, Is.EqualTo(GachaPreviewPhase.CharacterReveal));
            Assert.That(cuts[0].ResultIndex, Is.EqualTo(0));
            Assert.That(cuts[0].EntryFrame, Is.EqualTo(frame));
            Assert.That(cuts[0].AssetKey, Is.EqualTo(assetKey));
        }

        [Test]
        public void CutInOnlySurvivesRequestCopiesAndRejectsMissingCards()
        {
            var request = GachaPreviewRequest.SingleCutIn(Entry(1234, 3)).WithOpener(9002);
            Assert.That(request.CutInOnly, Is.True);
            Assert.That(request.OpenerCharaId, Is.EqualTo(9002));
            Assert.Throws<ArgumentException>(() => GachaPreviewRequest.SingleCutIn(null));
        }

        [Test]
        public void FirstPopulatedNativeEffectConditionWinsInsteadOfAndingAllFields()
        {
            var request = GachaPreviewRequest.Single(Entry(1234, 3)).WithPresentation(2, 1, new[] { 1 });
            var condition = new TimelineKeyEffectDataList
            {
                GachaConditionCorridorDoor = 1 << 2,
                GachaConditionGate = 1 << 7,
                GachaConditionDoor = 1 << 3,
                GachaConditionChara = 1
            };
            Assert.That(GachaPreviewConditions.Matches(condition, request, 0), Is.True);
            condition.GachaConditionCorridorDoor = 0;
            Assert.That(GachaPreviewConditions.Matches(condition, request, 0), Is.False);
            condition.GachaConditionGate = 0;
            condition.GachaConditionDoor = 1 << 1;
            Assert.That(GachaPreviewConditions.Matches(condition, request, 0), Is.True);
        }

        [Test]
        public void RequestCopiesResultsAndPresentationAndPreservesThemAcrossOpenerChanges()
        {
            var entry = Entry(1234, 3);
            var entries = Enumerable.Repeat(entry, 10).ToArray();
            var doors = Enumerable.Repeat(2, 10).ToArray();
            var request = GachaPreviewRequest.Ten(entries).WithPresentation(2, 7, doors).WithOpener(9002);
            entries[0] = Entry(5678, 1); doors[0] = 1;
            Assert.That(request.Results[0], Is.SameAs(entry));
            Assert.That(request.InitialDoorRarities[0], Is.EqualTo(2));
            Assert.That(request.OpenerCharaId, Is.EqualTo(9002));
            Assert.That(request.CorridorVariant, Is.EqualTo(2));
            Assert.That(request.GateVariant, Is.EqualTo(7));
            Assert.That(GachaPreviewSequence.Build(request)[0].AssetKey, Does.Contain("gac_chr_start_002"));
        }

        [TestCase(0)]
        [TestCase(2)]
        [TestCase(9)]
        [TestCase(11)]
        public void RejectsNonTenLineups(int count)
            => Assert.Throws<ArgumentException>(() => GachaPreviewRequest.Ten(Enumerable.Repeat(Entry(1234, 1), count)));

        [Test]
        public void RejectsMissingResultsAndInvalidPresentationWithoutMutation()
        {
            Assert.Throws<ArgumentException>(() => GachaPreviewRequest.Single(null));
            Assert.Throws<ArgumentNullException>(() => GachaPreviewRequest.Ten(null));
            Assert.Throws<ArgumentException>(() => GachaPreviewRequest.Single(Entry(1234, 0)));
            var request = GachaPreviewRequest.Single(Entry(1234, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => request.WithOpener(1001));
            Assert.Throws<ArgumentOutOfRangeException>(() => request.WithPresentation(0, 1, new[] { 1 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => request.WithPresentation(3, 1, new[] { 1 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => request.WithPresentation(1, 0, new[] { 1 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => request.WithPresentation(1, 8, new[] { 1 }));
            Assert.Throws<ArgumentException>(() => request.WithPresentation(1, 1, Array.Empty<int>()));
            Assert.Throws<ArgumentException>(() => request.WithPresentation(1, 1, new[] { 0 }));
            Assert.Throws<ArgumentException>(() => request.WithPresentation(1, 1, new[] { 3 }));
            Assert.That(request.InitialDoorRarities[0], Is.EqualTo(2));
        }
    }
}
