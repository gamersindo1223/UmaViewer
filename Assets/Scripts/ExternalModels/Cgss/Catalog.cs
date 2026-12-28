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
            public int chara_id, base_card_id, height, model_height_id, model_weight_id, model_bust_id, model_skin_id;
        }

        [Serializable] sealed class Outfits { public Outfit[] rows; }
        [Serializable] sealed class Outfit
        {
            public int id, dress_type, target_chara_type, chara_id, open_dress_id;
            public string name, target_chara;
        }

        internal sealed class Model
        {
            internal string id, name, characterId, dressId, dressName, head, headTex, body, bodyTex;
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
            bool hasBaseCardIds = table.rows.Any(c => c.base_card_id > 0);

            if (Directory.Exists(Path.Combine(folder, "00")))
                Index(Read(Path.Combine(data, "bundles.bin"), MaxBytes));
            else
                foreach (string file in Directory.EnumerateFiles(folder, "3d_*" + Ext))
                    files[Path.GetFileNameWithoutExtension(file)] = (null, 0);

            Outfit[] Rows(string file)
            {
                var path = Path.Combine(tables, file);
                if (!File.Exists(path)) return Array.Empty<Outfit>();
                var text = Encoding.UTF8.GetString(Read(path, 8 << 20)).TrimStart('\uFEFF');
                return JsonUtility.FromJson<Outfits>("{\"rows\":" + text + "}")?.rows ?? Array.Empty<Outfit>();
            }
            var dresses = Rows("dress_data.json").ToDictionary(d => d.id);
            var targets = Rows("dress_target_2.json").ToDictionary(d => d.id);
            var cards = Rows("card_data.json").Where(c => c.open_dress_id > 0 && !string.IsNullOrWhiteSpace(c.name))
                .ToLookup(c => (c.chara_id, c.open_dress_id), c => c.name);
            // Only unrestricted standard dresses can use a shared body with the base head.
            var common = dresses.Values.Where(d => d.id > 1 && d.id < 10000 && d.dress_type == 1 &&
                targets.TryGetValue(d.id, out var t) && t.target_chara_type == 7 && t.target_chara == "0").ToArray();
            var seen = new HashSet<string>();
            foreach (string key in files.Keys)
            {
                var match = Head.Match(key);
                if (!match.Success) continue;
                string who = match.Groups[1].Value, dress = match.Groups[2].Value;
                if (!characters.TryGetValue(int.Parse(who), out var c)) continue;
                if (IsNonPlayableChara(c, hasBaseCardIds)) continue;
                string suffix = who + (dress.Length == 0 ? "" : "_" + dress);
                if (!seen.Add(suffix)) continue;
                string head = Best("3d_chara_head_" + suffix);
                Add(dress.Length == 0 ? "0001" : dress, suffix, false);
                if (dress.Length != 0) continue;
                foreach (var item in common)
                {
                    string number = item.id.ToString("D4"), variant = who + "_" + number;
                    if (Best("3d_chara_head_" + variant) == null) Add(number, variant, true);
                }

                void Add(string number, string variant, bool shared)
                {
                    string body = shared ? null : Best("3d_md_body" + number), tex;
                    if (body != null) tex = Best("3d_tx_body" + number);
                    else
                    {
                        body = Best($"3d_md_body{number}_{c.model_height_id}_{c.model_weight_id}_{c.model_bust_id}");
                        tex = Best($"3d_tx_body{number}_{c.model_height_id}_{c.model_bust_id}_{c.model_skin_id}");
                    }
                    if (body == null || tex == null) return;
                    int id = int.Parse(number);
                    string title = cards[(c.chara_id, id)].FirstOrDefault();
                    if (title != null && title.StartsWith("\uFF3B") && title.IndexOf('\uFF3D') > 1)
                        title = title.Substring(1, title.IndexOf('\uFF3D') - 1);
                    // Unit costumes use dress_data.id + chara_id; verify membership before naming them.
                    int group = id - c.chara_id;
                    if (dresses.TryGetValue(id, out var exact)) title = exact.name;
                    else if (targets.TryGetValue(group, out var target) && target.target_chara?.Split(',').Contains(c.chara_id.ToString()) == true &&
                        dresses.TryGetValue(group, out var unit)) title = unit.name;
                    models.Add(new Model {
                        id = "cgss_" + variant, name = c.name, characterId = who, height = c.height,
                        dressId = number, dressName = title ?? "Outfit", head = head, body = body, bodyTex = tex,
                        headTex = suffix == who ? Best("3d_tx_head" + who + "_col000") : null
                    });
                }
            }
            if (models.Count == 0) throw new InvalidDataException("No matching CGSS heads, bodies and textures. Choose cache or work/assets/every.");
            models.Sort((a, b) => string.CompareOrdinal(a.id, b.id));
        }

        static bool IsNonPlayableChara(Character c, bool hasBaseCardIds)
        {
            if (hasBaseCardIds && c.base_card_id <= 0) return true;
            if (string.IsNullOrEmpty(c.name)) return false;
            return c.name.IndexOf("（VR", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   c.name.IndexOf("(VR", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   c.name.IndexOf("コミュ", StringComparison.Ordinal) >= 0 ||
                   c.name.IndexOf("モブ", StringComparison.Ordinal) >= 0 ||
                   c.name.IndexOf("エイプリル", StringComparison.Ordinal) >= 0;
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
                if (reader.ReadByte() == 0 || length < 12 || length > 256 || (bytes[start] != '3' && bytes[start] != 'c')) continue;
                string name = Encoding.ASCII.GetString(bytes, start, length);
                if (!name.EndsWith(Ext, StringComparison.Ordinal) || !(name.StartsWith("chara_icon_", StringComparison.Ordinal) ||
                    name.StartsWith("3d_chara_head_", StringComparison.Ordinal) ||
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

        internal Texture2D Portrait(string id)
        {
            if (!int.TryParse(id, out var number)) return null;
            string key = $"chara_icon_{number:D3}_m";
            if (!files.ContainsKey(key)) return null;
            Texture2D icon = null;
            BundlePlatform.Retarget(Bundle(key), false, (info, bytes, offset) =>
            {
                if (icon || info.Name != key || info.Width > 512 || info.Height > 512) return;
                var pixels = TextureDecoder.Decode(bytes, offset, info.Width, info.Height, info.Format);
                if (pixels == null) return;
                icon = new Texture2D(info.Width, info.Height, TextureFormat.RGBA32, false);
                icon.SetPixels32(pixels);
                icon.Apply(false, true);
            });
            return icon;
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
