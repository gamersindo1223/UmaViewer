using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AnimateToUnity;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Read-only installed live prefab data. Creates no Unity objects and changes no assets,
    /// quality settings, render targets or startup gates. Apply only to cameras owned by the live session.</summary>
    public sealed class LiveNativeCameraSettings
    {
        // Reader budgets, not authored camera/hierarchy counts. Payload reads also inherit SerializedFile's 1 MiB cap.
        const int MaximumNodes = 256, MaximumDepth = 64, MaximumComponents = 1024;
        static readonly Encoding Utf8 = new UTF8Encoding(false, true);

        public bool DirectorBloomEnabled { get; private set; }
        public IReadOnlyList<CameraState> MainCameras { get; private set; }
        public IReadOnlyList<HierarchyNode> MainHierarchy { get; private set; }
        public CameraState InsetCamera { get; private set; }
        public IReadOnlyList<HierarchyNode> InsetHierarchy { get; private set; }

        public sealed class HierarchyNode
        {
            // Indices refer to MainHierarchy or InsetHierarchy, never native path IDs. Root has ParentIndex == -1.
            public int ParentIndex { get; }
            public string Name { get; }
            public int Layer { get; }
            public bool ActiveSelf { get; }
            public Vector3 LocalPosition { get; }
            public Quaternion LocalRotation { get; }
            public Vector3 LocalScale { get; }
            internal readonly long Owner, TransformId, Father, CameraId, FlareId;
            internal readonly long[] Children, Components;

            internal HierarchyNode(long owner, int parent, Func<long, int, byte[]> readObject, Func<long, int> classOf)
            {
                Owner = owner; ParentIndex = parent;
                using (var reader = Reader(readObject(owner, 1)))
                {
                    Components = References(reader, MaximumComponents);
                    if (Components.Length == 0) throw Invalid("GameObject has no components.");
                    Layer = reader.ReadInt32(); Name = ReadString(reader);
                    reader.ReadUInt16(); // Native tag-table index is not a viewer tag name.
                    ActiveSelf = Boolean(reader); End(reader);
                    if (Layer < 0 || Layer > 31) throw Invalid("Invalid GameObject layer.");
                }
                // Identify exact component classes, not component order or names such as MotionCamera/MultiCamera1.
                foreach (long component in Components)
                    switch (classOf(component))
                    {
                        case 4:
                            if (TransformId != 0) throw Invalid("Multiple Transforms on one owner.");
                            TransformId = component; break;
                        case 20:
                            if (CameraId != 0) throw Invalid("Multiple Cameras on one owner.");
                            CameraId = component; break;
                        case 124:
                            if (FlareId != 0) throw Invalid("Multiple FlareLayers on one owner.");
                            FlareId = component; break;
                    }
                if (TransformId == 0) throw Invalid("GameObject Transform is missing.");
                using (var reader = Reader(readObject(TransformId, 4)))
                {
                    if (LocalReference(reader) != owner) throw Invalid("Transform owner mismatch.");
                    // Unity 2022 release Transform: owner, local quaternion/position/scale, children, father.
                    LocalRotation = new Quaternion(Number(reader), Number(reader), Number(reader), Number(reader));
                    LocalPosition = Vector3Value(reader); LocalScale = Vector3Value(reader);
                    Children = References(reader, MaximumNodes); Father = LocalReference(reader, true); End(reader);
                    double norm = (double)LocalRotation.x * LocalRotation.x + (double)LocalRotation.y * LocalRotation.y
                        + (double)LocalRotation.z * LocalRotation.z + (double)LocalRotation.w * LocalRotation.w;
                    // Floating-point quaternion validation tolerance, not a reconstructed transform value.
                    if (Math.Abs(norm - 1) > .001) throw Invalid("Non-unit Transform rotation.");
                }
            }

            /// <summary>Apply local fields after the caller has established ParentIndex parenting.
            /// Native scripts, tags and unrelated components are deliberately not instantiated.</summary>
            public void Apply(Transform target)
            {
                if (target == null) throw new ArgumentNullException(nameof(target));
                RequireSceneObject(target.gameObject);
                target.name = Name; target.gameObject.layer = Layer;
                target.localPosition = LocalPosition; target.localRotation = LocalRotation; target.localScale = LocalScale;
                target.gameObject.SetActive(ActiveSelf);
            }
        }

        public sealed class CameraState
        {
            public int NodeIndex { get; }
            public int DirectorNodeIndex { get; }
            public string Name => node.Name;
            public Vector3 LocalPosition => node.LocalPosition;
            public Quaternion LocalRotation => node.LocalRotation;
            public Vector3 LocalScale => node.LocalScale;
            public bool Enabled { get; }
            public CameraClearFlags ClearFlags { get; }
            public Color Background { get; }
            public Rect Rect { get; }
            public float Near { get; }
            public float Far { get; }
            public float Fov { get; }
            public bool Orthographic { get; }
            public float OrthoSize { get; }
            public float Depth { get; }
            public int CullingMask { get; }
            public RenderingPath RenderingPath { get; }
            public bool Hdr { get; }
            public bool Msaa { get; }
            public bool DynamicResolution { get; }
            public bool ForceIntoRenderTexture { get; }
            public bool OcclusionCulling { get; }
            public int TargetDisplay { get; }
            public StereoTargetEyeMask TargetEye { get; }
            public float StereoConvergence { get; }
            public float StereoSeparation { get; }
            public bool UsePhysicalProperties { get; }
            public Camera.GateFitMode GateFit { get; }
            public int Iso { get; }
            public float ShutterSpeed { get; }
            public float Aperture { get; }
            public float FocusDistance { get; }
            public float FocalLength { get; }
            public int BladeCount { get; }
            public Vector2 Curvature { get; }
            public float BarrelClipping { get; }
            public float Anamorphism { get; }
            public Vector2 SensorSize { get; }
            public Vector2 LensShift { get; }
            public bool HasFlareLayer { get; }
            public bool FlareLayerEnabled { get; }
            readonly HierarchyNode node;

            internal CameraState(HierarchyNode node, int nodeIndex, int directorNodeIndex, Func<long, int, byte[]> readObject)
            {
                this.node = node; NodeIndex = nodeIndex; DirectorNodeIndex = directorNodeIndex;
                using (var reader = Reader(readObject(node.CameraId, 20)))
                {
                    // Installed Unity 2022.3 release Camera v2, 184 bytes (typed native-monitor-prefab.json).
                    // Physical fields occupy 36..99; viewport100, clips116/120, FOV124, depth136, flags168..172.
                    if (reader.BaseStream.Length != 184) throw Invalid("Unsupported Camera record size.");
                    if (LocalReference(reader) != node.Owner) throw Invalid("Camera owner mismatch.");
                    Enabled = Boolean(reader); Align(reader);
                    ClearFlags = (CameraClearFlags)reader.ReadInt32();
                    Background = new Color(Number(reader), Number(reader), Number(reader), Number(reader));
                    int projection = reader.ReadInt32();
                    // Core RP14 Camera/CameraUI.Drawers.cs ProjectionMatrixMode: Explicit0, Implicit1, PhysicalPropertiesBased2.
                    if (projection != 1 && projection != 2) throw new NotSupportedException("Native explicit/unknown camera projection requires a matrix adapter.");
                    UsePhysicalProperties = projection == 2;
                    GateFit = (Camera.GateFitMode)reader.ReadInt32(); Iso = reader.ReadInt32();
                    ShutterSpeed = Number(reader); Aperture = Number(reader); FocusDistance = Number(reader);
                    FocalLength = Number(reader); BladeCount = reader.ReadInt32(); Curvature = Vector2Value(reader);
                    BarrelClipping = Number(reader); Anamorphism = Number(reader);
                    SensorSize = Vector2Value(reader); LensShift = Vector2Value(reader);
                    Rect = new Rect(Number(reader), Number(reader), Number(reader), Number(reader));
                    Near = Number(reader); Far = Number(reader); Fov = Number(reader);
                    Orthographic = Boolean(reader); Align(reader);
                    OrthoSize = Number(reader); Depth = Number(reader); CullingMask = reader.ReadInt32();
                    RenderingPath = (RenderingPath)reader.ReadInt32();
                    if (LocalReference(reader, true) != 0)
                        throw new NotSupportedException("Native authored Camera target texture requires explicit resource routing.");
                    TargetDisplay = reader.ReadInt32(); TargetEye = (StereoTargetEyeMask)reader.ReadInt32();
                    Hdr = Boolean(reader); Msaa = Boolean(reader); DynamicResolution = Boolean(reader);
                    ForceIntoRenderTexture = Boolean(reader); OcclusionCulling = Boolean(reader); Align(reader);
                    StereoConvergence = Number(reader); StereoSeparation = Number(reader); End(reader);
                    if (!Enum.IsDefined(typeof(CameraClearFlags), ClearFlags) || !Enum.IsDefined(typeof(RenderingPath), RenderingPath)
                        || !Enum.IsDefined(typeof(Camera.GateFitMode), GateFit) || !Enum.IsDefined(typeof(StereoTargetEyeMask), TargetEye)
                        || !(Far > Near) || (!Orthographic && Near <= 0) || !(Fov > 0 && Fov < 180) || OrthoSize <= 0
                        || Rect.width <= 0 || Rect.height <= 0 || TargetDisplay < 0 || TargetDisplay >= 8
                        || Iso <= 0 || ShutterSpeed <= 0 || FocusDistance <= 0 || FocalLength <= 0
                        || Aperture < Camera.kMinAperture || Aperture > Camera.kMaxAperture
                        || BladeCount < Camera.kMinBladeCount || BladeCount > Camera.kMaxBladeCount
                        || Curvature.x <= 0 || Curvature.y < Curvature.x || BarrelClipping < 0 || BarrelClipping > 1
                        || Anamorphism < -1 || Anamorphism > 1 || SensorSize.x <= 0 || SensorSize.y <= 0
                        || StereoConvergence <= 0 || StereoSeparation < 0)
                        throw Invalid("Invalid Camera fields."); // Eight target displays is a Unity API limit, not prefab content.
                }
                HasFlareLayer = node.FlareId != 0;
                if (HasFlareLayer)
                    using (var reader = Reader(readObject(node.FlareId, 124)))
                    {
                        if (LocalReference(reader) != node.Owner) throw Invalid("FlareLayer owner mismatch.");
                        FlareLayerEnabled = Boolean(reader); Align(reader); End(reader);
                    }
            }

            /// <summary>Apply prefab fields to a session-owned camera. Parenting is separate; targets,
            /// URP data and native startup depth/post gates stay under the session's routing ownership.
            /// Borrowed cameras need a separate save/restore lease, not this initialization operation.</summary>
            public void Apply(Camera camera)
            {
                if (camera == null) throw new ArgumentNullException(nameof(camera));
                RequireSceneObject(camera.gameObject);
                var layers = camera.GetComponents<FlareLayer>();
                if (layers.Length > 1 || (!HasFlareLayer && layers.Length != 0))
                    throw new InvalidOperationException("Session camera has FlareLayer components absent from its native state.");
                node.Apply(camera.transform);
                camera.clearFlags = ClearFlags; camera.backgroundColor = Background;
                camera.usePhysicalProperties = false;
                camera.gateFit = GateFit; camera.iso = Iso; camera.shutterSpeed = ShutterSpeed;
                camera.aperture = Aperture; camera.focusDistance = FocusDistance; camera.bladeCount = BladeCount;
                camera.curvature = Curvature; camera.barrelClipping = BarrelClipping; camera.anamorphism = Anamorphism;
                camera.sensorSize = SensorSize; camera.lensShift = LensShift;
                camera.fieldOfView = Fov; camera.usePhysicalProperties = UsePhysicalProperties;
                camera.focalLength = FocalLength;
                if (!UsePhysicalProperties) camera.fieldOfView = Fov; // Physical mode derives FOV from the authored lens.
                camera.rect = Rect; camera.nearClipPlane = Near; camera.farClipPlane = Far;
                camera.orthographic = Orthographic; camera.orthographicSize = OrthoSize; camera.depth = Depth;
                camera.cullingMask = CullingMask; camera.renderingPath = RenderingPath;
                camera.targetDisplay = TargetDisplay; camera.stereoTargetEye = TargetEye;
                camera.stereoConvergence = StereoConvergence; camera.stereoSeparation = StereoSeparation;
                camera.allowHDR = Hdr; camera.allowMSAA = Msaa; camera.allowDynamicResolution = DynamicResolution;
                camera.forceIntoRenderTexture = ForceIntoRenderTexture; camera.useOcclusionCulling = OcclusionCulling;
                if (HasFlareLayer)
                {
                    var flare = layers.Length == 0 ? camera.gameObject.AddComponent<FlareLayer>() : layers[0];
                    flare.enabled = FlareLayerEnabled;
                }
                camera.enabled = Enabled;
                // No names, quality flags or output/monitor roles can confer flare eligibility here.
                // Director.UpdateMainCamera0x4D3B030 depth and MultiCamera source depths are later startup/runtime mutations.
            }
        }

        public static LiveNativeCameraSettings ReadInstalled(string persistentPath)
        {
            if (string.IsNullOrWhiteSpace(persistentPath)) throw new ArgumentException("Installed Persistent path is required.", nameof(persistentPath));
            string fullPath = Path.GetFullPath(persistentPath);
            string directory = fullPath.Length <= Path.GetPathRoot(fullPath).Length ? null
                : Directory.GetParent(fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))?.FullName;
            if (directory == null) throw new FileNotFoundException("Installed game data directory unavailable.");
            string scriptsPath = Path.Combine(directory, "globalgamemanagers.assets");
            string resourcesPath = Path.Combine(directory, "resources.assets");
            string scriptFile = Path.GetFileName(scriptsPath);
            // Deny concurrent writers for the whole snapshot, including the two script-filtered resource scans.
            // No Config singleton, imports, asset loads, cached path IDs or writes to the installation.
            using (var scriptsLock = File.Open(scriptsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var resourcesLock = File.Open(resourcesPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                long directorScript, insetScript;
                using (var scripts = new AnNativeFontSettings.SerializedFile(scriptsPath))
                {
                    directorScript = scripts.FindScript("Director", "Gallop.Live", "umamusume");
                    insetScript = scripts.FindScript("MultiCameraComposite", "Gallop.Live", "umamusume");
                }
                Dictionary<long, byte[]> directors;
                using (var resources = new AnNativeFontSettings.SerializedFile(resourcesPath, directorScript, scriptFile))
                    directors = resources.ReadMatchingComponents(directorScript, scriptFile, 2);
                using (var resources = new AnNativeFontSettings.SerializedFile(resourcesPath, insetScript, scriptFile))
                using (var classes = new ComponentClasses(resourcesPath))
                    return Parse(directors, resources.ReadMatchingComponents(insetScript, scriptFile, 2),
                        resources.ReadObjectClass, classes.ClassOf);
            }
        }

        // Bounded synthetic seam. Production always supplies exact script-filtered components and checked payload reads.
        internal static LiveNativeCameraSettings Parse(IReadOnlyDictionary<long, byte[]> directors,
            IReadOnlyDictionary<long, byte[]> insets, Func<long, int, byte[]> readObject, Func<long, int> classOf)
        {
            if (readObject == null) throw new ArgumentNullException(nameof(readObject));
            if (classOf == null) throw new ArgumentNullException(nameof(classOf));
            try
            {
                var director = Single(directors, "Director"); var inset = Single(insets, "MultiCameraComposite");
                long directorOwner, insetOwner; long[] cameraNodes; bool bloom;
                using (var reader = Reader(director.Value))
                {
                    directorOwner = ComponentHeader(reader);
                    // dump.cs Gallop.Live.Director serialized prefix / installed typed record:
                    // state, _liveCurrentTime, _isEnableBloom, MonitorTextureArray, _globalLightTransform, _cameraNodes.
                    // MonitorTextureArray IS serialized; there is no extra float between time and bloom.
                    reader.ReadInt32(); Number(reader); bloom = Boolean(reader); Align(reader);
                    int monitors = Count(reader, MaximumNodes, 12);
                    for (int i = 0; i < monitors; i++) LocalReference(reader, true);
                    LocalReference(reader, true);
                    cameraNodes = References(reader, MaximumNodes);
                    if (cameraNodes.Length == 0) throw Invalid("Director has no camera nodes.");
                }
                using (var reader = Reader(inset.Value)) insetOwner = ComponentHeader(reader);
                var main = new Graph(directorOwner, director.Key, "Director", readObject, classOf);
                var secondary = new Graph(insetOwner, inset.Key, "MultiCameraComposite", readObject, classOf);
                foreach (long owner in secondary.Indices.Keys)
                    if (main.Indices.ContainsKey(owner)) throw Invalid("Main and inset prefab hierarchies overlap.");
                var cameras = new CameraState[cameraNodes.Length]; var selected = new HashSet<int>();
                for (int i = 0; i < cameraNodes.Length; i++)
                {
                    if (!main.Indices.TryGetValue(cameraNodes[i], out int directorNode))
                        throw Invalid("Director camera node is outside its prefab hierarchy.");
                    int cameraNode = main.FindCamera(directorNode);
                    if (!selected.Add(cameraNode)) throw Invalid("Director camera nodes resolve to the same Camera.");
                    cameras[i] = new CameraState(main.Nodes[cameraNode], cameraNode, directorNode, readObject);
                }
                if (secondary.Nodes[0].CameraId == 0) throw Invalid("MultiCameraComposite owner has no Camera.");
                return new LiveNativeCameraSettings
                {
                    DirectorBloomEnabled = bloom, MainCameras = Array.AsReadOnly(cameras),
                    MainHierarchy = main.Nodes.AsReadOnly(), InsetHierarchy = secondary.Nodes.AsReadOnly(),
                    InsetCamera = new CameraState(secondary.Nodes[0], 0, 0, readObject)
                };
            }
            catch (EndOfStreamException exception) { throw new InvalidDataException("Truncated native live-camera record.", exception); }
            catch (DecoderFallbackException exception) { throw new InvalidDataException("Invalid native live-camera UTF-8 name.", exception); }
        }

        sealed class Graph
        {
            internal readonly List<HierarchyNode> Nodes = new List<HierarchyNode>();
            internal readonly Dictionary<long, int> Indices = new Dictionary<long, int>();
            readonly List<int> ends = new List<int>();
            readonly HashSet<long> transforms = new HashSet<long>();
            readonly Func<long, int, byte[]> readObject;
            readonly Func<long, int> classOf;

            internal Graph(long owner, long component, string expectedName, Func<long, int, byte[]> readObject, Func<long, int> classOf)
            {
                this.readObject = readObject; this.classOf = classOf;
                Add(owner, -1, 0, 0);
                var root = Nodes[0];
                if (root.Name != expectedName || Array.IndexOf(root.Components, component) < 0 || classOf(component) != 114)
                    throw Invalid("Native " + expectedName + " component/owner identity mismatch.");
            }
            void Add(long owner, int parent, long expectedTransform, int depth)
            {
                if (depth >= MaximumDepth || Nodes.Count == MaximumNodes || Indices.ContainsKey(owner))
                    throw Invalid("Native camera hierarchy is cyclic, repeated or exceeds its budget.");
                var node = new HierarchyNode(owner, parent, readObject, classOf);
                if ((expectedTransform != 0 && node.TransformId != expectedTransform) || !transforms.Add(node.TransformId)
                    || node.Father != (parent < 0 ? 0 : Nodes[parent].TransformId))
                    throw Invalid("Native camera Transform parent/child reference mismatch.");
                int index = Nodes.Count; Indices.Add(owner, index); Nodes.Add(node); ends.Add(0);
                foreach (long child in node.Children)
                {
                    long childOwner;
                    using (var reader = Reader(readObject(child, 4))) childOwner = LocalReference(reader);
                    Add(childOwner, index, child, depth + 1);
                }
                ends[index] = Nodes.Count;
            }
            internal int FindCamera(int directorNode)
            {
                // Director.InitializeCamera: GetComponent<Camera>(), then GetComponentInChildren<Camera>().
                // Multiple descendant candidates are not resolved by an accidental name or enumeration order.
                if (Nodes[directorNode].CameraId != 0) return directorNode;
                int found = -1;
                for (int i = directorNode + 1; i < ends[directorNode]; i++)
                {
                    if (!Nodes[i].ActiveSelf) { i = ends[i] - 1; continue; } // GetComponentInChildren excludes inactive descendant branches.
                    if (Nodes[i].CameraId == 0) continue;
                    if (found >= 0) throw Invalid("Ambiguous child Camera beneath Director camera node.");
                    found = i;
                }
                if (found < 0) throw Invalid("Director camera node has no Camera.");
                return found;
            }
        }

        // SerializedFile exposes class-checked payload reads but no class query. This tiny metadata-only
        // companion identifies attached component classes by binary seek; it never loads class-wide
        // Camera/Transform/MonoBehaviour payloads or allocates the 1.9M-entry object table.
        // Constructed only AFTER SerializedFile validated this write-locked v22, stripped-tree file.
        sealed class ComponentClasses : IDisposable
        {
            readonly BinaryReader reader;
            readonly int[] classes;
            readonly int count;
            readonly long table;
            internal ComponentClasses(string path)
            {
                reader = new BinaryReader(File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read), Utf8);
                try
                {
                    reader.BaseStream.Position = 48; // Serialized-file v22 extended header.
                    int length = 0;
                    while (reader.ReadByte() != 0)
                        if (++length > 4096) throw Invalid("Unterminated serialized-file version.");
                    reader.ReadInt32();
                    if (Boolean(reader)) throw new NotSupportedException("Native camera reader requires stripped type trees.");
                    classes = new int[Count(reader, 65536, 23)];
                    for (int i = 0; i < classes.Length; i++)
                    {
                        classes[i] = reader.ReadInt32(); reader.ReadByte(); reader.ReadInt16();
                        Skip(reader, classes[i] == 114 ? 32 : 16);
                    }
                    count = Count(reader, 4000000, 24); Align(reader); table = reader.BaseStream.Position;
                }
                catch { reader.Dispose(); throw; }
            }
            internal int ClassOf(long id)
            {
                int low = 0, high = count - 1;
                while (low <= high)
                {
                    int middle = low + (high - low) / 2;
                    reader.BaseStream.Position = table + middle * 24L;
                    long current = reader.ReadInt64();
                    if (current < id) { low = middle + 1; continue; }
                    if (current > id) { high = middle - 1; continue; }
                    Skip(reader, 12); int type = reader.ReadInt32();
                    if (id == 0 || type < 0 || type >= classes.Length) throw Invalid("Invalid component type reference.");
                    return classes[type];
                }
                throw Invalid("Referenced native component is missing: " + id);
            }
            public void Dispose() => reader.Dispose();
        }

        static KeyValuePair<long, byte[]> Single(IReadOnlyDictionary<long, byte[]> components, string name)
        {
            if (components == null || components.Count != 1) throw Invalid("Expected exactly one installed " + name + ".");
            foreach (var component in components)
                if (component.Key != 0) return component;
            throw Invalid("Null installed " + name + " component ID.");
        }
        static long ComponentHeader(BinaryReader reader)
        {
            long owner = LocalReference(reader);
            bool enabled = Boolean(reader); Align(reader);
            if (!enabled) throw new NotSupportedException("Disabled native live prefab script requires an explicit startup adapter.");
            int file = reader.ReadInt32(); long script = reader.ReadInt64();
            if (file <= 0 || script == 0) throw Invalid("Invalid native MonoScript reference.");
            ReadString(reader); return owner;
        }
        static long[] References(BinaryReader reader, int maximum)
        {
            var result = new long[Count(reader, maximum, 12)]; var unique = new HashSet<long>();
            for (int i = 0; i < result.Length; i++)
                if (!unique.Add(result[i] = LocalReference(reader))) throw Invalid("Duplicate native reference.");
            return result;
        }
        static long LocalReference(BinaryReader reader, bool allowNull = false)
        {
            int file = reader.ReadInt32(); long id = reader.ReadInt64();
            if (file != 0) throw new NotSupportedException("External native live-camera reference.");
            if (id == 0 && !allowNull) throw Invalid("Null native live-camera reference.");
            return id;
        }
        static BinaryReader Reader(byte[] bytes)
        {
            if (bytes == null || bytes.Length > 1024 * 1024) throw Invalid("Native live-camera record exceeds its budget.");
            return new BinaryReader(new MemoryStream(bytes, false), Utf8);
        }
        static int Count(BinaryReader reader, int maximum, int stride)
        {
            int value = reader.ReadInt32();
            if (value < 0 || value > maximum || value * (long)stride > reader.BaseStream.Length - reader.BaseStream.Position)
                throw Invalid("Invalid/truncated native live-camera table.");
            return value;
        }
        static string ReadString(BinaryReader reader)
        {
            int length = Count(reader, 65536, 1);
            string result = Utf8.GetString(reader.ReadBytes(length)); Align(reader); return result;
        }
        static bool Boolean(BinaryReader reader)
        {
            byte value = reader.ReadByte();
            if (value > 1) throw Invalid("Invalid native boolean.");
            return value != 0;
        }
        static void Skip(BinaryReader reader, long length)
        {
            if (length > reader.BaseStream.Length - reader.BaseStream.Position) throw new EndOfStreamException();
            reader.BaseStream.Position += length;
        }
        static void Align(BinaryReader reader) => Skip(reader, ((reader.BaseStream.Position + 3) & ~3L) - reader.BaseStream.Position);
        static void End(BinaryReader reader)
        {
            if (reader.BaseStream.Position != reader.BaseStream.Length) throw Invalid("Native live-camera record layout changed.");
        }
        static float Number(BinaryReader reader)
        {
            float value = reader.ReadSingle();
            if (float.IsNaN(value) || float.IsInfinity(value)) throw Invalid("Non-finite native live-camera value.");
            return value;
        }
        static Vector2 Vector2Value(BinaryReader reader) => new Vector2(Number(reader), Number(reader));
        static Vector3 Vector3Value(BinaryReader reader) => new Vector3(Number(reader), Number(reader), Number(reader));
        static void RequireSceneObject(GameObject target)
        {
            if (!target.scene.IsValid()) throw new InvalidOperationException("Apply requires a session-owned scene instance, not a saved asset.");
        }
        static InvalidDataException Invalid(string message) => new InvalidDataException(message);
    }
}
