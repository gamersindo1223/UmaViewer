using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace AnimateToUnity
{
    /// <summary>Native 2D Flash subset: atlas planes, stencil-alpha masks, text, nested labels and explicit-time effects.</summary>
    public sealed class AnManualPlayer : IDisposable
    {
        sealed class Motion
        {
            public AnMotionParameter Parameter;
            public AnMotionClock Clock;
            public readonly List<Node> Nodes = new List<Node>();
            public readonly Dictionary<AnObjectControlInfoParameter, AnMotionClock> Controls = new Dictionary<AnObjectControlInfoParameter, AnMotionClock>();
        }
        sealed class Node
        {
            public AnObjectParameterBase Parameter;
            public string Path;
            public int Blend, Stencil, StencilCompare, SortOffset;
            public Motion Child;
            public AnBannerPlane Plane;
            public AnBannerText Text;
        }
        readonly Camera camera;
        readonly Action<string> warn;
        readonly AnRootParameter parameter;
        readonly Dictionary<string, AnMotionParameter> motions;
        readonly Dictionary<string, (AnMeshInfoParameter mesh, AnMeshInfoParameterGroup group)> atlas = new Dictionary<string, (AnMeshInfoParameter, AnMeshInfoParameterGroup)>(StringComparer.Ordinal);
        readonly List<Node> draws = new List<Node>();
        readonly List<AnBannerEffect> effects = new List<AnBannerEffect>();
        readonly Motion rootMotion;
        readonly bool writeAlpha;
        readonly string sortingLayer;
        AnNativeUiLayout.Result? parentLayout;
        bool disposed;
        int nodeCount;
        bool actionsBound;
        public GameObject Root { get; }
        public float ElapsedSeconds { get; private set; }
        public AnMotionSample RootSample { get; private set; }
        public int PlaneCount => draws.Count(n => n.Plane != null);
        public float FrameRate => parameter._baseFrameRate;
        public string SortingLayerName => sortingLayer;
        public int SortingOffset => parameter._sortOffset;
        public Vector2 ReferenceSize => parameter._screenReferenceSize.x > 0 && parameter._screenReferenceSize.y > 0
            ? parameter._screenReferenceSize : parameter._baseScreenSize;

        public AnManualPlayer(AnRoot source, Camera camera, Font font, AnNativeFontSettings fontSettings, Action<string> warn, string startLabel = "in")
        {
            if (source == null || source._parameter == null || source._meshParameterGroup == null)
                throw new InvalidDataException("Native AnRoot schema missing. Original AnimateToUnity carriers must load from assembly Plugins.");
            this.camera = camera != null ? camera : throw new ArgumentNullException(nameof(camera));
            this.warn = warn; parameter = source._parameter; writeAlpha = source._isWriteAlphaChannel;
            if (source._isWriteAlphaChannel || parameter._screenCastType != 1 || !parameter._fitScreen || parameter._baseScreenSize.x <= 0
                || parameter._baseScreenSize.y <= 0 || parameter._scaleOffset != 0 || parameter._drawTextLater
                || parameter._stencilRefOffset != 0 || parameter._stencilCompareFunc != 0 || parameter._depthOffset != 0)
                throw new NotSupportedException("Flash player requires the native fit-screen 2D root subset without root overrides.");
            var motionList = parameter._motionParameterGroup?._motionParameterList;
            if (motionList == null || motionList.Count == 0) throw new InvalidDataException("Native motion table missing.");
            motions = new Dictionary<string, AnMotionParameter>(StringComparer.Ordinal);
            foreach (var motion in motionList)
            {
                if (motion == null || string.IsNullOrEmpty(motion._id) || motions.ContainsKey(motion._id))
                    throw new InvalidDataException("Missing/duplicate native motion ID.");
                motions.Add(motion._id, motion);
            }
            ReadAtlas(source._meshParameterGroup);
            Root = new GameObject("Native gacha banner"); Root.SetActive(false); Root.transform.SetParent(camera.transform, false);
            try
            {
                int layer = LayerMask.NameToLayer(parameter._layerName);
                if (layer < 0) throw new InvalidDataException("Authored UI layer not configured: " + parameter._layerName);
                Root.layer = layer;
                if ((camera.cullingMask & (1 << layer)) == 0)
                    throw new InvalidOperationException("Output camera excludes the authored banner layer " + parameter._layerName);
                sortingLayer = ResolveSortingLayer(parameter._sortLayerName);
                rootMotion = Build(parameter._rootMotionID, "MOT_root", 0, 0, -1, 0, new HashSet<string>(StringComparer.Ordinal));
                rootMotion.Clock = new AnMotionClock(rootMotion.Parameter, parameter._baseFrameRate, startLabel);
                var shader = Resources.Load<Shader>("AnBanner");
                if (shader == null || !shader.isSupported) throw new InvalidOperationException("Native banner shader unavailable.");
                // AnRoot._CreateTextMeshTable 0x1ECB190 derives slot width from the generated text effects.
                // Outline children require three slots; shadow-only needs two; plain text/planes need one.
                int sortInterval = draws.Any(n => n.Parameter is AnTextParameter t && (t._textMeshType == 2 || t._textMeshType == 3)) ? 3
                    : draws.Any(n => n.Parameter is AnTextParameter t && t._textMeshType == 1) ? 2 : 1;
                for (int i = 0; i < draws.Count; i++)
                {
                    Node node = draws[i];
                    // 0x1EC6620 orders objectIndex; 0x1FB23A0 reverses depth-first draw count.
                    int order = (draws.Count - i - 1) * sortInterval + parameter._sortOffset + node.SortOffset;
                    string sort = string.IsNullOrEmpty(node.Parameter._sortLayerName) ? sortingLayer : ResolveSortingLayer(node.Parameter._sortLayerName);
                    if (node.Parameter is AnPlaneParameter plane)
                        node.Plane = new AnBannerPlane(Root.transform, plane, atlas, shader, sort, order, node.Blend, layer, writeAlpha, node.Stencil, node.StencilCompare);
                    else if (node.Parameter is AnTextParameter text)
                    {
                        if (node.Stencil != 0 || node.StencilCompare != -1)
                            throw new NotSupportedException("Masked native TextMeshes are outside this Flash subset.");
                        if (font != null && fontSettings != null)
                            node.Text = new AnBannerText(Root.transform, text, font, fontSettings, shader, sort, order, layer, writeAlpha);
                        else warn?.Invoke("Native title suppressed: native font/settings unavailable; no substitute font used.");
                    }
                }
            }
            catch { Dispose(); throw; }
        }
        string ResolveSortingLayer(string authored)
        {
            if (SortingLayer.layers.Any(layer => layer.name == authored)) return authored;
            // Preserve ordering within the banner without mutating the owner's project sorting layers.
            string fallback = SortingLayer.IDToName(0);
            warn?.Invoke("Authored banner sorting layer '" + authored + "' is unavailable; mapped to '" + fallback
                + "'. Cross-layer composition is unverified.");
            return fallback;
        }
        void ReadAtlas(AnMeshParameterGroup group)
        {
            foreach (var mesh in group._meshParameterList ?? new List<AnMeshParameter>())
            {
                if (mesh == null) throw new InvalidDataException("Native mesh carrier failed to deserialize.");
                if ((mesh._customMeshInfoParameterList?.Count ?? 0) != 0)
                    throw new NotSupportedException("Custom meshes outside native banner subset.");
                foreach (var texture in mesh._meshParameterGroupList ?? new List<AnMeshInfoParameterGroup>())
                    foreach (var item in texture._meshInfoParameterList ?? new List<AnMeshInfoParameter>())
                    {
                        if (atlas.ContainsKey(item._textureName)) throw new InvalidDataException("Ambiguous atlas name: " + item._textureName);
                        atlas.Add(item._textureName, (item, texture));
                    }
            }
        }
        Motion Build(string id, string path, int blend, int stencil, int stencilCompare, int sortOffset, HashSet<string> stack)
        {
            if (!motions.TryGetValue(id, out var definition)) throw new InvalidDataException("Unknown child motion: " + id);
            if (stack.Count >= 64 || !stack.Add(id)) throw new InvalidDataException("Cyclic/too-deep native motion tree: " + id);
            var motion = new Motion { Parameter = definition, Clock = new AnMotionClock(definition, parameter._baseFrameRate) };
            var objects = new List<AnObjectParameterBase>();
            if (definition._objectParamList != null) objects.AddRange(definition._objectParamList);
            if (definition._planeParamList != null) objects.AddRange(definition._planeParamList);
            if (definition._textParamList != null) objects.AddRange(definition._textParamList);
            objects.Sort((a, b) => a._objectIndex.CompareTo(b._objectIndex));
            foreach (var p in objects)
            {
                if (++nodeCount > 4096) throw new InvalidDataException("Native banner exceeds bounded object capacity.");
                Validate(p);
                // _CheckParentMotion 0x1FB3940: a nonzero parent overrides the child's
                // blend/sort/stencil; these are inherited overrides, not additive offsets.
                // Independent nested stencil domains need AnGlobalData's interval allocation;
                // the decoded comment authors its single domain in the root motion only.
                if (p._stencilRef != 0 && path != "MOT_root")
                    throw new NotSupportedException("Independent nested stencil domains need native interval allocation: " + p._objectName);
                var node = new Node
                {
                    Parameter = p, Path = path + "/" + p._objectName,
                    Blend = blend != 0 ? blend : p._blendModeType,
                    Stencil = stencil != 0 ? stencil : p._stencilRef,
                    StencilCompare = stencilCompare != -1 ? stencilCompare : p._stencilCompareFunc,
                    SortOffset = sortOffset != 0 ? sortOffset : p._sortOffset
                };
                motion.Nodes.Add(node);
                if (p is AnObjectParameter child)
                {
                    if (!string.IsNullOrEmpty(child._childMotionID)) node.Child = Build(child._childMotionID, node.Path, node.Blend, node.Stencil, node.StencilCompare, node.SortOffset, stack);
                }
                else draws.Add(node);
            }
            stack.Remove(id);
            return motion;
        }
        static void Validate(AnObjectParameterBase p)
        {
            if (p == null || p._objectType < 1 || (p._objectType > 3 && !(p is AnPlaneParameter && p._objectType == 7)) || p._blendModeType < 0 || p._blendModeType > 1
                || p._placeAnchorType != 0 || p._placeAnchorAttachType != 0 || p._placeAnchorScaleType != 0
                || p._timeModeType != 0 || p._stencilRef < 0 || p._stencilRef > byte.MaxValue
                || p._stencilCompareFunc < -1 || p._stencilCompareFunc > 8
                || p._objectType == 7 && p._stencilRef == 0
                || p._blurQuality != 0 || p._blurValue != Vector2.zero || (p._blurKeyParamList?.Count ?? 0) != 0
                || (p._flagKeyList?.Count ?? 0) != 0 || p._depthOffset != 0
                || p is AnObjectParameter child && child._motionResetModeType != 0)
                throw new NotSupportedException("Unsupported native banner object feature: " + p?._objectName);
        }

        /// <summary>Replace only matching atlas slots, retaining authored geometry (native SetTexture keepSize=true).</summary>
        public int BindTexture(string placeholder, Texture texture)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            if (string.IsNullOrEmpty(placeholder)) throw new ArgumentException("An authored placeholder is required.", nameof(placeholder));
            int count = 0;
            foreach (var node in draws) if (node.Plane?.SetTexture(placeholder, texture) == true) count++;
            return count;
        }
        public void SetNameTexture(Texture texture) => BindTexture("dum_charaname00", texture);

        /// <summary>Start a new presentation. Unlike PlayLabel, this deliberately discards prior label commands.</summary>
        public void Reset(string startLabel = "in")
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            rootMotion.Clock = new AnMotionClock(rootMotion.Parameter, parameter._baseFrameRate, startLabel);
            ElapsedSeconds = 0; RootSample = rootMotion.Clock.Sample(0); Hide();
        }

        /// <summary>Switch just the root label on the existing presentation clock. Child clocks survive visible jumps.</summary>
        public void PlayLabel(string label, float elapsedSeconds)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            rootMotion.Clock = rootMotion.Clock.WithLabel(label, elapsedSeconds);
            SetTime(elapsedSeconds);
        }

        public AnLabelParameter GetRootLabel(string label)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            return rootMotion.Parameter._labelParamList.FirstOrDefault(p => p._name == label)
                ?? throw new InvalidDataException("Native root label missing: " + label);
        }

        /// <summary>Visibility of an authored root locator, not an invented animation trigger time.</summary>
        public bool TryFirstRootVisibleTime(string objectName, string startLabel, out double elapsed)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            var nodes = rootMotion.Nodes.Where(n => n.Parameter._objectName == objectName).ToArray();
            if (nodes.Length != 1) throw new InvalidDataException("Missing/ambiguous native root object: " + objectName);
            return new AnMotionClock(rootMotion.Parameter, parameter._baseFrameRate, startLabel)
                .TryFirstVisibleTime(nodes[0].Parameter._timeRange, out elapsed);
        }
        public void SetTitle(string title)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            foreach (var node in draws)
                if (node.Parameter._objectName == "txt_chara_costume00") node.Text?.SetText(title);
        }
        public void BindActions(Gallop.FlashActionPlayer actions, Func<string, GameObject> loadPrefab)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            if (actionsBound) throw new InvalidOperationException("Banner actions are already bound.");
            if (actions == null) throw new InvalidDataException("Native FlashActionPlayer carrier missing.");
            actionsBound = true;
            foreach (var action in actions._actionParameterList ?? new List<Gallop.FlashActionPlayer.ActionParameter>())
            {
                if (action == null || action.InstantiatePrefab == null && string.IsNullOrEmpty(action.InstantiatePrefabPath)) continue;
                if (action.MotionObjectName != "MOT_root" || action.ActionType != 0)
                { warn?.Invoke("Unsupported non-root/non-start banner action: " + action.MotionLabel); continue; }
                if (!rootMotion.Clock.TryFirstLabelTime(action.MotionLabel, out double trigger)) continue;
                GameObject prefab = action.InstantiatePrefab != null ? action.InstantiatePrefab : loadPrefab(action.InstantiatePrefabPath);
                effects.Add(new AnBannerEffect(prefab, action, Root.transform, sortingLayer,
                    parameter._sortOffset, trigger, Root.layer, warn));
            }
        }
        public void SetParentLayout(AnNativeUiLayout.Result layout)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            // FlashPlayer.Create/Init 0x4567E20/0x4568A40 preserves the selected UI parent.
            // _RevertTransform 0x1ECC860: ExpandBaseCanvas has local scale one when
            // base and reference sizes agree. Other overrides need their own native path.
            if (ReferenceSize != parameter._baseScreenSize)
                throw new NotSupportedException("Native parent layout requires matching Flash base/reference sizes.");
            parentLayout = layout;
        }
        public void SetTime(float elapsedSeconds)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnManualPlayer));
            if (float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds) || elapsedSeconds < 0)
                throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
            ElapsedSeconds = elapsedSeconds;
            // AnRoot._UpdateScreenSize 0x1ECD110, screenCastType=1 (fit).
            // The camera-space plane distance is only a projection conversion, never a content/layout offset.
            float distance = camera.orthographic && camera.nearClipPlane < 0 ? 0 : camera.nearClipPlane * 2f;
            float height = camera.orthographic ? camera.orthographicSize * 2f
                : 2f * distance * Mathf.Tan(camera.fieldOfView * .5f * Mathf.Deg2Rad);
            if (parentLayout.HasValue)
            {
                parentLayout.Value.Apply(Root.transform, new Vector2(height * camera.aspect, height), distance);
                Root.transform.localScale *= parameter._scaleValue;
            }
            else
            {
                Vector2 reference = ReferenceSize;
                float scale = Math.Min(height / reference.y, height * camera.aspect / reference.x) * parameter._scaleValue;
                Root.transform.localPosition = new Vector3(0, 0, distance);
                Root.transform.localRotation = Quaternion.identity; Root.transform.localScale = Vector3.one * scale;
            }
            Root.SetActive(true);
            RootSample = rootMotion.Clock.Sample(elapsedSeconds);
            Evaluate(rootMotion, rootMotion.Clock, elapsedSeconds, Matrix4x4.identity, Color.white, Color.clear, true);
            foreach (var effect in effects) effect.SetTime(elapsedSeconds);
        }
        void Evaluate(Motion motion, AnMotionClock clock, double elapsed, Matrix4x4 matrix, Color color, Color offset, bool visible)
        {
            var sample = clock.Sample(elapsed);
            foreach (var node in motion.Nodes)
            {
                var p = node.Parameter;
                bool active = visible && AnTimeline.Visible(p._timeRange, sample.ObjectTime);
                Matrix4x4 childMatrix = matrix * AnTimeline.Transform(p, sample.KeyTime, p is AnPlaneParameter);
                AnTimeline.ComposeColor(color, offset, AnTimeline.Sample(p._colorKeyParamList, sample.KeyTime, p._color),
                    AnTimeline.Sample(p._colorOffsetKeyParamList, sample.KeyTime, p._colorOffset), out var childColor, out var childOffset);
                if (node.Plane != null) node.Plane.Evaluate(childMatrix, sample.KeyTime, childColor, childOffset, active);
                if (node.Text != null) node.Text.Evaluate(childMatrix, childColor, childOffset, active);
                if (node.Child != null)
                {
                    var child = (AnObjectParameter)p;
                    if (active && clock.TryChildTime(child, elapsed, out double childElapsed, out var control))
                    {
                        AnMotionClock childClock = node.Child.Clock;
                        if (control != null)
                        {
                            if (!node.Child.Controls.TryGetValue(control, out childClock))
                            {
                                string label = control._targetLabel;
                                float initial = 0;
                                if (string.IsNullOrEmpty(label))
                                {
                                    var target = node.Child.Parameter._labelParamList.FirstOrDefault(l =>
                                        l._timeRange.x <= control._targetTime && control._targetTime < l._timeRange.y)
                                        ?? node.Child.Parameter._labelParamList[0];
                                    label = target._name; initial = Math.Max(0, control._targetTime - target._timeRange.x);
                                }
                                childClock = new AnMotionClock(node.Child.Parameter, parameter._baseFrameRate, label, initial);
                                node.Child.Controls.Add(control, childClock);
                            }
                        }
                        Evaluate(node.Child, childClock, childElapsed, childMatrix, childColor, childOffset, true);
                    }
                    else Hide(node.Child);
                }
            }
        }
        static void Hide(Motion motion)
        {
            foreach (var node in motion.Nodes)
            {
                node.Plane?.Evaluate(Matrix4x4.identity, 0, Color.white, Color.clear, false);
                node.Text?.Evaluate(Matrix4x4.identity, Color.white, Color.clear, false);
                if (node.Child != null) Hide(node.Child);
            }
        }
        public void Hide() { if (Root != null) Root.SetActive(false); }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; Hide();
            foreach (var effect in effects) effect.Dispose();
            foreach (var node in draws) { node.Plane?.Dispose(); node.Text?.Dispose(); }
            effects.Clear(); draws.Clear(); AnBannerText.Destroy(Root);
        }

    }
}
