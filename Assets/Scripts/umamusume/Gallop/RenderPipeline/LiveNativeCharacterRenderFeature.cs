using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UrpDrawObjectsPass = UnityEngine.Rendering.Universal.Internal.DrawObjectsPass;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// October Gallop ordinary-scene submission for the session's dedicated URP14 renderer.
    /// Despite the historical name, this replaces ordinary stage/prop/character submission;
    /// it is NOT an additional Outline overlay on top of URP's ordinary forward draw.
    /// Main must create the dedicated renderer with both ordinary layer masks zero and depth
    /// priming disabled. Shadow passes and copied camera depth remain URP-owned. No assets,
    /// renderer/material masks, shader states, camera identities or global settings are changed.
    /// </summary>
    public sealed class LiveNativeCharacterRenderFeature : ScriptableRendererFeature
    {
        // Matching October GameAssembly_dump.dll, GallopRenderer.ctor0x512F1D0:
        // 0x512F66D/0x512F696 -> opaque250; 0x512F882/0x512F8AB -> transparent450.
        public const int NativeOpaqueEvent = 250;
        public const int NativeTransparentEvent = 450;
        // CameraData TDI31303 RENDERING_LAYER_MASK_DEFAULT; ctor0x50C6850.
        public const uint NativeDefaultRenderingLayerMask = 1;
        // BoldOutlineRenderer.SetEnable0x3DD6274 reserves a custom callback at250.
        public const int NativeBoldOutlineEvent = 250;

        public enum DrawGroup { Default, Forward, BoldOutline }

        // RenderUtils.cctor0x50D8D30, stores0x50D9116 and0x50D917C..0x50D91F4.
        // Each array is ONE DrawRenderers first-supported-pass list, not a loop of draws!
        // In particular, a shader with UniversalForward does NOT also draw Outline. Native
        // installed GallopRendererData contains no standalone RenderObjects/Outline feature.
        // The viewer's old UmaCharacter/Event300 feature is not native scheduling evidence.
        public static readonly IReadOnlyList<string> DefaultLightModes = Array.AsReadOnly(new[] { "SRPDefaultUnlit" });
        public static readonly IReadOnlyList<string> ForwardLightModes = Array.AsReadOnly(new[]
        { "PreUniversalForward", "UniversalForward", "AfterUniversalForward", "UniversalForwardOnly", "Outline" });
        public static readonly IReadOnlyList<string> BoldOutlineLightModes = Array.AsReadOnly(new[] { "BoldOutline" });

        // CreateInstance may first touch this type inside Unity's serialization constructor.
        // Keep native shader calls behind render-time access, including cold helper calls.
        static List<ShaderTagId> DefaultTags => ShaderBindings.DefaultTags;
        static List<ShaderTagId> ForwardTags => ShaderBindings.ForwardTags;
        static List<ShaderTagId> BoldTags => ShaderBindings.BoldTags;
        static int DrawDataId => ShaderBindings.DrawDataId;
        static int ScaleBiasId => ShaderBindings.ScaleBiasId;
        static class ShaderBindings
        {
            internal static readonly List<ShaderTagId> DefaultTags = Tags(DefaultLightModes);
            internal static readonly List<ShaderTagId> ForwardTags = Tags(ForwardLightModes);
            internal static readonly List<ShaderTagId> BoldTags = Tags(BoldOutlineLightModes);
            internal static readonly int DrawDataId = Shader.PropertyToID("_DrawObjectPassData");
            internal static readonly int ScaleBiasId = Shader.PropertyToID("_ScaleBiasRt");
            static ShaderBindings() { } // Prevent beforefieldinit from moving Unity calls into feature construction.
        }
        static readonly FieldInfo QueueField = typeof(ScriptableRenderer).GetField("m_ActiveRenderPassQueue", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo OpaqueField = typeof(UniversalRenderer).GetField("m_RenderOpaqueForwardPass", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo TransparentField = typeof(UniversalRenderer).GetField("m_RenderTransparentForwardPass", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly Type DepthOnlyPassType = typeof(UniversalRenderer).Assembly.GetType("UnityEngine.Rendering.Universal.Internal.DepthOnlyPass");
        static readonly Type DepthNormalOnlyPassType = typeof(UniversalRenderer).Assembly.GetType("UnityEngine.Rendering.Universal.Internal.DepthNormalOnlyPass");
        static readonly FieldInfo ModeField = typeof(UniversalRenderer).GetField("m_RenderingMode", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo FilterField = typeof(UrpDrawObjectsPass).GetField("m_FilteringSettings", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>
        /// Explicit per-camera native state. Camera layer culling comes from this camera's
        /// CullingResults; RenderingLayerMask is the distinct native CameraData field+D0.
        /// Native DrawObjectsPass.Setup0x510E480 rejects SkipDrawObjects and copies+D0.
        /// GallopRenderer.Setup0x512DCF0 selects a different owner for UI/simple mirrors.
        /// No quality-, name-, camera-depth-, or Camera.main-based inference is performed.
        /// </summary>
        public sealed class CameraContext
        {
            public uint RenderingLayerMask { get; }
            public bool SkipDrawObjects { get; }
            public bool IsUiRendering { get; }
            public bool IsSimpleMirror { get; }
            public BoldOutlineContext BoldOutline { get; }
            public bool DrawOrdinary => !SkipDrawObjects && !IsUiRendering && !IsSimpleMirror;
            public CameraContext(uint renderingLayerMask, bool skipDrawObjects = false,
                bool isUiRendering = false, bool isSimpleMirror = false, BoldOutlineContext boldOutline = null)
            {
                RenderingLayerMask = renderingLayerMask; SkipDrawObjects = skipDrawObjects;
                IsUiRendering = isUiRendering; IsSimpleMirror = isSimpleMirror; BoldOutline = boldOutline;
            }
        }

        /// <summary>
        /// Non-null explicitly reserves the native mini-character BoldOutline callback.
        /// Prepare updates the explicitly owned MiniModelController widths (native0x3DD5BA0).
        /// AfterDraw, when supplied, owns the separately decoded native blur/resolve work.
        /// Merely having a BoldOutline pass in a material never activates this callback.
        /// There are no mirror/projector/shadow/custom-pass catch-all callbacks here.
        /// </summary>
        public sealed class BoldOutlineContext
        {
            public Action<Camera> Prepare { get; }
            public Action<CommandBuffer, Camera, RTHandle, RTHandle> AfterDraw { get; }
            public BoldOutlineContext(Action<Camera> prepare,
                Action<CommandBuffer, Camera, RTHandle, RTHandle> afterDraw = null)
            {
                Prepare = prepare ?? throw new ArgumentNullException(nameof(prepare));
                AfterDraw = afterDraw;
            }
        }

        // These are submitted engine draw groups, NOT a claim about visible pixels or pass
        // execution counts. GPU tests inspect real rendered output independently.
        public readonly struct DrawSubmission
        {
            public readonly DrawGroup Group;
            public readonly bool Opaque;
            public readonly int Event;
            public readonly uint RenderingLayerMask;
            public readonly SortingCriteria Sorting;
            internal DrawSubmission(DrawGroup group, bool opaque, int evt, uint mask, SortingCriteria sorting)
            { Group = group; Opaque = opaque; Event = evt; RenderingLayerMask = mask; Sorting = sorting; }
        }

        LiveCameraPostRegistry registry;
        Func<Camera, CameraContext> resolveContext;
        readonly Dictionary<Camera, CameraWork> cameras = new Dictionary<Camera, CameraWork>();
        public LiveCameraPostRegistry Registry => registry;

        public void Bind(LiveCameraPostRegistry value, Func<Camera, CameraContext> context)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            if (value.IsDisposed) throw new ObjectDisposedException(nameof(LiveCameraPostRegistry));
            if (context == null) throw new ArgumentNullException(nameof(context));
            DisposePasses(); registry = value; resolveContext = context;
        }
        public void Unbind() { DisposePasses(); registry = null; resolveContext = null; }
        public override void Create() => DisposePasses();
        // URP destroys/recreates renderer resources while retaining feature ScriptableObjects.
        // Durable session identity belongs to Bind/Unbind, NOT renderer Dispose/Create.
        protected override void Dispose(bool disposing) => DisposePasses();
        void OnDestroy() => Unbind();
        void DisposePasses()
        {
            foreach (var work in cameras.Values) work.Dispose();
            cameras.Clear();
        }
        void Release(CameraWork work)
        {
            if (cameras.TryGetValue(work.Camera, out var found) && ReferenceEquals(found, work)) cameras.Remove(work.Camera);
            work.Dispose();
        }
        public bool TryGetContext(Camera camera, out CameraContext context)
        {
            context = null;
            if (resolveContext == null || registry == null || !registry.TryGet(camera, out var state)
                || state.Released || !IsSceneRole(state.Role)) return false;
            context = resolveContext(camera);
            return context != null;
        }
        static bool IsSceneRole(LivePostCameraRole role) => role == LivePostCameraRole.Main
            || role == LivePostCameraRole.Inset || role == LivePostCameraRole.Monitor || role == LivePostCameraRole.Mirror
            || role == LivePostCameraRole.Transparent;
        bool Alive(CameraWork work) => !work.Released && work.Camera != null && registry != null
            && registry.TryGet(work.Camera, out var state) && ReferenceEquals(state, work.State);

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            var camera = data.cameraData.camera;
            if (data.cameraData.cameraType != CameraType.Game || !TryGetContext(camera, out var context))
            {
                // A provider may withdraw this camera between renders (including a native
                // oracle draw in tests). Never reuse last render's context during Setup.
                if (camera != null && cameras.TryGetValue(camera, out var stale)) Release(stale);
                return;
            }
            var state = registry.State(camera);
            if (!cameras.TryGetValue(camera, out var work) || work.Released || !ReferenceEquals(work.State, state))
            {
                work?.Dispose(); work = new CameraWork(this, camera, state); cameras[camera] = work;
            }
            work.Context = context; work.Submissions.Clear(); work.Color = work.Depth = null;
            if (!context.DrawOrdinary && context.BoldOutline == null) return;
            ValidateRenderer(renderer);
            if (camera.stereoEnabled || data.cameraData.cameraTargetDescriptor.dimension != TextureDimension.Tex2D)
                throw new NotSupportedException("Native character scheduler requires an explicitly supported non-XR2D source camera.");
            if (data.cameraData.antialiasing == AntialiasingMode.TemporalAntiAliasing)
                throw new NotSupportedException("Native character scheduling has no decoded temporal jitter/history contract.");
            if (context.BoldOutline != null) renderer.EnqueuePass(work.Bold);
            if (context.DrawOrdinary) { renderer.EnqueuePass(work.Opaque); renderer.EnqueuePass(work.Transparent); }
        }

        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
        {
            if (!cameras.TryGetValue(data.cameraData.camera, out var work) || !Alive(work) || work.Context == null
                || (!work.Context.DrawOrdinary && work.Context.BoldOutline == null)) return;
            ValidateRenderer(renderer);
            work.Color = renderer.cameraColorTargetHandle; work.Depth = renderer.cameraDepthTargetHandle;
            if (work.Color == null || work.Depth == null) throw new InvalidOperationException("Native scene draws require the camera's color AND depth attachments.");
            var queue = (List<ScriptableRenderPass>)QueueField.GetValue(renderer);
            for (int i = 0; i < queue.Count; i++)
            {
                var passType = queue[i].GetType();
                if (ReferenceEquals(passType, DepthOnlyPassType) || ReferenceEquals(passType, DepthNormalOnlyPassType))
                    throw new NotSupportedException("The dedicated native renderer uses copied camera depth. An empty URP depth/normal prepass is not a native depth oracle; disable forced early depth/normals or supply its separate native owner.");
            }
            if (work.Context.DrawOrdinary)
            {
                // URP adds its built-in passes AFTER feature.AddRenderPasses. Keep the native
                // groups at the actual forward slots (after transparent shadow settings),
                // not at event+1/AfterOpaques. Stable sorting preserves same-event order.
                // We move only our own passes; built-in slots were explicitly made empty by main.
                PlaceBefore(queue, work.Opaque, (ScriptableRenderPass)OpaqueField.GetValue(renderer));
                PlaceBefore(queue, work.Transparent, (ScriptableRenderPass)TransparentField.GetValue(renderer));
            }
        }

        static readonly FieldInfo[] OrdinaryPassFields = { OpaqueField, TransparentField };
        /// <summary>Read-only guard for the session-owned renderer's construction contract.</summary>
        public static void ValidateRenderer(ScriptableRenderer renderer)
        {
            if (!(renderer is UniversalRenderer universal) || QueueField == null || OpaqueField == null
                || TransparentField == null || ModeField == null || FilterField == null)
                throw new NotSupportedException("Native scene scheduling requires the verified URP14 UniversalRenderer layout.");
            if (universal.depthPrimingMode != DepthPrimingMode.Disabled || (RenderingMode)ModeField.GetValue(renderer) != RenderingMode.Forward)
                throw new NotSupportedException("Native scene scheduling requires Forward rendering with depth priming disabled; no Equal-depth state substitution is permitted.");
            foreach (var field in OrdinaryPassFields)
            {
                var pass = field.GetValue(renderer);
                if (pass == null || ((FilteringSettings)FilterField.GetValue(pass)).layerMask != 0)
                    throw new InvalidOperationException("Set BOTH dedicated ordinary renderer-data layer masks to0 BEFORE constructing the renderer. Otherwise native groups would duplicate URP forward draws.");
            }
        }
        static void PlaceBefore(List<ScriptableRenderPass> queue, ScriptableRenderPass own, ScriptableRenderPass anchor)
        {
            int ownCount = 0, anchorCount = 0;
            if (queue != null)
                foreach (var pass in queue) { if (ReferenceEquals(pass, own)) ownCount++; if (ReferenceEquals(pass, anchor)) anchorCount++; }
            if (anchor == null || ownCount != 1 || anchorCount != 1)
                throw new NotSupportedException("The dedicated renderer has no unique native forward insertion slot.");
            if (anchor.renderPassEvent != own.renderPassEvent)
                throw new NotSupportedException("The renderer's forward event differs from matching October native scheduling.");
            queue.Remove(own); queue.Insert(queue.IndexOf(anchor), own);
        }
        public bool TryGetLastSubmissions(Camera camera, out IReadOnlyList<DrawSubmission> submissions)
        {
            submissions = null;
            if (camera == null || !cameras.TryGetValue(camera, out var work) || !Alive(work)) return false;
            submissions = work.ReadOnlySubmissions; return true;
        }
        public static FilteringSettings NativeFilter(bool opaque, uint renderingLayerMask)
            => new FilteringSettings(opaque ? RenderQueueRange.opaque : RenderQueueRange.transparent, -1, renderingLayerMask);
        public static DrawingSettings NativeDrawingSettings(DrawGroup group, ref RenderingData data, SortingCriteria sorting)
        {
            var tags = group == DrawGroup.Default ? DefaultTags : group == DrawGroup.Forward ? ForwardTags
                : group == DrawGroup.BoldOutline ? BoldTags : throw new ArgumentOutOfRangeException(nameof(group));
            // Matching CreateDrawingSettings0x5BB3360 / RenderUtils0x50D5330 preserves
            // perObjectData, main light index, batching and instancing from THIS camera.
            return RenderingUtils.CreateDrawingSettings(tags, ref data, sorting);
        }
        static List<ShaderTagId> Tags(IReadOnlyList<string> modes)
        {
            var tags = new List<ShaderTagId>(modes.Count);
            for (int i = 0; i < modes.Count; i++) tags.Add(new ShaderTagId(modes[i]));
            return tags;
        }
        static Rect Viewport(CameraWork work, RenderTextureDescriptor descriptor)
        {
            // Gallop writes camera.pixelRect. URP's intermediate RTHandle is already cropped
            // to the logical camera viewport; its backing allocation can be larger. Do not
            // repeat the camera's nonzero output offset inside that cropped intermediate.
            if (work.Color.rt == null || work.Color.rt == work.Camera.targetTexture) return work.Camera.pixelRect;
            var size = new Vector2Int(descriptor.width, descriptor.height);
            if (work.Color.useScaling) size = work.Color.GetScaledSize(size);
            return new Rect(0, 0, size.x, size.y);
        }
        static void SetDrawGlobals(CommandBuffer cmd, bool opaque, bool flipped)
        {
            // DrawObjectsPass.cctor0x510E4C0 and Execute0x510E16C..0x510E1E7.
            cmd.SetGlobalVector(DrawDataId, new Vector4(0, 0, 0, opaque ? 1 : 0));
            cmd.SetGlobalVector(ScaleBiasId, flipped ? new Vector4(-1, 1, -1, 1) : new Vector4(1, 0, 1, 1));
        }

        sealed class CameraWork : IDisposable
        {
            internal readonly LiveNativeCharacterRenderFeature Owner;
            internal readonly Camera Camera;
            internal readonly LiveCameraPostState State;
            internal readonly OrdinaryPass Opaque, Transparent;
            internal readonly BoldPass Bold;
            internal readonly List<DrawSubmission> Submissions = new List<DrawSubmission>(6);
            internal readonly IReadOnlyList<DrawSubmission> ReadOnlySubmissions;
            internal CameraContext Context;
            internal RTHandle Color, Depth;
            internal bool Released;
            internal CameraWork(LiveNativeCharacterRenderFeature owner, Camera camera, LiveCameraPostState state)
            {
                Owner = owner; Camera = camera; State = state; ReadOnlySubmissions = Submissions.AsReadOnly();
                Opaque = new OrdinaryPass(this, true); Transparent = new OrdinaryPass(this, false); Bold = new BoldPass(this);
                state.Releasing += OnRelease;
            }
            void OnRelease() => Owner.Release(this);
            public void Dispose()
            {
                if (Released) return; Released = true; State.Releasing -= OnRelease;
                Color = Depth = null; Context = null; Submissions.Clear();
                // RTHandles/cameras/materials are borrowed and never released here.
            }
        }
        sealed class OrdinaryPass : ScriptableRenderPass
        {
            readonly CameraWork work;
            readonly bool opaque;
            internal OrdinaryPass(CameraWork work, bool opaque)
            {
                this.work = work; this.opaque = opaque;
                renderPassEvent = (RenderPassEvent)(opaque ? NativeOpaqueEvent : NativeTransparentEvent);
                profilingSampler = new ProfilingSampler(opaque ? "Live.NativeOpaqueGroups" : "Live.NativeTransparentGroups");
            }
            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData data)
            {
                if (work.Owner.Alive(work) && work.Color != null && work.Depth != null)
                    ConfigureTarget(work.Color, work.Depth);
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!work.Owner.Alive(work) || !work.Context.DrawOrdinary || data.cameraData.camera != work.Camera) return;
                var cmd = CommandBufferPool.Get(opaque ? "Live.NativeOpaqueGroups" : "Live.NativeTransparentGroups");
                try
                {
                    cmd.SetViewport(Viewport(work, data.cameraData.cameraTargetDescriptor));
                    SetDrawGlobals(cmd, opaque, data.cameraData.IsCameraProjectionMatrixFlipped());
                    context.ExecuteCommandBuffer(cmd); cmd.Clear();
                    var sorting = opaque ? data.cameraData.defaultOpaqueSortFlags : SortingCriteria.CommonTransparent;
                    var filter = NativeFilter(opaque, work.Context.RenderingLayerMask);
                    var state = new RenderStateBlock(RenderStateMask.Nothing); // native stencil disabled; shader controls ALL states.
                    var before = NativeDrawingSettings(DrawGroup.Default, ref data, sorting);
                    context.DrawRenderers(data.cullResults, ref before, ref filter, ref state);
                    work.Submissions.Add(new DrawSubmission(DrawGroup.Default, opaque, (int)renderPassEvent, filter.renderingLayerMask, sorting));
                    var forward = NativeDrawingSettings(DrawGroup.Forward, ref data, sorting);
                    context.DrawRenderers(data.cullResults, ref forward, ref filter, ref state);
                    work.Submissions.Add(new DrawSubmission(DrawGroup.Forward, opaque, (int)renderPassEvent, filter.renderingLayerMask, sorting));
                }
                finally { CommandBufferPool.Release(cmd); }
            }
        }
        sealed class BoldPass : ScriptableRenderPass
        {
            readonly CameraWork work;
            internal BoldPass(CameraWork work) { this.work = work; renderPassEvent = (RenderPassEvent)NativeBoldOutlineEvent; }
            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData data)
            {
                if (work.Owner.Alive(work) && work.Color != null && work.Depth != null) ConfigureTarget(work.Color, work.Depth);
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!work.Owner.Alive(work) || data.cameraData.camera != work.Camera || work.Context.BoldOutline == null) return;
                var callback = work.Context.BoldOutline;
                callback.Prepare(work.Camera);
                if (!work.Owner.Alive(work)) return;
                if (!work.Camera.TryGetCullingParameters(false, out var parameters))
                    throw new InvalidOperationException("Native BoldOutline camera could not supply culling parameters.");
                // RenderUtils.DrawRenderer0x50D6610 explicitly reculls this camera and
                // clears these two flags; native0x3DD5C86 supplies rendering-layer mask1.
                parameters.cullingOptions &= ~(CullingOptions.OcclusionCull | CullingOptions.NeedsReflectionProbes);
                var boldData = data; boldData.cullResults = context.Cull(ref parameters);
                MatchLightIndices(ref data, ref boldData);
                var cmd = CommandBufferPool.Get("Live.NativeBoldOutlineCallback");
                try
                {
                    cmd.SetViewport(Viewport(work, data.cameraData.cameraTargetDescriptor));
                    context.ExecuteCommandBuffer(cmd); cmd.Clear();
                    for (int i = 0; i < 2; i++)
                    {
                        bool opaque = i == 0;
                        var sorting = opaque ? SortingCriteria.CommonOpaque : SortingCriteria.CommonTransparent;
                        var draw = NativeDrawingSettings(DrawGroup.BoldOutline, ref boldData, sorting);
                        var filter = NativeFilter(opaque, NativeDefaultRenderingLayerMask);
                        context.DrawRenderers(boldData.cullResults, ref draw, ref filter); // no override state block in native callback.
                        work.Submissions.Add(new DrawSubmission(DrawGroup.BoldOutline, opaque, NativeBoldOutlineEvent, filter.renderingLayerMask, sorting));
                    }
                    if (callback.AfterDraw != null)
                    {
                        callback.AfterDraw(cmd, work.Camera, work.Color, work.Depth);
                        // The callback may use scratch targets, just as native blur/resolve does.
                        CoreUtils.SetRenderTarget(cmd, work.Color, work.Depth);
                        cmd.SetViewport(Viewport(work, data.cameraData.cameraTargetDescriptor));
                        context.ExecuteCommandBuffer(cmd); cmd.Clear();
                    }
                }
                finally { CommandBufferPool.Release(cmd); }
            }
            static void MatchLightIndices(ref RenderingData source, ref RenderingData recull)
            {
                // A fresh cull must retain URP's uploaded additional-light array indices.
                // Never reinterpret a recull index as an already-uploaded source light index.
                var sourceMap = source.cullResults.GetLightIndexMap(Allocator.Temp);
                var targetMap = recull.cullResults.GetLightIndexMap(Allocator.Temp);
                try
                {
                    var sourceLights = source.cullResults.visibleLights; var targetLights = recull.cullResults.visibleLights;
                    int main = -1;
                    for (int i = 0; i < targetMap.Length; i++)
                    {
                        int index = -1;
                        for (int j = 0; j < sourceLights.Length; j++)
                            if (targetLights[i].light != null && targetLights[i].light == sourceLights[j].light) { index = j; break; }
                        if (index < 0) throw new NotSupportedException("BoldOutline recull found a light missing from this camera's uploaded light set.");
                        targetMap[i] = sourceMap[index];
                        if (index == source.lightData.mainLightIndex) main = i;
                    }
                    recull.cullResults.SetLightIndexMap(targetMap); recull.lightData.mainLightIndex = main;
                }
                finally { targetMap.Dispose(); sourceMap.Dispose(); }
            }
        }
    }
}
