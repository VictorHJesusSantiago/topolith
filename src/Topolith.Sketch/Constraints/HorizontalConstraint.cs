namespace Topolith.Sketch.Constraints;

public sealed class HorizontalConstraint : IConstraint
{
    private readonly SketchLine _line;

    public HorizontalConstraint(SketchLine line) => _line = line;

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _line.Start.Y - _line.End.Y;
}
