using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class ModelExportStateTests
    {
        readonly List<Object> owned = new List<Object>();
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        Transform Child(Transform parent, string name)
        {
            var node = Own(new GameObject(name)).transform;
            node.SetParent(parent, false);
            return node;
        }
        [TearDown]
        public void Cleanup()
        {
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        UmaContainerCharacter Model(out SkinnedMeshRenderer renderer, out Transform bone)
        {
            var root = Own(new GameObject("Export fixture"));
            var model = root.AddComponent<UmaContainerCharacter>();
            model.Position = Child(root.transform, "Position");
            bone = Child(model.Position, "Bone");
            model.CharaEntry = new CharaEntry { Id = 1001, Name = "Fixture", EnName = "Fixture" };
            var node = Child(model.Position, "M_Face");
            renderer = node.gameObject.AddComponent<SkinnedMeshRenderer>();
            var mesh = Own(new Mesh());
            mesh.vertices = new[] { Vector3.zero, Vector3.right, Vector3.up };
            mesh.normals = Enumerable.Repeat(Vector3.forward, 3).ToArray();
            mesh.tangents = Enumerable.Repeat(new Vector4(1, 0, 0, 1), 3).ToArray();
            mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.up };
            mesh.triangles = new[] { 0, 1, 2 };
            mesh.bindposes = new[] { bone.worldToLocalMatrix * node.localToWorldMatrix };
            mesh.boneWeights = Enumerable.Repeat(new BoneWeight { boneIndex0 = 0, weight0 = 1 }, 3).ToArray();
            mesh.AddBlendShapeFrame("authored", 100, Enumerable.Repeat(Vector3.forward * .1f, 3).ToArray(), new Vector3[3], new Vector3[3]);
            renderer.sharedMesh = mesh; renderer.bones = new[] { bone }; renderer.rootBone = bone;
            renderer.SetBlendShapeWeight(0, 23);
            renderer.sharedMaterial = Own(new Material(Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures")));
            model.EnablePhysics = true; model.EnableEyeTracking = true;
            return model;
        }
        static IDisposable Scope(UmaContainerCharacter model)
        {
            var type = typeof(ModelExporter).GetNestedType("CharacterExportState", BindingFlags.NonPublic);
            return (IDisposable)Activator.CreateInstance(type, new object[] { model });
        }

        [Test]
        public void ExportScopeRestoresPhysicsPoseMeshAndAuthoredBlendShapesOnFailure()
        {
            var model = Model(out var renderer, out var bone);
            var original = renderer.sharedMesh;
            bone.localPosition = new Vector3(.3f, .4f, .5f);
            bone.localRotation = Quaternion.Euler(12, 24, 36);
            var position = bone.localPosition; var rotation = bone.localRotation;
            Mesh clone = null;
            var failure = new InvalidOperationException("Injected output failure");
            Assert.That(Assert.Throws<InvalidOperationException>(() =>
            {
                using (Scope(model))
                {
                    clone = renderer.sharedMesh;
                    Assert.That(clone, Is.Not.SameAs(original));
                    Assert.That(model.EnablePhysics || model.EnableEyeTracking, Is.False);
                    bone.localPosition = Vector3.zero; bone.localRotation = Quaternion.identity;
                    clone.ClearBlendShapes();
                    throw failure;
                }
            }), Is.SameAs(failure));
            Assert.That(model.EnablePhysics && model.EnableEyeTracking, Is.True);
            Assert.That(renderer.sharedMesh, Is.SameAs(original));
            Assert.That(original.blendShapeCount, Is.EqualTo(1)); Assert.That(renderer.GetBlendShapeWeight(0), Is.EqualTo(23));
            Assert.That(bone.localPosition, Is.EqualTo(position)); Assert.That(bone.localRotation, Is.EqualTo(rotation));
            Assert.That(clone == null, Is.True);
        }

        [Test]
        public void FacialExportSampleDoesNotResetOtherMorphWeightsOrEffectProperties()
        {
            var model = Model(out var renderer, out var bone);
            var target = Own(ScriptableObject.CreateInstance<FaceDrivenKeyTarget>()); target.Container = model;
            var rest = new List<TrsArray> { new TrsArray { transform = bone, _position = Vector3.zero, _rotation = Vector3.zero, _scale = Vector3.one } };
            foreach (string name in new[] { "BaseLEarMorph", "BaseREarMorph", "BaseLEyeBrowMorph", "BaseREyeBrowMorph", "BaseLEyeMorph", "BaseREyeMorph", "BaseMouthMorph" })
                typeof(FaceDrivenKeyTarget).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(target, new FacialMorph { trsArray = rest });
            var morph = new FacialMorph { weight = .37f, trsArray = new List<TrsArray>
                { new TrsArray { transform = bone, _position = Vector3.right * .2f } } };
            var other = new FacialOtherMorph { weight = .61f, BindProperties = new List<BindProperty> { new BindProperty { Value = .43f, DefaultValue = 0 } } };
            target.OtherMorphs.Add(other);
            var overrideData = Own(ScriptableObject.CreateInstance<FaceOverrideData>()); model.FaceOverrideData = overrideData;
            bone.localPosition = new Vector3(.7f, .8f, .9f); var before = bone.localPosition;
            var destination = Own(new Mesh());
            var method = typeof(FaceDrivenKeyTarget).GetMethod("BakeExportMorph", BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(target, new object[] { renderer, morph, destination });
            Assert.That(destination.vertexCount, Is.EqualTo(3));
            Assert.That(bone.localPosition, Is.EqualTo(before));
            Assert.That(morph.weight, Is.EqualTo(.37f)); Assert.That(other.weight, Is.EqualTo(.61f));
            Assert.That(other.BindProperties[0].Value, Is.EqualTo(.43f));
            Assert.That(model.FaceOverrideData, Is.SameAs(overrideData)); Assert.That(model.EnablePhysics, Is.True);
        }
    }
}
