using Topolith.Geometry;

namespace Topolith.Meshing.Tests;

public class HolePolygonMergerTests
{
    private static double TriangulatedArea(IReadOnlyList<Point2> polygon, List<(int A, int B, int C)> triangles)
    {
        double total = 0;
        foreach ((int a, int b, int c) in triangles)
        {
            Vector2 ab = polygon[b] - polygon[a];
            Vector2 ac = polygon[c] - polygon[a];
            total += Math.Abs(ab.Cross(ac)) / 2.0;
        }
        return total;
    }

    /// <summary>The bridge technique deliberately nudges its "closing" duplicate vertices apart by
    /// a tiny epsilon (see <c>HolePolygonMerger.SpliceOneHole</c>'s own docs) so ear clipping never
    /// sees an exactly-zero interior angle -- a real, permanent, and appropriately tiny trade-off
    /// against exact area preservation, so area assertions here use a loose relative tolerance
    /// rather than exact decimal-place equality.</summary>
    private static void AssertAreaApprox(double expected, double actual) =>
        Assert.InRange(actual, expected - Math.Abs(expected) * 1e-3, expected + Math.Abs(expected) * 1e-3);

    [Fact]
    public void SquareWithASquareHoleTriangulatesToTheAnnulusArea()
    {
        List<Point2> outer = [new(0, 0), new(20, 0), new(20, 20), new(0, 20)]; // area 400
        List<Point2> hole = [new(5, 5), new(15, 5), new(15, 15), new(5, 15)]; // area 100

        List<Point2> merged = HolePolygonMerger.Merge(outer, [hole]);
        var triangles = EarClipping.Triangulate(merged);

        AssertAreaApprox(300.0, TriangulatedArea(merged, triangles));
    }

    [Fact]
    public void SquareWithTwoNonOverlappingHolesTriangulatesCorrectly()
    {
        List<Point2> outer = [new(0, 0), new(30, 0), new(30, 10), new(0, 10)]; // area 300
        List<Point2> holeA = [new(2, 2), new(6, 2), new(6, 6), new(2, 6)]; // area 16
        List<Point2> holeB = [new(20, 2), new(26, 2), new(26, 8), new(20, 8)]; // area 36

        List<Point2> merged = HolePolygonMerger.Merge(outer, [holeA, holeB]);
        var triangles = EarClipping.Triangulate(merged);

        AssertAreaApprox(300.0 - 16.0 - 36.0, TriangulatedArea(merged, triangles));
    }

    [Fact]
    public void HoleWindingIsNormalizedRegardlessOfInputOrder()
    {
        // Same hole, given in both winding orders -- the merged result's area must be (almost)
        // identical.
        List<Point2> outer = [new(0, 0), new(10, 0), new(10, 10), new(0, 10)];
        List<Point2> holeCcw = [new(3, 3), new(7, 3), new(7, 7), new(3, 7)];
        List<Point2> holeCw = [.. holeCcw.AsEnumerable().Reverse()];

        var mergedA = HolePolygonMerger.Merge(outer, [holeCcw]);
        var mergedB = HolePolygonMerger.Merge(outer, [holeCw]);

        double areaA = TriangulatedArea(mergedA, EarClipping.Triangulate(mergedA));
        double areaB = TriangulatedArea(mergedB, EarClipping.Triangulate(mergedB));

        AssertAreaApprox(areaA, areaB);
        AssertAreaApprox(84.0, areaA); // 100 - 16
    }

    [Fact]
    public void CircularHoleApproximationInASquarePreservesArea()
    {
        List<Point2> outer = [new(-10, -10), new(10, -10), new(10, 10), new(-10, 10)];
        var hole = new List<Point2>();
        const int segments = 64;
        const double radius = 4;
        for (int i = 0; i < segments; i++)
        {
            double a = 2 * Math.PI * i / segments;
            hole.Add(new Point2(radius * Math.Cos(a), radius * Math.Sin(a)));
        }

        List<Point2> merged = HolePolygonMerger.Merge(outer, [hole]);
        var triangles = EarClipping.Triangulate(merged);

        double expected = 400.0 - Math.Abs(EarClipping.SignedArea(hole));
        AssertAreaApprox(expected, TriangulatedArea(merged, triangles));
    }
}
