using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    /// <summary>
    /// Current game's component (TypeDefIndex25333), separate from the global DereScript
    /// class. Serialized names/flags match October; native runtime pointers never serialize.
    /// Registration is scoped by the actor's explicit environment binding, not all scenes.
    /// </summary>
    public class CySpringCollisionComponent : MonoBehaviour
    {
        [SerializeField] protected float _radius;
        [SerializeField] protected global::CySpringCollisionData.CollisionType _collisionType;
        [SerializeField] protected bool _isInner;
        protected Vector3 _offset, _offset2;
        protected bool _filterSpiringNode, _filterSpiringNodeExclusive;
        private readonly HashSet<ISpringRestPoseNode> _filterSpringHashSet = new HashSet<ISpringRestPoseNode>();
        private NativeSpringCollisionSource _runtimeData;

        public bool IsInitializeRuntimeData => _runtimeData != null;
        public float Radius { get => _radius; set => _radius = value; }
        public global::CySpringCollisionData.CollisionType CollisionType { get => _collisionType; set => _collisionType = value; }
        public bool IsInner { get => _isInner; set => _isInner = value; }
        public Vector3 Offset { get => _offset; set => _offset = value; }
        public Vector3 Offset2 { get => _offset2; set => _offset2 = value; }
        public bool FilterSpiringNode { get => _filterSpiringNode; set => _filterSpiringNode = value; }
        public bool FilterSpiringNodeExclusive { get => _filterSpiringNodeExclusive; set => _filterSpiringNodeExclusive = value; }
        public HashSet<ISpringRestPoseNode> FilterSpringHashSet => _filterSpringHashSet;
        public float Distance => Vector3.Dot(transform.position, transform.forward);
        public Vector3 Normal => transform.forward;
        public Transform CacheTransform => transform;
        public NativeSpringCollisionSource RuntimeData => _runtimeData ?? (_runtimeData = new NativeSpringCollisionSource(this));
        public virtual bool IsWorldCollision() => false;

        public void SetTransform(float distance, Vector3 normal)
        {
            // RuntimeData.SetTransform0x495CD90: plane orientation and signed offset, no
            // guessed up axis or radius-dependent plane translation.
            if (normal.sqrMagnitude == 0f) throw new ArgumentException("A spring plane normal must be nonzero.", nameof(normal));
            transform.SetPositionAndRotation(normal * distance, Quaternion.FromToRotation(Vector3.forward, normal));
        }
    }

    /// <summary>Immutable authored geometry plus live transform/component controls.</summary>
    public sealed class NativeSpringCollisionSource
    {
        private readonly global::CySpringCollisionData _authored;
        private readonly CySpringCollisionComponent _component;
        private readonly bool _hasComponent;
        private readonly Transform _target;
        private readonly GameObject _targetGameObject;
        private readonly Transform _holder;
        private readonly bool _hasHolder;
        private readonly string _name;
        public float LegacyScale { get; set; } = 1f;
        public bool Enabled { get; set; } = true;
        public bool IsEnvironment => _hasComponent;
        public bool IsWorld => _hasComponent && _component != null && _component.IsWorldCollision();
        public string Name => _hasComponent ? (_component != null ? _component.name : _name) : _name;
        public Transform Target => _hasComponent ? (_component != null ? _component.transform : null) : _target;
        public global::CySpringCollisionData.CollisionType Type => _hasComponent
            ? (_component != null ? _component.CollisionType : global::CySpringCollisionData.CollisionType.None) : _authored._type;

        internal NativeSpringCollisionSource(global::CySpringCollisionData data, Transform target, Transform holder, float legacyScale)
        {
            _authored = data ?? throw new ArgumentNullException(nameof(data));
            _target = target != null ? target : throw new ArgumentNullException(nameof(target));
            _targetGameObject = _target.gameObject;
            _holder = holder; _hasHolder = !ReferenceEquals(holder, null); _name = data._collisionName;
            LegacyScale = legacyScale;
        }

        internal NativeSpringCollisionSource(CySpringCollisionComponent component)
        {
            _component = component; _hasComponent = !ReferenceEquals(component, null); _name = component.name;
        }

        public bool Admits(ISpringRestPoseNode node)
        {
            // RegistCollisionToCloth0x495A0A0 and root0x49AB8B0 use membership XOR
            // Exclusive, and only consult this set when FilterSpiringNode is enabled.
            return !_hasComponent || _component == null || !_component.FilterSpiringNode ||
                _component.FilterSpringHashSet.Contains(node) != _component.FilterSpiringNodeExclusive;
        }

        public NativeSpringCollision Snapshot(Vector3 characterOrigin, bool updateScale = false)
        {
            if (_hasComponent)
            {
                bool alive = Enabled && _component != null && _component.isActiveAndEnabled;
                Transform envTarget = alive ? _component.transform : null;
                var envResult = new NativeSpringCollision
                {
                    Type = alive ? (int)_component.CollisionType : (int)global::CySpringCollisionData.CollisionType.None,
                    IsInner = alive && _component.IsInner,
                    IsCharaCollision = 0, ParentWorkIndex = 0,
                    IsEnable = alive && envTarget != null && envTarget.gameObject.activeInHierarchy ? 1 : 0
                };
                if (envResult.IsEnable == 0) return envResult;
                if (!(LegacyScale > 0f) || float.IsInfinity(LegacyScale))
                    throw new InvalidOperationException("A native collision legacy scale must be positive and finite.");
                // Environment radius is already a runtime value (GatherSpring0x4968493),
                // never multiplied again by character body scale.
                Quaternion envRot = envTarget.rotation;
                Transform envParent = envTarget.parent;
                envResult.Radius = _component.Radius;
                envResult.Position = envTarget.position - (_component.IsWorldCollision() ? characterOrigin : Vector3.zero);
                envResult.Position2 = envResult.Position + envRot * Vector3.Scale(
                    _component.Offset2 - _component.Offset, !ReferenceEquals(envParent, null) && envParent != null ? envParent.lossyScale : Vector3.one);
                envResult.Normal = envRot * Vector3.forward;
                envResult.Distance = Vector3.Dot(envResult.Position, envResult.Normal);
                return envResult;
            }

            int charaType = (int)_authored._type;
            var result = new NativeSpringCollision
            {
                Type = charaType, IsInner = _authored._isInner,
                IsCharaCollision = 1, ParentWorkIndex = 0,
                IsEnable = Enabled && _targetGameObject != null && _targetGameObject.activeInHierarchy ? 1 : 0
            };
            if (result.IsEnable == 0) return result;
            if (!(LegacyScale > 0f) || float.IsInfinity(LegacyScale))
                throw new InvalidOperationException("A native collision legacy scale must be positive and finite.");
            // Native character collider parent table contains the OWNING BONE,
            // not the shape holder. GetSpherePosition=lossyScale * holder.localPosition.
            Vector3 scale = _target.lossyScale;
            Vector3 targetPos = _target.position - characterOrigin;
            Quaternion targetRot = _target.rotation;
            float invLegacy = 1f / LegacyScale;
            result.Radius = _authored._radius * scale.y * invLegacy;
            Vector3 first = charaType == (int)global::CySpringCollisionData.CollisionType.Capsule
                ? _authored._offset : _authored._offset * invLegacy;
            Vector3 local = new Vector3(first.x * scale.x, first.y * scale.y, first.z * scale.z);
            result.Position = targetPos + targetRot * local;
            if (charaType == (int)global::CySpringCollisionData.CollisionType.Capsule)
            {
                Vector3 difference = (_authored._offset2 - _authored._offset) * (scale.y * invLegacy);
                //0x495D1DC uses scalar legacyScale on the update-scale branch; otherwise
                // CapsuleAxis0x495D3A0 applies the owning parent's component-wise scale.
                Vector3 axis = updateScale ? difference * LegacyScale : new Vector3(difference.x * scale.x, difference.y * scale.y, difference.z * scale.z);
                result.Position2 = result.Position + targetRot * axis;
            }
            else if (charaType == (int)global::CySpringCollisionData.CollisionType.Plane)
            {
                Vector3 difference = (_authored._offset2 - _authored._offset) * (scale.y * invLegacy);
                Vector3 axis = updateScale ? difference * LegacyScale : new Vector3(difference.x * scale.x, difference.y * scale.y, difference.z * scale.z);
                result.Position2 = result.Position + targetRot * axis;
                Transform plane = _hasHolder && _holder != null ? _holder : _target;
                result.Normal = plane.forward;
                //0x495D0C2 reads the registered owning-parent frame, whereas normal
                //comes from the plane holder. Preserve that authored native convention.
                result.Distance = Vector3.Dot(targetPos, result.Normal);
            }
            else
            {
                Vector3 difference = (_authored._offset2 - _authored._offset) * (scale.y * invLegacy);
                Vector3 axis = updateScale ? difference * LegacyScale : new Vector3(difference.x * scale.x, difference.y * scale.y, difference.z * scale.z);
                result.Position2 = result.Position + targetRot * axis;
            }
            return result;
        }
    }
}
