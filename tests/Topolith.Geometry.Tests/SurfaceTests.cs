using Topolith.Geometry.Curves;
using Topolith.Geometry.Surfaces;

namespace Topolith.Geometry.Tests;

public class SurfaceTests
{
    [Fact]
    public void PlaneSurfaceEvaluateMatchesThePlaneItWraps()
    {
        var plane = new Plane(new Point3(1, 2, 3), Vector3.UnitZ, Vector3.UnitX);
        var surface = new PlaneSurface(plane);
        Assert.True(surface.Evaluate(5, -2).EqualsApprox(plane.ToWorld(new Point2(5, -2))));
        Assert.True(surface.Normal(0, 0).EqualsApprox(Vector3.UnitZ));
    }

    [Fact]
    public void CylindricalSurfacePointsAreAtTheGivenRadiusFromTheAxis()
    {
        var cyl = new CylindricalSurface(Point3.Origin, Vector3.UnitZ, 5);
        for (double u = 0; u < 2 * Math.PI; u += 0.5)
        {
            Point3 p = cyl.Evaluate(u, 10);
            Assert.Equal(10.0, p.Z, 8);
            Assert.Equal(5.0, Math.Sqrt(p.X * p.X + p.Y * p.Y), 8);
        }
    }

    [Fact]
    public void CylindricalSurfaceNormalPointsRadiallyOutward()
    {
        var cyl = new CylindricalSurface(Point3.Origin, Vector3.UnitZ, 3);
        Point3 p = cyl.Evaluate(0.7, 2);
        Vector3 n = cyl.Normal(0.7, 2);
        Vector3 radial = new Vector3(p.X, p.Y, 0).Normalized();
        Assert.True(n.EqualsApprox(radial, 1e-8));
    }

    [Fact]
    public void ConicalSurfaceRadiusGrowsLinearlyWithDistanceFromApex()
    {
        var cone = new ConicalSurface(Point3.Origin, Vector3.UnitZ, Math.PI / 6);
        Point3 pNear = cone.Evaluate(0, 2);
        Point3 pFar = cone.Evaluate(0, 4);
        double rNear = Math.Sqrt(pNear.X * pNear.X + pNear.Y * pNear.Y);
        double rFar = Math.Sqrt(pFar.X * pFar.X + pFar.Y * pFar.Y);
        Assert.Equal(rFar, rNear * 2, 8);
        Assert.True(cone.IsDegenerateAt(0, 0));
    }

    [Fact]
    public void SphericalSurfacePointsAreAtTheGivenRadiusFromCenter()
    {
        var sphere = new SphericalSurface(new Point3(1, 1, 1), 7);
        for (double u = 0; u < 2 * Math.PI; u += 1.1)
        {
            for (double v = -Math.PI / 2 + 0.1; v < Math.PI / 2; v += 0.7)
            {
                Point3 p = sphere.Evaluate(u, v);
                Assert.Equal(7.0, p.DistanceTo(sphere.Center), 8);
            }
        }
    }

    [Fact]
    public void SphericalSurfacePolesAreDegenerate()
    {
        var sphere = new SphericalSurface(Point3.Origin, 1);
        Assert.True(sphere.IsDegenerateAt(0, sphere.VStart));
        Assert.True(sphere.IsDegenerateAt(0, sphere.VEnd));
        Assert.False(sphere.IsDegenerateAt(0, 0));
    }

    [Fact]
    public void ToroidalSurfacePointsAreAtTheTubeRadiusFromTheCenterCircle()
    {
        var torus = new ToroidalSurface(Point3.Origin, Vector3.UnitZ, majorRadius: 10, minorRadius: 2);
        Point3 p = torus.Evaluate(0.3, 1.1);
        // Distance from the "center circle" ring (radius 10, in the XY plane) should be exactly
        // the minor radius.
        double ringRadius = Math.Sqrt(p.X * p.X + p.Y * p.Y);
        double distanceFromRing = Math.Sqrt(Math.Pow(ringRadius - 10, 2) + p.Z * p.Z);
        Assert.Equal(2.0, distanceFromRing, 8);
    }

    [Fact]
    public void LinearExtrusionSurfaceTranslatesTheProfileAlongTheDirection()
    {
        var profile = new Line3d(new Point3(0, 0, 0), new Point3(1, 0, 0));
        var surface = new LinearExtrusionSurface(profile, new Vector3(0, 0, 10));
        Assert.True(surface.Evaluate(0.5, 5).EqualsApprox(new Point3(0.5, 0, 5)));
        Assert.Equal(10.0, surface.Distance, 10);
    }

    [Fact]
    public void RevolutionSurfaceOfALineParallelToAxisIsACylinder()
    {
        var profile = new Line3d(new Point3(3, 0, 0), new Point3(3, 0, 5));
        var surface = new RevolutionSurface(profile, Point3.Origin, Vector3.UnitZ, 0, 2 * Math.PI);
        for (double v = 0; v < 2 * Math.PI; v += 0.9)
        {
            Point3 p = surface.Evaluate(0, v); // u=0 -> the profile's start point, radius 3
            Assert.Equal(3.0, Math.Sqrt(p.X * p.X + p.Y * p.Y), 8);
        }
    }

    [Fact]
    public void RevolutionSurfaceOfAProfileTouchingTheAxisIsDegenerateThere()
    {
        var profile = new Line3d(new Point3(0, 0, 0), new Point3(5, 0, 0));
        var surface = new RevolutionSurface(profile, Point3.Origin, Vector3.UnitZ, 0, 2 * Math.PI);
        Assert.True(surface.IsDegenerateAt(profile.ParamStart, 0));
        Assert.False(surface.IsDegenerateAt(profile.ParamEnd, 0));
    }
}
