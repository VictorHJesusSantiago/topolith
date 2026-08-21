using Topolith.Geometry;
using Topolith.Meshing;
using Topolith.Modeling.Primitives;

namespace Topolith.Io.Stl.Tests;

public class StlRoundTripTests
{
    private static Mesh BoxMesh() => Topolith.Meshing.FaceTessellator.TessellateSolid(PrimitiveSolids.Box(2, 3, 4));

    [Fact]
    public void BinaryRoundTripPreservesVolume()
    {
        Mesh original = BoxMesh();
        using var stream = new MemoryStream();
        StlWriter.WriteBinary(original, stream);
        stream.Position = 0;
        Mesh roundTripped = StlReader.Read(stream);

        Assert.Equal(original.TriangleCount, roundTripped.TriangleCount);
        Assert.Equal(original.SignedVolume(), roundTripped.SignedVolume(), 4);
    }

    [Fact]
    public void AsciiRoundTripPreservesVolume()
    {
        Mesh original = BoxMesh();
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, leaveOpen: true))
        {
            StlWriter.WriteAscii(original, writer);
        }
        stream.Position = 0;
        Mesh roundTripped = StlReader.Read(stream);

        Assert.Equal(original.TriangleCount, roundTripped.TriangleCount);
        Assert.Equal(original.SignedVolume(), roundTripped.SignedVolume(), 4);
    }

    [Fact]
    public void BinaryFileStartsWithAn80ByteHeaderAndACorrectTriangleCount()
    {
        Mesh mesh = BoxMesh();
        using var stream = new MemoryStream();
        StlWriter.WriteBinary(mesh, stream);
        byte[] bytes = stream.ToArray();

        uint countInFile = BitConverter.ToUInt32(bytes, 80);
        Assert.Equal((uint)mesh.TriangleCount, countInFile);
        // header(80) + count(4) + triangles * (normal(12) + 3 vertices(36) + attr(2))
        long expectedLength = 80 + 4 + mesh.TriangleCount * 50L;
        Assert.Equal(expectedLength, bytes.Length);
    }

    [Fact]
    public void AsciiFileIsWellFormedAndReadableAsText()
    {
        Mesh mesh = BoxMesh();
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, leaveOpen: true))
        {
            StlWriter.WriteAscii(mesh, writer, "my-box");
        }
        stream.Position = 0;
        string text = new StreamReader(stream).ReadToEnd();

        Assert.StartsWith("solid my-box", text);
        Assert.Contains("endsolid my-box", text);
        Assert.Equal(mesh.TriangleCount, text.Split("facet normal").Length - 1);
    }

    [Fact]
    public void EveryExportedNormalIsUnitLength()
    {
        Mesh mesh = BoxMesh();
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, leaveOpen: true))
        {
            StlWriter.WriteAscii(mesh, writer);
        }
        stream.Position = 0;
        foreach (string line in new StreamReader(stream).ReadToEnd().Split('\n'))
        {
            string trimmed = line.Trim();
            if (!trimmed.StartsWith("facet normal", StringComparison.Ordinal)) continue;
            string[] parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var n = new Vector3(
                double.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture),
                double.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture),
                double.Parse(parts[4], System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal(1.0, n.Length, 3);
        }
    }
}
