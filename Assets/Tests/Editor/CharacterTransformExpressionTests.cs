using System;
using System.Collections.Generic;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic transform contracts sourced from October native instructions, not pixel acceptance.
    public sealed class CharacterTransformExpressionTests
    {
        private GameObject _rig;
        private readonly List<Object> _assets = new List<Object>();
        private readonly List<IDisposable> _sets = new List<IDisposable>();
        private readonly Dictionary<string, Transform> _bones = new Dictionary<string, Transform>();

        [SetUp] public void SetUp() { _rig = new GameObject("Expression test"); }
        [TearDown] public void TearDown()
        {
            foreach (var item in _sets) item.Dispose();
            _sets.Clear();
            Object.DestroyImmediate(_rig);
            foreach (var asset in _assets) Object.DestroyImmediate(asset);
            _assets.Clear(); _bones.Clear();
        }
        private Transform Bone(string name, Transform parent = null)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent != null ? parent : _rig.transform, false);
            _bones.Add(name, t); return t;
        }
        private CharaTransformProcessData Data(params CharaTransformProcessData.TargetData[] targets)
        {
            var data = ScriptableObject.CreateInstance<CharaTransformProcessData>();
            data.TargetDataArray = targets; _assets.Add(data); return data;
        }
        private CharacterTransformExpressionSet Bind(CharaTransformProcessData data, Action<string> warning = null)
        {
            var set = new CharacterTransformExpressionSet(data,
                name => name != null && _bones.TryGetValue(name, out var t) ? t : null, warning);
            _sets.Add(set); return set;
        }
        private static CharaTransformProcessData.TargetData Angle(string target, string reference,
            int axis, int min, int max, int type, int x, int y, int z)
        {
            return new CharaTransformProcessData.TargetData
            {
                ProcessId = CharaTransformProcessData.ProcessType.AddPosition_FromAngle,
                TargetTransformName = target, StringParameterArray = new[] { reference },
                ValueParameterArray = new[] { axis, min, max, type, x, y, z }
            };
        }
        private static void Vector(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(0.00002f));
        }
        private static void Rotation(Quaternion actual, Quaternion expected)
        {
            Assert.That(Mathf.Abs(Quaternion.Dot(actual, expected)), Is.GreaterThan(0.999999f));
        }

        [Test] public void ExactScriptableSchemaRetainsAuthoredArrays()
        {
            var data = Data();
            JsonUtility.FromJsonOverwrite("{\"TargetDataArray\":[{\"ProcessId\":1,\"TargetTransformName\":\"Tp\","
                + "\"ValueParameterArray\":[0,100000,600000,1,-500000,0,0],\"StringParameterArray\":[\"Ankle_L\"]}]}", data);
            Assert.That(data.GetType().FullName, Is.EqualTo("Gallop.CharaTransformProcessData"));
            Assert.That(data.GetType().Assembly.GetName().Name, Is.EqualTo("umamusume"));
            Assert.That(data.TargetDataArray.Length, Is.EqualTo(1));
            Assert.That(data.TargetDataArray[0].ValueParameterArray,
                Is.EqualTo(new[] { 0, 100000, 600000, 1, -500000, 0, 0 }));
            Assert.That(data.TargetDataArray[0].StringParameterArray, Is.EqualTo(new[] { "Ankle_L" }));
        }

        [TestCase(0, 0, 90, 0)]
        [TestCase(45, 0, 90, 0.5f)]
        [TestCase(100, 0, 90, 1)]
        [TestCase(315, 0, -90, 0.5f)]
        [TestCase(270, 0, -90, 1)]
        [TestCase(45, 0, -90, 0)]
        [TestCase(180, 0, 180, 0)]
        [TestCase(180, 0, -180, 1)]
        [TestCase(45, 12, 12, 0)]
        public void DirectedRateMatchesNativeSignedBoundary(float angle, float min, float max, float expected)
        {
            Assert.That(CharacterTransformExpressionSet.GetRate(angle, min, max), Is.EqualTo(expected).Within(0.000001f));
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void AuthoredAxisDrivesPositionFromCapturedInitialValue(int axis)
        {
            var reference = Bone("Ref"); var target = Bone("Target");
            reference.localRotation = Quaternion.Euler(17, 28, -13);
            var initialReference = reference.localRotation;
            target.localPosition = new Vector3(1, 2, 3);
            using (var set = Bind(Data(Angle("Target", "Ref", axis, 0, 900000, 0, 10000, 20000, -30000))))
            {
                reference.localRotation = initialReference * Quaternion.AngleAxis(45,
                    axis == 0 ? Vector3.right : axis == 1 ? Vector3.up : Vector3.forward);
                target.localPosition = Vector3.one * 99;
                set.ApplyAfterLateUpdate(); Vector(target.localPosition, new Vector3(1.5f, 3, 1.5f));
                set.ApplyAfterLateUpdate(); Vector(target.localPosition, new Vector3(1.5f, 3, 1.5f));
                reference.localRotation = initialReference;
                set.ApplyAfterLateUpdate(); Vector(target.localPosition, new Vector3(1, 2, 3));
            }
        }

        [Test] public void InstalledAnklePayloadDrivesRotationWithoutInventedUnits()
        {
            // record9964, ast_bdy0013_06_transform_process_data, TargetDataArray[0].
            var reference = Bone("Ankle_L"); var target = Bone("Tp_An_Hem0_L_00");
            var initial = target.localRotation = Quaternion.Euler(13, 26, -7);
            var set = Bind(Data(Angle(target.name, reference.name, 0, 100000, 600000, 1, -500000, 0, 0)));
            reference.localRotation = Quaternion.Euler(35, 0, 0);
            set.ApplyAfterLateUpdate(); Rotation(target.localRotation, initial * Quaternion.Euler(-25, 0, 0));
        }

        [Test] public void ScaleIsInitialPlusAuthoredAdditionNotMultiplication()
        {
            Bone("Ref"); var target = Bone("Target"); target.localScale = new Vector3(2, 3, 4);
            var set = Bind(Data(Angle("Target", "Ref", 1, 0, 900000, 2, -5000, 10000, 20000)));
            _bones["Ref"].localRotation = Quaternion.Euler(0, 45, 0);
            set.ApplyAfterLateUpdate(); Vector(target.localScale, new Vector3(1.75f, 3.5f, 5));
        }

        [Test] public void InstalledRepeatedTargetKeepsSeparateTrsAndLastWriteOrder()
        {
            // Installed record12254 has one rotation and one position on the same target.
            var reference = Bone("Sp_Hi_MSkirt0_FL_00"); var target = Bone("Tp_Hi_RibbonRoot0_C_00");
            target.localPosition = new Vector3(1, 2, 3);
            var set = Bind(Data(
                Angle(target.name, reference.name, 0, 0, -900000, 1, -400000, 0, -200000),
                Angle(target.name, reference.name, 0, 0, -900000, 0, 0, -120, 0),
                Angle(target.name, reference.name, 0, 0, -900000, 0, 20000, 0, 0)));
            reference.localRotation = Quaternion.Euler(-45, 0, 0);
            set.ApplyAfterLateUpdate();
            Rotation(target.localRotation, Quaternion.Euler(-20, 0, -10));
            Vector(target.localPosition, new Vector3(2, 2, 3)); // last position wins, no accumulated -0.006y
            Assert.That(set.BoundRecordCount, Is.EqualTo(3));
        }

        [Test] public void TwoHierarchyExpressionRemovesTiltAndOverwritesOnlyTargetRotation()
        {
            var root = Bone("Root"); var parent = Bone("Parent", root); var target = Bone("Target", parent);
            root.localRotation = Quaternion.Euler(11, 21, -9);
            parent.localRotation = Quaternion.Euler(-13, 6, 17);
            var r0 = root.localRotation; var p0 = parent.localRotation;
            target.localRotation = Quaternion.Euler(3, 77, 4);
            var set = Bind(Data(new CharaTransformProcessData.TargetData
            {
                ProcessId = CharaTransformProcessData.ProcessType.InverseYRotation_2Hierarchy,
                TargetTransformName = target.name, ValueParameterArray = Array.Empty<int>(), StringParameterArray = Array.Empty<string>()
            }));
            // Delta is swing*yaw. Native FromToRotation(delta*up,up)*delta removes swing.
            root.localRotation = r0 * Quaternion.AngleAxis(31, Vector3.right) * Quaternion.AngleAxis(25, Vector3.up);
            parent.localRotation = p0 * Quaternion.AngleAxis(-19, Vector3.forward) * Quaternion.AngleAxis(15, Vector3.up);
            var rootPose = root.localRotation; var parentPose = parent.localRotation;
            set.ApplyAfterLateUpdate(); Rotation(target.localRotation, Quaternion.Euler(0, -40, 0));
            Assert.That(root.localRotation, Is.EqualTo(rootPose)); Assert.That(parent.localRotation, Is.EqualTo(parentPose));
        }

        [Test] public void MissingBonesAreReportedAndMalformedPayloadIsNotDefaulted()
        {
            int warnings = 0;
            var missing = Bind(Data(Angle("Missing", "Ref", 0, 0, 900000, 0, 1, 2, 3)), _ => warnings++);
            Assert.That(missing.MissingRecordCount, Is.EqualTo(1)); Assert.That(warnings, Is.EqualTo(1));
            Assert.That(missing.HasWork, Is.False);
            Bone("Ref"); Bone("Target");
            var invalid = Angle("Target", "Ref", 0, 0, 900000, 0, 1, 2, 3);
            invalid.ValueParameterArray = new[] { 0, 1 };
            Assert.Throws<InvalidOperationException>(() => Bind(Data(invalid)));
        }

        [Test] public void SharedAssetCreatesIndependentRuntimeStateAndDisposeNeverRestoresPose()
        {
            var reference = Bone("Ref"); var target = Bone("Target");
            var data = Data(Angle("Target", "Ref", 0, 0, 900000, 0, 10000, 0, 0));
            var set = Bind(data); reference.localRotation = Quaternion.Euler(45, 0, 0);
            set.ApplyAfterLateUpdate(); Vector(target.localPosition, Vector3.right * 0.5f);
            set.Enabled = false; target.localPosition = Vector3.one * 7;
            set.ApplyAfterLateUpdate(); Vector(target.localPosition, Vector3.one * 7);
            set.Dispose(); set.Dispose(); set.ApplyAfterLateUpdate(); Vector(target.localPosition, Vector3.one * 7);
            Assert.That(data.TargetDataArray[0].ValueParameterArray[4], Is.EqualTo(10000));
            var other = new GameObject("Other"); other.transform.SetParent(_rig.transform, false);
            var otherRef = new GameObject("Ref").transform; otherRef.SetParent(other.transform, false);
            var otherTarget = new GameObject("Target").transform; otherTarget.SetParent(other.transform, false);
            otherTarget.localPosition = Vector3.one * 2;
            using (var second = new CharacterTransformExpressionSet(data, name => other.transform.Find(name)))
            {
                otherRef.localRotation = Quaternion.Euler(90, 0, 0);
                second.ApplyAfterLateUpdate(); Vector(otherTarget.localPosition, new Vector3(3, 2, 2));
                Vector(target.localPosition, Vector3.one * 7);
            }
        }
    }
}
