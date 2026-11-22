using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;

public enum LiveReferenceRosterSource
{
    Recommended,
    CustomSnapshot,
    Story,
    FreeChoice
}

public sealed class LiveReferenceRosterSnapshotMember
{
    public int PositionId { get; }
    public int CharaType { get; }
    public int CharaId { get; }
    public int DressId { get; }
    public int DressColor { get; }
    public int SecondDressId { get; }
    public int SecondDressColor { get; }
    public int HeadCharaId { get; }
    public int HeadSubId { get; }
    public int SecondHeadSubId { get; }
    public int VocalCharaId { get; }
    public int ColorSetId { get; }
    public int SecondColorSetId { get; }

    public LiveReferenceRosterSnapshotMember(int positionId, int charaType, int charaId, int dressId,
        int dressColor, int secondDressId, int secondDressColor, int headCharaId, int headSubId,
        int secondHeadSubId = -1, int vocalCharaId = 0, int colorSetId = 0, int secondColorSetId = 0)
    {
        PositionId = positionId;
        CharaType = charaType;
        CharaId = charaId;
        DressId = dressId;
        DressColor = dressColor;
        SecondDressId = secondDressId;
        SecondDressColor = secondDressColor;
        HeadCharaId = headCharaId;
        HeadSubId = headSubId; SecondHeadSubId = secondHeadSubId; VocalCharaId = vocalCharaId;
        ColorSetId = colorSetId; SecondColorSetId = secondColorSetId;
    }
}

public sealed class LiveReferenceRosterRequest
{
    public LiveReferenceRosterSource Source { get; }
    public int MusicId { get; }
    public int ExpectedMemberCount { get; }
    public string SnapshotName { get; }
    public IReadOnlyList<LiveReferenceRosterSnapshotMember> Snapshot { get; }
    public int StorySetId { get; }

    private LiveReferenceRosterRequest(LiveReferenceRosterSource source, int musicId, int memberCount,
        string snapshotName, IEnumerable<LiveReferenceRosterSnapshotMember> snapshot, int storySetId = 0)
    {
        Source = source;
        MusicId = musicId;
        ExpectedMemberCount = memberCount;
        SnapshotName = snapshotName; StorySetId = storySetId;
        Snapshot = Array.AsReadOnly((snapshot ?? Enumerable.Empty<LiveReferenceRosterSnapshotMember>()).ToArray());
    }

    // A master recommendation is not evidence of the cast chosen for an official capture.
    public static LiveReferenceRosterRequest Recommended(int musicId, int memberCount)
        => new LiveReferenceRosterRequest(LiveReferenceRosterSource.Recommended, musicId, memberCount, null, null);

    public static LiveReferenceRosterRequest CustomSnapshot(int musicId, int memberCount, string snapshotName,
        IEnumerable<LiveReferenceRosterSnapshotMember> members)
        => new LiveReferenceRosterRequest(LiveReferenceRosterSource.CustomSnapshot, musicId, memberCount, snapshotName, members);

    public static LiveReferenceRosterRequest Story(int musicId, int memberCount, int setId)
        => new LiveReferenceRosterRequest(LiveReferenceRosterSource.Story, musicId, memberCount, null, null, setId);

    public static LiveReferenceRosterRequest FreeChoice(int musicId, int memberCount, string policy,
        IEnumerable<LiveReferenceRosterSnapshotMember> members)
        => new LiveReferenceRosterRequest(LiveReferenceRosterSource.FreeChoice, musicId, memberCount, policy, members);
}

public sealed class LiveReferenceRosterMember
{
    public int Index { get; }
    public int PositionId => Index + 1;
    public CharaEntry Character { get; }
    public int OriginalDressId { get; }
    public string CostumeId { get; }
    public string HeadCostumeId { get; }
    public string BodyAssetKey { get; }
    public string HeadAssetKey { get; }
    public Gallop.Live.LiveBodyTexturePlan BodyTextures { get; }
    public Gallop.Live.LiveActorPlan ActorPlan { get; }

    internal LiveReferenceRosterMember(int positionId, CharaEntry character, Gallop.Live.LiveActorPlan plan)
    {
        Index = positionId - 1;
        // Display metadata is not actor identity and must not stay aliased to a mutable UI cache.
        Character = new CharaEntry { Id = character.Id, IsMob = character.IsMob,
            Name = string.IsNullOrWhiteSpace(character.Name) ? character.Id.ToString(CultureInfo.InvariantCulture) : character.Name,
            EnName = character.EnName, Icon = character.Icon, ThemeColor = character.ThemeColor };
        ActorPlan = plan;
        var model = plan.Models[0]; OriginalDressId = model.DressId; CostumeId = model.CostumeId;
        HeadCostumeId = model.HeadCostumeId; BodyAssetKey = model.AssetKey(Gallop.Live.LiveModelResourceRole.Body);
        HeadAssetKey = model.AssetKey(Gallop.Live.LiveModelResourceRole.Head);
    }

    internal LiveReferenceRosterMember(int positionId, CharaEntry character, int dressId, string costumeId,
        string headCostumeId, string bodyAssetKey, string headAssetKey, Gallop.Live.LiveBodyTexturePlan bodyTextures = null)
    {
        Index = positionId - 1;
        Character = character;
        OriginalDressId = dressId;
        CostumeId = costumeId;
        HeadCostumeId = headCostumeId;
        BodyAssetKey = bodyAssetKey;
        HeadAssetKey = headAssetKey;
        BodyTextures = bodyTextures;
    }
}

public sealed class LiveReferenceRosterResult
{
    public LiveReferenceRosterRequest Request { get; }
    public bool Success => Errors.Count == 0;
    public IReadOnlyList<LiveReferenceRosterMember> Members { get; }
    public IReadOnlyList<string> Errors { get; }

    internal LiveReferenceRosterResult(LiveReferenceRosterRequest request,
        IEnumerable<LiveReferenceRosterMember> members, List<string> errors)
    {
        Request = request;
        Errors = errors.AsReadOnly();
        Members = Array.AsReadOnly(errors.Count == 0
            ? members.OrderBy(m => m.Index).ToArray()
            : Array.Empty<LiveReferenceRosterMember>());
    }
}

public static class LiveReferenceRoster
{
    // Production generic route: raw source queries + a complete immutable model data source.
    // Fixed members are appended in returned query order, never inserted/sorted by `order`.
    public static LiveReferenceRosterResult BuildNativeRoster(LiveReferenceRosterRequest request,
        IReadOnlyList<DataRow> sourceRows, IReadOnlyList<DataRow> fixedRows, IReadOnlyList<CharaEntry> characters,
        Gallop.Live.LiveModelDataSource data)
    {
        var errors = new List<string>(); var result = new List<LiveReferenceRosterMember>();
        try
        {
            Require(request != null && request.MusicId > 0 && request.ExpectedMemberCount > 0, "An explicit positive native roster request is required.");
            Require(data != null && characters != null && sourceRows != null, "Complete raw native model/source data is required.");
            var selections = Gallop.Live.LiveNativeRosterSelection.Resolve(request, sourceRows, fixedRows);
            foreach (var selected in selections)
            {
                try
                {
                    // Main.Characters/MobCharacters are translated browser caches. Missing a name,
                    // icon or use_live browser row must not delete an authored actor from the cast.
                    // Resolve the immutable raw identity first, then borrow display metadata only.
                    var plan = Gallop.Live.LiveNativeModelResolver.Resolve(selected, data);
                    var matches = characters.Where(character => character != null && character.Id == selected.IdentityId
                        && character.IsMob == selected.IsMob).ToArray();
                    Require(matches.Length <= 1, "Ambiguous display metadata for native character " + selected.IdentityId + ".");
                    var display = matches.Length == 1 ? matches[0] : new CharaEntry {
                        Id = selected.IdentityId, IsMob = selected.IsMob,
                        Name = selected.IdentityId.ToString(CultureInfo.InvariantCulture) };
                    result.Add(new LiveReferenceRosterMember(selected.SourceIndex + 1, display, plan));
                }
                catch (Exception error) when (error is InvalidDataException || error is InvalidOperationException || error is ArgumentException)
                {
                    errors.Add("Native position " + (selected.SourceIndex + 1) + " (" + selected.Source
                        + ", identity " + selected.IdentityId + "): " + error.Message);
                }
            }
        }
        catch (Exception error) when (error is InvalidDataException || error is InvalidOperationException || error is ArgumentException)
        { errors.Add(error.Message); }
        return new LiveReferenceRosterResult(request, result, errors);
    }

    // Pure selection/index validation. Never touches singleton initialization, bundles, FilePath or GameObjects.
    public static LiveReferenceRosterResult BuildRoster(LiveReferenceRosterRequest request,
        IReadOnlyList<DataRow> rows, IReadOnlyList<CharaEntry> characters, IReadOnlyList<DataRow> rawCharaData,
        IReadOnlyDictionary<string, UmaDatabaseEntry> abList)
    {
        var errors = new List<string>();
        var members = new List<LiveReferenceRosterMember>();
        if (request == null) errors.Add("An explicit recommended or custom-snapshot request is required.");
        else
        {
            if (request.MusicId <= 0) errors.Add("MusicId must be positive.");
            if (request.ExpectedMemberCount <= 0) errors.Add("ExpectedMemberCount must come from the live's positive member count.");
        }
        if (rows == null) errors.Add("Raw roster rows are missing.");
        if (characters == null) errors.Add("Main.Characters is missing.");
        if (rawCharaData == null) errors.Add("Raw chara_data rows are missing.");
        if (abList == null) errors.Add("AbList is missing.");
        if (errors.Count != 0) return new LiveReferenceRosterResult(request, members, errors);

        if (rows.Count != request.ExpectedMemberCount)
            errors.Add($"Expected {request.ExpectedMemberCount} members; received {rows.Count}. No roster will be substituted.");
        var snapshot = new Dictionary<int, LiveReferenceRosterSnapshotMember>();
        if (request.Source == LiveReferenceRosterSource.CustomSnapshot)
        {
            if (string.IsNullOrWhiteSpace(request.SnapshotName)) errors.Add("A custom snapshot needs a reference name.");
            if (request.Snapshot.Count != request.ExpectedMemberCount) errors.Add("Custom snapshot member count does not match the live.");
            foreach (var member in request.Snapshot)
            {
                if (member == null) errors.Add("Custom snapshot contains a null member.");
                else if (member.PositionId < 1 || member.PositionId > request.ExpectedMemberCount || snapshot.ContainsKey(member.PositionId))
                    errors.Add($"Custom snapshot has an invalid or duplicate position {member.PositionId}.");
                else snapshot.Add(member.PositionId, member);
            }
        }
        else if (request.Source != LiveReferenceRosterSource.Recommended)
            errors.Add("Unknown roster source.");

        var byId = characters.Where(c => c != null && !c.IsMob).ToLookup(c => c.Id);
        var rawById = new Dictionary<int, List<DataRow>>();
        foreach (var row in rawCharaData)
        {
            try
            {
                int id = Number(row, "id");
                if (!rawById.TryGetValue(id, out var matches)) rawById.Add(id, matches = new List<DataRow>());
                matches.Add(row);
            }
            catch (InvalidDataException e) { errors.Add("chara_data: " + e.Message); }
        }

        var positions = new HashSet<int>();
        for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            string context = $"Roster row {rowIndex + 1}";
            try
            {
                var row = rows[rowIndex];
                int position = Number(row, "position_id");
                context = $"Position {position}";
                Require(position >= 1 && position <= request.ExpectedMemberCount, "position_id is outside the live's member range.");
                Require(positions.Add(position), "duplicate position_id.");
                Require(Number(row, "music_id") == request.MusicId, "music_id does not match the request.");
                int charaType = Number(row, "chara_type");
                int charaId = Number(row, "chara_id");
                int dressId = Number(row, "dress_id");
                int color = Number(row, "dress_color");
                int secondDress = Number(row, "second_dress_id");
                int secondColor = Number(row, "second_dress_color");
                Require(charaType == 1, $"unsupported chara_type {charaType}; only playable characters are resolved.");
                Require(charaId > 0 && dressId > 0, "chara_id and original dress_id must be positive.");
                // Native fixed-member CharaDressIdSet preserves -1 as no second dress
                // (October0x3820F00); accept that sentinel without rewriting the snapshot.
                Require(color >= 0 && (secondDress == 0 || secondDress == -1) && secondColor == 0,
                    "invalid dress_color, populated/invalid second_dress_id or second_dress_color is not supported.");
                Require(Number(row, "resolved_dress_id") == dressId, $"dress_data row for dress {dressId} is missing or mismatched.");

                var matches = byId[charaId].ToArray();
                Require(matches.Length == 1 && !string.IsNullOrWhiteSpace(matches[0].Name),
                    $"Main.Characters has no unique named non-mob character {charaId}.");
                Require(rawById.TryGetValue(charaId, out var charaRows) && charaRows.Count == 1,
                    $"chara_data has no unique row for {charaId}.");
                var chara = charaRows[0];
                int headSubId = Number(row, "head_sub_id");
                if (request.Source == LiveReferenceRosterSource.CustomSnapshot)
                {
                    Require(snapshot.TryGetValue(position, out var selected), "custom snapshot has no member at this position.");
                    Require(selected.CharaType == charaType && selected.CharaId == charaId && selected.DressId == dressId
                        && selected.DressColor == color && selected.SecondDressId == secondDress && selected.SecondDressColor == secondColor,
                        "raw rows do not match the custom snapshot; recommendations cannot stand in for it.");
                    Require(selected.HeadCharaId == charaId, "cross-character head overrides are not supported.");
                    headSubId = selected.HeadSubId;
                }
                Require(headSubId >= 0, "unresolved alternate head_sub_id.");

                int bodyType = Number(row, "body_type");
                int bodySub = Number(row, "body_type_sub");
                int dressChara = Number(row, "dress_chara_id");
                int setting = Number(row, "body_setting");
                Require(bodyType > 0 && bodySub >= 0 && dressChara >= 0, "invalid dress body identifiers.");
                Require(setting >= 0 && setting <= 3,
                    $"unsupported body_setting {setting}; area/personal variants need an explicit resolver.");
                Require(setting == 2 || color == 0,
                    "dress_color is not a supported texture index for this body_setting.");
                Require(Number(row, "dress_tail_model_id") == -1 && Number(row, "dress_tail_model_sub_id") == 0,
                    "dress-specific tail overrides are not supported by this resolver.");

                // dump_oct IsExclusive RVA 0x374CF50: BodyType >= 100 && CharaId >= 1.
                bool exclusive = bodyType >= 100 && dressChara >= 1;
                string costume, bodyKey, shortCostume;
                int bust = Number(chara, "bust");
                Require(bust >= 0, "invalid chara_data.bust.");
                if (exclusive)
                {
                    Require(dressChara == charaId, "exclusive dress belongs to a different character.");
                    costume = Digits(bodySub, "D2");
                    Require(costume.Length < 4, "exclusive body subtype cannot be represented by Builder's costume format.");
                    shortCostume = $"{Digits(charaId)}_{costume}";
                    bodyKey = UmaDatabaseController.BodyPath + $"bdy{shortCostume}/pfb_bdy{shortCostume}";
                }
                else
                {
                    Require(bodyType < 100 && dressChara == 0, "personal common-body or unowned special-body mapping is unresolved.");
                    int useGender = Number(row, "use_gender");
                    int bodyShape = Number(row, "body_shape");
                    int sex = Number(chara, "sex");
                    int height = Number(chara, "height");
                    int shape = Number(chara, "shape");
                    Require(useGender >= 0 && (bodyShape == 0 || bodyShape == 1), "unsupported gender/body_shape metadata.");
                    Require(height >= 0 && shape >= 0, "invalid character height/shape.");
                    Require(useGender == 0 || sex == 1 || sex == 2, "unresolved gender for a gendered body.");
                    // DressData.GetBodyPartsID RVA 0x374CEE0: use_gender + body_shape, NOT body_setting/dress_color.
                    int parts = useGender != 0 ? sex : 0;
                    if (bodyShape == 1) parts += 3;
                    shortCostume = $"{Digits(bodyType, "D4")}_{Digits(bodySub, "D2")}";
                    costume = $"{shortCostume}_{Digits(parts, "D2")}";
                    bodyKey = UmaDatabaseController.BodyPath
                        + $"bdy{shortCostume}/pfb_bdy{costume}_{Digits(height)}_{Digits(shape)}_{Digits(bust)}";
                }
                string headCostume = Digits(headSubId, "D2");
                string headStem = $"chr{Digits(charaId)}_{headCostume}";
                string headKey = UmaDatabaseController.HeadPath + $"{headStem}/pfb_{headStem}";
                RequireAsset(abList, bodyKey);
                RequireAsset(abList, headKey); // Never use Builder's silent chr*_00 fallback.
                RequireAsset(abList, UmaDatabaseController.HeadPath + $"{headStem}/clothes/pfb_{headStem}_cloth00");

                // LoadNormalUma indexes these cloth assets directly once its body-cloth branch is entered.
                string clothPrefix = UmaDatabaseController.BodyPath + $"bdy{shortCostume}/clothes/pfb_bdy{shortCostume}";
                if (exclusive || abList.ContainsKey(clothPrefix + "_cloth00"))
                {
                    RequireAsset(abList, clothPrefix + "_cloth00");
                    RequireAsset(abList, clothPrefix + (exclusive ? "_bust_cloth00" : $"_bust{Digits(bust)}_cloth00"));
                }
                Gallop.Live.LiveBodyTexturePlan textures = null;
                if (setting == 2)
                {
                    Require(!exclusive, "Exclusive BaseColor model is unresolved.");
                    try
                    {
                        textures = Gallop.Live.LiveBodyTexturePlan.ResolveBaseColor(bodyType, bodySub,
                            Number(chara, "skin"), bust, color, Number(row, "color_num"),
                            key => abList.TryGetValue(key, out var entry) && entry != null && entry.Name == key
                                && entry.Type == UmaFileType._3d_cutt);
                    }
                    catch (InvalidOperationException e) { throw new InvalidDataException(e.Message, e); }
                    Require(Number(chara, "personal_dress") == 0, "Personal common BaseColor body is unresolved.");
                }
                members.Add(new LiveReferenceRosterMember(position, matches[0], dressId, costume, headCostume, bodyKey, headKey, textures));
            }
            catch (InvalidDataException e) { errors.Add(context + ": " + e.Message); }
        }
        return new LiveReferenceRosterResult(request, members, errors);
    }

    static int Number(DataRow row, string column)
    {
        if (row == null || row.RowState == DataRowState.Deleted || !row.Table.Columns.Contains(column)
            || row.IsNull(column) || !int.TryParse(Convert.ToString(row[column], CultureInfo.InvariantCulture),
                NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            throw new InvalidDataException($"Missing or invalid integer '{column}'.");
        return value;
    }

    static string Digits(int value, string format = "D") => value.ToString(format, CultureInfo.InvariantCulture);

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }

    static void RequireAsset(IReadOnlyDictionary<string, UmaDatabaseEntry> assets, string key)
    {
        Require(assets.TryGetValue(key, out var asset) && asset != null && string.Equals(asset.Name, key, StringComparison.Ordinal)
            && asset.Type == UmaFileType._3d_cutt, "Missing exact AbList asset: " + key);
    }
}
