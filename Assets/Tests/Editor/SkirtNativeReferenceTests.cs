using System;
using System.Collections.Generic;
using System.IO;
using Gallop;
using NUnit.Framework;
using UnityEngine;

public class SkirtNativeReferenceTests
{
    [Serializable]
    public class Working
    {
        public float[] SkirtRootPos, SkirtInitChildPos, SkirtInitNormal, RotationAxis;
        public bool IsCheckRightKnee, IsCheckLeftKnee, IsCheckRightAnkle, IsCheckLeftAnkle;
        public float Evaluation, OffsetAngle;
    }

    [Serializable]
    public class Arguments
    {
        public float[] KneeLPos, KneeRPos, AnkleLPos, AnkleRPos, CenterPos, RootPos;
        public float KneeColliderRadius, AnkleColliderRadius, InfluenceAngle, InfluenceMaxAngle;
    }

    [Serializable]
    public class ReferenceCase
    {
        public string id, referenceStatus;
        public Working working;
        public Arguments arg;
        public float expectedEvaluation;
    }

    [Serializable]
    private class ReferenceFile
    {
        public ReferenceCase[] cases;
    }

    private static ReferenceCase[] ReadCases()
    {
        string path = Path.Combine(Application.dataPath, "Tests/Editor/Fixtures/SkirtNativeReference.json");
        return JsonUtility.FromJson<ReferenceFile>(File.ReadAllText(path)).cases;
    }

    public static IEnumerable<TestCaseData> Cases()
    {
        foreach (var item in ReadCases())
            if (item.referenceStatus == "returned")
                yield return new TestCaseData(item).SetName("NativeSkirt_" + item.id);
    }

    [Test]
    public void FixtureReportsUnexecutedNativeCaseRatherThanInventingExpectedValue()
    {
        int returned = 0, failed = 0;
        foreach (var item in ReadCases())
        {
            if (item.referenceStatus == "returned") returned++;
            else if (item.referenceStatus == "emulation_error") failed++;
            else Assert.Fail("Unknown reference status: " + item.referenceStatus);
        }
        Assert.That(returned, Is.EqualTo(39));
        Assert.That(failed, Is.EqualTo(1));
    }

    private static Vector3 V(float[] v) => new Vector3(v[0], v[1], v[2]);

    [TestCaseSource(nameof(Cases))]
    public void MatchesShippedPluginInstructionReference(ReferenceCase item)
    {
        var w = item.working; var a = item.arg;
        var working = new NativeSkirtWorking
        {
            SkirtRootPos = V(w.SkirtRootPos), SkirtInitChildPos = V(w.SkirtInitChildPos),
            SkirtInitNormal = V(w.SkirtInitNormal), RotationAxis = V(w.RotationAxis),
            IsCheckRightKnee = w.IsCheckRightKnee, IsCheckLeftKnee = w.IsCheckLeftKnee,
            IsCheckRightAnkle = w.IsCheckRightAnkle, IsCheckLeftAnkle = w.IsCheckLeftAnkle,
            Evaluation = w.Evaluation, OffsetAngle = w.OffsetAngle
        };
        var arg = new NativeSkirtArg
        {
            KneeLPos = V(a.KneeLPos), KneeRPos = V(a.KneeRPos), AnkleLPos = V(a.AnkleLPos), AnkleRPos = V(a.AnkleRPos),
            CenterPos = V(a.CenterPos), RootPos = V(a.RootPos), KneeColliderRadius = a.KneeColliderRadius,
            AnkleColliderRadius = a.AnkleColliderRadius, InfluenceAngle = a.InfluenceAngle, InfluenceMaxAngle = a.InfluenceMaxAngle
        };
        SkirtCollisionSolver.Evaluate(ref working, arg);
        Assert.That(working.Evaluation, Is.EqualTo(item.expectedEvaluation).Within(0.0001f));
    }
}
