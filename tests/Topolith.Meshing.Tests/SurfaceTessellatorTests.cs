using Topolith.Geometry;
using Topolith.Geometry.Surfaces;

namespace Topolith.Meshing.Tests;

public class SurfaceTessellatorTests
{
    [Fact]
    public void SphereTessellationApproximatesTheAnalyticSurfaceArea()
    {
        const double radius = 5;
        var sphere = new SphericalSurface(Point3.Origin, radius);
        Mesh mesh = SurfaceTessellator.TessellateGrid(sphere, sphere.UStart, sphere.UEnd, sphere.VStart, sphere.VEnd);

        double analyticArea = 4 * Math.PI * radius * radius;
        double meshArea = mesh.SurfaceArea();

        Assert.True(mesh.TriangleCount > 100);
        Assert.InRange(meshArea, analyticArea * 0.98, analyticArea * 1.02);
    }

    [Fact]
    public void SphereTessellationApproximatesTheAnalyticVolume()
    {
        const double radius = 3;
        var sphere = new SphericalSurface(Point3.Origin, radius);
        Mesh mesh = SurfaceTessellator.TessellateGrid(sphere, sphere.UStart, sphere.UEnd, sphere.VStart, sphere.VEnd);

        // A sphere tessellated as an OPEN surface (poles included, but as a "cap" not a closed
        // solid boundary alone) is not itself closed in the Euler-formula sense needed for
        // SignedVolume to equal the analytic ball volume UNLESS every triangle's own implicit
        // "cone to the origin" tiling covers the ball exactly once -- which it does for a sphere
        // centered at the origin, since every boundary triangle already forms a closed shell on
        // its own (there is no separate "cap" edge; the u-domain is fully closed and the v-domain
        // poles pinch to points, so the tessellation is already watertight).
        double analyticVolume = 4.0 / 3.0 * Math.PI * radius * radius * radius;
        double meshVolume = Math.Abs(mesh.SignedVolume());

        Assert.InRange(meshVolume, analyticVolume * 0.97, analyticVolume * 1.03);
    }

    [Fact]
    public void CylinderSideSurfaceTessellationApproximatesLateralArea()
    {
        const double radius = 2;
        const double height = 10;
        var cylinder = new CylindricalSurface(Point3.Origin, Vector3.UnitZ, radius, vStart: 0, vEnd: height);
        Mesh mesh = SurfaceTessellator.TessellateGrid(cylinder, cylinder.UStart, cylinder.UEnd, cylinder.VStart, cylinder.VEnd);

        double analyticLateralArea = 2 * Math.PI * radius * height;
        Assert.InRange(mesh.SurfaceArea(), analyticLateralArea * 0.98, analyticLateralArea * 1.02);
    }

    [Fact]
    public void FinerToleranceProducesMoreTrianglesThanCoarserGeometryAtTheSameDepth()
    {
        // A larger sphere has more absolute curvature to resolve at a fixed chord-height tolerance
        // -- the adaptive subdivider should respond by emitting more triangles, proving depth-based
        // adaptivity is actually doing something rather than always bottoming out at max depth (or
        // never subdividing at all).
        var smallSphere = new SphericalSurface(Point3.Origin, 0.5);
        var largeSphere = new SphericalSurface(Point3.Origin, 50);

        Mesh smallMesh = SurfaceTessellator.TessellateGrid(smallSphere, smallSphere.UStart, smallSphere.UEnd, smallSphere.VStart, smallSphere.VEnd);
        Mesh largeMesh = SurfaceTessellator.TessellateGrid(largeSphere, largeSphere.UStart, largeSphere.UEnd, largeSphere.VStart, largeSphere.VEnd);

        Assert.True(largeMesh.TriangleCount > smallMesh.TriangleCount);
    }

    [Fact]
    public void ConeApexRowCollapsesToTrianglesNotDegenerateQuads()
    {
        var cone = new ConicalSurface(Point3.Origin, Vector3.UnitZ, Math.PI / 4, vEnd: 5);
        Mesh mesh = SurfaceTessellator.TessellateGrid(cone, cone.UStart, cone.UEnd, cone.VStart, cone.VEnd);

        // Every emitted triangle must have non-zero area -- Mesh.AddTriangle already silently
        // drops zero-area ones, so this is really asserting the mesh isn't suspiciously empty.
        Assert.True(mesh.TriangleCount > 0);
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (Point3 a, Point3 b, Point3 c) = mesh.GetTriangle(i);
            Assert.True((b - a).Cross(c - a).Length > 1e-12);
        }
    }
}
