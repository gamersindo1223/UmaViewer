using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // The native controller retains these values independently of shader/material variants.
    // Linked props read the active model's state, not a renderer average or the selected dress.
    public sealed class LiveCharacterMaterialState
    {
        static readonly int IdUseOriginalDirectionalLight = Shader.PropertyToID("_UseOriginalDirectionalLight");
        static readonly int IdOriginalDirectionalLightDir = Shader.PropertyToID("_OriginalDirectionalLightDir");
        static readonly int IdRimShadowRate = Shader.PropertyToID("_RimShadowRate");
        static readonly int IdRimColor = Shader.PropertyToID("_RimColor");
        static readonly int IdRimStep = Shader.PropertyToID("_RimStep");
        static readonly int IdRimFeather = Shader.PropertyToID("_RimFeather");
        static readonly int IdRimSpecRate = Shader.PropertyToID("_RimSpecRate");
        static readonly int IdRimHorizonOffset = Shader.PropertyToID("_RimHorizonOffset");
        static readonly int IdRimVerticalOffset = Shader.PropertyToID("_RimVerticalOffset");
        static readonly int IdRimHorizonOffset2 = Shader.PropertyToID("_RimHorizonOffset2");
        static readonly int IdRimVerticalOffset2 = Shader.PropertyToID("_RimVerticalOffset2");
        static readonly int IdRimColor2 = Shader.PropertyToID("_RimColor2");
        static readonly int IdRimStep2 = Shader.PropertyToID("_RimStep2");
        static readonly int IdRimFeather2 = Shader.PropertyToID("_RimFeather2");
        static readonly int IdRimSpecRate2 = Shader.PropertyToID("_RimSpecRate2");
        static readonly int IdRimShadowRate2 = Shader.PropertyToID("_RimShadowRate2");
        static readonly List<Material> SharedMaterialsScratch = new List<Material>(8);

        public PropCharacterMaterialState Value { get; private set; }

        public LiveCharacterMaterialState()
        {
            // ModelController.ctor0x51AE200: CharaColor=GameDefine.COLOR_WHITE
            // (cctor0x5395A47), rotation=Gallop.Math.QUATERNION_IDENTITY, enable remains0.
            // StaticVariableDefine.CG3D.ModelController.cctor0x57856AB/6BD loads both
            // toon colors from RVA0x63C1D90=(1,1,1,0), not Color.white's alpha1.
            Value = new PropCharacterMaterialState
            {
                Color = Color.white,
                ToonBrightColor = new Color(1, 1, 1, 0),
                ToonDarkColor = new Color(1, 1, 1, 0),
                UseDirectionalLight = false,
                DirectionalLightRotation = Quaternion.identity
            };
        }

        public void SetColor(Color color, BgColor1UpdateInfo info)
        {
            var value = Value;
            value.Color = color; value.ToonDarkColor = info.toonDarkColor; value.ToonBrightColor = info.toonBrightColor;
            Value = value;
        }

        public void SetLight(Quaternion rotation)
        {
            // Director.OnUpdateGlobalLight0x4D2B5DA -> SetAllLightRotation(true, value).
            var value = Value;
            value.UseDirectionalLight = true; value.DirectionalLightRotation = rotation;
            Value = value;
        }

        public static bool UsesBodyDirection(LiveModelMaterialRole role)
        {
            // ModelController.UpdateBodyLightDir0x51A9460 accesses PartsData body/alpha,
            // tail, body-prop, attachment/alpha and body-billboard collections. Hair/face
            // have separate native consumers; a non-face shader-name test is insufficient.
            switch (role)
            {
                case LiveModelMaterialRole.Body:
                case LiveModelMaterialRole.BodyAlpha:
                case LiveModelMaterialRole.BodyAlphaSecond:
                case LiveModelMaterialRole.BodyProp:
                case LiveModelMaterialRole.BodyBillboard:
                case LiveModelMaterialRole.Tail:
                case LiveModelMaterialRole.Attachment:
                case LiveModelMaterialRole.AttachmentAlpha: return true;
                default: return false;
            }
        }

        public static Vector3 Direction(Quaternion rotation) => rotation * Vector3.back;

        public void ApplyBodyDirection(LiveNativeMaterialBinding binding)
        {
            if (binding == null) throw new ArgumentNullException(nameof(binding));
            Vector3 direction = Direction(Value.DirectionalLightRotation);
            var slots = binding.Slots;
            float enabled = Value.UseDirectionalLight ? 1f : 0f;
            var dirVec = new Vector4(direction.x, direction.y, direction.z, 0f);
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (!UsesBodyDirection(slot.Role)) continue;
                var material = binding.MaterialFor(slot);
                if (material.HasProperty(IdUseOriginalDirectionalLight))
                    material.SetFloat(IdUseOriginalDirectionalLight, enabled);
                if (Value.UseDirectionalLight && material.HasProperty(IdOriginalDirectionalLightDir))
                    material.SetVector(IdOriginalDirectionalLightDir, dirVec);
            }
        }

        public static void ApplyRim(Renderer renderer, GlobalLightUpdateInfo info, MaterialPropertyBlock block)
        {
            if (renderer == null) return;
            if (block == null) throw new ArgumentNullException(nameof(block));
            renderer.GetPropertyBlock(block);
            RimProperties(info, block);
            renderer.SetPropertyBlock(block);
            SharedMaterialsScratch.Clear();
            renderer.GetSharedMaterials(SharedMaterialsScratch);
            int count = SharedMaterialsScratch.Count;
            SharedMaterialsScratch.Clear();
            for (int slot = 0; slot < count; slot++)
            {
                renderer.GetPropertyBlock(block, slot);
                if (block.isEmpty) continue;
                RimProperties(info, block);
                renderer.SetPropertyBlock(block, slot);
            }
        }

        private static void RimProperties(GlobalLightUpdateInfo info, MaterialPropertyBlock block)
        {
            // LiveModelController.SetRimParameter0x5659CE0 retains both native rim layers.
            block.SetFloat(IdRimShadowRate, info.globalRimShadowRate);
            block.SetColor(IdRimColor, info.rimColor);
            block.SetFloat(IdRimStep, info.rimStep);
            block.SetFloat(IdRimFeather, info.rimFeather);
            block.SetFloat(IdRimSpecRate, info.rimSpecRate);
            block.SetFloat(IdRimHorizonOffset, info.RimHorizonOffset);
            block.SetFloat(IdRimVerticalOffset, info.RimVerticalOffset);
            block.SetFloat(IdRimHorizonOffset2, info.RimHorizonOffset2);
            block.SetFloat(IdRimVerticalOffset2, info.RimVerticalOffset2);
            block.SetColor(IdRimColor2, info.rimColor2);
            block.SetFloat(IdRimStep2, info.rimStep2);
            block.SetFloat(IdRimFeather2, info.rimFeather2);
            block.SetFloat(IdRimSpecRate2, info.rimSpecRate2);
            block.SetFloat(IdRimShadowRate2, info.globalRimShadowRate2);
        }
    }
}
