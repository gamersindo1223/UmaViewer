using System;
using System.Collections.Generic;
using System.Data;
using Gallop.Live.Cutt;
using UnityEngine;
using ColorType = Gallop.Live.Cutt.LiveTimelineDefine.ColorType;

namespace Gallop.Live
{
    // Matching October GameAssembly_dump.dll: GetBgColor0x4E04E70 / GetCharaData0x4E04FE0.
    // dump.cs SHA256:9fbb8a250fe9fc393d03d23a32f7efb7351407da8f892b4b7979caf334bddc75.
    // Camera colours are current-key assignments, not the interpolated BgColor1 character channel.
    public static class LiveCameraBackgroundColor
    {
        public const int EnableAttribute = 0x40000; // IsEnabledBgColor0x4E03120.

        public static bool IsEnabled(LiveTimelineKeyCameraPositionData key)
            => key != null && ((int)key.attribute & EnableAttribute) != 0;

        public static Color Resolve(LiveTimelineKeyCameraPositionData key,
            LiveCharacterColor.PaletteLookup palette = null)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            ColorType type;
            switch (key.BgColorType)
            {
                case LiveCameraBgColorType.CharacterImageColorMain: type = ColorType.CharacterImageColorMain; break;
                case LiveCameraBgColorType.CharacterImageColorSub: type = ColorType.CharacterImageColorSub; break;
                case LiveCameraBgColorType.CharacterUIColorMain: type = ColorType.CharacterUIColorMain; break;
                case LiveCameraBgColorType.CharacterUIColorSub: type = ColorType.CharacterUIColorSub; break;
                default: return key.BgColor; // Native Direct AND unrecognised enum values retain authored RGBA.
            }

            // GetBgColor itself does not gate on attribute. Main0x4DC5DC3 and multi0x4DD8897
            // gate the assignment using the CURRENT key; a disabled bit means hold the camera colour.
            int slot = key.BgColorTargetCharacterIndex;
            return slot >= 0 && palette != null && palette(type, slot, out var color) ? color : key.BgColor;
        }

        public static bool TryReadSelectedPalette(IReadOnlyList<CharaEntry> selected, ColorType type,
            int slot, Func<int, DataRow> masterLookup, out Color color)
        {
            color = default;
            if (PaletteColumn(type) == null || selected == null || slot < 0 || slot >= selected.Count
                || selected[slot] == null || masterLookup == null) return false;

            // Director.TryGetLiveSettingsCharacterData0x4D382A0 checks the selected array,
            // not camera-relative flags or spawned locators. CharacterData ctor0x4D72DDD
            // stores CharaId=1 for a mob and stores its MobId separately at+0x48.
            // GetCharaData0x4E050A6 queries chara_data using CharaId(+0x10), never mob_data.
            var character = selected[slot];
            int nativeCharaId = character.IsMob ? 1 : character.Id;
            return TryReadPalette(masterLookup(nativeCharaId), type, out color);
        }

        public static bool TryReadPalette(DataRow character, ColorType type, out Color color)
        {
            color = default;
            string column = PaletteColumn(type);
            if (character == null || column == null) return false;
            if (!character.Table.Columns.Contains(column))
                throw new InvalidOperationException("Camera palette source is missing native chara_data." + column);

            // MasterCharaData.MainColor/SubColor/UIMainColor/UISubColor:
            // 0x374BED0/0x374BFC0/0x374C0E0/0x374C4D0 prefix '#' unconditionally.
            // Reuse the shared master-column parser where its input contract is identical.
            string text = character.IsNull(column) ? string.Empty : Convert.ToString(character[column]);
            if (!string.IsNullOrEmpty(text) && text[0] != '#'
                && LiveCharacterColor.TryReadPalette(character, type, out color)) return true;

            // TextUtil.ToColor0x4B417C0 returns the parser's output without checking success.
            // Installed UnityPlayer SHA256:4a17770dea05bc9dfcfe4f94f2e11c3855617dafff441741be022d707a75cd96.
            // DoTryParseHtmlColor0xEE500 ->0x596050:0x59605D writes Color32=0xFFFFFFFF
            // before validation; failure0x5966E4 returns false without replacing that WHITE.
            // GameAssembly0x5D3A370 then overwrites TextUtil's initial zero with the icall's RGBA.
            // Missing ROW falls back to key.BgColor; an invalid present colour returns native white.
            // Preserve the native prefix even for an already-prefixed value, and use the parser
            // output rather than hardcoding its fallback into the runtime implementation.
            ColorUtility.TryParseHtmlString("#" + text, out color);
            return true;
        }

        private static string PaletteColumn(ColorType type)
        {
            switch (type)
            {
                case ColorType.CharacterImageColorMain: return "image_color_main";
                case ColorType.CharacterImageColorSub: return "image_color_sub";
                case ColorType.CharacterUIColorMain: return "ui_color_main";
                case ColorType.CharacterUIColorSub: return "ui_color_sub";
                default: return null; // Camera enum has no training-colour modes5/6.
            }
        }
    }
}
