using CriWareFormats;
using Gallop;
using Gallop.Live;
using NAudio.Wave;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using UmaMusumeAudio;
using UnityEngine;
using UnityEngine.SceneManagement;
using ViewerVrm;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

public class UmaViewerBuilder : MonoBehaviour
{
    public static UmaViewerBuilder Instance;
    // Verbose logging for the live stage props/lighting port. Set false to quiet.
    public static bool VerboseStageLog = true;
    static UmaViewerMain Main => UmaViewerMain.Instance;
    static UmaViewerUI UI => UmaViewerUI.Instance;
    static UISettingsModel ModelSettings => UmaViewerUI.Instance.ModelSettings;

    public List<Shader> ShaderList = new List<Shader>();
    public Material TransMaterialCharas;
    public UmaContainerCharacter CurrentUMAContainer;
    public UmaContainer CurrentOtherContainer;
    // The bundle behind CurrentOtherContainer, so unloading can release it instead of
    // leaving it in UmaAssetManager.LoadedBundles after the object is destroyed.
    public UmaDatabaseEntry CurrentOtherEntry { get; private set; }
    // The environment prefab loaded from the Scenes tab, null while a prop is displayed.
    public UmaDatabaseEntry LoadedScene { get; private set; }

    public UmaHeadData CurrentHead;

    public List<AudioSource> CurrentAudioSources = new List<AudioSource>();
    public List<UmaLyricsData> CurrentLyrics = new List<UmaLyricsData>();
    public IReadOnlyList<LiveCharacterLoad> CurrentLiveRoster { get; private set; } = Array.Empty<LiveCharacterLoad>();

    // Used for keeping track for exports
    public List<UmaDatabaseEntry> CurrentLiveSoundAWB = new List<UmaDatabaseEntry>();
    public int CurrentLiveSoundAWBIndex = -1;

    public AnimatorOverrideController OverrideController;
    public AnimatorOverrideController FaceOverrideController;
    public AnimatorOverrideController CameraOverrideController;
    public Animator AnimationCameraAnimator;
    public Camera AnimationCamera;

    public GameObject LiveControllerPrefab;
    private CancellationTokenSource _vrmLoadCts;

    private sealed class PendingVrmLease : MonoBehaviour
    {
        public VrmAvatar[] Avatars;
        public VrmAvatar Take(int index)
        {
            if (Avatars == null || index < 0 || index >= Avatars.Length) return null;
            var avatar = Avatars[index];
            Avatars[index] = null;
            return avatar;
        }
        public void DisposeRemaining()
        {
            if (Avatars == null) return;
            for (int i = 0; i < Avatars.Length; i++)
            {
                if (Avatars[i] != null) { Avatars[i].Dispose(); Avatars[i] = null; }
            }
            Avatars = null;
        }
        private void OnDestroy() => DisposeRemaining();
    }

    private void Awake()
    {
        Instance = this;
    }

    private void CancelPendingVrmLoad()
    {
        if (_vrmLoadCts == null) return;
        try { _vrmLoadCts.Cancel(); }
        finally { _vrmLoadCts.Dispose(); _vrmLoadCts = null; }
    }

    private void OnDestroy()
    {
        CancelPendingVrmLoad();
    }

    static string BodyPrefab(int id, string costumeId, DataRow data, bool mini = false, bool mob = false)
    {
        string root = mini ? UmaDatabaseController.MiniBodyPath : UmaDatabaseController.BodyPath;
        string prefix = mini ? "mbdy" : "bdy";
        if (costumeId.Length < 4) return $"{root}{prefix}{id}_{costumeId}/pfb_{prefix}{id}_{costumeId}";
        string folder = costumeId.Remove(costumeId.LastIndexOf('_'));
        string shape = mini ? "0" : mob ? "1_0_" + data["chara_bust_size"] : $"{data["height"]}_{data["shape"]}_{data["bust"]}";
        return $"{root}{prefix}{folder}/pfb_{prefix}{costumeId}_{shape}";
    }

    // LoadNormalUma and LoadMobUma read these textures independently of prefab prerequisites.
    static IEnumerable<UmaDatabaseEntry> GenericBodyTextures(UmaViewerMain main, string costume, string folder,
        string skin, string bust, string socks)
    {
        string prefix = "tex_bdy" + folder;
        string[] patterns = costume.Split('_')[0] switch
        {
            "0001" => new[] { $"{prefix}_00_{skin}_{bust}_0{socks}", $"{prefix}_00_0_{bust}",
                prefix + "_zekken", prefix + "_00_waku", prefix + "_num" },
            "0003" => new[] { $"{prefix}_00_{skin}_{bust}", $"{prefix}_00_0_{bust}" },
            "0006" => new[] { $"tex_bdy{costume}_{skin}_{bust}_00", $"tex_bdy{costume}_0_{bust}_00_" },
            _ => new[] { $"tex_bdy{costume}_{skin}_{bust}", $"tex_bdy{costume}_0_{bust}" }
        };
        string path = UmaDatabaseController.BodyPath + "bdy" + folder + "/textures/";
        return main.AbChara.Where(entry => entry.Name.StartsWith(path, StringComparison.Ordinal)
            && Array.Exists(patterns, entry.Name.Contains));
    }

    static IEnumerable<UmaDatabaseEntry> MobHeadTextures(UmaViewerMain main, string face, string hair, string skin)
    {
        string path = UmaDatabaseController.HeadPath + "chr0001_00/textures/";
        string faceName = "tex_chr0001_00_face" + face.PadLeft(3, '0') + "_";
        string common = faceName + "0", selected = faceName + skin, hairName = "tex_chr0001_00_hair" + hair.PadLeft(3, '0');
        return main.AbChara.Where(entry => entry.Name.StartsWith(path, StringComparison.Ordinal)
            && (entry.Name.Contains(common) || entry.Name.Contains(selected) || entry.Name.Contains(hairName)));
    }

    internal static List<UmaDatabaseEntry> PreviewAssets(UmaViewerMain main, CharaEntry chara, DataRow data,
        string costumeId, bool mini, string headCostumeId, UmaHeadData locked, bool tPose, bool disableTail = false)
    {
        // Only selected roots are mandatory. PreLoadAndRun expands their manifest prerequisites.
        var assets = main.AbList;
        var entries = new List<UmaDatabaseEntry>();
        void Add(string key)
        {
            if (assets.TryGetValue(key, out var entry)) entries.Add(entry);
        }
        int id = chara.Id;
        bool mob = chara.IsMob || locked?.chara.IsMob == true;
        string body = BodyPrefab(id, costumeId, data, mini, mob);
        entries.Add(assets[body]);
        if (!mini)
        {
            string bodyId = costumeId.Length < 4 ? $"{id}_{costumeId}" : costumeId.Remove(costumeId.LastIndexOf('_'));
            string stem = "bdy" + bodyId;
            string folder = UmaDatabaseController.BodyPath + stem + "/";
            string textures = folder + "textures/";
            if (costumeId.Length < 4 && !mob) entries.AddRange(main.AbChara.Where(a => a.Name.StartsWith(textures, StringComparison.Ordinal)));
            if (costumeId.Length >= 4)
            {
                entries.AddRange(GenericBodyTextures(main, costumeId, bodyId, data[mob ? "chara_skin_color" : "skin"].ToString(),
                    data[mob ? "chara_bust_size" : "bust"].ToString(), data["socks"].ToString()));
                entries.AddRange(main.AbChara.Where(a => a.Name.StartsWith(textures, StringComparison.Ordinal) && a.Name.EndsWith("area", StringComparison.Ordinal)));
            }
            string cloth = folder + "clothes/pfb_" + stem;
            if (assets.ContainsKey(cloth + "_cloth00"))
            {
                Add(cloth + "_cloth00");
                Add(cloth + "_bust" + (costumeId.Length < 4 ? "" : data[mob ? "chara_bust_size" : "bust"].ToString()) + "_cloth00");
                if (SkirtAssetResolver.TryResolve(assets, body, cloth + "_cloth00", out var skirtEntry))
                    entries.Add(skirtEntry);
            }
            entries.Add(assets["3d/animator/drivenkeylocator"]);
            // UmaContainerCharacter.LoadFaceMorph opens these independently of the head bundle.
            for (int i = 0; i < 4; i++) Add($"3d/effect/charaemotion/pfb_eff_chr_emo_eye_{i:D3}");
            for (int i = 0; i < 2; i++) Add($"3d/chara/common/tear/tear{i:D3}/pfb_chr_tear{i:D3}");
            Add("3d/chara/common/textures/tex_chr_tear00");
        }

        if (mob)
        {
            string root = UmaDatabaseController.HeadPath + "chr0001_00/pfb_chr0001_00_";
            entries.Add(assets[root + "face" + data["chara_face_model"].ToString().PadLeft(3, '0')]);
            string hair = data["chara_hair_model"].ToString().PadLeft(3, '0');
            entries.Add(assets[root + "hair" + hair]);
            entries.AddRange(MobHeadTextures(main, data["chara_face_model"].ToString(), hair, data["chara_skin_color"].ToString()));
            Add(UmaDatabaseController.HeadPath + $"chr0001_00/clothes/pfb_chr0001_00_hair{hair}_cloth00");
            if (!tPose) Add("3d/motion/event/body/type00/anm_eve_type00_homestand" + data["default_personality"].ToString().PadLeft(2, '0') + "_loop");
        }
        else
        {
            int headId = locked?.id ?? id;
            string head = locked?.costumeId ?? (mini || string.IsNullOrEmpty(headCostumeId) ? costumeId : headCostumeId);
            string root = mini ? "3d/chara/mini/head/" : UmaDatabaseController.HeadPath;
            string stem = (mini ? "mchr" : "chr") + headId + "_";
            string suffix = mini ? "_hair" : "";
            if (!assets.ContainsKey($"{root}{stem}{head}/pfb_{stem}{head}{suffix}")) head = "00";
            string folder = root + stem + head + "/";
            entries.Add(assets[folder + "pfb_" + stem + head + suffix]);
            entries.AddRange(main.AbChara.Where(a => a.Name.StartsWith(folder + "textures/", StringComparison.Ordinal)));
            if (mini) entries.Add(assets["3d/chara/mini/head/mchr0001_00/pfb_mchr0001_00_face0"]);
            else Add(folder + "clothes/pfb_" + stem + head + "_cloth00");
            if (mini) Add($"3d/motion/mini/event/body/chara/chr{id}_00/anm_min_eve_chr{id}_00_idle01_loop");
            else if (!tPose) Add($"3d/motion/event/body/chara/chr{id}_00/anm_eve_chr{id}_00_idle01_loop");
        }

        int tailId = mob ? 1 : disableTail ? -1 : locked?.tailId ?? Convert.ToInt32(data["tail_model_id"]);
        if (tailId > 0 && mini) Add($"3d/chara/mini/tail/mtail{tailId:D4}_00/pfb_mtail{tailId:D4}_00");
        else if (tailId > 0)
        {
            string special = $"tail{id}_{costumeId}";
            bool exclusive = !mob && assets.ContainsKey($"3d/chara/tail/{special}/pfb_{special}");
            string stem = exclusive ? special : $"tail{tailId:D4}_00";
            string folder = $"3d/chara/tail/{stem}/";
            if (assets.TryGetValue(folder + "pfb_" + stem, out var tail))
            {
                entries.Add(tail);
                Add(folder + $"clothes/pfb_{stem}_cloth00");
                string prefix = folder + $"textures/tex_{stem}_";
                string selected = exclusive ? folder + "textures/" : prefix + (mob ? "0001" : (locked?.id ?? id).ToString());
                string common = prefix + "0000";
                entries.AddRange(main.AbChara.Where(a => a.Name.StartsWith(selected, StringComparison.Ordinal) || a.Name.StartsWith(common, StringComparison.Ordinal)));
            }
        }
        return entries;
    }

    public IEnumerator LoadUma(CharaEntry chara, string costumeId, bool mini, string haedCostumeId = "", bool disableTail = false, bool loadMotion = true)
    {
        int id = chara.Id;
        var umaContainer = new GameObject($"Chara_{id}_{costumeId}").AddComponent<UmaContainerCharacter>();
        CurrentUMAContainer = umaContainer;

        if (mini)
        {
            umaContainer.CharaData = UmaDatabaseController.ReadCharaData(chara);
            LoadMiniUma(umaContainer, chara, costumeId);
        }
        else if (chara.IsMob)
        {
            umaContainer.CharaData = UmaDatabaseController.ReadCharaData(chara);
            LoadMobUma(umaContainer, chara, costumeId, loadMotion: loadMotion);
        }
        else if (ModelSettings.IsHeadFix && CurrentHead != null && CurrentHead.chara.IsMob)
        {
            umaContainer.CharaData = UmaDatabaseController.ReadCharaData(CurrentHead.chara);
            LoadMobUma(umaContainer, CurrentHead.chara, costumeId, chara.Id, loadMotion);
        }
        else
        {
            umaContainer.CharaData = UmaDatabaseController.ReadCharaData(chara);
            LoadNormalUma(umaContainer, chara, costumeId, loadMotion, haedCostumeId, disableTail);
        }

        yield break;
    }

    public void LoadLiveUma(List<LiveCharacterSelect> characters)
    {
        LoadLiveUma(characters.Select((member, index) => LiveCharacterLoad.FromSelection(index, member, false)).ToArray());
    }

    private void LoadLiveUma(IReadOnlyList<LiveCharacterLoad> characters)
    {
        var nativeShaders = new LiveNativeShaderLibrary(ShaderList);
        for (int i = 0; i < characters.Count; i++)
        {
            if (characters[i].ActorPlan != null)
            {
                var director = Gallop.Live.Director.instance;
                var loaded = new List<LiveLoadedModelParts>();
                try
                {
                    foreach (var model in characters[i].ActorPlan.Models)
                        loaded.Add(LiveNativeModelLoader.Load(model, characters[i].CharaEntry, director.charaObjs[i], Main.AbList,
                            (container, entry, role, instance) => container.RegisterNativeLiveAsset(entry, role, instance),
                            parts => parts.Container.InitializeNativeLiveParts(parts), sharedShaders: nativeShaders));
                    var owner = director.charaObjs[i].gameObject.AddComponent<LiveActiveOutfitOwner>();
                    director.RegisterNativeActor(i, characters[i].ActorPlan, loaded, owner);
                }
                catch
                {
                    foreach (var parts in loaded) parts.Dispose();
                    throw;
                }
                continue;
            }
            if (characters[i].CharaEntry.Name != "")
            {
                var umaContainer = new GameObject($"Chara_{characters[i].CharaEntry.Id}_{characters[i].CostumeId}").AddComponent<UmaContainerCharacter>();
                umaContainer.IsLive = true;
                umaContainer.CharaData = characters[i].CharaData ?? UmaDatabaseController.ReadCharaData(characters[i].CharaEntry);
                var charObjs = Gallop.Live.Director.instance.charaObjs;
                umaContainer.transform.parent = charObjs[i];
                umaContainer.transform.localPosition = new Vector3();

                if (characters[i].CharaEntry.IsMob)
                {
                    LoadMobUma(umaContainer, characters[i].CharaEntry, characters[i].CostumeId);
                }
                else
                {
                    var model = characters[i].ExpansionModel;
                    LoadNormalUma(umaContainer, characters[i].CharaEntry, characters[i].CostumeId, false,
                        characters[i].HeadCostumeId, model != null && !model.HasTail,
                        characters[i].BodyTextures?.AssetKeys, characters[i].RequireExactModel, characters[i].BodyTextures);
                }

                Gallop.Live.Director.instance.CharaContainerScript.Add(umaContainer);
            }
        }
    }

    private void LoadNormalUma(UmaContainerCharacter umaContainer, CharaEntry chara, string costumeId, bool loadMotion = false,
        string haedCostumeId = "", bool disableTail = false, IReadOnlyList<string> bodyTextureKeys = null, bool requireExactModel = false,
        LiveBodyTexturePlan bodyTexturePlan = null)
    {
        int id = chara.Id;
        umaContainer.CharaEntry = chara;
        DataRow charaData = umaContainer.CharaData;
        umaContainer.ExactLiveBodyTextures = bodyTexturePlan;
        bool genericCostume = umaContainer.IsGeneric = costumeId.Length >= 4;
        string skin, height, socks, bust, sex, costumeIdShort = "";
        skin = charaData["skin"].ToString();
        height = charaData["height"].ToString();
        socks = charaData["socks"].ToString();
        bust = charaData["bust"].ToString();
        sex = charaData["sex"].ToString();

        UmaDatabaseEntry asset = null;

        //Tweak
        umaContainer.EnableSwitchWet = UISettingsVariants.Instance != null && UISettingsVariants.Instance.EnableSwitchWet;
        umaContainer.SwitchWetTextures = new UmaContainerCharacter.TextureList();
        umaContainer.ClearSwitchWetCache();

        umaContainer.VarCostumeIdLong = costumeId;
        if (genericCostume)
        {
            costumeIdShort = costumeId.Remove(costumeId.LastIndexOf('_'));
            umaContainer.VarCostumeIdShort = costumeIdShort;
            umaContainer.VarBust = bust;
            umaContainer.VarSkin = skin;
            umaContainer.VarSocks = socks;
            umaContainer.VarHeight = height;

            // Pattern for generic body type is as follows:
            //
            // (costume id)_(body_type_sub)_(body_setting)_(height)_(shape)_(bust)
            //
            // body_type_sub is used for variants like the summer/winter uniform or the swimsuit/towel
            // body_setting is used for subvariants of each variant like the big belly version of the uniform, and the genders for the tracksuits
            //
            // Some models will naturally be missing due to how this system is designed.
        }
        Main.AbList.TryGetValue(BodyPrefab(id, costumeId, charaData), out asset);

        if (asset == null)
        {
            if (requireExactModel)
                throw new InvalidOperationException("Missing exact live body for " + id + " / " + costumeId + ".");
            Debug.LogError("No body, can't load!");
            UmaViewerUI.Instance?.ShowMessage("No body, can't load!", UIMessageType.Error);
            return;
        }
        else if (genericCostume)
        {
            // Color-dress expansion supplies exact native role paths (diff/shad_c versus
            // shared base/ctrl). Do not load every color then rely on last material assignment.
            if (bodyTextureKeys != null)
            {
                foreach (string key in bodyTextureKeys) umaContainer.LoadTextures(Main.AbList[key]);
            }
            else
            {
                foreach (var asset1 in GenericBodyTextures(Main, costumeId, costumeIdShort, skin, bust, socks))
                {
                    umaContainer.LoadTextures(asset1);
                }
            }
            //Load Body
            umaContainer.LoadBody(asset);

            //Load Physics
            if (Main.AbList.TryGetValue(UmaDatabaseController.BodyPath + $"bdy{costumeIdShort}/clothes/pfb_bdy{costumeIdShort}_cloth00", out _))
            {
                var asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{costumeIdShort}/clothes/pfb_bdy{costumeIdShort}_cloth00"];
                umaContainer.LoadPhysics(asset1);
                asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{costumeIdShort}/clothes/pfb_bdy{costumeIdShort}_bust{bust}_cloth00"];
                umaContainer.LoadPhysics(asset1);
            }
        }
        else
        {

            //Tweak
            foreach (var texEntry in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith(UmaDatabaseController.BodyPath + $"bdy{id}_{costumeId}/textures")))
            {
                umaContainer.LoadTextures(texEntry);
            }

            umaContainer.LoadBody(asset);
            //Load Physics
            var asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{id}_{costumeId}/clothes/pfb_bdy{id}_{costumeId}_cloth00"];
            umaContainer.LoadPhysics(asset1);
            asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{id}_{costumeId}/clothes/pfb_bdy{id}_{costumeId}_bust_cloth00"];
            umaContainer.LoadPhysics(asset1);
        }

        // Record Head Data
        int head_id;
        string head_costumeId;
        // ModelHelpers.GetTailModelIds0x4C019C0: NPC dresses may explicitly omit the tail.
        int tailId = disableTail ? -1 : Convert.ToInt32(charaData["tail_model_id"]);

        if (requireExactModel && ModelSettings.IsHeadFix && CurrentHead != null)
            throw new InvalidOperationException("Head lock would substitute an exact live performer.");
        if (ModelSettings.IsHeadFix && CurrentHead != null)
        {
            head_id = CurrentHead.id;
            head_costumeId = CurrentHead.costumeId;
            tailId = CurrentHead.tailId;
        }
        else
        {
            head_id = id;
            head_costumeId = string.IsNullOrEmpty(haedCostumeId) ? costumeId  : haedCostumeId;

            CurrentHead = new UmaHeadData
            {
                id = id,
                costumeId = head_costumeId,
                tailId = tailId,
                chara = chara
            };
        }

        string head = UmaDatabaseController.HeadPath + $"chr{head_id}_{head_costumeId}/pfb_chr{head_id}_{head_costumeId}";
        asset = null;
        Main.AbList.TryGetValue(head, out asset);

        bool isDefaultHead = false;
        if (requireExactModel && asset == null)
            throw new InvalidOperationException("Missing exact live head asset: " + head);
        //Some costumes don't have custom heads
        if (head_costumeId != "00" && asset == null)
        {
            asset = Main.AbList[UmaDatabaseController.HeadPath + $"chr{head_id}_00/pfb_chr{head_id}_00"];
            isDefaultHead = true;
        }

        if (asset != null)
        {
            //Load Hair Textures

            //Tweak
            string actualHeadCostumeId = isDefaultHead ? "00" : head_costumeId;
            umaContainer.VarHeadCostumeId = actualHeadCostumeId;
            foreach (var asset1 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"{UmaDatabaseController.HeadPath}chr{head_id}_{actualHeadCostumeId}/textures")))

            {
                umaContainer.LoadTextures(asset1);
            }

            //Load Head
            umaContainer.LoadHead(asset);

            //Load Physics
            string headStem = $"chr{head_id}_{actualHeadCostumeId}";
            umaContainer.LoadPhysics(Main.AbList[$"{UmaDatabaseController.HeadPath}{headStem}/clothes/pfb_{headStem}_cloth00"]);
        }

        //修改(载入专用尾巴相关)
        if (tailId > 0)
        {
            string costumePrefixForTail = $"{id}_{costumeId}";
            string exclusiveTailName = $"tail{costumePrefixForTail}";
            string exclusiveTailPath = $"3d/chara/tail/{exclusiveTailName}/";
            string exclusiveTailPfb = $"{exclusiveTailPath}pfb_{exclusiveTailName}";

            if (Main.AbList.TryGetValue(exclusiveTailPfb, out asset))
            {

                //Tweak
                foreach (var texEntry in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"{exclusiveTailPath}textures/")))
                {
                    umaContainer.LoadTextures(texEntry);
                }

                umaContainer.LoadExclusiveTail(asset);

                string clothPath = $"{exclusiveTailPath}clothes/pfb_{exclusiveTailName}_cloth00";
                if (Main.AbList.TryGetValue(clothPath, out var clothAsset))
                {
                    umaContainer.LoadPhysics(clothAsset);
                }
            }
            else
            {
                string tailName = $"tail{tailId.ToString().PadLeft(4, '0')}_00";
                string tailPath = $"3d/chara/tail/{tailName}/";
                string tailPfb = $"{tailPath}pfb_{tailName}";
                asset = null;

                if (Main.AbList.TryGetValue(tailPfb, out asset) && asset != null)
                {
                    foreach (var asset2 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"{tailPath}textures/tex_{tailName}_{head_id}") || a.Name.StartsWith($"{tailPath}textures/tex_{tailName}_0000")))
                    {
                        umaContainer.LoadTextures(asset2);
                    }

                    umaContainer.LoadTail(asset);

                    string clothPath = $"{tailPath}clothes/pfb_{tailName}_cloth00";
                    if (Main.AbList.TryGetValue(clothPath, out var clothAsset))
                    {
                        umaContainer.LoadPhysics(clothAsset);
                    }
                }
                else
                {
                    Debug.Log("no tail");
                }
            }
        }



        umaContainer.LoadPhysics();
        umaContainer.SetDynamicBoneEnable(ModelSettings.DynamicBoneEnable);
        umaContainer.LoadFaceMorph(id, costumeId);
        umaContainer.TearControllers.ForEach(a => a.SetDir(a.CurrentDir));
        umaContainer.HeadBone = (GameObject)umaContainer.Body.GetComponent<AssetHolder>()._assetTable["head"];
        umaContainer.EyeHeight = umaContainer.Head.GetComponent<AssetHolder>()._assetTableValue["head_center_offset_y"];
        umaContainer.MergeModel();
        umaContainer.SetHeight(-1);
        umaContainer.Initialize(!ModelSettings.IsTPose);

        umaContainer.Position = umaContainer.transform.Find("Position");
        umaContainer.SetupBoneHandles();

        //Tweak
        umaContainer.SetSwitchWetEnable(UISettingsVariants.Instance != null && UISettingsVariants.Instance.EnableSwitchWet);

        if (!ModelSettings.IsTPose && loadMotion)
        {
            if (Main.AbList.TryGetValue($"3d/motion/event/body/chara/chr{id}_00/anm_eve_chr{id}_00_idle01_loop", out UmaDatabaseEntry entry))
            {
                umaContainer.LoadAnimation(entry);
            }
        }


        //修改(载入通用服装ColorSet相关)
        UI.ClearColorSetButtons();
        UI.LoadColorSetButtons();


    }

    private void LoadMobUma(UmaContainerCharacter umaContainer, CharaEntry chara, string costumeId, int bodyid = -1, bool loadMotion = false)
    {
        int id = chara.Id;
        umaContainer.CharaEntry = chara;
        umaContainer.IsMob = chara.IsMob;
        umaContainer.MobDressColor = UmaDatabaseController.ReadMobDressColor(umaContainer.CharaData["dress_color_id"].ToString());
        umaContainer.MobHeadColor = UmaDatabaseController.ReadMobHairColor(umaContainer.CharaData["chara_hair_color"].ToString());

        DataRow charaData = umaContainer.CharaData;
        bool genericCostume = umaContainer.IsGeneric = costumeId.Length >= 4;
        string skin, height, socks, bust, sex, costumeIdShort = "";
        string faceid, hairid, personality;

        faceid = charaData["chara_face_model"].ToString();
        hairid = charaData["chara_hair_model"].ToString();
        personality = charaData["default_personality"].ToString();
        skin = charaData["chara_skin_color"].ToString();
        height = "1";
        socks = charaData["socks"].ToString();
        bust = charaData["chara_bust_size"].ToString();
        sex = charaData["sex"].ToString();

        UmaDatabaseEntry asset = null;

        //Tweak
        umaContainer.EnableSwitchWet = UISettingsVariants.Instance != null && UISettingsVariants.Instance.EnableSwitchWet;
        umaContainer.SwitchWetTextures = new UmaContainerCharacter.TextureList();
        umaContainer.ClearSwitchWetCache();

        if (genericCostume)
        {
            costumeIdShort = costumeId.Remove(costumeId.LastIndexOf('_'));
            umaContainer.VarCostumeIdShort = costumeIdShort;
            umaContainer.VarCostumeIdLong = costumeId;
            umaContainer.VarBust = bust;
            umaContainer.VarSkin = skin;
            umaContainer.VarSocks = socks;
            umaContainer.VarHeight = height;

            // Pattern for generic body type is as follows:
            //
            // (costume id)_(body_type_sub)_(body_setting)_(height)_(shape)_(bust)
            //
            // body_type_sub is used for variants like the summer/winter uniform or the swimsuit/towel
            // body_setting is used for subvariants of each variant like the big belly version of the uniform, and the genders for the tracksuits
            //
            // Some models will naturally be missing due to how this system is designed.
        }
        Main.AbList.TryGetValue(BodyPrefab(bodyid, costumeId, charaData, mob: true), out asset);

        if (asset == null)
        {
            Debug.LogError("No body, can't load!");
            UmaViewerUI.Instance?.ShowMessage("No body, can't load!", UIMessageType.Error);
            return;
        }
        else if (genericCostume)
        {
            //Load Body Textures
            foreach (var asset1 in GenericBodyTextures(Main, costumeId, costumeIdShort, skin, bust, socks))
            {
                umaContainer.LoadTextures(asset1);
            }

            //Load Body
            umaContainer.LoadBody(asset);

            //Load Physics
            if (Main.AbList.TryGetValue(UmaDatabaseController.BodyPath + $"bdy{costumeIdShort}/clothes/pfb_bdy{costumeIdShort}_cloth00", out _))
            {
                var asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{costumeIdShort}/clothes/pfb_bdy{costumeIdShort}_cloth00"];
                umaContainer.LoadPhysics(asset1);
                asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{costumeIdShort}/clothes/pfb_bdy{costumeIdShort}_bust{bust}_cloth00"];
                umaContainer.LoadPhysics(asset1);
            }
        }
        else
        {
            umaContainer.LoadBody(asset);
            //Load Physics
            var asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{bodyid}_{costumeId}/clothes/pfb_bdy{bodyid}_{costumeId}_cloth00"];
            umaContainer.LoadPhysics(asset1);
            asset1 = Main.AbList[UmaDatabaseController.BodyPath + $"bdy{bodyid}_{costumeId}/clothes/pfb_bdy{bodyid}_{costumeId}_bust_cloth00"];
            umaContainer.LoadPhysics(asset1);
        }

        // Record Head Data
        int head_id = 1;
        string head_costumeId = "00";
        int tailId = 1;

        CurrentHead = new UmaHeadData
        {
            id = id,
            costumeId = costumeId,
            tailId = tailId,
            chara = chara
        };

        var head_s = head_id.ToString().PadLeft(4, '0');
        string head = UmaDatabaseController.HeadPath + $"chr{head_s}_{head_costumeId}/pfb_chr{head_s}_{head_costumeId}_face{faceid.PadLeft(3, '0')}";
        string hair = UmaDatabaseController.HeadPath + $"chr{head_s}_{head_costumeId}/pfb_chr{head_s}_{head_costumeId}_hair{hairid.PadLeft(3, '0')}";
        Main.AbList.TryGetValue(head, out asset);
        Main.AbList.TryGetValue(hair, out UmaDatabaseEntry hairasset);
        bool isDefaultHead = true;


        if (asset != null && hairasset != null)
        {
            //Load Face And Hair Textures
            foreach (var asset1 in MobHeadTextures(Main, faceid, hairid, skin))
                umaContainer.LoadTextures(asset1);

            //Load face
            umaContainer.LoadHead(asset);
            //Load hair
            umaContainer.LoadHair(hairasset);

            umaContainer.MergeHairModel();

            //Load Physics
            if (isDefaultHead)
            {
                if (Main.AbList.TryGetValue($"{UmaDatabaseController.HeadPath}chr{head_s}_00/clothes/pfb_chr{head_s}_00_hair{hairid.PadLeft(3, '0')}_cloth00", out UmaDatabaseEntry asset1))
                {
                    umaContainer.LoadPhysics(asset1);
                }
            }
        }

        if (tailId > 0)
        {
            string tailName = $"tail{tailId.ToString().PadLeft(4, '0')}_00";
            string tailPath = $"3d/chara/tail/{tailName}/";
            string tailPfb = tailPath + $"pfb_{tailName}";
            asset = UmaViewerMain.Instance.AbChara.FirstOrDefault(a => a.Name == tailPfb);
            if (asset != null)
            {
                foreach (var asset1 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"{tailPath}textures/tex_{tailName}_{head_s}") || a.Name.StartsWith($"{tailPath}textures/tex_{tailName}_0000")))
                {
                    umaContainer.LoadTextures(asset1);
                }
                umaContainer.LoadTail(asset);


                //Load Physics
                if (Main.AbList.TryGetValue($"{tailPath}clothes/pfb_{tailName}_cloth00", out UmaDatabaseEntry asset2))
                {
                    umaContainer.LoadPhysics(asset2);
                }
            }
            else
            {
                Debug.Log("no tail");
            }
        }

        umaContainer.LoadPhysics(); //Need to load physics before loading FacialMorph
        umaContainer.SetDynamicBoneEnable(ModelSettings.DynamicBoneEnable);

        //Load FacialMorph
        umaContainer.LoadFaceMorph(id, costumeId);

        umaContainer.TearControllers.ForEach(a => a.SetDir(a.CurrentDir));
        umaContainer.HeadBone = (GameObject)umaContainer.Body.GetComponent<AssetHolder>()._assetTable["head"];
        umaContainer.EyeHeight = umaContainer.Head.GetComponent<AssetHolder>()._assetTableValue["head_center_offset_y"];
        umaContainer.MergeModel();
        umaContainer.SetHeight(-1);
        umaContainer.Initialize(!ModelSettings.IsTPose);

        umaContainer.Position = umaContainer.transform.Find("Position");
        umaContainer.SetupBoneHandles();

        //Tweak
        umaContainer.SetSwitchWetEnable(UISettingsVariants.Instance != null && UISettingsVariants.Instance.EnableSwitchWet);

        if (!ModelSettings.IsTPose && loadMotion)
        {
            if (Main.AbList.TryGetValue($"3d/motion/event/body/type00/anm_eve_type00_homestand{personality.PadLeft(2, '0')}_loop", out UmaDatabaseEntry entry))
            {
                umaContainer.LoadAnimation(entry);
            }
        }


        //修改(载入通用服装ColorSet相关)
        UI.ClearColorSetButtons();


    }

    private void LoadMiniUma(UmaContainerCharacter umaContainer, CharaEntry chara, string costumeId)
    {
        int id = chara.Id;
        umaContainer.CharaEntry = chara;
        DataRow charaData = umaContainer.CharaData;
        umaContainer.IsMini = true;
        bool isGeneric = umaContainer.IsGeneric = costumeId.Length >= 4;
        int tailId = Convert.ToInt32(charaData["tail_model_id"]);
        string skin = charaData["skin"].ToString(),
               height = charaData["height"].ToString(),
               socks = charaData["socks"].ToString(),
               bust = charaData["bust"].ToString(),
               sex = charaData["sex"].ToString(),
               costumeIdShort = "";
        bool customHead = true;

        UmaDatabaseEntry asset = null;
        if (isGeneric)
        {
            costumeIdShort = costumeId.Remove(costumeId.LastIndexOf('_'));
        }
        Main.AbList.TryGetValue(BodyPrefab(id, costumeId, charaData, mini: true), out asset);
        if (asset == null)
        {
            Debug.LogError("No body, can't load!");
            UmaViewerUI.Instance?.ShowMessage("No body, can't load!", UIMessageType.Error);
            return;
        }
        else if (isGeneric)
        {
            string texPattern1 = "";
            switch (costumeId.Split('_')[0])
            {
                case "0003":
                    texPattern1 = $"tex_mbdy{costumeIdShort}_00_{skin}_{0}";
                    break;
                default:
                    texPattern1 = $"tex_mbdy{costumeId}_{skin}_{0}";
                    break;
            }
            //Load Body Textures
            foreach (var asset1 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith("3d/chara/mini/body/") && a.Name.Contains(texPattern1)))
            {
                umaContainer.LoadTextures(asset1);
            }
            //Load Body
            umaContainer.LoadBody(asset);
        }
        else
            umaContainer.LoadBody(asset);

        string hair = $"3d/chara/mini/head/mchr{id}_{costumeId}/pfb_mchr{id}_{costumeId}_hair";
        Main.AbList.TryGetValue(hair, out asset);
        if (costumeId != "00" && asset == null)
        {
            customHead = false;
            Main.AbList.TryGetValue($"3d/chara/mini/head/mchr{id}_00/pfb_mchr{id}_00_hair", out asset);
        }

        if (asset != null)
        {
            //Load Hair Textures
            if (customHead)
            {
                foreach (var asset1 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"3d/chara/mini/head/mchr{id}_{costumeId}/textures")))
                {
                    umaContainer.LoadTextures(asset1);
                }
            }
            else
            {
                foreach (var asset1 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"3d/chara/mini/head/mchr{id}_00/textures")))
                {
                    umaContainer.LoadTextures(asset1);
                }
            }

            //Load Hair (don't know why loadhead is used)
            umaContainer.LoadHead(asset);
        }

        string head = $"3d/chara/mini/head/mchr0001_00/pfb_mchr0001_00_face0";
        Main.AbList.TryGetValue(head,out asset);
        if (asset != null)
        {
            //Load Head Textures
            foreach (var asset1 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"3d/chara/mini/head/mchr0001_00/textures/tex_mchr0001_00_face0_{skin}")))
            {
                umaContainer.LoadTextures(asset1);
            }
            //Load Head
            umaContainer.LoadHead(asset);
        }

        if (tailId > 0)
        {
            string tailName = $"mtail{tailId.ToString().PadLeft(4, '0')}_00";
            string tailPath = $"3d/chara/mini/tail/{tailName}/";
            string tailPfb = tailPath + $"pfb_{tailName}";
            asset = null;
            Main.AbList.TryGetValue(tailPfb, out asset);
            if (asset != null)
            {
                foreach (var asset2 in UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith($"{tailPath}textures/tex_{tailName}_{id.ToString().PadLeft(4,'0')}")))
                {
                    umaContainer.LoadTextures(asset2);
                }

                umaContainer.LoadTail(asset);

                //Load Physics
                var asset1 = Main.AbList[$"{tailPath}clothes/pfb_{tailName}_cloth00"];
                umaContainer.LoadPhysics(asset1);
            }
            else
            {
                Debug.Log("no tail");
            }
        }

        umaContainer.MergeModel();
        var matList = new List<MeshRenderer>(umaContainer.GetComponentsInChildren<MeshRenderer>());
        var eyemat = matList.FirstOrDefault(a => a.gameObject.name.Equals("M_Eye"));
        var mouthmat = matList.FirstOrDefault(a => a.gameObject.name.Equals("M_Mouth"));
        var eyebrowLmat = matList.FirstOrDefault(a => a.gameObject.name.Equals("M_Mayu_L"));
        var eyebrowRmat = matList.FirstOrDefault(a => a.gameObject.name.Equals("M_Mayu_R"));
        UI.LoadFacialPanelsMini(eyemat.material, eyebrowLmat.material, eyebrowRmat.material, mouthmat.material);

        umaContainer.Position = umaContainer.transform.Find("Position");
        umaContainer.SetupBoneHandles();

        if (Main.AbList.TryGetValue($"3d/motion/mini/event/body/chara/chr{id}_00/anm_min_eve_chr{id}_00_idle01_loop",out asset))
        {
            umaContainer.LoadAnimation(asset);
        }


        //修改(载入通用服装ColorSet相关)
        UI.ClearColorSetButtons();


    }

    public void LoadProp(UmaDatabaseEntry entry)
    {
        GachaReplaySession.Active?.Stop();
        UnloadProp();
        UmaAssetManager.UnloadAllBundle();

        var prop = new GameObject(Path.GetFileName(entry.Name)).AddComponent<UmaContainerProp>();
        prop.LoadProp(entry);

        CurrentOtherContainer = prop;
        CurrentOtherEntry = entry;
        LoadedScene = null;
    }

    /// <summary>
    /// Loads an environment prefab from the Scenes tab. Unlike LoadProp this keeps the
    /// current character and its bundles: only the previously loaded scene is released.
    /// </summary>
    public void LoadSceneProp(UmaDatabaseEntry entry)
    {
        if (entry == null) throw new ArgumentNullException(nameof(entry));
        GachaReplaySession.Active?.Stop();
        UnloadProp();

        var prop = new GameObject(Path.GetFileName(entry.Name)).AddComponent<UmaContainerProp>();
        prop.LoadProp(entry);

        CurrentOtherContainer = prop;
        CurrentOtherEntry = entry;
        LoadedScene = entry;
    }

    public void UnloadSceneProp()
    {
        if (LoadedScene == null) return;
        UnloadProp();
    }

    // The ordinary browser's policy is retained from origin/master 5dd1391c, LoadLive:
    // draw with replacement from the first half of Main.Characters and use its school
    // uniform choice. This is an upstream viewer default, NOT an authored reference cast.
    public static void FillOrdinaryLiveSelection(IReadOnlyList<LiveCharacterSelect> characters,
        IReadOnlyList<CharaEntry> candidates, Func<int, int, int> randomRange)
    {
        if (characters == null) throw new ArgumentNullException(nameof(characters));
        if (characters.Count == 0) throw new ArgumentException("No live actor slots are present.", nameof(characters));
        var empty = new List<LiveCharacterSelect>();
        for (int i = 0; i < characters.Count; i++)
        {
            LiveNativeRosterUi.ValidateSelection(i, characters[i], true);
            if (characters[i].IsEmpty) empty.Add(characters[i]);
        }
        if (empty.Count == 0) return;
        if (candidates == null || candidates.Count == 0)
            throw new InvalidOperationException("The loaded character catalog has no ordinary random candidates.");
        if (randomRange == null) throw new ArgumentNullException(nameof(randomRange));
        int upper = candidates.Count / 2;
        // Unity Random.Range(0,0) returns0; retain the upstream single-character behavior.
        int available = Math.Max(1, upper);
        for (int i = 0; i < available; i++)
            if (candidates[i] == null || candidates[i].Id <= 0 || candidates[i].IsMob)
                throw new InvalidOperationException("The loaded ordinary random character pool is malformed.");
        var chosen = new CharaEntry[empty.Count];
        for (int i = 0; i < chosen.Length; i++)
        {
            int index = randomRange(0, upper);
            if (index < 0 || index >= available) throw new InvalidOperationException("Random selection is outside the upstream candidate range.");
            chosen[i] = candidates[index];
        }
        // Commit only after all structural checks and choices; explicit members are untouched.
        for (int i = 0; i < empty.Count; i++)
        {
            empty[i].CharaEntry = chosen[i];
            empty[i].CostumeId = "0002_00_00";
        }
    }

    public void LoadLive(LiveEntry live, List<LiveCharacterSelect> characters, bool requireExactRoster = false,
        int initialSheetVariation = 0, int songPartVariationId = 0, LiveNativeQualityContext nativeQuality = null,
        LiveNativeFrameBufferPresentation.DisplayMode? nativeDisplayMode = null,
        long? nativeAudioTimestamp = null, LiveNativeRosterAudioContext nativeAudioContext = null,
        LiveNativeCrowdProfile nativeCrowdProfile = null, LiveSoundCache soundCache = null,
        Action<LiveEntry> onPreloaded = null)
    {
        if (live == null) throw new ArgumentNullException(nameof(live));
        if (characters == null) throw new ArgumentNullException(nameof(characters));
        if (initialSheetVariation < 0) throw new ArgumentOutOfRangeException(nameof(initialSheetVariation));
        if (requireExactRoster && (characters.Count != live.MemberCount || characters.Count == 0
            || characters.Any(member => member == null || member.CharaEntry == null
                || string.IsNullOrWhiteSpace(member.CharaEntry.Name) || string.IsNullOrEmpty(member.CostumeId))))
            throw new ArgumentException("A reference live requires its complete validated roster.", nameof(characters));
        if (requireExactRoster && ModelSettings.IsHeadFix)
            throw new InvalidOperationException("Head lock would substitute the exact live roster.");
        for (int i = 0; i < characters.Count; i++)
            LiveNativeRosterUi.ValidateSelection(i, characters[i], !requireExactRoster);
        if (!requireExactRoster)
            FillOrdinaryLiveSelection(characters, Main.Characters, (min, max) => Random.Range(min, max));

        // Native ApplyCharaExpansion 0x4D62850 appends authored original-source indices,
        // not CurrentWorksheet.charaMotSeqList.Count (1157 has10 actors but11 motion groups).
        // Resolve and validate every override BEFORE preload or the scene transition.
        var database = UmaDatabaseController.Instance;
        var modelData = database.ReadLiveModelDataSource(Main.AbList);
        var selected = characters.Select((member, index) => LiveCharacterLoad.ResolveSelection(index, member, modelData)).ToArray();
        var roster = LiveCharacterLoad.Expand(live.AuthoredSettings, selected, Gallop.Live.Cutt.LiveCharaSlots.Count, modelData);
        var cliVrm = UmaVrmSelection.ParseCommandLine(Environment.GetCommandLineArgs(), roster.Count);
        if (cliVrm.Count > 0)
        {
            foreach (var pair in cliVrm)
            {
                if (pair.Key < 0 || pair.Key >= roster.Count)
                    throw new InvalidOperationException($"CLI VRM slot {pair.Key} is out of range for live {live.MusicId} ({roster.Count} actors).");
                if (roster[pair.Key].VrmOverride == null) roster[pair.Key].WithVrm(pair.Value);
            }
        }
        if (roster.Any(member => member.RequireExactModel) && ModelSettings.IsHeadFix)
            throw new InvalidOperationException("Head lock would substitute an authored live expansion.");
        var resourceIndex = new LiveResourceIndex(Main.AbList.Keys);
        var resourcePlan = LiveResourceResolver.Resolve(live.AuthoredSettings, live.MusicId,
            resourceIndex, new LiveResourceContext(false,
                roster.Select(member => new LivePerformer(member.ActorPlan.Context.CharacterId, member.DressIds)),
                sheetVariationId: initialSheetVariation, songPartVariationId: songPartVariationId));
        Director.RequireRootResource(resourcePlan, "Cutt");
        string songPartPath = Director.RequireRootResource(resourcePlan, "SongPart");
        if (UI.isRequireStage) Director.RequireRootResource(resourcePlan, "Background");
        if (!resourcePlan.SheetVariationId.HasValue || !resourcePlan.MusicResourceId.HasValue)
            throw new InvalidOperationException("Live sheet/music selection is unresolved: "
                + string.Join("; ", resourcePlan.Issues.Select(issue => issue.ToString())));
        // Read the installed camera/layer/quality contract before changing scenes or loading actors.
        // The viewer hosts a resizable window, not the game's landscape-UI orientation override.
        string persistentPath = Config.Instance.MainPath;
        var outputSize = new Vector2Int(Screen.width, Screen.height);
        bool fullPortrait = live.AuthoredSettings.ScreenMode == 1;
        var savedQuality = nativeQuality == null || (!nativeDisplayMode.HasValue && !fullPortrait)
            ? LiveNativeQualitySettingsReader.ReadInstalled(persistentPath) : null;
        var quality = nativeQuality ?? LiveNativeQualityContext.FromSavedSettings(savedQuality, outputSize,
            outputSize.y >= outputSize.x, false, fullPortrait);
        // LiveView.GetChangeViewOrientation0x37EF9F0 chooses saved live orientation,
        // with full-portrait content overriding it; output aspect is not that preference.
        var displayMode = nativeDisplayMode ?? (fullPortrait || !savedQuality.LiveStartOrientationLandscape
            ? LiveNativeFrameBufferPresentation.DisplayMode.Portrait : LiveNativeFrameBufferPresentation.DisplayMode.Landscape);
        if (displayMode == LiveNativeFrameBufferPresentation.DisplayMode.None)
            throw new ArgumentException("Native live startup requires an explicit display mode.", nameof(nativeDisplayMode));
        var nativeCameras = LiveNativeCameraSettings.ReadInstalled(persistentPath);
        var nativeFrameBuffer = LiveNativeFrameBufferSettings.ReadInstalled(persistentPath);
        var nativeLayers = LiveNativeModelLayerMap.ReadInstalled(persistentPath);
        int musicResourceId = resourcePlan.MusicResourceId.Value;
        PartEntry songPart;
        using (var provider = new LiveMovieAssetProvider(Main.AbList, resourceIndex))
        {
            if (!LiveBundlePreflight.Ready(resourcePlan, live.MusicId, UI.isRequireStage, quality, roster,
                resourceIndex, provider, Main.AbList, soundCache)) return;
            using var asset = provider.Acquire(songPartPath, typeof(TextAsset));
            songPart = new PartEntry(((TextAsset)asset.Asset).text);
        }
        // Eligibility is tied to an explicit clock snapshot, never to local bank availability.
        // Reference callers may supply their captured timestamp and shuffled raw character pool.
        long audioTimestamp = nativeAudioTimestamp ?? soundCache?.Timestamp ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var vocalPolicy = database.ReadLiveNativeVocalPolicy(musicResourceId, audioTimestamp);
        var audioContext = nativeAudioContext ?? soundCache?.Context ?? LiveNativeRosterAudioContext.ReadInstalled(persistentPath)
            .WithNativeShuffle(vocalPolicy.RawCharacterIds, (min, max) => Random.Range(min, max));
        Func<UmaDatabaseEntry, bool> available = LiveNativeRosterSoundBank.IsLocal;
        // Reduced mode uses the cache for visual bundles only.
        if (requireExactRoster && soundCache != null) available = soundCache.Check;
        var audioPlan = LiveNativeVocalResolver.Resolve(resourcePlan, roster.Select(member => member.ActorPlan).ToArray(),
            songPart.SingerCount, vocalPolicy, Main.AbList, available, context: audioContext);
        if (soundCache?.Pending == true)
        {
            // The next pass must resolve the same singers, including any native shuffle draw.
            soundCache.Timestamp = audioTimestamp;
            soundCache.Context = audioContext;
            return;
        }
        // Cue admission follows actual worksheet loading in Director.InitializeTimeline;
        // this phase validates bank/waveform preload without playing a default voice cue.
        audioPlan.RequirePreloadReady();
        var preload = audioPlan.PreloadEntries.ToList();
        preload.Add(Main.AbList[songPartPath]);
        foreach (var member in roster)
        {
            if (member.ActorPlan != null)
                foreach (string key in member.ActorPlan.RequiredAssetKeys) preload.Add(Main.AbList[key]);
            if (member.ExpansionModel != null)
                foreach (string key in member.ExpansionModel.RequiredAssetKeys) preload.Add(Main.AbList[key]);
            if (member.BodyTextures != null)
                foreach (string key in member.BodyTextures.AssetKeys) preload.Add(Main.AbList[key]);
        }
        var ui = UI;
        bool requireStage = ui.isRequireStage;
        bool recordVmd = ui.isRecordVMD;
        int liveMode = ui.LiveMode;
        bool fromPanel = ui.IsSelectingLive(live);
        bool hasVrm = roster.Any(member => member.VrmOverride != null);
        CancelPendingVrmLoad();

        Action<PendingVrmLease> launchLive = lease =>
        {
            Director preparedDirector = null;
            try
            {
                if (!ui || ui != UI || (fromPanel && (!ui.IsSelectingLive(live) || ui.LiveMode != liveMode)))
                {
                    if (lease != null) { lease.DisposeRemaining(); Destroy(lease.gameObject); }
                    return;
                }
                GachaReplaySession.Active?.Stop();
                CurrentLiveRoster = roster;
                onPreloaded?.Invoke(live);
                UmaSceneController.LoadScene("LiveScene",
                delegate
                {
                    try
                    {
                        GameObject MainLive = Instantiate(LiveControllerPrefab);
                        Director mController = MainLive.GetComponentInChildren<Director>();
                        mController.live = live;
                        mController.ResourcePlan = resourcePlan;
                        mController.NativeAudioPlan = audioPlan;
                        mController.NativeSongPart = songPart;
                        mController.NativeRenderingRequested = true;
                        mController.NativeQuality = quality;
                        mController.NativeLayers = nativeLayers;
                        mController.NativeCameraSettings = nativeCameras;
                        mController.NativeFrameBufferSettings = nativeFrameBuffer;
                        mController.NativeCrowdProfile = nativeCrowdProfile;
                        mController.NativeDisplayMode = displayMode;
                        mController.IsRecordVMD = recordVmd;
                        mController.RequireStage = requireStage;

                        List<GameObject> transferObjs = new List<GameObject>() {
                                    MainLive,
                                    GameObject.Find("ViewerMain"),
                                    GameObject.Find("Directional Light"),
                                    GameObject.Find("GlobalShaderController"),
                                    GameObject.Find("AudioManager")
                        };

                        // Move the GameObject (you attach this in the Inspector) to the newly loaded Scene
                        transferObjs.ForEach(o => SceneManager.MoveGameObjectToScene(o, SceneManager.GetSceneByName("LiveScene")));
                        mController.Initialize();
                        if (roster.Count > mController.charaObjs.Count)
                            throw new InvalidOperationException($"Authored live roster has {roster.Count} actors but the timeline has only {mController.charaObjs.Count} actor slots.");

                        // Compatibility bridge for Director's current selector-shaped API. These are
                        // owned by this live, not the source UI, and are destroyed with MainLive.
                        var liveSelections = new GameObject("LiveRoster");
                        liveSelections.transform.SetParent(MainLive.transform, false);
                        characters = new List<LiveCharacterSelect>(roster.Count);
                        foreach (var member in roster)
                        {
                            var selector = liveSelections.AddComponent<LiveCharacterSelect>();
                            if (member.ActorPlan != null) selector.SetNative(member.CharaEntry, member.ActorPlan);
                            else
                            {
                                selector.CharaEntry = member.CharaEntry;
                                selector.CostumeId = member.CostumeId;
                                selector.HeadCostumeId = member.HeadCostumeId;
                                selector.OriginalDressId = member.OriginalDressId;
                                selector.BodyTextures = member.BodyTextures;
                            }
                            selector.VrmOverride = member.VrmOverride;
                            characters.Add(selector);
                        }
                        mController.liveMode = liveMode; // Visual opt-in is resolved before InitializeTimeline.
                        LoadLiveUma(roster);
                        if (lease != null)
                        {
                            for (int i = 0; i < roster.Count; i++)
                            {
                                var avatar = lease.Take(i);
                                if (avatar == null) continue;
                                var owner = i < mController.NativeActors.Count ? mController.NativeActors[i] : null;
                                var legacy = i < mController.CharaContainerScript.Count ? mController.CharaContainerScript[i] : null;
                                var vrmActor = UmaVrmActor.Attach(mController.charaObjs[i], i, roster[i].VrmOverride, avatar, owner, legacy);
                                mController.RegisterVrmActor(i, vrmActor);
                            }
                            lease.DisposeRemaining();
                            Destroy(lease.gameObject);
                            lease = null;
                        }

                        if (VerboseStageLog) LogPropsDiagnostics(mController._liveTimelineControl.data);

                        // Native score/lyrics retain logical MusicId; only audio uses MusicResourceId.
                        var Lyrics = LoadLiveLyrics(live.MusicId);
                        if (Lyrics != null)
                        {
                            LiveViewerUI.Instance.CurrentLyrics = Lyrics;
                        }
                        // All resource/render/stage/audio preparation can throw. Keep it inside the
                        // incoming callback while UmaSceneTransition can still restore the old scene.
                        // LiveUI.Awake has run, transferred roots are in this scene, and selectors are
                        // owned by MainLive. Do not consult the outgoing UI/singleton after unloading.
                        mController.InitializeUI();
                        mController.InitializeTimeline(characters, liveMode);
                        mController.InitializeMusic(musicResourceId, characters);
                        preparedDirector = mController;
                    }
                    catch
                    {
                        if (lease != null) { lease.DisposeRemaining(); Destroy(lease.gameObject); lease = null; }
                        throw;
                    }
                },
                delegate
                {
                    if (preparedDirector == null)
                        throw new InvalidOperationException("The prepared live Director was lost before playback.");
                    preparedDirector.Play();
                });
            }
            catch
            {
                if (lease != null) { lease.DisposeRemaining(); Destroy(lease.gameObject); }
                throw;
            }
        };

        UmaAssetManager.PreLoadAndRun(preload.Distinct().ToList(),
        delegate
        {
            if (!ui || ui != UI || (fromPanel && (!ui.IsSelectingLive(live) || ui.LiveMode != liveMode))) return;
            if (!hasVrm)
            {
                launchLive(null);
                return;
            }
            _vrmLoadCts = new CancellationTokenSource();
            StartCoroutine(PreloadVrmAndLaunchLive(roster, _vrmLoadCts.Token, launchLive));
        });
    }

    private IEnumerator PreloadVrmAndLaunchLive(IReadOnlyList<LiveCharacterLoad> roster, CancellationToken ct,
        Action<PendingVrmLease> onReady)
    {
        var holder = new GameObject("PendingVrmLoad");
        var lease = holder.AddComponent<PendingVrmLease>();
        lease.Avatars = new VrmAvatar[roster.Count];
        int vrmCount = roster.Count(member => member.VrmOverride != null);
        Debug.Log($"[UmaVrm] Preloading {vrmCount} VRM 1.0 actor(s) for roster of {roster.Count}.");
        bool ok = true;
        int loadedSoFar = 0;
        for (int i = 0; i < roster.Count; i++)
        {
            var selection = roster[i].VrmOverride;
            if (selection == null) continue;
            // Keep VRAM bounded on multi-VRM casts (e.g., 18 simultaneous 4K VRM models):
            // single VRM -> 2048 DXT, multi-VRM center -> 1024 DXT, other slots -> 512 DXT.
            int maxTex = vrmCount <= 1 ? 2048 : (i == 0 ? 1024 : 512);
            Debug.Log($"[UmaVrm] Loading slot={i} reason={selection.Reason} file={Path.GetFileName(selection.ResolvedPath)} maxTex={maxTex}");
            var task = VrmAvatar.LoadAsync(selection.ResolvedPath, ct, maxTextureSize: maxTex);
            while (!task.IsCompleted) yield return null;
            if (task.IsCanceled || ct.IsCancellationRequested)
            {
                ok = false;
                break;
            }
            if (task.IsFaulted)
            {
                ok = false;
                var err = task.Exception?.GetBaseException() ?? task.Exception;
                string message = $"[UmaVrm] Failed to load slot {i} ({selection.ShortLabel}): {err?.Message}";
                Debug.LogError(message);
                UI?.ShowMessage(message, UIMessageType.Error);
                break;
            }
            var avatar = task.Result;
            avatar.Root.transform.SetParent(holder.transform, false);
            lease.Avatars[i] = avatar;
            loadedSoFar++;
            if (vrmCount > 4 && loadedSoFar % 6 == 0)
            {
                GC.Collect();
                yield return null;
            }
        }

        if (!ok || ct.IsCancellationRequested)
        {
            lease.DisposeRemaining();
            Destroy(holder);
            yield break;
        }
        onReady(lease);
    }

    // Resolve a prop's asset bundle key from a propsDataGroup, mirroring the game's
    // LIVE_CHARA_PROP_PATH / LIVE_PROP_PATH (il2cpp.with_native_bodies.cs:4108944-45).
    // Keys in AbList are lowercase.
    public static string ResolvePropBundleKey(Gallop.Live.Cutt.LiveTimelinePropsSettings.PropsDataGroup g)
    {
        if (g == null) return null;
        if (g.isCharaProps)
            return $"3d/chara/prop/prop{g.charaPropsMajorId:D4}_{g.charaPropsMinorId:D2}/pfb_chr_prop{g.charaPropsMajorId:D4}_{g.charaPropsMinorId:D2}";
        return $"3d/env/live/common/prop/pfb_env_live_cmn_prop{g.propsName}";
    }

    // Phase 1 diagnostic: dump the per-song prop assignment + timeline prop keys and
    // confirm each prop resolves to a bundle in AbList. Gated by VerboseStageLog.
    private void LogPropsDiagnostics(Gallop.Live.Cutt.LiveTimelineData data)
    {
        if (data == null) { Debug.Log("[Props] timeline data is null"); return; }

        var settings = data.propsSettings;
        var groups = settings?.propsDataGroup;
        int groupCount = groups?.Length ?? 0;
        Debug.Log($"[Props] propsSettings.propsDataGroupCount={settings?.propsDataGroupCount ?? 0}, actual groups={groupCount}");
        for (int i = 0; i < groupCount; i++)
        {
            var g = groups[i];
            string key = ResolvePropBundleKey(g);
            bool found = key != null && Main.AbList.ContainsKey(key);
            string joints = (g.attachJointNames != null) ? string.Join(",", g.attachJointNames) : "";
            Debug.Log($"[Props]  group[{i}] propsName='{g.propsName}' isCharaProps={g.isCharaProps} major={g.charaPropsMajorId} minor={g.charaPropsMinorId} hasShadow={g.hasShadow} joints=[{joints}] conds={g.propsConditionGroupCount} -> key='{key}' inAbList={found}");
            // Dump each condition group's conditions so we can see which character/position each prop targets.
            if (g.propsConditionGroup != null)
            {
                for (int cgi = 0; cgi < g.propsConditionGroup.Length; cgi++)
                {
                    var cg = g.propsConditionGroup[cgi];
                    if (cg == null) continue;
                    string conds = "";
                    if (cg.propsConditionData != null)
                        foreach (var c in cg.propsConditionData) conds += $"{c.Type}={c.Value} ";
                    Debug.Log($"[Props]    group[{i}].condGroup[{cgi}] all={cg.satisfiesAllConditions} invalid={cg.IsInvalid} count={cg.propsConditionCount} [{conds.Trim()}]");
                }
            }
        }

        var sheet = Director.instance != null && Director.instance._liveTimelineControl?.data == data
            ? Director.instance._liveTimelineControl.CurrentWorksheet : null;
        if (sheet == null) { Debug.Log("[Props] no worksheet[0]"); return; }

        int pl = sheet.propsList?.Count ?? 0;
        int pal = sheet.propsAttachList?.Count ?? 0;
        Debug.Log($"[Props] worksheet propsList groups={pl}, propsAttachList groups={pal}");
        if (sheet.propsList != null)
        {
            var ids = new HashSet<int>();
            foreach (var grp in sheet.propsList)
                if (grp?.keys?.thisList != null)
                    foreach (var k in grp.keys.thisList) ids.Add(k.propsID);
            Debug.Log($"[Props]  distinct propsID in propsList=[{string.Join(",", ids)}]");
        }
        if (sheet.propsAttachList != null)
        {
            var joints = new HashSet<string>();
            foreach (var grp in sheet.propsAttachList)
                if (grp?.keys?.thisList != null)
                    foreach (var k in grp.keys.thisList) if (!string.IsNullOrEmpty(k._attachJointName)) joints.Add(k._attachJointName);
            Debug.Log($"[Props]  distinct attach joints=[{string.Join(",", joints)}]");
        }
    }

    //Use decrypt function
    public void LoadLiveSound(int songid, UmaDatabaseEntry SongAwb, bool needLyrics = true)
    {
        CurrentLiveSoundAWBIndex = -1; // mix awb together
        ClearLiveSounds();
        //load character voice
        if (SongAwb != null)
        {
            PlaySound(SongAwb);
            AddLiveSound(SongAwb);
        }

        //load BG
        string nameVar = $"snd_bgm_live_{songid}_oke";
        UmaDatabaseEntry BGawb = Main.AbSounds.FirstOrDefault(a => a.Name.Contains(nameVar) && a.Name.EndsWith("awb"));
        if (BGawb != null)
        {
            var BGclip = LoadAudio(BGawb);
            if (BGclip.Count > 0)
            {
                AddAudioSource(BGclip[0]);
                AddLiveSound(BGawb);
            }
        }

        if (needLyrics)
        {
            LoadLiveLyrics(songid);
        }
    }

    int previewRequest;
    public void loadLivePreviewSound(int songid)
    {
        int request = ++previewRequest;
        string nameVar = $"snd_bgm_live_{songid}_preview_02";
        var preview = Main.AbSounds.FirstOrDefault(a => a.Name.Contains(nameVar) && a.Name.EndsWith("awb"));
        if (preview == null) return;
        var cache = new LiveSoundCache();
        if (cache.Check(preview)) PlaySound(preview, volume: 0.4f, loop: true);
        else if (cache.Pending) StartCoroutine(FetchPreview());

        IEnumerator FetchPreview()
        {
            yield return cache.Fetch(false);
            if (request != previewRequest || !UI || UI.LiveTime || !UI.LiveSelectPannel.activeInHierarchy) yield break;
            if (cache.Failure != null) Debug.LogWarning(cache.Failure);
            else if (LiveNativeRosterSoundBank.IsLocal(preview)) PlaySound(preview, volume: 0.4f, loop: true);
        }
    }

    public void StopAudio()
    {
        ++previewRequest;
        CurrentLyrics.Clear();
        if (CurrentAudioSources.Count > 0)
        {
            var tmp = CurrentAudioSources[0];
            foreach (var source in CurrentAudioSources)
            {
                if (source) source.Stop();
            }
            CurrentAudioSources.Clear();
            if (tmp) Destroy(tmp.gameObject);
            if (UI && UI.AudioSettings) UI.AudioSettings.ResetPlayer();
        }
    }

    public void PlaySound(UmaDatabaseEntry SongAwb, int subindex = -1, float volume = 1, bool loop = false)
    {
        CurrentLyrics.Clear();
        if (CurrentAudioSources.Count > 0)
        {
            var tmp = CurrentAudioSources[0];
            CurrentAudioSources.Clear();
            Destroy(tmp.gameObject);
            UI.AudioSettings.ResetPlayer();
        }
        if (subindex == -1)
        {
            foreach (AudioClip clip in LoadAudio(SongAwb))
            {
                AddAudioSource(clip, volume, loop);
            }
        }
        else
        {
            AddAudioSource(LoadAudio(SongAwb)[subindex], volume, loop);
        }

    }

    public void SetLastAudio(UmaDatabaseEntry AudioAwb, int index)
    {
        ClearLiveSounds();
        AddLiveSound(AudioAwb);
        CurrentLiveSoundAWBIndex = index;
    }

    private void AddAudioSource(AudioClip clip, float volume = 1, bool loop = false)
    {
        AudioSource source;
        if (CurrentAudioSources.Count > 0)
        {
            source = CurrentAudioSources[0].gameObject.AddComponent<AudioSource>();
        }
        else
        {
            source = new GameObject("SoundController").AddComponent<AudioSource>();
        }
        CurrentAudioSources.Add(source);
        source.clip = clip;
        source.volume = volume;
        source.loop = loop;
        source.Play();
    }



    public List<UmaWaveStream> LoadAudioStreams(UmaDatabaseEntry awb)
    {
        var streams = new List<UmaWaveStream>();
        string awbPath = awb.FilePath;
        if (!File.Exists(awbPath)) return streams;

        FileStream awbFile = File.OpenRead(awbPath);
        AwbReader awbReader = new AwbReader(awbFile);

        foreach (Wave wave in awbReader.Waves)
        {
            var stream = new UmaWaveStream(awbReader, wave.WaveId);
            streams.Add(stream);
        }
         

       return streams;
    }

    public static List<AudioClip> LoadAudio(UmaDatabaseEntry awb)
    {
        List<AudioClip> clips = new List<AudioClip>();
        string awbPath = awb.FilePath;
        if (!File.Exists(awbPath)) return clips;

        FileStream awbFile = File.OpenRead(awbPath);
        AwbReader awbReader = new AwbReader(awbFile);

        foreach (Wave wave in awbReader.Waves)
        {
            var stream = new UmaWaveStream(awbReader, wave.WaveId);
            var sampleProvider = stream.ToSampleProvider();

            int channels = stream.WaveFormat.Channels;
            int bytesPerSample = stream.WaveFormat.BitsPerSample / 8;
            int sampleRate = stream.WaveFormat.SampleRate;

            AudioClip clip = AudioClip.Create(
                Path.GetFileNameWithoutExtension(awb.Name) + "_" + wave.WaveId.ToString(),
                (int)(stream.Length / channels / bytesPerSample),
                channels,
                sampleRate,
                true,
                data => sampleProvider.Read(data, 0, data.Length),
                position => stream.Position = position * channels * bytesPerSample);

            clips.Add(clip);
        }

        return clips;
    }

    public List<UmaLyricsData> LoadLiveLyrics(int songid)
    {
        if (CurrentLyrics.Count > 0) CurrentLyrics.Clear();

        string lyricsVar = $"live/musicscores/m{songid}/m{songid}_lyrics";
        UmaDatabaseEntry lyricsAsset = Main.AbList[lyricsVar];
        AssetBundle bundle = UmaAssetManager.LoadAssetBundle(lyricsAsset);
        TextAsset asset = bundle.LoadAsset<TextAsset>(Path.GetFileNameWithoutExtension(lyricsVar));
        string[] lines = asset.text.Split("\n"[0]);

        // The English files use the game's own millisecond timestamps, so each line is replaced
        // by timestamp rather than by index; lines without a translation keep their Japanese text.
        var english = Config.Instance.LiveSubtitleLanguage == Language.En
            ? LiveLyricsTranslation.TryGet(songid)
            : null;
        int translated = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            string[] words = lines[i].Split(',');
            if (words.Length > 0)
            {
                try
                {
                    string text = (words.Length > 1) ? words[1] : "";
                    if (english != null)
                    {
                        int milliseconds = LiveLyricsTranslation.ParseMilliseconds(words[0]);
                        if (milliseconds >= 0 && english.TryGetValue(milliseconds, out string englishText))
                        {
                            text = englishText;
                            translated++;
                        }
                    }

                    UmaLyricsData lyricsData = new UmaLyricsData()
                    {
                        time = float.Parse(words[0]) / 1000,
                        text = text
                    };
                    CurrentLyrics.Add(lyricsData);
                }
                catch { }
            }
        }

        if (Config.Instance.LiveSubtitleLanguage == Language.En)
        {
            if (english == null)
                Debug.LogWarning($"[Lyrics] m{songid}: no English lyrics available; showing Japanese.");
            else if (translated == 0)
                Debug.LogWarning($"[Lyrics] m{songid}: English lyrics matched no timestamps; showing Japanese.");
        }

        return CurrentLyrics;
    }

    public void LoadAssetPath(string path, Transform SetParent)
    {
        Instantiate(UmaViewerMain.Instance.AbList[path].Get<GameObject>(), SetParent);
    }
   
    public void SetPreviewCamera(AnimationClip clip)
    {
        if (clip)
        {
            if (!AnimationCameraAnimator.runtimeAnimatorController)
            {
                AnimationCameraAnimator.runtimeAnimatorController = Instantiate(CameraOverrideController);
            }
            (AnimationCameraAnimator.runtimeAnimatorController as AnimatorOverrideController)["clip_1"] = clip;
            AnimationCamera.enabled = true;
            AnimationCameraAnimator.Play("motion_1", 0, 0);
            CurrentUMAContainer?.SetHeight(0);
        }
        else
        {
            AnimationCamera.enabled = false;
            CurrentUMAContainer?.SetHeight(-1);
        }
    }

    public Sprite LoadCharaIcon(string id)
    {
        string value = $"chara/chr{id}/chr_icon_{id}";
        if (UmaViewerMain.Instance.AbList.TryGetValue(value, out UmaDatabaseEntry entry))
        {
            AssetBundle assetBundle = UmaAssetManager.LoadAssetBundle(entry, true);
            if (assetBundle.Contains($"chr_icon_{id}"))
            {
                Texture2D texture = (Texture2D)assetBundle.LoadAsset($"chr_icon_{id}");
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                assetBundle.Unload(false);
                return sprite;
            }
        }
        return null;
    }

    public Sprite LoadMobCharaIcon(string id)
    {
        string value = $"mob/mob_chr_icon_{id}_000001_01";
        if (UmaViewerMain.Instance.AbList.TryGetValue(value, out UmaDatabaseEntry entry))
        {
            string path = entry.FilePath;
            AssetBundle assetBundle = UmaAssetManager.LoadAssetBundle(entry, true);
            if (assetBundle.Contains($"mob_chr_icon_{id}_000001_01"))
            {
                Texture2D texture = (Texture2D)assetBundle.LoadAsset($"mob_chr_icon_{id}_000001_01");
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                assetBundle.Unload(false);
                return sprite;
            }
        }
        return null;
    }

    public Sprite LoadSprite(UmaDatabaseEntry item)
    {
        AssetBundle assetBundle = UmaAssetManager.LoadAssetBundle(item, true);
        Texture2D texture = (Texture2D)assetBundle.LoadAsset(assetBundle.GetAllAssetNames()[0]);
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
        assetBundle.Unload(false);
        return sprite;
    }

    public Sprite LoadLiveIcon(int musicid)
    {
        return LoadJacket("l") ?? LoadJacket("m");

        Sprite LoadJacket(string size)
        {
            string name = $"jacket_icon_{size}_{musicid:D4}";
            if (!Main.AbList.TryGetValue("live/jacket/" + name, out var entry)) return null;
            bool borrowed = UmaAssetManager.Exist(entry);
            if (!borrowed && !File.Exists(size == "l" ? entry.FilePath : entry.Path)) return null;
            var bundle = UmaAssetManager.LoadAssetBundle(entry);
            if (!bundle) return null;
            try
            {
                var texture = bundle.LoadAsset<Texture2D>(name);
                return texture ? Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero) : null;
            }
            finally { if (!borrowed) UmaAssetManager.UnloadAssetBundle(entry, false); }
        }
    }

    public void UnloadProp()
    {
        if (CurrentOtherContainer != null)
        {
            Destroy(CurrentOtherContainer.gameObject);
            CurrentOtherContainer = null;
        }
        if (CurrentOtherEntry != null)
        {
            // Unload(false) keeps objects loaded from the bundle alive until the destroyed
            // GameObject above is actually gone; the bundle's serialized data is released now.
            UmaAssetManager.UnloadAssetBundle(CurrentOtherEntry, false);
            CurrentOtherEntry = null;
        }
        LoadedScene = null;
    }

    public void UnloadUma()
    {
        GachaReplaySession.Active?.Stop();
        PoseManager.SetPoseModeStatic(false);

        if (CurrentUMAContainer != null)
        {
            //It seems that OnDestroy will executed after new model loaded, which cause new FacialPanels empty...
            UI.currentFaceDrivenKeyTarget = null;
            UI.LoadEmotionPanels(null);
            UI.LoadFacialPanels(null);
            if (UI.ModelSettings.MaterialsList)
                foreach (Transform t in UI.ModelSettings.MaterialsList.content)
                {
                    Destroy(t.gameObject);
                }

            if (CurrentUMAContainer.transform.parent && CurrentUMAContainer.transform.parent.name.Contains("Root"))
            {
                Destroy(CurrentUMAContainer.transform.parent.gameObject);
            }
            else
            {
                Destroy(CurrentUMAContainer.gameObject);
            }
        }
    }

    public void ClearMorphs()
    {
        var umaContainer = CurrentUMAContainer;
        if (umaContainer != null && umaContainer.FaceDrivenKeyTarget != null)
        {
            foreach (var container in UI.EmotionList.GetComponentsInChildren<UmaUIContainer>())
            {
                if (container.Slider != null)
                    container.Slider.value = 0;
            }
            foreach (var container in UI.FacialList.GetComponentsInChildren<UmaUIContainer>())
            {
                if (container.Slider != null)
                    container.Slider.SetValueWithoutNotify(0);
            }
            if (umaContainer.FaceDrivenKeyTarget)
            {
                umaContainer.FaceDrivenKeyTarget.ClearAllWeights();
                umaContainer.FaceDrivenKeyTarget.ChangeMorph();
            }
        }
    }

    public void UnloadAllBundle()
    {
        GachaReplaySession.Active?.Stop();
        UmaAssetManager.UnloadAllBundle(true);
    }

    private void FixedUpdate()
    {
        if (AnimationCamera && AnimationCamera.enabled == true)
        {
            var fov = AnimationCamera.gameObject.transform.parent.transform.localScale.x;
            AnimationCamera.fieldOfView = fov;
        }
    }

    private void AddLiveSound(UmaDatabaseEntry entry)
    {
        UmaAssetManager.LoadAssetBundle(entry, false, false);
        CurrentLiveSoundAWB.Add(entry);
    }

    private void ClearLiveSounds()
    {
        foreach (var liveSound in CurrentLiveSoundAWB)
        {
            UmaAssetManager.UnloadAssetBundle(liveSound, true);
        }
        CurrentLiveSoundAWB.Clear();
    }
}
