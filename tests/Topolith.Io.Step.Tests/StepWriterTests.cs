using System.Text.RegularExpressions;
using Topolith.Geometry;
using Topolith.Modeling.Features;
using Topolith.Modeling.Primitives;
using Topolith.Topology;

namespace Topolith.Io.Step.Tests;

/// <summary>No STEP reader/parser exists in this kernel (a real one is a substantial undertaking
/// of its own -- see <c>docs/ROADMAP.md</c>), so these tests verify correctness the way a human
/// checking a STEP file by eye would: the file is structurally well-formed ISO-10303-21, every
/// entity id referenced anywhere is actually defined somewhere (no dangling <c>#N</c>), and the
/// entity counts/coordinates that should appear for a known primitive actually do, read directly
/// out of the text.</summary>
public class StepWriterTests
{
    private static string ExportToText(Solid solid)
    {
        using var writer = new StringWriter();
        StepWriter.Write(solid, writer);
        return writer.ToString();
    }

    [Fact]
    public void FileHasWellFormedIso10303Structure()
    {
        string text = ExportToText(PrimitiveSolids.Box(1, 1, 1));
        Assert.StartsWith("ISO-10303-21;", text);
        Assert.Contains("HEADER;", text);
        Assert.Contains("FILE_DESCRIPTION", text);
        Assert.Contains("FILE_SCHEMA", text);
        Assert.Contains("ENDSEC;", text);
        Assert.Contains("DATA;", text);
        Assert.Contains("MANIFOLD_SOLID_BREP", text);
        Assert.Contains("END-ISO-10303-21;", text);
    }

    [Fact]
    public void EveryReferencedEntityIdIsActuallyDefined()
    {
        string text = ExportToText(PrimitiveSolids.Cylinder(2, 5));

        var defined = new HashSet<int>();
        foreach (Match m in Regex.Matches(text, @"^#(\d+) = ", RegexOptions.Multiline))
        {
            defined.Add(int.Parse(m.Groups[1].Value));
        }
        Assert.True(defined.Count > 10); // sanity: a real, non-trivial number of entities were written

        var referenced = new HashSet<int>();
        foreach (Match m in Regex.Matches(text, @"#(\d+)"))
        {
            referenced.Add(int.Parse(m.Groups[1].Value));
        }

        var dangling = referenced.Except(defined).ToList();
        Assert.Empty(dangling);
    }

    [Fact]
    public void BoxProducesExactlySixAdvancedFaces()
    {
        string text = ExportToText(PrimitiveSolids.Box(2, 3, 4));
        int faceCount = Regex.Matches(text, "ADVANCED_FACE").Count;
        Assert.Equal(6, faceCount);
    }

    [Fact]
    public void BoxProducesExactlyEightSharedVertexPoints()
    {
        // A box's 6 faces share exactly 8 corner vertices -- if VertexPoint deduplication (keyed by
        // the actual Vertex reference, not by coincidental position) were broken, this would instead
        // see up to 24 (4 corners x 6 faces, undeduplicated).
        string text = ExportToText(PrimitiveSolids.Box(2, 3, 4));
        int vertexPointCount = Regex.Matches(text, "VERTEX_POINT").Count;
        Assert.Equal(8, vertexPointCount);
    }

    [Fact]
    public void BoxCornerCoordinatesAppearInTheFile()
    {
        string text = ExportToText(PrimitiveSolids.Box(2, 3, 4));
        // The far corner (2,3,4) must appear as a real CARTESIAN_POINT somewhere.
        Assert.Contains("CARTESIAN_POINT('',(2.,3.,4.))", text);
        Assert.Contains("CARTESIAN_POINT('',(0.,0.,0.))", text);
    }

    [Fact]
    public void CylinderUsesLinearExtrusionSurfacesForItsSideFace()
    {
        string text = ExportToText(PrimitiveSolids.Cylinder(3, 5));
        Assert.Contains("SURFACE_OF_LINEAR_EXTRUSION", text);
        Assert.Contains("PLANE", text); // the two flat caps
        Assert.Contains("CIRCLE", text); // the top/bottom circular edges
    }

    [Fact]
    public void SphereUsesASurfaceOfRevolution()
    {
        string text = ExportToText(PrimitiveSolids.Sphere(3));
        Assert.Contains("SURFACE_OF_REVOLUTION", text);
    }

    [Fact]
    public void EveryEdgeCurveIsSharedNotDuplicatedBetweenItsTwoFaces()
    {
        // A box has 12 edges; each is used by exactly 2 faces. If edge-curve deduplication were
        // broken, EDGE_CURVE would appear 24 times instead of 12.
        string text = ExportToText(PrimitiveSolids.Box(1, 1, 1));
        int edgeCurveCount = Regex.Matches(text, "EDGE_CURVE").Count;
        Assert.Equal(12, edgeCurveCount);
    }

    private static void AssertNoDanglingReferences(string text)
    {
        var defined = new HashSet<int>();
        foreach (Match m in Regex.Matches(text, @"^#(\d+) = ", RegexOptions.Multiline))
        {
            defined.Add(int.Parse(m.Groups[1].Value));
        }
        foreach (Match m in Regex.Matches(text, @"#(\d+)"))
        {
            Assert.Contains(int.Parse(m.Groups[1].Value), defined);
        }
    }

    [Fact]
    public void ASolidWithASealedVoidIsWrittenAsBrepWithVoids()
    {
        Solid hollowed = Hollow.Run(
            PrimitiveSolids.Box(10, 10, 10, new Point3(1, 1, 1)),
            PrimitiveSolids.Box(2, 2, 2, new Point3(4, 4, 4)));

        string text = ExportToText(hollowed);

        // A void is not a second body and must not be written as a plain shell: the schema wants
        // BREP_WITH_VOIDS, and each void as an ORIENTED_CLOSED_SHELL whose .F. orientation says the
        // shell's normals face into the void -- the STEP-level statement of the flipped
        // Face.Reversed that Hollow puts on every cavity face.
        Assert.Contains("BREP_WITH_VOIDS", text);
        Assert.DoesNotContain("MANIFOLD_SOLID_BREP", text);
        Assert.Contains("ORIENTED_CLOSED_SHELL('',*,#", text);
        Assert.Contains(".F.", text);
        // One shell for the block, one for the cavity.
        Assert.Equal(2, Regex.Matches(text, @"CLOSED_SHELL\('',\(").Count);
        AssertNoDanglingReferences(text);
    }

    [Fact]
    public void AMultiBodyCompoundIsWrittenAsSeveralSolidsInOneShapeRepresentation()
    {
        var compound = new Compound([
            PrimitiveSolids.Box(1, 1, 1),
            PrimitiveSolids.Box(1, 1, 1, new Point3(10, 0, 0)),
            PrimitiveSolids.Cylinder(1, 2, new Point3(0, 10, 0)),
        ]);

        using var writer = new StringWriter();
        StepWriter.Write(compound, writer);
        string text = writer.ToString();

        Assert.Equal(3, Regex.Matches(text, "MANIFOLD_SOLID_BREP").Count);
        // All three bodies must be items of the single SHAPE_REPRESENTATION, not three separate
        // representations -- that is what makes the file one assembly rather than three files.
        Match representation = Regex.Match(text, @"SHAPE_REPRESENTATION\('Topolith Export',\(([^)]*)\)");
        Assert.True(representation.Success);
        Assert.Equal(3, representation.Groups[1].Value.Split(',').Length);
        AssertNoDanglingReferences(text);
    }

    [Fact]
    public void AnEmptyCompoundIsRejectedRatherThanWrittenAsAnEmptyFile()
    {
        using var writer = new StringWriter();
        Assert.Throws<ArgumentException>(() => StepWriter.Write(new Compound([]), writer));
    }
}
