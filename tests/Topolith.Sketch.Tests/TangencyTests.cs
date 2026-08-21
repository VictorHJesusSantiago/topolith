using Topolith.Sketch.Constraints;
using Topolith.Sketch.Solving;

namespace Topolith.Sketch.Tests;

public class TangencyTests
{
    [Fact]
    public void LineBecomesTangentToACircle()
    {
        var doc = new SketchDocument();
        SketchCircle circle = doc.AddCircle(0, 0, 5);
        circle.Center.IsFixed = true;
        doc.AddConstraint(new RadiusConstraint(circle, 5)); // pin the radius -- otherwise it's a free unknown too
        // A horizontal line sitting well inside the circle -- must move up to become tangent.
        SketchLine line = doc.AddLine(-10, 1, 10, 1);
        doc.AddConstraint(new HorizontalConstraint(line));
        doc.AddConstraint(new TangentLineCircleConstraint(line, circle));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        double distanceFromCenter = Math.Abs(line.Start.Y); // horizontal line -> perpendicular distance is just |y|
        Assert.Equal(5.0, distanceFromCenter, 4);
    }

    [Fact]
    public void TwoCirclesBecomeExternallyTangent()
    {
        var doc = new SketchDocument();
        SketchCircle a = doc.AddCircle(0, 0, 3);
        a.Center.IsFixed = true;
        SketchCircle b = doc.AddCircle(4, 0, 2); // overlapping, not yet tangent
        b.Center.IsFixed = true;
        doc.AddConstraint(new TangentCircleCircleConstraint(a, b));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(a.Radius + b.Radius, a.Center.ToPoint2().DistanceTo(b.Center.ToPoint2()), 4);
    }

    [Fact]
    public void TwoCirclesBecomeInternallyTangent()
    {
        var doc = new SketchDocument();
        SketchCircle outer = doc.AddCircle(0, 0, 10);
        outer.Center.IsFixed = true;
        SketchCircle inner = doc.AddCircle(3, 0, 4); // radius fixed, center free to move into tangency
        inner.Center.IsFixed = false;
        doc.AddConstraint(new RadiusConstraint(inner, 4));
        doc.AddConstraint(new TangentCircleCircleConstraint(outer, inner, @internal: true));
        // Pin the inner circle to lie along the +X axis so there's one definite solution to check.
        doc.AddConstraint(new HorizontalConstraint(doc.AddLine(outer.Center, inner.Center)));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        double centerDistance = outer.Center.ToPoint2().DistanceTo(inner.Center.ToPoint2());
        Assert.Equal(Math.Abs(outer.Radius - inner.Radius), centerDistance, 4);
    }

    [Fact]
    public void PointOnCircleConstraintPullsAPointToTheCircumference()
    {
        var doc = new SketchDocument();
        SketchCircle circle = doc.AddCircle(0, 0, 4);
        circle.Center.IsFixed = true;
        doc.AddConstraint(new RadiusConstraint(circle, 4)); // pin the radius -- otherwise it's a free unknown too
        SketchPoint p = doc.AddPoint(1, 1); // inside the circle
        doc.AddConstraint(new PointOnCircleConstraint(p, circle));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(4.0, p.ToPoint2().DistanceTo(circle.Center.ToPoint2()), 5);
    }

    [Fact]
    public void PointOnLineConstraintPullsAPointOntoTheLinesExtension()
    {
        var doc = new SketchDocument();
        SketchLine line = doc.AddLine(0, 0, 10, 0);
        line.Start.IsFixed = true;
        line.End.IsFixed = true;
        SketchPoint p = doc.AddPoint(15, 3); // off the line, and past its end -- extension still counts
        doc.AddConstraint(new PointOnLineConstraint(p, line));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);

        Assert.True(result.Converged);
        Assert.Equal(0, p.Y, 5);
    }
}
