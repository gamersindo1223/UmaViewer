using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class LiveNativeCrowdTests
{
    readonly List<Object> objects = new List<Object>();
    readonly List<IDisposable> leases = new List<IDisposable>();
    T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    T Lease<T>(T value) where T : IDisposable { leases.Add(value); return value; }
    static string Csv(params string[] rows) => "time,movetype,bpm,colorpattern,color1,color2,color3,color4,color5,width1,width2,width3,width4,width5\n" + string.Join("\n", rows);
    static string Row(int ms, string movement = "Oioi", string pattern = "All1", string first = "a", string second = "b", string speed = "180")
        => ms + "," + movement + "," + speed + "," + pattern + "," + first + "," + second + ",,,,0,0,0,0,0";
    static LiveNativeCrowdProfile Profile()
    {
        var a = new LiveNativeCrowdColor(new Color(.2f, .4f, .6f, .8f), new Color(.1f, .3f, .5f, .7f));
        var b = new LiveNativeCrowdColor(new Color(.7f, .2f, .9f, .1f), new Color(.6f, .3f, .1f, .4f));
        // Explicit synthetic fixture data; production uses ReadNativeFiles and rejects fixtures.
        var counts = new[] { 1, 2, 3, 4, 5, 2, 4, 2, 3, 4, 5, 1 };
        var kinds = new[] { 0, 1, 1, 1, 1, 2, 2, 3, 3, 3, 3, 3 };
        var division = new int[50]; for (int c = 1; c <= 5; c++) for (int i = 0; i < 10; i++) division[(c - 1) * 10 + i] = i * c / 10;
        return LiveNativeCrowdProfile.ForReferenceTests(new Dictionary<string, LiveNativeCrowdColor> { { "a", a }, { "alias", a }, { "b", b } },
            new LiveNativeCrowdColor(Color.white, Color.white), counts, kinds, division);
    }
    [TearDown]
    public void Cleanup()
    {
        for (int i = leases.Count - 1; i >= 0; i--) leases[i].Dispose(); leases.Clear();
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]); objects.Clear();
    }

    [Test]
    public void NativeProfileMissingInputsFailRatherThanSelectPalette()
    {
        string missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Assert.Throws<FileNotFoundException>(() => LiveNativeCrowdProfile.ReadNativeFiles(missing, missing + ".metadata"));
    }
    [TestCase("binary", null)]
    [TestCase(null, "metadata")]
    [TestCase("binary", " ")]
    public void PlaybackProfileRejectsPartialSourceOverrideBeforeReadingFiles(string binary, string metadata)
    {
        var error = Assert.Throws<ArgumentException>(() => LiveNativeCrowdProfile.ReadForPlayback(null, binary, metadata));
        Assert.That(error.Message, Does.Contain("partial source overrides"));
    }
    [Test]
    public void PlaybackProfileUsesExplicitPairWithoutRequiringInstalledDirectoryLayout()
    {
        string missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Assert.Throws<FileNotFoundException>(() => LiveNativeCrowdProfile.ReadForPlayback(null, missing, missing + ".metadata"));
        Assert.Throws<ArgumentNullException>(() => LiveNativeCrowdProfile.ReadForPlayback(null, null, null));
    }
    [Test]
    public void ExplicitUnreadablePairCannotFallBackToInstalledFiles()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string binary = Path.Combine(directory, "binary"), metadata = Path.Combine(directory, "metadata");
            File.WriteAllBytes(binary, new byte[] { 1, 2, 3 });
            File.WriteAllBytes(metadata, new byte[] { 4, 5, 6 });
            Assert.Throws<NotSupportedException>(() => LiveNativeCrowdProfile.ReadForPlayback(null, binary, metadata));
            Assert.That(File.ReadAllBytes(binary), Is.EqualTo(new byte[] { 1, 2, 3 }));
            Assert.That(File.ReadAllBytes(metadata), Is.EqualTo(new byte[] { 4, 5, 6 }));
        }
        finally { Directory.Delete(directory, true); }
    }
    static object RegistrationCall(string name, params object[] arguments)
    {
        var method = typeof(LiveNativeCrowdSourceRegistration).GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
            .Single(value => value.Name == name && value.GetParameters().Length == arguments.Length);
        try { return method.Invoke(null, arguments); }
        catch (TargetInvocationException error)
        { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw(); throw; }
    }

    [Test]
    public void MissingRegistrationDoesNotAdoptAnotherInstallationOrWriteFiles()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string installation = Path.Combine(directory, "Game_Data", "Persistent");
        Assert.That(RegistrationCall("Read", Path.Combine(directory, "receipts"), installation), Is.Null);
        Assert.That(Directory.Exists(directory), Is.False);
    }

    [TestCase("null")]
    [TestCase("{}")]
    [TestCase("{\"Schema\":1,\"Unexpected\":true}")]
    public void MalformedRegistrationFailsWithoutFallingBackOrChangingIt(string content)
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string installation = Path.GetFullPath(Path.Combine(directory, "Game_Data", "Persistent"));
            string path = (string)RegistrationCall("ReceiptPath", directory, installation);
            File.WriteAllText(path, content);
            Assert.Catch(() => RegistrationCall("Read", directory, installation));
            Assert.That(File.ReadAllText(path), Is.EqualTo(content));
        }
        finally { Directory.Delete(directory, true); }
    }

    [Test]
    public void ChangedInstalledBinaryRejectsRegisteredPairBeforeOpeningSnapshotFiles()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string installation = Path.Combine(directory, "Game_Data", "Persistent");
        Directory.CreateDirectory(installation);
        try
        {
            File.WriteAllBytes(Path.Combine(directory, "GameAssembly.dll"), new byte[] { 1, 2, 3 });
            string path = (string)RegistrationCall("ReceiptPath", directory, installation);
            var receipt = new { Schema = 1, PersistentPath = installation,
                InstalledBinarySha256 = new string('0', 64), BinaryPath = "absent-binary", MetadataPath = "absent-metadata",
                BinarySha256 = new string('1', 64), MetadataSha256 = new string('2', 64) };
            string content = Newtonsoft.Json.JsonConvert.SerializeObject(receipt);
            File.WriteAllText(path, content);
            var failure = Assert.Throws<InvalidDataException>(() => RegistrationCall("Read", directory, installation));
            Assert.That(failure.Message, Does.Contain("installation changed"));
            Assert.That(File.ReadAllText(path), Is.EqualTo(content));
        }
        finally { Directory.Delete(directory, true); }
    }

    [Test]
    public void PortedNativeProfileMatchesDecodedStaticTablesAndIsAdmissible()
    {
        var profile = LiveNativeCrowdProfile.PortedNative;
        Assert.That(profile.Receipt, Is.Not.Null);
        Assert.That(profile.Receipt.IsReferenceFixture, Is.False);
        Assert.That(profile.Palette.Count, Is.EqualTo(20));
        Assert.That(profile.DefaultColor.InColor, Is.EqualTo(Color.white));
        Assert.That(profile.ResolveColor("Pink01").InColor, Is.EqualTo(new Color(0xfe / 255f, 0xe4 / 255f, 0xfd / 255f, 1f)));
        Assert.That(profile.ResolveColor("Yellow02").OutColor, Is.EqualTo(new Color(0xda / 255f, 0xdc / 255f, 0x38 / 255f, 1f)));
        Assert.That(profile.ResolveColor("UnknownColor"), Is.EqualTo(profile.DefaultColor));
        Assert.That(profile.ColorCounts.Count, Is.EqualTo(12));
        Assert.That(profile.ShaderTable.Count, Is.EqualTo(12));
        Assert.That(profile.DivisionTable.Count, Is.EqualTo(50));
        Assert.That(profile.ScoreResource(1001, 1), Is.EqualTo("Live/MusicScores/m1001/m1001_cyalume"));
        Assert.That(profile.TextureResource(1001, 2, null), Is.EqualTo("Live/Cyalume/m1001/tex_live_cyalume_m1001_002"));
    }

    [Test]
    public void ReadForPlaybackWorksWithoutMetadataOrDumpingAndSurvivesLauncherUpdates()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string installation = Path.Combine(directory, "Game_Data", "Persistent");
        Directory.CreateDirectory(installation);
        try
        {
            File.WriteAllBytes(Path.Combine(directory, "GameAssembly.dll"), new byte[] { 1, 2, 3 });
            string receipts = Path.Combine(directory, "receipts");
            var method = typeof(LiveNativeCrowdProfile).GetMethod("ReadForPlaybackFromDirectory", BindingFlags.Static | BindingFlags.NonPublic);
            var playback = (LiveNativeCrowdProfile)method.Invoke(null, new object[] { receipts, installation });
            Assert.That(playback, Is.SameAs(LiveNativeCrowdProfile.PortedNative));

            string path = (string)RegistrationCall("ReceiptPath", receipts, installation);
            Directory.CreateDirectory(receipts);
            var receipt = new { Schema = 1, PersistentPath = installation,
                InstalledBinarySha256 = new string('0', 64), BinaryPath = Path.Combine(directory, "absent.dll"),
                MetadataPath = Path.Combine(directory, "absent.dat"),
                BinarySha256 = new string('1', 64), MetadataSha256 = new string('2', 64) };
            string content = Newtonsoft.Json.JsonConvert.SerializeObject(receipt);
            File.WriteAllText(path, content);

            var afterStale = (LiveNativeCrowdProfile)method.Invoke(null, new object[] { receipts, installation });
            Assert.That(afterStale, Is.SameAs(LiveNativeCrowdProfile.PortedNative));
            Assert.That(File.ReadAllText(path), Is.EqualTo(content));
            Assert.Throws<InvalidDataException>(() => RegistrationCall("Read", receipts, installation));
        }
        finally { Directory.Delete(directory, true); }
    }

    [Test]
    public void FailedNativeSourceRegistrationLeavesPriorRecordIntact()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string installation = Path.Combine(directory, "Game_Data", "Persistent");
        Directory.CreateDirectory(installation);
        try
        {
            File.WriteAllBytes(Path.Combine(directory, "GameAssembly.dll"), new byte[] { 1, 2, 3 });
            string path = (string)RegistrationCall("ReceiptPath", directory, installation);
            File.WriteAllText(path, "prior registration");
            Assert.Throws<FileNotFoundException>(() => RegistrationCall("Register", directory, installation,
                Path.Combine(directory, "missing.dll"), Path.Combine(directory, "missing.dat")));
            Assert.That(File.ReadAllText(path), Is.EqualTo("prior registration"));
        }
        finally { Directory.Delete(directory, true); }
    }

    [Test]
    public void NonReadableCrowdTextureCopiesEveryGpuMipWithoutChangingBorrowedSampler()
    {
        var source = Own(new Texture2D(8, 4, TextureFormat.RGBA32, 4, false));
        source.wrapMode = TextureWrapMode.Clamp; source.filterMode = FilterMode.Point; source.anisoLevel = 2;
        for (int mip = 0; mip < source.mipmapCount; mip++)
        {
            int width = Math.Max(1, source.width >> mip), height = Math.Max(1, source.height >> mip);
            var pixels = Enumerable.Range(0, width * height).Select(i => new Color32(
                (byte)(17 + i * 3), (byte)(29 + mip * 41), (byte)(91 + i * 5), (byte)(121 + mip * 13))).ToArray();
            source.SetPixels32(pixels, mip);
        }
        source.Apply(false, true);
        var method = typeof(LiveNativeCrowdSession).GetMethod("CopyTexture", BindingFlags.Static | BindingFlags.NonPublic);
        Texture2D copy;
        try { copy = Own((Texture2D)method.Invoke(null, new object[] { source })); }
        catch (TargetInvocationException error)
        { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw(); throw; }
        Assert.That(copy, Is.Not.SameAs(source)); Assert.That(copy.isReadable, Is.False);
        Assert.That(copy.graphicsFormat, Is.EqualTo(source.graphicsFormat)); Assert.That(copy.mipmapCount, Is.EqualTo(4));
        Assert.That(copy.wrapMode, Is.EqualTo(TextureWrapMode.Repeat)); Assert.That(source.wrapMode, Is.EqualTo(TextureWrapMode.Clamp));
        Assert.That(copy.filterMode, Is.EqualTo(FilterMode.Point)); Assert.That(copy.anisoLevel, Is.EqualTo(2));
        for (int mip = 0; mip < source.mipmapCount; mip++)
        {
            var original = UnityEngine.Rendering.AsyncGPUReadback.Request(source, mip);
            var copied = UnityEngine.Rendering.AsyncGPUReadback.Request(copy, mip);
            original.WaitForCompletion(); copied.WaitForCompletion();
            Assert.That(original.hasError || copied.hasError, Is.False);
            CollectionAssert.AreEqual(original.GetData<byte>().ToArray(), copied.GetData<byte>().ToArray(), "mip " + mip);
        }
        Assert.That(source.isReadable, Is.False);
    }
    [Test]
    public void PatternIdentityUsesBothResolvedColorsAndNotNames()
    {
        var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0), Row(100, first: "alias"), Row(200, first: "b")), Profile());
        Assert.That(score.Patterns.Count, Is.EqualTo(2));
        Assert.That(score.Rows.Select(r => r.PatternId), Is.EqualTo(new[] { 0, 0, 1 }));
    }
    [Test]
    public void UnknownAndEmptyPaletteColumnsUseNativeDefault()
    {
        var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0, pattern: "Line2", first: "absent", second: "")), Profile());
        Assert.That(score.Rows[0].Colors[0].InColor, Is.EqualTo(Color.white));
        Assert.That(score.Rows[0].Colors[1].OutColor, Is.EqualTo(Color.white));
    }
    [Test]
    public void FirstRowSelectsTextureColorModeAndDuplicateTimeLastWins()
    {
        var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0), Row(0, pattern: "Random2")), Profile());
        Assert.That(score.UsesTextureColors, Is.False);
        Assert.That(score.FindRow(0), Is.EqualTo(1));
        var random = LiveNativeCrowdChoreography.Parse(Csv(Row(0, pattern: "Random2"), Row(100)), Profile());
        Assert.That(random.UsesTextureColors, Is.True);
    }
    [Test]
    public void NativeMobColorUsesFinalSetMobColorRowNotCurrentMovement()
    {
        var profile = Profile(); var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0), Row(200, pattern: "SetMobColor", first: "b")), profile);
        Assert.That(score.Patterns.Count, Is.EqualTo(1));
        Assert.That(score.InitialMobColor, Is.EqualTo(profile.ResolveColor("b").InColor));
    }
    [Test]
    public void MeshColorUsesLineGreenDivRedAndPreservesAlpha()
    {
        var profile = Profile();
        var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0, pattern: "Line2")), profile);
        Color[] source = { new Color(.1f, .9f, 0, .25f), new Color(.9f, .1f, 0, .7f) };
        var line = score.BuildVertexColors(source, score.Patterns[0], 5);
        var div = score.BuildVertexColors(source, score.Patterns[0], 7);
        Assert.That(line[0].r, Is.EqualTo((.7f + .6f) * .8f).Within(1e-6));
        Assert.That(div[0].r, Is.EqualTo((.2f + .1f) * .8f).Within(1e-6));
        Assert.That(line[0].a, Is.EqualTo(.25f)); Assert.That(line[1].a, Is.EqualTo(.7f));
        // Native0x4E42699 indexes the combined division table, not an independently
        // clamped 1..10 group. Encoded zero with two colors reaches the previous row's end.
        var zero = score.BuildVertexColors(new[] { new Color(0, 0, 0, 1) }, score.Patterns[0], 5);
        Assert.That(zero[0].r, Is.EqualTo((.2f + .1f) * .8f).Within(1e-6));
        Assert.Throws<InvalidDataException>(() => score.BuildVertexColors(new[] { new Color(0, -2, 0, 1) }, score.Patterns[0], 5));
    }
    [Test]
    public void AudienceUvSpreadDrawsOnlyAtInclusiveAuthoredZBoundary()
    {
        var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0)), Profile()); int draws = 0;
        var vertices = new[] { Vector3.zero, new Vector3(0, 0, 4.9f), new Vector3(0, 0, 5f), new Vector3(0, 0, 6f), Vector3.zero };
        var uv = Enumerable.Repeat(new Vector2(.2f, .3f), vertices.Length).ToArray();
        var spread = score.SpreadAudienceUv(vertices, uv, (lo, hi) => { Assert.That(lo, Is.Zero); Assert.That(hi, Is.EqualTo(9)); return ++draws; });
        Assert.That(draws, Is.EqualTo(2));
        Assert.That(spread.Select(v => v.x), Is.EqualTo(new[] { .2f, .2f, .3f, .3f, .4f }).Within(1e-6));
        Assert.That(uv[4], Is.EqualTo(new Vector2(.2f, .3f)));
    }
    [Test]
    public void ObservedTickClockResetsOnNewMovementButPauseUsesPreviousAuthoredTimes()
    {
        var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0), Row(1000, "Uhoi"), Row(1500, "Pause", speed: "0")), Profile());
        var playback = new LiveNativeCrowdPlayback();
        Assert.That(playback.Sample(score, .8f, 8, out bool changed), Is.True); Assert.That(changed, Is.True); Assert.That(playback.Frame, Is.Zero);
        playback.Sample(score, .9f, 8, out changed); Assert.That(changed, Is.False); Assert.That(playback.Frame, Is.EqualTo(1));
        playback.Sample(score, 1.2f, 8, out changed); Assert.That(changed, Is.True); Assert.That(playback.Frame, Is.Zero);
        playback.Sample(score, 1.6f, 8, out changed); Assert.That(changed, Is.False); Assert.That(playback.Frame, Is.EqualTo(6));
        Assert.That(playback.OffsetY, Is.EqualTo(.25f));
        Assert.That(playback.Sample(score, -1, 8, out changed), Is.False); Assert.That(playback.Frame, Is.EqualTo(6), "Native before-first holds; no implicit reset.");
    }
    [Test]
    public void TextureOverrideUsesExactDictionaryAndOriginalPatternOrdinal()
    {
        var profile = Profile();
        Assert.That(profile.TextureResource(50, 2, new Dictionary<int, int> { { 2, 700 } }), Is.EqualTo("texture/50/700"));
        Assert.That(profile.TextureResource(50, 1, new Dictionary<int, int> { { 2, 700 } }), Is.EqualTo("texture/50/1"));
    }
    [Test]
    public void MobGlobalsRemainUnwrittenUntilRealTargetAndMultiplyRgba()
    {
        Color sentinel = new Color(.11f, .22f, .33f, .44f); Shader.SetGlobalColor(LiveNativeCrowdGlobals.MobColorProperty, sentinel);
        var globals = Lease(new LiveNativeCrowdGlobals(Profile()));
        var ambient = new Color(.3f, .4f, .5f, .6f); globals.SetAmbientColor(ambient);
        Assert.That(Shader.GetGlobalColor(LiveNativeCrowdGlobals.MobColorProperty), Is.EqualTo(sentinel));
        var target = Own(new GameObject("actual-mob")); Color mob = new Color(.9f, .8f, .7f, .6f);
        globals.InitializeMob(target, mob);
        Assert.That(Shader.GetGlobalColor(LiveNativeCrowdGlobals.MobColorProperty), Is.EqualTo(mob * ambient));
        globals.Dispose(); Assert.That(Shader.GetGlobalColor(LiveNativeCrowdGlobals.MobColorProperty), Is.EqualTo(sentinel));
    }
    [Test]
    public void RawGroupZeroAndDirtyWhileDisabledArePreserved()
    {
        var globals = Lease(new LiveNativeCrowdGlobals(Profile()));
        var info = new MobCyalumeUpdateInfo { GroupIndex = 0, Position = new Vector3(1, 2, 3), Rotation = Quaternion.identity, Scale = Vector3.one };
        globals.ApplyMobControl(ref info); Assert.That(globals.MobDirty, Is.False);
        globals.InitializeCyalume(false); globals.ApplyCyalumeControl(ref info); globals.Flush();
        Assert.That(globals.CyalumeDirty, Is.True);
        Assert.That(globals.CyalumeMatrix(0), Is.EqualTo(Matrix4x4.TRS(info.Position, info.Rotation, info.Scale)));
        Assert.That(globals.CyalumeMatrix(1), Is.EqualTo(Matrix4x4.identity));
        globals.SetCyalumeEnabled(true); globals.Flush(); Assert.That(globals.CyalumeDirty, Is.False);
    }
    [Test]
    public void CrowdBindingBorrowsExistingSlotClonesMeshesAndRestoresUnselectedRenderer()
    {
        var profile = Profile(); var score = LiveNativeCrowdChoreography.Parse(Csv(Row(0)), profile);
        var root = Own(new GameObject("controller")); root.transform.position = new Vector3(2, 3, 4);
        var selected = Own(new GameObject("selected_d")); selected.transform.SetParent(root.transform, false);
        var unused = Own(new GameObject("unselected_r")); unused.transform.SetParent(root.transform, false);
        var renderer = selected.AddComponent<MeshRenderer>(); var other = unused.AddComponent<MeshRenderer>(); other.enabled = true;
        var material = Own(new Material(LiveNativeCrowdShaderLibrary.Require(LiveNativeCrowdShaderLibrary.NativeDefault)));
        renderer.sharedMaterials = new[] { material, material }; other.sharedMaterial = material;
        var mesh = Own(new Mesh { name = "authored_d" }); mesh.vertices = new[] { Vector3.zero, Vector3.right, Vector3.up };
        mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.up }; mesh.colors = Enumerable.Repeat(new Color(.1f, .2f, 0, .4f), 3).ToArray(); mesh.triangles = new[] { 0, 1, 2 };
        var filter = selected.AddComponent<MeshFilter>(); filter.sharedMesh = mesh;
        var previous = Lease(RendererMaterialLease.Acquire(renderer, 0)); Material sharedClone = previous.Material;
        var globals = Lease(new LiveNativeCrowdGlobals(profile));
        var binding = Lease(new LiveNativeCrowdBinding(root.transform, new Renderer[] { renderer, other }, new Renderer[] { renderer }, null,
            8, false, new Vector3(5, 6, 7), score, _ => Texture2D.whiteTexture, globals, (lo, hi) => lo));
        Assert.That(renderer.sharedMaterial, Is.SameAs(sharedClone)); Assert.That(filter.sharedMesh, Is.Not.SameAs(mesh)); Assert.That(other.enabled, Is.False);
        binding.Publish(score, .5f, true, false); Assert.That(filter.sharedMesh.colors[0].a, Is.EqualTo(.4f));
        Assert.That(mesh.colors[0].r, Is.EqualTo(.1f)); Assert.That(root.transform.position, Is.EqualTo(new Vector3(7, 9, 11)));
        binding.Dispose(); Assert.That(filter.sharedMesh, Is.SameAs(mesh)); Assert.That(renderer.sharedMaterial, Is.SameAs(sharedClone));
        Assert.That(other.enabled, Is.True); Assert.That(root.transform.position, Is.EqualTo(new Vector3(2, 3, 4)));
        previous.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(material)); Assert.That(renderer.sharedMaterials[1], Is.SameAs(material));
    }
    [Test]
    public void OwnershipMarkerExcludesOnlyItsExactSubtree()
    {
        var stage = Own(new GameObject("stage")); var crowd = Own(new GameObject("crowd")); crowd.transform.SetParent(stage.transform, false);
        var unrelated = stage.AddComponent<MeshRenderer>(); var renderer = crowd.AddComponent<MeshRenderer>();
        var marker = crowd.AddComponent<LiveNativeCrowdRoot>();
        typeof(LiveNativeCrowdRoot).GetField("Owner", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(marker, this);
        Assert.That(LiveNativeCrowdSession.IsOwnedRenderer(renderer), Is.True); Assert.That(LiveNativeCrowdSession.IsOwnedRenderer(unrelated), Is.False);
    }
    [Test]
    public void ForeignGlobalWritesArePreservedAndRebasedPerPublication()
    {
        var target = Own(new GameObject("mob-target"));
        var globals = Lease(new LiveNativeCrowdGlobals(Profile()));
        globals.InitializeMob(target, Color.white); globals.InitializeCyalume(true); globals.Flush();
        Color foreign = new Color(.12f, .23f, .34f, .45f);
        Shader.SetGlobalColor(LiveNativeCrowdGlobals.MobColorProperty, foreign);
        var foreignMatrices = Enumerable.Repeat(Matrix4x4.Scale(new Vector3(2, 3, 4)), 11).ToArray();
        Shader.SetGlobalMatrixArray(LiveNativeCrowdGlobals.MobMatrixProperty, foreignMatrices);
        // Our next color write captures the foreign value as its new baseline.
        globals.SetAmbientColor(Color.red);
        globals.Dispose();
        Assert.That(Shader.GetGlobalColor(LiveNativeCrowdGlobals.MobColorProperty), Is.EqualTo(foreign));
        Assert.That(Shader.GetGlobalMatrixArray(LiveNativeCrowdGlobals.MobMatrixProperty), Is.EqualTo(foreignMatrices));
    }
    [Test]
    public void MaskSnapshotsDoNotFollowMutableLiveArrayOrOverwriteForeignMask()
    {
        var target = Own(new GameObject("mob-target")); var globals = Lease(new LiveNativeCrowdGlobals(Profile()));
        globals.InitializeMob(target, Color.white); globals.InitializeCyalume(true);
        var live = Enumerable.Repeat(new Vector4(1, 2, 3, 4), 10).ToArray();
        globals.SetAudienceWorldPositionArray(live, true); globals.SetAmbientColor(Color.white);
        live[0] = new Vector4(5, 6, 7, 8); // Native mob follows this on the next color publication.
        Assert.That(Shader.GetGlobalVectorArray(LiveNativeCrowdGlobals.MobMaskProperty)[0], Is.EqualTo(new Vector4(1, 2, 3, 4)));
        globals.SetAmbientColor(Color.white);
        Assert.That(Shader.GetGlobalVectorArray(LiveNativeCrowdGlobals.MobMaskProperty)[0], Is.EqualTo(live[0]));
        var foreign = Enumerable.Repeat(new Vector4(9, 10, 11, 12), 10).ToArray();
        Shader.SetGlobalVectorArray(LiveNativeCrowdGlobals.MobMaskProperty, foreign);
        globals.Dispose();
        Assert.That(Shader.GetGlobalVectorArray(LiveNativeCrowdGlobals.MobMaskProperty), Is.EqualTo(foreign));
    }
    [Test]
    public void ShortMaskPublicationRetainsUnityArrayLengthAndReportsLimitation()
    {
        var baseline = Enumerable.Repeat(new Vector4(8, 7, 6, 5), 10).ToArray();
        Shader.SetGlobalVectorArray(LiveNativeCrowdGlobals.CyalumeMaskProperty, baseline);
        var globals = Lease(new LiveNativeCrowdGlobals(Profile())); globals.InitializeCyalume(true);
        globals.SetAudienceWorldPositionArray(new[] { Vector4.one }, true);
        Assert.That(Shader.GetGlobalVectorArray(LiveNativeCrowdGlobals.CyalumeMaskProperty).Length, Is.EqualTo(10));
        Assert.That(globals.ArrayAllocationRestorationLimited, Is.True);
        globals.Dispose(); Assert.That(Shader.GetGlobalVectorArray(LiveNativeCrowdGlobals.CyalumeMaskProperty), Is.EqualTo(baseline));
    }
    [Test]
    public void AuthoredContextUsesNamedPhaseOptionsAndFirstMatchingReservedDressOverride()
    {
        var settings = LiveSettingsParser.Parse("id,type,param1,param2,param3,param4,param5\n"
            + "1,6,,,,,\n2,8,lyrics,CyAlUmE,,,\n3,7,,,,,\n4,9,lyrics,,,,\n"
            + "5,16,0,3,0,101,20\n6,16,0,4,1,101,0\n7,16,1,9,2,102,30\n8,10,motionA,,,,\n");
        var main = Own(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>()); main.SheetType = LiveTimelineDefine.SheetIndex.MainLive;
        var op = Own(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>()); op.SheetType = LiveTimelineDefine.SheetIndex.PreLiveSkit;
        var ed = Own(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>()); ed.SheetType = LiveTimelineDefine.SheetIndex.AfterLiveSkit;
        var selection = new LiveTimelineSheetSelection(new[] { main, op, ed }, 0);
        var context = LiveNativeCrowdContext.FromSettings(settings, selection, new[] { new LivePerformer(101, new[] { 10, 20 }), new LivePerformer(102, new[] { 30, 40 }) });
        Assert.That(context.ScorePhases, Is.EqualTo(new[] { 1, 0 }), "ED needs cyalume option, not just a sheet or lyrics/AudienceAnimation.");
        Assert.That(context.TextureOverrides[0], Is.EqualTo(3), "First admitted target wins; second reserved dress counts.");
        Assert.That(context.TextureOverrides[1], Is.EqualTo(9), "Position2 is one-based.");
    }
    [Test]
    public void AllThreeProductionCrowdShadersResolveDistinctSourcesAndProjectorPasses()
    {
        foreach (string name in LiveNativeCrowdShaderLibrary.NativeFamilies)
        {
            Shader shader = LiveNativeCrowdShaderLibrary.Require(name); Assert.That(shader.name, Is.EqualTo(LiveNativeCrowdShaderLibrary.Prefix + name));
            var material = Own(new Material(shader)); Assert.That(material.FindPass("Projector"), Is.GreaterThanOrEqualTo(0));
            Assert.That(material.HasProperty("_MainTex"), Is.True);
        }
    }
}
