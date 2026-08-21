namespace Topolith.Sketch.Constraints;

/// <summary>Forces a point to sit exactly at the midpoint of a line.</summary>
public sealed class MidpointConstraint : IConstraint
{
    private readonly SketchPoint _point;
    private readonly SketchLine _line;

    public MidpointConstraint(SketchPoint point, SketchLine line)
    {
        _point = point;
        _line = line;
    }

    public int ResidualCount => 2;

    public void ComputeResiduals(Span<double> output)
    {
        output[0] = _point.X - (_line.Start.X + _line.End.X) / 2;
        output[1] = _point.Y - (_line.Start.Y + _line.End.Y) / 2;
    }
}
