using System;
using System.Collections.Generic;
using System.Linq;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveOutfitRuntimeTests
    {
        readonly List<Object> owned = new List<Object>();
        readonly List<LiveLoadedModelParts> loaded = new List<LiveLoadedModelParts>();
        LiveActiveOutfitOwner owner;
        T Own<T>(T item) where T : Object { owned.Add(item); return item; }
        [TearDown] public void TearDown()
        {
            owner?.Dispose(); owner = null;
            foreach (var parts in loaded) parts.Dispose(); loaded.Clear();
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        LiveActorPlan Plan() => LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second: 7, secondColor: 3),
            new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets()));
        LiveLoadedModelParts Parts(LiveModelPlan plan, Transform parent)
        {
            var container = Own(new GameObject("Outfit" + plan.DressIndex)).AddComponent<UmaContainerCharacter>();
            container.transform.SetParent(parent, false);
            var body = Own(new GameObject("Body")); body.transform.SetParent(container.transform, false);
            var renderer = Own(new GameObject("M_Body")).AddComponent<MeshRenderer>(); renderer.transform.SetParent(body.transform, false);
            renderer.sharedMaterial = Own(new Material(Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures")) { name = plan.BodyMaterialName });
            var entry = new UmaDatabaseEntry { Name = plan.AssetKey(LiveModelResourceRole.Body), Type = UmaFileType._3d_cutt };
            container.Body = body;
            var parts = new LiveLoadedModelParts(plan, container, new List<LiveLoadedModelResource> {
                new LiveLoadedModelResource(entry, LiveModelResourceRole.Body, body) }, new Dictionary<string, Texture>(), () => { });
            loaded.Add(parts); return parts;
        }
        [Test]
        public void SwitchSelectsCompleteCurrentContextAndKeepsBothModelRootsAlive()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            var calls = new List<string>(); owner = root.AddComponent<LiveActiveOutfitOwner>();
            owner.Initialize(plan, new[] { first, second }, part => calls.Add("bind" + part.Plan.DressIndex), part => calls.Add("unbind" + part.Plan.DressIndex));
            Assert.That(second.AllRenderers.Single().forceRenderingOff, Is.True);
            owner.SetActiveModel(1);
            Assert.That(owner.CurrentContext.AuthoredDressColor, Is.EqualTo(3));
            Assert.That(owner.CurrentContainer, Is.SameAs(second.Container));
            Assert.That(first.Container.gameObject.activeSelf && second.Container.gameObject.activeSelf, Is.True);
            Assert.That(first.AllRenderers.Single().forceRenderingOff, Is.True);
            Assert.That(second.AllRenderers.Single().forceRenderingOff, Is.False);
            owner.SetActiveModel(90); Assert.That(owner.ActiveModelIndex, Is.Zero);
            var before = calls.ToArray(); Assert.Throws<ArgumentOutOfRangeException>(() => owner.SetActiveModel(-1));
            Assert.That(calls, Is.EqualTo(before));
            Assert.That(calls, Is.EqualTo(new[] { "bind0", "unbind0", "bind1", "unbind1", "bind0" }));
        }
        [Test]
        public void FailedRebindRestoresPreviousOutfitAndVisibility()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            owner = root.AddComponent<LiveActiveOutfitOwner>();
            owner.Initialize(plan, new[] { first, second }, part => { if (part.Plan.DressIndex == 1) throw new InvalidOperationException("fixture"); }, part => { });
            Assert.Throws<InvalidOperationException>(() => owner.SetActiveModel(1));
            Assert.That(owner.CurrentContainer, Is.SameAs(first.Container));
            Assert.That(first.AllRenderers.Single().forceRenderingOff, Is.False);
            Assert.That(second.AllRenderers.Single().forceRenderingOff, Is.True);
        }
        [Test]
        public void HiddenFormationStillSwitchesDressAndDoesNotWarmOrApplyScale()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            owner = root.AddComponent<LiveActiveOutfitOwner>(); owner.Initialize(plan, new[] { first, second }, part => { }, part => { });
            int warmed = 0; owner.WarmUpRequested += (part, a, b) => warmed++;
            var key = new LiveTimelineKeyFormationOffsetData { frame = 4, visible = false, DressIndex = 1,
                ScaleFactor = 3, warmUpCySpring = true, attribute = (LiveTimelineKeyAttribute)0x80000 };
            owner.ApplyFormation(LiveFormationEvaluator.Evaluate(key, null, 0));
            Assert.That(owner.ActiveModelIndex, Is.EqualTo(1)); Assert.That(owner.ScaleFactor, Is.EqualTo(1));
            Assert.That(warmed, Is.Zero);
            Assert.That(first.AllRenderers.Single().forceRenderingOff && second.AllRenderers.Single().forceRenderingOff, Is.True);
            key.visible = true;
            owner.ApplyFormation(LiveFormationEvaluator.Evaluate(key, null, 0));
            owner.ApplyFormation(LiveFormationEvaluator.Evaluate(key, null, 0));
            Assert.That(warmed, Is.EqualTo(2), "One warm-up per reserved model, not every evaluated frame.");
            Assert.That(first.Container.transform.localScale, Is.EqualTo(Vector3.one * 3));
            Assert.That(second.Container.transform.localScale, Is.EqualTo(Vector3.one * 3));
        }
        [Test]
        public void InventoryTracksPostMergeFacialEffectsAndKeepsOriginalPartIdentity()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            var original = second.AllRenderers.Single(); original.transform.SetParent(second.Container.transform, false);
            var face = Own(new GameObject("LateFacial")); face.transform.SetParent(second.Container.transform, false);
            var tear = face.AddComponent<MeshRenderer>(); face.SetActive(false);
            second.RegisterRendererRoot(face.transform, LiveModelResourceRole.Head);
            owner = root.AddComponent<LiveActiveOutfitOwner>(); owner.Initialize(plan, new[] { first, second }, part => { }, part => { });
            Assert.That(second.AllRenderers, Does.Contain(tear));
            Assert.That(second.RenderersByPart[LiveModelResourceRole.Body], Does.Contain(original));
            Assert.That(second.RenderersByPart[LiveModelResourceRole.Head], Does.Contain(tear));
            face.SetActive(true); tear.enabled = true;
            owner.RefreshRendererGates();
            Assert.That(tear.forceRenderingOff, Is.True, "A facial re-enable cannot reveal an inactive outfit.");
            Assert.That(tear.enabled, Is.True); Assert.That(second.Container.gameObject.activeSelf, Is.True);
            var late = Own(new GameObject("LaterManga")).AddComponent<MeshRenderer>(); late.transform.SetParent(second.Container.transform, false);
            owner.RefreshRendererGates();
            Assert.That(late.forceRenderingOff, Is.True);
            late.enabled = false; owner.SetActiveModel(1);
            Assert.That(late.forceRenderingOff, Is.False); Assert.That(late.enabled, Is.False, "Timeline enabled state remains its owner's.");
        }
        [Test]
        public void NativeModelInventoryExcludesPropsEvenOnInactiveDescendants()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            owner = root.AddComponent<LiveActiveOutfitOwner>(); owner.Initialize(plan, new[] { first, second }, part => { }, part => { });
            var prop = Own(new GameObject("Prop")); prop.transform.SetParent(second.Container.transform, false); prop.AddComponent<LiveProp>();
            var propRenderer = Own(new GameObject("PropRenderer")).AddComponent<MeshRenderer>(); propRenderer.transform.SetParent(prop.transform, false);
            prop.SetActive(false); owner.RefreshRendererGates();
            Assert.That(second.AllRenderers, Has.None.SameAs(propRenderer));
            Assert.That(propRenderer.forceRenderingOff, Is.False, "The independent prop gate owns this renderer.");
            owner.SetVisible(false); Assert.That(propRenderer.forceRenderingOff, Is.False);
        }
        [Test]
        public void RendererGateRestoresOwnedValuesAndDoesNotReplaceTimelineEnabledState()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            var a = first.AllRenderers.Single(); var b = second.AllRenderers.Single();
            a.forceRenderingOff = true; b.enabled = false;
            owner = root.AddComponent<LiveActiveOutfitOwner>(); owner.Initialize(plan, new[] { first, second }, part => { }, part => { });
            owner.SetActiveModel(1); Assert.That(a.forceRenderingOff, Is.True); Assert.That(b.enabled, Is.False);
            owner.Dispose(); Assert.That(a.forceRenderingOff, Is.True); Assert.That(b.forceRenderingOff, Is.False); Assert.That(b.enabled, Is.False);
        }
        [Test]
        public void ExplicitExternalModelEffectRootIsGatedWithoutAdoptingItsSceneSiblings()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            var effect = Own(new GameObject("DetachedModelEffect")).AddComponent<MeshRenderer>();
            var unrelated = Own(new GameObject("UnrelatedSceneRenderer")).AddComponent<MeshRenderer>();
            second.RegisterRendererRoot(effect.transform, LiveModelResourceRole.Head);
            owner = root.AddComponent<LiveActiveOutfitOwner>(); owner.Initialize(plan, new[] { first, second }, part => { }, part => { });
            Assert.That(effect.forceRenderingOff, Is.True); Assert.That(unrelated.forceRenderingOff, Is.False);
            owner.Dispose(); Assert.That(effect.forceRenderingOff, Is.False);
        }
        [Test]
        public void ScaleChannelDisablingRestoresBothNativeModelBaseScales()
        {
            var plan = Plan(); var root = Own(new GameObject("Actor"));
            var first = Parts(plan.Models[0], root.transform); var second = Parts(plan.Models[1], root.transform);
            first.Container.transform.localScale = Vector3.one * 0.9f; second.Container.transform.localScale = Vector3.one * 1.2f;
            owner = root.AddComponent<LiveActiveOutfitOwner>(); owner.Initialize(plan, new[] { first, second }, part => { }, part => { });
            owner.SetScaleFactor(3);
            owner.ApplyFormation(LiveFormationEvaluator.Evaluate(new LiveTimelineKeyFormationOffsetData { IsEmissiveColor = false }, null, 0));
            Assert.That(first.Container.transform.localScale, Is.EqualTo(Vector3.one * 0.9f));
            Assert.That(second.Container.transform.localScale, Is.EqualTo(Vector3.one * 1.2f));
        }
        [Test]
        public void FormationScaleOnlyInterpolatesWhenBothKeysEnableItAndEmissiveOffResets()
        {
            var current = new LiveTimelineKeyFormationOffsetData { frame = 0, ScaleFactor = 2, attribute = (LiveTimelineKeyAttribute)0x80000,
                IsEmissiveColor = false, EmissiveColor = Color.red, EmissiveIntensity = 7 };
            var next = new LiveTimelineKeyFormationOffsetData { frame = 10, ScaleFactor = 4, interpolateType = LiveCameraInterpolateType.Linear,
                attribute = (LiveTimelineKeyAttribute)0x80000 };
            var state = LiveFormationEvaluator.Evaluate(current, next, 0.25f);
            Assert.That(state.ScaleFactor, Is.EqualTo(2.5f)); Assert.That(state.EmissiveColor, Is.EqualTo(Color.black));
            Assert.That(state.EmissiveSpeed, Is.Zero); Assert.That(state.EmissiveIntensity, Is.EqualTo(1));
            next.attribute = 0;
            Assert.That(LiveFormationEvaluator.Evaluate(current, next, 0.25f).ScaleFactor, Is.EqualTo(2));
        }
        [Test]
        public void NativeHeightUsesAuthoredMarkerAndNativeMissingMarkerDefault()
        {
            var body = Own(new GameObject("Body"));
            Assert.That(LiveNativeModelScale.ReadAuthoredModelHeight(body), Is.EqualTo(1.6f));
            var marker = Own(new GameObject("head_height")); marker.transform.SetParent(body.transform, false);
            marker.transform.localPosition = new Vector3(0, 1.7f, 0);
            var holder = body.AddComponent<AssetHolder>(); holder._assetTable = new AssetTable { list = new List<StringObjectPair> {
                new StringObjectPair { Key = "head_height", Value = marker } } };
            Assert.That(LiveNativeModelScale.ReadAuthoredModelHeight(body), Is.EqualTo(1.7f));
            Assert.That(LiveNativeModelScale.BodyScale(158, 1.7f), Is.EqualTo(158 * 0.01f / 1.7f));
        }
        [TestCase(2, 1000, 1.5f, 0.5f)] [TestCase(2, -1000, 0.5f, -0.5f)]
        [TestCase(0, 500, 9, 0.5f)] [TestCase(1, 500, 2, 1)]
        public void NativeEmissiveValuePreservesTriangleAndSignedRemainder(int type, int value, float time, float expected)
            => Assert.That(LiveNativeModelEffects.Value(type, value, time, null), Is.EqualTo(expected));
    }
}
