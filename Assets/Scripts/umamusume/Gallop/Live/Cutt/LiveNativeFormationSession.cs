using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    /// <summary>
    /// Native formation dispatch over stable actor locators. Prepare selects ALL current
    /// dresses before LiveNativeMotionIkSession.Prepare/body sampling; ApplyPose follows
    /// animation and precedes IK.Solve/springs. The presentation sequence is not song time.
    /// Does not own actors, animation clocks, mic offsets, render leases or spring history.
    /// </summary>
    public sealed class LiveNativeFormationSession : IDisposable
    {
        sealed class ActorFrame
        {
            public readonly LiveTimelineKeyFormationOffsetData KeyBuffer = new LiveTimelineKeyFormationOffsetData();
            public readonly LiveTimelineKeyFormationOffsetData NextKeyBuffer = new LiveTimelineKeyFormationOffsetData();
            public LiveTimelineKeyFormationOffsetData SourceKey, Key;
            public LiveFormationState State;
            public bool Visible;
            public LiveLoadedModelParts Model;
            public long Revision;

            public void Reset()
            {
                SourceKey = null;
                Key = null;
                State = default;
                Visible = false;
                Model = null;
                Revision = 0;
            }
        }
        sealed class ParentBinding
        {
            public string Name;
            public Transform Transform;
            public int TargetCount;
        }

        readonly IReadOnlyList<LiveActiveOutfitOwner> sourceActors;
        readonly IReadOnlyList<LiveTimelineCharaLocator> sourceLocators;
        readonly LiveActiveOutfitOwner[] actors;
        readonly LiveTimelineCharaLocator[] locators;
        readonly LiveLoadedModelParts[][] registeredModels;
        readonly LiveCharaPoseBinding[][] registeredPoses;
        readonly Action<LiveLoadedModelParts, LiveLoadedModelParts>[] onModelChanged;
        readonly long[] modelRevisions;
        readonly Func<int, IReadOnlyList<Transform>> stageTransforms;
        readonly Action<int> setPropsScale;
        readonly bool enableRealShadow;
        readonly Dictionary<LiveTimelineKeyFormationOffsetData, ParentBinding> parents =
            new Dictionary<LiveTimelineKeyFormationOffsetData, ParentBinding>();
        ActorFrame[] prepared;
        ActorFrame[] staging;
        LiveTimelineWorkSheet worksheet;
        TimelinePlayerMode mode;
        bool visibilityPolicy, hasPrepared, applied, disposed, operating, faulted;

        public long PreparedSequence { get; private set; } = -1;
        public int PreparedFrame { get; private set; }
        public bool HasPendingPose => hasPrepared && !applied && !disposed && !faulted;
        public float CameraTargetCharaHeight { get; private set; } = LiveTimelineControl.BaseCharaHeight;

        /// <param name="stageTransforms">StageController.GetNativeStageTransforms: native
        /// hash, original traversal order, ALL matches. An empty list means no match;
        /// null is a missing provider result, not permission to invent a parent.</param>
        /// <param name="setPropsScale">PropsManager.SetScale, including valid empty prop
        /// sets. Existing FormationApplied/WarmUpRequested consumers remain subscribed
        /// by Director; this session neither duplicates nor consumes their reservations.</param>
        /// <param name="enableRealShadow">The SAME native quality value used by each
        /// actor.ConfigureRendering. Forced-cast keys still override it.</param>
        public LiveNativeFormationSession(IReadOnlyList<LiveActiveOutfitOwner> actors,
            IReadOnlyList<LiveTimelineCharaLocator> stableLocators,
            Func<int, IReadOnlyList<Transform>> stageTransforms, Action<int> setPropsScale,
            bool enableRealShadow)
        {
            sourceActors = actors ?? throw new ArgumentNullException(nameof(actors));
            sourceLocators = stableLocators ?? throw new ArgumentNullException(nameof(stableLocators));
            if (actors.Count < 1 || actors.Count > LiveCharaSlots.Count || stableLocators.Count != actors.Count)
                throw new ArgumentException("Native formation requires one ordered stable locator per original actor slot.");
            this.stageTransforms = stageTransforms ?? throw new ArgumentNullException(nameof(stageTransforms));
            this.setPropsScale = setPropsScale ?? throw new ArgumentNullException(nameof(setPropsScale));
            this.enableRealShadow = enableRealShadow;
            this.actors = new LiveActiveOutfitOwner[actors.Count];
            locators = new LiveTimelineCharaLocator[actors.Count];
            registeredModels = new LiveLoadedModelParts[actors.Count][];
            registeredPoses = new LiveCharaPoseBinding[actors.Count][];
            modelRevisions = new long[actors.Count];
            onModelChanged = new Action<LiveLoadedModelParts, LiveLoadedModelParts>[actors.Count];
            var unique = new HashSet<LiveActiveOutfitOwner>();
            for (int i = 0; i < actors.Count; i++)
            {
                var actor = actors[i]; var locator = stableLocators[i];
                if (actor == null || !unique.Add(actor) || actor.CurrentModel == null || locator == null
                    || locator.ModelOwner != actor || locator.ReservedModels.Count != actor.Models.Count)
                    throw new ArgumentException("Missing, duplicate or mismatched native actor/locator at slot " + i);
                this.actors[i] = actor; locators[i] = locator;
                registeredModels[i] = new LiveLoadedModelParts[actor.Models.Count];
                registeredPoses[i] = new LiveCharaPoseBinding[actor.Models.Count];
                for (int dress = 0; dress < actor.Models.Count; dress++)
                {
                    var model = actor.Models[dress]; var pose = locator.ReservedModels[dress];
                    if (model == null || model.IsDisposed || pose == null || !pose.IsAlive
                        || pose.Container != model.Container || model.Container.NativeLiveParts != model
                        || model.Materials == null || !model.Materials.IsAlive || model.RenderState == null
                        || pose.ModelRoot != model.Container.transform || pose.Position == null || pose.Position != model.Container.Position)
                        throw new ArgumentException("Native formation requires finalized surviving model poses.");
                    model.RenderState.ResolveLayer(); // Require main's actual initialized native layer mapping.
                    registeredModels[i][dress] = model; registeredPoses[i][dress] = pose;
                }
            }
            // Subscribe only after the whole cast validates. A->B->A between phases is
            // also drift: a simple CurrentModel reference check would miss the rebind.
            for (int i = 0; i < this.actors.Length; i++)
            {
                int slot = i;
                onModelChanged[i] = (before, after) => modelRevisions[slot]++;
                this.actors[i].ActiveModelChanged += onModelChanged[i];
            }
            prepared = new ActorFrame[this.actors.Length];
            staging = new ActorFrame[this.actors.Length];
            for (int i = 0; i < this.actors.Length; i++)
            {
                prepared[i] = new ActorFrame();
                staging[i] = new ActorFrame();
            }
        }

        public void Prepare(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode playMode,
            long presentationSequence, bool changeVisibility = true)
        {
            RequireAlive(); RequireBindings();
            if (sheet == null) throw new ArgumentNullException(nameof(sheet));
            if (presentationSequence < 0 || presentationSequence < PreparedSequence)
                throw new ArgumentOutOfRangeException(nameof(presentationSequence));
            if (hasPrepared && presentationSequence == PreparedSequence)
            {
                if (sheet != worksheet || frame != PreparedFrame || playMode != mode || changeVisibility != visibilityPolicy)
                    throw new InvalidOperationException("A formation presentation sequence cannot be reused for different input.");
                RequirePreparedModels(); return;
            }
            if (HasPendingPose) throw new InvalidOperationException("Apply the preceding formation pose before preparing another presentation.");

            var nextFrame = staging;
            var offsetSet = sheet.enableAtRuntime ? sheet.formationOffsetSet : null;
            // Native GetCameraTargetCharacterHeight0x4DEB250 runs before formation.
            // Heights come from actor identity, not the selected dress's animated scale.
            float cameraHeight = sheet.enableAtRuntime
                ? EvaluateCameraTargetHeight(sheet, frame, playMode, locators) : CameraTargetCharaHeight;
            for (int i = 0; i < actors.Length; i++)
            {
                var row = nextFrame[i];
                row.Reset();
                var list = offsetSet != null ? offsetSet.GetList(i) : null;
                if (list == null || list.HasAttribute(LiveTimelineKeyDataListAttr.Disable)
                    || !list.EnablePlayModeTimeline(playMode)) continue;
                list.FindKey(out var found, out var following, frame);
                if (!(found.key is LiveTimelineKeyFormationOffsetData key)) continue;
                //0x4DCD570 checks list flags, not an invented per-key Disable filter.
                if (key.DressIndex < 0) throw new ArgumentOutOfRangeException(nameof(key.DressIndex));
                row.SourceKey = key;
                CopyKey(key, row.KeyBuffer);
                row.Key = row.KeyBuffer;
                row.Visible = !changeVisibility || key.visible; //0x4DCD9xx: false policy forces TRUE.
                if (!row.Visible) continue; // Native hidden return is after model selection, before evaluation.
                var followingKey = following.key as LiveTimelineKeyFormationOffsetData;
                float ratio = followingKey != null && followingKey.interpolateType != LiveCameraInterpolateType.None
                    ? LiveNativeMotionIkMath.Interpolation(key, followingKey, frame) : 0f;
                LiveTimelineKeyFormationOffsetData nextSnapshot = null;
                if (followingKey != null)
                {
                    CopyKey(followingKey, row.NextKeyBuffer);
                    nextSnapshot = row.NextKeyBuffer;
                }
                row.State = LiveFormationEvaluator.Evaluate(row.Key, nextSnapshot, ratio);
            }
            operating = true;
            try
            {
                for (int i = 0; i < actors.Length; i++)
                {
                    var row = nextFrame[i];
                    if (row.Key == null) continue;
                    locators[i].liveCharaVisible = row.Visible;
                    actors[i].SetActiveModel(row.Key.DressIndex); //>=reserved count maps0; negative was rejected before any mutation.
                }
                RequireBindings();
                for (int i = 0; i < actors.Length; i++)
                {
                    var row = nextFrame[i];
                    if (row.Key != null)
                    {
                        int expected = row.Key.DressIndex < registeredModels[i].Length ? row.Key.DressIndex : 0;
                        if (actors[i].CurrentModel != registeredModels[i][expected])
                            throw new InvalidOperationException("A native binding callback changed another actor's selected dress.");
                    }
                    row.Model = actors[i].CurrentModel;
                    row.Revision = modelRevisions[i];
                }
                staging = prepared; prepared = nextFrame; worksheet = sheet; PreparedFrame = frame;
                PreparedSequence = presentationSequence; mode = playMode; visibilityPolicy = changeVisibility;
                CameraTargetCharaHeight = cameraHeight; hasPrepared = true; applied = false;
            }
            catch { faulted = true; throw; } // No repeat of a partly delivered binding callback.
            finally { operating = false; }
        }

        public bool ApplyPose(long presentationSequence)
        {
            RequireAlive(); RequireBindings();
            if (!hasPrepared || presentationSequence != PreparedSequence)
                throw new InvalidOperationException("Formation pose requires the matching prepared presentation sequence.");
            RequirePreparedModels();
            if (applied) return false;
            operating = true;
            try
            {
                for (int i = 0; i < actors.Length; i++)
                {
                    var row = prepared[i];
                    if (row.Key == null || !row.Visible) continue;
                    var locator = locators[i]; var state = row.State;
                    locator.IsPositionNodePositionAddParent = row.Key.IsPositionAddParentNode;
                    locator.IsCastShadow = row.Key.IsCastShadow && (enableRealShadow || row.Key.IsForcedCastShadow);
                    locator.CySpringRate = row.Key.CySpringRate; // Current key, never interpolated; all reserved springs.
                    var heightOffset = CalculateHeightOffset(state, locator.liveCharaHeightValue, CameraTargetCharaHeight);
                    locator.liveCharaFormationHeightRateOffset = heightOffset;
                    Transform parent = locator.liveParentDefaultTransform;
                    if (row.Key.IsEnabledParentObject) parent = ResolveParent(row.SourceKey, row.Key.ParentObjectName).Transform;
                    RequirePreparedModels(); // Parent provider must not rebind an actor after IK preparation.
                    locator.liveParentTransform = parent; // Native assignment only: NEVER root.SetParent.
                    var root = locator.liveRootTransform;
                    Vector3 position = locator.liveCharaInitialPosition + (state.Position + heightOffset);
                    Quaternion rotation = Quaternion.AngleAxis(state.RotationY, Vector3.up);
                    bool hasParent = parent != null;
                    if (hasParent)
                    {
                        var matrix = parent.localToWorldMatrix;
                        position = matrix.MultiplyPoint3x4(position);
                        rotation = matrix.rotation * rotation;
                    }
                    if (row.Key.IsWorldSpace)
                    {
                        position = Quaternion.Euler(0f, state.WorldRotationY, 0f) * (position - state.WorldOrigin) + state.WorldOrigin;
                        if (row.Key.IsLookAtWorldOrigin) rotation = Quaternion.LookRotation(state.WorldOrigin - position);
                    }
                    // UpdateCharactorLocater0x4DF4FD2/5008 vs0x4DF51BC/51F2:
                    // parent branch writes WORLD rotation; absent-parent branch writes LOCAL.
                    root.position = position;
                    if (hasParent) root.rotation = rotation; else root.localRotation = rotation;
                    locator.liveCharaPositionLocalRotation = Quaternion.AngleAxis(state.LocalRotationY, Vector3.up);
                    // Model selection/visibility were already delivered BEFORE IK.Prepare.
                    // false here prevents a late visibility write, but does not skip a key
                    // whose authored visible=false was explicitly forced true at Prepare.
                    actors[i].ApplyFormation(state, changeVisibility: false);
                    RequirePreparedModels();
                    setPropsScale(i); // ALL dress props, after their actual model scale/material/warm-up inputs.
                    RequirePreparedModels();
                }
                applied = true; return true;
            }
            catch { faulted = true; throw; }
            finally { operating = false; }
        }

        ParentBinding ResolveParent(LiveTimelineKeyFormationOffsetData source, string name)
        {
            if (parents.TryGetValue(source, out var cached) && string.Equals(cached.Name, name, StringComparison.Ordinal)) return cached;
            // UpdateParentObjectNameHash0x4E1BDC0 is UTF8 FNV-1, not Animator.StringToHash.
            // GetObjectWorkInfoTransform0x4DA9B70 keeps first transform AND full count;
            // set_ParentObjectTransform0x4E1C330 marks even a null result as resolved.
            var matches = stageTransforms(LiveBgColor2Evaluator.NameHash(name))
                ?? throw new InvalidOperationException("Native formation stage provider returned no result list.");
            cached = new ParentBinding { Name = name, Transform = matches.Count > 0 ? matches[0] : null, TargetCount = matches.Count };
            parents[source] = cached; return cached;
        }
        public bool TryGetParentBinding(LiveTimelineKeyFormationOffsetData key, out Transform parent, out int targetCount)
        {
            RequireAlive(); parent = null; targetCount = 0;
            if (key == null || !parents.TryGetValue(key, out var value)) return false;
            parent = value.Transform; targetCount = value.TargetCount; return true;
        }
        public LiveLoadedModelParts PreparedModel(int actorSlot)
        {
            RequireAlive();
            if (!hasPrepared) throw new InvalidOperationException("No formation presentation was prepared.");
            if (actorSlot < 0 || actorSlot >= actors.Length) throw new ArgumentOutOfRangeException(nameof(actorSlot));
            RequirePreparedModels(); return prepared[actorSlot].Model;
        }

        public static float EvaluateCameraTargetHeight(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode playMode,
            IReadOnlyList<ILiveTimelineCharactorLocator> stableLocators)
        {
            if (sheet == null || stableLocators == null) throw new ArgumentNullException(sheet == null ? nameof(sheet) : nameof(stableLocators));
            if (stableLocators.Count > LiveCharaSlots.Count) throw new ArgumentOutOfRangeException(nameof(stableLocators));
            //0x4DEB2AE writes158, independently of whether the current camera points
            // at a character. No next-key blend, camera pose/layer offset or height ratio.
            var keys = sheet.cameraLookAtKeys
                ?? throw new InvalidOperationException("Native camera target height requires the worksheet's actual camera-look-at list.");
            if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(playMode))
                return LiveTimelineControl.BaseCharaHeight;
            keys.FindKey(out var found, out _, frame);
            if (!(found.key is LiveTimelineKeyCameraLookAtData key) || key.lookAtType != LiveCameraLookAtType.Character)
                return LiveTimelineControl.BaseCharaHeight;
            // GetHeightValueWithCharacters0x4DEC310: flags<=0 ->1, positive flags
            // selecting no loaded locators ->0. Those values must NOT fall back to158.
            if ((int)key.lookAtCharaPos <= 0) return 1f;
            float sum = 0f; int count = 0;
            for (int i = 0; i < stableLocators.Count; i++)
                if (LiveCharaSlots.Contains(key.lookAtCharaPos, i) && stableLocators[i] != null)
                { sum += stableLocators[i].liveCharaHeightValue; count++; }
            return count > 1 ? sum / count : sum;
        }
        public static Vector3 CalculateHeightOffset(LiveFormationState state, float height, float cameraTargetHeight)
        {
            if (state.Key == null) throw new ArgumentException("Formation has no current key.", nameof(state));
            if (!state.Key.isEnabledOffset || !(height > 0f)) return Vector3.zero;
            float baseline = state.Key.isEnabledOffsetCameraTargetChara ? cameraTargetHeight : LiveTimelineControl.BaseCharaHeight;
            //0x4DF4A25 divides by -28,0x4DF4A43 multiplies by1/32. The denominator
            // is NOT (190-cameraHeight)/(130-cameraHeight); no saturation is native.
            if (height > baseline) return state.OffsetMax * ((height - baseline)
                * (1f / (LiveTimelineControl.BaseCharaHeightMax - LiveTimelineControl.BaseCharaHeight)));
            if (height < baseline) return state.OffsetMin * ((height - baseline)
                / (LiveTimelineControl.BaseCharaHeightMin - LiveTimelineControl.BaseCharaHeight));
            return Vector3.zero;
        }

        // Snapshot authored public runtime fields into a preallocated buffer so editor edits
        // never switch dresses mid-frame while avoiding per-frame allocations.
        static void CopyKey(LiveTimelineKeyFormationOffsetData key, LiveTimelineKeyFormationOffsetData dst)
        {
            dst.frame = key.frame; dst.attribute = key.attribute; dst.interpolateType = key.interpolateType;
            dst.curve = key.curve; dst.easingType = key.easingType; dst.Position = key.Position;
            dst.RotationY = key.RotationY; dst.LocalRotationY = key.LocalRotationY; dst.ScaleFactor = key.ScaleFactor;
            dst.visible = key.visible; dst.DressIndex = key.DressIndex; dst.warmUpCySpring = key.warmUpCySpring;
            dst.CySpringWarmUpTime = key.CySpringWarmUpTime; dst.PropCySpringWarmUpTime = key.PropCySpringWarmUpTime;
            dst.isEnabledOffset = key.isEnabledOffset; dst.offsetMaxPosition = key.offsetMaxPosition; dst.offsetMinPosition = key.offsetMinPosition;
            dst.isEnabledOffsetCameraTargetChara = key.isEnabledOffsetCameraTargetChara; dst.IsWorldSpace = key.IsWorldSpace;
            dst.WorldSpaceOrigin = key.WorldSpaceOrigin; dst.WorldRotationY = key.WorldRotationY; dst.IsLookAtWorldOrigin = key.IsLookAtWorldOrigin;
            dst.IsPositionAddParentNode = key.IsPositionAddParentNode; dst.ParentObjectName = key.ParentObjectName;
            dst.IsCastShadow = key.IsCastShadow; dst.CySpringRate = key.CySpringRate; dst.IsLayerIndex = key.IsLayerIndex; dst.LayerIndex = key.LayerIndex;
            dst.IsEmissiveColor = key.IsEmissiveColor; dst.EmissiveColor = key.EmissiveColor;
            dst.EmissiveScrollTimeScale = key.EmissiveScrollTimeScale; dst.EmissiveScrollEnergyScale = key.EmissiveScrollEnergyScale;
            dst.IsEmissiveIntensity = key.IsEmissiveIntensity; dst.EmissiveIntensity = key.EmissiveIntensity;
            dst.IsEmissiveSoftEdge = key.IsEmissiveSoftEdge; dst.EmissiveRimPower = key.EmissiveRimPower;
            dst.EmissiveRimIntensity = key.EmissiveRimIntensity; dst.IsEmissiveCenter = key.IsEmissiveCenter;
            dst.DirtEnergyR = key.DirtEnergyR; dst.DirtEnergyG = key.DirtEnergyG; dst.DirtEnergyB = key.DirtEnergyB;
            dst.DirtColor = key.DirtColor; dst.DirtRimSpecularColor = key.DirtRimSpecularColor; dst.DirtToonColor = key.DirtToonColor;
            dst.IKSystem = key.IKSystem; dst.IKSystemParam1 = key.IKSystemParam1; dst.IKSystemParam2 = key.IKSystemParam2;
            dst.IKSystemParam3 = key.IKSystemParam3; dst.IKSystemParam4 = key.IKSystemParam4; dst.PositionPriority = key.PositionPriority;
            dst.IsEnabledIKMicStandLOffset = key.IsEnabledIKMicStandLOffset; dst.IsEnabledIKMicStandROffset = key.IsEnabledIKMicStandROffset;
            dst.IKMicStandLOffsetHigh = key.IKMicStandLOffsetHigh; dst.IKMicStandLOffsetLow = key.IKMicStandLOffsetLow;
            dst.IKMicStandROffsetHigh = key.IKMicStandROffsetHigh; dst.IKMicStandROffsetLow = key.IKMicStandROffsetLow;
            // Mic/IK dispatch remains owned by LiveNativeMotionIkSession on the
            // original same worksheet/frame. This helper never samples/adds/resets mic offsets.
        }

        void RequireBindings()
        {
            if (sourceActors.Count != actors.Length || sourceLocators.Count != locators.Length)
                throw new InvalidOperationException("Native formation cast changed; rebuild the session.");
            for (int i = 0; i < actors.Length; i++)
            {
                var actor = actors[i]; var locator = locators[i];
                if (sourceActors[i] != actor || !ReferenceEquals(sourceLocators[i], locator) || actor == null
                    || actor.CurrentModel == null || locator.ModelOwner != actor
                    || actor.Models.Count != registeredModels[i].Length || locator.ReservedModels.Count != registeredPoses[i].Length)
                    throw new InvalidOperationException("Native formation actor/locator lifetime changed at slot " + i);
                for (int j = 0; j < registeredModels[i].Length; j++)
                {
                    var model = registeredModels[i][j]; var pose = registeredPoses[i][j];
                    if (actor.Models[j] != model || model.IsDisposed || locator.ReservedModels[j] != pose || !pose.IsAlive
                        || pose.Position == null || pose.Position != model.Container.Position
                        || pose.ModelRoot != model.Container.transform || pose.Container != model.Container
                        || model.Container.NativeLiveParts != model || model.Materials == null || !model.Materials.IsAlive
                        || model.RenderState == null)
                        throw new InvalidOperationException("Native formation reserved model pose was replaced or destroyed.");
                }
            }
        }
        void RequirePreparedModels()
        {
            for (int i = 0; i < actors.Length; i++)
                if (actors[i].CurrentModel != prepared[i].Model || modelRevisions[i] != prepared[i].Revision)
                    throw new InvalidOperationException("Native outfit changed between formation preparation and pose. Select DressIndex before IK.Prepare.");
        }
        void RequireAlive()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveNativeFormationSession));
            if (faulted) throw new InvalidOperationException("Formation callbacks failed; rebuild the session rather than repeat partial work.");
            if (operating) throw new InvalidOperationException("Native formation phase cannot be reentered.");
        }
        public void Dispose()
        {
            if (disposed) return;
            if (operating) throw new InvalidOperationException("Do not dispose formation while a callback is running.");
            disposed = true;
            for (int i = 0; i < actors.Length; i++)
                if (actors[i] != null) actors[i].ActiveModelChanged -= onModelChanged[i];
            parents.Clear(); prepared = null; staging = null; worksheet = null; hasPrepared = false;
            // All model pose/material/cloth ownership remains with the stable owners.
        }
    }
}
