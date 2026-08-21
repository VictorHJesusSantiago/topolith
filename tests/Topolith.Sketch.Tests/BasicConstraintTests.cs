using Topolith.Sketch.Constraints;
using Topolith.Sketch.Solving;

namespace Topolith.Sketch.Tests;

public class BasicConstraintTests
{
    [Fact]
    public void DistanceConstraintPullsAFreePointToTheRequestedDistance()
    {
        var doc = new SketchDocument();
        SketchPoint origin = doc.AddPoint(0, 0, isFixed: true);
        SketchPoint free = doc.AddPoint(1, 1); // arbitrary starting guess
        doc.AddConstraint(new DistanceConstraint(origin, free, 10));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(10.0, origin.ToPoint2().DistanceTo(free.ToPoint2()), 6);
    }

    [Fact]
    public void CoincidentConstraintMergesTwoIndependentlyCreatedPoints()
    {
        var doc = new SketchDocument();
        SketchPoint a = doc.AddPoint(0, 0, isFixed: true);
        SketchPoint b = doc.AddPoint(5, 5); // should be pulled onto `a`
        doc.AddConstraint(new CoincidentConstraint(a, b));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.True(a.ToPoint2().EqualsApprox(b.ToPoint2(), 1e-6));
    }

    [Fact]
    public void HorizontalConstraintLevelsALine()
    {
        var doc = new SketchDocument();
        SketchLine line = doc.AddLine(0, 0, 5, 3);
        line.Start.IsFixed = true;
        doc.AddConstraint(new HorizontalConstraint(line));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(line.Start.Y, line.End.Y, 6);
    }

    [Fact]
    public void VerticalConstraintAlignsALine()
    {
        var doc = new SketchDocument();
        SketchLine line = doc.AddLine(0, 0, 4, 9);
        line.Start.IsFixed = true;
        doc.AddConstraint(new VerticalConstraint(line));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(line.Start.X, line.End.X, 6);
    }

    [Fact]
    public void ParallelConstraintAlignsTwoLinesDirections()
    {
        var doc = new SketchDocument();
        SketchLine a = doc.AddLine(0, 0, 10, 0);
        a.Start.IsFixed = true;
        a.End.IsFixed = true;
        SketchLine b = doc.AddLine(0, 5, 3, 9); // not parallel to `a` yet
        b.Start.IsFixed = true;
        doc.AddConstraint(new ParallelConstraint(a, b));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(0, a.Direction.Cross(b.Direction), 6);
    }

    [Fact]
    public void PerpendicularConstraintMakesTwoLinesOrthogonal()
    {
        var doc = new SketchDocument();
        SketchLine a = doc.AddLine(0, 0, 10, 0);
        a.Start.IsFixed = true;
        a.End.IsFixed = true;
        SketchLine b = doc.AddLine(0, 0, 3, 4);
        b.Start.IsFixed = true;
        doc.AddConstraint(new PerpendicularConstraint(a, b));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(0, a.Direction.Dot(b.Direction), 6);
    }

    [Fact]
    public void AngleConstraintSetsASpecificAngleBetweenLines()
    {
        var doc = new SketchDocument();
        SketchLine a = doc.AddLine(0, 0, 10, 0);
        a.Start.IsFixed = true;
        a.End.IsFixed = true;
        SketchLine b = doc.AddLine(0, 0, 5, 1);
        b.Start.IsFixed = true;
        double targetAngle = Math.PI / 3; // 60 degrees
        doc.AddConstraint(new AngleConstraint(a, b, targetAngle));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(targetAngle, a.Direction.AngleTo(b.Direction), 6);
    }

    [Fact]
    public void EqualLengthConstraintMakesTwoLinesTheSameLength()
    {
        var doc = new SketchDocument();
        SketchLine a = doc.AddLine(0, 0, 5, 0);
        a.Start.IsFixed = true;
        a.End.IsFixed = true;
        SketchLine b = doc.AddLine(0, 10, 1, 10); // starts much shorter
        b.Start.IsFixed = true;
        doc.AddConstraint(new HorizontalConstraint(b));
        doc.AddConstraint(new EqualLengthConstraint(a, b));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(a.Length, b.Length, 5);
    }

    [Fact]
    public void MidpointConstraintCentersAPointOnALine()
    {
        var doc = new SketchDocument();
        SketchLine line = doc.AddLine(0, 0, 10, 0);
        line.Start.IsFixed = true;
        line.End.IsFixed = true;
        SketchPoint mid = doc.AddPoint(1, 1);
        doc.AddConstraint(new MidpointConstraint(mid, line));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.True(mid.ToPoint2().EqualsApprox(new Geometry.Point2(5, 0), 1e-5));
    }
}
