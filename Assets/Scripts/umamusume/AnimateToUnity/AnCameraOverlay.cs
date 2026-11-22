using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AnimateToUnity
{
    /// <summary>Camera-scoped UI draws; native orthographic depth without changing the cut camera or project layers.</summary>
    public sealed class AnCameraOverlay : IDisposable
    {
        readonly struct Draw
        {
            public readonly Mesh Mesh;
            public readonly Material Material;
            public readonly Matrix4x4 Matrix;
            public readonly MaterialPropertyBlock Properties;
            public readonly int Layer, Order, Index, Submesh;
            public readonly Renderer Renderer;
            public Draw(Mesh mesh, Material material, Matrix4x4 matrix, MaterialPropertyBlock properties, int layer, int order, int index)
            { Mesh = mesh; Material = material; Matrix = matrix; Properties = properties; Layer = layer; Order = order; Index = index; Renderer = null; Submesh = 0; }
            public Draw(Renderer renderer, Material material, int submesh, int layer, int order, int index)
            { Renderer = renderer; Material = material; Submesh = submesh; Layer = layer; Order = order; Index = index; Mesh = null; Matrix = Matrix4x4.identity; Properties = null; }
        }
        readonly Camera target;
        readonly List<Draw> draws = new List<Draw>();
        List<ScriptableRendererFeature> features;
        AnOverlayFeature feature;
        bool disposed;
        public Camera ProjectionCamera { get; }
        public bool Visible { get; set; }
        public float PixelsToWorld { get; private set; }
        static readonly PropertyInfo FeaturesProperty = typeof(ScriptableRenderer).GetProperty("rendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic);

        public AnCameraOverlay(Camera target, AnNativeUiCameraSettings settings)
        {
            this.target = target != null ? target : throw new ArgumentNullException(nameof(target));
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            var renderer = target.GetUniversalAdditionalCameraData().scriptableRenderer;
            features = renderer != null ? FeaturesProperty?.GetValue(renderer) as List<ScriptableRendererFeature> : null;
            if (features == null) throw new NotSupportedException("Native Flash composition needs the URP runtime renderer feature list.");
            ProjectionCamera = new GameObject("Owned native Flash projection", typeof(Camera)).GetComponent<Camera>();
            ProjectionCamera.gameObject.hideFlags = HideFlags.HideAndDontSave;
            ProjectionCamera.enabled = false; ProjectionCamera.orthographic = true;
            ProjectionCamera.orthographicSize = settings.OrthographicSize;
            ProjectionCamera.nearClipPlane = settings.Near; ProjectionCamera.farClipPlane = settings.Far;
            ProjectionCamera.cullingMask = settings.CullingMask;
            ProjectionCamera.transform.SetPositionAndRotation(settings.LocalPosition, settings.LocalRotation);
            try
            {
                EnsureInstalled();
                RenderPipelineManager.beginCameraRendering += BeginCameraRendering;
            }
            catch { Dispose(); throw; }
        }
        void BeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (!disposed && camera == target) EnsureInstalled();
        }
        void EnsureInstalled()
        {
            var renderer = target.GetUniversalAdditionalCameraData().scriptableRenderer;
            var current = renderer != null ? FeaturesProperty?.GetValue(renderer) as List<ScriptableRendererFeature> : null;
            if (current == null) throw new NotSupportedException("Native Flash composition needs the URP runtime renderer feature list.");
            if (ReferenceEquals(features, current) && feature != null && feature.IsBoundTo(this) && current.Contains(feature)) return;
            // URP 14 CreatePipeline destroys even a renderer obtained before the first frame.
            // beginCameraRendering runs after that creation, before feature enumeration. Keep
            // Flash clocks/draws/projection with this owner; never resurrect a disposed pass.
            DetachFeature();
            features = current;
            try
            {
                feature = ScriptableObject.CreateInstance<AnOverlayFeature>();
                feature.hideFlags = HideFlags.HideAndDontSave; feature.name = "Owned native Flash composition";
                feature.Bind(this); features.Add(feature);
            }
            catch { DetachFeature(); throw; }
        }
        void DetachFeature()
        {
            if (feature != null) { features?.Remove(feature); feature.Dispose(); AnBannerText.Destroy(feature); }
            feature = null; features = null;
        }
        static void SetProjection(CommandBuffer cmd, Camera camera)
        {
            // URP 14 ScriptableRenderer.SetCameraMatrices:156–163 passes the raw
            // projection: SetViewProjectionMatrices performs the GPU conversion.
            // Pre-conversion flips render-texture UI twice (and changes depth twice).
            cmd.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
        }
        public void BeginFrame(Vector2 reference)
        {
            if (disposed) throw new ObjectDisposedException(nameof(AnCameraOverlay));
            if (!(reference.x > 0) || !(reference.y > 0)) throw new ArgumentOutOfRangeException(nameof(reference));
            ProjectionCamera.aspect = target.aspect;
            float height = ProjectionCamera.orthographicSize * 2;
            PixelsToWorld = Mathf.Min(height / reference.y, height * target.aspect / reference.x);
            draws.Clear();
        }
        public void Add(Mesh mesh, Material material, Matrix4x4 matrix, int sortingLayer, int sortingOrder, MaterialPropertyBlock properties = null)
        {
            if (mesh == null || material == null || mesh.vertexCount == 0) return;
            draws.Add(new Draw(mesh, material, matrix, properties, SortingLayer.GetLayerValueFromID(sortingLayer), sortingOrder, draws.Count));
        }
        public void Add(MeshRenderer renderer, Mesh mesh, MaterialPropertyBlock properties)
        {
            if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy) return;
            renderer.GetPropertyBlock(properties);
            Add(mesh, renderer.sharedMaterial, renderer.localToWorldMatrix, renderer.sortingLayerID, renderer.sortingOrder, properties);
        }
        // TextMesh owns its generated glyph mesh internally; DrawRenderer retains native
        // glyph geometry/property blocks without making an approximate text quad.
        public void Add(Renderer renderer)
        {
            if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy) return;
            var materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
                if (materials[i] != null)
                    draws.Add(new Draw(renderer, materials[i], i, SortingLayer.GetLayerValueFromID(renderer.sortingLayerID), renderer.sortingOrder, draws.Count));
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; Visible = false; draws.Clear();
            RenderPipelineManager.beginCameraRendering -= BeginCameraRendering;
            DetachFeature();
            if (ProjectionCamera != null) AnBannerText.Destroy(ProjectionCamera.gameObject);
        }

        // Runtime instance only: like the gacha film feature, this never edits renderer assets.
        sealed class AnOverlayFeature : ScriptableRendererFeature
        {
            AnCameraOverlay owner;
            OverlayPass pass;
            public void Bind(AnCameraOverlay value) { owner = value; Create(); }
            public bool IsBoundTo(AnCameraOverlay value) => ReferenceEquals(owner, value) && pass != null;
            public override void Create() { pass?.Dispose(); pass = null; if (owner != null) pass = new OverlayPass(owner); }
            bool Applies(Camera camera) => owner != null && pass != null && owner.Visible && owner.target == camera;
            public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
            { if (Applies(data.cameraData.camera)) renderer.EnqueuePass(pass); }
            public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
            { if (Applies(data.cameraData.camera)) pass.Renderer = renderer; }
            protected override void Dispose(bool disposing) { pass?.Dispose(); pass = null; owner = null; }
        }
        sealed class OverlayPass : ScriptableRenderPass, IDisposable
        {
            readonly AnCameraOverlay owner;
            RTHandle stencil;
            public ScriptableRenderer Renderer;
            public OverlayPass(AnCameraOverlay owner)
            {
                this.owner = owner;
                // Native UICamera composes after Chara3dCamera; do not film-grade the comments.
                renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                var cmd = CommandBufferPool.Get("Native Flash/UI composition");
                try
                {
                    // URP's post pass swaps its camera color buffer at execution time.
                    // Resolve it HERE, not in SetupRenderPasses/OnCameraSetup (which would
                    // draw into the pre-post buffer and silently lose the entire overlay).
                    var source = Renderer.cameraColorTargetHandle;
                    var descriptor = source.rt != null ? source.rt.descriptor : data.cameraData.cameraTargetDescriptor;
                    descriptor.graphicsFormat = GraphicsFormat.None;
                    descriptor.depthStencilFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil);
                    descriptor.useMipMap = descriptor.autoGenerateMips = false;
                    RenderingUtils.ReAllocateIfNeeded(ref stencil, descriptor, FilterMode.Point, TextureWrapMode.Clamp, name: "Owned Flash stencil");
                    CoreUtils.SetRenderTarget(cmd, source, stencil, ClearFlag.Depth | ClearFlag.Stencil, Color.clear);
                    var camera = owner.ProjectionCamera;
                    SetProjection(cmd, camera);
                    owner.draws.Sort((a, b) => a.Layer != b.Layer ? a.Layer.CompareTo(b.Layer)
                        : a.Order != b.Order ? a.Order.CompareTo(b.Order) : a.Index.CompareTo(b.Index));
                    foreach (var draw in owner.draws)
                    {
                        if (draw.Renderer != null) cmd.DrawRenderer(draw.Renderer, draw.Material, draw.Submesh, -1);
                        else cmd.DrawMesh(draw.Mesh, draw.Matrix, draw.Material, 0, -1, draw.Properties);
                    }
                    cmd.SetViewProjectionMatrices(data.cameraData.GetViewMatrix(), data.cameraData.GetProjectionMatrix());
                    CoreUtils.SetRenderTarget(cmd, source, Renderer.cameraDepthTargetHandle, ClearFlag.None, Color.clear);
                    context.ExecuteCommandBuffer(cmd);
                }
                finally { CommandBufferPool.Release(cmd); }
            }
            public void Dispose() { stencil?.Release(); stencil = null; }
        }
    }
}
