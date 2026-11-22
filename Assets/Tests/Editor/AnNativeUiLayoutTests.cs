using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using AnimateToUnity;
using NUnit.Framework;
using UnityEngine;

public class AnNativeUiLayoutTests
{
    [TestCase("", 0, 0)]
    [TestCase("x", 2, 3)]
    [TestCase("名前_uneven", 5, 7)]
    public void VariableComponentNameBaseListAndChildCountsKeepAuthoredPosition(string name, int presets, int children)
    {
        var fixture = new Fixture { Name = name, Presets = presets };
        for (int i = 0; i < children; i++)
        {
            fixture.Root.Children.Add(500 + i); fixture.Parent.Children.Add(600 + i);
            fixture.Leaf.Children.Add(700 + i);
        }
        var result = fixture.Parse().Evaluate(new Vector2(400, 800), false);
        Vector(result.Position, new Vector2(31, -663)); // fixture offset 137, not the installed banner offset
        Vector(result.CanvasSize, new Vector2(800, 1600));
        Assert.That(result.Scale, Is.EqualTo(.5f));
        Assert.That(result.ReferencePixelsPerUnit, Is.EqualTo(64));
        Vector(result.NormalizedPosition, new Vector2(431f / 800, 137f / 1600));
    }

    [Test]
    public void EntireParentChainUsesAsymmetricAnchorsPivotsAndSizeDeltas()
    {
        var fixture = new Fixture();
        fixture.Root.Position = new Vector2(40, -30);
        fixture.Parent.Min = Vector2.one * .25f; fixture.Parent.Max = Vector2.one * .75f;
        fixture.Parent.Pivot = new Vector2(.25f, .75f);
        fixture.Parent.Position = new Vector2(10, 20); fixture.Parent.Size = new Vector2(40, -80);
        fixture.Leaf.Min = new Vector2(.1f, .2f); fixture.Leaf.Max = new Vector2(.9f, .6f);
        fixture.Leaf.Pivot = new Vector2(.25f, .5f);
        fixture.Leaf.Position = new Vector2(7, 11); fixture.Leaf.Size = new Vector2(3, 5);
        // Parent size = (440,720), min = (-160,-350), leaf anchor reference = (.3,.4).
        Vector(fixture.Parse().Evaluate(new Vector2(400, 800), false).Position, new Vector2(-21, -51));
    }

    [Test]
    public void ExplicitOrientationRotatesAuthoredReferenceEvenForPortraitCaptureViewport()
    {
        var layout = new Fixture().Parse();
        var portrait = layout.Evaluate(new Vector2(400, 800), false);
        var landscapeInPortraitCapture = layout.Evaluate(new Vector2(400, 800), true);
        Vector(portrait.CanvasSize, new Vector2(800, 1600));
        Vector(landscapeInPortraitCapture.CanvasSize, new Vector2(1200, 2400));
        Assert.That(landscapeInPortraitCapture.Scale, Is.EqualTo(1f / 3).Within(.00001f));
        Vector(landscapeInPortraitCapture.Position, new Vector2(31, -1063));
        var landscape = layout.Evaluate(new Vector2(900, 400), true);
        Vector(landscape.CanvasSize, new Vector2(1800, 800));
        Vector(landscape.Position, new Vector2(31, -263));
    }

    [Test]
    public void ApplyUsesUniformUiUnitsNotReferencePixelsOrFlashScaleAndRejectsStretch()
    {
        var gameObject = new GameObject("Native layout result fixture");
        try
        {
            var result = new Fixture().Parse().Evaluate(new Vector2(400, 800), false);
            result.Apply(gameObject.transform, new Vector2(8, 16), 3);
            Vector(gameObject.transform.localPosition, new Vector2(.31f, -6.63f));
            Assert.That(gameObject.transform.localPosition.z, Is.EqualTo(3));
            Assert.That(gameObject.transform.localScale.x, Is.EqualTo(.01f).Within(.000001f));
            Assert.That(gameObject.transform.localScale.y, Is.EqualTo(.01f).Within(.000001f));
            Assert.That(gameObject.transform.localRotation, Is.EqualTo(Quaternion.identity));
            Assert.Throws<NotSupportedException>(() => result.Apply(gameObject.transform, new Vector2(16, 16), 0));
        }
        finally { UnityEngine.Object.DestroyImmediate(gameObject); }
    }

    [Test]
    public void ExternalMissingWrongClassAndCyclicHierarchyReferencesFailClosed()
    {
        var external = new Fixture(); external.Leaf.FatherFile = 1;
        Assert.Throws<NotSupportedException>(() => external.Parse());
        var missing = new Fixture(); missing.Leaf.Father = 999;
        Assert.Throws<InvalidDataException>(() => missing.Parse());
        var wrongClass = new Fixture { LeafClass = 4 };
        Assert.Throws<InvalidDataException>(() => wrongClass.Parse());
        var cycle = new Fixture(); cycle.Parent.Father = 30; cycle.Leaf.Children.Add(20);
        Assert.Throws<InvalidDataException>(() => cycle.Parse());
        var wrongChild = new Fixture(); wrongChild.Parent.Children.Clear();
        Assert.Throws<InvalidDataException>(() => wrongChild.Parse());
        var notView = new Fixture(); notView.Parent.Father = 0;
        Assert.Throws<InvalidDataException>(() => notView.Parse());
    }

    [Test]
    public void NegativeExcessiveTruncatedCountsAndUnavailableFlashIndexAreRejected()
    {
        var fixture = new Fixture();
        var negative = fixture.View(); BitConverter.GetBytes(-1).CopyTo(negative, 32);
        Assert.Throws<InvalidDataException>(() => fixture.Parse(negative));
        var excessive = fixture.View(); BitConverter.GetBytes(4097).CopyTo(excessive, 32);
        Assert.Throws<InvalidDataException>(() => fixture.Parse(excessive));
        var truncated = fixture.View(); Array.Resize(ref truncated, truncated.Length - 1);
        Assert.Throws<InvalidDataException>(() => fixture.Parse(truncated));
        var childCount = fixture.Leaf.Bytes(); BitConverter.GetBytes(-1).CopyTo(childCount, 52);
        fixture.LeafOverride = childCount;
        Assert.Throws<InvalidDataException>(() => fixture.Parse());
        Assert.Throws<InvalidDataException>(() => new Fixture().Parse(null, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fixture().Parse(null, -1));
    }

    [Test]
    public void UnsupportedRotationScaleDepthAndScalerModesAreNotSilentlyOmitted()
    {
        var rotated = new Fixture(); rotated.Parent.Rotation = new Quaternion(0, 0, .5f, .5f);
        Assert.Throws<NotSupportedException>(() => rotated.Parse());
        var scaled = new Fixture(); scaled.Parent.Scale = new Vector3(2, 1, 1);
        Assert.Throws<NotSupportedException>(() => scaled.Parse());
        var depth = new Fixture(); depth.Leaf.LocalPosition = new Vector3(0, 0, 1);
        Assert.Throws<NotSupportedException>(() => depth.Parse());
        Assert.Throws<NotSupportedException>(() => new Fixture { ScaleMode = 0 }.Parse());
        Assert.Throws<NotSupportedException>(() => new Fixture { MatchMode = 2 }.Parse());
        Assert.Throws<NotSupportedException>(() => new Fixture { WorldPreset = true }.Parse());
    }

    [Test]
    public void NonfiniteDataAndInvalidViewportCannotProduceAPlausibleLayout()
    {
        var invalidAnchor = new Fixture(); invalidAnchor.Leaf.Position = new Vector2(0, float.NaN);
        Assert.Throws<InvalidDataException>(() => invalidAnchor.Parse());
        Assert.Throws<InvalidDataException>(() => new Fixture { Reference = new Vector2(float.PositiveInfinity, 1200) }.Parse());
        var layout = new Fixture().Parse();
        Assert.Throws<InvalidDataException>(() => layout.Evaluate(Vector2.zero, false));
        Assert.Throws<InvalidDataException>(() => layout.Evaluate(new Vector2(400, float.NaN), true));
        Assert.Throws<InvalidDataException>(() => new AnNativeUiLayout.Result(Vector2.zero, Vector2.one, 0, 64));
    }

    [Test]
    public void InstalledOrdinaryCanvasAndGachaChainResolveWithoutContentPathIds()
    {
        string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            "Steam/steamapps/common/UmamusumePrettyDerby_Jpn/UmamusumePrettyDerby_Jpn_Data");
        if (!File.Exists(Path.Combine(directory, "resources.assets"))) Assert.Ignore("Installed Japanese Windows game is unavailable.");
        var layout = AnNativeUiLayout.ReadGachaNameplate(Path.Combine(directory, "Persistent"));
        var portrait = layout.Evaluate(new Vector2(1080, 1920), false);
        var landscape = layout.Evaluate(new Vector2(1920, 1080), true);
        Assert.That(portrait.Scale, Is.GreaterThan(0));
        Assert.That(landscape.Scale, Is.GreaterThan(0));
        Assert.That(portrait.ReferencePixelsPerUnit, Is.GreaterThan(0));
        Assert.That(float.IsNaN(portrait.Position.y) || float.IsInfinity(portrait.Position.y), Is.False);
        TestContext.WriteLine("Installed ordinary native UI: portrait position=" + portrait.Position
            + " canvas=" + portrait.CanvasSize + " px/UI=" + portrait.Scale + "; landscape position="
            + landscape.Position + " canvas=" + landscape.CanvasSize + " px/UI=" + landscape.Scale);
    }

    sealed class Fixture
    {
        public string Name = "";
        public int Presets, ScaleMode = 1, MatchMode = 1, LeafClass = 224;
        public bool WorldPreset;
        public Vector2 Reference = new Vector2(800, 1200);
        public byte[] LeafOverride;
        public readonly RectFixture Root = new RectFixture { Owner = 100, Children = new List<long> { 20 } };
        public readonly RectFixture Parent = new RectFixture { Owner = 200, Father = 10, Children = new List<long> { 30 } };
        public readonly RectFixture Leaf = new RectFixture { Owner = 300, Father = 20,
            Min = new Vector2(.5f, 0), Max = new Vector2(.5f, 0), Position = new Vector2(31, 137), Size = new Vector2(5, 7) };

        public byte[] View() => Bytes(writer =>
        {
            Header(writer, 100, Name);
            writer.Write(Presets);
            for (int i = 0; i < Presets; i++) { writer.Write(i); PPtr(writer, 800 + i); }
            PPtr(writer, 0); PPtr(writer, 0); PPtr(writer, 0);
            writer.Write(3); PPtr(writer, 40); PPtr(writer, 30); PPtr(writer, 50);
        });
        byte[] Scaler() => Bytes(writer =>
        {
            Header(writer, 900, "scaler-nonaligned");
            writer.Write(ScaleMode); writer.Write(64f); writer.Write(1f); Vec(writer, Reference);
            writer.Write(MatchMode); writer.Write(.3f); writer.Write(3);
            writer.Write(96f); writer.Write(96f); writer.Write(2f); writer.Write(WorldPreset); Align(writer);
        });
        public AnNativeUiLayout Parse(byte[] view = null, int index = 1)
        {
            var objects = new Dictionary<long, (int type, byte[] bytes)>
            {
                { 10, (224, Root.Bytes()) }, { 20, (224, Parent.Bytes()) }, { 30, (LeafClass, LeafOverride ?? Leaf.Bytes()) },
                { 100, (1, Owner("GachaMainView", 10)) }, { 200, (1, Owner("ContentsRoot", 20)) },
                { 300, (1, Owner("Flash_fixture", 30)) }
            };
            Func<long, int, byte[]> read = (id, type) =>
            {
                if (!objects.TryGetValue(id, out var value) || value.type != type)
                    throw new InvalidDataException("Missing/wrong class in synthetic native object table.");
                return value.bytes;
            };
            try
            {
                return (AnNativeUiLayout)typeof(AnNativeUiLayout).GetMethod("Parse", BindingFlags.Static | BindingFlags.NonPublic)
                    .Invoke(null, new object[] { view ?? View(), Scaler(), index, read });
            }
            catch (TargetInvocationException exception) { throw exception.InnerException; }
        }
    }

    sealed class RectFixture
    {
        public long Owner, Father;
        public int FatherFile;
        public List<long> Children = new List<long>();
        public Quaternion Rotation = Quaternion.identity;
        public Vector3 LocalPosition, Scale = Vector3.one;
        public Vector2 Min, Max = Vector2.one, Position, Size, Pivot = Vector2.one * .5f;
        public byte[] Bytes() => AnNativeUiLayoutTests.Bytes(writer =>
        {
            PPtr(writer, Owner);
            writer.Write(Rotation.x); writer.Write(Rotation.y); writer.Write(Rotation.z); writer.Write(Rotation.w);
            writer.Write(LocalPosition.x); writer.Write(LocalPosition.y); writer.Write(LocalPosition.z);
            writer.Write(Scale.x); writer.Write(Scale.y); writer.Write(Scale.z);
            writer.Write(Children.Count); foreach (long child in Children) PPtr(writer, child);
            writer.Write(FatherFile); writer.Write(Father);
            Vec(writer, Min); Vec(writer, Max); Vec(writer, Position); Vec(writer, Size); Vec(writer, Pivot);
        });
    }
    static byte[] Owner(string name, long transform) => Bytes(writer =>
    { writer.Write(1); PPtr(writer, transform); writer.Write(5); Str(writer, name); });
    static byte[] Bytes(Action<BinaryWriter> write)
    {
        using (var stream = new MemoryStream())
        using (var writer = new BinaryWriter(stream, Encoding.UTF8))
        { write(writer); writer.Flush(); return stream.ToArray(); }
    }
    static void Header(BinaryWriter writer, long owner, string name)
    { PPtr(writer, owner); writer.Write((byte)1); Align(writer); writer.Write(1); writer.Write(123L); Str(writer, name); }
    static void PPtr(BinaryWriter writer, long id) { writer.Write(0); writer.Write(id); }
    static void Vec(BinaryWriter writer, Vector2 value) { writer.Write(value.x); writer.Write(value.y); }
    static void Str(BinaryWriter writer, string value)
    { byte[] bytes = Encoding.UTF8.GetBytes(value); writer.Write(bytes.Length); writer.Write(bytes); Align(writer); }
    static void Align(BinaryWriter writer) { while (writer.BaseStream.Position % 4 != 0) writer.Write((byte)0); }
    static void Vector(Vector2 actual, Vector2 expected)
    { Assert.That(actual.x, Is.EqualTo(expected.x).Within(.001f)); Assert.That(actual.y, Is.EqualTo(expected.y).Within(.001f)); }
}
