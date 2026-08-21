using System.Globalization;
using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Meshing;

namespace Topolith.Io.Dxf;

/// <summary>
/// Writes a real (if minimal) AutoCAD DXF file — the classic tag-code/value ASCII group format
/// (DXF R12, the oldest and most universally-readable variant, with no dependency on newer
/// object-based sections every DXF-capable tool already understands). Two entry points: sketch
/// geometry as native 2D entities (<c>LINE</c>, <c>CIRCLE</c>, <c>ARC</c>) via
/// <see cref="WriteSketch"/>, and a tessellated solid as <c>3DFACE</c> entities via
/// <see cref="WriteMesh"/> — DXF has no native curved-surface or B-rep entity this kernel's solids
/// could round-trip through losslessly, so a 3D export is necessarily the mesh, not the exact model.
/// </summary>
public static class DxfWriter
{
    public static void WriteSketch(IEnumerable<ICurve2d> curves, TextWriter writer)
    {
        WriteHeader(writer);
        foreach (ICurve2d curve in curves)
        {
            switch (curve)
            {
                case Line2d line:
                    WriteLine(writer, line.P0.X, line.P0.Y, 0, line.P1.X, line.P1.Y, 0);
                    break;
                case Circle2d circle:
                    WriteCircle(writer, circle.Center.X, circle.Center.Y, 0, circle.Radius);
                    break;
                case Arc2d arc:
                    WriteArc(writer, arc.Center.X, arc.Center.Y, 0, arc.Radius,
                        RadiansToDegrees(arc.StartAngle), RadiansToDegrees(arc.EndAngle));
                    break;
                default:
                    throw new NotSupportedException($"DXF export does not support curve type {curve.GetType().Name}");
            }
        }
        WriteFooter(writer);
    }

    public static void WriteMesh(Mesh mesh, TextWriter writer)
    {
        WriteHeader(writer);
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (Point3 a, Point3 b, Point3 c) = mesh.GetTriangle(i);
            WriteEntity(writer, "3DFACE");
            WriteGroup(writer, 8, "0"); // layer
            WritePoint(writer, 10, a);
            WritePoint(writer, 11, b);
            WritePoint(writer, 12, c);
            WritePoint(writer, 13, c); // DXF's 3DFACE is a quad; repeating the 3rd point degenerates it to a triangle
        }
        WriteFooter(writer);
    }

    private static void WriteHeader(TextWriter writer)
    {
        WriteGroup(writer, 0, "SECTION");
        WriteGroup(writer, 2, "ENTITIES");
    }

    private static void WriteFooter(TextWriter writer)
    {
        WriteGroup(writer, 0, "ENDSEC");
        WriteGroup(writer, 0, "EOF");
    }

    private static void WriteLine(TextWriter writer, double x0, double y0, double z0, double x1, double y1, double z1)
    {
        WriteEntity(writer, "LINE");
        WriteGroup(writer, 8, "0");
        WriteGroup(writer, 10, x0);
        WriteGroup(writer, 20, y0);
        WriteGroup(writer, 30, z0);
        WriteGroup(writer, 11, x1);
        WriteGroup(writer, 21, y1);
        WriteGroup(writer, 31, z1);
    }

    private static void WriteCircle(TextWriter writer, double cx, double cy, double cz, double radius)
    {
        WriteEntity(writer, "CIRCLE");
        WriteGroup(writer, 8, "0");
        WriteGroup(writer, 10, cx);
        WriteGroup(writer, 20, cy);
        WriteGroup(writer, 30, cz);
        WriteGroup(writer, 40, radius);
    }

    private static void WriteArc(TextWriter writer, double cx, double cy, double cz, double radius, double startDeg, double endDeg)
    {
        WriteEntity(writer, "ARC");
        WriteGroup(writer, 8, "0");
        WriteGroup(writer, 10, cx);
        WriteGroup(writer, 20, cy);
        WriteGroup(writer, 30, cz);
        WriteGroup(writer, 40, radius);
        WriteGroup(writer, 50, startDeg);
        WriteGroup(writer, 51, endDeg);
    }

    private static void WriteEntity(TextWriter writer, string type) => WriteGroup(writer, 0, type);

    private static void WritePoint(TextWriter writer, int baseCode, Point3 p)
    {
        WriteGroup(writer, baseCode, p.X);
        WriteGroup(writer, baseCode + 10, p.Y);
        WriteGroup(writer, baseCode + 20, p.Z);
    }

    private static void WriteGroup(TextWriter writer, int code, string value)
    {
        writer.WriteLine(code.ToString(CultureInfo.InvariantCulture));
        writer.WriteLine(value);
    }

    private static void WriteGroup(TextWriter writer, int code, double value)
    {
        writer.WriteLine(code.ToString(CultureInfo.InvariantCulture));
        writer.WriteLine(value.ToString("G7", CultureInfo.InvariantCulture));
    }

    private static double RadiansToDegrees(double radians) => radians * 180.0 / Math.PI;
}
