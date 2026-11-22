using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Viewer lifetime contracts only. Sparse ordinals and cameras are synthetic test inputs.
    public sealed class LiveCameraPostRegistryLifetimeTests
    {
        [Test]
        public void UnbindDetachesBeforeReleasingAndRebindsWithoutCompactingSourceOrdinals()
        {
            using (var fixture = new Fixture())
            {
                var registry = fixture.Registry;
                var data = fixture.Target.GetUniversalAdditionalCameraData(); data.renderPostProcessing = true;
                var otherData = fixture.Other.GetUniversalAdditionalCameraData(); otherData.renderPostProcessing = true;
                var marker = registry.Bind(fixture.Target, LivePostCameraRole.Inset, 3);
                var otherMarker = registry.Bind(fixture.Other, LivePostCameraRole.Inset, 7);
                var state = registry.State(fixture.Target); var other = registry.State(fixture.Other);
                int releases = 0, otherReleases = 0;
                other.Releasing += () => otherReleases++;
                state.Releasing += () =>
                {
                    releases++;
                    Assert.That(fixture.Target != null, Is.True);
                    Assert.That(state.Released, Is.True);
                    Assert.That(fixture.Cameras.ContainsKey(fixture.Target), Is.False);
                    Assert.That(registry.TryGet(fixture.Target, out _), Is.False);
                    Assert.That(registry.TryGetSource(3, out _), Is.False);
                    Assert.That(ReferenceEquals(registry.Sources[3], null), Is.True);
                    Assert.That(registry.State(fixture.Other), Is.SameAs(other));
                    registry.Unbind(fixture.Target);
                };
                registry.Unbind(fixture.Target); registry.Unbind(fixture.Target);
                Assert.That(releases, Is.EqualTo(1)); Assert.That(otherReleases, Is.Zero);
                Assert.That(other.Released, Is.False); Assert.That(registry.IsDisposed, Is.False);
                Assert.That(registry.Sources.Count, Is.EqualTo(8));
                Assert.That(registry.Sources[0], Is.Null); Assert.That(registry.Sources[6], Is.Null);
                Assert.That(registry.Sources[7], Is.SameAs(otherMarker));
                Assert.That(registry.TryGetSource(7, out var retained), Is.True); Assert.That(retained, Is.SameAs(other));
                Assert.That(data.renderPostProcessing, Is.True); Assert.That(otherData.renderPostProcessing, Is.False);
                Assert.That(fixture.Target.GetComponent<LiveCameraBloomOwner>(), Is.SameAs(marker));
                Assert.That(marker.Role, Is.EqualTo(LivePostCameraRole.Inset)); Assert.That(marker.WasPostBound, Is.True);
                Assert.That(marker.TryGetPostState(out var tombstone), Is.False); Assert.That(tombstone, Is.SameAs(state));
                Assert.That(LiveCameraBloomOwner.OwnsPostIdentity(fixture.Target), Is.True);
                Assert.That(LiveBloomRenderFeature.TryGetRenderParameters(fixture.Target, true, out _, out _), Is.False);

                var reboundMarker = registry.Bind(fixture.Target, LivePostCameraRole.Inset, 3);
                var rebound = registry.State(fixture.Target); int reboundReleases = 0;
                rebound.Releasing += () => reboundReleases++;
                Assert.That(reboundMarker, Is.SameAs(marker)); Assert.That(rebound, Is.Not.SameAs(state));
                Assert.That(rebound.Released, Is.False); Assert.That(rebound.SourceOrdinal, Is.EqualTo(3));
                Assert.That(data.renderPostProcessing, Is.False);
                Assert.That(registry.TryGetSource(3, out var source), Is.True); Assert.That(source, Is.SameAs(rebound));
                registry.Unbind(fixture.Target); registry.Dispose(); registry.Unbind(fixture.Target);
                Assert.That(releases, Is.EqualTo(1)); Assert.That(reboundReleases, Is.EqualTo(1));
                Assert.That(otherReleases, Is.EqualTo(1)); Assert.That(data.renderPostProcessing, Is.True);
                Assert.That(otherData.renderPostProcessing, Is.True);
            }
        }

        [Test]
        public void UnbindDoesNotClearSourceOrdinalReplacedByAnotherMarker()
        {
            using (var fixture = new Fixture())
            {
                var registry = fixture.Registry;
                registry.Bind(fixture.Target, LivePostCameraRole.Inset, 3);
                var otherMarker = registry.Bind(fixture.Other, LivePostCameraRole.Inset, 7);
                var state = registry.State(fixture.Target); var other = registry.State(fixture.Other);
                // Simulate a slot reassignment independently of the stale camera registration.
                ((IList<LiveCameraBloomOwner>)registry.Sources)[3] = otherMarker;
                registry.Unbind(fixture.Target);
                Assert.That(state.Released, Is.True); Assert.That(other.Released, Is.False);
                Assert.That(fixture.Cameras.ContainsKey(fixture.Target), Is.False);
                Assert.That(registry.Sources[3], Is.SameAs(otherMarker));
                Assert.That(registry.Sources[7], Is.SameAs(otherMarker));
                Assert.That(registry.TryGetSource(3, out var source), Is.True); Assert.That(source, Is.SameAs(other));
                Assert.That(registry.State(fixture.Other), Is.SameAs(other));
            }
        }

        [Test]
        public void UnbindClearsStaleSourceWithoutReleasingForeignMarkerOwner()
        {
            using (var fixture = new Fixture())
            using (var foreign = new LiveCameraPostRegistry(fixture.Own(new GameObject("Foreign post owner")), default))
            {
                var registry = fixture.Registry;
                var data = fixture.Target.GetUniversalAdditionalCameraData(); data.renderPostProcessing = true;
                var marker = registry.Bind(fixture.Target, LivePostCameraRole.Inset, 3);
                registry.Bind(fixture.Other, LivePostCameraRole.Main);
                var oldState = registry.State(fixture.Target); var other = registry.State(fixture.Other);
                marker.Release(fixture.Owner);
                Assert.That(oldState.Released, Is.True);
                Assert.That(foreign.Bind(fixture.Target, LivePostCameraRole.Inset, 5), Is.SameAs(marker));
                var replacement = foreign.State(fixture.Target); int releases = 0;
                replacement.Releasing += () => releases++;
                registry.Unbind(fixture.Target); registry.Unbind(fixture.Target);
                Assert.That(registry.TryGet(fixture.Target, out _), Is.False);
                Assert.That(ReferenceEquals(registry.Sources[3], null), Is.True);
                Assert.That(foreign.State(fixture.Target), Is.SameAs(replacement));
                Assert.That(foreign.Sources[5], Is.SameAs(marker));
                Assert.That(replacement.Released, Is.False); Assert.That(releases, Is.Zero);
                Assert.That(data.renderPostProcessing, Is.False, "An old registry must not restore another owner's post flag.");
                Assert.That(registry.State(fixture.Other), Is.SameAs(other));
                registry.Dispose();
                Assert.That(replacement.Released, Is.False); Assert.That(releases, Is.Zero);
                foreign.Unbind(fixture.Target);
                Assert.That(releases, Is.EqualTo(1)); Assert.That(data.renderPostProcessing, Is.True);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void UnbindDestroyedCameraRemovesManagedReferencesAndPermitsSourceReuse(bool destroyGameObject)
        {
            using (var fixture = new Fixture())
            {
                var registry = fixture.Registry;
                var marker = registry.Bind(fixture.Target, LivePostCameraRole.Inset, 3);
                registry.Bind(fixture.Other, LivePostCameraRole.Inset, 7);
                var state = registry.State(fixture.Target); var other = registry.State(fixture.Other);
                int releases = 0; state.Releasing += () => releases++;
                if (destroyGameObject) Object.DestroyImmediate(fixture.Target.gameObject);
                else
                {
                    // URP's additional data requires Camera; remove the dependency first.
                    Object.DestroyImmediate(fixture.Target.GetUniversalAdditionalCameraData());
                    Object.DestroyImmediate(fixture.Target);
                    Assert.That(marker != null, Is.True); Assert.That(state.Released, Is.False);
                }
                Assert.That(fixture.Target == null, Is.True);
                Assert.That(ReferenceEquals(fixture.Target, null), Is.False);
                Assert.That(ReferenceEquals(registry.Sources[3], marker), Is.True);
                registry.Unbind(fixture.Target); registry.Unbind(fixture.Target);
                Assert.That(fixture.Cameras.ContainsKey(fixture.Target), Is.False);
                Assert.That(fixture.Cameras.Count, Is.EqualTo(1));
                Assert.That(ReferenceEquals(registry.Sources[3], null), Is.True, "Clear the managed reference, not just Unity fake-null.");
                Assert.That(state.Released, Is.True); Assert.That(releases, Is.EqualTo(1));
                Assert.That(other.Released, Is.False); Assert.That(registry.State(fixture.Other), Is.SameAs(other));
                Assert.That(registry.TryGetSource(7, out var source), Is.True); Assert.That(source, Is.SameAs(other));

                var replacement = fixture.Camera("Replacement post camera");
                var replacementMarker = registry.Bind(replacement, LivePostCameraRole.Inset, 3);
                var replacementState = registry.State(replacement);
                registry.Unbind(fixture.Target);
                Assert.That(registry.Sources[3], Is.SameAs(replacementMarker));
                Assert.That(registry.State(replacement), Is.SameAs(replacementState));
                Assert.That(replacementState.Released, Is.False); Assert.That(registry.Sources.Count, Is.EqualTo(8));
            }
        }

        [Test]
        public void UnbindNullUnregisteredOrDisposedCameraIsANoOp()
        {
            using (var fixture = new Fixture())
            {
                var registry = fixture.Registry;
                registry.Bind(fixture.Other, LivePostCameraRole.Main);
                var state = registry.State(fixture.Other); int releases = 0;
                state.Releasing += () => releases++;
                registry.Unbind(null); registry.Unbind(fixture.Target);
                Assert.That(fixture.Target.GetComponent<LiveCameraBloomOwner>(), Is.Null);
                Assert.That(fixture.Target.GetComponent<UniversalAdditionalCameraData>(), Is.Null);
                Assert.That(registry.State(fixture.Other), Is.SameAs(state));
                Assert.That(fixture.Cameras.Count, Is.EqualTo(1)); Assert.That(releases, Is.Zero);
                registry.Dispose(); registry.Unbind(null); registry.Unbind(fixture.Target); registry.Unbind(fixture.Other);
                Assert.That(fixture.Cameras, Is.Empty); Assert.That(registry.Sources, Is.Empty);
                Assert.That(releases, Is.EqualTo(1));
                Assert.Throws<ObjectDisposedException>(() => registry.Bind(fixture.Target, LivePostCameraRole.Mirror));
            }
        }

        private sealed class Fixture : IDisposable
        {
            private readonly List<Object> _objects = new List<Object>();
            private static readonly FieldInfo CamerasField = typeof(LiveCameraPostRegistry).GetField("_cameras", BindingFlags.Instance | BindingFlags.NonPublic);
            public readonly GameObject Owner;
            public readonly Camera Target, Other;
            public readonly LiveCameraPostRegistry Registry;
            public Dictionary<Camera, LiveCameraBloomOwner> Cameras => (Dictionary<Camera, LiveCameraBloomOwner>)CamerasField.GetValue(Registry);
            public Fixture()
            {
                try
                {
                    Owner = Own(new GameObject("Post registry lifetime owner"));
                    Target = Camera("Post registry target"); Other = Camera("Post registry other");
                    Registry = new LiveCameraPostRegistry(Owner, default);
                }
                catch { Dispose(); throw; }
            }
            public Camera Camera(string name)
            {
                var camera = Own(new GameObject(name, typeof(Camera))).GetComponent<Camera>();
                camera.enabled = false; return camera;
            }
            public T Own<T>(T value) where T : Object
            { value.hideFlags = HideFlags.HideAndDontSave; _objects.Add(value); return value; }
            public void Dispose()
            {
                Registry?.Dispose();
                for (int i = _objects.Count - 1; i >= 0; i--)
                    if (_objects[i] != null) Object.DestroyImmediate(_objects[i]);
                _objects.Clear();
            }
        }
    }
}
