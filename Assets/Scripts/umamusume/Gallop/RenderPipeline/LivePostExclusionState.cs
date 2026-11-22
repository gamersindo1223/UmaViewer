using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.RenderPipeline
{
    // Formation slots are native zero-based indices. Providers must expose the CURRENT active
    // outfit/model and its planar-shadow renderers, never a global scene/name search.
    public interface ILivePostExclusionActors
    {
        int Count { get; }
        IReadOnlyList<Renderer> Models(int formationSlot);
        IReadOnlyList<Renderer> Shadows(int formationSlot);
    }

    public sealed class LivePostExclusionActors : ILivePostExclusionActors
    {
        private readonly Func<int> _count;
        private readonly Func<int, IReadOnlyList<Renderer>> _models, _shadows;
        public LivePostExclusionActors(Func<int> count, Func<int, IReadOnlyList<Renderer>> models,
            Func<int, IReadOnlyList<Renderer>> shadows)
        {
            _count=count ?? throw new ArgumentNullException(nameof(count));
            _models=models ?? throw new ArgumentNullException(nameof(models));
            _shadows=shadows ?? throw new ArgumentNullException(nameof(shadows));
        }
        public int Count => _count();
        public IReadOnlyList<Renderer> Models(int slot) => _models(slot);
        public IReadOnlyList<Renderer> Shadows(int slot) => _shadows(slot);
    }

    // Tracks the actual event250 source-composition receipt, not a texture silhouette.
    public sealed class LivePostExclusionState
    {
        public readonly Camera Camera;
        public readonly LiveCameraPostState Post;
        public int RecordedFrame { get; private set; } = -1;
        public uint RecordedGeneration { get; private set; }
        public bool Enabled { get; internal set; }
        public bool Released { get; internal set; }
        public uint CharacterFlags { get; private set; }
        public uint ShadowFlags { get; private set; }
        public LivePostExclusionState(Camera camera, LiveCameraPostState post)
        { Camera=camera ?? throw new ArgumentNullException(nameof(camera)); Post=post ?? throw new ArgumentNullException(nameof(post)); }
        internal void MarkRecorded(int frame)
        {
            RecordedFrame=frame; RecordedGeneration=Post.Generation;
            CharacterFlags=Post.PreColorCorrection.ExcludeCharacters; ShadowFlags=Post.PreColorCorrection.ExcludeShadows;
        }
        public bool IsRecorded(int frame) => !Released && Enabled && RecordedFrame==frame && RecordedGeneration==Post.Generation
            && CharacterFlags==Post.PreColorCorrection.ExcludeCharacters && ShadowFlags==Post.PreColorCorrection.ExcludeShadows;
        internal void Invalidate() { RecordedFrame=-1; }
    }

    // Native .cctor/ApplyIgnoreColorCorrectionPass0x5581660 and Hide/Show0x558CC80/CF10.
    public static class LivePostExclusionPlan
    {
        public const int ComposeEvent = 250;
        public const int RestoreEvent = 498; // RenderUtils.NON_MSAA_DEPTH_PREPASS_EVENT499 minus1.
        public const int NativeActorSlots = 20; // native Hide/Show/Reset loops; flags remain full uint32.
        public static bool Flag(uint flags,int slot) => slot>=0 && slot<32 && (flags & (1u<<slot))!=0;
        // The native proxy excludes a model only inside the shadow-selected branch. Do not replace
        // this with a generic union/silhouette rule: model-only translucent draws differ materially.
        public static bool HideModel(uint models,uint shadows,int slot) => Flag(models,slot) && Flag(shadows,slot);
        public static bool HideShadow(uint shadows,int slot) => Flag(shadows,slot);
        public static bool ForegroundModel(uint models,int slot) => Flag(models,slot);
        public static bool ForegroundShadow(uint shadows,int slot) => Flag(shadows,slot);
    }

    internal sealed class LivePostExclusionLayerLease : IDisposable
    {
        private readonly Dictionary<GameObject,int> _before=new Dictionary<GameObject,int>();
        private readonly Dictionary<GameObject,int> _written=new Dictionary<GameObject,int>();
        public void Set(IReadOnlyList<Renderer> renderers,int layer)
        {
            if (renderers==null) return;
            foreach (var renderer in renderers)
            {
                if (renderer==null) continue;
                var go=renderer.gameObject;
                if (!_before.ContainsKey(go)) _before.Add(go,go.layer);
                _written[go]=layer; go.layer=layer;
            }
        }
        public void Dispose()
        {
            // Preserve a later owner write; no material, activation or renderer.enabled mutation.
            foreach (var pair in _before)
                if (pair.Key!=null && _written.TryGetValue(pair.Key,out int owned) && pair.Key.layer==owned) pair.Key.layer=pair.Value;
            _before.Clear(); _written.Clear();
        }
    }
}
