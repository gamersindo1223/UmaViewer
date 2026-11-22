using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AnimateToUnity
{
    /// <summary>Local-only bundle leases. Never touches FilePath (which may download), shared materials, or manager ownership.</summary>
    public sealed class AnLocalAssets : IDisposable
    {
        readonly IReadOnlyDictionary<string, UmaDatabaseEntry> assets;
        readonly Dictionary<string, UmaDatabaseEntry> normalized = new Dictionary<string, UmaDatabaseEntry>(StringComparer.OrdinalIgnoreCase);
        readonly Dictionary<string, AssetBundle> loaded = new Dictionary<string, AssetBundle>(StringComparer.Ordinal);
        sealed class Lease
        {
            public AssetBundle Bundle;
            public Stream Stream;
            public int References;
        }
        // Two transactional previews can overlap during preparation. A native bundle must
        // be loaded once, and the previous preview must not unload the candidate's textures.
        static readonly Dictionary<string, Lease> shared = new Dictionary<string, Lease>(StringComparer.Ordinal);
        readonly List<string> owned = new List<string>();
        readonly HashSet<string> visiting = new HashSet<string>(StringComparer.Ordinal);
        bool disposed;

        public AnLocalAssets(IReadOnlyDictionary<string, UmaDatabaseEntry> assets)
        {
            this.assets = assets ?? throw new ArgumentNullException(nameof(assets));
            foreach (var pair in assets)
            {
                if (pair.Value == null) continue;
                string name = Normalize(pair.Key);
                if (normalized.TryGetValue(name, out var previous) && previous != pair.Value) normalized[name] = null;
                else if (!normalized.ContainsKey(name)) normalized.Add(name, pair.Value);
            }
        }
        static string Normalize(string path) => (path ?? "").Replace((char)92, (char)47).Trim((char)47);
        public UmaDatabaseEntry Resolve(string path)
        {
            if (assets.TryGetValue(path, out var exact) && exact != null) return exact;
            if (!normalized.TryGetValue(Normalize(path), out var entry) || entry == null)
                throw new FileNotFoundException("Native banner resource is missing/ambiguous in the asset index: " + path);
            return entry;
        }
        public bool TryResolve(string path, out UmaDatabaseEntry entry)
        {
            if (assets.TryGetValue(path, out entry) && entry != null) return true;
            return normalized.TryGetValue(Normalize(path), out entry) && entry != null;
        }
        public void Preflight(UmaDatabaseEntry entry) => Preflight(entry, new HashSet<string>(StringComparer.Ordinal));
        void Preflight(UmaDatabaseEntry entry, HashSet<string> checkedNames)
        {
            if (!checkedNames.Add(entry.Name)) return;
            if (UmaAssetManager.instance != null && UmaAssetManager.Exist(entry)) return;
            if (!File.Exists(entry.Path)) throw new FileNotFoundException("Native banner resource is not local: " + entry.Name, entry.Path);
            foreach (string name in (entry.Prerequisites ?? "").Split(';'))
                if (!string.IsNullOrWhiteSpace(name)) Preflight(Resolve(name), checkedNames);
        }
        public AssetBundle Load(UmaDatabaseEntry entry)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnLocalAssets));
            if (loaded.TryGetValue(entry.Name, out var bundle)) return bundle;
            if (UmaAssetManager.instance != null && UmaAssetManager.Exist(entry))
            { bundle = UmaAssetManager.Get(entry); loaded.Add(entry.Name, bundle); return bundle; }
            Preflight(entry);
            if (!entry.IsAssetBundle) throw new InvalidDataException("Resource is not a bundle: " + entry.Name);
            if (!visiting.Add(entry.Name)) throw new InvalidDataException("Cyclic native bundle prerequisites: " + entry.Name);
            Stream stream = null;
            try
            {
                foreach (string name in (entry.Prerequisites ?? "").Split(';'))
                    if (!string.IsNullOrWhiteSpace(name)) Load(Resolve(name));
                string leaseKey = entry.Path;
                if (shared.TryGetValue(leaseKey, out var lease) && lease.Bundle != null)
                {
                    lease.References++;
                    bundle = lease.Bundle;
                }
                else
                {
                    if (entry.IsEncrypted)
                    {
                        stream = new UmaAssetBundleStream(entry.Path, entry.FKey);
                        bundle = AssetBundle.LoadFromStream(stream);
                    }
                    else bundle = AssetBundle.LoadFromFile(entry.Path);
                    if (bundle == null) throw new InvalidDataException("Native banner bundle could not be opened: " + entry.Name);
                    shared[leaseKey] = new Lease { Bundle = bundle, Stream = stream, References = 1 };
                    stream = null;
                }
                loaded.Add(entry.Name, bundle); owned.Add(leaseKey);
                return bundle;
            }
            finally { stream?.Dispose(); visiting.Remove(entry.Name); }
        }
        public T Single<T>(UmaDatabaseEntry entry) where T : UnityEngine.Object
        {
            T[] objects = Load(entry).LoadAllAssets<T>();
            if (objects.Length != 1) throw new InvalidDataException("Expected one " + typeof(T).Name + " in " + entry.Name + ", got " + objects.Length);
            return objects[0];
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            for (int i = owned.Count - 1; i >= 0; i--)
            {
                if (!shared.TryGetValue(owned[i], out var lease)) continue;
                if (--lease.References > 0) continue;
                if (lease.Bundle != null) lease.Bundle.Unload(true);
                lease.Stream?.Dispose();
                shared.Remove(owned[i]);
            }
            owned.Clear(); loaded.Clear();
        }
    }
}
