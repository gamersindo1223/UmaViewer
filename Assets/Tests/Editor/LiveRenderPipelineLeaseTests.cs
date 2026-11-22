using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveRenderPipelineLeaseTests
    {
        static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        static readonly FieldInfo DataField = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", Flags);

        [UnityTest]
        public IEnumerator ClonesPreserveRendererIndicesFeaturesAndOriginalAssets()
        {
            var originalDefault = GraphicsSettings.defaultRenderPipeline;
            var originalQuality = QualitySettings.renderPipeline;
            var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(template, Is.Not.Null);
            var sourceData = (ScriptableRendererData[])DataField.GetValue(template);
            var sourceFeatures = sourceData.Select(data => data != null ? data.rendererFeatures.ToArray() : null).ToArray();
            var sourceJson = JsonUtility.ToJson(template);
            var owner = new GameObject("Owned pipeline test");
            var cameraObject = new GameObject("Owned pipeline camera", typeof(Camera));
            var camera = cameraObject.GetComponent<Camera>();
            camera.enabled = false;
            var cameraData = camera.GetUniversalAdditionalCameraData();
            var indexField = typeof(UniversalAdditionalCameraData).GetField("m_RendererIndex", Flags);
            int beforeIndex = (int)indexField.GetValue(cameraData);
            LiveRenderPipelineLease lease = null;
            try
            {
                lease = new LiveRenderPipelineLease(owner, template);
                var cloneData = (ScriptableRendererData[])DataField.GetValue(lease.Pipeline);
                Assert.That(cloneData.Length, Is.EqualTo(sourceData.Length));
                for (int i = 0; i < sourceData.Length; i++)
                {
                    if (sourceData[i] == null) { Assert.That(cloneData[i], Is.Null); continue; }
                    Assert.That(cloneData[i], Is.Not.SameAs(sourceData[i]));
                    Assert.That(cloneData[i].rendererFeatures.Count, Is.EqualTo(sourceFeatures[i].Length));
                    for (int j = 0; j < sourceFeatures[i].Length; j++)
                    {
                        Assert.That(cloneData[i].rendererFeatures[j], Is.Not.SameAs(sourceFeatures[i][j]));
                        Assert.That(cloneData[i].rendererFeatures[j].GetType(), Is.EqualTo(sourceFeatures[i][j].GetType()));
                    }
                }
                lease.BindCamera(camera);
                lease.Install();
                yield return null;
                Assert.That(lease.IsInstalled, Is.True);
                Assert.That(GraphicsSettings.currentRenderPipeline, Is.SameAs(lease.Pipeline));
                int visits = 0;
                lease.VisitRenderer(camera, (renderer, features) => { Assert.That(renderer, Is.Not.Null); visits++; });
                Assert.That(visits, Is.EqualTo(1));
                lease.Dispose(); lease.Dispose();
                yield return null;
                Assert.That(GraphicsSettings.defaultRenderPipeline, Is.SameAs(originalDefault));
                Assert.That(QualitySettings.renderPipeline, Is.SameAs(originalQuality));
                Assert.That((int)indexField.GetValue(cameraData), Is.EqualTo(beforeIndex));
                Assert.That(JsonUtility.ToJson(template), Is.EqualTo(sourceJson));
                for (int i = 0; i < sourceData.Length; i++)
                    if (sourceData[i] != null) Assert.That(sourceData[i].rendererFeatures, Is.EqualTo(sourceFeatures[i]));
            }
            finally
            {
                lease?.Dispose();
                Object.DestroyImmediate(cameraObject); Object.DestroyImmediate(owner);
            }
        }

        [Test]
        public void NativeRendererIsAppendedWithoutChangingOriginalIndicesOrSubmittingGeometryTwice()
        {
            var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(template, Is.Not.Null);
            var source = (ScriptableRendererData[])DataField.GetValue(template);
            var json = source.Select(data => data != null ? JsonUtility.ToJson(data) : null).ToArray();
            var owner = new GameObject("native renderer append fixture");
            var cameraObject = new GameObject("native renderer append camera", typeof(Camera));
            cameraObject.GetComponent<Camera>().enabled = false;
            LiveRenderPipelineLease lease = null;
            try
            {
                lease = new LiveRenderPipelineLease(owner, template);
                int originalIndex = lease.RendererIndex(cameraObject.GetComponent<Camera>());
                int nativeIndex = lease.AddSessionRenderer(originalIndex);
                var clones = (ScriptableRendererData[])DataField.GetValue(lease.Pipeline);
                Assert.That(nativeIndex, Is.EqualTo(source.Length));
                Assert.That(clones.Length, Is.EqualTo(source.Length + 1));
                Assert.That(lease.RendererIndex(cameraObject.GetComponent<Camera>()), Is.EqualTo(originalIndex));
                var native = clones[nativeIndex] as UniversalRendererData;
                Assert.That(native, Is.Not.Null);
                Assert.That(native.opaqueLayerMask.value, Is.Zero);
                Assert.That(native.transparentLayerMask.value, Is.Zero);
                Assert.That(native.depthPrimingMode, Is.EqualTo(DepthPrimingMode.Disabled));
                Assert.That(native.intermediateTextureMode, Is.EqualTo(IntermediateTextureMode.Always));
                Assert.That(native.rendererFeatures, Is.Empty);
                for (int i = 0; i < source.Length; i++)
                    if (source[i] != null) Assert.That(JsonUtility.ToJson(source[i]), Is.EqualTo(json[i]));
                lease.BindCamera(cameraObject.GetComponent<Camera>(), nativeIndex);
                Assert.That(lease.RendererIndex(cameraObject.GetComponent<Camera>()), Is.EqualTo(nativeIndex));
            }
            finally { lease?.Dispose(); Object.DestroyImmediate(cameraObject); Object.DestroyImmediate(owner); }
        }

        [Test]
        public void UnbindRestoresOnlyItsCameraAndRebindCapturesTheNewOriginalIndex()
        {
            using (var fixture = new CameraLifetimeFixture())
            {
                var lease = fixture.Lease;
                fixture.TargetData.SetRenderer(-1);
                fixture.OtherData.SetRenderer(0);
                lease.BindCamera(fixture.Target, 1); lease.BindCamera(fixture.Other, 1);
                lease.UnbindCamera(fixture.Target); lease.UnbindCamera(fixture.Target);
                Assert.That(fixture.TargetIndex, Is.EqualTo(-1), "Restore the raw default sentinel, not its resolved index.");
                Assert.That(fixture.OtherIndex, Is.EqualTo(1));
                Assert.That(fixture.Bindings.Contains(fixture.Target), Is.False);
                Assert.That(fixture.Bindings.Contains(fixture.Other), Is.True);

                fixture.TargetData.SetRenderer(1);
                lease.BindCamera(fixture.Target, 0);
                Assert.That(fixture.TargetIndex, Is.Zero);
                lease.UnbindCamera(fixture.Target);
                Assert.That(fixture.TargetIndex, Is.EqualTo(1), "A rebind must save its own original renderer.");
                fixture.TargetData.SetRenderer(0);
                lease.Dispose(); lease.UnbindCamera(fixture.Target);
                Assert.That(fixture.TargetIndex, Is.Zero, "Disposal must not restore an already detached camera.");
                Assert.That(fixture.OtherIndex, Is.Zero);
                Assert.That(fixture.Bindings, Is.Empty);
            }
        }

        [Test]
        public void UnbindAndDisposePreserveForeignRendererChanges()
        {
            using (var fixture = new CameraLifetimeFixture())
            {
                var lease = fixture.Lease;
                fixture.TargetData.SetRenderer(-1); fixture.OtherData.SetRenderer(-1);
                lease.BindCamera(fixture.Target, 1); lease.BindCamera(fixture.Other, 1);
                fixture.TargetData.SetRenderer(0);
                lease.UnbindCamera(fixture.Target); lease.UnbindCamera(fixture.Target);
                Assert.That(fixture.TargetIndex, Is.Zero);
                Assert.That(fixture.OtherIndex, Is.EqualTo(1));
                Assert.That(fixture.Bindings.Contains(fixture.Target), Is.False);
                lease.BindCamera(fixture.Target, 1);
                lease.UnbindCamera(fixture.Target);
                Assert.That(fixture.TargetIndex, Is.Zero, "Rebinding must capture the foreign owner's new original index.");
                fixture.OtherData.SetRenderer(0);
                lease.Dispose();
                Assert.That(fixture.TargetIndex, Is.Zero);
                Assert.That(fixture.OtherIndex, Is.Zero, "Disposal obeys the same conditional renderer restoration.");
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void UnbindDestroyedCameraOrAdditionalDataRemovesRegistrationAndPreservesOtherCamera(bool destroyCamera)
        {
            using (var fixture = new CameraLifetimeFixture())
            {
                var lease = fixture.Lease;
                fixture.TargetData.SetRenderer(-1); fixture.OtherData.SetRenderer(-1);
                lease.BindCamera(fixture.Target, 1); lease.BindCamera(fixture.Other, 1);
                // UACD.OnDestroy consults the installed project pipeline, not this uninstalled fixture.
                fixture.TargetData.SetRenderer(-1);
                if (destroyCamera) Object.DestroyImmediate(fixture.Target.gameObject);
                else Object.DestroyImmediate(fixture.TargetData);
                Assert.That(fixture.Target == null, Is.EqualTo(destroyCamera));
                Assert.That(ReferenceEquals(fixture.Target, null), Is.False);
                lease.UnbindCamera(fixture.Target); lease.UnbindCamera(fixture.Target);
                Assert.That(fixture.Bindings.Contains(fixture.Target), Is.False);
                Assert.That(fixture.Bindings.Count, Is.EqualTo(1));
                Assert.That(fixture.Bindings.Contains(fixture.Other), Is.True);
                Assert.That(fixture.OtherIndex, Is.EqualTo(1));
                if (!destroyCamera) Assert.That(fixture.Target.GetComponent<UniversalAdditionalCameraData>(), Is.Null);
                lease.Dispose(); lease.UnbindCamera(fixture.Target);
                Assert.That(fixture.OtherIndex, Is.EqualTo(-1));
            }
        }

        [Test]
        public void UnbindNullOrUnregisteredCameraDoesNotCreateCameraData()
        {
            using (var fixture = new CameraLifetimeFixture())
            {
                var unregistered = fixture.Camera("Unregistered pipeline camera");
                Assert.That(unregistered.GetComponent<UniversalAdditionalCameraData>(), Is.Null);
                fixture.Lease.BindCamera(fixture.Other, 1);
                fixture.Lease.UnbindCamera(null); fixture.Lease.UnbindCamera(unregistered);
                Assert.That(unregistered.GetComponent<UniversalAdditionalCameraData>(), Is.Null);
                Assert.That(fixture.Bindings.Count, Is.EqualTo(1));
                Assert.That(fixture.OtherIndex, Is.EqualTo(1));
                fixture.Lease.Dispose();
                fixture.Lease.UnbindCamera(null); fixture.Lease.UnbindCamera(unregistered);
                Assert.That(unregistered.GetComponent<UniversalAdditionalCameraData>(), Is.Null);
            }
        }

        [Test]
        public void ReflectionCameraDetachesRendererAndPostStateBeforeDestruction()
        {
            using (var fixture = new CameraLifetimeFixture())
            using (var registry = new LiveCameraPostRegistry(fixture.Owner, default))
            {
                fixture.TargetData.SetRenderer(-1); fixture.OtherData.SetRenderer(-1);
                fixture.TargetData.renderPostProcessing = true;
                var marker = registry.Bind(fixture.Target, LivePostCameraRole.Mirror);
                registry.Bind(fixture.Other, LivePostCameraRole.Main);
                var state = registry.State(fixture.Target); var other = registry.State(fixture.Other);
                fixture.Lease.BindCamera(fixture.Target, 1); fixture.Lease.BindCamera(fixture.Other, 1);
                int releases = 0;
                state.Releasing += () =>
                {
                    releases++;
                    Assert.That(fixture.Target != null, Is.True, "Explicit release must precede reflection camera destruction.");
                    Assert.That(fixture.TargetIndex, Is.EqualTo(-1));
                    Assert.That(fixture.Bindings.Contains(fixture.Target), Is.False);
                    Assert.That(registry.TryGet(fixture.Target, out _), Is.False);
                    Assert.That(registry.State(fixture.Other), Is.SameAs(other));
                    Assert.That(fixture.OtherIndex, Is.EqualTo(1));
                    registry.Unbind(fixture.Target);
                };
                fixture.Lease.UnbindCamera(fixture.Target); registry.Unbind(fixture.Target);
                Assert.That(releases, Is.EqualTo(1));
                Assert.That(state.Released, Is.True); Assert.That(other.Released, Is.False);
                Assert.That(marker.Role, Is.EqualTo(LivePostCameraRole.Mirror));
                Assert.That(LiveCameraBloomOwner.OwnsPostIdentity(fixture.Target), Is.True);
                Assert.That(fixture.TargetData.renderPostProcessing, Is.True);
                Object.DestroyImmediate(fixture.Target.gameObject);
                fixture.Lease.UnbindCamera(fixture.Target); registry.Unbind(fixture.Target);
                Assert.That(releases, Is.EqualTo(1));
                Assert.That(registry.State(fixture.Other), Is.SameAs(other));
                Assert.That(fixture.OtherIndex, Is.EqualTo(1));
            }
        }

        // Synthetic renderer maps exercise viewer ownership only; no project pipeline is installed.
        private sealed class CameraLifetimeFixture : IDisposable
        {
            private readonly List<Object> _objects = new List<Object>();
            private static readonly FieldInfo IndexField = typeof(UniversalAdditionalCameraData).GetField("m_RendererIndex", Flags);
            private static readonly FieldInfo BindingsField = typeof(LiveRenderPipelineLease).GetField("_cameraIndices", Flags);
            public readonly GameObject Owner;
            public readonly Camera Target, Other;
            public readonly UniversalAdditionalCameraData TargetData, OtherData;
            public readonly LiveRenderPipelineLease Lease;
            public int TargetIndex => (int)IndexField.GetValue(TargetData);
            public int OtherIndex => (int)IndexField.GetValue(OtherData);
            public IDictionary Bindings => (IDictionary)BindingsField.GetValue(Lease);
            public CameraLifetimeFixture()
            {
                try
                {
                    Owner = Own(new GameObject("Camera lifetime pipeline owner"));
                    Target = Camera("Camera lifetime target"); Other = Camera("Camera lifetime other");
                    TargetData = Target.GetUniversalAdditionalCameraData(); OtherData = Other.GetUniversalAdditionalCameraData();
                    var first = Own(ScriptableObject.CreateInstance<UniversalRendererData>());
                    var second = Own(ScriptableObject.CreateInstance<UniversalRendererData>());
                    var template = Own(ScriptableObject.CreateInstance<LiveOwnedPipelineAsset>());
                    DataField.SetValue(template, new ScriptableRendererData[] { first, second });
                    typeof(UniversalRenderPipelineAsset).GetField("m_DefaultRendererIndex", Flags).SetValue(template, 0);
                    Lease = new LiveRenderPipelineLease(Owner, template);
                }
                catch { Dispose(); throw; }
            }
            public Camera Camera(string name)
            {
                var camera = Own(new GameObject(name, typeof(Camera))).GetComponent<Camera>();
                camera.enabled = false; return camera;
            }
            private T Own<T>(T value) where T : Object
            { value.hideFlags = HideFlags.HideAndDontSave; _objects.Add(value); return value; }
            public void Dispose()
            {
                Lease?.Dispose();
                // Do not let synthetic indices release a running project renderer's borrowed targets.
                foreach (var value in _objects)
                    if (value is GameObject gameObject && gameObject != null)
                    {
                        var additional = gameObject.GetComponent<UniversalAdditionalCameraData>();
                        if (additional != null) additional.SetRenderer(-1);
                    }
                for (int i = _objects.Count - 1; i >= 0; i--)
                    if (_objects[i] != null) Object.DestroyImmediate(_objects[i]);
                _objects.Clear();
            }
        }

        [Test]
        public void PreparationFailureAndForeignPipelineReplacementNeverOverwriteOriginalOwners()
        {
            var originalDefault = GraphicsSettings.defaultRenderPipeline;
            var originalQuality = QualitySettings.renderPipeline;
            var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(template, Is.Not.Null);
            var owner = new GameObject("Pipeline preservation fixture");
            LiveRenderPipelineLease lease = null;
            var replacement = ScriptableObject.CreateInstance<LiveOwnedPipelineAsset>();
            try
            {
                lease = new LiveRenderPipelineLease(owner, template);
                Assert.That(GraphicsSettings.defaultRenderPipeline, Is.SameAs(originalDefault));
                Assert.That(QualitySettings.renderPipeline, Is.SameAs(originalQuality));
                Assert.Throws<InvalidOperationException>(() => lease.SetFeatures(0, new ScriptableRendererFeature[] { null }));
                lease.Install();
                GraphicsSettings.defaultRenderPipeline = replacement;
                QualitySettings.renderPipeline = originalQuality;
                Assert.Throws<InvalidOperationException>(() => lease.AssertCurrent());
                lease.Dispose();
                Assert.That(GraphicsSettings.defaultRenderPipeline, Is.SameAs(replacement));
                Assert.That(QualitySettings.renderPipeline, Is.SameAs(originalQuality));
            }
            finally
            {
                lease?.Dispose();
                // This fixture owns the replacement assignment; production Dispose must not restore it.
                GraphicsSettings.defaultRenderPipeline = originalDefault;
                QualitySettings.renderPipeline = originalQuality;
                Object.DestroyImmediate(replacement); Object.DestroyImmediate(owner);
            }
        }
    }
}
