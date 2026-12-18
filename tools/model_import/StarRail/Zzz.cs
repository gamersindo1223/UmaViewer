// Adapted from the supplied ZZZModelExtractor/Program.cs (SHA-256 1cbc589f47b1aab89995871a9f4b318503ca2fdc4b4d45f15e135010145e1d68).
// Reuse the Unity GMDL writer. Never invoke the FBX app or load animation clips.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AnimeStudio;
using K4os.Hash.xxHash;
using Newtonsoft.Json.Linq;

namespace UmaViewer.Import.StarRail;

internal static class Zzz
{
    internal static void Extract(string gameDir, string catalog, string id, string output)
    {
        var clock = Stopwatch.StartNew();
        var local = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "ZZZ"));
        if (!catalog.Equals(Path.Combine(local, "zzz.json"), StringComparison.OrdinalIgnoreCase) ||
            !Regex.IsMatch(id, @"\AAvatar_(Male|Female)_Size\d+_[A-Za-z0-9]+_Model\z") || new FileInfo(catalog).Length > 2 << 20)
            throw new InvalidDataException();
        var data = JObject.Parse(File.ReadAllText(catalog));
        if ((string)data["game"] != "zzz" || (int)data["formatVersion"] != 1) throw new InvalidDataException();
        var row = data["models"].Single(m => (string)m["id"] == id && (string)m["category"] == "character");
        var pathId = (long)row["pathId"];
        var streaming = Path.Combine(gameDir, "ZenlessZoneZero_Data", "StreamingAssets");
        var blocks = Program.CheckPath(Path.Combine(streaming, "Blocks"));
        string Block(string name)
        {
            if (!Regex.IsMatch(name, @"\A\d+\.blk\z")) throw new InvalidDataException();
            return Program.CheckPath(Path.Combine(blocks, name));
        }
        var file = Block((string)row["block"]);
        var map = Program.CheckPath(Path.Combine(local, "zzz.bin"));
        using (var br = new BinaryReader(File.OpenRead(map)))
            if (!br.ReadString().Equals(blocks, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException();
        Directory.CreateDirectory(output);
        Environment.CurrentDirectory = output;
        Logger.Flags = LoggerEvent.None;
        var game = GameManager.GetGame("ZZZ") ?? throw new InvalidDataException();
        Program.Stage = "ZZZ dependency map";
        if (!AssetsHelper.LoadCABMap(map)) throw new InvalidDataException();
        ConfigureTypeFlags();
        Animator Find(AssetsManager reader) => reader.assetsFileList.SelectMany(f => f.Objects).OfType<Animator>()
            .First(a => a.m_PathID == pathId && a.Name == id && a.m_HasTransformHierarchy);
        var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var cabs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var needed = new Dictionary<string, string>(StringComparer.Ordinal);
        var probe = new AssetsManager { Game = game, ResolveDependencies = false };
        try
        {
            Program.Stage = "ZZZ selected animator";
            probe.LoadFiles(new[] { file }, mergeSplitAssets: false);
            var animator = Find(probe);
            if (!animator.m_GameObject.TryGet(out var root)) throw new InvalidDataException();
            cabs.Add(animator.assetsFile.fileName);
            if (!AssetsHelper.TryGetCABLocation(animator.assetsFile.fileName, out _, out _)) files.Add(file);
            foreach (var ext in animator.assetsFile.m_Externals) cabs.Add(ext.fileName);
            var children = new List<string>();
            var lod = new Dictionary<string, string>();
            CollectNullMeshChildren(root.m_Transform, children, lod);
            if (children.Count > 0)
            {
                Program.Stage = "ZZZ LOD index";
                var master = FindIndexBlock(Program.CheckPath(Path.Combine(streaming, "res_version")), blocks);
                var lookup = LoadMasterAssetIndex(Block(Path.GetFileName(master)), blocks, game);
                bool Resolve(string child, string path)
                {
                    if (path == null || !TryLookupBlock(path, lookup, blocks, out var meshFile)) return false;
                    files.Add(Block(Path.GetFileName(meshFile)));
                    needed[child] = Path.GetFileNameWithoutExtension(path);
                    return true;
                }
                var missing = children.ToHashSet(StringComparer.Ordinal);
                foreach (var child in children.Distinct())
                {
                    string PathFor(string model) => $"Assets/OriginalResRepos/ART/DiscreteMeshAssets/{model}/SeparateMesh_{model}_{child}.mesh";
                    if (Resolve(child, lod.GetValueOrDefault(child)) || Resolve(child, PathFor(id)) || Resolve(child, PathFor(id[..^6])))
                        missing.Remove(child);
                }
                // Some _Model prefabs store LOD paths only on their UI or city companion.
                foreach (string other in row["companions"].Values<string>().Take(4))
                {
                    if (missing.Count == 0) break;
                    var companion = new AssetsManager { Game = game, ResolveDependencies = false };
                    try
                    {
                        companion.LoadFiles(new[] { Block(other) }, mergeSplitAssets: false);
                        foreach (var mb in companion.assetsFileList.SelectMany(f => f.Objects).OfType<MonoBehaviour>())
                            if (mb.Name == "NapLodController" && mb.m_GameObject.TryGet(out var go) && missing.Contains(go.Name) &&
                                Resolve(go.Name, ExtractLod0MeshPath(mb))) missing.Remove(go.Name);
                    }
                    finally { companion.Clear(); }
                }
                Console.WriteLine($"LOD: {children.Count} targets, {needed.Count} resolved, {lookup.Count} catalog paths, {files.Count} blocks");
            }
        }
        finally { probe.Clear(); }

        // Expanding whole blocks pulls in unrelated scenes. Follow only this Animator's CAB graph,
        // retaining whole-file reads for the separate LOD blocks identified by the asset index.
        Program.Stage = "ZZZ character dependencies";
        AssetsHelper.AddCABOffsetsFast(files, cabs);
        foreach (var cab in cabs)
            if (AssetsHelper.TryGetCABLocation(cab, out var path, out _)) files.Add(Block(Path.GetFileName(path)));
        var reader = new AssetsManager { Game = game, ResolveDependencies = false };
        try
        {
            Program.Stage = "ZZZ load character";
            reader.LoadFiles(files.ToArray(), mergeSplitAssets: false);
            var animator = Find(reader);
            if (!animator.m_GameObject.TryGet(out var root) || root.Name != id) throw new InvalidDataException();
            var meshes = reader.assetsFileList.SelectMany(f => f.Objects).OfType<Mesh>().ToLookup(m => m.m_Name);
            void Attach(Transform t)
            {
                if (t.m_GameObject.TryGet(out var go) && needed.TryGetValue(go.Name, out var name))
                {
                    var mesh = meshes[name].Single();
                    var ptr = new PPtr<Mesh>(0, mesh.m_PathID, mesh.assetsFile);
                    if (go.m_SkinnedMeshRenderer?.m_Mesh.IsNull == true) go.m_SkinnedMeshRenderer.m_Mesh = ptr;
                    if (go.m_MeshFilter?.m_Mesh.IsNull == true) go.m_MeshFilter.m_Mesh = ptr;
                }
                foreach (var child in t.m_Children) if (child.TryGet(out var bone)) Attach(bone);
            }
            Program.Stage = "ZZZ LOD binding";
            Attach(root.m_Transform);
            var entry = new CatalogEntry { Id = id, Name = (string)row["name"], Category = "character", Container = id };
            ModelExtractor.ExportRoot(entry, root, null, output, clock, "zzz");
        }
        finally { reader.Clear(); }
    }

    static void CollectNullMeshChildren(Transform t, List<string> nullMeshChildren, Dictionary<string, string> lodPaths)
    {
        if (t == null) return;
        if (t.m_GameObject.TryGet(out var g))
        {
            bool needsMesh = (g.m_SkinnedMeshRenderer != null && g.m_SkinnedMeshRenderer.m_Mesh.IsNull)
                          || (g.m_MeshFilter != null && g.m_MeshFilter.m_Mesh.IsNull);
            if (needsMesh)
            {
                nullMeshChildren.Add(g.Name);
                foreach (var compPtr in g.m_Components)
                {
                    if (compPtr.TryGet<MonoBehaviour>(out var mb) && mb.Name == "NapLodController")
                    {
                        var p = ExtractLod0MeshPath(mb);
                        if (p != null) lodPaths[g.Name] = p;
                    }
                }
            }
        }
        foreach (var c in t.m_Children)
            if (c.TryGet(out var ct))
                CollectNullMeshChildren(ct, nullMeshChildren, lodPaths);
    }

    static string ExtractLod0MeshPath(MonoBehaviour mb)
    {
        var raw = mb.GetRawData();
        if (raw == null || raw.Length == 0) return null;
        var ascii = Encoding.UTF8.GetString(raw);
        var matches = Regex.Matches(ascii, @"Assets/[A-Za-z0-9_/\.-]+\.mesh");
        if (matches.Count == 0) return null;
        foreach (Match m in matches)
        {
            if (!Regex.IsMatch(m.Value, @"_LOD[1-9]\.mesh$", RegexOptions.IgnoreCase))
                return m.Value;
        }
        return matches[0].Value;
    }

    static bool TryLookupBlock(string assetPath, Dictionary<ulong, ulong> hashToBlock, string blocksDir, out string blkPath)
    {
        blkPath = null;
        var hasher = new XXH64(0);
        hasher.Update(Encoding.UTF8.GetBytes(assetPath.ToLowerInvariant()));
        ulong h = hasher.Digest();
        if (hashToBlock.TryGetValue(h, out var blkId))
        {
            var candidate = Path.Combine(blocksDir, $"{blkId}.blk");
            if (File.Exists(candidate))
            {
                blkPath = candidate;
                return true;
            }
        }
        return false;
    }

    static string FindIndexBlock(string resVersionPath, string blocksDir)
    {
        if (File.Exists(resVersionPath))
        {
            var root = JObject.Parse(File.ReadAllText(resVersionPath));
            var files = root["files"] as JArray;
            if (files != null)
            {
                // ZZZ's master NapAssetBundleIndexAsset block is the single Blocks/*.blk entry without "tags"
                foreach (var item in files.Reverse())
                {
                    var remoteName = item["remoteName"]?.ToString() ?? "";
                    var tags = item["tags"] as JArray;
                    if (remoteName.StartsWith("Blocks/", StringComparison.OrdinalIgnoreCase)
                        && !remoteName.StartsWith("Blocks/Data/", StringComparison.OrdinalIgnoreCase)
                        && (tags == null || tags.Count == 0))
                    {
                        var candidate = Path.Combine(blocksDir, Path.GetFileName(remoteName));
                        if (File.Exists(candidate))
                            return candidate;
                    }
                }
            }
        }
        throw new FileNotFoundException($"Could not auto-detect master NapAssetBundleIndexAsset .blk from {resVersionPath}");
    }

    static Dictionary<ulong, ulong> LoadMasterAssetIndex(string indexBlkPath, string blocksDir, Game game)
    {
        var amIdx = new AssetsManager { Game = game, SkipProcess = true, ResolveDependencies = false };
        amIdx.LoadFiles(indexBlkPath);

        byte[] indexRaw = null;
        foreach (var af in amIdx.assetsFileList)
        {
            foreach (var info in af.m_Objects)
            {
                if (info.classID == 6776977) // NapAssetBundleIndexAsset
                {
                    if (info.byteSize > 256 << 20) throw new InvalidDataException();
                    var or = new ObjectReader(af.reader, af, info, game);
                    or.Reset();
                    indexRaw = or.ReadBytes((int)info.byteSize);
                    break;
                }
            }
            if (indexRaw != null) break;
        }
        amIdx.Clear();

        if (indexRaw == null)
            throw new InvalidDataException($"NapAssetBundleIndexAsset (classID 6776977) not found in {indexBlkPath}");

        using var ms = new MemoryStream(indexRaw);
        using var br = new BinaryReader(ms);

        int nlen = br.ReadInt32();
        ms.Position += nlen;
        int rem = (int)(ms.Position % 4);
        if (rem != 0) ms.Position += 4 - rem;

        int assetCnt = br.ReadInt32();
        if (assetCnt <= 0 || assetCnt > (ms.Length - ms.Position) / 12) throw new InvalidDataException();
        var assets = new (uint bundle, ulong pathHash)[assetCnt];
        for (int i = 0; i < assetCnt; i++)
            assets[i] = (br.ReadUInt32(), br.ReadUInt64());

        int bundleCnt = br.ReadInt32();
        if (bundleCnt <= 0 || bundleCnt > (ms.Length - ms.Position) / 32) throw new InvalidDataException();
        long bundleStart = ms.Position;

        // Auto-detect IndexBundleRef struct stride (44 bytes in current ZZZ, 36 bytes in older ZZZ)
        // by verifying that the parsed block table starts with real .blk filenames in blocksDir.
        int detectedStride = -1;
        foreach (int stride in new[] { 44, 36, 40, 48, 32, 52 })
        {
            long blockCntPos = bundleStart + (long)bundleCnt * stride;
            if (blockCntPos + 4 > indexRaw.Length) continue;
            ms.Position = blockCntPos;
            int candBlockCnt = br.ReadInt32();
            if (candBlockCnt <= 0 || candBlockCnt > 200_000) continue;
            if (blockCntPos + 4 + (long)candBlockCnt * 9 > indexRaw.Length) continue;

            int verifyCount = Math.Min(5, candBlockCnt);
            int hits = 0;
            for (int v = 0; v < verifyCount; v++)
            {
                ulong blkId = br.ReadUInt64();
                byte loc = br.ReadByte();
                if (loc <= 16 && File.Exists(Path.Combine(blocksDir, $"{blkId}.blk")))
                    hits++;
            }
            if (hits >= Math.Min(3, verifyCount))
            {
                detectedStride = stride;
                break;
            }
        }
        if (detectedStride < 0)
            throw new InvalidDataException("Unable to detect IndexBundleRef stride in NapAssetBundleIndexAsset.");

        ms.Position = bundleStart;
        var bundleBlockIdx = new uint[bundleCnt];
        for (int i = 0; i < bundleCnt; i++)
        {
            long p = ms.Position;
            bundleBlockIdx[i] = br.ReadUInt32();
            ms.Position = p + detectedStride;
        }

        int blockCnt = br.ReadInt32();
        var blocks = new ulong[blockCnt];
        for (int i = 0; i < blockCnt; i++)
        {
            blocks[i] = br.ReadUInt64();
            br.ReadByte(); // location
        }

        var map = new Dictionary<ulong, ulong>(assetCnt);
        for (int i = 0; i < assetCnt; i++)
        {
            uint bIdx = assets[i].bundle;
            if (bIdx < bundleCnt)
            {
                uint blkIdx = bundleBlockIdx[bIdx];
                if (blkIdx < blockCnt)
                    map[assets[i].pathHash] = blocks[blkIdx];
            }
        }
        return map;
    }

    static void ConfigureTypeFlags()
    {
        // AnimationClip intentionally disabled to avoid ACL.ZZZV2 native crash (0xC0000005)
        TypeFlags.SetTypes(new Dictionary<ClassIDType, (bool, bool)> {
            { ClassIDType.Animator, (true, true) },
            { ClassIDType.AssetBundle, (true, false) },
            { ClassIDType.Avatar, (true, false) },
            { ClassIDType.GameObject, (true, false) },
            { ClassIDType.IndexObject, (true, false) },
            { ClassIDType.Material, (true, false) },
            { ClassIDType.Mesh, (true, false) },
            { ClassIDType.MeshFilter, (true, false) },
            { ClassIDType.MeshRenderer, (true, false) },
            { ClassIDType.MonoBehaviour, (true, false) },
            { ClassIDType.MonoScript, (true, false) },
            { ClassIDType.RectTransform, (true, false) },
            { ClassIDType.Shader, (true, false) },
            { ClassIDType.SkinnedMeshRenderer, (true, false) },
            { ClassIDType.Texture2D, (true, false) },
            { ClassIDType.Transform, (true, false) },
        });
    }
}
