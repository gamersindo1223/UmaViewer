using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GachaFacialMetadataTests
{
    [Test]
    public void ActiveMouthArrayIgnoresCountAndRemovesUnlistedPoseWithoutNormalizing()
    {
        using (var f = new Fixture())
        {
            // Synthetic reproduction of the measured driven_10_face active IDs at
            // local 9.499999s: stale locators remain posed but are not animation inputs.
            var first = f.Mouth(40, -.01f);
            var second = f.Mouth(48, -.003f);
            var third = f.Mouth(54, -.008f);
            var stale = f.Mouth(36, -.01f);
            var absent = f.Mouth(9, -.01f); absent.locator = null; absent.weight = 1;
            f.Animation.animationFaceType[4] = new FaceTypeSet { faceType = new[] { 40, 48, 54 }, count = 0 };
            f.Face.ProcessLocator(f.Animation);
            Assert.That(first.weight, Is.EqualTo(1).Within(.000001f));
            Assert.That(second.weight, Is.EqualTo(.3f).Within(.000001f));
            Assert.That(third.weight, Is.EqualTo(.8f).Within(.000001f));
            Assert.That(stale.weight, Is.Zero);
            Assert.That(absent.weight, Is.Zero);
            Assert.That(f.MouthBone.localPosition.x, Is.EqualTo(2.1f).Within(.000001f), "Weights are not normalized.");

            f.Animation.animationFaceType[4].faceType = new[] { 48 };
            f.Face.ProcessLocator(f.Animation);
            Assert.That(first.weight, Is.Zero);
            Assert.That(third.weight, Is.Zero);
            Assert.That(f.MouthBone.localPosition.x, Is.EqualTo(.3f).Within(.000001f), "Base pose resets between samples.");
        }
    }

    [Test]
    public void GachaRejectsNegativeWeightsButDoesNotChangeParameterlessMouthBehavior()
    {
        using (var f = new Fixture())
        {
            var mouth = f.Mouth(1, .01f);
            var overOne = f.Mouth(2, -.015f);
            f.Animation.animationFaceType[4].faceType = new[] { 1, 2 };
            f.Face.ProcessLocator(f.Animation);
            Assert.That(mouth.weight, Is.Zero);
            Assert.That(overOne.weight, Is.EqualTo(1.5f).Within(.000001f));
            f.Face.ProcessLocator();
            Assert.That(mouth.weight, Is.EqualTo(1f), "Legacy/manual path keeps its existing abs convention.");
        }
    }

    [Test]
    public void EyeAndBrowSlotsAreRightThenLeftAndRangesAndEarsStaySeparate()
    {
        using (var f = new Fixture())
        {
            var eyeR = f.Morph(5, false, -.002f); var eyeL = f.Morph(6, true, -.003f);
            var wrongEye = f.Morph(5, true, -.008f);
            f.Face.EyeMorphs.AddRange(new[] { eyeR, eyeL, wrongEye });
            var browR = f.Morph(7, false, -.004f); var browL = f.Morph(8, true, -.005f);
            var wrongBrow = f.Morph(8, false, -.008f);
            f.Face.EyeBrowMorphs.AddRange(new[] { browR, browL, wrongBrow });
            var ear = f.Morph(2, false, -.006f); f.Face.EarMorphs.Add(ear);
            for (int i = 0; i < 4; i++) f.Animation.animationFaceType[i].faceType = new[] { i + 5 };
            f.Face.EyeballCtrl_L_Locator.localPosition = new Vector3(.001f, .002f, 0);
            f.Face.EyeballCtrl_R_Locator.localPosition = new Vector3(.003f, .004f, 0);
            f.Face.EyeballCtrl_All_Locator.localPosition = new Vector3(.005f, .006f, 0);
            f.Face.ProcessLocator(f.Animation);
            Assert.That(eyeR.weight, Is.EqualTo(.2f).Within(.000001f));
            Assert.That(eyeL.weight, Is.EqualTo(.3f).Within(.000001f));
            Assert.That(browR.weight, Is.EqualTo(.4f).Within(.000001f));
            Assert.That(browL.weight, Is.EqualTo(.5f).Within(.000001f));
            Assert.That(wrongEye.weight, Is.Zero); Assert.That(wrongBrow.weight, Is.Zero);
            Assert.That(ear.weight, Is.EqualTo(.6f).Within(.000001f));
            Assert.That(f.Face.LeftEyeXrange.weight, Is.EqualTo(.6f).Within(.000001f));
            Assert.That(f.Face.RightEyeXrange.weight, Is.EqualTo(.8f).Within(.000001f));
            Assert.That(f.Face.LeftEyeYrange.weight, Is.EqualTo(.8f).Within(.000001f));
            Assert.That(f.Face.RightEyeYrange.weight, Is.EqualTo(-1f).Within(.000001f));
        }
    }

    [Test]
    public void MissingAnimationOrGroupNeverReusesOldExpressionWeights()
    {
        using (var f = new Fixture())
        {
            var mouth = f.Mouth(1, -.01f); mouth.weight = 1;
            f.Face.ProcessLocator((DrivenKeyAnimation)null);
            Assert.That(mouth.weight, Is.Zero);
            f.Animation.animationFaceType = Array.Empty<FaceTypeSet>(); mouth.weight = 1;
            f.Face.ProcessLocator(f.Animation);
            Assert.That(mouth.weight, Is.Zero);
        }
    }

    sealed class Fixture : IDisposable
    {
        readonly GameObject root;
        public readonly FaceDrivenKeyTarget Face;
        public readonly DrivenKeyAnimation Animation;
        public readonly Transform MouthBone;
        public Fixture()
        {
            root = new GameObject("Synthetic gacha facial rig"); root.SetActive(false);
            Face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            Face.Container = root.AddComponent<UmaContainerCharacter>(); Face.Container.EnablePhysics = false;
            foreach (var name in new[] { "BaseLEarMorph", "BaseREarMorph", "BaseLEyeBrowMorph", "BaseREyeBrowMorph", "BaseLEyeMorph", "BaseREyeMorph" })
                SetBase(name, new FacialMorph { trsArray = new List<TrsArray>() });
            MouthBone = Node("mouth bone");
            SetBase("BaseMouthMorph", new FacialMorph { trsArray = new List<TrsArray>
                { new TrsArray { transform = MouthBone, _scale = Vector3.one } } });
            Face.LeftEyeXrange = Morph(20, true, -.09f); Face.RightEyeXrange = Morph(20, false, -.09f);
            Face.LeftEyeYrange = Morph(21, true, -.09f); Face.RightEyeYrange = Morph(21, false, -.09f);
            Face.EyeMorphs.AddRange(new[] { Face.LeftEyeXrange, Face.RightEyeXrange, Face.LeftEyeYrange, Face.RightEyeYrange });
            Face.EyeballCtrl_L_Locator = Node("left eye locator"); Face.EyeballCtrl_R_Locator = Node("right eye locator");
            Face.EyeballCtrl_All_Locator = Node("all eyes locator");
            Animation = ScriptableObject.CreateInstance<DrivenKeyAnimation>();
            Animation.animationFaceType = new FaceTypeSet[5];
            for (int i = 0; i < 5; i++) Animation.animationFaceType[i] = new FaceTypeSet { faceType = Array.Empty<int>() };
        }
        void SetBase(string name, FacialMorph morph)
            => typeof(FaceDrivenKeyTarget).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(Face, morph);
        Transform Node(string name)
        {
            var node = new GameObject(name).transform; node.SetParent(root.transform, false); return node;
        }
        public FacialMorph Morph(int index, bool left, float x)
        {
            var locator = Node("locator " + index); locator.localPosition = new Vector3(x, 0, 0);
            return new FacialMorph { index = index, direction = left, locator = locator, trsArray = new List<TrsArray>() };
        }
        public FacialMorph Mouth(int index, float x)
        {
            var morph = Morph(index, false, x);
            morph.trsArray.Add(new TrsArray { transform = MouthBone, _position = Vector3.right });
            Face.MouthMorphs.Add(morph); return morph;
        }
        public void Dispose() { Object.DestroyImmediate(Face); Object.DestroyImmediate(Animation); Object.DestroyImmediate(root); }
    }
}
