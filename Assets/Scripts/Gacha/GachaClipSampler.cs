using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Session-owned graph: imported clips are never renamed or given synthetic AnimationEvents.
public sealed class GachaClipSampler : IDisposable
{
    private readonly PlayableGraph _graph;
    private readonly AnimationMixerPlayable _mixer;
    private readonly Dictionary<AnimationClip, AnimationClipPlayable> _clips = new Dictionary<AnimationClip, AnimationClipPlayable>();
    private AnimationClip _current;

    public GachaClipSampler(Animator animator, string name)
    {
        animator.runtimeAnimatorController = null;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        animator.applyRootMotion = false;
        animator.fireEvents = false;
        _graph = PlayableGraph.Create(name);
        _graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
        _mixer = AnimationMixerPlayable.Create(_graph, 1);
        var output = AnimationPlayableOutput.Create(_graph, name, animator);
        output.SetSourcePlayable(_mixer);
        _graph.Play();
    }

    public void Sample(AnimationClip clip, float seconds)
    {
        if (clip == null) return;
        if (!_clips.TryGetValue(clip, out var playable))
        {
            playable = AnimationClipPlayable.Create(_graph, clip);
            playable.SetSpeed(0);
            playable.SetApplyFootIK(false);
            playable.SetApplyPlayableIK(false);
            _clips.Add(clip, playable);
        }
        if (_current != clip)
        {
            if (_current != null) _graph.Disconnect(_mixer, 0);
            _graph.Connect(playable, 0, _mixer, 0);
            _mixer.SetInputWeight(0, 1);
            _current = clip;
        }
        playable.SetTime(seconds);
        _graph.Evaluate(0);
    }

    // A valid-null native clip assignment removes this track's contribution. It does
    // not restore the whole hierarchy or keep an old clip connected to the output.
    public void Clear()
    {
        if (_current == null || !_graph.IsValid()) return;
        _graph.Disconnect(_mixer, 0);
        _mixer.SetInputWeight(0, 0);
        _current = null;
    }

    public void Dispose()
    {
        if (_graph.IsValid()) _graph.Destroy();
        _clips.Clear();
    }
}
