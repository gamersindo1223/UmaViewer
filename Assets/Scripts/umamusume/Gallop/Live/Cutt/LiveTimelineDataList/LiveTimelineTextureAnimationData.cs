using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    // Serialized identity: umamusume::Gallop.Live.Cutt (not a material-tween schema).
    // _dump_oct/artifacts/dump.cs TDI 28496/28738/28854; verified against the
    // son1027_camera raw typetree, schema cf599e39504d903e9813546d5938ff9add7f67073808fb38c04d10ce66be9ca6.
    // Native method RVAs below always refer to WindowsApp/dump_windows.cs and its
    // matching GameAssembly_rebased_fresh.dll, NOT the newer artifacts/dump.cs.
    [Serializable]
    public class LiveTimelineKeyTextureAnimationData : LiveTimelineKeyWithInterpolate
    {
        public string textureName = string.Empty; // native 0x30: SHADER PROPERTY name, not an asset path
        public bool textureNameEmpty = true;     // 0x38: use Material.mainTextureScale/Offset
        public Vector2 offset;                  // 0x3C
        public Vector2 tiling = Vector2.one;     // 0x44
        public Vector2 scrollSpeed;             // 0x4C: displacement per scrollInterval FRAMES
        public float scrollInterval = 1f;       // 0x54: zero disables scrolling (not continuous mode)
        public int textureID = -1;              // 0x58: carried through; native consumer does not use it

        // Defaults: old RVA 0x4A46270. Getter: old RVA 0xB1CF90 (mov eax, 0x1e).
        public LiveTimelineKeyTextureAnimationData()
        {
            dataType = LiveTimelineKeyDataType.TextureAnimation;
        }
    }

    [Serializable]
    public class LiveTimelineKeyTextureAnimationDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyTextureAnimationData> { }

    [Serializable]
    public class LiveTimelineTextureAnimationData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyTextureAnimationDataList keys = new LiveTimelineKeyTextureAnimationDataList();

        // Old RVA 0x4A550B0; matching metadata string literal #18417, "Texture Animation".
        public LiveTimelineTextureAnimationData() { name = "Texture Animation"; }
        public ILiveTimelineKeyDataList GetKeyList() { return keys; }
    }

    // artifacts/dump.cs TDI 28544. Only scrollSpeed/scrollInterval interpolate;
    // offset, tiling, selector and ID are held from the current key.
    public struct TextureAnimationUpdateInfo
    {
        public float progressTime;
        public LiveTimelineTextureAnimationData data;
        public string textureName;
        public bool textureNameEmpty;
        public Vector2 offset;
        public Vector2 tiling;
        public Vector2 scrollSpeed;
        public float scrollInterval;
        public int textureID;
    }

    public delegate void TextureAnimationUpdateInfoDelegate(ref TextureAnimationUpdateInfo updateInfo);
}
