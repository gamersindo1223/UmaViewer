using System;
using System.Data;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    // October StageController.UpdateCharaColor1 0x4DB4A50 and group mapping 0x4DA98C0.
    // Character selection uses the current mask; palette interpolation has separate endpoints.
    public static class LiveCharacterColor
    {
        static readonly int Center = LiveBgColor2Evaluator.NameHash("CharaCenter");
        static readonly int Left = LiveBgColor2Evaluator.NameHash("CharaLeft");
        static readonly int Right = LiveBgColor2Evaluator.NameHash("CharaRight");
        static readonly int Back = LiveBgColor2Evaluator.NameHash("CharaBack");
        static readonly int Other = LiveBgColor2Evaluator.NameHash("CharaOther");
        static readonly int ColorGroup = LiveBgColor2Evaluator.NameHash("CharaColor");

        public delegate bool PaletteLookup(ColorType type, int slot, out Color color);

        public static bool TryGetFlags(int hash, int flags, out LiveCharaPositionFlag result)
        {
            if (hash == Center) result = LiveCharaPositionFlag.Center;
            else if (hash == Left) result = LiveCharaPositionFlag.Left;
            else if (hash == Right) result = LiveCharaPositionFlag.Right;
            else if (hash == Back) result = LiveCharaPositionFlag.Back;
            else if (hash == Other) result = LiveCharaPositionFlag.Other;
            else if (hash == ColorGroup) result = flags == 0 ? LiveCharaPositionFlag.All : (LiveCharaPositionFlag)flags;
            else { result = 0; return false; }
            return true;
        }

        public static bool Includes(BgColor1UpdateInfo info, int slot, int characterId, int dressId)
        {
            if (!TryGetFlags(info.TimelineNameHash, info.CurrentFlags, out var flags)
                || !LiveCharaSlots.Contains(flags, slot)) return false;
            // 0x4DB4E4C: two empty arrays mean unrestricted. Otherwise either ID may match.
            return ((info.TargetCharaIdArray?.Length ?? 0) == 0 && (info.TargetDressIdArray?.Length ?? 0) == 0)
                || (info.TargetCharaIdArray != null && Array.IndexOf(info.TargetCharaIdArray, characterId) >= 0)
                || (info.TargetDressIdArray != null && Array.IndexOf(info.TargetDressIdArray, dressId) >= 0);
        }

        public static bool TryResolveDressId(IEnumerable<DataRow> dresses, int characterId, string costume, out int dressId)
        {
            // Invert the data-driven body mapping in LiveReferenceRoster, never charaId*100
            // or bodyType-as-dressId. Several native dresses can share a viewer costume.
            dressId = 0;
            if (dresses == null || string.IsNullOrEmpty(costume)) return false;
            string[] parts = costume.Split('_');
            if (!int.TryParse(parts[0], out int body) || (parts.Length > 1 && parts.Length != 3)) return false;
            int sub = 0;
            if (parts.Length == 3 && !int.TryParse(parts[1], out sub)) return false;
            foreach (var row in dresses)
            {
                int owner = Convert.ToInt32(row["chara_id"]);
                int type = Convert.ToInt32(row["body_type"]);
                int subtype = Convert.ToInt32(row["body_type_sub"]);
                bool matches = parts.Length == 1 ? owner == characterId && type >= 100 && subtype == body
                    : owner == 0 && type < 100 && type == body && subtype == sub;
                if (!matches) continue;
                int id = Convert.ToInt32(row["id"]);
                if (dressId != 0 && dressId != id) { dressId = 0; return false; }
                dressId = id;
            }
            return dressId != 0;
        }

        public static Color Evaluate(BgColor1UpdateInfo info, int slot, PaletteLookup palette = null)
        {
            Color color = Resolve(info.CurrentColorType, slot, info.CurrentColor, palette);
            if (info.InterpolateRatio > 0)
            {
                TryGetFlags(info.TimelineNameHash, info.NextFlags, out var nextFlags);
                int nextSlot = LiveCharaSlots.Contains(nextFlags, slot) ? slot : -1;
                Color next = info.IsSyncBlinkLightNext ? color : info.NextColor;
                next = Resolve(info.NextColorType, nextSlot, next, palette);
                color = Color.Lerp(color, next, info.InterpolateRatio);
            }
            return color * info.colorPower;
        }

        static Color Resolve(ColorType type, int slot, Color fallback, PaletteLookup palette)
            => type != ColorType.Direct && slot >= 0 && palette != null && palette(type, slot, out var color) ? color : fallback;

        public static bool TryReadPalette(DataRow character, ColorType type, out Color color)
        {
            // TryGetExtraColor0x4E14570 -> master chara_data colour strings, never a guessed palette.
            string column;
            switch (type)
            {
                case ColorType.CharacterImageColorMain: column = "image_color_main"; break;
                case ColorType.CharacterImageColorSub: column = "image_color_sub"; break;
                case ColorType.CharacterUIColorMain: column = "ui_color_main"; break;
                case ColorType.CharacterUIColorSub: column = "ui_color_sub"; break;
                case ColorType.CharacterUITrainingColor1: column = "ui_training_color_1"; break;
                case ColorType.CharacterUITrainingColor2: column = "ui_training_color_2"; break;
                default: color = default; return false;
            }
            color = default;
            if (character == null || !character.Table.Columns.Contains(column) || character.IsNull(column)) return false;
            string text = Convert.ToString(character[column]);
            if (string.IsNullOrEmpty(text)) return false;
            return ColorUtility.TryParseHtmlString(text[0] == '#' ? text : "#" + text, out color);
        }

        public static Color OutlineColor(Color color, OutlineColorBlend blend)
        {
            // ModelController.GetOutlineColor0x519B7F0 encodes blend mode in alpha, no clamp.
            color.a = blend == OutlineColorBlend.Blend ? (1 - color.a) * .5f
                : blend == OutlineColorBlend.Multiply ? color.a * .5f + .5f : .5f;
            return color;
        }

        static readonly int IdCharaColor = Shader.PropertyToID("_CharaColor");
        static readonly int IdToonDarkColor = Shader.PropertyToID("_ToonDarkColor");
        static readonly int IdToonBrightColor = Shader.PropertyToID("_ToonBrightColor");
        static readonly int IdVertexColorToonPower = Shader.PropertyToID("_VertexColorToonPower");
        static readonly int IdOutlineWidth = Shader.PropertyToID("_OutlineWidth");
        static readonly int IdOutlineColor = Shader.PropertyToID("_OutlineColor");
        static readonly int IdSilhouette = Shader.PropertyToID("_Silhouette");
        static readonly int IdSaturation = Shader.PropertyToID("_Saturation");
        static readonly List<Material> SharedMaterialsScratch = new List<Material>(8);

        public static void Apply(Renderer renderer, BgColor1UpdateInfo info, Color color, MaterialPropertyBlock block)
        {
            if (renderer == null) return;
            if (block == null) throw new ArgumentNullException(nameof(block));
            renderer.GetPropertyBlock(block);
            ApplyProperties(info, color, block);
            renderer.SetPropertyBlock(block);
            // Indexed overrides win over renderer-wide values. Merge existing blocks only;
            // an invented empty per-slot block would hide other timeline channels.
            SharedMaterialsScratch.Clear();
            renderer.GetSharedMaterials(SharedMaterialsScratch);
            int count = SharedMaterialsScratch.Count;
            SharedMaterialsScratch.Clear();
            for (int slot = 0; slot < count; slot++)
            {
                renderer.GetPropertyBlock(block, slot);
                if (block.isEmpty) continue;
                ApplyProperties(info, color, block);
                renderer.SetPropertyBlock(block, slot);
            }
        }

        private static void ApplyProperties(BgColor1UpdateInfo info, Color color, MaterialPropertyBlock block)
        {
            block.SetColor(IdCharaColor, color);
            block.SetColor(IdToonDarkColor, info.toonDarkColor);
            block.SetColor(IdToonBrightColor, info.toonBrightColor);
            block.SetFloat(IdVertexColorToonPower, info.vertexColorToonPower);
            // Native0x4DB4DA6 uses0.325 before SetOutlineParameter0x51A5C30.
            block.SetFloat(IdOutlineWidth, info.outlineWidthPower * .325f);
            block.SetColor(IdOutlineColor, OutlineColor(info.outlineColor, info.outlineColorBlend));
            block.SetFloat(IdSilhouette, info.IsSilhouette ? 1f : 0f);
            block.SetFloat(IdSaturation, info.Saturation);
        }
    }
}
