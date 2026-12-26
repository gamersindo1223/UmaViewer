using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>Bridges UI state to the existing raw native roster builder.
    /// Explicit free-choice/reference requests stay strict; ordinary Play stages only
    /// genuinely empty slots through Builder's shared upstream random-fill policy.</summary>
    public static class LiveNativeRosterUi
    {
        public static LiveReferenceRosterResult BuildOrdinary(int musicId, int memberCount,
            IReadOnlyList<LiveCharacterSelect> selectors, IReadOnlyList<DataRow> fixedRows,
            IReadOnlyList<CharaEntry> displayCharacters, LiveModelDataSource data,
            IReadOnlyList<CharaEntry> randomCharacters, Func<int, int, int> randomRange)
        {
            if (selectors == null) throw new ArgumentNullException(nameof(selectors));
            if (memberCount <= 0 || selectors.Count != memberCount)
                throw new InvalidOperationException("The visible actor slots do not match the live's authored member count.");
            if (fixedRows == null) throw new ArgumentNullException(nameof(fixedRows));
            if (displayCharacters == null) throw new ArgumentNullException(nameof(displayCharacters));
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (fixedRows.Count > memberCount)
                throw new InvalidOperationException("Native fixed-member count exceeds the live actor count.");
            var fixedSelections = ResolveFixed(musicId, "Ordinary live UI selection", fixedRows);
            int editableCount = memberCount - fixedSelections.Count;
            // Validate every chosen actor and the complete fixed append before drawing random
            // choices. Missing fixed slots or stale plans are errors, not random candidates.
            for (int i = 0; i < selectors.Count; i++)
            {
                var selector = selectors[i];
                if (selector == null) throw new InvalidOperationException("Missing live selector at position " + (i + 1) + ".");
                if (i < editableCount && selector.IsEmpty) continue;
                var actor = ResolveExplicit(i, selector, data);
                if (i >= editableCount) RequireFixedMatch(actor.Context.Selection, fixedSelections[i - editableCount]);
                else if (actor.Context.Selection.Source == LiveActorSource.Fixed)
                    throw new InvalidOperationException("A fixed actor cannot occupy an editable live position.");
            }
            var holder = new UnityEngine.GameObject("PendingOrdinaryLiveRoster");
            try
            {
                var pending = new List<LiveCharacterSelect>(selectors.Count);
                foreach (var source in selectors)
                {
                    var target = holder.AddComponent<LiveCharacterSelect>();
                    if (source.ActorPlan != null) target.SetNative(source.CharaEntry, source.ActorPlan);
                    else
                    {
                        target.CharaEntry = source.CharaEntry; target.CostumeId = source.CostumeId;
                        target.HeadCostumeId = source.HeadCostumeId; target.OriginalDressId = source.OriginalDressId;
                        target.BodyTextures = source.BodyTextures;
                    }
                    pending.Add(target);
                }
                UmaViewerBuilder.FillOrdinaryLiveSelection(pending, randomCharacters, randomRange);
                return BuildFreeChoice(musicId, memberCount, "Ordinary live UI selection (empty slots randomized)",
                    pending, fixedRows, displayCharacters, data);
            }
            finally
            {
                if (UnityEngine.Application.isPlaying) UnityEngine.Object.Destroy(holder);
                else UnityEngine.Object.DestroyImmediate(holder);
            }
        }

        static IReadOnlyList<LiveActorSelection> ResolveFixed(int musicId, string policy, IReadOnlyList<DataRow> fixedRows)
            => fixedRows.Count == 0 ? Array.Empty<LiveActorSelection>()
                : LiveNativeRosterSelection.Resolve(LiveReferenceRosterRequest.FreeChoice(musicId, fixedRows.Count, policy,
                    Array.Empty<LiveReferenceRosterSnapshotMember>()), Array.Empty<DataRow>(), fixedRows);

        public static void ValidateSelection(int index, LiveCharacterSelect selector, bool allowEmpty)
        {
            if (selector == null) throw new ArgumentException("Missing live selector at position " + (index + 1) + ".");
            if (allowEmpty && selector.IsEmpty) return;
            if (selector.CharaEntry == null || selector.CharaEntry.Id <= 0 || string.IsNullOrEmpty(selector.CostumeId))
                throw new InvalidOperationException("Choose an explicit character and costume for position " + (index + 1)
                    + ". An incomplete explicit selection is not an empty random slot.");
            var actor = selector.ActorPlan;
            if (actor != null && (selector.CharaEntry.Id != actor.Context.Selection.IdentityId
                || selector.CharaEntry.IsMob != actor.Context.IsMob || selector.CostumeId != actor.Models[0].CostumeId
                || selector.HeadCostumeId != actor.Models[0].HeadCostumeId || selector.OriginalDressId != actor.Models[0].DressId
                || selector.BodyTextures != null))
                throw new InvalidOperationException("Selector fields disagree with the immutable actor at position " + (index + 1)
                    + ". Apply the explicit edit rather than silently using a stale native plan.");
        }

        static LiveActorPlan ResolveExplicit(int index, LiveCharacterSelect selector, LiveModelDataSource data)
        {
            ValidateSelection(index, selector, false);
            return LiveCharacterLoad.ResolveSelection(index, selector, data).ActorPlan;
        }

        static void RequireFixedMatch(LiveActorSelection selected, LiveActorSelection expected)
        {
            if (selected.Source != LiveActorSource.Fixed || selected.IdentityId != expected.IdentityId
                || selected.SourceRowId != expected.SourceRowId || !selected.DressIds.SequenceEqual(expected.DressIds)
                || !selected.DressColors.SequenceEqual(expected.DressColors))
                throw new InvalidOperationException("The displayed fixed member no longer matches its raw source row.");
        }

        public static LiveReferenceRosterResult BuildFreeChoice(int musicId, int memberCount,
            string policy, IReadOnlyList<LiveCharacterSelect> selectors, IReadOnlyList<DataRow> fixedRows,
            IReadOnlyList<CharaEntry> displayCharacters, LiveModelDataSource data)
        {
            if (selectors == null) throw new ArgumentNullException(nameof(selectors));
            if (fixedRows == null) throw new ArgumentNullException(nameof(fixedRows));
            if (data == null) throw new ArgumentNullException(nameof(data));
            var snapshot = new List<LiveReferenceRosterSnapshotMember>();
            bool fixedStarted = false;
            int fixedIndex = 0;
            IReadOnlyList<LiveActorSelection> fixedSelections = ResolveFixed(musicId, policy, fixedRows);
            for (int i = 0; i < selectors.Count; i++)
            {
                var current = ResolveExplicit(i, selectors[i], data);
                var selection = current.Context.Selection;
                if (selection.Source == LiveActorSource.Fixed)
                {
                    fixedStarted = true;
                    if (fixedIndex >= fixedRows.Count) throw new InvalidOperationException("Unexpected fixed roster member.");
                    RequireFixedMatch(selection, fixedSelections[fixedIndex++]);
                    continue;
                }
                if (fixedStarted) throw new InvalidOperationException("Editable actors cannot follow the native fixed-member append.");
                snapshot.Add(ToSnapshot(snapshot.Count + 1, current));
            }
            if (fixedStarted && fixedIndex != fixedRows.Count)
                throw new InvalidOperationException("The displayed fixed-member append is incomplete.");
            var request = LiveReferenceRosterRequest.FreeChoice(musicId, memberCount, policy, snapshot);
            return LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), fixedRows, displayCharacters, data);
        }

        public static LiveReferenceRosterSnapshotMember ToSnapshot(int positionId, LiveActorPlan actor)
        {
            if (actor == null) throw new ArgumentNullException(nameof(actor));
            var selected = actor.Context.Selection;
            return new LiveReferenceRosterSnapshotMember(positionId, selected.IsMob ? 2 : 1, selected.IdentityId,
                selected.DressIds[0], selected.DressColors[0], selected.DressIds[1], selected.DressColors[1],
                selected.IdentityId, selected.HeadSubIds[0], selected.HeadSubIds[1], selected.VocalCharacterId,
                selected.ColorSetIds[0], selected.ColorSetIds[1]);
        }

        // dress_data.id identifies an outfit; its body key is shared by multiple outfits.
        public static IEnumerable<(int DressId, string CostumeId)> PrimaryDressChoices(CharaEntry character,
            LiveModelDataSource data, int? explicitDressId = null)
        {
            if (character == null) throw new ArgumentNullException(nameof(character));
            if (data == null) throw new ArgumentNullException(nameof(data));
            var row = character.IsMob ? data.Mob(character.Id) : data.Character(character.Id);
            foreach (var dress in data.Dresses)
            {
                int id = dress.Int("id");
                if ((explicitDressId.HasValue && id != explicitDressId.Value) || dress.Int("use_live") <= 0) continue;
                int owner = dress.Int("chara_id");
                if (owner != 0 && (character.IsMob || owner != character.Id)) continue;
                int body = dress.Int("body_type"), sub = dress.Int("body_type_sub");
                if (body >= 100) yield return (id, sub.ToString("D2", System.Globalization.CultureInfo.InvariantCulture));
                else
                {
                    int parts = LiveNativeModelResolver.BodyParts(row.Int("sex"), dress.Int("body_shape"), dress.Int("use_gender") != 0);
                    yield return (id, FormattableString.Invariant($"{body:D4}_{sub:D2}_{parts:D2}"));
                }
            }
        }

        public static LiveActorPlan ResolvePrimaryEdit(LiveCharacterSelect previous, CharaEntry character,
            string costumeId, string headCostumeId, int? explicitDressId, LiveModelDataSource data)
        {
            if (previous == null) throw new ArgumentNullException(nameof(previous));
            if (previous.ActorPlan?.Context.Selection.Source == LiveActorSource.Fixed)
                throw new InvalidOperationException("An authored fixed actor cannot be replaced by a manual selection.");
            var matches = PrimaryDressChoices(character, data, explicitDressId).Where(choice => choice.CostumeId == costumeId).ToArray();
            if (matches.Length == 0) throw new InvalidOperationException($"No matching live dress for character {character.Id}, costume {costumeId}.");
            if (matches.Length != 1) throw new InvalidOperationException($"Multiple live dresses use costume {costumeId}; choose a dress ID.");
            int head = -1;
            if (!string.IsNullOrEmpty(headCostumeId) && !int.TryParse(headCostumeId,
                System.Globalization.NumberStyles.Integer,System.Globalization.CultureInfo.InvariantCulture,out head))
                throw new InvalidOperationException("Selected head subtype is not a native integer.");
            var old = previous.ActorPlan?.Context.Selection;
            bool sameActor = old != null && old.IdentityId == character.Id && old.IsMob == character.IsMob;
            int dressId = matches[0].DressId;
            bool sameDress = sameActor && old.DressIds[0] == dressId;
            return LiveNativeModelResolver.Resolve(new LiveActorSelection(old?.SourceIndex ?? 0,
                character.IsMob ? 1 : character.Id, character.IsMob ? character.Id : 0,
                new[] { dressId, sameActor ? old.DressIds[1] : -1 },
                new[] { sameDress ? old.DressColors[0] : -1, sameActor ? old.DressColors[1] : -1 },
                new[] { head, sameActor ? old.HeadSubIds[1] : -1 }, sameActor ? old.VocalCharacterId : 0,
                new[] { sameDress ? old.ColorSetIds[0] : 0, sameActor ? old.ColorSetIds[1] : 0 },
                LiveActorSource.FreeChoice, old?.SourcePositionId ?? 0), data);
        }

        public static bool Matches(LiveCharacterSelect selector, LiveReferenceRosterMember reference)
        {
            if (selector == null || reference == null || selector.ActorPlan == null) return false;
            return ReferenceEquals(selector.ActorPlan, reference.ActorPlan)
                && selector.CharaEntry != null && selector.CharaEntry.Id == reference.ActorPlan.Context.Selection.IdentityId
                && selector.CharaEntry.IsMob == reference.ActorPlan.Context.IsMob
                && selector.CostumeId == reference.CostumeId && selector.HeadCostumeId == reference.HeadCostumeId
                && selector.OriginalDressId == reference.OriginalDressId;
        }
    }
}
