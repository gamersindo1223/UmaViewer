using System;
using System.IO;
using System.Security.Cryptography;
using Gallop.Live;
using Gallop.RenderPipeline;
using Mono.Data.Sqlite;
using NUnit.Framework;
using UnityEngine;

// CPU/native-contract tests. No scene, camera, pipeline, shader import or original setting is changed.
// Geometry fixture values are deliberately synthetic; native constants are cited in the provider.
public sealed class LiveNativeQualityContextTests
{
    static LiveNativeQualityContext Context(LiveNativeGameQuality quality = LiveNativeGameQuality.Normal,
        LiveGraphics3DQuality mode = LiveGraphics3DQuality.None,
        LiveNativeQualityContext.InitializedSettings initialized = null)
        => LiveNativeQualityContext.Create(quality, mode, new Vector2Int(1921, 1081), false, true, false, initialized);

    static bool[] Flags(LiveNativeLiveFlags value) => new[]
    {
        value.IsMonitor, value.IsRealShadow, value.IsProjector, value.IsReflection,
        value.IsMonitorCamera, value.IsLensflare, value.IsMirrorScan, value.IsCameraShake, value.IsMob2D
    };

    [Test]
    public void IndependentNativeEnumOrdinalsAreNotAQualityLadderOrBlurResolution()
    {
        Assert.That((int)LiveNativeGameQuality.None, Is.EqualTo(0));
        Assert.That((int)LiveNativeGameQuality.Light, Is.EqualTo(1));
        Assert.That((int)LiveNativeGameQuality.Normal, Is.EqualTo(2));
        Assert.That((int)LiveNativeGameQuality.Rich, Is.EqualTo(3));
        Assert.That((int)LiveGraphics3DQuality.None, Is.EqualTo(0));
        Assert.That((int)LiveGraphics3DQuality.Light, Is.EqualTo(1));
        Assert.That((int)LiveGraphics3DQuality.Normal, Is.EqualTo(2));
        Assert.That((int)LiveGraphics3DQuality.Resolution4k, Is.EqualTo(3));
        Assert.That((int)LiveNativeGraphicsQuality.Toon1280x2, Is.EqualTo(1));
        Assert.That((int)LiveNativeGraphicsQuality.Toon1280x4, Is.EqualTo(2));
        Assert.That((int)LiveNativeGraphicsQuality.ToonFull, Is.EqualTo(3));
        Assert.That((int)LiveNativeVirtualResolutionStandard.Horizontal, Is.EqualTo(0));
        Assert.That((int)LiveNativeVirtualResolutionStandard.Vertical, Is.EqualTo(1));
        var rich = Context(LiveNativeGameQuality.Rich, LiveGraphics3DQuality.None);
        Assert.That(rich.PostQuality.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.None));
    }

    [TestCase(LiveNativeGameQuality.None, false, .8f)]
    [TestCase(LiveNativeGameQuality.Light, false, .8f)]
    [TestCase(LiveNativeGameQuality.Normal, true, 1f)]
    [TestCase(LiveNativeGameQuality.Rich, true, 1f)]
    public void SettledLiveMatrixIncludesLightCoroutineBloomRestoration(LiveNativeGameQuality quality, bool normal, float scale)
    {
        //0x49F0560/0x49F06C0/0x4A01F90/0x4A01A60: None follows light on scene entry.
        var c = Context(quality);
        Assert.That(Flags(c.LiveFlags), Is.All.EqualTo(normal));
        Assert.That(c.PostQuality.Bloom, Is.True);
        Assert.That(c.PostQuality.Dof, Is.True);
        Assert.That(c.PostQuality.Diffusion, Is.True);
        Assert.That(c.PostQuality.Film, Is.True);
        Assert.That(c.PostQuality.Radial, Is.True);
        Assert.That(c.PostQuality.ColorCorrection, Is.True); // Preserved .cctor gate, not overwritten by light.
        Assert.That(c.PostQuality.Fog, Is.EqualTo(normal));
        Assert.That(c.PostQuality.Tilt, Is.EqualTo(normal));
        Assert.That(c.ResolutionScale, Is.EqualTo(scale));
        Assert.That(c.ResolutionScale2D, Is.EqualTo(scale));
        Assert.That(c.FlexibleResolutionScale, Is.EqualTo(1f));
        Assert.That(c.IsMsaa, Is.EqualTo(normal));
        Assert.That(c.GraphicsQuality, Is.EqualTo(LiveNativeGraphicsQuality.Toon1280x2));
        Assert.That(c.VirtualResolution3D, Is.EqualTo(normal ? new Vector2Int(1920, 1080) : new Vector2Int(1536, 864)));
    }

    [Test]
    public void NativeDefaultIsDeliberateConstructorPolicyNotNormal3DOrSavedPreferences()
    {
        var c = LiveNativeQualityContext.NativeDefault(new Vector2Int(800, 600), false, true, false);
        Assert.That(c.GameQuality, Is.EqualTo(LiveNativeGameQuality.Normal));
        Assert.That(c.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.None));
        Assert.That(LiveNativeQualityContext.NativeDefaultEnableLive4K, Is.False);
        Assert.That(c.RequestedOutputSize, Is.EqualTo(new Vector2Int(800, 600)));
        Assert.That(c.LogicalScreenSize, Is.EqualTo(new Vector2Int(1920, 1080)));
        Assert.That(c.VirtualResolution3D, Is.EqualTo(new Vector2Int(1920, 1080)));
        Assert.That(Flags(c.LiveFlags), Is.All.True);
    }

    [Test]
    public void FourKAndLargerOutputsNeverBypassLightLiveRestrictions()
    {
        var c = LiveNativeQualityContext.Create(LiveNativeGameQuality.Light, LiveGraphics3DQuality.Resolution4k,
            new Vector2Int(7680, 4320), false, true, false);
        Assert.That(Flags(c.LiveFlags), Is.All.False);
        Assert.That(c.PostQuality.Fog || c.PostQuality.Tilt || c.IsMsaa, Is.False);
        Assert.That(c.PostQuality.Bloom && c.PostQuality.Dof && c.PostQuality.Diffusion, Is.True);
        Assert.That(c.VirtualResolution3D, Is.EqualTo(new Vector2Int(3072, 1728)));
        var smaller = c.WithOutput(new Vector2Int(641, 359), false, true, false);
        Assert.That(smaller.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.Resolution4k));
        Assert.That(Flags(smaller.LiveFlags), Is.All.False);
    }

    [TestCase(1921, 1081, false, true, 1920, 1080)]
    [TestCase(1921, 1081, true, true, 1440, 1920)]
    [TestCase(1081, 1921, false, false, 1080, 1920)]
    [TestCase(1921, 1081, true, false, 1920, 1080)]
    [TestCase(800, 800, false, false, 1080, 1920)]
    public void LogicalScreenIsNotTheBackbufferAndUsesTheNativeWindowFlags(int width, int height,
        bool vertical, bool landscapeHost, int expectedWidth, int expectedHeight)
    {
        Assert.That(LiveNativeQualityContext.GetNativeLogicalScreenSize(new Vector2Int(width, height), vertical, landscapeHost),
            Is.EqualTo(new Vector2Int(expectedWidth, expectedHeight)));
    }

    [TestCase(false, false, 1440, 810)]
    [TestCase(false, true, 1440, 1920)]
    [TestCase(true, false, 2160, 1215)]
    [TestCase(true, true, 2160, 2880)]
    public void PortraitHostAndFullPortraitAreDifferentNativeBranches(bool fourK, bool fullPortrait, int width, int height)
    {
        var c = LiveNativeQualityContext.Create(LiveNativeGameQuality.Normal,
            fourK ? LiveGraphics3DQuality.Resolution4k : LiveGraphics3DQuality.None,
            new Vector2Int(1920, 1080), true, true, fullPortrait);
        Assert.That(c.LogicalScreenSize, Is.EqualTo(new Vector2Int(1440, 1920)));
        Assert.That(c.VirtualResolution3D, Is.EqualTo(new Vector2Int(width, height)));
        Assert.That(c.PostQuality.IsVertical, Is.True);
    }

    [TestCase(LiveGraphics3DQuality.None)]
    [TestCase(LiveGraphics3DQuality.Light)]
    [TestCase(LiveGraphics3DQuality.Normal)]
    public void ExplicitSourceSizedScreenRetainsOddDimensionsWithoutInventingNormalUpscale(LiveGraphics3DQuality mode)
    {
        var c = Context(mode: mode, initialized: new LiveNativeQualityContext.InitializedSettings
        { LogicalScreenSize = new Vector2Int(1001, 563) });
        Assert.That(c.VirtualResolution3D, Is.EqualTo(new Vector2Int(1001, 563)));
        // Post uses the actual source buffer, not the logical screen or monitor-size helper.
        Assert.That(c.PostQuality.DofSize(1001, 563), Is.EqualTo(new Vector2Int(500, 281)));
        Assert.That(c.PostQuality.BloomSize(1001, 563), Is.EqualTo(new Vector2Int(250, 140)));
    }

    [Test]
    public void FourKPostBranchIsExplicitAndDoesNotUseActualLargeOutputToSelectIt()
    {
        var ordinary = Context(mode: LiveGraphics3DQuality.Normal);
        var fourK = Context(mode: LiveGraphics3DQuality.Resolution4k);
        Assert.That(ordinary.PostQuality.DofSize(3840, 2160), Is.EqualTo(new Vector2Int(1920, 1080)));
        Assert.That(fourK.PostQuality.DofSize(1001, 563), Is.EqualTo(new Vector2Int(640, 360)));
        Assert.That(fourK.PostQuality.BloomSize(1001, 563, new Vector2Int(641, 361)), Is.EqualTo(new Vector2Int(320, 180)));
        var portrait = fourK.WithOutput(new Vector2Int(563, 1001), true, false, true);
        Assert.That(portrait.PostQuality.DofSize(563, 1001), Is.EqualTo(new Vector2Int(360, 640)));
        Assert.That(portrait.PostQuality.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.Resolution4k));
    }

    [Test]
    public void FourKNormalizesShortSideAndIgnoresFlexibleScaleButAppliesGameScale()
    {
        var c = Context(mode: LiveGraphics3DQuality.Resolution4k,
            initialized: new LiveNativeQualityContext.InitializedSettings
            { LogicalScreenSize = new Vector2Int(1200, 900), FlexibleResolutionScale = .7f });
        Assert.That(c.VirtualResolution3D, Is.EqualTo(new Vector2Int(2880, 2160)));
        Assert.That(c.GetVirtualResolution3D(true), Is.EqualTo(new Vector2Int(2880, 1620)));
        var scaled = Context(mode: LiveGraphics3DQuality.Resolution4k,
            initialized: new LiveNativeQualityContext.InitializedSettings
            { LogicalScreenSize = new Vector2Int(1200, 900), FlexibleResolutionScale = .7f, ResolutionScale = .8f });
        Assert.That(scaled.VirtualResolution3D, Is.EqualTo(new Vector2Int(2304, 1728)));
    }

    [TestCase(1000, 992, 558)] //62.5 rounds to even62.
    [TestCase(1016, 1024, 576)] //63.5 rounds to even64.
    public void ForcedWideUsesNearestEvenWidthSixteenthsNotFloorOrCeiling(int sourceWidth, int width, int height)
    {
        var c = Context(initialized: new LiveNativeQualityContext.InitializedSettings
        { LogicalScreenSize = new Vector2Int(sourceWidth, 751) });
        Assert.That(c.GetVirtualResolution3D(true), Is.EqualTo(new Vector2Int(width, height)));
    }

    [Test]
    public void ThreeDNoneToonFullBypassesScreenAndFlexibleScaleButExplicitNormalDoesNot()
    {
        var fields = new LiveNativeQualityContext.InitializedSettings
        { GraphicsQuality = LiveNativeGraphicsQuality.ToonFull, FlexibleResolutionScale = .8f };
        var none = Context(initialized: fields);
        var normal = Context(mode: LiveGraphics3DQuality.Normal, initialized: fields);
        Assert.That(none.GetVirtualResolution3D(new Vector2Int(1000, 500)), Is.EqualTo(new Vector2Int(1000, 500)));
        Assert.That(normal.GetVirtualResolution3D(new Vector2Int(1000, 500)), Is.EqualTo(new Vector2Int(1728, 864)));
    }

    [Test]
    public void ExplicitAspectScaleUsesNativeWidthHeightSelection()
    {
        var c = Context();
        Assert.That(c.GetVirtualResolution3D(new Vector2Int(1600, 1200)), Is.EqualTo(new Vector2Int(1920, 1440)));
        Assert.That(c.GetVirtualResolution3D(new Vector2Int(2400, 1000)), Is.EqualTo(new Vector2Int(2592, 1080)));
    }

    [Test]
    public void InitializedSnapshotPreservesIndependentFlagsAndCopiesRatherThanRetainingMutableCarrier()
    {
        var flags = new LiveNativeLiveFlags(true, false, true, false, false, true, false, true, false);
        var fields = new LiveNativeQualityContext.InitializedSettings
        {
            LiveFlags = flags,
            PostGates = new LiveNativePostGates(false, true, false, true, false, true, false, false),
            ResolutionScale = .75f, ResolutionScale2D = .9f, FlexibleResolutionScale = .8f, IsMsaa = false
        };
        var c = Context(initialized: fields);
        fields.LiveFlags = default(LiveNativeLiveFlags);
        fields.ResolutionScale = 1;
        Assert.That(Flags(c.LiveFlags), Is.EqualTo(Flags(flags)));
        Assert.That(c.LiveFlags.IsMonitor, Is.True);
        Assert.That(c.LiveFlags.IsMonitorCamera, Is.False); //Independent enable vs resolution quality.
        Assert.That(c.PostQuality.Bloom, Is.False);
        Assert.That(c.PostQuality.Dof, Is.True);
        Assert.That(c.PostQuality.ColorCorrection, Is.False);
        Assert.That(c.ResolutionScale, Is.EqualTo(.75f));
        Assert.That(c.ResolutionScale2D, Is.EqualTo(.9f));
        Assert.That(c.VirtualResolution3D, Is.EqualTo(new Vector2Int(1152, 648)));
        var moved = c.WithOutput(new Vector2Int(900, 1200), true, false, true);
        Assert.That(Flags(moved.LiveFlags), Is.EqualTo(Flags(flags)));
        Assert.That(moved.PostQuality.Dof, Is.True);
        Assert.That(moved.PostQuality.ColorCorrection, Is.False);
        Assert.That(moved.PostQuality.IsVertical, Is.True);
    }

    [Test]
    public void SameHostResizePreservesLogicalOverrideAndIndependentQuality()
    {
        var initialized = new LiveNativeQualityContext.InitializedSettings
        {
            LogicalScreenSize = new Vector2Int(1001, 563),
            LiveFlags = new LiveNativeLiveFlags(true, false, true, false, false, true, false, true, false),
            ResolutionScale = .75f, IsMsaa = false
        };
        var original = Context(initialized: initialized);
        var resized = original.WithOutput(new Vector2Int(513, 917));
        Assert.That(resized.InitializedLogicalScreenSize, Is.EqualTo(initialized.LogicalScreenSize));
        Assert.That(resized.LogicalScreenSize, Is.EqualTo(original.LogicalScreenSize));
        Assert.That(resized.VirtualResolution3D, Is.EqualTo(original.VirtualResolution3D));
        Assert.That(resized.IsLandscapeMode, Is.True);
        Assert.That(resized.IsVertical, Is.False, "Explicit landscape-host orientation does not follow output aspect.");
        Assert.That(resized.IsMsaa, Is.False);
        Assert.That(Flags(resized.LiveFlags), Is.EqualTo(Flags(original.LiveFlags)));
        Assert.That(resized.RequestedOutputSize, Is.EqualTo(new Vector2Int(513, 917)));
    }

    [Test]
    public void SameWindowResizeRecomputesNativeOrientationWithoutFreezingAlgorithmicSize()
    {
        var original = LiveNativeQualityContext.NativeDefault(new Vector2Int(901, 517), false, false, true);
        var portrait = original.WithOutput(new Vector2Int(517, 901));
        Assert.That(portrait.InitializedLogicalScreenSize, Is.Null);
        Assert.That(portrait.LogicalScreenSize, Is.EqualTo(new Vector2Int(1080, 1920)));
        Assert.That(portrait.IsVertical && portrait.IsFullPortrait, Is.True);
        var landscape = portrait.WithOutput(new Vector2Int(903, 519));
        Assert.That(landscape.LogicalScreenSize, Is.EqualTo(new Vector2Int(1920, 1080)));
        Assert.That(landscape.IsVertical, Is.False);
        Assert.That(landscape.GameQuality, Is.EqualTo(original.GameQuality));
        Assert.That(landscape.PostQuality.Graphics3DQuality, Is.EqualTo(original.PostQuality.Graphics3DQuality));
    }

    [TestCase(1920, 1080, false, LiveNativeVirtualResolutionStandard.Vertical)]
    [TestCase(1920, 1200, false, LiveNativeVirtualResolutionStandard.Horizontal)]
    [TestCase(2560, 1080, false, LiveNativeVirtualResolutionStandard.Vertical)]
    [TestCase(1080, 1920, true, LiveNativeVirtualResolutionStandard.Vertical)]
    [TestCase(1000, 2000, true, LiveNativeVirtualResolutionStandard.Horizontal)]
    public void VirtualStandardIsTheRoundedAspectComparisonNotOrientation(int width, int height, bool vertical,
        LiveNativeVirtualResolutionStandard expected)
        => Assert.That(LiveNativeQualityContext.GetVirtualResolutionStandard(new Vector2Int(width, height), vertical), Is.EqualTo(expected));

    [Test]
    public void Virtual2DUsesOldBasisForSmallOutputsAndFloorBeforeSeparate2DScale()
    {
        var c = Context();
        Assert.That(c.GetVirtualResolution(new Vector2Int(3840, 2160)), Is.EqualTo(new Vector2Int(1920, 1080)));
        Assert.That(c.GetVirtualResolution(new Vector2Int(1280, 720)), Is.EqualTo(new Vector2Int(1280, 720)));
        Assert.That(c.GetVirtualResolution(new Vector2Int(2560, 1080)), Is.EqualTo(new Vector2Int(2560, 1080)));
        var fields = new LiveNativeQualityContext.InitializedSettings { FlexibleResolutionScale = .7f, ResolutionScale2D = .5f };
        var scaled = Context(initialized: fields);
        Assert.That(scaled.GetVirtualResolution(new Vector2Int(1003, 501)), Is.EqualTo(new Vector2Int(351, 175)));
    }

    [Test]
    public void NativeNominalWidthHelpersAreNotUsedAsCameraBufferSizes()
    {
        Assert.That(Context().GetVirtualResolutionWidth3D(), Is.EqualTo(720));
        Assert.That(Context(mode: LiveGraphics3DQuality.Light).GetVirtualResolutionWidth3D(), Is.EqualTo(720));
        Assert.That(Context(mode: LiveGraphics3DQuality.Normal).GetVirtualResolutionWidth3D(), Is.EqualTo(810));
        Assert.That(Context(mode: LiveGraphics3DQuality.Resolution4k).GetVirtualResolutionWidth3D(), Is.EqualTo(2160));
        Assert.That(LiveNativeQualityContext.VirtualResolution3DScaleFor3DTex, Is.EqualTo(1.5f));
        Assert.That(LiveNativeQualityContext.VirtualResolution3DScaleForFullSize, Is.EqualTo(1f));
    }

    [Test]
    public void InvalidModesAndSizesAreDiagnosedRatherThanSelectingAnEnabledFallback()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Context((LiveNativeGameQuality)9));
        Assert.Throws<ArgumentOutOfRangeException>(() => Context(mode: (LiveGraphics3DQuality)9));
        Assert.Throws<ArgumentOutOfRangeException>(() => LiveNativeQualityContext.NativeDefault(Vector2Int.zero, false, true, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => Context(initialized: new LiveNativeQualityContext.InitializedSettings { ResolutionScale = float.NaN }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Context(initialized: new LiveNativeQualityContext.InitializedSettings { ResolutionScale = 0 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Context(initialized: new LiveNativeQualityContext.InitializedSettings { FlexibleResolutionScale = .69f }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Context(initialized: new LiveNativeQualityContext.InitializedSettings { FlexibleResolutionScale = 1.01f }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Context(initialized: new LiveNativeQualityContext.InitializedSettings { LogicalScreenSize = new Vector2Int(-1, 3) }));
    }

    [Test]
    public void NativeDatabaseReadsOnlySavedGraphicsAndPreservesFileExactly()
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Option("GAME_QUALITY", "1"); fixture.Option("IS_ENABLE_LIVE_4K", "True");
            fixture.UnrelatedBlob();
            string before = Hash(fixture.Path); DateTime modified = File.GetLastWriteTimeUtc(fixture.Path);
            var saved = LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent);
            Assert.That(saved.GameQuality, Is.EqualTo(LiveNativeGameQuality.Light));
            Assert.That(saved.EnableLive4K, Is.True);
            Assert.That(saved.HasSavedGameQuality && saved.HasSavedEnableLive4K, Is.True);
            Assert.That(saved.SourceSha256, Is.EqualTo(before));
            Assert.That(Hash(fixture.Path), Is.EqualTo(before));
            Assert.That(File.GetLastWriteTimeUtc(fixture.Path), Is.EqualTo(modified));
            foreach (string suffix in new[] { "-wal", "-shm", "-journal" }) Assert.That(File.Exists(fixture.Path + suffix), Is.False);
            var context = LiveNativeQualityContext.FromSavedSettings(saved, new Vector2Int(1001, 563), false, true, false);
            Assert.That(context.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.Resolution4k));
            Assert.That(Flags(context.LiveFlags), Is.All.False);
        }
    }

    [Test]
    public void MissingSavedOverridesUseProvenConstructorDefaultsOnlyWithRecognizedGraphicsWitness()
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Witness(); fixture.UnrelatedBlob();
            var saved = LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent);
            Assert.That(saved.GameQuality, Is.EqualTo(LiveNativeGameQuality.Normal));
            Assert.That(saved.EnableLive4K, Is.False);
            Assert.That(saved.HasSavedGameQuality || saved.HasSavedEnableLive4K, Is.False);
            Assert.That(LiveNativeQualityContext.FromSavedSettings(saved, new Vector2Int(1001, 563), false, true, false).Graphics3DQuality,
                Is.EqualTo(LiveGraphics3DQuality.None));
        }
    }

    [TestCase("True", true)]
    [TestCase("False", false)]
    public void LiveStartupOrientationReadsSavedPreferenceIndependentlyFromQuality(string value, bool expected)
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Option("GAME_QUALITY", "2");
            fixture.Option("LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE", value);
            string before = Hash(fixture.Path);
            var saved = LiveNativeQualitySettingsReader.ReadDatabase(fixture.Path);
            Assert.That(saved.LiveStartOrientationLandscape, Is.EqualTo(expected));
            Assert.That(saved.HasSavedLiveStartOrientation, Is.True);
            Assert.That(saved.GameQuality, Is.EqualTo(LiveNativeGameQuality.Normal));
            Assert.That(Hash(fixture.Path), Is.EqualTo(before));
        }
    }

    [Test]
    public void EmptySupportedNativeTableHasNoSavedOverrides()
    {
        using (var fixture = new SavedFixture())
        {
            var saved = LiveNativeQualitySettingsReader.ReadDatabase(fixture.Path);
            Assert.That(saved.GameQuality, Is.EqualTo(LiveNativeGameQuality.Normal));
            Assert.That(saved.EnableLive4K, Is.False);
            Assert.That(saved.LiveStartOrientationLandscape, Is.True);
            Assert.That(saved.HasSavedLiveStartOrientation, Is.False);
        }
    }

    [Test]
    public void PopulatedUnknownEncodingDoesNotBecomeAnAbsentPreference()
    {
        using (var fixture = new SavedFixture())
        {
            fixture.UnrelatedBlob();
            Assert.Throws<NotSupportedException>(() => LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent));
            Assert.That(LiveNativeQualitySettingsReader.TryReadInstalled(fixture.Persistent, out var saved, out var reason), Is.False);
            Assert.That(saved, Is.Null);
            Assert.That(reason, Does.Contain("Explicit live native quality context required"));
        }
    }

    [TestCase("GAME_QUALITY", "4")]
    [TestCase("GAME_QUALITY", "invalid")]
    [TestCase("IS_ENABLE_LIVE_4K", "1")]
    [TestCase("IS_ENABLE_LIVE_4K", "not-bool")]
    [TestCase("LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE", "1")]
    [TestCase("LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE", "not-bool")]
    public void InvalidStoredGraphicsValuesAreNotReplacedWithDefaults(string key, string value)
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Option(key, value);
            Assert.Throws<InvalidDataException>(() => LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent));
        }
    }

    [TestCase("-wal")]
    [TestCase("-shm")]
    [TestCase("-journal")]
    public void ActiveSidecarsRequireExplicitContextAndAreNeverRemoved(string suffix)
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Witness(); string before = Hash(fixture.Path);
            File.WriteAllText(fixture.Path + suffix, "synthetic active sidecar");
            Assert.Throws<IOException>(() => LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent));
            Assert.That(File.ReadAllText(fixture.Path + suffix), Is.EqualTo("synthetic active sidecar"));
            Assert.That(Hash(fixture.Path), Is.EqualTo(before));
        }
    }

    [Test]
    public void MissingInstalledDatabaseRequiresContextAndNeverCreatesDirectoriesOrFile()
    {
        string missing = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MissingNativeQuality-" + Guid.NewGuid().ToString("N"));
        Assert.Throws<FileNotFoundException>(() => LiveNativeQualitySettingsReader.ReadInstalled(missing));
        Assert.That(Directory.Exists(missing), Is.False);
        Assert.That(LiveNativeQualitySettingsReader.TryReadInstalled(missing, out var saved, out var reason), Is.False);
        Assert.That(saved, Is.Null); Assert.That(reason, Does.Contain("Explicit"));
    }

    [Test]
    public void MalformedSchemaCannotMasqueradeAsUnsavedDefaultQuality()
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Sql("DROP TABLE AppSetting; CREATE TABLE AppSetting(save_key TEXT PRIMARY KEY,save_value BLOB)");
            Assert.Throws<InvalidDataException>(() => LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent));
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void OrdinaryViewerPolicySelectsNativeDefaultsAndAuthoredPortraitWithoutPersonalPreferences(bool fullPortrait)
    {
        var settings = LiveNativeViewerQuality.Create(new Vector2Int(1001, 563), fullPortrait);
        Assert.That(settings.Context.GameQuality, Is.EqualTo(LiveNativeGameQuality.Normal));
        Assert.That(settings.Context.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.None));
        Assert.That(Flags(settings.Context.LiveFlags), Is.All.True, "No opportunistic light-quality gate.");
        Assert.That(settings.Context.ResolutionScale, Is.EqualTo(1f));
        Assert.That(settings.Context.IsMsaa, Is.True);
        Assert.That(settings.Context.IsLandscapeMode, Is.False, "Viewer window is not the game's landscape-UI host.");
        Assert.That(settings.Context.IsFullPortrait, Is.EqualTo(fullPortrait));
        Assert.That(settings.DisplayMode, Is.EqualTo(fullPortrait
            ? LiveNativeFrameBufferPresentation.DisplayMode.Portrait
            : LiveNativeFrameBufferPresentation.DisplayMode.Landscape));
    }

    [TestCase("readable")]
    [TestCase("missing")]
    [TestCase("exclusive")]
    [TestCase("file-denied")]
    public void OrdinaryViewerPolicyNeverAccessesSaveDataRegardlessOfAvailability(string state)
    {
        using (var fixture = new SavedFixture())
        {
            // Deliberately different from viewer defaults: ordinary admission must not adopt
            // personal values when readable and silently change policy only when locked.
            fixture.Option("GAME_QUALITY", "1"); fixture.Option("IS_ENABLE_LIVE_4K", "True");
            fixture.Option("LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE", "False");
            string before = Hash(fixture.Path); DateTime modified = File.GetLastWriteTimeUtc(fixture.Path);
            SqliteConnection owner = null; FileStream denied = null;
            try
            {
                if (state == "missing") File.Delete(fixture.Path);
                else if (state == "exclusive") owner = fixture.HoldExclusiveLock();
                else if (state == "file-denied")
                    denied = new FileStream(fixture.Path, FileMode.Open, FileAccess.Read, FileShare.None);
                // This API has no path, save-reader callback, global Config or cached save state.
                var settings = LiveNativeViewerQuality.Create(new Vector2Int(1001, 563), false);
                Assert.That(settings.Context.GameQuality, Is.EqualTo(LiveNativeGameQuality.Normal));
                Assert.That(settings.Context.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.None));
                Assert.That(settings.DisplayMode, Is.EqualTo(LiveNativeFrameBufferPresentation.DisplayMode.Landscape));
            }
            finally { denied?.Dispose(); owner?.Dispose(); }
            Assert.That(File.Exists(fixture.Path), Is.EqualTo(state != "missing"));
            if (state != "missing")
            {
                Assert.That(Hash(fixture.Path), Is.EqualTo(before));
                Assert.That(File.GetLastWriteTimeUtc(fixture.Path), Is.EqualTo(modified));
            }
            foreach (string suffix in new[] { "-wal", "-shm", "-journal" })
                Assert.That(File.Exists(fixture.Path + suffix), Is.False);
        }
    }

    [Test]
    public void SavedQualityLoadedThenExclusivelyLockedStillFailsWithOriginalBusyAndNoCachedFallback()
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Option("GAME_QUALITY", "1"); fixture.Option("IS_ENABLE_LIVE_4K", "True");
            fixture.Option("LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE", "False");
            var admitted = LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent);
            string before = Hash(fixture.Path); DateTime modified = File.GetLastWriteTimeUtc(fixture.Path);
            using (var owner = fixture.HoldExclusiveLock())
            {
                foreach (string suffix in new[] { "-wal", "-shm", "-journal" })
                    Assert.That(File.Exists(fixture.Path + suffix), Is.False,
                        "Native MEMORY/EXCLUSIVE can deny reads without an on-disk sidecar.");
                var error = Assert.Throws<SqliteException>(() => LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent));
                Assert.That((int)error.ErrorCode, Is.EqualTo(5));
                StringAssert.Contains("database is locked", error.Message);
                StringAssert.Contains("LiveNativeQualitySettingsReader.ValidateTable", error.StackTrace);
                Assert.That(LiveNativeQualitySettingsReader.TryReadInstalled(fixture.Persistent, out var unavailable, out var reason), Is.False);
                Assert.That(unavailable, Is.Null); StringAssert.Contains("database is locked", reason);
                // Previously admitted explicit contexts are immutable values, not a fallback cache.
                var exact = LiveNativeQualityContext.FromSavedSettings(admitted, new Vector2Int(1001, 563), false, false, false);
                Assert.That(exact.GameQuality, Is.EqualTo(LiveNativeGameQuality.Light));
                Assert.That(exact.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.Resolution4k));
                Assert.That(admitted.LiveStartOrientationLandscape, Is.False);
                Assert.That(LiveNativeViewerQuality.Create(new Vector2Int(1001, 563), false).Context.GameQuality,
                    Is.EqualTo(LiveNativeGameQuality.Normal));
            }
            var released = LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent);
            Assert.That(released.GameQuality, Is.EqualTo(admitted.GameQuality));
            Assert.That(released.EnableLive4K, Is.EqualTo(admitted.EnableLive4K));
            Assert.That(released.LiveStartOrientationLandscape, Is.EqualTo(admitted.LiveStartOrientationLandscape));
            Assert.That(Hash(fixture.Path), Is.EqualTo(before));
            Assert.That(File.GetLastWriteTimeUtc(fixture.Path), Is.EqualTo(modified));
        }
    }

    [Test]
    public void StrictSavedQualityRefreshReadsCurrentCommittedValuesWithoutChangingEarlierContexts()
    {
        using (var fixture = new SavedFixture())
        {
            fixture.Option("GAME_QUALITY", "1"); fixture.Option("IS_ENABLE_LIVE_4K", "True");
            fixture.Option("LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE", "False");
            var first = LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent);
            var firstContext = LiveNativeQualityContext.FromSavedSettings(first, new Vector2Int(1001, 563), false, false, false);
            // Only this fixture-owned writer changes data. No reader refresh/lock recovery writes.
            fixture.Option("GAME_QUALITY", "3", replace: true); fixture.Option("IS_ENABLE_LIVE_4K", "False", replace: true);
            fixture.Option("LIVE_START_SETTING_IS_ORIENTATION_LANDSCAPE", "True", replace: true);
            string committed = Hash(fixture.Path);
            var refreshed = LiveNativeQualitySettingsReader.ReadInstalled(fixture.Persistent);
            Assert.That(refreshed.GameQuality, Is.EqualTo(LiveNativeGameQuality.Rich));
            Assert.That(refreshed.EnableLive4K, Is.False); Assert.That(refreshed.LiveStartOrientationLandscape, Is.True);
            Assert.That(refreshed.SourceSha256, Is.EqualTo(committed));
            Assert.That(refreshed.SourceSha256, Is.Not.EqualTo(first.SourceSha256));
            Assert.That(first.GameQuality, Is.EqualTo(LiveNativeGameQuality.Light));
            Assert.That(first.EnableLive4K, Is.True); Assert.That(first.LiveStartOrientationLandscape, Is.False);
            Assert.That(firstContext.GameQuality, Is.EqualTo(LiveNativeGameQuality.Light));
            Assert.That(firstContext.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.Resolution4k));
            Assert.That(Hash(fixture.Path), Is.EqualTo(committed));
        }
    }

    [Test]
    public void ViewerQualityInstancesAndResizesAreIndependentOfSavedAndExplicitContexts()
    {
        var first = LiveNativeViewerQuality.Create(new Vector2Int(1001, 563), false);
        var second = LiveNativeViewerQuality.Create(new Vector2Int(563, 1001), true);
        var resized = first.Context.WithOutput(new Vector2Int(513, 917));
        Assert.That(second, Is.Not.SameAs(first)); Assert.That(second.Context, Is.Not.SameAs(first.Context));
        Assert.That(resized, Is.Not.SameAs(first.Context));
        Assert.That(first.Context.RequestedOutputSize, Is.EqualTo(new Vector2Int(1001, 563)));
        Assert.That(first.DisplayMode, Is.EqualTo(LiveNativeFrameBufferPresentation.DisplayMode.Landscape));
        Assert.That(second.Context.RequestedOutputSize, Is.EqualTo(new Vector2Int(563, 1001)));
        Assert.That(second.DisplayMode, Is.EqualTo(LiveNativeFrameBufferPresentation.DisplayMode.Portrait));
        Assert.That(resized.IsVertical, Is.True); Assert.That(first.Context.IsVertical, Is.False);
        var explicitQuality = Context(LiveNativeGameQuality.Rich, LiveGraphics3DQuality.Resolution4k,
            new LiveNativeQualityContext.InitializedSettings { ResolutionScale = .75f });
        Assert.That(explicitQuality.GameQuality, Is.EqualTo(LiveNativeGameQuality.Rich));
        Assert.That(explicitQuality.Graphics3DQuality, Is.EqualTo(LiveGraphics3DQuality.Resolution4k));
        Assert.That(explicitQuality.ResolutionScale, Is.EqualTo(.75f));
        Assert.That(first.Context.ResolutionScale, Is.EqualTo(1f));
    }

    static string Hash(string path)
    {
        using (var file = File.OpenRead(path))
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
    }
    static byte[] Hex(string hex)
    {
        var bytes = new byte[hex.Length / 2];
        for (int i = 0; i < bytes.Length; i++) bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
        return bytes;
    }
    sealed class SavedFixture : IDisposable
    {
        public readonly string Persistent, Path;
        public SavedFixture()
        {
            Persistent = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "LiveNativeQualityTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(System.IO.Path.Combine(Persistent, "d"));
            Path = System.IO.Path.Combine(Persistent, "d", "SaveData.db");
            Sql("CREATE TABLE AppSetting(save_key BLOB PRIMARY KEY,save_value BLOB)");
        }
        SqliteConnection Open()
        {
            var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = Path, Pooling = false }.ConnectionString);
            connection.Open(); return connection;
        }
        public void Sql(string sql)
        {
            using (var connection = Open())
            using (var command = connection.CreateCommand()) { command.CommandText = sql; command.ExecuteNonQuery(); }
        }
        public SqliteConnection HoldExclusiveLock()
        {
            var settings = new SqliteConnectionStringBuilder { DataSource = Path, Pooling = false,
                DefaultTimeout = 0, SyncMode = SynchronizationModes.Full, Enlist = false };
            var connection = new SqliteConnection(settings.ConnectionString + ";Journal Mode=Default;");
            try
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    // Native SQLiteSaveLoadHelper.Initialize0x10F06D7 calls OpenWritable,
                    // whose default MEMORY/EXCLUSIVE holds this file even without sidecars.
                    // The fixture owns this database. No installed data is opened for writes.
                    command.CommandText = "PRAGMA journal_mode=MEMORY";
                    Assert.That(command.ExecuteScalar(), Is.EqualTo("memory"));
                    command.CommandText = "PRAGMA locking_mode=EXCLUSIVE";
                    Assert.That(command.ExecuteScalar(), Is.EqualTo("exclusive"));
                    command.CommandText = "BEGIN EXCLUSIVE; COMMIT";
                    command.ExecuteNonQuery();
                }
                return connection;
            }
            catch { connection.Dispose(); throw; }
        }
        void Add(byte[] key, byte[] value, bool replace = false)
        {
            using (var connection = Open())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = (replace ? "INSERT OR REPLACE" : "INSERT")
                    + " INTO AppSetting(save_key,save_value) VALUES(@k,@v)";
                command.Parameters.Add(new SqliteParameter("@k", System.Data.DbType.Binary) { Value = key });
                command.Parameters.Add(new SqliteParameter("@v", System.Data.DbType.Binary) { Value = value });
                command.ExecuteNonQuery();
            }
        }
        public void Witness()
        {
            // Independently observed41-byte key/4-byte value from installed native save.
            Add(Hex("2f5a43b67a71d2d24066186c6f3ee7481fa64838a2dde5e36d2e08f704a676189dcf1c760c8315f3315780"), Hex("43295f2d"));
        }
        public void Option(string key, string value, bool replace = false)
        {
            // Independent native metadata bytes, not reflection over the production masks.
            var keyMask = Hex("631315f3252286931232473f2a6ab30151e11771f182aab1246b46a345f23f57d390503742c746b07007c522");
            var valueMask = Hex("175b2a4818d3e29fccea2b3551278533dc11ba6d6109f2428756f90dbb141ab93681fe4926da64973258bfcd");
            byte[] kb = System.Text.Encoding.UTF8.GetBytes(key), vb = System.Text.Encoding.UTF8.GetBytes(value);
            for (int i = 0; i < kb.Length; i++) kb[i] ^= keyMask[i % keyMask.Length];
            for (int i = 0; i < vb.Length; i++) vb[i] ^= valueMask[i % valueMask.Length];
            Add(kb, vb, replace);
        }
        public void UnrelatedBlob() => Add(new byte[] { 255, 128, 0 }, new byte[] { 255, 254, 253, 252 });
        public void Dispose() { if (Directory.Exists(Persistent)) Directory.Delete(Persistent, true); }
    }
}
