using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public static class LiveMonitorControlEvaluator
    {
        // AlterUpdate_MonitorControl0x4DD6B40: integer frame, NEXT interpolation, unclamped components.
        public static bool TryEvaluate(LiveTimelineMonitorControlData group, int frame, TimelinePlayerMode mode,
            out MonitorControlUpdateInfo info)
        {
            info = default;
            var keys = group?.keys;
            if (keys == null || keys.Count == 0 || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                || !keys.EnablePlayModeTimeline(mode)) return false;
            LiveTimelineControl.FindTimelineKey(out var current, out var following, keys, frame);
            if (!(current is LiveTimelineKeyMonitorControlData key)) return false;
            var next = following as LiveTimelineKeyMonitorControlData;
            float t = next != null && next.interpolateType != LiveCameraInterpolateType.None
                ? LiveTimelineControl.CalculateInterpolationValue(key, next, frame) : 0f;
            if (next == null || next.interpolateType == LiveCameraInterpolateType.None) next = key;
            info = new MonitorControlUpdateInfo
            {
                progressTime = (frame - key.frame) / LiveTimelineControl.kTargetFpsF,
                TimelineNameHash = LiveBgColor2Evaluator.NameHash(group.name),
                pos = Vector2.LerpUnclamped(key.position, next.position, t),
                size = Vector2.LerpUnclamped(key.size, next.size, t),
                speed = Mathf.LerpUnclamped(key.speed, next.speed, t),
                blendFactor = Mathf.LerpUnclamped(key.blendFactor, next.blendFactor, t),
                colorFade = Color.LerpUnclamped(key.colorFade, next.colorFade, t),
                BaseColor = Color.LerpUnclamped(key.BaseColor, next.BaseColor, t),
                CrossFadeRate = Mathf.LerpUnclamped(key.CrossFadeRate, next.CrossFadeRate, t),
                FilterTexScale = Mathf.LerpUnclamped(key.FilterTexScale, next.FilterTexScale, t),
                multiFlag = key.IsMultiFlag,
                dispID = key.dispID,
                textureLabel = key.outputTextureLabel,
                reversePlayFlag = key.IsReversePlayFlag,
                playStartOffsetFrame = key.playStartOffsetFrame,
                IsUseMonitorCamera = key.IsMonitorCameraFlag,
                IsForcedUseMonitorCamera = key.IsForcedUseMonitorCamera,
                IsRenderQueue = key.IsRenderQueue,
                RenderQueueNo = key.RenderQueueNo,
                DispID2 = key.DispID2,
                ChangeUVSettingArray = key.ChangeUVSettingArray,
                LightImageNo = key.LightImageNo,
                LightImageNo2 = key.LightImageNo2,
                ExtraContent = key.extraContent,
                AspectRatio = (float)group.AspectRatio.x / group.AspectRatio.y,
                IsEnabledBlendMode = key.IsEnabledBlendMode,
                SrcBlendMode = key.SrcBlendMode,
                DstBlendMode = key.DstBlendMode,
                UseMonitorCameraIndex = -1
            };
            return true;
        }
    }

    // Reset at AlterUpdate start; controls run there; cameras consume successful usage in AlterLateUpdate.
    public sealed class LiveMonitorUsageState
    {
        private readonly bool[] usedSource;
        private readonly bool[] usesRenderTexture;
        public int SourceCount => usedSource.Length;
        public LiveMonitorUsageState(int sourceCount)
        {
            if (sourceCount < 0) throw new ArgumentOutOfRangeException(nameof(sourceCount));
            usedSource = new bool[sourceCount]; usesRenderTexture = new bool[sourceCount];
        }
        public void Reset() { Array.Clear(usedSource, 0, usedSource.Length); Array.Clear(usesRenderTexture, 0, usesRenderTexture.Length); }
        public bool IsUsedSource(int source) => (uint)source < usedSource.Length && usedSource[source];
        // Native0x4DD7266 indexes this array by CONTROL ORDINAL, not returned source index.
        public bool IsUseRenderTextureForMonitor(int index) => (uint)index < usesRenderTexture.Length && usesRenderTexture[index];
        public void RecordConsumerResult(int controlOrdinal, int source)
        {
            if (source < 0) return;
            if ((uint)source >= usedSource.Length) throw new ArgumentOutOfRangeException(nameof(source));
            usedSource[source] = true;
            if ((uint)controlOrdinal < usesRenderTexture.Length) usesRenderTexture[controlOrdinal] = true;
        }
        public int Dispatch(IList<LiveTimelineMonitorControlData> groups, int frame, TimelinePlayerMode mode,
            MonitorControlUpdateInfoDelegate consumer)
        {
            // Reset only the per-control flags here: other native users may already mark source demand.
            Array.Clear(usesRenderTexture, 0, usesRenderTexture.Length);
            if (consumer == null || groups == null) return 0;
            int delivered = 0;
            for (int i = 0; i < groups.Count; i++)
            {
                if (!LiveMonitorControlEvaluator.TryEvaluate(groups[i], frame, mode, out var info)) continue;
                consumer(ref info);
                RecordConsumerResult(i, info.UseMonitorCameraIndex);
                delivered++;
            }
            return delivered;
        }
        //0x4DD6850..0x4DD6884: IsMonitor=true uses the authored enable; false uses successful RT demand.
        public bool CameraEnabled(int index, bool keyEnable, bool isMonitorQualityEnabled)
            => isMonitorQualityEnabled ? keyEnable : IsUsedSource(index);
    }
}
