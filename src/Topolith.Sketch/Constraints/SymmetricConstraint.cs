namespace Topolith.Sketch.Constraints;

/// <summary>Forces two points to be mirror images of each other across an axis line: their
/// midpoint lies on the axis, and the segment between them is perpendicular to it. Two residuals,
/// both using the same unnormalized cross/dot pattern <see cref="PointOnLineConstraint"/> and
/// <see cref="PerpendicularConstraint"/> use, for the same zero-length-direction robustness during
/// solving.</summary>
public sealed class SymmetricConstraint : IConstraint
{
    private readonly SketchPoint _a;
    private readonly SketchPoint _b;
    private readonly SketchLine _axis;

    public SymmetricConstraint(SketchPoint a, SketchPoint b, SketchLine axis)
    {
        _a = a;
        _b = b;
        _axis = axis;
    }

    public int ResidualCount => 2;

    public void ComputeResiduals(Span<double> output)
    {
        var axisDir = _axis.Direction;
        var midpoint = new Geometry.Point2((_a.X + _b.X) / 2, (_a.Y + _b.Y) / 2);
        var toMidpoint = midpoint - _axis.Start.ToPoint2();
        output[0] = axisDir.Cross(toMidpoint); // midpoint lies on the axis
        var ab = _b.ToPoint2() - _a.ToPoint2();
        output[1] = axisDir.Dot(ab); // A-B is perpendicular to the axis
    }
}
