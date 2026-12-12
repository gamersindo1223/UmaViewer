using System;
using System.Collections.Generic;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    [Serializable] public sealed class LiveTimelineKeyMultiCameraPostEffectDOFData : LiveTimelineKeyPostEffectDOFData { }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraPostEffectDOFDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraPostEffectDOFData> { }
    [Serializable] public sealed class LiveTimelineMultiCameraPostEffectDOFData : LiveTimelineMultiCameraPostEffect
    { public LiveTimelineKeyMultiCameraPostEffectDOFDataList keys; public ILiveTimelineKeyDataList GetKeyList() => keys; }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraPostFilmData : LiveTimelineKeyPostFilmData { }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraPostFilmDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraPostFilmData> { }
    [Serializable] public sealed class LiveTimelineMultiCameraPostFilmData : LiveTimelineMultiCameraPostEffect
    { public LiveTimelineKeyMultiCameraPostFilmDataList keys; public ILiveTimelineKeyDataList GetKeyList() => keys; }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraRadialBlurData : LiveTimelineKeyRadialBlurData { }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraRadialBlurDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraRadialBlurData> { }
    [Serializable] public sealed class LiveTimelineMultiCameraRadialBlurData : LiveTimelineMultiCameraPostEffect
    { public LiveTimelineKeyMultiCameraRadialBlurDataList keys; public ILiveTimelineKeyDataList GetKeyList() => keys; }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraTiltShiftData : LiveTimelineKeyTiltShiftData { }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraTiltShiftDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraTiltShiftData> { }
    [Serializable] public sealed class LiveTimelineMultiCameraTiltShiftData : LiveTimelineMultiCameraPostEffect
    { public LiveTimelineKeyMultiCameraTiltShiftDataList keys; public ILiveTimelineKeyDataList GetKeyList() => keys; }

    // October TDI28378 is a held LiveTimelineKey, NOT a key with interpolation.
    [Serializable] public class LiveTimelineKeyColorCorrectionData : LiveTimelineKey
    {
        public bool enable;
        public float saturation;
        public int mode;
        public AnimationCurve redCurve, greenCurve, blueCurve, depthRedCurve, depthGreenCurve, depthBlueCurve, blendCurve;
        public bool selective;
        public Color keyColor, targetColor;
    }
    [Serializable] public sealed class LiveTimelineKeyColorCorrectionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyColorCorrectionData> { }
    [Serializable] public sealed class LiveTimelineColorCorrectionData : ILiveTimelineGroupDataWithName
    { public LiveTimelineKeyColorCorrectionDataList keys; public ILiveTimelineKeyDataList GetKeyList() => keys; }
    [Serializable] public sealed class LiveTimelinePreColorCorrectionData : ILiveTimelineGroupDataWithName
    { public LiveTimelineKeyPreColorCorrectionDataList keys; public ILiveTimelineKeyDataList GetKeyList() => keys; }
    [Serializable] public sealed class LiveTimelineKeyPreColorCorrectionData : LiveTimelineKeyColorCorrectionData
    { public uint excludeColorCorrectionCharacterFlags, excludeColorCorrectionShadowFlags; }
    [Serializable] public sealed class LiveTimelineKeyPreColorCorrectionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPreColorCorrectionData> { }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraColorCorrectionData : LiveTimelineKeyColorCorrectionData { }
    [Serializable] public sealed class LiveTimelineKeyMultiCameraColorCorrectionDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraColorCorrectionData> { }
    [Serializable] public sealed class LiveTimelineMultiCameraColorCorrectionData : LiveTimelineMultiCameraPostEffect
    { public LiveTimelineKeyMultiCameraColorCorrectionDataList keys; public ILiveTimelineKeyDataList GetKeyList() => keys; }

    public delegate bool LivePostBlinkColor(ref Color color, int nameHash, int containerIndex, float power, bool adjust);

    public static class LiveMultiCameraPostEvaluator
    {
        private static float Ratio(LiveTimelineKeyWithInterpolate current, LiveTimelineKeyWithInterpolate next, int frame)
            => next == null || next.interpolateType == LiveCameraInterpolateType.None ? 0 : LiveTimelineControl.CalculateInterpolationValue(current, next, frame);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
        private static bool Enabled(ILiveTimelineKeyDataList keys, TimelinePlayerMode mode)
            => keys != null && !keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && keys.EnablePlayModeTimeline(mode);

        // SetupDOFUpdateInfo0x4DF1280. Focus position is resolved from current/next target separately;
        // a change from look-at to character focus interpolates, while enabled/quality/blur type hold.
        public static LivePostDof Dof(LiveTimelineKeyPostEffectDOFData current, LiveTimelineKeyPostEffectDOFData next,
            int frame, Vector3 cameraLookAt, Func<LiveCharaPositionFlag, Vector3> characterFocus, LivePostDof retained)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            float t = Ratio(current, next, frame); var b = next ?? current;
            Vector3 Focus(LiveTimelineKeyPostEffectDOFData key) => key.IsUseLookAt ? cameraLookAt
                : characterFocus != null ? characterFocus(key.charactor) : throw new InvalidOperationException("Native character focus resolver is required.");
            retained.Enabled = current.IsEnabledDOF; retained.BlurType = (LiveDofBlurType)current.dofBlurType;
            retained.Quality = (LiveDofQuality)current.dofQuality; retained.PointBall = current.IsPointBallBlur;
            retained.FocalType = current.IsUseFocalPoint ? LiveDofFocalType.Point : LiveDofFocalType.Position;
            retained.FocalPosition = t == 0 ? Focus(current) : Vector3.LerpUnclamped(Focus(current), Focus(b), t);
            retained.FocalPoint = Lerp(current.dofFocalPoint, b.dofFocalPoint, t);
            retained.FocalSize = Lerp(current.forcalSize, b.forcalSize, t); retained.BlurSpread = Lerp(current.blurSpread, b.blurSpread, t);
            retained.ForegroundSize = Lerp(current.dofForegroundSize, b.dofForegroundSize, t); retained.Smoothness = Lerp(current.dofSmoothness, b.dofSmoothness, t);
            retained.BallPower = Lerp(current.BallBlurPowerFactor, b.BallBlurPowerFactor, t);
            retained.BallThreshold = Lerp(current.BallBlurBrightnessThreshhold, b.BallBlurBrightnessThreshhold, t);
            retained.BallIntensity = Lerp(current.BallBlurBrightnessIntensity, b.BallBlurBrightnessIntensity, t);
            retained.BallSpread = Lerp(current.BallBlurSpread, b.BallBlurSpread, t); return retained;
        }
        public static LivePostFilm Film(LiveTimelineKeyPostFilmData current, LiveTimelineKeyPostFilmData next, int frame, LivePostBlinkColor blink = null)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            var b = next ?? current; float t = Ratio(current, next, frame);
            Color c0 = current.color0, c1 = current.color1, c2 = current.color2, c3 = current.color3;
            bool Sync(LiveTimelineKeyPostFilmData key, int i) => (((int)key.attribute >> (21 + i)) & 1) != 0;
            bool any = current.IsSyncBlinkLightToColor0 || current.IsSyncBlinkLightToColor1 || current.IsSyncBlinkLightToColor2 || current.IsSyncBlinkLightToColor3;
            if (any)
            {
                if (blink == null) throw new InvalidOperationException("Authored PostFilm BlinkLight requires the session's named light resolver.");
                Color color = Color.white;
                if (blink(ref color, current.BlinkLightNameHash, current.BlinkLightContainerIndex, current.BlinkLightBrightnessPower, current.IsAdjustedBlinkLightColor))
                {
                    if (Sync(current, 0)) c0 = new Color(color.r, color.g, color.b, c0.a);
                    if (Sync(current, 1)) c1 = new Color(color.r, color.g, color.b, c1.a);
                    if (Sync(current, 2)) c2 = new Color(color.r, color.g, color.b, c2.a);
                    if (Sync(current, 3)) c3 = new Color(color.r, color.g, color.b, c3.a);
                }
            }
            if (t != 0)
            {
                if (!Sync(b, 0)) c0 = Color.LerpUnclamped(c0, b.color0, t);
                if (!Sync(b, 1)) c1 = Color.LerpUnclamped(c1, b.color1, t);
                if (!Sync(b, 2)) c2 = Color.LerpUnclamped(c2, b.color2, t);
                if (!Sync(b, 3)) c3 = Color.LerpUnclamped(c3, b.color3, t);
            }
            // SetupPostFilmUpdateDataInfo0x4DF2E60: expand CURRENT colorType after interpolation.
            if (current.colorType == PostColorType.ColorAll) c1 = c2 = c3 = c0;
            else if (current.colorType == PostColorType.Color2TopBottom) { c2 = c3 = c1; c1 = c0; }
            else if (current.colorType == PostColorType.Color2LeftRight) { c2 = c0; c3 = c1; }
            var value = new PostFilmUpdateInfo
            {
                filmMode = current.filmMode, colorType = current.colorType, filmPower = Lerp(current.filmPower, b.filmPower, t),
                filmOffsetParam = Vector2.LerpUnclamped(current.filmOffsetParam, b.filmOffsetParam, t), filmOptionParam = Vector4.LerpUnclamped(current.filmOptionParam, b.filmOptionParam, t),
                color0 = c0, color1 = c1, color2 = c2, color3 = c3,
                depthPower = Lerp(current.depthPower, b.depthPower, t), DepthClip = Lerp(current.DepthClip, b.DepthClip, t),
                RollAngle = Lerp(current.RollAngle, b.RollAngle, t), FilmScale = Vector2.LerpUnclamped(current.FilmScale, b.FilmScale, t),
                inverseVignette = current.IsInverseVignette, layerMode = current.layerMode,
                colorBlend = current.colorBlend, colorBlendFactor = Lerp(current.colorBlendFactor, b.colorBlendFactor, t),
                movieResId = current.movieResId, movieFrameOffset = current.movieFrameOffset,
                movieTime = ((frame - current.frame) / 60f) * Lerp(current.movieSpeed, b.movieSpeed, t), movieReverse = current.IsReverseUVMovie
            };
            return new LivePostFilm { Value = value, ColorBlend = value.colorBlend, ColorBlendFactor = value.colorBlendFactor,
                MovieResourceId = value.movieResId, MovieFrameOffset = value.movieFrameOffset, MovieTime = value.movieTime, MovieReverse = value.movieReverse,
                MovieNoScale = current.layerMode == LiveTimelineKeyPostFilmData.LayerMode.UVMovie, MovieScale = Vector2.one, MaskScale = Vector2.one };
        }
        public static LivePostRadial Radial(LiveTimelineKeyRadialBlurData current, LiveTimelineKeyRadialBlurData next, int frame)
        {
            if (current == null) throw new ArgumentNullException(nameof(current)); var b = next ?? current; float t = Ratio(current, next, frame);
            return new LivePostRadial
            {
                Type = current.moveBlurType, Downsample = current.radialBlurDownsample, Iteration = current.radialBlurIteration,
                Offset = Vector2.LerpUnclamped(current.radialBlurOffset, b.radialBlurOffset, t), EllipseDirection = Vector2.LerpUnclamped(current.radialBlurEllipseDir, b.radialBlurEllipseDir, t),
                StartArea = Lerp(current.radialBlurStartArea, b.radialBlurStartArea, t), EndArea = Lerp(current.radialBlurEndArea, b.radialBlurEndArea, t),
                Power = Lerp(current.radialBlurPower, b.radialBlurPower, t), Roll = Lerp(current.radialBlurRollEulerAngles, b.radialBlurRollEulerAngles, t),
                Depth = current.IsEnabledDepth, CancelRectangle = current.IsEnabledDepthCancelRect, ExpandCancelRectangle = current.IsExpandDepthCancelRect,
                FrontDepth = Lerp(current.depthPowerFront, b.depthPowerFront, t), BackDepth = Lerp(current.depthPowerBack, b.depthPowerBack, t),
                DepthCancelRectangle = Vector4.LerpUnclamped(current.depthCancelRect, b.depthCancelRect, t), CancelBlendLength = Lerp(current.depthCancelBlendLength, b.depthCancelBlendLength, t)
            };
        }
        public static LivePostTilt Tilt(LiveTimelineKeyTiltShiftData current, LiveTimelineKeyTiltShiftData next, int frame)
        {
            if (current == null) throw new ArgumentNullException(nameof(current)); var b = next ?? current; float t = Ratio(current, next, frame);
            return new LivePostTilt { Mode = current.mode, Quality = current.quality, Downsample = current.downsample,
                BlurArea = Lerp(current.blurArea, b.blurArea, t), MaxBlurSize = Lerp(current.maxBlurSize, b.maxBlurSize, t),
                Offset = Vector2.LerpUnclamped(current.offset, b.offset, t), Roll = Lerp(current.roll, b.roll, t) };
        }
        public static LivePostColorCorrection ColorCorrection(LiveTimelineKeyColorCorrectionData key, LivePostColorCorrection retained)
        {
            // SetupColorCorrectionUpdateInfo0x4DF1030 is held, no saturation/curve interpolation.
            if (key == null) throw new ArgumentNullException(nameof(key));
            retained.Enabled = key.enable; retained.Saturation = key.saturation; retained.Mode = key.mode;
            retained.Red = key.redCurve; retained.Green = key.greenCurve; retained.Blue = key.blueCurve;
            retained.DepthRed = key.depthRedCurve; retained.DepthGreen = key.depthGreenCurve; retained.DepthBlue = key.depthBlueCurve;
            retained.ZCurve = key.blendCurve; retained.Selective = key.selective; retained.FromColor = key.keyColor; retained.ToColor = key.targetColor;
            if (key is LiveTimelineKeyPreColorCorrectionData pre) { retained.ExcludeCharacters = pre.excludeColorCorrectionCharacterFlags; retained.ExcludeShadows = pre.excludeColorCorrectionShadowFlags; }
            return retained;
        }
        public static void DispatchDof(IReadOnlyList<LiveTimelineMultiCameraPostEffectDOFData> groups, int frame, TimelinePlayerMode mode,
            IReadOnlyList<Vector3> lookAtByGroupOrdinal, Func<LiveCharaPositionFlag, Vector3> focus, LiveCameraPostRegistry registry)
        {
            if (groups == null || registry == null) return;
            for (int i = 0; i < groups.Count; i++)
            {
                var g = groups[i]; if (g == null || !Enabled(g.keys, mode)) continue;
                // 0x4DD9741 checks look-at cache using GROUP ORDINAL; delivery uses MultiCameraNo.
                if (lookAtByGroupOrdinal == null || i >= lookAtByGroupOrdinal.Count) continue;
                LiveTimelineControl.FindTimelineKey(out var c, out var n, g.keys, frame); if (c == null) return;
                if (registry.TryGetSource(g.MultiCameraNo, out var state))
                    state.Dof = Dof((LiveTimelineKeyPostEffectDOFData)c, n as LiveTimelineKeyPostEffectDOFData, frame, lookAtByGroupOrdinal[i], focus, state.Dof);
            }
        }
        public static void DispatchFilm(IReadOnlyList<LiveTimelineMultiCameraPostFilmData> groups, int frame, TimelinePlayerMode mode,
            LiveCameraPostRegistry registry, int layer, Action<LiveCameraPostState, int, LivePostFilm> apply, LivePostBlinkColor blink = null)
        {
            if (groups == null || registry == null) return;
            if ((uint)layer >= LiveCameraPostState.FilmCount) throw new ArgumentOutOfRangeException(nameof(layer));
            foreach (var g in groups)
            {
                if (g == null || !Enabled(g.keys, mode)) continue;
                LiveTimelineControl.FindTimelineKey(out var c, out var n, g.keys, frame); if (c == null) return;
                if (registry.TryGetSource(g.MultiCameraNo, out var state))
                {
                    var v = Film((LiveTimelineKeyPostFilmData)c, n as LiveTimelineKeyPostFilmData, frame, blink);
                    if (apply != null) apply(state, layer, v); else state.Films[layer] = v;
                }
            }
        }
        public static void DispatchRadial(IReadOnlyList<LiveTimelineMultiCameraRadialBlurData> groups, int frame, TimelinePlayerMode mode, LiveCameraPostRegistry registry)
        {
            if (groups == null || registry == null) return;
            foreach (var g in groups) { if (g == null || !Enabled(g.keys, mode)) continue; LiveTimelineControl.FindTimelineKey(out var c, out var n, g.keys, frame); if (c == null) return;
                registry.ApplyRadial(Radial((LiveTimelineKeyRadialBlurData)c, n as LiveTimelineKeyRadialBlurData, frame), g.MultiCameraNo); }
        }
        public static void DispatchTilt(IReadOnlyList<LiveTimelineMultiCameraTiltShiftData> groups, int frame, TimelinePlayerMode mode, LiveCameraPostRegistry registry)
        {
            if (groups == null || registry == null) return;
            foreach (var g in groups) { if (g == null || !Enabled(g.keys, mode)) continue; LiveTimelineControl.FindTimelineKey(out var c, out var n, g.keys, frame); if (c == null) return;
                registry.ApplyTilt(Tilt((LiveTimelineKeyTiltShiftData)c, n as LiveTimelineKeyTiltShiftData, frame), g.MultiCameraNo); }
        }
        public static void DispatchColor(IReadOnlyList<LiveTimelineMultiCameraColorCorrectionData> groups, int frame, TimelinePlayerMode mode, LiveCameraPostRegistry registry)
        {
            if (groups == null || registry == null) return;
            foreach (var g in groups)
            {
                if (g == null || !Enabled(g.keys, mode)) continue;
                LiveTimelineControl.FindTimelineKey(out var c, out _, g.keys, frame); if (c == null) return;
                if (registry.TryGetSource(g.MultiCameraNo, out var state)) state.ColorCorrection = ColorCorrection((LiveTimelineKeyColorCorrectionData)c, state.ColorCorrection);
            }
        }
    }
}
