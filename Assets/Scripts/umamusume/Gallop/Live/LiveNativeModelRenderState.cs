using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // GraphicSettings.LayerIndex is a protocol ordinal, NOT a Unity GameObject layer.
    // Inputs are the initialized native GraphicSettings._layerMask and the authored
    // StaticVariableDefine.CG3D.LiveModelController.LIVE_LAYER_INDEX_ARRAY (length3).
    public sealed class LiveNativeModelLayerMap
    {
        readonly int[] graphicsLayers, liveLayers;
        public string SourcePath { get; private set; }
        public static LiveNativeModelLayerMap ReadInstalled(string persistentPath)
        {
            if (string.IsNullOrWhiteSpace(persistentPath)) throw new ArgumentException("Supply the installed Persistent directory.", nameof(persistentPath));
            var data = Directory.GetParent(Path.GetFullPath(persistentPath));
            if (data == null) throw new FileNotFoundException("Installed native data directory is unavailable.");
            return ReadGlobalGameManagers(Path.Combine(data.FullName, "globalgamemanagers"));
        }
        public static LiveNativeModelLayerMap ReadGlobalGameManagers(string path)
        {
            string full = Path.GetFullPath(path); var before = new FileInfo(full);
            long length = before.Length; DateTime modified = before.LastWriteTimeUtc;
            // Existing bounded v22 reader follows class IDs/object table; no fixed path ID,
            // serialized offset, game assembly import, Unity engine action or source write.
            using (var file = new AnimateToUnity.AnNativeFontSettings.SerializedFile(full, wantedClass: 78))
            {
                var values = file.ReadClassObjects(78);
                if (values.Count != 1) throw new InvalidDataException("Native TagManager is missing or ambiguous.");
                var result = FromTagManager(values.Values.Single());
                before.Refresh();
                if (before.Length != length || before.LastWriteTimeUtc != modified)
                    throw new IOException("Native TagManager changed during read.");
                result.SourcePath = full; return result;
            }
        }
        public static LiveNativeModelLayerMap FromTagManager(byte[] bytes)
        {
            if (bytes == null || bytes.Length > 1024 * 1024) throw new ArgumentException("Invalid bounded native TagManager object.", nameof(bytes));
            using (var reader = new BinaryReader(new MemoryStream(bytes, false), new UTF8Encoding(false, true)))
            {
                int Count(int limit)
                {
                    int count = reader.ReadInt32();
                    if (count < 0 || count > limit) throw new InvalidDataException("Invalid native TagManager array length.");
                    return count;
                }
                string Text()
                {
                    int count = Count(4096); byte[] text = reader.ReadBytes(count);
                    if (text.Length != count) throw new EndOfStreamException();
                    reader.BaseStream.Position = (reader.BaseStream.Position + 3) & ~3L;
                    if (reader.BaseStream.Position > reader.BaseStream.Length) throw new EndOfStreamException();
                    return new UTF8Encoding(false, true).GetString(text);
                }
                // Unity2022 TagManager class78: tags vector, layers vector, sorting layers.
                int tags = Count(4096); for (int i = 0; i < tags; i++) Text();
                if (Count(32) != 32) throw new InvalidDataException("Native TagManager must contain32 layer slots.");
                var names = new string[32]; for (int i = 0; i < names.Length; i++) names[i] = Text();
                return FromNativeLayerNames(names);
            }
        }
        public static LiveNativeModelLayerMap FromNativeLayerNames(IReadOnlyList<string> names)
        {
            if (names == null || names.Count != 32) throw new ArgumentException("Supply32 installed native Unity layer names.", nameof(names));
            var mapping = Enumerable.Repeat(-1, 25).ToArray();
            // GraphicSettings.InitializeLayerMask0x49EE460, protocol TDI25627. Names
            // are native role identifiers; numeric Unity slots always come from TagManager.
            void ResolveName(int ordinal, string name)
            {
                var matches = Enumerable.Range(0, names.Count).Where(index => string.Equals(names[index], name, StringComparison.Ordinal)).ToArray();
                if (matches.Length != 1) throw new InvalidDataException("Native character layer missing/ambiguous: " + name);
                mapping[ordinal] = matches[0];
            }
            ResolveName(0, "Default"); ResolveName(1, "CHAR"); ResolveName(2, "BG"); ResolveName(3, "EFFECT");
            ResolveName(4, "Water"); ResolveName(5, "CircleProfile"); ResolveName(6, "Ignore Raycast");
            ResolveName(7, "3D"); ResolveName(8, "TransparentFX"); ResolveName(9, "TouchEffect");
            ResolveName(10, "NO_VISIBLE"); ResolveName(11, "UI"); ResolveName(12, "3D_UI");
            ResolveName(13, "Background3D_NotReflect"); ResolveName(14, "Character3D_NotReflect");
            ResolveName(15, "Character3D_0"); ResolveName(16, "Character3D_1"); ResolveName(17, "CardShader");
            ResolveName(18, "SystemUI"); ResolveName(19, "BG_UI"); ResolveName(20, "CharaMini");
            ResolveName(21, "Loading"); ResolveName(22, "StoryStill"); ResolveName(23, "Background3D_OnlyReflect");
            ResolveName(24, "SoftwareCursor");
            // Static cctor0x5783760 allocates3; metadata default at0x18745E0 is
            // 01 00 00 00 0F 00 00 00 10 00 00 00, SHA256 field
            // 5A906B9A0F1E348D840B1E97668BFD3389D4BA99BBADB6C136E46B414EC20D86.
            // These are native protocol ordinals, NOT authored Unity layer slots.
            return new LiveNativeModelLayerMap(mapping, new[] { 1, 15, 16 });
        }
        public LiveNativeModelLayerMap(IReadOnlyList<int> graphicsLayerMapping, IReadOnlyList<int> liveLayerIndices)
        {
            if (graphicsLayerMapping == null || liveLayerIndices == null) throw new ArgumentNullException("Native layer arrays are required.");
            // October dump.cs TDI25627 Num=25; LiveModelController.LIVE_LAYER_INDEX_MAX=3.
            if (graphicsLayerMapping.Count != 25 || liveLayerIndices.Count != 3)
                throw new ArgumentException("Native character layers require25 graphics entries and3 live entries.");
            graphicsLayers = graphicsLayerMapping.ToArray(); liveLayers = liveLayerIndices.ToArray();
            foreach (int index in liveLayers)
                if (index < 0 || index >= graphicsLayers.Length) throw new ArgumentOutOfRangeException(nameof(liveLayerIndices));
            foreach (int index in liveLayers.Concat(new[] { 1, 14 }).Distinct())
                if (graphicsLayers[index] < 0 || graphicsLayers[index] > 31)
                    throw new ArgumentException("Unresolved native character Unity layer at graphics index " + index);
        }
        public int ResolveGraphicLayer(int protocolOrdinal)
        {
            if (protocolOrdinal < 0 || protocolOrdinal >= graphicsLayers.Length) throw new ArgumentOutOfRangeException(nameof(protocolOrdinal));
            int value = graphicsLayers[protocolOrdinal];
            if (value < 0 || value > 31) throw new InvalidOperationException("Unresolved native graphics layer " + protocolOrdinal);
            return value;
        }
        public int GraphicMask(int protocolOrdinal) => 1 << ResolveGraphicLayer(protocolOrdinal);
        public int GraphicMask(params int[] protocolOrdinals)
        {
            if (protocolOrdinals == null) throw new ArgumentNullException(nameof(protocolOrdinals));
            int mask = 0; foreach (int ordinal in protocolOrdinals) mask |= GraphicMask(ordinal); return mask;
        }
        // Native StaticVariableDefine.CG3D.LiveModelController.GetCharacterCullingLayerMask0x57836E0.
        public int CharacterCullingMask => GraphicMask(1, 15, 16);
        public int SystemUiCullingMask => GraphicMask(18);
        public int Resolve(int liveLayerIndex, bool headPart, bool visibleMirror, bool visibleMirrorHead,
            bool changeOnlyDuringMirrorRendering)
        {
            // LiveModelController.GetLayer0x5654F90. Negative/out-of-range live index
            // uses LayerCHAR1; excluded mirror/head uses LayerCharacter3D_NotReflect14.
            int graphic = liveLayerIndex >= 0 && liveLayerIndex < liveLayers.Length ? liveLayers[liveLayerIndex] : 1;
            if (!changeOnlyDuringMirrorRendering && (!visibleMirror || headPart && !visibleMirrorHead)) graphic = 14;
            return graphicsLayers[graphic];
        }
    }

    // Per-model ownership of layer/shadow state. Does not set renderer.enabled or roots,
    // borrow another outfit's renderers, mutate source materials, or own prop visibility.
    public sealed class LiveNativeModelRenderState : IDisposable
    {
        // Viewer lifetime token for the existing native mirror policy. It does not
        // snapshot formation, caster state, or another owner's later layer writes.
        public readonly struct MirrorPolicy : IEquatable<MirrorPolicy>
        {
            public readonly bool HasMirror, Visible, VisibleHead, TemporaryOnly;
            public MirrorPolicy(bool hasMirror, bool visible, bool visibleHead, bool temporaryOnly)
            { HasMirror = hasMirror; Visible = visible; VisibleHead = visibleHead; TemporaryOnly = temporaryOnly; }
            public bool Equals(MirrorPolicy other) => HasMirror == other.HasMirror && Visible == other.Visible
                && VisibleHead == other.VisibleHead && TemporaryOnly == other.TemporaryOnly;
            public override bool Equals(object value) => value is MirrorPolicy other && Equals(other);
            public override int GetHashCode() => (HasMirror ? 1 : 0) | (Visible ? 2 : 0)
                | (VisibleHead ? 4 : 0) | (TemporaryOnly ? 8 : 0);
        }

        readonly LiveLoadedModelParts parts;
        readonly Dictionary<GameObject, int> originalLayers = new Dictionary<GameObject, int>();
        readonly Dictionary<GameObject, int> appliedLayers = new Dictionary<GameObject, int>();
        readonly Dictionary<Renderer, ShadowCastingMode> originalShadows = new Dictionary<Renderer, ShadowCastingMode>();
        readonly Dictionary<Renderer, ShadowCastingMode> appliedShadows = new Dictionary<Renderer, ShadowCastingMode>();
        readonly HashSet<Renderer> scratchOwned = new HashSet<Renderer>();
        readonly HashSet<GameObject> scratchObjects = new HashSet<GameObject>();
        readonly HashSet<Renderer> scratchCasters = new HashSet<Renderer>();
        readonly List<GameObject> scratchRemovedLayers = new List<GameObject>();
        readonly List<Renderer> scratchRemovedShadows = new List<Renderer>();
        readonly List<Renderer> cachedOwned = new List<Renderer>();
        readonly List<GameObject> cachedOwnedObjects = new List<GameObject>();
        readonly List<bool> cachedIsHead = new List<bool>();
        readonly List<bool> cachedIsCaster = new List<bool>();
        LiveNativeModelLayerMap layers;
        bool disposed, hasLayer, hasShadow, hasMirror, renderersDirty = true;
        bool mirrorVisible, mirrorHeadVisible, mirrorOnly;
        int liveLayer;
        ShadowCastingMode shadow;
        public LiveNativeModelRenderState(LiveLoadedModelParts model)
        {
            parts = model ?? throw new ArgumentNullException(nameof(model));
            parts.RenderersChanged += OnRenderersChanged;
        }
        void OnRenderersChanged()
        {
            renderersDirty = true;
            Refresh();
        }
        bool ArePublishedStatesCurrent()
        {
            if (renderersDirty) return false;
            for (int i = 0; i < cachedOwned.Count; i++)
            {
                var renderer = cachedOwned[i];
                if (renderer == null) return false;
                if (hasLayer)
                {
                    var target = cachedOwnedObjects[i];
                    if (!appliedLayers.TryGetValue(target, out int appliedLayer) || target.layer != appliedLayer) return false;
                }
                if (hasShadow && cachedIsCaster[i])
                {
                    if (!appliedShadows.TryGetValue(renderer, out var appliedShadow) || renderer.shadowCastingMode != appliedShadow) return false;
                }
            }
            return true;
        }
        public void ConfigureLayers(LiveNativeModelLayerMap mapping)
        {
            RequireAlive(); layers = mapping ?? throw new ArgumentNullException(nameof(mapping));
            // A normal live initializes the renderer's Character layer even without an
            // IsLayerIndex key; _liveLayerIndex starts at0, which resolves native LayerCHAR.
            hasLayer = true; Refresh();
        }
        public int ResolveLayer(bool headPart = false)
        {
            RequireAlive();
            if (layers == null || !hasLayer)
                throw new InvalidOperationException("Native model layers have not been configured.");
            return layers.Resolve(liveLayer, headPart, !hasMirror || mirrorVisible,
                !hasMirror || mirrorHeadVisible, hasMirror && mirrorOnly);
        }
        public MirrorPolicy CaptureMirrorPolicy()
        {
            RequireAlive();
            return new MirrorPolicy(hasMirror, mirrorVisible, mirrorHeadVisible, mirrorOnly);
        }
        public bool TryRestoreMirrorPolicy(MirrorPolicy expectedApplied, MirrorPolicy previous)
        {
            RequireAlive();
            if (!CaptureMirrorPolicy().Equals(expectedApplied)) return false;
            hasMirror = previous.HasMirror; mirrorVisible = previous.Visible;
            mirrorHeadVisible = previous.VisibleHead; mirrorOnly = previous.TemporaryOnly;
            // Only change renderer layers still carrying our last publication. A later
            // direct layer writer and formation/shadow state are outside this token.
            if (hasLayer)
            {
                var all = parts.AllRenderers;
                for (int i = 0; i < all.Count; i++)
                {
                    var renderer = all[i];
                    if (renderer == null || LiveLoadedModelParts.IsExternallyOwned(renderer)) continue;
                    var target = renderer.gameObject;
                    if (!appliedLayers.TryGetValue(target, out int applied) || target.layer != applied) continue;
                    var role = parts.RendererPart(renderer);
                    int layer = ResolveLayer(role == LiveModelResourceRole.Head || role == LiveModelResourceRole.Hair);
                    if (target.layer != layer) target.layer = layer;
                    appliedLayers[target] = layer;
                }
            }
            return true;
        }
        public void SetMirrorVisibility(bool visible, bool visibleHead, bool changeOnlyDuringMirrorRendering)
        {
            RequireAlive();
            if (hasMirror && mirrorVisible == visible && mirrorHeadVisible == visibleHead
                && mirrorOnly == changeOnlyDuringMirrorRendering && ArePublishedStatesCurrent()) return;
            hasMirror = true; mirrorVisible = visible; mirrorHeadVisible = visibleHead;
            mirrorOnly = changeOnlyDuringMirrorRendering; Refresh();
        }
        public void SetLiveLayerIndex(int index)
        {
            RequireAlive();
            if (layers == null) throw new InvalidOperationException("Native GraphicsSettings layer mapping was not supplied.");
            if (hasLayer && liveLayer == index && ArePublishedStatesCurrent()) return;
            hasLayer = true; liveLayer = index; Refresh();
        }
        public void SetCastShadow(bool enabled)
        {
            RequireAlive();
            var nextShadow = enabled ? ShadowCastingMode.On : ShadowCastingMode.Off;
            if (hasShadow && shadow == nextShadow && ArePublishedStatesCurrent()) return;
            hasShadow = true; shadow = nextShadow; Refresh();
        }
        public void ApplyFormation(Cutt.LiveFormationState state, bool castShadow)
        {
            RequireAlive();
            if (state.Key == null) throw new ArgumentException("Formation has no current key.", nameof(state));
            if (state.Key.IsLayerIndex && layers == null)
                throw new InvalidOperationException("Native GraphicsSettings layer mapping was not supplied.");
            bool nextHasLayer = hasLayer || state.Key.IsLayerIndex;
            int nextLiveLayer = state.Key.IsLayerIndex ? state.Key.LayerIndex : liveLayer;
            var nextShadow = castShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            if (hasLayer == nextHasLayer && liveLayer == nextLiveLayer && hasShadow && shadow == nextShadow && ArePublishedStatesCurrent()) return;
            if (state.Key.IsLayerIndex) { hasLayer = true; liveLayer = state.Key.LayerIndex; }
            hasShadow = true; shadow = nextShadow;
            Refresh();
        }
        static bool CastsNativeShadow(LiveModelMaterialRole role)
        {
            // CharaPartsHolder.SetShadowCasting0x506E0D0 field offsets70/B0/E0/F8/1A8,
            // prop arrays1C0/1D8/1F0 and alpha lists58/60/68. Brows/cheeks/jaw/eyes,
            // billboards and procedural facial/effect renderers retain authored shadow state.
            switch (role)
            {
                case LiveModelMaterialRole.Face: case LiveModelMaterialRole.Hair: case LiveModelMaterialRole.Body:
                case LiveModelMaterialRole.Tail: case LiveModelMaterialRole.Attachment:
                case LiveModelMaterialRole.BodyProp: case LiveModelMaterialRole.FaceProp: case LiveModelMaterialRole.HairProp:
                case LiveModelMaterialRole.BodyAlpha: case LiveModelMaterialRole.BodyAlphaSecond:
                case LiveModelMaterialRole.HairAlpha: case LiveModelMaterialRole.HairAlphaSecond:
                case LiveModelMaterialRole.AttachmentAlpha: return true;
                default: return false;
            }
        }
        public void Refresh()
        {
            if (disposed || parts.IsDisposed) return;
            scratchOwned.Clear();
            scratchObjects.Clear();
            scratchCasters.Clear();
            scratchRemovedLayers.Clear();
            scratchRemovedShadows.Clear();
            try
            {
                var all = parts.AllRenderers;
                for (int i = 0; i < all.Count; i++)
                {
                    var renderer = all[i];
                    if (renderer == null || LiveLoadedModelParts.IsExternallyOwned(renderer)) continue;
                    if (scratchOwned.Add(renderer)) scratchObjects.Add(renderer.gameObject);
                }
                foreach (var target in originalLayers.Keys)
                    if (target == null || !scratchObjects.Contains(target)) scratchRemovedLayers.Add(target);
                for (int i = 0; i < scratchRemovedLayers.Count; i++)
                {
                    var target = scratchRemovedLayers[i];
                    RestoreLayer(target); originalLayers.Remove(target); appliedLayers.Remove(target);
                }
                foreach (var target in originalShadows.Keys)
                    if (target == null || !scratchOwned.Contains(target)) scratchRemovedShadows.Add(target);
                for (int i = 0; i < scratchRemovedShadows.Count; i++)
                {
                    var target = scratchRemovedShadows[i];
                    RestoreShadow(target); originalShadows.Remove(target); appliedShadows.Remove(target);
                }
                if (hasShadow)
                {
                    var slots = parts.Materials?.Slots ?? LiveNativeMaterialSlots.Resolve(parts.Plan, scratchOwned);
                    for (int i = 0; i < slots.Count; i++)
                        if (CastsNativeShadow(slots[i].Role)) scratchCasters.Add(slots[i].Renderer);
                }
                cachedOwned.Clear(); cachedOwnedObjects.Clear(); cachedIsHead.Clear(); cachedIsCaster.Clear();
                foreach (var renderer in scratchOwned)
                {
                    var target = renderer.gameObject;
                    var role = parts.RendererPart(renderer);
                    bool head = role == LiveModelResourceRole.Head || role == LiveModelResourceRole.Hair;
                    bool isCaster = hasShadow && scratchCasters.Contains(renderer);
                    cachedOwned.Add(renderer); cachedOwnedObjects.Add(target); cachedIsHead.Add(head); cachedIsCaster.Add(isCaster);
                    if (hasLayer)
                    {
                        if (!originalLayers.ContainsKey(target)) originalLayers.Add(target, target.layer);
                        else if (appliedLayers.TryGetValue(target, out int applied) && target.layer != applied) originalLayers[target] = target.layer;
                        // No mirror policy is fabricated before its owner supplies it. The normal
                        // layer map applies; mirror render-session hooks opt into the native override.
                        int layer = ResolveLayer(head);
                        if (target.layer != layer) target.layer = layer;
                        appliedLayers[target] = layer;
                    }
                    if (isCaster)
                    {
                        if (!originalShadows.ContainsKey(renderer)) originalShadows.Add(renderer, renderer.shadowCastingMode);
                        else if (appliedShadows.TryGetValue(renderer, out var applied) && renderer.shadowCastingMode != applied)
                            originalShadows[renderer] = renderer.shadowCastingMode;
                        if (renderer.shadowCastingMode != shadow) renderer.shadowCastingMode = shadow;
                        appliedShadows[renderer] = shadow;
                    }
                }
                renderersDirty = false;
            }
            finally
            {
                scratchOwned.Clear(); scratchObjects.Clear(); scratchCasters.Clear();
                scratchRemovedLayers.Clear(); scratchRemovedShadows.Clear();
            }
        }
        void RestoreLayer(GameObject target)
        { if (target != null && appliedLayers.TryGetValue(target, out int applied) && target.layer == applied) target.layer = originalLayers[target]; }
        void RestoreShadow(Renderer target)
        { if (target != null && appliedShadows.TryGetValue(target, out var applied) && target.shadowCastingMode == applied) target.shadowCastingMode = originalShadows[target]; }
        void RequireAlive()
        { if (disposed || parts.IsDisposed) throw new ObjectDisposedException(nameof(LiveNativeModelRenderState)); }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; parts.RenderersChanged -= OnRenderersChanged;
            cachedOwned.Clear(); cachedOwnedObjects.Clear(); cachedIsHead.Clear(); cachedIsCaster.Clear();
            foreach (var target in originalLayers.Keys) RestoreLayer(target);
            foreach (var target in originalShadows.Keys) RestoreShadow(target);
            originalLayers.Clear(); appliedLayers.Clear(); originalShadows.Clear(); appliedShadows.Clear();
        }
    }
}
