namespace Topolith.Sketch.Constraints;

/// <summary>Forces a line to be tangent to a circle: the perpendicular distance from the circle's
/// center to the (infinite extension of the) line equals the radius. Uses the same unnormalized
/// cross-product distance <see cref="PointOnLineConstraint"/> does, divided by the direction's own
/// length to actually get a true distance this time (tangency, unlike simple point-on-line, needs
/// a real distance value to compare against the radius, not merely a zero-crossing) — guarded
/// against a degenerate zero-length direction mid-solve by simply reporting a zero residual
/// contribution in that transient case rather than throwing.</summary>
public sealed class TangentLineCircleConstraint : IConstraint
{
    private readonly SketchLine _line;
    private readonly SketchCircle _circle;

    public TangentLineCircleConstraint(SketchLine line, SketchCircle circle)
    {
        _line = line;
        _circle = circle;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output)
    {
        var dir = _line.Direction;
        double dirLength = dir.Length;
        if (Geometry.Tolerance.IsZero(dirLength))
        {
            output[0] = 0;
            return;
        }
        var toCenter = _circle.Center.ToPoint2() - _line.Start.ToPoint2();
        double signedDistance = dir.Cross(toCenter) / dirLength;
        output[0] = Math.Abs(signedDistance) - _circle.Radius;
    }
}
