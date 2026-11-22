using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LivePropsNativeEvaluatorTests
    {
        static LiveTimelinePropsSettings.PropsConditionData Condition(LiveTimelinePropsSettings.PropsConditionType type, int value)
            => new LiveTimelinePropsSettings.PropsConditionData { Type = type, Value = value };
        static LiveTimelinePropsSettings.PropsConditionGroup Conditions(bool all, bool invalid, params LiveTimelinePropsSettings.PropsConditionData[] data)
            => new LiveTimelinePropsSettings.PropsConditionGroup { satisfiesAllConditions = all, IsInvalid = invalid, propsConditionData = data, propsConditionCount = 0 };

        [Test]
        public void NativeDressAndActorConditionsUseArrayLengthAndFirstSatisfiedExclusion()
        {
            var group = new LiveTimelinePropsSettings.PropsDataGroup { propsConditionGroupCount = 0, propsConditionGroup = new[]
            {
                Conditions(true, true, Condition(LiveTimelinePropsSettings.PropsConditionType.DressId, 100102)),
                Conditions(true, false, Condition(LiveTimelinePropsSettings.PropsConditionType.CharaId, 1001),
                    Condition(LiveTimelinePropsSettings.PropsConditionType.CharaPosition, 19))
            }};
            Assert.That(LivePropContext.Matches(group, 19, 1001, 7), Is.True);
            Assert.That(LivePropContext.Matches(group, 19, 1001, 100102), Is.False);
            Assert.That(LivePropContext.Matches(group, 18, 1001, 7), Is.False);
        }
        [Test]
        public void SingletonDefaultIsNativeSentinelNotAnAlwaysTrueCondition()
        {
            var group = new LiveTimelinePropsSettings.PropsDataGroup { propsConditionGroup = new[]
            { Conditions(true, false, Condition(LiveTimelinePropsSettings.PropsConditionType.Default, 0)) } };
            Assert.That(LivePropContext.Matches(group, 0, 1, 1), Is.False);
            group.propsConditionGroup[0].satisfiesAllConditions = false;
            Assert.That(LivePropContext.Matches(group, 0, 1, 1), Is.False);
            group.propsConditionGroup = Array.Empty<LiveTimelinePropsSettings.PropsConditionGroup>();
            Assert.That(LivePropContext.Matches(group, 0, 1, 1), Is.True);
        }
        [Test]
        public void GenderAndRichResourcesRemainImmutablePerActor()
        {
            var group = new LiveTimelinePropsSettings.PropsDataGroup { isCharaProps = true, IsToonProp = true, IsRichProp = true,
                charaPropsMajorId = 10, charaPropsMinorId = 1, isUseGenderDiffPropsId = true,
                MaleCharaPropsMajorId = 20, MaleCharaPropsMinorId = 2, FemaleCharaPropsMajorId = 30, FemaleCharaPropsMinorId = 3,
                IsFlareCollisionEnabled = true, attachJointNames = new[] { "Elbow_L" } };
            var male = new LivePropDescriptor(group, 1); var female = new LivePropDescriptor(group, 2);
            Assert.That(male.AssetKey, Is.EqualTo("3d/chara/richprop/rich_prop0020_02/pfb_rich_prop0020_02"));
            Assert.That(female.AssetKey, Does.Contain("rich_prop0030_03"));
            Assert.That(male.ClothAssetKey, Does.Contain("toon_prop0020_02/clothes/"));
            Assert.That(male.FlareCollisionParamPath, Is.EqualTo("3d/chara/prop/prop0020_02/flares/ast_chr_prop0020_02_flare"),
                "The native flare branch is deliberately different from the prefab branch.");
            group.attachJointNames[0] = "changed";
            Assert.That(male.AttachJointNames[0], Is.EqualTo("Elbow_L"));
            Assert.That(group.charaPropsMajorId, Is.EqualTo(10));
        }
        [Test]
        public void NativeAnimationUsesHeadFrameAndStartFrameSubframeTimescale()
        {
            var scales = new List<LiveTimelineKeyTimescaleData>
            {
                new LiveTimelineKeyTimescaleData { frame = 0, Timescale = .5f },
                new LiveTimelineKeyTimescaleData { frame = 12, Timescale = 2f }
            };
            // frames10/11=.5,12/13=2; +head30; subframe .005 * START-frame .5.
            float expected = 35f / 60f + .0025f;
            Assert.That(LivePropsEvaluator.AnimationTime(10, 30, 14, 14f / 60f + .005f, scales), Is.EqualTo(expected).Within(1e-6f));
            var clip = new AnimationClip { name = "native head" };
            try
            {
                var current = new LiveTimelineKeyPropsData { frame = 10, AnimationHeadFrame = 30, StartAnimationTime = 999,
                    IsApplyAnimation = true, AnimationClip = clip, attribute = 0 };
                var list = new LiveTimelineKeyTimescaleDataList(); foreach (var key in scales) list.Add(key);
                var info = LivePropsEvaluator.Evaluate("PropsFlags", current, null, 0, 14, 14f / 60f + .005f, list, true);
                Assert.That(info.startAnimationTime, Is.EqualTo(expected).Within(1e-6f));
                Assert.That(info.clipFrame, Is.EqualTo(10)); Assert.That(info.animationHeadFrame, Is.EqualTo(30));
                Assert.That(info.animationClipName, Is.EqualTo(clip.name));
            }
            finally { UnityEngine.Object.DestroyImmediate(clip); }
        }
        [Test]
        public void AttachDerivesFnvHashesAndPreservesExplicitZeroScaleAndPropTarget()
        {
            var key = new LiveTimelineKeyPropsAttachData { _attachJointName = "Elbow_L", _copyPositionJointName = "Mic_Attach_00",
                OffsetScale = Vector3.zero, _attachType = LiveTimelineKeyPropsAttachData.AttachType.Prop, _attachPropId = 2,
                _attachTargetPropNodeName = "actual_node", _propsId = 4 };
            var info = LivePropsEvaluator.EvaluateAttach("PropsFlags", key, null, 0);
            Assert.That(info.attachJointHash, Is.EqualTo(LiveBgColor2Evaluator.NameHash("Elbow_L")));
            Assert.That(info.offsetScale, Is.EqualTo(Vector3.zero));
            Assert.That(info.attachType, Is.EqualTo(LiveTimelineKeyPropsAttachData.AttachType.Prop));
            Assert.That(info.attachPropId, Is.EqualTo(2)); Assert.That(info.attachPropNodeName, Is.EqualTo("actual_node"));
        }
        [Test]
        public void LateLightInterpolatesRawQuaternionComponentsNotSlerp()
        {
            var a = new LiveTimelineKeyPropsData { _directionalLightAngle = new Vector3(-75, 0, 0), UseOriginalDirectionalLight = true };
            var b = new LiveTimelineKeyPropsData { _directionalLightAngle = new Vector3(15, 130, 30), interpolateType = LiveCameraInterpolateType.Linear };
            var result = LivePropsEvaluator.EvaluateLate("PropsFlags", a, b, .4f, Quaternion.Euler(9, 8, 7));
            Quaternion qa = Quaternion.Euler(a._directionalLightAngle), qb = Quaternion.Euler(b._directionalLightAngle);
            var expected = new Quaternion(qa.x + (qb.x - qa.x) * .4f, qa.y + (qb.y - qa.y) * .4f,
                qa.z + (qb.z - qa.z) * .4f, qa.w + (qb.w - qa.w) * .4f);
            Assert.That(result.materialValueSet.DirectionalLightRotation, Is.EqualTo(expected));
            Assert.That(result.materialValueSet.UseDirectionalLight, Is.True);
        }
        [Test]
        public void VariationCarriersRetainNativePrivateSerializedFields()
        {
            var props = JsonUtility.FromJson<LiveTimelinePropsData>("{\"_applyVariation\":true,\"_variationId\":7}");
            var attach = JsonUtility.FromJson<LiveTimelinePropsAttachData>("{\"_applyVariation\":true,\"_variationId\":9}");
            Assert.That(props.IsEnableVariation(id => id == 7), Is.True);
            Assert.That(attach.IsEnableVariation(id => id == 7), Is.False);
            Assert.Throws<InvalidOperationException>(() => props.IsEnableVariation(null));
            Assert.That(new LiveTimelinePropsData().name, Is.EqualTo("PropsFlags"));
            Assert.That(new LiveTimelinePropsData().IsEnableVariation(null), Is.True);
        }
    }
}
