using Gallop;
using Gallop.Live;
using Gallop.Model.Component;
using RootMotion;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using UnityEngine;
using static SerializableBone;

public class UmaContainerCharacter : UmaContainer
{
    public CharaEntry CharaEntry;
    public DataRow CharaData;
    public GameObject Body;
    public GameObject Tail;
    public GameObject Head;
    public GameObject Hair;

    public TextureList TailTextures = new TextureList();

    [Header("Animator")]
    public Animator UmaAnimator;
    public AnimatorOverrideController OverrideController;
    public Animator UmaFaceAnimator;
    public AnimatorOverrideController FaceOverrideController;
    public bool isAnimatorControl;
    [NonSerialized] public bool ExternalAnimationClock;

    [Header("Body")]
    public GameObject UpBodyBone;
    public Vector3 UpBodyPosition;
    public Quaternion UpBodyRotation;
    public Dictionary<Transform, (Vector3 pos, Quaternion rot)> InitBoneTransform;

    // Preview builds this lazily. Native models capture all owned part transforms at merge,
    // including inactive non-skinned helpers; later props/effects must not replace those nodes.
    private Dictionary<string, Transform> _boneByNameCache;
    private Dictionary<string, Transform> _nativeFacialPathCache;

    public Transform FindBoneByName(string boneName)
    {
        if (string.IsNullOrEmpty(boneName)) return null;
        if (NativeLiveParts != null)
        {
            if (_boneByNameCache == null || !_boneByNameCache.TryGetValue(boneName, out var nativeBone)
                || !IsNativeModelTransform(nativeBone)) return null;
            return nativeBone;
        }
        if (_boneByNameCache == null || !_boneByNameCache.ContainsKey(boneName))
        {
            _boneByNameCache = new Dictionary<string, Transform>();
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (!_boneByNameCache.ContainsKey(t.name)) _boneByNameCache[t.name] = t;
        }
        _boneByNameCache.TryGetValue(boneName, out var bone);
        return bone;
    }

    internal void CopyNativeModelBones(IDictionary<string, Transform> destination)
    {
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed || _boneByNameCache == null)
            throw new InvalidOperationException("Native model transform inventory is not initialized.");
        foreach (var pair in _boneByNameCache)
            if (pair.Value != null && IsNativeModelTransform(pair.Value)) destination.Add(pair.Key, pair.Value);
    }

    [Header("Face")]
    public FaceDrivenKeyTarget FaceDrivenKeyTarget;
    public FaceEmotionKeyTarget FaceEmotionKeyTarget;
    public FaceOverrideData FaceOverrideData;
    public GameObject HeadBone;
    public Transform TrackTarget;
    public float EyeHeight;
    public bool EnableEyeTracking = true;
    public Material FaceMaterial;
    public FacialAdditiveMotionController FacialAdditiveController;
    private readonly Gallop.Live.LiveFaceLighting _liveFaceLighting = new Gallop.Live.LiveFaceLighting();

    public void SetLiveGlobalLightDirection(Vector3 direction)
    {
        _liveFaceLighting.SetGlobalDirection(direction, HeadBone != null ? HeadBone.transform : null);
    }

    public void SetLiveFacialToon(Gallop.Live.Cutt.FacialToonDataUpdateInfo info)
    {
        _liveFaceLighting.SetFacialToon(info, HeadBone != null ? HeadBone.transform : null);
    }

    public void UpdateLiveFaceLighting()
    {
        _liveFaceLighting.Apply(HeadBone != null ? HeadBone.transform : null);
    }

    public void ApplyNativeLiveFaceScale(float totalScale, bool isEnabledScaleAdjust)
    {
        if (_liveFaceLighting.Native == null) throw new InvalidOperationException("Native facial lighting has not been bound.");
        _liveFaceLighting.Native.ApplyScale(totalScale, isEnabledScaleAdjust);
    }

    [Header("Cheek")]
    public Texture CheekTex_0;
    public Texture CheekTex_1;
    public Texture CheekTex_2;

    [Header("Manga")]
    public List<GameObject> LeftMangaObject = new List<GameObject>();
    public List<GameObject> RightMangaObject = new List<GameObject>();
    private readonly List<int> _nativeMangaRenderQueueOffsets = new List<int>();
    private readonly List<Material[]> _nativeMangaMaterials = new List<Material[]>();
    private const int NativeMangaBaseRenderQueue = 2000; // MangameController..ctor 0x4B2ECE0

    [Header("Tear")]
    public GameObject StaticTear_L;
    public GameObject StaticTear_R;
    public GameObject TearPrefab_0;
    public GameObject TearPrefab_1;
    public List<TearController> TearControllers = new List<TearController>();
    public LiveNativeTearSurface NativeTearSurface { get; private set; }
    public LiveNativeEyeReflection NativeEyeReflection { get; private set; }
    public Func<bool> NativeIsEyeBlinking { get; set; }
    public Func<float> NativeCharacterAlpha { get; set; }
    public Func<float> NativeEngineTimeScale { get; set; }
    private Transform _nativeTearLocator;
    private bool _nativeStaticTearOrdered;

    [Header("Generic")]
    public bool IsGeneric = false;
    public string VarCostumeIdShort, VarCostumeIdLong, VarSkin, VarHeight, VarSocks, VarBust;
    public TextureList GenericBodyTextures = new TextureList();
    public Gallop.Live.LiveBodyTexturePlan ExactLiveBodyTextures { get; set; }
    public Gallop.Live.LiveLoadedModelParts NativeLiveParts { get; private set; }
    public Transform NativeLiveHip { get; private set; }
    // ModelController constructor0x51AE8DC initializes _scale(+0x618)=1.
    public float NativeLiveModelScale { get; private set; } = 1f;
    public float NativeModelScale => NativeLiveModelScale;
    public float NativeLiveTotalScale => BodyScale * NativeLiveModelScale;
    private readonly List<UnityEngine.Object> _nativeInitObjects = new List<UnityEngine.Object>();
    private readonly Dictionary<Transform, Transform> _nativeBoneReplacements = new Dictionary<Transform, Transform>();
    private readonly List<string> _nativeInitializationIssues = new List<string>();
    public IReadOnlyList<string> NativeInitializationIssues => _nativeInitializationIssues.AsReadOnly();
    private Func<UmaDatabaseEntry, IEnumerable<UnityEngine.Object>> _nativeReadAssets;
    private bool _nativeInitializationStarted;
    private bool _nativeInitializationReleased;
    private Gallop.CySpringCollisionComponent[] _nativeEnvironment = Array.Empty<Gallop.CySpringCollisionComponent>();
    private readonly Dictionary<Renderer, RendererMaterialLease> _bodyTextureLeases =
        new Dictionary<Renderer, RendererMaterialLease>();

    //Tweak
    public TextureList SwitchWetTextures = new TextureList();
    public bool EnableSwitchWet = false;
    public string VarHeadCostumeId;

    [Header("Mini")]
    public bool IsMini = false;
    public TextureList MiniHeadTextures = new TextureList();

    [Header("Mob")]
    public bool IsMob = false;
    public DataRow MobDressColor;
    public DataRow MobHeadColor;
    public TextureList MobHeadTextures = new TextureList();

    [Header("Physics")]
    public bool EnablePhysics = true;
    public List<CySpringDataContainer> cySpringDataContainers;
    public GameObject PhysicsContainer;
    public float BodyScale = 1;
    public SkirtController SkirtController { get; private set; }
    private UmaDatabaseEntry _bodyAsset;
    private UmaDatabaseEntry _bodyClothAsset;
    private readonly Dictionary<CySpringDataContainer, string> _springSourcePaths = new Dictionary<CySpringDataContainer, string>();

    public bool TryGetSpringSourcePath(CySpringDataContainer container, out string sourcePath)
    {
        sourcePath = null;
        return container != null && _springSourcePaths.TryGetValue(container, out sourcePath);
    }
    private Transform _bodySkeletonRoot;
    private CharacterTransformExpressionSet _bodyTransformExpressions, _headTransformExpressions;
    public bool HasTransformExpressions => (_bodyTransformExpressions?.HasWork ?? false)
        || (_headTransformExpressions?.HasWork ?? false);

    public void InitializeTransformExpressions()
    {
        _bodyTransformExpressions?.Dispose(); _bodyTransformExpressions = null;
        _headTransformExpressions?.Dispose(); _headTransformExpressions = null;
        // Holders survive MergeModel, but their duplicate skeleton roots do not. Resolve against
        // the retained body hierarchy, including head/hair bones merged into it, never doomed roots.
        var skeleton = _bodySkeletonRoot != null ? _bodySkeletonRoot : transform.Find("Position");
        Transform Resolve(string name) => NativeLiveParts != null ? FindBoneByName(name)
            : skeleton != null && skeleton.name == name ? skeleton : Gallop.SkirtController.FindBone(skeleton, name);
        CharacterTransformExpressionSet Bind(GameObject model)
        {
            var table = model != null ? model.GetComponent<AssetHolder>()?._assetTable : null;
            var value = table?.list != null ? table[CharacterTransformExpressionSet.AssetHolderKey] : null;
            if (value == null) return null;
            if (!(value is CharaTransformProcessData data))
                throw new InvalidOperationException("Authored chara_expression_asset has wrong type on " + model.name);
            return new CharacterTransformExpressionSet(data, Resolve,
                message => Debug.LogWarning("[CharaExpression] " + message));
        }
        // Native ModelController.InitializeModelComponent0x519E926/0x519E999: body then head.
        _bodyTransformExpressions = Bind(Body);
        _headTransformExpressions = Bind(Head);
    }

    public void ApplyTransformExpressions()
    {
        if (!gameObject.activeInHierarchy) return;
        _bodyTransformExpressions?.ApplyAfterLateUpdate();
        _headTransformExpressions?.ApplyAfterLateUpdate();
    }

    public void SetEnableBodyExpression(bool enabled)
    {
        if (_bodyTransformExpressions != null) _bodyTransformExpressions.Enabled = enabled;
    }

    public void SetEnableHeadExpression(bool enabled)
    {
        if (_headTransformExpressions != null) _headTransformExpressions.Enabled = enabled;
    }

    private BipedIK IK;
    private List<Transform> _humanoidBones;
    private UIHandleCharacterRoot handleRoot;

    private List<UmaDatabaseEntry> LoadedAssets = new List<UmaDatabaseEntry>();




    //Tweak
    private readonly Dictionary<string, Texture2D> _originalTextureCache = new Dictionary<string, Texture2D>();

    private static readonly string[] WetSwitchPropertyNames =
    {
    "_MainTex",
    "_ToonMap",
    "_TripleMaskMap",
    "_OptionMaskMap"
};

    private string GetMaterialTextureCacheKey(Renderer renderer, Material material, string propertyName)
    {
        return $"{renderer.GetInstanceID()}|{material.GetInstanceID()}|{propertyName}";
    }

    public void SetSwitchWetEnable(bool isOn)
    {
        EnableSwitchWet = isOn;
        if (NativeLiveParts != null)
        {
            NativeLiveParts.Materials.SetWet(isOn);
            return;
        }

        if (transform.childCount == 0)
            return;

        RefreshSwitchWetTextures();
    }

    private void RefreshSwitchWetTextures()
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (r == null)
                continue;

            bool isTargetRenderer =
                r.name.StartsWith("M_Body") ||
                r.name.StartsWith("M_Tail") ||
                r.name.StartsWith("M_Hair") ||
                r.name.StartsWith("M_Face");

            if (!isTargetRenderer)
                continue;

            // Exact body bindings already own their material instance. Reading materials here
            // would create a second implicit instance in EditMode and detach the texture owner.
            Material[] materials;
            if (_bodyTextureLeases.TryGetValue(r, out var bodyLease))
            {
                if (!bodyLease.IsAlive) continue;
                materials = r.sharedMaterials;
            }
            else materials = r.materials;
            foreach (Material m in materials)
            {
                if (m == null)
                    continue;

                foreach (string propertyName in WetSwitchPropertyNames)
                {
                    if (!m.HasProperty(propertyName))
                        continue;

                    Texture2D currentTex = m.GetTexture(propertyName) as Texture2D;
                    if (currentTex == null)
                        continue;

                    string cacheKey = GetMaterialTextureCacheKey(r, m, propertyName);

                    if (!_originalTextureCache.ContainsKey(cacheKey))
                    {
                        if (!currentTex.name.EndsWith("_wet"))
                        {
                            _originalTextureCache[cacheKey] = currentTex;
                        }
                    }

                    Texture2D targetTex = null;

                    if (EnableSwitchWet)
                    {
                        if (_originalTextureCache.TryGetValue(cacheKey, out var originalTex) && originalTex != null)
                        {
                            string wetName = originalTex.name + "_wet";
                            targetTex = SwitchWetTextures.LoadLast(t => t.name == wetName);

                            if (targetTex == null)
                            {
                                targetTex = FindWetTextureFallback(r, propertyName);
                            }
                        }
                    }
                    else
                    {
                        if (_originalTextureCache.TryGetValue(cacheKey, out var originalTex))
                        {
                            targetTex = originalTex;
                        }
                    }

                    if (targetTex != null && targetTex != currentTex)
                    {
                        m.SetTexture(propertyName, targetTex);
                    }
                }
            }
        }
    }

    private Texture2D FindWetTextureFallback(Renderer renderer, string propertyName)
    {
        if (renderer == null || CharaEntry == null)
            return null;

        string suffix = propertyName switch
        {
            "_MainTex" => "diff",
            "_ToonMap" => "shad_c",
            "_TripleMaskMap" => "base",
            "_OptionMaskMap" => "ctrl",
            _ => null
        };

        if (suffix == null)
            return null;

        string prefix = null;

        if (renderer.name.StartsWith("M_Body"))
        {
            if (IsGeneric || string.IsNullOrEmpty(VarCostumeIdLong))
                return null;

            prefix = $"tex_bdy{CharaEntry.Id}_{VarCostumeIdLong}";
        }
        else if (renderer.name.StartsWith("M_Hair"))
        {
            if (string.IsNullOrEmpty(VarHeadCostumeId))
                return null;

            prefix = $"tex_chr{CharaEntry.Id}_{VarHeadCostumeId}_hair";
        }

        if (prefix == null)
            return null;

        string wetName = $"{prefix}_{suffix}_wet";
        return SwitchWetTextures.LoadLast(t => t.name == wetName);
    }

    public void ClearSwitchWetCache()
    {
        _originalTextureCache.Clear();
    }




    public class TextureList
    {
        public class TextureSource
        {
            public Texture2D Texture;
            public UmaDatabaseEntry Entry;
            public bool Used = false;

            public TextureSource(Texture2D texture, UmaDatabaseEntry entry)
            {
                Texture = texture;
                Entry = entry;
            }
        }

        private List<TextureSource> _list = new List<TextureSource>();

        //Tweak
        public bool Contains(string textureName)
        {
                return _list.Any(t => t.Texture != null && t.Texture.name == textureName);
        }

        public Texture2D Load(Func<Texture2D, bool> predicate)
        {
            var entry = _list.FirstOrDefault(t => predicate(t.Texture));
            if (entry == null)
            {
                Debug.LogWarning("Texture not found");
                return null;
            }
            entry.Used = true;
            return entry.Texture;
        }

        public Texture2D LoadExact(string assetKey)
        {
            var matches = _list.Where(item => item.Entry != null && item.Entry.Name == assetKey).ToArray();
            if (matches.Length != 1 || matches[0].Texture == null || matches[0].Entry.Type != UmaFileType._3d_cutt
                || matches[0].Texture.name != Path.GetFileName(assetKey))
                throw new InvalidOperationException("Missing/ambiguous exact body texture: " + assetKey);
            matches[0].Used = true;
            return matches[0].Texture;
        }

        public Texture2D LoadLast(Func<Texture2D, bool> predicate)
        {
            var entry = _list.LastOrDefault(t => predicate(t.Texture));

            //Tweak
            if (entry == null)
            {
                return null;
            }

            entry.Used = true;
            return entry.Texture;
        }

        public Texture2D Load(int index)
        {
            var entry = _list[index];
            entry.Used = true;
            return entry.Texture;
        }

        public void Add(Texture2D texture, UmaDatabaseEntry entry)
        {
            _list.Add(new TextureSource(texture, entry));
        }

        public IEnumerable<UmaDatabaseEntry> GetLoadedAssets()
        {
            return _list.Select(t=>t.Entry).Distinct();
        }
    }

    public void Initialize(bool smile)
    {
        TrackTarget = new GameObject("TrackTarget").transform;
        TrackTarget.SetParent(transform);
        TrackTarget.position = HeadBone.transform.TransformPoint(0, 0, 10);

        UpBodyPosition = UpBodyBone.transform.localPosition;
        UpBodyRotation = UpBodyBone.transform.localRotation;

        //Models must be merged before handling extra morphs
        if (FaceDrivenKeyTarget && smile)
            FaceDrivenKeyTarget.ChangeMorphWeight(FaceDrivenKeyTarget.MouthMorphs[3], 1);

        CreateIK();
        InitializeSkirt();
        InitializeTransformExpressions();
        _liveFaceLighting.Bind(Renderers);
    }

    private void InitializeSkirt()
    {
        if (IsMini || _bodyAsset == null || _bodyClothAsset == null) return;
        var main = UmaViewerMain.Instance;
        if (main == null || !SkirtAssetResolver.TryResolve(main.AbList, _bodyAsset.Name, _bodyClothAsset.Name, out var entry)) return;
        if (Config.Instance?.DownloadMissingResources != true && !UmaAssetManager.Exist(entry) && !File.Exists(entry.Path))
        {
            Debug.LogWarning($"[Skirt] Skipping non-local skirt asset '{entry.Name}'.");
            return;
        }
        var data = entry.Get<SkirtParamDataAsset>();
        if (data == null)
        {
            Debug.LogWarning($"[Skirt] Indexed asset '{entry.Name}' has no SkirtParamDataAsset.");
            return;
        }
        if (data._skirtBone == null || data._skirtBone.Count == 0) return;
        bool general = IsGeneric;
        if (IsGeneric && !string.IsNullOrEmpty(VarCostumeIdShort))
        {
            var pieces = VarCostumeIdShort.Split('_');
            if (pieces.Length >= 2 && int.TryParse(pieces[0], out int type) && int.TryParse(pieces[1], out int sub))
            {
                var dresses = UmaDatabaseController.Instance.DressData.Where(r => Convert.ToInt32(r["body_type"]) == type
                    && Convert.ToInt32(r["body_type_sub"]) == sub).ToArray();
                if (dresses.Length == 0 || dresses.Select(r => Convert.ToInt32(r["chara_id"]) == 0).Distinct().Count() != 1)
                {
                    Debug.LogWarning($"[Skirt] Ambiguous general-dress metadata for '{entry.Name}'; no guessed collision override.");
                    return;
                }
                general = Convert.ToInt32(dresses[0]["chara_id"]) == 0;
            }
        }
        LoadedAssets.Add(entry);
        SkirtController = gameObject.AddComponent<SkirtController>();
        if (!SkirtController.Initialize(data, CharaEntry.Id, general, BodyScale, cySpringDataContainers, this, _bodySkeletonRoot))
        {
            Destroy(SkirtController);
            SkirtController = null;
            return;
        }
        SkirtController.SetPhysicsEnabled(EnablePhysics);
    }

    public void MergeModel()
    {
        if (NativeLiveParts != null)
        {
            MergeNativeLiveModel();
            return;
        }
        if (!Body) return;
        var bodySkinnedMeshRenderer = Body.GetComponentInChildren<SkinnedMeshRenderer>();
        var bodyBones = bodySkinnedMeshRenderer.bones.ToDictionary(bone => bone.name, bone => bone.transform);
        // Preserve the actual body hierarchy before duplicate head/tail roots are reparented
        // and Destroy is deferred; a later whole-container name search can pick those doomed roots.
        _bodySkeletonRoot = Body.transform.Find("Position");
        List<Transform> emptyBones = new List<Transform>();
        emptyBones.Add(Body.transform.Find("Position/Hip/Tail_Ctrl"));
        while (Body.transform.childCount > 0)
        {
            Body.transform.GetChild(0).SetParent(transform);
        }
        Body.SetActive(false); //for debugging

        //MergeHead
        if (Head)
        {
            var headskins = Head.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer headskin in headskins)
            {
                MergeBone(headskin, bodyBones, ref emptyBones);
            }
            var eyes = new GameObject("Eyes");
            eyes.transform.SetParent(transform);
            while (Head.transform.childCount > 0)
            {
                var child = Head.transform.GetChild(0);
                child.SetParent(child.name.Contains("info") ? eyes.transform : transform);
            }
            Head.SetActive(false); //for debugging
        }

        //MergeHair
        if (IsMini && Hair)
        {
            var hairskin = Hair.GetComponentInChildren<SkinnedMeshRenderer>();
            MergeBone(hairskin, bodyBones, ref emptyBones);
            while (Hair.transform.childCount > 0)
            {
                var child = Hair.transform.GetChild(0);
                child.SetParent(transform);
            }
            Hair.SetActive(false); //for debugging
        }

        //MergeTail
        if (Tail)
        {
            var tailskin = Tail.GetComponentInChildren<SkinnedMeshRenderer>();
            MergeBone(tailskin, bodyBones, ref emptyBones);
            while (Tail.transform.childCount > 0)
            {
                var child = Tail.transform.GetChild(0);
                child.SetParent(transform);
            }
            Tail.SetActive(false); //for debugging
        }


        emptyBones.ForEach(a => { if (a) Destroy(a.gameObject); });

        //MergeAvatar
        UmaAnimator = gameObject.AddComponent<Animator>();
        UmaAnimator.avatar = AvatarBuilder.BuildGenericAvatar(gameObject, gameObject.name);
        OverrideController = Instantiate(UmaViewerBuilder.Instance.OverrideController);
        UmaAnimator.runtimeAnimatorController = OverrideController;

        //Materials
        Renderers = gameObject.GetComponentsInChildren<Renderer>().ToList();
        foreach (var rend in Renderers)
        {
            for (int i = 0; i < rend.sharedMaterials.Length; i++)
            {
                Material mat = rend.sharedMaterials[i];

                var matHlp = Materials.FirstOrDefault(m => m.Mat == mat);
                if (matHlp == null)
                {
                    matHlp = new MaterialHelper()
                    {
                        Mat = mat,
                        Renderers = new Dictionary<Renderer, List<int>>(),
                        Toggle = Instantiate(UI.UmaContainerTogglePrefab, UI.ModelSettings.MaterialsList.content)
                    };
                    matHlp.Toggle.Name = mat.name;
                    matHlp.Toggle.Toggle.onValueChanged.AddListener((value) => { Debug.Log("e"); matHlp.ToggleMaterials(value); });
                    Materials.Add(matHlp);
                }

                if (!matHlp.Renderers.ContainsKey(rend))
                {
                    matHlp.Renderers.Add(rend, new List<int> { i });
                }
                else
                {
                    matHlp.Renderers[rend].Add(i);
                }
            }
        }

        InitBoneTransform = new Dictionary<Transform, (Vector3 pos, Quaternion rot)>();
        foreach (var bone in bodySkinnedMeshRenderer.bones)
        {
            InitBoneTransform[bone] = (bone.position, bone.rotation);
        }
    }

    // Native model wrappers are disposable, but the body's authored skeleton is not.
    // Merge by retained Transform identity and remap both renderer bones AND AssetHolder
    // PPtrs before retiring duplicates. A deferred Destroy must never win a name lookup.
    private void MergeNativeLiveModel()
    {
        if (Body == null || Head == null) throw new InvalidOperationException("Native body/head model is missing.");
        var modelParts = new[] { Body, Head, Hair, Tail, NativeLiveParts.Attachment }.Where(value => value != null).Distinct().ToArray();
        // ModelControllerBehaviour.InitCacheTransform0x52EFA30 enumerates ALL transforms
        // (includeInactive=true at0x52EFAB9), not only Position or skin bones. Capture owned
        // part identities/paths before reparenting, then remap the duplicate skeleton nodes.
        var authoredNodes = modelParts.SelectMany(part => part.GetComponentsInChildren<Transform>(true)
            .Where(node => node != part.transform && IsNativeModelTransform(node))
            .Select(node => (node, path: NativeRelativePath(part.transform, node)))).ToArray();
        _bodySkeletonRoot = Body.transform.Find("Position");
        if (_bodySkeletonRoot == null) throw new InvalidOperationException("Native body has no authored Position skeleton.");
        var bodyHolder = Body.GetComponent<AssetHolder>();
        UpBodyBone = NativeObject(bodyHolder, "upbody_ctrl") as GameObject;
        HeadBone = NativeObject(bodyHolder, "head") as GameObject;
        NativeLiveHip = _bodySkeletonRoot.Find("Hip");
        if (UpBodyBone == null || HeadBone == null || NativeLiveHip == null
            || !UpBodyBone.transform.IsChildOf(_bodySkeletonRoot) || !HeadBone.transform.IsChildOf(_bodySkeletonRoot))
            throw new InvalidOperationException("Native body lacks surviving upbody_ctrl/head/Hip bindings.");
        var bones = new Dictionary<string, Transform>(StringComparer.Ordinal);
        foreach (var bone in _bodySkeletonRoot.GetComponentsInChildren<Transform>(true))
        {
            if (bones.TryGetValue(bone.name, out var existing) && existing != bone)
                throw new InvalidOperationException("Ambiguous native body bone: " + bone.name);
            bones[bone.name] = bone;
        }
        var retired = new List<GameObject>();
        _nativeBoneReplacements.Clear();
        void MergeBranch(Transform source, Transform parent)
        {
            if (bones.TryGetValue(source.name, out var retained) && source != retained)
            {
                _nativeBoneReplacements.Add(source, retained);
                source.position = retained.position;
                foreach (var child in source.Cast<Transform>().ToArray()) MergeBranch(child, retained);
                retired.Add(source.gameObject);
            }
            else
            {
                if (source.parent != parent) source.SetParent(parent, true);
                bones[source.name] = source;
                foreach (var child in source.Cast<Transform>().ToArray()) MergeBranch(child, source);
            }
        }
        foreach (var part in new[] { Head, Hair, Tail, NativeLiveParts.Attachment }.Where(value => value != null && value != Body).Distinct())
        {
            var roots = new HashSet<Transform>();
            var position = part.transform.Find("Position");
            if (position != null) roots.Add(position);
            foreach (var renderer in part.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var root = renderer.rootBone;
                if (root == null || !root.IsChildOf(part.transform)) continue;
                while (root.parent != null && root.parent != part.transform) root = root.parent;
                if (root != part.transform) roots.Add(root);
            }
            foreach (var root in roots) MergeBranch(root, transform);
        }
        Transform Surviving(Transform bone) => bone != null && _nativeBoneReplacements.TryGetValue(bone, out var replacement) ? replacement : bone;
        foreach (var renderer in NativeLiveParts.AllRenderers.OfType<SkinnedMeshRenderer>())
        {
            renderer.rootBone = Surviving(renderer.rootBone);
            renderer.bones = renderer.bones.Select(Surviving).ToArray();
        }
        foreach (var holder in NativeLiveParts.AssetHolders.Values.Where(value => value != null).Distinct())
            if (holder._assetTable?.list != null)
                foreach (var pair in holder._assetTable.list)
                {
                    if (pair.Value is GameObject go && _nativeBoneReplacements.TryGetValue(go.transform, out var replacement)) pair.Value = replacement.gameObject;
                    else if (pair.Value is Transform node && _nativeBoneReplacements.TryGetValue(node, out replacement)) pair.Value = replacement;
                }
        foreach (var part in new[] { Body, Head, Hair, Tail, NativeLiveParts.Attachment }.Where(value => value != null).Distinct())
        {
            // All these objects are per-model instances made by LiveNativeModelLoader.
            foreach (var child in part.transform.Cast<Transform>().ToArray())
                if (!retired.Contains(child.gameObject)) child.SetParent(transform, true);
            foreach (var animator in part.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
            part.SetActive(false);
        }
        _boneByNameCache = new Dictionary<string, Transform>(StringComparer.Ordinal);
        _nativeFacialPathCache = new Dictionary<string, Transform>(StringComparer.Ordinal);
        foreach (var entry in authoredNodes)
        {
            var node = Surviving(entry.node);
            if (!IsNativeModelTransform(node)) continue;
            AddNativeTransformBinding(_boneByNameCache, node.name, node);
            AddNativeTransformBinding(_nativeFacialPathCache, entry.path, node);
            AddNativeTransformBinding(_nativeFacialPathCache, NativeRelativePath(transform, node), node);
            if (node.IsChildOf(_bodySkeletonRoot))
                AddNativeTransformBinding(_nativeFacialPathCache, NativeRelativePath(_bodySkeletonRoot, node), node);
            if (node.IsChildOf(HeadBone.transform))
                AddNativeTransformBinding(_nativeFacialPathCache, NativeRelativePath(HeadBone.transform, node), node);
        }
        foreach (var go in retired)
        {
            go.SetActive(false);
            go.transform.SetParent(null, false);
            DestroyNativeOwnedObject(go);
        }
        Position = _bodySkeletonRoot;
        // Unity's missing-component handle can be CLR-non-null; ?? would skip AddComponent.
        UmaAnimator = GetComponent<Animator>();
        if (UmaAnimator == null) UmaAnimator = gameObject.AddComponent<Animator>();
        UmaAnimator.enabled = false; // The live's accepted animation sample is the sole clock.
        UmaAnimator.runtimeAnimatorController = null;
        UmaAnimator.avatar = OwnNativeObject(AvatarBuilder.BuildGenericAvatar(gameObject, gameObject.name));
        InitBoneTransform = _bodySkeletonRoot.GetComponentsInChildren<Transform>(true)
            .ToDictionary(bone => bone, bone => (bone.position, bone.rotation));
        NativeLiveParts.RefreshRenderers();
    }

    public void MergeHairModel()
    {
        if (NativeLiveParts != null) throw new InvalidOperationException("Native hair merges with the surviving body skeleton, not a duplicate head.");
        if (!Head || !Hair) return;

        var bodyBones = Head.GetComponentInChildren<SkinnedMeshRenderer>().bones.ToDictionary(bone => bone.name, bone => bone.transform);
        List<Transform> emptyBones = new List<Transform>();

        var headHolder = Head.GetComponent<AssetHolder>();
        var hairHolder = Hair.GetComponent<AssetHolder>();

        headHolder._assetTable.list.AddRange(hairHolder._assetTable.list);
        headHolder._assetTableValue.list.AddRange(hairHolder._assetTableValue.list);

        //MergeHair
        var hairskins = Hair.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer hairskin in hairskins)
        {
            hairskin.gameObject.transform.SetParent(Head.transform);
            MergeBone(hairskin, bodyBones, ref emptyBones);
        }
        Hair.gameObject.SetActive(false);

        emptyBones.ForEach(a => { if (a) Destroy(a.gameObject); });
    }

    public void SetHeight(int scale = 0)
    {
        if (NativeLiveParts != null)
            throw new InvalidOperationException("Native height comes from the immutable actor plan; use UpdateNativeLiveScale for formation scale.");
        if (scale == 0)
        {
            BodyScale = 1;
        }
        else if (scale == -1)
        {
            BodyScale = (Convert.ToInt32(CharaData[IsMob ? "chara_height" : "scale"]) / 160.7529f);
        }
        else
        {
            BodyScale = (scale / 160.7529f);
        }
        transform.Find("Position").localScale = new Vector3(BodyScale, BodyScale, BodyScale);
        SkirtController?.UpdateScale(BodyScale);
    }

    public void MergeBone(SkinnedMeshRenderer from, Dictionary<string, Transform> targetBones, ref List<Transform> emptyBones)
    {
        if(targetBones.TryGetValue(from.rootBone.name, out Transform rootbone))
        {
            from.rootBone = rootbone;
            Transform[] tmpBone = new Transform[from.bones.Length];
            for (int i = 0; i < tmpBone.Length; i++)
            {
                if (targetBones.TryGetValue(from.bones[i].name, out Transform targetbone))
                {
                    tmpBone[i] = targetbone;
                    from.bones[i].position = targetbone.position;
                    while (from.bones[i].transform.childCount > 0)
                    {
                        from.bones[i].transform.GetChild(0).SetParent(targetbone);
                    }
                    emptyBones.Add(from.bones[i]);
                }
                else
                {
                    tmpBone[i] = from.bones[i];
                }
            }
            from.bones = tmpBone;
        };
    }

    public void LoadPhysics()
    {
        cySpringDataContainers = PhysicsContainer != null
            ? new List<CySpringDataContainer>(PhysicsContainer.GetComponentsInChildren<CySpringDataContainer>(true))
            : new List<CySpringDataContainer>();
        var bones = new Dictionary<string, Transform>();
        var hierarchy = NativeLiveParts != null && _bodySkeletonRoot != null
            ? _bodySkeletonRoot.GetComponentsInChildren<Transform>(true) : GetComponentsInChildren<Transform>();
        foreach (var bone in hierarchy)
        {
            if (!bones.ContainsKey(bone.name))
                bones.Add(bone.name, bone);
        }

        if (NativeLiveParts != null)
        {
            if (NativeLiveHip == null || !NativeLiveHip.IsChildOf(_bodySkeletonRoot))
                throw new InvalidOperationException("Native springs require the surviving body Hip, not upbody_ctrl.");
            if (cySpringDataContainers.Any(container => container.NativeExternalClock))
                throw new InvalidOperationException("Dispose CharacterSpringOwner before replacing native springs.");
            if (cySpringDataContainers.Any(container => container.NativeSpring != null && !container.NativeSpring.IsDisposed))
                throw new InvalidOperationException("Release native springs and facial rest bindings before rebuilding them.");
            var headCloth = cySpringDataContainers.SingleOrDefault(container =>
                TryGetSpringSourcePath(container, out var path) && path.StartsWith(UmaDatabaseController.HeadPath, StringComparison.Ordinal));
            foreach (var container in cySpringDataContainers)
            {
                var binding = NativeSpringBinding(container);
                // October AddController0x495DD90 uses Hip world motion; GetTotalScale0x519BDD0
                // is BodyScale * model scale, independent of arbitrary ancestor lossyScale.
                container.ConfigureNativeRuntime(transform, NativeLiveHip, binding.part,
                    binding.legacyScale, BodyScale, NativeLiveTotalScale, binding.bust, binding.bust ? headCloth : null);
                container.ApplyEnvironmentCollisions(_nativeEnvironment);
            }
        }
        var colliders = new Dictionary<string, Transform>();

        for (int i = 0; i < cySpringDataContainers.Count; i++)
        {
            colliders = UmaUtility.MergeDictionaries(colliders, cySpringDataContainers[i].InitiallizeCollider(bones));
        }

        for (int i = 0; i < cySpringDataContainers.Count; i++)
        {
            cySpringDataContainers[i].InitializePhysics(bones, colliders);
        }
    }

    private (CharacterSpringWindPart part, bool bust, float legacyScale) NativeSpringBinding(CySpringDataContainer container)
    {
        if (!TryGetSpringSourcePath(container, out var source))
            throw new InvalidOperationException("Native spring has no exact source identity.");
        var part = CharacterSpringWindBinding.PartFromIndexedSource(source);
        bool bust = source.StartsWith(UmaDatabaseController.BodyPath, StringComparison.Ordinal)
            && Path.GetFileName(source).IndexOf("_bust", StringComparison.Ordinal) >= 0;
        // GetCySpringCorrectScale0x51998C0: head=BodyScale, body/tail/bust=1.
        return (part, bust, part == CharacterSpringWindPart.Head && !bust ? BodyScale : 1f);
    }

    // Called AFTER owner.ApplyFormation; factor is its authored model scale (1 when
    // scaling is disabled). Never multiply by parent/world lossyScale or change ownership.
    public void UpdateNativeLiveScale(float scaleFactor)
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed) throw new InvalidOperationException("Native model is not alive.");
        if (!(scaleFactor > 0f) || float.IsInfinity(scaleFactor) || !(BodyScale > 0f)
            || float.IsInfinity(BodyScale * scaleFactor)) throw new ArgumentOutOfRangeException(nameof(scaleFactor));
        NativeLiveModelScale = scaleFactor;
        foreach (var container in cySpringDataContainers ?? Enumerable.Empty<CySpringDataContainer>())
        {
            var binding = NativeSpringBinding(container);
            container.UpdateNativeScale(binding.legacyScale, BodyScale, NativeLiveTotalScale);
        }
        SkirtController?.UpdateScale(BodyScale);
    }

    // StageController.SetupEnvCollision0x4DAF620 owns discovery. Forward the actual
    // Gallop components; no scene-global search, proxy copies, or actor-scale conversion.
    public void ApplyNativeLiveEnvironmentCollisions(IEnumerable<Gallop.CySpringCollisionComponent> components)
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed) throw new InvalidOperationException("Native model is not alive.");
        _nativeEnvironment = (components ?? Enumerable.Empty<Gallop.CySpringCollisionComponent>())
            .Where(component => component != null).Distinct().ToArray();
        foreach (var container in cySpringDataContainers ?? Enumerable.Empty<CySpringDataContainer>())
            container.ApplyEnvironmentCollisions(_nativeEnvironment);
    }

    public void AdvanceNativeLiveBlink(long acceptedTick, float smoothModelDeltaTime)
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed) return;
        FaceDrivenKeyTarget?.AdvanceNativeBlink(acceptedTick, smoothModelDeltaTime);
    }
    public void RequestNativeLiveBlink(bool force = false) => FaceDrivenKeyTarget?.RequestNativeBlink(force);

    public void AdvanceNativeLiveTears(float acceptedModelDeltaTime, float componentTimeScale = 1f)
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed) return;
        if (NativeTearSurface != null)
        {
            if (!_nativeStaticTearOrdered && _nativeTearLocator != null) NativeTearSurface.BindLocator(_nativeTearLocator.localPosition.x);
            float engineScale = NativeEngineTimeScale != null ? NativeEngineTimeScale()
                : throw new InvalidOperationException("Native tear clock requires the explicit engine time-scale provider.");
            float characterAlpha = NativeTearSurface.CharacterFade ? NativeCharacterAlpha != null ? NativeCharacterAlpha()
                : throw new InvalidOperationException("Native tear character fade requires the current character alpha provider.") : 1f;
            NativeTearSurface.Advance(acceptedModelDeltaTime, componentTimeScale, engineScale, characterAlpha);
        }
        foreach (var tear in TearControllers) tear.AdvanceNative(acceptedModelDeltaTime, componentTimeScale);
        _nativeStaticTearOrdered = false;
    }

    public void SampleNativeLiveTears()
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed) return;
        if (NativeTearSurface != null)
        {
            float alpha = NativeTearSurface.CharacterFade ? NativeCharacterAlpha != null ? NativeCharacterAlpha()
                : throw new InvalidOperationException("Native tear character fade requires the current character alpha provider.") : 1f;
            NativeTearSurface.Sample(alpha);
        }
        foreach (var tear in TearControllers) tear.SampleNative();
    }

    public void InitializeNativeEyeReflection(int textureSizeRate, LiveNativeModelLayerMap layers)
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed) throw new InvalidOperationException("Native model is not alive.");
        if (textureSizeRate <= 0) { NativeEyeReflection?.Dispose(); NativeEyeReflection = null; return; }
        if (NativeEyeReflection == null) NativeEyeReflection = new LiveNativeEyeReflection(NativeLiveParts, textureSizeRate, layers);
    }
    public void UpdateNativeEyeReflection(LiveNativeEyeReflectionState state) => NativeEyeReflection?.Apply(state);
    public void ChangeNativeEyeReflectionTexture(RenderTexture texture) => NativeEyeReflection?.ChangeTexture(texture);
    public void ReturnNativeEyeReflectionTexture() => NativeEyeReflection?.ReturnTexture();

    public void SetNativeStaticTearVisible(bool visible, float alpha = 1f)
    {
        _nativeStaticTearOrdered = true;
        NativeTearSurface?.SetUsing(visible);
        if (visible && NativeTearSurface != null) NativeTearSurface.Alpha = alpha;
    }
    public void SetNativeTearComponentVisible(bool visible)
    {
        NativeTearSurface?.SetComponentVisible(visible);
        foreach (var tear in TearControllers) tear.NativeRuntime?.SetComponentVisible(visible);
    }
    public void SetupNativeTearMask(int? stencilId, UnityEngine.Rendering.CompareFunction? comparison, UnityEngine.Rendering.StencilOp? operation)
        => NativeTearSurface?.SetupDrawInMask(stencilId, comparison, operation);
    public void ResetNativeTearMask(string property = null) => NativeTearSurface?.ResetDrawInMask(property);
    public void PrepareNativeTear(int slot, int id, bool reverse)
    { if (slot >= 0 && slot < TearControllers.Count) TearControllers[slot].NativeRuntime?.Prepare(id, reverse); }
    public void PlayNativeTear(int slot, int id, bool reverse)
    { if (slot >= 0 && slot < TearControllers.Count) TearControllers[slot].NativeRuntime?.Play(id, reverse); }
    public void OrderNativeTear(int slot, float alpha, float normalizedTime, Color color)
    { if (slot >= 0 && slot < TearControllers.Count) TearControllers[slot].NativeRuntime?.Order(alpha, normalizedTime, color); }
    public void StopNativeTear(int slot, bool immediate = false)
    {
        if (slot >= 0 && slot < TearControllers.Count) TearControllers[slot].NativeRuntime?.Stop(immediate);
        else foreach (var tear in TearControllers) tear.NativeRuntime?.Stop(immediate);
    }

    public void SetDynamicBoneEnable(bool isOn)
    {
        if (IsMini) return;
        EnablePhysics = isOn;
        foreach (CySpringDataContainer cySpring in cySpringDataContainers)
        {
            cySpring.EnablePhysics(isOn);
        }
        SkirtController?.SetPhysicsEnabled(isOn);
    }

    public void ResetDynamicBone()
    {
        if (IsMini) return;
        foreach (CySpringDataContainer cySpring in cySpringDataContainers)
        {
            cySpring.ResetPhysics();
        }
        SkirtController?.ResetSimulation();
    }

    public void SetEyeTracking(bool isOn)
    {
        EnableEyeTracking = isOn;
    }

    public void SetFaceOverrideData(bool isOn)
    {
        FaceOverrideData?.SetEnable(isOn);
    }

    private void OnDestroy()
    {
        if (NativeLiveParts != null)
        {
            try { NativeLiveParts.DisposeFromRootDestruction(); }
            finally { ReleaseNativeLiveInitialization(); }
            return;
        }
        ReleaseCharacterResources();
    }

    // LiveLoadedModelParts calls this BEFORE releasing its material leases/root. Unity does
    // not dispatch ordinary MonoBehaviour.OnDestroy for these EditMode loader instances;
    // the protected native-init-layout-diagnostic-01 measured surviving Avatar/face/tear owners.
    // Keep this callable through the retained managed container even during root destruction.
    internal void ReleaseNativeLiveInitialization()
    {
        if (NativeLiveParts == null || _nativeInitializationReleased) return;
        _nativeInitializationReleased = true;
        ReleaseCharacterResources();
    }

    private void ReleaseCharacterResources()
    {
        foreach (var tear in TearControllers) if (tear.UsesNativeClock) tear.Dispose();
        NativeTearSurface?.Dispose(); NativeTearSurface = null;
        NativeEyeReflection?.Dispose(); NativeEyeReflection = null;
        NativeIsEyeBlinking = null; NativeCharacterAlpha = null; NativeEngineTimeScale = null;
        _nativeEnvironment = Array.Empty<Gallop.CySpringCollisionComponent>();
        foreach (var spring in cySpringDataContainers ?? Enumerable.Empty<CySpringDataContainer>())
            if (spring != null && NativeLiveParts != null) spring.ApplyEnvironmentCollisions(null);
        if (NativeLiveParts != null)
        {
            if (UmaAnimator != null) UmaAnimator.avatar = null;
            for (int i = _nativeInitObjects.Count - 1; i >= 0; i--) DestroyNativeOwnedObject(_nativeInitObjects[i]);
            _nativeInitObjects.Clear();
            _nativeBoneReplacements.Clear();
            _nativeMangaRenderQueueOffsets.Clear();
            _nativeMangaMaterials.Clear();
            _boneByNameCache = null;
            _nativeFacialPathCache = null;
            _nativeReadAssets = null;
        }
        ReleaseBodyTextureBindings();
        _bodyTransformExpressions?.Dispose(); _bodyTransformExpressions = null;
        _headTransformExpressions?.Dispose(); _headTransformExpressions = null;
        _springSourcePaths.Clear();
        SkirtController?.Dispose();
        if (NativeLiveParts != null)
            foreach (var spring in cySpringDataContainers ?? Enumerable.Empty<CySpringDataContainer>())
                // Terminal root ownership, not a spring-clock handoff/rebuild. The retained
                // runtime can be disposed even after Unity has retired its component handle.
                if (!ReferenceEquals(spring, null)) spring.NativeSpring?.Dispose();
        if (FacialAdditiveController)
        {
            FacialAdditiveController.Destruct();
        }
    }

    private void FixedUpdate()
    {
        if (IsMini || ExternalAnimationClock) return;

        if (TrackTarget && EnableEyeTracking && !isAnimatorControl)
        {
            if (IK && !IK.enabled)
            {
                IK.enabled = true;
            }

            var finalRotation = FaceDrivenKeyTarget.GetEyeTrackRotation(TrackTarget.transform.position);
            FaceDrivenKeyTarget.SetEyeTrack(finalRotation);

            var cam = Camera.main;
            //LookAt Camera
            TrackTarget.position = Vector3.Lerp(TrackTarget.position, cam.transform.position, Time.fixedDeltaTime * 3);
        }
        else
        {
            if (IK && IK.enabled)
            {
                IK.enabled = false;
            }
        }

        if (isAnimatorControl)
        {
            FaceDrivenKeyTarget.ProcessLocator();
            if (FacialAdditiveController != null && FacialAdditiveController.IsPlaying())
            {
                FacialAdditiveController.Update(Time.fixedDeltaTime);
            }
        }

        if (FaceMaterial)
        {
            if (isAnimatorControl)
            {
                FaceMaterial.SetVector("_FaceForward", Vector3.zero);
                FaceMaterial.SetVector("_FaceUp", Vector3.zero);
                FaceMaterial.SetVector("_FaceCenterPos", Vector3.zero);

            }
            else
            {
                //Used to calculate facial shadows
                FaceMaterial.SetVector("_FaceForward", HeadBone.transform.forward);
                FaceMaterial.SetVector("_FaceUp", HeadBone.transform.up);
                FaceMaterial.SetVector("_FaceCenterPos", HeadBone.transform.position);
            }
            FaceMaterial.SetMatrix("_faceShadowHeadMat", HeadBone.transform.worldToLocalMatrix);
        }

        TearControllers.ForEach(a => a.UpdateOffset());

        //Apply UV Animation

        if(NativeLiveParts == null && HeadShaderEffectData != null)
        {
            HeadShaderEffectData.updateUV(Time.fixedDeltaTime);
        }

        if(NativeLiveParts == null && BodyShaderEffectData != null)
        {
            BodyShaderEffectData.updateUV(Time.fixedDeltaTime);
        }
    }

    public void UpBodyReset()
    {
        if (UpBodyBone)
        {
            UpBodyBone.transform.localPosition = UpBodyPosition;
            UpBodyBone.transform.localRotation = UpBodyRotation;
        }
    }

    public void CreateIK()
    {
        if (IsMini) return;
        var container = this;
        var animator = UmaAnimator;
        BipedRagdollReferences r = BipedRagdollReferences.FromAvatar(animator);
        BipedRagdollCreator.Options options = BipedRagdollCreator.AutodetectOptions(r);
        options.spine = true;

        var ik = container.gameObject.AddComponent<BipedIK>();
        ik.references.root = container.transform;
        ik.references.pelvis = r.hips;
        ik.references.spine = new Transform[] { r.spine, r.chest };
        ik.references.leftThigh = r.leftUpperLeg;
        ik.references.leftCalf = r.leftLowerLeg;
        ik.references.leftFoot = r.leftFoot;
        ik.references.rightThigh = r.rightUpperLeg;
        ik.references.rightCalf = r.rightLowerLeg;
        ik.references.rightFoot = r.rightFoot;
        ik.references.leftUpperArm = r.leftUpperArm;
        ik.references.leftForearm = r.leftLowerArm;
        ik.references.leftHand = r.leftHand;
        ik.references.rightUpperArm = r.rightUpperArm;
        ik.references.rightForearm = r.rightLowerArm;
        ik.references.rightHand = r.rightHand;
        ik.references.head = r.head;

        new List<IKSolver>(ik.solvers.ikSolvers).ForEach(i => i.IKPositionWeight = 0);
        new List<IKSolverLimb>(ik.solvers.limbs).ForEach(i => i.IKRotationWeight = 0);
        ik.solvers.lookAt.IKPositionWeight = 1;
        ik.solvers.lookAt.headWeight = 0.8f;
        ik.solvers.lookAt.bodyWeight = 0.25f;
        ik.solvers.lookAt.clampWeightHead = 0.62f;
        ik.solvers.lookAt.target = TrackTarget.transform;
        ik.solvers.lookAt.spineWeightCurve = new AnimationCurve(new Keyframe[2] { new Keyframe(0f, 1f), new Keyframe(1f, 0.3f) });
        IK = ik;
    }

    public FullBodyBipedIK CreatePoseIK()
    {
        var container = this;
        BipedRagdollReferences r = BipedRagdollReferences.FromAvatar(UmaAnimator);
        BipedReferences pr = new BipedReferences();
        var ik = container.gameObject.AddComponent<FullBodyBipedIK>();

        pr.root = r.root;
        pr.pelvis = r.hips;
        pr.spine = new Transform[] { r.spine, r.chest };
        pr.leftThigh = r.leftUpperLeg;
        pr.leftCalf = r.leftLowerLeg;
        pr.leftFoot = r.leftFoot;
        pr.rightThigh = r.rightUpperLeg;
        pr.rightCalf = r.rightLowerLeg;
        pr.rightFoot = r.rightFoot;
        pr.leftUpperArm = r.leftUpperArm;
        pr.leftForearm = r.leftLowerArm;
        pr.leftHand = r.leftHand;
        pr.rightUpperArm = r.rightUpperArm;
        pr.rightForearm = r.rightLowerArm;
        pr.rightHand = r.rightHand;
        pr.head = r.head;
        ik.SetReferences(pr, r.hips);

        foreach (var effector in ik.solver.effectors)
        {
            var handle = handleRoot.ChildHandles.Find(h => h.Owner.transform.parent == effector.bone && (h as UIHandleBone).Tags.Contains(BoneTags.IK));
            if (handle)
            {
                effector.target = handle.Owner.transform;
                effector.positionWeight = 1;
                effector.rotationWeight = 1;
            }
        }

        ik.enabled = false;
        return ik;
    }


    //Tweak
    public void LoadTextures(UmaDatabaseEntry entry)
    {
        var textures = entry.GetAll<Texture2D>().ToArray();

        foreach (Texture2D tex2D in textures)
        {
            if (tex2D == null)
                continue;

            if (entry.Name.Contains("/mini/head"))
            {
                MiniHeadTextures.Add(tex2D, entry);
            }
            else if (entry.Name.Contains("/tail/"))
            {
                TailTextures.Add(tex2D, entry);
            }
            else if (entry.Name.Contains("bdy0"))
            {
                GenericBodyTextures.Add(tex2D, entry);
            }
            else if (entry.Name.Contains("_face") || entry.Name.Contains("_hair"))
            {
                if (IsMob)
                    MobHeadTextures.Add(tex2D, entry);
            }

            if (!SwitchWetTextures.Contains(tex2D.name))
            {
                SwitchWetTextures.Add(tex2D, entry);
            }
        }
    }


    public void RegisterNativeLiveAsset(UmaDatabaseEntry entry, Gallop.Live.LiveModelResourceRole role, UnityEngine.Object instance)
    {
        if (entry == null) throw new ArgumentNullException(nameof(entry));
        if (!LoadedAssets.Contains(entry)) LoadedAssets.Add(entry);
        switch (role)
        {
            case Gallop.Live.LiveModelResourceRole.Body:
                _bodyAsset = entry; Body = instance as GameObject; break;
            case Gallop.Live.LiveModelResourceRole.Head: Head = instance as GameObject; break;
            case Gallop.Live.LiveModelResourceRole.Hair: Hair = instance as GameObject; break;
            case Gallop.Live.LiveModelResourceRole.Tail: Tail = instance as GameObject; break;
            case Gallop.Live.LiveModelResourceRole.BodyCloth:
                _bodyClothAsset = entry; break;
        }
        if (role == Gallop.Live.LiveModelResourceRole.HeadCloth || role == Gallop.Live.LiveModelResourceRole.BodyCloth
            || role == Gallop.Live.LiveModelResourceRole.BustCloth || role == Gallop.Live.LiveModelResourceRole.TailCloth)
        {
            if (!(instance is GameObject cloth)) throw new InvalidOperationException("Native cloth prefab is missing.");
            if (PhysicsContainer == null)
            {
                PhysicsContainer = new GameObject("PhysicsController");
                PhysicsContainer.transform.SetParent(transform, false);
            }
            cloth.transform.SetParent(PhysicsContainer.transform, false);
            foreach (var container in cloth.GetComponentsInChildren<CySpringDataContainer>(true))
                _springSourcePaths.Add(container, entry.Name);
        }
    }

    public Renderer GetNativePartRenderer(Gallop.Live.LiveModelResourceRole role, string name)
    {
        if (NativeLiveParts == null || !NativeLiveParts.RenderersByPart.TryGetValue(role, out var renderers)) return null;
        Renderer found = null;
        foreach (var renderer in renderers)
        {
            if (renderer == null || renderer.name != name) continue;
            if (found != null) throw new InvalidOperationException("Ambiguous native renderer: " + name);
            found = renderer;
        }
        return found;
    }

    public void InitializeNativeLiveParts(LiveLoadedModelParts parts,
        Func<UmaDatabaseEntry, IEnumerable<UnityEngine.Object>> readAssets = null)
    {
        if (parts == null || parts.Container != this || parts.IsDisposed || parts.Materials == null || !parts.Materials.IsAlive)
            throw new ArgumentException("Native parts/material owner does not belong to this character.", nameof(parts));
        if (_nativeInitializationStarted) throw new InvalidOperationException("Native character initialization is single-use; release the model before rebuilding.");
        _nativeInitializationStarted = true;
        NativeLiveParts = parts;
        _nativeReadAssets = readAssets ?? ReadNativeInitializationAssets;
        ExternalAnimationClock = true;
        EnableEyeTracking = false; // Live facial/eye tracks, never the preview camera's FixedUpdate.
        var bodyHolder = Body != null ? Body.GetComponent<AssetHolder>() : null;
        var headHolder = Head != null ? Head.GetComponent<AssetHolder>() : null;
        if (bodyHolder == null || headHolder == null)
            throw new InvalidOperationException("Native body/head AssetHolder is required.");
        EyeHeight = NativeValue(headHolder, "head_center_offset_y");
        BodyShaderEffectData = NativeObject(bodyHolder, "chara_shader_effect") as CharaShaderEffectData;
        HeadShaderEffectData = NativeObject(headHolder, "chara_shader_effect") as CharaShaderEffectData;
        // The per-model effect owner already owns clocks/material bindings. Do not Initialize
        // or updateUV the bundle's shared CharaShaderEffectData.
        var faceSlot = parts.Materials.Slots.SingleOrDefault(slot => slot.Role == LiveModelMaterialRole.Face);
        FaceMaterial = faceSlot != null ? parts.Materials.MaterialFor(faceSlot) : null;
        CheekTex_0 = NativeObject(headHolder, "cheek0") as Texture;
        CheekTex_1 = NativeObject(headHolder, "cheek1") as Texture;
        CheekTex_2 = NativeObject(headHolder, "cheek2") as Texture;
        foreach (var texture in parts.Plan.Textures)
        {
            if (texture.DryKey == null || !parts.Textures.TryGetValue(texture.DryKey, out var value)) continue;
            if (texture.Target == LiveModelTextureTarget.Cheek0) CheekTex_0 = value;
            if (texture.Target == LiveModelTextureTarget.Cheek1) CheekTex_1 = value;
        }
        MergeModel();
        // SetBodyScale0x51A0CB0 uses the prefab head_height marker. TotalScale is
        // GetTotalScale0x519BDD0's BodyScale * model scale, not a lossyScale proxy.
        BodyScale = parts.NativeBodyScale;
        _bodySkeletonRoot.localScale = Vector3.one * BodyScale;
        NativeLiveModelScale = 1f;
        UpBodyPosition = UpBodyBone.transform.localPosition;
        UpBodyRotation = UpBodyBone.transform.localRotation;
        LoadPhysics(); // Configure -> all colliders -> all runtimes -> facial rest nodes.
        SetDynamicBoneEnable(EnablePhysics);
        InitializeNativeSkirt();
        LoadFaceMorph(CharaEntry.Id, parts.Plan.CostumeId);
        InitializeTransformExpressions();
        InitializeNativeMobAppearance();
        parts.RefreshRenderers();
        _liveFaceLighting.BindNative(parts, HeadBone.transform);
    }

    private T OwnNativeObject<T>(T value) where T : UnityEngine.Object
    {
        if (value != null) _nativeInitObjects.Add(value);
        return value;
    }

    private static void DestroyNativeOwnedObject(UnityEngine.Object value)
    {
        if (value == null) return;
        if (Application.isPlaying) Destroy(value); else DestroyImmediate(value);
    }

    private static UnityEngine.Object NativeObject(AssetHolder holder, string key)
    {
        var pairs = holder?._assetTable?.list;
        if (pairs == null) return null;
        var values = pairs.Where(pair => pair != null && pair.Key == key).ToArray();
        if (values.Length > 1) throw new InvalidOperationException("Ambiguous native AssetHolder key: " + key);
        return values.Length == 1 ? values[0].Value : null;
    }

    private static float NativeValue(AssetHolder holder, string key)
    {
        var values = holder?._assetTableValue?.list?.Where(pair => pair != null && pair.Key == key).ToArray();
        if (values == null || values.Length != 1 || float.IsNaN(values[0].Value) || float.IsInfinity(values[0].Value))
            throw new InvalidOperationException("Missing/invalid native AssetHolder value: " + key);
        return values[0].Value;
    }

    // ShowMangame0x50A4790 / 0x4B2E670 checks the prefab holder for "invert" and
    // "render_offset" before GetValue0x4921760 (missing key => 0 via Dictionary.TryGetValue).
    // A missing table/list is NOT a missing key. TableBase.Convert0x113EFC0 uses Add,
    // so null records/keys and duplicate keys remain malformed, even for another key.
    private static void ReadNativeMangaSettings(AssetHolder holder, out bool invertRight, out int renderOffset)
    {
        invertRight = false;
        renderOffset = 0;
        if (holder == null) return;
        var pairs = holder._assetTableValue?.list;
        if (pairs == null) throw new InvalidOperationException("Invalid native manga AssetHolder value table.");
        var values = new Dictionary<string, float>(StringComparer.Ordinal);
        foreach (var pair in pairs)
        {
            if (pair == null || pair.Key == null || values.ContainsKey(pair.Key))
                throw new InvalidOperationException("Invalid native manga AssetHolder value table.");
            values.Add(pair.Key, pair.Value);
        }
        if (values.TryGetValue("invert", out var invertValue))
        {
            // 0x50A49F5..4A26: Gallop.Math.Round0x1FFD0C0 uses double Round(0 digits,
            // AwayFromZero), then signed int >= 1. CVTTSD2SI yields int.MinValue for
            // NaN/overflow, hence neither nonfinite nor out-of-int-range values invert.
            double rounded = System.Math.Round((double)invertValue, 0, MidpointRounding.AwayFromZero);
            invertRight = rounded >= 1d && rounded <= int.MaxValue;
        }
        if (values.TryGetValue("render_offset", out var offsetValue) && !float.IsNaN(offsetValue) && !float.IsInfinity(offsetValue))
        {
            double rounded = System.Math.Round((double)offsetValue, 0, MidpointRounding.AwayFromZero);
            if (rounded >= int.MinValue && rounded <= int.MaxValue) renderOffset = (int)rounded;
        }
    }

    // Native MangameController.ShowMangame 0x4B2E670 applies _renderQueue (2000) + renderOffset
    // onto the instantiated manga eye materials when shown, drawing them above M_Face (1999)
    // while keeping them in the opaque character pass (<= 2500).
    public void ApplyNativeMangaRenderQueue(int mangaIndex)
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed) return;
        if (mangaIndex < 0 || mangaIndex >= _nativeMangaMaterials.Count) return;
        int queue = NativeMangaBaseRenderQueue + _nativeMangaRenderQueueOffsets[mangaIndex];
        var mats = _nativeMangaMaterials[mangaIndex];
        for (int i = 0; i < mats.Length; i++)
        {
            var mat = mats[i];
            if (mat != null && mat.renderQueue != queue) mat.renderQueue = queue;
        }
    }

    // Resolve exclusively against the preflighted model closure. No suffix search, UI
    // selection, implicit download, or first-object choice in a mixed bundle.
    private T ReadNativeInitializationAsset<T>(string path, bool required = true) where T : UnityEngine.Object
    {
        var resolution = new LiveResourceIndex(NativeLiveParts.Plan.RequiredAssetKeys).Resolve(path);
        if (resolution.Status == LiveResourceStatus.Missing && !required) return null;
        if (resolution.Status != LiveResourceStatus.Found)
            throw new InvalidOperationException("Native initialization resource " + resolution.Status + ": " + path);
        string key = resolution.Location.CatalogKey;
        var entry = NativeLiveParts.Resources.Select(record => record.Entry).Where(value => value != null && value.Name == key).Distinct().SingleOrDefault();
        if (entry == null || entry.Type != UmaFileType._3d_cutt)
            throw new InvalidOperationException("Native initialization asset was not registered: " + key);
        var matches = _nativeReadAssets(entry).OfType<T>().Where(value => value != null).ToArray();
        if (matches.Length != 1) throw new InvalidOperationException("Missing/ambiguous native " + typeof(T).Name + ": " + key);
        return matches[0];
    }

    private static IEnumerable<UnityEngine.Object> ReadNativeInitializationAssets(UmaDatabaseEntry entry)
    {
        // Same installed-only provider boundary as LiveNativeModelLoader.ReadBundle.
        if (!File.Exists(entry.Path)) throw new FileNotFoundException("Native initialization asset is not installed.", entry.Path);
        var bundle = UmaAssetManager.LoadAssetBundle(entry);
        if (bundle == null) throw new InvalidOperationException("Native initialization bundle could not load: " + entry.Name);
        return bundle.LoadAllAssets();
    }

    private void InitializeNativeSkirt()
    {
        if (_bodyAsset == null || _bodyClothAsset == null) return;
        // Runtime dictionary is restricted to entries captured by the model preflight.
        var entries = NativeLiveParts.Resources.Select(record => record.Entry).Where(value => value != null)
            .GroupBy(value => value.Name).ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        if (!SkirtAssetResolver.TryResolve(entries, _bodyAsset.Name, _bodyClothAsset.Name, out var skirtEntry))
        {
            _nativeInitializationIssues.Add("No preflighted skirt data resolved for body cloth: " + _bodyClothAsset.Name);
            return;
        }
        var data = ReadNativeInitializationAsset<SkirtParamDataAsset>(skirtEntry.Name);
        if (data._skirtBone == null || data._skirtBone.Count == 0) return;
        SkirtController = gameObject.AddComponent<SkirtController>();
        // General-dress ownership is the raw dress row, never a UI costume-string lookup.
        bool general = NativeLiveParts.Plan.Dress.Int("chara_id") == 0;
        if (!SkirtController.Initialize(data, CharaEntry.Id, general, BodyScale, cySpringDataContainers, this, _bodySkeletonRoot))
        {
            DestroyNativeOwnedObject(SkirtController); SkirtController = null;
            _nativeInitializationIssues.Add("Authored skirt data could not bind to the retained body skeleton: " + skirtEntry.Name);
            return;
        }
        SkirtController.SetPhysicsEnabled(EnablePhysics);
    }

    private void InitializeNativeMobAppearance()
    {
        if (!NativeLiveParts.Plan.Actor.IsMob) return;
        // SetupMayuVisible0x5070F50: MobMayuVisibleType.Hide=1 disables the
        // three identified mayu renderers' objects; Normal leaves authored state alone.
        if (NativeLiveParts.Plan.Actor.MayuVisibleType == 1)
            foreach (var slot in NativeLiveParts.Materials.Slots.Where(slot => slot.Role == LiveModelMaterialRole.Mayu))
                slot.Renderer.gameObject.SetActive(false);
        else if (NativeLiveParts.Plan.Actor.MayuVisibleType != 0)
            _nativeInitializationIssues.Add("Unknown mob mayu_visible_type: " + NativeLiveParts.Plan.Actor.MayuVisibleType);
        // InitMob0x5179856 -> shared0x1FFD020 converts int to float32 then multiplies
        // by0.0001f. SetHairCutOff0x506A690 binds only the primary hair material.
        LiveNativeFacialLighting.ApplyMobHairCutoff(NativeLiveParts);
    }

    public void LoadBody(UmaDatabaseEntry entry)
    {
        _bodyAsset = entry;
        Body = InstantiateEntry(entry, transform);
        UmaAnimator = Body.GetComponent<Animator>();

        if (IsMini)
        {
            UpBodyBone = Body.transform.Find("Position/Hip").gameObject;
        }
        else
        {
            UpBodyBone = Body.GetComponent<AssetHolder>()._assetTable["upbody_ctrl"] as GameObject;
        }

        if (ExactLiveBodyTextures != null) ApplyBodyTextureBindings();
        if (IsGeneric)
        {
            TextureList textures = GenericBodyTextures;
            string costumeIdShort = VarCostumeIdShort,
                   costumeIdLong = VarCostumeIdLong,
                   height = VarHeight,
                   skin = VarSkin,
                   socks = VarSocks,
                   bust = VarBust;

            foreach (Renderer r in Body.GetComponentsInChildren<Renderer>())
            {
                foreach (Material m in r.materials)
                {
                    m.name = m.name.Replace(" (Instance)", "");
                    string mainTex = "", toonMap = "", tripleMap = "", optionMap = "", zekkenNumberTex = "";

                    if (IsMini)
                    {
                        m.SetTexture("_MainTex", textures.Load(0));
                    }
                    else
                    {

                        if (m.shader.name.Contains("Noline") && m.shader.name.Contains("TSER"))
                        {
                            var s = Builder.ShaderList.Find(a => a.name == m.shader.name.Replace("Noline", "")); //Generic costume shader need to change manually.
                            if (s)
                            {
                                m.shader = s;
                            }
                        }

                        //BodyAlapha's shader need to change manually.


                        //修改(载入通用服装ColorSet相关)
                        if (m.name.Contains("bdy"))
                        {
                            if (m.name.Contains("Alpha"))
                            {
                                m.shader = UmaAssetManager.BodyAlphaShader;
                            }
                            else if (ExactLiveBodyTextures == null)
                            {

                                var areaTexCandidates = UmaViewerMain.Instance.AbChara.Where(a => a.Name.StartsWith(UmaDatabaseController.BodyPath + $"bdy{costumeIdShort}/textures") && a.Name.EndsWith("area")).ToList();
                                if (areaTexCandidates.Count > 0)
                                {
                                    foreach (var areaEntry in areaTexCandidates)
                                    {
                                        LoadTextures(areaEntry);
                                    }
                                    var defaultAreaTex = GenericBodyTextures.Load(t => t.name.Contains(costumeIdShort) && t.name.EndsWith("0_area"));
                                    if (defaultAreaTex != null)
                                    {
                                        m.SetTexture("_MaskColorTex", defaultAreaTex);
                                    }
                                    if (IsMob)
                                    {
                                        SetMaskColor(m, MobDressColor, true);
                                    }
                                    else
                                    {
                                        ApplyDressColorAndArea(m);
                                    }
                                }
                            }
                        }



                        // Exact plans already bound native roles; retain shader setup, not legacy color00 selection.
                        if (ExactLiveBodyTextures != null) continue;
                        switch (costumeIdShort.Split('_')[0]) //costume ID
                        {
                            case "0001":
                                switch (r.sharedMaterials.ToList().IndexOf(m))
                                {
                                    case 0:
                                        mainTex = $"tex_bdy{costumeIdShort}_00_waku0_diff";
                                        toonMap = $"tex_bdy{costumeIdShort}_00_waku0_shad_c";
                                        tripleMap = $"tex_bdy{costumeIdShort}_00_waku0_base";
                                        optionMap = $"tex_bdy{costumeIdShort}_00_waku0_ctrl";
                                        break;
                                    case 1:
                                        mainTex = $"tex_bdy{costumeIdShort}_00_{skin}_{bust}_{socks.PadLeft(2, '0')}_diff";
                                        toonMap = $"tex_bdy{costumeIdShort}_00_{skin}_{bust}_{socks.PadLeft(2, '0')}_shad_c";
                                        tripleMap = $"tex_bdy{costumeIdShort}_00_0_{bust}_00_base";
                                        optionMap = $"tex_bdy{costumeIdShort}_00_0_{bust}_00_ctrl";
                                        break;
                                    case 2:
                                        int color = UnityEngine.Random.Range(0, 4);
                                        mainTex = $"tex_bdy0001_00_zekken{color}_{bust}_diff";
                                        toonMap = $"tex_bdy0001_00_zekken{color}_{bust}_shad_c";
                                        tripleMap = $"tex_bdy0001_00_zekken0_{bust}_base";
                                        optionMap = $"tex_bdy0001_00_zekken0_{bust}_ctrl";
                                        break;
                                }

                                zekkenNumberTex = $"tex_bdy0001_00_num{UnityEngine.Random.Range(1, 18):d2}";
                                break;
                            case "0003":
                                mainTex = $"tex_bdy{costumeIdShort}_00_{skin}_{bust}_diff";
                                toonMap = $"tex_bdy{costumeIdShort}_00_{skin}_{bust}_shad_c";
                                tripleMap = $"tex_bdy{costumeIdShort}_00_0_{bust}_base";
                                optionMap = $"tex_bdy{costumeIdShort}_00_0_{bust}_ctrl";
                                break;
                            case "0006": case "0009": case "0015":
                                mainTex = $"tex_bdy{costumeIdLong}_{skin}_{bust}_{"00"}_diff";
                                toonMap = $"tex_bdy{costumeIdLong}_{skin}_{bust}_{"00"}_shad_c";
                                tripleMap = $"tex_bdy{costumeIdLong}_0_{bust}_00_base";
                                optionMap = $"tex_bdy{costumeIdLong}_0_{bust}_00_ctrl";
                                break;
                            default:
                                mainTex = $"tex_bdy{costumeIdLong}_{skin}_{bust}_diff";
                                toonMap = $"tex_bdy{costumeIdLong}_{skin}_{bust}_shad_c";
                                tripleMap = $"tex_bdy{costumeIdLong}_0_{bust}_base";
                                optionMap = $"tex_bdy{costumeIdLong}_0_{bust}_ctrl";
                                break;
                        }
                        Debug.Log("Looking for texture " + mainTex);
                        m.SetTexture("_MainTex", textures.Load(t => t.name == mainTex));
                        m.SetTexture("_ToonMap", textures.Load(t => t.name == toonMap));
                        m.SetTexture("_TripleMaskMap", textures.Load(t => t.name == tripleMap));
                        m.SetTexture("_OptionMaskMap", textures.Load(t => t.name == optionMap));

                        if (!string.IsNullOrEmpty(zekkenNumberTex))
                            m.SetTexture("_ZekkenNumberTex", textures.Load(t => t.name == zekkenNumberTex));
                    }
                }
            }
        }
        else
        {
            foreach (Renderer r in Body.GetComponentsInChildren<Renderer>())
            {

                //Tweak
                foreach (Material m in r.materials)
                {
                    m.name = m.name.Replace(" (Instance)", "");

                    //BodyAlapha's shader need to change manually.
                    if (m.name.Contains("bdy") && m.name.Contains("Alpha"))
                    {
                        m.shader = UmaAssetManager.BodyAlphaShader;
                    }
                }
            }
        }

        var assetholder = Body.GetComponent<AssetHolder>();
        if (assetholder)
        {
            BodyShaderEffectData = assetholder._assetTable["chara_shader_effect"] as CharaShaderEffectData;
            if (BodyShaderEffectData)
            {
                BodyShaderEffectData.Initialize();
            }
        }
    }

    // Uses only this actor's immutable plan and loaded texture entries. Never reads UI colour
    // state or Builder.CurrentUMAContainer. Roles are native TextureType0/1/2/3 and
    // CharaPartsHolder.SetBodyTexture0x5066FC0 (main index0, alpha/prop/billboard copies).
    public void ApplyBodyTextureBindings()
    {
        if (ExactLiveBodyTextures == null) throw new InvalidOperationException("No exact body texture plan.");
        if (!IsGeneric || IsMob || IsMini || Body == null)
            throw new NotSupportedException("Exact BaseColor binding needs a normal common body.");
        var keys = ExactLiveBodyTextures.DryKeys;
        var textures = keys.Select(key => GenericBodyTextures.LoadExact(key)).ToArray();
        var properties = new[] { "_MainTex", "_TripleMaskMap", "_OptionMaskMap", "_ToonMap" };
        var targets = new List<Renderer>();
        int bodies = 0;
        foreach (var renderer in Body.GetComponentsInChildren<Renderer>(true))
        {
            string name = renderer.name;
            bool primary = name == "M_Body";
            bool alpha = name.IndexOf("M_Body_Alpha", StringComparison.Ordinal) >= 0;
            bool prop = name.IndexOf("M_Body_Prop", StringComparison.Ordinal) >= 0;
            bool billboard = name == "M_Body_Billboard";
            if (!primary && !alpha && !prop && !billboard)
            {
                if (name.IndexOf("M_Body", StringComparison.Ordinal) >= 0)
                    throw new NotSupportedException("Unresolved native body renderer role: " + name);
                continue;
            }
            var materials = renderer.sharedMaterials;
            if (primary) bodies++;
            // Native material sorting/second-pass clone routing is not implemented here.
            if (materials.Length != 1)
                throw new NotSupportedException("Exact BaseColor material ordering is unresolved: " + name);
            var material = materials[0];
            if (material == null || properties.Any(property => !material.HasProperty(property)))
                throw new InvalidOperationException("Missing exact body texture properties: " + name);
            targets.Add(renderer);
        }
        if (bodies != 1) throw new InvalidOperationException("Expected one native M_Body renderer.");
        // Validate every target before acquiring explicit, source-preserving material instances.
        foreach (var renderer in targets)
            if (_bodyTextureLeases.TryGetValue(renderer, out var current) && !current.IsAlive)
                throw new InvalidOperationException("Exact body texture material was replaced: " + renderer.name);
        var acquired = new List<Renderer>();
        try
        {
            foreach (var renderer in targets)
                if (!_bodyTextureLeases.ContainsKey(renderer))
                {
                    _bodyTextureLeases.Add(renderer, RendererMaterialLease.Acquire(renderer, 0));
                    acquired.Add(renderer);
                }
            foreach (var renderer in targets)
            {
                var material = _bodyTextureLeases[renderer].Material;
                for (int role = 0; role < properties.Length; role++)
                    material.SetTexture(properties[role], textures[role]);
            }
        }
        catch
        {
            foreach (var renderer in acquired)
            {
                _bodyTextureLeases[renderer].Dispose();
                _bodyTextureLeases.Remove(renderer);
            }
            throw;
        }
    }

    public void ReleaseBodyTextureBindings()
    {
        foreach (var lease in _bodyTextureLeases.Values) lease.Dispose();
        _bodyTextureLeases.Clear();
    }

    public void LoadHead(UmaDatabaseEntry entry)
    {
        var textures = MobHeadTextures;
        GameObject head = InstantiateEntry(entry, transform);
        Head = head;

        AssetTable table = null;
        if (!IsMini)
        {
            table = Head.GetComponent<AssetHolder>()._assetTable;
        }

        //Some setting for Head
        EnableEyeTracking = UI.ModelSettings.EnableEyeTracking;

        foreach (Renderer r in head.GetComponentsInChildren<Renderer>())
        {
            foreach (Material m in r.materials)
            {
                m.name = m.name.Replace(" (Instance)", "");
                //only for mini umas
                if (head.name.Contains("mchr"))
                {
                    if (r.name.Contains("Hair"))
                    {
                        Hair = head;
                    }
                    if (r.name == "M_Face")
                    {
                        m.SetTexture("_MainTex", MiniHeadTextures.Load(t => t.name.Contains("face") && t.name.Contains("diff")));
                    }
                    if (r.name == "M_Cheek")
                    {
                        m.CopyPropertiesFromMaterial(Builder.TransMaterialCharas);
                        m.SetTexture("_MainTex", MiniHeadTextures.Load(t => t.name.Contains("cheek")));
                    }
                    if (r.name == "M_Mouth")
                    {
                        m.SetTexture("_MainTex", MiniHeadTextures.Load(t => t.name.Contains("mouth")));
                    }
                    if (r.name == "M_Eye")
                    {
                        m.SetTexture("_MainTex", MiniHeadTextures.Load(t => t.name.Contains("eye")));
                    }
                    if (r.name.StartsWith("M_Mayu_"))
                    {
                        m.SetTexture("_MainTex", MiniHeadTextures.Load(t => t.name.Contains("mayu")));
                    }
                }
                else
                {
                    if (IsMob)
                    {
                        if (m.name.EndsWith("eye"))
                        {
                            m.SetTexture("_MainTex", textures.LoadLast(t => t.name.Contains("_eye") && t.name.EndsWith("eye0")));
                            m.SetTexture("_High0Tex", textures.LoadLast(t => t.name.Contains("_eye") && t.name.EndsWith("hi00")));
                            m.SetTexture("_High1Tex", textures.LoadLast(t => t.name.Contains("_eye") && t.name.EndsWith("hi01")));
                            m.SetTexture("_High2Tex", textures.LoadLast(t => t.name.Contains("_eye") && t.name.EndsWith("hi02")));
                            m.SetTexture("_MaskColorTex", textures.LoadLast(t => t.name.Contains("_eye") && t.name.EndsWith("area")));
                            SetMaskColor(m, MobHeadColor, "eye", false);
                        }
                        if (m.name.EndsWith("face"))
                        {
                            m.SetTexture("_MainTex", textures.LoadLast(t => t.name.Contains("_face") && t.name.EndsWith("diff")));
                            m.SetTexture("_ToonMap", textures.LoadLast(t => t.name.Contains("_face") && t.name.EndsWith("shad_c")));
                            m.SetTexture("_TripleMaskMap", textures.LoadLast(t => t.name.Contains("_face") && t.name.EndsWith("base")));
                            m.SetTexture("_OptionMaskMap", textures.LoadLast(t => t.name.Contains("_face") && t.name.EndsWith("ctrl")));
                            m.SetTexture("_MaskColorTex", textures.LoadLast(t => t.name.Contains("_face") && t.name.EndsWith("area") && !t.name.Contains("_eye")));
                            SetMaskColor(m, MobHeadColor, "mayu", true);
                        }
                        if (m.name.EndsWith("mayu"))
                        {
                            m.SetTexture("_MainTex", textures.LoadLast(t => t.name.Contains("_face") && t.name.EndsWith("diff")));
                            m.SetTexture("_MaskColorTex", textures.LoadLast(t => t.name.Contains("_face") && t.name.EndsWith("area") && !t.name.Contains("_eye")));
                            SetMaskColor(m, MobHeadColor, "mayu", true);
                        }
                    }

                    //Glasses's shader need to change manually.
                    if (r.name.Contains("Hair") && r.name.Contains("Alpha"))
                    {
                        m.shader = UmaAssetManager.AlphaShader;
                    }

                    //Blush Setting
                    if(r.name.Contains("Cheek"))
                    {
                        r.gameObject.SetActive(false);
                        if (IsMob)
                        {
                            CheekTex_0 = MobHeadTextures.LoadLast(a => a.name.Contains("cheek0"));
                            CheekTex_1 = MobHeadTextures.LoadLast(a => a.name.Contains("cheek1"));
                        }
                        else
                        {
                            CheekTex_0 = table["cheek0"] as Texture;
                            CheekTex_1 = table["cheek1"] as Texture;
                        }
                    }

                    if(Main.AbList.TryGetValue("3d/chara/common/textures/tex_chr_tear00", out var tearEntry))
                    {
                        LoadedAssets.Add(tearEntry);
                        var ab =  UmaAssetManager.LoadAssetBundle(tearEntry, true, false);
                        var tex = ab.LoadAsset<Texture>("tex_chr_tear00");
                        StaticTear_L = table["tearmesh_l"] as GameObject;
                        StaticTear_R = table["tearmesh_r"] as GameObject;
                        if (StaticTear_L && StaticTear_R)
                        {
                            StaticTear_L.GetComponent<Renderer>().material.mainTexture = tex;
                            StaticTear_R.GetComponent<Renderer>().material.mainTexture = tex;
                        }
                    }

                    switch (m.shader.name)
                    {
                        case "Gallop/3D/Chara/MultiplyCheek":
                            m.shader = UmaAssetManager.CheekShader; ;
                            break;
                        case "Gallop/3D/Chara/ToonFace/TSER":
                            m.shader = UmaAssetManager.FaceShader;
                            m.SetFloat("_CylinderBlend", 0.25f);
                            m.SetColor("_RimColor", new Color(0, 0, 0, 0));
                            break;
                        case "Gallop/3D/Chara/ToonEye/T":
                            m.shader = UmaAssetManager.EyeShader;
                            m.SetFloat("_CylinderBlend", 0.25f);
                            break;
                        case "Gallop/3D/Chara/ToonHair/TSER":
                            m.shader = UmaAssetManager.HairShader;
                            m.SetFloat("_CylinderBlend", 0.25f);
                            break;
                        case "Gallop/3D/Chara/ToonMayu":
                            m.shader = UmaAssetManager.EyebrowShader;
                            m.renderQueue += 1; //fix eyebrows disappearing sometimes
                            break;
                        default:
                            Debug.Log(m.shader.name);
                            // m.shader = Shader.Find("Nars/UmaMusume/Body");
                            break;
                    }
                }

                m.SetFloat("_StencilMask", CharaEntry.Id);
            }
        }

        //shader effect
        var assetholder = head.GetComponent<AssetHolder>();
        if (assetholder)
        {
            HeadShaderEffectData = assetholder._assetTable["chara_shader_effect"] as CharaShaderEffectData;
            if (HeadShaderEffectData)
            {
                HeadShaderEffectData.Initialize();
            }
        }
    }

    public void LoadHair(UmaDatabaseEntry entry)
    {
        GameObject hair = InstantiateEntry(entry, transform);
        Hair = hair;
        var textures = MobHeadTextures;
        foreach (Renderer r in hair.GetComponentsInChildren<Renderer>())
        {
            foreach (Material m in r.materials)
            {
                m.name = m.name.Replace(" (Instance)", "");
                //Glasses's shader need to change manually.
                if (r.name.Contains("Hair") && r.name.Contains("Alpha"))
                {
                    m.shader = UmaAssetManager.AlphaShader;
                }

                if (m.name.EndsWith("_hair"))
                {
                    m.SetTexture("_MainTex", textures.Load(t => t.name.Contains("_hair") && t.name.EndsWith("diff")));
                    m.SetTexture("_ToonMap", textures.Load(t => t.name.Contains("_hair") && t.name.EndsWith("shad_c")));
                    m.SetTexture("_OptionMaskMap", textures.Load(t => t.name.Contains("_hair") && t.name.EndsWith("ctrl")));
                    m.SetTexture("_MaskColorTex", textures.Load(t => t.name.Contains("_hair") && t.name.EndsWith("area")));
                    SetMaskColor(m, MobHeadColor, "hair", true);
                    if (IsMob)
                    {
                        var cutoff = CharaData["hair_cutoff"].ToString(); 
                        m.SetFloat("_Cutoff", int.Parse(cutoff) / 10000f); //Not entirely correct, but effective
                        m.SetTexture("_TripleMaskMap", textures.Load(t => t.name.Contains("_hair") && t.name.EndsWith(CharaData["sex"].ToString() + "_base")));
                    }
                    else
                    {
                        m.SetTexture("_TripleMaskMap", textures.Load(t => t.name.Contains("_hair") && t.name.EndsWith("base")));
                    }
                }

                switch (m.shader.name)
                {
                    case "Gallop/3D/Chara/ToonHair/TSER":
                        m.shader = UmaAssetManager.HairShader;
                        m.SetFloat("_CylinderBlend", 0.25f);
                        break;
                    default:
                        Debug.Log(m.shader.name);
                        // m.shader = Shader.Find("Nars/UmaMusume/Body");
                        break;
                }
            }
        }
    }


    //修改(载入专用尾巴相关)
    //Tweak
    public void LoadExclusiveTail(UmaDatabaseEntry entry)
    {
        GameObject go = entry.Get<GameObject>();
        Tail = Instantiate(go, transform);

        foreach (Renderer r in Tail.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material m in r.materials)
            {
                m.name = m.name.Replace(" (Instance)", "");
            }
        }
    }


    public void LoadTail(UmaDatabaseEntry entry)
    {
        Tail = InstantiateEntry(entry, transform);
        var textures = TailTextures;
        foreach (Renderer r in Tail.GetComponentsInChildren<Renderer>())
        {
            foreach (Material m in r.materials)
            {
                m.name = m.name.Replace(" (Instance)", "");
                m.SetTexture("_MainTex", textures.Load(t => t.name.EndsWith("diff")));
                m.SetTexture("_ToonMap", textures.Load(t => t.name.Contains("shad")));
                m.SetTexture("_TripleMaskMap", textures.Load(t => t.name.Contains("base")));
                m.SetTexture("_OptionMaskMap", textures.Load(t => t.name.Contains("ctrl")));
                if (IsMob)
                {
                    SetMaskColor(m, MobHeadColor, "tail", true);
                }
            }
        }
    }

    public void LoadTear(UmaDatabaseEntry entry)
    {
        GameObject go = entry.Get<GameObject>();
        if (go.name.EndsWith("000"))
        {
            TearPrefab_0 = go;
        }
        else if (go.name.EndsWith("001"))
        {
            TearPrefab_1 = go;
        }
    }



    //修改(载入通用服装ColorSet相关)
    public void RefreshDressColor()
    {
        if (NativeLiveParts != null) return; // NativeLiveParts.Materials owns dress textures/palettes.
        if (ExactLiveBodyTextures != null) return; // BaseColor indices are not UI mask palettes.
        foreach (var materialHelper in Materials)
        {
            var mat = materialHelper.Mat;
            if (mat == null) continue;
    
            if (mat.name.Contains("bdy") && !mat.name.Contains("Alpha"))
            {
                if (mat.HasProperty("_MaskColorTex"))
                {
                    if (IsMob)
                    {
                        SetMaskColor(mat, MobDressColor, true);
                    }
                    else
                    {
                        ApplyDressColorAndArea(mat);
                    }
                }
            }
        }
    }



    //修改(载入通用服装ColorSet相关)
    private void ApplyDressColorAndArea(Material mat)
    {
        var uma = Builder.CurrentUMAContainer;
        if (uma == null || string.IsNullOrEmpty(uma.VarCostumeIdShort)) return;

        string selectedId = UmaViewerUI.CurrentSelectedColorSetId;
        var parts = uma.VarCostumeIdShort.Split('_');
        if (parts.Length < 2) return;

        if (!int.TryParse(parts[0], out int bodyType)) return;
        if (!int.TryParse(parts[1], out int bodyTypeSub)) return;

        DataRow charaColor = null;
        var dressRow = UmaDatabaseController.Instance.DressData.FirstOrDefault(row =>
            int.Parse(row["body_type"].ToString()) == bodyType &&
            int.Parse(row["body_type_sub"].ToString()) == bodyTypeSub);

        if (dressRow != null && dressRow["body_setting"].ToString() == "4")
        {
            string dressId = dressRow["id"].ToString();
            var colorSetRows = UmaDatabaseController.Instance.CharaDressColor
                .Where(row => row["dress_id"].ToString() == dressId).ToList();

            charaColor = !string.IsNullOrEmpty(selectedId)
                ? colorSetRows.FirstOrDefault(row => row["id"].ToString() == selectedId)
                : null;
            if (charaColor == null && colorSetRows.Count > 0) charaColor = colorSetRows.First();
        }
        else
        {
            charaColor = !string.IsNullOrEmpty(selectedId)
                ? UmaDatabaseController.Instance.CharaDressColor.FirstOrDefault(row => row["id"].ToString() == selectedId)
                : null;
            if (charaColor == null) charaColor = UmaDatabaseController.Instance.CharaDressColor.FirstOrDefault();
        }

        if (charaColor == null) return;

        Texture2D areaTex = null;
        try
        {
            if (charaColor.Table.Columns.Contains("area_map_id"))
            {
                int areaMapId = Convert.ToInt32(charaColor["area_map_id"]);
                string suffix = areaMapId.ToString("D2") + "_area";
                areaTex = GenericBodyTextures.Load(t => t.name.EndsWith(suffix));
            }
        }
        catch { }

        if (areaTex != null) mat.SetTexture("_MaskColorTex", areaTex);
        SetMaskColor(mat, charaColor, false);
    }



    private void SetMaskColor(Material mat, DataRow colordata, bool IsMob)
    {
        mat.EnableKeyword("USE_MASK_COLOR");
        Color c1, c2, c3, c4, c5, c6, t1, t2, t3, t4, t5, t6;
        if (IsMob)
        {
            ColorUtility.TryParseHtmlString(colordata["color_r1"].ToString(), out c1);
            ColorUtility.TryParseHtmlString(colordata["color_r2"].ToString(), out c2);
            ColorUtility.TryParseHtmlString(colordata["color_g1"].ToString(), out c3);
            ColorUtility.TryParseHtmlString(colordata["color_g2"].ToString(), out c4);
            ColorUtility.TryParseHtmlString(colordata["color_b1"].ToString(), out c5);
            ColorUtility.TryParseHtmlString(colordata["color_b2"].ToString(), out c6);
            ColorUtility.TryParseHtmlString(colordata["toon_color_r1"].ToString(), out t1);
            ColorUtility.TryParseHtmlString(colordata["toon_color_r2"].ToString(), out t2);
            ColorUtility.TryParseHtmlString(colordata["toon_color_g1"].ToString(), out t3);
            ColorUtility.TryParseHtmlString(colordata["toon_color_g2"].ToString(), out t4);
            ColorUtility.TryParseHtmlString(colordata["toon_color_b1"].ToString(), out t5);
            ColorUtility.TryParseHtmlString(colordata["toon_color_b2"].ToString(), out t6);
        }
        else
        {


            //修改(载入通用服装ColorSet相关)
            ColorUtility.TryParseHtmlString(colordata["color_r1"].ToString(), out c1);
            ColorUtility.TryParseHtmlString(colordata["color_r2"].ToString(), out c2);
            ColorUtility.TryParseHtmlString(colordata["color_g1"].ToString(), out c3);
            ColorUtility.TryParseHtmlString(colordata["color_g2"].ToString(), out c4);
            ColorUtility.TryParseHtmlString(colordata["color_b1"].ToString(), out c5);
            ColorUtility.TryParseHtmlString(colordata["color_b2"].ToString(), out c6);
            ColorUtility.TryParseHtmlString(colordata["toon_color_r1"].ToString(), out t1);
            ColorUtility.TryParseHtmlString(colordata["toon_color_r2"].ToString(), out t2);
            ColorUtility.TryParseHtmlString(colordata["toon_color_g1"].ToString(), out t3);
            ColorUtility.TryParseHtmlString(colordata["toon_color_g2"].ToString(), out t4);
            ColorUtility.TryParseHtmlString(colordata["toon_color_b1"].ToString(), out t5);
            ColorUtility.TryParseHtmlString(colordata["toon_color_b2"].ToString(), out t6);


        }

        mat.SetColor("_MaskColorR1", c1);
        mat.SetColor("_MaskColorR2", c2);
        mat.SetColor("_MaskColorG1", c3);
        mat.SetColor("_MaskColorG2", c4);
        mat.SetColor("_MaskColorB1", c5);
        mat.SetColor("_MaskColorB2", c6);
        mat.SetColor("_MaskToonColorR1", t1);
        mat.SetColor("_MaskToonColorR2", t2);
        mat.SetColor("_MaskToonColorG1", t3);
        mat.SetColor("_MaskToonColorG2", t4);
        mat.SetColor("_MaskToonColorB1", t5);
        mat.SetColor("_MaskToonColorB2", t6);
    }

    private void SetMaskColor(Material mat, DataRow colordata, string prefix, bool hastoon)
    {
        mat.EnableKeyword("USE_MASK_COLOR");
        Color c1, c2, c3, c4, c5, c6, t1, t2, t3, t4, t5, t6;
        ColorUtility.TryParseHtmlString(colordata[$"{prefix}_color_r1"].ToString(), out c1);
        ColorUtility.TryParseHtmlString(colordata[$"{prefix}_color_r2"].ToString(), out c2);
        ColorUtility.TryParseHtmlString(colordata[$"{prefix}_color_g1"].ToString(), out c3);
        ColorUtility.TryParseHtmlString(colordata[$"{prefix}_color_g2"].ToString(), out c4);
        ColorUtility.TryParseHtmlString(colordata[$"{prefix}_color_b1"].ToString(), out c5);
        ColorUtility.TryParseHtmlString(colordata[$"{prefix}_color_b2"].ToString(), out c6);
        mat.SetColor("_MaskColorR1", c1);
        mat.SetColor("_MaskColorR2", c2);
        mat.SetColor("_MaskColorG1", c3);
        mat.SetColor("_MaskColorG2", c4);
        mat.SetColor("_MaskColorB1", c5);
        mat.SetColor("_MaskColorB2", c6);
        if (hastoon)
        {
            ColorUtility.TryParseHtmlString(colordata[$"{prefix}_toon_color_r1"].ToString(), out t1);
            ColorUtility.TryParseHtmlString(colordata[$"{prefix}_toon_color_r2"].ToString(), out t2);
            ColorUtility.TryParseHtmlString(colordata[$"{prefix}_toon_color_g1"].ToString(), out t3);
            ColorUtility.TryParseHtmlString(colordata[$"{prefix}_toon_color_g2"].ToString(), out t4);
            ColorUtility.TryParseHtmlString(colordata[$"{prefix}_toon_color_b1"].ToString(), out t5);
            ColorUtility.TryParseHtmlString(colordata[$"{prefix}_toon_color_b2"].ToString(), out t6);
            mat.SetColor("_MaskToonColorR1", t1);
            mat.SetColor("_MaskToonColorR2", t2);
            mat.SetColor("_MaskToonColorG1", t3);
            mat.SetColor("_MaskToonColorG2", t4);
            mat.SetColor("_MaskToonColorB1", t5);
            mat.SetColor("_MaskToonColorB2", t6);
        }
    }

    public void LoadPhysics(UmaDatabaseEntry entry)
    {
        if (!PhysicsContainer)
        {
            PhysicsContainer = new GameObject("PhysicsController");
            PhysicsContainer.transform.SetParent(transform);
        }
        var instance = InstantiateEntry(entry, PhysicsContainer.transform);
        // Preserve the actual loaded asset-index identity while it is known; no bundle/name scan at wind startup.
        foreach (var container in instance.GetComponentsInChildren<CySpringDataContainer>(true))
            _springSourcePaths.Add(container, entry.Name);
        if (_bodyAsset != null && !entry.Name.Contains("_bust"))
        {
            string directory = _bodyAsset.Name.Substring(0, _bodyAsset.Name.LastIndexOf('/') + 1);
            if (entry.Name.StartsWith(directory, StringComparison.Ordinal)
                && Path.GetFileName(entry.Name).StartsWith("pfb_bdy", StringComparison.Ordinal)) _bodyClothAsset = entry;
        }
    }

    public void LoadAnimation(UmaDatabaseEntry entry) => TryLoadAnimation(entry);

    // Preview admission belongs to this model. A failed live transition can leave the old
    // UI.LiveTime flag set; it must not veto a fresh preview or release a live/gacha sampler.
    // readClip is the exact resource boundary; dependent clips share it within this request.
    public bool TryLoadAnimation(UmaDatabaseEntry entry, Func<UmaDatabaseEntry, AnimationClip> readClip = null)
    {
        if (IsLive || NativeLiveParts != null || ExternalAnimationClock) return false;
        if (entry == null) throw new ArgumentNullException(nameof(entry));
        if (UmaAnimator == null || OverrideController == null || UmaAnimator.runtimeAnimatorController != OverrideController)
            throw new InvalidOperationException("Preview animation requires this model's Animator and override controller.");
        var clip = readClip != null ? readClip(entry) : entry.Get<AnimationClip>();
        if (clip == null) throw new InvalidOperationException("Preview animation asset has no AnimationClip: " + entry.Name);
        clip.name = entry.Name; // Need the complete indexed path to find dependent clips.
        return LoadAnimation(clip, readClip);
    }

    private void LoadAnimation(AnimationClip clip) => LoadAnimation(clip, null);

    private bool LoadAnimation(AnimationClip clip, Func<UmaDatabaseEntry, AnimationClip> readClip)
    {
        if (clip.name.EndsWith("_s"))
        {
            OverrideController["clip_s"] = clip;
        }
        else if (clip.name.EndsWith("_e"))
        {
            OverrideController["clip_e"] = clip;
        }
        else if (clip.name.Contains("tail"))
        {
            if (IsMini) return false;
            UpBodyReset();
            OverrideController["clip_t"] = clip;
            UmaAnimator.Play("motion_t", 1, 0);
        }
        else if (clip.name.EndsWith("_face"))
        {
            if (IsMini) return false;
            LoadFaceAnimation(clip, readClip);
        }
        else if (clip.name.EndsWith("_face_additive"))
        {
            if (IsMini) return false;
            if (HeadBone == null) throw new InvalidOperationException("Preview additive animation requires the model's head bone.");
            LoadFaceAnimation(clip, readClip);
        }
        else if (clip.name.Contains("_ear"))
        {
            if (IsMini) return false;
            LoadEarAnimation(clip, readClip);
        }
        else if (clip.name.EndsWith("_pos"))
        {
            if (IsMini) return false;
            OverrideController["clip_p"] = clip;
            UmaAnimator.Play("motion_p", 2, 0);
        }
        else if (clip.name.EndsWith("_cam"))
        {
            Builder.SetPreviewCamera(clip);
        }
        else if (clip.name.Contains("_loop"))
        {
            UpBodyReset();
            if (isAnimatorControl && FaceDrivenKeyTarget)
            {
                FaceDrivenKeyTarget.ResetLocator();
                isAnimatorControl = false;
            }

            if (Main.AbList.TryGetValue($"{clip.name.Replace("/body", "/facial")}_face", out UmaDatabaseEntry entry))
            {
                TryLoadAnimation(entry, readClip);
            }

            if (Main.AbList.TryGetValue($"{clip.name.Replace("/body", "/facial")}_ear", out entry))
            {
                TryLoadAnimation(entry, readClip);
            }

            UmaDatabaseEntry motion_e = null, motion_s = null;
            if (Main.AbList.TryGetValue(clip.name.Replace("_loop", "_s"), out motion_s))
            {
                TryLoadAnimation(motion_s, readClip);
            }

            if (OverrideController["clip_2"].name.Contains("_loop"))
            {
                if (!OverrideController["clip_2"].name.Contains("hom_"))//home end animation not for interpolation
                {
                    if (Main.AbList.TryGetValue(OverrideController["clip_2"].name.Replace("_loop", "_e"), out motion_e))
                    {
                        TryLoadAnimation(motion_e, readClip);
                    }
                }
            }

            Builder.SetPreviewCamera(null);
            OverrideController["clip_1"] = OverrideController["clip_2"];
            OverrideController["clip_2"] = clip;
            UmaAnimator.Play("motion_1", 0, 0);
            UmaAnimator.SetTrigger((motion_s != null && motion_e != null) ? "next_e" : ((motion_s != null) ? "next_s" : "next"));
        }
        else
        {
            if (FaceDrivenKeyTarget)
            {
                FaceDrivenKeyTarget.ResetLocator();
                isAnimatorControl = false;
            }
            UpBodyReset();
            var pos_weight = UmaAnimator.GetLayerWeight(2);
            UmaAnimator.Rebind();
            UmaAnimator.SetLayerWeight(2, pos_weight); //keep position layer weight
            OverrideController["clip_2"] = clip;
            // If Cut-in, play immediately without state interpolation

            if (Main.AbList.TryGetValue($"{clip.name.Replace("/body", "/facial")}_face", out UmaDatabaseEntry facialMotion))
            {
                TryLoadAnimation(facialMotion, readClip);
            }

            var add_dir_name = Path.GetDirectoryName(clip.name.Replace("/body", "/facial"));
            var add_file_name = Path.GetFileName(clip.name);
            if (Main.AbList.TryGetValue($"{add_dir_name.Replace(Path.DirectorySeparatorChar, '/')}/additive/{add_file_name}_face_additive_data", out UmaDatabaseEntry additiveData))
            {
                var data = additiveData.Get<FacialAdditiveMotionAsset>();
                if (data != null && data.AnimationClip)
                {
                    LoadAnimation(data.AnimationClip, readClip);
                }
            }
            else if(FacialAdditiveController)
            {
                FacialAdditiveController.StartPlay(null);
            }

            if (Main.AbList.TryGetValue($"{clip.name.Replace("/body", "/facial")}_ear", out UmaDatabaseEntry earMotion))
            {
                TryLoadAnimation(earMotion, readClip);
            }

            string camPath = $"{clip.name.Replace("/body", "/camera")}_cam";
            if (!Main.AbList.TryGetValue(camPath, out UmaDatabaseEntry cameraMotion))
            {
                string sharedCamBase = System.Text.RegularExpressions.Regex.Replace(
                    clip.name.Replace("/body", "/camera"), @"_(?:chr\d+|mob\d+)$", string.Empty);
                if (sharedCamBase != clip.name.Replace("/body", "/camera"))
                    Main.AbList.TryGetValue($"{sharedCamBase}_cam", out cameraMotion);
            }
            if (cameraMotion != null)
            {
                TryLoadAnimation(cameraMotion, readClip);
            }
            else
            {
                Builder.SetPreviewCamera(null);
            }

            if (Main.AbList.TryGetValue($"{clip.name.Replace("/body", "/position")}_pos", out UmaDatabaseEntry posMotion))
            {
                TryLoadAnimation(posMotion, readClip);
            }
            else
            {
                OverrideController["clip_p"] = null;
            }

            if (IsMini)
            {
                Builder.SetPreviewCamera(null);
            }

            if (clip.name.Contains("crd") || clip.name.Contains("res_chr"))
            {

                if (clip.name.Contains("_cti_crd"))
                {
                    ResetDynamicBone();
                    var dir = Path.GetDirectoryName(clip.name).Replace("\\", "/");
                    string[] param = Path.GetFileName(clip.name).Split('_');
                    if (param.Length > 4)
                    {
                        int index = int.Parse(param[4]);
                        if (index == 1)
                        {
                            var cur = index + 1;
                            while (true)
                            {
                                var nextSearch = $"{dir}/{param[0]}_{param[1]}_{param[2]}_{param[3]}_{cur.ToString().PadLeft(2, '0')}";
                                if (Main.AbList.TryGetValue(nextSearch, out UmaDatabaseEntry result))
                                {
                                    UmaAssetManager.LoadAssetBundle(result);
                                    cur++;
                                }
                                else break;
                            }
                        }

                        index++;
                        var next = $"{dir}/{param[0]}_{param[1]}_{param[2]}_{param[3]}_{index.ToString().PadLeft(2, '0')}";
                        if (Main.AbList.TryGetValue(next, out UmaDatabaseEntry nextMotion))
                        {
                            var aevent = new AnimationEvent
                            {
                                time = clip.length * 0.99f,
                                stringParameter = (nextMotion != null ? nextMotion.Name : null),
                                functionName = (nextMotion != null ? "SetNextAnimationCut" : "SetEndAnimationCut")
                            };
                            clip.AddEvent(aevent);
                        }
                    }
                }

            }

            UmaAnimator.Play("motion_2", 0, 0);
        }
        return true;
    }

    private void LoadFaceAnimation(AnimationClip clip, Func<UmaDatabaseEntry, AnimationClip> readClip)
    {
        if (clip.name.Contains("_s_"))
        {
            FaceOverrideController["clip_s"] = clip;
        }
        else if (clip.name.Contains("_e_"))
        {
            FaceOverrideController["clip_e"] = clip;
        }
        else if (clip.name.EndsWith("_face_additive"))
        {
            if (HeadBone)
            {
                if (FacialAdditiveController == null)
                {
                    var ini_speed = UmaAnimator? UmaAnimator.speed : 1f;
                    FacialAdditiveController = new FacialAdditiveMotionController(HeadBone.transform, name, ini_speed);
                }
                FacialAdditiveController.StartPlay(clip);
            }
        }
        else if (clip.name.Contains("_loop"))
        {
            isAnimatorControl = true;
            FaceDrivenKeyTarget.ResetLocator();
            UmaDatabaseEntry motion_e = null;
            UmaDatabaseEntry motion_s = null;
            if (Main.AbList.TryGetValue(clip.name.Replace("_loop", "_s"), out motion_s))
            {
                TryLoadAnimation(motion_s, readClip);
            }

            if (FaceOverrideController["clip_2"].name.Contains("_loop"))
            {
                if (!FaceOverrideController["clip_2"].name.Contains("hom_"))//home end animation not for interpolation
                {
                    if (Main.AbList.TryGetValue(FaceOverrideController["clip_2"].name.Replace("_loop", "_e"), out motion_e))
                    {
                        TryLoadAnimation(motion_e, readClip);
                    }
                }
            }

            FaceOverrideController["clip_1"] = FaceOverrideController["clip_2"];
            FaceOverrideController["clip_2"] = clip;
            UmaFaceAnimator.Play("motion_1", 0, 0);
            UmaFaceAnimator.SetTrigger((motion_s != null && motion_e != null) ? "next_e" : ((motion_s != null) ? "next_s" : "next"));
        }
        else
        {
            isAnimatorControl = true;
            FaceDrivenKeyTarget.ResetLocator();
            FaceOverrideController["clip_2"] = clip;
            UmaFaceAnimator.Play("motion_2", 0, 0);
        }
    }

    private void LoadEarAnimation(AnimationClip clip, Func<UmaDatabaseEntry, AnimationClip> readClip)
    {
        if (clip.name.Contains("_s_"))
        {
            FaceOverrideController["clip_s_ear"] = clip;
        }
        else if (clip.name.Contains("_e_"))
        {
            FaceOverrideController["clip_e_ear"] = clip;
        }
        else if (clip.name.Contains("_loop"))
        {
            UmaDatabaseEntry motion_e = null;
            UmaDatabaseEntry motion_s = null;
            if (Main.AbList.TryGetValue(clip.name.Replace("_loop", "_s"), out motion_s))
            {
                TryLoadAnimation(motion_s, readClip);
            }

            if (FaceOverrideController["clip_2_ear"].name.Contains("_loop"))
            {
                if (!FaceOverrideController["clip_2_ear"].name.Contains("hom_"))//home end animation not for interpolation
                {
                    if (Main.AbList.TryGetValue(FaceOverrideController["clip_2_ear"].name.Replace("_loop", "_e"), out motion_e))
                    {
                        TryLoadAnimation(motion_e, readClip);
                    }
                }
            }

            FaceOverrideController["clip_1_ear"] = FaceOverrideController["clip_2_ear"];
            FaceOverrideController["clip_2_ear"] = clip;
            UmaFaceAnimator.Play("motion_1", 1, 0);
            UmaFaceAnimator.SetTrigger((motion_s != null && motion_e != null) ? "next_e_ear" : ((motion_s != null) ? "next_s_ear" : "next_ear"));
        }
        else
        {
            if (FaceOverrideController["clip_2"].name == "clip_2")
            {
                isAnimatorControl = true;
                FaceDrivenKeyTarget.ResetLocator();
            }
            FaceOverrideController["clip_2_ear"] = clip;
            UmaFaceAnimator.Play("motion_2", 1, 0);
        }
    }

    public void SetNextAnimationCut(string cutName)
    {
        UmaViewerMain.Instance.AbList.TryGetValue(cutName, out UmaDatabaseEntry asset);
        LoadAnimation(asset);
    }

    public void SetEndAnimationCut()
    {
        UI.AnimationSettings.Pause();
    }

    public void LoadFaceMorph(int id, string costumeId)
    {
        if (NativeLiveParts != null)
        {
            LoadNativeLiveFaceMorph();
            return;
        }
        if (!Head) return;
        var locatorEntry = Main.AbList["3d/animator/drivenkeylocator"];
        LoadedAssets.Add(locatorEntry);
        var bundle = UmaAssetManager.LoadAssetBundle(locatorEntry);
        var locator = Instantiate(bundle.LoadAsset("DrivenKeyLocator"), transform) as GameObject;
        locator.name = "DrivenKeyLocator";

        var headBone = (GameObject)Head.GetComponent<AssetHolder>()._assetTable["head"];
        var eyeLocator_L = headBone.transform.Find("Eye_target_locator_L");
        var eyeLocator_R = headBone.transform.Find("Eye_target_locator_R");

        var mangaEntry = new List<UmaDatabaseEntry>()
        {
            Main.AbList["3d/effect/charaemotion/pfb_eff_chr_emo_eye_000"],
            Main.AbList["3d/effect/charaemotion/pfb_eff_chr_emo_eye_001"],
            Main.AbList["3d/effect/charaemotion/pfb_eff_chr_emo_eye_002"],
            Main.AbList["3d/effect/charaemotion/pfb_eff_chr_emo_eye_003"],
        };
        var mangaObjects = new List<GameObject>();
        mangaEntry.ForEach(entry =>
        {
            LoadedAssets.Add(entry);
            AssetBundle ab = UmaAssetManager.LoadAssetBundle(entry);
            var obj = ab.LoadAsset(Path.GetFileNameWithoutExtension(entry.Name)) as GameObject;
            obj.SetActive(false);

            var leftObj = Instantiate(obj, eyeLocator_L.transform);
            new List<Renderer>(leftObj.GetComponentsInChildren<Renderer>(true)).ForEach(a => { 
                a.material.SetFloat("_StencilMask", id);
                a.material.SetFloat("_StencilComp", (float)UnityEngine.Rendering.CompareFunction.Equal);
                a.material.SetFloat("_StencilOp", (float)UnityEngine.Rendering.StencilOp.Keep);
                a.material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            });
            LeftMangaObject.Add(leftObj);

            var RightObj = Instantiate(obj, eyeLocator_R.transform);
            if (RightObj.TryGetComponent<AssetHolder>(out var holder))
            {
                if (holder._assetTableValue["invert"] > 0)
                    RightObj.transform.localScale = new Vector3(-1, 1, 1);
            }
            new List<Renderer>(RightObj.GetComponentsInChildren<Renderer>(true)).ForEach(a => { 
                a.material.SetFloat("_StencilMask", id);
                a.material.SetFloat("_StencilComp", (float)UnityEngine.Rendering.CompareFunction.Equal);
                a.material.SetFloat("_StencilOp", (float)UnityEngine.Rendering.StencilOp.Keep);
                a.material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            });
            RightMangaObject.Add(RightObj);
        });

        var tearEntry = new List<UmaDatabaseEntry>() {
            Main.AbList["3d/chara/common/tear/tear000/pfb_chr_tear000"],
            Main.AbList["3d/chara/common/tear/tear001/pfb_chr_tear001"],
        };

        if (tearEntry.Count > 0)
        {
            tearEntry.ForEach(a => LoadTear(a));
        }

        if (TearPrefab_0 && TearPrefab_1)
        {
            var p0 = TearPrefab_0;
            var p1 = TearPrefab_1;
            var t = headBone.transform;
            TearControllers.Add(new TearController(CharaEntry.Id, t, Instantiate(p0, t), Instantiate(p1, t), 0, 1));
            TearControllers.Add(new TearController(CharaEntry.Id, t, Instantiate(p0, t), Instantiate(p1, t), 1, 1));
            TearControllers.Add(new TearController(CharaEntry.Id, t, Instantiate(p0, t), Instantiate(p1, t), 0, 0));
            TearControllers.Add(new TearController(CharaEntry.Id, t, Instantiate(p0, t), Instantiate(p1, t), 1, 0));
        }

        var firsehead = Head;
        var faceDriven = Instantiate(firsehead.GetComponent<AssetHolder>()._assetTable["facial_target"]) as FaceDrivenKeyTarget;

        //Need Instantiate or not?
        var earDriven = firsehead.GetComponent<AssetHolder>()._assetTable["ear_target"] as DrivenKeyTarget;
        var faceOverride = firsehead.GetComponent<AssetHolder>()._assetTable["face_override"] as FaceOverrideData;

        faceDriven._earTarget = earDriven._targetFaces;
        FaceDrivenKeyTarget = faceDriven;
        FaceDrivenKeyTarget.Container = this;
        FaceOverrideData = faceOverride;
        faceOverride?.SetEnable(UI.ModelSettings.EnableFaceOverride);
        faceDriven.DrivenKeyLocator = locator.transform;
        var facialBones = NativeLiveParts != null && _bodySkeletonRoot != null
            ? _bodySkeletonRoot.GetComponentsInChildren<Transform>(true) : firsehead.GetComponentsInChildren<Transform>();
        faceDriven.Initialize(UmaUtility.ConvertArrayToDictionary(facialBones),
            cySpringDataContainers.SelectMany(container => container.RestPoseNodes));

        var emotionDriven = ScriptableObject.CreateInstance<FaceEmotionKeyTarget>();
        emotionDriven.name = $"char{id}_{costumeId}_emotion_target";
        FaceEmotionKeyTarget = emotionDriven;
        emotionDriven.FaceDrivenKeyTarget = faceDriven;
        emotionDriven.FaceEmotionKey = UmaDatabaseController.Instance.FaceTypeData;
        emotionDriven.Initialize();
    }

    public Material GetNativeLiveMaterial(Renderer renderer, int materialIndex = 0)
    {
        if (NativeLiveParts == null || NativeLiveParts.IsDisposed || renderer == null)
            throw new InvalidOperationException("Native material owner/renderer is not alive.");
        var slot = NativeLiveParts.Materials.Slots.SingleOrDefault(value => value.Renderer == renderer && value.Slot == materialIndex);
        if (slot == null) throw new InvalidOperationException("Prepare the native renderer root before borrowing its material: " + renderer.name);
        return NativeLiveParts.Materials.MaterialFor(slot);
    }

    private void LoadNativeLiveFaceMorph()
    {
        if (FaceDrivenKeyTarget != null) throw new InvalidOperationException("Native facial state is already initialized.");
        var headHolder = Head.GetComponent<AssetHolder>();
        // MergeNativeLiveModel preserved the body holder's Head pointer and remapped the
        // head holder's duplicate PPtr. Never recapture the destroyed head-prefab bone.
        var head = HeadBone.transform;
        var leftEye = head.Find("Eye_target_locator_L");
        var rightEye = head.Find("Eye_target_locator_R");
        if (leftEye == null || rightEye == null) throw new InvalidOperationException("Native eye target locators are missing on the surviving Head.");
        var locatorPrefab = ReadNativeInitializationAsset<GameObject>("3d/animator/drivenkeylocator");
        var locator = Instantiate(locatorPrefab, transform, false);
        locator.name = "DrivenKeyLocator";
        foreach (var animator in locator.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
        // Keep source prefabs untouched. Only instantiated roots are hidden/prepared; the
        // prepared material lease is captured AFTER preparation and remains stable at finalize.
        _nativeMangaRenderQueueOffsets.Clear();
        _nativeMangaMaterials.Clear();
        var mangaMatsScratch = new List<Material>(4);
        for (int i = 0; i < 4; i++)
        {
            var prefab = ReadNativeInitializationAsset<GameObject>($"3d/effect/charaemotion/pfb_eff_chr_emo_eye_{i:D3}");
            ReadNativeMangaSettings(prefab.GetComponent<AssetHolder>(), out bool invertRight, out int renderOffset);
            GameObject CreateManga(Transform parent, bool right)
            {
                var instance = Instantiate(prefab, parent, false);
                instance.SetActive(false);
                NativeLiveParts.PrepareRendererRoot(instance.transform, LiveModelResourceRole.Head);
                if (right && invertRight)
                    // ShowMangame0x50A4B49..4BA4 assigns, not multiplies, RIGHT_OBJ_SCALE;
                    // StaticVariableDefine.CG3D.MangameController.cctor0x5784080 = (-1,1,1).
                    instance.transform.localScale = new Vector3(-1f, 1f, 1f);
                return instance;
            }
            var left = CreateManga(leftEye, false);
            var right = CreateManga(rightEye, true);
            LeftMangaObject.Add(left);
            RightMangaObject.Add(right);
            mangaMatsScratch.Clear();
            if (NativeLiveParts.Materials != null)
            {
                var slots = NativeLiveParts.Materials.Slots;
                foreach (var instance in new[] { left, right })
                    foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                        for (int s = 0; s < slots.Count; s++)
                            if (slots[s].Renderer == renderer)
                                mangaMatsScratch.Add(NativeLiveParts.Materials.MaterialFor(slots[s]));
            }
            _nativeMangaRenderQueueOffsets.Add(renderOffset);
            _nativeMangaMaterials.Add(mangaMatsScratch.ToArray());
        }
        InitializeNativeTearOwner(headHolder, locator.transform);
        var cheek = GetNativePartRenderer(LiveModelResourceRole.Head, "M_Cheek");
        if (cheek != null) cheek.gameObject.SetActive(false);
        var faceSource = NativeObject(headHolder, "facial_target") as FaceDrivenKeyTarget;
        // A mob's ear target may be authored on its independent hair holder. Prefer the
        // head's explicit binding; never append/mutate the source target lists.
        var earSource = NativeObject(headHolder, "ear_target") as DrivenKeyTarget;
        if (earSource == null && Hair != null) earSource = NativeObject(Hair.GetComponent<AssetHolder>(), "ear_target") as DrivenKeyTarget;
        if (faceSource == null || earSource == null) throw new InvalidOperationException("Native facial_target/ear_target is missing.");
        FaceDrivenKeyTarget = OwnNativeObject(Gallop.FaceDrivenKeyTarget.CreateNativeInstance(faceSource, earSource));
        FaceDrivenKeyTarget.Container = this;
        var overrideSource = NativeObject(headHolder, "face_override") as FaceOverrideData;
        FaceOverrideData = overrideSource != null ? OwnNativeObject(Instantiate(overrideSource)) : null;
        FaceDrivenKeyTarget.DrivenKeyLocator = locator.transform;
        var facialBones = BuildNativeFacialBones();
        FaceDrivenKeyTarget.Initialize(facialBones, cySpringDataContainers.SelectMany(container => container.RestPoseNodes));
        FaceDrivenKeyTarget.ChangeMorph(); // Initialize authored rest state, not a preview smile.
        var blinkSettings = ReadNativeInitializationAsset<EyeBlinkSettingData>("3d/Animator/ast_eyeblink_set", false);
        FaceDrivenKeyTarget.InitializeNativeBlink(blinkSettings);
        NativeIsEyeBlinking = () => FaceDrivenKeyTarget != null && FaceDrivenKeyTarget.NativeEyeBlink.IsBlinking;
    }

    private void InitializeNativeTearOwner(AssetHolder headHolder, Transform locator)
    {
        StaticTear_L = NativeObject(headHolder, "tearmesh_l") as GameObject;
        StaticTear_R = NativeObject(headHolder, "tearmesh_r") as GameObject;
        // TearController.OnInitialize0x50BB395/3BB: both authored tearmesh bindings are
        // required even for the four animated drops. Do not manufacture missing meshes.
        if (StaticTear_L == null || StaticTear_R == null) return;
        NativeLiveParts.PrepareRendererRoot(StaticTear_L.transform, LiveModelResourceRole.Head);
        NativeLiveParts.PrepareRendererRoot(StaticTear_R.transform, LiveModelResourceRole.Head);
        var common = ReadNativeInitializationAsset<Texture>("3d/chara/common/textures/tex_chr_tear00");
        NativeTearSurface = new LiveNativeTearSurface(StaticTear_L, StaticTear_R, common,
            renderer => GetNativeLiveMaterial(renderer), () => !NativeLiveParts.IsDisposed && NativeLiveParts.Materials.IsAlive);
        _nativeTearLocator = locator.Find("Cheek_Ctrl");
        var attachments = new LiveNativeTearAttachments(FindBoneByName);
        if (!attachments.IsValid) return; // Initialize0x50BA3A7..51B stops on a missing attachment.
        for (int i = 0; i < 4; i++)
        {
            var runtime = new LiveNativeTearRuntime(HeadBone.transform, attachments, id =>
            {
                string path = $"3d/chara/common/tear/tear{id:D3}/pfb_chr_tear{id:D3}";
                var prefab = ReadNativeInitializationAsset<GameObject>(path, false);
                if (prefab == null) return null;
                var instance = Instantiate(prefab, HeadBone.transform, false);
                instance.SetActive(false);
                NativeLiveParts.PrepareRendererRoot(instance.transform, LiveModelResourceRole.Head);
                return instance;
            }, renderer => GetNativeLiveMaterial(renderer), (id, holder) => SelectNativeTearClip(id, headHolder, holder),
                () => !NativeLiveParts.IsDisposed && NativeLiveParts.Materials.IsAlive,
                () => NativeIsEyeBlinking != null ? NativeIsEyeBlinking() : throw new InvalidOperationException("Native tear requires the live eye-blink state provider."));
            runtime.SetRenderQueue(NativeTearSurface.RenderQueue);
            TearControllers.Add(TearController.CreateNativeRuntime(runtime, i % 2, i < 2 ? 1 : 0));
        }
    }

    private AnimationClip SelectNativeTearClip(int id, AssetHolder headHolder, AssetHolder tearHolder)
    {
        string key = $"anm_tear{id:D3}_00";
        AnimationClip clip = null;
        // PrepareModel0x50BD120..298: external override flag>0.5, embedded head key,
        // then default_animation on the tear prefab, in this exact order.
        if (LiveNativeTearRuntime.Value(headHolder, key) > .5f)
        {
            var actor = NativeLiveParts.Plan.Actor;
            string path = actor.IsMob
                ? $"3d/chara/head/chr{actor.CharacterId:D4}_00/facial/anm_chr{actor.CharacterId:D4}_00_face{actor.FaceModelId:D3}_tear{id:D3}_00"
                : $"3d/chara/head/chr{actor.CharacterId:D4}_{NativeLiveParts.Plan.HeadSubId:D2}/facial/anm_chr{actor.CharacterId:D4}_{NativeLiveParts.Plan.HeadSubId:D2}_tear{id:D3}_00";
            clip = ReadNativeInitializationAsset<AnimationClip>(path, false);
        }
        if (clip == null) clip = NativeObject(headHolder, key) as AnimationClip;
        if (clip == null) clip = NativeObject(tearHolder, "default_animation") as AnimationClip;
        return clip;
    }

    private bool IsNativeModelTransform(Transform node)
    {
        if (node == null || NativeLiveParts == null || NativeLiveParts.IsDisposed) return false;
        for (var current = node; current != null; current = current.parent)
        {
            if (current.GetComponent<LiveProp>() != null) return false;
            var owner = current.GetComponent<UmaContainerCharacter>();
            if (owner != null) return owner == this;
        }
        return false;
    }

    private static string NativeRelativePath(Transform root, Transform node)
    {
        if (node == null || node == root) return null;
        var names = new List<string>();
        for (var current = node; current != root; current = current.parent)
        {
            if (current == null) return null;
            names.Add(current.name);
        }
        names.Reverse();
        return string.Join("/", names);
    }

    private static void AddNativeTransformBinding(Dictionary<string, Transform> cache, string path, Transform node)
    {
        if (string.IsNullOrEmpty(path)) return;
        if (!cache.TryGetValue(path, out var existing)) cache.Add(path, node);
        else if (existing != node) cache[path] = null; // Ambiguous forever; never select the first sibling.
    }

    private Dictionary<string, Transform> BuildNativeFacialBones()
    {
        var result = new Dictionary<string, Transform>(StringComparer.Ordinal);
        // Keep the native cache stable across later manga/tear/locator/collider creation.
        // Original inactive helper roots (e.g. installed Eye_base_info_R) are model nodes too.
        foreach (var pair in _boneByNameCache)
            if (IsNativeModelTransform(pair.Value)) result.Add(pair.Key, pair.Value);
        var arrays = FaceDrivenKeyTarget._earTarget.SelectMany(target => target._faceGroupInfo)
            .Concat(FaceDrivenKeyTarget._eyeTarget.SelectMany(target => target._faceGroupInfo))
            .Concat(FaceDrivenKeyTarget._eyebrowTarget.SelectMany(target => target._faceGroupInfo))
            .Concat(FaceDrivenKeyTarget._mouthTarget.SelectMany(target => target._faceGroupInfo));
        foreach (string path in arrays.SelectMany(group => group._trsArray).Select(trs => trs._path).Where(path => !string.IsNullOrEmpty(path)).Distinct())
        {
            if (result.ContainsKey(path)) continue;
            var cache = path.IndexOf('/') >= 0 ? _nativeFacialPathCache : _boneByNameCache;
            if (!cache.TryGetValue(path, out var node) || !IsNativeModelTransform(node))
                throw new InvalidOperationException("Native facial target is missing or ambiguous in the surviving model: " + path);
            result.Add(path, node);
        }
        return result;
    }

    public void SetupBoneHandles()
    {
        if (IsLive) return;
        UIHandleCharacterRoot rootHandle = UIHandleCharacterRoot.CreateAsChild(this);

        var humanBones = GetHumanBones();
        var ikNames = new[] { "Hip", "Wrist_L", "Wrist_R", "Ankle_L", "Ankle_R" };
        foreach (var bone in humanBones)
        {
            List<BoneTags> tags = new List<BoneTags>() { BoneTags.Humanoid };
            if (bone.name.EndsWith("_L")) tags.Add(BoneTags.Left);
            if (bone.name.EndsWith("_R")) tags.Add(BoneTags.Right);

            if (ikNames.Any(x => x == bone.name))
            {
                var go = new GameObject(bone.name + "_IK_Handle");
                go.transform.parent = bone.transform;
                go.transform.localPosition = Vector3.zero;
                go.transform.rotation = bone.transform.rotation;
                go.transform.localScale = Vector3.one;
                var handle = UIHandleBone.CreateAsChild(go, new List<BoneTags>() { BoneTags.IK });
                rootHandle.ChildHandles.Add(handle);
            }

            if (bone.name != "Hip")
            {
                var handle = UIHandleBone.CreateAsChild(bone, tags).WithLineRenderer();
                rootHandle.ChildHandles.Add(handle);
            }
            else
            {
                var handle = UIHandleBone.CreateAsChild(bone, tags);
                rootHandle.ChildHandles.Add(handle);
            }
        }

        var wrist_L = humanBones.Find(b => b.name == "Wrist_L");
        foreach(var fingerBone in wrist_L.transform.GetComponentsInChildren<Transform>())
        {
            if(fingerBone.name.StartsWith("Index") || fingerBone.name.StartsWith("Middle") || fingerBone.name.StartsWith("Ring") || fingerBone.name.StartsWith("Pinky") || fingerBone.name.StartsWith("Thumb"))
            {
                List<BoneTags> tags = new List<BoneTags>() { BoneTags.Left, BoneTags.Finger };

                var handle = UIHandleBone.CreateAsChild(fingerBone, tags).SetScale(0.25f).WithLineRenderer();
                rootHandle.ChildHandles.Add(handle);
            }
        }

        var wrist_R = humanBones.Find(b => b.name == "Wrist_R");
        foreach (var fingerBone in wrist_R.transform.GetComponentsInChildren<Transform>())
        {
            if (fingerBone.name.StartsWith("Index") || fingerBone.name.StartsWith("Middle") || fingerBone.name.StartsWith("Ring") || fingerBone.name.StartsWith("Pinky") || fingerBone.name.StartsWith("Thumb"))
            {
                List<BoneTags> tags = new List<BoneTags>() { BoneTags.Right, BoneTags.Finger };

                var handle = UIHandleBone.CreateAsChild(fingerBone, tags).SetScale(0.25f).WithLineRenderer();
                rootHandle.ChildHandles.Add(handle);
            }
        }

        var allBones = SaveBones();
        foreach(var bone in allBones.Where(b => b.Tags.Contains(BoneTags.Dynamic)))
        {
            var handle = UIHandleBone.CreateAsChild(bone.Bone, bone.Tags).SetColor(Color.gray).SetScale(0.15f).WithLineRenderer();
            rootHandle.ChildHandles.Add(handle);
        }

        handleRoot = rootHandle;
    }

    public List<SerializableBone> SaveBones()
    {
        var boneList = new List<SerializableBone>();

        GatherSerializableBonesRecursive(Position, boneList, 0);

        return boneList;
    }

    private void GatherSerializableBonesRecursive(Transform current, List<SerializableBone> bones, int depth)
    {
        for(int i = 0; i < current.childCount; i++)
        {
            GatherSerializableBonesRecursive(current.GetChild(i), bones, depth + 1);
        }

        //this can be optimized by keeping track if the bone is dynamic
        //and generating a list of tags beforehand
        //otherwise getComponentInParent() is called for every bone
        var bone = new SerializableBone(current, true);
        
        if(depth == 0)
        {
            //make it independent from character name
            bone.ParentName = "root";
        }

        bones.Add(bone);
    }

    public bool LoadBones(PoseData data, PoseLoadOptions options)
    {
        var currentBones = SaveBones();

        foreach (var bone in currentBones)
        {
            if (!options.Root && bone.ParentName == "root") continue;
            if (!options.Physics && bone.Tags.Contains(BoneTags.Dynamic)) continue;

            if (bone.Bone == null)
            {
                Debug.LogError($"Target bone {bone.Name} does not reference a bone in the scene.");
                continue;
            }

            var savedBone = data.Bones.FirstOrDefault(b => b.Name == bone.Name && b.ParentName == bone.ParentName);
            if (savedBone == null) continue;

            savedBone.Transform.ApplyTo(bone.Bone, options);
        }

        //could add a 'bone not found' threshold for returning false
        return true;
    }

    public List<Transform> GetHumanBones()
    {
        if(_humanoidBones == null)
        {
            var animator = UmaAnimator;

            List<Transform> list = new List<Transform>(animator.gameObject.GetComponentsInChildren<Transform>());

            _humanoidBones = new List<Transform>()
            {
                list.Find(t => t.name.Equals("Hip")),
                list.Find(t => t.name.Equals("Waist")),
                list.Find(t => t.name.Equals("Spine")),
                list.Find(t => t.name.Equals("Chest")),
                list.Find(t => t.name.Equals("Neck")),
                list.Find(t => t.name.Equals("Head")),

                list.Find(t => t.name.Equals("Shoulder_L")),
                list.Find(t => t.name.Equals("Arm_L")),
                list.Find(t => t.name.Equals("Elbow_L")),
                list.Find(t => t.name.Equals("Wrist_L")),

                list.Find(t => t.name.Equals("Shoulder_R")),
                list.Find(t => t.name.Equals("Arm_R")),
                list.Find(t => t.name.Equals("Elbow_R")),
                list.Find(t => t.name.Equals("Wrist_R")),

                list.Find(t => t.name.Equals("Thigh_L")),
                list.Find(t => t.name.Equals("Knee_L")),
                list.Find(t => t.name.Equals("Ankle_L")),
                list.Find(t => t.name.Equals("Toe_L")),

                list.Find(t => t.name.Equals("Thigh_R")),
                list.Find(t => t.name.Equals("Knee_R")),
                list.Find(t => t.name.Equals("Ankle_R")),
                list.Find(t => t.name.Equals("Toe_R"))
            };
        }

        return _humanoidBones.Where(b => b != null).ToList();
    }

    public List<SerializableMorph> SaveMorphs(bool changedOnly)
    {
        if (FaceDrivenKeyTarget == null)
        {
            return new List<SerializableMorph>();
        }

        if (changedOnly)
        {
            return FaceDrivenKeyTarget.AllMorphs.Where(morph => morph.weight != 0).Select(morph => new SerializableMorph(morph)).ToList();
        }
        else
        {
            return FaceDrivenKeyTarget.AllMorphs.Select(morph => new SerializableMorph(morph)).ToList();
        }
    }

    public bool LoadMorphs(PoseData data)
    {
        var currentMorphs = SaveMorphs(false);

        foreach (var morph in currentMorphs)
        {
            var savedMorph = data.Morphs.FirstOrDefault(b => b.Name == morph.Name);
            if (savedMorph == null)
            {
                morph.Morph.weight = 0;
            }
            else
            {
                savedMorph.ApplyTo(this, morph.Morph, false);
            }
        }

        this.FaceDrivenKeyTarget.ChangeMorph();

        return true;
    }

    public void ResetBodyPose()
    {
        if(InitBoneTransform == null)
        {
            return;
        }
        foreach (var pair in InitBoneTransform)
        {
            pair.Key.SetPositionAndRotation(pair.Value.pos, pair.Value.rot);
        }
    }

    public List<UmaDatabaseEntry> GetAssetsList()
    {
        return LoadedAssets
            .Concat(TailTextures.GetLoadedAssets())
            .Concat(GenericBodyTextures.GetLoadedAssets())
            .Concat(MiniHeadTextures.GetLoadedAssets())
            .Concat(MobHeadTextures.GetLoadedAssets())
            .Distinct().ToList();
    }

    private GameObject InstantiateEntry(UmaDatabaseEntry entry, Transform parent)
    {
        if (!LoadedAssets.Contains(entry))
        {
            foreach (var asset in UmaAssetManager.SearchAB(UmaViewerMain.Instance, entry))
            {
                if (!LoadedAssets.Contains(asset))
                {
                    LoadedAssets.Add(asset);
                }
            }
        }
        return Instantiate(entry.Get<GameObject>(), parent.transform);
    }
}
