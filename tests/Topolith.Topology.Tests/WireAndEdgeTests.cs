using Topolith.Geometry;
using Topolith.Geometry.Curves;

namespace Topolith.Topology.Tests;

public class WireAndEdgeTests
{
    [Fact]
    public void EdgeConstructionValidatesVertexPositionsMatchTheCurveEndpoints()
    {
        var a = new Vertex(new Point3(0, 0, 0));
        var b = new Vertex(new Point3(1, 0, 0));
        var wrongB = new Vertex(new Point3(99, 99, 99));

        _ = new Edge(new Line3d(a.Position, b.Position), a, b); // does not throw

        Assert.Throws<ArgumentException>(() => new Edge(new Line3d(a.Position, b.Position), a, wrongB));
    }

    [Fact]
    public void WireRejectsANonClosedSequenceOfEdges()
    {
        var a = new Vertex(new Point3(0, 0, 0));
        var b = new Vertex(new Point3(1, 0, 0));
        var c = new Vertex(new Point3(1, 1, 0));
        var d = new Vertex(new Point3(5, 5, 5)); // deliberately disconnected

        var ab = new Edge(new Line3d(a.Position, b.Position), a, b);
        var cd = new Edge(new Line3d(c.Position, d.Position), c, d);

        Assert.Throws<ArgumentException>(() => new Wire([new WireEdge(ab, false), new WireEdge(cd, false)]));
    }

    [Fact]
    public void WireAcceptsAProperlyClosedTriangle()
    {
        var a = new Vertex(new Point3(0, 0, 0));
        var b = new Vertex(new Point3(1, 0, 0));
        var c = new Vertex(new Point3(0, 1, 0));
        var ab = new Edge(new Line3d(a.Position, b.Position), a, b);
        var bc = new Edge(new Line3d(b.Position, c.Position), b, c);
        var ca = new Edge(new Line3d(c.Position, a.Position), c, a);

        var wire = new Wire([new WireEdge(ab, false), new WireEdge(bc, false), new WireEdge(ca, false)]);

        Assert.Equal(3, wire.Edges.Count);
    }

    [Fact]
    public void ReversedWireEdgeSwapsStartAndEnd()
    {
        var a = new Vertex(new Point3(0, 0, 0));
        var b = new Vertex(new Point3(1, 0, 0));
        var ab = new Edge(new Line3d(a.Position, b.Position), a, b);

        var forward = new WireEdge(ab, false);
        var reversed = new WireEdge(ab, true);

        Assert.Same(a, forward.StartVertex);
        Assert.Same(b, forward.EndVertex);
        Assert.Same(b, reversed.StartVertex);
        Assert.Same(a, reversed.EndVertex);
    }

    [Fact]
    public void ClosedCircleEdgeStillValidatesTheSeamVertexLiesOnTheCurve()
    {
        var circle = new Circle3d(Point3.Origin, Vector3.UnitZ, 1, Vector3.UnitX);
        var wrongVertex = new Vertex(new Point3(50, 50, 50));
        Assert.Throws<ArgumentException>(() => new Edge(circle, wrongVertex, wrongVertex));
    }

    [Fact]
    public void ClosedCircleEdgeCanUseTheSameVertexAsStartAndEnd()
    {
        var circle = new Circle3d(Point3.Origin, Vector3.UnitZ, 1, Vector3.UnitX);
        var v = new Vertex(circle.Evaluate(0)); // a genuine point on the circle, not an arbitrary one
        var edge = new Edge(circle, v, v);
        Assert.Same(edge.Start, edge.End);
        Assert.True(edge.IsClosed);
    }
}
