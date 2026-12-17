// Adapted from the supplied CGSSViewer/Assets/Scripts/Assets/Lz4Block.cs.
using System;

namespace UmaViewerExternal.Cgss
{
    /// <summary>
    /// Decoder for a raw LZ4 block -- the payload of CGSS's asset container.
    ///
    /// Unity ships no LZ4 block decoder, and the container is not a frame format
    /// (no magic, no checksum), so this is the whole of the spec:
    /// a sequence of (token, literals, offset, match) groups, repeated to the end.
    /// </summary>
    internal static class Lz4Block
    {
        const int MinMatch = 4;

        public static byte[] Decompress(byte[] src, int srcOffset, int srcLength, int expectedSize)
        {
            if (expectedSize < 0 || expectedSize > 64 << 20 || srcOffset < 0 || srcLength < 0 || srcLength > src.Length - srcOffset) throw new ArgumentOutOfRangeException(nameof(expectedSize));
            var dst = new byte[expectedSize];

            int sp = srcOffset;
            int sEnd = srcOffset + srcLength;
            int dp = 0;

            while (sp < sEnd)
            {
                int token = src[sp++];

                int literals = token >> 4;
                if (literals == 15) literals = checked(literals + ReadLength(src, ref sp, sEnd));
                if (literals > 0)
                {
                    if (literals > dst.Length - dp || literals > sEnd - sp)
                        throw new InvalidOperationException("LZ4: literal run past end of block");
                    Buffer.BlockCopy(src, sp, dst, dp, literals);
                    sp += literals;
                    dp += literals;
                }

                // The final sequence ends after its literals, with no match.
                if (sp >= sEnd) break;

                if (sp + 2 > sEnd) throw new InvalidOperationException("LZ4: truncated match offset");
                int offset = src[sp] | (src[sp + 1] << 8);
                sp += 2;
                if (offset == 0 || offset > dp)
                    throw new InvalidOperationException($"LZ4: match offset {offset} outside {dp} bytes of output");

                int match = token & 0x0F;
                if (match == 15) match = checked(match + ReadLength(src, ref sp, sEnd));
                match = checked(match + MinMatch);
                if (match > dst.Length - dp)
                    throw new InvalidOperationException("LZ4: match run past end of block");

                // Byte-at-a-time: matches may overlap their own output
                // (offset < match), which a block copy would get wrong.
                int mp = dp - offset;
                for (int i = 0; i < match; i++) dst[dp + i] = dst[mp + i];
                dp += match;
            }

            if (dp != expectedSize)
                throw new InvalidOperationException($"LZ4: produced {dp} bytes, header promised {expectedSize}");
            return dst;
        }

        static int ReadLength(byte[] src, ref int sp, int sEnd)
        {
            int len = 0;
            int b;
            do
            {
                if (sp >= sEnd) throw new InvalidOperationException("LZ4: truncated length");
                b = src[sp++];
                len = checked(len + b);
            } while (b == 255);
            return len;
        }
    }
}
