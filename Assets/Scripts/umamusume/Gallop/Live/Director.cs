using Gallop.Live.Cutt;
using Gallop.Live.ShaderParam;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;          // Volume, VolumeProfile
using UnityEngine.Rendering.Universal; // Bloom, Tonemapping, ColorAdjustments, UniversalAdditionalCameraData
using UnityEngine.UI;                  // Image (fade overlay)

namespace Gallop.Live
{
    public class Director : MonoBehaviour
    {
        private static Director _instance = null;
        public LiveTimelineControl _liveTimelineControl; //Edited to public
        [SerializeField]
        public float _liveCurrentTime;  //Edited to public
        public bool _isLiveSetup; //Edit to pulic
        public StageController _stageController; //Edited to public
        [SerializeField]
        private GameObject[] _cameraNodes;
        private Camera[] _cameraObjects;
        private Transform[] _cameraTransforms;
        [SerializeField]
        private CameraLookAt _cameraLookAt;
        private int _activeCameraIndex  = 1;
        private readonly int[] kTimelineCameraIndices = new int[3] { 1, 2, 3 };

        public static Director instance => _instance;

        //real work start
        public LiveEntry live;
        public LiveResourcePlan ResourcePlan { get; set; }
        public LiveNativeVocalPlan NativeAudioPlan { get; set; }
        public PartEntry NativeSongPart { get; set; }
        private readonly Dictionary<LiveTimelineWorkSheet, LiveNativeRosterCommentaryTrack> _nativeVoiceTracks
            = new Dictionary<LiveTimelineWorkSheet, LiveNativeRosterCommentaryTrack>();
        private LiveNativeRosterCommentarySession _nativeCommentary;
        public bool NativeRenderingRequested { get; set; }
        public LiveNativeQualityContext NativeQuality { get; set; }
        public LiveNativeModelLayerMap NativeLayers { get; set; }
        public LiveNativeCameraSettings NativeCameraSettings { get; set; }
        public LiveNativeFrameBufferSettings NativeFrameBufferSettings { get; set; }
        public LiveNativeCrowdProfile NativeCrowdProfile { get; set; }
        public bool NativeDisplayCyalume { get; set; } = true;
        public bool NativeDisplayAudience { get; set; } = true;
        public LiveNativeFrameBufferPresentation.DisplayMode NativeDisplayMode { get; set; }
        public LiveRenderSession RenderSession { get; private set; }
        public LiveShaderGlobalScope NativeShaderGlobals { get; private set; }
        private LiveNativeEffectSession _nativeEffects;
        private Camera[] _nativeInsetCameras;
        private LiveResourceLocation _stageSource;
        public int PresentationTick => _springTick;
        private LiveNativeRandomTable _nativeStageRandom;
        public Func<int, float> NativeStageRandomValue { get; private set; }
        public int MusicResourceId => ResourcePlan?.MusicResourceId ?? live.MusicId;
        // Native ordinary LoadSettings.Initialize 0x4D661AD; explicit context lives in the plan.
        public int SongPartVariationId => ResourcePlan?.SongPartVariationId ?? 0;
        private const string SONG_PATH = "sound/l/{0}/snd_bgm_live_{0}_oke_01";
        private const string VOCAL_PATH = "sound/l/{0}/snd_bgm_live_{0}_chara_{1}_01";
        private const string RANDOM_VOCAL_PATH = "sound/l/{0}/snd_bgm_live_{0}_chara";

        private UmaViewerBuilder Builder => UmaViewerBuilder.Instance;

        public List<Transform> charaObjs;

        public List<UmaContainerCharacter> CharaContainerScript = new List<UmaContainerCharacter>();
        private readonly List<LiveActiveOutfitOwner> _nativeActors = new List<LiveActiveOutfitOwner>();
        private readonly List<UmaVrmActor> _vrmActors = new List<UmaVrmActor>();
        private System.Data.IDbConnection _nativeMotionConnection;
        private LiveNativeMotionMaster _nativeMotionMaster, _previousMotionMaster;
        private Func<int, int?> _nativeDressHandProvider, _previousDressHandProvider;
        private Func<int, LiveNativeEyeReflectionState?> _nativeEyeStateProvider, _previousEyeStateProvider;
        public IReadOnlyList<LiveActiveOutfitOwner> NativeActors => _nativeActors;
        public IReadOnlyList<UmaVrmActor> VrmActors => _vrmActors;
        public bool HasVrmActors => _vrmActors.Count > 0;
        private readonly List<LiveNativeCharacterShadowOwner> _nativeCharacterShadows = new List<LiveNativeCharacterShadowOwner>();
        private LiveNativeCharacterShadowResources _nativeCharacterShadowResources;
        public IReadOnlyList<LiveNativeCharacterShadowOwner> NativeCharacterShadows => _nativeCharacterShadows;
        private LiveNativeSystemTextResources _nativeSystemTextResources;
        private LiveNativeSystemTextTweenSettings _nativeSystemTextSettings;
        private readonly LiveNativeSystemTextClock _nativeSystemTextClock = new LiveNativeSystemTextClock();
        private readonly Dictionary<int, LiveNativeSystemTextOwner> _nativeSystemTextOwners = new Dictionary<int, LiveNativeSystemTextOwner>();
        private readonly List<int> _nativeSystemTextOwnerOrder = new List<int>();
        private LiveTimelineControl _nativeMotionTimeline;
        private LiveLoadedModelParts[][] _nativeSystemTextModels;
        private IReadOnlyDictionary<string, UmaDatabaseEntry> _nativeSystemTextIndex;
        private LiveResourceBinding[] _nativeSystemTextBindings;
        private string _nativeSystemTextPersistentPath;
        // Optional exact packed-resource mappings admitted by the caller, never basename guesses.
        public IReadOnlyList<LiveResourceBinding> NativeSystemTextContainerBindings { get; set; } = Array.Empty<LiveResourceBinding>();
        public bool HasNativeActors => _nativeActors.Count > 0;
        private readonly List<UmaContainerCharacter> _springCharacters = new List<UmaContainerCharacter>();
        private readonly List<int> _springActorSlots = new List<int>();
        private readonly List<CharacterSpringOwner> _springOwners = new List<CharacterSpringOwner>();
        private readonly List<bool> _springVisibility = new List<bool>();
        private int _springTick, _springPreparedFrame = -1;
        private float _springTime, _springDelta;
        private bool _hasSpringTime, _springPosePending, _springReset;
        private float _nativeModelDelta, _nativeSmoothDelta;
        public float? NativeModelDeltaTimeOverride { get; set; }
        private bool _nativePlaybackPaused, _nativeIsCalcElapsedTime;
        public bool NativeIsCalcElapsedTime => _nativeIsCalcElapsedTime;
        public bool NativePlaybackPaused
        {
            get => _nativePlaybackPaused;
            set
            {
                // LiveTimeController.Pause0x4D918E0/Resume0x4D919F0 update BOTH
                // fields. Time.timeScale and seeking do not change this native flag.
                if (_nativePlaybackPaused != value) _nativeSystemTextClock.RebaseRealtime(Time.realtimeSinceStartup);
                _nativePlaybackPaused = value;
                _nativeIsCalcElapsedTime = !value;
                if (NativeRenderingRequested)
                {
                    if (value) _nativeCommentary?.Pause(); else _nativeCommentary?.Resume();
                    _stageController?.PauseNativeLive(value);
                    if (value) propsManager.Pause(); else propsManager.Resume();
                }
            }
        }

        public PropsManager propsManager = new PropsManager();

        public List<Animation> charaAnims;
        public List<UmaViewerAudio.CuteAudioSource> liveVocal = new List<UmaViewerAudio.CuteAudioSource>();
        public UmaViewerAudio.CuteAudioSource liveMusic = new UmaViewerAudio.CuteAudioSource();

        public PartEntry partInfo;

        public bool _syncTime = false;
        public bool _soloMode = false;

        public int characterCount = 0;
        public int allowCount = 0;

        public int liveMode = 1;

        public LiveViewerUI UI;

        public float totalTime;

        public SliderControl sliderControl;

        private bool _playbackInputReady;
        // Viewer admission is separate from native Pause/Resume semantics. Native low-level
        // APIs keep their strict ownership checks; UI cannot call them during partial startup.
        public bool CanAcceptPlaybackInput => _playbackInputReady && _isLiveSetup && !_runtimeDisposed
            && !isExit && isActiveAndEnabled && ReferenceEquals(_instance, this);

        public bool IsRecordVMD;

        public bool RequireStage = true;

        public Transform MainCameraTransform => _mainCameraTransform;

        private Transform _mainCameraTransform;

        public bool isTimelineControlled
        {
            get
            {
                if (_liveTimelineControl != null)
                {
                    return _liveTimelineControl.data != null;
                }
                return false;
            }
        }

        public float CalcFrameJustifiedMusicTime()
        {
            if (isTimelineControlled)
            {
                return Mathf.RoundToInt(musicScoreTime * 60f) / 60f;
            }
            return musicScoreTime;
        }

        public float musicScoreTime => Mathf.Clamp(smoothMusicScoreTime, 0f, 99999f);

        private float smoothMusicScoreTime => _liveCurrentTime;//temp to liveCurrentTime

        public void Initialize()
        {
            if (live != null)
            {
                _instance = this;
                if (NativeRenderingRequested && NativeShaderGlobals == null)
                {
                    NativeShaderGlobals = new LiveShaderGlobalScope();
                    try { NativeShaderGlobals.InitializeEffectTimeScale(); }
                    catch { NativeShaderGlobals.Dispose(); NativeShaderGlobals = null; throw; }
                }
                var plan = ResourcePlan ?? LiveResourceResolver.Resolve(live.AuthoredSettings, live.MusicId,
                    new LiveResourceIndex(UmaViewerMain.Instance.AbList.Keys), new LiveResourceContext(false));
                ResourcePlan = plan;
                if (!plan.SheetVariationId.HasValue || !plan.MusicResourceId.HasValue)
                    throw new InvalidOperationException("Live sheet/music context was not resolved before loading.");
                string cuttPath = RequireRootResource(plan, "Cutt");
                string partPath = RequireRootResource(plan, "SongPart");
                Debug.Log(cuttPath);
                Builder.LoadAssetPath(cuttPath, transform);
                if (NativeRenderingRequested) RegisterNativeShaderRoot(_liveTimelineControl.gameObject);
                _liveTimelineControl.SelectWorksheet(plan.SheetVariationId.Value);
                if (RequireStage)
                {
                    string stagePath = RequireRootResource(plan, "Background");
                    _stageSource = plan.Resources.Single(resource => resource.Role == "Background").Resolution.Location;
                    Debug.Log(stagePath);
                    Builder.LoadAssetPath(stagePath, transform);
                    _liveTimelineControl.StageObjectMap = _stageController.StageObjectMap;
                }

                //Make CharacterObject

                var characterStandPos = _liveTimelineControl.transform.Find("CharacterStandPos");
                int counter = 0;
                var standPos = characterStandPos.GetComponentsInChildren<Transform>();
                var count = _liveTimelineControl.data.characterSettings.useHighPolygonModel.Length;
                for (int i = 0; i < count; i++)
                {
                    if (i < characterStandPos.childCount)
                    {
                        var newObj = Instantiate(standPos[i + 1], transform);
                        newObj.gameObject.name = string.Format("CharacterObject{0}", counter);
                        charaObjs.Add(newObj.transform);
                        counter++;
                    }
                    else
                    {
                        var newObj = Instantiate(standPos[i % characterStandPos.childCount + 1], transform);
                        newObj.gameObject.name = string.Format("CharacterObject{0}", counter);
                        charaObjs.Add(newObj.transform);
                        counter++;
                    }
                };


                // Native GetPartPath 0x33A2640: logical music and independent song-part context.
                UmaDatabaseEntry partAsset = UmaViewerMain.Instance.AbList[partPath];
                UmaViewerAudio.LastAudioPartIndex = -1;

                Debug.Log(partAsset.Name);

                if (NativeRenderingRequested)
                {
                    partInfo = NativeSongPart ?? throw new InvalidOperationException("Native song-part data was not preflighted before loading the live.");
                }
                else
                {
                    AssetBundle bundle = UmaAssetManager.LoadAssetBundle(partAsset);
                    TextAsset partData = bundle.LoadAsset<TextAsset>(Path.GetFileName(partPath.Replace('\\', '/')));
                    if (partData == null)
                        throw new InvalidOperationException("Indexed live song-part TextAsset is missing: " + partPath);
                    partInfo = new PartEntry(partData.text);
                }

            }
        }

        public void RegisterNativeShaderRoot(GameObject root)
        {
            if (!NativeRenderingRequested) return;
            if (root == null || NativeShaderGlobals == null || NativeShaderGlobals.IsDisposed)
                throw new InvalidOperationException("Native shader producers require the live's pre-publication global scope.");
            foreach (var controller in root.GetComponentsInChildren<ShaderParamController>(true))
                NativeShaderGlobals.Register(controller);
        }
        public void UnregisterNativeShaderRoot(GameObject root)
        {
            if (root == null || NativeShaderGlobals == null || NativeShaderGlobals.IsDisposed) return;
            foreach (var controller in root.GetComponentsInChildren<ShaderParamController>(true))
                NativeShaderGlobals.Unregister(controller);
        }

        public void RegisterNativeActor(int slot, LiveActorPlan plan, IReadOnlyList<LiveLoadedModelParts> models,
            LiveActiveOutfitOwner owner)
        {
            if (slot != _nativeActors.Count || slot != CharaContainerScript.Count || owner == null)
                throw new InvalidOperationException("Native actor slots must be registered in original order.");
            _nativeActors.Add(owner);
            CharaContainerScript.Add(null);
            try
            {
                owner.Initialize(plan, models,
                    active => CharaContainerScript[slot] = active.Container,
                    inactive =>
                    {
                        if (CharaContainerScript[slot] == inactive.Container) CharaContainerScript[slot] = null;
                    });
                foreach (var model in owner.Models)
                {
                    RegisterNativeShaderRoot(model.Container.gameObject);
                    _characterDressIds[model.Container] = model.Plan.DressId;
                    BindNativeCharacterProviders(model.Container);
                }
            }
            catch
            {
                CharaContainerScript.RemoveAt(slot);
                _nativeActors.RemoveAt(slot);
                throw;
            }
        }

        public void RegisterVrmActor(int slot, UmaVrmActor actor)
        {
            if (actor == null) throw new ArgumentNullException(nameof(actor));
            if (slot < 0 || slot >= CharaContainerScript.Count)
                throw new ArgumentOutOfRangeException(nameof(slot));
            for (int i = 0; i < _vrmActors.Count; i++)
                if (_vrmActors[i] != null && _vrmActors[i].Slot == slot)
                    throw new InvalidOperationException("Duplicate VRM actor at slot " + slot + ".");
            _vrmActors.Add(actor);
        }

        public UmaVrmActor GetVrmActor(int slot)
        {
            for (int i = 0; i < _vrmActors.Count; i++)
                if (_vrmActors[i] != null && !_vrmActors[i].IsDisposed && _vrmActors[i].Slot == slot)
                    return _vrmActors[i];
            return null;
        }

        public void SyncVrmRenderStates()
        {
            for (int i = 0; i < _vrmActors.Count; i++)
                if (_vrmActors[i] != null && !_vrmActors[i].IsDisposed) _vrmActors[i].SyncRenderState();
        }

        private void UpdateVrmActors()
        {
            if (_vrmActors.Count == 0) return;
            bool scrub = sliderControl != null && (sliderControl.is_Touched || sliderControl.is_Outed);
            bool paused = scrub || NativePlaybackPaused || Time.timeScale == 0f;
            for (int i = 0; i < _vrmActors.Count; i++)
            {
                var vrm = _vrmActors[i];
                if (vrm == null || vrm.IsDisposed) continue;
                vrm.Sample(_liveCurrentTime, _springDelta, _springReset, paused, GetPropCharacterMaterialState(vrm.Slot), this);
            }
        }

        public IEnumerable<UmaContainerCharacter> ActorModels(int slot)
        {
            if (slot < 0 || slot >= CharaContainerScript.Count) yield break;
            if (slot < _nativeActors.Count && _nativeActors[slot] != null)
            {
                foreach (var model in _nativeActors[slot].AllContainers) if (model != null) yield return model;
            }
            else if (CharaContainerScript[slot] != null) yield return CharaContainerScript[slot];
        }

        public static string RequireRootResource(LiveResourcePlan plan, string role)
        {
            var request = plan.Resources.SingleOrDefault(resource => resource.Role == role);
            if (request?.Resolution.Status != LiveResourceStatus.Found || request.Resolution.Location.AssetPath != null)
                throw new InvalidOperationException("No unique directly indexed live " + role + ": "
                    + string.Join("; ", plan.Issues.Select(issue => issue.ToString())));
            return request.Resolution.Location.CatalogKey;
        }

        public void InitializeUI()
        {
            UI = GameObject.Find("LiveUI").GetComponent<LiveViewerUI>();

            sliderControl = UI.ProgressBar.GetComponent<SliderControl>();
            sliderControl.Bind(this);
            bool standaloneRecord = LiveRehearsalCapture.IsStandaloneArmed || LiveRehearsalCapture.FixedOwner == this;
            UI.RecordingUI.SetActive(IsRecordVMD && !standaloneRecord);
            if (standaloneRecord && UI.BottonUITransform != null)
                UI.BottonUITransform.gameObject.SetActive(false);
            LiveViewerUI.Instance.RecordingText.text = $"�� Recording...\r\n VMD will be saved in {Path.GetFullPath(Application.dataPath + UnityHumanoidVMDRecorder.FileSavePath)}";
        }

        private MaterialPropertyBlock _characterColorBlock, _globalLightBlock;
        private readonly Dictionary<UmaContainerCharacter, LiveCharacterMaterialState> _characterMaterialStates = new Dictionary<UmaContainerCharacter, LiveCharacterMaterialState>();
        private readonly Dictionary<UmaContainerCharacter, (Func<float> previousAlpha, Func<float> previousScale,
            Func<float> alpha, Func<float> scale)> _nativeCharacterProviders
            = new Dictionary<UmaContainerCharacter, (Func<float>, Func<float>, Func<float>, Func<float>)>();
        private bool _enableTimelineGlobalRimParam = true; // Director.ctor0x4D3FF9E.
        private readonly Dictionary<UmaContainerCharacter, int> _characterDressIds = new Dictionary<UmaContainerCharacter, int>();
        private CharaEntry[] _liveCharacterEntries = Array.Empty<CharaEntry>();

        public void InitializeTimeline(List<LiveCharacterSelect> characters, int mode)
        {
            // TryGetExtraColor uses the selected live-settings character, not a replacement model.
            _liveCharacterEntries = characters.Select(character => character.CharaEntry).ToArray();
            _characterDressIds.Clear();
            for (int slot = 0; slot < characters.Count && slot < CharaContainerScript.Count; slot++)
            {
                if (slot < _nativeActors.Count)
                {
                    foreach (var model in _nativeActors[slot].Models)
                        _characterDressIds[model.Container] = model.Plan.DressId;
                }
                else if (characters[slot].OriginalDressId.HasValue && CharaContainerScript[slot] != null)
                    _characterDressIds[CharaContainerScript[slot]] = characters[slot].OriginalDressId.Value;
            }
            _liveTimelineControl.CameraBackgroundPaletteLookup = TryGetCameraBackgroundPalette;
            totalTime = _liveTimelineControl.CurrentWorksheet.TotalTimeLength > 0
                ? _liveTimelineControl.CurrentWorksheet.TotalTimeLength : _liveTimelineControl.data.timeLength;

            liveMode = mode;

            allowCount = characters.Count;

            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i].CharaEntry.Name != "")
                {
                    characterCount += 1;
                }
            }
            if (characterCount == 1)
            {
                _soloMode = true;
            }

            if (NativeRenderingRequested) InitializeNativeCommentary();
            _liveTimelineControl.InitCharaMotionSequence(_liveTimelineControl.data.characterSettings.motionSequenceIndices);

            _liveTimelineControl.OnUpdateLipSync += ApplyLipSync;

            _liveTimelineControl.OnUpdateFacial += ApplyFacial;

            _liveTimelineControl.OnUpdateGlobalLight += ApplyGlobalLight;

            _liveTimelineControl.OnUpdateFacialToon += delegate (ref FacialToonDataUpdateInfo info)
            {
                for (int i = 0; i < CharaContainerScript.Count; i++)
                    if ((info.CharacterPos & (1 << (i & 31))) != 0)
                    {
                        if (i < _nativeActors.Count && _nativeActors[i] != null)
                        {
                            var models = _nativeActors[i].Models;
                            for (int m = 0; m < models.Count; m++)
                                models[m].Container?.SetLiveFacialToon(info);
                        }
                        else if (CharaContainerScript[i] != null)
                            CharaContainerScript[i].SetLiveFacialToon(info);
                    }
            };

            _liveTimelineControl.OnUpdateBgColor1 += ApplyCharacterColor;

            _liveTimelineControl.OnUpdatePostFilm += delegate (ref PostFilmUpdateInfo info)
            {
                StorePostFilmLayer(0, ref info);
            };
            _liveTimelineControl.OnUpdatePostFilm2 += delegate (ref PostFilmUpdateInfo info)
            {
                StorePostFilmLayer(1, ref info);
            };
            _liveTimelineControl.OnUpdatePostFilm3 += delegate (ref PostFilmUpdateInfo info)
            {
                StorePostFilmLayer(2, ref info);
            };

            _liveTimelineControl.OnUpdateCharaFootLight += delegate (ref CharaFootLightUpdateInfo info)
            {
                ApplyCharaFootLight(ref info);
            };

            _liveTimelineControl.OnUpdatePostEffectDOF += delegate (ref PostEffectDOFUpdateInfo info)
            {
                ApplyDOF(ref info);
            };

            _liveTimelineControl.OnUpdateGlobalFog += delegate (ref GlobalFogUpdateInfo info)
            {
                ApplyGlobalFog(ref info);
            };

            _liveTimelineControl.OnUpdateFade += delegate (ref FadeUpdateInfo info)
            {
                ApplyFade(ref info);
            };

            InitializeCamera();
            UpdateMainCamera();
            InitializeMultiCamera(_liveTimelineControl);
            if (NativeRenderingRequested)
            {
                _nativeStageRandom = LiveNativeRandomTable.CreateDirectorTable();
                NativeStageRandomValue = _nativeStageRandom.Get;
                RenderSession = new LiveRenderSession(this, _cameraObjects, _nativeInsetCameras,
                    _cameraObjects[_activeCameraIndex], NativeQuality, NativeLayers,
                    NativeCameraSettings.DirectorBloomEnabled, Config.Instance.MainPath,
                    frameBufferSettings: NativeFrameBufferSettings);
                InitializeNativeMotionProviders();
                InitializeNativeEyeCameras();
                foreach (var actor in _nativeActors)
                {
                    actor.ConfigureRendering(NativeLayers, NativeQuality.LiveFlags.IsRealShadow);
                    actor.FormationApplied += ApplyNativeFormation;
                    actor.WarmUpRequested += ReserveNativeWarmUp;
                }
                _stageController?.AttachNativeRendering(RenderSession, _stageSource);
                InitializeNativeCharacterShadows();
                // Water initialization captures the active model's real ankle history.
                // Bind its stage roots only after the actor caches exist.
                _stageController?.BindNativeReflections(RenderSession.Reflections);
                foreach (var actor in _nativeActors)
                    foreach (var model in actor.Models)
                        model.Container.ApplyNativeLiveEnvironmentCollisions(_stageController != null
                            ? _stageController.NativeEnvironmentCollisions : Array.Empty<Gallop.CySpringCollisionComponent>());
            }
            SetupCharacterLocator();
            AcquireSpringOwners();
            _liveTimelineControl.OnUpdateCharaWind += ApplyCharaWind;
            _liveTimelineControl.OnCharaWindReset += ResetCharaWind;

            // Create live-stage props (mics, fans, flags) for every performer from the
            // song's propsSettings, then subscribe the timeline prop dispatch.
            if (HasNativeActors)
                propsManager.Initialize(_liveTimelineControl.liveCharactorLocators.Take(_nativeActors.Count)
                    .Cast<LiveTimelineCharaLocator>().ToArray(), _nativeActors, UmaViewerMain.Instance.AbList,
                    RenderSession != null ? (Func<UmaDatabaseEntry, IEnumerable<UnityEngine.Object>>)RenderSession.ReadPropAssets : null);
            else propsManager.Initialize(CharaContainerScript);
            propsManager.IsVariationEnabled = variation => ResourcePlan != null && ResourcePlan.LiveVariationsResolved
                ? ResourcePlan.LiveVariationIds.Contains(variation)
                : throw new InvalidOperationException("Native prop variation context is unresolved.");
            _liveTimelineControl.IsVariationEnabled = propsManager.IsVariationEnabled;
            propsManager.CharacterMaterialStateProvider = GetPropCharacterMaterialState;
            if (NativeRenderingRequested)
            {
                propsManager.InitialLayer = NativeLayers.ResolveGraphicLayer(1);
                propsManager.MaterialShaderResolver = ResolveNativePropShader;
                if (_stageController != null)
                {
                    propsManager.StageObjectsCreated += _stageController.OnNativePropsCreated;
                    propsManager.StageObjectsRemoving += _stageController.OnNativePropsRemoving;
                }
                else propsManager.StageObjectsCreated += StageController.ValidateNativePropsWithoutStage;
            }
            propsManager.CreateAllProps(_liveTimelineControl.data);
            if (NativeRenderingRequested)
            {
                InitializeNativeEffects();
                if (HasNativeActors)
                {
                    var nativeLocators = _liveTimelineControl.liveCharactorLocators
                        .Take(_nativeActors.Count)
                        .Cast<LiveTimelineCharaLocator>()
                        .ToArray();
                    _liveTimelineControl.BindNativeFormation(new LiveNativeFormationSession(
                        _nativeActors,
                        nativeLocators,
                        hash => _stageController != null ? _stageController.GetNativeStageTransforms(hash) : Array.Empty<Transform>(),
                        propsManager.SetScale,
                        NativeQuality.LiveFlags.IsRealShadow));
                }
            }
            _liveTimelineControl.OnUpdateProps += delegate (ref PropsUpdateInfo info) { propsManager.ApplyPropsUpdateInfo(info); };
            _liveTimelineControl.OnUpdatePropsAttach += delegate (ref PropsAttachUpdateInfo info) { propsManager.ApplyAttach(info); };
            _liveTimelineControl.OnUpdatePropsLate += delegate (ref PropsLateUpdateInfo info) { propsManager.ApplyPropsLateUpdateInfo(info); };

            for (int i = 0; i < kTimelineCameraIndices.Length; i++)
            {
                int num = kTimelineCameraIndices[i];
                if (num < _cameraObjects.Length)
                {
                    _liveTimelineControl.SetTimelineCamera(_cameraObjects[num], i);
                }
            }

            _liveTimelineControl.OnUpdateCameraSwitcher += delegate (int cameraIndex_)
            {
                if (cameraIndex_ < 0)
                {
                    _activeCameraIndex = 0;
                }
                else if (cameraIndex_ < kTimelineCameraIndices.Length)
                {
                    _activeCameraIndex = kTimelineCameraIndices[cameraIndex_];
                }
                UpdateMainCamera();
            };
        }

        // StageController owns the surrounding animation/particle phases. Keep EFFECT nullable:
        // native Stage.Pause0x4DADD50 permits an effect-free stage, but never borrows another live.
        internal LiveNativeEffectSession GetNativeStagePauseEffects(StageController stage, LiveShaderGlobalScope globals)
        {
            if (!NativeRenderingRequested || _runtimeDisposed || stage == null || !ReferenceEquals(_stageController, stage)
                || globals == null || globals.IsDisposed || !ReferenceEquals(NativeShaderGlobals, globals))
                throw new InvalidOperationException("Native stage pause lost its owning Director/global scope.");
            if (_nativeEffects != null && (_nativeEffects.IsDisposed || _nativeEffects.Parent != transform))
                throw new InvalidOperationException("Native stage pause cannot use a released or foreign EFFECT session.");
            return _nativeEffects;
        }

        private void InitializeNativeEffects()
        {
            if (_nativeEffects != null) throw new InvalidOperationException("Native EFFECT already belongs to this live.");
            if (ResourcePlan == null || !ResourcePlan.LiveVariationsResolved || RenderSession == null)
                throw new InvalidOperationException("Native EFFECT variation/render context has not been initialized.");
            var sheet = _liveTimelineControl.CurrentWorksheet;
            // LoadEffect.MoveNext0x4D6DD2C gates on _isEnabledStageController, not an
            // invented effect flag or a song-specific prefab-name whitelist.
            var plan = LiveNativeEffectPlan.Build(sheet, sheet.effectList,
                new LiveResourceIndex(UmaViewerMain.Instance.AbList.Keys), ResourcePlan.LiveVariationIds.ToArray(),
                _liveTimelineControl.PlayMode, RequireStage && _stageController != null);
            var shaders = new LiveNativeEffectShaderLibrary();
            var resources = new LiveNativeEffectResources(UmaViewerMain.Instance.AbList, RenderSession.Assets, shaders);
            try
            {
                var attachments = new LiveNativeEffectAttachments(_nativeActors, propsManager,
                    () => MainCameraTransform, ResolveNativeEffectStageAttachment);
                _nativeEffects = new LiveNativeEffectSession(plan, transform, resources, attachments,
                    shaders, NativeLayers, RenderSession.Post, RenderSession.FrameBuffer,
                    NativeEffectBlinkColor, RegisterNativeEffectRoot);
                _liveTimelineControl.BindNativeEffects(_nativeEffects);
            }
            catch
            {
                _nativeEffects?.Dispose(); _nativeEffects = null; resources.Dispose(); throw;
            }
        }
        private bool ResolveNativeEffectStageAttachment(int hash, string exactName, out LiveNativeEffectAttachment attachment)
        {
            attachment = default;
            return _stageController != null && _stageController.TryGetNativeEffectAttachment(hash, exactName, out attachment);
        }
        private bool NativeEffectBlinkColor(ref Color color, int hash, int index, float power, bool adjusted)
            => _stageController != null && _stageController.TryGetBlinkLightColor(ref color, hash, index, power, adjusted);
        private IDisposable RegisterNativeEffectRoot(GameObject root, LiveResourceLocation source)
        {
            RegisterNativeShaderRoot(root);
            try { return new NativeEffectRootLease(this, root, RenderSession.FlareData.BindRoot(root, source)); }
            catch { UnregisterNativeShaderRoot(root); throw; }
        }
        private sealed class NativeEffectRootLease : IDisposable
        {
            private Director director;
            private readonly GameObject root;
            private readonly IDisposable source;
            internal NativeEffectRootLease(Director director, GameObject root, IDisposable source)
            { this.director = director; this.root = root; this.source = source; }
            public void Dispose()
            {
                if (director == null) return;
                var owner = director; director = null;
                try { owner.UnregisterNativeShaderRoot(root); }
                finally { source.Dispose(); }
            }
        }

        private void InitializeNativeCharacterShadows()
        {
            var plan = LiveNativeCharacterShadowPlan.Resolve(_liveTimelineControl.data.shadowPrefabNames, UmaViewerMain.Instance.AbList);
            _nativeCharacterShadowResources = LiveNativeCharacterShadowResources.Load(plan, UmaViewerMain.Instance.AbList,
                RenderSession.Assets, _propCharacterShaders);
            try
            {
                for (int slot = 0; slot < _nativeActors.Count; slot++)
                    _nativeCharacterShadows.Add(new LiveNativeCharacterShadowOwner(slot, _nativeActors[slot],
                        _nativeCharacterShadowResources, NativeLayers, parts => parts.RenderState.ResolveLayer(),
                        RegisterCharacterShadowProjectors, UnregisterCharacterShadowProjectors));
            }
            catch { ReleaseNativeCharacterShadows(); throw; }
        }
        private void RegisterCharacterShadowProjectors(GameObject root)
        {
            if (_stageController == null)
                throw new InvalidOperationException("Native character shadow projector requires its scene renderer owner.");
            _stageController.RegisterNativeProjectionRoot(root);
        }
        private void UnregisterCharacterShadowProjectors(GameObject root) => _stageController?.UnregisterNativeProjectionRoot(root);
        public bool ApplyNativeCharacterShadowColor(BgColor1UpdateInfo info)
        {
            if (!LiveNativeCharacterShadowOwner.TrySelectFlags(info, out _)) return false;
            foreach (var owner in _nativeCharacterShadows) owner.ApplyColor(info);
            return true;
        }
        private void ReleaseNativeCharacterShadows()
        {
            var failures = new List<Exception>();
            for (int i = _nativeCharacterShadows.Count - 1; i >= 0; i--)
                try { _nativeCharacterShadows[i].Dispose(); }
                catch (Exception failure) { failures.Add(failure); }
            _nativeCharacterShadows.Clear();
            try { _nativeCharacterShadowResources?.Dispose(); }
            catch (Exception failure) { failures.Add(failure); }
            _nativeCharacterShadowResources = null;
            if (failures.Count != 0) throw new AggregateException("Native character shadow teardown failed.", failures);
        }

        private readonly LiveNativeShaderLibrary _propCharacterShaders = new LiveNativeShaderLibrary(Array.Empty<Shader>());
        private Shader ResolveNativePropShader(Shader source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            string identity = LiveNativeShaderLibrary.NativeIdentity(source.name);
            return identity.StartsWith("Gallop/3D/Chara/", StringComparison.Ordinal)
                || identity.StartsWith("Gallop/3D/Live/Chara/", StringComparison.Ordinal)
                || identity == "Cygames/Effect/ZIgnore/TransparentZIgnore"
                ? _propCharacterShaders.Require(identity) : StageController.ResolveNativeShader(source);
        }

        private void ApplyFacial(FacialDataUpdateInfo info, float time, int slot)
        {
            if (slot < 0 || slot >= CharaContainerScript.Count) return;
            var mask = _nativeSystemTextOwners.TryGetValue(slot, out var owner)
                ? owner.FacialMask : FaceDrivenKeyTarget.FacialUpdateMask.None;
            foreach (var container in ActorModels(slot))
                container.FaceDrivenKeyTarget.AlterUpdateFacialNew(ref info, time, mask);
            // The ordinary tail payload has no model consumer yet. Do not fabricate one
            // or null its authored key; that future consumer must consult OwnsTail only.
        }

        // Ordinary ripSync/ripSync2 share the selected song-part mask (October 0x4D8B5CF).
        // This is independent of the separate LipSyncPattern consumer.
        private void ApplyLipSync(LiveTimelineKeyIndex keyData, float liveTime)
        {
            var prevKey = keyData.prevKey as LiveTimelineKeyLipSyncData;
            var curKey = keyData.key as LiveTimelineKeyLipSyncData;
            for (int k = 0; k < charaObjs.Count && k < CharaContainerScript.Count; k++)
                foreach (var container in ActorModels(k))
                {
                    var face = container.FaceDrivenKeyTarget;
                    if (face.lockMouth) continue;
                    var targets = curKey.GetCharacterFlag(SongPartVariationId);
                    face.AlterUpdateAutoLip(prevKey, curKey, liveTime,
                        LiveCharaSlots.Contains(targets, k) ? 1f : 0f);
                }
        }

        private readonly Dictionary<int, System.Data.DataRow> _cameraPaletteRows = new Dictionary<int, System.Data.DataRow>();

        private bool TryGetCameraBackgroundPalette(LiveTimelineDefine.ColorType type, int slot, out Color color)
        {
            return LiveCameraBackgroundColor.TryReadSelectedPalette(_liveCharacterEntries, type, slot, id =>
            {
                if (!_cameraPaletteRows.TryGetValue(id, out var row))
                {
                    row = UmaDatabaseController.Instance.ReadCharaDataById(id);
                    _cameraPaletteRows.Add(id, row);
                }
                return row;
            }, out color);
        }

        private bool TryGetCharacterPalette(LiveTimelineDefine.ColorType type, int slot, out Color color)
        {
            color = default;
            if (slot < 0 || slot >= _liveCharacterEntries.Length) return false;
            var character = _liveCharacterEntries[slot];
            return character != null && !character.IsMob
                && LiveCharacterColor.TryReadPalette(UmaDatabaseController.ReadCharaData(character), type, out color);
        }

        public void SetEnableTimelineGlobalRimParam(bool enable) => _enableTimelineGlobalRimParam = enable;

        private LiveCharacterMaterialState MaterialState(UmaContainerCharacter container)
        {
            if (!_characterMaterialStates.TryGetValue(container, out var state))
                _characterMaterialStates.Add(container, state = new LiveCharacterMaterialState());
            return state;
        }

        private void InitializeNativeEyeCameras()
        {
            var rates = _liveTimelineControl.data.characterSettings?.EyeReflectionTextureSizeRateArray;
            for (int slot = 0; slot < _nativeActors.Count; slot++)
            {
                int rate = rates != null && slot < rates.Length ? rates[slot] : 0;
                foreach (var model in _nativeActors[slot].Models)
                {
                    model.Container.InitializeNativeEyeReflection(rate, NativeLayers);
                    if (model.Container.NativeEyeReflection != null)
                        RenderSession.BindEyeCamera(model.Container.NativeEyeReflection.Camera);
                }
            }
            _previousEyeStateProvider = _liveTimelineControl.NativeEyeCameraStateProvider;
            _nativeEyeStateProvider = NativeEyeCameraState;
            _liveTimelineControl.NativeEyeCameraStateProvider = _nativeEyeStateProvider;
            _liveTimelineControl.OnUpdateNativeEyeCamera += ApplyNativeEyeCamera;
            _liveTimelineControl.OnUpdateNativeEyeCameraScale += ApplyNativeEyeCameraScale;
        }
        private LiveNativeEyeReflectionState? NativeEyeCameraState(int slot)
        {
            var container = slot >= 0 && slot < CharaContainerScript.Count ? CharaContainerScript[slot] : null;
            return container?.NativeEyeReflection != null && !container.NativeEyeReflection.IsDisposed
                ? container.NativeEyeReflection.State : (LiveNativeEyeReflectionState?)null;
        }
        private void ApplyNativeEyeCamera(int slot, LiveNativeEyeReflectionState state)
        {
            foreach (var container in ActorModels(slot)) container.UpdateNativeEyeReflection(state);
        }
        private void ApplyNativeEyeCameraScale(int slot, float scale)
        {
            foreach (var container in ActorModels(slot))
            {
                if (container.NativeEyeReflection == null || container.NativeEyeReflection.IsDisposed) continue;
                var state = container.NativeEyeReflection.State;
                state.LocalScale = scale;
                container.UpdateNativeEyeReflection(state);
            }
        }
        private void ReleaseNativeEyeProviders()
        {
            if (_liveTimelineControl != null)
            {
                _liveTimelineControl.OnUpdateNativeEyeCamera -= ApplyNativeEyeCamera;
                _liveTimelineControl.OnUpdateNativeEyeCameraScale -= ApplyNativeEyeCameraScale;
                if (_nativeEyeStateProvider != null && _liveTimelineControl.NativeEyeCameraStateProvider == _nativeEyeStateProvider)
                    _liveTimelineControl.NativeEyeCameraStateProvider = _previousEyeStateProvider;
            }
            _nativeEyeStateProvider = _previousEyeStateProvider = null;
        }

        private void InitializeNativeMotionProviders()
        {
            if (_nativeMotionConnection != null || _nativeMotionTimeline != null)
                throw new InvalidOperationException("Native motion providers are already bound.");
            if (_liveTimelineControl == null) throw new InvalidOperationException("Native motion timeline is missing.");
            // Retain every original actor/outfit slot, even when it has no active override.
            // Validation precedes allocation; damaged reserved models are never compacted.
            _nativeSystemTextModels = CaptureNativeSystemTextModels();
            _nativeSystemTextIndex = UmaViewerMain.Instance.AbList;
            _nativeSystemTextPersistentPath = Config.Instance.MainPath;
            var bindings = new List<LiveResourceBinding>();
            if (ResourcePlan != null)
                foreach (var request in ResourcePlan.Resources)
                    if (request.Resolution.Status == LiveResourceStatus.Found && request.Resolution.Location.AssetPath != null)
                        bindings.Add(new LiveResourceBinding(request.Resolution.RequestedPath,
                            request.Resolution.Location.CatalogKey, request.Resolution.Location.AssetPath));
            if (NativeSystemTextContainerBindings != null) bindings.AddRange(NativeSystemTextContainerBindings);
            _nativeSystemTextBindings = bindings.ToArray();
            // Validate the exact admitted packed mappings, without loading any facial asset.
            _ = new LiveResourceIndex(_nativeSystemTextIndex.Keys, _nativeSystemTextBindings);
            var connection = UmaDatabaseController.Instance.OpenLiveMasterReadConnection();
            try
            {
                LiveNativeDressDataExtension dresses;
                // Native LiveSettings.CreateDressDataExtension0x4D62CB0 consumes this
                // resource from the same indexed settings bundle as the live's own CSV.
                using (var resources = new LiveMovieAssetProvider(UmaViewerMain.Instance.AbList))
                using (var asset = resources.AcquireFromBundle("livesettings", "Live/Settings/dress_data_extension", typeof(TextAsset)))
                    dresses = LiveNativeDressDataExtension.Parse(((TextAsset)asset.Asset).text);
                var master = new LiveNativeMotionMaster(connection);
                _nativeMotionTimeline = _liveTimelineControl;
                _previousMotionMaster = _nativeMotionTimeline.NativeMotionMaster;
                _previousDressHandProvider = _nativeMotionTimeline.NativeDressHandProvider;
                _nativeDressHandProvider = dresses.Hand;
                _nativeMotionMaster = master; _nativeMotionConnection = connection;
                _nativeMotionTimeline.NativeMotionMaster = master;
                _nativeMotionTimeline.NativeDressHandProvider = _nativeDressHandProvider;
                _nativeMotionTimeline.OnNativeSystemTextSubMotionFrame += OnSystemTextSubMotionFrame;
                _nativeMotionTimeline.OnNativeSystemTextReset += OnSystemTextReset;
                _nativeMotionTimeline.OnNativeBodyMotionsSampled += SampleNativeSystemText;
            }
            catch (Exception startup)
            {
                var failures = new List<Exception> { startup };
                bool ownsConnection = ReferenceEquals(_nativeMotionConnection, connection);
                try { ReleaseNativeMotionProviders(); } catch (Exception cleanup) { failures.Add(cleanup); }
                if (!ownsConnection)
                    try { connection.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
                if (failures.Count > 1) throw new AggregateException("Native motion provider startup and rollback failed.", failures);
                throw;
            }
        }

        private LiveLoadedModelParts[][] CaptureNativeSystemTextModels()
        {
            if (_nativeActors.Count != CharaContainerScript.Count)
                throw new InvalidOperationException("Native facial actor slots do not match the complete live cast.");
            var result = new LiveLoadedModelParts[_nativeActors.Count][];
            for (int slot = 0; slot < result.Length; slot++)
            {
                var actor = _nativeActors[slot];
                if (actor == null || actor.Plan == null || actor.CurrentModel == null
                    || actor.Models.Count != actor.Plan.Models.Count)
                    throw new InvalidOperationException("Native facial actor is uninitialized at slot " + slot);
                result[slot] = actor.Models.ToArray();
                LiveNativeSystemTextOwner.ValidateReservedModels(result[slot]);
                for (int outfit = 0; outfit < result[slot].Length; outfit++)
                    if (!ReferenceEquals(result[slot][outfit].Plan, actor.Plan.Models[outfit]))
                        throw new InvalidOperationException("Native facial reserved model order changed at actor " + slot + ", outfit " + outfit);
            }
            return result;
        }
        private LiveLoadedModelParts[] RequireNativeSystemTextActor(int slot)
        {
            if (_nativeSystemTextModels == null || slot < 0 || slot >= _nativeSystemTextModels.Length
                || _nativeActors.Count != _nativeSystemTextModels.Length || CharaContainerScript.Count != _nativeActors.Count)
                throw new InvalidOperationException("Native system-text frame has no original actor slot " + slot);
            var actor = _nativeActors[slot];
            var models = _nativeSystemTextModels[slot];
            if (actor == null || actor.CurrentModel == null || actor.Models.Count != models.Length
                || actor.Plan == null || actor.Plan.Models.Count != models.Length)
                throw new InvalidOperationException("Native system-text actor was released/replaced at slot " + slot);
            LiveNativeSystemTextOwner.ValidateReservedModels(models);
            for (int outfit = 0; outfit < models.Length; outfit++)
                if (!ReferenceEquals(models[outfit], actor.Models[outfit]) || !ReferenceEquals(models[outfit].Plan, actor.Plan.Models[outfit]))
                    throw new InvalidOperationException("Native system-text reserved model was replaced at actor " + slot + ", outfit " + outfit);
            return models;
        }
        private void OnSystemTextSubMotionFrame(int slot, LiveNativeSystemTextFrame frame)
        {
            var models = RequireNativeSystemTextActor(slot);
            if (_nativeSystemTextOwners.TryGetValue(slot, out var owner))
            {
                owner.Accept(frame);
                return;
            }
            // False is a real Stop for an existing owner, but must not load resources or
            // require a tail/face factory for an actor which has never used this override.
            if (!frame.UseOverrideFacialMotion) return;
            if (_nativeMotionConnection == null || _nativeMotionConnection.State != System.Data.ConnectionState.Open)
                throw new InvalidOperationException("Native system-text lost its live-owned read-only motion master.");
            bool newResources = _nativeSystemTextResources == null;
            var resources = _nativeSystemTextResources;
            try
            {
                // Same configured persistent directory as Builder's installed camera/quality
                // readers. ReadInstalled locates the real DOTween ScriptableObject itself.
                var settings = _nativeSystemTextSettings ?? LiveNativeSystemTextTweenSettings.ReadInstalled(_nativeSystemTextPersistentPath);
                resources = resources ?? LiveNativeSystemTextResources.FromInstalled(_nativeSystemTextIndex,
                    _nativeMotionConnection, _nativeSystemTextBindings);
                owner = LiveNativeSystemTextOwner.Create(resources, models,
                    model => LiveNativeSystemTextTarget.Create(model, resources, settings, _ => _nativeSystemTextClock.Value));
                owner.Accept(frame);
                _nativeSystemTextClock.Bind(settings);
                _nativeSystemTextOwners.Add(slot, owner);
                _nativeSystemTextOwnerOrder.Add(slot);
                _nativeSystemTextResources = resources; _nativeSystemTextSettings = settings;
            }
            catch (Exception startup)
            {
                var failures = new List<Exception> { startup };
                _nativeSystemTextOwners.Remove(slot); _nativeSystemTextOwnerOrder.Remove(slot);
                try { owner?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
                if (newResources)
                    try { resources?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
                if (failures.Count > 1) throw new AggregateException("Native system-text actor startup and rollback failed.", failures);
                throw;
            }
        }
        private void OnSystemTextReset(int slot)
        {
            if (_nativeSystemTextModels == null || slot < 0 || slot >= _nativeSystemTextModels.Length)
                throw new InvalidOperationException("Native system-text reset has no original actor slot " + slot);
            if (_nativeSystemTextOwners.TryGetValue(slot, out var owner)) owner.Reset();
        }
        private void SampleNativeSystemText()
        {
            // Control emits this AFTER all actor body samplers, BEFORE ordinary facial/lip
            // delivery. IK later corrects body limbs only; no late body resampling follows.
            foreach (int slot in _nativeSystemTextOwnerOrder) RequireNativeSystemTextActor(slot);
            foreach (int slot in _nativeSystemTextOwnerOrder) _nativeSystemTextOwners[slot].SampleAccepted();
        }

        private void ReleaseNativeMotionProviders()
        {
            var failures = new List<Exception>();
            var timeline = _nativeMotionTimeline; _nativeMotionTimeline = null;
            if (timeline != null)
            {
                timeline.OnNativeSystemTextSubMotionFrame -= OnSystemTextSubMotionFrame;
                timeline.OnNativeSystemTextReset -= OnSystemTextReset;
                timeline.OnNativeBodyMotionsSampled -= SampleNativeSystemText;
                if (ReferenceEquals(timeline.NativeMotionMaster, _nativeMotionMaster))
                    timeline.NativeMotionMaster = _previousMotionMaster;
                if (_nativeDressHandProvider != null && timeline.NativeDressHandProvider == _nativeDressHandProvider)
                    timeline.NativeDressHandProvider = _previousDressHandProvider;
            }
            _nativeMotionMaster = _previousMotionMaster = null;
            _nativeDressHandProvider = _previousDressHandProvider = null;
            for (int i = _nativeSystemTextOwnerOrder.Count - 1; i >= 0; i--)
                try { _nativeSystemTextOwners[_nativeSystemTextOwnerOrder[i]].Dispose(); }
                catch (Exception cleanup) { failures.Add(cleanup); }
            _nativeSystemTextOwnerOrder.Clear(); _nativeSystemTextOwners.Clear();
            var resources = _nativeSystemTextResources; _nativeSystemTextResources = null;
            try { resources?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            _nativeSystemTextSettings = null; _nativeSystemTextClock.Reset();
            _nativeSystemTextModels = null; _nativeSystemTextIndex = null;
            _nativeSystemTextBindings = null; _nativeSystemTextPersistentPath = null;
            var connection = _nativeMotionConnection; _nativeMotionConnection = null;
            try { connection?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            if (failures.Count != 0) throw new AggregateException("Native motion/facial provider teardown failed.", failures);
        }

        private void BindNativeCharacterProviders(UmaContainerCharacter container)
        {
            if (_nativeCharacterProviders.ContainsKey(container)) return;
            var state = MaterialState(container);
            // GetCharacterAlpha0x1F86A80 reads _charaColor.a at0x404. This is retained
            // per-model state, not the alpha sampled from an arbitrary renderer material.
            Func<float> alpha = () => state.Value.Color.a;
            Func<float> scale = () => Time.timeScale; // UpdateTearAnimation reads Unity's engine timescale directly.
            _nativeCharacterProviders.Add(container, (container.NativeCharacterAlpha, container.NativeEngineTimeScale, alpha, scale));
            container.NativeCharacterAlpha = alpha;
            container.NativeEngineTimeScale = scale;
        }

        private void ReleaseNativeCharacterProviders()
        {
            foreach (var pair in _nativeCharacterProviders)
            {
                if (pair.Key == null) continue;
                if (pair.Key.NativeCharacterAlpha == pair.Value.alpha) pair.Key.NativeCharacterAlpha = pair.Value.previousAlpha;
                if (pair.Key.NativeEngineTimeScale == pair.Value.scale) pair.Key.NativeEngineTimeScale = pair.Value.previousScale;
            }
            _nativeCharacterProviders.Clear();
        }

        private PropCharacterMaterialState? GetPropCharacterMaterialState(int slot)
        {
            var container = slot >= 0 && slot < CharaContainerScript.Count ? CharaContainerScript[slot] : null;
            return container != null ? MaterialState(container).Value : (PropCharacterMaterialState?)null;
        }

        private void ApplyGlobalLight(ref GlobalLightUpdateInfo info)
        {
            if (_globalLightBlock == null) _globalLightBlock = new MaterialPropertyBlock();
            // October0x4D2B540 iterates every model in each selected actor's array.
            // Rim delivery is a separate Director gate; direction always updates.
            for (int slot = 0; slot < CharaContainerScript.Count; slot++)
            {
                if (!LiveCharaSlots.Contains(info.flags, slot)) continue;
                if (slot < _nativeActors.Count && _nativeActors[slot] != null)
                {
                    var models = _nativeActors[slot].Models;
                    for (int m = 0; m < models.Count; m++) ApplyGlobalLightContainer(models[m].Container, ref info);
                    if (_nativeActors[slot].TryGetComponent<OfflineLiveVisual>(out var visual))
                    {
                        var direction = LiveCharacterMaterialState.Direction(info.lightRotation);
                        foreach (var part in visual.Parts)
                        {
                            if (!part) continue;
                            if (_enableTimelineGlobalRimParam)
                                LiveCharacterMaterialState.ApplyRim(part, info, _globalLightBlock);
                            part.GetPropertyBlock(_globalLightBlock);
                            _globalLightBlock.SetFloat("_UseOriginalDirectionalLight", 1);
                            _globalLightBlock.SetVector("_OriginalDirectionalLightDir", direction);
                            var mat = part.sharedMaterial;
                            if (mat && mat.HasProperty("_GlobalRimRate") && mat.HasProperty("_GlobalSpecRate") && mat.HasProperty("_GlobalRimShadowRate"))
                            {
                                // CGSS/Opaque Cutt input: retain its global rates unless Live authors a replacement.
                                _globalLightBlock.SetVector("_CGSSGlobalLightDir", direction);
                                _globalLightBlock.SetVector("_CGSSGlobalLightRates", new Vector4(mat.GetFloat("_GlobalRimRate"),
                                    _enableTimelineGlobalRimParam ? info.globalRimShadowRate : mat.GetFloat("_GlobalRimShadowRate"),
                                    mat.GetFloat("_GlobalSpecRate"), 1));
                            }
                            part.SetPropertyBlock(_globalLightBlock);
                        }
                    }
                }
                else ApplyGlobalLightContainer(CharaContainerScript[slot], ref info);
            }
        }

        private void ApplyGlobalLightContainer(UmaContainerCharacter container, ref GlobalLightUpdateInfo info)
        {
            if (container == null) return;
            var state = MaterialState(container);
            state.SetLight(info.lightRotation);
            Vector3 direction = LiveCharacterMaterialState.Direction(info.lightRotation);
            if (_enableTimelineGlobalRimParam)
            {
                var renderers = container.Renderers;
                for (int r = 0; r < renderers.Count; r++)
                    LiveCharacterMaterialState.ApplyRim(renderers[r], info, _globalLightBlock);
            }
            if (container.NativeLiveParts != null) state.ApplyBodyDirection(container.NativeLiveParts.Materials);
            else
            {
                foreach (var renderer in container.Renderers)
                    foreach (var material in renderer.materials)
                    {
                        if (LiveFaceLighting.IsFaceMaterial(material)) continue;
                        material.SetFloat("_UseOriginalDirectionalLight", 1);
                        material.SetVector("_OriginalDirectionalLightDir", direction);
                    }
            }
            container.SetLiveGlobalLightDirection(direction);
        }

        private void ApplyCharacterColor(ref BgColor1UpdateInfo info)
        {
            if (NativeRenderingRequested && ApplyNativeCharacterShadowColor(info)) return;
            if (_liveTimelineControl?.liveCharactorLocators == null) return;
            if (_characterColorBlock == null) _characterColorBlock = new MaterialPropertyBlock();
            var locators = _liveTimelineControl.liveCharactorLocators;
            for (int l = 0; l < locators.Length; l++)
            {
                if (!(locators[l] is LiveTimelineCharaLocator character) || character.UmaContainer == null) continue;
                int slot = LiveCharaSlots.Index(character.liveCharaStandingPosition);
                if (slot < _nativeActors.Count && _nativeActors[slot] != null)
                {
                    var models = _nativeActors[slot].Models;
                    for (int m = 0; m < models.Count; m++) ApplyCharacterColorContainer(models[m].Container, slot, ref info);
                }
                else if (slot >= 0 && slot < CharaContainerScript.Count)
                    ApplyCharacterColorContainer(CharaContainerScript[slot], slot, ref info);
            }
        }

        private void ApplyCharacterColorContainer(UmaContainerCharacter container, int slot, ref BgColor1UpdateInfo info)
        {
            if (container == null) return;
            int dressId = 0;
            if ((info.TargetDressIdArray?.Length ?? 0) > 0 && !_characterDressIds.TryGetValue(container, out dressId))
            {
                if (container.NativeLiveParts != null)
                    throw new InvalidOperationException("Native colour target lost its immutable dress context.");
                if (!LiveCharacterColor.TryResolveDressId(UmaDatabaseController.Instance.DressData,
                    container.CharaEntry?.Id ?? 0, container.VarCostumeIdLong, out dressId))
                    Debug.LogWarning("[Live] Character colour dress filter is unresolved for " + container.name
                        + "; no dress ID was guessed from a shared costume.");
                _characterDressIds.Add(container, dressId);
            }
            int characterId = slot < _nativeActors.Count ? _nativeActors[slot].Plan.Context.CharacterId : container.CharaEntry?.Id ?? 0;
            if (!LiveCharacterColor.Includes(info, slot, characterId, dressId)) return;
            Color color = LiveCharacterColor.Evaluate(info, slot, TryGetCharacterPalette);
            MaterialState(container).SetColor(color, info);
            var renderers = container.Renderers;
            for (int r = 0; r < renderers.Count; r++)
                LiveCharacterColor.Apply(renderers[r], info, color, _characterColorBlock);
            if (slot >= 0 && slot < _nativeActors.Count && _nativeActors[slot] &&
                _nativeActors[slot].CurrentContainer == container && _nativeActors[slot].TryGetComponent<OfflineLiveVisual>(out var visual))
            {
                // Never mutate the shared timeline event: subsequent native slots read the same struct.
                var local = info;
                float tint = OfflineLiveVisual.StageTint;
                if (!local.IsSilhouette && tint < 1f)
                {
                    color = OfflineLiveVisual.Tint(color, tint);
                    local.toonDarkColor = OfflineLiveVisual.Tint(local.toonDarkColor, tint);
                    local.toonBrightColor = OfflineLiveVisual.Tint(local.toonBrightColor, tint);
                }
                foreach (var part in visual.Parts) LiveCharacterColor.Apply(part, local, color, _characterColorBlock);
            }
        }

        public void InitializeCamera()
        {
            if (NativeRenderingRequested)
            {
                if (_cameraObjects != null) return;
                if (NativeCameraSettings == null || NativeQuality == null || NativeLayers == null
                    || _cameraNodes == null || _cameraNodes.Length != NativeCameraSettings.MainCameras.Count)
                    throw new InvalidOperationException("Native live camera settings must match the complete Director node array.");
                _cameraObjects = new Camera[_cameraNodes.Length];
                _cameraTransforms = new Transform[_cameraNodes.Length];
                for (int i = 0; i < _cameraNodes.Length; i++)
                {
                    var node = _cameraNodes[i];
                    if (node == null) throw new InvalidOperationException("Native live camera node is missing at " + i);
                    var camera = node.GetComponent<Camera>();
                    if (camera == null)
                    {
                        var candidates = node.GetComponentsInChildren<Camera>(true);
                        if (candidates.Length != 1)
                            throw new InvalidOperationException("Native live camera node has no unique camera at " + i);
                        camera = candidates[0];
                    }
                    var settings = NativeCameraSettings.MainCameras[i];
                    if (camera.name != settings.Name)
                        throw new InvalidOperationException("Native camera ordinal differs from the installed Director: " + i);
                    settings.Apply(camera);
                    camera.clearFlags = CameraClearFlags.SolidColor; // InitializeCamera0x4D25C43.
                    camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
                    _cameraObjects[i] = camera;
                    _cameraTransforms[i] = camera.transform;
                }
                return;
            }
            if (_cameraObjects == null)
            {
                _cameraObjects = new Camera[_cameraNodes.Length + 1];
                _cameraTransforms = new Transform[_cameraNodes.Length + 1];
                for (int i = 0; i < _cameraNodes.Length; i++)
                {
                    GameObject gameObject = _cameraNodes[i];
                    // Debug-load robustness: re-entering the LiveScene via an in-editor DebugAutoLoadLive can
                    // leave a stale/destroyed camera node, which threw MissingReferenceException here and aborted
                    // the whole live-load coroutine. Skip null/destroyed nodes (no-op on the normal load path,
                    // which has no null nodes). Matches the prior debug-load null-safety guards.
                    if (gameObject == null)
                    {
                        continue;
                    }
                    Camera camera = gameObject.GetComponent<Camera>();
                    if (camera == null)
                    {
                        camera = gameObject.GetComponentInChildren<Camera>();
                    }
                    if (camera == null)
                    {
                        continue;
                    }
                    //camera.cullingMask = num;
                    _cameraObjects[i] = camera;
                    _cameraTransforms[i] = camera.transform;

                    // Phase 1: enable HDR + URP post-processing on every live camera so the
                    // stage Volume (bloom/grade) actually renders. The model viewer's camera is
                    // left untouched (it never enables renderPostProcessing).
                    if (camera != null)
                    {
                        camera.allowHDR = true;
                        var camData = camera.GetUniversalAdditionalCameraData();
                        if (camData != null)
                        {
                            camData.renderPostProcessing = true;
                        }
                        // The live runs with Unity's bright Default-Skybox + no bg-dome, so when the
                        // camera tilts up it fills the frame with a bright daytime sky that bloom then
                        // washes to pale. The game uses a dark night backdrop — clear to a dark night
                        // colour instead (the festival structures/characters render on top). The
                        // BgColor timeline can still override backgroundColor if/when it's driven.
                        camera.clearFlags = CameraClearFlags.SolidColor;
                        camera.backgroundColor = new Color(0.03f, 0.03f, 0.06f, 1f);
                    }
                }
            }

            SetupLivePostProcessing();
        }

        // Live-scoped post-processing. Creates a global URP Volume parented under the Director, so
        // it is destroyed with the live and never affects the model viewer. Carries the ported Screen-blend
        // Bloom plus the legacy ColorAdjustments/PostFilm mapping. No additional URP tonemapper
        // is added; the final grade has not yet been verified against the active native live path.
        // The PostFilm
        // timeline (AlterUpdate_PostFilm -> ApplyPostFilm) drives the Vignette/colour on top.
        private Volume _livePostVolume;
        private ColorAdjustments _liveColorAdjustments;
        private Vignette _liveVignette;
        private Color _baseColorFilter = Color.white;
        // Ambient state cached on live entry so ExitLive can restore it. The live scene ships with
        // ambientMode=Skybox (the Unity default), whose bright daytime skybox adds a warm/grey wash
        // over the stage. The game's own stage lighting drives _AmbientColor on stage shaders
        // (StageController.SetStageAmbientColor) and does NOT use Unity's global ambient at all — so
        // during the live we set ambientMode=Flat + ambientLight=black to suppress the skybox
        // contribution. Without this the port renders ~47 luma too warm (R>B) vs the game at the
        // same frame. Provenance: 2026-10-07 same-timestamp comparison vs the real game (not_working.md
        // §"SAME-TIMESTAMP COMPARISON").
        private UnityEngine.Rendering.AmbientMode _savedAmbientMode;
        private Color _savedAmbientLight;
        private UnityEngine.Material _savedSkybox;
        private UnityEngine.Rendering.SphericalHarmonicsL2 _savedAmbientProbe;
        private bool _vrmAmbientOverridden;

        private void SetupLivePostProcessing()
        {
            if (_livePostVolume != null)
            {
                return;
            }

            var go = new GameObject("LivePostProcessing");
            go.transform.SetParent(transform, false);

            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1000f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.profile = profile;

            // Authentic game bloom = the custom Screen-blend FastBloom (LiveBloomRenderFeature), NOT
            // URP's Bloom. The params are loaded from DECODED game data
            // (StreamingAssets/live_bloom_config.json, emitted by decoded/MaybeUseful/emit_bloom_config.py
            // from the game's DofDiffusionBloomOverlayParam) — no hardcoded literals here. The feature
            // self-gates to live cameras and is disabled in ExitLive.
            // Provenance: decoded/LIVE_POST_AMBIENT_BODIES.md, decoded/LIVE_BLOOM_PORT.md.
            Gallop.RenderPipeline.LiveBloomRenderFeature.EnableFromConfig();
            // Post-DOF overlay (emoji discs + face-gag marks): sharp over a defocused bg, occluded by
            // the hands — the game draws its overlay work after the post chain. Registry starts empty.
            Gallop.Live.LiveEffectController.ClearPostFxRegistry();
            Gallop.RenderPipeline.LivePostFxRenderFeature.Active = true;
            // Suppress Unity's default skybox ambient (warm/grey) during the live — the game's
            // stage lighting drives _AmbientColor on stage shaders directly and does not use
            // Unity's global ambient. Cache for restoration in ExitLive.
            _savedAmbientMode = RenderSettings.ambientMode;
            _savedAmbientLight = RenderSettings.ambientLight;
            _savedSkybox = RenderSettings.skybox;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            // Dim neutral fill — not black (that kills character lighting) and not the warm
            // skybox default (that washes the scene +19 R / −47 B vs the game). The game's
            // stage shaders use _AmbientColor (driven by StageController from BgBL) and don't
            // use Unity's ambient; but the port's character/toon shaders DO use it for fill.
            // A dim cool-grey keeps characters visible without the warm wash.
            RenderSettings.ambientLight = new Color(0.15f, 0.15f, 0.2f, 1f);

            // Compatibility choice: no additional URP tonemapper. The native live camera's final
            // color pipeline still needs validation; missing extracted programs do not prove absence
            // of tone mapping. See docs/LIVE_FIDELITY_STATUS.md.

            // NEUTRAL base grade. The game DISABLES Exposure/ToneCurve/ColorCorrection for a live
            // (ExposureParam/ToneCurveParam/ColorCorrectionParam IsEnable=0, Saturation=1) — the only
            // authentic live grade is the PostFilm vignette (driven below) over the ported bloom. So the
            // earlier eyeballed saturation +6 / postExposure +0.15 / warm colorFilter were non-authentic
            // and washed/over-saturated the frame. Hold the ColorAdjustments at URP-neutral (0/0/white);
            // the component stays so AlterUpdate_PostFilm can still drive Monochrome/Mul/Lerp paths.
            // Provenance: decoded/LIVE_POST_AMBIENT_BODIES.md §B.
            var colorAdjustments = profile.Add<ColorAdjustments>(false);
            colorAdjustments.postExposure.Override(0f);
            colorAdjustments.saturation.Override(0f);
            _baseColorFilter = Color.white;
            colorAdjustments.colorFilter.Override(_baseColorFilter);
            _liveColorAdjustments = colorAdjustments;

            // Vignette starts off; the PostFilm timeline (AlterUpdate_PostFilm -> OnUpdatePostFilm
            // -> ApplyPostFilm) drives its colour/intensity. 1083 uses filmMode=6 (VignetteMul).
            var vignette = profile.Add<Vignette>(false);
            vignette.color.Override(Color.black);
            vignette.intensity.Override(0f);
            vignette.smoothness.Override(0.4f);
            _liveVignette = vignette;

        // Depth of field — driven by AlterUpdate_PostEffectDOF -> OnUpdatePostEffectDOF -> ApplyDOF.
        // The game's DofDiffusionBloomOverlay pass uses a PIXEL-SPACE circle of confusion
        // (maxCoC = spread * screenHeight, up to ~1890 px at 1080p) which URP Bokeh cannot express.
        // LiveDofRenderFeature implements it directly (CoC from depth + disc blur, single pass).
        // Provenance: decoded_windows/RenderPipeline/DofDiffusionBloomOverlayPass.cs
        // (CalculateMaxCoc RVA 0x4B931A0); _dump_oct/shaders/asm/...PostDiffusionDofBloom_Rich.{3,5}.txt.

            _livePostVolume = volume;
        }

        // Maps the timeline DOF key onto the ported pixel-space CoC blur (LiveDofRenderFeature).
        //
        // DECODED from the game (source of truth):
        //   DofDiffusionBloomOverlayParam ctor: _dofFocalPoint 1.0, DofSmoothness 0.5, DofMaxBlurSpread 1.75
        //   CalculateMaxCoc (RVA 0x4B931A0): maxCoC = spread * screenHeight (pixels)
        //   PrepareDofParam (RVA 0x4B98C40): focal distance = distance(camera, focal target)
        //   Authored 1083 keys: blurSpread 0.5..1.75, forcalSize 10..30, smoothness 0.5
        public static float GetMaxForcalSize(LiveTimelineData timelineData)
        {
            // Native Director.GetMaxForcalSize (RVA 0x493F500): the authored limit has a 30-unit floor.
            return timelineData != null && timelineData.maxForcalSize >= 30f ? timelineData.maxForcalSize : 30f;
        }

        private void ApplyDOF(ref PostEffectDOFUpdateInfo info)
        {
            // LiveImageEffect initializes auto-disable (0x3BABC20). CameraData.UpdateImageEffectParameter
            // (0x4B756D0) bypasses DOF when DofFocalSize >= DofMaxFocalSize; bloom/diffusion stay enabled.
            float maxFocalSize = GetMaxForcalSize(_liveTimelineControl != null ? _liveTimelineControl.data : null);
            // No-stack guard: while the TiltShift focus-blur is active, suppress the DOF so the
            // background isn't double-blurred (TiltShift runs before this in AlterLateUpdate).
            if (!info.enabled || info.focalSize >= maxFocalSize || Gallop.RenderPipeline.TiltShiftRenderFeature.Active)
            {
                Gallop.RenderPipeline.LiveDofRenderFeature.Disable();
                return;
            }
            // Focus distance: the key's `charactor` flag names the target character(s) (1083 keys carry
            // charactor=1, attr=0x50000 = ENABLE_DOF|USE_LOOKAT). The distance is camera -> that character.
            //
            // Take the NEAREST matching locator, not the first: the locator array is ordered by stand
            // position, so [0] is a BACK dancer (measured 23.8 m) while the performer the camera is
            // actually framing is at ~8 m. Picking [0] inverted the blur (character soft, far stage
            // sharp) — the grid comparison at t=56 showed the reference's sharp centre cell (747)
            // against a soft one here (160).
            float focus = 12f;
            var camT = MainCameraTransform;
            if (camT != null && _liveTimelineControl != null && _liveTimelineControl.liveCharactorLocators != null)
            {
                float best = float.MaxValue;
                foreach (var loc in _liveTimelineControl.liveCharactorLocators)
                {
                    if (loc == null || !(loc is LiveTimelineCharaLocator cl)) continue;
                    if (!info.charactor.hasFlag(cl.liveCharaStandingPosition)) continue;
                    if (cl.UmaContainer == null) continue;
                    float d = Vector3.Distance(camT.position, cl.liveCharaChestPosition);
                    if (d < best) best = d;
                }
                if (best < float.MaxValue) focus = best;
            }
            // The game's CalculateMaxCoc: maxCoC = spread * screenHeight (pixels). The feature
            // multiplies the authored spread by Screen.height internally.
            Gallop.RenderPipeline.LiveDofRenderFeature.SetParams(
                Mathf.Clamp(focus, 0.3f, 300f),   // focusDistance
                info.blurSpread,                   // blurSpread -> MaxCoC = spread * screenHeight
                info.focalSize,                    // forcalSize (sharp-band width, world units)
                info.smoothness,                   // dofSmoothness
                info.foregroundSize,               // dofForegroundSize — caps the in-front CoC (program 13)
                0.8f,                              // nearClip (authored camera key)
                900f);                             // farClip
        }

        // DECODED: the game's own clamp (DofDiffusionBloomOverlayParam ctor). The authored 1083 keys
        // saturate it. Informational now — LiveDofRenderFeature applies the decoded formula directly.
        public const float DofMaxBlurSpread  = 1.75f;
        // RETIRED URP-Bokeh mapping knobs (kept so older references still compile).
        public const float DofFocalSizeRef   = 25f;
        public static float DofApertureMaxBlur = 0.5f;
        public static float DofApertureMinBlur = 8.0f;
        public static float DofFocalLengthFraction = 0.35f;

        // Maps the timeline's PostFilm grade onto the live URP Volume (LIGHTING_PORT_BODIES.md §D3).
        // The warm Bloom/ColorAdjustments base stays; this layers the timeline vignette / colour
        // overlay on top so the grade follows the song instead of being fully hardcoded.
        // Three stacked PostFilm layers (the game runs three independent film passes). Each layer's current
        // PostFilmUpdateInfo is cached here; CombinePostFilm() composites all three onto the live URP grade.
        private readonly PostFilmUpdateInfo[] _pfLayers = new PostFilmUpdateInfo[3];
        private readonly bool[] _pfLayerActive = new bool[3];
        // Strength of each colour-grade layer (Mul/Lerp/Add) when lerping the filter from white toward color0.
        // 0.5 reproduces the prior single-layer ApplyPostFilm exactly (layer-1-only is unchanged); layers 2 & 3
        // stack as additional MULTIPLIES (can only darken/tint, never brighten -> no wash regression). 🔧 the A/B
        // tuning knob — lower if 1083's 3-layer warm stack over-darkens close-ups.
        private const float PostFilmColorStrength = 0.5f;

        // Calibrated base grade. The game's post shaders are compiled, so the local post stack is a
        // reconstruction; measured against the official capture it renders under-saturated and cool
        // (saturation -8..-40, R-B warmth -9..-31 vs the reference). These knobs close that gap and are
        // applied AFTER the PostFilm combine so the per-frame layers cannot overwrite them.
        // 🔧 reconstruction values, calibrated to the 1083 reference (_dump_oct/LIGHTING_FINDINGS.md).
        public static float GradeSaturation = 0f;     // URP saturation, -100..100
        public static Color GradeTint = Color.white;  // multiplicative warm/cool tint

        private void StorePostFilmLayer(int layer, ref PostFilmUpdateInfo info)
        {
            if (layer < 0 || layer >= _pfLayers.Length) return;
            _pfLayers[layer] = info;
            _pfLayerActive[layer] = true;
            Gallop.RenderPipeline.LiveFilmLayer.Set(layer, info);
            CombinePostFilm();
        }

        // Composite the (up to) three film layers onto the neutral URP base: colour grades MULTIPLY together
        // (faithful to stacked film passes), Monochrome takes the strongest desaturation, Vignette the
        // strongest ring. All layers off / power 0 -> white filter + sat 0 + no vignette = the neutral base.
        private void CombinePostFilm()
        {
            Color filter = _baseColorFilter;
            float satReduce = 0f;
            // PostFilm vignettes — DECODED from Gallop/ImageEffects/Rich/PostBlit_Rich program 49:
            // each layer LERPS the frame toward its authored colour by (filmPower * gradient alpha) where
            // the gradient is `saturate(uv.y + postFilmOffsetParam.y)`. "VignetteAdd" is NOT an additive
            // term (an earlier revision treated it as `+ colour*strength`, which BRIGHTENED the band and
            // pushed the frame away from the reference). Up to two VignetteAdd/Lerp layers (A and B) plus
            // one VignetteMul layer; each keeps its OWN colour, power and offsetY.
            Color vigAddA = Color.black; float powA = 0f, offA = 0f; bool hasA = false;
            Color vigAddB = Color.black; float powB = 0f, offB = 0f; bool hasB = false;
            Color vigMulC = Color.white; float powC = 0f, offC = 0f; bool hasC = false;

            for (int L = 0; L < _pfLayers.Length; L++)
            {
                if (!_pfLayerActive[L]) continue;
                ref PostFilmUpdateInfo info = ref _pfLayers[L];
                // Decoded color vignettes render as ordered full-screen layers, not a trimmed vertical lerp.
                if (Gallop.RenderPipeline.LiveFilmLayer.Supports(info)) continue;
                float power = Mathf.Clamp01(info.filmPower);
                switch (info.filmMode)
                {
                    case PostFilmMode.VignetteLerp:
                    case PostFilmMode.VignetteAdd:
                        if (!hasA) { vigAddA = info.color0; powA = power; offA = info.filmOffsetParam.y; hasA = true; }
                        else if (!hasB) { vigAddB = info.color0; powB = power; offB = info.filmOffsetParam.y; hasB = true; }
                        break;
                    case PostFilmMode.VignetteMul:
                        vigMulC = info.color0; powC = power; offC = info.filmOffsetParam.y; hasC = true;
                        break;
                    case PostFilmMode.Monochrome:
                        satReduce = Mathf.Max(satReduce, power);
                        break;
                    case PostFilmMode.Mul:
                    case PostFilmMode.Lerp:
                    case PostFilmMode.Add:
                        Color tint = Color.Lerp(Color.white, info.color0, power * PostFilmColorStrength);
                        filter = new Color(filter.r * tint.r, filter.g * tint.g, filter.b * tint.b, 1f);
                        break;
                }
            }

            if (_liveColorAdjustments != null)
            {
                // Fold in the calibrated base grade last, so the animated PostFilm layers can't wipe it.
                filter = new Color(filter.r * GradeTint.r, filter.g * GradeTint.g,
                                   filter.b * GradeTint.b, 1f);
                _liveColorAdjustments.colorFilter.value = filter;
                _liveColorAdjustments.saturation.value =
                    Mathf.Clamp(Mathf.Lerp(0f, -100f, satReduce) + GradeSaturation, -100f, 100f);
            }
            // URP's radial Vignette is retired for the PostFilm vignette; LiveBloom's composite applies the
            // decoded per-layer lerp. Keep the URP vignette neutral.
            if (_liveVignette != null) _liveVignette.intensity.value = 0f;
            // Push the decoded layers: rgb = colour0, a = filmPower. PostVigParam carries each layer's own
            // authored offsetY (the gradient anchor).
            Gallop.RenderPipeline.LiveBloomRenderFeature.PostVigAdd  = new Color(vigAddA.r, vigAddA.g, vigAddA.b, hasA ? powA : 0f);
            Gallop.RenderPipeline.LiveBloomRenderFeature.PostVigAdd2 = new Color(vigAddB.r, vigAddB.g, vigAddB.b, hasB ? powB : 0f);
            Gallop.RenderPipeline.LiveBloomRenderFeature.PostVigMul  = new Color(vigMulC.r, vigMulC.g, vigMulC.b, hasC ? powC : 0f);
            Gallop.RenderPipeline.LiveBloomRenderFeature.PostVigParam = new Vector4(offA, offB, offC, 0f);
        }
        // RETIRED 2026-10-08: the vignette band-width fudge. The decoded PostBlit_Rich program 49 uses the
        // authored postFilmOffsetParam.y directly as a `saturate(uv.y + offset)` gradient — no re-scaling —
        // so this multiplier is no longer applied. Kept as a documented tombstone so the old calibration
        // history (intro navy / festival warm) is not silently lost.
        // private const float VignetteWidthScale = 1.6f;

        private MaterialPropertyBlock _charaFootLightBlock;

        private void ApplyCharaFootLight(ref CharaFootLightUpdateInfo info)
        {
            // October0x4D2A660 forwards the actor index directly, not a position enum ordinal.
            int slot = info.CharacterIndex;
            if (slot < 0 || slot >= CharaContainerScript.Count) return;
            if (_charaFootLightBlock == null) _charaFootLightBlock = new MaterialPropertyBlock();
            if (slot < _nativeActors.Count && _nativeActors[slot] != null)
            {
                var models = _nativeActors[slot].Models;
                for (int m = 0; m < models.Count; m++) ApplyCharaFootLightContainer(models[m].Container, ref info);
            }
            else ApplyCharaFootLightContainer(CharaContainerScript[slot], ref info);
        }

        private void ApplyCharaFootLightContainer(UmaContainerCharacter container, ref CharaFootLightUpdateInfo info)
        {
            if (container == null || container.Body == null) return;
            // BodyTransform=_bodyObject.transform (0x565A5B9..0x565A5E6), not an animated bone.
            float bodyWorldY = container.Body.transform.position.y;
            var renderers = container.Renderers;
            for (int r = 0; r < renderers.Count; r++)
                LiveCharaFootLight.Apply(renderers[r], bodyWorldY, info, _charaFootLightBlock);
        }

        // Live-scoped global fog (decoded GlobalFog channel, 1083: 74 animated keys). Two parts:
        //  (1) Unity RenderSettings.fog — the FAITHFUL mapping (mode/colour/range), for any fog-aware shader.
        //      In live10129 ALL loaded stage shaders are unlit-NoFog (verified in-engine), so this alone is
        //      inert here — kept anyway because it's correct + costless for fog-aware content.
        //  (2) A conservative visible approximation: tint the live cameras' SolidColor night backdrop toward
        //      the (dimmed) animated fog colour, so the 74 fog keys produce a shifting atmospheric backdrop in
        //      up-shots / behind the stage instead of doing nothing. Tunables below.
        private const float FogBgDim = 0.13f;    // 🔧 how bright the fog colour reads on the backdrop
        private const float FogBgBlend = 0.55f;  // 🔧 lerp from base night colour toward the fog tint
        // DECODED mechanism (2026-06-24, decode-research workflow): the game's GlobalFog post-pass is
        // `out = lerp(fogColor, scene, fogFactor)`, fogFactor=exp(-depth·density) — the navy sky DOME (depth ~550,
        // density 0.010) fogs almost fully toward the animated fog colour, which EVENS the dome's dark-zenith
        // gradient (kills the "weird oval") and tints the sky. Provenance: son1083 globalFogDataLists (per-key
        // colour, animated blue↔violet); GlobalFog shader (Gallop__ImageEffects__GlobalFog.dxasm program 2/3).
        // STRENGTH (🔧 the one tuning knob): FULL colour (1.0) over-BLUED the festival sky (the game's festival sky
        // is DARK, the violet plateau lighter — the official's purple is the magenta STAGE LIGHTING on the haze,
        // which we don't have); the old 0.18 CRUSHED it. **0.4** = the atmospheric middle: a DIMMED fog colour
        // (dark-navy) the dome fogs to UNIFORMLY (oval gone, sky not crushed) while the bright/near lanterns + chars
        // survive (depth-gated). Calibrated to D:/ppap festival (dark sky) + the "fix blue background" feedback.
        // 2026-06-24: RE-EVALUATED for the real HEIGHT fog (IDA-decoded). The dim was a band-aid for the WRONG
        // uniform depth-fog model, which fogged the WHOLE sky (incl. the high zenith) to the blue colour -> the
        // dim tried to keep that from over-bluing. With the correct half-space height fog the upper sky is unfogged
        // by construction (only the horizon band hazes), so the colour can be AUTHENTIC (1.0). Static (not const)
        // so it can be tuned at runtime; lower only if the horizon haze reads too saturated. 0.4/0.18 = stale.
        private static float FogDepthDim = 1.0f;  // 🔧 fog-colour strength (1.0 = authentic, faithful)
        private static readonly Color FogBaseNight = new Color(0.03f, 0.03f, 0.06f, 1f);
        private bool _fogWasEnabled;
        private bool _fogCached;
        private void ApplyGlobalFog(ref GlobalFogUpdateInfo info)
        {
            if (!_fogCached) { _fogWasEnabled = RenderSettings.fog; _fogCached = true; }
            if (!info.enabled)
            {
                RenderSettings.fog = false;
                Gallop.RenderPipeline.GlobalFogRenderFeature.Disable();
                return;
            }
            // (0) the look the game intends: a DEPTH-based post fog (Unity fog is inert here — all stage
            // shaders are NoFog). Far geometry fades toward a DIMMED fog colour so the distant crowd/lanterns/
            // dome sink into the dark; close characters stay clear. Dim so the haze reads dark, not bright blue.
            Color fogHaze = new Color(info.color.r * FogDepthDim, info.color.g * FogDepthDim, info.color.b * FogDepthDim, 1f);
            // FogMode enum value (Linear=1, Exponential=2, ExponentialSquared=3) — matches the decoded GlobalFog
            // DXBC (ieq cb0[143].x against 1/2/3) and the shader's mode thresholds.
            int mode = (int)info.fogMode;
            Gallop.RenderPipeline.GlobalFogRenderFeature.SetParams(mode, fogHaze, info.expDensity, info.start, info.end,
                info.isHeight, info.height, info.heightDensity, info.isDistance, info.startDistance);
            // (1) faithful Unity fog
            RenderSettings.fog = true;
            RenderSettings.fogMode = info.fogMode;
            RenderSettings.fogColor = info.color;
            if (info.fogMode == FogMode.Linear)
            {
                RenderSettings.fogStartDistance = info.start;
                RenderSettings.fogEndDistance = info.end;
            }
            else
            {
                RenderSettings.fogDensity = info.expDensity;
            }
            // (2) visible backdrop tint (only the SolidColor-clear live cameras)
            Color fogDim = new Color(info.color.r * FogBgDim, info.color.g * FogBgDim, info.color.b * FogBgDim, 1f);
            Color bg = Color.Lerp(FogBaseNight, fogDim, FogBgBlend);
            if (_cameraObjects != null)
            {
                // In the FAITHFUL cull-mask mode the timeline BgColor owns the live cameras' clear colour every
                // frame (AlterUpdate_CameraPos), so the fog backdrop must not overwrite ANY of them.
                bool faithful = Gallop.Live.Cutt.LiveTimelineControl.UseFaithfulCullMask;
                foreach (var cam in _cameraObjects)
                {
                    // Skip the active main-camera SHOWCASE (char-on-BgColor sections, e.g. the f4867-5071 purple
                    // split-screen). ApplyMainCameraShowcase clears it to the authored cameraPos BgColor; this
                    // fog backdrop runs AFTER it in AlterLateUpdate and would otherwise overwrite that colour with
                    // the dark night/fog tint every frame (-> the center panel went black instead of purple).
                    // The GlobalFog render pass already skips ShowcaseCamera; mirror that here.
                    if (!faithful && cam != null && cam.clearFlags == CameraClearFlags.SolidColor
                        && cam != Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.ShowcaseCamera)
                    {
                        cam.backgroundColor = bg;
                    }
                }
            }
        }

        // Screen-fade overlay (decoded Fade channel). A full-screen ScreenSpaceOverlay Image driven by the
        // fade key's colour (alpha = opacity) — intro black-in / outro fade / transition flashes. Lazily
        // created on the first fade key, destroyed in ExitLive (live-scoped). Priority above all live UI.
        private Canvas _fadeCanvas;
        private Image _fadeImage;
        private void ApplyFade(ref FadeUpdateInfo info)
        {
            if (_fadeImage == null)
            {
                if (info.fadeColor.a <= 0.001f) return; // nothing to show yet — don't allocate the overlay
                var go = new GameObject("LiveFadeOverlay");
                go.transform.SetParent(transform, false);
                _fadeCanvas = go.AddComponent<Canvas>();
                _fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                _fadeCanvas.sortingOrder = 32760; // above the live HUD/lyrics
                var imgGo = new GameObject("FadeImage");
                imgGo.transform.SetParent(go.transform, false);
                _fadeImage = imgGo.AddComponent<Image>();
                _fadeImage.raycastTarget = false;
                var rt = _fadeImage.rectTransform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            }
            _fadeImage.color = info.fadeColor;
        }

        private Gallop.RenderPipeline.LiveMultiCameraBloomContext _multiCameraBloomContext;

        private void ApplyMultiCameraBloom(ref PostEffectUpdateInfo_BloomDiffusion value, int cameraNo)
        {
            _multiCameraBloomContext?.Apply(ref value, cameraNo);
        }

        public void InitializeMultiCamera(LiveTimelineControl control)
        {
            var cameraCount = control.data.multiCameraSettings?.cameraNum ?? 0;
            if (NativeRenderingRequested)
            {
                if (cameraCount < 0 || NativeCameraSettings == null)
                    throw new InvalidOperationException("Native multicamera settings are unavailable.");
                var nativeCameras = new MultiCamera[cameraCount];
                _nativeInsetCameras = new Camera[cameraCount];
                var nativeRoot = new GameObject("NativeMultiCameras");
                nativeRoot.SetActive(false);
                nativeRoot.transform.SetParent(control.transform, false);
                try
                {
                    for (int i = 0; i < cameraCount; i++)
                    {
                        var nodes = InstantiateCameraHierarchy(NativeCameraSettings.InsetHierarchy, nativeRoot.transform);
                        var camera = nodes[NativeCameraSettings.InsetCamera.NodeIndex].gameObject.AddComponent<Camera>();
                        NativeCameraSettings.InsetCamera.Apply(camera);
                        var multi = camera.gameObject.AddComponent<MultiCamera>();
                        multi.Initialize(camera);
                        camera.depth = i + 1; // Native MultiCameraInitializer0x4DBCEF4.
                        nativeCameras[i] = multi;
                        _nativeInsetCameras[i] = camera;
                        control.MultiRecordFrames.Add(new List<LiveCameraFrame>());
                    }
                    control.SetMultiCamera(nativeCameras);
                    nativeRoot.SetActive(true);
                }
                catch { nativeRoot.SetActive(false); Destroy(nativeRoot); throw; }
                return;
            }
            MultiCamera[] cameras = new MultiCamera[cameraCount];
            var root = new GameObject("MultiCameras");
            root.transform.SetParent(control.transform);
            for (int i = 0; i < cameraCount; i++)
            {
                var camObj = new GameObject($"MultiCamera_{i}");
                camObj.transform.SetParent(root.transform);

                var cam = camObj.AddComponent<MultiCamera>();
                cam.Initialize();
                cameras[i] = cam;
                control.MultiRecordFrames.Add(new List<LiveCameraFrame>());
            }
            control.SetMultiCamera(cameras);
            _multiCameraBloomContext?.Dispose();
            var sourceCameras = new Camera[cameras.Length];
            for (int i = 0; i < cameras.Length; i++) sourceCameras[i] = cameras[i].GetCamera();
            _multiCameraBloomContext = new Gallop.RenderPipeline.LiveMultiCameraBloomContext(this, sourceCameras);
            control.OnUpdatePostBloomDiffusionMultiCamera -= ApplyMultiCameraBloom;
            control.OnUpdatePostBloomDiffusionMultiCamera += ApplyMultiCameraBloom;
        }

        private static Transform[] InstantiateCameraHierarchy(IReadOnlyList<LiveNativeCameraSettings.HierarchyNode> hierarchy, Transform parent)
        {
            var result = new Transform[hierarchy.Count];
            for (int i = 0; i < hierarchy.Count; i++)
            {
                var node = hierarchy[i];
                if (node.ParentIndex >= i || node.ParentIndex < -1)
                    throw new InvalidOperationException("Native camera hierarchy is not parent-first.");
                var child = new GameObject(node.Name).transform;
                child.SetParent(node.ParentIndex < 0 ? parent : result[node.ParentIndex], false);
                node.Apply(child);
                result[i] = child;
            }
            return result;
        }

        private void UpdateMainCamera()
        {
            if (_cameraObjects == null) return;
            for (int i = 0; i < _cameraNodes.Length; i++)
            {
                bool activeSelf = _cameraNodes[i].activeSelf;
                bool flag = i == _activeCameraIndex;
                _cameraNodes[i].SetActive(flag);
                if (i == 0 && activeSelf != flag && flag && _cameraLookAt != null)
                {
                    _cameraLookAt.ActivationUpdate();
                }
            }
            _mainCameraTransform = _cameraTransforms[_activeCameraIndex];
            RenderSession?.SetMainCamera(_cameraObjects[_activeCameraIndex]);
            _stageController?.BindBillboardCamera(_mainCameraTransform);
        }

        private void SetupCharacterLocator()
        {
            if (!_liveTimelineControl) return;
            for (int i = 0; i < CharaContainerScript.Count; i++)
            {
                var container = CharaContainerScript[i];
                container.LiveLocator = i < _nativeActors.Count && _nativeActors[i] != null
                    ? new LiveTimelineCharaLocator(charaObjs[i], _nativeActors[i]) : new LiveTimelineCharaLocator(container);
                container.LiveLocator.liveCharaStandingPosition = LiveCharaSlots.Position(i);
                _liveTimelineControl.liveCharactorLocators[i] = container.LiveLocator;
                container.LiveLocator.liveCharaInitialPosition = container.transform.position;
                foreach (var model in ActorModels(i)) model.LiveLocator = container.LiveLocator;
            }
        }

        private void InitializeNativeCommentary()
        {
            if (_nativeCommentary != null) throw new InvalidOperationException("Native commentary is already owned by this live.");
            var plan = NativeAudioPlan ?? throw new InvalidOperationException("Native commentary needs the preflight audio plan.");
            if (ResourcePlan == null || !ResourcePlan.LiveVariationsResolved || _liveTimelineControl.SheetSelection == null)
                throw new InvalidOperationException("Native commentary worksheet/variation context has not been resolved.");
            // Only selected phase entries are reachable. Alternate variants remain in the
            // source worksheet list, not mandatory cues in this live's immutable schedule.
            var tracks = new Dictionary<LiveTimelineWorkSheet, LiveNativeRosterCommentaryTrack>();
            for (int phase = 0; phase < (int)LiveTimelineDefine.SheetIndex.Max; phase++)
            {
                var sheet = _liveTimelineControl.SheetSelection.Get((LiveTimelineDefine.SheetIndex)phase);
                if (sheet == null || !sheet.enableAtRuntime || tracks.ContainsKey(sheet)) continue;
                int ordinal = _liveTimelineControl.data.worksheetList.IndexOf(sheet);
                var track = new LiveNativeRosterCommentaryTrack(ordinal + ":" + sheet.name + ":" + sheet.SheetVariationId,
                    sheet.VoiceKeys, ResourcePlan.LiveVariationIds.ToArray());
                tracks.Add(sheet, track);
            }
            var bound = plan.BindCommentary(tracks.Values.ToArray());
            bound.RequireReady();
            var session = new LiveNativeRosterCommentarySession(bound.Commentary);
            if (NativePlaybackPaused) session.Pause();
            NativeAudioPlan = bound;
            foreach (var pair in tracks) _nativeVoiceTracks.Add(pair.Key, pair.Value);
            _nativeCommentary = session;
            _liveTimelineControl.OnUpdateNativeVoice += ApplyNativeVoice;
        }
        private void ApplyNativeVoice(LiveTimelineWorkSheet sheet, int frame, float time)
        {
            if (_nativeCommentary == null || !_nativeVoiceTracks.TryGetValue(sheet, out var track))
                throw new InvalidOperationException("Native voice dispatch is outside this live's admitted worksheet schedule.");
            _nativeCommentary.Evaluate(track, frame, time);
        }
        private void ReleaseNativeCommentary()
        {
            if (_liveTimelineControl != null) _liveTimelineControl.OnUpdateNativeVoice -= ApplyNativeVoice;
            var session = _nativeCommentary; _nativeCommentary = null; _nativeVoiceTracks.Clear();
            session?.Dispose();
        }

        public void InitializeMusic(int songid, List<LiveCharacterSelect> characters)
        {
            if (NativeRenderingRequested)
            {
                var plan = NativeAudioPlan ?? throw new InvalidOperationException("Native live audio requires the exact preflight plan.");
                plan.RequireReady();
                if (plan.MusicResourceId != songid || plan.Vocals.Count != partInfo.SingerCount)
                    throw new InvalidOperationException("Native audio plan no longer matches the resolved music/song-part context.");
                if (_nativeCommentary == null || plan.Commentary == null)
                    throw new InvalidOperationException("Native commentary requires its bound worksheet schedule before music startup.");
                if (liveVocal.Count != 0 || liveMusic?.sourceList?.Count > 0)
                    throw new InvalidOperationException("This live already owns audio sources.");
                var acquired = new List<UmaViewerAudio.CuteAudioSource>();
                try
                {
                    var music = UmaViewerAudio.ApplySound(plan.Music, -1);
                    acquired.Add(music);
                    var vocals = new List<UmaViewerAudio.CuteAudioSource>();
                    foreach (var binding in plan.Vocals)
                    {
                        var sound = UmaViewerAudio.ApplySound(binding.Sound, binding.PartIndex);
                        acquired.Add(sound);
                        vocals.Add(sound);
                    }
                    liveMusic = music;
                    liveVocal.AddRange(vocals);
                }
                catch (Exception startup)
                {
                    var failures = new List<Exception> { startup };
                    for (int i = acquired.Count - 1; i >= 0; i--)
                        try { UmaViewerAudio.Release(acquired[i]); }
                        catch (Exception cleanup) { failures.Add(cleanup); }
                    if (failures.Count > 1) throw new AggregateException("Native audio startup and rollback failed.", failures);
                    throw;
                }
                return;
            }

            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i].CharaEntry.Name != "" && i < partInfo.SingerCount)
                {
                    var charaid = characters[i].CharaEntry.Id;

                    var entry = UmaViewerMain.Instance.AbSounds.FirstOrDefault(a => a.Name.Contains(string.Format(VOCAL_PATH, songid, charaid)) && a.Name.EndsWith("awb"));
                    if (entry == null)
                    {
                        List<UmaDatabaseEntry> entries = new List<UmaDatabaseEntry>();
                        foreach (var random in UmaViewerMain.Instance.AbSounds.Where(a => (a.Name.Contains(string.Format(RANDOM_VOCAL_PATH, songid)) && a.Name.EndsWith("awb"))))
                        {
                            entries.Add(random);
                        }
                        if (entries.Count > 0)
                        {
                            entry = entries[UnityEngine.Random.Range(0, entries.Count - 1)];
                        }
                    }

                    if (entry != null)
                    {
                        Debug.Log(entry.Name);
                        liveVocal.Add(UmaViewerAudio.ApplySound(entry.Name.Split('.')[0], i));
                    }
                }
            }


            liveMusic = UmaViewerAudio.ApplySound(string.Format(SONG_PATH, songid), -1);
        }

        public void Play()
        {
            _playbackInputReady = false;
            if (_runtimeDisposed || isExit) throw new InvalidOperationException("A released live cannot start playback.");
            try
            {
                StartPlayback();
                _playbackInputReady = true;
                if (sliderControl != null) sliderControl.RefreshAdmission();
            }
            catch (Exception startup)
            {
                _playbackInputReady = false;
                _isLiveSetup = false;
                _nativeIsCalcElapsedTime = false;
                try { DisposeLiveRuntime(); }
                catch (Exception cleanup) { throw new AggregateException("Live playback startup and cleanup failed.", startup, cleanup); }
                throw;
            }
        }

        private void StartPlayback()
        {
            if (NativeRenderingRequested && HasVrmActors && !_vrmAmbientOverridden)
            {
                // LiveScene ships with Unity's bright daytime Default-Skybox ambient. Native Uma
                // shaders ignore Unity SH, but MToon10 adds SampleSH on top of Directional Light,
                // bleaching mid-tone VRM outfits toward white. Replace with dim neutral stage fill.
                _savedAmbientMode = RenderSettings.ambientMode;
                _savedAmbientLight = RenderSettings.ambientLight;
                _savedSkybox = RenderSettings.skybox;
                _savedAmbientProbe = RenderSettings.ambientProbe;
                var dimFill = new Color(0.05f, 0.05f, 0.06f, 1f);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = dimFill;
                RenderSettings.skybox = null;
                var sh = new UnityEngine.Rendering.SphericalHarmonicsL2();
                sh.AddAmbientLight(dimFill);
                RenderSettings.ambientProbe = sh;
                DynamicGI.UpdateEnvironment();
                _vrmAmbientOverridden = true;
                var lights = FindObjectsOfType<Light>(false);
                Debug.Log($"[UmaVrm] Live lights ({lights.Length}): " + string.Join(", ",
                    lights.Select(l => $"{l.name}({l.type},i={l.intensity:F2},c={l.color.r:F2}/{l.color.g:F2}/{l.color.b:F2})")));
            }
            LiveRehearsalCapture.BeginFixed(this);
            foreach (var vocal in liveVocal)
            {
                UmaViewerAudio.Play(vocal);
            }
            UmaViewerAudio.Play(liveMusic);

            _isLiveSetup = true;
            if (LiveRehearsalCapture.FixedOwner == this) _syncTime = true;
            _liveCurrentTime = 0;
#if DEVELOPMENT_BUILD
            Debug.Log($"[LiveTime] Playback started: {CharaContainerScript.Count} performers, {liveVocal.Count} vocals");
#endif
            // SetupLiveStart0x4D36885 -> StartCalcElapsedTime0x4D91B00. A seek,
            // zero delta or FinishLiveState does not mutate this separate native flag.
            if (NativeRenderingRequested) _nativeIsCalcElapsedTime = true;
#if UNITY_EDITOR
            LiveFrameRecorder.OnLiveStarted();
#endif

            if (IsRecordVMD)
            {
                foreach (var container in CharaContainerScript)
                {
                    var rootbone = container.transform.Find("Position");
                    var newRecorder = rootbone.gameObject.AddComponent<UnityHumanoidVMDRecorder>();
                    newRecorder.UseParentOfAll = true;
                    newRecorder.UseAbsoluteCoordinateSystem = true;
                    newRecorder.Initialize();
                    if (!newRecorder.IsRecording)
                    {
                        newRecorder.StartRecording(true);
                    }
                }
            }
        }

        static readonly Unity.Profiling.ProfilerMarker TimelineCost = new Unity.Profiling.ProfilerMarker("Live.Timeline");
        static readonly Unity.Profiling.ProfilerMarker LateTimelineCost = new Unity.Profiling.ProfilerMarker("Live.LateTimeline");
        static readonly Unity.Profiling.ProfilerMarker SpringCost = new Unity.Profiling.ProfilerMarker("Live.Spring");
        static readonly Unity.Profiling.ProfilerMarker CharacterCost = new Unity.Profiling.ProfilerMarker("Live.Characters");
        static readonly Unity.Profiling.ProfilerMarker PublishCost = new Unity.Profiling.ProfilerMarker("Live.Publish");

        private void OnTimelineUpdate(float _liveCurrentTime)
        {
            using var measure = TimelineCost.Auto();
            PrepareSpringOwners(_liveCurrentTime);
            PrepareNativeModelClock();
            if (NativeRenderingRequested)
            {
                _nativeSystemTextClock.ObserveUpdate(Time.frameCount, Time.realtimeSinceStartup);
                _nativeSystemTextClock.BeginFrame(_springTick, Time.frameCount, _liveCurrentTime,
                    CanAdvanceNativeSystemTextClock, Time.deltaTime, Time.smoothDeltaTime, Time.timeScale);
            }
            _nativeStageRandom?.Advance(_springTick);
            foreach (var locator in _liveTimelineControl.liveCharactorLocators)
                if (locator is LiveTimelineCharaLocator actor) actor.PrepareFrame(_springTick);
            propsManager.PrepareFrame(_springTick, _springDelta, _springReset,
                sliderControl != null && sliderControl.is_Touched);
            _liveTimelineControl.AlterUpdate(_liveCurrentTime);
            foreach (var locator in _liveTimelineControl.liveCharactorLocators)
                if (locator is LiveTimelineCharaLocator actor) actor.ApplyAfterAnimation(_springTick);
            if (!_soloMode)
            {
                UmaViewerAudio.AlterUpdate(_liveCurrentTime, partInfo, liveVocal, sliderControl.is_Outed);
            }
        }

        private bool CanAdvanceNativeSystemTextClock => NativeRenderingRequested && _isLiveSetup && !_runtimeDisposed
            && !NativePlaybackPaused && Time.timeScale > 0f
            && !(sliderControl != null && (sliderControl.is_Touched || sliderControl.is_Outed));

        // Only an explicit host/manual update advances UpdateType.Manual. Timeline song
        // seconds and NativeModelDeltaTimeOverride are NOT DOTween's Unity/global clock.
        public void AdvanceNativeSystemTextManualClock(int acceptedTick, float deltaTime, float independentDeltaTime)
        {
            if (!CanAdvanceNativeSystemTextClock || !_springPosePending || _springPreparedFrame != Time.frameCount
                || acceptedTick != _springTick)
                throw new InvalidOperationException("Manual system-text tween update is outside the accepted pre-spring live tick.");
            _nativeSystemTextClock.Manual(acceptedTick, deltaTime, independentDeltaTime);
        }
        private void SampleNativeSystemTextTweens()
        {
            foreach (int slot in _nativeSystemTextOwnerOrder) RequireNativeSystemTextActor(slot);
            foreach (int slot in _nativeSystemTextOwnerOrder) _nativeSystemTextOwners[slot].SampleAcceptedTween();
        }

        private void PrepareNativeModelClock()
        {
            if (!NativeRenderingRequested) return;
            bool scrub = sliderControl != null && (sliderControl.is_Touched || sliderControl.is_Outed);
            float? original = NativeModelDeltaTimeOverride;
            if (original.HasValue && (float.IsNaN(original.Value) || float.IsInfinity(original.Value) || original.Value < 0))
                throw new InvalidOperationException("Native model delta override must be finite and nonnegative.");
            // ModelController.get_DeltaTime0x51AEA70/get_SmoothDeltaTime0x51AEDE0 share
            // explicit _originalDeltaTime; otherwise they read Unity delta/smoothDeltaTime.
            // A host scrub/freeze spends no simulation time. Never reconstruct it from liveTime.
            if (scrub || NativePlaybackPaused || Time.timeScale == 0)
                _nativeModelDelta = _nativeSmoothDelta = 0;
            else if (original.HasValue)
                _nativeModelDelta = _nativeSmoothDelta = original.Value;
            else if (IsRecordVMD)
                _nativeModelDelta = _nativeSmoothDelta = 1f / 60f; // Explicit VMD traversal step above, not capture wall time.
            else
            {
                _nativeModelDelta = Time.deltaTime;
                _nativeSmoothDelta = Time.smoothDeltaTime;
            }
        }

        private void ApplyNativeFormation(LiveLoadedModelParts model, LiveFormationState state)
        {
            // CharacterObject.SetScaleFactor0x4D76E70 delivers the same factor to every
            // model; LiveModelController0x5659F00 uses ModelController.SetScaleFactor.
            float factor = state.Key.IsEnabledScaleFactor ? state.ScaleFactor : 1;
            if (model.Container.NativeModelScale != factor) model.Container.UpdateNativeLiveScale(factor);
        }

        private void ReserveNativeWarmUp(LiveLoadedModelParts model, float characterSeconds, float propSeconds)
        {
            // Reserve at the authored key boundary. Running here would consume the tick
            // already prepared before animation; BeginSimulation services it next frame.
            foreach (var container in model.Container.cySpringDataContainers)
                if (container != null && container.NativeSpring != null && !container.NativeSpring.IsDisposed)
                    container.NativeSpring.ReserveWarmUp(characterSeconds);
            for (int actor = 0; actor < _nativeActors.Count; actor++)
                for (int dress = 0; dress < _nativeActors[actor].Models.Count; dress++)
                    if (ReferenceEquals(_nativeActors[actor].Models[dress], model))
                    {
                        propsManager.ReserveWarmingUpCySpring(actor, dress, propSeconds);
                        return;
                    }
        }

        public void ApplyCharaWind(int slot, LiveCharaWindSample sample)
        {
            for (int i = 0; i < _springOwners.Count; i++)
                if (_springActorSlots[i] == slot) _springOwners[i].ApplyWind(sample);
        }

        private void ResetCharaWind()
        {
            foreach (var owner in _springOwners) owner.ResetWindTimeline();
        }

        private void AcquireSpringOwners()
        {
            ReleaseSpringOwners();
            _springTick = Time.frameCount;
            for (int slot = 0; slot < CharaContainerScript.Count; slot++)
                foreach (var character in ActorModels(slot))
                {
                    _springOwners.Add(new CharacterSpringOwner(character));
                    _springCharacters.Add(character);
                    _springActorSlots.Add(slot);
                    _springVisibility.Add(false);
                }
        }

        private void PrepareSpringOwners(float time)
        {
            // Native model delta follows the live clock. Scrubs rebase at their destination;
            // stationary pause/unpause keeps the simulated cloth pose frozen (delta=0, no rebase)
            // instead of snapping sleeves/skirts back to rigid rest pose.
            bool sliderActive = sliderControl != null && (sliderControl.is_Touched || sliderControl.is_Outed);
            bool paused = sliderActive || NativePlaybackPaused;
            bool timeChanged = !_hasSpringTime || Mathf.Abs(time - _springTime) > 1e-4f;
            _springReset = !_hasSpringTime || time < _springTime - 1e-4f || (sliderActive && timeChanged);
            _springDelta = (_springReset || paused) ? 0f : Mathf.Max(0f, time - _springTime);
            _springTime = time;
            _hasSpringTime = true;
            _springPreparedFrame = Time.frameCount;
            _springPosePending = true;
            foreach (var owner in _springOwners) owner.TryRunReservedWarmUp(ref _springTick);
            int tick = checked(++_springTick);
            foreach (var owner in _springOwners) owner.PrepareFrame(tick);
        }

        private void SolveSpringOwners()
        {
            if (!_springPosePending || _springPreparedFrame != Time.frameCount) return;
            _springPosePending = false;
            // Formation and authored facial rest poses are final before integration. Camera
            // render callbacks never advance this clock (native Begin/End vs PostSpringAll).
            for (int i = 0; i < _springOwners.Count; i++)
            {
                var character = _springCharacters[i];
                bool visible = character != null && character.gameObject.activeInHierarchy;
                bool reset = _springReset || (visible && !_springVisibility[i]);
                _springOwners[i].SolveFrame(_springTick, reset ? 0 : _springDelta, reset);
                _springVisibility[i] = visible;
            }
        }

        private void ReleaseSpringOwners()
        {
            if (_liveTimelineControl != null)
            {
                _liveTimelineControl.OnUpdateCharaWind -= ApplyCharaWind;
                _liveTimelineControl.OnCharaWindReset -= ResetCharaWind;
            }
            foreach (var owner in _springOwners) owner.Dispose();
            _springOwners.Clear();
            _springCharacters.Clear();
            _springActorSlots.Clear();
            _springVisibility.Clear();
            _hasSpringTime = _springPosePending = false;
        }

        private void OnDestroy()
        {
            try { DisposeLiveRuntime(); }
            finally
            {
                if (_liveTimelineControl != null && _liveTimelineControl.CameraBackgroundPaletteLookup == TryGetCameraBackgroundPalette)
                    _liveTimelineControl.CameraBackgroundPaletteLookup = null;
                _cameraPaletteRows.Clear();
                if (_instance == this) _instance = null;
            }
        }

        private bool _runtimeDisposed;
        internal bool RuntimeDisposed => _runtimeDisposed;
        private void DisposeLiveRuntime()
        {
#if DEVELOPMENT_BUILD
            if (_isLiveSetup) Debug.Log($"[LiveTime] Closing at {_liveCurrentTime:F3}s, presentation tick {_springTick}");
#endif
            _playbackInputReady = false;
            _isLiveSetup = false;
            if (sliderControl != null) sliderControl.Unbind(this);
            if (_runtimeDisposed) return;
            _runtimeDisposed = true;
            var failures = new List<Exception>();
            void Release(Action action)
            {
                try { action(); }
                catch (Exception failure) { failures.Add(failure); }
            }
            Release(() =>
            {
                for (int i = _vrmActors.Count - 1; i >= 0; i--)
                    if (_vrmActors[i] != null) Release(_vrmActors[i].Dispose);
                _vrmActors.Clear();
                if (_vrmAmbientOverridden)
                {
                    _vrmAmbientOverridden = false;
                    RenderSettings.ambientMode = _savedAmbientMode;
                    RenderSettings.ambientLight = _savedAmbientLight;
                    RenderSettings.skybox = _savedSkybox;
                    RenderSettings.ambientProbe = _savedAmbientProbe;
                    DynamicGI.UpdateEnvironment();
                }
            });
            Release(ReleaseNativeCommentary);
            if (NativeRenderingRequested)
            {
                // Per-sound ownership survives under AudioManager. Stop is also used for
                // seeking and must not stand in for teardown of native streams/clips.
                var sounds = new HashSet<UmaViewerAudio.CuteAudioSource>(liveVocal);
                sounds.Add(liveMusic);
                foreach (var sound in sounds) Release(() => UmaViewerAudio.Release(sound));
                liveVocal.Clear();
            }
            else
            {
                var sounds = new HashSet<UmaViewerAudio.CuteAudioSource>(liveVocal);
                sounds.Add(liveMusic);
                foreach (var sound in sounds) Release(() => UmaViewerAudio.Stop(sound));
                liveVocal.Clear();
            }
            Release(() => _nativeEffects?.Dispose()); _nativeEffects = null;
            Release(() => _liveTimelineControl?.ReleaseNativeTimelineOwners());
            if (_liveTimelineControl != null)
            {
                _liveTimelineControl.OnUpdateFacial -= ApplyFacial;
                _liveTimelineControl.OnUpdateLipSync -= ApplyLipSync;
            }
            Release(ReleaseNativeEyeProviders);
            Release(ReleaseNativeMotionProviders);
            Release(ReleaseNativeCharacterShadows);
            // Props removal unregisters borrowed stage/flare controllers before their providers.
            Release(propsManager.Dispose);
            Release(() => RenderSession?.Dispose());
            RenderSession = null;
            Release(() => _multiCameraBloomContext?.Dispose());
            _multiCameraBloomContext = null;
            if (_liveTimelineControl != null)
                _liveTimelineControl.OnUpdatePostBloomDiffusionMultiCamera -= ApplyMultiCameraBloom;
            foreach (var actor in _nativeActors)
            {
                if (actor == null) continue;
                actor.FormationApplied -= ApplyNativeFormation;
                actor.WarmUpRequested -= ReserveNativeWarmUp;
                foreach (var model in actor.Models)
                    if (model.Container != null)
                        Release(() => model.Container.ApplyNativeLiveEnvironmentCollisions(Array.Empty<Gallop.CySpringCollisionComponent>()));
            }
            Release(ReleaseSpringOwners);
            Release(ReleaseNativeCharacterProviders);
            Release(() => NativeShaderGlobals?.Dispose()); NativeShaderGlobals = null;
            _characterMaterialStates.Clear();
            _characterDressIds.Clear();
            _nativeStageRandom = null;
            NativeStageRandomValue = null;
            if (_fadeCanvas != null)
            {
                Destroy(_fadeCanvas.gameObject);
                _fadeCanvas = null; _fadeImage = null;
            }
            // Native sessions never install these global legacy effects or modify ambient.
            // Do not disable/restore a different owner's state during native teardown.
            if (!NativeRenderingRequested)
            {
                Release(Gallop.RenderPipeline.LiveBloomRenderFeature.Disable);
                Release(Gallop.RenderPipeline.LiveDofRenderFeature.Disable);
                Release(Gallop.RenderPipeline.RadialBlurRenderFeature.Disable);
                Release(Gallop.RenderPipeline.TiltShiftRenderFeature.Disable);
                Gallop.RenderPipeline.LivePostFxRenderFeature.Active = false;
                Release(Gallop.Live.LiveEffectController.ClearPostFxRegistry);
                Release(Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.ReleaseAll);
                Release(() => _liveTimelineControl?.TeardownInsetIsolation());
                if (_fogCached) { RenderSettings.fog = _fogWasEnabled; _fogCached = false; }
                Release(Gallop.RenderPipeline.GlobalFogRenderFeature.Disable);
                if (_livePostVolume != null)
                {
                    RenderSettings.ambientMode = _savedAmbientMode;
                    RenderSettings.ambientLight = _savedAmbientLight;
                    RenderSettings.skybox = _savedSkybox;
                }
            }
            if (failures.Count != 0) throw new AggregateException("Live runtime teardown failed.", failures);
        }

        bool isExit;
        void Update()
        {
            if (isExit) return;
            if (NativeRenderingRequested) _nativeSystemTextClock.ObserveUpdate(Time.frameCount, Time.realtimeSinceStartup);
            UpdateNativeOutput();

            if (_isLiveSetup)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || _liveCurrentTime >= totalTime || LiveRehearsalCapture.ShouldStop(this))
                {
                    ExitLive();
                    return;
                }

                // Debug: log the exact show time at the moment the key is pressed, so anything seen
                // on screen can be quoted as a precise timestamp. The reference capture is 60 fps
                // with a 28-frame lead-in, so reference frame N corresponds to t = (N - 28) / 60;
                // both are printed to make a bug report directly checkable.
                if (Input.GetKeyDown(KeyCode.F1))
                {
                    float t = _liveCurrentTime;
                    Debug.Log($"[LiveTime] t = {t:F3}s  (reference frame ~{Mathf.RoundToInt(t * 60f) + 28})");
                }

                if (_syncTime == false)
                {
                    if(liveMusic.sourceList.Count == 0)
                    {
                        _syncTime = true;
                    }
                    else if (liveMusic.sourceList[0].time > 0.01)
                    {
                        _liveCurrentTime = liveMusic.sourceList[0].time;
                        _syncTime = true;
                    }
                }
                else
                {
                    if (IsRecordVMD)
                    {
                        _liveCurrentTime += (1 / 60f);
                        if (liveMusic != null)
                        {
                            UmaViewerAudio.Stop(liveMusic);
                            foreach (var vocal in liveVocal)
                            {
                                UmaViewerAudio.Stop(vocal);
                            }
                        }

                        UI.ProgressBar.SetValueWithoutNotify(_liveCurrentTime / totalTime);
                        OnTimelineUpdate(_liveCurrentTime);
                        CompleteTimelineFrame();
                    }
                    else if (sliderControl.is_Outed)
                    {
                        _liveCurrentTime = UI.ProgressBar.value * totalTime;

                        if (liveMusic != null)
                        {
                            UmaViewerAudio.SetTime(liveMusic, _liveCurrentTime);

                            foreach (var vocal in liveVocal)
                            {
                                UmaViewerAudio.SetTime(vocal, _liveCurrentTime);
                            }

                            UmaViewerAudio.Play(liveMusic);

                            foreach (var vocal in liveVocal)
                            {
                                UmaViewerAudio.Play(vocal);
                            }
                        }

                        try { OnTimelineUpdate(_liveCurrentTime); }
                        finally
                        {
                            sliderControl.is_Outed = false;
                            sliderControl.is_Touched = false;
                            _syncTime = false;
                        }
                    }
                    else if (sliderControl.is_Touched)
                    {
                        _liveCurrentTime = UI.ProgressBar.value * totalTime;

                        if (liveMusic != null)
                        {
                            UmaViewerAudio.Stop(liveMusic);
                            foreach (var vocal in liveVocal)
                            {
                                UmaViewerAudio.Stop(vocal);
                            }
                        }

                        OnTimelineUpdate(_liveCurrentTime);
                    }
                    else
                    {
#if UNITY_EDITOR
                        if (LiveFrameRecorder.TryAdvanceTime(this, out var captureTime)) _liveCurrentTime = captureTime;
                        else
#endif
                        if (LiveRehearsalCapture.FixedOwner == this) _liveCurrentTime = LiveRehearsalCapture.FrameTime;
                        else
                            _liveCurrentTime = PlaybackTime();
                        UI.ProgressBar.SetValueWithoutNotify(_liveCurrentTime / totalTime);
                        OnTimelineUpdate(_liveCurrentTime);
                    }
                }

                UpdateMainCamera();
            }
        }

        private float PlaybackTime()
        {
            // A slow frame clamps deltaTime, but the audio mixer keeps advancing. Only the
            // single backing track is a song clock; individual cue notes can start and end early.
            if (NativeRenderingRequested && !NativePlaybackPaused && Time.timeScale == 1f &&
                liveMusic?.sourceList?.Count == 1)
            {
                var music = liveMusic.sourceList[0];
                if (music && music.isPlaying && music.clip && !music.loop && music.pitch == 1f)
                    return Mathf.Max(_liveCurrentTime, music.timeSamples / (float)music.clip.frequency);
            }
            return _liveCurrentTime + Time.deltaTime;
        }

        private void UpdateNativeOutput()
        {
            if (RenderSession == null || RenderSession.IsDisposed) return;
            var output = new Vector2Int(Screen.width, Screen.height);
            // A minimized host has no drawable output. Keep the last complete allocation.
            if (output.x <= 0 || output.y <= 0 || output == RenderSession.Quality.RequestedOutputSize) return;
            var quality = RenderSession.Quality.WithOutput(output);
            RenderSession.Resize(quality);
            NativeQuality = quality;
        }

        private void LateUpdate()
        {
            if (NativeRenderingRequested)
                _nativeSystemTextClock.Late(_springTick, Time.frameCount, Time.deltaTime, Time.smoothDeltaTime,
                    Time.timeScale, CanAdvanceNativeSystemTextClock);
            // VMD's explicit Update traversal already completed its pose. Do not pretend
            // its completion was a Unity Late tween phase; that clock is consumed next tick.
            if (!IsRecordVMD) CompleteTimelineFrame();
        }

        private void CompleteTimelineFrame()
        {
            if (!_isLiveSetup || !_springPosePending || _springPreparedFrame != Time.frameCount) return;
            if (NativeRenderingRequested)
            {
                bool scrub = sliderControl != null && (sliderControl.is_Touched || sliderControl.is_Outed);
                // UI pause/slider input can fire between Update (PrepareNativeModelClock) and LateUpdate.
                // Clamp effect simulation delta to 0 when paused/scrubbing so LiveNativeEffectClock never throws.
                float effectDelta = (NativePlaybackPaused || scrub) ? 0f : _nativeModelDelta;
                // EFFECT owns one accepted native simulation tick, separately from its
                // integer key frame and the current timeline speed used by particle flags.
                _liveTimelineControl.BeginNativeEffectFrame(new LiveNativeEffectClock(_springTick, 0,
                    _liveCurrentTime, effectDelta, _liveTimelineControl.Timescale, NativePlaybackPaused, scrub));
            }
            try { using (LateTimelineCost.Auto()) _liveTimelineControl.AlterLateUpdate(); }
            finally { if (NativeRenderingRequested) _liveTimelineControl.EndNativeEffectFrame(); }
            if (NativeRenderingRequested) SampleNativeSystemTextTweens(); // No face/ear/body or ordinary-lip resampling.
            propsManager.ApplyAfterAnimation(_springTick);
            _stageController?.TickBlinkLights(_liveCurrentTime);
            _stageController?.TickUVScrollLights(_liveCurrentTime);
            using (SpringCost.Auto()) SolveSpringOwners();
            propsManager.AlterLateUpdatePost();
            using (CharacterCost.Auto())
            for (int slot = 0; slot < CharaContainerScript.Count; slot++)
            {
                void AdvanceCharacter(UmaContainerCharacter character)
                {
                    if (character == null) return;
                    if (NativeRenderingRequested)
                    {
                        character.AdvanceNativeLiveBlink(_springTick, _nativeSmoothDelta);
                        character.UpdateLiveFaceLighting();
                        if (_nativeModelDelta == 0)
                        {
                            character.NativeLiveParts?.Effects?.Sample();
                            character.SampleNativeLiveTears();
                        }
                        else
                        {
                            character.NativeLiveParts?.Effects?.Advance(_nativeModelDelta);
                            character.AdvanceNativeLiveTears(_nativeModelDelta);
                        }
                        return;
                    }
                    character.UpdateLiveFaceLighting();
                    if (_springReset)
                    {
                        character.NativeLiveParts?.Effects?.Sample();
                        character.SampleNativeLiveTears();
                    }
                    else
                    {
                        character.NativeLiveParts?.Effects?.Advance(_springDelta);
                        character.AdvanceNativeLiveTears(_springDelta);
                    }
                }
                if (slot < _nativeActors.Count && _nativeActors[slot] != null)
                {
                    var models = _nativeActors[slot].Models;
                    for (int m = 0; m < models.Count; m++) AdvanceCharacter(models[m].Container);
                }
                else AdvanceCharacter(CharaContainerScript[slot]);
            }
            foreach (var shadow in _nativeCharacterShadows) shadow.TickAfterPose(_springTick);
            UpdateVrmActors();
            // The accepted animation/physics tick owns publication, not camera callbacks or
            // an idle LateUpdate. All cameras see the same flare history for this model tick.
            using (PublishCost.Auto()) RenderSession?.PublishFrame(_springTick, _liveCurrentTime, _springDelta);
        }

        private void FixedUpdate()
        {
            if (NativeRenderingRequested)
                _nativeSystemTextClock.QueueFixed(Time.frameCount, Time.fixedTimeAsDouble,
                    Time.deltaTime, Time.smoothDeltaTime, Time.timeScale, CanAdvanceNativeSystemTextClock);
            if (LiveViewerUI.Instance != null)
            {
                LiveViewerUI.Instance.UpdateLyrics(_liveCurrentTime);
            }
        }

        DateTime ExitTime;
        private void ExitLive()
        {
            isExit = true;
            bool quitAfterRecord = LiveRehearsalCapture.FinishOwner(this);
            DisposeLiveRuntime();
            if (_liveTimelineControl.IsRecordVMD)
            {
                ExitTime = DateTime.Now;
                SaveCameraVMD();
                SaveMultiCameraVMD();
                SaveCharacterVMD();
            }
            if (quitAfterRecord)
            {
                UmaAssetManager.UnloadAllBundle(true);
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit(0);
#endif
                return;
            }
            UmaSceneController.LoadScene("Version2");
            UmaAssetManager.UnloadAllBundle(true);
        }

        private void SaveCharacterVMD()
        {
            foreach (var container in CharaContainerScript)
            {
                var rootbone = container.transform.Find("Position");
                if (rootbone.gameObject.TryGetComponent(out UnityHumanoidVMDRecorder recorder))
                {
                    if (recorder.IsRecording)
                    {
                        recorder.StopRecording();
                        recorder.SaveLiveVMD(live, ExitTime, $"Live{live.MusicId}_Pos{CharaContainerScript.IndexOf(container)}", Config.Instance.VmdKeyReductionLevel);
                    }
                }
            }
        }

        private void SaveMultiCameraVMD()
        {
            for (int i = 0; i < _liveTimelineControl.CurrentWorksheet.multiCameraPosKeys.Count; i++)
            {
                var frames = _liveTimelineControl.MultiRecordFrames[i];
                frames[0].FovVaild = true;
                var fov = _liveTimelineControl.CurrentWorksheet.multiCameraPosKeys[i].keys.thisList;
                fov.ForEach(k =>
                {
                    var keyframe = frames.Find(f => f.frameIndex == k.frame);
                    if (keyframe != null)
                    {
                        var index = frames.IndexOf(keyframe);
                        keyframe.FovVaild = true;
                        if (index + 1 < frames.Count) frames[index + 1].FovVaild = true;
                        if (index - 1 > 0) frames[index - 1].FovVaild = true;
                        if (index - 2 > 0) frames[index - 2].FovVaild = true;
                        if (index - 3 > 0) frames[index - 3].FovVaild = true;
                    }
                });

                UnityCameraVMDRecorder.SaveLiveCameraVMD(live, ExitTime, frames, i);
            }
        }

        private void SaveCameraVMD()
        {
            var frames = _liveTimelineControl.RecordFrames;
            frames[0].FovVaild = true;
            var fov = _liveTimelineControl.CurrentWorksheet.cameraFovKeys.thisList;
            fov.ForEach(k =>
            {

                var keyframe = frames.Find(f => f.frameIndex == k.frame);
                if (keyframe != null)
                {
                    var index = frames.IndexOf(keyframe);
                    keyframe.FovVaild = true;
                    if (index + 1 < frames.Count) frames[index + 1].FovVaild = true;
                    if (index - 1 > 0) frames[index - 1].FovVaild = true;
                    if (index - 2 > 0) frames[index - 2].FovVaild = true;
                    if (index - 3 > 0) frames[index - 3].FovVaild = true;
                }
            });

            UnityCameraVMDRecorder.SaveLiveCameraVMD(live, ExitTime, frames);
        }

        public static List<UmaDatabaseEntry> GetLiveAllVoiceEntry(int songid, List<LiveCharacterSelect> characters)
        {
            List<UmaDatabaseEntry> entryList = new List <UmaDatabaseEntry>();
            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i].CharaEntry.Name != "")
                {
                    var charaid = characters[i].CharaEntry.Id;

                    var entry = UmaViewerMain.Instance.AbSounds.FirstOrDefault(a => a.Name.Contains(string.Format(VOCAL_PATH, songid, charaid)) && a.Name.EndsWith("awb"));
                    if (entry == null)
                    {
                        List<UmaDatabaseEntry> entries = new List<UmaDatabaseEntry>();
                        foreach (var random in UmaViewerMain.Instance.AbSounds.Where(a => (a.Name.Contains(string.Format(RANDOM_VOCAL_PATH, songid)) && a.Name.EndsWith("awb"))))
                        {
                            entries.Add(random);
                        }
                        if (entries.Count > 0)
                        {
                            entry = entries[UnityEngine.Random.Range(0, entries.Count - 1)];
                        }
                    }

                    if (entry != null)
                    {
                        entryList.Add(entry);
                    }
                }
            }

            var bgEntry = UmaViewerMain.Instance.AbSounds.FirstOrDefault(a => a.Name.Contains(string.Format(SONG_PATH, songid)) && a.Name.EndsWith("awb"));
            if (bgEntry != null)
            {
                entryList.Add(bgEntry);
            }
            return entryList;
        }
    }

}