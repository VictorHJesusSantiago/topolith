namespace Topolith.Sketch.Constraints;

/// <summary>Pins the distance between two points to a fixed value — the constraint behind every
/// linear dimension in a sketch.</summary>
public sealed class DistanceConstraint : IConstraint
{
    private readonly SketchPoint _a;
    private readonly SketchPoint _b;
    private readonly double _value;

    public DistanceConstraint(SketchPoint a, SketchPoint b, double value)
    {
        _a = a;
        _b = b;
        _value = value;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _a.ToPoint2().DistanceTo(_b.ToPoint2()) - _value;
}
