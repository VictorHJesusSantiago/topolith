namespace Topolith.Geometry.Tests;

public class PlaneTests
{
    [Fact]
    public void XyPlaneMapsLocalCoordinatesDirectlyToWorldXAndY()
    {
        Point3 p = Plane.XY.ToWorld(new Point2(3, 4));
        Assert.True(p.EqualsApprox(new Point3(3, 4, 0)));
    }

    [Fact]
    public void ToWorldThenToLocalRoundTrips()
    {
        var plane = new Plane(new Point3(1, 2, 3), new Vector3(1, 1, 1));
        var local = new Point2(2.5, -1.3);
        Point3 world = plane.ToWorld(local);
        Point2 roundTripped = plane.ToLocal(world);
        Assert.True(roundTripped.EqualsApprox(local, 1e-9));
    }

    [Fact]
    public void PlaneBasisIsOrthonormal()
    {
        var plane = new Plane(Point3.Origin, new Vector3(1, 2, 3), new Vector3(1, 0, 0));
        Assert.Equal(1.0, plane.U.Length, 10);
        Assert.Equal(1.0, plane.V.Length, 10);
        Assert.Equal(1.0, plane.Normal.Length, 10);
        Assert.Equal(0, plane.U.Dot(plane.V), 10);
        Assert.Equal(0, plane.U.Dot(plane.Normal), 10);
        Assert.Equal(0, plane.V.Dot(plane.Normal), 10);
    }

    [Fact]
    public void ContainsIsTrueOnThePlaneAndFalseOffIt()
    {
        Assert.True(Plane.XY.Contains(new Point3(5, -5, 0)));
        Assert.False(Plane.XY.Contains(new Point3(5, -5, 0.1)));
    }

    [Fact]
    public void SignedDistanceIsPositiveOnTheNormalSide()
    {
        Assert.True(Plane.XY.SignedDistanceTo(new Point3(0, 0, 5)) > 0);
        Assert.True(Plane.XY.SignedDistanceTo(new Point3(0, 0, -5)) < 0);
    }

    [Fact]
    public void FlippedPlaneReversesTheNormalButKeepsTheSamePoints()
    {
        var flipped = Plane.XY.Flipped();
        Assert.True(flipped.Normal.EqualsApprox(-Plane.XY.Normal));
        Assert.True(flipped.Contains(new Point3(1, 1, 0)));
    }
}
