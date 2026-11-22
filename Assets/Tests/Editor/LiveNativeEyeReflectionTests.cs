using System;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeEyeReflectionTests
    {
        [TestCase(64, 64, 0f, 0f, 1f, 1f)]
        [TestCase(256, 128, .25f, 0f, .5f, 1f)]
        [TestCase(128, 256, 0f, .25f, 1f, .5f)]
        public void PackedTextureCropKeepsNativeOffsetThenScaleOrdering(int width, int height, float x, float y, float z, float w)
            => Assert.That(LiveNativeEyeReflection.PackedUv(width, height), Is.EqualTo(new Vector4(x, y, z, w)));
        [TestCase(1, 64)] [TestCase(4, 256)] [TestCase(99, 1024)]
        public void AuthoredSizeRateUsesNativeClamp(int rate, int expected)
            => Assert.That(LiveNativeEyeReflection.TextureSize(rate), Is.EqualTo(expected));
        [Test] public void EyePositionParametersInterpolateButDiscreteContextHoldsCurrent()
        {
            var first = new LiveTimelineKeyEyeCameraPositionData { frame = 0, IsEnabled = true, Power = .25f, Roll = 350,
                Fov = 20, nearClip = .2f, farClip = 90, position = Vector3.zero, CullingMask = (LiveCameraCullingLayer)3 };
            var second = new LiveTimelineKeyEyeCameraPositionData { frame = 60, IsEnabled = false, Power = .75f, Roll = 10,
                Fov = 60, nearClip = 4, farClip = 1000, position = Vector3.one * 10, interpolateType = LiveCameraInterpolateType.Linear };
            var result = LiveNativeEyeCameraEvaluator.Position(first, second, 30, .25f, 29, 1,
                Vector3.zero, Quaternion.identity, key => key.position, layer => (int)layer + 100);
            Assert.That(result.WorldPosition, Is.EqualTo(Vector3.one * 2.5f), "Pose uses float time*60.");
            Assert.That(result.FieldOfView, Is.EqualTo(40)); Assert.That(result.Roll, Is.EqualTo(180));
            Assert.That(result.Power, Is.EqualTo(.5f)); Assert.That(result.Enabled, Is.True);
            Assert.That(result.NearClipPlane, Is.EqualTo(.2f)); Assert.That(result.FarClipPlane, Is.EqualTo(90));
            Assert.That(result.CullingMask, Is.EqualTo(103));
        }
        [Test] public void EyeLookAtAppliesContextRollAfterLookAtAndReturnsExplicitScale()
        {
            var key = new LiveTimelineKeyEyeCameraLookAtData { position = new Vector3(1, 2, 8) };
            var result = LiveNativeEyeCameraEvaluator.LookAt(key, null, 0, 0, -1, 1,
                Vector3.zero, Quaternion.identity, 17, (value, camera) => value.position, value => 1.25f);
            Assert.That(result.Target, Is.EqualTo(key.position)); Assert.That(result.Scale, Is.EqualTo(1.25f));
            Assert.That(Quaternion.Angle(result.Rotation, Quaternion.LookRotation(key.position) * Quaternion.Euler(0, 0, 17)), Is.LessThan(.0001f));
        }
        [Test] public void PositionGroupCharacterIndexIsIndependentOfListOrdinal()
        {
            var group = new LiveTimelineEyeCameraPositionData { CharacterIndex = 7, keys = new LiveTimelineKeyEyeCameraPositionDataList() };
            Assert.That(group.CharacterIndex, Is.EqualTo(7));
            Assert.That(LiveNativeEyeCameraEvaluator.Admitted(group.keys, TimelinePlayerMode.Default), Is.False);
        }
    }
}
