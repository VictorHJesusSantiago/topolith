using Topolith.Geometry;
using Topolith.Geometry.Curves;

namespace Topolith.Modeling;

/// <summary>
/// An ordered chain of connected 2D curves — a solved sketch's boundary, snapshotted into
/// immutable <see cref="Geometry"/> curves, decoupled entirely from the live, mutable
/// <c>Sketch</c> layer that produced it. <c>Extrude</c> requires a <em>closed</em> profile (the
/// last curve's end must meet the first curve's start); <c>Revolve</c> accepts an open chain too,
/// provided every unclosed endpoint lies on the revolve axis (see that class's own docs for why —
/// an axis-touching endpoint is its own kind of closure).
/// </summary>
public sealed class Profile2d
{
    public IReadOnlyList<ICurve2d> Curves { get; }

    private Profile2d(IReadOnlyList<ICurve2d> curves)
    {
        if (curves.Count == 0)
        {
            throw new ArgumentException("a profile needs at least one curve");
        }
        for (int i = 0; i < curves.Count - 1; i++)
        {
            if (!curves[i].End.EqualsApprox(curves[i + 1].Start, 1e-6))
            {
                throw new ArgumentException($"profile curve {i}'s end does not meet curve {i + 1}'s start");
            }
        }
        Curves = curves;
    }

    public static Profile2d FromChain(IReadOnlyList<ICurve2d> curvesInOrder) => new(curvesInOrder);

    public static Profile2d FromClosedLoop(IReadOnlyList<ICurve2d> curvesInOrder)
    {
        var profile = new Profile2d(curvesInOrder);
        if (!curvesInOrder[^1].End.EqualsApprox(curvesInOrder[0].Start, 1e-6))
        {
            throw new ArgumentException("profile is not closed: the last curve's end does not meet the first curve's start");
        }
        return profile;
    }

    public static Profile2d FromCircle(Circle2d circle) => new([circle]);

    public bool IsClosed => Curves[^1].End.EqualsApprox(Curves[0].Start, 1e-6);

    /// <summary>The shoelace signed area of this profile — positive counter-clockwise, negative
    /// clockwise. Curved segments are sampled rather than integrated exactly, which is
    /// deliberate: every caller here only needs the <em>sign</em> (which way the loop winds), and
    /// a sampled polygon of a simple closed curve always has the same signed-area sign as the
    /// curve itself, so exactness would buy nothing. Meaningful only for a closed profile.</summary>
    public double SignedArea()
    {
        var points = new List<Point2>();
        foreach (ICurve2d curve in Curves)
        {
            int samples = curve is Line2d ? 1 : 32;
            double t0 = curve.ParamStart, t1 = curve.ParamEnd;
            for (int i = 0; i < samples; i++)
            {
                points.Add(curve.Evaluate(t0 + (t1 - t0) * i / samples));
            }
        }

        double twiceArea = 0;
        for (int i = 0; i < points.Count; i++)
        {
            Point2 a = points[i], b = points[(i + 1) % points.Count];
            twiceArea += a.X * b.Y - b.X * a.Y;
        }
        return twiceArea / 2;
    }

    public Point2 Start => Curves[0].Start;
    public Point2 End => Curves[^1].End;
}
