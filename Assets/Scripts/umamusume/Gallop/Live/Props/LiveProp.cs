using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    // A live-stage prop instance (mic, fan, flag, ...). Port of Gallop.Live.Props
    // (decoded/Props/Props.cs) adapted to UmaViewer. Created by PropsManager and
    // driven per-frame from the LiveTimeline. Purely additive: it parents itself
    // under a character bone and never modifies the character rig/animator.
    public class LiveProp : MonoBehaviour
    {
        private const string ATTACH_NODE_PREFIX = "prop_attach_";

        private PropGroup _group;
        private bool _isToonProp;
        private bool _isInitialized;
        private bool _isVisible;
        private int _currentLayer;

        private UmaContainerCharacter _chara;
        private Renderer[] _renderers;
        private Material[][] _materials;                 // instanced, per renderer
        private readonly Dictionary<int, Transform> _transformDic = new Dictionary<int, Transform>();
        private readonly Dictionary<string, Transform> _attachNodeDic = new Dictionary<string, Transform>();

        // attach state
        private int _attachNowHash;
        private Transform _attachParent;

        // animation
        private Animation _animation;
        private string _currentAnimationName;

        // node adjustment (Props.SetScale / _adjustmentDataArray) — drives an internal
        // rig node (the taiko's `adjust` node) by a fixed+ranged LOCAL offset. The prop's
        // gross world placement comes from its parent; this only positions the mount node.
        private AdjustmentData[] _adjustmentDataArray;
        private bool _isEnabledAdjustmentDataArray;
        private bool _isInfluenceOfCharaHeight;
        private float _bodyScale = 1f;

        // Port of Props.AdjustmentData (decoded/Props/PropsSupport.cs).
        private struct AdjustmentData
        {
            public Transform Transform;     // the node to move (the taiko's `adjust` node)
            public Vector3 OffsetRange;     // max offset range
            public Vector3 TransformRate;   // per-axis rate (typically 1,1,1)
            public Vector3 TargetOffset;    // base offset
        }

        // The serialized Gallop.Live.Props component on the bundle prefab is a missing
        // script here, so its _adjustmentDataArray can't be read at runtime. These are
        // the verified values (UnityPy typetree of pfb_env_live_cmn_prop003 —
        // TaikoPlacement.md §1/§3), keyed by the rig node's GameObject name. Matched
        // nodes are driven by SetScale() exactly like the game.
        private static readonly AdjustmentNodeDef[] KnownAdjustmentNodes =
        {
            // The taiko's height-adjust target is the `adjust` node (AdjustmentData
            // PathID 40160834584164423 — TaikoPlacement.md §3), NOT taiko_node (an
            // earlier mistake). SetScale SETS adjust.localPosition = TargetOffset +
            // OffsetRange = (0,0.617,0), overriding its authored (0,-0.75,0). That
            // raises the drum (which rides +0.72 above adjust via taiko_node) to the
            // top of the stand, leaving the `base` mount at the prop origin (the deck)
            // and the drum at playing height — no manual lift/reorder needed.
            new AdjustmentNodeDef("adjust",
                offsetRange:  new Vector3(0f, 0.715f, 0f),
                transformRate: Vector3.one,
                targetOffset: new Vector3(0f, -0.098f, 0f)),
        };

        private readonly struct AdjustmentNodeDef
        {
            public readonly string Node;
            public readonly Vector3 OffsetRange;
            public readonly Vector3 TransformRate;
            public readonly Vector3 TargetOffset;
            public AdjustmentNodeDef(string node, Vector3 offsetRange, Vector3 transformRate, Vector3 targetOffset)
            { Node = node; OffsetRange = offsetRange; TransformRate = transformRate; TargetOffset = targetOffset; }
        }

        public PropGroup Group => _group;
        public bool IsVisible => _isVisible;
        public bool IsInitialized => _isInitialized;

        // Mirrors Props.Initialize: cache transforms/renderers/materials, collect the
        // prop's own attach nodes, then start hidden.
        public bool Initialize(UmaContainerCharacter chara, PropGroup group, bool isToonProp, bool isCommonProp = false)
        {
            _chara = chara;
            _group = group;
            _isToonProp = isToonProp;
            // isCommonProp is retained on the signature for caller clarity; the common/chara
            // distinction is not needed at runtime (attachment is decided by attachJointNames).

            _transformDic.Clear();
            _attachNodeDic.Clear();
            var transforms = GetComponentsInChildren<Transform>(true);
            foreach (var t in transforms)
            {
                int hash = Animator.StringToHash(t.gameObject.name);
                if (!_transformDic.ContainsKey(hash)) _transformDic[hash] = t;
                // a prop may carry its own attach nodes (e.g. prop_attach_00, Mic_Attach_00)
                if (!_attachNodeDic.ContainsKey(t.gameObject.name)) _attachNodeDic[t.gameObject.name] = t;
            }

            _currentLayer = gameObject.layer;
            _renderers = GetComponentsInChildren<Renderer>(true);
            if (_renderers == null || _renderers.Length == 0) { _isInitialized = false; return false; }
            _materials = new Material[_renderers.Length][];
            for (int i = 0; i < _renderers.Length; i++)
                _materials[i] = _renderers[i].materials; // instanced copies so each prop tints independently

            _animation = GetComponentInChildren<Animation>(true);

            // Props are purely visual in UmaViewer — strip the bundle's MeshColliders so
            // they don't render as green collider gizmos in the Scene view and add no
            // needless physics surfaces. (The taiko prefab ships colliders on its drum,
            // stand and legs.)
            foreach (var col in GetComponentsInChildren<Collider>(true))
                if (col != null) Destroy(col);

            // Build the adjustment-data array from the prop's rig nodes (Props.Initialize
            // sets _isEnabledAdjustmentDataArray when the serialized array is non-empty).
            BuildAdjustmentData();

            _isInitialized = true;
            SetVisible(false);
            // Mirror the game: apply the node adjustment once set up (PropsManager.SetScale).
            // For the taiko this raises the `adjust` node so the drum sits at the top of
            // the stand with the `base` mount at the prop origin (the deck) — the prop is
            // then placed entirely by the timeline attach offset, no extra correction.
            SetScale();
            return true;
        }

        // ----------------------------------------------------------------- //
        //  Visibility / layer
        // ----------------------------------------------------------------- //
        public void SetVisible(bool value)
        {
            _isVisible = value;
            if (_renderers == null) return;
            foreach (var r in _renderers)
                if (r != null) r.enabled = value;
        }

        public void SetLayer(int layer)
        {
            _currentLayer = layer;
            if (_renderers == null) return;
            foreach (var r in _renderers)
                if (r != null && r.gameObject != null) r.gameObject.layer = layer;
        }

        // ----------------------------------------------------------------- //
        //  Attach (mount the prop onto a character node)
        // ----------------------------------------------------------------- //
        // Attachment is decided by the prop's attachJointNames (NOT by isCharaProps):
        // a "common" prop like the taiko (pfb_env_live_cmn_prop003) still mounts to a
        // character node (Mic_Attach_00) and is positioned by the timeline's
        // propsAttachList offset (decoded/Props/PropsCreation.cs + son1083 §6c).

        // copyPositionJointName (a second joint the prop copies world position from) is
        // part of the game's Props.ChangeAttach but is unused by any 1083 prop (the taiko's
        // propsAttachList entry leaves it empty), so it is intentionally not implemented.
        public void ChangeAttach(string attachJointName, string copyPositionJointName,
            Vector3 offsetPosition, Quaternion offsetRotation, Vector3 offsetScale, bool isLinkAttachBone)
        {
            if (!_isInitialized || string.IsNullOrEmpty(attachJointName)) return;

            int hash = Animator.StringToHash(attachJointName);
            Transform target = ResolveAttachTarget(attachJointName);
            if (target == null) return;

            if (_attachNowHash != hash || transform.parent != target)
            {
                transform.SetParent(target, false);
                _attachParent = target;
                _attachNowHash = hash;
            }
            transform.localPosition = offsetPosition;
            transform.localRotation = offsetRotation;
            // Port of Props.SetAttachData step 4 (Props.cs:450-455): keep the prop at its
            // authored WORLD scale by cancelling the attach joint's accumulated scale
            // (localScale = 1/parent.lossyScale) unless the prop scales with chara height,
            // then compose the timeline's offset scale on top. For the taiko this is a
            // no-op (Mic_Attach is at the chara root, lossyScale 1, offsetScale 1).
            Vector3 eff = (offsetScale == Vector3.zero) ? Vector3.one : offsetScale;
            transform.localScale = Vector3.Scale(AttachBaseScale(), eff);
        }

        // Initial attach using the prop's configured joint names (from PropsDataGroup).
        public void StartAttach(string[] attachJointNames)
        {
            if (!_isInitialized || attachJointNames == null) return;
            foreach (var name in attachJointNames)
            {
                var t = ResolveAttachTarget(name);
                if (t != null)
                {
                    transform.SetParent(t, false);
                    transform.localPosition = Vector3.zero;
                    transform.localRotation = Quaternion.identity;
                    // Props.SetAttachData step 4: keep authored world scale (1/parent.lossyScale).
                    transform.localScale = AttachBaseScale();
                    _attachParent = t;
                    _attachNowHash = Animator.StringToHash(name);
                    return;
                }
            }
        }

        // The local scale that cancels the attach parent's accumulated world scale so the
        // prop renders at its authored size (Props.SetAttachData, when !influence-of-height).
        // Returns identity when the prop scales with chara height or has no parent.
        private Vector3 AttachBaseScale()
        {
            var p = transform.parent;
            if (_isInfluenceOfCharaHeight || p == null) return Vector3.one;
            Vector3 ls = p.lossyScale;
            return new Vector3(SafeInverse(ls.x), SafeInverse(ls.y), SafeInverse(ls.z));
        }

        private static float SafeInverse(float v) => Mathf.Approximately(v, 0f) ? 1f : 1f / v;

        private Transform ResolveAttachTarget(string jointName)
        {
            if (string.IsNullOrEmpty(jointName)) return null;
            // 1) a real bone on the character (e.g. Hand_Attach_R/L)
            if (_chara != null)
            {
                var bone = _chara.FindBoneByName(jointName);
                if (bone != null) return bone;
            }
            // 2) the prop's own attach node, or a previously-synthesized one
            if (_attachNodeDic.TryGetValue(jointName, out var node) && node != null)
                return node;
            // 3) Synthesize a missing character attach node. The game's chara model has
            //    Mic_Attach_00 at the root (origin); UmaViewer's model lacks it, so create
            //    it under the character root at identity. The container root stays at
            //    world origin (the formation drives the Position bone, not the root), so
            //    the prop sits stable and the propsAttachList offset (y=+5.7) lifts it to
            //    the performer's platform — matching the game (son1083 §6c).
            if (_chara != null && jointName.StartsWith("Mic_Attach", System.StringComparison.Ordinal))
            {
                var created = new GameObject(jointName).transform;
                created.SetParent(_chara.transform, false);
                created.localPosition = Vector3.zero;
                created.localRotation = Quaternion.identity;
                created.localScale = Vector3.one;
                _attachNodeDic[jointName] = created;
                return created;
            }
            return null;
        }

        // ----------------------------------------------------------------- //
        //  Node adjustment (Props.SetScale / _adjustmentDataArray)
        // ----------------------------------------------------------------- //
        // Resolve which rig nodes this prop carries an adjustment for. Prefer the REAL
        // serialized data read straight off the prop bundle's Gallop.Live.Props component
        // (zero hardcoded values — node Transform, range and offset all come from the
        // bundle). Fall back to the verified KnownAdjustmentNodes table only if that
        // component didn't bind / is empty (typetree drift, or a prop with no Props).
        private void BuildAdjustmentData()
        {
            _adjustmentDataArray = null;
            _isEnabledAdjustmentDataArray = false;

            // 1) Preferred: the bundle's own Gallop.Live.Props (declared in UmaViewer as a
            //    data shim so Unity binds the prefab's previously-missing script). Its
            //    AdjustmentData.Transform PPtrs already point at the live rig nodes.
            var bound = GetComponentInChildren<Props>(true);
            if (bound != null && bound.AdjustmentDataArray != null && bound.AdjustmentDataArray.Length > 0)
            {
                _isInfluenceOfCharaHeight = bound.IsInfluenceOfCharaHeight;
                List<AdjustmentData> fromBundle = null;
                foreach (var a in bound.AdjustmentDataArray)
                {
                    if (a == null || a.Transform == null) continue;
                    (fromBundle ??= new List<AdjustmentData>()).Add(new AdjustmentData
                    {
                        Transform = a.Transform,
                        OffsetRange = a.OffsetRange,
                        TransformRate = a.TransformRate,
                        TargetOffset = a.TargetOffset,
                    });
                }
                if (fromBundle != null && fromBundle.Count > 0)
                {
                    _adjustmentDataArray = fromBundle.ToArray();
                    _isEnabledAdjustmentDataArray = true;
                    if (UmaViewerBuilder.VerboseStageLog)
                        Debug.Log($"[Props] {name}: AdjustmentData from bound Gallop.Live.Props ({fromBundle.Count} node(s); e.g. '{fromBundle[0].Transform.name}' offset={fromBundle[0].TargetOffset} range={fromBundle[0].OffsetRange})");
                    return;
                }
            }

            // 2) Fallback: the verified values keyed by rig-node name (Props.cs / KnownAdjustmentNodes).
            List<AdjustmentData> list = null;
            foreach (var def in KnownAdjustmentNodes)
            {
                if (_attachNodeDic.TryGetValue(def.Node, out var node) && node != null)
                {
                    (list ??= new List<AdjustmentData>()).Add(new AdjustmentData
                    {
                        Transform = node,
                        OffsetRange = def.OffsetRange,
                        TransformRate = def.TransformRate,
                        TargetOffset = def.TargetOffset,
                    });
                }
            }
            if (list != null && list.Count > 0)
            {
                _adjustmentDataArray = list.ToArray();
                _isEnabledAdjustmentDataArray = true;
                if (UmaViewerBuilder.VerboseStageLog)
                    Debug.LogWarning($"[Props] {name}: Gallop.Live.Props not bound — used hardcoded KnownAdjustmentNodes fallback ({list.Count} node(s))");
            }
        }

        // Port of Props.SetScale (decoded/Props/Props.cs RVA 0x7F7803C; TaikoPlacement.md
        // §3). SETS each adjustment node's localPosition = TargetOffset +
        // OffsetRange*TransformRate (local space), optionally dividing out the chara body
        // scale. For the taiko this drives the `adjust` node, which raises the drum to the
        // top of the stand — the prop's gross world placement then comes entirely from the
        // timeline attach offset on its parent.
        public void SetScale()
        {
            if (!_isInitialized || !_isEnabledAdjustmentDataArray || _adjustmentDataArray == null) return;
            foreach (var adj in _adjustmentDataArray)
            {
                if (adj.Transform == null) continue;
                Vector3 offset = adj.TargetOffset + Vector3.Scale(adj.OffsetRange, adj.TransformRate);
                if (_isInfluenceOfCharaHeight) offset /= Mathf.Max(_bodyScale, 0.0001f);
                adj.Transform.localPosition = offset;
            }
        }

        // ----------------------------------------------------------------- //
        //  Per-frame render state + material driving
        // ----------------------------------------------------------------- //
        public void ChangeRenderState(bool renderEnable, bool isVisibleAttachedCharaLinked,
            bool autoSwitchLayerOnMirrorRendering, bool isCastShadow, in PropMaterialValueSet v, float deltaTime)
        {
            if (!_isInitialized) return;

            if (isVisibleAttachedCharaLinked && _chara != null)
                renderEnable = _chara.LiveVisible;

            if (renderEnable != _isVisible) SetVisible(renderEnable);

            if (_renderers != null)
            {
                var mode = isCastShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
                foreach (var r in _renderers)
                    if (r != null) r.shadowCastingMode = mode;
            }

            if (!_isVisible) return;

            SetColor(v.Color);
            SetToonValue(v.ToonDarkColor, v.ToonBrightColor);
            if (v.IsUpdateToonOutline) SetToonOutlineValue(v.OutlineWidth, v.OutlineColor);
            SetEmissiveColor(v.EmissiveColor);
            if (v.UseDirectionalLight) SetGlobalLightRotation(true, v.DirectionalLightRotation);
        }

        private void SetColor(Color color)
        {
            if (_materials == null) return;
            int id = (_group == PropGroup.Toon) ? PropShaderProps.CharaColor : PropShaderProps.AmbientColor;
            SetMaterialColor(id, color);
        }

        private void SetToonValue(Color dark, Color bright)
        {
            SetMaterialColor(PropShaderProps.ToonDarkColor, dark);
            SetMaterialColor(PropShaderProps.ToonBrightColor, bright);
        }

        private void SetToonOutlineValue(float width, Color color)
        {
            SetMaterialFloat(PropShaderProps.OutlineWidth, width);
            SetMaterialColor(PropShaderProps.OutlineColor, color);
        }

        private void SetEmissiveColor(Color color) => SetMaterialColor(PropShaderProps.EmissiveColor, color);

        private void SetGlobalLightRotation(bool useDirectional, Quaternion rotation)
        {
            if (_materials == null) return;
            Vector3 dir = -(rotation * Vector3.forward).normalized;
            SetMaterialFloat(PropShaderProps.UseOriginalDirectionalLight, useDirectional ? 1f : 0f);
            SetMaterialVector(PropShaderProps.OriginalDirectionalLightDir, dir);
        }

        private void SetMaterialColor(int id, Color c)
        {
            if (_materials == null) return;
            foreach (var mats in _materials)
                if (mats != null)
                    foreach (var m in mats)
                        if (m != null && m.HasProperty(id)) m.SetColor(id, c);
        }

        private void SetMaterialFloat(int id, float f)
        {
            if (_materials == null) return;
            foreach (var mats in _materials)
                if (mats != null)
                    foreach (var m in mats)
                        if (m != null && m.HasProperty(id)) m.SetFloat(id, f);
        }

        private void SetMaterialVector(int id, Vector3 v)
        {
            if (_materials == null) return;
            foreach (var mats in _materials)
                if (mats != null)
                    foreach (var m in mats)
                        if (m != null && m.HasProperty(id)) m.SetVector(id, v);
        }

        // ----------------------------------------------------------------- //
        //  Animation (Phase 4)
        // ----------------------------------------------------------------- //
        public void UpdateAnimation(AnimationClip clip, string clipName, float time)
        {
            // Filled in Phase 4 (AnimationClip scrubbing).
        }

        public void StopAnimation(int clipFrame, bool isApplyReserveWarming)
        {
            // Filled in Phase 4.
        }

        public void AlterLateUpdate()
        {
            // Props are positioned by their attach node + the timeline propsAttachList
            // offset (driven via ChangeAttach), so nothing to do here per frame.
            // Phase 4: CySpring simulate/apply hook.
        }
    }
}
