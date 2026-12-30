using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Object = UnityEngine.Object;

namespace Gallop.Live.Cutt
{
    // Exact native LoadAnimationClip0x4DEECA0: "3d/Motion/Live/Body/" + authored
    // motion name (October literal3547). The index, not a song/basename search, owns paths.
    public sealed class LiveNativeMotionClipLibrary : IDisposable
    {
        readonly IReadOnlyDictionary<string, UmaDatabaseEntry> assets;
        readonly Dictionary<string, AnimationClip> resolved = new Dictionary<string, AnimationClip>(StringComparer.Ordinal);
        readonly Func<UmaDatabaseEntry, AnimationClip> read;
        bool disposed;
        public LiveNativeMotionClipLibrary(IReadOnlyDictionary<string, UmaDatabaseEntry> assets,
            Func<UmaDatabaseEntry, AnimationClip> reader = null)
        { this.assets = assets; read = reader ?? ReadInstalled; }

        public AnimationClip Resolve(AnimationClip authoredClip, string authoredName)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMotionClipLibrary));
            if (authoredClip != null) return authoredClip;
            if (string.IsNullOrEmpty(authoredName)) return null;
            string key = "3d/Motion/Live/Body/" + authoredName;
            return ResolvePath(key);
        }
        public AnimationClip ResolvePath(string key)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMotionClipLibrary));
            if (string.IsNullOrEmpty(key)) return null;
            if (resolved.TryGetValue(key, out var clip)) return clip;
            if (assets == null) throw new InvalidOperationException("Native body motion has no installed asset index: " + key);
            UmaDatabaseEntry entry = null;
            // Native logical paths are case-normalized by the asset index. Do not strip
            // extensions/folders, pick a suffix, or compact actor/group indices.
            foreach (var candidate in assets)
                if (string.Equals(candidate.Key.Replace('\\', '/'), key, StringComparison.OrdinalIgnoreCase))
                {
                    if (entry != null && !ReferenceEquals(entry, candidate.Value))
                        throw new InvalidOperationException("Ambiguous native body-motion resource: " + key);
                    entry = candidate.Value;
                }
            if (entry == null) throw new InvalidOperationException("Native body-motion resource is not installed: " + key);
            clip = read(entry);
            if (clip == null) throw new InvalidOperationException("Native body-motion resource has no exact clip: " + key);
            resolved.Add(key, clip); return clip;
        }
        public AnimationClip SamplingClip(AnimationClip original)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMotionClipLibrary));
            if (original == null) throw new ArgumentNullException(nameof(original));
            // SimplePlayableAnimator.SetClipInternal0x32B1570 retains the original clip.
            // Flipping a shipped compressed clip to legacy loses its sampled curves.
            return original;
        }
        static AnimationClip ReadInstalled(UmaDatabaseEntry entry)
        {
            if (!File.Exists(entry.Path)) throw new FileNotFoundException("Native body motion is not installed.", entry.Path);
            var bundle = UmaAssetManager.LoadAssetBundle(entry);
            if (bundle == null) throw new InvalidOperationException("Native body-motion bundle failed: " + entry.Name);
            var clips = bundle.LoadAllAssets<AnimationClip>();
            if (clips.Length != 1) throw new InvalidOperationException("Native body-motion bundle does not contain one unambiguous clip: " + entry.Name);
            return clips[0];
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            resolved.Clear(); // Clips are borrowed from the native resource owner.
        }
        internal static void DestroyOwned(Object value)
        { if (value != null) { if (Application.isPlaying) Object.Destroy(value); else Object.DestroyImmediate(value); } }
    }

    // A model's manual sampler, not a MonoBehaviour/second PlayerLoop clock. Restoring
    // component/clip ownership makes timeline reinitialization and failed startup safe.
    public sealed class LiveNativeMotionTarget : IDisposable
    {
        readonly Animation animation;
        readonly bool ownsAnimation, animationEnabled, playAutomatically;
        readonly AnimationCullingType culling;
        readonly Animator[] animators;
        readonly bool[] animatorEnabled;
        readonly LiveNativeMotionClipLibrary clips;
        readonly Dictionary<AnimationClip, AnimationState> states = new Dictionary<AnimationClip, AnimationState>();
        readonly List<AnimationState> allStates = new List<AnimationState>();
        readonly List<AnimationState> enabledStates = new List<AnimationState>(4);
        readonly List<string> added = new List<string>();
        readonly List<StateBackup> originalStates = new List<StateBackup>();
        readonly HashSet<AnimationClip> nonlegacy = new HashSet<AnimationClip>();
        readonly Transform root;
        readonly Animator body;
        PlayableBodyTarget playableBody;
        bool disposed;

        // System-text uses original clip Playables (SetClipInternal0x32B1570), not legacy
        // conversion. This viewer adapter evaluates only at the accepted body-sample boundary.
        // The native graph uses GameTime; Manual + zero-delta evaluation prevents a competing
        // PlayerLoop pose writer while retaining native raw times and current/previous weights.
        sealed class PlayableBodyTarget : IDisposable
        {
            // Animator.hasBoundPlayables stays true after PlayableGraph.Destroy, Update and
            // Rebind (measured, playable-binding-probe-20261119-01); it cannot detect a live
            // competing owner. This registry is released exactly by Dispose.
            static readonly HashSet<Animator> Owned = new HashSet<Animator>();
            readonly Animator animator;
            readonly bool keepState;
            PlayableGraph graph;
            AnimationMixerPlayable mixer;
            AnimationPlayableOutput output;
            readonly AnimationClip[] connected = new AnimationClip[2];
            readonly AnimationClipPlayable[] inputs = new AnimationClipPlayable[2];
            bool registered, disposed;

            public PlayableBodyTarget(Transform root, Animator bodyAnimator)
            {
                // ModelController.Init0x519D04A stores the model's existing Animator; the
                // native body Animator is supplied explicitly rather than searched for.
                animator = bodyAnimator != null ? bodyAnimator : root.GetComponent<Animator>();
                if (animator == null || animator.avatar == null || !animator.avatar.isValid)
                    throw new InvalidOperationException("Native system-text motion requires the model's initialized body Animator and Avatar.");
                if (!Owned.Add(animator))
                    throw new InvalidOperationException("Another native playable owner already drives this body Animator.");
                registered = true;
                keepState = animator.keepAnimatorStateOnDisable;
                try
                {
                    animator.keepAnimatorStateOnDisable = true;
                    graph = PlayableGraph.Create("Native system-text body " + root.name);
                    graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                    mixer = AnimationMixerPlayable.Create(graph, 2);
                    output = AnimationPlayableOutput.Create(graph, "Native system-text body", animator);
                    output.SetSourcePlayable(mixer);
                    graph.Play();
                }
                catch { Dispose(); throw; }
            }
            void Connect(int index, AnimationClip clip, float time, float weight)
            {
                if (connected[index] != clip)
                {
                    if (inputs[index].IsValid())
                    {
                        graph.Disconnect(mixer, index);
                        graph.DestroyPlayable(inputs[index]);
                    }
                    connected[index] = null;
                    if (clip != null)
                    {
                        var input = AnimationClipPlayable.Create(graph, clip);
                        inputs[index] = input;
                        input.SetSpeed(0);
                        graph.Connect(input, 0, mixer, index);
                        connected[index] = clip;
                    }
                }
                mixer.SetInputWeight(index, clip != null ? weight : 0f);
                // PlayMotion0x32B13BF passes raw float time converted to double. The original
                // clip owns loop/endpoint behavior; do not rewrite its settings or wrap time.
                if (clip != null) inputs[index].SetTime((double)time);
            }
            public void Sample(LiveNativeSystemMotionSample sample)
            {
                if (disposed || animator == null) throw new ObjectDisposedException(nameof(PlayableBodyTarget));
                if (!animator.gameObject.activeInHierarchy)
                    throw new InvalidOperationException("An inactive native model cannot evaluate its body Playable. Hidden outfits must retain their active animation root.");
                bool blend = sample.BlendSource != null && sample.BlendSource != sample.Clip && sample.Weight < 1f;
                Connect(0, sample.Clip, sample.Time, blend ? sample.Weight : 1f);
                Connect(1, blend ? sample.BlendSource : null, sample.SourceTime, blend ? 1f - sample.Weight : 0f);
                var culling = animator.cullingMode;
                try
                {
                    output.SetWeight(1f);
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    animator.enabled = true; // Native activation0x5651FE0 enables this exact Animator.
                    mixer.Pause();
                    graph.Evaluate(0f); // PlayableAnimator.Evaluate0x32A8220 / wrapper0x5D8BC50.
                }
                finally
                {
                    animator.enabled = false;
                    animator.cullingMode = culling;
                    mixer.Play();
                }
            }
            public void Suspend() { if (!disposed && graph.IsValid()) output.SetWeight(0f); }
            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                try { if (graph.IsValid()) graph.Destroy(); }
                finally
                {
                    if (animator != null) animator.keepAnimatorStateOnDisable = keepState;
                    if (registered) { Owned.Remove(animator); registered = false; }
                }
            }
        }

        sealed class StateBackup
        {
            public AnimationState State;
            public bool Enabled;
            public float Speed, Weight, Time;
            public WrapMode Wrap;
        }
        public Animation Animation => animation;
        public LiveNativeMotionTarget(Transform root, LiveNativeMotionClipLibrary clips, Animator bodyAnimator = null)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            this.root = root; body = bodyAnimator;
            this.clips = clips ?? throw new ArgumentNullException(nameof(clips));
            var existing = root.GetComponents<Animation>();
            if (existing.Length > 1) throw new InvalidOperationException("Native body root has competing Animation components.");
            animation = existing.Length == 1 ? existing[0] : root.gameObject.AddComponent<Animation>();
            ownsAnimation = existing.Length == 0;
            animationEnabled = animation.enabled; playAutomatically = animation.playAutomatically; culling = animation.cullingType;
            foreach (AnimationState state in animation)
            {
                originalStates.Add(new StateBackup { State = state, Enabled = state.enabled, Speed = state.speed,
                    Weight = state.weight, Time = state.time, Wrap = state.wrapMode });
                allStates.Add(state);
            }
            // The body Animator can remain on its emptied native prefab wrapper after
            // MergeModel. Only own that explicit Animator plus the sampling root; do not
            // disable facial/tear/prop Animators by scanning the whole descendant tree.
            animators = root.GetComponents<Animator>().Concat(bodyAnimator != null ? new[] { bodyAnimator } : Array.Empty<Animator>()).Distinct().ToArray();
            animatorEnabled = animators.Select(value => value.enabled).ToArray();
            foreach (var animator in animators) animator.enabled = false;
            animation.playAutomatically = false;
            animation.cullingType = AnimationCullingType.AlwaysAnimate;
            animation.enabled = false;
            for (int i = 0; i < allStates.Count; i++) { allStates[i].enabled = false; allStates[i].speed = 0f; }
        }
        void DisableEnabledStates()
        {
            for (int i = 0; i < enabledStates.Count; i++)
                if (enabledStates[i] != null) enabledStates[i].enabled = false;
            enabledStates.Clear();
        }
        public void Register(AnimationClip clip)
        {
            RequireAlive();
            if (clip == null || states.ContainsKey(clip) || nonlegacy.Contains(clip)) return;
            var sample = clips.SamplingClip(clip);
            if (!sample.legacy) { nonlegacy.Add(sample); return; }
            var present = animation.GetClip(clip.name);
            if (present != null && present != clip && present != sample)
                throw new InvalidOperationException("Native body-motion state name collision: " + clip.name);
            if (present == null) { animation.AddClip(sample, clip.name); added.Add(clip.name); }
            var state = animation[clip.name];
            if (state == null) throw new InvalidOperationException("Native body-motion clip failed to bind: " + clip.name);
            state.speed = 0f; state.enabled = false; states.Add(clip, state);
            if (present == null) allStates.Add(state);
        }
        public void Sample(AnimationClip[] selected, Vector3 weights, float time, bool loop)
        {
            RequireAlive();
            if (selected == null || selected.Length != 3) throw new ArgumentException("Three native motion slots are required.", nameof(selected));
            LiveNativeMotionClock.Finite(time, nameof(time));
            for (int i = 0; i < selected.Length; i++)
                if (selected[i] != null && !selected[i].legacy)
                    throw new InvalidOperationException("The ordinary native motion route requires legacy clips; authored system-text motion must use its playable sample.");
            playableBody?.Suspend();
            DisableEnabledStates();
            for (int i = 0; i < selected.Length; i++)
            {
                var clip = selected[i]; if (clip == null) continue;
                Register(clip); var state = states[clip];
                state.wrapMode = loop || time < 0f ? WrapMode.Loop : WrapMode.ClampForever; // _PlayAnim0x4E2235B..3C4.
                state.time = time; state.weight = weights[i]; state.speed = 0f; state.enabled = true;
                enabledStates.Add(state);
            }
            try { animation.Sample(); }
            finally { DisableEnabledStates(); }
        }
        public void SampleSystem(LiveNativeSystemMotionSample sample)
        {
            RequireAlive();
            if (sample.Clip == null) throw new ArgumentException("Native system-text sample has no current clip.", nameof(sample));
            LiveNativeMotionClock.Finite(sample.Time, nameof(sample.Time));
            LiveNativeMotionClock.Finite(sample.SourceTime, nameof(sample.SourceTime));
            LiveNativeMotionClock.Finite(sample.Weight, nameof(sample.Weight));
            DisableEnabledStates();
            if (!sample.Clip.legacy || sample.BlendSource != null && !sample.BlendSource.legacy)
            {
                if (sample.Clip.legacy || sample.BlendSource != null && sample.BlendSource.legacy)
                    throw new InvalidOperationException("Native system-text cannot blend legacy and playable clip representations.");
                if (playableBody == null) playableBody = new PlayableBodyTarget(root, body);
                playableBody.Sample(sample);
                return;
            }
            // Retain authored legacy state fixtures and legacy resources without conversion.
            playableBody?.Suspend();
            if (sample.BlendSource != null)
            {
                Register(sample.BlendSource); var source = states[sample.BlendSource];
                source.enabled = true; source.speed = 0f; source.time = sample.SourceTime;
                source.weight = 1f - sample.Weight; source.wrapMode = sample.SourceLoop ? WrapMode.Loop : WrapMode.ClampForever;
                enabledStates.Add(source);
            }
            Register(sample.Clip); var target = states[sample.Clip];
            target.enabled = true; target.speed = 0f; target.time = sample.Time;
            target.weight = sample.Weight; target.wrapMode = sample.Loop ? WrapMode.Loop : WrapMode.ClampForever;
            enabledStates.Add(target);
            try { animation.Sample(); }
            finally { DisableEnabledStates(); }
        }
        void RequireAlive()
        { if (disposed || animation == null) throw new ObjectDisposedException(nameof(LiveNativeMotionTarget)); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            playableBody?.Dispose(); playableBody = null;
            if (animation != null)
            {
                DisableEnabledStates();
                for (int i = 0; i < allStates.Count; i++) if (allStates[i] != null) allStates[i].enabled = false;
                foreach (var name in added) animation.RemoveClip(name);
                if (ownsAnimation) LiveNativeMotionClipLibrary.DestroyOwned(animation);
                else
                {
                    foreach (var backup in originalStates)
                    {
                        backup.State.speed = backup.Speed; backup.State.weight = backup.Weight;
                        backup.State.time = backup.Time; backup.State.wrapMode = backup.Wrap; backup.State.enabled = backup.Enabled;
                    }
                    animation.playAutomatically = playAutomatically; animation.cullingType = culling;
                    if (!animation.enabled) animation.enabled = animationEnabled;
                }
            }
            for (int i = 0; i < animators.Length; i++)
                if (animators[i] != null && !animators[i].enabled) animators[i].enabled = animatorEnabled[i];
            states.Clear(); allStates.Clear(); enabledStates.Clear(); nonlegacy.Clear(); added.Clear(); originalStates.Clear();
        }
    }

    public sealed class LiveNativeMotionSequence : IDisposable
    {
        readonly int actorIndex;
        readonly float heightRate;
        readonly LiveNativeMotionTarget[] targets;
        readonly LiveNativeMotionClipLibrary library;
        readonly Dictionary<LiveTimelineKeyCharaMotionData, AnimationClip[]> clips = new Dictionary<LiveTimelineKeyCharaMotionData, AnimationClip[]>();
        readonly LiveNativeMotionClock clock = new LiveNativeMotionClock();
        readonly LiveNativeMotionSwapContext swaps;
        public LiveNativeSystemMotionOwner SystemMotion { get; set; }
        public Func<Vector3> IkAnimationRates { get; set; }
        LiveTimelineKeyCharaMotionSeqDataList keys;
        bool disposed;
        public int EvaluationCount => clock.EvaluationCount;
        public LiveTimelineKeyCharaMotionData CurrentKey { get; private set; }
        public float AnimationTime { get; private set; }
        public LiveNativeMotionSequence(int actorIndex, float cachedHeightRate, IEnumerable<Transform> modelRoots,
            LiveNativeMotionClipLibrary library, IReadOnlyList<Animator> bodyAnimators = null,
            LiveNativeMotionSwapContext swapContext = null)
        {
            if (actorIndex < 0 || actorIndex >= LiveCharaSlots.Count) throw new ArgumentOutOfRangeException(nameof(actorIndex));
            this.actorIndex = actorIndex; heightRate = cachedHeightRate; swaps = swapContext;
            LiveNativeMotionClock.Finite(heightRate, nameof(cachedHeightRate));
            this.library = library ?? throw new ArgumentNullException(nameof(library));
            if (modelRoots == null) throw new ArgumentNullException(nameof(modelRoots));
            var roots = modelRoots.ToArray();
            if (roots.Length == 0 || roots.Any(root => root == null) || roots.Distinct().Count() != roots.Length)
                throw new InvalidOperationException("Native motion requires distinct complete model roots.");
            if (bodyAnimators != null && bodyAnimators.Count != roots.Length)
                throw new ArgumentException("Native body Animator slots must match all model roots.", nameof(bodyAnimators));
            var created = new List<LiveNativeMotionTarget>();
            try
            {
                for (int i = 0; i < roots.Length; i++)
                    created.Add(new LiveNativeMotionTarget(roots[i], library, bodyAnimators?[i]));
                targets = created.ToArray();
            }
            catch (Exception startup)
            {
                var failures = new List<Exception> { startup };
                for (int i = created.Count - 1; i >= 0; i--)
                    try { created[i].Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
                if (failures.Count > 1) throw new AggregateException("Native motion target startup and rollback failed.", failures);
                throw;
            }
        }
        public void SetKeys(LiveTimelineKeyCharaMotionSeqDataList value)
        {
            RequireAlive();
            if (ReferenceEquals(keys, value)) return;
            // Admission belongs to the active interval in Sample. Merely changing sheets
            // must not reject disabled/future/unused override or swap rows.
            SystemMotion?.Reset();
            keys = value; CurrentKey = null; clock.Reset();
        }
        AnimationClip[] ResolveClips(LiveTimelineKeyCharaMotionData key)
        {
            if (clips.TryGetValue(key, out var loaded)) return loaded;
            if (key.IsUseRunMode)
            {
                // The race controller owns this interval. Do not feed its clips to the
                // legacy sampler or abort the other actors, camera and facial updates.
                // Sample already treats a missing primary as an inactive body track.
                loaded = new AnimationClip[3];
                clips.Add(key, loaded);
                Debug.LogWarning($"[LiveMotion] Race override unavailable for actor {actorIndex} at frame {key.frame}; skipping only this body interval.");
                return loaded;
            }
            loaded = new[] { library.Resolve(key.clip, key.motionName), library.Resolve(key.clip2, key.motionName2), library.Resolve(key.clip3, key.motionName3) };
            if (key.SwapMotionDataArray != null && key.SwapMotionDataArray.Length != 0)
            {
                if (swaps == null) throw new InvalidOperationException("Native body-motion swaps require original cast/dress context.");
                var selected = swaps.Select(key);
                if (selected != null)
                {
                    int slot = (int)selected.TargetMotion - 1;
                    // Native loads the last eligible row globally; unsupported target enum
                    // never replaces one of the three ordinary clip slots.
                    var clip = library.Resolve(selected.SwapAnimationClip, selected.SwapMotionName);
                    if (slot >= 0 && slot < loaded.Length) loaded[slot] = clip;
                }
            }
            foreach (var target in targets) foreach (var clip in loaded) target.Register(clip);
            clips.Add(key, loaded); return loaded;
        }
        public bool Sample(int frame, float time, float targetFps, LiveTimelineKeyTimescaleDataList timescales)
        {
            RequireAlive();
            var key = LiveNativeMotionClock.FindPlayingKey(keys, frame);
            CurrentKey = key;
            if (key == null) { SystemMotion?.Reset(); return false; }
            if (key.UseRandomMotionSystemText || key.overrideMotionSysTextId != 0)
            {
                if (SystemMotion == null) throw new InvalidOperationException("Native system-text runtime is not installed for actor " + actorIndex);
                if (SystemMotion.UsesSystemText(key))
                {
                    AnimationTime = clock.Evaluate(key, actorIndex, frame, time, targetFps, timescales);
                    int head = key.motionHeadFrame;
                    if (!key.isMotionHeadFrameAll)
                    {
                        if (key.motionHeadFrameSeparetes == null || actorIndex >= key.motionHeadFrameSeparetes.Length)
                            throw new InvalidOperationException("Native per-actor system-text head frame is missing.");
                        head = key.motionHeadFrameSeparetes[actorIndex];
                    }
                    var sample = SystemMotion.Sample(key, AnimationTime, time, head);
                    foreach (var target in targets) target.SampleSystem(sample);
                    return true;
                }
            }
            SystemMotion?.Reset();
            var selected = ResolveClips(key);
            if (selected[0] == null) return false; // Native absent primary state returns without substituting another motion.
            AnimationTime = clock.Evaluate(key, actorIndex, frame, time, targetFps, timescales);
            // GetAnimationRate0x4E1F650: heightRate,1-heightRate,0 unless the real IK
            // owner supplies rates. Ordinary body clips have no invented third-clip weight.
            Vector3 weights = selected[1] != null || selected[2] != null
                ? IkAnimationRates != null ? IkAnimationRates() : new Vector3(heightRate, 1f - heightRate, 0f)
                : new Vector3(1f, 0f, 0f);
            foreach (var target in targets) target.Sample(selected, weights, AnimationTime, key.loop);
            return true;
        }
        void RequireAlive()
        { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMotionSequence)); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            var failures = new List<Exception>();
            try { SystemMotion?.Reset(); } catch (Exception cleanup) { failures.Add(cleanup); }
            for (int i = targets.Length - 1; i >= 0; i--)
                try { targets[i].Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            SystemMotion = null; IkAnimationRates = null;
            clips.Clear(); keys = null; CurrentKey = null; clock.Reset();
            if (failures.Count != 0) throw new AggregateException("Native motion sequence teardown failed.", failures);
        }
    }
}
