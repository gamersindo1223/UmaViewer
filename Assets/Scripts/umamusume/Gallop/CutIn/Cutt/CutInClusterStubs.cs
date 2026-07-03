// Phase-1 minimal stubs for the heavy peripheral CutIn channel clusters (character / audience / prop /
// cyalume / mini-character / monitor / multi-camera families) + a few runtime types they reference.
// These exist so the worksheet + group classes COMPILE and the .cutt DESERIALIZES (top-level key lists
// bind, channel key counts are correct). Per-field fidelity of these peripheral channels is Phase 3 — the
// single-summon vertical slice (camera/motion/sound/event) uses the fully-ported channels, not these.
// TODO Phase3: replace each stub with the faithful dump_windows.cs field set.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    // extra value-pair (dump.cs KeyVector4) used by TimelineEnvironmentGroupData
    [Serializable] public class KeyVector4 : KeyDataValidValuePair<Vector4> { public KeyVector4() { } public KeyVector4(string n) : base(n) { } public KeyVector4(string n, Vector4 d) : base(n, d) { } }

    // ---- minimal key Data stubs (: TimelineKeyWithInterpolate) + their DataLists ----
    [Serializable] public class TimelineKeyCharacterData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterData> { }
    [Serializable] public class TimelineKeyCharacterMotionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterMotionDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterMotionData> { }
    [Serializable] public class TimelineKeyCharacterEyeData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterEyeDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterEyeData> { }
    [Serializable] public class TimelineKeyCharacterColorData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterColorDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterColorData> { }
    [Serializable] public class TimelineKeyCharacterAlphaData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterAlphaDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterAlphaData> { }
    [Serializable] public class TimelineKeyGroupHeaderData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyGroupHeaderDataList : TimelineKeyDataListTemplate<TimelineKeyGroupHeaderData> { }
    [Serializable] public class TimelineKeySuperviseEyeMotionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeySuperviseEyeMotionDataList : TimelineKeyDataListTemplate<TimelineKeySuperviseEyeMotionData> { }
    [Serializable] public class TimelineKeySuperviseEyebrowMotionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeySuperviseEyebrowMotionDataList : TimelineKeyDataListTemplate<TimelineKeySuperviseEyebrowMotionData> { }
    [Serializable] public class TimelineKeySuperviseMouthMotionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeySuperviseMouthMotionDataList : TimelineKeyDataListTemplate<TimelineKeySuperviseMouthMotionData> { }
    [Serializable] public class TimelineKeySuperviseCharacterEyeData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeySuperviseCharacterEyeDataList : TimelineKeyDataListTemplate<TimelineKeySuperviseCharacterEyeData> { }
    [Serializable] public class TimelineKeyWindData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyWindDataList : TimelineKeyDataListTemplate<TimelineKeyWindData> { }
    [Serializable] public class TimelineKeyCharacterShadowData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterShadowDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterShadowData> { }
    [Serializable] public class TimelineKeyCharacterFootSmokeData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterFootSmokeDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterFootSmokeData> { }
    [Serializable] public class TimelineKeyCharacterSweatData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterSweatDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterSweatData> { }
    [Serializable] public class TimelineKeyCharacterCollisionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterCollisionDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterCollisionData> { }
    [Serializable] public class TimelineKeyCharacterSpringCollisionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterSpringCollisionDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterSpringCollisionData> { }
    [Serializable] public class TimelineKeyCharacterIKData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterIKDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterIKData> { }
    [Serializable] public class TimelineKeyCharacterPartsData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterPartsDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterPartsData> { }
    [Serializable] public class TimelineKeyCharacterDirtData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterDirtDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterDirtData> { }
    [Serializable] public class TimelineKeyCharacterNodeData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterNodeDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterNodeData> { }
    [Serializable] public class TimelineKeyCharacterAuraData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterAuraDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterAuraData> { }
    [Serializable] public class TimelineKeyCharacterHologramData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterHologramDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterHologramData> { }
    [Serializable] public class TimelineKeyCharacterMotionBlendData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterMotionBlendDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterMotionBlendData> { }
    [Serializable] public class TimelineKeyCharacterScreenMappingData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterScreenMappingDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterScreenMappingData> { }
    [Serializable] public class TimelineKeyCharacterScaleFactorData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharacterScaleFactorDataList : TimelineKeyDataListTemplate<TimelineKeyCharacterScaleFactorData> { }

    // mini-character family
    [Serializable] public class TimelineKeyMiniCharacterData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterData> { }
    [Serializable] public class TimelineKeyMiniCharacterMotionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterMotionDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterMotionData> { }
    [Serializable] public class TimelineKeyMiniCharacterColorData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterColorDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterColorData> { }
    [Serializable] public class TimelineKeyMiniCharacterShadowData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterShadowDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterShadowData> { }
    [Serializable] public class TimelineKeyMiniCharacterPartsData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterPartsDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterPartsData> { }
    [Serializable] public class TimelineKeyMiniCharacterWindData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterWindDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterWindData> { }
    [Serializable] public class TimelineKeyMiniCharacterCollisionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterCollisionDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterCollisionData> { }
    [Serializable] public class TimelineKeyMiniCharacterSpringCollisionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMiniCharacterSpringCollisionDataList : TimelineKeyDataListTemplate<TimelineKeyMiniCharacterSpringCollisionData> { }
    [Serializable] public class TimelineMiniCharacter { }

    // audience family
    [Serializable] public class TimelineKeyAudienceModelData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyAudienceModelDataList : TimelineKeyDataListTemplate<TimelineKeyAudienceModelData> { }
    [Serializable] public class TimelineKeyAudienceModelColorData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyAudienceModelColorDataList : TimelineKeyDataListTemplate<TimelineKeyAudienceModelColorData> { }
    [Serializable] public class TimelineKeyAudienceCharacterMotionData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyAudienceCharacterMotionDataList : TimelineKeyDataListTemplate<TimelineKeyAudienceCharacterMotionData> { }
    [Serializable] public class TimelineAudienceModel { }
    // typo'd name as referenced by the agent-generated TimelineAudienceCharacterGroupData.cs (matches dump quirk)
    [Serializable] public class TimelineaKeyAudienceModelColorData : TimelineKeyWithInterpolate { }

    // prop / effect / background / mask / monitor / multicam / post-effect
    [Serializable] public class TimelineKeyCharaPropData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyCharaPropDataList : TimelineKeyDataListTemplate<TimelineKeyCharaPropData> { }
    [Serializable] public class TimelineCharaProp { }
    // TimelineKeyEffectData + TimelineKeyEffectDataList are now FULLY ported in CutInEffectChannel.cs (Phase 3).
    [Serializable] public class TimelineKeyBackGroundData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyBackGroundDataList : TimelineKeyDataListTemplate<TimelineKeyBackGroundData> { }
    [Serializable] public class TimelineBackGround2D { } // worksheet List<TimelineBackGround2D> — Phase3 full port
    [Serializable] public class CutInTimelineKeyMaskCameraData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMaskCameraDataList : TimelineKeyDataListTemplate<CutInTimelineKeyMaskCameraData> { }
    [Serializable] public class TimelineKeyMonitorCameraEnableData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMonitorCameraEnableDataList : TimelineKeyDataListTemplate<TimelineKeyMonitorCameraEnableData> { }
    [Serializable] public class TimelineKeyMultiCameraEnableData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyMultiCameraEnableDataList : TimelineKeyDataListTemplate<TimelineKeyMultiCameraEnableData> { }
    [Serializable] public class TimelineKeyPostEffectData : TimelineKeyWithInterpolate { }
    [Serializable] public class TimelineKeyPostEffectDataList : TimelineKeyDataListTemplate<TimelineKeyPostEffectData> { }
    [Serializable] public class CutInTimelineStencilMask { }

    // ---- runtime placeholders (NOT .cutt data; Phase 2/3 wire the real objects) ----
    public class MonitorInfo { }
    public class IKTargetInfo { }
    public class EnvCollisionInfo { }
    public class PropTimeBaseBlendParameter { }
    public class ColorTypeTimeBaseBlendParameter { }
    public class GetCharaTypeCallback { }
    public class MonitorCamera { }
    public class MultiCamera { }
    public class StencilMaskUpdateInfo { }
    public class SuppotCardUpdateInfo { } // typo matches agent-generated reference
    public enum GroundType { Turf = 0, Dirt = 1 }
}

namespace Gallop
{
    public partial class ModelController { }
    public class CySpringCollisionComponent { }
}

namespace Gallop.CutIn
{
    public class CutInBgModel { }
}

namespace Gallop.Cyalume
{
    public struct AudienceUpdateInfo { }
}

namespace Gallop.Live.Cutt
{
    public struct MobCyalumeUpdateInfo { }
}
