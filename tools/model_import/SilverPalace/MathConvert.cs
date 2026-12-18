// Adapted from SilverPalace/tools/extractor/MathConvert.cs (SHA-256 4c17aa422e935b6086ef52a1337ef22c6a396ac5d044acc22e068194e3440fa9).
using System.Numerics;
using CUE4Parse.UE4.Objects.Core.Math;

namespace UmaViewer.Import.SilverPalace;

/// <summary>
/// Coordinate conversion between Unreal Engine 5 (LH, +X Forward, +Y Right, +Z Up, cm)
/// and Unity (LH, +X Right, +Y Up, +Z Forward, meters).
///
/// Permutation P:
///   x_unity = y_ue
///   y_unity = z_ue
///   z_unity = x_ue
/// det(P) = +1 (proper cyclic permutation in SO(3)), so:
///   - Position: p_u = P * p_ue * 0.01
///   - Direction / Normal: n_u = P * n_ue
///   - Quaternion: q_u = (q_ue.Y, q_ue.Z, q_ue.X, q_ue.W)
///   - Scale: s_u = (s_ue.Y, s_ue.Z, s_ue.X)
///   - Transform conjugation: M_unity = P * M_ue_col * P^T (with translation scaled by 0.01)
///   - UV V-flip: (u, 1 - v)
/// </summary>
internal static class MathConvert
{
    public const float CmToMeters = 0.01f;

    public static Vector3 PosUeToUnity(FVector v) =>
        new(v.Y * CmToMeters, v.Z * CmToMeters, v.X * CmToMeters);

    public static Vector3 DeltaPosUeToUnity(FVector v) =>
        new(v.Y * CmToMeters, v.Z * CmToMeters, v.X * CmToMeters);

    public static Vector3 DirUeToUnity(FVector v) =>
        new(v.Y, v.Z, v.X);

    public static Vector3 DirUeToUnityNormalized(FVector v)
    {
        var r = new Vector3(v.Y, v.Z, v.X);
        float len = r.Length();
        return len > 1e-8f ? r / len : Vector3.UnitY;
    }

    public static Vector3 ScaleUeToUnity(FVector s) =>
        new(s.Y, s.Z, s.X);

    public static Quaternion QuatUeToUnity(FQuat q)
    {
        double x = q.Y, y = q.Z, z = q.X, w = q.W;
        double len = Math.Sqrt(x * x + y * y + z * z + w * w);
        if (len > 1e-12)
            return new Quaternion((float)(x / len), (float)(y / len), (float)(z / len), (float)(w / len));
        return Quaternion.Identity;
    }

    /// <summary>
    /// Builds a 4x4 column-vector TRS matrix in UE5 space (cm) using exact IEEE-754 double precision
    /// (avoiding CUE4Parse's low-precision fast InvSqrt inside FQuat.Normalize).
    /// </summary>
    public static double[] BuildUeLocalMatrixColMajorAsRowMajor(FTransform t)
    {
        double qx = t.Rotation.X, qy = t.Rotation.Y, qz = t.Rotation.Z, qw = t.Rotation.W;
        double len = Math.Sqrt(qx * qx + qy * qy + qz * qz + qw * qw);
        if (len > 1e-12) { qx /= len; qy /= len; qz /= len; qw /= len; }
        else { qx = 0; qy = 0; qz = 0; qw = 1; }

        double xx = qx * qx, yy = qy * qy, zz = qz * qz;
        double xy = qx * qy, xz = qx * qz, yz = qy * qz;
        double wx = qw * qx, wy = qw * qy, wz = qw * qz;

        double r00 = 1.0 - 2.0 * (yy + zz);
        double r01 = 2.0 * (xy - wz);
        double r02 = 2.0 * (xz + wy);

        double r10 = 2.0 * (xy + wz);
        double r11 = 1.0 - 2.0 * (xx + zz);
        double r12 = 2.0 * (yz - wx);

        double r20 = 2.0 * (xz - wy);
        double r21 = 2.0 * (yz + wx);
        double r22 = 1.0 - 2.0 * (xx + yy);

        double sx = t.Scale3D.X, sy = t.Scale3D.Y, sz = t.Scale3D.Z;
        return
        [
            r00 * sx, r01 * sy, r02 * sz, t.Translation.X,
            r10 * sx, r11 * sy, r12 * sz, t.Translation.Y,
            r20 * sx, r21 * sy, r22 * sz, t.Translation.Z,
            0.0,      0.0,      0.0,      1.0
        ];
    }

    /// <summary>
    /// Conjugates a UE5 column-vector 4x4 matrix (stored row-major, cm) into Unity space (meters):
    /// M_unity = S_0.01 * P * M_ue * P^T * S_100
    /// where P maps (X_ue, Y_ue, Z_ue) -> (Y_ue, Z_ue, X_ue).
    /// </summary>
    public static double[] ConjugateUeMatrixToUnityRowMajor(double[] ueCol)
    {
        int[] perm = [1, 2, 0];
        var res = new double[16];
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
                res[r * 4 + c] = ueCol[perm[r] * 4 + perm[c]];
            res[r * 4 + 3] = ueCol[perm[r] * 4 + 3] * CmToMeters;
        }
        res[12] = 0.0; res[13] = 0.0; res[14] = 0.0; res[15] = 1.0;
        return res;
    }

    /// <summary>
    /// Builds a 4x4 Unity column-vector TRS matrix stored in row-major order:
    /// [ m00, m01, m02, tx,
    ///   m10, m11, m12, ty,
    ///   m20, m21, m22, tz,
    ///     0,   0,   0,  1 ]
    /// Such that v_out = M * v_in (column vector).
    /// </summary>
    public static double[] BuildTrsRowMajor(Vector3 pos, Quaternion rot, Vector3 scale)
    {
        double x = rot.X, y = rot.Y, z = rot.Z, w = rot.W;
        double xx = x * x, yy = y * y, zz = z * z;
        double xy = x * y, xz = x * z, yz = y * z;
        double wx = w * x, wy = w * y, wz = w * z;

        double r00 = 1.0 - 2.0 * (yy + zz);
        double r01 = 2.0 * (xy - wz);
        double r02 = 2.0 * (xz + wy);

        double r10 = 2.0 * (xy + wz);
        double r11 = 1.0 - 2.0 * (xx + zz);
        double r12 = 2.0 * (yz - wx);

        double r20 = 2.0 * (xz - wy);
        double r21 = 2.0 * (yz + wx);
        double r22 = 1.0 - 2.0 * (xx + yy);

        return
        [
            r00 * scale.X, r01 * scale.Y, r02 * scale.Z, pos.X,
            r10 * scale.X, r11 * scale.Y, r12 * scale.Z, pos.Y,
            r20 * scale.X, r21 * scale.Y, r22 * scale.Z, pos.Z,
            0.0,           0.0,           0.0,           1.0
        ];
    }

    public static double[] MatMul4x4(double[] a, double[] b)
    {
        var r = new double[16];
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                double sum = 0.0;
                for (int k = 0; k < 4; k++)
                    sum += a[row * 4 + k] * b[k * 4 + col];
                r[row * 4 + col] = sum;
            }
        }
        return r;
    }

    public static double[] Invert4x4(double[] m)
    {
        // General 4x4 Gauss-Jordan inversion in double precision
        var aug = new double[4, 8];
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
                aug[r, c] = m[r * 4 + c];
            aug[r, 4 + r] = 1.0;
        }

        for (int col = 0; col < 4; col++)
        {
            int pivot = col;
            double maxVal = Math.Abs(aug[col, col]);
            for (int r = col + 1; r < 4; r++)
            {
                double val = Math.Abs(aug[r, col]);
                if (val > maxVal) { maxVal = val; pivot = r; }
            }
            if (maxVal < 1e-12)
                return [1,0,0,0, 0,1,0,0, 0,0,1,0, 0,0,0,1];

            if (pivot != col)
            {
                for (int c = 0; c < 8; c++)
                    (aug[col, c], aug[pivot, c]) = (aug[pivot, c], aug[col, c]);
            }

            double div = aug[col, col];
            for (int c = 0; c < 8; c++) aug[col, c] /= div;

            for (int r = 0; r < 4; r++)
            {
                if (r == col) continue;
                double factor = aug[r, col];
                if (Math.Abs(factor) < 1e-15) continue;
                for (int c = 0; c < 8; c++)
                    aug[r, c] -= factor * aug[col, c];
            }
        }

        var inv = new double[16];
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                inv[r * 4 + c] = aug[r, 4 + c];
        return inv;
    }

    public static Vector3 TransformPoint(double[] m, Vector3 p)
    {
        double x = m[0] * p.X + m[1] * p.Y + m[2] * p.Z + m[3];
        double y = m[4] * p.X + m[5] * p.Y + m[6] * p.Z + m[7];
        double z = m[8] * p.X + m[9] * p.Y + m[10] * p.Z + m[11];
        return new Vector3((float)x, (float)y, (float)z);
    }

    public static float[] ToFloatArray(double[] m)
    {
        var f = new float[m.Length];
        for (int i = 0; i < m.Length; i++) f[i] = (float)m[i];
        return f;
    }
}
