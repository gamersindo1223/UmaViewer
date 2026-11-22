using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Production port of native IK.TwoBoneIK.Solve0x2001160 (October). Three
    // consecutive authored transforms, cached distances; no CCD iterations/tuned reach.
    public sealed class LiveNativeMotionTwoBoneIk
    {
        readonly Transform root, center, end;
        float firstLength, secondLength;
        public LiveNativeMotionTwoBoneIk(Transform endEffector)
        {
            end = endEffector != null ? endEffector : throw new ArgumentNullException(nameof(endEffector));
            center = end.parent; root = center != null ? center.parent : null;
            if (root == null) throw new InvalidOperationException("Native two-bone effector lacks two parent joints.");
            RecalculateDistances();
        }
        public void RecalculateDistances()
        { firstLength = Vector3.Distance(root.position, center.position); secondLength = Vector3.Distance(center.position, end.position); }
        public void Solve(Vector3 target, Vector3 pole, float alpha, Quaternion endRotation, int rotationType = 1, float rotationAlpha = 1)
        {
            if (alpha <= 0 || root == null || center == null || end == null) return;
            // Native0x200131B..13F5 snapshots positions before either joint rotates.
            var rootPosition = root.position;
            Vector3 centerPosition = center.position, endPosition = end.position;
            Vector3 direction = target - rootPosition; float distance = direction.magnitude;
            const float epsilon = .000001f; //0x6150D34.
            if (distance < epsilon) { distance = epsilon; direction = Vector3.up; }
            else direction /= distance;
            Vector3 poleVector = pole - rootPosition;
            Vector3 bend;
            if (poleVector.sqrMagnitude < 1e-12f) bend = Vector3.up;
            else
            {
                Vector3 cross = Vector3.Cross(direction, poleVector);
                if (cross.sqrMagnitude < 1e-12f)
                {
                    //0x20015A3..15D4 passes the CROSS to FindBestAxisVectors,
                    // and uses its SECOND output (axis1 x cross) as the bend.
                    // Replacing this with an axis perpendicular to direction invents
                    // a bend for exactly collinear input which the native solver lacks.
                    Vector3 axis = Mathf.Abs(cross.y) > Mathf.Abs(cross.x) && Mathf.Abs(cross.y) > Mathf.Abs(cross.z)
                        ? Vector3.right : Vector3.up;
                    Vector3 firstAxis = (axis - cross * Vector3.Dot(axis, cross)).normalized;
                    bend = Vector3.Cross(firstAxis, cross);
                }
                else bend = (poleVector - direction * Vector3.Dot(poleVector, direction)).normalized;
            }
            Vector3 desiredCenter, desiredEnd = target;
            float sum = firstLength + secondLength;
            if (distance > sum - epsilon)
            { desiredCenter = rootPosition + direction * firstLength; desiredEnd = rootPosition + direction * sum; }
            else
            {
                float denominator = (firstLength + firstLength) * distance; //0x2001641..164A.
                float cosine = denominator == 0f ? 0f : (distance * distance + firstLength * firstLength - secondLength * secondLength) / denominator;
                if (cosine < -1f || cosine > 1f)
                {
                    bool firstLonger = firstLength > secondLength;
                    desiredCenter = rootPosition + direction * (firstLonger ? firstLength : -firstLength);
                    desiredEnd = desiredCenter + direction * (firstLonger ? -secondLength : secondLength);
                }
                else
                {
                    float perpendicular = Mathf.Sin(Mathf.Acos(cosine)) * firstLength;
                    float along = Mathf.Sqrt(Mathf.Max(0, firstLength * firstLength - perpendicular * perpendicular));
                    if (cosine < 0) along = -along;
                    desiredCenter = rootPosition + direction * along + bend * perpendicular;
                }
            }
            if (RotateJoint(root, centerPosition - rootPosition, desiredCenter - rootPosition, alpha))
            {
                //0x2001B63..1C0F refreshes these only when the root actually rotated.
                centerPosition = center.position; endPosition = end.position;
            }
            RotateJoint(center, endPosition - centerPosition, desiredEnd - centerPosition, alpha);
            if (rotationType == 1) end.rotation = Quaternion.Lerp(end.rotation, endRotation, alpha * rotationAlpha);
            else if (rotationType == 2) end.localRotation = Quaternion.Lerp(end.localRotation, endRotation, alpha * rotationAlpha);
            else if (rotationType != 0) throw new ArgumentOutOfRangeException(nameof(rotationType));
        }
        static bool RotateJoint(Transform joint, Vector3 from, Vector3 to, float alpha)
        {
            from.Normalize(); to.Normalize();
            // Native only constructs FromToRotation when dot < bits3F7FFFEF.
            if (!(Vector3.Dot(from, to) < .9999989867210388f)) return false;
            Quaternion delta = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(from, to), alpha);
            joint.rotation = delta * joint.rotation;
            return true;
        }
    }
}
