using System;
using UnityEngine;

namespace Gallop
{
    public struct NativeSkirtWorking
    {
        public Vector3 SkirtRootPos;
        public Vector3 SkirtInitChildPos;
        public Vector3 SkirtInitNormal;
        public Vector3 RotationAxis;
        public bool IsCheckRightKnee;
        public bool IsCheckLeftKnee;
        public bool IsCheckRightAnkle;
        public bool IsCheckLeftAnkle;
        public float Evaluation;
        public float OffsetAngle;
    }

    public struct NativeSkirtArg
    {
        public Vector3 KneeLPos, KneeRPos, AnkleLPos, AnkleRPos;
        public Vector3 CenterPos, RootPos;
        public float KneeColliderRadius, AnkleColliderRadius;
        public float InfluenceAngle, InfluenceMaxAngle;
    }

    // Managed port of CySpringPlugin NativeSkirtUpdate (export RVA 0x40E3 -> 0xB190,
    // calculation 0xB670), cross-checked against Gallop fallback 0x4516520/0x4516AF0.
    // Plugin SHA256 6d7cdc40f8dd99af08ac0bfeac2bb38a41706181e49cdda62b9a6f65f752ff27.
    // These are managed values, not a packed plugin ABI: no redistributed/native DLL is required.
    public static class SkirtCollisionSolver
    {
        public static void Evaluate(ref NativeSkirtWorking working, NativeSkirtArg arg)
        {
            if (working.IsCheckLeftKnee) EvaluateSphere(ref working, arg.KneeLPos, arg.KneeColliderRadius, arg);
            if (working.IsCheckLeftAnkle) EvaluateSphere(ref working, arg.AnkleLPos, arg.AnkleColliderRadius, arg);
            if (working.IsCheckRightKnee) EvaluateSphere(ref working, arg.KneeRPos, arg.KneeColliderRadius, arg);
            if (working.IsCheckRightAnkle) EvaluateSphere(ref working, arg.AnkleRPos, arg.AnkleColliderRadius, arg);
        }

        private static Vector3 DivideNormalize(Vector3 v)
        {
            // The native plugin divides without Unity Vector3.normalized's 1e-5 cutoff.
            return v / Mathf.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
        }

        private static float NativeAngle(Vector3 a, Vector3 b)
        {
            float la = a.magnitude, lb = b.magnitude;
            // FLT_EPSILON in the native vector-angle helper, not an invented geometry tolerance.
            if (la < 1.1920929e-7f || lb < 1.1920929e-7f) return 0f;
            float cosine = Vector3.Dot(a, b) / la / lb;
            return (float)(Math.Acos(cosine) * 360.0 / (2.0 * Math.PI));
        }

        private static Vector3 Rotate(Vector3 vector, Vector3 axis, float angle)
        {
            float halfRadians = (float)((double)angle * (Math.PI / 180.0) * 0.5);
            double sine = Math.Sin(halfRadians);
            var rotation = new Quaternion((float)(axis.x * sine), (float)(axis.y * sine),
                (float)(axis.z * sine), (float)Math.Cos(halfRadians));
            // The plugin multiplies q * (vector,0) * conjugate(q), without normalizing the axis.
            Quaternion point = rotation * new Quaternion(vector.x, vector.y, vector.z, 0f)
                * new Quaternion(-rotation.x, -rotation.y, -rotation.z, rotation.w);
            return new Vector3(point.x, point.y, point.z);
        }

        private static void EvaluateSphere(ref NativeSkirtWorking w, Vector3 worldLeg, float radius, NativeSkirtArg arg)
        {
            Vector3 root = w.SkirtRootPos - arg.RootPos;
            Vector3 child = w.SkirtInitChildPos - arg.RootPos;
            Vector3 leg = worldLeg - arg.RootPos;
            Vector3 center = arg.CenterPos - arg.RootPos;
            Vector3 rootToLeg = leg - root;
            Vector3 rootToChild = child - root;
            float height = Vector3.Dot(leg - child, w.SkirtInitNormal) + radius;
            float distance = rootToLeg.magnitude;
            float tangent = Mathf.Sqrt(rootToLeg.sqrMagnitude - radius * radius);
            float along = tangent * (tangent / distance);
            float across = (radius / distance) * tangent;
            Vector3 side = DivideNormalize(Vector3.Cross(w.RotationAxis, rootToLeg));
            Vector3 direction = DivideNormalize(rootToChild);
            float projected = Vector3.Dot(across * side + along * DivideNormalize(rootToLeg), direction);
            Vector3 desired = (projected * direction + root + height * w.SkirtInitNormal) - root;
            float angle = NativeAngle(direction, desired);
            if (height < 0f)
            {
                if (-angle > w.Evaluation) w.Evaluation = -angle;
                return;
            }

            Vector3 rotatedChild = root + Rotate(rootToChild, w.RotationAxis, angle);
            float dot = Vector3.Dot(DivideNormalize(leg - center), DivideNormalize(rotatedChild - center));
            float influence = (float)(Math.Acos(dot) * 57.29578f);
            // Explicit comparisons preserve the native plugin's NaN/degenerate behavior.
            if (!(influence > arg.InfluenceMaxAngle))
            {
                float weight = 1f;
                if (influence > arg.InfluenceAngle)
                    weight = 1f - (influence - arg.InfluenceAngle) / (arg.InfluenceMaxAngle - arg.InfluenceAngle);
                float candidate = weight * angle;
                if (candidate > w.Evaluation) w.Evaluation = candidate;
            }
            else if (w.Evaluation < 0f) w.Evaluation = 0f;
        }

        public static bool TryGetConstraint(ref NativeSkirtWorking working, NativeSkirtArg arg, out Vector3 normal, out Vector3 position)
        {
            // NativeClothSkirtUpdate 0x45157A0: the linked path includes negative evaluations,
            // subtracts the spring-derived angular margin, and constrains every child in the chain.
            working.Evaluation = -360f;
            Evaluate(ref working, arg);
            position = working.SkirtRootPos;
            normal = Vector3.zero;
            if (!(working.Evaluation > -360f)) return false;
            normal = Rotate(working.SkirtInitNormal, working.RotationAxis, working.Evaluation - working.OffsetAngle);
            return true;
        }

        public static bool Constrain(ref Vector3 particle, Vector3 parent, float length, float radius, Vector3 normal, Vector3 planePosition)
        {
            // Native UpdateNativeClothInternalMono 0x45141A0: one plane push, then restore length.
            float distance = Vector3.Dot(particle - planePosition, normal);
            if (!(radius > distance)) return false;
            particle += normal * (radius - distance);
            particle = parent + (particle - parent).normalized * length;
            return true;
        }
    }
}
