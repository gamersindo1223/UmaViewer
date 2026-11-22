using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Gallop.Live
{
    // Director.LoadCharacter0x4D6CB59 -> UpdateShadowSettingData0x4D3C980 ->
    // CharaEffectInfo.GetResourcePaths0x4D72170. This is not PropsManager's shadow list.
    public sealed class LiveNativeCharacterShadowPlan
    {
        public enum Admission { Unspecified, NativeDefault, Authored, AuthoredEmpty }
        public sealed class Entry
        {
            public int EffectIndex { get; }
            public int AuthoredIndex { get; }
            public string AuthoredName { get; }
            public string ResourcePath { get; }
            public LiveResourceLocation Location { get; }
            internal Entry(int effect, int index, string name, string path, LiveResourceLocation location)
            { EffectIndex = effect; AuthoredIndex = index; AuthoredName = name; ResourcePath = path; Location = location; }
        }
        public const string NativePathFormat = "3d/Env/Live/Common/Shadow/pfb_env_live_cmn_shadow{0}";
        public const string NativeDefaultName = "000";
        public const int NativeRenderQueue = 3005; // Direct store0x4D3C9E6; not a quality/content guess.
        public Admission Mode { get; }
        public IReadOnlyList<Entry> Entries { get; }
        public IReadOnlyList<string> RequiredAssetKeys { get; }
        public bool HasShadows => Entries.Count != 0;
        LiveNativeCharacterShadowPlan(Admission admission, List<Entry> entries, List<string> closure)
        { Mode = admission; Entries = entries.AsReadOnly(); RequiredAssetKeys = closure.AsReadOnly(); }

        public static LiveNativeCharacterShadowPlan Resolve(IReadOnlyList<string> shadowPrefabNames,
            IReadOnlyDictionary<string, UmaDatabaseEntry> catalog, IEnumerable<LiveResourceBinding> explicitBindings = null)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            var entries = new List<Entry>(); var closure = new List<string>();
            // A null array does NOT set the struct's defaultName. An empty nonnull array
            // does, and selects000. A populated array containing only blank entries selects
            // nothing. Do not normalize these three native cases to an arbitrary empty/default.
            if (shadowPrefabNames == null) return new LiveNativeCharacterShadowPlan(Admission.Unspecified, entries, closure);
            var names = shadowPrefabNames.Count == 0 ? new[] { NativeDefaultName } : shadowPrefabNames.ToArray();
            var index = new LiveResourceIndex(catalog.Keys, explicitBindings);
            foreach (var item in names.Select((name, ordinal) => new { name, ordinal }))
            {
                if (string.IsNullOrEmpty(item.name)) continue;
                string path = string.Format(CultureInfo.InvariantCulture, NativePathFormat, item.name);
                var resolution = index.Resolve(path);
                if (resolution.Status != LiveResourceStatus.Found)
                    throw new FileNotFoundException("Native character shadow " + resolution.Status + ": " + path);
                RequireAsset(catalog, resolution.Location.CatalogKey, false);
                entries.Add(new Entry(entries.Count, shadowPrefabNames.Count == 0 ? -1 : item.ordinal,
                    item.name, path, resolution.Location));
            }
            var seen = new HashSet<string>(StringComparer.Ordinal); var active = new HashSet<string>(StringComparer.Ordinal);
            Action<string> visit = null;
            visit = key =>
            {
                if (active.Contains(key)) throw new InvalidDataException("Cyclic native shadow prerequisite: " + key);
                if (!seen.Add(key)) return;
                var asset = RequireAsset(catalog, key, true); closure.Add(key); active.Add(key);
                foreach (string child in (asset.Prerequisites ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) visit(child);
                active.Remove(key);
            };
            foreach (var item in entries) visit(item.Location.CatalogKey);
            return new LiveNativeCharacterShadowPlan(shadowPrefabNames.Count == 0 ? Admission.NativeDefault
                : entries.Count == 0 ? Admission.AuthoredEmpty : Admission.Authored, entries, closure);
        }
        static UmaDatabaseEntry RequireAsset(IReadOnlyDictionary<string, UmaDatabaseEntry> assets, string key, bool dependency)
        {
            if (key == null || !assets.TryGetValue(key, out var asset) || asset == null || asset.Name != key
                || (asset.Type != UmaFileType._3d_cutt && (!dependency || asset.Type != UmaFileType.shader)))
                throw new InvalidDataException("Invalid exact native character shadow catalog entry: " + key);
            return asset;
        }
    }
}
