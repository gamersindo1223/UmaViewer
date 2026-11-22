using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    [System.Serializable]
    public class LiveTimelineKeyMultiCameraLookAtData : LiveTimelineKeyCameraLookAtData
    {

    }

    [System.Serializable]
    public class LiveTimelineKeyMultiCameraLookAtDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyMultiCameraLookAtData>
    {

    }

    [System.Serializable]
    public class LiveTimelineMultiCameraLookAtData : ILiveTimelineGroupDataWithName
    {
        private const string default_name = "MultiCameraLookAt";
        public LiveTimelineKeyMultiCameraLookAtDataList keys;
        // artifacts/dump.cs: LiveTimelineMultiCameraLookAtData.MultiCameraNo at 0x28, after keys (0x20).
        public int MultiCameraNo;
    }
}
