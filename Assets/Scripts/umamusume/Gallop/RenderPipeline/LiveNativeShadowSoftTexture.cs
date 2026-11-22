using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    /// <summary>Owns only the exact installed native shadow-soft Texture2D. Dispose after its shadow session.</summary>
    public sealed class LiveNativeShadowSoftTexture : IDisposable
    {
        public Texture2D Texture { get; private set; }
        public string SourcePath { get; private set; }
        public string PayloadSha256 { get; private set; }
        public int PayloadBytes { get; private set; }
        public sealed class Description
        {
            public string Name, StreamPath;
            public int Width, Height, MipCount, CompleteBytes, ColorSpace, Aniso;
            public TextureFormat Format;
            public FilterMode Filter;
            public TextureWrapMode WrapU, WrapV, WrapW;
            public float MipBias;
            public bool Readable;
            public ulong StreamOffset;
            public uint StreamBytes;
            public byte[] InlineBytes;
        }
        public static LiveNativeShadowSoftTexture ReadInstalled(string persistentPath)
        {
            if (string.IsNullOrWhiteSpace(persistentPath)) throw new ArgumentException("Supply installed Persistent directory.", nameof(persistentPath));
            string root = Directory.GetParent(Path.GetFullPath(persistentPath))?.FullName;
            if (root == null) throw new DirectoryNotFoundException("Installed native data directory missing.");
            string source; Description desc;
            using (var manager = new LiveNativeShadowSettingsReader.NativeFile(Path.Combine(root, "globalgamemanagers")))
            {
                var pointer = manager.Resource(LiveNativeShadowMath.NativeSoftTextureResource);
                source = manager.Resolve(pointer.File);
                using (var file = new LiveNativeShadowSettingsReader.NativeFile(source)) desc = ReadTextureDescription(file.Object(pointer.Id, 28));
            }
            byte[] pixels = desc.InlineBytes;
            if (desc.StreamBytes != 0)
            {
                if (pixels.Length != 0) throw new InvalidDataException("Native shadow texture has both inline and stream payloads.");
                string relative = desc.StreamPath.Replace('\\', '/');
                if (relative.Contains("..") || Path.IsPathRooted(relative) || string.IsNullOrEmpty(relative)) throw new InvalidDataException("Unsafe native shadow texture stream path.");
                string streamPath = Path.Combine(Path.GetDirectoryName(source), relative);
                var before = new FileInfo(streamPath); long length = before.Length; DateTime modified = before.LastWriteTimeUtc;
                if (desc.StreamOffset > (ulong)length || desc.StreamBytes > (ulong)length - desc.StreamOffset || desc.StreamBytes > 16 * 1024 * 1024)
                    throw new InvalidDataException("Native shadow texture stream span exceeds bounded source.");
                using (var stream = new FileStream(streamPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = new BinaryReader(stream))
                { stream.Position = (long)desc.StreamOffset; pixels = reader.ReadBytes((int)desc.StreamBytes); }
                before.Refresh(); if (before.Length != length || before.LastWriteTimeUtc != modified) throw new IOException("Native texture stream changed during read.");
                source = streamPath;
            }
            if (pixels.Length != desc.CompleteBytes) throw new InvalidDataException("Native shadow texture payload is incomplete.");
            return Create(desc, pixels, source);
        }
        public static Description ReadTextureDescription(byte[] bytes)
        {
            if (bytes == null || bytes.Length > 1024 * 1024) throw new InvalidDataException("Invalid bounded native Texture2D metadata.");
            using (var r = new BinaryReader(new MemoryStream(bytes, false), new UTF8Encoding(false, true)))
            {
                var d = new Description { Name = Text(r) };
                r.ReadInt32(); r.ReadBoolean(); r.ReadBoolean(); Align(r); // native fallback settings
                d.Width = r.ReadInt32(); d.Height = r.ReadInt32(); d.CompleteBytes = r.ReadInt32(); int stripped = r.ReadInt32();
                d.Format = (TextureFormat)r.ReadInt32(); d.MipCount = r.ReadInt32(); d.Readable = r.ReadBoolean();
                bool processed = r.ReadBoolean(); r.ReadBoolean(); Align(r); string mipGroup = Text(r);
                bool streaming = r.ReadBoolean(); Align(r); r.ReadInt32(); int images = r.ReadInt32(), dimension = r.ReadInt32();
                d.Filter = (FilterMode)r.ReadInt32(); d.Aniso = r.ReadInt32(); d.MipBias = r.ReadSingle();
                d.WrapU = (TextureWrapMode)r.ReadInt32(); d.WrapV = (TextureWrapMode)r.ReadInt32(); d.WrapW = (TextureWrapMode)r.ReadInt32();
                r.ReadInt32(); d.ColorSpace = r.ReadInt32(); int platform = Count(r, 1024 * 1024); r.ReadBytes(platform); Align(r);
                d.InlineBytes = r.ReadBytes(Count(r, 16 * 1024 * 1024)); Align(r);
                d.StreamOffset = r.ReadUInt64(); d.StreamBytes = r.ReadUInt32(); d.StreamPath = Text(r);
                if (r.BaseStream.Position != r.BaseStream.Length || stripped != 0 || processed || streaming || mipGroup.Length != 0
                    || images != 1 || dimension != 2 || platform != 0 || d.Width <= 0 || d.Height <= 0 || d.Width > 4096 || d.Height > 4096 || d.MipCount <= 0)
                    throw new NotSupportedException("Native shadow Soft texture schema/options changed; decode rather than substitute.");
                return d;
            }
        }
        public static LiveNativeShadowSoftTexture Create(Description desc, byte[] pixels, string provenance)
        {
            if (desc == null || pixels == null || string.IsNullOrWhiteSpace(provenance)) throw new ArgumentException("Native texture metadata, payload and provenance required.");
            if (pixels.Length != desc.CompleteBytes || desc.MipCount < 1 || !SystemInfo.SupportsTextureFormat(desc.Format))
                throw new NotSupportedException("Native shadow texture format/payload not supported by active device.");
            // Installed witness: Soft128x128 Alpha8,8 authored mip levels,21845 bytes,
            // bilinear/repeat,ColorSpace1. Values above always come from the resource.
            var owner = new LiveNativeShadowSoftTexture { SourcePath = provenance, PayloadBytes = pixels.Length };
            try
            {
                using (var hash = SHA256.Create()) owner.PayloadSha256 = BitConverter.ToString(hash.ComputeHash(pixels)).Replace("-", "").ToLowerInvariant();
                owner.Texture = new Texture2D(desc.Width, desc.Height, desc.Format, desc.MipCount, desc.ColorSpace == 0)
                    { name = desc.Name, filterMode = desc.Filter, anisoLevel = desc.Aniso, mipMapBias = desc.MipBias,
                        wrapModeU = desc.WrapU, wrapModeV = desc.WrapV, wrapModeW = desc.WrapW, hideFlags = HideFlags.HideAndDontSave };
                owner.Texture.LoadRawTextureData(pixels);
                owner.Texture.Apply(false, !desc.Readable); // do NOT regenerate supplied native mips.
                return owner;
            }
            catch { owner.Dispose(); throw; }
        }
        static int Count(BinaryReader r, int maximum) { int n = r.ReadInt32(); if (n < 0 || n > maximum) throw new InvalidDataException("Invalid native texture length."); return n; }
        static void Align(BinaryReader r) { long p = (r.BaseStream.Position + 3) & ~3L; if (p > r.BaseStream.Length) throw new EndOfStreamException(); r.BaseStream.Position = p; }
        static string Text(BinaryReader r) { int n = Count(r, 65536); byte[] bytes = r.ReadBytes(n); if (bytes.Length != n) throw new EndOfStreamException(); Align(r); return new UTF8Encoding(false, true).GetString(bytes); }
        public void Dispose() { if (Texture != null) { CoreUtils.Destroy(Texture); Texture = null; } }
    }
}
