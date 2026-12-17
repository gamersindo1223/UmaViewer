using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace UmaViewerExternal.Cgss
{
    // CGSSViewer BundleIndex.Load and BodyCatalog: only the character resources, never a live lineup.
    internal sealed class Catalog
    {
        [Serializable] sealed class Table { public Character[] rows; }
        [Serializable] sealed class Character
        {
            public string name;
            public int chara_id, height, model_height_id, model_weight_id, model_bust_id, model_skin_id;
        }

        internal sealed class Model
        {
            internal string id, name, head, headTex, body, bodyTex;
            internal int height;
        }

        const string Ext = ".unity3d";
        const int MaxBytes = 64 << 20;
        static readonly Regex Head = new Regex(@"\A3d_chara_head_([0-9]{4})(?:_([0-9]{4,7}))?(?:_hq)?\z");
        static readonly Regex Hash = new Regex(@"\A[0-9a-f]{32}\z");
        readonly Dictionary<string, (string hash, int size)> files = new Dictionary<string, (string, int)>(StringComparer.Ordinal);
        readonly string folder;
        internal readonly List<Model> models = new List<Model>();

        internal Catalog(string data, string assets)
        {
            data = Local(data);
            folder = Local(assets);
            string tables = Local(Path.Combine(Local(Path.Combine(data, "master")), "tables"));
            string json = Encoding.UTF8.GetString(Read(Path.Combine(tables, "chara_data.json"), 4 << 20)).TrimStart('\uFEFF');
            var table = JsonUtility.FromJson<Table>("{\"rows\":" + json + "}");
            if (table?.rows == null) throw new InvalidDataException("Missing CGSS character data.");
            var characters = table.rows.ToDictionary(c => c.chara_id);

            if (Directory.Exists(Path.Combine(folder, "00")))
                Index(Read(Path.Combine(data, "bundles.bin"), MaxBytes));
            else
                foreach (string file in Directory.EnumerateFiles(folder, "3d_*" + Ext))
                    files[Path.GetFileNameWithoutExtension(file)] = (null, 0);

            var seen = new HashSet<string>();
            foreach (string key in files.Keys)
            {
                var match = Head.Match(key);
                if (!match.Success) continue;
                string who = match.Groups[1].Value, dress = match.Groups[2].Value;
                if (!characters.TryGetValue(int.Parse(who), out var c)) continue;
                string suffix = who + (dress.Length == 0 ? "" : "_" + dress);
                if (!seen.Add(suffix)) continue;
                string head = Best("3d_chara_head_" + suffix);
                if (dress.Length == 0) dress = "0001";
                string body = Best("3d_md_body" + dress), tex = Best("3d_tx_body" + dress);
                if (body == null)
                {
                    body = Best($"3d_md_body{dress}_{c.model_height_id}_{c.model_weight_id}_{c.model_bust_id}");
                    tex = Best($"3d_tx_body{dress}_{c.model_height_id}_{c.model_bust_id}_{c.model_skin_id}");
                }
                // Never substitute an arbitrary cached body when an authored combination is absent.
                if (body == null || tex == null) continue;
                models.Add(new Model {
                    id = "cgss_" + suffix, name = $"{c.name} ({who} / {dress})", height = c.height,
                    head = head, body = body, bodyTex = tex,
                    headTex = suffix == who ? Best("3d_tx_head" + who + "_col000") : null
                });
            }
            if (models.Count == 0) throw new InvalidDataException("No matching CGSS heads, bodies and textures. Choose cache or work/assets/every.");
            models.Sort((a, b) => string.CompareOrdinal(a.id, b.id));
        }

        internal string Best(string stem) => First(stem + "_hq", stem);
        internal string First(params string[] choices) => choices.FirstOrDefault(files.ContainsKey);

        void Index(byte[] bytes)
        {
            using var stream = new MemoryStream(bytes, false);
            using var reader = new BinaryReader(stream);
            if (reader.ReadUInt32() != 0x49424743 || reader.ReadUInt16() != 1)
                throw new InvalidDataException("Expected CGSS CGBI v1 bundles.bin.");
            uint count = reader.ReadUInt32();
            if (count > 1000000) throw new InvalidDataException("Invalid CGSS index size.");
            for (int i = 0; i < count; i++)
            {
                int length = reader.ReadUInt16(), start = (int)stream.Position;
                stream.Position += length;
                int hashLength = reader.ReadUInt16(), hashStart = (int)stream.Position;
                stream.Position += hashLength;
                ulong size = reader.ReadUInt64();
                if (reader.ReadByte() == 0 || length < 12 || length > 256 || bytes[start] != '3' || bytes[start + 1] != 'd') continue;
                string name = Encoding.ASCII.GetString(bytes, start, length);
                if (!name.EndsWith(Ext, StringComparison.Ordinal) || !(name.StartsWith("3d_chara_head_", StringComparison.Ordinal) ||
                    name.StartsWith("3d_tx_head", StringComparison.Ordinal) || name.StartsWith("3d_md_body", StringComparison.Ordinal) ||
                    name.StartsWith("3d_tx_body", StringComparison.Ordinal) || name.StartsWith("3d_stage_common", StringComparison.Ordinal))) continue;
                string hash = Encoding.ASCII.GetString(bytes, hashStart, hashLength);
                if (!Hash.IsMatch(hash) || size < 16 || size > MaxBytes) throw new InvalidDataException("Bad CGSS bundle record: " + name);
                files.Add(name.Substring(0, length - Ext.Length), (hash, (int)size));
            }
            if (stream.Position != stream.Length) throw new InvalidDataException("Unexpected CGSS index length.");
        }

        static string Local(string path)
        {
            if (!Path.IsPathFullyQualified(path) || path.Replace('\\', '/').StartsWith("//", StringComparison.Ordinal))
                throw new ArgumentException("Expected an absolute local CGSS folder.");
            var dir = new DirectoryInfo(path);
            if (!dir.Exists || (dir.Attributes & FileAttributes.ReparsePoint) != 0) throw new DirectoryNotFoundException(path);
            return dir.FullName;
        }

        static byte[] Read(string path, int limit, int expected = 0)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("Linked CGSS file.");
            using var input = new BinaryReader(File.OpenRead(path));
            long size = input.BaseStream.Length;
            if (size <= 0 || size > limit || (expected != 0 && size != expected)) throw new InvalidDataException("Bad size: " + path);
            byte[] bytes = input.ReadBytes((int)size);
            if (bytes.Length != size) throw new EndOfStreamException(path);
            return bytes;
        }

        internal byte[] Bundle(string name)
        {
            var (hash, size) = files[name];
            string path = hash == null ? Path.Combine(folder, name + Ext) : Path.Combine(Local(Path.Combine(folder, hash.Substring(0, 2))), hash);
            byte[] raw = Read(path, MaxBytes, size);
            if (raw.Length >= 8 && Encoding.ASCII.GetString(raw, 0, 8) == "UnityFS\0") return raw;
            if (raw.Length < 16 || BitConverter.ToUInt32(raw, 0) != 100 || BitConverter.ToUInt32(raw, 12) != 1 ||
                BitConverter.ToUInt32(raw, 8) != raw.Length - 16) throw new InvalidDataException("Not a CGSS container: " + name);
            return Lz4Block.Decompress(raw, 16, raw.Length - 16, BitConverter.ToInt32(raw, 4));
        }
    }
}
