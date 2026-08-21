using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Meshing;
using Topolith.Modeling.Features;
using Topolith.Modeling.Primitives;
using Topolith.Topology;

namespace Topolith.Modeling.Tests;

/// <summary>
/// Covers the two B-rep constructs that describe absence of material — a face's inner loop (a
/// through-hole) and a solid's inner shell (a sealed void) — end to end, from the modeling API
/// that builds them through to the mass properties that only come out right if every orientation
/// involved is correct.
///
/// <para>Both constructs existed in <c>Topolith.Topology</c> and were read by the tessellator and
/// the STEP writer long before anything produced one, which is precisely why they are tested here
/// so directly: an unreachable code path cannot fail a test, so it also cannot be trusted. Volume
/// is the assertion that matters throughout — a hole or void whose boundary is oriented backward
/// still yields a watertight shell and a plausible triangle count, and shows up only as a volume
/// with the wrong sign or magnitude.</para>
/// </summary>
public class HoleAndVoidTests
{
    private static Profile2d Rectangle(double width, double height) => Profile2d.FromClosedLoop([
        new Line2d(new Point2(0, 0), new Point2(width, 0)),
        new Line2d(new Point2(width, 0), new Point2(width, height)),
        new Line2d(new Point2(width, height), new Point2(0, height)),
        new Line2d(new Point2(0, height), new Point2(0, 0)),
    ]);

    [Fact]
    public void APlateWithARoundHoleIsWatertightAndMissesExactlyTheHolesVolume()
    {
        Profile2d plate = Rectangle(10, 8);
        var hole = Profile2d.FromCircle(new Circle2d(new Point2(5, 4), 2));

        Solid solid = Extrude.Run(plate, [hole], Plane.XY, 2);
        Assert.True(solid.IsValid);

        Assert.Contains(solid.Faces, f => f.InnerLoops.Count == 1);

        Mesh mesh = FaceTessellator.TessellateSolid(solid);
        // The hole boundary tessellates as an inscribed polygon, so a shade too little material is
        // removed -- the error is one-sided and small, and asserting that direction is stronger
        // than a symmetric tolerance band would be.
        double exact = (10 * 8 - Math.PI * 4) * 2;
        Assert.InRange(mesh.SignedVolume(), exact, exact * 1.005);
    }

    [Fact]
    public void APlateWithARoundHoleHasBothCapsAndTheBoreInItsSurfaceArea()
    {
        Solid solid = Extrude.Run(Rectangle(10, 8), [Profile2d.FromCircle(new Circle2d(new Point2(5, 4), 2))],
            Plane.XY, 2);

        Mesh mesh = FaceTessellator.TessellateSolid(solid);
        // Two caps (each the rectangle minus the disc), the four outer walls, and the cylindrical
        // bore -- the bore is the term that only appears if the hole's side faces were built at all.
        double expected = 2 * (10 * 8 - Math.PI * 4) + 2 * (10 + 8) * 2 + 2 * Math.PI * 2 * 2;
        Assert.InRange(mesh.SurfaceArea(), expected * 0.995, expected * 1.005);
    }

    [Fact]
    public void AHolesWindingDoesNotMatterToTheCaller()
    {
        // Same hole, drawn the two possible ways round. Extrude derives each loop's traversal from
        // its own signed area, so both must produce the identical solid -- see Extrude's docs.
        var clockwise = Profile2d.FromClosedLoop([
            new Line2d(new Point2(4, 3), new Point2(4, 5)),
            new Line2d(new Point2(4, 5), new Point2(6, 5)),
            new Line2d(new Point2(6, 5), new Point2(6, 3)),
            new Line2d(new Point2(6, 3), new Point2(4, 3)),
        ]);
        var counterClockwise = Profile2d.FromClosedLoop([
            new Line2d(new Point2(4, 3), new Point2(6, 3)),
            new Line2d(new Point2(6, 3), new Point2(6, 5)),
            new Line2d(new Point2(6, 5), new Point2(4, 5)),
            new Line2d(new Point2(4, 5), new Point2(4, 3)),
        ]);
        Assert.True(clockwise.SignedArea() * counterClockwise.SignedArea() < 0, "the fixtures must wind oppositely");

        double expected = (10 * 8 - 2 * 2) * 2;
        var volumes = new List<double>();
        foreach (Profile2d hole in new[] { clockwise, counterClockwise })
        {
            Solid solid = Extrude.Run(Rectangle(10, 8), [hole], Plane.XY, 2);
            Assert.True(solid.IsValid);
            volumes.Add(FaceTessellator.TessellateSolid(solid).SignedVolume());
        }

        // Bit-for-bit agreement between the two windings is the actual claim, and it holds exactly.
        Assert.Equal(volumes[0], volumes[1]);
        // Against the analytic answer, both sit a few parts in 10^8 low -- that is HolePolygonMerger
        // nudging the hole bridge's duplicate closing vertices apart by a deliberate epsilon (see
        // its own docs), not an orientation error, and the deficit scales with that epsilon.
        Assert.InRange(volumes[0], expected - 1e-4, expected);
    }

    [Fact]
    public void APlateWithSeveralHolesLosesAllOfThem()
    {
        Profile2d[] holes =
        [
            Profile2d.FromCircle(new Circle2d(new Point2(2, 2), 1)),
            Profile2d.FromCircle(new Circle2d(new Point2(8, 2), 1)),
            Profile2d.FromCircle(new Circle2d(new Point2(8, 6), 1)),
            Profile2d.FromCircle(new Circle2d(new Point2(2, 6), 1)),
        ];

        Solid solid = Extrude.Run(Rectangle(10, 8), holes, Plane.XY, 3);
        Assert.True(solid.IsValid);
        Assert.Equal(4, solid.Faces.Single(f => f.InnerLoops.Count > 0 && !f.Reversed).InnerLoops.Count);

        double exact = (10 * 8 - 4 * Math.PI) * 3;
        Assert.InRange(FaceTessellator.TessellateSolid(solid).SignedVolume(), exact, exact * 1.005);
    }

    [Fact]
    public void APlateWithAHoleKeepsItsVolumeWhenBuiltOffTheCoordinatePlanes()
    {
        // The same blind spot the primitives had: an inward-facing cap contributes nothing to the
        // volume integral when it sits on z = 0. Both cap faces here carry the inner loops, so this
        // is the case that would catch a hole loop oriented backward on one cap only.
        var plane = new Plane(new Point3(-3, 7, 4), Vector3.UnitZ, Vector3.UnitX);
        Solid solid = Extrude.Run(Rectangle(10, 8), [Profile2d.FromCircle(new Circle2d(new Point2(5, 4), 2))],
            plane, 2);

        double exact = (10 * 8 - Math.PI * 4) * 2;
        Assert.InRange(FaceTessellator.TessellateSolid(solid).SignedVolume(), exact, exact * 1.005);
    }

    [Fact]
    public void ASealedVoidRemovesItsOwnVolumeAndAddsItsOwnSurface()
    {
        Solid block = PrimitiveSolids.Box(10, 10, 10, new Point3(1, 1, 1));
        Solid cavity = PrimitiveSolids.Box(2, 2, 2, new Point3(4, 4, 4));

        Solid hollowed = Hollow.Run(block, cavity);

        Assert.True(hollowed.IsValid);
        Assert.Single(hollowed.InnerShells);

        Mesh mesh = FaceTessellator.TessellateSolid(hollowed);
        Assert.Equal(1000 - 8, mesh.SignedVolume(), 6);
        Assert.Equal(600 + 24, mesh.SurfaceArea(), 6);
    }

    [Fact]
    public void ASealedSphericalVoidInsideACylinderHasTheRightVolume()
    {
        Solid barrel = PrimitiveSolids.Cylinder(5, 12, new Point3(0, 0, 2));
        Solid bubble = PrimitiveSolids.Sphere(2, new Point3(0, 0, 8));

        Solid hollowed = Hollow.Run(barrel, bubble);
        Assert.True(hollowed.IsValid);

        double expected = Math.PI * 25 * 12 - 4.0 / 3.0 * Math.PI * 8;
        Assert.InRange(FaceTessellator.TessellateSolid(hollowed).SignedVolume(), expected * 0.97, expected * 1.03);
    }

    [Fact]
    public void ACavityThatDoesNotFitInsideIsRejected()
    {
        Solid block = PrimitiveSolids.Box(10, 10, 10, new Point3(1, 1, 1));

        // Outside the block entirely.
        Assert.Throws<ArgumentException>(() =>
            Hollow.Run(block, PrimitiveSolids.Box(2, 2, 2, new Point3(50, 50, 50))));
        // Inside-ish, but bigger than the block in one direction.
        Assert.Throws<ArgumentException>(() =>
            Hollow.Run(block, PrimitiveSolids.Box(2, 2, 20, new Point3(4, 4, 2))));
    }

    [Fact]
    public void ACompoundTessellatesToTheSumOfItsBodies()
    {
        var compound = new Compound([
            PrimitiveSolids.Box(2, 2, 2, new Point3(1, 1, 1)),
            PrimitiveSolids.Box(3, 3, 3, new Point3(20, 20, 20)),
            Hollow.Run(PrimitiveSolids.Box(4, 4, 4, new Point3(40, 40, 40)),
                       PrimitiveSolids.Box(1, 1, 1, new Point3(41.5, 41.5, 41.5))),
        ]);

        Assert.True(compound.IsValid);

        Mesh mesh = FaceTessellator.TessellateCompound(compound);
        Assert.Equal(8 + 27 + (64 - 1), mesh.SignedVolume(), 6);
    }
}
