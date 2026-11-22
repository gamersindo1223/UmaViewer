using System;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class RendererMaterialLeaseTests
    {
        private GameObject _root;
        private Renderer _renderer;
        private Material _first, _second;
        private RendererMaterialLease _lease, _borrower;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Material lease fixture");
            _renderer = _root.AddComponent<MeshRenderer>();
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures");
            Assert.That(shader, Is.Not.Null);
            _first = new Material(shader) { name = "Authored first" };
            _second = new Material(shader) { name = "Authored second" };
            _renderer.sharedMaterials = new[] { _first, _second };
        }

        [TearDown]
        public void TearDown()
        {
            _borrower?.Dispose(); _lease?.Dispose();
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_first);
            Object.DestroyImmediate(_second);
        }

        [Test]
        public void ExplicitEditModeCloneLeavesSourceAndOtherSlotsUntouched()
        {
            _lease = RendererMaterialLease.Acquire(_renderer, 1);
            Assert.That(_lease.IsFirstLease, Is.True);
            Assert.That(_lease.IsAlive, Is.True);
            Assert.That(_lease.Material, Is.Not.SameAs(_second));
            Assert.That(_renderer.sharedMaterials[0], Is.SameAs(_first));
            Assert.That(_renderer.sharedMaterials[1], Is.SameAs(_lease.Material));
            _lease.Material.renderQueue = 3072;
            Assert.That(_second.renderQueue, Is.Not.EqualTo(3072));
            var owned = _lease.Material;
            _lease.Dispose(); _lease.Dispose();
            Assert.That(_renderer.sharedMaterials[1], Is.SameAs(_second));
            Assert.That(owned == null, Is.True);
            Assert.That(_lease.IsAlive, Is.False);
        }

        [Test]
        public void SharedSlotSurvivesUntilLastBorrowerReleases()
        {
            _lease = RendererMaterialLease.Acquire(_renderer, 0);
            _borrower = RendererMaterialLease.Acquire(_renderer, 0, _first);
            Assert.That(_borrower.IsFirstLease, Is.False);
            Assert.That(_borrower.Material, Is.SameAs(_lease.Material));
            Assert.That(RendererMaterialLease.TryGetMaterial(_renderer, 0, out var owned), Is.True);
            _lease.Dispose();
            Assert.That(_renderer.sharedMaterial, Is.SameAs(owned));
            Assert.That(_borrower.IsAlive, Is.True);
            _borrower.Dispose();
            Assert.That(_renderer.sharedMaterial, Is.SameAs(_first));
            Assert.That(RendererMaterialLease.TryGetMaterial(_renderer, 0, out _), Is.False);
            using (var replacement = RendererMaterialLease.Acquire(_renderer, 0))
                Assert.That(replacement.IsFirstLease, Is.True);
        }

        [Test]
        public void DifferentTemplateCannotResetExistingOwnedProperties()
        {
            _lease = RendererMaterialLease.Acquire(_renderer, 0);
            _lease.Material.renderQueue = 3041;
            Assert.Throws<InvalidOperationException>(() => RendererMaterialLease.Acquire(_renderer, 0, _second));
            Assert.That(_lease.IsAlive, Is.True);
            Assert.That(_lease.Material.renderQueue, Is.EqualTo(3041));
        }

        [Test]
        public void ForeignReplacementSurvivesReleaseAndPreventsStaleReacquisition()
        {
            _lease = RendererMaterialLease.Acquire(_renderer, 0);
            var owned = _lease.Material;
            _renderer.sharedMaterials = new[] { _second, _first };
            Assert.That(_lease.IsAlive, Is.False);
            Assert.That(RendererMaterialLease.TryGetMaterial(_renderer, 0, out _), Is.False);
            Assert.Throws<InvalidOperationException>(() => RendererMaterialLease.Acquire(_renderer, 0));
            _lease.Dispose();
            Assert.That(_renderer.sharedMaterial, Is.SameAs(_second));
            Assert.That(_renderer.sharedMaterials[1], Is.SameAs(_first));
            Assert.That(owned == null, Is.True);
            using (var fresh = RendererMaterialLease.Acquire(_renderer, 0))
                Assert.That(fresh.IsAlive, Is.True);
            Assert.That(_renderer.sharedMaterial, Is.SameAs(_second));
        }

        [Test]
        public void DestroyedRendererDoesNotRetainSharedClone()
        {
            _lease = RendererMaterialLease.Acquire(_renderer, 0);
            var owned = _lease.Material;
            Object.DestroyImmediate(_root);
            Assert.That(_lease.IsAlive, Is.False);
            Assert.DoesNotThrow(() => _lease.Dispose());
            Assert.That(owned == null, Is.True);
        }

        [TestCase(-1)]
        [TestCase(2)]
        public void InvalidSlotDoesNotChangeMaterials(int slot)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RendererMaterialLease.Acquire(_renderer, slot));
            Assert.That(_renderer.sharedMaterials, Is.EqualTo(new[] { _first, _second }));
        }
    }
}
