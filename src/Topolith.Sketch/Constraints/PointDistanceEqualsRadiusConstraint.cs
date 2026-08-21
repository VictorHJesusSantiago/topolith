namespace Topolith.Sketch.Constraints;

/// <summary>Forces the distance between two points to equal an <see cref="IRadiusOwner"/>'s
/// <em>live</em> radius — specifically what an arc's start/end points need to stay pinned to their
/// center at the arc's actual current radius (see <see cref="SketchDocument.AddArc"/>). Deliberately
/// distinct from <see cref="DistanceConstraint"/>, whose target is a fixed <see cref="double"/>
/// captured once at construction: an arc's radius is itself a solver unknown that can change (e.g.
/// via a later <see cref="RadiusConstraint"/>), and a constraint built against a snapshot of it
/// would silently stop matching the arc's actual radius the moment that happened.</summary>
public sealed class PointDistanceEqualsRadiusConstraint : IConstraint
{
    private readonly SketchPoint _from;
    private readonly SketchPoint _to;
    private readonly IRadiusOwner _radiusOwner;

    public PointDistanceEqualsRadiusConstraint(SketchPoint from, SketchPoint to, IRadiusOwner radiusOwner)
    {
        _from = from;
        _to = to;
        _radiusOwner = radiusOwner;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) =>
        output[0] = _from.ToPoint2().DistanceTo(_to.ToPoint2()) - _radiusOwner.Radius;
}
