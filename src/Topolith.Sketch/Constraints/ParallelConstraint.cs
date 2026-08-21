namespace Topolith.Sketch.Constraints;

/// <summary>Zero cross product of the two (unnormalized) direction vectors — zero exactly when the
/// lines are parallel, regardless of either line's length, so no normalization is needed for
/// correctness (only for residual-scale conditioning, which is not a problem at sketch scale).</summary>
public sealed class ParallelConstraint : IConstraint
{
    private readonly SketchLine _a;
    private readonly SketchLine _b;

    public ParallelConstraint(SketchLine a, SketchLine b)
    {
        _a = a;
        _b = b;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _a.Direction.Cross(_b.Direction);
}
