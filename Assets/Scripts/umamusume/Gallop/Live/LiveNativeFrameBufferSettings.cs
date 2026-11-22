using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AnimateToUnity;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// Read-only current-installed UI camera settings for GallopFrameBuffer presentation.
    /// Uses Gallop.UIManager's serialized _uiCamera PPtr, never a scene/name search. Multiple
    /// packaged UIManager variants are accepted only when their actual Camera and local
    /// Transform settings agree. Current installed resources are not relabelled October.
    /// </summary>
    public sealed class LiveNativeFrameBufferSettings
    {
        readonly byte[] cameraRecord;
        public string SourcePath { get; }
        public int EquivalentPrefabCount { get; }
        public Vector3 LocalPosition { get; }
        public Quaternion LocalRotation { get; }
        public Vector3 LocalScale { get; }
        public CameraClearFlags ClearFlags { get; }
        public Color Background { get; }
        public Rect Viewport { get; }
        public float Near { get; }
        public float Far { get; }
        public float FieldOfView { get; }
        public float OrthographicSize { get; }
        public float Depth { get; }
        public int CullingMask { get; }
        public bool Orthographic { get; }
        public bool Enabled { get; }
        public bool Hdr { get; }
        public bool Msaa { get; }
        public bool OcclusionCulling { get; }
        public PresentationLayout NativePresentationLayout { get; private set; }

        LiveNativeFrameBufferSettings(byte[] camera, byte[] transform, string source, int candidates)
        {
            if (camera == null || camera.Length != 184 || transform == null || transform.Length < 68)
                throw new InvalidDataException("Unsupported native UI Camera/Transform layout.");
            cameraRecord = (byte[])camera.Clone(); SourcePath = source; EquivalentPrefabCount = candidates;
            using (var r = Reader(camera))
            {
                Pointer(r); Enabled = Bool(r); Align(r);
                ClearFlags = (CameraClearFlags)r.ReadInt32(); Background = ColorValue(r);
                r.BaseStream.Position = 100; Viewport = new Rect(Number(r), Number(r), Number(r), Number(r));
                Near = Number(r); Far = Number(r); FieldOfView = Number(r); Orthographic = Bool(r); Align(r);
                OrthographicSize = Number(r); Depth = Number(r); CullingMask = r.ReadInt32();
                r.ReadInt32(); if (Pointer(r, true) != 0) throw new NotSupportedException("Authored UI target texture requires an explicit owner.");
                r.ReadInt32(); r.ReadInt32(); Hdr = Bool(r); Msaa = Bool(r);
                if (Bool(r)) throw new NotSupportedException("Native dynamic-resolution UI camera is not supported.");
                r.ReadByte(); OcclusionCulling = Bool(r);
            }
            using (var r = Reader(transform))
            {
                Pointer(r); LocalRotation = new Quaternion(Number(r), Number(r), Number(r), Number(r));
                LocalPosition = Vector(r); LocalScale = Vector(r);
            }
            if (!Enum.IsDefined(typeof(CameraClearFlags), ClearFlags) || !Orthographic || !(Far > Near)
                || OrthographicSize <= 0 || Viewport.width <= 0 || Viewport.height <= 0)
                throw new InvalidDataException("Invalid native UI camera configuration.");
        }

        public static LiveNativeFrameBufferSettings ReadInstalled(string persistentPath)
        {
            if (string.IsNullOrWhiteSpace(persistentPath)) throw new ArgumentNullException(nameof(persistentPath));
            var root = Directory.GetParent(Path.GetFullPath(persistentPath)) ?? throw new DirectoryNotFoundException(persistentPath);
            string scriptsPath = Path.Combine(root.FullName, "globalgamemanagers.assets"), resourcesPath = Path.Combine(root.FullName, "resources.assets");
            // Deny concurrent native writes for the whole snapshot; no Config singleton or
            // file import, and the shared bounded reader only seeks selected object payloads.
            using (var scriptsLock = File.Open(scriptsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var resourcesLock = File.Open(resourcesPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var scripts = new AnNativeFontSettings.SerializedFile(scriptsPath))
            {
                long script = scripts.FindScript("UIManager", "Gallop", "umamusume");
                using (var file = new AnNativeFontSettings.SerializedFile(resourcesPath, script, "globalgamemanagers.assets"))
                {
                    var managers = file.ReadMatchingComponents(script, "globalgamemanagers.assets", 16);
                    if (managers.Count == 0) throw new InvalidDataException("Native Gallop.UIManager prefab is missing.");
                    //75 current Camera objects, not a full MonoBehaviour scan. IDs come from
                    // the type table and each component pointer is owner-checked below.
                    var cameras = file.ReadClassObjects(20);
                    var rows = new List<(byte[] camera, byte[] transform)>();
                    foreach (var manager in managers.Values)
                    {
                        long cameraId;
                        using (var r = Reader(manager))
                        {
                            Pointer(r); if (!Bool(r)) continue; Align(r); r.ReadInt32(); r.ReadInt64(); Text(r);
                            cameraId = Pointer(r); // TDI26105 first serialized field _uiCamera; no skipped nonserialized fields.
                        }
                        if (!cameras.TryGetValue(cameraId, out var camera)) throw new InvalidDataException("UIManager camera reference has wrong class.");
                        long owner; using (var r = Reader(camera)) owner = Pointer(r);
                        byte[] go = file.ReadObjectClass(owner, 1); long transformId;
                        using (var r = Reader(go))
                        {
                            int count = Count(r, 256); if (count == 0) throw new InvalidDataException("UI camera GameObject has no components.");
                            transformId = Pointer(r); bool foundCamera = transformId == cameraId;
                            for (int i = 1; i < count; i++) foundCamera |= Pointer(r) == cameraId;
                            if (!foundCamera) throw new InvalidDataException("UI Camera/GameObject ownership mismatch.");
                        }
                        // Unity GameObject component0 is Transform; class checked, not name guessed.
                        byte[] transform = file.ReadObjectClass(transformId, 4);
                        using (var r = Reader(transform)) if (Pointer(r) != owner) throw new InvalidDataException("UI transform owner mismatch.");
                        rows.Add((camera, transform));
                    }
                    var result = FromEquivalentRecords(rows, resourcesPath);
                    long viewScript = scripts.FindScript("LiveView", "Gallop", "umamusume");
                    long portraitScript = scripts.FindScript("PortraitUIBase", "Gallop", "umamusume");
                    long buttonScript = scripts.FindScript("ButtonCommon", "Gallop", "umamusume");
                    using (var views = new AnNativeFontSettings.SerializedFile(resourcesPath, viewScript, "globalgamemanagers.assets"))
                    using (var portraits = new AnNativeFontSettings.SerializedFile(resourcesPath, portraitScript, "globalgamemanagers.assets"))
                        result.NativePresentationLayout = PresentationLayout.Read(views, viewScript, portraits, portraitScript, buttonScript);
                    return result;
                }
            }
        }

        public sealed class NativeRect
        {
            public readonly Vector2 AnchorMin, AnchorMax, AnchoredPosition, SizeDelta, Pivot;
            public readonly Vector3 LocalPosition, Scale;
            public readonly Quaternion Rotation;
            public readonly long Id, Parent, Owner;
            public readonly IReadOnlyList<long> Children;
            internal NativeRect(long id, byte[] bytes)
            {
                if (id == 0) throw new InvalidDataException("Native RectTransform has a null path ID.");
                if (bytes == null) throw new ArgumentNullException(nameof(bytes));
                Id = id;
                using (var r = Reader(bytes))
                {
                    // Installed v22 class224 release payload: owner PPtr@0, quaternion@12,
                    // localPosition@28, localScale@40, children count@52, N PPtrs@56,
                    // father@56+12N, then anchorMin/Max, anchoredPosition, sizeDelta, pivot.
                    // Exact size is108+12N. Both LiveView pause targets author scale(2,2,1);
                    // this is valid UI data, not a reason to discard the record or its TRS.
                    Owner = Pointer(r); Rotation = new Quaternion(Number(r), Number(r), Number(r), Number(r));
                    LocalPosition = Vector(r); Scale = Vector(r); int count = Count(r, 2048);
                    if (bytes.Length != 108 + count * 12) throw new InvalidDataException("Unsupported native RectTransform payload.");
                    var children = new long[count]; var unique = new HashSet<long>();
                    for (int i = 0; i < count; i++)
                    {
                        children[i] = Pointer(r);
                        if (children[i] == id || !unique.Add(children[i])) throw new InvalidDataException("Invalid native RectTransform child reference.");
                    }
                    Children = Array.AsReadOnly(children); Parent = Pointer(r, true);
                    AnchorMin = Pair(r); AnchorMax = Pair(r); AnchoredPosition = Pair(r); SizeDelta = Pair(r); Pivot = Pair(r);
                }
                if (Parent == Id || ((double)Rotation.x * Rotation.x + (double)Rotation.y * Rotation.y
                    + (double)Rotation.z * Rotation.z + (double)Rotation.w * Rotation.w) == 0)
                    throw new InvalidDataException("Invalid native RectTransform parent/rotation.");
            }
            internal void Apply(RectTransform target)
            {
                target.localPosition = LocalPosition; target.localRotation = Rotation; target.localScale = Scale;
                target.anchorMin = AnchorMin; target.anchorMax = AnchorMax; target.pivot = Pivot; target.sizeDelta = SizeDelta;
                // RectTransform derives local X/Y from the current parent's rect and anchors.
                // Serialized Transform X/Y are the prefab's redundant cached layout, NOT an
                // extra translation. Preserve local Z, which anchoredPosition(Vector2) loses.
                target.anchoredPosition3D = new Vector3(AnchoredPosition.x, AnchoredPosition.y, LocalPosition.z);
            }
            static Vector2 Pair(BinaryReader r) => new Vector2(Number(r), Number(r));
        }
        /// <summary>Only the authored chains to native live measurement rectangles, not UI
        /// scripts or framebuffer image quads. The host supplies the current contents-safe-area
        /// rectangle in logical UI coordinates, before the authored hierarchy's TRS.</summary>
        public sealed class PresentationLayout
        {
            public readonly IReadOnlyList<NativeRect> Rectangles;
            public readonly long RootId, ContentsId, LandscapeId, PortraitId, FullPortraitId;
            internal PresentationLayout(List<NativeRect> nodes, long root, long contents, long landscape, long portrait, long full)
            {
                if (nodes == null) throw new ArgumentNullException(nameof(nodes));
                RootId = root; ContentsId = contents; LandscapeId = landscape; PortraitId = portrait; FullPortraitId = full;
                Rectangles = new List<NativeRect>(nodes).AsReadOnly(); Validate();
            }
            void Validate()
            {
                if (Rectangles.Count == 0 || Rectangles.Count > 64) throw new InvalidDataException("Native presentation hierarchy bound.");
                var byId = new Dictionary<long, NativeRect>();
                foreach (var node in Rectangles)
                {
                    if (node == null || byId.ContainsKey(node.Id)) throw new InvalidDataException("Duplicate/null native presentation node.");
                    byId.Add(node.Id, node);
                }
                if (!byId.TryGetValue(RootId, out var root) || root.Parent != 0
                    || !byId.TryGetValue(ContentsId, out var contents) || contents.Parent != RootId)
                    throw new InvalidDataException("Native presentation root/contents ownership mismatch.");
                foreach (long id in new[] { LandscapeId, PortraitId, FullPortraitId })
                    if (id != 0 && !byId.ContainsKey(id)) throw new InvalidDataException("Native display measurement target missing.");
                foreach (var node in Rectangles)
                {
                    var visited = new HashSet<long>(); var current = node;
                    while (current.Id != RootId)
                    {
                        if (!visited.Add(current.Id) || !byId.TryGetValue(current.Parent, out var parent)
                            || !parent.Children.Contains(current.Id))
                            throw new InvalidDataException("Disconnected/cyclic native presentation parent chain.");
                        current = parent;
                    }
                    foreach (long child in node.Children)
                        if (byId.TryGetValue(child, out var included) && included.Parent != node.Id)
                            throw new InvalidDataException("Native presentation child/father mismatch.");
                }
            }
            internal static PresentationLayout Read(AnNativeFontSettings.SerializedFile views, long viewScript,
                AnNativeFontSettings.SerializedFile portraits, long portraitScript, long buttonScript)
            {
                var all = views.ReadMatchingComponents(viewScript, "globalgamemanagers.assets", 16);
                if (all.Count != 1) throw new InvalidDataException("LiveView prefab missing/ambiguous for native presentation.");
                var view = all.Single(); long owner, landscapeButton, portraitRoot, fullButton; int scriptFile;
                using (var r = Reader(view.Value))
                {
                    owner = Pointer(r); if (!Bool(r)) throw new InvalidDataException("Disabled native LiveView."); Align(r);
                    scriptFile = r.ReadInt32(); r.ReadInt64(); Text(r);
                    // TDI25693 LockableBehaviour has NO serialized fields. TDI25863 ViewBase
                    // serializes ONLY animation-list and bottom-right; _contentsRoot/+0x40 and
                    // _overSafeAreaContentsRoot/+0x48 are not serialized. TDI11939 then starts.
                    int animations = Count(r, 128); for (int i = 0; i < animations; i++) { r.ReadInt32(); Pointer(r, true); }
                    Pointer(r, true); // ViewBase.InOutAnimationBottomRightTarget
                    Pointer(r, true); landscapeButton = Pointer(r, true); // LiveView +0x50 root, +0x58 ButtonCommon
                    Pointer(r, true); Pointer(r, true); portraitRoot = Pointer(r, true); // +0x60 fade, +0x68 title, +0x70 root
                    for (int i = 0; i < 7; i++) Pointer(r, true); // +0x78..+0xA8, not the display target
                    Pointer(r, true); fullButton = Pointer(r, true); // +0xB0 root, +0xB8 ButtonCommon
                }
                long root = TransformOfGameObject(views, owner, view.Key), portrait = 0;
                long portraitRootRect = portraitRoot == 0 ? 0 : TransformOfGameObject(views, portraitRoot);
                foreach (var component in portraits.ReadMatchingComponents(portraitScript, "globalgamemanagers.assets", 32))
                {
                    using (var r = Reader(component.Value))
                    {
                        long parent = Pointer(r); Bool(r); Align(r); r.ReadInt32(); r.ReadInt64(); Text(r);
                        if (parent != portraitRoot) continue;
                        if (portrait != 0) throw new InvalidDataException("Live PortraitUI reference ambiguous.");
                        TransformOfGameObject(views, parent, component.Key); portrait = Pointer(r);
                    }
                }
                if (portraitRoot != 0 && portrait == 0) throw new InvalidDataException("LiveView portrait root has no matching typed PortraitUIBase.");
                long ButtonRect(long component)
                {
                    if (component == 0) return 0;
                    using (var r = Reader(views.ReadObjectClass(component, 114)))
                    {
                        long parent = Pointer(r); Bool(r); Align(r);
                        if (r.ReadInt32() != scriptFile || r.ReadInt64() != buttonScript)
                            throw new InvalidDataException("LiveView display measurement reference is not native ButtonCommon.");
                        return TransformOfGameObject(views, parent, component);
                    }
                }
                // Native InitializeView0x37F30F1/3105/3111: View._landscapePauseButton+0x58
                // -> GetComponent<RectTransform> -> controller._landscapeDisplayRectTransform+0x98.
                //0x37F3167/317E/318A does +0xB8 -> +0xA8;0x37F3221..32AD does portraitRoot
                // -> PortraitUIBase._3DViewportRect+0x20 -> +0xA0. RawImage fade fields are NOT
                // used. SetOrientation0x37EAAA3/AB4C/B263 reads local rect.size, not a world AABB.
                long landscape = ButtonRect(landscapeButton), full = ButtonRect(fullButton);
                var nodes = new Dictionary<long, NativeRect>();
                void Include(long id)
                {
                    if (id == 0 || nodes.ContainsKey(id)) return;
                    if (nodes.Count >= 64) throw new InvalidDataException("Native presentation chain exceeds bounded hierarchy.");
                    var node = new NativeRect(id, views.ReadObjectClass(id, 224));
                    if (TransformOfGameObject(views, node.Owner) != id) throw new InvalidDataException("Native RectTransform/GameObject ownership mismatch.");
                    nodes.Add(id, node); if (id != root) Include(node.Parent);
                }
                Include(root); Include(landscape); Include(full); Include(portrait);
                // ViewBase.SetupContentsRoot0x4A65E0C..E19 calls Transform.Find("ContentsRoot").
                // Verify the named immediate child in the selected chains; do not infer the
                // contents role merely because an arbitrary child happens to be shared.
                var contents = nodes.Values.Where(n => n.Id != root && n.Parent == root
                    && GameObjectName(views, n.Owner) == "ContentsRoot").ToArray();
                if (contents.Length != 1) throw new InvalidDataException("Native live contents-root chain is missing/ambiguous.");
                var result = new PresentationLayout(nodes.Values.ToList(), root, contents[0].Id, landscape, portrait, full);
                if (portrait != 0)
                {
                    long id = portrait;
                    while (id != portraitRootRect && id != root) id = nodes[id].Parent;
                    if (id != portraitRootRect) throw new InvalidDataException("PortraitUI viewport is outside its authored root.");
                }
                return result;
            }
            static long TransformOfGameObject(AnNativeFontSettings.SerializedFile file, long owner, long component = 0)
            {
                using (var r = Reader(file.ReadObjectClass(owner, 1)))
                {
                    int count = Count(r, 256); if (count == 0) throw new InvalidDataException("Native UI object has no Transform.");
                    long transform = Pointer(r); bool found = component == 0 || transform == component;
                    for (int i = 1; i < count; i++) found |= Pointer(r) == component;
                    if (!found) throw new InvalidDataException("Native UI component/GameObject ownership mismatch.");
                    return transform;
                }
            }
            static string GameObjectName(AnNativeFontSettings.SerializedFile file, long owner)
            {
                using (var r = Reader(file.ReadObjectClass(owner, 1)))
                { int count = Count(r, 256); for (int i = 0; i < count; i++) Pointer(r); r.ReadInt32(); return Text(r); }
            }
            public LayoutInstance Create(Camera uiCamera, Transform lifetimeParent)
            { return new LayoutInstance(this, uiCamera, lifetimeParent); }
        }
        public sealed class LayoutInstance : IDisposable
        {
            readonly PresentationLayout layout; readonly Camera ui; readonly Transform lifetimeParent;
            readonly bool hasLifetimeParent;
            readonly Dictionary<long, RectTransform> nodes = new Dictionary<long, RectTransform>();
            readonly List<RectTransform> owned = new List<RectTransform>();
            readonly LiveNativeFrameBufferPresentation.UiBindings bindings;
            GameObject rootObject; bool disposed;
            public RectTransform GameCanvas { get; private set; }
            public RectTransform ViewRoot => nodes[layout.RootId];
            public RectTransform ContentsRoot => nodes[layout.ContentsId];
            internal LayoutInstance(PresentationLayout layout, Camera ui, Transform parent, Action<RectTransform> afterCreate = null)
            {
                this.layout = layout ?? throw new ArgumentNullException(nameof(layout));
                this.ui = ui != null ? ui : throw new ArgumentNullException(nameof(ui));
                lifetimeParent = parent; hasLifetimeParent = !ReferenceEquals(parent, null);
                if (!ui.gameObject.scene.IsValid() || (hasLifetimeParent && (parent == null || !parent.gameObject.scene.IsValid())))
                    throw new ArgumentException("Native presentation requires live scene objects, not assets/destroyed lifetime parents.");
                try
                {
                    // This separate, viewer-owned coordinate frame is NOT the serialized
                    // LiveView RectTransform. Resizing/transport must never overwrite its TRS.
                    GameCanvas = Allocate("Native live logical UI"); rootObject = GameCanvas.gameObject;
                    GameCanvas.SetParent(parent, false);
                    GameCanvas.anchorMin = GameCanvas.anchorMax = GameCanvas.pivot = new Vector2(.5f, .5f);
                    foreach (var node in layout.Rectangles)
                    {
                        var target = Allocate("Native rect " + node.Id); nodes.Add(node.Id, target);
                        target.SetParent(GameCanvas, false); // every partial allocation has an owner before linking
                    }
                    foreach (var node in layout.Rectangles)
                    {
                        var target = nodes[node.Id];
                        target.SetParent(node.Id == layout.RootId ? GameCanvas : nodes[node.Parent], false);
                        node.Apply(target);
                    }
                    RectTransform Get(long id) => id == 0 ? null : nodes[id];
                    bindings = new LiveNativeFrameBufferPresentation.UiBindings(ui, GameCanvas, ContentsRoot,
                        Get(layout.LandscapeId), Get(layout.PortraitId), Get(layout.FullPortraitId));
                }
                catch { Dispose(); throw; }
                RectTransform Allocate(string name)
                {
                    var target = new GameObject(name, typeof(RectTransform)) { hideFlags = HideFlags.HideAndDontSave }.GetComponent<RectTransform>();
                    owned.Add(target); afterCreate?.Invoke(target); return target;
                }
            }
            public LiveNativeFrameBufferPresentation.Evaluation Evaluate(LiveNativeQualityContext quality, Vector2Int normalSize,
                LiveNativeFrameBufferPresentation.DisplayMode displayMode, Rect contentsInLogicalUi)
            {
                if (disposed) throw new ObjectDisposedException(nameof(LayoutInstance));
                if (quality == null) throw new ArgumentNullException(nameof(quality));
                if (normalSize.x <= 0 || normalSize.y <= 0) throw new ArgumentOutOfRangeException(nameof(normalSize));
                if ((uint)displayMode > 2) throw new ArgumentOutOfRangeException(nameof(displayMode));
                if (ui == null || rootObject == null || (hasLifetimeParent && lifetimeParent == null))
                    throw new InvalidOperationException("Native presentation lost its borrowed camera/lifetime owner.");
                if (GameCanvas.parent != lifetimeParent || nodes.Values.Any(n => n == null))
                    throw new InvalidOperationException("Native presentation hierarchy was replaced/destroyed.");
                foreach (var node in layout.Rectangles)
                    if (nodes[node.Id].parent != (node.Id == layout.RootId ? GameCanvas : nodes[node.Parent]))
                        throw new InvalidOperationException("Native presentation hierarchy was reparented by another owner.");
                if (!ui.orthographic) throw new NotSupportedException("Native UI presentation rect projection requires the authored orthographic camera.");
                if (!Finite(contentsInLogicalUi.x) || !Finite(contentsInLogicalUi.y) || !Finite(contentsInLogicalUi.xMax)
                    || !Finite(contentsInLogicalUi.yMax) || contentsInLogicalUi.width <= 0 || contentsInLogicalUi.height <= 0)
                    throw new ArgumentException("Supply actual finite logical safe-area contents rect.");
                Vector2 logical = quality.LogicalScreenSize;
                GameCanvas.sizeDelta = logical;
                // Host supplies the already-resolved safe rectangle. Solve rect size/pivot
                // position in the view's layout coordinates while retaining authored anchors,
                // pivot, rotation, signed/nonuniform scale and local Z. Do not scale a world AABB.
                ContentsRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, contentsInLogicalUi.width);
                ContentsRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentsInLogicalUi.height);
                Vector2 position = ViewRoot.rect.min + contentsInLogicalUi.position + Vector2.Scale(contentsInLogicalUi.size, ContentsRoot.pivot);
                ContentsRoot.localPosition = new Vector3(position.x, position.y, ContentsRoot.localPosition.z);
                if (layout.PortraitId != 0 && displayMode == LiveNativeFrameBufferPresentation.DisplayMode.Portrait && !quality.IsFullPortrait)
                    nodes[layout.PortraitId].sizeDelta = new Vector2(0, logical.x / (16f / 9f)); // PortraitUIBase.Initialize0x380AE16..AE4B; full-portrait skips0x37F320E.
                foreach (var target in owned) target.ForceUpdateRectTransforms();
                // Only measurement points cross this host/native coordinate boundary. Use the
                // actual camera projection and viewport, not Screen size, lossyScale or a guessed
                // canvas plane. An orthographic near-plane basis also works for padded viewports.
                // Cancel the lifetime parent as a MATRIX: inverse TRS decomposition loses shear
                // under rotated/nonuniform/mirrored ancestors. Authored child TRS remains intact.
                float near = ui.nearClipPlane;
                Vector3 bottomLeft = ui.ViewportToWorldPoint(new Vector3(0, 0, near));
                Vector3 right = ui.ViewportToWorldPoint(new Vector3(1, 0, near)) - bottomLeft;
                Vector3 up = ui.ViewportToWorldPoint(new Vector3(0, 1, near)) - bottomLeft;
                Vector3 forward = ui.ViewportToWorldPoint(new Vector3(0, 0, near + 1)) - bottomLeft;
                var logicalToUi = new Matrix4x4();
                logicalToUi.SetColumn(0, (Vector4)(right / logical.x)); logicalToUi.SetColumn(1, (Vector4)(up / logical.y));
                logicalToUi.SetColumn(2, (Vector4)(forward * (up.magnitude / logical.y)));
                Vector3 center = bottomLeft + right * .5f + up * .5f;
                logicalToUi.SetColumn(3, new Vector4(center.x, center.y, center.z, 1));
                return LiveNativeFrameBufferPresentation.Evaluate(quality, normalSize, displayMode,
                    bindings.Snapshot(displayMode, logicalToUi * GameCanvas.worldToLocalMatrix));
            }
            static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
            public void Dispose()
            {
                if (disposed) return; disposed = true;
                var ownedTransforms = new HashSet<Transform>(owned.Where(n => n != null).Cast<Transform>());
                // Release exact allocations even if reparented; do not destroy borrowed cameras,
                // lifetime parents or foreign children attached to our private rects afterwards.
                foreach (var target in owned)
                {
                    if (target == null) continue;
                    Transform survivor = target.parent;
                    while (survivor != null && ownedTransforms.Contains(survivor)) survivor = survivor.parent;
                    for (int i = target.childCount - 1; i >= 0; i--)
                    {
                        Transform child = target.GetChild(i);
                        if (!ownedTransforms.Contains(child)) child.SetParent(survivor, true);
                    }
                }
                for (int i = owned.Count - 1; i >= 0; i--)
                    if (owned[i] != null) UnityEngine.Rendering.CoreUtils.Destroy(owned[i].gameObject);
                owned.Clear(); nodes.Clear(); rootObject = null; GameCanvas = null;
            }
        }

        public static LiveNativeFrameBufferSettings FromEquivalentRecords(IReadOnlyList<(byte[] camera, byte[] transform)> records, string provenance)
        {
            if (records == null || records.Count == 0) throw new ArgumentException("Supply at least one verified native UI camera record.", nameof(records));
            var first = records[0];
            foreach (var row in records)
            {
                if (row.camera == null || row.camera.Length != 184 || row.transform == null || row.transform.Length < 68)
                    throw new InvalidDataException("Unsupported native UI record.");
                if (!row.camera.Skip(12).SequenceEqual(first.camera.Skip(12))
                    || !row.transform.Skip(12).Take(40).SequenceEqual(first.transform.Skip(12).Take(40)))
                    throw new InvalidDataException("Packaged UIManager camera variants disagree; an explicit prefab identity is required.");
            }
            return new LiveNativeFrameBufferSettings(first.camera, first.transform, provenance, records.Count);
        }

        /// <summary>Apply only to the caller's newly created, session-owned UI camera.</summary>
        public void Apply(Camera camera)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (!camera.gameObject.scene.IsValid()) throw new ArgumentException("Do not apply native UI settings to an asset.", nameof(camera));
            camera.transform.localPosition = LocalPosition; camera.transform.localRotation = LocalRotation; camera.transform.localScale = LocalScale;
            camera.clearFlags = ClearFlags; camera.backgroundColor = Background; camera.rect = Viewport;
            camera.nearClipPlane = Near; camera.farClipPlane = Far; camera.fieldOfView = FieldOfView;
            camera.orthographic = Orthographic; camera.orthographicSize = OrthographicSize; camera.depth = Depth;
            camera.cullingMask = CullingMask; camera.allowHDR = Hdr; camera.allowMSAA = Msaa;
            camera.allowDynamicResolution = false; camera.useOcclusionCulling = OcclusionCulling;
            using (var r = Reader(cameraRecord))
            {
                r.BaseStream.Position = 36; int projection = r.ReadInt32(); camera.usePhysicalProperties = projection == 2;
                camera.gateFit = (Camera.GateFitMode)r.ReadInt32(); camera.iso = r.ReadInt32(); camera.shutterSpeed = Number(r);
                camera.aperture = Number(r); camera.focusDistance = Number(r); camera.focalLength = Number(r); camera.bladeCount = r.ReadInt32();
                camera.curvature = new Vector2(Number(r), Number(r)); camera.barrelClipping = Number(r); camera.anamorphism = Number(r);
                camera.sensorSize = new Vector2(Number(r), Number(r)); camera.lensShift = new Vector2(Number(r), Number(r));
                r.BaseStream.Position = 144; camera.renderingPath = (RenderingPath)r.ReadInt32(); Pointer(r, true);
                camera.targetDisplay = r.ReadInt32(); camera.stereoTargetEye = (StereoTargetEyeMask)r.ReadInt32();
                r.BaseStream.Position = 171; camera.forceIntoRenderTexture = Bool(r);
                r.BaseStream.Position = 176; camera.stereoConvergence = Number(r); camera.stereoSeparation = Number(r);
            }
            // Caller enables AFTER binding the explicit presentation target/renderer.
            camera.enabled = false;
        }
        static BinaryReader Reader(byte[] bytes) => new BinaryReader(new MemoryStream(bytes, false), new UTF8Encoding(false, true));
        static void Align(BinaryReader r) => r.BaseStream.Position = (r.BaseStream.Position + 3) & ~3L;
        static long Pointer(BinaryReader r, bool optional = false)
        {
            int file = r.ReadInt32(); long id = r.ReadInt64();
            if (file != 0 || (!optional && id == 0)) throw new InvalidDataException("External/null native UI pointer."); return id;
        }
        static int Count(BinaryReader r, int max) { int n = r.ReadInt32(); if (n < 0 || n > max) throw new InvalidDataException("Native UI array bound."); return n; }
        static string Text(BinaryReader r)
        { int n = Count(r, 4096); var bytes = r.ReadBytes(n); if (bytes.Length != n) throw new EndOfStreamException(); Align(r); return new UTF8Encoding(false, true).GetString(bytes); }
        static bool Bool(BinaryReader r) { byte value = r.ReadByte(); if (value > 1) throw new InvalidDataException("Native boolean."); return value == 1; }
        static float Number(BinaryReader r) { float value = r.ReadSingle(); if (float.IsNaN(value) || float.IsInfinity(value)) throw new InvalidDataException("Native nonfinite scalar."); return value; }
        static Vector3 Vector(BinaryReader r) => new Vector3(Number(r), Number(r), Number(r));
        static Color ColorValue(BinaryReader r) => new Color(Number(r), Number(r), Number(r), Number(r));
    }
}
