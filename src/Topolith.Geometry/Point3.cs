namespace Topolith.Geometry;

/// <summary>A located position in 3D model space.</summary>
public readonly record struct Point3(double X, double Y, double Z)
{
    public static readonly Point3 Origin = new(0, 0, 0);

    public static Point3 operator +(Point3 p, Vector3 v) => new(p.X + v.X, p.Y + v.Y, p.Z + v.Z);
    public static Point3 operator -(Point3 p, Vector3 v) => new(p.X - v.X, p.Y - v.Y, p.Z - v.Z);
    public static Vector3 operator -(Point3 a, Point3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public double DistanceTo(Point3 other) => (this - other).Length;
    public double DistanceSquaredTo(Point3 other) => (this - other).LengthSquared;

    public static Point3 Lerp(Point3 a, Point3 b, double t) =>
        new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t, a.Z + (b.Z - a.Z) * t);

    public bool EqualsApprox(Point3 other, double epsilon = Tolerance.Linear) =>
        Tolerance.AreEqual(X, other.X, epsilon) && Tolerance.AreEqual(Y, other.Y, epsilon) && Tolerance.AreEqual(Z, other.Z, epsilon);

    public Vector3 ToVector() => new(X, Y, Z);

    public override string ToString() => $"({X:G6}, {Y:G6}, {Z:G6})";
}
