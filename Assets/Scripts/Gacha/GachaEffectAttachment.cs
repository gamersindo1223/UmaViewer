using System;
using Gallop.CutIn.Cutt;
using UnityEngine;

// CutInTimelineAttachModule0x48C2290/0x48C2E40: keep attachment axes independent.
// A real Transform parent cannot represent position-only attachment without leaking rotation/scale.
public sealed class GachaEffectAttachment
{
    private readonly Transform owner, session;
    private readonly GachaAttachmentRegistry registry;
    private Transform target;
    private TimelineKeyEffectData attachment;
    private Vector3 detachPosition, detachScale = Vector3.one;
    private Quaternion detachRotation = Quaternion.identity;
    private bool detached;
    private int previousKey = -1;

    public GachaEffectAttachment(Transform owner, Transform session, GachaAttachmentRegistry registry)
    { this.owner = owner; this.session = session; this.registry = registry; }

    public void Evaluate(System.Collections.Generic.IReadOnlyList<TimelineKeyEffectData> keys, int index, float time)
    {
        if (index < previousKey) Reset();
        for (int i = previousKey + 1; i <= index; i++)
        {
            var command = keys[i];
            if (command._attach)
            {
                target = registry.Resolve(command._attachCharacterIndex, command._attachLocatorSearchId, command._attachLocator);
                if (target == null) throw new InvalidOperationException("Unresolved effect attachment: " + command._attachCharacterIndex + " / " + command._attachLocator);
                if (target == owner || target.IsChildOf(owner)) throw new InvalidOperationException("Cyclic effect attachment.");
                attachment = command;
                detached = false; detachPosition = Vector3.zero; detachRotation = Quaternion.identity; detachScale = Vector3.one;
            }
            else if (command._detach)
            {
                if (command._detachStayTransform && target != null)
                { detachPosition = target.position; detachRotation = target.rotation; detachScale = target.lossyScale; }
                else { detachPosition = Vector3.zero; detachRotation = Quaternion.identity; detachScale = Vector3.one; }
                target = null; attachment = null; detached = true;
            }
        }
        previousKey = index;
        var key = keys[index];
        var next = index + 1 < keys.Count ? keys[index + 1] : null;
        Vector3 position = key._usePosition ? Blend(key._pos, next?._pos ?? key._pos, 0) : Vector3.zero;
        Quaternion rotation = key._useRotation ? Quaternion.Euler(Blend(key._rot, next?._rot ?? key._rot, 1)) : Quaternion.identity;
        Vector3 scale = key._useScale ? Blend(key._scale, next?._scale ?? key._scale, 2) : Vector3.one;
        Vector3 origin = session != null ? session.position : Vector3.zero;
        Quaternion basis = session != null ? session.rotation : Quaternion.identity;
        Vector3 inherited = Vector3.one;
        Quaternion positionBasis = basis;
        if (target != null && attachment != null)
        {
            if (attachment._attachUsePos)
            {
                Vector3 p = target.position;
                origin = new Vector3(attachment._attachUsePosX ? p.x : origin.x,
                    attachment._attachUsePosY ? p.y : origin.y, attachment._attachUsePosZ ? p.z : origin.z);
                // Legacy effect UpdateTransform0x485F730 rotates the offset by locator *
                // authored rotation independently of the orientation-inheritance flag.
                positionBasis = target.rotation * rotation;
            }
            if (attachment._attachUseRot) basis = target.rotation;
            if (attachment._attachUseScale) inherited = target.lossyScale;
        }
        else if (detached)
        { origin = detachPosition; basis = positionBasis = detachRotation; inherited = detachScale; }
        if (key._useWorldSpace && !detached) { origin = Vector3.zero; basis = positionBasis = Quaternion.identity; }
        if (key._useLocalRotation) rotation *= Quaternion.Euler(key._localRot);
        owner.SetPositionAndRotation(origin + positionBasis * position, basis * rotation);
        owner.localScale = GachaPropTrack.Divide(Vector3.Scale(scale, inherited), session != null ? session.lossyScale : Vector3.one);

        Vector3 Blend(Vector3 a, Vector3 b, int channel)
            => Vector3.LerpUnclamped(a, b, GachaTimelineMath.Ratio(key, next, next?._params, channel, time));
    }

    public void Reset()
    {
        target = null; attachment = null; previousKey = -1; detached = false;
        detachPosition = Vector3.zero; detachRotation = Quaternion.identity; detachScale = Vector3.one;
    }
}
