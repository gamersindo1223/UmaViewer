using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaPositionSamplerTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<GachaPositionSampler> samplers = new List<GachaPositionSampler>();
        GameObject New(string name)
        {
            var go = new GameObject(name); objects.Add(go); return go;
        }
        GachaPositionSampler Sampler(Transform owner)
        {
            var value = new GachaPositionSampler(owner); samplers.Add(value); return value;
        }
        AnimationClip Clip(Vector3 from, Vector3 to)
        {
            var clip = new AnimationClip { name = "Synthetic locator motion" }; objects.Add(clip);
            string[] names = { "x", "y", "z" };
            for (int i = 0; i < 3; i++)
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition." + names[i]),
                    AnimationCurve.Linear(0, from[i], 2, to[i]));
            var rotation = Quaternion.Euler(0, 30, 0);
            string[] components = { "x", "y", "z", "w" };
            for (int i = 0; i < 4; i++)
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalRotation." + components[i]),
                    AnimationCurve.Constant(0, 2, rotation[i]));
            clip.EnsureQuaternionContinuity(); return clip;
        }
        [TearDown]
        public void Cleanup()
        {
            foreach (var sampler in samplers) sampler.Dispose();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            samplers.Clear(); objects.Clear();
        }
        [Test]
        public void HiddenModelDoesNotStopItsIndependentCameraLocator()
        {
            var owner = New("Session");
            var hidden = New("Hidden camera target"); hidden.SetActive(false);
            var locator = Sampler(owner.transform);
            var key = new TimelineKeyCharacterMotionData { _frame = 30, _positionClip = Clip(new Vector3(0, 10, 1), new Vector3(2, 20, 3)), _playSpeed = 1 };
            locator.Sample(key, 2);
            Assert.That(Vector3.Distance(locator.Locator.localPosition, new Vector3(1, 15, 2)), Is.LessThan(.0001f));
            Assert.That(hidden.activeSelf, Is.False);
            Assert.That(locator.Locator.gameObject.activeInHierarchy, Is.True);
            locator.Sample(key, 1.5f);
            Assert.That(Vector3.Distance(locator.Locator.localPosition, new Vector3(.5f, 12.5f, 1.5f)), Is.LessThan(.0001f));
        }
        [Test]
        public void BoundPositionOverridesModelPoseAndAddsWorldOffsetWithoutScalingOrRotatingIt()
        {
            var owner = New("Session"); owner.transform.position = new Vector3(3, 4, 5);
            owner.transform.rotation = Quaternion.Euler(0, 40, 0);
            var model = New("Model"); model.transform.localScale = Vector3.one * .7f;
            var sampler = Sampler(owner.transform);
            var key = new TimelineKeyCharacterMotionData { _positionClip = Clip(new Vector3(1, 18, 2), new Vector3(1, 18, 2)), _playSpeed = 1 };
            sampler.Sample(key, .5f);
            var offset = new Vector3(8, 0, -3);
            model.transform.position = new Vector3(-200, -100, 50);
            Assert.That(sampler.ApplyTo(model.transform, offset), Is.True);
            Assert.That(Vector3.Distance(model.transform.position, sampler.Locator.position + offset), Is.LessThan(.0001f));
            Assert.That(Quaternion.Angle(model.transform.rotation, sampler.Locator.rotation), Is.LessThan(.01f));
            Assert.That(model.transform.localScale, Is.EqualTo(Vector3.one * .7f));
            Assert.That(sampler.Locator.localPosition.y, Is.EqualTo(18).Within(.0001f));
        }
        [Test]
        public void MissingClipUnbindsAndResetDoesNotMoveModel()
        {
            var sampler = Sampler(New("Session").transform); var model = New("Model");
            sampler.Sample(new TimelineKeyCharacterMotionData { _positionClip = Clip(Vector3.one, Vector3.one * 2), _playSpeed = 1 }, .5f);
            Assert.That(sampler.HasClip, Is.True);
            sampler.Sample(new TimelineKeyCharacterMotionData(), 1);
            Assert.That(sampler.HasClip, Is.False);
            model.transform.position = new Vector3(7, 8, 9);
            Assert.That(sampler.ApplyTo(model.transform, Vector3.zero), Is.False);
            Assert.That(model.transform.position, Is.EqualTo(new Vector3(7, 8, 9)));
            sampler.Reset(); sampler.Reset();
            Assert.That(sampler.Locator.localPosition, Is.EqualTo(Vector3.zero));
        }
        [Test]
        public void PositionClockUsesItsAuthoredHeadAndSpeedOverrides()
        {
            var sampler = Sampler(New("Session").transform);
            var key = new TimelineKeyCharacterMotionData { _frame = 30, _positionClip = Clip(Vector3.zero, Vector3.one * 2),
                _motionHeadTime = 9, _playSpeed = 7, _positionClipHeadTime = new KeyFloat { _isValid = true, _value = .25f },
                _positionClipPlaySpeed = new KeyFloat { _isValid = true, _value = 2 } };
            sampler.Sample(key, 1.75f);
            Assert.That(Vector3.Distance(sampler.Locator.localPosition, Vector3.one), Is.LessThan(.0001f));
            var root = sampler.Locator.gameObject;
            sampler.Dispose(); sampler.Dispose();
            Assert.That(root == null, Is.True);
        }
    }
}
