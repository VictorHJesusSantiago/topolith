using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Meshing;

namespace Topolith.Io.Dxf.Tests;

public class DxfRoundTripTests
{
    [Fact]
    public void SketchRoundTripPreservesLinesCirclesAndArcs()
    {
        var curves = new List<ICurve2d>
        {
            new Line2d(new Point2(0, 0), new Point2(10, 0)),
            new Circle2d(new Point2(5, 5), 3),
            new Arc2d(new Point2(-5, -5), 2, 0, Math.PI),
        };

        using var stream = new StringWriter();
        DxfWriter.WriteSketch(curves, stream);

        using var reader = new StringReader(stream.ToString());
        DxfReader.ParsedSketch parsed = DxfReader.ReadSketch(reader);

        Assert.Single(parsed.Lines);
        Assert.Single(parsed.Circles);
        Assert.Single(parsed.Arcs);

        Assert.True(parsed.Lines[0].Start.EqualsApprox(new Point3(0, 0, 0)));
        Assert.True(parsed.Lines[0].End.EqualsApprox(new Point3(10, 0, 0)));

        Assert.True(parsed.Circles[0].Center.EqualsApprox(new Point3(5, 5, 0)));
        Assert.Equal(3.0, parsed.Circles[0].Radius, 6);

        Assert.True(parsed.Arcs[0].Center.EqualsApprox(new Point3(-5, -5, 0)));
        Assert.Equal(2.0, parsed.Arcs[0].Radius, 6);
        Assert.Equal(0.0, parsed.Arcs[0].StartDegrees, 4);
        Assert.Equal(180.0, parsed.Arcs[0].EndDegrees, 4);
    }

    [Fact]
    public void MeshRoundTripPreservesEveryTriangle()
    {
        var mesh = new Mesh();
        mesh.AddTriangle(new Point3(0, 0, 0), new Point3(1, 0, 0), new Point3(0, 1, 0));
        mesh.AddTriangle(new Point3(0, 0, 5), new Point3(1, 0, 5), new Point3(0, 1, 5));

        using var stream = new StringWriter();
        DxfWriter.WriteMesh(mesh, stream);

        using var reader = new StringReader(stream.ToString());
        Mesh roundTripped = DxfReader.ReadMesh(reader);

        Assert.Equal(mesh.TriangleCount, roundTripped.TriangleCount);
        Assert.Equal(mesh.SurfaceArea(), roundTripped.SurfaceArea(), 6);
    }

    [Fact]
    public void WrittenFileHasWellFormedSectionMarkers()
    {
        using var stream = new StringWriter();
        DxfWriter.WriteSketch([new Line2d(new Point2(0, 0), new Point2(1, 1))], stream);
        string text = stream.ToString();

        Assert.Contains("SECTION", text);
        Assert.Contains("ENTITIES", text);
        Assert.Contains("LINE", text);
        Assert.Contains("ENDSEC", text);
        Assert.Contains("EOF", text);
    }

    [Fact]
    public void UnsupportedCurveTypeThrowsRatherThanSilentlyDroppingGeometry()
    {
        var fakeCurve = new UnsupportedCurve();
        using var stream = new StringWriter();
        Assert.Throws<NotSupportedException>(() => DxfWriter.WriteSketch([fakeCurve], stream));
    }

    private sealed class UnsupportedCurve : ICurve2d
    {
        public double ParamStart => 0;
        public double ParamEnd => 1;
        public bool IsClosed => false;
        public double Length => 1;
        public Box2 BoundingBox => new(Point2.Origin, Point2.Origin);
        public Point2 Evaluate(double t) => Point2.Origin;
        public Vector2 Tangent(double t) => Vector2.UnitX;
        public double SignedDistanceTo(Point2 point) => 0;
    }
}
