using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    public enum NativeSpringUpdateMode { ModeNormal = 0, Mode60FPS = 1, SkipFrame = 2, SkipFramePostAlways = 3 }

    /// <summary>A stable outgoing native node. Rest edits never clear its working/history.</summary>
    public sealed class NativeSpringNode : ISpringRestPoseNode
    {
        private readonly NativeSpringChain _chain;
        internal NativeSpringChain Chain => _chain;
        internal readonly int Index;
        internal readonly CySpringParamDataElement RootData;
        internal readonly CySpringParamDataChildElement ChildData;
        internal readonly List<string> CollisionNames;
        internal int[] ResolvedCharacterCollisions = Array.Empty<int>();
        internal float BaseLength;
        internal int ParentNodeIndex = -1;
        internal Vector3 ChildLocalPosition;
        internal bool Exists = true;
        internal Quaternion LastPublishedRotation;
        internal bool HasPublished;
        public Transform Transform { get; }
        public Vector3 RestLocalPosition { get; set; }
        public Quaternion RestLocalRotation { get; set; }
        public Vector3 RestLocalScale { get; set; }
        public bool ShouldReflectCalcResult { get; set; } = true;
        public bool ResetLinkShouldReflectCalcResult { get; set; }
        public bool NeedSimulateEndBone { get; internal set; }
        public bool? EnvironmentCollisionOverride { get; set; }
        public bool WindEnabled { get; set; } = true;
        public float GravityScale { get; set; } = 1f;
        public float AdditionalGravity { get; set; }
        public NativeSpringWorking Working => _chain.Working[Index];
        public float DynamicsRatio { get => _chain.Working[Index].DynamicRatio; set => _chain.Working[Index].DynamicRatio = value; }
        public bool CheckCharaCollision { get => _chain.Working[Index].CheckCharaCollision; set => _chain.Working[Index].CheckCharaCollision = value; }
        public bool NeedEnvironmentCollision => EnvironmentCollisionOverride ?? (ChildData != null ? ChildData._needEnvCollision : RootData._needEnvCollision);
        internal float AuthoredRadius => ChildData != null ? ChildData._collisionRadius : RootData._collisionRadius;
        internal float AuthoredGravity => ChildData != null ? ChildData._gravity : RootData._gravity;

        internal NativeSpringNode(NativeSpringChain chain, int index, Transform transform,
            CySpringParamDataElement root, CySpringParamDataChildElement child)
        {
            _chain = chain; Index = index; Transform = transform; RootData = root; ChildData = child;
            RestLocalPosition = transform.localPosition; RestLocalRotation = transform.localRotation; RestLocalScale = transform.localScale;
            LastPublishedRotation = transform.rotation;
            CollisionNames = child != null ? child._collisionNameList : root._collisionNameList;
        }

        internal void ReadParameters(float legacyScale, bool additive)
        {
            ref NativeSpringWorking w = ref _chain.Working[Index];
            w.InitLocalRotation = RestLocalRotation;
            w.StiffnessForce = ChildData != null ? ChildData._stiffnessForce : RootData._stiffnessForce;
            w.DragForce = ChildData != null ? ChildData._dragForce : RootData._dragForce;
            w.Gravity = AuthoredGravity * GravityScale + AdditionalGravity;
            w.CollisionRadius = AuthoredRadius != 0f ? AuthoredRadius / legacyScale * Transform.lossyScale.y : 0f;
            w.VerticalWindRateSlow = WindEnabled ? (ChildData != null ? ChildData._verticalWindRateSlow : RootData._verticalWindRateSlow) : 0f;
            w.VerticalWindRateFast = WindEnabled ? (ChildData != null ? ChildData._verticalWindRateFast : RootData._verticalWindRateFast) : 0f;
            w.HorizontalWindRateSlow = WindEnabled ? (ChildData != null ? ChildData._horizontalWindRateSlow : RootData._horizontalWindRateSlow) : 0f;
            w.HorizontalWindRateFast = WindEnabled ? (ChildData != null ? ChildData._horizontalWindRateFast : RootData._horizontalWindRateFast) : 0f;
            w.IsLimit = ChildData != null ? ChildData._isLimit : RootData._isLimit;
            w.LimitRotationMin = ChildData != null ? ChildData._limitAngleMin : RootData._limitAngleMin;
            w.LimitRotationMax = ChildData != null ? ChildData._limitAngleMax : RootData._limitAngleMax;
            w.MoveSpringApplyRate = ChildData != null ? ChildData.MoveSpringApplyRate : RootData.MoveSpringApplyRate;
            w.IsAddSpring = additive ? 1 : 0;
            w.IsSkip = !Exists;
        }
    }

    public sealed class NativeSpringChain
    {
        private readonly NativeSpringRuntime _runtime;
        public CySpringParamDataElement Parameters { get; }
        public NativeSpringNode[] Nodes { get; internal set; }
        public NativeSpringWorking[] Working { get; internal set; }
        internal Transform CachedRoot;
        internal GameObject CachedRootGo;
        internal Transform CachedRootParent;
        internal bool HasCachedRootParent;
        public Transform Root => CachedRoot;
        public int SimulationCount { get; internal set; }
        public float WindPhase { get; }
        private SkirtController _skirtOwner;
        private bool _hasSkirtOwner;
        public SkirtController SkirtOwner
        {
            get => _skirtOwner;
            internal set { _skirtOwner = value; _hasSkirtOwner = !ReferenceEquals(value, null); }
        }
        public int SkirtIndex { get; internal set; } = -1;
        public bool CanSimulate => _runtime.PhysicsEnabled && !_runtime.IsDisposed && CachedRootGo != null && CachedRootGo.activeInHierarchy &&
            (!_hasSkirtOwner || _skirtOwner == null || !_skirtOwner.isActiveAndEnabled || !_skirtOwner.IsInitialized || _skirtOwner.PhysicsEnabled);
        public bool IsPrepared { get; internal set; }
        public bool IsSkippedFrame => _runtime.IsSkippedFrame;
        public bool HasPendingPose { get; internal set; }
        private bool _hasSkirtConstraint;
        private Vector3 _skirtNormal, _skirtPoint;
        public bool SuppressionRequested { get; set; }
        public float SuppressionCheckLength { get; set; } = 0.35f; // teleport/cut rebase threshold (meters/frame)
        internal NativeSpringChain(NativeSpringRuntime runtime, CySpringParamDataElement data, int ordinal, int count)
        { _runtime = runtime; Parameters = data; WindPhase = CharacterSpringWindInput.RootPhase(ordinal, count); }

        public void SetSkirtConstraint(Vector3 normal, Vector3 point)
        {
            _hasSkirtConstraint = true;
            _skirtNormal = normal; _skirtPoint = point;
        }

        public void ClearSkirtConstraint()
        {
            _hasSkirtConstraint = false;
            for (int i = 0; i < Working.Length; ++i) Working[i].IsCheckSkirtKnee = false;
        }
        internal void ApplySkirtConstraint()
        {
            for (int i = 0; i < Working.Length; ++i)
            {
                Working[i].IsCheckSkirtKnee = _hasSkirtConstraint;
                if (!_hasSkirtConstraint) continue;
                Working[i].SkirtKneeNormal = _skirtNormal;
                Working[i].SkirtNormalPos = _skirtPoint - _runtime.CharacterOrigin;
            }
        }

        public void PublishPose() { _runtime.PublishChain(this); }
    }

    /// <summary>
    /// Bound current Gallop cloth. No PlayerLoop callbacks, native plugin, or DynamicBone
    /// translation. A character owner gathers all rigs, evaluates expressions, then publishes.
    /// Authoring/topology0x49AA930,0x4958630; lifecycle0x49AB670,0x49596F0.
    /// </summary>
    public sealed class NativeSpringRuntime : IDisposable
    {
        private sealed class Connection
        {
            public NativeSpringNode A, B;
            public float FirstDistance, Distance, Intensity;
        }
        private readonly CySpringDataContainer _source;
        private readonly Transform _root, _hip;
        private readonly Dictionary<Transform, NativeSpringNode> _nodes = new Dictionary<Transform, NativeSpringNode>();
        private readonly List<Connection> _connections = new List<Connection>();
        private readonly List<NativeSpringCollisionSource> _characterCollisions;
        private readonly Dictionary<string, int> _characterCollisionIndices = new Dictionary<string, int>(StringComparer.Ordinal);
        private bool[] _usedCharacterCollisions = Array.Empty<bool>();
        private readonly List<NativeSpringCollisionSource> _environment = new List<NativeSpringCollisionSource>();
        private NativeSpringCollision[] _collisionSnapshot = Array.Empty<NativeSpringCollision>();
        private NativeSpringParent[] _parents;
        private readonly NativeSpringChain[] _chains;
        private readonly CySpringDataContainer _mainWindSource;
        private float _legacyScale, _bodyScale, _totalScale;
        private bool _disposed, _gathered, _deltaZero = true, _integrated, _skipThisFrame, _skipNextFrame;
        private NativeSpringUpdateMode _updateMode;
        private readonly ISpringRestPoseNode[] _restNodes;
        public IReadOnlyList<ISpringRestPoseNode> RestPoseNodes => _restNodes;
        public IReadOnlyList<NativeSpringChain> Chains { get; }
        public NativeSpringWindState Wind { get; } = new NativeSpringWindState();
        public CharacterSpringWindPart Part { get; }
        public bool IsAdditive { get; }
        public bool PhysicsEnabled { get; private set; } = true;
        public bool IsDisposed => _disposed;
        public bool IsSkippedFrame => _skipThisFrame;
        public bool IsPrepared { get; private set; }
        public bool PosePending => _integrated;
        private bool _isUpdateScale;
        public bool IsUpdateScale
        {
            get => _isUpdateScale;
            set
            {
                if (_isUpdateScale == value) return;
                _isUpdateScale = value;
                if (Chains == null || _disposed) return;
                float scale = value ? _totalScale : _bodyScale;
                foreach (var chain in Chains)
                    foreach (var node in chain.Nodes) chain.Working[node.Index].InitBoneDistance = node.BaseLength * scale;
                RebaseHistory(false);
            }
        }
        public bool EnableEnvironmentCollision { get; set; } = true;
        public bool EnableConnectedBone { get; set; } = true;
        public bool ForceDisableHipMove { get; set; }
        public bool AffectOwnerPosition { get; set; }
        public float StiffnessRate { get; set; } = 1f;
        public float DragRate { get; set; } = 1f;
        public float GravityRate { get; set; } = 1f;
        public float SpringRate { get; set; } = 1f;
        public float BlendRate { get; set; } = 1f;
        public float TimeScale { get; set; } = 1f;
        public NativeSpringUpdateMode UpdateMode
        {
            get => _updateMode;
            set
            {
                if ((int)value < 0 || (int)value > 3) throw new ArgumentOutOfRangeException(nameof(value));
                _updateMode = value;
            }
        }
        public Vector3 CharacterOrigin => AffectOwnerPosition || _root == null ? Vector3.zero : _root.position;
        public float TargetFrameRate => UpdateMode == NativeSpringUpdateMode.Mode60FPS ? 60f : 30f;
        public bool NonReset { get; set; }
        public int ReservedWarmUpFrames { get; private set; }
        public int WarmUpDelay { get; private set; }
        public Action WarmUpComplete { get; private set; }

        public NativeSpringRuntime(CySpringDataContainer source, Transform characterRoot, Transform hip,
            CharacterSpringWindPart part, float legacyScale, float bodyScale, float totalScale, bool additive,
            CySpringDataContainer mainWindSource, IReadOnlyDictionary<string, Transform> bones,
            IEnumerable<NativeSpringCollisionSource> characterCollisions)
        {
            _source = source != null ? source : throw new ArgumentNullException(nameof(source));
            _root = characterRoot != null ? characterRoot : throw new ArgumentNullException(nameof(characterRoot));
            _hip = hip; Part = part; IsAdditive = additive; _mainWindSource = mainWindSource;
            ValidateScale(legacyScale); ValidateScale(bodyScale); ValidateScale(totalScale);
            _legacyScale = legacyScale; _bodyScale = bodyScale; _totalScale = totalScale;
            _characterCollisions = characterCollisions != null ? new List<NativeSpringCollisionSource>(characterCollisions) : new List<NativeSpringCollisionSource>();
            for (int i = 0; i < _characterCollisions.Count; ++i)
            {
                string colName = _characterCollisions[i]?.Name;
                if (colName != null && !_characterCollisionIndices.ContainsKey(colName))
                    _characterCollisionIndices.Add(colName, i);
            }
            var chains = new List<NativeSpringChain>();
            var allNodes = new List<ISpringRestPoseNode>();
            var sourceRoots = source.springParam;
            if (sourceRoots != null)
                for (int ordinal = 0; ordinal < sourceRoots.Count; ++ordinal)
                {
                    var data = sourceRoots[ordinal];
                    if (data == null || string.IsNullOrEmpty(data._boneName) || !bones.TryGetValue(data._boneName, out var root) || root == null) continue;
                    // CySpring.Create0x4967172..0x4967260 gives main authored roots
                    // precedence over add-data roots with the SAME name, even if unbound.
                    if (additive && mainWindSource != null && mainWindSource.springParam != null &&
                        mainWindSource.springParam.Exists(p => p != null && p._boneName == data._boneName)) continue;
                    var chain = new NativeSpringChain(this, data, ordinal, sourceRoots.Count);
                    var transforms = new List<Transform> { root };
                    var childParams = new List<CySpringParamDataChildElement> { null };
                    CollectChildren(root, data, transforms, childParams);
                    chain.Nodes = new NativeSpringNode[transforms.Count];
                    chain.Working = new NativeSpringWorking[transforms.Count];
                    chain.CachedRoot = transforms[0];
                    chain.CachedRootGo = transforms[0].gameObject;
                    chain.CachedRootParent = transforms[0].parent;
                    chain.HasCachedRootParent = !ReferenceEquals(chain.CachedRootParent, null);
                    for (int i = 0; i < transforms.Count; ++i)
                    {
                        if (_nodes.ContainsKey(transforms[i])) throw new InvalidOperationException("Overlapping authored spring roots: " + transforms[i].name);
                        var node = new NativeSpringNode(chain, i, transforms[i], data, childParams[i]);
                        chain.Nodes[i] = node;
                        node.NeedSimulateEndBone = i != transforms.Count - 1 || transforms.Count == 1 || data._needSimulateEndBone;
                        chain.Working[i].DynamicRatio = 1f;
                        chain.Working[i].CheckCharaCollision = true;
                        chain.Working[i].ParentWorkIndex = chains.Count + 1;
                        node.ReadParameters(legacyScale, additive);
                        _nodes.Add(node.Transform, node); allNodes.Add(node);
                    }
                    // CreateChild walks actual direct children recursively, gated by authored
                    // child names; it does not sort the authored list or include collision holders.
                    for (int i = 0; i < chain.Nodes.Length; ++i)
                    {
                        var node = chain.Nodes[i];
                        // Native root default is Vector3.down (Vector3 static+0x24),
                        // length1. Each child Initialize then assigns its ACTUAL parent
                        // outgoing axis/length; a later branch may overwrite an earlier edge.
                        chain.Working[i].BoneAxis = i == 0 ? Vector3.down : Vector3.up;
                        node.BaseLength = i == 0 ? 1f : 0f;
                        if (i == 0) continue;
                        int parentIndex = transforms.IndexOf(node.Transform.parent);
                        if (parentIndex < 0) throw new InvalidOperationException("Native child is disconnected from its authored root.");
                        node.ParentNodeIndex = parentIndex;
                        var parentNode = chain.Nodes[parentIndex];
                        Vector3 edge = node.Transform.position - parentNode.Transform.position;
                        parentNode.BaseLength = edge.magnitude / (IsUpdateScale ? totalScale : bodyScale);
                        parentNode.ChildLocalPosition = node.Transform.localPosition;
                        chain.Working[parentIndex].BoneAxis = (Quaternion.Inverse(parentNode.Transform.rotation) * edge).normalized;
                        if (edge.magnitude < .0001f) node.Exists = parentNode.Exists = false; //Initialize0x49593AB
                        if (node.Transform.childCount == 0)
                        {
                            node.BaseLength = parentNode.BaseLength;
                            node.ChildLocalPosition = parentNode.ChildLocalPosition;
                            chain.Working[i].BoneAxis = chain.Working[parentIndex].BoneAxis;
                        }
                    }
                    foreach (var node in chain.Nodes)
                    {
                        chain.Working[node.Index].InitBoneDistance = node.BaseLength * (IsUpdateScale ? totalScale : bodyScale);
                        chain.Working[node.Index].IsSkip = !node.Exists;
                    }
                    chain.SimulationCount = chain.Nodes[chain.Nodes.Length - 1].NeedSimulateEndBone ? chain.Nodes.Length : chain.Nodes.Length - 1;
                    chains.Add(chain);
                }
            _chains = chains.ToArray();
            Chains = Array.AsReadOnly(_chains); _restNodes = allNodes.ToArray();
            _parents = new NativeSpringParent[chains.Count + 1];
            Wind.HasWind = source.enableHorizontalWind || source.enableVerticalWind ||
                (mainWindSource != null && (mainWindSource.enableHorizontalWind || mainWindSource.enableVerticalWind));
            BuildConnections();
            ResolveCharacterCollisionIndices();
            RebuildCollisionTable();
            RebaseHistory(true);
        }

        private void ResolveCharacterCollisionIndices()
        {
            _usedCharacterCollisions = new bool[_characterCollisions.Count];
            List<int> scratch = null;
            for (int c = 0; c < _chains.Length; ++c)
            {
                var nodes = _chains[c].Nodes;
                for (int n = 0; n < nodes.Length; ++n)
                {
                    var node = nodes[n];
                    var names = node.CollisionNames;
                    if (names == null || names.Count == 0) continue;
                    if (scratch == null) scratch = new List<int>(names.Count);
                    else scratch.Clear();
                    for (int k = 0; k < names.Count; ++k)
                    {
                        string name = names[k];
                        if (name != null && _characterCollisionIndices.TryGetValue(name, out int index))
                        {
                            scratch.Add(index);
                            _usedCharacterCollisions[index] = true;
                        }
                    }
                    if (scratch.Count > 0) node.ResolvedCharacterCollisions = scratch.ToArray();
                }
            }
        }

        private void CollectChildren(Transform parent, CySpringParamDataElement root,
            List<Transform> transforms, List<CySpringParamDataChildElement> parameters)
        {
            if (root._childElements == null) return;
            for (int i = 0; i < parent.childCount; ++i)
            {
                Transform child = parent.GetChild(i);
                CySpringParamDataChildElement data = root._childElements.Find(p => p != null && p._boneName == child.name);
                if (data == null) continue;
                // Collision table names are excluded by native CreateRoot/CreateChild.
                bool collider = _characterCollisions.Exists(c => c.Name == child.name);
                if (collider) continue;
                transforms.Add(child); parameters.Add(data); CollectChildren(child, root, transforms, parameters);
            }
        }

        public bool TryGetRestPoseNode(Transform transform, out ISpringRestPoseNode node)
        {
            node = null;
            if (_disposed || transform == null || !_nodes.TryGetValue(transform, out var native)) return false;
            node = native; return true;
        }

        public void SetBoneEnabled(string rootName, bool enable, bool prefix = false)
        {
            foreach (var chain in Chains)
                if (prefix ? chain.Parameters._boneName.StartsWith(rootName, StringComparison.Ordinal) : chain.Parameters._boneName == rootName)
                    foreach (var node in chain.Nodes) node.ShouldReflectCalcResult = enable;
        }

        public void SetBoneWindEnabled(string rootName, bool enable, bool prefix = false)
        {
            foreach (var chain in Chains)
                if (prefix ? chain.Parameters._boneName.StartsWith(rootName, StringComparison.Ordinal) : chain.Parameters._boneName == rootName)
                    foreach (var node in chain.Nodes) node.WindEnabled = enable;
        }

        public void SetBoneEnvironmentCollision(string boneName, bool enable)
        {
            foreach (var chain in Chains)
                foreach (var node in chain.Nodes)
                    if (node.Transform != null && node.Transform.name == boneName) node.EnvironmentCollisionOverride = enable;
            RefreshCollisionIndices();
        }

        public void SetCollisionEnabled(string collisionName, bool enable)
        {
            foreach (var source in _characterCollisions) if (source.Name == collisionName) source.Enabled = enable;
            foreach (var source in _environment) if (source.Name == collisionName) source.Enabled = enable;
        }

        public void SetResetLink(string rootName, bool enabled)
        {
            foreach (var chain in Chains)
                if (chain.Parameters._boneName == rootName)
                    foreach (var node in chain.Nodes) node.ResetLinkShouldReflectCalcResult = enabled;
        }

        public void ApplyEnvironment(IEnumerable<CySpringCollisionComponent> components)
        {
            if (_disposed) return;
            _environment.Clear();
            if (components != null)
            {
                var seen = new HashSet<CySpringCollisionComponent>();
                foreach (var c in components)
                    if (c != null && seen.Add(c) && (!(c is CySpringEnvCollisionComponent env) || env.TargetParts == Part))
                        _environment.Add(c.RuntimeData);
            }
            RebuildCollisionTable();
        }

        private void RebuildCollisionTable()
        {
            _collisionSnapshot = new NativeSpringCollision[_characterCollisions.Count + _environment.Count];
            RefreshCollisionIndices();
        }

        private void RefreshCollisionIndices()
        {
            int charaCount = _characterCollisions.Count;
            int envCount = _environment.Count;
            for (int c = 0; c < _chains.Length; ++c)
            {
                var chain = _chains[c];
                var nodes = chain.Nodes;
                var working = chain.Working;
                for (int n = 0; n < nodes.Length; ++n)
                {
                    var node = nodes[n];
                    ref NativeSpringWorking w = ref working[node.Index];
                    w.ActiveCollision = 0;
                    var charaCols = node.ResolvedCharacterCollisions;
                    for (int k = 0; k < charaCols.Length; ++k) AddCollision(ref w, charaCols[k]);
                    if (envCount > 0 && node.NeedEnvironmentCollision)
                        for (int i = 0; i < envCount; ++i)
                            if (_environment[i].Admits(node)) AddCollision(ref w, charaCount + i);
                }
            }
        }

        private void RefreshEnvironmentCollisionIndices()
        {
            int charaCount = _characterCollisions.Count;
            int envCount = _environment.Count;
            for (int c = 0; c < _chains.Length; ++c)
            {
                var chain = _chains[c];
                var nodes = chain.Nodes;
                var working = chain.Working;
                for (int n = 0; n < nodes.Length; ++n)
                {
                    var node = nodes[n];
                    ref NativeSpringWorking w = ref working[node.Index];
                    w.ActiveCollision = node.ResolvedCharacterCollisions.Length;
                    if (envCount > 0 && node.NeedEnvironmentCollision)
                        for (int i = 0; i < envCount; ++i)
                            if (_environment[i].Admits(node)) AddCollision(ref w, charaCount + i);
                }
            }
        }

        private static void AddCollision(ref NativeSpringWorking w, int index)
        {
            if (w.ActiveCollision >= NativeSpringSolver.CollisionSlotCount)
                throw new InvalidOperationException("Authored spring exceeds the native 16-collision working capacity.");
            w.SetCollisionIndex(w.ActiveCollision++, index);
        }

        private void BuildConnections()
        {
            if (_source.ConnectedBoneList == null) return;
            foreach (var data in _source.ConnectedBoneList)
            {
                if (data == null) continue;
                NativeSpringNode a = null, b = null;
                foreach (var chain in Chains)
                    foreach (var node in chain.Nodes)
                    {
                        if (a == null && node.Transform.name == data.Bone1) a = node;
                        if (b == null && node.Transform.name == data.Bone2) b = node;
                    }
                if (a == null || b == null) continue;
                float distance = Vector3.Distance(a.Transform.position, b.Transform.position);
                // SetConnectedBone0x49694B0 consumes Bone1/Bone2/Intensity; IsFold is
                // editor foldout metadata and is deliberately not a physical force toggle.
                _connections.Add(new Connection { A = a, B = b, FirstDistance = distance / (IsUpdateScale ? _totalScale : _bodyScale),
                    Distance = distance, Intensity = data.Intensity });
            }
        }

        private void UpdateConnections()
        {
            for (int c = 0; c < _chains.Length; ++c)
            {
                var working = _chains[c].Working;
                for (int i = 0; i < working.Length; ++i) working[i].ConnectedForce = Vector3.zero;
            }
            if (!EnableConnectedBone) return;
            for (int i = 0; i < _connections.Count; ++i)
            {
                var link = _connections[i];
                if (link.A.Transform == null || link.B.Transform == null) continue;
                AddConnectionForce(link.A, link.B.Transform.position, link.Distance, link.Intensity);
                AddConnectionForce(link.B, link.A.Transform.position, link.Distance, link.Intensity);
            }
        }

        private void AddConnectionForce(NativeSpringNode node, Vector3 pair, float distance, float intensity)
        {
            // UpdateConnectedForce0x495B130 writes the PRECEDING outgoing node, not the
            // target node. A root (index0) intentionally contributes no incoming edge force.
            if (node.Index == 0) return;
            var chain = node.Chain;
            if (chain != null && node.Index < chain.Nodes.Length && ReferenceEquals(chain.Nodes[node.Index], node))
            {
                Vector3 difference = pair - node.Transform.position;
                chain.Working[node.Index - 1].ConnectedForce += difference.normalized * ((difference.magnitude - distance) * intensity);
            }
        }

        public void PrepareFrame()
        {
            IsPrepared = !_disposed && PhysicsEnabled;
            _gathered = _integrated = false;
            _skipThisFrame = (UpdateMode == NativeSpringUpdateMode.SkipFrame || UpdateMode == NativeSpringUpdateMode.SkipFramePostAlways) && _skipNextFrame;
            bool playing = Application.isPlaying;
            for (int c = 0; c < _chains.Length; ++c)
            {
                var chain = _chains[c];
                chain.IsPrepared = IsPrepared && chain.CanSimulate;
                chain.HasPendingPose = false;
                if (!chain.IsPrepared) continue;
                var nodes = chain.Nodes;
                for (int n = 0; n < nodes.Length; ++n)
                {
                    var node = nodes[n];
                    if ((playing || node.Transform != null) && node.ShouldReflectCalcResult)
                    {
                        var tf = node.Transform;
                        tf.SetLocalPositionAndRotation(node.RestLocalPosition, node.RestLocalRotation);
                        if (!tf.localScale.Equals(node.RestLocalScale)) tf.localScale = node.RestLocalScale;
                    }
                }
            }
        }

        public void Gather(float deltaTime, bool resetHistory)
        {
            if (!IsPrepared || _disposed || !PhysicsEnabled) return;
            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f) throw new ArgumentOutOfRangeException(nameof(deltaTime));
            if (resetHistory && !NonReset) { RebaseHistory(false); _skipThisFrame = _skipNextFrame = false; }
            // CySpringUpdater.BeginSimulation0x5086715 skips the entire gather on
            // alternate SkipFrame ticks, not just the integration force.
            if (_skipThisFrame) { _gathered = true; return; }
            _deltaZero = deltaTime == 0f;
            // Presentation-only ticks must not touch solver working/history. Explicit seek
            // already rebased above; ordinary zero dt simply re-publishes its cached pose.
            if (_deltaZero) { _gathered = true; return; }
            Wind.Gather(_root, _hip, resetHistory && !NonReset);
            Vector3 origin = CharacterOrigin;
            _parents[0] = new NativeSpringParent { WorldPosition = Vector3.zero, WorldRotation = Quaternion.identity };
            bool playing = Application.isPlaying;
            float rootScale = IsUpdateScale ? _totalScale : _bodyScale;
            for (int i = 0; i < _chains.Length; ++i)
            {
                var chain = _chains[i];
                if (!chain.IsPrepared || (!playing && !chain.CanSimulate)) continue;
                var root = chain.CachedRoot;
                Transform parent = playing ? chain.CachedRootParent : root.parent;
                bool hasParent = playing ? chain.HasCachedRootParent : parent != null;
                Vector3 parentPos = Vector3.zero;
                Quaternion parentRot = Quaternion.identity;
                if (hasParent) parent.GetPositionAndRotation(out parentPos, out parentRot);
                _parents[i + 1] = new NativeSpringParent
                {
                    WorldPosition = parentPos - origin,
                    WorldRotation = parentRot
                };
                chain.ClearSkirtConstraint();
                ref NativeSpringWorking w = ref chain.Working[0];
                Vector3 self = _parents[i + 1].WorldPosition + parentRot * root.localPosition * rootScale;
                w.ParentRotation = parentRot;
                // Rebase the chain when the bone root teleports/drops >= SuppressionCheckLength in a single frame
                // (e.g., Live cut/platform drop) so skirts and hair do not invert upward toward the previous position.
                if (chain.SuppressionRequested) Suppress(chain, self);
                else if ((w.SelfPosition - self).sqrMagnitude >= chain.SuppressionCheckLength * chain.SuppressionCheckLength)
                    RebaseChain(chain, origin);
                chain.SuppressionRequested = false;
                w.SelfPosition = self;
                var nodes = chain.Nodes;
                for (int n = 0; n < nodes.Length; ++n)
                {
                    var node = nodes[n];
                    if (!playing && node.Transform == null) { chain.Working[n].IsSkip = true; continue; }
                    node.ReadParameters(_legacyScale, IsAdditive);
                    chain.Working[n].AnimationRotation = node.Transform.localRotation;
                }
            }
            if (_environment.Count > 0) RefreshEnvironmentCollisionIndices();
            for (int i = 0; i < _characterCollisions.Count; ++i)
                if (_usedCharacterCollisions[i]) _collisionSnapshot[i] = _characterCollisions[i].Snapshot(origin, IsUpdateScale);
            for (int i = 0; i < _environment.Count; ++i)
            {
                _collisionSnapshot[_characterCollisions.Count + i] = _environment[i].Snapshot(origin);
                if (!EnableEnvironmentCollision) _collisionSnapshot[_characterCollisions.Count + i].IsEnable = 0;
            }
            UpdateConnections();
            _gathered = true;
        }

        public void Integrate(float deltaTime)
        {
            if (!_gathered || _integrated || _disposed || !PhysicsEnabled) return;
            if (!_deltaZero && !_skipThisFrame)
            {
                Quaternion rootLocalRotation = _root.localRotation;
                float movement = GetHipMoveRate(_source, _mainWindSource ?? _source, Wind.HipMoveDistance, ForceDisableHipMove);
                bool is60Fps = UpdateMode == NativeSpringUpdateMode.Mode60FPS;
                for (int c = 0; c < _chains.Length; ++c)
                {
                    var chain = _chains[c];
                    if (!chain.IsPrepared || !chain.CanSimulate) continue;
                    chain.ApplySkirtConstraint();
                    Vector3 wind = Wind.Evaluate(_source, _mainWindSource, Part, rootLocalRotation, chain.WindPhase, IsAdditive);
                    NativeSpringSolver.UpdateChain(chain.Working, chain.SimulationCount, _collisionSnapshot, _parents,
                        StiffnessRate, DragRate, GravityRate, wind, Wind.WindPowerRate, true, TimeScale,
                        is60Fps, movement, movement, SpringRate);
                    chain.HasPendingPose = true;
                }
            }
            else
                for (int c = 0; c < _chains.Length; ++c)
                {
                    var chain = _chains[c];
                    chain.HasPendingPose = chain.IsPrepared && chain.CanSimulate;
                }
            if (!_skipThisFrame) Wind.Advance(deltaTime * TimeScale);
            if (UpdateMode == NativeSpringUpdateMode.SkipFrame || UpdateMode == NativeSpringUpdateMode.SkipFramePostAlways)
                _skipNextFrame = !_skipThisFrame; //AfterEndSimulation0x5086417
            _integrated = true;
        }

        public static float GetHipMoveRate(CySpringDataContainer source, CySpringDataContainer main, float distance, bool forceDisable)
        {
            if (source == null || !source.IsEnableHipMoveParam || forceDisable) return -1f;
            if (source.HipMoveInfluenceDistance >= distance) return 1f;
            if (distance > source.HipMoveInfluenceMaxDistance) return 0f;
            // Deliberate native branch/order, including the main-data lower threshold for
            // additive nodes, per0x4968793. Do not replace with conventional InverseLerp.
            return 1f - (source.HipMoveInfluenceMaxDistance - distance) /
                (source.HipMoveInfluenceMaxDistance - main.HipMoveInfluenceDistance);
        }

        public void PublishPose()
        {
            if (!_integrated || _disposed) return;
            for (int c = 0; c < _chains.Length; ++c) PublishChain(_chains[c]);
            _integrated = false;
        }

        internal void PublishChain(NativeSpringChain chain)
        {
            if (!chain.HasPendingPose || !chain.CanSimulate || _disposed) return;
            chain.HasPendingPose = false;
            for (int i = 0; i < chain.Nodes.Length; ++i)
            {
                var node = chain.Nodes[i];
                if (node.Transform == null || !node.ShouldReflectCalcResult || !node.NeedSimulateEndBone || !node.Exists) continue;
                // Native zero-elapsed frame does not publish new results0x49596F0; viewer
                // prepare restores rest, so re-publish its last presentation without integrating.
                Quaternion rotation = _deltaZero || (_skipThisFrame && UpdateMode == NativeSpringUpdateMode.SkipFrame)
                    ? node.LastPublishedRotation : chain.Working[i].FinalRotation;
                if (!_deltaZero && (!_skipThisFrame || UpdateMode == NativeSpringUpdateMode.SkipFramePostAlways) && BlendRate < 1f)
                {
                    rotation = Quaternion.Lerp(node.LastPublishedRotation, rotation, BlendRate);
                    if (chain.Working[i].IsLimit) rotation = NativeSpringSolver.LimitRotation(chain.Working[i], rotation);
                }
                node.Transform.rotation = rotation;
                node.LastPublishedRotation = rotation;
                node.HasPublished = true;
            }
        }

        public void RebaseHistory(bool restoreRestPose = false)
        {
            if (_disposed) return;
            Vector3 origin = CharacterOrigin;
            foreach (var chain in Chains)
            {
                foreach (var node in chain.Nodes)
                {
                    if (node.Transform == null || (node.ResetLinkShouldReflectCalcResult && !node.ShouldReflectCalcResult)) continue;
                    if (restoreRestPose)
                    {
                        node.Transform.localPosition = node.RestLocalPosition;
                        node.Transform.localRotation = node.RestLocalRotation;
                        node.Transform.localScale = node.RestLocalScale;
                    }
                    ref NativeSpringWorking w = ref chain.Working[node.Index];
                    w.SelfPosition = node.Transform.position - origin;
                    w.ParentRotation = node.Transform.parent != null ? node.Transform.parent.rotation : Quaternion.identity;
                    w.FinalRotation = node.Transform.rotation;
                    w.AnimationRotation = node.Transform.localRotation;
                    w.AimVector = w.FinalRotation * w.BoneAxis;
                    w.TargetPosition = w.PrevTargetPosition = restoreRestPose
                        ? node.Transform.TransformPoint(node.ChildLocalPosition) - origin
                        : w.SelfPosition + w.AimVector.normalized * w.InitBoneDistance;
                    w.Force = w.Diff = w.ConnectedForce = Vector3.zero;
                    w.IsCheckSkirtKnee = false;
                    node.LastPublishedRotation = node.Transform.rotation;
                }
                chain.HasPendingPose = false;
            }
            Wind.RebasePosture(_root, _hip);
        }

        private static void RebaseChain(NativeSpringChain chain, Vector3 origin)
        {
            var nodes = chain.Nodes;
            for (int n = 0; n < nodes.Length; ++n)
            {
                var node = nodes[n];
                if (node.Transform == null) continue;
                ref NativeSpringWorking wn = ref chain.Working[n];
                wn.SelfPosition = node.Transform.position - origin;
                wn.ParentRotation = node.Transform.parent != null ? node.Transform.parent.rotation : Quaternion.identity;
                wn.FinalRotation = node.Transform.rotation;
                wn.AnimationRotation = node.Transform.localRotation;
                wn.AimVector = wn.FinalRotation * wn.BoneAxis;
                wn.TargetPosition = wn.PrevTargetPosition = wn.SelfPosition + wn.AimVector.normalized * wn.InitBoneDistance;
                wn.Force = wn.Diff = wn.ConnectedForce = Vector3.zero;
                wn.IsCheckSkirtKnee = false;
                node.LastPublishedRotation = node.Transform.rotation;
            }
        }

        private static void Suppress(NativeSpringChain chain, Vector3 self)
        {
            // UpdateSuppression0x49AC700: one-shot teleport suppression with native 1cm
            // residual, seeded along each node's rest-pose aim so a downward drop never
            // collapses TargetPosition onto SelfPosition and flips skirts/hair upward.
            Vector3 difference = chain.Working[0].SelfPosition - self;
            if (difference.sqrMagnitude < chain.SuppressionCheckLength * chain.SuppressionCheckLength) return;
            if (difference.sqrMagnitude >= .0001f) difference = difference.normalized * .01f;
            Vector3 nodeSelf = self;
            Quaternion parentRot = chain.Working[0].ParentRotation;
            for (int i = 0; i < chain.Working.Length; ++i)
            {
                ref NativeSpringWorking w = ref chain.Working[i];
                Quaternion restRot = parentRot * w.InitLocalRotation;
                Vector3 restTarget = nodeSelf + (restRot * w.BoneAxis).normalized * w.InitBoneDistance;
                w.TargetPosition = restTarget;
                w.PrevTargetPosition = restTarget - difference;
                w.FinalRotation = restRot;
                nodeSelf = restTarget;
                parentRot = restRot;
            }
        }

        public void UpdateScale(float legacyScale, float bodyScale, float totalScale)
        {
            ValidateScale(legacyScale); ValidateScale(bodyScale); ValidateScale(totalScale);
            if (_disposed || (_legacyScale == legacyScale && _bodyScale == bodyScale && _totalScale == totalScale)) return;
            _legacyScale = legacyScale; _bodyScale = bodyScale; _totalScale = totalScale;
            float scale = IsUpdateScale ? totalScale : bodyScale;
            foreach (var chain in Chains)
                foreach (var node in chain.Nodes)
                    if (node.Transform != null)
                    {
                        node.ReadParameters(legacyScale, IsAdditive);
                        chain.Working[node.Index].InitBoneDistance = node.BaseLength * scale;
                    }
            foreach (var connection in _connections) connection.Distance = connection.FirstDistance * scale;
            RebaseHistory(false);
        }

        private static void ValidateScale(float value)
        { if (!(value > 0f) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(nameof(value), "Native spring scale must be finite and positive."); }

        public void SetPhysicsEnabled(bool value)
        {
            if (_disposed || PhysicsEnabled == value) return;
            PhysicsEnabled = value;
            IsPrepared = _gathered = _integrated = false;
            RebaseHistory(true);
        }

        public void ReserveWarmUp(float seconds = 1f, int delayFrames = 0, Action onComplete = null)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds < 0f || delayFrames < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
            // WarmUpCySpring0x4964820: zero duration means native DEFAULT_WARMUPTIME=1.
            ReservedWarmUpFrames = (int)((Mathf.Approximately(seconds, 0f) ? 1f : seconds) * TargetFrameRate);
            WarmUpDelay = delayFrames; WarmUpComplete = onComplete;
        }

        internal int BeginWarmUp()
        {
            if (WarmUpDelay > 0) { --WarmUpDelay; return 0; }
            int frames = ReservedWarmUpFrames; ReservedWarmUpFrames = 0; return frames;
        }

        internal void CompleteWarmUp() { var action = WarmUpComplete; WarmUpComplete = null; action?.Invoke(); }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true; IsPrepared = _gathered = _integrated = false;
            foreach (var chain in Chains) { chain.HasPendingPose = false; chain.SkirtOwner = null; }
            _environment.Clear(); _characterCollisions.Clear(); _characterCollisionIndices.Clear(); _nodes.Clear(); _connections.Clear();
            _collisionSnapshot = Array.Empty<NativeSpringCollision>(); ReservedWarmUpFrames = 0; WarmUpComplete = null;
        }
    }
}
