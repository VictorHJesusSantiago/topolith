namespace Topolith.Sketch.Constraints;

/// <summary>Pins the angle between two lines' directions to a fixed value (radians, signed —
/// positive counter-clockwise from <paramref name="a"/> to <paramref name="b"/>, matching
/// <c>Vector2.AngleTo</c>'s own convention).</summary>
public sealed class AngleConstraint : IConstraint
{
    private readonly SketchLine _a;
    private readonly SketchLine _b;
    private readonly double _angleRadians;

    public AngleConstraint(SketchLine a, SketchLine b, double angleRadians)
    {
        _a = a;
        _b = b;
        _angleRadians = angleRadians;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _a.Direction.AngleTo(_b.Direction) - _angleRadians;
}
