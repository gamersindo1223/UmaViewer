`OnUpdateBgColor2` is declared but never dispatched (no `AlterUpdate_BgColor2` exists, and `bgColor2List` isn't even a worksheet field in UmaViewer). Confirmed. I now have all the data for the definitive table.

---

# LiveTimeline Channel Coverage: Game vs UmaViewer

**Sources:** Game worksheet = `decoded_windows\LiveTimeline\LiveTimelineWorkSheet.cs` (118 channel fields, enum `LiveTimelineKeyDataType` Max=116). UmaViewer worksheet = `D:\UmaViewer\Assets\Scripts\umamusume\Gallop\Live\Cutt\LiveTimelineWorkSheet.cs`. Dispatch = `LiveTimelineControl.cs` (`AlterUpdate_*` + `OnUpdate*` events).

## Full coverage table

Legend: ✅ present · ❌ missing · ⚠️ event declared but never fired

| Channel (game worksheet field) | enum | UmaViewer worksheet field? | Dispatched/consumed in UmaViewer? |
|---|---|---|---|
| timescaleKeys | Timescale 0 | ✅ timescaleKeys | ❌ (deserializes; no AlterUpdate) |
| cameraPosKeys | CameraPos 1 | ✅ cameraPosKeys | ✅ AlterUpdate_CameraPos → OnUpdateCameraPos |
| cameraLookAtKeys | CameraLookAt 2 | ✅ cameraLookAtKeys | ✅ AlterUpdate_CameraLookAt |
| cameraFovKeys | CameraFov 3 | ✅ cameraFovKeys | ✅ AlterUpdate_CameraFov |
| cameraRollKeys | CameraRoll 4 | ✅ cameraRollKeys | ✅ AlterUpdate_CameraRoll |
| handShakeCameraKeys | HandShakeCamera 5 | ❌ | ❌ |
| eventKeys | Event 6 | ❌ | ❌ |
| charaMotSeqList | CharaMotionSequecne 7 | ✅ charaMotSeqList | ✅ AlterUpdate_CharaMotionSequence |
| bgColor1List | BgColor1 8 | ✅ bgColor1List | ✅ AlterUpdate_BgColor1 → OnUpdateBgColor1 |
| bgColor2List | BgColor2 9 | ✅ bgColor2List | ⚠️ OnUpdateBgColor2 declared, NO AlterUpdate_BgColor2 (never fired) |
| monitorControlList | MonitorControl 10 | ❌ | ❌ |
| cameraSwitcherKeys | CameraSwitcher 11 | ✅ cameraSwitcherKeys | ✅ AlterUpdate_CameraSwitcher |
| ripSyncKeys | LipSync 12 | ✅ ripSyncKeys | ✅ AlterUpdate_LipSync |
| ripSync2Keys | LipSync 12 | ✅ ripSync2Keys | ✅ AlterUpdate_LipSync2 |
| postEffectDOFKeys | PostEffectDOF 13 | ✅ postEffectDOFKeys | ✅ AlterUpdate_PostEffectDOF → OnUpdatePostEffectDOF |
| postEffectBloomDiffusionKeys | PostEffectBloomDiffusion 14 | ✅ postEffectBloomDiffusionKeys | ✅ AlterUpdate_PostEffectBloomDiffusion (gated by `_enableAnimatedBloom`) |
| radialBlurKeys | RadialBlur 15 | ❌ | ❌ |
| cameraLayerKeys | CameraLayer 16 | ❌ | ❌ |
| projecterList | Projector 17 | ❌ | ❌ |
| facial1Set | FacialFace 18 (+19-25) | ✅ facial1Set | ✅ AlterUpdate_FacialData → OnUpdateFacial |
| other4EyeTrackKeys | FacialEyeTrack 23 | ❌ | ❌ |
| facialNoiseKeys | FacialNoise 26 | ❌ | ❌ |
| charaMotionNoiseKeys | CharaMotionNoise 27 | ❌ | ❌ |
| formationOffsetSet | FormationOffset 28 | ✅ formationOffsetSet | ✅ (AlterUpdate_Key loop over formation list ~line 610) |
| animationList | Animation 29 | ❌ | ❌ |
| textureAnimationList | TextureAnimation 30 | ❌ | ❌ |
| transformList | Transform 31 | ✅ transformList | ✅ AlterUpdate_TransformControl → OnUpdateTransform |
| rendererList | Renderer 32 | ❌ | ❌ |
| objectList | Object 33 | ✅ objectList | ✅ AlterUpdate_ObjectControl → OnUpdateObject |
| audienceList | Audience 34 | ❌ | ❌ (cyalume handled via separate CyalumeController, not this channel) |
| propsList | Props 35 | ✅ propsList | ✅ AlterUpdate_Props → OnUpdateProps |
| propsAttachList | PropsAttach 36 | ✅ propsAttachList | ✅ AlterUpdate_PropsAttach → OnUpdatePropsAttach |
| ParentConstraintDataList | ParentConstraint 37 | ❌ | ❌ |
| volumeLightKeys | VolumeLight 38 | ❌ | ❌ |
| hdrBloomKeys | HdrBloom 39 | ❌ | ❌ |
| postFilmKeys | PostFilm 40 | ✅ postFilmKeys | ✅ AlterUpdate_PostFilm → OnUpdatePostFilm |
| postFilm2Keys / postFilm3Keys | PostFilm 40 | ❌ | ❌ |
| fadeKeys | Fade 41 | ❌ | ❌ |
| particleList | Particle 42 | ❌ | ❌ |
| particleGroupList | ParticleGroup 43 | ❌ | ❌ |
| WashLightList | WashLight 44 | ❌ | ❌ |
| laserList | Laser 45 | ❌ | ❌ |
| blinkLightList | BlinkLight 46 | ✅ blinkLightList | ✅ AlterUpdate_BlinkLight → OnUpdateBlinkLight |
| uvScrollLightList | UVScrollLight 47 | ✅ uvScrollLightList | ✅ AlterUpdate_UVScrollLight → OnUpdateUVScrollLight |
| facialToonSet | FacialToon 48 | ❌ | ❌ |
| globalLightDataLists | GlobalLight 49 | ✅ globalLightDataLists | ✅ AlterUpdate_GlobalLight → OnUpdateGlobalLight |
| globalFogDataLists | GlobalFog 50 | ❌ | ❌ |
| lightShaftsKeysLine | LightShafts 51 | ❌ | ❌ |
| monitorCameraLayerKeys | MonitorCameraLayer 52 | ❌ | ❌ |
| monitorCameraPosKeys | MonitorCameraPos 53 | ❌ | ❌ |
| monitorCameraLookAtKeys | MonitorCameraLookAt 54 | ❌ | ❌ |
| multiCameraLayerKeys | MultiCameraLayer 55 | ❌ | ❌ |
| multiCameraPosKeys | MultiCameraPos 56 | ✅ multiCameraPosKeys | ✅ AlterUpdate_MultiCamera → AlterUpdate_MultiCameraPosition |
| multiCameraLookAtKeys | MultiCameraLookAt 57 | ✅ multiCameraLookAtKeys | ✅ AlterUpdate_MultiCameraLookAt |
| EyeCameraPosList | EyeCameraPos 58 | ❌ | ❌ |
| EyeCameraLookAtList | EyeCameraLookAt 59 | ❌ | ❌ |
| lensFlareList | LensFlare 60 | ❌ | ❌ |
| environmentDataLists | Environment 61 | ❌ | ❌ |
| MirrorReflectionDataList | MirrorReflection 62 | ❌ | ❌ |
| sweatLocatorList | SweatLocator 63 | ❌ | ❌ |
| effectList | Effect 64 | ✅ effectList | ✅ AlterUpdate_Effect → LiveEffectController |
| ContactEffectDataList | ContactEffect 65 | ❌ | ❌ |
| RayHitEffectDataList | RayHitEffect 66 | ❌ | ❌ |
| colorCorrectionDataLists | ColorCorrection 67 | ❌ | ❌ |
| preColorCorrectionDataLists | PreColorCorrection 68 | ❌ | ❌ |
| tiltShiftKeys | TiltShift 69 | ❌ | ❌ |
| hatchingKeys | Hatching 70 | ❌ | ❌ |
| edgeStyleKeys | EdgeStyle 71 | ❌ | ❌ |
| (A2U / A2UConfig — no worksheet field) | A2U 72 / 73 | ❌ | ❌ |
| flashPlayerKeys | FlashPlayer 74 | ❌ | ❌ |
| titleKeys | Title 75 | ❌ | ❌ |
| spotlight3dList | Spotlight3d 76 | ✅ spotlight3dList | ✅ AlterUpdate_Spotlight3d → OnUpdateSpotlight3d |
| CharaNodeDataList | CharaNode 77 | ❌ | ❌ |
| nodeScaleList | NodeScale 78 | ❌ | ❌ |
| FluctuationKeys | Fluctuation 79 | ❌ | ❌ |
| charaFootLightKeys | CharaFootLight 80 | ✅ charaFootLightKeys | ✅ AlterUpdate_CharaFootLight → OnUpdateCharaFootLight (lights gated OFF in Director) |
| chromaticAberrationList | ChromaticAberration 81 | ❌ | ❌ |
| lightProjectionList | LightProjection 82 | ❌ | ❌ |
| billboardList | Billboard 83 | ❌ | ❌ |
| postFilm1/2/3MultiCameraKeys | MultiCameraPostFilm 84 | ❌ | ❌ |
| postEffectBloomDiffusionMultiCameraKeys | MultiCameraPostEffectBloomDiffusion 85 | ❌ | ❌ |
| multiCameraColorCorrectionDataLists | MultiCameraColorCorrection 86 | ❌ | ❌ |
| multiCameraTiltShiftDataLists | MultiCameraTiltShift 87 | ❌ | ❌ |
| multiCameraRadialBlurDataLists | MultiCameraRadialBlur 88 | ❌ | ❌ |
| postEffectDOFMultiCameraKeys | MultiCameraPostEffectDOF 89 | ❌ | ❌ |
| MultiCameraTransmittedLightDataList | MultiCameraTransmittedLight 90 | ❌ | ❌ |
| AdditionalLightList | AdditionalLight 91 | ❌ | ❌ |
| MultiLightShadowKeys | MultiLightShadow 92 | ❌ | ❌ |
| MobControlKeys | MobControl 93 | ❌ | ❌ |
| CyalumeControlKeys | CyalumeControl 94 | ❌ | ❌ (CyalumeController3D handles crowd separately, not via this channel) |
| cameraMotionKeys | CameraMotion 95 | ❌ | ❌ |
| waveObjectList | WaveObject 96 | ❌ | ❌ |
| charaWind | CharaWind 97 | ❌ | ❌ |
| CharaPartsKeys | CharaParts 98 | ❌ | ❌ |
| (CameraCutNo — no field) | CameraCutNo 99 | ❌ | ❌ |
| ToneCurveKeys | ToneCurve 100 | ❌ | ❌ |
| ExposureKeys | Exposure 101 | ❌ | ❌ |
| VortexKeys | Vortex 102 | ❌ | ❌ |
| CharaCollisionDataList | CharaCollision 103 | ❌ | ❌ |
| TransmittedLightKeys | TransmittedLight 104 | ❌ | ❌ |
| transmittedLightMaskDataList | TransmittedLightMask 105 | ❌ | ❌ |
| VoiceKeys | Voice 106 | ❌ | ❌ |
| LipSyncPatternRangeKeys | LipSyncPatternRange 107 | ❌ | ❌ |
| LipSyncPatternDataList | LipSyncPattern 108 | ❌ | ❌ |
| LensDistortionKeys | LensDistortion 109 | ❌ | ❌ |
| CharaNodeOffsetDataList | CharaNodeOffset 110 | ❌ | ❌ |
| TransparentCameraKeys | TransparentCamera 111 | ❌ | ❌ |
| MiniCharaCameraKeys | MiniCharaCamera 112 | ❌ | ❌ |
| MiniCharaTransformDataList | MiniCharaTransform 113 | ❌ | ❌ |
| MiniCharaMotionDataList | MiniCharaMotion 114 | ❌ | ❌ |
| MiniCharaColorDataList | MiniCharaColor 115 | ❌ | ❌ |

## Coverage summary

UmaViewer wires **24** worksheet fields and dispatches **~21** channels. The game has **118** worksheet fields / **116** enum slots. So roughly **80%** of channels are unported (no field → the .cutt silently drops that data on deserialize, AND no dispatcher).

**One data-integrity anomaly:** `bgColor2List` has a worksheet field and `OnUpdateBgColor2` event is declared, but there is **no `AlterUpdate_BgColor2`** — the event can never fire (dead channel).

## Unported channels flagged by visual significance

**HIGH visual impact (these are the likely "missing look" channels):**
- **globalFogDataLists** (GlobalFog 50) — atmospheric fog/haze; no field, no dispatch.
- **colorCorrectionDataLists** + **preColorCorrectionDataLists** (67/68) — the song's authored color grade; entirely unported (UmaViewer runs a neutralized URP grade instead).
- **ToneCurveKeys** (100) + **ExposureKeys** (101) — tone/exposure grade (game disables these for 1083 per CLAUDE.md, but unported generally).
- **lightShaftsKeysLine** (LightShafts 51) — god-rays / volumetric light shafts.
- **radialBlurKeys** (15) + **VortexKeys** (102) + **FluctuationKeys** (79) — screen-warp/zoom-blur FX for hits/drops.
- **fadeKeys** (Fade 41) — screen fade-in/out (intro/outro/transitions); notable absence.
- **chromaticAberrationList** (81) + **LensDistortionKeys** (109) — lens FX, common on beat hits.
- **particleList** + **particleGroupList** (42/43) — timeline particle channel (distinct from the `effectList` path UmaViewer does wire); could be missing confetti/sparkle bursts not covered by effectList.
- **WashLightList** (44) + **laserList** (45) + **volumeLightKeys** (38) — wash-light beams + lasers (the "green diagonal beam" gap noted in CLAUDE.md is exactly this — no renderer/channel).
- **lensFlareList** (60) — LED-rig lens flares (currently hard-disabled meshes in StageController).
- **hdrBloomKeys** (39) — secondary HDR bloom channel (separate from the ported BloomDiffusion).
- **monitorControlList** (10) + **monitorCameraPos/LookAt/Layer** (52-54) + **projecterList** (17) + **lightProjectionList** (82) — the monitor/projector subsystem (the floor spotlight-pool / center-logo gap; explicitly deferred in CLAUDE.md).
- **tiltShiftKeys** (69), **hatchingKeys** (70), **edgeStyleKeys** (71) — stylization post passes.
- **environmentDataLists** (61) — stage environment/lightmap params (the authentic GlobalLightMap data lives here).

**MEDIUM (geometry/animation, less "post-look"):**
- animationList (29), textureAnimationList (30), rendererList (32), waveObjectList (96), billboardList (83), audienceList (34), CyalumeControlKeys (94), MobControlKeys (93), AdditionalLightList (91), spotlight3d is ported but these crowd/extra-light channels are not.

**LOW / character-rig & niche (not stage-visual post):** handShakeCameraKeys, cameraMotionKeys, cameraLayerKeys, eventKeys, timescaleKeys, facialNoise/eyeTrack/Toon, charaWind, CharaParts, CharaNode(+Offset), nodeScale, CharaCollision, sweatLocator, contact/RayHit effects, voice, lipSyncPattern(+Range), transparent/mini-chara camera subsystem, mirror reflection, transmittedLight(+Mask), multiLightShadow, eyeCamera, formationOffset (ported), all `*MultiCamera*` post variants (split-screen subsystem, deferred per CLAUDE.md).

**Note on the two "handled elsewhere" channels:** `audienceList`/`CyalumeControlKeys` and the cyalume crowd are driven by `CyalumeController3D` directly (not this timeline channel), and the timeline `effectList` IS wired — so the crowd-color and fireworks work despite those specific channels showing ❌ here.
