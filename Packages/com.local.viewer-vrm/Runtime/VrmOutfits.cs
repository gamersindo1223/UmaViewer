using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ViewerVrm
{
    // Collection slots are outfit keys, never dancer indices. Discovery reads no BIN payloads.
    public static class VrmOutfits
    {
        public sealed class Entry
        {
            public string Path { get; internal set; }
            public string Name { get; internal set; }
            public int? Slot { get; internal set; }
            public string Warning { get; internal set; }
            internal string Group;
        }

        static string Local(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || path.Split('/', '\\').Contains(".."))
                throw new InvalidDataException("Choose a local VRM path without traversal.");
            string full = Path.GetFullPath(path);
            if (full.StartsWith(@"\\", StringComparison.Ordinal) || full.IndexOf(':', Path.GetPathRoot(full).Length) >= 0)
                throw new InvalidDataException("Expected a local VRM path.");
            for (string p = full; p != null; p = Path.GetDirectoryName(p))
                if ((File.GetAttributes(p) & (FileAttributes.ReparsePoint | FileAttributes.Device)) != 0)
                    throw new InvalidDataException("Not a regular local path: " + p);
            return full;
        }

        public static bool IsCandidate(string path)
        {
            string file = Path.GetFileName(path)?.ToLowerInvariant();
            return file != null && file.EndsWith(".vrm", StringComparison.Ordinal) && !file.StartsWith(".") && !file.StartsWith("~") &&
                !file.Split('.').Any(part => part is "partial" or "part" or "tmp" or "staging");
        }

        public static string LocalPath(string path) => IsCandidate(path) ? Local(path)
            : throw new InvalidDataException("Expected a complete .vrm file: " + path);

        internal static XElement ReadJson(Stream stream)
        {
            using var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
            long length = stream.Length;
            if (stream.Position != 0 || length < 28 || length > (128 << 20) || reader.ReadUInt32() != 0x46546c67 ||
                reader.ReadUInt32() != 2 || reader.ReadUInt32() != length)
                throw new InvalidDataException("Expected GLB 2.0 up to 128 MiB with matching length.");
            int size = reader.ReadInt32();
            if (size <= 0 || size > (16 << 20) || size + 28 > length || (size & 3) != 0 || reader.ReadUInt32() != 0x4e4f534a)
                throw new InvalidDataException("Invalid GLB JSON chunk.");
            byte[] json = reader.ReadBytes(size);
            int bin = reader.ReadInt32();
            if (bin <= 0 || (bin & 3) != 0 || reader.ReadUInt32() != 0x004e4942 || stream.Position + bin != length)
                throw new InvalidDataException("Invalid GLB BIN chunk.");
            try
            {
                using var xml = JsonReaderWriterFactory.CreateJsonReader(json,
                    new XmlDictionaryReaderQuotas { MaxDepth = 64, MaxStringContentLength = 1 << 20 });
                var root = XElement.Load(xml);
                if ((string)root.Attribute("type") != "object") throw new InvalidDataException("Expected GLB JSON object.");
                var keys = new HashSet<string>(StringComparer.Ordinal);
                foreach (var obj in root.DescendantsAndSelf())
                {
                    if ((string)obj.Attribute("type") != "object") continue;
                    keys.Clear();
                    foreach (var field in obj.Elements())
                        if (!keys.Add((string)field.Attribute("item") ?? field.Name.LocalName))
                            throw new InvalidDataException("Duplicate GLB JSON property: " + field.Name.LocalName);
                }
                return root;
            }
            catch (XmlException e) { throw new InvalidDataException("Invalid GLB JSON.", e); }
        }

        internal static XElement Extension(XElement root)
        {
            var ext = root.Element("extensions");
            if (ext != null && (string)ext.Attribute("type") != "object")
                throw new InvalidDataException("Expected GLB extensions object.");
            var vrm = ext?.Element("VRMC_vrm");
            var version = vrm?.Element("specVersion");
            if (vrm != null && ((string)version?.Attribute("type") != "string" || (string)version != "1.0"))
                throw new InvalidDataException("Expected VRMC_vrm specVersion 1.0.");
            return vrm;
        }

        // Null retains the host's legacy loader only when VRMC_vrm is absent.
        public static Entry Read(string path)
        {
            path = LocalPath(path);
            using var file = File.OpenRead(path);
            var root = ReadJson(file);
            var vrm = Extension(root);
            if (vrm == null) return null;
            string stem = Path.GetFileNameWithoutExtension(path);
            string name = (string)vrm.Element("meta")?.Element("name");
            var result = new Entry { Path = path, Name = string.IsNullOrWhiteSpace(name) ? stem : name };
            var slot = root.Element("asset")?.Element("extras")?.Element("slot");
            if (slot != null)
            {
                if ((string)slot.Attribute("type") != "number" || !int.TryParse(slot.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int id))
                    result.Warning = "Invalid asset.extras.slot";
                else result.Slot = id;
            }
            string[] parts = stem.Split('_');
            var tokens = parts.Where(p => p.Length > 0 && p.All(c => c >= '0' && c <= '9')).ToArray();
            if (tokens.Length == 1 && int.TryParse(tokens[0], NumberStyles.None, CultureInfo.InvariantCulture, out int token))
            {
                result.Group = string.Join("_", parts.TakeWhile(p => p != tokens[0]));
                if (slot == null) result.Slot = token;
                else if (result.Slot != token) result.Warning = "Filename and outfit metadata disagree";
            }
            return result;
        }

        public static Entry[] Scan(string folder)
        {
            var entries = new List<Entry>();
            foreach (string path in Directory.EnumerateFiles(Local(folder)).Where(IsCandidate))
            {
                try
                {
                    var entry = Read(path);
                    if (entry != null) entries.Add(entry);
                }
                catch (Exception e) when (e is IOException || e is InvalidDataException || e is UnauthorizedAccessException)
                {
                    UnityEngine.Debug.LogWarning($"[VRM] Skipping {path}: {e.Message}");
                }
            }
            return entries.OrderBy(e => e.Slot ?? int.MaxValue).ThenBy(e => e.Path, StringComparer.Ordinal).ToArray();
        }

        public static Entry Resolve(IEnumerable<Entry> entries, int? requested = null)
        {
            var all = entries.ToArray();
            if (all.Length == 0) throw new InvalidDataException("No complete VRM 1.0 outfits found.");
            if (all.Any(e => e.Warning != null) || all.Select(e => e.Group).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
                throw new InvalidDataException("Mixed collections or conflicting outfit keys. Choose a file manually.");
            if (requested == null && all.Length == 1) return all[0];
            int key = requested ?? 0;
            var matches = all.Where(e => e.Slot == key).ToArray();
            if (matches.Length != 1)
                throw new InvalidDataException($"Expected one VRM outfit {key:00}; found {matches.Length}. Choose a file manually.");
            return matches[0];
        }
    }
}
