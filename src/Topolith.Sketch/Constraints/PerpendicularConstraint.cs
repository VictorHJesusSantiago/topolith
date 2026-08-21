namespace Topolith.Sketch.Constraints;

public sealed class PerpendicularConstraint : IConstraint
{
    private readonly SketchLine _a;
    private readonly SketchLine _b;

    public PerpendicularConstraint(SketchLine a, SketchLine b)
    {
        _a = a;
        _b = b;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _a.Direction.Dot(_b.Direction);
}
