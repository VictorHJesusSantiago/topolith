using Topolith.Geometry.Curves;

namespace Topolith.Geometry.Tests;

public class Curve3dTests
{
    [Fact]
    public void Line3dIsParametrizedByArcLength()
    {
        var line = new Line3d(new Point3(0, 0, 0), new Point3(0, 3, 4));
        Assert.Equal(5.0, line.Length, 10);
        Assert.True(line.Evaluate(5).EqualsApprox(new Point3(0, 3, 4)));
    }

    [Fact]
    public void Circle3dLiesInThePlaneDefinedByItsNormal()
    {
        var normal = new Vector3(1, 1, 1).Normalized();
        var circle = new Circle3d(new Point3(1, 2, 3), normal, 4);
        for (double t = 0; t < 2 * Math.PI; t += 0.7)
        {
            Point3 p = circle.Evaluate(t);
            double distanceFromPlane = (p - circle.Center).Dot(normal);
            Assert.Equal(0, distanceFromPlane, 8);
            Assert.Equal(4.0, p.DistanceTo(circle.Center), 8);
        }
    }

    [Fact]
    public void Circle3dXAxisHintIsRespectedWhenAlreadyPerpendicular()
    {
        var circle = new Circle3d(Point3.Origin, Vector3.UnitZ, 2, Vector3.UnitX);
        Assert.True(circle.XAxis.EqualsApprox(Vector3.UnitX));
        Assert.True(circle.Evaluate(0).EqualsApprox(new Point3(2, 0, 0)));
    }

    [Fact]
    public void Arc3dTangentIsPerpendicularToTheRadiusVector()
    {
        var arc = new Arc3d(Point3.Origin, Vector3.UnitZ, 3, Vector3.UnitX, 0, Math.PI);
        double t = 1.2;
        Point3 p = arc.Evaluate(t);
        Vector3 radial = p - arc.Center;
        Assert.Equal(0, arc.Tangent(t).Dot(radial), 8);
    }

    [Fact]
    public void Arc3dRejectsNonIncreasingSweep()
    {
        Assert.Throws<ArgumentException>(() => new Arc3d(Point3.Origin, Vector3.UnitZ, 1, Vector3.UnitX, 1.0, 0.5));
    }
}
