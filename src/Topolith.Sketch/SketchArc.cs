using Topolith.Sketch.Constraints;

namespace Topolith.Sketch;

/// <summary>A circular arc from <see cref="StartPoint"/> to <see cref="EndPoint"/> around
/// <see cref="Center"/>, all three independently-solvable points/scalar plus a separate
/// <see cref="Radius"/> unknown — <em>not</em> angle-parametrized, so that an ordinary
/// <c>Coincident</c> constraint between this arc's <see cref="StartPoint"/> and another entity's
/// endpoint works exactly like it does for a line, with no arc-specific constraint type needed.
/// The cost of that uniformity is that nothing stops <see cref="StartPoint"/>/<see cref="EndPoint"/>
/// from drifting to a different distance from <see cref="Center"/> than <see cref="Radius"/> — see
/// <see cref="SketchDocument.AddArc"/>, which is why every arc is created with two implicit
/// <c>RadiusConstraint</c>s baked in automatically rather than left to the caller to remember.</summary>
public sealed class SketchArc : IRadiusOwner
{
    public SketchPoint Center { get; }
    public double Radius { get; set; }
    public SketchPoint StartPoint { get; }
    public SketchPoint EndPoint { get; }

    public SketchArc(SketchPoint center, double radius, SketchPoint startPoint, SketchPoint endPoint)
    {
        Center = center;
        Radius = radius;
        StartPoint = startPoint;
        EndPoint = endPoint;
    }
}
