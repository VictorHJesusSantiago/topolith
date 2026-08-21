using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Geometry.Surfaces;

namespace Topolith.Topology.Tests;

/// <summary>Hand-built tetrahedron (no <c>Modeling</c> layer involved) used to exercise pure B-rep
/// connectivity: 4 vertices, 6 shared edges, 4 triangular faces, each undirected edge traversed by
/// exactly two faces in opposite directions -- the textbook-minimal example of a consistently
/// oriented, watertight 2-manifold shell.</summary>
internal static class TetrahedronFixture
{
    public static Face[] BuildFaces()
    {
        var a = new Vertex(new Point3(0, 0, 0));
        var b = new Vertex(new Point3(1, 0, 0));
        var c = new Vertex(new Point3(0, 1, 0));
        var d = new Vertex(new Point3(0, 0, 1));

        Edge MakeEdge(Vertex from, Vertex to) => new(new Line3d(from.Position, to.Position), from, to);

        Edge ab = MakeEdge(a, b);
        Edge bc = MakeEdge(b, c);
        Edge ca = MakeEdge(c, a);
        Edge ad = MakeEdge(a, d);
        Edge db = MakeEdge(d, b);
        Edge cd = MakeEdge(c, d);

        Face TriFace(Point3 p0, Point3 p1, Point3 p2, params WireEdge[] edges)
        {
            var normal = (p1 - p0).Cross(p2 - p0).Normalized();
            var surface = new PlaneSurface(new Plane(p0, normal, p1 - p0));
            return new Face(surface, new Wire(edges));
        }

        Face f1 = TriFace(a.Position, b.Position, c.Position,
            new WireEdge(ab, false), new WireEdge(bc, false), new WireEdge(ca, false));
        Face f2 = TriFace(a.Position, d.Position, b.Position,
            new WireEdge(ad, false), new WireEdge(db, false), new WireEdge(ab, true));
        Face f3 = TriFace(a.Position, c.Position, d.Position,
            new WireEdge(ca, true), new WireEdge(cd, false), new WireEdge(ad, true));
        Face f4 = TriFace(b.Position, d.Position, c.Position,
            new WireEdge(db, true), new WireEdge(cd, true), new WireEdge(bc, true));

        return [f1, f2, f3, f4];
    }
}
