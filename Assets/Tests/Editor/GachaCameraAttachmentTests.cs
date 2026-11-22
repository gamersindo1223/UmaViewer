using System.Collections.Generic;
using System.Reflection;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // In-memory sessions only: exercise the production anchor/registry/attachment paths,
    // without loading assets, changing the active replay or importing a user scene.
    public class GachaCameraAttachmentTests
    {
        const float Tolerance = 0.0001f;
        const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        readonly List<GameObject> objects = new List<GameObject>();
        readonly List<GachaReplaySession> sessions = new List<GachaReplaySession>();

        GameObject New(string name, Transform parent = null)
        {
            var value = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave };
            if (parent != null) value.transform.SetParent(parent, false);
            objects.Add(value);
            return value;
        }

        GachaReplaySession NewSession()
        {
            var session = New("Synthetic camera attachment session").AddComponent<GachaReplaySession>();
            sessions.Add(session);
            return session;
        }

        static void Set(GachaReplaySession session, string field, object value)
            => typeof(GachaReplaySession).GetField(field, PrivateInstance).SetValue(session, value);

        static void Invoke(GachaReplaySession session, string method, params object[] arguments)
            => typeof(GachaReplaySession).GetMethod(method, PrivateInstance).Invoke(session, arguments);

        static GachaAttachmentRegistry Register(GachaReplaySession session)
        {
            var registry = new GachaAttachmentRegistry();
            Invoke(session, "RegisterCameraAttachment", registry);
            return registry;
        }

        static void UpdateAnchor(GachaReplaySession session, Vector3 countOffset, Vector3 followPosition,
            Quaternion followRotation, float modelScale, Vector3 motionPosition, Quaternion motionRotation,
            Vector3 motionScale, Vector3 defaultPosition)
        {
            Set(session, "_keptPosition", motionPosition);
            Set(session, "_keptRotation", motionRotation);
            Set(session, "_keptScale", motionScale);
            Invoke(session, "UpdateCameraAttachment", countOffset, followPosition, followRotation,
                modelScale, defaultPosition);
        }

        static TimelineKeyEffectData PositionOnlyKey() => new TimelineKeyEffectData
        {
            _frame = 0, _attach = true, _attachCharacterIndex = 1000,
            _attachUsePos = true, _attachUsePosX = true, _attachUsePosY = true, _attachUsePosZ = true,
            _attachUseRot = false, _attachUseScale = false,
            _usePosition = true, _pos = new Vector3(0, 0, -24.81f),
            _useRotation = true, _rot = Vector3.zero,
            _useScale = true, _scale = new Vector3(1.2f, 2, 0.4f)
        };

        static void AssertVector(Vector3 actual, Vector3 expected)
            => Assert.That(Vector3.Distance(actual, expected), Is.LessThan(Tolerance));

        [TearDown]
        public void TearDown()
        {
            foreach (var session in sessions)
            {
                if (session == null) continue;
                // These fixture-owned objects use immediate teardown; the anchor itself
                // remains session-owned and is released by the real production Stop path.
                Set(session, "_camera", null);
                Set(session, "_cameraMotion", null);
                session.Stop();
            }
            for (int i = objects.Count - 1; i >= 0; i--)
                if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            sessions.Clear();
            objects.Clear();
        }

        [Test]
        public void Category1000SharesOwnedAnchorAcrossCutsNotRawSamplerOrRenderCamera()
        {
            var session = NewSession();
            var camera = New("Final render camera", session.transform).AddComponent<Camera>();
            camera.enabled = false;
            var rawMotion = New("Raw animation sampler", session.transform).transform;
            Set(session, "_camera", camera);
            Set(session, "_cameraMotion", rawMotion);
            var first = Register(session);
            var anchor = first.Resolve(1000, null, null);
            int children = session.transform.childCount;
            var second = Register(session);

            Assert.That(anchor, Is.Not.Null);
            Assert.That(anchor, Is.Not.SameAs(camera.transform));
            Assert.That(anchor, Is.Not.SameAs(rawMotion));
            Assert.That(anchor.parent, Is.SameAs(session.transform));
            Assert.That(anchor.GetComponent<Camera>(), Is.Null);
            Assert.That(anchor.GetComponent<Animator>(), Is.Null);
            Assert.That(second.Resolve(1000, null, null), Is.SameAs(anchor));
            Assert.That(first.Resolve(1000, null, "absent locator"), Is.SameAs(anchor));
            Assert.That(session.transform.childCount, Is.EqualTo(children));
        }

        [TestCase(0.65f)]
        [TestCase(1.8f)]
        [TestCase(2.25f)]
        public void EvaluatedAnchorIncludesCountDefaultFollowAndScaleButExcludesRenderChild(float modelScale)
        {
            var session = NewSession();
            session.transform.SetPositionAndRotation(new Vector3(-3, 4, 7), Quaternion.Euler(8, 27, -5));
            session.transform.localScale = new Vector3(1.5f, 0.75f, 2);
            var camera = New("Final render camera", session.transform).AddComponent<Camera>();
            camera.enabled = false;
            Set(session, "_camera", camera);
            var rawMotion = New("Uncomposed animation sampler", session.transform).transform;
            rawMotion.localPosition = new Vector3(100, 200, 300);
            Set(session, "_cameraMotion", rawMotion);
            Vector3 countOffset = new Vector3(10, 1, -4), followPosition = new Vector3(-1, 0.8f, 3);
            Vector3 motionPosition = new Vector3(1.2f, 2.3f, 4.4f), defaultPosition = new Vector3(12, 0, 3);
            Vector3 childPosition = new Vector3(0.3f, 1.5f, -2.1f), encodedScale = new Vector3(53, 0, 0.2f);
            Quaternion followRotation = Quaternion.Euler(7, 62, -9), motionRotation = Quaternion.Euler(11, -26, 4);
            Quaternion childRotation = Quaternion.Euler(0, 180, 0);
            Set(session, "_cameraChildPosition", childPosition);
            Set(session, "_cameraChildRotation", childRotation);
            // Preserve the existing final-camera composition exactly, including its child.
            camera.transform.SetPositionAndRotation(session.transform.TransformPoint(
                GachaStageCamera.ComposePosition(countOffset, followPosition, followRotation, modelScale,
                    motionPosition, motionRotation, childPosition, defaultPosition)),
                session.transform.rotation * followRotation * motionRotation * childRotation);
            camera.fieldOfView = GachaTimelineMath.CameraFov(encodedScale, 60, 0);
            camera.nearClipPlane = 0.13f;
            camera.farClipPlane = 765;
            Vector3 renderPosition = camera.transform.position, renderScale = camera.transform.localScale;
            Quaternion renderRotation = camera.transform.rotation;
            float fov = camera.fieldOfView, near = camera.nearClipPlane, far = camera.farClipPlane;
            var registry = Register(session);

            UpdateAnchor(session, countOffset, followPosition, followRotation, modelScale,
                motionPosition, motionRotation, encodedScale, defaultPosition);

            var anchor = registry.Resolve(1000, null, null);
            // Independent expanded expression: neither the default nor count offset
            // receives a second model-scale multiplication or the render-child rotation.
            AssertVector(anchor.position, session.transform.TransformPoint(countOffset + followPosition
                + followRotation * (modelScale * motionPosition + defaultPosition)));
            Assert.That(Quaternion.Angle(anchor.rotation,
                session.transform.rotation * followRotation * motionRotation), Is.LessThan(0.05f));
            AssertVector(anchor.localScale, encodedScale * modelScale);
            Assert.That(Vector3.Distance(anchor.position, renderPosition), Is.GreaterThan(0.1f));
            Assert.That(Quaternion.Angle(anchor.rotation, renderRotation), Is.GreaterThan(179.9f));
            Assert.That(camera.transform.position, Is.EqualTo(renderPosition));
            Assert.That(camera.transform.rotation, Is.EqualTo(renderRotation));
            Assert.That(camera.transform.localScale, Is.EqualTo(renderScale));
            Assert.That(camera.fieldOfView, Is.EqualTo(fov));
            Assert.That(camera.nearClipPlane, Is.EqualTo(near));
            Assert.That(camera.farClipPlane, Is.EqualTo(far));
            Assert.That(rawMotion.localPosition, Is.EqualTo(new Vector3(100, 200, 300)));
        }

        [Test]
        public void NegativeAuthoredZIsInFrontOfChildYawCameraWithoutChangingKeyOrScalingOffset()
        {
            var session = NewSession();
            var registry = Register(session);
            UpdateAnchor(session, new Vector3(8, 0, 3), new Vector3(1, 2, 0), Quaternion.Euler(0, 31, 0),
                2, new Vector3(0, 1, 4), Quaternion.Euler(10, -24, 3), new Vector3(49, 0, 0.1f),
                new Vector3(5, 0, 2));
            var anchor = registry.Resolve(1000, null, null);
            var camera = New("Yawed render camera", session.transform).AddComponent<Camera>();
            camera.enabled = false;
            camera.transform.SetPositionAndRotation(anchor.position, anchor.rotation * Quaternion.Euler(0, 180, 0));
            var legacyRegistry = new GachaAttachmentRegistry();
            legacyRegistry.RegisterCamera(1000, camera.transform);
            var legacyEffect = New("Incorrect camera attachment", session.transform).transform;
            var effect = New("Native camera attachment", session.transform).transform;
            var key = PositionOnlyKey();
            var keys = new[] { key };
            new GachaEffectAttachment(legacyEffect, session.transform, legacyRegistry).Evaluate(keys, 0, 0);
            new GachaEffectAttachment(effect, session.transform, registry).Evaluate(keys, 0, 0);

            Assert.That(Vector3.Dot(camera.transform.forward, legacyEffect.position - camera.transform.position),
                Is.EqualTo(-24.81f).Within(Tolerance));
            Assert.That(Vector3.Dot(camera.transform.forward, effect.position - camera.transform.position),
                Is.EqualTo(24.81f).Within(Tolerance));
            AssertVector(effect.position, anchor.position + anchor.rotation * key._pos);
            AssertVector(effect.localScale, key._scale);
            Assert.That(Quaternion.Angle(effect.rotation, Quaternion.identity), Is.LessThan(0.01f));
            Assert.That(effect.parent, Is.SameAs(session.transform));
            Assert.That(key._pos, Is.EqualTo(new Vector3(0, 0, -24.81f)));
            Assert.That(key._rot, Is.EqualTo(Vector3.zero));
            Assert.That(key._attachUseRot, Is.False);
            Assert.That(key._attachUseScale, Is.False);
        }

        [Test]
        public void RepeatedAndBackwardUpdatesMoveCachedAttachmentWithoutRebindingOrAccumulating()
        {
            var session = NewSession();
            var registry = Register(session);
            var anchor = registry.Resolve(1000, null, null);
            var effect = New("Following effect", session.transform).transform;
            var attachment = new GachaEffectAttachment(effect, session.transform, registry);
            var key = PositionOnlyKey();
            var keys = new[] { key };
            Vector3 firstPosition = Vector3.zero;
            foreach (float offset in new[] { 1f, 4f, 4f, 1f })
            {
                UpdateAnchor(session, new Vector3(offset, 0, 0), Vector3.up, Quaternion.Euler(0, offset * 10, 0),
                    1.5f, new Vector3(0, 2, offset), Quaternion.Euler(5, 20, 0), new Vector3(50, 0, 0.3f),
                    new Vector3(3, 0, 1));
                attachment.Evaluate(keys, 0, 0);
                Assert.That(registry.Resolve(1000, null, null), Is.SameAs(anchor));
                AssertVector(effect.position, anchor.position + anchor.rotation * key._pos);
                if (firstPosition == Vector3.zero) firstPosition = effect.position;
            }
            AssertVector(effect.position, firstPosition);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ReleaseAndOwnerDestructionRemoveOwnedAnchor(bool destroyOwner)
        {
            var session = NewSession();
            var registry = Register(session);
            var anchor = registry.Resolve(1000, null, null);
            if (destroyOwner) Object.DestroyImmediate(session.gameObject);
            else
            {
                session.Stop();
                session.Stop();
                session.Restart();
                session.Seek(0);
                Assert.That(session.IsReleased, Is.True);
                Assert.That(session.IsPlaying, Is.False);
                Assert.That(typeof(GachaReplaySession).GetField("_cameraAttachment", PrivateInstance).GetValue(session), Is.Null);
                Assert.That(session.transform.childCount, Is.Zero);
            }
            Assert.That(anchor == null, Is.True, "The session must not leave an orphan camera locator.");
            Assert.That(registry.Resolve(1000, null, null) == null, Is.True);
        }
    }
}
