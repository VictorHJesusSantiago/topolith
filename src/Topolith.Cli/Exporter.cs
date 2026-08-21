using System.Globalization;
using Topolith.Io.Dxf;
using Topolith.Io.Step;
using Topolith.Io.Stl;
using Topolith.Meshing;
using Topolith.Topology;

namespace Topolith.Cli;

internal static class Exporter
{
    public static void ExportSolid(Solid solid, string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        switch (ext)
        {
            case ".stl":
                ExportMeshStl(FaceTessellator.TessellateSolid(solid), path);
                break;
            case ".dxf":
                ExportMeshDxf(FaceTessellator.TessellateSolid(solid), path);
                break;
            case ".step" or ".stp":
                using (var writer = new StreamWriter(path))
                {
                    StepWriter.Write(solid, writer, Path.GetFileName(path));
                }
                break;
            default:
                throw new NotSupportedException($"unsupported export extension '{ext}' (expected .stl, .dxf, or .step)");
        }
    }

    public static void ExportMesh(Mesh mesh, string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        switch (ext)
        {
            case ".stl":
                ExportMeshStl(mesh, path);
                break;
            case ".dxf":
                ExportMeshDxf(mesh, path);
                break;
            case ".step" or ".stp":
                throw new NotSupportedException(
                    "a boolean-operation result is a triangle mesh, not a B-rep solid, and cannot be " +
                    "exported to STEP -- see Topolith.Modeling.Boolean.MeshBoolean's own docs. Export to .stl or .dxf instead.");
            default:
                throw new NotSupportedException($"unsupported export extension '{ext}' (expected .stl or .dxf)");
        }
    }

    private static void ExportMeshStl(Mesh mesh, string path)
    {
        using var stream = File.Create(path);
        StlWriter.WriteBinary(mesh, stream);
    }

    private static void ExportMeshDxf(Mesh mesh, string path)
    {
        using var writer = new StreamWriter(path);
        DxfWriter.WriteMesh(mesh, writer);
    }

    /// <summary>Formatted with <see cref="CultureInfo.InvariantCulture"/> throughout, deliberately
    /// and not incidentally. Numeric <em>input</em> was already parsed invariantly (see
    /// <see cref="Options"/> and <see cref="ShapeSpec"/>), but the output originally used the
    /// ambient culture, so on a machine set to a comma-decimal locale this tool would accept
    /// <c>2.5</c> and print <c>10,0000</c> back — an asymmetry that silently breaks any script
    /// parsing these numbers, and that only shows up for users outside en-US. A CLI's output is an
    /// interface for programs as much as for people; it does not get to shift shape with the
    /// machine's regional settings.</summary>
    public static void PrintMassProperties(Mesh mesh)
    {
        CultureInfo c = CultureInfo.InvariantCulture;
        Console.WriteLine($"  triangles:     {mesh.TriangleCount.ToString(c)}");
        Console.WriteLine($"  surface area:  {mesh.SurfaceArea().ToString("F4", c)}");
        Console.WriteLine($"  volume:        {Math.Abs(mesh.SignedVolume()).ToString("F4", c)}");
        var box = mesh.BoundingBox();
        Console.WriteLine(
            $"  bounding box:  ({box.Min.X.ToString("F3", c)}, {box.Min.Y.ToString("F3", c)}, {box.Min.Z.ToString("F3", c)})" +
            $" - ({box.Max.X.ToString("F3", c)}, {box.Max.Y.ToString("F3", c)}, {box.Max.Z.ToString("F3", c)})");
    }
}
