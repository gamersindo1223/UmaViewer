using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeSystemTextTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<IDisposable> fixtureOwners = new List<IDisposable>();
        T Keep<T>(T value) where T : Object { objects.Add(value); return value; }
        T KeepOwner<T>(T value) where T : IDisposable { fixtureOwners.Add(value); return value; }
        AnimationClip Clip(string name, float length = 2f, float from = 0f, float to = 2f, string path = "tail")
        {
            var clip = Keep(new AnimationClip { name = name, legacy = true });
            clip.SetCurve(path, typeof(Transform), "localPosition.x", AnimationCurve.Linear(0, from, length, to));
            return clip;
        }
        [TearDown] public void Cleanup()
        {
            var failures = new List<Exception>();
            // Material leases/native helpers must release before their borrowed renderers,
            // source materials and textures, including a constructor/assertion failure.
            for (int i = fixtureOwners.Count - 1; i >= 0; i--)
                try { fixtureOwners[i].Dispose(); } catch (Exception failure) { failures.Add(failure); }
            fixtureOwners.Clear();
            for (int i = objects.Count - 1; i >= 0; i--)
                try { if (objects[i] != null) Object.DestroyImmediate(objects[i]); }
                catch (Exception failure) { failures.Add(failure); }
            objects.Clear();
            if (failures.Count != 0) throw new AggregateException("Native system-text fixture cleanup failed.", failures);
        }
        static LiveNativeMotionSet Set(int id, string face = "Base", string ear = "EarIdle", string tail = "")
            => new LiveNativeMotionSet { Id = id, FaceType = face, EarMotion = ear, TailMotion = tail, BodyMotion = "test", BodyMotionPlayType = 1 };
        static LiveNativeSystemTextFrame Frame(object token, LiveNativeMotionSet first, LiveNativeMotionSet selected,
            float motion, float selectedTime, bool second = false, bool enabled = true, float director = 40f, int head = 0, bool smooth = true)
            => new LiveNativeSystemTextFrame(token, new LiveNativeSystemText { CharacterId = 1234, VoiceId = 7, MotionSet = first.Id,
                MotionSecondSet = selected.Id, MotionSecondStart = 1000 }, first, selected, second, enabled, head, smooth, 1234,
                director, motion, selectedTime);
        static LiveNativeSystemTextResources Resources(Dictionary<string, Object> assets = null,
            Func<string, LiveNativeSystemTextFacePreset> faces = null)
        {
            assets = assets ?? new Dictionary<string, Object>();
            return new LiveNativeSystemTextResources(new LiveResourceIndex(assets.Keys), (where, type) => assets[where.CatalogKey], faces ?? (_ => null));
        }
        static LiveNativeSystemTextFacePreset Preset(string name, string rightEye, string leftEye = "Base")
            => new LiveNativeSystemTextFacePreset(name, "Base", "Base", leftEye, rightEye, "Base");

        [Test] public void ExactResourcePathsPreserveNativeSentinelsAndCharacterIdentity()
        {
            var set = Set(1, "None", "EarTest", "tail_test"); set.BodyMotion = "pose_mirror";
            Assert.That(LiveNativeSystemTextResources.FacePath(set, 1234), Is.EqualTo("3d/Motion/Event/Facial/Chara/chr1234_00/anm_eve_chr1234_00_pose_mirror_face_driven"));
            Assert.That(LiveNativeSystemTextResources.EarPath(set), Is.EqualTo("3d/Motion/Event/Facial/Type00/anm_eve_type00_EarTest_driven"));
            Assert.That(LiveNativeSystemTextResources.TailPath(set), Is.EqualTo("3d/Motion/Event/Body/Type00/Tail/anm_eve_type00_tail_test"));
            set.FaceType = "none"; set.EarMotion = "EarIdle"; set.TailMotion = "";
            Assert.That(LiveNativeSystemTextResources.FacePath(set, 99), Is.Null);
            Assert.That(LiveNativeSystemTextResources.EarPath(set), Is.Null);
            Assert.That(LiveNativeSystemTextResources.TailPath(set), Is.Null);
            set.EarMotion = "";
            Assert.That(LiveNativeSystemTextResources.EarPath(set), Does.EndWith("anm_eve_type00__driven"), "Native compares EarIdle, not IsNullOrEmpty.");
        }
        [Test] public void AuthoredFacePresetUsesGroupsPercentagesAndNativeBaseRules()
        {
            var preset = new LiveNativeSystemTextFacePreset("unmapped custom label", "Base", "Base", "CloseA__75", "HalfA__150|Base__20|not_an_enum", "Base");
            Assert.That(preset.Group(0).Select(p => p.Index), Is.EqualTo(new[] { 1, 0 }));
            Assert.That(preset.Group(0)[0].Weight, Is.EqualTo(1.5f));
            Assert.That(preset.Group(1)[0].Index, Is.EqualTo(2));
            Assert.That(preset.Group(1)[0].Weight, Is.EqualTo(.75f));
            Assert.That(LiveNativeSystemTextFacePreset.ParseParts("Base__99", 0)[0].Weight, Is.EqualTo(1f));
            Assert.Throws<FormatException>(() => LiveNativeSystemTextFacePreset.ParseParts("HalfA__broken", 0));
        }
        [Test] public void ResourceCacheBorrowsAuthoredObjectsAndRejectsWrongType()
        {
            var set = Set(1, "None", "EarIdle"); var driven = Keep(ScriptableObject.CreateInstance<DrivenKeyAnimation>());
            driven.clip = Clip("face"); driven.animationFaceType = new FaceTypeSet[5];
            string path = LiveNativeSystemTextResources.FacePath(set, 1234);
            using (var resources = Resources(new Dictionary<string, Object> { [path] = driven }))
            {
                var first = resources.Resolve(7, set, 1234, false);
                Assert.That(first, Is.SameAs(resources.Resolve(7, set, 1234, false)));
                Assert.That(first.Face, Is.SameAs(driven)); Assert.That(first.Face.clip.name, Is.EqualTo("face"));
            }
            Assert.That(driven != null, Is.True); Assert.That(driven.clip != null, Is.True);
            using (var wrong = Resources(new Dictionary<string, Object> { [path] = driven.clip }))
                Assert.Throws<InvalidOperationException>(() => wrong.Resolve(7, set, 1234, false));
        }
        sealed class RecordingTarget : ILiveNativeSystemTextTarget
        {
            public readonly List<string> Calls = new List<string>();
            public void Begin() => Calls.Add("begin");
            public void StartSubMotion(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame) => Calls.Add("sub" + frame.IsSecond);
            public void StartFace(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame) => Calls.Add("face" + frame.IsSecond);
            public void Sample(LiveNativeSystemTextFrame frame) => Calls.Add("sample" + frame.IsSecond);
            public void StopFacial() => Calls.Add("stop");
            public void Reset() => Calls.Add("reset");
            public void Dispose() => Calls.Add("dispose");
        }
        [Test] public void ActorOwnerSamplesEveryOutfitWithoutRepeatedStartsAndFalseNeverLoads()
        {
            var token = new object(); var first = Set(1); var one = new RecordingTarget(); var two = new RecordingTarget();
            using (var resources = Resources())
            using (var owner = new LiveNativeSystemTextOwner(resources, new[] { one, two }))
            {
                owner.Apply(Frame(token, first, first, 0, 0)); owner.Apply(Frame(token, first, first, .1f, .1f));
                CollectionAssert.AreEqual(new[] { "begin", "subFalse", "faceFalse", "sampleFalse", "sampleFalse" }, one.Calls);
                CollectionAssert.AreEqual(one.Calls, two.Calls);
                var unavailable = Set(2, "None", "missing", "missing");
                owner.Apply(Frame(token, first, unavailable, .2f, .2f, enabled: false));
                owner.Apply(Frame(token, first, unavailable, .3f, .3f, enabled: false));
                Assert.That(one.Calls.Count(s => s == "stop"), Is.EqualTo(1));
                Assert.That(owner.OwnsFace || owner.OwnsEar || owner.OwnsTail || owner.OwnsEyeTrace, Is.False);
                owner.Reset(); Assert.That(owner.HasAcceptedOverride, Is.False);
            }
        }
        [Test] public void DirectSecondarySeekRebuildsPrimarySourceBeforeSecondaryForAllModels()
        {
            var one = new RecordingTarget(); var two = new RecordingTarget(); var first = Set(1); var second = Set(2);
            using (var resources = Resources())
            using (var owner = new LiveNativeSystemTextOwner(resources, new[] { one, two }))
            {
                owner.Apply(Frame(new object(), first, second, 5, .1f, true));
                CollectionAssert.AreEqual(new[] { "begin", "subFalse", "faceFalse", "sampleFalse", "subTrue", "faceTrue", "sampleTrue" }, one.Calls);
                CollectionAssert.AreEqual(one.Calls, two.Calls);
            }
        }
        [Test] public void SecondaryClockUsesNativeDelayAndDoesNotReuseBodySegmentTime()
        {
            var first = Set(1); first.BodyMotionPlayType = 2;
            var second = Set(2); second.BodyMotionPlayType = 2;
            var a = new LiveNativeSystemMotionPlayer.BodySet(first, new[] { Clip("startA", 1), Clip("loopA", 4), Clip("endA", .8f) });
            var b = new LiveNativeSystemMotionPlayer.BodySet(second, new[] { Clip("startB", .5f), Clip("loopB", 3), Clip("endB", .4f) });
            var player = new LiveNativeSystemMotionPlayer(a, b, 2f);
            float activation = 2f + Mathf.Max(0, a.Clips[2].length - LiveNativeSystemMotionPlayer.NativeBlendTime);
            Assert.That(player.SecondaryActivationTime, Is.EqualTo(activation));
            var sample = player.Sample(activation + 2f);
            Assert.That(sample.IsSecond, Is.True); Assert.That(player.SelectedSetTime(activation + 2f), Is.EqualTo(2f).Within(.000001f));
            Assert.That(sample.Time, Is.EqualTo(1.5f).Within(.000001f), "Loop-local time must not enter the submotion callback.");
        }
        [Test] public void SameBodyStillChangesSecondarySubmotionAtAuthoredStartWithoutEndDelay()
        {
            var first = Set(1); first.BodyMotionPlayType = 2; var second = Set(2); second.BodyMotionPlayType = 2;
            var a = new LiveNativeSystemMotionPlayer.BodySet(first, new[] { Clip("same", 1), Clip("loop", 2), Clip("longEnd", 7) });
            var b = new LiveNativeSystemMotionPlayer.BodySet(second, new[] { Clip("same", 1), Clip("loop", 2), Clip("end", 7) });
            var player = new LiveNativeSystemMotionPlayer(a, b, 3f);
            Assert.That(player.SecondaryActivationTime, Is.EqualTo(3f));
            Assert.That(player.Sample(3.25f).IsSecond, Is.True); Assert.That(player.SelectedSetTime(3.25f), Is.EqualTo(.25f));
            Assert.That(player.Sample(3.25f).Time, Is.EqualTo(2.25f));
        }
        public static byte[] SettingsRecord(int ease = 6, float scale = 1f, bool smooth = false, int phase = 0, bool independent = false)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream, Encoding.UTF8))
            {
                writer.Write(new byte[28]); byte[] name = Encoding.UTF8.GetBytes("DOTweenSettings"); writer.Write(name.Length); writer.Write(name);
                while ((stream.Position & 3) != 0) writer.Write((byte)0);
                void Boolean(bool value) => writer.Write(value ? 1 : 0);
                Boolean(true); writer.Write(scale); Boolean(smooth); writer.Write(.15f); writer.Write(0); Boolean(false); writer.Write(0);
                Boolean(true); Boolean(false); writer.Write(3); writer.Write(phase); Boolean(independent); writer.Write(ease);
                writer.Write(1.7015800476074219f); writer.Write(0f); Boolean(true); writer.Write(0); return stream.ToArray();
            }
        }
        [Test] public void InstalledSettingsLayoutDrivesExactOutQuadAndClockSelection()
        {
            var settings = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(), "synthetic native fields");
            Assert.That(settings.EaseType, Is.EqualTo(6)); Assert.That(settings.TimeScale, Is.EqualTo(1f));
            Assert.That(settings.Evaluate(1f, 0f, .25f, .5f), Is.EqualTo(.25f));
            Assert.That(settings.AdvanceClock(4f, 0, .1f, .3f, .4f, 1f), Is.EqualTo(4.1f));
            Assert.That(settings.AdvanceClock(4f, 1, .1f, .3f, .4f, 1f), Is.EqualTo(4f));
            var smooth = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(scale: 2f, smooth: true, independent: true), "synthetic");
            Assert.That(smooth.AdvanceClock(4f, 0, .1f, .3f, .4f, 1f), Is.EqualTo(4.3f));
            var fixedClock = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(phase: 2, independent: true), "synthetic");
            Assert.That(fixedClock.AdvanceClock(4f, 2, .02f, .03f, .1f, .5f), Is.EqualTo(4.04f));
            Assert.That(fixedClock.AdvanceClock(4f, 2, .02f, .03f, .1f, 0f), Is.EqualTo(4f));
        }
        sealed class TestNode : ISpringRestPoseNode
        {
            public Transform Transform { get; set; }
            public Vector3 RestLocalPosition { get; set; }
            public Quaternion RestLocalRotation { get; set; } = Quaternion.identity;
            public Vector3 RestLocalScale { get; set; } = Vector3.one;
            public float Ratio = 1f;
        }
        [Test] public void ConcreteTailSamplesRestPoseUsesRealTweenAndRestoresOnlyItsWrites()
        {
            var root = Keep(new GameObject("tail sampler")); root.SetActive(false);
            var tail = Keep(new GameObject("tail")); tail.transform.SetParent(root.transform, false);
            var node = new TestNode { Transform = tail.transform };
            var set = Set(1); var token = new object(); var clip = Clip("tailClip");
            var settings = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(), "fixture");
            using (var resources = Resources())
            using (var target = new LiveNativeSystemTextTailTarget(root.transform, new[] { node }, new[] { "tail" }, 1,
                n => ((TestNode)n).Ratio, (n, r) => ((TestNode)n).Ratio = r, settings.Evaluate, f => f.DirectorTime, 1f, resources, () => true))
            {
                var start = Frame(token, set, set, 0f, 0f, director: 0f);
                target.Start(clip, 0, start); target.Sample(start);
                Assert.That(target.State, Is.EqualTo(LiveTailMotionPlayState.Playing));
                target.Sample(Frame(token, set, set, .25f, .25f, director: .25f));
                Assert.That(node.Ratio, Is.EqualTo(.25f).Within(.000001f));
                Assert.That(node.RestLocalPosition.x, Is.EqualTo(.125f).Within(.00001f));
                Assert.That(tail.transform.localPosition.x, Is.EqualTo(node.RestLocalPosition.x));
                var state = target.State; target.Sample(Frame(token, set, set, .25f, .25f, director: .25f));
                Assert.That(target.State, Is.EqualTo(state)); Assert.That(node.Ratio, Is.EqualTo(.25f).Within(.000001f));
                node.Ratio = .37f; target.Reset();
                Assert.That(node.Ratio, Is.EqualTo(.37f), "Do not erase another solver owner's later write.");
                Assert.That(node.RestLocalPosition, Is.EqualTo(Vector3.zero));
                Assert.That(clip != null, Is.True); Assert.That(clip.legacy, Is.True);
            }
        }
        [Test] public void ConcreteEyesRestoreStateAndApplyDefaultWithoutMutingAnimatedLocatorInput()
        {
            var root = Keep(new GameObject("eyes")); root.SetActive(false);
            var face = Keep(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>());
            Transform Node(string name) { var t = new GameObject(name).transform; t.SetParent(root.transform, false); return t; }
            face.EyeballCtrl_L_Locator = Node("L"); face.EyeballCtrl_R_Locator = Node("R"); face.EyeballCtrl_All_Locator = Node("All");
            face.EyeballCtrl_L_Locator.localPosition = new Vector3(.002f, .003f, 0);
            face.LeftEyeXrange = new FacialMorph { weight = .7f }; face.LeftEyeYrange = new FacialMorph();
            face.RightEyeXrange = new FacialMorph(); face.RightEyeYrange = new FacialMorph();
            int publications = 0; var set = Set(1); set.EyeDefault = 1;
            using (var eyes = new LiveNativeSystemTextEyes(face, () => publications++))
            {
                eyes.Binding.Begin(); eyes.Binding.Start(Frame(new object(), set, set, 0, 0));
                eyes.SetEvaluatedTrace(new object(), Vector4.one); eyes.Sample();
                Assert.That(eyes.IsDefault, Is.True); Assert.That(eyes.PublishedRange.x, Is.EqualTo(.2f).Within(.000001f));
                Assert.That(eyes.DelayRate, Is.EqualTo(.85f)); Assert.That(eyes.DurationEnabled, Is.False);
                set.EyeDefault = 0; eyes.Binding.Start(Frame(new object(), set, set, 0, 0, head: 1)); eyes.Sample();
                Assert.That(eyes.DurationEnabled, Is.True); Assert.That(eyes.Duration, Is.Zero);
                Assert.That(eyes.PublishedRange.x, Is.EqualTo(1.2f).Within(.000001f));
                eyes.Binding.Stop(); Assert.That(face.LeftEyeXrange.weight, Is.EqualTo(.7f));
                Assert.That(publications, Is.GreaterThanOrEqualTo(3));
            }
        }
        [Test] public void ConcreteFaceTargetUsesAuthoredPresetAndSecondaryBlendAndRestores()
        {
            var face = Keep(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>());
            var half = new FacialMorph { index = 1, weight = .3f, trsArray = new List<TrsArray>() };
            var close = new FacialMorph { index = 2, weight = .4f, trsArray = new List<TrsArray>() };
            face.EyeMorphs.Add(half); face.EyeMorphs.Add(close);
            var first = Set(1, "first"); var second = Set(2, "second"); var token = new object();
            using (var resources = Resources(faces: label => label == "first" ? Preset(label, "HalfA") : Preset(label, "CloseA")))
            {
                var settings = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(), "fixture");
                var tail = new LiveNativeSystemTextTailTarget(null, Array.Empty<ISpringRestPoseNode>(), Array.Empty<string>(), 0,
                    n => 0f, (n, v) => { throw new AssertionException("No fabricated nodes."); }, settings.Evaluate, f => f.DirectorTime, 1f, resources, () => true);
                int count = 0;
                using (var target = new LiveNativeSystemTextTarget(face, resources, null, tail, () => true, () => count++))
                using (var owner = new LiveNativeSystemTextOwner(resources, new[] { target }))
                {
                    owner.Apply(Frame(token, first, first, 0, 0)); Assert.That(half.weight, Is.EqualTo(1f));
                    owner.Apply(Frame(token, first, second, 1.1f, .1f, true, director: 41f));
                    Assert.That(half.weight, Is.EqualTo(.5f).Within(.000001f)); Assert.That(close.weight, Is.EqualTo(.5f).Within(.000001f));
                    owner.Reset(); Assert.That(half.weight, Is.EqualTo(.3f)); Assert.That(close.weight, Is.EqualTo(.4f));
                    Assert.That(count, Is.GreaterThan(1));
                }
            }
        }
        [Test] public void ConcreteEarConsumerWritesDistinctSegmentsToStableRestNodesAndRestores()
        {
            var root = Keep(new GameObject("ear fixture")); root.SetActive(false);
            var face = Keep(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>());
            face.Container = root.AddComponent<UmaContainerCharacter>(); face.Container.EnablePhysics = true;
            var locatorRoot = new GameObject("DrivenKeyLocator").transform; locatorRoot.SetParent(root.transform, false);
            var locator = new GameObject("earMotion").transform; locator.SetParent(locatorRoot, false);
            face.DrivenKeyLocator = locatorRoot;
            var bases = new List<TrsArray>(); var deltas = new List<TrsArray>(); var nodes = new List<TestNode>();
            for (int i = 0; i < 3; i++)
            {
                var bone = new GameObject("segment" + i).transform; bone.SetParent(root.transform, false);
                var node = new TestNode { Transform = bone }; nodes.Add(node);
                bases.Add(new TrsArray { transform = bone, springRestPoseNode = node, isPhysics = true, _scale = Vector3.one });
                deltas.Add(new TrsArray { transform = bone, springRestPoseNode = node, isPhysics = true, _position = Vector3.right, _isValidScaleTransform = false });
            }
            face._earTarget = new List<TargetInfomation> { new TargetInfomation { _faceGroupInfo = new List<FaceGroupInfo> { new FaceGroupInfo { _trsArray = bases } } } };
            face.EarMorphs.Add(new FacialMorph { index = 1, direction = false, locator = locator, trsArray = deltas });
            var animation = Keep(ScriptableObject.CreateInstance<DrivenKeyAnimation>());
            animation.clip = Clip("ear", 1f, -.01f, -.01f, "earMotion");
            animation.clip.SetCurve("earMotion", typeof(Transform), "localPosition.y", AnimationCurve.Constant(0, 1, .02f));
            animation.clip.SetCurve("earMotion", typeof(Transform), "localPosition.z", AnimationCurve.Constant(0, 1, .03f));
            animation.animationEarType = new[] { new EarTypeSet { faceType = new[] { 1 }, count = 0 }, new EarTypeSet { faceType = Array.Empty<int>() } };
            var set = Set(1, "", "ear"); var token = new object();
            using (var resources = Resources())
            {
                var settings = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(), "fixture");
                var tail = new LiveNativeSystemTextTailTarget(null, Array.Empty<ISpringRestPoseNode>(), Array.Empty<string>(), 0,
                    n => 0f, (n, v) => { throw new AssertionException("No tail nodes expected."); }, settings.Evaluate, f => f.DirectorTime, 1f, resources, () => true);
                using (var target = new LiveNativeSystemTextTarget(face, resources, null, tail, () => true, () => { }))
                {
                    var frame = Frame(token, set, set, .5f, .5f);
                    target.Begin(); target.StartSubMotion(new LiveNativeSystemTextAssets(null, null, animation, null), frame); target.Sample(frame);
                    for (int i = 0; i < 3; i++)
                    {
                        Assert.That(nodes[i].RestLocalPosition.x, Is.EqualTo(i + 1).Within(.00001f));
                        Assert.That(nodes[i].Transform.localPosition.x, Is.EqualTo(i + 1).Within(.00001f));
                    }
                    Assert.That(locator.localPosition, Is.EqualTo(Vector3.zero), "Private sampling must not modify the original locator.");
                    target.Reset(); foreach (var node in nodes) Assert.That(node.RestLocalPosition, Is.EqualTo(Vector3.zero));
                    Assert.That(animation != null && animation.clip != null, Is.True);
                }
            }
        }
        [Test] public void NormalFactoryBindsRetainedNativeTailChainAndConcreteEyesWithoutCallbacks()
        {
            var root = Keep(new GameObject("native model")); root.SetActive(false);
            var container = root.AddComponent<UmaContainerCharacter>();
            var position = new GameObject("Position").transform; position.SetParent(root.transform, false);
            var hip = new GameObject("Hip").transform; hip.SetParent(position, false);
            var bones = new Dictionary<string, Transform>(); Transform parent = hip;
            for (int i = 0; i < 5; i++)
            {
                var bone = new GameObject("Sp_Hi_Tail0_B_" + i.ToString("D2")).transform;
                bone.SetParent(parent, false); bone.localPosition = Vector3.down; bones.Add(bone.name, bone); parent = bone;
            }
            var cloth = new GameObject("tail cloth").AddComponent<CySpringDataContainer>(); cloth.transform.SetParent(root.transform, false);
            cloth.springParam = new List<CySpringParamDataElement> { new CySpringParamDataElement {
                _boneName = "Sp_Hi_Tail0_B_00", _childElements = Enumerable.Range(1, 4)
                    .Select(i => new CySpringParamDataChildElement { _boneName = "Sp_Hi_Tail0_B_" + i.ToString("D2") }).ToList() } };
            cloth.ConnectedBoneList = new List<ConnectedBoneData>();
            var runtime = KeepOwner(new NativeSpringRuntime(cloth, root.transform, hip, CharacterSpringWindPart.Tail,
                1f, 1f, 1f, false, null, bones, Array.Empty<NativeSpringCollisionSource>()));
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            typeof(CySpringDataContainer).GetProperty("NativeSpring", flags).GetSetMethod(true).Invoke(cloth, new object[] { runtime });
            container.cySpringDataContainers = new List<CySpringDataContainer> { cloth };
            var face = Keep(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>()); face.Container = container; container.FaceDrivenKeyTarget = face;
            var actor = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets()));
            var parts = BindModelParts(actor.Models[0], container);
            var bodySlot = parts.Materials.Slots.Single();
            var ownedMaterial = parts.Materials.MaterialFor(bodySlot);
            typeof(UmaContainerCharacter).GetProperty("NativeLiveHip", flags).GetSetMethod(true).Invoke(container, new object[] { hip });
            using (var resources = Resources())
            {
                var settings = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(), "factory fixture");
                try
                {
                    using (var target = LiveNativeSystemTextTarget.Create(parts, resources, settings, frame => frame.DirectorTime))
                    {
                        Assert.That(target.Eyes, Is.Not.Null); Assert.That(target.Tail.NodeCount, Is.EqualTo(5));
                        Assert.That(target.Tail.DynamicsTargetRatio, Is.EqualTo(1f));
                    }
                    Assert.That(runtime.IsDisposed, Is.False, "The tail consumer borrows the existing solver.");
                }
                finally { parts.Dispose(); runtime.Dispose(); }
            }
            Assert.That(bodySlot.Renderer.sharedMaterial, Is.SameAs(bodySlot.Source));
            Assert.That(ownedMaterial == null, Is.True, "The fixture's owned lease must release its cloned material.");
        }
        // Unity's installed EditMode runner executes these void tests sequentially.
        // No NonParallelizableAttribute exists in the retained custom NUnit assembly.
        static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        static void Field(object target, string name, object value) => target.GetType().GetField(name, Private).SetValue(target, value);
        static void Property(object target, string name, object value) => target.GetType().GetProperty(name).GetSetMethod(true).Invoke(target, new[] { value });
        LiveLoadedModelParts Parts(LiveModelPlan plan, string name)
        {
            var root = Keep(new GameObject(name)); root.SetActive(false);
            var container = root.AddComponent<UmaContainerCharacter>();
            var face = Keep(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>()); face.Container = container; container.FaceDrivenKeyTarget = face;
            return BindModelParts(plan, container);
        }
        LiveLoadedModelParts BindModelParts(LiveModelPlan plan, UmaContainerCharacter container)
        {
            // Same concrete fixture contract as LiveModelMaterialBindingTests: the normal
            // renderer constructor must find M_Body and acquire a real material-slot lease.
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures");
            Assert.That(shader, Is.Not.Null);
            var body = Keep(new GameObject("Body")); body.transform.SetParent(container.transform, false);
            var renderer = Keep(new GameObject("M_Body")).AddComponent<MeshRenderer>(); renderer.transform.SetParent(body.transform, false);
            var source = Keep(new Material(shader) { name = plan.BodyMaterialName }); renderer.sharedMaterial = source;
            var textures = plan.Textures.SelectMany(texture => new[] { texture.DryKey, texture.WetKey })
                .Where(key => key != null).Distinct().ToDictionary(key => key, key => (Texture)Keep(new Texture2D(1, 1) { name = key }));
            var entry = new UmaDatabaseEntry { Name = plan.AssetKey(LiveModelResourceRole.Body), Type = UmaFileType._3d_cutt };
            container.Body = body;
            var parts = KeepOwner(new LiveLoadedModelParts(plan, container, new List<LiveLoadedModelResource> {
                new LiveLoadedModelResource(entry, LiveModelResourceRole.Body, body) }, textures, null));
            LiveNativeMaterialBinding materials = null;
            try
            {
                Property(container, "NativeLiveParts", parts);
                materials = KeepOwner(new LiveNativeMaterialBinding(plan, parts.AllRenderers, textures,
                    LiveModelMaterialBindingTests.ReferenceShaders()));
                Property(parts, "Materials", materials);
                Assert.That(materials.Slots.Count, Is.EqualTo(1));
                Assert.That(materials.Slots[0].Role, Is.EqualTo(LiveModelMaterialRole.Body));
                Assert.That(materials.Slots[0].Source, Is.SameAs(source));
                Assert.That(materials.MaterialFor(materials.Slots[0]), Is.SameAs(renderer.sharedMaterial));
                Assert.That(renderer.sharedMaterial, Is.Not.SameAs(source));
                return parts;
            }
            catch
            {
                try { materials?.Dispose(); }
                finally { parts.Dispose(); }
                throw;
            }
        }
        sealed class FailingTarget : ILiveNativeSystemTextTarget, ILiveNativeSystemTextTweenTarget
        {
            readonly string id; readonly List<string> calls;
            public bool FailSample, FailReset, FailDispose;
            public FailingTarget(string id, List<string> calls) { this.id = id; this.calls = calls; }
            void Add(string call, bool fail = false) { calls.Add(id + ":" + call); if (fail) throw new InvalidOperationException(id + ":" + call); }
            public void Begin() => Add("begin");
            public void StartSubMotion(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame) => Add("sub");
            public void StartFace(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame) => Add("face");
            public void Sample(LiveNativeSystemTextFrame frame) => Add("sample", FailSample);
            public void SampleTween(LiveNativeSystemTextFrame frame) => Add("tween");
            public void StopFacial() => Add("stop");
            public void Reset() => Add("reset", FailReset);
            public void Dispose() => Add("dispose", FailDispose);
        }
        [Test] public void CompleteReservedModelValidationPrecedesFactoryAndFailureUnwindsEveryCreatedTarget()
        {
            var actor = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second: 7, secondColor: 3),
                new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets()));
            var first = Parts(actor.Models[0], "first outfit"); var second = Parts(actor.Models[1], "second outfit");
            var firstSlot = first.Materials.Slots.Single(); var secondSlot = second.Materials.Slots.Single();
            var firstMaterial = first.Materials.MaterialFor(firstSlot); var secondMaterial = second.Materials.MaterialFor(secondSlot);
            var calls = new List<string>(); int allocations = 0;
            using (var resources = Resources())
            {
                try
                {
                    Assert.Throws<InvalidOperationException>(() => LiveNativeSystemTextOwner.Create(resources, new[] { first, null }, part => {
                        allocations++; return new RecordingTarget(); }));
                    Assert.That(allocations, Is.Zero, "Never compact an absent reserved outfit.");
                    Assert.Throws<InvalidOperationException>(() => LiveNativeSystemTextOwner.Create(resources, new[] { first, second }, part => {
                        allocations++; if (part == second) throw new InvalidOperationException("second factory failure");
                        return new FailingTarget("first", calls); }));
                    CollectionAssert.AreEqual(new[] { "first:dispose" }, calls);
                    Assert.That(first.Materials.IsAlive && second.Materials.IsAlive, Is.True, "Target rollback must not dispose borrowed outfit materials.");
                    Assert.That(firstSlot.Renderer.sharedMaterial, Is.SameAs(firstMaterial));
                    Assert.That(secondSlot.Renderer.sharedMaterial, Is.SameAs(secondMaterial));
                    calls.Clear(); allocations = 0;
                    using (var owner = LiveNativeSystemTextOwner.Create(resources, new[] { first, second }, part => {
                        allocations++; return new FailingTarget(part == first ? "first" : "second", calls); }))
                    {
                        Assert.That(owner.ModelCount, Is.EqualTo(2)); Assert.That(allocations, Is.EqualTo(2));
                    }
                    CollectionAssert.AreEqual(new[] { "second:dispose", "first:dispose" }, calls);
                    second.Dispose(); allocations = 0;
                    Assert.That(secondSlot.Renderer.sharedMaterial, Is.SameAs(secondSlot.Source));
                    Assert.That(secondMaterial == null, Is.True);
                    Assert.That(first.Materials.IsAlive, Is.True);
                    Assert.Throws<InvalidOperationException>(() => LiveNativeSystemTextOwner.Create(resources, new[] { first, second }, part => {
                        allocations++; return new RecordingTarget(); }));
                    Assert.That(allocations, Is.Zero, "Disposed outfits must fail, not disappear from the actor.");
                }
                finally { second.Dispose(); first.Dispose(); }
            }
            Assert.That(firstSlot.Renderer.sharedMaterial, Is.SameAs(firstSlot.Source));
            Assert.That(firstMaterial == null, Is.True);
        }
        [Test] public void ActorResetAndDisposeContinueAfterFailureAndPublishMasksOnlyAfterSuccessfulSampling()
        {
            var calls = new List<string>(); var one = new FailingTarget("one", calls);
            var two = new FailingTarget("two", calls); var set = Set(1); var frame = Frame(new object(), set, set, 0, 0);
            using (var resources = Resources(faces: label => Preset(label, "HalfA")))
            {
                var owner = new LiveNativeSystemTextOwner(resources, new[] { one, two });
                owner.Accept(frame); Assert.That(owner.OwnsFace || owner.OwnsEyeTrace || owner.OwnsCheek, Is.False);
                owner.SampleAccepted(); Assert.That(owner.OwnsFace && owner.OwnsEyeTrace && owner.OwnsCheek, Is.True);
                calls.Clear(); owner.SampleAcceptedTween(); CollectionAssert.AreEqual(new[] { "one:tween", "two:tween" }, calls);
                two.FailSample = true; two.FailReset = true; calls.Clear();
                var failure = Assert.Throws<AggregateException>(() => owner.Apply(frame));
                Assert.That(failure.InnerExceptions.Count, Is.EqualTo(2));
                CollectionAssert.AreEqual(new[] { "one:sample", "two:sample", "two:reset", "one:reset" }, calls);
                Assert.That(owner.HasAcceptedOverride || owner.OwnsFace || owner.OwnsEar || owner.OwnsTail || owner.OwnsEyeTrace || owner.OwnsCheek, Is.False);
                calls.Clear(); two.FailDispose = true;
                Assert.Throws<AggregateException>(owner.Dispose);
                CollectionAssert.AreEqual(new[] { "two:dispose", "one:dispose" }, calls);
                calls.Clear(); owner.Dispose(); Assert.That(calls, Is.Empty);
            }
        }
        [Test] public void AcceptedClockDispatchesNativePhasesWithoutSongTimeDuplicatePauseSeekOrCameraAdvance()
        {
            LiveNativeSystemTextTweenSettings Settings(int phase, bool independent = false, bool smooth = false)
                => LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(phase: phase, independent: independent, smooth: smooth), "fixture");
            var normal = new LiveNativeSystemTextClock();
            normal.ObserveUpdate(10, 100f); normal.BeginFrame(1, 10, 800f, true, .02f, .03f, 1f);
            normal.Bind(Settings(0)); Assert.That(normal.Value, Is.EqualTo(.02f));
            normal.BeginFrame(1, 10, 801f, true, 4f, 4f, 1f); Assert.That(normal.Value, Is.EqualTo(.02f));
            normal.Late(1, 10, .02f, .03f, 1f, true); normal.Manual(1, 2f, 3f); Assert.That(normal.Value, Is.EqualTo(.02f));
            normal.ObserveUpdate(11, 100.1f); normal.BeginFrame(2, 11, 800f, true, .02f, .03f, 1f); Assert.That(normal.IsAdmitted, Is.False);
            normal.ObserveUpdate(12, 100.2f); normal.BeginFrame(3, 12, 700f, true, .02f, .03f, 1f); Assert.That(normal.Value, Is.EqualTo(.02f));
            normal.ObserveUpdate(13, 100.3f); normal.BeginFrame(4, 13, 701f, false, .02f, .03f, 1f); Assert.That(normal.Value, Is.EqualTo(.02f));
            normal.ObserveUpdate(14, 100.4f); normal.BeginFrame(5, 14, 702f, true, .02f, .03f, 1f); Assert.That(normal.Value, Is.EqualTo(.04f));
            var late = new LiveNativeSystemTextClock(); late.Bind(Settings(1, independent: true, smooth: true));
            late.ObserveUpdate(1, 1f); late.BeginFrame(1, 1, 0f, true, .02f, .03f, 1f); late.Late(1, 1, .02f, .03f, 1f, true);
            late.ObserveUpdate(2, 1.5f); late.BeginFrame(2, 2, .1f, true, .02f, .03f, 1f); Assert.That(late.Value, Is.Zero);
            late.Late(2, 2, .02f, .03f, 1f, true); late.Late(2, 2, 9f, 9f, 1f, true);
            Assert.That(late.Value, Is.EqualTo(.15f), "Late reuses Update realtime and authored independent cap exactly once.");
            var fixedClock = new LiveNativeSystemTextClock(); fixedClock.Bind(Settings(2, independent: true));
            fixedClock.QueueFixed(1, .02, .02f, .03f, .5f, true); fixedClock.QueueFixed(1, .02, 9f, 9f, .5f, true);
            fixedClock.QueueFixed(1, .04, .02f, .03f, .5f, true); fixedClock.ObserveUpdate(1, 1f);
            fixedClock.BeginFrame(1, 1, 1f, true, .016f, .025f, .5f); Assert.That(fixedClock.Value, Is.EqualTo(.08f));
            var manual = new LiveNativeSystemTextClock(); manual.Bind(Settings(3, independent: true));
            manual.ObserveUpdate(1, 1f); manual.BeginFrame(1, 1, 200f, true, .02f, .03f, 1f);
            manual.Late(1, 1, .02f, .03f, 1f, true); Assert.That(manual.Value, Is.Zero);
            manual.Manual(1, .1f, .25f); manual.Manual(1, 9f, 9f); Assert.That(manual.Value, Is.EqualTo(.25f));
            Assert.Throws<InvalidOperationException>(() => manual.Manual(0, 1f, 1f));
            manual.RebaseRealtime(50f); manual.ObserveUpdate(2, 50f); manual.BeginFrame(2, 2, 201f, false, 0f, 0f, 0f);
            manual.Manual(2, 1f, 1f); Assert.That(manual.Value, Is.EqualTo(.25f));
        }
        FaceDrivenKeyTarget FacialFixture(out FacialOtherMorph cheek, out FacialOtherMorph manga, out FacialOtherMorph tear, out FacialOtherMorph shade)
        {
            var root = Keep(new GameObject("facial masks")); root.SetActive(false);
            var face = Keep(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>()); face.Container = root.AddComponent<UmaContainerCharacter>();
            face.Container.FaceDrivenKeyTarget = face;
            FacialMorph Morph(int id, bool left = false) => new FacialMorph { index = id, direction = left, trsArray = new List<TrsArray>() };
            foreach (string name in new[] { "BaseLEyeMorph", "BaseREyeMorph", "BaseLEyeBrowMorph", "BaseREyeBrowMorph", "BaseLEarMorph", "BaseREarMorph", "BaseMouthMorph" }) Field(face, name, Morph(0));
            var leftEyes = new List<FacialMorph>(); var rightEyes = new List<FacialMorph>();
            for (int id = 1; id <= (int)LiveTimelineDefine.FacialEyeId.EyeHideA; id++)
            {
                var r = Morph(id); var l = Morph(id, true); face.EyeMorphs.Add(r); face.EyeMorphs.Add(l); rightEyes.Add(r); leftEyes.Add(l);
                if (id == (int)LiveTimelineDefine.FacialEyeId.XRange) { face.LeftEyeXrange = l; face.RightEyeXrange = r; }
                if (id == (int)LiveTimelineDefine.FacialEyeId.YRange) { face.LeftEyeYrange = l; face.RightEyeYrange = r; }
            }
            Field(face, "leftEyeMorph", leftEyes); Field(face, "rightEyeMorph", rightEyes);
            face.MouthMorphs.Add(Morph(1));
            FacialOtherMorph Other(string name) { var m = new FacialOtherMorph { name = name }; face.OtherMorphs.Add(m); return m; }
            cheek = Other("Cheek_Ctrl"); cheek.BindProperties.Add(new BindProperty { Type = BindProperty.BindType.Enable, Value = .3f, BindPrefabs = new List<GameObject>() });
            manga = Other("Manga_Ctrl"); manga.BindProperties.Add(new BindProperty { Type = BindProperty.BindType.EyeSelect, BindPrefabs = new List<GameObject>() });
            manga.BindProperties.Add(new BindProperty { Type = BindProperty.BindType.Enable, BindPrefabs = new List<GameObject>() });
            tear = Other("StaticTear_Ctrl"); tear.BindProperties.Add(new BindProperty { Type = BindProperty.BindType.Enable, BindPrefabs = new List<GameObject>() });
            shade = Other("Shade_Ctrl"); shade.BindProperties.Add(new BindProperty { Type = BindProperty.BindType.Enable, Value = .8f, BindPrefabs = new List<GameObject>() });
            Field(face, "CheekMorph", cheek); Field(face, "MangaMorph", manga); Field(face, "StaticTearMorph", tear); Field(face, "ShadeMorph", shade);
            return face;
        }
        [Test] public void NarrowFacialGatesPreserveMangaTearsShadeOrdinaryLipAndIndependentEyeRanges()
        {
            var face = FacialFixture(out var cheek, out var manga, out var tear, out var shade);
            face.MouthMorphs[0].weight = .4f; face.EyeMorphs[0].weight = .6f; face.lockMouth = true;
            face.LeftEyeXrange.weight = .71f; face.RightEyeYrange.weight = -.28f;
            var eye = new LiveTimelineKeyFacialEyeData { weight = 100, facialPartsDataArrayL = Array.Empty<FacialPartsData>(), facialPartsDataArrayR = Array.Empty<FacialPartsData>() };
            var effect = new LiveTimelineKeyFacialEffectData { cheekType = 0, mangameIndex = 1, tearyType = 2, attribute = (LiveTimelineKeyAttribute)LiveTimelineKeyFacialEffectData.kAttrTearful };
            var mouth = new LiveTimelineKeyFacialMouthData { attribute = (LiveTimelineKeyAttribute)1,
                facialPartsDataArray = new[] { new FacialPartsData { FacialPartsId = 1, WeightPer = 100 } } };
            var info = new FacialDataUpdateInfo { mouthCur = mouth, eyeCur = eye, effect = effect,
                eyebrowCur = new LiveTimelineKeyFacialEyebrowData(), earCur = new LiveTimelineKeyFacialEarData(),
                eyeTrackCur = new LiveTimelineKeyFacialEyeTrackData { horizontalRatePer = -99 } };
            var mask = FaceDrivenKeyTarget.FacialUpdateMask.Face | FaceDrivenKeyTarget.FacialUpdateMask.Ear
                | FaceDrivenKeyTarget.FacialUpdateMask.EyeTrace | FaceDrivenKeyTarget.FacialUpdateMask.Cheek;
            face.AlterUpdateFacialNew(ref info, 1f, mask);
            Assert.That(face.MouthMorphs[0].weight, Is.EqualTo(.4f)); Assert.That(face.EyeMorphs[0].weight, Is.EqualTo(.6f));
            Assert.That(face.lockMouth, Is.False); Assert.That(cheek.BindProperties[0].Value, Is.EqualTo(.3f));
            Assert.That(manga.BindProperties[1].Value, Is.EqualTo(1f)); Assert.That(tear.BindProperties[0].Value, Is.EqualTo(2f));
            Assert.That(shade.BindProperties[0].Value, Is.Zero);
            Assert.That(face.EyeMorphs.Where(m => m.index == (int)LiveTimelineDefine.FacialEyeId.EyeHideA).All(m => m.weight == 1f), Is.True);
            Assert.That(face.LeftEyeXrange.weight, Is.EqualTo(.71f)); Assert.That(face.RightEyeYrange.weight, Is.EqualTo(-.28f));
            face.AlterUpdateAutoLip(null, new LiveTimelineKeyLipSyncData { weight = 100, facialPartsDataArray = new[] { new FacialPartsData { FacialPartsId = 1, WeightPer = 70 } } }, 1f, 1f);
            Assert.That(face.MouthMorphs[0].weight, Is.EqualTo(.7f));
            var eyesOnly = new FacialDataUpdateInfo { eyeCur = eye };
            face.AlterUpdateFacialNew(ref eyesOnly, 1f, FaceDrivenKeyTarget.FacialUpdateMask.EyeTrace);
            Assert.That(face.LeftEyeXrange.weight, Is.EqualTo(.71f)); Assert.That(face.RightEyeYrange.weight, Is.EqualTo(-.28f));
            Assert.That(info.effect, Is.SameAs(effect)); Assert.That(info.eyeCur, Is.SameAs(eye)); Assert.That(info.mouthCur, Is.SameAs(mouth));
        }
        [Test] public void DefaultFacialCallMatchesExplicitNoMaskAndReleaseRestoresOrdinaryFamilies()
        {
            var a = FacialFixture(out var ca, out _, out _, out _); var b = FacialFixture(out var cb, out _, out _, out _);
            var info = new FacialDataUpdateInfo { mouthCur = new LiveTimelineKeyFacialMouthData {
                facialPartsDataArray = new[] { new FacialPartsData { FacialPartsId = 1, WeightPer = 80 } } },
                effect = new LiveTimelineKeyFacialEffectData { cheekType = 1 } };
            a.AlterUpdateFacialNew(ref info, 1f); b.AlterUpdateFacialNew(ref info, 1f, FaceDrivenKeyTarget.FacialUpdateMask.None);
            Assert.That(a.MouthMorphs[0].weight, Is.EqualTo(.8f)); Assert.That(b.MouthMorphs[0].weight, Is.EqualTo(a.MouthMorphs[0].weight));
            Assert.That(a.lockMouth, Is.EqualTo(b.lockMouth)); Assert.That(ca.BindProperties[0].Value, Is.EqualTo(cb.BindProperties[0].Value));
            using (var resources = Resources(faces: label => Preset(label, "HalfA")))
            using (var owner = new LiveNativeSystemTextOwner(resources, new[] { new RecordingTarget() }))
            {
                var set = Set(1); owner.Apply(Frame(new object(), set, set, 0, 0)); Assert.That(owner.FacialMask, Is.Not.EqualTo(FaceDrivenKeyTarget.FacialUpdateMask.None));
                owner.Reset(); a.MouthMorphs[0].weight = .2f; a.AlterUpdateFacialNew(ref info, 1f, owner.FacialMask);
                Assert.That(a.MouthMorphs[0].weight, Is.EqualTo(.8f)); Assert.That(owner.FacialMask, Is.EqualTo(FaceDrivenKeyTarget.FacialUpdateMask.None));
            }
        }
        [Test] public void ConcreteEyeRestoreKeepsExternalRangeAndLocatorWrites()
        {
            var face = FacialFixture(out _, out _, out _, out _);
            var locator = Keep(new GameObject("external eye locator")).transform; face.EyeballCtrl_L_Locator = locator;
            face.LeftEyeXrange.weight = .2f;
            using (var eyes = new LiveNativeSystemTextEyes(face, () => { }))
            {
                eyes.Binding.Begin(); eyes.Sample(); face.LeftEyeXrange.weight = .9f; locator.localPosition = Vector3.one;
                eyes.Binding.Stop(); Assert.That(face.LeftEyeXrange.weight, Is.EqualTo(.9f)); Assert.That(locator.localPosition, Is.EqualTo(Vector3.one));
            }
        }

        [Test] public void DirectorAppliesActorMaskAndReleasesAllOwnersBeforeBorrowedMaster()
        {
            var root = Keep(new GameObject("facial director integration")); root.SetActive(false);
            var director = root.AddComponent<Director>(); director.NativeRenderingRequested = true;
            var control = root.AddComponent<LiveTimelineControl>(); director._liveTimelineControl = control;
            var face = FacialFixture(out var cheek, out _, out _, out _);
            director.CharaContainerScript.Add(face.Container);
            var calls = new List<string>(); var first = new FailingTarget("first", calls); var second = new FailingTarget("second", calls);
            var resources = Resources(faces: label => Preset(label, "HalfA"));
            var one = new LiveNativeSystemTextOwner(resources, new[] { first });
            var two = new LiveNativeSystemTextOwner(resources, new[] { second });
            var owners = (Dictionary<int, LiveNativeSystemTextOwner>)typeof(Director).GetField("_nativeSystemTextOwners", Private).GetValue(director);
            var order = (List<int>)typeof(Director).GetField("_nativeSystemTextOwnerOrder", Private).GetValue(director);
            owners.Add(0, one); owners.Add(1, two); order.Add(0); order.Add(1);
            Field(director, "_nativeSystemTextResources", resources); Field(director, "_nativeMotionTimeline", control);
            var connection = new Mono.Data.Sqlite.SqliteConnection("Data Source=:memory:;Version=3;New=True;"); connection.Open();
            Field(director, "_nativeMotionConnection", connection);
            var oldMaster = new LiveNativeMotionMaster(connection); var installed = new LiveNativeMotionMaster(connection); var replacement = new LiveNativeMotionMaster(connection);
            Field(director, "_nativeMotionMaster", installed); Field(director, "_previousMotionMaster", oldMaster); control.NativeMotionMaster = replacement;
            var set = Set(1); one.Apply(Frame(new object(), set, set, 0, 0));
            face.MouthMorphs[0].weight = .35f;
            var info = new FacialDataUpdateInfo { mouthCur = new LiveTimelineKeyFacialMouthData { facialPartsDataArray = new[] { new FacialPartsData { FacialPartsId = 1, WeightPer = 100 } } },
                effect = new LiveTimelineKeyFacialEffectData { cheekType = 0, mangameIndex = 1 } };
            typeof(Director).GetMethod("ApplyFacial", Private).Invoke(director, new object[] { info, 1f, 0 });
            Assert.That(face.MouthMorphs[0].weight, Is.EqualTo(.35f)); Assert.That(cheek.BindProperties[0].Value, Is.EqualTo(.3f));
            one.Reset(); typeof(Director).GetMethod("ApplyFacial", Private).Invoke(director, new object[] { info, 1f, 0 });
            Assert.That(face.MouthMorphs[0].weight, Is.EqualTo(1f)); Assert.That(cheek.BindProperties[0].Value, Is.Zero);
            calls.Clear(); second.FailDispose = true;
            try
            {
                var failure = Assert.Throws<TargetInvocationException>(() => typeof(Director).GetMethod("ReleaseNativeMotionProviders", Private).Invoke(director, null));
                Assert.That(failure.InnerException, Is.InstanceOf<AggregateException>());
                CollectionAssert.AreEqual(new[] { "second:dispose", "first:dispose" }, calls);
                Assert.That(owners, Is.Empty); Assert.That(order, Is.Empty);
                Assert.That(control.NativeMotionMaster, Is.SameAs(replacement), "Never restore over another provider's later assignment.");
                Assert.That(connection.State, Is.EqualTo(System.Data.ConnectionState.Closed));
                Assert.Throws<ObjectDisposedException>(() => resources.Resolve(1, set, 1, false));
            }
            finally
            {
                one.Dispose(); two.Dispose(); resources.Dispose(); connection.Dispose();
                // No other live runtime was initialized by this fixture.
                Field(director, "_runtimeDisposed", true);
            }
        }
        [Test] public void ConcreteTailLateTweenPublicationDoesNotResampleBodyOrAdvanceStateMachine()
        {
            var root = Keep(new GameObject("late tail")); root.SetActive(false);
            var bone = Keep(new GameObject("tail")); bone.transform.SetParent(root.transform, false);
            var node = new TestNode { Transform = bone.transform }; var set = Set(1); var token = new object();
            var clock = new LiveNativeSystemTextClock(); var settings = LiveNativeSystemTextTweenSettings.FromSerializedObject(SettingsRecord(phase: 1), "fixture");
            clock.Bind(settings); clock.ObserveUpdate(1, 1f); clock.BeginFrame(1, 1, 0f, true, .25f, .25f, 1f);
            using (var resources = Resources())
            using (var target = new LiveNativeSystemTextTailTarget(root.transform, new[] { node }, new[] { "tail" }, 1,
                n => ((TestNode)n).Ratio, (n, value) => ((TestNode)n).Ratio = value, settings.Evaluate, frame => clock.Value, 1f, resources, () => true))
            {
                var accepted = Frame(token, set, set, 0, 0); target.Start(Clip("late tail clip"), 0, accepted); target.Sample(accepted);
                var state = target.State; var time = target.AnimationTime; var position = node.RestLocalPosition;
                clock.Late(1, 1, .25f, .25f, 1f, true); target.SampleTween(accepted);
                Assert.That(node.Ratio, Is.EqualTo(.25f)); Assert.That(target.State, Is.EqualTo(state));
                Assert.That(target.AnimationTime, Is.EqualTo(time)); Assert.That(node.RestLocalPosition, Is.EqualTo(position));
            }
        }

        [Test] public void EarWeightsUseAllThreeSignedSegmentsWithoutScalarCollapse()
        {
            Assert.That(LiveNativeSystemTextTarget.EarLocatorWeights(new Vector3(-.01f, .02f, -.03f)),
                Is.EqualTo(new Vector3(1f, 2f, -3f)));
            CollectionAssert.AreEqual(new[] { "Sp_Hi_Tail0_B_00", "Sp_Hi_Tail0_B_01" }, LiveNativeSystemTextTailTarget.NativeAnimationBoneNames);
            Assert.That(LiveNativeSystemTextTailTarget.NativeTopNodeCount, Is.EqualTo(5));
            Assert.That(LiveNativeSystemTextTailTarget.NativeInitialTargetRatio, Is.EqualTo(1f));
        }
    }
}
