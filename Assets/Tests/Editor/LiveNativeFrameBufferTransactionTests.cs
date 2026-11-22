using System;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public sealed class LiveNativeFrameBufferTransactionTests
{
    [Test]
    public void PrepareDoesNotPublishAndRollbackRestoresTexturesQualityStampsAndPresentation()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Texture lifetime needs GPU.");
        var go = new GameObject("FrameBuffer transaction main"); var camera = go.AddComponent<Camera>(); camera.enabled = false;
        var q = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29)); var next = LiveNativeFrameBufferTestData.Quality(new Vector2Int(53, 41));
        var owner = new LiveNativeFrameBuffer(q, LiveNativeFrameBufferTestData.Settings());
        try
        {
            owner.BindSource(camera, LiveNativeFrameBuffer.SourceRole.Main, owner.NormalColor, LiveNativeFrameBuffer.AntiAliasRequest.None); owner.SetMain(camera);
            using (var cmd = new CommandBuffer()) { owner.BeginFrame(7, 211); owner.CompletePublish(cmd, camera, owner.NormalColor); }
            var old = owner.NormalColor; var stamp = owner.NormalStamp; int generation = owner.ResourceGeneration;
            using (var tx = owner.PrepareResize(next))
            {
                Assert.That(tx.HasChanges, Is.True); Assert.That(owner.NormalColor, Is.SameAs(old)); Assert.That(camera.targetTexture, Is.SameAs(old));
                Assert.That(old.IsCreated(), Is.True); Assert.That(tx.ReplacementNormal.IsCreated(), Is.True);
                Assert.Throws<InvalidOperationException>(() => owner.BeginFrame(8));
                Assert.Throws<InvalidOperationException>(() => owner.Dispose());
                owner.TryGetSource(camera, out var binding);
                Assert.Throws<InvalidOperationException>(() => binding.SetAntiAlias(LiveNativeFrameBuffer.AntiAliasRequest.Auto));
                tx.Validate(); tx.Commit(); Assert.That(owner.NormalColor, Is.SameAs(tx.ReplacementNormal)); Assert.That(old.IsCreated(), Is.True);
                tx.Rollback(); Assert.That(owner.NormalColor, Is.SameAs(old)); Assert.That(camera.targetTexture, Is.SameAs(old));
                Assert.That(owner.Quality, Is.SameAs(q)); Assert.That(owner.NormalStamp.Sequence, Is.EqualTo(stamp.Sequence)); Assert.That(owner.ResourceGeneration, Is.EqualTo(generation));
            }
            Assert.That(owner.HasPendingResize, Is.False);
            using (var tx = owner.PrepareResize(next)) { tx.Commit(); tx.Complete(); }
            Assert.That(owner.Quality, Is.SameAs(next)); Assert.That(owner.NormalColor, Is.Not.SameAs(old));
        }
        finally { owner.Dispose(); Object.DestroyImmediate(go); }
    }
    [Test]
    public void CallbackFailureAndProducerAppliedTargetAreReversibleWithoutDoubleReversingProducer()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Texture lifetime needs GPU.");
        var go = new GameObject("FrameBuffer transaction inset"); var camera = go.AddComponent<Camera>(); camera.enabled = false;
        var a = LiveNativeFrameBufferTestData.Target(19, 13); var b = LiveNativeFrameBufferTestData.Target(23, 17); camera.targetTexture = a;
        var q = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29)); var owner = new LiveNativeFrameBuffer(q, LiveNativeFrameBufferTestData.Settings());
        try
        {
            owner.BindSource(camera, LiveNativeFrameBuffer.SourceRole.Inset, a, LiveNativeFrameBuffer.AntiAliasRequest.None);
            int callbacks = 0; Action fail = () => { if (++callbacks == 1) throw new InvalidOperationException("injected participant callback failure"); };
            owner.Resized += fail;
            using (var tx = owner.PrepareResize(q))
            {
                tx.StageLogicalTarget(camera, a, b); tx.Validate();
                camera.targetTexture = b; // explicit earlier producer commit.
                Assert.Throws<InvalidOperationException>(() => tx.Commit());
                tx.Rollback(); Assert.That(camera.targetTexture, Is.SameAs(b), "producer must undo its own assignment in reverse shared order");
                owner.TryGetSource(camera, out var state); Assert.That(state.LogicalTarget, Is.SameAs(a));
                camera.targetTexture = a; // producer rollback.
            }
            owner.Resized -= fail;
            Assert.That(owner.HasPendingResize, Is.False); Assert.That(a.IsCreated(), Is.True); Assert.That(b.IsCreated(), Is.True);
            using (var tx = owner.PrepareResize(q)) { tx.StageLogicalTarget(camera, a, b); camera.targetTexture = b; tx.Commit(); tx.Complete(); }
            owner.Dispose(); Assert.That(camera.targetTexture, Is.SameAs(b), "producer-owned PreviousTarget follows committed transition");
        }
        finally { owner.Dispose(); Object.DestroyImmediate(go); Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
    }
    [Test]
    public void ResizeCallbacksCannotReenterOwnerDisposalOrTokenRetirement()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Texture lifetime needs GPU.");
        var q = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29));
        using (var owner = new LiveNativeFrameBuffer(q, LiveNativeFrameBufferTestData.Settings()))
        using (var token = owner.PrepareResize(LiveNativeFrameBufferTestData.Quality(new Vector2Int(41, 31))))
        {
            owner.Resized += () =>
            {
                Assert.Throws<InvalidOperationException>(() => owner.Dispose());
                Assert.Throws<InvalidOperationException>(() => token.Complete());
                Assert.Throws<InvalidOperationException>(() => token.Rollback());
                Assert.Throws<InvalidOperationException>(() => token.Dispose());
            };
            token.Commit(); token.Rollback();
            Assert.That(owner.HasPendingResize, Is.False); Assert.That(owner.NormalColor.IsCreated(), Is.True);
        }
    }
    [Test]
    public void QualityOnlyResizeCommitsAndNoOpRollbackDoesNotDestroyNormal()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Texture lifetime needs GPU.");
        var q = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29));
        var next = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29));
        using (var owner = new LiveNativeFrameBuffer(q, LiveNativeFrameBufferTestData.Settings()))
        {
            var normal = owner.NormalColor;
            using (var tx = owner.PrepareResize(q)) { Assert.That(tx.HasChanges, Is.False); tx.Commit(); tx.Complete(); }
            using (var tx = owner.PrepareResize(next)) { Assert.That(tx.HasChanges, Is.True); Assert.That(tx.ReplacementNormal, Is.SameAs(normal)); tx.Commit(); tx.Complete(); }
            Assert.That(owner.Quality, Is.SameAs(next)); Assert.That(normal.IsCreated(), Is.True);
            using (var tx = owner.PrepareResize(q)) { tx.Commit(); } // Dispose is rollback, not an implicit success.
            Assert.That(owner.Quality, Is.SameAs(next)); Assert.That(normal.IsCreated(), Is.True);
        }
    }
}
