using System;
using UnityEngine;

namespace Gallop.Live
{
    // Native TearController.Initialize0x50BA218..0x50BA6D3 retains the authored local
    // positions once. Attachment updates never treat the current morphed pose as its base.
    public sealed class LiveNativeTearAttachments
    {
        public sealed class Side
        {
            public readonly Transform First, Second, Third, Chin;
            public readonly Vector3 DefaultFirst, DefaultSecond, DefaultThird, DefaultChin;
            public Side(Transform first, Transform second, Transform third, Transform chin)
            {
                First = first; Second = second; Third = third; Chin = chin;
                DefaultFirst = first.localPosition; DefaultSecond = second.localPosition;
                DefaultThird = third.localPosition; DefaultChin = chin.localPosition;
            }
        }
        public Side Left { get; }
        public Side Right { get; }
        public bool IsValid => Left != null && Right != null;
        public LiveNativeTearAttachments(Func<string, Transform> find)
        {
            if (find == null) throw new ArgumentNullException(nameof(find));
            // Exact October stringliterals indexes8805..8810 and6827.
            var firstL = find("Eye_tear_attach_01_L"); var firstR = find("Eye_tear_attach_01_R");
            var secondL = find("Eye_tear_attach_02_L"); var secondR = find("Eye_tear_attach_02_R");
            var thirdL = find("Eye_tear_attach_03_L"); var thirdR = find("Eye_tear_attach_03_R"); var chin = find("Chin");
            // Native Initialize stops on any missing marker; no substituted head/eye anchor.
            if (firstL == null || firstR == null || secondL == null || secondR == null || thirdL == null || thirdR == null || chin == null) return;
            Left = new Side(firstL, secondL, thirdL, chin); Right = new Side(firstR, secondR, thirdR, chin);
        }
        public Side For(bool reverse) => reverse ? Right : Left;

        public static void ApplyDrop(Transform root, Side side, bool reverse, float normalizedTime, float minTime, float maxTime)
        {
            // Attach00.UpdateTransform0x50AD830. Native normalizes only attachment motion,
            // not the texture clock. Keep all divisions/absolute values and the decoded0.1
            // depth regularizer; it is not a viewer epsilon replacing a zero denominator.
            float t = Mathf.Clamp01((normalizedTime - minTime) / (maxTime - minTime));
            Vector3 third = side.Third.localPosition, chin = side.Chin.localPosition;
            Vector3 destination = side.DefaultThird;
            destination.y += chin.y - side.DefaultChin.y;
            destination.z += chin.z - side.DefaultChin.z;
            root.localPosition = Vector3.Lerp(third, destination, t);
            Vector3 startScale = new Vector3(Mathf.Abs(third.x) / Mathf.Abs(side.DefaultThird.x),
                Mathf.Abs(third.y - chin.y) / Mathf.Abs(side.DefaultThird.y - side.DefaultChin.y),
                (Mathf.Abs(third.z - chin.z) + .1f) / (Mathf.Abs(side.DefaultThird.z - side.DefaultChin.z) + .1f));
            Vector3 endScale = Vector3.one;
            if (reverse) { startScale.x *= -1f; endScale.x *= -1f; }
            root.localScale = Vector3.Lerp(startScale, endScale, t);
        }

        public static void ApplyStream(Transform joint0, Transform joint1, Transform joint2, Side side)
        {
            // Attach01.UpdateJoint0x50ADD90: second->joint000, first->joint001,
            // third->joint002. World positions and LOCAL scales are intentionally distinct.
            joint0.position = side.Second.position; joint1.position = side.First.position; joint2.position = side.Third.position;
            joint0.localScale = side.Second.localScale; joint1.localScale = side.First.localScale; joint2.localScale = side.Third.localScale;
        }
    }
}
