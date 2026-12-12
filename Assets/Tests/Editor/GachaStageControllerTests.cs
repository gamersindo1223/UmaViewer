using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic local fixtures only. No scene loads, sessions, models or network.
    public class GachaStageControllerTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<GachaStageController> stages = new List<GachaStageController>();
        Dictionary<string, Object> sources;
        Dictionary<string, UmaDatabaseEntry> index;
        GameObject parent;

        [SetUp]
        public void SetUp()
        {
            parent = New("Synthetic session root");
            sources = new Dictionary<string, Object>(StringComparer.Ordinal);
            var course = New("Synthetic course");
            var gate = New("gate01", course.transform);
            New("monitor_1_a_long_shot_star", gate.transform);
            New("monitor_2_the_favorite_star", gate.transform);
            New("monitor_3_eclipse_first_the_rest_nowhere", gate.transform);
            var numbers = New("gate_number", gate.transform);
            for (int i = 0; i < 10; i++)
            {
                // Deliberately NOT equally spaced. The stage must use each node.
                New("pos_gate_" + (i + 1).ToString("D2"), course.transform).transform.localPosition = new Vector3(i * i + 0.25f, i, -i);
                New("number_" + (i + 1).ToString("D2"), numbers.transform);
            }
            sources.Add(GachaStageController.CourseAssetKey, course);
            var corridor = New("Synthetic wooden corridor");
            New("floor", corridor.transform);
            New("corridor", corridor.transform);
            New("door_normal", corridor.transform);
            New("door_ssr", corridor.transform);
            sources.Add(GachaStageController.CorridorAssetKey, corridor);
            foreach (string key in new[] { GachaStageController.NormalGateAssetKey, GachaStageController.GoldGateAssetKey, GachaStageController.RainbowGateAssetKey })
            {
                var prefab = New(System.IO.Path.GetFileName(key));
                New("normal_l", prefab.transform).transform.localPosition = new Vector3(-2, 3, 4);
                New("normal_r", prefab.transform).transform.localPosition = new Vector3(2, 3, 4);
                prefab.AddComponent<Animator>();
                sources.Add(key, prefab);
            }
            sources.Add(GachaStageController.GateOpeningAssetKey, GateClip(false));
            sources.Add(GachaStageController.GateOpenedAssetKey, GateClip(true));
            foreach (int rarity in new[] { 1, 2, 3 }) sources.Add(GachaStageController.GateEffectAssetKey(rarity), New("Synthetic gate effect " + rarity));
            foreach (int effect in new[] { 5, 6 }) sources.Add("3d/effect/gacha/pfb_eff_gacha_" + effect.ToString("D3"), New("Synthetic billboard " + effect));
            index = sources.Keys.ToDictionary(key => key, key => new UmaDatabaseEntry { Name = key }, StringComparer.Ordinal);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var stage in stages) stage.Dispose();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            stages.Clear(); objects.Clear();
        }

        [TestCase(1)]
        [TestCase(10)]
        public void CreatesTenSeparateIronGatesAtAuthoredNodesAndKeepsWoodenCorridor(int count)
        {
            var stage = Prepare(Request(count, 1));
            var cut = Cut(0, GachaPreviewPhase.StartingGates, -1);
            stage.Bind(cut, Sheet(0), 0, 2);
            stage.Enter(cut); stage.Evaluate(0);
            Assert.That(stage.GateCount, Is.EqualTo(10));
            var course = stage.GetLoadedBackground(0);
            var original = (GameObject)sources[GachaStageController.CourseAssetKey];
            for (int i = 0; i < 10; i++)
            {
                string path = "pos_gate_" + (i + 1).ToString("D2");
                var node = course.transform.Find(path);
                Assert.That(node.childCount, Is.EqualTo(1));
                Assert.That(node.localPosition, Is.EqualTo(original.transform.Find(path).localPosition));
                Assert.That(node.GetChild(0).Find("normal_l"), Is.Not.Null);
                Assert.That(node.GetChild(0).Find("normal_r"), Is.Not.Null);
                Assert.That(stage.IsGateOpen(i), Is.EqualTo(i >= count));
                Assert.That(course.transform.Find("gate01/gate_number/number_" + (i + 1).ToString("D2")).gameObject.activeSelf, Is.EqualTo(i < count));
            }
            var corridor = stage.GetLoadedBackground(1);
            Assert.That(corridor.transform.Find("floor"), Is.Not.Null);
            Assert.That(corridor.transform.Find("corridor"), Is.Not.Null);
            Assert.That(corridor.transform.Find("door_normal").gameObject.activeSelf, Is.True);
            Assert.That(corridor.transform.Find("door_ssr").gameObject.activeSelf, Is.False);
            Assert.That(corridor.activeSelf, Is.False);
        }

        [TestCase(1, 1, 0)]
        [TestCase(2, 2, 0)]
        [TestCase(3, 2, 6)]
        [TestCase(4, 3, 0)]
        [TestCase(5, 3, 5)]
        [TestCase(6, 3, 6)]
        [TestCase(7, 2, 5)]
        public void BillboardVariantsUseNativeNonRarityGrouping(int variant, int billboard, int effect)
        {
            Assert.That(GachaStageController.BillboardVariant(variant), Is.EqualTo(billboard));
            Assert.That(GachaStageController.BillboardEffectId(variant), Is.EqualTo(effect));
            var stage = Prepare(Request(1, 1).WithPresentation(2, variant, new[] { 1 }));
            Assert.That(stage.GetLoadedBackground(1).transform.Find("door_ssr").gameObject.activeSelf, Is.True);
            var gate = stage.GetLoadedBackground(0).transform.Find("gate01");
            Assert.That(gate.Find("monitor_1_a_long_shot_star").gameObject.activeSelf, Is.EqualTo(billboard == 1));
            Assert.That(gate.Find("monitor_2_the_favorite_star").gameObject.activeSelf, Is.EqualTo(billboard == 2));
            Assert.That(gate.Find("monitor_3_eclipse_first_the_rest_nowhere").gameObject.activeSelf, Is.EqualTo(billboard == 3));
        }

        [Test]
        public void PromotionChangesCurrentDoorAtEventAndRewindRestoresPreviousRarity()
        {
            var stage = Prepare(Request(10, 3).WithPresentation(1, 1, Enumerable.Repeat(1, 10)));
            var cut = Cut(4, GachaPreviewPhase.Promotion, 6, 24, 3);
            var sheet = Sheet(0, Command(35, -1, true, true, false));
            stage.Bind(cut, sheet, 5, 2);
            stage.Enter(cut); stage.Evaluate(24f / 30);
            Assert.That(stage.GetVisibleDoorRarity(6), Is.EqualTo(1));
            stage.Evaluate(35f / 30);
            Assert.That(stage.GetVisibleDoorRarity(6), Is.EqualTo(3));
            Assert.That(stage.GetGateEffectRarity(6), Is.EqualTo(3));
            Assert.That(stage.GetGateEffectRarity(0), Is.Zero);
            stage.Evaluate(35f / 30);
            Assert.That(stage.GetVisibleDoorRarity(6), Is.EqualTo(3));
            stage.Evaluate(24f / 30);
            Assert.That(stage.GetVisibleDoorRarity(6), Is.EqualTo(1));
            Assert.That(stage.GetGateEffectRarity(6), Is.Zero);
            Assert.That(sheet._eventKeys.thisList[0].eventList[0].serializedParamter, Does.Contain("-1"));
        }

        [Test]
        public void GateCommandsBeforeCutEntryDoNotReplay()
        {
            var stage = Prepare(Request(10, 1));
            var cut = Cut(0, GachaPreviewPhase.GateExit, 2, 24);
            stage.Bind(cut, Sheet(0, Command(20, -1, false, true, true)), 0, 2);
            stage.Enter(cut); stage.Evaluate(24f / 30);
            Assert.That(stage.IsGateOpen(2), Is.False);
            Assert.That(stage.GetGateEffectRarity(2), Is.Zero);
        }

        [Test]
        public void UnoccupiedGateAcceptsOpenAndChangeButDoesNotPlayAResultEffect()
        {
            var stage = Prepare(Request(1, 1));
            var cut = Cut(0, GachaPreviewPhase.GateExit, 0);
            stage.Bind(cut, Sheet(0, Command(30, 9, true, true, true)), 0, 2);
            stage.Enter(cut); stage.Evaluate(1);
            Assert.That(stage.IsGateOpen(9), Is.True);
            Assert.That(stage.GetVisibleDoorRarity(9), Is.EqualTo(1));
            Assert.That(stage.GetGateEffectRarity(9), Is.Zero);
        }

        [Test]
        public void LaterUnpromotedRevealOpensItsGateWithoutAnExtraGateCut()
        {
            var stage = Prepare(Request(10, 2));
            var common = Cut(0, GachaPreviewPhase.StartingGates, -1);
            var gateExit = Cut(1, GachaPreviewPhase.GateExit, 0);
            var reveal = Cut(2, GachaPreviewPhase.CharacterReveal, 0, 6);
            var later = Cut(3, GachaPreviewPhase.CharacterReveal, 1, 6);
            stage.Bind(common, Sheet(0, Command(10, 0, true, true, false)), 0, 1);
            stage.Bind(gateExit, Sheet(0, Command(20, -1, false, false, true)), 1, 1);
            stage.Bind(reveal, Sheet(0), 2, 1);
            stage.Bind(later, Sheet(0), 3, 1);
            stage.Enter(later); stage.Evaluate(6f / 30);
            Assert.That(stage.IsGateOpen(0), Is.True);
            Assert.That(stage.IsGateOpen(1), Is.True);
            Assert.That(stage.IsGateOpen(2), Is.False);
            Assert.That(stage.GetVisibleDoorRarity(1), Is.EqualTo(2));
            Assert.That(stage.GetGateEffectRarity(0), Is.Zero);
            // Same asset name, different cut identity, plus rewind to an earlier cut.
            stage.Enter(common); stage.Evaluate(0);
            Assert.That(stage.IsGateOpen(0), Is.False);
            Assert.That(stage.IsGateOpen(1), Is.False);
            Assert.That(stage.GetVisibleDoorRarity(0), Is.EqualTo(1));
        }

        [Test]
        public void OpenEventUsesOpeningClipButNativeSetOpenUsesConstantOpenClip()
        {
            var stage = Prepare(Request(10, 1));
            var cut = Cut(0, GachaPreviewPhase.GateExit, 2);
            stage.Bind(cut, Sheet(0, Command(30, -1, false, false, true)), 0, 2);
            stage.Enter(cut); stage.Evaluate(1.25f);
            Transform leaf = stage.GetLoadedBackground(0).transform.Find("pos_gate_03").GetChild(0).Find("normal_l");
            Assert.That(leaf.localPosition.x, Is.EqualTo(2.5f).Within(0.0001));
            stage.Evaluate(0);
            Assert.That(leaf.localPosition.x, Is.EqualTo(-2));
            var reveal = Cut(1, GachaPreviewPhase.CharacterReveal, 2, 6);
            stage.Bind(reveal, Sheet(0), 2, 1);
            stage.Enter(reveal); stage.Evaluate(6f / 30);
            Assert.That(leaf.localPosition.x, Is.EqualTo(77).Within(0.0001), "Uses open02, not open01's last value10.");
            Assert.That(((GameObject)sources[GachaStageController.NormalGateAssetKey]).transform.Find("normal_l").localPosition.x, Is.EqualTo(-2));
        }

        [Test]
        public void SharedBackgroundByPositionIsStableAcrossRepeatedCuts()
        {
            var stage = Prepare(Request(10, 1));
            var first = Cut(0, GachaPreviewPhase.Introduction, -1);
            var second = Cut(1, GachaPreviewPhase.StartingGates, -1);
            var third = Cut(2, GachaPreviewPhase.StartingGates, -1);
            stage.Bind(first, Sheet(1), 0, 1);
            stage.Bind(second, Sheet(0), 1, 1);
            stage.Bind(third, Sheet(0), 2, 1);
            var course = stage.GetLoadedBackground(0);
            var corridor = stage.GetLoadedBackground(1);
            Vector3 baseline = course.transform.localPosition;
            stage.Enter(first); stage.Evaluate(0);
            Assert.That(corridor.activeSelf, Is.True);
            Assert.That(course.activeSelf, Is.False);
            stage.Enter(second); stage.Evaluate(0);
            course.transform.localPosition = new Vector3(300, 400, 500);
            stage.Enter(third); stage.Evaluate(0);
            Assert.That(stage.GetLoadedBackground(0), Is.SameAs(course));
            Assert.That(course.transform.localPosition, Is.EqualTo(baseline));
            Assert.That(corridor.activeSelf, Is.False);
            Assert.That(parent.transform.childCount, Is.EqualTo(2));
        }

        [Test]
        public void DefaultsUseCapturedSlotPosesNotGateSpacingOrModelIdentity()
        {
            parent.transform.position = new Vector3(10, 20, 30);
            var stage = Prepare(Request(10, 2));
            Assert.Throws<InvalidOperationException>(() => stage.GetInitialPosition(6));
            var positions = Enumerable.Range(0, 10).Select(i => parent.transform.TransformPoint(new Vector3(i + 9, 2, -4))).ToArray();
            stage.CaptureInitialPositions(positions);
            stage.CaptureInitialPositions(Enumerable.Repeat(Vector3.one * 900, 10).ToArray());
            Assert.That(stage.GetInitialPosition(6), Is.EqualTo(new Vector3(15, 2, -4)));
            var group = new TimelineCharacterGroupData { _characterKeys = new TimelineKeyCharacterDataList { _characterType = 0 } };
            Assert.That(stage.GetInitialPosition(group, Cut(0, GachaPreviewPhase.CharacterReveal, 6, 6)), Is.EqualTo(new Vector3(15, 2, -4)));
            group._characterKeys._characterType = 1;
            Assert.That(stage.GetInitialPosition(group, Cut(0, GachaPreviewPhase.GateExit, 6)), Is.EqualTo(Vector3.zero));
            var ssr = Prepare(Request(10, 3));
            ssr.CaptureInitialPositions(positions);
            group._characterKeys._characterType = 0;
            Assert.That(ssr.GetInitialPosition(group, Cut(1, GachaPreviewPhase.CommonReveal, 6)), Is.EqualTo(new Vector3(15, 2, -4)));
            Assert.That(ssr.GetInitialPosition(group, Cut(2, GachaPreviewPhase.CharacterReveal, 6)), Is.EqualTo(Vector3.zero));
        }

        [Test]
        public void BindPreSamplesAuthoredGroupOrderForDirectSeekAndSharesOneBackgroundGraph()
        {
            var stage = Prepare(Request(10, 2));
            var sheet = Sheet(0);
            sheet._characterList = new List<TimelineCharacterGroupData>();
            for (int i = 0; i < 10; i++)
            {
                var clip = new AnimationClip { name = "Synthetic position " + i };
                objects.Add(clip);
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.x"),
                    AnimationCurve.Linear(0, 50 + i, 1, 50 + i));
                sheet._characterList.Add(new TimelineCharacterGroupData
                {
                    _characterKeys = new TimelineKeyCharacterDataList { _characterType = 1, _charaIndex = 19 - i },
                    _characterMotionKeys = new TimelineKeyCharacterMotionDataList
                    {
                        thisList = new List<TimelineKeyCharacterMotionData>
                        {
                            new TimelineKeyCharacterMotionData { _frame = 0, _positionClip = clip, _playSpeed = 1 }
                        }
                    }
                });
            }
            var start = Cut(0, GachaPreviewPhase.StartingGates, -1);
            stage.Bind(start, sheet, 0, 2);
            Assert.That(stage.HasInitialPositions, Is.True);
            Assert.That(stage.GetInitialPosition(7).x, Is.EqualTo(57).Within(0.0001));
            var firstSampler = stage.GetBackgroundSampler(0);
            var later = Cut(1, GachaPreviewPhase.CharacterReveal, 7, 6);
            stage.Bind(later, Sheet(0), 2, 1);
            stage.Enter(later); stage.Evaluate(6f / 30);
            Assert.That(stage.GetBackgroundSampler(0), Is.SameAs(firstSampler));
            Assert.That(stage.GetBackgroundSampler(1), Is.Not.SameAs(firstSampler));
            Assert.That(stage.GetInitialPosition(7).x, Is.EqualTo(57).Within(0.0001));
        }

        [Test]
        public void FailedPreparationRollsBackClonesWithoutDestroyingBorrowedSources()
        {
            var source = (GameObject)sources[GachaStageController.CourseAssetKey];
            Object.DestroyImmediate(source.transform.Find("pos_gate_05").gameObject);
            var stage = new GachaStageController();
            stages.Add(stage);
            Assert.Throws<InvalidOperationException>(() => stage.Prepare(Request(10, 1), parent.transform, index, Load));
            Assert.That(parent.transform.childCount, Is.Zero);
            Assert.That(source != null, Is.True);
            Assert.That(sources.Values.All(value => value != null), Is.True);
            stage.Dispose(); stage.Dispose();
        }

        [Test]
        public void DisposeTwiceReleasesOnlyOwnedRootsAndGraphs()
        {
            var unrelated = New("Caller-owned object", parent.transform);
            var stage = Prepare(Request(1, 1));
            var course = stage.GetLoadedBackground(0);
            var corridor = stage.GetLoadedBackground(1);
            stage.Dispose(); stage.Dispose();
            Assert.That(course == null, Is.True);
            Assert.That(corridor == null, Is.True);
            Assert.That(unrelated != null, Is.True);
            Assert.That(parent.transform.childCount, Is.EqualTo(1));
            Assert.That(sources.Values.All(value => value != null), Is.True);
            Assert.Throws<ObjectDisposedException>(() => stage.GetLoadedBackground(0));
        }

        [Test]
        public void PanParticleStateDoesNotRerollOrAdvanceTwiceOnRepeatedEvaluation()
        {
            var prefab = (GameObject)sources[GachaStageController.GateEffectAssetKey(1)];
            var source = prefab.AddComponent<ParticleSystem>();
            var main = source.main;
            main.playOnAwake = false; main.loop = true; main.startLifetime = 10;
            source.useAutoRandomSeed = false; source.randomSeed = 321;
            source.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            var stage = Prepare(Request(10, 1));
            var cut = Cut(0, GachaPreviewPhase.StartingGates, -1);
            stage.Bind(cut, Sheet(0, Command(30, 0, true, true, false)), 0, 3);
            stage.Enter(cut); stage.Evaluate(2);
            var instance = stage.GetLoadedBackground(0).transform.Find("pos_gate_01").GetComponentsInChildren<ParticleSystem>(true).Single();
            int count = instance.particleCount;
            float particleTime = instance.time;
            stage.Evaluate(2);
            Assert.That(instance.particleCount, Is.EqualTo(count));
            Assert.That(instance.time, Is.EqualTo(particleTime));
            stage.Evaluate(0); stage.Evaluate(2);
            Assert.That(instance.particleCount, Is.EqualTo(count));
            Assert.That(instance.randomSeed, Is.EqualTo(321u));
            Assert.That(instance.main.loop, Is.True, "Native disables playOnAwake, not looping.");
            Assert.That(source.randomSeed, Is.EqualTo(321u));
            Assert.That(source.main.loop, Is.True);
        }

        [Test]
        public void AssetClosureIncludesGateResourcesAndRejectsMissingExactEntries()
        {
            var preview = Request(10, 3).WithPresentation(1, 7, Enumerable.Repeat(2, 10));
            index[GachaStageController.NormalGateAssetKey].Prerequisites = "synthetic/dependency";
            index.Add("synthetic/dependency", new UmaDatabaseEntry { Name = "synthetic/dependency" });
            var assets = GachaStageController.RequiredAssets(preview, index).Select(a => a.Name).ToList();
            Assert.That(assets, Does.Contain(GachaStageController.GoldGateAssetKey));
            Assert.That(assets, Does.Contain(GachaStageController.RainbowGateAssetKey));
            Assert.That(assets, Does.Contain("3d/effect/gacha/pfb_eff_gacha_005"));
            Assert.That(assets.IndexOf("synthetic/dependency"), Is.LessThan(assets.IndexOf(GachaStageController.NormalGateAssetKey)));
            index.Remove(GachaStageController.GateOpenedAssetKey);
            Assert.Throws<InvalidOperationException>(() => GachaStageController.RequiredAssets(preview, index));
        }

        [TestCase(-1, 7, 10, 7)]
        [TestCase(-4, 3, 10, 3)]
        [TestCase(-1, -1, 10, -1)]
        [TestCase(9, 0, 1, 9)]
        [TestCase(10, 0, 10, -1)]
        [TestCase(0, -1, 1, 0)]
        public void EventNineCurrentResultAndOutOfRangeSemantics(int selector, int current, int count, int expected)
            => Assert.That(GachaStageController.ResolveGateActionIndex(selector, current, count), Is.EqualTo(expected));

        [Test]
        public void CompletionOpensAllTenGatesWithFinalResultRarities()
        {
            var stage = Prepare(Request(10, 3).WithPresentation(1, 1, Enumerable.Repeat(1, 10)));
            var completion = Cut(0, GachaPreviewPhase.Completion, -1);
            stage.Bind(completion, Sheet(0), 0, 2);
            stage.Enter(completion);
            stage.Evaluate(0);
            for (int i = 0; i < 10; i++)
            {
                Assert.That(stage.IsGateOpen(i), Is.True);
                Assert.That(stage.GetVisibleDoorRarity(i), Is.EqualTo(3));
            }
        }

        [Test]
        public void GateEffectSoundTracksMapNormalGoldAndRainbowCuesAndSkipBeforeEntryOrUnoccupied()
        {
            var preview = Request(10, 3).WithPresentation(1, 1, new[] { 1, 2, 3, 1, 1, 1, 1, 1, 1, 1 });
            var starting = Cut(0, GachaPreviewPhase.StartingGates, -1, entry: 10);
            var startingSheet = Sheet(0,
                Command(8, 0, true, true, false),
                Command(12, 0, true, true, false),
                Command(15, 1, true, true, false),
                Command(18, 2, true, true, false),
                Command(20, 3, true, false, true));
            var startingTracks = GachaStageController.BuildGateEffectSoundTracks(preview, starting, startingSheet);
            Assert.That(startingTracks.Count, Is.EqualTo(3));
            Assert.That(startingTracks.Select(t => t._keys.thisList[0]._frame), Is.EqualTo(new[] { 12, 15, 18 }));
            Assert.That(startingTracks.Select(t => t._keys.thisList[0]._seData._sheetName),
                Is.All.EqualTo(GachaStageController.GateSfxSheetName));
            Assert.That(startingTracks.Select(t => t._keys.thisList[0]._seData._id),
                Is.EqualTo(new[] { "snd_sfx_gacha_015", "snd_sfx_gacha_016", "snd_sfx_gacha_017" }));

            var promotion = Cut(1, GachaPreviewPhase.Promotion, 0, entry: 24, rarity: 3);
            var promoTracks = GachaStageController.BuildGateEffectSoundTracks(preview, promotion,
                Sheet(0, Command(35, -1, true, true, false)));
            Assert.That(promoTracks.Count, Is.EqualTo(1));
            Assert.That(promoTracks[0]._keys.thisList[0]._seData._id, Is.EqualTo("snd_sfx_gacha_017"));

            var single = Request(1, 1);
            var unoccupied = GachaStageController.BuildGateEffectSoundTracks(single,
                Cut(0, GachaPreviewPhase.GateExit, 0), Sheet(0, Command(10, 5, true, true, false)));
            Assert.That(unoccupied, Is.Empty);
        }

        private GachaStageController Prepare(GachaPreviewRequest request)
        {
            var stage = new GachaStageController(); stages.Add(stage);
            stage.Prepare(request, parent.transform, index, Load);
            return stage;
        }

        private Object Load(UmaDatabaseEntry entry, Type type) => sources[entry.Name];

        private GameObject New(string name, Transform owner = null)
        {
            var value = new GameObject(name); objects.Add(value);
            if (owner != null) value.transform.SetParent(owner, false);
            return value;
        }

        private AnimationClip GateClip(bool opened)
        {
            var clip = new AnimationClip { name = opened ? "Synthetic open02" : "Synthetic open01" };
            objects.Add(clip);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("normal_l", typeof(Transform), "m_LocalPosition.x"),
                AnimationCurve.Linear(0, opened ? 77 : 0, 1, opened ? 77 : 10));
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("normal_r", typeof(Transform), "m_LocalPosition.x"),
                AnimationCurve.Linear(0, opened ? -77 : 0, 1, opened ? -77 : -10));
            return clip;
        }

        private CutInTimelineWorkSheet Sheet(int positionIndex, params TimelineKeyEventData[] events)
        {
            var sheet = ScriptableObject.CreateInstance<CutInTimelineWorkSheet>(); objects.Add(sheet);
            sheet._eventKeys = new TimelineKeyEventDataList { thisList = events.ToList() };
            sheet._bgList = new List<TimelineBackGroundData>
            {
                new TimelineBackGroundData
                {
                    _keys = new TimelineKeyBackGroundDataList
                    {
                        _loadedType = 1, _positionIndex = positionIndex,
                        thisList = new List<TimelineKeyBackGroundData> { new TimelineKeyBackGroundData { _frame = 0, _visible = true } }
                    }
                }
            };
            return sheet;
        }

        private static TimelineKeyEventData Command(int frame, int selector, bool change, bool effect, bool open)
            => new TimelineKeyEventData
            {
                _frame = frame,
                eventList = new List<EventData>
                {
                    new EventData
                    {
                        eventId = 9,
                        serializedParamter = JsonUtility.ToJson(new GachaStageController.GateAction
                        {
                            CharaIndex = selector, IsChangeGate = change,
                            IsPlayEffect = effect, IsGateOpen = open, Frame = frame
                        })
                    }
                }
            };

        private static GachaPreviewCut Cut(int id, GachaPreviewPhase phase, int result, int entry = 0, int rarity = 0)
            => (GachaPreviewCut)Activator.CreateInstance(typeof(GachaPreviewCut),
                BindingFlags.Instance | BindingFlags.NonPublic, null,
                new object[] { id, phase, result, "synthetic/repeated_asset", entry, rarity }, null);

        private static GachaPreviewRequest Request(int count, int rarity)
        {
            // Immutable catalog entries are built without a DB/singleton fixture.
            var ctor = typeof(GachaReplayEntry).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
            object[] values = ctor.GetParameters().Select(parameter =>
            {
                switch (parameter.Name)
                {
                    case "rarity": return (object)rarity;
                    case "cardId": return 101;
                    case "charaId": return 1001;
                    case "dressId": return 1;
                    case "required": return Array.Empty<UmaDatabaseEntry>();
                    case "errors": return Array.Empty<string>();
                    default: return parameter.ParameterType == typeof(string) ? "Synthetic" : null;
                }
            }).ToArray();
            var entry = (GachaReplayEntry)ctor.Invoke(values);
            return count == 1 ? GachaPreviewRequest.Single(entry) : GachaPreviewRequest.Ten(Enumerable.Repeat(entry, 10));
        }
    }
}
