using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Gallop.Live
{
    // A row is copied at the request boundary, including fields not interpreted by this module.
    // Neither a DataRow nor a UI selector can mutate an in-flight actor/model plan.
    public sealed class LiveModelRow
    {
        readonly IReadOnlyDictionary<string, object> values;
        public string Table { get; }
        public IReadOnlyDictionary<string, object> Values => values;
        public LiveModelRow(DataRow row, string table)
        {
            if (row == null || row.RowState == DataRowState.Deleted) throw new ArgumentNullException(nameof(row));
            Table = table;
            var copy = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (DataColumn column in row.Table.Columns)
            {
                object value = row[column];
                if (value is byte[] bytes) value = Array.AsReadOnly((byte[])bytes.Clone());
                copy.Add(column.ColumnName, value == DBNull.Value ? null : value);
            }
            values = new ReadOnlyDictionary<string, object>(copy);
        }
        public bool Has(string name) => values.TryGetValue(name, out var value) && value != null;
        public int Int(string name)
        {
            if (!values.TryGetValue(name, out var value) || value == null ||
                !int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int result))
                throw new InvalidOperationException("Missing or invalid " + Table + "." + name + ".");
            return result;
        }
        public string Text(string name)
        {
            if (!values.TryGetValue(name, out var value) || value == null)
                throw new InvalidOperationException("Missing " + Table + "." + name + ".");
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }
        // Compatibility boundary for existing face/physics consumers. Always a fresh detached copy.
        public DataRow ToDataRow()
        {
            var table = new DataTable(Table);
            foreach (var pair in values) table.Columns.Add(pair.Key, pair.Value?.GetType() ?? typeof(object));
            return table.Rows.Add(values.Values.Select(value => value ?? DBNull.Value).ToArray());
        }
    }

    public sealed class LiveModelDataSource
    {
        readonly Dictionary<int, LiveModelRow> dresses, characters, mobs, palettes, mobHair, mobDress;
        readonly IReadOnlyList<LiveModelRow> paletteOrder, defaults;
        readonly Dictionary<string, string> prerequisites;
        readonly HashSet<string> validBundleKeys;
        readonly HashSet<string> shaderBundleKeys;
        readonly LiveResourceIndex assets;
        public IReadOnlyList<LiveModelRow> Dresses { get; }
        public IReadOnlyList<LiveModelRow> Characters { get; }
        public IReadOnlyList<LiveModelRow> Mobs { get; }

        // Callers must pass RAW tables, not translated/UI-filtered caches. The palette query's
        // first-row fallback preserves supplied native SELECT order (GetWithDressId0x37548D0).
        public LiveModelDataSource(IEnumerable<DataRow> dressRows, IEnumerable<DataRow> characterRows,
            IReadOnlyDictionary<string, UmaDatabaseEntry> assetIndex, IEnumerable<DataRow> mobRows = null,
            IEnumerable<DataRow> colorSets = null, IEnumerable<DataRow> defaultColorSets = null,
            IEnumerable<DataRow> mobHairColors = null, IEnumerable<DataRow> mobDressColors = null)
        {
            if (assetIndex == null) throw new ArgumentNullException(nameof(assetIndex));
            Dresses = Rows(dressRows ?? throw new ArgumentNullException(nameof(dressRows)), "dress_data");
            Characters = Rows(characterRows ?? throw new ArgumentNullException(nameof(characterRows)), "chara_data");
            Mobs = Rows(mobRows, "mob_data");
            dresses = Index(Dresses, "id"); characters = Index(Characters, "id"); mobs = Index(Mobs, "mob_id");
            paletteOrder = Rows(colorSets, "chara_dress_color_set"); palettes = Index(paletteOrder, "id");
            defaults = Rows(defaultColorSets, "chara_dress_color_set_default");
            mobHair = Index(Rows(mobHairColors, "mob_hair_color_set"), "id");
            mobDress = Index(Rows(mobDressColors, "mob_dress_color_set"), "id");
            prerequisites = new Dictionary<string, string>(StringComparer.Ordinal);
            validBundleKeys = new HashSet<string>(StringComparer.Ordinal);
            shaderBundleKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var pair in assetIndex)
            {
                prerequisites.Add(pair.Key, pair.Value?.Prerequisites);
                if (pair.Value != null && pair.Value.Name == pair.Key && pair.Value.Type == UmaFileType._3d_cutt)
                    validBundleKeys.Add(pair.Key);
                if (pair.Value != null && pair.Value.Name == pair.Key && pair.Value.Type == UmaFileType.shader)
                    shaderBundleKeys.Add(pair.Key);
            }
            // Include invalid rows in the lookup so a wrong type/name cannot masquerade as
            // native absence and activate an optional-resource fallback.
            assets = new LiveResourceIndex(prerequisites.Keys);
        }
        static IReadOnlyList<LiveModelRow> Rows(IEnumerable<DataRow> rows, string table)
            => Array.AsReadOnly((rows ?? Enumerable.Empty<DataRow>()).Select(row => new LiveModelRow(row, table)).ToArray());
        static Dictionary<int, LiveModelRow> Index(IEnumerable<LiveModelRow> rows, string field)
        {
            var result = new Dictionary<int, LiveModelRow>();
            foreach (var row in rows)
            {
                int id = row.Int(field);
                if (result.ContainsKey(id)) throw new InvalidOperationException("Duplicate " + row.Table + "." + field + " " + id + ".");
                result.Add(id, row);
            }
            return result;
        }
        public LiveModelRow Dress(int id) => Get(dresses, id, "dress_data");
        public LiveModelRow Character(int id) => Get(characters, id, "chara_data");
        public LiveModelRow Mob(int id) => Get(mobs, id, "mob_data");
        public LiveModelRow MobHairColor(int id) => Get(mobHair, id, "mob_hair_color_set");
        public LiveModelRow MobDressColor(int id) => Get(mobDress, id, "mob_dress_color_set");
        public LiveModelRow FindDress(int id) => dresses.TryGetValue(id, out var row) ? row : null;
        static LiveModelRow Get(Dictionary<int, LiveModelRow> source, int id, string table)
        {
            if (!source.TryGetValue(id, out var row)) throw new InvalidOperationException("Missing raw " + table + " row " + id + ".");
            return row;
        }
        public LiveModelRow ResolveColorSet(int characterId, int dressId, int explicitColorSetId)
        {
            // GetBodyTexturePathForCharaAreaMap0x32B8770: explicit !=0, otherwise
            // GetColorSetId; lookup by id; ONLY a missing row permits first dress-row fallback.
            int id = explicitColorSetId;
            if (id == 0)
                foreach (var row in defaults)
                    if (row.Int("chara_id") == characterId && palettes.TryGetValue(row.Int("color_set_id"), out var candidate)
                        && candidate.Int("dress_id") == dressId) { id = candidate.Int("id"); break; }
            if (palettes.TryGetValue(id, out var selected)) return selected;
            return paletteOrder.FirstOrDefault(row => row.Int("dress_id") == dressId);
        }
        public string Asset(string nativePath, bool required = true, bool shader = false)
        {
            var resolved = assets.Resolve(nativePath);
            if (resolved.Status == LiveResourceStatus.Found)
            {
                string key = resolved.Location.CatalogKey;
                if (!(shader ? shaderBundleKeys : validBundleKeys).Contains(key))
                    throw new InvalidOperationException("Invalid exact AbList asset name/type: " + key);
                return key;
            }
            if (!required && resolved.Status == LiveResourceStatus.Missing) return null;
            throw new InvalidOperationException("Missing or ambiguous exact AbList asset (" + resolved.Status + "): " + nativePath);
        }
        public IReadOnlyList<string> DependencyClosure(IEnumerable<string> roots)
        {
            var result = new List<string>(); var seen = new HashSet<string>(StringComparer.Ordinal);
            var active = new HashSet<string>(StringComparer.Ordinal);
            Action<string> visit = null;
            visit = key =>
            {
                if (active.Contains(key)) throw new InvalidOperationException("Cyclic native model prerequisite: " + key);
                if (!seen.Add(key)) return;
                if (!prerequisites.TryGetValue(key, out string children)) throw new InvalidOperationException("Missing native model prerequisite: " + key);
                active.Add(key); result.Add(key);
                foreach (string child in (children ?? string.Empty).Split(';'))
                    if (child.Length != 0) visit(Asset(child, true, shaderBundleKeys.Contains(child)));
                active.Remove(key);
            };
            foreach (string root in roots) if (root != null) visit(root);
            return result.AsReadOnly();
        }
    }

    public enum LiveActorSource { Recommendation, Snapshot, FreeChoice, Story, Fixed, Expansion }

    public sealed class LiveActorSelection
    {
        public int SourceIndex { get; }
        public int SourcePositionId { get; }
        public int SourceRowId { get; }
        public int SourceSetId { get; }
        public int SourceOrder { get; }
        public LiveActorSource Source { get; }
        public int CharacterId { get; }
        public int MobId { get; }
        public bool IsMob => MobId > 0;
        public int IdentityId => IsMob ? MobId : CharacterId;
        public int VocalCharacterId { get; }
        public IReadOnlyList<int> DressIds { get; }
        public IReadOnlyList<int> DressColors { get; }
        public IReadOnlyList<int> HeadSubIds { get; }
        public IReadOnlyList<int> ColorSetIds { get; }

        // Two slots are protocol shape, NOT a per-song count. CharacterInfo0x4D626A0,
        // CharacterData0x4D72C00 and CharacterObject.DRESS_COUNT=2. Keep all raw sentinels.
        public LiveActorSelection(int sourceIndex, int characterId, int mobId, IEnumerable<int> dressIds,
            IEnumerable<int> dressColors, IEnumerable<int> headSubIds = null, int vocalCharacterId = 0,
            IEnumerable<int> colorSetIds = null, LiveActorSource source = LiveActorSource.Snapshot,
            int sourcePositionId = 0, int sourceRowId = 0, int sourceSetId = 0, int sourceOrder = 0)
        {
            if (sourceIndex < 0) throw new ArgumentOutOfRangeException(nameof(sourceIndex));
            if (characterId <= 0 || mobId < 0 || (mobId > 0 && characterId != 1))
                throw new ArgumentException("Native mob actors use CharacterId=1 and a positive separate MobId.");
            SourceIndex = sourceIndex; CharacterId = characterId; MobId = mobId; VocalCharacterId = vocalCharacterId;
            DressIds = Pair(dressIds, nameof(dressIds)); DressColors = Pair(dressColors, nameof(dressColors));
            HeadSubIds = Pair(headSubIds ?? new[] { -1, -1 }, nameof(headSubIds));
            ColorSetIds = Pair(colorSetIds ?? new[] { 0, 0 }, nameof(colorSetIds));
            Source = source; SourcePositionId = sourcePositionId; SourceRowId = sourceRowId;
            SourceSetId = sourceSetId; SourceOrder = sourceOrder;
            if (DressIds[0] <= 0 || DressIds[1] < -1) throw new ArgumentException("Invalid primary/secondary native dress IDs.");
        }
        static IReadOnlyList<int> Pair(IEnumerable<int> values, string name)
        {
            if (values == null) throw new ArgumentNullException(name);
            int[] copy = values.ToArray();
            if (copy.Length != 2) throw new ArgumentException("Native outfit arrays contain exactly two entries.", name);
            return Array.AsReadOnly(copy);
        }
        public LiveActorSelection WithExpansion(LiveExpansionDress dress)
            => new LiveActorSelection(SourceIndex, CharacterId, MobId,
                dress == null ? DressIds : new[] { dress.DressId, -1 },
                dress == null ? DressColors : new[] { dress.DressColorId, -1 },
                dress == null ? HeadSubIds : new[] { -1, -1 }, VocalCharacterId,
                dress == null ? ColorSetIds : new[] { 0, 0 }, LiveActorSource.Expansion,
                SourcePositionId, SourceRowId, SourceSetId, SourceOrder);
    }

    public sealed class LiveActorContext
    {
        public LiveActorSelection Selection { get; }
        public LiveModelRow CharacterData { get; }
        public LiveModelRow MobData { get; }
        public int CharacterId => Selection.CharacterId;
        public int MobId => Selection.MobId;
        public bool IsMob => Selection.IsMob;
        public int VocalCharacterId => Selection.VocalCharacterId;
        public int Gender { get; }
        public int HeightId { get; }
        public int Shape { get; }
        public int Bust { get; }
        public int Skin { get; }
        public int Socks { get; }
        public int HeightWithoutHeel { get; }
        public int HeightWithHeel => HeightWithoutHeel + 5;
        public bool IsPersonal { get; }
        public int AttachmentModelId { get; }
        public int FaceModelId { get; }
        public int HairModelId { get; }
        public int HairColorId { get; }
        public int MobDressColorId { get; }
        public int HairCutoffRaw { get; }
        public int MayuVisibleType { get; }
        internal LiveActorContext(LiveActorSelection selection, LiveModelDataSource data)
        {
            Selection = selection;
            if (selection.IsMob)
            {
                MobData = data.Mob(selection.MobId);
                Gender = MobData.Int("sex"); HeightId = 1; Shape = 0;
                Bust = MobData.Int("chara_bust_size"); Skin = MobData.Int("chara_skin_color"); Socks = MobData.Int("socks");
                HeightWithoutHeel = MobData.Int("chara_height");
                AttachmentModelId = MobData.Int("attachment_model_id"); FaceModelId = MobData.Int("chara_face_model");
                HairModelId = MobData.Int("chara_hair_model"); HairColorId = MobData.Int("chara_hair_color");
                MobDressColorId = MobData.Int("dress_color_id"); HairCutoffRaw = MobData.Int("hair_cutoff");
                MayuVisibleType = MobData.Int("mayu_visible_type");
                // MasterCharaAndMobAccessor.InitMob0x5179760 fixes HeightType=1/BodySize=0;
                // real centimeters, skin, bust, sex and styles are still read from mob_data.
            }
            else
            {
                CharacterData = data.Character(selection.CharacterId);
                Gender = CharacterData.Int("sex"); HeightId = CharacterData.Int("height"); Shape = CharacterData.Int("shape");
                Bust = CharacterData.Int("bust"); Skin = CharacterData.Int("skin"); Socks = CharacterData.Int("socks");
                HeightWithoutHeel = CharacterData.Int("scale"); IsPersonal = CharacterData.Int("personal_dress") != 0;
                AttachmentModelId = CharacterData.Int("attachment_model_id");
            }
            // CharacterData0x4D72EA7 uses native160 only when the accessor height is nonpositive.
            if (HeightWithoutHeel <= 0) HeightWithoutHeel = 160;
        }
    }

    public enum LiveModelResourceRole { Body, Head, Hair, Tail, Attachment, HeadCloth, BodyCloth, BustCloth, TailCloth, Texture, Dependency, Shader }
    public enum LiveModelTextureTarget { Body, Hair, Face, Eye, Mayu, Tail, Cheek0, Cheek1, EyeHighlight0, EyeHighlight1, EyeHighlight2, Attachment, None }
    public enum LiveNativeTextureRole { Diffuse = 0, MultiBase = 1, MultiOption = 2, ShaderColor = 3, Emissive = 4, Area = 5 }

    public sealed class LiveModelResource
    {
        public LiveModelResourceRole Role { get; }
        public string AssetKey { get; }
        public int Category { get; }
        internal LiveModelResource(LiveModelResourceRole role, string key, int category = -1)
        { Role = role; AssetKey = key; Category = category; }
    }
    public sealed class LiveModelTexture
    {
        public LiveModelTextureTarget Target { get; }
        public LiveNativeTextureRole Role { get; }
        public int MaterialIndex { get; }
        public string DryKey { get; }
        public string WetKey { get; }
        // null DryKey means native uses the prefab material's existing texture reference.
        internal LiveModelTexture(LiveModelTextureTarget target, LiveNativeTextureRole role, int index, string dry, string wet)
        { Target = target; Role = role; MaterialIndex = index; DryKey = dry; WetKey = wet; }
    }
    public sealed class LiveModelPlan
    {
        public LiveActorContext Actor { get; }
        public LiveModelRow Dress { get; }
        public int DressIndex { get; }
        public int DressId => Dress.Int("id");
        public int AuthoredDressColor => Actor.Selection.DressColors[DressIndex];
        public int DressColor => AuthoredDressColor == -1 ? 0 : AuthoredDressColor;
        public int HeadSubId { get; }
        public int TailModelId { get; }
        public int TailModelSubId { get; }
        public bool HasTail => TailModelId >= 0 && TailModelSubId >= 0;
        public bool IsSpecial => Dress.Int("body_type") >= 100;
        public string CostumeId { get; }
        public string HeadCostumeId => HeadSubId.ToString("D2", CultureInfo.InvariantCulture);
        public string BodyMaterialName { get; }
        public LiveModelRow BodyPalette { get; }
        public LiveModelRow HairPalette { get; }
        public IReadOnlyList<LiveModelResource> Resources { get; }
        public IReadOnlyList<LiveModelTexture> Textures { get; }
        public IReadOnlyList<string> RequiredAssetKeys { get; }
        internal LiveModelPlan(LiveActorContext actor, LiveModelRow dress, int slot, int head, int tail, int tailSub,
            string costume, string materialName, LiveModelRow bodyPalette, LiveModelRow hairPalette,
            List<LiveModelResource> resources, List<LiveModelTexture> textures, IReadOnlyList<string> closure)
        {
            Actor = actor; Dress = dress; DressIndex = slot; HeadSubId = head; TailModelId = tail; TailModelSubId = tailSub;
            CostumeId = costume; BodyMaterialName = materialName; BodyPalette = bodyPalette; HairPalette = hairPalette;
            Resources = resources.AsReadOnly(); Textures = textures.AsReadOnly(); RequiredAssetKeys = closure;
        }
        public string AssetKey(LiveModelResourceRole role) => Resources.FirstOrDefault(resource => resource.Role == role)?.AssetKey;
    }
    public sealed class LiveActorPlan
    {
        public LiveActorContext Context { get; }
        public IReadOnlyList<LiveModelPlan> Models { get; }
        public IReadOnlyList<string> RequiredAssetKeys { get; }
        internal LiveActorPlan(LiveActorContext context, IEnumerable<LiveModelPlan> models)
        {
            Context = context; Models = Array.AsReadOnly(models.ToArray());
            RequiredAssetKeys = Array.AsReadOnly(Models.SelectMany(model => model.RequiredAssetKeys).Distinct(StringComparer.Ordinal).ToArray());
        }
    }
}
