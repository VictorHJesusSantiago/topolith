namespace Topolith.Sketch.Constraints;

public sealed class VerticalConstraint : IConstraint
{
    private readonly SketchLine _line;

    public VerticalConstraint(SketchLine line) => _line = line;

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _line.Start.X - _line.End.X;
}
