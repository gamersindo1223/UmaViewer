using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// Synthetic branch witnesses, not replacement authored values. These tests do not load a live,
// modify settings, or use Director's legacy scene-global post callbacks.
public sealed class LivePostTimelineSessionTests
{
    private static LivePostQuality Quality(bool enabled = true) => new LivePostQuality(
        LiveGraphics3DQuality.Light, false, enabled, enabled, enabled, enabled, enabled, enabled, enabled, enabled);

    private static TList Keys<TList>(params LiveTimelineKey[] keys) where TList : ILiveTimelineKeyDataList, new()
    {
        var list = new TList();
        foreach (var key in keys) list.Add(key);
        return list;
    }

    private static LiveTimelineKeyPostEffectDOFData Dof(int frame = 0, bool lookAt = false) => new LiveTimelineKeyPostEffectDOFData
    {
        frame = frame, forcalSize = -3, blurSpread = 7, charactor = (LiveCharaPositionFlag)5,
        attribute = (LiveTimelineKeyAttribute)(LiveTimelineKeyPostEffectDOFData.ATTR_ENABLE_DOF |
            (lookAt ? LiveTimelineKeyPostEffectDOFData.ATTR_USE_LOOKAT : 0))
    };
    private static LiveTimelineKeyPostFilmData Film(int movieOffset = 0) => new LiveTimelineKeyPostFilmData
    {
        frame = 0, filmMode = PostFilmMode.Mul, filmPower = 0, color0 = Color.white, FilmScale = Vector2.one,
        layerMode = LiveTimelineKeyPostFilmData.LayerMode.UVMovie, movieFrameOffset = movieOffset, movieSpeed = 1
    };
    private static LiveTimelineMultiCameraPostFilmData InsetFilm(int target, int movieOffset, int frame = 0)
        => new LiveTimelineMultiCameraPostFilmData
        {
            MultiCameraNo = target, keys = Keys<LiveTimelineKeyMultiCameraPostFilmDataList>(
                new LiveTimelineKeyMultiCameraPostFilmData
                {
                    frame = frame, filmMode = PostFilmMode.Mul, FilmScale = Vector2.one, color0 = Color.white,
                    layerMode = LiveTimelineKeyPostFilmData.LayerMode.UVMovie, movieFrameOffset = movieOffset, movieSpeed = 1
                })
        };
    private static LiveTimelineMultiCameraPostEffectBloomDiffusionData BloomGroup(int target, int frame, float intensity)
        => new LiveTimelineMultiCameraPostEffectBloomDiffusionData
        {
            MultiCameraNo = target, keys = Keys<LiveTimelineKeyMultiCameraPostEffectBloomDiffusionDataList>(
                new LiveTimelineKeyMultiCameraPostEffectBloomDiffusionData
                {
                    frame = frame, intensity = intensity, attribute = (LiveTimelineKeyAttribute)0x30000
                })
        };

    [Test]
    public void EarlyNativeOrderPrecedesFogBlinkAndDoesNotTouchLateFamilies()
    {
        using (var f = new Fixture())
        {
            f.Sheet.colorCorrectionDataLists = new List<LiveTimelineColorCorrectionData>
            {
                new LiveTimelineColorCorrectionData { keys = Keys<LiveTimelineKeyColorCorrectionDataList>(
                    new LiveTimelineKeyColorCorrectionData { enable = true, saturation = .25f }) }
            };
            f.Sheet.preColorCorrectionDataLists = new List<LiveTimelinePreColorCorrectionData>
            {
                new LiveTimelinePreColorCorrectionData { keys = Keys<LiveTimelineKeyPreColorCorrectionDataList>(
                    new LiveTimelineKeyPreColorCorrectionData { enable = true, saturation = .5f,
                        excludeColorCorrectionCharacterFlags = 0x401, excludeColorCorrectionShadowFlags = 0x80 }) }
            };
            f.Sheet.tiltShiftKeys = Keys<LiveTimelineKeyTiltShiftDataList>(new LiveTimelineKeyTiltShiftData { mode = TiltShiftMode.Iris, roll = 4 });
            f.Sheet.multiCameraColorCorrectionDataLists = new List<LiveTimelineMultiCameraColorCorrectionData>
            {
                new LiveTimelineMultiCameraColorCorrectionData { MultiCameraNo = 1,
                    keys = Keys<LiveTimelineKeyMultiCameraColorCorrectionDataList>(new LiveTimelineKeyMultiCameraColorCorrectionData
                    { enable = true, saturation = .75f }) }
            };
            f.Sheet.multiCameraTiltShiftDataLists = new List<LiveTimelineMultiCameraTiltShiftData>
            {
                new LiveTimelineMultiCameraTiltShiftData { MultiCameraNo = 1,
                    keys = Keys<LiveTimelineKeyMultiCameraTiltShiftDataList>(new LiveTimelineKeyMultiCameraTiltShiftData
                    { mode = TiltShiftMode.TiltShift, roll = 9 }) }
            };
            f.Sheet.globalFogDataLists = new List<LiveTimelineGlobalFogData>
            {
                new LiveTimelineGlobalFogData { keys = Keys<LiveTimelineKeyGlobalFogDataList>(new LiveTimelineKeyGlobalFogData
                { isHeight = true, attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyGlobalFogData.ATTR_SYNC_BLINKLIGHT }) }
            };
            int calls = 0;
            bool Blink(ref Color color, int hash, int index, float power, bool adjust)
            {
                calls++;
                Assert.That(f.Main.ColorCorrection.Saturation, Is.EqualTo(.25f));
                Assert.That(f.Main.ColorCorrectionEvent, Is.EqualTo(604));
                Assert.That(f.Main.PreColorCorrection.ExcludeCharacters, Is.EqualTo(0x401u));
                Assert.That(f.Main.PreColorCorrection.ExcludeShadows, Is.EqualTo(0x80u));
                Assert.That(f.Main.Tilt.Roll, Is.EqualTo(4));
                Assert.That(f.Inset(1).ColorCorrection.Saturation, Is.EqualTo(.75f));
                Assert.That(f.Inset(1).ColorCorrectionEvent, Is.EqualTo(550));
                Assert.That(f.Inset(1).Tilt.Roll, Is.EqualTo(9));
                Assert.That(f.Main.Dof.Enabled, Is.False);
                color = Color.cyan;
                return true;
            }
            using (var session = f.Session(blink: Blink)) session.UpdateEarly(f.Sheet, 0, TimelinePlayerMode.Default);
            Assert.That(calls, Is.EqualTo(1));
            Assert.That(f.Main.Fog.Color, Is.EqualTo(Color.cyan));
            Assert.That(f.Inset(1).Fog.IsValid, Is.False, "Fog is not an inset family.");
        }
    }

    [Test]
    public void LateSequenceAndDuplicateTargetsSnapshotThenAdvanceOneSharedMovieCursor()
    {
        using (var f = new Fixture())
        {
            f.Sheet.postEffectDOFKeys = Keys<LiveTimelineKeyPostEffectDOFDataList>(Dof());
            f.Sheet.postEffectBloomDiffusionKeys = Keys<LiveTimelineKeyPostEffectBloomDiffusionDataList>(
                new LiveTimelineKeyPostEffectBloomDiffusionData { intensity = 13, attribute = (LiveTimelineKeyAttribute)0x20000 });
            f.Sheet.radialBlurKeys = Keys<LiveTimelineKeyRadialBlurDataList>(
                new LiveTimelineKeyRadialBlurData { moveBlurType = MoveBlurType.Roll, radialBlurPower = -8 });
            f.Sheet.postFilmKeys = Keys<LiveTimelineKeyPostFilmDataList>(Film(1));
            f.Sheet.postFilm2Keys = Keys<LiveTimelineKeyPostFilmDataList>(Film(2));
            f.Sheet.postFilm3Keys = Keys<LiveTimelineKeyPostFilmDataList>(Film(3));
            f.Sheet.postFilm1MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData>
            { InsetFilm(1, 4), InsetFilm(0, 5), InsetFilm(1, 6) };
            f.Sheet.postFilm2MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData> { InsetFilm(0, 7) };
            f.Sheet.postFilm3MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData> { InsetFilm(1, 8) };
            f.Sheet.postEffectDOFMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectDOFData>
            {
                new LiveTimelineMultiCameraPostEffectDOFData { MultiCameraNo = 1,
                    keys = Keys<LiveTimelineKeyMultiCameraPostEffectDOFDataList>(new LiveTimelineKeyMultiCameraPostEffectDOFData
                    { charactor = (LiveCharaPositionFlag)5, attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyPostEffectDOFData.ATTR_ENABLE_DOF }) }
            };
            f.Sheet.postEffectBloomDiffusionMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectBloomDiffusionData> { BloomGroup(1, 0, 29) };
            f.Sheet.multiCameraRadialBlurDataLists = new List<LiveTimelineMultiCameraRadialBlurData>
            {
                new LiveTimelineMultiCameraRadialBlurData { MultiCameraNo = 1,
                    keys = Keys<LiveTimelineKeyMultiCameraRadialBlurDataList>(new LiveTimelineKeyMultiCameraRadialBlurData
                    { moveBlurType = MoveBlurType.Circle, radialBlurPower = 31 }) }
            };
            int focuses = 0;
            Vector3 Focus(LiveCharaPositionFlag flags)
            {
                focuses++;
                if (focuses == 1) Assert.That(f.Movie.Offsets, Is.Empty, "Main DOF is before every film family.");
                else
                {
                    CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, f.Movie.Offsets);
                    Assert.That(f.Inset(1).Bloom.intensity, Is.EqualTo(.75f), "Inset DOF is before inset bloom.");
                    Assert.That(f.Inset(1).Radial.Type, Is.EqualTo(MoveBlurType.None));
                }
                return new Vector3(3, 5, 7);
            }
            f.Movie.BeforeAdvance = () =>
            {
                Assert.That(f.Main.Dof.Enabled, Is.True);
                Assert.That(f.Main.Bloom.intensity, Is.EqualTo(13));
                Assert.That(f.Main.Radial.Power, Is.EqualTo(-8));
                Assert.That(f.Inset(1).Dof.Enabled, Is.False, "All films precede inset DOF.");
            };
            using (var session = f.Session(Focus))
                session.UpdateLate(f.Sheet, 30, TimelinePlayerMode.Default, Vector3.zero, new[] { Vector3.one }, true);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, f.Movie.Offsets);
            Assert.That(focuses, Is.EqualTo(2));
            Assert.That(f.Main.Films[0].MovieOffset.x, Is.EqualTo(0));
            Assert.That(f.Main.Films[1].MovieOffset.x, Is.EqualTo(1));
            Assert.That(f.Main.Films[2].MovieOffset.x, Is.EqualTo(2));
            Assert.That(f.Inset(0).Films[0].MovieOffset.x, Is.EqualTo(4));
            Assert.That(f.Inset(1).Films[0].MovieOffset.x, Is.EqualTo(5), "Later duplicate target snapshots cursor5, then advances to6.");
            Assert.That(f.Inset(0).Films[1].MovieOffset.x, Is.EqualTo(6));
            Assert.That(f.Inset(1).Films[2].MovieOffset.x, Is.EqualTo(7));
            Assert.That(f.Inset(1).Bloom.intensity, Is.EqualTo(29));
            Assert.That(f.Inset(1).Radial.Power, Is.EqualTo(31));
        }
    }

    [Test]
    public void PostFlagGatesMainAndInsetDofBloomRadialButNotSixFilmFamilies()
    {
        using (var f = new Fixture())
        using (var session = f.Session())
        {
            f.Sheet.postEffectDOFKeys = Keys<LiveTimelineKeyPostEffectDOFDataList>(Dof());
            f.Sheet.postEffectBloomDiffusionKeys = Keys<LiveTimelineKeyPostEffectBloomDiffusionDataList>(new LiveTimelineKeyPostEffectBloomDiffusionData { intensity = 99 });
            f.Sheet.radialBlurKeys = Keys<LiveTimelineKeyRadialBlurDataList>(new LiveTimelineKeyRadialBlurData { moveBlurType = MoveBlurType.Circle });
            f.Sheet.postEffectBloomDiffusionMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectBloomDiffusionData> { BloomGroup(0, 0, 98) };
            f.Sheet.postEffectDOFMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectDOFData>
            {
                new LiveTimelineMultiCameraPostEffectDOFData { MultiCameraNo = 0,
                    keys = Keys<LiveTimelineKeyMultiCameraPostEffectDOFDataList>(new LiveTimelineKeyMultiCameraPostEffectDOFData
                    { attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyPostEffectDOFData.ATTR_ENABLE_DOF }) }
            };
            f.Sheet.multiCameraRadialBlurDataLists = new List<LiveTimelineMultiCameraRadialBlurData>
            {
                new LiveTimelineMultiCameraRadialBlurData { MultiCameraNo = 0,
                    keys = Keys<LiveTimelineKeyMultiCameraRadialBlurDataList>(new LiveTimelineKeyMultiCameraRadialBlurData { moveBlurType = MoveBlurType.Roll }) }
            };
            f.Sheet.postFilmKeys = Keys<LiveTimelineKeyPostFilmDataList>(Film(1));
            f.Sheet.postFilm2Keys = Keys<LiveTimelineKeyPostFilmDataList>(Film(2));
            f.Sheet.postFilm3Keys = Keys<LiveTimelineKeyPostFilmDataList>(Film(3));
            f.Sheet.postFilm1MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData> { InsetFilm(0, 4) };
            f.Sheet.postFilm2MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData> { InsetFilm(0, 5) };
            f.Sheet.postFilm3MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData> { InsetFilm(0, 6) };
            session.UpdateLate(f.Sheet, 0, TimelinePlayerMode.Default, Vector3.zero, new[] { Vector3.zero }, false);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, f.Movie.Offsets);
            Assert.That(f.Main.Dof.Enabled, Is.False); Assert.That(f.Inset(0).Dof.Enabled, Is.False);
            Assert.That(f.Main.Bloom.intensity, Is.EqualTo(.75f)); Assert.That(f.Inset(0).Bloom.intensity, Is.EqualTo(.75f));
            Assert.That(f.Main.Radial.Type, Is.EqualTo(MoveBlurType.None)); Assert.That(f.Inset(0).Radial.Type, Is.EqualTo(MoveBlurType.None));
        }
    }

    [Test]
    public void ValidEmptyOrFutureInsetTrackReturnsFamilyButMalformedDisabledAndMismatchContinue()
    {
        using (var f = new Fixture())
        using (var session = f.Session())
        {
            var blocking = BloomGroup(1, 10, 3);
            var later = BloomGroup(0, 0, 7);
            f.Sheet.postEffectBloomDiffusionMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectBloomDiffusionData> { blocking, later };
            session.UpdateLate(f.Sheet, 9, TimelinePlayerMode.Default, Vector3.zero, null, true);
            Assert.That(f.Inset(0).Bloom.intensity, Is.EqualTo(.75f));
            blocking.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            session.UpdateLate(f.Sheet, 9, TimelinePlayerMode.Default, Vector3.zero, null, true);
            Assert.That(f.Inset(0).Bloom.intensity, Is.EqualTo(7));
            blocking.keys.attribute = 0; blocking.keys.playMode = TimelineKeyPlayMode.LightOnly;
            later.keys.thisList[0].intensity = 8;
            session.UpdateLate(f.Sheet, 9, TimelinePlayerMode.Default, Vector3.zero, null, true);
            Assert.That(f.Inset(0).Bloom.intensity, Is.EqualTo(8));
            blocking.keys.playMode = TimelineKeyPlayMode.Always;
            blocking.keys.thisList.Clear(); later.keys.thisList[0].intensity = 9;
            session.UpdateLate(f.Sheet, 9, TimelinePlayerMode.Default, Vector3.zero, null, true);
            Assert.That(f.Inset(0).Bloom.intensity, Is.EqualTo(8), "An authored empty enabled list stops this family.");
            blocking.keys.thisList = null;
            session.UpdateLate(f.Sheet, 9, TimelinePlayerMode.Default, Vector3.zero, null, true);
            Assert.That(f.Inset(0).Bloom.intensity, Is.EqualTo(9), "Malformed null storage is absent, not an invented sample.");
            f.Sheet.postEffectBloomDiffusionMultiCameraKeys = null;
            session.UpdateLate(f.Sheet, 100, TimelinePlayerMode.Default, Vector3.zero, null, true);
            Assert.That(f.Inset(0).Bloom.intensity, Is.EqualTo(9));
        }
    }

    [Test]
    public void FilmFamilyReturnDoesNotAbortLaterLayersAndNoKeyHoldsMovieSnapshot()
    {
        using (var f = new Fixture())
        using (var session = f.Session())
        {
            var blocker = InsetFilm(0, 2, 10);
            f.Sheet.postFilm1MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData> { blocker, InsetFilm(1, 3) };
            f.Sheet.postFilm2MultiCameraKeys = new List<LiveTimelineMultiCameraPostFilmData> { InsetFilm(1, 4) };
            session.UpdateLate(f.Sheet, 9, TimelinePlayerMode.Default, Vector3.zero, null, false);
            CollectionAssert.AreEqual(new[] { 4 }, f.Movie.Offsets);
            Assert.That(f.Inset(1).Films[0].IsValid, Is.False);
            var retained = f.Inset(1).Films[1];
            f.Sheet.postFilm2MultiCameraKeys = null;
            session.UpdateLate(f.Sheet, -1, TimelinePlayerMode.Default, Vector3.zero, null, false);
            Assert.That(f.Inset(1).Films[1].MovieOffset, Is.EqualTo(retained.MovieOffset));
            Assert.That(f.Movie.Offsets.Count, Is.EqualTo(1));
            blocker.keys.thisList = null;
            session.UpdateLate(f.Sheet, 9, TimelinePlayerMode.Default, Vector3.zero, null, false);
            CollectionAssert.AreEqual(new[] { 4, 3 }, f.Movie.Offsets);
        }
    }

    [Test]
    public void QualityAndVisibilityGateDrawingNotParameterDeliveryOrTimelinePlayerMode()
    {
        using (var f = new Fixture())
        using (var session = f.Session())
        {
            f.Registry.SetQuality(Quality(false));
            f.ActiveMain.enabled = false; f.ActiveMain.allowHDR = false;
            f.Sheet.postEffectDOFKeys = Keys<LiveTimelineKeyPostEffectDOFDataList>(Dof(0, true));
            f.Sheet.postEffectDOFKeys.playMode = TimelineKeyPlayMode.DefaultOver;
            f.Sheet.tiltShiftKeys = Keys<LiveTimelineKeyTiltShiftDataList>(new LiveTimelineKeyTiltShiftData { mode = TiltShiftMode.Iris });
            f.Sheet.postFilmKeys = Keys<LiveTimelineKeyPostFilmDataList>(Film(3));
            session.UpdateEarly(f.Sheet, 0, TimelinePlayerMode.Default);
            session.UpdateLate(f.Sheet, 0, TimelinePlayerMode.Default, new Vector3(1, 2, 3), null, true);
            Assert.That(f.Main.Dof.Enabled, Is.True, "Graphics quality Light does not select TimelinePlayerMode.Light.");
            Assert.That(f.Main.Dof.FocalPosition, Is.EqualTo(new Vector3(1, 2, 3)));
            Assert.That(f.Main.Tilt.IsValid, Is.True); Assert.That(f.Main.Films[0].IsValid, Is.True);
            Assert.That(f.Main.DrawType, Is.EqualTo(LivePostDrawType.None));
            f.Registry.SetQuality(Quality());
            Assert.That(f.Main.DrawType, Is.EqualTo(LivePostDrawType.Dof), "Tilt does not disable native DOF.");
            f.Sheet.postEffectDOFKeys.thisList[0].forcalSize = 22;
            session.UpdateLate(f.Sheet, 1, TimelinePlayerMode.Light, Vector3.one, null, true);
            Assert.That(f.Main.Dof.FocalSize, Is.EqualTo(-3), "Explicit play-mode mismatch holds prior value.");
        }
    }

    [Test]
    public void FocusInterpolatesEndpointsAndGroupOrdinalIsNotDestinationIndex()
    {
        using (var f = new Fixture())
        {
            var c = Dof(0, true); var n = Dof(20); n.interpolateType = LiveCameraInterpolateType.Linear;
            f.Sheet.postEffectDOFKeys = Keys<LiveTimelineKeyPostEffectDOFDataList>(c, n);
            f.Sheet.postEffectDOFMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectDOFData>
            {
                new LiveTimelineMultiCameraPostEffectDOFData { keys = new LiveTimelineKeyMultiCameraPostEffectDOFDataList { thisList = null } },
                new LiveTimelineMultiCameraPostEffectDOFData { MultiCameraNo = 0,
                    keys = Keys<LiveTimelineKeyMultiCameraPostEffectDOFDataList>(new LiveTimelineKeyMultiCameraPostEffectDOFData
                    { attribute = (LiveTimelineKeyAttribute)(LiveTimelineKeyPostEffectDOFData.ATTR_USE_LOOKAT | LiveTimelineKeyPostEffectDOFData.ATTR_ENABLE_DOF) }) }
            };
            var flags = new List<LiveCharaPositionFlag>();
            using (var session = f.Session(x => { flags.Add(x); return new Vector3(8, 10, 12); }))
                session.UpdateLate(f.Sheet, 10, TimelinePlayerMode.Default, new Vector3(2, 4, 6),
                    new[] { new Vector3(99, 99, 99), new Vector3(13, 17, 19) }, true);
            CollectionAssert.AreEqual(new[] { (LiveCharaPositionFlag)5 }, flags);
            Assert.That(f.Main.Dof.FocalPosition, Is.EqualTo(new Vector3(5, 7, 9)));
            Assert.That(f.Inset(0).Dof.FocalPosition, Is.EqualTo(new Vector3(13, 17, 19)));
            Assert.That(f.Inset(1).Dof.Enabled, Is.False);
            Assert.That(f.Sheet.postEffectDOFMultiCameraKeys[0].keys.thisList, Is.Null, "No worksheet repair/mutation.");
        }
    }

    [Test]
    public void ControlBindingUsesStageCenterForZeroFlagsAndZeroForUnmatchedFaces()
    {
        using (var f = new Fixture())
        {
            f.Root.SetActive(false);
            var control = f.Root.AddComponent<LiveTimelineControl>();
            typeof(LiveTimelineControl).GetField("_liveStageCenterPos", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(control, new Vector3(11, 13, 17));
            var key = Dof(); key.charactor = 0;
            f.Sheet.postEffectDOFKeys = Keys<LiveTimelineKeyPostEffectDOFDataList>(key);
            using (var session = LivePostTimelineSession.Bind(f.Registry, f.Binding, () => f.ActiveMain, control))
            {
                session.UpdateLate(f.Sheet, 0, TimelinePlayerMode.Default, new Vector3(99, 99, 99), null, true);
                Assert.That(f.Main.Dof.FocalPosition, Is.EqualTo(new Vector3(11, 13, 17)));
                key.charactor = (LiveCharaPositionFlag)1;
                session.UpdateLate(f.Sheet, 1, TimelinePlayerMode.Default, Vector3.one, null, true);
                Assert.That(f.Main.Dof.FocalPosition, Is.EqualTo(Vector3.zero), "No nearest-chest/first-slot fallback.");
            }
        }
    }

    [Test]
    public void ColorCurrentNextLatchContinuesMissingGroupsAndRetainsSnapshotAcrossMainSwitch()
    {
        using (var f = new Fixture())
        using (var session = f.Session())
        {
            var c = new LiveTimelineKeyColorCorrectionData { frame = 10, enable = true, saturation = .25f };
            var n = new LiveTimelineKeyColorCorrectionData { frame = 20, enable = false, saturation = .75f };
            f.Sheet.colorCorrectionDataLists = new List<LiveTimelineColorCorrectionData>
            {
                new LiveTimelineColorCorrectionData { keys = Keys<LiveTimelineKeyColorCorrectionDataList>(new LiveTimelineKeyColorCorrectionData { frame = 100 }) },
                new LiveTimelineColorCorrectionData { keys = Keys<LiveTimelineKeyColorCorrectionDataList>(c, n) }
            };
            session.UpdateEarly(f.Sheet, 10, TimelinePlayerMode.Default);
            Assert.That(f.Main.ColorCorrection.Saturation, Is.EqualTo(.25f));
            c.saturation = .5f;
            session.UpdateEarly(f.Sheet, 11, TimelinePlayerMode.Default);
            Assert.That(f.Main.ColorCorrection.Saturation, Is.EqualTo(.25f), "Held key has no repeated native CC callback.");
            session.UpdateEarly(f.Sheet, 20, TimelinePlayerMode.Default);
            Assert.That(f.Main.ColorCorrection.Saturation, Is.EqualTo(.75f));
            session.UpdateEarly(f.Sheet, 15, TimelinePlayerMode.Default);
            Assert.That(f.Main.ColorCorrection.Saturation, Is.EqualTo(.5f), "Rewind crossing next-key gate publishes current.");
            c.saturation = .125f; f.Sheet.targetCameraIndex++;
            session.UpdateEarly(f.Sheet, 16, TimelinePlayerMode.Default);
            Assert.That(f.Main.ColorCorrection.Saturation, Is.EqualTo(.125f));
            f.Sheet.colorCorrectionDataLists = null;
            f.ActiveMain = f.OtherMain;
            session.UpdateLate(f.Sheet, 17, TimelinePlayerMode.Default, Vector3.zero, null, false);
            Assert.That(f.Main.ColorCorrection.Saturation, Is.EqualTo(.125f));
            Assert.That(f.Main.ColorCorrectionEvent, Is.EqualTo(604));
            Assert.That(f.Inset(0).ColorCorrectionEvent, Is.EqualTo(550));
        }
    }

    [Test]
    public void MainCameraIsResolvedAtEachPhaseWithoutBroadcastOrUnlinkOverride()
    {
        using (var f = new Fixture())
        using (var session = f.Session())
        {
            var first = f.Main;
            first.Tilt.UnlinkTimeline = true; first.Tilt.Roll = 27;
            f.Sheet.tiltShiftKeys = Keys<LiveTimelineKeyTiltShiftDataList>(new LiveTimelineKeyTiltShiftData { roll = 99 });
            f.Sheet.postEffectDOFKeys = Keys<LiveTimelineKeyPostEffectDOFDataList>(Dof(0, true));
            session.UpdateEarly(f.Sheet, 0, TimelinePlayerMode.Default);
            Assert.That(first.Tilt.Roll, Is.EqualTo(27));
            f.ActiveMain = f.OtherMain;
            session.UpdateLate(f.Sheet, 0, TimelinePlayerMode.Default, Vector3.one, null, true);
            Assert.That(first.Dof.Enabled, Is.False);
            Assert.That(f.Main.Dof.Enabled, Is.True);
            f.ActiveMain = null;
            f.Sheet.postEffectBloomDiffusionMultiCameraKeys = new List<LiveTimelineMultiCameraPostEffectBloomDiffusionData> { BloomGroup(1, 0, 19) };
            session.UpdateLate(f.Sheet, 0, TimelinePlayerMode.Default, Vector3.zero, null, true);
            Assert.That(f.Inset(1).Bloom.intensity, Is.EqualTo(19));
        }
    }

    [Test]
    public void FogUsesNextDiscreteFlagsUnclampedFloatsFullBlinkColorAndAllGroups()
    {
        using (var f = new Fixture())
        {
            var current = new LiveTimelineKeyGlobalFogData { frame = 0, color = Color.red, isDistance = false, isHeight = true,
                fogMode = FogMode.Linear, useRadialDistance = false, height = 2, expDensity = .2f,
                BlinkLightNameHash = 37, BlinkLightContainerIndex = 9, BlinkLightBrightnessPower = 3,
                attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyGlobalFogData.ATTR_SYNC_BLINKLIGHT };
            var next = new LiveTimelineKeyGlobalFogData { frame = 20, color = Color.blue, isDistance = true, isHeight = false,
                fogMode = FogMode.ExponentialSquared, useRadialDistance = true, height = 6, expDensity = .6f,
                interpolateType = LiveCameraInterpolateType.Curve, curve = AnimationCurve.Linear(0, 0, 1, 3) };
            f.Main.Fog.CameraFovFactor = 7;
            f.Sheet.globalFogDataLists = new List<LiveTimelineGlobalFogData>
            {
                new LiveTimelineGlobalFogData { keys = Keys<LiveTimelineKeyGlobalFogDataList>(new LiveTimelineKeyGlobalFogData { frame = 100 }) },
                new LiveTimelineGlobalFogData { keys = Keys<LiveTimelineKeyGlobalFogDataList>(current, next) }
            };
            int blinks = 0;
            bool Blink(ref Color color, int hash, int index, float power, bool adjust)
            {
                blinks++; Assert.That(hash, Is.EqualTo(37)); Assert.That(index, Is.EqualTo(9)); Assert.That(power, Is.EqualTo(3));
                color = new Color(.2f, .4f, .6f, .8f);
                return false; // Native fog consumes the by-ref result without checking the bool.
            }
            using (var session = f.Session(blink: Blink))
            {
                session.UpdateEarly(f.Sheet, 0, TimelinePlayerMode.Default);
                Assert.That(f.Main.Fog.Distance, Is.True); Assert.That(f.Main.Fog.Height, Is.False);
                Assert.That(f.Main.Fog.RadialDistance, Is.True); Assert.That(f.Main.Fog.Mode, Is.EqualTo(FogMode.ExponentialSquared));
                session.UpdateEarly(f.Sheet, 10, TimelinePlayerMode.Default);
                Assert.That(f.Main.Fog.FogHeight, Is.EqualTo(8).Within(1e-5));
                Assert.That(f.Main.Fog.Color.a, Is.EqualTo(1.1f).Within(1e-5));
                Assert.That(f.Main.Fog.Color.r, Is.EqualTo(-.1f).Within(1e-5));
                next.attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyGlobalFogData.ATTR_SYNC_BLINKLIGHT;
                session.UpdateEarly(f.Sheet, 10, TimelinePlayerMode.Default);
                Assert.That(f.Main.Fog.Color, Is.EqualTo(new Color(.2f, .4f, .6f, .8f)), "Next Blink suppresses color interpolation, not current resolution.");
                f.Sheet.globalFogDataLists.Add(new LiveTimelineGlobalFogData
                { keys = Keys<LiveTimelineKeyGlobalFogDataList>(new LiveTimelineKeyGlobalFogData { frame = 0, height = 17, isHeight = true }) });
                session.UpdateEarly(f.Sheet, 10, TimelinePlayerMode.Default);
                Assert.That(f.Main.Fog.FogHeight, Is.EqualTo(17), "Last eligible fog group wins; no first-group return.");
                Assert.That(f.Main.Fog.CameraFovFactor, Is.EqualTo(7));
            }
            Assert.That(blinks, Is.EqualTo(4));
        }
    }

    [Test]
    public void MissingBlinkResolverIsExplicitAndDisposeDoesNotReleaseBorrowedOwners()
    {
        using (var f = new Fixture())
        {
            f.Sheet.globalFogDataLists = new List<LiveTimelineGlobalFogData>
            {
                new LiveTimelineGlobalFogData { keys = Keys<LiveTimelineKeyGlobalFogDataList>(new LiveTimelineKeyGlobalFogData
                { attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyGlobalFogData.ATTR_SYNC_BLINKLIGHT }) }
            };
            var session = f.Session();
            Assert.Throws<InvalidOperationException>(() => session.UpdateEarly(f.Sheet, 0, TimelinePlayerMode.Default));
            session.Dispose(); session.Dispose();
            Assert.That(f.Registry.IsDisposed, Is.False); Assert.That(f.Main.Released, Is.False);
            f.Binding.Apply(f.Main, 0, LivePostFilm.NativeDefault());
            Assert.Throws<ObjectDisposedException>(() => session.UpdateLate(f.Sheet, 0, TimelinePlayerMode.Default, Vector3.zero, null, false));
            CollectionAssert.Contains(LivePostTimelineSession.ChannelsNotDispatched, "Props");
            CollectionAssert.Contains(LivePostTimelineSession.ChannelsNotDispatched, "ToneCurve");
            CollectionAssert.Contains(LivePostTimelineSession.ChannelsNotDispatched, "MultiCameraTransmittedLight");
        }
    }

    private sealed class NoAssets : ILiveMovieAssetProvider
    {
        public LiveMovieAssetLease Acquire(string path, Type type) => throw new InvalidOperationException("Tests must not load external assets.");
    }
    private sealed class CursorMovie : ILiveMovieFrameSource
    {
        public readonly List<int> Offsets = new List<int>();
        public Action BeforeAdvance;
        private int cursor, start;
        public bool IsReady => true;
        public bool IsLoadAlways => true;
        public bool HasMask => false;
        public bool IsLightMode => false;
        public Texture Texture => null;
        public Texture MaskTexture => null;
        public Vector2 Offset => new Vector2(cursor, -cursor);
        public Vector2 Scale => Vector2.one;
        public int FrameCount => 100;
        public float FramesPerSecond => 60;
        public int CurrentFrame => cursor;
        public void SetPlayStartFrame(int frame) { start = frame; Offsets.Add(frame); }
        public void SetTime(float time, bool reverse) { BeforeAdvance?.Invoke(); cursor = start; }
        public void SetImageNo(int imageNo) { cursor = imageNo; }
        public bool IsPlaying(float time) => true;
        public LiveMovieFrame Sample(float time, bool reverse, int playStartFrame = 0) => throw new InvalidOperationException("Dispatch must snapshot the shared cursor, not call a pure sampler.");
        public LiveMovieFrame SampleRawTime(float time, bool reverse) => throw new InvalidOperationException("No render-time movie resampling.");
        public LiveMovieFrame SampleImage(int imageNo) => throw new InvalidOperationException("No image-number fallback.");
    }
    private sealed class Fixture : IDisposable
    {
        public readonly GameObject Root = new GameObject("LivePostTimeline test owner");
        private readonly List<GameObject> objects = new List<GameObject>();
        public readonly LiveTimelineWorkSheet Sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        public readonly LiveCameraPostRegistry Registry;
        public readonly LiveMovieLibrary Library;
        public readonly LivePostMovieBinding Binding;
        public readonly CursorMovie Movie = new CursorMovie();
        public Camera ActiveMain, OtherMain;
        public LiveCameraPostState Main => Registry.State(ActiveMain);
        public Fixture()
        {
            Registry = new LiveCameraPostRegistry(Root, Quality());
            ActiveMain = Camera("Main A", LivePostCameraRole.Main);
            OtherMain = Camera("Main B", LivePostCameraRole.Main);
            Camera("Inset 0", LivePostCameraRole.Inset, 0); Camera("Inset 1", LivePostCameraRole.Inset, 1);
            Library = LiveMovieLibrary.Load(new[] { new LiveMovieSlot(0, "", 0, 0, false) }, false, new NoAssets());
            Library.Slots[0] = Movie;
            Binding = new LivePostMovieBinding(Library, true);
        }
        private Camera Camera(string name, LivePostCameraRole role, int ordinal = -1)
        {
            var go = new GameObject(name, typeof(Camera)); objects.Add(go);
            var camera = go.GetComponent<Camera>(); camera.enabled = false;
            Registry.Bind(camera, role, ordinal); return camera;
        }
        public LiveCameraPostState Inset(int index)
        { Assert.That(Registry.TryGetSource(index, out var state), Is.True); return state; }
        public LivePostTimelineSession Session(Func<LiveCharaPositionFlag, Vector3> focus = null, LivePostBlinkColor blink = null)
            => LivePostTimelineSession.Bind(Registry, Binding, () => ActiveMain, focus ?? (_ => Vector3.zero), blink);
        public void Dispose()
        {
            Binding.Dispose(); Registry.Dispose(); Library.Dispose();
            foreach (var go in objects) Object.DestroyImmediate(go);
            Object.DestroyImmediate(Sheet); Object.DestroyImmediate(Root);
        }
    }
}
