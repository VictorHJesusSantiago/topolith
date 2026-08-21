using System.Numerics;

namespace Topolith.Geometry;

/// <summary>
/// A free direction/displacement in the sketch plane — as opposed to <see cref="Point2"/>, a
/// located position. Keeping the two distinct (rather than using one struct for both, as many
/// smaller libraries do) is what makes <c>Point2 - Point2 = Vector2</c> and
/// <c>Point2 + Vector2 = Point2</c> type-check as the only sensible operations and rules out, at
/// compile time, nonsense like adding two positions together — the same distinction real CAD
/// kernels (OpenCascade's <c>gp_Pnt2d</c>/<c>gp_Vec2d</c>) draw for the same reason.
/// </summary>
public readonly record struct Vector2(double X, double Y) : IAdditionOperators<Vector2, Vector2, Vector2>,
    ISubtractionOperators<Vector2, Vector2, Vector2>
{
    public static readonly Vector2 Zero = new(0, 0);
    public static readonly Vector2 UnitX = new(1, 0);
    public static readonly Vector2 UnitY = new(0, 1);

    public double Length => Math.Sqrt(X * X + Y * Y);
    public double LengthSquared => X * X + Y * Y;

    public Vector2 Normalized()
    {
        double len = Length;
        if (Tolerance.IsZero(len))
        {
            throw new InvalidOperationException("cannot normalize a zero-length vector");
        }
        return new Vector2(X / len, Y / len);
    }

    /// <summary>90-degree counter-clockwise rotation — the conventional 2D "perpendicular" used to
    /// derive an offset direction from a curve's tangent (e.g. for constraint-solver Jacobians).</summary>
    public Vector2 Perpendicular() => new(-Y, X);

    public double Dot(Vector2 other) => X * other.X + Y * other.Y;

    /// <summary>The Z-component of the 3D cross product of two vectors lying in the XY plane —
    /// positive when <paramref name="other"/> is counter-clockwise from this vector. Used
    /// throughout for orientation tests (which side of a line a point is on, polygon winding).</summary>
    public double Cross(Vector2 other) => X * other.Y - Y * other.X;

    public double AngleTo(Vector2 other) => Math.Atan2(Cross(other), Dot(other));

    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2 operator -(Vector2 a) => new(-a.X, -a.Y);
    public static Vector2 operator *(Vector2 a, double s) => new(a.X * s, a.Y * s);
    public static Vector2 operator *(double s, Vector2 a) => new(a.X * s, a.Y * s);
    public static Vector2 operator /(Vector2 a, double s) => new(a.X / s, a.Y / s);

    public bool EqualsApprox(Vector2 other, double epsilon = Tolerance.Linear) =>
        Tolerance.AreEqual(X, other.X, epsilon) && Tolerance.AreEqual(Y, other.Y, epsilon);

    public override string ToString() => $"({X:G6}, {Y:G6})";
}
