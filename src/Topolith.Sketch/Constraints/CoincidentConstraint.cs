namespace Topolith.Sketch.Constraints;

/// <summary>Forces two points to occupy the same position — the constraint that stitches
/// independently-created line/arc/circle endpoints into a connected profile.</summary>
public sealed class CoincidentConstraint : IConstraint
{
    private readonly SketchPoint _a;
    private readonly SketchPoint _b;

    public CoincidentConstraint(SketchPoint a, SketchPoint b)
    {
        _a = a;
        _b = b;
    }

    public int ResidualCount => 2;

    public void ComputeResiduals(Span<double> output)
    {
        output[0] = _a.X - _b.X;
        output[1] = _a.Y - _b.Y;
    }
}
