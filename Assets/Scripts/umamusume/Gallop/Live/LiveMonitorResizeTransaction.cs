using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    public sealed partial class LiveMonitorSession
    {
        // Both image generations and exact consumer-slot journals survive until the entire
        // framebuffer/compositor group commits. A null replacement has no generic inverse.
        public sealed class ResizeTransaction : ILiveRenderResizeTransaction, ILiveRenderResizeTransactionGroup
        {
            private readonly LiveMonitorSession owner;
            private readonly Vector2Int beforeSize, afterSize;
            private readonly bool beforeMonitor, afterMonitor, beforeQuality, afterQuality;
            private readonly int generation;
            private readonly RenderTexture[] beforePublished, beforeCameras, afterPublished, afterCameras;
            private readonly RenderTexture beforeSaved, afterSaved;
            private readonly LiveMonitorCaptureStamp[] beforeStamps;
            private readonly LiveMonitorCaptureStamp beforeSavedStamp;
            private readonly Action<Texture, Texture> replace;
            private readonly Func<Texture, Texture, ILiveRenderResizeTransaction> prepareReplacement;
            private readonly List<ILiveRenderResizeTransaction> consumers = new List<ILiveRenderResizeTransaction>();
            private int attemptedConsumers;
            private bool committed, completed, rolledBack, disposed, operating;
            public bool HasChanges { get; }
            public IReadOnlyList<ILiveRenderResizeTransaction> Children { get; }
            public RenderTexture SourceTexture(int ordinal)
                => (uint)ordinal < afterCameras.Length ? afterCameras[ordinal] : null;
            public RenderTexture PublishedTexture(int ordinal)
                => (uint)ordinal < afterPublished.Length ? afterPublished[ordinal] : null;
            public RenderTexture SavedMain => afterSaved;

            internal ResizeTransaction(LiveMonitorSession owner, Vector2Int resolution, bool monitor, bool cameraQuality)
            {
                this.owner = owner;
                owner.RequireMutable();
                if (resolution.x <= 0 || resolution.y <= 0) throw new ArgumentOutOfRangeException(nameof(resolution));
                beforeSize = owner.virtualResolution; afterSize = resolution;
                beforeMonitor = owner.sources.IsMonitor; afterMonitor = monitor;
                beforeQuality = owner.cameraQuality; afterQuality = cameraQuality;
                beforePublished = owner.published; beforeCameras = owner.cameraTextures; beforeSaved = owner.savedMain;
                beforeStamps = (LiveMonitorCaptureStamp[])owner.stamps.Clone(); beforeSavedStamp = owner.SavedMainStamp;
                generation = owner.ResourceGeneration; replace = owner.sources.ReplaceTexture;
                prepareReplacement = owner.sources.PrepareTextureReplacement;
                HasChanges = resolution != beforeSize || monitor != beforeMonitor || cameraQuality != beforeQuality;
                afterPublished = HasChanges ? new RenderTexture[beforePublished.Length] : beforePublished;
                afterCameras = HasChanges ? new RenderTexture[beforeCameras.Length] : beforeCameras;
                if (!HasChanges) afterSaved = beforeSaved;
                Children = consumers.AsReadOnly();
                owner.pendingResize = this;
                try
                {
                    ValidateCore();
                    if (!HasChanges) return;
                    var size = TextureSize(resolution.x, owner.widthRate, cameraQuality);
                    for (int i = 0; i < afterPublished.Length; i++) afterPublished[i] = owner.Allocate(size, "MonitorPublished" + i);
                    for (int i = 0; i < afterCameras.Length; i++) afterCameras[i] = owner.Allocate(size, "MonitorCameraSource" + i);
                    if (!monitor) afterSaved = owner.Allocate(new Vector2Int(resolution.x >> 1, resolution.y >> 1), "MonitorSavedMain");
                    for (int i = 0; i < beforePublished.Length; i++)
                        consumers.Add(LiveMonitorBinding.PrepareReplacement(owner.sources, beforePublished[i], afterPublished[i], true));
                    if (beforeSaved != null) consumers.Add(LiveMonitorBinding.PrepareReplacement(owner.sources, beforeSaved, afterSaved, afterSaved != null));
                    ValidateCore();
                }
                catch (Exception failure)
                {
                    var failures = new List<Exception> { failure };
                    for (int i = consumers.Count - 1; i >= 0; i--)
                        try { consumers[i]?.Dispose(); }
                        catch (Exception cleanup) { failures.Add(cleanup); }
                    owner.pendingResize = null;
                    ReleaseAfter();
                    if (failures.Count > 1) throw new AggregateException("Monitor resize preparation cleanup failed.", failures);
                    throw;
                }
            }

            private void Begin(LiveRenderResizeOperation operation)
            {
                LiveRenderResizeTransaction.AssertParticipantOperation(this, operation);
                if (operating) throw new InvalidOperationException("Monitor resize callbacks cannot advance their own token.");
                operating = true;
            }
            private void ValidateCore()
            {
                if (disposed || completed || rolledBack || committed) throw new InvalidOperationException("Monitor resize is not prepared.");
                if (owner.disposed || !ReferenceEquals(owner.pendingResize, this))
                    throw new InvalidOperationException("Monitor resize no longer owns its transaction.");
                if (owner.ResourceGeneration != generation
                    || !ReferenceEquals(owner.published, beforePublished) || !ReferenceEquals(owner.cameraTextures, beforeCameras)
                    || !ReferenceEquals(owner.savedMain, beforeSaved) || owner.virtualResolution != beforeSize
                    || !ReferenceEquals(owner.sources.MonitorTextures, beforePublished)
                    || !ReferenceEquals(owner.sources.SavedMainCameraTexture, beforeSaved)
                    || owner.sources.IsMonitor != beforeMonitor || owner.cameraQuality != beforeQuality
                    || owner.sources.ReplaceTexture != replace || owner.sources.PrepareTextureReplacement != prepareReplacement)
                    throw new InvalidOperationException("Monitor ownership changed while resize was prepared.");
                for (int i = 0; i < owner.cameras.Length; i++)
                    if (owner.cameras[i] == null || owner.cameras[i].targetTexture != beforeCameras[i])
                        throw new InvalidOperationException("Monitor source camera has a foreign target during resize.");
                foreach (var consumer in consumers) LiveRenderResizeTransaction.RunChild(this, consumer, LiveRenderResizeOperation.Validate);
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
                    owner.published = afterPublished; owner.cameraTextures = afterCameras; owner.savedMain = afterSaved;
                    owner.sources.MonitorTextures = afterPublished; owner.sources.SavedMainCameraTexture = afterSaved;
                    owner.sources.IsMonitor = afterMonitor;
                    for (int i = 0; i < owner.cameras.Length; i++) owner.cameras[i].targetTexture = afterCameras[i];
                    owner.virtualResolution = afterSize; owner.cameraQuality = afterQuality; owner.ResourceGeneration = generation + 1;
                    Array.Clear(owner.stamps, 0, owner.stamps.Length); owner.SavedMainStamp = default;
                    foreach (var consumer in consumers)
                    {
                        attemptedConsumers++;
                        LiveRenderResizeTransaction.RunChild(this, consumer, LiveRenderResizeOperation.Commit);
                    }
                }
                finally { operating = false; }
            }
            private void RollbackCore()
            {
                if (rolledBack || completed || disposed) return;
                rolledBack = true;
                var failures = new List<Exception>();
                if (committed && HasChanges)
                {
                    // Conditional restoration never erases a callback's independent replacement.
                    if (ReferenceEquals(owner.published, afterPublished)) owner.published = beforePublished;
                    if (ReferenceEquals(owner.cameraTextures, afterCameras)) owner.cameraTextures = beforeCameras;
                    if (ReferenceEquals(owner.savedMain, afterSaved)) owner.savedMain = beforeSaved;
                    if (ReferenceEquals(owner.sources.MonitorTextures, afterPublished)) owner.sources.MonitorTextures = beforePublished;
                    if (ReferenceEquals(owner.sources.SavedMainCameraTexture, afterSaved)) owner.sources.SavedMainCameraTexture = beforeSaved;
                    if (owner.sources.IsMonitor == afterMonitor) owner.sources.IsMonitor = beforeMonitor;
                    for (int i = 0; i < owner.cameras.Length; i++)
                        if (owner.cameras[i] != null && owner.cameras[i].targetTexture == afterCameras[i]) owner.cameras[i].targetTexture = beforeCameras[i];
                    if (owner.ResourceGeneration == generation + 1)
                    {
                        owner.virtualResolution = beforeSize; owner.cameraQuality = beforeQuality; owner.ResourceGeneration = generation;
                        Array.Copy(beforeStamps, owner.stamps, beforeStamps.Length); owner.SavedMainStamp = beforeSavedStamp;
                    }
                }
                while (attemptedConsumers > 0)
                    try { LiveRenderResizeTransaction.RunChild(this, consumers[--attemptedConsumers], LiveRenderResizeOperation.Rollback); }
                    catch (Exception failure) { failures.Add(failure); }
                if (failures.Count != 0) throw new AggregateException("Monitor texture consumers failed to roll back.", failures);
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
                    if (disposed || completed || rolledBack || !committed) throw new InvalidOperationException("Monitor resize was not committed.");
                    completed = true;
                    var failures = new List<Exception>();
                    foreach (var consumer in consumers)
                        try { LiveRenderResizeTransaction.RunChild(this, consumer, LiveRenderResizeOperation.Complete); }
                        catch (Exception failure) { failures.Add(failure); }
                    if (HasChanges)
                    {
                        foreach (var texture in beforePublished) Release(texture);
                        foreach (var texture in beforeCameras) Release(texture);
                        Release(beforeSaved);
                    }
                    if (failures.Count != 0) throw new AggregateException("Monitor consumer retirement failed.", failures);
                }
                finally { operating = false; }
            }
            private void ReleaseAfter()
            {
                if (!HasChanges) return;
                foreach (var texture in afterPublished) Release(texture);
                foreach (var texture in afterCameras) Release(texture);
                Release(afterSaved);
            }
            public void Dispose()
            {
                Begin(LiveRenderResizeOperation.Dispose);
                try
                {
                    if (disposed) return;
                    var failures = new List<Exception>();
                    try { if (!completed) RollbackCore(); }
                    catch (Exception failure) { failures.Add(failure); }
                    for (int i = consumers.Count - 1; i >= 0; i--)
                        try { LiveRenderResizeTransaction.RunChild(this, consumers[i], LiveRenderResizeOperation.Dispose); }
                        catch (Exception failure) { failures.Add(failure); }
                    disposed = true;
                    if (ReferenceEquals(owner.pendingResize, this)) owner.pendingResize = null;
                    if (!completed) ReleaseAfter();
                    if (failures.Count != 0) throw new AggregateException("Monitor resize cleanup failed.", failures);
                }
                finally { operating = false; }
            }
        }
    }
}
