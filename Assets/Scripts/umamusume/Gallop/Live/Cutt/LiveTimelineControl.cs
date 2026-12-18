using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal; // GetUniversalAdditionalCameraData (multicam grade parity)
using System.Linq;
using System.IO;

namespace Gallop.Live.Cutt
{
    public class LiveTimelineControl : MonoBehaviour
    {
        public LiveTimelineData data;
        public const int kTargetFps = 60;
        public const float kTargetFpsF = 60;
        public const float kFrameToSec = 0.016666668f;
        public Transform cameraPositionLocatorsRoot;
        public Transform cameraLookAtLocatorsRoot;
        [SerializeField]
        private Transform[] characterStandPosLocators;
        public const float BaseCharaHeight = 158;
        public const float BaseCharaHeightMin = 130;
        public const float BaseCharaHeightMax = 190;
        public const float BaseCharaHeightDiff = 60;

        public struct FindTimelineConfig
        {
            public enum KeyType
            {
                KeyDirect,
                CurrentFrame
            }

            public KeyType keyType;

            public ILiveTimelineKeyDataList posKeys;

            public ILiveTimelineKeyDataList lookAtKeys;

            public LiveTimelineKey curKey;

            public LiveTimelineKey nextKey;

            public int extraCameraIndex;
        }

        // October TDI28290/28291; per-mirror track is distinct from EnvironmentMirror.
        public struct MirrorReflectionUpdateInfo
        {
            public int TimelineNameHash;
            public LiveTimelineDefine.MirrorReflectionBaseCameraType BaseCameraType;
            public int BaseCameraIndex;
            public bool EnableMirror;
            public bool EnableBgLayer;
            public bool Enable3dLayer;
            public bool IsToonMirror;
            public float MirrorReflectionRate;
            public LiveCharaPositionFlag TargetChara;
            public bool EnableCharaHead;
            public LiveCharaPositionFlag TargetCharaHead;
        }
        public delegate void MirrorReflectionUpdateInfoDelegate(in MirrorReflectionUpdateInfo updateInfo);
        public event MirrorReflectionUpdateInfoDelegate OnUpdateMirrorReflection;

        private LiveTimelineMotionSequence[] _motionSequenceArray;
        private LiveNativeMotionSequence[] _nativeMotionSequences;
        private LiveNativeMotionClipLibrary _nativeMotionClips;
        private LiveNativeMotionIkSession _nativeMotionIk;
        private LiveNativeFormationSession _nativeFormation;
        private int[] _nativeMotionGroupIndices;
        // Original DressDataExtension.Hand values, supplied from native live-settings data.
        public Func<int, int?> NativeDressHandProvider { get; set; }
        public LiveNativeMotionMaster NativeMotionMaster { get; set; } // borrowed; main owns read-only DB lifetime.
        public Action<IList<int>> NativeSystemTextShuffle { get; set; }
        public Func<int, int, int?> NativeSystemTextOverrideCharacter { get; set; }
        public event Action<int, LiveNativeSystemText, LiveNativeMotionSet, bool, float, bool> OnNativeSystemTextSubMotion;
        public event Action<int, LiveNativeSystemTextFrame> OnNativeSystemTextSubMotionFrame;
        public event Action<int> OnNativeSystemTextReset;
        public event Action OnNativeBodyMotionsSampled;
        private readonly List<IDisposable> _nativeSystemTextSubscriptions = new List<IDisposable>();
        private LiveParentConstraintSession _nativeParentConstraints;
        private bool _reportedMissingMiniTarget;
        private LiveFacialNoiseState _facialNoiseState = new LiveFacialNoiseState();
        private readonly LiveTimelineTailMotionEvaluator[] _tailMotionEvaluators = new LiveTimelineTailMotionEvaluator[LiveCharaSlots.Count];
        private readonly LiveTimelineCharaWindEvaluator[] _charaWindEvaluators =
            new LiveTimelineCharaWindEvaluator[LiveTimelineCharaWindData.SerializedSlotCount];
        public event Action<int, LiveCharaWindSample> OnUpdateCharaWind;
        public event Action OnCharaWindReset;

        public LiveTimelineKeyCharaMotionSeqDataList[] _keyArray;

        public event Action<LiveTimelineKeyIndex, float> OnUpdateLipSync;
        public event Action<LiveTimelineWorkSheet, int, float> OnUpdateNativeVoice;

        public event Action<FacialDataUpdateInfo, float, int> OnUpdateFacial;

        public event Action<int> OnUpdateCameraSwitcher;

        public event GlobalLightUpdateInfoDelegate OnUpdateGlobalLight;
        public event FacialToonUpdateInfoDelegate OnUpdateFacialToon;
        // Eye camera owner supplies actual previous camera state (null means no
        // authored/admitted eye camera). The timeline never borrows the main camera.
        public Func<int, LiveNativeEyeReflectionState?> NativeEyeCameraStateProvider { get; set; }
        public event Action<int, LiveNativeEyeReflectionState> OnUpdateNativeEyeCamera;
        public event Action<int, float> OnUpdateNativeEyeCameraScale;

        public event BgColor1UpdateInfoDelegate OnUpdateBgColor1;

        // The BgColor1 "ambient" group (1083: "BgBL") — the background/STAGE environment colour, animated every
        // frame (festival = colourful lum ~0.6-0.9, dark gag = navy lum 0.13). The decoded StageController.
        // UpdateBgColor1 (RVA 0x49C4860) routes the targetId==BgColorTargetAmbient key colour to the stage's
        // ambient renderers (+ the mob + a global). Ported as this event -> StageController.SetStageAmbientColor
        // so the whole stage darkens/tints with the song (was SKIPPED -> stage stayed full-bright -> dark-gag wash).
        public event Action<Color> OnUpdateBgColorAmbient;

        public event BgColor2UpdateInfoDelegate OnUpdateBgColor2;
        public event Action OnBgColor2FrameStarted;
        public event Action OnBgColor2FrameEnded;
        public LiveBgColor2Evaluator.BlinkColorLookup BgColor2BlinkColorLookup { get; set; }
        public LiveCharacterColor.PaletteLookup CameraBackgroundPaletteLookup { get; set; }

        public event TransformUpdateInfoDelegate OnUpdateTransform;

        public event ObjectUpdateInfoDelegate OnUpdateObject;

        public event AnimationUpdateInfoDelegate OnUpdateAnimation;
        public event BillboardUpdateInfoDelegate OnUpdateBillboard;

        // Explicit provider setup only; an absent movie/render-source owner is not a native fallback.
        public LiveMonitorSourceContext MonitorSources { get; } = new LiveMonitorSourceContext();
        public LiveMonitorSession MonitorSession { get; private set; }
        public LivePostTimelineSession PostTimeline { get; set; }
        public LiveStageEnvironmentEvaluator NativeEnvironment { get; } = new LiveStageEnvironmentEvaluator();
        public LiveNativeModelLayerMap NativeLayers { get; set; }
        public LiveMultiCameraCompositeSession NativeComposite { get; set; }
        public LiveMonitorScreenCapture ScreenCaptures { get; set; }
        public bool EnableNativePostEffects { get; set; } = true;
        public TimelinePlayerMode PlayMode => _playMode;
        public float Timescale { get; private set; } = 1f;
        public int CurrentTimescaleFrame { get; private set; }
        public event MonitorControlUpdateInfoDelegate OnUpdateMonitorControl;
        public void SetMonitorSession(LiveMonitorSession session) { MonitorSession = session; }

        public event PropsUpdateInfoDelegate OnUpdateProps;

        public event PropsAttachUpdateInfoDelegate OnUpdatePropsAttach;
        public event PropsLateUpdateInfoDelegate OnUpdatePropsLate;
        public Func<int, bool> IsVariationEnabled { get; set; }
        public bool AllowPropsShadow { get; set; }

        public event BlinkLightUpdateInfoDelegate OnUpdateBlinkLight;
        public event MobControlUpdateInfoDelegate OnUpdateMobControl;
        public event CyalumeControlUpdateInfoDelegate OnUpdateCyalumeControl;
        public event Action OnCrowdControlUpdated;

        public event PostFilmUpdateInfoDelegate OnUpdatePostFilm;

        public event PostFilmUpdateInfoDelegate OnUpdatePostFilm2;

        public event PostFilmUpdateInfoDelegate OnUpdatePostFilm3;

        public event UVScrollLightUpdateInfoDelegate OnUpdateUVScrollLight;

        public event CharaFootLightUpdateInfoDelegate OnUpdateCharaFootLight;

        public event PostEffectDOFUpdateInfoDelegate OnUpdatePostEffectDOF;
        public event MultiCameraBloomDiffusionUpdateInfoDelegate OnUpdatePostBloomDiffusionMultiCamera;

        public event Spotlight3dUpdateInfoDelegate OnUpdateSpotlight3d;

        public event GlobalFogUpdateInfoDelegate OnUpdateGlobalFog;

        public event FadeUpdateInfoDelegate OnUpdateFade;

        private static Func<LiveTimelineKeyCameraPositionData, LiveTimelineControl, FindTimelineConfig, Vector3> fnGetCameraPosValue = GetCameraPosValue;

        private static Func<LiveTimelineKeyCameraLookAtData, LiveTimelineControl, Vector3, FindTimelineConfig, Vector3> fnGetCameraLookAtValue = GetCameraLookAtValue;

        private Vector3 _cameraLayerOffset = Vector3.zero;
        private readonly LiveCameraLayerState _cameraLayerState = new LiveCameraLayerState();
        private Vector3 _cameraPosLayerOffset, _cameraLookAtLayerOffset;
        private bool _cameraLayerHasPose, _cameraLayerHasLookAt;

        private CacheCamera[] _cameraArray = new CacheCamera[3];

        private LiveTimelineCamera[] _cameraScriptArray = new LiveTimelineCamera[3];

        private Dictionary<string, Transform> _cameraPositionLocatorDict;

        private Dictionary<string, Transform> _cameraLookAtLocatorDict;

        private CacheCamera[] _multiCameraCache;

        // R3: per-inset camera roll (the authored pos-key `roll`), captured in AlterUpdate_MultiCameraPosition
        // and re-applied AFTER the look-at (LookAt rewrites the rotation and would otherwise drop the roll).
        private float[] _multiCameraRoll;
        private LiveMultiCameraLayerState _multiCameraLayerState;
        private Vector3[] _multiCameraPositionLayerOffsets;
        private Vector3[] _multiCameraLookAtArray;
        private int _updateMainCameraMultiCameraIndex = -1;
        private Vector3 _updateMainCameraPosition;
        private Quaternion _updateMainCameraRotation = Quaternion.identity;
        private float _updateMainCameraFov;

        private MultiCamera[] _multiCamera;

        private bool _isNowAlterUpdate;

        private float _oldFrame;

        private float _oldLiveTime;

        private float _currentLiveTime;

        private float _deltaTimeRatio;

        private float _deltaTime;

        private float _baseCameraAspectRatio = 1.77777779f;

        public bool _limitFovForWidth = false;

        private float _currentFrame;

        private bool _isExtraCameraLayer;

        public bool IsRecordVMD;
        public List<LiveCameraFrame> RecordFrames = new List<LiveCameraFrame>();
        public List<List<LiveCameraFrame>> MultiRecordFrames = new List<List<LiveCameraFrame>>();
        public event Action RecordUma;

        public Dictionary<string, GameObject> StageObjectMap = new Dictionary<string, GameObject>();

        public float currentLiveTime
        {
            get
            {
                return _currentLiveTime;
            }
            private set
            {
                _currentLiveTime = value;
            }
        }

        public CacheCamera[] cameraArray
        {
            get
            {
                return _cameraArray;
            }
            private set
            {
                _cameraArray = value;
            }
        }

        private LiveTimelineCamera[] cameraScriptArray => _cameraScriptArray;

        private Dictionary<string, Transform> cameraPositionLocatorDict
        {
            get
            {
                if (_cameraPositionLocatorDict == null)
                {
                    _cameraPositionLocatorDict = new Dictionary<string, Transform>();
                    if (cameraPositionLocatorsRoot != null)
                    {
                        Transform[] componentsInChildren = cameraPositionLocatorsRoot.GetComponentsInChildren<Transform>();
                        foreach (Transform transform in componentsInChildren)
                        {
                            _cameraPositionLocatorDict[transform.name] = transform;
                        }
                    }
                }
                return _cameraPositionLocatorDict;
            }
        }

        private Dictionary<string, Transform> cameraLookAtLocatorDict
        {
            get
            {
                if (_cameraLookAtLocatorDict == null)
                {
                    _cameraLookAtLocatorDict = new Dictionary<string, Transform>();
                    if (cameraLookAtLocatorsRoot != null)
                    {
                        Transform[] componentsInChildren = cameraLookAtLocatorsRoot.GetComponentsInChildren<Transform>();
                        foreach (Transform transform in componentsInChildren)
                        {
                            _cameraLookAtLocatorDict[transform.name] = transform;
                        }
                    }
                }
                return _cameraLookAtLocatorDict;
            }
        }

        public ILiveTimelineCharactorLocator[] liveCharactorLocators => _liveCharactorLocators;

        private ILiveTimelineCharactorLocator[] _liveCharactorLocators = new ILiveTimelineCharactorLocator[liveCharaPositionMax];

        public Vector3 liveStageCenterPos => _liveStageCenterPos;

        private Vector3 _liveStageCenterPos = Vector3.zero;

        private TimelinePlayerMode _playMode = TimelinePlayerMode.Default;

        public static int liveCharaPositionMax
        {
            get
            {
                if (_liveCharaPositionMax < 0)
                {
                    _liveCharaPositionMax = LiveCharaSlots.Count;
                }
                return _liveCharaPositionMax;
            }
        }

        public CacheCamera GetCamera(int index)
        {
            if (index < 0 || index >= _cameraArray.Length)
            {
                return null;
            }
            return _cameraArray[index];
        }

        private static int _liveCharaPositionMax = -1;

        private static bool availableFindKeyCache => true;

        private static Func<LiveTimelineKeyCameraPositionData, LiveTimelineControl, FindTimelineConfig, Vector3> fnGetMultiCameraPositionValueFunc = GetMultiCameraPositionValue;

        private static Func<LiveTimelineKeyCameraLookAtData, LiveTimelineControl, Vector3, FindTimelineConfig, Vector3> fnGetMultiCameraLookAtValueFunc = GetMultiCameraLookAtValue;

        public void CopyValues<T>(T from, T to)
        {
            var json = JsonUtility.ToJson(from);
            JsonUtility.FromJsonOverwrite(json, to);
        }

        private void Awake()
        {
            InitializeTimeLineData();
            if (Director.instance)
            {
                Director.instance._liveTimelineControl = this;
                IsRecordVMD = Director.instance.IsRecordVMD;
            }
        }

        public LiveTimelineSheetSelection SheetSelection { get; private set; }
        public LiveTimelineWorkSheet CurrentWorksheet
        {
            get
            {
                if (SheetSelection == null) SelectWorksheet(0);
                return SheetSelection.Current;
            }
        }

        public void SelectWorksheet(int variationId)
        {
            if (data?.worksheetList == null) throw new InvalidOperationException("Live worksheets are not loaded.");
            var selection = new LiveTimelineSheetSelection(data.worksheetList, variationId);
            selection.SelectStartup(false);
            if (selection.Current.SheetVariationId != variationId)
                throw new InvalidOperationException("No exact prepared worksheet for requested variation " + variationId);
            // Catalog has MainLive-only sheets. Skit phases need their separate audio/clock
            // sequencing before they can safely enter this live-only playback implementation.
            if (selection.Current.SheetType != LiveTimelineDefine.SheetIndex.MainLive || selection.HasNext)
                throw new NotSupportedException("Native pre/post live skit sequencing is not yet bound.");
            ResetNativeSystemText(); // Sheet changes release existing overrides immediately, before a new body key exists.
            SheetSelection = selection;
            _cameraLayerState.Reset();
            _cameraPosLayerOffset = _cameraLookAtLayerOffset = Vector3.zero;
            _multiCameraLayerState?.Reset();
            MonitorSession?.Evaluator.Reset();
            MonitorSession?.Usage.Reset();
            foreach (var evaluator in _tailMotionEvaluators) evaluator?.Reset();
            foreach (var evaluator in _charaWindEvaluators) evaluator?.Reset();
            OnCharaWindReset?.Invoke();
            if (_multiCameraPositionLayerOffsets != null) Array.Clear(_multiCameraPositionLayerOffsets, 0, _multiCameraPositionLayerOffsets.Length);
            _updateMainCameraMultiCameraIndex = -1;
        }

        public void InitializeTimeLineData()
        {
            // October Initialize0x4DEDFD2: one noise distribution per timeline lifetime.
            if (!_facialNoiseState.IsInitialized) _facialNoiseState.Initialize();
            //var LoadData = gameObject.AddComponent<LiveTimelineData>();
            //CopyValues(data, LoadData);
            //foreach(LiveTimelineWorkSheet worksheet in LoadData.worksheetList)
            //{
            //    var LoadSheet = gameObject.AddComponent<LiveTimelineWorkSheet>();
            //    CopyValues(worksheet, LoadSheet);
            //}
        }

        public void InitCharaMotionSequence(int[] motionSequence)
        {
            if (Director.instance != null && Director.instance.HasNativeActors)
            {
                InitializeNativeMotionSequences(motionSequence);
                return; // Never mutate the legacy UI/Builder animation lists for a native actor.
            }
            //Create Animation
            foreach (var obj in Director.instance.charaObjs)
            {
                if (obj == null) continue; // destroyed during the load/scene transition — skip (null-safe)
                var container = obj.GetComponentInChildren<UmaContainer>();
                if (container)
                {
                    var animation = container.gameObject.AddComponent<Animation>();
                    Director.instance.charaAnims.Add(animation);
                }
            }

            //Get KeyArray
            var listCount = CurrentWorksheet.charaMotSeqList.Count;

            _keyArray = new LiveTimelineKeyCharaMotionSeqDataList[listCount];

            for (int i = 0; i < listCount; i++)
            {
                _keyArray[i] = CurrentWorksheet.charaMotSeqList[i].keys;
            }

            if (Director.instance.liveMode == 1)
            {
                //Set Motion
                int CharaPositionMax = Director.instance.allowCount;

                _motionSequenceArray = new LiveTimelineMotionSequence[CharaPositionMax];


                for (int i = 0; i < CharaPositionMax; i++)
                {
                    Debug.Log(i);
                    _motionSequenceArray[i] = new LiveTimelineMotionSequence();
                    _motionSequenceArray[i].Initialize(Director.instance.charaObjs[i], i, motionSequence[i], this);
                }
            }
            else if(Director.instance.liveMode == 0)
            {
                List<AnimationClip> Anims = new List<AnimationClip>();
                //Get MotionList
                foreach (var motion in UmaViewerMain.Instance.AbMotions.Where(a => a.Name.StartsWith($"3d/motion/live/body/son{Director.instance.live.MusicId}") && Path.GetFileName(a.Name).Split('_').Length == 4))
                {
                    AssetBundle motionAB = UmaAssetManager.LoadAssetBundle(motion);
                    AnimationClip motionAnim = motionAB.LoadAsset<AnimationClip>(Path.GetFileName(motion.Name).Split('.')[0]);
                    Anims.Add(motionAnim);
                }

                //Set Motion
                int CharaPositionMax = Director.instance.allowCount;

                _motionSequenceArray = new LiveTimelineMotionSequence[CharaPositionMax];


                for (int i = 0; i < CharaPositionMax; i++)
                {
                    _motionSequenceArray[i] = new LiveTimelineMotionSequence();
                    _motionSequenceArray[i].Initialize(Director.instance.charaObjs[i], i, motionSequence[i], this, Anims);
                }
            }
  
        }

        private void UpdateNativeTimescale(LiveTimelineWorkSheet sheet, int frame)
        {
            // AlterUpdate0x4DE56AC resets every admitted sheet before other channels.
            // GetCurrentTimescale0x4DEBA90/BC38 copies the current key, without lerp or
            // key-level disable filtering. This is independent of Unity Time.timeScale.
            Timescale = 1f;
            CurrentTimescaleFrame = 0;
            var keys = sheet?.timescaleKeys;
            if (keys?.thisList == null || keys.thisList.Count == 0
                || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode)) return;
            FindTimelineKey(out var current, out _, keys, frame);
            if (current is LiveTimelineKeyTimescaleData key)
            {
                Timescale = key.Timescale;
                CurrentTimescaleFrame = key.frame;
            }
        }

        public void AlterUpdate(float liveTime)
        {
            if (!CurrentWorksheet.enableAtRuntime) { ResetNativeSystemText(); return; }
            _isNowAlterUpdate = true;
            _oldLiveTime = currentLiveTime;
            currentLiveTime = liveTime;
            _currentFrame = currentLiveTime * 60f;
            _oldFrame = _oldLiveTime * 60f;
            _deltaTime = currentLiveTime - _oldLiveTime;
            _deltaTimeRatio = _deltaTime / 0.0166666675f;
            if (NativeLayers != null) UpdateNativeTimescale(CurrentWorksheet, Mathf.FloorToInt(_currentFrame));
            MonitorSession?.BeginTimelineFrame();
            NativeComposite?.BeginTimelineFrame();
            if (NativeLayers != null) Director.instance?._stageController?.PrepareNativeWorksheet(CurrentWorksheet);
            MonitorSession?.EvaluateControls(CurrentWorksheet, Mathf.FloorToInt(_currentFrame), _playMode, OnUpdateMonitorControl);
            if (NativeLayers != null)
            {
                var sheet = CurrentWorksheet;
                AlterUpdate_CrowdControl(sheet, _currentFrame);
                AlterUpdate_UVScrollLight(sheet, _currentFrame);
                AlterUpdate_BgColor1(sheet, _currentFrame);
                AlterUpdate_BgColor2(sheet, Mathf.FloorToInt(_currentFrame));
                AlterUpdate_TransformControl(sheet, _currentFrame);
                Director.instance?._stageController?.EvaluateRendererTimeline(sheet, Mathf.FloorToInt(_currentFrame), _playMode);
                AlterUpdate_ObjectControl(sheet, _currentFrame);
                AlterUpdate_AnimationControl(sheet, _currentFrame);
                AlterUpdate_Billboard(sheet, Mathf.FloorToInt(_currentFrame));
                AlterUpdate_Props(sheet, _currentFrame);
                AlterUpdate_PropsAttach(sheet, _currentFrame);
                AlterUpdate_ParentConstraint(sheet, Mathf.FloorToInt(_currentFrame), currentLiveTime);
                Director.instance?._stageController?.EvaluateNativeLighting(sheet, Mathf.FloorToInt(_currentFrame), currentLiveTime, _playMode);
                PostTimeline?.UpdateEarly(sheet, Mathf.FloorToInt(_currentFrame), _playMode);
                // AlterUpdate0x4DE6067 is late in the early-frame chain, after
                // TransmittedLightMask and before TransparentCamera/Contact/RayHit/ScreenCapture.
                OnUpdateNativeVoice?.Invoke(sheet, Mathf.FloorToInt(_currentFrame), currentLiveTime);
                ScreenCaptures?.Evaluator.Evaluate(sheet.ScreenCaptureDataList, Mathf.FloorToInt(_currentFrame), ScreenCaptures.Request);
                if (Director.instance != null)
                {
                    // Native stage/prop constraints use LateUpdateBeforeModel=1.
                    _nativeParentConstraints?.ApplyBeforeAnimation(Director.instance.PresentationTick);
                    Director.instance.propsManager.ApplyBeforeAnimation(Director.instance.PresentationTick);
                }
            }
            AlterUpdate_CharaMotionSequence(liveTime);
            AlterUpdate_FacialData(liveTime);
            AlterUpdate_LipSync(liveTime);
            AlterUpdate_LipSync2(liveTime);
            _isNowAlterUpdate = false;
        }

        public void AlterLateUpdate()
        {
            LiveTimelineWorkSheet workSheet = CurrentWorksheet;
            if (!workSheet.enableAtRuntime)
            {
                Director.instance?._stageController?.EvaluateRendererTimeline(workSheet, Mathf.FloorToInt(_currentFrame), _playMode);
                AlterUpdate_BgColor2(workSheet, Mathf.FloorToInt(_currentFrame));
                return;
            }
            _isNowAlterUpdate = true;
            Vector3 outLookAt = Vector3.zero;
            if (_nativeFormation != null)
            {
                if (_nativeFormation.HasPendingPose && Director.instance != null)
                    _nativeFormation.ApplyPose(Director.instance.PresentationTick);
            }
            else
            {
                AlterLateUpdate_FormationOffset(currentLiveTime);
            }
            _nativeMotionIk?.Solve();
            AlterUpdate_CharaWind(workSheet, Mathf.FloorToInt(_currentFrame), currentLiveTime,
                Director.instance != null ? Director.instance.CharaContainerScript.Count : 0);
            // Native AlterLateUpdate0x4DC0785 drives EFFECT before camera-layer/pose work.
            if (NativeLayers != null) AlterUpdate_Effect(workSheet, _currentFrame);
            _cameraLayerState.Evaluate(workSheet.cameraLayerKeys, Mathf.FloorToInt(_currentFrame), _playMode);
            _cameraPosLayerOffset = _cameraLookAtLayerOffset = Vector3.zero;
            _cameraLayerHasPose = _cameraLayerHasLookAt = false;
            AlterUpdate_CameraSwitcher(workSheet, _currentFrame);
            AlterUpdate_CameraPos(workSheet, _currentFrame);
            AlterUpdate_CameraLookAt(workSheet, _currentFrame, ref outLookAt);
            if (_cameraLayerHasPose && _cameraLayerHasLookAt
                && (_cameraPosLayerOffset != Vector3.zero || _cameraLookAtLayerOffset != Vector3.zero))
                LiveCameraLayerState.Apply(GetCamera(workSheet.targetCameraIndex).cacheTransform,
                    ref outLookAt, _cameraPosLayerOffset, _cameraLookAtLayerOffset);
            AlterUpdate_CameraFov(workSheet, _currentFrame);
            //0x4DC0A34 applies owner-scale cancellation separately, after camera FOV.
            if (NativeLayers != null) AlterUpdate_NativeEffectScale(workSheet, Mathf.FloorToInt(_currentFrame));
            AlterUpdate_CameraRoll(workSheet, _currentFrame);
            AlterUpdate_HandShakeCamera(workSheet, _currentFrame);
            MonitorSession?.EvaluateCameras(workSheet, Mathf.FloorToInt(_currentFrame), Mathf.FloorToInt(_oldFrame),
                currentLiveTime, _deltaTimeRatio, _playMode);
            AlterUpdate_MultiCamera(workSheet, _currentFrame);
            if (NativeLayers != null) AlterUpdate_NativeEyeCameras(workSheet, Mathf.FloorToInt(_currentFrame));
            AlterUpdate_GlobalLight(workSheet, _currentFrame);
            AlterUpdate_FacialToon(workSheet, Mathf.FloorToInt(_currentFrame));
            if (NativeLayers != null)
            {
                AlterUpdate_CharaFootLight(workSheet, _currentFrame);
                AlterUpdate_PropsLate(workSheet, _currentFrame);
                PostTimeline?.UpdateLate(workSheet, Mathf.FloorToInt(_currentFrame), _playMode,
                    outLookAt, _multiCameraLookAtArray, EnableNativePostEffects);
                NativeComposite?.UpdateFinalState(workSheet, Mathf.FloorToInt(_currentFrame), Mathf.FloorToInt(_oldFrame), _playMode);
                AlterUpdate_Fade(workSheet, _currentFrame);
            }
            else
            {
                AlterUpdate_GlobalFog(workSheet, _currentFrame);
                AlterUpdate_Fade(workSheet, _currentFrame);
                AlterUpdate_RadialBlur(workSheet, _currentFrame);
                AlterUpdate_BlinkLight(workSheet, _currentFrame);
                AlterUpdate_CrowdControl(workSheet, _currentFrame);
                AlterUpdate_UVScrollLight(workSheet, _currentFrame);
                AlterUpdate_Spotlight3d(workSheet, _currentFrame);
                AlterUpdate_CharaFootLight(workSheet, _currentFrame);
                AlterUpdate_BgColor1(workSheet, _currentFrame);
                AlterUpdate_BgColor2(workSheet, Mathf.FloorToInt(_currentFrame));
                AlterUpdate_TransformControl(workSheet, _currentFrame);
                Director.instance?._stageController?.EvaluateRendererTimeline(workSheet, Mathf.FloorToInt(_currentFrame), _playMode);
                AlterUpdate_ObjectControl(workSheet, _currentFrame);
                AlterUpdate_AnimationControl(workSheet, _currentFrame);
                AlterUpdate_Billboard(workSheet, Mathf.FloorToInt(_currentFrame));
                AlterUpdate_Props(workSheet, _currentFrame);
                AlterUpdate_PropsAttach(workSheet, _currentFrame);
                AlterUpdate_PropsLate(workSheet, _currentFrame);
                AlterUpdate_PostFilm(workSheet, _currentFrame);
                AlterUpdate_PostFilm2(workSheet, _currentFrame);
                AlterUpdate_PostFilm3(workSheet, _currentFrame);
                if (_enableAnimatedBloom) AlterUpdate_PostEffectBloomDiffusion(workSheet, _currentFrame);
                AlterUpdate_TiltShift(workSheet, _currentFrame);
                AlterUpdate_PostEffectDOF(workSheet, _currentFrame);
                AlterUpdate_MultiCameraPostEffectBloomDiffusion(workSheet, _currentFrame);
            }
            if (NativeLayers == null) AlterUpdate_Effect(workSheet, _currentFrame);

            _isNowAlterUpdate = false;
            
            if (IsRecordVMD)
            {
                var currentFrame = Mathf.RoundToInt(_currentFrame);
                var oldFrame = Mathf.RoundToInt(_oldFrame);
                CacheCamera cacheCamera = GetCamera(workSheet.targetCameraIndex);
                if ((oldFrame == currentFrame && currentFrame > 0)|| cacheCamera == null) return;

                LiveCameraFrame lastframe = RecordFrames.Count > 0 ? RecordFrames[RecordFrames.Count - 1] : null;
                
                var transform = cacheCamera.cacheTransform;
                var camera = cacheCamera.camera;
                LiveCameraFrame frame = new LiveCameraFrame(currentFrame, transform, camera.fieldOfView, lastframe);
                RecordFrames.Add(frame);

                for (int i = 0; i < MultiRecordFrames.Count; i++) 
                {
                    var MulFrame = MultiRecordFrames[i];
                    LiveCameraFrame lastMulframe = MulFrame.Count > 0 ? MulFrame[MulFrame.Count - 1] : null;
                    MultiCamera MulCamera = _multiCamera[i];
                    var cam = MulCamera.GetCamera();
                    LiveCameraFrame mulframe = new LiveCameraFrame(currentFrame, MulCamera.transform, cam.fieldOfView, lastMulframe);
                    MulFrame.Add(mulframe);
                }

                if (currentFrame % 2 == 0) RecordUma?.Invoke(); //Set 30 FPS
            }
        }

        // Native0x4DC85C0: min(20, characterObjectList.Count); list Disable/play-mode
        // gates; no per-key Disable filter. ModelController-array delivery maps to
        // this viewer's one CharacterSpringOwner for the SAME actor slot.
        public void AlterUpdate_CharaWind(LiveTimelineWorkSheet sheet, int frame, float time, int actorCount)
        {
            if (sheet == null || !sheet.enableAtRuntime || sheet.charaWind == null || OnUpdateCharaWind == null) return;
            int count = Math.Min(Math.Max(actorCount, 0), LiveTimelineCharaWindData.SerializedSlotCount);
            for (int slot = 0; slot < count; ++slot)
            {
                var evaluator = _charaWindEvaluators[slot] ??
                    (_charaWindEvaluators[slot] = new LiveTimelineCharaWindEvaluator());
                var sample = evaluator.Evaluate(sheet.charaWind.GetKeyList(slot), frame, time, _playMode);
                if (sample.Command != LiveCharaWindCommand.None) OnUpdateCharaWind(slot, sample);
            }
        }

        private void InitializeNativeMotionSequences(int[] motionSequence)
        {
            var director = Director.instance;
            if (motionSequence == null || motionSequence.Length < director.NativeActors.Count)
                throw new InvalidOperationException("Native motion map does not cover the original actor slots.");
            ReleaseNativeMotionSequences();
            var initialized = new List<LiveNativeMotionSequence>();
            try
            {
                _nativeMotionClips = new LiveNativeMotionClipLibrary(UmaViewerMain.Instance.AbList);
                _nativeMotionIk = new LiveNativeMotionIkSession(director.NativeActors);
                _nativeMotionGroupIndices = motionSequence.Take(director.NativeActors.Count).ToArray();
                var groups = CurrentWorksheet.charaMotSeqList;
                if (groups == null) throw new InvalidOperationException("Native worksheet body-motion groups are missing.");
                _keyArray = groups.Select(group => group?.keys).ToArray();
                var swapContext = LiveNativeMotionSwapContext.FromActors(director.NativeActors,
                    id => NativeDressHandProvider != null ? NativeDressHandProvider(id)
                        : throw new InvalidOperationException("Native DressDataExtension provider is not installed."));
                for (int actorIndex = 0; actorIndex < director.NativeActors.Count; actorIndex++)
                {
                    var owner = director.NativeActors[actorIndex];
                    if (owner == null || owner.CurrentModel == null)
                        throw new InvalidOperationException("Native motion actor is uninitialized at " + actorIndex);
                    int groupIndex = _nativeMotionGroupIndices[actorIndex];
                    if (groupIndex < 0 || groupIndex >= groups.Count || groups[groupIndex] == null)
                        throw new InvalidOperationException("Native motion group is unavailable for actor " + actorIndex);
                    var model = owner.CurrentModel;
                    float rate = LiveNativeMotionClock.HeightRate(model.NativeBodyScale, model.Container.NativeModelScale);
                    var sequence = new LiveNativeMotionSequence(actorIndex, rate,
                        owner.Models.Select(parts => parts.Container.transform), _nativeMotionClips,
                        owner.Models.Select(parts => parts.Container.UmaAnimator).ToArray(), swapContext);
                    initialized.Add(sequence);
                    int slot = actorIndex;
                    sequence.IkAnimationRates = () => _nativeMotionIk.AnimationRates(slot);
                    var motionGroup = groups[groupIndex];
                    int? overrideCharacter = NativeSystemTextOverrideCharacter?.Invoke(groupIndex, slot);
                    int systemCharacter = overrideCharacter ?? owner.Plan.Context.CharacterId;
                    LiveNativeRandomSystemText random = null;
                    sequence.SystemMotion = new LiveNativeSystemMotionOwner(systemCharacter, () => NativeMotionMaster,
                        _nativeMotionClips, key =>
                        {
                            if (!key.UseRandomMotionSystemText) return key.overrideMotionSysTextId;
                            if (random == null)
                            {
                                if (owner.Plan.Context.IsMob && !overrideCharacter.HasValue)
                                    throw new InvalidOperationException("Native mob system-text override character was not prepared.");
                                random = new LiveNativeRandomSystemText(motionGroup, systemCharacter,
                                    NativeMotionMaster, NativeSystemTextShuffle, owner.Plan.Context.IsMob);
                            }
                            return random.Resolve(key);
                        });
                    _nativeSystemTextSubscriptions.Add(BindNativeSystemTextProducer(slot, sequence.SystemMotion));
                    sequence.SetKeys(motionGroup.keys);
                }
                _nativeMotionSequences = initialized.ToArray();
            }
            catch (Exception startup)
            {
                var failures = new List<Exception> { startup };
                for (int i = initialized.Count - 1; i >= 0; i--)
                    try { initialized[i].Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
                try { ReleaseNativeMotionSequences(); } catch (Exception cleanup) { failures.Add(cleanup); }
                if (failures.Count > 1) throw new AggregateException("Native motion sequence startup and rollback failed.", failures);
                throw;
            }
        }
        // One typed producer bridge owns both forwards; the ORIGINAL actor slot is a
        // closure/lease field, never inferred from a motion-group index or frame payload.
        public IDisposable BindNativeSystemTextProducer(int slot, LiveNativeSystemMotionOwner producer)
        {
            if (slot < 0 || slot >= LiveCharaSlots.Count) throw new ArgumentOutOfRangeException(nameof(slot));
            return new NativeSystemTextSubscription(this, slot, producer);
        }
        private sealed class NativeSystemTextSubscription : IDisposable
        {
            readonly LiveTimelineControl timeline;
            readonly int slot;
            LiveNativeSystemMotionOwner producer;
            bool delivered, typedDelivery;
            internal NativeSystemTextSubscription(LiveTimelineControl timeline, int slot, LiveNativeSystemMotionOwner producer)
            {
                this.timeline = timeline; this.slot = slot;
                this.producer = producer ?? throw new ArgumentNullException(nameof(producer));
                producer.SubMotionFrame += Forward;
                producer.SubMotionReset += Reset;
            }
            void Forward(LiveNativeSystemTextFrame frame)
            {
                var typed = timeline.OnNativeSystemTextSubMotionFrame;
                if (delivered && typedDelivery != (typed != null))
                    throw new InvalidOperationException("Native system-text consumer shape changed without resetting actor " + slot);
                if (typed != null)
                {
                    delivered = typedDelivery = true;
                    typed(slot, frame);
                    return;
                }
                if (frame.UseOverrideFacialMotion)
                {
                    var legacy = timeline.OnNativeSystemTextSubMotion;
                    if (legacy == null) throw new InvalidOperationException("Native system-text facial/ear/tail consumer is not installed for actor " + slot);
                    delivered = true; typedDelivery = false;
                    legacy(slot, frame.Text, frame.Selected, frame.IsSecond, frame.SelectedSetTime, frame.EyeTraceSmoothness);
                }
                else if (delivered) Reset();
                // With no previous override, false has no resources/state to stop.
            }
            void Reset()
            {
                if (!delivered) return;
                delivered = false;
                var reset = timeline.OnNativeSystemTextReset;
                if (reset == null) throw new InvalidOperationException("Native system-text reset consumer is not installed for actor " + slot);
                reset(slot);
            }
            public void Dispose()
            {
                var source = producer;
                if (source == null) return;
                producer = null;
                try { Reset(); }
                finally
                {
                    source.SubMotionFrame -= Forward;
                    source.SubMotionReset -= Reset;
                }
            }
        }

        private void ResetNativeSystemText()
        {
            if (_nativeMotionSequences == null) return;
            var failures = new List<Exception>();
            for (int i = _nativeMotionSequences.Length - 1; i >= 0; i--)
                try { _nativeMotionSequences[i]?.SystemMotion?.Reset(); }
                catch (Exception cleanup) { failures.Add(cleanup); }
            if (failures.Count != 0) throw new AggregateException("Native system-text worksheet reset failed.", failures);
        }
        public void ReleaseNativeMotionSequences()
        {
            var failures = new List<Exception>();
            var sequences = _nativeMotionSequences; _nativeMotionSequences = null; _nativeMotionGroupIndices = null;
            // Reset reaches live actor owners while bindings still exist. Detach every
            // producer even if a target's restoration throws; then release shared clips.
            if (sequences != null)
                for (int i = sequences.Length - 1; i >= 0; i--)
                    try { sequences[i]?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            for (int i = _nativeSystemTextSubscriptions.Count - 1; i >= 0; i--)
                try { _nativeSystemTextSubscriptions[i].Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            _nativeSystemTextSubscriptions.Clear();
            var ik = _nativeMotionIk; _nativeMotionIk = null;
            try { ik?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            var clips = _nativeMotionClips; _nativeMotionClips = null;
            try { clips?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            if (failures.Count != 0) throw new AggregateException("Native motion timeline teardown failed.", failures);
        }
        public void BindNativeFormation(LiveNativeFormationSession session)
        {
            if (_nativeFormation != null && !ReferenceEquals(_nativeFormation, session))
                throw new InvalidOperationException("Native formation session is already bound.");
            _nativeFormation = session ?? throw new ArgumentNullException(nameof(session));
        }

        public void ReleaseNativeTimelineOwners()
        {
            // An earlier owner's failure must not strand another owner or replace the
            // original exception when facial reset/motion cleanup also fails.
            var failures = new List<Exception>();
            var effects = _effectController; _effectController = null;
            try { effects?.Clear(); } catch (Exception cleanup) { failures.Add(cleanup); }
            var formation = _nativeFormation; _nativeFormation = null;
            try { formation?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            var constraints = _nativeParentConstraints; _nativeParentConstraints = null;
            try { constraints?.Dispose(); } catch (Exception cleanup) { failures.Add(cleanup); }
            try { ReleaseNativeMotionSequences(); } catch (Exception cleanup) { failures.Add(cleanup); }
            if (failures.Count != 0) throw new AggregateException("Native timeline owner teardown failed.", failures);
        }
        private void OnDestroy() => ReleaseNativeTimelineOwners();

        public void AlterUpdate_CharaMotionSequence(float liveTime)
        {
            if (_nativeMotionSequences != null)
            {
                var sheet = CurrentWorksheet;
                int frame = Mathf.FloorToInt(liveTime * kTargetFpsF);
                if (_nativeFormation != null && Director.instance != null)
                    _nativeFormation.Prepare(sheet, frame, _playMode, Director.instance.PresentationTick, changeVisibility: !IsRecordVMD);
                _nativeMotionIk?.Prepare(sheet, frame, _playMode);
                for (int actor = 0; actor < _nativeMotionSequences.Length; actor++)
                {
                    int group = _nativeMotionGroupIndices[actor];
                    if (sheet.charaMotSeqList == null || group >= sheet.charaMotSeqList.Count || sheet.charaMotSeqList[group] == null)
                        throw new InvalidOperationException("Selected native worksheet lost motion group " + group);
                    var sequence = _nativeMotionSequences[actor];
                    sequence.SetKeys(sheet.charaMotSeqList[group].keys);
                    sequence.Sample(frame, liveTime, kTargetFpsF, sheet.timescaleKeys);
                }
                // Every outfit/body Animation.Sample has completed. System-text Accept
                // ran from its typed event BEFORE that sample; now publish facial/ear/tail
                // rest inputs before competing ordinary facial families and springs.
                if (OnNativeSystemTextSubMotionFrame != null && OnNativeBodyMotionsSampled == null)
                    throw new InvalidOperationException("Native typed system-text consumer has no post-body sampling boundary.");
                OnNativeBodyMotionsSampled?.Invoke();
                return;
            }
            if (_motionSequenceArray != null)
                foreach (var motion in _motionSequenceArray)
                    motion?.AlterUpdate(liveTime, CurrentWorksheet.timescaleKeys);
        }

        public void AlterUpdate_FacialData(float liveTime)
        {
            if (OnUpdateFacial == null || Director.instance == null) return;
            var sheet = CurrentWorksheet;
            int frame = Mathf.FloorToInt(liveTime * kTargetFpsF);
            if (!_facialNoiseState.IsInitialized) _facialNoiseState.Initialize();
            // GetFacialData0x4DEBD20 routes an actor through the authored motion map in
            // Motion mode. Each delivery starts empty; missing lists cannot inherit another actor.
            for (int slot = 0; slot < Director.instance.characterCount && slot < LiveCharaSlots.Count; slot++)
            {
                var facial = LiveTimelineFacialRouting.Resolve(data, sheet, slot);
                if (facial == null) continue;
                int selectedFrame = _facialNoiseState.SampleFrame(sheet.facialNoiseKeys, data.FacialLineType,
                    slot, frame, liveTime);
                var info = LiveTimelineFacialRouting.Sample(facial, selectedFrame, _playMode);
                LiveFacialEyeTrackSelector.Apply(ref info, facial, sheet.other4EyeTrackKeys,
                    slot, selectedFrame, frame, _playMode);
                if (facial.tailMotionKeys != null)
                {
                    var evaluator = _tailMotionEvaluators[slot] ?? (_tailMotionEvaluators[slot] = new LiveTimelineTailMotionEvaluator());
                    LiveTimelineFacialRouting.ApplyTailSample(ref info,
                        evaluator.Evaluate(facial.tailMotionKeys, selectedFrame, liveTime, sheet.timescaleKeys, _playMode));
                }
                // 0x4DEBE20 shifts facial consumer time even when noise-frame selection is disabled.
                // Tail animation above deliberately retains the unshifted live clock.
                OnUpdateFacial(info, _facialNoiseState.EventTime(slot, liveTime), slot);
            }
        }

        private void SetupFacialUpdateInfo_Mouth(ref FacialDataUpdateInfo updateInfo, LiveTimelineKeyFacialMouthDataList keys, float time)
        {
            LiveTimelineKey liveTimelineKey = null;
            LiveTimelineKey liveTimelineKey2 = null;
            LiveTimelineKey liveTimelineKey3 = null;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(keys, time);
            if (curKey != null)
            {
                liveTimelineKey = curKey.prevKey;
                liveTimelineKey2 = curKey.key;
                liveTimelineKey3 = curKey.nextKey;

                updateInfo.mouthPrev = liveTimelineKey as LiveTimelineKeyFacialMouthData;
                updateInfo.mouthCur = liveTimelineKey2 as LiveTimelineKeyFacialMouthData;
                updateInfo.mouthNext = liveTimelineKey3 as LiveTimelineKeyFacialMouthData;
                updateInfo.mouthKeyIndex = curKey.index;
            }
        }

        private void SetupFacialUpdateInfo_Eye(ref FacialDataUpdateInfo updateInfo, LiveTimelineKeyFacialEyeDataList keys, float time)
        {
            LiveTimelineKey liveTimelineKey = null;
            LiveTimelineKey liveTimelineKey2 = null;
            LiveTimelineKey liveTimelineKey3 = null;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(keys, time);
            if (curKey != null)
            {
                liveTimelineKey = curKey.prevKey;
                liveTimelineKey2 = curKey.key;
                liveTimelineKey3 = curKey.nextKey;

                updateInfo.eyePrev = liveTimelineKey as LiveTimelineKeyFacialEyeData;
                updateInfo.eyeCur = liveTimelineKey2 as LiveTimelineKeyFacialEyeData;
                updateInfo.eyeNext = liveTimelineKey3 as LiveTimelineKeyFacialEyeData;
                updateInfo.eyeKeyIndex = curKey.index;
            }
        }

        private void SetupFacialUpdateInfo_Effect(ref FacialDataUpdateInfo updateInfo, LiveTimelineKeyFacialEffectDataList keys, float time)
        {
            LiveTimelineKey liveTimelineKey = null;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(keys, time);
            if (curKey != null)
            {
                liveTimelineKey = curKey.key;

                updateInfo.effect = liveTimelineKey as LiveTimelineKeyFacialEffectData;
                updateInfo.effectKeyIndex = curKey.index;
            }
        }

        private void SetupFacialUpdateInfo_Eyebrow(ref FacialDataUpdateInfo updateInfo, LiveTimelineKeyFacialEyebrowDataList keys, float time)
        {
            LiveTimelineKey liveTimelineKey = null;
            LiveTimelineKey liveTimelineKey2 = null;
            LiveTimelineKey liveTimelineKey3 = null;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(keys, time);
            if (curKey != null)
            {
                liveTimelineKey = curKey.prevKey;
                liveTimelineKey2 = curKey.key;
                liveTimelineKey3 = curKey.nextKey;

                updateInfo.eyebrowPrev = liveTimelineKey as LiveTimelineKeyFacialEyebrowData;
                updateInfo.eyebrowCur = liveTimelineKey2 as LiveTimelineKeyFacialEyebrowData;
                updateInfo.eyebrowNext = liveTimelineKey3 as LiveTimelineKeyFacialEyebrowData;
                updateInfo.eyebrowKeyIndex = curKey.index;
            }
        }

        private void SetupFacialUpdateInfo_Ear(ref FacialDataUpdateInfo updateInfo, LiveTimelineKeyFacialEarDataList keys, float time)
        {
            LiveTimelineKey liveTimelineKey = null;
            LiveTimelineKey liveTimelineKey2 = null;
            LiveTimelineKey liveTimelineKey3 = null;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(keys, time);
            if (curKey != null)
            {
                liveTimelineKey = curKey.prevKey;
                liveTimelineKey2 = curKey.key;
                liveTimelineKey3 = curKey.nextKey;

                updateInfo.earPrev = liveTimelineKey as LiveTimelineKeyFacialEarData;
                updateInfo.earCur = liveTimelineKey2 as LiveTimelineKeyFacialEarData;
                updateInfo.earNext = liveTimelineKey3 as LiveTimelineKeyFacialEarData;
                updateInfo.earKeyIndex = curKey.index;
            }
        }

        private void SetupFacialUpdateInfo_EyeTrack(ref FacialDataUpdateInfo updateInfo, LiveTimelineKeyFacialEyeTrackDataList keys, float time)
        {
            LiveTimelineKey liveTimelineKey = null;
            LiveTimelineKey liveTimelineKey2 = null;
            LiveTimelineKey liveTimelineKey3 = null;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(keys, time);
            if (curKey != null)
            {
                liveTimelineKey = curKey.prevKey;
                liveTimelineKey2 = curKey.key;
                liveTimelineKey3 = curKey.nextKey;

                updateInfo.eyeTrackPrev = liveTimelineKey as LiveTimelineKeyFacialEyeTrackData;
                updateInfo.eyeTrackCur = liveTimelineKey2 as LiveTimelineKeyFacialEyeTrackData;
                updateInfo.eyeTrackNext = liveTimelineKey3 as LiveTimelineKeyFacialEyeTrackData;
                updateInfo.eyeTrackKeyIndex = curKey.index;
            }
        }

        public void AlterUpdate_LipSync(float liveTime)
        {
            var lipDataList = CurrentWorksheet.ripSyncKeys;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(lipDataList, liveTime);

            if (curKey != null && curKey.index != -1)
            {
                this.OnUpdateLipSync(curKey, liveTime);
            }
        }

        public void AlterUpdate_LipSync2(float liveTime)
        {
            var lipDataList = CurrentWorksheet.ripSync2Keys;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(lipDataList, liveTime);

            if (curKey != null && curKey.index != -1)
            {
                this.OnUpdateLipSync(curKey, liveTime);
            }
        }

        public static void FindTimelineKey(out LiveTimelineKey curKey, out LiveTimelineKey nextKey, ILiveTimelineKeyDataList keys, float curFrame)
        {
            FindKeyResult findKeyResult = keys.FindKeyCached(curFrame, availableFindKeyCache);
            curKey = findKeyResult.key;

            if (curKey != null)
            {
                nextKey = keys.At(findKeyResult.index + 1);
            }
            else
            {
                nextKey = null;
            }
        }

        public void UpdateNativeEnvironmentBeforeFog(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode)
        {
            // AlterUpdate0x4DE5E8E/5EAD: after inset Tilt, before GlobalFog. Mirror
            // interpolation receives the same fractional live time as this control.
            NativeEnvironment.Evaluate(sheet, frame, mode);
            AlterUpdate_MirrorReflection(sheet, frame, currentLiveTime);
        }

        private void AlterUpdate_MirrorReflection(LiveTimelineWorkSheet sheet, int frame, float time)
        {
            if (OnUpdateMirrorReflection == null || sheet?.mirrorReflections == null) return;
            foreach (var group in sheet.mirrorReflections)
                if (LiveMirrorReflectionEvaluator.TryEvaluate(group, frame, time, _playMode, out var info))
                    OnUpdateMirrorReflection(in info);
        }

        private void AlterUpdate_CrowdControl(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            // Windows AlterUpdate_MobControl 0x49E4E50 / CyalumeControl 0x49D8C30.
            if (sheet.MobControlKeys != null && OnUpdateMobControl != null)
            {
                foreach (var group in sheet.MobControlKeys)
                {
                    var keys = group?.Keys;
                    if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                        || !keys.EnablePlayModeTimeline(_playMode)) continue;
                    FindTimelineKey(out var current, out var next, keys, currentFrame);
                    var key = current as LiveTimelineKeyMobControlData;
                    var nextKey = next as LiveTimelineKeyMobControlData;
                    if (key == null) continue;
                    key.OnLoad(this);
                    nextKey?.OnLoad(this);
                    float t = nextKey != null && nextKey.interpolateType != LiveCameraInterpolateType.None
                        ? CalculateInterpolationValue(key, nextKey, currentFrame) : 0f;
                    var info = CrowdControlSampling.Sample(group.GroupIndex, key, nextKey, t);
                    OnUpdateMobControl(ref info);
                }
            }
            if (sheet.CyalumeControlKeys != null && OnUpdateCyalumeControl != null)
            {
                foreach (var group in sheet.CyalumeControlKeys)
                {
                    var keys = group?.Keys;
                    if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                        || !keys.EnablePlayModeTimeline(_playMode)) continue;
                    FindTimelineKey(out var current, out var next, keys, currentFrame);
                    var key = current as LiveTimelineKeyCyalumeControlData;
                    var nextKey = next as LiveTimelineKeyCyalumeControlData;
                    if (key == null) continue;
                    key.OnLoad(this);
                    nextKey?.OnLoad(this);
                    float t = nextKey != null && nextKey.interpolateType != LiveCameraInterpolateType.None
                        ? CalculateInterpolationValue(key, nextKey, currentFrame) : 0f;
                    var info = CrowdControlSampling.Sample(group.GroupIndex, key, nextKey, t);
                    OnUpdateCyalumeControl(ref info);
                }
            }
            OnCrowdControlUpdated?.Invoke();
        }

        private void AlterLateUpdate_FormationOffset(float liveTime)
        {

            var formationList = CurrentWorksheet.formationOffsetSet.Init();

            for (int i = 0; i < Director.instance.characterCount; i++)
            {
                LiveTimelineKeyIndex curKey = AlterUpdate_Key(formationList[i], liveTime);

                if (curKey != null && curKey.index != -1)
                {
                    LateUpdateFormationOffset_Transform(i, curKey, liveTime);
                }
            }
        }

        private static float LinearInterpolateKeyframes(LiveTimelineKey from, LiveTimelineKey to, float curFrame)
        {
            int num = to.frame - from.frame;
            return Mathf.Clamp01((curFrame - (float)from.frame) / (float)num);
        }

        private static float CurveInterpolateKeyframes(LiveTimelineKey from, LiveTimelineKey to, float curFrame)
        {
            LiveTimelineKeyWithInterpolate liveTimelineKeyWithInterpolate = from as LiveTimelineKeyWithInterpolate;
            LiveTimelineKeyWithInterpolate liveTimelineKeyWithInterpolate2 = to as LiveTimelineKeyWithInterpolate;
            if (liveTimelineKeyWithInterpolate == null)
            {
                return 0f;
            }
            if (liveTimelineKeyWithInterpolate2 == null)
            {
                return 0f;
            }
            int num = to.frame - from.frame;
            float time = Mathf.Clamp01((curFrame - (float)from.frame) / (float)num);
            return liveTimelineKeyWithInterpolate2.curve.Evaluate(time);
        }

        private static float EaseInterpolateKeyframes(LiveTimelineKey from, LiveTimelineKey to, float curFrame)
        {
            LiveTimelineKeyWithInterpolate liveTimelineKeyWithInterpolate = from as LiveTimelineKeyWithInterpolate;
            LiveTimelineKeyWithInterpolate liveTimelineKeyWithInterpolate2 = to as LiveTimelineKeyWithInterpolate;
            if (liveTimelineKeyWithInterpolate == null)
            {
                return 0f;
            }
            if (liveTimelineKeyWithInterpolate2 == null)
            {
                return 0f;
            }
            int num = to.frame - from.frame;
            return LiveTimelineEasing.GetValue(liveTimelineKeyWithInterpolate2.easingType, curFrame - (float)from.frame, 0f, 1f, (float)num);
        }



        //�޸�(Live�ݳ����������ƺ�λ�ñ任���)
        public void LateUpdateFormationOffset_Transform(int targetIndex, LiveTimelineKeyIndex curKeyIndex, float time)
        {
            bool ControlMode = UmaViewerUI.Instance != null && UmaViewerUI.Instance.isControlMode;

            LiveTimelineKeyFormationOffsetData curKey = curKeyIndex.key as LiveTimelineKeyFormationOffsetData;
            LiveTimelineKeyFormationOffsetData nextKey = curKeyIndex.nextKey as LiveTimelineKeyFormationOffsetData;

            var chara = Director.instance.CharaContainerScript[targetIndex];
            if (!chara) return;


            if (ControlMode)
            {
                if (chara.LiveVisible != curKey.visible)
                {
                    chara.Materials.ForEach(m =>
                    {
                        foreach (var key in m.Renderers.Keys)
                        {
                            if (key.gameObject.activeSelf != curKey.visible)
                                key.gameObject.SetActive(curKey.visible);
                        }
                    });
                    chara.LiveVisible = curKey.visible;
                }
                
    
                if (curKey.visible || IsRecordVMD)
                {
                    if (!string.IsNullOrEmpty(curKey.ParentObjectName))
                    {
                        var parent_transform = curKey.GetParentObjectTransform(this);
                        if (parent_transform)
                        {
                            if (chara.transform.parent != parent_transform)
                            {
                                chara.transform.SetParent(parent_transform);
                            }
                        }
                    }
                    else if (chara.transform.parent)
                    {
                        chara.transform.SetParent(null);
                    }

                    // Unknown/missing character height disables correction via the native h > 0 guard.
                    // The locator's height getter is the source; Position.y is never a height input.
                    float characterHeight = 0f;
                    if (curKey.isEnabledOffset && targetIndex >= 0 && targetIndex < _liveCharactorLocators.Length
                        && _liveCharactorLocators[targetIndex] != null)
                    {
                        characterHeight = _liveCharactorLocators[targetIndex].liveCharaHeightValue;
                    }
                    // Native RVA 0x49DC850 uses _cameraTargetCharaHeight (this+0x2A8) when
                    // isEnabledOffsetCameraTargetChara is set. This viewer has no camera-height
                    // updater yet: retain the decoded 158 baseline until that value is resolved,
                    // rather than infer it from the camera position or an arbitrary character.
                    float baselineHeight = BaseCharaHeight;
    
                    if (nextKey != null && nextKey.interpolateType != LiveCameraInterpolateType.None)
                    {
                        float ratio = CalculateInterpolationValue(curKey, nextKey, time * 60);
                        chara.transform.localPosition = ApplyFormationHeightOffset(
                            Vector3.Lerp(curKey.Position, nextKey.Position, ratio), curKey, nextKey,
                            ratio, characterHeight, baselineHeight);
                        var x = chara.transform.eulerAngles.x;
                        var z = chara.transform.eulerAngles.z;
                        chara.transform.eulerAngles = new Vector3(x, Mathf.Lerp(curKey.RotationY, nextKey.RotationY, ratio), z);
    
                        var local_x = chara.Position.localEulerAngles.x;
                        var local_z = chara.Position.localEulerAngles.z;
                        chara.Position.localEulerAngles = new Vector3(local_x, Mathf.Lerp(curKey.LocalRotationY, nextKey.LocalRotationY, ratio), local_z);
                    }
                    else
                    {
                        chara.transform.localPosition = ApplyFormationHeightOffset(
                            curKey.Position, curKey, null, 0f, characterHeight, baselineHeight);
                        var x = chara.transform.eulerAngles.x;
                        var z = chara.transform.eulerAngles.z;
                        chara.transform.eulerAngles = new Vector3(x, curKey.RotationY, z);
    
                        var local_x = chara.Position.localEulerAngles.x;
                        var local_z = chara.Position.localEulerAngles.z;
                        chara.Position.localEulerAngles = new Vector3(local_x, curKey.LocalRotationY, local_z);
                    }
                }
            }
            else
            {
                if (curKey.visible || IsRecordVMD)
                {
                    if (!string.IsNullOrEmpty(curKey.ParentObjectName))
                    {
                        var parent_transform = curKey.GetParentObjectTransform(this);
                        if (parent_transform && chara.transform.parent != parent_transform)
                        {
                            chara.transform.SetParent(parent_transform);
                        }
                    }
                    else if (chara.transform.parent)
                    {
                        chara.transform.SetParent(null);
                    }
                }
            }
        }

        // Native AlterUpdate_FormationOffset, RVA 0x49DC850: interface slot 0x1F reads
        // liveCharaHeightValue (confirmed at VA 0x1849DD54F, return in xmm0), not Position.y.
        // Interpolate both offset vectors with the formation ratio; the current key gates
        // correction even if the next key disables it. Native divisors remain 32 / -28
        // even when a resolved camera-target height supplies a different baseline.
        public static Vector3 ApplyFormationHeightOffset(
            Vector3 pos, LiveTimelineKeyFormationOffsetData key,
            LiveTimelineKeyFormationOffsetData nextKey, float ratio,
            float characterHeight, float baselineHeight)
        {
            if (key == null || !key.isEnabledOffset || !(characterHeight > 0f)) return pos;

            Vector3 offsetMax = key.offsetMaxPosition;
            Vector3 offsetMin = key.offsetMinPosition;
            if (nextKey != null && nextKey.interpolateType != LiveCameraInterpolateType.None)
            {
                offsetMax = Vector3.Lerp(offsetMax, nextKey.offsetMaxPosition, ratio);
                offsetMin = Vector3.Lerp(offsetMin, nextKey.offsetMinPosition, ratio);
            }

            if (characterHeight > baselineHeight)
            {
                return pos + offsetMax * ((characterHeight - baselineHeight) / (BaseCharaHeightMax - BaseCharaHeight));
            }
            if (characterHeight < baselineHeight)
            {
                return pos + offsetMin * ((characterHeight - baselineHeight) / (BaseCharaHeightMin - BaseCharaHeight));
            }
            return pos;
        }



        public static void FindTimelineKeyCurrent(out LiveTimelineKey curKey, ILiveTimelineKeyDataList keys, float curFrame)
        {
            LiveTimelineKey nextKey;
            FindTimelineKey(out curKey, out nextKey, keys, curFrame);
        }

        public static void FindTimelineKeyCurrent(out LiveTimelineKeyIndex curKey, ILiveTimelineKeyDataList keys, float curTime)
        {
            curKey = keys.FindCurrentKey(curTime);
        }

        public static void UpdateTimelineKeyCurrent(out LiveTimelineKeyIndex curKey, ILiveTimelineKeyDataList keys, float curTime)
        {
            curKey = keys.UpdateCurrentKey(curTime);
        }

        public static LiveTimelineKeyIndex AlterUpdate_Key(ILiveTimelineKeyDataList keys, float curTime)
        {
            LiveTimelineKeyIndex curKey = keys.TimeKeyIndex;

            if (curKey.index == -1 || Director.instance.sliderControl.is_Touched)
            {
                FindTimelineKeyCurrent(out curKey, keys, curTime);
            }
            else
            {
                UpdateTimelineKeyCurrent(out curKey, keys, curTime);
            }

            return curKey;
        }


        public Quaternion GetMultiCameraWorldRotation(int index)
        {
            if (_multiCameraCache == null || _multiCameraCache.Length <= index)
            {
                return Quaternion.identity;
            }
            return _multiCameraCache[index].cacheTransform.rotation;
        }

        public Vector3 GetMultiCameraWorldPosition(int index)
        {
            if (_multiCameraCache == null || _multiCameraCache.Length <= index)
            {
                return Vector3.zero;
            }
            return _multiCameraCache[index].cacheTransform.position;
        }


        public bool ExistsMultiCamera(int index)
        {
            if (_multiCameraCache != null && index < _multiCameraCache.Length)
            {
                return _multiCameraCache[index] != null;
            }
            return false;
        }

        public Vector3 GetCameraLayerOffset(LiveCharaPositionFlag flags)
        {
            return _cameraLayerState.Offset(GetHeightValueWithCharacters(flags));
        }

        private float GetHeightValueWithCharacters(LiveCharaPositionFlag flags)
        {
            // October0x4DEC310: no flags returns1; selected but missing slots return0.
            if ((int)flags <= 0) return 1f;
            float height = 0; int count = 0;
            for (int i = 0; i < liveCharactorLocators.Length; i++)
                if (LiveCharaSlots.Contains(flags, i) && liveCharactorLocators[i] != null)
                { height += liveCharactorLocators[i].liveCharaHeightValue; count++; }
            return count > 1 ? height / count : height;
        }

        private float GetCameraLookAtHeightRate(LiveTimelineKeyCameraLookAtData key)
        {
            // GetHeightRate0x4E03F10 / GetHeightRateWithCharacters0x4DEC200. Divide each
            // loaded physical height before averaging; this is not model or camera-layer scale.
            if (key.lookAtType == LiveCameraLookAtType.Direct || (int)key.lookAtCharaPos <= 0) return 1f;
            float rate = 0; int count = 0;
            for (int i = 0; i < liveCharactorLocators.Length; i++)
                if (LiveCharaSlots.Contains(key.lookAtCharaPos, i) && liveCharactorLocators[i] != null)
                { rate += liveCharactorLocators[i].liveCharaHeightValue / 158f; count++; }
            return count > 1 ? rate / count : rate;
        }

        private float CalculateCameraLookAtHeightRate(LiveTimelineKeyCameraLookAtData key,
            LiveTimelineKeyCameraLookAtData next, float frame)
        {
            float rate = GetCameraLookAtHeightRate(key);
            return next != null && next.interpolateType != LiveCameraInterpolateType.None
                ? Mathf.LerpUnclamped(rate, GetCameraLookAtHeightRate(next), CalculateInterpolationValue(key, next, frame))
                : rate;
        }

        public float GetCharacterHeight(LiveCharaPosition position)
        {
            int slot = LiveCharaSlots.Index(position);
            if (slot < 0 || slot >= liveCharactorLocators.Length || liveCharactorLocators[slot] == null)
                throw new ArgumentOutOfRangeException(nameof(position), position, "The native character position is not loaded.");
            return liveCharactorLocators[slot].liveCharaHeightValue;
        }

        public Vector3 GetPositionWithCharacters(LiveCharaPositionFlag posFlags, LiveCameraCharaParts parts, Vector3 charaPos, Vector3 cameraOffset)
        {
            Vector3 retPos = Vector3.zero;
            Vector3 tmpPos = Vector3.zero;
            if (posFlags == 0)
            {
                retPos = liveStageCenterPos;
                tmpPos = liveStageCenterPos;
            }
            else
            {
                int num = 0;
                switch (parts)
                {
                    case LiveCameraCharaParts.Face:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaHeadPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.Waist:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaWaistPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.LeftHandWrist:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaLeftHandWristPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.LeftHandAttach:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaLeftHandAttachPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.RightHandWrist:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaRightHandWristPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.RightHandAttach:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaRightHandAttachPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.Chest:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaChestPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.Foot:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos += liveCharactorLocators[i].liveCharaFootPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.ConstFaceHeight:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos.y += liveCharactorLocators[i].liveCharaConstHeightHeadPosition.y;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    retPos += charaPos;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.ConstWaistHeight:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos.y += liveCharactorLocators[i].liveCharaConstHeightWaistPosition.y;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    retPos += charaPos;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.ConstChestHeight:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos.y += liveCharactorLocators[i].liveCharaConstHeightChestPosition.y;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    retPos += charaPos;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.ConstFootHeight:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    retPos.y += liveCharactorLocators[i].liveCharaFootPosition.y;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    retPos += charaPos;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.InitFaceHeight:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    /*
                                    retPos += liveCharactorLocators[i].liveCharaHeadPosition;
                                    tmpPos += liveCharactorLocators[i].liveCharaConstHeightHeadPosition;
                                    Vector3 vector3 = cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    retPos += vector3;
                                    tmpPos += vector3;
                                    num++;
                                    */

                                    retPos += liveCharactorLocators[i].liveCharaInitialHeightHeadPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.InitChestHeight:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    /*
                                    retPos += liveCharactorLocators[i].liveCharaChestPosition;
                                    tmpPos += liveCharactorLocators[i].liveCharaConstHeightChestPosition;
                                    Vector3 vector2 = cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    retPos += vector2;
                                    tmpPos += vector2;
                                    num++;
                                    */

                                    retPos += liveCharactorLocators[i].liveCharaInitialHeightChestPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                    case LiveCameraCharaParts.InitWaistHeight:
                        {
                            for (int i = 0; i < liveCharaPositionMax; i++)
                            {
                                if (LiveCharaSlots.Contains(posFlags, i) && liveCharactorLocators[i] != null)
                                {
                                    /*
                                    retPos += liveCharactorLocators[i].liveCharaWaistPosition;
                                    tmpPos += liveCharactorLocators[i].liveCharaConstHeightWaistPosition;
                                    Vector3 vector = cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    retPos += vector;
                                    tmpPos += vector;
                                    num++;
                                    */

                                    retPos += liveCharactorLocators[i].liveCharaInitialHeightWaistPosition;
                                    retPos += cameraOffset * liveCharactorLocators[i].liveCharaHeightRatio;
                                    num++;
                                }
                            }
                            break;
                        }
                }
                bool flag = num > 1;
                if (flag)
                {
                    retPos /= (float)num;
                }
                /*
                if ((uint)(parts - 11) <= 2u)
                {
                    if (flag)
                    {
                        tmpPos /= (float)num;
                    }
                    retPos.y = tmpPos.y;
                }
                */
            }
            return retPos;
        }

        public Vector3 GetPositionWithCharacters(LiveCharaPositionFlag posFlags, LiveCameraCharaParts parts, Vector3 charaPos)
        {
            return GetPositionWithCharacters(posFlags, parts, charaPos, _cameraLayerOffset);
        }

        public static float CalculateInterpolationValue(LiveTimelineKey curKey, LiveTimelineKeyWithInterpolate nextKey, float frame)
        {
            float result = 0f;
            switch (nextKey.interpolateType)
            {
                case LiveCameraInterpolateType.Linear:
                    result = LinearInterpolateKeyframes(curKey, nextKey, frame);
                    break;
                case LiveCameraInterpolateType.Curve:
                    result = CurveInterpolateKeyframes(curKey, nextKey, frame);
                    break;
                case LiveCameraInterpolateType.Ease:
                    result = EaseInterpolateKeyframes(curKey, nextKey, frame);
                    break;
            }
            return result;
        }

        public void SetTimelineCamera(Camera cam, int index)
        {
            if (index < _cameraArray.Length)
            {
                if (_cameraArray[index] == null)
                {
                    _cameraArray[index] = new CacheCamera(cam);
                }
                else
                {
                    _cameraArray[index].Set(cam);
                }
                LiveTimelineCamera liveTimelineCamera = cam.gameObject.GetComponent<LiveTimelineCamera>();
                if (liveTimelineCamera == null)
                {
                    liveTimelineCamera = cam.gameObject.AddComponent<LiveTimelineCamera>();
                }
                _cameraScriptArray[index] = liveTimelineCamera;
                if (liveTimelineCamera != null)
                {
                    liveTimelineCamera.AlterAwake();
                }
            }
        }

        private void AlterUpdate_CameraSwitcher(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.cameraSwitcherKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !sheet.cameraSwitcherKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            LiveTimelineKey curKey = null;
            FindTimelineKeyCurrent(out curKey, sheet.cameraSwitcherKeys, currentFrame);
            if (curKey == null)
            {
                return;
            }
            LiveTimelineKeyCameraSwitcherData liveTimelineKeyCameraSwitcherData = curKey as LiveTimelineKeyCameraSwitcherData;
            if (this.OnUpdateCameraSwitcher != null)
            {
                this.OnUpdateCameraSwitcher(liveTimelineKeyCameraSwitcherData.cameraIndex);
            }
            else
            {
                if (liveTimelineKeyCameraSwitcherData.cameraIndex >= cameraArray.Length)
                {
                    return;
                }
                for (int i = 0; i < cameraArray.Length; i++)
                {
                    if (cameraArray[i] == null)
                    {
                        continue;
                    }
                    if (i == liveTimelineKeyCameraSwitcherData.cameraIndex)
                    {
                        if (!cameraArray[i].camera.enabled)
                        {
                            cameraArray[i].camera.enabled = true;
                            cameraScriptArray[i].enabled = true;
                        }
                    }
                    else if (cameraArray[i].camera.enabled)
                    {
                        cameraArray[i].camera.enabled = false;
                        cameraScriptArray[i].enabled = false;
                    }
                }
            }
        }

        private void AlterUpdate_CameraPos(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.cameraPosKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !sheet.cameraPosKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }

            CacheCamera camera = GetCamera(sheet.targetCameraIndex);
            if (camera == null)
            {
                return;
            }

            LiveTimelineKey curKey = null;
            LiveTimelineKey nextKey = null;
            FindTimelineKey(out curKey, out nextKey, sheet.cameraPosKeys, currentFrame);
            if (curKey == null)
            {
                return;
            }
            LiveTimelineKeyCameraPositionData liveTimelineKeyCameraPositionData = curKey as LiveTimelineKeyCameraPositionData;
            camera.camera.nearClipPlane = liveTimelineKeyCameraPositionData.nearClip;
            camera.camera.farClipPlane = liveTimelineKeyCameraPositionData.farClip;
            if (CalculateCameraPos(out var pos, sheet, curKey, nextKey, currentFrame))
            {
                camera.cacheTransform.position = pos;
                _cameraLayerHasPose = true;
                if (liveTimelineKeyCameraPositionData.setType == LiveCameraPositionType.Character)
                    _cameraPosLayerOffset = GetCameraLayerOffset(liveTimelineKeyCameraPositionData.charaRelativeBase);

            }
            if (NativeLayers != null || UseFaithfulCullMask)
            {
                // FAITHFUL: drive the real cull mask from the key's cullingLayer + clear to its BgColor (the
                // game's mechanism). The stage backdrop (layer 25 = Background3D_NotReflect) is culled in
                // showcase sections (cull excludes that bit) -> flat BgColor; normal sections keep it. No
                // char-isolation special-case. (BgColor ownership: ApplyGlobalFog skips overwriting it below.)
                if (_showcaseCam != null) RestoreMainShowcase();   // ensure the old isolation path isn't active
                if (NativeLayers == null || ((int)liveTimelineKeyCameraPositionData.attribute & 0x20000) != 0)
                    camera.camera.cullingMask = ResolveCullingMask((int)liveTimelineKeyCameraPositionData.cullingLayer);
                camera.camera.clearFlags = CameraClearFlags.SolidColor;
                if (LiveCameraBackgroundColor.IsEnabled(liveTimelineKeyCameraPositionData))
                    camera.camera.backgroundColor = ResolveMultiCameraBgColor(liveTimelineKeyCameraPositionData);
            }
            else
            {
                // R2-B fallback: main-camera SHOWCASE (char-isolation on the key's BgColor) — the grounded-gate
                // special-case, kept for A/B + safety.
                ApplyMainCameraShowcase(camera.camera, liveTimelineKeyCameraPositionData);
            }
            // Only the legacy LivePostFxRenderFeature owns the synthetic layer29.
            // Native paths use installed layer roles; stripping29 there could hide an
            // unrelated authored layer and cannot substitute for a native effect owner.
            if (NativeLayers == null) camera.camera.cullingMask &= ~(1 << LivePostFxLayer);
        }

        // Unity layer index of "LivePostFx" (ProjectSettings/TagManager.asset). Kept as a literal so the
        // cull-mask strip works even before the layer name is registered in a fresh checkout.
        internal const int LivePostFxLayer = 29;

        // --- Main-camera showcase (char-on-solid-colour sections) ---
        // Gate: the cameraPos key's cullingLayer EXCLUDES Background3d (632/633 = char+effect only; the normal
        // 639 keys include Background3d → full scene). When showcasing, the active camera renders char-only
        // (relayered to the isolation layer, like the insets) on the key's BgColor, with GlobalFog suppressed.
        private Camera _showcaseCam;
        private int _showcaseSavedCull;
        private CameraClearFlags _showcaseSavedClear;
        private Color _showcaseSavedBg;

        // FAITHFUL cull-mask path (live-switchable; OFF = the char-isolation showcase fallback). When ON, the
        // main camera's cullingMask is driven by the key's cullingLayer (the game's real mechanism) instead of
        // the showcase special-case. Verified by the in-engine layer audit: live objects load from the game ABs
        // already on the GAME's Unity layers — chars=13, Background3d=12, Background3D_NotReflect=25, Effect=11 —
        // so no reassignment is needed; GameCullingMask() reproduces the decoded layer map directly.
        public static bool UseFaithfulCullMask = false;

        // Verbatim port of the decoded GetCullingMask (LiveCameraCullingLayer_Helper, RVA 0x4A0F470 /
        // sub_184A0F470): maps a LiveCameraCullingLayer bitset to the GAME's Unity layer mask. Confirmed against
        // the live audit (layers 11/12/13/25 populated). sub_1845763A0(n) = the layer-n mask (1<<n).
        public static int GameCullingMask(int cullingLayer)
        {
            int a = cullingLayer;
            int v = 2 * (a & 1);                       // TransparentFX        -> Unity layer 1
            if ((a & 0x200) != 0) v |= 0x800;          // Effect               -> layer 11
            if ((a & 2) != 0) v |= 0x2000000;          // Background3d_NotReflect -> layer 25 (stage backdrop)
            if ((a & 4) != 0) v |= 0x1000;             // Background3d         -> layer 12
            if ((a & 8) != 0) v |= 0x2000;             // Character3d          -> layer 13 (chars)
            if ((a & 0x10) != 0) v |= 0x8000000;       // Character3d_0        -> layer 27
            if ((a & 0x20) != 0) v |= 0x10000000;      // Character3d_1        -> layer 28
            if ((a & 0x40) != 0) v |= 0x4000000;       // Character3d_NotReflect -> layer 26
            if ((a & 0x80) == 0) v |= (1 << 0);        // NotLayerDefault clear -> include Default (layer 0)
            // The LivePostFx layer (29) is NEVER part of a camera mask: those renderers are drawn
            // explicitly by LivePostFxRenderFeature after the post chain (see LiveEffectController).
            v &= ~(1 << 29);
            if ((a & 0x100) != 0) return v;            // NotLayer3d set        -> stop
            return v | (1 << 7);                       // else include layer 7
        }

        public int ResolveCullingMask(int flags)
        {
            if (NativeLayers == null) return GameCullingMask(flags);
            int mask = 0;
            // LiveCameraCullingLayer_Helper uses native GraphicSettings role ordinals;
            // numeric Unity layers come from the installed TagManager, not this project.
            if ((flags & 1) != 0) mask |= NativeLayers.GraphicMask(8);
            if ((flags & 2) != 0) mask |= NativeLayers.GraphicMask(13);
            if ((flags & 4) != 0) mask |= NativeLayers.GraphicMask(2);
            if ((flags & 8) != 0) mask |= NativeLayers.GraphicMask(1);
            if ((flags & 16) != 0) mask |= NativeLayers.GraphicMask(15);
            if ((flags & 32) != 0) mask |= NativeLayers.GraphicMask(16);
            if ((flags & 64) != 0) mask |= NativeLayers.GraphicMask(14);
            if ((flags & 512) != 0) mask |= NativeLayers.GraphicMask(3);
            if ((flags & 128) == 0) mask |= NativeLayers.GraphicMask(0);
            if ((flags & 256) == 0) mask |= NativeLayers.GraphicMask(7);
            return mask;
        }

        private void ApplyMainCameraShowcase(Camera cam, LiveTimelineKeyCameraPositionData key)
        {
            if (cam == null) return;
            // Showcase (char on a flat BgColor) = the key culls out the STAGE BACKDROP. NOT a magic number:
            // grounded in the decoded GetCullingMask (LiveCameraCullingLayer_Helper, RVA 0x4A0F470) — it maps
            //   Background3d_NotReflect (bit 2) -> Unity layer 25  (the big stage backdrop)
            //   Background3d            (bit 4) -> Unity layer 12
            // so the game hides the stage exactly when bit 2 is cleared. Verified by the authored data:
            // full-scene cull=639 has bit2 SET; every showcase key (632 purple, 637 pink) has it CLEAR — and
            // 637 still has bit4 SET, which is why the old bit-4 gate wrongly skipped the pink showcase. The
            // colour itself is read from the key (ResolveMultiCameraBgColor), so this is data-driven per section.
            // (The fully-faithful path = port GetCullingMask and drive camera.cullingMask directly, but that
            // needs UmaViewer's stage/char objects on the game's Unity layers — the pre-existing CGSS-layer TODO.)
            bool showcase = ((int)key.cullingLayer & (int)LiveCameraCullingLayer.Background3d_NotReflect) == 0;
            // GUARD: only showcase if a character is actually IN the camera's view. The showcase culls to
            // characters only, so if the camera isn't framing one (the char-relative camera positioning —
            // R2-C — still aims it at the wrong place), culling would render an EMPTY frame. Falling back to
            // the normal scene render avoids that regression, and this auto-enables once R2-C aims the camera
            // at the featured character.
            if (showcase && !AnyCharacterInView(cam)) showcase = false;
            if (showcase)
            {
                if (_showcaseCam != cam)
                {
                    if (_showcaseCam != null) RestoreMainShowcase();   // restore the previous showcased cam first
                    _showcaseCam = cam;
                    _showcaseSavedCull = cam.cullingMask;
                    _showcaseSavedClear = cam.clearFlags;
                    _showcaseSavedBg = cam.backgroundColor;
                    EnsureInsetIsolationHook();
                    CacheInsetCharaRenderers();
                }
                cam.clearFlags = CameraClearFlags.SolidColor;
                if (LiveCameraBackgroundColor.IsEnabled(key)) cam.backgroundColor = ResolveMultiCameraBgColor(key);
                cam.cullingMask = (1 << kInsetIsolationLayer);   // chars are relayered here during its render
                Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.ShowcaseCamera = cam; // GlobalFog skips it
            }
            else if (_showcaseCam == cam)
            {
                RestoreMainShowcase();
            }
        }
        private static bool AnyCharacterInView(Camera cam)
        {
            var dir = Director.instance;
            if (dir == null || dir.CharaContainerScript == null) return false;
            var planes = GeometryUtility.CalculateFrustumPlanes(cam);
            foreach (var c in dir.CharaContainerScript)
            {
                if (c == null) continue;
                foreach (var r in c.GetComponentsInChildren<Renderer>())
                    if (r != null && r.enabled && GeometryUtility.TestPlanesAABB(planes, r.bounds)) return true;
            }
            return false;
        }

        public void RestoreMainShowcase()
        {
            if (_showcaseCam != null)
            {
                _showcaseCam.cullingMask = _showcaseSavedCull;
                _showcaseCam.clearFlags = _showcaseSavedClear;
                _showcaseCam.backgroundColor = _showcaseSavedBg;
            }
            _showcaseCam = null;
            Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.ShowcaseCamera = null;
        }

        private static Vector3 GetCameraPosValue(LiveTimelineKeyCameraPositionData keyData, LiveTimelineControl timelineControl, FindTimelineConfig config)
        {
            return keyData.GetValue(timelineControl);
        }

        public bool CalculateCameraPos(out Vector3 pos, LiveTimelineWorkSheet sheet, float currentFrame)
        {
            FindTimelineConfig config = default(FindTimelineConfig);
            config.curKey = null;
            config.nextKey = null;
            config.keyType = FindTimelineConfig.KeyType.CurrentFrame;
            config.posKeys = sheet.cameraPosKeys;
            config.lookAtKeys = null;
            config.extraCameraIndex = 0;
            CacheCamera camera = GetCamera(sheet.targetCameraIndex);
            return CalculateCameraPos(out pos, sheet, currentFrame, camera, ref config, ref fnGetCameraPosValue);
        }

        public bool CalculateCameraPos(out Vector3 pos, LiveTimelineWorkSheet sheet, LiveTimelineKey curKey, LiveTimelineKey nextKey, float currentFrame)
        {
            FindTimelineConfig config = default(FindTimelineConfig);
            config.curKey = curKey;
            config.nextKey = nextKey;
            config.keyType = FindTimelineConfig.KeyType.KeyDirect;
            config.posKeys = sheet.cameraPosKeys;
            config.lookAtKeys = null;
            CacheCamera camera = GetCamera(sheet.targetCameraIndex);
            config.extraCameraIndex = 0;
            return CalculateCameraPos(out pos, sheet, currentFrame, camera, ref config, ref fnGetCameraPosValue);
        }

        public bool CalculateCameraPos(out Vector3 pos, LiveTimelineWorkSheet sheet, float currentFrame, CacheCamera targetCamera, ref FindTimelineConfig config, ref Func<LiveTimelineKeyCameraPositionData, LiveTimelineControl, FindTimelineConfig, Vector3> getFunc)
        {
            pos = Vector3.zero;
            LiveTimelineKey curKey = null;
            LiveTimelineKey nextKey = null;
            if (config.posKeys == null)
            {
                return false;
            }
            if (config.keyType == FindTimelineConfig.KeyType.CurrentFrame)
            {
                FindTimelineKey(out curKey, out nextKey, config.posKeys, currentFrame);
            }
            else
            {
                curKey = config.curKey;
                nextKey = config.nextKey;
            }
            if (curKey == null)
            {
                return false;
            }
            LiveTimelineKeyCameraPositionData liveTimelineKeyCameraPositionData = curKey as LiveTimelineKeyCameraPositionData;
            LiveTimelineKeyCameraPositionData liveTimelineKeyCameraPositionData2 = nextKey as LiveTimelineKeyCameraPositionData;
            if (liveTimelineKeyCameraPositionData2 != null && liveTimelineKeyCameraPositionData2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(liveTimelineKeyCameraPositionData, liveTimelineKeyCameraPositionData2, currentFrame);
                int bezierPointCount = liveTimelineKeyCameraPositionData2.GetBezierPointCount();
                if (bezierPointCount == 0)
                {
                    pos = LerpWithoutClamp(getFunc(liveTimelineKeyCameraPositionData, this, config), getFunc(liveTimelineKeyCameraPositionData2, this, config), t);
                }
                else
                {
                    BezierCalcWork.cameraPos.Set(getFunc(liveTimelineKeyCameraPositionData, this, config), getFunc(liveTimelineKeyCameraPositionData2, this, config), bezierPointCount);
                    BezierCalcWork.cameraPos.UpdatePoints(liveTimelineKeyCameraPositionData2, this);
                    BezierCalcWork.cameraPos.Calc(bezierPointCount, t, out pos);
                }
            }
            else
            {
                pos = getFunc(liveTimelineKeyCameraPositionData, this, config);
            }
            if (_isNowAlterUpdate && liveTimelineKeyCameraPositionData.attribute.hasFlag(LiveTimelineKeyAttribute.CameraDelayEnable) && (_oldFrame >= liveTimelineKeyCameraPositionData.frame || currentFrame < liveTimelineKeyCameraPositionData.frame || liveTimelineKeyCameraPositionData.attribute.hasFlag(LiveTimelineKeyAttribute.CameraDelayInherit)))
            {
                if (targetCamera == null)
                {
                    return false;
                }
                float t2 = liveTimelineKeyCameraPositionData.traceSpeed * _deltaTimeRatio;
                pos = Vector3.Slerp(targetCamera.cacheTransform.position, pos, t2);
            }
            return true;
        }

        private void AlterUpdate_CameraLookAt(LiveTimelineWorkSheet sheet, float currentFrame, ref Vector3 outLookAt)
        {
            if (!sheet.cameraLookAtKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && sheet.cameraLookAtKeys.EnablePlayModeTimeline(_playMode))
            {
                CacheCamera camera = GetCamera(sheet.targetCameraIndex);
                if (camera != null && CalculateCameraLookAt(out var lookAtPos, sheet, currentFrame))
                {
                    camera.cacheTransform.LookAt(lookAtPos, Vector3.up);
                    outLookAt = lookAtPos;
                    _cameraLayerHasLookAt = true;
                    FindTimelineKey(out var current, out _, sheet.cameraLookAtKeys, currentFrame);
                    if (current is LiveTimelineKeyCameraLookAtData key && key.lookAtType == LiveCameraLookAtType.Character)
                        _cameraLookAtLayerOffset = GetCameraLayerOffset(key.lookAtCharaPos);
                }
            }
        }

        private static Vector3 GetCameraLookAtValue(LiveTimelineKeyCameraLookAtData keyData, LiveTimelineControl timelineControl, Vector3 camPos, FindTimelineConfig config)
        {
            return keyData.GetValue(timelineControl, camPos);
        }

        public bool CalculateCameraLookAt(out Vector3 lookAtPos, LiveTimelineWorkSheet sheet, float currentFrame)
        {
            CacheCamera camera = GetCamera(sheet.targetCameraIndex);
            FindTimelineConfig config = default(FindTimelineConfig);
            config.curKey = null;
            config.nextKey = null;
            config.keyType = FindTimelineConfig.KeyType.CurrentFrame;
            config.posKeys = sheet.cameraPosKeys;
            config.lookAtKeys = sheet.cameraLookAtKeys;
            config.extraCameraIndex = 0;
            return CalculateCameraLookAt(out lookAtPos, sheet, currentFrame, camera, ref config, ref fnGetCameraLookAtValue, ref fnGetCameraPosValue);
        }

        private bool CalculateCameraLookAt(out Vector3 lookAtPos, LiveTimelineWorkSheet sheet, float currentFrame, CacheCamera targetCamera, ref FindTimelineConfig config, ref Func<LiveTimelineKeyCameraLookAtData, LiveTimelineControl, Vector3, FindTimelineConfig, Vector3> getLookAtValueFunc, ref Func<LiveTimelineKeyCameraPositionData, LiveTimelineControl, FindTimelineConfig, Vector3> getPosValueFunc)
        {
            lookAtPos = Vector3.zero;
            CacheCamera camera = GetCamera(sheet.targetCameraIndex);
            if (camera == null || config.lookAtKeys == null || config.posKeys == null)
            {
                return false;
            }
            LiveTimelineKey curKey = null;
            LiveTimelineKey nextKey = null;
            FindTimelineKey(out curKey, out nextKey, config.lookAtKeys, currentFrame);
            if (curKey == null)
            {
                return false;
            }
            Vector3 position = camera.cacheTransform.position;
            LiveTimelineKeyCameraLookAtData liveTimelineKeyCameraLookAtData = curKey as LiveTimelineKeyCameraLookAtData;
            LiveTimelineKeyCameraLookAtData liveTimelineKeyCameraLookAtData2 = nextKey as LiveTimelineKeyCameraLookAtData;
            if (liveTimelineKeyCameraLookAtData2 != null && liveTimelineKeyCameraLookAtData2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(liveTimelineKeyCameraLookAtData, liveTimelineKeyCameraLookAtData2, currentFrame);
                int bezierPointCount = liveTimelineKeyCameraLookAtData2.GetBezierPointCount();
                if (bezierPointCount == 0)
                {
                    lookAtPos = LerpWithoutClamp(getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config), getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, position, config), t);
                }
                else if (liveTimelineKeyCameraLookAtData2.necessaryToUseNewBezierCalcMethod)
                {
                    Vector3 zero = Vector3.zero;
                    BezierCalcWork.cameraLookAt.Set(getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config), getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, zero, config), bezierPointCount);
                    BezierCalcWork.cameraLookAt.UpdatePoints(liveTimelineKeyCameraLookAtData2, this, zero);
                    BezierCalcWork.cameraLookAt.Calc(bezierPointCount, t, out lookAtPos);
                }
                else
                {
                    Vector3 zero2 = Vector3.zero;
                    Vector3 end = getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, zero2, config);
                    Vector3 cp = liveTimelineKeyCameraLookAtData2.GetBezierPoint(0, this, zero2);
                    Vector3 cp2 = liveTimelineKeyCameraLookAtData2.GetBezierPoint(1, this, zero2);
                    Vector3 cp3 = liveTimelineKeyCameraLookAtData2.GetBezierPoint(2, this, zero2);
                    switch (liveTimelineKeyCameraLookAtData2.GetBezierPointCount())
                    {
                        default:
                            lookAtPos = LerpWithoutClamp(getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config), getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, position, config), t);
                            break;
                        case 1:
                            {
                                Vector3 start3 = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
                                BezierUtil.Calc(ref start3, ref end, ref cp, t, out lookAtPos);
                                break;
                            }
                        case 2:
                            {
                                Vector3 start2 = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
                                BezierUtil.Calc(ref start2, ref end, ref cp, ref cp2, t, out lookAtPos);
                                break;
                            }
                        case 3:
                            {
                                Vector3 start = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
                                BezierUtil.Calc(ref start, ref end, ref cp, ref cp2, ref cp3, t, out lookAtPos);
                                break;
                            }
                    }
                }
            }
            else
            {
                lookAtPos = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
            }
            if (_isNowAlterUpdate && liveTimelineKeyCameraLookAtData.attribute.hasFlag(LiveTimelineKeyAttribute.CameraDelayEnable) && (_oldFrame >= liveTimelineKeyCameraLookAtData.frame || currentFrame < liveTimelineKeyCameraLookAtData.frame || liveTimelineKeyCameraLookAtData.attribute.hasFlag(LiveTimelineKeyAttribute.CameraDelayInherit)))
            {
                Vector3 b = lookAtPos - camera.cacheTransform.position;
                float magnitude = b.magnitude;
                if (magnitude >= float.Epsilon)
                {
                    b /= magnitude;
                    float t2 = liveTimelineKeyCameraLookAtData.traceSpeed * _deltaTimeRatio;
                    lookAtPos = position + Vector3.Slerp(camera.cacheTransform.forward, b, t2) * magnitude;
                }
            }
            return true;
        }
        
        private void AlterUpdate_CameraFov(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.cameraFovKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !sheet.cameraFovKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            CacheCamera camera = GetCamera(sheet.targetCameraIndex);
            if (camera == null)
            {
                return;
            }
            LiveTimelineKey curKey = null;
            LiveTimelineKey nextKey = null;
            FindTimelineKey(out curKey, out nextKey, sheet.cameraFovKeys, currentFrame);
            if (curKey == null)
            {
                return;
            }
            LiveTimelineKeyCameraFovData liveTimelineKeyCameraFovData = curKey as LiveTimelineKeyCameraFovData;
            LiveTimelineKeyCameraFovData liveTimelineKeyCameraFovData2 = nextKey as LiveTimelineKeyCameraFovData;
            float num = 80f;
            if (liveTimelineKeyCameraFovData2 != null && liveTimelineKeyCameraFovData2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(liveTimelineKeyCameraFovData, liveTimelineKeyCameraFovData2, currentFrame);
                num = LerpWithoutClamp(liveTimelineKeyCameraFovData.fov, liveTimelineKeyCameraFovData2.fov, t);
            }
            else if (liveTimelineKeyCameraFovData.fovType == LiveCameraFovType.Direct)
            {
                num = liveTimelineKeyCameraFovData.fov;
            }
            if (_limitFovForWidth)
            {
                float num2 = (float)camera.camera.pixelWidth / (float)camera.camera.pixelHeight;
                if (num2 > _baseCameraAspectRatio)
                {
                    float num3 = num2 / _baseCameraAspectRatio;
                    num /= num3;
                }
            }
            camera.camera.fieldOfView = num;
        }

        private void AlterUpdate_CameraRoll(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.cameraRollKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !sheet.cameraRollKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            CacheCamera camera = GetCamera(sheet.targetCameraIndex);
            if (camera == null)
            {
                return;
            }
            LiveTimelineKey curKey = null;
            LiveTimelineKey nextKey = null;
            FindTimelineKey(out curKey, out nextKey, sheet.cameraRollKeys, currentFrame);
            if (curKey != null)
            {
                LiveTimelineKeyCameraRollData liveTimelineKeyCameraRollData = curKey as LiveTimelineKeyCameraRollData;
                LiveTimelineKeyCameraRollData liveTimelineKeyCameraRollData2 = nextKey as LiveTimelineKeyCameraRollData;
                float num = 80f;
                if (liveTimelineKeyCameraRollData2 != null && liveTimelineKeyCameraRollData2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(liveTimelineKeyCameraRollData, liveTimelineKeyCameraRollData2, currentFrame);
                    num = LerpWithoutClamp(liveTimelineKeyCameraRollData.degree, liveTimelineKeyCameraRollData2.degree, t);
                }
                else
                {
                    num = liveTimelineKeyCameraRollData.degree;
                }
                camera.cacheTransform.Rotate(0f, 0f, num);
            }
        }

        //public void SetMultiCamera(MultiCameraManager manager, MultiCamera[] multiCamera)
        public void SetMultiCamera(MultiCamera[] multiCamera)
        {
            _multiCamera = multiCamera;
            _insetCharaRenderers = null;   // new live → re-cache the inset character renderers for isolation
            int count = multiCamera?.Length ?? 0;
            _multiCameraLayerState = new LiveMultiCameraLayerState(count);
            _multiCameraPositionLayerOffsets = new Vector3[count];
            _multiCameraLookAtArray = new Vector3[count];
            _updateMainCameraMultiCameraIndex = -1;
            _updateMainCameraPosition = Vector3.zero;
            _updateMainCameraRotation = Quaternion.identity;
            _updateMainCameraFov = 0;
            if (multiCamera != null)
            {
                _multiCameraCache = new CacheCamera[count];
                _multiCameraRoll = new float[count];
                for (int i = 0; i < count; i++)
                    if (multiCamera[i] != null) _multiCameraCache[i] = new CacheCamera(multiCamera[i].GetCamera());
            }
            else
            {
                _multiCameraCache = null;
                _multiCameraRoll = null;
            }
        }

        private static Vector3 GetMultiCameraPositionValue(LiveTimelineKeyCameraPositionData keyData, LiveTimelineControl timelineControl, FindTimelineConfig config)
        {
            return (keyData as LiveTimelineKeyMultiCameraPositionData).GetValue(timelineControl);
        }

        // Native 0x49E7EE0 (Oct 0x4DD83D0) keeps the track index for key lookup,
        // but uses the position group's MultiCameraNo for destination-camera state.
        // Duplicate destinations are a viewer safety guard, not a cross-list pairing rule.
        private static int FindMultiCameraTimelineIndex<T>(IList<T> groups, int multiCameraNo,
            Func<T, int> getCameraNo, string channel) where T : class
        {
            int timelineIndex = -1;
            if (groups == null) return timelineIndex;
            for (int i = 0; i < groups.Count; i++)
            {
                if (groups[i] == null || getCameraNo(groups[i]) != multiCameraNo) continue;
                if (timelineIndex >= 0)
                {
                    Debug.LogError($"MultiCamera {channel} tracks {timelineIndex} and {i}: duplicate MultiCameraNo={multiCameraNo}; tracks skipped.");
                    return -1;
                }
                timelineIndex = i;
            }
            return timelineIndex;
        }

        private bool TryGetMultiCameraTarget(int multiCameraNo, string channel, int timelineIndex,
            out CacheCamera cacheCamera)
        {
            cacheCamera = null;
            int cacheCount = _multiCameraCache?.Length ?? 0;
            int sourceCount = _multiCamera?.Length ?? 0;
            int rollCount = _multiCameraRoll?.Length ?? 0;
            int compositeCount = Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.SourceCount;
            if (multiCameraNo < 0 || multiCameraNo >= cacheCount || multiCameraNo >= sourceCount
                || multiCameraNo >= rollCount || multiCameraNo >= compositeCount)
            {
                Debug.LogError($"MultiCamera {channel} track {timelineIndex}: MultiCameraNo={multiCameraNo} is out of range (cache={cacheCount}, sources={sourceCount}, rolls={rollCount}, composite={compositeCount}); track skipped.");
                return false;
            }
            cacheCamera = _multiCameraCache[multiCameraNo];
            if (cacheCamera?.camera == null || cacheCamera.cacheTransform == null || _multiCamera[multiCameraNo] == null)
            {
                Debug.LogError($"MultiCamera {channel} track {timelineIndex}: MultiCameraNo={multiCameraNo} has no source camera; track skipped.");
                cacheCamera = null;
                return false;
            }
            return true;
        }

        public bool CalculateMultiCameraPos(out Vector3 pos, LiveTimelineWorkSheet sheet, LiveTimelineKey curKey, LiveTimelineKey nextKey, float currentFrame, int timelineIndex)
        {
            pos = Vector3.zero;
            if (sheet == null || sheet.multiCameraPosKeys == null || timelineIndex < 0
                || timelineIndex >= sheet.multiCameraPosKeys.Count)
            {
                return false;
            }
            var group = sheet.multiCameraPosKeys[timelineIndex];
            if (group?.keys == null
                || (NativeComposite == null && FindMultiCameraTimelineIndex(sheet.multiCameraPosKeys, group.MultiCameraNo, g => g.MultiCameraNo, "position") < 0)
                || !TryGetMultiCameraTarget(group.MultiCameraNo, "position", timelineIndex, out var cacheCamera))
            {
                return false;
            }
            FindTimelineConfig config = default(FindTimelineConfig);
            config.curKey = curKey;
            config.nextKey = nextKey;
            config.keyType = FindTimelineConfig.KeyType.KeyDirect;
            config.posKeys = sheet.multiCameraPosKeys[timelineIndex].keys;
            config.lookAtKeys = null;
            config.extraCameraIndex = timelineIndex;
            // Native CalculateMultiCameraPos 0x49F84F0 selects cache by group ID, not timelineIndex.
            return CalculateCameraPos(out pos, sheet, currentFrame, cacheCamera, ref config, ref fnGetMultiCameraPositionValueFunc);
        }

        // Old Windows AlterUpdate_MultiCameraSwitcher, RVA 0x49E9BB0. The native frame
        // clocks and fade duration are floored; every key starts its own absolute ramp.
        public static bool ApplyMultiCameraSwitcher(LiveTimelineKeyMultiCameraPositionData key,
            int currentFrame, int oldFrame, ref bool active, out float fadeValue, out bool isFading)
        {
            int fadeFrames = Mathf.FloorToInt(key.fadeTime * 60f);
            int endFrame = key.frame + fadeFrames;
            bool enabled = key.enableMultiCamera && key.maskType != LiveTimelineKeyMultiCameraPositionData.MaskType.Single;
            if (currentFrame >= endFrame)
            {
                active = enabled;
                fadeValue = key.enableMultiCamera ? 1f : 0f;
                isFading = oldFrame < endFrame;
                return isFading;
            }

            isFading = true;
            float ratio = Mathf.Clamp01((float)(currentFrame - key.frame) / fadeFrames);
            fadeValue = enabled ? ratio : 1f - ratio;
            if (oldFrame < key.frame) active = true;
            return false;
        }

        private void AlterUpdate_MultiCameraPosition(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            int count = sheet.multiCameraPosKeys?.Count ?? 0;
            for (int timelineIndex = 0; timelineIndex < count; timelineIndex++)
            {
                var group = sheet.multiCameraPosKeys[timelineIndex];
                LiveTimelineKeyMultiCameraPositionDataList keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                int multiCameraNo = group.MultiCameraNo;
                if (!TryGetMultiCameraTarget(multiCameraNo, "position", timelineIndex, out var cacheCamera)) continue;
                if (Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.CurrentSession != null)
                    cacheCamera.camera.depth = timelineIndex + 1; // native0x4DD8600: GROUP ordinal, not source ID.
                else if (FindMultiCameraTimelineIndex(sheet.multiCameraPosKeys, multiCameraNo, g => g.MultiCameraNo, "position") < 0) continue;
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var liveTimelineKeyMultiCameraPositionData = curKey as LiveTimelineKeyMultiCameraPositionData;
                if (liveTimelineKeyMultiCameraPositionData == null) continue;
                Camera camera = cacheCamera.camera;
                var liveTimelineKeyMultiCameraPositionData2 = nextKey as LiveTimelineKeyMultiCameraPositionData;

                // Switching precedes pose evaluation, including enable=false keys. A failed pose
                // lookup must not leave the previous panel active while another panel is enabled.
                ref var state = ref Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.Insets[multiCameraNo];
                bool crossedFadeEnd = ApplyMultiCameraSwitcher(liveTimelineKeyMultiCameraPositionData,
                    Mathf.FloorToInt(currentFrame), Mathf.FloorToInt(_oldFrame), ref state.active,
                    out state.fadeValue, out bool isFading);
                if (!state.active)
                {
                    camera.enabled = false;
                    if (NativeComposite == null) camera.targetTexture = null;
                    camera.rect = new Rect(0f, 0f, 1f, 1f);
                }
                if (liveTimelineKeyMultiCameraPositionData.enableMultiCamera || crossedFadeEnd || isFading)
                {
                    if (!CalculateMultiCameraPos(out var pos, sheet, curKey, nextKey, currentFrame, timelineIndex)) continue;
                    float zAngle;
                    float fieldOfView;
                    Vector3 maskOffset;
                    float maskRoll;
                    float maskCentralAngle;
                    if (liveTimelineKeyMultiCameraPositionData2 != null && liveTimelineKeyMultiCameraPositionData2.interpolateType != 0)
                    {
                        float t = CalculateInterpolationValue(liveTimelineKeyMultiCameraPositionData, liveTimelineKeyMultiCameraPositionData2, currentFrame);
                        fieldOfView = LerpWithoutClamp(liveTimelineKeyMultiCameraPositionData.fov, liveTimelineKeyMultiCameraPositionData2.fov, t);
                        maskOffset = LerpWithoutClamp(liveTimelineKeyMultiCameraPositionData.maskOffset, liveTimelineKeyMultiCameraPositionData2.maskOffset, t);
                        maskRoll = LerpWithoutClamp(liveTimelineKeyMultiCameraPositionData.maskRoll, liveTimelineKeyMultiCameraPositionData2.maskRoll, t);
                        maskCentralAngle = LerpWithoutClamp(liveTimelineKeyMultiCameraPositionData.MaskCentralAngle, liveTimelineKeyMultiCameraPositionData2.MaskCentralAngle, t);
                        zAngle = LerpWithoutClamp(liveTimelineKeyMultiCameraPositionData.roll, liveTimelineKeyMultiCameraPositionData2.roll, t);
                    }
                    else
                    {
                        fieldOfView = liveTimelineKeyMultiCameraPositionData.fov;
                        maskOffset = liveTimelineKeyMultiCameraPositionData.maskOffset;
                        maskRoll = liveTimelineKeyMultiCameraPositionData.maskRoll;
                        maskCentralAngle = liveTimelineKeyMultiCameraPositionData.MaskCentralAngle;
                        zAngle = liveTimelineKeyMultiCameraPositionData.roll;
                    }

                    

                    camera.nearClipPlane = liveTimelineKeyMultiCameraPositionData.nearClip;
                    camera.farClipPlane = liveTimelineKeyMultiCameraPositionData.farClip;
                    camera.fieldOfView = fieldOfView;
                    // DECODED inset placement (sub_184A126E0 / sub_1849E7EE0). The game's inset camera world pos =
                    // GetValue(posKey) = posKey.position + GetPositionWithCharacters(base, parts=InitFaceHeight,
                    // charaPos) — a STABLE formation anchor that does NOT move with the live head. The look target
                    // is GetValue(lookKey), same stable anchor. So the camera holds a fixed vantage and the dancer
                    // moves WITHIN the frame (this is the "fixated on the head" fix: the live-head anchor dragged
                    // the camera with every head bob/turn). InsetMode switches A/B variants live (no recompile) to
                    // validate against the reference frames — Faithful is the decoded default.
                    Vector3 lookKeyPos = Vector3.zero;
                    LiveCharaPositionFlag lookFlag = liveTimelineKeyMultiCameraPositionData.charaRelativeBase;
                    bool nativePose = NativeLayers != null || NativeComposite != null;
                    if (!nativePose && InsetMode != InsetCamMode.Faithful)
                    {
                        // Diagnostic placements keep the native ordinal pairing too. The look-at
                        // carrier's MultiCameraNo is not a cross-list join key (Oct 0x4DE9137).
                        var lookAtKeys = sheet.multiCameraLookAtKeys != null && timelineIndex < sheet.multiCameraLookAtKeys.Count
                            ? sheet.multiCameraLookAtKeys[timelineIndex]?.keys : null;
                        if (lookAtKeys != null)
                        {
                            FindTimelineKey(out var laCur, out var _, lookAtKeys, currentFrame);
                            var laData = laCur as LiveTimelineKeyMultiCameraLookAtData;
                            if (laData != null) { lookKeyPos = laData.position; lookFlag = laData.lookAtCharaPos; }
                        }
                    }
                    Vector3 camPos;
                    if (nativePose || InsetMode == InsetCamMode.Faithful)
                    {
                        // pos = CalculateMultiCameraPos result above = interpolated GetValue(posKey), stable anchor.
                        camPos = pos;
                    }
                    else if (InsetMode == InsetCamMode.FaithfulRelative)
                    {
                        // Same STABLE InitFaceHeight anchor, but re-anchored via the authored relative offset
                        // (posKey.position - lookKey.position) — frame/stage-independent, robust if UmaViewer's
                        // formation coords differ from the game's elevated stage.
                        Vector3 anchor = GetPositionWithCharacters(lookFlag, LiveCameraCharaParts.InitFaceHeight, Vector3.zero);
                        camPos = anchor + (liveTimelineKeyMultiCameraPositionData.position - lookKeyPos);
                    }
                    else
                    {
                        // HeadAnchor / HeadForceFace (baseline): live-head anchor + authored relative offset. This
                        // is the head-TRACKING behavior the user flagged; kept only for A/B comparison.
                        Vector3 insetTarget = GetPositionWithCharacters(lookFlag, LiveCameraCharaParts.Face, Vector3.zero);
                        Vector3 insetCamOffset = liveTimelineKeyMultiCameraPositionData.position - lookKeyPos;
                        if (InsetMode == InsetCamMode.HeadForceFace)
                        {
                            Vector3 insetCharFwd = GetInsetCharForward(lookFlag);
                            if (insetCharFwd != Vector3.zero && Vector3.Dot(insetCamOffset.normalized, insetCharFwd) < InsetFrontDot)
                                insetCamOffset = Vector3.Reflect(insetCamOffset, insetCharFwd);
                        }
                        camPos = insetTarget + insetCamOffset;
                    }
                    cacheCamera.cacheTransform.position = camPos;
                    // October0x4DD8E5A: current key's flags supply height even for Direct positions.
                    if (_multiCameraLayerState.TryOffset(multiCameraNo,
                        GetHeightValueWithCharacters(liveTimelineKeyMultiCameraPositionData.charaRelativeBase), out var layerOffset))
                        _multiCameraPositionLayerOffsets[multiCameraNo] = layerOffset;
                    // 0x4DD8EFA: copy only on the switcher's completed-fade boundary. The native
                    // main-camera position is the raw evaluated pose, before camera-layer offsets.
                    if (crossedFadeEnd && liveTimelineKeyMultiCameraPositionData.updateMainCamera)
                    {
                        _updateMainCameraMultiCameraIndex = multiCameraNo;
                        _updateMainCameraPosition = pos;
                        _updateMainCameraFov = fieldOfView;
                    }
                    // R3: capture the authored camera roll; re-applied AFTER the look-at (LookAt would drop it).
                    _multiCameraRoll[multiCameraNo] = zAngle;
                    if (_multiCamera[multiCameraNo].maskIndex != (int)liveTimelineKeyMultiCameraPositionData.maskType)
                    {
                        //_multiCameraManager.AttachMask(multiCameraNo, (int)liveTimelineKeyMultiCameraPositionData.maskType);
                    }

                    if (_multiCamera[multiCameraNo].maskIndex >= 0)
                    {
                        _multiCamera[multiCameraNo].MaskOffset = maskOffset;
                        _multiCamera[multiCameraNo].MaskRoll= maskRoll;
                        //_multiCamera[multiCameraNo].maskScale = maskScale;
                    }

                    // CONSUMER WIRING (split-screen). The drivers above position/aim each MultiCamera; the
                    // faithful RT+blit mask composite below renders each inset to an HDR RT and composites it
                    // over the final live frame through the decoded rolled-wedge mask shader. The _Transform
                    // param is BINARY-EXACT (BuildMultiCameraTransform, from decoded AlterUpdate_MultiCameraPosition).
                    Vector4 mcTransform = BuildMultiCameraTransform(liveTimelineKeyMultiCameraPositionData, maskOffset, maskRoll, maskCentralAngle);
                    EnableMultiCameraComposite(camera, multiCameraNo, liveTimelineKeyMultiCameraPositionData, mcTransform);
                }
            }
        }

        // Faithful split-screen composite (replaces the old gated viewport-rect path). The insets are rolled
        // fan/half-plane MASK wedges, not rectangles — reproduced by rendering each inset to an HDR RT and
        // compositing through the decoded MultiCameraComposite mask shader. Now ENABLED.
        private bool _enableMultiCameraSplit = true;

        // A/B harness for the inset camera placement (live-switchable via execute_code, no recompile).
        //   Faithful        = camPos/lookAt = GetValue(posKey)/GetValue(lookKey) — STABLE InitFaceHeight anchor
        //                     (the decoded default; camera does NOT track the head).
        //   FaithfulRelative= same stable anchor, re-anchored by the authored relative offset
        //                     (posKey.position - lookKey.position) — robust if formation coords differ.
        //   HeadAnchor      = live-head anchor + authored offset (the old head-TRACKING behavior; baseline).
        //   HeadForceFace   = HeadAnchor + reflect onto the face side (non-1:1 escape hatch for back-of-head).
        public enum InsetCamMode { Faithful, FaithfulRelative, HeadAnchor, HeadForceFace }
        public static InsetCamMode InsetMode = InsetCamMode.Faithful;
        // Used only by HeadForceFace: InsetForwardSign (+1/-1) corrects which way Bones["Position"].forward
        // points; InsetFrontDot is the reflect threshold (reflect when Dot(offsetDir, charFwd) < this).
        public static float InsetForwardSign = 1f;
        public static float InsetFrontDot = 0f;

        // maskType -> divide-line base angle (deg). BINARY-EXACT from the decoded sub_1849FB5B0 switch
        // (float bit-patterns: Down 180, Left/Right ∓90, LeftUp/RightUp ∓45, LeftDown/RightDown ∓135;
        // Single/All/Up/Fan default 0).
        private static float MaskBaseAngle(LiveTimelineKeyMultiCameraPositionData.MaskType t)
        {
            switch (t)
            {
                case LiveTimelineKeyMultiCameraPositionData.MaskType.Down:      return 180f;
                case LiveTimelineKeyMultiCameraPositionData.MaskType.Left:      return -90f;
                case LiveTimelineKeyMultiCameraPositionData.MaskType.Right:     return  90f;
                case LiveTimelineKeyMultiCameraPositionData.MaskType.LeftUp:    return -45f;
                case LiveTimelineKeyMultiCameraPositionData.MaskType.RightUp:   return  45f;
                case LiveTimelineKeyMultiCameraPositionData.MaskType.LeftDown:  return -135f;
                case LiveTimelineKeyMultiCameraPositionData.MaskType.RightDown: return  135f;
                default:                                                        return  0f;   // Single/All/Up/Fan
            }
        }

        // The _transformParameter Vector4 fed to the composite shader — BINARY-EXACT from the decoded
        // AlterUpdate_MultiCameraPosition (RVA 0x49E7EE0): x,y = maskOffset (UV) ; z = (BaseAngle+maskRoll)/360
        // (divide-line centre, turns) ; w = Fan ? (90 - MaskCentralAngle*0.5)/360 : 0 (wedge half-angle, turns).
        private static Vector4 BuildMultiCameraTransform(LiveTimelineKeyMultiCameraPositionData key,
            Vector2 maskOffset, float maskRoll, float maskCentralAngle)
        {
            float z = (MaskBaseAngle(key.maskType) + maskRoll) / 360f;
            float w = (key.maskType == LiveTimelineKeyMultiCameraPositionData.MaskType.Fan)
                ? (90f - maskCentralAngle * 0.5f) / 360f
                : 0f;
            return new Vector4(maskOffset.x, maskOffset.y, z, w);
        }

        // R5 FACE-FRAMING: the horizontal world facing of the inset's target character(s), averaged over the
        // flagged formation slots (mirrors GetPositionWithCharacters' flag iteration). Casts the locator
        // interface to the concrete LiveTimelineCharaLocator to reach the rig bones. Bones["Position"] is the
        // root node used for the head/waist height math; its .forward is the body facing. Sign-corrected by the
        // live-tunable InsetForwardSign; projected to the XZ plane so vertical bobs don't twist the test.
        private Vector3 GetInsetCharForward(LiveCharaPositionFlag posFlags)
        {
            Vector3 sum = Vector3.zero; int n = 0;
            for (int i = 0; i < liveCharaPositionMax; i++)
            {
                if (LiveCharaSlots.Contains(posFlags, i)
                    && liveCharactorLocators[i] is LiveTimelineCharaLocator loc
                    && loc.Bones != null && loc.Bones.TryGetValue("Position", out var node) && node != null)
                {
                    Vector3 f = node.forward; f.y = 0f;
                    if (f.sqrMagnitude > 1e-6f) { sum += f.normalized; n++; }
                }
            }
            if (n == 0) return Vector3.zero;
            Vector3 fwd = sum / n; fwd.y = 0f;
            if (fwd.sqrMagnitude <= 1e-6f) return Vector3.zero;
            return fwd.normalized * InsetForwardSign;
        }

        private static Camera ResolveLiveOutputCamera()
        {
            var dir = Director.instance;
            if (dir == null || dir.MainCameraTransform == null) return null;
            return dir.MainCameraTransform.GetComponent<Camera>();
        }

        // Render inset `index` to a feature-owned HDR RT (lower depth than the main cam so it's ready at
        // composite time), then push its composite state to the MultiCameraComposite render feature.
        private void EnableMultiCameraComposite(Camera camera, int index,
            LiveTimelineKeyMultiCameraPositionData key, Vector4 transform)
        {
            if (camera == null || index < 0 || index >= Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.SourceCount) return;
            ref var state = ref Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.Insets[index];
            if (NativeComposite != null)
            {
                if (!state.active) { camera.enabled = false; return; }
                if (camera.targetTexture != NativeComposite.SourceTexture(index))
                    throw new InvalidOperationException("Native inset source target was replaced externally.");
                if (((int)key.attribute & 0x40000) != 0) camera.backgroundColor = ResolveMultiCameraBgColor(key);
                camera.cullingMask = ResolveCullingMask((int)key.cullingLayer);
                camera.enabled = true;
                state.transform = transform;
                state.lineType = (int)key.LineType;
                state.lineColor = key.LineColor;
                if (key.maskType != LiveTimelineKeyMultiCameraPositionData.MaskType.Single)
                    state.fullFrame = key.maskType == LiveTimelineKeyMultiCameraPositionData.MaskType.All;
                state.lineThickness = state.fullFrame ? -1f : key.lineThickness;
                state.lineAntialiasing = key.LineAntialiasing;
                return;
            }
            if (!_enableMultiCameraSplit) state.active = false;
            if (!state.active)
            {
                camera.enabled = false;
                camera.targetTexture = null;
                return;
            }

            var rt = Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.EnsureInsetRT(index, Screen.width, Screen.height);
            camera.targetTexture = rt;
            camera.rect = new Rect(0f, 0f, 1f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            // October0x4DD888D uses the key's native layer mask for every source camera.
            // All/full-frame fades can include the stage; character-only isolation is not universal.
            if (((int)key.attribute & 0x40000) != 0)
                camera.backgroundColor = ResolveMultiCameraBgColor(key);
            camera.cullingMask = GameCullingMask((int)key.cullingLayer);
            camera.allowHDR = true;
            camera.depth = -8 - index;   // below the main live cam (-2): insets render first, into their RTs
            var camData = camera.GetUniversalAdditionalCameraData();
            var sourcePost = camera.GetComponent<Gallop.RenderPipeline.LiveCameraBloomOwner>();
            if (camData != null) camData.renderPostProcessing = sourcePost == null || !sourcePost.TryGetSnapshot(out _);
            camera.enabled = true;

            // Preserve the switcher's active/opacity state, including an authored fade-out.
            state.transform = transform;
            state.lineType = (int)key.LineType;
            state.lineColor = key.LineColor;
            // October0x4DD88D4/0x4DD89B0: All clears IsScreenDivide; Single keeps
            // its previous state during capture fade. AfterRenderingCallback0x4D95CD9
            // sends NO_MASK_THICKNESS=-1 for a full-frame blend, not Up's half-plane.
            if (key.maskType != LiveTimelineKeyMultiCameraPositionData.MaskType.Single)
                state.fullFrame = key.maskType == LiveTimelineKeyMultiCameraPositionData.MaskType.All;
            state.lineThickness = state.fullFrame ? -1f : Mathf.Max(.001f, key.lineThickness);
            state.lineAntialiasing = key.LineAntialiasing;
        }

        // October0x4E04E70: current-key colour, selected live-settings cast palette and
        // authored fallback. No interpolation, exposure adjustment or renderer-derived cast.
        private Color ResolveMultiCameraBgColor(LiveTimelineKeyCameraPositionData key)
        {
            return LiveCameraBackgroundColor.Resolve(key, CameraBackgroundPaletteLookup);
        }

        // Inset CHARACTER ISOLATION (scene-agnostic, no hardcoded chara layer).
        // The game's insets show a character on a solid colour with NO stage. UmaViewer can't get that by
        // layer culling because it collapses characters AND some stage props (taiko / base / adjust) onto the
        // SAME layer. So instead: while an inset camera renders, move the character renderers onto an unused
        // isolation layer (MultiCameraMask) that the inset cams cull EXCLUSIVELY, then restore them before the
        // main camera renders. Driven by URP's begin/endCameraRendering events (also fire for manual
        // Camera.Render()). Renderer list cached per live (reset in SetMultiCamera; events torn down in
        // Director.ExitLive via TeardownInsetIsolation).
        private const int kInsetIsolationLayer = 28;   // StageLayers.MultiCameraMask — not used for normal rendering
        private bool _insetEventsHooked;
        private Renderer[] _insetCharaRenderers;
        private int[] _insetCharaOrigLayers;

        private void EnsureInsetIsolationHook()
        {
            if (_insetEventsHooked) return;
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginInsetCameraRender;
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering   += OnEndInsetCameraRender;
            _insetEventsHooked = true;
        }

        public void TeardownInsetIsolation()
        {
            RestoreMainShowcase();   // clear the showcase camera + static ShowcaseCamera (model viewer must be clean)
            if (_insetEventsHooked)
            {
                UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginInsetCameraRender;
                UnityEngine.Rendering.RenderPipelineManager.endCameraRendering   -= OnEndInsetCameraRender;
                _insetEventsHooked = false;
            }
            _insetCharaRenderers = null;
            _insetCharaOrigLayers = null;
        }

        private void CacheInsetCharaRenderers()
        {
            if (_insetCharaRenderers != null) return;
            var dir = Director.instance;
            if (dir == null || dir.CharaContainerScript == null) return;
            var list = new List<Renderer>();
            foreach (var c in dir.CharaContainerScript)
            {
                // BROAD set: every renderer UNDER a character — body + its HELD PROPS (e.g. the taiko,
                // parented at Chara_*/Mic_Attach) + attached effects. The game's inset shows the lead's held
                // taiko (it "can be seen from the angle"), so it belongs. The separate stage lanterns/crowd/
                // kantou are NOT under any character → correctly excluded. (An earlier M_*/Skinned filter was
                // an overcorrection that wrongly dropped the held instrument.)
                if (c != null) list.AddRange(c.GetComponentsInChildren<Renderer>(true));
            }
            if (list.Count == 0) return;   // characters not ready yet; retry next frame
            _insetCharaRenderers = list.ToArray();
            _insetCharaOrigLayers = new int[_insetCharaRenderers.Length];
            for (int i = 0; i < _insetCharaRenderers.Length; i++)
                _insetCharaOrigLayers[i] = _insetCharaRenderers[i] != null ? _insetCharaRenderers[i].gameObject.layer : 0;
        }

        private bool IsCachedInsetCamera(Camera cam)
        {
            // Native inset cameras now use their actual culling mask and keep authored
            // renderer layers. Only the separate legacy main-camera showcase borrows a layer.
            return cam != null && cam == _showcaseCam;
        }

        private void OnBeginInsetCameraRender(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam)
        {
            if (_insetCharaRenderers == null || !IsCachedInsetCamera(cam)) return;
            for (int i = 0; i < _insetCharaRenderers.Length; i++)
                if (_insetCharaRenderers[i] != null) _insetCharaRenderers[i].gameObject.layer = kInsetIsolationLayer;
        }

        private void OnEndInsetCameraRender(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam)
        {
            if (_insetCharaRenderers == null || !IsCachedInsetCamera(cam)) return;
            for (int i = 0; i < _insetCharaRenderers.Length; i++)
                if (_insetCharaRenderers[i] != null) _insetCharaRenderers[i].gameObject.layer = _insetCharaOrigLayers[i];
        }

        // Hide every multicam panel + restore a full-frame viewport. Called when split-screen is OFF so a
        // later enable doesn't inherit a stale rect, and the panels don't linger.
        private void DisableMultiCameraPanels()
        {
            if (_multiCameraCache != null)
            {
                for (int i = 0; i < _multiCameraCache.Length; i++)
                {
                    var cc = _multiCameraCache[i];
                    if (cc == null || cc.camera == null) continue;
                    cc.camera.enabled = false;
                    if (NativeComposite == null && cc.camera.targetTexture != null) cc.camera.targetTexture = null;
                    cc.camera.rect = new Rect(0f, 0f, 1f, 1f);
                }
            }
            // Stop the composite this frame (insets marked inactive, feature gated off). RTs kept for reuse.
            Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.Disable();
        }

        private static Vector3 GetMultiCameraLookAtValue(LiveTimelineKeyCameraLookAtData keyData, LiveTimelineControl timelineControl, Vector3 camPos, FindTimelineConfig config)
        {
            return (keyData as LiveTimelineKeyMultiCameraLookAtData).GetValue(timelineControl, camPos);
        }

        private bool TryGetMultiCameraLookAtCameras(LiveTimelineWorkSheet sheet, int timelineIndex,
            out int multiCameraNo, out CacheCamera destinationCamera, out CacheCamera evaluationCamera)
        {
            multiCameraNo = -1;
            destinationCamera = evaluationCamera = null;
            if (sheet?.multiCameraLookAtKeys == null || timelineIndex < 0
                || timelineIndex >= sheet.multiCameraLookAtKeys.Count || sheet.multiCameraLookAtKeys[timelineIndex]?.keys == null)
            {
                return false;
            }
            if (sheet.multiCameraPosKeys == null || timelineIndex >= sheet.multiCameraPosKeys.Count
                || sheet.multiCameraPosKeys[timelineIndex]?.keys == null)
            {
                // The native list access requires position[i]; do not recover by searching either list's IDs.
                Debug.LogError($"MultiCamera look-at track {timelineIndex}: position track at the same ordinal is missing or has no keys; track skipped.");
                return false;
            }
            // Oct GameAssembly_dump.dll 0x4DD7E89–0x4DD7EB1: position[i].MultiCameraNo -> n.
            // Keep the existing duplicate-destination safety guard, using POSITION IDs only.
            multiCameraNo = sheet.multiCameraPosKeys[timelineIndex].MultiCameraNo;
            if ((NativeComposite == null && FindMultiCameraTimelineIndex(sheet.multiCameraPosKeys, multiCameraNo, g => g.MultiCameraNo, "look-at") < 0)
                || !TryGetMultiCameraTarget(multiCameraNo, "look-at", timelineIndex, out destinationCamera))
            {
                return false;
            }
            // CalculateMultiCameraLookAt0x4DE91A5–0x4DE91ED passes cache[i], unlike position's cache[n].
            int cacheCount = _multiCameraCache?.Length ?? 0;
            if (timelineIndex >= cacheCount || _multiCameraCache[timelineIndex]?.cacheTransform == null)
            {
                Debug.LogError($"MultiCamera look-at track {timelineIndex}: ordinal evaluation cache is unavailable (cache={cacheCount}); track skipped.");
                return false;
            }
            evaluationCamera = _multiCameraCache[timelineIndex];
            return true;
        }

        public bool CalculateMultiCameraLookAt(out Vector3 pos, LiveTimelineWorkSheet sheet, LiveTimelineKey curKey, LiveTimelineKey nextKey, float currentFrame, int timelineIndex = 0)
        {
            pos = Vector3.zero;
            if (!TryGetMultiCameraLookAtCameras(sheet, timelineIndex, out _, out _, out var evaluationCamera)) return false;
            return CalculateMultiCameraLookAtForContext(out pos, sheet, curKey, nextKey, currentFrame, timelineIndex, evaluationCamera);
        }

        // Multicamera-only counterpart of CalculateCameraLookAt: native 0x49F5A90 uses its
        // supplied camera transform for value evaluation and delay. The shared viewer helper
        // ignores that argument and resolves the main camera; leave the main-camera path unchanged.
        private bool CalculateMultiCameraLookAtForContext(out Vector3 lookAtPos, LiveTimelineWorkSheet sheet,
            LiveTimelineKey curKey, LiveTimelineKey nextKey, float currentFrame, int timelineIndex, CacheCamera evaluationCamera)
        {
            lookAtPos = Vector3.zero;
            var config = new FindTimelineConfig
            {
                curKey = curKey,
                nextKey = nextKey,
                keyType = FindTimelineConfig.KeyType.KeyDirect,
                // Oct 0x4DE9137–0x4DE918A pairs both key lists at the SAME ordinal i.
                posKeys = sheet.multiCameraPosKeys[timelineIndex].keys,
                lookAtKeys = sheet.multiCameraLookAtKeys[timelineIndex].keys,
                extraCameraIndex = timelineIndex
            };
            var getLookAtValueFunc = fnGetMultiCameraLookAtValueFunc;
            CacheCamera camera = evaluationCamera;
            if (camera?.cacheTransform == null || config.lookAtKeys == null || config.posKeys == null)
            {
                return false;
            }
            if (curKey == null)
            {
                return false;
            }
            Vector3 position = camera.cacheTransform.position;
            LiveTimelineKeyCameraLookAtData liveTimelineKeyCameraLookAtData = curKey as LiveTimelineKeyCameraLookAtData;
            LiveTimelineKeyCameraLookAtData liveTimelineKeyCameraLookAtData2 = nextKey as LiveTimelineKeyCameraLookAtData;
            if (liveTimelineKeyCameraLookAtData2 != null && liveTimelineKeyCameraLookAtData2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(liveTimelineKeyCameraLookAtData, liveTimelineKeyCameraLookAtData2, currentFrame);
                int bezierPointCount = liveTimelineKeyCameraLookAtData2.GetBezierPointCount();
                if (bezierPointCount == 0)
                {
                    lookAtPos = LerpWithoutClamp(getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config), getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, position, config), t);
                }
                else if (liveTimelineKeyCameraLookAtData2.necessaryToUseNewBezierCalcMethod)
                {
                    Vector3 zero = Vector3.zero;
                    BezierCalcWork.cameraLookAt.Set(getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config), getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, zero, config), bezierPointCount);
                    BezierCalcWork.cameraLookAt.UpdatePoints(liveTimelineKeyCameraLookAtData2, this, zero);
                    BezierCalcWork.cameraLookAt.Calc(bezierPointCount, t, out lookAtPos);
                }
                else
                {
                    Vector3 zero2 = Vector3.zero;
                    Vector3 end = getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, zero2, config);
                    Vector3 cp = liveTimelineKeyCameraLookAtData2.GetBezierPoint(0, this, zero2);
                    Vector3 cp2 = liveTimelineKeyCameraLookAtData2.GetBezierPoint(1, this, zero2);
                    Vector3 cp3 = liveTimelineKeyCameraLookAtData2.GetBezierPoint(2, this, zero2);
                    switch (liveTimelineKeyCameraLookAtData2.GetBezierPointCount())
                    {
                        default:
                            lookAtPos = LerpWithoutClamp(getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config), getLookAtValueFunc(liveTimelineKeyCameraLookAtData2, this, position, config), t);
                            break;
                        case 1:
                            {
                                Vector3 start3 = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
                                BezierUtil.Calc(ref start3, ref end, ref cp, t, out lookAtPos);
                                break;
                            }
                        case 2:
                            {
                                Vector3 start2 = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
                                BezierUtil.Calc(ref start2, ref end, ref cp, ref cp2, t, out lookAtPos);
                                break;
                            }
                        case 3:
                            {
                                Vector3 start = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
                                BezierUtil.Calc(ref start, ref end, ref cp, ref cp2, ref cp3, t, out lookAtPos);
                                break;
                            }
                    }
                }
            }
            else
            {
                lookAtPos = getLookAtValueFunc(liveTimelineKeyCameraLookAtData, this, position, config);
            }
            if (_isNowAlterUpdate && liveTimelineKeyCameraLookAtData.attribute.hasFlag(LiveTimelineKeyAttribute.CameraDelayEnable) && (_oldFrame >= liveTimelineKeyCameraLookAtData.frame || currentFrame < liveTimelineKeyCameraLookAtData.frame || liveTimelineKeyCameraLookAtData.attribute.hasFlag(LiveTimelineKeyAttribute.CameraDelayInherit)))
            {
                Vector3 b = lookAtPos - camera.cacheTransform.position;
                float magnitude = b.magnitude;
                if (magnitude >= float.Epsilon)
                {
                    b /= magnitude;
                    float t2 = liveTimelineKeyCameraLookAtData.traceSpeed * _deltaTimeRatio;
                    lookAtPos = position + Vector3.Slerp(camera.cacheTransform.forward, b, t2) * magnitude;
                }
            }
            return true;
        }

        private void AlterUpdate_MultiCameraLookAt(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            int count = sheet.multiCameraLookAtKeys?.Count ?? 0;
            for (int timelineIndex = 0; timelineIndex < count; timelineIndex++)
            {
                var group = sheet.multiCameraLookAtKeys[timelineIndex];
                LiveTimelineKeyMultiCameraLookAtDataList keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null) continue;
                // Oct 0x4DD7EE2/0x4DD7EFC evaluates ordinal i, then 0x4DD7F22–0x4DD7F59
                // applies to position[i].MultiCameraNo. The look-at carrier's ID is not read.
                if (!TryGetMultiCameraLookAtCameras(sheet, timelineIndex, out int multiCameraNo,
                    out var destinationCamera, out var evaluationCamera)) continue;
                if (CalculateMultiCameraLookAtForContext(out var pos, sheet, curKey, nextKey, currentFrame, timelineIndex, evaluationCamera))
                {
                    Transform cacheTransform = destinationCamera.cacheTransform;
                    // Aim by the same InsetMode as the position. Faithful = pos (= GetValue(lookKey), the decoded
                    // stable InitFaceHeight anchor — matches the camPos anchor so the offset is the authored one).
                    var laKey = curKey as LiveTimelineKeyCameraLookAtData;
                    if (NativeLayers == null && NativeComposite == null
                        && laKey != null && laKey.lookAtType == LiveCameraLookAtType.Character)
                    {
                        if (InsetMode == InsetCamMode.FaithfulRelative)
                            pos = GetPositionWithCharacters(laKey.lookAtCharaPos, LiveCameraCharaParts.InitFaceHeight, Vector3.zero);
                        else if (InsetMode == InsetCamMode.HeadAnchor || InsetMode == InsetCamMode.HeadForceFace)
                            pos = GetPositionWithCharacters(laKey.lookAtCharaPos, LiveCameraCharaParts.Face, laKey.charaPos);
                        // Faithful: keep pos = GetValue(lookKey) (lookKey.position + stable InitFaceHeight anchor).
                    }
                    cacheTransform.LookAt(pos);
                    // October0x4DD80F0 gates both corrections on the look target's positive height.
                    // Current flags are used regardless of Direct/Character; apply in unrolled basis.
                    if (laKey != null && _multiCameraLayerState != null
                        && _multiCameraLayerState.TryOffset(multiCameraNo,
                            GetHeightValueWithCharacters(laKey.lookAtCharaPos), out var lookAtOffset))
                    {
                        LiveCameraLayerState.Apply(cacheTransform, ref pos,
                            _multiCameraPositionLayerOffsets[multiCameraNo], lookAtOffset);
                    }
                    // Native DOF0x4DD9741 consumes look-at GROUP ordinal, independent
                    // of position[group].MultiCameraNo (the destination camera above).
                    int lookAtIndex = NativeLayers != null || NativeComposite != null ? timelineIndex : multiCameraNo;
                    _multiCameraLookAtArray[lookAtIndex] = pos;
                    cacheTransform.Rotate(0f, 0f, _multiCameraRoll[multiCameraNo], Space.Self);
                    // CalculateCameraLookAt0x4DE6D2D returns interpolated physical-height rate.
                    if (laKey != null)
                        cacheTransform.localScale = Vector3.one * CalculateCameraLookAtHeightRate(laKey,
                            nextKey as LiveTimelineKeyCameraLookAtData, currentFrame);
                    if (_updateMainCameraMultiCameraIndex == multiCameraNo)
                        _updateMainCameraRotation = cacheTransform.rotation;
                }
            }
        }

        private void AlterUpdate_MultiCamera(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (_multiCameraCache == null) return;
            if (NativeLayers == null && NativeComposite == null && !_enableMultiCameraSplit)
            {
                DisableMultiCameraPanels();
                return;
            }

            _updateMainCameraMultiCameraIndex = -1;
            _multiCameraLayerState.Evaluate(sheet.multiCameraLayerKeys, Mathf.FloorToInt(currentFrame), _playMode);
            Array.Clear(_multiCameraPositionLayerOffsets, 0, _multiCameraPositionLayerOffsets.Length);
            AlterUpdate_MultiCameraPosition(sheet, currentFrame);
            AlterUpdate_MultiCameraLookAt(sheet, currentFrame);
            // October0x4DDAA80 copies the saved raw position/FOV and final look-at rotation
            // only on the requested fade boundary. A skipped look-at keeps the native saved rotation.
            if (_updateMainCameraMultiCameraIndex >= 0)
            {
                var main = GetCamera(sheet.targetCameraIndex);
                if (main?.camera != null && main.cacheTransform != null)
                {
                    main.cacheTransform.position = _updateMainCameraPosition;
                    main.cacheTransform.rotation = _updateMainCameraRotation;
                    main.camera.fieldOfView = _updateMainCameraFov;
                }
            }
            // Native RVA 0x49E7EE0 aggregates composite.activeSelf, not the authored enables
            // or the fade-end crossing flags. Skipped tracks retain their previous state.
            Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.RefreshActiveState(ResolveLiveOutputCamera());
        }

        public void AlterUpdate_NativeEyeCameras(LiveTimelineWorkSheet sheet, int frame)
        {
            if (sheet?.EyeCameraPosList == null) return;
            if (NativeEyeCameraStateProvider == null || OnUpdateNativeEyeCamera == null)
            {
                if (sheet.EyeCameraPosList.Any(group => LiveNativeEyeCameraEvaluator.Admitted(group?.keys, _playMode)))
                    throw new InvalidOperationException("Native eye camera owner/state provider is not installed.");
                return;
            }
            var sampled = new Dictionary<int, LiveNativeEyeReflectionState>();
            for (int groupIndex = 0; groupIndex < sheet.EyeCameraPosList.Count; groupIndex++)
            {
                var group = sheet.EyeCameraPosList[groupIndex];
                if (!LiveNativeEyeCameraEvaluator.Admitted(group?.keys, _playMode)) continue;
                var previous = NativeEyeCameraStateProvider(group.CharacterIndex);
                if (!previous.HasValue) continue; // Authored texture-size admission is owned by the camera session.
                FindTimelineKey(out var key, out var next, group.keys, frame);
                if (!(key is LiveTimelineKeyEyeCameraPositionData current)) continue;
                var value = LiveNativeEyeCameraEvaluator.Position(current, next as LiveTimelineKeyEyeCameraPositionData,
                    frame, currentLiveTime, Mathf.FloorToInt(_oldFrame), _deltaTimeRatio,
                    previous.Value.WorldPosition, previous.Value.WorldRotation, item => item.GetValue(this),
                    mask => ResolveCullingMask((int)mask));
                value.LocalScale = previous.Value.LocalScale;
                sampled[group.CharacterIndex] = value;
                OnUpdateNativeEyeCamera(group.CharacterIndex, value);
            }
            // Native pose groups pair by ordinal; position group's CharacterIndex owns
            // destination, not the look-at name or the group index.
            for (int groupIndex = 0; groupIndex < (sheet.EyeCameraLookAtList?.Count ?? 0); groupIndex++)
            {
                var group = sheet.EyeCameraLookAtList[groupIndex];
                if (!LiveNativeEyeCameraEvaluator.Admitted(group?.keys, _playMode)) continue;
                if (groupIndex >= sheet.EyeCameraPosList.Count || sheet.EyeCameraPosList[groupIndex] == null)
                    throw new InvalidOperationException("Native eye look-at lacks its same-ordinal position group.");
                int actor = sheet.EyeCameraPosList[groupIndex].CharacterIndex;
                LiveNativeEyeReflectionState? state = sampled.TryGetValue(actor, out var updated)
                    ? (LiveNativeEyeReflectionState?)updated : NativeEyeCameraStateProvider(actor);
                if (!state.HasValue) continue;
                FindTimelineKey(out var key, out var next, group.keys, frame);
                if (!(key is LiveTimelineKeyEyeCameraLookAtData current)) continue;
                var pose = LiveNativeEyeCameraEvaluator.LookAt(current, next as LiveTimelineKeyEyeCameraLookAtData,
                    frame, currentLiveTime, Mathf.FloorToInt(_oldFrame), _deltaTimeRatio,
                    state.Value.WorldPosition, state.Value.WorldRotation, state.Value.Roll,
                    (item, cameraPosition) => item.GetValue(this, cameraPosition), GetCameraLookAtHeightRate);
                var value = state.Value; value.WorldRotation = pose.Rotation;
                sampled[actor] = value;
                OnUpdateNativeEyeCamera(actor, value);
                OnUpdateNativeEyeCameraScale?.Invoke(actor, pose.Scale);
            }
        }

        private void AlterUpdate_FacialToon(LiveTimelineWorkSheet sheet, int currentFrame)
        {
            if (OnUpdateFacialToon == null || sheet.facialToonSet == null || data == null || data.characterSettings == null) return;
            var lists = sheet.facialToonSet.GetKeyListArray();
            for (int group = 0; group < lists.Length; group++)
            {
                var keys = lists[group];
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode)) continue;
                FindTimelineKey(out var key, out var next, keys, currentFrame);
                if (!(key is LiveTimelineKeyFacialToonData current)) continue;
                var following = next as LiveTimelineKeyFacialToonData;
                float t = following != null && following.interpolateType != LiveCameraInterpolateType.None
                    ? CalculateInterpolationValue(current, following, currentFrame) : 0f;
                var info = InterpolateFacialToon(current, following, t);
                info.CharacterPos = data.characterSettings.GetCharacterFlagFromMotionSequenceIndex(group);
                OnUpdateFacialToon.Invoke(ref info);
            }
        }

        public static FacialToonDataUpdateInfo InterpolateFacialToon(LiveTimelineKeyFacialToonData current,
            LiveTimelineKeyFacialToonData next, float t)
        {
            // AlterUpdate_FacialToon 0x49DB700 interpolates scalars/angles but holds the current light mode.
            if (next == null) { next = current; t = 0f; }
            return new FacialToonDataUpdateInfo
            {
                CheekPretenseThreshold = Mathf.LerpUnclamped(current.CheekPretenseThreshold, next.CheekPretenseThreshold, t),
                NosePretenseThreshold = Mathf.LerpUnclamped(current.NosePretenseThreshold, next.NosePretenseThreshold, t),
                CylinderBlend = Mathf.LerpUnclamped(current.CylinderBlend, next.CylinderBlend, t),
                HairNormalBlend = Mathf.LerpUnclamped(current.HairNormalBlend, next.HairNormalBlend, t),
                UseOriginalDirectionalLight = current.UseOriginalDirectionalLight,
                OriginalDirectionalLightDir = Vector3.LerpUnclamped(current.OriginalDirectionalLightDir, next.OriginalDirectionalLightDir, t),
                EyeToonStep = Mathf.LerpUnclamped(current.EyeToonStep, next.EyeToonStep, t),
                EyeToonFeather = Mathf.LerpUnclamped(current.EyeToonFeather, next.EyeToonFeather, t),
                EyeSaturation = Mathf.LerpUnclamped(current.EyeSaturation, next.EyeSaturation, t)
            };
        }

        private void AlterUpdate_GlobalLight(LiveTimelineWorkSheet sheet, float currentFrame) {
            GlobalLightUpdateInfo updateInfo = default;
            int count = sheet.globalLightDataLists.Count;
            for(int i = 0; i < count; i++)
            {
                LiveTimelineKeyGlobalLightDataList keys = sheet.globalLightDataLists[i].keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                else if (sheet.globalLightDataLists[i].name != "GlobalLight") 
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey != null)
                {
                    LiveTimelineKeyGlobalLightData lightData = curKey as LiveTimelineKeyGlobalLightData;
                    LiveTimelineKeyGlobalLightData lightData2 = nextKey as LiveTimelineKeyGlobalLightData;
                    Quaternion quaternion = Quaternion.identity;
                    if (lightData.cameraFollow)
                    {
                        quaternion = GetCamera(sheet.targetCameraIndex).cacheTransform.rotation;
                    }
                    updateInfo.flags = lightData.flags;
                    if (lightData2 != null && lightData2.interpolateType != 0)
                    {
                        float ratio = CalculateInterpolationValue(lightData, lightData2, currentFrame);
                        Quaternion a = Quaternion.Euler(lightData.lightDir);
                        Quaternion b = Quaternion.Euler(lightData2.lightDir);
                        updateInfo.lightRotation = Quaternion.Lerp(a, b, ratio) * quaternion;
                        updateInfo.globalRimShadowRate = LerpWithoutClamp(lightData.globalRimShadowRate, lightData2.globalRimShadowRate, ratio);
                        updateInfo.rimColor = Color.Lerp(lightData.rimColor, lightData2.rimColor, ratio);
                        updateInfo.rimStep = LerpWithoutClamp(lightData.rimStep, lightData2.rimStep, ratio);
                        updateInfo.rimFeather = LerpWithoutClamp(lightData.rimFeather, lightData2.rimFeather, ratio);
                        updateInfo.rimSpecRate = LerpWithoutClamp(lightData.rimSpecRate, lightData2.rimSpecRate, ratio);
                        updateInfo.flags = lightData2.flags;
                        updateInfo.RimHorizonOffset = LerpWithoutClamp(lightData.RimHorizonOffset, lightData2.RimHorizonOffset, ratio);
                        updateInfo.RimVerticalOffset = LerpWithoutClamp(lightData.RimVerticalOffset, lightData2.RimVerticalOffset, ratio);
                        updateInfo.RimHorizonOffset2 = LerpWithoutClamp(lightData.RimHorizonOffset2, lightData2.RimHorizonOffset2, ratio);
                        updateInfo.RimVerticalOffset2 = LerpWithoutClamp(lightData.RimVerticalOffset2, lightData2.RimVerticalOffset2, ratio);
                        updateInfo.rimColor2 = Color.Lerp(lightData.rimColor2, lightData2.rimColor2, ratio);
                        updateInfo.rimStep2 = LerpWithoutClamp(lightData.rimStep2, lightData2.rimStep2, ratio);
                        updateInfo.rimFeather2 = LerpWithoutClamp(lightData.rimFeather2, lightData2.rimFeather2, ratio);
                        updateInfo.rimSpecRate2 = LerpWithoutClamp(lightData.rimSpecRate2, lightData2.rimSpecRate2, ratio);
                        updateInfo.globalRimShadowRate2 = LerpWithoutClamp(lightData.globalRimShadowRate2, lightData2.globalRimShadowRate2, ratio);
                    }
                    else
                    {
                        updateInfo.lightRotation = Quaternion.Euler(lightData.lightDir) * quaternion;
                        updateInfo.globalRimShadowRate = lightData.globalRimShadowRate;
                        updateInfo.rimColor = lightData.rimColor;
                        updateInfo.rimStep = lightData.rimStep;
                        updateInfo.rimFeather = lightData.rimFeather;
                        updateInfo.rimSpecRate = lightData.rimSpecRate;
                        updateInfo.flags = lightData.flags;
                        updateInfo.RimHorizonOffset = lightData.RimHorizonOffset;
                        updateInfo.RimVerticalOffset = lightData.RimVerticalOffset;
                        updateInfo.RimHorizonOffset2 = lightData.RimHorizonOffset2;
                        updateInfo.RimVerticalOffset2 = lightData.RimVerticalOffset2;
                        updateInfo.rimColor2 = lightData.rimColor2;
                        updateInfo.rimStep2 = lightData.rimStep2;
                        updateInfo.rimFeather2 = lightData.rimFeather2;
                        updateInfo.rimSpecRate2 = lightData.rimSpecRate2;
                        updateInfo.globalRimShadowRate2 = lightData.globalRimShadowRate2;
                    }
                    OnUpdateGlobalLight.Invoke(ref updateInfo);
                }
            }
        }

        // Drives the blink-light rig (lanterns / kantou / wash / LED / lens-flares). Mirrors
        // AlterUpdate_GlobalLight: for each blink group, find the active key, build a
        // BlinkLightUpdateInfo (interpolating the colour/power arrays toward the next key),
        // and fire OnUpdateBlinkLight keyed by the group's name hash — StageController routes
        // it to the matching BlinkLightController. (LIGHTING_PORT_BODIES.md §A.)
        private void AlterUpdate_BlinkLight(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.blinkLightList == null || OnUpdateBlinkLight == null)
            {
                return;
            }
            int count = sheet.blinkLightList.Count;
            for (int i = 0; i < count; i++)
            {
                var group = sheet.blinkLightList[i];
                if (group == null || group.keys == null)
                {
                    continue;
                }
                LiveTimelineKeyBlinkLightDataList keys = group.keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null)
                {
                    continue;
                }
                var data = curKey as LiveTimelineKeyBlinkLightData;
                var data2 = nextKey as LiveTimelineKeyBlinkLightData;

                BlinkLightUpdateInfo info = default;
                info.keyIndex = i;
                // Key-relative time feeds the pulse envelope (LightContainer.Update). Seek/scrub
                // works because this is recomputed every frame from the active key.
                info.progressTime = Mathf.Max(0f, (currentFrame - curKey.frame) / 60f);
                info.LightBlendMode = data.LightBlendMode;
                info.pattern = data.pattern;
                info.colorType = data.colorType;
                info.powerMin = data.powerMin;
                info.powerMax = data.powerMax;
                info.loopCount = data.loopCount;
                info.waitTime = data.waitTime;
                info.turnOnTime = data.turnOnTime;
                info.turnOffTime = data.turnOffTime;
                info.keepTime = data.keepTime;
                info.intervalTime = data.intervalTime;
                info.isReverseHueArray = data.isReverseHueArray;

                if (data2 != null && data2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(data, data2, currentFrame);
                    info.color0Array = LerpColorArray(data.color0Array, data2.color0Array, t);
                    info.color1Array = LerpColorArray(data.color1Array, data2.color1Array, t);
                    info.powerArray = LerpFloatArray(data.powerArray, data2.powerArray, t);
                    info.powerMin = LerpWithoutClamp(data.powerMin, data2.powerMin, t);
                    info.powerMax = LerpWithoutClamp(data.powerMax, data2.powerMax, t);
                }
                else
                {
                    info.color0Array = data.color0Array;
                    info.color1Array = data.color1Array;
                    info.powerArray = data.powerArray;
                }

                int nameHash = Animator.StringToHash(group.name);
                OnUpdateBlinkLight.Invoke(ref info, nameHash);
            }
        }

        // Grouped UV-scroll light dispatcher (mirrors AlterUpdate_BlinkLight). Resolves the active key
        // per named group, builds a UVScrollLightUpdateInfo and fans it out by group-name hash;
        // StageController routes it to a UVScrollLightController. Song 1083 has 1 group (the truss neon).
        private void AlterUpdate_UVScrollLight(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.uvScrollLightList == null || OnUpdateUVScrollLight == null)
            {
                return;
            }
            int count = sheet.uvScrollLightList.Count;
            for (int i = 0; i < count; i++)
            {
                var group = sheet.uvScrollLightList[i];
                if (group == null || group.keys == null)
                {
                    continue;
                }
                LiveTimelineKeyUVScrollLightDataList keys = group.keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null)
                {
                    continue;
                }
                var data = curKey as LiveTimelineKeyUVScrollLightData;
                if (data == null)
                {
                    continue;
                }
                var data2 = nextKey as LiveTimelineKeyUVScrollLightData;

                UVScrollLightUpdateInfo info = default;
                info.progressTime = Mathf.Max(0f, (currentFrame - curKey.frame) / 60f);
                info.texture = data.texture;
                info.isEnabledTexture = data.IsEnabledTexture;

                if (data2 != null && data2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(data, data2, currentFrame);
                    info.color0 = Color.Lerp(data.mulColor0, data2.mulColor0, t);
                    info.color1 = Color.Lerp(data.mulColor1, data2.mulColor1, t);
                    info.colorPower = LerpWithoutClamp(data.colorPower, data2.colorPower, t);
                    info.scrollOffsetX = LerpWithoutClamp(data.scrollOffsetX, data2.scrollOffsetX, t);
                    info.scrollOffsetY = LerpWithoutClamp(data.scrollOffsetY, data2.scrollOffsetY, t);
                    info.scrollSpeedX = LerpWithoutClamp(data.scrollSpeedX, data2.scrollSpeedX, t);
                    info.scrollSpeedY = LerpWithoutClamp(data.scrollSpeedY, data2.scrollSpeedY, t);
                }
                else
                {
                    info.color0 = data.mulColor0;
                    info.color1 = data.mulColor1;
                    info.colorPower = data.colorPower;
                    info.scrollOffsetX = data.scrollOffsetX;
                    info.scrollOffsetY = data.scrollOffsetY;
                    info.scrollSpeedX = data.scrollSpeedX;
                    info.scrollSpeedY = data.scrollSpeedY;
                }

                int nameHash = LiveBgColor2Evaluator.NameHash(group.name);
                OnUpdateUVScrollLight.Invoke(ref info, nameHash);
            }
        }

        // 3D follow-spot dispatcher (grouped; one group per rig). Resolves the active key per group and
        // pushes a Spotlight3dUpdateInfo (placement + tilt + driven colour) tagged with the group index so
        // StageController drives the matching rig. 1083 has 3 groups (diagonal warm spotlights).
        private void AlterUpdate_Spotlight3d(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.spotlight3dList == null || OnUpdateSpotlight3d == null)
            {
                return;
            }
            int count = sheet.spotlight3dList.Count;
            for (int i = 0; i < count; i++)
            {
                var group = sheet.spotlight3dList[i];
                if (group == null || group.keys == null)
                {
                    continue;
                }
                var keys = group.keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var data = curKey as LiveTimelineKeySpotlight3dData;
                if (data == null)
                {
                    continue;
                }
                var data2 = nextKey as LiveTimelineKeySpotlight3dData;

                Spotlight3dUpdateInfo info = default;
                info.timelineIndex = i;
                info.isActive = data.isActive;
                info.IsEnabledBillboard = data.IsEnabledBillboard;
                info.localHeight = data.localHeight;
                info.color = data.color;
                info.colorPower = data.colorPower;
                info.position = data.position;
                info.rotation = data.rotation;
                info.scale = data.scale;
                if (data2 != null && data2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(data, data2, currentFrame);
                    info.color = Color.Lerp(data.color, data2.color, t);
                    info.colorPower = LerpWithoutClamp(data.colorPower, data2.colorPower, t);
                    info.localHeight = LerpWithoutClamp(data.localHeight, data2.localHeight, t);
                    info.position = Vector3.Lerp(data.position, data2.position, t);
                    info.rotation = Vector3.Lerp(data.rotation, data2.rotation, t);
                    info.scale = Vector3.Lerp(data.scale, data2.scale, t);
                }
                OnUpdateSpotlight3d.Invoke(ref info);
            }
        }

        // Global-fog dispatcher (grouped; mirrors AlterUpdate_GlobalLight). Resolves the active fog key and
        // pushes mode/colour/range to Director.ApplyGlobalFog (Unity RenderSettings.fog). 1083: 1 group, 74 keys.
        private void AlterUpdate_GlobalFog(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.globalFogDataLists == null || OnUpdateGlobalFog == null)
            {
                return;
            }
            int count = sheet.globalFogDataLists.Count;
            for (int i = 0; i < count; i++)
            {
                var group = sheet.globalFogDataLists[i];
                if (group == null || group.keys == null)
                {
                    continue;
                }
                var keys = group.keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var d = curKey as LiveTimelineKeyGlobalFogData;
                if (d == null)
                {
                    continue;
                }
                var d2 = nextKey as LiveTimelineKeyGlobalFogData;

                GlobalFogUpdateInfo info = default;
                info.enabled = true;
                info.fogMode = d.fogMode;
                info.color = d.color;
                info.start = d.start;
                info.end = d.end;
                info.expDensity = d.expDensity;
                info.isHeight = d.isHeight;
                info.height = d.height;
                info.heightDensity = d.heightDensity;
                info.isDistance = d.isDistance;
                info.startDistance = d.startDistance;
                if (d2 != null && d2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(d, d2, currentFrame);
                    info.color = Color.Lerp(d.color, d2.color, t);
                    info.start = LerpWithoutClamp(d.start, d2.start, t);
                    info.end = LerpWithoutClamp(d.end, d2.end, t);
                    info.expDensity = LerpWithoutClamp(d.expDensity, d2.expDensity, t);
                    info.height = LerpWithoutClamp(d.height, d2.height, t);
                    info.heightDensity = LerpWithoutClamp(d.heightDensity, d2.heightDensity, t);
                    info.startDistance = LerpWithoutClamp(d.startDistance, d2.startDistance, t);
                }
                OnUpdateGlobalFog.Invoke(ref info);
                return; // first enabled group wins
            }
        }

        // Screen-fade dispatcher (single list, mirrors AlterUpdate_PostFilm). Interpolates the overlay colour
        // and pushes it to the Director's full-screen fade image. Before the first key / when disabled the
        // overlay reads clear. 1083: 3 keys.
        private void AlterUpdate_Fade(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.fadeKeys == null || OnUpdateFade == null)
            {
                return;
            }
            FadeUpdateInfo info = default;
            info.fadeColor = Color.clear;
            if (!sheet.fadeKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && sheet.fadeKeys.EnablePlayModeTimeline(_playMode))
            {
                FindTimelineKey(out var curKey, out var nextKey, sheet.fadeKeys, currentFrame);
                var d = curKey as LiveTimelineKeyFadeData;
                if (d != null)
                {
                    info.fadeColor = d.fadeColor;
                    var d2 = nextKey as LiveTimelineKeyFadeData;
                    if (d2 != null && d2.interpolateType != 0)
                    {
                        float t = CalculateInterpolationValue(d, d2, currentFrame);
                        info.fadeColor = Color.Lerp(d.fadeColor, d2.fadeColor, t);
                    }
                }
            }
            OnUpdateFade.Invoke(ref info);
        }

        // Radial/zoom blur dispatcher (single list). Snaps the blur MODE + params from the current key and
        // lerps the numeric params toward the next key ONLY when it shares the same mode and carries an
        // interp type (the 1083 bursts are interp=None on/off steps; the Horizontal pair 7914->8083 lerps).
        // Drives the custom RadialBlurRenderFeature directly; a None / no key disables it. 1083: 14 keys.
        private void AlterUpdate_RadialBlur(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.radialBlurKeys == null)
            {
                return;
            }
            LiveTimelineKeyRadialBlurData d = null;
            if (!sheet.radialBlurKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && sheet.radialBlurKeys.EnablePlayModeTimeline(_playMode))
            {
                FindTimelineKey(out var curKey, out var nextKey, sheet.radialBlurKeys, currentFrame);
                d = curKey as LiveTimelineKeyRadialBlurData;
                if (d != null && d.moveBlurType != MoveBlurType.None)
                {
                    Vector2 offset = d.radialBlurOffset;
                    float startArea = d.radialBlurStartArea;
                    float endArea = d.radialBlurEndArea;
                    float power = d.radialBlurPower;
                    Vector2 ellipse = d.radialBlurEllipseDir;
                    var d2 = nextKey as LiveTimelineKeyRadialBlurData;
                    if (d2 != null && d2.interpolateType != 0 && d2.moveBlurType == d.moveBlurType)
                    {
                        float t = CalculateInterpolationValue(d, d2, currentFrame);
                        offset = Vector2.LerpUnclamped(offset, d2.radialBlurOffset, t);
                        startArea = Mathf.LerpUnclamped(startArea, d2.radialBlurStartArea, t);
                        endArea = Mathf.LerpUnclamped(endArea, d2.radialBlurEndArea, t);
                        power = Mathf.LerpUnclamped(power, d2.radialBlurPower, t);
                        ellipse = Vector2.LerpUnclamped(ellipse, d2.radialBlurEllipseDir, t);
                    }
                    Gallop.RenderPipeline.RadialBlurRenderFeature.SetParams(
                        (int)d.moveBlurType, offset, startArea, endArea, power,
                        d.radialBlurIteration, ellipse, d.radialBlurRollEulerAngles, d.radialBlurDownsample);
                    return;
                }
            }
            Gallop.RenderPipeline.RadialBlurRenderFeature.Disable();
        }

        // Tilt-shift / iris focus-blur dispatcher (single list). Snaps the mode from the current key and lerps
        // the numeric params toward the next key when it shares the mode and carries an interp type (1083: the
        // Iris focus-pull 3279->3357 has two Curve segments). Drives the custom TiltShiftRenderFeature; a None
        // / no key disables it. 1083: 8 keys.
        private void AlterUpdate_TiltShift(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.tiltShiftKeys == null)
            {
                return;
            }
            LiveTimelineKeyTiltShiftData d = null;
            if (!sheet.tiltShiftKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && sheet.tiltShiftKeys.EnablePlayModeTimeline(_playMode))
            {
                FindTimelineKey(out var curKey, out var nextKey, sheet.tiltShiftKeys, currentFrame);
                d = curKey as LiveTimelineKeyTiltShiftData;
                if (d != null && d.mode != TiltShiftMode.None)
                {
                    float blurArea = d.blurArea;
                    float maxBlur = d.maxBlurSize;
                    Vector2 offset = d.offset;
                    float roll = d.roll;
                    var d2 = nextKey as LiveTimelineKeyTiltShiftData;
                    if (d2 != null && d2.interpolateType != 0 && d2.mode == d.mode)
                    {
                        float t = CalculateInterpolationValue(d, d2, currentFrame);
                        blurArea = Mathf.LerpUnclamped(blurArea, d2.blurArea, t);
                        maxBlur = Mathf.LerpUnclamped(maxBlur, d2.maxBlurSize, t);
                        offset = Vector2.LerpUnclamped(offset, d2.offset, t);
                        roll = Mathf.LerpUnclamped(roll, d2.roll, t);
                    }
                    Gallop.RenderPipeline.TiltShiftRenderFeature.SetParams((int)d.mode, blurArea, maxBlur, offset, roll, d.downsample);
                    return;
                }
            }
            Gallop.RenderPipeline.TiltShiftRenderFeature.Disable();
        }

        // Hand-shake camera dispatcher. Applies a handheld wobble on top of the already-positioned active
        // camera (runs after CameraPos/LookAt/Roll). Offsets the camera along its right/up by Perlin noise
        // scaled by power × Rate, oscillating at `frequency`. 1083: 4 keys.
        private void AlterUpdate_HandShakeCamera(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.handShakeCameraKeys == null)
            {
                return;
            }
            if (sheet.handShakeCameraKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !sheet.handShakeCameraKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            FindTimelineKey(out var curKey, out var nextKey, sheet.handShakeCameraKeys, currentFrame);
            var d = curKey as LiveTimelineKeyHandShakeCameraData;
            if (d == null)
            {
                return;
            }
            float power = d.power, freq = d.frequency, rate = d.Rate;
            var d2 = nextKey as LiveTimelineKeyHandShakeCameraData;
            if (d2 != null && d2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(d, d2, currentFrame);
                power = LerpWithoutClamp(d.power, d2.power, t);
                freq = LerpWithoutClamp(d.frequency, d2.frequency, t);
                rate = LerpWithoutClamp(d.Rate, d2.Rate, t);
            }
            // Authentic (decoded HandShakeCamera apply, sub_18499FF50): the first op is `power * 0.0099999998`
            // — power carries a hard ×0.01 factor bounding a unit-magnitude wobble (NOT a world distance). The
            // eyeballed 0.03 was ~3× too hot; 0.01 = the decoded scale. 1083 keys it as a single ~1cm jolt at
            // frame 6644 (~110.7s), power 0→1→0 — a still frame elsewhere correctly shows no shake.
            const float HandShakeAmplitudeScale = 0.01f;
            float amp = power * (rate <= 0f ? 1f : rate) * HandShakeAmplitudeScale;
            if (Mathf.Abs(amp) < 0.00001f)
            {
                return;
            }
            var cache = GetCamera(sheet.targetCameraIndex);
            if (cache == null || cache.cacheTransform == null)
            {
                return;
            }
            float ph = currentLiveTime * freq;
            float sx = (Mathf.PerlinNoise(ph, 0.37f) - 0.5f) * 2f;
            float sy = (Mathf.PerlinNoise(0.71f, ph) - 0.5f) * 2f;
            var tr = cache.cacheTransform;
            tr.position += tr.right * (sx * amp) + tr.up * (sy * amp);
        }

        private void AlterUpdate_CharaFootLight(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            // October0x4DBEBC0: integer frame, scalar delivery, disabled/unselected actor reset.
            LiveCharaFootLight.Dispatch(sheet?.charaFootLightKeys, Mathf.FloorToInt(currentFrame),
                OnUpdateCharaFootLight);
        }

        private static Color[] LerpColorArray(Color[] a, Color[] b, float t)
        {
            if (a == null) return b;
            if (b == null) return a;
            int n = Mathf.Min(a.Length, b.Length);
            var outArr = new Color[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                outArr[i] = (i < n) ? Color.Lerp(a[i], b[i], t) : a[i];
            }
            return outArr;
        }

        private static float[] LerpFloatArray(float[] a, float[] b, float t)
        {
            if (a == null) return b;
            if (b == null) return a;
            int n = Mathf.Min(a.Length, b.Length);
            var outArr = new float[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                outArr[i] = (i < n) ? LerpWithoutClamp(a[i], b[i], t) : a[i];
            }
            return outArr;
        }

        // Drives the post-film screen grade (vignette / colour overlay). A single key list,
        // like the camera keys. (LIGHTING_PORT_BODIES.md §D.) Director maps the info onto the
        // live URP Volume.
        private void AlterUpdate_PostFilm(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (OnUpdatePostFilm == null) return;
            if (BuildPostFilmInfo(sheet.postFilmKeys, currentFrame, out var info)) OnUpdatePostFilm.Invoke(ref info);
        }

        // PostFilm grade LAYERS 2 & 3 (the game stacks three film passes). Same builder as layer 1; the Director
        // combines the three (colour multiplies stack; vignette/monochrome take the strongest). 1083: 92 / 78.
        private void AlterUpdate_PostFilm2(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (OnUpdatePostFilm2 == null) return;
            if (BuildPostFilmInfo(sheet.postFilm2Keys, currentFrame, out var info)) OnUpdatePostFilm2.Invoke(ref info);
        }

        private void AlterUpdate_PostFilm3(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (OnUpdatePostFilm3 == null) return;
            if (BuildPostFilmInfo(sheet.postFilm3Keys, currentFrame, out var info)) OnUpdatePostFilm3.Invoke(ref info);
        }

        // Builds a PostFilmUpdateInfo from a key list at the current frame (interpolating by the next key's
        // type). Returns false (and a default info) when the list is null/disabled/has no current key.
        private bool BuildPostFilmInfo(LiveTimelineKeyPostFilmDataList keys, float currentFrame, out PostFilmUpdateInfo info)
        {
            info = default;
            if (keys == null) return false;
            if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
            {
                return false;
            }
            // Native AlterUpdate_PostFilm/SetupPostFilmUpdateDataInfo (0x49EC840/0x4A01DB0)
            // receives integer show frames, unlike the camera/DOF interpolation paths.
            currentFrame = Mathf.Floor(currentFrame);
            FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
            if (curKey == null)
            {
                return false;
            }
            var data = curKey as LiveTimelineKeyPostFilmData;
            var data2 = nextKey as LiveTimelineKeyPostFilmData;

            info.filmMode = data.filmMode;
            info.colorType = data.colorType;
            info.inverseVignette = data.IsInverseVignette;
            info.layerMode = data.layerMode;
            if (data2 != null && data2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(data, data2, currentFrame);
                info.filmPower = LerpWithoutClamp(data.filmPower, data2.filmPower, t);
                info.color0 = Color.Lerp(data.color0, data2.color0, t);
                info.color1 = Color.Lerp(data.color1, data2.color1, t);
                info.color2 = Color.Lerp(data.color2, data2.color2, t);
                info.color3 = Color.Lerp(data.color3, data2.color3, t);
                info.filmOptionParam = Vector4.Lerp(data.filmOptionParam, data2.filmOptionParam, t);
                info.filmOffsetParam = Vector2.Lerp(data.filmOffsetParam, data2.filmOffsetParam, t);
                info.depthPower = LerpWithoutClamp(data.depthPower, data2.depthPower, t);
                info.DepthClip = LerpWithoutClamp(data.DepthClip, data2.DepthClip, t);
                info.RollAngle = LerpWithoutClamp(data.RollAngle, data2.RollAngle, t);
                info.FilmScale = Vector2.Lerp(data.FilmScale, data2.FilmScale, t);
            }
            else
            {
                info.filmPower = data.filmPower;
                info.color0 = data.color0;
                info.color1 = data.color1;
                info.color2 = data.color2;
                info.color3 = data.color3;
                info.filmOptionParam = data.filmOptionParam;
                info.filmOffsetParam = data.filmOffsetParam;
                info.depthPower = data.depthPower;
                info.DepthClip = data.DepthClip;
                info.RollAngle = data.RollAngle;
                info.FilmScale = data.FilmScale;
            }
            return true;
        }

        // OFF until the reconstruction bloom matches the game at the authentic hot values
        // (threshold ~0.85 / intensity 10 / blur 3-4). While false, the static decoded config drives
        // the bloom (StreamingAssets/live_bloom_config.json — the contained image#6 look).
        private bool _enableAnimatedBloom = true;

        // Drives the custom bloom (LiveBloomRenderFeature) from the decoded
        // postEffectBloomDiffusionKeys track so the bloom ANIMATES with the song (1083 keys it 23x).
        // Same idiom as AlterUpdate_PostFilm. When the track is empty/disabled this no-ops, so the
        // static StreamingAssets/live_bloom_config.json values (set by EnableFromConfig) persist.
        private void AlterUpdate_MultiCameraPostEffectBloomDiffusion(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            // Native initialized-multicamera gate0x4DD92A0, not panel visibility.
            if (_multiCameraCache == null || _multiCameraCache.Length == 0 || sheet == null) return;
            LiveMultiCameraBloomEvaluator.Dispatch(sheet.postEffectBloomDiffusionMultiCameraKeys,
                Mathf.FloorToInt(currentFrame), _playMode, OnUpdatePostBloomDiffusionMultiCamera);
        }

        private void AlterUpdate_PostEffectBloomDiffusion(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            var keys = sheet.postEffectBloomDiffusionKeys;
            if (keys == null)
            {
                return;
            }
            if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
            var d = curKey as LiveTimelineKeyPostEffectBloomDiffusionData;
            if (d == null)
            {
                return;
            }
            var d2 = nextKey as LiveTimelineKeyPostEffectBloomDiffusionData;
            float threshold = d.threshold, intensity = d.intensity, blurSize = d.BloomBlurSize;
            // DIFFUSION layer (was DROPPED before — the cause of the missing soft atmospheric glow).
            float diffThr = d.diffusionThreshold, diffBlur = d.diffusionBlurSize;
            float diffBright = d.diffusionBright, diffSat = d.diffusionSaturation, diffContrast = d.diffusionContrast;
            float dofWeight = d.bloomDofWeight;
            if (d2 != null && d2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(d, d2, currentFrame);
                threshold = LerpWithoutClamp(d.threshold, d2.threshold, t);
                intensity = LerpWithoutClamp(d.intensity, d2.intensity, t);
                blurSize = LerpWithoutClamp(d.BloomBlurSize, d2.BloomBlurSize, t);
                diffThr = LerpWithoutClamp(d.diffusionThreshold, d2.diffusionThreshold, t);
                diffBlur = LerpWithoutClamp(d.diffusionBlurSize, d2.diffusionBlurSize, t);
                diffBright = LerpWithoutClamp(d.diffusionBright, d2.diffusionBright, t);
                diffSat = LerpWithoutClamp(d.diffusionSaturation, d2.diffusionSaturation, t);
                diffContrast = LerpWithoutClamp(d.diffusionContrast, d2.diffusionContrast, t);
            }
            // Per-key enable mask (decoded ATTR_ENABLE_BLOOM=0x20000 / ATTR_ENABLE_DIFFUSION=0x10000).
            // The game's DecideDrawType gates which sub-effect runs; the port suppresses the disabled
            // layer by clamping its threshold to 1.0 (nothing passes) and intensity/blurSize to 0.
            bool bloomOn = d.IsEnabledBloom;
            bool diffOn = d.IsEnabledDiffusion;
            // NaN/BLACK TRAP (fixed 2026-10-08): the diffusion COLOUR OP runs on the final composite
            // regardless of which layers are on — it is not scoped to the diffusion layer. Passing
            // diffBright=0 when the layer is off therefore zeroed EVERY pixel:
            //   cb = c*0 = 0 -> luma = 0 -> c = luma + S*(cb-luma) = 0 -> 0.5 + K*(0-0.5) = 0.
            // Observed: t=55.0 rendered mean 3.0 (black) with the authored key saying dB=1.000; the
            // game instead selects a different draw path (DecideDrawType) that skips the op entirely.
            // Identity values (1) are the correct suppression here; the layer itself is zeroed in
            // LiveBloomRenderFeature.Execute (ZeroLayer).
            Gallop.RenderPipeline.LiveBloomRenderFeature.SetParams(
                bloomOn ? threshold : 1f,
                bloomOn ? intensity : 0f,
                bloomOn ? blurSize : 0f,
                d.BloomBlendMode,
                diffOn ? diffThr : 1f,
                diffOn ? diffBlur : 0f,
                diffOn ? diffBright : 1f,         // identity when off — NOT 0 (see trap note above)
                diffOn ? diffSat : 1f,
                diffOn ? diffContrast : 1f,
                dofWeight,
                bloomOn, diffOn);
        }

        // Depth-of-field dispatcher (mirrors AlterUpdate_PostFilm). Resolves the active DOF key, builds a
        // PostEffectDOFUpdateInfo (enable + focal/blur, interpolated) and hands it to Director.ApplyDOF.
        private void AlterUpdate_PostEffectDOF(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.postEffectDOFKeys == null || OnUpdatePostEffectDOF == null)
            {
                return;
            }
            if (sheet.postEffectDOFKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !sheet.postEffectDOFKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            FindTimelineKey(out var curKey, out var nextKey, sheet.postEffectDOFKeys, currentFrame);
            var d = curKey as LiveTimelineKeyPostEffectDOFData;
            if (d == null)
            {
                return;
            }
            var d2 = nextKey as LiveTimelineKeyPostEffectDOFData;

            PostEffectDOFUpdateInfo info = default;
            info.enabled = d.IsEnabledDOF;
            info.useFocalPoint = d.IsUseFocalPoint;
            info.charactor = d.charactor;
            info.focalPoint = d.dofFocalPoint;
            info.focalSize = d.forcalSize;
            info.foregroundSize = d.dofForegroundSize;
            info.blurSpread = d.blurSpread;
            info.smoothness = d.dofSmoothness;
            if (d2 != null && d2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(d, d2, currentFrame);
                info.focalPoint = LerpWithoutClamp(d.dofFocalPoint, d2.dofFocalPoint, t);
                info.focalSize = LerpWithoutClamp(d.forcalSize, d2.forcalSize, t);
                info.foregroundSize = LerpWithoutClamp(d.dofForegroundSize, d2.dofForegroundSize, t);
                info.blurSpread = LerpWithoutClamp(d.blurSpread, d2.blurSpread, t);
                info.smoothness = LerpWithoutClamp(d.dofSmoothness, d2.dofSmoothness, t);
            }
            OnUpdatePostEffectDOF.Invoke(ref info);
        }

        // Timeline EFFECT instances are created by the live owner, not by late name lookup.
        private LiveEffectController _effectController;
        public LiveNativeEffectSession NativeEffects => _effectController?.NativeSession;
        public void BindNativeEffects(LiveNativeEffectSession session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            if (!ReferenceEquals(session.Plan.WorksheetIdentity, CurrentWorksheet))
                throw new InvalidOperationException("Native EFFECT belongs to another selected worksheet.");
            if (_effectController == null) _effectController = new LiveEffectController();
            _effectController.BindNative(session);
        }
        public void BeginNativeEffectFrame(in LiveNativeEffectClock clock)
        {
            if (NativeEffects == null) throw new InvalidOperationException("Native EFFECT startup is incomplete.");
            _effectController.BeginNativeFrame(in clock);
        }
        public void EndNativeEffectFrame()
        {
            if (NativeEffects != null && NativeEffects.IsFrameOpen) _effectController.EndNativeFrame();
        }
        private void AlterUpdate_Effect(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (NativeLayers != null)
            {
                int nativeFrame = Mathf.FloorToInt(currentFrame);
                var session = NativeEffects ?? throw new InvalidOperationException("Native EFFECT session is not bound.");
                if (!ReferenceEquals(session.Plan.WorksheetIdentity, sheet))
                    throw new InvalidOperationException("Native EFFECT worksheet changed without rebuilding its owner.");
                foreach (var entry in session.Plan.Entries)
                {
                    if (!entry.Selected) continue;
                    FindTimelineKey(out var current, out var next, entry.Group.keys, nativeFrame);
                    var key = current as LiveTimelineKeyEffectData;
                    var following = next as LiveTimelineKeyEffectData;
                    float factor = key != null && following != null && following.interpolateType != 0
                        ? CalculateInterpolationValue(key, following, nativeFrame) : 0f;
                    _effectController.DriveNative(entry.Ordinal, entry.Group, key, following, nativeFrame, factor);
                }
                return;
            }
            if (sheet.effectList == null)
            {
                return;
            }
            if (_effectController == null)
            {
                _effectController = new LiveEffectController();
            }
            for (int i = 0; i < sheet.effectList.Count; i++)
            {
                var group = sheet.effectList[i];
                if (group == null)
                {
                    continue;
                }
                var keys = group.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var cd = curKey as LiveTimelineKeyEffectData;
                var nd = nextKey as LiveTimelineKeyEffectData;
                // Authentic: the curKey->nextKey segment interpolates by the NEXT key's interpolateType
                // (decoded factor fn sub_1849F7980 reads a2=nextKey's +0x18; UmaViewer's
                // CalculateInterpolationValue switches on nextKey.interpolateType; every other channel gates on
                // ...Data2.interpolateType != 0). The 1083 emoji ENTRY play keys are interp=None while their
                // destination keys are Curve -- gating on cd (left) gave a constant 0 factor => snap => the
                // emoji was HELD at the entry key for the whole window ("stuck"). Gate on nd so the float plays.
                float effT = (cd != null && nd != null && nd.interpolateType != 0)
                    ? CalculateInterpolationValue(cd, nd, currentFrame) : 0f;
                _effectController.Drive(i, group.name, cd, nd, currentFrame, effT);
            }
        }

        private void AlterUpdate_NativeEffectScale(LiveTimelineWorkSheet sheet, int frame)
        {
            var session = NativeEffects ?? throw new InvalidOperationException("Native EFFECT scale has no session.");
            if (!ReferenceEquals(session.Plan.WorksheetIdentity, sheet))
                throw new InvalidOperationException("Native EFFECT scale belongs to another worksheet.");
            foreach (var entry in session.Plan.Entries)
            {
                if (!entry.Selected) continue;
                FindTimelineKey(out var current, out _, entry.Group.keys, frame);
                _effectController.ApplyNativeScale(entry.Ordinal, entry.Group, current as LiveTimelineKeyEffectData);
            }
        }

        private void AlterUpdate_BgColor2(LiveTimelineWorkSheet sheet, int currentFrame)
        {
            // October 0x4DC3280: list gates, integer frame lookup, two separate colors/power.
            // Native timeline order is Blink.UpdateInfo -> BgColor2 -> Stage Blink.Update
            // (0x4DE5803/0x4DE5B58/0x4D1F53B); keep the last published blink sample.
            OnBgColor2FrameStarted?.Invoke();
            try
            {
                if (sheet == null || !sheet.enableAtRuntime || sheet.bgColor2List == null || OnUpdateBgColor2 == null) return;
                foreach (var group in sheet.bgColor2List)
                {
                    if (group == null) continue;
                    if (LiveBgColor2Evaluator.TryEvaluate(group.name, group.keys, currentFrame, _playMode,
                        out var info, BgColor2BlinkColorLookup)) OnUpdateBgColor2(ref info);
                }
            }
            finally { OnBgColor2FrameEnded?.Invoke(); }
        }

        private void AlterUpdate_BgColor1(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet?.bgColor1List == null) return;
            foreach (var group in sheet.bgColor1List)
            {
                var keys = group?.keys;
                if (keys == null || group.name == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                    || !keys.EnablePlayModeTimeline(_playMode)) continue;
                if (NativeLayers != null)
                {
                    // Native Stage/Director consumers route the complete authored info.
                    // Do not discard unrecognized stage labels or collapse BgBL to Color.
                    int nativeFrame = Mathf.FloorToInt(currentFrame);
                    FindTimelineKey(out var nativeCurrent, out var nativeNext, keys, nativeFrame);
                    if (nativeCurrent is LiveTimelineKeyBgColor1Data nativeKey)
                    {
                        var nativeInfo = LiveBgColor1Evaluator.Evaluate(group, nativeKey,
                            nativeNext as LiveTimelineKeyBgColor1Data, nativeFrame, BgColor2BlinkColorLookup);
                        OnUpdateBgColor1?.Invoke(ref nativeInfo);
                    }
                    continue;
                }
                int hash = LiveBgColor2Evaluator.NameHash(group.name);
                bool isAmbientBg = group.name == "BgBL";
                bool isCharBg = LiveCharacterColor.TryGetFlags(hash, 0, out _);
                bool isStageObjBg = !isAmbientBg && !isCharBg && StageObjectMap != null && StageObjectMap.ContainsKey(group.name);
                if (!isAmbientBg && !isCharBg && !isStageObjBg) continue;
                // Native0x4DC29E0 uses integer frame lookup and separate per-character endpoints.
                int frame = Mathf.FloorToInt(currentFrame);
                FindTimelineKey(out var curKey, out var nextKey, keys, frame);
                if (!(curKey is LiveTimelineKeyBgColor1Data current)) continue;
                var info = LiveBgColor1Evaluator.Evaluate(group, current, nextKey as LiveTimelineKeyBgColor1Data,
                    frame, BgColor2BlinkColorLookup);
                if (isAmbientBg) OnUpdateBgColorAmbient?.Invoke(info.color * info.colorPower);
                else if (isCharBg) OnUpdateBgColor1?.Invoke(ref info);
                else SetStageObjectMulColor(group.name, info.color);
            }
        }

        private static readonly int _idMulColor0Bg = Shader.PropertyToID("_MulColor0");
        // Drive a named stage object's _MulColor0 from its bgColor1List colour track (the animated gag-backdrop
        // tint: transition_box/star/horseshoes). The instanced material is the one StageController tinted at load
        // (DefaultNoAmbient = _MainTex x _MulColor0 x vColor); we just re-colour it each frame. The static
        // StageController tint stays as the pre-first-key fallback.
        private void SetStageObjectMulColor(string name, Color color)
        {
            if (StageObjectMap == null || !StageObjectMap.TryGetValue(name, out var go) || go == null) return;
            var rend = go.GetComponent<Renderer>();
            if (rend == null) rend = go.GetComponentInChildren<Renderer>();
            if (rend == null) return;
            var mat = rend.material;
            if (mat != null && mat.HasProperty(_idMulColor0Bg)) mat.SetColor(_idMulColor0Bg, color);
        }

        private void AlterUpdate_TransformControl(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            int count = sheet.transformList.Count;
            for (int i = 0; i < count; i++)
            {
                var keys = sheet.transformList[i].keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null)
                {
                    continue;
                }
                TransformUpdateInfo updateInfo = default;
                updateInfo.data = sheet.transformList[i];
                LiveTimelineKeyTransformData transformData = curKey as LiveTimelineKeyTransformData;
                LiveTimelineKeyTransformData transformData2 = nextKey as LiveTimelineKeyTransformData;
                if (transformData2 != null && transformData2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(transformData, transformData2, currentFrame);
                    updateInfo.updateData.position = Vector3.Lerp(transformData.position, transformData2.position, t);
                    updateInfo.updateData.rotation = Quaternion.Lerp(Quaternion.Euler(transformData.rotate), Quaternion.Euler(transformData2.rotate), t);
                    updateInfo.updateData.scale = Vector3.Lerp(transformData.scale, transformData2.scale, t);
                }
                else
                {
                    updateInfo.updateData.position = transformData.position;
                    updateInfo.updateData.rotation = Quaternion.Euler(transformData.rotate);
                    updateInfo.updateData.scale = transformData.scale;
                }
                OnUpdateTransform.Invoke(ref updateInfo);
            }
        }

        private void AlterUpdate_ObjectControl(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            int count = sheet.objectList.Count;
            for (int i = 0; i < count; i++)
            {
                var keys = sheet.objectList[i].keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                else if (_nativeFormation == null && !StageObjectMap.ContainsKey(sheet.objectList[i].name))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null)
                {
                    continue;
                }
                ObjectUpdateInfo updateInfo = default;
                LiveTimelineKeyObjectData objectData = curKey as LiveTimelineKeyObjectData;
                LiveTimelineKeyObjectData objectData2 = nextKey as LiveTimelineKeyObjectData;
                if (objectData2 != null && objectData2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(objectData, objectData2, currentFrame);
                    updateInfo.updateData.position = Vector3.Lerp(objectData.position, objectData2.position, t);
                    updateInfo.updateData.rotation = Quaternion.Lerp(Quaternion.Euler(objectData.rotate), Quaternion.Euler(objectData2.rotate), t);
                    updateInfo.updateData.scale = Vector3.Lerp(objectData.scale, objectData2.scale, t);
                }
                else
                {
                    updateInfo.updateData.position = objectData.position;
                    updateInfo.updateData.rotation = Quaternion.Euler(objectData.rotate);
                    updateInfo.updateData.scale = objectData.scale;
                }
                updateInfo.data = sheet.objectList[i];
                updateInfo.renderEnable = objectData.renderEnable;
                updateInfo.AttachTarget = objectData.AttachTarget;
                updateInfo.CharacterPosition = objectData.CharacterPosition;
                updateInfo.MultiCameraIndex = objectData.MultiCameraIndex;
                updateInfo.OffsetType = objectData.OffsetValueType;
                updateInfo.LayerType = objectData.LayerTypeValue;
                updateInfo.IsLayerTypeRecursively = objectData.IsLayerTypeRecursively;
                OnUpdateObject.Invoke(ref updateInfo);
            }
        }

        // October GameAssembly_dump.dll RVA 0x4DC1640: hold the current key's speed,
        // selector, wrap, offset and UseAnimationTime. Only AnimationTime interpolates,
        // using the NEXT key's interpolation (CalculateInterpolationValue, RVA 0x4DE86C0).
        // StageController's existing target routing is not changed or validated here.
        private void AlterUpdate_AnimationControl(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.animationList == null || OnUpdateAnimation == null) return;
            int count = sheet.animationList.Count;
            for (int i = 0; i < count; i++)
            {
                var group = sheet.animationList[i];
                var keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var cur = curKey as LiveTimelineKeyAnimationData;
                if (cur == null) continue;
                var next = nextKey as LiveTimelineKeyAnimationData;

                AnimationUpdateInfo info = default;
                info.data = group;
                info.animationId = cur.animationID;
                info.wrapMode = cur.wrapMode;
                info.speed = cur.speed;
                info.offsetTime = cur.offsetTime;
                info.AnimationTime = cur.AnimationTime;
                info.UseAnimationTime = cur.UseAnimationTime;
                info.progressTime = (currentFrame - cur.frame) / kTargetFpsF;
                if (next != null && next.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(cur, next, currentFrame);
                    info.AnimationTime = Mathf.LerpUnclamped(cur.AnimationTime, next.AnimationTime, t);
                }
                OnUpdateAnimation.Invoke(ref info);
            }
        }

        private void AlterUpdate_Billboard(LiveTimelineWorkSheet sheet, int frame)
        {
            if (sheet.billboardList == null || OnUpdateBillboard == null) return;
            foreach (var group in sheet.billboardList)
                if (group != null && LiveBillboardEvaluator.TryEvaluate(group.name, group.keys, frame, _playMode, out var info))
                    OnUpdateBillboard(ref info);
        }

        // October PropsControl0x4DDDFF0: authored variation/list gates and the
        // native elapsed clip clock, including AnimationHeadFrame and timescale keys.
        private void AlterUpdate_Props(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.propsList == null || OnUpdateProps == null) return;
            foreach (var group in sheet.propsList)
            {
                var keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                    || !keys.EnablePlayModeTimeline(_playMode) || !group.IsEnableVariation(IsVariationEnabled)) continue;
                FindTimelineKey(out var current, out var next, keys, currentFrame);
                if (!(current is LiveTimelineKeyPropsData key)) continue;
                var following = next as LiveTimelineKeyPropsData;
                float ratio = following != null && following.interpolateType != LiveCameraInterpolateType.None
                    ? CalculateInterpolationValue(key, following, currentFrame) : 0f;
                var info = LivePropsEvaluator.Evaluate(group.name, key, following, ratio,
                    Mathf.FloorToInt(currentFrame), currentLiveTime, sheet.timescaleKeys, AllowPropsShadow);
                OnUpdateProps.Invoke(ref info);
            }
        }

        // Negative props IDs are native all-prop selectors, not a reason to skip attachment.
        private void AlterUpdate_PropsAttach(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.propsAttachList == null || OnUpdatePropsAttach == null) return;
            foreach (var group in sheet.propsAttachList)
            {
                var keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                    || !keys.EnablePlayModeTimeline(_playMode) || !group.IsEnableVariation(IsVariationEnabled)) continue;
                FindTimelineKey(out var current, out var next, keys, currentFrame);
                if (!(current is LiveTimelineKeyPropsAttachData key)) continue;
                var following = next as LiveTimelineKeyPropsAttachData;
                float ratio = following != null && following.interpolateType != LiveCameraInterpolateType.None
                    ? CalculateInterpolationValue(key, following, currentFrame) : 0f;
                var info = LivePropsEvaluator.EvaluateAttach(group.name, key, following, ratio);
                OnUpdatePropsAttach.Invoke(ref info);
            }
        }

        public void AlterUpdate_ParentConstraint(LiveTimelineWorkSheet sheet, int currentFrame, float currentTime)
        {
            if (sheet == null || !sheet.enableAtRuntime || sheet.ParentConstraintDataList == null) return;
            var director = Director.instance;
            if (director == null) throw new InvalidOperationException("Native parent constraints require the live owner.");
            if (_nativeParentConstraints == null)
                _nativeParentConstraints = new LiveParentConstraintSession(director.propsManager,
                    actor => actor >= 0 && actor < director.NativeActors.Count && director.NativeActors[actor] != null
                        ? director.NativeActors[actor].ActiveModelIndex : (int?)null,
                    hash => director._stageController != null
                        ? director._stageController.GetNativeStageTransforms(hash)
                        : throw new InvalidOperationException("Native stage-constraint registry is not installed."),
                    MissingMiniTarget);
            foreach (var group in sheet.ParentConstraintDataList)
                if (LiveParentConstraintEvaluator.TryEvaluate(group, currentFrame, currentTime, _playMode, out var sample))
                    _nativeParentConstraints.Dispatch(sample);
        }

        // ponytail: until Live has mini actors, use the native missing-target path. A mini
        // constraint must never bind the full-size actor at the same index or abort its pose.
        private Transform MissingMiniTarget(int index)
        {
            if (!_reportedMissingMiniTarget)
            {
                _reportedMissingMiniTarget = true;
                Debug.LogWarning($"[Live] MiniChara overlay {index} is not available; its constraints will be skipped.");
            }
            return null;
        }

        private void AlterUpdate_PropsLate(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.propsList == null || OnUpdatePropsLate == null) return;
            var camera = GetCamera(sheet.targetCameraIndex);
            Quaternion rotation = camera?.cacheTransform != null ? camera.cacheTransform.rotation : Quaternion.identity;
            foreach (var group in sheet.propsList)
            {
                var keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                    || !keys.EnablePlayModeTimeline(_playMode) || !group.IsEnableVariation(IsVariationEnabled)) continue;
                FindTimelineKey(out var current, out var next, keys, currentFrame);
                if (!(current is LiveTimelineKeyPropsData key)) continue;
                var following = next as LiveTimelineKeyPropsData;
                float ratio = following != null && following.interpolateType != LiveCameraInterpolateType.None
                    ? CalculateInterpolationValue(key, following, currentFrame) : 0f;
                var info = LivePropsEvaluator.EvaluateLate(group.name, key, following, ratio, rotation);
                OnUpdatePropsLate.Invoke(ref info);
            }
        }

        private static float LerpWithoutClamp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        private static Vector2 LerpWithoutClamp(Vector2 a, Vector2 b, float t)
        {
            return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        private static Vector3 LerpWithoutClamp(Vector3 a, Vector3 b, float t)
        {
            return new Vector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        private static Vector4 LerpWithoutClamp(Vector4 a, Vector4 b, float t)
        {
            return new Vector4(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t, a.w + (b.w - a.w) * t);
        }

        private static Color LerpWithoutClamp(Color a, Color b, float t)
        {
            return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
        }

    }


}

