using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using IK;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeMotionIkTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<IDisposable> owners = new List<IDisposable>();
        T Keep<T>(T value) where T : Object { objects.Add(value); return value; }
        T Own<T>(T value) where T : IDisposable { owners.Add(value); return value; }
        Transform Node(string name, Transform parent, Vector3 position = default)
        {
            var node = new GameObject(name).transform;
            node.SetParent(parent, false); node.localPosition = position; return node;
        }
        Transform Rig(Transform parent)
        {
            var position = Node("Position", parent);
            string[] names = { "Wrist_L", "Wrist_R", "Ankle_L", "Ankle_R" };
            for (int i = 0; i < names.Length; i++)
            {
                var root = Node(names[i] + "_Root", position, new Vector3(0, 0, i * 3));
                var middle = Node(names[i] + "_Middle", root, Vector3.right);
                var end = Node(names[i], middle, Vector3.right);
                Node(names[i] + "_Pole", position, root.localPosition + Vector3.up);
                Node(names[i] + "_Target", position, root.localPosition + 2f * Vector3.right);
                if (i < 2) Node(i == 0 ? "Hand_Attach_L" : "Hand_Attach_R", end);
            }
            Node("Mic_Node_L", position, new Vector3(3, 4, 5));
            Node("Mic_Node_R", position, new Vector3(-3, 4, 5));
            return position;
        }
        LiveNativeMotionIkModel Model(float scale = 1f, LiveNativeMotionIkCollision collision = null)
        {
            var root = Keep(new GameObject("standalone IK rig"));
            return Own(new LiveNativeMotionIkModel(Rig(root.transform), scale, 1f, collision));
        }
        IKCollisionData Asset(bool height, params IKCollisionData.Parameter[] rows)
        {
            var asset = Keep(ScriptableObject.CreateInstance<IKCollisionData>());
            asset.IsHeightScale = height; asset.ParameterArray = rows; return asset;
        }
        static IKCollisionData.Parameter Sphere(string bone, Vector3 offset, float radius,
            IKCollisionData.Parameter.Scene scene = IKCollisionData.Parameter.Scene.Live)
            => new IKCollisionData.Parameter { LinkBoneName = bone, Offset = offset, Param1 = radius,
                SceneType = scene, Type = IKCollisionData.Parameter.CollisionType.Sphere };
        static void BindAsset(GameObject root, Object value)
        {
            var holder = root.AddComponent<AssetHolder>();
            holder._assetTable = new AssetTable { list = new List<StringObjectPair> {
                new StringObjectPair { Key = "ikcol", Value = value } } };
        }
        LiveActiveOutfitOwner Actor(int slot, float bodyScale = 1f, bool two = false,
            IKCollisionData headCollision = null, IKCollisionData bodyCollision = null)
        {
            var root = Keep(new GameObject("cast_" + slot));
            var selection = new LiveActorSelection(slot, 1001, 0, new[] { 7, two ? 7 : -1 },
                new[] { 2, two ? 3 : -1 }, new[] { -1, -1 }, 0);
            var plan = LiveNativeModelResolver.Resolve(selection, new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets()));
            var parts = new List<LiveLoadedModelParts>();
            foreach (var modelPlan in plan.Models)
            {
                var container = Node("outfit_" + modelPlan.DressIndex, root.transform).gameObject.AddComponent<UmaContainerCharacter>();
                container.ExternalAnimationClock = true;
                container.Position = Rig(container.transform);
                var body = Node("Body", container.transform).gameObject;
                var head = Node("Head", container.transform).gameObject;
                if (headCollision != null) BindAsset(head, headCollision);
                if (bodyCollision != null) BindAsset(body, bodyCollision);
                container.Body = body; container.Head = head;
                var loaded = new LiveLoadedModelParts(modelPlan, container, new List<LiveLoadedModelResource> {
                    new LiveLoadedModelResource(null, LiveModelResourceRole.Head, head),
                    new LiveLoadedModelResource(null, LiveModelResourceRole.Body, body) }, new Dictionary<string, Texture>(), () => { });
                // Loader normally records this before merging. The fixture uses the real
                // plan's authored height and supplies the desired test-only body scale.
                typeof(LiveLoadedModelParts).GetProperty(nameof(LiveLoadedModelParts.AuthoredModelHeight))
                    .SetValue(loaded, modelPlan.Actor.HeightWithoutHeel * .01f / bodyScale);
                parts.Add(loaded);
            }
            var owner = root.AddComponent<LiveActiveOutfitOwner>();
            owner.Initialize(plan, parts, _ => { }, _ => { }); return Own(owner);
        }
        LiveNativeMotionIkSession Session(params LiveActiveOutfitOwner[] actors) => Own(new LiveNativeMotionIkSession(actors));
        static LiveNativeMotionIkModel Binding(LiveNativeMotionIkSession session, LiveLoadedModelParts parts)
            => ((Dictionary<LiveLoadedModelParts, LiveNativeMotionIkModel>)typeof(LiveNativeMotionIkSession)
                .GetField("models", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(session))[parts];
        LiveTimelineWorkSheet Sheet(params LiveTimelineKeyFormationOffsetData[] keys)
        {
            var sheet = Keep(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>());
            sheet.formationOffsetSet = new LiveTimelineFormationOffsetData();
            string[] slots = { "centerKeys", "left1Keys", "right1Keys", "left2Keys", "right2Keys" };
            for (int i = 0; i < keys.Length; i++)
            {
                var list = new LiveTimelineKeyFormationOffsetDataList(); list.Add(keys[i]);
                typeof(LiveTimelineFormationOffsetData).GetField(slots[i]).SetValue(sheet.formationOffsetSet, list);
            }
            return sheet;
        }
        static LiveTimelineKeyFormationOffsetData Key(LiveTimelineKeyFormationOffsetData.IKSystemType type, int frame = 0)
            => new LiveTimelineKeyFormationOffsetData { frame = frame, IKSystem = type, visible = true };
        [TearDown]
        public void Cleanup()
        {
            for (int i = owners.Count - 1; i >= 0; i--) owners[i].Dispose();
            owners.Clear();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            objects.Clear();
        }

        [Test]
        public void CollisionCarrierUsesOriginalPluginsAssemblyNotAnUmamusumeDuplicate()
        {
            Assert.That(typeof(IKCollisionData).Assembly.GetName().Name, Is.EqualTo("Plugins"));
            Assert.That(File.Exists(Path.Combine(Application.dataPath,
                "Scripts/umamusume/Gallop/Live/Cutt/IKCollisionData.cs")), Is.False);
        }
        [Test]
        public void CollisionResourcesResolveHeadThenBodyAndBorrowOriginalAssets()
        {
            var head = Asset(true, Sphere("Position", Vector3.zero, 1));
            var body = Asset(true, Sphere("Position", new Vector3(1.5f, 0, 0), 1));
            var actor = Actor(0, headCollision: head, bodyCollision: body);
            var model = Binding(Session(actor), actor.CurrentModel);
            var collision = Own(LiveNativeMotionIkCollision.Create(actor.CurrentModel, model.Find));
            collision.UpdatePosture();
            Assert.That(collision.Count, Is.EqualTo(2));
            //0x541AFE0 orders resources; reversing these overlapping spheres yields x=1.
            Assert.That(collision.Project(new Vector3(.8f, 0, 0)).x, Is.EqualTo(.5f).Within(1e-6));
            Assert.That(head.ParameterArray[0].Param1, Is.EqualTo(1));
            collision.Dispose();
            Assert.That(head != null && body != null, Is.True, "Borrowed native assets are not destroyed by IK teardown.");
        }
        [TestCase(true, 2f)]
        [TestCase(false, 4f)]
        public void CollisionScalingUsesOwnerOrOwnerOverBodyAndRotationWithoutLossyScale(bool height, float expectedScale)
        {
            var root = Keep(new GameObject("collision bone"));
            root.transform.position = new Vector3(4, 3, 2);
            root.transform.rotation = Quaternion.Euler(0, 0, 90);
            root.transform.localScale = new Vector3(7, 8, 9);
            var asset = Asset(height, Sphere("bone", Vector3.right, .5f));
            var collision = Own(new LiveNativeMotionIkCollision(new[] { asset }, _ => root.transform, 2f, .5f));
            collision.UpdatePosture();
            Vector3 center = root.transform.position + root.transform.rotation * (Vector3.right * expectedScale);
            var actual = collision.Project(center + Vector3.forward * .1f);
            Assert.That(Vector3.Distance(actual, center + Vector3.forward * (.5f * expectedScale)), Is.LessThan(1e-5));
        }
        [Test]
        public void CollisionSceneMaskSkipsEventBonesAndExactCenterHasNoInventedDirection()
        {
            var root = Keep(new GameObject("bone"));
            var asset = Asset(true, Sphere("not_loaded", Vector3.zero, 9, IKCollisionData.Parameter.Scene.Event),
                Sphere("bone", Vector3.zero, 2, IKCollisionData.Parameter.Scene.All));
            var collision = Own(new LiveNativeMotionIkCollision(new[] { asset }, name => name == "bone" ? root.transform : null, 1, 1));
            collision.UpdatePosture();
            Assert.That(collision.Count, Is.EqualTo(1));
            Assert.That(collision.Project(Vector3.zero), Is.EqualTo(Vector3.zero));
            Assert.That(collision.Project(Vector3.right * 2), Is.EqualTo(Vector3.right * 2));
            collision.Dispose(); Assert.Throws<ObjectDisposedException>(() => collision.Project(Vector3.zero));
        }
        [Test]
        public void AdmittedCollisionMissingBoneFailsRatherThanSilentlyRemovingAuthoredCollision()
        {
            var asset = Asset(true, Sphere("missing_live_bone", Vector3.zero, 1));
            Assert.Throws<InvalidOperationException>(() => new LiveNativeMotionIkCollision(new[] { asset }, _ => null, 1, 1));
        }
        [Test]
        public void CreateDistinguishesAbsentCollisionResourcesFromAuthoredNoLiveRows()
        {
            var absent = Actor(0);
            var binding = Binding(Session(absent), absent.CurrentModel);
            var emptyController = Own(LiveNativeMotionIkCollision.Create(absent.CurrentModel, binding.Find));
            Assert.That(emptyController, Is.Not.Null); Assert.That(emptyController.Count, Is.Zero);
            var eventOnly = Asset(true, Sphere("Position", Vector3.zero, 1, IKCollisionData.Parameter.Scene.Event));
            var authored = Actor(1, headCollision: eventOnly);
            var other = Binding(Session(authored), authored.CurrentModel);
            Assert.That(LiveNativeMotionIkCollision.Create(authored.CurrentModel, other.Find), Is.Null);
        }
        [Test]
        public void MicInterpolatesNextKeyInIntegerFramesAndAddsBodyScaleOffsetAfterSample()
        {
            var actor = Actor(0, 1.25f, true); var session = Session(actor);
            var key = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand);
            key.IKSystemParam1 = 1; key.IsEnabledIKMicStandLOffset = true;
            key.IKMicStandLOffsetHigh = new Vector3(4, 8, 12);
            var next = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand, 10);
            next.IKSystemParam1 = 1; next.IsEnabledIKMicStandLOffset = true;
            next.IKMicStandLOffsetHigh = new Vector3(8, 12, 16); next.interpolateType = LiveCameraInterpolateType.Linear;
            var sheet = Sheet(key); sheet.formationOffsetSet.centerKeys.Add(next);
            var current = Binding(session, actor.CurrentModel);
            var reserved = Binding(session, actor.Models[1]);
            var sampled = new Vector3(10, 20, 30);
            var inactivePose = reserved.Find("Mic_Node_L").localPosition;
            session.Prepare(sheet, 5, TimelinePlayerMode.Default);
            Assert.That(current.Find("Mic_Node_L").localPosition, Is.EqualTo(new Vector3(3, 4, 5)), "Prepare must not overwrite body sampling.");
            current.Find("Mic_Node_L").localPosition = sampled; // stands for the body sample
            session.Solve();
            var expected = sampled + new Vector3(6, 10, 14) * (current.BodyScale - 1f);
            Assert.That(Vector3.Distance(current.Find("Mic_Node_L").localPosition, expected), Is.LessThan(1e-5));
            Assert.That(reserved.Type, Is.EqualTo(LiveNativeMotionIkModel.Kind.None));
            Assert.That(reserved.Find("Mic_Node_L").localPosition, Is.EqualTo(inactivePose));
            session.Solve(); Assert.That(current.Find("Mic_Node_L").localPosition, Is.EqualTo(expected), "No duplicate late solve.");
            sheet.formationOffsetSet.centerKeys.attribute = LiveTimelineKeyDataListAttr.Disable;
            session.Prepare(sheet, 6, TimelinePlayerMode.Default); session.Solve();
            Assert.That(current.Find("Mic_Node_L").localPosition, Is.EqualTo(sampled), "Reset precedes list admission.");
        }
        [Test]
        public void MicUsesCurrentHandFlagsAndOnlyBlendsEnabledMicNextHand()
        {
            var actor = Actor(0, .75f); var session = Session(actor); var model = Binding(session, actor.CurrentModel);
            var key = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand);
            key.IKSystemParam1 = key.IKSystemParam2 = 1;
            key.IsEnabledIKMicStandLOffset = true; key.IsEnabledIKMicStandROffset = false;
            key.IKMicStandLOffsetLow = Vector3.up * 4; key.IKMicStandROffsetLow = Vector3.right * 4;
            var next = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand, 10);
            next.interpolateType = LiveCameraInterpolateType.Linear;
            next.IKSystemParam1 = 0; next.IsEnabledIKMicStandLOffset = true; next.IKMicStandLOffsetLow = Vector3.up * 100;
            next.IKSystemParam2 = 1; next.IsEnabledIKMicStandROffset = true; next.IKMicStandROffsetLow = Vector3.right * 100;
            var sheet = Sheet(key); sheet.formationOffsetSet.centerKeys.Add(next);
            session.Prepare(sheet, 5, TimelinePlayerMode.Default); session.Solve();
            Assert.That(model.Find("Mic_Node_L").localPosition.y, Is.EqualTo(4 + (1 - model.BodyScale) * 4).Within(1e-5));
            Assert.That(model.Find("Mic_Node_R").localPosition, Is.EqualTo(new Vector3(-3, 4, 5)));
            key.visible = false;
            session.Prepare(sheet, 5, TimelinePlayerMode.Default); session.Solve();
            Assert.That(model.Find("Mic_Node_L").localPosition, Is.EqualTo(new Vector3(3, 4, 5)));
        }
        [Test]
        public void MicRestoreDoesNotOverwriteANewerExternalPoseAndDisposesIdempotently()
        {
            var model = Model(1.5f); var node = model.Find("Mic_Node_L");
            model.SetMicOffset(0, true, Vector3.right * 2, Vector3.zero);
            model.ApplyMicOffsets(); model.ApplyMicOffsets();
            Assert.That(node.localPosition, Is.EqualTo(new Vector3(4, 4, 5)));
            var external = new Vector3(7, 8, 9); node.localPosition = external;
            model.BeginFrame(); Assert.That(node.localPosition, Is.EqualTo(external));
            model.ApplyMicOffsets(); model.Dispose(); model.Dispose();
            Assert.That(node.localPosition, Is.EqualTo(external));
        }
        [Test]
        public void MicInterpolationPreservesLargeIntegerFrameDifferencesAndNextCurveOvershoot()
        {
            var current = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand, 16777216);
            var next = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand, 16777220);
            next.interpolateType = LiveCameraInterpolateType.Linear;
            Assert.That(LiveNativeMotionIkMath.Interpolation(current, next, 16777217), Is.EqualTo(.25f));
            next.interpolateType = LiveCameraInterpolateType.Curve;
            next.curve = AnimationCurve.Linear(0, 0, 1, 2);
            Assert.That(LiveNativeMotionIkMath.Interpolation(current, next, 16777219), Is.EqualTo(1.5f).Within(1e-6));
        }
        [Test]
        public void CenterBindsBothHandsOfSameCurrentPeerWithoutReservedOutfitOverwritingTargets()
        {
            var actor = Actor(0, 1, true); var peer = Actor(1, 1, true);
            actor.SetActiveModel(1); var session = Session(actor, peer);
            var key = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHands3p_Center);
            key.IKSystemParam1 = key.IKSystemParam2 = 1; key.IKSystemParam3 = 1; key.IKSystemParam4 = 2;
            var sheet = Sheet(key, Key(LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHands3p_Outside));
            session.Prepare(sheet, 0, TimelinePlayerMode.Default); session.Solve();
            var center = Binding(session, actor.CurrentModel); var outside = Binding(session, peer.CurrentModel);
            Assert.That(outside.Center, Is.SameAs(center));
            Assert.That(Vector3.Distance(center.Target(0).position, outside.Find("Hand_Attach_L").position), Is.LessThan(1e-5));
            Assert.That(Vector3.Distance(center.Target(1).position, outside.Find("Hand_Attach_R").position), Is.LessThan(1e-5));
            Assert.That(Binding(session, actor.Models[0]).Type, Is.EqualTo(LiveNativeMotionIkModel.Kind.None));
            Assert.That(Binding(session, peer.Models[1]).Type, Is.EqualTo(LiveNativeMotionIkModel.Kind.None));
        }
        [Test]
        public void MixSortsPriorityBuildsForwardParentGraphAndSolvesAllFirstPassesBeforeHands()
        {
            var first = Actor(0, .8f, true); var root = Actor(1, 1.2f); var last = Actor(2, 1f);
            var session = Session(first, root, last);
            var a = Binding(session, first.CurrentModel); var b = Binding(session, root.CurrentModel); var c = Binding(session, last.CurrentModel);
            a.Position.localPosition = new Vector3(5, 0, 0); b.Position.localPosition = new Vector3(2, 0, 0); c.Position.localPosition = new Vector3(8, 0, 0);
            var ka = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHandsMix);
            ka.PositionPriority = 20; ka.IKSystemParam1 = 1; ka.IKSystemParam3 = 2; ka.IKSystemParam2 = 2; ka.IKSystemParam4 = 1;
            var kb = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHandsMix);
            kb.PositionPriority = 10; kb.IKSystemParam1 = 1; kb.IKSystemParam2 = 0; kb.IKSystemParam4 = 1;
            var kc = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHandsMix);
            kc.PositionPriority = 30; kc.IKSystemParam1 = 0; kc.IKSystemParam3 = 2; kc.IKSystemParam2 = 2;
            session.Prepare(Sheet(ka, kb, kc), 0, TimelinePlayerMode.Default);
            Assert.That(b.Center, Is.Null); Assert.That(a.Center, Is.SameAs(b)); Assert.That(c.Center, Is.SameAs(a));
            Assert.That(a.ControlsLeft, Is.False); Assert.That(a.ControlsRight && b.ControlsRight, Is.True); Assert.That(c.ControlsLeft, Is.False);
            session.Solve();
            Assert.That(c.Position.localPosition.x, Is.EqualTo(7.7f).Within(2e-5));
            Assert.That(Vector3.Distance(a.Target(1).position, c.Find("Hand_Attach_L").position), Is.LessThan(1e-5));
            Assert.That(Binding(session, first.Models[1]).Type, Is.EqualTo(LiveNativeMotionIkModel.Kind.None));
        }
        [Test]
        public void SelfOnlyMixDoesNotInventANeighbourOrInstallInertMixType()
        {
            var actor = Actor(0); var session = Session(actor);
            var key = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.HoldHandsMix);
            key.IKSystemParam1 = key.IKSystemParam2 = 0; key.IKSystemParam3 = 1; key.IKSystemParam4 = 2;
            session.Prepare(Sheet(key), 0, TimelinePlayerMode.Default);
            Assert.That(Binding(session, actor.CurrentModel).Type, Is.EqualTo(LiveNativeMotionIkModel.Kind.None));
            Assert.That(session.AnimationRates(0), Is.EqualTo(new Vector3(1, 0, 0)));
        }
        [Test]
        public void OutfitChangeBetweenPrepareAndSolveFailsBeforeAnyPoseMutation()
        {
            var actor = Actor(0, 1.25f, true); var session = Session(actor);
            var key = Key(LiveTimelineKeyFormationOffsetData.IKSystemType.MicStand);
            key.IKSystemParam1 = 1; key.IsEnabledIKMicStandLOffset = true; key.IKMicStandLOffsetHigh = Vector3.up * 8;
            session.Prepare(Sheet(key), 0, TimelinePlayerMode.Default); actor.SetActiveModel(1);
            Assert.Throws<InvalidOperationException>(() => session.Solve());
            Assert.That(Binding(session, actor.Models[0]).Find("Mic_Node_L").localPosition, Is.EqualTo(new Vector3(3, 4, 5)));
            Assert.That(Binding(session, actor.Models[1]).Find("Mic_Node_L").localPosition, Is.EqualTo(new Vector3(3, 4, 5)));
        }
        [Test]
        public void NativeSameTypeDoesNotRebindOutsideCenterAndCenterUsesOnlyAnimatedWrists()
        {
            var model = Model(); var first = Model(); var other = Model();
            model.SetType(LiveNativeMotionIkModel.Kind.Outside, first);
            model.SetType(LiveNativeMotionIkModel.Kind.Outside, other);
            Assert.That(model.Center, Is.SameAs(first));
            model.SetType(LiveNativeMotionIkModel.Kind.Center);
            var wrist = model.Find("Wrist_L"); var ankle = model.Find("Ankle_L");
            var wristPose = wrist.position; var anklePose = ankle.position;
            model.Find("Wrist_L_Target").position = model.Position.TransformPoint(new Vector3(1, 1, 0));
            model.Find("Ankle_L_Target").localScale = Vector3.one * 2;
            model.Find("Ankle_L_Target").position += Vector3.up;
            model.SolveSecondPass(); Assert.That(wrist.position, Is.EqualTo(wristPose), "scale.x=1 gives zero alpha.");
            model.Find("Wrist_L_Target").localScale = Vector3.one * 2;
            model.SolveSecondPass();
            Assert.That(Vector3.Distance(wrist.position, model.Find("Wrist_L_Target").position), Is.LessThan(1e-4));
            Assert.That(ankle.position, Is.EqualTo(anklePose));
        }
        [Test]
        public void LimbProjectsAuthoredCollisionWhileCenterUpdaterDoesNotBorrowTheLimbCollision()
        {
            var root = Keep(new GameObject("collision IK rig")); var position = Rig(root.transform);
            var data = Asset(true, Sphere("Position", new Vector3(1.2f, 1, 0), .5f));
            var collision = new LiveNativeMotionIkCollision(new[] { data }, _ => position, 1, 1);
            var model = Own(new LiveNativeMotionIkModel(position, 1, 1, collision));
            var target = model.Find("Wrist_L_Target"); target.localPosition = new Vector3(1, 1, 0); target.localScale = Vector3.one * 2;
            model.SetType(LiveNativeMotionIkModel.Kind.Limb); model.SolveFirstPass();
            Assert.That(Vector3.Distance(model.Find("Wrist_L").position, new Vector3(.7f, 1, 0)), Is.LessThan(1e-4));
            model.SetType(LiveNativeMotionIkModel.Kind.Center); model.SolveSecondPass();
            Assert.That(Vector3.Distance(model.Find("Wrist_L").position, target.position), Is.LessThan(1e-4));
        }
        [Test]
        public void CollinearNativeTwoBoneInputDoesNotInventPerpendicularBend()
        {
            var model = Model(); var end = model.Find("Wrist_L"); var before = end.position;
            var solver = new LiveNativeMotionTwoBoneIk(end);
            solver.Solve(new Vector3(1.25f, 0, 0), new Vector3(2.5f, 0, 0), 1, Quaternion.identity, 0);
            Assert.That(end.position, Is.EqualTo(before)); //0x20015D4 passes zero cross, not target direction.
        }
        [Test]
        public void ZeroTargetAndZeroLengthJointRetainFiniteNativeGeometry()
        {
            var model = Model(); var end = model.Find("Wrist_L");
            var solver = new LiveNativeMotionTwoBoneIk(end);
            solver.Solve(Vector3.zero, Vector3.zero, 1, Quaternion.identity, 0);
            Assert.That(float.IsNaN(end.position.x) || float.IsNaN(end.position.y) || float.IsNaN(end.position.z), Is.False);
            end.parent.localPosition = Vector3.zero;
            solver.RecalculateDistances();
            solver.Solve(Vector3.right * .5f, Vector3.up, 1, Quaternion.identity, 0);
            Assert.That(Vector3.Distance(end.position, end.parent.position), Is.EqualTo(1).Within(1e-5));
        }
        [Test]
        public void EndRotationUsesNativeQuaternionLerpRatherThanSlerp()
        {
            var model = Model(); var end = model.Find("Wrist_L"); var solver = new LiveNativeMotionTwoBoneIk(end);
            var rotation = Quaternion.Euler(0, 150, 0);
            solver.Solve(end.position, Vector3.up, .25f, rotation);
            Assert.That(Quaternion.Angle(end.rotation, Quaternion.Lerp(Quaternion.identity, rotation, .25f)), Is.LessThan(.001f));
            Assert.That(Quaternion.Angle(end.rotation, Quaternion.Slerp(Quaternion.identity, rotation, .25f)), Is.GreaterThan(1f));
        }
    }
}
