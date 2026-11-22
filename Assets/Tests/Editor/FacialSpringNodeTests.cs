using System.Collections.Generic;
using System.Reflection;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class FacialSpringNodeTests
    {
        private sealed class Node : ISpringRestPoseNode
        {
            public Transform Transform { get; set; }
            public Vector3 RestLocalPosition { get; set; }
            public Quaternion RestLocalRotation { get; set; }
            public Vector3 RestLocalScale { get; set; }
            public Vector3 Position, PreviousPosition;
        }

        [TestCase(true)]
        [TestCase(false)]
        public void NativeNodeRestWritesPreserveHistoryAndLegacyParticleBinding(bool physics)
        {
            var root = new GameObject("Stable facial native node");
            var face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            try
            {
                var character = root.AddComponent<UmaContainerCharacter>();
                character.EnablePhysics = physics;
                face.Container = character;
                var ear = new GameObject("Native ear").transform;
                ear.SetParent(root.transform, false);
                ear.localPosition = Vector3.left;
                var node = new Node { Transform = ear, RestLocalPosition = Vector3.down,
                    RestLocalRotation = Quaternion.identity, RestLocalScale = Vector3.one,
                    Position = new Vector3(9, 8, 7), PreviousPosition = new Vector3(6, 5, 4) };
                var legacy = new DynamicBone.Particle { m_Transform = ear,
                    m_InitLocalPosition = new Vector3(3, 2, 1), m_InitLocalRotation = Quaternion.identity };
                var binding = new TrsArray { isPhysics = true, physicsParticle = legacy,
                    springRestPoseNode = node, transform = ear, _position = Vector3.up * 2,
                    _rotation = Vector3.zero, _scale = Vector3.one };
                var bindings = new List<TrsArray> { binding };
                face.FacialReset(bindings);
                face.ApplyRotation();
                typeof(FaceDrivenKeyTarget).GetMethod("ApplySpringRestPose", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(face, null);
                Assert.That(binding.SpringRestPoseNode, Is.SameAs(node));
                Assert.That(binding.physicsParticle, Is.SameAs(legacy));
                Assert.That(legacy.m_InitLocalPosition, Is.EqualTo(new Vector3(3, 2, 1)));
                Assert.That(node.Position, Is.EqualTo(new Vector3(9, 8, 7)));
                Assert.That(node.PreviousPosition, Is.EqualTo(new Vector3(6, 5, 4)));
                Assert.That(node.RestLocalPosition, Is.EqualTo(physics ? Vector3.up * 2 : Vector3.down));
                Assert.That(ear.localPosition, Is.EqualTo(Vector3.up * 2));
                binding.springRestPoseNode = null;
                Assert.That(binding.SpringRestPoseNode, Is.SameAs(legacy));
            }
            finally { Object.DestroyImmediate(face); Object.DestroyImmediate(root); }
        }

        [Test]
        public void NativeMorphUpdatesBoundRestPoseWithoutAdvancingSimulation()
        {
            var root = new GameObject("Native morph rest sample");
            var face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            try
            {
                var character = root.AddComponent<UmaContainerCharacter>();
                face.Container = character;
                var ear = new GameObject("Ear").transform;
                ear.SetParent(root.transform, false);
                var node = new Node { Transform = ear, RestLocalScale = Vector3.one,
                    Position = Vector3.one * 7, PreviousPosition = Vector3.one * 5 };
                var basis = new TrsArray { isPhysics = true, springRestPoseNode = node,
                    transform = ear, _position = Vector3.right, _rotation = Vector3.zero };
                face.FacialReset(new List<TrsArray> { basis });
                var delta = new TrsArray { isPhysics = true, springRestPoseNode = node,
                    transform = ear, _position = Vector3.up * 4, _rotation = Vector3.zero };
                var morph = new FacialMorph { weight = .25f, trsArray = new List<TrsArray> { delta } };
                typeof(FaceDrivenKeyTarget).GetMethod("ProcessMorph", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(face, new object[] { morph });
                Assert.That(node.RestLocalPosition, Is.EqualTo(Vector3.right + Vector3.up));
                Assert.That(node.Position, Is.EqualTo(Vector3.one * 7));
                Assert.That(node.PreviousPosition, Is.EqualTo(Vector3.one * 5));
                Assert.That(ear.localPosition, Is.EqualTo(Vector3.zero), "Gather/publish still owns actual spring pose.");
            }
            finally { Object.DestroyImmediate(face); Object.DestroyImmediate(root); }
        }
    }
}
