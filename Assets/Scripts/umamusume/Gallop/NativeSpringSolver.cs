using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Gallop
{
    // October dump.cs TypeDefIndex25367. Deliberately NOT the global DereScript
    // NativeClothWorking, whose layout, topology and force semantics are different.
    // Explicit offsets allow CPU fixtures to use the shipped 0x168-byte ABI, but runtime
    // execution below is entirely managed; no native library is loaded or redistributed.
    [StructLayout(LayoutKind.Explicit, Size = 0x168)]
    public struct NativeSpringWorking
    {
        [FieldOffset(0x00)] public Quaternion InitLocalRotation;
        [FieldOffset(0x10)] public Quaternion ParentRotation;
        [FieldOffset(0x20)] public Quaternion FinalRotation;
        [FieldOffset(0x30)] public Vector3 BoneAxis;
        [FieldOffset(0x40)] public Vector3 TargetPosition;
        [FieldOffset(0x50)] public Vector3 PrevTargetPosition;
        [FieldOffset(0x60)] public Vector3 Force;
        [FieldOffset(0x70)] public Vector3 AimVector;
        [FieldOffset(0x80)] public Vector3 Diff;
        [FieldOffset(0x90)] public Vector3 SelfPosition;
        [FieldOffset(0xA0)] public Vector3 LimitRotationMin;
        [FieldOffset(0xB0)] public Vector3 LimitRotationMax;
        [FieldOffset(0xC0)] public float InitBoneDistance;
        [FieldOffset(0xC4)] public float StiffnessForce;
        [FieldOffset(0xC8)] public float DragForce;
        [FieldOffset(0xCC)] public float CollisionRadius;
        [FieldOffset(0xD0)] public float Gravity;
        [FieldOffset(0xD4)] public float VerticalWindRateSlow;
        [FieldOffset(0xD8)] public float VerticalWindRateFast;
        [FieldOffset(0xDC)] public float HorizontalWindRateSlow;
        [FieldOffset(0xE0)] public float HorizontalWindRateFast;
        [FieldOffset(0xE4), MarshalAs(UnmanagedType.Bool)] public bool CheckCharaCollision;
        [FieldOffset(0xE8), MarshalAs(UnmanagedType.Bool)] public bool IsSkip;
        [FieldOffset(0xEC), MarshalAs(UnmanagedType.Bool)] public bool IsLimit;
        [FieldOffset(0xF0)] public int ActiveCollision;
        [FieldOffset(0xF4)] public short CIndex0;
        [FieldOffset(0xF6)] public short CIndex1;
        [FieldOffset(0xF8)] public short CIndex2;
        [FieldOffset(0xFA)] public short CIndex3;
        [FieldOffset(0xFC)] public short CIndex4;
        [FieldOffset(0xFE)] public short CIndex5;
        [FieldOffset(0x100)] public short CIndex6;
        [FieldOffset(0x102)] public short CIndex7;
        [FieldOffset(0x104)] public float DynamicRatio;
        [FieldOffset(0x108)] public Quaternion AnimationRotation;
        [FieldOffset(0x118)] public Vector3 SkirtKneeNormal;
        [FieldOffset(0x128)] public Vector3 SkirtNormalPos;
        [FieldOffset(0x138), MarshalAs(UnmanagedType.Bool)] public bool IsCheckSkirtKnee;
        [FieldOffset(0x13C)] public float MoveSpringApplyRate;
        [FieldOffset(0x140)] public int ParentWorkIndex;
        [FieldOffset(0x144)] public Vector3 ConnectedForce;
        [FieldOffset(0x154)] public short CIndex8;
        [FieldOffset(0x156)] public short CIndex9;
        [FieldOffset(0x158)] public short CIndex10;
        [FieldOffset(0x15A)] public short CIndex11;
        [FieldOffset(0x15C)] public short CIndex12;
        [FieldOffset(0x15E)] public short CIndex13;
        [FieldOffset(0x160)] public short CIndex14;
        [FieldOffset(0x162)] public short CIndex15;
        [FieldOffset(0x164)] public int IsAddSpring;

        public int GetCollisionIndex(int slot)
        {
            switch (slot)
            {
                case 0: return CIndex0; case 1: return CIndex1; case 2: return CIndex2; case 3: return CIndex3;
                case 4: return CIndex4; case 5: return CIndex5; case 6: return CIndex6; case 7: return CIndex7;
                case 8: return CIndex8; case 9: return CIndex9; case 10: return CIndex10; case 11: return CIndex11;
                case 12: return CIndex12; case 13: return CIndex13; case 14: return CIndex14; case 15: return CIndex15;
                default: throw new ArgumentOutOfRangeException(nameof(slot));
            }
        }

        public void SetCollisionIndex(int slot, int index)
        {
            short value = checked((short)index);
            switch (slot)
            {
                case 0: CIndex0 = value; break; case 1: CIndex1 = value; break; case 2: CIndex2 = value; break; case 3: CIndex3 = value; break;
                case 4: CIndex4 = value; break; case 5: CIndex5 = value; break; case 6: CIndex6 = value; break; case 7: CIndex7 = value; break;
                case 8: CIndex8 = value; break; case 9: CIndex9 = value; break; case 10: CIndex10 = value; break; case 11: CIndex11 = value; break;
                case 12: CIndex12 = value; break; case 13: CIndex13 = value; break; case 14: CIndex14 = value; break; case 15: CIndex15 = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(slot));
            }
        }
    }

    [StructLayout(LayoutKind.Explicit, Size = 0x4C)]
    public struct NativeSpringCollision
    {
        [FieldOffset(0x00)] public Vector3 Position;
        [FieldOffset(0x10)] public Vector3 Position2;
        [FieldOffset(0x20)] public Vector3 Normal;
        [FieldOffset(0x30)] public int Type;
        [FieldOffset(0x34), MarshalAs(UnmanagedType.Bool)] public bool IsInner;
        [FieldOffset(0x38)] public float Radius;
        [FieldOffset(0x3C)] public float Distance;
        [FieldOffset(0x40)] public int ParentWorkIndex;
        [FieldOffset(0x44)] public int IsEnable;
        [FieldOffset(0x48)] public int IsCharaCollision;
    }

    [StructLayout(LayoutKind.Explicit, Size = 0x20)]
    public struct NativeSpringParent
    {
        [FieldOffset(0x00)] public Vector3 WorldPosition;
        [FieldOffset(0x10)] public Quaternion WorldRotation;
    }

    /// <summary>Managed October CySpringNative, not a tuned DynamicBone adapter.</summary>
    public static class NativeSpringSolver
    {
        public const int CollisionSlotCount = 16; // RegistCollisionToCloth0x4957C90 / working ABI
        public const float ReferenceFrameRate = 30f; // UpdateNativeClothInternalMono0x49A7376

        public static void UpdateForce(ref NativeSpringWorking w, float stiffnessRate, float dragRate,
            float gravityRate, Vector3 wind, float windStrength, Vector3 positionDiff, float frameScale)
        {
            // 0x49A6EC0: these divisors are native unit conversions, not authored tuning.
            w.Force = w.AimVector * ((w.StiffnessForce * stiffnessRate / 1000f) / frameScale);
            w.Force += positionDiff * ((w.DragForce * dragRate / 100f) / frameScale);
            w.Force.y -= (w.Gravity * gravityRate / 10000f) / frameScale;
            float vertical = Mathf.Lerp(w.VerticalWindRateSlow, w.VerticalWindRateFast, windStrength);
            float horizontal = Mathf.Lerp(w.HorizontalWindRateSlow, w.HorizontalWindRateFast, windStrength);
            w.Force.y += wind.y * vertical;
            w.Force.x += wind.x * horizontal;
            w.Force.z += wind.z * horizontal;
            w.Force += w.ConnectedForce / frameScale;
        }

        public static void UpdateChain(NativeSpringWorking[] nodes, int count, NativeSpringCollision[] collisions,
            NativeSpringParent[] parents, float stiffnessRate, float dragRate, float gravityRate,
            Vector3 wind, float windStrength, bool collisionSwitch, float timeScale = 1f,
            bool is60FPS = false, float moveRate = 1f, float addMoveRate = 1f, float springRate = 1f)
        {
            if (nodes == null) throw new ArgumentNullException(nameof(nodes));
            if (count < 0 || count > nodes.Length) throw new ArgumentOutOfRangeException(nameof(count));
            //0x49A86B0: parent propagation is sequential, never a parallel Verlet chain.
            for (int i = 0; i < count; ++i)
            {
                if (i == 0)
                {
                    if (parents == null || nodes[i].ParentWorkIndex < 0 || nodes[i].ParentWorkIndex >= parents.Length)
                        throw new ArgumentException("Native spring root has no parent frame.");
                    nodes[i].AnimationRotation = parents[nodes[i].ParentWorkIndex].WorldRotation * nodes[i].AnimationRotation;
                }
                else
                {
                    nodes[i].SelfPosition = nodes[i - 1].TargetPosition;
                    nodes[i].ParentRotation = nodes[i - 1].FinalRotation;
                    nodes[i].AnimationRotation = nodes[i - 1].AnimationRotation * nodes[i].AnimationRotation;
                }
                UpdateNode(ref nodes[i], collisions, parents, stiffnessRate, dragRate, gravityRate,
                    wind, windStrength, collisionSwitch, timeScale, is60FPS, moveRate, addMoveRate, springRate);
            }
        }

        public static void UpdateNode(ref NativeSpringWorking w, NativeSpringCollision[] collisions,
            NativeSpringParent[] parents, float stiffnessRate, float dragRate, float gravityRate,
            Vector3 wind, float windStrength, bool collisionSwitch, float timeScale = 1f,
            bool is60FPS = false, float moveRate = 1f, float addMoveRate = 1f, float springRate = 1f)
        {
            // Full function range0x49A70B0..0x49A81F0 (pdata splits it after IsSkip).
            if (w.IsSkip) return;
            Vector3 difference = w.PrevTargetPosition - w.TargetPosition;
            Vector3 forceDifference = is60FPS ? difference : difference * .5f;
            w.PrevTargetPosition = w.TargetPosition;
            Quaternion reference = w.ParentRotation * w.InitLocalRotation;
            w.AimVector = reference * w.BoneAxis;
            UpdateForce(ref w, stiffnessRate, dragRate, gravityRate, wind, windStrength, forceDifference, ReferenceFrameRate);
            Vector3 final = w.TargetPosition - difference * timeScale + w.Force * (is60FPS ? 1.5f : 3f) * timeScale;
            float move = w.IsAddSpring != 0 ? addMoveRate : moveRate;
            float strength = springRate;
            if (move >= 0f) strength *= Mathf.Lerp(w.MoveSpringApplyRate, 1f, move);
            if (is60FPS) strength = Mathf.Sqrt(strength);
            if (strength < 1f)
                final = Vector3.Lerp(w.SelfPosition + w.AimVector.normalized * w.InitBoneDistance, final, strength);
            UndoLength(ref w, ref final);
            if (collisionSwitch && w.ActiveCollision > 0) CollisionDetect(ref w, collisions, parents, ref final);
            if (w.IsCheckSkirtKnee)
                SkirtCollisionSolver.Constrain(ref final, w.SelfPosition, w.InitBoneDistance,
                    w.CollisionRadius, w.SkirtKneeNormal, w.SkirtNormalPos);
            w.Diff = (final - w.SelfPosition).normalized;
            Quaternion rotation = Quaternion.FromToRotation(w.AimVector, w.Diff) * reference;
            if (w.IsLimit)
            {
                rotation = LimitRotation(w, rotation);
                final = w.SelfPosition + (rotation * w.BoneAxis).normalized * w.InitBoneDistance;
            }
            w.TargetPosition = final;
            w.FinalRotation = w.DynamicRatio < 1f
                ? Quaternion.Lerp(w.AnimationRotation, rotation, w.DynamicRatio) : rotation;
        }

        public static Quaternion LimitRotation(NativeSpringWorking w, Quaternion rotation)
        {
            // Negative limit stores a positive magnitude. 0x49A7D90 negates it before Clamp.
            Quaternion delta = Quaternion.Inverse(w.InitLocalRotation) * Quaternion.Inverse(w.ParentRotation) * rotation;
            Vector3 angle = RoundAngle(delta.eulerAngles);
            angle.x = Mathf.Clamp(angle.x, -w.LimitRotationMin.x, w.LimitRotationMax.x);
            angle.y = Mathf.Clamp(angle.y, -w.LimitRotationMin.y, w.LimitRotationMax.y);
            angle.z = Mathf.Clamp(angle.z, -w.LimitRotationMin.z, w.LimitRotationMax.z);
            return w.ParentRotation * w.InitLocalRotation * Quaternion.Euler(RoundAngle(angle));
        }

        public static Vector3 RoundAngle(Vector3 value)
        {
            return new Vector3(RoundAngle(value.x), RoundAngle(value.y), RoundAngle(value.z));
        }

        private static float RoundAngle(float value)
        {
            value = (value + 360f) % 360f; //0x49A6D20, fmod rather than Mathf.DeltaAngle
            return value > 180f ? value - 360f : value;
        }

        public static void UndoLength(ref NativeSpringWorking w, ref Vector3 position)
        {
            position = w.SelfPosition + (position - w.SelfPosition).normalized * w.InitBoneDistance;
        }

        private static Vector3 CollisionPosition(NativeSpringCollision c, NativeSpringParent[] parents, bool second)
        {
            if (parents == null || c.ParentWorkIndex < 0 || c.ParentWorkIndex >= parents.Length)
                throw new ArgumentException("Native spring collision has no root-parent frame.");
            var parent = parents[c.ParentWorkIndex];
            return parent.WorldPosition + parent.WorldRotation * (second ? c.Position2 : c.Position);
        }

        public static void CollisionDetect(ref NativeSpringWorking w, NativeSpringCollision[] collisions,
            NativeSpringParent[] parents, ref Vector3 position, List<int> collidedIndices = null)
        {
            if (w.ActiveCollision < 0 || w.ActiveCollision > CollisionSlotCount)
                throw new ArgumentOutOfRangeException(nameof(w.ActiveCollision));
            for (int slot = 0; slot < w.ActiveCollision; ++slot)
            {
                int index = w.GetCollisionIndex(slot);
                if (collisions == null || index < 0 || index >= collisions.Length)
                    throw new ArgumentException("Native spring collision index is outside the bound collision table.");
                NativeSpringCollision c = collisions[index];
                if (c.IsEnable == 0 || (!w.CheckCharaCollision && c.IsCharaCollision != 0)) continue;
                bool touched = false;
                switch (c.Type)
                {
                    case 0:
                        touched = Sphere(ref position, CollisionPosition(c, parents, false),
                            c.IsInner ? c.Radius - w.CollisionRadius : c.Radius + w.CollisionRadius, c.IsInner);
                        break;
                    case 2:
                        // Both current Mono0x49A5A70 and shipped plugin0x72F0 ONLY branch on
                        // IsInner for Sphere. Capsule (including IsInner=true) uses outer math.
                        // Do not substitute DynamicBone.InsideCapsule: that changes native data.
                        touched = Capsule(ref position, CollisionPosition(c, parents, false),
                            CollisionPosition(c, parents, true), c.Radius + w.CollisionRadius);
                        break;
                    case 3:
                        // Plane's handedness is authored by its normal, not IsInner.
                        float distance = Vector3.Dot(position, c.Normal) - c.Distance;
                        if (distance <= w.CollisionRadius)
                        {
                            position += c.Normal * (w.CollisionRadius - distance);
                            touched = true;
                        }
                        break;
                }
                if (touched)
                {
                    // One length restoration PER collision in authored order0x49A66C7.
                    UndoLength(ref w, ref position);
                    collidedIndices?.Add(index);
                }
            }
        }

        private static bool Sphere(ref Vector3 position, Vector3 center, float radius, bool inner)
        {
            Vector3 delta = position - center;
            float distance = delta.magnitude;
            if (inner ? distance < radius : distance > radius) return false;
            position = center + delta.normalized * radius;
            return true;
        }

        private static bool Capsule(ref Vector3 position, Vector3 first, Vector3 second, float radius)
        {
            Vector3 axis = second - first;
            float length = axis.magnitude;
            Vector3 direction = axis / length;
            Vector3 relative = position - first;
            float along = Vector3.Dot(relative, direction);
            if (along >= 0f && along < length)
            {
                Vector3 axial = direction * along;
                Vector3 radial = relative - axial;
                float distance = radial.magnitude;
                if (distance < radius)
                {
                    position = first + axial + radial * (radius / distance);
                    return true;
                }
            }
            // Endcaps also cover coincident capsule endpoints (native length/axis division
            // yields NaN for the cylinder test, then falls through to these sphere tests).
            return Sphere(ref position, first, radius, false) || Sphere(ref position, second, radius, false);
        }
    }
}
