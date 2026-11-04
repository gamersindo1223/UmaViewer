using System.Collections.Generic;
using Gallop;
using NUnit.Framework;
using UnityEngine;

public class CySpringColliderTests
{
    private GameObject _root;
    private Transform _bone;
    private CySpringDataContainer _container;

    [SetUp]
    public void SetUp()
    {
        _root = new GameObject("Capsule conversion test");
        _bone = new GameObject("Owning bone").transform;
        _bone.SetParent(_root.transform, false);
        _container = _root.AddComponent<CySpringDataContainer>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_root);
    }

    private DynamicBoneCollider Build(Vector3 first, Vector3 second, float radius)
    {
        var authored = new CySpringCollisionData
        {
            _collisionName = "Test capsule", _targetObjectName = _bone.name,
            _type = CySpringCollisionData.CollisionType.Capsule,
            _offset = first, _offset2 = second, _radius = radius
        };
        _container.collisionParam = new List<CySpringCollisionData> { authored };
        var colliders = _container.InitiallizeCollider(new Dictionary<string, Transform> { { _bone.name, _bone } });
        return colliders[authored._collisionName].GetComponent<DynamicBoneCollider>();
    }

    private void AssertEndpoints(DynamicBoneCollider capsule, Vector3 first, Vector3 second)
    {
        Assert.That(capsule.m_Direction, Is.EqualTo(DynamicBoneColliderBase.Direction.Z));
        float half = Mathf.Max(0f, capsule.m_Height * 0.5f - capsule.m_Radius);
        Vector3 a = capsule.transform.TransformPoint(capsule.m_Center - Vector3.forward * half);
        Vector3 b = capsule.transform.TransformPoint(capsule.m_Center + Vector3.forward * half);
        Assert.That(Vector3.Distance(a, _bone.TransformPoint(first)), Is.LessThan(0.00001f));
        Assert.That(Vector3.Distance(b, _bone.TransformPoint(second)), Is.LessThan(0.00001f));
        Assert.That(capsule.m_Height, Is.EqualTo(Vector3.Distance(first, second) + 2f * capsule.m_Radius).Within(0.000001f));
    }

    [Test]
    public void CapsuleUsesEndpointDifferenceNotTranslatedSecondOffset()
    {
        var first = new Vector3(-0.023f, 0.066f, -0.01f);
        var second = new Vector3(0f, 0.295f, 0.004f);
        // Non-collinear offsets from the observed thigh/skirt collision record.
        AssertEndpoints(Build(first, second, 0.051f), first, second);
    }

    [TestCase(1f)]
    [TestCase(0.875f)]
    [TestCase(1.25f)]
    public void CapsuleEndpointsFollowTranslatedRotatedScaledOwningBone(float scale)
    {
        _root.transform.SetPositionAndRotation(new Vector3(3f, 4f, -2f), Quaternion.Euler(20f, 45f, 15f));
        _bone.localPosition = new Vector3(0.2f, -0.4f, 0.7f);
        _bone.localRotation = Quaternion.Euler(35f, -25f, 10f);
        _bone.localScale = Vector3.one * scale;
        var first = new Vector3(0.1f, 0.03f, -0.2f);
        var second = new Vector3(-0.07f, 0.35f, 0.1f);
        AssertEndpoints(Build(first, second, 0.07f), first, second);
    }

    [Test]
    public void CapsuleEndpointsRemainCorrectUnderNonuniformParentScale()
    {
        _bone.localScale = new Vector3(0.8f, 1.3f, 1.1f);
        var first = new Vector3(0.1f, -0.1f, 0.03f);
        var second = new Vector3(-0.15f, 0.2f, 0.1f);
        AssertEndpoints(Build(first, second, 0.05f), first, second);
        // This verifies endpoint conversion, not ellipsoidal collision-radius support.
    }

    [Test]
    public void ShortCapsuleDoesNotCollapseIntoSphere()
    {
        Vector3 first = new Vector3(0f, 0.02f, 0f);
        Vector3 second = new Vector3(0f, 0.05f, 0f);
        var capsule = Build(first, second, 0.1f);
        Assert.That(capsule.m_Height * 0.5f - capsule.m_Radius, Is.GreaterThan(0f));
        AssertEndpoints(capsule, first, second);
    }

    [Test]
    public void CoincidentEndpointsProduceFiniteSphereAtAuthoredPosition()
    {
        var position = new Vector3(0.1f, 0.2f, -0.3f);
        var capsule = Build(position, position, 0.05f);
        AssertEndpoints(capsule, position, position);
        Assert.That(capsule.transform.localRotation, Is.EqualTo(Quaternion.identity));
    }

    [Test]
    public void ReversedEndpointsReverseAxisWithoutMovingCenter()
    {
        Vector3 first = new Vector3(0.1f, 0.35f, 0f);
        Vector3 second = new Vector3(-0.02f, 0.03f, 0.01f);
        AssertEndpoints(Build(first, second, 0.07f), first, second);
    }

    [Test]
    public void CollisionCoversTheAuthoredEndCap()
    {
        Vector3 first = Vector3.zero;
        Vector3 second = Vector3.up * 0.32f;
        var capsule = Build(first, second, 0.07f);
        Vector3 particle = second + Vector3.up * (capsule.m_Radius * 0.75f);
        Assert.That(capsule.Collide(ref particle, 0f), Is.True);
        Assert.That(Vector3.Distance(particle, second), Is.EqualTo(capsule.m_Radius).Within(0.00001f));
    }
}
