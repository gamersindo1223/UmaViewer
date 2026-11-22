using System;
using Gallop.CutIn.Cutt;
using UnityEngine;

// October TimelineCharacter._positionLocator is independent of model visibility.
// SetAnimationTime0x4FB9AB0 always reaches UpdateAnimation_Position0x4FBB760;
// GetCharaFollowInfo0x4B77940 reads this locator's LOCAL pose, not the model container.
public sealed class GachaPositionSampler : IDisposable
{
    readonly GameObject root;
    readonly GachaClipSampler sampler;
    bool disposed;
    public Transform Locator => root != null ? root.transform : null;
    public bool HasClip { get; private set; }

    public GachaPositionSampler(Transform owner)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        root = new GameObject("Gacha independent position locator");
        root.transform.SetParent(owner, false);
        sampler = new GachaClipSampler(root.AddComponent<Animator>(), root.name);
    }

    public void Sample(TimelineKeyCharacterMotionData key, float time)
    {
        if (disposed) throw new ObjectDisposedException(nameof(GachaPositionSampler));
        var clip = key?._positionClip;
        if (clip == null) { Reset(); return; }
        float local = GachaTimelineMath.MotionTime(time, key._frame, key._motionHeadTime, key._playSpeed,
            key._isPositionClipHeadTime, key._positionClipHeadTime, key._positionClipPlaySpeed, clip.length, key._loop);
        sampler.Sample(clip, local);
        HasClip = true;
    }

    public bool ApplyTo(Transform model, Vector3 worldOffset)
    {
        if (disposed || !HasClip || model == null) return false;
        // CutInPositionLocator.AlterLateUpdate0x4F711B0 overrides character-key
        // placement when bound: position+world offset, locator rotation (gacha's
        // offset rotation is identity). Neither offset nor position uses BodyScale.
        model.SetPositionAndRotation(Locator.position + worldOffset, Locator.rotation);
        return true;
    }

    public void Reset()
    {
        if (disposed) return;
        sampler.Clear();
        HasClip = false;
        root.transform.localPosition = Vector3.zero;
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        sampler.Dispose();
        if (root != null)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(root);
            else UnityEngine.Object.DestroyImmediate(root);
        }
    }
}
