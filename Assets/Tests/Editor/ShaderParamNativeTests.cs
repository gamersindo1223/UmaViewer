using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.ShaderParam;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// Native-backed contract tests, not GPU/playback acceptance. October method provenance is
// recorded beside each behavior. The fake store records exact setter order without shader import.
// Unity Test Framework 1.1.33 CompositeWorkItem.RunChildren completes each child (including
// teardown) before the next; com.unity.ext.nunit 1.0.6 has no NonParallelizable attribute.
// Keep the per-test store and scope cleanup; match the existing LiveMultiCameraBloomTests convention.
public sealed class ShaderParamNativeTests
{
    private readonly List<GameObject> objects = new List<GameObject>();
    private readonly List<LiveShaderGlobalScope> scopes = new List<LiveShaderGlobalScope>();
    private ShaderParamTestStore store;
    [SetUp] public void Setup() { store = new ShaderParamTestStore(); }
    [TearDown] public void Cleanup()
    {
        for (int i = scopes.Count - 1; i >= 0; i--) scopes[i].Dispose();
        scopes.Clear();
        foreach (var obj in objects) if (obj != null) Object.DestroyImmediate(obj);
        objects.Clear();
    }
    private ShaderParamController Controller()
    {
        var obj = new GameObject("Native ShaderParam contract"); obj.SetActive(false); objects.Add(obj);
        return obj.AddComponent<ShaderParamController>();
    }
    private LiveShaderGlobalScope Register(ShaderParamController controller)
    {
        var scope = new LiveShaderGlobalScope(store); scopes.Add(scope); scope.Register(controller); return scope;
    }
    private static int Id(string name) => Shader.PropertyToID(name);

    [Test]
    public void ScalarStartCachesNameOnceAndUpdateOnlyPublishesNativeChangedValue()
    {
        var c = Controller(); var f = new ShaderParamFloat { Name = "_SPFloat", Param = .25f, PropertyID = -7, OldParam = 99 };
        var i = new ShaderParamInt { Name = "_SPInt", Param = 16777217, OldParam = -9 };
        c.m_ShaderParamFloat = new[] { f }; c.m_ShaderParamInt = new[] { i };
        Register(c); Assert.That(store.Writes, Is.Empty, "Acquisition must precede, not perform, authored Start.");
        c.StartParameters();
        Assert.That(f.PropertyID, Is.EqualTo(Id("_SPFloat"))); Assert.That(f.OldParam, Is.EqualTo(.25f));
        Assert.That(i.OldParam, Is.EqualTo(16777217));
        Assert.That(store.GetFloat(Id("_SPInt")), Is.EqualTo((float)16777217));
        store.Writes.Clear(); c.UpdateParameters(); Assert.That(store.Writes, Is.Empty);
        f.Name = "_RenamedAfterStart"; f.Param = .5f; i.Param = 16777216;
        c.UpdateParameters();
        Assert.That(store.Writes.Select(x => x.Id), Is.EqualTo(new[] { Id("_SPFloat"), Id("_SPInt") }));
        Assert.That(store.Writes[1].Kind, Is.EqualTo("int"), "0x1101E80 compares native ints before float quantization.");
        Assert.That(store.GetFloat(Id("_RenamedAfterStart")), Is.Zero);
        c.StartParameters(); Assert.That(store.Writes.Count, Is.EqualTo(2), "Controller Start does not run twice on enable.");
    }

    [Test]
    public void FloatEqualsPreservesNativeNaNAndSignedZeroGate()
    {
        //0x1101CC0 calls Single.Equals, rather than == or Mathf.Approximately.
        var c = Controller(); var f = new ShaderParamFloat { Name = "_SPNaN", Param = float.NaN };
        c.m_ShaderParamFloat = new[] { f }; Register(c); c.StartParameters(); store.Writes.Clear();
        c.UpdateParameters(); Assert.That(store.Writes, Is.Empty);
        f.Param = 0f; c.UpdateParameters(); store.Writes.Clear();
        f.Param = -0f; c.UpdateParameters(); Assert.That(store.Writes, Is.Empty);
        f.Param = float.Epsilon; c.UpdateParameters(); Assert.That(store.Writes.Count, Is.EqualTo(1));
    }

    [Test]
    public void VectorUsesNativeOperatorToleranceButNaNStillPublishes()
    {
        //0x4E39B00: squared distance < native Vector4 epsilon; NaN comparison is false.
        var c = Controller(); var v = new ShaderParamVector4 { Name = "_SPVector", Param = Vector4.zero };
        c.m_ShaderParamVector = new[] { v }; Register(c); c.StartParameters(); store.Writes.Clear();
        v.Param = new Vector4(.000001f, 0, 0, 0); c.UpdateParameters();
        Assert.That(store.Writes, Is.Empty); Assert.That(v.OldParam, Is.EqualTo(Vector4.zero));
        v.Param = new Vector4(.001f, 0, 0, 0); c.UpdateParameters();
        Assert.That(store.Writes.Count, Is.EqualTo(1));
        v.Param = new Vector4(float.NaN, 1, 2, 3); c.UpdateParameters(); store.Writes.Clear();
        c.UpdateParameters(); Assert.That(store.Writes.Count, Is.EqualTo(1));
    }

    [Test]
    public void StartOnlyPublishesAuthoredNamesWithoutTouchingSerializedCaches()
    {
        //0x11018E8/0x1101973 and array0x110111C use name delegates, not ID cache creation.
        var c = Controller(); var f = new ShaderParamFloat { Name = "_SPStart", Param = 3, StartOnly = true, PropertyID = -4, OldParam = -8 };
        var v = new ShaderParamVector4 { Name = "_SPStartV", Param = Vector4.one, StartOnly = true, PropertyID = -5, OldParam = Vector4.zero };
        var i = new ShaderParamInt { Name = "_SPStartI", Param = 7, StartOnly = true, PropertyID = -6, OldParam = -9 };
        var ids = new[] { -2 }; var old = new[] { -3f };
        var a = new ShaderParamFloatArray { Name = "_SPStartA", Params = new[] { 2f, 4f }, StartOnly = true, PropertyIDs = ids, OldParams = old };
        var intIds = new[] { -13 }; var intOld = new[] { -14 };
        var ia = new ShaderParamIntArray { Name = "_SPStartIA", Params = new[] { 7, 9 }, StartOnly = true, PropertyIDs = intIds, OldParams = intOld };
        c.m_ShaderParamVector = new[] { v }; c.m_ShaderParamFloat = new[] { f }; c.m_ShaderParamInt = new[] { i }; c.m_ShaderParamFloatArray = new[] { a }; c.m_ShaderParamIntArray = new[] { ia };
        Register(c); c.StartParameters();
        Assert.That(f.PropertyID, Is.EqualTo(-4)); Assert.That(f.OldParam, Is.EqualTo(-8));
        Assert.That(v.PropertyID, Is.EqualTo(-5)); Assert.That(v.OldParam, Is.EqualTo(Vector4.zero));
        Assert.That(i.PropertyID, Is.EqualTo(-6)); Assert.That(i.OldParam, Is.EqualTo(-9));
        Assert.That(a.PropertyIDs, Is.SameAs(ids)); Assert.That(a.OldParams, Is.SameAs(old));
        Assert.That(ia.PropertyIDs, Is.SameAs(intIds)); Assert.That(ia.OldParams, Is.SameAs(intOld));
        Assert.That(store.GetFloat(Id("_SPStartA0")), Is.EqualTo(2)); Assert.That(store.GetFloat(Id("_SPStartA1")), Is.EqualTo(4));
        Assert.That(store.GetFloat(Id("_SPStartIA1")), Is.EqualTo(9));
        store.Writes.Clear(); f.Param = 12; v.Param = Vector4.zero; i.Param = 19; a.Params[1] = 25; ia.Params[1] = 31;
        c.UpdateParameters(); Assert.That(store.Writes, Is.Empty);
    }

    [Test]
    public void ElementArraysAreIndexedScalarsWithIndependentNativeCachesAndNoBaseWrite()
    {
        //0x1100F40/0x1100CD0 use string.Concat(Name,index.ToString()), not GPU arrays.
        var c = Controller(); var f = new ShaderParamFloatArray { Name = "_SPArray", Params = new[] { .2f, .4f, float.NaN } };
        var i = new ShaderParamIntArray { Name = "_SPIntArray", Params = new[] { 16777217, -6 } };
        store.Scalars[Id("_SPArray")] = 77; store.Scalars[Id("_SPArray[0]")] = 88;
        c.m_ShaderParamFloatArray = new[] { f }; c.m_ShaderParamIntArray = new[] { i }; Register(c); c.StartParameters();
        Assert.That(f.PropertyIDs, Is.EqualTo(new[] { Id("_SPArray0"), Id("_SPArray1"), Id("_SPArray2") }));
        Assert.That(f.OldParams, Is.Not.SameAs(f.Params)); Assert.That(i.OldParams, Is.Not.SameAs(i.Params));
        Assert.That(i.OldParams[0], Is.EqualTo(16777217));
        Assert.That(store.GetFloat(Id("_SPArray")), Is.EqualTo(77)); Assert.That(store.GetFloat(Id("_SPArray[0]")), Is.EqualTo(88));
        store.Writes.Clear(); c.UpdateParameters(); Assert.That(store.Writes, Is.Empty);
        f.Name = "_ChangedArrayName"; f.Params[1] = .8f; i.Params[0] = 16777216;
        c.UpdateParameters();
        Assert.That(store.Writes.Select(x => x.Id), Is.EqualTo(new[] { Id("_SPArray1"), Id("_SPIntArray0") }));
        Assert.That(f.OldParams[1], Is.EqualTo(.8f)); Assert.That(i.OldParams[0], Is.EqualTo(16777216));
    }

    [Test]
    public void NullAndEmptyArrayInputsAreNativeNoOpsIncludingCaches()
    {
        var c = Controller(); var ids = new[] { -12 }; var old = new[] { 4f };
        var empty = new ShaderParamFloatArray { Name = "_Empty", Params = Array.Empty<float>(), PropertyIDs = ids, OldParams = old };
        var missing = new ShaderParamIntArray { Name = null, Params = null };
        c.m_ShaderParamFloatArray = new[] { empty }; c.m_ShaderParamIntArray = new[] { missing };
        Register(c); c.StartParameters(); c.UpdateParameters();
        Assert.That(store.Writes, Is.Empty); Assert.That(empty.PropertyIDs, Is.SameAs(ids)); Assert.That(empty.OldParams, Is.SameAs(old));
        Assert.That(missing.PropertyIDs, Is.Null); Assert.That(missing.OldParams, Is.Null);
    }

    [Test]
    public void ArrayShrinkDoesNotClearOldGlobalsAndGrowthRequiresNativeReinitialization()
    {
        var c = Controller(); var a = new ShaderParamFloatArray { Name = "_SPResize", Params = new[] { 1f, 2f } };
        c.m_ShaderParamFloatArray = new[] { a }; Register(c); c.StartParameters(); store.Writes.Clear();
        a.Params = new[] { 1f }; c.UpdateParameters(); Assert.That(store.Writes, Is.Empty);
        Assert.That(store.GetFloat(Id("_SPResize1")), Is.EqualTo(2));
        a.Params = new[] { 1f, 2f, 3f };
        Assert.Throws<IndexOutOfRangeException>(() => c.UpdateParameters());
        Assert.That(store.GetFloat(Id("_SPResize2")), Is.Zero);
        c.StartParameter(a); Assert.That(a.PropertyIDs.Length, Is.EqualTo(3));
        Assert.That(store.GetFloat(Id("_SPResize2")), Is.EqualTo(3));
    }

    [Test]
    public void NativeTraversalOrderAndDuplicateNamesRemainLastPublicationWins()
    {
        var c = Controller(); var earlier = new ShaderParamFloat { Name = "_SPDuplicate", Param = 1 };
        var later = new ShaderParamFloat { Name = "_SPDuplicate", Param = 2 };
        c.m_ShaderParamVector = new[] { new ShaderParamVector4 { Name = "_SPV", Param = Vector4.one } };
        c.m_ShaderParamFloat = new[] { earlier, later };
        c.m_ShaderParamInt = new[] { new ShaderParamInt { Name = "_SPI", Param = 3 } };
        c.m_ShaderParamFloatArray = new[] { new ShaderParamFloatArray { Name = "_SPF", Params = new[] { 4f, 5f } } };
        c.m_ShaderParamIntArray = new[] { new ShaderParamIntArray { Name = "_SPA", Params = new[] { 6, 7 } } };
        Register(c); c.StartParameters();
        Assert.That(store.Writes.Select(x => x.Kind), Is.EqualTo(new[] { "vector", "float", "float", "int", "float", "float", "int", "int" }));
        Assert.That(store.GetFloat(Id("_SPDuplicate")), Is.EqualTo(2)); store.Writes.Clear();
        earlier.Param = 9; c.UpdateParameters();
        Assert.That(store.GetFloat(Id("_SPDuplicate")), Is.EqualTo(9), "Unchanged later elements must not reclaim the value.");
        Assert.That(store.Writes.Count, Is.EqualTo(1));
    }

    [Test]
    public void NativeDynamicElementStartIsExplicitBeforeAppendAndLateRegistrationFails()
    {
        var c = Controller(); var scope = Register(c); c.StartParameters();
        var dynamic = new ShaderParamVector4("_LocalTimerContract") { Param = Vector4.one };
        c.StartParameter(dynamic); c.AddShaderParam(dynamic); c.UpdateParameters();
        Assert.That(store.Writes.Count, Is.EqualTo(1)); Assert.That(dynamic.PropertyID, Is.EqualTo(Id(dynamic.Name)));
        var unstarted = new ShaderParamFloat("_MustStart") { Param = 3 };
        c.AddShaderParam(unstarted);
        Assert.Throws<InvalidOperationException>(() => c.UpdateParameters());
        c.StartParameter(unstarted); c.UpdateParameters();
        Assert.That(store.GetFloat(Id(unstarted.Name)), Is.EqualTo(3));
        var already = Controller(); already.StartParameters();
        Assert.Throws<InvalidOperationException>(() => scope.Register(already));
    }
}

internal sealed class ShaderParamTestStore : ILiveShaderGlobalStore
{
    internal readonly Dictionary<int, float> Scalars = new Dictionary<int, float>();
    internal readonly Dictionary<int, Vector4> Vectors = new Dictionary<int, Vector4>();
    internal readonly List<Write> Writes = new List<Write>();
    internal sealed class Write
    {
        internal readonly int Id;
        internal readonly string Kind;
        internal Write(int id, string kind) { Id = id; Kind = kind; }
    }
    public float GetFloat(int id) => Scalars.TryGetValue(id, out var value) ? value : 0;
    public Vector4 GetVector(int id) => Vectors.TryGetValue(id, out var value) ? value : Vector4.zero;
    public void SetFloat(int id, float value) { Scalars[id] = value; Writes.Add(new Write(id, "float")); }
    public void SetInt(int id, int value) { Scalars[id] = (float)value; Writes.Add(new Write(id, "int")); }
    public void SetVector(int id, Vector4 value) { Vectors[id] = value; Writes.Add(new Write(id, "vector")); }
}
