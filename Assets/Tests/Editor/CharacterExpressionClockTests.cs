using System;
using System.Collections.Generic;
using System.Linq;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class CharacterExpressionClockTests
    {
        private GameObject _rig;
        private readonly List<Object> _assets = new List<Object>();
        private readonly List<CharacterSpringOwner> _owners = new List<CharacterSpringOwner>();
        private readonly List<string> _phases = new List<string>();
        private DynamicBone _observed;

        [SetUp] public void SetUp()
        {
            _rig = new GameObject("Expression clock test");
            DynamicBone.DiagnosticSample += Observe;
        }
        [TearDown] public void TearDown()
        {
            DynamicBone.DiagnosticSample -= Observe;
            foreach (var owner in _owners) owner.Dispose();
            _owners.Clear();
            Object.DestroyImmediate(_rig);
            foreach (var asset in _assets) Object.DestroyImmediate(asset);
            _assets.Clear(); _phases.Clear(); _observed = null;
        }
        private void Observe(DynamicBone spring, string phase, float delta, float variable, int steps)
        {
            if (spring == _observed) _phases.Add(phase);
        }
        private static Transform Child(string name, Transform parent, Vector3 position)
        {
            var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = position; return t;
        }
        private DynamicBone Spring(Transform root)
        {
            var spring = root.gameObject.AddComponent<DynamicBone>();
            spring.m_Root = root; spring.m_UpdateMode = DynamicBone.UpdateMode.Default;
            spring.m_UpdateRate = 60; spring.m_Damping = 0.2f;
            spring.m_Elasticity = spring.m_Stiffness = 0;
            spring.m_Force = new Vector3(0.3f, -0.04f, 0.2f);
            spring.SetupParticles(); return spring;
        }
        private CharacterSpringOwner Track(CharacterSpringOwner owner) { _owners.Add(owner); return owner; }
        private static void Vector(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(0.00002f));
        }

        [Test] public void GatherExpressionWritebackOrderChangesRealTransformsOnlyAtPublication()
        {
            var root = Child("Spring", _rig.transform, Vector3.zero);
            var tip = Child("Tip", root, Vector3.forward);
            var driven = Child("Driven", _rig.transform, Vector3.zero);
            var spring = _observed = Spring(root);
            var original = tip.position;
            int callbacks = 0;
            var owner = Track(new CharacterSpringOwner(new[] { spring }, afterGatherBeforeWriteback: () =>
            {
                callbacks++; _phases.Add("expression");
                Vector(tip.position, original);
                Assert.That(Vector3.Distance(spring.Particles[1].m_Position, original), Is.GreaterThan(0.001f));
                driven.localPosition = Vector3.right * 3;
            }));
            var particles = spring.Particles; var particle = particles[1]; var colliders = particle.m_Colliders;
            owner.PrepareFrame(1); owner.SolveFrame(1, 1f / 60f);
            Assert.That(_phases.IndexOf("integrate"), Is.LessThan(_phases.IndexOf("expression")));
            Vector(tip.position, particle.m_Position); Vector(driven.localPosition, Vector3.right * 3);
            Assert.That(spring.Particles, Is.SameAs(particles)); Assert.That(spring.Particles[1], Is.SameAs(particle));
            Assert.That(particle.m_Colliders, Is.SameAs(colliders));
            Assert.That(owner.SolveFrame(1, 1f / 60f), Is.False); Assert.That(callbacks, Is.EqualTo(1));
            owner.Dispose(); driven.localPosition = Vector3.one * 8;
            Assert.That(owner.PrepareFrame(2), Is.False); Assert.That(owner.SolveFrame(1, 0), Is.False);
            Vector(driven.localPosition, Vector3.one * 8);
        }

        [Test] public void NoExpressionAndEmptyCallbackProduceSameIndependentSpringHistory()
        {
            var r1 = Child("One", _rig.transform, Vector3.zero); Child("Tip1", r1, Vector3.forward);
            var r2 = Child("Two", _rig.transform, Vector3.zero); Child("Tip2", r2, Vector3.forward);
            var s1 = Spring(r1); var s2 = Spring(r2);
            var first = Track(new CharacterSpringOwner(new[] { s1 }));
            var second = Track(new CharacterSpringOwner(new[] { s2 }, afterGatherBeforeWriteback: () => { }));
            foreach (int tick in new[] { 1, 2, 3 })
            {
                first.PrepareFrame(tick); second.PrepareFrame(tick);
                float dt = tick == 3 ? 0 : 0.02f;
                first.SolveFrame(tick, dt); second.SolveFrame(tick, dt);
                Vector(s1.Particles[1].m_Position, s2.Particles[1].m_Position);
                Vector(s1.Particles[1].m_PrevPosition, s2.Particles[1].m_PrevPosition);
                Vector(s1.Particles[1].m_Transform.position, s2.Particles[1].m_Transform.position);
            }
        }

        [Test] public void DeferredSkirtPublishesAfterCallbackAndKeepsParticleIdentity()
        {
            var hip = Child("Hip", _rig.transform, Vector3.zero);
            var root = Child("Skirt", hip, Vector3.zero); var tip = Child("SkirtTip", root, Vector3.forward);
            var spring = Spring(root);
            var cloth = _rig.AddComponent<CySpringDataContainer>(); cloth.DynamicBones.Add(spring);
            var param = new CySpringParamDataElement { _boneName = root.name };
            param._childElements.Add(new CySpringParamDataChildElement { _boneName = tip.name });
            cloth.springParam = new List<CySpringParamDataElement> { param };
            var data = ScriptableObject.CreateInstance<SkirtParamDataAsset>(); _assets.Add(data);
            data._centerBoneName = hip.name;
            data._skirtBone.Add(new SkirtParamDataElement { _rootBoneName = root.name, _childBoneName = tip.name });
            var skirt = _rig.AddComponent<SkirtController>();
            Assert.That(skirt.Initialize(data, 0, false, 1f, new[] { cloth }, skeletonRoot: _rig.transform), Is.True);
            var initial = tip.position; var particle = spring.Particles[1]; var particles = spring.Particles;
            bool called = false;
            var owner = Track(new CharacterSpringOwner(new[] { spring }, skirt, () =>
            {
                called = true; Vector(tip.position, initial);
                Assert.That(Vector3.Distance(particle.m_Position, initial), Is.GreaterThan(0.001f));
            }));
            owner.PrepareFrame(1); owner.SolveFrame(1, 0.02f);
            Assert.That(called, Is.True); Vector(tip.position, particle.m_Position);
            Assert.That(spring.Particles, Is.SameAs(particles)); Assert.That(spring.Particles[1], Is.SameAs(particle));
            Assert.That(spring.UpdateOwner, Is.SameAs(skirt));
        }

        [Test] public void AuthoredHolderBindingActuallyRunsThroughCharacterOwnerAndRespectsBodyGate()
        {
            var character = _rig.AddComponent<UmaContainerCharacter>();
            var position = Child("Position", _rig.transform, Vector3.zero);
            var reference = Child("Ref", position, Vector3.zero);
            var target = Child("Target", position, new Vector3(1, 2, 3));
            character.Body = Child("BodyHolder", _rig.transform, Vector3.zero).gameObject;
            var holder = character.Body.AddComponent<AssetHolder>();
            var asset = ScriptableObject.CreateInstance<CharaTransformProcessData>(); _assets.Add(asset);
            asset.TargetDataArray = new[] { new CharaTransformProcessData.TargetData
            {
                ProcessId = CharaTransformProcessData.ProcessType.AddPosition_FromAngle,
                TargetTransformName = target.name, StringParameterArray = new[] { reference.name },
                ValueParameterArray = new[] { 0, 0, 900000, 0, 10000, 0, 0 }
            } };
            holder._assetTable = new AssetTable { list = new List<StringObjectPair>
                { new StringObjectPair { Key = CharacterTransformExpressionSet.AssetHolderKey, Value = asset } } };
            character.InitializeTransformExpressions(); Assert.That(character.HasTransformExpressions, Is.True);
            var owner = Track(new CharacterSpringOwner(character));
            owner.PrepareFrame(1); reference.localRotation = Quaternion.Euler(45, 0, 0);
            owner.SolveFrame(1, 0); Vector(target.localPosition, new Vector3(1.5f, 2, 3));
            character.SetEnableBodyExpression(false); owner.PrepareFrame(2); target.localPosition = Vector3.one * 5;
            owner.SolveFrame(2, 0); Vector(target.localPosition, Vector3.one * 5);
            character.SetEnableBodyExpression(true); owner.PrepareFrame(3); owner.SolveFrame(3, 0);
            Vector(target.localPosition, new Vector3(1.5f, 2, 3));
            // Reinitialization intentionally snapshots current bind pose; no shared-asset mutation.
            Assert.That(asset.TargetDataArray[0].ValueParameterArray[4], Is.EqualTo(10000));
        }

        [Test] public void InactiveCharacterDoesNotApplyAuthoredExpression()
        {
            var character = _rig.AddComponent<UmaContainerCharacter>();
            var position = Child("Position", _rig.transform, Vector3.zero);
            Child("Ref", position, Vector3.zero); var target = Child("Target", position, Vector3.one);
            character.Body = Child("BodyHolder", _rig.transform, Vector3.zero).gameObject;
            var data = ScriptableObject.CreateInstance<CharaTransformProcessData>(); _assets.Add(data);
            data.TargetDataArray = new[] { new CharaTransformProcessData.TargetData
            {
                ProcessId = CharaTransformProcessData.ProcessType.AddPosition_FromAngle,
                TargetTransformName = target.name, StringParameterArray = new[] { "Ref" },
                ValueParameterArray = new[] { 0, 0, 900000, 0, 10000, 0, 0 }
            } };
            character.Body.AddComponent<AssetHolder>()._assetTable = new AssetTable
            { list = new List<StringObjectPair> { new StringObjectPair { Key = CharacterTransformExpressionSet.AssetHolderKey, Value = data } } };
            character.InitializeTransformExpressions();
            var owner = Track(new CharacterSpringOwner(character));
            _rig.SetActive(false); target.localPosition = Vector3.one * 9;
            owner.PrepareFrame(1); owner.SolveFrame(1, 0); Vector(target.localPosition, Vector3.one * 9);
        }

        [Test] public void CallbackFailureDoesNotLeaveDeferredPoseOrReplayConsumedTick()
        {
            var root = Child("Root", _rig.transform, Vector3.zero); var tip = Child("Tip", root, Vector3.forward);
            var spring = Spring(root);
            var owner = Track(new CharacterSpringOwner(new[] { spring }, afterGatherBeforeWriteback: () =>
                throw new InvalidOperationException("synthetic callback failure")));
            owner.PrepareFrame(1);
            Assert.Throws<InvalidOperationException>(() => owner.SolveFrame(1, 0.02f));
            Vector(tip.position, spring.Particles[1].m_Position);
            Assert.That(owner.SolveFrame(1, 0.02f), Is.False);
            owner.Dispose(); Assert.That(spring.ExternalClock, Is.False);
        }
    }
}
