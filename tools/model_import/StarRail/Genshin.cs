// Direct Genshin Impact (Blb3) package indexer and GMDL v1 character extractor using AnimeStudio.dll (--game GI).
// Never load AnimationClip or invoke external FBX/CLI apps.
using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AnimeStudio;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace UmaViewer.Import.StarRail;

internal static class Genshin
{
    private const string UnityVersion = "2017.4.30f1";

    private static readonly Regex PlayableBodyRegex = new(
        @"\AAvatar_(?:Girl|Lady|Boy|Male|Loli)_(?:Sword|Claymore|Pole|Bow|Catalyst)_([A-Za-z0-9]+)\z",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Regex ExcludeNameRegex = new(
        @"(?:RP\d+|Pre|LittleIdol|Test|Trial|Npc|Monster|Weapon|Gadget|Effect|Eff|Cutscene|Preview|Chibi|Mini|Puchi|Petit|Dummy|Clone|LOD[1-9])\z",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private static readonly Dictionary<string, string> KnownNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Alhatham"] = "Alhaitham",
        ["Ambor"] = "Amber",
        ["Ayaka"] = "Kamisato Ayaka",
        ["Ayato"] = "Kamisato Ayato",
        ["Baizhuer"] = "Baizhu",
        ["Feiyan"] = "Yanfei",
        ["Heizo"] = "Shikanoin Heizou",
        ["Hutao"] = "Hu Tao",
        ["Itto"] = "Arataki Itto",
        ["Kazuha"] = "Kaedehara Kazuha",
        ["Kokomi"] = "Sangonomiya Kokomi",
        ["Liney"] = "Lyney",
        ["Liuyun"] = "Xianyun",
        ["Momoka"] = "Kirara",
        ["Noel"] = "Noelle",
        ["PlayerBoy"] = "Aether",
        ["PlayerGirl"] = "Lumine",
        ["Qin"] = "Jean",
        ["Sara"] = "Kujou Sara",
        ["Shinobu"] = "Kuki Shinobu",
        ["Shougun"] = "Raiden Shogun",
        ["Tohma"] = "Thoma",
        ["Yae"] = "Yae Miko",
        ["Yunjin"] = "Yun Jin",
    };

    internal static string ResolveDataRoot(string gameDir)
    {
        foreach (string sub in new[] { "GenshinImpact_Data", "YuanShen_Data" })
        {
            string candidate = Path.Combine(gameDir, sub);
            if (Directory.Exists(candidate)) return Program.CheckPath(candidate);
        }
        if (Directory.Exists(Path.Combine(gameDir, "StreamingAssets", "AssetBundles", "blocks")))
            return Program.CheckPath(gameDir);
        throw new DirectoryNotFoundException("GenshinImpact_Data or YuanShen_Data not found.");
    }

    internal static string ResolveBlocksRoot(string gameDir)
    {
        string dataRoot = ResolveDataRoot(gameDir);
        string blocks = Path.Combine(dataRoot, "StreamingAssets", "AssetBundles", "blocks");
        if (!Directory.Exists(blocks))
            throw new DirectoryNotFoundException("AssetBundles/blocks directory not found.");
        return Program.CheckPath(Path.TrimEndingDirectorySeparator(Path.GetFullPath(blocks)));
    }

    private sealed class CabEntry
    {
        public string Path;
        public long Offset;
        public List<string> Dependencies;
    }

    private sealed class AvatarCandidate
    {
        public string Id;
        public string Name;
        public string Block;
        public long Offset;
        public string Cab;
        public long PathId;
        public int SkinnedCount;
        public int TransformCount;
        public bool HasTransformHierarchy;
    }

    private readonly struct BlockInfo
    {
        public readonly uint CompressedSize;
        public readonly uint UncompressedSize;
        public readonly CompressionType Compression;
        public BlockInfo(uint c, uint u, CompressionType comp)
        {
            CompressedSize = c;
            UncompressedSize = u;
            Compression = comp;
        }
    }

    private readonly struct NodeInfo
    {
        public readonly int Offset;
        public readonly int Size;
        public readonly string Path;
        public NodeInfo(int o, int s, string p)
        {
            Offset = o;
            Size = s;
            Path = p;
        }
    }

    internal static void BuildCatalog(string gameDir, string outDir, bool dumpAllAvatars = false)
    {
        var clock = Stopwatch.StartNew();
        Program.Stage = "Genshin paths";
        string dataRoot = ResolveDataRoot(gameDir);
        string streaming = Path.Combine(dataRoot, "StreamingAssets");
        string blocksRoot = ResolveBlocksRoot(gameDir);

        var blkFiles = CollectResourceBlocks(streaming, blocksRoot);
        if (blkFiles.Count == 0)
            throw new FileNotFoundException("No Genshin .blk files found.");

        Program.Stage = "Genshin Blb3 init";
        Logger.Flags = LoggerEvent.None;
        var game = GameManager.GetGame("GI") ?? throw new InvalidDataException("Missing AnimeStudio GI profile.");
        BlbUtils.InitKeys(CryptoHelper.Blb3RC4Key, CryptoHelper.Blb3SBox, CryptoHelper.Blb3ShiftRow, CryptoHelper.Blb3Key, CryptoHelper.Blb3Mul);

        var cabMap = new ConcurrentDictionary<string, CabEntry>(StringComparer.OrdinalIgnoreCase);
        var avatars = new ConcurrentBag<AvatarCandidate>();
        var allAvatarNames = dumpAllAvatars ? new ConcurrentBag<string>() : null;
        int processed = 0;
        int totalChunks = 0;
        int errors = 0;

        Program.Stage = "Genshin block scan";
        int workers = Math.Clamp(Environment.ProcessorCount, 2, 16);
        var opts = new ParallelOptions { MaxDegreeOfParallelism = workers };

        Parallel.ForEach(blkFiles, opts, () => new AssetsManager
        {
            Game = game,
            SkipProcess = true,
            ResolveDependencies = false,
            Silent = true,
            SpecifyUnityVersion = UnityVersion,
        }, (blkPath, _, localAm) =>
        {
            try
            {
                int chunks = ScanBlkFile(blkPath, blocksRoot, game, localAm, cabMap, avatars, allAvatarNames);
                Interlocked.Add(ref totalChunks, chunks);
            }
            catch
            {
                Interlocked.Increment(ref errors);
            }
            int done = Interlocked.Increment(ref processed);
            if (done % 250 == 0 || done == blkFiles.Count)
                Console.WriteLine($"[Genshin] Scanned {done}/{blkFiles.Count} blocks ({cabMap.Count:N0} CABs, {avatars.Count} avatar hits) in {clock.Elapsed.TotalSeconds:F1}s");
            return localAm;
        }, localAm => localAm.Clear());

        Program.Stage = "Genshin catalog filter";
        Directory.CreateDirectory(outDir);
        Program.CheckPath(outDir);

        if (dumpAllAvatars && allAvatarNames != null)
        {
            var sortedAll = allAvatarNames.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToArray();
            File.WriteAllLines(Path.Combine(outDir, "all_avatars_debug.txt"), sortedAll);
            Console.WriteLine($"[Genshin] Wrote {sortedAll.Length} raw Avatar_* names to all_avatars_debug.txt");
        }

        // Preserve all valid candidates per playable Avatar ID so Extract can reject cutscene/glider clones.
        var grouped = new Dictionary<string, List<AvatarCandidate>>(StringComparer.OrdinalIgnoreCase);
        foreach (var cand in avatars)
        {
            if (!IsPlayableAvatarId(cand.Id)) continue;
            if (!cand.HasTransformHierarchy || cand.SkinnedCount <= 0 || cand.TransformCount < 20) continue;
            if (!grouped.TryGetValue(cand.Id, out var list))
                grouped[cand.Id] = list = new List<AvatarCandidate>();
            list.Add(cand);
        }
        if (grouped.Count == 0)
            throw new InvalidDataException("No playable Genshin characters matched installed blocks.");

        Program.Stage = "Genshin write CABMap";
        string mapPath = Path.Combine(outDir, "genshin.bin");
        string mapTmp = mapPath + ".tmp";
        var orderedCabs = cabMap.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase).ToArray();
        using (var fs = new FileStream(mapTmp, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 20))
        using (var bw = new BinaryWriter(fs, Encoding.UTF8))
        {
            bw.Write(blocksRoot);
            bw.Write(orderedCabs.Length);
            foreach (var kv in orderedCabs)
            {
                bw.Write(kv.Key);
                bw.Write(kv.Value.Path);
                bw.Write(kv.Value.Offset);
                var deps = kv.Value.Dependencies;
                bw.Write(deps.Count);
                for (int i = 0; i < deps.Count; i++) bw.Write(deps[i]);
            }
        }
        File.Move(mapTmp, mapPath, overwrite: true);

        Program.Stage = "Genshin write catalog";
        var modelsOut = new List<object>(grouped.Count);
        foreach (var id in grouped.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase))
        {
            var unique = grouped[id]
                .GroupBy(c => (c.Block, c.PathId))
                .Select(g => g.OrderByDescending(x => x.SkinnedCount).ThenByDescending(x => x.TransformCount).First())
                .OrderByDescending(c => c.SkinnedCount)
                .ThenByDescending(c => c.TransformCount)
                .ThenBy(c => c.Block, StringComparer.OrdinalIgnoreCase)
                .ToList();
            var primary = unique[0];
            modelsOut.Add(new
            {
                id = primary.Id,
                name = FormatDisplayName(primary.Id),
                category = "character",
                block = primary.Block,
                offset = primary.Offset,
                cab = primary.Cab,
                pathId = primary.PathId,
                hasAnimator = true,
                hasSkinnedMesh = true,
                skinnedCount = primary.SkinnedCount,
                boneCount = primary.TransformCount,
                candidates = unique.Select(c => new
                {
                    block = c.Block,
                    offset = c.Offset,
                    cab = c.Cab,
                    pathId = c.PathId,
                    skinnedCount = c.SkinnedCount,
                    boneCount = c.TransformCount,
                }).ToArray(),
            });
        }

        var doc = new
        {
            game = "genshin",
            formatVersion = 1,
            generatedAtUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
            totalBlocks = blkFiles.Count,
            totalCabs = orderedCabs.Length,
            models = modelsOut,
        };
        string catPath = Path.Combine(outDir, "genshin.json");
        string catTmp = catPath + ".tmp";
        File.WriteAllText(catTmp, JsonConvert.SerializeObject(doc, Formatting.Indented), new UTF8Encoding(false));
        File.Move(catTmp, catPath, overwrite: true);

        clock.Stop();
        Console.WriteLine($"[Genshin] Catalog built in {clock.Elapsed.TotalSeconds:F2}s: {modelsOut.Count} playable characters, {orderedCabs.Length:N0} CABs across {blkFiles.Count} blocks ({totalChunks:N0} chunks, {errors} errors)");
    }

    private static List<string> CollectResourceBlocks(string streaming, string blocksRoot)
    {
        var files = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string resVer = Path.Combine(streaming, "res_versions_streaming");
        if (File.Exists(resVer))
        {
            foreach (string line in File.ReadLines(resVer))
            {
                if (string.IsNullOrWhiteSpace(line) || !line.Contains(".blk", StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    var obj = JObject.Parse(line);
                    string remote = (string)obj["remoteName"];
                    if (string.IsNullOrEmpty(remote) || !remote.StartsWith("blocks/", StringComparison.OrdinalIgnoreCase) ||
                        !remote.EndsWith(".blk", StringComparison.OrdinalIgnoreCase))
                        continue;
                    string rel = remote.Substring("blocks/".Length).Replace('/', Path.DirectorySeparatorChar);
                    string full = Path.GetFullPath(Path.Combine(blocksRoot, rel));
                    if (File.Exists(full) && seen.Add(full))
                        files.Add(full);
                }
                catch { }
            }
        }
        if (files.Count == 0)
        {
            foreach (string full in Directory.EnumerateFiles(blocksRoot, "*.blk", SearchOption.AllDirectories))
            {
                if (seen.Add(full)) files.Add(full);
            }
        }
        return files;
    }

    private static int ScanBlkFile(
        string blkPath,
        string blocksRoot,
        Game game,
        AssetsManager localAm,
        ConcurrentDictionary<string, CabEntry> cabMap,
        ConcurrentBag<AvatarCandidate> avatars,
        ConcurrentBag<string> allAvatarNames)
    {
        string relPath = Path.GetRelativePath(blocksRoot, blkPath);
        string blockKey = relPath.Replace('\\', '/');
        int chunks = 0;

        using var fs = new FileStream(blkPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16, FileOptions.SequentialScan);
        long fileLen = fs.Length;
        Span<byte> prefix = stackalloc byte[28];

        while (fs.Position + 28 <= fileLen)
        {
            long chunkOffset = fs.Position;
            int read = fs.Read(prefix);
            if (read < 28) break;
            if (prefix[0] != (byte)'B' || prefix[1] != (byte)'l' || prefix[2] != (byte)'b' || prefix[3] != 3)
                break;

            uint headerSize = BitConverter.ToUInt32(prefix.Slice(4, 4));
            if (headerSize == 0 || headerSize > (16 << 20) || fs.Position + headerSize > fileLen)
                break;

            byte[] iv = prefix.Slice(12, 16).ToArray();
            byte[] headerBytes = ArrayPool<byte>.Shared.Rent((int)headerSize);
            try
            {
                fs.ReadExactly(headerBytes, 0, (int)headerSize);
                BlbUtils.Decrypt(iv, headerBytes.AsSpan(0, (int)headerSize));

                ParseBlb3Header(headerBytes, (int)headerSize, out var blocks, out var nodes);
                long dataStart = fs.Position;
                long totalCompressed = 0;
                for (int i = 0; i < blocks.Length; i++) totalCompressed += blocks[i].CompressedSize;
                long nextChunk = dataStart + totalCompressed;
                if (nextChunk > fileLen) break;

                chunks++;

                long maxNeeded = 0;
                bool anyCab = false;
                for (int i = 0; i < nodes.Length; i++)
                {
                    if (IsResourceNode(nodes[i].Path)) continue;
                    anyCab = true;
                    long end = (long)nodes[i].Offset + nodes[i].Size;
                    if (end > maxNeeded) maxNeeded = end;
                }

                if (anyCab && maxNeeded > 0 && maxNeeded <= (64 << 20))
                {
                    byte[] partialBuf = ArrayPool<byte>.Shared.Rent((int)maxNeeded);
                    try
                    {
                        int written = DecompressPrefix(fs, iv, blocks, partialBuf, (int)maxNeeded);
                        for (int i = 0; i < nodes.Length; i++)
                        {
                            var node = nodes[i];
                            if (IsResourceNode(node.Path)) continue;
                            if (node.Offset < 0 || node.Size <= 0 || node.Offset + node.Size > written) continue;
                            string nodeName = Path.GetFileName(node.Path);
                            if (string.IsNullOrEmpty(nodeName)) continue;

                            using var ms = new MemoryStream(partialBuf, node.Offset, node.Size, writable: false);
                            var dummyPath = Path.Combine(Path.GetDirectoryName(blkPath) ?? blocksRoot, nodeName);
                            using var cabReader = new FileReader(dummyPath, ms, leaveOpen: true);
                            if (cabReader.FileType != FileType.AssetsFile) continue;

                            var sf = new SerializedFile(cabReader, localAm);
                            if (sf.IsVersionStripped) sf.SetVersion(UnityVersion);

                            var deps = sf.m_Externals != null && sf.m_Externals.Count > 0
                                ? sf.m_Externals.Select(e => e.fileName).ToList()
                                : new List<string>(0);

                            cabMap.TryAdd(sf.fileName, new CabEntry
                            {
                                Path = relPath,
                                Offset = chunkOffset,
                                Dependencies = deps,
                            });

                            InspectSerializedFileForAvatars(sf, game, blockKey, chunkOffset, avatars, allAvatarNames);
                        }
                    }
                    finally
                    {
                        ArrayPool<byte>.Shared.Return(partialBuf);
                    }
                }

                fs.Position = nextChunk;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(headerBytes);
            }
        }
        return chunks;
    }

    private static bool IsResourceNode(string path) =>
        path.EndsWith(".resS", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".resource", StringComparison.OrdinalIgnoreCase);

    private static void ParseBlb3Header(byte[] headerBytes, int headerLen, out BlockInfo[] blocks, out NodeInfo[] nodes)
    {
        using var ms = new MemoryStream(headerBytes, 0, headerLen, writable: false);
        using var reader = new EndianBinaryReader(ms, EndianType.LittleEndian);

        _ = reader.ReadUInt32(); // m_Header.size
        uint lastUncompressedSize = reader.ReadUInt32();
        reader.Position += 4;
        _ = reader.ReadInt32(); // blobOffset
        _ = reader.ReadUInt32(); // blobSize
        var compressionType = (CompressionType)reader.ReadByte();
        uint uncompressedSize = 1u << reader.ReadByte();
        reader.AlignStream();

        int blocksInfoCount = reader.ReadInt32();
        int nodesCount = reader.ReadInt32();
        long blocksInfoOffset = reader.Position + reader.ReadInt64();
        long nodesInfoOffset = reader.Position + reader.ReadInt64();
        _ = reader.ReadInt64(); // flagInfoOffset

        reader.Position = blocksInfoOffset;
        var rawComp = new uint[blocksInfoCount];
        for (int i = 0; i < blocksInfoCount; i++) rawComp[i] = reader.ReadUInt32();

        blocks = new BlockInfo[blocksInfoCount];
        for (int i = 0; i < blocksInfoCount; i++)
        {
            uint csz = i == 0 ? rawComp[0] : rawComp[i] - rawComp[i - 1];
            uint usz = i == blocksInfoCount - 1 ? lastUncompressedSize : uncompressedSize;
            var comp = i > 0 && csz == usz ? CompressionType.None : compressionType;
            blocks[i] = new BlockInfo(csz, usz, comp);
        }

        reader.Position = nodesInfoOffset;
        nodes = new NodeInfo[nodesCount];
        for (int i = 0; i < nodesCount; i++)
        {
            int off = reader.ReadInt32();
            int sz = reader.ReadInt32();
            long pathOffset = reader.Position + reader.ReadInt64();
            long pos = reader.Position;
            reader.Position = pathOffset;
            string p = reader.ReadStringToNull();
            reader.Position = pos;
            nodes[i] = new NodeInfo(off, sz, p);
        }
    }

    private static int DecompressPrefix(FileStream fs, byte[] iv, BlockInfo[] blocks, byte[] dst, int neededBytes)
    {
        int outPos = 0;
        for (int i = 0; i < blocks.Length && outPos < neededBytes; i++)
        {
            var b = blocks[i];
            int csz = (int)b.CompressedSize;
            int usz = (int)b.UncompressedSize;
            int copyLen = Math.Min(usz, neededBytes - outPos);

            switch (b.Compression)
            {
                case CompressionType.None:
                    {
                        byte[] buf = ArrayPool<byte>.Shared.Rent(usz);
                        try
                        {
                            fs.ReadExactly(buf, 0, usz);
                            BlbUtils.Decrypt(iv, buf.AsSpan(0, usz));
                            Buffer.BlockCopy(buf, 0, dst, outPos, copyLen);
                        }
                        finally { ArrayPool<byte>.Shared.Return(buf); }
                        break;
                    }
                case CompressionType.Oodle:
                    {
                        byte[] cmp = ArrayPool<byte>.Shared.Rent(csz);
                        byte[] dec = ArrayPool<byte>.Shared.Rent(usz);
                        try
                        {
                            fs.ReadExactly(cmp, 0, csz);
                            if (csz > 6) BlbUtils.Decrypt(iv, cmp.AsSpan(0, csz));
                            OodleHelper.Decompress(cmp.AsSpan(0, csz), dec.AsSpan(0, usz));
                            Buffer.BlockCopy(dec, 0, dst, outPos, copyLen);
                        }
                        finally
                        {
                            ArrayPool<byte>.Shared.Return(cmp);
                            ArrayPool<byte>.Shared.Return(dec);
                        }
                        break;
                    }
                case CompressionType.Lz4:
                case CompressionType.Lz4HC:
                    {
                        byte[] cmp = ArrayPool<byte>.Shared.Rent(csz);
                        byte[] dec = ArrayPool<byte>.Shared.Rent(usz);
                        try
                        {
                            fs.ReadExactly(cmp, 0, csz);
                            BlbUtils.Decrypt(iv, cmp.AsSpan(0, csz));
                            LZ4.Instance.Decompress(cmp.AsSpan(0, csz), dec.AsSpan(0, usz));
                            Buffer.BlockCopy(dec, 0, dst, outPos, copyLen);
                        }
                        finally
                        {
                            ArrayPool<byte>.Shared.Return(cmp);
                            ArrayPool<byte>.Shared.Return(dec);
                        }
                        break;
                    }
                case CompressionType.Lzma:
                    {
                        using var tmp = new MemoryStream(usz);
                        SevenZipHelper.StreamDecompress(fs, tmp, b.CompressedSize, b.UncompressedSize);
                        Buffer.BlockCopy(tmp.GetBuffer(), 0, dst, outPos, Math.Min(copyLen, (int)tmp.Length));
                        break;
                    }
                default:
                    return outPos;
            }
            outPos += copyLen;
        }
        return outPos;
    }

    private static void InspectSerializedFileForAvatars(
        SerializedFile sf,
        Game game,
        string blockKey,
        long chunkOffset,
        ConcurrentBag<AvatarCandidate> avatars,
        ConcurrentBag<string> allAvatarNames)
    {
        if (sf.m_Objects == null || sf.m_Objects.Count == 0) return;

        int animatorCount = 0;
        int skinnedCount = 0;
        int transformCount = 0;
        for (int i = 0; i < sf.m_Objects.Count; i++)
        {
            int cid = sf.m_Objects[i].classID;
            if (cid == (int)ClassIDType.Animator) animatorCount++;
            else if (cid == (int)ClassIDType.SkinnedMeshRenderer) skinnedCount++;
            else if (cid == (int)ClassIDType.Transform) transformCount++;
        }
        if (animatorCount == 0) return;

        Dictionary<long, ObjectInfo> goByPathId = null;

        for (int i = 0; i < sf.m_Objects.Count; i++)
        {
            var info = sf.m_Objects[i];
            if (info.classID != (int)ClassIDType.Animator) continue;
            try
            {
                var animReader = new ObjectReader(sf.reader, sf, info, game);
                var anim = new Animator(animReader);
                if (anim.m_GameObject == null || anim.m_GameObject.m_FileID != 0 || anim.m_GameObject.m_PathID == 0)
                    continue;

                if (goByPathId == null)
                {
                    goByPathId = new Dictionary<long, ObjectInfo>();
                    for (int k = 0; k < sf.m_Objects.Count; k++)
                        if (sf.m_Objects[k].classID == (int)ClassIDType.GameObject)
                            goByPathId[sf.m_Objects[k].m_PathID] = sf.m_Objects[k];
                }

                if (!goByPathId.TryGetValue(anim.m_GameObject.m_PathID, out var goInfo)) continue;
                var goReader = new ObjectReader(sf.reader, sf, goInfo, game);
                var go = new GameObject(goReader);
                string goName = go.m_Name ?? "";
                if (!goName.StartsWith("Avatar_", StringComparison.OrdinalIgnoreCase)) continue;

                allAvatarNames?.Add($"{goName}\tskin={skinnedCount}\ttr={transformCount}\thier={anim.m_HasTransformHierarchy}\tblk={blockKey}");

                avatars.Add(new AvatarCandidate
                {
                    Id = goName,
                    Name = FormatDisplayName(goName),
                    Block = blockKey,
                    Offset = chunkOffset,
                    Cab = sf.fileName,
                    PathId = info.m_PathID,
                    SkinnedCount = skinnedCount,
                    TransformCount = transformCount,
                    HasTransformHierarchy = anim.m_HasTransformHierarchy,
                });
            }
            catch { }
        }
    }

    internal static bool IsPlayableAvatarId(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        var m = PlayableBodyRegex.Match(id);
        if (!m.Success) return false;
        string tail = m.Groups[1].Value;
        if (ExcludeNameRegex.IsMatch(tail)) return false;
        return true;
    }

    internal static string FormatDisplayName(string id)
    {
        var m = PlayableBodyRegex.Match(id ?? "");
        if (!m.Success) return id ?? "Model";
        string raw = m.Groups[1].Value;
        string baseKey = raw;
        string costume = "";
        int costIdx = raw.IndexOf("Costume", StringComparison.OrdinalIgnoreCase);
        if (costIdx > 0)
        {
            baseKey = raw.Substring(0, costIdx);
            costume = raw.Substring(costIdx + "Costume".Length);
        }
        string charName = KnownNames.TryGetValue(baseKey, out var mapped) ? mapped : SplitCamel(baseKey);
        if (string.IsNullOrEmpty(costume) || costume.Equals("Default", StringComparison.OrdinalIgnoreCase))
            return charName;
        string cleanCostume = SplitCamel(costume.Replace('_', ' ')).Trim();
        return string.IsNullOrEmpty(cleanCostume) ? charName : $"{charName} ({cleanCostume})";
    }

    private static string SplitCamel(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        s = Regex.Replace(s, @"(?<=[a-z])(?=[A-Z])", " ");
        s = Regex.Replace(s, @"(?<=[A-Za-z])(?=\d)", " ");
        return s.Trim();
    }

    internal static void Extract(string gameDir, string catalogPath, string id, string output)
    {
        var clock = Stopwatch.StartNew();
        if (!PlayableBodyRegex.IsMatch(id) || new FileInfo(catalogPath).Length > (16 << 20))
            throw new InvalidDataException("Invalid Genshin catalog or character ID.");
        var data = JObject.Parse(File.ReadAllText(catalogPath));
        if ((string)data["game"] != "genshin" || (int)data["formatVersion"] != 1)
            throw new InvalidDataException("Expected a Genshin v1 catalog.");
        var row = data["models"]?.SingleOrDefault(m =>
            string.Equals((string)m["id"], id, StringComparison.Ordinal) &&
            string.Equals((string)m["category"], "character", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("Character ID not found in Genshin catalog.");

        string blocksRoot = ResolveBlocksRoot(gameDir);
        string prefix = blocksRoot.EndsWith(Path.DirectorySeparatorChar) ? blocksRoot : blocksRoot + Path.DirectorySeparatorChar;
        string Block(string rel)
        {
            if (string.IsNullOrEmpty(rel) || !Regex.IsMatch(rel, @"\A\d{2}/\d+\.blk\z"))
                throw new InvalidDataException("Invalid Genshin block reference.");
            string full = Path.GetFullPath(Path.Combine(blocksRoot, rel.Replace('/', Path.DirectorySeparatorChar)));
            if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Block reference escapes blocks root.");
            return Program.CheckPath(full);
        }
        string InsideBlocks(string fullPath)
        {
            var resolved = Path.GetFullPath(fullPath);
            if (!resolved.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Dependency escapes blocks root.");
            var rel = resolved[prefix.Length..].Replace('\\', '/');
            return Block(rel);
        }

        string catalogDir = Path.GetDirectoryName(catalogPath) ?? "";
        string mapPath = Path.Combine(catalogDir, "genshin.bin");
        if (!File.Exists(mapPath))
            mapPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "Genshin", "genshin.bin"));
        mapPath = Program.CheckPath(mapPath);
        using (var br = new BinaryReader(File.OpenRead(mapPath)))
        {
            string mappedBlocks = Path.TrimEndingDirectorySeparator(Path.GetFullPath(br.ReadString()));
            if (!mappedBlocks.Equals(blocksRoot, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("genshin.bin belongs to a different Genshin installation.");
        }

        var candidates = new List<(string blockFile, long pathId, string cab, long offset)>();
        if (row["candidates"] is JArray arr && arr.Count > 0)
        {
            foreach (var c in arr)
                candidates.Add((Block((string)c["block"]), (long)c["pathId"], (string)c["cab"] ?? "", (long?)c["offset"] ?? -1));
        }
        else
        {
            candidates.Add((Block((string)row["block"]), (long)row["pathId"], (string)row["cab"] ?? "", (long?)row["offset"] ?? -1));
        }

        Directory.CreateDirectory(output);
        Environment.CurrentDirectory = output;
        Logger.Flags = LoggerEvent.None;
        var game = GameManager.GetGame("GI") ?? throw new InvalidDataException("Missing AnimeStudio GI profile.");
        Program.Stage = "Genshin dependency map";
        if (!AssetsHelper.LoadCABMap(mapPath))
            throw new InvalidDataException("Failed to load genshin.bin CABMap.");
        ConfigureTypeFlags();

        static (int renderers, bool hasClone, bool hasFlycloak) InspectSubtree(Transform t, bool chainActive, HashSet<Transform> seen)
        {
            if (t == null || !seen.Add(t)) return (0, false, false);
            int n = 0;
            bool hasClone = false, hasFlycloak = false;
            bool eff = chainActive;
            if (t.m_GameObject.TryGet(out var g))
            {
                string nm = g.Name ?? "";
                if (nm.Contains("(Clone)", StringComparison.OrdinalIgnoreCase)) hasClone = true;
                eff = chainActive && ModelExtractor.IsGameObjectActive(g);
                if (g.m_SkinnedMeshRenderer != null)
                {
                    if (nm.Contains("Flycloak", StringComparison.OrdinalIgnoreCase)) hasFlycloak = true;
                    if (eff && !ModelExtractor.IsSkippedGenshinRenderer(nm, isSkinned: true)) n++;
                }
            }
            if (t.m_Children != null)
            {
                foreach (var c in t.m_Children)
                {
                    if (c.TryGet(out var ct))
                    {
                        var sub = InspectSubtree(ct, eff, seen);
                        n += sub.renderers;
                        hasClone |= sub.hasClone;
                        hasFlycloak |= sub.hasFlycloak;
                    }
                }
            }
            return (n, hasClone, hasFlycloak);
        }

        string chosenBlock = null;
        string chosenCab = null;
        long chosenOffset = -1;
        long chosenPathId = 0;
        var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var cabs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            Program.Stage = "Genshin selected animator";
            int bestScore = int.MinValue;
            foreach (var group in candidates.GroupBy(c => c.blockFile, StringComparer.OrdinalIgnoreCase))
            {
                var probe = new AssetsManager { Game = game, ResolveDependencies = false, SpecifyUnityVersion = UnityVersion };
                try
                {
                    AssetsHelper.ClearOffsets();
                    bool targeted = true;
                    foreach (var item in group)
                    {
                        if (!string.IsNullOrEmpty(item.cab) && item.offset >= 0)
                            AssetsHelper.AddCABOffset(item.cab, item.blockFile, item.offset);
                        else
                            targeted = false;
                    }
                    if (!targeted) AssetsHelper.ClearOffsets();
                    probe.LoadFiles(new[] { group.Key }, mergeSplitAssets: false);
                    var pids = group.Select(c => c.pathId).ToHashSet();
                    var offsetByPid = group.GroupBy(c => c.pathId).ToDictionary(g => g.Key, g => g.First().offset);
                    foreach (var anim in probe.assetsFileList.SelectMany(f => f.Objects).OfType<Animator>())
                    {
                        if (!pids.Contains(anim.m_PathID) || anim.Name != id || !anim.m_HasTransformHierarchy) continue;
                        if (!anim.m_GameObject.TryGet(out var root) || root.m_Transform == null) continue;
                        var info = InspectSubtree(root.m_Transform, true, new HashSet<Transform>());
                        if (info.renderers <= 0 || info.hasClone || info.hasFlycloak) continue;
                        string parentName = root.m_Transform.m_Father.TryGet(out var par) && par.m_GameObject.TryGet(out var pgo)
                            ? pgo.Name ?? "" : "";
                        int parentScore = parentName == id ? 1000
                            : parentName == id + "_Edit" ? 500
                            : parentName == id + "_Remote" ? 400
                            : 0;
                        var lp = root.m_Transform.m_LocalPosition;
                        bool rootZero = Math.Abs(lp.X) < 1e-3f && Math.Abs(lp.Y) < 1e-3f && Math.Abs(lp.Z) < 1e-3f;
                        int score = parentScore + (rootZero ? 100 : 0) + info.renderers;
                        if (score > bestScore)
                        {
                            bestScore = score;
                            chosenBlock = group.Key;
                            chosenPathId = anim.m_PathID;
                            chosenCab = anim.assetsFile.fileName;
                            chosenOffset = offsetByPid.GetValueOrDefault(anim.m_PathID, -1);
                            files.Clear();
                            cabs.Clear();
                            cabs.Add(anim.assetsFile.fileName);
                            if (!AssetsHelper.TryGetCABLocation(anim.assetsFile.fileName, out _, out _)) files.Add(group.Key);
                            foreach (var ext in anim.assetsFile.m_Externals) cabs.Add(ext.fileName);
                        }
                    }
                }
                finally
                {
                    probe.Clear();
                    AssetsHelper.ClearOffsets();
                }
            }
            if (chosenBlock == null || bestScore <= 0)
                throw new InvalidDataException($"No valid playable Genshin Animator found for {id}.");

            Program.Stage = "Genshin character dependencies";
            AssetsHelper.ClearOffsets();
            AssetsHelper.AddCABOffsetsFast(files, cabs);
            foreach (var cab in cabs)
                if (AssetsHelper.TryGetCABLocation(cab, out var path, out _)) files.Add(InsideBlocks(path));
            if (files.Count == 0)
            {
                if (!string.IsNullOrEmpty(chosenCab) && chosenOffset >= 0)
                    AssetsHelper.AddCABOffset(chosenCab, chosenBlock, chosenOffset);
                files.Add(chosenBlock);
            }

            var reader = new AssetsManager { Game = game, ResolveDependencies = false, SpecifyUnityVersion = UnityVersion };
            try
            {
                Program.Stage = "Genshin load character";
                reader.LoadFiles(files.ToArray(), mergeSplitAssets: false);
                var animator = reader.assetsFileList.SelectMany(f => f.Objects).OfType<Animator>()
                    .First(a => a.m_PathID == chosenPathId && a.Name == id && a.m_HasTransformHierarchy);
                if (!animator.m_GameObject.TryGet(out var root) || root.Name != id)
                    throw new InvalidDataException($"Genshin character Animator root mismatch: {id}");
                var entry = new CatalogEntry
                {
                    Id = id,
                    Name = (string)row["name"] ?? FormatDisplayName(id),
                    Category = "character",
                    Container = id,
                };
                ModelExtractor.ExportRoot(entry, root, null, output, clock, "genshin");
            }
            finally { reader.Clear(); }
        }
        finally
        {
            AssetsHelper.ClearOffsets();
        }
    }

    private static void ConfigureTypeFlags()
    {
        TypeFlags.SetTypes(new Dictionary<ClassIDType, (bool, bool)>
        {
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
