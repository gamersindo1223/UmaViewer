using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live
{
    [RequireComponent(typeof(CustomProjector))]
    public sealed class LightProjection : MonoBehaviour
    {
        public enum ProjectionType { Normal = 0, Animation = 1 }
        [SerializeField] private ProjectionType _projectionType = default;
        private CustomProjector _projector;
        public ProjectionType ProjectionTypeValue => _projectionType;
        public bool IsAnimationProjection => _projectionType == ProjectionType.Animation;
        public CustomProjector Projector => _projector != null ? _projector : (_projector = GetComponent<CustomProjector>());
        public Transform CacheTransform => transform;
        public Material Material => Projector != null ? Projector.MaterialProperty : null;
        public bool IsEnable { get => Projector != null && Projector.enabled; set { if (Projector != null) Projector.enabled = value; } }
        public float FarClipPlane { set { Projector.FarClipPlane = value; } }
        public float NearClipPlane { set { Projector.NearClipPlane = value; } }
        public bool Orthographic { set { Projector.OrthoGraphic = value; } }
        public float OrthographicSize { set { Projector.OrthoGraphicSize = value; } }
        public float FieldOfView { set { Projector.FieldOfView = value; } }
        public int IgnoreLayer { set { Projector.IgnoreLayerProperty = value; } }
        // Native0x4D7F6A0 clones projector material once. Session/CustomProjector coordinate
        // that ownership instead of nested independent clones; both teardown paths are idempotent.
        public void Initialize() { Projector?.AcquireRuntimeMaterial(); }
    }
}
