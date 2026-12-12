using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live.Cutt
{
    // A stable actor locator, not a particular dress's hierarchy. CharacterObject0x4D75D70
    // changes the active model; reads follow it and the native setters visit every reserved model.
    public sealed class LiveTimelineCharaLocator : ILiveTimelineCharactorLocator, IDisposable
    {
        // Compatibility setters are retained for the existing isolated height/pose fixtures.
        private UmaContainerCharacter _legacyContainer;
        private Dictionary<string, Transform> _legacyBones;
        private LiveActiveOutfitOwner _owner;
        private LiveCharaPoseBinding[] _models;
        private bool _disposed;
        private bool _visible = true; // CharacterObject::.ctor0x4D787C1
        private int _heightLevel;
        private float _heightRatioBase = 1f, _heightRatio = 1f; // ctor0x4D78807/11
        private Vector3 _initialPosition, _formationOffset;
        private LiveCharaPosition _standingPosition;
        private Transform _parentDefault, _parent;

        public UmaContainerCharacter UmaContainer
        {
            get => _disposed ? null : _owner != null ? _owner.CurrentContainer : _legacyContainer;
            set
            {
                if (_owner != null) throw new InvalidOperationException("The outfit owner controls the current character.");
                _legacyContainer = value;
            }
        }
        public Dictionary<string, Transform> Bones
        {
            get => CurrentPose != null ? CurrentPose.Bones : _legacyBones;
            set
            {
                if (_owner != null) throw new InvalidOperationException("The outfit owner controls the current skeleton.");
                _legacyBones = value;
            }
        }
        public Transform ActorRoot { get; private set; }
        public LiveActiveOutfitOwner ModelOwner => _owner;
        public LiveModelPlan CurrentContext => _owner != null ? _owner.CurrentContext : UmaContainer?.NativeLiveParts?.Plan;
        public LiveCharaPoseBinding CurrentPose
        {
            get
            {
                if (_disposed || _models == null || _models.Length == 0) return null;
                int index = _owner != null ? _owner.ActiveModelIndex : 0;
                return index >= 0 && index < _models.Length && _models[index] != null ? _models[index] : null;
            }
        }
        public IReadOnlyList<LiveCharaPoseBinding> ReservedModels => _models ?? Array.Empty<LiveCharaPoseBinding>();

        public LiveTimelineCharaLocator(UmaContainerCharacter umaContainer)
        {
            if (umaContainer == null) throw new ArgumentNullException(nameof(umaContainer));
            _legacyContainer = umaContainer;
            ActorRoot = umaContainer.transform;
            _models = new[] { LiveCharaPoseBinding.Bind(umaContainer) };
            _legacyBones = _models[0].Bones;
            _heightLevel = ReadHeightLevel(umaContainer);
        }

        public LiveTimelineCharaLocator(Transform actorRoot, LiveActiveOutfitOwner owner)
        {
            ActorRoot = actorRoot != null ? actorRoot : throw new ArgumentNullException(nameof(actorRoot));
            _owner = owner != null ? owner : throw new ArgumentNullException(nameof(owner));
            if (owner.CurrentModel == null) throw new InvalidOperationException("Initialize the native outfit owner before its locator.");
            _models = owner.Models.Select(model => LiveCharaPoseBinding.Bind(model.Container)).ToArray();
            _heightLevel = owner.Plan.Context.HeightId;
            _visible = owner.Visible;
            foreach (var model in _models) model.Container.LiveLocator = this;
        }

        public bool liveCharaVisible
        {
            get => _owner != null ? _owner.Visible : UmaContainer != null ? UmaContainer.LiveVisible : _visible;
            set
            {
                RequireAlive(); _visible = value;
                if (_owner != null) _owner.SetVisible(value);
                foreach (var model in Models())
                {
                    model.Container.LiveVisible = value;
                    // Active outfit visibility belongs to LiveActiveOutfitOwner, not renderer.enabled.
                    if (_owner == null) model.SetVisible(value);
                }
            }
        }
        public LiveCharaPosition liveCharaStandingPosition { get => _standingPosition; set => _standingPosition = value; }
        public Vector3 liveCharaInitialPosition { get => _initialPosition; set => _initialPosition = value; }
        public Vector3 liveCharaPosition => PositionOf(CurrentPose != null ? CurrentPose.Position : Bone("Position"));
        public Quaternion liveCharaPositionLocalRotation
        {
            get
            {
                var node = CurrentPose != null ? CurrentPose.Position : Bone("Position");
                return node != null ? node.localRotation : Quaternion.identity; // native0x4D79AC0 missing-node default
            }
            set { RequireAlive(); foreach (var model in Models()) if (model.Position != null) model.Position.localRotation = value; }
        }
        public Vector3 liveCharaHeadPosition
        {
            get
            {
                var node = CurrentPose != null ? CurrentPose.Head : UmaContainer?.HeadBone?.transform;
                // October0x4D791C0: local head UP, not world Y, and ratio BASE, not BodyScale.
                return node != null ? node.position + node.up * (NativeHeadOffset * _heightRatioBase) : Vector3.zero;
            }
        }
        public const float NativeHeadOffset = 0.1f; // CharacterObject.kLiveCharaHeadPositionOffsetHeight /0x6150D54
        public Vector3 liveCharaWaistPosition => PositionOf(CurrentPose != null ? CurrentPose.Waist : Bone("Waist"));
        public Vector3 liveCharaLeftHandWristPosition => PositionOf(CurrentPose != null ? CurrentPose.LeftWrist : Bone("Wrist_L"));
        public Vector3 liveCharaLeftHandAttachPosition => PositionOf(CurrentPose != null ? CurrentPose.LeftHandAttach : Bone("Hand_Attach_L"));
        public Vector3 liveCharaRightHandAttachPosition => PositionOf(CurrentPose != null ? CurrentPose.RightHandAttach : Bone("Hand_Attach_R"));
        public Vector3 liveCharaRightHandWristPosition => PositionOf(CurrentPose != null ? CurrentPose.RightWrist : Bone("Wrist_R"));
        public Vector3 liveCharaChestPosition => PositionOf(CurrentPose != null ? CurrentPose.Chest : Bone("Chest"));
        public Vector3 liveCharaFootPosition => liveCharaPosition; //0x4D79170
        public Vector3 liveCharaConstHeightHeadPosition => HeightPosition(_initialPosition, CurrentPose?.InitialHeadHeight, true);
        public Vector3 liveCharaConstHeightWaistPosition => HeightPosition(_initialPosition, CurrentPose?.InitialWaistHeight, false);
        public Vector3 liveCharaConstHeightChestPosition => HeightPosition(_initialPosition, CurrentPose?.InitialChestHeight, false);
        //0x4D794E0/0x4D79600/0x4D793E0 start from ZERO, not the formation's X/Z.
        public Vector3 liveCharaInitialHeightHeadPosition => HeightPosition(Vector3.zero, CurrentPose?.InitialHeadHeight, true);
        public Vector3 liveCharaInitialHeightWaistPosition => HeightPosition(Vector3.zero, CurrentPose?.InitialWaistHeight, false);
        public Vector3 liveCharaInitialHeightChestPosition => HeightPosition(Vector3.zero, CurrentPose?.InitialChestHeight, false);
        public Vector3 liveCharaScale
        {
            get
            {
                var chest = CurrentPose != null ? CurrentPose.Chest : Bone("Chest");
                return chest != null ? chest.lossyScale : Vector3.one; //0x4D7A1B0 native missing-chest return
            }
        }
        // Native0x4F8930/0x4F8990 are assignments only. Null is meaningful; do not invent a parent.
        public Transform liveParentDefaultTransform { get => _parentDefault; set => _parentDefault = value; }
        public Transform liveParentTransform { get => _parent; set => _parent = value; }
        public Transform liveRootTransform => CurrentPose != null ? CurrentPose.ModelRoot : UmaContainer?.transform;
        public int liveCharaHeightLevel { get => _heightLevel; set => _heightLevel = value; }
        public float liveCharaHeightValue
        {
            get
            {
                var context = CurrentContext;
                if (context != null) return context.Actor.HeightWithoutHeel;
                var container = UmaContainer;
                var data = container != null ? container.CharaData : null;
                string column = container != null && container.IsMob ? "chara_height" : "scale";
                if (data != null && data.Table.Columns.Contains(column) && !data.IsNull(column))
                {
                    float height = Convert.ToSingle(data[column]);
                    if (height > 0f) return height;
                }
                return 160f; // CharacterData0x4D72EA7: master-data fallback, never animated scale.
            }
        }
        public float liveCharaHeightRatioBase { get => _heightRatioBase; set => _heightRatioBase = value; }
        public float liveCharaHeightRatio { get => _heightRatio; set => _heightRatio = value; }
        public Vector3 liveCharaFormationHeightRateOffset { get => _formationOffset; set => _formationOffset = value; }
        public bool IsPositionNodePositionAddParent
        {
            get => CurrentPose != null && CurrentPose.IsPositionNodePositionAddParent;
            set { RequireAlive(); foreach (var model in Models()) model.IsPositionNodePositionAddParent = value; }
        }
        public bool IsCastShadow
        {
            get => CurrentPose != null && CurrentPose.IsCastShadow;
            set { RequireAlive(); foreach (var model in Models()) model.SetCastShadow(value); }
        }
        public float CySpringRate
        {
            get => CurrentPose != null ? CurrentPose.SpringRate : 1f;
            set { RequireAlive(); foreach (var model in Models()) model.SetSpringRate(value); }
        }
        public int LayerIndex { set { RequireAlive(); foreach (var model in Models()) model.SetLayer(value); } }
        public Color EmissiveColor { set { RequireAlive(); foreach (var model in Models()) model.SetEmissiveColor(value); } }

        public bool TryGetBone(string name, out Transform transform)
        {
            transform = Bone(name);
            return transform != null;
        }
        // GetPositionWithCharacters0x4DEC490 interface ordinals6 and36.
        public Vector3 GetNativePosition(int parts)
        {
            if (parts == 15) return liveCharaPosition;
            if (parts == 16) return liveCharaPosition - _formationOffset;
            throw new ArgumentOutOfRangeException(nameof(parts));
        }
        public void PrepareFrame(int tick) { RequireAlive(); foreach (var model in Models()) model.PrepareFrame(tick); }
        public void ApplyAfterAnimation(int tick) { RequireAlive(); foreach (var model in Models()) model.ApplyAfterAnimation(tick); }

        Vector3 HeightPosition(Vector3 position, float? height, bool head)
        {
            if (height.HasValue) position.y = height.Value + (head ? NativeHeadOffset * _heightRatioBase : 0f);
            return position;
        }
        static Vector3 PositionOf(Transform value) => value != null ? value.position : Vector3.zero;
        Transform Bone(string name)
        {
            var bones = Bones;
            return bones != null && name != null && bones.TryGetValue(name, out var value) ? value : null;
        }
        static readonly LiveCharaPoseBinding[] EmptyModels = Array.Empty<LiveCharaPoseBinding>();
        LiveCharaPoseBinding[] Models() => _models ?? EmptyModels;
        static int ReadHeightLevel(UmaContainerCharacter container)
        {
            if (container.NativeLiveParts != null) return container.NativeLiveParts.Plan.Actor.HeightId;
            if (container.IsMob) return 1; // MasterCharaAndMobAccessor.InitMob0x5179760
            var data = container.CharaData;
            return data != null && data.Table.Columns.Contains("height") && !data.IsNull("height") ? Convert.ToInt32(data["height"]) : 0;
        }
        void RequireAlive() { if (_disposed) throw new ObjectDisposedException(nameof(LiveTimelineCharaLocator)); }
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            foreach (var model in Models())
                if (model != null && model.Container != null && ReferenceEquals(model.Container.LiveLocator, this)) model.Container.LiveLocator = null;
            _models = null; _owner = null; _legacyContainer = null; _legacyBones = null; ActorRoot = null;
        }
    }
}
