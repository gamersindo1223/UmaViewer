using System;
using System.Collections.Generic;
using Gallop;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeEyeBlinkTests
    {
        [Test] public void GenuineBlinkPredicateUsesUpdatedEnabledAndNativeStep()
        {
            var calls = new List<int?>();
            var blink = new LiveNativeEyeBlink(null, LiveNativeEyeBlink.DefaultIgnore, (id, seconds) => calls.Add(id), (a, b) => a);
            var empty = new Dictionary<int, float>();
            Assert.That(blink.IsBlinking, Is.False);
            blink.Request(false, empty, empty); Assert.That(blink.Step, Is.EqualTo(LiveNativeEyeBlink.BlinkStep.CloseCall));
            Assert.That(blink.IsBlinking, Is.False, "Request alone does not set native Updated flag.");
            blink.Advance(1, .03f, empty, empty); Assert.That(blink.IsBlinking, Is.True); Assert.That(calls, Is.EqualTo(new int?[] { 1 }));
            blink.Advance(1, .5f, empty, empty); Assert.That(calls.Count, Is.EqualTo(1), "Accepted tick deduplication.");
            blink.Advance(2, .03f, empty, empty); Assert.That(calls, Is.EqualTo(new int?[] { 1, 2 }));
            blink.Enabled = false; Assert.That(blink.IsBlinking, Is.False);
        }
        [Test] public void NativeIgnoreListSuppressesUpdatingButDoesNotInferBlinkFromClosedEye()
        {
            var blink = new LiveNativeEyeBlink(null, LiveNativeEyeBlink.DefaultIgnore, (id, seconds) => { }, (a, b) => a);
            var closed = new Dictionary<int, float> { [2] = 1f };
            blink.Advance(1, 4f, closed, closed);
            Assert.That(blink.IsBlinking, Is.False); Assert.That(blink.Updated, Is.False);
            Assert.That(LiveNativeEyeBlink.DefaultIgnore, Is.EqualTo(new[] { 5, 8, 2, 16, 22 }));
        }
        [Test] public void PausedWaitOpenAndOverrideGatesKeepNativeClockState()
        {
            var empty = new Dictionary<int, float>();
            var blink = new LiveNativeEyeBlink(null, LiveNativeEyeBlink.DefaultIgnore, (id, seconds) => { }, (a, b) => a);
            blink.Request(false, empty, empty); blink.Paused = true;
            blink.Advance(1, 1f, empty, empty); Assert.That(blink.Step, Is.EqualTo(LiveNativeEyeBlink.BlinkStep.CloseCall));
            blink.Paused = false; blink.Advance(2, .03f, empty, empty); blink.Advance(3, .03f, empty, empty);
            blink.Advance(4, .06f, empty, empty); Assert.That(blink.Step, Is.EqualTo(LiveNativeEyeBlink.BlinkStep.OpenCall));
            blink.WaitOpenEye = true; blink.Advance(5, 10f, empty, empty);
            Assert.That(blink.Step, Is.EqualTo(LiveNativeEyeBlink.BlinkStep.OpenCall));
            blink.WaitOpenEye = false; blink.Advance(6, .03f, empty, empty); blink.Advance(7, .03f, empty, empty);
            Assert.That(blink.Step, Is.EqualTo(LiveNativeEyeBlink.BlinkStep.OpenWait)); Assert.That(blink.IsBlinking, Is.False);
        }
        [Test] public void ForceRequestReadsAuthoredProbabilityAndIgnoreTypes()
        {
            var setting = ScriptableObject.CreateInstance<EyeBlinkSettingData>();
            try
            {
                setting.ProbabilityOfOccurrence = 10f;
                var blink = new LiveNativeEyeBlink(setting, LiveNativeEyeBlink.DefaultIgnore, (id, seconds) => { }, (a, b) => b);
                var empty = new Dictionary<int, float>(); blink.Request(true, empty, empty);
                Assert.That(blink.Step, Is.EqualTo(LiveNativeEyeBlink.BlinkStep.OpenWait));
                setting.ProbabilityOfOccurrence = 100f; blink.Request(true, empty, empty);
                Assert.That(blink.Step, Is.EqualTo(LiveNativeEyeBlink.BlinkStep.CloseCall));
                Assert.That(setting.ProbabilityOfOccurrence, Is.EqualTo(100f));
            }
            finally { Object.DestroyImmediate(setting); }
        }
    }
}
