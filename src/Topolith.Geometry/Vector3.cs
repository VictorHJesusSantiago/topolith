using System.Numerics;

namespace Topolith.Geometry;

/// <summary>A free direction/displacement in 3D model space. See <see cref="Vector2"/>'s docs for
/// the point-vs-vector distinction this mirrors in one more dimension.</summary>
public readonly record struct Vector3(double X, double Y, double Z) : IAdditionOperators<Vector3, Vector3, Vector3>,
    ISubtractionOperators<Vector3, Vector3, Vector3>
{
    public static readonly Vector3 Zero = new(0, 0, 0);
    public static readonly Vector3 UnitX = new(1, 0, 0);
    public static readonly Vector3 UnitY = new(0, 1, 0);
    public static readonly Vector3 UnitZ = new(0, 0, 1);

    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
    public double LengthSquared => X * X + Y * Y + Z * Z;

    public Vector3 Normalized()
    {
        double len = Length;
        if (Tolerance.IsZero(len))
        {
            throw new InvalidOperationException("cannot normalize a zero-length vector");
        }
        return new Vector3(X / len, Y / len, Z / len);
    }

    public double Dot(Vector3 other) => X * other.X + Y * other.Y + Z * other.Z;

    public Vector3 Cross(Vector3 other) => new(
        Y * other.Z - Z * other.Y,
        Z * other.X - X * other.Z,
        X * other.Y - Y * other.X);

    public double AngleTo(Vector3 other)
    {
        double dot = Math.Clamp(Normalized().Dot(other.Normalized()), -1.0, 1.0);
        return Math.Acos(dot);
    }

    /// <summary>Returns an arbitrary unit vector perpendicular to this one — used to seed a local
    /// U/V basis for a plane or cylinder when no natural in-plane direction is given. Picks the
    /// world axis least aligned with this vector before crossing, which avoids the near-zero-cross
    /// instability of always crossing with a fixed axis.</summary>
    public Vector3 ArbitraryPerpendicular()
    {
        Vector3 n = Normalized();
        Vector3 seed = Math.Abs(n.X) < 0.9 ? UnitX : UnitY;
        return n.Cross(seed).Normalized();
    }

    public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vector3 operator -(Vector3 a) => new(-a.X, -a.Y, -a.Z);
    public static Vector3 operator *(Vector3 a, double s) => new(a.X * s, a.Y * s, a.Z * s);
    public static Vector3 operator *(double s, Vector3 a) => new(a.X * s, a.Y * s, a.Z * s);
    public static Vector3 operator /(Vector3 a, double s) => new(a.X / s, a.Y / s, a.Z / s);

    public bool EqualsApprox(Vector3 other, double epsilon = Tolerance.Linear) =>
        Tolerance.AreEqual(X, other.X, epsilon) && Tolerance.AreEqual(Y, other.Y, epsilon) && Tolerance.AreEqual(Z, other.Z, epsilon);

    public override string ToString() => $"({X:G6}, {Y:G6}, {Z:G6})";
}
