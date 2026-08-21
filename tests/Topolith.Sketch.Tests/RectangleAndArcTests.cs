using Topolith.Sketch.Constraints;
using Topolith.Sketch.Solving;

namespace Topolith.Sketch.Tests;

public class RectangleAndArcTests
{
    /// <summary>Builds a loose, un-rectangular quadrilateral (four independent corner points, no
    /// shared vertices between edges) and constrains it into an exact 10x6 rectangle purely
    /// through Coincident + Horizontal/Vertical + Distance constraints -- the realistic "sketch a
    /// rough rectangle, then dimension it" workflow.</summary>
    [Fact]
    public void FourConstrainedLinesFormAnExactRectangle()
    {
        var doc = new SketchDocument();

        SketchLine bottom = doc.AddLine(0.2, -0.3, 9.4, 0.4);
        SketchLine right = doc.AddLine(9.6, 0.1, 10.1, 5.8);
        SketchLine top = doc.AddLine(9.9, 6.2, 0.4, 5.6);
        SketchLine left = doc.AddLine(-0.3, 5.9, 0.1, -0.2);

        bottom.Start.IsFixed = true; // pin one corner so the rectangle has a fixed position

        doc.AddConstraint(new CoincidentConstraint(bottom.End, right.Start));
        doc.AddConstraint(new CoincidentConstraint(right.End, top.Start));
        doc.AddConstraint(new CoincidentConstraint(top.End, left.Start));
        doc.AddConstraint(new CoincidentConstraint(left.End, bottom.Start));

        doc.AddConstraint(new HorizontalConstraint(bottom));
        doc.AddConstraint(new HorizontalConstraint(top));
        doc.AddConstraint(new VerticalConstraint(left));
        doc.AddConstraint(new VerticalConstraint(right));

        doc.AddConstraint(new DistanceConstraint(bottom.Start, bottom.End, 10));
        doc.AddConstraint(new DistanceConstraint(left.Start, left.End, 6));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(0, result.DegreesOfFreedom); // exactly constrained: 8 point unknowns, 8 equations
        Assert.Equal(10.0, bottom.Length, 5);
        Assert.Equal(6.0, left.Length, 5);
        Assert.Equal(10.0, top.Length, 5);
        Assert.Equal(6.0, right.Length, 5);
        // A true rectangle: adjacent sides perpendicular.
        Assert.Equal(0, bottom.Direction.Dot(left.Direction), 4);
    }

    [Fact]
    public void ArcImplicitConstraintsKeepStartAndEndAtTheSpecifiedRadius()
    {
        var doc = new SketchDocument();
        SketchPoint center = doc.AddPoint(0, 0, isFixed: true);
        SketchPoint start = doc.AddPoint(3, 0.5); // not exactly on a radius-3 circle yet
        SketchPoint end = doc.AddPoint(-0.5, 3);
        SketchArc arc = doc.AddArc(center, 3, start, end);
        doc.AddConstraint(new RadiusConstraint(arc, 3)); // pin the radius -- otherwise it's a free unknown too

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(3.0, center.ToPoint2().DistanceTo(start.ToPoint2()), 5);
        Assert.Equal(3.0, center.ToPoint2().DistanceTo(end.ToPoint2()), 5);
    }

    [Fact]
    public void RadiusConstraintChangesAnArcsRadiusAndItsEndpointsFollow()
    {
        var doc = new SketchDocument();
        SketchPoint center = doc.AddPoint(0, 0, isFixed: true);
        SketchPoint start = doc.AddPoint(2, 0);
        SketchPoint end = doc.AddPoint(0, 2);
        SketchArc arc = doc.AddArc(center, 2, start, end);
        doc.AddConstraint(new RadiusConstraint(arc, 7));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(7.0, arc.Radius, 5);
        Assert.Equal(7.0, center.ToPoint2().DistanceTo(start.ToPoint2()), 4);
        Assert.Equal(7.0, center.ToPoint2().DistanceTo(end.ToPoint2()), 4);
    }

    [Fact]
    public void EqualRadiusConstraintMatchesTwoCircles()
    {
        var doc = new SketchDocument();
        SketchCircle a = doc.AddCircle(0, 0, 5);
        a.Center.IsFixed = true;
        SketchCircle b = doc.AddCircle(20, 0, 1); // very different radius
        b.Center.IsFixed = true;
        doc.AddConstraint(new EqualRadiusConstraint(a, b));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(a.Radius, b.Radius, 5);
    }

    [Fact]
    public void SymmetricConstraintMirrorsTwoPointsAcrossAnAxis()
    {
        var doc = new SketchDocument();
        SketchLine axis = doc.AddLine(0, 0, 0, 10); // the Y axis
        axis.Start.IsFixed = true;
        axis.End.IsFixed = true;
        SketchPoint a = doc.AddPoint(3, 2);
        SketchPoint b = doc.AddPoint(1, 8); // not yet a's mirror image
        doc.AddConstraint(new SymmetricConstraint(a, b, axis));
        // Pin `a` so the pair has one concrete, checkable solution rather than sliding freely.
        a.IsFixed = true;

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(-a.X, b.X, 5);
        Assert.Equal(a.Y, b.Y, 5);
    }

    [Fact]
    public void UnderConstrainedSketchReportsPositiveDegreesOfFreedom()
    {
        var doc = new SketchDocument();
        SketchPoint p1 = doc.AddPoint(0, 0, isFixed: true);
        SketchPoint p2 = doc.AddPoint(5, 5);
        doc.AddConstraint(new HorizontalConstraint(doc.AddLine(p1, p2))); // only 1 equation for 2 unknowns

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.DegreesOfFreedom > 0);
    }
}
