using Topolith.Geometry;

namespace Topolith.Meshing.Tests;

public class MeshTests
{
    /// <summary>Builds a unit cube [0,1]^3 as 12 triangles, all wound so their normals point
    /// outward -- by hand, with no B-rep/tessellator involved, to give <see cref="Mesh"/>'s own
    /// volume/area math an independently-known-correct fixture.</summary>
    private static Mesh UnitCube()
    {
        var mesh = new Mesh();
        Point3 p000 = new(0, 0, 0), p100 = new(1, 0, 0), p110 = new(1, 1, 0), p010 = new(0, 1, 0);
        Point3 p001 = new(0, 0, 1), p101 = new(1, 0, 1), p111 = new(1, 1, 1), p011 = new(0, 1, 1);

        void Quad(Point3 a, Point3 b, Point3 c, Point3 d)
        {
            mesh.AddTriangle(a, b, c);
            mesh.AddTriangle(a, c, d);
        }

        Quad(p000, p010, p110, p100); // bottom, normal -Z
        Quad(p001, p101, p111, p011); // top, normal +Z
        Quad(p000, p100, p101, p001); // front, normal -Y
        Quad(p010, p011, p111, p110); // back, normal +Y
        Quad(p000, p001, p011, p010); // left, normal -X
        Quad(p100, p110, p111, p101); // right, normal +X
        return mesh;
    }

    [Fact]
    public void UnitCubeHasVolumeOne()
    {
        Mesh cube = UnitCube();
        Assert.Equal(1.0, Math.Abs(cube.SignedVolume()), 10);
    }

    [Fact]
    public void UnitCubeHasSurfaceAreaSix()
    {
        Mesh cube = UnitCube();
        Assert.Equal(6.0, cube.SurfaceArea(), 10);
    }

    [Fact]
    public void UnitCubeHasTwelveTriangles()
    {
        Assert.Equal(12, UnitCube().TriangleCount);
    }

    [Fact]
    public void BoundingBoxMatchesTheCubeExtents()
    {
        Box3 box = UnitCube().BoundingBox();
        Assert.True(box.Min.EqualsApprox(Point3.Origin));
        Assert.True(box.Max.EqualsApprox(new Point3(1, 1, 1)));
    }

    [Fact]
    public void AppendMergesTrianglesWithoutCorruptingIndices()
    {
        var a = new Mesh();
        a.AddTriangle(new Point3(0, 0, 0), new Point3(1, 0, 0), new Point3(0, 1, 0));
        var b = new Mesh();
        b.AddTriangle(new Point3(10, 0, 0), new Point3(11, 0, 0), new Point3(10, 1, 0));

        a.Append(b);

        Assert.Equal(2, a.TriangleCount);
        Assert.Equal(6, a.Vertices.Count);
        (Point3 x, Point3 y, Point3 z) = a.GetTriangle(1);
        Assert.True(x.EqualsApprox(new Point3(10, 0, 0)));
        Assert.True(y.EqualsApprox(new Point3(11, 0, 0)));
        Assert.True(z.EqualsApprox(new Point3(10, 1, 0)));
    }

    [Fact]
    public void ZeroAreaTriangleIsSilentlyDropped()
    {
        var mesh = new Mesh();
        mesh.AddTriangle(new Point3(0, 0, 0), new Point3(1, 0, 0), new Point3(2, 0, 0)); // collinear
        Assert.Equal(0, mesh.TriangleCount);
    }

    [Fact]
    public void FaceNormalPointsInTheRightHandedWindingDirection()
    {
        var mesh = new Mesh();
        mesh.AddTriangle(new Point3(0, 0, 0), new Point3(1, 0, 0), new Point3(0, 1, 0));
        Assert.True(mesh.FaceNormal(0).EqualsApprox(Vector3.UnitZ));
    }
}
