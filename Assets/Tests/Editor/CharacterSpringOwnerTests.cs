using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synchronous synthetic fixtures: no game assets, camera, PlayerLoop scheduling or native oracle.
    // These assert ownership/order/identity only, not playback fidelity or reconstructed physics math.
    public class CharacterSpringOwnerTests
    {
        private readonly List<CharacterSpringOwner> _owners = new List<CharacterSpringOwner>();
        private readonly List<Sample> _samples = new List<Sample>();
        private GameObject _rig;
        private Transform _center, _hairRoot, _hairTip, _skirtRoot, _skirtTip;
        private DynamicBone _hair, _linked;
        private SkirtController _skirt;
        private CySpringDataContainer _container;
        private SkirtParamDataAsset _data;
        private FaceDrivenKeyTarget _face;
        private TrsArray _binding;

        private struct Sample
        {
            public DynamicBone Spring;
            public string Phase;
            public float Delta;
        }

        [SetUp]
        public void SetUp()
        {
            _rig = new GameObject("Synthetic character spring owner") { hideFlags = HideFlags.HideAndDontSave };
            _center = Bone("Hip", _rig.transform, Vector3.zero);
            _hairRoot = Bone("HairRoot", _center, Vector3.left);
            _hairTip = Bone("HairTip", _hairRoot, Vector3.down);
            _skirtRoot = Bone("SkirtRoot", _center, Vector3.zero);
            _skirtTip = Bone("SkirtTip", _skirtRoot, Vector3.forward);
            _hair = Spring(_hairRoot);
            _linked = Spring(_skirtRoot);
            _container = _rig.AddComponent<CySpringDataContainer>();
            _container.DynamicBones.AddRange(new[] { _hair, _linked });
            var param = new CySpringParamDataElement { _boneName = _skirtRoot.name };
            param._childElements.Add(new CySpringParamDataChildElement { _boneName = _skirtTip.name });
            _container.springParam = new List<CySpringParamDataElement> { param };
            _data = ScriptableObject.CreateInstance<SkirtParamDataAsset>();
            _data.name = "Synthetic linked skirt";
            _data._centerBoneName = _center.name;
            _data._skirtBone.Add(new SkirtParamDataElement
            {
                _rootBoneName = _skirtRoot.name, _childBoneName = _skirtTip.name
            });
            // Separate holder permits testing an inactive skirt owner with still-active springs.
            _skirt = Bone("Skirt owner", _rig.transform, Vector3.zero).gameObject.AddComponent<SkirtController>();
            Assert.That(_skirt.Initialize(_data, 0, false, 1f, new[] { _container },
                skeletonRoot: _rig.transform), Is.True);
            Assert.That(_skirt.LinkedCount, Is.EqualTo(1));
            Assert.That(_linked.UpdateOwner, Is.SameAs(_skirt));
            _face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            _binding = new TrsArray { isPhysics = true, physicsParticle = _hair.Particles[1], transform = _hairTip };
            _face.EarMorphs.Add(new FacialMorph { trsArray = new List<TrsArray> { _binding } });
            _samples.Clear();
            DynamicBone.DiagnosticSample += Observe;
        }

        [TearDown]
        public void TearDown()
        {
            DynamicBone.DiagnosticSample -= Observe;
            foreach (var owner in _owners) owner.Dispose();
            _owners.Clear();
            if (_rig != null) Object.DestroyImmediate(_rig);
            if (_data != null) Object.DestroyImmediate(_data);
            if (_face != null) Object.DestroyImmediate(_face);
        }

        [TestCase(false, true, false)]
        [TestCase(true, false, true)]
        public void AcquireAndDisposeOnlyChangeSavedFlags(bool hairClock, bool linkedClock, bool skirtClock)
        {
            _hair.ExternalClock = hairClock;
            _linked.ExternalClock = linkedClock;
            _skirt.ExternalClock = skirtClock;
            _hairTip.localPosition = new Vector3(2, -3, 4);
            _skirtRoot.localRotation = Quaternion.Euler(12, 23, 34);
            SeedHistory(_hair);
            SeedHistory(_linked);
            var hair = new History(_hair);
            var linked = new History(_linked);
            var hairPose = _hairTip.localPosition;
            var skirtPose = _skirtRoot.localRotation;
            var owner = Own();
            Assert.That(owner.OwnsClock, Is.True);
            Assert.That(_hair.ExternalClock && _linked.ExternalClock && _skirt.ExternalClock, Is.True);
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            owner.Dispose();
            owner.Dispose();
            Assert.That(owner.OwnsClock, Is.False);
            Assert.That(_hair.ExternalClock, Is.EqualTo(hairClock));
            Assert.That(_linked.ExternalClock, Is.EqualTo(linkedClock));
            Assert.That(_skirt.ExternalClock, Is.EqualTo(skirtClock));
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            Assert.That(_hairTip.localPosition, Is.EqualTo(hairPose));
            Assert.That(_skirtRoot.localRotation, Is.EqualTo(skirtPose));
            Assert.That(_linked.UpdateOwner, Is.SameAs(_skirt));
            Assert.That(_skirt.IsInitialized, Is.True);
            Assert.That(_samples, Is.Empty);
        }

        [Test]
        public void SnapshotDeduplicatesAndPreservesParticleColliderAndFacialBindings()
        {
            var source = new List<DynamicBone> { null, _hair, _linked, _hair, _linked };
            var containerList = _container.DynamicBones;
            var particles = _hair.Particles;
            var linkedParticles = _linked.Particles;
            var particle = _binding.physicsParticle;
            var collider = _rig.AddComponent<DynamicBoneCollider>();
            particle.m_Colliders.Add(collider);
            var colliders = particle.m_Colliders;
            var owner = Track(new CharacterSpringOwner(source, _skirt));
            source.Clear(); // The caller's list is not the owned snapshot.
            owner.PrepareFrame(10);
            owner.SolveFrame(10, 0.013f);
            owner.PrepareFrame(11);
            // FaceDrivenKeyTarget keeps this exact object and updates its rest pose in place.
            particle.m_InitLocalPosition = new Vector3(0, -1.25f, 0);
            particle.m_InitLocalRotation = Quaternion.Euler(3, 7, 11);
            owner.SolveFrame(11, 0, resetHistory: true);
            owner.Dispose();
            Assert.That(_container.DynamicBones, Is.SameAs(containerList));
            Assert.That(_hair.Particles, Is.SameAs(particles));
            Assert.That(_linked.Particles, Is.SameAs(linkedParticles));
            Assert.That(_hair.Particles[1], Is.SameAs(particle));
            Assert.That(_face.EarMorphs[0].trsArray[0], Is.SameAs(_binding));
            Assert.That(_binding.physicsParticle, Is.SameAs(particle));
            Assert.That(particle.m_Colliders, Is.SameAs(colliders));
            Assert.That(colliders.Single(), Is.SameAs(collider));
            Assert.That(particle.m_InitLocalPosition, Is.EqualTo(new Vector3(0, -1.25f, 0)));
            Assert.That(Quaternion.Angle(particle.m_InitLocalRotation, Quaternion.Euler(3, 7, 11)), Is.LessThan(0.001f));
            Assert.That(_linked.UpdateOwner, Is.SameAs(_skirt));
            AssertCount(_hair, "before-prepare", 2);
            AssertCount(_linked, "before-prepare", 2);
            AssertCount(_hair, "integrate", 1);
            AssertCount(_linked, "integrate", 1);
        }

        [Test]
        public void RepeatedTickNeverPreparesResetsOrIntegratesAgain()
        {
            var owner = Own();
            Assert.That(owner.SolveFrame(17, 0.019f), Is.False);
            Assert.That(_samples, Is.Empty);
            Assert.That(owner.PrepareFrame(17), Is.True);
            _hairTip.localRotation = Quaternion.Euler(14, 28, 42);
            var sampledRotation = _hairTip.localRotation;
            Assert.That(owner.PrepareFrame(17), Is.False);
            Assert.That(_hairTip.localRotation, Is.EqualTo(sampledRotation));
            Assert.That(owner.SolveFrame(16, 0.019f), Is.False);
            Assert.That(owner.SolveFrame(17, 0.019f), Is.True);
            var hair = new History(_hair);
            var linked = new History(_linked);
            int samples = _samples.Count;
            Assert.That(owner.PrepareFrame(17), Is.False);
            Assert.That(owner.SolveFrame(17, 1.25f, resetHistory: true), Is.False);
            Assert.That(owner.SolveFrame(17, 0), Is.False);
            Assert.That(_samples.Count, Is.EqualTo(samples));
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            AssertCount(_hair, "before-prepare", 1);
            AssertCount(_linked, "before-prepare", 1);
            AssertCount(_hair, "integrate", 1);
            AssertCount(_linked, "integrate", 1);
            AssertCount(_hair, "reset", 0);
            AssertCount(_linked, "reset", 0);
        }

        [Test]
        public void DistinctTicksPermitTwoSubstepsInOneUnityFrameAndPreserveCallerDeltas()
        {
            var owner = Own();
            int unityFrame = Time.frameCount;
            owner.PrepareFrame(20);
            owner.SolveFrame(20, 0.007f);
            var first = _hair.Particles[1].m_Position;
            owner.PrepareFrame(21);
            owner.SolveFrame(21, 0.037f);
            Assert.That(Time.frameCount, Is.EqualTo(unityFrame)); // Synchronous, no yielded PlayerLoop.
            Assert.That(_hair.Particles[1].m_Position, Is.Not.EqualTo(first));
            foreach (var spring in new[] { _hair, _linked })
            {
                AssertCount(spring, "before-prepare", 2);
                Assert.That(_samples.Where(s => s.Spring == spring && s.Phase == "integrate")
                    .Select(s => s.Delta), Is.EqualTo(new[] { 0.007f, 0.037f }));
            }
            Assert.That(_samples.Where(s => s.Phase == "before-simulate").Select(s => s.Spring),
                Is.EqualTo(new[] { _hair, _linked, _hair, _linked }));
            owner.PrepareFrame(22);
            owner.SolveFrame(22, 1.25f); // No owner-side invented clamp or substep conversion.
            Assert.That(_samples.Last(s => s.Phase == "integrate").Delta, Is.EqualTo(1.25f));
            Assert.That(_samples.Any(s => s.Phase == "reset"), Is.False);
        }

        [Test]
        public void ZeroDeltaReappliesCachedPoseWithoutChangingParticleHistory()
        {
            var owner = Own();
            var initialTip = _hairTip.position;
            owner.PrepareFrame(30);
            owner.SolveFrame(30, 0.023f);
            var hair = new History(_hair);
            var linked = new History(_linked);
            var hairPose = _hair.Particles[1].m_Position;
            var skirtPose = _linked.Particles[1].m_Position;
            Assert.That(Vector3.Distance(hairPose, initialTip), Is.GreaterThan(0.001f));
            _samples.Clear();
            owner.PrepareFrame(31);
            owner.SolveFrame(31, 0);
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            AssertVector(_hairTip.position, hairPose);
            AssertVector(_skirtTip.position, skirtPose);
            Assert.That(_samples.Any(s => s.Phase == "integrate" || s.Phase == "reset"), Is.False);
        }

        [Test]
        public void ResetHistoryUsesFinalDestinationPoseAndDoesNotRestoreRestPose()
        {
            SeedHistory(_hair);
            SeedHistory(_linked);
            var owner = Own();
            owner.PrepareFrame(40);
            Assert.That(_samples.Any(s => s.Phase == "reset"), Is.False);
            _rig.transform.SetPositionAndRotation(new Vector3(7, 3, -4), Quaternion.Euler(0, 31, 0));
            _center.localPosition = new Vector3(1, 2, 3);
            _hairRoot.localRotation = Quaternion.Euler(9, 17, 4);
            _skirtRoot.localRotation = Quaternion.Euler(13, -7, 11);
            _hairTip.localPosition = new Vector3(0.2f, -1.1f, 0.3f);
            _skirtTip.localPosition = new Vector3(-0.2f, 0.3f, 1.2f);
            var hairDestination = _hair.Particles.Select(p => p.m_Transform.position).ToArray();
            var skirtDestination = _linked.Particles.Select(p => p.m_Transform.position).ToArray();
            _samples.Clear();
            owner.SolveFrame(40, 0, resetHistory: true);
            Assert.That(_samples.Select(s => s.Phase), Is.EqualTo(new[]
                { "reset", "reset", "before-simulate", "after-simulate", "before-simulate", "after-simulate" }));
            AssertRebased(_hair, hairDestination);
            AssertRebased(_linked, skirtDestination);
            AssertVector(_hairTip.position, hairDestination[1]);
            AssertVector(_skirtTip.position, skirtDestination[1]);
            AssertVector(_skirt.NativeWorkingArray[0].SkirtRootPos, skirtDestination[0]);
            Assert.That(_samples.Any(s => s.Phase == "before-prepare" || s.Phase == "integrate"), Is.False);
            var afterReset = new History(_hair);
            Assert.That(owner.SolveFrame(40, 0, resetHistory: true), Is.False);
            afterReset.AssertUnchanged(_hair);
        }

        [TestCase(0)] // Disabled component.
        [TestCase(1)] // Inactive spring object.
        [TestCase(2)] // Inactive ancestor, including the skirt holder.
        public void DisabledOrInactiveSpringsAreNotPreparedSolvedOrRebased(int mode)
        {
            if (mode == 0) { _hair.enabled = false; _linked.enabled = false; }
            else if (mode == 1) { _hair.gameObject.SetActive(false); _linked.gameObject.SetActive(false); }
            else _rig.SetActive(false);
            // Seed after lifecycle callbacks, so assertions concern only explicit ownership calls.
            SeedHistory(_hair);
            SeedHistory(_linked);
            _hairTip.localPosition = new Vector3(2, -3, 4);
            var pose = _hairTip.localPosition;
            var hair = new History(_hair);
            var linked = new History(_linked);
            _samples.Clear();
            var owner = Own();
            Assert.That(_hair.ExternalClock && _linked.ExternalClock && _skirt.ExternalClock, Is.True);
            owner.PrepareFrame(50);
            owner.SolveFrame(50, 0.019f, resetHistory: true);
            Assert.That(_samples, Is.Empty);
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            Assert.That(_hairTip.localPosition, Is.EqualTo(pose));
            owner.Dispose();
            Assert.That(_hair.ExternalClock || _linked.ExternalClock || _skirt.ExternalClock, Is.False);
            Assert.That(_hair.isActiveAndEnabled || _linked.isActiveAndEnabled, Is.False);
        }

        [Test]
        public void SpringDisabledBetweenPhasesIsNotSolvedAndRequiresANewPreparedTick()
        {
            var owner = Own();
            owner.PrepareFrame(55);
            _hair.enabled = false;
            _linked.enabled = false;
            SeedHistory(_hair);
            SeedHistory(_linked);
            var hair = new History(_hair);
            var linked = new History(_linked);
            _samples.Clear();
            owner.SolveFrame(55, 0.02f, resetHistory: true);
            Assert.That(_samples, Is.Empty);
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            _hair.enabled = true;
            _linked.enabled = true;
            _samples.Clear(); // OnEnable rebases independently of this helper.
            Assert.That(owner.PrepareFrame(55), Is.False);
            Assert.That(owner.SolveFrame(55, 0.02f), Is.False);
            Assert.That(_samples, Is.Empty);
            owner.PrepareFrame(56);
            owner.SolveFrame(56, 0.02f);
            AssertCount(_hair, "integrate", 1);
            AssertCount(_linked, "integrate", 1);
        }

        [Test]
        public void SpringEnabledAfterPreparationWaitsForTheNextPreparedTick()
        {
            _hair.enabled = false;
            _linked.enabled = false;
            var owner = Own();
            _samples.Clear();
            owner.PrepareFrame(57);
            Assert.That(_samples, Is.Empty);
            _hair.enabled = true;
            _linked.enabled = true;
            // OnEnable has its own history reset. This assertion concerns only the later solve.
            SeedHistory(_hair);
            SeedHistory(_linked);
            var hair = new History(_hair);
            var linked = new History(_linked);
            _samples.Clear();
            owner.SolveFrame(57, 0.02f, resetHistory: true);
            Assert.That(_samples, Is.Empty, "No spring was prepared for this tick.");
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            owner.PrepareFrame(58);
            owner.SolveFrame(58, 0.02f);
            AssertCount(_hair, "before-prepare", 1);
            AssertCount(_linked, "before-prepare", 1);
            AssertCount(_hair, "integrate", 1);
            AssertCount(_linked, "integrate", 1);
        }

        [TestCase(0)] // Disabled owner.
        [TestCase(1)] // Inactive owner, but active linked spring.
        [TestCase(2)] // Non-null, uninitialized owner.
        [TestCase(3)] // Released owner clears UpdateOwner.
        [TestCase(4)] // Destroyed owner left in a stale Unity reference.
        public void DroppedSkirtOwnershipFallsBackToOrdinarySpringScheduling(int mode)
        {
            if (mode == 0) _skirt.enabled = false;
            else if (mode == 1) _skirt.gameObject.SetActive(false);
            else if (mode == 2) { _skirt.Dispose(); _linked.UpdateOwner = _skirt; }
            else if (mode == 3) _skirt.Dispose();
            else
            {
                var destroyed = _skirt;
                Object.DestroyImmediate(_skirt);
                _linked.UpdateOwner = destroyed;
            }
            var owner = Own();
            _samples.Clear();
            owner.PrepareFrame(60);
            owner.SolveFrame(60, 0.017f);
            AssertCount(_linked, "before-prepare", 1);
            AssertCount(_linked, "integrate", 1);
            AssertCount(_hair, "integrate", 1);
        }

        [Test]
        public void DroppedSkirtBetweenPhasesDoesNotLosePreparedSpring()
        {
            var owner = Own();
            owner.PrepareFrame(63);
            _skirt.enabled = false; // OnDisable has its own documented reset; exclude that callback.
            _samples.Clear();
            owner.SolveFrame(63, 0.019f);
            AssertCount(_linked, "integrate", 1);
            AssertCount(_linked, "before-prepare", 0);
        }

        [Test]
        public void PhysicsDisabledSkirtRemainsOwnerAndNeverFallsThroughToOrdinarySolve()
        {
            _skirt.SetPhysicsEnabled(false);
            var owner = Own();
            _samples.Clear();
            owner.PrepareFrame(65);
            owner.SolveFrame(65, 0.021f, resetHistory: true);
            Assert.That(_samples.Any(s => s.Spring == _linked), Is.False);
            AssertCount(_hair, "integrate", 1);
            _skirt.SetPhysicsEnabled(true);
            _samples.Clear();
            owner.PrepareFrame(66);
            owner.SolveFrame(66, 0.021f);
            AssertCount(_linked, "before-prepare", 1);
            AssertCount(_linked, "integrate", 1);
        }

        [Test]
        public void ForeignEligibleOwnerIsNotPreparedSolvedOrResetByThisHelper()
        {
            var owner = Track(new CharacterSpringOwner(new[] { _hair, _linked }));
            _samples.Clear();
            owner.PrepareFrame(70);
            owner.SolveFrame(70, 0.013f, resetHistory: true);
            Assert.That(_samples.Any(s => s.Spring == _linked), Is.False);
            AssertCount(_hair, "integrate", 1);
            Assert.That(_skirt.ExternalClock, Is.False);
        }

        [Test]
        public void IneligibleSkirtDoesNotReceiveUnlinkedPoseWrites()
        {
            _skirt.Dispose();
            Assert.That(_skirt.Initialize(_data, 0, false, 1f, null, skeletonRoot: _rig.transform), Is.True);
            Assert.That(_skirt.LinkedCount, Is.Zero);
            _skirt.enabled = false;
            _skirtRoot.localRotation = Quaternion.Euler(23, 31, -7);
            var rotation = _skirtRoot.localRotation;
            var owner = Track(new CharacterSpringOwner(Array.Empty<DynamicBone>(), _skirt));
            owner.PrepareFrame(72);
            owner.SolveFrame(72, 0.019f);
            Assert.That(_skirtRoot.localRotation, Is.EqualTo(rotation));
        }

        [Test]
        public void DisposedOwnerCannotDriveOrClobberReacquiredFlags()
        {
            var first = Own();
            first.PrepareFrame(75);
            first.Dispose();
            var second = Own();
            first.Dispose();
            _samples.Clear();
            Assert.That(first.PrepareFrame(76), Is.False);
            Assert.That(first.SolveFrame(75, 0.013f, resetHistory: true), Is.False);
            Assert.That(_samples, Is.Empty);
            Assert.That(_hair.ExternalClock && _linked.ExternalClock && _skirt.ExternalClock, Is.True);
            second.PrepareFrame(76); // Never reuse the skirt's last logical tick across handoffs.
            second.SolveFrame(76, 0.013f);
            AssertCount(_hair, "integrate", 1);
            AssertCount(_linked, "integrate", 1);
            second.Dispose();
            Assert.That(_hair.ExternalClock || _linked.ExternalClock || _skirt.ExternalClock, Is.False);
        }

        [Test]
        public void OverlappingAcquisitionFailsBeforeChangingAnyFlags()
        {
            var original = Track(new CharacterSpringOwner(new[] { _linked }, _skirt));
            Assert.Throws<InvalidOperationException>(() =>
            {
                using (var unexpected = new CharacterSpringOwner(new[] { _hair, _linked }, _skirt)) { }
            });
            Assert.That(_hair.ExternalClock, Is.False);
            Assert.That(_linked.ExternalClock && _skirt.ExternalClock, Is.True);
            Assert.That(original.OwnsClock, Is.True);
            original.Dispose();
            var skirtOnly = Track(new CharacterSpringOwner(Array.Empty<DynamicBone>(), _skirt));
            Assert.Throws<InvalidOperationException>(() =>
            {
                using (var unexpected = new CharacterSpringOwner(new[] { _hair }, _skirt)) { }
            });
            Assert.That(_hair.ExternalClock, Is.False);
            skirtOnly.Dispose();
            using (var succeeding = new CharacterSpringOwner(new[] { _hair, _linked }, _skirt))
                Assert.That(succeeding.OwnsClock, Is.True);
        }

        [Test]
        public void FailedEnumerationCannotPartiallyAcquireClocks()
        {
            Assert.Throws<InvalidOperationException>(() =>
            {
                using (var unexpected = new CharacterSpringOwner(BrokenSnapshot(), _skirt)) { }
            });
            Assert.That(_hair.ExternalClock || _linked.ExternalClock || _skirt.ExternalClock, Is.False);
            Assert.That(_samples, Is.Empty);
            Own(); // No leaked lease from the failed constructor.
        }

        private IEnumerable<DynamicBone> BrokenSnapshot()
        {
            yield return _hair;
            throw new InvalidOperationException("Synthetic enumeration failure");
        }

        [Test]
        public void DestroyedComponentsDoNotPreventSurvivorFlagRestoration()
        {
            _linked.ExternalClock = true;
            var owner = Own();
            Object.DestroyImmediate(_hair);
            Object.DestroyImmediate(_skirt);
            _samples.Clear();
            Assert.DoesNotThrow(() => owner.PrepareFrame(80));
            Assert.DoesNotThrow(() => owner.SolveFrame(80, 0.013f));
            owner.Dispose();
            owner.Dispose();
            Assert.That(_linked.ExternalClock, Is.True);
            using (var survivor = new CharacterSpringOwner(new[] { _linked })) { }
        }

        [Test]
        public void CharacterConstructorIncludesInactiveDescendantsWithoutRebuildingContainers()
        {
            var character = _rig.AddComponent<UmaContainerCharacter>();
            character.cySpringDataContainers = new List<CySpringDataContainer> { _container };
            typeof(UmaContainerCharacter).GetProperty("SkirtController").GetSetMethod(true)
                .Invoke(character, new object[] { _skirt });
            _hair.gameObject.SetActive(false);
            var list = _container.DynamicBones;
            var owner = Track(new CharacterSpringOwner(character));
            Assert.That(_hair.ExternalClock && _linked.ExternalClock && _skirt.ExternalClock, Is.True);
            Assert.That(_hair.isActiveAndEnabled, Is.False);
            Assert.That(_container.DynamicBones, Is.SameAs(list));
            owner.Dispose();
            Assert.That(_hair.ExternalClock || _linked.ExternalClock || _skirt.ExternalClock, Is.False);
        }

        [Test]
        public void EmptySnapshotsAndNullCharacterAreSafe()
        {
            using (var empty = new CharacterSpringOwner((IEnumerable<DynamicBone>)null))
            {
                Assert.That(empty.PrepareFrame(0), Is.True);
                Assert.That(empty.SolveFrame(0, 0), Is.True);
            }
            using (var absent = new CharacterSpringOwner((UmaContainerCharacter)null)) { }
            Assert.That(_samples, Is.Empty);
        }

        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        [TestCase(-0.01f)]
        public void InvalidDeltaCannotConsumeTickOrRebaseHistory(float delta)
        {
            var owner = Own();
            owner.PrepareFrame(90);
            var hair = new History(_hair);
            var linked = new History(_linked);
            _samples.Clear();
            Assert.Throws<ArgumentOutOfRangeException>(() => owner.SolveFrame(90, delta, resetHistory: true));
            hair.AssertUnchanged(_hair);
            linked.AssertUnchanged(_linked);
            Assert.That(_samples, Is.Empty);
            Assert.That(owner.SolveFrame(90, 0), Is.True);
        }

        [Test]
        public void TickValidationRejectsSentinelAndReusedOlderIdsWithoutTouchingPose()
        {
            var owner = Own();
            Assert.Throws<ArgumentOutOfRangeException>(() => owner.PrepareFrame(-1));
            owner.PrepareFrame(0);
            owner.SolveFrame(0, 0.013f);
            owner.PrepareFrame(1);
            owner.SolveFrame(1, 0.013f);
            var history = new History(_hair);
            _samples.Clear();
            Assert.Throws<ArgumentOutOfRangeException>(() => owner.PrepareFrame(0));
            Assert.That(owner.SolveFrame(0, 0.013f), Is.False);
            Assert.That(_samples, Is.Empty);
            history.AssertUnchanged(_hair);
        }

        private CharacterSpringOwner Own() => Track(new CharacterSpringOwner(new[] { _hair, _linked }, _skirt));

        private CharacterSpringOwner Track(CharacterSpringOwner owner)
        {
            _owners.Add(owner);
            return owner;
        }

        private static Transform Bone(string name, Transform parent, Vector3 position)
        {
            var bone = new GameObject(name).transform;
            bone.SetParent(parent, false);
            bone.localPosition = position;
            return bone;
        }

        private static DynamicBone Spring(Transform root)
        {
            var spring = root.gameObject.AddComponent<DynamicBone>();
            spring.m_Root = root;
            spring.m_UpdateMode = DynamicBone.UpdateMode.Default;
            spring.m_UpdateRate = 48f;
            spring.m_Damping = 0.25f;
            spring.m_Elasticity = spring.m_Stiffness = 0;
            spring.m_Force = new Vector3(0.31f, -0.07f, 0.19f);
            spring.SetupParticles(); // Fixture construction only; ownership must never call this.
            return spring;
        }

        private void Observe(DynamicBone spring, string phase, float delta, float timeVariable, int steps)
        {
            if (spring == _hair || spring == _linked)
                _samples.Add(new Sample { Spring = spring, Phase = phase, Delta = delta });
        }

        private void AssertCount(DynamicBone spring, string phase, int expected)
        {
            Assert.That(_samples.Count(s => s.Spring == spring && s.Phase == phase), Is.EqualTo(expected),
                spring.name + " " + phase);
        }

        private static void AssertVector(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(0.00001f));
        }

        private static void AssertRebased(DynamicBone spring, Vector3[] destination)
        {
            for (int i = 0; i < destination.Length; i++)
            {
                AssertVector(spring.Particles[i].m_Position, destination[i]);
                AssertVector(spring.Particles[i].m_PrevPosition, destination[i]);
                Assert.That(spring.Particles[i].m_isCollide, Is.False);
            }
            Assert.That(Field<float>(spring, "m_Time"), Is.Zero);
            Assert.That(Field<Vector3>(spring, "m_ObjectMove"), Is.EqualTo(Vector3.zero));
            AssertVector(Field<Vector3>(spring, "m_ObjectPrevPosition"), spring.transform.position);
        }

        private static void SeedHistory(DynamicBone spring)
        {
            spring.Particles[1].m_PrevPosition -= new Vector3(0.06f, 0.02f, -0.04f);
            spring.Particles[1].m_isCollide = true;
            SetField(spring, "m_Time", 0.011f);
            SetField(spring, "m_ObjectMove", new Vector3(0.3f, 0.1f, -0.2f));
            SetField(spring, "m_ObjectPrevPosition", new Vector3(-2, 1, 3));
        }

        private static T Field<T>(DynamicBone spring, string name)
        {
            return (T)typeof(DynamicBone).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(spring);
        }

        private static void SetField(DynamicBone spring, string name, object value)
        {
            typeof(DynamicBone).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(spring, value);
        }

        private sealed class History
        {
            private readonly List<DynamicBone.Particle> _list;
            private readonly DynamicBone.Particle[] _particles;
            private readonly Vector3[] _positions, _previous;
            private readonly bool[] _collisions;
            private readonly float _time;
            private readonly Vector3 _move, _objectPrevious;

            public History(DynamicBone spring)
            {
                _list = spring.Particles;
                _particles = _list.ToArray();
                _positions = _particles.Select(p => p.m_Position).ToArray();
                _previous = _particles.Select(p => p.m_PrevPosition).ToArray();
                _collisions = _particles.Select(p => p.m_isCollide).ToArray();
                _time = Field<float>(spring, "m_Time");
                _move = Field<Vector3>(spring, "m_ObjectMove");
                _objectPrevious = Field<Vector3>(spring, "m_ObjectPrevPosition");
            }

            public void AssertUnchanged(DynamicBone spring)
            {
                Assert.That(spring.Particles, Is.SameAs(_list));
                Assert.That(spring.Particles.Count, Is.EqualTo(_particles.Length));
                for (int i = 0; i < _particles.Length; i++)
                {
                    Assert.That(spring.Particles[i], Is.SameAs(_particles[i]));
                    Assert.That(_particles[i].m_Position, Is.EqualTo(_positions[i]));
                    Assert.That(_particles[i].m_PrevPosition, Is.EqualTo(_previous[i]));
                    Assert.That(_particles[i].m_isCollide, Is.EqualTo(_collisions[i]));
                }
                Assert.That(Field<float>(spring, "m_Time"), Is.EqualTo(_time));
                Assert.That(Field<Vector3>(spring, "m_ObjectMove"), Is.EqualTo(_move));
                Assert.That(Field<Vector3>(spring, "m_ObjectPrevPosition"), Is.EqualTo(_objectPrevious));
            }
        }
    }
}
