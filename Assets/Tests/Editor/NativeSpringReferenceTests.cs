using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Gallop;
using NUnit.Framework;
using UnityEngine;

public sealed class NativeSpringReferenceTests
{
    [Serializable] public class Node
    {
        public float[] initRotation, parentRotation, finalRotation, axis, target, previous, force, aim, diff, self,
            limitMin, limitMax, animation, skirtNormal, skirtPoint, connected;
        public float length, stiffness, drag, radius, gravity, verticalSlow, verticalFast, horizontalSlow, horizontalFast, dynamicRatio, moveApply;
        public bool checkCharacter, skip, limited, skirt, additive;
        public int[] indices;
        public int parentIndex;
    }
    [Serializable] public class Collision
    {
        public float[] position, position2, normal;
        public int type, parentIndex;
        public bool inner, enabled, character;
        public float radius, distance;
    }
    [Serializable] public class Parent { public float[] position, rotation; }
    [Serializable] public class Settings
    {
        public float stiffnessRate, dragRate, gravityRate, windStrength, timeScale, moveRate, addMoveRate, springRate;
        public float[] wind;
        public bool collisions, is60;
    }
    [Serializable] public class ReferenceCase
    {
        public string id, status;
        public Node[] nodes, expected;
        public Collision[] colliders;
        public Parent[] parents;
        public Settings settings;
        public int steps;
    }
    [Serializable] private class Fixture { public string sourceSha256, method; public ReferenceCase[] cases; }

    private static Fixture ReadFixture() => JsonUtility.FromJson<Fixture>(File.ReadAllText(
        Path.Combine(Application.dataPath, "Tests/Editor/Fixtures/NativeSpringReference.json")));
    public static IEnumerable<TestCaseData> Cases()
    {
        foreach (var item in ReadFixture().cases)
            yield return new TestCaseData(item).SetName("NativeSpring_" + item.id);
    }
    private static Vector3 V(float[] v) => new Vector3(v[0], v[1], v[2]);
    private static Quaternion Q(float[] q) => new Quaternion(q[0], q[1], q[2], q[3]);
    private static NativeSpringWorking W(Node n)
    {
        var w = new NativeSpringWorking
        {
            InitLocalRotation = Q(n.initRotation), ParentRotation = Q(n.parentRotation), FinalRotation = Q(n.finalRotation),
            BoneAxis = V(n.axis), TargetPosition = V(n.target), PrevTargetPosition = V(n.previous), Force = V(n.force),
            AimVector = V(n.aim), Diff = V(n.diff), SelfPosition = V(n.self), LimitRotationMin = V(n.limitMin), LimitRotationMax = V(n.limitMax),
            AnimationRotation = Q(n.animation), SkirtKneeNormal = V(n.skirtNormal), SkirtNormalPos = V(n.skirtPoint), ConnectedForce = V(n.connected),
            InitBoneDistance = n.length, StiffnessForce = n.stiffness, DragForce = n.drag, CollisionRadius = n.radius, Gravity = n.gravity,
            VerticalWindRateSlow = n.verticalSlow, VerticalWindRateFast = n.verticalFast, HorizontalWindRateSlow = n.horizontalSlow,
            HorizontalWindRateFast = n.horizontalFast, DynamicRatio = n.dynamicRatio, MoveSpringApplyRate = n.moveApply,
            CheckCharaCollision = n.checkCharacter, IsSkip = n.skip, IsLimit = n.limited, IsCheckSkirtKnee = n.skirt,
            IsAddSpring = n.additive ? 1 : 0, ParentWorkIndex = n.parentIndex, ActiveCollision = n.indices.Length
        };
        for (int i = 0; i < n.indices.Length; ++i) w.SetCollisionIndex(i, n.indices[i]);
        return w;
    }
    private static void Vec(Vector3 actual, float[] expected, string field)
    {
        Assert.That(Vector3.Distance(actual, V(expected)), Is.LessThan(.00002f), field);
    }
    private static void Rot(Quaternion actual, float[] expected, string field)
    {
        Quaternion e = Q(expected);
        // Component residual avoids Quaternion.Angle's float-acos noise near exact agreement.
        float direct = Mathf.Abs(actual.x-e.x)+Mathf.Abs(actual.y-e.y)+Mathf.Abs(actual.z-e.z)+Mathf.Abs(actual.w-e.w);
        float opposite = Mathf.Abs(actual.x+e.x)+Mathf.Abs(actual.y+e.y)+Mathf.Abs(actual.z+e.z)+Mathf.Abs(actual.w+e.w);
        Assert.That(Mathf.Min(direct, opposite), Is.LessThan(.0001f), field);
    }

    [Test] public void FixtureComesFromLocalInstructionOracleAndAllCasesReturned()
    {
        var f = ReadFixture();
        Assert.That(f.sourceSha256, Is.EqualTo("46a12073131272957489c9bcb386b1070f418e7b8c627f3030f6fd3930de55a3"));
        Assert.That(f.cases.Length, Is.EqualTo(42));
        foreach (var c in f.cases) Assert.That(c.status, Is.EqualTo("returned"), c.id);
    }

    [Test] public void CurrentAbiIsNotLegacyDereScriptLayout()
    {
        Assert.That(Marshal.SizeOf<NativeSpringWorking>(), Is.EqualTo(0x168));
        Assert.That(Marshal.OffsetOf<NativeSpringWorking>(nameof(NativeSpringWorking.ConnectedForce)).ToInt32(), Is.EqualTo(0x144));
        Assert.That(Marshal.OffsetOf<NativeSpringWorking>(nameof(NativeSpringWorking.IsAddSpring)).ToInt32(), Is.EqualTo(0x164));
        Assert.That(Marshal.SizeOf<NativeSpringCollision>(), Is.EqualTo(0x4c));
        Assert.That(Marshal.SizeOf<NativeSpringParent>(), Is.EqualTo(0x20));
        Assert.That(typeof(NativeSpringWorking).Namespace, Is.EqualTo("Gallop"));
        Assert.That(typeof(global::NativeClothWorking).Namespace, Is.Null.Or.Empty);
    }

    [TestCaseSource(nameof(Cases))]
    public void ManagedProductionKernelMatchesNativeInstructionReference(ReferenceCase c)
    {
        Assert.That(c.status, Is.EqualTo("returned"));
        var nodes = new NativeSpringWorking[c.nodes.Length];
        for (int i = 0; i < nodes.Length; ++i) nodes[i] = W(c.nodes[i]);
        var collisions = new NativeSpringCollision[c.colliders.Length];
        for (int i = 0; i < collisions.Length; ++i)
        {
            var v = c.colliders[i]; collisions[i] = new NativeSpringCollision
            { Position = V(v.position), Position2 = V(v.position2), Normal = V(v.normal), Type = v.type,
                IsInner = v.inner, Radius = v.radius, Distance = v.distance, ParentWorkIndex = v.parentIndex,
                IsEnable = v.enabled ? 1 : 0, IsCharaCollision = v.character ? 1 : 0 };
        }
        var parents = new NativeSpringParent[c.parents.Length];
        for (int i = 0; i < parents.Length; ++i) parents[i] = new NativeSpringParent
        { WorldPosition = V(c.parents[i].position), WorldRotation = Q(c.parents[i].rotation) };
        var s = c.settings;
        for (int frame = 0; frame < c.steps; ++frame)
        {
            for (int i = 0; i < nodes.Length; ++i) nodes[i].AnimationRotation = Q(c.nodes[i].animation);
            NativeSpringSolver.UpdateChain(nodes, nodes.Length, collisions, parents, s.stiffnessRate, s.dragRate, s.gravityRate,
                V(s.wind), s.windStrength, s.collisions, s.timeScale, s.is60, s.moveRate, s.addMoveRate, s.springRate);
        }
        for (int i = 0; i < nodes.Length; ++i)
        {
            var actual = nodes[i]; var expected = c.expected[i];
            Vec(actual.TargetPosition, expected.target, c.id + " target");
            Vec(actual.PrevTargetPosition, expected.previous, c.id + " history");
            Vec(actual.Force, expected.force, c.id + " force");
            Vec(actual.Diff, expected.diff, c.id + " diff");
            Vec(actual.SelfPosition, expected.self, c.id + " self");
            Vec(actual.AimVector, expected.aim, c.id + " aim");
            Rot(actual.FinalRotation, expected.finalRotation, c.id + " final");
            Rot(actual.ParentRotation, expected.parentRotation, c.id + " parent");
        }
    }

    [Test] public void ForceUsesAllOutgoingNodeRatesNotChainWideDynamicBoneForce()
    {
        var w = new NativeSpringWorking { AimVector = new Vector3(1,2,3), StiffnessForce = 600, DragForce = 75, Gravity = 400,
            ConnectedForce = new Vector3(.3f,.6f,.9f), VerticalWindRateSlow = 2, VerticalWindRateFast = 4,
            HorizontalWindRateSlow = 3, HorizontalWindRateFast = 7 };
        NativeSpringSolver.UpdateForce(ref w, 2, .5f, 3, new Vector3(.1f,.2f,.3f), .25f, new Vector3(-2,1,.5f), 30);
        Vector3 expected = new Vector3(1,2,3)*.04f + new Vector3(-2,1,.5f)*.0125f - Vector3.up*.004f +
            new Vector3(.4f,.5f,1.2f) + new Vector3(.01f,.02f,.03f);
        Assert.That(Vector3.Distance(w.Force, expected), Is.LessThan(1e-6f));
    }
}
