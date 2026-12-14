using System;
using System.Linq;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // October ModelController.InitFaceLight0x519C560 / UpdateFaceLight0x51A9F00 and
    // LiveModelController.SetFacialToonUpdateInfo0x5659390. Materials are borrowed by
    // native slot role, never inferred from a shader name or replaced/cloned here.
    public sealed class LiveNativeFacialLighting
    {
        private static readonly int IdUseOriginalDirectionalLight = Shader.PropertyToID("_UseOriginalDirectionalLight");
        private static readonly int IdOriginalDirectionalLightDir = Shader.PropertyToID("_OriginalDirectionalLightDir");
        private static readonly int IdCylinderBlend = Shader.PropertyToID("_CylinderBlend");
        private static readonly int IdCheekPretenseThreshold = Shader.PropertyToID("_CheekPretenseThreshold");
        private static readonly int IdNosePretenseThreshold = Shader.PropertyToID("_NosePretenseThreshold");
        private static readonly int IdHairNormalBlend = Shader.PropertyToID("_HairNormalBlend");
        private static readonly int IdNoseVisibility = Shader.PropertyToID("_NoseVisibility");
        private static readonly int IdToonStep = Shader.PropertyToID("_ToonStep");
        private static readonly int IdToonFeather = Shader.PropertyToID("_ToonFeather");
        private static readonly int IdSaturation = Shader.PropertyToID("_Saturation");
        private static readonly int IdSilhouette = Shader.PropertyToID("_Silhouette");
        private static readonly int IdFaceCenterPos = Shader.PropertyToID("_FaceCenterPos");
        private static readonly int IdFaceUp = Shader.PropertyToID("_FaceUp");
        private static readonly int IdFaceForward = Shader.PropertyToID("_FaceForward");
        private static readonly int IdCutoff = Shader.PropertyToID("_Cutoff");

        private readonly LiveNativeMaterialBinding materials;
        private readonly Transform head;
        private readonly Vector3 authoredOffsets;
        private Vector3 offsets;
        private FacialToonDataUpdateInfo info;
        private bool globalEnabled, saturationChanged, silhouetteChanged;
        private Vector3 globalDirection;
        private float silhouette;
        public Vector3 HeadOffsets => offsets;
        public Vector3 SphereCenter => head.position + head.up * offsets.x + head.forward * offsets.y;
        public Vector3 TubeCenter => head.position + head.forward * offsets.z;

        public LiveNativeFacialLighting(LiveLoadedModelParts parts, Transform head)
            : this(parts?.Materials, parts != null && parts.AssetHolders.TryGetValue(LiveModelResourceRole.Head, out var holder) ? holder : null, head) { }

        public LiveNativeFacialLighting(LiveNativeMaterialBinding materials, AssetHolder headHolder, Transform head)
        {
            this.materials = materials ?? throw new ArgumentNullException(nameof(materials));
            this.head = head != null ? head : throw new ArgumentNullException(nameof(head));
            // Constructor0x51AE708/712/71C; each existing AssetHolder value overrides its
            // corresponding fallback in InitFaceLight (no missing-value -1 sentinel).
            authoredOffsets = new Vector3(ReadOffset(headHolder, "head_center_offset_y", FloatBits(0x3d978d50)),
                ReadOffset(headHolder, "head_center_offset_z", FloatBits(0x3c11d14e)),
                ReadOffset(headHolder, "head_tube_center_offset_z", FloatBits(0x3c11d14e)));
            offsets = authoredOffsets;
            // Constructor0x51AE726..758. Do not initialize from a material average.
            info = new FacialToonDataUpdateInfo { EyeToonStep = .4f, EyeToonFeather = .1f,
                EyeSaturation = 1f, CheekPretenseThreshold = .5f, NosePretenseThreshold = FloatBits(0x3f466666),
                HairNormalBlend = 1f, CylinderBlend = 0f, UseOriginalDirectionalLight = LiveTimelineDefine.FacialToonLightType.Off };
        }

        private static float FloatBits(int bits) => BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
        private static float ReadOffset(AssetHolder holder, string key, float fallback)
        {
            var rows = holder?._assetTableValue?.list?.Where(row => row != null && row.Key == key).ToArray();
            if (rows == null || rows.Length == 0) return fallback;
            if (rows.Length != 1 || float.IsNaN(rows[0].Value) || float.IsInfinity(rows[0].Value))
                throw new InvalidOperationException("Invalid native face-light AssetHolder value: " + key);
            return rows[0].Value;
        }

        public void SetGlobalDirection(Vector3 direction, bool enabled = true)
        { globalDirection = direction; globalEnabled = enabled; }
        public void SetFacialToon(FacialToonDataUpdateInfo value)
        { info = value; saturationChanged = true; } // Live struct setter always marks saturation, never silhouette.
        public void SetEyeSilhouette(float value)
        { silhouette = value; silhouetteChanged = true; }

        // Private SetScale0x51A6801 updates final offsets ONLY under IsEnabledScaleAdjust.
        // Caller must supply that actual policy; a world lossyScale/assumed true is not it.
        public void ApplyScale(float totalScale, bool isEnabledScaleAdjust)
        {
            if (!(totalScale > 0f) || float.IsInfinity(totalScale)) throw new ArgumentOutOfRangeException(nameof(totalScale));
            if (isEnabledScaleAdjust) offsets = authoredOffsets * totalScale;
        }

        public static bool UsesHeadLight(LiveModelMaterialRole role)
        {
            switch (role)
            {
                case LiveModelMaterialRole.Face: case LiveModelMaterialRole.FaceProp:
                case LiveModelMaterialRole.Hair: case LiveModelMaterialRole.HairProp:
                case LiveModelMaterialRole.HairAlpha: case LiveModelMaterialRole.HairAlphaSecond:
                case LiveModelMaterialRole.HairBillboard: case LiveModelMaterialRole.Eye: return true;
                default: return false;
            }
        }

        public void Apply()
        {
            if (head == null || !materials.IsAlive) return;
            // Native live GetUseOriginalLightDirHair0x34116A0 equals the face flag:
            // (faceMode>0 || allMode>0). Its UpdateHairLightDirection override is empty.
            bool enabled = (int)info.UseOriginalDirectionalLight > 0 || globalEnabled;
            bool writeDirection = info.UseOriginalDirectionalLight == LiveTimelineDefine.FacialToonLightType.Original
                || info.UseOriginalDirectionalLight == LiveTimelineDefine.FacialToonLightType.FaceTrace
                || (int)info.UseOriginalDirectionalLight < 1 && globalEnabled;
            head.GetPositionAndRotation(out var position, out var rotation);
            Vector3 direction = LiveFaceLighting.ResolveDirection(info.UseOriginalDirectionalLight,
                info.OriginalDirectionalLightDir, rotation, globalDirection);
            Vector3 up = rotation * Vector3.up, forward = rotation * Vector3.forward;
            Vector3 sphere = position + up * offsets.x + forward * offsets.y, tube = position + forward * offsets.z;
            var slots = materials.Slots;
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                var role = slot.Role;
                if (!UsesHeadLight(role)) continue;
                var material = materials.MaterialFor(slot);
                bool skin = role == LiveModelMaterialRole.Face || role == LiveModelMaterialRole.FaceProp;
                bool eye = role == LiveModelMaterialRole.Eye;
                bool billboard = role == LiveModelMaterialRole.HairBillboard;
                SetFloat(material, IdUseOriginalDirectionalLight, enabled ? 1f : 0f);
                if (writeDirection) SetVector(material, IdOriginalDirectionalLightDir, direction);
                if (billboard) continue; // Hair billboard receives flag/direction only0x51AA35A/0x51AAD1F.
                SetFloat(material, IdCylinderBlend, info.CylinderBlend);
                if (!eye)
                {
                    SetFloat(material, IdCheekPretenseThreshold, info.CheekPretenseThreshold);
                    SetFloat(material, IdNosePretenseThreshold, info.NosePretenseThreshold);
                    SetFloat(material, IdHairNormalBlend, info.HairNormalBlend);
                    if (skin) SetFloat(material, IdNoseVisibility, info.NosePretenseThreshold > .000001f ? 1f : 0f);
                }
                else
                {
                    // CharaPartsHolder setters0x506A100/0x506A050/0x5069E30/0x5069EE0.
                    SetFloat(material, IdToonStep, Mathf.Clamp01(info.EyeToonStep));
                    SetFloat(material, IdToonFeather, Mathf.Clamp(info.EyeToonFeather, .0001f, 1f));
                    if (saturationChanged) SetFloat(material, IdSaturation, Mathf.Clamp01(info.EyeSaturation));
                    if (silhouetteChanged) SetFloat(material, IdSilhouette, Mathf.Clamp01(silhouette));
                }
                SetVector(material, IdFaceCenterPos, skin || eye ? tube : sphere);
                SetVector(material, IdFaceUp, up);
                SetVector(material, IdFaceForward, forward);
            }
        }

        private static void SetFloat(Material material, int propertyId, float value)
        { if (material.HasProperty(propertyId)) material.SetFloat(propertyId, value); }
        private static void SetVector(Material material, int propertyId, Vector3 value)
        { if (material.HasProperty(propertyId)) material.SetVector(propertyId, new Vector4(value.x, value.y, value.z, 0f)); }

        public static float MobHairCutoff(int raw)
        {
            // InitMob0x5179856 calls shared FinishTimeInt2Float0x1FFD020: signed int->
            // float32, multiply by float32 bits0x38d1b717 at RVA0x6150D3C. Not division.
            return (float)raw * .0001f;
        }
        public static void ApplyMobHairCutoff(LiveLoadedModelParts parts)
        {
            if (parts == null || !parts.Plan.Actor.IsMob) return;
            // SetHairCutOff0x506A690 mutates ONLY the primary HairMaterial, not alphas.
            var slots = parts.Materials.Slots;
            for (int i = 0; i < slots.Count; i++)
                if (slots[i].Role == LiveModelMaterialRole.Hair)
                    SetFloat(parts.Materials.MaterialFor(slots[i]), IdCutoff, MobHairCutoff(parts.Plan.Actor.HairCutoffRaw));
        }
    }
}
