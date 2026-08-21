using Topolith.Geometry;

namespace Topolith.Meshing;

/// <summary>
/// Reduces a polygon-with-holes into one simple (hole-free) polygon that <see cref="EarClipping"/>
/// can triangulate directly, by the standard "bridge" technique (Held's algorithm, simplified):
/// for each hole, find a vertex on the current outer boundary that the hole's rightmost vertex can
/// see without crossing any edge, and splice the hole's entire vertex loop into the outer boundary
/// through that connection — a hairline "slit" that turns the two separate loops into one
/// continuous one with (in the limit) zero width, which does not change the triangulated area or
/// shape at all.
/// </summary>
public static class HolePolygonMerger
{
    /// <summary>Merges <paramref name="holesAnyWinding"/> into <paramref name="outerCcw"/>.
    /// Winding is normalized internally (outer forced CCW, each hole forced CW) so callers don't
    /// need to pre-sort winding themselves.</summary>
    public static List<Point2> Merge(IReadOnlyList<Point2> outerCcw, IReadOnlyList<IReadOnlyList<Point2>> holesAnyWinding)
    {
        List<Point2> merged = EarClipping.SignedArea(outerCcw) > 0
            ? [.. outerCcw]
            : [.. Enumerable.Reverse(outerCcw)];

        // Process holes rightmost-first: once a hole is spliced in, its bridge edges become part
        // of the working "outer" boundary that subsequent holes must also avoid crossing, so
        // resolving the hole most likely to interact with earlier bridges last keeps the visibility
        // search simple.
        var orderedHoles = holesAnyWinding
            .Select(h => EarClipping.SignedArea(h) < 0 ? h : (IReadOnlyList<Point2>)[.. Enumerable.Reverse(h)])
            .OrderByDescending(h => h.Max(p => p.X))
            .ToList();

        foreach (IReadOnlyList<Point2> hole in orderedHoles)
        {
            merged = SpliceOneHole(merged, hole);
        }

        return merged;
    }

    private static List<Point2> SpliceOneHole(List<Point2> outer, IReadOnlyList<Point2> holeCw)
    {
        int holeStart = 0;
        for (int i = 1; i < holeCw.Count; i++)
        {
            if (holeCw[i].X > holeCw[holeStart].X)
            {
                holeStart = i;
            }
        }
        Point2 m = holeCw[holeStart];

        int bridgeOuterIndex = FindVisibleOuterVertex(outer, m);
        Point2 bridgeTarget = outer[bridgeOuterIndex];

        // The bridge walks out to `m`, all the way around the hole, and back to `bridgeTarget` --
        // geometrically a zero-width slit. Emitted verbatim, its two coincident-but-reversed edges
        // give ear clipping a vertex with an exactly-zero interior angle, where the convexity and
        // point-in-triangle tests (which rely on the sign of a cross product) become unreliable at
        // floating-point precision. Nudging just the *closing* copies of `m` and `bridgeTarget` by
        // a tiny perpendicular offset turns the slit into a hairline-but-nonzero-width channel --
        // negligible to any area/shape computation, but enough for every ear-clipping test along it
        // to have a well-defined sign again.
        Vector2 bridgeVector = bridgeTarget - m;
        double bridgeLength = bridgeVector.Length;
        Vector2 perp = bridgeLength > 1e-12 ? bridgeVector.Normalized().Perpendicular() : new Vector2(0, 1);
        double eps = Math.Max(1e-9, bridgeLength * 1e-6);

        var result = new List<Point2>(outer.Count + holeCw.Count + 2);
        for (int i = 0; i <= bridgeOuterIndex; i++)
        {
            result.Add(outer[i]);
        }
        for (int i = 0; i < holeCw.Count; i++)
        {
            result.Add(holeCw[(holeStart + i) % holeCw.Count]);
        }
        result.Add(m + perp * eps); // closing copy of `m`, nudged
        result.Add(bridgeTarget + perp * eps); // closing copy of `bridgeTarget`, nudged
        for (int i = bridgeOuterIndex + 1; i < outer.Count; i++)
        {
            result.Add(outer[i]);
        }
        return result;
    }

    /// <summary>Finds an outer-boundary vertex the hole's rightmost point <paramref name="m"/> can
    /// see without the connecting segment crossing any outer edge — cast a ray from
    /// <paramref name="m"/> toward +X, take the nearest edge it crosses, and use that edge's
    /// endpoint with the larger X (the standard heuristic candidate), falling back to checking for
    /// any other vertex strictly inside the candidate triangle and preferring the one closest to
    /// the ray if so.</summary>
    private static int FindVisibleOuterVertex(List<Point2> outer, Point2 m)
    {
        int n = outer.Count;
        double bestX = double.PositiveInfinity; // we want the NEAREST crossing to the right of m
        int crossingEdgeStart = -1;
        Point2 intersection = default;

        for (int i = 0; i < n; i++)
        {
            Point2 a = outer[i];
            Point2 b = outer[(i + 1) % n];
            // A ray-crossing candidate: the edge must straddle m's Y (one endpoint at or above, one
            // strictly below) and cross to the right of m.
            bool straddles = (a.Y > m.Y) != (b.Y > m.Y);
            if (!straddles)
            {
                continue;
            }
            double t = (m.Y - a.Y) / (b.Y - a.Y);
            double x = a.X + t * (b.X - a.X);
            if (x < m.X)
            {
                continue;
            }
            if (x >= bestX)
            {
                continue;
            }
            bestX = x;
            crossingEdgeStart = i;
            intersection = new Point2(x, m.Y);
        }

        if (crossingEdgeStart < 0)
        {
            throw new InvalidOperationException("hole is not enclosed by the outer boundary (no rightward crossing found)");
        }

        Point2 edgeA = outer[crossingEdgeStart];
        Point2 edgeB = outer[(crossingEdgeStart + 1) % n];
        int candidate = edgeA.X > edgeB.X ? crossingEdgeStart : (crossingEdgeStart + 1) % n;
        Point2 candidatePoint = outer[candidate];

        // Refine: if any other outer vertex lies inside triangle (m, intersection, candidatePoint),
        // that vertex blocks the line of sight -- pick whichever such vertex minimizes the angle
        // from the ray, which is always visible instead.
        double bestAngle = double.PositiveInfinity;
        int bestIndex = candidate;
        for (int i = 0; i < n; i++)
        {
            Point2 p = outer[i];
            if (TriangleContains(m, intersection, candidatePoint, p))
            {
                double angle = Math.Abs(Math.Atan2(p.Y - m.Y, p.X - m.X));
                if (angle < bestAngle)
                {
                    bestAngle = angle;
                    bestIndex = i;
                }
            }
        }

        return bestIndex;
    }

    private static bool TriangleContains(Point2 a, Point2 b, Point2 c, Point2 p)
    {
        double d1 = (p - a).Cross(b - a);
        double d2 = (p - b).Cross(c - b);
        double d3 = (p - c).Cross(a - c);
        bool hasNeg = d1 < 0 || d2 < 0 || d3 < 0;
        bool hasPos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(hasNeg && hasPos);
    }
}
