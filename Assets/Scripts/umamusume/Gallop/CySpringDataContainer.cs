using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    public class CySpringDataContainer : MonoBehaviour
    {
        public List<CySpringCollisionData> collisionParam;
        public List<CySpringParamDataElement> springParam;
        public List<ConnectedBoneData> ConnectedBoneList;
        public bool enableVerticalWind;
        public bool enableHorizontalWind;
        public float centerWindAngleSlow;
        public float centerWindAngleFast;
        public float verticalCycleSlow;
        public float horizontalCycleSlow;
        public float verticalAngleWidthSlow;
        public float horizontalAngleWidthSlow;
        public float verticalCycleFast;
        public float horizontalCycleFast;
        public float verticalAngleWidthFast;
        public float horizontalAngleWidthFast;
        public bool IsEnableHipMoveParam;
        public float HipMoveInfluenceDistance;
        public float HipMoveInfluenceMaxDistance;
        public bool UseCorrectScaleCalc;

        // Compatibility rigs/fixtures may still supply DynamicBones; production current
        // Gallop cloth is exclusively NativeSpring. No authored data is converted to m_Force.
        public List<DynamicBone> DynamicBones = new List<DynamicBone>();
        public NativeSpringRuntime NativeSpring { get; private set; }
        [NonSerialized] public bool NativeExternalClock;
        private readonly List<GameObject> _colliderObjects = new List<GameObject>();
        private readonly List<ISpringRestPoseNode> _restNodes = new List<ISpringRestPoseNode>();
        private Transform _characterRoot, _hip;
        private CharacterSpringWindPart _part;
        private float _legacyScale = 1f, _bodyScale = 1f, _totalScale = 1f, _collisionLegacyScale = 1f;
        private bool _isAdditive, _nativeConfigured;
        private CySpringDataContainer _mainWindContainer;
        private CySpringCollisionComponent[] _environment = Array.Empty<CySpringCollisionComponent>();
        public Func<string, Transform> OtherTargetResolver { get; set; }
        public IReadOnlyList<ISpringRestPoseNode> RestPoseNodes
        {
            get
            {
                _restNodes.Clear();
                if (NativeSpring != null && !NativeSpring.IsDisposed) _restNodes.AddRange(NativeSpring.RestPoseNodes);
                foreach (var spring in DynamicBones)
                    if (spring != null)
                        foreach (var particle in spring.Particles) if (particle.m_Transform != null) _restNodes.Add(particle);
                return _restNodes;
            }
        }

        public bool TryGetRestPoseNode(Transform transform, out ISpringRestPoseNode node)
        {
            node = null;
            if (transform == null) return false;
            if (NativeSpring != null && NativeSpring.TryGetRestPoseNode(transform, out node)) return true;
            foreach (var spring in DynamicBones)
                if (spring != null)
                    foreach (var particle in spring.Particles)
                        if (particle.m_Transform == transform) { node = particle; return true; }
            return false;
        }

        /// <summary>Call after skeleton merge, before collider/runtime binding and facial initialization.</summary>
        public void ConfigureNativeRuntime(Transform characterRoot, Transform hip, CharacterSpringWindPart part,
            float legacyScale, float bodyScale, float totalScale, bool isAdditive = false, CySpringDataContainer mainWindContainer = null)
        {
            if (NativeSpring != null && !NativeSpring.IsDisposed)
                throw new InvalidOperationException("Release the current native rig before rebinding its skeleton.");
            if (characterRoot == null) throw new ArgumentNullException(nameof(characterRoot));
            if (legacyScale <= 0f || bodyScale <= 0f || totalScale <= 0f ||
                float.IsNaN(legacyScale + bodyScale + totalScale) || float.IsInfinity(legacyScale + bodyScale + totalScale))
                throw new ArgumentOutOfRangeException(nameof(legacyScale));
            _characterRoot = characterRoot; _hip = hip; _part = part; _nativeConfigured = true;
            _legacyScale = legacyScale; _bodyScale = bodyScale; _totalScale = totalScale;
            _isAdditive = isAdditive; _mainWindContainer = mainWindContainer;
            // Head collision add-data correction0x4961469. This flag does NOT enable
            // runtime IsUpdateScale; only bust collider legacy scale is selected here.
            _collisionLegacyScale = isAdditive && mainWindContainer != null
                ? (UseCorrectScaleCalc ? 1f : bodyScale) : legacyScale;
        }

        public void ConfigureNativeCollisionScale(float legacyScale)
        {
            if (!(legacyScale > 0f) || float.IsInfinity(legacyScale)) throw new ArgumentOutOfRangeException(nameof(legacyScale));
            _collisionLegacyScale = legacyScale;
            foreach (var holder in _colliderObjects)
                if (holder != null)
                {
                    var binding = holder.GetComponent<NativeSpringColliderBinding>();
                    if (binding != null && binding.Source != null) binding.Source.LegacyScale = legacyScale;
                }
        }

        public Dictionary<string, Transform> InitiallizeCollider(Dictionary<string, Transform> bones)
        {
            if (bones == null) throw new ArgumentNullException(nameof(bones));
            ReleaseColliderObjects();
            var colliders = new Dictionary<string, Transform>(StringComparer.Ordinal);
            if (collisionParam == null) return colliders;
            foreach (var collider in collisionParam)
            {
                if (collider == null || string.IsNullOrEmpty(collider._collisionName) || collider._collisionName == "None" ||
                    string.IsNullOrEmpty(collider._targetObjectName) || collider._targetObjectName == "None" || collider._radius == 0f) continue;
                if (!_nativeConfigured && collider._isInner) continue;
                float radius = _nativeConfigured ? collider._radius : LegacyColliderRadius(collider);
                // Native Create0x495C170: alternate-character resolution only when requested
                // and supplied; unresolved bones never bind to an arbitrary sibling skeleton.
                Transform bone = null;
                if (collider._isOtherTarget && OtherTargetResolver != null) bone = OtherTargetResolver(collider._targetObjectName);
                else bones.TryGetValue(collider._targetObjectName, out bone);
                if (bone == null) continue;
                var child = new GameObject(collider._collisionName);
                _colliderObjects.Add(child);
                child.transform.SetParent(bone, false);
                child.transform.localPosition = collider._offset / _legacyScale;
                child.transform.localRotation = Quaternion.identity;
                child.transform.localScale = Vector3.one;
                colliders.Add(child.name, child.transform);
                var source = new NativeSpringCollisionSource(collider, bone, child.transform, _collisionLegacyScale);
                child.AddComponent<NativeSpringColliderBinding>().Source = source;

                // Legacy collider representation remains available for existing DynamicBone
                // chains/tests. It is not the native solver. Do NOT mutate authored radii or
                // skip inner records, nor select radius/force multipliers by object name.
                switch (collider._type)
                {
                    case CySpringCollisionData.CollisionType.Capsule:
                        var capsule = child.AddComponent<DynamicBoneCollider>();
                        Vector3 axis = (collider._offset2 - collider._offset) / _legacyScale;
                        child.transform.localPosition = (collider._offset + collider._offset2) * (.5f / _legacyScale);
                        child.transform.localRotation = axis.sqrMagnitude > 0f ? Quaternion.FromToRotation(Vector3.forward, axis) : Quaternion.identity;
                        capsule.ColliderName = collider._collisionName;
                        capsule.m_Direction = DynamicBoneColliderBase.Direction.Z;
                        capsule.m_Radius = radius / _legacyScale;
                        capsule.m_Height = axis.magnitude + 2f * capsule.m_Radius;
                        capsule.m_Bound = collider._isInner ? DynamicBoneColliderBase.Bound.Inside : DynamicBoneColliderBase.Bound.Outside;
                        break;
                    case CySpringCollisionData.CollisionType.Sphere:
                        var sphere = child.AddComponent<DynamicBoneCollider>();
                        sphere.ColliderName = collider._collisionName;
                        sphere.m_Radius = radius / _legacyScale;
                        sphere.m_Height = _nativeConfigured ? 0f : collider._distance;
                        sphere.m_Bound = collider._isInner ? DynamicBoneColliderBase.Bound.Inside : DynamicBoneColliderBase.Bound.Outside;
                        break;
                    case CySpringCollisionData.CollisionType.Plane:
                        // Native SetTransform0x495CD90 -> SetPositionAndRotation0x5D64650.
                        if (_nativeConfigured)
                            child.transform.SetPositionAndRotation(collider._normal * collider._distance,
                                Quaternion.FromToRotation(Vector3.forward, collider._normal));
                        var plane = child.AddComponent<DynamicBonePlaneCollider>();
                        plane.ColliderName = collider._collisionName;
                        if (_nativeConfigured) plane.m_Direction = DynamicBoneColliderBase.Direction.Z;
                        plane.m_Bound = DynamicBoneColliderBase.Bound.Outside;
                        break;
                }
            }
            return colliders;
        }

        private static float LegacyColliderRadius(CySpringCollisionData collider)
        {
            // Existing viewer-only tuning, isolated behind the explicit unconfigured legacy
            // backend. Unlike the old implementation, repeated loads never mutate authoring.
            string name = collider._collisionName;
            float multiplier = name == "Col_B_Hip_Tail" ? 1.01f : name == "Col_B_Chest_Tail" ? 1.11f :
                name.Contains("Col_B_Hip_Skirt") ? .8f : name == "Col_Elbow_R_Hair" || name == "Col_Elbow_L_Hair" ? .3f : .9f;
            return collider._radius * multiplier;
        }

        public void InitializePhysics(Dictionary<string, Transform> bones, Dictionary<string, Transform> colliders)
        {
            if (bones == null) throw new ArgumentNullException(nameof(bones));
            if (NativeExternalClock) throw new InvalidOperationException("Release the character spring clock before replacing its rig.");
            NativeSpring?.Dispose();
            if (!_nativeConfigured)
            {
                // Legacy normal/mini loaders still initialize before merging their skeleton.
                // They retain their existing backend until main explicitly opts this container
                // into the native path with ConfigureNativeRuntime after merge.
                InitializeLegacyPhysics(bones, colliders);
                return;
            }
            var sources = new List<NativeSpringCollisionSource>();
            if (colliders != null)
                foreach (var item in colliders)
                {
                    if (item.Value == null) continue;
                    var binding = item.Value.GetComponent<NativeSpringColliderBinding>();
                    if (binding != null && binding.Source != null) sources.Add(binding.Source);
                }
            // Default is for standalone/synthetic containers. Main production binds the exact
            // character root+scales/part before reaching this entry, after MergeModel.
            Transform root = _characterRoot != null ? _characterRoot : transform;
            NativeSpring = new NativeSpringRuntime(this, root, _hip, _part, _legacyScale, _bodyScale,
                _totalScale, _isAdditive, _mainWindContainer, bones, sources);
            NativeSpring.ApplyEnvironment(_environment);
        }

        private void InitializeLegacyPhysics(Dictionary<string, Transform> bones, Dictionary<string, Transform> colliders)
        {
            // Quarantined compatibility backend for callers that have not opted into the
            // post-merge Gallop path. These historic DynamicBone settings are NOT native
            // equivalents and are never used by NativeSpringRuntime.
            foreach (var previous in DynamicBones)
                if (previous != null)
                {
                    previous.enabled = false;
                    if (Application.isPlaying) Destroy(previous); else DestroyImmediate(previous);
                }
            DynamicBones.Clear();
            if (springParam == null) return;
            string legacyName = gameObject.name.ToLowerInvariant();
            bool tail = legacyName.Contains("tail"), hairObject = !tail && legacyName.Contains("chr");
            foreach (var param in springParam)
            {
                if (param == null || !bones.TryGetValue(param._boneName, out var bone) || bone == null) continue;
                bool ear = hairObject && param._boneName.ToLowerInvariant().Contains("ear");
                var spring = bone.gameObject.AddComponent<DynamicBone>();
                spring.m_Root = bone;
                spring.m_LimitAngel_Min = param._limitAngleMin; spring.m_LimitAngel_Max = param._limitAngleMax;
                if (tail)
                {
                    spring.m_Damping=.05f; spring.m_Elasticity=.2f; spring.m_Stiffness=.1f; spring.m_Inert=.5f; spring.m_Radius=.02f;
                    spring.m_ElasticityDistrib=new AnimationCurve(new Keyframe(0,1.6f),new Keyframe(0,1.5f),new Keyframe(.45f,.5f),new Keyframe(1,.35f));
                    spring.m_StiffnessDistrib=new AnimationCurve(new Keyframe(0,1.8f),new Keyframe(.15f,1.6f),new Keyframe(.45f,.55f),new Keyframe(1,.3f));
                }
                else if (ear)
                {
                    spring.m_Damping=.15f; spring.m_Elasticity=.35f; spring.m_Stiffness=.7f; spring.m_Inert=0; spring.m_Radius=.03f;
                    spring.m_Force=new Vector3(0,-.0005f,0);
                    spring.m_DampingDistrib=AnimationCurve.Linear(0,1,1,1);
                    spring.m_ElasticityDistrib=new AnimationCurve(new Keyframe(0,.4f),new Keyframe(.3f,.7f),new Keyframe(1,1));
                    spring.m_StiffnessDistrib=new AnimationCurve(new Keyframe(0,1),new Keyframe(.3f,.9f),new Keyframe(1,.65f));
                    spring.m_RadiusDistrib=AnimationCurve.Linear(0,.8f,1,1.2f);
                }
                else
                {
                    spring.m_Damping=hairObject ? .3f : .15f;
                    spring.m_Elasticity=Mathf.Clamp01(50f/param._dragForce);
                    spring.m_Stiffness=Mathf.Clamp01(100f/param._stiffnessForce);
                    spring.m_Inert=1f-param.MoveSpringApplyRate;
                    spring.m_Radius=param._collisionRadius*(hairObject ? .9f : .8f);
                }
                spring.SetupParticles(); DynamicBones.Add(spring);
                BindLegacyCollisions(spring.Particles[0],param._collisionNameList,colliders);
                if (param._childElements == null) continue;
                foreach (var child in param._childElements)
                {
                    if (child == null) continue;
                    var particle=spring.Particles.Find(p=>p.m_Transform!=null&&p.m_Transform.name==child._boneName);
                    if (particle == null) continue;
                    particle.m_LimitAngel_Min=child._limitAngleMin;particle.m_LimitAngel_Max=child._limitAngleMax;
                    BindLegacyCollisions(particle,child._collisionNameList,colliders);
                }
            }
        }

        private static void BindLegacyCollisions(DynamicBone.Particle particle, List<string> names, Dictionary<string,Transform> colliders)
        {
            if (names == null || colliders == null) return;
            foreach (string name in names)
                if (colliders.TryGetValue(name,out var holder) && holder!=null)
                {
                    var collider=holder.GetComponent<DynamicBoneColliderBase>();
                    if (collider!=null) particle.m_Colliders.Add(collider);
                }
        }

        public void ApplyEnvironmentCollisions(IEnumerable<CySpringCollisionComponent> components)
        {
            _environment = components != null ? new List<CySpringCollisionComponent>(components).ToArray() : Array.Empty<CySpringCollisionComponent>();
            NativeSpring?.ApplyEnvironment(_environment);
        }

        public void UpdateNativeScale(float legacyScale, float bodyScale, float totalScale)
        {
            NativeSpring?.UpdateScale(legacyScale, bodyScale, totalScale);
            _legacyScale = legacyScale; _bodyScale = bodyScale; _totalScale = totalScale;
            ConfigureNativeCollisionScale(_isAdditive && _mainWindContainer != null ? (UseCorrectScaleCalc ? 1f : bodyScale) : legacyScale);
        }

        public void EnablePhysics(bool isOn)
        {
            NativeSpring?.SetPhysicsEnabled(isOn);
            foreach (var spring in DynamicBones) if (spring != null) spring.enabled = isOn;
        }

        public void ResetPhysics()
        {
            if (NativeSpring != null && !NativeSpring.NonReset) NativeSpring.RebaseHistory(true);
            foreach (var spring in DynamicBones) if (spring != null) spring.ResetParticlesPosition();
        }

        public void ReleaseNativeRuntime()
        {
            if (NativeExternalClock) throw new InvalidOperationException("Release the character spring owner before disposing its rig.");
            NativeSpring?.Dispose(); NativeSpring = null; _restNodes.Clear();
        }

        private void ReleaseColliderObjects()
        {
            foreach (var obj in _colliderObjects)
                if (obj != null)
                {
                    obj.SetActive(false);
                    if (Application.isPlaying) Destroy(obj); else DestroyImmediate(obj);
                }
            _colliderObjects.Clear();
        }

        private void OnDestroy()
        {
            NativeSpring?.Dispose(); NativeSpring = null; ReleaseColliderObjects();
        }
    }
}
