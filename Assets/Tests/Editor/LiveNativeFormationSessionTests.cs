using System;
using System.Collections.Generic;
using System.Linq;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Source regressions only. Fixtures install a finalized, in-memory native model
    // binding; they do not load Config, game bundles, scenes, or a production shader substitute.
    public sealed class LiveNativeFormationSessionTests
    {
        sealed class ActorFixture
        {
            public LiveActiveOutfitOwner Owner;
            public LiveTimelineCharaLocator Locator;
            public LiveLoadedModelParts[] Models;
        }
        readonly List<Object> objects = new List<Object>();
        readonly List<IDisposable> lifetimes = new List<IDisposable>();
        T Keep<T>(T value) where T : Object { objects.Add(value); return value; }
        T Own<T>(T value) where T : IDisposable { lifetimes.Add(value); return value; }
        Transform Node(string name, Transform parent = null, Vector3 position = default)
        {
            var node = Keep(new GameObject(name)).transform;
            if (parent != null) node.SetParent(parent, false);
            node.localPosition = position; return node;
        }
        [TearDown] public void Cleanup()
        {
            for (int i = lifetimes.Count - 1; i >= 0; i--) lifetimes[i].Dispose();
            lifetimes.Clear();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            objects.Clear();
        }
        ActorFixture Actor(int slot, int height = 158, float firstBodyScale = 1f, float secondBodyScale = 1.25f)
        {
            var chara = LiveModelPlanTests.Chara(); chara["scale"] = height;
            var selection = new LiveActorSelection(slot, 1001, 0, new[] { 7, 7 }, new[] { 2, 3 }, new[] { -1, -1 });
            var plan = LiveNativeModelResolver.Resolve(selection, new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { chara }, LiveModelPlanTests.BaseAssets()));
            var actorRoot = Node("Actor" + slot); var models = new List<LiveLoadedModelParts>();
            var shaders = LiveModelMaterialBindingTests.ReferenceShaders();
            for (int dress = 0; dress < plan.Models.Count; dress++)
            {
                var context = plan.Models[dress];
                var container = Node("Dress" + dress, actorRoot).gameObject.AddComponent<UmaContainerCharacter>();
                container.ExternalAnimationClock = true;
                container.BodyScale = dress == 0 ? firstBodyScale : secondBodyScale;
                container.cySpringDataContainers = new List<CySpringDataContainer>();
                container.Position = Node("Position", container.transform);
                container.Position.localScale = Vector3.one * container.BodyScale;
                var hip = Node("Hip", container.Position, Vector3.up * .4f);
                var chest = Node("Chest", hip, Vector3.up * .6f);
                var head = Node("Head", chest, Vector3.up * .5f);
                var waist = Node("Waist", hip, Vector3.up * .1f);
                container.HeadBone = head.gameObject;
                container.Body = Node("Body", container.transform).gameObject;
                var holder = container.Body.AddComponent<AssetHolder>();
                holder._assetTable = new AssetTable { list = new List<StringObjectPair> {
                    new StringObjectPair { Key = "head", Value = head.gameObject },
                    new StringObjectPair { Key = "waist", Value = waist.gameObject } } };
                var renderer = Node("M_Body", container.Body.transform).gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = Keep(new Material(Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures")) { name = context.BodyMaterialName });
                var textures = context.Textures.SelectMany(value => new[] { value.DryKey, value.WetKey })
                    .Where(value => value != null).Distinct().ToDictionary(value => value,
                        value => (Texture)Keep(new Texture2D(1, 1) { name = value }));
                var parts = new LiveLoadedModelParts(context, container, new List<LiveLoadedModelResource> {
                    new LiveLoadedModelResource(null, LiveModelResourceRole.Body, container.Body) }, textures, () => { });
                var material = new LiveNativeMaterialBinding(context, parts.AllRenderers, textures, shaders);
                typeof(LiveLoadedModelParts).GetProperty(nameof(LiveLoadedModelParts.Materials)).SetValue(parts, material);
                typeof(LiveLoadedModelParts).GetProperty(nameof(LiveLoadedModelParts.Effects)).SetValue(parts,
                    new LiveNativeModelEffects(Array.Empty<CharaShaderEffectData>(), material, shaders));
                typeof(LiveLoadedModelParts).GetProperty(nameof(LiveLoadedModelParts.AuthoredModelHeight)).SetValue(parts,
                    height * .01f / container.BodyScale);
                // Test-only post-merge installation: avoid invoking the unrelated full
                // native facial/resource initializer while using REAL pose/material owners.
                typeof(UmaContainerCharacter).GetProperty(nameof(UmaContainerCharacter.NativeLiveParts)).SetValue(container, parts);
                var bones = new Dictionary<string, Transform>(StringComparer.Ordinal);
                foreach (var node in container.Position.GetComponentsInChildren<Transform>(true)) bones[node.name] = node;
                typeof(UmaContainerCharacter).GetField("_boneByNameCache", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(container, bones);
                models.Add(parts);
            }
            var owner = actorRoot.gameObject.AddComponent<LiveActiveOutfitOwner>();
            owner.Initialize(plan, models, _ => { }, _ => { }); Own(owner);
            owner.ConfigureRendering(new LiveNativeModelLayerMap(Enumerable.Range(0, 25).ToArray(), new[] { 1, 15, 16 }), false);
            // This is the existing Director consumer, not another session-owned subscription.
            owner.FormationApplied += (model, state) => model.Container.UpdateNativeLiveScale(
                state.Key.IsEnabledScaleFactor ? state.ScaleFactor : 1f);
            var locator = Own(new LiveTimelineCharaLocator(actorRoot, owner));
            return new ActorFixture { Owner = owner, Locator = locator, Models = models.ToArray() };
        }
        LiveNativeFormationSession Session(ActorFixture[] actors, Action<int> scale = null,
            Func<int, IReadOnlyList<Transform>> parents = null)
            => Own(new LiveNativeFormationSession(actors.Select(value => value.Owner).ToArray(),
                actors.Select(value => value.Locator).ToArray(), parents ?? (_ => Array.Empty<Transform>()), scale ?? (_ => { }), false));
        LiveTimelineWorkSheet Sheet(params LiveTimelineKeyFormationOffsetData[] keys)
        {
            var sheet = Keep(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>());
            sheet.enableAtRuntime = true;
            sheet.cameraLookAtKeys = new LiveTimelineKeyCameraLookAtDataList();
            sheet.formationOffsetSet = new LiveTimelineFormationOffsetData();
            if (keys.Length > 0) sheet.formationOffsetSet.centerKeys = List(keys[0]);
            if (keys.Length > 1) sheet.formationOffsetSet.left1Keys = List(keys[1]);
            return sheet;
        }
        static LiveTimelineKeyFormationOffsetDataList List(params LiveTimelineKeyFormationOffsetData[] keys)
        {
            var result = new LiveTimelineKeyFormationOffsetDataList();
            foreach (var key in keys) result.Add(key);
            return result;
        }
        static LiveTimelineKeyFormationOffsetData Key(int frame = 0, int dress = 0, bool visible = true)
            => new LiveTimelineKeyFormationOffsetData { frame = frame, DressIndex = dress, visible = visible };
        static void Vector(Vector3 actual, Vector3 expected) => Assert.That(Vector3.Distance(actual, expected), Is.LessThan(1e-5f));
        static void Rotation(Quaternion actual, Quaternion expected) => Assert.That(Quaternion.Angle(actual, expected), Is.LessThan(.001f));

        [Test]
        public void PrepareSelectsAllDressesBeforeRealIkAndFinalPoseDoesNotDuplicateMicOffsets()
        {
            var a = Actor(0); var b = Actor(1);
            var key = Key(dress: 1); key.Position = new Vector3(3, 4, 5);
            key.IKSystem = LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand;
            key.IKSystemParam1 = 1; key.IsEnabledIKMicStandLOffset = true;
            key.IKMicStandLOffsetHigh = new Vector3(4, 8, 12);
            var hidden = Key(dress: 1, visible: false); hidden.Position = Vector3.one * 90;
            var sheet = Sheet(key, hidden); var session = Session(new[] { a, b });
            var ik = Own(new LiveNativeMotionIkSession(new[] { a.Owner, b.Owner }));
            var inactiveMic = a.Locator.ReservedModels[0].MicNodeLeft;
            var inactiveBefore = inactiveMic.localPosition;
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 1);
            Assert.That(a.Owner.ActiveModelIndex, Is.EqualTo(1)); Assert.That(b.Owner.ActiveModelIndex, Is.EqualTo(1));
            Assert.That(session.PreparedModel(0), Is.SameAs(a.Models[1]));
            Assert.That(session.PreparedModel(1), Is.SameAs(b.Models[1]));
            Assert.That(b.Owner.Visible, Is.False);
            Vector(a.Locator.liveRootTransform.position, Vector3.zero);
            ik.Prepare(sheet, 0, TimelinePlayerMode.Default);
            var mic = a.Locator.CurrentPose.MicNodeLeft;
            var sampled = new Vector3(10, 20, 30); mic.localPosition = sampled;
            Assert.That(session.ApplyPose(1), Is.True);
            Vector(a.Locator.liveRootTransform.position, key.Position);
            Vector(b.Locator.liveRootTransform.position, Vector3.zero);
            Vector(mic.localPosition, sampled);
            ik.Solve();
            Vector(mic.localPosition, sampled + key.IKMicStandLOffsetHigh * .25f);
            Assert.That(session.ApplyPose(1), Is.False); ik.Solve();
            Vector(mic.localPosition, sampled + key.IKMicStandLOffsetHigh * .25f);
            Vector(inactiveMic.localPosition, inactiveBefore);
            Assert.That(a.Models.Concat(b.Models).All(value => value.Container.gameObject.activeSelf), Is.True);
        }

        [Test]
        public void InvisibleKeyStillSelectsDressButSkipsBadInterpolationPoseScaleAndWarmup()
        {
            var a = Actor(0); a.Owner.SetScaleFactor(2);
            var key = Key(4, 1, false); key.warmUpCySpring = true; key.ScaleFactor = 9;
            key.attribute = (LiveTimelineKeyAttribute)524288;
            var next = Key(10); next.interpolateType = LiveCameraInterpolateType.Curve; next.curve = null;
            var sheet = Sheet(key); sheet.formationOffsetSet.centerKeys.Add(next);
            int formation = 0, warm = 0, scale = 0;
            a.Owner.FormationApplied += (_, __) => formation++;
            a.Owner.WarmUpRequested += (_, __, ___) => warm++;
            var session = Session(new[] { a }, _ => scale++);
            session.Prepare(sheet, 5, TimelinePlayerMode.Default, 1); session.ApplyPose(1);
            Assert.That(a.Owner.ActiveModelIndex, Is.EqualTo(1)); Assert.That(a.Owner.Visible, Is.False);
            Assert.That(a.Models.All(value => !value.Container.LiveVisible && value.AllRenderers.All(renderer => renderer.forceRenderingOff)), Is.True);
            Assert.That(a.Owner.ScaleFactor, Is.EqualTo(2));
            Assert.That(formation + warm + scale, Is.Zero);
        }

        [Test]
        public void ChangeVisibilityFalseForcesTrueAndStillAppliesAuthoredHiddenKeyWithoutEditingIt()
        {
            var a = Actor(0); a.Owner.SetVisible(false);
            var key = Key(2, 1, false); key.Position = new Vector3(2, 3, 4);
            key.attribute = (LiveTimelineKeyAttribute)524288; key.ScaleFactor = 1.5f;
            var sheet = Sheet(key); var session = Session(new[] { a });
            session.Prepare(sheet, 2, TimelinePlayerMode.Default, 1, changeVisibility: false);
            Assert.That(a.Owner.Visible && a.Models.All(value => value.Container.LiveVisible), Is.True);
            session.ApplyPose(1);
            Vector(a.Locator.liveRootTransform.position, key.Position);
            Assert.That(a.Owner.ScaleFactor, Is.EqualTo(1.5f));
            Assert.That(key.visible, Is.False, "Formation policy cannot rewrite the IK/current worksheet key.");
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)] [TestCase(5)]
        public void MissingDisabledWrongModeAndFutureListsDoNotMutateHeldActor(int scenario)
        {
            var a = Actor(0); a.Owner.SetActiveModel(1); a.Locator.liveCharaVisible = false;
            a.Locator.liveRootTransform.position = new Vector3(4, 5, 6);
            var key = Key(scenario == 4 ? 10 : 0); var sheet = Sheet(key);
            if (scenario == 0) sheet.formationOffsetSet.centerKeys.attribute = LiveTimelineKeyDataListAttr.Disable;
            if (scenario == 1) sheet.formationOffsetSet.centerKeys.playMode = TimelineKeyPlayMode.DefaultOver;
            if (scenario == 2) sheet.formationOffsetSet.centerKeys.Clear();
            if (scenario == 3) sheet.formationOffsetSet.centerKeys = null;
            if (scenario == 5) sheet.enableAtRuntime = false;
            int calls = 0; var session = Session(new[] { a }, _ => calls++);
            session.Prepare(sheet, 0, TimelinePlayerMode.Light, 1); session.ApplyPose(1);
            Assert.That(a.Owner.ActiveModelIndex, Is.EqualTo(1)); Assert.That(a.Owner.Visible, Is.False);
            Vector(a.Locator.liveRootTransform.position, new Vector3(4, 5, 6));
            Assert.That(calls, Is.Zero);
        }

        [Test]
        public void NegativeDressRejectsWholeAdmissionBeforeMutationAndLargeIndexUsesNativeZero()
        {
            var a = Actor(0); var b = Actor(1); b.Owner.SetActiveModel(1);
            var first = Key(dress: 1); var invalid = Key(dress: -1);
            var sheet = Sheet(first, invalid); var session = Session(new[] { a, b });
            Assert.Throws<ArgumentOutOfRangeException>(() => session.Prepare(sheet, 0, TimelinePlayerMode.Default, 1));
            Assert.That(a.Owner.ActiveModelIndex, Is.Zero); Assert.That(b.Owner.ActiveModelIndex, Is.EqualTo(1));
            invalid.DressIndex = 90;
            first.attribute = (LiveTimelineKeyAttribute)1; // Per-key Disable is not a formation dispatch gate.
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 1); session.ApplyPose(1);
            Assert.That(a.Owner.ActiveModelIndex, Is.EqualTo(1)); Assert.That(b.Owner.ActiveModelIndex, Is.Zero);
        }

        [Test]
        public void EvaluatedStateFansToEveryOutfitAndPropScaleSeesFinalPoseMaterialsAndNativeScale()
        {
            var a = Actor(0, firstBodyScale: .9f, secondBodyScale: 1.2f);
            var key = Key(dress: 1); key.Position = new Vector3(2, 3, 4);
            key.LocalRotationY = 20; key.ScaleFactor = 1.4f; key.CySpringRate = .37f;
            key.attribute = (LiveTimelineKeyAttribute)(524288 | 262144);
            key.IsCastShadow = true; key.IsPositionAddParentNode = true; key.IsLayerIndex = true; key.LayerIndex = 2;
            key.EmissiveColor = Color.red; key.EmissiveScrollTimeScale = 2; key.EmissiveScrollEnergyScale = 3;
            var next = Key(10, 0); next.interpolateType = LiveCameraInterpolateType.Linear;
            next.Position = new Vector3(6, 7, 8); next.LocalRotationY = 60;
            next.attribute = (LiveTimelineKeyAttribute)524288; next.ScaleFactor = 1.8f; next.CySpringRate = .91f;
            next.EmissiveColor = Color.blue; next.EmissiveScrollTimeScale = 6; next.EmissiveScrollEnergyScale = 7;
            var sheet = Sheet(key); sheet.formationOffsetSet.centerKeys.Add(next);
            var before = a.Models.Select(value => value.AllRenderers[0].sharedMaterial).ToArray();
            a.Models[0].AllRenderers[0].enabled = false;
            int scaleCalls = 0, formationCalls = 0;
            a.Owner.FormationApplied += (_, state) => { formationCalls++; Assert.That(state.Key.DressIndex, Is.EqualTo(1)); };
            var session = Session(new[] { a }, slot => {
                Assert.That(slot, Is.Zero); scaleCalls++;
                Assert.That(a.Models.All(value => Mathf.Abs(value.Container.NativeModelScale - 1.6f) < 1e-6f), Is.True);
                Vector(a.Locator.liveRootTransform.position, new Vector3(4, 5, 6));
            });
            session.Prepare(sheet, 5, TimelinePlayerMode.Default, 1); session.ApplyPose(1);
            Assert.That(formationCalls, Is.EqualTo(2)); Assert.That(scaleCalls, Is.EqualTo(1));
            for (int i = 0; i < a.Models.Length; i++)
            {
                var model = a.Models[i]; var pose = a.Locator.ReservedModels[i];
                Assert.That(pose.SpringRate, Is.EqualTo(.37f), "CySpringRate remains the current key, not lerped.");
                Assert.That(pose.IsPositionNodePositionAddParent && pose.IsCastShadow, Is.True);
                Rotation(pose.Position.localRotation, Quaternion.AngleAxis(40, Vector3.up));
                Vector(pose.Position.localScale, Vector3.one * model.Container.BodyScale * 1.6f);
                Assert.That(model.RenderState.ResolveLayer(), Is.EqualTo(16));
                Assert.That(model.AllRenderers[0].shadowCastingMode, Is.EqualTo(ShadowCastingMode.On));
                Assert.That(model.AllRenderers[0].sharedMaterial, Is.SameAs(before[i]));
                Assert.That(before[i].GetColor("_EmissiveColor"), Is.EqualTo(Color.LerpUnclamped(Color.red, Color.blue, .5f)));
                Assert.That(model.Effects.Speed, Is.EqualTo(4)); Assert.That(model.Effects.EnergyScale, Is.EqualTo(5));
            }
            Assert.That(a.Models[0].AllRenderers[0].enabled, Is.False);
            var disabled = Key(10, 1); disabled.IsEmissiveColor = false;
            sheet.formationOffsetSet.centerKeys = List(disabled);
            session.Dispose();
            var resetSession = Session(new[] { a });
            resetSession.Prepare(sheet, 10, TimelinePlayerMode.Default, 2); resetSession.ApplyPose(2);
            for (int i = 0; i < a.Models.Length; i++)
            {
                var model = a.Models[i];
                Assert.That(model.Container.NativeModelScale, Is.EqualTo(1));
                Vector(model.Container.Position.localScale, Vector3.one * model.Container.BodyScale);
                Assert.That(model.AllRenderers[0].sharedMaterial.GetColor("_EmissiveColor"), Is.EqualTo(Color.black));
                Assert.That(model.Effects.Speed, Is.Zero); Assert.That(model.Effects.EnergyScale, Is.Zero);
            }
        }

        [Test]
        public void CameraBaselineUsesHeldMainLookAtTargetNotNextKeyOrAnimatedScale()
        {
            var a = Actor(0, 140); var b = Actor(1, 180);
            var sheet = Sheet();
            var current = new LiveTimelineKeyCameraLookAtData { frame = 2, lookAtType = LiveCameraLookAtType.Character, lookAtCharaPos = (LiveCharaPositionFlag)1 };
            var next = new LiveTimelineKeyCameraLookAtData { frame = 10, lookAtType = LiveCameraLookAtType.Character,
                lookAtCharaPos = (LiveCharaPositionFlag)2, interpolateType = LiveCameraInterpolateType.Linear };
            sheet.cameraLookAtKeys.Add(current); sheet.cameraLookAtKeys.Add(next);
            var locators = new ILiveTimelineCharactorLocator[] { a.Locator, b.Locator };
            a.Locator.liveCharaVisible = false; a.Owner.transform.localScale = Vector3.one * 5;
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 1, TimelinePlayerMode.Default, locators), Is.EqualTo(158));
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 9, TimelinePlayerMode.Default, locators), Is.EqualTo(140));
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 10, TimelinePlayerMode.Default, locators), Is.EqualTo(180));
            current.lookAtCharaPos = (LiveCharaPositionFlag)3;
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 5, TimelinePlayerMode.Default, locators), Is.EqualTo(160));
            current.lookAtType = LiveCameraLookAtType.Direct;
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 5, TimelinePlayerMode.Default, locators), Is.EqualTo(158));
        }

        [Test]
        public void CameraBaselinePreservesNoFlagsMissingSlotsAndListAdmissionDefaults()
        {
            var a = Actor(0, 173); var sheet = Sheet();
            var key = new LiveTimelineKeyCameraLookAtData { frame = 0, lookAtType = LiveCameraLookAtType.Character };
            sheet.cameraLookAtKeys.Add(key);
            var slots = new ILiveTimelineCharactorLocator[LiveCharaSlots.Count]; slots[19] = a.Locator;
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 0, TimelinePlayerMode.Default, slots), Is.EqualTo(1));
            key.lookAtCharaPos = (LiveCharaPositionFlag)(-1);
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 0, TimelinePlayerMode.Default, slots), Is.EqualTo(1));
            key.lookAtCharaPos = (LiveCharaPositionFlag)(1 << 18);
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 0, TimelinePlayerMode.Default, slots), Is.Zero);
            key.lookAtCharaPos = LiveCharaPositionFlag.All;
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 0, TimelinePlayerMode.Default, slots), Is.EqualTo(173));
            sheet.cameraLookAtKeys.attribute = LiveTimelineKeyDataListAttr.Disable;
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 0, TimelinePlayerMode.Default, slots), Is.EqualTo(158));
            sheet.cameraLookAtKeys.attribute = 0; sheet.cameraLookAtKeys.playMode = TimelineKeyPlayMode.DefaultOver;
            Assert.That(LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 0, TimelinePlayerMode.Light, slots), Is.EqualTo(158));
            sheet.cameraLookAtKeys = null;
            Assert.Throws<InvalidOperationException>(() => LiveNativeFormationSession.EvaluateCameraTargetHeight(sheet, 0, TimelinePlayerMode.Default, slots));
        }

        [Test]
        public void HeightOffsetsUseActualCameraBaselineFixedAsymmetricDenominatorsAndNoClamp()
        {
            var a = Actor(0, 140); var b = Actor(1, 180);
            var shortKey = Key(); shortKey.isEnabledOffset = true; shortKey.offsetMinPosition = new Vector3(2, 4, 6);
            var tallKey = Key(); tallKey.isEnabledOffset = true; tallKey.offsetMaxPosition = new Vector3(3, 6, 9);
            var sheet = Sheet(shortKey, tallKey);
            var camera = new LiveTimelineKeyCameraLookAtData { frame = 0, lookAtType = LiveCameraLookAtType.Character, lookAtCharaPos = (LiveCharaPositionFlag)1 };
            sheet.cameraLookAtKeys.Add(camera);
            var session = Session(new[] { a, b });
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 1); session.ApplyPose(1);
            Assert.That(session.CameraTargetCharaHeight, Is.EqualTo(140));
            Vector(b.Locator.liveCharaFormationHeightRateOffset, tallKey.offsetMaxPosition * (40f / 32));
            Vector(b.Locator.liveRootTransform.position, b.Locator.liveCharaFormationHeightRateOffset);
            camera.lookAtCharaPos = (LiveCharaPositionFlag)2;
            tallKey.isEnabledOffsetCameraTargetChara = false;
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 2); session.ApplyPose(2);
            Vector(a.Locator.liveCharaFormationHeightRateOffset, shortKey.offsetMinPosition * (-40f / -28));
            Vector(b.Locator.liveCharaFormationHeightRateOffset, tallKey.offsetMaxPosition * (22f / 32));
            shortKey.isEnabledOffset = false;
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 3); session.ApplyPose(3);
            Vector(a.Locator.liveCharaFormationHeightRateOffset, Vector3.zero);
            Vector(LiveNativeFormationSession.CalculateHeightOffset(LiveFormationEvaluator.Evaluate(tallKey, null, 0), 0, 0), Vector3.zero);
        }

        [Test]
        public void ParentUsesFirstNativeHashMatchAndCachesNullWithoutChangingActualHierarchy()
        {
            var a = Actor(0); a.Locator.liveCharaInitialPosition = new Vector3(4, 1, 2);
            a.Owner.transform.rotation = Quaternion.Euler(0, 30, 0);
            var parent = Node("moving parent", position: new Vector3(9, 3, 5));
            parent.rotation = Quaternion.Euler(10, 50, 5); parent.localScale = new Vector3(2, 3, 4);
            var second = Node("second match", position: new Vector3(-20, 0, 0));
            const string name = "native_舞台_parent";
            var key = Key(dress: 1); key.attribute = (LiveTimelineKeyAttribute)131072;
            key.ParentObjectName = name; key.Position = new Vector3(2, 3, 4); key.RotationY = 25;
            var sheet = Sheet(key); int calls = 0; IReadOnlyList<Transform> results = new[] { parent, second };
            var session = Session(new[] { a }, parents: hash => { calls++; Assert.That(hash, Is.EqualTo(LiveBgColor2Evaluator.NameHash(name))); return results; });
            var actualParent = a.Models[1].Container.transform.parent;
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 1); session.ApplyPose(1);
            Vector(a.Locator.liveRootTransform.position, parent.localToWorldMatrix.MultiplyPoint3x4(a.Locator.liveCharaInitialPosition + key.Position));
            Rotation(a.Locator.liveRootTransform.rotation, parent.localToWorldMatrix.rotation * Quaternion.AngleAxis(25, Vector3.up));
            Assert.That(a.Locator.liveRootTransform.parent, Is.SameAs(actualParent));
            Assert.That(session.TryGetParentBinding(key, out var chosen, out int count), Is.True);
            Assert.That(chosen, Is.SameAs(parent)); Assert.That(count, Is.EqualTo(2));
            results = new[] { second };
            session.Prepare(sheet, 1, TimelinePlayerMode.Default, 2); session.ApplyPose(2);
            Assert.That(calls, Is.EqualTo(1)); Assert.That(a.Locator.liveParentTransform, Is.SameAs(parent));
            var missing = Key(); missing.attribute = (LiveTimelineKeyAttribute)131072; missing.ParentObjectName = name;
            sheet.formationOffsetSet.centerKeys = List(missing); results = Array.Empty<Transform>();
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 3); session.ApplyPose(3);
            Assert.That(session.TryGetParentBinding(missing, out chosen, out count), Is.True);
            Assert.That(chosen, Is.Null); Assert.That(count, Is.Zero);
            results = new[] { second };
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 4); session.ApplyPose(4);
            Assert.That(calls, Is.EqualTo(2)); Assert.That(a.Locator.liveParentTransform, Is.Null);
        }

        [TestCase(false, false)] [TestCase(false, true)] [TestCase(true, false)] [TestCase(true, true)]
        public void WorldOrbitPreservesNativeParentAndNoParentRotationBranches(bool hasParent, bool lookAt)
        {
            var a = Actor(0); a.Owner.transform.rotation = Quaternion.Euler(0, 23, 0);
            var parent = Node("default parent", position: new Vector3(7, 2, 5)); parent.rotation = Quaternion.Euler(0, 35, 0);
            a.Locator.liveParentDefaultTransform = hasParent ? parent : null;
            a.Locator.liveCharaInitialPosition = new Vector3(3, 1, 4);
            var key = Key(dress: 1); key.Position = new Vector3(2, 4, 6); key.RotationY = 15; key.LocalRotationY = 31;
            key.IsWorldSpace = true; key.WorldSpaceOrigin = new Vector3(1, 3, 2); key.WorldRotationY = 70; key.IsLookAtWorldOrigin = lookAt;
            var inactive = a.Models[0].Container.transform.position;
            var session = Session(new[] { a }); var sheet = Sheet(key);
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 1); session.ApplyPose(1);
            Vector3 point = a.Locator.liveCharaInitialPosition + key.Position;
            Quaternion rotation = Quaternion.AngleAxis(15, Vector3.up);
            if (hasParent) { point = parent.localToWorldMatrix.MultiplyPoint3x4(point); rotation = parent.localToWorldMatrix.rotation * rotation; }
            point = Quaternion.Euler(0, 70, 0) * (point - key.WorldSpaceOrigin) + key.WorldSpaceOrigin;
            if (lookAt) rotation = Quaternion.LookRotation(key.WorldSpaceOrigin - point);
            Vector(a.Locator.liveRootTransform.position, point);
            Rotation(hasParent ? a.Locator.liveRootTransform.rotation : a.Locator.liveRootTransform.localRotation, rotation);
            foreach (var pose in a.Locator.ReservedModels) Rotation(pose.Position.localRotation, Quaternion.AngleAxis(31, Vector3.up));
            Vector(a.Models[0].Container.transform.position, inactive);
            Assert.That(a.Locator.liveRootTransform.parent, Is.SameAs(a.Owner.transform));
        }

        [Test]
        public void WarmupUsesAuthoredFrameSentinelAndReservationsNotImmediateSimulation()
        {
            var a = Actor(0); var calls = new List<(int dress, float character, float prop)>();
            a.Owner.WarmUpRequested += (model, character, prop) => calls.Add((model.Plan.DressIndex, character, prop));
            var warm = Key(); warm.warmUpCySpring = true; warm.CySpringWarmUpTime = 1.25f; warm.PropCySpringWarmUpTime = 2.75f;
            var sheet = Sheet(warm); var session = Session(new[] { a });
            void Apply(long sequence, int frame) { session.Prepare(sheet, frame, TimelinePlayerMode.Default, sequence); session.ApplyPose(sequence); }
            Apply(1, 0); Assert.That(calls, Is.Empty, "Native initial previousWarmUpFrame=0 sentinel.");
            warm.frame = 5; Apply(2, 5); Apply(3, 6);
            Assert.That(calls.Count, Is.EqualTo(2));
            Assert.That(calls.Select(value => value.dress), Is.EqualTo(new[] { 0, 1 }));
            Assert.That(calls.All(value => value.character == 1.25f && value.prop == 2.75f), Is.True);
            var hiddenReset = Key(6, visible: false);
            sheet.formationOffsetSet.centerKeys = List(hiddenReset); Apply(4, 6);
            sheet.formationOffsetSet.centerKeys = List(warm); Apply(5, 5);
            Assert.That(calls.Count, Is.EqualTo(2), "Hidden early return cannot reset the warm-up sentinel.");
            sheet.formationOffsetSet.centerKeys = List(Key(7)); Apply(6, 7);
            sheet.formationOffsetSet.centerKeys = List(warm); Apply(7, 5);
            Assert.That(calls.Count, Is.EqualTo(4));
        }

        [Test]
        public void SnapshotIdempotenceAndBackwardSeekUsePresentationIdentityNotSongFrame()
        {
            var a = Actor(0); int scales = 0; var session = Session(new[] { a }, _ => scales++);
            var key = Key(dress: 1); key.Position = new Vector3(4, 5, 6); var sheet = Sheet(key);
            session.Prepare(sheet, 10, TimelinePlayerMode.Default, 3);
            session.Prepare(sheet, 10, TimelinePlayerMode.Default, 3);
            key.DressIndex = 0; key.Position = new Vector3(90, 80, 70);
            session.ApplyPose(3); Assert.That(session.ApplyPose(3), Is.False);
            Assert.That(a.Owner.ActiveModelIndex, Is.EqualTo(1)); Vector(a.Locator.liveRootTransform.position, new Vector3(4, 5, 6));
            Assert.That(scales, Is.EqualTo(1));
            Assert.Throws<InvalidOperationException>(() => session.Prepare(sheet, 9, TimelinePlayerMode.Default, 3));
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 4); session.ApplyPose(4);
            Assert.That(a.Owner.ActiveModelIndex, Is.Zero); Vector(a.Locator.liveRootTransform.position, key.Position);
            Assert.That(scales, Is.EqualTo(2));
            Assert.Throws<ArgumentOutOfRangeException>(() => session.Prepare(sheet, 0, TimelinePlayerMode.Default, 2));
        }

        [Test]
        public void ModelRoundTripAndLifetimeDriftFailBeforeFinalPoseAndDisposeDoesNotOwnActors()
        {
            var a = Actor(0); var sheet = Sheet(Key()); var session = Session(new[] { a });
            Assert.Throws<InvalidOperationException>(() => session.ApplyPose(0));
            session.Prepare(sheet, 0, TimelinePlayerMode.Default, 1);
            Assert.Throws<InvalidOperationException>(() => session.Prepare(sheet, 1, TimelinePlayerMode.Default, 2));
            a.Owner.SetActiveModel(1); a.Owner.SetActiveModel(0);
            Assert.Throws<InvalidOperationException>(() => session.ApplyPose(1));
            session.Dispose(); Assert.That(a.Owner.CurrentModel, Is.SameAs(a.Models[0]));
            Assert.That(a.Locator.CurrentPose.IsAlive, Is.True); Assert.That(a.Models.All(value => value.Materials.IsAlive), Is.True);
            a.Owner.SetActiveModel(1);
            Assert.Throws<ObjectDisposedException>(() => session.Prepare(sheet, 0, TimelinePlayerMode.Default, 2));
            var other = Session(new[] { a }); other.Prepare(sheet, 0, TimelinePlayerMode.Default, 1);
            a.Models[1].Dispose();
            Assert.Throws<InvalidOperationException>(() => other.ApplyPose(1));
        }
    }
}
