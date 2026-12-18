// Adapted from WutheringWaves/tools/extractor/CoordinateMath.cs @ dc9a850011e90197f06519ee1acefea8fd28df65.
using System.Numerics;
using CUE4Parse.UE4.Objects.Core.Math;

namespace UmaViewer.Import.WuWa;

/// <summary>
/// Coordinate conversion between Unreal Engine 4.26 (Left-Handed, Z-up, centimeters)
/// and Unity (Left-Handed, Y-up, meters).
///
/// Permutation P maps UE (x, y, z) -> Unity (y, z, x):
///   P = [[0, 1, 0],
///        [0, 0, 1],
///        [1, 0, 0]]
/// det(P) = +1 (proper orthogonal rotation, P^-1 = P^T), so handedness and cross products
/// are preserved: P(a x b) = P(a) x P(b).
/// </summary>
internal static class CoordinateMath
{
    public const float CmToMeters = 0.01f;

    public static Vector3 UePosToUnity(FVector v) =>
        new(v.Y * CmToMeters, v.Z * CmToMeters, v.X * CmToMeters);

    public static Vector3 UeDirToUnity(FVector v) =>
        new(v.Y, v.Z, v.X);

    public static Vector3 UeScaleToUnity(FVector s) =>
        new(s.Y, s.Z, s.X);

    /// <summary>
    /// Since P is a proper orthogonal matrix (det(P) = +1) and UE's FQuat.RotateVector uses
    /// active rotation v + 2*w*(q x v) + 2*(q x (q x v)) identical to Unity Quaternion * Vector3,
    /// the conjugated rotation quaternion is simply (q.Y, q.Z, q.X, q.W).
    /// </summary>
    public static Quaternion UeQuatToUnity(FQuat q)
    {
        var uq = new Quaternion(q.Y, q.Z, q.X, q.W);
        var lenSq = uq.LengthSquared();
        if (lenSq > 1e-12f)
            return Quaternion.Normalize(uq);
        return Quaternion.Identity;
    }

    /// <summary>
    /// Builds a row-major 4x4 TRS matrix in Unity's column-vector convention:
    /// p' = M * [p, 1]^T where translation is in column 3 (m03, m13, m23).
    /// </summary>
    public static float[] BuildTrsRowMajor(Vector3 t, Quaternion q, Vector3 s)
    {
        q = q.LengthSquared() > 1e-12f ? Quaternion.Normalize(q) : Quaternion.Identity;
        float x = q.X, y = q.Y, z = q.Z, w = q.W;
        float xx = x * x, yy = y * y, zz = z * z;
        float xy = x * y, xz = x * z, yz = y * z;
        float wx = w * x, wy = w * y, wz = w * z;

        float r00 = 1f - 2f * (yy + zz);
        float r01 = 2f * (xy - wz);
        float r02 = 2f * (xz + wy);

        float r10 = 2f * (xy + wz);
        float r11 = 1f - 2f * (xx + zz);
        float r12 = 2f * (yz - wx);

        float r20 = 2f * (xz - wy);
        float r21 = 2f * (yz + wx);
        float r22 = 1f - 2f * (xx + yy);

        return
        [
            r00 * s.X, r01 * s.Y, r02 * s.Z, t.X,
            r10 * s.X, r11 * s.Y, r12 * s.Z, t.Y,
            r20 * s.X, r21 * s.Y, r22 * s.Z, t.Z,
            0f,        0f,        0f,        1f
        ];
    }

    public static float[] Identity4x4() =>
    [
        1f, 0f, 0f, 0f,
        0f, 1f, 0f, 0f,
        0f, 0f, 1f, 0f,
        0f, 0f, 0f, 1f
    ];

    /// <summary>Multiplies two 4x4 row-major matrices (column-vector convention: C = A * B).</summary>
    public static float[] Mul4x4(float[] a, float[] b)
    {
        var c = new float[16];
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                c[row * 4 + col] =
                    a[row * 4 + 0] * b[0 * 4 + col] +
                    a[row * 4 + 1] * b[1 * 4 + col] +
                    a[row * 4 + 2] * b[2 * 4 + col] +
                    a[row * 4 + 3] * b[3 * 4 + col];
            }
        }
        return c;
    }

    public static Vector3 TransformPoint(float[] m, Vector3 p) => new(
        m[0] * p.X + m[1] * p.Y + m[2] * p.Z + m[3],
        m[4] * p.X + m[5] * p.Y + m[6] * p.Z + m[7],
        m[8] * p.X + m[9] * p.Y + m[10] * p.Z + m[11]);

    public static float[] Invert4x4(float[] m)
    {
        // System.Numerics.Matrix4x4 is transposed relative to column-vector convention,
        // and (M^T)^-1 = (M^-1)^T, so Matrix4x4.Invert preserves row-major array storage directly!
        var sn = new Matrix4x4(
            m[0], m[1], m[2], m[3],
            m[4], m[5], m[6], m[7],
            m[8], m[9], m[10], m[11],
            m[12], m[13], m[14], m[15]);
        if (!Matrix4x4.Invert(sn, out var inv))
            throw new InvalidDataException("Singular bind pose.");
        return
        [
            inv.M11, inv.M12, inv.M13, inv.M14,
            inv.M21, inv.M22, inv.M23, inv.M24,
            inv.M31, inv.M32, inv.M33, inv.M34,
            inv.M41, inv.M42, inv.M43, inv.M44
        ];
    }

    /// <summary>
    /// Converts a UE FTransform directly to a Unity row-major 4x4 matrix by conjugating
    /// P_s * M_ue * P_s^-1 (independent verification path against TRS chain).
    /// </summary>
    public static float[] UeTransformToUnityMatrix(FTransform ueTransform)
    {
        var t = UePosToUnity(ueTransform.Translation);
        var r = UeQuatToUnity(ueTransform.Rotation);
        var s = UeScaleToUnity(ueTransform.Scale3D);
        return BuildTrsRowMajor(t, r, s);
    }
}
