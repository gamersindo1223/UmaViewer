using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Gallop.Live
{
    [Serializable]
    public class StageObjectUnit
    {
        public string UnitName;
        public GameObject[] ChildObjects;
        public string[] _childObjectNames;
    }

    public class StageController : MonoBehaviour
    {
        // October dump.cs TDI28260/28267: retain the serialized selection references for
        // exact imported PPtr traversal. Selection semantics still come from the raw reader.
        [Serializable]
        public sealed class StageObjectSelect
        {
            public enum Condition { Random = 0, Direct = 1 }
            [SerializeField] public string _prefabName;
            [SerializeField] public Condition _condition;
            [SerializeField] public int _selectIndex;
            [SerializeField] public GameObject[] _stageObjectArray;
        }
        public List<GameObject> _stageObjects;
        [SerializeField] public StageObjectSelect[] _stageObjectSelects;
        [SerializeField] private GameObject[] _animationObjects;
        [SerializeField] private Material[] _washLightMaterials;
        [SerializeField] private Material[] _footLightMaterials;
        [SerializeField] private Material[] _laserMaterials;
        [SerializeField] private Material[] _uvScrollLightMaterials;
        [SerializeField] private GameObject[] _laserObjects;
        [SerializeField] private Material[] _appTimeMaterialArray;
        [SerializeField] private NeonMaterialController.NeonMaterialInfo[] _neonMaterialInfos;
        [SerializeField] private MovieMaterialController.MovieMaterialInfo[] _movieMaterialInfos;

        public IReadOnlyDictionary<int, int> NativeStageObjectSelections { private get; set; }
        private readonly Dictionary<GameObject, LiveStageRuntimeSource.Prefab> _nativePrefabRecords = new Dictionary<GameObject, LiveStageRuntimeSource.Prefab>();
        private readonly Dictionary<int, List<Transform>> _nativePrefabTransformGroups = new Dictionary<int, List<Transform>>();
        private LiveStageRuntimeSource.Prefab _nativeSpotlightAssets;
        private readonly List<(ProjectorController Controller, string Name)> _nativeMirrorScans = new List<(ProjectorController, string)>();
        private readonly List<IDisposable> _nativeExtensionAssets = new List<IDisposable>();
        private Material _nativeMirrorScanTemplate;
        private Texture[] _nativeMirrorScanTextures;
        private readonly Dictionary<Renderer, MaterialPropertyBlock> _nativeParticleBlocks = new Dictionary<Renderer, MaterialPropertyBlock>();
        private readonly Dictionary<Renderer, MaterialPropertyBlock> _nativeParticleOriginalBlocks = new Dictionary<Renderer, MaterialPropertyBlock>();
        private Renderer[] _cachedNativeStageRenderers;
        private bool _nativeStageRenderersDirty = true;
        public IReadOnlyList<Renderer> NativeStageRenderers
        {
            get
            {
                if (!_nativeStageRenderersDirty && _cachedNativeStageRenderers != null)
                {
                    bool allAlive = true;
                    for (int i = 0; i < _cachedNativeStageRenderers.Length; i++)
                        if (_cachedNativeStageRenderers[i] == null) { allAlive = false; break; }
                    if (allAlive) return _cachedNativeStageRenderers;
                }
                var list = new List<Renderer>(_nativeOriginalSlots.Count);
                foreach (var renderer in _nativeOriginalSlots.Keys)
                    if (renderer != null) list.Add(renderer);
                _cachedNativeStageRenderers = list.ToArray();
                _nativeStageRenderersDirty = false;
                return _cachedNativeStageRenderers;
            }
        }
        public Material GetNativeSourceMaterial(Renderer renderer, int slot)
            => renderer != null && _nativeOriginalSlots.TryGetValue(renderer, out var slots) && slots.TryGetValue(slot, out var material) ? material : null;
        public IReadOnlyList<Light> NativeStageLights => _nativeStageInstances.Where(pair => pair.instance != null)
            .SelectMany(pair => pair.instance.GetComponentsInChildren<Light>(true)).Distinct().ToArray();
        private ILiveStageRuntimeReflectionSink _nativeReflections;
        private readonly List<(GameObject Root, LiveResourceLocation Source)> _nativeReflectionRoots = new List<(GameObject, LiveResourceLocation)>();
        private LiveStageRuntimeAmbient _nativeAmbient;
        private LiveNativeStagePause _nativePause;
        private GameObject[] _nativePauseStageRoots;
        private Director _nativePauseDirector;
        private ShaderParam.LiveShaderGlobalScope _nativePauseGlobals;
        private LiveNativeCrowdSession _nativeCrowd;
        private LiveStageRuntimeSpotlights _nativeSpotlights;
        private bool _nativeRequested, _stageInitialized, _disposingNative;
        private readonly Dictionary<int, List<Transform>> _nativeStageTransforms = new Dictionary<int, List<Transform>>();
        private readonly Dictionary<Transform, int> _nativeTransformHashes = new Dictionary<Transform, int>();
        private readonly Dictionary<Transform, Renderer> _nativeTransformRenderers = new Dictionary<Transform, Renderer>();
        private readonly Dictionary<Transform, TransformBaseData> _nativeTransformBases = new Dictionary<Transform, TransformBaseData>();
        private readonly Dictionary<Transform, Transform> _nativeTransformParents = new Dictionary<Transform, Transform>();
        private readonly Dictionary<int, Renderer[]> _nativePrefabRootRenderers = new Dictionary<int, Renderer[]>();
        private readonly Dictionary<GameObject, int> _nativeObjectOriginalLayers = new Dictionary<GameObject, int>();
        private readonly Dictionary<GameObject, int> _nativeObjectAppliedLayers = new Dictionary<GameObject, int>();
        private readonly Dictionary<Renderer, bool> _nativeObjectOriginalEnabled = new Dictionary<Renderer, bool>();
        private readonly Dictionary<Renderer, bool> _nativeObjectAppliedEnabled = new Dictionary<Renderer, bool>();
        private readonly Dictionary<int, Renderer[]> _nativeBgColor1TargetCache = new Dictionary<int, Renderer[]>();
        private readonly List<Material> _nativeBgColor1MaterialScratch = new List<Material>(8);
        private bool _nativeBgColor1TargetsDirty = true;
        private LiveRenderSession _nativeSession;
        private LiveStageRuntimeSource _nativeSource;
        private LiveProjectionAssetLibrary _projectionAssets;
        private LiveProjectedLightingSession _projectedLighting;
        private LiveStageRuntimeActors _projectionActors;
        private LiveStageLightingSession _stageLighting;
        private LiveStageRuntimeBlink _nativeBlink;
        private bool _nativeLasersInitialized;
        private int _nativeLaserCount;
        private readonly List<GameObject> _nativeFlareRoots = new List<GameObject>();
        private readonly List<IDisposable> _nativeRootBindings = new List<IDisposable>();
        private readonly List<LiveStageRuntimeBlink.RootLease> _nativeStageBlinkRoots = new List<LiveStageRuntimeBlink.RootLease>();
        private readonly Dictionary<Renderer, Dictionary<int, Material>> _nativeOriginalSlots =
            new Dictionary<Renderer, Dictionary<int, Material>>();
        private readonly List<GameObject> _nativeLaserRoots = new List<GameObject>();
        private readonly List<IDisposable> _nativeLaserBindings = new List<IDisposable>();
        private readonly Dictionary<Renderer, Dictionary<int, RendererMaterialLease>> _nativeMaterialLeases =
            new Dictionary<Renderer, Dictionary<int, RendererMaterialLease>>();
        private readonly List<Material> _nativeAppTimeMaterials = new List<Material>();
        private readonly Dictionary<PropsManager.PropsStageObjectWork, NativePropBinding> _nativeProps =
            new Dictionary<PropsManager.PropsStageObjectWork, NativePropBinding>();
        private LiveUvScrollLightBinding _nativeLaserUv;
        private readonly List<string> _nativeUnsupportedChannels = new List<string>();
        public IReadOnlyList<string> NativeUnsupportedChannels => _nativeUnsupportedChannels.AsReadOnly();
        private LiveMonitorBinding _nativeLaserMonitor;
        private LiveBgColor2Binding _nativeLaserBg;
        private Gallop.CySpringCollisionComponent[] _nativeEnvironmentCollisions = Array.Empty<Gallop.CySpringCollisionComponent>();
        public IReadOnlyList<Gallop.CySpringCollisionComponent> NativeEnvironmentCollisions => _nativeEnvironmentCollisions;
        public bool HasNativeRendering => _nativeSession != null && !_nativeSession.IsDisposed;
        private sealed class NativePropBinding
        {
            public GameObject Root;
            public IDisposable Source, Collision;
            public UnityLensFlareController[] Flares;
            public WashLightController[] Wash;
            public ProjectorController[] Projectors;
            public LiveStageRuntimeBlink.RootLease[] Blink;
            public Transform[] Transforms;
        }

        // Read-only authored provenance for explicit monitor setup; no inferred movie/capture providers.
        public IReadOnlyList<MovieMaterialController.MovieMaterialInfo> MonitorMaterialInfos =>
            Array.AsReadOnly(_movieMaterialInfos ?? Array.Empty<MovieMaterialController.MovieMaterialInfo>());
        private LiveUvScrollLightBinding _uvScrollLightBinding;
        private LiveMonitorBinding _monitorBinding;
        private readonly Dictionary<Renderer, RendererMaterialLease> _movieMaterialLeases =
            new Dictionary<Renderer, RendererMaterialLease>();
        private readonly HashSet<int> _unboundUvGroups = new HashSet<int>();
        public int UvScrollLightGroupCount => _uvScrollLightBinding?.GroupCount ?? 0;
        public int UvScrollLightTargetCount => _uvScrollLightBinding?.TargetCount ?? 0;
        private LiveBgColor2Binding _bgColor2Binding;
        private readonly Dictionary<int, BlinkLightController> _nativeBlinkColors = new Dictionary<int, BlinkLightController>();
        private readonly Dictionary<int, string> _nativeBlinkNames = new Dictionary<int, string>();
        public int BgColor2BoundTargetCount => _bgColor2Binding?.BoundTargetCount ?? 0;
        public StageObjectUnit[] _stageObjectUnits;
        public Dictionary<string, StageObjectUnit> StageObjectUnitMap = new Dictionary<string, StageObjectUnit>();
        public Dictionary<string, GameObject> StageObjectMap = new Dictionary<string, GameObject>();
        public Dictionary<string, Transform> StageParentMap = new Dictionary<string, Transform>();
        private readonly List<(GameObject prefab, GameObject instance)> _nativeStageInstances = new List<(GameObject, GameObject)>();
        private readonly List<Renderer> _timelineRenderers = new List<Renderer>();
        private readonly List<(Renderer Renderer, int Slot)> _nativeTextureSlots = new List<(Renderer, int)>();
        private LiveTextureRendererTargetIndex _nativeTimelineIndex;
        private readonly Dictionary<int, LiveStageRuntimeTextureTarget> _nativeTextureTargets = new Dictionary<int, LiveStageRuntimeTextureTarget>();
        private readonly Dictionary<int, LiveRendererEnabledTarget> _nativeRendererTargets = new Dictionary<int, LiveRendererEnabledTarget>();
        private LiveTextureRendererTimelineSession _textureRendererSession;
        private readonly List<LiveTextureTargetBinding> _scratchTimelineTextures = new List<LiveTextureTargetBinding>(8);
        private readonly List<int> _scratchTimelineRenderers = new List<int>(16);
        private LiveBillboardTargetIndex _billboardTargets;
        private Transform _billboardCamera;
        private bool _reportedUnboundTimeline;
        public LiveTextureRendererTickResult TextureRendererStatus { get; private set; }

        // Authored base local-TRS of each mapped stage object, captured at InitializeStage BEFORE the
        // timeline first touches it. objectList keys with OffsetValueType==Add are OFFSETS applied on
        // top of this base (localPos = base + offset, rot composed, scale multiplied) — matching the
        // game's CalculateStageTRS. Without it, an object whose base pose is non-origin (e.g. balloon_b,
        // base (0,8.09,1.61)) has its base overwritten by the (0,0,0) offset and teleports to the floor
        // origin, vanishing.
        private readonly Dictionary<string, TransformBaseData> _objectBaseTrs = new Dictionary<string, TransformBaseData>();

        // Blink-light roots (lanterns / kantou / wash / LED / lens-flares) registered during
        // InitializeStage and driven each frame from the timeline (OnUpdateBlinkLight ->
        // UpdateBlinkLight) + Director.TickBlinkLights. Keyed by Animator.StringToHash(root.name)
        // so the timeline group name resolves to its controller.
        private readonly Dictionary<int, BlinkLightController> _blinkLightControllerDictionary = new Dictionary<int, BlinkLightController>();
        // The 3 spotlight3d follow-spot rigs (additive LightAdd1 billboards), indexed to match the timeline's
        // 3 spotlight3dList groups. Spawned inactive; placed/aimed/coloured/activated by UpdateSpotlight3d.
        private readonly List<GameObject> _spotlightRigs = new List<GameObject>();
        private static readonly int IdSpotMulColor0 = Shader.PropertyToID("_MulColor0");
        // Name tokens used to keep a light visible (and register it) when there is no timeline
        // blink data to match against — a diagnostic fallback so the rig isn't fully dark.
        private static readonly string[] BlinkLightTokens = { "lantern", "kantou", "wash", "led", "lens_flare", "lensflare", "blinklight", "blink_light", "penlight" };

        // The transition_box / _star / _horseshoes FX are solid-WHITE shapes (their mesh UVs collapse
        // to a single pure-white texel of tex_env_live10129_000 — verified) meant to be TINTED at
        // runtime via _MulColor0. The game renders them dark NAVY (the stylized starfield backdrop in
        // the "音がでない" gag); they carry no colour track + only a static RendererController, so we
        // tint the instanced material here. Box/horseshoes are the navy backdrop fill; stars a darker
        // navy so they read as silhouettes against it (matches the reference). Tunable.
        private static readonly int IdMulColor0 = Shader.PropertyToID("_MulColor0");
        private static readonly int IdColorPower = Shader.PropertyToID("_ColorPower");
        private static readonly int IdAppTime = Shader.PropertyToID("_AppTime");
        private static readonly Color TransitionTint = new Color(0.10f, 0.13f, 0.27f, 1f);     // box / horseshoes backdrop navy
        // RETUNED 2026-06-20 (user #15): the game's gag-backdrop stars read as a light blue-grey against the
        // navy, not a dark silhouette — the old (0.05,0.07,0.18) was nearly the background colour (too dark).
        private static readonly Color TransitionStarTint = new Color(0.30f, 0.33f, 0.42f, 1f); // light blue-grey stars

        // BgColor1 "BgBL" AMBIENT port (decoded StageController.UpdateBgColor1 RVA 0x49C4860). The background
        // env colour is driven onto the stage every frame: the non-emissive stage renderers get it as
        // _AmbientColor (the game writes _BrightColor/153 to its ambient renderers; UmaViewer's stage shaders use
        // _AmbientColor), and the EMISSIVE blink lights are dimmed by its brightness (StageAmbientScale, read by
        // BlinkLightController) so the whole stage darkens in dark sections (dizzy gag: BgBL lum 0.13 -> stage
        // near-black, only the spotlit char stays lit) and tints with the festival mood otherwise.
        private static readonly int IdAmbientColor = Shader.PropertyToID("_AmbientColor");
        private List<Renderer> _stageAmbientRenderers;
        // Emissive dim = saturate(BgBL_lum / ref). 🔧 ref 0.7 = the typical festival BgBL brightness, so festival
        // LEDs read ~full (the validated look) while the dark gag (lum 0.13) dims them to ~0.19. Calibrated to
        // D:/ppap/frames (festival pops preserved + dark-gag stage darkened). Read by BlinkLightController.Update.
        // 🔧 RECALIBRATED 0.7 → 0.22 (2026-06-25) for the BgBL `× power` ambient fix: the ambient lum is now the
        // authentic ×0.32-dimmed value (~0.22 at festival) instead of the raw colour (~0.7), so the emission-dim
        // reference must drop to ~the festival ×power lum to keep festival LEDs popping (scale≈1) while the dark gag
        // (even lower lum) still dims. Live-tunable static; calibrate to D:/ppap/frames.
        public static float AmbientEmissionRef = 0.22f;
        public static float StageAmbientScale = 1f;

        private Gallop.Cyalume.CyalumeControllerBase[] _crowdControllers;

        private void InitializeCrowdControllers()
        {
            if (_nativeRequested || _crowdControllers != null) return;
            var controllers = GetComponentsInChildren<Gallop.Cyalume.CyalumeControllerBase>(true);
            if (controllers.Length == 0) return;
            _crowdControllers = controllers;
            foreach (var controller in controllers)
            {
                bool hasMob = false;
                foreach (var renderer in controller.GetComponentsInChildren<Renderer>(true))
                {
                    var material = renderer.sharedMaterial;
                    if (material != null && material.shader != null
                        && material.shader.name == "Gallop/3D/Live/Cyalume/MobShadow") hasMob = true;
                }
                controller.InitializeCrowdGroupMatrices(hasMob, controller.isActiveAndEnabled);
            }
        }

        private void UpdateMobControl(ref MobCyalumeUpdateInfo info)
        {
            if (_nativeRequested) { _nativeCrowd?.ApplyMobControl(ref info); return; }
            InitializeCrowdControllers();
            if (_crowdControllers == null) return;
            foreach (var controller in _crowdControllers)
                if (controller != null) controller.ApplyMobControl(ref info);
        }

        private void UpdateCyalumeControl(ref MobCyalumeUpdateInfo info)
        {
            if (_nativeRequested) { _nativeCrowd?.ApplyCyalumeControl(ref info); return; }
            InitializeCrowdControllers();
            if (_crowdControllers == null) return;
            foreach (var controller in _crowdControllers)
                if (controller != null) controller.ApplyCyalumeControl(ref info);
        }

        private void FlushCrowdControl()
        {
            if (_nativeRequested) { _nativeCrowd?.FlushGroupMatrices(); return; }
            InitializeCrowdControllers();
            if (_crowdControllers == null) return;
            foreach (var controller in _crowdControllers)
            {
                if (controller == null) continue;
                controller.SetCyalumeGroupMatricesEnabled(controller.isActiveAndEnabled);
                controller.FlushCrowdGroupMatrices();
            }
        }

        private void Awake()
        {
            _nativeRequested = Director.instance != null && Director.instance.NativeRenderingRequested;
            if (_nativeRequested) Director.instance.RegisterNativeShaderRoot(gameObject);
            InitializeStage();
            InitializeRendererTimeline();
            if (Director.instance)
            {
                Director.instance._stageController = this;
                Director.instance._liveTimelineControl.OnUpdateTransform += UpdateTransform;
                Director.instance._liveTimelineControl.OnUpdateObject += UpdateObject;
                Director.instance._liveTimelineControl.OnUpdateAnimation += UpdateAnimation;
                Director.instance._liveTimelineControl.OnUpdateBillboard += UpdateBillboard;
                Director.instance._liveTimelineControl.OnUpdateBlinkLight += UpdateBlinkLight;
                Director.instance._liveTimelineControl.OnUpdateMobControl += UpdateMobControl;
                Director.instance._liveTimelineControl.OnUpdateCyalumeControl += UpdateCyalumeControl;
                Director.instance._liveTimelineControl.OnCrowdControlUpdated += FlushCrowdControl;
                Director.instance._liveTimelineControl.OnUpdateUVScrollLight += UpdateUVScrollLight;
                Director.instance._liveTimelineControl.OnUpdateMonitorControl += UpdateMonitorControl;
                Director.instance._liveTimelineControl.OnUpdateSpotlight3d += UpdateSpotlight3d;
                Director.instance._liveTimelineControl.OnUpdateBgColorAmbient += SetStageAmbientColor;
                Director.instance._liveTimelineControl.OnUpdateBgColor1 += UpdateNativeBgColor1;
                Director.instance._liveTimelineControl.OnBgColor2FrameStarted += BeginBgColor2Frame;
                Director.instance._liveTimelineControl.OnUpdateBgColor2 += UpdateBgColor2;
                Director.instance._liveTimelineControl.OnBgColor2FrameEnded += EndBgColor2Frame;
                Director.instance._liveTimelineControl.BgColor2BlinkColorLookup = TryGetBlinkLightContainerColor;
            }
        }

        private void OnDestroy()
        {
            DisposeNativeRendering();
            _textureRendererSession?.Dispose();
            _textureRendererSession = null;
            _billboardTargets?.Clear(); _billboardTargets = null;
            _billboardCamera = null;
            _monitorBinding?.Dispose(); _monitorBinding = null;
            foreach (var lease in _movieMaterialLeases.Values) lease.Dispose();
            _movieMaterialLeases.Clear();
            _uvScrollLightBinding?.Dispose(); _uvScrollLightBinding = null;
            _bgColor2Binding?.Dispose(); _bgColor2Binding = null;
            if (_crowdControllers != null)
                foreach (var controller in _crowdControllers)
                    if (controller != null) controller.ResetCrowdGroupMatrices();
            if (Director.instance)
            {
                Director.instance._liveTimelineControl.OnUpdateTransform -= UpdateTransform;
                Director.instance._liveTimelineControl.OnUpdateObject -= UpdateObject;
                Director.instance._liveTimelineControl.OnUpdateAnimation -= UpdateAnimation;
                Director.instance._liveTimelineControl.OnUpdateBillboard -= UpdateBillboard;
                Director.instance._liveTimelineControl.OnUpdateBlinkLight -= UpdateBlinkLight;
                Director.instance._liveTimelineControl.OnUpdateMobControl -= UpdateMobControl;
                Director.instance._liveTimelineControl.OnUpdateCyalumeControl -= UpdateCyalumeControl;
                Director.instance._liveTimelineControl.OnCrowdControlUpdated -= FlushCrowdControl;
                Director.instance._liveTimelineControl.OnUpdateUVScrollLight -= UpdateUVScrollLight;
                Director.instance._liveTimelineControl.OnUpdateMonitorControl -= UpdateMonitorControl;
                Director.instance._liveTimelineControl.OnUpdateSpotlight3d -= UpdateSpotlight3d;
                Director.instance._liveTimelineControl.OnUpdateBgColorAmbient -= SetStageAmbientColor;
                Director.instance._liveTimelineControl.OnUpdateBgColor1 -= UpdateNativeBgColor1;
                Director.instance._liveTimelineControl.OnBgColor2FrameStarted -= BeginBgColor2Frame;
                Director.instance._liveTimelineControl.OnUpdateBgColor2 -= UpdateBgColor2;
                Director.instance._liveTimelineControl.OnBgColor2FrameEnded -= EndBgColor2Frame;
                if (Director.instance._liveTimelineControl.BgColor2BlinkColorLookup == TryGetBlinkLightContainerColor)
                    Director.instance._liveTimelineControl.BgColor2BlinkColorLookup = null;
            }
        }

        // Decoded BgColor1 ambient branch (StageController.UpdateBgColor1, RVA 0x49C4860): write the background
        // env colour to every stage ambient renderer's _AmbientColor (via a merged MPB so it doesn't clobber the
        // blink/transition blocks), and set StageAmbientScale = saturate(lum/ref) so BlinkLightController dims the
        // emissive lights in dark sections. Lazily collects the ambient renderers on first call (the stage is
        // built in Awake before the first BgColor key fires).
        private void SetStageAmbientColor(Color c)
        {
            // The legacy ambient/emission compensation is not a native material channel.
            // Native BgColor1/global-light ownership remains with the timeline's real consumer.
            if (_nativeRequested) return;
            if (_stageAmbientRenderers == null)
            {
                _stageAmbientRenderers = new List<Renderer>();
                foreach (var r in GetComponentsInChildren<Renderer>(true))
                {
                    if (r == null) continue;
                    var m = r.sharedMaterial;
                    // non-emissive stage surfaces (floor/structures/globes) read _AmbientColor; the LightBlink
                    // emissive sprites don't (they're dimmed via StageAmbientScale instead). Exclude characters
                    // (not under StageController) and the transition gag meshes (driven by _MulColor0).
                    if (m != null && m.HasProperty(IdAmbientColor) && m.shader != null
                        && m.shader.name.Contains("Stage") && !r.name.StartsWith("transition_"))
                    {
                        _stageAmbientRenderers.Add(r);
                    }
                }
            }
            var mpb = new MaterialPropertyBlock();
            for (int i = 0; i < _stageAmbientRenderers.Count; i++)
            {
                var r = _stageAmbientRenderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(mpb);
                mpb.SetColor(IdAmbientColor, c);
                r.SetPropertyBlock(mpb);
            }
            float lum = 0.2125f * c.r + 0.7154f * c.g + 0.0721f * c.b;
            StageAmbientScale = Mathf.Clamp01(lum / AmbientEmissionRef);
        }

        private Renderer[] GetNativeBgColor1Renderers(int hash)
        {
            if (_nativeBgColor1TargetsDirty)
            {
                _nativeBgColor1TargetCache.Clear();
                _nativeBgColor1TargetsDirty = false;
            }
            if (_nativeBgColor1TargetCache.TryGetValue(hash, out var cached)) return cached;
            var seen = new HashSet<Renderer>();
            var list = new List<Renderer>();
            if (_nativePrefabTransformGroups.TryGetValue(hash, out var children))
                for (int i = 0; i < children.Count; i++)
                {
                    var node = children[i];
                    if (node == null) continue;
                    var r = _nativeTransformRenderers.TryGetValue(node, out var tr) ? tr : node.GetComponent<Renderer>();
                    if (r != null && seen.Add(r)) list.Add(r);
                }
            if (_nativeStageTransforms.TryGetValue(hash, out var stageNodes))
                for (int i = 0; i < stageNodes.Count; i++)
                {
                    var node = stageNodes[i];
                    if (node == null) continue;
                    var r = _nativeTransformRenderers.TryGetValue(node, out var tr) ? tr : node.GetComponent<Renderer>();
                    if (r != null && seen.Add(r)) list.Add(r);
                }
            cached = list.Count == 0 ? Array.Empty<Renderer>() : list.ToArray();
            _nativeBgColor1TargetCache[hash] = cached;
            return cached;
        }

        private void UpdateNativeBgColor1(ref BgColor1UpdateInfo info)
        {
            if (!_nativeRequested || _nativeSession == null) return;
            if (_nativeAmbient?.Apply(ref info) == true)
            {
                _nativeCrowd?.SetAmbientColor((Color)_nativeAmbient.Ambient);
                return;
            }
            if (LiveNativeCharacterShadowOwner.TrySelectFlags(info, out _)) return; // Director owns the actual actor R/L shadow arrays.
            if (LiveCharacterColor.TryGetFlags(info.TimelineNameHash, 0, out _)) return; // Director's real actor consumer owns this branch.
            var renderers = GetNativeBgColor1Renderers(info.TimelineNameHash);
            for (int r = 0; r < renderers.Length; r++)
            {
                var renderer = renderers[r]; if (renderer == null) continue;
                if (_nativeParticleBlocks.TryGetValue(renderer, out var block))
                {
                    renderer.GetPropertyBlock(block);
                    block.SetColor(IdMulColor0, info.color); block.SetFloat(IdColorPower, info.colorPower); renderer.SetPropertyBlock(block);
                }
                else
                {
                    _nativeBgColor1MaterialScratch.Clear();
                    renderer.GetSharedMaterials(_nativeBgColor1MaterialScratch);
                    int slotCount = _nativeBgColor1MaterialScratch.Count;
                    for (int i = 0; i < slotCount; i++)
                    {
                        if (_nativeBgColor1MaterialScratch[i] == null) continue;
                        var lease = NativeMaterial(renderer, i);
                        var mat = lease.Material;
                        if (mat.HasProperty(IdMulColor0)) mat.SetColor(IdMulColor0, info.color);
                        if (mat.HasProperty(IdColorPower)) mat.SetFloat(IdColorPower, info.colorPower);
                    }
                    _nativeBgColor1MaterialScratch.Clear();
                }
            }
        }

        public void InitializeStage()
        {
            if (_stageInitialized) return;
            _stageInitialized = true;
            if (_nativeRequested)
            {
                // Ordinary startup defers construction until the render session can supply
                // native quality, exact source identity and the shared asset/material owners.
                // In particular, Awake must not hide/retint an imported native hierarchy.
                _billboardCamera = Director.instance != null ? Director.instance.MainCameraTransform : null;
                _billboardTargets = new LiveBillboardTargetIndex(_billboardCamera);
                _animationTargets = new LiveAnimationTargetIndex(_animationObjects?.Length ?? 0);
                return;
            }
            _billboardTargets?.Clear();
            _billboardCamera = Director.instance != null ? Director.instance.MainCameraTransform : null;
            _billboardTargets = new LiveBillboardTargetIndex(_billboardCamera);
            _animationTargets = new LiveAnimationTargetIndex(_animationObjects?.Length ?? 0);
            _unresolvedAnimationLabels.Clear();
            _monitorBinding?.Dispose(); _monitorBinding = null;
            foreach (var lease in _movieMaterialLeases.Values) lease.Dispose();
            _movieMaterialLeases.Clear();
            if (Director.instance?._liveTimelineControl != null)
                _monitorBinding = new LiveMonitorBinding(_movieMaterialInfos, Director.instance._liveTimelineControl.MonitorSources,
                    message => Debug.LogWarning("[Monitor] " + message));
            _uvScrollLightBinding?.Dispose();
            _unboundUvGroups.Clear();
            _uvScrollLightBinding = new LiveUvScrollLightBinding(_uvScrollLightMaterials,
                message => Debug.LogWarning("[UVScrollLight] " + message));
            _bgColor2Binding?.Dispose();
            _bgColor2Binding = new LiveBgColor2Binding(_washLightMaterials, _footLightMaterials, _laserMaterials,
                message => Debug.LogWarning("[BgColor2] " + message));
            _nativeBlinkColors.Clear(); _nativeBlinkNames.Clear();
            // Names of the timeline's blink-light groups. Stage objects matching these stay
            // visible (and get a pulse driver) instead of being blanket-hidden with the rest
            // of the "light" rig. The cutt is loaded before the stage in Director.Initialize,
            // so the timeline data is available here.
            var blinkNames = new HashSet<string>();
            var data = Director.instance ? Director.instance._liveTimelineControl?.data : null;
            if (data != null && data.worksheetList != null && data.worksheetList.Count > 0)
            {
                var sheet = Director.instance._liveTimelineControl.CurrentWorksheet;
                if (sheet != null && sheet.blinkLightList != null)
                {
                    foreach (var g in sheet.blinkLightList)
                    {
                        if (g != null && !string.IsNullOrEmpty(g.name))
                        {
                            blinkNames.Add(g.name);
                        }
                    }
                }
            }
            bool useTokenFallback = blinkNames.Count == 0;

            var blinkRoots = new List<GameObject>();
            // Collect the 3D follow-spot controllers (pfb_env_live_cmn_spotlight3d_controller000) so their
            // never-spawned rigs get instantiated after the hide pass (spawned INACTIVE — see InstantiateSpotlightRig).
            var spotlightControllers = new List<GameObject>();

            foreach (GameObject stage_part in _stageObjects)
            {
                var instance = Instantiate(stage_part, transform);
                _nativeStageInstances.Add((stage_part, instance));
                RegisterAnimationTargets(stage_part, instance);
                // Capture the native active hierarchy before the older light-hide pass mutates it.
                _billboardTargets.RegisterStagePrefab(stage_part, instance);
                foreach (var controller in instance.GetComponentsInChildren<BillboardController>())
                    _billboardTargets.RegisterNamed(controller);
                var all = instance.GetComponentsInChildren<Transform>(true);

                // Pass 1: find blink-light roots and protect their whole subtree from the hide.
                var protectedSet = new HashSet<Transform>();
                // Material identity, not a light-name token, proves these authored objects are driven.
                _bgColor2Binding.Capture(instance, protectedSet);
                _uvScrollLightBinding.Capture(instance, protectedSet);
                _monitorBinding?.Capture(instance, protectedSet);
                foreach (var child in all)
                {
                    var cleaned = child.name.Replace("(Clone)", "");
                    if (IsBlinkRootName(cleaned, blinkNames, useTokenFallback))
                    {
                        blinkRoots.Add(child.gameObject);
                        foreach (var t in child.GetComponentsInChildren<Transform>(true))
                        {
                            protectedSet.Add(t);
                        }
                    }
                }

                // Pass 2: hide remaining "light" objects, map the rest.
                foreach (var child in all)
                {
                    var tmp_name = child.name.Replace("(Clone)", "");
                    // SPIKE: the 3D follow-spot controller's name contains "light" (spot*light*) so the filter
                    // below would hide it — but it's an AssetHolder whose rigs we WANT to spawn. Keep it active
                    // and remember it; its rigs are instantiated after this loop.
                    if (tmp_name.Contains("spotlight3d_controller"))
                    {
                        spotlightControllers.Add(child.gameObject);
                    }
                    else if (child.name.Contains("uv_light") || child.name.Contains("uv_neon"))
                    {
                        // UV-scroll neon (pfb_env_live10129_uv_light_* + uv_neon_* children, material
                        // mtl_env_live10129_uv_light000): their parent name contains "light" so the filter
                        // below would hide them — but they ARE driven now (UVScrollLight channel ->
                        // UVScrollLightController). Keep active so they render the scrolling additive neon.
                    }
                    else if (child.name.Contains("light") && !protectedSet.Contains(child))
                    {
                        // Undriven light objects still block the view, so keep hiding them
                        // until per-object light parsing exists (wash/foot/spot).
                        child.gameObject.SetActive(false);
                        continue;
                    }
                    // Transition FX (box/star/horseshoes): tint the solid-white swatch to navy (see the
                    // field comment). Stars get the darker silhouette navy; box/horseshoes the backdrop navy.
                    if (tmp_name.StartsWith("transition_"))
                    {
                        Color tint = tmp_name.StartsWith("transition_star") ? TransitionStarTint : TransitionTint;
                        var rend = child.GetComponent<Renderer>();
                        if (rend != null)
                        {
                            var mat = rend.material; // instanced copy; never the shared bundle material
                            if (mat != null && mat.HasProperty(IdMulColor0))
                            {
                                mat.SetColor(IdMulColor0, tint);
                            }
                        }
                    }
                    if (!StageObjectMap.ContainsKey(tmp_name))
                    {
                        StageObjectMap.Add(tmp_name, child.gameObject);
                        StageParentMap.TryAdd(tmp_name, child.gameObject.transform.parent);
                        // Snapshot the authored local pose for OffsetValueType==Add objects (see field doc).
                        _objectBaseTrs[tmp_name] = new TransformBaseData
                        {
                            position = child.localPosition,
                            rotation = child.localRotation,
                            scale = child.localScale
                        };
                    }
                }
            }

            _bgColor2Binding.Bind();
            // October0x4DAA700 initializes movie templates after the light templates and
            // BEFORE UV controllers borrow the resulting renderer instances.
            _monitorBinding?.Bind(BorrowStageMaterial, InitializeMovieMaterial);
            _uvScrollLightBinding.Bind(BorrowStageMaterial, retainSharedLeases: true);
            // Register the blink roots so the timeline can drive them by name hash.
            if (blinkRoots.Count > 0)
            {
                AddBlinkLightRootObjectArray(0, blinkRoots.ToArray(), "");
                Debug.Log($"[BlinkLight] registered {_blinkLightControllerDictionary.Count} blink-light controllers from {blinkRoots.Count} roots (timeline groups: {blinkNames.Count}).");
            }

            // SPIKE: spawn the 3D follow-spot rigs (the reference's diagonal-beam candidate).
            foreach (var ctrl in spotlightControllers)
            {
                InstantiateSpotlightRig(ctrl);
            }
            if (spotlightControllers.Count > 0)
            {
                Debug.Log($"[Spotlight3D] spike: instantiated rigs for {spotlightControllers.Count} controller(s).");
            }

            // Lens flares: the LED rig's CustomLensFlare/UnityLensFlareController render the legacy
            // flare009_02 as large translucent OVALS. Near the camera in close-ups they read as a stray
            // "weird oval" and (compounded by bloom) wash the frame — user-reported. Our reconstructed flare
            // is NOT the game's subtle flare, and the LED glow is already supplied by LiveBloom. Disable the
            // flare meshes (the controllers stay for colour binding; a hidden mesh is a harmless no-op).
            // Reversible: re-enable here once an authentic, scaled flare is ported.
            //
            // EXEMPTION: the timeline-driven sparkle pfb_env_live10129_blinklight_lens_flare_000 is the
            // authentic 4-pointed STAR "blink" (shader Gallop/3D/Bg/LensFlare; song-1083 objectList drives it
            // renderEnable f1264->f1301 + a scale POP 0->0.5->0 at f1264/1277/1297, pos (1.95,5.3,8.35)). It is
            // owned by the objectList channel (active only ~0.6s, scale 0 otherwise), so it can never linger as a
            // wash — but objectList.SetActive(true) can't revive a disabled MeshRenderer, so the blanket disable
            // here was hiding the star. Keep it (distinguished from the static flare009 ovals by the decoded
            // blinklight_lens_flare token), disable the rest.
            int flaresDisabled = 0;
            int sparklesKept = 0;
            foreach (var mr in GetComponentsInChildren<MeshRenderer>(true))
            {
                if (mr == null || !mr.gameObject.name.ToLower().Contains("flare"))
                {
                    continue;
                }
                if (IsTimelineDrivenSparkle(mr.transform))
                {
                    sparklesKept++;
                    continue;
                }
                mr.enabled = false;
                flaresDisabled++;
            }
            if (flaresDisabled > 0 || sparklesKept > 0)
            {
                Debug.Log($"[LensFlare] disabled {flaresDisabled} flare meshes (over-bright legacy ovals); kept {sparklesKept} timeline-driven sparkle mesh(es).");
            }

            foreach (var unit in _stageObjectUnits)
            {
                if (!StageObjectUnitMap.ContainsKey(unit.UnitName))
                {
                    StageObjectUnitMap.Add(unit.UnitName, unit);
                }
            }
        }

        public void BindNativeReflections(ILiveStageRuntimeReflectionSink sink)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            if (ReferenceEquals(_nativeReflections, sink)) return;
            if (_nativeReflections != null) throw new InvalidOperationException("Stage already has a native reflection owner.");
            var added = new List<GameObject>();
            try
            {
                foreach (var root in _nativeReflectionRoots)
                    if (root.Root != null) { sink.AddRoot(root.Root, root.Source); added.Add(root.Root); }
                _nativeReflections = sink;
            }
            catch { for (int i = added.Count - 1; i >= 0; i--) sink.RemoveRoot(added[i]); throw; }
        }
        public void DetachNativeReflections(ILiveStageRuntimeReflectionSink sink)
        {
            if (!ReferenceEquals(_nativeReflections, sink) || sink == null) return;
            _nativeReflections = null;
            for (int i = _nativeReflectionRoots.Count - 1; i >= 0; i--)
                if (_nativeReflectionRoots[i].Root != null) sink.RemoveRoot(_nativeReflectionRoots[i].Root);
        }
        private void AddNativeReflectionRoot(GameObject root, LiveResourceLocation source)
        {
            if (_nativeReflectionRoots.Any(value => value.Root == root)) return;
            _nativeReflections?.AddRoot(root, source);
            _nativeReflectionRoots.Add((root, source));
        }
        public void ValidateNativeReflectionOwner()
        {
            if (_nativeSession == null || _nativeSource == null || _nativeReflections != null) return;
            foreach (var root in _nativeReflectionRoots)
            {
                int kinds = _nativeSource.ReflectionKinds(root.Source);
                if ((kinds & 6) != 0 || (kinds & 1) != 0 && _nativeSession.Quality.LiveFlags.IsReflection)
                    throw new InvalidOperationException("Native reflection/water/FOV owner is required for authored root " + root.Source.CatalogKey);
            }
        }
        private void RemoveNativeReflectionRoot(GameObject root)
        {
            int index = _nativeReflectionRoots.FindIndex(value => value.Root == root);
            if (index < 0) return;
            _nativeReflectionRoots.RemoveAt(index); _nativeReflections?.RemoveRoot(root);
        }
        public void ApplyEnvironmentMirror(ref EnvironmentMirrorUpdateInfo info)
        {
            if (!info.isValid) return;
            if (_nativeReflections == null) { ValidateNativeReflectionOwner(); return; }
            _nativeReflections.ApplyEnvironmentMirror(ref info);
        }
        public void ApplyEnvironmentWater(ref EnvironmentWaterReflectionUpdateInfo info)
        {
            if (!info.isValid) return;
            if (_nativeReflections == null) { ValidateNativeReflectionOwner(); return; }
            _nativeReflections.ApplyEnvironmentWater(ref info);
        }
        public void ApplyEnvironmentFovShift(ref EnvironmentStageFovShiftUpdateInfo info)
        {
            if (!info.IsValid) return;
            if (_nativeReflections == null) { ValidateNativeReflectionOwner(); return; }
            _nativeReflections.ApplyEnvironmentFovShift(ref info);
        }

        public bool OwnsNativeRendering(LiveRenderSession session) => session != null && ReferenceEquals(_nativeSession, session);

        private static readonly LiveNativeEffectShaderLibrary NativeEffectShaders = new LiveNativeEffectShaderLibrary();

        public static Shader ResolveNativeShader(Shader source)
        {
            if (source == null) throw new InvalidOperationException("Native stage material has no authored shader.");
            if (LiveMonitorShaders.TryResolve(source.name, out var monitor)) return monitor;
            if (LiveNativeReflectionShaderLibrary.TryResolve(source.name, out var reflection)) return reflection;
            var projected = NativeProjectedShaderLibrary.Resolve(source.name);
            if (projected != null) return projected;
            // Stage ParticleController prefabs (e.g. Gallop/3D/Live/Particle/Flicker and
            // Cygames/Effect/*) use the pinned exact native effect shader ports.
            if (NativeEffectShaders.TryResolveByName(source.name, out var effect)) return effect;
            // The ordinary stage family owner supplies real production source shaders.
            // A missing family is a linkage error, never a native-bytecode/blank fallback.
            return LiveStageSourceShaderLibrary.Require(source);
        }

        private static void TranslateNativeMaterial(Material material)
        {
            if (material == null) throw new ArgumentNullException(nameof(material));
            int queue = material.renderQueue;
            material.shader = ResolveNativeShader(material.shader);
            material.renderQueue = queue;
        }

        public void AttachNativeRendering(LiveRenderSession session, LiveResourceLocation controllerPrefabSource)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            if (session.IsDisposed) throw new ObjectDisposedException(nameof(session));
            if (_nativeSession != null)
            {
                if (ReferenceEquals(_nativeSession, session)) return;
                throw new InvalidOperationException("The stage already has a different native rendering owner.");
            }
            if (!_nativeRequested)
                throw new InvalidOperationException("Set Director.NativeRenderingRequested before instantiating the stage; legacy Awake already changed it.");
            var director = Director.instance;
            if (director == null || director._liveTimelineControl == null)
                throw new InvalidOperationException("Native stage requires its loaded Director/timeline.");
            _nativeSession = session;
            try
            {
                // Native Director.Start builds RandomTable<float> first, then Blink10x64;
                // no intervening native laser/controller construction may consume this stream.
                _nativeBlink = new LiveStageRuntimeBlink(TranslateNativeMaterial, director._liveTimelineControl.CameraBackgroundPaletteLookup);
                _nativeSource = new LiveStageRuntimeSource(UmaViewerMain.Instance.AbList, session.Assets, controllerPrefabSource);
                var crowdContext = LiveNativeCrowdContext.FromSettings(director.ResourcePlan.Settings,
                    director._liveTimelineControl.SheetSelection, director.NativeActors.Select(actor =>
                        new LivePerformer(actor.Plan.Context.CharacterId, actor.Plan.Models.Select(model => model.DressId))).ToArray());
                _nativeCrowd = new LiveNativeCrowdSession(session, controllerPrefabSource,
                    () => director.NativeCrowdProfile ?? LiveNativeCrowdProfile.ReadForPlayback(Config.Instance.MainPath),
                    director.live.MusicId, crowdContext.ScorePhases, crowdContext.TextureOverrides);
                _washLightMaterials = _nativeSource.Wash; _laserMaterials = _nativeSource.Laser;
                _footLightMaterials = _nativeSource.Foot; _uvScrollLightMaterials = _nativeSource.Uv;
                _neonMaterialInfos = _nativeSource.Neon; _movieMaterialInfos = _nativeSource.Movies;
                _appTimeMaterialArray = _nativeSource.AppTime;
                _animationObjects = _nativeSource.AnimationObjects; _stageObjectUnits = _nativeSource.Units;
                _animationTargets = new LiveAnimationTargetIndex(_animationObjects.Length);
                _laserObjects = _nativeSource.LaserObjects.Select(value => value?.Asset).ToArray();
                _bgColor2Binding = new LiveBgColor2Binding(_washLightMaterials, _footLightMaterials,
                    _laserMaterials, null, _neonMaterialInfos);
                _monitorBinding = new LiveMonitorBinding(_movieMaterialInfos, director._liveTimelineControl.MonitorSources,
                    message => throw new InvalidOperationException("Native stage monitor: " + message));
                _uvScrollLightBinding = new LiveUvScrollLightBinding(_uvScrollLightMaterials,
                    message => throw new InvalidOperationException("Native stage UV: " + message));
                _projectionAssets = LiveProjectionAssetLibrary.Load(director.live.AuthoredSettings, session.Assets);
                _projectionActors = new LiveStageRuntimeActors(director.NativeActors);
                _projectedLighting = new LiveProjectedLightingSession(_projectionAssets,
                    _projectionActors, session.Movies, session.Quality.LiveFlags.IsProjector,
                    TryGetBlinkLightContainerColor);
                // Wash.Initialize0x4E0F837..877 and Laser ray controllers use native CHAR,
                // Character3D_NotReflect, Character3D_0 and Character3D_1 culling masks.
                _stageLighting = new LiveStageLightingSession(session.Layers.GraphicMask(1, 14, 15, 16));
                _nativeStageInstances.Clear(); _timelineRenderers.Clear();
                StageObjectMap.Clear(); StageParentMap.Clear(); _objectBaseTrs.Clear(); StageObjectUnitMap.Clear();
                var selectedStageObjects = _nativeSource.SelectStageObjects(NativeStageObjectSelections, UnityEngine.Random.Range);
                // Preserve authored absent ordinals. _nativeStageInstances also receives nested
                // mirror-scan roots later; it is not the native StageObjectInfo root array.
                _nativePauseStageRoots = new GameObject[selectedStageObjects.Count];
                for (int stageIndex = 0; stageIndex < selectedStageObjects.Count; stageIndex++)
                {
                    var prefab = selectedStageObjects[stageIndex];
                    if (prefab == null) continue;
                    var instance = Instantiate(prefab.Asset, transform, false);
                    instance.name = prefab.Name;
                    _nativePauseStageRoots[stageIndex] = instance;
                    _nativeStageInstances.Add((prefab.Asset, instance));
                    director.RegisterNativeShaderRoot(instance);
                    _nativePrefabRecords.Add(instance, prefab);
                    _nativeCrowd.AddRoot(instance, prefab.Source);
                    if (_nativeSpotlightAssets == null && prefab.Name.IndexOf("_spotlight3d_controller", StringComparison.Ordinal) >= 0
                        && _nativeSource.AssetHolderEntries(prefab).Count != 0) _nativeSpotlightAssets = prefab;
                    _nativeRootBindings.Add(session.FlareData.BindRoot(instance, prefab.Source));
                    _nativeFlareRoots.Add(instance);
                    CaptureNativeSlots(instance);
                    // Stage.Initialize0x4DAAF98..AFDB changes only native Default to BG.
                    // Authored transparent/no-reflect/other layers are not blanket reassigned.
                    int defaultLayer = session.Layers.ResolveGraphicLayer(0), backgroundLayer = session.Layers.ResolveGraphicLayer(2);
                    foreach (var node in instance.GetComponentsInChildren<Transform>(true))
                        if (node.gameObject.layer == defaultLayer) node.gameObject.layer = backgroundLayer;
                    session.Flares.AddRoot(instance);
                    _bgColor2Binding.Capture(instance, null);
                    _monitorBinding.Capture(instance, null);
                    _uvScrollLightBinding.Capture(instance, null);
                    RegisterAnimationTargets(prefab.Asset, instance);
                    _billboardTargets.RegisterStagePrefab(prefab.Asset, instance);
                    foreach (var controller in instance.GetComponentsInChildren<BillboardController>(true))
                        _billboardTargets.RegisterNamed(controller);
                    MapNativeStageRoot(instance);
                    int prefabHash = LiveBgColor2Evaluator.NameHash(prefab.Name);
                    if (!_nativePrefabTransformGroups.TryGetValue(prefabHash, out var nativeChildren))
                        _nativePrefabTransformGroups.Add(prefabHash, nativeChildren = new List<Transform>());
                    nativeChildren.AddRange(instance.GetComponentsInChildren<Transform>(true));
                    _nativeBgColor1TargetsDirty = true;
                    _nativePrefabRootRenderers[prefabHash] = instance.GetComponentsInChildren<Renderer>(true);
                    // Exact authored prefab role, never a descendant-name "wash/led" heuristic.
                    if (prefab.Blink || prefab.Beam)
                    {
                        var binding = _nativeBlink.AddRoot(prefab.Ordinal, instance, prefab.Name, "", prefab.Beam);
                        if (binding != null) _nativeStageBlinkRoots.Add(binding);
                    }
                    // Source binding precedes flare registration; the imported controller state
                    // is retained before Blink takes its explicit color ownership above.
                }
                CreateNativeMirrorScans();
                // Native StartStageObject0x4DB2174/261A/2830 captures these collections
                // after nested mirror creation, before later laser/spotlight/props/EFFECT roots.
                InitializeNativePause(director);
                foreach (var unit in _stageObjectUnits ?? Array.Empty<StageObjectUnit>())
                    if (unit != null && unit.UnitName != null && !StageObjectUnitMap.ContainsKey(unit.UnitName)) StageObjectUnitMap.Add(unit.UnitName, unit);
                // StageInitialize0x4DAAD29..4DAAF93. Capture all authored names BEFORE
                // any template can rename a slot; all later consumers borrow these leases.
                _bgColor2Binding.BindNative(TranslateNativeMaterial);
                _monitorBinding.Bind(BorrowStageMaterial, InitializeNativeMovieMaterial);
                TranslateNativeSlots(_nativeStageInstances.Select(pair => pair.instance));
                _bgColor2Binding.CompleteNativeBinding();
                // UV GetMaterialArray runs after movie template writes, using current names.
                _uvScrollLightBinding.Dispose();
                _uvScrollLightBinding = new LiveUvScrollLightBinding(_uvScrollLightMaterials,
                    message => throw new InvalidOperationException("Native stage UV: " + message));
                foreach (var pair in _nativeStageInstances) _uvScrollLightBinding.Capture(pair.instance, null);
                _uvScrollLightBinding.Bind(BorrowStageMaterial, retainSharedLeases: true);
                foreach (var pair in _nativeStageInstances)
                {
                    _stageLighting.AddRoot(pair.instance);
                    _projectedLighting.AddRoot(pair.instance);
                    AddNativeReflectionRoot(pair.instance, _nativePrefabRecords[pair.instance].Source);
                }
                _nativeBlink.SetupWashLightParams();
                _nativeAmbient = new LiveStageRuntimeAmbient(GetComponent<ShaderParam.ShaderParamController>(),
                    _nativeOriginalSlots.Keys, TranslateNativeMaterial, director.NativeShaderGlobals);
                _nativeEnvironmentCollisions = _nativeStageInstances.SelectMany(pair =>
                    pair.instance.GetComponentsInChildren<Gallop.CySpringCollisionComponent>(true)).Distinct().ToArray();
                SetupNativeLasers(director._liveTimelineControl.CurrentWorksheet);
                _nativeSpotlights = new LiveStageRuntimeSpotlights(director.NativeActors.Count,
                    session.Layers.ResolveGraphicLayer(2), ResolveNativeSpotlightPrefab,
                    index => (uint)index < (uint)director.NativeActors.Count ? director.NativeActors[index]?.transform : null,
                    ResolveNativeSpotlightCamera, BindNativeSpotlightRoot, RemoveNativeSpotlightRoot, TranslateNativeMaterial);
                _nativeSpotlights.Initialize(director._liveTimelineControl.data?.worksheetList, director._liveTimelineControl.PlayMode);
                foreach (var camera in session.RenderCameras) _projectedLighting.BindCamera(camera);
                _textureRendererSession?.Dispose(); InitializeRendererTimeline();
                BindBillboardCamera(session.MainCamera != null ? session.MainCamera.transform : null);
            }
            catch { DisposeNativeRendering(); throw; }
        }

        private void InitializeNativePause(Director director)
        {
            if (!_nativeRequested || _disposingNative || _nativePause != null || _nativePauseStageRoots == null)
                throw new InvalidOperationException("Native stage pause must be initialized once from the admitted stage-root array.");
            var globals = director != null ? director.NativeShaderGlobals : null;
            if (director == null) throw new InvalidOperationException("Native stage pause requires its owning Director.");
            director.GetNativeStagePauseEffects(this, globals); // Validate ownership before touching any producer.
            var particles = LiveNativeStagePause.CaptureParticleControllers(gameObject);
            var pause = LiveNativeStagePause.FromStageInstances(_nativePauseStageRoots, particles);
            _nativePause = pause; _nativePauseDirector = director; _nativePauseGlobals = globals;
            try
            {
                // StartStageObject0x4DB28EA/4DB295F: initialize actual native groups before
                // enabling their stage gate. Empty groups are valid; no all-particles fallback.
                pause.InitializeParticleControllers(TranslateNativeMaterial);
                pause.SetupParticle();
                if (director.NativePlaybackPaused) PauseNativeLive(true);
            }
            catch (Exception startup)
            {
                try { ReleaseNativePause(); }
                catch (Exception cleanup) { throw new AggregateException("Native stage pause startup and rollback failed.", startup, cleanup); }
                throw;
            }
        }

        public void PauseNativeLive(bool paused)
        {
            var pause = _nativePause;
            if (!_nativeRequested || _disposingNative || pause == null || pause.IsDisposed || _nativePauseDirector == null)
                throw new InvalidOperationException("Native stage pause has no initialized live-owned producer collection.");
            var effects = _nativePauseDirector.GetNativeStagePauseEffects(this, _nativePauseGlobals);
            // Matching October Stage.Pause0x4DADD50: do not fold the last animation phase
            // into the first, omit an effect-free stage, or invoke EFFECT.Pause twice.
            pause.BeforeEffects(paused);
            effects?.Pause(paused);
            _nativePauseGlobals.SetEffectTimeScale(paused);
            pause.AfterEffects(paused);
        }

        private void ReleaseNativePause()
        {
            var pause = _nativePause;
            _nativePause = null; _nativePauseDirector = null; _nativePauseGlobals = null; _nativePauseStageRoots = null;
            if (pause == null) return;
            var particles = pause.ParticleControllers;
            pause.Dispose(); // Retire entrypoints first; teardown is not a native Resume.
            var failures = new List<Exception>();
            foreach (var controller in particles)
            {
                if (controller == null) continue;
                try { controller.gameObject.SetActive(false); }
                catch (Exception failure) { failures.Add(failure); }
                try { controller.Dispose(); }
                catch (Exception failure) { failures.Add(failure); }
            }
            if (failures.Count != 0) throw new AggregateException("Native stage pause teardown failed.", failures);
        }

        private void CreateNativeMirrorScans()
        {
            if (!_nativeSession.Quality.LiveFlags.IsMirrorScan) return;
            var controllers = _nativePrefabRecords.Where(pair => pair.Value.Name.IndexOf("_mslight_controller", StringComparison.Ordinal) >= 0).ToArray();
            if (controllers.Length == 0) return;
            // ResourcePath.GetLiveStageMirrorScanLightMaterialPath0x339B7D0, ordinary
            // RegisterDownload0x4D2FFE3 supplies ID0; textures come from settings kind5.
            var material = _nativeSession.Assets.Acquire("3d/Env/Live/Common/MirrorScanLight/Materials/mtl_env_live_cmn_mslight000", typeof(Material));
            _nativeExtensionAssets.Add(material);
            _nativeMirrorScanTemplate = material.Asset as Material ?? throw new InvalidOperationException("Native mirror-scan material has wrong type.");
            var rows = Director.instance.live.AuthoredSettings.OfKind(LiveSettingKind.MirrorScanLightMaterial).ToArray();
            var numeric = new List<int>();
            foreach (var row in rows) if (int.TryParse(row.String(0), System.Globalization.NumberStyles.Integer,
                System.Globalization.CultureInfo.InvariantCulture, out int id)) numeric.Add(id);
            var paths = new List<string>();
            if (numeric.Count > 0) foreach (int id in numeric) paths.Add("3d/Env/Live/Common/MirrorScanLight/Textures/tex_env_live_cmn_mslight" + id.ToString("D3", System.Globalization.CultureInfo.InvariantCulture));
            else foreach (var row in rows) paths.Add("3d/Env/Live/Common/MirrorScanLight/Textures/tex_env_live_cmn_mslight_" + row.String(0));
            _nativeMirrorScanTextures = new Texture[paths.Count];
            for (int i = 0; i < paths.Count; i++)
            {
                var lease = _nativeSession.Assets.Acquire(paths[i], typeof(Texture)); _nativeExtensionAssets.Add(lease);
                _nativeMirrorScanTextures[i] = lease.Asset as Texture ?? throw new InvalidOperationException("Native mirror-scan texture has wrong type.");
            }
            foreach (var pair in controllers)
            {
                // GetCount is native DataDic count, not greatest suffix and not child count.
                int count = _nativeSource.AssetHolderEntries(pair.Value).Count;
                for (int i = 0; i < count; i++)
                {
                    string label = "mslight" + i.ToString("D3", System.Globalization.CultureInfo.InvariantCulture);
                    var source = _nativeSource.ResolveHeldPrefab(pair.Value, label, i); if (source == null) continue;
                    var instance = Instantiate(source.Asset, pair.Key.transform, false);
                    _nativeStageInstances.Add((source.Asset, instance)); _nativePrefabRecords.Add(instance, source);
                    Director.instance.RegisterNativeShaderRoot(instance);
                    _nativeRootBindings.Add(_nativeSession.FlareData.BindRoot(instance, source.Source)); _nativeFlareRoots.Add(instance);
                    foreach (var node in instance.GetComponentsInChildren<Transform>(true)) node.gameObject.layer = _nativeSession.Layers.ResolveGraphicLayer(13);
                    CaptureNativeSlots(instance);
                    var projector = instance.GetComponent<ProjectorController>();
                    if (projector == null) projector = instance.AddComponent<ProjectorController>(); // Native0x4DB1E35 GetOrAddComponent.
                    foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    {
                        if (renderer.sharedMaterial == null) continue;
                        var lease = NativeMaterial(renderer, 0); lease.ApplyNativeTemplate(_nativeMirrorScanTemplate);
                        TranslateNativeMaterial(lease.Material); lease.Material.renderQueue = 3020 + i;
                    }
                    projector.ProjectorTextureArray = _nativeMirrorScanTextures; projector.Initialize(label);
                    _nativeMirrorScans.Add((projector, label));
                    _stageLighting.AddProjectors(new[] { projector });
                    _nativeSession.Flares.AddRoot(instance); _projectedLighting.AddRoot(instance);
                    MapNativeStageRoot(instance);
                    _bgColor2Binding.Capture(instance, null); _monitorBinding.Capture(instance, null); _uvScrollLightBinding.Capture(instance, null);
                }
            }
        }

        private LiveStageRuntimeSpotlights.PrefabSource? ResolveNativeSpotlightPrefab(int assetId)
        {
            if (_nativeSpotlightAssets == null || assetId < 0) return null;
            var source = _nativeSource.ResolveHeldPrefab(_nativeSpotlightAssets,
                "spotlight3d" + assetId.ToString("D3", System.Globalization.CultureInfo.InvariantCulture), assetId);
            return source == null ? (LiveStageRuntimeSpotlights.PrefabSource?)null
                : new LiveStageRuntimeSpotlights.PrefabSource(source.Asset, source.Source);
        }
        private Transform ResolveNativeSpotlightCamera(int type, int index)
        {
            if (_nativeSession == null) return null;
            if (type == 1 && _nativeSession.Post.TryGetSource(index, out var source))
                foreach (var renderCamera in _nativeSession.RenderCameras)
                    if (_nativeSession.Post.TryGet(renderCamera, out var registered) && ReferenceEquals(source, registered)) return renderCamera.transform;
            //0x4DDFFA6 uses current main for non-Multi and for missing inset camera.
            return _nativeSession.MainCamera != null ? _nativeSession.MainCamera.transform : null;
        }
        private IDisposable BindNativeSpotlightRoot(GameObject root, LiveResourceLocation source)
        {
            var lease = _nativeSession.FlareData.BindRoot(root, source);
            try
            {
                CaptureNativeSlots(root); _nativeSession.Flares.AddRoot(root); _projectedLighting.AddRoot(root);
                AddNativeReflectionRoot(root, source);
                return lease;
            }
            catch
            {
                try { _nativeSession.Flares.RemoveRoot(root); _projectedLighting.RemoveRoot(root); ReleaseNativeMaterials(root); }
                finally { lease.Dispose(); }
                throw;
            }
        }
        private void RemoveNativeSpotlightRoot(GameObject root)
        {
            _nativeSession?.Flares.RemoveRoot(root); _projectedLighting?.RemoveRoot(root); ReleaseNativeMaterials(root);
        }

        public bool TryGetNativeEffectAttachment(int hash, string exactName, out LiveNativeEffectAttachment attachment)
        {
            attachment = default;
            if (_nativeSession == null || string.IsNullOrEmpty(exactName)
                || hash != LiveBgColor2Evaluator.NameHash(exactName)
                || !StageObjectMap.TryGetValue(exactName, out var root) || root == null) return false;
            // MapNativeStageRoot retains the native first traversal name match. Attach to
            // that exact instance, never a descendant search or a same-name source prefab.
            for (var node = root.transform; node != null; node = node.parent)
                if (_nativePrefabRecords.TryGetValue(node.gameObject, out var source))
                {
                    attachment = new LiveNativeEffectAttachment(root.transform, source, -1, -1,
                        source.Source.ToString());
                    return true;
                }
            throw new InvalidOperationException("Native EFFECT stage attachment lost its registered prefab provenance: " + exactName);
        }

        public IReadOnlyList<Transform> GetNativeStageTransforms(int nameHash)
            => _nativeStageTransforms.TryGetValue(nameHash, out var values) ? values.AsReadOnly() : (IReadOnlyList<Transform>)Array.Empty<Transform>();

        private void RegisterNativeTransforms(IEnumerable<Transform> transforms, string suffix)
        {
            if (transforms == null) return;
            foreach (var node in transforms)
            {
                if (node == null || _nativeTransformHashes.ContainsKey(node)) continue;
                int hash = LiveBgColor2Evaluator.NameHash(node.name + (suffix ?? string.Empty));
                if (!_nativeStageTransforms.TryGetValue(hash, out var values)) _nativeStageTransforms.Add(hash, values = new List<Transform>());
                values.Add(node); _nativeTransformHashes.Add(node, hash);
                _nativeBgColor1TargetsDirty = true;
                _nativeTransformBases.Add(node, new TransformBaseData { position = node.localPosition,
                    rotation = node.localRotation, scale = node.localScale });
                _nativeTransformParents.Add(node, node.parent);
                var renderer = node.GetComponent<Renderer>();
                if (renderer != null) _nativeTransformRenderers[node] = renderer;
                if (renderer != null && node.GetComponent<ParticleSystem>() != null && !_nativeParticleBlocks.ContainsKey(renderer))
                {
                    // AddObjectWorkInfo0x4DA6FCE TryGetComponent<ParticleSystem> chooses
                    // native MPB storage; all other renderers retain their material array.
                    var original = new MaterialPropertyBlock(); renderer.GetPropertyBlock(original);
                    _nativeParticleOriginalBlocks.Add(renderer, original);
                    var block = new MaterialPropertyBlock(); renderer.GetPropertyBlock(block); _nativeParticleBlocks.Add(renderer, block);
                }
            }
        }
        private void RemoveNativeTransforms(IEnumerable<Transform> transforms)
        {
            if (transforms == null) return;
            foreach (var node in transforms)
            {
                if (ReferenceEquals(node, null) || !_nativeTransformHashes.TryGetValue(node, out int hash)) continue;
                if (_nativeStageTransforms.TryGetValue(hash, out var values))
                { values.Remove(node); if (values.Count == 0) _nativeStageTransforms.Remove(hash); }
                var renderer = _nativeTransformRenderers.TryGetValue(node, out var cachedRenderer) ? cachedRenderer
                    : (node != null ? node.GetComponent<Renderer>() : null);
                _nativeTransformHashes.Remove(node); _nativeTransformRenderers.Remove(node);
                _nativeTransformBases.Remove(node); _nativeTransformParents.Remove(node);
                _nativeBgColor1TargetsDirty = true;
                if (renderer != null && _nativeObjectOriginalEnabled.TryGetValue(renderer, out bool origEnabled))
                {
                    if (_nativeObjectAppliedEnabled.TryGetValue(renderer, out bool appEnabled) && renderer.enabled == appEnabled)
                        renderer.enabled = origEnabled;
                    _nativeObjectOriginalEnabled.Remove(renderer); _nativeObjectAppliedEnabled.Remove(renderer);
                }
                if (renderer != null && _nativeParticleOriginalBlocks.TryGetValue(renderer, out var original))
                { renderer.SetPropertyBlock(original); _nativeParticleOriginalBlocks.Remove(renderer); _nativeParticleBlocks.Remove(renderer); }
            }
        }

        private void MapNativeStageRoot(GameObject root)
        {
            var authoredTransforms = root.GetComponentsInChildren<Transform>(true);
            RegisterNativeTransforms(authoredTransforms, "");
            foreach (var child in authoredTransforms)
            {
                string label = child.name;
                if (StageObjectMap.ContainsKey(label)) continue;
                StageObjectMap.Add(label, child.gameObject); StageParentMap[label] = child.parent;
                _objectBaseTrs[label] = new TransformBaseData { position = child.localPosition,
                    rotation = child.localRotation, scale = child.localScale };
            }
        }

        private void CaptureNativeSlots(GameObject root)
        {
            _projectionActors?.AddRoot(root);
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (LiveLoadedModelParts.IsPropOwned(renderer) || LiveNativeEffectSession.IsOwnedRenderer(renderer)
                    || LiveNativeCrowdSession.IsOwnedRenderer(renderer)) continue;
                if (_nativeOriginalSlots.ContainsKey(renderer)) continue;
                var slots = new Dictionary<int, Material>(); var source = renderer.sharedMaterials;
                for (int i = 0; i < source.Length; i++) if (source[i] != null) slots.Add(i, source[i]);
                _nativeOriginalSlots.Add(renderer, slots);
                _nativeStageRenderersDirty = true;
            }
        }
        private RendererMaterialLease NativeMaterial(Renderer renderer, int slot)
        {
            if (!_nativeMaterialLeases.TryGetValue(renderer, out var slots))
                _nativeMaterialLeases.Add(renderer, slots = new Dictionary<int, RendererMaterialLease>());
            if (!slots.TryGetValue(slot, out var lease))
                slots.Add(slot, lease = RendererMaterialLease.Acquire(renderer, slot));
            return lease;
        }
        private Material InitializeNativeMovieMaterial(Renderer renderer, int slot, Material source)
        {
            var lease = NativeMaterial(renderer, slot);
            lease.ApplyNativeTemplate(source); TranslateNativeMaterial(lease.Material); return lease.Material;
        }
        private void TranslateNativeSlots(IEnumerable<GameObject> roots)
        {
            foreach (var root in roots)
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (LiveLoadedModelParts.IsPropOwned(renderer) || LiveNativeEffectSession.IsOwnedRenderer(renderer)
                    || LiveNativeCrowdSession.IsOwnedRenderer(renderer)) continue;
                    var slots = renderer.sharedMaterials;
                    for (int i = 0; i < slots.Length; i++)
                    {
                        if (slots[i] == null) continue;
                        bool prepared = RendererMaterialLease.TryGetMaterial(renderer, i, out _);
                        var lease = NativeMaterial(renderer, i);
                        // Existing coordinated Blink/Bg/movie/laser slots were translated at
                        // their initializer. Never feed a translated monitor name back as native.
                        if (!prepared) TranslateNativeMaterial(lease.Material);
                        var source = _nativeOriginalSlots.TryGetValue(renderer, out var original) && original.TryGetValue(i, out var value) ? value : slots[i];
                        if ((_appTimeMaterialArray ?? Array.Empty<Material>()).Any(template => template != null && template.name == source.name)
                            && !_nativeAppTimeMaterials.Contains(lease.Material)) _nativeAppTimeMaterials.Add(lease.Material);
                    }
                }
        }

        private void SetupNativeLasers(LiveTimelineWorkSheet sheet)
        {
            if (_nativeLasersInitialized || _nativeSource == null) return;
            _nativeLasersInitialized = true;
            _nativeLaserBg = new LiveBgColor2Binding(_washLightMaterials, _footLightMaterials, _laserMaterials, null, _neonMaterialInfos);
            _nativeLaserMonitor = new LiveMonitorBinding(_movieMaterialInfos, Director.instance._liveTimelineControl.MonitorSources,
                message => throw new InvalidOperationException("Native laser monitor: " + message));
            // SetupLaserObject0x4DAF670 appends ALL worksheets, retaining an entry even
            // for invalid references. AlterUpdate_Laser still dispatches the original local
            // worksheet ordinal; never reinterpret that as a filtered/current-sheet array.
            var sheets = Director.instance._liveTimelineControl.data?.worksheetList;
            if (sheets != null) foreach (var worksheet in sheets)
            {
                if (worksheet?.laserList == null) continue;
                foreach (var group in worksheet.laserList)
                {
                    int ordinal = _nativeLaserCount++;
                    if (group == null || (uint)group.ObjectIndex >= (uint)_nativeSource.LaserObjects.Length
                        || (uint)group.MaterialIndex >= (uint)_laserMaterials.Length) continue;
                    var prefab = _nativeSource.LaserObjects[group.ObjectIndex]; var material = _laserMaterials[group.MaterialIndex];
                    if (prefab == null || material == null) continue;
                    var instance = Instantiate(prefab.Asset, transform, false); instance.name = prefab.Name;
                    _nativeLaserRoots.Add(instance);
                    _nativeLaserBindings.Add(_nativeSession.FlareData.BindRoot(instance, prefab.Source));
                    CaptureNativeSlots(instance);
                    _stageLighting.AddLaser(ordinal, instance, material, ownsInstance: false);
                    _nativeLaserBg.Capture(instance, null); _nativeLaserMonitor.Capture(instance, null);
                    _nativeSession.Flares.AddRoot(instance); _projectedLighting.AddRoot(instance);
                    AddNativeReflectionRoot(instance, prefab.Source);
                }
            }
            _nativeLaserBg.BindNative(TranslateNativeMaterial);
            _nativeLaserMonitor.Bind(BorrowStageMaterial, InitializeNativeMovieMaterial);
            TranslateNativeSlots(_nativeLaserRoots);
            _nativeLaserBg.CompleteNativeBinding();
            _nativeLaserUv = new LiveUvScrollLightBinding(_uvScrollLightMaterials,
                message => throw new InvalidOperationException("Native laser UV: " + message));
            foreach (var root in _nativeLaserRoots) _nativeLaserUv.Capture(root, null);
            _nativeLaserUv.Bind(BorrowStageMaterial, retainSharedLeases: true);
            InitializeRendererTimeline();
        }

        private void ReleaseNativeLasers()
        {
            var errors = new List<Exception>();
            void Release(Action action) { try { action(); } catch (Exception error) { errors.Add(error); } }
            if (_nativeLaserRoots.Count != 0) Release(ClearNativeTimelineTargets);
            if (_stageLighting != null)
                for (int i = 0; i < _nativeLaserCount; i++) { int ordinal = i; Release(() => _stageLighting.RemoveLaser(ordinal)); }
            Release(() => _nativeLaserUv?.Dispose()); _nativeLaserUv = null;
            Release(() => _nativeLaserMonitor?.Dispose()); _nativeLaserMonitor = null;
            Release(() => _nativeLaserBg?.Dispose()); _nativeLaserBg = null;
            foreach (var root in _nativeLaserRoots)
            {
                if (root == null) continue;
                Release(() => _projectedLighting?.RemoveRoot(root)); Release(() => _nativeSession?.Flares.RemoveRoot(root));
                Release(() => ReleaseNativeMaterials(root));
            }
            for (int i = _nativeLaserBindings.Count - 1; i >= 0; i--) { var lease = _nativeLaserBindings[i]; Release(lease.Dispose); }
            _nativeLaserBindings.Clear();
            foreach (var root in _nativeLaserRoots) if (root != null) Release(() => UnityEngine.Rendering.CoreUtils.Destroy(root));
            _nativeLaserRoots.Clear(); _nativeLasersInitialized = false; _nativeLaserCount = 0;
            if (errors.Count != 0) throw new AggregateException("Native laser teardown failed after releasing remaining owners.", errors);
        }

        private void ReleaseNativeMaterials(GameObject root)
        {
            RemoveNativeReflectionRoot(root);
            _projectionActors?.RemoveRoot(root);
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (_nativeMaterialLeases.TryGetValue(renderer, out var slots))
                {
                    foreach (var lease in slots.Values) { _nativeAppTimeMaterials.Remove(lease.Material); lease.Dispose(); }
                    _nativeMaterialLeases.Remove(renderer);
                }
                if (_nativeOriginalSlots.Remove(renderer)) _nativeStageRenderersDirty = true;
            }
        }

        public void PrepareNativeWorksheet(LiveTimelineWorkSheet sheet)
        {
            if (_nativeSession == null || _nativeSession.IsDisposed || _disposingNative) return;
            SetupNativeLasers(sheet);
        }

        public void EvaluateNativeLighting(LiveTimelineWorkSheet sheet, int frame, float time, TimelinePlayerMode mode)
        {
            if (_nativeSession == null || _nativeSession.IsDisposed) return;
            SetupNativeLasers(sheet);
            _projectedLighting.Enabled = _nativeSession.Quality.LiveFlags.IsProjector;
            _nativeUnsupportedChannels.Clear();
            if (sheet == null || !sheet.enableAtRuntime) return;
            _nativeSpotlights?.Evaluate(sheet, frame, mode);
            _stageLighting.Evaluate(sheet.WashLightList, sheet.laserList, sheet.projecterList, frame, time, mode);
            _nativeBlink.Evaluate(sheet.blinkLightList, frame, time, mode);
            _nativeSession.Flares.Evaluate(sheet.lensFlareList, frame, mode);
            // Native monitor evaluation must precede this call; this consumer BORROWS its
            // current movie Texture/ST, and blink lookup reads last published blink colors.
            _projectedLighting.Evaluate(sheet.lightProjectionList, frame, mode);
        }

        public void RegisterNativeProjectionRoot(GameObject root)
        {
            if (_nativeSession == null || _nativeSession.IsDisposed || _projectedLighting == null || _disposingNative)
                throw new InvalidOperationException("Native projected-light session is unavailable.");
            _projectedLighting.AddRoot(root);
        }
        public void UnregisterNativeProjectionRoot(GameObject root) => _projectedLighting?.RemoveRoot(root);

        public void RegisterNativeRenderCamera(Camera camera)
        {
            if (_nativeSession == null || _nativeSession.IsDisposed || _projectedLighting == null || _disposingNative)
                throw new InvalidOperationException("Native stage camera registration is unavailable.");
            if (camera == null || !_nativeSession.RenderCameras.Contains(camera))
                throw new ArgumentException("The camera must belong to this native render session.", nameof(camera));
            _projectedLighting.BindCamera(camera);
        }
        public void UnregisterNativeRenderCamera(Camera camera)
        {
            _projectedLighting?.UnbindCamera(camera);
            _stageLighting?.RemoveCamera(camera);
        }

        public void PublishNativeLighting(Camera camera, float time)
        {
            if (_nativeSession == null || camera == null || !_nativeSession.RenderCameras.Contains(camera)) return;
            ValidateNativeReflectionOwner();
            BindBillboardCamera(_nativeSession.MainCamera != null ? _nativeSession.MainCamera.transform : null);
            _projectionActors?.RefreshForFrame();
            _stageLighting?.Publish(camera, time);
            _projectedLighting?.Publish(camera, time);
        }

        public static void ValidateNativePropsWithoutStage(PropsManager.PropsStageObjectWork work)
        {
            if (work == null) return;
            // Director.CreateProps0x4D21B33..B95 only dereferences StageController when
            // these native arrays are enabled. No fabricated background/controller is needed
            // for ordinary prop-only work; nonempty arrays require a real stage owner.
            if (work.IsEnabledBlinkLightRootObjectArray || work.IsEnabledLensFlareControllerArray || work.IsEnabledStageObjectTransformArray)
                throw new InvalidOperationException("Native prop stage work requires the authored StageController: " + work.AssetKey);
        }

        public void OnNativePropsCreated(PropsManager.PropsStageObjectWork work)
        {
            if (_nativeSession == null || work?.Prop == null) return;
            if (_nativeProps.ContainsKey(work)) return;
            var root = work.Prop.gameObject;
            var binding = new NativePropBinding { Root = root,
                Flares = work.IsEnabledLensFlareControllerArray ? work.LensFlareControllerArray : Array.Empty<UnityLensFlareController>(),
                Wash = root.GetComponentsInChildren<WashLightController>(true),
                Projectors = root.GetComponentsInChildren<ProjectorController>(true),
                Blink = Array.Empty<LiveStageRuntimeBlink.RootLease>(),
                Transforms = work.IsEnabledStageObjectTransformArray ? work.StageObjectTransformArray : Array.Empty<Transform>() };
            _nativeProps.Add(work, binding);
            try
            {
                Director.instance.RegisterNativeShaderRoot(root);
                var source = _nativeSource.ExactPrefabSource(work.AssetKey);
                binding.Source = _nativeSession.FlareData.BindRoot(root, source);
                AddNativeReflectionRoot(root, source);
                binding.Collision = CharacterFlareCollision.Bind(root, work.FlareCollisionParameter, work.FlareCollisionParamPath);
                _nativeSession.Flares.AddControllers(binding.Flares, work.NameSuffixToken, work.BlinkObjectId);
                _stageLighting.AddWashLights(binding.Wash, work.NameSuffixToken);
                _stageLighting.AddProjectors(binding.Projectors, work.NameSuffixToken);
                _projectedLighting.AddRoot(root, work.NameSuffixToken);
                RegisterNativeTransforms(binding.Transforms, work.NameSuffixToken);
                if (work.IsEnabledBlinkLightRootObjectArray)
                {
                    binding.Blink = new LiveStageRuntimeBlink.RootLease[work.BlinkLightRootObjectArray.Length];
                    for (int i = 0; i < work.BlinkLightRootObjectArray.Length; i++)
                    {
                        var blinkRoot = work.BlinkLightRootObjectArray[i]; if (blinkRoot == null) continue;
                        binding.Blink[i] = _nativeBlink.AddRoot(work.BlinkObjectId, blinkRoot,
                            blinkRoot.name.Replace("(Clone)", ""), work.NameSuffixToken, false);
                    }
                    _nativeBlink.SetupWashLightParams();
                }
                InitializeRendererTimeline();
            }
            catch { OnNativePropsRemoving(work); throw; }
        }

        public void OnNativePropsRemoving(PropsManager.PropsStageObjectWork work)
        {
            if (work == null || !_nativeProps.TryGetValue(work, out var binding)) return;
            _nativeProps.Remove(work);
            var errors = new List<Exception>();
            void Release(Action action) { try { action(); } catch (Exception error) { errors.Add(error); } }
            Release(() => RemoveNativeTransforms(binding.Transforms));
            // Flare session captured its source state BEFORE Blink claimed color ownership.
            // Remove flares first, then Blink restores the preexisting prop state once.
            Release(() => _nativeSession?.Flares.RemoveControllers(binding.Flares));
            foreach (var blink in binding.Blink) if (blink != null) Release(blink.Dispose);
            Release(() => _stageLighting?.RemoveWashLights(binding.Wash));
            Release(() => _stageLighting?.RemoveProjectors(binding.Projectors));
            if (binding.Root != null)
            {
                Release(() => RemoveNativeReflectionRoot(binding.Root));
                Release(() => _projectedLighting?.RemoveRoot(binding.Root));
                Release(() => Director.instance?.UnregisterNativeShaderRoot(binding.Root));
            }
            Release(() => binding.Collision?.Dispose()); Release(() => binding.Source?.Dispose());
            // Director releases props before the stage. During shutdown the source materials may already be gone.
            if (!_disposingNative && Director.instance?.RuntimeDisposed != true) Release(InitializeRendererTimeline);
            if (errors.Count != 0) throw new AggregateException("Native prop removal failed after releasing remaining stage owners.", errors);
        }

        public void DisposeNativeRendering()
        {
            if (_disposingNative) return;
            if (_nativeSession == null) { ReleaseNativePause(); return; }
            _disposingNative = true;
            var errors = new List<Exception>();
            void Release(Action action) { try { action(); } catch (Exception error) { errors.Add(error); } }
            try
            {
                // Main removes its event hooks/stops camera publication first. A failed
                // consumer must not strand the other leases or block a future stage session.
                Release(ReleaseNativePause); // Stop groups/release their slot leases before providers or stage roots.
                Release(() => DetachNativeReflections(_nativeReflections)); _nativeReflectionRoots.Clear();
                foreach (var work in _nativeProps.Keys.ToArray()) Release(() => OnNativePropsRemoving(work));
                Release(() => _nativeSpotlights?.Dispose()); _nativeSpotlights = null;
                Release(ReleaseNativeLasers);
                foreach (var camera in _nativeSession.RenderCameras)
                { Release(() => _projectedLighting?.UnbindCamera(camera)); Release(() => _stageLighting?.RemoveCamera(camera)); }
                Release(() => _projectedLighting?.Dispose()); _projectedLighting = null; _projectionActors = null;
                Release(() => _stageLighting?.Dispose()); _stageLighting = null;
                foreach (var root in _nativeFlareRoots) if (root != null) Release(() => _nativeSession.Flares.RemoveRoot(root));
                _nativeFlareRoots.Clear();
                Release(() => _nativeBlink?.Dispose()); _nativeBlink = null; _nativeStageBlinkRoots.Clear();
                for (int i = _nativeRootBindings.Count - 1; i >= 0; i--) { var lease = _nativeRootBindings[i]; Release(lease.Dispose); }
                _nativeRootBindings.Clear();
                Release(() => _nativeAmbient?.Dispose()); _nativeAmbient = null;
                Release(() => _nativeCrowd?.Dispose()); _nativeCrowd = null;
                Release(() => _textureRendererSession?.Dispose()); _textureRendererSession = null;
                Release(ClearNativeTimelineTargets);
                Release(() => _uvScrollLightBinding?.Dispose()); _uvScrollLightBinding = null;
                Release(() => _monitorBinding?.Dispose()); _monitorBinding = null;
                Release(() => _bgColor2Binding?.Dispose()); _bgColor2Binding = null;
                foreach (var slots in _nativeMaterialLeases.Values) foreach (var lease in slots.Values) Release(lease.Dispose);
                _nativeMaterialLeases.Clear(); _nativeOriginalSlots.Clear(); _nativeAppTimeMaterials.Clear();
                _cachedNativeStageRenderers = null; _nativeStageRenderersDirty = true;
                _nativeBgColor1TargetCache.Clear(); _nativeBgColor1TargetsDirty = true;
                foreach (var pair in _nativeObjectOriginalLayers)
                    if (pair.Key != null && _nativeObjectAppliedLayers.TryGetValue(pair.Key, out int applied) && pair.Key.layer == applied)
                        pair.Key.layer = pair.Value;
                _nativeObjectOriginalLayers.Clear(); _nativeObjectAppliedLayers.Clear();
                foreach (var pair in _nativeObjectOriginalEnabled)
                    if (pair.Key != null && _nativeObjectAppliedEnabled.TryGetValue(pair.Key, out bool appEnabled) && pair.Key.enabled == appEnabled)
                        pair.Key.enabled = pair.Value;
                _nativeObjectOriginalEnabled.Clear(); _nativeObjectAppliedEnabled.Clear();
                foreach (var pair in _nativeParticleOriginalBlocks) if (pair.Key != null) pair.Key.SetPropertyBlock(pair.Value);
                _nativeParticleOriginalBlocks.Clear(); _nativeParticleBlocks.Clear();
                _nativeStageTransforms.Clear(); _nativeTransformHashes.Clear(); _nativeTransformRenderers.Clear();
                _nativeTransformBases.Clear(); _nativeTransformParents.Clear(); _nativePrefabRootRenderers.Clear();
                _billboardTargets?.Clear(); _timelineRenderers.Clear();
                // The session instantiated these roots; they cannot outlive borrowed bundle assets.
                foreach (var pair in _nativeStageInstances)
                    if (pair.instance != null)
                    {
                        Release(() => Director.instance?.UnregisterNativeShaderRoot(pair.instance));
                        Release(() => UnityEngine.Rendering.CoreUtils.Destroy(pair.instance));
                    }
                Release(() => Director.instance?.UnregisterNativeShaderRoot(gameObject));
                _nativeStageInstances.Clear();
                StageObjectMap.Clear(); StageParentMap.Clear(); StageObjectUnitMap.Clear(); _objectBaseTrs.Clear();
                _nativeSpotlightAssets = null; _nativePrefabRecords.Clear(); _nativePrefabTransformGroups.Clear();
                Release(() => _projectionAssets?.Dispose()); _projectionAssets = null;
                _nativeMirrorScans.Clear(); _nativeMirrorScanTemplate = null; _nativeMirrorScanTextures = null;
                for (int i = _nativeExtensionAssets.Count - 1; i >= 0; i--) { var lease = _nativeExtensionAssets[i]; Release(lease.Dispose); }
                _nativeExtensionAssets.Clear();
                Release(() => _nativeSource?.Dispose()); _nativeSource = null;
                _nativeEnvironmentCollisions = Array.Empty<Gallop.CySpringCollisionComponent>();
            }
            finally { _nativeSession = null; _disposingNative = false; }
            if (errors.Count != 0) throw new AggregateException("Native stage teardown failed after releasing remaining owners.", errors);
        }

        private void ClearNativeTimelineTargets()
        {
            foreach (var target in _nativeTextureTargets.Values) target.Dispose();
            foreach (var target in _nativeRendererTargets.Values) target.Dispose();
            _nativeTextureTargets.Clear(); _nativeRendererTargets.Clear(); _nativeTextureSlots.Clear();
            _nativeTimelineIndex = null;
        }

        private void InitializeRendererTimeline()
        {
            if (_nativeRequested) { ClearNativeTimelineTargets(); _timelineRenderers.Clear(); }
            var index = new LiveTextureRendererTargetIndex();
            foreach (var pair in _nativeStageInstances)
            {
                var targets = new List<int>();
                foreach (var renderer in pair.instance.GetComponentsInChildren<Renderer>(true))
                {
                    int id = _timelineRenderers.IndexOf(renderer);
                    if (id < 0) { id = _timelineRenderers.Count; _timelineRenderers.Add(renderer); }
                    targets.Add(id);
                }
                // Native _stageObjectInfos is built from these exact prefab references,
                // not an arbitrary descendant whose name happens to match the timeline.
                string prefabLabel = _nativeRequested && _nativePrefabRecords.TryGetValue(pair.instance, out var source) ? source.Name : pair.prefab.name;
                if (targets.Count == 0) index.SetRendererTargets(prefabLabel, targets, LiveRendererBindingRoute.StagePrefab);
                else foreach (int id in targets) index.AddRendererTarget(prefabLabel, id, LiveRendererBindingRoute.StagePrefab);
            }
            foreach (var unit in _stageObjectUnits ?? Array.Empty<StageObjectUnit>())
            {
                if (unit == null) continue;
                index.SetRendererUnit(unit.UnitName,
                    (unit.ChildObjects ?? Array.Empty<GameObject>()).Where(child => child != null).Select(child => child.name)
                        .Concat(unit._childObjectNames ?? Array.Empty<string>()));
            }
            // Native material dictionary plus resolved wash/foot/movie label fallbacks.
            // These all retain the identical first-slot clone used by color/movie/UV owners.
            if (_nativeRequested)
            {
                _nativeTimelineIndex = index; _nativeTextureSlots.Clear();
                foreach (var renderer in _nativeOriginalSlots.Keys)
                {
                    if (renderer == null) continue;
                    var materials = renderer.sharedMaterials;
                    for (int slot = 0; slot < materials.Length; slot++)
                    {
                        if (materials[slot] == null) continue;
                        int target = _nativeTextureSlots.Count; _nativeTextureSlots.Add((renderer, slot));
                        index.AddTextureTarget(materials[slot].name, target);
                        if (slot != 0 || !_nativeOriginalSlots[renderer].TryGetValue(slot, out var original)) continue;
                        RegisterMaterialLabels(index, target, original.name, _washLightMaterials, "BgWash", LiveTextureBindingRoute.WashLabel);
                        RegisterMaterialLabels(index, target, original.name, _footLightMaterials, "BgFoot", LiveTextureBindingRoute.FootLabel);
                        RegisterMaterialLabels(index, target, original.name,
                            (_movieMaterialInfos ?? Array.Empty<MovieMaterialController.MovieMaterialInfo>()).Select(value => value?.MovieMaterial).ToArray(),
                            "BgMonitor", LiveTextureBindingRoute.MovieLabel);
                    }
                }
                foreach (var pair in _nativeTransformHashes)
                {
                    var node = pair.Key; if (node == null) continue;
                    var renderer = node.GetComponent<Renderer>(); if (renderer == null) continue;
                    int id = _timelineRenderers.IndexOf(renderer);
                    if (id < 0) { id = _timelineRenderers.Count; _timelineRenderers.Add(renderer); }
                    string label = node.name;
                    foreach (var prop in _nativeProps)
                        if (Array.IndexOf(prop.Value.Transforms, node) >= 0) { label += prop.Key.NameSuffixToken; break; }
                    index.AddRendererTarget(label, id, LiveRendererBindingRoute.ObjectWorkInfo);
                }
                return;
            }
            _textureRendererSession = new LiveTextureRendererTimelineSession(index, null,
                id => new LiveRendererEnabledTarget(_timelineRenderers[id]));
            _textureRendererSession.Start();
        }

        private static void RegisterMaterialLabels(LiveTextureRendererTargetIndex index, int target, string name,
            Material[] sources, string prefix, LiveTextureBindingRoute route)
        {
            if (sources == null) return;
            for (int i = 0; i < sources.Length && i < 26; i++)
                if (sources[i] != null && sources[i].name == name) index.AddTextureTarget(prefix + (char)('A' + i), target, route);
        }

        private void EvaluateNativeRendererTimeline(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode)
        {
            if (_nativeTimelineIndex == null || sheet == null || !sheet.enableAtRuntime) return;
            var result = new LiveTextureRendererTickResult();
            _scratchTimelineTextures.Clear(); _scratchTimelineRenderers.Clear();
            var textures = _scratchTimelineTextures; var renderers = _scratchTimelineRenderers;
            if (sheet.textureAnimationList != null)
            foreach (var group in sheet.textureAnimationList)
            {
                if (!LiveTextureRendererEvaluator.TryEvaluateTexture(group, frame, mode, out var info)) continue;
                result.TextureChannels++;
                if (!_nativeTimelineIndex.ResolveTexture(group.name, textures)) { result.UnboundTextureChannels++; continue; }
                foreach (var binding in textures)
                {
                    if (!_nativeTextureTargets.TryGetValue(binding.TargetIndex, out var target))
                    {
                        var slot = _nativeTextureSlots[binding.TargetIndex];
                        if (slot.Renderer == null) continue;
                        _nativeTextureTargets.Add(binding.TargetIndex, target = new LiveStageRuntimeTextureTarget(slot.Renderer, slot.Slot));
                    }
                    if (target.Apply(info, binding.ForceMainTexture)) result.AppliedTextureSamples++;
                }
            }
            if (sheet.rendererList != null)
            foreach (var group in sheet.rendererList)
            {
                if (!LiveTextureRendererEvaluator.TryEvaluateRenderer(group, frame, mode, out var info)) continue;
                result.RendererChannels++;
                if (!_nativeTimelineIndex.ResolveRenderer(group.name, renderers)) { result.UnboundRendererChannels++; continue; }
                foreach (int id in renderers)
                {
                    if (!_nativeRendererTargets.TryGetValue(id, out var target))
                    {
                        if (_timelineRenderers[id] == null) continue;
                        _nativeRendererTargets.Add(id, target = new LiveRendererEnabledTarget(_timelineRenderers[id]));
                    }
                    if (target.Apply(info.renderEnable)) result.AppliedRendererTargets++;
                }
            }
            TextureRendererStatus = result;
        }

        public void EvaluateRendererTimeline(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode playMode)
        {
            if (_nativeRequested) { EvaluateNativeRendererTimeline(sheet, frame, playMode); return; }
            if (_textureRendererSession == null || sheet == null) return;
            TextureRendererStatus = _textureRendererSession.Evaluate(sheet.textureAnimationList, sheet.rendererList,
                frame, playMode, sheet.enableAtRuntime);
            if (!_reportedUnboundTimeline && (TextureRendererStatus.UnboundRendererChannels > 0 || TextureRendererStatus.UnboundTextureChannels > 0))
            {
                _reportedUnboundTimeline = true;
                Debug.LogWarning("[Live] Unbound native texture/renderer channels: "
                    + TextureRendererStatus.UnboundTextureChannels + "/" + TextureRendererStatus.UnboundRendererChannels
                    + ". No heuristic targets were substituted.");
            }
        }

        // The authentic lens-flare STAR sparkle is the objectList-driven blinklight_lens_flare object
        // (decoded name pfb_env_live10129_blinklight_lens_flare_000). Distinguish it from the static
        // flare009 LED-rig ovals by walking the renderer's parent chain for that decoded token, so it is
        // exempted from the blanket flare-disable (its visibility/scale is owned by the timeline objectList).
        private const string TimelineSparkleToken = "blinklight_lens_flare";
        private static bool IsTimelineDrivenSparkle(Transform t)
        {
            for (var cur = t; cur != null; cur = cur.parent)
            {
                if (cur.name.IndexOf(TimelineSparkleToken, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsBlinkRootName(string cleanedName, HashSet<string> blinkNames, bool useTokenFallback)
        {
            if (string.IsNullOrEmpty(cleanedName))
            {
                return false;
            }
            if (blinkNames.Contains(cleanedName))
            {
                return true;
            }
            if (useTokenFallback)
            {
                var lower = cleanedName.ToLowerInvariant();
                foreach (var token in BlinkLightTokens)
                {
                    if (lower.Contains(token))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Port of StageController.AddBlinkLightRootObjectArray (decoded/Stage/StageController.cs:238):
        // build one BlinkLightController per root and store it keyed by the root's name hash.
        public void AddBlinkLightRootObjectArray(int index, GameObject[] rootObjectArray, string nameSuffixToken)
        {
            if (rootObjectArray == null)
            {
                return;
            }
            foreach (var root in rootObjectArray)
            {
                if (root == null)
                {
                    continue;
                }
                // Keep the existing animator-hash route, with a separate native FNV alias
                // for BgColor2. Repeated registrations reuse the existing controller/materials.
                string nativeName = root.name.Replace("(Clone)", "") + nameSuffixToken;
                int hash = Animator.StringToHash(nativeName);
                if (!_blinkLightControllerDictionary.TryGetValue(hash, out var controller))
                {
                    controller = new BlinkLightController();
                    controller.Initialize();
                    if (!controller.Setup(index, root, BlinkLightController.SharedRandomTable, BorrowStageMaterial)) continue;
                    _blinkLightControllerDictionary.Add(hash, controller);
                }
                int nativeHash = LiveBgColor2Evaluator.NameHash(nativeName);
                if (_nativeBlinkNames.TryGetValue(nativeHash, out var existingName) && existingName != nativeName)
                    throw new InvalidOperationException("Distinct blink labels share a native FNV hash: " + existingName + " / " + nativeName);
                _nativeBlinkNames[nativeHash] = nativeName;
                _nativeBlinkColors[nativeHash] = controller;
            }
        }

        // The env's pfb_env_live_cmn_spotlight3d_controller000 is an AssetHolder carrying 3 follow-spot rigs
        // (additive LightAdd1 billboards). UmaViewer never instantiated them; an earlier spike spawned them
        // to check whether they were the reference's diagonal beams. VERIFIED NOT (decoded/Live1083_VisualGaps
        // #6): each rig sits at the controller origin (0,0,0) with _MulColor0 = white, so the additive
        // billboard reads as the stray grey/white rectangle at stage centre the user reported. Their
        // authentic placement / aim / colour comes from the timeline's spotlight3dList (3 entries), which
        // UmaViewer doesn't drive yet. Until that channel is ported, spawn the rigs INACTIVE so they bind
        // (for the eventual driver) but don't render the centre blob. To show them: port spotlight3dList ->
        // place + aim (BillboardController) + drive _MulColor0, then activate here.
        private void InstantiateSpotlightRig(GameObject controller)
        {
            if (controller == null)
            {
                return;
            }
            controller.SetActive(true);
            var holder = controller.GetComponent<AssetHolder>();
            if (holder == null || holder._assetTable == null || holder._assetTable.list == null)
            {
                return;
            }
            foreach (var pair in holder._assetTable.list)
            {
                var prefab = pair.Value as GameObject;
                if (prefab == null)
                {
                    continue;
                }
                var inst = Instantiate(prefab, controller.transform, false);
                inst.SetActive(false); // hidden until spotlight3dList places/aims/colours it (was the centre blob)
                // We drive the beam's rotation in UpdateSpotlight3d (billboard + the authored z-roll). Disable
                // the generic BillboardController so it doesn't overwrite the roll every LateUpdate — that
                // overwrite zeroed the diagonal tilt and flattened the 15u beam into a camera-facing slab.
                foreach (var bc in inst.GetComponentsInChildren<BillboardController>(true)) bc.enabled = false;
                _spotlightRigs.Add(inst);
            }
        }

        // ENABLED 2026-06-20: the rig mesh is actually a tall thin BEAM (1.9 x 15 x 0.9), not a square — the
        // "giant pink sheet" was the generic BillboardController doing LookRotation(dir, camera.up), which
        // ZEROED the authored z-roll (the beam's diagonal direction) and faced the 15u card flat at the camera.
        // Fix: disable that BillboardController (InstantiateSpotlightRig) and drive rotation in UpdateSpotlight3d
        // as billboard + the authored z-roll -> a diagonal additive shaft (the X-crossing aerial beams). Verified
        // in-engine at f1400 (spot_test4: the rolls -53/+41/-40 render as crossing diagonals). NOTE the authored
        // colour is WARM (1.0,0.61,0.47) and power is low (0.25-0.72), so the faithful beams are SUBTLE (bloom
        // lifts them) — not the bright purple of the reference clip (that's bloom + a brighter section).
        private const bool _spotlight3dRender = true;
        // 🔧 1.0 = authentic emission (no boost). Raise to make the beams more prominent (NON-authentic — the
        // timeline colour/power is the source of truth; this is a taste knob, like the other reconstruction lifts).
        private const float Spotlight3dIntensity = 1.0f;

        // Timeline -> stage routing for the 3D follow-spots. Drives the rig matching the group index:
        // place (localPosition + height), aim (z-roll tilt = the diagonal beam), colour the additive
        // LightAdd1 billboard (_MulColor0 = colour x colorPower), and activate only when the key is active.
        public void UpdateSpotlight3d(ref Spotlight3dUpdateInfo info)
        {
            if (_nativeRequested) return; // Native Spotlight3d has its own controller; never run the approximate rig.
            int idx = info.timelineIndex;
            if (idx < 0 || idx >= _spotlightRigs.Count)
            {
                return;
            }
            var rig = _spotlightRigs[idx];
            if (rig == null)
            {
                return;
            }
            bool show = _spotlight3dRender && info.isActive && info.colorPower > 0.001f;
            if (rig.activeSelf != show)
            {
                rig.SetActive(show);
            }
            if (!show)
            {
                return;
            }
            var t = rig.transform;
            t.localPosition = info.position + new Vector3(0f, info.localHeight, 0f);
            t.localScale = (info.scale == Vector3.zero) ? Vector3.one : info.scale;
            // Rotation: when billboard is ENABLED (most keys) face the camera + apply the authored z-roll as a
            // screen-space roll, so the additive beam reads as a DIAGONAL shaft (the X-crossing aerial beams)
            // rather than a flat facing slab. When DISABLED (key's 0x10000 bit) use the full authored world
            // rotation. (The rig's own BillboardController is disabled in InstantiateSpotlightRig.)
            var camT = Director.instance != null ? Director.instance.MainCameraTransform : null;
            if (info.IsEnabledBillboard && camT != null)
            {
                t.rotation = camT.rotation * Quaternion.Euler(0f, 0f, -info.rotation.z);
            }
            else
            {
                t.localEulerAngles = info.rotation;
            }
            Color emit = info.color * (Mathf.Max(info.colorPower, 0f) * Spotlight3dIntensity);
            emit.a = info.color.a;
            foreach (var r in rig.GetComponentsInChildren<Renderer>(true))
            {
                if (r == null) continue;
                var m = r.material; // instanced copy
                if (m != null && m.HasProperty(IdSpotMulColor0))
                {
                    m.SetColor(IdSpotMulColor0, emit);
                }
            }
        }

        private Material BorrowStageMaterial(Renderer renderer)
        {
            if (RendererMaterialLease.TryGetMaterial(renderer, 0, out var material)) return material;
            return _bgColor2Binding?.BorrowOwnedMaterial(renderer) ?? _uvScrollLightBinding?.BorrowOwnedMaterial(renderer);
        }

        private Material InitializeMovieMaterial(Renderer renderer, int slot, Material source)
        {
            if (slot != 0) throw new InvalidOperationException("Native monitor registration uses the first material slot.");
            if (!_movieMaterialLeases.TryGetValue(renderer, out var lease))
            {
                // Acquire the coordinated current instance, then perform the explicit native
                // CopyMaterial initializer. A later movie template may overwrite prior light setup.
                lease = RendererMaterialLease.Acquire(renderer, slot);
                _movieMaterialLeases.Add(renderer, lease);
            }
            lease.ApplyNativeTemplate(source);
            LiveMonitorShaders.Translate(lease.Material);
            return lease.Material;
        }

        private void UpdateMonitorControl(ref MonitorControlUpdateInfo info)
        { _monitorBinding?.Apply(ref info); _nativeLaserMonitor?.Apply(ref info); }

        public void BindBillboardCamera(Transform camera)
        {
            if (camera == null || camera == _billboardCamera) return;
            _billboardTargets?.SetTargetCamera(camera);
            _billboardCamera = camera;
        }

        private void UpdateBillboard(ref BillboardUpdateInfo info)
        {
            _billboardTargets?.Apply(info);
        }

        private void BeginBgColor2Frame()
        { _bgColor2Binding?.BeginFrame(); _nativeLaserBg?.BeginFrame(); }
        private void UpdateBgColor2(ref BgColor2UpdateInfo info)
        {
            var director = Director.instance;
            var random = _nativeRequested && director != null ? director.NativeStageRandomValue : null;
            _bgColor2Binding?.Apply(info, director != null, random);
            _nativeLaserBg?.Apply(info, director != null, random);
        }
        private void EndBgColor2Frame()
        { _bgColor2Binding?.EndFrame(); _nativeLaserBg?.EndFrame(); }
        private bool TryGetBlinkLightContainerColor(int nativeHash, int index, out Color color)
        {
            color = default;
            // Native 0x4DB3480 -> 0x4D618A0 reads the most recently published array.
            // Timeline BgColor2 precedes Stage Blink.Update; do not advance blink here.
            if (_nativeRequested) return _nativeBlink != null && _nativeBlink.TryGetColor(nativeHash, index, out color);
            return _nativeBlinkColors.TryGetValue(nativeHash, out var controller) && controller.TryGetCurrentColor(index, out color);
        }

        public bool TryGetBlinkLightColor(ref Color color, int nativeHash, int index, float brightnessPower, bool adjusted)
        {
            if (!TryGetBlinkLightContainerColor(nativeHash, index, out var sample)) return false;
            color = LiveBgColor2Evaluator.AdjustBlinkColor(sample, brightnessPower, adjusted);
            return true;
        }

        // Timeline -> stage routing: store the per-frame info on the matching controller.
        public void UpdateBlinkLight(ref BlinkLightUpdateInfo info, int nameHash)
        {
            if (_blinkLightControllerDictionary.TryGetValue(nameHash, out var controller))
            {
                controller.UpdateInfo(ref info);
            }
        }

        // Per-frame apply, called by Director after the timeline's AlterLateUpdate has pushed
        // the latest BlinkLightUpdateInfo into each controller.
        public void TickBlinkLights(float currentTime)
        {
            if (_nativeRequested)
            {
                // Native StageController.AlterUpdate 0x49B7FD0: _LocalTimerParam -> CyalumeController3D.AlterUpdate 0x4A4CA50
                // -> BlinkLightController.Update -> Spotlight3d / AppTime materials.
                _nativeAmbient?.Publish(currentTime);
                if (_nativeCrowd != null)
                {
                    var director = Director.instance;
                    var selected = director?._liveTimelineControl?.CurrentWorksheet;
                    if (selected != null && selected.enableAtRuntime
                        && (uint)selected.SheetType <= (uint)LiveTimelineDefine.SheetIndex.AfterLiveSkit)
                    {
                        _nativeCrowd.Publish((int)selected.SheetType, currentTime,
                            director.NativeDisplayCyalume, director.NativeDisplayAudience);
                    }
                }
                _nativeBlink?.Publish(currentTime);
                _nativeSpotlights?.Publish();
                for (int i = 0; i < _nativeAppTimeMaterials.Count; i++)
                {
                    var material = _nativeAppTimeMaterials[i];
                    if (material != null) material.SetFloat(IdAppTime, currentTime);
                }
                return;
            }
            foreach (var controller in _blinkLightControllerDictionary.Values)
            {
                controller.Update(currentTime);
            }
        }

        // October StageController0x4DBBC00 routes by the authored material-name FNV.
        // A missing binding is not permission to write every UV material in the scene.
        public void UpdateUVScrollLight(ref UVScrollLightUpdateInfo info, int nameHash)
        {
            bool applied = _uvScrollLightBinding?.Apply(ref info, nameHash) == true;
            applied |= _nativeLaserUv?.Apply(ref info, nameHash) == true;
            if (applied || _nativeRequested) return;
            if (_unboundUvGroups.Add(nameHash))
                Debug.LogWarning("[UVScrollLight] No exact authored material group for hash " + nameHash);
        }

        public void TickUVScrollLights(float currentTime)
        { _uvScrollLightBinding?.Update(currentTime); _nativeLaserUv?.Update(currentTime); }

        private void SetNativeObjectLayer(GameObject target, int layer)
        {
            if (target == null) return;
            if (!_nativeObjectOriginalLayers.ContainsKey(target)) _nativeObjectOriginalLayers.Add(target, target.layer);
            else if (_nativeObjectAppliedLayers.TryGetValue(target, out int applied) && target.layer != applied)
                _nativeObjectOriginalLayers[target] = target.layer;
            if (target.layer != layer) target.layer = layer;
            _nativeObjectAppliedLayers[target] = layer;
        }

        private void ApplyNativeObjectLayer(Transform node, LayerType layerType, bool recursively)
        {
            // Native StageController.UpdateObjectLayer 0x49CA4D0:
            // Normal(1)->2(BG), NotReflect(2)->13, Projector(3)->7, TransparentFX(4)->8.
            if (layerType == LayerType.None || _nativeSession == null || node == null) return;
            int graphicOrdinal;
            switch (layerType)
            {
                case LayerType.Normal: graphicOrdinal = 2; break;
                case LayerType.NotReflect: graphicOrdinal = 13; break;
                case LayerType.Projector: graphicOrdinal = 7; break;
                case LayerType.TransparentFX: graphicOrdinal = 8; break;
                default: return;
            }
            int layer = _nativeSession.Layers.ResolveGraphicLayer(graphicOrdinal);
            if (recursively)
            {
                SetNativeObjectLayerRecursive(node, layer);
            }
            else
            {
                SetNativeObjectLayer(node.gameObject, layer);
            }
        }

        private void SetNativeObjectLayerRecursive(Transform current, int layer)
        {
            SetNativeObjectLayer(current.gameObject, layer);
            int childCount = current.childCount;
            for (int i = 0; i < childCount; i++) SetNativeObjectLayerRecursive(current.GetChild(i), layer);
        }

        private void SetNativeObjectRendererEnabled(Renderer renderer, bool enabled)
        {
            if (renderer == null) return;
            if (!_nativeObjectOriginalEnabled.ContainsKey(renderer)) _nativeObjectOriginalEnabled.Add(renderer, renderer.enabled);
            else if (_nativeObjectAppliedEnabled.TryGetValue(renderer, out bool applied) && renderer.enabled != applied)
                _nativeObjectOriginalEnabled[renderer] = renderer.enabled;
            if (renderer.enabled != enabled) renderer.enabled = enabled;
            _nativeObjectAppliedEnabled[renderer] = enabled;
        }

        private void ApplyNativeObject(Transform node, ref ObjectUpdateInfo info)
        {
            if (node == null) return;
            // Native StageController.UpdateObject 0x49CA610 toggles Renderer.enabled (never GameObject.SetActive,
            // which would deactivate child hierarchies and trigger Animator.Rebind every frame).
            Transform parent = null;
            switch (info.AttachTarget)
            {
                case AttachType.None: _nativeTransformParents.TryGetValue(node, out parent); break;
                case AttachType.Camera:
                    if (info.MultiCameraIndex >= 0 && _nativeSession?.Composite != null && info.MultiCameraIndex < _nativeSession.Composite.Insets.Length)
                        parent = _nativeSession.Composite.SourceCamera(info.MultiCameraIndex)?.transform;
                    else
                        parent = _nativeSession?.MainCamera != null ? _nativeSession.MainCamera.transform : null;
                    break;
                case AttachType.Character:
                    var actors = Director.instance != null ? Director.instance.NativeActors : null;
                    if (actors != null && (uint)info.CharacterPosition < (uint)actors.Count)
                        parent = actors[info.CharacterPosition]?.CurrentContainer?.LiveLocator?.liveRootTransform;
                    break;
            }
            if (node.parent != parent) node.SetParent(parent, true);
            TransformBaseData basis = default;
            bool additive = info.OffsetType == OffsetType.Add && _nativeTransformBases.TryGetValue(node, out basis);
            if (info.data.enablePosition) node.localPosition = additive ? basis.position + info.updateData.position : info.updateData.position;
            if (info.data.enableRotate) node.localRotation = additive ? basis.rotation * info.updateData.rotation : info.updateData.rotation;
            if (info.data.enableScale) node.localScale = additive ? Vector3.Scale(basis.scale, info.updateData.scale) : info.updateData.scale;
            ApplyNativeObjectLayer(node, info.LayerType, info.IsLayerTypeRecursively);
            if (_nativeTransformRenderers.TryGetValue(node, out var renderer) && renderer != null)
                SetNativeObjectRendererEnabled(renderer, info.renderEnable);
        }

        private void ApplyNativeObjectByHash(int nameHash, ref ObjectUpdateInfo info)
        {
            // Native 0x49CA610 first updates _stageObjectInfos[id].renderers when nameHash matches a prefab root,
            // then updates _objectsWorkInfoDictionary[nameHash] entries.
            if (_nativePrefabRootRenderers.TryGetValue(nameHash, out var prefabRenderers))
            {
                for (int i = 0; i < prefabRenderers.Length; i++)
                    SetNativeObjectRendererEnabled(prefabRenderers[i], info.renderEnable);
            }
            if (_nativeStageTransforms.TryGetValue(nameHash, out var nodes))
            {
                for (int i = 0; i < nodes.Count; i++)
                    ApplyNativeObject(nodes[i], ref info);
            }
        }

        public void UpdateObject(ref ObjectUpdateInfo updateInfo) {

            if (updateInfo.data == null)
            {
                return;
            }
            if (_nativeRequested)
            {
                if (updateInfo.data.name == null) return;
                // Native 0x49CAB60 expands StageObjectUnit targets to their child name hashes before direct lookup.
                if (StageObjectUnitMap.TryGetValue(updateInfo.data.name, out var unit) && unit != null)
                {
                    if (unit.ChildObjects != null)
                        for (int i = 0; i < unit.ChildObjects.Length; i++)
                            if (unit.ChildObjects[i] != null)
                                ApplyNativeObjectByHash(LiveBgColor2Evaluator.NameHash(unit.ChildObjects[i].name), ref updateInfo);
                    if (unit._childObjectNames != null)
                        for (int i = 0; i < unit._childObjectNames.Length; i++)
                            if (!string.IsNullOrEmpty(unit._childObjectNames[i]))
                                ApplyNativeObjectByHash(LiveBgColor2Evaluator.NameHash(unit._childObjectNames[i]), ref updateInfo);
                    return;
                }
                ApplyNativeObjectByHash(LiveBgColor2Evaluator.NameHash(updateInfo.data.name), ref updateInfo);
                return;
            }
            if (StageObjectMap.TryGetValue(updateInfo.data.name, out GameObject gameObject))
            {
                gameObject.SetActive(updateInfo.renderEnable);

                Transform attach_transform = null;
                switch (updateInfo.AttachTarget)
                {
                    case AttachType.None:
                        if(StageParentMap.TryGetValue(updateInfo.data.name, out Transform parentTransform))
                        {
                            attach_transform = parentTransform;
                        }
                        break;
                    case AttachType.Character:
                        var chara = Director.instance.CharaContainerScript[updateInfo.CharacterPosition];
                        if (chara)
                        {
                            attach_transform = chara.transform;
                        }
                        break;
                    case AttachType.Camera:
                        attach_transform = Director.instance.MainCameraTransform;
                        break;
                }
                if (gameObject.transform.parent != attach_transform)
                {
                    gameObject.transform.SetParent(attach_transform);
                }

                // OffsetValueType==Add => the key TRS is an offset on top of the authored base pose
                // (game CalculateStageTRS). Direct => absolute. balloon_b relies on Add (base (0,8.09,1.61)).
                TransformBaseData baseTrs = default;
                bool additive = updateInfo.OffsetType == OffsetType.Add
                    && _objectBaseTrs.TryGetValue(updateInfo.data.name, out baseTrs);

                if (updateInfo.data.enablePosition)
                {
                    gameObject.transform.localPosition = additive
                        ? baseTrs.position + updateInfo.updateData.position
                        : updateInfo.updateData.position;
                }
                if (updateInfo.data.enableRotate)
                {
                    gameObject.transform.localRotation = additive
                        ? baseTrs.rotation * updateInfo.updateData.rotation
                        : updateInfo.updateData.rotation;
                }
                if (updateInfo.data.enableScale)
                {
                    gameObject.transform.localScale = additive
                        ? Vector3.Scale(baseTrs.scale, updateInfo.updateData.scale)
                        : updateInfo.updateData.scale;
                }
            }
        }

        // Native StartStageObject 0x4DB11F0 resolves _animationObjects by prefab identity.
        // AddObjectWorkInfo 0x4DA6D30 / UpdateAnimation 0x4DB3C20 also support every exact-name target.
        private LiveAnimationTargetIndex _animationTargets;
        private readonly HashSet<string> _unresolvedAnimationLabels = new HashSet<string>(StringComparer.Ordinal);

        public void UpdateAnimation(ref AnimationUpdateInfo info)
        {
            if (info.data == null || string.IsNullOrEmpty(info.data.name)) return;
            if (_animationTargets == null)
            {
                _animationTargets = new LiveAnimationTargetIndex(_animationObjects?.Length ?? 0);
                foreach (var pair in _nativeStageInstances) RegisterAnimationTargets(pair.prefab, pair.instance);
            }
            if (!_animationTargets.Apply(info.data.name, info) && _unresolvedAnimationLabels.Add(info.data.name))
                Debug.LogWarning("[LiveAnimation] No authored target for " + info.data.name + "; no timing-based substitute was selected.");
        }

        private void RegisterAnimationTargets(GameObject prefab, GameObject instance)
        {
            if (prefab == null || instance == null) return;
            if (_animationTargets == null) _animationTargets = new LiveAnimationTargetIndex(_animationObjects?.Length ?? 0);
            if (_animationObjects != null)
                for (int i = 0; i < _animationObjects.Length; i++)
                    if (_animationObjects[i] == prefab)
                        _animationTargets.SetLegacyTarget(i, LiveAnimationTargetIndex.ResolveClone(prefab, instance));
            // Include inactive authored objects, but query each actual controller's own name.
            // StageObjectMap intentionally keeps one object per name and cannot provide this fan-out.
            foreach (var controller in instance.GetComponentsInChildren<AnimationObjectController>(true))
                _animationTargets.AddNamedTarget(controller);
        }

        public void UpdateTransform(ref TransformUpdateInfo updateInfo)
        {
            if (updateInfo.data == null)
            {
                return;
            }
            if (_nativeRequested)
            {
                var labels = new List<string>();
                if (StageObjectUnitMap.TryGetValue(updateInfo.data.name, out var nativeUnit))
                {
                    foreach (var child in nativeUnit.ChildObjects ?? Array.Empty<GameObject>()) if (child != null) labels.Add(child.name);
                    labels.AddRange(nativeUnit._childObjectNames ?? Array.Empty<string>());
                }
                else labels.Add(updateInfo.data.name);
                foreach (string label in labels)
                    if (!string.IsNullOrEmpty(label))
                        foreach (var node in GetNativeStageTransforms(LiveBgColor2Evaluator.NameHash(label)))
                        {
                            if (node == null) continue;
                            if (updateInfo.data.enablePosition) node.localPosition = updateInfo.updateData.position;
                            if (updateInfo.data.enableRotate) node.localRotation = updateInfo.updateData.rotation;
                            if (updateInfo.data.enableScale) node.localScale = updateInfo.updateData.scale;
                        }
                return;
            }
            if (StageObjectUnitMap.TryGetValue(updateInfo.data.name, out StageObjectUnit objectUnit))
            {
                foreach(var child in objectUnit.ChildObjects)
                {
                    if (StageObjectMap.TryGetValue(child.name, out GameObject gameObject))
                    {
                        if (updateInfo.data.enablePosition)
                        {
                            gameObject.transform.localPosition = updateInfo.updateData.position;
                        }
                        if (updateInfo.data.enableRotate)
                        {
                            gameObject.transform.localRotation = updateInfo.updateData.rotation;
                        }
                        if (updateInfo.data.enableScale)
                        {
                            gameObject.transform.localScale = updateInfo.updateData.scale;
                        }
                    }
                }
            }
        }
    }
}