using System;
using System.Linq;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;

namespace UmaViewer.Fidelity.Tests
{
    // In-memory event fixtures; no Unity player loop, game connection, files or draw.
    public class GachaStageCameraTests
    {
        [TestCase(1, false)]
        [TestCase(2, true)]
        [TestCase(5, true)]
        [TestCase(9, true)]
        [TestCase(10, false)]
        public void NativeLateUpdateGuardDoesNotDoublePanTheTenResultCamera(int count, bool enabled)
        {
            var camera = new GachaStageCamera(Events(), count);
            Assert.That(camera.CountIndex, Is.EqualTo(count - 1));
            Assert.That(camera.UsesCountOverride, Is.EqualTo(enabled));
            if (!enabled)
            {
                var state = camera.Evaluate(5);
                Assert.That(state.Offset, Is.EqualTo(Vector3.zero));
                Assert.That(state.CameraMotionTime, Is.EqualTo(5));
                Assert.That(state.JumpFrame, Is.EqualTo(-1));
                Assert.That(state.HoldCameraMotion, Is.False);
            }
        }

        [Test]
        public void ZoomOverwritesXZWithoutTweeningOrUsingAuthoredY()
        {
            var settings = new GachaStageCamera.ZoomSettings
            {
                Frame = 30, EndFrame = 60,
                OffsetPosArray = new[] { new Vector3(2, 100, 4), new Vector3(-7, 200, -9) }
            };
            var previous = new Vector3(1, 8, 3);
            Assert.That(GachaStageCamera.ZoomOffset(settings, 1, 1, previous), Is.EqualTo(new Vector3(-7, 8, -9)));
            Assert.That(GachaStageCamera.ZoomOffset(settings, 1, 1.5f, previous), Is.EqualTo(new Vector3(-7, 8, -9)));
            Assert.That(GachaStageCamera.ZoomOffset(settings, 1, 2, previous), Is.EqualTo(new Vector3(-7, 8, -9)));
            Assert.That(GachaStageCamera.ZoomOffset(settings, 1, 2.01f, previous), Is.EqualTo(Vector3.zero));
        }

        [Test]
        public void PanPreservesYZAndMultipliesTheAuthoredCurveRatherThanLerping()
        {
            var settings = Pan();
            settings.TargetPosArray[1] = new Vector3(8, 999, 999);
            var curve = settings.Less5Curve.CreateCurve();
            Vector3 result = GachaStageCamera.PanOffset(settings, 1, 2, new Vector3(100, 7, 9), curve);
            Assert.That(result, Is.EqualTo(new Vector3(2, 7, 9)));
            Assert.That(GachaStageCamera.PanOffset(settings, 1, -10, Vector3.one, curve).x, Is.EqualTo(0));
            Assert.That(GachaStageCamera.PanOffset(settings, 1, 100, Vector3.one, curve).x, Is.EqualTo(8));
        }

        [TestCase(5, 0.25f)]
        [TestCase(6, 0.75f)]
        public void CurveBorderUsesCountIndexNotCount(int count, float factor)
        {
            var events = Events(new EventData { eventId = 13, serializedParamter = JsonUtility.ToJson(Pan()) });
            var state = new GachaStageCamera(events, count).Evaluate(2);
            Assert.That(state.Offset.x, Is.EqualTo(8 * factor).Within(0.00001));
            Assert.That(state.CameraMotionTime, Is.EqualTo(1));
            Assert.That(state.HoldCameraMotion, Is.True);
        }

        [Test]
        public void PanFramesAreAbsoluteAndFallbackTimeUsesIndex()
        {
            var settings = Pan();
            Assert.That(GachaStageCamera.PanEnd(settings, 4), Is.EqualTo(3));
            settings.PanTimeOverride = false;
            settings.GateMoveTime = 0.75f;
            Assert.That(GachaStageCamera.PanEnd(settings, 4), Is.EqualTo(4));
            settings.TargetPosOverride = false;
            settings.GateDistance = 2;
            var p = GachaStageCamera.PanOffset(settings, 4, 4, Vector3.zero,
                settings.Less5Curve.CreateCurve(), new Vector3(3, 900, 800));
            Assert.That(p.x, Is.EqualTo(13));
            Assert.That(p.y, Is.Zero);
            Assert.That(p.z, Is.Zero);
        }

        [Test]
        public void PanEndRestoresOffsetResumesCameraAndRequestsSkipPlusOneOnlyOnce()
        {
            var camera = new GachaStageCamera(Events(new EventData { eventId = 13, serializedParamter = JsonUtility.ToJson(Pan()) }), 2);
            Assert.That(camera.Evaluate(1).HoldCameraMotion, Is.False);
            Assert.That(camera.Evaluate(1.1f).HoldCameraMotion, Is.True);
            Assert.That(camera.Evaluate(2.5f).ShakeEnabled, Is.False);
            var end = camera.Evaluate(3);
            Assert.That(end.JumpFrame, Is.EqualTo(121));
            Assert.That(end.CameraMotionTime, Is.EqualTo(121f / 30));
            Assert.That(end.Offset, Is.EqualTo(Vector3.zero));
            Assert.That(end.ShakeEnabled, Is.True);
            Assert.That(end.HidePanEffects, Is.True);
            Assert.That(camera.Evaluate(121f / 30).JumpFrame, Is.EqualTo(-1));
            // Rewind is derived from time, not a stale already-completed flag.
            Assert.That(camera.Evaluate(2).HoldCameraMotion, Is.True);
        }

        [Test]
        public void PublicCurveJsonPreservesWeightsTangentsAndWrapModes()
        {
            const string json = "{\"keys\":[{\"time\":0,\"value\":2,\"inTangent\":3,\"outTangent\":4,\"inWeight\":0.2,\"outWeight\":0.3,\"weightedMode\":3},{\"time\":1,\"value\":5,\"inTangent\":6,\"outTangent\":7}],\"preWrapMode\":2,\"postWrapMode\":4}";
            var curve = JsonUtility.FromJson<GachaStageCamera.CurveSettings>(json).CreateCurve();
            Assert.That(curve.length, Is.EqualTo(2));
            Assert.That(curve.keys[0].inTangent, Is.EqualTo(3));
            Assert.That(curve.keys[0].outTangent, Is.EqualTo(4));
            Assert.That(curve.keys[0].inWeight, Is.EqualTo(0.2f));
            Assert.That(curve.keys[0].outWeight, Is.EqualTo(0.3f));
            Assert.That(curve.keys[0].weightedMode, Is.EqualTo(WeightedMode.Both));
            Assert.That(curve.preWrapMode, Is.EqualTo(WrapMode.Loop));
            Assert.That(curve.postWrapMode, Is.EqualTo(WrapMode.PingPong));
        }

        [Test]
        public void MissingAuthoredArraysAndCurvesFailRatherThanInventingValues()
        {
            var settings = Pan();
            settings.TargetPosArray = Array.Empty<Vector3>();
            Assert.Throws<InvalidOperationException>(() => new GachaStageCamera(Events(
                new EventData { eventId = 13, serializedParamter = JsonUtility.ToJson(settings) }), 2));
            Assert.Throws<InvalidOperationException>(() => new GachaStageCamera.CurveSettings().CreateCurve());
        }

        [Test]
        public void CameraSettingsBeforeEntryDoNotFireAsOldEvents()
        {
            var camera = new GachaStageCamera(Events(new EventData
                { eventId = 13, serializedParamter = JsonUtility.ToJson(Pan()) }), 2, 31);
            var state = camera.Evaluate(2);
            Assert.That(state.Offset, Is.EqualTo(Vector3.zero));
            Assert.That(state.HoldCameraMotion, Is.False);
        }

        [Test]
        public void CountOffsetIsOutsideFollowScaleAndResultOffsetIsNotScaledTwice()
        {
            Vector3 actual = GachaStageCamera.ComposePosition(new Vector3(10, 20, 30),
                new Vector3(1, 2, 3), Quaternion.identity, 2,
                new Vector3(4, 5, 6), Quaternion.identity, Vector3.zero, new Vector3(7, 8, 9));
            Assert.That(actual, Is.EqualTo(new Vector3(26, 40, 54)));
            Quaternion facing = Quaternion.Euler(0, 90, 0);
            Vector3 rotated = GachaStageCamera.ComposePosition(new Vector3(10, 20, 30),
                Vector3.zero, facing, 2, Vector3.right, Quaternion.identity, Vector3.zero, Vector3.zero);
            Assert.That(Vector3.Distance(rotated, new Vector3(10, 20, 30) + facing * (Vector3.right * 2)), Is.LessThan(0.00001));
        }

        private static TimelineKeyEventDataList Events(params EventData[] items)
        {
            var result = new TimelineKeyEventDataList();
            result.thisList.Add(new TimelineKeyEventData { _frame = 30, eventList = items.ToList() });
            return result;
        }

        private static GachaStageCamera.PanSettings Pan()
            => new GachaStageCamera.PanSettings
            {
                Frame = 30, TargetPosOverride = true, PanTimeOverride = true,
                TargetPosArray = Enumerable.Repeat(new Vector3(8, 50, 60), 10).ToArray(),
                PanFrameArray = Enumerable.Repeat(90, 10).ToArray(),
                ShakeStopFrameArray = Enumerable.Repeat(75, 10).ToArray(),
                CountBorder = 5, SkipForEndFrame = 120,
                Less5Curve = Curve(0, 2), More5Curve = Curve(2, 0)
            };

        private static GachaStageCamera.CurveSettings Curve(float startSlope, float endSlope)
            => new GachaStageCamera.CurveSettings
            {
                preWrapMode = 8, postWrapMode = 8,
                keys = new[]
                {
                    new GachaStageCamera.CurveKey { time = 0, value = 0, inTangent = startSlope, outTangent = startSlope },
                    new GachaStageCamera.CurveKey { time = 1, value = 1, inTangent = endSlope, outTangent = endSlope }
                }
            };
    }
}
