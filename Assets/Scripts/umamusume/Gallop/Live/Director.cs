using Gallop.Live.Cutt;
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
        private const string CUTT_PATH = "cutt/cutt_son{0}/cutt_son{0}";
        private const string STAGE_PATH = "3d/env/live/live{0}/pfb_env_live{0}_controller000";
        private const string SONG_PATH = "sound/l/{0}/snd_bgm_live_{0}_oke_01";
        private const string VOCAL_PATH = "sound/l/{0}/snd_bgm_live_{0}_chara_{1}_01";
        private const string RANDOM_VOCAL_PATH = "sound/l/{0}/snd_bgm_live_{0}_chara";
        private const string LIVE_PART_PATH = "live/musicscores/m{0}/m{0}_part";

        private UmaViewerBuilder Builder => UmaViewerBuilder.Instance;

        public List<Transform> charaObjs;

        public List<UmaContainerCharacter> CharaContainerScript = new List<UmaContainerCharacter>();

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
                Debug.Log(string.Format(CUTT_PATH, live.MusicId));
                Builder.LoadAssetPath(string.Format(CUTT_PATH, live.MusicId), transform);
                if (RequireStage)
                {
                    Debug.Log(live.BackGroundId);
                    Builder.LoadAssetPath(string.Format(STAGE_PATH, live.BackGroundId), transform);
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


                //Get live parts info
                UmaDatabaseEntry partAsset = UmaViewerMain.Instance.AbList[string.Format(LIVE_PART_PATH, live.MusicId)];
                UmaViewerAudio.LastAudioPartIndex = -1;

                Debug.Log(partAsset.Name);

                AssetBundle bundle = UmaAssetManager.LoadAssetBundle(partAsset);
                TextAsset partData = bundle.LoadAsset<TextAsset>($"m{live.MusicId}_part");
                partInfo = new PartEntry(partData.text);

            }
        }

        public void InitializeUI()
        {
            UI = GameObject.Find("LiveUI").GetComponent<LiveViewerUI>();

            sliderControl = UI.ProgressBar.GetComponent<SliderControl>();
            LiveViewerUI.Instance.RecordingUI.SetActive(IsRecordVMD);
            LiveViewerUI.Instance.RecordingText.text = $"�� Recording...\r\n VMD will be saved in {Path.GetFullPath(Application.dataPath + UnityHumanoidVMDRecorder.FileSavePath)}";
        }

        public void InitializeTimeline(List<LiveCharacterSelect> characters, int mode)
        {
            totalTime = _liveTimelineControl.data.timeLength;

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

            _liveTimelineControl.InitCharaMotionSequence(_liveTimelineControl.data.characterSettings.motionSequenceIndices);

            _liveTimelineControl.OnUpdateLipSync += delegate (LiveTimelineKeyIndex keyData_, float liveTime_)
            {
                var prevKey = keyData_.prevKey as LiveTimelineKeyLipSyncData;
                var curKey = keyData_.key as LiveTimelineKeyLipSyncData;
                var nextKey = keyData_.nextKey as LiveTimelineKeyLipSyncData;
                for (int k = 0; k < charaObjs.Count; k++)
                {
                    if (k < CharaContainerScript.Count)
                    {
                        var container = CharaContainerScript[k];
                        container.FaceDrivenKeyTarget.AlterUpdateAutoLip(prevKey, curKey, liveTime_, ((int)curKey.character >> k) % 2);
                    }
                }
            };

            _liveTimelineControl.OnUpdateFacial += delegate (FacialDataUpdateInfo updateInfo_, float liveTime_, int position)
            {
                if (position < charaObjs.Count)
                {
                    var container = CharaContainerScript[position];
                    container.FaceDrivenKeyTarget.AlterUpdateFacialNew(ref updateInfo_, liveTime_);
                }
            };

            _liveTimelineControl.OnUpdateGlobalLight += delegate (ref GlobalLightUpdateInfo updateInfo)
            {
                var tmpPos = -(updateInfo.lightRotation * Vector3.forward).normalized;
                foreach (var locator in _liveTimelineControl.liveCharactorLocators)
                {
                    if (locator != null && updateInfo.flags.hasFlag(locator.liveCharaStandingPosition) && locator is LiveTimelineCharaLocator charaLocator)
                    {
                        var container = charaLocator.UmaContainer;
                        if (container)
                        {
                            foreach (var renderer in container.Renderers)
                            {
                                // Merge into the renderer's EXISTING property block. The BgColor1
                                // pass also writes a block to these same renderers and runs after
                                // GlobalLight; since SetPropertyBlock REPLACES the whole block, a
                                // fresh block here would be wiped (and vice-versa), which is why the
                                // rim never showed. GetPropertyBlock-merge makes the two passes
                                // accumulate instead of clobber.
                                MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
                                renderer.GetPropertyBlock(propertyBlock);
                                propertyBlock.SetFloat("_RimShadowRate", updateInfo.globalRimShadowRate);
                                propertyBlock.SetColor("_RimColor", updateInfo.rimColor);
                                propertyBlock.SetFloat("_RimStep", updateInfo.rimStep);
                                propertyBlock.SetFloat("_RimFeather", updateInfo.rimFeather);
                                propertyBlock.SetFloat("_RimSpecRate", updateInfo.rimSpecRate);
                                propertyBlock.SetFloat("_RimHorizonOffset", updateInfo.RimHorizonOffset);
                                propertyBlock.SetFloat("_RimVerticalOffset", updateInfo.RimVerticalOffset);
                                propertyBlock.SetFloat("_RimHorizonOffset2", updateInfo.RimHorizonOffset2);
                                propertyBlock.SetFloat("_RimVerticalOffset2", updateInfo.RimVerticalOffset2);
                                propertyBlock.SetColor("_RimColor2", updateInfo.rimColor2);
                                propertyBlock.SetFloat("_RimStep2", updateInfo.rimStep2);
                                propertyBlock.SetFloat("_RimFeather2", updateInfo.rimFeather2);
                                propertyBlock.SetFloat("_RimSpecRate2", updateInfo.rimSpecRate2);
                                propertyBlock.SetFloat("_RimShadowRate2", updateInfo.globalRimShadowRate2);
                                renderer.SetPropertyBlock(propertyBlock);
                                foreach(var mat in renderer.materials)
                                {
                                    mat.SetFloat("_UseOriginalDirectionalLight", 1);
                                    mat.SetVector("_OriginalDirectionalLightDir", tmpPos);
                                }
                            }
                        }
                    }
                }
            };

            _liveTimelineControl.OnUpdateBgColor1 += delegate (ref BgColor1UpdateInfo updateInfo)
            {
                foreach (var locator in _liveTimelineControl.liveCharactorLocators)
                {
                    var EFlags = (LiveCharaPositionFlag)updateInfo.flags;
                    if (locator != null && (updateInfo.flags == 0 || EFlags.hasFlag(locator.liveCharaStandingPosition)) && locator is LiveTimelineCharaLocator charaLocator)
                    {
                        var container = charaLocator.UmaContainer;
                        if (container)
                        {
                            foreach (var renderer in container.Renderers)
                            {
                                // Merge into the existing block so this pass doesn't wipe the
                                // GlobalLight rim props written above (SetPropertyBlock replaces).
                                MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
                                renderer.GetPropertyBlock(propertyBlock);
                                propertyBlock.SetColor("_CharaColor", updateInfo.color);
                                propertyBlock.SetColor("_ToonDarkColor", updateInfo.toonDarkColor);
                                propertyBlock.SetColor("_ToonBrightColor", updateInfo.toonBrightColor);
                                propertyBlock.SetColor("_OutlineColor", updateInfo.outlineColor);
                                propertyBlock.SetFloat("_Saturation", updateInfo.Saturation);
                                renderer.SetPropertyBlock(propertyBlock);
                            }
                        }
                    }
                }
            };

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

            _liveTimelineControl.OnUpdateColorCorrection += delegate (ref ColorCorrectionUpdateInfo info)
            {
                ApplyColorCorrection(ref info);
            };

            _liveTimelineControl.OnUpdateGlobalFog += delegate (ref GlobalFogUpdateInfo info)
            {
                ApplyGlobalFog(ref info);
            };

            _liveTimelineControl.OnUpdateFade += delegate (ref FadeUpdateInfo info)
            {
                ApplyFade(ref info);
            };

            SetupCharacterLocator();

            // Create live-stage props (mics, fans, flags) for every performer from the
            // song's propsSettings, then subscribe the timeline prop dispatch.
            propsManager.Initialize(CharaContainerScript);
            propsManager.CreateAllProps(_liveTimelineControl.data);
            _liveTimelineControl.OnUpdateProps += delegate (ref PropsUpdateInfo info) { propsManager.ApplyPropsUpdateInfo(info); };
            _liveTimelineControl.OnUpdatePropsAttach += delegate (ref PropsAttachUpdateInfo info) { propsManager.ApplyAttach(info); };

            InitializeCamera();
            UpdateMainCamera();
            InitializeMultiCamera(_liveTimelineControl);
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
            };
        }

        public void InitializeCamera()
        {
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
        // Bloom (the authentic festival glow) + Neutral Tonemapping + a NEUTRAL ColorAdjustments base
        // (the game disables Exposure/ToneCurve/ColorCorrection for a live — see §B). The PostFilm
        // timeline (AlterUpdate_PostFilm -> ApplyPostFilm) drives the Vignette/colour on top.
        private Volume _livePostVolume;
        private ColorAdjustments _liveColorAdjustments;
        private Vignette _liveVignette;
        private DepthOfField _liveDOF;
        private ColorCurves _liveColorCurves;
        private Color _baseColorFilter = Color.white;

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

            var tonemapping = profile.Add<Tonemapping>(false);
            tonemapping.mode.Override(TonemappingMode.Neutral);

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

            // Depth of field — intro/close-up background blur, driven by AlterUpdate_PostEffectDOF ->
            // OnUpdatePostEffectDOF -> ApplyDOF. Starts INACTIVE (DOF is an intro/close-up beat, off most
            // of the song). The game's DofDiffusionBloomOverlay pass is compiled/unportable, so URP Bokeh
            // DOF is the practical equivalent for the focus + background blur.
            var dof = profile.Add<DepthOfField>(false);
            dof.mode.Override(DepthOfFieldMode.Bokeh);
            dof.focusDistance.Override(10f);
            dof.aperture.Override(5.6f);
            dof.focalLength.Override(50f);
            dof.active = false;
            _liveDOF = dof;

            // ColorCorrection — the per-channel RGB tone-curve gag (1083 f6330 invert flash), driven by
            // AlterUpdate_ColorCorrection -> OnUpdateColorCorrection -> ApplyColorCorrection. URP's ColorCurves IS
            // per-channel tone curves (the faithful equivalent of the game's ColorCorrectionCurves LUT). Starts
            // INACTIVE (off the whole song except the brief f6330 gag).
            var colorCurves = profile.Add<ColorCurves>(false);
            colorCurves.red.overrideState = true;
            colorCurves.green.overrideState = true;
            colorCurves.blue.overrideState = true;
            colorCurves.active = false;
            _liveColorCurves = colorCurves;

            _livePostVolume = volume;
        }

        // Maps the timeline DOF key onto the live URP DepthOfField. focusDistance from the key's focal point
        // (camera-relative); blur from blurSpread. Disabled when the key isn't enabled (most of the song).
        private void ApplyDOF(ref PostEffectDOFUpdateInfo info)
        {
            if (_liveDOF == null) return;
            // No-stack guard: while the TiltShift focus-blur is active, suppress the URP DOF so the background
            // isn't double-blurred (TiltShift runs before this in AlterLateUpdate, so its state is current).
            if (!info.enabled || Gallop.RenderPipeline.TiltShiftRenderFeature.Active)
            {
                _liveDOF.active = false;
                return;
            }
            _liveDOF.active = true;
            // The key focuses on a character (info.charactor, usually Center) — dofFocalPoint is the DOF
            // WEIGHT (1.0), not a distance. So focusDistance = distance from the live camera to that
            // character; the background dancers (further away) blur, the lead stays sharp. blurSpread -> aperture.
            float focus = 12f;
            var camT = MainCameraTransform;
            if (camT != null && _liveTimelineControl != null && _liveTimelineControl.liveCharactorLocators != null)
            {
                foreach (var loc in _liveTimelineControl.liveCharactorLocators)
                {
                    if (loc == null || !(loc is LiveTimelineCharaLocator cl)) continue;
                    if (!info.charactor.hasFlag(loc.liveCharaStandingPosition)) continue;
                    if (cl.UmaContainer == null) continue;
                    focus = Vector3.Distance(camT.position, cl.liveCharaChestPosition);
                    break;
                }
            }
            _liveDOF.focusDistance.value = Mathf.Clamp(focus, 0.3f, 300f);
            // softer than physical: keep the lead + nearby sharp, blur the rest. blurSpread ~1.0..1.75.
            _liveDOF.aperture.value = Mathf.Clamp(1f + info.blurSpread * 3f, 1f, 14f);
        }

        // Maps the ColorCorrection key onto URP ColorCurves: red/green/blue = the effective per-channel tone curve
        // lerp(identity, keyCurve, blend), sampled into a TextureCurve. Inactive (identity) when the key is off.
        // 1083: only the f6330 invert flash (curves (0,1)->(1,0)) is enabled; blend ramps it in over the key window.
        private void ApplyColorCorrection(ref ColorCorrectionUpdateInfo info)
        {
            if (_liveColorCurves == null) return;
            if (!info.enable || info.blend <= 0.001f || info.redCurve == null)
            {
                _liveColorCurves.active = false;
                return;
            }
            _liveColorCurves.active = true;
            _liveColorCurves.red.value = BuildEffectiveCurve(info.redCurve, info.blend);
            _liveColorCurves.green.value = BuildEffectiveCurve(info.greenCurve, info.blend);
            _liveColorCurves.blue.value = BuildEffectiveCurve(info.blueCurve, info.blend);
        }

        // Sample lerp(x, curve(x), blend) into a URP TextureCurve (17 pts). blend=0 -> identity (no-op); blend=1 ->
        // the full key curve (e.g. the invert (0,1)->(1,0)). Built only during the brief active window.
        private static TextureCurve BuildEffectiveCurve(AnimationCurve curve, float blend)
        {
            const int N = 17;
            var keys = new Keyframe[N];
            for (int i = 0; i < N; i++)
            {
                float x = i / (float)(N - 1);
                float y = curve != null ? Mathf.Clamp01(curve.Evaluate(x)) : x;
                keys[i] = new Keyframe(x, Mathf.Clamp01(Mathf.Lerp(x, y, blend)));
            }
            return new TextureCurve(keys, 0f, false, new Vector2(0f, 1f));
        }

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

        private void StorePostFilmLayer(int layer, ref PostFilmUpdateInfo info)
        {
            if (layer < 0 || layer >= _pfLayers.Length) return;
            _pfLayers[layer] = info;
            _pfLayerActive[layer] = true;
            CombinePostFilm();
        }

        // Composite the (up to) three film layers onto the neutral URP base: colour grades MULTIPLY together
        // (faithful to stacked film passes), Monochrome takes the strongest desaturation, Vignette the
        // strongest ring. All layers off / power 0 -> white filter + sat 0 + no vignette = the neutral base.
        private void CombinePostFilm()
        {
            Color filter = _baseColorFilter;
            float satReduce = 0f;
            // PostFilm vignettes are pre-combined into one ADD term + one MUL term (the game stacks coloured
            // VignetteAdd/Lerp/Mul, decoded Overlay/PostBlit_Rich FRAG_POSTFILM2_INVERSE_VIGNETTE) and applied as a
            // DIRECTIONAL band in the LiveBloom composite — URP's radial Vignette can only DARKEN, so it can't
            // reproduce 1083's warm VignetteAdd (yellow/magenta/orange top+bottom). See LiveBloomRenderFeature.PostVig*.
            Color vigAdd = Color.black;   // Σ color0·power for Add (warm tint added at the band)
            Color vigMul = Color.white;   // Π lerp(white,color0,power) for Mul (edge darken/tint)
            bool hasAdd = false, hasMul = false;
            float maxVigPower = 0f;
            Vector2 vigOffset = new Vector2(0f, 0.8f); // postFilmOffsetParam — per-axis band weight (x=0 → vertical)

            for (int L = 0; L < _pfLayers.Length; L++)
            {
                if (!_pfLayerActive[L]) continue;
                ref PostFilmUpdateInfo info = ref _pfLayers[L];
                float power = Mathf.Clamp01(info.filmPower);
                switch (info.filmMode)
                {
                    case PostFilmMode.VignetteLerp:
                    case PostFilmMode.VignetteAdd:
                        vigAdd = new Color(vigAdd.r + info.color0.r * power,
                                           vigAdd.g + info.color0.g * power,
                                           vigAdd.b + info.color0.b * power, 1f);
                        hasAdd = true;
                        if (power > maxVigPower) { maxVigPower = power; vigOffset = info.filmOffsetParam; }
                        break;
                    case PostFilmMode.VignetteMul:
                        Color mt = Color.Lerp(Color.white, info.color0, power);
                        vigMul = new Color(vigMul.r * mt.r, vigMul.g * mt.g, vigMul.b * mt.b, 1f);
                        hasMul = true;
                        if (power > maxVigPower) { maxVigPower = power; vigOffset = info.filmOffsetParam; }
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
                _liveColorAdjustments.colorFilter.value = filter;
                _liveColorAdjustments.saturation.value = Mathf.Lerp(0f, -100f, satReduce);
            }
            // URP's radial Vignette is retired for the PostFilm vignette (it can't do the warm ADD); LiveBloom's
            // composite now applies the decoded directional band. Keep the URP vignette neutral.
            if (_liveVignette != null) _liveVignette.intensity.value = 0f;
            // Drive the LiveBloom directional vignette: Add band carries the accumulated warm tint, Mul band the
            // edge darken; the alpha = presence flag (PostVigStrength scales magnitude in the feature). Param =
            // (offsetX, offsetY, inner radius, falloff) — 1083 offsetParam.x=0 → a vertical top/bottom band.
            Gallop.RenderPipeline.LiveBloomRenderFeature.PostVigAdd = new Color(vigAdd.r, vigAdd.g, vigAdd.b, hasAdd ? 1f : 0f);
            Gallop.RenderPipeline.LiveBloomRenderFeature.PostVigMul = new Color(vigMul.r, vigMul.g, vigMul.b, hasMul ? 1f : 0f);
            Gallop.RenderPipeline.LiveBloomRenderFeature.PostVigParam = new Vector4(vigOffset.x, vigOffset.y, VignetteWidthScale, 0f);
        }
        // 🔧 directional-vignette band WIDTH scale: postFilmOffsetParam.xy × this = how far the band reaches from
        // each edge toward the centre (the game's authored vignette unit isn't ours). Calibrated in-engine to the
        // official intro (navy VignetteMul, frame_0-200) + festival (warm VignetteAdd). Higher = broader band;
        // LiveBloomRenderFeature.PostVigStrength is the magnitude knob.
        private const float VignetteWidthScale = 1.6f;

        // CharaFootLight consumer. The game drives a body-shader foot/ground glow per character; UmaViewer's
        // body shader has no such pass, so to make it VISIBLE we drive a real point light at each character's
        // foot position (liveCharaFootPosition), coloured by the per-slot lightColor and ranged by hightMax.
        // Lights are created lazily (one per character position) under a Director-owned root. Tunable scales:
        // DISABLED: the real-light approach spawned 18 overlapping point lights that over-lit/washed the
        // characters (the game does foot-light as a subtle body-shader gradient we can't replicate here).
        // The timeline channel still deserializes + drives (faithful), but no lights are spawned. Flip to
        // true (and rework as a dim floor-only decal) if a non-washing foot glow is wanted later.
        private const bool EnableCharaFootLight = false;
        private const float FootLightRangeScale = 3.5f;   // 🔧 hightMax -> light range
        private const float FootLightIntensity = 4.0f;    // 🔧 colour brightness -> light intensity
        private readonly Dictionary<LiveCharaPosition, Light> _charaFootLights = new Dictionary<LiveCharaPosition, Light>();
        private Transform _charaFootLightRoot;

        private void ApplyCharaFootLight(ref CharaFootLightUpdateInfo info)
        {
            if (!EnableCharaFootLight) return; // real-light foot glow washed the scene — disabled (see flag)
            if (_liveTimelineControl == null || _liveTimelineControl.liveCharactorLocators == null) return;
            if (_charaFootLightRoot == null)
            {
                var go = new GameObject("CharaFootLights");
                go.transform.SetParent(transform, false);
                _charaFootLightRoot = go.transform;
            }
            var locators = _liveTimelineControl.liveCharactorLocators;
            for (int i = 0; i < locators.Length; i++)
            {
                var locator = locators[i];
                if (locator == null || !(locator is LiveTimelineCharaLocator charaLocator)) continue;
                var pos = locator.liveCharaStandingPosition;
                int slot = (int)pos;
                bool on = info.positionFlag.hasFlag(pos)
                    && info.lightColor != null && slot >= 0 && slot < info.lightColor.Length;
                Color col = on ? info.lightColor[slot] : Color.black;
                float maxH = (on && info.hightMax != null && slot < info.hightMax.Length) ? info.hightMax[slot] : 0f;
                float bright = Mathf.Max(col.r, Mathf.Max(col.g, col.b));

                if (!_charaFootLights.TryGetValue(pos, out var light) || light == null)
                {
                    if (bright <= 0.001f) continue; // nothing to show yet — don't allocate a light
                    var lgo = new GameObject($"FootLight_{pos}");
                    lgo.transform.SetParent(_charaFootLightRoot, false);
                    light = lgo.AddComponent<Light>();
                    light.type = LightType.Point;
                    light.shadows = LightShadows.None;
                    light.renderMode = LightRenderMode.ForcePixel;
                    _charaFootLights[pos] = light;
                }

                if (bright <= 0.001f) { light.enabled = false; continue; }
                light.enabled = true;
                var foot = charaLocator.liveCharaFootPosition;
                light.transform.position = new Vector3(foot.x, 0.3f, foot.z);
                light.color = col;
                light.range = Mathf.Max(maxH, 0.2f) * FootLightRangeScale;
                light.intensity = bright * FootLightIntensity;
            }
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

        public void InitializeMultiCamera(LiveTimelineControl control)
        {
            var cameraCount = control.data.multiCameraSettings.cameraNum;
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
        }

        private void SetupCharacterLocator()
        {
            if (!_liveTimelineControl) return;
            for (int i = 0; i < CharaContainerScript.Count; i++)
            {
                var container = CharaContainerScript[i];
                container.LiveLocator = new LiveTimelineCharaLocator(container);
                container.LiveLocator.liveCharaStandingPosition = (LiveCharaPosition)i;
                _liveTimelineControl.liveCharactorLocators[i] = container.LiveLocator;
                container.LiveLocator.liveCharaInitialPosition = container.transform.position;
            }
        }

        public void InitializeMusic(int songid, List<LiveCharacterSelect> characters)
        {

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

            foreach (var vocal in liveVocal)
            {
                UmaViewerAudio.Play(vocal);
            }
            UmaViewerAudio.Play(liveMusic);

            _isLiveSetup = true;
            _liveCurrentTime = 0;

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

        private void OnTimelineUpdate(float _liveCurrentTime)
        {
            _liveTimelineControl.AlterUpdate(_liveCurrentTime);
            if (!_soloMode)
            {
                UmaViewerAudio.AlterUpdate(_liveCurrentTime, partInfo, liveVocal, sliderControl.is_Outed);
            }
        }

        bool isExit;
        void Update()
        {
            if (isExit) return;

            if (_isLiveSetup)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || _liveCurrentTime >= totalTime)
                {
                    ExitLive();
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
                        _liveTimelineControl.AlterLateUpdate();
                        propsManager.AlterLateUpdate();
                        _stageController?.TickBlinkLights(_liveCurrentTime);
                        _stageController?.TickUVScrollLights(_liveCurrentTime);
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

                        OnTimelineUpdate(_liveCurrentTime);

                        sliderControl.is_Outed = false;
                        sliderControl.is_Touched = false;
                        _syncTime = false;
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
                        _liveCurrentTime += Time.deltaTime;
                        UI.ProgressBar.SetValueWithoutNotify(_liveCurrentTime / totalTime);
                        OnTimelineUpdate(_liveCurrentTime);
                    }
                }

                UpdateMainCamera();
            }
        }

        private void LateUpdate()
        {
            if (_isLiveSetup && _syncTime && !IsRecordVMD)
            {
                _liveTimelineControl.AlterLateUpdate();
                propsManager.AlterLateUpdate();
                _stageController?.TickBlinkLights(_liveCurrentTime);
                _stageController?.TickUVScrollLights(_liveCurrentTime);
            }
        }

        private void FixedUpdate()
        {
            if (LiveViewerUI.Instance != null)
            {
                LiveViewerUI.Instance.UpdateLyrics(_liveCurrentTime);
            }
        }

        DateTime ExitTime;
        private void ExitLive()
        {
            isExit = true;
            // Custom live bloom is global to the URP renderer; turn it off so it never affects the
            // model viewer after the live ends.
            Gallop.RenderPipeline.LiveBloomRenderFeature.Disable();
            // RadialBlur is a global URP feature too — make sure a mid-burst exit doesn't leave it on.
            Gallop.RenderPipeline.RadialBlurRenderFeature.Disable();
            Gallop.RenderPipeline.TiltShiftRenderFeature.Disable();
            // MultiCamera split-screen composite — release the inset RTs + clear inset cam targets so the
            // model viewer is unaffected after the live ends.
            Gallop.RenderPipeline.MultiCameraCompositeRenderFeature.ReleaseAll();
            // Unhook the inset character-isolation URP camera events (else they linger past the live).
            if (_liveTimelineControl != null) _liveTimelineControl.TeardownInsetIsolation();
            // RenderSettings.fog is global Unity state; restore it so the model viewer isn't fogged.
            if (_fogCached) { RenderSettings.fog = _fogWasEnabled; _fogCached = false; }
            Gallop.RenderPipeline.GlobalFogRenderFeature.Disable();
            // Destroy the live-scoped fade overlay so it can't linger over the model viewer.
            if (_fadeCanvas != null) { Destroy(_fadeCanvas.gameObject); _fadeCanvas = null; _fadeImage = null; }
            if (_liveTimelineControl.IsRecordVMD)
            {
                ExitTime = DateTime.Now;
                SaveCameraVMD();
                SaveMultiCameraVMD();
                SaveCharacterVMD();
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
            for (int i = 0; i < _liveTimelineControl.data.worksheetList[0].multiCameraPosKeys.Count; i++)
            {
                var frames = _liveTimelineControl.MultiRecordFrames[i];
                frames[0].FovVaild = true;
                var fov = _liveTimelineControl.data.worksheetList[0].multiCameraPosKeys[i].keys.thisList;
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
            var fov = _liveTimelineControl.data.worksheetList[0].cameraFovKeys.thisList;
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