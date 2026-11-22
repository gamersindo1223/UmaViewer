using System;
using System.Collections.Generic;
using System.Linq;

namespace Gallop.Live.Cutt
{
    // October0x4DE9E20/0x4DEE6D0/0x4DEF070. Predicate target order is1-based
    // original cast order, independent of the actor currently sampling this key.
    public sealed class LiveNativeMotionSwapContext
    {
        public sealed class Actor
        {
            public int CharacterId { get; }
            public IReadOnlyList<int> DressIds { get; }
            public Actor(int characterId, IEnumerable<int> dresses)
            { CharacterId = characterId; DressIds = Array.AsReadOnly((dresses ?? throw new ArgumentNullException(nameof(dresses))).ToArray()); }
        }
        readonly IReadOnlyList<Actor> actors;
        readonly Func<int, int?> dressHand;
        public LiveNativeMotionSwapContext(IReadOnlyList<Actor> actors, Func<int, int?> nativeDressHand = null)
        { this.actors = actors ?? throw new ArgumentNullException(nameof(actors)); dressHand = nativeDressHand; }

        public static LiveNativeMotionSwapContext FromActors(IReadOnlyList<LiveActiveOutfitOwner> actors, Func<int, int?> nativeDressHand = null)
        {
            if (actors == null) throw new ArgumentNullException(nameof(actors));
            return new LiveNativeMotionSwapContext(actors.Select(actor => actor == null ? null
                : new Actor(actor.Plan.Context.CharacterId, actor.Plan.Models.Select(model => model.DressId))).ToArray(), nativeDressHand);
        }
        public LiveTimelineKeyCharaMotionData.SwapMotionData Select(LiveTimelineKeyCharaMotionData key)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            LiveTimelineKeyCharaMotionData.SwapMotionData selected = null;
            if (key.SwapMotionDataArray != null)
                foreach (var swap in key.SwapMotionDataArray)
                    if (Matches(swap)) selected = swap; //0x4DEF162..170 stores LAST successful index.
            return selected;
        }
        public bool Matches(LiveTimelineKeyCharaMotionData.SwapMotionData swap)
        {
            if (swap == null || swap.TargetMotion == LiveTimelineKeyCharaMotionData.SwapMotionData.TargetMotionType.None
                || string.IsNullOrEmpty(swap.SwapMotionName)) return false;
            if (!TryActor(swap.TargetOrder, out var actor)) return false;
            int tests = 0;
            if (!Condition(actor, swap.ActiveCharaId, swap.CharaId, swap.ActiveDressId, swap.DressId, swap.DressCondition, ref tests) || tests == 0) return false;
            if (swap.AndConditionDataArray == null) throw new InvalidOperationException("Native swap has a null AND-condition array.");
            foreach (var condition in swap.AndConditionDataArray)
            {
                if (condition == null) throw new InvalidOperationException("Native swap has a null AND condition.");
                if (!TryActor(condition.TargetOrder, out var other)) return false;
                int ignored = 0;
                if (!Condition(other, condition.ActiveCharaId, condition.CharaId, condition.ActiveDressId,
                    condition.DressId, condition.DressCondition, ref ignored)) return false;
            }
            return true;
        }
        bool TryActor(int order, out Actor actor)
        {
            actor = order > 0 && order <= actors.Count ? actors[order - 1] : null;
            return actor != null;
        }
        bool Condition(Actor actor, bool useCharacter, int character, bool useDress, int dress,
            LiveTimelineKeyCharaMotionData.SwapMotionData.DressConditionType condition, ref int tests)
        {
            if (useCharacter && character > -1) { tests++; if (actor.CharacterId != character) return false; }
            if (useDress && dress > -1) { tests++; if (!actor.DressIds.Contains(dress)) return false; }
            if (condition == LiveTimelineKeyCharaMotionData.SwapMotionData.DressConditionType.Moesode)
            {
                tests++;
                if (dressHand == null) throw new InvalidOperationException("Native Moesode swap requires the installed DressDataExtension table.");
                if (!actor.DressIds.Any(id => dressHand(id) == 1)) return false;
            }
            // Unknown extension enum is not an additional condition in the native switch.
            return true;
        }
    }
}
