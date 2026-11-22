using System;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // The native controller retains these values independently of shader/material variants.
    // Linked props read the active model's state, not a renderer average or the selected dress.
    public sealed class LiveCharacterMaterialState
    {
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
            foreach (var slot in binding.Slots)
            {
                if (!UsesBodyDirection(slot.Role)) continue;
                var material = binding.MaterialFor(slot);
                if (material.HasProperty("_UseOriginalDirectionalLight"))
                    material.SetFloat("_UseOriginalDirectionalLight", Value.UseDirectionalLight ? 1 : 0);
                if (Value.UseDirectionalLight && material.HasProperty("_OriginalDirectionalLightDir"))
                    material.SetVector("_OriginalDirectionalLightDir", new Vector4(direction.x, direction.y, direction.z, 0));
            }
        }

        public static void ApplyRim(Renderer renderer, GlobalLightUpdateInfo info, MaterialPropertyBlock block)
        {
            if (renderer == null) return;
            if (block == null) throw new ArgumentNullException(nameof(block));
            renderer.GetPropertyBlock(block);
            RimProperties(info, block);
            renderer.SetPropertyBlock(block);
            for (int slot = 0; slot < renderer.sharedMaterials.Length; slot++)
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
            block.SetFloat("_RimShadowRate", info.globalRimShadowRate);
            block.SetColor("_RimColor", info.rimColor);
            block.SetFloat("_RimStep", info.rimStep);
            block.SetFloat("_RimFeather", info.rimFeather);
            block.SetFloat("_RimSpecRate", info.rimSpecRate);
            block.SetFloat("_RimHorizonOffset", info.RimHorizonOffset);
            block.SetFloat("_RimVerticalOffset", info.RimVerticalOffset);
            block.SetFloat("_RimHorizonOffset2", info.RimHorizonOffset2);
            block.SetFloat("_RimVerticalOffset2", info.RimVerticalOffset2);
            block.SetColor("_RimColor2", info.rimColor2);
            block.SetFloat("_RimStep2", info.rimStep2);
            block.SetFloat("_RimFeather2", info.rimFeather2);
            block.SetFloat("_RimSpecRate2", info.rimSpecRate2);
            block.SetFloat("_RimShadowRate2", info.globalRimShadowRate2);
        }
    }
}
