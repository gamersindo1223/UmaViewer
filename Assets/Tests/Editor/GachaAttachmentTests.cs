using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaAttachmentTests
    {
        readonly List<GameObject> objects = new List<GameObject>();
        GameObject New(string name, Transform parent = null)
        {
            var value = new GameObject(name);
            value.hideFlags = HideFlags.HideAndDontSave;
            if (parent != null) value.transform.SetParent(parent, false);
            objects.Add(value);
            return value;
        }
        [TearDown]
        public void Cleanup()
        {
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            objects.Clear();
        }

        [Test]
        public void RegistryUsesWorksheetIndicesAndTypedSearchIds()
        {
            var character = New("Character").AddComponent<UmaContainerCharacter>();
            character.Position = New("Position", character.transform).transform;
            var hand = New("Hand", character.Position).transform;
            var prop = New("Prop").transform;
            var camera = New("Camera").transform;
            var registry = new GachaAttachmentRegistry();
            registry.RegisterCharacter(4, character);
            registry.RegisterProp("prop-id", prop);
            registry.RegisterCamera(1000, camera);
            Assert.That(registry.Resolve(4, null, "Hand"), Is.SameAs(hand));
            Assert.That(registry.Resolve(-1, null, "Hand", 4), Is.SameAs(hand));
            Assert.That(registry.Resolve(-1, null, "Hand"), Is.Null);
            Assert.That(registry.Resolve(0, null, "Hand"), Is.Null);
            Assert.That(registry.Resolve(7000, "prop-id", null), Is.SameAs(prop));
            Assert.That(registry.Resolve(4000, "prop-id", null), Is.Null);
            Assert.That(registry.Resolve(1000, null, null), Is.SameAs(camera));
            Assert.Throws<InvalidOperationException>(() => registry.RegisterProp("prop-id", New("Duplicate").transform));
        }

        [Test]
        public void PositionOnlyAttachmentDoesNotInheritTargetRotationOrScale()
        {
            var root = New("Session").transform;
            var target = New("Target").transform;
            target.position = new Vector3(4, 5, 6);
            target.rotation = Quaternion.Euler(20, 70, 35);
            target.localScale = new Vector3(2, 3, 4);
            var effect = New("Effect", root).transform;
            var registry = new GachaAttachmentRegistry();
            registry.RegisterProp("target", target);
            var key = new TimelineKeyEffectData
            {
                _frame = 0, _attach = true, _attachCharacterIndex = 7000, _attachLocatorSearchId = "target",
                _attachUsePos = true, _attachUsePosX = true, _attachUsePosY = true, _attachUsePosZ = true,
                _attachUseRot = false, _attachUseScale = false,
                _usePosition = true, _pos = new Vector3(0.1f, 0.2f, 0.3f),
                _useRotation = true, _rot = Vector3.zero, _useLocalRotation = true, _localRot = new Vector3(0, -5, -14),
                _useScale = true, _scale = Vector3.one
            };
            var attachment = new GachaEffectAttachment(effect, root, registry);
            attachment.Evaluate(new[] { key }, 0, 0);
            Assert.That(Vector3.Distance(effect.position, target.position + target.rotation * key._pos), Is.LessThan(0.00001f));
            Assert.That(Quaternion.Angle(effect.rotation, Quaternion.Euler(key._localRot)), Is.LessThan(0.01f));
            Assert.That(Vector3.Distance(effect.lossyScale, Vector3.one), Is.LessThan(0.00001f));
            Assert.That(effect.parent, Is.SameAs(root));
        }

        [Test]
        public void AttachmentMasksRemainIndependentAndBackwardKeysRestoreTarget()
        {
            var root = New("Session").transform;
            var target = New("Target").transform;
            target.position = new Vector3(4, 5, 6);
            var effect = New("Effect", root).transform;
            var registry = new GachaAttachmentRegistry(); registry.RegisterProp("target", target);
            var keys = new[]
            {
                new TimelineKeyEffectData { _frame = 0, _attach = true, _attachCharacterIndex = 7000,
                    _attachLocatorSearchId = "target", _attachUsePos = true, _attachUsePosX = true, _attachUsePosZ = true },
                new TimelineKeyEffectData { _frame = 30, _detach = true, _detachStayTransform = true }
            };
            var attachment = new GachaEffectAttachment(effect, root, registry);
            attachment.Evaluate(keys, 0, 0);
            Assert.That(effect.position, Is.EqualTo(new Vector3(4, 0, 6)));
            attachment.Evaluate(keys, 1, 1);
            target.position = new Vector3(7, 8, 9);
            attachment.Evaluate(keys, 1, 1.5f);
            Assert.That(effect.position, Is.EqualTo(new Vector3(4, 5, 6)));
            attachment.Evaluate(keys, 0, 0);
            Assert.That(effect.position, Is.EqualTo(new Vector3(7, 0, 9)));
        }

        [Test]
        public void SelfAttachmentIsRejected()
        {
            var root = New("Session").transform;
            var effect = New("Effect", root).transform;
            var registry = new GachaAttachmentRegistry(); registry.RegisterEffect("self", effect);
            var key = new TimelineKeyEffectData { _attach = true, _attachCharacterIndex = 4000, _attachLocatorSearchId = "self" };
            var attachment = new GachaEffectAttachment(effect, root, registry);
            Assert.Throws<InvalidOperationException>(() => attachment.Evaluate(new[] { key }, 0, 0));
        }
    }
}
