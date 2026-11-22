using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GachaCameraBackgroundTests
{
    readonly List<Object> objects = new List<Object>();
    T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    [TearDown]
    public void Cleanup()
    {
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        objects.Clear();
    }
    static TimelineKeyCameraBackGroundData Key(int frame, Color color, int interpolate = 0) => new TimelineKeyCameraBackGroundData
    {
        _frame = frame, BackGroundColor = color,
        _params = new List<InterpolateParameter> { new InterpolateParameter { _interpolateType = interpolate } }
    };
    static TimelineKeyCameraBackGroundDataList List(params TimelineKeyCameraBackGroundData[] keys)
        => new TimelineKeyCameraBackGroundDataList { _baseColor = Color.white, thisList = new List<TimelineKeyCameraBackGroundData>(keys) };

    [Test]
    public void EngineDefaultIsTheInstalledCameraResetNotAViewerTemplate()
    {
        // UnityPlayer Camera reset 0x3CB9C0 writes 3E44C4C5/3E9A9A9B/3EF2F2F3/0 = #314D79, alpha0.
        // Read through the engine, then check it agrees with that native decode.
        var color = GachaCameraBackground.EngineDefault();
        Assert.That(color.r, Is.EqualTo(0.192156866f).Within(1e-6));
        Assert.That(color.g, Is.EqualTo(0.301960796f).Within(1e-6));
        Assert.That(color.b, Is.EqualTo(0.474509805f).Within(1e-6));
        Assert.That(color.a, Is.EqualTo(0f));
    }

    [Test]
    public void CopyFromLeaksTemplateSkyboxAndChromaUnlessTheUnderlayIsRestored()
    {
        // Reproduces the original defect: the viewer AnimationCamera clears to Skybox with a chroma colour.
        var template = Own(new GameObject("viewer template")).AddComponent<Camera>();
        template.clearFlags = CameraClearFlags.Skybox;
        template.backgroundColor = new Color(0, 1, 0.08161616f, 0);
        var owned = Own(new GameObject("owned")).AddComponent<Camera>();
        var underlay = owned.backgroundColor;
        owned.CopyFrom(template);
        Assert.That(owned.clearFlags, Is.EqualTo(CameraClearFlags.Skybox), "CopyFrom copies the template clear mode.");
        Assert.That(owned.backgroundColor, Is.EqualTo(template.backgroundColor));
        // The session's repair order: default captured BEFORE CopyFrom, then reapplied.
        owned.clearFlags = CameraClearFlags.SolidColor;
        owned.backgroundColor = underlay;
        Assert.That(owned.backgroundColor, Is.EqualTo(GachaCameraBackground.EngineDefault()));
        Assert.That(template.clearFlags, Is.EqualTo(CameraClearFlags.Skybox), "The viewer template is never modified.");
    }

    [Test]
    public void EmptyOrBeforeFirstKeyTrackUploadsNothingAndBaseColorIsNotACommand()
    {
        // `_baseColor` is white list-editor metadata in the installed bundles, not a camera command.
        Assert.That(GachaCameraBackground.TryEvaluate(List(), 3f, out _), Is.False);
        Assert.That(GachaCameraBackground.TryEvaluate(null, 3f, out _), Is.False);
        Assert.That(GachaCameraBackground.TryEvaluate(List(Key(299, Color.red)), 1f, out _), Is.False);
    }

    [Test]
    public void SakuraLaurelBlackOverrideAppliesAtItsAuthoredLocalFrame()
    {
        // Installed crd107602 [Nouvelle pousse]: RGBA(0,0,0,0) at local frame 299 (9.966667s), not interpolated.
        var track = List(Key(299, new Color(0, 0, 0, 0)));
        Assert.That(GachaCameraBackground.TryEvaluate(track, 9.9f, out _), Is.False, "Frame 297 precedes the key.");
        Assert.That(GachaCameraBackground.TryEvaluate(track, 9.966667f, out var color), Is.True);
        Assert.That(color, Is.EqualTo(new Color(0, 0, 0, 0)));
        Assert.That(GachaCameraBackground.TryEvaluate(track, 20f, out color), Is.True);
        Assert.That(color, Is.EqualTo(new Color(0, 0, 0, 0)), "Holds the last key.");
    }

    [Test]
    public void WinningTicketDefaultWriteAtFrameZeroIsTheSameDefault()
    {
        // Installed crd103503 [Glorious Coat] explicitly writes #314D79/alpha0 at frame 0.
        var authored = new Color(0.192156866f, 0.301960796f, 0.474509805f, 0);
        Assert.That(GachaCameraBackground.TryEvaluate(List(Key(0, authored)), 0f, out var color), Is.True);
        Assert.That(color, Is.EqualTo(GachaCameraBackground.EngineDefault()));
    }

    [Test]
    public void DestinationLinearInterpolationIsClampedAndUsesTheNextKeysParameter()
    {
        // 0x4F87E30: destination parameter selects the span; clamped RGBA lerp — alpha included.
        var from = new Color(0, 0, 0, 0); var to = new Color(1, 1, 1, 1);
        var track = List(Key(0, from, interpolate: 0), Key(30, to, interpolate: 1));
        Assert.That(GachaCameraBackground.TryEvaluate(track, .5f, out var mid), Is.True);
        Assert.That(mid.r, Is.EqualTo(.5f).Within(1e-5));
        Assert.That(mid.a, Is.EqualTo(.5f).Within(1e-5));
        Assert.That(GachaCameraBackground.TryEvaluate(track, 1f, out var end), Is.True);
        Assert.That(end, Is.EqualTo(to));
        // A non-interpolating destination holds the current key until the next frame.
        var held = List(Key(0, from, interpolate: 1), Key(30, to, interpolate: 0));
        Assert.That(GachaCameraBackground.TryEvaluate(held, .5f, out var step), Is.True);
        Assert.That(step, Is.EqualTo(from));
    }
}
