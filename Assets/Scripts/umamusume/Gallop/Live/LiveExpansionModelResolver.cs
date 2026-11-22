using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Gallop.Live
{
    // Exact native BaseColor (dress_data.body_setting=2), not an area-map palette.
    // October CharacterBuildPathInfo.GetBodyBackDancerTexturePath 0x32B76A0;
    // stringliterals[3182], TextureType Diffuse0/MultiBase1/MultiOption2/ShaderColor3.
    public sealed class LiveBodyTexturePlan
    {
        public int DressColorId { get; }
        public string BodyStem { get; }
        public IReadOnlyList<string> DryKeys { get; }
        public IReadOnlyList<string> AssetKeys { get; }

        private LiveBodyTexturePlan(string stem, int color, List<string> dry, List<string> assets)
        {
            BodyStem = stem; DressColorId = color;
            DryKeys = dry.AsReadOnly(); AssetKeys = assets.AsReadOnly();
        }

        public static LiveBodyTexturePlan ResolveBaseColor(int bodyType, int bodySub, int skin,
            int bust, int color, int colorCount, Func<string, bool> hasAsset)
        {
            if (hasAsset == null) throw new ArgumentNullException(nameof(hasAsset));
            if (bodyType <= 0 || bodyType >= 100 || bodySub < 0 || skin < 0 || bust < 0)
                throw new InvalidOperationException("Unsupported native BaseColor body metadata.");
            if (colorCount <= 0 || color < 0 || color >= colorCount)
                throw new InvalidOperationException("dress_color is outside dress_data.color_num for body_setting 2.");
            string stem = string.Format(CultureInfo.InvariantCulture, "bdy{0:D4}_{1:D2}", bodyType, bodySub);
            var dry = new List<string>(); var assets = new List<string>();
            foreach (string role in new[] { "diff", "base", "ctrl", "shad_c" })
            {
                bool selected = role == "diff" || role == "shad_c";
                string key = string.Format(CultureInfo.InvariantCulture,
                    "3d/chara/body/{0}/textures/tex_{0}_00_{1}_{2}_{3:D2}_{4}",
                    stem, selected ? skin : 0, bust, selected ? color : 0, role);
                if (!hasAsset(key)) throw new InvalidOperationException("Missing exact BaseColor texture: " + key);
                dry.Add(key); assets.Add(key);
                // Wet suffix is native; presence is checked independently, never another colour.
                if (hasAsset(key + "_wet")) assets.Add(key + "_wet");
            }
            // Native roles Emissive4/Area5 return empty; don't attach an area palette to BaseColor.
            return new LiveBodyTexturePlan(stem, color, dry, assets);
        }
    }

    public sealed class LiveExpansionModel
    {
        public string CostumeId { get; }
        public string HeadCostumeId { get; }
        public bool HasTail { get; }
        public IReadOnlyList<string> RequiredAssetKeys { get; }
        // Null retains the ordinary body-texture loader; color dresses need exact texture roles.
        public LiveBodyTexturePlan BodyTextures { get; }
        public LiveActorPlan ActorPlan { get; }
        public IReadOnlyList<string> BodyTextureKeys => BodyTextures?.AssetKeys;

        internal LiveExpansionModel(string costume, string head, bool hasTail,
            List<string> assets, LiveBodyTexturePlan bodyTextures)
        {
            CostumeId = costume; HeadCostumeId = head; HasTail = hasTail;
            RequiredAssetKeys = assets.AsReadOnly();
            BodyTextures = bodyTextures;
        }

        internal LiveExpansionModel(LiveActorPlan plan)
        {
            ActorPlan = plan ?? throw new ArgumentNullException(nameof(plan));
            var model = plan.Models[0];
            CostumeId = model.CostumeId; HeadCostumeId = model.HeadCostumeId; HasTail = model.HasTail;
            RequiredAssetKeys = plan.RequiredAssetKeys;
        }
    }

    public static class LiveExpansionModelResolver
    {
        public static LiveExpansionModel Resolve(LiveExpansionDress selection, LiveActorSelection source, LiveModelDataSource data)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            return new LiveExpansionModel(LiveNativeModelResolver.Resolve(source.WithExpansion(selection), data));
        }
        // ModelPaths..ctor 0x32C1150 / DressData.IsExclusive 0x374CF50 / GetBodyPartsID
        // 0x374CEE0. Resolve only representations LoadNormalUma can load exactly; never
        // replace a valid authored dress by the fallback merely because its model is missing.
        public static LiveExpansionModel Resolve(LiveExpansionDress selection, int characterId,
            DataRow chara, Func<string, bool> hasAsset)
        {
            if (selection == null) throw new ArgumentNullException(nameof(selection));
            if (hasAsset == null) throw new ArgumentNullException(nameof(hasAsset));
            var dress = selection.Data;
            if (N(chara, "id") != characterId) throw new InvalidOperationException("Mismatched expansion chara_data.");
            int bodyType = N(dress, "body_type"), bodySub = N(dress, "body_type_sub");
            int owner = N(dress, "chara_id"), setting = N(dress, "body_setting"), head = N(dress, "head_sub_id");
            if (bodyType <= 0 || bodySub < 0 || head < 0 || setting < 0 || setting > 3 || N(dress, "use_live") <= 0)
                throw new NotSupportedException("Unsupported expansion dress model metadata: " + selection.DressId);
            int tail = N(dress, "tail_model_id"), tailSub = N(dress, "tail_model_sub_id");
            bool hasTail = tailSub >= 0;
            if (hasTail && (tail != -1 || tailSub != 0))
                throw new NotSupportedException("Unsupported expansion dress tail override: " + selection.DressId);
            int bust = N(chara, "bust");
            bool exclusive = bodyType >= 100 && owner >= 1;
            string costume, shortCostume;
            if (exclusive)
            {
                if (owner != characterId) throw new InvalidOperationException("Expansion dress belongs to another character.");
                costume = Digits(bodySub, "D2");
                if (costume.Length >= 4) throw new NotSupportedException("Expansion body subtype exceeds the loader's costume format.");
                shortCostume = Digits(characterId) + "_" + costume;
            }
            else
            {
                if (bodyType >= 100 || owner != 0) throw new NotSupportedException("Unsupported personal common expansion body.");
                int gender = N(chara, "sex"), shape = N(dress, "body_shape");
                int parts = N(dress, "use_gender") != 0 && (gender == 1 || gender == 2) ? gender : 0;
                if (shape == 1) parts += 3;
                shortCostume = Digits(bodyType, "D4") + "_" + Digits(bodySub, "D2");
                costume = shortCostume + "_" + Digits(parts, "D2");
            }
            string bodyStem = "bdy" + shortCostume, bodyRoot = "3d/chara/body/" + bodyStem + "/";
            string body = bodyRoot + "pfb_bdy" + (exclusive ? shortCostume : costume + "_" +
                Digits(N(chara, "height")) + "_" + Digits(N(chara, "shape")) + "_" + Digits(bust));
            string headCostume = Digits(head, "D2"), headStem = "chr" + Digits(characterId) + "_" + headCostume;
            var assets = new List<string>();
            Action<string> require = key =>
            {
                if (!hasAsset(key)) throw new InvalidOperationException("Missing exact expansion model asset: " + key);
                assets.Add(key);
            };
            require(body);
            // ApplyCharaExpansion 0x4D62A7C..0x4D62B60 constructs fresh CharacterInfo with
            // HeadSubId=-1; CreateEditableCharacterBuildInfo 0x4D20A60 then uses the NEW dress head.
            require("3d/chara/head/" + headStem + "/pfb_" + headStem);
            require("3d/chara/head/" + headStem + "/clothes/pfb_" + headStem + "_cloth00");
            string cloth = bodyRoot + "clothes/pfb_" + bodyStem;
            if (exclusive || hasAsset(cloth + "_cloth00"))
            {
                require(cloth + "_cloth00");
                require(cloth + (exclusive ? "_bust_cloth00" : "_bust" + Digits(bust) + "_cloth00"));
            }
            LiveBodyTexturePlan textures = null;
            if (setting == 2)
            {
                if (exclusive || N(chara, "personal_dress") != 0)
                    throw new NotSupportedException("Unresolved personal/exclusive BaseColor model metadata.");
                textures = LiveBodyTexturePlan.ResolveBaseColor(bodyType, bodySub, N(chara, "skin"), bust,
                    selection.DressColorId, N(dress, "color_num"), hasAsset);
                foreach (string key in textures.AssetKeys) require(key);
            }
            return new LiveExpansionModel(costume, headCostume, hasTail, assets, textures);
        }

        static int N(DataRow row, string field) => LiveCharacterExpansion.Number(row, field);
        static string Digits(int value, string format = "D") => value.ToString(format, CultureInfo.InvariantCulture);
    }
}
