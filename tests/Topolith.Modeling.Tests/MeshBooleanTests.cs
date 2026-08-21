using Topolith.Geometry;
using Topolith.Meshing;
using Topolith.Modeling.Boolean;
using Topolith.Modeling.Primitives;

namespace Topolith.Modeling.Tests;

/// <summary>
/// Covers all three operations against hand-computed expected volumes across the cases that
/// actually stress different parts of the algorithm: disjoint solids (no straddling triangle is
/// ever split), overlapping curved geometry (spheres — thousands of general-position splitting
/// planes), and two overlapping axis-aligned boxes, which is the degenerate worst case for a BSP
/// (every splitting plane is parallel to many other triangles, and several are exactly coincident
/// with faces of the other box).
///
/// That box-vs-box case was a long-standing wrong-volume bug blamed on this BSP implementation,
/// and it was not a BSP bug at all: the boolean was faithfully operating on an input mesh whose
/// bottom cap pointed <em>inward</em>, courtesy of a double-flip in
/// <c>Meshing.PlanarFaceTessellator</c> (see its own docs and <c>docs/ROADMAP.md</c>). Fixing the
/// tessellator made all three operations here exact. The lesson is preserved in
/// <see cref="OverlappingAxisAlignedBoxesGiveExactInclusionExclusionVolumes"/>, which deliberately
/// places both boxes <em>off</em> every coordinate plane — the orientation bug was invisible at
/// z = 0, where a bottom cap's divergence-theorem contribution is zero whichever way it faces.
/// </summary>
public class MeshBooleanTests
{
    [Fact]
    public void DisjointBoxesUnionToTheSumOfBothVolumes()
    {
        Mesh a = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2));
        Mesh b = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(100, 0, 0)));
        Mesh union = MeshBoolean.Union(a, b);
        Assert.InRange(Math.Abs(union.SignedVolume()), 16 * 0.97, 16 * 1.03);
    }

    [Fact]
    public void DisjointBoxesIntersectToNothing()
    {
        Mesh a = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2));
        Mesh b = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(100, 0, 0)));
        Mesh intersection = MeshBoolean.Intersect(a, b);
        Assert.True(intersection.TriangleCount == 0 || Math.Abs(intersection.SignedVolume()) < 1e-6);
    }

    [Fact]
    public void DisjointBoxesSubtractionLeavesAUnchanged()
    {
        Mesh a = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2));
        Mesh b = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(100, 0, 0)));
        Mesh result = MeshBoolean.Subtract(a, b);
        Assert.InRange(Math.Abs(result.SignedVolume()), 8 * 0.97, 8 * 1.03);
    }

    [Fact]
    public void SphereSubtractedFromABoxCarvesOutASphericalCavityOfTheRightVolume()
    {
        const double boxSide = 10;
        const double sphereRadius = 3;
        Mesh box = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(boxSide, boxSide, boxSide));
        Mesh sphere = FaceTessellator.TessellateSolid(
            PrimitiveSolids.Sphere(sphereRadius, new Point3(boxSide / 2, boxSide / 2, boxSide / 2)));

        Mesh result = MeshBoolean.Subtract(box, sphere);

        double boxVolume = boxSide * boxSide * boxSide;
        double sphereVolume = 4.0 / 3.0 * Math.PI * sphereRadius * sphereRadius * sphereRadius;
        double expected = boxVolume - sphereVolume;
        Assert.InRange(Math.Abs(result.SignedVolume()), expected * 0.95, expected * 1.05);
    }

    [Fact]
    public void UnionOfTwoOverlappingSpheresHasTheInclusionExclusionVolume()
    {
        const double radius = 5;
        const double centerOffset = 6; // centers 6 apart, radius 5 each -- a real, substantial overlap
        Mesh a = FaceTessellator.TessellateSolid(PrimitiveSolids.Sphere(radius));
        Mesh b = FaceTessellator.TessellateSolid(PrimitiveSolids.Sphere(radius, new Point3(centerOffset, 0, 0)));

        Mesh union = MeshBoolean.Union(a, b);
        Mesh intersection = MeshBoolean.Intersect(a, b);

        double sphereVolume = 4.0 / 3.0 * Math.PI * radius * radius * radius;
        // Standard closed-form intersection (lens) volume for two equal-radius spheres whose
        // centers are `d` apart: V = π(4r + d)(2r - d)² / 12.
        double d = centerOffset;
        double expectedIntersection = Math.PI * (4 * radius + d) * Math.Pow(2 * radius - d, 2) / 12;
        double expectedUnion = 2 * sphereVolume - expectedIntersection;

        Assert.InRange(Math.Abs(union.SignedVolume()), expectedUnion * 0.9, expectedUnion * 1.1);
        Assert.InRange(Math.Abs(intersection.SignedVolume()), expectedIntersection * 0.85, expectedIntersection * 1.15);
    }

    [Fact]
    public void OverlappingAxisAlignedBoxesGiveExactInclusionExclusionVolumes()
    {
        // Both boxes sit off every coordinate plane on purpose -- see this class's own docs.
        Mesh a = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(1, 1, 1)));
        Mesh b = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(2, 2, 2)));

        // The overlap is the unit cube (2,2,2)-(3,3,3): 8 + 8 - 1 = 15 union, 1 intersection,
        // 8 - 1 = 7 subtraction. No tolerance band -- axis-aligned boxes tessellate exactly, so
        // there is no faceting error to absorb and these should come out to the last digit.
        Assert.Equal(15.0, Math.Abs(MeshBoolean.Union(a, b).SignedVolume()), 6);
        Assert.Equal(1.0, Math.Abs(MeshBoolean.Intersect(a, b).SignedVolume()), 6);
        Assert.Equal(7.0, Math.Abs(MeshBoolean.Subtract(a, b).SignedVolume()), 6);
    }

    [Fact]
    public void BoxesSharingAnExactlyCoincidentFaceStillUnionExactly()
    {
        // Face-to-face contact with no overlap: the two boxes share the whole plane x = 3, which
        // routes an entire face of each into the other's BSP as *coplanar* rather than front/back
        // -- the degenerate case a BSP has to get right by its coplanar-normal-agreement rule
        // rather than by its front/back sign test.
        Mesh a = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(1, 1, 1)));
        Mesh b = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(3, 1, 1)));

        Assert.Equal(16.0, Math.Abs(MeshBoolean.Union(a, b).SignedVolume()), 6);
        Assert.Equal(8.0, Math.Abs(MeshBoolean.Subtract(a, b).SignedVolume()), 6);
    }

    [Fact]
    public void SubtractingAnEnclosingSolidLeavesNothing()
    {
        Mesh small = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(2, 2, 2)));
        Mesh big = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(10, 10, 10, new Point3(1, 1, 1)));

        Mesh result = MeshBoolean.Subtract(small, big);
        Assert.True(result.TriangleCount == 0 || Math.Abs(result.SignedVolume()) < 1e-6);
    }

    /// <summary>
    /// A performance regression guard with a real number behind it, not a round one. Subtracting a
    /// finely tessellated sphere from a coarse box is the asymmetric worst case for BSP CSG — the
    /// box's 12 large triangles descend a tree holding one plane per sphere triangle — and this
    /// exact command originally produced <b>434,604</b> output triangles: geometrically correct
    /// (the volume assertion below is the same one, and it passed then too) but roughly 75x more
    /// than the shape needs. The pivot-selection heuristic and the bounding-box fast path in
    /// <c>BspNode</c> brought it to ~6,000. The ceiling here is set generously above that, since
    /// the point is to catch a return to the pathological regime, not to pin an exact count that
    /// any legitimate tessellation tweak would move.
    /// </summary>
    [Fact]
    public void SubtractingAFinelyTessellatedSphereDoesNotBlowUpTheTriangleCount()
    {
        Mesh box = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(10, 10, 10));
        Mesh sphere = FaceTessellator.TessellateSolid(PrimitiveSolids.Sphere(3, new Point3(5, 5, 5)));

        Mesh result = MeshBoolean.Subtract(box, sphere);

        double expected = 1000 - 4.0 / 3.0 * Math.PI * 27;
        Assert.InRange(Math.Abs(result.SignedVolume()), expected * 0.99, expected * 1.01);
        Assert.InRange(result.TriangleCount, 1, sphere.TriangleCount * 5);
    }
}
