using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Per-keyframe prop render block. Field names/order mirror the game
    // (dump.cs:777313 LiveTimelineKeyPropsData) so Unity deserializes the .cutt
    // bundle by name. Consumed by PropsManager.ApplyPropsUpdateInfo.
    [Serializable]
    public class LiveTimelineKeyPropsData : LiveTimelineKeyWithInterpolate
    {
        public int settingFlags;                        // which chara positions (20-bit mask)
        public int propsID = -1;
        public bool rendererEnable = true;
        public bool IsVisibleAttachedCharaLinked;
        public bool AutoSwitchLayerOnMirrorRendering;
        public Color color = Color.white;
        public Color rootColor = Color.white;
        public Color tipColor = Color.white;
        public float colorPower = 1f;
        public bool IsApplyAnimation;
        public bool IsApplyReserveWarming;
        public AnimationClip AnimationClip;
        public float StartAnimationTime;
        public int AnimationHeadFrame;
        // Native ctor0x4E1E350, StaticVariableDefine.CG3D.ModelController0x57851B0.
        public Color ToonDarkColor = new Color(1f, 1f, 1f, 0f);
        public Color ToonBrightColor = new Color(1f, 1f, 1f, 0f);
        public bool IsCastShadow;
        public bool IsCastShadowForced;
        [SerializeField] public Vector3 _directionalLightAngle = new Vector3(-75f, 0f, 0f);
        public bool IsUpdateOutline;
        public float OutlineWidth = 0.325f;
        public Color OutlineColor = new Color(32f / 255f, 12f / 255f, 0f, 50f / 255f); //0x5785326..0x57853B3
        public bool IsEmissive;
        public Color EmissiveColor = Color.white;
        public float EmissiveScrollTimeScale = 1f;
        public float EmissiveScrollEnergyScale = 1f;
        public Quaternion DirectionalLightRotation = Quaternion.identity;
        public string AnimationClipName = string.Empty;

        // October0x4E1B8C0/8D0/8A0/8B0/0x4E1DCB0, authored attribute bits.
        public bool LinkColorAttachedCharacter { get => Has(131072); set => Set(131072, value); }
        public bool LinkDirectionalLightAttachedCharacter { get => Has(262144); set => Set(262144, value); }
        public bool UseOriginalDirectionalLight { get => Has(524288); set => Set(524288, value); }
        public bool DirectionalLightCameraFollow { get => Has(1048576); set => Set(1048576, value); }
        public bool UseLightDirectionFix { get => Has(4194304); set => Set(4194304, value); }
        bool Has(int bit) => ((int)attribute & bit) != 0;
        void Set(int bit, bool value) => attribute = (LiveTimelineKeyAttribute)(value ? (int)attribute | bit : (int)attribute & ~bit);

        public void RefreshDerivedValues()
        {
            // OnLoad0x4E1E120 /0x4E1E230/0x4E1E2E0.
            DirectionalLightRotation = Quaternion.Euler(_directionalLightAngle);
            AnimationClipName = AnimationClip != null ? AnimationClip.name : string.Empty;
        }
    }

    [Serializable]
    public class LiveTimelineKeyPropsDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyPropsData>
    {
    }

    // Group wrapper (one per "PropsFlags"/center/other bucket). dump.cs:785138.
    [Serializable]
    public class LiveTimelinePropsData : ILiveTimelineGroupDataWithName
    {
        public const string PropsTimelineNameFlags = "PropsFlags";
        public LiveTimelineKeyPropsDataList keys;
        // October TypeDefIndex28864 / OnLoad0x4E2E700. Counts and names are not
        // a replacement for these authored per-group variation fields.
        [SerializeField] private bool _applyVariation;
        [SerializeField] private int _variationId;
        public bool ApplyVariation { get => _applyVariation; set => _applyVariation = value; }
        public int VariationId { get => _variationId; set => _variationId = value; }
        public bool IsEnableVariation(Func<int, bool> isEnabled)
            => !_applyVariation || (isEnabled ?? throw new InvalidOperationException("Props variation admission is not bound."))(_variationId);

        public LiveTimelinePropsData() { name = PropsTimelineNameFlags; } //0x4E2E760
    }
}
