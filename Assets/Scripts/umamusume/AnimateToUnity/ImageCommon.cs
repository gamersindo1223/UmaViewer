using UnityEngine;
using UnityEngine.UI;

namespace Gallop
{
    // Native serialized identity: Gallop.ImageCommon, assembly umamusume.
    // gacha_chara_comment00/board_gradation is ImageCommon, NOT a missing Image to
    // replace with a white quad. The bundle embeds its sprite and the out clip binds
    // Image.m_Color.a (CRC32 304273561). Retain Unity Image's geometry/animation.
    // Native Awake 0x4EFA0D0 only reconnects absent sprite/material references; this
    // local presentation subset deliberately never invokes asset/network services.
    public sealed class ImageCommon : Image
    {
        [SerializeField] bool _isIgnoreParentColor;
        [SerializeField] string _atlasName = null;
        [SerializeField] string _spriteName = null;
        [SerializeField] string _materialPath = null;

        public bool HasUnresolvedNativeResource => sprite == null
            && (!string.IsNullOrEmpty(_atlasName) || !string.IsNullOrEmpty(_spriteName))
            || m_Material == null && !string.IsNullOrEmpty(_materialPath);
    }
}
