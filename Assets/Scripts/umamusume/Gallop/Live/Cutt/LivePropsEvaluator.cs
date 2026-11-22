using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // October PropsControl0x4DDDFF0, PropsAttachControl0x4DDDB00 and
    // AlterLateUpdate_PropControl0x4DC0150. Callers own list admission/key selection.
    public static class LivePropsEvaluator
    {
        public static PropsUpdateInfo Evaluate(string groupName, LiveTimelineKeyPropsData current,
            LiveTimelineKeyPropsData next, float ratio, int currentFrame, float currentTime,
            LiveTimelineKeyTimescaleDataList timescaleKeys, bool allowShadow)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            bool blend = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            next = next ?? current;
            Color Colour(Color a, Color b) => blend ? Color.LerpUnclamped(a, b, ratio) : a;
            float Scalar(float a, float b) => blend ? a + (b - a) * ratio : a;
            current.RefreshDerivedValues();
            return new PropsUpdateInfo
            {
                TimelineNameHash = LiveBgColor2Evaluator.NameHash(groupName),
                settingFlags = current.settingFlags, propsID = current.propsID, clipFrame = current.frame,
                renderEnable = current.rendererEnable, isVisibleAttachedCharaLinked = current.IsVisibleAttachedCharaLinked,
                autoSwitchLayerOnMirrorRendering = current.AutoSwitchLayerOnMirrorRendering,
                isCastShadow = (allowShadow || current.IsCastShadowForced) && current.IsCastShadow,
                isApplyAnimation = current.IsApplyAnimation,
                isApplyReserveWarming = !current.IsApplyAnimation && current.IsApplyReserveWarming,
                animationClip = current.IsApplyAnimation ? current.AnimationClip : null,
                animationClipName = current.IsApplyAnimation ? current.AnimationClipName : string.Empty,
                animationHeadFrame = current.AnimationHeadFrame,
                // Compatibility field is the ELAPSED clip time, never StartAnimationTime.
                startAnimationTime = current.IsApplyAnimation && current.AnimationClip != null
                    ? AnimationTime(current.frame, current.AnimationHeadFrame, currentFrame, currentTime, timescaleKeys?.thisList) : 0f,
                materialValueSet = new PropMaterialValueSet
                {
                    LinkColorAttachedCharacter = current.LinkColorAttachedCharacter,
                    Color = Colour(current.color, next.color),
                    ToonDarkColor = Colour(current.ToonDarkColor, next.ToonDarkColor),
                    ToonBrightColor = Colour(current.ToonBrightColor, next.ToonBrightColor),
                    IsUpdateToonOutline = current.IsUpdateOutline,
                    OutlineWidth = Scalar(current.OutlineWidth, next.OutlineWidth),
                    OutlineColor = Colour(current.OutlineColor, next.OutlineColor),
                    // Native PropsControl has no IsEmissive gate (unlike FormationOffset).
                    EmissiveColor = Colour(current.EmissiveColor, next.EmissiveColor),
                    EmissiveScrollTimeScale = Scalar(current.EmissiveScrollTimeScale, next.EmissiveScrollTimeScale),
                    EmissiveScrollEnergyScale = Scalar(current.EmissiveScrollEnergyScale, next.EmissiveScrollEnergyScale),
                }
            };
        }

        public static PropsAttachUpdateInfo EvaluateAttach(string groupName, LiveTimelineKeyPropsAttachData current,
            LiveTimelineKeyPropsAttachData next, float ratio)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            current.RefreshDerivedValues();
            bool blend = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            return new PropsAttachUpdateInfo
            {
                TimelineNameHash = LiveBgColor2Evaluator.NameHash(groupName), settingFlags = current._settingFlags,
                propsId = current._propsId, attachJointName = current._attachJointName,
                attachJointHash = current._attachJointHash, copyPositionJointName = current._copyPositionJointName,
                copyPositionJointHash = current._copyPositionJointHash, isLinkAttachBone = current.IsLinkAttachBone,
                attachType = current._attachType, attachPropId = current._attachPropId,
                attachPropNodeName = current._attachTargetPropNodeName,
                offsetPosition = blend ? Vector3.LerpUnclamped(current._offsetPosition, next._offsetPosition, ratio) : current._offsetPosition,
                offsetRotation = blend ? Quaternion.Slerp(current.OffsetRotation, next.OffsetRotation, ratio) : current.OffsetRotation,
                offsetScale = blend ? Vector3.LerpUnclamped(current.OffsetScale, next.OffsetScale, ratio) : current.OffsetScale,
            };
        }

        public static PropsLateUpdateInfo EvaluateLate(string groupName, LiveTimelineKeyPropsData current,
            LiveTimelineKeyPropsData next, float ratio, Quaternion cameraRotation)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            current.RefreshDerivedValues(); next?.RefreshDerivedValues();
            Quaternion rotation = current.DirectionalLightRotation;
            if (next != null && next.interpolateType != LiveCameraInterpolateType.None)
            {
                //0x4DC046B..04EA interpolates the four quaternion components (no slerp
                // or normalization); matching the actual shader direction needs those values.
                var b = next.DirectionalLightRotation;
                rotation = new Quaternion(rotation.x + (b.x - rotation.x) * ratio,
                    rotation.y + (b.y - rotation.y) * ratio, rotation.z + (b.z - rotation.z) * ratio,
                    rotation.w + (b.w - rotation.w) * ratio);
            }
            return new PropsLateUpdateInfo
            {
                TimelineNameHash = LiveBgColor2Evaluator.NameHash(groupName), settingFlags = current.settingFlags, propsID = current.propsID,
                materialValueSet = new PropMaterialValueSet
                {
                    UseDirectionalLight = current.UseOriginalDirectionalLight,
                    LinkDirectionalLightAttachedCharacter = current.LinkDirectionalLightAttachedCharacter,
                    UseLightDirectionFix = current.UseLightDirectionFix,
                    // DirectionalLightCameraFollow is serialized/native API but is NOT
                    // read by AlterLateUpdate_PropControl0x4DC0150; do not invent a branch.
                    DirectionalLightRotation = rotation,
                }
            };
        }

        public static float AnimationTime(int startFrame, int headFrame, int frame, float time,
            IReadOnlyList<LiveTimelineKeyTimescaleData> timescales)
        {
            const float fps = 60f; // LiveTimelineControl.GetTimeFromFrame default /0x4DDDFF0
            bool normal = true;
            if (timescales != null)
                for (int i = timescales.Count - 1; i >= 0; i--)
                {
                    var key = timescales[i];
                    if (key == null || key.frame > frame) continue;
                    if (key.Timescale != 1f) { normal = false; break; }
                    if (key.frame < startFrame) break;
                }
            float remainder = Mathf.Max(0f, time - frame / fps);
            if (normal) return (frame - startFrame + headFrame) / fps + remainder;
            float accumulated = headFrame;
            for (int f = startFrame; f < frame; f++) accumulated += Timescale(timescales, f);
            // Native props differs from tail: subframe uses START frame's scale.
            return accumulated / fps + remainder * Timescale(timescales, startFrame);
        }
        static float Timescale(IReadOnlyList<LiveTimelineKeyTimescaleData> keys, int frame)
        {
            if (keys != null)
                for (int i = keys.Count - 1; i >= 0; i--)
                    if (keys[i] != null && keys[i].frame <= frame) return keys[i].Timescale;
            return 1f;
        }
    }
}
