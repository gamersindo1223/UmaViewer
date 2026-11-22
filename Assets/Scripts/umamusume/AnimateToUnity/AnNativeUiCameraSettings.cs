using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace AnimateToUnity
{
    /// <summary>The installed game's orthographic UI depth/projection contract, not an eyeballed camera.</summary>
    public sealed class AnNativeUiCameraSettings
    {
        public float Near { get; private set; }
        public float Far { get; private set; }
        public float OrthographicSize { get; private set; }
        public int CullingMask { get; private set; }
        public Vector3 LocalPosition { get; private set; }
        public Quaternion LocalRotation { get; private set; }
        public int CanvasSortingLayer { get; private set; }
        public int CanvasSortingOrder { get; private set; }

        public static AnNativeUiCameraSettings ReadInstalled(string persistentPath, string canvasName = null)
        {
            string directory = Directory.GetParent(Path.GetFullPath(persistentPath))?.FullName;
            if (directory == null) throw new FileNotFoundException("Installed game data directory unavailable.");
            using (var file = new AnNativeFontSettings.SerializedFile(Path.Combine(directory, "resources.assets"), wantedClass: 20))
            {
                var cameras = file.ReadClassObjects(20); // Unity Camera class ID, not a content path ID.
                var ownerIds = new HashSet<long>();
                foreach (byte[] data in cameras.Values)
                    using (var reader = Reader(data))
                    {
                        if (reader.ReadInt32() != 0) throw new NotSupportedException("External native UI camera owner.");
                        ownerIds.Add(reader.ReadInt64());
                    }
                var owners = file.ReadObjects(ownerIds);
                var transformIds = new HashSet<long>();
                var transformsByOwner = new Dictionary<long, long>();
                foreach (var pair in owners)
                    if (GameObjectName(pair.Value) == "UICamera")
                        using (var reader = Reader(pair.Value))
                        {
                            if (reader.ReadInt32() < 1 || reader.ReadInt32() != 0)
                                throw new InvalidDataException("Native UICamera transform missing.");
                            long transformId = reader.ReadInt64();
                            transformsByOwner.Add(pair.Key, transformId); transformIds.Add(transformId);
                        }
                var transforms = file.ReadObjects(transformIds);
                AnNativeUiCameraSettings result = null;
                foreach (byte[] data in cameras.Values)
                    using (var reader = Reader(data))
                    {
                        reader.ReadInt32(); long owner = reader.ReadInt64();
                        if (!owners.TryGetValue(owner, out var gameObject) || GameObjectName(gameObject) != "UICamera") continue;
                        reader.ReadInt32(); reader.ReadInt32(); // enabled (aligned), clear flags
                        reader.BaseStream.Position += 16; // background color
                        // Unity 2022 Camera serialized layout: projection/gate/physical lens settings.
                        // Verified against installed resources.assets Camera type tree (UICamera).
                        reader.BaseStream.Position += 80;
                        var current = new AnNativeUiCameraSettings { Near = reader.ReadSingle(), Far = reader.ReadSingle() };
                        reader.ReadSingle(); // field of view
                        bool orthographic = reader.ReadInt32() != 0;
                        current.OrthographicSize = reader.ReadSingle(); reader.ReadSingle(); // depth
                        current.CullingMask = reader.ReadInt32();
                        using (var transform = Reader(transforms[transformsByOwner[owner]]))
                        {
                            transform.BaseStream.Position = 12; // owner PPtr
                            current.LocalRotation = new Quaternion(transform.ReadSingle(), transform.ReadSingle(), transform.ReadSingle(), transform.ReadSingle());
                            current.LocalPosition = new Vector3(transform.ReadSingle(), transform.ReadSingle(), transform.ReadSingle());
                        }
                        if (!orthographic || !(current.OrthographicSize > 0) || !(current.Near < current.Far)
                            || float.IsInfinity(current.OrthographicSize) || float.IsInfinity(current.Near) || float.IsInfinity(current.Far))
                            throw new InvalidDataException("Native UICamera projection layout changed.");
                        if (result != null && (result.Near != current.Near || result.Far != current.Far
                            || result.OrthographicSize != current.OrthographicSize || result.CullingMask != current.CullingMask
                            || result.LocalPosition != current.LocalPosition || result.LocalRotation != current.LocalRotation))
                            throw new InvalidDataException("Ambiguous native UICamera projection settings.");
                        result = current;
                    }
                if (result == null) throw new InvalidDataException("Installed UICamera not found.");
                if (canvasName != null) ReadCanvas(file, result, canvasName);
                return result;
            }
        }
        static void ReadCanvas(AnNativeFontSettings.SerializedFile file, AnNativeUiCameraSettings result, string canvasName)
        {
            var canvases = file.ReadClassObjects(223); // Unity Canvas class ID.
            var ids = new HashSet<long>();
            foreach (byte[] data in canvases.Values)
                using (var reader = Reader(data))
                { if (reader.ReadInt32() == 0) ids.Add(reader.ReadInt64()); }
            var owners = file.ReadObjects(ids);
            bool found = false;
            foreach (byte[] data in canvases.Values)
                using (var reader = Reader(data))
                {
                    int external = reader.ReadInt32(); long owner = reader.ReadInt64();
                    if (external != 0 || !owners.TryGetValue(owner, out var obj) || GameObjectName(obj) != canvasName) continue;
                    reader.ReadInt32();
                    if (reader.ReadInt32() != (int)RenderMode.WorldSpace)
                        throw new NotSupportedException("Native Canvas render mode changed.");
                    reader.BaseStream.Position += 12 + 4; // camera PPtr, planeDistance
                    reader.ReadBoolean(); reader.ReadBoolean();
                    if (!reader.ReadBoolean()) throw new NotSupportedException("Native Canvas no longer overrides sorting.");
                    reader.ReadBoolean(); reader.ReadSingle(); reader.ReadBoolean();
                    reader.BaseStream.Position = (reader.BaseStream.Position + 3) & ~3L;
                    reader.ReadInt32(); reader.ReadInt32(); // additional channels, standalone rect update
                    int layer = reader.ReadInt32(), order = reader.ReadInt16();
                    if (found && (result.CanvasSortingLayer != layer || result.CanvasSortingOrder != order))
                        throw new InvalidDataException("Ambiguous native canvas sorting.");
                    result.CanvasSortingLayer = layer; result.CanvasSortingOrder = order; found = true;
                }
            if (!found) throw new InvalidDataException("Installed Canvas not found: " + canvasName);
        }
        static BinaryReader Reader(byte[] bytes) => new BinaryReader(new MemoryStream(bytes), Encoding.UTF8);
        static string GameObjectName(byte[] data)
        {
            using (var reader = Reader(data))
            {
                int count = reader.ReadInt32();
                if (count < 0 || count > 1024) throw new InvalidDataException("Invalid native GameObject component table.");
                reader.BaseStream.Position += count * 12L + 4; // component PPtrs, layer
                int length = reader.ReadInt32();
                if (length < 0 || length > 65536 || length > reader.BaseStream.Length - reader.BaseStream.Position)
                    throw new InvalidDataException("Invalid native GameObject name.");
                return Encoding.UTF8.GetString(reader.ReadBytes(length));
            }
        }
    }
}
