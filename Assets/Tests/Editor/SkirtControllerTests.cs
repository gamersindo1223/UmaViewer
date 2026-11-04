using System;
using System.Collections.Generic;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SkirtControllerTests
{
    private GameObject _object;
    private Transform _center, _knee, _root, _child;
    private SkirtParamDataAsset _data;
    private SkirtController _controller;
    private CySpringDataContainer _container;
    private DynamicBone _spring;

    [SetUp]
    public void SetUp()
    {
        _object = new GameObject("Skirt integration test");
        _center = Bone("Hip", _object.transform, Vector3.zero);
        _root = Bone("SkirtRoot", _center, Vector3.zero);
        _child = Bone("SkirtChild", _root, new Vector3(0f, 0f, 0.5f));
        _knee = Bone("Knee_L", _center, new Vector3(0f, 0.15f, 0.3f));
        _data = ScriptableObject.CreateInstance<SkirtParamDataAsset>();
        _data.name = "Synthetic skirt data";
        _data._centerBoneName = "Hip";
        _data._kneeLBoneName = "Knee_L";
        _data._kneeRBoneName = "Knee_R";
        _data._kneeColliderRadius = 0.08f;
        _data._influenceAngle = 25f;
        _data._influenceMaxAngle = 85f;
        _data._skirtBone.Add(new SkirtParamDataElement
        {
            _rootBoneName = "SkirtRoot", _childBoneName = "SkirtChild",
            _isCheckLeftLeg = true, _isCheckRightLeg = true
        });
        _controller = _object.AddComponent<SkirtController>();
    }

    [TearDown]
    public void TearDown()
    {
        UnityEngine.Object.DestroyImmediate(_object);
        UnityEngine.Object.DestroyImmediate(_data);
    }

    private static Transform Bone(string name, Transform parent, Vector3 position)
    {
        var bone = new GameObject(name).transform;
        bone.SetParent(parent, false);
        bone.localPosition = position;
        return bone;
    }

    private void AddSpring()
    {
        _container = _object.AddComponent<CySpringDataContainer>();
        var param = new CySpringParamDataElement { _boneName = _root.name, _collisionRadius = 0.03f };
        param._childElements.Add(new CySpringParamDataChildElement { _boneName = _child.name, _collisionRadius = 0.015f });
        _container.springParam = new List<CySpringParamDataElement> { param };
        _spring = _root.gameObject.AddComponent<DynamicBone>();
        _spring.m_Root = _root;
        _spring.m_Damping = 1f;
        _spring.m_Elasticity = 0f;
        _spring.m_Stiffness = 0f;
        _spring.m_Radius = 0f;
        _spring.SetupParticles();
        _container.DynamicBones.Add(_spring);
    }

    private void Initialize(bool general = true, float scale = 1f, int id = 1007)
    {
        Assert.That(_controller.Initialize(_data, id, general, scale,
            _container == null ? null : new[] { _container }), Is.True);
    }

    [Test]
    public void BindsActualBonePairsAndOnlyPresentLimbs()
    {
        Initialize();
        Assert.That(_controller.IsInitialized, Is.True);
        Assert.That(_controller.NativeWorkingArray.Length, Is.EqualTo(1));
        Assert.That(_controller.NativeWorkingArray[0].IsCheckLeftKnee, Is.True);
        Assert.That(_controller.NativeWorkingArray[0].IsCheckRightKnee, Is.False);
        Assert.That(_controller.NativeWorkingArray[0].IsCheckLeftAnkle, Is.False);
        Assert.That(_controller.SourceAsset, Is.EqualTo(_data.name));
    }

    [Test]
    public void FirstCharacterOverrideSuppressesAutomaticRadiusScaling()
    {
        _data.IsScaleCollision = true;
        _data.OverrideCollisionList.Add(new SkirtParamDataOverrideCollision { CharaId = 1007, KneeCollisionSize = 0.09f });
        _data.OverrideCollisionList.Add(new SkirtParamDataOverrideCollision { CharaId = 1007, KneeCollisionSize = 0.2f });
        Initialize(true, 1.5f);
        Assert.That(_controller.KneeColliderRadius, Is.EqualTo(0.09f));
        _controller.UpdateScale(2f);
        Assert.That(_controller.KneeColliderRadius, Is.EqualTo(0.09f));
    }

    [Test]
    public void GeneralDressUsesNativeMillimetreQuantizationOnScaleChange()
    {
        _data.IsScaleCollision = true;
        Initialize(true, 1.07f);
        Assert.That(_controller.KneeColliderRadius, Is.EqualTo(0.085f));
        _controller.UpdateScale(1.25f);
        Assert.That(_controller.KneeColliderRadius, Is.EqualTo(0.1f));
        Assert.That(_data._kneeColliderRadius, Is.EqualTo(0.08f));
    }

    [Test]
    public void CharacterSpecificDressIgnoresGeneralDressOverrideAndScaling()
    {
        _data.IsScaleCollision = true;
        _data.OverrideCollisionList.Add(new SkirtParamDataOverrideCollision { CharaId = 1007, KneeCollisionSize = 0.2f });
        Initialize(false, 2f);
        Assert.That(_controller.KneeColliderRadius, Is.EqualTo(0.08f));
    }

    [Test]
    public void LinkKeepsExistingParticleObjectsAndColliderReferences()
    {
        AddSpring();
        var particle = _spring.Particles[1];
        var collider = _object.AddComponent<DynamicBoneCollider>();
        particle.m_Colliders.Add(collider);
        Initialize();
        Assert.That(_controller.LinkedCount, Is.EqualTo(1));
        Assert.That(_spring.UpdateOwner, Is.SameAs(_controller));
        Assert.That(_spring.Particles[1], Is.SameAs(particle));
        Assert.That(particle.m_Colliders[0], Is.SameAs(collider));
        Assert.That(_controller.NativeWorkingArray[0].OffsetAngle,
            Is.EqualTo(Mathf.Atan(0.03f / 0.5f) * Mathf.Rad2Deg).Within(0.00001f));
        Assert.That(_spring.Particles[0].m_SkirtCollisionRadius, Is.EqualTo(0.03f));
        Assert.That(_spring.m_Radius, Is.Zero);
    }

    [Test]
    public void LinkedOrdinaryCollisionUsesOutgoingParentListAndAuthoredRadius()
    {
        AddSpring();
        // Configure source parameters rather than derived particle radii. Parent/child legacy
        // radii (0.01/0.001) must differ from both authored radii (0.03/0.015).
        _spring.m_Radius = 0.01f;
        _spring.m_RadiusDistrib = AnimationCurve.Linear(0f, 1f, 1f, 0.1f);
        _spring.UpdateParameters();
        var parent = _spring.Particles[0];
        var child = _spring.Particles[1];
        var parentCollider = _object.AddComponent<DynamicBoneCollider>();
        parentCollider.m_Center = new Vector3(0.1f, 0f, 0.5f);
        parentCollider.m_Radius = 0.2f;
        parentCollider.m_Height = 0f;
        parentCollider.m_Bound = DynamicBoneColliderBase.Bound.Outside;
        var childCollider = _object.AddComponent<DynamicBoneCollider>();
        childCollider.m_Center = new Vector3(0f, 0.1f, 0.5f);
        childCollider.m_Radius = 0.2f;
        childCollider.m_Height = 0f;
        childCollider.m_Bound = DynamicBoneColliderBase.Bound.Outside;
        parent.m_Colliders.Add(parentCollider);
        child.m_Colliders.Add(childCollider);
        Initialize();
        Assert.That(_spring.UpdateOwner, Is.SameAs(_controller));
        Assert.That(_controller.isActiveAndEnabled, Is.True);
        Assert.That(parent.m_SkirtCollisionRadius, Is.EqualTo(0.03f));
        Assert.That(child.m_SkirtCollisionRadius, Is.EqualTo(0.015f));
        Assert.That(parent.m_Radius, Is.EqualTo(0.01f).Within(0.000001f));
        Assert.That(child.m_Radius, Is.EqualTo(0.001f).Within(0.000001f));

        // Isolate ordinary collision from the knee constraint, editor deltaTime and transform
        // application. Initialize assigns the real owner needed by the nativeSkirtEdge branch.
        _spring.ClearSkirtConstraint();
        var updateParticles2 = typeof(DynamicBone).GetMethod("UpdateParticles2",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.That(updateParticles2, Is.Not.Null);
        updateParticles2.Invoke(_spring, new object[] { 1f });

        // OutsideSphere projects to x = 0.1 - (0.2 + 0.03), then UpdateParticles2 restores
        // length 0.5. The child sphere overlaps even after this projection: using both lists
        // would also change y, while using only the child list would leave x at zero.
        Vector3 expected = new Vector3(-0.13f, 0f, 0.5f).normalized * 0.5f;
        Assert.That(child.m_isCollide, Is.True);
        Assert.That(Vector3.Distance(child.m_Position, expected), Is.LessThan(0.00001f));
        Assert.That(parent.m_Position, Is.EqualTo(Vector3.zero));
        Assert.That(Vector3.Distance(parent.m_Position, child.m_Position), Is.EqualTo(0.5f).Within(0.00001f));
        Assert.That(child.m_PrevPosition, Is.EqualTo(new Vector3(0f, 0f, 0.5f)));
    }

    [Test]
    public void UnlinkedOrdinaryCollisionKeepsLegacyParticleOwnership()
    {
        AddSpring();
        _spring.m_Radius = 0.01f;
        _spring.m_RadiusDistrib = AnimationCurve.Linear(0f, 1f, 1f, 0.1f);
        _spring.UpdateParameters();
        var parent = _spring.Particles[0];
        var child = _spring.Particles[1];
        var parentCollider = _object.AddComponent<DynamicBoneCollider>();
        parentCollider.m_Center = new Vector3(0.1f, 0f, 0.5f);
        parentCollider.m_Radius = 0.2f;
        parentCollider.m_Height = 0f;
        parentCollider.m_Bound = DynamicBoneColliderBase.Bound.Outside;
        var childCollider = _object.AddComponent<DynamicBoneCollider>();
        childCollider.m_Center = new Vector3(0f, 0.1f, 0.5f);
        childCollider.m_Radius = 0.2f;
        childCollider.m_Height = 0f;
        childCollider.m_Bound = DynamicBoneColliderBase.Bound.Outside;
        parent.m_Colliders.Add(parentCollider);
        child.m_Colliders.Add(childCollider);
        Assert.That(_spring.UpdateOwner, Is.Null);
        Assert.That(parent.m_Radius, Is.EqualTo(0.01f).Within(0.000001f));
        Assert.That(child.m_Radius, Is.EqualTo(0.001f).Within(0.000001f));

        var updateParticles2 = typeof(DynamicBone).GetMethod("UpdateParticles2",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.That(updateParticles2, Is.Not.Null);
        updateParticles2.Invoke(_spring, new object[] { 1f });

        // Legacy ownership projects against the child's sphere with radius 0.001:
        // y = 0.1 - (0.2 + 0.001), followed by length correction. The overlapping parent
        // sphere would change x if visited, so an ignored or merged child list cannot pass.
        Vector3 expected = new Vector3(0f, -0.101f, 0.5f).normalized * 0.5f;
        Assert.That(child.m_isCollide, Is.True);
        Assert.That(Vector3.Distance(child.m_Position, expected), Is.LessThan(0.00001f));
        Assert.That(parent.m_Position, Is.EqualTo(Vector3.zero));
        Assert.That(Vector3.Distance(parent.m_Position, child.m_Position), Is.EqualTo(0.5f).Within(0.00001f));
        Assert.That(child.m_PrevPosition, Is.EqualTo(new Vector3(0f, 0f, 0.5f)));
    }

    [Test]
    public void NonMatchingFirstChildDoesNotTakeSpringOwnership()
    {
        AddSpring();
        _container.springParam[0]._childElements[0]._boneName = "OtherChild";
        Initialize();
        Assert.That(_controller.LinkedCount, Is.Zero);
        Assert.That(_spring.UpdateOwner, Is.Null);
    }

    [Test]
    public void UnlinkedCorrectionUsesCurrentKneeAndDoesNotAccumulate()
    {
        Initialize();
        _controller.PrepareFrame(1);
        _controller.SolveFrame(1, 1f / 60f);
        float evaluation = _controller.NativeWorkingArray[0].Evaluation;
        Quaternion rotation = _root.localRotation;
        Assert.That(evaluation, Is.GreaterThan(0f));
        Assert.That(Quaternion.Angle(rotation, Quaternion.AngleAxis(evaluation, Vector3.left)), Is.LessThan(0.001f));
        _controller.SolveFrame(1, 1f / 60f);
        Assert.That(_root.localRotation, Is.EqualTo(rotation));
        _controller.PrepareFrame(2);
        _controller.SolveFrame(2, 1f / 60f);
        Assert.That(Quaternion.Angle(_root.localRotation, rotation), Is.LessThan(0.001f));
    }

    [Test]
    public void LinkedConstraintMovesParticleWithoutDirectRootCorrection()
    {
        AddSpring();
        Initialize();
        Vector3 before = _spring.Particles[1].m_Position;
        _controller.PrepareFrame(1);
        _controller.SolveFrame(1, 1f / 60f);
        Assert.That(_controller.NativeWorkingArray[0].Evaluation, Is.GreaterThan(0f));
        Assert.That(Vector3.Distance(before, _spring.Particles[1].m_Position), Is.GreaterThan(0.01f));
        Assert.That(Vector3.Distance(_spring.Particles[0].m_Position, _spring.Particles[1].m_Position), Is.EqualTo(0.5f).Within(0.00001f));
        Vector3 once = _spring.Particles[1].m_Position;
        _controller.SolveFrame(1, 1f / 60f);
        Assert.That(_spring.Particles[1].m_Position, Is.EqualTo(once));
    }

    [Test]
    public void ResetReconcilesParticlesWithRestoredPose()
    {
        AddSpring();
        Initialize();
        _controller.PrepareFrame(1);
        _controller.SolveFrame(1, 1f / 60f);
        _controller.ResetSimulation();
        Assert.That(Quaternion.Angle(_root.localRotation, Quaternion.identity), Is.LessThan(0.001f));
        Assert.That(Vector3.Distance(_spring.Particles[1].m_Position, _child.position), Is.LessThan(0.00001f));
        Assert.That(_spring.Particles[1].m_PrevPosition, Is.EqualTo(_spring.Particles[1].m_Position));
    }

    [Test]
    public void DisableAndReenableDoNotRunTwiceOrRetainOldCorrection()
    {
        Initialize();
        _controller.SetPhysicsEnabled(false);
        _controller.PrepareFrame(1);
        _controller.SolveFrame(1, 1f / 60f);
        Assert.That(_root.localRotation, Is.EqualTo(Quaternion.identity));
        _controller.SetPhysicsEnabled(true);
        _controller.PrepareFrame(2);
        _controller.SolveFrame(2, 1f / 60f);
        Assert.That(Quaternion.Angle(_root.localRotation, Quaternion.identity), Is.GreaterThan(1f));
    }

    [Test]
    public void ReinitializationReleasesOldOwnerAndHelper()
    {
        AddSpring();
        Initialize();
        Initialize();
        Assert.That(_controller.LinkedCount, Is.EqualTo(1));
        Assert.That(_object.GetComponents<SkirtSpringUpdate>().Length, Is.EqualTo(1));
        // EditMode AddComponent does not guarantee Unity invoked OnDestroy for a never-updated
        // behaviour. The owning character calls this explicit disposal path before destruction.
        _controller.Dispose();
        UnityEngine.Object.DestroyImmediate(_controller);
        Assert.That(_spring.UpdateOwner, Is.Null);
        Assert.That(_spring.Particles[0].m_SkirtCollisionRadius, Is.EqualTo(-1f));
    }

    [Test]
    public void MissingCenterIsReportedWithoutPartialOwnership()
    {
        AddSpring();
        _data._centerBoneName = "MissingHip";
        LogAssert.Expect(LogType.Warning, "[Skirt] Missing center bone 'MissingHip' for Synthetic skirt data.");
        Assert.That(_controller.Initialize(_data, 1, true, 1f, new[] { _container }), Is.False);
        Assert.That(_spring.UpdateOwner, Is.Null);
    }

    [Test]
    public void EmptyOrUnresolvedPairsRemainSafe()
    {
        _data._skirtBone[0]._childBoneName = "MissingChild";
        Initialize();
        _controller.PrepareFrame(1);
        Assert.DoesNotThrow(() => _controller.SolveFrame(1, 1f / 60f));
    }

    [Test]
    public void BindsOnlyTheSurvivingBodySkeletonWhenDuplicateRootsExist()
    {
        var bodyRoot = Bone("Position", _object.transform, Vector3.zero);
        _center.SetParent(bodyRoot, false);
        var duplicate = Bone("HeadPosition", _object.transform, Vector3.zero);
        var doomedHip = Bone("Hip", duplicate, Vector3.zero);
        Assert.That(_controller.Initialize(_data, 1, true, 1f, null, null, bodyRoot), Is.True);
        UnityEngine.Object.DestroyImmediate(duplicate.gameObject);
        _controller.PrepareFrame(1);
        Assert.DoesNotThrow(() => _controller.SolveFrame(1, 1f / 60f));
        Assert.That(_controller.NativeWorkingArray[0].Evaluation, Is.GreaterThan(0f));
    }

    [Test]
    public void FindsDirectChildBeforeMatchingGrandchild()
    {
        var nested = Bone("Other", _object.transform, Vector3.zero);
        Bone("Target", nested, Vector3.zero);
        var direct = Bone("Target", _object.transform, Vector3.zero);
        Assert.That(SkirtController.FindBone(_object.transform, "Target"), Is.SameAs(direct));
    }

    [Test]
    public void SchedulerPhasesBracketAnimationAndFormation()
    {
        var early = (DefaultExecutionOrder)Attribute.GetCustomAttribute(typeof(SkirtSpringUpdate), typeof(DefaultExecutionOrder));
        var late = (DefaultExecutionOrder)Attribute.GetCustomAttribute(typeof(SkirtController), typeof(DefaultExecutionOrder));
        Assert.That(early.order, Is.LessThan(0));
        Assert.That(late.order, Is.GreaterThan(0));
        var earlyScript = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.MonoScript>("Assets/Scripts/umamusume/Gallop/SkirtSpringUpdate.cs");
        var lateScript = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.MonoScript>("Assets/Scripts/umamusume/Gallop/SkirtController.cs");
        Assert.That(UnityEditor.MonoImporter.GetExecutionOrder(earlyScript), Is.LessThan(0));
        Assert.That(UnityEditor.MonoImporter.GetExecutionOrder(lateScript), Is.GreaterThan(0));
    }
}
