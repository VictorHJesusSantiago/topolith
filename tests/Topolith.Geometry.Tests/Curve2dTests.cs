using Topolith.Geometry.Curves;

namespace Topolith.Geometry.Tests;

public class Curve2dTests
{
    [Fact]
    public void LineIsParametrizedByArcLength()
    {
        var line = new Line2d(new Point2(0, 0), new Point2(3, 4));
        Assert.Equal(5.0, line.Length, 10);
        Assert.Equal(5.0, line.ParamEnd, 10);
        Assert.True(line.Evaluate(0).EqualsApprox(new Point2(0, 0)));
        Assert.True(line.Evaluate(5).EqualsApprox(new Point2(3, 4)));
        Assert.True(line.Evaluate(2.5).EqualsApprox(new Point2(1.5, 2)));
    }

    [Fact]
    public void LineRejectsCoincidentEndpoints()
    {
        Assert.Throws<ArgumentException>(() => new Line2d(new Point2(1, 1), new Point2(1, 1)));
    }

    [Fact]
    public void LineSignedDistanceIsZeroOnTheLineAndSignedOffIt()
    {
        var line = new Line2d(new Point2(0, 0), new Point2(10, 0));
        Assert.Equal(0, line.SignedDistanceTo(new Point2(5, 0)), 10);
        Assert.True(line.SignedDistanceTo(new Point2(5, 3)) > 0);
        Assert.True(line.SignedDistanceTo(new Point2(5, -3)) < 0);
    }

    [Fact]
    public void CircleEvaluatesCorrectPointsAtCardinalAngles()
    {
        var circle = new Circle2d(new Point2(1, 1), 2);
        Assert.True(circle.Evaluate(0).EqualsApprox(new Point2(3, 1)));
        Assert.True(circle.Evaluate(Math.PI / 2).EqualsApprox(new Point2(1, 3)));
        Assert.Equal(2 * Math.PI * 2, circle.Length, 10);
    }

    [Fact]
    public void CircleAngleOfIsTheInverseOfEvaluate()
    {
        var circle = new Circle2d(new Point2(-2, 5), 3.5);
        foreach (double angle in new[] { 0.1, 1.0, 3.0, 5.9 })
        {
            Point2 p = circle.Evaluate(angle);
            Assert.Equal(angle, circle.AngleOf(p), 8);
        }
    }

    [Fact]
    public void ArcFromThreePointsPassesThroughAllThree()
    {
        var start = new Point2(1, 0);
        var mid = new Point2(0, 1);
        var end = new Point2(-1, 0);
        Arc2d arc = Arc2d.FromThreePoints(start, mid, end);

        Assert.True(arc.Center.EqualsApprox(Point2.Origin, 1e-9));
        Assert.Equal(1.0, arc.Radius, 8);
        Assert.True(arc.Evaluate(arc.StartAngle).EqualsApprox(start, 1e-9));
        Assert.True(arc.Evaluate(arc.EndAngle).EqualsApprox(end, 1e-9));
        Assert.True(arc.Evaluate(arc.MidAngle).EqualsApprox(mid, 1e-9));
    }

    [Fact]
    public void ArcFromThreePointsChoosesTheSweepThatPassesThroughMid()
    {
        // Same three points, but mid is on the "long way around" from start to end.
        var start = new Point2(1, 0);
        var mid = new Point2(0, -1);
        var end = new Point2(-1, 0);
        Arc2d arc = Arc2d.FromThreePoints(start, mid, end);

        Assert.True(arc.Evaluate(arc.MidAngle).EqualsApprox(mid, 1e-9));
        Assert.True(arc.EndAngle - arc.StartAngle > Math.PI); // the long way around
    }

    [Fact]
    public void ArcFromThreeCollinearPointsThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            Arc2d.FromThreePoints(new Point2(0, 0), new Point2(1, 0), new Point2(2, 0)));
    }

    [Fact]
    public void ArcBoundingBoxIncludesExtremaTheArcSweepsPast()
    {
        // A quarter arc from angle 0 to pi/2 sweeps past the "top" extremum (pi/2) but not the
        // "left" one (pi) -- its box should reach the top of the circle but not the left edge.
        var arc = new Arc2d(Point2.Origin, 1, 0, Math.PI / 2);
        Box2 box = arc.BoundingBox;
        Assert.Equal(1.0, box.Max.Y, 8);   // reaches the top (angle = pi/2)
        Assert.Equal(1.0, box.Max.X, 8);   // start point itself
        Assert.True(box.Min.X > -0.5);     // does NOT reach the left extremum at angle = pi
    }

    [Fact]
    public void TangentIsAUnitVectorPerpendicularToTheRadius()
    {
        var circle = new Circle2d(Point2.Origin, 5);
        double angle = 0.9;
        Point2 p = circle.Evaluate(angle);
        Vector2 tangent = circle.Tangent(angle);
        Assert.Equal(1.0, tangent.Length, 10);
        Assert.Equal(0, tangent.Dot(p.ToVector()), 8);
    }
}
