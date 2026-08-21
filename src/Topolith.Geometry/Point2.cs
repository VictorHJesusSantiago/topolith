namespace Topolith.Geometry;

/// <summary>A located position in the sketch plane. See <see cref="Vector2"/>'s docs for why this
/// is a distinct type rather than reusing the vector struct.</summary>
public readonly record struct Point2(double X, double Y)
{
    public static readonly Point2 Origin = new(0, 0);

    public static Point2 operator +(Point2 p, Vector2 v) => new(p.X + v.X, p.Y + v.Y);
    public static Point2 operator -(Point2 p, Vector2 v) => new(p.X - v.X, p.Y - v.Y);
    public static Vector2 operator -(Point2 a, Point2 b) => new(a.X - b.X, a.Y - b.Y);

    public double DistanceTo(Point2 other) => (this - other).Length;
    public double DistanceSquaredTo(Point2 other) => (this - other).LengthSquared;

    public static Point2 Lerp(Point2 a, Point2 b, double t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

    public bool EqualsApprox(Point2 other, double epsilon = Tolerance.Linear) =>
        Tolerance.AreEqual(X, other.X, epsilon) && Tolerance.AreEqual(Y, other.Y, epsilon);

    public Vector2 ToVector() => new(X, Y);

    public override string ToString() => $"({X:G6}, {Y:G6})";
}
