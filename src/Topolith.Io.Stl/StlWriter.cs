using System.Globalization;
using System.Text;
using Topolith.Geometry;
using Topolith.Meshing;

namespace Topolith.Io.Stl;

/// <summary>Writes a <see cref="Mesh"/> as an STL file — binary (the compact, universally-supported
/// default) or ASCII (human-readable, useful for diffing/debugging). STL carries no topology, no
/// units, and no color by itself; it is exactly a flat list of (normal, 3 vertices) facets, which
/// is exactly what <see cref="Mesh"/> already is, so this exporter has almost nothing to do beyond
/// picking a byte layout.</summary>
public static class StlWriter
{
    public static void WriteBinary(Mesh mesh, Stream stream)
    {
        using var writer = new BinaryWriter(stream, Encoding.ASCII, leaveOpen: true);
        byte[] header = new byte[80];
        Encoding.ASCII.GetBytes("Topolith STL export").CopyTo(header, 0);
        writer.Write(header);
        writer.Write((uint)mesh.TriangleCount);

        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (Point3 a, Point3 b, Point3 c) = mesh.GetTriangle(i);
            Vector3 n = mesh.FaceNormal(i);
            WriteVector(writer, n);
            WritePoint(writer, a);
            WritePoint(writer, b);
            WritePoint(writer, c);
            writer.Write((ushort)0); // attribute byte count, unused
        }
    }

    private static void WriteVector(BinaryWriter writer, Vector3 v)
    {
        writer.Write((float)v.X);
        writer.Write((float)v.Y);
        writer.Write((float)v.Z);
    }

    private static void WritePoint(BinaryWriter writer, Point3 p)
    {
        writer.Write((float)p.X);
        writer.Write((float)p.Y);
        writer.Write((float)p.Z);
    }

    public static void WriteAscii(Mesh mesh, TextWriter writer, string solidName = "topolith")
    {
        writer.Write("solid ");
        writer.WriteLine(solidName);
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (Point3 a, Point3 b, Point3 c) = mesh.GetTriangle(i);
            Vector3 n = mesh.FaceNormal(i);
            writer.WriteLine($"  facet normal {F(n.X)} {F(n.Y)} {F(n.Z)}");
            writer.WriteLine("    outer loop");
            writer.WriteLine($"      vertex {F(a.X)} {F(a.Y)} {F(a.Z)}");
            writer.WriteLine($"      vertex {F(b.X)} {F(b.Y)} {F(b.Z)}");
            writer.WriteLine($"      vertex {F(c.X)} {F(c.Y)} {F(c.Z)}");
            writer.WriteLine("    endloop");
            writer.WriteLine("  endfacet");
        }
        writer.Write("endsolid ");
        writer.WriteLine(solidName);
    }

    private static string F(double v) => v.ToString("G7", CultureInfo.InvariantCulture);
}
