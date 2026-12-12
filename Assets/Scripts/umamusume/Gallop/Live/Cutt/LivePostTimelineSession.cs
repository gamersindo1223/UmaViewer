using System;
using System.Collections.Generic;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Parameter dispatch only. The caller owns worksheet selection/enableAtRuntime, camera poses,
    // native quality/startup, BlinkLight updates and rendering. This session borrows its dependencies.
    // October AlterUpdate0x4DE51A0 and AlterLateUpdate0x4DC05B0 are the ordering authority;
    // renderer pass order is deliberately NOT used as timeline dispatch order.
    public sealed class LivePostTimelineSession : IDisposable
    {
        private readonly LiveCameraPostRegistry _registry;
        private readonly LivePostMovieBinding _movies;
        private readonly Func<Camera> _activeMain;
        private readonly Func<LiveCharaPositionFlag, Vector3> _focus;
        private readonly LivePostBlinkColor _blink;
        private readonly MultiCameraBloomDiffusionUpdateInfoDelegate _applyBloom;
        private readonly Action<LiveCameraPostState, int, LivePostFilm> _applyFilm;
        private static readonly Func<LiveTimelineMultiCameraColorCorrectionData, bool> IsColorGroupReadable = g => g.keys?.thisList != null;
        private static readonly Func<LiveTimelineMultiCameraTiltShiftData, bool> IsTiltGroupReadable = g => g.keys?.thisList != null;
        private static readonly Func<LiveTimelineMultiCameraPostEffectDOFData, bool> IsDofGroupReadable = g => g.keys?.thisList != null;
        private static readonly Func<LiveTimelineMultiCameraRadialBlurData, bool> IsRadialGroupReadable = g => g.keys?.thisList != null;
        private static readonly Func<LiveTimelineMultiCameraPostFilmData, bool> IsFilmGroupReadable = g => g.keys?.thisList != null;
        private bool _disposed;
        private int? _previousEarlyFrame, _colorTarget, _preColorTarget;
        private bool _hasColor, _hasPreColor;
        private LivePostColorCorrection _color, _preColor;
        public LiveNativePostExtensionSession Extensions { get; set; }
        public Action<LiveTimelineWorkSheet, int, TimelinePlayerMode> BeforeFog { get; set; }

        // Explicit scope boundary, not an assertion that these tracks are absent from a worksheet.
        // Their owners must dispatch them at the positions in the native early/late sequence.
        public static IReadOnlyList<string> ChannelsNotDispatched { get; } = Array.AsReadOnly(new[]
        {
            "Environment", "MirrorReflection", "Sweat", "LensFlare", "Fade", "Props", "PropsAttach"
        });

        public LivePostTimelineSession(LiveCameraPostRegistry registry, LivePostMovieBinding movies,
            Func<Camera> activeMain, Func<LiveCharaPositionFlag, Vector3> focus, LivePostBlinkColor blink = null)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            if (registry.IsDisposed) throw new ObjectDisposedException(nameof(registry));
            _movies = movies ?? throw new ArgumentNullException(nameof(movies));
            _activeMain = activeMain ?? throw new ArgumentNullException(nameof(activeMain));
            _focus = focus ?? throw new ArgumentNullException(nameof(focus));
            _blink = blink;
            _applyBloom = _registry.ApplyBloom;
            _applyFilm = _movies.Apply;
        }

        public LivePostTimelineSession(LiveCameraPostRegistry registry, LivePostMovieBinding movies,
            Func<Camera> activeMain, LiveTimelineControl control, LivePostBlinkColor blink = null)
            : this(registry, movies, activeMain, CharacterFocus(control), blink) { }

        public static LivePostTimelineSession Bind(LiveCameraPostRegistry registry, LivePostMovieBinding movies,
            Func<Camera> activeMain, Func<LiveCharaPositionFlag, Vector3> focus, LivePostBlinkColor blink = null)
            => new LivePostTimelineSession(registry, movies, activeMain, focus, blink);

        public static LivePostTimelineSession Bind(LiveCameraPostRegistry registry, LivePostMovieBinding movies,
            Func<Camera> activeMain, LiveTimelineControl control, LivePostBlinkColor blink = null)
            => new LivePostTimelineSession(registry, movies, activeMain, control, blink);

        private static Func<LiveCharaPositionFlag, Vector3> CharacterFocus(LiveTimelineControl control)
        {
            if (control == null) throw new ArgumentNullException(nameof(control));
            // SetupDOFUpdateInfo0x4DF1280 -> GetPositionWithCharacters0x4DEC490:
            // selected formation-slot faces averaged; flags0 is stage center. The THREE-argument
            // overload adds a camera offset and is wrong here. Never substitute a nearest chest.
            return flags => control.GetPositionWithCharacters(flags, LiveCameraCharaParts.Face,
                Vector3.zero, Vector3.zero);
        }

        public void UpdateEarly(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode)
        {
            CheckAlive();
            if (sheet == null) return;
            var main = CurrentMain();
            Extensions?.UpdateLightShafts(sheet, frame, mode);
            // 0x4DE5BA0/5BBE -> 5DE6 -> 5E64/5E79 -> 5EC2.
            MainColor(sheet, frame, mode);
            MainPreColor(sheet, frame, mode);
            PublishMainColor(main);
            if (main != null && !main.Tilt.UnlinkTimeline &&
                Find(sheet.tiltShiftKeys, frame, mode, out var tilt, out var nextTilt))
                main.Tilt = LiveMultiCameraPostEvaluator.Tilt(tilt, nextTilt, frame);
            // AlterUpdate0x4DE5DFB/5E10/5E25 precedes inset CC/tilt, not late pose dispatch.
            Extensions?.UpdateAfterTilt(sheet, frame, mode);
            LiveMultiCameraPostEvaluator.DispatchColor(ReadableGroups(sheet.multiCameraColorCorrectionDataLists,
                IsColorGroupReadable), frame, mode, _registry);
            LiveMultiCameraPostEvaluator.DispatchTilt(ReadableGroups(sheet.multiCameraTiltShiftDataLists,
                IsTiltGroupReadable), frame, mode, _registry);
            BeforeFog?.Invoke(sheet, frame, mode);
            MainFog(sheet.globalFogDataLists, frame, mode, main);
            _previousEarlyFrame = frame;
        }

        public void UpdateLate(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode,
            Vector3 lookAt, IReadOnlyList<Vector3> lookAtByGroupOrdinal, bool enablePost)
        {
            CheckAlive();
            if (sheet == null) return;
            // Native DOF0x4D2C070/bloom0x4D2BE30/film0x4D2C490/radial0x4D2C660
            // address _imageEffectLive3dList[_activeCameraIndex - _cameraIndexOffset], NOT all
            // initialized cameras. Re-resolve after late pose/switcher dispatch, never cache Camera.main.
            var main = CurrentMain();
            PublishMainColor(main);
            if (enablePost && main != null)
            {
                if (Find(sheet.postEffectDOFKeys, frame, mode, out var dof, out var nextDof))
                    main.Dof = LiveMultiCameraPostEvaluator.Dof(dof, nextDof, frame, lookAt, _focus, main.Dof);
                if (Find(sheet.postEffectBloomDiffusionKeys, frame, mode, out var bloom, out var nextBloom))
                    main.Bloom = LiveMultiCameraBloomEvaluator.Sample(bloom, nextBloom, frame);
                if (Find(sheet.radialBlurKeys, frame, mode, out var radial, out var nextRadial))
                    main.Radial = LiveMultiCameraPostEvaluator.Radial(radial, nextRadial, frame);
            }

            // 0x4DC0DA7..0x4DC0E51: ALL six film families are outside _isEnablePostEffect.
            // Layer-major ordering matters: each Apply snapshots a shared movie cursor BEFORE moving it.
            MainFilm(sheet.postFilmKeys, frame, mode, main, 0);
            MainFilm(sheet.postFilm2Keys, frame, mode, main, 1);
            MainFilm(sheet.postFilm3Keys, frame, mode, main, 2);
            InsetFilm(sheet.postFilm1MultiCameraKeys, frame, mode, 0);
            InsetFilm(sheet.postFilm2MultiCameraKeys, frame, mode, 1);
            InsetFilm(sheet.postFilm3MultiCameraKeys, frame, mode, 2);

            if (!enablePost) return;
            // 0x4DC0E73/0E88/0E9D. Look-at joins by GROUP ORDINAL, delivery by MultiCameraNo.
            // No visibility, HDR, current Tilt activity or Graphics3DQuality gate belongs here.
            LiveMultiCameraPostEvaluator.DispatchDof(ReadableGroups(sheet.postEffectDOFMultiCameraKeys,
                IsDofGroupReadable), frame, mode, lookAtByGroupOrdinal, _focus, _registry);
            LiveMultiCameraBloomEvaluator.Dispatch(sheet.postEffectBloomDiffusionMultiCameraKeys,
                frame, mode, _applyBloom);
            LiveMultiCameraPostEvaluator.DispatchRadial(ReadableGroups(sheet.multiCameraRadialBlurDataLists,
                IsRadialGroupReadable), frame, mode, _registry);
            Extensions?.UpdateLate(sheet, frame, mode, enablePost);
        }

        private LiveCameraPostState CurrentMain()
        {
            var camera = _activeMain();
            if (camera == null) return null; // A temporarily absent main does not suppress inset dispatch.
            var state = _registry.State(camera);
            if (state.Role != LivePostCameraRole.Main)
                throw new InvalidOperationException("The active main provider must return a registered Main camera.");
            return state;
        }

        private static bool Readable<T>(LiveTimelineKeyDataListTemplate<T> keys, TimelinePlayerMode mode)
            where T : LiveTimelineKey
            => keys?.thisList != null && !keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                && keys.EnablePlayModeTimeline(mode);

        private static bool Find<T>(LiveTimelineKeyDataListTemplate<T> keys, int frame, TimelinePlayerMode mode,
            out T current, out T next) where T : LiveTimelineKey
        {
            current = next = null;
            if (!Readable(keys, mode)) return false;
            LiveTimelineControl.FindTimelineKey(out var c, out var n, keys, frame);
            current = c as T; next = n as T;
            return current != null;
        }

        // Existing inset dispatchers preserve missing-current RETURN and duplicate target order.
        // Null backing lists are malformed native input; tolerate them as absent carriers, without
        // mutating the worksheet or compacting its ordinals (DOF must retain the original ordinal).
        private static IReadOnlyList<T> ReadableGroups<T>(IReadOnlyList<T> groups, Func<T, bool> readable) where T : class
        {
            if (groups == null) return null;
            T[] copy = null;
            for (int i = 0; i < groups.Count; i++)
            {
                if (groups[i] == null || readable(groups[i])) continue;
                if (copy == null)
                {
                    copy = new T[groups.Count];
                    for (int j = 0; j < groups.Count; j++) copy[j] = groups[j];
                }
                copy[i] = null;
            }
            return copy != null ? copy : groups;
        }

        private void MainFilm(LiveTimelineKeyPostFilmDataList keys, int frame, TimelinePlayerMode mode,
            LiveCameraPostState main, int layer)
        {
            if (main != null && Find(keys, frame, mode, out var current, out var next))
                _movies.Apply(main, layer, LiveMultiCameraPostEvaluator.Film(current, next, frame, _blink));
        }

        private void InsetFilm(IReadOnlyList<LiveTimelineMultiCameraPostFilmData> groups,
            int frame, TimelinePlayerMode mode, int layer)
            => LiveMultiCameraPostEvaluator.DispatchFilm(ReadableGroups(groups, IsFilmGroupReadable),
                frame, mode, _registry, layer, _applyFilm, _blink);

        private void MainColor(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode)
        {
            if (sheet.colorCorrectionDataLists == null) return;
            foreach (var group in sheet.colorCorrectionDataLists)
            {
                // Unlike inset CC, main CC0x4DC9219 and preCC0x4DDD229 CONTINUE on no current.
                if (!Find(group?.keys, frame, mode, out var current, out var next)) continue;
                if (!ColorCallbackDue(sheet.targetCameraIndex, current, next, ref _colorTarget)) continue;
                _color = LiveMultiCameraPostEvaluator.ColorCorrection(current, _color);
                _hasColor = true;
            }
        }

        private void MainPreColor(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode)
        {
            if (sheet.preColorCorrectionDataLists == null) return;
            foreach (var group in sheet.preColorCorrectionDataLists)
            {
                if (!Find(group?.keys, frame, mode, out var current, out var next)) continue;
                if (!ColorCallbackDue(sheet.targetCameraIndex, current, next, ref _preColorTarget)) continue;
                _preColor = LiveMultiCameraPostEvaluator.ColorCorrection(current, _preColor);
                _hasPreColor = true;
            }
        }

        private bool ColorCallbackDue(int target, LiveTimelineKey current, LiveTimelineKey next, ref int? previousTarget)
        {
            // 0x4DC925F..929C / 0x4DDD26F..2A8: a crossed current key OR changed
            // worksheet.targetCameraIndex OR rewind across next key. Latches are per FAMILY,
            // not per named group. The first call has no previous frame and must acquire a sample.
            bool changed = !_previousEarlyFrame.HasValue || _previousEarlyFrame.Value < current.frame
                || previousTarget != target;
            if (changed) previousTarget = target;
            return changed || (next != null && _previousEarlyFrame.Value >= next.frame);
        }

        private void PublishMainColor(LiveCameraPostState main)
        {
            if (main == null) return;
            // Native OnUpdateColorCorrection0x4D2AAE0 retains Director._colorCorrectionParameter;
            // preCC0x4D2C540 retains ExcludeColorCorrection's parameter. Preserve these global
            // callback snapshots across main switches, but never copy other cameras' DOF/film/fog.
            if (_hasColor)
            {
                main.ColorCorrection = ColorFields(_color, main.ColorCorrection, false);
                main.ColorCorrectionEvent = 604; // Native callback0x4D2ABD1 writes0x25C. Insets stay550.
            }
            if (_hasPreColor) main.PreColorCorrection = ColorFields(_preColor, main.PreColorCorrection, true);
        }

        private static LivePostColorCorrection ColorFields(LivePostColorCorrection value,
            LivePostColorCorrection retained, bool pre)
        {
            retained.Enabled = value.Enabled; retained.Saturation = value.Saturation; retained.Mode = value.Mode;
            retained.Red = value.Red; retained.Green = value.Green; retained.Blue = value.Blue;
            retained.DepthRed = value.DepthRed; retained.DepthGreen = value.DepthGreen; retained.DepthBlue = value.DepthBlue;
            retained.ZCurve = value.ZCurve; retained.Selective = value.Selective;
            retained.FromColor = value.FromColor; retained.ToColor = value.ToColor;
            if (pre) { retained.ExcludeCharacters = value.ExcludeCharacters; retained.ExcludeShadows = value.ExcludeShadows; }
            // ExclusionMask generation/ownership belongs to the renderer, not a timeline callback.
            return retained;
        }

        private void MainFog(IReadOnlyList<LiveTimelineGlobalFogData> groups, int frame,
            TimelinePlayerMode mode, LiveCameraPostState main)
        {
            if (groups == null || main == null) return;
            foreach (var group in groups)
            {
                // 0x4DCE6EA ->0x4DCE9F1: missing current CONTINUES, and ALL eligible groups
                // deliver in order. The legacy first-enabled-group return is not the native contract.
                if (!Find(group?.keys, frame, mode, out var current, out var next)) continue;
                var value = main.Fog;
                Color color = current.color;
                if (SyncFog(current))
                {
                    if (_blink == null) throw new InvalidOperationException("Authored GlobalFog BlinkLight requires the session's named light resolver.");
                    // 0x4DCE7C4 uses the full by-ref color (including alpha), without testing the return.
                    _blink(ref color, current.BlinkLightNameHash, current.BlinkLightContainerIndex,
                        current.BlinkLightBrightnessPower, current.IsAdjustedBlinkLightColor);
                }
                bool interpolate = next != null && next.interpolateType != LiveCameraInterpolateType.None;
                float t = interpolate ? LiveTimelineControl.CalculateInterpolationValue(current, next, frame) : 0;
                var selected = interpolate ? next : current;
                // 0x4DCE825/831/90B/974 take NEXT discrete fields during interpolation, even at t=0.
                value.Distance = selected.isDistance; value.Height = selected.isHeight;
                value.Mode = selected.fogMode; value.RadialDistance = selected.useRadialDistance;
                value.Color = interpolate && !SyncFog(next) ? Color.LerpUnclamped(color, next.color, t) : color;
                value.StartDistance = Lerp(current.startDistance, selected.startDistance, t);
                value.FogHeight = Lerp(current.height, selected.height, t);
                value.HeightDensity = Lerp(current.heightDensity, selected.heightDensity, t);
                value.Density = Lerp(current.expDensity, selected.expDensity, t);
                value.Start = Lerp(current.start, selected.start, t); value.End = Lerp(current.end, selected.end, t);
                main.Fog = value; // Native0x4D2B3E0 leaves CameraFovFactor and unrelated state unchanged.
            }
        }

        private static bool SyncFog(LiveTimelineKeyGlobalFogData key)
            => ((int)key.attribute & LiveTimelineKeyGlobalFogData.ATTR_SYNC_BLINKLIGHT) != 0;
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
        private void CheckAlive()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LivePostTimelineSession));
            if (_registry.IsDisposed) throw new ObjectDisposedException(nameof(LiveCameraPostRegistry));
        }
        public void Dispose()
        {
            _disposed = true;
            _color = _preColor = default;
            _hasColor = _hasPreColor = false;
            Extensions = null;
            BeforeFog = null;
            // Borrowed registry, movie library/binding, cameras and renderer resources are not disposed.
        }
    }
}
