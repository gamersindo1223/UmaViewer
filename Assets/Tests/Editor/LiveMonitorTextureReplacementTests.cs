using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class LiveMonitorTextureReplacementTests
{
    private readonly List<Object> objects = new List<Object>();
    private T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    private Texture2D Texture() => Own(new Texture2D(2, 2));
    private Material Material(string name)
    {
        var shader = Shader.Find("Hidden/UmaViewerTests/MonitorProperties");
        Assert.That(shader, Is.Not.Null, "The existing monitor property fixture must be imported.");
        var material = Own(new Material(shader) { name = name });
        foreach (var property in material.GetTexturePropertyNames()) material.SetTexture(property, null);
        return material;
    }
    private Renderer Renderer(Material material)
    {
        var renderer = Own(new GameObject(material.name)).AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material; return renderer;
    }
    private LiveMonitorBinding Bind(LiveMonitorSourceContext context, Renderer renderer, Material source, bool duplicate = false)
    {
        var info = new MovieMaterialController.MovieMaterialInfo { MovieMaterial = source };
        var binding = new LiveMonitorBinding(duplicate ? new[] { info, info } : new[] { info }, context, null);
        try { binding.Capture(renderer.gameObject, null); binding.Bind(); return binding; }
        catch { binding.Dispose(); throw; }
    }
    private LiveTimelineControl Control()
    {
        var control = Own(new GameObject("monitor transaction timeline")).AddComponent<LiveTimelineControl>();
        control.data = Own(ScriptableObject.CreateInstance<LiveTimelineData>());
        var sheet = Own(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>());
        sheet.monitorCameraPosKeys.Add(new LiveTimelineMonitorCameraPositionData());
        control.data.worksheetList = new List<LiveTimelineWorkSheet> { sheet }; return control;
    }
    private RenderTexture Target(int width, int height, string name)
    {
        var texture = Own(new RenderTexture(width, height, 0) { name = name });
        Assert.That(texture.Create(), Is.True, "The resize integration test requires a real render target; an unavailable GPU is not a pass.");
        return texture;
    }
    private static LiveMonitorCameraSettings CameraSettings() => new LiveMonitorCameraSettings
    { Near = .1f, Far = 20, Fov = 30, LocalScale = Vector3.one, LocalRotation = Quaternion.identity, Rect = new Rect(0, 0, 1, 1) };
    private static void ApplyIdle(LiveMonitorBinding binding)
    {
        var info = new MonitorControlUpdateInfo { dispID = -1 }; binding.Apply(ref info);
    }
    [TearDown]
    public void TearDown()
    {
        for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        objects.Clear();
    }

    private sealed class Witness : ILiveRenderResizeTransaction
    {
        private readonly string name;
        private readonly List<string> trace;
        public Action OnCommit, OnRollback;
        public bool HasChanges => true;
        public bool Completed, Disposed;
        public Witness(string name = "downstream", List<string> trace = null) { this.name = name; this.trace = trace; }
        public void Validate() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Validate); trace?.Add(name + ".validate"); }
        public void Commit() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Commit); trace?.Add(name + ".commit"); OnCommit?.Invoke(); }
        public void Rollback() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Rollback); trace?.Add(name + ".rollback"); OnRollback?.Invoke(); }
        public void Complete() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Complete); trace?.Add(name + ".complete"); Completed = true; }
        public void Dispose() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Dispose); trace?.Add(name + ".dispose"); Disposed = true; }
    }

    [Test]
    public void SavedMainFalseToTrueDownstreamFailureRestoresOnlyFormerlyOldSlots()
    {
        var context = new LiveMonitorSourceContext(); var control = Control();
        var source = Material("saved main display"); var renderer = Renderer(source);
        using (var monitor = new LiveMonitorSession(control, context, new Vector2Int(128, 72), false, true, "", CameraSettings(), Target))
        using (var binding = Bind(context, renderer, source, true))
        {
            var material = binding.BorrowOwnedMaterial(renderer);
            var saved = context.SavedMainCameraTexture; var published = context.MonitorTextures[0]; var camera = monitor.SourceTexture(0);
            material.mainTexture = saved; material.SetTexture("_Named", saved); material.SetTexture("_FadeTex", published);
            Assert.That(material.GetTexture("_FilterTex"), Is.Null);
            var failure = new InvalidOperationException("later framebuffer failure");
            using (var resize = monitor.PrepareResize(new Vector2Int(257, 143), true, false))
            {
                var afterPublished = resize.PublishedTexture(0); var afterCamera = resize.SourceTexture(0);
                Assert.That(resize.SavedMain, Is.Null);
                Assert.That(material.mainTexture, Is.SameAs(saved), "Preparation is unpublished.");
                var downstream = new Witness { OnCommit = () =>
                {
                    Assert.That(context.IsMonitor, Is.True);
                    Assert.That(context.SavedMainCameraTexture, Is.Null);
                    Assert.That(material.mainTexture, Is.Null); Assert.That(material.GetTexture("_Named"), Is.Null);
                    Assert.That(material.GetTexture("_FadeTex"), Is.SameAs(afterPublished));
                    Assert.That(material.GetTexture("_FilterTex"), Is.Null);
                    Assert.That(saved.IsCreated() && published.IsCreated(), Is.True, "No child may retire the old generation early.");
                    Assert.Throws<InvalidOperationException>(() => resize.Complete());
                    Assert.Throws<InvalidOperationException>(() => resize.Dispose());
                    Assert.Throws<InvalidOperationException>(() => binding.Dispose());
                    foreach (var child in resize.Children)
                    {
                        Assert.Throws<InvalidOperationException>(() => child.Complete());
                        Assert.Throws<InvalidOperationException>(() => child.Dispose());
                    }
                    throw failure;
                } };
                Assert.That(Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(resize, downstream)), Is.SameAs(failure));
                Assert.That(afterPublished == null && afterCamera == null, Is.True);
                Assert.That(downstream.Completed, Is.False);
            }
            Assert.That(context.IsMonitor, Is.False); Assert.That(context.SavedMainCameraTexture, Is.SameAs(saved));
            Assert.That(context.MonitorTextures[0], Is.SameAs(published)); Assert.That(monitor.SourceTexture(0), Is.SameAs(camera));
            Assert.That(monitor.Cameras[0].targetTexture, Is.SameAs(camera)); Assert.That(monitor.ResourceGeneration, Is.EqualTo(1));
            Assert.That(material.mainTexture, Is.SameAs(saved)); Assert.That(material.GetTexture("_Named"), Is.SameAs(saved));
            Assert.That(material.GetTexture("_FadeTex"), Is.SameAs(published)); Assert.That(material.GetTexture("_FilterTex"), Is.Null);
            Assert.That(saved.IsCreated() && published.IsCreated() && camera.IsCreated(), Is.True);
            ApplyIdle(binding); binding.Bind();
            using (var resize = monitor.PrepareResize(new Vector2Int(257, 143), true, false))
                Assert.That(LiveRenderResizeTransaction.Apply(resize), Is.True);
            Assert.That(saved == null, Is.True); Assert.That(material.mainTexture, Is.Null);
            Assert.That(material.GetTexture("_Named"), Is.Null); Assert.That(material.GetTexture("_FilterTex"), Is.Null);
            Assert.That(material.GetTexture("_FadeTex"), Is.SameAs(context.MonitorTextures[0]));
        }
    }

    [Test]
    public void NullRollbackPreservesForeignTextureAndRendererReplacements()
    {
        var context = new LiveMonitorSourceContext(); var old = Texture(); var foreignTexture = Texture();
        var source = Material("foreign display"); var first = Renderer(source); var second = Renderer(source);
        var foreignMaterial = Material("foreign renderer owner");
        using (var binding = new LiveMonitorBinding(new[] { new MovieMaterialController.MovieMaterialInfo { MovieMaterial = source } }, context, null))
        {
            binding.Capture(first.gameObject, null); binding.Capture(second.gameObject, null); binding.Bind();
            var material = binding.BorrowOwnedMaterial(first); var detached = binding.BorrowOwnedMaterial(second);
            foreach (var value in new[] { material, detached }) { value.mainTexture = old; value.SetTexture("_Named", old); }
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, null))
            {
                var downstream = new Witness { OnCommit = () =>
                {
                    Assert.That(material.mainTexture, Is.Null); Assert.That(detached.mainTexture, Is.Null);
                    material.SetTexture("_Named", foreignTexture);
                    second.sharedMaterial = foreignMaterial;
                    throw new InvalidOperationException("foreign owner witness");
                } };
                Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(replacement, downstream));
            }
            Assert.That(material.mainTexture, Is.SameAs(old)); Assert.That(material.GetTexture("_Named"), Is.SameAs(foreignTexture));
            Assert.That(material.GetTexture("_FilterTex"), Is.Null);
            Assert.That(second.sharedMaterial, Is.SameAs(foreignMaterial));
            Assert.That(detached.mainTexture, Is.Null, "A detached material no longer has this live lease's ownership.");
            Assert.That(detached.GetTexture("_Named"), Is.Null);
        }
        Assert.That(first.sharedMaterial, Is.SameAs(source)); Assert.That(second.sharedMaterial, Is.SameAs(foreignMaterial));
    }

    [Test]
    public void SnapshotRejectsForeignChangesBeforeCommitAndNeverSelectsOriginalNull()
    {
        var context = new LiveMonitorSourceContext(); var old = Texture(); var after = Texture(); var foreign = Texture();
        var source = Material("snapshot display"); var renderer = Renderer(source);
        using (var binding = Bind(context, renderer, source))
        {
            var material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = old;
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, after))
            {
                material.mainTexture = foreign;
                Assert.Throws<InvalidOperationException>(() => replacement.Commit());
                Assert.That(material.mainTexture, Is.SameAs(foreign));
            }
            material.mainTexture = old;
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, null))
            {
                replacement.Commit(); material.SetTexture("_Named", foreign); replacement.Rollback();
                Assert.That(material.mainTexture, Is.SameAs(old)); Assert.That(material.GetTexture("_Named"), Is.SameAs(foreign));
                Assert.That(material.GetTexture("_FilterTex"), Is.Null);
                Assert.Throws<InvalidOperationException>(() => replacement.Validate());
                Assert.Throws<InvalidOperationException>(() => replacement.Commit());
                Assert.Throws<InvalidOperationException>(() => replacement.Complete());
                Assert.Throws<InvalidOperationException>(() => ApplyIdle(binding));
            }
            material.SetTexture("_Named", null);
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, null, after))
            {
                Assert.That(replacement.HasChanges, Is.False); Assert.That(LiveRenderResizeTransaction.Apply(replacement), Is.False);
            }
            Assert.That(material.mainTexture, Is.SameAs(old)); Assert.That(material.GetTexture("_Named"), Is.Null);
        }
    }

    [Test]
    public void SiblingPublishedAndSavedTokensKeepBindingFrozenUntilBothDispose()
    {
        var context = new LiveMonitorSourceContext(); var published = Texture(); var saved = Texture(); var after = Texture();
        var source = Material("sibling display"); var renderer = Renderer(source);
        using (var binding = Bind(context, renderer, source))
        {
            var material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = published; material.SetTexture("_Named", saved);
            using (var first = LiveMonitorBinding.PrepareReplacement(context, published, after))
            using (var second = LiveMonitorBinding.PrepareReplacement(context, saved, null))
            {
                Assert.Throws<InvalidOperationException>(() => ApplyIdle(binding));
                Assert.Throws<InvalidOperationException>(() => binding.Bind());
                Assert.Throws<InvalidOperationException>(() => binding.Dispose());
                Assert.Throws<InvalidOperationException>(() => context.ReplaceTexture(published, null));
                Assert.That(material.mainTexture, Is.SameAs(published)); Assert.That(material.GetTexture("_Named"), Is.SameAs(saved));
                first.Commit(); second.Commit();
                Assert.That(material.mainTexture, Is.SameAs(after)); Assert.That(material.GetTexture("_Named"), Is.Null);
                second.Rollback(); second.Dispose();
                Assert.That(material.GetTexture("_Named"), Is.SameAs(saved));
                Assert.Throws<InvalidOperationException>(() => ApplyIdle(binding));
                first.Complete();
                Assert.Throws<InvalidOperationException>(() => binding.Dispose(), "Complete alone does not release the preparation reservation.");
                first.Dispose();
            }
            ApplyIdle(binding); binding.Bind();
            Assert.That(material.mainTexture, Is.SameAs(after)); Assert.That(material.GetTexture("_Named"), Is.SameAs(saved));
        }
    }

    [Test]
    public void PreviousTransactionalChainCommitsFirstAndRollsBackAfterOwnExactSlots()
    {
        var trace = new List<string>(); var context = new LiveMonitorSourceContext(); var old = Texture();
        var source = Material("chain display"); var renderer = Renderer(source); Material material = null; Texture external = old;
        var previous = new Witness("previous", trace)
        {
            OnCommit = () => { Assert.That(material.mainTexture, Is.SameAs(old)); external = null; },
            OnRollback = () => { Assert.That(material.mainTexture, Is.SameAs(old)); external = old; }
        };
        Action<Texture, Texture> opaque = (before, after) => Assert.Fail("A supplied transactional adapter must represent this chain without invoking the opaque action too.");
        Func<Texture, Texture, ILiveRenderResizeTransaction> prepare = (before, after) =>
        { Assert.That(before, Is.SameAs(old)); Assert.That(after, Is.Null); return previous; };
        context.ReplaceTexture = opaque; context.PrepareTextureReplacement = prepare;
        using (var binding = Bind(context, renderer, source))
        {
            material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = old;
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, null))
            {
                var downstream = new Witness("downstream", trace) { OnCommit = () =>
                {
                    Assert.That(material.mainTexture, Is.Null); Assert.That(external, Is.Null); Assert.That(previous.Completed, Is.False);
                    throw new InvalidOperationException("chain failure");
                } };
                Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(replacement, downstream));
                Assert.That(previous.Completed, Is.False); Assert.That(previous.Disposed, Is.True);
            }
            Assert.That(material.mainTexture, Is.SameAs(old)); Assert.That(external, Is.SameAs(old));
            Assert.That(trace.IndexOf("previous.commit"), Is.LessThan(trace.IndexOf("downstream.commit")));
            Assert.That(trace.IndexOf("downstream.rollback"), Is.LessThan(trace.IndexOf("previous.rollback")));
        }
        Assert.That(context.ReplaceTexture, Is.SameAs(opaque)); Assert.That(context.PrepareTextureReplacement, Is.SameAs(prepare));
    }

    [Test]
    public void SharedBindingChainDoesNotDoubleRestoreAnOverlappingSlot()
    {
        var context = new LiveMonitorSourceContext(); var old = Texture(); var source = Material("shared display"); var renderer = Renderer(source);
        using (var first = Bind(context, renderer, source, true))
        {
            var firstAction = context.ReplaceTexture; var firstPrepare = context.PrepareTextureReplacement;
            using (var second = Bind(context, renderer, source, true))
            {
                var material = first.BorrowOwnedMaterial(renderer); Assert.That(second.BorrowOwnedMaterial(renderer), Is.SameAs(material));
                material.mainTexture = old; material.SetTexture("_Named", old);
                using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, null))
                {
                    var downstream = new Witness { OnCommit = () =>
                    {
                        Assert.That(material.mainTexture, Is.Null); Assert.That(material.GetTexture("_Named"), Is.Null);
                        throw new InvalidOperationException("overlap failure");
                    } };
                    Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(replacement, downstream));
                }
                Assert.That(material.mainTexture, Is.SameAs(old)); Assert.That(material.GetTexture("_Named"), Is.SameAs(old));
                Assert.That(material.GetTexture("_FilterTex"), Is.Null);
                ApplyIdle(first); ApplyIdle(second);
            }
            Assert.That(context.ReplaceTexture, Is.SameAs(firstAction)); Assert.That(context.PrepareTextureReplacement, Is.SameAs(firstPrepare));
        }
        Assert.That(context.ReplaceTexture, Is.Null); Assert.That(context.PrepareTextureReplacement, Is.Null);
    }

    [Test]
    public void OpaqueLegacyChainRequiresFreshNonNullTargetAndPreparationFailureUnfreezesBinding()
    {
        var context = new LiveMonitorSourceContext(); var old = Texture(); var after = Texture(); Texture external = old;
        var swaps = new List<(Texture before, Texture after)>();
        context.ReplaceTexture = (before, replacement) => { swaps.Add((before, replacement)); if (external == before) external = replacement; };
        var source = Material("legacy display"); var renderer = Renderer(source);
        using (var binding = Bind(context, renderer, source))
        {
            var material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = old;
            Assert.Throws<InvalidOperationException>(() => LiveMonitorBinding.PrepareReplacement(context, old, null, true));
            Assert.Throws<InvalidOperationException>(() => LiveMonitorBinding.PrepareReplacement(context, null, after, true));
            Assert.Throws<InvalidOperationException>(() => LiveMonitorBinding.PrepareReplacement(context, old, after));
            Assert.Throws<InvalidOperationException>(() => context.PrepareTextureReplacement(old, after));
            Assert.That(swaps, Is.Empty); Assert.That(external, Is.SameAs(old)); Assert.That(material.mainTexture, Is.SameAs(old));
            ApplyIdle(binding); binding.Bind();
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, after, true))
            {
                var downstream = new Witness { OnCommit = () =>
                {
                    Assert.That(external, Is.SameAs(after)); Assert.That(material.mainTexture, Is.SameAs(after));
                    throw new InvalidOperationException("legacy inverse witness");
                } };
                Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(replacement, downstream));
            }
            Assert.That(swaps.Count, Is.EqualTo(2)); Assert.That(swaps[0].before, Is.SameAs(old)); Assert.That(swaps[0].after, Is.SameAs(after));
            Assert.That(swaps[1].before, Is.SameAs(after)); Assert.That(swaps[1].after, Is.SameAs(old));
            Assert.That(external, Is.SameAs(old)); Assert.That(material.mainTexture, Is.SameAs(old));
            Assert.Throws<InvalidOperationException>(() => context.PrepareTextureReplacement(old, after), "A previous freshness scope must not leak.");
            context.ReplaceTexture(old, null);
            Assert.That(external, Is.Null); Assert.That(material.mainTexture, Is.Null); Assert.That(material.GetTexture("_Named"), Is.Null);
            context.ReplaceTexture(null, old);
            Assert.That(swaps.Count, Is.EqualTo(3), "Standalone teardown must never invoke a global null replacement.");
            Assert.That(material.mainTexture, Is.Null); Assert.That(material.GetTexture("_Named"), Is.Null);
        }
    }

    [Test]
    public void FailedPreviousCommitIsAttemptedAndReversedBeforeDisposalWithoutPrematureOwnWrites()
    {
        var context = new LiveMonitorSourceContext(); var old = Texture(); var after = Texture(); Texture external = old;
        var source = Material("throwing chain"); var renderer = Renderer(source); Material material = null;
        ILiveRenderResizeTransaction replacement = null;
        var previous = new Witness { OnCommit = () =>
        {
            Assert.That(material.mainTexture, Is.SameAs(old)); external = after;
            Assert.Throws<InvalidOperationException>(() => replacement.Complete());
            Assert.Throws<InvalidOperationException>(() => replacement.Rollback());
            Assert.Throws<InvalidOperationException>(() => replacement.Dispose());
            throw new InvalidOperationException("previous callback failure");
        }, OnRollback = () => { external = old; } };
        context.PrepareTextureReplacement = (before, next) => previous;
        using (var binding = Bind(context, renderer, source))
        {
            material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = old;
            replacement = LiveMonitorBinding.PrepareReplacement(context, old, after);
            using (replacement)
            {
                Assert.Throws<InvalidOperationException>(() => replacement.Commit());
                Assert.That(previous.Completed || previous.Disposed, Is.False);
                Assert.Throws<InvalidOperationException>(() => replacement.Complete(), "A partially attempted commit cannot retire its children.");
                Assert.That(material.mainTexture, Is.SameAs(old)); Assert.That(external, Is.SameAs(after));
                replacement.Rollback();
                Assert.That(external, Is.SameAs(old)); Assert.That(previous.Completed, Is.False);
                Assert.Throws<InvalidOperationException>(() => replacement.Commit());
            }
            Assert.That(previous.Disposed, Is.True); ApplyIdle(binding);
        }
    }

    [Test]
    public void PreviousCallbackCannotDisposePreparedSiblingAndGroupRejectsCrossTokenRetirement()
    {
        var context = new LiveMonitorSourceContext(); var firstOld = Texture(); var saved = Texture(); var after = Texture();
        var source = Material("reentry display"); var renderer = Renderer(source);
        ILiveRenderResizeTransaction first = null, second = null;
        var previousFirst = new Witness(); var previousSecond = new Witness();
        previousFirst.OnCommit = () =>
        {
            Assert.Throws<InvalidOperationException>(() => second.Dispose());
            Assert.Throws<InvalidOperationException>(() => second.Rollback());
            Assert.Throws<InvalidOperationException>(() => first.Dispose());
        };
        previousSecond.OnCommit = () =>
        {
            Assert.Throws<InvalidOperationException>(() => first.Complete());
            Assert.Throws<InvalidOperationException>(() => first.Dispose());
        };
        context.PrepareTextureReplacement = (before, replacement) => before == firstOld ? previousFirst : previousSecond;
        using (var binding = Bind(context, renderer, source))
        {
            var material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = firstOld; material.SetTexture("_Named", saved);
            first = LiveMonitorBinding.PrepareReplacement(context, firstOld, after);
            second = LiveMonitorBinding.PrepareReplacement(context, saved, null);
            using (first)
            using (second)
            {
                var downstream = new Witness { OnCommit = () =>
                {
                    Assert.That(previousFirst.Completed || previousSecond.Completed, Is.False);
                    Assert.That(previousFirst.Disposed || previousSecond.Disposed, Is.False);
                    Assert.Throws<InvalidOperationException>(() => first.Complete());
                    Assert.Throws<InvalidOperationException>(() => second.Dispose());
                    Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(first));
                    Assert.Throws<InvalidOperationException>(() => ApplyIdle(binding));
                    throw new InvalidOperationException("cross-token failure");
                } };
                Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(first, second, downstream));
            }
            Assert.That(material.mainTexture, Is.SameAs(firstOld)); Assert.That(material.GetTexture("_Named"), Is.SameAs(saved));
            Assert.That(previousFirst.Completed || previousSecond.Completed, Is.False);
            Assert.That(previousFirst.Disposed && previousSecond.Disposed, Is.True); ApplyIdle(binding);
        }
    }

    [Test]
    public void OwnLeaseLostDuringPreviousCommitDoesNotBlockPreviousRollback()
    {
        var context = new LiveMonitorSourceContext(); var old = Texture(); var after = Texture(); Texture external = old;
        var source = Material("lost lease"); var renderer = Renderer(source); var foreign = Material("later renderer owner");
        var previous = new Witness
        {
            OnCommit = () => { external = after; renderer.sharedMaterial = foreign; },
            OnRollback = () => { external = old; }
        };
        context.PrepareTextureReplacement = (before, replacement) => previous;
        using (var binding = Bind(context, renderer, source))
        {
            var material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = old;
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, after))
                Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(replacement));
            Assert.That(renderer.sharedMaterial, Is.SameAs(foreign)); Assert.That(material.mainTexture, Is.SameAs(old));
            Assert.That(external, Is.SameAs(old)); Assert.That(previous.Completed, Is.False); Assert.That(previous.Disposed, Is.True);
        }
        Assert.That(renderer.sharedMaterial, Is.SameAs(foreign));
    }

    [Test]
    public void ContextCallbackReplacementAfterPrepareIsRejectedWithoutPublishing()
    {
        var context = new LiveMonitorSourceContext(); var old = Texture(); var after = Texture();
        var source = Material("callback change"); var renderer = Renderer(source);
        Action<Texture, Texture> foreign = (before, replacement) => Assert.Fail("A replaced callback cannot receive a prepared transaction.");
        using (var binding = Bind(context, renderer, source))
        {
            var material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = old;
            using (var replacement = LiveMonitorBinding.PrepareReplacement(context, old, after))
            {
                context.ReplaceTexture = foreign;
                Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(replacement));
            }
            Assert.That(material.mainTexture, Is.SameAs(old)); Assert.That(context.ReplaceTexture, Is.SameAs(foreign));
            ApplyIdle(binding);
        }
        Assert.That(context.ReplaceTexture, Is.SameAs(foreign)); Assert.That(context.PrepareTextureReplacement, Is.Null);
    }

    [Test]
    public void StandalonePreparedSiblingCannotBeAdvancedByPreviousCallback()
    {
        var context = new LiveMonitorSourceContext(); var published = Texture(); var saved = Texture(); var after = Texture();
        var source = Material("standalone sibling"); var renderer = Renderer(source);
        ILiveRenderResizeTransaction first = null, second = null;
        var previous = new Witness { OnCommit = () =>
        {
            Assert.Throws<InvalidOperationException>(() => first.Dispose());
            Assert.Throws<InvalidOperationException>(() => second.Dispose());
            Assert.Throws<InvalidOperationException>(() => second.Commit());
            Assert.Throws<InvalidOperationException>(() => second.Rollback());
        } };
        context.PrepareTextureReplacement = (before, replacement) => before == published ? previous : new Witness();
        using (var binding = Bind(context, renderer, source))
        {
            var material = binding.BorrowOwnedMaterial(renderer); material.mainTexture = published; material.SetTexture("_Named", saved);
            first = LiveMonitorBinding.PrepareReplacement(context, published, after);
            second = LiveMonitorBinding.PrepareReplacement(context, saved, null);
            using (first)
            using (second)
            {
                first.Commit();
                Assert.That(material.mainTexture, Is.SameAs(after)); Assert.That(material.GetTexture("_Named"), Is.SameAs(saved));
                first.Rollback(); second.Rollback();
                Assert.That(material.mainTexture, Is.SameAs(published)); Assert.That(material.GetTexture("_Named"), Is.SameAs(saved));
                Assert.Throws<InvalidOperationException>(() => second.Validate());
            }
            Assert.That(previous.Completed, Is.False); ApplyIdle(binding);
        }
    }

    [Test]
    public void EmptyCallbackTokenAndForeignInstalledChainsRetainTheirOwnership()
    {
        var old = Texture(); var context = new LiveMonitorSourceContext();
        using (var empty = LiveMonitorBinding.PrepareReplacement(context, old, null))
        { Assert.That(empty.HasChanges, Is.False); Assert.That(LiveRenderResizeTransaction.Apply(empty), Is.False); }
        var source = Material("delegate ownership"); var renderer = Renderer(source);
        Action<Texture, Texture> action = (before, after) => { };
        Func<Texture, Texture, ILiveRenderResizeTransaction> prepare = (before, after) => new Witness();
        using (var binding = Bind(context, renderer, source))
        {
            context.ReplaceTexture = action; context.PrepareTextureReplacement = prepare;
        }
        Assert.That(context.ReplaceTexture, Is.SameAs(action)); Assert.That(context.PrepareTextureReplacement, Is.SameAs(prepare));
    }
}
