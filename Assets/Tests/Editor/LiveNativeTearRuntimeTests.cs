using System;
using System.Collections.Generic;
using System.Linq;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic native consumer/lifetime tests, no scene, import or reference rendering.
    public sealed class LiveNativeTearRuntimeTests
    {
        readonly List<Object> owned = new List<Object>();
        LiveNativeTearRuntime runtime;
        GameObject head, tear;
        Transform third, chin;
        Material material;
        bool blinking, ownerAlive;
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        Transform Bone(string name, Transform parent, Vector3 position)
        { var t = Own(new GameObject(name)).transform; t.SetParent(parent, false); t.localPosition = position; return t; }
        [SetUp] public void Setup()
        {
            head = Own(new GameObject("Head"));
            foreach (string suffix in new[] { "L", "R" })
            {
                Bone("Eye_tear_attach_01_" + suffix, head.transform, new Vector3(.1f, .4f, .3f));
                Bone("Eye_tear_attach_02_" + suffix, head.transform, new Vector3(.15f, .45f, .35f));
                Bone("Eye_tear_attach_03_" + suffix, head.transform, new Vector3(.2f, .5f, .4f));
            }
            chin = Bone("Chin", head.transform, Vector3.zero); third = head.transform.Find("Eye_tear_attach_03_L");
            tear = Own(new GameObject("Tear instance")); tear.transform.SetParent(head.transform, false);
            var joint = Bone("joint000", tear.transform, Vector3.zero);
            Bone("joint001", joint, Vector3.zero); Bone("joint002", joint, Vector3.zero);
            var renderer = Bone("Mesh", tear.transform, Vector3.zero).gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.rootBone = joint; renderer.bones = new[] { joint };
            var shader = Shader.Find(LiveNativeShaderLibrary.SourceShaderName("Gallop/3D/Chara/UnlitTear")); Assert.That(shader, Is.Not.Null);
            material = Own(new Material(shader)); renderer.sharedMaterial = material;
            var clip = Own(new AnimationClip { name = "anm_tear000_00" });
            clip.SetCurve("joint000", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, 0, 2, 1));
            var controller = Own(new AnimatorController()); controller.AddLayer("Base Layer");
            var machine = Own(controller.layers[0].stateMachine); var state = Own(machine.AddState("tear")); state.motion = clip; machine.defaultState = state;
            tear.AddComponent<Animator>().runtimeAnimatorController = controller;
            var holder = tear.AddComponent<AssetHolder>();
            holder._assetTable = new AssetTable { list = new List<StringObjectPair> { new StringObjectPair { Key = "default_animation", Value = clip } } };
            holder._assetTableValue = new AssetTableValue { list = new List<StringValuePair>() };
            foreach (var pair in new[] { ("attach_type", 0f), ("texture_width", 64f), ("texture_height", 64f), ("texture_part_width", 16f),
                ("texture_part_height", 16f), ("loop", 1f), ("normalize_min_time", .1f), ("normalize_max_time", .7f) })
                holder._assetTableValue.list.Add(new StringValuePair { Key = pair.Item1, Value = pair.Item2 });
            ownerAlive = true; blinking = false;
            var attachments = new LiveNativeTearAttachments(name => head.transform.Find(name));
            runtime = new LiveNativeTearRuntime(head.transform, attachments, id => id == 0 ? tear : null,
                r => r.sharedMaterial, null, () => ownerAlive, () => blinking);
        }
        [TearDown] public void Cleanup()
        {
            runtime?.Dispose(); runtime = null;
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]); owned.Clear();
        }
        [Test] public void ExplicitPlayQueuesForActualBlinkThenFadesAndSameIdDoesNotRestart()
        {
            blinking = true; runtime.Play(0, false); Assert.That(runtime.CurrentId, Is.EqualTo(-1));
            runtime.Advance(.01f); Assert.That(runtime.CurrentId, Is.EqualTo(-1));
            blinking = false; runtime.Advance(.05f);
            Assert.That(runtime.CurrentId, Is.Zero); Assert.That(runtime.Alpha, Is.EqualTo(.25f));
            runtime.Advance(.05f); float time = runtime.NormalizedTime;
            runtime.Play(0, false); Assert.That(runtime.NormalizedTime, Is.EqualTo(time));
            runtime.Stop(); runtime.Advance(.2f); Assert.That(runtime.CurrentId, Is.EqualTo(-1));
            Assert.That(material != null, Is.True);
        }
        [Test] public void LocatorWinsOverOneShotOrderAndFrozenSampleDoesNotConsumeState()
        {
            runtime.Prepare(0, false); runtime.Order(.2f, .8f, Color.red);
            runtime.BindLocator(.75f, 0f, 0f, 2f); runtime.Advance(0f);
            runtime.Advance(.125f); Assert.That(runtime.AnimationTime, Is.EqualTo(.25d)); Assert.That(runtime.Alpha, Is.EqualTo(.75f));
            runtime.Sample(); runtime.Sample(); Assert.That(runtime.AnimationTime, Is.EqualTo(.25d));
            runtime.ClearLocator(); runtime.Advance(0f); Assert.That(runtime.NormalizedTime, Is.EqualTo(.8f)); Assert.That(runtime.Alpha, Is.EqualTo(.2f));
            var block = new MaterialPropertyBlock(); tear.GetComponentInChildren<Renderer>(true).GetPropertyBlock(block);
            Assert.That(block.GetColor("_CharaColor"), Is.EqualTo(Color.red));
            runtime.Advance(.01f); Assert.That(runtime.CurrentId, Is.EqualTo(-1), "Consumed order follows native completed fade-out on the next uncontrolled update.");
        }
        [Test] public void AttachZeroFollowsMorphedAnchorsAndKeepsLastAttachmentWhileBlinking()
        {
            runtime.BindLocator(1f, 0f, 0f, 1f); runtime.Advance(0f);
            third.localPosition += new Vector3(.1f, .1f, .1f); chin.localPosition += new Vector3(0, .04f, .05f);
            runtime.Advance(.4f); var position = tear.transform.localPosition; var scale = tear.transform.localScale;
            Assert.That(position, Is.Not.EqualTo(Vector3.zero));
            blinking = true; third.localPosition += Vector3.one; runtime.Advance(.2f);
            Assert.That(tear.transform.localPosition, Is.EqualTo(position)); Assert.That(tear.transform.localScale, Is.EqualTo(scale));
        }
        [Test] public void StaticTearUsesActualAlphaAndMaskCacheWithoutMaterialClones()
        {
            var left = Bone("Static left", head.transform, Vector3.zero).gameObject; var right = Bone("Static right", head.transform, Vector3.zero).gameObject;
            var a = left.AddComponent<MeshRenderer>(); var b = right.AddComponent<MeshRenderer>();
            a.sharedMaterial = Own(new Material(material)); b.sharedMaterial = Own(new Material(material));
            a.sharedMaterial.SetFloat("_StencilMask", 23f); b.sharedMaterial.SetFloat("_StencilMask", 27f);
            var texture = Own(new Texture2D(1, 1));
            using (var surface = new LiveNativeTearSurface(left, right, texture, r => r.sharedMaterial, () => true))
            {
                surface.VisibleFade = false; surface.SetUsing(true); surface.Alpha = .75f; surface.CharacterFade = true;
                surface.Advance(.1f, 1f, 1f, .4f);
                var block = new MaterialPropertyBlock(); a.GetPropertyBlock(block);
                Assert.That(block.GetVector("_TexScrollParam").w, Is.EqualTo(.3f).Within(1e-7));
                surface.SetupDrawInMask(99, CompareFunction.Equal, StencilOp.Keep);
                Assert.That(a.sharedMaterial.GetFloat("_StencilMask"), Is.EqualTo(99));
                surface.ResetDrawInMask(); Assert.That(a.sharedMaterial.GetFloat("_StencilMask"), Is.EqualTo(23));
                Assert.That(b.sharedMaterial.GetFloat("_StencilMask"), Is.EqualTo(27));
                Assert.That(a.sharedMaterial.mainTexture, Is.SameAs(texture));
            }
        }
        [Test] public void OwnerEndReleasesOnlyOwnedControllersAndPreservesBorrowedMaterial()
        {
            runtime.Prepare(0, false); var controller = tear.GetComponent<Animator>().runtimeAnimatorController;
            ownerAlive = false; runtime.Advance(0f);
            Assert.That(runtime.IsDisposed, Is.True); Assert.That(controller == null, Is.True);
            Assert.That(material != null && tear != null, Is.True);
        }
        [TestCase(.5f, 1)] [TestCase(1.5f, 2)] [TestCase(-.5f, -1)]
        public void NativeModelIdRoundingUsesAwayFromZero(float input, int expected)
            => Assert.That(LiveNativeTearRuntime.RoundNative(input), Is.EqualTo(expected));
    }
}
