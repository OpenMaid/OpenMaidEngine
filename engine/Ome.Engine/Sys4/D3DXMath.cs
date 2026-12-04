using System.Numerics;

namespace Ome.Engine.Sys4;

/// <summary>
/// D3DX's math where the port must match it to the bit's neighbourhood: how its <c>.X</c> reader decomposes a matrix
/// animation key (<c>d3dx_xfile_read_animation_key@0x4b0d03</c> in AGE 4.43B, which D3DX links statically) and
/// <c>D3DXQuaternionRotationMatrix</c> (<c>0x5bc254</c>). docs/superpowers/specs/2026-12-03-koukaku-models-design.md
/// §2.6 has the steps and the measurement: they reproduce every stored key of 魔導巧殻's eleven files to 1e-7.
/// </summary>
internal static class D3DXMath
{
    /// <summary>The scale below which a row is replaced (<c>0x625c30</c>).</summary>
    private const float Epsilon = 1e-4f;

    private static readonly Vector3[] Basis = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

    /// <summary>A matrix key (16 values, row by row) as <c>GetSRT</c> gives it back: the scales, the rotation and the
    /// translation, decomposed as <c>XMMatrixDecompose</c> does it.</summary>
    public static (Vector3 Scale, Quaternion Rotation, Vector3 Translation) DecomposeKeyMatrix(ReadOnlySpan<float> m)
    {
        Span<Vector3> rows = [new(m[0], m[1], m[2]), new(m[4], m[5], m[6]), new(m[8], m[9], m[10])];
        Span<float> scales = [rows[0].Length(), rows[1].Length(), rows[2].Length()];
        (int a, int b, int c) = RankDescending(scales[0], scales[1], scales[2]);

        if (scales[a] < Epsilon) rows[a] = Basis[a];
        rows[a] = Normalize(rows[a]);
        if (scales[b] < Epsilon)
        {
            Vector3 magnitude = Vector3.Abs(rows[a]);
            rows[b] = Vector3.Cross(rows[a], Basis[SmallestAxis(magnitude.X, magnitude.Y, magnitude.Z)]);
        }
        rows[b] = Normalize(rows[b]);
        if (scales[c] < Epsilon) rows[c] = Vector3.Cross(rows[a], rows[b]);
        rows[c] = Normalize(rows[c]);

        float determinant = Vector3.Dot(rows[0], Vector3.Cross(rows[1], rows[2]));
        if (determinant < 0)
        {
            scales[a] = -scales[a];
            rows[a] = -rows[a];
        }
        Quaternion rotation = QuaternionRotationMatrix(rows[0], rows[1], rows[2]);
        return (new Vector3(scales[0], scales[1], scales[2]), rotation, new Vector3(m[12], m[13], m[14]));
    }

    /// <summary><c>D3DXQuaternionRotationMatrix</c> of the 3 × 3 matrix whose rows are given (row vectors).</summary>
    public static Quaternion QuaternionRotationMatrix(Vector3 row0, Vector3 row1, Vector3 row2)
    {
        float[] m = [row0.X, row0.Y, row0.Z, row1.X, row1.Y, row1.Z, row2.X, row2.Y, row2.Z];
        float At(int row, int column) => m[row * 3 + column];
        float trace = At(0, 0) + At(1, 1) + At(2, 2);
        if (trace > 0)
        {
            float w = MathF.Sqrt(trace + 1) * 0.5f;
            float s = 0.25f / w;
            return new Quaternion((At(1, 2) - At(2, 1)) * s, (At(2, 0) - At(0, 2)) * s, (At(0, 1) - At(1, 0)) * s, w);
        }
        int i = At(0, 0) < At(1, 1) ? 1 : 0;
        if (At(i, i) < At(2, 2)) i = 2;
        int j = (i + 1) % 3, k = (j + 1) % 3;
        Span<float> q = stackalloc float[3];
        q[i] = MathF.Sqrt(At(i, i) - At(j, j) - At(k, k) + 1) * 0.5f;
        float scale = 0.25f / q[i];
        q[j] = (At(j, i) + At(i, j)) * scale;
        q[k] = (At(k, i) + At(i, k)) * scale;
        return new Quaternion(q[0], q[1], q[2], (At(j, k) - At(k, j)) * scale);
    }

    // XM3RANKDECOMPOSE: the axes from the largest scale to the smallest.
    internal static (int A, int B, int C) RankDescending(float x, float y, float z)
    {
        if (x < y)
        {
            if (y < z) return (2, 1, 0);
            return x < z ? (1, 2, 0) : (1, 0, 2);
        }
        if (x < z) return (2, 0, 1);
        return y < z ? (0, 2, 1) : (0, 1, 2);
    }

    // The smallest axis of XM3RANKDECOMPOSE's ranking, with its ties.
    internal static int SmallestAxis(float x, float y, float z) => RankDescending(x, y, z).C;

    private static Vector3 Normalize(Vector3 vector)
    {
        float lengthSquared = vector.LengthSquared();
        return lengthSquared > 0 ? vector / MathF.Sqrt(lengthSquared) : Vector3.Zero;
    }
}
