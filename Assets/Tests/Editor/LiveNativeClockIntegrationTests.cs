using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public sealed class LiveNativeClockIntegrationTests
{
    private GameObject root;
    private LiveTimelineControl control;
    private LiveTimelineWorkSheet sheet;
    private static readonly MethodInfo SampleTimescale = typeof(LiveTimelineControl).GetMethod(
        "UpdateNativeTimescale", BindingFlags.Instance | BindingFlags.NonPublic);

    [SetUp]
    public void SetUp()
    {
        root = new GameObject("Native clock integration");
        root.SetActive(false);
        control = root.AddComponent<LiveTimelineControl>();
        sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        sheet.timescaleKeys = new LiveTimelineKeyTimescaleDataList();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(root);
        Object.DestroyImmediate(sheet);
    }

    private void Sample(int frame)
    {
        Assert.That(SampleTimescale, Is.Not.Null);
        SampleTimescale.Invoke(control, new object[] { sheet, frame });
    }

    [Test]
    public void NativeTimescaleDefaultsAndHoldDoNotDependOnEngineClock()
    {
        Assert.That(new LiveTimelineKeyTimescaleData().Timescale, Is.EqualTo(1f));
        Assert.That(control.Timescale, Is.EqualTo(1f));
        sheet.timescaleKeys.Add(new LiveTimelineKeyTimescaleData { frame = 7, Timescale = .375f });
        sheet.timescaleKeys.Add(new LiveTimelineKeyTimescaleData { frame = 53, Timescale = 0f });
        float engineScale = Time.timeScale;
        Sample(6);
        Assert.That(control.Timescale, Is.EqualTo(1f));
        Assert.That(control.CurrentTimescaleFrame, Is.Zero);
        Sample(52);
        Assert.That(control.Timescale, Is.EqualTo(.375f));
        Assert.That(control.CurrentTimescaleFrame, Is.EqualTo(7));
        Sample(53);
        Assert.That(control.Timescale, Is.Zero);
        Assert.That(control.CurrentTimescaleFrame, Is.EqualTo(53));
        Sample(8);
        Assert.That(control.Timescale, Is.EqualTo(.375f));
        Assert.That(control.CurrentTimescaleFrame, Is.EqualTo(7));
        Assert.That(Time.timeScale, Is.EqualTo(engineScale));
    }

    [Test]
    public void EmptyDisabledAndWrongPlayModeResetPreviousTimescale()
    {
        var keys = sheet.timescaleKeys;
        keys.Add(new LiveTimelineKeyTimescaleData { frame = 4, Timescale = 2f });
        Sample(8);
        Assert.That(control.Timescale, Is.EqualTo(2f));
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        Sample(8);
        Assert.That(control.Timescale, Is.EqualTo(1f));
        Assert.That(control.CurrentTimescaleFrame, Is.Zero);
        keys.attribute = 0;
        keys.playMode = TimelineKeyPlayMode.LightOnly;
        typeof(LiveTimelineControl).GetField("_playMode", BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(control, TimelinePlayerMode.Default);
        Sample(8);
        Assert.That(control.Timescale, Is.EqualTo(1f));
        keys.playMode = TimelineKeyPlayMode.Always;
        keys.Clear();
        Sample(8);
        Assert.That(control.CurrentTimescaleFrame, Is.Zero);
        sheet.timescaleKeys = null;
        Sample(8);
        Assert.That(control.Timescale, Is.EqualTo(1f));
    }

    [Test]
    public void NativeTimescaleDoesNotFilterKeyDisableBitOrClampAuthoredValue()
    {
        sheet.timescaleKeys.Add(new LiveTimelineKeyTimescaleData
        {
            frame = 3, Timescale = -2.75f, attribute = LiveTimelineKeyAttribute.Disable
        });
        Sample(9);
        Assert.That(control.Timescale, Is.EqualTo(-2.75f));
        Assert.That(control.CurrentTimescaleFrame, Is.EqualTo(3));
    }

    [Test]
    public void ElapsedCalculationFlagHasItsOwnStartPauseResumeLifetime()
    {
        var director = root.AddComponent<Director>();
        director.NativeRenderingRequested = true;
        Assert.That(director.NativePlaybackPaused, Is.False);
        Assert.That(director.NativeIsCalcElapsedTime, Is.False);
        director._liveCurrentTime = 17.25f;
        Assert.That(director.NativeIsCalcElapsedTime, Is.False, "Seeking is not native Resume.");
        director.NativePlaybackPaused = false;
        Assert.That(director.NativeIsCalcElapsedTime, Is.True, "Native Resume writes even when pause was already false.");
        director._liveCurrentTime = 2f;
        Assert.That(director.NativeIsCalcElapsedTime, Is.True);
        director.NativePlaybackPaused = true;
        Assert.That(director.NativeIsCalcElapsedTime, Is.False);
        director.NativePlaybackPaused = false;
        Assert.That(director.NativeIsCalcElapsedTime, Is.True);
    }
}
