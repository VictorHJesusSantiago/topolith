using Topolith.Geometry;
using Topolith.Geometry.Curves;

namespace Topolith.Topology;

/// <summary>One 1-dimensional boundary curve, trimmed to <c>[ParamStart, ParamEnd]</c> of its
/// underlying <see cref="ICurve3d"/> and bounded by <see cref="Start"/>/<see cref="End"/>
/// vertices — for a closed edge (a full circle used as one edge of a cylindrical face) <c>Start ==
/// End</c> is the same <see cref="Vertex"/> instance and the trim range spans the curve's full
/// domain.</summary>
public sealed class Edge
{
    public ICurve3d Curve { get; }
    public Vertex Start { get; }
    public Vertex End { get; }
    public double ParamStart { get; }
    public double ParamEnd { get; }

    public Edge(ICurve3d curve, Vertex start, Vertex end, double? paramStart = null, double? paramEnd = null)
    {
        ParamStart = paramStart ?? curve.ParamStart;
        ParamEnd = paramEnd ?? curve.ParamEnd;
        if (ParamEnd <= ParamStart)
        {
            throw new ArgumentException("edge parameter range must be non-empty and increasing");
        }
        // Evaluate(ParamStart)/Evaluate(ParamEnd) are well-defined regardless of whether the curve
        // is closed -- a closed curve's "seam" vertex is simply whichever point Evaluate(ParamStart)
        // (== Evaluate(ParamEnd) for a full-domain closed edge) happens to land on, so there is no
        // reason to skip this check for closed curves the way an earlier version of this
        // constructor did.
        if (!curve.Evaluate(ParamStart).EqualsApprox(start.Position, 1e-4))
        {
            throw new ArgumentException("start vertex does not lie at the curve's start parameter");
        }
        if (!curve.Evaluate(ParamEnd).EqualsApprox(end.Position, 1e-4))
        {
            throw new ArgumentException("end vertex does not lie at the curve's end parameter");
        }
        Curve = curve;
        Start = start;
        End = end;
    }

    public bool IsClosed => Curve.IsClosed;
    public double Length => Curve.Length * (ParamEnd - ParamStart) / (Curve.ParamEnd - Curve.ParamStart);

    public Point3 PointAt(double t) => Curve.Evaluate(t);
    public Vector3 TangentAt(double t) => Curve.Tangent(t);
}
