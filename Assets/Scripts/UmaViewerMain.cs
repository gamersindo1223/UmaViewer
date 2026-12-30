using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using System;
using Newtonsoft.Json.Linq;
using System.Collections;
using UnityEngine.Rendering;

public class UmaViewerMain : MonoBehaviour
{
    public static UmaViewerMain Instance;
    public bool DataOnlyStartup { get; private set; }
    public bool InitializationComplete { get; private set; }
    // DEBUG: when > 0, auto-load this live (music id) on startup with a deterministic
    // cached roster. Set to 0 to disable. Used to drive live props verification.
    public static int DebugAutoLoadMusicId = 0;
    // Optional file override for the debug live id: lets an external harness pick the live
    // without a code edit + domain reload (a static set at runtime is lost on reload).
    public static string DebugLiveIdPath =
        Path.Combine(Path.GetTempPath(), "umaviewer_liveid.txt");
    private UmaViewerUI UI => UmaViewerUI.Instance;
    private UmaViewerBuilder Builder => UmaViewerBuilder.Instance;

    public RenderPipelineAsset DefaultRenderPipeline;
    public List<CharaEntry> Characters = new List<CharaEntry>();
    public List<CharaEntry> MobCharacters = new List<CharaEntry>();
    public List<LiveEntry> Lives = new List<LiveEntry>();
    public List<CostumeEntry> Costumes = new List<CostumeEntry>();
    public Dictionary<string,UmaDatabaseEntry> AbList = new Dictionary<string, UmaDatabaseEntry>();
    public List<UmaDatabaseEntry> AbMotions = new List<UmaDatabaseEntry>();
    public List<UmaDatabaseEntry> AbSounds = new List<UmaDatabaseEntry>();
    public List<UmaDatabaseEntry> AbChara = new List<UmaDatabaseEntry>();
    public List<UmaDatabaseEntry> AbEffect = new List<UmaDatabaseEntry>();
    public List<UmaDatabaseEntry> CostumeList = new List<UmaDatabaseEntry>();

    public Dictionary<TranslationTables, Dictionary<int, string>> Translations = new Dictionary<TranslationTables, Dictionary<int, string>>() 
    { 
        {TranslationTables.UmaNames, new Dictionary<int,string>() },
        //{TranslationTables.Costumes, new Dictionary<int,string>() }, //unused (can't correlate costume model IDs with names without more info from the database)
        {TranslationTables.MobNames, new Dictionary<int,string>() },
    };

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    private static void Startup(string stage) => Debug.Log("[Startup] " + stage);

    private void Awake()
    {
        Instance = this;
#if DEVELOPMENT_BUILD
        Debug.Log($"[Startup] UmaViewer {Application.version} development; Unity {Application.unityVersion}; " +
                  $"graphics={SystemInfo.graphicsDeviceType}; existing config={File.Exists(Config.configPath)}");
#endif
        new Config();
#if DEVELOPMENT_BUILD
        var config = Config.Instance;
        string data = config.MainPath ?? "";
        bool standalone = config.WorkMode == WorkMode.Standalone;
        Debug.Log($"[Startup] Opening database: mode={config.WorkMode}, region={config.Region}, " +
                  $"folder={Directory.Exists(data)}, dat={Directory.Exists(Path.Combine(data, "dat"))}, " +
                  $"meta={File.Exists(Path.Combine(data, standalone ? "meta_umaviewer" : "meta"))}, " +
                  $"master={File.Exists(Path.Combine(data, "master", standalone ? "master_umaviewer.mdb" : "master.mdb"))}");
#endif
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 120;

        AbList = UmaDatabaseController.Instance.MetaEntries;
        Startup($"Asset index: {AbList?.Count ?? 0} entries");
        if (AbList == null) return;
        var chara_3d = AbList.Where(ab => ab.Value.Type == UmaFileType._3d_cutt).Select(ab => ab.Value).ToList();
        AbChara = chara_3d.FindAll(ab => ab.Name.StartsWith(UmaDatabaseController.CharaPath));
        AbMotions = chara_3d.FindAll(ab => ab.Name.StartsWith(UmaDatabaseController.MotionPath));
        AbEffect = chara_3d.FindAll(ab => ab.Name.StartsWith(UmaDatabaseController.EffectPath));
        AbSounds = AbList.Where(ab => ab.Value.Type == UmaFileType.sound).Select(ab => ab.Value).ToList();
        var outgame = AbList.Where(ab => ab.Value.Type == UmaFileType.outgame).Select(ab => ab.Value).ToList();
        CostumeList = outgame.FindAll(e => e.Name.StartsWith(UmaDatabaseController.CostumePath));
    }

    public static LiveEntry FindJacketParent(LiveEntry variant, IEnumerable<LiveEntry> shows)
    {
        // text_data category 16 uses leading 【...】 qualifiers on alternate versions.
        string title = variant.SongName?.Trim();
        if (string.IsNullOrEmpty(title) || title[0] != '【' || string.IsNullOrEmpty(variant.BackGroundId)) return null;
        while (title.Length > 0 && title[0] == '【')
        {
            int end = title.IndexOf('】');
            if (end < 0) return null;
            title = title.Substring(end + 1).TrimStart();
        }
        if (title.Length == 0) return null;
        LiveEntry match = null;
        foreach (var show in shows)
        {
            if (show.MusicId == variant.MusicId || show.MemberCount != variant.MemberCount ||
                show.BackGroundId != variant.BackGroundId || show.SongName?.Trim() != title) continue;
            if (match != null) return null;
            match = show;
        }
        return match;
    }

    private IEnumerator Start()
    {
        if (AbList == null) yield break;
        DataOnlyStartup = UmaViewerStartupOptions.ResolveDataOnly();
        InitializationComplete = false;
        int loadingStep = 0;
        int loadingStepsTotal = 10;
        var UmaCharaData = UmaDatabaseController.Instance.CharaData;
        var MobCharaData = UmaDatabaseController.Instance.MobCharaData;
        var loadingUI = UmaSceneController.instance;


        //修改(载入通用服装ColorSet相关)
        var charaDressColor = UmaDatabaseController.Instance.CharaDressColor;



        Startup("Loading translations");
        //EN Translations
        loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Downloading Translations");
        if (Config.Instance.Language == Language.En)
        {
            var translationsUrl = "https://raw.githubusercontent.com/UmaTL/hachimi-tl-en/refs/heads/main/localized_data/text_data_dict.json";
            yield return UmaViewerDownload.DownloadText(translationsUrl, txt =>
            {
                if (string.IsNullOrEmpty(txt)) return;
                try
                {
                    var translations = JObject.Parse(txt);
                    //Translations[TranslationTables.Costumes] = translations[((int)TranslationTables.Costumes).ToString()].ToObject<Dictionary<int, string>>();
                    Translations[TranslationTables.UmaNames] = translations[((int)TranslationTables.UmaNames).ToString()].ToObject<Dictionary<int, string>>();
                    Translations[TranslationTables.MobNames] = translations[((int)TranslationTables.MobNames).ToString()].ToObject<Dictionary<int, string>>();
                }
                catch
                {
                    UI.ShowMessage("Loading Translations failed", UIMessageType.Error);
                }
            });
        }

        if (Config.Instance.WorkMode == WorkMode.Standalone)
        {
            var umaIcons = UmaCharaData.Select(item => AbList.TryGetValue($"chara/chr{item["id"]}/chr_icon_{item["id"]}", out UmaDatabaseEntry entry) ? entry : null).Where(entry => entry != null);
            var mobIcons = MobCharaData.Select(item => AbList.TryGetValue($"mob/mob_chr_icon_{item["mob_id"]}_000001_01", out UmaDatabaseEntry entry) ? entry : null).Where(entry => entry != null);
            var costumeIcons = CostumeList;
            List<UmaDatabaseEntry> filesToDownload = umaIcons.Concat(mobIcons).Concat(costumeIcons).ToList();
            yield return UmaViewerDownload.DownloadAssets(filesToDownload, UmaSceneController.instance.LoadingProgressChange);
            filesToDownload.Clear();
        }

        Startup("Loading characters and costumes");
        loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading Character Data");
        yield return null;
        foreach (var item in UmaCharaData)
        {
            var id = Convert.ToInt32(item["id"]);
            if (!Characters.Where(c => c.Id == id).Any())
            {
                Characters.Add(new CharaEntry()
                {
                    Name = item["charaname"].ToString(),
                    EnName = Translations[TranslationTables.UmaNames].ContainsKey(id) ? Translations[TranslationTables.UmaNames][id] : "",
                    Icon = DataOnlyStartup ? null : UmaViewerBuilder.Instance.LoadCharaIcon(id.ToString()),
                    Id = id,
                    ThemeColor = "#" + item["ui_nameplate_color_1"].ToString()
                });
            }
        }

        loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading Mob Data");
        yield return null;
        foreach (var item in MobCharaData)
        {
            if (Convert.ToInt32(item["use_live"]) == 0) 
            {
                continue;
            }

            var id = Convert.ToInt32(item["mob_id"]);
            MobCharacters.Add(new CharaEntry()
            {
                Name = item["charaname"].ToString(),
                EnName = Translations[TranslationTables.MobNames].ContainsKey(id) ? Translations[TranslationTables.MobNames][id] : "",
                Icon = DataOnlyStartup ? null : UmaViewerBuilder.Instance.LoadMobCharaIcon(id.ToString()),
                Id = id,
                IsMob = true
            });
        }

        loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading Costumes Data");
        yield return null;
        foreach (var item in CostumeList)
        {
            var costume = new CostumeEntry();
            var name = Path.GetFileName(item.Name);
            costume.Id = name.Replace("dress_","");
            if (!DataOnlyStartup) costume.Icon = Builder.LoadSprite(item);
            Costumes.Add(costume);
        }

        var DressData = UmaDatabaseController.Instance.DressData;
        foreach (var data in DressData)
        {
            var costume = Costumes.FirstOrDefault(a => a.Id.Split('_')[0].Contains(data["id"].ToString()) );
            if (costume != null)
            {
                costume.CharaId = Convert.ToInt32(data["chara_id"]);
                costume.DressName = data["dressname"].ToString();
                costume.BodyType = Convert.ToInt32(data["body_type"]);
                costume.BodyTypeSub = Convert.ToInt32(data["body_type_sub"]);
            }
        }

        loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading Live Data");
        yield return null;
        Startup("Loading Live settings");
        var asset = AbList["livesettings"];
        if (asset != null)
        {
            string filePath = asset.FilePath;
            if (File.Exists(filePath))
            {
                AssetBundle bundle = UmaAssetManager.LoadAssetBundle(asset, true);
                foreach (var item in UmaDatabaseController.Instance.LiveData)
                {
                    var musicId = Convert.ToInt32(item["music_id"]);
                    var songName = item["songname"].ToString();
                    var membercount = Convert.ToInt32(item["live_member_number"]);
                    var defaultdress = Convert.ToInt32(item["default_main_dress"]);

                    if (!Lives.Where(c => c.MusicId == musicId).Any())
                    {
                        if (bundle.Contains(musicId.ToString()))
                        {
                            TextAsset liveData = bundle.LoadAsset<TextAsset>(musicId.ToString());

                            Lives.Add(new LiveEntry(liveData.text)
                            {
                                MusicId = musicId,
                                SongName = songName,
                                MemberCount = membercount,
                                DefaultDress = defaultdress,
                                Icon = DataOnlyStartup ? null : UmaViewerBuilder.Instance.LoadLiveIcon(musicId)
                            }); 
                        }
                    }
                }
            }
        }

        // The explicit guarded scan keeps all model/live data and the normal renderer, but
        // never opens the asset browser. Avoid loading unrelated thumbnails/menu rows for it.
        if (!DataOnlyStartup)
        {
            loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading UI");
            yield return null;
            Startup("Loading UI panels");
            UI.LoadModelPanels();
            loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading UI");
            yield return null;
            UI.LoadMiniModelPanels();
            loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading UI");
            yield return null;
            UI.LoadPropPanel();
            loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading UI");
            yield return null;
            UI.LoadMapPanel();
            loadingUI.LoadingProgressChange(loadingStep++, loadingStepsTotal, "Loading UI");
            yield return null;
            // Jacket-less story, photo and MC variants can precede their main show.
            // Resolve after loading the full list and borrow only the sprite, not the roster.
            foreach (var live in Lives)
                if (!live.Icon) live.Icon = FindJacketParent(live, Lives)?.Icon;
            UI.LoadLivePanels();
        }
        loadingUI.LoadingProgressChange(-1, -1);

        Startup("Loading shader bundle");
        //Load Shader First
        var shaders = UmaAssetManager.LoadAssetBundle(AbList["shader"], true);
        Builder.ShaderList = new List<Shader>(shaders.LoadAllAssets<Shader>());
        Startup($"Ready: {Characters.Count} characters, {Lives.Count} shows");
        InitializationComplete = true;

        if (Gallop.Live.LiveRehearsalCapture.TryParseStandaloneArgs(Environment.GetCommandLineArgs(), out var recordRequest, out var recordError))
        {
            var entry = Lives.FirstOrDefault(l => l.MusicId == recordRequest.MusicId);
            if (entry == null)
            {
                Debug.LogError($"[Record] Live {recordRequest.MusicId} not found in catalog (Lives={Lives.Count}).");
#if !UNITY_EDITOR
                Application.Quit(2);
#endif
                yield break;
            }
            Gallop.Live.LiveRehearsalCapture.ArmStandalone(recordRequest);
            var mode = entry.AuthoredSettings.ScreenMode == 1
                ? Gallop.Live.LiveNativeFrameBufferPresentation.DisplayMode.Portrait
                : Gallop.Live.LiveNativeFrameBufferPresentation.DisplayMode.Landscape;
            yield return null;
            UI.DebugAutoLoadLive(recordRequest.MusicId, mode);
            yield break;
        }
        else if (!string.IsNullOrEmpty(recordError))
        {
            Debug.LogError("[Record] Invalid recording arguments: " + recordError);
#if !UNITY_EDITOR
            Application.Quit(2);
#endif
            yield break;
        }

        // DEBUG auto-load (props verification). Disable by setting DebugAutoLoadMusicId = 0.
        // DebugLiveIdPath, when set and readable, overrides the id (external harness driver).
        int autoLoadId = DebugAutoLoadMusicId;
        if (!string.IsNullOrEmpty(DebugLiveIdPath) && File.Exists(DebugLiveIdPath))
        {
            int parsed;
            if (int.TryParse(File.ReadAllText(DebugLiveIdPath).Trim(), out parsed)) autoLoadId = parsed;
        }
        if (autoLoadId > 0)
        {
            yield return new WaitForSeconds(1.5f);
            UI.DebugAutoLoadLive(autoLoadId);
        }
    }

    public void OpenUrl(string url)
    {
        Application.OpenURL(url);
    }

}
