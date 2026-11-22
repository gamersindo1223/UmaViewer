using System;
using UnityEngine;

namespace Gallop.Live
{
    public static class LiveNativeModelScale
    {
        // ModelController.CalcGetModelHeight0x5196ED0 reads AssetHolder["head_height"]
        // GameObject.transform.position.y BEFORE world placement; the missing-marker default
        // is the float32 at RVA0x6150F34 (1.6). Never infer it from renderer bounds or160.7529.
        public static float ReadAuthoredModelHeight(GameObject originalBodyPrefab)
        {
            if (originalBodyPrefab == null) throw new ArgumentNullException(nameof(originalBodyPrefab));
            var holder = originalBodyPrefab.GetComponent<AssetHolder>();
            var value = holder?._assetTable?["head_height"];
            Transform marker = value is GameObject gameObject ? gameObject.transform : (value as Component)?.transform;
            float height = marker == null ? 1.6f : marker.position.y;
            if (float.IsNaN(height) || float.IsInfinity(height) || height <= 0)
                throw new InvalidOperationException("Native head_height is not a positive authored model height.");
            return height;
        }
        public static float BodyScale(float characterHeightCentimeters, float authoredHeight)
        {
            if (float.IsNaN(characterHeightCentimeters) || float.IsInfinity(characterHeightCentimeters)
                || float.IsNaN(authoredHeight) || float.IsInfinity(authoredHeight) || authoredHeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(authoredHeight));
            // SetBodyScale0x51A0CB0: multiply by float32 RVA0x6150D4C=0.01, THEN divide.
            return characterHeightCentimeters * 0.01f / authoredHeight;
        }
    }
}
