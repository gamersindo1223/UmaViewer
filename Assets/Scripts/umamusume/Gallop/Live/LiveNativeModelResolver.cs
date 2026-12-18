using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Gallop.Live
{
    // October CharacterBuildPathInfo0x32C1150 is the dispatch authority. A special
    // body is BodyType>=100 (ModelLoader0x5764C90), not a costume-string length.
    public static class LiveNativeModelResolver
    {
        public static LiveActorPlan Resolve(LiveActorSelection selection, LiveModelDataSource data)
        {
            if (selection == null) throw new ArgumentNullException(nameof(selection));
            if (data == null) throw new ArgumentNullException(nameof(data));
            var actor = new LiveActorContext(selection, data);
            var models = new List<LiveModelPlan> { ResolveModel(actor, 0, data) };
            if (selection.DressIds[1] > 0) models.Add(ResolveModel(actor, 1, data));
            return new LiveActorPlan(actor, models);
        }

        public static int BodyParts(int gender, int bodyShape, bool useGender)
        {
            // DressData.GetBodyPartsID0x374CEE0 ignores other gender/shape values;
            // geometry uses use_gender!=0, additional textures/cloth use use_gender==2.
            int id = useGender && (gender == 1 || gender == 2) ? gender : 0;
            return bodyShape == 1 ? id + 3 : id;
        }
        static string F(string format, params object[] args) => string.Format(CultureInfo.InvariantCulture, format, args);
        static string D(int value, string format = "D") => value.ToString(format, CultureInfo.InvariantCulture);

        static LiveModelPlan ResolveModel(LiveActorContext actor, int slot, LiveModelDataSource data)
        {
            var selection = actor.Selection;
            var dress = data.Dress(selection.DressIds[slot]);
            int id = dress.Int("id"), body = dress.Int("body_type"), sub = dress.Int("body_type_sub");
            int setting = dress.Int("body_setting"), owner = dress.Int("chara_id");
            if (body <= 0 || sub < 0 || setting < 0 || setting > 4 || dress.Int("use_live") <= 0)
                throw new InvalidOperationException("Invalid native live dress metadata: " + id);
            // CharacterData0x4D72D99..4D72DBD validates the actor's primary dress owner.
            // Apply the same ownership contract to a requested secondary rather than substituting it.
            if (!actor.IsMob && owner != 0 && owner != actor.CharacterId)
                throw new InvalidOperationException("Live dress belongs to a different character: " + id);
            bool special = body >= 100;
            int rawColor = selection.DressColors[slot], color = rawColor == -1 ? 0 : rawColor;
            if (rawColor < -1) throw new InvalidOperationException("Invalid native dress color: " + rawColor);
            if (setting == 2 && (dress.Int("color_num") <= 0 || color >= dress.Int("color_num")))
                throw new InvalidOperationException("dress_color is outside dress_data.color_num: " + id);
            int requestedHead = selection.HeadSubIds[slot];
            // CreateEditableCharacterBuildInfo0x4D20B14: negative means use dress head;
            // explicit zero DOES NOT mean use dress head. Rebuild0x32B5E6A.
            int head = actor.IsMob ? 0 : requestedHead < 0 ? dress.Int("head_sub_id") : requestedHead;
            if (head < 0) throw new InvalidOperationException("Unresolved native head subtype for dress " + id);
            int geometryParts = BodyParts(actor.Gender, dress.Int("body_shape"), dress.Int("use_gender") != 0);
            int additionalParts = BodyParts(actor.Gender, dress.Int("body_shape"), dress.Int("use_gender") == 2);
            string common = F("bdy{0:D4}_{1:D2}", body, sub);
            string bodyStem = special ? F("bdy{0}_{1:D2}", actor.CharacterId, sub)
                : common + (actor.IsPersonal ? "_" + D(actor.CharacterId) : string.Empty);
            string bodyRoot = "3d/chara/body/" + bodyStem + "/";
            string costume = special ? D(sub, "D2") : F("{0:D4}_{1:D2}_{2:D2}", body, sub, geometryParts);
            string bodyPath = bodyRoot + "pfb_" + bodyStem + (special ? string.Empty
                : F("_{0:D2}_{1}_{2}_{3}", geometryParts, actor.HeightId, actor.Shape, actor.Bust));
            var resources = new List<LiveModelResource>(); var textures = new List<LiveModelTexture>();
            Action<LiveModelResourceRole, string, bool, int> resource = (role, path, required, category) =>
            {
                string key = data.Asset(path, required);
                if (key != null) resources.Add(new LiveModelResource(role, key, category));
            };
            Action<LiveModelTextureTarget, LiveNativeTextureRole, int, string, string, bool> texture = (target, role, index, dry, wet, required) =>
            {
                string dryKey = dry == null ? null : data.Asset(dry, required);
                string wetKey = wet == null ? null : data.Asset(wet, false);
                if (dryKey != null || wetKey != null) textures.Add(new LiveModelTexture(target, role, index, dryKey, wetKey));
            };
            resource(LiveModelResourceRole.Body, bodyPath, true, -1);
            string headStem = F("chr{0:D4}_{1:D2}", actor.CharacterId, head);
            string headRoot = "3d/chara/head/" + headStem + "/";
            if (actor.IsMob)
            {
                resource(LiveModelResourceRole.Head, headRoot + F("pfb_{0}_face{1:D3}", headStem, actor.FaceModelId), true, -1);
                resource(LiveModelResourceRole.Hair, headRoot + F("pfb_{0}_hair{1:D3}", headStem, actor.HairModelId), true, -1);
                AddMobTextures(actor, dress, texture);
            }
            else resource(LiveModelResourceRole.Head, headRoot + "pfb_" + headStem, true, -1);

            ResolveTailIds(actor, dress, out int tail, out int tailSub);
            if (tail >= 0 && tailSub >= 0)
            {
                string tailStem = F("tail{0:D4}_{1:D2}", tail, tailSub), tailRoot = "3d/chara/tail/" + tailStem + "/";
                resource(LiveModelResourceRole.Tail, tailRoot + "pfb_" + tailStem, true, -1);
                // GetTailTexturePathsDic0x32C08EF: explicit dress tail keeps embedded
                // material references; ONLY negative dress tail id loads per-character colours.
                if (actor.IsMob || dress.Int("tail_model_id") < 0)
                    foreach (LiveNativeTextureRole role in new[] { LiveNativeTextureRole.Diffuse, LiveNativeTextureRole.MultiBase,
                        LiveNativeTextureRole.MultiOption, LiveNativeTextureRole.ShaderColor })
                    {
                        int character = role == LiveNativeTextureRole.MultiBase || role == LiveNativeTextureRole.MultiOption
                            ? 0 : actor.IsMob ? 1 : actor.CharacterId;
                        string dry = tailRoot + F("textures/tex_{0}_{1:D4}_{2}", tailStem, character, Suffix(role));
                        string wet = dress.Int("is_wet") != 0 && (role == LiveNativeTextureRole.Diffuse || role == LiveNativeTextureRole.ShaderColor)
                            ? dry + "_wet" : null;
                        texture(LiveModelTextureTarget.Tail, role, 0, dry, wet, true);
                    }
                if (actor.IsMob)
                {
                    string area = tailRoot + F("textures/tex_{0}_0001_area", tailStem);
                    texture(LiveModelTextureTarget.Tail, LiveNativeTextureRole.Area, 0, area, dress.Int("is_wet") != 0 ? area + "_wet" : null, false);
                }
                else if (dress.Int("tail_model_id") >= 0 && dress.Int("is_wet") != 0)
                    foreach (var role in new[] { LiveNativeTextureRole.Diffuse, LiveNativeTextureRole.ShaderColor })
                        texture(LiveModelTextureTarget.Tail, role, 0, null,
                            tailRoot + "textures/tex_" + tailStem + "_" + Suffix(role) + "_wet", false);
                // LoadWetTexture0x5767CB5 calls GetTailWetEmissiveTexturePath with
                // CHARACTER/HEAD subtype, not the resolved tail-model override identifiers.
                if (!actor.IsMob && dress.Int("is_wet") != 0)
                    texture(LiveModelTextureTarget.Tail, LiveNativeTextureRole.Emissive, 0, null,
                        F("3d/chara/tail/tail{0:D4}_{1:D2}/textures/tex_tail{0:D4}_{1:D2}_emi_wet", actor.CharacterId, head), false);
                resource(LiveModelResourceRole.TailCloth, tailRoot + "clothes/pfb_" + tailStem + "_cloth00", false, 0);
            }

            if (actor.AttachmentModelId >= 0 && !special)
            {
                // Native loaders guard this prefab with IsExistAsset (0x57613F6, 0x32CE9D6).
                resource(LiveModelResourceRole.Attachment,
                    F("3d/chara/attach/attach{0:D4}_{1:D2}/pfb_attach{0:D4}_{1:D2}_{2:D4}_{3:D2}",
                        actor.CharacterId, actor.AttachmentModelId, body, sub), false, -1);
                // Constructor0x32C2E35 leaves AttachmentSwapTextureName empty. Wet
                // loader0x5767CD1/7E24 requests exactly these four ResourcePath suffixes.
                if (dress.Int("is_wet") != 0)
                    foreach (var role in new[] { LiveNativeTextureRole.Diffuse, LiveNativeTextureRole.MultiBase,
                        LiveNativeTextureRole.MultiOption, LiveNativeTextureRole.ShaderColor })
                        texture(LiveModelTextureTarget.Attachment, role, 0, null,
                            F("3d/chara/attach/attach{0:D4}_{1:D2}/textures/tex_attach{0:D4}_{1:D2}_{2}_wet",
                                actor.CharacterId, actor.AttachmentModelId, Suffix(role)), false);
            }

            // Live cloth category0; additional part suffix is absent iff GetBodyPartsID==0.
            // CySpring category-specific fallback is a solver concern: never choose another
            // dress/category because one file is missing.
            string clothRoot = "3d/chara/body/" + (special ? bodyStem : common) + "/clothes/pfb_" + (special ? bodyStem : common);
            string additional = additionalParts == 0 ? string.Empty : "_" + D(additionalParts, "D2");
            resource(LiveModelResourceRole.BodyCloth, clothRoot + (special ? string.Empty : additional) + "_cloth00", false, 0);
            resource(LiveModelResourceRole.BustCloth, clothRoot + (special ? "_bust" : additional + "_bust" + D(actor.Bust)) + "_cloth00", false, 0);
            resource(LiveModelResourceRole.HeadCloth, headRoot + "clothes/pfb_" + headStem
                + (actor.IsMob ? F("_hair{0:D3}", actor.HairModelId) : string.Empty) + "_cloth00", false, 0);

            LiveModelRow bodyPalette = null, hairPalette = null;
            if (actor.IsMob)
            {
                bodyPalette = data.MobDressColor(actor.MobDressColorId); hairPalette = data.MobHairColor(actor.HairColorId);
            }
            else if (setting == 4) bodyPalette = data.ResolveColorSet(actor.CharacterId, id, selection.ColorSetIds[slot]);
            AddBodyTextures(actor, dress, color, additionalParts, bodyPalette, texture);
            if (!actor.IsMob && dress.Int("is_wet") != 0)
                foreach (var target in new[] { LiveModelTextureTarget.Face, LiveModelTextureTarget.Hair, LiveModelTextureTarget.Mayu })
                    foreach (var role in new[] { LiveNativeTextureRole.Diffuse, LiveNativeTextureRole.ShaderColor, LiveNativeTextureRole.Emissive })
                        texture(target, role, 0, null, headRoot + "textures/tex_" + headStem + "_"
                            + (target == LiveModelTextureTarget.Hair ? "hair" : "face") + "_" + Suffix(role) + "_wet", false);
            foreach (string key in textures.SelectMany(item => new[] { item.DryKey, item.WetKey }).Where(key => key != null).Distinct(StringComparer.Ordinal))
                resources.Add(new LiveModelResource(LiveModelResourceRole.Texture, key));
            string shaderKey = data.Asset("shader", false, true);
            if (shaderKey != null) resources.Add(new LiveModelResource(LiveModelResourceRole.Shader, shaderKey));
            // Normal finalization loads these model-side assets independently of prefab
            // prerequisites. Keep them in the exact preflight closure too, including hidden
            // facial extras; never start an untracked late bundle download after scene switch.
            var auxiliaryKeys = new List<string>();
            void OptionalAuxiliary(string path)
            {
                string key = data.Asset(path, false);
                if (key != null) auxiliaryKeys.Add(key);
            }
            OptionalAuxiliary("3d/animator/drivenkeylocator");
            // EyeBlinkController.OnInitialize0x508A745, literal0xA00018C1. The native
            // runtime checks requiredness when it creates its blink owner for this model.
            OptionalAuxiliary("3d/Animator/ast_eyeblink_set");
            // Native resource identifiers, not actor content: teardrop model ResourcePath
            //0x33B9350 and mangame emotion assets read by normal LoadFaceMorph.
            for (int i = 0; i < 4; i++) OptionalAuxiliary(F("3d/effect/charaemotion/pfb_eff_chr_emo_eye_{0:D3}", i));
            for (int i = 0; i < 2; i++) OptionalAuxiliary(F("3d/chara/common/tear/tear{0:D3}/pfb_chr_tear{0:D3}", i));
            // Native static-tear controller uses this common texture, separate from the
            // animated teardrop prefabs. Requiredness is checked against actual head meshes.
            OptionalAuxiliary("3d/chara/common/textures/tex_chr_tear00");
            if (resources.Any(item => item.Role == LiveModelResourceRole.BodyCloth))
                OptionalAuxiliary("3d/chara/body/" + (special ? bodyStem : common) + "/clothes/ast_"
                    + (special ? bodyStem : common) + (special ? string.Empty : additional) + "_skirt00");
            string materialName = F("mtl_bdy{0:D4}_{1:D2}", special ? actor.CharacterId : body, sub);
            return new LiveModelPlan(actor, dress, slot, head, tail, tailSub, costume, materialName, bodyPalette, hairPalette,
                resources, textures, data.DependencyClosure(resources.Select(item => item.AssetKey).Concat(auxiliaryKeys)));
        }

        public static void ResolveTailIds(LiveActorContext actor, LiveModelRow dress, out int tail, out int sub)
        {
            // MasterDataUtil.GetTailModelIds0x517AE90. A negative subtype wins over
            // even a positive explicit model. Mob path0x32C18xx uses tail0001_00.
            if (actor.IsMob) { tail = 1; sub = 0; return; }
            sub = dress.Int("tail_model_sub_id"); tail = dress.Int("tail_model_id");
            if (sub < 0) { tail = sub = -1; return; }
            if (tail < 0) tail = actor.CharacterData.Int("tail_model_id");
            if (tail < 0) tail = sub = -1;
        }
        internal static string Suffix(LiveNativeTextureRole role)
        {
            switch (role)
            {
                case LiveNativeTextureRole.Diffuse: return "diff";
                case LiveNativeTextureRole.MultiBase: return "base";
                case LiveNativeTextureRole.MultiOption: return "ctrl";
                case LiveNativeTextureRole.ShaderColor: return "shad_c";
                case LiveNativeTextureRole.Emissive: return "emi";
                case LiveNativeTextureRole.Area: return "area";
                default: throw new ArgumentOutOfRangeException(nameof(role));
            }
        }
        static void AddBodyTextures(LiveActorContext actor, LiveModelRow dress, int color, int parts, LiveModelRow palette,
            Action<LiveModelTextureTarget, LiveNativeTextureRole, int, string, string, bool> add)
        {
            int type = dress.Int("body_type"), sub = dress.Int("body_type_sub"), setting = dress.Int("body_setting");
            bool special = type >= 100, wet = dress.Int("is_wet") != 0;
            string common = F("bdy{0:D4}_{1:D2}", type, sub);
            string stem = special ? F("bdy{0:D4}_{1:D2}", actor.CharacterId, sub)
                : common + (actor.IsPersonal ? F("_{0:D4}", actor.CharacterId) : string.Empty);
            string root = "3d/chara/body/" + stem + "/textures/tex_" + stem;
            for (int i = 0; i < 4; i++)
            {
                var role = (LiveNativeTextureRole)i; bool skin = i == 0 || i == 3;
                if (setting == 1)
                {
                    // Native Number group has separately sorted frame0 / skin1 / bib2.
                    // Default live CharacterBuildInfo0x32B6110 leaves FrameColor/ZekkenColor=0.
                    string frameRoot = "3d/chara/body/" + common + "/textures/offline/tex_" + common + "_00_waku0_" + Suffix(role);
                    string skinPath = "3d/chara/body/" + stem + "/textures/offline/tex_" + stem
                        + F("_00_{0}_{1}_{2:D2}_{3}", skin ? actor.Skin : 0, actor.Bust, skin ? actor.Socks : 0, Suffix(role));
                    string bib = "3d/chara/body/" + common + "/textures/zekken/tex_" + common
                        + F("_zekken0_{0}_{1}", actor.Bust, Suffix(role));
                    add(LiveModelTextureTarget.Body, role, 0, frameRoot, wet ? frameRoot + "_wet" : null, true);
                    add(LiveModelTextureTarget.Body, role, 1, skinPath, wet ? skinPath + "_wet" : null, true);
                    add(LiveModelTextureTarget.Body, role, 2, bib, wet ? bib + "_wet" : null, true);
                    continue;
                }
                string dry = special ? null : setting == 2
                    ? "3d/chara/body/" + common + "/textures/tex_" + common + F("_00_{0}_{1}_{2:D2}_{3}", skin ? actor.Skin : 0, actor.Bust, skin ? color : 0, Suffix(role))
                    : root + F("_{0:D2}_{1}_{2}_{3}", parts, skin ? actor.Skin : 0, actor.Bust, Suffix(role));
                string wetPath = dry == null ? root + "_" + Suffix(role) + "_wet" : dry + "_wet";
                // Personal wet format literally omits '_' between charaId and parts (literals3198..3202).
                if (actor.IsPersonal && !special && setting != 2)
                    wetPath = root + F("{0:D2}_{1}_{2}_{3}_wet", parts, skin ? actor.Skin : 0, actor.Bust, Suffix(role));
                add(LiveModelTextureTarget.Body, role, 0, dry, wet ? wetPath : null, !special);
            }
            if (special && wet) add(LiveModelTextureTarget.Body, LiveNativeTextureRole.Emissive, 0, null, root + "_emi_wet", false);
            else if (!special && setting != 1 && setting != 2 && wet)
                add(LiveModelTextureTarget.Body, LiveNativeTextureRole.Emissive, 0, null,
                    root + F(actor.IsPersonal ? "{0:D2}_{1}_{2}_emi_wet" : "_{0:D2}_{1}_{2}_emi_wet", parts, actor.Skin, actor.Bust), false);
            if (!special && setting != 1 && setting != 2 && (actor.IsMob || setting == 4))
            {
                string area = actor.IsMob ? root + F("_{0:D2}_0_0_area", parts)
                    : "3d/chara/body/" + common + "/textures/tex_" + common + F("_00_0_0_{0:D2}_area", palette == null ? -1 : palette.Int("area_map_id"));
                // LoadBodyTexture0x5765E9C checks IsExistAsset for area; no colour0 replacement.
                add(LiveModelTextureTarget.Body, LiveNativeTextureRole.Area, 0, area, wet ? area + "_wet" : null, false);
            }
        }
        static void AddMobTextures(LiveActorContext actor, LiveModelRow dress,
            Action<LiveModelTextureTarget, LiveNativeTextureRole, int, string, string, bool> add)
        {
            string head = "3d/chara/head/chr0001_00/textures/";
            string face = head + F("face/tex_chr0001_00_face{0:D3}", actor.FaceModelId);
            string hair = head + F("hair/tex_chr0001_00_hair{0:D3}", actor.HairModelId);
            bool wet = dress.Int("is_wet") != 0;
            foreach (var role in new[] { LiveNativeTextureRole.Diffuse, LiveNativeTextureRole.MultiBase,
                LiveNativeTextureRole.MultiOption, LiveNativeTextureRole.ShaderColor, LiveNativeTextureRole.Area })
            {
                bool skin = role == LiveNativeTextureRole.Diffuse || role == LiveNativeTextureRole.ShaderColor;
                string facePath = face + F("_{0}_{1}", skin ? actor.Skin : 0, Suffix(role));
                // GetMobHairTexturePaths0x32BFB20 passes gender only for MultiBase.
                string hairPath = hair + F("_{0}_{1}", role == LiveNativeTextureRole.MultiBase ? actor.Gender : 0, Suffix(role));
                add(LiveModelTextureTarget.Face, role, 0, facePath, wet && (skin || role == LiveNativeTextureRole.Area) ? facePath + "_wet" : null, true);
                add(LiveModelTextureTarget.Hair, role, 0, hairPath, wet && (skin || role == LiveNativeTextureRole.Area) ? hairPath + "_wet" : null, true);
            }
            add(LiveModelTextureTarget.Mayu, LiveNativeTextureRole.Diffuse, 0, face + F("_{0}_diff", actor.Skin), wet ? face + F("_{0}_diff_wet", actor.Skin) : null, true);
            add(LiveModelTextureTarget.Mayu, LiveNativeTextureRole.Area, 0, face + "_0_area", wet ? face + "_0_area_wet" : null, true);
            if (wet) add(LiveModelTextureTarget.Mayu, LiveNativeTextureRole.ShaderColor, 0, null, face + F("_{0}_shad_c_wet", actor.Skin), false);
            add(LiveModelTextureTarget.Eye, LiveNativeTextureRole.Diffuse, 0, face + "_0_eye0", null, true);
            add(LiveModelTextureTarget.Eye, LiveNativeTextureRole.Area, 0, face + "_0_eye0_area", null, true);
            add(LiveModelTextureTarget.Cheek0, LiveNativeTextureRole.Diffuse, 0, face + F("_{0}_cheek0", actor.Skin), null, true);
            add(LiveModelTextureTarget.Cheek1, LiveNativeTextureRole.Diffuse, 0, face + F("_{0}_cheek1", actor.Skin), null, true);
            for (int i = 0; i < 3; i++) add((LiveModelTextureTarget)((int)LiveModelTextureTarget.EyeHighlight0 + i),
                LiveNativeTextureRole.Diffuse, 0, face + F("_0_eyehi{0:D2}", i), null, true);
        }
    }
}
