using System.Globalization;
using System.Windows.Media.Media3D;
using Topolith.Geometry;
using Topolith.Meshing;
using Topolith.Modeling.Boolean;
using Topolith.Modeling.Primitives;
using Topolith.Studio;
using Topolith.Topology;

namespace Topolith.Studio.Tests;

/// <summary>
/// Covers <see cref="StudioScene"/> — every non-UI decision the Studio window makes. The window
/// itself (event handlers, dialogs, mutating the visual tree) is not tested here and deliberately
/// contains nothing but that; see <see cref="StudioScene"/>'s own docs for where the line is drawn
/// and why.
///
/// <para>The claim worth checking hardest is that the viewport shows the <em>same</em> geometry the
/// kernel computed. A conversion that dropped, reordered, or re-wound triangles would still render
/// something plausible-looking, so these tests compare the converted WPF geometry back against the
/// source mesh vertex by vertex rather than checking that it is merely non-empty.</para>
/// </summary>
public class StudioSceneTests
{
    [Theory]
    [InlineData("2", 2.0)]
    [InlineData("2.5", 2.5)]
    [InlineData("-0.75", -0.75)]
    [InlineData("1e3", 1000.0)]
    public void ParseParamReadsNumbersInvariantly(string text, double expected)
    {
        Assert.Equal(expected, StudioScene.ParseParam(text), 9);
    }

    [Fact]
    public void ParseParamStaysInvariantUnderACommaDecimalCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            Assert.Equal(2.5, StudioScene.ParseParam("2.5"), 9);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("two")]
    [InlineData("2,5")]
    public void ParseParamRejectsWhatIsNotANumber(string text)
    {
        Assert.Throws<FormatException>(() => StudioScene.ParseParam(text));
    }

    [Theory]
    [InlineData("Box", 2.0, 3.0, 4.0, 24.0)]
    [InlineData("Cylinder", 2.0, 5.0, 0.0, Math.PI * 4 * 5)]
    [InlineData("Sphere", 2.0, 0.0, 0.0, 4.0 / 3.0 * Math.PI * 8)]
    [InlineData("Cone", 2.0, 6.0, 0.0, Math.PI * 4 * 6 / 3.0)]
    public void CreatePrimitiveBuildsTheNamedSolid(string kind, double p1, double p2, double p3, double expectedVolume)
    {
        Solid solid = StudioScene.CreatePrimitive(kind, p1, p2, p3);

        Assert.True(solid.IsValid);
        double volume = FaceTessellator.TessellateSolid(solid).SignedVolume();
        Assert.InRange(volume, expectedVolume * 0.95, expectedVolume * 1.05);
    }

    [Fact]
    public void CreatePrimitiveRejectsAKindItDoesNotKnow()
    {
        Assert.Throws<InvalidOperationException>(() => StudioScene.CreatePrimitive("Torus", 1, 1, 1));
    }

    [Fact]
    public void CreatePrimitiveLetsTheKernelsOwnValidationThrough()
    {
        // The window turns this into a message box rather than a crash; what matters here is that
        // it is still an exception and not a silently degenerate solid.
        Assert.Throws<ArgumentException>(() => StudioScene.CreatePrimitive("Box", 2, 0, 4));
    }

    [Fact]
    public void ToGeometry3DPreservesEveryTriangleExactlyAndInOrder()
    {
        Mesh mesh = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 3, 4, new Point3(1, 1, 1)));

        MeshGeometry3D geometry = StudioScene.ToGeometry3D(mesh);

        Assert.Equal(mesh.TriangleCount * 3, geometry.Positions.Count);
        Assert.Equal(mesh.TriangleCount * 3, geometry.TriangleIndices.Count);

        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (var a, var b, var c) = mesh.GetTriangle(i);
            // Winding order is the whole point: reversing any triangle here would flip its lit face
            // in the viewport while every count above still matched.
            Assert.Equal(new Point3D(a.X, a.Y, a.Z), geometry.Positions[geometry.TriangleIndices[i * 3]]);
            Assert.Equal(new Point3D(b.X, b.Y, b.Z), geometry.Positions[geometry.TriangleIndices[i * 3 + 1]]);
            Assert.Equal(new Point3D(c.X, c.Y, c.Z), geometry.Positions[geometry.TriangleIndices[i * 3 + 2]]);
        }
    }

    [Fact]
    public void ToGeometry3DHandlesAnEmptyMesh()
    {
        MeshGeometry3D geometry = StudioScene.ToGeometry3D(new Mesh());
        Assert.Empty(geometry.Positions);
        Assert.Empty(geometry.TriangleIndices);
    }

    [Fact]
    public void DescribeSceneReportsABrepSolidsWatertightness()
    {
        Solid box = PrimitiveSolids.Box(2, 3, 4);
        Mesh mesh = FaceTessellator.TessellateSolid(box);

        string text = StudioScene.DescribeScene(mesh, box, sceneCount: 1);

        Assert.Contains("solids in scene: 1", text);
        Assert.Contains("watertight: True", text);
        Assert.Contains("volume: 24.000", text);
        Assert.Contains("surface area: 52.000", text);
        Assert.DoesNotContain("STEP export unavailable", text);
    }

    [Fact]
    public void DescribeSceneSaysUpFrontWhenAResultHasNoBrepBehindIt()
    {
        Mesh a = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(1, 1, 1)));
        Mesh b = FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 2, 2, new Point3(2, 2, 2)));
        Mesh result = MeshBoolean.Union(a, b);

        string text = StudioScene.DescribeScene(result, solid: null, sceneCount: 3);

        Assert.Contains("STEP export unavailable", text);
        Assert.DoesNotContain("watertight", text);
        Assert.Contains("volume: 15.000", text);
    }

    [Fact]
    public void DescribeSceneFormatsInvariantlyUnderACommaDecimalCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            Solid box = PrimitiveSolids.Box(2, 3, 4);
            string text = StudioScene.DescribeScene(FaceTessellator.TessellateSolid(box), box, 1);
            Assert.Contains("volume: 24.000", text);
            Assert.DoesNotContain("24,000", text);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void TheOrbitCameraAlwaysLooksAtTheOrigin()
    {
        foreach (double azimuth in new[] { 0.0, 0.7, 2.9, -1.4 })
        {
            foreach (double elevation in new[] { 0.0, 0.5, -1.2, 1.5 })
            {
                (Point3D position, Vector3D lookDirection) = StudioScene.OrbitCamera(24, azimuth, elevation);

                // Looking at the origin means the look direction is exactly the negated position.
                Assert.Equal(-position.X, lookDirection.X, 9);
                Assert.Equal(-position.Y, lookDirection.Y, 9);
                Assert.Equal(-position.Z, lookDirection.Z, 9);
                // ...and orbiting means the distance never changes with the angles.
                Assert.Equal(24, new Vector3D(position.X, position.Y, position.Z).Length, 9);
            }
        }
    }

    [Fact]
    public void TheOrbitCameraRisesWithElevationAndCirclesWithAzimuth()
    {
        Assert.True(StudioScene.OrbitCamera(10, 0, 0.9).Position.Y > StudioScene.OrbitCamera(10, 0, 0.2).Position.Y);

        // A full turn in azimuth returns to the same place.
        (Point3D start, _) = StudioScene.OrbitCamera(10, 0.3, 0.4);
        (Point3D wrapped, _) = StudioScene.OrbitCamera(10, 0.3 + 2 * Math.PI, 0.4);
        Assert.Equal(start.X, wrapped.X, 9);
        Assert.Equal(start.Z, wrapped.Z, 9);
    }

    [Fact]
    public void ElevationIsClampedShyOfThePoles()
    {
        // At exactly +/-pi/2 the look direction is parallel to the camera's up vector and WPF
        // cannot build a view matrix at all -- see StudioScene.ClampElevation's docs.
        Assert.True(Math.Abs(StudioScene.ClampElevation(100)) < Math.PI / 2);
        Assert.True(Math.Abs(StudioScene.ClampElevation(-100)) < Math.PI / 2);
        Assert.Equal(0.4, StudioScene.ClampElevation(0.4), 9);
    }

    [Fact]
    public void ZoomingNeverPassesThroughTheOriginOrRunsAway()
    {
        double distance = 24;
        for (int i = 0; i < 200; i++)
        {
            distance = StudioScene.ClampDistance(distance * 0.9);
        }
        Assert.InRange(distance, 1, 500);

        distance = 24;
        for (int i = 0; i < 200; i++)
        {
            distance = StudioScene.ClampDistance(distance * 1.1);
        }
        Assert.InRange(distance, 1, 500);
    }
}
