using System;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // Serialized identity: umamusume::Gallop.Live.Cutt; artifacts/dump.cs
    // TDI 28487/28740/28858. Exact son1005/son1027 rendererList typetree fields.
    [Serializable]
    public class LiveTimelineKeyRendererData : LiveTimelineKeyWithInterpolate
    {
        public bool renderEnable = true; // native 0x30. Inherits interpolation fields, but visibility STEPS.

        // Matching older WindowsApp RVAs: ctor 0x4A45FA0 (mov byte ptr [rcx+30h],1),
        // getter 0xB1CDD0 (mov eax,20h). Do not decode these against artifacts/dump.cs.
        public LiveTimelineKeyRendererData() { dataType = LiveTimelineKeyDataType.Renderer; }
    }

    [Serializable]
    public class LiveTimelineKeyRendererDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyRendererData> { }

    [Serializable]
    public class LiveTimelineRendererData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyRendererDataList keys = new LiveTimelineKeyRendererDataList();

        // Old RVA 0x4A54DE0; matching metadata literal #14580.
        public LiveTimelineRendererData() { name = "Renderer Object"; }
        public ILiveTimelineKeyDataList GetKeyList() { return keys; }
    }

    // artifacts/dump.cs TDI 28540. Hash is Cutt.FNVHash (UTF8 FNV-1), NOT Animator.StringToHash.
    public struct RendererUpdateInfo
    {
        public int TimelineNameHash;
        public bool renderEnable;
    }

    public delegate void RendererUpdateInfoDelegate(ref RendererUpdateInfo updateInfo);
}
