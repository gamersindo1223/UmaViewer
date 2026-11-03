using System;
using System.Linq;
using System.Reflection;
using Gallop.Live.Cutt;
using Gallop.Live.Cyalume;
using NUnit.Framework;
using UnityEngine;

public class CrowdGroupTests
{
    private static void MatrixEquals(Matrix4x4 actual, Matrix4x4 expected)
    {
        for (int i = 0; i < 16; i++) Assert.That(actual[i], Is.EqualTo(expected[i]).Within(0.00001f), "element " + i);
    }

    private static void VectorEquals(Vector3 actual, Vector3 expected)
    {
        Assert.That(Vector3.Distance(actual, expected), Is.LessThan(0.00001f));
    }

    [Test]
    public void NativeSerializedFieldsDefaultsAndDiscriminatorsArePreserved()
    {
        foreach (var type in new[] { typeof(LiveTimelineKeyMobControlData), typeof(LiveTimelineKeyCyalumeControlData) })
        {
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .OrderBy(f => f.MetadataToken).Select(f => f.Name).ToArray();
            Assert.That(fields, Is.EqualTo(new[] { "Position", "Angle", "Scale", "Rotation" }));
            Assert.That(type.IsSerializable, Is.True);
        }
        var mob = new LiveTimelineKeyMobControlData();
        var cyalume = new LiveTimelineKeyCyalumeControlData();
        Assert.That(mob.dataType, Is.EqualTo(LiveTimelineDefine.LiveTimelineKeyDataType.MobControl));
        Assert.That(cyalume.dataType, Is.EqualTo(LiveTimelineDefine.LiveTimelineKeyDataType.CyalumeControl));
        Assert.That(mob.Position, Is.EqualTo(Vector3.zero));
        Assert.That(mob.Angle, Is.EqualTo(Vector3.zero));
        Assert.That(mob.Scale, Is.EqualTo(Vector3.one));
        Assert.That(mob.Rotation, Is.EqualTo(Quaternion.identity));
        Assert.That(cyalume.Position, Is.EqualTo(mob.Position));
        Assert.That(cyalume.Angle, Is.EqualTo(mob.Angle));
        Assert.That(cyalume.Scale, Is.EqualTo(mob.Scale));
        Assert.That(cyalume.Rotation, Is.EqualTo(mob.Rotation));
        var mobTrack = new LiveTimelineMobControlData();
        var cyalumeTrack = new LiveTimelineCyalumeControlData();
        Assert.That(mobTrack.GroupIndex, Is.EqualTo(1));
        Assert.That(cyalumeTrack.GroupIndex, Is.EqualTo(1));
        Assert.That(mobTrack.name, Is.EqualTo("Mob Control"));
        Assert.That(cyalumeTrack.name, Is.EqualTo("Cyalume Control"));
        Assert.That(mobTrack.GetKeyList(), Is.SameAs(mobTrack.Keys));
        Assert.That(cyalumeTrack.GetKeyList(), Is.SameAs(cyalumeTrack.Keys));
        Assert.That(mobTrack.Keys.Count, Is.Zero);
        Assert.That(cyalumeTrack.Keys.Count, Is.Zero);
        Assert.That(typeof(MobCyalumeUpdateInfo).GetFields().Select(f => f.Name),
            Is.EqualTo(new[] { "GroupIndex", "Position", "Rotation", "Scale" }));
    }

    [Test]
    public void LoadCachesUnityZXYEulerRotationForBothChannels()
    {
        var angles = new Vector3(30f, 50f, 70f); // synthetic, noncommuting test rotations
        var expected = Quaternion.AngleAxis(angles.y, Vector3.up)
            * Quaternion.AngleAxis(angles.x, Vector3.right) * Quaternion.AngleAxis(angles.z, Vector3.forward);
        var mob = new LiveTimelineKeyMobControlData { Angle = angles };
        var cyalume = new LiveTimelineKeyCyalumeControlData { Angle = angles };
        mob.OnLoad(null);
        cyalume.OnLoad(null);
        Assert.That(Mathf.Abs(Quaternion.Dot(mob.Rotation, expected)), Is.EqualTo(1f).Within(0.00001f));
        Assert.That(cyalume.Rotation, Is.EqualTo(mob.Rotation));
    }

    [Test]
    public void SamplingUsesNextKeyGateCachedQuaternionsAndUnclampedVectors()
    {
        var current = new LiveTimelineKeyMobControlData { Position = Vector3.one };
        var next = new LiveTimelineKeyMobControlData
        {
            Position = Vector3.one * 3f, Scale = Vector3.one * 2f,
            Angle = new Vector3(90f, 0f, 0f), Rotation = Quaternion.Euler(0f, 120f, 0f)
        };
        var held = CrowdControlSampling.Sample(10, current, next, 0.5f);
        Assert.That(held.GroupIndex, Is.EqualTo(10));
        Assert.That(held.Position, Is.EqualTo(current.Position));
        Assert.That(held.Rotation, Is.EqualTo(current.Rotation));
        next.interpolateType = LiveCameraInterpolateType.Linear;
        var blend = CrowdControlSampling.Sample(10, current, next, 0.25f);
        Assert.That(blend.Rotation, Is.EqualTo(Quaternion.Lerp(current.Rotation, next.Rotation, 0.25f)));
        Assert.That(Quaternion.Angle(blend.Rotation, Quaternion.Slerp(current.Rotation, next.Rotation, 0.25f)), Is.GreaterThan(1f));
        var overshoot = CrowdControlSampling.Sample(10, current, next, 1.5f);
        VectorEquals(overshoot.Position, Vector3.one * 4f);
        VectorEquals(overshoot.Scale, Vector3.one * 2.5f);
        Assert.That(Mathf.Abs(Quaternion.Dot(overshoot.Rotation, next.Rotation)), Is.EqualTo(1f).Within(0.00001f));
        var cyalumeCurrent = new LiveTimelineKeyCyalumeControlData { Position = current.Position };
        var cyalumeNext = new LiveTimelineKeyCyalumeControlData
        {
            Position = next.Position, Rotation = next.Rotation, Scale = next.Scale,
            interpolateType = next.interpolateType
        };
        var cyalume = CrowdControlSampling.Sample(10, cyalumeCurrent, cyalumeNext, 0.25f);
        Assert.That(cyalume.Position, Is.EqualTo(blend.Position));
        Assert.That(cyalume.Rotation, Is.EqualTo(blend.Rotation));
        Assert.That(cyalume.Scale, Is.EqualTo(blend.Scale));
        Assert.That(CrowdControlSampling.Sample(10, current, null, 1f).Position, Is.EqualTo(current.Position));
    }

    [Test]
    public void ArraysHaveElevenDirectlyAddressedSlotsAndNativeInitializationGates()
    {
        var groups = new CrowdGroupMatrices();
        Assert.That(CrowdGroupMatrices.MobGroupMatrixCount, Is.EqualTo(11));
        Assert.That(CrowdGroupMatrices.CyalumeGroupMatrixCount, Is.EqualTo(11));
        for (int i = 0; i < 11; i++)
        {
            MatrixEquals(groups.GetCyalumeMatrix(i), Matrix4x4.identity);
            MatrixEquals(groups.GetMobMatrix(i), Matrix4x4.zero);
        }
        var invalid = new MobCyalumeUpdateInfo { GroupIndex = -1 };
        groups.ApplyMobControl(ref invalid); // ignored before native Initialize
        Assert.That(groups.IsMobDirty, Is.False);
        groups.InitializeMobGroupMatrices();
        Assert.That(groups.IsMobDirty, Is.True);
        Assert.Throws<IndexOutOfRangeException>(() => groups.ApplyMobControl(ref invalid));
        Assert.Throws<IndexOutOfRangeException>(() => groups.ApplyCyalumeControl(ref invalid));
        invalid.GroupIndex = 11;
        Assert.Throws<IndexOutOfRangeException>(() => groups.ApplyMobControl(ref invalid));
        Assert.Throws<IndexOutOfRangeException>(() => groups.ApplyCyalumeControl(ref invalid));
    }

    [TestCase(0)]
    [TestCase(10)]
    public void TRSReplacesOneSlotWithoutOffsetsOrCrossChannelWrites(int index)
    {
        var groups = new CrowdGroupMatrices();
        groups.InitializeMobGroupMatrices();
        var info = new MobCyalumeUpdateInfo
        {
            GroupIndex = index, Position = new Vector3(3f, 4f, 5f),
            Rotation = Quaternion.Euler(0f, 0f, 90f), Scale = new Vector3(2f, 3f, 4f)
        };
        groups.ApplyMobControl(ref info);
        // Independent numeric expectation checks T*R*S, not S*R*T, and no added ground offset.
        VectorEquals(groups.GetMobMatrix(index).MultiplyPoint3x4(new Vector3(1f, 2f, 3f)), new Vector3(-3f, 6f, 17f));
        MatrixEquals(groups.GetCyalumeMatrix(index), Matrix4x4.identity);
        for (int i = 0; i < 11; i++) if (i != index) MatrixEquals(groups.GetMobMatrix(i), Matrix4x4.identity);
        info.Position = Vector3.zero;
        info.Rotation = Quaternion.identity;
        info.Scale = Vector3.one;
        groups.ApplyMobControl(ref info);
        MatrixEquals(groups.GetMobMatrix(index), Matrix4x4.identity);
        info.Position = Vector3.up;
        groups.ApplyCyalumeControl(ref info);
        MatrixEquals(groups.GetMobMatrix(index), Matrix4x4.identity);
        VectorEquals(groups.GetCyalumeMatrix(index).MultiplyPoint3x4(Vector3.zero), Vector3.up);
    }

    [Test]
    public void FlushUsesSeparateShaderGlobalsAndRetainsDisabledCyalumeDirtyState()
    {
        var oldMob = Shader.GetGlobalMatrixArray(CrowdGroupMatrices.MobShaderProperty);
        var oldCyalume = Shader.GetGlobalMatrixArray(CrowdGroupMatrices.CyalumeShaderProperty);
        var identity = Enumerable.Repeat(Matrix4x4.identity, 11).ToArray();
        try
        {
            Shader.SetGlobalMatrixArray(CrowdGroupMatrices.MobShaderProperty, identity);
            Shader.SetGlobalMatrixArray(CrowdGroupMatrices.CyalumeShaderProperty, identity);
            var groups = new CrowdGroupMatrices();
            groups.InitializeMobGroupMatrices();
            var info = new MobCyalumeUpdateInfo
            { GroupIndex = 10, Position = Vector3.right, Rotation = Quaternion.identity, Scale = Vector3.one };
            groups.ApplyMobControl(ref info);
            info.Position = Vector3.up;
            groups.ApplyCyalumeControl(ref info);
            groups.FlushCrowdGroupMatrices();
            Assert.That(groups.IsMobDirty, Is.False);
            Assert.That(groups.IsCyalumeDirty, Is.True);
            VectorEquals(Shader.GetGlobalMatrixArray(CrowdGroupMatrices.MobShaderProperty)[10].MultiplyPoint3x4(Vector3.zero), Vector3.right);
            MatrixEquals(Shader.GetGlobalMatrixArray(CrowdGroupMatrices.CyalumeShaderProperty)[10], Matrix4x4.identity);
            groups.SetCyalumeGroupMatricesEnabled(true);
            groups.FlushGroupMatrix();
            Assert.That(groups.IsCyalumeDirty, Is.False);
            VectorEquals(Shader.GetGlobalMatrixArray(CrowdGroupMatrices.CyalumeShaderProperty)[10].MultiplyPoint3x4(Vector3.zero), Vector3.up);
            VectorEquals(Shader.GetGlobalMatrixArray(CrowdGroupMatrices.MobShaderProperty)[10].MultiplyPoint3x4(Vector3.zero), Vector3.right);
            groups.ResetCrowdGroupMatrices();
            Assert.That(groups.IsMobInitialized, Is.False);
            Assert.That(groups.IsCyalumeEnabled, Is.False);
            Assert.That(groups.IsMobDirty, Is.False);
            Assert.That(groups.IsCyalumeDirty, Is.False);
            foreach (var matrix in Shader.GetGlobalMatrixArray(CrowdGroupMatrices.MobShaderProperty))
                MatrixEquals(matrix, Matrix4x4.identity);
            foreach (var matrix in Shader.GetGlobalMatrixArray(CrowdGroupMatrices.CyalumeShaderProperty))
                MatrixEquals(matrix, Matrix4x4.identity);
        }
        finally
        {
            // Unity rejects an empty SetGlobalMatrixArray; restore neutral matrices if unset.
            Shader.SetGlobalMatrixArray(CrowdGroupMatrices.MobShaderProperty, oldMob == null || oldMob.Length == 0 ? identity : oldMob);
            Shader.SetGlobalMatrixArray(CrowdGroupMatrices.CyalumeShaderProperty, oldCyalume == null || oldCyalume.Length == 0 ? identity : oldCyalume);
        }
    }
}
