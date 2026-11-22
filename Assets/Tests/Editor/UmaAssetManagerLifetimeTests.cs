using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class UmaAssetManagerLifetimeTests
{
    UmaAssetManager saved;
    GameObject ownerRoot, otherRoot;

    [SetUp]
    public void Setup()
    {
        saved = UmaAssetManager.instance;
        ownerRoot = new GameObject("inactive asset owner"); ownerRoot.SetActive(false);
        otherRoot = new GameObject("inactive duplicate"); otherRoot.SetActive(false);
    }

    [TearDown]
    public void Cleanup()
    {
        Object.DestroyImmediate(otherRoot); Object.DestroyImmediate(ownerRoot);
        UmaAssetManager.instance = saved;
    }

    [Test]
    public void DestroyingTheOwnerReleasesStaticOwnership()
    {
        var owner = ownerRoot.AddComponent<UmaAssetManager>(); UmaAssetManager.instance = owner;
        typeof(UmaAssetManager).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(owner, null);
        Assert.That(ReferenceEquals(UmaAssetManager.instance, null), Is.True);
        Assert.That(UmaAssetManager.LoadCoroutine, Is.Null);
    }

    [Test]
    public void DestroyingADuplicateCannotReleaseTheRealOwner()
    {
        var owner = ownerRoot.AddComponent<UmaAssetManager>(); UmaAssetManager.instance = owner;
        var other = otherRoot.AddComponent<UmaAssetManager>();
        typeof(UmaAssetManager).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(other, null);
        Assert.That(UmaAssetManager.instance, Is.SameAs(owner));
    }
}
