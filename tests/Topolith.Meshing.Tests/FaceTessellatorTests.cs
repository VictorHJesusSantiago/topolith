using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Geometry.Surfaces;
using Topolith.Topology;

namespace Topolith.Meshing.Tests;

public class FaceTessellatorTests
{
    private static Face SquarePlanarFace(double side)
    {
        var a = new Vertex(new Point3(0, 0, 0));
        var b = new Vertex(new Point3(side, 0, 0));
        var c = new Vertex(new Point3(side, side, 0));
        var d = new Vertex(new Point3(0, side, 0));

        Edge Make(Vertex from, Vertex to) => new(new Line3d(from.Position, to.Position), from, to);
        Edge ab = Make(a, b), bc = Make(b, c), cd = Make(c, d), da = Make(d, a);

        var wire = new Wire([new WireEdge(ab, false), new WireEdge(bc, false), new WireEdge(cd, false), new WireEdge(da, false)]);
        var surface = new PlaneSurface(new Plane(a.Position, Vector3.UnitZ, Vector3.UnitX));
        return new Face(surface, wire);
    }

    [Fact]
    public void PlanarSquareFaceTessellatesToItsExactArea()
    {
        Face face = SquarePlanarFace(4);
        Mesh mesh = FaceTessellator.Tessellate(face);
        Assert.Equal(16.0, mesh.SurfaceArea(), 8);
    }

    [Fact]
    public void ReversedFaceFlipsTheEmittedTriangleWinding()
    {
        Face normalFace = SquarePlanarFace(2);
        var reversedFace = new Face(normalFace.Surface, normalFace.OuterLoop, reversed: true);

        Mesh normalMesh = FaceTessellator.Tessellate(normalFace);
        Mesh reversedMesh = FaceTessellator.Tessellate(reversedFace);

        Assert.True(normalMesh.FaceNormal(0).EqualsApprox(-reversedMesh.FaceNormal(0)));
    }

    [Fact]
    public void CylindricalFaceTessellatesToItsLateralArea()
    {
        const double radius = 3;
        const double height = 8;
        var vBottom = new Vertex(new Point3(radius, 0, 0));
        var vTop = new Vertex(new Point3(radius, 0, height));
        var bottomCircle = new Edge(new Circle3d(Point3.Origin, Vector3.UnitZ, radius, Vector3.UnitX), vBottom, vBottom);
        var topCircle = new Edge(new Circle3d(new Point3(0, 0, height), Vector3.UnitZ, radius, Vector3.UnitX), vTop, vTop);
        var seam = new Edge(new Line3d(vBottom.Position, vTop.Position), vBottom, vTop);

        var wire = new Wire([
            new WireEdge(bottomCircle, false),
            new WireEdge(seam, false),
            new WireEdge(topCircle, true),
            new WireEdge(seam, true),
        ]);
        var surface = new CylindricalSurface(Point3.Origin, Vector3.UnitZ, radius, Vector3.UnitX, vStart: 0, vEnd: height);
        var face = new Face(surface, wire);

        Mesh mesh = FaceTessellator.Tessellate(face);
        double analyticLateralArea = 2 * Math.PI * radius * height;
        Assert.InRange(mesh.SurfaceArea(), analyticLateralArea * 0.98, analyticLateralArea * 1.02);
    }

    [Fact]
    public void TessellateSolidCombinesEveryFaceOfATetrahedron()
    {
        var solid = new Solid(new Shell(BuildTetrahedronFaces()));
        Mesh mesh = FaceTessellator.TessellateSolid(solid);

        Assert.Equal(4, mesh.TriangleCount);
        Assert.True(Math.Abs(mesh.SignedVolume()) > 0);
    }

    private static Face[] BuildTetrahedronFaces()
    {
        var a = new Vertex(new Point3(0, 0, 0));
        var b = new Vertex(new Point3(1, 0, 0));
        var c = new Vertex(new Point3(0, 1, 0));
        var d = new Vertex(new Point3(0, 0, 1));

        Edge MakeEdge(Vertex from, Vertex to) => new(new Line3d(from.Position, to.Position), from, to);
        Edge ab = MakeEdge(a, b), bc = MakeEdge(b, c), ca = MakeEdge(c, a);
        Edge ad = MakeEdge(a, d), db = MakeEdge(d, b), cd = MakeEdge(c, d);

        Face TriFace(Point3 p0, Point3 p1, Point3 p2, params WireEdge[] edges)
        {
            var normal = (p1 - p0).Cross(p2 - p0).Normalized();
            var surface = new PlaneSurface(new Plane(p0, normal, p1 - p0));
            return new Face(surface, new Wire(edges));
        }

        return [
            TriFace(a.Position, b.Position, c.Position, new WireEdge(ab, false), new WireEdge(bc, false), new WireEdge(ca, false)),
            TriFace(a.Position, d.Position, b.Position, new WireEdge(ad, false), new WireEdge(db, false), new WireEdge(ab, true)),
            TriFace(a.Position, c.Position, d.Position, new WireEdge(ca, true), new WireEdge(cd, false), new WireEdge(ad, true)),
            TriFace(b.Position, d.Position, c.Position, new WireEdge(db, true), new WireEdge(cd, true), new WireEdge(bc, true)),
        ];
    }
}
