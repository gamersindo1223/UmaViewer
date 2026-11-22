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
        private readonly Transform _target;
        private readonly Transform _holder;
        private readonly string _name;
        public float LegacyScale { get; set; } = 1f;
        public bool Enabled { get; set; } = true;
        public bool IsEnvironment => !ReferenceEquals(_component, null);
        public bool IsWorld => _component != null && _component.IsWorldCollision();
        public string Name => _component != null ? _component.name : _name;
        public Transform Target => IsEnvironment ? (_component != null ? _component.transform : null) : _target;
        public global::CySpringCollisionData.CollisionType Type => IsEnvironment
            ? (_component != null ? _component.CollisionType : global::CySpringCollisionData.CollisionType.None) : _authored._type;

        internal NativeSpringCollisionSource(global::CySpringCollisionData data, Transform target, Transform holder, float legacyScale)
        {
            _authored = data ?? throw new ArgumentNullException(nameof(data));
            _target = target != null ? target : throw new ArgumentNullException(nameof(target));
            _holder = holder; _name = data._collisionName;
            LegacyScale = legacyScale;
        }

        internal NativeSpringCollisionSource(CySpringCollisionComponent component) { _component = component; _name = component.name; }

        public bool Admits(ISpringRestPoseNode node)
        {
            // RegistCollisionToCloth0x495A0A0 and root0x49AB8B0 use membership XOR
            // Exclusive, and only consult this set when FilterSpiringNode is enabled.
            return _component == null || !_component.FilterSpiringNode ||
                _component.FilterSpringHashSet.Contains(node) != _component.FilterSpiringNodeExclusive;
        }

        public NativeSpringCollision Snapshot(Vector3 characterOrigin, bool updateScale = false)
        {
            Transform target = Target;
            var result = new NativeSpringCollision
            {
                Type = (int)Type, IsInner = IsEnvironment ? (_component != null && _component.IsInner) : _authored._isInner,
                IsCharaCollision = IsEnvironment ? 0 : 1, ParentWorkIndex = 0,
                IsEnable = Enabled && target != null && target.gameObject.activeInHierarchy &&
                    (_component == null || _component.isActiveAndEnabled) ? 1 : 0
            };
            if (result.IsEnable == 0) return result;
            if (!(LegacyScale > 0f) || float.IsInfinity(LegacyScale))
                throw new InvalidOperationException("A native collision legacy scale must be positive and finite.");
            if (_component != null)
            {
                // Environment radius is already a runtime value (GatherSpring0x4968493),
                // never multiplied again by character body scale.
                result.Radius = _component.Radius;
                result.Position = target.position - (IsWorld ? characterOrigin : Vector3.zero);
                result.Position2 = result.Position + target.rotation * Vector3.Scale(
                    _component.Offset2 - _component.Offset, target.parent != null ? target.parent.lossyScale : Vector3.one);
                result.Normal = target.forward;
                result.Distance = Vector3.Dot(result.Position, result.Normal);
            }
            else
            {
                // Native character collider parent table contains the OWNING BONE,
                // not the shape holder. GetSpherePosition=lossyScale * holder.localPosition.
                Vector3 scale = target.lossyScale;
                result.Radius = _authored._radius * scale.y / LegacyScale;
                Vector3 first = _authored._type == global::CySpringCollisionData.CollisionType.Capsule
                    ? _authored._offset : _authored._offset / LegacyScale;
                Vector3 local = Vector3.Scale(first, scale);
                result.Position = target.position - characterOrigin + target.rotation * local;
                Vector3 difference = (_authored._offset2 - _authored._offset) * (scale.y / LegacyScale);
                //0x495D1DC uses scalar legacyScale on the update-scale branch; otherwise
                // CapsuleAxis0x495D3A0 applies the owning parent's component-wise scale.
                Vector3 axis = updateScale ? difference * LegacyScale : Vector3.Scale(difference, scale);
                result.Position2 = result.Position + target.rotation * axis;
                if (Type == global::CySpringCollisionData.CollisionType.Plane)
                {
                    Transform plane = _holder != null ? _holder : target;
                    result.Normal = plane.forward;
                    //0x495D0C2 reads the registered owning-parent frame, whereas normal
                    //comes from the plane holder. Preserve that authored native convention.
                    result.Distance = Vector3.Dot(target.position - characterOrigin, result.Normal);
                }
            }
            // Snapshots are converted to the character-relative identity parent frame.
            // This is algebraically equivalent to GetWorldCollisionPosition0x49A68B0.
            return result;
        }
    }
}
