using System;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;

public sealed class LivePresentationSafeAreaTests
{
    [Test]
    public void CroppedOutputUsesItsOwnOriginAndNativeLogicalUiSize()
    {
        var result = LivePresentationSafeArea.ToLogical(new Rect(130, 70, 520, 340),
            new Rect(100, 50, 600, 400), new Vector2Int(1200, 800));
        Assert.That(result, Is.EqualTo(new Rect(60, 40, 1040, 680)));
    }
    [Test]
    public void SafeAreaIsIntersectedWithActualCameraOutputBeforeConversion()
    {
        var result = LivePresentationSafeArea.ToLogical(new Rect(0, 0, 900, 550),
            new Rect(100, 50, 600, 400), new Vector2Int(1440, 1920));
        Assert.That(result, Is.EqualTo(new Rect(0, 0, 1440, 1920)));
    }
    [Test]
    public void InvalidOrDisjointInputsDoNotFabricateFullWindowSafeArea()
    {
        Assert.Throws<ArgumentException>(() => LivePresentationSafeArea.ToLogical(new Rect(0, 0, 0, 10),
            new Rect(0, 0, 20, 10), new Vector2Int(100, 100)));
        Assert.Throws<ArgumentException>(() => LivePresentationSafeArea.ToLogical(new Rect(float.NaN, 0, 20, 10),
            new Rect(0, 0, 20, 10), new Vector2Int(100, 100)));
        Assert.Throws<InvalidOperationException>(() => LivePresentationSafeArea.ToLogical(new Rect(30, 0, 20, 10),
            new Rect(0, 0, 20, 10), new Vector2Int(100, 100)));
    }
}
