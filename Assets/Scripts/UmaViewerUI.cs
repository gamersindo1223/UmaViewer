using Gallop;
using Gallop.Live;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;
//修改(载入通用服装ColorSet相关)(保存当前选中的颜色配置到TXT文件)
using System.Text;

public class UmaViewerUI : MonoBehaviour
{
    public static UmaViewerUI Instance;
    private UmaViewerMain Main => UmaViewerMain.Instance;
    private UmaViewerBuilder Builder => UmaViewerBuilder.Instance;

    public CanvasScaler canvasScaler;

    [Header("normal models")]
    public ScrollRect CharactersList;
    private InputField characterSearch;
    private readonly Dictionary<UmaUIContainer, CharaEntry> characterRows = new Dictionary<UmaUIContainer, CharaEntry>();
    public ScrollRect MobCharactersList;
    public PageManager MobCharactersPageCtrl;
    public ScrollRect CostumeList;
    public ScrollRect HeadCostumeList;
    public ScrollRect MobCostumeList;
    public ScrollRect AnimationSetList;
    public ScrollRect AnimationList;
    public PageManager AnimationPageCtrl;

    [Header("mini models")]
    public ScrollRect MiniCharactersList;
    public ScrollRect MiniCostumeList;
    public ScrollRect MiniAnimationSetList;
    public ScrollRect MiniAnimationList;
    public PageManager MiniAnimationPageCtrl;

    [Header("other")]
    public ScrollRect PropList;
    public PageManager PropPageCtrl;
    public ScrollRect SceneList;
    public PageManager ScenePageCtrl;
    public ScrollRect MessageScrollRect;
    public TextMeshProUGUI MessageText;
    public PoseManager PoseManager;
    public HandleManager HandleManager;


    //修改(载入通用服装ColorSet相关)
    public ScrollRect DressColorSetList;


    [Header("lists")]
    public ScrollRect EmotionList;
    public Transform FacialList;
    public ScrollRect EarList;
    public ScrollRect EyeBrowList;
    public ScrollRect EyeList;
    public ScrollRect MouthList;
    public ScrollRect OtherList;
    public ScrollRect LiveList;
    public ScrollRect LiveSoundList;
    public ScrollRect LiveCharaSoundList;
    public ScrollRect NormalSoundList;
    public ScrollRect NormalSubSoundList;
    public PageManager NormalSoundCtrl;

    [Header("pose mode")]
    public Transform HandlesPanel;

    [Header("live settings")]
    public Sprite CharaIconDefault;
    public Sprite CostumeIconDefault;
    public LiveCharacterSelect CurrentSeletChara;
    public GameObject LiveSelectPrefab;
    public GameObject LiveSelectPannel;
    public GameObject SelectCharacterPannel;
    public ScrollRect LiveSelectList;
    public Image LiveSelectImage;
    public Text LiveSelectInfoText;
    private LiveEntry currentLive;
    private CanvasGroup castGroup;
    private GameObject modelGrid, modelDetails;
    private Button modelTab;
    // An explicitly applied recommendation/story/snapshot remains that source until a user
    // edits a selector. Never silently reapply it over a manual costume/head choice.
    private LiveReferenceRosterResult currentNativeReference;
    private bool currentSelectionIsNative;
    private int currentInitialSheetVariation;
    private int currentSongPartVariation;
    private readonly Dictionary<int, List<LiveCharacterLoad>> liveSelectionDrafts = new Dictionary<int, List<LiveCharacterLoad>>();
    private readonly Dictionary<int, LiveReferenceRosterResult> liveReferenceDrafts = new Dictionary<int, LiveReferenceRosterResult>();
    private readonly Dictionary<int, Vector2Int> liveVariationDrafts = new Dictionary<int, Vector2Int>();
    private bool currentRosterIncludesTheaterFixedMembers = true;
    private readonly Dictionary<int, bool> liveFixedAppendDrafts = new Dictionary<int, bool>();

    [Header("settings")]
    public UISettingsCamera CameraSettings;
    public UISettingsModel ModelSettings;
    public UISettingsSound AudioSettings;
    public UISettingsAnimation AnimationSettings;
    public UISettingsScreenshot ScreenshotSettings;
    public UISettingsAssets AssetSettings;
    public UISettingsOther OtherSettings;
    public List<GameObject> TogglablePanels = new List<GameObject>();
    public List<GameObject> TogglableFacials = new List<GameObject>();

    [Header("prefabs")]
    public GameObject UmaContainerPrefab;
    public GameObject UmaContainerCostumePrefab;
    public GameObject UmaContainerLivePrefab;
    public GameObject UmaContainerSliderPrefab;
    public UmaUIContainer UmaContainerTogglePrefab;

    public Color UIColor1, UIColor2;

    public string CurrentHeadCostumeId = string.Empty;

    [Header("Live")]
    public bool LiveTime = false;
    public bool isRecordVMD;
    public bool isRequireStage = true;


    //修改(Live演出的显隐控制和位置变换相关)
    public bool isControlMode = true;


    public Dropdown LiveRecoedToggle;
    public int LiveMode = 1;

    public FaceDrivenKeyTarget currentFaceDrivenKeyTarget;
    public GachaReplayPanel GachaPanel;
    public JukeboxPanel Jukebox;
    public CustomModelsPanel CustomModels;
    public StoryPanel Story;
    public MoviePanel Movie;
    public ScenePanel Scenes;
    public GalleryPanel Gallery;
    public PhotoPanel Photo;
    public HomePanel Home;
    public SupportGachaPanel SupportGacha;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        OtherSettings.ApplySettings();
        CameraSettings.AAModeDropdown.SetValueWithoutNotify(Config.Instance.AntiAliasing);
        AssetSettings.LoadedAssetsClear();
        UmaAssetManager.OnLoadedBundleUpdate += AssetSettings.LoadedAssetsAdd;
        UmaAssetManager.OnLoadedBundleRemove += AssetSettings.LoadedAssetsRemove;
        UmaAssetManager.OnLoadedBundleClear += AssetSettings.LoadedAssetsClear;
        
        PoseManager.LoadLocalPoseFiles();
#if UNITY_ANDROID && !UNITY_EDITOR
        canvasScaler.referenceResolution = new Vector2(1280, 720);
#endif
        GachaPanel = GachaReplayPanel.Attach(this);
        Jukebox = JukeboxPanel.Attach(this);
        Story = StoryPanel.Attach(this);
        Movie = MoviePanel.Attach(this);
        Scenes = ScenePanel.Attach(this);
        Gallery = GalleryPanel.Attach(this);
        Photo = PhotoPanel.Attach(this);
        Home = HomePanel.Attach(this);
        SupportGacha = SupportGachaPanel.Attach(this);
        CustomModels = CustomModelsPanel.Attach(this);
        ShowsStripStyle.Apply(canvasScaler ? canvasScaler.transform : transform);
        StartCoroutine(ApplyGraphicsSettings());
    }

    private void OnDestroy()
    {
        UmaAssetManager.OnLoadedBundleUpdate -= AssetSettings.LoadedAssetsAdd;
        UmaAssetManager.OnLoadedBundleRemove -= AssetSettings.LoadedAssetsRemove;
        UmaAssetManager.OnLoadedBundleClear -= AssetSettings.LoadedAssetsClear;
    }

    private void Update()
    {
        if (Builder.CurrentAudioSources.Count > 0 && Builder.CurrentAudioSources[0])
        {
            AudioSource MianSource = Builder.CurrentAudioSources[0];
            if (MianSource.clip)
            {
                AudioSettings.UpdateTrack(MianSource);
            }
        }

        var umaContainer = Builder.CurrentUMAContainer;
        if (umaContainer != null && umaContainer.OverrideController != null)
        {
            AnimationSettings.UpdateAnimationInfo(umaContainer);
        }
    }

    /// <summary>Some settings may not be saved when set in Start()</summary>
    public IEnumerator ApplyGraphicsSettings()
    {
        yield return 0;
        CameraSettings.ChangeAntiAliasing(Config.Instance.AntiAliasing);
        GraphicsSettings.renderPipelineAsset = Config.Instance.Region == Region.Global ? null : UmaViewerMain.Instance.DefaultRenderPipeline;
    }

    public void HighlightChildImage(Transform mainObject, UmaUIContainer child)
    {
        foreach (var t in mainObject.GetComponentsInChildren<UmaUIContainer>())
        {
            if (t.transform.parent != mainObject) continue;
            t.ToggleImage.enabled = (t == child);
        }
    }

    public void LoadModelPanels()
    {
        var containerG = Instantiate(UmaContainerPrefab, AnimationSetList.content).GetComponent<UmaUIContainer>();
        containerG.Name = containerG.name = "Generic";
        containerG.Button.onClick.AddListener(() =>
        {
            HighlightChildImage(AnimationSetList.content, containerG);
            ListAnimations(-1, false);
        });

        var containerT = Instantiate(UmaContainerPrefab, AnimationSetList.content).GetComponent<UmaUIContainer>();
        containerT.Name = containerT.name = "Tail";
        containerT.Button.onClick.AddListener(() =>
        {
            HighlightChildImage(AnimationSetList.content, containerT);
            ListAnimations(-2, false);
        });

        var containerE = Instantiate(UmaContainerPrefab, AnimationSetList.content).GetComponent<UmaUIContainer>();
        containerE.Name = containerE.name = "Ear";
        containerE.Button.onClick.AddListener(() =>
        {
            HighlightChildImage(AnimationSetList.content, containerE);
            ListAnimations(-3, false);
        });

        foreach (var chara in Main.Characters.OrderBy(c => c.Id))
        {
            var charaInstance = chara;

            var container3 = Instantiate(UmaContainerPrefab, CharactersList.content).GetComponent<UmaUIContainer>();
            container3.Name = container3.name = CharacterSelectionLabel.Format(chara);
            characterRows.Add(container3, chara);
            container3.Button.onClick.AddListener(() =>
            {
                // Include filtered-out rows so restoring a query cannot revive an old highlight.
                foreach (var row in characterRows.Keys)
                    if (row && row.ToggleImage) row.ToggleImage.enabled = row == container3;
                ListCostumes(charaInstance, false);
            });

            if (chara.Icon)
            {
                container3.Image.sprite = (chara.Icon == null ? CharaIconDefault : chara.Icon);
                container3.Image.enabled = true;
            }

            var container4 = Instantiate(UmaContainerPrefab, AnimationSetList.content).GetComponent<UmaUIContainer>();
            container4.Name = container4.name = chara.Id + " " + chara.GetName();
            container4.Button.onClick.AddListener(() =>
            {
                HighlightChildImage(AnimationSetList.content, container4);
                ListAnimations(charaInstance.Id, false);
            });

            if (chara.Icon)
            {
                container4.Image.sprite = (chara.Icon == null ? CharaIconDefault : chara.Icon);
                container4.Image.enabled = true;
            }
        }

        var pageentrys = new List<PageManager.Entry>();
        foreach (var chara in Main.MobCharacters.OrderBy(c => c.Id))
        {
            var charaInstance = chara;
            var pageentry = new PageManager.Entry();

            pageentry.Name = chara.GetName();
            pageentry.OnClick = (container) =>
            {
                HighlightChildImage(MobCharactersList.content, container);
                ListCostumes(charaInstance, false);
            };
            if (chara.Icon)
            {
                pageentry.Sprite = chara.Icon;
            }
            pageentrys.Add(pageentry);
        }
        MobCharactersPageCtrl.Initialize(pageentrys, MobCharactersList);
        InitializeCharacterSearch();
        ApplyCharacterSearch(characterSearch ? characterSearch.text : string.Empty);
    }

    private void InitializeCharacterSearch()
    {
        if (characterSearch || !CharactersList || !CharactersList.content) return;
        var template = MobCharactersPageCtrl ? MobCharactersPageCtrl.SearchText : null;
        if (!template) return;

        // Clone only the existing PageControl search input, never its pagination/controller.
        // Runtime-only docking keeps the same list, viewport, rows and live-cast callback path.
        var listRect = (RectTransform)CharactersList.transform;
        float height = ((RectTransform)template.transform).rect.height;
        characterSearch = Instantiate(template, listRect.parent);
        characterSearch.name = "Character search";
        characterSearch.onValueChanged = new InputField.OnChangeEvent();
        characterSearch.onEndEdit = new InputField.EndEditEvent();
        characterSearch.onSubmit = new InputField.SubmitEvent();
        characterSearch.onValidateInput = null;
        characterSearch.SetTextWithoutNotify(string.Empty);
        characterSearch.interactable = true;
        characterSearch.readOnly = false;
        if (characterSearch.placeholder is Text placeholder) placeholder.text = "Name / ID...";
        var searchRect = (RectTransform)characterSearch.transform;
        searchRect.localScale = listRect.localScale;
        searchRect.localRotation = listRect.localRotation;
        searchRect.anchorMin = new Vector2(listRect.anchorMin.x, listRect.anchorMax.y);
        searchRect.anchorMax = listRect.anchorMax;
        searchRect.offsetMin = new Vector2(listRect.offsetMin.x, listRect.offsetMax.y - height);
        searchRect.offsetMax = listRect.offsetMax;
        listRect.offsetMax -= new Vector2(0, height);
        characterSearch.onValueChanged.AddListener(ApplyCharacterSearch);
        characterSearch.gameObject.SetActive(true);
    }

    private void ApplyCharacterSearch(string query)
    {
        // No row recreation or selection callbacks: filtering cannot load a model or change a cast.
        foreach (var row in characterRows)
            if (row.Key) row.Key.gameObject.SetActive(CharacterSelectionLabel.Matches(row.Value, query));
        if (CharactersList && CharactersList.content) LayoutRebuilder.MarkLayoutForRebuild(CharactersList.content);
    }

    public void LoadMiniModelPanels()
    {
        var container1 = Instantiate(UmaContainerPrefab, MiniAnimationSetList.content).GetComponent<UmaUIContainer>();
        container1.Name = container1.name = "General";
        container1.Button.onClick.AddListener(() =>
        {
            HighlightChildImage(MiniAnimationSetList.content, container1);
            ListAnimations(-1, true);
        });

        foreach (var chara in Main.Characters.OrderBy(c => c.Id))
        {
            var charaInstance = chara;
            var container2 = Instantiate(UmaContainerPrefab, MiniCharactersList.content).GetComponent<UmaUIContainer>();
            container2.Name = container2.name = chara.Id + " " + chara.GetName();
            container2.Button.onClick.AddListener(() =>
            {
                HighlightChildImage(MiniCharactersList.content, container2);
                ListCostumes(charaInstance, true);
            });

            if (chara.Icon)
            {
                container2.Image.sprite = chara.Icon;
                container2.Image.enabled = true;
            }

            var container3 = Instantiate(UmaContainerPrefab, MiniAnimationSetList.content).GetComponent<UmaUIContainer>();
            container3.Name = container3.name = chara.Id + " " + chara.GetName();
            container3.Button.onClick.AddListener(() =>
            {
                HighlightChildImage(MiniAnimationSetList.content, container3);
                ListAnimations(charaInstance.Id, true);
            });

            if (chara.Icon)
            {
                container3.Image.sprite = chara.Icon;
                container3.Image.enabled = true;
            }
        }
    }

    public void LoadFacialPanels(FaceDrivenKeyTarget target)
    {
        currentFaceDrivenKeyTarget = target;
        if(FacialList)
        foreach (UmaUIContainer ui in FacialList.GetComponentsInChildren<UmaUIContainer>(true))
        {
            Destroy(ui.gameObject);
        }

        if (target == null) return;
        List<FacialMorph> targetMorph = new List<FacialMorph>(target.OtherMorphs);
        Action<GameObject, FaceDrivenKeyTarget, List<FacialMorph>, ScrollRect> action = (UmaContainerSliderPrefab, target, targetMorph, TargetList) =>
        {
            foreach (FacialMorph morph in targetMorph)
            {
                if (morph is FacialOtherMorph extraMorph)
                {
                    foreach (var prop in extraMorph.BindProperties)
                    {
                        var container = Instantiate(UmaContainerSliderPrefab, TargetList.content).GetComponent<UmaUIContainer>();
                        container.Name = $"{morph.name}({prop.Type})";
                        container.Slider.value = prop.Value;
                        switch (prop.Type)
                        {
                            case BindProperty.BindType.Shader:
                            case BindProperty.BindType.Texture:
                                container.Slider.maxValue = 1;
                                container.Slider.minValue = 0;
                                break;
                            case BindProperty.BindType.Select:
                                container.Slider.wholeNumbers = true;
                                container.Slider.maxValue = prop.BindPrefabs.Count - 1;
                                container.Slider.minValue = 0;
                                break;
                            case BindProperty.BindType.EyeSelect:
                                container.Slider.wholeNumbers = true;
                                container.Slider.maxValue = prop.BindPrefabs.Count / 2 - 1;
                                container.Slider.minValue = 0;
                                break;
                            case BindProperty.BindType.Enable:
                            case BindProperty.BindType.TearSelect:
                            case BindProperty.BindType.TearSide:
                                container.Slider.wholeNumbers = true;
                                container.Slider.maxValue = 1;
                                container.Slider.minValue = 0;
                                break;
                            case BindProperty.BindType.TearWeight:
                                container.Slider.maxValue = 1;
                                container.Slider.minValue = 0;
                                break;
                            case BindProperty.BindType.TearSpeed:
                                container.Slider.maxValue = 2;
                                container.Slider.minValue = 0;
                                break;
                        }
                        container.Slider.onValueChanged.AddListener((a) =>
                        {
                            target.ChangeMorphWeight(prop, a, morph);
                        });
                    }
                }
                else
                {
                    var container = Instantiate(UmaContainerSliderPrefab, TargetList.content).GetComponent<UmaUIContainer>();
                    container.Name = $"{morph.name}({morph.tag})";
                    container.Slider.value = morph.weight;
                    container.Slider.maxValue = 1;
                    container.Slider.minValue = morph.tag.Contains("Range") ? -1 : 0;
                    container.Slider.onValueChanged.AddListener((a) => { target.ChangeMorphWeight(morph, a); });
                }
            }
        };
        action(UmaContainerSliderPrefab, target, target.EarMorphs, EarList);
        action(UmaContainerSliderPrefab, target, target.EyeBrowMorphs, EyeBrowList);
        action(UmaContainerSliderPrefab, target, target.EyeMorphs, EyeList);
        action(UmaContainerSliderPrefab, target, target.MouthMorphs, MouthList);
        action(UmaContainerSliderPrefab, target, targetMorph, OtherList);
    }



    //修改(Mini角色表情滑条修复)
    public void LoadFacialPanelsMini(Material Eye, Material MayuL, Material MayuR, Material Mouth)
    {
        currentFaceDrivenKeyTarget = null;
        foreach (UmaUIContainer ui in FacialList.GetComponentsInChildren<UmaUIContainer>(true))
        {
            Destroy(ui.gameObject);
        }

        var action = new Action<ScrollRect, string, Material, int>((list, name, mat, type) =>
        {
            if (mat == null) return;
            var container = Instantiate(UmaContainerSliderPrefab, list.content).GetComponent<UmaUIContainer>();
            container.Name = name;
            container.Slider.wholeNumbers = true;
            container.Slider.value = 0;

            if (type == 0)
                container.Slider.maxValue = 18;
            else if (type == 1)
                container.Slider.maxValue = 14;
            else if (type == 2)
                container.Slider.maxValue = 14;
            else if (type == 3)
                container.Slider.maxValue = 8;

            container.Slider.minValue = 0;
            container.Slider.onValueChanged.AddListener((a) =>
            {
                var val = Convert.ToInt32(a);
                if (type == 0)
                {
                    mat.mainTextureOffset = new Vector2(0.25f * (val % 4), -0.125f * (val / 4));
                }
                else if (type == 1)
                {
                    var vector = mat.GetVector("_UVOffset");
                    mat.SetVector("_UVOffset", new Vector4(0.25f * (val % 4), -0.125f * (val / 4), vector.z, vector.w));
                }
                else if (type == 2)
                {
                    var vector = mat.GetVector("_UVOffset");
                    mat.SetVector("_UVOffset", new Vector4(vector.x, vector.y, 0.25f * (val % 4), -0.125f * (val / 4)));
                }
                else if (type == 3)
                {
                    mat.mainTextureOffset = new Vector2(0.25f * (val % 4), -0.25f * (val / 4));
                }
            });
        });

        action(EyeList, "Eye_L_Select", Eye, 2);
        action(EyeList, "Eye_R_Select", Eye, 1);
        action(MouthList, "Mouth_Select", Mouth, 0);
        action(EyeBrowList, "Mayu_L_Select", MayuL, 3);
        action(EyeBrowList, "Mayu_R_Select", MayuR, 3);
    }



    public void UpdateFacialPanels()
    {
        if (currentFaceDrivenKeyTarget)
            LoadFacialPanels(currentFaceDrivenKeyTarget);
    }

    public void LoadEmotionPanels(FaceEmotionKeyTarget target)
    {
        if (EmotionList)
        foreach (UmaUIContainer ui in EmotionList.content.GetComponentsInChildren<UmaUIContainer>())
        {
            Destroy(ui.gameObject);
        }

        if (target == null) return;

        foreach (var emotion in target.FaceEmotionKey)
        {
            if (emotion.label == "Base")
            {
                continue;
            }
            var container = Instantiate(UmaContainerSliderPrefab, EmotionList.content).GetComponent<UmaUIContainer>();
            container.Name = emotion.label;
            container.Slider.value = emotion.weight;
            container.Slider.maxValue = 1;
            container.Slider.minValue = 0;
            container.Slider.onValueChanged.AddListener((a) => { target.ChangeEmotionWeight(emotion, a); });
        }
    }

    public void LoadLivePanels()
    {
        Action<LiveEntry, GameObject, ScrollRect, UnityAction> createContainer = (live, containerPrefab, parent, onClickAction) =>
        {
            var container = Instantiate(containerPrefab, parent.content).GetComponent<UmaUIContainer>();
            container.Name = " " + live.MusicId + " " + live.SongName;
            container.Image.sprite = live.Icon;
            container.Image.enabled = container.Image.sprite;
            container.Button.onClick.AddListener(() =>
            {
                HighlightChildImage(parent.content, container);
                onClickAction.Invoke();
            });
        };

        foreach (var live in Main.Lives.OrderBy(c => c.MusicId))
        {
            createContainer(live, UmaContainerLivePrefab, LiveList, () => ShowLiveSelectPanel(live));
            createContainer(live, UmaContainerLivePrefab, LiveSoundList, () => ListLiveSounds(live.MusicId));
        }
    }

    public void LoadNormalSoundPanels()
    {
        NormalSoundCtrl.Clear();
        var pageentrys = new List<PageManager.Entry>();
        foreach (var entry in Main.AbSounds.Where(a => (!a.Name.Contains("live")) && a.Name.EndsWith("awb")))
        {
            var pageentry = new PageManager.Entry();
            pageentry.Name = Path.GetFileNameWithoutExtension(entry.Name);
            pageentry.OnClick = (container) =>
            {
                HighlightChildImage(NormalSoundList.content, container);
                ListNormalSubSounds(entry);
            };
            pageentrys.Add(pageentry);
        }
        NormalSoundCtrl.Initialize(pageentrys, NormalSoundList);
    }

    public void LoadPropPanel()
    {
        var pageentrys = new List<PageManager.Entry>();

        //Tweak
        foreach (var prop in Main.AbList.Where(a => (a.Key.Contains("pfb_toon_prop") || a.Key.Contains("pfb_chr_prop")) && !a.Key.Contains("clothes"))
            .OrderBy(a => a.Key.Contains("pfb_toon_prop") ? 0 : 1)
            .ThenBy(a => a.Key))

        {
            var pageentry = new PageManager.Entry();
            pageentry.Name = Path.GetFileName(prop.Key);
            pageentry.OnClick = (container) =>
            {
                HighlightChildImage(PropList.content, container);
                Builder.LoadProp(prop.Value);
            };
            pageentrys.Add(pageentry);
        }
        PropPageCtrl.Initialize(pageentrys, PropList);
    }

    public void LoadMapPanel()
    {
        if (!SceneCatalog.TryBuild(Main.AbList.Values, out var scenes, out string error))
        {
            Debug.LogWarning("[Scenes] " + error);
            return;
        }

        var pageentrys = new List<PageManager.Entry>();
        foreach (var scene in scenes)
        {
            var pageentry = new PageManager.Entry();
            pageentry.Name = scene.DisplayName;
            pageentry.FontSize = 19;
            pageentry.OnClick = (container) =>
            {
                HighlightChildImage(SceneList.content, container);
                Builder.LoadSceneProp(scene.Asset);
            };
            pageentrys.Add(pageentry);
        }
        ScenePageCtrl.Initialize(pageentrys, SceneList);
        if (Scenes) Scenes.SetCatalogCount(scenes.Count);
    }

    public void PlayLive()
    {
        if (currentLive == null) return;
        var selectors = LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>();
        if (LiveMode == 1)
        {
            try
            {
                LiveReferenceRosterResult reference = currentNativeReference;
                if (reference != null && (selectors.Length != reference.Members.Count
                    || selectors.Where((selector, i) => !LiveNativeRosterUi.Matches(selector, reference.Members[i])).Any()))
                    throw new InvalidOperationException("The explicit reference no longer matches the visible cast. Apply the intended edit or reference again; it will not be replaced with random performers.");
                if (reference == null)
                {
                    var db = UmaDatabaseController.Instance;
                    reference = LiveNativeRosterUi.BuildOrdinary(currentLive.MusicId, currentLive.MemberCount,
                        selectors, currentRosterIncludesTheaterFixedMembers
                            ? (IReadOnlyList<System.Data.DataRow>)db.ReadLiveFixedMemberRows(currentLive.MusicId)
                            : Array.Empty<System.Data.DataRow>(),
                        NativeDisplayCharacters(), db.ReadLiveModelDataSource(Main.AbList), Main.Characters,
                        (min, max) => UnityEngine.Random.Range(min, max));
                }
                var viewerQuality = LiveNativeViewerQuality.Create(new Vector2Int(Screen.width, Screen.height),
                    currentLive.AuthoredSettings.ScreenMode == 1);
                StartNativeLive(currentLive, reference, currentInitialSheetVariation, currentSongPartVariation,
                    viewerQuality.Context, viewerQuality.DisplayMode);
            }
            catch (Exception exception) { ReportNativeRosterFailure(exception); }
            return;
        }
        // Reduced mode stays separate. Full ordinary selections above use the same upstream
        // empty-slot policy, then the exact native roster/resource/rendering startup.
        PoseManager.SetPoseMode(false);
        LiveTime = true;
        ModelSettings.SetEyeTrackingEnable(false);
        var reducedQuality = LiveNativeViewerQuality.Create(new Vector2Int(Screen.width, Screen.height),
            currentLive.AuthoredSettings.ScreenMode == 1);
        Builder.LoadLive(currentLive, new List<LiveCharacterSelect>(selectors),
            nativeQuality: reducedQuality.Context, nativeDisplayMode: reducedQuality.DisplayMode);
        LiveSelectPannel.SetActive(false);
    }

    IReadOnlyList<CharaEntry> NativeDisplayCharacters()
        => Main.Characters.Concat(Main.MobCharacters).ToArray();

    LiveReferenceRosterResult ReadNativeRoster(LiveReferenceRosterRequest request)
    {
        if (request == null) throw new ArgumentNullException(nameof(request));
        var db = UmaDatabaseController.Instance;
        return LiveReferenceRoster.BuildNativeRoster(request, db.ReadLiveReferenceRosterRows(request),
            request.Source == LiveReferenceRosterSource.Story ? (IReadOnlyList<System.Data.DataRow>)Array.Empty<System.Data.DataRow>()
                : db.ReadLiveFixedMemberRows(request.MusicId), NativeDisplayCharacters(),
            db.ReadLiveModelDataSource(Main.AbList));
    }

    // Preserve SQLite's original type/result/message/stack, without dumping a connection
    // string, exception Data, key material or unrelated inner exception objects.
    static string NativeRosterFailureDetail(Exception exception)
    {
        if (exception == null) throw new ArgumentNullException(nameof(exception));
        if (exception is Mono.Data.Sqlite.SqliteException sqlite)
            return sqlite.GetType().FullName + " (SQLite " + (int)sqlite.ErrorCode + ")\n"
                + sqlite.Message + (string.IsNullOrEmpty(sqlite.StackTrace) ? "" : "\n" + sqlite.StackTrace);
        return exception.Message;
    }

    void ReportNativeRosterFailure(Exception exception) => ReportNativeRosterFailure(NativeRosterFailureDetail(exception));

    void ReportNativeRosterFailure(string message)
    {
        string diagnostic = "[LiveReference] Selection retained; no substitute cast, costume or voice will be loaded.\n" + message;
        Debug.LogWarning(diagnostic);
        ShowMessage(diagnostic, UIMessageType.Warning);
    }

    bool StartNativeLive(LiveEntry entry, LiveReferenceRosterResult reference, int initialSheetVariation,
        int songPartVariationId, LiveNativeQualityContext nativeQuality = null,
        LiveNativeFrameBufferPresentation.DisplayMode? nativeDisplayMode = null)
    {
        if (!reference.Success) { ReportNativeRosterFailure(string.Join("\n", reference.Errors)); return false; }
        if (reference.Request.MusicId != entry.MusicId || reference.Members.Count != entry.MemberCount)
            throw new InvalidOperationException("Native roster does not match the selected live's authored member count.");
        if (ModelSettings.IsHeadFix)
            throw new InvalidOperationException("Head lock would change the explicit native cast. Disable it before loading this live.");
        // Builder snapshots every ActorPlan synchronously before preload. These selector-shaped
        // adapters are NOT the source UI and are discarded once that snapshot is accepted.
        var holder = new GameObject("PendingNativeLiveRoster");
        try
        {
            var roster = new List<LiveCharacterSelect>(reference.Members.Count);
            foreach (var member in reference.Members)
            {
                var selector = holder.AddComponent<LiveCharacterSelect>();
                selector.SetReference(member);
                roster.Add(selector);
            }
            // Ordinary Play supplies BOTH viewer-quality fields, independent of the cast source.
            // Programmatic reference playback leaves them absent for Builder's strict saved read.
            Builder.LoadLive(entry, roster, requireExactRoster: true,
                initialSheetVariation: initialSheetVariation, songPartVariationId: songPartVariationId,
                nativeQuality: nativeQuality, nativeDisplayMode: nativeDisplayMode);
            currentLive = entry;
            PoseManager.SetPoseMode(false);
            LiveTime = true;
            ModelSettings.SetEyeTrackingEnable(false);
            if (LiveSelectPannel) LiveSelectPannel.SetActive(false);
            return true;
        }
        finally { Destroy(holder); }
    }

    // Explicit requests are also the diagnostic/story entry point. A recommendation is
    // never evidence of an official capture cast; failures remain selectable and visible.
    public bool PlayLiveReference(LiveReferenceRosterRequest request, int initialSheetVariation = 0,
        int songPartVariationId = 0)
    {
        try
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var entry = Main.Lives.SingleOrDefault(live => live.MusicId == request.MusicId);
            if (entry == null) throw new InvalidOperationException("Live " + request.MusicId + " is not in the loaded catalog.");
            if (request.ExpectedMemberCount != entry.MemberCount)
                throw new InvalidOperationException("Requested actor count differs from raw live_data.");
            return StartNativeLive(entry, ReadNativeRoster(request), initialSheetVariation, songPartVariationId);
        }
        catch (Exception exception) { ReportNativeRosterFailure(exception); return false; }
    }

    // DEBUG: load a live by music id with a deterministic, cached roster (no UI),
    // mirroring PlayLive. Driven by UmaViewerMain.DebugAutoLoadMusicId.
    public void DebugAutoLoadLive(int musicId)
    {
        // Single-flight guard: if a live load is already in progress, don't stack a second roster. The roster
        // objects (AutoLiveSelect_*) are DontDestroyOnLoad, so a repeated trigger (e.g. an accidental manual
        // call on top of the auto-load) would accumulate duplicate performers and wedge the async loader/scene
        // transition. They're destroyed on play-mode exit, so a fresh Play re-allows the load.
        if (GameObject.Find("AutoLiveSelect_0") != null)
        {
            Debug.LogWarning("[Props] auto-load: a live load is already in progress (roster exists) — skipping duplicate trigger.");
            return;
        }
        var entry = Main.Lives.FirstOrDefault(l => l.MusicId == musicId);
        if (entry == null)
        {
            Debug.LogWarning($"[Props] auto-load: live {musicId} not found (Lives count={Main.Lives.Count})");
            return;
        }
        currentLive = entry;
        LiveMode = 1;

        if (ModelSettings.IsHeadFix && Builder.CurrentHead != null)
        {
            Debug.LogError("[LiveReference] Head lock would change the reference cast. Disable head lock before loading a reference live.");
            return;
        }
        LiveReferenceRosterResult reference;
        try
        {
            var db = UmaDatabaseController.Instance;
            var request = LiveReferenceRosterRequest.Recommended(entry.MusicId, entry.MemberCount);
            reference = ReadNativeRoster(request);
        }
        catch (Exception exception)
        {
            Debug.LogError("[LiveReference] Could not read the authored roster: " + exception.Message);
            return;
        }
        if (!reference.Success)
        {
            Debug.LogError("[LiveReference] No substitute cast or costume will be loaded:\n"
                + string.Join("\n", reference.Errors));
            return;
        }

        // Recommendations are an explicit reference setup, not the cast of an arbitrary game capture.
        // All members/assets are validated before any cross-scene roster objects are created.
        var roster = new List<LiveCharacterSelect>();
        foreach (var member in reference.Members)
        {
            var go = new GameObject($"AutoLiveSelect_{member.Index}");
            UnityEngine.Object.DontDestroyOnLoad(go);
            var sel = go.AddComponent<LiveCharacterSelect>();
            sel.SetReference(member);
            roster.Add(sel);
        }

        Debug.Log($"[LiveReference] Loading recommended live {musicId} ({entry.SongName}), {roster.Count} authored members.");
        PoseManager.SetPoseMode(false);
        LiveTime = true;
        ModelSettings.SetEyeTrackingEnable(false);
        Builder.LoadLive(entry, roster, requireExactRoster: true);
        if (LiveSelectPannel) LiveSelectPannel.SetActive(false);
    }

    internal void OpenCustomLive(LiveEntry entry, int slot, string id)
    {
        if (!Main.Lives.Contains(entry) || slot < 1 || slot > entry.MemberCount)
            throw new ArgumentException("Select a valid song and role.");
        var catalog = OfflineLiveVisual.LocalCatalog();
        var profile = catalog.Models(entry.MusicId).Single(row => row.model == id);
        OfflineAvatarPose.ValidateTarget(OfflineLiveVisual.LoadPrefab(profile).transform, profile);
        catalog.Choose(slot, entry.MusicId, profile);
        LiveSelectPannel.transform.Find("LiveMode").GetComponent<Dropdown>().SetValueWithoutNotify(1);
        LiveMode = 1;
        ShowLiveSelectPanel(entry);
        CustomModels.gameObject.SetActive(false);
    }

    void ShowLiveSelectPanel(LiveEntry entry)
    {
        SaveNativeSelectionDraft();
        currentSelectionIsNative = LiveMode == 1;
        currentNativeReference = null;
        currentInitialSheetVariation = currentSongPartVariation = 0;
        currentRosterIncludesTheaterFixedMembers = true;
        LiveSelectPannel.SetActive(true);
        // Preview remains a legacy, user-requested browser action; it is not roster/audio
        // validation and is not used by PlayLiveReference's exact local sound route.
        Builder.loadLivePreviewSound(entry.MusicId);
        for (int i = LiveSelectList.content.childCount - 1; i >= 0; i--)
        {
            var previous = LiveSelectList.content.GetChild(i).gameObject;
            previous.SetActive(false); // Deferred Destroy must not duplicate this frame's cast.
            Destroy(previous);
        }

        if(LiveMode == 1)
        {
            currentLive = entry;
            LiveSelectImage.sprite = entry.Icon;
            LiveSelectInfoText.text = $"{entry.SongName}\nMembers Count: {entry.MemberCount}";
            for (int i = 0; i < entry.MemberCount; i++)
            {
                var chara = Instantiate(LiveSelectPrefab, LiveSelectList.content).GetComponent<LiveCharacterSelect>();
                chara.IndexText.text = (i + 1).ToString();
                chara.GetComponent<Button>().onClick.AddListener(() =>
                {
                    chara.SelectChara(this);
                    foreach (var t in LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>())
                    {
                        t.GetComponentInChildren<Text>().color = (t == chara ? Color.green : Color.black);
                    }
                });
            }
        }
        else if(LiveMode == 0)
        {
            currentLive = entry;
            LiveSelectImage.sprite = entry.Icon;

            int mainCount = 0;
            foreach (var motion in Main.AbMotions.Where(a => a.Name.StartsWith($"3d/motion/live/body/son{entry.MusicId}") && Path.GetFileName(a.Name).Split('_').Length == 4))
            {
                mainCount += 1;
            }

            LiveSelectInfoText.text = $"{entry.SongName}\nMain Members Count: {mainCount}";
            for (int i = 0; i < mainCount; i++)
            {
                var chara = Instantiate(LiveSelectPrefab, LiveSelectList.content).GetComponent<LiveCharacterSelect>();
                chara.IndexText.text = (i + 1).ToString();
                chara.GetComponent<Button>().onClick.AddListener(() =>
                {
                    chara.SelectChara(this);
                    foreach (var t in LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>())
                    {
                        t.GetComponentInChildren<Text>().color = (t == chara ? Color.white : Color.black);
                    }
                });
            }
        }
        ClearModelTab();
        if (LiveMode == 1)
        {
            InitializeNativeRosterPanel(entry);
            try { CreateModelTab(entry); }
            catch (Exception error)
            {
                ClearModelTab();
                Debug.LogWarning("Live model selection unavailable: " + error.Message);
            }
        }
    }

    void ClearModelTab()
    {
        if (modelDetails)
        {
            modelDetails.SetActive(false);
            Destroy(modelDetails);
            LiveSelectInfoText.enabled = true;
        }
        if (modelGrid) { modelGrid.SetActive(false); Destroy(modelGrid); }
        if (modelTab) { modelTab.gameObject.SetActive(false); Destroy(modelTab.gameObject); }
        if (castGroup) { castGroup.alpha = 1; castGroup.interactable = castGroup.blocksRaycasts = true; }
    }

    void CreateModelTab(LiveEntry entry)
    {
        var catalog = OfflineLiveVisual.LocalCatalog();
        var template = LiveSelectPannel.transform.Find("LiveMode")?.GetComponent<Dropdown>();
        if (!template) return;
        int song = entry.MusicId;
        var models = catalog.Models(song);
        foreach (var row in models) row.Validate();
        if (models.Count == 0) return;

        // Keep cast selectors active: Play and draft saving read them even on the Models tab.
        if (!castGroup) castGroup = LiveSelectList.gameObject.AddComponent<CanvasGroup>();
        var cast = (RectTransform)LiveSelectList.transform;
        modelGrid = new GameObject("LiveModels", typeof(RectTransform), typeof(GridLayoutGroup));
        modelGrid.layer = cast.gameObject.layer;
        var rect = (RectTransform)modelGrid.transform;
        rect.SetParent(cast.parent, false);
        rect.anchorMin = cast.anchorMin; rect.anchorMax = cast.anchorMax; rect.pivot = cast.pivot;
        rect.anchoredPosition = cast.anchoredPosition; rect.sizeDelta = cast.sizeDelta;
        var grid = modelGrid.GetComponent<GridLayoutGroup>();
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.cellSize = ((RectTransform)template.transform).sizeDelta;
        grid.spacing = Vector2.one * 8;
        modelGrid.SetActive(false);

        var inspect = CreateModelDetails(template, models, out var lighting);
        modelTab = CreateRecommendedCastButton(cast.parent, "Advanced");
        modelTab.name = "LiveModelsTab";
        var tab = (RectTransform)modelTab.transform;
        tab.sizeDelta = grid.cellSize;
        tab.anchoredPosition = Vector2.Scale(((RectTransform)template.transform).anchoredPosition, new Vector2(-1, 1));
        var label = modelTab.GetComponentInChildren<Text>(true);
        label.resizeTextForBestFit = true;
        var controls = new List<Dropdown>();
        void Refresh()
        {
            int changed = 0;
            for (int i = 0; i < controls.Count; i++)
            {
                var selected = catalog.Select(i + 1, song);
                int value = selected == null ? 0 : models.FindIndex(m => m.model == selected.model) + 1;
                controls[i].SetValueWithoutNotify(value);
                if (value != 0) changed++;
            }
            label.text = modelGrid.activeSelf ? "Close advanced" : $"Advanced ({changed})";
        }
        modelTab.onClick.AddListener(() =>
        {
            bool show = !modelGrid.activeSelf;
            castGroup.alpha = show ? 0 : 1;
            castGroup.interactable = castGroup.blocksRaycasts = !show;
            LiveSelectInfoText.enabled = !show;
            modelDetails.SetActive(show);
            modelGrid.SetActive(show);
            Refresh();
        });
        var names = new[] { "Native" }.Concat(models.Select(m => m.model.Replace('_', ' '))).ToArray();
        for (int i = 1; i <= entry.MemberCount; i++)
        {
            int slot = i;
            var dropdown = Instantiate(template, rect);
            dropdown.name = "ModelSlot" + slot;
            dropdown.onValueChanged = new Dropdown.DropdownEvent(); // Never invoke the cloned mode switch.
            dropdown.ClearOptions();
            dropdown.AddOptions(names.Select(name => $"{slot:00}  {name}").ToList());
            dropdown.captionText.resizeTextForBestFit = dropdown.itemText.resizeTextForBestFit = true;
            dropdown.onValueChanged.AddListener(value =>
            {
                catalog.Choose(slot, song, value == 0 ? null : models[value - 1]);
                if (value > 0) inspect.value = value - 1;
            });
            controls.Add(dropdown);
        }
        var native = CreateRecommendedCastButton(rect, "All native");
        native.name = "NativeModels";
        native.onClick.AddListener(() =>
        {
            for (int i = 1; i <= controls.Count; i++) catalog.Choose(i, song, null);
            Refresh();
        });
        var reset = CreateRecommendedCastButton(rect, "Reset models");
        reset.name = "ResetModels";
        reset.onClick.AddListener(() => { catalog.ResetSong(song); Refresh(); });
        var tint = Instantiate(template, lighting);
        tint.name = "CustomStageTint";
        tint.onValueChanged = new Dropdown.DropdownEvent();
        tint.ClearOptions();
        tint.AddOptions(new List<string> { "Tint: 0%", "Tint: 25%", "Tint: 50%", "Tint: 75%", "Tint: 100%" });
        tint.SetValueWithoutNotify(Mathf.RoundToInt(OfflineLiveVisual.StageTint * 4));
        tint.onValueChanged.AddListener(value => OfflineLiveVisual.StageTint = value / 4f);
        var shadows = CreateRecommendedCastButton(lighting, "");
        shadows.name = "CustomShadows";
        var shadowLabel = shadows.GetComponentInChildren<Text>(true);
        shadowLabel.resizeTextForBestFit = true;
        void ShowShadows() => shadowLabel.text = OfflineLiveVisual.Shadows ? "Shadows: On" : "Shadows: Off";
        shadows.onClick.AddListener(() => { OfflineLiveVisual.Shadows = !OfflineLiveVisual.Shadows; ShowShadows(); });
        ShowShadows();
        Refresh();
    }

    Dropdown CreateModelDetails(Dropdown template, List<OfflineSlot> models, out RectTransform lighting)
    {
        var font = UmaViewerPanelStyle.ResolveFont(this);
        var info = LiveSelectInfoText.rectTransform;
        var panel = UmaViewerPanelStyle.CreateRect("LiveAdvanced", info.parent);
        panel.anchorMin = info.anchorMin; panel.anchorMax = info.anchorMax; panel.pivot = info.pivot;
        panel.anchoredPosition = info.anchoredPosition; panel.sizeDelta = info.sizeDelta;
        modelDetails = panel.gameObject;
        modelDetails.SetActive(false);
        var sources = UmaViewerPanelStyle.CreateRect("Sources", panel);
        UmaViewerPanelStyle.Stretch(sources, 0, 42);
        lighting = UmaViewerPanelStyle.CreateRect("Lighting", panel);
        UmaViewerPanelStyle.Stretch(lighting, 0, 42);
        var layout = lighting.gameObject.AddComponent<GridLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.cellSize = new Vector2(204, 44);
        layout.spacing = Vector2.one * 8;
        var modelsTab = UmaViewerPanelStyle.CreateTabButton("Models", panel, "Models", font, null, true, 17);
        var lightTab = UmaViewerPanelStyle.CreateTabButton("Shading", panel, "Shading", font, null, false, 17);
        Place(modelsTab, 0, 0, 221);
        Place(lightTab, 229, 0, 221);
        void ShowModels(bool show)
        {
            sources.gameObject.SetActive(show);
            layout.gameObject.SetActive(!show);
            UmaViewerPanelStyle.SetTabState(modelsTab, show);
            UmaViewerPanelStyle.SetTabState(lightTab, !show);
        }
        modelsTab.onClick.AddListener(() => ShowModels(true));
        lightTab.onClick.AddListener(() => ShowModels(false));
        ShowModels(true);

        var inspect = Instantiate(template, sources);
        inspect.name = "Model";
        inspect.onValueChanged = new Dropdown.DropdownEvent();
        inspect.ClearOptions();
        inspect.AddOptions(models.Select(row => row.model.Replace('_', ' ')).ToList());
        inspect.captionText.resizeTextForBestFit = inspect.itemText.resizeTextForBestFit = true;
        Place(inspect, 0, 0, 330);
        var game = Field("GameName", "Game name", 46, 344);
        var path = Field("GamePath", "Game path", 92, 254);
        var save = UmaViewerPanelStyle.CreateActionButton("SaveSource", sources, "Save", font, null, 15);
        var message = save.GetComponentInChildren<Text>();
        Place(save, 338, 0, 112);
        var browse = UmaViewerPanelStyle.CreateActionButton("Browse", sources, "Browse", font, null, 14);
        Place(browse, 360, 92, 90);
        bool LocalFolder(string folder) => Path.IsPathFullyQualified(folder) &&
            !folder.Replace('\\', '/').StartsWith("//", StringComparison.Ordinal) && Directory.Exists(folder);
#if UNITY_EDITOR || UNITY_STANDALONE
        browse.onClick.AddListener(() =>
        {
            var start = LocalFolder(path.text) ? path.text : Application.dataPath;
            var folders = SFB.StandaloneFileBrowser.OpenFolderPanel("Select game or export folder", start, false);
            if (folders != null && folders.Length > 0 && !string.IsNullOrEmpty(folders[0])) path.text = folders[0];
        });
#else
        browse.interactable = false;
#endif
        void Load(int index)
        {
            var source = CustomModelsPanel.Source.Read(models[index]);
            game.SetTextWithoutNotify(source.gameName ?? "");
            path.SetTextWithoutNotify(source.gamePath ?? "");
            message.text = "Save";
        }
        game.onValueChanged.AddListener(_ => message.text = "Save");
        path.onValueChanged.AddListener(_ => message.text = "Save");
        inspect.onValueChanged.AddListener(Load);
        save.onClick.AddListener(() =>
        {
            string folder = path.text.Trim();
            if (folder.Length != 0 && !LocalFolder(folder))
            {
                message.text = "Invalid path";
                return;
            }
            try
            {
                new CustomModelsPanel.Source { gameName = game.text.Trim(), gamePath = folder }.Save(models[inspect.value]);
                message.text = "Saved";
            }
            catch (PlayerPrefsException) { message.text = "Save failed"; }
        });
        Load(inspect.value);
        return inspect;

        InputField Field(string id, string caption, float y, float width)
        {
            var label = UmaViewerPanelStyle.CreateLabel(id + "Label", sources, caption, font, 15, TextAnchor.MiddleLeft, UmaViewerPanelStyle.TextPrimary);
            Place(label, 0, y, 100);
            var input = UmaViewerPanelStyle.CreateSearchInput(this, sources, id, caption, font);
            input.contentType = InputField.ContentType.Standard;
            input.lineType = InputField.LineType.SingleLine;
            input.characterLimit = id == "GameName" ? 96 : 1024;
            input.textComponent.supportRichText = false;
            Place(input, 106, y, width);
            return input;
        }

        void Place(Component control, float x, float y, float width)
        {
            var rect = (RectTransform)control.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, 38);
        }
    }

    void SaveNativeSelectionDraft()
    {
        if (!currentSelectionIsNative || currentLive == null || !LiveSelectList || !LiveSelectList.content) return;
        var selectors = LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>();
        liveVariationDrafts[currentLive.MusicId] = new Vector2Int(currentInitialSheetVariation, currentSongPartVariation);
        liveFixedAppendDrafts[currentLive.MusicId] = currentRosterIncludesTheaterFixedMembers;
        liveSelectionDrafts[currentLive.MusicId] = selectors.Select((selector, i) =>
            selector.IsEmpty ? null : LiveCharacterLoad.FromSelection(i, selector, false)).ToList();
        if (currentNativeReference != null && selectors.Length == currentNativeReference.Members.Count
            && selectors.Select((selector, i) => LiveNativeRosterUi.Matches(selector, currentNativeReference.Members[i])).All(matches => matches))
            liveReferenceDrafts[currentLive.MusicId] = currentNativeReference;
        else liveReferenceDrafts.Remove(currentLive.MusicId);
    }

    void InitializeNativeRosterPanel(LiveEntry entry)
    {
        var selectors = LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>();
        if (liveSelectionDrafts.TryGetValue(entry.MusicId, out var draft) && draft.Count == selectors.Length)
        {
            liveReferenceDrafts.TryGetValue(entry.MusicId, out currentNativeReference);
            if (liveVariationDrafts.TryGetValue(entry.MusicId, out var variations))
            { currentInitialSheetVariation = variations.x; currentSongPartVariation = variations.y; }
            if (liveFixedAppendDrafts.TryGetValue(entry.MusicId, out bool appendFixed))
                currentRosterIncludesTheaterFixedMembers = appendFixed;
            for (int i = 0; i < selectors.Length; i++)
            {
                var saved = draft[i];
                if (saved == null) continue;
                if (saved.ActorPlan != null && currentNativeReference != null)
                    selectors[i].SetReference(currentNativeReference.Members[i]);
                else if (saved.ActorPlan != null) selectors[i].SetNative(saved.CharaEntry, saved.ActorPlan);
                else
                {
                    selectors[i].CharaEntry = saved.CharaEntry;
                    selectors[i].CostumeId = saved.CostumeId;
                    selectors[i].HeadCostumeId = saved.HeadCostumeId;
                    selectors[i].OriginalDressId = saved.OriginalDressId;
                    selectors[i].BodyTextures = saved.BodyTextures;
                }
                RefreshNativeSelectorDisplay(selectors[i]);
            }
        }
        else
        {
            try
            {
                var db = UmaDatabaseController.Instance;
                var fixedRows = db.ReadLiveFixedMemberRows(entry.MusicId);
                if (fixedRows.Count > entry.MemberCount) throw new InvalidOperationException("Native fixed-member count exceeds the live actor count.");
                if (fixedRows.Count != 0)
                {
                    var fixedRoster = LiveReferenceRoster.BuildNativeRoster(
                        LiveReferenceRosterRequest.FreeChoice(entry.MusicId, fixedRows.Count, "Native fixed append preview",
                            Array.Empty<LiveReferenceRosterSnapshotMember>()), Array.Empty<System.Data.DataRow>(), fixedRows,
                        NativeDisplayCharacters(), db.ReadLiveModelDataSource(Main.AbList));
                    if (!fixedRoster.Success) throw new InvalidOperationException(string.Join("\n", fixedRoster.Errors));
                    for (int i = 0; i < fixedRoster.Members.Count; i++)
                    {
                        var selector = selectors[selectors.Length - fixedRoster.Members.Count + i];
                        selector.SetReference(fixedRoster.Members[i]);
                        RefreshNativeSelectorDisplay(selector);
                    }
                }
            }
            catch (Exception exception) { ReportNativeRosterFailure(exception); }
        }
        // Recommendation is an explicit button, not a default that overwrites user selections.
        // It stays visible for every catalog live (no song whitelist), but is disabled when the
        // authored recommendation cannot be built, e.g. no live_recommend_formation rows.
        var recommendedRequest = LiveReferenceRosterRequest.Recommended(entry.MusicId, entry.MemberCount);
        string recommendedUnavailable = null;
        try
        {
            var reference = ReadNativeRoster(recommendedRequest);
            if (!reference.Success) recommendedUnavailable = string.Join("\n", reference.Errors);
        }
        catch (Exception exception) { recommendedUnavailable = NativeRosterFailureDetail(exception); }
        var recommended = CreateRecommendedCastButton(LiveSelectList.content, "Use recommended cast");
        recommended.interactable = recommendedUnavailable == null;
        if (recommendedUnavailable == null)
            recommended.onClick.AddListener(() => ApplyLiveReferenceRoster(recommendedRequest));
        else
        {
            var label = recommended.GetComponentInChildren<Text>(true);
            if (label) label.color = new Color(label.color.r, label.color.g, label.color.b, label.color.a * 0.5f);
            Debug.Log($"[LiveReference] Recommended cast unavailable for live {entry.MusicId}: {recommendedUnavailable}");
        }
    }

    // Same sliced sprite, tint transition and label as the panel's own Play action, rather than
    // the translucent generic list row. Falls back to the old row if the scene lacks the template.
    Button CreateRecommendedCastButton(Transform parent, string text)
    {
        var template = LiveSelectPannel ? LiveSelectPannel.transform.Find("PlayButtton") : null;
        Button button;
        if (template && template.GetComponent<Button>())
        {
            var go = Instantiate(template.gameObject, parent);
            button = go.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent(); // Drop the cloned Play listeners.
            var label = go.GetComponentInChildren<Text>(true);
            if (label) label.text = text;
        }
        else
        {
            var container = Instantiate(UmaContainerPrefab, parent).GetComponent<UmaUIContainer>();
            container.Name = text;
            button = container.Button;
        }
        button.gameObject.name = "UseNativeRecommendedRoster";
        return button;
    }

    void RefreshNativeSelectorDisplay(LiveCharacterSelect selector)
    {
        if (selector.CharaImage)
        {
            selector.CharaImage.sprite = selector.CharaEntry?.Icon ? selector.CharaEntry.Icon : CharaIconDefault;
            selector.CharaImage.enabled = selector.CharaEntry != null;
        }
        if (selector.CostumeImage)
        {
            var costumeMatches = Main.Costumes.Where(value => value.Id == selector.OriginalDressId?.ToString()).ToArray();
            var costume = costumeMatches.Length == 1 ? costumeMatches[0] : null;
            selector.CostumeImage.sprite = costume?.Icon ? costume.Icon : CostumeIconDefault;
        }
        var button = selector.GetComponent<Button>();
        if (button) button.interactable = selector.ActorPlan?.Context.Selection.Source != LiveActorSource.Fixed;
    }

    public bool ApplyLiveReferenceRoster(LiveReferenceRosterRequest request, int initialSheetVariation = 0,
        int songPartVariationId = 0)
    {
        try
        {
            if (request == null || currentLive == null || request.MusicId != currentLive.MusicId
                || request.ExpectedMemberCount != currentLive.MemberCount || LiveMode != 1)
                throw new InvalidOperationException("Open the matching full live selection before applying an explicit reference roster.");
            var reference = ReadNativeRoster(request);
            if (!reference.Success) { ReportNativeRosterFailure(string.Join("\n", reference.Errors)); return false; }
            var selectors = LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>();
            if (selectors.Length != reference.Members.Count) throw new InvalidOperationException("The visible actor slots do not match this roster.");
            for (int i = 0; i < selectors.Length; i++)
            {
                selectors[i].SetReference(reference.Members[i]);
                RefreshNativeSelectorDisplay(selectors[i]);
            }
            CurrentSeletChara = null;
            currentNativeReference = reference;
            currentRosterIncludesTheaterFixedMembers = request.Source != LiveReferenceRosterSource.Story;
            currentSelectionIsNative = true;
            currentInitialSheetVariation = initialSheetVariation;
            currentSongPartVariation = songPartVariationId;
            LiveSelectInfoText.text = currentLive.SongName + "\n" + request.Source + " / " + reference.Members.Count
                + " actors. This is not evidence of an official capture's cast.";
            return true;
        }
        catch (Exception exception) { ReportNativeRosterFailure(exception); return false; }
    }

    void SetLivePrimarySelection(CharaEntry character, string costumeId, Sprite costumeIcon, string headCostumeId)
    {
        if (!CurrentSeletChara) return;
        if (LiveMode != 1)
        { CurrentSeletChara.SetValue(character, costumeId, costumeIcon, headCostumeId); return; }
        try
        {
            var data = UmaDatabaseController.Instance.ReadLiveModelDataSource(Main.AbList);
            var plan = LiveNativeRosterUi.ResolvePrimaryEdit(CurrentSeletChara, character, costumeId, headCostumeId, null, data);
            // Atomic commit after full native model resolution. Failure never erases the prior
            // reference's second dress/head/palette/vocal context or changes its source prefab.
            CurrentSeletChara.SetNative(character, plan);
            RefreshNativeSelectorDisplay(CurrentSeletChara);
            if (CurrentSeletChara.CostumeImage && costumeIcon) CurrentSeletChara.CostumeImage.sprite = costumeIcon;
            currentNativeReference = null;
        }
        catch (Exception exception) { ReportNativeRosterFailure(exception); }
    }

    void ListCostumes(CharaEntry chara, bool mini)
    {
        ScrollRect costumeList = mini ? MiniCostumeList : chara.IsMob ? MobCostumeList : CostumeList;
        for (int i = costumeList.content.childCount - 1; i >= 0; i--)
        {
            Destroy(costumeList.content.GetChild(i).gameObject);
        }

        Action<CharaEntry> action = delegate (CharaEntry achara)
        {
            string nameVar = mini ? $"pfb_mbdy{achara.Id}" : $"pfb_bdy{achara.Id}";
            string bodyPath = mini ? UmaDatabaseController.MiniBodyPath : UmaDatabaseController.BodyPath;
            foreach (var entry in Main.AbChara.Where(a => a.Name.StartsWith(bodyPath) && !a.Name.Contains("clothes") && a.Name.Contains(nameVar)))
            {
                var container = Instantiate(UmaContainerCostumePrefab, costumeList.content).GetComponent<UmaUIContainer>();
                string[] split = entry.Name.Split('_');
                string costumeId = split[split.Length - 1];
                var dressdata = Main.Costumes.FirstOrDefault(a => (a.CharaId == achara.Id && a.BodyTypeSub == int.Parse(costumeId)));
                container.Name = container.name = GetCostumeName(costumeId, (dressdata == null ? costumeId : dressdata.DressName));
                container.Image.sprite = (dressdata == null ? CostumeIconDefault : dressdata.Icon);
                container.Image.enabled = true;
                container.Id = costumeId;
                container.Button.onClick.AddListener(() =>
                {
                    if (LiveSelectPannel.activeInHierarchy && CurrentSeletChara)
                    {
                        SetLivePrimarySelection(achara, costumeId, container.Image.sprite, CurrentHeadCostumeId);
                    }
                    else
                    {
                        HighlightChildImage(costumeList.content, container);
                        var list = new List<UmaDatabaseEntry>();
                        list.AddRange(Main.AbChara.Where(a => a.Name.StartsWith(UmaDatabaseController.BodyPath) && a.Name.Contains(chara.Id.ToString())));
                        list.AddRange(Main.AbChara.Where(a => a.Name.StartsWith(UmaDatabaseController.HeadPath) && a.Name.Contains(chara.Id.ToString())));
                        var tail_path = getCharaTailPath(chara);
                        if (!string.IsNullOrEmpty(tail_path))
                        {
                            list.AddRange(Main.AbChara.Where(a => a.Name.StartsWith(tail_path)));
                        }
                        list.Add(Main.AbList["3d/animator/drivenkeylocator"]);
                        list.Add(Main.AbList[$"3d/motion/event/body/chara/chr{achara.Id}_00/anm_eve_chr{achara.Id}_00_idle01_loop"]);

                        Builder.UnloadUma();
                        //UmaAssetManager.UnloadAllBundle(true);
                        UmaAssetManager.PreLoadAndRun(list , delegate {
                            StartCoroutine(Builder.LoadUma(achara, costumeId, mini, CurrentHeadCostumeId));
                        });
                        //StartCoroutine(Builder.LoadUma(achara, costumeId, mini));
                    }
                });
            }
        };

        if (!chara.IsMob)
        {
            action.Invoke(chara);
        }

        //Common costumes
        List<string> costumes = new List<string>();
        var nameVar = mini ? "pfb_mbdy0" : $"pfb_bdy0";
        string bodyPath = mini ? UmaDatabaseController.MiniBodyPath : UmaDatabaseController.BodyPath;
        foreach (var entry in Main.AbChara.Where(a => a.Name.StartsWith(bodyPath) && !a.Name.Contains("/clothes/") && a.Name.Contains(nameVar)))
        {
            string id = Path.GetFileName(entry.Name);
            string[] split = id.Split('_');
            if (split.Length < 4) continue; //prevents error for mini umas
            id = split[1].Substring(mini ? 4 : 3) + "_" + split[2] + "_" + split[3];
            if (!costumes.Contains(id))
            {
                costumes.Add(id);
                string costumeId = id;
                var container = Instantiate(UmaContainerCostumePrefab, costumeList.content).GetComponent<UmaUIContainer>();
                var data = costumeId.Split('_');
                var bodytype = int.Parse(data[0]);
                var bodysub = int.Parse(data[1]);

                var dressdata = Main.Costumes.FirstOrDefault(a => a.BodyType == bodytype && a.BodyTypeSub == bodysub);
                container.Name = container.name = GetCostumeName(id, (dressdata == null ? id : dressdata.DressName));
                container.Image.sprite = (dressdata == null ? CostumeIconDefault : dressdata.Icon);
                container.Image.enabled = true;
                container.Id = costumeId;
                container.Button.onClick.AddListener(() =>
                {
                    if (LiveSelectPannel.activeInHierarchy && CurrentSeletChara)
                    {
                        SetLivePrimarySelection(chara, costumeId, container.Image.sprite, CurrentHeadCostumeId);
                    }
                    else
                    {
                        HighlightChildImage(costumeList.content, container);
                        var list = new List<UmaDatabaseEntry>();
                        list.AddRange(Main.AbChara.Where(a => a.Name.StartsWith(UmaDatabaseController.BodyPath) && a.Name.Contains(chara.Id.ToString())));
                        list.AddRange(Main.AbChara.Where(a => a.Name.StartsWith(UmaDatabaseController.HeadPath) && a.Name.Contains(chara.Id.ToString())));
                        var tail_path = getCharaTailPath(chara);
                        if (!string.IsNullOrEmpty(tail_path))
                        {
                            list.AddRange(Main.AbChara.Where(a => a.Name.StartsWith(tail_path)));
                        }
                        list.Add(Main.AbList["3d/animator/drivenkeylocator"]);
                        var motion_path = $"3d/motion/event/body/chara/chr{chara.Id}_00/anm_eve_chr{chara.Id}_00_idle01_loop";
                        if (!chara.IsMob && !ModelSettings.IsHeadFix && Main.AbList.TryGetValue(motion_path, out var motion_entry))
                        {
                            list.Add(motion_entry);
                        }

                        Builder.UnloadUma();
                        //UmaAssetManager.UnloadAllBundle(true);
                        UmaAssetManager.PreLoadAndRun(list, delegate { StartCoroutine(Builder.LoadUma(chara, costumeId, mini, CurrentHeadCostumeId)); });
                        //StartCoroutine(Builder.LoadUma(achara, costumeId, mini));
                    }
                });
            }
        }

        if(!chara.IsMob && !mini)
        {
            for (int i = HeadCostumeList.content.childCount - 1; i >= 0; i--)
            {
                Destroy(HeadCostumeList.content.GetChild(i).gameObject);
            }
            CurrentHeadCostumeId = LiveSelectPannel.activeInHierarchy && CurrentSeletChara
                && CurrentSeletChara.CharaEntry?.Id == chara.Id ? CurrentSeletChara.HeadCostumeId : string.Empty;
            nameVar = $"/pfb_chr{chara.Id}_";
            foreach (var entry in Main.AbChara.Where(a => a.Name.StartsWith($"{UmaDatabaseController.HeadPath}chr{chara.Id}_") && !a.Name.Contains("clothes") && a.Name.Contains(nameVar)))
            {
                var container = Instantiate(UmaContainerCostumePrefab, HeadCostumeList.content).GetComponent<UmaUIContainer>();
                string[] split = entry.Name.Split('_');
                string head_costumeId = split[split.Length - 1];
                var dressdata = Main.Costumes.FirstOrDefault(a => (a.CharaId == chara.Id && a.BodyTypeSub == int.Parse(head_costumeId)));
                container.Name = container.name = GetCostumeName(head_costumeId, (dressdata == null ? head_costumeId : dressdata.DressName));
                container.Image.sprite = (dressdata == null ? CostumeIconDefault : dressdata.Icon);
                container.Image.enabled = true;
                container.Id = head_costumeId;
                container.Button.onClick.AddListener(() =>
                {
                    if (LiveSelectPannel.activeInHierarchy && CurrentSeletChara && LiveMode == 1)
                    {
                        if (CurrentSeletChara.CharaEntry == null || string.IsNullOrEmpty(CurrentSeletChara.CostumeId))
                        { ReportNativeRosterFailure("Select a primary costume explicitly before changing its head."); return; }
                        SetLivePrimarySelection(CurrentSeletChara.CharaEntry, CurrentSeletChara.CostumeId,
                            CurrentSeletChara.CostumeImage ? CurrentSeletChara.CostumeImage.sprite : null, head_costumeId);
                        CurrentHeadCostumeId = CurrentSeletChara.HeadCostumeId;
                        return;
                    }
                    CurrentHeadCostumeId = head_costumeId;
                    if (!LiveSelectPannel.activeInHierarchy || !CurrentSeletChara)
                    {
                        HighlightChildImage(HeadCostumeList.content, container);
                    }
                    bool hasBreak = false;
                    foreach (var t in CostumeList.GetComponentsInChildren<UmaUIContainer>())
                    {
                        if (t.ToggleImage.enabled)
                        {
                            hasBreak = true;
                            t.Button.onClick.Invoke();
                            break;
                        }
                        else if(CurrentSeletChara && CurrentSeletChara.CostumeId == t.Id)
                        {
                            hasBreak = true;
                            t.Button.onClick.Invoke();
                            break;
                        }
                    }
                    if (!hasBreak)
                    {
                        //if no costume selected, select first costume
                        if (CostumeList.content.childCount > 0)
                        {
                            CostumeList.content.GetChild(0).GetComponent<UmaUIContainer>().Button.onClick.Invoke();
                        }
                    }
                });
            }
        }
    }

    void ListLiveSounds(int songid)
    {
        for (int i = LiveCharaSoundList.content.childCount - 1; i >= 0; i--)
        {
            Destroy(LiveCharaSoundList.content.GetChild(i).gameObject);
        }
        string nameVar = $"snd_bgm_live_{songid}_chara";
        foreach (var entry in Main.AbSounds.Where(a => a.Name.Contains(nameVar) && a.Name.EndsWith("awb")))
        {
            var container = Instantiate(UmaContainerPrefab, LiveCharaSoundList.content).GetComponent<UmaUIContainer>();
            string[] split = Path.GetFileNameWithoutExtension(entry.Name).Split('_');
            string name = $"{split[split.Length - 2]} {getCharaName(split[split.Length - 2])}";
            container.Name = name;

            var icon = Main.Characters.Find(a => a.Id.ToString().Equals(split[split.Length - 2]));
            if (icon != null)
            {
                container.Image.sprite = icon.Icon;
                container.Image.enabled = true;
            }

            container.Button.onClick.AddListener(() =>
            {
                HighlightChildImage(LiveCharaSoundList.content, container);
                Builder.LoadLiveSound(songid, entry);
            });
        }

    }

    void ListNormalSubSounds(UmaDatabaseEntry awb)
    {
        for (int i = NormalSubSoundList.content.childCount - 1; i >= 0; i--)
        {
            Destroy(NormalSubSoundList.content.GetChild(i).gameObject);
        }

        var subSounds = UmaViewerBuilder.LoadAudio(awb);

        foreach (var sound in subSounds)
        {
            var container = Instantiate(UmaContainerPrefab, NormalSubSoundList.content).GetComponent<UmaUIContainer>();
            container.Name = $"Clip_{subSounds.IndexOf(sound)}";
            container.Button.onClick.AddListener(() =>
            {
                HighlightChildImage(NormalSubSoundList.content, container);
                Builder.SetLastAudio(awb, subSounds.IndexOf(sound));
                Builder.PlaySound(awb, subSounds.IndexOf(sound));
            });
        }
    }

    void ListAnimations(int umaId, bool mini)
    {
        ScrollRect animationList = mini ? MiniAnimationList : AnimationList;
        PageManager pageManager = mini ? MiniAnimationPageCtrl : AnimationPageCtrl;
        for (int i = animationList.content.childCount - 1; i >= 0; i--)
        {
            Destroy(animationList.content.GetChild(i).gameObject);
        }

        var filteredList = Main.AbMotions.Where(a => !a.Name.Contains($"mirror")
        && (mini ? a.Name.Contains($"mini") : !a.Name.Contains($"mini"))
        && !a.Name.Contains($"facial")
        && !a.Name.Contains($"_cam")
        && !a.Name.EndsWith($"_s")
        && !a.Name.EndsWith($"_e")
        );

        if (umaId == -1)
        {
            var pageentrys = new List<PageManager.Entry>();
            foreach (var entry in filteredList.Where(a =>
                ((a.Name.Contains($"/type0") || a.Name.Contains($"/type99") || a.Name.Contains($"anm_sty_"))
                    || ((a.Name.Contains("/outgame/") || a.Name.Contains("/set/"))
                        && a.Name.Contains("/body/")
                        && !a.Name.Contains("/chara/chr")
                        && !System.Text.RegularExpressions.Regex.IsMatch(a.Name, @"_chr\d{4}(?:_|$)")))
                && !a.Name.Contains($"/tail") && !a.Name.EndsWith($"_pos") && !a.Name.Contains($"prop") && !a.Name.EndsWith($"_pose") && !a.Name.Contains($"_defaultmotion")))
            {
                var pageentry = new PageManager.Entry();
                pageentry.Name = Path.GetFileName(entry.Name);
                pageentry.FontSize = 20;
                pageentry.OnClick = (container) =>
                {
                    HighlightChildImage(animationList.content, container);
                    TryLoadPreviewAnimation(entry);
                };
                pageentrys.Add(pageentry);
            }
            pageManager.Initialize(pageentrys, animationList);
        }
        else if (umaId == -2)
        {
            foreach (var entry in filteredList.Where(a => a.Name.Contains($"/tail")))
            {
                CreateAnimationSelectionPanel(entry, animationList.content);
            }
            pageManager.ResetCtrl();
        }
        else if (umaId == -3)
        {
            foreach (var entry in Main.AbMotions.Where(a => a.Name.Contains($"type00_ear") && !a.Name.EndsWith("driven") && !a.Name.Contains("touch")))
            {
                CreateAnimationSelectionPanel(entry, animationList.content);
            }
            pageManager.ResetCtrl();
        }
        else
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);

            //Common animations (event, race result, scenario set chara/chrXXXX)
            foreach (var entry in filteredList.Where(a => a.Name.Contains($"chara/chr{umaId}") && !a.Name.Contains("pose") && !a.Name.EndsWith("_pos")))
            {
                if (seen.Add(entry.Name))
                    CreateAnimationSelectionPanel(entry, animationList.content);
            }

            //Skill & card cut-in animations
            foreach (var entry in filteredList.Where(a => a.Name.Contains($"card/body/crd{umaId}") || a.Name.Contains($"chara/body/chr{umaId}_")))
            {
                if (seen.Add(entry.Name))
                    CreateAnimationSelectionPanel(entry, animationList.content);
            }

            //Prologue & outgame character body animations (e.g. anm_prg_014_c18_chr1058)
            string chrSuffix = $"_chr{umaId}";
            foreach (var entry in filteredList.Where(a =>
                a.Name.Contains("/body/")
                && (a.Name.EndsWith(chrSuffix, StringComparison.Ordinal) || a.Name.Contains(chrSuffix + "_"))
                && !a.Name.Contains("/tail") && !a.Name.EndsWith("_pos") && !a.Name.Contains("prop") && !a.Name.EndsWith("_pose")))
            {
                if (seen.Add(entry.Name))
                    CreateAnimationSelectionPanel(entry, animationList.content);
            }

            pageManager.ResetCtrl();
        }
    }

    void CreateAnimationSelectionPanel(UmaDatabaseEntry entry, Transform parent)
    {
        var container = Instantiate(UmaContainerPrefab, parent).GetComponent<UmaUIContainer>();
        container.Name = container.name = Path.GetFileName(entry.Name);
        container.FontSize = 20;
        container.Button.onClick.AddListener(() =>
        {
            HighlightChildImage(parent, container);
            TryLoadPreviewAnimation(entry);
        });
    }

    string getCharaName(string id)
    {
        var entry = Main.Characters.FirstOrDefault(a => a.Id.ToString().Equals(id));
        return (entry == null) ? id.ToString() : entry.GetName();
    }

    public string getCharaTailPath(CharaEntry chara)
    {
        int tailId = 0;
        if (chara.IsMob)
        {
            tailId = 1;
        }
        else
        {
            var charaData = UmaDatabaseController.ReadCharaData(chara);
            tailId = Convert.ToInt32(charaData["tail_model_id"]);
        }
        if (tailId <= 0)
        {
            return string.Empty;
        }
        var tailName = $"tail{tailId.ToString().PadLeft(4, '0')}_00";
        var tailPath = $"3d/chara/tail/{tailName}/";
        var tailPfb = tailPath + $"pfb_{tailName}";
        return tailPfb;
    }

    public static string GetCostumeName(string costumeId, string defaultname)
    {
        switch (costumeId)
        {
            // case "00":return "Default";
            case "90":
                return "Upgraded";
            case "0001_00_01":
                return "Race Shorts";
            case "0001_00_02":
                return "Race Bloomers";
            case "0002_00_00":
                return "School Short Sleeves";
            case "0002_00_03":
                return "School Short Sleeves Big Belly";
            case "0002_01_00":
                return "School Long Sleeves";
            case "0002_01_03":
                return "School Long Sleeves Big Belly";
            case "0003_00_01":
                return "Tracksuit Shorts";
            case "0003_00_02":
                return "Tracksuit Bloomers";
            case "0003_01_01":
                return "Tracksuit Long Pants";
            case "0003_01_02":
                return "Tracksuit Rolled Up Pants";
            case "0004_00_00":
                return "Swimsuit";
            case "0004_01_00":
                return "Towel";
            default:
                return (defaultname == "00") ? "Default" : defaultname;
        }
    }

    public bool TryLoadPreviewAnimation(UmaDatabaseEntry entry, Func<UmaDatabaseEntry, AnimationClip> readClip = null)
    {
        var container = Builder.CurrentUMAContainer;
        if (container == null || !container.TryLoadAnimation(entry, readClip)) return false;
        LoadedAnimation();
        return true;
    }

    public void LoadedAnimation()
    {
        var container = Builder.CurrentUMAContainer;
        if (!container || !container.UmaAnimator) return;
        AnimationSettings.ProgressSlider.SetValueWithoutNotify(0);
        // Reset settings by Panel
        container.UmaAnimator.speed = AnimationSettings.SpeedSlider.value;
        Builder.AnimationCameraAnimator.speed = AnimationSettings.SpeedSlider.value;
        if (container.UmaFaceAnimator)
            container.UmaFaceAnimator.speed = AnimationSettings.SpeedSlider.value;
    }

    /// <summary> Toggles one object ON and all others from UI.TogglablePanels list OFF </summary>
    public void ToggleUIPanel(GameObject go)
    {

        if (go.activeSelf || !TogglablePanels.Contains(go))
        {
            go.SetActive(!go.activeSelf);
            return;
        }

        foreach (var panel in TogglablePanels)
        {
            panel.SetActive(panel == go);
        }
    }

    public void ToggleUIFacial(GameObject go)
    {
        if (go.activeSelf || !TogglableFacials.Contains(go))
        {
            go.SetActive(!go.activeSelf);
            return;
        }

        foreach (var panel in TogglableFacials)
        {
            panel.SetActive(panel == go);
        }
    }

    public void RecordVMD()
    {
        var container = Builder.CurrentUMAContainer;
        var camera = Builder.AnimationCamera;
        var buttonText = AnimationSettings.VMDButton.GetComponentInChildren<TextMeshProUGUI>();

        if (!container || container.IsMini)
        {
            buttonText.text = string.Format("<color=#FF0000>{0}</color>", "Need Normal UMA");
            return;
        }

        var rootbone = container.transform.Find("Position");
        if (rootbone.gameObject.TryGetComponent(out UnityHumanoidVMDRecorder recorder))
        {
            if (recorder.IsRecording)
            {
                if (camera.enabled)
                {
                    var cameraRecorder = camera.GetComponent<UnityCameraVMDRecorder>();
                    cameraRecorder.StopRecording();
                    cameraRecorder.SaveVMD();
                }
                recorder.StopRecording();
                buttonText.text = "Saving";
                recorder.SaveVMD(container.name, Config.Instance.VmdKeyReductionLevel);
                buttonText.text = "Record VMD";
                ShowMessage($"VMD is saved in {Path.GetFullPath(Application.dataPath + UnityHumanoidVMDRecorder.FileSavePath)}", UIMessageType.Success);
            }
        }
        else
        {
            var newRecorder = rootbone.gameObject.AddComponent<UnityHumanoidVMDRecorder>();
            newRecorder.Initialize();
            if (!newRecorder.IsRecording)
            {
                if (camera.enabled)
                {
                    var cameraRecorder = camera.gameObject.AddComponent<UnityCameraVMDRecorder>();
                    cameraRecorder.Initialize();
                    cameraRecorder.StartRecording();
                }
                newRecorder.StartRecording();
                buttonText.text = "Recording...";
            }
        }
    }

    public void UpdateLiveMode(int val)
    {
        SaveNativeSelectionDraft();
        LiveMode = val;
        if (LiveSelectPannel.activeSelf && currentLive != null) ShowLiveSelectPanel(currentLive);
    }

    public void SetLiveRecordMode(bool val) { isRecordVMD = val; }

    public void SetLiveRequireStage(bool val) { isRequireStage = val; }


    //修改(Live演出的显隐控制和位置变换相关)
    public void SetLiveControlMode(bool val) { isControlMode = val; }



    public void ShowMessage(string msg, UIMessageType type)
    {
        if (!MessageText) return;
        MessageText.text += type switch
        {
            UIMessageType.Error => string.Format("<color=red>{0}</color>\n", msg),
            UIMessageType.Warning => string.Format("<color=yellow>{0}</color>\n", msg),
            UIMessageType.Success => string.Format("<color=green>{0}</color>\n", msg),
            UIMessageType.Close => string.Format("<color=green>{0}</color>\n", msg),
            _ => $"{msg}\n",
        };
        MessageScrollRect.gameObject.SetActive(type != UIMessageType.Close);
        LayoutRebuilder.ForceRebuildLayoutImmediate(MessageScrollRect.content);
        MessageScrollRect.verticalNormalizedPosition = 0;
    }

    public void ToggleVisible(GameObject go)
    {
        go.SetActive(!go.activeSelf);
    }




    //修改(载入通用服装ColorSet相关)(颜色组UI)
    public static string CurrentSelectedColorSetId;

    public void LoadColorSetButtons()
    {
        ClearColorSetButtons();
        // Same destroyed-UI guard as ClearColorSetButtons (debug auto-load scene transition).
        if (DressColorSetList == null || DressColorSetList.content == null) return;

        var uma = Builder.CurrentUMAContainer;
        if (uma == null || string.IsNullOrEmpty(uma.VarCostumeIdShort)) return;

        var parts = uma.VarCostumeIdShort.Split('_');
        if (parts.Length < 2) return;

        if (!int.TryParse(parts[0], out int bodyType)) return;
        if (!int.TryParse(parts[1], out int bodyTypeSub)) return;

        if (bodyType == 7 || bodyType == 8)
        {
            var colorSetIds = UmaDatabaseController.Instance.CharaDressColor
                .Select(row => row["id"].ToString());

            foreach (var id in colorSetIds)
            {
                var buttonObj = Instantiate(UmaContainerPrefab, DressColorSetList.content);
                var container = buttonObj.GetComponent<UmaUIContainer>();

                container.Name = id;
                var buttonText = buttonObj.GetComponentInChildren<Text>();
                if (buttonText != null) buttonText.text = id;

                container.Button.onClick.AddListener(() =>
                {
                    HighlightChildImage(DressColorSetList.content, container);
                    CurrentSelectedColorSetId = id;
                    Builder.CurrentUMAContainer?.RefreshDressColor();
                });

                if (container.ToggleImage != null)
                    container.ToggleImage.enabled = (id == CurrentSelectedColorSetId);
            }
            return;
        }

        var dressRow = UmaDatabaseController.Instance.DressData.FirstOrDefault(row =>
            int.Parse(row["body_type"].ToString()) == bodyType &&
            int.Parse(row["body_type_sub"].ToString()) == bodyTypeSub);

        if (dressRow == null || dressRow["body_setting"].ToString() != "4") return;

        string dressId = dressRow["id"].ToString();

        var colorSetRows = UmaDatabaseController.Instance.CharaDressColor
            .Where(row => row["dress_id"].ToString() == dressId);

        foreach (var row in colorSetRows)
        {
            string id = row["id"].ToString();

            var buttonObj = Instantiate(UmaContainerPrefab, DressColorSetList.content);
            var container = buttonObj.GetComponent<UmaUIContainer>();

            container.Name = id;
            var buttonText = buttonObj.GetComponentInChildren<Text>();
            if (buttonText != null) buttonText.text = id;

            container.Button.onClick.AddListener(() =>
            {
                HighlightChildImage(DressColorSetList.content, container);
                CurrentSelectedColorSetId = id;
                Builder.CurrentUMAContainer?.RefreshDressColor();
            });

            if (container.ToggleImage != null)
                container.ToggleImage.enabled = (id == CurrentSelectedColorSetId);
        }
    }



    //修改(载入通用服装ColorSet相关)(清理所有颜色组按钮)
    public void ClearColorSetButtons()
    {
        // Null/destroyed-safe: the debug auto-load path (DebugAutoLoadLive) triggers the live-scene transition
        // which can destroy this UI's DressColorSetList before LoadNormalUma's callback runs — Unity's overloaded
        // == returns true for the destroyed object, so guard instead of throwing a MissingReferenceException.
        if (DressColorSetList == null || DressColorSetList.content == null)
        {
            return;
        }
        foreach (Transform child in DressColorSetList.content)
        {
            Destroy(child.gameObject);
        }
    }


    
    //修改(载入通用服装ColorSet相关)(解析颜色字符串)
    private static bool TryParseHexColor(
        string hex,
        out Tuple<byte, byte, byte> rgb255,
        out Tuple<float, float, float> rgbNormalized)
    {
        rgb255 = null;
        rgbNormalized = null;

        if (string.IsNullOrWhiteSpace(hex) || !hex.StartsWith("#") || hex.Length != 7)
            return false;

        byte r, g, b;
        bool okR = byte.TryParse(hex.Substring(1, 2), System.Globalization.NumberStyles.HexNumber, null, out r);
        bool okG = byte.TryParse(hex.Substring(3, 2), System.Globalization.NumberStyles.HexNumber, null, out g);
        bool okB = byte.TryParse(hex.Substring(5, 2), System.Globalization.NumberStyles.HexNumber, null, out b);

        if (!okR || !okG || !okB)
            return false;

        rgb255 = Tuple.Create(r, g, b);
        rgbNormalized = Tuple.Create(r / 255f, g / 255f, b / 255f);
        return true;
    }



    //修改(载入通用服装ColorSet相关)(保存当前选中的颜色配置到TXT文件)
    public static void SaveCurrentColorSetRow()
    {
        if (string.IsNullOrEmpty(CurrentSelectedColorSetId))
        {
            UmaViewerUI.Instance.ShowMessage("No color set ID selected!", UIMessageType.Error);
            return;
        }

        var charaColor = UmaDatabaseController.Instance.CharaDressColor
            .FirstOrDefault(row => row["id"].ToString() == CurrentSelectedColorSetId);

        if (charaColor == null)
        {
            UmaViewerUI.Instance.ShowMessage($"Color set ID {CurrentSelectedColorSetId} not found!", UIMessageType.Error);
            return;
        }

    #if UNITY_ANDROID && !UNITY_EDITOR
        string fileDirectory = Application.persistentDataPath + "/../ColorCode/";
    #else
        string fileDirectory = Application.dataPath + "/../ColorCode/";
    #endif
        Directory.CreateDirectory(fileDirectory);

        string idValue = charaColor["id"]?.ToString() ?? "unknown";
        string fileName = $"{idValue}.txt";
        string fullPath = Path.GetFullPath(Path.Combine(fileDirectory, fileName));

        List<string> lines = new List<string>();
        foreach (var column in charaColor.Table.Columns)
        {
            string columnName = column.ToString();
            string value = charaColor[columnName]?.ToString() ?? "";

            if (TryParseHexColor(value, out var rgb255, out var rgbNormalized))
            {
                string prefix = (columnName + ":").PadRight(17);
                lines.Add(
                    $"{prefix}\t{value}\t" +
                    $"({rgb255.Item1,3}, {rgb255.Item2,3}, {rgb255.Item3,3})\t" +
                    $"({rgbNormalized.Item1:0.####}, {rgbNormalized.Item2:0.####}, {rgbNormalized.Item3:0.####})"
                );
            }
            else
            {
                lines.Add($"{columnName}: {value}");
            }
        }

        string content = string.Join("\n", lines);
        File.WriteAllText(fullPath, content, Encoding.UTF8);

        UmaViewerUI.Instance.ShowMessage($"ColorSet data saved: {fullPath}", UIMessageType.Success);
    }

}