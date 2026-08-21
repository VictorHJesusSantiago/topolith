using Topolith.Geometry;
using Topolith.Meshing;
using Topolith.Modeling.Primitives;
using Topolith.Topology;

namespace Topolith.Modeling.Tests;

public class PrimitiveTests
{
    [Fact]
    public void BoxIsWatertightAndHasTheExpectedVolume()
    {
        Solid box = PrimitiveSolids.Box(2, 3, 4);
        Assert.True(box.IsValid);

        Mesh mesh = FaceTessellator.TessellateSolid(box);
        Assert.Equal(24.0, mesh.SignedVolume(), 6);
    }

    [Fact]
    public void BoxHasTheExpectedSurfaceArea()
    {
        Solid box = PrimitiveSolids.Box(2, 3, 4);
        Mesh mesh = FaceTessellator.TessellateSolid(box);
        double expected = 2 * (2 * 3 + 2 * 4 + 3 * 4);
        Assert.Equal(expected, mesh.SurfaceArea(), 6);
    }

    [Fact]
    public void CylinderIsWatertightAndHasTheExpectedVolume()
    {
        const double radius = 3, height = 5;
        Solid cylinder = PrimitiveSolids.Cylinder(radius, height);
        Assert.True(cylinder.IsValid);

        Mesh mesh = FaceTessellator.TessellateSolid(cylinder);
        double expected = Math.PI * radius * radius * height;
        Assert.InRange(mesh.SignedVolume(), expected * 0.98, expected * 1.02);
    }

    [Fact]
    public void SphereIsWatertightAndHasTheExpectedVolume()
    {
        const double radius = 4;
        Solid sphere = PrimitiveSolids.Sphere(radius);
        Assert.True(sphere.IsValid);

        Mesh mesh = FaceTessellator.TessellateSolid(sphere);
        double expected = 4.0 / 3.0 * Math.PI * radius * radius * radius;
        Assert.InRange(Math.Abs(mesh.SignedVolume()), expected * 0.95, expected * 1.05);
    }

    [Fact]
    public void ConeIsWatertightAndHasTheExpectedVolume()
    {
        const double baseRadius = 3, height = 6;
        Solid cone = PrimitiveSolids.Cone(baseRadius, height);
        Assert.True(cone.IsValid);

        Mesh mesh = FaceTessellator.TessellateSolid(cone);
        double expected = Math.PI * baseRadius * baseRadius * height / 3.0;
        Assert.InRange(Math.Abs(mesh.SignedVolume()), expected * 0.95, expected * 1.05);
    }

    [Fact]
    public void FrustumIsWatertightAndHasTheExpectedVolume()
    {
        const double baseRadius = 4, topRadius = 2, height = 5;
        Solid frustum = PrimitiveSolids.Cone(baseRadius, height, topRadius);
        Assert.True(frustum.IsValid);

        Mesh mesh = FaceTessellator.TessellateSolid(frustum);
        double expected = Math.PI * height / 3.0 * (baseRadius * baseRadius + baseRadius * topRadius + topRadius * topRadius);
        Assert.InRange(Math.Abs(mesh.SignedVolume()), expected * 0.95, expected * 1.05);
    }

    [Fact]
    public void EveryPrimitiveProducesAPositiveOutwardOrientedVolume()
    {
        // SignedVolume is positive exactly when every face's normal genuinely points outward --
        // this is the actual proof the Reversed flags chosen in Extrude/Revolve are correct, not
        // just "some" consistent orientation.
        Assert.True(FaceTessellator.TessellateSolid(PrimitiveSolids.Box(1, 1, 1)).SignedVolume() > 0);
        Assert.True(FaceTessellator.TessellateSolid(PrimitiveSolids.Cylinder(1, 1)).SignedVolume() > 0);
        Assert.True(FaceTessellator.TessellateSolid(PrimitiveSolids.Sphere(1)).SignedVolume() > 0);
        Assert.True(FaceTessellator.TessellateSolid(PrimitiveSolids.Cone(1, 1)).SignedVolume() > 0);
        Assert.True(FaceTessellator.TessellateSolid(PrimitiveSolids.Cone(2, 1, 1)).SignedVolume() > 0);
    }

    /// <summary>
    /// The same claim as <see cref="EveryPrimitiveProducesAPositiveOutwardOrientedVolume"/>, but
    /// with every primitive moved <em>off</em> the coordinate planes — which is the version that
    /// actually has teeth. A solid's volume computed by the divergence theorem is a sum of
    /// per-face terms proportional to that face's own distance from the world origin, so a face
    /// lying <em>in</em> a coordinate plane through the origin contributes exactly zero whichever
    /// way its normal points. Every primitive here sits its base on z = 0 by default, which meant
    /// a genuinely inward-facing bottom cap (a real bug that existed in
    /// <c>Meshing.PlanarFaceTessellator</c> — see <c>docs/ROADMAP.md</c>) passed every volume
    /// assertion in this file for free. Translating first removes that free pass.
    /// </summary>
    [Theory]
    [InlineData(0, 0, 7)]
    [InlineData(-5, 3, 11)]
    [InlineData(2.5, -0.25, -9)]
    public void EveryPrimitiveKeepsItsExactVolumeWhenMovedOffTheCoordinatePlanes(double x, double y, double z)
    {
        var at = new Point3(x, y, z);

        Assert.Equal(24.0, FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 3, 4, at)).SignedVolume(), 6);

        double cylinder = Math.PI * 3 * 3 * 5;
        Assert.InRange(FaceTessellator.TessellateSolid(PrimitiveSolids.Cylinder(3, 5, at)).SignedVolume(),
            cylinder * 0.98, cylinder * 1.02);

        double sphere = 4.0 / 3.0 * Math.PI * 2 * 2 * 2;
        Assert.InRange(FaceTessellator.TessellateSolid(PrimitiveSolids.Sphere(2, at)).SignedVolume(),
            sphere * 0.95, sphere * 1.05);

        double cone = Math.PI * 2 * 2 * 6 / 3.0;
        Assert.InRange(FaceTessellator.TessellateSolid(PrimitiveSolids.Cone(2, 6, origin: at)).SignedVolume(),
            cone * 0.95, cone * 1.05);

        double frustum = Math.PI * 6 / 3.0 * (3 * 3 + 3 * 1 + 1 * 1);
        Assert.InRange(FaceTessellator.TessellateSolid(PrimitiveSolids.Cone(3, 6, 1, at)).SignedVolume(),
            frustum * 0.95, frustum * 1.05);
    }
}
