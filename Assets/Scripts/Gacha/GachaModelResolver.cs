using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

public sealed class GachaModelSelection
{
    public CharaEntry Character { get; }
    public int DressId { get; }
    // Replay templates may resolve to another dress row; retain the authored identity for diagnostics.
    public int AuthoredDressId { get; }
    public int AuthoredDressCharaId { get; }
    public string CostumeId { get; }
    public string HeadCostumeId { get; }
    public bool HasTail { get; }
    public IReadOnlyList<UmaDatabaseEntry> RequiredAssets { get; }

    internal GachaModelSelection(CharaEntry character, int dress, string costume, string head,
        bool hasTail, IEnumerable<UmaDatabaseEntry> assets, int authoredDressId, int authoredDressCharaId)
    {
        Character = character;
        DressId = dress;
        AuthoredDressId = authoredDressId;
        AuthoredDressCharaId = authoredDressCharaId;
        CostumeId = costume;
        HeadCostumeId = head;
        HasTail = hasTail;
        RequiredAssets = Array.AsReadOnly(assets.Distinct().ToArray());
    }
}

// A cut-in is not a live recommendation roster. Keep NPC/no-tail validation here;
// the independently verified LiveReferenceRoster remains strict about its own contract.
public static class GachaModelResolver
{
    // dress_data model fields consumed by the native cut-in model construction. IDs identify rows,
    // not body subtypes; the owner is deliberately excluded ONLY from replay template equivalence.
    private static readonly string[] SpecialBodyModelFields =
    {
        "body_type", "body_type_sub", "head_sub_id", "tail_model_id", "tail_model_sub_id",
        "body_setting", "body_shape", "use_gender"
    };

    // Replay-only adapter. Ordinary/catalog callers must keep using the strict Resolve entry point.
    // October native ctor 0x32C138A/0x32C13A0/0x32C14B3: BodyType >= 100 uses
    // the target character and authored BodyTypeSub, regardless of the template dress's owner.
    // Project to an exact target-owned row so the existing loader's ownership guard remains intact.
    public static GachaModelSelection ResolveAuthored(int charaId, DataRow authoredDress,
        int requestedHeadSubId, bool useDressHead, IReadOnlyList<DataRow> dressRows,
        IReadOnlyList<CharaEntry> characters, IReadOnlyList<DataRow> charaRows,
        IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
    {
        if (authoredDress == null) throw new ArgumentNullException(nameof(authoredDress));
        if (dressRows == null) throw new ArgumentNullException(nameof(dressRows));
        if (characters == null) throw new ArgumentNullException(nameof(characters));
        if (charaRows == null) throw new ArgumentNullException(nameof(charaRows));
        if (assets == null) throw new ArgumentNullException(nameof(assets));
        if (requestedHeadSubId < 0) throw new NotSupportedException("Unresolved cut-in head subtype.");

        // October native 0x32B5E6A: a nonzero explicit head wins. Only zero plus this flag
        // reads the authored dress's head; body_type_sub remains independent of either head ID.
        int headSubId = requestedHeadSubId == 0 && useDressHead
            ? Number(authoredDress, "head_sub_id") : requestedHeadSubId;
        if (headSubId < 0) throw new NotSupportedException("Unresolved cut-in head subtype.");
        int authoredDressId = Number(authoredDress, "id");
        int authoredOwner = Number(authoredDress, "chara_id");
        var dress = authoredDress;
        if (Number(authoredDress, "body_type") >= 100 && authoredOwner != charaId)
        {
            var modelValues = SpecialBodyModelFields.Select(field => Number(authoredDress, field)).ToArray();
            var equivalents = dressRows.Where(row => Number(row, "chara_id") == charaId
                && SpecialBodyModelFields.Select((field, index) => Number(row, field) == modelValues[index]).All(equal => equal))
                .ToArray();
            if (equivalents.Length != 1)
            {
                string metadata = string.Join(", ", SpecialBodyModelFields.Select((field, index) => field + "=" + modelValues[index]));
                string reason = equivalents.Length == 0 ? "Missing" : "Ambiguous";
                string matches = string.Join(", ", equivalents.Select(row => Number(row, "id")).OrderBy(id => id));
                throw new InvalidOperationException(reason + " exact target-owned cut-in dress equivalent for authored dress "
                    + authoredDressId + " (owner " + authoredOwner + "), target character " + charaId
                    + "; " + metadata + "; matching dress IDs: [" + matches + "].");
            }
            dress = equivalents[0];
        }
        var resolved = Resolve(charaId, dress, headSubId, characters, charaRows, assets);
        if (ReferenceEquals(dress, authoredDress)) return resolved;
        return new GachaModelSelection(resolved.Character, resolved.DressId, resolved.CostumeId,
            resolved.HeadCostumeId, resolved.HasTail, resolved.RequiredAssets, authoredDressId, authoredOwner);
    }

    public static GachaModelSelection Resolve(int charaId, DataRow dress, int headSubId,
        IReadOnlyList<CharaEntry> characters, IReadOnlyList<DataRow> charaRows,
        IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
    {
        var character = characters.SingleOrDefault(c => c.Id == charaId && !c.IsMob);
        var chara = charaRows.SingleOrDefault(r => Number(r, "id") == charaId);
        if (character == null || chara == null) throw new InvalidOperationException("Missing cut-in character " + charaId);
        if (headSubId < 0) throw new NotSupportedException("Unresolved cut-in head subtype.");
        int dressId = Number(dress, "id"), bodyType = Number(dress, "body_type"), bodySub = Number(dress, "body_type_sub");
        int dressChara = Number(dress, "chara_id"), setting = Number(dress, "body_setting");
        if (bodyType <= 0 || bodySub < 0 || (setting != 0 && setting != 1 && setting != 3))
            throw new NotSupportedException("Unsupported cut-in dress body metadata: " + dressId);
        // ModelHelpers.GetTailModelIds0x4C019C0: a negative sub-ID means BOTH IDs are absent.
        int tailSub = Number(dress, "tail_model_sub_id"), tail = Number(dress, "tail_model_id");
        bool hasTail = tailSub >= 0;
        if (hasTail && (tail != -1 || tailSub != 0))
            throw new NotSupportedException("Unresolved dress-specific tail override: " + dressId);
        int bust = Number(chara, "bust");
        string shortCostume, costume;
        bool exclusive = bodyType >= 100 && dressChara >= 1;
        if (exclusive)
        {
            if (dressChara != charaId) throw new InvalidOperationException("Exclusive dress belongs to another character.");
            costume = Digits(bodySub, "D2");
            shortCostume = charaId + "_" + costume;
        }
        else
        {
            if (bodyType >= 100 || dressChara != 0) throw new NotSupportedException("Unresolved personal common body.");
            int parts = Number(dress, "use_gender") != 0 ? Number(chara, "sex") : 0;
            if (Number(dress, "body_shape") == 1) parts += 3;
            shortCostume = Digits(bodyType, "D4") + "_" + Digits(bodySub, "D2");
            costume = shortCostume + "_" + Digits(parts, "D2");
        }
        string bodyStem = "bdy" + shortCostume;
        string body = UmaDatabaseController.BodyPath + bodyStem + "/pfb_bdy" + (exclusive ? shortCostume
            : costume + "_" + Number(chara, "height") + "_" + Number(chara, "shape") + "_" + bust);
        string headCostume = Digits(headSubId, "D2"), headStem = "chr" + charaId + "_" + headCostume;
        var roots = new List<UmaDatabaseEntry>();
        Require(assets, roots, body);
        Require(assets, roots, UmaDatabaseController.HeadPath + headStem + "/pfb_" + headStem);
        Require(assets, roots, UmaDatabaseController.HeadPath + headStem + "/clothes/pfb_" + headStem + "_cloth00");
        string cloth = UmaDatabaseController.BodyPath + bodyStem + "/clothes/pfb_" + bodyStem;
        if (exclusive || assets.ContainsKey(cloth + "_cloth00"))
        {
            Require(assets, roots, cloth + "_cloth00");
            Require(assets, roots, cloth + (exclusive ? "_bust_cloth00" : "_bust" + bust + "_cloth00"));
        }
        var errors = new List<string>();
        var closure = GachaReplayCatalog.GetDependencies(roots, assets, errors);
        if (errors.Count > 0) throw new InvalidOperationException(string.Join("\n", errors));
        return new GachaModelSelection(character, dressId, costume, headCostume, hasTail, closure, dressId, dressChara);
    }

    public static GachaModelSelection Backdrop(UmaViewerMain main, UmaDatabaseController database)
    {
        // GachaMainViewController.MakeMob0x3215A60: mob8019, dress1; horseIndex is separate.
        const int mobId = 8019;
        var character = main.MobCharacters.SingleOrDefault(c => c.Id == mobId);
        var row = database.MobCharaData.SingleOrDefault(r => Number(r, "mob_id") == mobId);
        var dress = database.DressData.SingleOrDefault(r => Number(r, "id") == 1);
        if (character == null || row == null || dress == null) throw new InvalidOperationException("Missing native gacha backdrop mob metadata.");
        string shortCostume = Digits(Number(dress, "body_type"), "D4") + "_" + Digits(Number(dress, "body_type_sub"), "D2");
        int parts = Number(dress, "use_gender") != 0 ? Number(row, "sex") : 0;
        if (Number(dress, "body_shape") == 1) parts += 3;
        string costume = shortCostume + "_" + Digits(parts, "D2");
        // Same mob geometry IDs as LoadMobUma; actual style/color comes from mob_data8019.
        string body = UmaDatabaseController.BodyPath + "bdy" + shortCostume + "/pfb_bdy" + costume + "_1_0_" + Number(row, "chara_bust_size");
        string head = UmaDatabaseController.HeadPath + "chr0001_00/pfb_chr0001_00_";
        var roots = new List<UmaDatabaseEntry>();
        Require(main.AbList, roots, body);
        Require(main.AbList, roots, head + "face" + Digits(Number(row, "chara_face_model"), "D3"));
        Require(main.AbList, roots, head + "hair" + Digits(Number(row, "chara_hair_model"), "D3"));
        var errors = new List<string>();
        var closure = GachaReplayCatalog.GetDependencies(roots, main.AbList, errors);
        if (errors.Count > 0) throw new InvalidOperationException(string.Join("\n", errors));
        return new GachaModelSelection(character, 1, costume, "00", true, closure, 1, Number(dress, "chara_id"));
    }

    private static int Number(DataRow row, string field)
    {
        if (row == null || !row.Table.Columns.Contains(field) || row.IsNull(field))
            throw new InvalidOperationException("Missing cut-in model field: " + field);
        return Convert.ToInt32(row[field], CultureInfo.InvariantCulture);
    }
    private static string Digits(int value, string format) => value.ToString(format, CultureInfo.InvariantCulture);
    private static void Require(IReadOnlyDictionary<string, UmaDatabaseEntry> assets, ICollection<UmaDatabaseEntry> roots, string name)
    {
        if (!assets.TryGetValue(name, out var entry) || entry == null || entry.Name != name)
            throw new InvalidOperationException("Missing exact cut-in model asset: " + name);
        roots.Add(entry);
    }
}
