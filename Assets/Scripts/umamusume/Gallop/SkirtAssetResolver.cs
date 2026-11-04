using System;
using System.Collections.Generic;

namespace Gallop
{
    public static class SkirtAssetResolver
    {
        public static bool TryResolve(IReadOnlyDictionary<string, UmaDatabaseEntry> assets, string bodyPath,
            string bodyClothPath, out UmaDatabaseEntry entry)
        {
            entry = null;
            if (assets == null || string.IsNullOrEmpty(bodyPath) || string.IsNullOrEmpty(bodyClothPath)) return false;
            int bodySlash = bodyPath.LastIndexOf('/');
            int clothSlash = bodyClothPath.LastIndexOf('/');
            if (bodySlash < 0 || clothSlash < 0) return false;
            string bodyDirectory = bodyPath.Substring(0, bodySlash);
            if (!bodyClothPath.StartsWith(bodyDirectory + "/", StringComparison.Ordinal)) return false;
            string name = bodyClothPath.Substring(clothSlash + 1);
            int marker = name.LastIndexOf("_cloth", StringComparison.Ordinal);
            if (!name.StartsWith("pfb_bdy", StringComparison.Ordinal) || marker < 0 || name.Contains("_bust")
                || marker + 8 != name.Length || !int.TryParse(name.Substring(marker + 6), out int category)) return false;
            // Native GetSkirtParamDataPath 0x52C6150: ast_bdy{body}_{sub}{gender}_skirt{category:D2}.
            // Use the already-resolved body cloth's directory/identity, not a guessed body or dress path.
            category = category == 0 ? 0 : category == 1 ? 1 : 2;
            string assetName = bodyClothPath.Substring(0, clothSlash + 1) + "ast_" + name.Substring(4, marker - 4)
                + "_skirt" + category.ToString("D2");
            return assets.TryGetValue(assetName, out entry);
        }
    }
}
