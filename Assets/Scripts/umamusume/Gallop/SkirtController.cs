using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    // Late phase follows timeline formation. The separate early phase restores spring poses before
    // Director's manual Animation.Sample; no change to the ordering of characters without skirt data.
    [DefaultExecutionOrder(10000)]
    public sealed class SkirtController : MonoBehaviour
    {
        private sealed class SkirtData
        {
            public Transform Root, Child, Parent;
            public Quaternion RootInitialRotation;
            public Vector3 ChildInitialPosition;
            public DynamicBone Spring;
        }

        public NativeSkirtWorking[] NativeWorkingArray { get; private set; } = Array.Empty<NativeSkirtWorking>();
        public NativeSkirtArg NativeArg { get; private set; }
        public string SourceAsset { get; private set; }
        public int LinkedCount { get; private set; }
        public bool PhysicsEnabled { get; private set; } = true;
        public bool IsInitialized { get; private set; }
        public float ModelScale { get; private set; } = 1f;
        public float KneeColliderRadius => NativeArg.KneeColliderRadius;
        public float AnkleColliderRadius => NativeArg.AnkleColliderRadius;

        private SkirtData[] _skirts = Array.Empty<SkirtData>();
        private readonly List<DynamicBone> _springs = new List<DynamicBone>();
        private Transform _center, _kneeL, _kneeR, _ankleL, _ankleR;
        private Transform _skeletonRoot;
        private float _defaultKneeRadius, _defaultAnkleRadius;
        private bool _scaleCollision;
        private int _preparedFrame = -1, _solvedFrame = -1;
        private SkirtSpringUpdate _early;
        private UmaContainerCharacter _character;

        public static Transform FindBone(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name)) return null;
            // Native _GetBone 0x44DD600 searches direct children before descending.
            for (int i = 0; i < root.childCount; i++)
                if (root.GetChild(i).name == name) return root.GetChild(i);
            for (int i = 0; i < root.childCount; i++)
            {
                var result = FindBone(root.GetChild(i), name);
                if (result != null) return result;
            }
            return null;
        }

        public bool Initialize(SkirtParamDataAsset data, int charaId, bool isGeneralDress, float modelScale,
            IReadOnlyList<CySpringDataContainer> containers, UmaContainerCharacter character = null, Transform skeletonRoot = null)
        {
            if (IsInitialized) ResetSimulation();
            Release();
            _character = character;
            _skeletonRoot = skeletonRoot != null ? skeletonRoot : transform;
            if (data == null || data._skirtBone == null || data._skirtBone.Count == 0) return false;
            _center = FindBone(_skeletonRoot, data._centerBoneName);
            if (_center == null)
            {
                Debug.LogWarning($"[Skirt] Missing center bone '{data._centerBoneName}' for {data.name}.");
                return false;
            }
            _kneeL = FindBone(_skeletonRoot, data._kneeLBoneName);
            _kneeR = FindBone(_skeletonRoot, data._kneeRBoneName);
            _ankleL = FindBone(_skeletonRoot, data._ankleLBoneName);
            _ankleR = FindBone(_skeletonRoot, data._ankleRBoneName);
            SourceAsset = data.name;
            ModelScale = modelScale;
            _defaultKneeRadius = data._kneeColliderRadius;
            _defaultAnkleRadius = data._ankleColliderRadius;
            var overrideData = isGeneralDress ? data.GetOverrideData(charaId) : null;
            if (overrideData != null)
            {
                _defaultKneeRadius = overrideData.KneeCollisionSize;
                _defaultAnkleRadius = overrideData.AnkleCollisionSize;
            }
            _scaleCollision = isGeneralDress && overrideData == null && data.IsScaleCollision;
            NativeArg = new NativeSkirtArg
            {
                KneeColliderRadius = _defaultKneeRadius, AnkleColliderRadius = _defaultAnkleRadius,
                InfluenceAngle = data._influenceAngle, InfluenceMaxAngle = data._influenceMaxAngle
            };
            UpdateScale(modelScale);
            _skirts = new SkirtData[data._skirtBone.Count];
            NativeWorkingArray = new NativeSkirtWorking[_skirts.Length];
            for (int i = 0; i < _skirts.Length; i++)
            {
                var item = data._skirtBone[i];
                if (item == null) continue;
                var root = FindBone(_skeletonRoot, item._rootBoneName);
                var child = FindBone(_skeletonRoot, item._childBoneName);
                if (root == null || child == null) continue;
                _skirts[i] = new SkirtData { Root = root, Child = child, Parent = root.parent,
                    RootInitialRotation = root.localRotation, ChildInitialPosition = child.localPosition };
                NativeWorkingArray[i] = new NativeSkirtWorking
                {
                    IsCheckLeftKnee = item._isCheckLeftLeg && _kneeL != null,
                    IsCheckRightKnee = item._isCheckRightLeg && _kneeR != null,
                    IsCheckLeftAnkle = item._isCheckLeftLeg && _ankleL != null,
                    IsCheckRightAnkle = item._isCheckRightLeg && _ankleR != null
                };
            }
            if (containers != null)
            {
                foreach (var container in containers)
                {
                    if (container == null || container.springParam == null) continue;
                    foreach (var spring in container.DynamicBones)
                    {
                        if (spring == null || spring.m_Root == null) continue;
                        var param = container.springParam.Find(p => p._boneName == spring.m_Root.name);
                        if (param == null || param._childElements == null || param._childElements.Count == 0) continue;
                        for (int i = 0; i < _skirts.Length; i++)
                        {
                            var skirt = _skirts[i];
                            if (skirt == null || skirt.Root != spring.m_Root || skirt.Child.name != param._childElements[0]._boneName) continue;
                            if (spring.UpdateOwner != null || skirt.Spring != null) continue;
                            skirt.Spring = spring;
                            spring.UpdateOwner = this;
                            _springs.Add(spring);
                            BindCollisionRadii(spring, param);
                            NativeWorkingArray[i].OffsetAngle = CalculateOffsetAngle(skirt.Root, param, data.IsOffsetAngleTargetEndNode);
                            LinkedCount++;
                            break;
                        }
                    }
                }
            }
            IsInitialized = true;
            _early = gameObject.AddComponent<SkirtSpringUpdate>();
            _early.Owner = this;
            RefreshSnapshot();
            return true;
        }

        private void BindCollisionRadii(DynamicBone spring, CySpringParamDataElement param)
        {
            // Native ChangeValue 0x4517780/0x44FC800: outgoing radius / legacyScale * own lossyScale.y.
            // Body LoadBodySpringParamSequence calls ModelController.GetCySpringCorrectScale(false),
            // RVA 0x4C99E80, which returns 1.0 (only the head path divides by _bodyScale).
            foreach (var particle in spring.Particles)
            {
                if (particle.m_Transform == spring.m_Root)
                    particle.m_SkirtCollisionRadius = param._collisionRadius * particle.m_Transform.lossyScale.y;
                else if (particle.m_Transform != null)
                {
                    var child = param._childElements.Find(p => p._boneName == particle.m_Transform.name);
                    if (child != null) particle.m_SkirtCollisionRadius = child._collisionRadius * particle.m_Transform.lossyScale.y;
                }
            }
        }

        private float CalculateOffsetAngle(Transform root, CySpringParamDataElement param, bool endOnly)
        {
            // CreateLinkCySpring 0x44DBE40 uses each preceding bone's collision radius over
            // the distance from the root to its child; end-only chooses the last segment.
            float angle = 0f;
            float radius = param._collisionRadius * root.lossyScale.y;
            for (int i = 0; i < param._childElements.Count; i++)
            {
                var child = param._childElements[i];
                var bone = FindBone(_skeletonRoot, child._boneName);
                if (bone != null)
                {
                    float candidate = Mathf.Atan(radius / Vector3.Distance(root.position, bone.position));
                    if ((endOnly && i == param._childElements.Count - 1) || (!endOnly && candidate > angle) || i == 0) angle = candidate;
                    radius = child._collisionRadius * bone.lossyScale.y;
                }
            }
            return angle * Mathf.Rad2Deg;
        }

        public static float ScaleRadius(float radius, float scale)
        {
            // ScaleCollision 0x44DCDB0 -> Gallop.Math.Floor 0x1F66620.
            return Mathf.Floor(radius * scale * 1000f + 0.000001f) / 1000f;
        }

        public void UpdateScale(float scale)
        {
            ModelScale = scale;
            var arg = NativeArg;
            arg.KneeColliderRadius = _scaleCollision ? ScaleRadius(_defaultKneeRadius, scale) : _defaultKneeRadius;
            arg.AnkleColliderRadius = _scaleCollision ? ScaleRadius(_defaultAnkleRadius, scale) : _defaultAnkleRadius;
            NativeArg = arg;
        }

        public void SetPhysicsEnabled(bool enabled)
        {
            if (PhysicsEnabled == enabled) return;
            PhysicsEnabled = enabled;
            ResetSimulation();
        }

        public void ResetSimulation()
        {
            _preparedFrame = _solvedFrame = -1;
            foreach (var skirt in _skirts)
                if (skirt != null && skirt.Root != null)
                {
                    skirt.Root.localRotation = skirt.RootInitialRotation;
                    if (skirt.Child != null) skirt.Child.localPosition = skirt.ChildInitialPosition;
                }
            foreach (var spring in _springs)
            {
                if (spring == null) continue;
                spring.ClearSkirtConstraint();
                spring.PrepareExternalUpdate();
                spring.ResetParticlesPosition();
            }
        }

        public void PrepareFrame(int frame)
        {
            if (!IsInitialized || !PhysicsEnabled || _preparedFrame == frame) return;
            _preparedFrame = frame;
            foreach (var spring in _springs)
                if (spring != null && spring.isActiveAndEnabled) spring.PrepareExternalUpdate();
            foreach (var skirt in _skirts)
                if (skirt != null && skirt.Root != null && (skirt.Spring == null || !skirt.Spring.isActiveAndEnabled))
                    skirt.Root.localRotation = skirt.RootInitialRotation;
        }

        public void SolveFrame(int frame, float deltaTime)
        {
            if (!IsInitialized || !PhysicsEnabled || _preparedFrame != frame || _solvedFrame == frame) return;
            _solvedFrame = frame;
            if (_character != null && _character.BodyScale != ModelScale) UpdateScale(_character.BodyScale);
            RefreshSnapshot();
            for (int i = 0; i < _skirts.Length; i++)
            {
                var skirt = _skirts[i];
                if (skirt == null || skirt.Root == null || skirt.Child == null) continue;
                var spring = skirt.Spring;
                if (spring != null && spring.isActiveAndEnabled && spring.CanSimulate)
                {
                    if (SkirtCollisionSolver.TryGetConstraint(ref NativeWorkingArray[i], NativeArg, out var normal, out var point))
                        spring.SetSkirtConstraint(normal, point);
                    else spring.ClearSkirtConstraint();
                }
                else
                {
                    NativeWorkingArray[i].Evaluation = -1f;
                    SkirtCollisionSolver.Evaluate(ref NativeWorkingArray[i], NativeArg);
                    skirt.Root.localRotation = skirt.RootInitialRotation;
                    if (NativeWorkingArray[i].Evaluation > 0f)
                        skirt.Root.Rotate(Vector3.left, NativeWorkingArray[i].Evaluation, Space.Self);
                }
            }
            foreach (var spring in _springs)
                if (spring != null && spring.isActiveAndEnabled) spring.SimulateExternalUpdate(deltaTime);
        }

        private void RefreshSnapshot()
        {
            var arg = NativeArg;
            arg.RootPos = transform.position;
            arg.CenterPos = _center.position;
            if (_kneeL != null) arg.KneeLPos = _kneeL.position;
            if (_kneeR != null) arg.KneeRPos = _kneeR.position;
            if (_ankleL != null) arg.AnkleLPos = _ankleL.position;
            if (_ankleR != null) arg.AnkleRPos = _ankleR.position;
            NativeArg = arg;
            Quaternion parent = Quaternion.identity;
            foreach (var skirt in _skirts)
                if (skirt != null && skirt.Root != null && skirt.Child != null)
                {
                    if (skirt.Parent != null) parent = skirt.Parent.rotation;
                    break;
                }
            for (int i = 0; i < _skirts.Length; i++)
            {
                var skirt = _skirts[i];
                if (skirt == null || skirt.Root == null || skirt.Child == null) continue;
                Quaternion rotation = parent * skirt.RootInitialRotation;
                NativeWorkingArray[i].SkirtRootPos = skirt.Root.position;
                NativeWorkingArray[i].SkirtInitChildPos = skirt.Root.position + rotation * skirt.ChildInitialPosition;
                NativeWorkingArray[i].SkirtInitNormal = rotation * Vector3.up;
                NativeWorkingArray[i].RotationAxis = rotation * Vector3.left;
            }
        }

        private void LateUpdate() { SolveFrame(Time.frameCount, Time.deltaTime); }
        private void OnDisable() { ResetSimulation(); }
        private void OnDestroy() { Dispose(); }

        public void Dispose()
        {
            if (IsInitialized) ResetSimulation();
            Release();
        }

        private void Release()
        {
            IsInitialized = false;
            foreach (var spring in _springs)
            {
                if (spring == null) continue;
                spring.ClearSkirtConstraint();
                if (spring.UpdateOwner == this) spring.UpdateOwner = null;
                foreach (var particle in spring.Particles) particle.m_SkirtCollisionRadius = -1f;
            }
            _springs.Clear();
            if (_early != null)
            {
                _early.Owner = null;
                _early.enabled = false;
                if (Application.isPlaying) Destroy(_early);
                else DestroyImmediate(_early);
            }
            _early = null;
            LinkedCount = 0;
            _preparedFrame = _solvedFrame = -1;
        }
    }
}
