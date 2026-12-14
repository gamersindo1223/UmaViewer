using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Native LiveModelController.SetFacialToonUpdateInfo 0x5119DF0 and
    // ModelController.SetFaceDirectionalLightAngle/UpdateFaceLight 0x4CA3250/0x4CA98F0.
    // Face lighting is independent of the body's GlobalLight direction.
    public sealed class LiveFaceLighting
    {
        private FacialToonDataUpdateInfo _info;
        private bool _hasInfo, _hasGlobalDirection;
        private Vector3 _globalDirection;
        private readonly List<Material> _faceMaterials = new List<Material>();
        private LiveNativeFacialLighting native;
        public LiveNativeFacialLighting Native => native;

        public static bool IsFaceMaterial(Material material)
        {
            if (material == null || material.shader == null) return false;
            string identity = LiveNativeShaderLibrary.NativeIdentity(material.shader.name);
            return identity.StartsWith("Gallop/3D/Chara/ToonFace/", System.StringComparison.Ordinal)
                || identity.StartsWith("Gallop/3D/Chara/NolineToonFace/", System.StringComparison.Ordinal)
                || identity.StartsWith("Gallop/3D/Chara/DitherToonFace/", System.StringComparison.Ordinal)
                || identity.StartsWith("Gallop/3D/Chara/HologramToonFace/", System.StringComparison.Ordinal)
                || identity.StartsWith("Gallop/3D/Chara/ScreenMappingToonFace/", System.StringComparison.Ordinal);
        }

        public static Vector3 ResolveDirection(LiveTimelineDefine.FacialToonLightType mode, Vector3 authoredAngles,
            Quaternion headRotation, Vector3 globalDirection)
        {
            // Live struct overload passes authored angles unchanged. The +180 X in the
            // generic/cut-in scalar overload 0x4CA3D10 does NOT belong to this live path.
            if (mode == LiveTimelineDefine.FacialToonLightType.Off) return globalDirection;
            Vector3 direction = Quaternion.Euler(authoredAngles) * Vector3.forward;
            return mode == LiveTimelineDefine.FacialToonLightType.FaceTrace ? headRotation * direction : direction;
        }

        public void BindNative(LiveLoadedModelParts parts, Transform head)
        {
            native = new LiveNativeFacialLighting(parts, head);
            _faceMaterials.Clear();
            if (_hasGlobalDirection) native.SetGlobalDirection(_globalDirection);
            if (_hasInfo) native.SetFacialToon(_info);
            native.Apply();
        }

        public void Bind(IEnumerable<Renderer> renderers)
        {
            native = null;
            _faceMaterials.Clear();
            if (renderers == null) return;
            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;
                foreach (var material in renderer.sharedMaterials)
                    if (IsFaceMaterial(material) && !_faceMaterials.Contains(material)) _faceMaterials.Add(material);
            }
        }

        public void SetGlobalDirection(Vector3 direction, Transform head)
        {
            _globalDirection = direction;
            _hasGlobalDirection = true;
            // Native Live publishes both channels together after the final head pose in Director.
            if (native != null) native.SetGlobalDirection(direction);
            else Apply(head);
        }

        public void SetFacialToon(FacialToonDataUpdateInfo info, Transform head)
        {
            _info = info;
            _hasInfo = true;
            if (native != null) native.SetFacialToon(info);
            else Apply(head);
        }

        public void Apply(Transform head)
        {
            if (native != null) { native.Apply(); return; }
            if (!_hasInfo && !_hasGlobalDirection) return;
            if (_hasInfo && _info.UseOriginalDirectionalLight == LiveTimelineDefine.FacialToonLightType.FaceTrace && head == null) return;
            Quaternion rotation = head != null ? head.rotation : Quaternion.identity;
            Vector3 direction = ResolveDirection(_info.UseOriginalDirectionalLight, _info.OriginalDirectionalLightDir, rotation, _globalDirection);
            bool enabled = _info.UseOriginalDirectionalLight != LiveTimelineDefine.FacialToonLightType.Off || _hasGlobalDirection;
            foreach (var material in _faceMaterials)
            {
                if (material == null) continue;
                SetFloat(material, "_UseOriginalDirectionalLight", enabled ? 1f : 0f);
                if (enabled && material.HasProperty("_OriginalDirectionalLightDir")) material.SetVector("_OriginalDirectionalLightDir", direction);
                if (!_hasInfo) continue;
                SetFloat(material, "_CheekPretenseThreshold", _info.CheekPretenseThreshold);
                SetFloat(material, "_NosePretenseThreshold", _info.NosePretenseThreshold);
                SetFloat(material, "_NoseVisibility", _info.NosePretenseThreshold > 0.000001f ? 1f : 0f);
                SetFloat(material, "_CylinderBlend", _info.CylinderBlend);
                SetFloat(material, "_HairNormalBlend", _info.HairNormalBlend);
            }
        }

        private static void SetFloat(Material material, string property, float value)
        {
            if (material.HasProperty(property)) material.SetFloat(property, value);
        }
    }
}
