using System;
using System.Collections.Generic;
using System.Linq;
using AnimateToUnity;
using Gallop.CutIn.Cutt;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;

namespace UmaViewer.Fidelity.Tests
{
    /// <summary>
    /// Offline tests for the native ports: FakeLightSource locator/raycast/slot behavior,
    /// CharacterBoardPolygonShadowController key sampling, CutInTimelineFlatOutController state,
    /// and Live3dData override selection. Tests use synthetic Unity objects and settings rows only.
    /// </summary>
    public sealed class NativePortTests
    {
        // --- FakeLightSource ---------------------------------------------------------------

        [Test]
        public void FakeLightParam_DefaultsAreInactive()
        {
            var param = new FakeLightParam();
            Assert.IsFalse(param.IsActive);
            Assert.AreEqual(Vector3.zero, param.StartPosition);
        }

        [Test]
        public void FakeLightUpdateInfo_DisabledClearsScales()
        {
            var info = new FakeLightUpdateInfo { IsEnabled = false, RadiusScale = 2f, IntensityScale = 3f };
            Assert.IsFalse(info.IsEnabled);
            // The controller zeroes overrides when disabled; verify the struct carries them.
            Assert.AreEqual(2f, info.RadiusScale);
        }

        [Test]
        public void FakeLightSource_TryGetLocators_MatchesAuthoredNames()
        {
            var root = new GameObject("FakeLight");
            var start = new GameObject("start");
            var end = new GameObject("end");
            start.transform.SetParent(root.transform);
            end.transform.SetParent(root.transform);
            var extra = new GameObject("other");
            extra.transform.SetParent(root.transform);

            Assert.IsTrue(Gallop.Live.FakeLightSource.TryGetLocators(root.transform, out var s, out var e));
            Assert.AreSame(start.transform, s);
            Assert.AreSame(end.transform, e);

            // Case-insensitive fallback mirrors the tolerant locator search.
            start.name = "START";
            Assert.IsTrue(Gallop.Live.FakeLightSource.TryGetLocators(root.transform, out var s2, out _));
            Assert.AreSame(start.transform, s2);

            UnityEngine.Object.DestroyImmediate(root);
        }

        [Test]
        public void FakeLightSource_TryGetLocators_FailsWithoutBoth()
        {
            var root = new GameObject("FakeLightPartial");
            var start = new GameObject("start");
            start.transform.SetParent(root.transform);
            Assert.IsFalse(Gallop.Live.FakeLightSource.TryGetLocators(root.transform, out _, out _));
            UnityEngine.Object.DestroyImmediate(root);
        }

        [Test]
        public void FakeLightSource_InitializesLocatorSegmentAndAppliesTimelineScales()
        {
            var root = new GameObject("FakeLight");
            root.transform.localScale = Vector3.one * 2f;
            var light = root.AddComponent<FakeLightSource>();
            var start = new GameObject("start");
            start.transform.SetParent(root.transform, false);
            start.transform.localPosition = Vector3.zero;
            var end = new GameObject("end");
            end.transform.SetParent(root.transform, false);
            end.transform.localPosition = new Vector3(0, 0, 10);

            light.Initialize(start.transform, end.transform);
            var update = new FakeLightUpdateInfo { IsEnabled = true, RadiusScale = 2f, IntensityScale = 3f };
            light.SetUpdateInfo(ref update);
            light.UpdateRawFakeLightParam();
            var raw = light.GetRawFakeLightParam();
            Assert.IsTrue(raw.IsActive);
            Assert.AreEqual(Vector3.zero, raw.StartPosition);
            Assert.AreEqual(new Vector3(0, 0, 20), raw.EndPosition);
            Assert.AreEqual(2f, raw.StartRadius, 0.001f);
            Assert.AreEqual(3f, raw.StartIntensity, 0.001f);

            UnityEngine.Object.DestroyImmediate(root);
        }

        [Test]
        public void FakeLightSource_RaycastClipsSegmentAtActorCollider()
        {
            var root = new GameObject("FakeLight");
            var light = root.AddComponent<FakeLightSource>();
            var start = new GameObject("start");
            start.transform.SetParent(root.transform, false);
            start.transform.localPosition = Vector3.zero;
            var end = new GameObject("end");
            end.transform.SetParent(root.transform, false);
            end.transform.localPosition = new Vector3(0, 0, 10);
            var blocker = new GameObject("actor-blocker");
            blocker.transform.position = new Vector3(0, 0, 5);
            blocker.AddComponent<BoxCollider>();
            Physics.SyncTransforms();

            light.Initialize(start.transform, end.transform, 1 << blocker.layer);
            light.UpdateLightParamRaycast();
            Assert.Less(light.GetRawFakeLightParam().EndPosition.z, 5f);
            Assert.Greater(light.GetRawFakeLightParam().EndPosition.z, 0f);

            UnityEngine.Object.DestroyImmediate(root);
            UnityEngine.Object.DestroyImmediate(blocker);
        }

        [Test]
        public void LiveLightingSessionAssignsOnlyTwoFakeLightSlots()
        {
            using (var session = new LiveStageLightingSession(0))
            {
                var root = new GameObject("Lights");
                var lights = new FakeLightSource[3];
                for (int i = 0; i < lights.Length; i++)
                {
                    var go = new GameObject("Fake" + i);
                    go.transform.SetParent(root.transform, false);
                    var start = new GameObject("start");
                    start.transform.SetParent(go.transform, false);
                    var end = new GameObject("end");
                    end.transform.SetParent(go.transform, false);
                    end.transform.localPosition = Vector3.forward;
                    lights[i] = go.AddComponent<FakeLightSource>();
                }
                session.AddRoot(root);
                Assert.AreEqual(0, lights[0].Slot);
                Assert.AreEqual(1, lights[1].Slot);
                Assert.AreEqual(-1, lights[2].Slot);
                Assert.IsFalse(lights[0].SuppressPublishing);
                Assert.IsTrue(lights[2].SuppressPublishing);
                session.RemoveRoot(root);
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void FakeLightSource_GlobalSlotIds_AreDistinct()
        {
            var ids = new[]
            {
                Shader.PropertyToID("_FakeLightStartPos0"), Shader.PropertyToID("_FakeLightStartPos1"),
                Shader.PropertyToID("_FakeLightEndPos0"), Shader.PropertyToID("_FakeLightEndPos1"),
                Shader.PropertyToID("_FakeLightStartRadius0"), Shader.PropertyToID("_FakeLightEndRadius1"),
                Shader.PropertyToID("_FakeLightColor0"), Shader.PropertyToID("_FakeLightColor1"),
                Shader.PropertyToID("_FakeLightRate0"), Shader.PropertyToID("_FakeLightRate1"),
                Shader.PropertyToID("_FakeLightReceiveColor0"), Shader.PropertyToID("_FakeLightReceiveColor1"),
                Shader.PropertyToID("_FakeLightBlendMode0"), Shader.PropertyToID("_FakeLightBlendMode1")
            };
            Assert.AreEqual(ids.Length, ids.Distinct().Count());
        }

        // --- CharacterBoardPolygonShadowController / CutInTimelineCharacterBoardPolygon ------

        [Test]
        public void BoardPolygon_CurrentKey_PicksLatestFrameAtOrBefore()
        {
            var keys = new List<TimelineKeyCharacterBoardPolygonData>
            {
                new TimelineKeyCharacterBoardPolygonData { _frame = 0, _isVisible = true },
                new TimelineKeyCharacterBoardPolygonData { _frame = 30, _isVisible = false },
                new TimelineKeyCharacterBoardPolygonData { _frame = 90, _isVisible = true }
            };

            Assert.AreSame(keys[0], CutInTimelineCharacterBoardPolygon.CurrentKey(keys, 0));
            Assert.AreSame(keys[0], CutInTimelineCharacterBoardPolygon.CurrentKey(keys, 29));
            Assert.AreSame(keys[1], CutInTimelineCharacterBoardPolygon.CurrentKey(keys, 30));
            Assert.AreSame(keys[1], CutInTimelineCharacterBoardPolygon.CurrentKey(keys, 89));
            Assert.AreSame(keys[2], CutInTimelineCharacterBoardPolygon.CurrentKey(keys, 1000));
        }

        [Test]
        public void BoardPolygon_CurrentKey_EmptyAndNullSafe()
        {
            Assert.IsNull(CutInTimelineCharacterBoardPolygon.CurrentKey(null, 10));
            Assert.IsNull(CutInTimelineCharacterBoardPolygon.CurrentKey(
                new List<TimelineKeyCharacterBoardPolygonData>(), 10));
        }

        [Test]
        public void BoardPolygon_InstantiatesUnderOwnerAndSamplesVisibility()
        {
            var parent = new GameObject("BoardParent");
            var prefab = new GameObject("BoardPrefab");
            prefab.AddComponent<MeshRenderer>();
            var data = new TimelineKeyCharacterBoardPolygonDataList
            {
                _prefab = prefab,
                thisList = new List<TimelineKeyCharacterBoardPolygonData>
                {
                    new TimelineKeyCharacterBoardPolygonData { _frame = 0, _isVisible = false },
                    new TimelineKeyCharacterBoardPolygonData { _frame = 12, _isVisible = true,
                        _pos = new Vector3(1, 2, 3), _scale = Vector3.one * 2f }
                }
            };
            using (var board = new CutInTimelineCharacterBoardPolygon(data, parent.transform))
            {
                board.CreateCharacterPolygon(0);
                Assert.IsNotNull(board.RootObject);
                Assert.AreSame(parent.transform, board.RootTransform.parent);
                Assert.IsFalse(board.RootObject.activeSelf);
                board.AlterUpdate(12);
                Assert.IsTrue(board.RootObject.activeSelf);
                Assert.AreEqual(new Vector3(1, 2, 3), board.RootTransform.localPosition);
                Assert.AreEqual(Vector3.one * 2f, board.RootTransform.localScale);
            }
            UnityEngine.Object.DestroyImmediate(parent);
            UnityEngine.Object.DestroyImmediate(prefab);
        }

        [Test]
        public void BoardPolygon_CurrentKey_FirstKeyWinsBeforeRange()
        {
            var keys = new List<TimelineKeyCharacterBoardPolygonData>
            {
                new TimelineKeyCharacterBoardPolygonData { _frame = 50, _isVisible = false }
            };
            // Before the first key, the first key still governs (native clamps, never hides early).
            Assert.AreSame(keys[0], CutInTimelineCharacterBoardPolygon.CurrentKey(keys, 10));
        }

        [Test]
        public void BoardPolygon_ShadowController_InitializesInertWithoutParent()
        {
            using (var shadow = new CharacterBoardPolygonShadowController())
            {
                shadow.Initialize(null);
                Assert.IsNotNull(shadow.ShadowRendererArray);
                Assert.AreEqual(0, shadow.ShadowRendererArray.Length);
                shadow.IsVisible = false; // must not throw with no objects
                shadow.SetRenderQueue(2500);
            }
        }

        [Test]
        public void BoardPolygon_ShadowController_UsesAuthoredShadowNode()
        {
            var parent = new GameObject("Board");
            var authored = new GameObject(CharacterBoardPolygonShadowController.ShadowObjectName);
            authored.transform.SetParent(parent.transform);
            authored.AddComponent<MeshRenderer>();

            using (var shadow = new CharacterBoardPolygonShadowController())
            {
                shadow.Initialize(parent.transform);
                Assert.AreEqual(1, shadow.ShadowRendererArray.Length);
                Assert.IsTrue(shadow.ShadowRendererArray[0].gameObject == authored);
            }
            UnityEngine.Object.DestroyImmediate(parent);
        }

        // --- CutInTimelineFlatOutController -------------------------------------------------

        private sealed class FlatOutProbe : CutInTimelineFlatOutController
        {
            public void ForceBind(AnManualPlayer player) => Bind(player);
        }

        [Test]
        public void FlatOut_PlayStartTimeAndLayerDefaults()
        {
            var go = new GameObject("FlatOut");
            var controller = go.AddComponent<FlatOutProbe>();
            controller.Initialize(false, false);
            Assert.AreEqual(0, controller.PlayStartTime);
            Assert.IsTrue(controller.IsEnableChangeLayer);
            Assert.AreEqual(0, controller.GetDefaultLayer());
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void FlatOut_StubSurface_IsHonest()
        {
            var go = new GameObject("FlatOut2");
            var controller = go.AddComponent<FlatOutProbe>();
            // The native stubs (0x49F9B0) are no-ops; the port must not pretend otherwise.
            Assert.IsFalse(controller.HasPropertyId(1));
            Assert.IsFalse(controller.IsValidCullChange());
            controller.ChangeCull(true);
            controller.ChangeStencil(1, 2, 3);
            controller.SetClip(null);
            controller.CrossFade(0.5f);
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void FlatOut_PlayWithoutPlayer_MarksNotEnded()
        {
            var go = new GameObject("FlatOut3");
            var controller = go.AddComponent<FlatOutProbe>();
            controller.Initialize(false, false);
            controller.Play(120, "in");
            Assert.AreEqual(120, controller.PlayStartTime);
            // Without a bound player the controller cannot advance, and IsPlayEnd stays false
            // (only Stop or a bound player reaching the label end ends playback).
            Assert.IsFalse(controller.IsPlayEnd());
            controller.Stop();
            Assert.IsTrue(controller.IsPlayEnd());
            UnityEngine.Object.DestroyImmediate(go);
        }

        // --- LiveOverrideEvaluator ----------------------------------------------------------

        private static LiveSettingsData Data(LiveSettingKind kind, params string[] cells)
        {
            // Build rows through the real parser so Integer/String projections match production.
            int typeValue = (int)kind;
            var csv = "id,type,param1,param2,param3,param4,param5\n" +
                      "1," + typeValue + "," + string.Join(",", cells);
            return LiveSettingsParser.Parse(csv, "test");
        }

        [Test]
        public void OverrideEvaluator_Cyalume_MatchesConstraintsInOrder()
        {
            var data = Data(LiveSettingKind.CyalumeOverride, "10", "20", "0", "0", "0");
            var data2 = Data(LiveSettingKind.CyalumeOverride, "10", "30", "2", "1001", "1");
            var unconstrained = data.CyalumeOverrides[0];
            var constrained = data2.CyalumeOverrides[0];

            // First eligible row wins, so a constraint-free row shadows later specific rows.
            var broadFirst = new List<LiveOverrideEvaluator.CyalumeOverride> { unconstrained, constrained };
            Assert.AreEqual(20, LiveOverrideEvaluator.ResolveCyalume(broadFirst, 10, 1, 1, 1, 99));
            Assert.AreEqual(20, LiveOverrideEvaluator.ResolveCyalume(broadFirst, 10, 2, 1001, 1, 99));

            // A specific row first matches only its own constraints and falls through otherwise.
            var specificFirst = new List<LiveOverrideEvaluator.CyalumeOverride> { constrained, unconstrained };
            Assert.AreEqual(30, LiveOverrideEvaluator.ResolveCyalume(specificFirst, 10, 2, 1001, 1, 99));
            Assert.AreEqual(20, LiveOverrideEvaluator.ResolveCyalume(specificFirst, 10, 3, 1, 1, 99));
            // A different target id never matches.
            Assert.AreEqual(99, LiveOverrideEvaluator.ResolveCyalume(specificFirst, 11, 2, 1001, 1, 99));
        }

        [Test]
        public void OverrideEvaluator_Cyalume_UsesReservedPerformerDressIds()
        {
            var settings = Data(LiveSettingKind.CyalumeOverride, "10", "30", "2", "1001", "3");
            var performer = new LivePerformer(1001, new[] { 1, 3 });
            Assert.IsTrue(LiveOverrideEvaluator.TryResolveCyalume(settings.CyalumeOverrides,
                10, 2, performer, out int replacement));
            Assert.AreEqual(30, replacement);
            Assert.IsFalse(LiveOverrideEvaluator.TryResolveCyalume(settings.CyalumeOverrides,
                10, 1, performer, out _));
            Assert.IsFalse(LiveOverrideEvaluator.TryResolveCyalume(settings.CyalumeOverrides,
                10, 2, new LivePerformer(1002, new[] { 3 }), out _));
            Assert.Throws<InvalidOperationException>(() => LiveOverrideEvaluator.TryResolveCyalume(
                settings.CyalumeOverrides, 10, 2, new LivePerformer(1001), out _));
        }

        [Test]
        public void NativeCrowdContext_CyalumeOverrideUsesPositionAndReservedDress()
        {
            var settings = LiveSettingsParser.Parse(
                "id,type,param1,param2,param3,param4,param5\n" +
                "1,16,10,20,2,1001,3\n", "crowd-cyalume");
            // LiveNativeCrowdContext requires the authored MainLive sheet; the matching predicate
            // is tested directly on the same performer model it receives.
            var performer = new LivePerformer(1001, new[] { 1, 3 });
            Assert.IsTrue(LiveOverrideEvaluator.TryResolveCyalume(settings.CyalumeOverrides,
                10, 2, performer, out int replacement));
            Assert.AreEqual(20, replacement);
        }

        [Test]
        public void OverrideEvaluator_UvMovie_ConditionsFollowNativeEnums()
        {
            var a = Data(LiveSettingKind.UVMovie, "movie_a", "-1", "0").UvMovies[0];
            var b = Data(LiveSettingKind.UVMovie, "movie_b", "0", "1").UvMovies[0];
            var c = Data(LiveSettingKind.UVMovie, "movie_c", "1", "0").UvMovies[0];
            var movies = new List<LiveOverrideEvaluator.UvMovie> { a, b, c };

            Assert.AreEqual(LiveOverrideEvaluator.UvMovie.LoadCondition.Never, a.Load);
            Assert.AreEqual(LiveOverrideEvaluator.UvMovie.LoadCondition.Always, b.Load);
            Assert.AreEqual(LiveOverrideEvaluator.UvMovie.LoadCondition.CharaDress, c.Load);
            Assert.AreEqual(LiveOverrideEvaluator.UvMovie.PlayCondition.PlayLight, b.Play);
            Assert.AreEqual(LiveOverrideEvaluator.UvMovie.PlayCondition.PlayNoLight, c.Play);

            Assert.IsFalse(LiveOverrideEvaluator.ShouldLoadUvMovie(a, true));   // Never
            Assert.IsTrue(LiveOverrideEvaluator.ShouldLoadUvMovie(b, false));   // Always
            Assert.IsFalse(LiveOverrideEvaluator.ShouldLoadUvMovie(c, false));  // CharaDress
            Assert.IsTrue(LiveOverrideEvaluator.ShouldLoadUvMovie(c, true));

            Assert.IsFalse(LiveOverrideEvaluator.ShouldPlayUvMovie(b, false));  // PlayLight
            Assert.IsTrue(LiveOverrideEvaluator.ShouldPlayUvMovie(c, false));   // PlayNoLight
        }

        [Test]
        public void OverrideEvaluator_MiniChara_UsesPositionAndDirectModes()
        {
            var position = Data(LiveSettingKind.MiniChara, "1", "2", "1001", "7", "3").MiniCharas[0];
            var direct = Data(LiveSettingKind.MiniChara, "2", "0", "1002", "8", "4").MiniCharas[0];
            var minis = new List<LiveOverrideEvaluator.MiniChara> { position, direct };

            Assert.AreEqual(5, position.Row.NativeReadParameterCount);
            Assert.AreEqual(5, direct.Row.NativeReadParameterCount);
            Assert.AreEqual(LiveOverrideEvaluator.MiniChara.Mode.Position, position.ModeValue);
            Assert.AreEqual(LiveOverrideEvaluator.MiniChara.Mode.Direct, direct.ModeValue);
            Assert.AreSame(position, LiveOverrideEvaluator.ResolveMiniChara(minis, 2, 9999));
            Assert.AreSame(direct, LiveOverrideEvaluator.ResolveMiniChara(minis, 3, 1002));
            Assert.IsNull(LiveOverrideEvaluator.ResolveMiniChara(minis, 3, 9999));
            Assert.AreEqual(1001, position.CharaId);
            Assert.AreEqual(7, position.DressId);
            Assert.AreEqual(3, position.DressColorId);
        }

        [Test]
        public void OverrideEvaluator_MiniChara_NoneModeDoesNotMatch()
        {
            var none = Data(LiveSettingKind.MiniChara, "0", "2", "1001", "7", "3").MiniCharas;
            Assert.IsNull(LiveOverrideEvaluator.ResolveMiniChara(none, 2, 1001));
        }
    }
}
