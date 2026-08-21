using System.Globalization;
using Topolith.Geometry;
using Topolith.Meshing;

namespace Topolith.Io.Dxf;

/// <summary>Reads back the subset of DXF R12 entities <see cref="DxfWriter"/> produces (LINE,
/// CIRCLE, ARC, 3DFACE) — for round-trip verification of this kernel's own export, not as a
/// general-purpose DXF importer for arbitrary third-party files.</summary>
public static class DxfReader
{
    public sealed record DxfLine(Point3 Start, Point3 End);
    public sealed record DxfCircle(Point3 Center, double Radius);
    public sealed record DxfArc(Point3 Center, double Radius, double StartDegrees, double EndDegrees);

    public sealed record ParsedSketch(List<DxfLine> Lines, List<DxfCircle> Circles, List<DxfArc> Arcs);

    public static ParsedSketch ReadSketch(TextReader reader)
    {
        List<(int Code, string Value)> groups = ReadGroups(reader);
        var lines = new List<DxfLine>();
        var circles = new List<DxfCircle>();
        var arcs = new List<DxfArc>();

        int i = 0;
        while (i < groups.Count)
        {
            (int code, string value) = groups[i];
            if (code == 0 && value == "LINE")
            {
                var fields = ReadFields(groups, ref i);
                lines.Add(new DxfLine(
                    new Point3(fields[10], fields[20], fields[30]),
                    new Point3(fields[11], fields[21], fields[31])));
                continue;
            }
            if (code == 0 && value == "CIRCLE")
            {
                var fields = ReadFields(groups, ref i);
                circles.Add(new DxfCircle(new Point3(fields[10], fields[20], fields[30]), fields[40]));
                continue;
            }
            if (code == 0 && value == "ARC")
            {
                var fields = ReadFields(groups, ref i);
                arcs.Add(new DxfArc(new Point3(fields[10], fields[20], fields[30]), fields[40], fields[50], fields[51]));
                continue;
            }
            i++;
        }
        return new ParsedSketch(lines, circles, arcs);
    }

    public static Mesh ReadMesh(TextReader reader)
    {
        List<(int Code, string Value)> groups = ReadGroups(reader);
        var mesh = new Mesh();
        int i = 0;
        while (i < groups.Count)
        {
            (int code, string value) = groups[i];
            if (code == 0 && value == "3DFACE")
            {
                var fields = ReadFields(groups, ref i);
                var a = new Point3(fields[10], fields[20], fields[30]);
                var b = new Point3(fields[11], fields[21], fields[31]);
                var c = new Point3(fields[12], fields[22], fields[32]);
                mesh.AddTriangle(a, b, c);
                continue;
            }
            i++;
        }
        return mesh;
    }

    /// <summary>Reads every numeric group code following an entity's <c>0</c> marker, up to (but
    /// not including) the next <c>0</c>-code group, into a lookup by code -- advances
    /// <paramref name="i"/> past everything consumed.</summary>
    private static Dictionary<int, double> ReadFields(List<(int Code, string Value)> groups, ref int i)
    {
        var fields = new Dictionary<int, double>();
        i++; // past the entity-type marker itself
        while (i < groups.Count && groups[i].Code != 0)
        {
            (int code, string value) = groups[i];
            if (code is 8) { i++; continue; } // layer name, not numeric
            fields[code] = double.Parse(value, CultureInfo.InvariantCulture);
            i++;
        }
        return fields;
    }

    private static List<(int Code, string Value)> ReadGroups(TextReader reader)
    {
        var groups = new List<(int, string)>();
        string? codeLine;
        while ((codeLine = reader.ReadLine()) is not null)
        {
            string? valueLine = reader.ReadLine();
            if (valueLine is null) break;
            groups.Add((int.Parse(codeLine.Trim(), CultureInfo.InvariantCulture), valueLine.Trim()));
        }
        return groups;
    }
}
