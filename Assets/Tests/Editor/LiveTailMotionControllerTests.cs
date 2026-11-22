using System;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;

public class LiveTailMotionControllerTests
{
    private static LiveTimelineKeyTailMotionDataList Track()
    {
        var keys = new LiveTimelineKeyTailMotionDataList();
        keys.thisList.Add(new LiveTimelineKeyTailMotionData { frame = 0, UseTailRandomMotion = true, MotionIndex = 5 });
        keys.thisList.Add(new LiveTimelineKeyTailMotionData { frame = 120, UseTailRandomMotion = false });
        return keys;
    }

    [Test]
    public void TailCommandsSampleOncePerStepWithoutRestartingTheKey()
    {
        var controller = new LiveTailMotionController();
        var evaluator = new LiveTimelineTailMotionEvaluator();
        var keys = Track();
        var command = controller.Prepare(evaluator.Evaluate(keys, 0, 0));
        Assert.That(command.Command, Is.EqualTo(LiveTailMotionCommand.PlayAndSample));
        Assert.That(command.Key, Is.SameAs(keys.thisList[0]));
        Assert.That(command.HasAnimationAndSolverBinding, Is.False);
        Assert.That(controller.State, Is.EqualTo(LiveTailMotionPlayState.PlayWaitDynamicsTop));
        var request = controller.EvaluateDynamics(true, 0, 2);
        Assert.That(request.TargetRatio, Is.EqualTo(0));
        Assert.That(request.Mode, Is.EqualTo(LiveTailDynamicsMode.Top));
        Assert.That(request.Duration, Is.EqualTo(.5f));
        Assert.That(controller.Prepare(evaluator.Evaluate(keys, 1, .02f)), Is.SameAs(command));
        Assert.That(command.Command, Is.EqualTo(LiveTailMotionCommand.Sample));
        Assert.That(command.AnimationTime, Is.EqualTo(.02f).Within(.000001f));
    }

    [Test]
    public void FalseKeyResetsNativeFrameNotDynamicsOrClip()
    {
        var controller = new LiveTailMotionController(); var evaluator = new LiveTimelineTailMotionEvaluator(); var keys = Track();
        controller.Prepare(evaluator.Evaluate(keys, 0, 0));
        controller.EvaluateDynamics(true, 0, 5);
        var result = controller.Prepare(evaluator.Evaluate(keys, 120, 2));
        Assert.That(result.Command, Is.EqualTo(LiveTailMotionCommand.ResetFrame));
        Assert.That(controller.State, Is.EqualTo(LiveTailMotionPlayState.Playing));
    }

    [Test]
    public void RewindExplicitlyRequiresNativeStateResetAndRestartsSameKey()
    {
        var controller = new LiveTailMotionController(); var evaluator = new LiveTimelineTailMotionEvaluator(); var keys = Track();
        controller.Prepare(evaluator.Evaluate(keys, 0, 0));
        controller.EvaluateDynamics(true, 0, 2);
        controller.Prepare(evaluator.Evaluate(keys, 60, 1));
        var result = controller.Prepare(evaluator.Evaluate(keys, 30, .5f));
        Assert.That(result.RequiresNativeReset, Is.True);
        Assert.That(result.Command, Is.EqualTo(LiveTailMotionCommand.PlayAndSample));
        controller.Reset(); evaluator.Reset();
        Assert.That(controller.Prepare(evaluator.Evaluate(keys, -1, -.1f)).Command, Is.EqualTo(LiveTailMotionCommand.None));
    }

    [Test]
    public void SystemTextOwnershipDefersNewTimelineClipWithoutEatingItsCommand()
    {
        var controller = new LiveTailMotionController(); var evaluator = new LiveTimelineTailMotionEvaluator(); var keys = Track();
        Assert.That(controller.Prepare(evaluator.Evaluate(keys, 0, 0), true).Command,
            Is.EqualTo(LiveTailMotionCommand.OwnedBySystemText));
        Assert.That(controller.State, Is.EqualTo(LiveTailMotionPlayState.NoCommand));
        Assert.That(controller.Prepare(evaluator.Evaluate(keys, 1, .02f)).Command,
            Is.EqualTo(LiveTailMotionCommand.PlayAndSample));
    }

    [Test]
    public void NativeModesWaitForTailStateThenReturnViaTopMode()
    {
        foreach (var start in new[] { LiveTailMotionPlayState.PlayWaitDynamicsTop, LiveTailMotionPlayState.PlayWaitDynamicsAll })
        {
            var state = start;
            Assert.That(LiveTailMotionController.EvaluateDynamics(ref state, false, 0, 2).HasValue, Is.False);
            Assert.That(state, Is.EqualTo(start));
            var enter = LiveTailMotionController.EvaluateDynamics(ref state, true, 0, 2);
            Assert.That(enter.Mode, Is.EqualTo(start == LiveTailMotionPlayState.PlayWaitDynamicsTop ? LiveTailDynamicsMode.Top : LiveTailDynamicsMode.All));
            Assert.That(state, Is.EqualTo(LiveTailMotionPlayState.Playing));
            Assert.That(LiveTailMotionController.EvaluateDynamics(ref state, true, .749f, 2).HasValue, Is.False);
            var exit = LiveTailMotionController.EvaluateDynamics(ref state, true, .75f, 2);
            Assert.That(exit.Mode, Is.EqualTo(LiveTailDynamicsMode.Top));
            Assert.That(exit.TargetRatio, Is.EqualTo(1));
            Assert.That(state, Is.EqualTo(LiveTailMotionPlayState.NoCommand));
            Assert.That(LiveTailMotionController.EvaluateDynamics(ref state, true, 1, 2).HasValue, Is.False);
        }
    }

    private sealed class Node
    {
        public string Name;
        public float Ratio;
        public int Writes;
        public Node(string name, float ratio) { Name = name; Ratio = ratio; }
    }
    private static LiveTailDynamicsBinding<Node> Bind(Node[] nodes, string[] names)
    { return new LiveTailDynamicsBinding<Node>(nodes, names, nodes.Length, x => x.Name, x => x.Ratio, (x, value) => { x.Ratio = value; ++x.Writes; }); }

    [Test]
    public void AuthoredNodeArrayDrivesTopVsAllWithoutBlanketStrength()
    {
        var tip = new Node("fixture_tip", .7f); var animated = new Node("fixture_anim", 1); var already = new Node("fixture_already", 0);
        var nodes = new[] { tip, animated, already };
        var binding = Bind(nodes, new[] { "fixture_anim", "fixture_already" });
        Assert.That(binding.AnimatedNodeCount, Is.EqualTo(2));
        binding.Begin(LiveTailDynamicsMode.Top, 0);
        binding.ApplyTweenValue(.4f);
        Assert.That(tip.Ratio, Is.EqualTo(1));
        Assert.That(animated.Ratio, Is.EqualTo(.4f));
        Assert.That(already.Ratio, Is.EqualTo(0));
        Assert.That(already.Writes, Is.EqualTo(0));
        binding.Begin(LiveTailDynamicsMode.All, 0);
        binding.ApplyTweenValue(.2f);
        Assert.That(tip.Ratio, Is.EqualTo(.2f));
        Assert.That(animated.Ratio, Is.EqualTo(.2f));
        Assert.That(already.Ratio, Is.EqualTo(0));
    }

    [Test]
    public void BindingRequiresCompleteAuthoredArrayAndRetainsActualNodeIdentity()
    {
        var original = new Node("fixture_anim", 1); var nodes = new[] { original };
        Assert.Throws<ArgumentException>(() => Bind(nodes, null));
        Assert.Throws<ArgumentException>(() => Bind(nodes, new[] { "not_present" }));
        Assert.Throws<ArgumentException>(() => Bind(nodes, new[] { "fixture_anim", "fixture_anim" }));
        var binding = Bind(nodes, new[] { "fixture_anim" });
        Assert.Throws<InvalidOperationException>(() => binding.ApplyTweenValue(0));
        nodes[0] = new Node("replacement", 1);
        binding.Begin(LiveTailDynamicsMode.Top, 0); binding.ApplyTweenValue(.3f);
        Assert.That(original.Ratio, Is.EqualTo(.3f));
        Assert.That(nodes[0].Ratio, Is.EqualTo(1));
    }
}
