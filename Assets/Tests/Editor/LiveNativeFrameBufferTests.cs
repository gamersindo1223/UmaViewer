using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public sealed class LiveNativeFrameBufferTests
{
    [TestCase(LiveGraphics3DQuality.None, LiveNativeGraphicsQuality.Toon1280, true, 0)]
    [TestCase(LiveGraphics3DQuality.None, LiveNativeGraphicsQuality.Toon1280x2, true, 2)]
    [TestCase(LiveGraphics3DQuality.None, LiveNativeGraphicsQuality.Toon1280x4, true, 4)]
    [TestCase(LiveGraphics3DQuality.Light, LiveNativeGraphicsQuality.Toon1280x4, true, 2)]
    [TestCase(LiveGraphics3DQuality.Normal, LiveNativeGraphicsQuality.Toon1280x4, true, 2)]
    [TestCase(LiveGraphics3DQuality.Resolution4k, LiveNativeGraphicsQuality.Toon1280x4, true, 2)]
    [TestCase(LiveGraphics3DQuality.Resolution4k, LiveNativeGraphicsQuality.Toon1280x4, false, 1)]
    public void CameraAutoAaUsesGet3DAntiAliasingNotDifferentQualityHelper(LiveGraphics3DQuality g3d, LiveNativeGraphicsQuality graphics, bool allowed, int expected)
    {
        var quality = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29), g3d, graphics);
        Assert.That(LiveNativeFrameBuffer.NativeAntiAlias(quality, allowed, LiveNativeFrameBuffer.AntiAliasRequest.Auto), Is.EqualTo(expected));
        Assert.That(LiveNativeFrameBuffer.NativeAntiAlias(quality, false, new LiveNativeFrameBuffer.AntiAliasRequest(0, true, 4)), Is.EqualTo(1));
        Assert.That(LiveNativeFrameBuffer.NativeAntiAlias(quality, true, new LiveNativeFrameBuffer.AntiAliasRequest(1, true, 4)), Is.EqualTo(4));
        Assert.That(LiveNativeFrameBuffer.DescriptorSamples(0), Is.EqualTo(1));
    }
    [Test]
    public void TypedUiManagerCandidatesMustAgreeAndRecordArraysAreCopied()
    {
        var records = LiveNativeFrameBufferTestData.Records();
        var settings = LiveNativeFrameBufferSettings.FromEquivalentRecords(records, "synthetic CPU fixture");
        Assert.That(settings.EquivalentPrefabCount, Is.EqualTo(2)); Assert.That(settings.Depth, Is.EqualTo(20));
        records[1].camera[136] ^= 1;
        Assert.Throws<InvalidDataException>(() => LiveNativeFrameBufferSettings.FromEquivalentRecords(records, "ambiguous"));
        Assert.That(settings.Depth, Is.EqualTo(20));
        Assert.Throws<ArgumentException>(() => LiveNativeFrameBufferSettings.FromEquivalentRecords(Array.Empty<(byte[], byte[])>(), "empty"));
    }
    [Test]
    public void NativePassDirectionsDoNotConfuseInternalSecondPassWithPublicDirection()
    {
        for (int i = 0; i <= 8; i++) Assert.That(LiveNativeFrameBuffer.PassForDirection((LiveNativeFrameBuffer.DrawDirection)i), Is.EqualTo(i));
        Assert.That(LiveNativeFrameBuffer.PassForDirection(LiveNativeFrameBuffer.DrawDirection.PortraitWithBackSecond), Is.Zero);
        Assert.That(LiveNativeFrameBuffer.PassForDirection(LiveNativeFrameBuffer.DrawDirection.Unknown), Is.Zero);
        Assert.That(LiveNativeCopySurfaceRenderFeature.NativeCopyEvent, Is.EqualTo(250));
        Assert.That(LiveNativeCopySurfaceRenderFeature.NativeResolveEvent, Is.EqualTo(549));
        Assert.That(LiveNativeCopySurfaceRenderFeature.NativePublishEvent, Is.EqualTo(1000));
    }
    [Test]
    public void ExplicitProducerTargetAdoptionTracksItsRestorationAndRejectsThirdPartyTargets()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("RT ownership requires GPU.");
        var go = new GameObject("Producer camera"); var camera = go.AddComponent<Camera>(); camera.enabled = false;
        var old = LiveNativeFrameBufferTestData.Target(17, 13); var next = LiveNativeFrameBufferTestData.Target(19, 15); var foreign = LiveNativeFrameBufferTestData.Target(11, 9);
        camera.targetTexture = old;
        var owner = new LiveNativeFrameBuffer(LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29)), LiveNativeFrameBufferTestData.Settings());
        try
        {
            owner.BindSource(camera, LiveNativeFrameBuffer.SourceRole.Inset, old, LiveNativeFrameBuffer.AntiAliasRequest.Auto);
            camera.targetTexture = foreign;
            Assert.Throws<InvalidOperationException>(() => owner.SetLogicalTarget(camera, old, next));
            Assert.That(camera.targetTexture, Is.SameAs(foreign));
            camera.targetTexture = next; owner.SetLogicalTarget(camera, old, next);
            Object.DestroyImmediate(old); old = null;
            owner.Dispose(); Assert.That(camera.targetTexture, Is.SameAs(next), "leave current producer target intact for producer's later disposal");
            Assert.That(next.IsCreated(), Is.True);
        }
        finally { owner.Dispose(); Object.DestroyImmediate(go); if (old != null) Object.DestroyImmediate(old); Object.DestroyImmediate(next); Object.DestroyImmediate(foreign); }
    }
    [Test]
    public void FramebufferRedirectResizeFailureAndTeardownPreserveOwnershipAndRetainedCaptureAge()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("RT ownership test needs a GPU; skip is not acceptance.");
        var go = new GameObject("FrameBuffer owned camera"); var main = go.AddComponent<Camera>(); main.enabled = false;
        var original = LiveNativeFrameBufferTestData.Target(13, 17); var foreign = LiveNativeFrameBufferTestData.Target(19, 11); var capture = LiveNativeFrameBufferTestData.Target(23, 15);
        main.targetTexture = original; bool fail = false;
        var quality = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29));
        var owner = new LiveNativeFrameBuffer(quality, LiveNativeFrameBufferTestData.Settings(), size => fail ? throw new InvalidOperationException("injected allocation failure") : LiveNativeFrameBuffer.AllocateNormal(size));
        try
        {
            var normal = owner.NormalColor;
            owner.BindSource(main, LiveNativeFrameBuffer.SourceRole.Main, normal, LiveNativeFrameBuffer.AntiAliasRequest.Auto); owner.SetMain(main);
            Assert.That(normal.depth, Is.Zero); Assert.That(normal.format, Is.EqualTo(RenderTextureFormat.ARGB32)); Assert.That(normal.antiAliasing, Is.EqualTo(1));
            Assert.That(normal.useMipMap, Is.False); Assert.That(normal.autoGenerateMips, Is.False); Assert.That(normal.filterMode, Is.EqualTo(FilterMode.Bilinear));
            using (var cmd = new CommandBuffer())
            {
                owner.BeginFrame(7, 210); owner.CompletePublish(cmd, main, normal);
                var old = owner.NormalStamp;
                using (owner.RedirectMain(capture))
                {
                    Assert.That(main.targetTexture, Is.SameAs(capture)); owner.BeginFrame(8, 240); owner.CompletePublish(cmd, main, capture);
                    Assert.That(owner.NormalStamp.Frame, Is.EqualTo(old.Frame)); Assert.That(owner.NormalStamp.Sequence, Is.EqualTo(old.Sequence));
                    Assert.That(owner.NormalColor, Is.SameAs(normal));
                }
                Assert.That(main.targetTexture, Is.SameAs(normal));
            }
            fail = true;
            Assert.Throws<InvalidOperationException>(() => owner.Resize(LiveNativeFrameBufferTestData.Quality(new Vector2Int(43, 31))));
            Assert.That(owner.NormalColor, Is.SameAs(normal)); Assert.That(main.targetTexture, Is.SameAs(normal));
            fail = false; owner.Resize(LiveNativeFrameBufferTestData.Quality(new Vector2Int(43, 31)));
            Assert.That(owner.NormalColor, Is.Not.SameAs(normal)); Assert.That(main.targetTexture, Is.SameAs(owner.NormalColor)); Assert.That(owner.NormalStamp.Valid, Is.False);
            main.targetTexture = foreign; owner.Dispose(); Assert.That(main.targetTexture, Is.SameAs(foreign));
            Assert.That(original.IsCreated(), Is.True); Assert.That(capture.IsCreated(), Is.True); Assert.That(foreign.IsCreated(), Is.True);
        }
        finally { owner.Dispose(); Object.DestroyImmediate(go); Object.DestroyImmediate(original); Object.DestroyImmediate(capture); Object.DestroyImmediate(foreign); }
    }
    [Test]
    public void MirrorRoleIsDistinctSingleSampleAndDoesNotApplyMainFovOrOwnForeignGlobals()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var owner = fixture.Owner; var camera = fixture.Mirror;
            Assert.That((int)LiveNativeFrameBuffer.SourceRole.Main, Is.EqualTo(0));
            Assert.That((int)LiveNativeFrameBuffer.SourceRole.Transparent, Is.EqualTo(1));
            Assert.That((int)LiveNativeFrameBuffer.SourceRole.Inset, Is.EqualTo(2));
            Assert.That((int)LiveNativeFrameBuffer.SourceRole.Monitor, Is.EqualTo(3));
            Assert.That((int)LiveNativeFrameBuffer.SourceRole.Mirror, Is.EqualTo(4));
            Assert.That(fixture.Source.Role, Is.EqualTo(LiveNativeFrameBuffer.SourceRole.Mirror));
            Assert.That(fixture.Old.antiAliasing, Is.EqualTo(1));
            Assert.That(fixture.Source.AntiAlias.Requested, Is.EqualTo(8));
            Assert.That(fixture.Source.AntiAlias.HasOverride, Is.True);
            Assert.That(fixture.Source.AntiAlias.Override, Is.EqualTo(4));
            Assert.That(LiveNativeFrameBuffer.NativeAntiAlias(owner.Quality, true, fixture.Source.AntiAlias), Is.EqualTo(4));
            Assert.Throws<ArgumentException>(() => owner.SetMain(camera));
            Assert.Throws<ArgumentException>(() => owner.BindSource(fixture.Ui, LiveNativeFrameBuffer.SourceRole.Mirror, owner.NormalColor, LiveNativeFrameBuffer.AntiAliasRequest.None));
            camera.fieldOfView = 31; fixture.Main.fieldOfView = 31;
            using (owner.BeginFieldOfView(camera)) Assert.That(camera.fieldOfView, Is.EqualTo(31));
            using (owner.BeginFieldOfView(fixture.Main)) Assert.That(fixture.Main.fieldOfView, Is.EqualTo(31 * 1.3f));
            Assert.That(fixture.Main.fieldOfView, Is.EqualTo(31));
            var previous = Shader.GetGlobalTexture("_GallopColorBuffer");
            try
            {
                using (owner.BeginGlobalBinding(camera, fixture.Registry))
                {
                    Assert.That(Shader.GetGlobalTexture("_GallopColorBuffer"), Is.SameAs(owner.NormalColor));
                    Assert.That(camera.targetTexture, Is.SameAs(fixture.Old), "global binding must not redirect mirror output to normal");
                }
                Assert.That(Shader.GetGlobalTexture("_GallopColorBuffer"), Is.SameAs(previous));
                using (owner.BeginGlobalBinding(camera, fixture.Registry)) Shader.SetGlobalTexture("_GallopColorBuffer", fixture.Foreign);
                Assert.That(Shader.GetGlobalTexture("_GallopColorBuffer"), Is.SameAs(fixture.Foreign));
            }
            finally { Shader.SetGlobalTexture("_GallopColorBuffer", previous); }
        }
    }
    [Test]
    public void LogicalTargetPreparationPublishesNothingAndBlocksMutationRenderingAndDisposal()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var owner = fixture.Owner; var stamp = fixture.Source.LastPublished; int notifications = 0;
            owner.Resized += () => notifications++;
            using (var token = owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
            {
                Assert.That(token.HasChanges, Is.True); Assert.That(owner.HasPendingResize, Is.True);
                Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Old));
                Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
                Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
                Assert.That(notifications, Is.Zero); fixture.AssertMainUnchanged();
                Assert.Throws<InvalidOperationException>(() => owner.SetLogicalTarget(fixture.Mirror, fixture.Old, fixture.Next));
                Assert.Throws<InvalidOperationException>(() => fixture.Source.SetAntiAlias(LiveNativeFrameBuffer.AntiAliasRequest.None));
                Assert.Throws<InvalidOperationException>(() => owner.UnbindSource(fixture.Mirror));
                Assert.Throws<InvalidOperationException>(() => owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next));
                Assert.Throws<InvalidOperationException>(() => owner.PrepareResize(owner.Quality));
                Assert.Throws<InvalidOperationException>(() => owner.BeginFrame(99));
                Assert.Throws<InvalidOperationException>(() => owner.BeginGlobalBinding(fixture.Mirror, fixture.Registry));
                Assert.Throws<InvalidOperationException>(() => owner.BeginFieldOfView(fixture.Mirror));
                Assert.Throws<InvalidOperationException>(() => owner.CompletePresentation(fixture.Ui, owner.NormalStamp));
                using (var cmd = new CommandBuffer())
                    Assert.Throws<InvalidOperationException>(() => owner.CompletePublish(cmd, fixture.Mirror, fixture.Old));
                Assert.Throws<InvalidOperationException>(() => owner.Dispose());
                token.Validate();
            }
            Assert.That(owner.HasPendingResize, Is.False); Assert.That(notifications, Is.Zero);
            Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Old));
            Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp)); fixture.AssertMainUnchanged();
        }
    }
    [TestCase(false)]
    [TestCase(true)]
    public void FocusedReplacementKeepsUnrelatedMainCaptureRedirectAndRetainedPresentation(bool rollback)
    {
        using (var fixture = new LogicalTargetFixture())
        using (var redirect = fixture.Owner.RedirectMain(fixture.Capture))
        {
            var owner = fixture.Owner; var oldStamp = fixture.Source.LastPublished;
            using (var token = owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
            {
                Assert.Throws<InvalidOperationException>(() => redirect.Dispose());
                fixture.AssertMainUnchanged(fixture.Capture);
                token.Validate(); token.Commit();
                Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Next));
                Assert.That(fixture.Source.LastPublished.Valid, Is.False);
                Assert.That(fixture.Source.AntiAlias.Override, Is.EqualTo(4));
                fixture.AssertMainUnchanged(fixture.Capture);
                if (rollback) token.Rollback(); else token.Complete();
            }
            Assert.That(fixture.Mirror.targetTexture, Is.SameAs(rollback ? fixture.Old : fixture.Next));
            if (rollback) Assert.That(fixture.Source.LastPublished, Is.EqualTo(oldStamp));
            fixture.AssertMainUnchanged(fixture.Capture);
            Assert.That(owner.HasPendingResize, Is.False);
            Assert.That(fixture.Old.IsCreated() && fixture.Next.IsCreated(), Is.True, "framebuffer never retires producer targets");
            redirect.Dispose(); fixture.AssertMainUnchanged();
        }
    }
    [Test]
    public void MirrorCanStillStageIntoGeneralResizeWithoutPublishingAtPreparation()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var stamp = fixture.Source.LastPublished;
            using (var token = fixture.Owner.PrepareResize(fixture.Owner.Quality))
            {
                token.StageLogicalTarget(fixture.Mirror, fixture.Old, fixture.Next);
                token.Validate(); Assert.That(token.HasChanges, Is.True);
                Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Old));
                Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
                Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
            }
            Assert.That(fixture.Owner.HasPendingResize, Is.False);
        }
    }
    [Test]
    public void LogicalTargetPreparationRejectsForeignOrPrematureTargetsAndActiveRenderScopes()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var owner = fixture.Owner;
            foreach (var target in new[] { fixture.Foreign, fixture.Next })
            {
                fixture.Mirror.targetTexture = target;
                Assert.Throws<InvalidOperationException>(() => owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next));
                Assert.That(fixture.Mirror.targetTexture, Is.SameAs(target));
                Assert.That(owner.HasPendingResize, Is.False);
            }
            fixture.Mirror.targetTexture = fixture.Old;
            Assert.Throws<InvalidOperationException>(() => owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Foreign, fixture.Next));
            Assert.Throws<InvalidOperationException>(() => owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, owner.NormalColor));
            Assert.Throws<InvalidOperationException>(() => owner.PrepareLogicalTargetReplacement(fixture.Main, owner.NormalColor, fixture.Next));
            Assert.Throws<ArgumentException>(() => owner.PrepareLogicalTargetReplacement(fixture.Ui, fixture.Old, fixture.Next));
            Assert.Throws<ArgumentException>(() => owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, null));
            using (owner.BeginGlobalBinding(fixture.Mirror, fixture.Registry))
                Assert.Throws<InvalidOperationException>(() => owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next));
            using (owner.BeginFieldOfView(fixture.Main))
                Assert.Throws<InvalidOperationException>(() => owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next));
            Assert.That(owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged();
        }
    }
    [Test]
    public void LogicalTargetCommitRechecksForeignSwapAfterValidationWithoutClobberingIt()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var stamp = fixture.Source.LastPublished;
            using (var token = fixture.Owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
            {
                token.Validate(); fixture.Mirror.targetTexture = fixture.Foreign;
                Assert.Throws<InvalidOperationException>(() => token.Validate());
                Assert.Throws<InvalidOperationException>(() => token.Commit());
            }
            Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Foreign));
            Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
            Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
            Assert.That(fixture.Owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged();
            fixture.Owner.Dispose(); Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Foreign));
        }
    }
    [TestCase(false, false)]
    [TestCase(false, true)]
    [TestCase(true, false)]
    [TestCase(true, true)]
    public void LogicalTargetRollbackOnlyReversesItsOwnCameraAssignment(bool producerApplied, bool foreignAfterCommit)
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var owner = fixture.Owner; var stamp = fixture.Source.LastPublished;
            using (var token = owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
            {
                if (producerApplied) fixture.Mirror.targetTexture = fixture.Next;
                token.Validate(); token.Commit();
                if (foreignAfterCommit) fixture.Mirror.targetTexture = fixture.Foreign;
                token.Rollback();
                Assert.That(fixture.Mirror.targetTexture, Is.SameAs(foreignAfterCommit ? fixture.Foreign : producerApplied ? fixture.Next : fixture.Old));
                Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
                Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
            }
            if (!foreignAfterCommit) fixture.Mirror.targetTexture = fixture.Old; // producer's later conditional rollback.
            owner.Dispose();
            Assert.That(fixture.Mirror.targetTexture, Is.SameAs(foreignAfterCommit ? fixture.Foreign : fixture.Old), "PreviousTarget must roll back with logical/applied state");
            Assert.That(fixture.Old.IsCreated() && fixture.Next.IsCreated(), Is.True);
        }
    }
    [TestCase(false)]
    [TestCase(true)]
    public void LogicalTargetReplacementRetainsAnUnrelatedPreBindingCameraTarget(bool rollback)
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var owner = fixture.Owner;
            owner.UnbindSource(fixture.Mirror); fixture.Mirror.targetTexture = fixture.Foreign;
            owner.BindSource(fixture.Mirror, LiveNativeFrameBuffer.SourceRole.Mirror, fixture.Old, LiveNativeFrameBuffer.AntiAliasRequest.None);
            using (var token = owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
            {
                token.Commit();
                if (rollback) token.Rollback(); else token.Complete();
            }
            owner.Dispose(); Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Foreign));
            Assert.That(fixture.Old.IsCreated() && fixture.Next.IsCreated(), Is.True);
        }
    }
    [Test]
    public void LogicalTargetReplacementOnlyInvalidatesTheChangedSourcePublication()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var oldStamp = fixture.Source.LastPublished;
            using (var token = fixture.Owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
                LiveRenderResizeTransaction.Apply(token);
            Assert.That(fixture.Source.LastPublished.Valid, Is.False); fixture.AssertMainUnchanged();
            using (var cmd = new CommandBuffer())
            {
                Assert.Throws<InvalidOperationException>(() => fixture.Owner.CompletePublish(cmd, fixture.Mirror, fixture.Old));
                fixture.Owner.CompletePublish(cmd, fixture.Mirror, fixture.Next);
            }
            Assert.That(fixture.Source.LastPublished.Valid, Is.True);
            Assert.That(fixture.Source.LastPublished.Generation, Is.EqualTo(oldStamp.Generation));
            Assert.That(fixture.Source.LastPublished.Frame, Is.EqualTo(oldStamp.Frame));
            Assert.That(fixture.Source.LastPublished.TimelineFrame, Is.EqualTo(oldStamp.TimelineFrame));
            Assert.That(fixture.Source.LastPublished.Sequence, Is.EqualTo(oldStamp.Sequence + 1));
            fixture.AssertMainUnchanged();
        }
    }
    [Test]
    public void SharedCoordinatorCommitsReflectionStyleChildAfterExactProducerAssignment()
    {
        using (var fixture = new LogicalTargetFixture())
        using (var redirect = fixture.Owner.RedirectMain(fixture.Capture))
        {
            var owner = fixture.Owner; int notifications = 0;
            owner.Resized += () =>
            {
                notifications++;
                Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Next));
                Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Next));
                Assert.That(fixture.Old.IsCreated(), Is.True, "the producer has not reached retirement");
                fixture.AssertMainUnchanged(fixture.Capture);
            };
            using (var producer = new LogicalTargetProducer(fixture))
                Assert.That(LiveRenderResizeTransaction.Apply(producer), Is.True);
            Assert.That(notifications, Is.EqualTo(1));
            Assert.That(owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged(fixture.Capture);
            Assert.That(fixture.Old.IsCreated() && fixture.Next.IsCreated(), Is.True);
            redirect.Dispose();
            Object.DestroyImmediate(fixture.Old); // Only the producer retires old, after child completion.
            owner.Dispose(); Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Next));
            Assert.That(fixture.Next.IsCreated(), Is.True, "framebuffer teardown must not resurrect or destroy producer targets");
        }
    }
    [TestCase(false)]
    [TestCase(true)]
    public void SharedCoordinatorRollsBackChildBeforeProducerAndPreservesForeignSwap(bool foreign)
    {
        using (var fixture = new LogicalTargetFixture())
        using (var redirect = fixture.Owner.RedirectMain(fixture.Capture))
        using (var producer = new LogicalTargetProducer(fixture))
        {
            var stamp = fixture.Source.LastPublished;
            var failure = new InvalidOperationException("late participant failure");
            var witness = new LogicalTargetWitness(() =>
            {
                Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Next));
                Assert.Throws<InvalidOperationException>(() => producer.Child.Complete());
                Assert.Throws<InvalidOperationException>(() => producer.Child.Rollback());
                Assert.Throws<InvalidOperationException>(() => producer.Child.Dispose());
                if (foreign) fixture.Mirror.targetTexture = fixture.Foreign;
                throw failure;
            });
            Assert.That(Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(producer, witness)), Is.SameAs(failure));
            Assert.That(producer.TargetAfterChildRollback, Is.SameAs(foreign ? fixture.Foreign : fixture.Next), "host cannot undo the earlier producer assignment");
            Assert.That(fixture.Mirror.targetTexture, Is.SameAs(foreign ? fixture.Foreign : fixture.Old));
            Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
            Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
            Assert.That(fixture.Owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged(fixture.Capture);
            Assert.That(fixture.Old.IsCreated() && fixture.Next.IsCreated(), Is.True);
        }
    }
    [TestCase(false)]
    [TestCase(true)]
    public void LogicalTargetCallbackFailureRestoresStateEvenWhenRollbackNotificationFails(bool rollbackFailure)
    {
        using (var fixture = new LogicalTargetFixture())
        using (var producer = new LogicalTargetProducer(fixture))
        {
            var stamp = fixture.Source.LastPublished; int callbacks = 0;
            var commitFailure = new InvalidOperationException("commit notification");
            var rollbackError = new InvalidOperationException("rollback notification");
            fixture.Owner.Resized += () =>
            {
                if (++callbacks == 1) throw commitFailure;
                if (rollbackFailure) throw rollbackError;
            };
            if (rollbackFailure)
            {
                var error = Assert.Throws<AggregateException>(() => LiveRenderResizeTransaction.Apply(producer));
                Assert.That(error.InnerExceptions, Is.EqualTo(new Exception[] { commitFailure, rollbackError }));
            }
            else Assert.That(Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(producer)), Is.SameAs(commitFailure));
            Assert.That(callbacks, Is.EqualTo(2));
            Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Old));
            Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
            Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
            Assert.That(fixture.Owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged();
            Assert.That(fixture.Old.IsCreated() && fixture.Next.IsCreated(), Is.True);
        }
    }
    [Test]
    public void LogicalTargetRollbackNotificationFailureStillRestoresStateAndReleasesReservation()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var stamp = fixture.Source.LastPublished; int callbacks = 0;
            var commitFailure = new InvalidOperationException("direct commit notification");
            var rollbackFailure = new InvalidOperationException("direct rollback notification");
            fixture.Owner.Resized += () => { if (++callbacks == 1) throw commitFailure; throw rollbackFailure; };
            using (var token = fixture.Owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
            {
                Assert.That(Assert.Throws<InvalidOperationException>(() => token.Commit()), Is.SameAs(commitFailure));
                Assert.That(Assert.Throws<InvalidOperationException>(() => token.Rollback()), Is.SameAs(rollbackFailure));
                Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Old));
                Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
                Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
                Assert.That(fixture.Owner.HasPendingResize, Is.False);
            }
            Assert.That(callbacks, Is.EqualTo(2)); fixture.AssertMainUnchanged();
        }
    }
    [Test]
    public void LogicalTargetCallbackCannotSilentlyReplaceTheCameraWithAForeignTarget()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var stamp = fixture.Source.LastPublished; int callbacks = 0;
            fixture.Owner.Resized += () => { if (++callbacks == 1) fixture.Mirror.targetTexture = fixture.Foreign; };
            using (var token = fixture.Owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
                Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(token));
            Assert.That(callbacks, Is.EqualTo(2));
            Assert.That(fixture.Mirror.targetTexture, Is.SameAs(fixture.Foreign));
            Assert.That(fixture.Source.LogicalTarget, Is.SameAs(fixture.Old));
            Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
            Assert.That(fixture.Owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged();
        }
    }
    [Test]
    public void DirectLogicalTargetCallbacksCannotReenterOwnerOrTokenLifecycle()
    {
        using (var fixture = new LogicalTargetFixture())
        using (var token = fixture.Owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next))
        {
            int callbacks = 0;
            fixture.Owner.Resized += () =>
            {
                callbacks++;
                Assert.Throws<InvalidOperationException>(() => fixture.Owner.Dispose());
                Assert.Throws<InvalidOperationException>(() => token.Validate());
                Assert.Throws<InvalidOperationException>(() => token.Commit());
                Assert.Throws<InvalidOperationException>(() => token.Complete());
                Assert.Throws<InvalidOperationException>(() => token.Rollback());
                Assert.Throws<InvalidOperationException>(() => token.Dispose());
            };
            token.Commit(); token.Rollback();
            Assert.That(callbacks, Is.EqualTo(2));
            Assert.That(fixture.Owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged();
        }
    }
    [Test]
    public void LogicalTargetNoOpPreservesCaptureStampAndDoesNotNotifyOrRetire()
    {
        using (var fixture = new LogicalTargetFixture())
        {
            var stamp = fixture.Source.LastPublished; int callbacks = 0;
            fixture.Owner.Resized += () => callbacks++;
            using (var token = fixture.Owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Old))
                Assert.That(LiveRenderResizeTransaction.Apply(token), Is.False);
            Assert.That(callbacks, Is.Zero); Assert.That(fixture.Source.LastPublished, Is.EqualTo(stamp));
            Assert.That(fixture.Owner.HasPendingResize, Is.False); fixture.AssertMainUnchanged();
        }
    }

    sealed class LogicalTargetFixture : IDisposable
    {
        readonly List<Object> objects = new List<Object>();
        readonly LiveNativeQualityContext quality;
        readonly RenderTexture normal;
        readonly RTHandle normalHandle;
        readonly LiveNativeFrameBuffer.CaptureStamp normalStamp, presentedStamp, mainStamp;
        readonly LiveNativeFrameBuffer.PresentationParameters presentation;
        readonly int generation;
        readonly long presentationSequence;
        int allocations, presentationReads;
        public readonly Camera Main, Mirror, Ui;
        public readonly RenderTexture Old, Next, Foreign, Capture;
        public readonly LiveNativeFrameBuffer Owner;
        public readonly LiveNativeFrameBuffer.SourceBinding Source;
        public readonly LiveCameraPostRegistry Registry;
        public LogicalTargetFixture()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Texture ownership needs GPU; skip is not acceptance.");
            try
            {
                Main = Camera("logical target main"); Mirror = Camera("logical target mirror"); Ui = Camera("logical target UI");
                Old = Own(LiveNativeFrameBufferTestData.Target(17, 13)); Next = Own(LiveNativeFrameBufferTestData.Target(19, 15));
                Foreign = Own(LiveNativeFrameBufferTestData.Target(11, 9)); Capture = Own(LiveNativeFrameBufferTestData.Target(23, 17));
                Mirror.targetTexture = Old;
                quality = LiveNativeFrameBufferTestData.Quality(new Vector2Int(37, 29));
                Owner = new LiveNativeFrameBuffer(quality, LiveNativeFrameBufferTestData.Settings(), size => { allocations++; return LiveNativeFrameBuffer.AllocateNormal(size); });
                normal = Owner.NormalColor; normalHandle = Owner.NormalTarget;
                Owner.BindSource(Main, LiveNativeFrameBuffer.SourceRole.Main, normal, LiveNativeFrameBuffer.AntiAliasRequest.None); Owner.SetMain(Main);
                Source = Owner.BindSource(Mirror, LiveNativeFrameBuffer.SourceRole.Mirror, Old, new LiveNativeFrameBuffer.AntiAliasRequest(8, true, 4));
                Registry = new LiveCameraPostRegistry(Main.gameObject, default); Registry.Bind(Main, LivePostCameraRole.Main); Registry.Bind(Mirror, LivePostCameraRole.Mirror);
                Owner.BindPresentation((q, size) => { presentationReads++; return new LiveNativeFrameBufferPresentation.Evaluation(Owner.ParametersForDirection(LiveNativeFrameBuffer.DrawDirection.Landscape), 1.3f); });
                using (var cmd = new CommandBuffer())
                { Owner.BeginFrame(7, 210); Owner.CompletePublish(cmd, Main, normal); Owner.CompletePublish(cmd, Mirror, Old); }
                Owner.CompletePresentation(Ui, Owner.NormalStamp);
                normalStamp = Owner.NormalStamp; presentedStamp = Owner.PresentedStamp;
                Owner.TryGetSource(Main, out var main); mainStamp = main.LastPublished;
                generation = Owner.ResourceGeneration; presentation = Owner.Presentation; presentationSequence = Owner.PresentationSequence;
            }
            catch { Dispose(); throw; }
        }
        T Own<T>(T value) where T : Object { objects.Add(value); return value; }
        Camera Camera(string name) { var value = Own(new GameObject(name)).AddComponent<Camera>(); value.enabled = false; return value; }
        public void AssertMainUnchanged(RenderTexture redirected = null)
        {
            Assert.That(Owner.NormalColor, Is.SameAs(normal)); Assert.That(Owner.NormalTarget, Is.SameAs(normalHandle));
            Assert.That(Owner.Quality, Is.SameAs(quality)); Assert.That(Owner.ResourceGeneration, Is.EqualTo(generation));
            Assert.That(Owner.NormalStamp, Is.EqualTo(normalStamp)); Assert.That(Owner.PresentedStamp, Is.EqualTo(presentedStamp));
            Assert.That(Owner.LastPresentationCamera, Is.SameAs(Ui)); Assert.That(Owner.PresentationSequence, Is.EqualTo(presentationSequence));
            Assert.That(Owner.Presentation, Is.EqualTo(presentation)); Assert.That(Owner.FieldOfViewFactor, Is.EqualTo(1.3f));
            Assert.That(Owner.CurrentFrame, Is.EqualTo(7)); Assert.That(Owner.MainCamera, Is.SameAs(Main));
            Assert.That(Owner.TryGetSource(Main, out var main), Is.True); Assert.That(main.LogicalTarget, Is.SameAs(normal));
            Assert.That(main.LastPublished, Is.EqualTo(mainStamp)); Assert.That(main.HasRedirect, Is.EqualTo(redirected != null));
            Assert.That(main.CurrentTarget, Is.SameAs(redirected != null ? redirected : normal)); Assert.That(Main.targetTexture, Is.SameAs(main.CurrentTarget));
            Assert.That(allocations, Is.EqualTo(1)); Assert.That(presentationReads, Is.EqualTo(1));
        }
        public void Dispose()
        {
            try { Owner?.Dispose(); }
            finally
            {
                Registry?.Dispose();
                foreach (var value in objects) if (value != null) Object.DestroyImmediate(value);
                objects.Clear();
            }
        }
    }
    // Minimal reflection-style parent: the producer assigns next BEFORE child Commit and
    // conditionally reverses its camera AFTER child Rollback. Target lifetime stays here.
    sealed class LogicalTargetProducer : ILiveRenderResizeTransaction, ILiveRenderResizeTransactionGroup
    {
        readonly LogicalTargetFixture fixture;
        readonly IReadOnlyList<ILiveRenderResizeTransaction> children;
        bool committed, completed, disposed;
        public ILiveRenderResizeTransaction Child { get; }
        public IReadOnlyList<ILiveRenderResizeTransaction> Children => children;
        public bool HasChanges => Child.HasChanges;
        public RenderTexture TargetAfterChildRollback { get; private set; }
        public LogicalTargetProducer(LogicalTargetFixture fixture)
        {
            this.fixture = fixture;
            Child = fixture.Owner.PrepareLogicalTargetReplacement(fixture.Mirror, fixture.Old, fixture.Next);
            children = Array.AsReadOnly(new[] { Child });
        }
        void ValidateCore()
        {
            if (committed || completed || disposed || fixture.Mirror.targetTexture != fixture.Old)
                throw new InvalidOperationException("Producer no longer owns its prepared target.");
        }
        public void Validate()
        {
            LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Validate); ValidateCore();
            LiveRenderResizeTransaction.RunChild(this, Child, LiveRenderResizeOperation.Validate);
        }
        public void Commit()
        {
            LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Commit); ValidateCore();
            LiveRenderResizeTransaction.RunChild(this, Child, LiveRenderResizeOperation.Validate);
            committed = true; fixture.Mirror.targetTexture = fixture.Next;
            LiveRenderResizeTransaction.RunChild(this, Child, LiveRenderResizeOperation.Commit);
        }
        public void Rollback()
        {
            LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Rollback);
            if (completed || disposed) return;
            LiveRenderResizeTransaction.RunChild(this, Child, LiveRenderResizeOperation.Rollback);
            TargetAfterChildRollback = fixture.Mirror.targetTexture;
            if (committed && fixture.Mirror.targetTexture == fixture.Next) fixture.Mirror.targetTexture = fixture.Old;
            committed = false;
        }
        public void Complete()
        {
            LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Complete);
            LiveRenderResizeTransaction.RunChild(this, Child, LiveRenderResizeOperation.Complete); completed = true;
            Assert.That(fixture.Old.IsCreated() && fixture.Next.IsCreated(), Is.True, "child does not retire producer RTs");
        }
        public void Dispose()
        {
            LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Dispose);
            if (disposed) return;
            try
            {
                if (!completed && committed)
                {
                    LiveRenderResizeTransaction.RunChild(this, Child, LiveRenderResizeOperation.Rollback);
                    if (fixture.Mirror.targetTexture == fixture.Next) fixture.Mirror.targetTexture = fixture.Old;
                }
                LiveRenderResizeTransaction.RunChild(this, Child, LiveRenderResizeOperation.Dispose);
            }
            finally { disposed = true; }
        }
    }
    sealed class LogicalTargetWitness : ILiveRenderResizeTransaction
    {
        readonly Action commit;
        public LogicalTargetWitness(Action commit) { this.commit = commit; }
        public bool HasChanges => false;
        public void Validate() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Validate); }
        public void Commit() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Commit); commit(); }
        public void Rollback() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Rollback); }
        public void Complete() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Complete); }
        public void Dispose() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Dispose); }
    }
}

internal static class LiveNativeFrameBufferTestData
{
    internal static LiveNativeQualityContext Quality(Vector2Int size, LiveGraphics3DQuality g3d = LiveGraphics3DQuality.None,
        LiveNativeGraphicsQuality graphics = LiveNativeGraphicsQuality.Toon1280x2)
        => LiveNativeQualityContext.Create(LiveNativeGameQuality.Normal, g3d, size, false, false, true,
            new LiveNativeQualityContext.InitializedSettings { LogicalScreenSize = size, GraphicsQuality = graphics, IsMsaa = true, ResolutionScale = 1, ResolutionScale2D = 1, FlexibleResolutionScale = 1 });
    internal static LiveNativeFrameBufferSettings Settings() => LiveNativeFrameBufferSettings.FromEquivalentRecords(Records(), "synthetic typed UI camera fixture");
    internal static List<(byte[] camera, byte[] transform)> Records()
    {
        // Deliberate TEST data, not a production native default. Mirrors the exact release
        // Camera184/Transform68 layout read by the native UI settings adapter.
        byte[] camera = new byte[184], transform = new byte[68];
        void I(byte[] b, int offset, int value) => Buffer.BlockCopy(BitConverter.GetBytes(value), 0, b, offset, 4);
        void F(byte[] b, int offset, float value) => Buffer.BlockCopy(BitConverter.GetBytes(value), 0, b, offset, 4);
        I(camera, 4, 1); camera[12] = 1; I(camera, 16, (int)CameraClearFlags.Depth); F(camera, 32, 1);
        I(camera, 36, 1); I(camera, 40, 2); I(camera, 44, 200); F(camera, 48, .005f); F(camera, 52, 16); F(camera, 56, 10); F(camera, 60, 50);
        I(camera, 64, 5); F(camera, 68, 2); F(camera, 72, 11); F(camera, 76, .25f); F(camera, 84, 36); F(camera, 88, 24);
        F(camera, 108, 1); F(camera, 112, 1); F(camera, 116, -20); F(camera, 120, 70); F(camera, 124, 20); camera[128] = 1;
        F(camera, 132, 5); F(camera, 136, 20); I(camera, 140, 32); I(camera, 144, -1); I(camera, 164, 0); camera[172] = 1;
        F(camera, 176, 10); F(camera, 180, .022f);
        I(transform, 4, 1); F(transform, 24, 1); F(transform, 36, -50); F(transform, 40, 1); F(transform, 44, 1); F(transform, 48, 1);
        var c2 = (byte[])camera.Clone(); var t2 = (byte[])transform.Clone(); I(c2, 4, 2); I(t2, 4, 2);
        return new List<(byte[], byte[])> { (camera, transform), (c2, t2) };
    }
    internal static RenderTexture Target(int width, int height)
    {
        var t = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default) { hideFlags = HideFlags.HideAndDontSave };
        Assert.That(t.Create(), Is.True); return t;
    }
}
