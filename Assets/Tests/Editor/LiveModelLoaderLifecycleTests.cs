using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveModelLoaderLifecycleTests
    {
        readonly List<Object> owned = new List<Object>();
        LiveLoadedModelParts loaded;
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        [TearDown] public void TearDown()
        {
            loaded?.Dispose(); loaded = null;
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        [Test]
        public void CompleteLoaderFinalizationCapturesReparentedAndLateMaterialRenderers()
        {
            var assets = LiveModelPlanTests.BaseAssets();
            var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, assets)).Models[0];
            var body = Own(new GameObject("BodyPrefab"));
            var sourceRenderer = Own(new GameObject("M_Body")).AddComponent<MeshRenderer>(); sourceRenderer.transform.SetParent(body.transform, false);
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures"); Assert.That(shader, Is.Not.Null);
            sourceRenderer.sharedMaterial = Own(new Material(shader) { name = plan.BodyMaterialName });
            var head = Own(new GameObject("HeadPrefab"));
            var originals = new Dictionary<string, Object[]> {
                [plan.AssetKey(LiveModelResourceRole.Body)] = new Object[] { body },
                [plan.AssetKey(LiveModelResourceRole.Head)] = new Object[] { head }
            };
            foreach (var texture in plan.Textures)
                if (texture.DryKey != null) originals[texture.DryKey] = new Object[] { Own(new Texture2D(1, 1) { name = texture.DryKey }) };
            var parent = Own(new GameObject("Actor"));
            Renderer extra = null; Material beforeConsumer = null; Material originalExtra = Own(new Material(shader) { name = "late_manga" });
            loaded = LiveNativeModelLoader.Load(plan, new CharaEntry { Id = 1001, Name = "fixture" }, parent.transform, assets,
                (container, entry, role, instance) => { }, parts =>
                {
                    var renderer = parts.AllRenderers.Single(); renderer.transform.SetParent(parts.Container.transform, false);
                    var go = Own(new GameObject("MangaCreatedByFinalizer")); go.transform.SetParent(parts.Container.transform, false);
                    extra = go.AddComponent<MeshRenderer>(); extra.sharedMaterial = originalExtra;
                    parts.PrepareRendererRoot(go.transform, LiveModelResourceRole.Head);
                    beforeConsumer = extra.sharedMaterial;
                }, readAssets: entry => originals[entry.Name], sharedShaders: LiveModelMaterialBindingTests.ReferenceShaders());
            Assert.That(loaded.AllRenderers.Count, Is.EqualTo(2)); Assert.That(loaded.AllRenderers, Does.Contain(extra));
            Assert.That(loaded.RenderersByPart[LiveModelResourceRole.Head], Does.Contain(extra));
            Assert.That(loaded.RenderersByPart[LiveModelResourceRole.Body].Single().transform.parent, Is.SameAs(loaded.Container.transform));
            Assert.That(extra.sharedMaterial, Is.SameAs(beforeConsumer), "Finalize and subsequent scans must not strand facial cached materials.");
            loaded.RefreshRenderers(); Assert.That(extra.sharedMaterial, Is.SameAs(beforeConsumer));
            Assert.That(sourceRenderer.sharedMaterial.name, Is.EqualTo(plan.BodyMaterialName));
            loaded.Dispose(); Assert.That(parent.transform.childCount, Is.Zero);
        }
        [Test]
        public void FailedNativeFinalizerRollsBackRootAndAllMaterialLeases()
        {
            var assets = LiveModelPlanTests.BaseAssets();
            var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, assets)).Models[0];
            var body = Own(new GameObject("BodyPrefab"));
            var renderer = Own(new GameObject("M_Body")).AddComponent<MeshRenderer>(); renderer.transform.SetParent(body.transform, false);
            var original = Own(new Material(Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures")) { name = plan.BodyMaterialName }); renderer.sharedMaterial = original;
            var head = Own(new GameObject("HeadPrefab"));
            var originals = new Dictionary<string, Object[]> { [plan.AssetKey(LiveModelResourceRole.Body)] = new Object[] { body },
                [plan.AssetKey(LiveModelResourceRole.Head)] = new Object[] { head } };
            foreach (var texture in plan.Textures)
                if (texture.DryKey != null) originals[texture.DryKey] = new Object[] { Own(new Texture2D(1, 1)) };
            var parent = Own(new GameObject("Actor"));
            Assert.Throws<InvalidOperationException>(() => LiveNativeModelLoader.Load(plan, new CharaEntry { Id = 1001 }, parent.transform, assets,
                (container, entry, role, instance) => { }, parts => { throw new InvalidOperationException("finalizer fixture"); },
                readAssets: entry => originals[entry.Name], sharedShaders: LiveModelMaterialBindingTests.ReferenceShaders()));
            Assert.That(parent.transform.childCount, Is.Zero); Assert.That(renderer.sharedMaterial, Is.SameAs(original));
        }
    }
}
