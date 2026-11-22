using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    /// <summary>
    /// Per-character state for one authored CharaTransformProcessData. Not a new solver or
    /// PlayerLoop callback. The character clock calls ApplyAfterLateUpdate after spring input
    /// gathering and before spring pose publication (ModelController0x5194EA0/0x5194E00).
    /// </summary>
    public sealed class CharacterTransformExpressionSet : IDisposable
    {
        // ModelController.InitializeModelComponent0x519E8B8/0x519E92B;
        // October metadata string29458, usage0x773CD70.
        public const string AssetHolderKey = "chara_expression_asset";
        // AddInfo0x50C114A: the same conversion is used for angles and XYZ payloads.
        private const float ValueToFloat = 0.0001f;

        private sealed class RotationTarget
        {
            public Transform Target, Parent, Root;
            public Quaternion InvParentInitialRotation, InvRootInitialRotation;
        }

        private sealed class AngleTarget
        {
            public Transform Reference;
            public Quaternion ReferenceInitInvRotation;
            public int Axis, Type;
            public float MinAngle, MaxAngle;
            public Vector3 AddValue, InitialVector;
            public Quaternion InitialRotation;
        }

        private readonly List<RotationTarget> _rotationTargets = new List<RotationTarget>();
        private readonly List<Transform> _angleTargets = new List<Transform>();
        private readonly Dictionary<Transform, List<AngleTarget>> _angleInfo =
            new Dictionary<Transform, List<AngleTarget>>();
        private bool _disposed;
        public bool Enabled { get; set; } = true; // AddModelComponent0x52EE444 enables registered components.
        public int BoundRecordCount { get; private set; }
        public int MissingRecordCount { get; private set; }
        public int UnsupportedRecordCount { get; private set; }
        public bool HasWork => !_disposed && Enabled && BoundRecordCount != 0;

        public CharacterTransformExpressionSet(CharaTransformProcessData data,
            Func<string, Transform> resolve, Action<string> report = null)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (resolve == null) throw new ArgumentNullException(nameof(resolve));
            if (data.TargetDataArray == null)
                throw new InvalidOperationException(data.name + ": missing TargetDataArray.");
            var rotationNames = new List<Transform>();
            foreach (var item in data.TargetDataArray)
            {
                if (item == null) throw new InvalidOperationException(data.name + ": null expression record.");
                switch (item.ProcessId)
                {
                    case CharaTransformProcessData.ProcessType.InverseYRotation_2Hierarchy:
                        var rotationTarget = resolve(item.TargetTransformName);
                        if (rotationTarget == null)
                        {
                            MissingRecordCount++;
                            report?.Invoke(data.name + ": expression target not found: " + item.TargetTransformName);
                            break;
                        }
                        rotationNames.Add(rotationTarget);
                        BoundRecordCount++;
                        break;
                    case CharaTransformProcessData.ProcessType.AddPosition_FromAngle:
                        if (item.StringParameterArray == null || item.StringParameterArray.Length < 1)
                            throw new InvalidOperationException(data.name + ": expression reference parameter is missing.");
                        var reference = resolve(item.StringParameterArray[0]);
                        var target = reference != null ? resolve(item.TargetTransformName) : null;
                        // AddInfo0x50C1070/0x50C108B returns if either exact bone lookup fails.
                        if (reference == null || target == null)
                        {
                            MissingRecordCount++;
                            report?.Invoke(data.name + ": expression reference/target not found: "
                                + item.StringParameterArray[0] + " / " + item.TargetTransformName);
                            break;
                        }
                        var values = item.ValueParameterArray;
                        if (values == null || values.Length < 7)
                            throw new InvalidOperationException(data.name + ": angle expression requires seven integer parameters.");
                        var info = new AngleTarget
                        {
                            Reference = reference,
                            ReferenceInitInvRotation = Quaternion.Inverse(reference.localRotation),
                            Axis = values[0], MinAngle = values[1] * ValueToFloat,
                            MaxAngle = values[2] * ValueToFloat, Type = values[3],
                            AddValue = new Vector3(values[4] * ValueToFloat,
                                values[5] * ValueToFloat, values[6] * ValueToFloat)
                        };
                        switch (info.Type)
                        {
                            case 0: info.InitialVector = target.localPosition; break;
                            case 1: info.InitialRotation = target.localRotation; break;
                            case 2: info.InitialVector = target.localScale; break;
                            default:
                                UnsupportedRecordCount++;
                                report?.Invoke(data.name + ": unsupported expression AddType " + info.Type);
                                break;
                        }
                        if (!_angleInfo.TryGetValue(target, out var group))
                        {
                            group = new List<AngleTarget>();
                            _angleInfo.Add(target, group);
                        }
                        group.Add(info);
                        // Native AddTransform0x50C2FA0 appends, without deduplication. OnInitialize
                        // groups repeated targets but OnProcess visits each authored list entry.
                        _angleTargets.Add(target);
                        BoundRecordCount++;
                        break;
                    default:
                        UnsupportedRecordCount++;
                        report?.Invoke(data.name + ": unsupported expression ProcessId " + (int)item.ProcessId);
                        break;
                }
            }
            // Apply0x55245B0 constructs/registers type0 before type1 even when input is interleaved.
            // OnInitialize0x50D9AF0 snapshots local rotations of parent and grandparent, not the target.
            var uniqueRotationTargets = new HashSet<Transform>();
            foreach (var target in rotationNames)
            {
                if (!uniqueRotationTargets.Add(target))
                    throw new InvalidOperationException(data.name + ": duplicate inverse-rotation target " + target.name);
                var parent = target.parent;
                var root = parent != null ? parent.parent : null;
                if (parent == null || root == null)
                    throw new InvalidOperationException(data.name + ": inverse-rotation target needs two ancestors: " + target.name);
                _rotationTargets.Add(new RotationTarget
                {
                    Target = target, Parent = parent, Root = root,
                    InvParentInitialRotation = Quaternion.Inverse(parent.localRotation),
                    InvRootInitialRotation = Quaternion.Inverse(root.localRotation)
                });
            }
        }

        // GetRate0x50C1360 + IsFloatEqual0x6D9B10. This is a signed, directed interval,
        // NOT an absolute angle, unsigned wrap interpolation, or a guessed epsilon step.
        public static float GetRate(float angle, float minAngle, float maxAngle)
        {
            if (Mathf.Approximately(maxAngle, minAngle)) return 0f;
            if (angle >= 180f) angle -= 360f;
            if (minAngle > maxAngle)
                return angle > minAngle ? 0f : Mathf.Clamp01((minAngle - angle) / (minAngle - maxAngle));
            return angle < minAngle ? 0f : Mathf.Clamp01((angle - minAngle) / (maxAngle - minAngle));
        }

        private static float UntiltedYaw(Quaternion delta)
        {
            // 0x50DA091/0x50DA0D5/0x50DA1D6: swing-removal quaternion is LEFT-multiplied.
            return (Quaternion.FromToRotation(delta * Vector3.up, Vector3.up) * delta).eulerAngles.y;
        }

        public void ApplyAfterLateUpdate()
        {
            if (!HasWork) return;
            foreach (var item in _rotationTargets)
            {
                if (item.Target == null || item.Parent == null || item.Root == null) continue;
                var rootDelta = item.InvRootInitialRotation * item.Root.localRotation;
                var parentDelta = item.InvParentInitialRotation * item.Parent.localRotation;
                // 0x50DA41E..0x50DA483 overwrites with pure negative-Y rotation. No initial-target multiply.
                item.Target.localRotation = Quaternion.Euler(0f, -(UntiltedYaw(rootDelta) + UntiltedYaw(parentDelta)), 0f);
            }
            foreach (var target in _angleTargets)
            {
                if (target == null) continue;
                foreach (var info in _angleInfo[target])
                {
                    if (info.Reference == null) continue;
                    var angle = (info.ReferenceInitInvRotation * info.Reference.localRotation).eulerAngles;
                    float rate = info.Axis == 0 ? GetRate(angle.x, info.MinAngle, info.MaxAngle)
                        : info.Axis == 1 ? GetRate(angle.y, info.MinAngle, info.MaxAngle)
                        : info.Axis == 2 ? GetRate(angle.z, info.MinAngle, info.MaxAngle) : 0f;
                    var addition = info.AddValue * rate;
                    // 0x50C1700: each record uses its own captured initial value. Multiple records
                    // on the same TRS overwrite in order, they do not accumulate onto the last frame.
                    switch (info.Type)
                    {
                        case 0: target.localPosition = info.InitialVector + addition; break;
                        case 1: target.localRotation = info.InitialRotation * Quaternion.Euler(addition); break;
                        case 2: target.localScale = info.InitialVector + addition; break;
                    }
                }
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _rotationTargets.Clear();
            _angleTargets.Clear();
            _angleInfo.Clear();
            // A controller release must not write a stored pose over the next clock owner's sample.
        }
    }
}
