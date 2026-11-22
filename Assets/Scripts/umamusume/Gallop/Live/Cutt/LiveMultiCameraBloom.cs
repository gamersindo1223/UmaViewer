using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Gallop.Live.Cutt
{
    // October dump TypeDefIndex28899/28901: group.MultiCameraNo +0x20, keys +0x28.
    // This is an effect destination, not an ordinal join to multiCameraPosKeys.
    [Serializable]
    public class LiveTimelineMultiCameraPostEffect : ILiveTimelineGroupDataWithName
    {
        public int MultiCameraNo;
    }

    [Serializable]
    public class LiveTimelineKeyMultiCameraPostEffectBloomDiffusionData : LiveTimelineKeyPostEffectBloomDiffusionData { }

    [Serializable]
    public class LiveTimelineKeyMultiCameraPostEffectBloomDiffusionDataList
        : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraPostEffectBloomDiffusionData> { }

    [Serializable]
    public class LiveTimelineMultiCameraPostEffectBloomDiffusionData : LiveTimelineMultiCameraPostEffect
    {
        public LiveTimelineKeyMultiCameraPostEffectBloomDiffusionDataList keys;
        public ILiveTimelineKeyDataList GetKeyList() { return keys; }
    }

    // October TypeDefIndex28551, unboxed offsets0x00..0x2C. Values are carried even
    // when disabled: selecting a draw variant, not modifying authored thresholds, gates rendering.
    public struct PostEffectUpdateInfo_BloomDiffusion
    {
        public bool IsEnableBloom;
        public float bloomDofWeight;
        public float threshold;
        public float intensity;
        public float BloomBlurSize;
        public int BloomBlendMode;
        public bool isEnabledDiffusion;
        public float diffusionBlurSize;
        public float diffusionBright;
        public float diffusionThreshold;
        public float diffusionSaturation;
        public float diffusionContrast;
    }

    public delegate void MultiCameraBloomDiffusionUpdateInfoDelegate(
        ref PostEffectUpdateInfo_BloomDiffusion updateInfo, int multiCameraNo);

    public static class LiveMultiCameraBloomEvaluator
    {
        // Defaults come from executable Parameter.Default0x511CE60, not from a song or
        // main-camera JSON. MultiCameraImageEffect does not inherit LiveImageEffect defaults.
        public static PostEffectUpdateInfo_BloomDiffusion NativeDefault()
        {
            return new PostEffectUpdateInfo_BloomDiffusion
            {
                IsEnableBloom = false, isEnabledDiffusion = false,
                bloomDofWeight = 0f, threshold = 0.25f, intensity = 0.75f,
                BloomBlurSize = 1f, BloomBlendMode = 1,
                diffusionBlurSize = 1f, diffusionBright = 1f,
                diffusionThreshold = 0f, diffusionSaturation = 1f, diffusionContrast = 1f
            };
        }

        // SetupBloomDiffusionUpdateInfo0x4DF0DE0. All interpolation uses the integer
        // show frame and next-key interpolation. In particular weight is NOT a held field.
        public static PostEffectUpdateInfo_BloomDiffusion Sample(
            LiveTimelineKeyPostEffectBloomDiffusionData current,
            LiveTimelineKeyPostEffectBloomDiffusionData next, int frame)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            var value = new PostEffectUpdateInfo_BloomDiffusion
            {
                IsEnableBloom = current.IsEnabledBloom,
                isEnabledDiffusion = current.IsEnabledDiffusion,
                bloomDofWeight = current.bloomDofWeight,
                threshold = current.threshold,
                intensity = current.intensity,
                BloomBlurSize = current.BloomBlurSize,
                BloomBlendMode = current.BloomBlendMode,
                diffusionBlurSize = current.diffusionBlurSize,
                diffusionBright = current.diffusionBright,
                diffusionThreshold = current.diffusionThreshold,
                diffusionSaturation = current.diffusionSaturation,
                diffusionContrast = current.diffusionContrast
            };
            if (next == null || next.interpolateType == LiveCameraInterpolateType.None) return value;
            float t = LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
            value.bloomDofWeight = Lerp(current.bloomDofWeight, next.bloomDofWeight, t);
            value.threshold = Lerp(current.threshold, next.threshold, t);
            value.intensity = Lerp(current.intensity, next.intensity, t);
            value.BloomBlurSize = Lerp(current.BloomBlurSize, next.BloomBlurSize, t);
            // 0x4DF0F19..0x4DF0F32 requires BOTH diffusion enable bits before interpolation.
            if (current.IsEnabledDiffusion && next.IsEnabledDiffusion)
            {
                value.diffusionBlurSize = Lerp(current.diffusionBlurSize, next.diffusionBlurSize, t);
                value.diffusionBright = Lerp(current.diffusionBright, next.diffusionBright, t);
                value.diffusionThreshold = Lerp(current.diffusionThreshold, next.diffusionThreshold, t);
                value.diffusionSaturation = Lerp(current.diffusionSaturation, next.diffusionSaturation, t);
                value.diffusionContrast = Lerp(current.diffusionContrast, next.diffusionContrast, t);
            }
            return value;
        }

        // AlterUpdate_MultiCameraPostEffect_BloomDiffusion0x4DD9220.
        // Disabled/play-mode mismatch CONTINUES; missing current key RETURNS from this
        // entire family (0x4DD948C ->0x4DD9559). Duplicate IDs deliver sequentially.
        // A null carrier/list is malformed native input; tolerate it here without fabricating a sample.
        public static void Dispatch(IReadOnlyList<LiveTimelineMultiCameraPostEffectBloomDiffusionData> groups,
            int frame, TimelinePlayerMode playMode, MultiCameraBloomDiffusionUpdateInfoDelegate deliver)
        {
            if (groups == null || deliver == null) return;
            for (int i = 0; i < groups.Count; i++)
            {
                var group = groups[i];
                var keys = group?.keys;
                if (keys == null || keys.thisList == null) continue;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(playMode)) continue;
                LiveTimelineControl.FindTimelineKey(out var current, out var next, keys, frame);
                if (current == null) return;
                var value = Sample((LiveTimelineKeyPostEffectBloomDiffusionData)current,
                    next as LiveTimelineKeyPostEffectBloomDiffusionData, frame);
                deliver(ref value, group.MultiCameraNo);
            }
        }

        private static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
    }
}

namespace Gallop.RenderPipeline
{
    using Gallop.Live.Cutt;

    public sealed class LiveMultiCameraBloomContext : IDisposable
    {
        private UnityEngine.Object _owner;
        private readonly LiveCameraBloomOwner[] _sources;
        public int SourceCount => _sources.Length;

        public LiveMultiCameraBloomContext(UnityEngine.Object owner, IReadOnlyList<Camera> cameras)
        {
            if (owner == null || cameras == null) throw new ArgumentNullException();
            // Validate the entire input BEFORE Bind mutates any camera. Native producer
            // creates one unique camera per slot; the viewer rejects aliases explicitly.
            for (int i = 0; i < cameras.Count; i++)
            {
                if (cameras[i] == null) continue;
                for (int j = 0; j < i; j++)
                    if (cameras[i] == cameras[j]) throw new ArgumentException("Duplicate source camera.", nameof(cameras));
                var existing = cameras[i].GetComponent<LiveCameraBloomOwner>();
                if (existing != null && existing.HasBinding)
                    throw new InvalidOperationException("Dispose the existing camera context before rebinding.");
            }
            _owner = owner;
            _sources = new LiveCameraBloomOwner[cameras.Count];
            try
            {
                for (int i = 0; i < cameras.Count; i++)
                    if (cameras[i] != null) _sources[i] = LiveCameraBloomOwner.Bind(cameras[i], owner);
            }
            catch { Dispose(); throw; }
        }

        // Director.OnUpdatePostEffect_BloomDiffusionMultiCamera0x4D2BD90 writes its
        // compositionArray[cameraNo].ImageEffect parameter; visibility is NOT a delivery gate.
        public void Apply(ref PostEffectUpdateInfo_BloomDiffusion value, int cameraNo)
        {
            // Negative IDs throw in native; rejection is an explicit viewer safety guard.
            if (_owner == null || cameraNo < 0 || cameraNo >= _sources.Length) return;
            if (_sources[cameraNo] != null) _sources[cameraNo].Apply(_owner, value);
        }

        public void Dispose()
        {
            if (ReferenceEquals(_owner, null)) return;
            for (int i = 0; i < _sources.Length; i++)
            {
                if (_sources[i] != null) _sources[i].Release(_owner);
                _sources[i] = null;
            }
            _owner = null;
        }
    }
}
