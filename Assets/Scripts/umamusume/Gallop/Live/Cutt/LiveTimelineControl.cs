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

        private LiveTimelineMotionSequence[] _motionSequenceArray;

        public LiveTimelineKeyCharaMotionSeqDataList[] _keyArray;

        public event Action<LiveTimelineKeyIndex, float> OnUpdateLipSync;

        public event Action<FacialDataUpdateInfo, float, int> OnUpdateFacial;

        public event Action<int> OnUpdateCameraSwitcher;

        public event GlobalLightUpdateInfoDelegate OnUpdateGlobalLight;
        public event FacialToonUpdateInfoDelegate OnUpdateFacialToon;

        public event BgColor1UpdateInfoDelegate OnUpdateBgColor1;

        // The BgColor1 "ambient" group (1083: "BgBL") — the background/STAGE environment colour, animated every
        // frame (festival = colourful lum ~0.6-0.9, dark gag = navy lum 0.13). The decoded StageController.
        // UpdateBgColor1 (RVA 0x49C4860) routes the targetId==BgColorTargetAmbient key colour to the stage's
        // ambient renderers (+ the mob + a global). Ported as this event -> StageController.SetStageAmbientColor
        // so the whole stage darkens/tints with the song (was SKIPPED -> stage stayed full-bright -> dark-gag wash).
        public event Action<Color> OnUpdateBgColorAmbient;

        public event BgColor2UpdateInfoDelegate OnUpdateBgColor2;

        public event TransformUpdateInfoDelegate OnUpdateTransform;

        public event ObjectUpdateInfoDelegate OnUpdateObject;

        public event AnimationUpdateInfoDelegate OnUpdateAnimation;

        public event PropsUpdateInfoDelegate OnUpdateProps;

        public event PropsAttachUpdateInfoDelegate OnUpdatePropsAttach;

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

        public event Spotlight3dUpdateInfoDelegate OnUpdateSpotlight3d;

        public event GlobalFogUpdateInfoDelegate OnUpdateGlobalFog;

        public event FadeUpdateInfoDelegate OnUpdateFade;

        private static Func<LiveTimelineKeyCameraPositionData, LiveTimelineControl, FindTimelineConfig, Vector3> fnGetCameraPosValue = GetCameraPosValue;

        private static Func<LiveTimelineKeyCameraLookAtData, LiveTimelineControl, Vector3, FindTimelineConfig, Vector3> fnGetCameraLookAtValue = GetCameraLookAtValue;

        private Vector3 _cameraLayerOffset = Vector3.zero;

        private CacheCamera[] _cameraArray = new CacheCamera[3];

        private LiveTimelineCamera[] _cameraScriptArray = new LiveTimelineCamera[3];

        private Dictionary<string, Transform> _cameraPositionLocatorDict;

        private Dictionary<string, Transform> _cameraLookAtLocatorDict;

        private CacheCamera[] _multiCameraCache;

        // R3: per-inset camera roll (the authored pos-key `roll`), captured in AlterUpdate_MultiCameraPosition
        // and re-applied AFTER the look-at (LookAt rewrites the rotation and would otherwise drop the roll).
        private float[] _multiCameraRoll;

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

        public event CameraPosUpdateInfoDelegate OnUpdateCameraPos;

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
                    _liveCharaPositionMax = Enum.GetValues(typeof(LiveCharaPosition)).Length;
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

        public void InitializeTimeLineData()
        {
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
            var listCount = data.worksheetList[0].charaMotSeqList.Count;

            _keyArray = new LiveTimelineKeyCharaMotionSeqDataList[listCount];

            for (int i = 0; i < listCount; i++)
            {
                _keyArray[i] = data.worksheetList[0].charaMotSeqList[i].keys;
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

        public void AlterUpdate(float liveTime)
        {
            _isNowAlterUpdate = true;
            _oldLiveTime = currentLiveTime;
            currentLiveTime = liveTime;
            _currentFrame = currentLiveTime * 60f;
            _oldFrame = _oldLiveTime * 60f;
            _deltaTime = currentLiveTime - _oldLiveTime;
            _deltaTimeRatio = _deltaTime / 0.0166666675f;
            AlterUpdate_CharaMotionSequence(liveTime);
            AlterUpdate_FacialData(liveTime);
            AlterUpdate_LipSync(liveTime);
            AlterUpdate_LipSync2(liveTime);
            _isNowAlterUpdate = false;
        }

        public void AlterLateUpdate()
        {
            LiveTimelineWorkSheet workSheet = data.worksheetList[0];
            _isNowAlterUpdate = true;
            Vector3 outLookAt = Vector3.zero;
            AlterLateUpdate_FormationOffset(currentLiveTime);
            AlterUpdate_CameraSwitcher(workSheet, _currentFrame);
            AlterUpdate_CameraPos(workSheet, _currentFrame);
            AlterUpdate_CameraLookAt(workSheet, _currentFrame, ref outLookAt);
            AlterUpdate_CameraFov(workSheet, _currentFrame);
            AlterUpdate_CameraRoll(workSheet, _currentFrame);
            AlterUpdate_HandShakeCamera(workSheet, _currentFrame);
            AlterUpdate_MultiCamera(workSheet, _currentFrame);
            AlterUpdate_GlobalLight(workSheet, _currentFrame);
            AlterUpdate_FacialToon(workSheet, Mathf.FloorToInt(_currentFrame));
            AlterUpdate_GlobalFog(workSheet, _currentFrame);
            AlterUpdate_Fade(workSheet, _currentFrame);
            AlterUpdate_RadialBlur(workSheet, _currentFrame);
            AlterUpdate_BlinkLight(workSheet, _currentFrame);
            AlterUpdate_CrowdControl(workSheet, _currentFrame);
            AlterUpdate_UVScrollLight(workSheet, _currentFrame);
            AlterUpdate_Spotlight3d(workSheet, _currentFrame);
            AlterUpdate_CharaFootLight(workSheet, _currentFrame);
            AlterUpdate_BgColor1(workSheet, _currentFrame);
            AlterUpdate_TransformControl(workSheet, _currentFrame);
            AlterUpdate_ObjectControl(workSheet, _currentFrame);
            AlterUpdate_AnimationControl(workSheet, _currentFrame);
            AlterUpdate_Props(workSheet, _currentFrame);
            AlterUpdate_PropsAttach(workSheet, _currentFrame);
            AlterUpdate_PostFilm(workSheet, _currentFrame);
            AlterUpdate_PostFilm2(workSheet, _currentFrame);
            AlterUpdate_PostFilm3(workSheet, _currentFrame);
            // Animated bloom (postEffectBloomDiffusionKeys) — ENABLED. Drives the bloom from 1083's
            // authentic decoded track (23 keys: threshold 0.79-0.85 / intensity 10 / blur 3-4). The old
            // "our reconstruction over-blooms / full-frame wash" concern was STALE: it predated the grade
            // neutralization (Director: Exposure/ToneCurve/ColorCorrection off, ColorAdjustments 0/0/white).
            // Verified in-engine 2026-06-05 — at the WORST authored key (0.79/10/4) across close-up + wide
            // stage shots the frame stays contained (washFrac>0.9 = 0.0000, blowout>0.98 = 0.0000); the
            // animated track just reads as a softer, more atmospheric festival glow. Before the first key
            // FindTimelineKey returns null and this no-ops, so the static decoded config
            // (StreamingAssets/live_bloom_config.json, 0.925/8/2) holds until the track starts. See CLAUDE.md.
            if (_enableAnimatedBloom)
            {
                AlterUpdate_PostEffectBloomDiffusion(workSheet, _currentFrame);
            }
            // TiltShift BEFORE DOF so ApplyDOF can see TiltShiftRenderFeature.Active and suppress the URP DOF
            // (both blur the background — the plan's no-stack guard).
            AlterUpdate_TiltShift(workSheet, _currentFrame);
            AlterUpdate_PostEffectDOF(workSheet, _currentFrame);
            AlterUpdate_Effect(workSheet, _currentFrame);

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

        public void AlterUpdate_CharaMotionSequence(float liveTime)
        {
            foreach (var motion in _motionSequenceArray)
            {
                motion.AlterUpdate(liveTime, data.worksheetList[0].timescaleKeys);
            }
        }

        public void AlterUpdate_FacialData(float liveTime)
        {
            var facialDataList = data.worksheetList[0].facial1Set;
            FacialDataUpdateInfo updateInfo = default(FacialDataUpdateInfo);
            if (facialDataList != null)
            {
                SetupFacialUpdateInfo_Mouth(ref updateInfo, facialDataList.mouthKeys, liveTime);
                SetupFacialUpdateInfo_Eye(ref updateInfo, facialDataList.eyeKeys, liveTime);
                SetupFacialUpdateInfo_Eyebrow(ref updateInfo, facialDataList.eyebrowKeys, liveTime);
                SetupFacialUpdateInfo_Ear(ref updateInfo, facialDataList.earKeys, liveTime);
                SetupFacialUpdateInfo_EyeTrack(ref updateInfo, facialDataList.eyeTrackKeys, liveTime);
                SetupFacialUpdateInfo_Effect(ref updateInfo, facialDataList.effectKeys, liveTime);
                this.OnUpdateFacial(updateInfo, liveTime, 0);
            }

            var otherFacialDataList = data.worksheetList[0].other4FacialArray;
            for(int i = 0; i < otherFacialDataList.Length && i < Director.instance.characterCount - 1; i++)
            {
                SetupFacialUpdateInfo_Mouth(ref updateInfo, otherFacialDataList[i].mouthKeys, liveTime);
                SetupFacialUpdateInfo_Eye(ref updateInfo, otherFacialDataList[i].eyeKeys, liveTime);
                SetupFacialUpdateInfo_Eyebrow(ref updateInfo, otherFacialDataList[i].eyebrowKeys, liveTime);
                SetupFacialUpdateInfo_Ear(ref updateInfo, otherFacialDataList[i].earKeys, liveTime);
                SetupFacialUpdateInfo_EyeTrack(ref updateInfo, otherFacialDataList[i].eyeTrackKeys, liveTime);
                SetupFacialUpdateInfo_Effect(ref updateInfo, otherFacialDataList[i].effectKeys, liveTime);
                this.OnUpdateFacial(updateInfo, liveTime, i+1);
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
            var lipDataList = data.worksheetList[0].ripSyncKeys;

            LiveTimelineKeyIndex curKey = AlterUpdate_Key(lipDataList, liveTime);

            if (curKey != null && curKey.index != -1)
            {
                this.OnUpdateLipSync(curKey, liveTime);
            }
        }

        public void AlterUpdate_LipSync2(float liveTime)
        {
            var lipDataList = data.worksheetList[0].ripSync2Keys;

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

            var formationList = data.worksheetList[0].formationOffsetSet.Init();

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

        public float GetCharacterHeight(LiveCharaPosition position)
        {
            return liveCharactorLocators[(int)position].liveCharaHeightValue;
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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
                                if (posFlags.hasFlag((LiveCharaPosition)i) && liveCharactorLocators[i] != null)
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

                // TODO �����õĻ���CGSS��layerö�٣�Ҫ�����滻
                /*
                int num = liveTimelineKeyCameraPositionData.GetCullingMask();
                if (num == 0)
                {
                    num = LiveTimelineKeyCameraPositionData.GetDefaultCullingMask();
                }
                camera.camera.cullingMask = num;
                if (OnUpdateCameraPos != null)
                {
                    CameraPosUpdateInfo updateInfo = default(CameraPosUpdateInfo);
                    updateInfo.outlineZOffset = liveTimelineKeyCameraPositionData.outlineZOffset;
                    updateInfo.characterLODMask = (int)liveTimelineKeyCameraPositionData.characterLODMask;
                    OnUpdateCameraPos(ref updateInfo);
                }
                */
            }
            if (UseFaithfulCullMask)
            {
                // FAITHFUL: drive the real cull mask from the key's cullingLayer + clear to its BgColor (the
                // game's mechanism). The stage backdrop (layer 25 = Background3D_NotReflect) is culled in
                // showcase sections (cull excludes that bit) -> flat BgColor; normal sections keep it. No
                // char-isolation special-case. (BgColor ownership: ApplyGlobalFog skips overwriting it below.)
                if (_showcaseCam != null) RestoreMainShowcase();   // ensure the old isolation path isn't active
                camera.camera.cullingMask = GameCullingMask((int)liveTimelineKeyCameraPositionData.cullingLayer);
                camera.camera.clearFlags = CameraClearFlags.SolidColor;
                camera.camera.backgroundColor = ResolveMultiCameraBgColor(liveTimelineKeyCameraPositionData);
            }
            else
            {
                // R2-B fallback: main-camera SHOWCASE (char-isolation on the key's BgColor) — the grounded-gate
                // special-case, kept for A/B + safety.
                ApplyMainCameraShowcase(camera.camera, liveTimelineKeyCameraPositionData);
            }
            // The LivePostFx layer (29) is excluded from every live camera, every frame, on both mask
            // paths: those renderers are drawn explicitly by LivePostFxRenderFeature after the post
            // chain (sharp over DOF, occluded by hands). Without this the default all-ones mask would
            // draw them twice (blurred in the main pass + sharp in the overlay).
            camera.camera.cullingMask &= ~(1 << LivePostFxLayer);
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
                cam.backgroundColor = ResolveMultiCameraBgColor(key);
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
            //_multiCameraManager = manager;
            if (multiCamera != null)
            {
                _multiCameraCache = new CacheCamera[multiCamera.Length];
                _multiCameraRoll = new float[multiCamera.Length];
                for (int i = 0; i < multiCamera.Length; i++)
                {
                    _multiCameraCache[i] = new CacheCamera(multiCamera[i].GetCamera());
                }
            }
        }

        private static Vector3 GetMultiCameraPositionValue(LiveTimelineKeyCameraPositionData keyData, LiveTimelineControl timelineControl, FindTimelineConfig config)
        {
            return (keyData as LiveTimelineKeyMultiCameraPositionData).GetValue(timelineControl);
        }

        public bool CalculateMultiCameraPos(out Vector3 pos, LiveTimelineWorkSheet sheet, LiveTimelineKey curKey, LiveTimelineKey nextKey, float currentFrame, int timelineIndex)
        {
            if (sheet.multiCameraPosKeys.Count <= timelineIndex)
            {
                pos = Vector3.zero;
                return false;
            }
            FindTimelineConfig config = default(FindTimelineConfig);
            config.curKey = curKey;
            config.nextKey = nextKey;
            config.keyType = FindTimelineConfig.KeyType.KeyDirect;
            config.posKeys = sheet.multiCameraPosKeys[timelineIndex].keys;
            config.lookAtKeys = null;
            config.extraCameraIndex = timelineIndex;
            return CalculateCameraPos(out pos, sheet, currentFrame, _multiCameraCache[timelineIndex], ref config, ref fnGetMultiCameraPositionValueFunc);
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
            int count = sheet.multiCameraPosKeys.Count;
            for (int i = 0; i < count; i++)
            {
                LiveTimelineKeyMultiCameraPositionDataList keys = sheet.multiCameraPosKeys[i].keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode)
                    || i >= _multiCameraCache.Length || i >= Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.MaxInsets)
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var liveTimelineKeyMultiCameraPositionData = curKey as LiveTimelineKeyMultiCameraPositionData;
                if (liveTimelineKeyMultiCameraPositionData == null) continue;
                CacheCamera cacheCamera = _multiCameraCache[i];
                Camera camera = cacheCamera?.camera;
                if (camera == null) continue;
                var liveTimelineKeyMultiCameraPositionData2 = nextKey as LiveTimelineKeyMultiCameraPositionData;

                // Switching precedes pose evaluation, including enable=false keys. A failed pose
                // lookup must not leave the previous panel active while another panel is enabled.
                ref var state = ref Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.Insets[i];
                bool crossedFadeEnd = ApplyMultiCameraSwitcher(liveTimelineKeyMultiCameraPositionData,
                    Mathf.FloorToInt(currentFrame), Mathf.FloorToInt(_oldFrame), ref state.active,
                    out state.fadeValue, out bool isFading);
                if (!state.active)
                {
                    camera.enabled = false;
                    camera.targetTexture = null;
                    camera.rect = new Rect(0f, 0f, 1f, 1f);
                }
                if (liveTimelineKeyMultiCameraPositionData.enableMultiCamera || crossedFadeEnd || isFading)
                {
                    if (!CalculateMultiCameraPos(out var pos, sheet, curKey, nextKey, currentFrame, i)) continue;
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
                    if (i < sheet.multiCameraLookAtKeys.Count)
                    {
                        FindTimelineKey(out var laCur, out var _, sheet.multiCameraLookAtKeys[i].keys, currentFrame);
                        var laData = laCur as LiveTimelineKeyMultiCameraLookAtData;
                        if (laData != null) { lookKeyPos = laData.position; lookFlag = laData.lookAtCharaPos; }
                    }
                    Vector3 camPos;
                    if (InsetMode == InsetCamMode.Faithful)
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
                    // R3: capture the authored camera roll; re-applied AFTER the look-at (LookAt would drop it).
                    if (_multiCameraRoll != null && i < _multiCameraRoll.Length) _multiCameraRoll[i] = zAngle;
                    if (_multiCamera[i].maskIndex != (int)liveTimelineKeyMultiCameraPositionData.maskType)
                    {
                        //_multiCameraManager.AttachMask(i, (int)liveTimelineKeyMultiCameraPositionData.maskType);
                    }

                    if (_multiCamera[i].maskIndex >= 0)
                    {
                        _multiCamera[i].MaskOffset = maskOffset;
                        _multiCamera[i].MaskRoll= maskRoll;
                        //_multiCamera[i].maskScale = maskScale;
                    }

                    // CONSUMER WIRING (split-screen). The drivers above position/aim each MultiCamera; the
                    // faithful RT+blit mask composite below renders each inset to an HDR RT and composites it
                    // over the final live frame through the decoded rolled-wedge mask shader. The _Transform
                    // param is BINARY-EXACT (BuildMultiCameraTransform, from decoded AlterUpdate_MultiCameraPosition).
                    Vector4 mcTransform = BuildMultiCameraTransform(liveTimelineKeyMultiCameraPositionData, maskOffset, maskRoll, maskCentralAngle);
                    EnableMultiCameraComposite(camera, i, liveTimelineKeyMultiCameraPositionData, mcTransform);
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
                if (posFlags.hasFlag((LiveCharaPosition)i)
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
            if (camera == null || index < 0 || index >= Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.MaxInsets) return;
            ref var state = ref Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.Insets[index];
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
            // The game shows each inset as a CHARACTER on a solid per-inset colour (frame_0804: left orange,
            // right blue) — not the 3D stage. Both values are DATA-DRIVEN (no literals): the colour is the
            // key's BgColor (resolved by BgColorType), and the cull mask is derived from the actually-loaded
            // characters at runtime (scene-agnostic).
            camera.backgroundColor = ResolveMultiCameraBgColor(key);
            EnsureInsetIsolationHook();
            CacheInsetCharaRenderers();
            camera.cullingMask = (1 << kInsetIsolationLayer);   // characters are relayered onto this unused
                                                                // layer only while the inset renders (hook below)
            camera.allowHDR = true;
            camera.depth = -8 - index;   // below the main live cam (-2): insets render first, into their RTs
            var camData = camera.GetUniversalAdditionalCameraData();
            if (camData != null) camData.renderPostProcessing = true;
            camera.enabled = true;

            // Preserve the switcher's active/opacity state, including an authored fade-out.
            state.transform = transform;
            state.lineType = (int)key.LineType;
            state.lineColor = key.LineColor;
            state.lineThickness = key.lineThickness;
            state.lineAntialiasing = key.LineAntialiasing;
        }

        // The inset background colour — EXTRACTED from the key (no literal). BgColorType.Direct (1083) uses
        // the key's BgColor verbatim. The CharacterImageColor*/CharacterUIColor* modes derive from the target
        // character's palette (BgColorTargetCharacterIndex) — 🔧 TODO (no 1083 key uses them); fall back to
        // BgColor (still a populated colour) until that palette lookup is ported.
        private static Color ResolveMultiCameraBgColor(LiveTimelineKeyCameraPositionData key)
        {
            switch (key.BgColorType)
            {
                case LiveCameraBgColorType.Direct:
                default:
                    return key.BgColor;
            }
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
            if (cam == null) return false;
            if (cam == _showcaseCam) return true;   // the showcase main cam is isolated the same way
            if (_multiCameraCache == null) return false;
            for (int i = 0; i < _multiCameraCache.Length; i++)
                if (_multiCameraCache[i] != null && _multiCameraCache[i].camera == cam) return true;
            return false;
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
                    if (cc.camera.targetTexture != null) cc.camera.targetTexture = null;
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

        public bool CalculateMultiCameraLookAt(out Vector3 pos, LiveTimelineWorkSheet sheet, LiveTimelineKey curKey, LiveTimelineKey nextKey, float currentFrame, int timelineIndex = 0)
        {
            if (sheet.multiCameraPosKeys.Count <= timelineIndex || sheet.multiCameraLookAtKeys.Count <= timelineIndex)
            {
                pos = Vector3.zero;
                return false;
            }
            FindTimelineConfig config = default(FindTimelineConfig);
            config.curKey = curKey;
            config.nextKey = nextKey;
            config.keyType = FindTimelineConfig.KeyType.KeyDirect;
            config.posKeys = sheet.multiCameraPosKeys[timelineIndex].keys;
            config.lookAtKeys = sheet.multiCameraLookAtKeys[timelineIndex].keys;
            config.extraCameraIndex = timelineIndex;
            return CalculateCameraLookAt(out pos, sheet, currentFrame, _multiCameraCache[timelineIndex], ref config, ref fnGetMultiCameraLookAtValueFunc, ref fnGetMultiCameraPositionValueFunc);
        }


        private void AlterUpdate_MultiCameraLookAt(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            int count = sheet.multiCameraLookAtKeys.Count;
            for (int i = 0; i < count; i++)
            {
                LiveTimelineKeyMultiCameraLookAtDataList keys = sheet.multiCameraLookAtKeys[i].keys;
                if (i >= _multiCameraCache.Length)
                {
                    break;
                }
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey != null && CalculateMultiCameraLookAt(out var pos, sheet, curKey, nextKey, currentFrame, i))
                {
                    Transform cacheTransform = _multiCameraCache[i].cacheTransform;
                    // Aim by the same InsetMode as the position. Faithful = pos (= GetValue(lookKey), the decoded
                    // stable InitFaceHeight anchor — matches the camPos anchor so the offset is the authored one).
                    var laKey = curKey as LiveTimelineKeyCameraLookAtData;
                    if (laKey != null && laKey.lookAtType == LiveCameraLookAtType.Character)
                    {
                        if (InsetMode == InsetCamMode.FaithfulRelative)
                            pos = GetPositionWithCharacters(laKey.lookAtCharaPos, LiveCameraCharaParts.InitFaceHeight, Vector3.zero);
                        else if (InsetMode == InsetCamMode.HeadAnchor || InsetMode == InsetCamMode.HeadForceFace)
                            pos = GetPositionWithCharacters(laKey.lookAtCharaPos, LiveCameraCharaParts.Face, laKey.charaPos);
                        // Faithful: keep pos = GetValue(lookKey) (lookKey.position + stable InitFaceHeight anchor).
                    }
                    cacheTransform.LookAt(pos);
                    // R3: re-apply the authored camera roll AFTER LookAt (LookAt resets the rotation with
                    // up=world-up, dropping the roll) — about the view axis, so the char tilts in the inset
                    // like the official frames (g0 ≈ -35°, g1 ≈ +15°).
                    if (_multiCameraRoll != null && i < _multiCameraRoll.Length)
                    {
                        cacheTransform.Rotate(0f, 0f, _multiCameraRoll[i], Space.Self);
                    }
                }
            }
        }

        private void AlterUpdate_MultiCamera(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (_multiCameraCache == null) return;
            if (!_enableMultiCameraSplit)
            {
                DisableMultiCameraPanels();
                return;
            }

            AlterUpdate_MultiCameraPosition(sheet, currentFrame);
            AlterUpdate_MultiCameraLookAt(sheet, currentFrame);
            // Native RVA 0x49E7EE0 aggregates composite.activeSelf, not the authored enables
            // or the fade-end crossing flags. Skipped tracks retain their previous state.
            Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.RefreshActiveState(ResolveLiveOutputCamera());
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

                int nameHash = Animator.StringToHash(group.name);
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

        // Single-list per-character foot-light dispatcher (mirrors AlterUpdate_PostFilm shape but
        // interpolates the per-slot lightColor + hightMax arrays). blendMode/easing not interpolated.
        private void AlterUpdate_CharaFootLight(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.charaFootLightKeys == null || OnUpdateCharaFootLight == null)
            {
                return;
            }
            if (sheet.charaFootLightKeys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) ||
                !sheet.charaFootLightKeys.EnablePlayModeTimeline(_playMode))
            {
                return;
            }
            FindTimelineKey(out var curKey, out var nextKey, sheet.charaFootLightKeys, currentFrame);
            var data = curKey as LiveTimelineKeyCharaFootLightData;
            if (data == null)
            {
                return;
            }
            var data2 = nextKey as LiveTimelineKeyCharaFootLightData;

            CharaFootLightUpdateInfo info = default;
            info.positionFlag = data.positionFlag;
            info.blendMode = data.LightBlendModeArray;
            info.easing = data.EasingArray;

            if (data2 != null && data2.interpolateType != 0)
            {
                float t = CalculateInterpolationValue(data, data2, currentFrame);
                info.lightColor = LerpColorArray(data.lightColor, data2.lightColor, t);
                info.hightMax = LerpFloatArray(data.hightMax, data2.hightMax, t);
            }
            else
            {
                info.lightColor = data.lightColor;
                info.hightMax = data.hightMax;
            }

            OnUpdateCharaFootLight.Invoke(ref info);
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

        // Timeline EFFECT track (fireworks etc.). Per group, resolve the current key and drive the
        // ported LiveEffectController, which spawns/plays the effect prefab at its burst keyframes.
        private LiveEffectController _effectController;
        private void AlterUpdate_Effect(LiveTimelineWorkSheet sheet, float currentFrame)
        {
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

        private HashSet<string> validBgColorNames = new HashSet<string> { "CharaCenter", "CharaLeft", "CharaRight", "CharaColor" };

        private void AlterUpdate_BgColor1(LiveTimelineWorkSheet sheet, float currentFrame) {
            int count = sheet.bgColor1List.Count;
            
            for (int i = 0; i < count; i++)
            {
                LiveTimelineKeyBgColor1DataList keys = sheet.bgColor1List[i].keys;
                if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                {
                    continue;
                }
                // A bgColor1List group targets either a CHARACTER set (the 4 char names -> char toon materials),
                // the AMBIENT/background ("BgBL" -> the whole stage's ambient, drives the dark-section darkening),
                // or a named STAGE OBJECT (transition_box/star/horseshoes -> that object's _MulColor0 = the
                // animated gag backdrop). Drive all three; skip the still-unported Shadow/FollowSpot globals.
                string bgGroupName = sheet.bgColor1List[i].name;
                bool isAmbientBg = bgGroupName == "BgBL";
                bool isCharBg = !isAmbientBg && validBgColorNames.Contains(bgGroupName);
                bool isStageObjBg = !isAmbientBg && !isCharBg && StageObjectMap != null && StageObjectMap.ContainsKey(bgGroupName);
                if (!isAmbientBg && !isCharBg && !isStageObjBg)
                {
                    continue;
                }
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                if (curKey == null)
                {
                    continue;
                }
                BgColor1UpdateInfo updateInfo = default;
                LiveTimelineKeyBgColor1Data bgColorData = curKey as LiveTimelineKeyBgColor1Data;
                LiveTimelineKeyBgColor1Data bgColorData2 = nextKey as LiveTimelineKeyBgColor1Data;
                if (bgColorData2 != null && bgColorData2.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(bgColorData, bgColorData2, currentFrame);
                    updateInfo.flags = bgColorData.flags;
                    updateInfo.color = Color.Lerp(bgColorData.color, bgColorData2.color, t);
                    updateInfo.toonDarkColor = Color.Lerp(bgColorData.toonDarkColor, bgColorData2.toonDarkColor, t);
                    updateInfo.toonBrightColor = Color.Lerp(bgColorData.toonBrightColor, bgColorData2.toonBrightColor, t);
                    updateInfo.outlineColor = Color.Lerp(bgColorData.outlineColor, bgColorData2.outlineColor, t);
                    updateInfo.outlineColorBlend = bgColorData.outlineColorBlend;
                    updateInfo.Saturation = LerpWithoutClamp(bgColorData.Saturation, bgColorData2.Saturation, t);
                    // colorPower (key.power) — the decoded consumer (UpdateBgColor1 RVA 0x49C4860) multiplies the
                    // ambient/char colour by colorPower (= key.power @ key+0x40; IDA-confirmed dispatcher 0x49D1690).
                    updateInfo.colorPower = LerpWithoutClamp(bgColorData.power, bgColorData2.power, t);
                }
                else
                {
                    updateInfo.flags = bgColorData.flags;
                    updateInfo.color = bgColorData.color;
                    updateInfo.toonDarkColor = bgColorData.toonDarkColor;
                    updateInfo.toonBrightColor = bgColorData.toonBrightColor;
                    updateInfo.outlineColor = bgColorData.outlineColor;
                    updateInfo.outlineColorBlend = bgColorData.outlineColorBlend;
                    updateInfo.Saturation = bgColorData.Saturation;
                    updateInfo.colorPower = bgColorData.power;
                }
                if (isAmbientBg)
                {
                    // FAITHFUL (IDA-confirmed): the game's ambient = key.color × key.power (colorPower). For BgBL the
                    // power is ~0.32 → the stage ambient is ~3x dimmer than the raw colour (the "stage too bright /
                    // dark sections don't darken" gap). Pass the ×colorPower ambient so _AmbientColor AND the emission
                    // dimmer (StageAmbientScale, derived from this colour's lum) both use the authentic dim value.
                    OnUpdateBgColorAmbient?.Invoke(updateInfo.color * updateInfo.colorPower);
                }
                else if (isCharBg)
                {
                    OnUpdateBgColor1.Invoke(ref updateInfo);
                }
                else
                {
                    SetStageObjectMulColor(bgGroupName, updateInfo.color);
                }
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
                else if (!StageObjectMap.ContainsKey(sheet.objectList[i].name))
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

        // Port of the game's AlterUpdate_AnimationControl (decoded_windows RVA 0x49D0320). For each
        // animationList group: skip if disabled / not in this play-mode, FindTimelineKey, then build an
        // AnimationUpdateInfo and fan it to OnUpdateAnimation (StageController.UpdateAnimation).
        // progressTime = seconds since the current key's frame; only `speed` interpolates toward the next
        // key (when that key interpolates) — every other field is taken from the current key. The consumer
        // samples the stage object's legacy Animation clip at speed*progressTime + offsetTime (the gag
        // daruma-ball toss pfb_chr_prop1401_00 + the wash figure-8 sweep).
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

                float speed = cur.speed;
                if (next != null && next.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(cur, next, currentFrame);
                    speed = Mathf.LerpUnclamped(cur.speed, next.speed, t);
                }

                AnimationUpdateInfo info = default;
                info.data = group;
                info.animationId = cur.animationID;
                info.wrapMode = cur.wrapMode;
                info.speed = speed;
                info.offsetTime = cur.offsetTime;
                info.progressTime = (currentFrame - cur.frame) / 60f;
                OnUpdateAnimation.Invoke(ref info);
            }
        }

        // Per-frame prop render dispatch. Interpolates the active LiveTimelineKeyPropsData
        // into a PropsUpdateInfo and fans it to PropsManager via OnUpdateProps.
        private void AlterUpdate_Props(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.propsList == null || OnUpdateProps == null) return;
            for (int i = 0; i < sheet.propsList.Count; i++)
            {
                var group = sheet.propsList[i];
                var keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                    continue;
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var cur = curKey as LiveTimelineKeyPropsData;
                if (cur == null) continue;
                var next = nextKey as LiveTimelineKeyPropsData;

                PropsUpdateInfo info = default;
                info.settingFlags = cur.settingFlags;
                info.propsID = cur.propsID;
                info.renderEnable = cur.rendererEnable;
                info.isVisibleAttachedCharaLinked = cur.IsVisibleAttachedCharaLinked;
                info.autoSwitchLayerOnMirrorRendering = cur.AutoSwitchLayerOnMirrorRendering;
                info.isCastShadow = cur.IsCastShadow;
                info.isApplyAnimation = cur.IsApplyAnimation;
                info.isApplyReserveWarming = cur.IsApplyReserveWarming;
                info.animationClip = cur.AnimationClip;
                info.animationClipName = cur.AnimationClipName;
                info.startAnimationTime = cur.StartAnimationTime;
                info.animationHeadFrame = cur.AnimationHeadFrame;

                PropMaterialValueSet v = default;
                if (next != null && next.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(cur, next, currentFrame);
                    v.Color = Color.Lerp(cur.color, next.color, t);
                    v.ToonDarkColor = Color.Lerp(cur.ToonDarkColor, next.ToonDarkColor, t);
                    v.ToonBrightColor = Color.Lerp(cur.ToonBrightColor, next.ToonBrightColor, t);
                    v.OutlineWidth = LerpWithoutClamp(cur.OutlineWidth, next.OutlineWidth, t);
                    v.OutlineColor = Color.Lerp(cur.OutlineColor, next.OutlineColor, t);
                    v.EmissiveColor = Color.Lerp(cur.EmissiveColor, next.EmissiveColor, t);
                    v.EmissiveScrollTimeScale = LerpWithoutClamp(cur.EmissiveScrollTimeScale, next.EmissiveScrollTimeScale, t);
                    v.EmissiveScrollEnergyScale = LerpWithoutClamp(cur.EmissiveScrollEnergyScale, next.EmissiveScrollEnergyScale, t);
                }
                else
                {
                    v.Color = cur.color;
                    v.ToonDarkColor = cur.ToonDarkColor;
                    v.ToonBrightColor = cur.ToonBrightColor;
                    v.OutlineWidth = cur.OutlineWidth;
                    v.OutlineColor = cur.OutlineColor;
                    v.EmissiveColor = cur.EmissiveColor;
                    v.EmissiveScrollTimeScale = cur.EmissiveScrollTimeScale;
                    v.EmissiveScrollEnergyScale = cur.EmissiveScrollEnergyScale;
                }
                v.IsUpdateToonOutline = cur.IsUpdateOutline;
                v.DirectionalLightRotation = cur.DirectionalLightRotation;
                v.UseDirectionalLight = false; // prop directional light handled by default; refine later
                info.materialValueSet = v;

                OnUpdateProps.Invoke(ref info);
            }
        }

        // Per-frame prop attach dispatch. Sends the active attach joint + offsets to
        // PropsManager via OnUpdatePropsAttach.
        private void AlterUpdate_PropsAttach(LiveTimelineWorkSheet sheet, float currentFrame)
        {
            if (sheet.propsAttachList == null || OnUpdatePropsAttach == null) return;
            for (int i = 0; i < sheet.propsAttachList.Count; i++)
            {
                var group = sheet.propsAttachList[i];
                var keys = group?.keys;
                if (keys == null || keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(_playMode))
                    continue;
                FindTimelineKey(out var curKey, out var nextKey, keys, currentFrame);
                var cur = curKey as LiveTimelineKeyPropsAttachData;
                if (cur == null) continue;
                var next = nextKey as LiveTimelineKeyPropsAttachData;
                // Skip the broad "all props" re-attach (_propsId == -1): it points every
                // prop at one joint and would collapse e.g. both drumsticks onto one hand.
                // Per-prop hand assignment comes from each prop's creation attach instead.
                if (cur._propsId < 0) continue;

                PropsAttachUpdateInfo info = default;
                info.settingFlags = cur._settingFlags;
                info.propsId = cur._propsId;
                info.attachJointName = cur._attachJointName;
                info.copyPositionJointName = cur._copyPositionJointName;
                info.isLinkAttachBone = cur.IsLinkAttachBone;

                // The attach offset is timeline-ANIMATED (TaikoPlacement.md §3): the taiko's
                // propsAttachList entry has 28 keyframes that move/rotate the drum around the
                // performer over the song. Interpolate the offset between the active key and
                // the next (lerp position/scale, slerp rotation), mirroring the render
                // dispatcher above and the game's AlterUpdate_PropsAttachControl.
                if (next != null && next.interpolateType != 0)
                {
                    float t = CalculateInterpolationValue(cur, next, currentFrame);
                    info.offsetPosition = Vector3.Lerp(cur._offsetPosition, next._offsetPosition, t);
                    info.offsetRotation = Quaternion.Slerp(cur.OffsetRotation, next.OffsetRotation, t);
                    info.offsetScale = Vector3.Lerp(cur.OffsetScale, next.OffsetScale, t);
                }
                else
                {
                    info.offsetPosition = cur._offsetPosition;
                    info.offsetRotation = cur.OffsetRotation;
                    info.offsetScale = cur.OffsetScale;
                }

                OnUpdatePropsAttach.Invoke(ref info);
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

