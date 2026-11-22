using System;
using AnimateToUnity;
using NUnit.Framework;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GachaCommentCompanionTests
{
    [TestCase(1f)]
    [TestCase(2f)]
    public void CompanionUsesNativeStateClipDurationAndGatesOnlyAtNormalizedOne(float stateSpeed)
    {
        string persistent = Environment.GetEnvironmentVariable("UMA_NATIVE_PERSISTENT") ?? Config.Instance?.MainPath;
        if (string.IsNullOrEmpty(persistent)) Assert.Ignore("Set UMA_NATIVE_PERSISTENT for native UI projection.");
        if (!(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset)) Assert.Ignore("Requires URP.");
        var settings = AnNativeUiCameraSettings.ReadInstalled(persistent, "GachaMainView");
        var cameraObject = new GameObject("companion fixture camera", typeof(Camera));
        var prefab = new GameObject("companion fixture", typeof(RectTransform), typeof(Animator));
        var child = new GameObject("animated", typeof(RectTransform)); child.transform.SetParent(prefab.transform, false);
        var native = new AnimatorController();
        var entering = new AnimationClip { name = "arbitrary_in", frameRate = 12 };
        var leaving = new AnimationClip { name = "arbitrary_out", frameRate = 24 };
        AnCameraOverlay overlay = null; AnCompanionPlayer companion = null;
        try
        {
            entering.SetCurve("animated", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, 0, 1.25f, 2));
            leaving.SetCurve("animated", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, 2, 2.5f, 5));
            native.AddLayer("Base Layer");
            var machine = native.layers[0].stateMachine;
            var inState = machine.AddState("chara_comment_in"); inState.motion = entering;
            var outState = machine.AddState("chara_comment_out"); outState.motion = leaving; outState.speed = stateSpeed; machine.defaultState = inState;
            prefab.GetComponent<Animator>().runtimeAnimatorController = native;
            overlay = new AnCameraOverlay(cameraObject.GetComponent<Camera>(), settings);
            companion = new AnCompanionPlayer(prefab, overlay, "chara_comment_in", "chara_comment_out", SortingLayer.NameToID("Default"), 0);
            Assert.That(companion.InDuration, Is.EqualTo(entering.length));
            Assert.That(companion.OutDuration, Is.EqualTo(leaving.length / stateSpeed));
            Sample(4, float.PositiveInfinity);
            Assert.That(companion.IsOutComplete, Is.False);
            Sample(4, 4); // same-time command must apply the out state, not retain in.normalizedTime > 1
            Assert.That(companion.NormalizedTime, Is.Zero.Within(.0001));
            Sample(4 + companion.OutDuration - 1 / leaving.frameRate, 4); Assert.That(companion.IsOutComplete, Is.False);
            Sample(4 + companion.OutDuration, 4); Assert.That(companion.IsOutComplete, Is.True);
            Sample(4.25f, 4); Assert.That(companion.IsOutComplete, Is.False, "Rewind must restore the completion gate.");
            Assert.That(companion.Root.transform.Find("animated").localPosition.x, Is.EqualTo(2 + .3f * stateSpeed).Within(.01));
            Assert.That(prefab.GetComponent<Animator>().runtimeAnimatorController, Is.SameAs(native));
            Assert.That(prefab.GetComponent<Animator>().speed, Is.EqualTo(1));
            void Sample(float seconds, float exit)
            { overlay.BeginFrame(new Vector2(90, 160)); companion.Sample(seconds, exit, new Vector2(90, 160)); }
        }
        finally
        {
            companion?.Dispose(); overlay?.Dispose();
            UnityEngine.Object.DestroyImmediate(prefab); UnityEngine.Object.DestroyImmediate(cameraObject);
            foreach (var layer in native.layers)
            {
                foreach (var state in layer.stateMachine.states) UnityEngine.Object.DestroyImmediate(state.state);
                UnityEngine.Object.DestroyImmediate(layer.stateMachine);
            }
            UnityEngine.Object.DestroyImmediate(native); UnityEngine.Object.DestroyImmediate(entering); UnityEngine.Object.DestroyImmediate(leaving);
        }
    }
}
