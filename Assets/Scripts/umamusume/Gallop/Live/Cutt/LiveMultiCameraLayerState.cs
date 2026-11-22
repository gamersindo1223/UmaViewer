using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October artifacts/dump.cs TypeDefIndex 28447/28785/28887. Layer groups have
    // their own destination IDs; they are not paired with position/look-at ordinals.
    [Serializable]
    public class LiveTimelineKeyMultiCameraLayerData : LiveTimelineKeyCameraLayerData { }

    [Serializable]
    public class LiveTimelineKeyMultiCameraLayerDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraLayerData> { }

    [Serializable]
    public class LiveTimelineMultiCameraLayerData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "MultiCameraLayer";
        public LiveTimelineKeyMultiCameraLayerDataList keys; // Native 0x20.
        public int MultiCameraNo; // Native 0x28.
    }

    public sealed class LiveMultiCameraLayerState
    {
        private readonly Vector3[] minimum;
        private readonly Vector3[] difference;

        public int Size => minimum.Length;

        public LiveMultiCameraLayerState(int sourceCount)
        {
            if (sourceCount < 0) throw new ArgumentOutOfRangeException(nameof(sourceCount));
            // SetMultiCamera 0x4DF0A01..0x4DF0A68 sizes layer arrays from sources,
            // not the number of authored layer groups or the maximum authored ID.
            minimum = new Vector3[sourceCount];
            difference = new Vector3[sourceCount];
        }

        public void Reset()
        {
            Array.Clear(minimum, 0, Size);
            Array.Clear(difference, 0, Size);
        }

        public void Evaluate(IList<LiveTimelineMultiCameraLayerData> groups, int frame, TimelinePlayerMode mode)
        {
            // AlterUpdate_MultiCameraLayer 0x4DD77B0..0x4DD787F clears every tick,
            // including disabled/before-first/absent tracks (unlike the main camera).
            // Control owns the companion position-offset array and must clear it too.
            Reset();
            if (groups == null) return;

            // 0x4DD793E checks the group ORDINAL against the source cache count;
            // 0x4DD7970..0x4DD798F separately validates its destination MultiCameraNo.
            for (int i = 0; i < groups.Count && i < Size; i++)
            {
                var group = groups[i];
                var keys = group?.keys;
                if (keys == null || keys.thisList == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                    || !keys.EnablePlayModeTimeline(mode)) continue;
                int cameraNo = group.MultiCameraNo;
                if (cameraNo < 0 || cameraNo >= Size) continue;

                LiveTimelineControl.FindTimelineKey(out var current, out var following, keys, frame);
                if (!(current is LiveTimelineKeyMultiCameraLayerData key)) continue;
                Vector3 min = key.offsetMinPosition, max = key.offsetMaxPosition;
                if (following is LiveTimelineKeyMultiCameraLayerData next && next.interpolateType != LiveCameraInterpolateType.None)
                {
                    // 0x4DD7B03..0x4DD7BCC uses the destination key's interpolation
                    // and unbounded component lerps, then stores maximum - minimum.
                    float ratio = LiveTimelineControl.CalculateInterpolationValue(key, next, frame);
                    min = Vector3.LerpUnclamped(min, next.offsetMinPosition, ratio);
                    max = Vector3.LerpUnclamped(max, next.offsetMaxPosition, ratio);
                }
                // 0x4DD7C25..0x4DD7C7C writes in group order. A later valid duplicate
                // replaces this destination; the position-channel duplicate guard does not apply.
                minimum[cameraNo] = min;
                difference[cameraNo] = max - min;
            }
        }

        public bool TryOffset(int cameraNo, float height, out Vector3 offset)
        {
            offset = Vector3.zero;
            if (cameraNo < 0 || cameraNo >= Size || !(height > 0f) || float.IsInfinity(height)) return false;
            // GetCameraLayerOffset 0x4DEB000: positive height is the success gate,
            // even when no layer key wrote this camera. Finite input is a viewer guard.
            // Matching binary 0x4DEB097/0x4DEB0A4 contains 130/60, not metadata 127/55.
            // Height selection (no flags -> 1; selected but missing -> 0) belongs to Control.
            offset = minimum[cameraNo] + difference[cameraNo] * ((height - 130f) / 60f);
            return true;
        }
    }
}
