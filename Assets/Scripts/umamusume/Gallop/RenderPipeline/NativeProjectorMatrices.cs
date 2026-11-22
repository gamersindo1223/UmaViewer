using System;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    public enum ProjectedContentType { Normal = 0, MirrorBall = 1 }
    public enum ProjectedCutoffType { Invalid = -1, UnSupport = 0, UnSupportButDraw = 1, DiscardSrcTexA = 2, DiscardSrcTexB = 3, AlphaBlend = 4, AlphaBlendSrcTexR = 5 }

    public readonly struct NativeProjectorMatrices
    {
        public readonly Matrix4x4 Frustum, Projection, Distance, Clipping;
        public NativeProjectorMatrices(bool orthographic, float size, float near, float far,
            float fieldOfView, float aspect, Vector3 position, Quaternion rotation)
        {
            if (!(far > near) || !(aspect > 0f) || (orthographic && !(size > 0f)) || (!orthographic && !(near > 0f)))
                throw new ArgumentException("Invalid authored projector frustum.");
            // CalculationProjectionMatrix0x51277B0 / SetupProjectorMatrix0x5127980.
            // Projector TRS deliberately excludes transform scale; mirror-ball scale is a shader input.
            Matrix4x4 projection = orthographic
                ? Matrix4x4.Ortho(-size * aspect, size * aspect, -size, size, near, far)
                : Matrix4x4.Perspective(fieldOfView, aspect, near, far);
            Matrix4x4 view = Matrix4x4.TRS(position, rotation, Vector3.one).inverse;
            Matrix4x4 flip = Matrix4x4.Scale(new Vector3(1, 1, -1));
            Projection = Matrix4x4.Translate(new Vector3(0.5f, 0.5f, 0)) * projection * flip
                * Matrix4x4.Scale(new Vector3(0.5f, 0.5f, 1)) * view;
            var selector = Matrix4x4.identity;
            selector.m00 = 0; selector.m01 = 0; selector.m02 = 1;
            Distance = selector * Matrix4x4.Scale(Vector3.one / far) * view;
            Clipping = selector * Matrix4x4.Scale(Vector3.one / (far - near))
                * Matrix4x4.Translate(Vector3.one * -near) * view;
            Frustum = projection * flip * view;
        }
    }

    public interface ILiveProjector
    {
        Component Component { get; }
        Material MaterialProperty { get; set; }
        bool IsActiveAndEnabled { get; set; }
        LayerMask IgnoreLayerProperty { get; set; }
        bool OverrideIgnoreLayer { get; set; }
        LayerMask OverrideLayerMask { get; set; }
        bool BacksideOff { get; set; }
        bool CharacterOnly { get; set; }
        bool SupportsCutoff { get; }
        ProjectedContentType ContentType { get; }
        Action OnPreRender { get; set; }
        Action OnPostRender { get; set; }
        NativeProjectorMatrices Matrices();
        void PublishProperties(float time);
        Material AcquireRuntimeMaterial();
        void ReleaseRuntimeMaterial();
    }
}
