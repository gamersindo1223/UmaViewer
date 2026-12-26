using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;

public sealed class GachaReplayEntry
{
    public int CardId { get; }
    public int CharaId { get; }
    public int Rarity { get; }
    public int DressId { get; }
    public CharaEntry Character { get; }
    public string CostumeId { get; }
    public string HeadCostumeId { get; }
    public string DisplayName { get; }
    // master.mdb text_data(category=5, index=card_data.id); optional, not the character's name.
    public string TitleName { get; }
    public UmaDatabaseEntry RevealTimeline { get; }
    public UmaDatabaseEntry TimelineEntry => RevealTimeline;
    public UmaDatabaseEntry CommonRevealTimeline { get; }
    public UmaDatabaseEntry ThumbnailEntry { get; }
    // Includes the roots and the transitive metadata prerequisites, distinct by exact asset name.
    public IReadOnlyList<UmaDatabaseEntry> RequiredAssets { get; }
    public IReadOnlyList<string> AvailabilityErrors { get; }
    public bool IsAvailable => AvailabilityErrors.Count == 0;
    // Only populated for a fully resolved card. Missing metadata cannot be repaired by downloading files.
    public IReadOnlyList<UmaDatabaseEntry> MissingAssets { get; internal set; } = Array.Empty<UmaDatabaseEntry>();
    public bool CanDownload
    {
        get
        {
#if UNITY_EDITOR
            if (Config.LocalRehearsal) return false;
#endif
            // UmaViewerDownload's configured resource endpoints serve JP manifests only.
            var config = Config.Instance;
            return MissingAssets.Count > 0 && config != null && config.Region == Region.Jp
                && config.DownloadMissingResources && !string.IsNullOrWhiteSpace(config.MainPath);
        }
    }

    internal GachaReplayEntry(int cardId, int charaId, int rarity, int dressId, CharaEntry character,
        LiveReferenceRosterMember model, string displayName, UmaDatabaseEntry reveal,
        UmaDatabaseEntry common, UmaDatabaseEntry thumbnail, IEnumerable<UmaDatabaseEntry> required,
        IEnumerable<string> errors, string titleName = null)
    {
        CardId = cardId;
        CharaId = charaId;
        Rarity = rarity;
        DressId = dressId;
        Character = character;
        CostumeId = model?.CostumeId;
        HeadCostumeId = model?.HeadCostumeId;
        DisplayName = displayName;
        TitleName = titleName;
        RevealTimeline = reveal;
        CommonRevealTimeline = common;
        ThumbnailEntry = thumbnail;
        RequiredAssets = Array.AsReadOnly(required.ToArray());
        AvailabilityErrors = Array.AsReadOnly(errors.Distinct(StringComparer.Ordinal)
            .OrderBy(e => e, StringComparer.Ordinal).ToArray());
    }
}

/// <summary>Editable UI state, deliberately independent of the immutable request currently playing.</summary>
public sealed class GachaReplayLineup
{
    public const int SlotCount = 10; // Viewer-supported explicit ten-result mode, not a content roster.
    readonly GachaReplayEntry[] slots = new GachaReplayEntry[SlotCount];
    public IReadOnlyList<GachaReplayEntry> Slots { get; }
    public int FilledCount => slots.Count(e => e != null);
    public bool IsReady => slots.All(e => e != null && e.IsAvailable);

    public GachaReplayLineup() { Slots = Array.AsReadOnly(slots); }
    public void SetSlot(int index, GachaReplayEntry entry)
    {
        if (index < 0 || index >= SlotCount) throw new ArgumentOutOfRangeException(nameof(index));
        slots[index] = entry;
    }
    public void FillSelected(GachaReplayEntry entry)
    {
        if (entry == null) throw new ArgumentNullException(nameof(entry));
        for (int i = 0; i < slots.Length; i++) slots[i] = entry;
    }
    public void Rebind(IEnumerable<GachaReplayEntry> catalog)
    {
        if (catalog == null) throw new ArgumentNullException(nameof(catalog));
        var byCard = catalog.GroupBy(e => e.CardId).ToDictionary(g => g.Key, g => g.Count() == 1 ? g.First() : null);
        for (int i = 0; i < slots.Length; i++)
            if (slots[i] != null) slots[i] = byCard.TryGetValue(slots[i].CardId, out var current) ? current : null;
    }
    public GachaPreviewRequest CreateRequest(bool includeIntroduction = true)
    {
        if (!IsReady) throw new InvalidOperationException("All ten slots must contain locally available cards.");
        return GachaPreviewRequest.Ten(slots.ToArray(), includeIntroduction);
    }
}

public static class GachaReplayCatalog
{
    // Keep every card (including cards that share dress/costume IDs), ordered by authored identity.
    public static IReadOnlyList<IGrouping<int, GachaReplayEntry>> GroupByCharacter(IEnumerable<GachaReplayEntry> entries)
    {
        if (entries == null) throw new ArgumentNullException(nameof(entries));
        return Array.AsReadOnly(entries.OrderBy(e => e.CardId).GroupBy(e => e.CharaId).OrderBy(g => g.Key).ToArray());
    }
    // Native stringliterals.json: Cutt/CutIn/Skill/{0}, gac_chr_get_R_SR_001/gac_chr_get_R_SR_001,
    // gac_chr_get_SSR1_001/gac_chr_get_SSR1_001. AbList stores the canonical lowercase keys.
    public const string CommonRevealTimelineKey = "cutt/cutin/skill/gac_chr_get_r_sr_001/gac_chr_get_r_sr_001";
    public const string SSRCommonRevealTimelineKey = "cutt/cutin/skill/gac_chr_get_ssr1_001/gac_chr_get_ssr1_001";

    // Pure catalog/index construction: never loads bundles, initializes singletons, or accesses FilePath
    // (that getter may download). The caller supplies the local-file probe; Path uses the existing Config.
    public static IReadOnlyList<GachaReplayEntry> Build(IReadOnlyList<DataRow> rows,
        IReadOnlyList<CharaEntry> characters, IReadOnlyList<DataRow> rawCharaData,
        IReadOnlyDictionary<string, UmaDatabaseEntry> abList, Func<string, bool> fileExists)
    {
        if (rows == null) throw new ArgumentNullException(nameof(rows));
        if (characters == null) throw new ArgumentNullException(nameof(characters));
        if (rawCharaData == null) throw new ArgumentNullException(nameof(rawCharaData));
        if (abList == null) throw new ArgumentNullException(nameof(abList));
        if (fileExists == null) throw new ArgumentNullException(nameof(fileExists));

        var duplicateIds = new HashSet<int>(rows.Select(r => Number(r, "card_id", new List<string>()))
            .GroupBy(id => id).Where(g => g.Count() > 1).Select(g => g.Key));
        var localFiles = new Dictionary<string, bool>(StringComparer.Ordinal);
        var entries = new List<GachaReplayEntry>();
        foreach (var row in rows)
        {
            var errors = new List<string>();
            int cardId = Number(row, "card_id", errors);
            int charaId = Number(row, "chara_id", errors);
            int rarity = Number(row, "default_rarity", errors);
            int dressId = Number(row, "dress_id", errors);
            if (cardId <= 0 || charaId <= 0 || dressId <= 0)
                errors.Add("card_data.id, card_data.chara_id and card_rarity_data.race_dress_id must be positive.");
            if (duplicateIds.Contains(cardId)) errors.Add($"Ambiguous master rows for card {cardId}; no row is preferred.");
            if (Number(row, "card_rarity_id", errors) <= 0 || Number(row, "resolved_rarity", errors) != rarity)
                errors.Add("Missing or mismatched card_rarity_data for card_data.default_rarity.");
            string name = Text(row, "card_name");
            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add($"Missing text_data category 4 card name for {cardId}.");
                name = "Card " + cardId.ToString(CultureInfo.InvariantCulture); // Diagnostic identity, not a substitute name.
            }

            var matches = characters.Where(c => c != null && !c.IsMob && c.Id == charaId).ToArray();
            var character = matches.Length == 1 ? matches[0] : null;
            if (character == null) errors.Add($"No unique playable CharaEntry for card_data.chara_id {charaId}.");

            LiveReferenceRosterMember model = null;
            var modelIndex = new RecordingAssetIndex(abList);
            if (row != null && row.RowState != DataRowState.Deleted && cardId > 0 && charaId > 0 && dressId > 0)
            {
                // Reuse the existing native dress/head mapping and its strict unsupported-variant checks.
                // MusicId is only an adapter identity here, NOT an authored song or a live recommendation.
                int headSubId = Number(row, "head_sub_id", errors);
                var request = LiveReferenceRosterRequest.CustomSnapshot(cardId, 1, "Gacha card " + cardId, new[]
                {
                    new LiveReferenceRosterSnapshotMember(1, 1, charaId, dressId, 0, 0, 0, charaId, headSubId)
                });
                var adapted = row.Table.Clone().NewRow();
                adapted.ItemArray = row.ItemArray;
                SetAdapterNumber(adapted, "music_id", cardId);
                SetAdapterNumber(adapted, "position_id", 1);
                SetAdapterNumber(adapted, "chara_type", 1);
                SetAdapterNumber(adapted, "dress_color", 0);
                SetAdapterNumber(adapted, "second_dress_id", 0);
                SetAdapterNumber(adapted, "second_dress_color", 0);
                var resolved = LiveReferenceRoster.BuildRoster(request, new[] { adapted }, characters, rawCharaData, modelIndex);
                errors.AddRange(resolved.Errors);
                if (resolved.Success) model = resolved.Members[0];
            }

            UmaDatabaseEntry reveal = null, common = null;
            if (rarity == 1 || rarity == 2)
                reveal = common = ResolveTimeline(CommonRevealTimelineKey, abList, errors);
            else if (rarity == 3)
            {
                // GetSSRareSkillCutInName RVA 0x52BF150: crd{0:D6}_{1:D3}/crd{2:D6}_{3:D3}.
                // Summon final reveal uses the CARD ID and subid 1, never chara_id or an arbitrary skill timeline.
                if (cardId > 0)
                {
                    string stem = string.Format(CultureInfo.InvariantCulture, "crd{0:D6}_{1:D3}", cardId, 1);
                    reveal = ResolveTimeline("cutt/cutin/skill/" + stem + "/" + stem, abList, errors);
                }
                common = ResolveTimeline(SSRCommonRevealTimelineKey, abList, errors);
            }
            else errors.Add($"Unsupported character summon default_rarity {rarity}; no timeline is substituted.");

            var roots = modelIndex.Recorded.Concat(new[] { reveal, common }.Where(e => e != null));
            var required = GetDependencies(roots, abList, errors);
            var missing = new List<UmaDatabaseEntry>();
            foreach (var asset in required)
            {
                if (IsLocal(asset, fileExists, localFiles, out string error)) continue;
                if (error != null) errors.Add(error);
                else missing.Add(asset);
            }

            // Same exact character-icon lookup as UmaViewerMain. Thumbnail absence never blocks a replay.
            string iconKey = string.Format(CultureInfo.InvariantCulture, "chara/chr{0:D4}/chr_icon_{0:D4}", charaId);
            UmaDatabaseEntry thumbnail = null;
            if (abList.TryGetValue(iconKey, out var icon) && icon != null && icon.Name == iconKey && icon.Type == UmaFileType.chara)
            {
                var iconErrors = new List<string>();
                var iconAssets = GetDependencies(new[] { icon }, abList, iconErrors);
                if (iconErrors.Count == 0 && iconAssets.All(e => IsLocal(e, fileExists, localFiles, out _))) thumbnail = icon;
            }
            if (errors.Count != 0) missing.Clear(); // Report the blocking error, not a misleading download offer.
            errors.AddRange(missing.Select(e => "Required local asset is absent: " + e.Name));
            entries.Add(new GachaReplayEntry(cardId, charaId, rarity, dressId, character, model, name,
                reveal, common, thumbnail, required, errors, Text(row, "title_name")) { MissingAssets = missing.AsReadOnly() });
        }
        return Array.AsReadOnly(entries.OrderBy(e => e.CardId).ThenBy(e => e.CharaId).ThenBy(e => e.Rarity)
            .ThenBy(e => e.DressId).ThenBy(e => e.DisplayName, StringComparer.Ordinal)
            .ThenBy(e => string.Join("\n", e.AvailabilityErrors), StringComparer.Ordinal).ToArray());
    }

    // Read meta's semicolon-delimited prerequisites (UmaAssetManager.SearchAB), without its recursion/cache
    // side effects. Includes roots; sorted, distinct, cycle-safe, and reports missing transitive index entries.
    public static IReadOnlyList<UmaDatabaseEntry> GetDependencies(IEnumerable<UmaDatabaseEntry> roots,
        IReadOnlyDictionary<string, UmaDatabaseEntry> abList, ICollection<string> errors)
    {
        if (roots == null) throw new ArgumentNullException(nameof(roots));
        if (abList == null) throw new ArgumentNullException(nameof(abList));
        if (errors == null) throw new ArgumentNullException(nameof(errors));
        var pending = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var root in roots)
        {
            if (root == null || string.IsNullOrWhiteSpace(root.Name)) errors.Add("Missing asset dependency root.");
            else pending.Add(root.Name);
        }
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<UmaDatabaseEntry>();
        while (pending.Count > 0)
        {
            string key = pending.Min;
            pending.Remove(key);
            if (!visited.Add(key)) continue;
            if (!abList.TryGetValue(key, out var entry) || entry == null || !string.Equals(entry.Name, key, StringComparison.Ordinal))
            {
                errors.Add("Missing exact AbList dependency: " + key);
                continue;
            }
            result.Add(entry);
            foreach (string prerequisite in (entry.Prerequisites ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                if (!visited.Contains(prerequisite)) pending.Add(prerequisite);
        }
        return Array.AsReadOnly(result.OrderBy(e => e.Name, StringComparer.Ordinal).ToArray());
    }

    static UmaDatabaseEntry ResolveTimeline(string key, IReadOnlyDictionary<string, UmaDatabaseEntry> assets, List<string> errors)
    {
        if (assets.TryGetValue(key, out var entry) && entry != null && entry.Name == key && entry.Type == UmaFileType._3d_cutt)
            return entry;
        errors.Add("Missing exact authored reveal timeline: " + key);
        return null;
    }

    static bool IsLocal(UmaDatabaseEntry entry, Func<string, bool> fileExists, Dictionary<string, bool> cache, out string error)
    {
        error = null;
        if (string.IsNullOrEmpty(entry.Url) || entry.Url.Length < 2) error = "Missing asset content hash: " + entry.Name;
        else if (string.IsNullOrWhiteSpace(Config.Instance?.MainPath)) error = "Asset cache path is not configured: " + entry.Name;
        if (error != null) return false;
        try
        {
            // Path resolves installed dat first, then viewer cache. FilePath may download synchronously.
            string path = entry.Path;
            if (!cache.TryGetValue(path, out bool exists)) cache.Add(path, exists = fileExists(path));
            return exists;
        }
        catch (Exception e) when (e is IOException || e is InvalidDataException || e is UnauthorizedAccessException || e is ArgumentException)
        {
            error = "Cannot inspect local asset " + entry.Name + " (" + e.GetType().Name + ")";
            return false;
        }
    }

    static int Number(DataRow row, string column, List<string> errors)
    {
        if (row != null && row.RowState != DataRowState.Deleted && row.Table.Columns.Contains(column)
            && !row.IsNull(column) && int.TryParse(Convert.ToString(row[column], CultureInfo.InvariantCulture),
                NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)) return value;
        errors.Add("Missing or invalid integer '" + column + "'.");
        return 0;
    }

    static string Text(DataRow row, string column)
        => row != null && row.RowState != DataRowState.Deleted && row.Table.Columns.Contains(column) && !row.IsNull(column)
            ? Convert.ToString(row[column], CultureInfo.InvariantCulture) : null;

    static void SetAdapterNumber(DataRow row, string column, int value)
    {
        if (!row.Table.Columns.Contains(column)) row.Table.Columns.Add(column, typeof(int));
        row[column] = value;
    }

    // Capture exactly the model/cloth roots that the shared resolver validates, instead of duplicating its
    // body, bust and head path rules. The original index and CachedPrerequisites are never mutated.
    sealed class RecordingAssetIndex : IReadOnlyDictionary<string, UmaDatabaseEntry>
    {
        readonly IReadOnlyDictionary<string, UmaDatabaseEntry> source;
        public readonly List<UmaDatabaseEntry> Recorded = new List<UmaDatabaseEntry>();
        public RecordingAssetIndex(IReadOnlyDictionary<string, UmaDatabaseEntry> source) { this.source = source; }
        public int Count => source.Count;
        public IEnumerable<string> Keys => source.Keys;
        public IEnumerable<UmaDatabaseEntry> Values => source.Values;
        public UmaDatabaseEntry this[string key] => source[key];
        public bool ContainsKey(string key) => source.ContainsKey(key);
        public bool TryGetValue(string key, out UmaDatabaseEntry value)
        {
            bool found = source.TryGetValue(key, out value);
            if (found && value != null) Recorded.Add(value);
            return found;
        }
        public IEnumerator<KeyValuePair<string, UmaDatabaseEntry>> GetEnumerator() => source.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
