using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic clock fixtures, not native tuning. No global Time settings or player-loop timing.
    public class DynamicBoneClockTests
    {
        const float Tolerance = 0.00001f;
        static readonly Vector3 Velocity = new Vector3(0.06f, 0.02f, -0.04f);
        readonly List<Sample> samples = new List<Sample>();
        GameObject fixture;
        Transform root, tip;
        DynamicBone spring;

        struct Sample
        {
            public string Phase;
            public float Delta, TimeVariable;
            public int Steps;
        }

        [SetUp]
        public void SetUp()
        {
            fixture = new GameObject("Synthetic DynamicBone clock") { hideFlags = HideFlags.HideAndDontSave };
            var owner = Bone("Owner", fixture.transform, Vector3.zero);
            root = Bone("Root", owner, Vector3.zero);
            tip = Bone("Tip", root, Vector3.down);
            spring = owner.gameObject.AddComponent<DynamicBone>();
            spring.m_Root = root;
            spring.ExternalClock = true;
            spring.m_UpdateMode = DynamicBone.UpdateMode.Default;
            spring.m_UpdateRate = 48f;
            spring.m_Damping = 0.25f;
            spring.m_Elasticity = 0;
            spring.m_Stiffness = 0;
            spring.m_Inert = 0.35f;
            spring.m_Force = new Vector3(0.31f, -0.07f, 0.19f);
            spring.SetupParticles();
            samples.Clear();
            DynamicBone.DiagnosticSample += Observe;
        }

        [TearDown]
        public void TearDown()
        {
            DynamicBone.DiagnosticSample -= Observe;
            if (fixture != null) Object.DestroyImmediate(fixture);
        }

        [TestCase(0f)]
        [TestCase(48f)]
        public void DefaultUsesSuppliedDeltaRatherThanAmbientEditorDeltaAndRepeats(float rate)
        {
            spring.m_UpdateRate = rate;
            // Ensure using Time.deltaTime fails even if it happens to match a fixture delta.
            float delta = Time.deltaTime == 0.013f ? 0.023f : 0.013f;
            Assert.That(delta, Is.Not.EqualTo(Time.deltaTime));
            float timeVariable = rate > 0 ? delta * rate : delta;
            Vector3 expected = (Vector3.down + Velocity * (1 - spring.m_Damping)
                + spring.m_Force * timeVariable).normalized;
            Vector3 first = DefaultStep(delta);
            AssertVector(first, expected);
            Assert.That(Vector3.Distance(first, Vector3.down), Is.GreaterThan(Tolerance));
            AssertVector(spring.Particles[1].m_PrevPosition, Vector3.down);
            AssertIntegration(delta, timeVariable, 1);
            AssertVector(DefaultStep(delta), first);
            AssertIntegration(delta, timeVariable, 1);
        }

        [TestCase(0f)]
        [TestCase(48f)]
        public void DefaultDifferentSuppliedDeltasChangeNontrivialParticles(float rate)
        {
            spring.m_UpdateRate = rate;
            Vector3 shortStep = DefaultStep(0.007f);
            Vector3 longStep = DefaultStep(0.037f);
            Assert.That(Vector3.Distance(shortStep, longStep), Is.GreaterThan(0.001f));
            // Larger valid input remains caller-owned; no new clamp or substep policy.
            DefaultStep(1.25f);
            AssertIntegration(1.25f, rate > 0 ? 1.25f * rate : 1.25f, 1);
        }

        [TestCase(DynamicBone.UpdateMode.Default, 0f)]
        [TestCase(DynamicBone.UpdateMode.Default, 48f)]
        [TestCase(DynamicBone.UpdateMode.Normal, 0f)]
        [TestCase(DynamicBone.UpdateMode.Normal, 48f)]
        [TestCase(DynamicBone.UpdateMode.AnimatePhysics, 0f)]
        [TestCase(DynamicBone.UpdateMode.AnimatePhysics, 48f)]
        [TestCase(DynamicBone.UpdateMode.UnscaledTime, 0f)]
        [TestCase(DynamicBone.UpdateMode.UnscaledTime, 48f)]
        public void ZeroDeltaReappliesPoseWithoutAdvancingHistoryForceOrRootMotion(DynamicBone.UpdateMode mode, float rate)
        {
            spring.m_UpdateMode = mode;
            spring.m_UpdateRate = rate;
            SeedPendingMotion();
            spring.transform.position = new Vector3(3, -2, 1);
            var before = new State(spring);
            Vector3 cachedTip = spring.Particles[1].m_Position;
            for (int i = 0; i < 3; i++)
            {
                spring.PrepareExternalUpdate();
                spring.SimulateExternalUpdate(0);
                before.AssertUnchanged(spring);
                AssertVector(tip.position, cachedTip);
            }
            Assert.That(samples.Count(s => s.Phase == "before-simulate"), Is.EqualTo(3));
            Assert.That(samples.Count(s => s.Phase == "after-simulate"), Is.EqualTo(3));
            Assert.That(samples.Any(s => s.Phase == "integrate" || s.Phase == "reset"), Is.False);
            // Positive control: this fixture has real motion once time advances.
            Vector3 previous = spring.Particles[1].m_PrevPosition;
            spring.PrepareExternalUpdate();
            spring.SimulateExternalUpdate(0.03f);
            Assert.That(spring.Particles[1].m_PrevPosition, Is.Not.EqualTo(previous));
            Assert.That(samples.Any(s => s.Phase == "integrate"), Is.True);
        }

        [Test]
        public void ZeroDeltaDoesNotReenableDistanceDisabledSpringOrRebaseItsHistory()
        {
            SeedPendingMotion();
            spring.m_DistantDisable = true;
            spring.m_ReferenceObject = spring.transform; // A positive step would re-enable it.
            SetField("m_DistantDisabled", true);
            tip.localPosition = new Vector3(2, -3, 4);
            Vector3 untouchedPose = tip.localPosition;
            var before = new State(spring);
            spring.SimulateExternalUpdate(0);
            spring.ApplySimulationPose();
            before.AssertUnchanged(spring);
            Assert.That(GetField<bool>(spring, "m_DistantDisabled"), Is.True);
            Assert.That(tip.localPosition, Is.EqualTo(untouchedPose));
            Assert.That(samples.Any(s => s.Phase == "reset" || s.Phase == "integrate"), Is.False);
            spring.SimulateExternalUpdate(0.02f);
            Assert.That(GetField<bool>(spring, "m_DistantDisabled"), Is.False);
            Assert.That(samples.Any(s => s.Phase == "reset"), Is.True);
        }

        [Test]
        public void ApplySimulationPoseRestoresCachedPoseAfterPrepareWithoutSimulationOrRebase()
        {
            Vector3 cachedTip = DefaultStep(0.02f);
            var before = new State(spring);
            spring.PrepareExternalUpdate();
            Assert.That(Vector3.Distance(tip.position, cachedTip), Is.GreaterThan(Tolerance));
            samples.Clear();
            spring.ApplySimulationPose();
            AssertVector(tip.position, cachedTip);
            before.AssertUnchanged(spring);
            Assert.That(samples, Is.Empty);
        }

        [TestCase(0)] // Disabled component.
        [TestCase(1)] // Inactive owner.
        [TestCase(2)] // ActiveSelf owner beneath an inactive ancestor.
        public void ExplicitPrepareSimulateAndCachedApplyRespectActiveAndEnabled(int disabledKind)
        {
            if (disabledKind == 0) spring.enabled = false;
            else if (disabledKind == 1) spring.gameObject.SetActive(false);
            else fixture.SetActive(false);
            Assert.That(spring.isActiveAndEnabled, Is.False);
            // Seed AFTER OnDisable: lifecycle pose restoration is not an explicit update.
            SeedPendingMotion();
            tip.localPosition = new Vector3(2, -3, 4);
            tip.localRotation = Quaternion.Euler(13, 27, -19);
            Vector3 position = tip.localPosition;
            Quaternion rotation = tip.localRotation;
            var before = new State(spring);
            samples.Clear();
            spring.PrepareExternalUpdate();
            spring.SimulateExternalUpdate(0.02f);
            spring.SimulateExternalUpdate(0);
            spring.ApplySimulationPose();
            before.AssertUnchanged(spring);
            Assert.That(tip.localPosition, Is.EqualTo(position));
            Assert.That(tip.localRotation, Is.EqualTo(rotation));
            Assert.That(samples, Is.Empty);
        }

        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        [TestCase(-0.01f)]
        [TestCase(-float.Epsilon)]
        public void InvalidDeltaThrowsBeforeTouchingStateOrDistanceEvenWhenDisabled(float delta)
        {
            foreach (bool enabled in new[] { true, false })
            {
                spring.enabled = enabled;
                SeedPendingMotion();
                spring.m_DistantDisable = true;
                spring.m_ReferenceObject = spring.transform;
                SetField("m_DistantDisabled", true);
                tip.localPosition = new Vector3(2, -3, 4);
                Vector3 position = tip.localPosition;
                var before = new State(spring);
                samples.Clear();
                var error = Assert.Throws<ArgumentOutOfRangeException>(() => spring.SimulateExternalUpdate(delta));
                Assert.That(error.ParamName, Is.EqualTo("deltaTime"));
                before.AssertUnchanged(spring);
                Assert.That(GetField<bool>(spring, "m_DistantDisabled"), Is.True);
                Assert.That(tip.localPosition, Is.EqualTo(position));
                Assert.That(samples, Is.Empty);
            }
        }

        [TestCase(0f)]
        [TestCase(float.Epsilon)]
        [TestCase(1f)]
        [TestCase(float.MaxValue)]
        public void FiniteNonnegativeDeltaIsAcceptedWithoutAnArtificialUpperLimit(float delta)
        {
            // Rootless isolates API validation from floating-point overflow in integration.
            spring.m_Root = null;
            var before = new State(spring);
            Assert.DoesNotThrow(() => spring.SimulateExternalUpdate(delta));
            before.AssertUnchanged(spring);
        }

        [Test]
        public void ResetClearsAccumulatorAndRootMotionButPreservesParticleAndRestBindings()
        {
            root.localRotation = Quaternion.Euler(11, -17, 23);
            spring.m_EndOffset = new Vector3(0, -0.4f, 0);
            spring.SetupParticles();
            Assert.That(spring.Particles.Count, Is.EqualTo(3));
            Assert.That(spring.Particles[2].m_Transform, Is.Null);
            var collider = spring.gameObject.AddComponent<DynamicBoneCollider>();
            foreach (var particle in spring.Particles)
            {
                particle.m_Colliders.Add(collider);
                particle.m_SkirtCollisionRadius = 0.037f;
            }
            var list = spring.Particles;
            var particles = list.ToArray();
            var fields = typeof(DynamicBone.Particle).GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Where(f => f.Name != "m_Position" && f.Name != "m_PrevPosition" && f.Name != "m_isCollide").ToArray();
            var bindings = particles.Select(p => fields.Select(f => f.GetValue(p)).ToArray()).ToArray();
            var colliders = particles.Select(p => p.m_Colliders.ToArray()).ToArray();
            spring.m_UpdateMode = DynamicBone.UpdateMode.Normal;
            spring.m_UpdateRate = 40f;
            spring.transform.position = new Vector3(2, 3, 4);
            spring.SimulateExternalUpdate(0.015f); // Less than one 0.025-second step.
            Assert.That(GetField<float>(spring, "m_Time"), Is.GreaterThan(0));
            Assert.That(GetField<Vector3>(spring, "m_ObjectMove"), Is.Not.EqualTo(Vector3.zero));
            root.localPosition = new Vector3(0.2f, 0.3f, -0.1f);
            root.localRotation = Quaternion.Euler(-21, 32, 15);
            tip.localPosition = new Vector3(0.1f, -1.3f, 0.2f);
            tip.localRotation = Quaternion.Euler(17, -26, 9);
            SeedMotion();
            var expectedPositions = particles.Select(p => p.m_Transform != null ? p.m_Transform.position
                : particles[p.m_ParentIndex].m_Transform.TransformPoint(p.m_EndOffset)).ToArray();
            Vector3 resetRootLocal = root.localPosition, resetTipLocal = tip.localPosition;
            Quaternion resetRootRotation = root.localRotation, resetTipRotation = tip.localRotation;
            samples.Clear();
            spring.ResetParticlesPosition();
            Assert.That(spring.Particles, Is.SameAs(list));
            Assert.That(spring.Particles.Count, Is.EqualTo(particles.Length));
            for (int i = 0; i < particles.Length; i++)
            {
                var particle = spring.Particles[i];
                Assert.That(particle, Is.SameAs(particles[i]));
                for (int j = 0; j < fields.Length; j++)
                {
                    object value = fields[j].GetValue(particle);
                    if (fields[j].FieldType.IsValueType)
                        Assert.That(value, Is.EqualTo(bindings[i][j]), fields[j].Name);
                    else
                        Assert.That(value, Is.SameAs(bindings[i][j]), fields[j].Name);
                }
                CollectionAssert.AreEqual(colliders[i], particle.m_Colliders);
                AssertVector(particle.m_Position, expectedPositions[i]);
                AssertVector(particle.m_PrevPosition, expectedPositions[i]);
                Assert.That(particle.m_isCollide, Is.False);
            }
            Assert.That(root.localPosition, Is.EqualTo(resetRootLocal));
            Assert.That(tip.localPosition, Is.EqualTo(resetTipLocal));
            Assert.That(root.localRotation, Is.EqualTo(resetRootRotation));
            Assert.That(tip.localRotation, Is.EqualTo(resetTipRotation));
            Assert.That(GetField<float>(spring, "m_Time"), Is.Zero);
            Assert.That(GetField<Vector3>(spring, "m_ObjectMove"), Is.EqualTo(Vector3.zero));
            Assert.That(GetField<Vector3>(spring, "m_ObjectPrevPosition"), Is.EqualTo(spring.transform.position));
            Assert.That(samples.Select(s => s.Phase), Is.EqualTo(new[] { "reset" }));
            // A second partial step must not consume the pre-reset accumulator.
            samples.Clear();
            spring.SimulateExternalUpdate(0.015f);
            AssertIntegration(0.015f, 1, 0);
            Assert.That(GetField<float>(spring, "m_Time"), Is.EqualTo(0.015f));
        }

        Vector3 DefaultStep(float delta)
        {
            spring.PrepareExternalUpdate();
            spring.ResetParticlesPosition();
            SeedMotion();
            samples.Clear();
            spring.SimulateExternalUpdate(delta);
            return spring.Particles[1].m_Position;
        }

        void SeedMotion()
        {
            foreach (var particle in spring.Particles)
            {
                particle.m_PrevPosition = particle.m_Position - Velocity;
                particle.m_isCollide = true;
            }
        }

        void SeedPendingMotion()
        {
            spring.Particles[1].m_Position = new Vector3(0.2f, -0.85f, 0.15f);
            SeedMotion();
            SetField("m_Time", 0.007f);
            SetField("m_ObjectMove", new Vector3(1, 2, 3));
            SetField("m_ObjectPrevPosition", new Vector3(-2, 1, 0.5f));
            SetField("m_ObjectScale", 2.25f);
        }

        void Observe(DynamicBone bone, string phase, float delta, float timeVariable, int steps)
        {
            if (bone == spring) samples.Add(new Sample { Phase = phase, Delta = delta, TimeVariable = timeVariable, Steps = steps });
        }

        void AssertIntegration(float delta, float timeVariable, int steps)
        {
            var integration = samples.Where(s => s.Phase == "integrate").ToArray();
            Assert.That(integration.Length, Is.EqualTo(1));
            Assert.That(integration[0].Delta, Is.EqualTo(delta));
            Assert.That(integration[0].TimeVariable, Is.EqualTo(timeVariable));
            Assert.That(integration[0].Steps, Is.EqualTo(steps));
        }

        static Transform Bone(string name, Transform parent, Vector3 localPosition)
        {
            var bone = new GameObject(name).transform;
            bone.SetParent(parent, false);
            bone.localPosition = localPosition;
            return bone;
        }

        static void AssertVector(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(Tolerance));
        }

        void SetField(string name, object value)
        {
            typeof(DynamicBone).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(spring, value);
        }

        static T GetField<T>(DynamicBone bone, string name)
        {
            return (T)typeof(DynamicBone).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bone);
        }

        sealed class State
        {
            readonly List<DynamicBone.Particle> list;
            readonly DynamicBone.Particle[] particles;
            readonly Vector3[] positions, previous;
            readonly bool[] collisions;
            readonly float time, scale;
            readonly Vector3 move, previousRoot;

            public State(DynamicBone bone)
            {
                list = bone.Particles;
                particles = list.ToArray();
                positions = particles.Select(p => p.m_Position).ToArray();
                previous = particles.Select(p => p.m_PrevPosition).ToArray();
                collisions = particles.Select(p => p.m_isCollide).ToArray();
                time = GetField<float>(bone, "m_Time");
                scale = GetField<float>(bone, "m_ObjectScale");
                move = GetField<Vector3>(bone, "m_ObjectMove");
                previousRoot = GetField<Vector3>(bone, "m_ObjectPrevPosition");
            }

            public void AssertUnchanged(DynamicBone bone)
            {
                Assert.That(bone.Particles, Is.SameAs(list));
                Assert.That(bone.Particles.Count, Is.EqualTo(particles.Length));
                for (int i = 0; i < particles.Length; i++)
                {
                    Assert.That(bone.Particles[i], Is.SameAs(particles[i]));
                    Assert.That(particles[i].m_Position, Is.EqualTo(positions[i]));
                    Assert.That(particles[i].m_PrevPosition, Is.EqualTo(previous[i]));
                    Assert.That(particles[i].m_isCollide, Is.EqualTo(collisions[i]));
                }
                Assert.That(GetField<float>(bone, "m_Time"), Is.EqualTo(time));
                Assert.That(GetField<float>(bone, "m_ObjectScale"), Is.EqualTo(scale));
                Assert.That(GetField<Vector3>(bone, "m_ObjectMove"), Is.EqualTo(move));
                Assert.That(GetField<Vector3>(bone, "m_ObjectPrevPosition"), Is.EqualTo(previousRoot));
            }
        }
    }
}
