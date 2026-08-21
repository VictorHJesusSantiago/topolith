using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Meshing;
using Topolith.Modeling.Features;
using Topolith.Sketch;
using Topolith.Sketch.Constraints;
using Topolith.Sketch.Solving;
using Topolith.Topology;

namespace Topolith.Modeling.Tests;

/// <summary>
/// The project's defining end-to-end claim — "parametric CAD" — exercised as one pipeline rather
/// than as separately-tested halves: build a deliberately <em>sloppy</em> sketch (no vertex is
/// where it should be), drive it to an exact shape with <c>Sketch.Constraints</c>, snapshot the
/// solved result through <c>SketchConversion</c>, extrude it, and check the resulting B-rep is
/// watertight and has the volume the <em>constraints</em> asked for — never the volume the
/// sloppy input coordinates would have produced. Every other test in this repo covers one layer;
/// these cover the seams between all of them, including <c>SketchConversion</c> itself, which
/// nothing else calls.
/// </summary>
public class SketchToSolidPipelineTests
{
    [Fact]
    public void ConstrainedRectangleSketchExtrudesIntoAWatertightBoxOfTheConstrainedSize()
    {
        var doc = new SketchDocument();
        SketchLine bottom = doc.AddLine(0.2, -0.3, 9.4, 0.4);
        SketchLine right = doc.AddLine(9.6, 0.1, 10.1, 5.8);
        SketchLine top = doc.AddLine(9.9, 6.2, 0.4, 5.6);
        SketchLine left = doc.AddLine(-0.3, 5.9, 0.1, -0.2);
        bottom.Start.IsFixed = true;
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

        var curves = new List<ICurve2d>
        {
            bottom.ToLine2d(), right.ToLine2d(), top.ToLine2d(), left.ToLine2d(),
        };
        Profile2d profile = Profile2d.FromClosedLoop(curves);
        Solid solid = Extrude.Run(profile, Plane.XY, 4);

        Assert.True(solid.IsValid);
        Mesh mesh = FaceTessellator.TessellateSolid(solid);
        Assert.Equal(10 * 6 * 4, Math.Abs(mesh.SignedVolume()), 3);
    }

    [Fact]
    public void ConstrainedCircleSketchExtrudesIntoACylinderOfTheConstrainedRadius()
    {
        var doc = new SketchDocument();
        SketchCircle circle = doc.AddCircle(1.3, -0.7, 0.9);
        circle.Center.IsFixed = true;
        doc.AddConstraint(new RadiusConstraint(circle, 3));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);
        Assert.True(result.Converged);
        Assert.Equal(3, circle.Radius, 6);

        Solid solid = Extrude.Run(Profile2d.FromCircle(circle.ToCircle2d()), Plane.XY, 5);

        Assert.True(solid.IsValid);
        Mesh mesh = FaceTessellator.TessellateSolid(solid);
        // Tessellation inscribes the true circle, so the faceted volume sits slightly under the
        // analytic one -- 0.5% is comfortably inside Tolerance.MeshChordHeight's own error budget.
        double expected = Math.PI * 3 * 3 * 5;
        Assert.InRange(Math.Abs(mesh.SignedVolume()), expected * 0.995, expected);
    }

    [Fact]
    public void ConstrainedArcAndLinesSketchExtrudesIntoAQuarterPieOfTheConstrainedRadius()
    {
        var doc = new SketchDocument();
        SketchPoint center = doc.AddPoint(0, 0);
        SketchPoint start = doc.AddPoint(3.7, 0.2);
        SketchPoint end = doc.AddPoint(0.3, 3.6);
        SketchArc arc = doc.AddArc(center, 3.8, start, end);
        SketchLine fromEnd = doc.AddLine(0.3, 3.6, 0, 0);
        SketchLine toStart = doc.AddLine(0, 0, 3.7, 0.2);
        center.IsFixed = true;

        doc.AddConstraint(new CoincidentConstraint(fromEnd.Start, end));
        doc.AddConstraint(new CoincidentConstraint(fromEnd.End, center));
        doc.AddConstraint(new CoincidentConstraint(toStart.Start, center));
        doc.AddConstraint(new CoincidentConstraint(toStart.End, start));
        doc.AddConstraint(new HorizontalConstraint(toStart));
        doc.AddConstraint(new VerticalConstraint(fromEnd));
        doc.AddConstraint(new RadiusConstraint(arc, 4));

        SolveResult result = NewtonRaphsonSolver.Solve(doc);
        Assert.True(result.Converged);

        // The arc's two implicit PointDistanceEqualsRadius constraints, plus the horizontal and
        // vertical legs, force exactly a quarter turn -- nothing above said "90 degrees".
        Arc2d solvedArc = arc.ToArc2d();
        Assert.Equal(Math.PI / 2, solvedArc.EndAngle - solvedArc.StartAngle, 5);

        var profile = Profile2d.FromClosedLoop([solvedArc, fromEnd.ToLine2d(), toStart.ToLine2d()]);
        Solid solid = Extrude.Run(profile, Plane.XY, 2);

        Assert.True(solid.IsValid);
        Mesh mesh = FaceTessellator.TessellateSolid(solid);
        double expected = 0.25 * Math.PI * 4 * 4 * 2;
        Assert.InRange(Math.Abs(mesh.SignedVolume()), expected * 0.99, expected * 1.01);
    }
}
