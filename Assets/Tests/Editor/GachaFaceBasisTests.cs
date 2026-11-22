using System;
using System.Collections.Generic;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GachaFaceBasisTests
{
    [Test]
    public void AuthoredValuesAreReadWithoutMissingSentinelOrDuplicateFallback()
    {
        using (var f = new Fixture())
        {
            Assert.That(GachaFaceBasis.TryReadHeadOffsets(f.Holder, out var values), Is.True);
            Assert.That(values.CenterY, Is.EqualTo(.7f)); Assert.That(values.CenterZ, Is.EqualTo(-.2f));
            Assert.That(values.TubeZ, Is.EqualTo(.09f));
            f.Holder._assetTableValue.list.RemoveAt(2);
            Assert.That(GachaFaceBasis.TryReadHeadOffsets(f.Holder, out _), Is.False);
            f.Holder._assetTableValue.list.Add(new StringValuePair { Key = "head_tube_center_offset_z", Value = -1 });
            Assert.That(GachaFaceBasis.TryReadHeadOffsets(f.Holder, out values), Is.True, "Authored -1 is not confused with a lookup miss.");
            Assert.That(values.TubeZ, Is.EqualTo(-1));
            f.Holder._assetTableValue.list.Add(new StringValuePair { Key = "head_center_offset_y", Value = 2 });
            Assert.That(GachaFaceBasis.TryReadHeadOffsets(f.Holder, out _), Is.False);
        }
    }

    [Test]
    public void FaceAndEyeUseTubeCenterAndFinalHeadMatrixAfterMotion()
    {
        using (var f = new Fixture())
        using (var basis = new GachaFaceBasis(f.Character))
        {
            f.Head.SetPositionAndRotation(new Vector3(2, 3, 4), Quaternion.Euler(10, 30, 5));
            f.Head.localScale = Vector3.one * .995f;
            basis.Publish();
            var expected = f.Head.position + f.Head.forward * .09f;
            foreach (var renderer in new[] { f.Face, f.Eye })
            {
                var block = f.Block(renderer);
                AssertVector(block.GetVector("_FaceCenterPos"), expected);
                AssertVector(block.GetVector("_FaceUp"), f.Head.up);
                AssertVector(block.GetVector("_FaceForward"), f.Head.forward);
                Assert.That(block.GetVector("_FaceCenterPos").w, Is.Zero);
            }
            Assert.That(f.Block(f.Face).GetMatrix("_faceShadowHeadMat"), Is.EqualTo(f.Head.worldToLocalMatrix));
            Assert.That(f.Block(f.Face).GetMatrix("_faceShadowHeadMat"), Is.Not.EqualTo(f.Shade.worldToLocalMatrix));
            Assert.That(f.Block(f.Face).GetFloat("_faceShadowLength"), Is.EqualTo(.04f).Within(.000001f));
            Assert.That(f.Block(f.Face).GetFloat("_faceShadowEndY"), Is.EqualTo(.26f).Within(.000001f));
            basis.Publish(2, false);
            AssertVector(f.Block(f.Eye).GetVector("_FaceCenterPos"), expected);
            basis.Publish(2, true);
            AssertVector(f.Block(f.Eye).GetVector("_FaceCenterPos"), f.Head.position + f.Head.forward * .18f);
        }
    }

    [Test]
    public void PublicationMergesLiveSlotValuesAndDisposeRestoresOriginalBlocks()
    {
        using (var f = new Fixture())
        {
            var original = new MaterialPropertyBlock(); original.SetFloat("_CylinderBlend", .42f); f.Face.SetPropertyBlock(original, 0);
            var wide = new MaterialPropertyBlock(); wide.SetFloat("_EyePupliScale", .6f); f.Eye.SetPropertyBlock(wide);
            var arrays = new[] { new Vector4(1, 2, 3, 4), new Vector4(5, 6, 7, 8) };
            using (var basis = new GachaFaceBasis(f.Character))
            {
                basis.Publish();
                var current = f.Block(f.Eye); current.SetVectorArray("_MainParam", arrays); current.SetFloat("_CylinderBlend", 0);
                f.Eye.SetPropertyBlock(current, 0);
                basis.Publish();
                Assert.That(f.Block(f.Eye).GetVectorArray("_MainParam"), Is.EqualTo(arrays));
                Assert.That(f.Block(f.Eye).GetFloat("_CylinderBlend"), Is.Zero);
                Assert.That(f.Block(f.Eye).GetFloat("_EyePupliScale"), Is.EqualTo(.6f));
                Assert.That(f.Block(f.Face).GetFloat("_CylinderBlend"), Is.EqualTo(.42f));
            }
            Assert.That(f.Block(f.Face).GetFloat("_CylinderBlend"), Is.EqualTo(.42f));
            Assert.That(f.Block(f.Face).HasVector("_FaceUp"), Is.False);
            Assert.That(f.Block(f.Eye).isEmpty, Is.True);
            f.Eye.GetPropertyBlock(wide); Assert.That(wide.GetFloat("_EyePupliScale"), Is.EqualTo(.6f));
        }
    }

    [Test]
    public void ConstructorDefersTransientDuplicateHeadWithoutWarning()
    {
        using (var f = new Fixture())
        {
            var warnings = new List<string>();
            var duplicate = new GameObject("Head"); duplicate.transform.SetParent(f.Character.Position, false);
            using (var basis = new GachaFaceBasis(f.Character, warnings.Add))
            {
                Assert.That(basis.IsAvailable, Is.False);
                Assert.That(warnings, Is.Empty, "Construction must not report a pending MergeModel Destroy as a permanent failure.");
                Object.DestroyImmediate(duplicate);
                basis.Publish();
                Assert.That(basis.IsAvailable, Is.True);
                Assert.That(basis.HeadTransform, Is.SameAs(f.Head));
                Assert.That(warnings, Is.Empty);
                AssertVector(f.Block(f.Eye).GetVector("_FaceCenterPos"), f.Head.position + f.Head.forward * .09f);
            }
        }
    }

    [Test]
    public void FailedPublishRetriesAfterDuplicateRemovalAndKeepsConstructorSnapshots()
    {
        using (var f = new Fixture())
        {
            var warnings = new List<string>();
            var original = new MaterialPropertyBlock(); original.SetFloat("_CylinderBlend", .42f);
            f.Face.SetPropertyBlock(original, 0);
            var duplicate = new GameObject("Head"); duplicate.transform.SetParent(f.Character.Position, false);
            using (var basis = new GachaFaceBasis(f.Character, warnings.Add))
            {
                // Another owner publishes before the final Head becomes unique.
                var pending = f.Block(f.Face); pending.SetFloat("_CylinderBlend", .81f); f.Face.SetPropertyBlock(pending, 0);
                basis.Publish(); basis.Publish();
                Assert.That(basis.IsAvailable, Is.False);
                Assert.That(warnings.Count, Is.EqualTo(1));
                Assert.That(f.Block(f.Face).GetFloat("_CylinderBlend"), Is.EqualTo(.81f));
                Assert.That(f.Block(f.Face).HasVector("_FaceUp"), Is.False);
                Object.DestroyImmediate(duplicate);
                basis.Publish();
                Assert.That(basis.IsAvailable, Is.True);
                Assert.That(basis.HeadTransform, Is.SameAs(f.Head));
                Assert.That(warnings.Count, Is.EqualTo(1));
                Assert.That(f.Block(f.Face).GetFloat("_CylinderBlend"), Is.EqualTo(.81f));
                Assert.That(f.Block(f.Face).GetMatrix("_faceShadowHeadMat"), Is.EqualTo(f.Head.worldToLocalMatrix));
                Assert.That(f.Block(f.Face).GetFloat("_faceShadowLength"), Is.EqualTo(.04f).Within(.000001f));
            }
            Assert.That(f.Block(f.Face).GetFloat("_CylinderBlend"), Is.EqualTo(.42f), "Restoration snapshot predates lazy binding.");
            Assert.That(f.Block(f.Face).HasVector("_FaceUp"), Is.False);
        }
    }

    [Test]
    public void AmbiguousFinalHeadOrMissingOffsetsWarnAndDoNotSubstitute()
    {
        using (var f = new Fixture())
        {
            var warnings = new List<string>();
            var duplicate = new GameObject("Head"); duplicate.transform.SetParent(f.Character.Position, false);
            using (var basis = new GachaFaceBasis(f.Character, warnings.Add))
            { Assert.That(basis.IsAvailable, Is.False); basis.Publish(); }
            Assert.That(warnings.Count, Is.EqualTo(1)); Assert.That(f.Block(f.Face).isEmpty, Is.True);
            Object.DestroyImmediate(duplicate);
            warnings.Clear(); f.Holder._assetTableValue.list.Clear();
            using (var basis = new GachaFaceBasis(f.Character, warnings.Add)) Assert.That(basis.IsAvailable, Is.False);
            Assert.That(warnings.Count, Is.EqualTo(1));
        }
    }

    static void AssertVector(Vector4 actual, Vector3 expected)
        => Assert.That(Vector3.Distance(actual, expected), Is.LessThan(.000001f));

    sealed class Fixture : IDisposable
    {
        readonly GameObject root;
        readonly Material faceMaterial, eyeMaterial;
        readonly Shader savedEye;
        public readonly UmaContainerCharacter Character;
        public readonly AssetHolder Holder;
        public readonly Transform Head, Shade;
        public readonly Renderer Face, Eye;
        public Fixture()
        {
            root = new GameObject("Synthetic face basis actor"); root.SetActive(false);
            Character = root.AddComponent<UmaContainerCharacter>();
            Character.Position = Node("Position", root.transform);
            Head = Node("Head", Character.Position); Character.HeadBone = Head.gameObject;
            Shade = Node("Head_shade_start", Head); Shade.localPosition = new Vector3(0, .3f, 0); Shade.localScale = new Vector3(1, 4, 1);
            Character.Head = Node("Loaded head holder", root.transform).gameObject;
            Holder = Character.Head.AddComponent<AssetHolder>();
            Holder._assetTableValue = new AssetTableValue { list = new List<StringValuePair>
            {
                new StringValuePair { Key = "head_center_offset_y", Value = .7f },
                new StringValuePair { Key = "head_center_offset_z", Value = -.2f },
                new StringValuePair { Key = "head_tube_center_offset_z", Value = .09f }
            } };
            var faceShader = Shader.Find("Gallop/3D/Chara/ToonFace/FidelityTest");
            var eyeShader = Shader.Find("Hidden/UmaViewer/BgColor2BindingTest");
            Assert.That(faceShader, Is.Not.Null); Assert.That(eyeShader, Is.Not.Null);
            savedEye = UmaAssetManager.EyeShader; UmaAssetManager.EyeShader = eyeShader;
            faceMaterial = new Material(faceShader); eyeMaterial = new Material(eyeShader);
            Face = Node("face", root.transform).gameObject.AddComponent<MeshRenderer>(); Face.sharedMaterial = faceMaterial;
            Eye = Node("eye", root.transform).gameObject.AddComponent<MeshRenderer>(); Eye.sharedMaterial = eyeMaterial;
        }
        static Transform Node(string name, Transform parent)
        { var t = new GameObject(name).transform; t.SetParent(parent, false); return t; }
        public MaterialPropertyBlock Block(Renderer renderer)
        { var block = new MaterialPropertyBlock(); renderer.GetPropertyBlock(block, 0); return block; }
        public void Dispose()
        {
            UmaAssetManager.EyeShader = savedEye;
            Object.DestroyImmediate(root); Object.DestroyImmediate(faceMaterial); Object.DestroyImmediate(eyeMaterial);
        }
    }
}
