using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using UnityEngine;

public sealed class GachaPropTrack : IDisposable
{
    public GameObject Root { get; }
    public string SearchId => data.SearchId;
    private readonly TimelineCharaPropData data;
    private readonly Transform parent;
    private readonly GachaAttachmentRegistry registry;
    private readonly GachaClipSampler animation;
    private readonly Transform model;
    private readonly Dictionary<Transform, (Transform parent, Vector3 position, Quaternion rotation, Vector3 scale, bool active)> baseline
        = new Dictionary<Transform, (Transform, Vector3, Quaternion, Vector3, bool)>();
    private Transform attachment;
    private bool detached, world, inheritScale;
    private Vector3 detachedPosition;
    private Quaternion detachedRotation = Quaternion.identity;
    private Vector3 detachedScale = Vector3.one;
    private int previousKey = -1;

    public GachaPropTrack(TimelineCharaPropData source, Transform owner, GachaAttachmentRegistry targets)
    {
        data = source ?? throw new ArgumentNullException(nameof(source));
        parent = owner;
        registry = targets;
        if (data._keys._charaPropPrefab == null) throw new InvalidOperationException("Missing authored prop: " + source._name);
        Root = new GameObject(source._name);
        Root.transform.SetParent(parent, false);
        var instance = UnityEngine.Object.Instantiate(data._keys._charaPropPrefab, Root.transform);
        instance.name = data._keys._charaPropPrefab.name;
        model = instance.transform;
        // Native temporary-parent flag separates animation-local root motion from attachment placement.
        var animator = instance.GetComponent<Animator>();
        if (animator == null) animator = instance.AddComponent<Animator>();
        animation = new GachaClipSampler(animator, source._name);
        foreach (var node in Root.GetComponentsInChildren<Transform>(true))
            baseline[node] = (node.parent, node.localPosition, node.localRotation, node.localScale, node.gameObject.activeSelf);
        Root.SetActive(false);
        registry.RegisterProp(source.SearchId, model);
    }

    public void Evaluate(float seconds)
    {
        var keys = data._keys.thisList;
        int index = GachaTimelineMath.Find(keys, GachaTimelineMath.Frame(seconds));
        if (index < 0) { Root.SetActive(false); return; }
        if (index < previousKey) Reset();
        var key = keys[index];
        for (int i = previousKey + 1; i <= index; i++) ApplyAttachment(keys[i]);
        previousKey = index;
        Root.SetActive(key.IsVisible);
        if (!key.IsVisible) return;
        if (key.IsReferenceAttachCharaVisibleState)
        {
            int target = key.AttachIndex < 0 ? data._keys.AttachCharacterIndex : key.AttachIndex;
            var character = registry.Character(target);
            if (character != null && !character.gameObject.activeSelf) { Root.SetActive(false); return; }
        }
        if (key._clip != null && !key.IsStop)
        {
            // Native AlterUpdate_Animation0x488DD00 searches backward for IsPlay, but
            // falls back to THIS key when none exists. It still samples IsPlay=false.
            int origin = index;
            if (!key.IsPlay)
                for (int i = index - 1; i >= 0; i--) if (keys[i].IsPlay) { origin = i; break; }
            if (key._isValidTimeScaleCurve) throw new NotSupportedException("Prop timescale integration is not decoded: " + data._name);
            float local = seconds - GachaTimelineMath.Seconds(keys[origin]._frame);
            if (key._motionHeadTime?._isValid == true) local -= key._motionHeadTime._value;
            if (key._playSpeed?._isValid == true) local *= key._playSpeed._value;
            float length = key._playLength?._isValid == true ? key._playLength._value : key._clip.length;
            if (length > 0) local *= key._clip.length / length;
            animation.Sample(key._clip, Mathf.Max(0, local));
        }
        var next = index + 1 < keys.Count ? keys[index + 1] : null;
        // Native prop interpolation channels: position8, rotation9, scale10 (0x48910B0/1ED0/2760).
        Vector3 pos = key.IsUsePosition ? Blend(key._pos, next?._pos ?? key._pos, 8) : Vector3.zero;
        Quaternion rotation = key.IsUseRotation ? Quaternion.Euler(Blend(key._rot, next?._rot ?? key._rot, 9)) : Quaternion.identity;
        Vector3 scale = key.IsUseScale ? Blend(key._scale, next?._scale ?? key._scale, 10) : Vector3.one;
        Transform anchor = attachment != null ? attachment : parent;
        Vector3 anchorPos = detached ? detachedPosition : anchor != null ? anchor.position : Vector3.zero;
        Quaternion anchorRot = detached ? detachedRotation : anchor != null ? anchor.rotation : Quaternion.identity;
        Vector3 anchorScale = detached ? detachedScale : anchor != null ? anchor.lossyScale : Vector3.one;
        // TimelineCharaProp.UpdatePropTransform0x489AC00: offset is rotated, NOT multiplied by anchor scale.
        Root.transform.SetPositionAndRotation(world ? pos + detachedPosition : anchorPos + anchorRot * pos,
            world ? detachedRotation * rotation : anchorRot * rotation);
        Vector3 targetScale = inheritScale ? Vector3.Scale(scale, anchorScale) : scale;
        Root.transform.localScale = Divide(targetScale, parent != null ? parent.lossyScale : Vector3.one);
        if (key.IsUseFillColor) SetColor("_Color", key.FillColor);
        if (key.IsEmissiveColor) SetColor("_EmissionColor", key.EmissiveColor);

        Vector3 Blend(Vector3 a, Vector3 b, int channel)
            => Vector3.LerpUnclamped(a, b, GachaTimelineMath.Ratio(key, next, next?._params, channel, seconds));
    }

    private void ApplyAttachment(TimelineKeyCharaPropData key)
    {
        if (key.IsAttach)
        {
            attachment = registry.Resolve(key.AttachIndex, key.AttachLocatorSearchId, key.AttachLocator, data._keys.AttachCharacterIndex);
            if (attachment == null) throw new InvalidOperationException("Unresolved prop attachment: " + data._name + " / " + key.AttachIndex + " / " + key.AttachLocator);
            detached = false;
            detachedPosition = Vector3.zero; detachedRotation = Quaternion.identity; detachedScale = Vector3.one;
            world = key.IsUseWorldSpace; inheritScale = key.IsUseAttachScale;
        }
        else if (key.IsDetach)
        {
            bool preserve = key.IsDetachStayTransform && attachment != null;
            if (preserve)
            {
                // Native snapshots the attachment frame, not the animated prop's final world pose.
                detachedPosition = attachment.position; detachedRotation = attachment.rotation; detachedScale = attachment.lossyScale;
            }
            else { detachedPosition = Vector3.zero; detachedRotation = Quaternion.identity; detachedScale = Vector3.one; }
            attachment = null; detached = true; world = key.IsUseWorldSpace;
        }
    }

    private void SetColor(string property, Color value)
    {
        foreach (var renderer in Root.GetComponentsInChildren<Renderer>(true))
        {
            var block = new MaterialPropertyBlock(); renderer.GetPropertyBlock(block);
            block.SetColor(property, value); renderer.SetPropertyBlock(block);
        }
    }
    internal static Vector3 Divide(Vector3 value, Vector3 denominator) => new Vector3(
        denominator.x != 0 ? value.x / denominator.x : 0,
        denominator.y != 0 ? value.y / denominator.y : 0,
        denominator.z != 0 ? value.z / denominator.z : 0);

    public void Reset()
    {
        foreach (var item in baseline)
        {
            if (item.Key == null) continue;
            item.Key.SetParent(item.Value.parent, false);
            item.Key.localPosition = item.Value.position; item.Key.localRotation = item.Value.rotation;
            item.Key.localScale = item.Value.scale; item.Key.gameObject.SetActive(item.Value.active);
        }
        foreach (var renderer in Root.GetComponentsInChildren<Renderer>(true)) renderer.SetPropertyBlock(null);
        attachment = null; detached = world = inheritScale = false;
        detachedPosition = Vector3.zero; detachedRotation = Quaternion.identity; detachedScale = Vector3.one;
        previousKey = -1;
    }
    public void Dispose() { animation.Dispose(); if (Root != null) UnityEngine.Object.Destroy(Root); }
}
