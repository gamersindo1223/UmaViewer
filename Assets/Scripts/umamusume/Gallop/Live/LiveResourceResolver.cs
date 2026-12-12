using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Gallop.Live
{
    public enum LiveResourceStatus { Found, Missing, Ambiguous, InvalidPath }
    public enum LiveRoutingIssueKind { InvalidRow, UnsupportedSetting, UnsupportedParameters, RequiresContext, MissingResource, AmbiguousResource, InvalidPath }

    /// <summary>Explicit bundle-container mapping supplied by the caller. No basename searches.</summary>
    public sealed class LiveResourceBinding
    {
        public string ResourcePath { get; }
        public string CatalogKey { get; }
        public string AssetPath { get; }
        public LiveResourceBinding(string resourcePath, string catalogKey, string assetPath)
        { ResourcePath = resourcePath; CatalogKey = catalogKey; AssetPath = assetPath; }
    }

    public sealed class LiveResourceLocation : IEquatable<LiveResourceLocation>
    {
        public string CatalogKey { get; }
        // Null for an embedded object: a serialized PPtr is not an AssetBundle container path.
        public string AssetPath { get; }
        public string SerializedFileName { get; }
        public long SerializedPathId { get; }
        public bool HasSerializedIdentity => !string.IsNullOrEmpty(SerializedFileName) && SerializedPathId != 0;
        public bool IsExact => !string.IsNullOrEmpty(CatalogKey) && (HasSerializedIdentity || !string.IsNullOrEmpty(AssetPath));
        internal LiveResourceLocation TraversalSource { get; }
        internal LiveResourceLocation(string catalogKey, string assetPath)
        { CatalogKey = catalogKey; AssetPath = assetPath; }
        internal LiveResourceLocation(string catalogKey, string serializedFileName, long serializedPathId, LiveResourceLocation traversalSource)
        {
            if (string.IsNullOrEmpty(catalogKey) || string.IsNullOrEmpty(serializedFileName) || serializedPathId == 0)
                throw new ArgumentException("A serialized source requires its catalog, file and nonzero pathID.");
            CatalogKey = catalogKey; SerializedFileName = serializedFileName; SerializedPathId = serializedPathId;
            TraversalSource = traversalSource;
        }
        // TraversalSource is a way to reach the object, not its identity. Different imported
        // fields may refer to the same PPtr; different embedded objects must never share a key.
        public bool Equals(LiveResourceLocation other) => other != null && CatalogKey == other.CatalogKey
            && AssetPath == other.AssetPath && SerializedFileName == other.SerializedFileName && SerializedPathId == other.SerializedPathId;
        public override bool Equals(object other) => Equals(other as LiveResourceLocation);
        public override int GetHashCode() => ((CatalogKey?.GetHashCode() ?? 0) * 397 ^ (AssetPath?.GetHashCode() ?? 0)) * 397
            ^ (SerializedFileName?.GetHashCode() ?? 0) ^ SerializedPathId.GetHashCode();
        public override string ToString() => CatalogKey + "/" + (HasSerializedIdentity
            ? SerializedFileName + ":" + SerializedPathId.ToString(CultureInfo.InvariantCulture) : AssetPath);
    }

    public sealed class LiveResourceResolution
    {
        public string RequestedPath { get; }
        public LiveResourceStatus Status { get; }
        public IReadOnlyList<LiveResourceLocation> Candidates { get; }
        public LiveResourceLocation Location => Status == LiveResourceStatus.Found ? Candidates[0] : null;
        internal LiveResourceResolution(string path, LiveResourceStatus status, IEnumerable<LiveResourceLocation> candidates)
        { RequestedPath = path; Status = status; Candidates = LiveSettingsParser.Freeze(candidates); }
    }

    /// <summary>Immutable full-path index. Case/slashes are normalized, but never suffixes,
    /// extensions, folders or whitespace. Ambiguous normalized keys fail closed. A direct catalog
    /// match has AssetPath=null: it identifies the bundle, not its first asset. Supply exact
    /// container bindings for packed assets such as Live/Settings/NNNN inside livesettings.</summary>
    public sealed class LiveResourceIndex
    {
        private readonly Dictionary<string, List<LiveResourceLocation>> paths = new Dictionary<string, List<LiveResourceLocation>>(StringComparer.OrdinalIgnoreCase);
        public LiveResourceIndex(IEnumerable<string> catalogKeys, IEnumerable<LiveResourceBinding> bindings = null)
        {
            if (catalogKeys == null) throw new ArgumentNullException(nameof(catalogKeys));
            var keys = new HashSet<string>(catalogKeys, StringComparer.Ordinal);
            foreach (string key in keys)
            {
                string normalized;
                if (Normalize(key, out normalized)) Add(normalized, new LiveResourceLocation(key, null));
            }
            if (bindings == null) return;
            foreach (var binding in bindings)
            {
                string normalized;
                if (binding == null || !Normalize(binding.ResourcePath, out normalized) ||
                    !keys.Contains(binding.CatalogKey) || string.IsNullOrEmpty(binding.AssetPath))
                    throw new ArgumentException("Bindings require a full resource path, existing exact catalog key, and exact container asset path.", nameof(bindings));
                List<LiveResourceLocation> existing;
                if (paths.TryGetValue(normalized, out existing))
                    existing.RemoveAll(v => v.CatalogKey == binding.CatalogKey && v.AssetPath == null);
                Add(normalized, new LiveResourceLocation(binding.CatalogKey, binding.AssetPath));
            }
        }
        private void Add(string path, LiveResourceLocation location)
        {
            List<LiveResourceLocation> values;
            if (!paths.TryGetValue(path, out values)) paths.Add(path, values = new List<LiveResourceLocation>());
            if (!values.Any(v => v.CatalogKey == location.CatalogKey && v.AssetPath == location.AssetPath)) values.Add(location);
            values.Sort((a, b) => { int c = string.CompareOrdinal(a.CatalogKey, b.CatalogKey); return c != 0 ? c : string.CompareOrdinal(a.AssetPath, b.AssetPath); });
        }
        public LiveResourceResolution Resolve(string resourcePath)
        {
            string normalized;
            if (!Normalize(resourcePath, out normalized))
                return new LiveResourceResolution(resourcePath, LiveResourceStatus.InvalidPath, new LiveResourceLocation[0]);
            List<LiveResourceLocation> matches;
            if (!paths.TryGetValue(normalized, out matches))
                return new LiveResourceResolution(resourcePath, LiveResourceStatus.Missing, new LiveResourceLocation[0]);
            return new LiveResourceResolution(resourcePath, matches.Count == 1 ? LiveResourceStatus.Found : LiveResourceStatus.Ambiguous, matches);
        }
        private static bool Normalize(string path, out string normalized)
        {
            normalized = path == null ? null : path.Replace('\\', '/');
            return !string.IsNullOrEmpty(normalized) && !normalized.Any(c => char.IsControl(c) || c == ':') &&
                normalized.Split('/').All(s => s.Length > 0 && s != "." && s != "..");
        }
    }

    public sealed class LivePerformer
    {
        public int CharacterId { get; }
        // Null has the native meaning: no dress restriction array was supplied.
        public IReadOnlyList<int> DressIds { get; }
        public LivePerformer(int characterId, IEnumerable<int> dressIds = null)
        {
            if (characterId < 0) throw new ArgumentOutOfRangeException(nameof(characterId));
            CharacterId = characterId;
            DressIds = dressIds == null ? null : LiveSettingsParser.Freeze(dressIds);
        }
    }

    /// <summary>Null inputs mean unavailable, not "pick first". RandomVariationId is a caller-supplied
    /// draw from the authored inclusive range. Performers are in native position order. Translate
    /// native unset Live/Bg=-1 and Oke=0 to null (LiveLoadSettings.Initialize 0x49650D0).</summary>
    public sealed class LiveResourceContext
    {
        public bool CallEnabled { get; }
        public IReadOnlyList<LivePerformer> Performers { get; }
        public int SheetVariationId { get; }
        // Independent caller context; October LoadSettings.Initialize 0x4D661AD sets ordinary zero.
        public int SongPartVariationId { get; }
        public int? LiveVariationId { get; }
        public int? BackgroundVariation { get; }
        public int? OkeVariation { get; }
        public int? RandomVariationId { get; }
        public LiveCharacterVariationTable CharacterVariations { get; }
        public IReadOnlyList<int> VoicePermissions { get; }
        public int? CommentaryVariationId { get; }
        public int? ChampionsResourceId { get; }
        public int? ChampionsYear { get; }

        public LiveResourceContext(bool callEnabled, IEnumerable<LivePerformer> performers = null,
            int sheetVariationId = 0, int? liveVariationId = null, int? backgroundVariation = null,
            int? okeVariation = null, int? randomVariationId = null,
            LiveCharacterVariationTable characterVariations = null, IEnumerable<int> voicePermissions = null,
            int? commentaryVariationId = null, int? championsResourceId = null, int? championsYear = null,
            int songPartVariationId = 0)
        {
            if (sheetVariationId < 0 || liveVariationId < 0 || backgroundVariation < 0 || okeVariation < 1 ||
                randomVariationId < 0 || commentaryVariationId < 0 || championsResourceId < 0)
                throw new ArgumentOutOfRangeException("Selection ids must be nonnegative; OkeVariation must be positive.");
            CallEnabled = callEnabled;
            Performers = performers == null ? null : LiveSettingsParser.Freeze(performers);
            if (Performers != null && Performers.Any(p => p == null)) throw new ArgumentException("Null performer.", nameof(performers));
            SheetVariationId = sheetVariationId; LiveVariationId = liveVariationId;
            SongPartVariationId = songPartVariationId; // Native selector/path checks != 0, not > 0.
            BackgroundVariation = backgroundVariation; OkeVariation = okeVariation; RandomVariationId = randomVariationId;
            CharacterVariations = characterVariations;
            VoicePermissions = voicePermissions == null ? null : LiveSettingsParser.Freeze(voicePermissions);
            CommentaryVariationId = commentaryVariationId; ChampionsResourceId = championsResourceId; ChampionsYear = championsYear;
        }
    }

    public sealed class LiveRoutingIssue
    {
        public LiveRoutingIssueKind Kind { get; }
        public LiveSettingRow Row { get; }
        public string Message { get; }
        internal LiveRoutingIssue(LiveRoutingIssueKind kind, LiveSettingRow row, string message)
        { Kind = kind; Row = row; Message = message; }
        public override string ToString() => Kind + (Row == null ? "" : " at line " + Row.LineNumber) + ": " + Message;
    }

    public sealed class LiveResourceRequest
    {
        public string Role { get; }
        public LiveSettingRow Row { get; }
        public LiveResourceResolution Resolution { get; }
        internal LiveResourceRequest(string role, LiveSettingRow row, LiveResourceResolution resolution)
        { Role = role; Row = row; Resolution = resolution; }
    }

    public sealed class LiveResourcePlan
    {
        public LiveSettingsData Settings { get; }
        public int? SheetVariationId { get; }
        public int SongPartVariationId { get; }
        public int? MusicResourceId { get; }
        public int? VoiceResourceMode { get; }
        public int? OkeVariation { get; }
        // Live3dData overrides are part of the resolved plan so runtime systems can consume the
        // same ordered rows without reparsing CSV or inventing defaults.
        public IReadOnlyList<LiveOverrideEvaluator.CyalumeOverride> CyalumeOverrides => Settings.CyalumeOverrides;
        public IReadOnlyList<LiveOverrideEvaluator.UvMovie> UvMovies => Settings.UvMovies;
        public IReadOnlyList<LiveOverrideEvaluator.MiniChara> MiniCharas => Settings.MiniCharas;
        public LiveOverrideEvaluator.MiniChara ResolveMiniChara(int oneBasedPosition, int charaId)
            => LiveOverrideEvaluator.ResolveMiniChara(MiniCharas, oneBasedPosition, charaId);
        public IReadOnlyList<int> LiveVariationIds { get; }
        public bool LiveVariationsResolved { get; }
        public IReadOnlyList<LiveResourceRequest> Resources { get; }
        public IReadOnlyList<LiveRoutingIssue> Issues { get; }
        // Not a claim of runtime import support, even when true.
        public bool IsFullyResolved => Issues.Count == 0;
        internal LiveResourcePlan(LiveSettingsData settings, int? sheet, int? music, int? voice, int? oke,
            IEnumerable<int> variations, bool variantsResolved, IEnumerable<LiveResourceRequest> resources, IEnumerable<LiveRoutingIssue> issues,
            int songPartVariationId = 0)
        {
            Settings = settings; SheetVariationId = sheet; MusicResourceId = music;
            SongPartVariationId = songPartVariationId;
            VoiceResourceMode = voice; OkeVariation = oke;
            LiveVariationIds = LiveSettingsParser.Freeze(variations); LiveVariationsResolved = variantsResolved;
            Resources = LiveSettingsParser.Freeze(resources); Issues = LiveSettingsParser.Freeze(issues);
        }
    }

    /// <summary>Pure planning: no Unity, files, downloads, or random global state. The caller
    /// owns loading. Full native logical paths, never first-basename or song-template fallbacks.</summary>
    public static class LiveResourceResolver
    {
        // WindowsApp ResourcePath bodies and v29 literals; also _dump_oct/stringliterals.json
        // entries 7571,3411,11729,11749,41344,41345. RVAs below always refer to WindowsApp/v29.
        public static string SettingsPath(int musicId) => Format("Live/Settings/{0:D4}", musicId);
        public static string CharacterVariationsPath(int musicId) => Format("Live/Settings/live_variation_chara_data_{0:D4}", musicId);
        public const string VoicePermissionsPath = "Live/Settings/live_permission_chara_voice_data";
        // October ResourcePath.GetPartPath 0x33A2640; stringliterals11744/11745.
        // Director.LoadForRegisterDownload 0x4D2965C supplies logical MusicId, not audio override.
        public static string SongPartPath(int musicId, int songPartVariationId = 0) => songPartVariationId == 0
            ? Format("Live/MusicScores/m{0:0000}/m{0:0000}_part", musicId)
            : Format("Live/MusicScores/m{0:0000}/m{0:0000}_part_{1:00}", musicId, songPartVariationId);
        private static string Format(string format, params object[] args) => string.Format(CultureInfo.InvariantCulture, format, args);

        public static LiveResourcePlan Resolve(LiveSettingsData settings, int musicId, LiveResourceIndex index, LiveResourceContext context)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (index == null) throw new ArgumentNullException(nameof(index));
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (musicId <= 0) throw new ArgumentOutOfRangeException(nameof(musicId));
            return new PlanBuilder(settings, musicId, index, context).Build();
        }

        private sealed class PlanBuilder
        {
            readonly LiveSettingsData data;
            readonly int musicId;
            readonly LiveResourceIndex index;
            readonly LiveResourceContext context;
            readonly List<LiveResourceRequest> resources = new List<LiveResourceRequest>();
            readonly List<LiveRoutingIssue> issues = new List<LiveRoutingIssue>();
            readonly List<int> variations = new List<int>();
            readonly HashSet<LiveSettingRow> invalid = new HashSet<LiveSettingRow>();
            int? sheet, music, voice, oke;
            bool variantsResolved;
            public PlanBuilder(LiveSettingsData data, int musicId, LiveResourceIndex index, LiveResourceContext context)
            { this.data = data; this.musicId = musicId; this.index = index; this.context = context; }
            void Issue(LiveRoutingIssueKind kind, LiveSettingRow row, string message) => issues.Add(new LiveRoutingIssue(kind, row, message));
            void Need(LiveSettingRow row, string message) => Issue(LiveRoutingIssueKind.RequiresContext, row, message);
            void Unsupported(LiveSettingRow row, string message) => Issue(LiveRoutingIssueKind.UnsupportedSetting, row, message);
            bool Valid(LiveSettingRow row) => row != null && !invalid.Contains(row);
            void Resource(string role, string path, LiveSettingRow row = null)
            {
                var resolved = index.Resolve(path);
                resources.Add(new LiveResourceRequest(role, row, resolved));
                if (resolved.Status == LiveResourceStatus.Found) return;
                var kind = resolved.Status == LiveResourceStatus.Missing ? LiveRoutingIssueKind.MissingResource :
                    resolved.Status == LiveResourceStatus.Ambiguous ? LiveRoutingIssueKind.AmbiguousResource : LiveRoutingIssueKind.InvalidPath;
                Issue(kind, row, role + ": " + path);
            }

            public LiveResourcePlan Build()
            {
                ValidateRows();
                if (data.CuttRow == null) Issue(LiveRoutingIssueKind.InvalidRow, null, "Missing Cutt row; do not derive it from musicId.");
                else if (Valid(data.CuttRow)) Resource("Cutt", Format("Cutt/{0}/{0}", data.CuttName), data.CuttRow);
                if (data.Background == null) Issue(LiveRoutingIssueKind.InvalidRow, null, "Missing Bg row; no stage-id formula exists.");
                else if (Valid(data.Background.Row))
                {
                    int variation = context.BackgroundVariation ?? data.Background.Variation;
                    // GetStagePrefabPath 0x52C7890 returns empty for NEGATIVE id/variation.
                    if (data.Background.Id >= 0 && variation >= 0)
                        Resource("Background", Format("3d/Env/Live/live{0}/pfb_env_live{0}_controller{1:d03}", data.Background.Id, variation), data.Background.Row);
                }
                if (Valid(data.CameraRow) && data.CameraName.Length != 0)
                    Resource("Camera", Format("Live/Camera/{0}/ac_camera_{0}", data.CameraName), data.CameraRow);
                Resource("SongPart", SongPartPath(musicId, context.SongPartVariationId));
                SelectSheetAndMusic();
                SelectLiveVariations();
                SelectOke();
                Voice();
                AdditionalResources();
                ExtraResources();
                if (Valid(data.PrePlayRow) && data.PrePlayMusicId > 0)
                {
                    Resource("PrePlaySettings", SettingsPath(data.PrePlayMusicId), data.PrePlayRow);
                    Need(data.PrePlayRow, "PrePlayLive requires a separate settings plan and runtime sequencing; no recursive import is performed.");
                }
                return new LiveResourcePlan(data, sheet, music, voice, oke, variations, variantsResolved, resources, issues,
                    context.SongPartVariationId);
            }

            void ValidateRows()
            {
                foreach (var row in data.Rows)
                {
                    if (!row.HasValidKey)
                    {
                        invalid.Add(row);
                        Issue(LiveRoutingIssueKind.InvalidRow, row, "Noninteger/missing id or type; row preserved.");
                        continue;
                    }
                    if (!row.Kind.HasValue) { Unsupported(row, "Unknown kind " + row.TypeValue + "; semantic routing unsupported."); continue; }
                    int semanticCount = row.Kind == LiveSettingKind.LiveVariation ? 5 :
                        row.Kind == LiveSettingKind.ScreenMode || row.Kind == LiveSettingKind.ExtraData ? 1 : row.NativeReadParameterCount;
                    if (row.Parameters.Skip(semanticCount).Any(s => s.Length != 0))
                    {
                        invalid.Add(row);
                        Issue(LiveRoutingIssueKind.UnsupportedParameters, row, "Nonempty columns beyond decoded per-kind semantics; row preserved.");
                    }
                    int first = 0, count = 0;
                    switch (row.Kind.Value)
                    {
                        case LiveSettingKind.Bg: count = 2; break;
                        case LiveSettingKind.Delay: count = 6; break;
                        case LiveSettingKind.UVMovie: case LiveSettingKind.ProjectorTexture: first = 1; count = 2; break;
                        case LiveSettingKind.MusicResource: case LiveSettingKind.SheetVariationByPositionChara: count = 3; break;
                        case LiveSettingKind.CyalumeOverride: case LiveSettingKind.MiniChara: count = 5; break;
                        case LiveSettingKind.ExtraResource: case LiveSettingKind.ExtraData:
                        case LiveSettingKind.ScreenMode: case LiveSettingKind.PrePlayLive: count = 1; break;
                        case LiveSettingKind.LiveVariation: count = 5; break;
                        case LiveSettingKind.OkeSwap: count = row.NativeReadParameterCount; break;
                    }
                    for (int i = first; i < first + count && i < row.Parameters.Count; i++)
                    {
                        int number;
                        if (row.Parameters[i].Length != 0 && !LiveSettingsParser.TryInt(row.Parameters[i], out number))
                        {
                            invalid.Add(row);
                            Issue(LiveRoutingIssueKind.InvalidRow, row, "param" + (i + 1) + " is not Int32. Native zero projection retained but unsafe to route.");
                        }
                    }
                    switch (row.Kind.Value)
                    {
                        case LiveSettingKind.UVMovie:
                            // LiveMovieLibrary.BuildSlots evaluates these same native enums with
                            // light state and referenced sheet slots; validate their domain here.
                            if (row.Integer(1) < -1 || row.Integer(1) > 1 || row.Integer(2) < 0 || row.Integer(2) > 1)
                                Unsupported(row, "Unknown UVMovie load/play condition.");
                            break;
                        case LiveSettingKind.MiniChara:
                            if (row.Integer(0) < 0 || row.Integer(0) > 2)
                                Unsupported(row, "Unknown MiniChara mode " + row.Integer(0) + ".");
                            break;
                        case LiveSettingKind.OP: case LiveSettingKind.ED: case LiveSettingKind.OptionOP: case LiveSettingKind.OptionED:
                        case LiveSettingKind.DressChangePosition: case LiveSettingKind.CharacterExpansion:
                        case LiveSettingKind.CharaHeadSwap:
                            Unsupported(row, "Parameters preserved; " + row.Kind + " gameplay semantics are not routed by this resource helper."); break;
                    }
                }
            }

            void SelectSheetAndMusic()
            {
                // SetData 0x4962EE0 / SetSheetVariationByPositionChara 0x4963EB0: one-based
                // positions, last matching sheet row wins, THEN first matching MusicResource.
                sheet = context.SheetVariationId;
                foreach (var rule in data.SheetVariations)
                {
                    if (!Valid(rule.Row)) { sheet = null; continue; }
                    if (context.Performers == null)
                    { Need(rule.Row, "SheetVariationByPositionChara requires ordered performers."); sheet = null; continue; }
                    if (rule.PositionId < 1 || rule.PositionId > context.Performers.Count)
                    {
                        Issue(LiveRoutingIssueKind.InvalidRow, rule.Row, "Sheet variation position is outside supplied performers.");
                        sheet = null; continue;
                    }
                    if (context.Performers[rule.PositionId - 1].CharacterId == rule.CharacterId && sheet.HasValue)
                        sheet = rule.SheetVariationId;
                }
                music = musicId;
                voice = 0; // Initialize 0x4962960. Zero override parameters KEEP these defaults.
                foreach (var rule in data.MusicResources)
                {
                    if (!Valid(rule.Row)) { music = voice = null; return; }
                    if (rule.HasSheetCondition && !sheet.HasValue)
                    { Need(rule.Row, "MusicResource selection needs a resolved sheet variation."); music = voice = null; return; }
                    if (rule.HasSheetCondition && rule.TargetSheetVariationId != sheet.Value) continue;
                    if (rule.MusicResourceId > 0) music = rule.MusicResourceId;
                    if (rule.VoiceResourceMode > 0) voice = rule.VoiceResourceMode;
                    break;
                }
            }

            void SelectLiveVariations()
            {
                // Setup 0x4964530: explicit id, character table, then random/zero. AddVariationId
                // 0x49A3D50 adds the first matching UNUSED id per performer; duplicate continues.
                var rule = data.Variation;
                if (context.LiveVariationId.HasValue)
                { variations.Add(context.LiveVariationId.Value); variantsResolved = true; return; }
                if (rule != null && !Valid(rule.Row)) return;
                if (rule != null && rule.UseCharacterTable)
                {
                    Resource("CharacterVariations", CharacterVariationsPath(musicId), rule.Row);
                    if (context.CharacterVariations == null || context.Performers == null)
                    { Need(rule.Row, "LiveVariation requires its parsed character table and ordered performers."); return; }
                    for (int p = 0; p < context.Performers.Count; p++)
                    {
                        var performer = context.Performers[p];
                        foreach (var entry in context.CharacterVariations.Rows)
                            if ((entry.PositionId <= 0 || entry.PositionId == p + 1) &&
                                (entry.CharacterId <= 0 || entry.CharacterId == performer.CharacterId) &&
                                (entry.DressId <= 0 || performer.DressIds == null || performer.DressIds.Contains(entry.DressId)) &&
                                !variations.Contains(entry.VariationId))
                            { variations.Add(entry.VariationId); break; }
                    }
                }
                if (variations.Count == 0)
                {
                    if (rule == null || rule.DefaultPattern == 0) variations.Add(0);
                    else if (rule.DefaultPattern == 1)
                    {
                        int min = Math.Max(0, Math.Min(rule.RangeMin, rule.RangeMax));
                        int max = Math.Max(0, Math.Max(rule.RangeMin, rule.RangeMax));
                        if (min == max) variations.Add(min);
                        else if (context.RandomVariationId.HasValue && context.RandomVariationId >= min && context.RandomVariationId <= max)
                            variations.Add(context.RandomVariationId.Value);
                        else { Need(rule.Row, "Supply RandomVariationId in inclusive authored range " + min + ".." + max + "."); return; }
                    }
                    else { Unsupported(rule.Row, "Unknown LiveVariation default pattern " + rule.DefaultPattern + "."); return; }
                }
                variantsResolved = true;
            }

            void SelectOke()
            {
                // SetupOkeSwapDictionary 0x4964350: key TARGET, value VARIATION; first eligible
                // row for a target wins. Condition=1 compares ordered chara slots; <=0 wildcard.
                // RegisterSongCueSheet 0x494B950: call on=1/off=2, swap, explicit call-on override,
                // then optional first live-variation suffix. Never select the first available Oke.
                int choice = context.CallEnabled ? 1 : 2;
                bool known = true, chosen = false;
                foreach (var swap in data.OkeSwaps)
                {
                    if (!Valid(swap.Row) || !swap.FitsNativeArray)
                    {
                        if (!swap.FitsNativeArray) Issue(LiveRoutingIssueKind.InvalidRow, swap.Row, "Native OkeSwap condition copy exceeds its 20-element array.");
                        known = false; continue;
                    }
                    if (swap.Condition != 0 && swap.Condition != 1)
                    { Unsupported(swap.Row, "Unknown OkeSwap condition " + swap.Condition + "."); known = false; continue; }
                    if (chosen || swap.TargetVariation != choice || swap.Condition == 0) continue;
                    if (context.Performers == null)
                    { Need(swap.Row, "OkeSwap requires ordered performers."); known = false; continue; }
                    bool match = true;
                    int count = Math.Min(context.Performers.Count, swap.CharacterConditions.Count);
                    for (int i = 0; i < count; i++)
                        if (swap.CharacterConditions[i] > 0 && swap.CharacterConditions[i] != context.Performers[i].CharacterId) match = false;
                    if (match) { choice = swap.Variation; chosen = true; }
                }
                if (context.CallEnabled && context.OkeVariation.HasValue) { choice = context.OkeVariation.Value; known = true; }
                if (!known) return;
                oke = choice;
                int pattern = data.Variation == null ? 0 : data.Variation.OkePattern;
                if (data.Variation != null && !Valid(data.Variation.Row)) return;
                if (pattern < 0 || pattern > 3)
                { Unsupported(data.Variation.Row, "Unknown Oke live-variation pattern " + pattern + "."); return; }
                bool useVariant = pattern == 3 || (pattern == 1 && context.CallEnabled) || (pattern == 2 && !context.CallEnabled);
                if (useVariant && !variantsResolved) return;
                if (!music.HasValue) return;
                string path = useVariant && variations[0] > 0
                    ? Format("{0:D4}/snd_bgm_live_{0:D4}_oke_{1:D2}_{2:D2}", music.Value, choice, variations[0])
                    : Format("{0:D4}/snd_bgm_live_{0:D4}_oke_{1:D2}", music.Value, choice);
                Sound("Oke", path, null);
            }

            void Sound(string role, string cueSheet, LiveSettingRow row)
            {
                // Native cue sheets are relative; installed meta.n identifies sound/l/...acb.
                // Do NOT synthesize a mandatory .awb companion. Installed 3193 has only the ACB
                // (GC5LPT2EBGHPMRSUGYOBKK5PI4LFTRH4) with an embedded AwbFile. Stream bank names
                // belong to ACB metadata, not Live settings; the audio importer must read them.
                Resource(role + "Acb", "sound/l/" + cueSheet + ".acb", row);
            }

            int? PermittedLead(LiveSettingRow row)
            {
                Resource("VoicePermissions", VoicePermissionsPath, row);
                if (context.Performers == null || context.VoicePermissions == null)
                { Need(row, "Ordered performers and parsed live_permission_chara_voice_data are required."); return null; }
                int lead = context.Performers.Count == 0 ? 0 : context.Performers[0].CharacterId;
                return context.VoicePermissions.Contains(lead) ? lead : 0;
            }

            void Voice()
            {
                if (!music.HasValue || !voice.HasValue || voice == 0) return;
                var row = data.MusicResources.FirstOrDefault(r => !r.HasSheetCondition || r.TargetSheetVariationId == sheet)?.Row;
                if (voice == 1) Sound("Voice", Format("{0:D4}/snd_bgm_live_{0:D4}_vo", music.Value), row);
                else if (voice == 2)
                {
                    // RegisterSongCueSheet 0x494B950: permitted lead or zero; commentary
                    // variant selected by native settings/randomness outside this pure helper.
                    int? lead = PermittedLead(row);
                    if (!context.CommentaryVariationId.HasValue) Need(row, "Supply CommentaryVariationId; do not guess voice_01.");
                    if (lead.HasValue && context.CommentaryVariationId.HasValue)
                        Sound("Voice", Format("{0:D4}/snd_bgm_live_{0:D4}_vo_{1:D4}_{2:D2}", music.Value, lead.Value, context.CommentaryVariationId.Value), row);
                }
                else Unsupported(row, "Unknown VoiceResource mode " + voice + ".");
            }

            void AdditionalResources()
            {
                // SetData 0x4962EE0; ResourcePath 0x52B1650/0x52B0090/0x52B1460/
                // 0x52B0BF0/0x52B0A00/0x52D4210. Projector kind=1 is mirror BALL.
                var projectors = new Dictionary<string, LiveSettingRow>(StringComparer.Ordinal);
                bool numericMirrors = data.OfKind(LiveSettingKind.MirrorScanLightMaterial)
                    .Any(r => { int v; return LiveSettingsParser.TryInt(r.String(0), out v); });
                foreach (var row in data.Rows)
                {
                    if (!Valid(row)) continue;
                    switch (row.Kind)
                    {
                        case LiveSettingKind.UVMovie:
                            if (row.String(0).Length == 0) break;
                            // LiveMovieLibrary.BuildSlots applies the exact LoadCondition
                            // (Never/Always/CharaDress) and PlayCondition (NoLight/Light), plus
                            // quality-specific atlas substitution. This is the dependency only.
                            Resource("UVMovie", Format("Live/UVMovie/{0}/{0}", row.String(0)), row);
                            break;
                        case LiveSettingKind.MirrorScanLightMaterial:
                            int id;
                            if (LiveSettingsParser.TryInt(row.String(0), out id))
                                Resource("MirrorScanLightTexture", Format("3d/Env/Live/Common/MirrorScanLight/Textures/tex_env_live_cmn_mslight{0:000}", id), row);
                            else if (!numericMirrors)
                                Resource("MirrorScanLightTexture", Format("3d/Env/Live/Common/MirrorScanLight/Textures/tex_env_live_cmn_mslight_{0}", row.String(0)), row);
                            // Native uses the numeric list when nonempty, otherwise names.
                            break;
                        case LiveSettingKind.AudienceAnimation:
                            Resource("AudienceAnimation", "3d/Env/Live/Common/Cyalume_audience/Motions/" + row.String(0), row);
                            break;
                        case LiveSettingKind.ProjectorTexture:
                            if (row.Integer(2) != 0 && row.Integer(2) != 1)
                            { Unsupported(row, "Unknown projector texture kind " + row.Integer(2) + "."); break; }
                            projectors[row.Integer(2) + "/" + row.Integer(1)] = row;
                            break;
                    }
                }
                foreach (var row in projectors.Values.OrderBy(r => r.LineNumber))
                    Resource("ProjectorTexture", "3d/Env/Live/Common/" + (row.Integer(2) == 1 ? "ProjectorMirrorBall/" : "Projector/") + row.String(0), row);
            }

            void ExtraResources()
            {
                var row = data.ExtraResourceRow;
                if (!Valid(row)) return;
                // RegisterDownloadExtraResource 0x4948560; literal tokens decoded from matching
                // v29 GameAssembly_rebased_fresh.dll + global-metadata.dat. Cross-checked v31
                // string indices 24025,24224,24304,23820,24322,18693 (not arbitrary filenames).
                switch (data.ExtraResourceId)
                {
                    case 0: break;
                    case 1:
                        Resource("ChampionsText", "UIAnimation/FlashCombine/Action/Champions/fa_champions_live_text00", row);
                        Resource("ChampionsJacket", Format("Live/Image/{0:0000}/tex_live_image_{0:0000}_champions_jacket", musicId), row);
                        if (!context.ChampionsResourceId.HasValue) Need(row, "Champions requires the authored resource id.");
                        else
                        {
                            Resource("ChampionsLogo", context.ChampionsResourceId > 0 ? "Live/Image/Champions/tex_championslive_logo_13" :
                                Format("Live/Image/{0:0000}/tex_live_image_{0:0000}_champions_logo", musicId), row);
                            Resource("ChampionsRaceName", Format("Live/Image/Champions/tex_championslive_racename_{0:D2}", context.ChampionsResourceId.Value), row);
                        }
                        if (!context.ChampionsYear.HasValue) Need(row, "Champions requires the authored year.");
                        else
                        {
                            // GetChampionsRaceYearTexturePath 0x493EBA0: native epoch year - 2022.
                            int year = context.ChampionsYear.Value - 2022;
                            Resource("ChampionsYear", Format("Live/Image/Champions/tex_championslive_year_{0:D2}", year), row);
                            Resource("ChampionsYearLarge", Format("Live/Image/Champions/tex_championslive_year_l_{0:D2}", year), row);
                        }
                        break;
                    case 2:
                        Resource("LegendCatchcopy", "UIAnimation/FlashCombine/Action/SingleMode/Legend/fa_singlemode_legend_live_catchcopy00", row);
                        int? lead = PermittedLead(row); // TryGetLegendCatchCopyImagePath 0x4951690.
                        if (lead.HasValue) Resource("LegendCatchcopyImage", Format("Single/ScenarioLegend/Live/tex_singlelegend_live_catchcopy{0:D4}", lead.Value), row);
                        break;
                    case 3:
                        Resource("PioneerNotice", "UIAnimation/FlashCombine/Action/SingleMode/Pioneer/fa_singlemode_pioneer_notice_window00", row); break;
                    case 4:
                        Resource("OnsenYukoma", "UIAnimation/Flash/SingleMode/Onsen/pf_fl_singlemode_onsen_live_yukoma00", row); break;
                    case 5:
                        Resource("RamenRetsuden", "UIAnimation/FlashCombine/Action/SingleMode/Ramen/fa_singlemode_ramen_live_retsuden00", row);
                        // Native RegisterDownloadExtraResource explicitly iterates 0 <= i < 7.
                        for (int i = 0; i < 7; i++) Resource("RamenFontMask", Format("Single/ScenarioRamen/utx_txt_live_fontmask_{0:D2}", i), row);
                        break;
                    default: Unsupported(row, "Unknown ExtraResource selector " + data.ExtraResourceId + "; not a basename."); break;
                }
            }
        }
    }
}
