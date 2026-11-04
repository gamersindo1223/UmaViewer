using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;

public class LiveDofDispatchTests
{
    private GameObject _root;
    private Director _director;
    private LiveTimelineData _data;
    private readonly Dictionary<FieldInfo, object> _saved = new Dictionary<FieldInfo, object>();

    [SetUp]
    public void SetUp()
    {
        foreach (var type in new[] { typeof(LiveDofRenderFeature), typeof(LiveBloomRenderFeature), typeof(TiltShiftRenderFeature) })
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                if (!field.IsLiteral && !field.IsInitOnly) _saved.Add(field, field.GetValue(null));
        _root = new GameObject("DOF dispatch test");
        _root.SetActive(false);
        _director = _root.AddComponent<Director>();
        _director._liveTimelineControl = _root.AddComponent<LiveTimelineControl>();
        _data = ScriptableObject.CreateInstance<LiveTimelineData>();
        _director._liveTimelineControl.data = _data;
        TiltShiftRenderFeature.Active = false;
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var entry in _saved) entry.Key.SetValue(null, entry.Value);
        _saved.Clear();
        Object.DestroyImmediate(_root);
        Object.DestroyImmediate(_data);
    }

    [TestCase(-5f, 30f)]
    [TestCase(0f, 30f)]
    [TestCase(29f, 30f)]
    [TestCase(30f, 30f)]
    [TestCase(47f, 47f)]
    public void MaximumFocalSizeReadsTimelineWithNativeFloor(float authored, float expected)
    {
        _data.maxForcalSize = authored;
        Assert.That(Director.GetMaxForcalSize(_data), Is.EqualTo(expected));
    }

    [Test]
    public void MissingTimelineUsesNativeFallback()
    {
        Assert.That(Director.GetMaxForcalSize(null), Is.EqualTo(30f));
    }

    [TestCase(30f, 29.999f, true)]
    [TestCase(30f, 30f, false)]
    [TestCase(30f, 31f, false)]
    [TestCase(47f, 30f, true)]
    [TestCase(47f, 46.999f, true)]
    [TestCase(47f, 47f, false)]
    [TestCase(0f, 30f, false)]
    public void DofBypassUsesAuthoredBoundaryWithoutDisablingBloom(float maximum, float focalSize, bool expected)
    {
        _data.maxForcalSize = maximum;
        LiveBloomRenderFeature.BloomEnabled = true;
        LiveBloomRenderFeature.DiffusionEnabled = true;
        LiveDofRenderFeature.Active = !expected;
        Apply(true, focalSize);
        Assert.That(LiveDofRenderFeature.Active, Is.EqualTo(expected));
        Assert.That(LiveBloomRenderFeature.BloomEnabled, Is.True);
        Assert.That(LiveBloomRenderFeature.DiffusionEnabled, Is.True);
    }

    [Test]
    public void DofReenablesWhenFocalSizeDropsBelowMaximum()
    {
        _data.maxForcalSize = 30f;
        Apply(true, 30f);
        Assert.That(LiveDofRenderFeature.Active, Is.False);
        Apply(true, 10f);
        Assert.That(LiveDofRenderFeature.Active, Is.True);
        Assert.That(LiveDofRenderFeature.FocalSize, Is.EqualTo(10f));
    }

    [Test]
    public void DisabledTimelineStillDisablesDofBelowMaximum()
    {
        LiveDofRenderFeature.Active = true;
        Apply(false, 10f);
        Assert.That(LiveDofRenderFeature.Active, Is.False);
    }

    [Test]
    public void ExistingTiltShiftExclusionRemainsIntact()
    {
        TiltShiftRenderFeature.Active = true;
        LiveDofRenderFeature.Active = true;
        Apply(true, 10f);
        Assert.That(LiveDofRenderFeature.Active, Is.False);
    }

    private void Apply(bool enabled, float focalSize)
    {
        var info = new PostEffectDOFUpdateInfo
        {
            enabled = enabled, focalSize = focalSize, blurSpread = 1.75f,
            smoothness = 0.5f, foregroundSize = 0.1f
        };
        var method = typeof(Director).GetMethod("ApplyDOF", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(method, Is.Not.Null);
        method.Invoke(_director, new object[] { info });
    }
}
