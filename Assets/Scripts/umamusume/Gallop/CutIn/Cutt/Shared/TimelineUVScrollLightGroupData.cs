using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    [System.Serializable]
    public class TimelineUVScrollLightGroupData
    {
        public TimelineKeyUVScrollLightDataList _keys; // 0x10

        public ITimelineKeyDataList get_Keys()
        {
            return _keys; // RVA: 0x4841B0
        }

        public bool IsExistKey(CutInTimelineKey target)
        {
            return default; // TODO Phase2 RVA 0x48D5BB0
        }

        public void Initialize(Transform parent)
        {
            // TODO Phase2 RVA 0x48D5A60
        }

        public void Cleanup()
        {
            // TODO Phase2 RVA 0x48D5980
        }

        public void AlterUpdate(CutInTimelineController timelineController, int currentFrame, float currentTime)
        {
            // TODO Phase2 RVA 0x48D5950
        }
    }

    [System.Serializable]
    public class TimelineKeyUVScrollLightDataList : TimelineKeyDataListTemplate<TimelineKeyUVScrollLightData>
    {
        public GameObject _prefab; // 0x48
        public Transform _parentTransform; // 0x50
        public GameObject _instancePrefab; // 0x58
        public Renderer[] _rendererArray; // 0x60
        public Gallop.Live.UVScrollLightController _uvScrollLightController; // 0x68
        public bool _isEnabled; // 0x70
        public Gallop.Live.Cutt.UVScrollLightUpdateInfo _updateInfo; // 0x0

        public void Initialize(Transform parent)
        {
            // TODO Phase2 RVA 0x48D4D90
        }

        public void InitializeInternal()
        {
            // TODO Phase2 RVA 0x48D4C60
        }

        public void Cleanup()
        {
            // TODO Phase2 RVA 0x48D4B90
        }

        public void AlterUpdate(CutInTimelineController timelineController, int currentFrame, float currentTime)
        {
            // TODO Phase2 RVA 0x48D4600
        }
    }

    [System.Serializable]
    public class TimelineKeyUVScrollLightData : TimelineKeyWithInterpolate
    {
        public Color MulColor0; // 0x20
        public Color MulColor1; // 0x30
        public float ColorPower; // 0x40
        public float ScrollOffsetX; // 0x44
        public float ScrollOffsetY; // 0x48
        public float ScrollSpeedX; // 0x4C
        public float ScrollSpeedY; // 0x50
        public Texture2D Texture; // 0x58
        public int ATTR_ENABLE_TEXTURE; // 0x0

        public CutInTimelineKeyDataType get_dataType()
        {
            return default; // TODO Phase2 RVA 0x4809630
        }

        public bool get_IsEnabledTexture()
        {
            return default; // TODO Phase2 RVA 0x48D4F90
        }

        public void set_IsEnabledTexture(bool value)
        {
            // TODO Phase2 RVA 0x48D4FA0
        }
    }
}
