using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Native Gallop.Live.Cutt.LiveCharaPosition, TypeDefIndex 28320.
    // Source: D:/il2cppdumper/_dump_oct/artifacts/dump.cs
    // SHA-256: 9fbb8a250fe9fc393d03d23a32f7efb7351407da8f892b4b7979caf334bddc75
    // Serialized World/Camera stay 18/19; Place19/20 are 20/21, NOT actor indices 18/19.
    // The son1082 original typetree has 20 actor slots; see LiveTimelineNativeSchema.json.
    public enum LiveCharaPosition
    {
        Place01 = 0,
        Place02 = 1,
        Place03 = 2,
        Place04 = 3,
        Place05 = 4,
        Place06 = 5,
        Place07 = 6,
        Place08 = 7,
        Place09 = 8,
        Place10 = 9,
        Place11 = 10,
        Place12 = 11,
        Place13 = 12,
        Place14 = 13,
        Place15 = 14,
        Place16 = 15,
        Place17 = 16,
        Place18 = 17,
        World = 18,
        Camera = 19,
        Place19 = 20,
        Place20 = 21,
        Stage = 22,
        None = -1,
        Center = 0,
        Left = 1,
        Right = 2,

        // Port-only legacy aliases retain their serialized values; neither is a native limit.
        Max = World,
        CharacterMax = Place18
    }

    public enum AttachType
    {
        None = 0,
        Camera = 1,
        Character = 2,
    }

    public enum OffsetType
    {
        Direct = 0,
        Add = 1,
    }


    public enum LayerType
    {
        None = 0,
        Normal = 1,
        NotReflect = 2,
        Projector = 3,
        TransparentFX = 4,
    }

    [Serializable]
    public class LiveTimelineKeyObjectDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyObjectData>
    {

    }

    [Serializable]
    public class LiveTimelineKeyObjectData : LiveTimelineKeyWithInterpolate
    {
        public Vector3 position;
        public Vector3 rotate;
        public Vector3 scale;
        public bool renderEnable;
        public AttachType AttachTarget;
        public int CharacterPosition;
        public int MultiCameraIndex;
        public OffsetType OffsetValueType;
        public LayerType LayerTypeValue;
        public bool IsLayerTypeRecursively;
        // October dump.cs TDI28465/28466, native key+0x75/+0x78/+0x88.
        public enum ScreenCaptureAspectType { Normal = 0, LSize = 1 }
        public bool UseScreenCapture;
        public int ScreenCaptureId;
        public ScreenCaptureAspectType UseCaptureAspectType;
    }

    [Serializable]
    public class LiveTimelineObjectData : ILiveTimelineGroupDataWithName
    {
        // Fields
        private const string default_name = "Object";
        public LiveTimelineKeyObjectDataList keys;
        public bool enablePosition;
        public bool enableRotate;
        public bool enableScale;
    }
}
