using System;
using System.Collections.Generic;
using Gallop.Live;
using NUnit.Framework;

public sealed class LiveRenderResizeTransactionTests
{
    private sealed class Participant : ILiveRenderResizeTransaction
    {
        private readonly string name;
        private readonly List<string> trace;
        public Action OnValidate, OnCommit, OnRollback, OnComplete, OnDispose;
        public bool HasChanges { get; set; } = true;
        public bool Published, Retired;
        public Participant(string name, List<string> trace) { this.name = name; this.trace = trace; }
        public void Validate() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Validate); trace.Add(name + ".validate"); OnValidate?.Invoke(); }
        public void Commit() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Commit); trace.Add(name + ".commit"); Published = true; OnCommit?.Invoke(); }
        public void Rollback() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Rollback); trace.Add(name + ".rollback"); Published = false; OnRollback?.Invoke(); }
        public void Complete() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Complete); trace.Add(name + ".complete"); Retired = true; OnComplete?.Invoke(); }
        public void Dispose() { LiveRenderResizeTransaction.AssertParticipantOperation(this, LiveRenderResizeOperation.Dispose); trace.Add(name + ".dispose"); OnDispose?.Invoke(); }
    }

    [Test]
    public void AllOwnersValidateAndCommitBeforeAnyOldResourcesRetire()
    {
        var trace = new List<string>();
        var monitor = new Participant("monitor", trace);
        var composite = new Participant("composite", trace);
        var framebuffer = new Participant("framebuffer", trace);
        monitor.OnComplete = () => Assert.That(composite.Published && framebuffer.Published, Is.True);
        composite.OnCommit = () => Assert.That(monitor.Retired, Is.False);
        framebuffer.OnCommit = () => Assert.That(monitor.Retired || composite.Retired, Is.False);
        Assert.That(LiveRenderResizeTransaction.Apply(monitor, composite, framebuffer), Is.True);
        Assert.That(trace, Is.EqualTo(new[] { "monitor.validate", "composite.validate", "framebuffer.validate",
            "monitor.commit", "composite.commit", "framebuffer.commit", "monitor.complete", "composite.complete",
            "framebuffer.complete", "monitor.dispose", "composite.dispose", "framebuffer.dispose" }));
    }

    [Test]
    public void FailedCommitRollsBackFailingOwnerThenEarlierProducersInReverseOrder()
    {
        var trace = new List<string>();
        var monitor = new Participant("monitor", trace);
        var composite = new Participant("composite", trace);
        var framebuffer = new Participant("framebuffer", trace);
        var witness = new InvalidOperationException("framebuffer publication witness");
        framebuffer.OnCommit = () => throw witness;
        var failure = Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(monitor, composite, framebuffer));
        Assert.That(failure, Is.SameAs(witness));
        Assert.That(trace, Is.EqualTo(new[] { "monitor.validate", "composite.validate", "framebuffer.validate",
            "monitor.commit", "composite.commit", "framebuffer.commit", "framebuffer.rollback", "composite.rollback",
            "monitor.rollback", "monitor.dispose", "composite.dispose", "framebuffer.dispose" }));
        Assert.That(monitor.Published || composite.Published || framebuffer.Published, Is.False);
        Assert.That(monitor.Retired || composite.Retired || framebuffer.Retired, Is.False);
    }

    [Test]
    public void ValidationFailureNeverCommitsAndDisposesEveryPreparedParticipant()
    {
        var trace = new List<string>();
        var first = new Participant("first", trace);
        var second = new Participant("second", trace) { OnValidate = () => throw new InvalidOperationException("foreign camera") };
        var third = new Participant("third", trace);
        Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(first, second, third));
        Assert.That(first.Published || second.Published || third.Published, Is.False);
        Assert.That(trace, Has.None.EqualTo("first.commit"));
        Assert.That(trace, Does.Contain("first.dispose"));
        Assert.That(trace, Does.Contain("second.dispose"));
        Assert.That(trace, Does.Contain("third.dispose"));
    }

    [Test]
    public void RollbackAndCleanupFailuresKeepOriginalFailureAndDoNotStopRemainingCleanup()
    {
        var trace = new List<string>();
        var original = new InvalidOperationException("commit");
        var rollback = new InvalidOperationException("rollback");
        var cleanup = new InvalidOperationException("dispose");
        var first = new Participant("first", trace) { OnRollback = () => throw rollback };
        var second = new Participant("second", trace) { OnCommit = () => throw original, OnDispose = () => throw cleanup };
        var failure = Assert.Throws<AggregateException>(() => LiveRenderResizeTransaction.Apply(first, second));
        Assert.That(failure.InnerExceptions, Is.EqualTo(new Exception[] { original, rollback, cleanup }));
        Assert.That(trace, Does.Contain("first.dispose"));
        Assert.That(trace, Does.Contain("second.dispose"));
    }

    [Test]
    public void RetirementFailureIsNotReportedAsSuccessfulRollback()
    {
        var trace = new List<string>();
        var retirement = new InvalidOperationException("retire");
        var first = new Participant("first", trace) { OnComplete = () => throw retirement };
        var second = new Participant("second", trace);
        var failure = Assert.Throws<AggregateException>(() => LiveRenderResizeTransaction.Apply(first, second));
        Assert.That(failure.InnerExceptions, Is.EqualTo(new[] { retirement }));
        Assert.That(first.Published && second.Published && second.Retired, Is.True);
        Assert.That(trace, Has.None.EqualTo("first.rollback"));
        Assert.That(trace, Does.Contain("second.complete"));
        Assert.That(trace, Does.Contain("first.dispose"));
        Assert.That(trace, Does.Contain("second.dispose"));
    }

    [TestCase(LiveRenderResizeOperation.Complete)]
    [TestCase(LiveRenderResizeOperation.Rollback)]
    [TestCase(LiveRenderResizeOperation.Dispose)]
    public void LaterCallbackCannotAdvanceEarlierCommittedParticipant(LiveRenderResizeOperation operation)
    {
        var trace = new List<string>();
        var monitor = new Participant("monitor", trace);
        var framebuffer = new Participant("framebuffer", trace);
        framebuffer.OnCommit = () =>
        {
            Assert.Throws<InvalidOperationException>(() =>
            {
                if (operation == LiveRenderResizeOperation.Complete) monitor.Complete();
                else if (operation == LiveRenderResizeOperation.Rollback) monitor.Rollback();
                else monitor.Dispose();
            });
            Assert.That(monitor.Published, Is.True);
            Assert.That(monitor.Retired, Is.False);
        };
        Assert.That(LiveRenderResizeTransaction.Apply(monitor, framebuffer), Is.True);
        Assert.That(monitor.Retired, Is.True);
    }

    [Test]
    public void ParticipantCannotReenterItselfOrAnotherApplyFromCallback()
    {
        var trace = new List<string>();
        var token = new Participant("token", trace);
        token.OnCommit = () =>
        {
            Assert.Throws<InvalidOperationException>(() => token.Commit());
            Assert.Throws<InvalidOperationException>(() => LiveRenderResizeTransaction.Apply(token));
            Assert.That(token.Retired, Is.False);
        };
        Assert.That(LiveRenderResizeTransaction.Apply(token), Is.True);
    }

    [Test]
    public void CallerCannotReplaceTheParticipantsArrayWhileItIsCommitting()
    {
        var trace = new List<string>();
        var first = new Participant("first", trace);
        var second = new Participant("second", trace);
        var foreign = new Participant("foreign", trace);
        ILiveRenderResizeTransaction[] participants = { first, second };
        first.OnCommit = () => participants[1] = foreign;
        Assert.That(LiveRenderResizeTransaction.Apply(participants), Is.True);
        Assert.That(second.Retired, Is.True);
        Assert.That(foreign.Published || foreign.Retired, Is.False);
    }

    [Test]
    public void NoChangeParticipantsStillReleaseTheirPreparationReservations()
    {
        var trace = new List<string>();
        var first = new Participant("first", trace) { HasChanges = false };
        Assert.That(LiveRenderResizeTransaction.Apply(first), Is.False);
        Assert.That(trace, Is.EqualTo(new[] { "first.validate", "first.commit", "first.complete", "first.dispose" }));
        Assert.That(LiveRenderResizeTransaction.Apply(), Is.False);
        Assert.Throws<ArgumentNullException>(() => LiveRenderResizeTransaction.Apply(null));
    }
}
