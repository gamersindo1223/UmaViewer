using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeMotionSwapTests
    {
        static LiveNativeMotionSwapContext Cast(Func<int, int?> hand = null)
            => new LiveNativeMotionSwapContext(new[] {
                new LiveNativeMotionSwapContext.Actor(1001, new[] { 7, 8 }),
                new LiveNativeMotionSwapContext.Actor(1002, new[] { 9 }) }, hand);
        static LiveTimelineKeyCharaMotionData.SwapMotionData Swap(int order, int chara = 1001)
            => new LiveTimelineKeyCharaMotionData.SwapMotionData {
                TargetMotion = LiveTimelineKeyCharaMotionData.SwapMotionData.TargetMotionType.AnimationClip1,
                TargetOrder = order, ActiveCharaId = true, CharaId = chara, SwapMotionName = "native_swap" };
        [Test]
        public void TargetOrderIsOneBasedAndNoActiveTopConditionDoesNotMatch()
        {
            var context = Cast();
            Assert.That(context.Matches(Swap(0)), Is.False); Assert.That(context.Matches(Swap(1)), Is.True);
            Assert.That(context.Matches(Swap(2)), Is.False); Assert.That(context.Matches(Swap(3)), Is.False);
            var row = Swap(1); row.ActiveCharaId = false; Assert.That(context.Matches(row), Is.False);
            row.ActiveCharaId = true; row.CharaId = -1; Assert.That(context.Matches(row), Is.False);
        }
        [Test]
        public void AnyReservedDressAndAllAndConditionsAreAppliedWithoutCurrentOutfitGuess()
        {
            var context = Cast(); var row = Swap(1); row.ActiveDressId = true; row.DressId = 8;
            row.AndConditionDataArray = new[] { new LiveTimelineKeyCharaMotionData.SwapMotionData.AndConditionData {
                TargetOrder = 2, ActiveCharaId = true, CharaId = 1002, ActiveDressId = true, DressId = 9 } };
            Assert.That(context.Matches(row), Is.True);
            row.AndConditionDataArray[0].DressId = 8; Assert.That(context.Matches(row), Is.False);
            row.AndConditionDataArray[0].ActiveDressId = false; row.AndConditionDataArray[0].ActiveCharaId = false;
            Assert.That(context.Matches(row), Is.True, "Native AND row can have no active condition; top row cannot.");
        }
        [Test]
        public void NativeLastEligibleSwapWinsGloballyNotOnePerClip()
        {
            var first = Swap(1); var last = Swap(2, 1002);
            last.TargetMotion = LiveTimelineKeyCharaMotionData.SwapMotionData.TargetMotionType.AnimationClip3;
            var key = new LiveTimelineKeyCharaMotionData { SwapMotionDataArray = new[] { first, last, Swap(3) } };
            Assert.That(Cast().Select(key), Is.SameAs(last));
        }
        [Test]
        public void MoesodeUsesNativeExtensionHandAndDoesNotGuessFromDressId()
        {
            var row = Swap(1); row.ActiveCharaId = false;
            row.DressCondition = LiveTimelineKeyCharaMotionData.SwapMotionData.DressConditionType.Moesode;
            Assert.Throws<InvalidOperationException>(() => Cast().Matches(row));
            Assert.That(Cast(id => id == 8 ? 1 : (int?)null).Matches(row), Is.True);
            Assert.That(Cast(id => 0).Matches(row), Is.False);
        }
        [Test]
        public void DressExtensionUsesRecordDressHandColumnsLastDuplicateAndValidEnumsOnly()
        {
            var data = LiveNativeDressDataExtension.Parse("id,dress,hand\n1,7,1\n2,8,0\n3,7,0\n4,8,9\n5,9,1\ninvalid,10,1");
            Assert.That(data.Hand(7), Is.EqualTo(0)); Assert.That(data.Hand(8), Is.EqualTo(0));
            Assert.That(data.Hand(9), Is.EqualTo(1)); Assert.That(data.Hand(10), Is.Null);
        }
    }
}
