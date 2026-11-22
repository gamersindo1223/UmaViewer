using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    /// <summary>Live-owned native EFFECT lifetime. Main owns installation, cameras and pipeline.</summary>
    public sealed class LiveNativeEffectSession : IDisposable
    {
        readonly Dictionary<int, LiveNativeEffectInstance> instances = new Dictionary<int, LiveNativeEffectInstance>();
        readonly HashSet<int> dispatched = new HashSet<int>();
        readonly HashSet<int> scaled = new HashSet<int>();
        readonly ILiveNativeEffectResources resources;
        GameObject inactive;
        bool disposed, begun, duplicateFrame, hasClock;
        LiveNativeEffectClock clock;
        public LiveNativeEffectPlan Plan { get; }
        public Transform Parent { get; }
        internal Transform InactiveRoot => inactive.transform;
        public LiveNativeEffectAttachments Attachments { get; }
        public LiveNativeEffectShaderLibrary Shaders { get; }
        public LiveNativeModelLayerMap Layers { get; }
        public LiveCameraPostRegistry Cameras { get; }
        public LiveNativeFrameBuffer FrameBuffer { get; }
        public LiveNativeEffectBlinkLookup BlinkColor { get; }
        public Func<GameObject, LiveResourceLocation, IDisposable> RegisterRoot { get; }
        public bool IsDisposed => disposed;
        public bool IsFrameOpen => begun;
        public bool TransparentCameraRequired { get; private set; }
        public bool ExcludeColorCorrectionRequired { get; private set; }
        public int InstanceCount => instances.Count;
        public long AcceptedTick => hasClock ? clock.Tick : -1;
        public event Action Releasing;

        public LiveNativeEffectSession(LiveNativeEffectPlan plan, Transform parent,
            ILiveNativeEffectResources resources, LiveNativeEffectAttachments attachments,
            LiveNativeEffectShaderLibrary shaders, LiveNativeModelLayerMap layers,
            LiveCameraPostRegistry cameras, LiveNativeFrameBuffer frameBuffer,
            LiveNativeEffectBlinkLookup blinkColor = null,
            Func<GameObject, LiveResourceLocation, IDisposable> registerRoot = null)
        {
            Plan = plan ?? throw new ArgumentNullException(nameof(plan));
            Parent = parent != null ? parent : throw new ArgumentNullException(nameof(parent));
            if (!parent.gameObject.scene.IsValid()) throw new ArgumentException("Native EFFECT parent must be a session scene instance.");
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            Attachments = attachments ?? throw new ArgumentNullException(nameof(attachments));
            Shaders = shaders ?? throw new ArgumentNullException(nameof(shaders));
            Layers = layers ?? throw new ArgumentNullException(nameof(layers));
            Cameras = cameras ?? throw new ArgumentNullException(nameof(cameras));
            FrameBuffer = frameBuffer ?? throw new ArgumentNullException(nameof(frameBuffer));
            if (cameras.IsDisposed || frameBuffer.IsDisposed) throw new ObjectDisposedException("Native EFFECT camera/framebuffer ownership");
            BlinkColor = blinkColor; RegisterRoot = registerRoot;
            try
            {
                inactive = new GameObject("LiveNativeEffect preparation") { hideFlags = HideFlags.HideAndDontSave };
                inactive.SetActive(false); inactive.transform.SetParent(parent, false);
                Load(); frameBuffer.Releasing += Dispose;
            }
            catch { Dispose(); throw; }
        }
        void Load()
        {
            // Director.LoadEffect0x4D6DC70 initializes every admitted group, not only
            // the first Play key. One prefab asset may have multiple independent instances.
            foreach (var entry in Plan.Entries)
                if (entry.Selected) instances.Add(entry.Ordinal, new LiveNativeEffectInstance(this, resources.Acquire(entry), entry.Ordinal));
        }
        public static bool IsOwnedRenderer(Renderer renderer)
        {
            for (Transform node = renderer != null ? renderer.transform : null; node != null; node = node.parent)
                if (node.GetComponent<LiveNativeEffectRoot>() != null) return true;
            return false;
        }
        public bool BeginFrame(in LiveNativeEffectClock value)
        {
            RequireAlive();
            if (begun) throw new InvalidOperationException("Native EFFECT frame is already open.");
            if (hasClock && value.Epoch < clock.Epoch) throw new InvalidOperationException("Native EFFECT epoch cannot move backwards.");
            if (hasClock && value.Epoch == clock.Epoch && value.Tick < clock.Tick)
                throw new InvalidOperationException("Native EFFECT accepted tick cannot move backwards; use an explicit new epoch.");
            duplicateFrame = hasClock && value.Epoch == clock.Epoch && value.Tick == clock.Tick;
            if (duplicateFrame && !value.Equals(clock))
                throw new InvalidOperationException("One native EFFECT tick was supplied with different clocks.");
            if (hasClock && value.Epoch != clock.Epoch)
            {
                foreach (var effect in instances.Values) effect.Dispose(); instances.Clear(); Load();
            }
            clock = value; hasClock = true; begun = true; dispatched.Clear(); scaled.Clear();
            TransparentCameraRequired = ExcludeColorCorrectionRequired = false;
            return !duplicateFrame;
        }
        public void Drive(int groupIndex, LiveTimelineEffectData group, LiveTimelineKeyEffectData current,
            LiveTimelineKeyEffectData next, float currentFrame, float interpolation)
        {
            RequireFrame(); var entry = Plan.Require(groupIndex, group);
            if (!dispatched.Add(groupIndex)) throw new InvalidOperationException("Native EFFECT group dispatched twice in one accepted frame.");
            if (!entry.Selected || current == null) return;
            if (current.frame > currentFrame) throw new ArgumentException("Native EFFECT current key is after its evaluation frame.");
            if (!instances.TryGetValue(groupIndex, out var instance)) throw new InvalidOperationException("Native EFFECT selected group was not initialized.");
            if (!duplicateFrame) instance.Update(current, next, interpolation, clock);
            int flags = (int)current.attribute;
            //0x4DCA9A7..9BE: transparent camera remains enabled for tails only on
            // transparent keys WITHOUT Clear, independently of isPlay/isEnable.
            TransparentCameraRequired |= LiveNativeEffectFlags.Has(flags, LiveNativeEffectFlags.Transparent)
                && !LiveNativeEffectFlags.Has(flags, LiveNativeEffectFlags.Clear);
            ExcludeColorCorrectionRequired |= LiveNativeEffectFlags.Has(flags, LiveNativeEffectFlags.ExcludeColorCorrection);
        }
        public void ApplyScale(int groupIndex, LiveTimelineEffectData group, LiveTimelineKeyEffectData current)
        {
            RequireFrame(); var entry = Plan.Require(groupIndex, group);
            if (!scaled.Add(groupIndex)) throw new InvalidOperationException("Native EFFECT scale was applied twice in one frame.");
            if (!duplicateFrame && entry.Selected && current != null && instances.TryGetValue(groupIndex, out var instance)) instance.ApplyScale(current);
        }
        public void EndFrame()
        {
            RequireFrame();
            try
            {
                if (!duplicateFrame)
                    foreach (var instance in instances.Values) instance.Advance(clock.NativeDeltaTime);
            }
            finally { begun = false; }
        }
        public void Pause(bool value)
        { RequireAlive(); foreach (var effect in instances.Values) effect.Pause(value); }
        public bool TryGetState(int ordinal, out LiveNativeEffectState state)
        {
            state = default;
            if (disposed || !instances.TryGetValue(ordinal, out var effect)) return false;
            state = new LiveNativeEffectState(effect.Root, effect.IsPlaying, effect.IsEnabled, effect.IsTransparent,
                effect.ExcludeColorCorrection, effect.ParticleClock, effect.AnimatorClock, effect.PlayCount,
                effect.ClearCount, effect.StopCount, effect.AdvanceCount, effect.Attachment); return true;
        }
        public IEnumerable<Renderer> Renderers
        {
            get
            {
                foreach (var effect in instances.Values)
                    foreach (var renderer in effect.Renderers) if (renderer != null) yield return renderer;
            }
        }
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeEffectSession)); }
        void RequireFrame() { RequireAlive(); if (!begun) throw new InvalidOperationException("BeginNativeFrame must precede EFFECT dispatch/scale/end."); }
        public void Dispose()
        {
            if (disposed) return; disposed = true; begun = false;
            if (FrameBuffer != null) FrameBuffer.Releasing -= Dispose;
            Releasing?.Invoke(); Releasing = null;
            foreach (var effect in instances.Values) effect.Dispose(); instances.Clear();
            resources?.Dispose();
            if (inactive != null) CoreUtils.Destroy(inactive); inactive = null;
            dispatched.Clear(); scaled.Clear(); TransparentCameraRequired = ExcludeColorCorrectionRequired = false;
        }
    }
    public readonly struct LiveNativeEffectState
    {
        public readonly GameObject Root;
        public readonly bool Playing, Enabled, Transparent, ExcludeColorCorrection;
        public readonly float ParticleTime, AnimatorTime;
        public readonly int Plays, Clears, Stops, Advances;
        public readonly LiveNativeEffectAttachment Attachment;
        internal LiveNativeEffectState(GameObject root, bool playing, bool enabled, bool transparent, bool exclude,
            float particleTime, float animatorTime, int plays, int clears, int stops, int advances, LiveNativeEffectAttachment attachment)
        {
            Root = root; Playing = playing; Enabled = enabled; Transparent = transparent; ExcludeColorCorrection = exclude;
            ParticleTime = particleTime; AnimatorTime = animatorTime; Plays = plays; Clears = clears; Stops = stops; Advances = advances; Attachment = attachment;
        }
    }
}
