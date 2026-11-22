using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Gallop.Live
{
    public static class LiveNativeRosterSelection
    {
        // Source queries are separate on purpose. No model/UI cache may provide a cast.
        // October fixed append0x3820F00: supplied fixed list is appended verbatim; `order`
        // is provenance, not an insertion index. Story0x50F02E0 packs returned position order.
        public static IReadOnlyList<LiveActorSelection> Resolve(LiveReferenceRosterRequest request,
            IReadOnlyList<DataRow> rows, IReadOnlyList<DataRow> fixedRows)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.MusicId <= 0 || request.ExpectedMemberCount <= 0)
                throw new ArgumentException("Native roster needs a positive music identity and member count.", nameof(request));
            if (rows == null) throw new ArgumentNullException(nameof(rows));
            var result = new List<LiveActorSelection>();
            if (request.Source == LiveReferenceRosterSource.Story)
            {
                if (request.StorySetId <= 0) throw new InvalidOperationException("An explicit story set is required.");
                var positions = new HashSet<int>();
                foreach (var raw in rows.OrderBy(row => N(row, "position_id")))
                {
                    if (!positions.Add(N(raw, "position_id"))) throw new InvalidOperationException("Duplicate native story position.");
                    if (N(raw, "set_id") != request.StorySetId) throw new InvalidOperationException("Story set mismatch.");
                    ValidateMusic(raw, request.MusicId);
                    result.Add(FromRow(raw, result.Count, LiveActorSource.Story, N(raw, "vocal_chara_id"), request.StorySetId));
                }
            }
            else if (request.Source == LiveReferenceRosterSource.Recommended)
            {
                foreach (var raw in rows.OrderBy(row => N(row, "position_id")))
                {
                    ValidateMusic(raw, request.MusicId);
                    if (N(raw, "position_id") != result.Count + 1) throw new InvalidOperationException("Recommendation positions are not complete/contiguous.");
                    result.Add(FromRow(raw, result.Count, LiveActorSource.Recommendation));
                }
            }
            else if (request.Source == LiveReferenceRosterSource.CustomSnapshot || request.Source == LiveReferenceRosterSource.FreeChoice)
            {
                if (string.IsNullOrWhiteSpace(request.SnapshotName)) throw new InvalidOperationException("An explicit snapshot name/free-choice policy is required.");
                var ordered = request.Snapshot.OrderBy(member => member?.PositionId ?? int.MinValue).ToArray();
                foreach (var member in ordered)
                {
                    if (member == null || member.PositionId != result.Count + 1) throw new InvalidOperationException("Snapshot positions must be complete and ordered.");
                    if (member.HeadCharaId != member.CharaId) throw new InvalidOperationException("A native live actor cannot substitute a different character's head.");
                    if (member.CharaType != 1 && member.CharaType != 2) throw new InvalidOperationException("Invalid native chara_type.");
                    result.Add(new LiveActorSelection(result.Count, member.CharaType == 2 ? 1 : member.CharaId,
                        member.CharaType == 2 ? member.CharaId : 0, new[] { member.DressId, member.SecondDressId },
                        new[] { member.DressColor, member.SecondDressColor }, new[] { member.HeadSubId, member.SecondHeadSubId },
                        member.VocalCharaId, new[] { member.ColorSetId, member.SecondColorSetId },
                        request.Source == LiveReferenceRosterSource.FreeChoice ? LiveActorSource.FreeChoice : LiveActorSource.Snapshot,
                        member.PositionId));
                }
                // If the DB caller supplied projected snapshot rows, validate them; they are
                // never an alternative recommendation when an explicit snapshot is empty.
                if (rows.Count != 0)
                {
                    if (rows.Count != ordered.Length) throw new InvalidOperationException("Snapshot/source row count mismatch.");
                    for (int i = 0; i < ordered.Length; i++)
                    {
                        var row = rows.SingleOrDefault(value => N(value, "position_id") == ordered[i].PositionId);
                        var member = ordered[i]; ValidateMusic(row, request.MusicId);
                        if (N(row, "chara_type") != member.CharaType || N(row, "chara_id") != member.CharaId
                            || N(row, "dress_id") != member.DressId || N(row, "dress_color") != member.DressColor
                            || N(row, "second_dress_id") != member.SecondDressId || N(row, "second_dress_color") != member.SecondDressColor)
                            throw new InvalidOperationException("Rows do not match the explicit snapshot.");
                    }
                }
            }
            else throw new InvalidOperationException("Unknown native roster source.");
            if (request.Source != LiveReferenceRosterSource.Story)
                foreach (var row in fixedRows ?? Array.Empty<DataRow>())
                {
                    ValidateMusic(row, request.MusicId);
                    result.Add(new LiveActorSelection(result.Count, N(row, "chara_id"), 0,
                        new[] { N(row, "dress_id1"), N(row, "dress_id2") },
                        new[] { N(row, "dress_color1"), N(row, "dress_color2") }, source: LiveActorSource.Fixed,
                        sourceRowId: N(row, "id"), sourceOrder: N(row, "order")));
                }
            if (result.Count != request.ExpectedMemberCount)
                throw new InvalidOperationException("Expected " + request.ExpectedMemberCount + " native actors; source supplies " + result.Count
                    + ". No padding, recommendation mutation or cast substitution is permitted.");
            return result.AsReadOnly();
        }
        static LiveActorSelection FromRow(DataRow row, int slot, LiveActorSource source, int vocal = 0, int setId = 0)
        {
            int type = N(row, "chara_type"), character = N(row, "chara_id");
            if (type != 1 && type != 2) throw new InvalidOperationException("Invalid native chara_type " + type);
            return new LiveActorSelection(slot, type == 2 ? 1 : character, type == 2 ? character : 0,
                new[] { N(row, "dress_id"), N(row, "second_dress_id") },
                new[] { N(row, "dress_color"), N(row, "second_dress_color") }, vocalCharacterId: vocal,
                source: source, sourcePositionId: N(row, "position_id"),
                sourceRowId: row.Table.Columns.Contains("id") ? N(row, "id") : 0, sourceSetId: setId);
        }
        static void ValidateMusic(DataRow row, int music)
        { if (N(row, "music_id") != music) throw new InvalidOperationException("Native roster music_id mismatch."); }
        static int N(DataRow row, string field) => LiveCharacterExpansion.Number(row, field);
    }
}
