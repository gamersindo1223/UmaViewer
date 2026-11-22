using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveParentConstraintTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<IDisposable> owners = new List<IDisposable>();
        T Keep<T>(T value) where T : Object { objects.Add(value); return value; }
        T Own<T>(T value) where T : IDisposable { owners.Add(value); return value; }
        static LiveTimelineKeyParentConstraintData.SourceData Source(int actor, string node, float weight,
            LiveTimelineKeyParentConstraintData.SourceType type = LiveTimelineKeyParentConstraintData.SourceType.CharacterBone, int prop = 0)
            => new LiveTimelineKeyParentConstraintData.SourceData { TargetIndex = actor, NodeName = node, Weight = weight, Type = type, PropId = prop };
        static LiveTimelineKeyParentConstraintData Key(int frame, params LiveTimelineKeyParentConstraintData.SourceData[] sources)
            => new LiveTimelineKeyParentConstraintData { frame = frame, Enable = true, Weight = 1, SourceDataArray = sources };
        Transform Node(string name, Transform parent)
        { var node = new GameObject(name).transform; node.SetParent(parent, false); return node; }
        UmaContainerCharacter SourceActor()
        {
            var root = Keep(new GameObject("constraint source actor"));
            var container = root.AddComponent<UmaContainerCharacter>(); container.ExternalAnimationClock = true;
            container.Position = Node("Position", root.transform);
            var hip = Node("Hip", container.Position); Node("Waist", hip); var chest = Node("Chest", hip);
            container.HeadBone = Node("Head", hip).gameObject;
            Node("Hand_Attach_L", chest); Node("Hand_Attach_R", chest); Node("Wrist_L", chest); Node("Wrist_R", chest);
            return container;
        }
        [TearDown]
        public void Cleanup()
        {
            for (int i = owners.Count - 1; i >= 0; i--) owners[i]?.Dispose(); owners.Clear();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]); objects.Clear();
        }
        [Test]
        public void ExactSerializedSchemaRoundTripsAndDefaultsMatchOctoberConstructors()
        {
            var group = JsonUtility.FromJson<LiveTimelineParentConstraintData>("{\"_objectType\":2,\"_charaIndex\":7,\"_dressIndex\":1,\"_propsIndex\":4,\"_stageObjectName\":\"unit\",\"_stageObjectNameHash\":123,\"keys\":{\"thisList\":[{\"frame\":30,\"_enable\":true,\"_weight\":0.3,\"_influenceOfSourceScale\":true,\"_sourceDataArray\":[{\"_sourceType\":1,\"_targetIndex\":9,\"_propId\":2,\"_nodeName\":\"tip\",\"_weight\":0.75}]}]}}");
            Assert.That(group.ObjectType, Is.EqualTo(LiveParentConstraintObjectType.StageObject));
            Assert.That(group.DressIndex, Is.EqualTo(1)); Assert.That(group.StageObjectNameHash, Is.EqualTo(123));
            var key = group.keys.thisList[0]; Assert.That(key.Enable && key.InfluenceOfSourceScale, Is.True);
            Assert.That(key.SourceDataArray[0].Type, Is.EqualTo(LiveTimelineKeyParentConstraintData.SourceType.Props));
            Assert.That(key.SourceDataArray[0].PropId, Is.EqualTo(2));
            var defaults = new LiveTimelineKeyParentConstraintData();
            Assert.That(defaults.Weight, Is.Zero); Assert.That(defaults.Enable, Is.False); Assert.That(defaults.SourceDataArray, Is.Empty);
            Assert.That(new LiveTimelineKeyParentConstraintData.SourceData().Weight, Is.EqualTo(1));
        }
        [Test]
        public void InterpolationMatchesFirstTargetAndNameNotTypePropOrArrayOrdinal()
        {
            var group = new LiveTimelineParentConstraintData();
            var current = Key(60, Source(0, "a", .2f), Source(1, "b", .3f), Source(2, "c", .4f));
            var next = Key(120, Source(1, "b", .9f), Source(0, "a", .8f, LiveTimelineKeyParentConstraintData.SourceType.Props, 7), Source(0, "a", .1f));
            next.Enable = false; next.InfluenceOfSourceScale = true; next.Weight = 0; next.interpolateType = LiveCameraInterpolateType.Linear;
            group.keys.Add(current); group.keys.Add(next);
            Assert.That(LiveParentConstraintEvaluator.TryEvaluate(group, 90, 1.5f, TimelinePlayerMode.Default, out var sample), Is.True);
            Assert.That(sample.Enable, Is.True); Assert.That(sample.InfluenceOfSourceScale, Is.False); Assert.That(sample.Weight, Is.EqualTo(.5f));
            Assert.That(sample.Sources.Count, Is.EqualTo(3));
            Assert.That(sample.Sources[0].Weight, Is.EqualTo(.5f).Within(1e-6)); Assert.That(sample.Sources[1].Weight, Is.EqualTo(.6f).Within(1e-6));
            Assert.That(sample.Sources[2].Weight, Is.EqualTo(.4f));
            Assert.That(sample.Sources[0].Type, Is.EqualTo(LiveTimelineKeyParentConstraintData.SourceType.CharacterBone));
            Assert.That(sample.Sources[0].PropId, Is.Zero); Assert.That(current.SourceDataArray[0].Weight, Is.EqualTo(.2f), "Never mutate native key assets.");
        }
        [Test]
        public void IntegerLookupAndSecondsInterpolationRemainDistinct()
        {
            var group = new LiveTimelineParentConstraintData(); var a = Key(60); a.Weight = 0;
            var b = Key(120); b.interpolateType = LiveCameraInterpolateType.Linear;
            group.keys.Add(a); group.keys.Add(b);
            Assert.That(LiveParentConstraintEvaluator.TryEvaluate(group, 59, 1.5f, TimelinePlayerMode.Default, out _), Is.False);
            Assert.That(LiveParentConstraintEvaluator.TryEvaluate(group, 60, 1.75f, TimelinePlayerMode.Default, out var sample), Is.True);
            Assert.That(sample.Weight, Is.EqualTo(.75f));
            group.keys.attribute = LiveTimelineKeyDataListAttr.Disable;
            Assert.That(LiveParentConstraintEvaluator.TryEvaluate(group, 60, 1.75f, TimelinePlayerMode.Default, out _), Is.False);
            group.keys.attribute = 0; group.keys.playMode = TimelineKeyPlayMode.LightOnly;
            Assert.That(LiveParentConstraintEvaluator.TryEvaluate(group, 60, 1.75f, TimelinePlayerMode.Default, out _), Is.False);
            Assert.That(LiveParentConstraintEvaluator.TryEvaluate(group, 60, 1.75f, TimelinePlayerMode.Light, out _), Is.True);
        }
        [Test]
        public void StageConstraintUsesFullRegistryCurrentSourceDressAndOneBeforeModelTick()
        {
            var actor = SourceActor(); var manager = Own(new PropsManager()); manager.Initialize(new List<UmaContainerCharacter> { actor });
            actor.Position.Find("Hip").position = new Vector3(4, 2, 1);
            var targetA = Keep(new GameObject("duplicate_stage_a")).transform;
            var targetB = Keep(new GameObject("duplicate_stage_b")).transform;
            int sourceLookups = 0;
            var session = Own(new LiveParentConstraintSession(manager, index => { sourceLookups++; return index == 0 ? 0 : (int?)null; },
                hash => hash == 7 ? new[] { targetA, targetB } : Array.Empty<Transform>()));
            var group = new LiveTimelineParentConstraintData { ObjectType = LiveParentConstraintObjectType.StageObject, StageObjectNameHash = 7, DressIndex = 1 };
            var key = Key(0, Source(0, "Hip", 1)); key.Weight = .5f; group.keys.Add(key);
            LiveParentConstraintEvaluator.TryEvaluate(group, 0, 0, TimelinePlayerMode.Default, out var sample);
            session.Dispatch(sample); session.ApplyBeforeAnimation(1);
            Assert.That(targetA.position, Is.EqualTo(new Vector3(2, 1, .5f))); Assert.That(targetB.position, Is.EqualTo(targetA.position));
            session.ApplyBeforeAnimation(1); Assert.That(targetA.position, Is.EqualTo(new Vector3(2, 1, .5f)), "Same tick cannot apply weight twice.");
            Assert.That(sourceLookups, Is.EqualTo(1));
            session.Dispose(); Assert.That(targetA.position, Is.EqualTo(Vector3.zero)); Assert.That(targetB.position, Is.EqualTo(Vector3.zero));
        }
        [Test]
        public void MissingMiniOwnerIsExplicitAndNegativePropsNeverBecomeAllSelectors()
        {
            var manager = Own(new PropsManager()); manager.Initialize(new List<UmaContainerCharacter>());
            var session = Own(new LiveParentConstraintSession(manager, _ => null, _ => Array.Empty<Transform>()));
            var group = new LiveTimelineParentConstraintData { ObjectType = LiveParentConstraintObjectType.Props, CharaIndex = -1, DressIndex = -1, PropsIndex = -1 };
            group.keys.Add(Key(0)); LiveParentConstraintEvaluator.TryEvaluate(group, 0, 0, TimelinePlayerMode.Default, out var sample);
            Assert.DoesNotThrow(() => session.Dispatch(sample));
            group.ObjectType = LiveParentConstraintObjectType.MiniChara;
            Assert.Throws<NotSupportedException>(() => session.Dispatch(sample));
        }
    }
}
