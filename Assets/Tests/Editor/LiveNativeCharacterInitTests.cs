using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Gallop;
using Gallop.Live;
using NUnit.Framework;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // In-memory initialization/ownership fixtures, NOT a native visual/playback oracle.
    // These tests perform no asset import, disk write, Config access or native bundle read.
    public sealed class LiveNativeCharacterInitTests
    {
        private readonly List<Object> owned = new List<Object>();
        private readonly List<LiveLoadedModelParts> loaded = new List<LiveLoadedModelParts>();
        private readonly List<CharacterSpringOwner> springOwners = new List<CharacterSpringOwner>();
        private readonly List<GameObject> mangaSources = new List<GameObject>();
        private Dictionary<string, UmaDatabaseEntry> assets;
        private readonly Dictionary<string, Object[]> originals = new Dictionary<string, Object[]>();
        private LiveActorPlan actor;
        private GameObject actorRoot, bodyPrefab, headPrefab, mangaPrefab, tearPrefab;
        private FaceDrivenKeyTarget faceSource;
        private DrivenKeyTarget earSource;
        private FaceOverrideData overrideSource;
        private Material mangaMaterial, tearMaterial;
        private AnimatorController tearAnimatorController;
        private Shader bodyShader, faceShader, cheekShader, tearShader, mangaShader;
        private const string BodyCloth = "3d/chara/body/bdy0006_00/clothes/pfb_bdy0006_00_cloth00";
        private const string HeadCloth = "3d/chara/head/chr1001_00/clothes/pfb_chr1001_00_cloth00";
        private const string BustCloth = "3d/chara/body/bdy0006_00/clothes/pfb_bdy0006_00_bust2_cloth00";
        private const string LocatorKey = "3d/animator/drivenkeylocator";
        private const string StaticTearTexture = "3d/chara/common/textures/tex_chr_tear00";

        private T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        private GameObject Go(string name, Transform parent = null)
        {
            var value = Own(new GameObject(name));
            if (parent != null) value.transform.SetParent(parent, false);
            return value;
        }
        private static T Field<T>(object target, string name)
            => (T)target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
        private static AssetHolder Holder(GameObject target)
        {
            var holder = target.AddComponent<AssetHolder>();
            holder._assetTable = new AssetTable { list = new List<StringObjectPair>() };
            holder._assetTableValue = new AssetTableValue { list = new List<StringValuePair>() };
            return holder;
        }
        private static void Entry(AssetHolder holder, string key, Object value)
            => holder._assetTable.list.Add(new StringObjectPair { Key = key, Value = value });
        private static void Value(AssetHolder holder, string key, float value)
            => holder._assetTableValue.list.Add(new StringValuePair { Key = key, Value = value });
        private static List<FaceGroupInfo> Groups(params string[] names)
            => names.Select(name => new FaceGroupInfo { _trsArray = new List<TrsArray>
                { new TrsArray { _path = name, _scale = Vector3.one, _position = Vector3.zero, _rotation = Vector3.zero } } }).ToList();

        [SetUp]
        public void Setup()
        {
            bodyShader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures");
            faceShader = Shader.Find(LiveNativeShaderLibrary.SourceShaderName("Gallop/3D/Chara/ToonFace/TSER"));
            tearShader = Shader.Find(LiveNativeShaderLibrary.SourceShaderName("Gallop/3D/Chara/UnlitTear"));
            mangaShader = Shader.Find(LiveNativeShaderLibrary.SourceShaderName("Cygames/Effect/ZIgnore/TransparentZIgnore"));
            Assert.That(bodyShader, Is.Not.Null); Assert.That(faceShader, Is.Not.Null); Assert.That(tearShader, Is.Not.Null); Assert.That(mangaShader, Is.Not.Null);
            var keys = new List<string> { BodyCloth, HeadCloth, BustCloth, LocatorKey, StaticTearTexture };
            for (int i = 0; i < 4; i++) keys.Add($"3d/effect/charaemotion/pfb_eff_chr_emo_eye_{i:D3}");
            for (int i = 0; i < 2; i++) keys.Add($"3d/chara/common/tear/tear{i:D3}/pfb_chr_tear{i:D3}");
            assets = LiveModelPlanTests.BaseAssets(keys.ToArray());
            actor = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second: 7, secondColor: 3),
                new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, assets));
            actorRoot = Go("Actor parent with unrelated scale"); actorRoot.transform.localScale = Vector3.one * 3;
            BuildBody(); BuildHead(); BuildLocator(); BuildTear(); BuildManga();
            Cloth(BodyCloth, "BodySpring", "BodyTip"); Cloth(HeadCloth, "Ear_R", "EarTip_R");
            Cloth(BustCloth, "BustSpring", "BustTip", correctScale: true);
            foreach (var plan in actor.Models)
                foreach (string key in plan.Textures.SelectMany(t => new[] { t.DryKey, t.WetKey }).Where(key => key != null).Distinct())
                    if (!originals.ContainsKey(key)) originals[key] = new Object[] { Own(new Texture2D(1, 1) { name = key }) };
        }

        private void BuildBody()
        {
            bodyPrefab = Go("Body source");
            var position = Go("Position", bodyPrefab.transform);
            var hip = Go("Hip", position.transform);
            var chest = Go("Chest", hip.transform);
            var upbody = Go("UpBodyController", chest.transform);
            var head = Go("Head", chest.transform);
            var marker = Go("head_height", position.transform); marker.transform.position = new Vector3(0, 2, 0);
            foreach (var pair in new[] { new[] { "BodySpring", "BodyTip" }, new[] { "BustSpring", "BustTip" } })
            {
                var root = Go(pair[0], hip.transform); var tip = Go(pair[1], root.transform); tip.transform.localPosition = Vector3.down;
            }
            var holder = Holder(bodyPrefab); Entry(holder, "head", head); Entry(holder, "upbody_ctrl", upbody); Entry(holder, "head_height", marker);
            var renderer = Go("M_Body", bodyPrefab.transform).AddComponent<SkinnedMeshRenderer>();
            renderer.rootBone = position.transform; renderer.bones = new[] { position.transform, hip.transform, chest.transform, head.transform };
            renderer.sharedMaterial = Own(new Material(bodyShader) { name = "mtl_bdy0006_00" });
            originals[actor.Models[0].AssetKey(LiveModelResourceRole.Body)] = new Object[] { bodyPrefab };
        }

        private void BuildHead()
        {
            headPrefab = Go("Head source");
            var position = Go("Position", headPrefab.transform); var hip = Go("Hip", position.transform);
            var chest = Go("Chest", hip.transform); var head = Go("Head", chest.transform);
            foreach (string name in new[] { "Eye_target_locator_L", "Eye_target_locator_R", "Eye_tear_attach_01_L", "Eye_tear_attach_01_R",
                "Eye_tear_attach_02_L", "Eye_tear_attach_02_R", "Eye_tear_attach_03_L", "Eye_tear_attach_03_R", "Chin",
                "Ear_R", "Ear_L", "Eye_R", "Eye_L", "Brow_R", "Brow_L", "Mouth" })
                Go(name, head.transform);
            head.transform.Find("Eye_tear_attach_03_L").localPosition = new Vector3(-.2f, .4f, .3f);
            head.transform.Find("Eye_tear_attach_03_R").localPosition = new Vector3(.2f, .4f, .3f);
            Go("EarTip_R", head.transform.Find("Ear_R")).transform.localPosition = Vector3.up;
            Go("EarTip_L", head.transform.Find("Ear_L")).transform.localPosition = Vector3.up;
            var holder = Holder(headPrefab); Entry(holder, "head", head); Value(holder, "head_center_offset_y", .125f);
            // Follow-on exact admission: native0x50BB395/3BB requires BOTH tearmesh
            // pointers. The previous fixture implicitly admitted drops without static tears.
            foreach (var side in new[] { "l", "r" })
            {
                var mesh = Go("StaticTear_" + side, headPrefab.transform);
                mesh.AddComponent<MeshRenderer>().sharedMaterial = Own(new Material(tearShader) { name = "Static tear " + side, renderQueue = 2117 });
                Entry(holder, "tearmesh_" + side, mesh);
            }
            originals[StaticTearTexture] = new Object[] { Own(new Texture2D(1, 1) { name = "tex_chr_tear00" }) };
            var renderer = Go("M_Face", headPrefab.transform).AddComponent<SkinnedMeshRenderer>();
            renderer.rootBone = position.transform; renderer.bones = new[] { position.transform, hip.transform, chest.transform, head.transform, head.transform.Find("Ear_R") };
            renderer.sharedMaterials = new[] { Own(new Material(bodyShader) { name = "mtl_chr1001_00_eye" }),
                Own(new Material(bodyShader) { name = "mtl_chr1001_00_face" }) };
            faceSource = Own(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>());
            faceSource._eyeTarget = new List<EyeTarget> { new EyeTarget { _faceGroupInfo = Groups("Eye_R", "Eye_L") } };
            faceSource._eyebrowTarget = new List<EyebrowTarget> { new EyebrowTarget { _faceGroupInfo = Groups("Brow_R", "Brow_L") } };
            faceSource._mouthTarget = new List<MouthTarget> { new MouthTarget { _faceGroupInfo = Groups("Mouth") } };
            earSource = Own(ScriptableObject.CreateInstance<DrivenKeyTarget>());
            earSource._targetFaces = new List<TargetInfomation> { new TargetInfomation { _faceGroupInfo = Groups("Ear_R", "Ear_L") },
                new TargetInfomation { _faceGroupInfo = Groups("Ear_R", "Ear_L") } };
            overrideSource = Own(ScriptableObject.CreateInstance<FaceOverrideData>());
            overrideSource.Enable = true; overrideSource.IsBothEyesSetting = false;
            overrideSource.FaceOverrideArray = new FaceOverrideReplaceDataSet[0];
            Entry(holder, "facial_target", faceSource); Entry(holder, "ear_target", earSource); Entry(holder, "face_override", overrideSource);
            originals[actor.Models[0].AssetKey(LiveModelResourceRole.Head)] = new Object[] { headPrefab };
        }

        private void BuildLocator()
        {
            var locator = Go("DrivenKeyLocator");
            foreach (string name in new[] { "Ear_L_Ctrl", "Ear_R_Ctrl", "Eye_L_Base_Ctrl", "Eye_R_Base_Ctrl", "Eyebrow_L_Base_Ctrl",
                "Eyebrow_R_Base_Ctrl", "Mouth_Base_Ctrl", "Eyeball_L_Ctrl", "Eyeball_R_Ctrl", "Eyeball_all_Ctrl", "Manga_Ctrl", "Shade_Ctrl", "Cheek_Ctrl" })
                Go(name, locator.transform);
            for (int i = 0; i < 4; i++) Go($"Tear{i}_Ctrl", locator.transform);
            locator.AddComponent<Animator>(); originals[LocatorKey] = new Object[] { locator };
        }

        private void BuildTear()
        {
            tearPrefab = Go("Tear source"); var holder = Holder(tearPrefab);
            var joint = Go("joint", tearPrefab.transform);
            var renderer = Go("TearMesh", tearPrefab.transform).AddComponent<SkinnedMeshRenderer>();
            renderer.rootBone = joint.transform; renderer.bones = new[] { joint.transform };
            tearMaterial = Own(new Material(tearShader) { name = "Native tear source", renderQueue = 2117 });
            tearMaterial.SetFloat("_OffsetFactor", -7); tearMaterial.SetVector("_TexScrollParam", new Vector4(0, 0, .375f, 1));
            renderer.sharedMaterial = tearMaterial;
            var clip = Own(new AnimationClip { name = "anm_tear000_00", frameRate = 30 });
            clip.SetCurve("joint", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, 0, 2, 1));
            tearAnimatorController = Own(new AnimatorController { name = "In-memory tear controller" });
            tearAnimatorController.AddLayer("Base Layer");
            var machine = tearAnimatorController.layers[0].stateMachine; var state = machine.AddState("tear"); state.motion = clip; machine.defaultState = state;
            Own(machine); Own(state);
            tearPrefab.AddComponent<Animator>().runtimeAnimatorController = tearAnimatorController;
            Entry(holder, "default_animation", clip);
            Value(holder, "texture_width", 64); Value(holder, "texture_height", 64);
            Value(holder, "texture_part_width", 16); Value(holder, "texture_part_height", 16); Value(holder, "loop", 1);
            Value(holder, "attach_type", 0); Value(holder, "normalize_min_time", 0); Value(holder, "normalize_max_time", 1);
            for (int i = 0; i < 2; i++) originals[$"3d/chara/common/tear/tear{i:D3}/pfb_chr_tear{i:D3}"] = new Object[] { tearPrefab };
        }
        // Installed, index-resolved records 38974..38977 (2026-11-15), not invented
        // always-present invert values. Root component PPtrs and complete AssetHolder
        // payloads are decoded below and consumed by the real loader/finalizer. Geometry,
        // material and skeleton are synthetic ownership fixtures, not a pixel oracle.
        // Encrypted bundle SHA256s (same as the prior roster facial-bundles-01 evidence):
        // 000 50c5e9986216b96a158a33c0bf2be25b29d6527d4f3484900be75b7e9e8f14a1
        // 001 b651a1a443d31abe59d21d60ac3b1f1cd94f7139fbaaeeeaaa319f3fa8441778
        // 002 e3fea7eb8a9729b94155e9f74252d455fbb2c3bf2acb2ab1e3099316fa31cbb8
        // 003 f7db284553de8a2cb45e206abf866ab66fb4eb3efa9d83c6527dbc6d114e333a
        // Independent raw decoding equals UnityPy1.25 typetrees, with exact EOF. Receipt:
        // %TEMP%/umaviewer-native-manga-20261115-s4ku0n9v/evidence/installed-decoder-01/receipt.json
        private static readonly (long Root, long Transform, long Holder, string RootPayload, string RootSha,
            string HolderPayload, string HolderSha)[] MangaWitnesses =
        {
            (-2350362458371889786L, -1161492768881365639L, 0L,
                "AQAAAAAAAAB5LaQFe4zh7w0AAAAXAAAAcGZiX2VmZl9jaHJfZW1vX2V5ZV8wMDAAAAAB",
                "b513aaddc07f6470d89176239a61b2ee5c73aba00740e6f15e9bbcc029fea51a", null, null),
            (-8074293902102857945L, -7299292486498728010L, -7656228645125443640L,
                "AgAAAAAAAAC2x5AmKLSzmgAAAADIryCYnJy/lQ0AAAAXAAAAcGZiX2VmZl9jaHJfZW1vX2V5ZV8wMDEAAAAB",
                "8eb22e11fb200502298d9663bd51ed081d355193a4d632dbc2284e00b15c641b",
                "AAAAACd3Drl5WPKPAQAAAAAAAAC26eB6wF/hTwAAAAAAAAAAAQAAAA0AAAByZW5kZXJfb2Zmc2V0AAAAAAAAQA==",
                "97561d578eda09da7858172a57f056abf07db08bfc1d71ccfa0e95f58041bb4c"),
            (7364994990709404463L, -1373478037537887991L, 2571418835223847856L,
                "AgAAAAAAAAAJ6cB5AG3w7AAAAACwI0SCzoOvIw0AAAAXAAAAcGZiX2VmZl9jaHJfZW1vX2V5ZV8wMDIAAAAB",
                "c16dd5f991fd073bd96dd91b84a717d40b174206154f74fca9cd5278da12426d",
                "AAAAAC/zwzHstzVmAQAAAAAAAAC26eB6wF/hTwAAAAAAAAAAAQAAAAYAAABpbnZlcnQAAAAAgD8=",
                "0af7f257d70ea935f5572dcdaa9368377da3baeb4b1ebe634bfb23045f88900d"),
            (-8525251484762265919L, -1774072167832993513L, 1405979491517959406L,
                "AgAAAAAAAAAXQWhGwzph5wAAAADujGn55QqDEw0AAAAXAAAAcGZiX2VmZl9jaHJfZW1vX2V5ZV8wMDMAAAAB",
                "76d82d32deea20efc6f26922e6e86866ef0e70d49b13ea0b5d7d45adddfff715",
                "AAAAAMGm333xOLCJAQAAAAAAAAC26eB6wF/hTwAAAAAAAAAAAQAAAAYAAABpbnZlcnQAAAAAgD8=",
                "10cfe46822a49da4df7128242e461232019de42d19638f76c360cb4b7632a96b")
        };
        private static BinaryReader WitnessReader(string payload, string expectedSha)
        {
            var bytes = Convert.FromBase64String(payload);
            using (var hash = SHA256.Create())
                Assert.That(BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant(), Is.EqualTo(expectedSha));
            return new BinaryReader(new MemoryStream(bytes, false), Encoding.UTF8);
        }
        private static long WitnessLocalPointer(BinaryReader reader)
        {
            Assert.That(reader.ReadInt32(), Is.Zero, "Witness PPtrs must stay in their own serialized file.");
            return reader.ReadInt64();
        }
        private static void WitnessAlign(BinaryReader reader)
        {
            reader.BaseStream.Position = (reader.BaseStream.Position + 3) & ~3L;
            Assert.That(reader.BaseStream.Position, Is.LessThanOrEqualTo(reader.BaseStream.Length));
        }
        private static string WitnessString(BinaryReader reader)
        {
            int count = reader.ReadInt32();
            Assert.That(count, Is.InRange(0, 256));
            var bytes = reader.ReadBytes(count); Assert.That(bytes.Length, Is.EqualTo(count));
            WitnessAlign(reader);
            return new UTF8Encoding(false, true).GetString(bytes);
        }
        private void BuildManga()
        {
            mangaMaterial = Own(new Material(mangaShader) { name = "Manga source material", renderQueue = 2191 });
            foreach (var witness in MangaWitnesses)
            {
                GameObject prefab;
                using (var reader = WitnessReader(witness.RootPayload, witness.RootSha))
                {
                    int count = reader.ReadInt32();
                    Assert.That(count, Is.EqualTo(witness.Holder == 0 ? 1 : 2));
                    Assert.That(WitnessLocalPointer(reader), Is.EqualTo(witness.Transform));
                    if (count == 2) Assert.That(WitnessLocalPointer(reader), Is.EqualTo(witness.Holder));
                    int layer = reader.ReadInt32();
                    prefab = Go(WitnessString(reader)); prefab.layer = layer;
                    Assert.That(reader.ReadUInt16(), Is.Zero);
                    prefab.SetActive(reader.ReadBoolean());
                    Assert.That(reader.BaseStream.Position, Is.EqualTo(reader.BaseStream.Length));
                }
                // All four installed root Transform payloads author scale(1,1,1).
                if (witness.Holder != 0)
                    using (var reader = WitnessReader(witness.HolderPayload, witness.HolderSha))
                    {
                        Assert.That(WitnessLocalPointer(reader), Is.EqualTo(witness.Root));
                        var holder = Holder(prefab); holder.enabled = reader.ReadBoolean(); WitnessAlign(reader);
                        // Locally resolved MonoScript: Gallop.AssetHolder, assembly umamusume.
                        Assert.That(WitnessLocalPointer(reader), Is.EqualTo(5755987079056124342L));
                        Assert.That(WitnessString(reader), Is.Empty);
                        Assert.That(reader.ReadInt32(), Is.Zero, "Installed object-value table is empty.");
                        int count = reader.ReadInt32(); Assert.That(count, Is.InRange(0, 8));
                        for (int i = 0; i < count; i++) Value(holder, WitnessString(reader), reader.ReadSingle());
                        Assert.That(reader.BaseStream.Position, Is.EqualTo(reader.BaseStream.Length), "Do not hide a trailing/shifted numeric record.");
                    }
                prefab.AddComponent<MeshRenderer>().sharedMaterial = mangaMaterial;
                mangaSources.Add(prefab);
                originals["3d/effect/charaemotion/" + prefab.name] = new Object[] { prefab };
            }
            mangaPrefab = mangaSources[0];
        }
        private void Cloth(string path, string rootName, string tipName, bool correctScale = false)
        {
            var prefab = Go(path); var cloth = prefab.AddComponent<CySpringDataContainer>();
            cloth.UseCorrectScaleCalc = correctScale;
            cloth.springParam = new List<CySpringParamDataElement> { new CySpringParamDataElement { _boneName = rootName,
                _collisionRadius = .02f, _needEnvCollision = true, _childElements = new List<CySpringParamDataChildElement>
                    { new CySpringParamDataChildElement { _boneName = tipName, _collisionRadius = .01f } } } };
            cloth.collisionParam = new List<CySpringCollisionData>(); cloth.ConnectedBoneList = new List<ConnectedBoneData>();
            originals[path] = new Object[] { prefab };
        }
        // Reuse the initialized body/head/cloth/facial fixtures above. Separate hair/tail
        // exercise the resolver's real mob roles; no fabricated/uninitialized model owner.
        private void UseSeparateHairAndTail()
        {
            const string headKey = "3d/chara/head/chr0001_00/pfb_chr0001_00_face001";
            const string hairKey = "3d/chara/head/chr0001_00/pfb_chr0001_00_hair001";
            const string tailKey = "3d/chara/tail/tail0001_00/pfb_tail0001_00";
            const string headClothKey = "3d/chara/head/chr0001_00/clothes/pfb_chr0001_00_hair001_cloth00";
            var keys = new List<string> { headKey, hairKey, tailKey, headClothKey };
            // Same path contracts as LiveNativeModelResolver.AddMobTextures/ResolveModel;
            // these are synthetic input rows/assets, never installed data or production defaults.
            foreach (string suffix in new[] { "diff", "base", "ctrl", "shad_c", "area" })
            {
                int skin = suffix == "diff" || suffix == "shad_c" ? 1 : 0;
                int gender = suffix == "base" ? 1 : 0;
                keys.Add($"3d/chara/head/chr0001_00/textures/face/tex_chr0001_00_face001_{skin}_{suffix}");
                keys.Add($"3d/chara/head/chr0001_00/textures/hair/tex_chr0001_00_hair001_{gender}_{suffix}");
                if (suffix != "area") keys.Add($"3d/chara/tail/tail0001_00/textures/tex_tail0001_00_{(suffix == "base" || suffix == "ctrl" ? 0 : 1):D4}_{suffix}");
            }
            foreach (string suffix in new[] { "0_eye0", "0_eye0_area", "1_cheek0", "1_cheek1", "0_eyehi00", "0_eyehi01", "0_eyehi02" })
                keys.Add("3d/chara/head/chr0001_00/textures/face/tex_chr0001_00_face001_" + suffix);
            foreach (string key in keys) assets.Add(key, new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt });
            var palette = new List<object> { "id", 1 };
            foreach (string prefix in new[] { "color_", "toon_color_", "hair_color_", "hair_toon_color_", "mayu_color_", "mayu_toon_color_", "tail_color_", "tail_toon_color_", "eye_color_" })
                foreach (string channel in new[] { "r1", "r2", "g1", "g2", "b1", "b2" })
                { palette.Add(prefix + channel); palette.Add("FFFFFF"); }
            var mob = LiveModelPlanTests.Row("mob_id", 8001, "sex", 1, "chara_bust_size", 2, "chara_skin_color", 1, "socks", 3,
                "chara_height", 158, "attachment_model_id", -1, "chara_face_model", 1, "chara_hair_model", 1,
                "chara_hair_color", 1, "dress_color_id", 1, "hair_cutoff", 5000, "mayu_visible_type", 0);
            actor = LiveNativeModelResolver.Resolve(new LiveActorSelection(0, 1, 8001, new[] { 7, -1 }, new[] { 2, -1 }),
                new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, assets,
                    mobRows: new[] { mob }, mobHairColors: new[] { LiveModelPlanTests.Row(palette.ToArray()) },
                    mobDressColors: new[] { LiveModelPlanTests.Row(palette.ToArray()) }));
            var faceMaterials = headPrefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().sharedMaterials;
            faceMaterials[0].name = "mtl_chr0001_00_eye"; faceMaterials[1].name = "mtl_chr0001_00_face";
            // The mob plan authors Cheek0/Cheek1 textures; a head without M_Cheek is not a
            // valid mob fixture. Use its actual material role/property, not a skipped morph.
            cheekShader = Shader.Find(LiveNativeShaderLibrary.SourceShaderName("Gallop/3D/Chara/MultiplyCheek"));
            Assert.That(cheekShader, Is.Not.Null);
            Go("M_Cheek", headPrefab.transform).AddComponent<MeshRenderer>().sharedMaterial =
                Own(new Material(cheekShader) { name = "mtl_chr0001_00_cheek" });
            originals[headKey] = new Object[] { headPrefab }; originals[headClothKey] = originals[HeadCloth];
            BuildAppendage(hairKey, "Hair", true); BuildAppendage(tailKey, "Tail", false);
            foreach (string key in actor.Models[0].Textures.SelectMany(texture => new[] { texture.DryKey, texture.WetKey }).Where(key => key != null).Distinct())
                if (!originals.ContainsKey(key)) originals[key] = new Object[] { Own(new Texture2D(1, 1) { name = key }) };
        }
        private void BuildAppendage(string key, string partName, bool attachToHead)
        {
            var prefab = Go(partName + " source"); var position = Go("Position", prefab.transform);
            var hip = Go("Hip", position.transform); var attachment = hip;
            if (attachToHead) attachment = Go("Head", Go("Chest", hip.transform).transform);
            var tip = Go(partName + "Tip", attachment.transform);
            var holder = Holder(prefab); Entry(holder, "attachment", attachment); Entry(holder, "attachment_transform", attachment.transform); Entry(holder, "tip", tip);
            var renderer = Go("M_" + partName, prefab.transform).AddComponent<SkinnedMeshRenderer>();
            renderer.rootBone = position.transform; renderer.bones = position.GetComponentsInChildren<Transform>(true);
            renderer.sharedMaterial = Own(new Material(bodyShader) { name = "Borrowed " + partName + " material" });
            originals[key] = new Object[] { prefab };
        }
        private GameObject[] ModelSources()
            => actor.Models[0].Resources.Where(resource => resource.Role == LiveModelResourceRole.Body || resource.Role == LiveModelResourceRole.Head
                || resource.Role == LiveModelResourceRole.Hair || resource.Role == LiveModelResourceRole.Tail)
                .Select(resource => (GameObject)originals[resource.AssetKey].Single()).ToArray();
        private Avatar PrepareBorrowedModelAnimators()
        {
            var avatar = Own(AvatarBuilder.BuildGenericAvatar(bodyPrefab, bodyPrefab.name));
            Assert.That(avatar != null && avatar.isValid, Is.True);
            foreach (var source in ModelSources()) source.AddComponent<Animator>().runtimeAnimatorController = tearAnimatorController;
            bodyPrefab.GetComponent<Animator>().avatar = avatar;
            return avatar;
        }
        private void AssertBorrowedModelAssetsAlive(Avatar avatar, Material[] materials)
        {
            Assert.That(avatar != null && avatar.isValid, Is.True);
            Assert.That(tearAnimatorController != null, Is.True);
            Assert.That(bodyPrefab.GetComponent<Animator>().avatar, Is.SameAs(avatar));
            foreach (var source in ModelSources())
            {
                Assert.That(source != null && source.activeSelf, Is.True);
                Assert.That(source.GetComponent<Animator>().enabled, Is.True);
                Assert.That(source.GetComponent<Animator>().runtimeAnimatorController, Is.SameAs(tearAnimatorController));
            }
            Assert.That(materials.All(material => material != null), Is.True);
            Assert.That(originals.Values.SelectMany(values => values).All(value => value != null), Is.True);
            Assert.That(faceSource != null && earSource != null && overrideSource != null, Is.True);
            Assert.That(earSource._targetFaces[0]._faceGroupInfo[0]._trsArray[0].transform, Is.Null);
        }
        private LiveLoadedModelParts Load(int dressIndex = 0, Action<LiveLoadedModelParts> beforeInitialize = null,
            Action<LiveLoadedModelParts> afterInitialize = null)
        {
            var library = LiveNativeShaderLibrary.ForReferenceTests(name => name == "Gallop/3D/Chara/UnlitTear" ? tearShader
                : name == "Cygames/Effect/ZIgnore/TransparentZIgnore" ? mangaShader
                : name == "Gallop/3D/Chara/ToonFace/TSER" ? faceShader
                : name == "Gallop/3D/Chara/MultiplyCheek" ? cheekShader : bodyShader);
            var parts = LiveNativeModelLoader.Load(actor.Models[dressIndex], new CharaEntry { Id = actor.Context.Selection.IdentityId,
                IsMob = actor.Context.IsMob, Name = "fixture" }, actorRoot.transform, assets,
                (container, entry, role, instance) => container.RegisterNativeLiveAsset(entry, role, instance),
                value =>
                {
                    beforeInitialize?.Invoke(value);
                    value.Container.InitializeNativeLiveParts(value, entry => originals[entry.Name]);
                    afterInitialize?.Invoke(value);
                },
                readAssets: entry => originals[entry.Name], sharedShaders: library);
            loaded.Add(parts);
            parts.Container.NativeEngineTimeScale = () => 1f;
            parts.Container.NativeCharacterAlpha = () => .8f;
            return parts;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var owner in springOwners) owner.Dispose(); springOwners.Clear();
            foreach (var value in loaded) value.Dispose(); loaded.Clear();
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear(); originals.Clear(); mangaSources.Clear();
        }

        private void AssertMangaPair(LiveLoadedModelParts parts, int index, Vector3 expectedRightScale)
        {
            var character = parts.Container; var source = mangaSources[index];
            var left = character.LeftMangaObject[index]; var right = character.RightMangaObject[index];
            Assert.That(left, Is.Not.SameAs(source)); Assert.That(right, Is.Not.SameAs(source));
            Assert.That(left, Is.Not.SameAs(right));
            Assert.That(left.transform.parent, Is.SameAs(character.HeadBone.transform.Find("Eye_target_locator_L")));
            Assert.That(right.transform.parent, Is.SameAs(character.HeadBone.transform.Find("Eye_target_locator_R")));
            Assert.That(left.transform.localScale, Is.EqualTo(source.transform.localScale));
            Assert.That(right.transform.localScale, Is.EqualTo(expectedRightScale));
            foreach (var instance in new[] { left, right })
            {
                Assert.That(instance.transform.localPosition, Is.EqualTo(source.transform.localPosition));
                Assert.That(Quaternion.Angle(instance.transform.localRotation, source.transform.localRotation), Is.LessThan(.001f));
                var renderer = instance.GetComponent<Renderer>(); var material = character.GetNativeLiveMaterial(renderer);
                Assert.That(renderer.sharedMaterial, Is.SameAs(material)); Assert.That(material, Is.Not.SameAs(mangaMaterial));
                Assert.That(material.renderQueue, Is.EqualTo(mangaMaterial.renderQueue));
                Assert.That(material.mainTexture, Is.SameAs(mangaMaterial.mainTexture));
                Assert.That(material.GetColor("_Color"), Is.EqualTo(mangaMaterial.GetColor("_Color")));
                Assert.That(parts.RenderersByPart[LiveModelResourceRole.Head], Does.Contain(renderer));
                Assert.That(parts.Materials.Slots.Single(slot => slot.Renderer == renderer).Source, Is.SameAs(mangaMaterial));
            }
        }
        private void AssertBorrowedMangaAlive()
        {
            Assert.That(mangaMaterial != null, Is.True);
            foreach (var source in mangaSources)
            {
                Assert.That(source != null && source.activeSelf, Is.True);
                Assert.That(source.GetComponent<Renderer>().sharedMaterial, Is.SameAs(mangaMaterial));
            }
        }

        [Test]
        public void NativeMangaInstalledPrefabPayloadsSurviveLoaderInitializationAndDisposal()
        {
            Assert.That(mangaSources.Select(source => source.name), Is.EqualTo(new[]
                { "pfb_eff_chr_emo_eye_000", "pfb_eff_chr_emo_eye_001", "pfb_eff_chr_emo_eye_002", "pfb_eff_chr_emo_eye_003" }));
            Assert.That(mangaSources[0].GetComponent<AssetHolder>() == null, Is.True);
            var holders = mangaSources.Skip(1).Select(source => source.GetComponent<AssetHolder>()).ToArray();
            Assert.That(holders.Select(holder => holder._assetTableValue.list.Single().Key), Is.EqualTo(new[] { "render_offset", "invert", "invert" }));
            Assert.That(holders.Select(holder => holder._assetTableValue.list.Single().Value), Is.EqualTo(new[] { 2f, 1f, 1f }));
            string[] holderBefore = holders.Select(JsonUtility.ToJson).ToArray();
            string materialBefore = UnityEditor.EditorJsonUtility.ToJson(mangaMaterial);
            var first = Load(0); var second = Load(1);
            foreach (var parts in new[] { first, second })
            {
                Assert.That(parts.Container.LeftMangaObject.Count, Is.EqualTo(4));
                Assert.That(parts.Container.RightMangaObject.Count, Is.EqualTo(4));
                for (int i = 0; i < 4; i++) AssertMangaPair(parts, i, i >= 2 ? new Vector3(-1, 1, 1) : Vector3.one);
                Assert.That(parts.Container.FaceDrivenKeyTarget != null && parts.Container.NativeTearSurface != null, Is.True);
                Assert.That(parts.Container.TearControllers.Count, Is.EqualTo(4), "Initialization must continue beyond manga.");
                var instances = parts.Container.LeftMangaObject.Concat(parts.Container.RightMangaObject).ToArray();
                var materials = instances.Select(instance => instance.GetComponent<Renderer>().sharedMaterial).ToArray();
                parts.RefreshRenderers(); parts.RefreshRenderers();
                Assert.That(instances.Select(instance => instance.GetComponent<Renderer>().sharedMaterial), Is.EqualTo(materials));
            }
            // The formerly failing001 must remain usable by the existing effect selector;
            // accepting missing invert must not silently drop or permanently hide that effect.
            var manga = first.Container.FaceDrivenKeyTarget.OtherMorphs.Single(morph => morph.name == "Manga_Ctrl");
            manga.BindProperties.Single(property => property.Type == BindProperty.BindType.EyeSelect).Value = 1;
            manga.BindProperties.Single(property => property.Type == BindProperty.BindType.Enable).Value = 1;
            first.Container.FaceDrivenKeyTarget.ChangeMorphEffect();
            Assert.That(first.Container.LeftMangaObject.Select(instance => instance.activeSelf), Is.EqualTo(new[] { false, true, false, false }));
            Assert.That(first.Container.RightMangaObject.Select(instance => instance.activeSelf), Is.EqualTo(new[] { false, true, false, false }));
            var firstObjects = first.Container.LeftMangaObject.Concat(first.Container.RightMangaObject).ToArray();
            var firstMaterials = firstObjects.Select(instance => instance.GetComponent<Renderer>().sharedMaterial).ToArray();
            var secondMaterials = second.Container.LeftMangaObject.Concat(second.Container.RightMangaObject)
                .Select(instance => instance.GetComponent<Renderer>().sharedMaterial).ToArray();
            first.Dispose(); first.Dispose();
            Assert.That(firstObjects.All(instance => instance == null), Is.True);
            Assert.That(firstMaterials.All(material => material == null), Is.True);
            Assert.That(secondMaterials.All(material => material != null), Is.True); Assert.That(second.Materials.IsAlive, Is.True);
            AssertBorrowedMangaAlive();
            second.Dispose();
            Assert.That(secondMaterials.All(material => material == null), Is.True);
            Assert.That(actorRoot.transform.childCount, Is.Zero);
            Assert.That(holders.Select(JsonUtility.ToJson), Is.EqualTo(holderBefore));
            Assert.That(UnityEditor.EditorJsonUtility.ToJson(mangaMaterial), Is.EqualTo(materialBefore));
            AssertBorrowedMangaAlive();
        }

        [TestCase(0f, false)] [TestCase(-0f, false)] [TestCase(-2f, false)]
        [TestCase(-.5f, false)] [TestCase(.25f, false)] [TestCase(.49999997f, false)]
        [TestCase(.5f, true)] [TestCase(.50000006f, true)] [TestCase(1f, true)] [TestCase(2f, true)]
        [TestCase(2147483520f, true)] [TestCase(2147483648f, false)]
        [TestCase(float.MaxValue, false)] [TestCase(float.MinValue, false)]
        [TestCase(float.NaN, false)] [TestCase(float.PositiveInfinity, false)] [TestCase(float.NegativeInfinity, false)]
        public void NativeMangaRightInversionUsesNativeRoundedFlagAndAssignedScale(float invert, bool expectedInvert)
        {
            // Threshold/overflow results come from0x50A49F5..4A26 and0x1FFD132..152,
            // not the old >0 or BOOL_THRESHOLD test; .5 uses AwayFromZero, not banker's rounding.
            var source = mangaSources[1]; var holder = source.GetComponent<AssetHolder>();
            Value(holder, "invert", invert);
            var scale = new Vector3(-2, 3, 4); source.transform.localScale = scale;
            source.transform.localPosition = new Vector3(.2f, -.3f, .4f);
            source.transform.localRotation = Quaternion.Euler(11, 23, 37);
            var child = Go("Borrowed manga child", source.transform); var childScale = new Vector3(5, 6, 7); child.transform.localScale = childScale;
            var texture = Own(new Texture2D(1, 1)); mangaMaterial.mainTexture = texture;
            mangaMaterial.SetColor("_Color", new Color(.2f, .3f, .4f, .5f));
            var parts = Load(); AssertMangaPair(parts, 1, expectedInvert ? new Vector3(-1, 1, 1) : scale);
            Assert.That(parts.Container.LeftMangaObject[1].transform.Find(child.name).localScale, Is.EqualTo(childScale));
            Assert.That(parts.Container.RightMangaObject[1].transform.Find(child.name).localScale, Is.EqualTo(childScale));
            Assert.That(source.transform.localScale, Is.EqualTo(scale));
            Assert.That(BitConverter.GetBytes(holder._assetTableValue.list.Last().Value), Is.EqualTo(BitConverter.GetBytes(invert)));
            parts.Dispose(); Assert.That(texture != null && child != null, Is.True);
            Assert.That(source.transform.localScale, Is.EqualTo(scale)); AssertBorrowedMangaAlive();
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void NativeMangaMissingHolderOrKeyDoesNotSkipEffects(int missingState)
        {
            var source = mangaSources[1]; var holder = source.GetComponent<AssetHolder>();
            if (missingState == 0) Object.DestroyImmediate(holder);
            else if (missingState == 1) holder._assetTableValue.list.Clear();
            // State2 is the real001 witness: render_offset=2, no invert (not an empty holder).
            var scale = new Vector3(2, 3, 4); source.transform.localScale = scale;
            var parts = Load();
            Assert.That(parts.Container.LeftMangaObject.Count, Is.EqualTo(4));
            Assert.That(parts.Container.RightMangaObject.Count, Is.EqualTo(4));
            AssertMangaPair(parts, 1, scale);
            Assert.That(parts.Container.FaceDrivenKeyTarget != null, Is.True);
            if (missingState != 0) Assert.That(holder._assetTableValue.list.Count, Is.EqualTo(missingState == 1 ? 0 : 1));
            parts.Dispose(); Assert.That(source.transform.localScale, Is.EqualTo(scale)); AssertBorrowedMangaAlive();
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)] [TestCase(5)]
        public void NativeMangaMalformedValueTableFailsAndRollsBack(int malformedState)
        {
            var holder = mangaSources[1].GetComponent<AssetHolder>();
            switch (malformedState)
            {
                case 0: holder._assetTableValue = null; break;
                case 1: holder._assetTableValue.list = null; break;
                case 2: holder._assetTableValue.list.Add(null); break;
                case 3: Value(holder, null, 1); break;
                case 4: Value(holder, "invert", 0); Value(holder, "invert", 1); break;
                case 5: Value(holder, "render_offset", 3); break;
            }
            LiveLoadedModelParts failed = null; GameObject root = null; Material[] materials = null;
            var error = Assert.Throws<InvalidOperationException>(() => Load(beforeInitialize: parts =>
            {
                failed = parts; root = parts.Container.gameObject; materials = parts.Materials.Materials.ToArray();
            }));
            Assert.That(error.Message, Is.EqualTo("Invalid native manga AssetHolder value table."));
            Assert.That(failed.IsDisposed, Is.True); Assert.That(failed.Materials.IsAlive, Is.False);
            Assert.That(root == null, Is.True); Assert.That(materials.All(material => material == null), Is.True);
            Assert.That(actorRoot.transform.childCount, Is.Zero); AssertBorrowedMangaAlive();
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
        public void NativeInitializationRequiredHeadCenterValueRemainsStrict(int malformedState)
        {
            LiveLoadedModelParts failed = null; GameObject root = null;
            var error = Assert.Throws<InvalidOperationException>(() => Load(beforeInitialize: parts =>
            {
                failed = parts; root = parts.Container.gameObject;
                var holder = parts.Head.GetComponent<AssetHolder>();
                switch (malformedState)
                {
                    case 0: holder._assetTableValue.list.Clear(); break;
                    case 1: Value(holder, "head_center_offset_y", 0); break;
                    case 2: holder._assetTableValue.list[0].Value = float.NaN; break;
                    case 3: holder._assetTableValue.list[0].Value = float.PositiveInfinity; break;
                    case 4: holder._assetTableValue.list[0].Value = float.NegativeInfinity; break;
                }
            }));
            Assert.That(error.Message, Is.EqualTo("Missing/invalid native AssetHolder value: head_center_offset_y"));
            Assert.That(failed.IsDisposed, Is.True); Assert.That(failed.Materials.IsAlive, Is.False);
            Assert.That(root == null, Is.True); Assert.That(actorRoot.transform.childCount, Is.Zero);
            AssertBorrowedMangaAlive();
        }

        [TestCase(0, false)] [TestCase(1, false)] [TestCase(2, false)]
        [TestCase(0, true)] [TestCase(1, true)] [TestCase(2, true)]
        public void NativeMergeOwnsOneDisabledRootAnimatorAndPreservesBorrowedAssets(int rootAnimatorState, bool separateHairAndTail)
        {
            if (separateHairAndTail) UseSeparateHairAndTail();
            var borrowedAvatar = PrepareBorrowedModelAnimators();
            var sourceMaterials = ModelSources().SelectMany(source => source.GetComponentsInChildren<Renderer>(true))
                .SelectMany(renderer => renderer.sharedMaterials).ToArray();
            var sourceBones = bodyPrefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().bones;
            Animator priorRoot = null, bodyAnimator = null; Transform position = null, head = null;
            Transform[] retained = null, duplicateHeadBones = null;
            var expectedBones = new Dictionary<SkinnedMeshRenderer, Transform[]>();
            var preparedMaterials = new Dictionary<Renderer, Material[]>();
            var holderBindings = new Dictionary<StringObjectPair, Object>();
            var parts = Load(beforeInitialize: value =>
            {
                var character = value.Container;
                // This is the same MonoBehaviour.GetComponent call that used CLR ?? in
                // production. Unity equality, not NUnit's CLR null assertion, admits absence.
                Assert.That(character.GetComponent<Animator>() == null, Is.True);
                Assert.That(character.GetComponents<Animator>(), Is.Empty);
                bodyAnimator = value.Body.GetComponent<Animator>();
                Assert.That(character.UmaAnimator, Is.SameAs(bodyAnimator), "Loader initially lends the BODY Animator, never the root.");
                if (rootAnimatorState != 0)
                {
                    priorRoot = character.gameObject.AddComponent<Animator>();
                    priorRoot.avatar = borrowedAvatar; priorRoot.runtimeAnimatorController = tearAnimatorController;
                    if (rootAnimatorState == 2)
                    {
                        Object.DestroyImmediate(priorRoot);
                        Assert.That(priorRoot == null, Is.True);
                        Assert.That(ReferenceEquals(priorRoot, null), Is.False, "The destroyed component still has a CLR wrapper.");
                        Assert.That(ReferenceEquals(priorRoot ?? bodyAnimator, priorRoot), Is.True, "CLR ?? does not use Unity's fake-null semantics.");
                        character.UmaAnimator = priorRoot;
                    }
                }
                position = value.Body.transform.Find("Position");
                head = ((GameObject)value.Body.GetComponent<AssetHolder>()._assetTable["head"]).transform;
                retained = position.GetComponentsInChildren<Transform>(true);
                var byName = retained.ToDictionary(bone => bone.name);
                duplicateHeadBones = value.Head.transform.Find("Position").GetComponentsInChildren<Transform>(true)
                    .Where(bone => byName.ContainsKey(bone.name)).ToArray();
                foreach (var renderer in value.AllRenderers)
                {
                    preparedMaterials.Add(renderer, renderer.sharedMaterials);
                    if (renderer is SkinnedMeshRenderer skin)
                        expectedBones.Add(skin, skin.bones.Select(bone => byName.TryGetValue(bone.name, out var survivor) ? survivor : bone).ToArray());
                }
                foreach (var holder in value.AssetHolders.Values.Where(holder => holder != null))
                    foreach (var pair in holder._assetTable.list)
                        if (pair.Value is GameObject go && byName.TryGetValue(go.name, out var survivor)) holderBindings.Add(pair, survivor.gameObject);
                        else if (pair.Value is Transform node && byName.TryGetValue(node.name, out survivor)) holderBindings.Add(pair, survivor);
            });
            var container = parts.Container; var animator = container.UmaAnimator; var avatar = animator.avatar;
            Assert.That(animator != null, Is.True);
            Assert.That(container.GetComponents<Animator>(), Is.EqualTo(new[] { animator }));
            Assert.That(animator.gameObject, Is.SameAs(container.gameObject));
            Assert.That(animator, Is.Not.SameAs(bodyAnimator));
            if (rootAnimatorState == 1) Assert.That(animator, Is.SameAs(priorRoot));
            if (rootAnimatorState == 2) Assert.That(ReferenceEquals(animator, priorRoot), Is.False);
            Assert.That(animator.enabled, Is.False); Assert.That(animator.runtimeAnimatorController == null, Is.True);
            Assert.That(container.ExternalAnimationClock, Is.True);
            Assert.That(avatar != null && avatar.isValid, Is.True); Assert.That(avatar, Is.Not.SameAs(borrowedAvatar));
            Assert.That(Field<List<Object>>(container, "_nativeInitObjects").OfType<Avatar>().ToArray(), Is.EqualTo(new[] { avatar }));
            Assert.That(container.OverrideController == null && container.FaceOverrideController == null, Is.True);
            Assert.That(actorRoot.GetComponents<Animator>(), Is.Empty);
            Assert.That(position.GetComponents<Animator>(), Is.Empty);
            Assert.That(container.Position, Is.SameAs(position)); Assert.That(position.parent, Is.SameAs(container.transform));
            Assert.That(container.HeadBone.transform, Is.SameAs(head));
            foreach (var bone in retained)
            {
                Assert.That(bone != null, Is.True); Assert.That(container.FindBoneByName(bone.name), Is.SameAs(bone));
                Assert.That(container.InitBoneTransform.ContainsKey(bone), Is.True);
            }
            Assert.That(duplicateHeadBones.All(bone => bone == null), Is.True, "EditMode retires duplicates immediately, not the retained skeleton.");
            foreach (var pair in expectedBones)
            {
                Assert.That(pair.Key.rootBone, Is.SameAs(position)); Assert.That(pair.Key.bones, Is.EqualTo(pair.Value));
                Assert.That(pair.Value.All(bone => bone != null && bone.IsChildOf(position)), Is.True);
            }
            foreach (var pair in holderBindings) Assert.That(pair.Key.Value, Is.SameAs(pair.Value));
            foreach (var pair in preparedMaterials) Assert.That(pair.Key.sharedMaterials, Is.EqualTo(pair.Value));
            Assert.That(parts.Hair != null && parts.Tail != null, Is.EqualTo(separateHairAndTail));
            foreach (var wrapper in new[] { parts.Body, parts.Head, parts.Hair, parts.Tail }.Where(wrapper => wrapper != null))
            {
                Assert.That(wrapper.activeSelf, Is.False);
                Assert.That(wrapper.GetComponent<Animator>().enabled, Is.False);
                Assert.That(wrapper.GetComponent<Animator>().runtimeAnimatorController, Is.SameAs(tearAnimatorController));
            }
            Assert.That(container.cySpringDataContainers.All(cloth => cloth.NativeSpring != null && !cloth.NativeSpring.IsDisposed), Is.True);
            Assert.That(bodyPrefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().bones, Is.EqualTo(sourceBones));
            if (separateHairAndTail)
            {
                var cheek = container.GetNativePartRenderer(LiveModelResourceRole.Head, "M_Cheek");
                Assert.That(cheek != null, Is.True);
                var cheekMaterial = container.GetNativeLiveMaterial(cheek);
                Assert.That(cheekMaterial.shader, Is.SameAs(cheekShader));
                Assert.That(cheekMaterial.mainTexture, Is.SameAs(container.CheekTex_0));
                var morph = container.FaceDrivenKeyTarget.OtherMorphs.Single(value => value.name == "Cheek_Ctrl");
                Assert.That(morph.BindGameObject, Is.SameAs(cheek.gameObject));
                Assert.That(morph.BindProperties.Select(property => property.BindTexture), Is.EqualTo(new[] { container.CheekTex_0, container.CheekTex_1 }));
            }
            var materials = parts.Materials.Materials.ToArray(); var root = container.gameObject;
            var initObjects = Field<List<Object>>(container, "_nativeInitObjects").ToArray();
            var tears = container.TearControllers.ToArray();
            var springs = container.cySpringDataContainers.Select(cloth => cloth.NativeSpring).ToArray();
            AssertBorrowedModelAssetsAlive(borrowedAvatar, sourceMaterials);
            parts.Dispose(); parts.Dispose();
            Assert.That(parts.IsDisposed, Is.True); Assert.That(parts.Materials.IsAlive, Is.False);
            Assert.That(root == null && animator == null && avatar == null && position == null, Is.True);
            Assert.That(initObjects.All(value => value == null), Is.True);
            Assert.That(tears.All(tear => tear.IsDisposed), Is.True);
            Assert.That(springs.All(spring => spring.IsDisposed), Is.True);
            Assert.That(materials.All(material => material == null), Is.True);
            Assert.That(actorRoot.transform.childCount, Is.Zero);
            AssertBorrowedModelAssetsAlive(borrowedAvatar, sourceMaterials);
        }

        [Test]
        public void NativeMergeRootDestructionReleasesAvatarAndMaterialsButNotBorrowedAssets()
        {
            var borrowedAvatar = PrepareBorrowedModelAnimators();
            var sourceMaterials = ModelSources().SelectMany(source => source.GetComponentsInChildren<Renderer>(true))
                .SelectMany(renderer => renderer.sharedMaterials).ToArray();
            var parts = Load(); var animator = parts.Container.UmaAnimator; var avatar = animator.avatar;
            var materials = parts.Materials.Materials.ToArray();
            var initObjects = Field<List<Object>>(parts.Container, "_nativeInitObjects").ToArray();
            var tears = parts.Container.TearControllers.ToArray();
            Assert.That(avatar != null && avatar.isValid, Is.True);
            Assert.That(parts.Container.gameObject.activeInHierarchy, Is.True);
            Object.DestroyImmediate(parts.Container.gameObject);
            Assert.That(parts.IsDisposed, Is.True); Assert.That(parts.Materials.IsAlive, Is.False);
            Assert.That(animator == null && avatar == null, Is.True);
            Assert.That(initObjects.All(value => value == null), Is.True);
            Assert.That(tears.All(tear => tear.IsDisposed), Is.True);
            Assert.That(materials.All(material => material == null), Is.True);
            parts.Dispose(); Assert.That(actorRoot.transform.childCount, Is.Zero);
            AssertBorrowedModelAssetsAlive(borrowedAvatar, sourceMaterials);

            // Unity does not promise OnDestroy for a root that was never active. The public
            // owner must release it explicitly, with no activation/gameplay callback workaround.
            actorRoot.SetActive(false);
            var inactive = Load(); var inactiveRoot = inactive.Container.gameObject;
            var inactiveObjects = Field<List<Object>>(inactive.Container, "_nativeInitObjects").ToArray();
            var inactiveMaterials = inactive.Materials.Materials.ToArray();
            var inactiveTears = inactive.Container.TearControllers.ToArray();
            Assert.That(inactiveRoot.activeInHierarchy, Is.False);
            inactive.Dispose(); inactive.Dispose();
            Assert.That(inactive.IsDisposed, Is.True); Assert.That(inactiveRoot == null, Is.True);
            Assert.That(inactiveObjects.All(value => value == null), Is.True);
            Assert.That(inactiveMaterials.All(value => value == null), Is.True);
            Assert.That(inactiveTears.All(tear => tear.IsDisposed), Is.True);
            Assert.That(actorRoot.transform.childCount, Is.Zero);
            AssertBorrowedModelAssetsAlive(borrowedAvatar, sourceMaterials);
        }

        [Test]
        public void NativeMergeFinalizerFailureRollsBackOwnedAvatarAndMaterials()
        {
            var borrowedAvatar = PrepareBorrowedModelAnimators();
            var sourceMaterials = ModelSources().SelectMany(source => source.GetComponentsInChildren<Renderer>(true))
                .SelectMany(renderer => renderer.sharedMaterials).ToArray();
            LiveLoadedModelParts failedParts = null; GameObject root = null; Avatar avatar = null; Material[] materials = null;
            var failure = new InvalidOperationException("Failure after real native initialization");
            var caught = Assert.Throws<InvalidOperationException>(() => Load(afterInitialize: value =>
            {
                failedParts = value; root = value.Container.gameObject; avatar = value.Container.UmaAnimator.avatar;
                materials = value.Materials.Materials.ToArray();
                Assert.That(avatar != null && avatar.isValid, Is.True);
                throw failure;
            }));
            Assert.That(caught, Is.SameAs(failure), "Rollback must retain the original finalizer exception.");
            Assert.That(failedParts.IsDisposed, Is.True); Assert.That(failedParts.Materials.IsAlive, Is.False);
            Assert.That(root == null && avatar == null, Is.True); Assert.That(materials.All(material => material == null), Is.True);
            Assert.That(actorRoot.transform.childCount, Is.Zero);
            AssertBorrowedModelAssetsAlive(borrowedAvatar, sourceMaterials);
        }

        [Test]
        public void NativeInitializationStillRejectsMissingRequiredHeadAndRollsBack()
        {
            LiveLoadedModelParts failedParts = null; GameObject root = null;
            var failure = Assert.Throws<InvalidOperationException>(() => Load(beforeInitialize: value =>
            {
                failedParts = value; root = value.Container.gameObject;
                Assert.That(root.GetComponents<Animator>(), Is.Empty);
                // Destroying the leased Head renderer fails the earlier material-owner guard.
                // Remove only the required binding so this test reaches head-holder admission.
                value.Container.Head = null;
                Assert.That(value.Head != null && value.Materials.IsAlive, Is.True);
            }));
            Assert.That(failure.Message, Is.EqualTo("Native body/head AssetHolder is required."));
            Assert.That(failedParts.IsDisposed, Is.True); Assert.That(failedParts.Materials.IsAlive, Is.False);
            Assert.That(root == null, Is.True); Assert.That(actorRoot.transform.childCount, Is.Zero);
            Assert.That(bodyPrefab != null && headPrefab != null, Is.True);
        }

        [Test]
        public void FullInitializationUsesSurvivingBodyPointersAndPreparedMaterialsWithoutPreviewGlobals()
        {
            var parts = Load(); var character = parts.Container;
            Assert.That(character.HeadBone, Is.SameAs(parts.Body.GetComponent<AssetHolder>()._assetTable["head"]));
            Assert.That(parts.Head.GetComponent<AssetHolder>()._assetTable["head"], Is.SameAs(character.HeadBone));
            Assert.That(character.NativeLiveHip, Is.SameAs(character.Position.Find("Hip")));
            Assert.That(character.NativeLiveHip, Is.Not.SameAs(character.UpBodyBone.transform));
            Assert.That(character.HeadBone.transform.IsChildOf(character.Position), Is.True);
            Assert.That(character.FindBoneByName("Head"), Is.SameAs(character.HeadBone.transform));
            Assert.That(character.FaceDrivenKeyTarget.Objs["Ear_R"].IsChildOf(character.HeadBone.transform), Is.True);
            Assert.That(character.FaceMaterial, Is.SameAs(character.GetNativeLiveMaterial(character.GetNativePartRenderer(LiveModelResourceRole.Head, "M_Face"), 1)));
            Assert.That(character.UmaAnimator.enabled || character.UmaFaceAnimator.enabled, Is.False);
            Assert.That(character.ExternalAnimationClock, Is.True);
            Assert.That(character.OverrideController, Is.Null); Assert.That(character.FaceOverrideController, Is.Null);
            Assert.That(character.Materials, Is.Empty, "No preview UI material toggles are constructed for native live actors.");
            Assert.That(mangaPrefab.activeSelf, Is.True); Assert.That(tearPrefab.activeSelf, Is.True);
            Assert.That(character.RightMangaObject[0].transform.localScale, Is.EqualTo(Vector3.one));
            Assert.That(character.RightMangaObject[2].transform.localScale, Is.EqualTo(new Vector3(-1, 1, 1)));
            foreach (var tear in character.TearControllers)
            {
                tear.NativeRuntime.Prepare(0, false);
                var material = tear.NativeRuntime.CurrentMaterial;
                var tearObject = tear.NativeRuntime.CurrentObject;
                Assert.That(material, Is.Not.SameAs(tearMaterial)); Assert.That(material.renderQueue, Is.EqualTo(2117));
                Assert.That(material.GetFloat("_OffsetFactor"), Is.EqualTo(-7));
                Assert.That(tear.UsesNativeClock, Is.True);
                parts.RefreshRenderers(); Assert.That(tearObject.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMaterial, Is.SameAs(material));
                Assert.That(parts.RenderersByPart[LiveModelResourceRole.Head], Does.Contain(tearObject.GetComponentInChildren<SkinnedMeshRenderer>(true)));
            }
            Assert.That(character.NativeTearSurface, Is.Not.Null);
            Assert.That(character.GetNativeLiveMaterial(character.StaticTear_L.GetComponent<Renderer>()).mainTexture,
                Is.SameAs(originals[StaticTearTexture][0]));
            Assert.That(tearMaterial.GetFloat("_OffsetFactor"), Is.EqualTo(-7)); Assert.That(mangaMaterial.renderQueue, Is.EqualTo(2191));
            Assert.Throws<InvalidOperationException>(() => character.InitializeNativeLiveParts(parts));
        }

        [Test]
        public void NativePoseInventoryExcludesLateEffectNodesWithDuplicateBoneNames()
        {
            var sourcePosition = bodyPrefab.transform.Find("Position");
            var sourceWaist = Go("Waist", sourcePosition.Find("Hip"));
            Entry(bodyPrefab.GetComponent<AssetHolder>(), "waist", sourceWaist);
            var parts = Load(); var model = parts.Container;
            var expectedChest = model.FindBoneByName("Chest");
            foreach (var root in model.LeftMangaObject.Concat(model.RightMangaObject))
            {
                Go("top", root.transform);
                Go("Chest", root.transform);
            }
            var pose = LiveCharaPoseBinding.Bind(model);
            Assert.That(pose.Chest, Is.SameAs(expectedChest));
            Assert.That(pose.Hip, Is.SameAs(model.NativeLiveHip));
            Assert.That(pose.Head, Is.SameAs(model.HeadBone.transform));
            Assert.That(pose.Find("top"), Is.Null);
            Assert.That(pose.MicStandLocator.parent, Is.SameAs(model.Position));
            var helper = pose.MicStandLocator;
            pose.Dispose();
            Assert.That(helper == null, Is.True);
            Assert.That(expectedChest != null && model.LeftMangaObject.All(root => root != null), Is.True);
        }

        [Test]
        public void EveryOutfitOwnsFaceEarAndOverrideRuntimeStateAndDisposalDoesNotAffectSibling()
        {
            var first = Load(0); var second = Load(1);
            var a = first.Container.FaceDrivenKeyTarget; var b = second.Container.FaceDrivenKeyTarget;
            Assert.That(a, Is.Not.SameAs(b)); Assert.That(a._earTarget, Is.Not.SameAs(b._earTarget));
            var aTrs = a._earTarget[0]._faceGroupInfo[0]._trsArray[0]; var bTrs = b._earTarget[0]._faceGroupInfo[0]._trsArray[0];
            Assert.That(aTrs, Is.Not.SameAs(bTrs)); Assert.That(aTrs.springRestPoseNode, Is.Not.SameAs(bTrs.springRestPoseNode));
            Assert.That(aTrs.springRestPoseNode, Is.Not.Null); Assert.That(aTrs.transform, Is.Not.SameAs(bTrs.transform));
            Assert.That(earSource._targetFaces[0]._faceGroupInfo[0]._trsArray[0].transform, Is.Null);
            Assert.That(earSource._targetFaces[0]._faceGroupInfo[0]._trsArray[0].springRestPoseNode, Is.Null);
            first.Container.SetFaceOverrideData(false);
            Assert.That(second.Container.FaceOverrideData.Enable, Is.True); Assert.That(overrideSource.Enable, Is.True);
            var node = aTrs.springRestPoseNode;
            first.Container.UpdateNativeLiveScale(1.25f);
            Assert.That(aTrs.springRestPoseNode, Is.SameAs(node));
            second.Container.PrepareNativeTear(0, 0, false);
            var secondMaterial = second.Container.TearControllers[0].NativeRuntime.CurrentMaterial;
            var disposedTear = first.Container.TearControllers[0];
            first.Dispose();
            Assert.That(a == null, Is.True); Assert.That(b != null, Is.True); Assert.That(disposedTear.IsDisposed, Is.True);
            Assert.That(secondMaterial != null, Is.True); Assert.That(second.Materials.IsAlive, Is.True);
            Assert.That(faceSource != null && earSource != null && overrideSource != null, Is.True);
        }

        [Test]
        public void PhysicsBindsActualHipDistinctNativeScalesAndActualEnvironmentComponents()
        {
            var parts = Load(); var character = parts.Container;
            float bodyScale = character.BodyScale;
            Assert.That(bodyScale, Is.EqualTo(158f * .01f / 2f));
            foreach (var cloth in character.cySpringDataContainers)
            {
                Assert.That(Field<Transform>(cloth.NativeSpring, "_hip"), Is.SameAs(character.NativeLiveHip));
                Assert.That(Field<float>(cloth.NativeSpring, "_totalScale"), Is.EqualTo(bodyScale));
                float correction = cloth.NativeSpring.Part == CharacterSpringWindPart.Head && !cloth.NativeSpring.IsAdditive ? bodyScale : 1f;
                Assert.That(Field<float>(cloth.NativeSpring, "_legacyScale"), Is.EqualTo(correction));
                Assert.That(cloth.DynamicBones, Is.Empty);
            }
            var bust = character.cySpringDataContainers.Single(cloth => cloth.NativeSpring.IsAdditive);
            Assert.That(Field<float>(bust, "_collisionLegacyScale"), Is.EqualTo(1));
            character.UpdateNativeLiveScale(1.5f);
            Assert.That(character.NativeModelScale, Is.EqualTo(1.5f));
            Assert.That(character.NativeLiveModelScale, Is.EqualTo(character.NativeModelScale));
            foreach (var cloth in character.cySpringDataContainers)
                Assert.That(Field<float>(cloth.NativeSpring, "_totalScale"), Is.EqualTo(bodyScale * 1.5f));
            Assert.That(character.NativeLiveTotalScale, Is.Not.EqualTo(character.Position.lossyScale.y));
            Assert.Throws<ArgumentOutOfRangeException>(() => character.UpdateNativeLiveScale(float.NaN));
            var env = Go("Actual stage collision").AddComponent<Gallop.CySpringEnvCollisionComponent>(); env.TargetParts = CharacterSpringWindPart.Head; env.Radius = .125f;
            character.ApplyNativeLiveEnvironmentCollisions(new Gallop.CySpringCollisionComponent[] { env, null, env });
            foreach (var cloth in character.cySpringDataContainers)
                Assert.That(Field<Gallop.CySpringCollisionComponent[]>(cloth, "_environment"), Is.EqualTo(new Gallop.CySpringCollisionComponent[] { env }));
            Assert.That(env.Radius, Is.EqualTo(.125f));
            character.ApplyNativeLiveEnvironmentCollisions(null);
            foreach (var cloth in character.cySpringDataContainers) Assert.That(Field<Gallop.CySpringCollisionComponent[]>(cloth, "_environment"), Is.Empty);
            var owner = new CharacterSpringOwner(character); springOwners.Add(owner);
            Assert.Throws<InvalidOperationException>(() => character.LoadPhysics(), "Rest nodes may not be replaced under a live CharacterSpringOwner.");
        }

        [Test]
        public void NativeTearClockUsesAuthoredClipLengthAndPreservesBlockAndBorrowedLifetime()
        {
            var parts = Load(); var character = parts.Container; var tear = character.TearControllers[0];
            tear.SetWegiht(.75f); tear.SetSpeed(2f);
            // Native first accepted update starts at normalized0; then the next accepted
            // sample uses prior requested speed. Do not retain the old eager-clock assumption.
            character.AdvanceNativeLiveTears(0f);
            var renderer = tear.NativeRuntime.CurrentObject.GetComponentInChildren<SkinnedMeshRenderer>(true);
            var block = new MaterialPropertyBlock(); block.SetFloat("_UnrelatedFixture", 17); renderer.SetPropertyBlock(block);
            character.AdvanceNativeLiveTears(.125f);
            Assert.That(tear.NativeElapsedTime, Is.EqualTo(.25).Within(1e-8));
            renderer.GetPropertyBlock(block);
            Assert.That(block.GetVector("_TexScrollParam"), Is.EqualTo(new Vector4(.75f, -.25f, 0f, .75f)), "Native texture frame=trunc(.25*30)=7 and scroll.z=0, not copied prefab.z.");
            Assert.That(block.GetFloat("_UnrelatedFixture"), Is.EqualTo(17));
            character.SampleNativeLiveTears(); character.SampleNativeLiveTears();
            Assert.That(tear.NativeElapsedTime, Is.EqualTo(.25).Within(1e-8));
            tear.SeekNative(.5); Assert.That(tear.NativeElapsedTime, Is.EqualTo(.5));
            var borrowed = tear.CurrentMaterial; var controller = tear.TearObject_1.GetComponent<Animator>().runtimeAnimatorController;
            tear.Dispose(); tear.Dispose();
            Assert.That(controller == null, Is.True); Assert.That(borrowed != null, Is.True); Assert.That(parts.Materials.IsAlive, Is.True);
            Assert.That(tear.TearObject_1.GetComponent<Animator>().runtimeAnimatorController, Is.SameAs(tearAnimatorController));
            Assert.DoesNotThrow(() => tear.SampleNative());
        }

        [Test]
        public void NativeTearBorrowRejectsUnpreparedMaterialAndStopsWhenOwnerEnds()
        {
            var parts = Load(); var character = parts.Container;
            var first = Object.Instantiate(tearPrefab, character.HeadBone.transform, false);
            var second = Object.Instantiate(tearPrefab, character.HeadBone.transform, false);
            first.SetActive(false); second.SetActive(false);
            Assert.Throws<InvalidOperationException>(() => TearController.CreateNativeBorrowed(character.HeadBone.transform, first, second, 0, 0,
                renderer => character.GetNativeLiveMaterial(renderer), () => true));
            Assert.That(first.GetComponent<Animator>().runtimeAnimatorController, Is.SameAs(tearAnimatorController));
            parts.PrepareRendererRoot(first.transform, LiveModelResourceRole.Head);
            parts.PrepareRendererRoot(second.transform, LiveModelResourceRole.Head);
            bool alive = true;
            using (var tear = TearController.CreateNativeBorrowed(character.HeadBone.transform, first, second, 0, 0,
                renderer => character.GetNativeLiveMaterial(renderer), () => alive))
            {
                var borrowed = tear.TearMaterial_0;
                alive = false;
                tear.AdvanceNative(.1f);
                Assert.That(tear.IsDisposed, Is.True); Assert.That(borrowed != null, Is.True);
                Assert.That(first.GetComponent<Animator>().runtimeAnimatorController, Is.SameAs(tearAnimatorController));
            }
            Assert.That(parts.Materials.IsAlive, Is.True);
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void NativeTearAdmissionRequiresBothAuthoredStaticMeshes(int count)
        {
            var table = headPrefab.GetComponent<AssetHolder>()._assetTable.list;
            if (count < 2) table.RemoveAll(pair => pair.Key == "tearmesh_r");
            if (count < 1) table.RemoveAll(pair => pair.Key == "tearmesh_l");
            var parts = Load();
            Assert.That(parts.Container.NativeTearSurface != null, Is.EqualTo(count == 2));
            Assert.That(parts.Container.TearControllers.Count, Is.EqualTo(count == 2 ? 4 : 0));
            Assert.That(parts.Container.NativeIsEyeBlinking, Is.Not.Null, "Blink owner is independent of static tear admission.");
        }

        private Dictionary<Object, string> BorrowedFacialSnapshot()
        {
            // EditorJsonUtility writes serialized Unity fields, not recursive Vector3.normalized
            // properties. Keep exact source Transform/holder/target/material JSON across rollback.
            var objects = originals.Values.SelectMany(values => values).Concat(new Object[] { faceSource, earSource, overrideSource }).ToList();
            foreach (var prefab in originals.Values.SelectMany(values => values).OfType<GameObject>().Distinct())
            {
                objects.AddRange(prefab.GetComponentsInChildren<Transform>(true));
                objects.AddRange(prefab.GetComponentsInChildren<AssetHolder>(true));
                objects.AddRange(prefab.GetComponentsInChildren<Renderer>(true));
                objects.AddRange(prefab.GetComponentsInChildren<Renderer>(true).SelectMany(renderer => renderer.sharedMaterials));
            }
            return objects.Where(value => value != null).Distinct().ToDictionary(value => value, value => UnityEditor.EditorJsonUtility.ToJson(value));
        }
        private static void AssertBorrowedFacialSnapshot(Dictionary<Object, string> snapshot)
        {
            foreach (var pair in snapshot)
            {
                Assert.That(pair.Key != null, Is.True, "Borrowed object was destroyed.");
                Assert.That(UnityEditor.EditorJsonUtility.ToJson(pair.Key), Is.EqualTo(pair.Value), pair.Key.name);
            }
        }

        [TestCase(false)] [TestCase(true)]
        public void NativeFacialCacheIncludesInactiveModelHelpersAndExactMergedPaths(bool separateHairAndTail)
        {
            if (separateHairAndTail) UseSeparateHairAndTail();
            var eye = Go("Eye_base_info_R", headPrefab.transform); eye.SetActive(false);
            Go("EyeInfoChild", eye.transform);
            var branchA = Go("HelperBranchA", headPrefab.transform); branchA.SetActive(false);
            var branchB = Go("HelperBranchB", headPrefab.transform);
            Go("SameHelper", branchA.transform); Go("SameHelper", branchB.transform);
            Go("BodyHelper", bodyPrefab.transform).SetActive(false);
            var earPart = separateHairAndTail ? (GameObject)originals[actor.Models[0].AssetKey(LiveModelResourceRole.Hair)].Single() : headPrefab;
            var earHelper = Go("EarHelper", earPart.transform);
            earHelper.SetActive(false);
            const string headPath = "Position/Hip/Chest/Head";
            faceSource._eyeTarget[0]._faceGroupInfo = Groups("Eye_base_info_R", "Eye_base_info_R/EyeInfoChild");
            faceSource._eyebrowTarget[0]._faceGroupInfo = Groups("HelperBranchA/SameHelper", "HelperBranchB/SameHelper");
            faceSource._mouthTarget[0]._faceGroupInfo = Groups(headPath, "BodyHelper");
            earSource._targetFaces[0]._faceGroupInfo = Groups("EarHelper", headPath + "/Ear_L");
            if (separateHairAndTail)
            {
                headPrefab.GetComponent<AssetHolder>()._assetTable.list.RemoveAll(pair => pair.Key == "ear_target");
                Entry(earHelper.transform.parent.GetComponent<AssetHolder>(), "ear_target", earSource);
            }
            Entry(headPrefab.GetComponent<AssetHolder>(), "eye_helper", eye);
            Entry(headPrefab.GetComponent<AssetHolder>(), "eye_helper_transform", eye.transform);
            // These late-owned effect/control nodes must never replace an authored model target.
            foreach (var source in mangaSources.Concat(new[] { tearPrefab, (GameObject)originals[LocatorKey][0] }))
                Go("Eye_base_info_R", source.transform);
            var foreign = Go("Eye_base_info_R", actorRoot.transform);
            var borrowed = BorrowedFacialSnapshot();
            var expected = new Dictionary<string, Transform>(); Transform duplicateHead = null;
            var first = Load(beforeInitialize: value =>
            {
                expected.Add("Eye_base_info_R", value.Head.transform.Find("Eye_base_info_R"));
                expected.Add("Eye_base_info_R/EyeInfoChild", value.Head.transform.Find("Eye_base_info_R/EyeInfoChild"));
                expected.Add("HelperBranchA/SameHelper", value.Head.transform.Find("HelperBranchA/SameHelper"));
                expected.Add("HelperBranchB/SameHelper", value.Head.transform.Find("HelperBranchB/SameHelper"));
                expected.Add("BodyHelper", value.Body.transform.Find("BodyHelper"));
                expected.Add("EarHelper", (separateHairAndTail ? value.Hair : value.Head).transform.Find("EarHelper"));
                expected.Add(headPath, value.Body.transform.Find(headPath));
                expected.Add(headPath + "/Ear_L", value.Head.transform.Find(headPath + "/Ear_L"));
                duplicateHead = value.Head.transform.Find(headPath);
            });
            var character = first.Container;
            foreach (var pair in expected)
            {
                Assert.That(character.FaceDrivenKeyTarget.Objs[pair.Key], Is.SameAs(pair.Value), pair.Key);
                Assert.That(pair.Value.IsChildOf(character.transform), Is.True);
            }
            Assert.That(duplicateHead == null, Is.True);
            Assert.That(expected[headPath], Is.SameAs(character.HeadBone.transform));
            Assert.That(expected[headPath + "/Ear_L"].parent, Is.SameAs(character.HeadBone.transform));
            Assert.That(expected["Eye_base_info_R"].parent, Is.SameAs(character.transform));
            Assert.That(expected["Eye_base_info_R/EyeInfoChild"].parent, Is.SameAs(expected["Eye_base_info_R"]));
            Assert.That(expected["Eye_base_info_R"].gameObject.activeSelf, Is.False);
            Assert.That(character.FindBoneByName("Eye_base_info_R"), Is.SameAs(expected["Eye_base_info_R"]));
            Assert.That(character.FindBoneByName("SameHelper"), Is.Null, "Two exact paths do not make the short name unique.");
            var holder = first.Head.GetComponent<AssetHolder>();
            Assert.That(holder._assetTable["eye_helper"], Is.SameAs(expected["Eye_base_info_R"].gameObject));
            Assert.That(holder._assetTable["eye_helper_transform"], Is.SameAs(expected["Eye_base_info_R"]));
            Assert.That(character.LeftMangaObject.Count, Is.EqualTo(4)); Assert.That(character.TearControllers.Count, Is.EqualTo(4));
            character.PrepareNativeTear(0, 0, false);
            Assert.That(character.FindBoneByName("Eye_base_info_R"), Is.SameAs(expected["Eye_base_info_R"]));
            Assert.That(character.FaceDrivenKeyTarget._eyeTarget[0]._faceGroupInfo[0]._trsArray[0].transform, Is.SameAs(expected["Eye_base_info_R"]));
            var second = Load(separateHairAndTail ? 0 : 1);
            Assert.That(second.Container.FindBoneByName("Eye_base_info_R"), Is.Not.SameAs(expected["Eye_base_info_R"]));
            AssertBorrowedFacialSnapshot(borrowed);
            first.Dispose();
            Assert.That(expected.Values.All(node => node == null), Is.True);
            Assert.That(second.Container.FindBoneByName("Eye_base_info_R") != null, Is.True);
            second.Dispose(); Assert.That(foreign != null, Is.True);
            AssertBorrowedFacialSnapshot(borrowed);
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)]
        public void NativeFacialCacheRejectsAmbiguousOrForeignTargetsAndRollsBack(int invalidTarget)
        {
            string path = "UnownedHelper";
            if (invalidTarget == 0)
            {
                Go(path, Go("BranchA", headPrefab.transform).transform);
                Go(path, Go("BranchB", headPrefab.transform).transform);
            }
            else if (invalidTarget == 1)
            {
                var branch = Go("HelperBranch", headPrefab.transform);
                Go(path, branch.transform); Go(path, branch.transform);
                path = "HelperBranch/" + path;
            }
            else if (invalidTarget == 2) Go(path, actorRoot.transform);
            else
            {
                foreach (var source in mangaSources) Go(path, source.transform);
            }
            faceSource._eyeTarget[0]._faceGroupInfo = Groups(path, "Eye_L");
            var borrowed = BorrowedFacialSnapshot();
            LiveLoadedModelParts failed = null; Object[] init = null; Material[] materials = null;
            GameObject root = null;
            // Capture the owner before the real finalizer; disposal clears its cache/resources.
            var error = Assert.Throws<InvalidOperationException>(() => Load(beforeInitialize: value =>
            {
                failed = value; root = value.Container.gameObject;
                materials = value.Materials.Materials.ToArray();
            }));
            Assert.That(error.Message, Is.EqualTo("Native facial target is missing or ambiguous in the surviving model: " + path));
            Assert.That(failed.IsDisposed, Is.True); Assert.That(failed.Materials.IsAlive, Is.False);
            Assert.That(root == null && materials.All(material => material == null), Is.True);
            init = Field<List<Object>>(failed.Container, "_nativeInitObjects").ToArray();
            Assert.That(init, Is.Empty);
            Assert.That(Field<Dictionary<string, Transform>>(failed.Container, "_boneByNameCache"), Is.Null);
            Assert.That(Field<Dictionary<string, Transform>>(failed.Container, "_nativeFacialPathCache"), Is.Null);
            AssertBorrowedFacialSnapshot(borrowed);
        }

        [Test]
        public void NativeFacialCacheDoesNotAdoptLatePropsOrFollowNodesIntoSiblingModels()
        {
            Go("Eye_base_info_R", headPrefab.transform).SetActive(false);
            faceSource._eyeTarget[0]._faceGroupInfo = Groups("Eye_base_info_R", "Eye_L");
            var first = Load(0); var second = Load(1); var character = first.Container;
            var retained = character.FindBoneByName("Eye_base_info_R");
            var prop = Go("Foreign prop", character.transform); prop.AddComponent<LiveProp>();
            Go("Eye_base_info_R", prop.transform); Go("LateOnly", prop.transform);
            Go("Eye_base_info_R", character.HeadBone.transform);
            Assert.That(character.FindBoneByName("Eye_base_info_R"), Is.SameAs(retained));
            Assert.That(character.FindBoneByName("LateOnly"), Is.Null);
            retained.SetParent(second.Container.transform, false);
            Assert.That(character.FindBoneByName("Eye_base_info_R"), Is.Null, "A moved cached identity must not fall back to a late lookalike.");
            Assert.That(second.Container.FindBoneByName("Eye_base_info_R"), Is.Not.SameAs(retained));
            retained.SetParent(character.transform, false);
            Assert.That(character.FindBoneByName("Eye_base_info_R"), Is.SameAs(retained));
            Assert.That(character.FaceDrivenKeyTarget.Objs["Eye_base_info_R"], Is.SameAs(retained));
        }

        [Test]
        public void MissingPreflightedFacialAssetFailsInsteadOfGlobalLookupAndRollsBackModel()
        {
            originals[LocatorKey] = Array.Empty<Object>();
            int before = actorRoot.transform.childCount;
            Assert.Throws<InvalidOperationException>(() => Load());
            Assert.That(actorRoot.transform.childCount, Is.EqualTo(before));
            Assert.That(mangaPrefab.activeSelf && tearPrefab.activeSelf, Is.True);
            Assert.That(earSource._targetFaces[0]._faceGroupInfo[0]._trsArray[0].transform, Is.Null);
        }
    }
}
