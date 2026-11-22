using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveNativeCharacterShadowTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<IDisposable> owners = new List<IDisposable>();
        T Keep<T>(T value) where T : Object { objects.Add(value); return value; }
        T Own<T>(T value) where T : IDisposable { owners.Add(value); return value; }
        [TearDown] public void TearDown()
        {
            for (int i = owners.Count - 1; i >= 0; i--) owners[i].Dispose(); owners.Clear();
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]); objects.Clear();
        }
        static string Key(string name) => "3d/env/live/common/shadow/pfb_env_live_cmn_shadow" + name;
        static Dictionary<string, UmaDatabaseEntry> Catalog(params string[] names)
            => names.ToDictionary(Key, name => new UmaDatabaseEntry { Name = Key(name), Type = UmaFileType._3d_cutt });
        Material ShadowMaterial(bool projector = false)
        {
            string name = "Gallop/3D/Live/Chara/" + (projector ? "ProjectorShadow" : "Shadow");
            var shader = Resources.Load<Shader>(LiveNativeShaderLibrary.SourceResourcePath(name));
            Assert.That(shader, Is.Not.Null, "Production native shadow source must be included.");
            Assert.That(shader.name, Is.EqualTo(LiveNativeShaderLibrary.SourceShaderName(name)));
            return Keep(new Material(shader) { name = projector ? "projector" : "shadow" });
        }
        GameObject Node(string name, Transform parent = null)
        { var go = Keep(new GameObject(name)); if (parent != null) go.transform.SetParent(parent, false); return go; }
        (GameObject root, FakeShadowController controller, Renderer renderer, CustomProjector projector, Transform child) Prefab(bool projection = true)
        {
            var root = Node("ShadowPrefab"); var controller = root.AddComponent<FakeShadowController>();
            var mesh = Node("Mesh", root.transform); var renderer = mesh.AddComponent<MeshRenderer>(); renderer.sharedMaterial = ShadowMaterial();
            var child = Node("NonRendererDescendant", mesh.transform).transform;
            CustomProjector projector = null;
            if (projection)
            {
                var go = Node("projector_shadow", root.transform); projector = go.AddComponent<CustomProjector>();
                go.AddComponent<LightProjection>(); projector.MaterialProperty = ShadowMaterial(true); projector.enabled = false;
            }
            return (root, controller, renderer, projector, child);
        }
        LiveNativeModelLayerMap LayerMap() => new LiveNativeModelLayerMap(Enumerable.Range(0, 25).ToArray(), new[] { 1, 15, 16 });
        LiveNativeCharacterShadowResources ExplicitResources(LiveNativeCharacterShadowPlan plan, bool projection = true)
        {
            var p = Prefab(projection);
            var template = new LiveNativeCharacterShadowResources.Template(p.root,
                new[] { new LiveNativeCharacterShadowResources.RendererSource(
                    new LiveNativeCharacterShadowResources.NodePath(new[] { 0 }, new[] { "Mesh" }), typeof(MeshRenderer), 0,
                    new[] { p.renderer.sharedMaterial }, 101) },
                projection ? new LiveNativeCharacterShadowResources.NodePath(new[] { 1 }, new[] { "projector_shadow" }) : null,
                projection ? p.projector.MaterialProperty : null, p.controller.MaxAlpha, p.controller.ShadowPower, p.controller.CrossHeight,
                p.controller.Color, Key("000"), 100);
            return Own(LiveNativeCharacterShadowResources.FromExplicitTemplates(plan, plan.Entries.Select(entry => template)));
        }
        (LiveActiveOutfitOwner actor, List<LiveLoadedModelParts> models, Transform[] left, Transform[] right) Actor()
        {
            var actorPlan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second: 7, secondColor: 3),
                new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets()));
            var root = Node("Actor"); var actor = root.AddComponent<LiveActiveOutfitOwner>();
            var loaded = new List<LiveLoadedModelParts>(); var left = new Transform[2]; var right = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                var model = Node("Dress" + i, root.transform).AddComponent<UmaContainerCharacter>();
                model.Position = Node("Position", model.transform).transform;
                left[i] = Node("Ankle_L", model.Position).transform; right[i] = Node("Ankle_R", model.Position).transform;
                left[i].position = new Vector3(i * 10 - 1, i + 1, 2); right[i].position = new Vector3(i * 10 + 1, i + 1, 2);
                var body = Node("Body", model.transform); var bodyRenderer = Node("M_Body", body.transform).AddComponent<MeshRenderer>();
                bodyRenderer.sharedMaterial = Keep(new Material(Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures")) { name = actorPlan.Models[i].BodyMaterialName });
                loaded.Add(new LiveLoadedModelParts(actorPlan.Models[i], model,
                    new List<LiveLoadedModelResource> { new LiveLoadedModelResource(new UmaDatabaseEntry { Name = "fixture" }, LiveModelResourceRole.Body, body) },
                    new Dictionary<string, Texture>(), () => { }));
            }
            actor.Initialize(actorPlan, loaded, model => { }, model => { }); Own(actor);
            return (actor, loaded, left, right);
        }
        [Test]
        public void NativeNullEmptyBlankAndDuplicateResourceNamesRemainDistinct()
        {
            var catalog = Catalog("000", "001");
            var unspecified = LiveNativeCharacterShadowPlan.Resolve(null, catalog);
            Assert.That(unspecified.Mode, Is.EqualTo(LiveNativeCharacterShadowPlan.Admission.Unspecified)); Assert.That(unspecified.Entries, Is.Empty);
            var defaults = LiveNativeCharacterShadowPlan.Resolve(Array.Empty<string>(), catalog);
            Assert.That(defaults.Mode, Is.EqualTo(LiveNativeCharacterShadowPlan.Admission.NativeDefault)); Assert.That(defaults.Entries.Single().Location.CatalogKey, Is.EqualTo(Key("000")));
            var blank = LiveNativeCharacterShadowPlan.Resolve(new[] { "", null }, catalog);
            Assert.That(blank.Mode, Is.EqualTo(LiveNativeCharacterShadowPlan.Admission.AuthoredEmpty)); Assert.That(blank.Entries, Is.Empty);
            var list = LiveNativeCharacterShadowPlan.Resolve(new[] { "001", "", "001", "000" }, catalog);
            Assert.That(list.Entries.Select(value => value.AuthoredIndex), Is.EqualTo(new[] { 0, 2, 3 }));
            Assert.That(list.Entries.Select(value => value.EffectIndex), Is.EqualTo(new[] { 0, 1, 2 }));
            Assert.That(list.RequiredAssetKeys, Is.EqualTo(new[] { Key("001"), Key("000") }));
            Assert.Throws<FileNotFoundException>(() => LiveNativeCharacterShadowPlan.Resolve(new[] { "absent" }, catalog));
        }
        [Test]
        public void ChildProjectorAndNormalRendererAreMutuallyExclusiveAndRestoreSharedState()
        {
            var p = Prefab(); var original = p.renderer.sharedMaterial; var originalProjection = p.projector.MaterialProperty;
            p.renderer.forceRenderingOff = true; p.root.layer = 4; p.renderer.gameObject.layer = 5; p.child.gameObject.layer = 6;
            Own(p.controller); p.controller.Initialize(); Assert.That(p.controller.LightProjection, Is.Not.Null);
            p.controller.IsVisible = true; Assert.That(p.renderer.enabled, Is.True); Assert.That(p.projector.enabled, Is.False);
            p.controller.ShadowType = FakeShadowController.Type.Projection;
            Assert.That(p.renderer.enabled, Is.False); Assert.That(p.projector.enabled, Is.True);
            p.controller.SetOutfitActive(false); Assert.That(p.projector.enabled, Is.False); Assert.That(p.renderer.forceRenderingOff, Is.True);
            p.controller.IsVisible = true; Assert.That(p.projector.enabled, Is.False, "Visibility cannot override inactive-outfit projection gate.");
            p.controller.SetOutfitActive(true); Assert.That(p.projector.enabled, Is.True);
            p.controller.ShadowType = FakeShadowController.Type.Normal;
            Assert.That(p.renderer.enabled, Is.True); Assert.That(p.projector.enabled, Is.False);
            p.controller.SetRendererLayer(9); Assert.That(p.root.layer, Is.EqualTo(4)); Assert.That(p.child.gameObject.layer, Is.EqualTo(9));
            p.controller.SetLayer(10); Assert.That(p.root.layer, Is.EqualTo(10)); Assert.That(p.projector.gameObject.layer, Is.EqualTo(10));
            p.controller.Dispose(); Assert.That(p.root.layer, Is.EqualTo(4)); Assert.That(p.renderer.gameObject.layer, Is.EqualTo(5)); Assert.That(p.child.gameObject.layer, Is.EqualTo(6));
            Assert.That(p.renderer.forceRenderingOff, Is.True); Assert.That(p.renderer.enabled, Is.True); Assert.That(p.projector.enabled, Is.False);
            Assert.That(p.renderer.sharedMaterial, Is.SameAs(original)); Assert.That(p.projector.MaterialProperty, Is.SameAs(originalProjection));
        }
        [Test]
        public void ControllerRejectsAmbiguousProjectorsAndPreservesLaterForeignLayerWrite()
        {
            var p = Prefab(); var second = Node("OtherProjector", p.root.transform); second.AddComponent<LightProjection>();
            Assert.Throws<InvalidOperationException>(() => p.controller.Initialize());
            var q = Prefab(false); Own(q.controller); q.controller.Initialize(); q.controller.SetRendererLayer(10);
            q.child.gameObject.layer = 11; q.controller.Dispose(); Assert.That(q.child.gameObject.layer, Is.EqualTo(11));
        }
        [Test]
        public void RlArraysUseEffectCountAndRebindBothDressContextsWithoutDuplicatingShadows()
        {
            var plan = LiveNativeCharacterShadowPlan.Resolve(new[] { "000", "000", "000" }, Catalog("000"));
            var resources = ExplicitResources(plan); var a = Actor();
            var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => 15 + model.Plan.DressIndex));
            Assert.That(owner.Left.Count, Is.EqualTo(3)); Assert.That(owner.Right.Count, Is.EqualTo(3));
            var sameRight = owner.Right[0].Root;
            owner.TickAfterPose(1); Assert.That(owner.Left[0].Controller.RootTransform, Is.SameAs(a.left[0]));
            a.actor.SetActiveModel(1); owner.TickAfterPose(2);
            Assert.That(owner.Right[0].Root, Is.SameAs(sameRight)); Assert.That(owner.Right[0].BoundDressIndex, Is.EqualTo(1));
            Assert.That(owner.Left[0].Controller.RootTransform, Is.SameAs(a.left[1]));
            Assert.That(owner.Right[0].Controller.RootTransform, Is.SameAs(a.right[1]));
            Assert.That(owner.AllRenderers.Count, Is.EqualTo(6));
            Assert.That(a.models.All(model => model.AllRenderers.Count == 1), Is.True, "Actor-owned shadows are not model/prop inventory.");
            Assert.That(owner.InNativeLayerOrder().Select(value => value.Foot), Is.EqualTo(new[] {
                LiveNativeCharacterShadowOwner.Side.Right, LiveNativeCharacterShadowOwner.Side.Right, LiveNativeCharacterShadowOwner.Side.Right,
                LiveNativeCharacterShadowOwner.Side.Left, LiveNativeCharacterShadowOwner.Side.Left, LiveNativeCharacterShadowOwner.Side.Left }));
        }
        [Test]
        public void LayerQueryUsesControllerRootAndNativeResetUsesCurrentModelRoot()
        {
            var resources = ExplicitResources(LiveNativeCharacterShadowPlan.Resolve(Array.Empty<string>(), Catalog("000")));
            var a = Actor(); a.models[0].Container.gameObject.layer = 8; a.models[1].Container.gameObject.layer = 12;
            var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => 15 + model.Plan.DressIndex));
            owner.SetShadowRendererLayer(5);
            Assert.That(owner.TryGetShadowLayer(out int queried), Is.True); Assert.That(queried, Is.EqualTo(15));
            Assert.That(owner.Right[0].Renderer.gameObject.layer, Is.EqualTo(5));
            Assert.That(owner.Right[0].Projection.gameObject.layer, Is.EqualTo(15), "Projector sibling is outside renderer subtree.");
            Assert.That(owner.Right[0].RendererLayerTargets.Count, Is.EqualTo(2));
            owner.ResetShadowLayer(); Assert.That(owner.Right[0].Renderer.gameObject.layer, Is.EqualTo(8));
            a.actor.SetActiveModel(1); owner.SetShadowRendererLayer(5); owner.ResetShadowLayer();
            Assert.That(owner.Left[0].Renderer.gameObject.layer, Is.EqualTo(12));
            Assert.That(owner.Left[0].ControllerRoot.gameObject.layer, Is.EqualTo(16));
            owner.Right[0].ControllerRoot.gameObject.layer = 31;
            Assert.That(owner.TryGetShadowLayer(out int unmapped), Is.True);
            Assert.That(unmapped, Is.Zero, "Native reverse mapping returns LayerDefault for an unmapped root, not false or renderer layer.");
        }
        [Test]
        public void PoseTickIsIdempotentAndActorVisibilityDoesNotDisableRoots()
        {
            var resources = ExplicitResources(LiveNativeCharacterShadowPlan.Resolve(Array.Empty<string>(), Catalog("000")));
            var a = Actor(); var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => 1));
            owner.UpdateShadowFactor(.7f, new Color(.2f, .3f, .4f, .9f), FakeShadowController.Type.Normal);
            a.left[0].position += new Vector3(2, .125f, 3); owner.TickAfterPose(1);
            float expected = (int)((.9f - .25f) * .7f * 64) / 64f;
            Assert.That(owner.Left[0].Controller.Alpha, Is.EqualTo(expected)); var sampled = owner.Left[0].Root.transform.position;
            a.left[0].position += Vector3.right; owner.TickAfterPose(1); Assert.That(owner.Left[0].Root.transform.position, Is.EqualTo(sampled));
            a.actor.SetVisible(false); owner.SynchronizeVisibility(); Assert.That(owner.Left[0].Renderer.enabled, Is.False);
            Assert.That(owner.Left[0].Root.activeSelf, Is.True); Assert.That(a.models[0].Container.gameObject.activeSelf, Is.True);
        }
        [Test]
        public void NativeZeroPlanIsExplicitAndFailureCallbackCleansCreatedRoots()
        {
            var a = Actor(); var zero = ExplicitResources(LiveNativeCharacterShadowPlan.Resolve(null, Catalog("000")));
            var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, zero, LayerMap(), model => 1));
            Assert.That(owner.HasShadows, Is.False); Assert.That(owner.TryGetShadowLayer(out int value), Is.False); Assert.That(value, Is.Zero);
            var resources = ExplicitResources(LiveNativeCharacterShadowPlan.Resolve(Array.Empty<string>(), Catalog("000")));
            int before = a.actor.transform.childCount, removed = 0;
            Assert.Throws<InvalidOperationException>(() => new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => 1,
                root => { throw new InvalidOperationException("registration fixture"); }, root => removed++));
            Assert.That(removed, Is.EqualTo(1)); Assert.That(a.actor.transform.childCount, Is.EqualTo(before));
        }
        [TestCase(false)]
        [TestCase(true)]
        public void CachedFeetFollowActiveOutfitWithValidZeroShadowArrays(bool authoredEmpty)
        {
            var a = Actor();
            var plan = LiveNativeCharacterShadowPlan.Resolve(authoredEmpty ? new[] { "", null } : null, Catalog("000"));
            var resources = Own(LiveNativeCharacterShadowResources.FromExplicitTemplates(plan,
                Array.Empty<LiveNativeCharacterShadowResources.Template>()));
            int rootsBefore = a.actor.transform.childCount, layerReads = 0;
            var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => { layerReads++; return 1; }));
            Assert.That(owner.Left, Is.Empty); Assert.That(owner.Right, Is.Empty); Assert.That(owner.AllRenderers, Is.Empty);
            Assert.That(a.actor.transform.childCount, Is.EqualTo(rootsBefore), "Foot lookup must not create a fallback shadow root.");
            int readsBefore = layerReads;
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.left[0]));
            Assert.That(owner.GetFootTransform(true), Is.SameAs(a.right[0]));
            Assert.That(owner.TryGetAnkleTransform(false, out var actualLeft), Is.True);
            Assert.That(actualLeft, Is.SameAs(a.left[0]));
            Assert.That(owner.TryGetAnkleTransform(true, out var actualRight), Is.True);
            Assert.That(actualRight, Is.SameAs(a.right[0]));
            // A late name collision proves this is the cached native pose, not a hierarchy search.
            Node("Ankle_L", a.models[0].Container.Position);
            a.actor.SetVisible(false);
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.left[0]));
            Assert.That(layerReads, Is.EqualTo(readsBefore), "Reading a foot must not rebind or recapture shadow height.");
            a.actor.SetActiveModel(1); readsBefore = layerReads;
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.left[1]));
            Assert.That(owner.GetFootTransform(true), Is.SameAs(a.right[1]));
            Assert.That(layerReads, Is.EqualTo(readsBefore));
            a.actor.SetActiveModel(0);
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.left[0]));
            owner.Dispose();
            Assert.Throws<InvalidOperationException>(() => owner.GetFootTransform(false));
            Assert.Throws<InvalidOperationException>(() => owner.GetFootTransform(true));
            Assert.Throws<InvalidOperationException>(() => owner.TryGetAnkleTransform(false, out _));
            Assert.Throws<InvalidOperationException>(() => owner.TryGetAnkleTransform(true, out _));
        }
        [Test]
        public void CachedFeetPreserveNativePositionFallbackAcrossZeroShadowOutfitSwitch()
        {
            var a = Actor();
            Object.DestroyImmediate(a.left[0].gameObject);
            Object.DestroyImmediate(a.right[1].gameObject);
            var resources = Own(LiveNativeCharacterShadowResources.FromExplicitTemplates(
                LiveNativeCharacterShadowPlan.Resolve(null, Catalog("000")),
                Array.Empty<LiveNativeCharacterShadowResources.Template>()));
            var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => 1));
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.models[0].Container.Position));
            Assert.That(owner.GetFootTransform(true), Is.SameAs(a.right[0]));
            Assert.That(owner.TryGetAnkleTransform(false, out var missingLeft), Is.False);
            Assert.That(missingLeft, Is.Null, "Water consumers must not receive the shadow Position fallback.");
            Assert.That(owner.TryGetAnkleTransform(true, out var actualRight), Is.True);
            Assert.That(actualRight, Is.SameAs(a.right[0]));
            Node("Ankle_L", a.models[0].Container.Position);
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.models[0].Container.Position), "A later node cannot replace the cached native fallback.");
            Assert.That(owner.TryGetAnkleTransform(false, out missingLeft), Is.False);
            Assert.That(missingLeft, Is.Null, "A late ankle must not replace cached absence.");
            a.actor.SetActiveModel(1);
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.left[1]));
            Assert.That(owner.GetFootTransform(true), Is.SameAs(a.models[1].Container.Position));
            Assert.That(owner.TryGetAnkleTransform(false, out var actualLeft), Is.True);
            Assert.That(actualLeft, Is.SameAs(a.left[1]));
            Assert.That(owner.TryGetAnkleTransform(true, out var missingRight), Is.False);
            Assert.That(missingRight, Is.Null);
            Node("Ankle_L", a.models[1].Container.Position);
            Node("Ankle_R", a.models[1].Container.Position);
            Assert.That(owner.TryGetAnkleTransform(false, out actualLeft), Is.True);
            Assert.That(actualLeft, Is.SameAs(a.left[1]), "A late duplicate must not trigger a rescan.");
            Assert.That(owner.TryGetAnkleTransform(true, out missingRight), Is.False);
            Assert.That(missingRight, Is.Null);
            a.actor.SetActiveModel(0);
            Assert.That(owner.TryGetAnkleTransform(false, out missingLeft), Is.False);
            Assert.That(missingLeft, Is.Null);
            Assert.That(owner.TryGetAnkleTransform(true, out actualRight), Is.True);
            Assert.That(actualRight, Is.SameAs(a.right[0]));
            a.actor.SetActiveModel(1);
            a.models[1].Dispose();
            Assert.Throws<InvalidOperationException>(() => owner.GetFootTransform(true));
            Assert.Throws<InvalidOperationException>(() => owner.TryGetAnkleTransform(false, out _));
        }
        [Test]
        public void EnvironmentTransitionGatesEveryPlanarEffectWithoutInventingSoftObjectsOrModes()
        {
            var resources = ExplicitResources(LiveNativeCharacterShadowPlan.Resolve(new[] { "000", "000" }, Catalog("000")));
            var a = Actor();
            var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => 1));
            owner.Right[1].Controller.ShadowType = FakeShadowController.Type.Projection;
            var shadows = owner.Left.Concat(owner.Right).ToArray();
            int children = a.actor.transform.childCount;
            Assert.That(owner.RealtimeShadowType, Is.EqualTo(LiveNativeCharacterShadowOwner.RealtimeShadowKind.HardShadow));
            Assert.That(owner.EnableRealtimeShadow, Is.False);
            Assert.That(owner.ApplyEnvironment(new EnvironmentCharacterShadowUpdateInfo {
                isValid = false, positionFlag = LiveCharaPositionFlag.All, softShadow = true }), Is.False);
            Assert.That(owner.HasEnvironmentState, Is.False);
            Assert.That(shadows.All(shadow => shadow.Controller.IsVisible), Is.True);
            Assert.That(owner.ApplyEnvironment(new EnvironmentCharacterShadowUpdateInfo {
                isValid = true, positionFlag = LiveCharaPositionFlag.All, softShadow = true }), Is.True);
            Assert.That(owner.HasEnvironmentState && owner.EnableRealtimeShadow, Is.True);
            Assert.That(owner.RealtimeShadowType, Is.EqualTo(LiveNativeCharacterShadowOwner.RealtimeShadowKind.SoftShadow));
            Assert.That(shadows.All(shadow => !shadow.Controller.IsVisible), Is.True);
            Assert.That(shadows.All(shadow => !shadow.Renderer.enabled && !shadow.Projection.Projector.enabled), Is.True);
            Assert.That(owner.Right[1].Controller.ShadowType, Is.EqualTo(FakeShadowController.Type.Projection));
            owner.TickAfterPose(1);
            Assert.That(shadows.All(shadow => !shadow.Controller.IsVisible), Is.True, "Pose tick cannot undo a held native environment write.");
            owner.ApplyEnvironment(new EnvironmentCharacterShadowUpdateInfo { isValid = true, positionFlag = 0 });
            Assert.That(owner.EnableRealtimeShadow, Is.False);
            Assert.That(owner.RealtimeShadowType, Is.EqualTo(LiveNativeCharacterShadowOwner.RealtimeShadowKind.HardShadow));
            Assert.That(shadows.All(shadow => shadow.Controller.IsVisible), Is.True);
            Assert.That(owner.Right[1].Renderer.enabled, Is.False);
            Assert.That(owner.Right[1].Projection.Projector.enabled, Is.True);
            Assert.That(a.actor.transform.childCount, Is.EqualTo(children), "Missing native soft-camera/receiver is not replaced by a generated proxy.");
            Assert.That(shadows.All(shadow => shadow.Root.activeSelf), Is.True);
        }
        [Test]
        public void EnvironmentAndActorVisibilityKeepNativeTransitionAndLastWriterSemantics()
        {
            var resources = ExplicitResources(LiveNativeCharacterShadowPlan.Resolve(Array.Empty<string>(), Catalog("000")));
            var a = Actor(); var owner = Own(new LiveNativeCharacterShadowOwner(0, a.actor, resources, LayerMap(), model => 1));
            var enabled = new EnvironmentCharacterShadowUpdateInfo { isValid = true, positionFlag = LiveCharaPositionFlag.All };
            owner.ApplyEnvironment(enabled);
            Assert.That(owner.Left[0].Controller.IsVisible, Is.False);
            a.actor.SetVisible(true); owner.SynchronizeVisibility();
            Assert.That(owner.Left[0].Controller.IsVisible, Is.False, "Repeated actor value is a native no-op.");
            a.actor.SetActiveModel(1);
            Assert.That(owner.EnableRealtimeShadow, Is.True);
            Assert.That(owner.Left[0].Controller.IsVisible, Is.True, "Dress switch calls ApplyVisible even without an actor-visible transition.");
            enabled.softShadow = true; owner.ApplyEnvironment(enabled);
            Assert.That(owner.Left[0].Controller.IsVisible, Is.True, "Type-only update cannot redeliver unchanged realtime-enabled gate.");
            a.actor.SetVisible(false); owner.SynchronizeVisibility();
            Assert.That(owner.Left[0].Controller.IsVisible, Is.False);
            owner.ApplyEnvironment(new EnvironmentCharacterShadowUpdateInfo { isValid = true, positionFlag = 0 });
            Assert.That(owner.Left[0].Controller.IsVisible, Is.True, "Native realtime disable writes inverse=true, not actorVisible AND inverse.");
            owner.TickAfterPose(1);
            Assert.That(owner.Left[0].Controller.IsVisible, Is.True);
            // A visibility write not yet flushed by the late pose still precedes this callback.
            a.actor.SetVisible(true);
            owner.ApplyEnvironment(enabled);
            owner.TickAfterPose(2);
            Assert.That(owner.Left[0].Controller.IsVisible, Is.False);
            a.actor.SetVisible(false); owner.SynchronizeVisibility();
            a.actor.SetVisible(true); owner.SynchronizeVisibility();
            Assert.That(owner.Left[0].Controller.IsVisible, Is.True);
        }
        [TestCase(false)]
        [TestCase(true)]
        public void EnvironmentUsesOriginalSlotMaskAndRetainsStateWithValidZeroShadows(bool authoredEmpty)
        {
            var a = Actor();
            var plan = LiveNativeCharacterShadowPlan.Resolve(authoredEmpty ? new[] { "", null } : null, Catalog("000"));
            var resources = Own(LiveNativeCharacterShadowResources.FromExplicitTemplates(plan,
                Array.Empty<LiveNativeCharacterShadowResources.Template>()));
            var owner = Own(new LiveNativeCharacterShadowOwner(19, a.actor, resources, LayerMap(), model => 1));
            int roots = a.actor.transform.childCount;
            owner.ApplyEnvironment(new EnvironmentCharacterShadowUpdateInfo { isValid = true,
                positionFlag = (LiveCharaPositionFlag)(1 << 18), softShadow = true });
            Assert.That(owner.EnableRealtimeShadow, Is.False);
            Assert.That(owner.RealtimeShadowType, Is.EqualTo(LiveNativeCharacterShadowOwner.RealtimeShadowKind.SoftShadow));
            owner.ApplyEnvironment(new EnvironmentCharacterShadowUpdateInfo { isValid = true,
                positionFlag = (LiveCharaPositionFlag)(1 << 19) });
            Assert.That(owner.EnableRealtimeShadow, Is.True);
            Assert.That(owner.RealtimeShadowType, Is.EqualTo(LiveNativeCharacterShadowOwner.RealtimeShadowKind.HardShadow));
            owner.ApplyEnvironment(new EnvironmentCharacterShadowUpdateInfo { isValid = false, positionFlag = 0, softShadow = true });
            Assert.That(owner.EnableRealtimeShadow, Is.True);
            Assert.That(owner.RealtimeShadowType, Is.EqualTo(LiveNativeCharacterShadowOwner.RealtimeShadowKind.HardShadow));
            a.actor.SetActiveModel(1); owner.TickAfterPose(1);
            Assert.That(owner.EnableRealtimeShadow, Is.True);
            Assert.That(owner.Left, Is.Empty); Assert.That(owner.Right, Is.Empty);
            Assert.That(owner.GetFootTransform(false), Is.SameAs(a.left[1]));
            Assert.That(a.actor.transform.childCount, Is.EqualTo(roots));
            owner.Dispose();
            Assert.Throws<InvalidOperationException>(() => owner.ApplyEnvironment(default));
        }
        [TestCase("ShadowCenter", 0, 1)] [TestCase("ShadowLeft", 0, 2)] [TestCase("ShadowRight", 0, 4)]
        [TestCase("ShadowBack", 0, 0xffff8)] [TestCase("ShadowOther", 0, 0xffffe)] [TestCase("ShadowColor", 0, 0xfffff)]
        [TestCase("Shadow", 8, 8)]
        public void ShadowTrackUsesNativeMaskAndZeroSemantics(string label, int input, int expected)
        {
            Assert.That(LiveNativeCharacterShadowOwner.TrySelectFlags(new BgColor1UpdateInfo {
                TimelineNameHash = LiveBgColor2Evaluator.NameHash(label), flags = input }, out int flags), Is.True);
            Assert.That(flags, Is.EqualTo(expected));
            Assert.That(LiveNativeCharacterShadowOwner.TrySelectFlags(new BgColor1UpdateInfo {
                TimelineNameHash = LiveBgColor2Evaluator.NameHash("Shadow"), flags = 0 }, out _), Is.False);
        }
    }
}
