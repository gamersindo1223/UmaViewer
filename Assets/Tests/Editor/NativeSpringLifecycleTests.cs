using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class NativeSpringLifecycleTests
{
    private GameObject _object;
    private UmaContainerCharacter _character;
    private Transform _hip, _root, _middle, _end;
    private CySpringDataContainer _cloth;
    private readonly List<IDisposable> _leases = new List<IDisposable>();
    private readonly List<Object> _assets = new List<Object>();
    private Dictionary<string, Transform> _bones;

    [SetUp] public void SetUp()
    {
        _object = new GameObject("Native spring lifecycle");
        _character = _object.AddComponent<UmaContainerCharacter>();
        _hip = Bone("Hip", _object.transform, Vector3.zero);
        _root = Bone("AuthoredRoot", _hip, Vector3.right * .2f);
        _middle = Bone("AuthoredMiddle", _root, Vector3.forward * .4f);
        _end = Bone("AuthoredEnd", _middle, Vector3.forward * .3f);
        _bones = _object.GetComponentsInChildren<Transform>().ToDictionary(t => t.name);
        _cloth = _object.AddComponent<CySpringDataContainer>();
        _cloth.springParam = new List<CySpringParamDataElement> { Parameters(_root.name, _middle.name, _end.name) };
        _cloth.collisionParam = new List<CySpringCollisionData>();
        _cloth.ConnectedBoneList = new List<ConnectedBoneData>();
        _character.cySpringDataContainers = new List<CySpringDataContainer> { _cloth };
    }

    [TearDown] public void TearDown()
    {
        foreach (var lease in _leases) lease.Dispose(); _leases.Clear();
        Object.DestroyImmediate(_object);
        foreach (var asset in _assets) Object.DestroyImmediate(asset); _assets.Clear();
    }
    private static Transform Bone(string name, Transform parent, Vector3 position)
    {
        var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = position; return t;
    }
    private static CySpringParamDataElement Parameters(string root, string middle, string end)
    {
        return new CySpringParamDataElement
        {
            _boneName = root, _stiffnessForce = 190, _dragForce = 35, _gravity = 400, _collisionRadius = .03f,
            MoveSpringApplyRate = 1, _limitAngleMin = Vector3.one*180, _limitAngleMax = Vector3.one*180,
            _verticalWindRateSlow = .6f, _verticalWindRateFast = 1.7f, _horizontalWindRateSlow = .9f, _horizontalWindRateFast = 1.4f,
            _childElements = new List<CySpringParamDataChildElement>
            {
                new CySpringParamDataChildElement { _boneName = middle, _stiffnessForce=80, _dragForce=45, _gravity=200,
                    _collisionRadius=.02f, MoveSpringApplyRate=.7f, _limitAngleMin=Vector3.one*180, _limitAngleMax=Vector3.one*180,
                    _verticalWindRateSlow=.5f,_verticalWindRateFast=2,_horizontalWindRateSlow=.6f,_horizontalWindRateFast=1.8f },
                new CySpringParamDataChildElement { _boneName = end, _stiffnessForce=30, _dragForce=10, _gravity=80,
                    _collisionRadius=.01f, MoveSpringApplyRate=.3f, _limitAngleMin=Vector3.one*180, _limitAngleMax=Vector3.one*180 }
            }
        };
    }
    private NativeSpringRuntime Bind(float legacy = 1, float body = 1, float total = 1)
    {
        _cloth.ConfigureNativeRuntime(_object.transform, _hip, CharacterSpringWindPart.Body, legacy, body, total);
        _cloth.InitializePhysics(_bones, _cloth.InitiallizeCollider(_bones)); return _cloth.NativeSpring;
    }
    private CharacterSpringOwner Own()
    { var owner = new CharacterSpringOwner(_character); _leases.Add(owner); return owner; }
    private static void Vec(Vector3 a, Vector3 b) => Assert.That(Vector3.Distance(a,b), Is.LessThan(1e-5f));
    private static LiveCharaWindSample Wind(Vector3 direction, int mask = 7)
    {
        var list = new LiveTimelineKeyCharaWindDataList();
        list.thisList.Add(new LiveTimelineKeyCharaWind { frame=0,IsEnableWind=true,WindParam=new CySpringWindParam
            { Direction=direction, PartsMask=mask, IsEnableHorizontal=true, HorizontalCycle=1f } });
        return new LiveTimelineCharaWindEvaluator().Evaluate(list,0,0);
    }

    [Test] public void ProductionContainerCreatesNativeOutgoingNodesNotDynamicBone()
    {
        var runtime = Bind();
        Assert.That(_object.GetComponentsInChildren<DynamicBone>(true), Is.Empty);
        Assert.That(_cloth.DynamicBones, Is.Empty);
        Assert.That(_cloth.RestPoseNodes.Count, Is.EqualTo(3));
        Assert.That(runtime.Chains[0].SimulationCount, Is.EqualTo(2));
        var w = runtime.Chains[0].Working;
        Assert.That(w[0].StiffnessForce, Is.EqualTo(190)); Assert.That(w[1].StiffnessForce, Is.EqualTo(80));
        Assert.That(w[0].InitBoneDistance, Is.EqualTo(.4f).Within(1e-6f));
        Assert.That(w[1].InitBoneDistance, Is.EqualTo(.3f).Within(1e-6f));
        Assert.That(w[2].InitBoneDistance, Is.EqualTo(.3f).Within(1e-6f));
        Assert.That(_cloth.TryGetRestPoseNode(_middle, out var node), Is.True);
        Assert.That(node, Is.SameAs(runtime.Chains[0].Nodes[1]));
    }

    [Test] public void EndBoneFlagControlsNativeSimulationAndPublicationWithoutAddingFakeTransforms()
    {
        _cloth.springParam[0]._needSimulateEndBone = true;
        var runtime = Bind();
        Assert.That(runtime.Chains[0].SimulationCount, Is.EqualTo(3));
        Assert.That(runtime.Chains[0].Nodes[2].NeedSimulateEndBone, Is.True);
        Assert.That(_end.childCount, Is.Zero);
    }

    [Test] public void ChildOrderComesFromSkeletonTraversalNotListOrderAndExcludesUnauthoredChildren()
    {
        _cloth.springParam[0]._childElements.Reverse();
        Bone("NotASpring", _root, Vector3.left);
        var runtime=Bind();
        CollectionAssert.AreEqual(new[]{_root,_middle,_end},runtime.Chains[0].Nodes.Select(n=>n.Transform).ToArray());
    }

    [Test] public void NativeDuplicateAddRootUsesMainAuthoringPrecedenceBeforeRuntimeBinding()
    {
        var add = _object.AddComponent<CySpringDataContainer>();
        add.springParam = new List<CySpringParamDataElement> { Parameters(_root.name,_middle.name,_end.name) };
        add.ConfigureNativeRuntime(_object.transform,_hip,CharacterSpringWindPart.Head,1,1,1,true,_cloth);
        add.InitializePhysics(_bones,new Dictionary<string,Transform>());
        Assert.That(add.NativeSpring.Chains,Is.Empty);
        Assert.That(add.RestPoseNodes,Is.Empty);
    }

    [Test] public void RestPoseEditsKeepNodeIdentityAndAllParticleHistory()
    {
        var runtime=Bind(); var chain=runtime.Chains[0]; var node=chain.Nodes[0];
        var before=chain.Working[0];
        node.RestLocalPosition += new Vector3(.02f,.01f,0); node.RestLocalRotation=Quaternion.Euler(10,20,30);
        node.RestLocalScale = new Vector3(1,1.1f,1);
        Assert.That(_cloth.TryGetRestPoseNode(_root,out var found),Is.True); Assert.That(found,Is.SameAs(node));
        Vec(chain.Working[0].TargetPosition,before.TargetPosition); Vec(chain.Working[0].PrevTargetPosition,before.PrevTargetPosition);
        Assert.That(chain.Working[0].FinalRotation,Is.EqualTo(before.FinalRotation));
    }

    [Test] public void ExplicitClockIsOncePerLogicalTickAndDoesNotUseLegacyForceAdapter()
    {
        var runtime=Bind(); var owner=Own(); var chain=runtime.Chains[0];
        owner.ApplyWind(Wind(Vector3.right));
        Assert.That(owner.PrepareFrame(1),Is.True); Assert.That(owner.SolveFrame(1,1/30f),Is.True);
        var result=chain.Working[0]; Assert.That(result.TargetPosition.x,Is.GreaterThan(_middle.position.x-.001f));
        Assert.That(result.Force.x,Is.GreaterThan(0));
        Assert.That(owner.PrepareFrame(1),Is.False); Assert.That(owner.SolveFrame(1,1),Is.False);
        Assert.That(chain.Working[0].TargetPosition,Is.EqualTo(result.TargetPosition));
        Assert.That(runtime.Wind.WindTime,Is.EqualTo(1/30f));
        owner.Dispose(); Assert.That(_cloth.NativeExternalClock,Is.False);
        Assert.That(CharacterSpringOwner.HasOwner(_character),Is.False);
    }

    [Test] public void ZeroDeltaPresentationKeepsHistoryAndSeekRebasesDestinationNotRest()
    {
        var runtime=Bind(); var owner=Own(); var chain=runtime.Chains[0];
        owner.PrepareFrame(1); owner.SolveFrame(1,1/30f);
        var before=chain.Working[0]; var pose=_root.rotation;
        owner.PrepareFrame(2); owner.SolveFrame(2,0);
        Vec(chain.Working[0].TargetPosition,before.TargetPosition); Vec(chain.Working[0].PrevTargetPosition,before.PrevTargetPosition);
        Assert.That(Quaternion.Angle(_root.rotation,pose),Is.LessThan(.001f));
        owner.PrepareFrame(3); _root.localRotation=Quaternion.Euler(12,40,7); _object.transform.position=new Vector3(4,3,2);
        Quaternion destination=_root.rotation;
        owner.SolveFrame(3,0,true);
        Vec(chain.Working[0].TargetPosition,chain.Working[0].PrevTargetPosition);
        Assert.That(Quaternion.Angle(_root.rotation,destination),Is.LessThan(.001f));
    }

    [Test] public void GatherExpressionPublishBoundaryLeavesTransformsUntouchedUntilPublish()
    {
        var runtime=Bind(); var chain=runtime.Chains[0];
        runtime.PrepareFrame(); var original=_root.rotation;
        runtime.Gather(1/30f,false); runtime.Integrate(1/30f);
        Assert.That(_root.rotation,Is.EqualTo(original));
        Assert.That(Quaternion.Angle(chain.Working[0].FinalRotation,original),Is.GreaterThan(.001f));
        _root.rotation=Quaternion.Euler(80,30,20); // expression sees final sampled pose, writes before End
        runtime.PublishPose();
        Assert.That(Quaternion.Angle(_root.rotation,chain.Working[0].FinalRotation),Is.LessThan(.001f));
    }

    [Test] public void PhysicsDisabledOrLateEnabledNativeRigWaitsForNewPrepare()
    {
        var runtime=Bind(); var owner=Own(); runtime.SetPhysicsEnabled(false);
        owner.PrepareFrame(1); runtime.SetPhysicsEnabled(true); var before=runtime.Chains[0].Working[0];
        owner.SolveFrame(1,1/30f);
        Vec(runtime.Chains[0].Working[0].TargetPosition,before.TargetPosition);
        owner.PrepareFrame(2); owner.SolveFrame(2,1/30f);
        Assert.That(runtime.Chains[0].Working[0].TargetPosition,Is.Not.EqualTo(before.TargetPosition));
    }

    [Test] public void AutomaticExplicitHandoffKeepsNativeHistoryAndUsesOneCharacterLease()
    {
        var runtime=Bind(); var driver=CharacterSpringAutomaticDriver.Install(_character);
        Assert.That(driver.PrepareAutomaticFrame(),Is.True); Assert.That(driver.SolveAutomaticFrame(1/30f),Is.True);
        var before=runtime.Chains[0].Working[0];
        var live=Own(); Assert.That(driver.OwnsClock,Is.False); Assert.That(driver.PrepareAutomaticFrame(),Is.False);
        Vec(runtime.Chains[0].Working[0].TargetPosition,before.TargetPosition);
        Assert.That(driver.SolveAutomaticFrame(1/30f),Is.False);
        live.PrepareFrame(10); live.SolveFrame(10,0); live.Dispose();
        Assert.That(driver.PrepareAutomaticFrame(),Is.True); Assert.That(driver.SolveAutomaticFrame(0),Is.True);
        driver.ReleaseClock(); Assert.That(CharacterSpringOwner.HasOwner(_character),Is.False);
        var gacha=Own(); Assert.That(driver.PrepareAutomaticFrame(),Is.False); gacha.Dispose();
    }

    [Test] public void PartialLegacyLeasePreventsAutomaticNativeDriverFromAcquiringOtherContainers()
    {
        Bind(); var legacy=_root.gameObject.AddComponent<DynamicBone>();legacy.m_Root=_root;legacy.SetupParticles();
        var partial=new CharacterSpringOwner(new[]{legacy});_leases.Add(partial);
        var driver=CharacterSpringAutomaticDriver.Install(_character);
        Assert.That(driver.PrepareAutomaticFrame(),Is.False);
        Assert.That(_cloth.NativeExternalClock,Is.False);
        partial.Dispose(); Assert.That(driver.PrepareAutomaticFrame(),Is.True); driver.ReleaseClock();
    }

    [Test] public void WarmUpUsesNativeTargetRateAndNormalTwoPhasePublication()
    {
        var runtime=Bind(); runtime.UpdateMode=NativeSpringUpdateMode.Mode60FPS; var owner=Own(); int tick=0,calls=0;
        Assert.That(owner.WarmUp(ref tick,.1f,()=>++calls),Is.EqualTo(6));
        Assert.That(tick,Is.EqualTo(6)); Assert.That(calls,Is.EqualTo(6));
        Assert.That(runtime.Wind.WindTime,Is.EqualTo(.1f).Within(1e-6f));
        bool done=false;runtime.ReserveWarmUp(.05f,1,()=>done=true);
        Assert.That(owner.TryRunReservedWarmUp(ref tick),Is.Zero); Assert.That(done,Is.False);
        Assert.That(owner.TryRunReservedWarmUp(ref tick),Is.EqualTo(3)); Assert.That(done,Is.True);
    }

    [Test] public void NativeEnvironmentAdmissionUsesPerNodeBitAndInclusiveExclusiveFilter()
    {
        _cloth.springParam[0]._needEnvCollision=true;
        var runtime=Bind(); var component=_hip.gameObject.AddComponent<Gallop.CySpringEnvCollisionComponent>();
        component.TargetParts=CharacterSpringWindPart.Body;component.Radius=.2f;component.CollisionType=CySpringCollisionData.CollisionType.Sphere;
        _cloth.ApplyEnvironmentCollisions(new[]{component});
        var chain=runtime.Chains[0]; Assert.That(chain.Working[0].ActiveCollision,Is.EqualTo(1));
        Assert.That(chain.Working[1].ActiveCollision,Is.Zero);
        component.FilterSpiringNode=true;component.FilterSpringHashSet.Add(chain.Nodes[1]);
        runtime.PrepareFrame();runtime.Gather(1/30f,false);Assert.That(chain.Working[0].ActiveCollision,Is.Zero);
        component.FilterSpiringNodeExclusive=true;
        runtime.PrepareFrame();runtime.Gather(1/30f,false);Assert.That(chain.Working[0].ActiveCollision,Is.EqualTo(1));
        Object.DestroyImmediate(component);runtime.PrepareFrame();
        Assert.DoesNotThrow(()=>runtime.Gather(1/30f,false));
        _cloth.ApplyEnvironmentCollisions(Array.Empty<Gallop.CySpringCollisionComponent>());
        Assert.That(chain.Working[0].ActiveCollision,Is.Zero);
    }

    [Test] public void ChildEnvironmentFlagDeserializesFromCurrentNativeCarrier()
    {
        EditorJsonUtility.FromJsonOverwrite("{\"springParam\":[{\"_boneName\":\"root\",\"_needEnvCollision\":true,\"_childElements\":[{\"_boneName\":\"child\",\"_needEnvCollision\":true}]}]}",_cloth);
        Assert.That(_cloth.springParam[0]._needEnvCollision,Is.True);
        Assert.That(_cloth.springParam[0]._childElements[0]._needEnvCollision,Is.True);
    }

    [Test] public void ConnectedTopologyWritesIncomingOutgoingNodeAndDisableClearsIt()
    {
        _cloth.ConnectedBoneList.Add(new ConnectedBoneData { Bone1=_middle.name,Bone2=_end.name,Intensity=2,IsFold=true });
        var runtime=Bind();_end.localPosition*=1.5f;
        runtime.PrepareFrame();_end.localPosition*=1.5f;runtime.Gather(1/30f,false);
        Assert.That(runtime.Chains[0].Working[0].ConnectedForce.sqrMagnitude,Is.GreaterThan(0));
        Assert.That(runtime.Chains[0].Working[1].ConnectedForce.sqrMagnitude,Is.GreaterThan(0));
        runtime.EnableConnectedBone=false;runtime.PrepareFrame();runtime.Gather(1/30f,false);
        Assert.That(runtime.Chains[0].Working[0].ConnectedForce,Is.EqualTo(Vector3.zero));
    }

    [Test] public void NativeScaleChangeUpdatesRadiiAndLengthsWithoutAuthoredMutation()
    {
        var runtime=Bind(); float radius=_cloth.springParam[0]._collisionRadius;
        _hip.localScale=Vector3.one*1.5f;
        _cloth.UpdateNativeScale(1.5f,1.5f,1.5f);
        Assert.That(runtime.Chains[0].Working[0].CollisionRadius,Is.EqualTo(radius).Within(1e-6f));
        Assert.That(runtime.Chains[0].Working[0].InitBoneDistance,Is.EqualTo(.6f).Within(1e-6f));
        Assert.That(_cloth.springParam[0]._collisionRadius,Is.EqualTo(radius));
    }

    [Test] public void SkirtNativeLinkAppliesPlaneBeforeOneIntegrationAndReleasesCleanly()
    {
        var runtime=Bind(); var knee=Bone("Knee",_hip,new Vector3(.2f,.15f,.3f));
        var data=ScriptableObject.CreateInstance<SkirtParamDataAsset>();_assets.Add(data);
        data._centerBoneName=_hip.name;data._kneeLBoneName=knee.name;data._kneeColliderRadius=.08f;
        data._influenceAngle=25;data._influenceMaxAngle=85;
        data._skirtBone.Add(new SkirtParamDataElement{_rootBoneName=_root.name,_childBoneName=_middle.name,_isCheckLeftLeg=true});
        var skirt=_object.AddComponent<SkirtController>();
        Assert.That(skirt.Initialize(data,1,false,1,new[]{_cloth},skeletonRoot:_object.transform),Is.True);
        typeof(UmaContainerCharacter).GetProperty("SkirtController").GetSetMethod(true).Invoke(_character,new object[]{skirt});
        Assert.That(skirt.LinkedCount,Is.EqualTo(1));
        var owner=Own(); owner.PrepareFrame(1);owner.SolveFrame(1,1/30f);
        var chain=runtime.Chains[0];Assert.That(chain.Working[0].IsCheckSkirtKnee,Is.True);
        Vec(chain.Working[0].TargetPosition-chain.Working[0].SelfPosition,(chain.Working[0].TargetPosition-chain.Working[0].SelfPosition).normalized*.4f);
        float time=runtime.Wind.WindTime;Assert.That(owner.SolveFrame(1,1/30f),Is.False);Assert.That(runtime.Wind.WindTime,Is.EqualTo(time));
        owner.Dispose();skirt.Dispose();Assert.That(chain.SkirtOwner,Is.Null);Assert.That(chain.Working[0].IsCheckSkirtKnee,Is.False);
    }

    [Test] public void EndWindRestoresMovementGeneratedBaselineAndDoesNotEraseWindPhase()
    {
        _cloth.enableHorizontalWind=true;_cloth.horizontalCycleSlow=_cloth.horizontalCycleFast=1;
        _cloth.verticalCycleSlow=_cloth.verticalCycleFast=1;
        var runtime=Bind();var owner=Own();owner.ApplyWind(Wind(Vector3.right));
        owner.PrepareFrame(1);owner.SolveFrame(1,1/30f);
        var list=new LiveTimelineKeyCharaWindDataList();list.thisList.Add(new LiveTimelineKeyCharaWind{IsEnableWind=false});
        owner.ApplyWind(new LiveTimelineCharaWindEvaluator().Evaluate(list,0,0));
        owner.PrepareFrame(2);_object.transform.position=Vector3.right;owner.SolveFrame(2,1/30f);
        Assert.That(runtime.Wind.HasExplicitWind,Is.False);Assert.That(runtime.Wind.WindTime,Is.EqualTo(2/30f));
        Assert.That(runtime.Chains[0].Working[0].Force.x,Is.LessThan(0));
    }

    [Test] public void NativeNamedRadiiAreImmutableAndInnerCollisionsAreNotDiscarded()
    {
        var names = new[]{"Col_B_Hip_Tail","Col_B_Chest_Tail","Col_B_Hip_Skirt01","Col_Elbow_R_Hair","unclassified"};
        foreach (var name in names) _cloth.collisionParam.Add(new CySpringCollisionData { _collisionName=name,
            _targetObjectName=_hip.name,_radius=.12f,_type=CySpringCollisionData.CollisionType.Sphere,_isInner=true });
        Bind();
        foreach (var authored in _cloth.collisionParam)
        {
            Assert.That(authored._radius,Is.EqualTo(.12f));
            var holder=_hip.Find(authored._collisionName);Assert.That(holder,Is.Not.Null);
            Assert.That(holder.GetComponent<DynamicBoneCollider>().m_Radius,Is.EqualTo(.12f));
            var sample=holder.GetComponent<NativeSpringColliderBinding>().Source.Snapshot(Vector3.zero);
            Assert.That(sample.IsInner,Is.True);Assert.That(sample.Radius,Is.EqualTo(.12f));
        }
    }

    [Test] public void UnconfiguredLegacyLoaderNeverCreatesNativeClockOrNodes()
    {
        _cloth.InitializePhysics(_bones,new Dictionary<string,Transform>());
        Assert.That(_cloth.NativeSpring,Is.Null);
        Assert.That(_cloth.DynamicBones.Count,Is.EqualTo(1));
        Assert.That(CharacterSpringAutomaticDriver.Install(_character),Is.Null);
    }

    [Test] public void NativeCapsuleSnapshotUsesNativeScaleBranchNotLegacyHeightApproximation()
    {
        _hip.localScale=new Vector3(.8f,1.3f,1.1f);
        var data=new CySpringCollisionData{_collisionName="Capsule",_targetObjectName=_hip.name,
            _type=CySpringCollisionData.CollisionType.Capsule,_radius=.1f,_offset=new Vector3(.1f,.2f,.3f),_offset2=new Vector3(.2f,.4f,.6f)};
        _cloth.collisionParam.Add(data);Bind(1.2f);
        var source=_hip.Find("Capsule").GetComponent<NativeSpringColliderBinding>().Source;
        var ordinary=source.Snapshot(Vector3.zero,false);var updated=source.Snapshot(Vector3.zero,true);
        Vec(ordinary.Position,_hip.position+_hip.rotation*Vector3.Scale(data._offset,_hip.lossyScale));
        Vector3 diff=(data._offset2-data._offset)*(1.3f/1.2f);
        Vec(ordinary.Position2-ordinary.Position,_hip.rotation*Vector3.Scale(diff,_hip.lossyScale));
        Vec(updated.Position2-updated.Position,_hip.rotation*(diff*1.2f));
    }

    [Test] public void SkipFrameGatesGatherWindAndPublicationAtNativeAlternateBoundary()
    {
        var runtime=Bind();runtime.UpdateMode=NativeSpringUpdateMode.SkipFrame;var owner=Own();
        owner.PrepareFrame(1);owner.SolveFrame(1,1/30f);var before=runtime.Chains[0].Working[0];float time=runtime.Wind.WindTime;
        owner.PrepareFrame(2);_object.transform.position=Vector3.right*3;owner.SolveFrame(2,1/30f);
        Assert.That(runtime.IsSkippedFrame,Is.True);Vec(runtime.Chains[0].Working[0].TargetPosition,before.TargetPosition);
        Assert.That(runtime.Wind.WindTime,Is.EqualTo(time));
        owner.PrepareFrame(3);owner.SolveFrame(3,1/30f);Assert.That(runtime.IsSkippedFrame,Is.False);
        Assert.That(runtime.Wind.WindTime,Is.EqualTo(time+1/30f));
    }

    [Test] public void ExplicitWindOnPreviouslyWindlessRigEnablesOnlyMaskedNativePart()
    {
        var runtime=Bind();Assert.That(runtime.Wind.HasWind,Is.False);var owner=Own();
        owner.ApplyWind(Wind(Vector3.right,1));Assert.That(runtime.Wind.HasWind,Is.False);
        owner.ApplyWind(Wind(Vector3.right,2));Assert.That(runtime.Wind.HasWind,Is.True);
        owner.PrepareFrame(1);owner.SolveFrame(1,1/30f);Assert.That(runtime.Chains[0].Working[0].Force.x,Is.GreaterThan(0));
    }

    [Test] public void AuthoredBustCollisionCorrectionIsIndependentOfRuntimeUpdateScale()
    {
        _cloth.UseCorrectScaleCalc=true;var runtime=Bind();Assert.That(runtime.IsUpdateScale,Is.False);
        _cloth.ReleaseNativeRuntime();
        var add=_object.AddComponent<CySpringDataContainer>();add.UseCorrectScaleCalc=false;
        add.springParam=new List<CySpringParamDataElement>();
        add.collisionParam=new List<CySpringCollisionData>{new CySpringCollisionData{_collisionName="BustSphere",
            _targetObjectName=_hip.name,_radius=.1f,_type=CySpringCollisionData.CollisionType.Sphere}};
        _hip.localScale=Vector3.one*1.5f;
        add.ConfigureNativeRuntime(_object.transform,_hip,CharacterSpringWindPart.Head,1,1.5f,1.5f,true,_cloth);
        var holders=add.InitiallizeCollider(_bones);add.InitializePhysics(_bones,holders);
        var source=holders["BustSphere"].GetComponent<NativeSpringColliderBinding>().Source;
        Assert.That(source.Snapshot(Vector3.zero).Radius,Is.EqualTo(.1f).Within(1e-6f));
        add.UseCorrectScaleCalc=true;add.UpdateNativeScale(1,1.5f,1.5f);
        Assert.That(source.Snapshot(Vector3.zero).Radius,Is.EqualTo(.15f).Within(1e-6f));
        Assert.That(add.NativeSpring.IsUpdateScale,Is.False);
    }

    [Test] public void DownwardHipTeleportRebasesChainInsteadOfFlippingSkirtUpward()
    {
        // Hang downward like a skirt chain with low stiffness so a naive residual would flip it up.
        _middle.localPosition = Vector3.down * .2f;
        _end.localPosition = Vector3.down * .2f;
        _cloth.springParam[0]._stiffnessForce = 30;
        _cloth.springParam[0]._gravity = 80;
        _cloth.springParam[0]._childElements[0]._stiffnessForce = 20;
        _cloth.springParam[0]._childElements[0]._gravity = 80;
        var runtime = Bind(); var owner = Own(); var chain = runtime.Chains[0];
        owner.PrepareFrame(1); owner.SolveFrame(1, 1 / 30f);
        Assert.That(chain.Working[0].TargetPosition.y, Is.LessThan(chain.Working[0].SelfPosition.y));
        // Drop Hip by 1.5 m in a single frame (Live cut / platform drop).
        owner.PrepareFrame(2);
        _hip.localPosition += Vector3.down * 1.5f;
        owner.SolveFrame(2, 1 / 30f);
        Assert.That(chain.Working[0].TargetPosition.y, Is.LessThan(chain.Working[0].SelfPosition.y),
            "Root skirt node must keep hanging downward after a single-frame drop.");
        Assert.That(chain.Working[1].TargetPosition.y, Is.LessThan(chain.Working[1].SelfPosition.y),
            "Child skirt node must keep hanging downward after a single-frame drop.");
    }

    [Test] public void DisposedRuntimeAndLeaseCannotPublishAfterRebind()
    {
        var runtime=Bind();var owner=Own();owner.PrepareFrame(1);owner.Dispose();
        _cloth.ReleaseNativeRuntime();_root.localRotation=Quaternion.Euler(2,4,6);var pose=_root.rotation;
        runtime.PublishPose();Assert.That(_root.rotation,Is.EqualTo(pose));Assert.That(runtime.IsDisposed,Is.True);
        Assert.That(owner.SolveFrame(1,1/30f),Is.False);
    }
}
