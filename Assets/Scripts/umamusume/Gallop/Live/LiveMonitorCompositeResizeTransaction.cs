using System;
using UnityEngine;

namespace Gallop.Live
{
    public sealed partial class LiveMultiCameraCompositeSession
    {
        // The compositor and framebuffer share inset targets. Both generations must survive
        // publication until every render owner has accepted the same resize transaction.
        public sealed class ResizeTransaction : ILiveRenderResizeTransaction
        {
            private readonly LiveMultiCameraCompositeSession owner;
            private readonly Vector2Int beforeSize, afterSize;
            private readonly Camera output;
            private readonly int generation, beforeRenderFrame;
            private readonly int[] beforeOrder;
            private readonly SourceLease[] leases;
            private readonly RenderTexture[] beforeSources, afterSources;
            private readonly LiveMonitorCaptureStamp[] beforeSourceStamps;
            private readonly RenderTexture beforeAccumulation, beforeCapture, afterAccumulation, afterCapture;
            private readonly LiveMonitorCaptureStamp beforeCaptureStamp, beforeCompositeStamp;
            private bool committed, completed, rolledBack, disposed, operating;
            public bool HasChanges { get; }
            public RenderTexture SourceTexture(int ordinal)
                => (uint)ordinal < afterSources.Length ? afterSources[ordinal] : null;
            public RenderTexture Accumulation => afterAccumulation;
            public RenderTexture CapturedMain => afterCapture;

            internal ResizeTransaction(LiveMultiCameraCompositeSession owner, Vector2Int resolution)
            {
                owner.RequireMutable();
                if (resolution.x <= 0 || resolution.y <= 0) throw new ArgumentOutOfRangeException(nameof(resolution));
                this.owner = owner; beforeSize = owner.VirtualResolution; afterSize = resolution;
                output = owner.OutputCamera; generation = owner.ResourceGeneration;
                beforeAccumulation = owner.accumulation; beforeCapture = owner.capturedMain;
                beforeCaptureStamp = owner.CaptureStamp; beforeCompositeStamp = owner.CompositeStamp;
                beforeRenderFrame = owner.renderFrame; beforeOrder = owner.renderOrder.ToArray();
                leases = (SourceLease[])owner.sourceLeases.Clone();
                beforeSources = new RenderTexture[leases.Length]; afterSources = new RenderTexture[leases.Length];
                beforeSourceStamps = new LiveMonitorCaptureStamp[leases.Length];
                for (int i = 0; i < leases.Length; i++)
                {
                    beforeSources[i] = afterSources[i] = leases[i]?.Target;
                    beforeSourceStamps[i] = leases[i]?.Stamp ?? default;
                }
                HasChanges = resolution != beforeSize || beforeAccumulation == null;
                owner.pendingResize = this;
                try
                {
                    ValidateCore();
                    if (!HasChanges)
                    {
                        afterAccumulation = beforeAccumulation; afterCapture = beforeCapture;
                        return;
                    }
                    afterAccumulation = owner.Allocate(resolution, "LiveMultiCameraAccumulation");
                    afterCapture = owner.Allocate(resolution, "LiveMultiCameraCapturedMain");
                    for (int i = 0; i < leases.Length; i++)
                        if (leases[i] != null && leases[i].OwnsTarget)
                            afterSources[i] = CreateSourceTarget(resolution.x, resolution.y, "LiveInset" + i);
                    ValidateCore();
                }
                catch
                {
                    owner.pendingResize = null;
                    ReleaseAfter();
                    throw;
                }
            }

            private void Begin(LiveRenderResizeOperation operation)
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, operation);
                if (operating) throw new InvalidOperationException("Compositor resize callbacks cannot advance their own token.");
                operating = true;
            }
            private void ValidateCore()
            {
                if (disposed || completed || rolledBack || committed) throw new InvalidOperationException("Compositor resize is not prepared.");
                if (owner.disposed || !ReferenceEquals(owner.pendingResize, this))
                    throw new InvalidOperationException("Compositor resize no longer owns its transaction.");
                if (owner.ResourceGeneration != generation || owner.VirtualResolution != beforeSize
                    || !ReferenceEquals(owner.accumulation, beforeAccumulation) || !ReferenceEquals(owner.capturedMain, beforeCapture)
                    || !ReferenceEquals(owner.OutputCamera, output)
                    || (output != null && (!Outputs.TryGetValue(output, out var registered) || registered != owner)))
                    throw new InvalidOperationException("Compositor ownership changed while resize was prepared.");
                for (int i = 0; i < leases.Length; i++)
                {
                    var lease = leases[i];
                    if (!ReferenceEquals(owner.sourceLeases[i], lease))
                        throw new InvalidOperationException("Compositor source lease changed while resize was prepared.");
                    if (lease != null && (!lease.IsAlive || !ReferenceEquals(lease.Target, beforeSources[i])
                        || !Sources.TryGetValue(lease.Camera, out var source) || !ReferenceEquals(source, lease)))
                        throw new InvalidOperationException("Compositor source camera has a foreign target during resize.");
                }
            }
            public void Validate()
            {
                Begin(LiveRenderResizeOperation.Validate);
                try { ValidateCore(); }
                finally { operating = false; }
            }
            public void Commit()
            {
                Begin(LiveRenderResizeOperation.Commit);
                try
                {
                    ValidateCore(); committed = true;
                    if (!HasChanges) return;
                    owner.accumulation = afterAccumulation; owner.capturedMain = afterCapture;
                    for (int i = 0; i < leases.Length; i++)
                    {
                        if (ReferenceEquals(beforeSources[i], afterSources[i])) continue;
                        leases[i].Camera.targetTexture = afterSources[i];
                        leases[i].PublishTarget(afterSources[i], default);
                    }
                    owner.VirtualResolution = afterSize; owner.ResourceGeneration = generation + 1;
                    owner.CaptureStamp = default; owner.CompositeStamp = default;
                    owner.renderFrame = -1; owner.renderOrder.Clear();
                }
                finally { operating = false; }
            }
            private void RollbackCore()
            {
                if (rolledBack || completed || disposed) return;
                rolledBack = true;
                if (!committed || !HasChanges) return;
                if (ReferenceEquals(owner.accumulation, afterAccumulation)) owner.accumulation = beforeAccumulation;
                if (ReferenceEquals(owner.capturedMain, afterCapture)) owner.capturedMain = beforeCapture;
                for (int i = 0; i < leases.Length; i++)
                {
                    var lease = leases[i];
                    if (lease == null || ReferenceEquals(beforeSources[i], afterSources[i])
                        || !ReferenceEquals(owner.sourceLeases[i], lease) || !ReferenceEquals(lease.Target, afterSources[i])) continue;
                    if (lease.Camera != null && lease.Camera.targetTexture == afterSources[i]) lease.Camera.targetTexture = beforeSources[i];
                    lease.PublishTarget(beforeSources[i], beforeSourceStamps[i]);
                }
                if (owner.ResourceGeneration == generation + 1)
                {
                    owner.VirtualResolution = beforeSize; owner.ResourceGeneration = generation;
                    owner.CaptureStamp = beforeCaptureStamp; owner.CompositeStamp = beforeCompositeStamp;
                    owner.renderFrame = beforeRenderFrame; owner.renderOrder.Clear(); owner.renderOrder.AddRange(beforeOrder);
                }
            }
            public void Rollback()
            {
                Begin(LiveRenderResizeOperation.Rollback);
                try { RollbackCore(); }
                finally { operating = false; }
            }
            public void Complete()
            {
                Begin(LiveRenderResizeOperation.Complete);
                try
                {
                    if (disposed || completed || rolledBack || !committed) throw new InvalidOperationException("Compositor resize was not committed.");
                    completed = true;
                    if (!HasChanges) return;
                    Release(beforeAccumulation); Release(beforeCapture);
                    for (int i = 0; i < leases.Length; i++)
                        if (!ReferenceEquals(beforeSources[i], afterSources[i])) Release(beforeSources[i]);
                }
                finally { operating = false; }
            }
            private void ReleaseAfter()
            {
                if (!HasChanges) return;
                Release(afterAccumulation); Release(afterCapture);
                for (int i = 0; i < afterSources.Length; i++)
                    if (!ReferenceEquals(beforeSources[i], afterSources[i])) Release(afterSources[i]);
            }
            public void Dispose()
            {
                Begin(LiveRenderResizeOperation.Dispose);
                try
                {
                    if (disposed) return;
                    try { if (!completed) RollbackCore(); }
                    finally
                    {
                        disposed = true;
                        if (ReferenceEquals(owner.pendingResize, this)) owner.pendingResize = null;
                        if (!completed) ReleaseAfter();
                    }
                }
                finally { operating = false; }
            }
        }
    }
}
