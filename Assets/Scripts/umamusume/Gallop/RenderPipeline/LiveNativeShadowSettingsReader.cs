using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// Reads installed native quality/pipeline objects, following serialized PPtrs and
    /// MonoScript identity. No AssetDatabase, game native plug-in, current URP defaults,
    /// Config writes, or deserialization/execution of proprietary managed scripts.
    /// </summary>
    public static class LiveNativeShadowSettingsReader
    {
        public sealed class Settings
        {
            public string SourcePath { get; internal set; }
            public string PipelineSha256 { get; internal set; }
            public string QualityName { get; internal set; }
            public bool MainShadows { get; internal set; }
            public bool AdditionalShadows { get; internal set; }
            public bool SoftShadows { get; internal set; }
            public int MainAtlas { get; internal set; }
            public int AdditionalAtlas { get; internal set; }
            public int CascadeCount { get; internal set; }
            public Vector3 CascadeSplit { get; internal set; }
            public float ShadowDistance { get; internal set; }
            public float DefaultDepthBias { get; internal set; }
            public float DefaultNormalBias { get; internal set; }
            public int AdditionalLightsPerObject { get; internal set; }
            public ShadowResolution DefaultResolution { get; internal set; }
            public int MainLightMode { get; internal set; }
            public int AdditionalLightMode { get; internal set; }

            public LiveNativeShadowCameraParameters ForCamera(Camera camera, bool nativeRealShadow,
                Texture2D nativeSoftTexture, float? nativeMaxShadowDistance = null,
                LiveNativeShadowCascadeOffset cascadeOffset = null, Func<Light, Vector2> effectiveNativeBias = null)
            {
                if (camera == null) throw new ArgumentNullException(nameof(camera));
                if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
                    throw new NotSupportedException("Installed October shadow shader/device contract is verified for D3D11 only; supply an explicitly decoded device policy.");
                int maximum = 256;
                int perObjectCapacity = 8; // Native desktop0x5C08AB0/0x5C08B40, not per-object asset limit.
                bool box = false; // Native WindowsD3D11 ctor; no mobile box-filter substitution.
                return new LiveNativeShadowCameraParameters(nativeRealShadow, MainShadows, AdditionalShadows,
                    SoftShadows, box, MainAtlas, MainAtlas, AdditionalAtlas, AdditionalAtlas,
                    CascadeCount, CascadeSplit, Mathf.Min(nativeMaxShadowDistance ?? ShadowDistance, camera.farClipPlane),
                    DefaultResolution, maximum, perObjectCapacity, nativeSoftTexture,
                    effectiveNativeBias ?? AuthoredLightBias, SourcePath + " #" + PipelineSha256, cascadeOffset);
            }
            static Vector2 AuthoredLightBias(Light light)
            {
                if (light == null) throw new ArgumentNullException(nameof(light));
                return new Vector2(light.shadowBias, light.shadowNormalBias);
            }
        }
        internal readonly struct Pointer
        {
            internal readonly int File;
            internal readonly long Id;
            internal Pointer(int file, long id) { File = file; Id = id; }
        }
        sealed class Quality
        {
            internal string Name;
            internal ShadowResolution Resolution;
            internal Pointer Pipeline;
        }
        public static Settings ReadInstalled(string persistentPath, string nativeQualityName = null)
        {
            if (string.IsNullOrWhiteSpace(persistentPath)) throw new ArgumentException("Supply installed Persistent directory.", nameof(persistentPath));
            string root = Directory.GetParent(Path.GetFullPath(persistentPath))?.FullName;
            if (root == null) throw new DirectoryNotFoundException("Installed native data directory not found.");
            using (var managers = new NativeFile(Path.Combine(root, "globalgamemanagers")))
            {
                byte[] qualityObject = managers.UniqueClass(47); byte[] graphics = managers.UniqueClass(30);
                var qualities = ReadQualities(qualityObject, out int current);
                Quality quality = nativeQualityName == null ? qualities[current] : qualities.SingleOrDefault(q => q.Name == nativeQualityName)
                    ?? throw new InvalidDataException("Installed native quality entry not found: " + nativeQualityName);
                Pointer pipeline = quality.Pipeline.Id != 0 ? quality.Pipeline : GraphicsPipeline(graphics);
                string file = managers.Resolve(pipeline.File);
                using (var native = new NativeFile(file))
                {
                    byte[] bytes = native.Object(pipeline.Id, 114);
                    using (var r = Reader(bytes))
                    {
                        Pointer owner = PPtr(r); r.ReadByte(); Align(r); Pointer script = PPtr(r);
                        if (owner.Id != 0 || owner.File != 0) throw new InvalidDataException("Native pipeline is not a ScriptableObject.");
                        string scriptFile = native.Resolve(script.File);
                        using (var scripts = new NativeFile(scriptFile))
                        using (var sr = Reader(scripts.Object(script.Id, 115)))
                        {
                            Text(sr); Skip(sr, 20);
                            if (Text(sr) != "UniversalRenderPipelineAsset" || Text(sr) != "UnityEngine.Rendering.Universal"
                                || Text(sr) != "Unity.RenderPipelines.Universal.Runtime")
                                throw new InvalidDataException("Native render-pipeline PPtr is not the decoded URP asset schema.");
                        }
                    }
                    Settings settings = ReadPipeline(bytes);
                    settings.SourcePath = file; settings.PipelineSha256 = Hash(bytes); settings.QualityName = quality.Name;
                    settings.DefaultResolution = quality.Resolution;
                    return settings;
                }
            }
        }
        public static Settings ReadPipeline(byte[] bytes)
        {
            using (var r = Reader(bytes))
            {
                PPtr(r); r.ReadByte(); Align(r); PPtr(r); Text(r);
                // Installed native2022.3/URP14 serialized schema version11. Sequential
                // fields are verified against its396-byte object, not absolute path IDs.
                int version = r.ReadInt32(); int previous = r.ReadInt32();
                if (version != 11 || previous != 11) throw new NotSupportedException("Unsupported native render-pipeline asset version.");
                r.ReadInt32(); PPtr(r); int renderers = Count(r, 256); for (int i = 0; i < renderers; i++) PPtr(r);
                r.ReadInt32(); // default renderer
                Bool(r); Bool(r); r.ReadInt32(); Bool(r); // depth, opaque, downsampling, terrain
                Bool(r); r.ReadInt32(); r.ReadInt32(); r.ReadSingle(); // HDR, precision, MSAA, render scale
                r.ReadInt32(); Bool(r); r.ReadSingle(); Bool(r); r.ReadInt32(); r.ReadInt32(); // upscaling,FSR,LOD,SH
                var result = new Settings();
                result.MainLightMode = r.ReadInt32(); result.MainShadows = Bool(r); result.MainAtlas = r.ReadInt32();
                result.AdditionalLightMode = r.ReadInt32(); result.AdditionalLightsPerObject = r.ReadInt32();
                result.AdditionalShadows = Bool(r); result.AdditionalAtlas = r.ReadInt32();
                r.ReadInt32(); r.ReadInt32(); r.ReadInt32(); // native resolution tiers (Gallop pass uses Light.shadowResolution instead)
                Bool(r); Bool(r); // probe flags
                result.ShadowDistance = r.ReadSingle(); result.CascadeCount = r.ReadInt32();
                float split2 = r.ReadSingle(); var split3 = new Vector2(r.ReadSingle(), r.ReadSingle());
                var split4 = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                r.ReadSingle(); result.DefaultDepthBias = r.ReadSingle(); result.DefaultNormalBias = r.ReadSingle();
                result.SoftShadows = Bool(r);
                result.CascadeSplit = result.CascadeCount == 2 ? new Vector3(split2, 0, 0)
                    : result.CascadeCount == 3 ? new Vector3(split3.x, split3.y, 0) : result.CascadeCount == 4 ? split4 : Vector3.zero;
                if (result.CascadeCount < 1 || result.CascadeCount > 4 || result.MainAtlas <= 0 || result.AdditionalAtlas <= 0
                    || !LiveNativeShadowMath.Finite(result.ShadowDistance) || result.ShadowDistance <= 0)
                    throw new InvalidDataException("Native shadow pipeline schema validation failed.");
                result.MainShadows &= result.MainLightMode != 0;
                result.AdditionalShadows &= result.AdditionalLightMode != 0;
                return result;
            }
        }
        static List<Quality> ReadQualities(byte[] bytes, out int current)
        {
            using (var r = Reader(bytes))
            {
                current = r.ReadInt32(); int count = Count(r, 128); var result = new List<Quality>(count);
                for (int i = 0; i < count; i++)
                {
                    var q = new Quality { Name = Text(r) }; r.ReadInt32(); r.ReadInt32(); q.Resolution = (ShadowResolution)r.ReadInt32();
                    Skip(r, 32); // projection,cascades,distance,near,split2,split4
                    Skip(r, 12); int mipmaps = Count(r, 1024); Skip(r, mipmaps * 8);
                    Skip(r, 8); Skip(r, 5); Align(r); // anisotropic,AA,five flags
                    Skip(r, 16); Skip(r, 3); Align(r); // vsync,GI,LOD + stream flags
                    Skip(r, 28); r.ReadByte(); Align(r); r.ReadSingle();
                    q.Pipeline = PPtr(r); Align(r); Skip(r, 36); Align(r);
                    if ((int)q.Resolution < 0 || (int)q.Resolution > 3) throw new InvalidDataException("Invalid native quality shadow resolution.");
                    result.Add(q);
                }
                int groups = Count(r, 1024); for (int i = 0; i < groups; i++) Text(r); r.ReadInt32();
                if (r.BaseStream.Position != r.BaseStream.Length || current < 0 || current >= result.Count)
                    throw new InvalidDataException("Native QualitySettings schema changed.");
                return result;
            }
        }
        static Pointer GraphicsPipeline(byte[] bytes)
        {
            using (var r = Reader(bytes))
            {
                // GraphicsSettings class30: seven builtin shader settings, video mode,
                // always/preloaded shaders, preload limit, sprite material, pipeline PPtr.
                for (int i = 0; i < 7; i++) { r.ReadInt32(); PPtr(r); }
                r.ReadInt32(); int included = Count(r, 65536); for (int i = 0; i < included; i++) PPtr(r);
                int preload = Count(r, 65536); for (int i = 0; i < preload; i++) PPtr(r);
                r.ReadSingle(); PPtr(r); return PPtr(r);
            }
        }
        static BinaryReader Reader(byte[] bytes)
        {
            if (bytes == null || bytes.Length > 1024 * 1024) throw new InvalidDataException("Oversized native settings object.");
            return new BinaryReader(new MemoryStream(bytes, false), new UTF8Encoding(false, true));
        }
        static void Align(BinaryReader r) { long p = (r.BaseStream.Position + 3) & ~3L; if (p > r.BaseStream.Length) throw new EndOfStreamException(); r.BaseStream.Position = p; }
        static bool Bool(BinaryReader r) { byte b = r.ReadByte(); if (b > 1) throw new InvalidDataException("Invalid native bool."); Align(r); return b != 0; }
        static Pointer PPtr(BinaryReader r) => new Pointer(r.ReadInt32(), r.ReadInt64());
        static int Count(BinaryReader r, int max) { int n = r.ReadInt32(); if (n < 0 || n > max) throw new InvalidDataException("Invalid bounded native array."); return n; }
        static void Skip(BinaryReader r, int count) { if (count < 0 || count > r.BaseStream.Length - r.BaseStream.Position) throw new EndOfStreamException(); r.BaseStream.Position += count; }
        static string Text(BinaryReader r) { int n = Count(r, 65536); byte[] b = r.ReadBytes(n); if (b.Length != n) throw new EndOfStreamException(); Align(r); return new UTF8Encoding(false, true).GetString(b); }
        static string Hash(byte[] bytes) { using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant(); }

        // Bounded file-backed v22 index. Only type table and requested small objects are
        // allocated; no million-object list or arbitrary native assemblies are loaded.
        internal sealed class NativeFile : IDisposable
        {
            readonly BinaryReader r;
            readonly string path;
            readonly long table, data, originalLength;
            readonly DateTime modified;
            readonly int count;
            readonly int[] classes;
            readonly List<string> externals = new List<string>();
            internal NativeFile(string filename)
            {
                path = Path.GetFullPath(filename); var info = new FileInfo(path); originalLength = info.Length; modified = info.LastWriteTimeUtc;
                r = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), new UTF8Encoding(false, true));
                try
                {
                    BE32(); BE32(); uint version = BE32(); BE32(); byte endian = r.ReadByte(); Skip(r, 3);
                    if (version != 22 || endian != 0) throw new NotSupportedException("Native shadow settings require little-endian serialized-file v22.");
                    BE32(); long size = BE64(); data = BE64(); BE64();
                    if (size != originalLength || data < 48 || data > size) throw new InvalidDataException("Truncated native settings file.");
                    CString(); r.ReadInt32(); if (r.ReadBoolean()) throw new NotSupportedException("Embedded native typetree not supported by this exact settings layout.");
                    int n = Count(r, 65536); classes = new int[n];
                    for (int i = 0; i < n; i++) { int c = r.ReadInt32(); classes[i] = c; r.ReadByte(); r.ReadInt16(); Skip(r, c == 114 ? 32 : 16); }
                    count = Count(r, 4000000); Align(r); table = r.BaseStream.Position;
                    long end = checked(table + count * 24L); if (end > data) throw new InvalidDataException("Invalid native object table.");
                    r.BaseStream.Position = end;
                    int scripts = Count(r, 65536); for (int i = 0; i < scripts; i++) { r.ReadInt32(); Align(r); r.ReadInt64(); }
                    int ext = Count(r, 65536); for (int i = 0; i < ext; i++) { CString(); Skip(r, 20); externals.Add(CString()); }
                }
                catch { r.Dispose(); throw; }
            }
            uint BE32() { uint v = r.ReadUInt32(); return (v >> 24) | ((v >> 8) & 0xff00) | ((v << 8) & 0xff0000) | (v << 24); }
            long BE64() => unchecked((long)(((ulong)BE32() << 32) | BE32()));
            string CString() { var bytes = new List<byte>(); for (int i = 0; i < 4096; i++) { byte b = r.ReadByte(); if (b == 0) return Encoding.UTF8.GetString(bytes.ToArray()); bytes.Add(b); } throw new InvalidDataException("Unterminated native string."); }
            internal string Resolve(int file)
            {
                if (file == 0) return path;
                if (file < 0 || file > externals.Count) throw new InvalidDataException("Invalid native external file index.");
                string name = externals[file - 1].Replace('\\', '/');
                if (name.Contains("..") || Path.IsPathRooted(name)) throw new InvalidDataException("Unsafe native external path.");
                return Path.Combine(Path.GetDirectoryName(path), name);
            }
            internal Pointer Resource(string exactName)
            {
                // ResourceManager class147 is90MiB in the installed game. Stream its
                // name/PPtr records; never allocate the whole object just for one texture.
                r.BaseStream.Position = table; long start = -1; uint length = 0;
                for (int i = 0; i < count; i++)
                {
                    r.ReadInt64(); long off = r.ReadInt64(); uint size = r.ReadUInt32(); int type = r.ReadInt32();
                    if (type < 0 || type >= classes.Length) throw new InvalidDataException("Bad native object type.");
                    if (classes[type] != 147) continue;
                    if (start >= 0) throw new InvalidDataException("Ambiguous native ResourceManager.");
                    start = data + off; length = size;
                }
                if (start < 0 || start > originalLength - length) throw new InvalidDataException("Native ResourceManager is missing.");
                r.BaseStream.Position = start; int entries = Count(r, 4000000); Pointer found = default; bool present = false;
                for (int i = 0; i < entries; i++)
                {
                    string name = Text(r); Pointer pointer = PPtr(r);
                    if (r.BaseStream.Position > start + length) throw new InvalidDataException("Native resource table exceeds its object.");
                    if (!string.Equals(name, exactName, StringComparison.OrdinalIgnoreCase)) continue;
                    if (present) throw new InvalidDataException("Ambiguous exact native resource: " + exactName);
                    found = pointer; present = true;
                }
                if (!present || found.Id == 0) throw new InvalidDataException("Native resource not found: " + exactName);
                return found;
            }
            internal byte[] UniqueClass(int wanted)
            {
                byte[] found = null; r.BaseStream.Position = table;
                for (int i = 0; i < count; i++)
                {
                    r.ReadInt64(); long off = r.ReadInt64(); uint length = r.ReadUInt32(); int type = r.ReadInt32();
                    if (type < 0 || type >= classes.Length) throw new InvalidDataException("Bad native object type.");
                    if (classes[type] != wanted) continue;
                    if (found != null) throw new InvalidDataException("Ambiguous native settings class " + wanted);
                    long next = r.BaseStream.Position; found = Read(off, length); r.BaseStream.Position = next;
                }
                return found ?? throw new InvalidDataException("Missing native settings class " + wanted);
            }
            internal byte[] Object(long id, int wanted)
            {
                // Installed table is sorted; validate matching type and backed byte range.
                int low = 0, high = count - 1;
                while (low <= high)
                {
                    int middle = low + (high - low) / 2; r.BaseStream.Position = table + middle * 24L; long value = r.ReadInt64();
                    if (value < id) { low = middle + 1; continue; } if (value > id) { high = middle - 1; continue; }
                    long off = r.ReadInt64(); uint length = r.ReadUInt32(); int type = r.ReadInt32();
                    if (id == 0 || type < 0 || type >= classes.Length || classes[type] != wanted) throw new InvalidDataException("Wrong native PPtr object type.");
                    return Read(off, length);
                }
                throw new InvalidDataException("Native PPtr path ID is not present: " + id);
            }
            byte[] Read(long offset, uint length)
            {
                if (length > 1024 * 1024 || offset < 0 || data + offset > originalLength - length) throw new InvalidDataException("Invalid native object span.");
                r.BaseStream.Position = data + offset; byte[] bytes = r.ReadBytes((int)length); if (bytes.Length != length) throw new EndOfStreamException(); return bytes;
            }
            public void Dispose()
            {
                r.Dispose(); var info = new FileInfo(path);
                if (!info.Exists || info.Length != originalLength || info.LastWriteTimeUtc != modified) throw new IOException("Native shadow settings changed during read.");
            }
        }
    }
}
