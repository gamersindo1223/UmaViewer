using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Gallop;
using Gallop.CutIn.Cutt;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[DefaultExecutionOrder(-5000)]
public sealed class GachaReplaySession : MonoBehaviour
{
    public static GachaReplaySession Active { get; private set; }
    public GachaReplayEntry Entry { get; private set; }
    public GachaPreviewRequest Request { get; private set; }
    public int ResultIndex { get; private set; } = -1;
    public int CutInstanceId => _currentCut >= 0 ? _cuts[_currentCut].Spec.InstanceId : -1;
    public float PresentationSeconds { get; private set; }
    public event Action<string, int, float> PresentationCommand;
    private readonly HashSet<string> _presentationEvents = new HashSet<string>();
    public bool IsLoading { get; private set; }
    public bool IsPlaying { get; private set; }
    public bool IsWaiting { get; private set; }
    public bool IsPaused => _paused;
    public bool IsComplete { get; private set; }
    public bool IsReleased => _released;
    public float TimeSeconds { get; private set; }
    public float Duration { get; private set; }
    public float Speed { get; private set; } = 1;
    public string CurrentCutName { get; private set; } = "";
    public string Error { get; private set; } = "";
    public IReadOnlyList<string> Warnings => _warnings;
    public Camera OutputCamera => _camera;
    public IReadOnlyList<UmaContainerCharacter> Characters => _actors.Select(a => a.Character).ToArray();

    private sealed class Cut
    {
        public GachaPreviewCut Spec;
        public UmaDatabaseEntry Entry;
        public CutInTimelineData Data;
        public CutInTimelineWorkSheet Sheet;
        public float Start, Duration, EntryTime;
        public readonly List<Actor> Actors = new List<Actor>();
        public readonly List<GachaPrefabTrack> Prefabs = new List<GachaPrefabTrack>();
        public readonly List<GachaPropTrack> Props = new List<GachaPropTrack>();
        public readonly List<CutInTimelineCharacterBoardPolygon> BoardPolygons = new List<CutInTimelineCharacterBoardPolygon>();
        public readonly Dictionary<TimelineCharacterGroupData, GachaPositionSampler> Positions = new Dictionary<TimelineCharacterGroupData, GachaPositionSampler>();
        public GachaAttachmentRegistry Attachments;
    }

    private sealed class Actor
    {
        public TimelineCharacterGroupData Group;
        public ActorRig Rig;
        public GachaModelSelection Model => Rig.Model;
        public UmaContainerCharacter Character => Rig.Character;
        public GachaCharacterSampler Sampler => Rig.Sampler;
        public CharacterSpringOwner SpringOwner => Rig.SpringOwner;
    }

    private sealed class ActorRig
    {
        public GachaModelSelection Model;
        public UmaContainerCharacter Character;
        public GachaCharacterSampler Sampler;
        public CharacterSpringOwner SpringOwner;
    }

    private readonly List<Cut> _cuts = new List<Cut>();
    private readonly List<ActorRig> _actors = new List<ActorRig>();
    private readonly Dictionary<string, ActorRig> _rigs = new Dictionary<string, ActorRig>(StringComparer.Ordinal);
    private readonly List<string> _warnings = new List<string>();
    private readonly List<Material> _instancedMaterials = new List<Material>();
    private readonly List<(Camera camera, bool enabled)> _savedCameras = new List<(Camera, bool)>();
    private readonly List<(CameraOrbit controller, bool enabled)> _savedCameraControls = new List<(CameraOrbit, bool)>();
    private readonly HashSet<string> _waitsPassed = new HashSet<string>();
    private UmaContainerCharacter _previousCharacter;
    private bool _previousCharacterActive, _snapshotCaptured;
    private UmaHeadData _previousHead;
    private GachaReplaySession _heldSession;
    private bool _suspendedForReplacement, _replacementCommitted;
    private IEnumerator _loadingWork;
    private UmaContainerCharacter _pendingCharacter;
    private Camera _camera;
    private Transform _cameraMotion;
    private Transform _cameraAttachment;
    private GachaClipSampler _cameraSampler;
    private Quaternion _cameraChildRotation;
    private Vector3 _cameraChildPosition;
    private Vector3 _keptPosition, _keptScale;
    private Quaternion _keptRotation;
    private float _defaultFov;
    private Color _underlayDefault;
    private int _currentCut = -1;
    private int _simulationTick;
    private double _clock;
    private bool _cancelled, _released, _paused;
    private float _cutPresentationStart;
    private bool _savedHeadFix, _savedTPose;
    private GachaPresentation _presentation;
    private Gallop.RenderPipeline.MirrorReflectionRenderFeature _mirrorRenderer;
    private Gallop.MirrorReflection[] _mirrors = Array.Empty<Gallop.MirrorReflection>();
    private Renderer[] _mirrorCasters = Array.Empty<Renderer>();
    private Shader _mirrorBlurShader;
    private Gallop.RenderPipeline.PoolWaterRenderFeature _waterRenderer;
    private Gallop.PoolWater[] _waters = Array.Empty<Gallop.PoolWater>();
    private GachaStageController _stage;
    private GachaNameplatePresenter _nameplate;
    private GachaCommentOverlay _comment;
    private GachaAudioTrack _audio;
    private GachaBgmPlayer _bgm;
    private float _nameplateStartedAt;
    private int _nameplateResult = -1;
    private bool _waitingForVoice;
    public bool IsWaitingForVoice => IsWaiting && _waitingForVoice && !IsWaitingForPresentation;
    public bool IsWaitingForPresentation => IsWaiting && _waitingForVoice && _comment?.IsExiting == true;
    public bool IsCommentVisible => _comment?.IsVisible == true;
    public float CommentNormalizedTime => _comment?.CompanionNormalizedTime ?? 0;
    public string CommentLabel => _comment?.CurrentLabel;
    public double AudioTimeSeconds => _audio?.AudioTimeSeconds ?? 0;
    public bool HasPendingAudio => !_released && (_audio?.HasPendingAudio == true || _bgm?.HasPendingAudio == true);
    public string GetEyeHighlightAnimation(int characterIndex)
        => characterIndex >= 0 && characterIndex < _actors.Count ? _actors[characterIndex].Sampler?.EyeHighlight.CurrentAnimation.ToString() : null;
    public float GetEyeHighlightTime(int characterIndex)
        => characterIndex >= 0 && characterIndex < _actors.Count ? _actors[characterIndex].Sampler?.EyeHighlight.AnimationTime ?? 0 : 0;
    public int TapJumpFrame { get; private set; } = -1;
    public bool CanSkip => _currentCut >= 0 && !IsLoading && !IsWaiting && TapJumpFrame > GachaTimelineMath.Frame(_cuts[_currentCut].EntryTime + TimeSeconds - _cuts[_currentCut].Start);

    public IEnumerator Load(GachaReplayEntry entry)
        => LoadRequest(entry == null ? null : GachaPreviewRequest.Single(entry, false));

    public IEnumerator LoadPreview(GachaPreviewRequest request) => LoadRequest(request);

    private IEnumerator LoadRequest(GachaPreviewRequest request)
    {
        if (IsLoading || Request != null) throw new InvalidOperationException("A replay session loads only once.");
        IsLoading = true;
        Exception failure = null;
        IEnumerator work = _loadingWork = LoadCore(request);
        try
        {
            while (!_cancelled)
            {
                bool more;
                object next = null;
                try { more = work.MoveNext(); if (more) next = work.Current; }
                catch (Exception exception) { failure = exception; break; }
                if (!more) break;
                yield return next;
            }
        }
        finally
        {
            (work as IDisposable)?.Dispose();
            _loadingWork = null;
        }
        IsLoading = false;
        if (failure != null)
        {
            Error = failure.Message;
            Debug.LogError("[GachaReplay] " + failure);
            Release();
            yield break;
        }
        if (_cancelled) { Release(); yield break; }
        TimeSeconds = 0;
        IsPlaying = true;
        try
        {
            // Validate the first pose while the previous replay is still recoverable.
            Evaluate(0, true, true);
            CommitReplacement();
            Evaluate(0, true);
        }
        catch (Exception exception) { Error = exception.Message; Debug.LogError("[GachaReplay] " + exception); Release(); }
    }

    private IEnumerator LoadCore(GachaPreviewRequest request)
    {
        if (request == null) throw new InvalidOperationException("Select a replay.");
        foreach (var result in request.Results)
            if (!result.IsAvailable) throw new InvalidOperationException(string.Join("\n", result.AvailabilityErrors));
        if (Gallop.Live.Director.instance != null && Gallop.Live.Director.instance._isLiveSetup)
            throw new InvalidOperationException("Exit the live before starting a character replay.");
        var main = UmaViewerMain.Instance;
        var builder = UmaViewerBuilder.Instance;
        var settings = UmaViewerUI.Instance.ModelSettings;
        CurrentCutName = "Checking authored sequence";
        var sequence = GachaPreviewSequence.Build(request);
        int downloaded = 0;
        bool canDownload = CanDownloadGachaAssets();
        if (canDownload)
        {
            var missing = CollectMissingGachaAssets(request, sequence, main.AbList);
            if (missing.Count > 0)
            {
                downloaded = missing.Count;
                Debug.Log($"[GachaReplay] Downloading {missing.Count} missing sequence/stage assets");
                var batch = UmaViewerDownload.DownloadAssets(missing, (done, total, stage) => CurrentCutName = $"{stage}{done}/{total}");
                using (batch as IDisposable)
                    while (batch.MoveNext()) yield return batch.Current;
            }
        }
        var resolvedAssets = GachaPreviewSequence.ResolveAssets(request, main.AbList, File.Exists);
#if DEVELOPMENT_BUILD
        Debug.Log($"[GachaReplay] Resolved {resolvedAssets.Count} assets (downloaded={downloaded}, loaded={UmaAssetManager.LoadedBundleCount})");
#endif
        Request = request;
        var savedDownloadMissing = Config.Instance.DownloadMissingResources;
        Config.Instance.DownloadMissingResources = false;
        try
        {
            foreach (var specification in sequence)
            {
                AddCut(specification, main.AbList[specification.AssetKey]);
                yield return null;
            }
            if (_cuts.Any(cut => cut.Sheet._bgList.Any(background => background._keys._loadedType == 1)))
            {
                foreach (var asset in GachaStageController.RequiredAssets(request, main.AbList))
                    if (!File.Exists(asset.Path)) throw new FileNotFoundException("Stage asset is not local: " + asset.Name);
                _stage = new GachaStageController();
                _stage.Prepare(request, transform, main.AbList, LoadStageAsset);
                if (!request.IncludeIntroduction && !request.CutInOnly)
                {
                    // Intro-off suppresses playback, not the native result-slot layout. The first
                    // displayed SSR cut only has one actor and cannot supply ten gate positions.
                    string layoutName = request.DrawCount == 1 ? "gac_chr_gate_single_001" : "gac_chr_gate_001";
                    string layoutKey = "cutt/cutin/skill/" + layoutName + "/" + layoutName;
                    if (!main.AbList.TryGetValue(layoutKey, out var layoutEntry))
                        throw new InvalidOperationException("Missing authored gate layout: " + layoutKey);
                    var errors = new List<string>();
                    foreach (var asset in GachaReplayCatalog.GetDependencies(new[] { layoutEntry }, main.AbList, errors))
                        if (!File.Exists(asset.Path)) errors.Add("Gate layout asset is not local: " + asset.Name);
                    if (errors.Count > 0) throw new InvalidOperationException(string.Join(System.Environment.NewLine, errors));
                    var layoutPrefab = UmaAssetManager.LoadAssetBundle(layoutEntry).LoadAllAssets<GameObject>()
                        .Single(p => p.GetComponent<CutInTimelineController>() != null);
                    var layoutData = layoutPrefab.GetComponent<CutInTimelineController>()._data;
                    _stage.PrepareInitialPositions(layoutData._worksheetList.Single(sheet => sheet != null && sheet._enableAtRuntime));
                }
                foreach (var cut in _cuts) _stage.Bind(cut.Spec, cut.Sheet, cut.Start, cut.Duration);
            }
            var db = UmaDatabaseController.Instance;
            var rawCharacters = db.ReadLiveReferenceCharaData();
            var highlightTimes = GachaEyeHighlight.ReadLocalInterpolationTimes();
            var resolvedActors = new List<(Cut cut, TimelineCharacterGroupData group, GachaModelSelection model, string identity)>();
            foreach (var cut in _cuts)
            {
                ValidateCut(cut);
                foreach (var group in cut.Sheet._characterList)
                {
                    var selector = group._characterKeys;
                    // IsNeedModel 0x500D4C0 checks the authored sentinel, not key count/visibility.
                    if (selector._selectCharaId == -1) continue;
                    GachaModelSelection model;
                    string identity;
                    if (request.IsStandaloneCutIn)
                    {
                        if (selector._characterType == 2 || (selector._selectCharaId >= 8000 && selector._selectCharaId < 9000))
                        {
                            model = GachaModelResolver.Backdrop(main, db);
                            identity = "standalone-mob:" + cut.Spec.InstanceId + ":" + cut.Sheet._characterList.IndexOf(group);
                        }
                        else
                        {
                            int charaId = selector._selectCharaId > 0 ? selector._selectCharaId : 1001;
                            int dressId = selector._selectClothId > 0 ? selector._selectClothId : 1;
                            var dress = db.DressData.SingleOrDefault(r => Convert.ToInt32(r["id"]) == dressId)
                                ?? db.DressData.SingleOrDefault(r => Convert.ToInt32(r["id"]) == 1);
                            if (dress == null)
                            {
                                Warn("Missing standalone dress " + dressId + " in " + cut.Entry.Name);
                                continue;
                            }
                            int headId = Math.Max(0, selector._selectHeadId);
                            try
                            {
                                model = GachaModelResolver.ResolveAuthored(charaId, dress, headId,
                                    selector._isUseDressDataHeadModelSubId, db.DressData, main.Characters, rawCharacters, main.AbList);
                            }
                            catch (Exception error)
                            {
                                Warn($"Standalone cut-in skipped actor chara={charaId}, dress={dressId}: {error.Message}");
                                continue;
                            }
                            identity = "standalone:" + cut.Spec.InstanceId + ":" + cut.Sheet._characterList.IndexOf(group)
                                + ":" + charaId + ":" + model.DressId + ":" + model.HeadCostumeId;
                        }
                    }
                    else if (selector._characterType == 1 && selector._charaIndex >= 10)
                    {
                        int slot = selector._charaIndex - 10;
                        if (slot >= request.DrawCount && selector._charaIndex != 1000) continue;
                        if (selector._charaIndex == 1000 && request.DrawCount != 1) continue;
                        model = GachaModelResolver.Backdrop(main, db);
                        identity = "mob:" + selector._charaIndex;
                    }
                    else
                    {
                        int resultIndex = cut.Spec.ResultIndex;
                        if (selector._characterType == 1) resultIndex = selector._charaIndex;
                        bool selectedResult = selector._characterType == 0 || selector._characterType == 1;
                        if (selectedResult && (resultIndex < 0 || resultIndex >= request.DrawCount))
                            throw new InvalidOperationException("Unresolved selected result for " + cut.Entry.Name);
                        // The native owner has no holder route for CardId (4): it falls
                        // through to literal authored chara/dress/head construction.
                        if (!selectedResult && selector._characterType != 3 && selector._characterType != 4)
                            throw new NotSupportedException("Unresolved native character selector " + selector._characterType + " in " + cut.Entry.Name);
                        var entry = selectedResult ? request.Results[resultIndex] : null;
                        int charaId = entry != null ? entry.CharaId : selector._selectCharaId;
                        int dressId = entry != null ? entry.DressId : selector._selectClothId;
                        var dress = db.DressData.SingleOrDefault(r => Convert.ToInt32(r["id"]) == dressId);
                        if (dress == null) throw new InvalidOperationException("Missing authored dress " + dressId + " in " + cut.Entry.Name);
                        int headId = entry != null ? int.Parse(entry.HeadCostumeId, System.Globalization.CultureInfo.InvariantCulture) : selector._selectHeadId;
                        try
                        {
                            // User/Target return the whole holder model. Authored creation projects
                            // native special-costume templates without weakening ordinary ownership checks.
                            model = selectedResult
                                ? GachaModelResolver.Resolve(charaId, dress, headId, main.Characters, rawCharacters, main.AbList)
                                : GachaModelResolver.ResolveAuthored(charaId, dress, headId, selector._isUseDressDataHeadModelSubId,
                                    db.DressData, main.Characters, rawCharacters, main.AbList);
                        }
                        catch (Exception error)
                        {
                            throw new InvalidOperationException($"Cut-in model resolution failed: cut={cut.Entry.Name}, group={cut.Sheet._characterList.IndexOf(group)}, "
                                + $"selector={selector._characterType}, slot={resultIndex}, card={entry?.CardId}, chara={charaId}, dress={dressId}, "
                                + $"head={headId}, dressOwner={dress["chara_id"]}, useDressHead={selector._isUseDressDataHeadModelSubId}: {error.Message}", error);
                        }
                        identity = (selectedResult ? "result:" + resultIndex : "fixed:" + cut.Spec.InstanceId + ":" + cut.Sheet._characterList.IndexOf(group))
                            + ":" + charaId + ":" + model.DressId + ":" + model.HeadCostumeId;
                    }
                    resolvedActors.Add((cut, group, model, identity));
                }
            }
            if (resolvedActors.Count > 0)
            {
                var actorKeys = new List<string>();
                // LoadUma opens texture variants and facial extras that are not prefab prerequisites.
                foreach (var model in resolvedActors.Select(a => a.model).GroupBy(m => (m.Character.Id, m.Character.IsMob,
                    m.CostumeId, m.HeadCostumeId, m.HasTail)).Select(group => group.First()))
                {
                    actorKeys.AddRange(model.RequiredAssets.Select(a => a.Name));
                    actorKeys.AddRange(UmaViewerBuilder.PreviewAssets(main, model.Character, UmaDatabaseController.ReadCharaData(model.Character),
                        model.CostumeId, false, model.HeadCostumeId, null, tPose: true, disableTail: !model.HasTail).Select(a => a.Name));
                }
                foreach (var item in resolvedActors)
                    actorKeys.AddRange(CollectPersonalityMotionKeys(item.group, item.model.Character, item.cut.Data,
                        main.AbList, db.ReadCutInCharaType, request.IsStandaloneCutIn));
                var missingCutAssets = CollectMissingBundleClosure(actorKeys, main.AbList);
                if (canDownload && missingCutAssets.Count > 0)
                {
                    downloaded += missingCutAssets.Count;
                    Debug.Log($"[GachaReplay] Downloading {missingCutAssets.Count} missing cut-in model/motion assets");
                    var batch = UmaViewerDownload.DownloadAssets(missingCutAssets, (done, total, stage) => CurrentCutName = $"{stage}{done}/{total}");
                    using (batch as IDisposable)
                        while (batch.MoveNext()) yield return batch.Current;
                    if (_cancelled) yield break;
                }
                foreach (var asset in missingCutAssets)
                    if (!File.Exists(asset.Path)) throw new FileNotFoundException("Required cut-in asset is not local: " + asset.Name);
            }
            foreach (var item in resolvedActors)
            {
                foreach (var asset in item.model.RequiredAssets)
                    if (!File.Exists(asset.Path)) throw new FileNotFoundException("Required cut-in model asset is not local: " + asset.Name);
                if (!TryReuseSelectedRig(item.cut, item.group, item.model, out var rig) && !_rigs.TryGetValue(item.identity, out rig))
                {
                    rig = new ActorRig { Model = item.model };
                    _rigs.Add(item.identity, rig);
                    _actors.Add(rig);
                }
                ResolvePersonalityMotions(item.group, item.model.Character, item.cut.Data);
                item.cut.Actors.Add(new Actor { Group = item.group, Rig = rig });
            }
            yield return null;
            if (_cancelled) yield break;
            _heldSession = Active != this ? Active : null;
            _heldSession?.SuspendForReplacement(true);
            // The ordinary loader can change preview cameras. Capture every scene camera,
            // including disabled ones, BEFORE building the first candidate model.
            foreach (var camera in UnityEngine.Object.FindObjectsOfType<Camera>(true))
                if (camera.gameObject.scene.IsValid()) _savedCameras.Add((camera, camera.enabled));
            foreach (var controller in UnityEngine.Object.FindObjectsOfType<CameraOrbit>(true))
                if (controller.gameObject.scene.IsValid()) _savedCameraControls.Add((controller, controller.enabled));
            _previousCharacter = builder.CurrentUMAContainer;
            _previousHead = builder.CurrentHead;
            _snapshotCaptured = true;
            if (_previousCharacter != null) _previousCharacterActive = _previousCharacter.gameObject.activeSelf;
            _savedHeadFix = settings.IsHeadFix;
            _savedTPose = settings.IsTPose;
            try
            {
                settings.IsHeadFix = false;
                settings.IsTPose = false;
                foreach (var actor in _actors)
                {
                    if (_cancelled) yield break;
                    CurrentCutName = "Loading " + actor.Model.Character.GetName();
                    var load = builder.LoadUma(actor.Model.Character, actor.Model.CostumeId, false,
                        actor.Model.HeadCostumeId, !actor.Model.HasTail, false);
                    try
                    {
                        while (true)
                        {
                            bool more;
                            try { more = load.MoveNext(); }
                            finally
                            {
                                if (builder.CurrentUMAContainer != _previousCharacter) _pendingCharacter = builder.CurrentUMAContainer;
                            }
                            if (!more) break;
                            yield return load.Current;
                        }
                    }
                    finally { (load as IDisposable)?.Dispose(); }
                    var character = builder.CurrentUMAContainer;
                    if (character == null || character.Body == null || character.Position == null || character.UmaAnimator == null)
                        throw new InvalidOperationException("Authored replay model did not finish loading.");
                    actor.Character = character;
                    _pendingCharacter = null;
                    character.transform.SetParent(transform, false);
                    // Own evaluation; generic idle/camera heuristics must not run during a cut-in.
                    actor.Sampler = new GachaCharacterSampler(character, Warn);
                    if (canDownload)
                    {
                        var missingEye = CollectMissingBundleClosure(actor.Sampler.RequiredEyeAnimationKeys(main.AbList), main.AbList);
                        if (missingEye.Count > 0)
                        {
                            downloaded += missingEye.Count;
                            var eyeBatch = UmaViewerDownload.DownloadAssets(missingEye, (done, total, stage) => CurrentCutName = $"{stage}{done}/{total}");
                            using (eyeBatch as IDisposable)
                                while (eyeBatch.MoveNext()) yield return eyeBatch.Current;
                            if (_cancelled) yield break;
                        }
                    }
                    actor.Sampler.PrepareEyeAnimations(main.AbList, highlightTimes);
                    actor.SpringOwner = new CharacterSpringOwner(character);
                    _simulationTick = Math.Max(_simulationTick, UnityEngine.Time.frameCount);
                    character.gameObject.SetActive(false);
                    yield return null;
                }
            }
            finally { settings.IsHeadFix = _savedHeadFix; settings.IsTPose = _savedTPose; }

            CurrentCutName = "Binding cameras and effects";
            var template = builder.AnimationCamera;
            _cameraChildPosition = template.transform.localPosition;
            _cameraChildRotation = template.transform.localRotation;
            _cameraMotion = new GameObject("Gacha camera motion").transform;
            _cameraMotion.SetParent(transform, false);
            _cameraSampler = new GachaClipSampler(_cameraMotion.gameObject.AddComponent<Animator>(), "Gacha camera");
            _camera = new GameObject("Gacha replay camera").AddComponent<Camera>();
            // Read the engine default before CopyFrom overwrites it with the viewer template's
            // Skybox and chroma colour. Native gacha draws a solid underlay camera (depth5) under a
            // depth-only motion camera (depth6); one owned camera clearing to that colour first
            // gives the same empty-underlay result without a fake quad or a global skybox change.
            _underlayDefault = _camera.backgroundColor;
            _camera.CopyFrom(template);
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = _underlayDefault;
            _camera.tag = "MainCamera";
            _camera.transform.SetParent(transform, false);
            _camera.enabled = false;
            _camera.targetTexture = null;
            _defaultFov = _camera.fieldOfView;
            _keptRotation = Quaternion.identity;
            var cameraData = _camera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = true;
            cameraData.renderShadows = true;
            cameraData.requiresDepthTexture = true;
            _presentation = new GachaPresentation(_camera, Warn);
            _presentation.InstallPostProcessing();
            // Native Gacha inherits Portrait (0x168EB00); Gallop.Screen's logical
            // orientation is not UnityEngine.Screen's physical desktop aspect.
            // Keep the wide viewer scene, with portrait-expanded native UI units.
            _nameplate = new GachaNameplatePresenter(_camera, main.AbList, Warn, () => false);
            if (!_nameplate.Prepare(request.Results))
            {
                if (!request.CutInOnly)
                    throw new InvalidOperationException("A required native nameplate could not be prepared.");
                _nameplate.Dispose();
                _nameplate = null;
            }
            _comment = new GachaCommentOverlay(_camera, main.AbList, Warn);
            if (!_comment.Prepare(request.Results))
            {
                if (!request.CutInOnly)
                    throw new InvalidOperationException("A required native SSR comment could not be prepared.");
                _comment.Dispose();
                _comment = null;
            }
            _audio = new GachaAudioTrack(transform, main.AbList, Warn);
            // October BeginView0x35BB7C0 starts scene music outside worksheet audio keys.
            // Preparation is silent; the committed first frame starts its retained loop.
            // A single-card cut-in browser has no gacha scene, so it keeps the cut's own audio only.
            if (!request.CutInOnly)
            {
                try { _bgm = new GachaBgmPlayer(transform, main.AbList, request.OpenerCharaId, Warn); }
                catch (Exception error) { Warn("Native gacha scene BGM unavailable: " + error.Message); }
            }
            foreach (var cut in _cuts)
            {
                cut.Attachments = new GachaAttachmentRegistry();
                RegisterCameraAttachment(cut.Attachments);
                // Native position locators remain sampled even when the corresponding model
                // is hidden or absent (TimelineCharacter.SetAnimationTime0x4FB9AB0).
                foreach (var group in cut.Sheet._characterList)
                    cut.Positions.Add(group, new GachaPositionSampler(transform));
                // Character-board polygons are authored audience/cut-in panels. Keep one owner
                // per polygon list, under the replay session root, and sample them with the same
                // cut frame as actor/prefab tracks.
                foreach (var audience in cut.Sheet.AudienceModelList ?? new List<TimelineAudienceCharacterGroupData>())
                {
                    if (audience?.CharacterBoardPolygonKeyArray == null) continue;
                    foreach (var polygonData in audience.CharacterBoardPolygonKeyArray)
                    {
                        if (polygonData == null || polygonData.thisList == null || polygonData.thisList.Count == 0) continue;
                        var polygon = new CutInTimelineCharacterBoardPolygon(polygonData, transform, _camera);
                        polygon.CreateCharacterPolygon(0);
                        polygon.SetActive(false);
                        cut.BoardPolygons.Add(polygon);
                    }
                }
                foreach (var actor in cut.Actors)
                    cut.Attachments.RegisterCharacter(cut.Sheet._characterList.IndexOf(actor.Group), actor.Character);
                foreach (var prop in cut.Sheet.CharaPropList)
                    if (prop._keys.thisList.Count > 0) cut.Props.Add(new GachaPropTrack(prop, transform, cut.Attachments));
                foreach (var background in cut.Sheet._bgList)
                {
                    // An unassigned editor track with no keys is not an authored missing resource.
                    if (background._keys.thisList.Count == 0) continue;
                    var shared = background._keys._loadedType == 1 ? _stage?.GetLoadedBackground(background._keys._positionIndex) : null;
                    if (shared == null && background._keys._prefab == null)
                        throw new InvalidOperationException("Unresolved background: " + background._name);
                    var track = new GachaPrefabTrack(background, transform, shared,
                        shared != null ? _stage.GetBackgroundSampler(background._keys._positionIndex) : null, Warn);
                    cut.Prefabs.Add(track);
                    track.BindMirrors(_camera);
                    if (shared != null) _stage.Bind(cut.Spec, background, track);
                }
                foreach (var effect in cut.Sheet._effectList)
                {
                    if (!GachaPreviewConditions.Matches(effect._keys, Request, cut.Spec.ResultIndex)) continue;
                    if (effect._keys.IsFlash)
                    {
                        if (!IsCommentTrack(effect))
                        {
                            if (request.IsStandaloneCutIn)
                            {
                                Warn("Skipping standalone Flash overlay: " + effect._keys.FlashName);
                                continue;
                            }
                            throw new NotSupportedException("Unsupported authored Flash overlay: " + effect._keys.FlashName);
                        }
                        continue;
                    }
                    if (effect._keys._prefab == null) { Warn("Unresolved effect: " + effect._name); continue; }
                    cut.Prefabs.Add(new GachaPrefabTrack(effect, transform, (index, bone) => FindBone(cut, index, bone)));
                }
                if (request.IsStandaloneCutIn)
                {
                    foreach (var prop in cut.Props) TranslateStandaloneShaders(prop.Root);
                }
                foreach (var prefab in cut.Prefabs)
                {
                    if (request.IsStandaloneCutIn) TranslateStandaloneShaders(prefab.Root);
                    prefab.BindAttachments(cut.Attachments);
                    prefab.Root.SetActive(false);
                }
                var result = request.Results.Count > 0
                    ? request.Results[Math.Max(0, Math.Min(request.Results.Count - 1, cut.Spec.ResultIndex))]
                    : null;
                int audioCardId = result != null ? result.CardId : 0;
                int audioCharaId = result != null
                    ? result.CharaId
                    : (cut.Actors.FirstOrDefault()?.Model.Character.Id ?? 1001);
                bool stopVoice = result != null && result.Rarity >= 3
                    && (cut.Spec.Phase == GachaPreviewPhase.CommonReveal
                        || cut.Spec.Phase == GachaPreviewPhase.CharacterReveal);
                IEnumerable<TimelineSoundData> soundTracks = cut.Sheet._soundList;
                if (_stage != null)
                {
                    var gateSounds = GachaStageController.BuildGateEffectSoundTracks(request, cut.Spec, cut.Sheet);
                    if (gateSounds.Count > 0) soundTracks = soundTracks.Concat(gateSounds);
                }
                _audio.PrepareCut(cut.Spec.InstanceId, cut.Start, cut.Spec.EntryFrame, cut.Duration,
                    soundTracks, audioCardId, audioCharaId, stopVoice);
                yield return null;
            }
            PrepareMirrors(main);
            PrepareWater();
            CaptureStageInitialPositions();
            builder.CurrentUMAContainer = _actors.FirstOrDefault()?.Character;
            CurrentCutName = _cuts[0].Entry.Name;
        }
        finally { Config.Instance.DownloadMissingResources = savedDownloadMissing; }
    }

    private void RegisterCameraAttachment(GachaAttachmentRegistry registry)
    {
        // October TimelineEffect.GetLocator 0x4FBEAB0 / AttachModule.GetLocator 0x5072B60
        // resolve MotionCamera.transform, not targetCamera.transform or CameraRoot.
        if (_cameraAttachment == null)
        {
            _cameraAttachment = new GameObject("Gacha camera attachment").transform;
            _cameraAttachment.SetParent(transform, false);
        }
        registry.RegisterCamera(1000, _cameraAttachment);
    }

    private void UpdateCameraAttachment(Vector3 offset, Vector3 followPosition, Quaternion followRotation,
        float followScale, Vector3 defaultPosition)
    {
        if (_cameraAttachment == null) return;
        // CreateCameraObject 0x4F9BB00 gives only the render child its 180-degree yaw.
        // The attachment host has the evaluated motion/follow pose, excluding that child.
        Vector3 position = GachaStageCamera.ComposePosition(offset, followPosition, followRotation,
            followScale, _keptPosition, _keptRotation, Vector3.zero, defaultPosition);
        _cameraAttachment.SetPositionAndRotation(transform.TransformPoint(position),
            transform.rotation * followRotation * _keptRotation);
        // MotionCamera.AlterLateUpdate 0x4FF3ED0 retains encoded scale; CameraRoot's
        // uniform character scale is applied separately by UpdateCameraScale 0x4FAF160.
        _cameraAttachment.localScale = _keptScale * followScale;
    }

    private void PrepareMirrors(UmaViewerMain main)
    {
        _mirrors = GetComponentsInChildren<Gallop.MirrorReflection>(true);
        if (_mirrors.Length == 0) return;
        _mirrorCasters = GetComponentsInChildren<Renderer>(true);
        if (main.AbList.TryGetValue("shader", out var shaderEntry) && File.Exists(shaderEntry.Path))
            _mirrorBlurShader = UmaAssetManager.LoadAssetBundle(shaderEntry)
                .LoadAsset<Shader>("assets/_gallop/resources/shader/2d/mobileblurcustom.shader");
        EnsureMirrors();
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += BeginMirrorCamera;
    }

    private void BeginMirrorCamera(UnityEngine.Rendering.ScriptableRenderContext context, Camera camera)
    {
        if (!_released && camera == _camera) EnsureMirrors();
    }

    private void EnsureMirrors()
    {
        if (_released || _camera == null || _mirrors.Length == 0) return;
        var renderer = _camera.GetUniversalAdditionalCameraData().scriptableRenderer;
        if (_mirrorRenderer != null && _mirrorRenderer.IsInstalledOn(renderer)) return;
        _mirrorRenderer?.Uninstall();
        _mirrorRenderer = Gallop.RenderPipeline.MirrorReflectionRenderFeature.Install(_camera, _mirrors, Warn, _mirrorBlurShader);
        _mirrorRenderer?.SetCasterRenderers(_mirrorCasters);
    }

    private void PrepareWater()
    {
        _waters = GetComponentsInChildren<Gallop.PoolWater>(true);
        if (_waters.Length == 0) return;
        EnsureWater();
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += BeginWaterCamera;
    }

    private void BeginWaterCamera(UnityEngine.Rendering.ScriptableRenderContext context, Camera camera)
    {
        if (!_released && camera == _camera) EnsureWater();
    }

    private void EnsureWater()
    {
        if (_released || _camera == null || _waters.Length == 0) return;
        var renderer = _camera.GetUniversalAdditionalCameraData().scriptableRenderer;
        if (_waterRenderer != null && _waterRenderer.IsInstalledOn(renderer)) return;
        _waterRenderer?.Uninstall();
        // Map the native character category from the actual owned renderers. A shared
        // background/character layer cannot be excluded faithfully; leave it unresolved.
        var characterRenderers = new HashSet<Renderer>();
        foreach (var actor in _actors)
            if (actor.Character != null)
                foreach (var item in actor.Character.GetComponentsInChildren<Renderer>(true)) characterRenderers.Add(item);
        int mask = 0;
        foreach (var item in characterRenderers) mask |= 1 << item.gameObject.layer;
        bool shared = GetComponentsInChildren<Renderer>(true)
            .Any(item => !characterRenderers.Contains(item) && (mask & (1 << item.gameObject.layer)) != 0);
        _waterRenderer = Gallop.RenderPipeline.PoolWaterRenderFeature.Install(_camera, _waters, Warn, shared ? (int?)null : mask);
    }

    private void SuspendForReplacement(bool suspend)
    {
        if (_released) return;
        _suspendedForReplacement = suspend;
        _audio?.SetPlaybackState(!suspend && !_paused && (IsPlaying || IsWaiting || IsComplete), Speed);
        _bgm?.SetPlaybackState(!suspend && !_paused && (IsPlaying || IsWaiting || IsComplete), Speed);
    }

    private void CommitReplacement()
    {
        if (_replacementCommitted) return;
        if (_heldSession != null && !_heldSession._released)
        {
            var original = _heldSession;
            // Transfer the pre-replay restoration snapshot, not the old replay's cameras/models.
            _previousCharacter = original._previousCharacter;
            _previousCharacterActive = original._previousCharacterActive;
            _previousHead = original._previousHead;
            _snapshotCaptured = original._snapshotCaptured;
            _savedCameras.Clear();
            _savedCameras.AddRange(original._savedCameras);
            _savedCameraControls.Clear();
            _savedCameraControls.AddRange(original._savedCameraControls);
            // Restore old post globals first; the candidate must remember the original baseline.
            _presentation?.Dispose();
            _presentation = null;
            original.Stop();
            _presentation = new GachaPresentation(_camera, Warn);
            _presentation.InstallPostProcessing();
        }
        _heldSession = null;
        _replacementCommitted = true;
        Active = this;
        if (_previousCharacter != null) _previousCharacter.gameObject.SetActive(false);
        foreach (var saved in _savedCameras) if (saved.camera != null) saved.camera.enabled = false;
        // A disabled Camera does not stop CameraOrbit from writing Camera.main.fieldOfView.
        foreach (var saved in _savedCameraControls) if (saved.controller != null) saved.controller.enabled = false;
        _camera.enabled = true;
        if (UmaViewerBuilder.Instance != null)
            UmaViewerBuilder.Instance.CurrentUMAContainer = _actors.FirstOrDefault(actor => actor.Character.gameObject.activeSelf)?.Character;
    }

    private void CaptureStageInitialPositions()
    {
        if (_stage == null || !Request.IncludeIntroduction || _stage.HasInitialPositions) return;
        var gates = _cuts.Single(cut => cut.Spec.Phase == GachaPreviewPhase.StartingGates);
        var positions = new Vector3[Request.DrawCount];
        for (int slot = 0; slot < positions.Length; slot++)
        {
            var actor = gates.Actors.Single(a => a.Group._characterKeys._characterType == 1
                && a.Group._characterKeys._charaIndex == slot + 10);
            actor.Character.gameObject.SetActive(true);
            var key = GachaTimelineMath.Current(actor.Group._characterMotionKeys.thisList, gates.Spec.EntryFrame);
            actor.Sampler.Sample(key, gates.EntryTime);
            positions[slot] = actor.Character.Position.position;
            actor.Character.gameObject.SetActive(false);
            actor.Sampler.Reset();
        }
        _stage.CaptureInitialPositions(positions);
    }

    private static UnityEngine.Object LoadStageAsset(UmaDatabaseEntry entry, Type type)
    {
        if (!File.Exists(entry.Path)) throw new FileNotFoundException("Stage asset is not local: " + entry.Name);
        string leaf = Path.GetFileName(entry.Name);
        var candidates = UmaAssetManager.LoadAssetBundle(entry).LoadAllAssets(type)
            .Where(asset => string.Equals(asset.name, leaf, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (candidates.Length != 1) throw new InvalidOperationException("Expected one native stage asset: " + entry.Name);
        return candidates[0];
    }

    private bool TryReuseSelectedRig(Cut cut, TimelineCharacterGroupData group, GachaModelSelection model, out ActorRig rig)
    {
        rig = null;
        if (!group._characterKeys._useLoadedModel || cut.Spec.ResultIndex < 0) return false;
        string prefix = "result:" + cut.Spec.ResultIndex + ":";
        rig = _rigs.Where(pair => pair.Key.StartsWith(prefix, StringComparison.Ordinal)).Select(pair => pair.Value)
            .FirstOrDefault(value => value.Model.Character.Id == model.Character.Id
                && value.Model.DressId == model.DressId && value.Model.HeadCostumeId == model.HeadCostumeId
                && !cut.Actors.Any(actor => ReferenceEquals(actor.Rig, value)));
        return rig != null;
    }

    private void AddCut(GachaPreviewCut specification, UmaDatabaseEntry entry)
    {
        var prefab = UmaAssetManager.LoadAssetBundle(entry).LoadAllAssets<GameObject>()
            .SingleOrDefault(p => p.GetComponent<CutInTimelineController>() != null);
        var data = prefab != null ? prefab.GetComponent<CutInTimelineController>()._data : null;
        if (data == null) throw new InvalidOperationException("No native cut-in data in " + entry.Name);
        var sheets = data._worksheetList.Where(s => s != null && s._enableAtRuntime).ToArray();
        if (sheets.Length != 1) throw new NotSupportedException("Replay requires one runtime worksheet: " + entry.Name);
        float duration = sheets[0]._endTimeLength > 0 ? sheets[0]._endTimeLength : data._timeLength;
        if (!(duration > 0)) throw new InvalidOperationException("Invalid authored cut duration: " + entry.Name);
        float entryTime = GachaTimelineMath.Seconds(specification.EntryFrame);
        float end = GachaTimelineMath.EndTime(duration);
        if (entryTime >= end) throw new InvalidOperationException("Native entry frame exceeds cut duration: " + entry.Name);
        var cut = new Cut
        {
            Spec = specification, Entry = entry, Data = data, Sheet = Instantiate(sheets[0]),
            Start = Duration, EntryTime = entryTime, Duration = end - entryTime
        };
        _cuts.Add(cut);
        Duration += cut.Duration;
    }

    private void ValidateCut(Cut cut)
    {
        if (cut.Sheet._cameraMotionKeys.thisList.Count == 0) throw new NotSupportedException("No authored motion camera: " + cut.Entry.Name);
        if (cut.Sheet._timeScaleList.thisList.Count != 0)
        {
            if (Request != null && Request.IsStandaloneCutIn) Warn("Standalone cut-in ignores timescale curve: " + cut.Entry.Name);
            else throw new NotSupportedException("Cut-in timescale curves are not implemented: " + cut.Entry.Name);
        }
        if (cut.Sheet._multiCameraList.Count != 0 || cut.Sheet._monitorCameraList.Count != 0)
        {
            if (Request != null && Request.IsStandaloneCutIn) Warn("Standalone cut-in ignores extra cameras: " + cut.Entry.Name);
            else throw new NotSupportedException("This reveal requires unsupported additional cameras: " + cut.Entry.Name);
        }
    }

    private void ResolvePersonalityMotions(TimelineCharacterGroupData group, CharaEntry character, CutInTimelineData data)
    {
        var keys = group._characterMotionKeys.thisList;
        if (!keys.Any(k => k._isUseTypeMotion)) return;
        int personality = 0;
        if (data.SkillSettings != null)
        {
            // SkillCutSettings.get_SceneId 0x484FF30 maps rule 1->3 (Gacha), 2->4 (VS), 3->6 (LimitBreak).
            int rule = (int)data.SkillSettings.CharaTypeRule;
            int sceneId = rule == 1 ? 3 : rule == 2 ? 4 : rule == 3 ? 6 : -1;
            if (sceneId == 3 || (Request != null && Request.IsStandaloneCutIn && sceneId > 0))
            {
                personality = UmaDatabaseController.Instance.ReadCutInCharaType(character.Id, sceneId, data.SkillSettings.CutId, 0);
            }
            else if (Request == null || !Request.IsStandaloneCutIn)
            {
                throw new NotSupportedException("Unsupported character motion rule.");
            }
        }
        else if (Request == null || !Request.IsStandaloneCutIn)
        {
            throw new NotSupportedException("Unsupported character motion rule.");
        }
        // Native ResourcePath.GetGachaCharaMotionPath 0x52A5E00 -> 0x52D7CE0, then type00 fallback.
        for (int i = 0; i < keys.Count; i++)
        {
            var source = keys[i];
            if (!source._isUseTypeMotion) continue;
            // Do not mutate the cached authored asset: copy the key and the one overridden clip array.
            var copy = JsonUtility.FromJson<TimelineKeyCharacterMotionData>(JsonUtility.ToJson(source));
            copy._bodyClips = new List<AnimationClip>(source._bodyClips);
            copy._facialClip = source._facialClip; copy._earClip = source._earClip; copy._positionClip = source._positionClip;
            copy._bodyClips[0] = ResolveTypeClip(source._bodyClipName, personality, source._bodyClips[0]);
            copy._positionClip = ResolveTypeClip(source._positionClipName, personality, source._positionClip);
            copy._facialClip = ResolveTypeAsset(source._facialClipName, personality, source._facialClip);
            copy._earClip = ResolveTypeAsset(source._earClipName, personality, source._earClip);
            // Each cut owns an instantiated worksheet, so these are session-local serialized keys.
            keys[i] = copy;
        }
    }

    private static AnimationClip ResolveTypeClip(string name, int personality, AnimationClip original)
        => ResolveTypeAsset(name, personality, original) as AnimationClip;

    private static bool TryResolveTypeEntry(string name, int personality,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index, out UmaDatabaseEntry entry, out string candidate)
    {
        entry = null; candidate = null;
        if (string.IsNullOrEmpty(name) || index == null) return false;
        string normalized = name.Replace('\\', '/').ToLowerInvariant();
        candidate = System.Text.RegularExpressions.Regex.Replace(normalized, "type[0-9]+", "type" + personality.ToString("D2"));
        if (index.TryGetValue(candidate, out entry)) return true;
        candidate = System.Text.RegularExpressions.Regex.Replace(normalized, "type[0-9]+", "type00");
        return index.TryGetValue(candidate, out entry);
    }

    private static UnityEngine.Object ResolveTypeAsset(string name, int personality, UnityEngine.Object original)
    {
        if (!TryResolveTypeEntry(name, personality, UmaViewerMain.Instance.AbList, out var entry, out var candidate)) return original;
        if (!File.Exists(entry.Path)) throw new FileNotFoundException(candidate);
        var bundle = UmaAssetManager.LoadAssetBundle(entry);
        return bundle.LoadAllAssets().FirstOrDefault(a => original == null || a.GetType() == original.GetType()) ?? original;
    }

    internal static IEnumerable<string> CollectPersonalityMotionKeys(TimelineCharacterGroupData group, CharaEntry character,
        CutInTimelineData data, IReadOnlyDictionary<string, UmaDatabaseEntry> index,
        Func<int, int, int, int, int> readCharaType, bool standalone)
    {
        var keys = group?._characterMotionKeys?.thisList;
        if (keys == null || !keys.Any(k => k._isUseTypeMotion)) yield break;
        int personality = 0;
        if (data?.SkillSettings != null)
        {
            int rule = (int)data.SkillSettings.CharaTypeRule;
            int sceneId = rule == 1 ? 3 : rule == 2 ? 4 : rule == 3 ? 6 : -1;
            if (sceneId == 3 || (standalone && sceneId > 0))
                personality = readCharaType(character.Id, sceneId, data.SkillSettings.CutId, 0);
            else if (!standalone) yield break;
        }
        else if (!standalone) yield break;
        foreach (var source in keys)
        {
            if (!source._isUseTypeMotion) continue;
            foreach (string name in new[] { source._bodyClipName, source._positionClipName, source._facialClipName, source._earClipName })
                if (TryResolveTypeEntry(name, personality, index, out var entry, out _)) yield return entry.Name;
        }
    }

    private Transform FindBone(Cut cut, int index, string bone)
    {
        var actor = cut.Actors.FirstOrDefault(a => a.Group._characterKeys._charaIndex == index);
        return actor?.Character.FindBoneByName(bone);
    }

    private void Update() => Advance(Time.deltaTime);

    public void Advance(float deltaTime)
    {
        if (IsLoading || _released || _paused || _suspendedForReplacement || (!IsPlaying && !IsWaiting && !IsComplete)) return;
        if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0)
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        float speedAtEntry = Speed;
        double remaining = (double)deltaTime * speedAtEntry;
        bool waitEntryEyesEvaluated = false;
        try
        {
            if (IsComplete)
            {
                if (HasPendingAudio)
                {
                    _audio?.EvaluateDuringWait((float)remaining, true, Speed);
                    _bgm?.Evaluate(_audio?.AudioTimeSeconds ?? PresentationSeconds, true, Speed);
                }
                return;
            }
            do
            {
                if (IsWaiting)
                {
                    // A newly reached wait already consumed this segment's complete eye
                    // budget in Evaluate. Do not reapply its absolute/reset flags or dispatch
                    // another locator edge for the same Advance's presentation overshoot.
                    float interpolationDelta = speedAtEntry > 0 ? (float)(remaining / speedAtEntry) : 0;
                    PresentationSeconds += (float)remaining;
                    _audio?.EvaluateDuringWait((float)remaining, true, Speed);
                    _bgm?.Evaluate(_audio?.AudioTimeSeconds ?? PresentationSeconds, true, Speed);
                    EvaluatePresentation((float)remaining);
                    if (!waitEntryEyesEvaluated) RefreshHeldEyes((float)remaining, interpolationDelta);
                    if (_waitingForVoice && _audio?.HasPendingVoice != true)
                    {
                        // R3_1 waits for both voice and the companion Animator's out state.
                        if (_comment?.IsVisible == true && !_comment.IsExiting) _comment.PlayOut(PresentationSeconds);
                        Continue();
                    }
                    break;
                }
                double segmentBudget = remaining;
                float old = TimeSeconds;
                double target = Math.Min(Duration, _clock + remaining);
                int following = _cuts.FindIndex(cut => cut.Start > TimeSeconds);
                if (following >= 0) target = Math.Min(target, _cuts[following].Start);
                float next = (float)target;
                bool waiting = TryWait(old, ref next);
                if (waiting) target = next;
                double elapsed = Math.Max(0, target - _clock);
                PresentationSeconds += (float)elapsed;
                _clock = target;
                TimeSeconds = next;
                remaining = Math.Max(0, remaining - elapsed);
                // Deliver outgoing-cut presentation commands before selecting the next cut.
                // Its event timestamps use the old cut's real entry clock, not wait overshoot.
                if (_currentCut >= 0 && following >= 0 && next >= _cuts[following].Start)
                    EvaluatePresentation((float)elapsed);
                IsWaiting = waiting;
                IsPlaying = !waiting;
                // WaitTap/WaitVoiceEnd hold cut time, not the model clock (0x4704C20 /
                // 0x4704E00 -> AfterUpdate0x4B15790). The entry pose gets the entire
                // unconsumed segment's eye delta once; body/springs still get only elapsed.
                // Earlier cut-boundary evaluations retain their existing substep semantics.
                float eyeDelta = (float)(waiting ? segmentBudget : elapsed);
                Evaluate((float)elapsed, false, eyeModelDelta: eyeDelta,
                    eyeInterpolationDelta: speedAtEntry > 0 ? eyeDelta / speedAtEntry : 0);
                waitEntryEyesEvaluated = waiting;
                if (next >= Duration && !waiting)
                {
                    IsComplete = true; IsPlaying = false;
                    _audio?.Complete();
                    // The viewer returns to its selector at terminal completion, i.e. exits
                    // this gacha view. Per-cut completion never stops scene BGM.
                    _bgm?.BeginExit();
                    break;
                }
                if (!waiting && elapsed == 0) break;
            }
            while (remaining > 0);
        }
        catch (Exception exception)
        {
            Error = exception.Message;
            Debug.LogError("[GachaReplay] " + exception);
            Release();
        }
    }

    private void RefreshHeldEyes(float modelDelta, float interpolationDelta)
    {
        if (_currentCut < 0 || _currentCut >= _cuts.Count) return;
        var cut = _cuts[_currentCut];
        int frame = GachaTimelineMath.Frame(cut.EntryTime + TimeSeconds - cut.Start);
        // UpdateView0x3217510 -> ExternalUpdate0x482BFA0 keeps eye/model clocks alive
        // during WaitTap0x4704C20 / WaitVoiceEnd0x4704E00. Do not call Evaluate here:
        // full character evaluation would reset facial/spring rest poses on a held cut.
        foreach (var actor in cut.Actors)
        {
            if (actor.Character == null || !actor.Character.gameObject.activeInHierarchy
                || actor.Sampler == null || !actor.Sampler.EyeHighlight.AnimationsPrepared) continue;
            var key = GachaTimelineMath.Current(actor.Group._characterKeys.thisList, frame);
            if (key == null || !key._visible) continue;
            // Last writer for this wait tick: presentation may restore material blocks;
            // refreshed eye arrays must remain published without replaying presentation events.
            actor.Sampler.RefreshHeldEyes(modelDelta, interpolationDelta, key.IsEyePupli);
        }
    }

    private bool TryWait(float old, ref float next)
    {
        foreach (var cut in _cuts)
            foreach (var key in cut.Sheet._eventKeys.thisList)
            {
                float at = cut.Start + GachaTimelineMath.Seconds(key._frame) - cut.EntryTime;
                string id = cut.Spec.InstanceId + ":" + key._frame;
                bool tap = key.eventList.Any(e => e.eventId == 7);
                bool voice = key.eventList.Any(e => e.eventId == 10);
                if (key._frame < cut.Spec.EntryFrame || at < old || at > next || _waitsPassed.Contains(id) || (!tap && !voice)) continue;
                _waitingForVoice = voice && !tap;
                _waitsPassed.Add(id); next = at; return true;
            }
        return false;
    }

    private void Evaluate(float delta, bool seeking, bool validationOnly = false,
        float? eyeModelDelta = null, float? eyeInterpolationDelta = null)
    {
        if (_camera == null || _cuts.Count == 0) return;
        int selected = Math.Max(0, _cuts.FindLastIndex(c => c.Start <= TimeSeconds));
        var cut = _cuts[selected];
        float local = cut.EntryTime + Mathf.Clamp(TimeSeconds - cut.Start, 0, cut.Duration);
        int frame = GachaTimelineMath.Frame(local);
        if (_currentCut != selected || seeking)
        {
            foreach (var actor in _actors)
            {
                actor.Character.gameObject.SetActive(false);
                actor.Sampler.Reset();
            }
            foreach (var other in _cuts)
            {
                foreach (var prefab in other.Prefabs) { prefab.Reset(); prefab.Root.SetActive(false); }
                foreach (var prop in other.Props) { prop.Reset(); prop.Root.SetActive(false); }
                foreach (var board in other.BoardPolygons) board.SetActive(false);
                foreach (var position in other.Positions.Values) position.Reset();
            }
            _currentCut = selected;
            // Each cut-in creates its own background camera, so an earlier cut's authored
            // colour does not carry over; rewinding likewise restarts from the engine default.
            _camera.backgroundColor = _underlayDefault;
            _cutPresentationStart = PresentationSeconds - (local - cut.EntryTime);
            _stage?.Enter(cut.Spec);
            _nameplate?.Hide();
            _comment?.Hide();
            _nameplateResult = -1;
        }
        ResultIndex = cut.Spec.ResultIndex;
        Entry = ResultIndex >= 0 && ResultIndex < Request.Results.Count ? Request.Results[ResultIndex] : null;
        CurrentCutName = Path.GetFileName(cut.Entry.Name);
        int simulationTick = checked(++_simulationTick);
        foreach (var position in cut.Positions)
            position.Value.Sample(GachaTimelineMath.Current(position.Key._characterMotionKeys.thisList, frame), local);
        foreach (var actor in cut.Actors)
        {
            var keys = actor.Group._characterKeys.thisList;
            var key = GachaTimelineMath.Current(keys, frame);
            bool visible = key != null && key._visible;
            bool newlyVisible = visible && !actor.Character.gameObject.activeSelf;
            actor.Character.gameObject.SetActive(visible);
            if (!visible) continue;
            actor.SpringOwner.PrepareFrame(simulationTick);
            actor.Sampler.Sample(GachaTimelineMath.Current(actor.Group._characterMotionKeys.thisList, frame), local,
                eyeModelDelta ?? delta, eyeInterpolationDelta ?? (Speed > 0 ? delta / Speed : 0));
            Vector3 defaultPosition = _stage?.GetInitialPosition(actor.Group, cut.Spec) ?? Vector3.zero;
            actor.Character.transform.localPosition = (key._usePosition ? key._pos : Vector3.zero) + defaultPosition;
            if (key._useRotation) actor.Character.transform.localRotation = Quaternion.Euler(key._rot);
            if (cut.Positions.TryGetValue(actor.Group, out var actorPosition))
                actorPosition.ApplyTo(actor.Character.transform, transform.TransformVector(defaultPosition));
            float totalScale = GachaTimelineMath.CharacterTotalScale(actor.Character.BodyScale, key._isEnableHeightScale, key._heightScale);
            actor.Character.Position.localScale = Vector3.one * totalScale;
            _presentation.ApplyCharacter(actor.Character, actor.Group, local);
            actor.Sampler.ApplyEyeParameters(key.IsEyePupli);
            // Rebase history only after the destination animation, formation and height are applied.
            bool resetSprings = actor.Sampler.ConsumeSpringReset() || newlyVisible;
            actor.SpringOwner.SolveFrame(simulationTick, resetSprings ? 0 : delta, resetSprings);
            actor.Sampler.PublishFaceBasis();
            if (delta > 0)
            {
                actor.Character.HeadShaderEffectData?.updateUV(delta);
                actor.Character.BodyShaderEffectData?.updateUV(delta);
            }
        }
        if (!validationOnly && UmaViewerBuilder.Instance != null)
        {
            var activeCutActor = cut.Actors.FirstOrDefault(a => a.Character != null && a.Character.gameObject.activeSelf)?.Character;
            if (activeCutActor != null) UmaViewerBuilder.Instance.CurrentUMAContainer = activeCutActor;
        }
        foreach (var prefab in cut.Prefabs) if (prefab.IsBackground) prefab.Evaluate(local);
        _stage?.Evaluate(local);
        float cameraLocal = _stage != null ? _stage.CameraState.CameraMotionTime : local;
        var cameraKey = GachaTimelineMath.Current(cut.Sheet._cameraMotionKeys.thisList, GachaTimelineMath.Frame(cameraLocal));
        if (cameraKey?._clip != null)
        {
            float cameraTime = GachaTimelineMath.MotionTime(cameraLocal, cameraKey._frame, cameraKey._motionHeadTime,
                cameraKey._playSpeed, null, null, null, cameraKey._clip.length, cameraKey._loop);
            _cameraSampler.Sample(cameraKey._clip, cameraTime);
            var scale = _cameraMotion.localScale;
            if (scale.y <= 0.0001f)
            {
                _keptPosition = _cameraMotion.localPosition; _keptRotation = _cameraMotion.localRotation; _keptScale = scale;
            }
            var targetKeys = cut.Sheet._cameraTargetCharaKeys;
            var targetKey = GachaTimelineMath.Current(targetKeys.thisList, frame);
            int groupIndex = targetKey != null && targetKey._useTargetCharacter ? targetKey._targetCharacterId : targetKeys._targetCharacterId;
            var targetGroup = groupIndex >= 0 && groupIndex < cut.Sheet._characterList.Count ? cut.Sheet._characterList[groupIndex] : null;
            var targetActor = cut.Actors.FirstOrDefault(a => ReferenceEquals(a.Group, targetGroup));
            var targetPosition = targetGroup != null && cut.Positions.TryGetValue(targetGroup, out var positionSampler)
                ? positionSampler.Locator : null;
            // October GetCharaFollowInfo0x4B77940 reads the separately sampled position
            // locator, including hidden camera target groups; container placement is not it.
            Vector3 followPosition = targetPosition != null ? targetPosition.localPosition : Vector3.zero;
            Quaternion followRotation = targetPosition != null ? targetPosition.localRotation : Quaternion.identity;
            var targetCharacterKey = targetActor != null
                ? GachaTimelineMath.Current(targetActor.Group._characterKeys.thisList, frame) : null;
            // GetCameraScale 0x482DCD0 -> GetTotalScale 0x4C9C150 uses the actor's height-ratio total scale.
            float followScale = targetActor == null ? 1f
                : targetCharacterKey != null
                    ? GachaTimelineMath.CharacterTotalScale(targetActor.Character.BodyScale, targetCharacterKey._isEnableHeightScale, targetCharacterKey._heightScale)
                    : targetActor.Character.BodyScale;
            // CutInHelper.UpdateFollowCamera 0x46FA950 follows the position-locator's LOCAL pose;
            // GetCameraScale 0x482DCD0 separately scales the camera root, not the follow translation.
            Vector3 defaultPosition = _stage != null && targetGroup != null
                ? _stage.GetInitialPosition(targetGroup, cut.Spec) : Vector3.zero;
            Vector3 cameraPosition = GachaStageCamera.ComposePosition(_stage?.CameraOffset ?? Vector3.zero,
                followPosition, followRotation, followScale, _keptPosition, _keptRotation, _cameraChildPosition, defaultPosition);
            _camera.transform.SetPositionAndRotation(transform.TransformPoint(cameraPosition),
                transform.rotation * followRotation * _keptRotation * _cameraChildRotation);
            _camera.fieldOfView = GachaTimelineMath.CameraFov(_keptScale, _defaultFov, 0);
            UpdateCameraAttachment(_stage?.CameraOffset ?? Vector3.zero,
                followPosition, followRotation, followScale, defaultPosition);
        }
        var cameraParam = GachaTimelineMath.Current(cut.Sheet._cameraParamKeys.thisList, frame);
        if (cameraParam?._nearClipPlane?._isValid == true) _camera.nearClipPlane = cameraParam._nearClipPlane._value;
        if (cameraParam?._farClipPlane?._isValid == true) _camera.farClipPlane = cameraParam._farClipPlane._value;
        if (GachaCameraBackground.TryEvaluate(cut.Sheet.CameraBackGroundKeys, local, out var underlay))
            _camera.backgroundColor = underlay;
        var visibleActor = cut.Actors.FirstOrDefault(a => a.Character.gameObject.activeSelf);
        if (visibleActor != null) UmaViewerBuilder.Instance.CurrentUMAContainer = visibleActor.Character;
        foreach (var prop in cut.Props) prop.Evaluate(local);
        foreach (var prefab in cut.Prefabs) if (!prefab.IsBackground) prefab.Evaluate(local);
        foreach (var board in cut.BoardPolygons)
        {
            board.ReloadCheck(frame);
            board.AlterUpdate(frame);
            board.AlterLateUpdate();
        }
        _presentation.Evaluate(cut.Data, cut.Sheet, local, cut.Actors.Where(a => a.Character.gameObject.activeSelf).Select(a => a.Character));
        if (!validationOnly)
        {
            _audio?.Evaluate(TimeSeconds, !_paused && (IsPlaying || IsWaiting), Speed, seeking, IsWaiting);
            _bgm?.Evaluate(_audio?.AudioTimeSeconds ?? PresentationSeconds, !_paused && (IsPlaying || IsWaiting), Speed, seeking);
            if (seeking) _presentationEvents.Clear();
            EvaluatePresentation(delta);
        }
        if (_stage != null && _stage.CameraState.JumpFrame >= 0)
        {
            float target = cut.Start + GachaTimelineMath.Seconds(_stage.CameraState.JumpFrame) - cut.EntryTime;
            if (target > TimeSeconds && target <= cut.Start + cut.Duration)
            {
                _clock = TimeSeconds = target;
                Evaluate(0, false, validationOnly);
            }
        }
    }

    [Serializable]
    private sealed class SimpleCommand
    {
        public string StringParam;
        public float FloatParam;
    }

    [Serializable]
    private sealed class TapJumpCommand { public int JumpFrame = -1; }

    private static bool IsCommentTrack(TimelineEffectData effect)
        => effect?._keys?.IsFlash == true && string.Equals(
            Path.GetFileName((effect._keys.FlashName ?? "").Replace((char)92, '/')),
            GachaCommentOverlay.FlashName, StringComparison.OrdinalIgnoreCase);

    private void EvaluateComment(Cut cut, int frame)
    {
        if (_comment == null) return;
        for (int track = 0; track < cut.Sheet._effectList.Count; track++)
        {
            var effect = cut.Sheet._effectList[track];
            if (!IsCommentTrack(effect) || !GachaPreviewConditions.Matches(effect._keys, Request, cut.Spec.ResultIndex)) continue;
            for (int index = 0; index < effect._keys.thisList.Count; index++)
            {
                var key = effect._keys.thisList[index];
                int at = key._frame + effect._keys._delayFrame;
                if (at > frame) break;
                if (at < cut.Spec.EntryFrame) continue;
                string identity = cut.Spec.InstanceId + ":flash:" + track + ":" + index;
                if (!_presentationEvents.Add(identity)) continue;
                float eventTime = _cutPresentationStart + GachaTimelineMath.Seconds(at) - cut.EntryTime;
                if (key._play)
                {
                    if (key.PlayLabel == "out") _comment?.PlayOut(eventTime);
                    else if (key.PlayLabel == "in" && cut.Spec.ResultIndex >= 0 && cut.Spec.ResultIndex < Request.Results.Count)
                    {
                        if (_comment?.PlayIn(Request.Results[cut.Spec.ResultIndex], eventTime) != true)
                            throw new InvalidOperationException("Required native SSR comment could not start.");
                    }
                    else throw new NotSupportedException("Unsupported native comment label: " + key.PlayLabel);
                }
                if (key._hide || key._stop) _comment?.Hide();
            }
        }
        _comment?.SetTime(PresentationSeconds);
    }

    private void EvaluatePresentation(float delta)
    {
        if (_currentCut < 0) return;
        var cut = _cuts[_currentCut];
        float local = cut.EntryTime + TimeSeconds - cut.Start;
        int frame = GachaTimelineMath.Frame(local);
        TapJumpFrame = -1;
        foreach (var key in cut.Sheet._eventKeys.thisList)
        {
            if (key._frame > frame) break;
            for (int index = 0; index < key.eventList.Count; index++)
            {
                var command = key.eventList[index];
                if (command.eventId == 8)
                {
                    TapJumpFrame = JsonUtility.FromJson<TapJumpCommand>(command.serializedParamter).JumpFrame;
                    continue;
                }
                if (command.eventId != 99) continue;
                string identity = cut.Spec.InstanceId + ":" + key._frame + ":" + index;
                if (!_presentationEvents.Add(identity)) continue;
                var parameter = JsonUtility.FromJson<SimpleCommand>(command.serializedParamter);
                float eventTime = _cutPresentationStart + GachaTimelineMath.Seconds(key._frame) - cut.EntryTime;
                if (parameter.StringParam == "CharaNameFlashIn" && cut.Spec.ResultIndex >= 0 && cut.Spec.ResultIndex < Request.Results.Count)
                {
                    _nameplateResult = cut.Spec.ResultIndex;
                    _nameplateStartedAt = eventTime;
                }
                else if (parameter.StringParam == "CharaNameFlashOut")
                {
                    _nameplateResult = -1;
                    _nameplate?.Hide();
                }
                PresentationCommand?.Invoke(parameter.StringParam, cut.Spec.ResultIndex, eventTime);
            }
        }
        if (_nameplateResult >= 0 && _nameplateResult < Request.Results.Count)
            _nameplate?.Show(Request.Results[_nameplateResult], Mathf.Max(0, PresentationSeconds - _nameplateStartedAt));
        EvaluateComment(cut, frame);
    }

    public void PlayPause()
    {
        if (IsLoading || _released) return;
        if (IsComplete && !HasPendingAudio) { Restart(); return; }
        _paused = !_paused;
        IsPlaying = !_paused && !IsWaiting && !IsComplete;
        _audio?.SetPlaybackState(!_paused, Speed);
        _bgm?.SetPlaybackState(!_paused, Speed);
    }
    public void Continue()
    {
        if (_released || IsLoading) return;
        if (_waitingForVoice && (_audio?.HasPendingVoice == true || _comment?.HasPendingStart == true
            || (_comment?.IsVisible == true && !_comment.IsExitComplete))) return;
        _paused = false; _waitingForVoice = false; IsWaiting = false; IsPlaying = true;
    }
    public void Skip()
    {
        if (!CanSkip || _released) return;
        var cut = _cuts[_currentCut];
        float target = cut.Start + GachaTimelineMath.Seconds(TapJumpFrame) - cut.EntryTime;
        if (target <= TimeSeconds || target > cut.Start + cut.Duration) return;
        bool paused = _paused;
        Seek(target);
        _paused = paused;
        IsPlaying = !paused;
    }
    public void Restart()
    {
        if (IsLoading || _released) return;
        _waitsPassed.Clear(); IsComplete = IsWaiting = _paused = _waitingForVoice = false; IsPlaying = true;
        _clock = TimeSeconds = PresentationSeconds = 0; Evaluate(0, true);
    }
    public void Seek(float seconds)
    {
        if (IsLoading || _released) return;
        if (float.IsNaN(seconds) || float.IsInfinity(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
        IsPlaying = IsWaiting = _waitingForVoice = false;
        _paused = true;
        _clock = TimeSeconds = Mathf.Clamp(seconds, 0, Duration);
        PresentationSeconds = TimeSeconds;
        IsComplete = TimeSeconds >= Duration;
        _waitsPassed.Clear();
        Evaluate(0, true);
        // Endpoint seeking stays paused, but must initiate the same retained audio tails as
        // natural completion. Resume drains them without restarting the cut or firing its keys.
        if (IsComplete) { _audio?.Complete(); _bgm?.BeginExit(); }
    }
    public void SetSpeed(float speed) { if (speed > 0 && !float.IsNaN(speed) && !float.IsInfinity(speed)) Speed = speed; }
    public void Stop()
    {
        _cancelled = true; IsPlaying = IsWaiting = false;
        (_loadingWork as IDisposable)?.Dispose();
        _loadingWork = null;
        StopAllCoroutines();
        Release();
    }
    private void Warn(string message) { if (!_warnings.Contains(message)) _warnings.Add(message); }

    private void TranslateStandaloneShaders(GameObject root)
    {
        if (root == null) return;
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            var shared = renderer.sharedMaterials;
            if (shared == null || shared.Length == 0) continue;
            bool changed = false;
            var updated = new Material[shared.Length];
            for (int i = 0; i < shared.Length; i++)
            {
                var src = shared[i];
                if (!src || !src.shader)
                {
                    updated[i] = src;
                    continue;
                }
                string shaderName = src.shader.name ?? string.Empty;
                if (shaderName.StartsWith("Gallop/", StringComparison.Ordinal) ||
                    shaderName.StartsWith("Cygames/", StringComparison.Ordinal))
                {
                    try
                    {
                        var resolved = Gallop.Live.StageController.ResolveNativeShader(src.shader);
                        if (resolved != null)
                        {
                            var clone = new Material(src);
                            int queue = clone.renderQueue;
                            clone.shader = resolved;
                            clone.renderQueue = queue;
                            _instancedMaterials.Add(clone);
                            updated[i] = clone;
                            changed = true;
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        Warn("Shader fallback on " + src.name + " (" + shaderName + "): " + ex.Message);
                    }
                }
                updated[i] = src;
            }
            if (changed) renderer.sharedMaterials = updated;
        }
    }
    private void OnDestroy() { Release(); }
    private void Release()
    {
        if (_released) return;
        _released = true;
        IsLoading = IsPlaying = IsWaiting = IsComplete = _paused = _waitingForVoice = false;
        _camera?.gameObject.SetActive(false);
        foreach (var actor in _actors) if (actor.Character != null) actor.Character.gameObject.SetActive(false);
        try
        {
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= BeginWaterCamera;
            Cleanup(() => _waterRenderer?.Uninstall());
            _waterRenderer = null;
            _waters = Array.Empty<Gallop.PoolWater>();
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= BeginMirrorCamera;
            Cleanup(() => _mirrorRenderer?.Uninstall());
            _mirrorRenderer = null;
            foreach (var mirror in GetComponentsInChildren<Gallop.MirrorReflection>(true))
                if (mirror != null) Cleanup(mirror.ReleaseResources);
            _mirrors = Array.Empty<Gallop.MirrorReflection>();
            _mirrorCasters = Array.Empty<Renderer>();
            _mirrorBlurShader = null;
            foreach (var cut in _cuts)
            {
                foreach (var prefab in cut.Prefabs) Cleanup(prefab.Dispose);
                foreach (var prop in cut.Props) Cleanup(prop.Dispose);
                foreach (var board in cut.BoardPolygons) Cleanup(board.Dispose);
                cut.BoardPolygons.Clear();
                foreach (var position in cut.Positions.Values) Cleanup(position.Dispose);
                cut.Positions.Clear();
                if (cut.Sheet != null) Destroy(cut.Sheet);
            }
            foreach (var actor in _actors)
            {
                Cleanup(() => actor.SpringOwner?.Dispose());
                Cleanup(() => actor.Sampler?.Dispose());
                if (actor.Character != null) Destroy(actor.Character.gameObject);
            }
            Cleanup(() => _cameraSampler?.Dispose());
            Cleanup(() => _nameplate?.Dispose());
            Cleanup(() => _comment?.Dispose());
            Cleanup(() => _audio?.Dispose());
            Cleanup(() => _bgm?.Dispose());
            _bgm = null;
            Cleanup(() => _presentation?.Dispose());
            Cleanup(() => _stage?.Dispose());
            if (_cameraAttachment != null)
            {
                if (Application.isPlaying) Destroy(_cameraAttachment.gameObject);
                else DestroyImmediate(_cameraAttachment.gameObject);
                _cameraAttachment = null;
            }
            if (_cameraMotion != null) Destroy(_cameraMotion.gameObject);
            if (_camera != null) Destroy(_camera.gameObject);
            if (_pendingCharacter != null) Destroy(_pendingCharacter.gameObject);
            for (int i = _instancedMaterials.Count - 1; i >= 0; i--)
                if (_instancedMaterials[i] != null) Destroy(_instancedMaterials[i]);
            _instancedMaterials.Clear();
        }
        finally
        {
            foreach (var saved in _savedCameras) if (saved.camera != null) saved.camera.enabled = saved.enabled;
            foreach (var saved in _savedCameraControls) if (saved.controller != null) saved.controller.enabled = saved.enabled;
            if (_snapshotCaptured)
            {
                if (_previousCharacter != null) _previousCharacter.gameObject.SetActive(_previousCharacterActive);
                if (UmaViewerBuilder.Instance != null)
                {
                    UmaViewerBuilder.Instance.CurrentUMAContainer = _previousCharacter;
                    UmaViewerBuilder.Instance.CurrentHead = _previousHead;
                }
            }
            if (!_replacementCommitted && _heldSession != null && !_heldSession._released)
                _heldSession.SuspendForReplacement(false);
            _heldSession = null;
            if (Active == this) Active = null;
        }
    }

    private void Cleanup(Action cleanup)
    {
        try { cleanup(); }
        catch (Exception exception) { Warn("Replay cleanup: " + exception.Message); Debug.LogException(exception); }
    }

    internal static bool CanDownloadGachaAssets()
    {
#if UNITY_EDITOR
        if (Config.LocalRehearsal) return false;
#endif
        var config = Config.Instance;
        return config != null && config.Region == Region.Jp
            && config.DownloadMissingResources
            && !string.IsNullOrWhiteSpace(config.MainPath);
    }

    internal static List<UmaDatabaseEntry> CollectMissingGachaAssets(GachaPreviewRequest request,
        IReadOnlyList<GachaPreviewCut> sequence, IReadOnlyDictionary<string, UmaDatabaseEntry> index)
    {
        if (request == null || sequence == null || index == null) return new List<UmaDatabaseEntry>();
        var roots = new List<string>(sequence.Select(c => c.AssetKey));
        foreach (var result in request.Results)
        {
            if (result?.RequiredAssets != null)
                foreach (var asset in result.RequiredAssets) roots.Add(asset.Name);
            if (result != null && !request.CutInOnly)
            {
                roots.Add(GachaNameplatePresenter.NameTexturePath(result.CharaId, result.Rarity));
                roots.Add(GachaNameplatePresenter.ActionPath(result.Rarity));
                if (result.Rarity >= 3)
                {
                    roots.Add(GachaCommentOverlay.CommentTexturePath(result.CardId));
                    roots.Add(GachaCommentOverlay.FlashPath);
                    roots.Add(GachaCommentOverlay.CompanionPath);
                }
            }
        }
        try
        {
            foreach (var stageAsset in GachaStageController.RequiredAssets(request, index))
                roots.Add(stageAsset.Name);
        }
        catch { /* stage assets may be absent for standalone cut-in or partial fixtures */ }
        if (!request.IncludeIntroduction && !request.CutInOnly && !request.IsStandaloneCutIn)
        {
            string layoutName = request.DrawCount == 1 ? "gac_chr_gate_single_001" : "gac_chr_gate_001";
            roots.Add("cutt/cutin/skill/" + layoutName + "/" + layoutName);
        }
        if (!request.CutInOnly) roots.Add(NameplateFont);
        return CollectMissingBundleClosure(roots, index);
    }

    // Indexed Dynamic01 used by GachaNameplatePresenter.PrepareFont, not an AssetBundle.
    const string NameplateFont = "font/dynamic01.otf";

    internal static List<UmaDatabaseEntry> CollectMissingBundleClosure(IEnumerable<string> roots,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index, Func<UmaDatabaseEntry, bool> isLocal = null)
    {
        var missing = new List<UmaDatabaseEntry>();
        if (roots == null || index == null) return missing;
        var exists = isLocal ?? (entry => File.Exists(entry.Path));
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>(roots);
        while (pending.Count > 0)
        {
            string key = pending.Pop();
            if (string.IsNullOrWhiteSpace(key) || !visited.Add(key)) continue;
            if (!index.TryGetValue(key, out var entry) || entry == null || entry.Name != key) continue;
            if ((entry.IsAssetBundle || key == NameplateFont) && !exists(entry)) missing.Add(entry);
            if (string.IsNullOrEmpty(entry.Prerequisites)) continue;
            foreach (string dep in entry.Prerequisites.Split(';'))
                if (!string.IsNullOrWhiteSpace(dep)) pending.Push(dep);
        }
        return missing;
    }
}
