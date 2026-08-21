using Topolith.Sketch.Constraints;

namespace Topolith.Sketch;

/// <summary>
/// One 2D sketch: every entity and constraint that together define a profile, before it's mapped
/// through a <see cref="Geometry.Plane"/> into 3D for <c>Modeling.Extrude</c>/<c>Revolve</c> to
/// consume. Entities are added through this class's factory methods rather than constructed
/// directly, because <see cref="AddArc"/> needs to wire up the two implicit radius-consistency
/// constraints every arc requires (see <see cref="SketchArc"/>'s own docs) at the same moment the
/// arc itself is created — a caller using <c>new SketchArc(...)</c> directly could easily forget
/// them and get an under-constrained, wobbly arc that silently doesn't keep its start/end points
/// on the circle it's supposed to describe.
/// </summary>
public sealed class SketchDocument
{
    private readonly List<SketchPoint> _points = [];
    private readonly List<SketchLine> _lines = [];
    private readonly List<SketchCircle> _circles = [];
    private readonly List<SketchArc> _arcs = [];
    private readonly List<IConstraint> _constraints = [];

    public IReadOnlyList<SketchPoint> Points => _points;
    public IReadOnlyList<SketchLine> Lines => _lines;
    public IReadOnlyList<SketchCircle> Circles => _circles;
    public IReadOnlyList<SketchArc> Arcs => _arcs;
    public IReadOnlyList<IConstraint> Constraints => _constraints;

    public SketchPoint AddPoint(double x, double y, bool isFixed = false)
    {
        var p = new SketchPoint(x, y, isFixed);
        _points.Add(p);
        return p;
    }

    public SketchLine AddLine(SketchPoint start, SketchPoint end)
    {
        var line = new SketchLine(start, end);
        _lines.Add(line);
        return line;
    }

    public SketchLine AddLine(double x0, double y0, double x1, double y1) =>
        AddLine(AddPoint(x0, y0), AddPoint(x1, y1));

    public SketchCircle AddCircle(SketchPoint center, double radius)
    {
        var circle = new SketchCircle(center, radius);
        _circles.Add(circle);
        return circle;
    }

    public SketchCircle AddCircle(double cx, double cy, double radius) => AddCircle(AddPoint(cx, cy), radius);

    /// <summary>Creates an arc and automatically constrains its start and end points to actually
    /// sit at <paramref name="radius"/> from its center — see the class docs for why this can't be
    /// left to the caller.</summary>
    public SketchArc AddArc(SketchPoint center, double radius, SketchPoint startPoint, SketchPoint endPoint)
    {
        var arc = new SketchArc(center, radius, startPoint, endPoint);
        _arcs.Add(arc);
        AddConstraint(new PointDistanceEqualsRadiusConstraint(center, startPoint, arc));
        AddConstraint(new PointDistanceEqualsRadiusConstraint(center, endPoint, arc));
        return arc;
    }

    public T AddConstraint<T>(T constraint) where T : IConstraint
    {
        _constraints.Add(constraint);
        return constraint;
    }

    /// <summary>Total scalar unknowns this sketch currently contributes: 2 per non-fixed point,
    /// plus 1 per circle/arc radius. Compared against <see cref="TotalResidualCount"/> to report
    /// whether the sketch is under-, exactly-, or over-constrained (see
    /// <c>Solving.SolveResult.DegreesOfFreedom</c>).</summary>
    public int TotalUnknownCount => _points.Count(p => !p.IsFixed) * 2 + _circles.Count + _arcs.Count;

    public int TotalResidualCount => _constraints.Sum(c => c.ResidualCount);
}
