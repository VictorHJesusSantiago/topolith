namespace Topolith.Sketch.Constraints;

public sealed class PointOnCircleConstraint : IConstraint
{
    private readonly SketchPoint _point;
    private readonly SketchCircle _circle;

    public PointOnCircleConstraint(SketchPoint point, SketchCircle circle)
    {
        _point = point;
        _circle = circle;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) =>
        output[0] = _point.ToPoint2().DistanceTo(_circle.Center.ToPoint2()) - _circle.Radius;
}
