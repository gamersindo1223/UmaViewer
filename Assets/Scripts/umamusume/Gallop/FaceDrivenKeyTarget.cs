using Gallop.Live.Cutt;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static DynamicBone;
using static Gallop.DrivenKeyComponent;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop
{
    public class FaceDrivenKeyTarget : ScriptableObject
    {
        public UmaContainerCharacter Container;

        public List<EyeTarget> _eyeTarget;
        public List<EyebrowTarget> _eyebrowTarget;
        public List<MouthTarget> _mouthTarget;
        public List<TargetInfomation> _earTarget;

        public Dictionary<string, Transform> Objs;
        private FacialMorph BaseLEarMorph, BaseREarMorph;
        private FacialMorph BaseLEyeBrowMorph, BaseREyeBrowMorph;
        private FacialMorph BaseLEyeMorph, BaseREyeMorph;
        private FacialMorph BaseMouthMorph;
        public FacialMorph LeftEyeXrange, LeftEyeYrange, RightEyeXrange, RightEyeYrange;


        public List<FacialMorph> EarMorphs = new List<FacialMorph>();
        public List<FacialMorph> EyeBrowMorphs = new List<FacialMorph>();
        public List<FacialMorph> EyeMorphs = new List<FacialMorph>();
        public List<FacialMorph> MouthMorphs = new List<FacialMorph>();
        public List<FacialOtherMorph> OtherMorphs = new List<FacialOtherMorph>();
        public List<FacialMorph> AllMorphs => EarMorphs.Concat(EyeBrowMorphs).Concat(EyeMorphs).Concat(MouthMorphs).Concat(OtherMorphs).ToList();

        public Transform DrivenKeyLocator;
        public Transform EyeballCtrl_L_Locator, EyeballCtrl_R_Locator, EyeballCtrl_All_Locator;

        Dictionary<Transform, Vector3> RotationRecorder = new Dictionary<Transform, Vector3>();
        Dictionary<Particle, Vector3> ParticleRecorder = new Dictionary<Particle, Vector3>();
        readonly Dictionary<ISpringRestPoseNode, Vector3> SpringRotationRecorder =
            new Dictionary<ISpringRestPoseNode, Vector3>();

        List<FacialMorph> leftEyeMorph = new List<FacialMorph>();
        List<FacialMorph> rightEyeMorph = new List<FacialMorph>();

        List<FacialMorph> leftEyebrowMorph = new List<FacialMorph>();
        List<FacialMorph> rightEyebrowMorph = new List<FacialMorph>();

        List<FacialMorph> leftEarMorph = new List<FacialMorph>();
        List<FacialMorph> rightEarMorph = new List<FacialMorph>();

        FacialOtherMorph CheekMorph;
        FacialOtherMorph ShadeMorph;
        FacialOtherMorph MangaMorph;
        FacialOtherMorph StaticTearMorph;
        List<FacialOtherMorph> TearMorphs = new List<FacialOtherMorph>();
        private bool nativeInstance, nativeInitialized, isNativeLocatorRead;
        public Live.LiveNativeEyeBlink NativeEyeBlink { get; private set; }
        private readonly Dictionary<FacialMorph, float> nativeEyeInput = new Dictionary<FacialMorph, float>();
        private readonly Dictionary<FacialMorph, float> nativeEyeFrom = new Dictionary<FacialMorph, float>();
        private readonly Dictionary<FacialMorph, float> nativeEyeTo = new Dictionary<FacialMorph, float>();
        private readonly Dictionary<FacialMorph, float> nativeEyePresented = new Dictionary<FacialMorph, float>();
        private bool nativeBlinkPresentation, nativeBlinkRestoring;
        private float nativeBlinkBlendTime, nativeBlinkBlendDuration;
        private long nativeBlinkTick = long.MinValue;

        public void InitializeNativeBlink(EyeBlinkSettingData settings)
        {
            if (!nativeInstance || NativeEyeBlink != null) throw new InvalidOperationException("Native blink must be initialized once on an isolated facial instance.");
            foreach (var morph in EyeMorphs) nativeEyeInput[morph] = morph.weight;
            NativeEyeBlink = new Live.LiveNativeEyeBlink(settings, Live.LiveNativeEyeBlink.DefaultIgnore, BeginNativeBlinkFace);
        }
        private void BeginNativeBlinkFace(int? eyeId, float duration)
        {
            nativeEyeFrom.Clear(); nativeEyeTo.Clear();
            nativeBlinkRestoring = !eyeId.HasValue;
            foreach (var morph in EyeMorphs)
            {
                if (morph.index == (int)FacialEyeId.XRange || morph.index == (int)FacialEyeId.YRange) continue;
                nativeEyeFrom[morph] = nativeEyePresented.TryGetValue(morph, out float displayed) ? displayed : morph.weight;
                nativeEyeTo[morph] = eyeId.HasValue ? morph.index == eyeId.Value ? 1f : 0f
                    : nativeEyeInput.TryGetValue(morph, out var value) ? value : 0f;
            }
            nativeBlinkBlendTime = 0f; nativeBlinkBlendDuration = duration;
        }
        public void AdvanceNativeBlink(long tick, float smoothModelDeltaTime)
        {
            if (NativeEyeBlink == null || nativeBlinkTick == tick) return;
            nativeBlinkTick = tick;
            NativeEyeBlink.DisableByOverride = Container.FaceOverrideData != null && Container.FaceOverrideData.Enable && Container.FaceOverrideData.IsDisableEyeBlink;
            var right = new Dictionary<int, float>(); var left = new Dictionary<int, float>();
            foreach (var pair in nativeEyeInput) (pair.Key.direction ? left : right)[pair.Key.index] = pair.Value;
            NativeEyeBlink.Advance(tick, smoothModelDeltaTime, right, left);
            if (!NativeEyeBlink.Updated || !NativeEyeBlink.Enabled || nativeEyeTo.Count == 0) return;
            nativeBlinkBlendTime += smoothModelDeltaTime;
            float t = nativeBlinkBlendDuration > 0f ? Mathf.Clamp01(nativeBlinkBlendTime / nativeBlinkBlendDuration) : 1f;
            foreach (var pair in nativeEyeTo)
            {
                float target = nativeBlinkRestoring && nativeEyeInput.TryGetValue(pair.Key, out var currentInput) ? currentInput : pair.Value;
                pair.Key.weight = Mathf.LerpUnclamped(nativeEyeFrom[pair.Key], target, t);
                nativeEyePresented[pair.Key] = pair.Key.weight;
            }
            nativeBlinkPresentation = true;
            try { ChangeMorphEye(); }
            finally
            {
                nativeBlinkPresentation = false;
                // Weights remain the authored input for future tracks/eye-range updates;
                // the published transforms retain this frame's blink presentation.
                foreach (var pair in nativeEyeInput) pair.Key.weight = pair.Value;
            }
        }
        public void RequestNativeBlink(bool force)
        {
            if (NativeEyeBlink == null) return;
            var right = new Dictionary<int, float>(); var left = new Dictionary<int, float>();
            foreach (var pair in nativeEyeInput) (pair.Key.direction ? left : right)[pair.Key.index] = pair.Value;
            NativeEyeBlink.Request(force, right, left);
        }

        // TrsArray contains mutable Transform/particle/rest-node bindings. Copy authored
        // values only, even when two outfits/actors use the same bundled ear/face targets.
        public static FaceDrivenKeyTarget CreateNativeInstance(FaceDrivenKeyTarget face, DrivenKeyTarget ears)
        {
            if (face == null || ears == null) throw new ArgumentNullException("Native facial and ear targets are required.");
            List<FaceGroupInfo> CopyGroups(List<FaceGroupInfo> groups)
            {
                if (groups == null) throw new InvalidOperationException("Native facial group list is missing.");
                return groups.Select(group => new FaceGroupInfo
                {
                    _trsArray = (group?._trsArray ?? throw new InvalidOperationException("Native facial TRS list is missing."))
                        .Select(trs => trs == null ? throw new InvalidOperationException("Native facial TRS entry is missing.") : new TrsArray
                        {
                            _path = trs._path, _isValidScaleTransform = trs._isValidScaleTransform,
                            _position = trs._position, _rotation = trs._rotation, _scale = trs._scale,
                            IsOverrideTarget = trs.IsOverrideTarget
                        }).ToList()
                }).ToList();
            }
            var result = CreateInstance<FaceDrivenKeyTarget>();
            try
            {
                result.name = face.name;
                result._eyeTarget = face._eyeTarget.Select(target => new EyeTarget { _faceGroupInfo = CopyGroups(target._faceGroupInfo) }).ToList();
                result._eyebrowTarget = face._eyebrowTarget.Select(target => new EyebrowTarget { _faceGroupInfo = CopyGroups(target._faceGroupInfo) }).ToList();
                result._mouthTarget = face._mouthTarget.Select(target => new MouthTarget { _faceGroupInfo = CopyGroups(target._faceGroupInfo) }).ToList();
                result._earTarget = ears._targetFaces.Select(target => new TargetInfomation { _faceGroupInfo = CopyGroups(target._faceGroupInfo) }).ToList();
                result.nativeInstance = true;
                return result;
            }
            catch
            {
                if (Application.isPlaying) Destroy(result); else DestroyImmediate(result);
                throw;
            }
        }

        public void Initialize(Dictionary<string, Transform> objs, IEnumerable<ISpringRestPoseNode> springNodes = null)
        {
            if (nativeInstance && nativeInitialized) throw new InvalidOperationException("Native facial rest bindings cannot be rebuilt in place.");
            if (nativeInstance && (Container == null || Container.NativeLiveParts == null || springNodes == null))
                throw new InvalidOperationException("Native facial initialization needs its model and explicit stable spring nodes.");
            nativeInitialized = nativeInstance;
            Objs = objs;

            var nodes = new Dictionary<Transform, ISpringRestPoseNode>();
            void AddNode(ISpringRestPoseNode node)
            {
                if (node == null || node.Transform == null) return;
                if (nodes.TryGetValue(node.Transform, out var existing) && !ReferenceEquals(existing, node))
                    throw new InvalidOperationException("Multiple spring owners bind the same facial transform.");
                nodes[node.Transform] = node;
            }
            if (springNodes != null)
            {
                foreach (var node in springNodes) AddNode(node);
            }
            else if (Container.cySpringDataContainers != null)
            {
                foreach (CySpringDataContainer spring in Container.cySpringDataContainers)
                    if (spring != null)
                        foreach (DynamicBone dynamicbone in spring.DynamicBones)
                            if (dynamicbone != null)
                                foreach (var particle in dynamicbone.Particles) AddNode(particle);
            }

            for (int i = 0; i < _earTarget.Count; i++)
            {
                for (int j = 0; j < _earTarget[i]._faceGroupInfo.Count; j++)
                {
                    FacialMorph morph = new FacialMorph();
                    morph.index = i;
                    morph.direction = j > 0;
                    morph.name = "Ear_" + i + "_" + (morph.direction ? "L" : "R");
                    morph.tag = Enum.GetName(typeof(EarType), i);
                    morph.trsArray = _earTarget[i]._faceGroupInfo[j]._trsArray;
                    foreach (TrsArray trs in morph.trsArray)
                    {
                        Objs.TryGetValue(trs._path, out trs.transform);
                        trs.isPhysics = false;
                        trs.physicsParticle = null;
                        trs.springRestPoseNode = null;
                        if (trs.transform != null && nodes.TryGetValue(trs.transform, out var node))
                        {
                            trs.isPhysics = true;
                            trs.springRestPoseNode = node;
                            trs.physicsParticle = node as Particle;
                        }
                    }
                    if (i == 0)
                    {
                        if (morph.direction) BaseLEarMorph = morph;
                        else BaseREarMorph = morph;
                    }
                    else
                    {
                        if (morph.direction) leftEarMorph.Add(morph);
                        else rightEarMorph.Add(morph);

                        EarMorphs.Add(morph);
                    }
                }
            }

            for (int i = 0; i < _eyebrowTarget.Count; i++)
            {
                for (int j = 0; j < _eyebrowTarget[i]._faceGroupInfo.Count; j++)
                {
                    FacialMorph morph = new FacialMorph();
                    morph.index = i;
                    morph.direction = j > 0;
                    morph.name = "EyeBrow_" + i + "_" + (morph.direction ? "L" : "R");
                    morph.tag = Enum.GetName(typeof(LiveTimelineDefine.FacialEyebrowId), i);
                    morph.trsArray = _eyebrowTarget[i]._faceGroupInfo[j]._trsArray;
                    foreach (TrsArray trs in morph.trsArray)
                    {
                        Objs.TryGetValue(trs._path, out trs.transform);
                    }
                    if (i == 0)
                    {
                        if (morph.direction) BaseLEyeBrowMorph = morph;
                        else BaseREyeBrowMorph = morph;
                    }
                    else
                    {
                        if (morph.direction) leftEyebrowMorph.Add(morph);
                        else rightEyebrowMorph.Add(morph);

                        EyeBrowMorphs.Add(morph);
                    }
                }
            }

            for (int i = 0; i < _eyeTarget.Count; i++)
            {
                for (int j = 0; j < _eyeTarget[i]._faceGroupInfo.Count; j++)
                {
                    FacialMorph morph = new FacialMorph();
                    morph.index = i;
                    morph.direction = j > 0;
                    morph.name = "Eye_" + i + "_" + (morph.direction ? "L" : "R");
                    morph.tag = Enum.GetName(typeof(LiveTimelineDefine.FacialEyeId), i);
                    morph.trsArray = _eyeTarget[i]._faceGroupInfo[j]._trsArray;
                    foreach (TrsArray trs in morph.trsArray)
                    {
                         Objs.TryGetValue(trs._path,out trs.transform);
                    }
                    if (i == 0)
                    {
                        if (morph.direction) BaseLEyeMorph = morph;
                        else BaseREyeMorph = morph;
                    }
                    else
                    {
                        if (i == 20)
                        {
                            if (morph.direction) LeftEyeXrange = morph;
                            else RightEyeXrange = morph;
                        }
                        else if (i == 21)
                        {
                            if (morph.direction) LeftEyeYrange = morph;
                            else RightEyeYrange = morph;
                        }

                        if (morph.direction) leftEyeMorph.Add(morph);
                        else rightEyeMorph.Add(morph);

                        EyeMorphs.Add(morph);
                    }
                }
            }

            for (int i = 0; i < _mouthTarget.Count; i++)
            {
                for (int j = 0; j < _mouthTarget[i]._faceGroupInfo.Count; j++)
                {
                    FacialMorph morph = new FacialMorph();
                    morph.index = i;
                    morph.direction = j > 0;
                    morph.name = "Mouth_" + i + "_" + j;
                    morph.tag = Enum.GetName(typeof(LiveTimelineDefine.FacialMouthId), i);
                    morph.trsArray = _mouthTarget[i]._faceGroupInfo[j]._trsArray;
                    foreach (TrsArray trs in morph.trsArray)
                    {
                        Objs.TryGetValue(trs._path, out trs.transform);
                    }
                    if (i == 0)
                    {
                        BaseMouthMorph = morph;
                    }
                    else
                    {
                        MouthMorphs.Add(morph);
                    }
                }
            }

            InitializeExtra();
            SetupAnimator();

            if (Container.NativeLiveParts == null && UmaViewerUI.Instance)
                UmaViewerUI.Instance.LoadFacialPanels(this);
        }

        public void InitializeExtra()
        {
            if (Container.CheekTex_0)
            {
                var cheekRenderer = Container.NativeLiveParts != null
                    ? Container.GetNativePartRenderer(Live.LiveModelResourceRole.Head, "M_Cheek")
                    : Container.Head.transform.Find("M_Cheek").GetComponent<Renderer>();
                if (cheekRenderer == null) throw new InvalidOperationException("Native cheek texture has no renderer.");
                var CheekMorph = new FacialOtherMorph
                {
                    name = "Cheek_Ctrl",
                    locator = DrivenKeyLocator.Find("Cheek_Ctrl"),
                    BindGameObject = cheekRenderer.gameObject
                };
                var bindMaterial = Container.NativeLiveParts != null ? Container.GetNativeLiveMaterial(cheekRenderer) : cheekRenderer.material;

                BindProperty cheekProperty = new BindProperty()
                {
                    BindMaterial = bindMaterial,
                    Part = BindProperty.LocatorPart.ScaX,
                    Type = BindProperty.BindType.Texture,
                    BindTexture = Container.CheekTex_0,
                    PropertyName = "_CheekRate"
                };
                CheekMorph.BindProperties.Add(cheekProperty);

                if (Container.CheekTex_1)
                {
                    BindProperty cheekProperty1 = new BindProperty()
                    {
                        BindMaterial = bindMaterial,
                        Part = BindProperty.LocatorPart.ScaY,
                        Type = BindProperty.BindType.Texture,
                        BindTexture = Container.CheekTex_1,
                        PropertyName = "_CheekRate"
                    };
                    CheekMorph.BindProperties.Add(cheekProperty1);
                }

                if (Container.CheekTex_2)
                {
                    BindProperty cheekProperty2 = new BindProperty()
                    {
                        BindMaterial = bindMaterial,
                        Part = BindProperty.LocatorPart.ScaZ,
                        Type = BindProperty.BindType.Texture,
                        BindTexture = Container.CheekTex_2,
                        PropertyName = "_CheekRate"
                    };
                    CheekMorph.BindProperties.Add(cheekProperty2);
                }
                OtherMorphs.Add(CheekMorph);
                this.CheekMorph = CheekMorph;
            }

            if (Container.NativeLiveParts == null)
                Container.FaceMaterial = Container.Head.transform.Find("M_Face").GetComponent<SkinnedMeshRenderer>().material;
            if (Container.FaceMaterial)
            {
                FacialOtherMorph FaceShadowMorph = new FacialOtherMorph()
                {
                    name = "Shade_Ctrl",
                    locator = DrivenKeyLocator.Find("Shade_Ctrl")
                };
                FaceShadowMorph.BindProperties.Add(
                    new BindProperty()
                    {
                        BindMaterial = Container.FaceMaterial,
                        Part = BindProperty.LocatorPart.ScaX,
                        Type = BindProperty.BindType.Shader,
                        PropertyName = "_faceShadowAlpha"
                    });
                OtherMorphs.Add(FaceShadowMorph);
                ShadeMorph = FaceShadowMorph;
            }

            FacialOtherMorph FaceMangaMorph = new FacialOtherMorph()
            {
                name = "Manga_Ctrl",
                locator = DrivenKeyLocator.Find("Manga_Ctrl")
            };

            var mangaObjects = new List<GameObject>();
            mangaObjects.AddRange(Container.LeftMangaObject);
            mangaObjects.AddRange(Container.RightMangaObject);
            FaceMangaMorph.BindProperties.Add(new BindProperty()
            {
                Part = BindProperty.LocatorPart.ScaY,
                Type = BindProperty.BindType.EyeSelect,
                BindPrefabs = mangaObjects
            });
            FaceMangaMorph.BindProperties.Add(new BindProperty()
            {
                Part = BindProperty.LocatorPart.ScaX,
                Type = BindProperty.BindType.Enable,
                BindPrefabs = mangaObjects
            });
            OtherMorphs.Add(FaceMangaMorph);
            MangaMorph = FaceMangaMorph;

            if(Container.StaticTear_L && Container.StaticTear_R)
            {
                FacialOtherMorph StaticTearMorph = new FacialOtherMorph()
                {
                    name = "StaticTear_Ctrl",
                    locator = DrivenKeyLocator.Find("Cheek_Ctrl")
                };

                StaticTearMorph.BindProperties.Add(new BindProperty()
                {
                    Part = BindProperty.LocatorPart.PosX,
                    Type = BindProperty.BindType.Enable,
                    BindPrefabs = new List<GameObject>() { Container.StaticTear_L }
                });

                StaticTearMorph.BindProperties.Add(new BindProperty()
                {
                    Part = BindProperty.LocatorPart.PosY,
                    Type = BindProperty.BindType.Enable,
                    BindPrefabs = new List<GameObject>() { Container.StaticTear_R }
                });

                this.StaticTearMorph = StaticTearMorph;
                OtherMorphs.Add(StaticTearMorph);
            }

            foreach (var tear in Container.TearControllers)
            {
                var index = Container.TearControllers.IndexOf(tear);
                FacialOtherMorph FaceTearMorph = new FacialOtherMorph()
                {
                    name = $"Tear{index}_Ctrl",
                    locator = DrivenKeyLocator.Find($"Tear{index}_Ctrl")
                };
                FaceTearMorph.BindProperties.Add(new BindProperty()
                {
                    Part = BindProperty.LocatorPart.ScaX,
                    Type = BindProperty.BindType.TearWeight,
                    BindTearController = tear,
                    Value = tear.Weight,
                    DefaultValue = tear.Weight
                });
                FaceTearMorph.BindProperties.Add(new BindProperty()
                {
                    Part = BindProperty.LocatorPart.PosY,
                    Type = BindProperty.BindType.TearSide,
                    BindTearController = tear,
                    Value = tear.CurrentDir,
                    DefaultValue = tear.CurrentDir
                });
                FaceTearMorph.BindProperties.Add(new BindProperty()
                {
                    Part = BindProperty.LocatorPart.ScaY,
                    Type = BindProperty.BindType.TearSelect,
                    BindTearController = tear,
                    Value = tear.CurrenObject,
                    DefaultValue = tear.CurrenObject
                });
                FaceTearMorph.BindProperties.Add(new BindProperty()
                {
                    Part = BindProperty.LocatorPart.ScaZ,
                    Type = BindProperty.BindType.TearSpeed,
                    BindTearController = tear,
                    Value = tear.Speed,
                    DefaultValue = tear.Speed
                });
                OtherMorphs.Add(FaceTearMorph);
                TearMorphs.Add(FaceTearMorph);
            }
        }

        public void SetupAnimator()
        {
            if (!DrivenKeyLocator) return;

            SetupLocator("Ear_L_Ctrl", EarMorphs.FindAll(a => a.direction == true));
            SetupLocator("Ear_R_Ctrl", EarMorphs.FindAll(a => a.direction == false));
            SetupLocator("Eye_L_Base_Ctrl", EyeMorphs.FindAll(a => a.direction == true));
            SetupLocator("Eye_R_Base_Ctrl", EyeMorphs.FindAll(a => a.direction == false));
            SetupLocator("Eyebrow_L_Base_Ctrl", EyeBrowMorphs.FindAll(a => a.direction == true));
            SetupLocator("Eyebrow_R_Base_Ctrl", EyeBrowMorphs.FindAll(a => a.direction == false));
            SetupLocator("Mouth_Base_Ctrl", MouthMorphs.FindAll(a => a.direction == false));

            EyeballCtrl_L_Locator = DrivenKeyLocator.transform.Find("Eyeball_L_Ctrl");
            EyeballCtrl_R_Locator = DrivenKeyLocator.transform.Find("Eyeball_R_Ctrl");
            EyeballCtrl_All_Locator = DrivenKeyLocator.transform.Find("Eyeball_all_Ctrl");

            Container.UmaFaceAnimator = DrivenKeyLocator.GetComponent<Animator>();
            if (Container.NativeLiveParts != null)
            {
                // Native live timeline writes locators/rest poses explicitly. Preserve the
                // prefab's authored controller as data; never borrow Builder.FaceOverrideController
                // or let an automatic Animator reset facial state between two accepted samples.
                if (Container.UmaFaceAnimator != null) Container.UmaFaceAnimator.enabled = false;
                return;
            }
            Container.UmaFaceAnimator.avatar = AvatarBuilder.BuildGenericAvatar(DrivenKeyLocator.gameObject, "DrivenKeyLocator");
            Container.FaceOverrideController = Instantiate(UmaViewerBuilder.Instance.FaceOverrideController);
            Container.UmaFaceAnimator.runtimeAnimatorController = Container.FaceOverrideController;
        }

        public void SetupLocator(string rootName, List<FacialMorph> morphs)
        {

            var root = DrivenKeyLocator.transform.Find(rootName);
            var locators = new List<Transform>(root.GetComponentsInChildren<Transform>());
            morphs.ForEach(morph =>
            {
                var locator = locators.Find(a => a.name.EndsWith(morph.tag));
                if (locator)
                {
                    morph.locator = locator;
                }
            });
        }

        sealed class ExportPose : IDisposable
        {
            readonly FaceDrivenKeyTarget target;
            readonly KeyValuePair<Transform, Vector3>[] rotations;
            readonly (Transform node, Vector3 position, Quaternion rotation, Vector3 scale)[] poses;
            readonly bool physics;
            readonly FaceOverrideData faceOverride;
            bool disposed;

            internal ExportPose(FaceDrivenKeyTarget target)
            {
                this.target = target;
                rotations = target.RotationRecorder.ToArray();
                var bases = new[] { target.BaseLEarMorph, target.BaseREarMorph, target.BaseLEyeBrowMorph,
                    target.BaseREyeBrowMorph, target.BaseLEyeMorph, target.BaseREyeMorph, target.BaseMouthMorph };
                poses = bases.SelectMany(morph => morph.trsArray).Select(trs => trs.transform)
                    .Concat(rotations.Select(pair => pair.Key)).Where(node => node != null).Distinct()
                    .Select(node => (node, node.localPosition, node.localRotation, node.localScale)).ToArray();
                physics = target.Container.EnablePhysics;
                faceOverride = target.Container.FaceOverrideData;
                try
                {
                    target.Container.EnablePhysics = false;
                    target.Container.FaceOverrideData = null;
                    target.FacialResetAll();
                }
                catch { Dispose(); throw; }
            }
            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                target.Container.FaceOverrideData = faceOverride;
                target.Container.EnablePhysics = physics;
                target.RotationRecorder.Clear();
                foreach (var pair in rotations) target.RotationRecorder.Add(pair.Key, pair.Value);
                foreach (var pose in poses)
                    if (pose.node != null)
                    { pose.node.localPosition = pose.position; pose.node.localRotation = pose.rotation; pose.node.localScale = pose.scale; }
            }
        }

        internal IDisposable BeginExportPose()
        {
            if (Container == null) throw new InvalidOperationException("Facial export requires its initialized model.");
            return new ExportPose(this);
        }

        internal void BakeExportMorph(SkinnedMeshRenderer renderer, FacialMorph morph, Mesh destination)
        {
            if (renderer == null || destination == null)
                throw new ArgumentNullException("A renderer and destination mesh are required.");
            float weight = morph != null ? morph.weight : 0f;
            using (BeginExportPose())
            {
                try
                {
                    if (morph != null) { morph.weight = 1f; ProcessMorph(morph); }
                    ApplyRotation();
                    renderer.BakeMesh(destination);
                }
                finally { if (morph != null) morph.weight = weight; }
            }
            // Export samples only the requested facial transform morph. It must not publish
            // manga, tear, material or spring state through ChangeMorph's runtime consumers.
        }

        public void ChangeMorph()
        {
            if (NativeEyeBlink != null && !nativeBlinkPresentation)
                foreach (var morph in EyeMorphs) nativeEyeInput[morph] = morph.weight;
            FacialResetAll();
            if (Container.FaceOverrideData && Container.FaceOverrideData.Enable)
            {
                OverrideFace(Container.FaceOverrideData);
            }
            EarMorphs.ForEach(morph => ProcessMorph(morph));
            EyeBrowMorphs.ForEach(morph => ProcessMorph(morph));
            EyeMorphs.ForEach(morph => ProcessMorph(morph));
            MouthMorphs.ForEach(morph => ProcessMorph(morph));
            OtherMorphs.ForEach(morph => ProcessExtraMorph(morph));
            ApplyRotation();
            ApplySpringRestPose();
        }

        public void ChangeMorphEye()
        {
            if (NativeEyeBlink != null && !nativeBlinkPresentation)
                foreach (var morph in EyeMorphs) nativeEyeInput[morph] = morph.weight;
            FacialResetEye();
            if (Container.FaceOverrideData && Container.FaceOverrideData.Enable)
            {
                OverrideFace(Container.FaceOverrideData);
            }
            EyeMorphs.ForEach(morph => ProcessMorph(morph));
            ApplyRotationEye();
        }

        public void ChangeMorphMouth()
        {
            FacialResetMouth();
            MouthMorphs.ForEach(morph => ProcessMorph(morph));
            ApplyRotationMouth();
        }

        public void ChangeMorphEyebrow()
        {
            FacialResetEyebrow();
            EyeBrowMorphs.ForEach(morph => ProcessMorph(morph));
            ApplyRotationEyebrow();
        }

        public void ChangeMorphEar()
        {
            FacialResetEar();
            EarMorphs.ForEach(morph => ProcessMorph(morph));
            ApplyRotationEar();
            ApplySpringRestPose();
        }

        // Driven ears write cached particle rest poses. The current frame's transforms must
        // match those values BEFORE spring gathering, without rebuilding facial particle links.
        // Natural Cheval trace: previous-frame rest differed by up to48 degrees at integration.
        private void ApplySpringRestPose()
        {
            if (!Container.EnablePhysics) return;
            foreach (var entry in ParticleRecorder)
            {
                var particle = entry.Key;
                if (particle.m_Transform == null) continue;
                particle.m_Transform.localPosition = particle.m_InitLocalPosition;
                particle.m_Transform.localRotation = particle.m_InitLocalRotation;
            }
            foreach (var entry in SpringRotationRecorder)
            {
                var node = entry.Key;
                if (node.Transform == null) continue;
                node.Transform.localPosition = node.RestLocalPosition;
                node.Transform.localRotation = node.RestLocalRotation;
            }
        }

        private void SetSpringRotation(TrsArray trs, Vector3 rotation, bool additive)
        {
            var node = trs.SpringRestPoseNode;
            if (node == null) throw new InvalidOperationException("Facial spring rest-pose binding is missing.");
            if (node is Particle particle)
                ParticleRecorder[particle] = additive ? ParticleRecorder[particle] + rotation : rotation;
            else
                SpringRotationRecorder[node] = additive ? SpringRotationRecorder[node] + rotation : rotation;
        }

        private Vector3 GetSpringRotation(TrsArray trs)
        {
            var node = trs.SpringRestPoseNode;
            if (node == null) throw new InvalidOperationException("Facial spring rest-pose binding is missing.");
            return node is Particle particle ? ParticleRecorder[particle] : SpringRotationRecorder[node];
        }

        public void ChangeMorphEffect()
        {
            OtherMorphs.ForEach(morph => ProcessExtraMorph(morph));
        }

        public void ClearAllWeights()
        {
            EarMorphs.ForEach(morph => morph.weight = 0);
            EyeBrowMorphs.ForEach(morph => morph.weight = 0);
            EyeMorphs.ForEach(morph => morph.weight = 0);
            MouthMorphs.ForEach(morph => morph.weight = 0);

            OtherMorphs.ForEach(morph =>
            {
                morph.BindProperties.ForEach(property =>
                {
                    property.Value = property.DefaultValue;
                });
            });
        }

        private void ProcessMorph(FacialMorph morph)
        {
            var isOverride = Container.FaceOverrideData && Container.FaceOverrideData.Enable;
            if (isOverride && morph.OverrideType == OverrideType.Ignore) return;
            if (morph.weight == 0 && (!isOverride || morph.OverrideType == OverrideType.None))return;

            var weight = (isOverride && morph.OverrideType == OverrideType.Override ? morph.overrideWeight : morph.weight);

            foreach (TrsArray trs in morph.trsArray)
            {
                if (trs.isPhysics && Container.EnablePhysics)
                {
                    trs.SpringRestPoseNode.RestLocalPosition += trs._position * weight;
                    SetSpringRotation(trs, trs._rotation * weight, true);
                }
                else if (trs.transform)
                {
                    trs.transform.localScale += trs._scale * weight;
                    trs.transform.localPosition += trs._position * weight;
                    RotationRecorder[trs.transform] += trs._rotation * weight;
                }
            }
        }

        private void ProcessExtraMorph(FacialOtherMorph morph)
        {
            if (Container.NativeLiveParts != null)
            {
                if (ReferenceEquals(morph, StaticTearMorph))
                {
                    // Both static meshes belong to one native visibility/fade controller.
                    float alpha = morph.BindProperties.Count > 0 ? morph.BindProperties[0].Value : 0f;
                    if (isNativeLocatorRead) alpha *= -100f;
                    Container.SetNativeStaticTearVisible(alpha > .0001f, alpha);
                    return;
                }
                var tearProperty = morph.BindProperties.FirstOrDefault(property => property.BindTearController?.NativeRuntime != null);
                if (tearProperty != null)
                {
                    float Value(BindProperty.BindType type) => morph.BindProperties.First(property => property.Type == type).Value;
                    // Native Round(model ID) and IsFloatEqual(side,0) happen in the native
                    // runtime. Do not truncate them here through legacy SetObject/SetDir.
                    tearProperty.BindTearController.ApplyNativeLocator(Value(BindProperty.BindType.TearWeight),
                        Value(BindProperty.BindType.TearSelect), Value(BindProperty.BindType.TearSide), Value(BindProperty.BindType.TearSpeed));
                    return;
                }
            }
            foreach (var property in morph.BindProperties)
            {
                switch (property.Type)
                {
                    case BindProperty.BindType.Texture:
                        if (property.Value > 0.01f)
                        {
                            morph.BindGameObject.SetActive(true);
                            property.BindMaterial.mainTexture = property.BindTexture;
                            property.BindMaterial.SetFloat(property.PropertyName, property.Value);
                        }
                        else
                        {
                            if (morph.BindProperties.Find(p =>p.Value >0) == null)
                            {
                                morph.BindGameObject.SetActive(false);
                            }
                        }
                        break;
                    case BindProperty.BindType.Shader:
                        property.BindMaterial.SetFloat(property.PropertyName, property.Value);
                        break;
                    case BindProperty.BindType.Select:
                        property.BindPrefabs.ForEach(a => a.SetActive((int)property.Value == property.BindPrefabs.IndexOf(a)));
                        break;
                    case BindProperty.BindType.EyeSelect:
                        var count = property.BindPrefabs.Count / 2;
                        var val = (int)property.Value;
                        property.BindPrefabs.ForEach(a =>
                        a.SetActive(val + count < property.BindPrefabs.Count && (val == property.BindPrefabs.IndexOf(a) || val + count == property.BindPrefabs.IndexOf(a))));
                        break;
                    case BindProperty.BindType.Enable:
                        if(property.BindPrefabs.Count == 1)
                        {
                            property.BindPrefabs.ForEach(a => a.SetActive(property.Value > 0));
                        }
                        else if(property.Value <= 0)
                        {
                            property.BindPrefabs.ForEach(a => a.SetActive(false));
                        }
                        break;
                    case BindProperty.BindType.TearSide:
                        property.BindTearController.SetDir((int)property.Value);
                        break;
                    case BindProperty.BindType.TearWeight:
                        property.BindTearController.SetWegiht(property.Value);
                        break;
                    case BindProperty.BindType.TearSelect:
                        property.BindTearController.SetObject((int)property.Value);
                        break;
                    case BindProperty.BindType.TearSpeed:
                        property.BindTearController.SetSpeed(property.Value);
                        break;
                }
            }
        }

        public void FacialResetAll()
        {
            FacialReset(BaseLEarMorph.trsArray);
            FacialReset(BaseREarMorph.trsArray);
            FacialReset(BaseLEyeBrowMorph.trsArray);
            FacialReset(BaseREyeBrowMorph.trsArray);
            FacialReset(BaseLEyeMorph.trsArray);
            FacialReset(BaseREyeMorph.trsArray);
            FacialReset(BaseMouthMorph.trsArray);
            ApplyRotation();
        }

        public void FacialResetEye()
        {
            FacialReset(BaseLEyeMorph.trsArray);
            FacialReset(BaseREyeMorph.trsArray);
        }

        public void FacialResetMouth()
        {
            FacialReset(BaseMouthMorph.trsArray);
        }

        public void FacialResetEyebrow()
        {
            FacialReset(BaseLEyeBrowMorph.trsArray);
            FacialReset(BaseREyeBrowMorph.trsArray);
        }

        public void FacialResetEar()
        {
            FacialReset(BaseLEarMorph.trsArray);
            FacialReset(BaseREarMorph.trsArray);
        }

        public void FacialResetEffect()
        {
            foreach(var morphs in OtherMorphs)
            {
                foreach(var property in morphs.BindProperties)
                {
                    property.Value = property.DefaultValue;
                }
            }
        }

        public void FacialReset(List<TrsArray> trsArrays)
        {
            foreach (TrsArray trs in trsArrays)
            {
                if (trs.isPhysics && Container.EnablePhysics)
                {
                    trs.SpringRestPoseNode.RestLocalPosition = trs._position;
                    SetSpringRotation(trs, trs._rotation, false);
                }
                else if (trs.transform)
                {
                    trs.transform.localPosition = trs._position;
                    trs.transform.localScale = trs._scale;
                    RotationRecorder[trs.transform] = trs._rotation;
                }
            }
        }

        public void ApplyRotation()
        {
            foreach (var trs in RotationRecorder)
            {
                trs.Key.transform.localRotation = RotationConvert.fromMaya(trs.Value);
            }
            if (Container.EnablePhysics)
            {
                foreach (var particle in ParticleRecorder)
                {
                    particle.Key.m_InitLocalRotation = RotationConvert.fromMaya(particle.Value);
                }
                foreach (var node in SpringRotationRecorder)
                    node.Key.RestLocalRotation = RotationConvert.fromMaya(node.Value);
            }
        }

        public void ApplyRotationEye()
        {
            Action<List<TrsArray>> applyRotation = delegate (List<TrsArray> trsArray)
            {
               foreach (TrsArray trs in trsArray)
               {
                   if(trs.transform)
                   trs.transform.localRotation = RotationConvert.fromMaya(RotationRecorder[trs.transform]);
               }
            };
            applyRotation.Invoke(BaseLEyeMorph.trsArray);
            applyRotation.Invoke(BaseREyeMorph.trsArray);
        }

        public void ApplyRotationMouth()
        {
            Action<List<TrsArray>> applyRotation = delegate (List<TrsArray> trsArray)
            {
                foreach (TrsArray trs in trsArray)
                {
                    if (trs.transform)
                        trs.transform.localRotation = RotationConvert.fromMaya(RotationRecorder[trs.transform]);
                }
            };
            applyRotation.Invoke(BaseMouthMorph.trsArray);
        }

        public void ApplyRotationEyebrow()
        {
            Action<List<TrsArray>> applyRotation = delegate (List<TrsArray> trsArray)
            {
                foreach (TrsArray trs in trsArray)
                {
                    if (trs.transform)
                        trs.transform.localRotation = RotationConvert.fromMaya(RotationRecorder[trs.transform]);
                }
            };
            applyRotation.Invoke(BaseLEyeBrowMorph.trsArray);
            applyRotation.Invoke(BaseREyeBrowMorph.trsArray);
        }

        public void ApplyRotationEar()
        {
            Action<List<TrsArray>> applyRotation = delegate (List<TrsArray> trsArray)
            {
                foreach (TrsArray trs in trsArray)
                {
                    if(trs.isPhysics && Container.EnablePhysics)
                    {
                        trs.SpringRestPoseNode.RestLocalRotation = RotationConvert.fromMaya(GetSpringRotation(trs));
                    }
                    else if (trs.transform)
                    {
                        if (RotationRecorder.ContainsKey(trs.transform))
                        {
                            //Debug.Log("Key Found:" + trs.transform.name);
                            trs.transform.localRotation = RotationConvert.fromMaya(RotationRecorder[trs.transform]);
                        }
                        else
                        {
                            //Debug.Log("No Key Found:" + trs.transform.name);
                        }
                    }   
                }
            };
            applyRotation.Invoke(BaseLEarMorph.trsArray);
            applyRotation.Invoke(BaseREarMorph.trsArray);
        }

        public void ChangeMorphWeight(FacialMorph morph, float val)
        {
            Container.isAnimatorControl = false;
            morph.weight = val;
            ChangeMorph();
        }

        public void ChangeMorphWeight(BindProperty property, float val, FacialMorph morph, bool autoHideEye = true)
        {
            Container.isAnimatorControl = false;
            property.Value = val < 0 ? 0 : val;
            ChangeMorphEffect();

            if (autoHideEye && property.Type == BindProperty.BindType.Enable && morph.name.Contains("Manga"))
            {
                EyeMorphs[42].weight = (val > 0 ? 1 : 0);
                EyeMorphs[43].weight = (val > 0 ? 1 : 0);
                ChangeMorphEye();
            }
        }

        public void SetEyeRange(float lx, float ly, float rx, float ry)
        {
            LeftEyeXrange.weight = lx;
            LeftEyeYrange.weight = ly;
            RightEyeXrange.weight = rx;
            RightEyeYrange.weight = ry;
            if (Container.FaceOverrideData && Container.FaceOverrideData.Enable)
            {
                ChangeMorph();
            }
            else
            {
                ChangeMorphEye();
            }
        }

        public void ProcessLocator() => ProcessLocator(null, false);

        // Gacha samples a DrivenKeyAnimation, not every locator left in the Animator rig.
        // October UpdateWeight0x49C7D80 indexes animationFaceType by FaceGroupType - 2:
        // EyeR, EyeL, EyebrowR, EyebrowL, Mouth. It uses faceType.Length, NOT count.
        // PostJob0x49C48E7 and ClearWeight0x49CEDC0 discard unlisted/non-base weights;
        // WeightCalcJob.CalcTRSFromFace0x49CDE00 applies only strictly positive weights.
        // Keep the parameterless/manual/live path's existing behavior unchanged.
        public void ProcessLocator(DrivenKeyAnimation animation) => ProcessLocator(animation, true);

        private static float AnimationLocatorWeight(FacialMorph morph, DrivenKeyAnimation animation, int group)
        {
            var groups = animation != null ? animation.animationFaceType : null;
            var active = groups != null && group < groups.Length ? groups[group]?.faceType : null;
            if (morph.locator == null || active == null || Array.IndexOf(active, morph.index) < 0) return 0f;
            float weight = morph.locator.localPosition.x * -100f;
            return weight > 0f ? weight : 0f; // No abs, normalization or upper clamp in the native path.
        }

        private void ProcessLocator(DrivenKeyAnimation animation, bool useAnimationMetadata)
        {
            EyeBrowMorphs.ForEach(morph =>
            {
                if (useAnimationMetadata)
                    morph.weight = AnimationLocatorWeight(morph, animation, morph.direction ? 3 : 2);
                else if (morph.locator)
                    morph.weight = morph.locator.transform.localPosition.x * -100;
            });

            // Ear animation uses its own animationEarType/three-segment path natively.
            // Do not filter it with facial metadata or change the viewer's ear sampling here.
            EarMorphs.ForEach(morph =>
            {
                if (morph.locator)
                    morph.weight = morph.locator.transform.localPosition.x * -100;
            });

            MouthMorphs.ForEach(morph =>
            {
                if (useAnimationMetadata)
                    morph.weight = AnimationLocatorWeight(morph, animation, 4);
                else if (morph.locator)
                {
                    morph.weight = morph.locator.transform.localPosition.x * -100;
                    if (morph.weight < 0)
                        morph.weight = -morph.weight;
                }
            });

            EyeMorphs.ForEach(morph =>
            {
                if (!(morph == LeftEyeXrange || morph == LeftEyeYrange || morph == RightEyeXrange || morph == RightEyeYrange))
                {
                    if (useAnimationMetadata)
                        morph.weight = AnimationLocatorWeight(morph, animation, morph.direction ? 1 : 0);
                    else if (morph.locator)
                        morph.weight = morph.locator.transform.localPosition.x * -100;
                }
            });

            OtherMorphs.ForEach(morph =>
            {
                morph.BindProperties.ForEach(property =>
                {
                    property.Value = morph.GetLocatorValue(property.Part);
                });
            });

            LeftEyeXrange.weight = -(EyeballCtrl_L_Locator.transform.localPosition.x * -100 + EyeballCtrl_All_Locator.transform.localPosition.x * -100);
            RightEyeXrange.weight = -(EyeballCtrl_R_Locator.transform.localPosition.x * -100 + EyeballCtrl_All_Locator.transform.localPosition.x * -100);

            LeftEyeYrange.weight = -(EyeballCtrl_L_Locator.transform.localPosition.y * -100 + EyeballCtrl_All_Locator.transform.localPosition.y * -100);
            RightEyeYrange.weight = (EyeballCtrl_R_Locator.transform.localPosition.y * -100 + EyeballCtrl_All_Locator.transform.localPosition.y * -100);

            isNativeLocatorRead = Container.NativeLiveParts != null;
            try { ChangeMorph(); }
            finally { isNativeLocatorRead = false; }
        }

        public void ResetLocator()
        {
            Container.UmaFaceAnimator.Rebind();
            ProcessLocator();
            ChangeMorph();
        }

        public void ResetLocator(DrivenKeyAnimation animation)
        {
            Container.UmaFaceAnimator.Rebind();
            ProcessLocator(animation);
        }

        public void OverrideFace(FaceOverrideData overrideData)
        {

            Action<List<FacialMorph>, FaceOverrideReplaceDataSet[]> action = delegate (List<FacialMorph> morphs, FaceOverrideReplaceDataSet[] datalist)
            {
                Dictionary<LiveTimelineDefine.FacialEyeId, FacialMorph> morphDic = new Dictionary<LiveTimelineDefine.FacialEyeId, FacialMorph>();
                morphs.ForEach(m => {
                    m.OverrideType = OverrideType.Ignore;
                    m.overrideWeight = 0; 
                    morphDic.Add((LiveTimelineDefine.FacialEyeId)m.index, m); 
                });

                foreach (var data in datalist)
                {
                    bool changed = false;
                    foreach (var arr in data.DataArray)
                    {
                        foreach (var src in arr.SrcArray)
                        {
                            if (src == LiveTimelineDefine.FacialEyeId.Base) continue;
                            if (morphDic[src].weight > 0 )
                            {
                                foreach (var dst in arr.DstArray)
                                {
                                    var dm = morphDic[dst.Index];
                                    var weight = (dst.Weight == 1 ? 1 : Mathf.Lerp(0, dst.Weight, morphDic[src].weight));
                                    dm.overrideWeight += weight;
                                    dm.OverrideType =  OverrideType.Override;
                                }
                                morphDic[src].OverrideType = OverrideType.Override;
                                changed = true;
                                break;
                            }
                        }
                    }

                    if (!changed && data.IsOnlyBaseReplace) 
                    {
                        var replacemorph = morphDic[data.BaseReplaceFaceType];
                        replacemorph.overrideWeight += 1;
                        replacemorph.OverrideType = OverrideType.Override;
                    }
                }
                morphs.ForEach(m=> { m.overrideWeight = Mathf.Clamp01(m.overrideWeight); });
            };

            if (overrideData.IsBothEyesSetting)
            {
                action.Invoke(leftEyeMorph, overrideData.FaceOverrideArray);
                action.Invoke(rightEyeMorph, overrideData.FaceOverrideArray);
            }
        }

        public void AlterUpdateAutoLip(LiveTimelineKeyLipSyncData _prevLipKeyData, LiveTimelineKeyLipSyncData keyData_, float liveTime_, float _switch)
        {
            //|| lockMouth
            
            
            if (_switch == 0 || lockMouth)
            {
                return;
            }
            
            

            float weightRatio = CalcMorphWeight(liveTime_, keyData_.speed, keyData_.time, keyData_.interpolateType, keyData_, null);

            MouthMorphs.ForEach(morph => morph.weight = 0);

            if (_prevLipKeyData != null)
            {
                if(weightRatio != 1)
                {
                    foreach (var part in _prevLipKeyData.facialPartsDataArray)
                    {
                        if (part.FacialPartsId == 0 ) { continue; }
                        MouthMorphs[part.FacialPartsId - 1].weight = ((float)part.WeightPer / 100 * (1 - weightRatio)) * ((float)_prevLipKeyData.weight / 100);
                    }
                }
                else
                {
                    foreach (var part in _prevLipKeyData.facialPartsDataArray)
                    {
                        if (part.FacialPartsId == 0) { continue; }
                        MouthMorphs[part.FacialPartsId - 1].weight = 0;
                    }
                }
            } 

            foreach (var part in keyData_.facialPartsDataArray)
            {
                if (part.FacialPartsId == 0) { continue; }
                MouthMorphs[part.FacialPartsId - 1].weight += ((float)part.WeightPer / 100 * weightRatio) * ((float)keyData_.weight / 100);
            }

            ChangeMorphMouth();
        }

        public bool lockMouth = false;

        // Viewer ownership policy, not authored timeline bits. Default preserves all
        // existing live/manual/gacha callers; system-text passes only families it started.
        [Flags]
        public enum FacialUpdateMask { None = 0, Face = 1, Ear = 2, EyeTrace = 4, Cheek = 8 }

        public void AlterUpdateFacialNew(ref FacialDataUpdateInfo updateInfo_, float liveTime_,
            FacialUpdateMask owned = FacialUpdateMask.None)
        {
            bool ownsFace = (owned & FacialUpdateMask.Face) != 0;
            bool ownsEyeTrace = (owned & FacialUpdateMask.EyeTrace) != 0;
            bool ownsCheek = (owned & FacialUpdateMask.Cheek) != 0;
            if (updateInfo_.mouthCur != null)
            {
                // Keep the ordinary lip admission decision even when another owner writes
                // face weights. Suppressing mouth sampling must not leave a stale lock.
                lockMouth = (int)updateInfo_.mouthCur.attribute == 131072 || (int)updateInfo_.mouthCur.attribute == 0;
            }
            if (!ownsFace && updateInfo_.mouthCur != null)
            {
                float weightRatio = CalcMorphWeight(liveTime_, updateInfo_.mouthCur.speed, updateInfo_.mouthCur.time, updateInfo_.mouthCur.interpolateType, updateInfo_.mouthCur, updateInfo_.mouthNext);

                MouthMorphs.ForEach(morph => morph.weight = 0);

                if (updateInfo_.mouthPrev != null)
                {
                    if (weightRatio != 1)
                    {
                        foreach (var part in updateInfo_.mouthPrev.facialPartsDataArray)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            MouthMorphs[part.FacialPartsId - 1].weight = ((float)part.WeightPer / 100 * (1 - weightRatio));
                        }
                    }
                    else
                    {
                        foreach (var part in updateInfo_.mouthPrev.facialPartsDataArray)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            MouthMorphs[part.FacialPartsId - 1].weight = 0;
                        }
                    }
                }

                foreach (var part in updateInfo_.mouthCur.facialPartsDataArray)
                {
                    if (part.FacialPartsId == 0) { continue; }
                    MouthMorphs[part.FacialPartsId - 1].weight += ((float)part.WeightPer / 100 * weightRatio);
                }

                ChangeMorphMouth();

            }

            var HasManga = false;
            if (updateInfo_.effect != null)
            {
                var info = updateInfo_.effect;
                if (!ownsCheek && CheekMorph != null)
                {
                    var cheektype = info.cheekType;
                    for (int i = 0; i < CheekMorph.BindProperties.Count; i++)
                    {
                        CheekMorph.BindProperties[i].Value = (cheektype - 1 == i ? 1 : 0);
                    }
                }

                if (MangaMorph != null)
                {
                    var mangatype = info.mangameIndex;
                    if (mangatype == 0)
                    {
                        HasManga = false;
                        MangaMorph.BindProperties[1].Value = mangatype;
                    }
                    else
                    {
                        HasManga = true;
                        MangaMorph.BindProperties[0].Value = mangatype - 1;
                        MangaMorph.BindProperties[1].Value = 1;
                    }
                }

                if (StaticTearMorph != null)
                {
                    var tearfulEnable = ((int)info.attribute & LiveTimelineKeyFacialEffectData.kAttrTearful) > 0;
                    var tearfultype = tearfulEnable ? info.tearyType : 0;
                    StaticTearMorph.BindProperties.ForEach(p => p.Value = tearfultype);
                }

                if (ShadeMorph != null)
                {
                    var shaderEnable = ((int)info.attribute & LiveTimelineKeyFacialEffectData.kAttrFaceShadowVisible) > 0;
                    if (shaderEnable)
                    {
                        ShadeMorph.BindProperties[0].Value = Mathf.MoveTowards(ShadeMorph.BindProperties[0].Value, 1, Time.deltaTime * 2);
                    }
                    else
                    {
                        ShadeMorph.BindProperties[0].Value = 0;
                    }
                }
                // Cheek is the only effect subfamily owned by system-text. Manga,
                // static/dynamic tears and shade retain their actual key/publication path.
                if (ownsCheek)
                {
                    foreach (var morph in OtherMorphs)
                        if (!ReferenceEquals(morph, CheekMorph)) ProcessExtraMorph(morph);
                }
                else ChangeMorphEffect();
            }

            if (!ownsFace && updateInfo_.eyeCur != null)
            {
                // Ordinary eyes clear the WHOLE eye list, including XRange/YRange.
                // Preserve the separate system-text eye-trace input through this family.
                Vector4 eyeRanges = ownsEyeTrace ? new Vector4(LeftEyeXrange?.weight ?? 0f, LeftEyeYrange?.weight ?? 0f,
                    RightEyeXrange?.weight ?? 0f, RightEyeYrange?.weight ?? 0f) : default;
                float weightRatio = CalcMorphWeight(liveTime_, updateInfo_.eyeCur.speed, updateInfo_.eyeCur.time, updateInfo_.eyeCur.interpolateType, updateInfo_.eyeCur, updateInfo_.eyeNext);

                EyeMorphs.ForEach(morph => morph.weight = 0);

                if (updateInfo_.eyePrev != null)
                {
                    if (weightRatio != 1)
                    {
                        foreach (var part in updateInfo_.eyePrev.facialPartsDataArrayL)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            leftEyeMorph[part.FacialPartsId - 1].weight = ((float)part.WeightPer / 100 * (1 - weightRatio)) * ((float)updateInfo_.eyePrev.weight / 100);
                        }
                        foreach (var part in updateInfo_.eyePrev.facialPartsDataArrayR)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            rightEyeMorph[part.FacialPartsId - 1].weight = ((float)part.WeightPer / 100 * (1 - weightRatio)) * ((float)updateInfo_.eyePrev.weight / 100);
                        }
                    }
                    else
                    {
                        foreach (var part in updateInfo_.eyePrev.facialPartsDataArrayL)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            leftEyeMorph[part.FacialPartsId - 1].weight = 0;
                        }
                        foreach (var part in updateInfo_.eyePrev.facialPartsDataArrayR)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            rightEyeMorph[part.FacialPartsId - 1].weight = 0;
                        }
                    }
                }

                foreach (var part in updateInfo_.eyeCur.facialPartsDataArrayL)
                {
                    if (part.FacialPartsId == 0) { continue; }
                    leftEyeMorph[part.FacialPartsId - 1].weight += ((float)part.WeightPer / 100 * weightRatio) * ((float)updateInfo_.eyeCur.weight / 100);
                }
                foreach (var part in updateInfo_.eyeCur.facialPartsDataArrayR)
                {
                    if (part.FacialPartsId == 0) { continue; }
                    rightEyeMorph[part.FacialPartsId - 1].weight += ((float)part.WeightPer / 100 * weightRatio) * ((float)updateInfo_.eyeCur.weight / 100);
                }

                EyeMorphs[42].weight = (HasManga ? 1 : 0); //Hide eye when has Manga eye
                EyeMorphs[43].weight = (HasManga ? 1 : 0);
                if (ownsEyeTrace)
                {
                    if (LeftEyeXrange != null) LeftEyeXrange.weight = eyeRanges.x;
                    if (LeftEyeYrange != null) LeftEyeYrange.weight = eyeRanges.y;
                    if (RightEyeXrange != null) RightEyeXrange.weight = eyeRanges.z;
                    if (RightEyeYrange != null) RightEyeYrange.weight = eyeRanges.w;
                }
                ChangeMorphEye();
            }
            else if (ownsFace && updateInfo_.effect != null)
            {
                // Manga is an effect overlay, not part of the suppressed ordinary face
                // sample. Resolve the authored eye-hide morph by enum, not list offsets.
                foreach (var morph in EyeMorphs)
                    if (morph.index == (int)FacialEyeId.EyeHideA) morph.weight = HasManga ? 1f : 0f;
                ChangeMorphEye();
            }

            if (!ownsFace && updateInfo_.eyebrowCur != null)
            {

                float weightRatio = CalcMorphWeight(liveTime_, updateInfo_.eyebrowCur.speed, updateInfo_.eyebrowCur.time, updateInfo_.eyebrowCur.interpolateType, updateInfo_.eyebrowCur, updateInfo_.eyebrowNext);

                EyeBrowMorphs.ForEach(morph => morph.weight = 0);

                if (updateInfo_.eyebrowPrev != null)
                {
                    if (weightRatio != 1)
                    {
                        foreach (var part in updateInfo_.eyebrowPrev.facialPartsDataArrayL)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            leftEyebrowMorph[part.FacialPartsId - 1].weight = ((float)part.WeightPer / 100 * (1 - weightRatio)) * ((float)updateInfo_.eyebrowPrev.weight / 100);
                        }
                        foreach (var part in updateInfo_.eyebrowPrev.facialPartsDataArrayR)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            rightEyebrowMorph[part.FacialPartsId - 1].weight = ((float)part.WeightPer / 100 * (1 - weightRatio)) * ((float)updateInfo_.eyebrowPrev.weight / 100);
                        }
                    }
                    else
                    {
                        foreach (var part in updateInfo_.eyebrowPrev.facialPartsDataArrayL)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            leftEyebrowMorph[part.FacialPartsId - 1].weight = 0;
                        }
                        foreach (var part in updateInfo_.eyebrowPrev.facialPartsDataArrayR)
                        {
                            if (part.FacialPartsId == 0) { continue; }
                            rightEyebrowMorph[part.FacialPartsId - 1].weight = 0;
                        }
                    }
                }

                foreach (var part in updateInfo_.eyebrowCur.facialPartsDataArrayL)
                {
                    if (part.FacialPartsId == 0) { continue; }
                    leftEyebrowMorph[part.FacialPartsId - 1].weight += ((float)part.WeightPer / 100 * weightRatio) * ((float)updateInfo_.eyebrowCur.weight / 100);
                }
                foreach (var part in updateInfo_.eyebrowCur.facialPartsDataArrayR)
                {
                    if (part.FacialPartsId == 0) { continue; }
                    rightEyebrowMorph[part.FacialPartsId - 1].weight += ((float)part.WeightPer / 100 * weightRatio) * ((float)updateInfo_.eyebrowCur.weight / 100);
                }

                ChangeMorphEyebrow();

            }

            if ((owned & FacialUpdateMask.Ear) == 0 && updateInfo_.earCur != null)
            {

                float weightRatio = CalcMorphWeight(liveTime_, updateInfo_.earCur.speed, updateInfo_.earCur.time, updateInfo_.earCur.interpolateType, updateInfo_.earCur, updateInfo_.earNext);

                EarMorphs.ForEach(morph => morph.weight = 0);

                if (updateInfo_.earPrev != null)
                {
                    if (weightRatio != 1)
                    {
                        var partL = updateInfo_.earPrev.facialEarIdL;

                        if (partL != 0)
                        {
                            leftEarMorph[partL - 1].weight = (((1 - weightRatio)) * ((float)updateInfo_.earPrev.weight / 100));
                        }

                        var partR = updateInfo_.earPrev.facialEarIdR;

                        if (partR != 0)
                        {
                            rightEarMorph[partR - 1].weight = (((1 - weightRatio)) * ((float)updateInfo_.earPrev.weight / 100));
                        }
                    }
                    else
                    {
                        var partL = updateInfo_.earPrev.facialEarIdL;

                        if (partL != 0)
                        {
                            leftEarMorph[partL - 1].weight = 0;
                        }

                        var partR = updateInfo_.earPrev.facialEarIdR;

                        if (partR != 0)
                        {
                            rightEarMorph[partR - 1].weight = 0;
                        }
                    }
                }

                var curPartL = updateInfo_.earCur.facialEarIdL;

                if (curPartL != 0)
                {
                    leftEarMorph[curPartL - 1].weight += weightRatio * ((float)updateInfo_.earCur.weight / 100);
                }

                var curPartR = updateInfo_.earCur.facialEarIdR;

                if (curPartR != 0)
                {
                    rightEarMorph[curPartR - 1].weight += weightRatio * ((float)updateInfo_.earCur.weight / 100);
                }

                ChangeMorphEar();

            }

            if (!ownsEyeTrace && updateInfo_.eyeTrackCur != null)
            {
                float weightRatio = CalcMorphWeight(liveTime_, updateInfo_.eyeTrackCur.speed, updateInfo_.eyeTrackCur.time, updateInfo_.eyeTrackCur.interpolateType, updateInfo_.eyeTrackCur, updateInfo_.eyeTrackNext);

                Vector2 finalRotation = new Vector2();

                if (updateInfo_.eyeTrackPrev != null)
                {
                    finalRotation = Vector2.Lerp(GetTimelineEyeTrackRotation(updateInfo_.eyeTrackPrev), GetTimelineEyeTrackRotation(updateInfo_.eyeTrackCur), weightRatio);
                }
                else
                {
                    finalRotation = GetTimelineEyeTrackRotation(updateInfo_.eyeTrackCur);
                }

                SetEyeTrack(finalRotation);
            }
        }

        public Vector2 GetTimelineEyeTrackRotation(LiveTimelineKeyFacialEyeTrackData key)
        {
            if(CalcTargetPosition(key, out Vector3 target))
            {
                return GetEyeTrackRotation(target) + new Vector2((float)key.horizontalRatePer / 100, (float)key.verticalRatePer / 100);
            }
            else
            {
                return new Vector2(0, 0) + new Vector2((float)key.horizontalRatePer / 100, (float)key.verticalRatePer / 100);
            }
        }

        public bool CalcTargetPosition(LiveTimelineKeyFacialEyeTrackData key, out Vector3 target)
        {

            switch (key.targetType)
            {
                case FacialEyeTrackTargetType.Arena:
                    target = Container.HeadBone.transform.position + new Vector3(0, 1, 10);
                    return true;
                case FacialEyeTrackTargetType.CharaForward:
                    target = Container.HeadBone.transform.position + Container.HeadBone.transform.forward;
                    return true;
                case FacialEyeTrackTargetType.DirectPosition:
                    target = key.DirectPosition;
                    return true;
                case FacialEyeTrackTargetType.Camera:
                    target = Live.Director.instance.MainCameraTransform.position;
                    return true;
                case FacialEyeTrackTargetType.MultiCamera1:
                    target = Live.Director.instance._liveTimelineControl.GetMultiCameraWorldPosition(0);
                    return true;
                case FacialEyeTrackTargetType.MultiCamera2:
                    target = Live.Director.instance._liveTimelineControl.GetMultiCameraWorldPosition(1);
                    return true;
                case FacialEyeTrackTargetType.MultiCamera3:
                    target = Live.Director.instance._liveTimelineControl.GetMultiCameraWorldPosition(2);
                    return true;
                case FacialEyeTrackTargetType.MultiCamera4:
                    target = Live.Director.instance._liveTimelineControl.GetMultiCameraWorldPosition(3);
                    return true;
            }
            target = Vector3.zero;
            return false;
        }

        public Vector2 GetEyeTrackRotation(Vector3 target)
        {
            var targetPosotion = target - Container.HeadBone.transform.up * Container.EyeHeight;
            var deltaPos = Container.HeadBone.transform.InverseTransformPoint(targetPosotion);
            var deltaRotation = Quaternion.LookRotation(deltaPos.normalized, Container.HeadBone.transform.up).eulerAngles;
            if (deltaRotation.x > 180) deltaRotation.x -= 360;
            if (deltaRotation.y > 180) deltaRotation.y -= 360;

            var finalRotation = new Vector2(Mathf.Clamp(deltaRotation.y / 35, -1, 1), Mathf.Clamp(-deltaRotation.x / 25, -1, 1));//Limited to the angle of view 

            return finalRotation;
            
        }

        public void SetEyeTrack(Vector2 rotation)
        {
            SetEyeRange(rotation.x, rotation.y, rotation.x, -rotation.y);
        }

        public static float CalcMorphWeight(float time, int speed, int interFrame, InterpolateType interType, LiveTimelineKey curKey, LiveTimelineKey nextKey)
        {

            float keyTime = (float)curKey.FrameSecond;

            switch (speed)
            {
                case 1:
                    interFrame = 3;
                    break;
                case 10:
                    interFrame = 2;
                    break;
                case 20:
                    interFrame = 6;
                    break;
                case 21:
                    interFrame = 9;
                    break;
                default:
                    break;
            }

            float duringTime;
            if (nextKey != null)
            {
                duringTime = nextKey.frame - curKey.frame;
            }
            else
            {
                duringTime = interFrame;
            }

            float easeTime;

            if (duringTime < interFrame)
            {
                easeTime = (float)duringTime / 60;
            }
            else
            {
                easeTime = (float)interFrame / 60;
            }


            float passTime = time - keyTime;

            float weightRatio = 0;

            if (passTime >= easeTime)
            {
                weightRatio = 1;
            }
            else
            {
                float ratio = passTime / easeTime;
                switch (interType)
                {
                    case InterpolateType.Linear:
                        weightRatio = ratio;
                        break;
                    case InterpolateType.EaseIn:
                        weightRatio = Easing.EaseIn(ratio);
                        break;
                    case InterpolateType.EaseOut:
                        weightRatio = Easing.EaseOut(ratio);
                        break;
                    case InterpolateType.EaseInOut:
                        weightRatio = Easing.EaseInOut(ratio);
                        break;
                    default:
                        weightRatio = ratio;
                        break;
                }
            }

            return weightRatio;
        }
    }
}
