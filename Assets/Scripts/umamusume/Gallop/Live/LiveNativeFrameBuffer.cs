using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Experimental.Rendering;

namespace Gallop.Live
{
    /// <summary>
    /// Session-owned GallopFrameBuffer lifetime. The retained normal framebuffer is NEVER
    /// inferred from a camera's temporary CaptureFrame target or from final screen output.
    /// Logical source textures are single-sample; URP's draw descriptor receives explicit
    /// native AA separately. This owner neither changes pipeline assets nor renders cameras.
    /// </summary>
    public sealed class LiveNativeFrameBuffer : IDisposable
    {
        // Viewer source identities, not native camera/channel ordinals. Keep existing roles stable.
        public enum SourceRole { Main, Transparent, Inset, Monitor, Mirror }
        public enum DrawDirection
        {
            Vertical = 0, VerticalInverse = 1, Horizontal = 2, HorizontalInverse = 3,
            VerticalFixWidth = 4, VerticalWithBackground = 5, Landscape = 6, Portrait = 7,
            PortraitWithBack = 8, PortraitWithBackSecond = 9, Unknown = 10
        }
        public readonly struct AntiAliasRequest
        {
            // Native CameraData.AntiAliasLevel Auto0/None1; RenderingManager can supply
            // an initialized override. Do not infer it from native logical RT samples.
            public readonly int Requested, Override;
            public readonly bool HasOverride;
            public AntiAliasRequest(int requested, bool hasOverride = false, int overrideValue = 0)
            {
                ValidateRequest(requested); if (hasOverride) ValidateRequest(overrideValue);
                Requested = requested; HasOverride = hasOverride; Override = overrideValue;
            }
            static void ValidateRequest(int v)
            { if (v != 0 && v != 1 && v != 2 && v != 4 && v != 8) throw new ArgumentOutOfRangeException(nameof(v)); }
            public static AntiAliasRequest Auto => new AntiAliasRequest(0);
            public static AntiAliasRequest None => new AntiAliasRequest(1);
        }
        public readonly struct CaptureStamp
        {
            public readonly bool Valid;
            public readonly int Generation;
            public readonly ulong Frame;
            public readonly long TimelineFrame, Sequence;
            public CaptureStamp(int generation, ulong frame, long timelineFrame, long sequence)
            { Valid = true; Generation = generation; Frame = frame; TimelineFrame = timelineFrame; Sequence = sequence; }
        }
        public readonly struct PresentationParameters
        {
            public readonly bool Enabled;
            public readonly DrawDirection Direction;
            public readonly int Pass;
            public readonly Vector2Int Resolution;
            public readonly float FixScale, LowResFixScaleX, LowResFixScaleY, LowResOffsetX, LowResOffsetY, ScreenScale;
            public PresentationParameters(bool enabled, DrawDirection direction, int pass, Vector2Int resolution,
                float fixScale, float lowResFixScaleX, float lowResFixScaleY, float lowResOffsetX, float lowResOffsetY, float screenScale)
            {
                if ((uint)direction > 10 || (uint)pass > 9) throw new ArgumentOutOfRangeException(nameof(direction));
                foreach (float v in new[] { fixScale, lowResFixScaleX, lowResFixScaleY, lowResOffsetX, lowResOffsetY, screenScale })
                    if (!Finite(v)) throw new ArgumentException("Nonfinite native CopySurface parameter.");
                if (direction == DrawDirection.PortraitWithBack && (resolution.x <= 0 || resolution.y <= 0))
                    throw new ArgumentException("PortraitWithBack requires its native2D temporary resolution.");
                Enabled = enabled; Direction = direction; Pass = pass; Resolution = resolution;
                FixScale = fixScale; LowResFixScaleX = lowResFixScaleX; LowResFixScaleY = lowResFixScaleY;
                LowResOffsetX = lowResOffsetX; LowResOffsetY = lowResOffsetY; ScreenScale = screenScale;
            }
            // GallopFrameBuffer.Initialize0x49E1F28 uses pass0; CopyParam fields are zero
            // until a LowResolutionCameraFrameBuffer updates them. Pass0 needs none of them.
            public static PresentationParameters NativeInitial => new PresentationParameters(true, DrawDirection.Vertical, 0, default, 0, 0, 0, 0, 0, 0);
        }
        public sealed class SourceBinding
        {
            readonly LiveNativeFrameBuffer owner;
            public Camera Camera { get; }
            public SourceRole Role { get; }
            public AntiAliasRequest AntiAlias { get; private set; }
            public RenderTexture LogicalTarget { get; internal set; }
            public bool HasRedirect => RedirectTarget != null;
            public CaptureStamp LastPublished { get; internal set; }
            internal RenderTexture PreviousTarget, AppliedTarget, RedirectTarget;
            internal bool Released;
            internal SourceBinding(LiveNativeFrameBuffer owner, Camera camera, SourceRole role, RenderTexture target, AntiAliasRequest request)
            { this.owner = owner; Camera = camera; Role = role; LogicalTarget = target; AntiAlias = request; PreviousTarget = camera.targetTexture; AppliedTarget = target; }
            public RenderTexture CurrentTarget => RedirectTarget != null ? RedirectTarget : LogicalTarget;
            public void SetAntiAlias(AntiAliasRequest request)
            { owner.RequireMutable(); if (Released) throw new ObjectDisposedException(nameof(SourceBinding)); AntiAlias = request; owner.mutationVersion++; }
        }

        readonly Dictionary<Camera, SourceBinding> sources = new Dictionary<Camera, SourceBinding>();
        readonly List<GlobalBindingLease> globalBindings = new List<GlobalBindingLease>();
        readonly List<CameraFieldOfViewLease> fovBindings = new List<CameraFieldOfViewLease>();
        static readonly int GallopColorBufferId = Shader.PropertyToID("_GallopColorBuffer");
        readonly Func<Vector2Int, RenderTexture> allocator;
        LiveNativeQualityContext quality;
        RenderTexture normal;
        RTHandle normalHandle;
        Camera main;
        bool disposed;
        ulong frame;
        long timelineFrame, sequence;
        int generation;
        ILiveRenderResizeTransaction activeResize;
        long mutationVersion;
        Func<LiveNativeQualityContext, Vector2Int, LiveNativeFrameBufferPresentation.Evaluation> presentationProvider;
        public float FieldOfViewFactor { get; private set; } = 1;
        public bool HasPresentationBinding => presentationProvider != null;
        public bool HasPendingResize => activeResize != null;
        public LiveNativeFrameBufferSettings Settings { get; }
        public LiveNativeQualityContext Quality => quality;
        public RenderTexture NormalColor => normal;
        public RTHandle NormalTarget => normalHandle;
        public Camera MainCamera => main;
        public bool IsDisposed => disposed;
        public CaptureStamp NormalStamp { get; private set; }
        public CaptureStamp PresentedStamp { get; private set; }
        public Camera LastPresentationCamera { get; private set; }
        public long PresentationSequence { get; private set; }
        public void CompletePresentation(Camera explicitUiCamera, CaptureStamp sourceStamp)
        {
            RequireMutable();
            if (explicitUiCamera == null || sources.ContainsKey(explicitUiCamera) || !sourceStamp.Valid
                || sourceStamp.Sequence != NormalStamp.Sequence || sourceStamp.Generation != NormalStamp.Generation)
                throw new InvalidOperationException("UI presentation did not consume the current retained normal framebuffer.");
            PresentedStamp = sourceStamp; LastPresentationCamera = explicitUiCamera; PresentationSequence++;
        }
        public PresentationParameters Presentation { get; private set; } = PresentationParameters.NativeInitial;
        public event Action Releasing;
        public event Action Resized;
        // Called from the publication pass's already-recorded command buffer, AFTER final1000.
        // Main's saved-main consumer must read NormalColor and this retained stamp, even while
        // main was redirected; do not label the retained normal pixels as the redirect's age.
        public Action<CommandBuffer, Camera, RenderTexture, CaptureStamp> AfterPublish;
        public int ResourceGeneration => generation;
        public ulong CurrentFrame => frame;

        public LiveNativeFrameBuffer(LiveNativeQualityContext quality, LiveNativeFrameBufferSettings settings,
            Func<Vector2Int, RenderTexture> allocateNormal = null)
        {
            this.quality = quality ?? throw new ArgumentNullException(nameof(quality));
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            allocator = allocateNormal ?? AllocateNormal;
            normal = CreateNormal(quality.VirtualResolution3D); normalHandle = RTHandles.Alloc(normal); generation = 1;
        }
        public static RenderTexture AllocateNormal(Vector2Int size)
        {
            if (size.x <= 0 || size.y <= 0) throw new ArgumentOutOfRangeException(nameof(size));
            // October0x49E1C50: format0 ARGB32, depth0, default read/write, no mips, bilinear.
            var target = new RenderTexture(size.x, size.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default)
            { name = "_GallopColorBuffer (live session)", hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear, useMipMap = false, autoGenerateMips = false, antiAliasing = 1 };
            try { if (!target.Create()) throw new InvalidOperationException("Native normal framebuffer allocation failed."); return target; }
            catch { CoreUtils.Destroy(target); throw; }
        }
        RenderTexture CreateNormal(Vector2Int size)
        {
            var value = allocator(size);
            if (value == null) throw new InvalidOperationException("Normal framebuffer allocator returned null.");
            if (value.width != size.x || value.height != size.y || value.antiAliasing != 1 || value.depth != 0
                || value.format != RenderTextureFormat.ARGB32 || !value.IsCreated())
            { CoreUtils.Destroy(value); throw new InvalidOperationException("Normal framebuffer allocator violated native ARGB32/depth0/size/single-sample contract."); }
            return value;
        }
        public SourceBinding BindSource(Camera camera, SourceRole role, RenderTexture logicalTarget, AntiAliasRequest request)
        {
            RequireMutable(); if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (!Enum.IsDefined(typeof(SourceRole), role)) throw new ArgumentOutOfRangeException(nameof(role));
            if (sources.ContainsKey(camera)) throw new InvalidOperationException("Camera already bound to this native framebuffer.");
            if (role == SourceRole.Main || role == SourceRole.Transparent)
            {
                if (logicalTarget != normal) throw new ArgumentException("Main/Transparent normal target must be this owner's NormalColor.");
            }
            else if (logicalTarget == normal) throw new ArgumentException("Inset/Monitor/Mirror targets must not alias the main normal framebuffer.");
            ValidateLogical(logicalTarget);
            var binding = new SourceBinding(this, camera, role, logicalTarget, request);
            camera.targetTexture = logicalTarget; sources.Add(camera, binding); mutationVersion++; return binding;
        }
        public void UnbindSource(Camera camera)
        {
            RequireMutable();
            if (camera == null || !sources.TryGetValue(camera, out var binding)) return;
            sources.Remove(camera); Restore(binding); if (main == camera) main = null; mutationVersion++;
        }
        public bool TryGetSource(Camera camera, out SourceBinding binding)
        {
            binding = null;
            return !disposed && camera != null && sources.TryGetValue(camera, out binding) && !binding.Released;
        }
        public void SetMain(Camera camera)
        {
            RequireMutable();
            if (!TryGetSource(camera, out var binding) || binding.Role != SourceRole.Main) throw new ArgumentException("Main must be an explicitly bound native main-source camera.");
            main = camera; mutationVersion++;
        }
        public void SetPresentation(PresentationParameters parameters) { RequireMutable(); Presentation = parameters; mutationVersion++; }
        public void BindPresentation(Func<LiveNativeQualityContext, Vector2Int, LiveNativeFrameBufferPresentation.Evaluation> provider)
        {
            RequireMutable(); if (provider == null) throw new ArgumentNullException(nameof(provider));
            var value = provider(quality, new Vector2Int(normal.width, normal.height));
            if (!value.HasTransition) throw new ArgumentException("Initial native presentation requires explicit Landscape or Portrait, not None.", nameof(provider));
            presentationProvider = provider; Presentation = value.Parameters; FieldOfViewFactor = value.FieldOfViewFactor; mutationVersion++;
        }
        public void RefreshPresentation()
        {
            RequireMutable(); if (presentationProvider == null) throw new InvalidOperationException("Native presentation UI/frame input provider was not bound.");
            var value = presentationProvider(quality, new Vector2Int(normal.width, normal.height));
            if (!value.HasTransition) return;
            Presentation = value.Parameters; FieldOfViewFactor = value.FieldOfViewFactor; mutationVersion++;
        }
        public void BeginFrame(ulong frameNumber, long currentTimelineFrame = 0)
        { RequireMutable(); frame = frameNumber; timelineFrame = currentTimelineFrame; }
        public void SetLogicalTarget(Camera camera, RenderTexture target)
        {
            RequireAlive();
            if (!TryGetSource(camera, out var binding)) throw new ArgumentException("Unknown native source camera.");
            if (camera.targetTexture != binding.AppliedTarget) throw new InvalidOperationException("A foreign owner replaced this camera target; it will not be overwritten.");
            SetLogicalTarget(camera, binding.LogicalTarget, target);
        }
        /// <summary>Explicit producer commit: allows the known new target to have already
        /// been assigned by its own producer, but never adopts a third-party value.</summary>
        public void SetLogicalTarget(Camera camera, RenderTexture expectedPreviousTarget, RenderTexture target)
        {
            RequireMutable(); ValidateLogical(target);
            if (!TryGetSource(camera, out var binding)) throw new ArgumentException("Unknown native source camera.");
            if (binding.Role == SourceRole.Main || binding.Role == SourceRole.Transparent) throw new InvalidOperationException("Main target replacement belongs to atomic Resize.");
            if (!ReferenceEquals(binding.LogicalTarget, expectedPreviousTarget) || target == normal || binding.HasRedirect)
                throw new InvalidOperationException("Logical target commit conflicts with expected ownership or active capture.");
            if (camera.targetTexture != binding.AppliedTarget && camera.targetTexture != target)
                throw new InvalidOperationException("A foreign owner replaced this camera target; it will not be overwritten.");
            // A producer may have owned the original target before this
            // binding. Follow its explicit expected-old commit so our earlier Dispose does
            // not resurrect a retired/destroyed producer RT or defeat its conditional cleanup.
            if (ReferenceEquals(binding.PreviousTarget, expectedPreviousTarget)) binding.PreviousTarget = target;
            camera.targetTexture = target; binding.LogicalTarget = binding.AppliedTarget = target; binding.LastPublished = default; mutationVersion++;
        }
        public IDisposable RedirectMain(RenderTexture temporaryTarget)
        {
            RequireMutable(); ValidateLogical(temporaryTarget);
            if (!TryGetSource(main, out var binding) || binding.HasRedirect || temporaryTarget == normal)
                throw new InvalidOperationException("CaptureFrame needs an explicit main, a separate target, and no nested redirect.");
            if (main.targetTexture != binding.AppliedTarget) throw new InvalidOperationException("A foreign camera target must not be hijacked for capture.");
            binding.RedirectTarget = temporaryTarget; binding.AppliedTarget = temporaryTarget; main.targetTexture = temporaryTarget; mutationVersion++;
            return new RedirectLease(this, binding, temporaryTarget);
        }
        sealed class RedirectLease : IDisposable
        {
            LiveNativeFrameBuffer owner; readonly SourceBinding source; readonly RenderTexture target;
            internal RedirectLease(LiveNativeFrameBuffer owner, SourceBinding source, RenderTexture target) { this.owner = owner; this.source = source; this.target = target; }
            public void Dispose()
            {
                if (owner == null) return;
                if (!owner.disposed && !source.Released && source.RedirectTarget == target)
                {
                    owner.RequireMutable();
                    if (source.Camera != null && source.Camera.targetTexture == target) source.Camera.targetTexture = source.LogicalTarget;
                    source.AppliedTarget = source.LogicalTarget; source.RedirectTarget = null; owner.mutationVersion++;
                }
                owner = null;
            }
        }
        /// <summary>Bind the native global only for one explicitly registered render/capture
        /// camera. Caller keeps this lease around the complete camera submission, then disposes
        /// it in finally/endCamera. A later foreign global writer is never overwritten on restore.</summary>
        public IDisposable BeginGlobalBinding(Camera camera, Gallop.RenderPipeline.LiveCameraPostRegistry registry)
        {
            RequireMutable();
            if (camera == null || registry == null || !registry.TryGet(camera, out var state))
                throw new ArgumentException("Scoped native framebuffer global requires an explicit registered camera.");
            if (!sources.ContainsKey(camera) && state.Role != Gallop.RenderPipeline.LivePostCameraRole.Other
                && state.Role != Gallop.RenderPipeline.LivePostCameraRole.FinalOutput)
                throw new ArgumentException("Camera is not a framebuffer source or explicit UI/output owner.");
            var lease = new GlobalBindingLease(this, Shader.GetGlobalTexture(GallopColorBufferId), normal);
            globalBindings.Add(lease); Shader.SetGlobalTexture(GallopColorBufferId, normal); return lease;
        }
        sealed class GlobalBindingLease : IDisposable
        {
            LiveNativeFrameBuffer owner; readonly Texture previous, applied;
            internal GlobalBindingLease(LiveNativeFrameBuffer owner, Texture previous, Texture applied)
            { this.owner = owner; this.previous = previous; this.applied = applied; }
            public void Dispose()
            {
                if (owner == null) return;
                int index = owner.globalBindings.IndexOf(this);
                if (index >= 0 && index != owner.globalBindings.Count - 1)
                    throw new InvalidOperationException("Nested native global bindings must be disposed in reverse render order.");
                if (Shader.GetGlobalTexture(GallopColorBufferId) == applied) Shader.SetGlobalTexture(GallopColorBufferId, previous);
                if (index >= 0) owner.globalBindings.RemoveAt(index); owner = null;
            }
        }
        /// <summary>Native CameraData.AdjustFieldOfView0x50C5590 multiplies the current
        /// timeline FOV by FieldOfViewFactor and restores after this render. Never accumulate
        /// the multiplier into next frame's timeline input. Call before native culling.</summary>
        public IDisposable BeginFieldOfView(Camera camera)
        {
            RequireMutable();
            if (!TryGetSource(camera, out var binding)) throw new ArgumentException("Explicit source camera required.");
            foreach (var active in fovBindings)
                if (active.Camera == camera) return new CameraFieldOfViewLease(null, camera, camera.fieldOfView, camera.fieldOfView);
            if (binding.Role != SourceRole.Main) return new CameraFieldOfViewLease(null, camera, camera.fieldOfView, camera.fieldOfView);
            float before = camera.fieldOfView, applied = before * FieldOfViewFactor;
            if (!(applied > 0 && applied < 180) || !Finite(applied)) throw new InvalidOperationException("Native fitted FOV is outside Unity's supported camera range.");
            var lease = new CameraFieldOfViewLease(this, camera, before, applied); fovBindings.Add(lease); camera.fieldOfView = applied; return lease;
        }
        sealed class CameraFieldOfViewLease : IDisposable
        {
            LiveNativeFrameBuffer owner; readonly Camera camera; readonly float previous, applied;
            internal Camera Camera => camera;
            internal CameraFieldOfViewLease(LiveNativeFrameBuffer owner, Camera camera, float previous, float applied)
            { this.owner = owner; this.camera = camera; this.previous = previous; this.applied = applied; }
            public void Dispose()
            {
                if (owner == null) return;
                if (camera != null && camera.fieldOfView == applied) camera.fieldOfView = previous;
                owner.fovBindings.Remove(this); owner = null;
            }
        }
        public ResizeTransaction PrepareResize(LiveNativeQualityContext next)
        {
            RequireMutable();
            if (globalBindings.Count != 0 || fovBindings.Count != 0) throw new InvalidOperationException("Resize must run outside source/global/FOV render scopes.");
            if (next == null) throw new ArgumentNullException(nameof(next));
            var transaction = new ResizeTransaction(this, next); activeResize = transaction; return transaction;
        }
        /// <summary>
        /// Viewer ownership only: stage one producer's single-sample logical target without
        /// resizing normal/presentation or entering a render scope. An unrelated CaptureFrame
        /// main redirect can remain live. The producer retains both textures through Complete.
        /// </summary>
        public ILiveRenderResizeTransaction PrepareLogicalTargetReplacement(Camera camera, RenderTexture expectedOld, RenderTexture next)
        {
            RequireMutable();
            if (globalBindings.Count != 0 || fovBindings.Count != 0) throw new InvalidOperationException("Logical target replacement must run outside source/global/FOV render scopes.");
            ValidateLogical(next);
            if (!TryGetSource(camera, out var binding)) throw new ArgumentException("Unknown native source camera.", nameof(camera));
            if (binding.Role == SourceRole.Main || binding.Role == SourceRole.Transparent || binding.HasRedirect
                || !ReferenceEquals(binding.LogicalTarget, expectedOld) || next == normal)
                throw new InvalidOperationException("Logical target preparation conflicts with expected producer ownership or active capture.");
            // Unlike Commit, preparation cannot adopt even the proposed next target. Its
            // producer must still own the old surface until every participant has prepared.
            if (camera.targetTexture != binding.AppliedTarget)
                throw new InvalidOperationException("A foreign owner replaced this camera target before logical target preparation.");
            var transaction = new LogicalTargetReplacementTransaction(this, binding, next);
            activeResize = transaction; return transaction;
        }
        public void Resize(LiveNativeQualityContext next)
        {
            using (var transaction = PrepareResize(next))
            { transaction.Validate(); transaction.Commit(); transaction.Complete(); }
        }
        sealed class LogicalTargetReplacementTransaction : ILiveRenderResizeTransaction
        {
            readonly LiveNativeFrameBuffer owner;
            readonly SourceBinding binding;
            readonly RenderTexture logical, applied, previous, cameraTarget, redirect, next;
            readonly CaptureStamp stamp;
            readonly long previousMutation;
            readonly int previousGeneration;
            bool committed, completed, rolledBack, disposed, busy, appliedByThis;
            public bool HasChanges => !ReferenceEquals(logical, next);
            internal LogicalTargetReplacementTransaction(LiveNativeFrameBuffer owner, SourceBinding binding, RenderTexture next)
            {
                this.owner = owner; this.binding = binding; this.next = next;
                logical = binding.LogicalTarget; applied = binding.AppliedTarget; previous = binding.PreviousTarget;
                cameraTarget = binding.Camera.targetTexture; redirect = binding.RedirectTarget; stamp = binding.LastPublished;
                previousMutation = owner.mutationVersion; previousGeneration = owner.generation;
            }
            public void Validate()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Validate);
                ValidateCore();
            }
            void ValidateCore()
            {
                if (disposed || completed || rolledBack || committed) throw new InvalidOperationException("Logical target token is not in its prepared state.");
                if (owner.disposed || !ReferenceEquals(owner.activeResize, this) || owner.mutationVersion != previousMutation
                    || owner.generation != previousGeneration || binding.Released || binding.Camera == null
                    || !owner.sources.TryGetValue(binding.Camera, out var actual) || !ReferenceEquals(actual, binding)
                    || !ReferenceEquals(binding.LogicalTarget, logical) || !ReferenceEquals(binding.AppliedTarget, applied)
                    || !ReferenceEquals(binding.PreviousTarget, previous) || !ReferenceEquals(binding.RedirectTarget, redirect)
                    || !binding.LastPublished.Equals(stamp))
                    throw new InvalidOperationException("Framebuffer source changed during logical target preparation.");
                // The reflection TargetTransaction commits its exact camera target before
                // dispatching this child through LiveRenderResizeTransaction.RunChild.
                if (binding.Camera.targetTexture != cameraTarget && binding.Camera.targetTexture != next)
                    throw new InvalidOperationException("A foreign target replaced the logical target participant.");
                ValidateLogical(next);
            }
            public void Commit()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Commit);
                ValidateCore();
                committed = true; // Callback failures must leave our publication reversible.
                if (!HasChanges) return;
                binding.LogicalTarget = next; binding.LastPublished = default;
                if (ReferenceEquals(previous, logical)) binding.PreviousTarget = next;
                if (binding.Camera.targetTexture == applied)
                {
                    appliedByThis = true;
                    binding.Camera.targetTexture = next;
                }
                binding.AppliedTarget = next; owner.mutationVersion = previousMutation + 1;
                // Normal/presented stamps and resource generation describe retained main
                // pixels, not this producer's new image. Only this source loses its stamp.
                busy = true;
                try
                {
                    // CopySurface subscribes here to discard its target-dependent scratch.
                    owner.Resized?.Invoke();
                    if (binding.Camera == null || binding.Camera.targetTexture != next)
                        throw new InvalidOperationException("A foreign target replaced the source during logical target publication.");
                }
                finally { busy = false; }
            }
            public void Rollback()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Rollback);
                RollbackCore();
            }
            void RollbackCore()
            {
                if (busy) throw new InvalidOperationException("Logical target callbacks cannot reenter token retirement/rollback.");
                if (completed || rolledBack || disposed) return;
                busy = true;
                try
                {
                    if (committed && HasChanges && !owner.disposed)
                    {
                        // Undo only our camera assignment. A producer that already assigned
                        // next reverses it itself, after this child, and foreign writes survive.
                        if (appliedByThis && binding.Camera != null && binding.Camera.targetTexture == next)
                            binding.Camera.targetTexture = cameraTarget;
                        binding.LogicalTarget = logical; binding.AppliedTarget = applied; binding.PreviousTarget = previous;
                        binding.RedirectTarget = redirect; binding.LastPublished = stamp; owner.mutationVersion = previousMutation;
                        owner.Resized?.Invoke();
                    }
                }
                finally { busy = false; rolledBack = true; ReleaseReservation(); }
            }
            public void Complete()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Complete);
                if (busy) throw new InvalidOperationException("Logical target callbacks cannot retire the active token.");
                if (disposed || completed || rolledBack || !committed) throw new InvalidOperationException("Only a committed logical target replacement can complete.");
                completed = true; ReleaseReservation();
                // Neither old nor next belongs to the framebuffer. The producer alone retires them.
            }
            void ReleaseReservation() { if (ReferenceEquals(owner.activeResize, this)) owner.activeResize = null; }
            public void Dispose()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Dispose);
                if (busy) throw new InvalidOperationException("Logical target callbacks cannot dispose the active token.");
                if (disposed) return;
                try { if (!completed) RollbackCore(); }
                finally { disposed = true; ReleaseReservation(); }
            }
        }
        /// <summary>
        /// Viewer ownership adapter, NOT a new native resolution policy. Preparation allocates
        /// without publishing; Commit is reversible; Complete alone retires old resources after
        /// every monitor/composite/framebuffer owner has committed. Dispose rolls back otherwise.
        /// </summary>
        public sealed class ResizeTransaction : ILiveRenderResizeTransaction
        {
            sealed class BindingSnapshot
            {
                internal readonly SourceBinding Binding;
                internal readonly RenderTexture Logical, Applied, Previous, CameraTarget, Redirect;
                internal readonly CaptureStamp Stamp;
                internal RenderTexture Replacement;
                internal bool AppliedByThis;
                internal BindingSnapshot(SourceBinding binding)
                {
                    Binding = binding; Logical = binding.LogicalTarget; Applied = binding.AppliedTarget;
                    Previous = binding.PreviousTarget; Redirect = binding.RedirectTarget; CameraTarget = binding.Camera.targetTexture;
                    Stamp = binding.LastPublished; Replacement = Logical;
                }
            }
            readonly LiveNativeFrameBuffer owner;
            readonly LiveNativeQualityContext previousQuality, nextQuality;
            readonly RenderTexture previousNormal;
            readonly RTHandle previousHandle;
            readonly List<BindingSnapshot> bindings = new List<BindingSnapshot>();
            readonly CaptureStamp previousStamp, previousPresentedStamp;
            readonly Camera previousPresentationCamera;
            readonly long previousPresentationSequence;
            readonly int previousGeneration;
            readonly long previousMutation;
            readonly PresentationParameters previousPresentation, nextPresentation;
            readonly float previousFov, nextFov;
            RTHandle replacementHandle;
            RenderTexture replacementNormal;
            bool committed, completed, rolledBack, disposed, busy;
            public RenderTexture PreviousNormal => previousNormal;
            public RenderTexture ReplacementNormal => replacementNormal;
            public bool HasChanges => !ReferenceEquals(previousQuality, nextQuality) || replacementNormal != previousNormal
                || !nextPresentation.Equals(previousPresentation) || nextFov != previousFov
                || bindings.Exists(item => item.Replacement != item.Logical);
            internal ResizeTransaction(LiveNativeFrameBuffer owner, LiveNativeQualityContext next)
            {
                this.owner = owner; previousQuality = owner.quality; nextQuality = next;
                previousNormal = owner.normal; previousHandle = owner.normalHandle; previousStamp = owner.NormalStamp;
                previousPresentedStamp = owner.PresentedStamp; previousPresentationCamera = owner.LastPresentationCamera;
                previousPresentationSequence = owner.PresentationSequence;
                previousGeneration = owner.generation; previousMutation = owner.mutationVersion;
                previousPresentation = owner.Presentation; previousFov = owner.FieldOfViewFactor;
                var size = next.VirtualResolution3D;
                nextPresentation = previousPresentation; nextFov = previousFov;
                try
                {
                    if (owner.presentationProvider != null)
                    {
                        var value = owner.presentationProvider(next, size);
                        if (value.HasTransition) { nextPresentation = value.Parameters; nextFov = value.FieldOfViewFactor; }
                    }
                    if (size == new Vector2Int(previousNormal.width, previousNormal.height))
                    { replacementNormal = previousNormal; replacementHandle = previousHandle; }
                    else { replacementNormal = owner.CreateNormal(size); replacementHandle = RTHandles.Alloc(replacementNormal); }
                    foreach (var binding in owner.sources.Values)
                    {
                        if (binding.Camera == null) throw new InvalidOperationException("A bound native source was destroyed before resize.");
                        if (binding.HasRedirect) throw new InvalidOperationException("Dispose CaptureFrame redirect before the multi-owner resize transaction.");
                        var item = new BindingSnapshot(binding);
                        if (item.Logical == previousNormal) item.Replacement = replacementNormal;
                        bindings.Add(item);
                    }
                }
                catch
                {
                    if (replacementHandle != null && replacementHandle != previousHandle) replacementHandle.Release();
                    else if (replacementNormal != null && replacementNormal != previousNormal) CoreUtils.Destroy(replacementNormal);
                    throw;
                }
            }
            public void StageLogicalTarget(Camera camera, RenderTexture expectedOld, RenderTexture replacement)
            {
                RequirePrepared(); ValidateLogical(replacement);
                var item = bindings.Find(value => value.Binding.Camera == camera);
                if (item == null || item.Binding.Role == SourceRole.Main || item.Binding.Role == SourceRole.Transparent
                    || !ReferenceEquals(item.Logical, expectedOld) || replacement == replacementNormal || replacement == previousNormal)
                    throw new InvalidOperationException("Invalid expected-old producer replacement staged for framebuffer resize.");
                item.Replacement = replacement;
            }
            public void Validate()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Validate);
                ValidateCore();
            }
            void ValidateCore()
            {
                RequirePrepared();
                if (owner.disposed || !ReferenceEquals(owner.activeResize, this) || owner.mutationVersion != previousMutation
                    || owner.generation != previousGeneration || owner.normal != previousNormal || !ReferenceEquals(owner.quality, previousQuality))
                    throw new InvalidOperationException("Framebuffer owner changed since resize preparation.");
                if (bindings.Count != owner.sources.Count) throw new InvalidOperationException("Source membership changed during resize.");
                foreach (var item in bindings)
                {
                    var binding = item.Binding;
                    if (binding.Released || binding.Camera == null || !owner.sources.TryGetValue(binding.Camera, out var actual)
                        || !ReferenceEquals(actual, binding) || !ReferenceEquals(binding.LogicalTarget, item.Logical)
                        || !ReferenceEquals(binding.AppliedTarget, item.Applied) || !ReferenceEquals(binding.PreviousTarget, item.Previous)
                        || binding.RedirectTarget != item.Redirect)
                        throw new InvalidOperationException("Framebuffer binding changed during resize preparation.");
                    // Producer commits can run before ours, but must assign exactly their staged new target.
                    if (binding.Camera.targetTexture != item.CameraTarget && binding.Camera.targetTexture != item.Replacement)
                        throw new InvalidOperationException("A foreign target replaced a staged resize participant.");
                    if (item.Replacement != item.Logical && item.CameraTarget != item.Applied && binding.Camera.targetTexture != item.Replacement)
                        throw new InvalidOperationException("Cannot replace a camera target that was already foreign at preparation.");
                    ValidateLogical(item.Replacement);
                }
            }
            public void Commit()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Commit);
                ValidateCore();
                if (!HasChanges) { committed = true; return; }
                committed = true; // callback/assignment failures must remain rollback-able.
                owner.normal = replacementNormal; owner.normalHandle = replacementHandle; owner.quality = nextQuality;
                owner.Presentation = nextPresentation; owner.FieldOfViewFactor = nextFov;
                owner.generation = previousGeneration + 1; owner.NormalStamp = replacementNormal != previousNormal ? default : previousStamp;
                owner.PresentedStamp = default; owner.LastPresentationCamera = null;
                foreach (var item in bindings)
                {
                    var binding = item.Binding;
                    if (item.Replacement == item.Logical) continue;
                    binding.LogicalTarget = item.Replacement; binding.LastPublished = default;
                    if (ReferenceEquals(binding.PreviousTarget, item.Logical)) binding.PreviousTarget = item.Replacement;
                    if (binding.Camera.targetTexture == item.Applied)
                    { binding.Camera.targetTexture = item.Replacement; item.AppliedByThis = true; }
                    binding.AppliedTarget = item.Replacement;
                }
                owner.mutationVersion = previousMutation + 1;
                busy = true;
                try { owner.Resized?.Invoke(); }
                finally { busy = false; }
            }
            public void Rollback()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Rollback);
                RollbackCore();
            }
            void RollbackCore()
            {
                if (busy) throw new InvalidOperationException("Resize callbacks cannot reenter token retirement/rollback.");
                if (completed || rolledBack || disposed) return;
                busy = true;
                try
                {
                    if (committed && !owner.disposed)
                    {
                        foreach (var item in bindings)
                        {
                            var binding = item.Binding;
                            if (binding.Released) continue;
                            // Producer-owned camera assignments are reversed by the producer,
                            // in reverse shared commit order, not by this participant.
                            if (item.AppliedByThis && binding.Camera != null && binding.Camera.targetTexture == item.Replacement)
                                binding.Camera.targetTexture = item.CameraTarget;
                            binding.LogicalTarget = item.Logical; binding.AppliedTarget = item.Applied;
                            binding.PreviousTarget = item.Previous; binding.RedirectTarget = item.Redirect; binding.LastPublished = item.Stamp;
                        }
                        owner.normal = previousNormal; owner.normalHandle = previousHandle; owner.quality = previousQuality;
                        owner.NormalStamp = previousStamp; owner.generation = previousGeneration; owner.mutationVersion = previousMutation;
                        owner.Presentation = previousPresentation; owner.FieldOfViewFactor = previousFov;
                        owner.PresentedStamp = previousPresentedStamp; owner.LastPresentationCamera = previousPresentationCamera;
                        owner.PresentationSequence = previousPresentationSequence;
                        if (HasChanges) owner.Resized?.Invoke();
                    }
                }
                finally { busy = false; rolledBack = true; ReleaseReservation(); }
            }
            public void Complete()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Complete);
                if (busy) throw new InvalidOperationException("Resize callbacks cannot retire token resources.");
                if (disposed || completed || rolledBack || !committed) throw new InvalidOperationException("Only a committed native resize can complete.");
                completed = true; ReleaseReservation();
                if (replacementHandle != previousHandle)
                {
                    bool retained = false;
                    foreach (var item in bindings) if (item.Binding.Camera != null && item.Binding.Camera.targetTexture == previousNormal) retained = true;
                    if (retained) DetachBorrowed(previousHandle);
                    else previousHandle.Release();
                }
            }
            void RequirePrepared()
            { if (disposed || completed || rolledBack || committed) throw new InvalidOperationException("Resize token is not in its prepared state."); }
            void ReleaseReservation() { if (ReferenceEquals(owner.activeResize, this)) owner.activeResize = null; }
            public void Dispose()
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Dispose);
                if (busy) throw new InvalidOperationException("Resize callbacks cannot dispose the active token.");
                if (disposed) return;
                try { if (!completed) RollbackCore(); }
                finally
                {
                    disposed = true; ReleaseReservation();
                    if (!completed && replacementHandle != null && replacementHandle != previousHandle)
                    {
                        bool retained = false;
                        foreach (var item in bindings) if (item.Binding.Camera != null && item.Binding.Camera.targetTexture == replacementNormal) retained = true;
                        if (retained) DetachBorrowed(replacementHandle);
                        else replacementHandle.Release();
                    }
                }
            }
        }
        public void CompletePublish(CommandBuffer cmd, Camera camera, RenderTexture target)
        {
            RequireMutable();
            if (!TryGetSource(camera, out var source) || target != source.CurrentTarget) throw new InvalidOperationException("Stale or foreign framebuffer publication.");
            var stamp = new CaptureStamp(generation, frame, timelineFrame, ++sequence); source.LastPublished = stamp;
            if (target == normal) NormalStamp = stamp;
            if (camera == main) AfterPublish?.Invoke(cmd, camera, normal, NormalStamp);
        }
        public static int NativeAntiAlias(LiveNativeQualityContext quality, bool allowMsaa, AntiAliasRequest request)
        {
            if (quality == null) throw new ArgumentNullException(nameof(quality));
            int selected = request.HasOverride ? request.Override : request.Requested;
            // CameraData.UpdateAntiAliasParameter0x50C6620 uses Get3D... not GetAntialiasingValue.
            if (selected != 0) return allowMsaa ? selected : 1;
            if (!allowMsaa || !quality.IsMsaa) return 1;
            int g3d = (int)quality.Graphics3DQuality;
            if (g3d >= 1 && g3d <= 3) return 2; // early native branch0x49ECB6D..CB81.
            int g = (int)quality.GraphicsQuality;
            return g == 1 ? 2 : g == 2 ? 4 : 0; //0 means no internal AA texture, not a valid descriptor sample count.
        }
        public static int DescriptorSamples(int nativeValue) => nativeValue > 1 ? nativeValue : 1;
        public static int PassForDirection(DrawDirection direction)
        {
            // LowResolutionCameraUtil.GetDrawPass0x4A1D0E0 jump table:0..8 identity;
            // unknown or9 returns0 (9 is internal second pass, not selectable direction).
            return (uint)direction <= 8 ? (int)direction : 0;
        }
        public PresentationParameters ParametersForDirection(DrawDirection direction, float fixScale = 0,
            float lowResFixScaleX = 1, float lowResFixScaleY = 1, float lowResOffsetX = 0, float lowResOffsetY = 0)
        {
            RequireAlive();
            var resolution = quality.GetVirtualResolution(quality.LogicalScreenSize);
            float screen = quality.IsLandscapeMode && !quality.IsFullPortrait ? .421875f
                : 1f / ((float)resolution.y / (normal.height * ((float)resolution.x / normal.width)));
            // GallopFrameBuffer.CreateCommandBuffer0x49E1A6C..1B93; .421875 is native0x3ED80000.
            return new PresentationParameters(true, direction, PassForDirection(direction), resolution, fixScale,
                lowResFixScaleX, lowResFixScaleY, lowResOffsetX, lowResOffsetY, screen);
        }
        static void ValidateLogical(RenderTexture target)
        {
            if (target == null || !target.IsCreated() || target.antiAliasing != 1 || target.dimension != TextureDimension.Tex2D)
                throw new ArgumentException("Supply a created single-sample2D logical framebuffer target.");
        }
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeFrameBuffer)); }
        void RequireMutable()
        {
            RequireAlive();
            if (activeResize != null) throw new InvalidOperationException("Framebuffer mutation/rendering is blocked until prepared resize commits and completes or rolls back.");
        }
        static void Restore(SourceBinding source)
        {
            if (source.Released) return; source.Released = true;
            if (source.Camera != null && source.Camera.targetTexture == source.AppliedTarget) source.Camera.targetTexture = source.PreviousTarget;
        }
        // RTHandles.Alloc(RenderTexture) OWNS that texture in CoreRP14. Used only when
        // relinquishing an old surface to a surviving foreign camera; never destroy it.
        static void DetachBorrowed(RTHandle handle)
        {
            if (handle == null) return;
            var set = typeof(RTHandle).GetMethod("SetRenderTexture", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, new[] { typeof(RenderTexture) }, null);
            if (set == null) throw new NotSupportedException("CoreRP14 RTHandle ownership layout changed.");
            set.Invoke(handle, new object[] { null }); handle.Release();
        }
        public void Dispose()
        {
            if (disposed) return;
            if (activeResize != null) throw new InvalidOperationException("Rollback or complete the active cross-owner resize before disposing framebuffer ownership.");
            for (int i = globalBindings.Count - 1; i >= 0; i--) globalBindings[i].Dispose();
            for (int i = fovBindings.Count - 1; i >= 0; i--) fovBindings[i].Dispose();
            disposed = true; presentationProvider = null;
            Releasing?.Invoke(); Releasing = null; Resized = null; AfterPublish = null;
            foreach (var source in sources.Values) Restore(source);
            bool retained = false;
            foreach (var source in sources.Values) if (source.Camera != null && source.Camera.targetTexture == normal) retained = true;
            if (retained) DetachBorrowed(normalHandle); else normalHandle?.Release();
            // Retired textures were explicitly relinquished to a foreign target holder. The
            // owner does not release somebody else's still-live surface on teardown.
            sources.Clear(); normalHandle = null; normal = null; main = null;
        }
    }
}
