using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using UnityEngine;

// SetUpCuttMulti 0x4704720 inserts OffsetNode ABOVE CutInCameraRoot,
// not under the animated camera. The count offset is in stage space.
public sealed class GachaStageCamera
{
    [Serializable]
    public sealed class ZoomSettings
    {
        public Vector3[] OffsetPosArray;
        public int EndFrame, Frame;
    }

    // Event JSON uses public "keys", NOT the typetree's m_Curve representation.
    [Serializable]
    public sealed class CurveKey
    {
        public float time, value, inTangent, outTangent, inWeight, outWeight;
        public int weightedMode, tangentMode;
    }

    [Serializable]
    public sealed class CurveSettings
    {
        public CurveKey[] keys;
        public int preWrapMode, postWrapMode;

        public AnimationCurve CreateCurve()
        {
            if (keys == null || keys.Length == 0)
                throw new InvalidOperationException("Missing authored gacha pan curve.");
            var result = new Keyframe[keys.Length];
            for (int i = 0; i < result.Length; i++)
            {
                var key = keys[i] ?? throw new InvalidOperationException("Null gacha pan curve key.");
                result[i] = new Keyframe(key.time, key.value, key.inTangent, key.outTangent,
                    key.inWeight, key.outWeight) { weightedMode = (WeightedMode)key.weightedMode };
            }
            return new AnimationCurve(result)
            {
                preWrapMode = (WrapMode)preWrapMode,
                postWrapMode = (WrapMode)postWrapMode
            };
        }
    }

    [Serializable]
    public sealed class PanSettings
    {
        public bool TargetPosOverride, PanTimeOverride;
        public Vector3[] TargetPosArray;
        public int[] PanFrameArray, ShakeStopFrameArray;
        public float GateDistance, GateMoveTime;
        public CurveSettings More5Curve, Less5Curve;
        public int CountBorder, SkipForEndFrame, Frame;
    }

    public readonly struct State
    {
        public readonly Vector3 Offset;
        // Hold only the camera clip; other channels continue. The OWNER must
        // seek every channel when JumpFrame >= 0, not just its camera sampler.
        public readonly float CameraMotionTime;
        public readonly bool HoldCameraMotion, ShakeEnabled, HidePanEffects;
        public readonly int JumpFrame;

        internal State(Vector3 offset, float motionTime, bool hold, bool shake, bool hide, int jump)
        {
            Offset = offset; CameraMotionTime = motionTime; HoldCameraMotion = hold;
            ShakeEnabled = shake; HidePanEffects = hide; JumpFrame = jump;
        }
    }

    private sealed class Pan
    {
        public PanSettings Settings;
        public AnimationCurve More, Less;
    }

    private readonly List<ZoomSettings> zooms = new List<ZoomSettings>();
    private readonly List<Pan> pans = new List<Pan>();
    public int CountIndex { get; }
    // AlterLateUpdate 0x4815130 guards BOTH helpers with index >= 1 && index < 9.
    // Ten uses the authored moving camera; single uses its separate timeline.
    public bool UsesCountOverride => CountIndex >= 1 && CountIndex < 9;

    public GachaStageCamera(TimelineKeyEventDataList events, int drawCount, int entryFrame = 0)
    {
        if (drawCount < 1 || drawCount > 10) throw new ArgumentOutOfRangeException(nameof(drawCount));
        CountIndex = drawCount - 1;
        if (events?.thisList == null) return;
        foreach (var key in events.thisList)
        {
            // Event12/13.IsFireOldFrame0x5BDDD0: skip events before entry.
            if (key._frame < entryFrame) continue;
            foreach (var item in key.eventList)
            {
                if (item.eventId == 12)
                {
                    var setting = Read<ZoomSettings>(item.serializedParamter);
                    setting.Frame = key._frame;
                    RequireIndex(setting.OffsetPosArray, CountIndex, "OffsetPosArray");
                    if (setting.EndFrame < setting.Frame) throw new InvalidOperationException("Gacha zoom ends before its event.");
                    zooms.Add(setting);
                }
                else if (item.eventId == 13)
                {
                    var setting = Read<PanSettings>(item.serializedParamter);
                    setting.Frame = key._frame;
                    if (setting.TargetPosOverride) RequireIndex(setting.TargetPosArray, CountIndex, "TargetPosArray");
                    if (setting.PanTimeOverride)
                    {
                        RequireIndex(setting.PanFrameArray, CountIndex, "PanFrameArray");
                        RequireIndex(setting.ShakeStopFrameArray, CountIndex, "ShakeStopFrameArray");
                    }
                    if (setting.More5Curve == null || setting.Less5Curve == null)
                        throw new InvalidOperationException("Missing authored gacha pan curves.");
                    if (PanEnd(setting, CountIndex) < GachaTimelineMath.Seconds(setting.Frame))
                        throw new InvalidOperationException("Gacha pan ends before its event.");
                    pans.Add(new Pan { Settings = setting, More = setting.More5Curve.CreateCurve(), Less = setting.Less5Curve.CreateCurve() });
                }
            }
        }
        zooms.Sort((a, b) => a.Frame.CompareTo(b.Frame));
        pans.Sort((a, b) => a.Settings.Frame.CompareTo(b.Settings.Frame));
    }

    public State Evaluate(float time)
    {
        if (float.IsNaN(time) || float.IsInfinity(time)) throw new ArgumentOutOfRangeException(nameof(time));
        if (!UsesCountOverride) return new State(Vector3.zero, time, false, true, false, -1);
        int frame = GachaTimelineMath.Frame(time);
        Vector3 offset = Vector3.zero;
        ZoomSettings zoom = null;
        foreach (var item in zooms) { if (item.Frame > frame) break; zoom = item; }
        if (zoom != null) offset = ZoomOffset(zoom, CountIndex, time, offset);
        Pan pan = null;
        foreach (var item in pans) { if (item.Settings.Frame > frame) break; pan = item; }
        if (pan == null) return new State(offset, time, false, true, false, -1);
        var data = pan.Settings;
        float start = GachaTimelineMath.Seconds(data.Frame);
        // 0x483F460 uses strictly greater, not greater-or-equal.
        if (time <= start) return new State(offset, time, false, true, false, -1);
        float end = PanEnd(data, CountIndex);
        if (time >= end)
        {
            // EndCameraPanAnimation 0x482BC10: seek to SkipForEndFrame+1,
            // resume camera, zero OffsetNode, re-enable shake, hide effects.
            int jump = checked(data.SkipForEndFrame + 1);
            // Reconstruct after a seek without requesting the same jump forever.
            bool alreadyBeyondJump = time >= GachaTimelineMath.Seconds(jump);
            return new State(Vector3.zero, alreadyBeyondJump ? time : GachaTimelineMath.Seconds(jump),
                false, true, true, alreadyBeyondJump ? -1 : jump);
        }
        offset = PanOffset(data, CountIndex, time, offset,
            CountIndex < data.CountBorder ? pan.Less : pan.More);
        float shakeEnd = data.PanTimeOverride
            ? GachaTimelineMath.Seconds(data.ShakeStopFrameArray[CountIndex]) : end;
        return new State(offset, start, true, time < shakeEnd, false, -1);
    }

    public static Vector3 ZoomOffset(ZoomSettings setting, int countIndex, float time, Vector3 previous)
    {
        RequireIndex(setting.OffsetPosArray, countIndex, "OffsetPosArray");
        // 0x483F640 overwrites X/Z, preserves Y. It is NOT a tween.
        if (time < GachaTimelineMath.Seconds(setting.Frame) || time > GachaTimelineMath.Seconds(setting.EndFrame))
            return Vector3.zero;
        Vector3 authored = setting.OffsetPosArray[countIndex];
        return new Vector3(authored.x, previous.y, authored.z);
    }

    public static float PanEnd(PanSettings setting, int countIndex)
    {
        if (countIndex < 0) throw new ArgumentOutOfRangeException(nameof(countIndex));
        if (setting.PanTimeOverride)
        {
            RequireIndex(setting.PanFrameArray, countIndex, "PanFrameArray");
            return GachaTimelineMath.Seconds(setting.PanFrameArray[countIndex]);
        }
        // Event setter 0x483A600 uses INDEX * GateMoveTime, not draw count.
        return GachaTimelineMath.Seconds(setting.Frame) + countIndex * setting.GateMoveTime;
    }

    public static Vector3 PanOffset(PanSettings setting, int countIndex, float time,
        Vector3 previous, AnimationCurve curve, Vector3 nativeStartPosition = default)
    {
        if (curve == null || curve.length == 0) throw new InvalidOperationException("Missing authored gacha pan curve.");
        float start = GachaTimelineMath.Seconds(setting.Frame);
        float end = PanEnd(setting, countIndex);
        float target;
        if (setting.TargetPosOverride)
        {
            RequireIndex(setting.TargetPosArray, countIndex, "TargetPosArray");
            target = setting.TargetPosArray[countIndex].x;
        }
        else
        {
            // _startPos is zero in ctor0x483FE30. The setter generates three
            // components, but UpdateGachaCameraPanPosition only uses X.
            target = (countIndex + 1) * setting.GateDistance + nativeStartPosition.x;
        }
        float ratio = end > start ? Mathf.Clamp01((time - start) / (end - start)) : (time > start ? 1 : 0);
        // x64 0x483F306..3CF: clamp ratio, evaluate curve, multiply target.x.
        // There is no start-position lerp and no Y/Z pan.
        return new Vector3(target * curve.Evaluate(ratio), previous.y, previous.z);
    }

    public static Vector3 ComposePosition(Vector3 offsetNode, Vector3 followPosition, Quaternion followRotation,
        float modelScale, Vector3 motionPosition, Quaternion motionRotation, Vector3 cameraChildPosition,
        Vector3 defaultResultPosition)
    {
        if (!(modelScale > 0) || float.IsInfinity(modelScale)) throw new ArgumentOutOfRangeException(nameof(modelScale));
        // 0x3201B30: default / model scale goes into the animated camera offset.
        // 0x4704720: count offset stays ABOVE the scaled/followed camera.
        // followPosition is the sampled locator BEFORE the actor default offset.
        return offsetNode + followPosition + followRotation * (modelScale *
            (motionPosition + defaultResultPosition / modelScale + motionRotation * cameraChildPosition));
    }

    private static T Read<T>(string json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json)) throw new InvalidOperationException("Missing gacha camera event JSON.");
        return JsonUtility.FromJson<T>(json) ?? throw new InvalidOperationException("Invalid gacha camera event JSON.");
    }

    private static void RequireIndex<T>(T[] items, int index, string name)
    {
        if (items == null || index < 0 || index >= items.Length)
            throw new InvalidOperationException("Gacha " + name + " has no count-index " + index + ".");
    }
}
