// Adapted from the supplied CGSSViewer/Assets/Scripts/Assets/BundlePlatform.cs.
using System;

namespace UmaViewerExternal.Cgss
{
    // Unpack once: read embedded textures and make mesh data CPU-readable before Unity loads the FBX.
    internal static class BundlePlatform
    {
        const int CompressionMask = 0x3F;

        /// <summary>Block data starts at the next 16-byte boundary.</summary>
        const uint BlockInfoNeedsPadding = 0x200u;

        /// <summary>blocksInfo is stored at the end of the file instead.</summary>
        const uint BlocksInfoAtEnd = 0x80u;

        const ushort BlockUncompressed = 0x40;

        public static byte[] Retarget(byte[] plain, bool model, Action<SerializedFile.TextureInfo, byte[], int> texture, bool passivePrefab = false)
        {
            if (plain == null || plain.Length < 32 || plain[7] != 0) return null;
            if (plain[0] != 'U' || plain[1] != 'n' || plain[2] != 'i' || plain[3] != 't' ||
                plain[4] != 'y' || plain[5] != 'F' || plain[6] != 'S') return null;

            int p = 8;
            uint version = ReadU32(plain, ref p);
            SkipCString(plain, ref p);                  // unityVersion
            SkipCString(plain, ref p);                  // unityRevision
            int sizeOffset = p;
            long fileSize = ReadI64(plain, ref p);      // size, recomputed below
            int sizesOffset = p;
            uint infoStored = ReadU32(plain, ref p);
            uint infoRaw = ReadU32(plain, ref p);
            uint flags = ReadU32(plain, ref p);

            if (version < 6 || version > 8) return null;
            if (version >= 7) p = (p + 15) & ~15;
            int headerAlignedEnd = p;

            if (infoStored > plain.Length || infoRaw > 4 << 20) return null;

            int infoStart;
            int dataStart;
            if ((flags & BlocksInfoAtEnd) != 0)
            {
                long endBase = fileSize > 0 && fileSize <= plain.Length ? fileSize : plain.Length;
                infoStart = (int)(endBase - infoStored);
                dataStart = headerAlignedEnd;
                if ((flags & BlockInfoNeedsPadding) != 0) dataStart = (dataStart + 15) & ~15;
            }
            else
            {
                infoStart = headerAlignedEnd;
                dataStart = infoStart + (int)infoStored;
                if ((flags & BlockInfoNeedsPadding) != 0) dataStart = (dataStart + 15) & ~15;
            }

            if (infoStart < 0 || infoStart + (long)infoStored > plain.Length) return null;

            byte[] info = Decode(plain, infoStart, (int)infoStored, (int)infoRaw,
                                 (int)(flags & CompressionMask));
            if (info == null || info.Length < 20) return null;

            // --- blocksInfo -------------------------------------------------
            int ip = 16;                                 // skip the 16-byte hash
            int blockCount = ReadI32(info, ref ip);
            if (blockCount < 0 || blockCount > 4096) return null;

            var blocks = new Block[blockCount];
            for (int i = 0; i < blockCount; i++)
            {
                blocks[i].raw = ReadU32(info, ref ip);
                blocks[i].stored = ReadU32(info, ref ip);
                blocks[i].flags = ReadU16(info, ref ip);
                if (blocks[i].raw > int.MaxValue || blocks[i].stored > int.MaxValue) return null;
            }

            int nodeCount = ReadI32(info, ref ip);
            if (nodeCount < 0 || nodeCount > 4096) return null;

            var nodes = new Node[nodeCount];
            for (int i = 0; i < nodeCount; i++)
            {
                nodes[i].offset = ReadI64(info, ref ip);
                nodes[i].size = ReadI64(info, ref ip);
                nodes[i].flags = ReadU32(info, ref ip);
                nodes[i].path = ReadCString(info, ref ip);
                if (nodes[i].offset < 0 || nodes[i].size < 0) return null;
            }

            // --- block data -------------------------------------------------
            long total = 0;
            foreach (var b in blocks) total += b.raw;
            if (total > 64 << 20) return null;
            foreach (var node in nodes)
                if (node.offset > total - node.size) return null;

            byte[] data = new byte[total];
            int at = 0;
            int q = dataStart;
            foreach (var b in blocks)
            {
                if (q < 0 || q + (long)b.stored > plain.Length) return null;
                byte[] chunk = Decode(plain, q, (int)b.stored, (int)b.raw, b.flags & CompressionMask);
                if (chunk == null || chunk.Length != b.raw) return null;
                Buffer.BlockCopy(chunk, 0, data, at, chunk.Length);
                at += chunk.Length;
                q += (int)b.stored;
            }

            // --- retarget every serialized file -----------------------------
            foreach (var node in nodes)
            {
                if (node.path.EndsWith(".resS", StringComparison.OrdinalIgnoreCase) ||
                    node.path.EndsWith(".resource", StringComparison.OrdinalIgnoreCase)) continue;

                int nodeOff = (int)node.offset;
                int nodeLen = (int)node.size;
                int offset = PlatformOffset(data, nodeOff, nodeLen, out bool little);
                if (offset < 0) return null;
                WriteI32(data, offset, 19, little); // StandaloneWindows64


                var slice = new byte[nodeLen];
                Buffer.BlockCopy(data, nodeOff, slice, 0, nodeLen);
                var file = SerializedFile.TryRead(slice);
                if (file == null) return null;
                if (passivePrefab)
                {
                    file.RemoveScriptReferences(slice);
                    Buffer.BlockCopy(slice, 0, data, nodeOff, nodeLen);
                    continue;
                }
                if (model) file.PatchMeshesReadable(data, nodeOff);
                foreach (var obj in file.Objects)
                {
                    if (file.ClassIdOf(obj.TypeId) != SerializedFile.ClassTexture2D ||
                        !file.TryReadTexture(slice, obj, out var t)) continue;
                    long bytes = TextureDecoder.LevelZeroByteSize(t.Width, t.Height, t.Format);
                    if (bytes <= 0 || t.Width > 4096 || t.Height > 4096) continue;
                    if (t.StreamSize == 0)
                    {
                        if (t.InlineOffset >= 0 && t.InlineSize >= bytes && bytes <= slice.Length - t.InlineOffset)
                            texture(t, slice, t.InlineOffset);
                        continue;
                    }
                    foreach (var stream in nodes)
                    {
                        if (string.IsNullOrEmpty(t.StreamPath) || !t.StreamPath.EndsWith(stream.path, StringComparison.OrdinalIgnoreCase)) continue;
                        if (t.StreamOffset < 0 || t.StreamSize < bytes || t.StreamOffset > stream.size - bytes) return null;
                        texture(t, data, (int)(stream.offset + t.StreamOffset));
                        break;
                    }
                }
            }
            if (!model) return Array.Empty<byte>();

            // --- rebuild the blocksInfo with every block uncompressed -------
            int pathBytes = 0;
            foreach (var node in nodes) pathBytes += node.path.Length + 1;

            var infoOut = new byte[16 + 4 + blockCount * 10 + 4 + nodeCount * 20 + pathBytes];
            Buffer.BlockCopy(info, 0, infoOut, 0, 16);  // keep the hash
            int w = WriteI32(infoOut, 16, blockCount);
            foreach (var b in blocks)
            {
                w = WriteU32(infoOut, w, b.raw);
                w = WriteU32(infoOut, w, b.raw);        // stored == raw
                infoOut[w++] = 0x00;                    // flags, big-endian 0x40
                infoOut[w++] = (byte)BlockUncompressed;
            }

            w = WriteI32(infoOut, w, nodeCount);
            foreach (var node in nodes)
            {
                w = WriteI64(infoOut, w, node.offset);
                w = WriteI64(infoOut, w, node.size);
                w = WriteU32(infoOut, w, node.flags);
                foreach (char c in node.path) infoOut[w++] = (byte)c;
                infoOut[w++] = 0;
            }

            // --- header: same bytes up to headerAlignedEnd, new sizes, uncompressed ---
            var header = new byte[headerAlignedEnd];
            Buffer.BlockCopy(plain, 0, header, 0, headerAlignedEnd);
            WriteI64(header, sizeOffset, headerAlignedEnd + (long)infoOut.Length + data.Length);
            WriteU32(header, sizesOffset, infoOut.Length);
            WriteU32(header, sizesOffset + 4, infoOut.Length);
            WriteU32(header, sizesOffset + 8, 0x40);    // uncompressed, directory combined

            var output = new byte[headerAlignedEnd + infoOut.Length + data.Length];
            Buffer.BlockCopy(header, 0, output, 0, header.Length);
            Buffer.BlockCopy(infoOut, 0, output, header.Length, infoOut.Length);
            Buffer.BlockCopy(data, 0, output, header.Length + infoOut.Length, data.Length);
            return output;
        }

        /// <summary>
        /// Byte offset of the targetPlatform int inside the serialized file at
        /// <paramref name="baseOffset"/>, or -1 if it is not one.
        /// </summary>
        static int PlatformOffset(byte[] d, int baseOffset, int length, out bool little)
        {
            little = true;
            if (length < 32 || baseOffset < 0 || baseOffset + 32 > d.Length) return -1;

            uint version = ReadU32At(d, baseOffset + 8);
            if (version < 9 || version > 1000) return -1;   // older layouts differ

            int p = baseOffset + 16;
            little = d[p] == 0;
            p += 4;
            if (version >= 22) p += 28;                     // extended header

            while (p < d.Length && d[p] != 0) p++;          // unityVersion
            p++;
            if (p + 4 > baseOffset + length || p + 4 > d.Length) return -1;
            return p;
        }

        static byte[] Decode(byte[] src, int offset, int stored, int raw, int compression)
        {
            if (compression == 0)
            {
                if (raw != stored) return null;
                var copy = new byte[stored];
                Buffer.BlockCopy(src, offset, copy, 0, stored);
                return copy;
            }
            if (compression != 2 && compression != 3) return null;  // LZ4 / LZ4HC
            try
            {
                return Lz4Block.Decompress(src, offset, stored, raw);
            }
            catch
            {
                return null;
            }
        }

        struct Block
        {
            public uint raw;
            public uint stored;
            public ushort flags;
        }

        struct Node
        {
            public long offset;
            public long size;
            public uint flags;
            public string path;
        }

        // --- big-endian readers over a byte[] --------------------------------

        static uint ReadU32(byte[] d, ref int p)
        {
            uint v = ReadU32At(d, p);
            p += 4;
            return v;
        }

        static uint ReadU32At(byte[] d, int p)
        {
            if (p < 0 || p + 4 > d.Length) throw new ArgumentOutOfRangeException(nameof(p));
            return (uint)(d[p] << 24 | d[p + 1] << 16 | d[p + 2] << 8 | d[p + 3]);
        }

        static int ReadI32(byte[] d, ref int p)
        {
            if (p < 0 || p + 4 > d.Length) throw new ArgumentOutOfRangeException(nameof(p));
            int v = d[p] << 24 | d[p + 1] << 16 | d[p + 2] << 8 | d[p + 3];
            p += 4;
            return v;
        }

        static ushort ReadU16(byte[] d, ref int p)
        {
            if (p < 0 || p + 2 > d.Length) throw new ArgumentOutOfRangeException(nameof(p));
            ushort v = (ushort)(d[p] << 8 | d[p + 1]);
            p += 2;
            return v;
        }

        static long ReadI64(byte[] d, ref int p)
        {
            long hi = ReadU32(d, ref p);
            long lo = ReadU32(d, ref p);
            return (hi << 32) | lo;
        }

        static void SkipCString(byte[] d, ref int p)
        {
            while (p < d.Length && d[p] != 0) p++;
            if (p >= d.Length) throw new ArgumentOutOfRangeException(nameof(p));
            p++;
        }

        static string ReadCString(byte[] d, ref int p)
        {
            int start = p;
            SkipCString(d, ref p);
            var chars = new char[p - 1 - start];
            for (int i = 0; i < chars.Length; i++) chars[i] = (char)d[start + i];
            return new string(chars);
        }

        // --- big-endian writers ---------------------------------------------

        static int WriteI32(byte[] d, int p, int v)
        {
            d[p] = (byte)(v >> 24);
            d[p + 1] = (byte)(v >> 16);
            d[p + 2] = (byte)(v >> 8);
            d[p + 3] = (byte)v;
            return p + 4;
        }

        static int WriteU32(byte[] d, int p, uint v)
        {
            d[p] = (byte)(v >> 24);
            d[p + 1] = (byte)(v >> 16);
            d[p + 2] = (byte)(v >> 8);
            d[p + 3] = (byte)v;
            return p + 4;
        }

        static int WriteU32(byte[] d, int p, long v) => WriteU32(d, p, (uint)v);

        static int WriteI64(byte[] d, int p, long v)
        {
            WriteU32(d, p, (uint)(v >> 32));
            WriteU32(d, p + 4, (uint)v);
            return p + 8;
        }

        static void WriteI32(byte[] d, int p, int v, bool little)
        {
            if (little)
            {
                d[p] = (byte)v;
                d[p + 1] = (byte)(v >> 8);
                d[p + 2] = (byte)(v >> 16);
                d[p + 3] = (byte)(v >> 24);
            }
            else
            {
                WriteI32(d, p, v);
            }
        }
    }
}
