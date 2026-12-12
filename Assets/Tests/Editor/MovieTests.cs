using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic USM payloads: a CRID block, @UTF tables and padded chunks. No game file is read.
    public class MovieTests
    {
        readonly List<string> temporaryFiles = new List<string>();

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < temporaryFiles.Count; i++)
            {
                try
                {
                    if (File.Exists(temporaryFiles[i])) File.Delete(temporaryFiles[i]);
                }
                catch (IOException)
                {
                }
            }
            temporaryFiles.Clear();
        }

        [Test]
        public void ReadsVideoAndAudioTables()
        {
            var video = new UtfBuilder("VIDEO_HDRINFO")
                .Column("width", 4)
                .Column("height", 4)
                .Column("mpeg_codec", 0)
                .Column("alpha_type", 0)
                .Column("total_frames", 4)
                .Column("framerate_n", 4)
                .Column("framerate_d", 4)
                .Row(720, 1600, 5, 0, 185, 30000, 1000)
                .Build();
            var alpha = new UtfBuilder("VIDEO_HDRINFO")
                .Column("width", 4)
                .Column("height", 4)
                .Column("mpeg_codec", 0)
                .Column("alpha_type", 0)
                .Column("total_frames", 4)
                .Column("framerate_n", 4)
                .Column("framerate_d", 4)
                .Row(720, 1600, 1, 1, 185, 30000, 1000)
                .Build();
            var audio = new UtfBuilder("AUDIO_HDRINFO")
                .Column("audio_codec", 0)
                .Column("sampling_rate", 4)
                .Column("num_channels", 0)
                .Column("total_samples", 4)
                .Row(4, 48000, 2, 296000)
                .Build();

            byte[] file = new UsmBuilder()
                .TableChunk("@SFV", video)
                .TableChunk("@SFV", alpha)
                .TableChunk("@SFA", audio)
                .Chunk("@SFV", new byte[64])
                .Chunk("@SFV", new byte[64])
                .Build();

            var movie = UsmReader.Read(new MemoryStream(file), "movie/m/heroes/mov_heroes_op_01_01.usm");

            Assert.AreEqual(2, movie.Video.Count);
            Assert.AreEqual(MovieVideoCodec.CriH264, movie.Video[0].Codec);
            Assert.AreEqual(720, movie.Video[0].Width);
            Assert.AreEqual(1600, movie.Video[0].Height);
            Assert.AreEqual(185, movie.Video[0].Frames);
            Assert.AreEqual(30.0, movie.Video[0].FrameRate, 0.0001);
            Assert.AreEqual(185 / 30.0, movie.Video[0].Duration, 0.0001);
            Assert.IsFalse(movie.Video[0].HasAlpha);
            Assert.AreEqual(MovieVideoCodec.Mpeg2, movie.Video[1].Codec);
            Assert.IsTrue(movie.Video[1].HasAlpha);
            Assert.IsTrue(movie.HasAlpha);
            Assert.AreEqual(".h264", movie.Video[0].Extension);
            Assert.AreEqual(".m2v", movie.Video[1].Extension);

            Assert.AreEqual(1, movie.Audio.Count);
            Assert.AreEqual(4, movie.Audio[0].Codec);
            Assert.AreEqual("HCA", movie.Audio[0].CodecName);
            Assert.AreEqual(48000, movie.Audio[0].SampleRate);
            Assert.AreEqual(2, movie.Audio[0].Channels);
            Assert.AreEqual(296000 / 48000.0, movie.Audio[0].Duration, 0.0001);
        }

        [Test]
        public void ExtractsVp9AsCleanIvf()
        {
            var header = new UtfBuilder("VIDEO_HDRINFO")
                .Column("width", 4)
                .Column("height", 4)
                .Column("mpeg_codec", 0)
                .Column("total_frames", 4)
                .Row(720, 540, 9, 3)
                .Build();

            byte[] ivfHeader = new byte[32];
            Encoding.ASCII.GetBytes("DKIF").CopyTo(ivfHeader, 0);
            Encoding.ASCII.GetBytes("VP90").CopyTo(ivfHeader, 8);

            // Every chunk repeats the IVF file header on the first body and then carries one frame
            // record: u32 little-endian frame size, u64 little-endian timestamp, frame bytes.
            byte[] first = Concat(ivfHeader, FrameRecord(new byte[20], 0));
            byte[] second = FrameRecord(new byte[5], 1);
            byte[] third = FrameRecord(new byte[9], 2);

            string path = WriteFile(new UsmBuilder()
                .TableChunk("@SFV", header)
                .Chunk("@SFV", first)
                .Chunk("@SFV", second)
                .Chunk("@SFV", third)
                .Build());

            Assert.IsTrue(UsmReader.TryRead(path, out var movie, out string error), error);
            Assert.AreEqual(1, movie.Video.Count);

            var output = new MemoryStream();
            long written = UsmReader.ExtractVideo(movie, 0, output);
            byte[] bytes = output.ToArray();

            Assert.AreEqual(32 + 12 + 20 + 12 + 5 + 12 + 9, bytes.Length);
            Assert.AreEqual(bytes.Length, written);
            Assert.AreEqual("DKIF", Encoding.ASCII.GetString(bytes, 0, 4));
            Assert.AreEqual("VP90", Encoding.ASCII.GetString(bytes, 8, 4));
            // The 32-byte chunk padding must not reach the file, and the first body keeps its frame.
            Assert.AreEqual(20, BitConverter.ToInt32(bytes, 32));
        }

        [Test]
        public void ExtractsElementaryStreamPerChunk()
        {
            var header = new UtfBuilder("VIDEO_HDRINFO")
                .Column("width", 4)
                .Column("height", 4)
                .Column("mpeg_codec", 0)
                .Row(720, 1600, 1)
                .Build();

            var first = new byte[40];
            var second = new byte[70];
            for (int i = 0; i < first.Length; i++) first[i] = (byte)(i + 1);
            for (int i = 0; i < second.Length; i++) second[i] = (byte)(0x80 + i);

            string path = WriteFile(new UsmBuilder()
                .TableChunk("@SFV", header)
                .Chunk("@SFV", first)
                .Chunk("@SFV", second)
                .Build());

            Assert.IsTrue(UsmReader.TryRead(path, out var movie, out string error), error);
            var output = new MemoryStream();
            UsmReader.ExtractVideo(movie, 0, output);
            byte[] bytes = output.ToArray();

            // Bodies are copied verbatim, padding included: the chunk boundary already falls on a
            // 32-byte multiple, so an external demuxer sees the same elementary stream as the game.
            Assert.AreEqual(64 + 96, bytes.Length);
            Assert.AreEqual(first[0], bytes[0]);
            Assert.AreEqual(first[39], bytes[39]);
            Assert.AreEqual(second[0], bytes[64]);
            Assert.AreEqual(second[69], bytes[64 + 69]);
        }

        [Test]
        public void ExtractWritesNextToTheOtherTracks()
        {
            var header = new UtfBuilder("VIDEO_HDRINFO")
                .Column("width", 4)
                .Column("height", 4)
                .Column("mpeg_codec", 0)
                .Row(720, 540, 9)
                .Build();
            var ivfHeader = new byte[32];
            Encoding.ASCII.GetBytes("DKIF").CopyTo(ivfHeader, 0);

            string path = WriteFile(new UsmBuilder()
                .TableChunk("@SFV", header)
                .Chunk("@SFV", Concat(ivfHeader, FrameRecord(new byte[4], 0)))
                .Build());

            Assert.IsTrue(UsmReader.TryRead(path, out var movie, out string error), error);
            movie.Name = "movie/m/live/mov_live_0001.usm";

            string folder = Path.Combine(Path.GetTempPath(), "umaviewer-movie-tests");
            string written = UsmReader.ExtractVideo(movie, 0, folder);
            temporaryFiles.Add(written);

            Assert.AreEqual("mov_live_0001.ivf", Path.GetFileName(written));
            Assert.AreEqual(32 + 12 + 4, new FileInfo(written).Length);        }

        [Test]
        public void RejectsFilesWithoutCrid()
        {
            string path = WriteFile(Encoding.ASCII.GetBytes("not a movie at all"));
            Assert.IsFalse(UsmReader.TryRead(path, out var movie, out string error));
            Assert.IsNull(movie);
            StringAssert.Contains("CRID", error);
        }

        [Test]
        public void CatalogNamesAndCategories()
        {
            Assert.AreEqual(MovieCategory.Live, MovieCatalog.CategoryOf("movie/m/live/mov_live_0001.usm"));
            Assert.AreEqual(MovieCategory.MainStory, MovieCatalog.CategoryOf("movie/m/mainstory/mainstory_header_0101.usm"));
            Assert.AreEqual(MovieCategory.StoryEvent, MovieCatalog.CategoryOf("movie/m/storyevent/mov_storyevent_logo_01_01.usm"));
            Assert.AreEqual(MovieCategory.Other, MovieCatalog.CategoryOf("movie/m/unknown/thing.usm"));
            Assert.AreEqual(MovieCategory.Other, MovieCatalog.CategoryOf(null));

            Assert.AreEqual("Heroes Op 01 01", MovieCatalog.DisplayNameOf("movie/m/heroes/mov_heroes_op_01_01.usm"));
            Assert.AreEqual("Live 0001", MovieCatalog.DisplayNameOf("movie/m/live/mov_live_0001.usm"));
            Assert.AreEqual("Mainstory Header 0101", MovieCatalog.DisplayNameOf("movie/m/mainstory/mainstory_header_0101.usm"));
            Assert.AreEqual(string.Empty, MovieCatalog.DisplayNameOf(null));
        }

        [Test]
        public void CatalogKeepsOnlyUsmMovies()
        {
            var assets = new List<UmaDatabaseEntry>
            {
                new UmaDatabaseEntry { Type = UmaFileType.movie, Name = "movie/m/race/racetitle/mov_race_rt_1001_00_01.usm", Size = 300 },
                new UmaDatabaseEntry { Type = UmaFileType.movie, Name = "movie/m/live/mov_live_0001.usm", Size = 200 },
                new UmaDatabaseEntry { Type = UmaFileType.movie, Name = "movie/m/live/notes.txt", Size = 1 },
                new UmaDatabaseEntry { Type = UmaFileType.sound, Name = "sound/bgm/1000.acb", Size = 100 },
                null
            };

            var entries = MovieCatalog.Read(assets);

            Assert.AreEqual(2, entries.Count);
            Assert.AreEqual("movie/m/live/mov_live_0001.usm", entries[0].AssetName);
            Assert.AreEqual("movie/m/race/racetitle/mov_race_rt_1001_00_01.usm", entries[1].AssetName);
            Assert.AreEqual("Live 0001", entries[0].DisplayName);
            Assert.AreEqual("mov_live_0001.usm", entries[0].FileName);
            Assert.AreEqual(200, entries[0].Size);
            Assert.AreEqual(0, MovieCatalog.Read(null).Count);
        }

        [Test]
        public void TableSkipsColumnsThatAreNotStoredPerRow()
        {
            // The CRID directory table carries a default-valued column and padding columns; the reader
            // has to ignore both instead of failing the whole table.
            var table = new UtfBuilder("CRIUSF_DIR_STREAM")
                .Column("fmtver", 4)
                .Column("name", 10)
                .Row(1, "stream.usm")
                .Build();
            table[32] = 0x34;      // Name|Default|UInt32: the value lives in the schema, not in the row
            table[37] = 0x00;      // padding column

            var parsed = UsmTable.Parse(table, 0, table.Length);

            Assert.AreEqual("CRIUSF_DIR_STREAM", parsed.Name);
            Assert.AreEqual(1, parsed.RowCount);
            Assert.IsFalse(parsed.TryGetInt(0, "fmtver", out _));
            Assert.IsFalse(parsed.TryGetString(0, "name", out _));
        }

        [Test]
        public void UnknownCodecStillReportsTheStream()
        {
            var header = new UtfBuilder("VIDEO_HDRINFO")
                .Column("width", 4)
                .Column("height", 4)
                .Column("mpeg_codec", 0)
                .Row(320, 240, 7)
                .Build();

            var movie = UsmReader.Read(new MemoryStream(new UsmBuilder().TableChunk("@SFV", header).Build()), "x.usm");

            Assert.AreEqual(1, movie.Video.Count);
            // Unrecognised codecs keep their number instead of collapsing to Unknown, so the
            // panel can say which stream it cannot play.
            Assert.AreEqual((MovieVideoCodec)7, movie.Video[0].Codec);
            Assert.AreEqual("codec 7", movie.Video[0].CodecName);
            Assert.AreEqual(".bin", movie.Video[0].Extension);
        }

        [Test]
        public void CriCipherLeavesSmallBuffersUntouchedAndDecryptsLargeChunkDeterministically()
        {
            var cipher = new UsmReader.UsmCipher(UsmReader.DefaultCriKey);
            byte[] small = new byte[0x23F];
            for (int i = 0; i < small.Length; i++) small[i] = (byte)(i & 0xFF);
            byte[] smallCopy = (byte[])small.Clone();
            cipher.DecryptVideoInPlace(small, small.Length);
            CollectionAssert.AreEqual(smallCopy, small);

            byte[] large = new byte[0x300];
            for (int i = 0; i < large.Length; i++) large[i] = (byte)((i * 31) & 0xFF);
            byte[] headerBefore = large.Take(0x40).ToArray();
            cipher.DecryptVideoInPlace(large, large.Length);
            // First 0x40 bytes stay untouched per CRI Sofdec2 spec; bytes >= 0x40 are transformed.
            CollectionAssert.AreEqual(headerBefore, large.Take(0x40).ToArray());
            Assert.IsFalse(large.Skip(0x40).SequenceEqual(Enumerable.Range(0x40, large.Length - 0x40).Select(i => (byte)((i * 31) & 0xFF))));
        }

        [Test]
        public void CachePathUsesSafeFileNameAndLength()
        {
            string tempFile = WriteFile(new byte[1234]);
            var movie = new UsmMovie { Name = "movie/m/live/mov_live_0001.usm", Path = tempFile };
            string path = UsmVideoTranscoder.CachePath(movie, Path.GetTempPath());
            Assert.AreEqual("mov_live_0001_1234.mp4", Path.GetFileName(path));
        }

        string WriteFile(byte[] bytes)
        {
            string path = Path.Combine(Path.GetTempPath(), "umaviewer-" + Guid.NewGuid().ToString("N") + ".usm");
            File.WriteAllBytes(path, bytes);
            temporaryFiles.Add(path);
            return path;
        }

        static byte[] FrameRecord(byte[] frame, int timestamp)
        {
            var record = new byte[12 + frame.Length];
            BitConverter.GetBytes(frame.Length).CopyTo(record, 0);
            BitConverter.GetBytes((long)timestamp).CopyTo(record, 4);
            frame.CopyTo(record, 12);
            return record;
        }

        static byte[] Concat(byte[] first, byte[] second)
        {
            var result = new byte[first.Length + second.Length];
            first.CopyTo(result, 0);
            second.CopyTo(result, first.Length);
            return result;
        }

        /// <summary>Minimal CRI @UTF writer: enough columns to exercise the reader, no VLData.</summary>
        sealed class UtfBuilder
        {
            readonly string name;
            readonly List<string> columns = new List<string>();
            readonly List<int> types = new List<int>();
            readonly List<object[]> rows = new List<object[]>();

            public UtfBuilder(string name)
            {
                this.name = name;
            }

            public UtfBuilder Column(string column, int type)
            {
                columns.Add(column);
                types.Add(type);
                return this;
            }

            public UtfBuilder Row(params object[] values)
            {
                rows.Add(values);
                return this;
            }

            public byte[] Build()
            {
                var strings = new List<byte>();
                int Intern(string value)
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
                    for (int start = 0; start + bytes.Length < strings.Count; start++)
                    {
                        bool match = true;
                        for (int i = 0; i < bytes.Length && match; i++)
                            match = strings[start + i] == bytes[i];
                        if (match && strings[start + bytes.Length] == 0) return start;
                    }
                    int offset = strings.Count;
                    strings.AddRange(bytes);
                    strings.Add(0);
                    return offset;
                }

                int nameOffset = Intern(name);
                var columnOffsets = new int[columns.Count];
                for (int i = 0; i < columns.Count; i++) columnOffsets[i] = Intern(columns[i]);

                int rowWidth = 0;
                for (int i = 0; i < types.Count; i++) rowWidth += types[i] == 0 ? 1 : 4;

                var rowBytes = new List<byte>();
                for (int r = 0; r < rows.Count; r++)
                {
                    for (int c = 0; c < columns.Count; c++)
                    {
                        object value = rows[r][c];
                        if (types[c] == 0) rowBytes.Add(Convert.ToByte(value));
                        else if (types[c] == 10) rowBytes.AddRange(BigEndian32(Intern((string)value)));
                        else rowBytes.AddRange(BigEndian32(Convert.ToInt32(value)));
                    }
                }

                int schemaLength = columns.Count * 5;
                int rowsOffset = 32 + schemaLength;
                int stringsOffset = rowsOffset + rowWidth * rows.Count;
                int dataOffset = stringsOffset + strings.Count;

                var table = new List<byte>();
                table.AddRange(Encoding.ASCII.GetBytes("@UTF"));
                table.AddRange(BigEndian32(dataOffset - 8));
                table.AddRange(BigEndian16(0));
                table.AddRange(BigEndian16(rowsOffset - 8));
                table.AddRange(BigEndian32(stringsOffset - 8));
                table.AddRange(BigEndian32(dataOffset - 8));
                table.AddRange(BigEndian32(nameOffset));
                table.AddRange(BigEndian16(columns.Count));
                table.AddRange(BigEndian16(rowWidth));
                table.AddRange(BigEndian32(rows.Count));

                for (int i = 0; i < columns.Count; i++)
                {
                    table.Add((byte)(0x40 | types[i]));
                    table.AddRange(BigEndian32(columnOffsets[i]));
                }

                table.AddRange(rowBytes);
                table.AddRange(strings);
                return table.ToArray();
            }
        }

        /// <summary>CRID header block plus a chunk stream with 24-byte sub-headers and 32-byte padding.</summary>
        sealed class UsmBuilder
        {
            readonly List<byte[]> headerTables = new List<byte[]>();
            readonly List<KeyValuePair<string, byte[]>> chunks = new List<KeyValuePair<string, byte[]>>();

            public UsmBuilder Header(byte[] table)
            {
                headerTables.Add(table);
                return this;
            }

            public UsmBuilder TableChunk(string tag, byte[] table)
            {
                chunks.Add(new KeyValuePair<string, byte[]>(tag, table));
                return this;
            }

            public UsmBuilder Chunk(string tag, byte[] body)
            {
                chunks.Add(new KeyValuePair<string, byte[]>(tag, body));
                return this;
            }

            public byte[] Build()
            {
                var block = new List<byte>(new byte[24]);
                for (int i = 0; i < headerTables.Count; i++)
                {
                    // A CRID-block table doubles as its chunk: the magic and size are the chunk
                    // header, so the builder's own magic and size are not repeated.
                    block.AddRange(Encoding.ASCII.GetBytes("@UTF"));
                    block.AddRange(BigEndian32(headerTables[i].Length - 8));
                    block.AddRange(headerTables[i].Skip(8));
                }

                var file = new List<byte>();
                file.AddRange(Encoding.ASCII.GetBytes("CRID"));
                file.AddRange(BigEndian32(block.Count));
                file.AddRange(block);

                for (int i = 0; i < chunks.Count; i++)
                {
                    byte[] body = chunks[i].Value;
                    int padded = (body.Length + 31) / 32 * 32;
                    file.AddRange(Encoding.ASCII.GetBytes(chunks[i].Key));
                    file.AddRange(BigEndian32(24 + padded));
                    // Real files put the body at payload + 24: a BE u16 length of 24 followed by
                    // 22 reserved bytes. Size counts the payload, so it is 24 + padded body.
                    file.AddRange(BigEndian16(24));
                    file.AddRange(new byte[22]);
                    file.AddRange(body);
                    file.AddRange(new byte[padded - body.Length]);
                }

                return file.ToArray();
            }
        }

        static byte[] BigEndian16(int value) => new[] { (byte)(value >> 8), (byte)value };

        static byte[] BigEndian32(int value) =>
            new[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value };
    }
}
