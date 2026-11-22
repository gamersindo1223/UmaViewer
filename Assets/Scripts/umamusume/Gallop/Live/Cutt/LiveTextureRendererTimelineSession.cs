using System;
using System.Collections.Generic;

namespace Gallop.Live.Cutt
{
    // Factory products are session-owned leases: Restore does not destroy borrowed objects;
    // Dispose releases only the lease's resources. Return a fresh lease after Stop.
    public interface ILiveTextureAnimationTarget : IDisposable
    {
        void BeginFrame();
        bool Apply(TextureAnimationUpdateInfo info, bool forceMainTexture);
        void Restore();
    }

    public interface ILiveRendererTimelineTarget : IDisposable
    {
        bool Apply(bool renderEnable);
        void Restore();
    }

    public struct LiveTextureRendererTickResult
    {
        public int TextureChannels;
        public int RendererChannels;
        public int AppliedTextureSamples;
        public int AppliedRendererTargets;
        public int UnboundTextureChannels;
        public int UnboundRendererChannels;
        public int UnavailableTextureTargets;
        public int UnavailableRendererTargets;
    }

    /// <summary>
    /// One session for the ordered source channel set. Call Start, Evaluate (integer native frame,
    /// including paused/repeated/rewound frames), Stop/Dispose before unloading the stage.
    /// Pass the flattened active sheets in native order ONCE per tick, not once per sheet;
    /// all aliases of a renderer/material slot must use the same target index and lease.
    /// active is the owner's selected-sheet/runtime/variation gate, not GameObject visibility.
    /// No ambient clock, asset lookup, game singleton, or autonomous Update is used here.
    /// Texture property-history reconstruction is a viewer seek policy (see EvaluateTextures),
    /// not a claim that native playback evaluated frames that were actually skipped. For native
    /// trace-by-trace playback use TryEvaluateTexture + target.Apply for the observed ticks.
    /// </summary>
    public sealed class LiveTextureRendererTimelineSession : IDisposable
    {
        private readonly LiveTextureRendererTargetIndex index;
        private readonly Func<int, ILiveTextureAnimationTarget> textureFactory;
        private readonly Func<int, ILiveRendererTimelineTarget> rendererFactory;
        private readonly Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate;
        private readonly Dictionary<int, ILiveTextureAnimationTarget> textureTargets = new Dictionary<int, ILiveTextureAnimationTarget>();
        private readonly Dictionary<int, ILiveRendererTimelineTarget> rendererTargets = new Dictionary<int, ILiveRendererTimelineTarget>();
        private readonly HashSet<int> begunTextures = new HashSet<int>();
        private readonly HashSet<int> usedTextures = new HashSet<int>();
        private readonly HashSet<int> usedRenderers = new HashSet<int>();
        private readonly List<LiveTextureTargetBinding> textureBindings = new List<LiveTextureTargetBinding>();
        private readonly List<int> rendererBindings = new List<int>();
        private readonly List<TextureSample> samples = new List<TextureSample>();
        private bool running;
        private bool disposed;

        private struct TextureSample
        {
            public LiveTimelineTextureAnimationData Source;
            public LiveTimelineKeyTextureAnimationData Key;
            public LiveTimelineKeyTextureAnimationData Next;
            public int Frame;
            public int ChannelOrder;
        }

        public LiveTextureRendererTimelineSession(LiveTextureRendererTargetIndex index,
            Func<int, ILiveTextureAnimationTarget> textureFactory, Func<int, ILiveRendererTimelineTarget> rendererFactory,
            Func<LiveTimelineKey, LiveTimelineKeyWithInterpolate, float, float> interpolate = null)
        {
            this.index = index ?? throw new ArgumentNullException(nameof(index));
            this.textureFactory = textureFactory;
            this.rendererFactory = rendererFactory;
            this.interpolate = interpolate;
        }

        public void Start()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveTextureRendererTimelineSession));
            running = true;
        }

        public LiveTextureRendererTickResult Evaluate(IReadOnlyList<LiveTimelineTextureAnimationData> textureChannels,
            IReadOnlyList<LiveTimelineRendererData> rendererChannels, int frame, TimelinePlayerMode playMode, bool active = true)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveTextureRendererTimelineSession));
            var result = new LiveTextureRendererTickResult();
            begunTextures.Clear();
            usedTextures.Clear();
            usedRenderers.Clear();
            samples.Clear();
            try
            {
                if (!running || !active) return result;
                EvaluateTextures(textureChannels, frame, playMode, ref result);
                EvaluateRenderers(rendererChannels, frame, playMode, ref result);
                return result;
            }
            catch
            {
                begunTextures.Clear();
                usedTextures.Clear();
                usedRenderers.Clear();
                throw;
            }
            finally
            {
                // Missing/disabled/removed channels, before-first seeks and inactive source sets
                // relinquish their leases. Never force an unbound object visible or material white.
                foreach (var target in textureTargets) if (!usedTextures.Contains(target.Key)) target.Value.Restore();
                foreach (var target in rendererTargets) if (!usedRenderers.Contains(target.Key)) target.Value.Restore();
                samples.Clear();
            }
        }

        private void EvaluateTextures(IReadOnlyList<LiveTimelineTextureAnimationData> channels, int frame,
            TimelinePlayerMode playMode, ref LiveTextureRendererTickResult result)
        {
            if (channels == null) return;
            for (int order = 0; order < channels.Count; ++order)
            {
                var source = channels[order];
                if (source == null || !LiveTextureRendererEvaluator.IsEnabled(source.keys, playMode)) continue;
                var keys = source.keys.thisList;
                if (keys == null || keys.Count == 0 || frame < keys[0].frame) continue;
                ++result.TextureChannels;
                if (!index.ResolveTexture(source.name, textureBindings))
                {
                    ++result.UnboundTextureChannels;
                    continue;
                }
                // Viewer seek policy, NOT a native seek method: reconstruct each elapsed interval's
                // final integer-frame sample, then the current one. Native setters (0x49C7670)
                // retain previously written properties when textureName changes; they do not
                // integrate scroll. This replay defines a canonical 60-Hz state for arbitrary seeks.
                // It is not evidence for a real-time trace that dropped/skipped intermediate frames.
                for (int k = 0; k < keys.Count && keys[k].frame <= frame; ++k)
                {
                    var next = k + 1 < keys.Count ? keys[k + 1] : null;
                    if (next != null && next.frame <= keys[k].frame) continue; // last duplicate wins
                    int sampleFrame = next != null && next.frame <= frame ? next.frame - 1 : frame;
                    samples.Add(new TextureSample { Source = source, Key = keys[k], Next = next,
                        Frame = sampleFrame, ChannelOrder = order });
                }
            }
            samples.Sort((a, b) => a.Frame != b.Frame ? a.Frame.CompareTo(b.Frame) : a.ChannelOrder.CompareTo(b.ChannelOrder));
            foreach (var sample in samples)
            {
                index.ResolveTexture(sample.Source.name, textureBindings);
                var info = LiveTextureRendererEvaluator.EvaluateTextureKey(sample.Source, sample.Key,
                    sample.Next, sample.Frame, interpolate);
                foreach (var binding in textureBindings)
                {
                    if (!textureTargets.TryGetValue(binding.TargetIndex, out var target))
                    {
                        target = textureFactory?.Invoke(binding.TargetIndex);
                        if (target != null) textureTargets.Add(binding.TargetIndex, target);
                    }
                    if (target == null) { ++result.UnavailableTextureTargets; continue; }
                    if (begunTextures.Add(binding.TargetIndex)) target.BeginFrame();
                    if (target.Apply(info, binding.ForceMainTexture))
                    {
                        usedTextures.Add(binding.TargetIndex);
                        ++result.AppliedTextureSamples;
                    }
                    else ++result.UnavailableTextureTargets;
                }
            }
        }

        private void EvaluateRenderers(IReadOnlyList<LiveTimelineRendererData> channels, int frame,
            TimelinePlayerMode playMode, ref LiveTextureRendererTickResult result)
        {
            if (channels == null) return;
            foreach (var source in channels)
            {
                if (!LiveTextureRendererEvaluator.TryEvaluateRenderer(source, frame, playMode, out var info)) continue;
                ++result.RendererChannels;
                if (!index.ResolveRenderer(source.name, rendererBindings))
                {
                    ++result.UnboundRendererChannels;
                    continue;
                }
                foreach (int targetIndex in rendererBindings)
                {
                    if (!rendererTargets.TryGetValue(targetIndex, out var target))
                    {
                        target = rendererFactory?.Invoke(targetIndex);
                        if (target != null) rendererTargets.Add(targetIndex, target);
                    }
                    if (target == null) { ++result.UnavailableRendererTargets; continue; }
                    usedRenderers.Add(targetIndex);
                    if (target.Apply(info.renderEnable)) ++result.AppliedRendererTargets;
                    else ++result.UnavailableRendererTargets;
                }
            }
        }

        public void Stop()
        {
            running = false;
            // Restore all leases even if releasing a different one throws.
            var errors = new List<Exception>();
            foreach (var target in textureTargets.Values) Release(target, target.Restore, errors);
            foreach (var target in rendererTargets.Values) Release(target, target.Restore, errors);
            textureTargets.Clear();
            rendererTargets.Clear();
            begunTextures.Clear();
            usedTextures.Clear();
            usedRenderers.Clear();
            samples.Clear();
            if (errors.Count != 0) throw new AggregateException(errors);
        }

        private static void Release(IDisposable target, Action restore, List<Exception> errors)
        {
            try { restore(); } catch (Exception error) { errors.Add(error); }
            try { target.Dispose(); } catch (Exception error) { errors.Add(error); }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Stop();
        }
    }
}
