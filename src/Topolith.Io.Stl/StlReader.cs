using System.Globalization;
using System.Text;
using Topolith.Geometry;
using Topolith.Meshing;

namespace Topolith.Io.Stl;

/// <summary>Reads an STL file back into a <see cref="Mesh"/> — primarily to let this kernel's own
/// exported files be round-trip verified in tests, not as a general-purpose importer (there is no
/// STL-&gt;B-rep reconstruction here or anywhere in this kernel; a triangle soup has no reliable way
/// back to analytic surfaces).</summary>
public static class StlReader
{
    public static Mesh Read(Stream stream)
    {
        // Binary STL's 80-byte header can coincidentally start with "solid", so the only fully
        // reliable discriminator is the file size implied by the binary triangle count -- but for
        // this kernel's own exporter output specifically, checking whether the stream is UTF-8 text
        // starting with "solid" is sufficient and matches how most real STL tooling makes this call.
        using var reader = new BinaryReader(stream, Encoding.ASCII, leaveOpen: true);
        long start = stream.Position;
        byte[] probe = reader.ReadBytes(5);
        stream.Position = start;
        bool looksAscii = probe.Length == 5 && Encoding.ASCII.GetString(probe) == "solid";
        return looksAscii ? ReadAscii(stream) : ReadBinary(reader);
    }

    private static Mesh ReadBinary(BinaryReader reader)
    {
        reader.ReadBytes(80); // header, unused
        uint count = reader.ReadUInt32();
        var mesh = new Mesh();
        for (uint i = 0; i < count; i++)
        {
            reader.ReadBytes(12); // normal -- recomputed by Mesh.AddTriangle, not trusted from file
            Point3 a = ReadPoint(reader);
            Point3 b = ReadPoint(reader);
            Point3 c = ReadPoint(reader);
            reader.ReadUInt16(); // attribute byte count
            mesh.AddTriangle(a, b, c);
        }
        return mesh;
    }

    private static Point3 ReadPoint(BinaryReader reader) =>
        new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

    private static Mesh ReadAscii(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
        var mesh = new Mesh();
        var pending = new List<Point3>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            string trimmed = line.Trim();
            if (trimmed.StartsWith("vertex ", StringComparison.Ordinal))
            {
                string[] parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                double x = double.Parse(parts[1], CultureInfo.InvariantCulture);
                double y = double.Parse(parts[2], CultureInfo.InvariantCulture);
                double z = double.Parse(parts[3], CultureInfo.InvariantCulture);
                pending.Add(new Point3(x, y, z));
                if (pending.Count == 3)
                {
                    mesh.AddTriangle(pending[0], pending[1], pending[2]);
                    pending.Clear();
                }
            }
        }
        return mesh;
    }
}
