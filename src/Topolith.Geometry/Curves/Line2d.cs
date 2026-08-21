namespace Topolith.Geometry.Curves;

/// <summary>A finite line segment. Parametrized by arc length: <c>ParamStart == 0</c>,
/// <c>ParamEnd == distance(Start, End)</c>, so <see cref="ICurve2d.Evaluate"/> at any t in that
/// range moves at unit speed along the segment.</summary>
public sealed class Line2d : ICurve2d
{
    public Point2 P0 { get; }
    public Point2 P1 { get; }

    public Line2d(Point2 p0, Point2 p1)
    {
        if (p0.EqualsApprox(p1))
        {
            throw new ArgumentException("a line segment requires two distinct points");
        }
        P0 = p0;
        P1 = p1;
    }

    public double ParamStart => 0;
    public double ParamEnd => P0.DistanceTo(P1);
    public bool IsClosed => false;
    public double Length => ParamEnd;
    public Box2 BoundingBox => Box2.Empty.Union(P0).Union(P1);

    public Vector2 Direction => (P1 - P0).Normalized();

    public Point2 Evaluate(double t) => P0 + Direction * t;

    public Vector2 Tangent(double t) => Direction;

    public double SignedDistanceTo(Point2 point) => Direction.Perpendicular().Dot(point - P0);

    /// <summary>The parameter of <paramref name="point"/>'s orthogonal projection onto the
    /// (infinite extension of the) line — not clamped to [ParamStart, ParamEnd], so a caller
    /// checking whether a projection actually lands on the segment must compare the result itself.</summary>
    public double ProjectParam(Point2 point) => Direction.Dot(point - P0);
}
