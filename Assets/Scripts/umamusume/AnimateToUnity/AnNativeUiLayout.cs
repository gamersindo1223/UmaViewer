using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace AnimateToUnity
{
    /// <summary>Installed gacha Flash-parent layout, in UI units. Ordinary Windows viewport only;
    /// mobile safe areas and LandscapeUIManager's split canvases are not reconstructed.</summary>
    public sealed class AnNativeUiLayout
    {
        public readonly struct Result
        {
            // Position is relative to the canvas centre, not its lower-left corner.
            public readonly Vector2 Position, CanvasSize;
            public readonly float Scale, ReferencePixelsPerUnit;
            public Vector2 NormalizedPosition => new Vector2(Position.x / CanvasSize.x + .5f, Position.y / CanvasSize.y + .5f);

            public Result(Vector2 position, Vector2 canvasSize, float scale, float referencePixelsPerUnit)
            {
                Finite(position); Positive(canvasSize);
                Positive(scale); Positive(referencePixelsPerUnit);
                Position = position; CanvasSize = canvasSize; Scale = scale; ReferencePixelsPerUnit = referencePixelsPerUnit;
            }

            // Map UI units to a caller-owned camera/view plane. Flash's own local scale is separate:
            // neither referencePixelsPerUnit nor the Flash base/reference size is a parent-layout factor.
            public void Apply(Transform target, Vector2 viewSize, float depth)
            {
                if (target == null) throw new ArgumentNullException(nameof(target));
                Positive(viewSize); Positive(CanvasSize); Finite(depth);
                float units = viewSize.y / CanvasSize.y;
                Positive(units);
                float xUnits = viewSize.x / CanvasSize.x;
                // Numerical comparison tolerance only; never an authored layout value.
                if (Math.Abs(xUnits / units - 1f) > .0001f)
                    throw new NotSupportedException("Native UI layout requires a matching, unstretched view aspect.");
                Vector2 position = Position * units; Finite(position);
                target.localPosition = new Vector3(position.x, position.y, depth);
                target.localRotation = Quaternion.identity;
                target.localScale = Vector3.one * units;
            }
        }

        sealed class RectData
        {
            public long Owner, Father;
            public long[] Children;
            public Vector2 AnchorMin, AnchorMax, AnchoredPosition, SizeDelta, Pivot;
        }
        sealed class ScalerData
        {
            public Vector2 Reference;
            public float ReferencePixelsPerUnit;
        }
        readonly RectData[] chain; // view owner first, selected Flash parent last
        readonly ScalerData scaler;
        AnNativeUiLayout(RectData[] chain, ScalerData scaler) { this.chain = chain; this.scaler = scaler; }

        // Gallop.GachaMainView.FLASH_CHARA_NAME in dump.cs; GachaResource .cctor 0x5156D60
        // maps fa_gacha_chara_name00/01/02_00 to this index, applied by CreateAdd 0x3205C30.
        public static AnNativeUiLayout ReadGachaNameplate(string persistentPath) => ReadInstalled(persistentPath, 1);

        public static AnNativeUiLayout ReadInstalled(string persistentPath, int flashRootIndex)
        {
            if (flashRootIndex < 0) throw new ArgumentOutOfRangeException(nameof(flashRootIndex));
            string directory = Directory.GetParent(Path.GetFullPath(persistentPath))?.FullName;
            if (directory == null) throw new FileNotFoundException("Installed game data directory unavailable.");
            string scriptsPath = Path.Combine(directory, "globalgamemanagers.assets");
            string resourcesPath = Path.Combine(directory, "resources.assets");
            string scriptFile = Path.GetFileName(scriptsPath);
            long viewScript, scalerScript;
            using (var scripts = new AnNativeFontSettings.SerializedFile(scriptsPath))
            {
                viewScript = scripts.FindScript("GachaMainView", "Gallop", "umamusume");
                scalerScript = scripts.FindScript("CanvasScaler", "UnityEngine.UI", "UnityEngine.UI");
            }
            byte[] view = null, canvasScaler = null;
            using (var file = new AnNativeFontSettings.SerializedFile(resourcesPath, viewScript, scriptFile))
            {
                var views = file.ReadMatchingComponents(viewScript, scriptFile);
                if (views.Count != 1) throw new InvalidDataException("Expected one native GachaMainView.");
                foreach (var candidate in views.Values) view = candidate;
            }
            using (var file = new AnNativeFontSettings.SerializedFile(resourcesPath, scalerScript, scriptFile))
            {
                // resources.assets contains prefab and singleton copies of the ordinary canvas, and
                // distinct LeftUIRoot/RightUIRoot canvases under LandscapeUIManager. Resolve by owner
                // hierarchy, not by a hardcoded reference resolution or a content path ID.
                ScalerData selected = null;
                foreach (byte[] candidate in file.ReadMatchingComponents(scalerScript, scriptFile).Values)
                {
                    long owner;
                    using (var reader = Reader(candidate)) owner = ComponentHeader(reader);
                    if (GameObject(file.ReadObjectClass(owner, 1), out var components) != "GameCanvas") continue;
                    if (components.Length == 0) throw new InvalidDataException("Native GameCanvas transform missing.");
                    // Canvas geometry is runtime-driven (its serialized scale is zero). Here only
                    // owner/father links identify the ordinary scaler; this is not an evaluated ancestor.
                    var rect = ReadRect(file.ReadObjectClass(components[0], 224), false);
                    if (rect.Owner != owner || rect.Father == 0) throw new InvalidDataException("Native GameCanvas owner/parent mismatch.");
                    long parentOwner;
                    using (var reader = Reader(file.ReadObjectClass(rect.Father, 4))) parentOwner = LocalReference(reader);
                    string parentName = GameObject(file.ReadObjectClass(parentOwner, 1), out var parentComponents);
                    if (parentName == "LeftUIRoot" || parentName == "RightUIRoot") continue; // unsupported split canvas, not the ordinary UI
                    if (parentName != "UIManager" || Array.IndexOf(parentComponents, rect.Father) < 0)
                        throw new NotSupportedException("Unknown native GameCanvas hierarchy.");
                    var current = ReadScaler(candidate);
                    if (selected != null && (!selected.Reference.Equals(current.Reference)
                        || selected.ReferencePixelsPerUnit != current.ReferencePixelsPerUnit))
                        throw new InvalidDataException("Ambiguous ordinary GameCanvas settings.");
                    selected = current; canvasScaler = candidate;
                }
                if (canvasScaler == null) throw new InvalidDataException("Ordinary native GameCanvas CanvasScaler not found.");
                return Parse(view, canvasScaler, flashRootIndex, file.ReadObjectClass);
            }
        }

        /// <summary>Orientation is the ordinary logical UI orientation supplied by the caller, NOT
        /// inferred from a screenshot/render-texture aspect. Expand may leave either axis larger.</summary>
        public Result Evaluate(Vector2 viewportPixels, bool landscape)
        {
            Positive(viewportPixels);
            // UIManager.DefaultResolution 0x46A1B00 / resize 0x4692F80 orient the authored pair.
            float small = Math.Min(scaler.Reference.x, scaler.Reference.y);
            float large = Math.Max(scaler.Reference.x, scaler.Reference.y);
            Vector2 reference = landscape ? new Vector2(large, small) : new Vector2(small, large);
            float scale = Math.Min(viewportPixels.x / reference.x, viewportPixels.y / reference.y);
            Positive(scale);
            Vector2 size = viewportPixels / scale; Positive(size);
            Vector2 canvasSize = size, minimum = size * -.5f, position = Vector2.zero;
            foreach (var rect in chain)
            {
                // RectTransform anchor reference is interpolated by its pivot, not always the centre.
                Vector2 anchor = rect.AnchorMin + Vector2.Scale(rect.AnchorMax - rect.AnchorMin, rect.Pivot);
                position = minimum + Vector2.Scale(size, anchor) + rect.AnchoredPosition;
                size = Vector2.Scale(size, rect.AnchorMax - rect.AnchorMin) + rect.SizeDelta;
                Finite(position); Finite(size);
                if (size.x < 0 || size.y < 0) throw new NotSupportedException("Negative native RectTransform size.");
                minimum = position - Vector2.Scale(size, rect.Pivot); Finite(minimum);
            }
            return new Result(position, canvasSize, scale, scaler.ReferencePixelsPerUnit);
        }

        // Bounded parser seam for synthetic fixtures; production supplies checked class reads from
        // SerializedFile. No GameObjects from the installed UI hierarchy are created in the viewer.
        internal static AnNativeUiLayout Parse(byte[] view, byte[] canvasScaler, int flashRootIndex,
            Func<long, int, byte[]> readObject)
        {
            if (readObject == null) throw new ArgumentNullException(nameof(readObject));
            if (flashRootIndex < 0) throw new ArgumentOutOfRangeException(nameof(flashRootIndex));
            long owner, selected;
            using (var reader = Reader(view))
            {
                owner = ComponentHeader(reader);
                // ViewBase serializes only InOutAnimationDataList (preset + target) and its
                // BottomRightTarget. _contentsRoot and other runtime fields in dump.cs are NOT here.
                int count = Count(reader, 4096, 16);
                for (int i = 0; i < count; i++) { reader.ReadInt32(); LocalReference(reader, true); }
                LocalReference(reader, true); // InOutAnimationBottomRightTarget
                LocalReference(reader, true); LocalReference(reader, true); // ButtonTap / ButtonSkip
                count = Count(reader, 4096, 12);
                if (flashRootIndex >= count) throw new InvalidDataException("Native FlashRootArray index is unavailable.");
                selected = 0;
                for (int i = 0; i < count; i++)
                {
                    long target = LocalReference(reader);
                    if (i == flashRootIndex) selected = target;
                }
            }
            GameObject(readObject(owner, 1), out var ownerComponents);
            var reverse = new List<RectData>();
            var visited = new HashSet<long>();
            long current = selected, child = 0;
            while (true)
            {
                if (current == 0 || reverse.Count == 64 || !visited.Add(current))
                    throw new InvalidDataException("Native Flash parent chain is missing, cyclic or too deep.");
                var rect = ReadRect(readObject(current, 224));
                GameObject(readObject(rect.Owner, 1), out var components);
                if (Array.IndexOf(components, current) < 0 || (child != 0 && Array.IndexOf(rect.Children, child) < 0))
                    throw new InvalidDataException("Native RectTransform owner/child reference mismatch.");
                reverse.Add(rect);
                if (rect.Owner == owner)
                {
                    if (Array.IndexOf(ownerComponents, current) < 0 || rect.Father != 0)
                        throw new NotSupportedException("Native gacha view is no longer a standalone layout root.");
                    break;
                }
                child = current; current = rect.Father;
            }
            reverse.Reverse();
            // Windows UIManager safe-area path 0x46949B0 uses source == view rect; no additional
            // mobile/split safe-area offsets are synthesized. Every authored ancestor is evaluated.
            return new AnNativeUiLayout(reverse.ToArray(), ReadScaler(canvasScaler));
        }

        static RectData ReadRect(byte[] bytes, bool evaluateTransform = true)
        {
            using (var reader = Reader(bytes))
            {
                var rect = new RectData { Owner = LocalReference(reader) };
                float x = Number(reader), y = Number(reader), z = Number(reader), w = Number(reader);
                Number(reader); Number(reader); float localZ = Number(reader); // XY derives from anchors below, not cached localPosition.
                float sx = Number(reader), sy = Number(reader), sz = Number(reader);
                if (evaluateTransform && (x != 0 || y != 0 || z != 0 || Math.Abs(w) != 1 || sx != 1 || sy != 1 || sz != 1 || localZ != 0))
                    throw new NotSupportedException("Native UI rotation, scale or depth requires a transform-aware layout adapter.");
                int count = Count(reader, 4096, 12);
                rect.Children = new long[count]; var children = new HashSet<long>();
                for (int i = 0; i < count; i++)
                {
                    rect.Children[i] = LocalReference(reader);
                    if (!children.Add(rect.Children[i])) throw new InvalidDataException("Duplicate native RectTransform child.");
                }
                rect.Father = LocalReference(reader, true);
                rect.AnchorMin = Vector(reader); rect.AnchorMax = Vector(reader);
                rect.AnchoredPosition = Vector(reader); rect.SizeDelta = Vector(reader); rect.Pivot = Vector(reader);
                if (rect.AnchorMax.x < rect.AnchorMin.x || rect.AnchorMax.y < rect.AnchorMin.y)
                    throw new NotSupportedException("Inverted native RectTransform anchors.");
                return rect;
            }
        }

        static ScalerData ReadScaler(byte[] bytes)
        {
            using (var reader = Reader(bytes))
            {
                ComponentHeader(reader);
                int mode = reader.ReadInt32();
                var result = new ScalerData { ReferencePixelsPerUnit = Number(reader) };
                float factor = Number(reader); result.Reference = Vector(reader);
                int matchMode = reader.ReadInt32(); float match = Number(reader);
                int physical = reader.ReadInt32();
                float fallbackDpi = Number(reader), spriteDpi = Number(reader), dynamicPpu = Number(reader);
                byte preset = reader.ReadByte(); Align(reader);
                // UnityEngine.UI.CanvasScaler enums/field order in dump.cs and installed GameCanvas:
                // ScaleWithScreenSize = 1, ScreenMatchMode.Expand = 1. Other modes are not approximated.
                if (mode != 1 || matchMode != 1 || preset != 0)
                    throw new NotSupportedException("Native UI requires ordinary ScaleWithScreenSize / Expand CanvasScaler.");
                Positive(result.ReferencePixelsPerUnit); Positive(result.Reference); Positive(factor);
                Positive(fallbackDpi); Positive(spriteDpi); Positive(dynamicPpu);
                if (match < 0 || match > 1 || physical < 0 || physical > 4)
                    throw new InvalidDataException("Invalid native CanvasScaler settings.");
                return result;
            }
        }

        static long ComponentHeader(BinaryReader reader)
        {
            long owner = LocalReference(reader);
            byte enabled = reader.ReadByte(); Align(reader);
            if (enabled != 1) throw new NotSupportedException("Native layout component is disabled or invalid.");
            int scriptFile = reader.ReadInt32(); long script = reader.ReadInt64();
            if (scriptFile < 0 || script == 0) throw new InvalidDataException("Invalid native layout MonoScript reference.");
            ReadString(reader);
            return owner;
        }
        static string GameObject(byte[] bytes, out long[] components)
        {
            using (var reader = Reader(bytes))
            {
                int count = Count(reader, 1024, 12); components = new long[count];
                for (int i = 0; i < count; i++) components[i] = LocalReference(reader);
                reader.ReadInt32(); // layer
                return ReadString(reader);
            }
        }
        static long LocalReference(BinaryReader reader, bool allowNull = false)
        {
            int file = reader.ReadInt32(); long id = reader.ReadInt64();
            if (file != 0) throw new NotSupportedException("External native UI hierarchy reference.");
            if (!allowNull && id == 0) throw new InvalidDataException("Null native UI hierarchy reference.");
            return id;
        }
        static int Count(BinaryReader reader, int maximum, int stride)
        {
            int count = reader.ReadInt32();
            if (count < 0 || count > maximum || count * (long)stride > reader.BaseStream.Length - reader.BaseStream.Position)
                throw new InvalidDataException("Invalid or truncated native UI table.");
            return count;
        }
        static string ReadString(BinaryReader reader)
        {
            int length = Count(reader, 65536, 1);
            string value = Encoding.UTF8.GetString(reader.ReadBytes(length)); Align(reader); return value;
        }
        static void Align(BinaryReader reader)
        {
            long next = (reader.BaseStream.Position + 3) & ~3L;
            if (next > reader.BaseStream.Length) throw new EndOfStreamException();
            reader.BaseStream.Position = next;
        }
        static BinaryReader Reader(byte[] bytes)
        {
            if (bytes == null || bytes.Length > 1024 * 1024) throw new InvalidDataException("Invalid native UI object size.");
            return new BinaryReader(new MemoryStream(bytes, false), Encoding.UTF8);
        }
        static float Number(BinaryReader reader) { float value = reader.ReadSingle(); Finite(value); return value; }
        static Vector2 Vector(BinaryReader reader) => new Vector2(Number(reader), Number(reader));
        static void Finite(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) throw new InvalidDataException("Non-finite native UI layout value.");
        }
        static void Finite(Vector2 value) { Finite(value.x); Finite(value.y); }
        static void Positive(float value)
        {
            Finite(value); if (value <= 0) throw new InvalidDataException("Native UI layout requires a positive size/scale.");
        }
        static void Positive(Vector2 value) { Positive(value.x); Positive(value.y); }
    }
}
