using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

/// <summary>
/// Video codecs CRI stores inside a Sofdec2 (.usm) stream. The numbers are the values written in
/// VIDEO_HDRINFO.mpeg_codec and are stable across every movie shipped with the game.
/// </summary>
public enum MovieVideoCodec
{
    Unknown = 0,
    /// <summary>MPEG-1/2 elementary stream, 208 of the 485 movies (race titles and friends).</summary>
    Mpeg2 = 1,
    /// <summary>CRI's own H.264 profile: Annex B shaped, but no IDR frame and non-standard slices.</summary>
    CriH264 = 5,
    /// <summary>VP9 carried in IVF framing, 62 movies (every live movie and the main-story headers).</summary>
    Vp9 = 9
}

public sealed class MovieVideoTrack
{
    public MovieVideoCodec Codec;
    public int Width;
    public int Height;
    public int Frames;
    public int FrameRateNumerator;
    public int FrameRateDenominator;
    /// <summary>VIDEO_HDRINFO.alpha_type; the second video track of a movie carries the alpha plane.</summary>
    public bool HasAlpha;

    public double FrameRate => FrameRateDenominator > 0 ? FrameRateNumerator / (double)FrameRateDenominator : 0;
    public double Duration => FrameRate > 0 ? Frames / FrameRate : 0;

    public string CodecName
    {
        get
        {
            switch (Codec)
            {
                case MovieVideoCodec.Mpeg2: return "MPEG-2";
                case MovieVideoCodec.CriH264: return "CRI H.264";
                case MovieVideoCodec.Vp9: return "VP9";
                default: return "codec " + (int)Codec;
            }
        }
    }

    /// <summary>Extension of the elementary stream written by <see cref="UsmReader.ExtractVideo(UsmMovie, int, Stream)"/>.</summary>
    public string Extension
    {
        get
        {
            switch (Codec)
            {
                case MovieVideoCodec.Mpeg2: return ".m2v";
                case MovieVideoCodec.CriH264: return ".h264";
                case MovieVideoCodec.Vp9: return ".ivf";
                default: return ".bin";
            }
        }
    }

    /// <summary>Playback note shown by the Movies tab.</summary>
    public string PlaybackNote
    {
        get
        {
            switch (Codec)
            {
                case MovieVideoCodec.Mpeg2:
                    return "CRI Sofdec2 MPEG-2 stream — decrypted and transcoded locally via ffmpeg for in-game playback.";
                case MovieVideoCodec.CriH264:
                    return "CRI Sofdec2 H.264 stream — decrypted and transcoded locally via ffmpeg for in-game playback.";
                case MovieVideoCodec.Vp9:
                    return "CRI Sofdec2 VP9/IVF stream — decrypted and transcoded locally via ffmpeg for in-game playback.";
                default:
                    return "Unknown video codec.";
            }
        }
    }
}

public sealed class MovieAudioTrack
{
    public int Codec;
    public int SampleRate;
    public int Channels;
    public int TotalSamples;

    public double Duration => SampleRate > 0 ? TotalSamples / (double)SampleRate : 0;

    public string CodecName
    {
        get
        {
            switch (Codec)
            {
                case 2: return "ADX";
                case 4: return "HCA";
                default: return "codec " + Codec;
            }
        }
    }
}

/// <summary>
/// One CRI Sofdec2 movie: the header tables of the CRID block plus the stream list. Only metadata
/// is read here; <see cref="UsmReader.ExtractVideo(UsmMovie, int, Stream)"/> walks the chunk stream.
/// </summary>
public sealed class UsmMovie
{
    /// <summary>Asset name, e.g. movie/m/live/mov_live_0001.usm. Used to name extracted files.</summary>
    public string Name;
    /// <summary>Local file path of the .usm payload.</summary>
    public string Path;
    public readonly List<MovieVideoTrack> Video = new List<MovieVideoTrack>();
    public readonly List<MovieAudioTrack> Audio = new List<MovieAudioTrack>();

    public bool HasAlpha
    {
        get
        {
            for (int i = 0; i < Video.Count; i++)
                if (Video[i].HasAlpha) return true;
            return false;
        }
    }

    public MovieVideoTrack MainVideo => Video.Count > 0 ? Video[0] : null;
}

/// <summary>
/// A CRI @UTF table. The container reuses the format the audio code already parses, but these
/// tables carry padding columns with a zero flag byte that CriWareFormats.UtfTable rejects as
/// "unknown column flag combo", so the movie reader keeps its own tolerant copy.
/// </summary>
public sealed class UsmTable
{
    struct Column
    {
        public string Name;
        public int Type;
        public bool InRow;
        public int Offset;
    }

    const int HeaderSize = 32;

    byte[] bytes;
    int offset;
    int rowsOffset, stringsOffset, stringsLength, rowWidth, rowCount;
    Column[] columns;

    public string Name { get; private set; }
    public int RowCount => rowCount;

    static readonly int[] TypeSizes = { 1, 1, 2, 2, 4, 4, 8, 8, 4, 8, 4, 4, 16 };

    public static UsmTable Parse(byte[] buffer, int start, int length)
    {
        if (buffer == null) throw new ArgumentNullException(nameof(buffer));
        if (length < HeaderSize || start < 0 || start + length > buffer.Length)
            throw new InvalidDataException("Truncated @UTF table.");
        if (buffer[start] != (byte)'@' || buffer[start + 1] != (byte)'U' ||
            buffer[start + 2] != (byte)'T' || buffer[start + 3] != (byte)'F')
            throw new InvalidDataException("Not an @UTF table.");

        int tableSize = 8 + (int)ReadUInt32BE(buffer, start + 4);
        if (tableSize > length) throw new InvalidDataException("@UTF table size exceeds its chunk.");

        var table = new UsmTable
        {
            bytes = buffer,
            offset = start,
            rowsOffset = ReadUInt16BE(buffer, start + 10) + 8,
            stringsOffset = (int)ReadUInt32BE(buffer, start + 12) + 8,
            rowWidth = ReadUInt16BE(buffer, start + 26),
            rowCount = (int)ReadUInt32BE(buffer, start + 28)
        };
        int dataOffset = (int)ReadUInt32BE(buffer, start + 16) + 8;
        int nameOffset = (int)ReadUInt32BE(buffer, start + 20);
        int columnCount = ReadUInt16BE(buffer, start + 24);

        if (table.rowsOffset < HeaderSize || table.stringsOffset < table.rowsOffset ||
            dataOffset < table.stringsOffset || dataOffset > tableSize)
            throw new InvalidDataException("@UTF table offsets are out of bounds.");
        if (columnCount <= 0 || columnCount > 512)
            throw new InvalidDataException("@UTF table has an invalid column count.");

        table.stringsLength = dataOffset - table.stringsOffset;
        table.Name = table.String(nameOffset);
        table.columns = new Column[columnCount];

        int position = start + HeaderSize;
        int rowPosition = 0;
        for (int i = 0; i < columnCount; i++)
        {
            byte info = buffer[position];
            int nameOffsetInTable = (int)ReadUInt32BE(buffer, position + 1);
            position += 5;

            int type = info & 0x0F;
            bool inRow = (info & 0x40) != 0;
            int size = type < TypeSizes.Length ? TypeSizes[type] : 4;

            table.columns[i] = new Column
            {
                Name = table.String(nameOffsetInTable),
                Type = type,
                InRow = inRow,
                Offset = rowPosition
            };
            if (inRow) rowPosition += size;
        }

        if (rowPosition > table.rowWidth && table.rowCount > 0)
            throw new InvalidDataException("@UTF table row is narrower than its schema.");
        return table;
    }

    public int FindColumn(string name)
    {
        for (int i = 0; i < columns.Length; i++)
            if (columns[i].InRow && columns[i].Name == name) return i;
        return -1;
    }

    public bool TryGetInt(int row, string name, out long value)
    {
        value = 0;
        int column = FindColumn(name);
        if (column < 0) return false;
        return TryReadInt(row, columns[column], out value);
    }

    public bool TryGetString(int row, string name, out string value)
    {
        value = null;
        int column = FindColumn(name);
        if (column < 0) return false;
        return TryReadString(row, columns[column], out value);
    }

    public long GetInt(int row, string name, long fallback = 0) =>
        TryGetInt(row, name, out long value) ? value : fallback;

    bool TryReadInt(int row, Column column, out long value)
    {
        value = 0;
        if (row < 0 || row >= rowCount) return false;
        int position = offset + rowsOffset + row * rowWidth + column.Offset;
        switch (column.Type)
        {
            case 0: value = bytes[position]; return true;
            case 1: value = (sbyte)bytes[position]; return true;
            case 2: value = ReadUInt16BE(bytes, position); return true;
            case 3: value = (short)ReadUInt16BE(bytes, position); return true;
            case 4: value = ReadUInt32BE(bytes, position); return true;
            case 5: value = (int)ReadUInt32BE(bytes, position); return true;
            case 6:
            case 7:
                value = (long)ReadUInt64BE(bytes, position);
                return true;
            case 8:
                value = (long)BitConverter.ToSingle(Flip(bytes, position, 4), 0);
                return true;
            case 9:
                value = (long)BitConverter.ToDouble(Flip(bytes, position, 8), 0);
                return true;
            default:
                return false;
        }
    }

    bool TryReadString(int row, Column column, out string value)
    {
        value = null;
        if (row < 0 || row >= rowCount || column.Type != 10) return false;
        int position = offset + rowsOffset + row * rowWidth + column.Offset;
        value = String((int)ReadUInt32BE(bytes, position));
        return true;
    }

    string String(int stringOffset)
    {
        if (stringOffset < 0 || stringOffset >= stringsLength) return string.Empty;
        int start = offset + stringsOffset + stringOffset;
        int end = start;
        int limit = offset + stringsOffset + stringsLength;
        while (end < limit && bytes[end] != 0) end++;
        return Encoding.UTF8.GetString(bytes, start, end - start);
    }

    static byte[] Flip(byte[] source, int position, int count)
    {
        var copy = new byte[count];
        for (int i = 0; i < count; i++) copy[i] = source[position + count - 1 - i];
        return copy;
    }

    internal static int ReadUInt16BE(byte[] buffer, int position) =>
        (buffer[position] << 8) | buffer[position + 1];

    internal static uint ReadUInt32BE(byte[] buffer, int position) =>
        ((uint)buffer[position] << 24) | ((uint)buffer[position + 1] << 16) |
        ((uint)buffer[position + 2] << 8) | buffer[position + 3];

    static ulong ReadUInt64BE(byte[] buffer, int position) =>
        ((ulong)ReadUInt32BE(buffer, position) << 32) | ReadUInt32BE(buffer, position + 4);
}

/// <summary>
/// Reader for CRI Sofdec2 (.usm) movies. A USM file is a CRID header block followed by a stream of
/// tagged chunks; every chunk body is preceded by a 24-byte sub-header, and each body is padded to
/// a 32-byte multiple. Video chunks repeat the header tables (@UTF: VIDEO_HDRINFO, AUDIO_HDRINFO,
/// VIDEO_SEEKINFO, AUDIO_HEADER) before the payload starts.
///
/// Extraction writes the elementary stream of one video track. VP9 bodies carry their own IVF frame
/// record (u32 little-endian size, u64 little-endian timestamp) after the padding, so the padding has
/// to be dropped per chunk; the MPEG-2 and H.264 bodies are concatenated as they are.
/// </summary>
public static class UsmReader
{
    const int ChunkHeaderSize = 8;
    const int SubHeaderSize = 24;
    /// <summary>The header tables all sit at the front; stop scanning after this much payload.</summary>
    public const int HeaderScanLimit = 4 * 1024 * 1024;

    public static bool TryRead(string path, out UsmMovie movie, out string error)
    {
        movie = null;
        error = null;
        try
        {
            movie = Read(path);
            return true;
        }
        catch (Exception exception)
        {
            error = exception.Message;
            return false;
        }
    }

    public static UsmMovie Read(string path)
    {
        if (string.IsNullOrEmpty(path)) throw new ArgumentException("A movie path is required.", nameof(path));
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            return Read(stream, Path.GetFileName(path));
    }

    public static UsmMovie Read(Stream stream, string name)
    {
        if (stream == null) throw new ArgumentNullException(nameof(stream));
        if (!stream.CanRead || !stream.CanSeek)
            throw new ArgumentException("A seekable, readable stream is required.", nameof(stream));

        var movie = new UsmMovie { Name = name ?? string.Empty, Path = stream is FileStream file ? file.Name : string.Empty };
        var reader = new BinaryReader(stream, Encoding.ASCII, true);
        stream.Position = 0;

        string signature = ReadTag(reader);
        if (signature != "CRID") throw new InvalidDataException("Not a CRI USM file: the CRID signature is missing.");
        long headerSize = reader.ReadUInt32BigEndian();
        long payloadStart = ChunkHeaderSize + headerSize;
        if (headerSize < SubHeaderSize || payloadStart > stream.Length)
            throw new InvalidDataException("The USM header size is out of range.");

        // The CRID block repeats the chunk layout after its own 24-byte sub-header.
        ReadBlock(stream, movie, ChunkHeaderSize, (int)headerSize);

        stream.Position = payloadStart;
        long scanned = 0;
        int dataChunks = 0;
        while (stream.Position + ChunkHeaderSize <= stream.Length)
        {
            string tag = ReadTag(reader);
            if (string.IsNullOrEmpty(tag)) break;
            long size = reader.ReadUInt32BigEndian();
            long payload = stream.Position;
            long next = payload + size;
            if (size < 0 || next > stream.Length) break;

            if (size >= 2)
            {
                int subHeader = ReadUInt16BigEndian(reader);
                long body = payload + subHeader;
                int bodyLength = (int)(next - body);
                if (bodyLength >= 4 && subHeader >= SubHeaderSize)
                {
                    if (IsTable(stream, reader, body, bodyLength))
                        ReadTable(stream, reader, movie, body, bodyLength);
                    else if (IsData(tag) && !IsComment(stream, reader, body))
                        dataChunks++;
                }
            }

            stream.Position = next;
            scanned += size;
            if (dataChunks >= 2 && movie.Video.Count > 0) break;
            if (scanned > HeaderScanLimit) break;
        }

        return movie;
    }

    /// <summary>Umamusume's shared 64-bit CRI Sofdec2 / HCA key (same key as UmaWaveStream).</summary>
    public const ulong DefaultCriKey = 75923756697503UL;

    /// <summary>CRI Sofdec2 32-byte rolling XOR mask derived from a 64-bit key.</summary>
    public sealed class UsmCipher
    {
        readonly byte[] mask1;
        readonly byte[] mask2;

        public UsmCipher(ulong key)
        {
            byte[] k = BitConverter.GetBytes(key);
            if (!BitConverter.IsLittleEndian) Array.Reverse(k);

            var t = new byte[32];
            t[0x00] = k[0];
            t[0x01] = k[1];
            t[0x02] = k[2];
            t[0x03] = unchecked((byte)(k[3] - 0x34));
            t[0x04] = unchecked((byte)(k[4] + 0xF9));
            t[0x05] = (byte)(k[5] ^ 0x13);
            t[0x06] = unchecked((byte)(k[6] + 0x61));
            t[0x07] = (byte)(t[0x00] ^ 0xFF);
            t[0x08] = unchecked((byte)(t[0x01] + t[0x02]));
            t[0x09] = unchecked((byte)(t[0x01] - t[0x07]));
            t[0x0A] = (byte)(t[0x02] ^ 0xFF);
            t[0x0B] = (byte)(t[0x01] ^ 0xFF);
            t[0x0C] = unchecked((byte)(t[0x0B] + t[0x09]));
            t[0x0D] = unchecked((byte)(t[0x08] - t[0x03]));
            t[0x0E] = (byte)(t[0x0D] ^ 0xFF);
            t[0x0F] = unchecked((byte)(t[0x0A] - t[0x0B]));
            t[0x10] = unchecked((byte)(t[0x08] - t[0x0F]));
            t[0x11] = (byte)(t[0x10] ^ t[0x07]);
            t[0x12] = (byte)(t[0x0F] ^ 0xFF);
            t[0x13] = (byte)(t[0x03] ^ 0x10);
            t[0x14] = unchecked((byte)(t[0x04] - 0x32));
            t[0x15] = unchecked((byte)(t[0x05] + 0xED));
            t[0x16] = (byte)(t[0x06] ^ 0xF3);
            t[0x17] = unchecked((byte)(t[0x13] - t[0x0F]));
            t[0x18] = unchecked((byte)(t[0x15] + t[0x07]));
            t[0x19] = unchecked((byte)(0x21 - t[0x13]));
            t[0x1A] = (byte)(t[0x14] ^ t[0x17]);
            t[0x1B] = unchecked((byte)(t[0x16] + t[0x16]));
            t[0x1C] = unchecked((byte)(t[0x17] + 0x44));
            t[0x1D] = unchecked((byte)(t[0x03] + t[0x04]));
            t[0x1E] = unchecked((byte)(t[0x05] - t[0x16]));
            t[0x1F] = (byte)(t[0x1D] ^ t[0x13]);

            mask1 = t;
            mask2 = new byte[32];
            for (int i = 0; i < 32; i++) mask2[i] = (byte)(mask1[i] ^ 0xFF);
        }

        public void DecryptVideoInPlace(byte[] data, int length)
        {
            int size = length - 0x40;
            if (size < 0x200) return;

            var mk2 = new byte[32];
            Buffer.BlockCopy(mask2, 0, mk2, 0, 32);
            for (int i = 0x100; i < size; i++)
            {
                int slot = i & 0x1F;
                data[0x40 + i] ^= mk2[slot];
                mk2[slot] = (byte)(data[0x40 + i] ^ mask2[slot]);
            }

            var mk1 = new byte[32];
            Buffer.BlockCopy(mask1, 0, mk1, 0, 32);
            for (int i = 0; i < 0x100; i++)
            {
                int slot = i & 0x1F;
                mk1[slot] ^= data[0x140 + i];
                data[0x40 + i] ^= mk1[slot];
            }
        }
    }

    /// <summary>Copies the elementary stream of one video track (0 = main, 1 = alpha) to <paramref name="destination"/>.</summary>
    public static long ExtractVideo(UsmMovie movie, int track, Stream destination)
        => ExtractVideo(movie, track, destination, 0UL, false);

    /// <summary>Copies and optionally CRI-decrypts one video track (0 = main, 1 = alpha) with padding stripped.</summary>
    public static long ExtractVideo(UsmMovie movie, int track, Stream destination, ulong decryptionKey, bool stripPadding = true)
    {
        if (movie == null) throw new ArgumentNullException(nameof(movie));
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        if (track < 0 || track >= movie.Video.Count)
            throw new ArgumentOutOfRangeException(nameof(track), "The movie has no video track " + track + ".");
        if (string.IsNullOrEmpty(movie.Path) || !File.Exists(movie.Path))
            throw new FileNotFoundException("The movie payload is not on disk.", movie.Path);

        var cipher = decryptionKey != 0UL ? new UsmCipher(decryptionKey) : null;
        using (var stream = new FileStream(movie.Path, FileMode.Open, FileAccess.Read, FileShare.Read))
            return CopyVideo(stream, movie.Video[track], track == 0 ? "@SFV" : "@ALP", destination, cipher, stripPadding);
    }

    /// <summary>Writes one track next to the other extractions and returns the file path.</summary>
    public static string ExtractVideo(UsmMovie movie, int track, string folder)
        => ExtractVideo(movie, track, folder, 0UL, false);

    public static string ExtractVideo(UsmMovie movie, int track, string folder, ulong decryptionKey, bool stripPadding = true)
    {
        if (movie == null) throw new ArgumentNullException(nameof(movie));
        if (track < 0 || track >= movie.Video.Count)
            throw new ArgumentOutOfRangeException(nameof(track), "The movie has no video track " + track + ".");
        if (string.IsNullOrEmpty(folder)) throw new ArgumentException("An output folder is required.", nameof(folder));

        Directory.CreateDirectory(folder);
        string name = Path.GetFileNameWithoutExtension(movie.Name);
        if (string.IsNullOrEmpty(name)) name = Path.GetFileNameWithoutExtension(movie.Path);
        if (string.IsNullOrEmpty(name)) name = "movie";
        if (track > 0) name += "_alpha" + track;

        string file = Path.Combine(folder, name + movie.Video[track].Extension);
        using (var output = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.None))
            ExtractVideo(movie, track, output, decryptionKey, stripPadding);
        return file;
    }

    /// <summary>Extracts the primary @SFA audio stream (HCA or ADX) with chunk padding removed.</summary>
    public static long ExtractAudio(UsmMovie movie, Stream destination)
    {
        if (movie == null) throw new ArgumentNullException(nameof(movie));
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        if (movie.Audio.Count == 0) return 0;
        if (string.IsNullOrEmpty(movie.Path) || !File.Exists(movie.Path))
            throw new FileNotFoundException("The movie payload is not on disk.", movie.Path);

        using (var source = new FileStream(movie.Path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var reader = new BinaryReader(source, Encoding.ASCII, true);
            var buffer = new byte[64 * 1024];
            long headerSize = reader.ReadUInt32BigEndianAt(4);
            source.Position = ChunkHeaderSize + headerSize;

            long written = 0;
            while (source.Position + ChunkHeaderSize <= source.Length)
            {
                string chunkTag = ReadTag(reader);
                if (string.IsNullOrEmpty(chunkTag)) break;
                long size = reader.ReadUInt32BigEndian();
                long payload = source.Position;
                long next = payload + size;
                if (size < 0 || next > source.Length) break;

                if (chunkTag == "@SFA" && size >= SubHeaderSize)
                {
                    int subHeader = ReadUInt16BigEndian(reader);
                    int padding = ReadUInt16BigEndian(reader);
                    int channel = reader.ReadByte();
                    reader.ReadBytes(2);
                    int payloadType = reader.ReadByte();
                    long body = payload + subHeader;
                    long bodyLength = size - subHeader - padding;
                    if (channel == 0 && payloadType == 0 && bodyLength > 0 && body + bodyLength <= next)
                        written += CopyRange(source, body, bodyLength, destination, buffer);
                }

                source.Position = next;
            }
            return written;
        }
    }

    static long CopyVideo(Stream source, MovieVideoTrack track, string tag, Stream destination,
        UsmCipher cipher, bool stripPadding)
    {
        var reader = new BinaryReader(source, Encoding.ASCII, true);
        var buffer = new byte[64 * 1024];
        long headerSize = reader.ReadUInt32BigEndianAt(4);
        source.Position = ChunkHeaderSize + headerSize;

        long written = 0;
        while (source.Position + ChunkHeaderSize <= source.Length)
        {
            string chunkTag = ReadTag(reader);
            if (string.IsNullOrEmpty(chunkTag)) break;
            long size = reader.ReadUInt32BigEndian();
            long payload = source.Position;
            long next = payload + size;
            if (size < 0 || next > source.Length) break;

            if (chunkTag == tag && size >= 2)
            {
                int subHeader = ReadUInt16BigEndian(reader);
                int padding = stripPadding && size >= 4 ? ReadUInt16BigEndian(reader) : 0;
                int channel = stripPadding && size >= 5 ? ReadByteAt(source, payload + 4) : 0;
                int payloadType = stripPadding && size >= 8 ? ReadByteAt(source, payload + 7) : 0;
                long body = payload + subHeader;
                long bodyLength = next - body - padding;
                if (bodyLength > 0 && channel == 0 && payloadType == 0 &&
                    !IsTable(source, reader, body, (int)Math.Min(bodyLength, 4)) &&
                    !IsComment(source, reader, body))
                {
                    if (cipher != null)
                    {
                        byte[] chunkBytes = ReadExact(source, body, (int)bodyLength);
                        cipher.DecryptVideoInPlace(chunkBytes, chunkBytes.Length);
                        if (track.Codec == MovieVideoCodec.Vp9)
                            written += WriteIvfChunk(chunkBytes, chunkBytes.Length, destination);
                        else
                        {
                            destination.Write(chunkBytes, 0, chunkBytes.Length);
                            written += chunkBytes.Length;
                        }
                    }
                    else if (track.Codec == MovieVideoCodec.Vp9)
                    {
                        written += CopyIvfFrame(source, reader, body, bodyLength, destination, buffer);
                    }
                    else
                    {
                        written += CopyRange(source, body, bodyLength, destination, buffer);
                    }
                }
            }

            source.Position = next;
        }
        return written;
    }

    static int ReadByteAt(Stream stream, long offset)
    {
        stream.Position = offset;
        return stream.ReadByte();
    }

    static byte[] ReadExact(Stream stream, long start, int length)
    {
        stream.Position = start;
        var result = new byte[length];
        int offset = 0;
        while (offset < length)
        {
            int got = stream.Read(result, offset, length - offset);
            if (got <= 0) break;
            offset += got;
        }
        return result;
    }

    static long WriteIvfChunk(byte[] chunk, int length, Stream destination)
    {
        int start = 0;
        int size = length;
        long written = 0;
        if (size >= 32 && chunk[0] == (byte)'D' && chunk[1] == (byte)'K' && chunk[2] == (byte)'I' && chunk[3] == (byte)'F')
        {
            destination.Write(chunk, 0, 32);
            written += 32;
            start = 32;
            size -= 32;
        }
        if (size < 12) return written;
        int frameSize = chunk[start] | (chunk[start + 1] << 8) | (chunk[start + 2] << 16) | (chunk[start + 3] << 24);
        if (frameSize <= 0 || 12 + frameSize > size) return written;
        destination.Write(chunk, start, 12 + frameSize);
        return written + 12 + frameSize;
    }

    /// <summary>
    /// Writes one IVF frame record (12-byte record header plus the frame) and drops the chunk padding.
    /// The first body of a VP9 stream starts with the 32-byte IVF file header and then carries the
    /// first frame, so the prefix is written and the same body continues as a record.
    /// </summary>
    static long CopyIvfFrame(Stream source, BinaryReader reader, long body, long length, Stream destination, byte[] buffer)
    {
        long start = body;
        long size = length;
        long written = 0;

        source.Position = start;
        byte[] head = reader.ReadBytes(12);
        if (head.Length < 12) return 0;

        if (head[0] == (byte)'D' && head[1] == (byte)'K' && head[2] == (byte)'I' && head[3] == (byte)'F')
        {
            long copied = Math.Min(size, 32);
            written += CopyRange(source, start, copied, destination, buffer);
            start += copied;
            size -= copied;
            if (size < 12) return written;

            source.Position = start;
            head = reader.ReadBytes(12);
            if (head.Length < 12) return written;
        }

        long frameSize = head[0] | ((long)head[1] << 8) | ((long)head[2] << 16) | ((long)head[3] << 24);
        if (frameSize <= 0 || 12 + frameSize > size) return written;

        destination.Write(head, 0, 12);
        CopyRange(source, start + 12, frameSize, destination, buffer);
        return written + 12 + frameSize;
    }

    static long CopyRange(Stream source, long start, long length, Stream destination, byte[] buffer)
    {
        source.Position = start;
        long remaining = length;
        while (remaining > 0)
        {
            int count = (int)Math.Min(buffer.Length, remaining);
            int read = source.Read(buffer, 0, count);
            if (read <= 0) break;
            destination.Write(buffer, 0, read);
            remaining -= read;
        }
        return length - remaining;
    }

    static void ReadBlock(Stream stream, UsmMovie movie, long start, int length)
    {
        var reader = new BinaryReader(stream, Encoding.ASCII, true);
        long end = start + length;
        long position = start + SubHeaderSize;
        while (position + ChunkHeaderSize <= end)
        {
            stream.Position = position;
            string tag = ReadTag(reader);
            if (string.IsNullOrEmpty(tag)) break;
            long size = reader.ReadUInt32BigEndian();
            long payload = stream.Position;
            if (size < 0 || payload + size > end) break;

            // Inside the CRID block an @UTF chunk is the table itself: its size field counts from the
            // table body, so there is no repeated magic and no 24-byte sub-header.
            if (tag == "@UTF")
            {
                ReadTable(stream, reader, movie, position, (int)(ChunkHeaderSize + size));
            }
            else if (size >= 2)
            {
                int subHeader = ReadUInt16BigEndian(reader);
                long body = payload + subHeader;
                int bodyLength = (int)(payload + size - body);
                if (bodyLength >= 4 && IsTable(stream, reader, body, bodyLength))
                    ReadTable(stream, reader, movie, body, bodyLength);
            }

            position = payload + size;
        }
    }

    static void ReadTable(Stream stream, BinaryReader reader, UsmMovie movie, long body, int length)
    {
        stream.Position = body;
        byte[] bytes = reader.ReadBytes(length);
        if (bytes.Length < length) return;

        UsmTable table;
        try
        {
            table = UsmTable.Parse(bytes, 0, length);
        }
        catch (InvalidDataException)
        {
            return;
        }

        if (table.Name == "VIDEO_HDRINFO" && table.RowCount > 0)
        {
            var track = new MovieVideoTrack
            {
                Codec = (MovieVideoCodec)(int)table.GetInt(0, "mpeg_codec"),
                Width = (int)table.GetInt(0, "width"),
                Height = (int)table.GetInt(0, "height"),
                Frames = (int)table.GetInt(0, "total_frames"),
                FrameRateNumerator = (int)table.GetInt(0, "framerate_n"),
                FrameRateDenominator = (int)table.GetInt(0, "framerate_d"),
                HasAlpha = table.GetInt(0, "alpha_type") != 0
            };
            movie.Video.Add(track);
        }
        else if (table.Name == "AUDIO_HDRINFO" && table.RowCount > 0)
        {
            movie.Audio.Add(new MovieAudioTrack
            {
                Codec = (int)table.GetInt(0, "audio_codec"),
                SampleRate = (int)table.GetInt(0, "sampling_rate"),
                Channels = (int)table.GetInt(0, "num_channels"),
                TotalSamples = (int)table.GetInt(0, "total_samples")
            });
        }
    }

    static bool IsData(string tag) =>
        tag == "@SFV" || tag == "@ALP" || tag == "@SFA" || tag == "@SBT" || tag == "@CUE";

    static bool IsTable(Stream stream, BinaryReader reader, long body, int length)
    {
        if (length < 4 || body < 0 || body + 4 > stream.Length) return false;
        long position = stream.Position;
        stream.Position = body;
        byte[] head = reader.ReadBytes(4);
        stream.Position = position;
        return head.Length == 4 && head[0] == (byte)'@' && head[1] == (byte)'U' &&
               head[2] == (byte)'T' && head[3] == (byte)'F';
    }

    static bool IsComment(Stream stream, BinaryReader reader, long body)
    {
        if (body < 0 || body + 1 > stream.Length) return false;
        long position = stream.Position;
        stream.Position = body;
        int value = stream.ReadByte();
        stream.Position = position;
        return value == (byte)'#';
    }

    static string ReadTag(BinaryReader reader)
    {
        byte[] tag = reader.ReadBytes(4);
        if (tag.Length < 4) return null;
        var text = new StringBuilder(4);
        for (int i = 0; i < 4; i++)
        {
            if (tag[i] < 0x20 || tag[i] > 0x7E) return null;
            text.Append((char)tag[i]);
        }
        return text.ToString();
    }

    static int ReadUInt16BigEndian(this BinaryReader reader)
    {
        int high = reader.ReadByte();
        int low = reader.ReadByte();
        if (low < 0) throw new EndOfStreamException();
        return (high << 8) | low;
    }

    static long ReadUInt32BigEndian(this BinaryReader reader)
    {
        long value = 0;
        for (int i = 0; i < 4; i++)
        {
            int next = reader.ReadByte();
            if (next < 0) throw new EndOfStreamException();
            value = (value << 8) | (uint)next;
        }
        return value;
    }

    static long ReadUInt32BigEndianAt(this BinaryReader reader, long position)
    {
        long previous = reader.BaseStream.Position;
        reader.BaseStream.Position = position;
        try
        {
            return reader.ReadUInt32BigEndian();
        }
        finally
        {
            reader.BaseStream.Position = previous;
        }
    }
}
