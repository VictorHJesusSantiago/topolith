using Topolith.Geometry;

namespace Topolith.Meshing;

/// <summary>
/// Triangulates a simple (non-self-intersecting, hole-free) polygon by the classic ear-clipping
/// algorithm: repeatedly find a convex vertex whose triangle with its two neighbors contains no
/// other polygon vertex (an "ear"), clip it off, and repeat until three vertices remain. O(n²) —
/// fine at sketch-profile scale (tens of vertices, not the tens of thousands a game-asset importer
/// would need to handle); see <see cref="HolePolygonMerger"/> for how a polygon with holes gets
/// reduced to this method's required hole-free input first.
/// </summary>
public static class EarClipping
{
    /// <summary>Triangulates <paramref name="polygonCcw"/>, returning each triangle as an index
    /// triple into that same list. Throws if the polygon is degenerate (fewer than 3 vertices,
    /// zero signed area) or self-intersecting enough that no ear can ever be found — a genuinely
    /// malformed sketch profile, not something this method can silently paper over.</summary>
    public static List<(int A, int B, int C)> Triangulate(IReadOnlyList<Point2> polygonCcw)
    {
        if (polygonCcw.Count < 3)
        {
            throw new ArgumentException("a polygon needs at least 3 vertices to triangulate");
        }

        var remaining = new List<int>(Enumerable.Range(0, polygonCcw.Count));
        var result = new List<(int, int, int)>();

        int guard = 0;
        int maxGuard = polygonCcw.Count * polygonCcw.Count + 16;

        while (remaining.Count > 3)
        {
            bool foundEar = false;
            int n = remaining.Count;
            for (int i = 0; i < n; i++)
            {
                int prevIdx = remaining[(i - 1 + n) % n];
                int curIdx = remaining[i];
                int nextIdx = remaining[(i + 1) % n];

                Point2 prev = polygonCcw[prevIdx];
                Point2 cur = polygonCcw[curIdx];
                Point2 next = polygonCcw[nextIdx];

                if (!IsConvex(prev, cur, next))
                {
                    continue;
                }

                bool anyInside = false;
                for (int k = 0; k < n && !anyInside; k++)
                {
                    int testIdx = remaining[k];
                    if (testIdx == prevIdx || testIdx == curIdx || testIdx == nextIdx)
                    {
                        continue;
                    }
                    if (PointInTriangle(polygonCcw[testIdx], prev, cur, next))
                    {
                        anyInside = true;
                    }
                }

                if (anyInside)
                {
                    continue;
                }

                result.Add((prevIdx, curIdx, nextIdx));
                remaining.RemoveAt(i);
                foundEar = true;
                break;
            }

            if (!foundEar)
            {
                throw new InvalidOperationException(
                    "ear clipping failed to find a valid ear -- the polygon is self-intersecting or has zero-area degeneracies");
            }

            if (++guard > maxGuard)
            {
                throw new InvalidOperationException("ear clipping exceeded its iteration guard -- likely a malformed polygon");
            }
        }

        result.Add((remaining[0], remaining[1], remaining[2]));
        return result;
    }

    private static bool IsConvex(Point2 prev, Point2 cur, Point2 next) =>
        (cur - prev).Cross(next - cur) > Tolerance.Linear;

    private static bool PointInTriangle(Point2 p, Point2 a, Point2 b, Point2 c)
    {
        double d1 = (p - a).Cross(b - a);
        double d2 = (p - b).Cross(c - b);
        double d3 = (p - c).Cross(a - c);
        bool hasNeg = d1 < 0 || d2 < 0 || d3 < 0;
        bool hasPos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(hasNeg && hasPos);
    }

    /// <summary>The shoelace-formula signed area — positive for counter-clockwise winding,
    /// negative for clockwise. Used by <see cref="HolePolygonMerger"/> to normalize winding before
    /// merging, and directly useful to callers deciding whether a sketch profile they built is
    /// wound the way they expect.</summary>
    public static double SignedArea(IReadOnlyList<Point2> polygon)
    {
        double sum = 0;
        int n = polygon.Count;
        for (int i = 0; i < n; i++)
        {
            Point2 a = polygon[i];
            Point2 b = polygon[(i + 1) % n];
            sum += a.X * b.Y - b.X * a.Y;
        }
        return sum / 2.0;
    }
}
