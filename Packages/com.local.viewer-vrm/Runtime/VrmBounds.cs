using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using static System.Buffers.Binary.BinaryPrimitives;

namespace ViewerVrm
{
    // Check before UniVRM expands sparse data, builds the node tree or decodes images.
    internal static class VrmBounds
    {
        static void Require(bool valid, string reason)
        {
            if (!valid) throw new InvalidDataException("VRM: " + reason);
        }

        static int Number(XElement value, int max = int.MaxValue)
        {
            if ((string)value?.Attribute("type") != "number" || !int.TryParse(value.Value, out int n) || n < 0 || n > max)
                throw new InvalidDataException($"VRM: expected {value?.Name} in range 0..{max}.");
            return n;
        }

        static int Field(XElement obj, string key, int max = int.MaxValue) =>
            Number(obj?.Element(key) ?? throw new InvalidDataException("VRM: missing " + key), max);

        static XElement[] Items(XElement obj, string key, int max)
        {
            var list = obj.Element(key);
            if (list == null) return Array.Empty<XElement>();
            var items = list.Elements().Take(max + 1).ToArray();
            Require((string)list.Attribute("type") == "array" && items.Length <= max, $"invalid {key} array (limit {max}).");
            return items;
        }

        internal static void Validate(byte[] bytes)
        {
            Require(bytes != null, "missing GLB.");
            using var stream = new MemoryStream(bytes, false);
            var doc = VrmOutfits.ReadJson(stream);
            var version = doc.Element("asset")?.Element("version");
            Require(VrmOutfits.Extension(doc) != null && (string)version?.Attribute("type") == "string" && version.Value == "2.0",
                "expected glTF 2.0 with VRMC_vrm 1.0.");
            var buffers = Items(doc, "buffers", 1);
            Require(buffers.Length == 1 && buffers[0].Element("uri") == null, "expected one embedded BIN buffer.");
            int length = Field(buffers[0], "byteLength"), start = (int)stream.Position;
            int padding = bytes.Length - start - length;
            Require(length > 0 && padding >= 0 && padding <= 3, "buffer length does not match BIN.");

            var views = Items(doc, "bufferViews", 32768).Select(v =>
            {
                int offset = v.Element("byteOffset") is XElement o ? Number(o) : 0;
                int size = Field(v, "byteLength");
                Require(Field(v, "buffer") == 0 && size > 0 && offset <= length - size, "bufferView outside BIN.");
                int stride = v.Element("byteStride") is XElement s ? Number(s, 252) : 0;
                Require(v.Element("byteStride") == null || (stride >= 4 && stride % 4 == 0), "invalid byteStride.");
                return (Start: start + offset, Size: size, Stride: stride);
            }).ToArray();

            int Range(XElement source, int count, int width, int alignment, bool sparse = false)
            {
                var view = views[Field(source, "bufferView", views.Length - 1)];
                int offset = source.Element("byteOffset") is XElement o ? Number(o) : 0;
                // Vrm10ImportData.GetAccessorBytes slices count * width, ignoring interleaving.
                Require(view.Stride == 0 || (!sparse && view.Stride == width), "unsupported interleaved accessor or sparse stride.");
                Require(offset % alignment == 0 && view.Start % alignment == 0 && offset + (long)count * width <= view.Size,
                    "misaligned accessor or range outside bufferView.");
                return view.Start + offset;
            }

            long expanded = 0;
            var accessors = Items(doc, "accessors", 32768);
            foreach (var a in accessors)
            {
                int count = Field(a, "count", 4 << 20);
                int component = Field(a, "componentType");
                int unit = component switch { 5120 or 5121 => 1, 5122 or 5123 => 2, 5125 or 5126 => 4, _ => 0 };
                string type = (string)a.Element("type");
                int width = type switch
                {
                    "SCALAR" => unit, "VEC2" => 2 * unit, "VEC3" => 3 * unit, "VEC4" => 4 * unit,
                    "MAT2" => 2 * Math.Max(4, 2 * unit), "MAT3" => 3 * ((3 * unit + 3) & ~3), "MAT4" => 16 * unit,
                    _ => 0
                };
                Require(count > 0 && unit > 0 && width > 0, "invalid accessor count, type or componentType.");
                expanded += (long)count * width;
                Require(expanded <= 256L << 20, "expanded accessors exceed 256 MiB.");
                if (a.Element("bufferView") != null) Range(a, count, width, unit);
                else Require(a.Element("byteOffset") == null, "byteOffset without bufferView.");
                if (!(a.Element("sparse") is XElement sparse)) continue;

                // UniVRM expands sparse data in place. Never let writes overlap other validated BIN ranges.
                // ponytail: zero-base sparse only; allow dense bases after proving disjoint byte ranges.
                Require(a.Element("bufferView") == null, "sparse accessor with a writable BIN base is not supported.");
                int changes = Field(sparse, "count", count);
                var sparseIndices = sparse.Element("indices");
                int step = Field(sparseIndices, "componentType") switch { 5121 => 1, 5123 => 2, 5125 => 4, _ => 0 };
                Require(changes > 0 && step > 0 && component == 5126 && type == "VEC3", "expected sparse FLOAT VEC3 and unsigned indices.");
                int pos = Range(sparseIndices, changes, step, step, true);
                Range(sparse.Element("values"), changes, width, unit, true);
                int previous = -1;
                for (int i = 0; i < changes; i++, pos += step)
                {
                    int index = Index(bytes, pos, step);
                    Require(index > previous && index < count, "sparse index out of range or not strictly increasing.");
                    previous = index;
                }
            }

            long pixels = 0;
            var sizes = Items(doc, "images", 512).Select(image =>
            {
                Require(image.Element("uri") == null, "images must be embedded; URIs are not supported.");
                var view = views[Field(image, "bufferView", views.Length - 1)];
                int area = ImagePixels(bytes.AsSpan(view.Start, view.Size), (string)image.Element("mimeType"));
                pixels += area;
                return area;
            }).ToArray();
            var used = new bool[sizes.Length];
            foreach (var texture in Items(doc, "textures", 512))
            {
                int source = Field(texture, "source", sizes.Length - 1);
                if (used[source]) pixels += sizes[source];
                used[source] = true;
            }
            Require(pixels <= 512L << 20, "textures exceed 512 Mi pixels.");
            int materials = Items(doc, "materials", 1024).Length;
            var meshes = Items(doc, "meshes", 1024);
            ValidateHierarchy(doc, meshes.Length, accessors);
            XElement Accessor(XElement index) => accessors[Number(index, accessors.Length - 1)];
            long vertices = 0, indices = 0, morphs = 0;
            foreach (var mesh in meshes)
            foreach (var primitive in Items(mesh, "primitives", 1024))
            {
                var attributes = primitive.Element("attributes");
                var positions = Accessor(attributes?.Element("POSITION"));
                Require((string)positions.Element("type") == "VEC3" && Field(positions, "componentType") == 5126, "expected FLOAT VEC3 positions.");
                int count = Field(positions, "count");
                if (primitive.Element("material") is XElement material) Number(material, materials - 1);
                if (primitive.Element("mode") is XElement mode) Require(Number(mode) == 4, "only triangle primitives are supported.");
                var targets = Items(primitive, "targets", 512);
                vertices += count;
                var index = primitive.Element("indices") is XElement id ? Accessor(id) : null;
                int n = index != null ? Field(index, "count") : count;
                Require(n % 3 == 0, "incomplete triangle.");
                indices += n;
                morphs += (long)count * targets.Length;
                Require(vertices <= 2 << 20 && indices <= 8 << 20 && morphs <= 16 << 20, "expanded mesh or morph targets too large.");
                foreach (var attribute in attributes.Elements().Concat(targets.Elements()))
                    Require(Field(Accessor(attribute), "count") == count, "vertex or morph target count differs from POSITION.");
                if (index == null) continue;
                int step = Field(index, "componentType") switch { 5121 => 1, 5123 => 2, 5125 => 4, _ => 0 };
                Require(step > 0 && (string)index.Element("type") == "SCALAR", "expected unsigned triangle indices.");
                int pos = Range(index, n, step, step);
                int limit = Math.Min(count, step == 1 ? byte.MaxValue : step == 2 ? ushort.MaxValue : int.MaxValue);
                for (int i = 0; i < n; i++, pos += step)
                    Require((uint)Index(bytes, pos, step) < limit, "invalid triangle index.");
            }
        }

        static int Index(byte[] bytes, int pos, int step) => step == 1 ? bytes[pos] :
            step == 2 ? ReadUInt16LittleEndian(bytes.AsSpan(pos)) : ReadInt32LittleEndian(bytes.AsSpan(pos));

        static void ValidateHierarchy(XElement doc, int meshes, XElement[] accessors)
        {
            var nodes = Items(doc, "nodes", 4096);
            Require(nodes.Length > 0, "no nodes.");
            var skins = Items(doc, "skins", 1024);
            foreach (var skin in skins)
            {
                var joints = Items(skin, "joints", nodes.Length);
                Require(joints.Length > 0 && joints.Select(j => Number(j, nodes.Length - 1)).Distinct().Count() == joints.Length, "empty or duplicate joints.");
                if (skin.Element("skeleton") is XElement root) Number(root, nodes.Length - 1);
                if (skin.Element("inverseBindMatrices") is XElement matrices)
                {
                    var a = accessors[Number(matrices, accessors.Length - 1)];
                    Require((string)a.Element("type") == "MAT4" && Field(a, "componentType") == 5126 && Field(a, "count") >= joints.Length, "invalid inverse bind matrices.");
                }
            }
            foreach (var node in nodes)
            {
                if (node.Element("mesh") is XElement mesh) Number(mesh, meshes - 1);
                if (node.Element("skin") is XElement skin) Number(skin, skins.Length - 1);
            }
            var parents = Enumerable.Repeat(-1, nodes.Length).ToArray();
            for (int i = 0; i < nodes.Length; i++)
            foreach (var child in Items(nodes[i], "children", nodes.Length))
            {
                int index = Number(child, nodes.Length - 1);
                Require(parents[index] == -1, "node has multiple parents.");
                parents[index] = i;
            }
            for (int i = 0; i < nodes.Length; i++)
            {
                int depth = 0;
                for (int p = i; p >= 0; p = parents[p])
                    Require(++depth <= 256, "cyclic node hierarchy or depth over 256.");
            }
            var scenes = Items(doc, "scenes", 64);
            if (doc.Element("scene") is XElement active) Number(active, scenes.Length - 1);
            foreach (var scene in scenes)
            {
                var seen = new bool[nodes.Length];
                foreach (var root in Items(scene, "nodes", nodes.Length))
                {
                    int i = Number(root, nodes.Length - 1);
                    Require(!seen[i] && parents[i] == -1, "duplicate or parented scene root.");
                    seen[i] = true;
                }
            }
        }

        static int ImagePixels(ReadOnlySpan<byte> data, string mime)
        {
            int Area(int width, int height)
            {
                Require(width > 0 && height > 0 && width <= 8192 && height <= 8192, "image dimensions outside 1..8192.");
                return width * height;
            }
            if (mime == "image/png" && data.Length >= 33 && ReadUInt64BigEndian(data) == 0x89504E470D0A1A0A &&
                ReadUInt32BigEndian(data.Slice(8)) == 13 && ReadUInt32BigEndian(data.Slice(12)) == 0x49484452)
                return Area(ReadInt32BigEndian(data.Slice(16)), ReadInt32BigEndian(data.Slice(20)));
            if (mime == "image/jpeg" && data.Length >= 2 && ReadUInt16BigEndian(data) == 0xFFD8)
            {
                int p = 2;
                while (p < data.Length && data[p++] == 0xFF)
                {
                    while (p < data.Length && data[p] == 0xFF) p++;
                    if (p + 3 > data.Length) break;
                    int marker = data[p++], length = ReadUInt16BigEndian(data.Slice(p));
                    if (length < 2 || p + length > data.Length || marker == 0xDA || marker == 0xD9) break;
                    if (marker >= 0xC0 && marker <= 0xC2 && length >= 11)
                        return Area(ReadUInt16BigEndian(data.Slice(p + 5)), ReadUInt16BigEndian(data.Slice(p + 3)));
                    p += length;
                }
            }
            throw new InvalidDataException("VRM: expected an embedded PNG or JPEG with valid dimensions.");
        }
    }
}
