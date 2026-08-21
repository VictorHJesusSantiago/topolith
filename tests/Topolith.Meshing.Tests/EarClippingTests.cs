using Topolith.Geometry;

namespace Topolith.Meshing.Tests;

public class EarClippingTests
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

    [Fact]
    public void SquareTriangulatesIntoTwoTriangles()
    {
        List<Point2> square = [new(0, 0), new(10, 0), new(10, 10), new(0, 10)];
        var triangles = EarClipping.Triangulate(square);

        Assert.Equal(2, triangles.Count);
        Assert.Equal(100.0, TriangulatedArea(square, triangles), 8);
    }

    [Fact]
    public void ConvexPentagonTriangulatesIntoThreeTriangles()
    {
        List<Point2> pentagon = [];
        for (int i = 0; i < 5; i++)
        {
            double a = 2 * Math.PI * i / 5;
            pentagon.Add(new Point2(Math.Cos(a), Math.Sin(a)));
        }
        var triangles = EarClipping.Triangulate(pentagon);

        Assert.Equal(3, triangles.Count);
        double expectedArea = Math.Abs(EarClipping.SignedArea(pentagon));
        Assert.Equal(expectedArea, TriangulatedArea(pentagon, triangles), 8);
    }

    [Fact]
    public void ConcaveLShapeTriangulatesWithoutError()
    {
        // An L-shaped hexagon -- exercises the "reject non-convex vertex" and
        // "reject an ear containing another vertex" branches ear clipping needs for correctness.
        List<Point2> lShape = [new(0, 0), new(10, 0), new(10, 5), new(5, 5), new(5, 10), new(0, 10)];
        var triangles = EarClipping.Triangulate(lShape);

        Assert.Equal(4, triangles.Count); // n - 2 for any simple polygon
        double expectedArea = Math.Abs(EarClipping.SignedArea(lShape)); // 100 - 25 = 75
        Assert.Equal(75.0, expectedArea, 8);
        Assert.Equal(75.0, TriangulatedArea(lShape, triangles), 8);
    }

    [Fact]
    public void TriangulationCoversEveryVertexExactlyOnce()
    {
        List<Point2> hexagon = [];
        for (int i = 0; i < 6; i++)
        {
            double a = 2 * Math.PI * i / 6;
            hexagon.Add(new Point2(Math.Cos(a) * 5, Math.Sin(a) * 5));
        }
        var triangles = EarClipping.Triangulate(hexagon);
        var usedIndices = triangles.SelectMany(t => new[] { t.A, t.B, t.C }).Distinct().OrderBy(i => i).ToList();
        Assert.Equal(Enumerable.Range(0, 6), usedIndices);
    }

    [Fact]
    public void SignedAreaIsPositiveForCounterClockwiseAndNegativeForClockwise()
    {
        List<Point2> ccw = [new(0, 0), new(1, 0), new(1, 1), new(0, 1)];
        List<Point2> cw = [.. ccw.AsEnumerable().Reverse()];
        Assert.True(EarClipping.SignedArea(ccw) > 0);
        Assert.True(EarClipping.SignedArea(cw) < 0);
    }

    [Fact]
    public void TooFewVerticesThrows()
    {
        Assert.Throws<ArgumentException>(() => EarClipping.Triangulate([new Point2(0, 0), new Point2(1, 1)]));
    }
}
