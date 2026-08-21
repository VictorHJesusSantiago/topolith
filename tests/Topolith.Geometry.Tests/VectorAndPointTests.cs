namespace Topolith.Geometry.Tests;

public class VectorAndPointTests
{
    [Fact]
    public void Vector2CrossIsPositiveForCounterClockwiseTurn()
    {
        var a = new Vector2(1, 0);
        var b = new Vector2(0, 1);
        Assert.True(a.Cross(b) > 0);
        Assert.True(b.Cross(a) < 0);
    }

    [Fact]
    public void Vector2PerpendicularIsNinetyDegreesCounterClockwise()
    {
        var a = new Vector2(1, 0);
        Assert.True(a.Perpendicular().EqualsApprox(new Vector2(0, 1)));
    }

    [Fact]
    public void Vector3CrossProductIsOrthogonalToBothInputs()
    {
        var a = new Vector3(1, 0, 0);
        var b = new Vector3(0, 1, 0);
        Vector3 c = a.Cross(b);
        Assert.True(c.EqualsApprox(Vector3.UnitZ));
        Assert.Equal(0, c.Dot(a), 10);
        Assert.Equal(0, c.Dot(b), 10);
    }

    [Fact]
    public void NormalizedVectorHasUnitLength()
    {
        var v = new Vector3(3, 4, 0);
        Assert.Equal(1.0, v.Normalized().Length, 10);
    }

    [Fact]
    public void NormalizingZeroVectorThrows()
    {
        Assert.Throws<InvalidOperationException>(() => Vector3.Zero.Normalized());
    }

    [Fact]
    public void ArbitraryPerpendicularIsAlwaysOrthogonal()
    {
        foreach (var v in new[] { Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, new Vector3(1, 1, 1), new Vector3(0.999, 0.001, 0) })
        {
            Vector3 perp = v.ArbitraryPerpendicular();
            Assert.Equal(0, v.Normalized().Dot(perp), 8);
            Assert.Equal(1.0, perp.Length, 8);
        }
    }

    [Fact]
    public void PointDifferenceIsAVectorAndPointPlusVectorRoundTrips()
    {
        var p1 = new Point3(1, 2, 3);
        var p2 = new Point3(4, 6, 8);
        Vector3 delta = p2 - p1;
        Assert.True((p1 + delta).EqualsApprox(p2));
    }

    [Fact]
    public void LerpAtHalfIsTheMidpoint()
    {
        var a = new Point2(0, 0);
        var b = new Point2(10, 20);
        Assert.True(Point2.Lerp(a, b, 0.5).EqualsApprox(new Point2(5, 10)));
    }
}
