using System;
using System.Collections.Generic;
using Gallop.Live.ShaderParam;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// Unity Test Framework 1.1.33 CompositeWorkItem.RunChildren completes each child (including
// teardown) before the next; com.unity.ext.nunit 1.0.6 has no NonParallelizable attribute.
// Keep shader-global isolation in the existing scopes/finally/TearDown, not an unavailable marker.
public sealed class LiveShaderGlobalScopeTests
{
    private readonly List<LiveShaderGlobalScope> scopes = new List<LiveShaderGlobalScope>();
    private readonly List<GameObject> objects = new List<GameObject>();
    private ShaderParamTestStore store;
    [SetUp] public void Setup() { store = new ShaderParamTestStore(); }
    [TearDown] public void Cleanup()
    {
        for (int i = scopes.Count - 1; i >= 0; i--) scopes[i].Dispose();
        scopes.Clear();
        foreach (var obj in objects) if (obj != null) Object.DestroyImmediate(obj);
        objects.Clear();
    }
    private LiveShaderGlobalScope Scope()
    { var scope = new LiveShaderGlobalScope(store); scopes.Add(scope); return scope; }
    private ShaderParamController Controller(string name, float value)
    {
        var obj = new GameObject("Shader global producer"); obj.SetActive(false); objects.Add(obj);
        var c = obj.AddComponent<ShaderParamController>();
        c.m_ShaderParamFloat = new[] { new ShaderParamFloat(name) { Param = value } };
        return c;
    }
    private static int Id(string name) => Shader.PropertyToID(name);

    [Test]
    public void AcquisitionIsReadOnlyAndRestoresPreStartFractionalBaseline()
    {
        int id = Id("_LeaseAcquire"); store.Scalars[id] = .375f;
        var c = Controller("_LeaseAcquire", 4); var scope = Scope();
        scope.Register(c); scope.Register(c);
        Assert.That(scope.RegisteredControllerCount, Is.EqualTo(1)); Assert.That(store.Writes, Is.Empty);
        Assert.That(c.HasStarted, Is.False); c.StartParameters();
        Assert.That(store.GetFloat(id), Is.EqualTo(4)); scope.Dispose();
        Assert.That(store.GetFloat(id), Is.EqualTo(.375f)); Assert.That(c.IsLiveRegistered, Is.False);
        store.Writes.Clear(); c.m_ShaderParamFloat[0].Param = 9; c.UpdateParameters();
        c.m_ShaderParamFloat[0].Apply();
        Assert.That(store.Writes, Is.Empty, "Retired producers cannot fall back to raw non-live publication.");
    }

    [Test]
    public void UnregisterRestoresSurvivingControllerAndRejectsStartedReRegistration()
    {
        int id = Id("_LeaseTwo"); store.Scalars[id] = 8;
        var a = Controller("_LeaseTwo", 1); var b = Controller("_LeaseTwo", 2); var scope = Scope();
        scope.Register(a); scope.Register(b); a.StartParameters(); b.StartParameters();
        Assert.That(scope.Unregister(b), Is.True); Assert.That(store.GetFloat(id), Is.EqualTo(1));
        store.Writes.Clear(); Assert.That(scope.Unregister(b), Is.False); b.UpdateParameters();
        Assert.That(store.Writes, Is.Empty); Assert.Throws<InvalidOperationException>(() => scope.Register(b));
        scope.Dispose(); Assert.That(store.GetFloat(id), Is.EqualTo(8));
    }

    [Test]
    public void DestroyedExactControllerReleasesItsContributionWithoutWaitingForScope()
    {
        int id = Id("_LeaseDestroyed"); store.Scalars[id] = 9;
        var c = Controller("_LeaseDestroyed", 2); var scope = Scope(); scope.Register(c);
        // Unity sends OnDestroy only to objects that were active at least once.
        c.gameObject.SetActive(true); c.gameObject.SetActive(false); c.StartParameters();
        Object.DestroyImmediate(c.gameObject);
        Assert.That(scope.RegisteredControllerCount, Is.Zero); Assert.That(store.GetFloat(id), Is.EqualTo(9));
        scope.Dispose();
    }

    [Test]
    public void DuplicateNamesAndCrossFloatIntWritersFollowPublicationNotRegistrationOrder()
    {
        int id = Id("_LeaseScalar"); store.Scalars[id] = .625f;
        var scope = Scope(); var a = scope.CreateWriter(); var b = scope.CreateWriter();
        a.CaptureFloat(id); b.CaptureInt(id);
        a.SetFloat(id, 1.25f); b.SetInt(id, 2); a.SetFloat(id, 3.75f);
        a.Dispose(); Assert.That(store.GetFloat(id), Is.EqualTo(2), "Latest surviving writer is b.");
        b.Dispose(); Assert.That(store.GetFloat(id), Is.EqualTo(.625f), "Int cleanup must not truncate the original float.");
    }

    [Test]
    public void RemovingOlderWriterDoesNotReapplyItOrRestoreStaleValue()
    {
        int id = Id("_LeaseRemoveOld"); store.Scalars[id] = 11;
        var scope = Scope(); var a = scope.CreateWriter(); var b = scope.CreateWriter();
        a.SetFloat(id, 1); b.SetFloat(id, 2); store.Writes.Clear();
        a.Dispose(); Assert.That(store.Writes, Is.Empty); Assert.That(store.GetFloat(id), Is.EqualTo(2));
        b.Dispose(); Assert.That(store.GetFloat(id), Is.EqualTo(11));
    }

    [Test]
    public void EqualValuedWritesStillCarryProducerIdentityAcrossOverlappingScopes()
    {
        int id = Id("_LeaseIdentity"); store.Scalars[id] = 5;
        var first = Scope(); var second = Scope(); var a = first.CreateWriter(); var b = second.CreateWriter();
        a.SetFloat(id, 7); b.SetInt(id, 7); store.Writes.Clear();
        first.Dispose(); Assert.That(store.Writes, Is.Empty, "Same value from surviving b is still its write.");
        Assert.That(store.GetFloat(id), Is.EqualTo(7)); second.Dispose(); Assert.That(store.GetFloat(id), Is.EqualTo(5));
    }

    [Test]
    public void DisposingScopeRemovesAllItsWritersAtomicallyPerAddress()
    {
        int id = Id("_LeaseAtomic"); store.Scalars[id] = 6;
        var scope = Scope(); scope.CreateWriter().SetFloat(id, 1); scope.CreateWriter().SetInt(id, 2);
        store.Writes.Clear(); scope.Dispose();
        Assert.That(store.Writes.Count, Is.EqualTo(1), "Do not transiently republish an already stopped sibling.");
        Assert.That(store.GetFloat(id), Is.EqualTo(6));
    }

    [Test]
    public void ObservedRawForeignWriterIsNeverClobberedByUnregisterOrDispose()
    {
        int id = Id("_LeaseForeign"); store.Scalars[id] = 3;
        var c = Controller("_LeaseForeign", 5); var scope = Scope(); scope.Register(c); c.StartParameters();
        store.Scalars[id] = 19.5f; store.Writes.Clear();
        scope.Unregister(c); scope.Dispose();
        Assert.That(store.GetFloat(id), Is.EqualTo(19.5f)); Assert.That(store.Writes, Is.Empty);
    }

    [Test]
    public void ForeignWriteCreatesBarrierBeforeLaterOwnedPublication()
    {
        int id = Id("_LeaseBarrier"); store.Scalars[id] = 3;
        var scope = Scope(); var older = scope.CreateWriter(); var newer = scope.CreateWriter();
        older.SetFloat(id, 5); store.Scalars[id] = 19.5f;
        newer.SetFloat(id, 8); newer.Dispose();
        Assert.That(store.GetFloat(id), Is.EqualTo(19.5f), "Do not resurrect older=5 across a foreign write.");
        store.Writes.Clear(); older.Dispose(); scope.Dispose(); Assert.That(store.Writes, Is.Empty);
    }

    [Test]
    public void ScalarAndVectorTransportAreTypedAndOnlyOwnedAddressesAreRestored()
    {
        int scalar = Id("_LeaseTypedF"), vector = Id("_LeaseTypedV"), unrelated = Id("_LeaseUntouched");
        var before = new Vector4(.1f, .2f, .3f, .4f); store.Scalars[scalar] = .875f; store.Vectors[vector] = before; store.Scalars[unrelated] = 13;
        var scope = Scope(); var writer = scope.CreateWriter(); writer.CaptureFloat(unrelated);
        writer.SetInt(scalar, 6); writer.SetVector(vector, new Vector4(3, 5, 7, 9));
        scope.Dispose();
        Assert.That(store.GetFloat(scalar), Is.EqualTo(.875f)); Assert.That(store.GetVector(vector), Is.EqualTo(before));
        Assert.That(store.GetFloat(unrelated), Is.EqualTo(13)); Assert.That(store.Writes.Exists(x => x.Id == unrelated), Is.False);
    }

    [Test]
    public void VectorCleanupUsesExactValueNotNativeApproximatePublicationGate()
    {
        int id = Id("_LeaseVectorForeign"); var scope = Scope(); var writer = scope.CreateWriter();
        writer.SetVector(id, Vector4.zero);
        var tinyForeign = new Vector4(.000001f, 0, 0, 0); store.Vectors[id] = tinyForeign; store.Writes.Clear();
        scope.Dispose(); Assert.That(store.Writes, Is.Empty); Assert.That(store.GetVector(id).Equals(tinyForeign), Is.True);
    }

    [Test]
    public void IndexedArrayAndScalarAliasShareOneOrderedLease()
    {
        int id = Id("_LeaseArray0"); store.Scalars[id] = .125f;
        var obj = new GameObject("Indexed producer"); obj.SetActive(false); objects.Add(obj);
        var a = obj.AddComponent<ShaderParamController>();
        a.m_ShaderParamFloatArray = new[] { new ShaderParamFloatArray { Name = "_LeaseArray", Params = new[] { 1f } } };
        var b = Controller("_LeaseArray0", 2); var scope = Scope(); scope.Register(a); scope.Register(b);
        a.StartParameters(); b.StartParameters(); scope.Unregister(a);
        Assert.That(store.GetFloat(id), Is.EqualTo(2)); scope.Dispose(); Assert.That(store.GetFloat(id), Is.EqualTo(.125f));
    }

    [Test]
    public void EffectTimeScaleUsesNativeExplicitPauseOperationsAndRestoresViewerBaseline()
    {
        int id = Id("_GlobalTimeScale"), scroll = Id("_EnableScrollAppTime"); store.Scalars[id] = .42f; store.Scalars[scroll] = .33f;
        var scope = Scope(); Assert.That(store.Writes, Is.Empty);
        Assert.Throws<InvalidOperationException>(() => scope.SetEffectTimeScale(true));
        scope.InitializeEffectTimeScale(); Assert.That(store.GetFloat(id), Is.EqualTo(1));
        scope.InitializeEffectTimeScale(); Assert.That(store.Writes.Count, Is.EqualTo(1));
        scope.SetEffectTimeScale(true); Assert.That(store.GetFloat(id), Is.Zero);
        scope.SetEffectTimeScale(true); Assert.That(store.Writes.Count, Is.EqualTo(3), "Native repeated pause still writes.");
        scope.SetEffectTimeScale(false); Assert.That(store.GetFloat(id), Is.EqualTo(1));
        Assert.That(store.GetFloat(scroll), Is.EqualTo(.33f)); Assert.That(store.Writes.Exists(x => x.Id == scroll), Is.False);
        scope.Dispose(); Assert.That(store.GetFloat(id), Is.EqualTo(.42f));
        Assert.Throws<ObjectDisposedException>(() => scope.SetEffectTimeScale(false));
    }

    [Test]
    public void ControllerCannotBeOwnedByTwoScopes()
    {
        var c = Controller("_LeaseOneOwner", 1); var first = Scope(); var second = Scope();
        first.Register(c); Assert.Throws<InvalidOperationException>(() => second.Register(c));
        Assert.That(second.RegisteredControllerCount, Is.Zero); Assert.That(store.Writes, Is.Empty);
        c.StartParameters(); second.Dispose(); Assert.That(store.GetFloat(Id("_LeaseOneOwner")), Is.EqualTo(1));
    }

    [Test]
    public void RegisteredInstanceCannotShareStartedOrForeignOwnedElement()
    {
        var a = Controller("_LeaseSharedElement", 1); var b = Controller("_LeaseSharedElement", 2);
        b.m_ShaderParamFloat = a.m_ShaderParamFloat;
        var first = Scope(); var second = Scope(); first.Register(a);
        Assert.Throws<InvalidOperationException>(() => second.Register(b));
        Assert.That(second.RegisteredControllerCount, Is.Zero); Assert.That(store.Writes, Is.Empty);
    }

    [Test]
    public void ExplicitUnscopedElementStartPreventsTooLateBaselineCapture()
    {
        string name = "_UmaViewerShaderParamLateCaptureContract"; float baseline = Shader.GetGlobalFloat(name);
        var c = Controller(name, 3); var scope = Scope();
        try
        {
            c.m_ShaderParamFloat[0].Start();
            Assert.Throws<InvalidOperationException>(() => scope.Register(c));
            Assert.That(scope.RegisteredControllerCount, Is.Zero); Assert.That(store.Writes, Is.Empty);
        }
        finally { Shader.SetGlobalFloat(name, baseline); }
    }

    [Test]
    public void DisableAndEnableDoesNotRepeatStartOnlyPublication()
    {
        var c = Controller("_LeaseEnable", 4); c.m_ShaderParamFloat[0].StartOnly = true;
        var scope = Scope(); scope.Register(c); c.StartParameters(); store.Writes.Clear();
        c.gameObject.SetActive(true); c.gameObject.SetActive(false);
        c.StartParameters(); c.UpdateParameters();
        Assert.That(store.Writes, Is.Empty); Assert.That(c.IsLiveRegistered, Is.True);
    }

    [Test]
    public void NeverPublishedAcquisitionsDoNotWriteDuringDisposal()
    {
        var c = Controller("_LeaseNotStarted", 12); var scope = Scope(); scope.Register(c);
        scope.Dispose(); Assert.That(store.Writes, Is.Empty);
    }

    [Test]
    public void NonLiveControllerRetainsDirectUnityGlobalCompatibilityAndNoAutomaticRestore()
    {
        string name = "_UmaViewerShaderParamNonLiveContract"; int id = Id(name); float original = Shader.GetGlobalFloat(id);
        var c = Controller(name, .75f);
        try
        {
            c.StartParameters(); Assert.That(Shader.GetGlobalFloat(id), Is.EqualTo(.75f));
            c.m_ShaderParamFloat[0].Param = 1.5f; c.UpdateParameters();
            Assert.That(Shader.GetGlobalFloat(id), Is.EqualTo(1.5f));
            Object.DestroyImmediate(c.gameObject);
            Assert.That(Shader.GetGlobalFloat(id), Is.EqualTo(1.5f), "Restoration is live-only opt-in, not a global behavior change.");
        }
        finally { Shader.SetGlobalFloat(id, original); }
    }

    [Test]
    public void UnityStoreMixedIntFloatRestorationRetainsFractionalNativeBaseline()
    {
        string name = "_UmaViewerShaderParamMixedStoreContract"; float original = Shader.GetGlobalFloat(name);
        try
        {
            Shader.SetGlobalFloat(name, .375f);
            using (var scope = new LiveShaderGlobalScope())
            {
                var a = scope.CreateWriter(); var b = scope.CreateWriter();
                a.SetFloat(name, .25f); b.SetInt(name, 7); b.Dispose();
                Assert.That(Shader.GetGlobalFloat(name), Is.EqualTo(.25f));
            }
            Assert.That(Shader.GetGlobalFloat(name), Is.EqualTo(.375f));
        }
        finally { Shader.SetGlobalFloat(name, original); }
    }
}
