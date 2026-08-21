namespace Topolith.Sketch.Constraints;

/// <summary>Forces two circles to be tangent — externally (the common default: the circles touch
/// from outside each other, center distance == sum of radii) or internally (one circle touches the
/// other from inside, center distance == the absolute difference of radii).</summary>
public sealed class TangentCircleCircleConstraint : IConstraint
{
    private readonly SketchCircle _a;
    private readonly SketchCircle _b;
    private readonly bool _internal;

    public TangentCircleCircleConstraint(SketchCircle a, SketchCircle b, bool @internal = false)
    {
        _a = a;
        _b = b;
        _internal = @internal;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output)
    {
        double centerDistance = _a.Center.ToPoint2().DistanceTo(_b.Center.ToPoint2());
        double target = _internal ? Math.Abs(_a.Radius - _b.Radius) : _a.Radius + _b.Radius;
        output[0] = centerDistance - target;
    }
}
