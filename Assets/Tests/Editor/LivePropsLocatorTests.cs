using System;
using System.Collections.Generic;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LivePropsLocatorTests
    {
        static Transform Node(string name, Transform parent, Vector3 position)
        { var node = new GameObject(name).transform; node.SetParent(parent, false); node.localPosition = position; return node; }
        [Test]
        public void StablePoseCreatesOnlyNativeMicNodesAndBracketsHipOffsetExactlyOnce()
        {
            var root = new GameObject("pose"); LiveTimelineCharaLocator locator = null;
            try
            {
                var container = root.AddComponent<UmaContainerCharacter>(); container.ExternalAnimationClock = true;
                container.cySpringDataContainers = new List<CySpringDataContainer>();
                container.BodyScale = 2;
                container.Position = Node("Position", root.transform, new Vector3(3, 0, 5));
                var hip = Node("Hip", container.Position, new Vector3(0, .4f, 0));
                var head = Node("Head", hip, new Vector3(0, 1.8f, 0));
                var chest = Node("Chest", hip, new Vector3(0, 1.2f, 0));
                var waist = Node("Waist", hip, new Vector3(0, .6f, 0));
                container.HeadBone = head.gameObject;
                container.Body = Node("body_wrapper", root.transform, Vector3.zero).gameObject;
                var holder = container.Body.AddComponent<AssetHolder>();
                holder._assetTable = new AssetTable { list = new List<StringObjectPair>
                { new StringObjectPair { Key = "head", Value = head.gameObject }, new StringObjectPair { Key = "waist", Value = waist.gameObject } } };
                holder._assetTableValue = new AssetTableValue { list = new List<StringValuePair>
                { new StringValuePair { Key = "root_offset_ty_value", Value = .05f } } };
                locator = new LiveTimelineCharaLocator(container); var pose = locator.CurrentPose;
                Assert.That(pose.MicStandAttach.parent, Is.SameAs(root.transform));
                Assert.That(pose.MicStandLocator.parent, Is.SameAs(container.Position));
                Assert.That(pose.MicNodeLeft.parent, Is.SameAs(pose.MicStandLocator));
                Assert.That(pose.InitialHeadHeight, Is.EqualTo(head.position.y + .1f).Within(1e-6f));
                locator.liveCharaInitialPosition = new Vector3(10, 0, 20);
                Assert.That(locator.liveCharaInitialHeightHeadPosition.x, Is.Zero);
                Assert.That(locator.liveCharaConstHeightHeadPosition.x, Is.EqualTo(10));
                Vector3 before = hip.localPosition;
                locator.PrepareFrame(1); locator.ApplyAfterAnimation(1); locator.ApplyAfterAnimation(1);
                Assert.That(hip.localPosition.y, Is.EqualTo(before.y + .05f).Within(1e-6f));
                locator.PrepareFrame(2); Assert.That(hip.localPosition, Is.EqualTo(before));
                hip.localPosition = new Vector3(0, .8f, 0); locator.ApplyAfterAnimation(2);
                Assert.That(hip.localPosition.y, Is.EqualTo(.85f).Within(1e-6f));
                locator.PrepareFrame(3); locator.ApplyAfterAnimation(3);
                Assert.That(hip.localPosition.y, Is.EqualTo(.85f).Within(1e-6f));
                Assert.Throws<ArgumentOutOfRangeException>(() => locator.PrepareFrame(2));
                pose.Dispose(); Assert.That(hip.localPosition.y, Is.EqualTo(.8f).Within(1e-6f));
                Assert.That(root.transform.Find("Mic_Attach_00"), Is.Null);
            }
            finally { locator?.Dispose(); Object.DestroyImmediate(root); }
        }
        [Test]
        public void ConstraintAveragesScaleInParentSpaceAndIgnoresDestroyedSourceWithoutCompactingMeaning()
        {
            var root = new GameObject("constraint_sources");
            try
            {
                var parent = Node("scaled_parent", root.transform, Vector3.zero); parent.localScale = new Vector3(2, 3, 4);
                var target = Node("target", parent, Vector3.zero);
                var a = Node("a", root.transform, new Vector3(4, 3, 2)); a.localScale = new Vector3(4, 6, 8);
                var missing = Node("missing", root.transform, Vector3.zero);
                var sources = new[] { new LivePropConstraintSource(missing, 1), new LivePropConstraintSource(a, 1) };
                Object.DestroyImmediate(missing.gameObject);
                Assert.That(LivePropConstraint.Apply(target, 1, true, sources), Is.True);
                Assert.That(target.position, Is.EqualTo(a.position));
                Assert.That(Vector3.Distance(target.localScale, Vector3.one * 2), Is.LessThan(1e-6f));
                Assert.That(LivePropConstraint.Apply(target, 1, false, new[] { new LivePropConstraintSource(a, 0) }), Is.False);
                Assert.That(new LivePropConstraintSource(a, 4).Weight, Is.EqualTo(1));
            }
            finally { Object.DestroyImmediate(root); }
        }
    }
}
