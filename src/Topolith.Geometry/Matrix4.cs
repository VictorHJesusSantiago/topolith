namespace Topolith.Geometry;

/// <summary>
/// A 4x4 homogeneous transform (row-vector convention: a point is transformed as <c>p' = p * M</c>,
/// and composing "first A then B" is written <c>A.Then(B)</c>, i.e. <c>A * B</c> in matrix terms) —
/// the single representation every placement in the kernel funnels through: a sketch's plane-to-3D
/// mapping, a primitive's construction transform, a feature's placement, a solid's position in an
/// assembly. Immutable; every operation returns a new matrix.
/// </summary>
public readonly struct Matrix4
{
    // Row-major 4x4. Row 3 (the translation row) is (Tx, Ty, Tz, 1) for an affine transform.
    private readonly double _m00, _m01, _m02, _m03;
    private readonly double _m10, _m11, _m12, _m13;
    private readonly double _m20, _m21, _m22, _m23;
    private readonly double _m30, _m31, _m32, _m33;

    private Matrix4(
        double m00, double m01, double m02, double m03,
        double m10, double m11, double m12, double m13,
        double m20, double m21, double m22, double m23,
        double m30, double m31, double m32, double m33)
    {
        _m00 = m00; _m01 = m01; _m02 = m02; _m03 = m03;
        _m10 = m10; _m11 = m11; _m12 = m12; _m13 = m13;
        _m20 = m20; _m21 = m21; _m22 = m22; _m23 = m23;
        _m30 = m30; _m31 = m31; _m32 = m32; _m33 = m33;
    }

    public static readonly Matrix4 Identity = new(
        1, 0, 0, 0,
        0, 1, 0, 0,
        0, 0, 1, 0,
        0, 0, 0, 1);

    public static Matrix4 Translation(Vector3 t) => new(
        1, 0, 0, 0,
        0, 1, 0, 0,
        0, 0, 1, 0,
        t.X, t.Y, t.Z, 1);

    public static Matrix4 Scale(double s) => Scale(s, s, s);

    public static Matrix4 Scale(double sx, double sy, double sz) => new(
        sx, 0, 0, 0,
        0, sy, 0, 0,
        0, 0, sz, 0,
        0, 0, 0, 1);

    /// <summary>Rotation by <paramref name="angleRadians"/> about <paramref name="axis"/> passing
    /// through the origin (Rodrigues' rotation formula). Compose with a translation to rotate about
    /// an arbitrary axis in space.</summary>
    public static Matrix4 Rotation(Vector3 axis, double angleRadians)
    {
        Vector3 a = axis.Normalized();
        double c = Math.Cos(angleRadians);
        double s = Math.Sin(angleRadians);
        double t = 1 - c;

        double x = a.X, y = a.Y, z = a.Z;
        return new Matrix4(
            t * x * x + c, t * x * y + s * z, t * x * z - s * y, 0,
            t * x * y - s * z, t * y * y + c, t * y * z + s * x, 0,
            t * x * z + s * y, t * y * z - s * x, t * z * z + c, 0,
            0, 0, 0, 1);
    }

    /// <summary>Builds the transform that maps the local frame defined by
    /// (<paramref name="origin"/>, <paramref name="xAxis"/>, <paramref name="yAxis"/>,
    /// <paramref name="zAxis"/>) onto the world frame — i.e. local-space <c>(0,0,0)</c> maps to
    /// <paramref name="origin"/> and local <c>(1,0,0)</c> maps to <c>origin + xAxis</c>. This is
    /// exactly the transform <see cref="Plane"/> uses to turn a 2D sketch's <c>(u,v)</c> coordinates
    /// into 3D model points.</summary>
    public static Matrix4 FromFrame(Point3 origin, Vector3 xAxis, Vector3 yAxis, Vector3 zAxis) => new(
        xAxis.X, xAxis.Y, xAxis.Z, 0,
        yAxis.X, yAxis.Y, yAxis.Z, 0,
        zAxis.X, zAxis.Y, zAxis.Z, 0,
        origin.X, origin.Y, origin.Z, 1);

    public Point3 Transform(Point3 p) => new(
        p.X * _m00 + p.Y * _m10 + p.Z * _m20 + _m30,
        p.X * _m01 + p.Y * _m11 + p.Z * _m21 + _m31,
        p.X * _m02 + p.Y * _m12 + p.Z * _m22 + _m32);

    /// <summary>Transforms a free vector — ignores the translation row, since a direction has no
    /// position to translate.</summary>
    public Vector3 TransformDirection(Vector3 v) => new(
        v.X * _m00 + v.Y * _m10 + v.Z * _m20,
        v.X * _m01 + v.Y * _m11 + v.Z * _m21,
        v.X * _m02 + v.Y * _m12 + v.Z * _m22);

    /// <summary>Composes "apply this, then apply <paramref name="next"/>" into a single matrix.</summary>
    public Matrix4 Then(Matrix4 next)
    {
        double[,] a = ToArray();
        double[,] b = next.ToArray();
        double[,] r = new double[4, 4];
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                double sum = 0;
                for (int k = 0; k < 4; k++)
                {
                    sum += a[i, k] * b[k, j];
                }
                r[i, j] = sum;
            }
        }
        return FromArray(r);
    }

    public double Determinant3x3() =>
        _m00 * (_m11 * _m22 - _m12 * _m21) -
        _m01 * (_m10 * _m22 - _m12 * _m20) +
        _m02 * (_m10 * _m21 - _m11 * _m20);

    /// <summary>Inverts an affine (translation + invertible 3x3 linear part) transform via the
    /// closed-form adjugate of the 3x3 block plus a solved translation — cheaper and more numerically
    /// direct than general Gauss-Jordan elimination for the affine transforms this kernel only ever
    /// builds (never a general projective one).</summary>
    public Matrix4 Inverse()
    {
        double det = Determinant3x3();
        if (Tolerance.IsZero(det))
        {
            throw new InvalidOperationException("matrix is singular and cannot be inverted");
        }
        double invDet = 1.0 / det;

        double i00 = (_m11 * _m22 - _m12 * _m21) * invDet;
        double i01 = (_m02 * _m21 - _m01 * _m22) * invDet;
        double i02 = (_m01 * _m12 - _m02 * _m11) * invDet;
        double i10 = (_m12 * _m20 - _m10 * _m22) * invDet;
        double i11 = (_m00 * _m22 - _m02 * _m20) * invDet;
        double i12 = (_m02 * _m10 - _m00 * _m12) * invDet;
        double i20 = (_m10 * _m21 - _m11 * _m20) * invDet;
        double i21 = (_m01 * _m20 - _m00 * _m21) * invDet;
        double i22 = (_m00 * _m11 - _m01 * _m10) * invDet;

        // Inverse translation: -T * R^-1 (row-vector convention).
        double tx = -(_m30 * i00 + _m31 * i10 + _m32 * i20);
        double ty = -(_m30 * i01 + _m31 * i11 + _m32 * i21);
        double tz = -(_m30 * i02 + _m31 * i12 + _m32 * i22);

        return new Matrix4(
            i00, i01, i02, 0,
            i10, i11, i12, 0,
            i20, i21, i22, 0,
            tx, ty, tz, 1);
    }

    private double[,] ToArray() => new double[4, 4]
    {
        { _m00, _m01, _m02, _m03 },
        { _m10, _m11, _m12, _m13 },
        { _m20, _m21, _m22, _m23 },
        { _m30, _m31, _m32, _m33 },
    };

    private static Matrix4 FromArray(double[,] a) => new(
        a[0, 0], a[0, 1], a[0, 2], a[0, 3],
        a[1, 0], a[1, 1], a[1, 2], a[1, 3],
        a[2, 0], a[2, 1], a[2, 2], a[2, 3],
        a[3, 0], a[3, 1], a[3, 2], a[3, 3]);
}
