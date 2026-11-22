using Gallop.Live;
using NUnit.Framework;
using UnityEngine;

public class BillboardControllerTests
{
    private GameObject _card;
    private GameObject _camera;
    private BillboardController _billboard;

    [SetUp]
    public void SetUp()
    {
        _card = new GameObject("Test billboard");
        _camera = new GameObject("Test camera");
        _billboard = _card.AddComponent<BillboardController>();
        _billboard.Initialize(_camera.transform);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_card);
        Object.DestroyImmediate(_camera);
    }

    [Test]
    public void DefaultFacesCameraInsteadOfAwayFromIt()
    {
        _camera.transform.position = new Vector3(0f, 3f, -10f);
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(Vector3.Dot(_card.transform.forward, Vector3.back), Is.GreaterThan(0.9999f));
        Assert.That(Vector3.Distance(_card.transform.up, Vector3.up), Is.LessThan(0.0001f));
    }

    [Test]
    public void DefaultPreservesObjectUpRatherThanCameraRoll()
    {
        _card.transform.rotation = Quaternion.Euler(20f, 10f, 30f);
        _camera.transform.position = new Vector3(8f, 6f, -9f);
        _camera.transform.rotation = Quaternion.Euler(15f, 180f, 80f);
        Vector3 up = _card.transform.up;
        Vector3 delta = _camera.transform.position - _card.transform.position;
        Vector3 expectedForward = (delta - Vector3.Dot(delta, up) * up).normalized;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(Vector3.Distance(_card.transform.up, up), Is.LessThan(0.0001f));
        Assert.That(Vector3.Distance(_card.transform.forward, expectedForward), Is.LessThan(0.0001f));
    }

    [Test]
    public void FixHorizonUsesOnlyTheProjectedTargetYaw()
    {
        _billboard.rotationType = BillboardController.RotationType.FixHorizon;
        _card.transform.rotation = Quaternion.Euler(20f, 10f, 30f);
        _camera.transform.position = new Vector3(8f, 6f, -9f);
        Vector3 up = _card.transform.up;
        Vector3 delta = _camera.transform.position;
        var projected = Quaternion.LookRotation(delta - Vector3.Dot(delta, up) * up, up);
        var expected = Quaternion.Euler(0f, projected.eulerAngles.y, 0f);
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(Quaternion.Angle(_card.transform.rotation, expected), Is.LessThan(0.05f));
    }

    [Test]
    public void AlwaysCameraLooksAtCameraPositionWithoutCopyingCameraRoll()
    {
        // October0x4D5F74A..0x4D5F75F calls Transform.LookAt(target), not get_rotation.
        _billboard.rotationType = BillboardController.RotationType.AlwaysCamera;
        _camera.transform.position = new Vector3(8f, 6f, -9f);
        _camera.transform.rotation = Quaternion.Euler(21f, 32f, 43f);
        var expected = Quaternion.LookRotation(_camera.transform.position - _card.transform.position, Vector3.up);
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(Quaternion.Angle(_card.transform.rotation, expected), Is.LessThan(0.05f));
    }

    [TestCase(BillboardController.RotationType.Default)]
    [TestCase(BillboardController.RotationType.FixHorizon)]
    [TestCase(BillboardController.RotationType.AlwaysCamera)]
    public void NativeInverseForwardIsSerializedAndReversesFacing(BillboardController.RotationType type)
    {
        // dump.cs TypeDefIndex28108 +0x2C; October0x4D5F382 negates the facing
        // delta, while AlwaysCamera uses a local Y180 after LookAt at0x4D5F792.
        var field = typeof(BillboardController).GetField("_isInversedForward",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, "Native serialized _isInversedForward must survive bundle import.");
        Assert.That(System.Attribute.IsDefined(field, typeof(SerializeField)), Is.True);
        field.SetValue(_billboard, true);
        _billboard.rotationType = type;
        _camera.transform.position = Vector3.back * 10f;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(Vector3.Dot(_card.transform.forward, Vector3.forward), Is.GreaterThan(0.9999f));
    }

    [Test]
    public void InitializeWithoutCameraRetainsNativeDisabledGate()
    {
        // October Initialize0x4D5F824 sets _isEnabled = targetCameraTransform != null.
        _billboard.Initialize(null);
        _camera.transform.position = Vector3.back * 10f;
        var before = _card.transform.rotation;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(_card.transform.rotation, Is.EqualTo(before));
    }

    [TestCase(BillboardController.RotationType.Default)]
    [TestCase(BillboardController.RotationType.FixHorizon)]
    [TestCase(BillboardController.RotationType.AlwaysCamera)]
    public void NativeDistanceGateRetainsRotationForNearCamera(BillboardController.RotationType type)
    {
        _billboard.rotationType = type;
        _card.transform.rotation = Quaternion.Euler(0f, 50f, 0f);
        var before = _card.transform.rotation;
        _camera.transform.position = Vector3.back * 0.5f;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(_card.transform.rotation, Is.EqualTo(before));
    }

    [Test]
    public void DegenerateProjectionDoesNotRotate()
    {
        _card.transform.rotation = Quaternion.Euler(0f, 50f, 0f);
        var before = _card.transform.rotation;
        _camera.transform.position = Vector3.up * 10f;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(_card.transform.rotation, Is.EqualTo(before));
    }

    [Test]
    public void SubThresholdChangeDoesNotRewriteRotation()
    {
        _camera.transform.position = Quaternion.Euler(0f, 0.05f, 0f) * Vector3.forward * 10f;
        var before = _card.transform.rotation;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(_card.transform.rotation, Is.EqualTo(before));
    }

    [Test]
    public void DisabledBillboardDoesNotOverrideAuthoredRotation()
    {
        _billboard.enabled = false;
        _camera.transform.position = Vector3.back * 10f;
        var before = _card.transform.rotation;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(_card.transform.rotation, Is.EqualTo(before));
    }

    [Test]
    public void UnknownModeDoesNotFallBackToDefault()
    {
        _billboard.rotationType = (BillboardController.RotationType)3;
        _camera.transform.position = Vector3.back * 10f;
        var before = _card.transform.rotation;
        _billboard.AlterLateUpdate(_camera.transform);
        Assert.That(_card.transform.rotation, Is.EqualTo(before));
    }
}
