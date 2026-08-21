using Topolith.Geometry;

namespace Topolith.Sketch.Constraints;

/// <summary>Forces a point onto the (infinite extension of the) given line — the cross product of
/// the line's (unnormalized) direction and the vector from the line's start to the point, zero
/// exactly when the three are collinear. Deliberately not normalized (unlike
/// <c>Geometry.Curves.Line2d.SignedDistanceTo</c>'s fixed-line equivalent): a solver in the middle
/// of an iteration can pass through a trial state where the line's two endpoints briefly coincide,
/// and normalizing would throw on that zero-length direction instead of just producing a
/// (harmless, self-correcting) zero residual.</summary>
public sealed class PointOnLineConstraint : IConstraint
{
    private readonly SketchPoint _point;
    private readonly SketchLine _line;

    public PointOnLineConstraint(SketchPoint point, SketchLine line)
    {
        _point = point;
        _line = line;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output)
    {
        Vector2 dir = _line.Direction;
        Vector2 toPoint = _point.ToPoint2() - _line.Start.ToPoint2();
        output[0] = dir.Cross(toPoint);
    }
}
