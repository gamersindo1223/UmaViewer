// Adapted from Star Rail extractor SramIndex.cs @ 56bd00b409b1275869388d22ef86272a48ca9cf6.
// Only the Windows SRMI header and SRAM block, dependency and bundle sections are needed.
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace UmaViewer.Import.StarRail;

internal readonly record struct SramBundleEntry(uint BundleId, uint BlockIndex, uint Offset,
    uint Size, uint DepStart, ushort DepCount);

internal sealed class SramIndex
{
    private string AsbDir;
    private string[] Blocks;
    private uint[] DepBundleIds;
    public SramBundleEntry[] Bundles { get; private set; }

    public static SramIndex Load(string gameDir, CatalogDocument catalog, CatalogEntry entry)
    {
        var asbDir = Path.Combine(gameDir, "StarRail_Data", "StreamingAssets", "Asb", "Windows");
        var path = Program.CheckPath(Path.Combine(asbDir, "M_AsbV.bytes"));
        var data = new byte[56];
        using (var file = File.OpenRead(path)) file.ReadExactly(data);
        if (Encoding.ASCII.GetString(data, 0, 4) != "SRMI")
            throw new InvalidDataException($"Invalid SRMI file: {path}");

        uint gMaj = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(16, 4));
        uint gMin = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(20, 4));
        uint rev = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(24, 4));
        uint w0 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(28, 4));
        uint w1 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(32, 4));
        uint w2 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(36, 4));
        uint w3 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(40, 4));
        string hash = $"{w0:x8}{w1:x8}{w2:x8}{w3:x8}";
        if (catalog.ClientVersion != $"{gMaj}.{gMin}.0" || catalog.Revision != rev)
            throw new InvalidDataException("Catalog version or revision does not match the game.");
        var asbvPath = Program.CheckPath(Path.Combine(asbDir, $"AsbV_{hash}.bytes"));
        var index = ParseSram(asbvPath, asbDir);
        if (entry.BundleId >= index.Bundles.Length)
            throw new InvalidDataException("Catalog bundle ID is out of range.");
        var b = index.Bundles[entry.BundleId];
        if (b.BundleId != entry.BundleId || b.Offset != entry.BundleOffset || b.Size != entry.BundleSize ||
            b.DepCount != entry.DepCount || b.BlockIndex >= index.Blocks.Length ||
            !string.Equals(index.Blocks[b.BlockIndex], entry.BlockFile, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Catalog bundle does not match the game index.");
        return index;
    }

    private static SramIndex ParseSram(string path, string asbDir)
    {
        var data = File.ReadAllBytes(path);
        if (data.Length < 40 || Encoding.ASCII.GetString(data, 0, 4) != "SRAM")
            throw new InvalidDataException($"Invalid SRAM header in {path}");

        uint hdrSz = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(8, 4));
        ushort secCnt = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(12, 2));
        ushort secSz = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(14, 2));
        if (secCnt < 6 || secSz != 16 || (ulong)hdrSz + (ulong)secCnt * secSz > (ulong)data.Length)
            throw new InvalidDataException("Unexpected SRAM section layout.");

        uint[] strides = { 24, 4, 32 };
        var secOff = new uint[strides.Length];
        var secCount = new uint[strides.Length];
        for (int i = 0; i < strides.Length; i++)
        {
            int p = (int)hdrSz + i * secSz;
            secOff[i] = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 4, 4));
            secCount[i] = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 8, 4));
            uint stride = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 12, 4));
            if (stride != strides[i] || secOff[i] + (ulong)secCount[i] * stride > (ulong)data.Length)
                throw new InvalidDataException($"Invalid SRAM section {i}.");
        }

        // Section 0: Block entries (24 bytes: 4x u32 MD5 words, u32 flags, u32 size)
        var blocks = new string[secCount[0]];
        for (uint i = 0; i < secCount[0]; i++)
        {
            int p = (int)(secOff[0] + i * strides[0]);
            uint w0 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p, 4));
            uint w1 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 4, 4));
            uint w2 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 8, 4));
            uint w3 = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 12, 4));
            blocks[i] = $"{w0:x8}{w1:x8}{w2:x8}{w3:x8}.block";
        }

        // Section 1: Dependency bundle index array (u32)
        var deps = new uint[secCount[1]];
        for (uint i = 0; i < secCount[1]; i++)
        {
            deps[i] = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan((int)(secOff[1] + i * 4), 4));
        }

        // Section 2: Bundle entries (32 bytes)
        var bundles = new SramBundleEntry[secCount[2]];
        for (uint i = 0; i < secCount[2]; i++)
        {
            int p = (int)(secOff[2] + i * strides[2]);
            uint id = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p, 4));
            uint blkIdx = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 4, 4));
            uint off = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 8, 4));
            uint sz = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 12, 4));
            uint depStart = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 24, 4));
            uint depAndFlags = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(p + 28, 4));
            ushort depCnt = (ushort)(depAndFlags & 0xFFFF);
            bundles[i] = new SramBundleEntry(id, blkIdx, off, sz, depStart, depCnt);
        }

        return new SramIndex { AsbDir = asbDir, Blocks = blocks, DepBundleIds = deps, Bundles = bundles };
    }

    public string GetBlockPath(uint blockIndex) =>
        Program.CheckPath(Path.Combine(AsbDir, Blocks[blockIndex]));

    public List<uint> CollectTransitiveDependencies(uint rootBundleId)
    {
        var visited = new HashSet<uint>();
        var queue = new Queue<uint>();
        var result = new List<uint>();

        visited.Add(rootBundleId);
        queue.Enqueue(rootBundleId);

        while (queue.Count > 0)
        {
            uint bid = queue.Dequeue();
            if (bid >= Bundles.Length) throw new InvalidDataException("Invalid SRAM dependency ID.");
            result.Add(bid);
            var b = Bundles[bid];
            for (int i = 0; i < b.DepCount; i++)
            {
                uint depIdx = b.DepStart + (uint)i;
                if (depIdx >= DepBundleIds.Length) throw new InvalidDataException("Invalid SRAM dependency range.");
                uint depBid = DepBundleIds[depIdx];
                if (visited.Add(depBid))
                    queue.Enqueue(depBid);
            }
        }
        return result;
    }
}
