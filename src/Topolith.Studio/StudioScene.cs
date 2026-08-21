using System.Globalization;
using System.Windows.Media.Media3D;
using Topolith.Meshing;
using Topolith.Modeling.Primitives;
using Topolith.Topology;

namespace Topolith.Studio;

/// <summary>
/// Everything <see cref="MainWindow"/> does that is not itself a WPF operation: parsing what the
/// user typed, turning a name and three numbers into a solid, converting a kernel
/// <see cref="Mesh"/> into WPF's own geometry type, formatting the mass-properties readout, and
/// the orbit camera's spherical-to-Cartesian arithmetic.
///
/// <para>Separated out deliberately rather than left in the code-behind. All of it is pure —
/// inputs to outputs, no window, no dispatcher, no message boxes — and every bit of it is logic a
/// user can get wrong results from, so it belongs somewhere a test can reach without standing up a
/// UI thread. What stays in <see cref="MainWindow"/> is only genuine UI: event wiring, dialogs,
/// and mutating the visual tree.</para>
/// </summary>
internal static class StudioScene
{
    /// <summary>Invariant-culture parsing, matching the CLI's own behaviour: the numbers a user
    /// types into these boxes mean the same thing on every machine, and <c>2.5</c> is never read
    /// as two and five.</summary>
    public static double ParseParam(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double v)
            ? v
            : throw new FormatException($"'{text}' is not a valid number");

    public static Solid CreatePrimitive(string kind, double p1, double p2, double p3) => kind switch
    {
        "Box" => PrimitiveSolids.Box(p1, p2, p3),
        "Cylinder" => PrimitiveSolids.Cylinder(p1, p2),
        "Sphere" => PrimitiveSolids.Sphere(p1),
        "Cone" => PrimitiveSolids.Cone(p1, p2, p3),
        _ => throw new InvalidOperationException($"unknown primitive kind '{kind}'"),
    };

    /// <summary>Converts a kernel mesh to WPF's <see cref="MeshGeometry3D"/> without welding
    /// vertices — three fresh positions per triangle. That mirrors <see cref="Mesh"/>'s own
    /// deliberate triangle-soup design (see its docs): welding would produce smaller buffers and
    /// enable smooth shading, and this viewer wants neither, since flat per-facet shading is
    /// exactly the right way to look at a CAD tessellation.</summary>
    public static MeshGeometry3D ToGeometry3D(Mesh mesh)
    {
        var geometry = new MeshGeometry3D();
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (var a, var b, var c) = mesh.GetTriangle(i);
            int baseIndex = geometry.Positions.Count;
            geometry.Positions.Add(new Point3D(a.X, a.Y, a.Z));
            geometry.Positions.Add(new Point3D(b.X, b.Y, b.Z));
            geometry.Positions.Add(new Point3D(c.X, c.Y, c.Z));
            geometry.TriangleIndices.Add(baseIndex);
            geometry.TriangleIndices.Add(baseIndex + 1);
            geometry.TriangleIndices.Add(baseIndex + 2);
        }
        return geometry;
    }

    /// <summary>The left panel's readout. <paramref name="solid"/> is null for a boolean result,
    /// which is a mesh with no B-rep behind it — the readout says so rather than leaving the STEP
    /// button's later refusal as the user's first hint.</summary>
    public static string DescribeScene(Mesh mesh, Solid? solid, int sceneCount)
    {
        CultureInfo c = CultureInfo.InvariantCulture;
        return
            $"solids in scene: {sceneCount.ToString(c)}\n" +
            $"last: {mesh.TriangleCount.ToString(c)} triangles\n" +
            $"surface area: {mesh.SurfaceArea().ToString("F3", c)}\n" +
            $"volume: {Math.Abs(mesh.SignedVolume()).ToString("F3", c)}\n" +
            (solid is null
                ? "(boolean result -- mesh only, no B-rep; STEP export unavailable)"
                : "watertight: " + solid.IsValid);
    }

    /// <summary>Orbit-camera placement: spherical coordinates around the origin, returned as the
    /// camera position and the direction it must look to keep the origin centred.</summary>
    public static (Point3D Position, Vector3D LookDirection) OrbitCamera(double distance, double azimuth, double elevation)
    {
        double x = distance * Math.Cos(elevation) * Math.Cos(azimuth);
        double y = distance * Math.Sin(elevation);
        double z = distance * Math.Cos(elevation) * Math.Sin(azimuth);
        return (new Point3D(x, y, z), new Vector3D(-x, -y, -z));
    }

    /// <summary>Clamps elevation shy of the poles and distance to a usable range. The elevation
    /// limit is not cosmetic: at exactly +/-90&#176; the look direction becomes parallel to the
    /// camera's own up vector and WPF cannot form a view matrix at all, so the viewport goes
    /// blank until the user drags back.</summary>
    public static double ClampElevation(double elevation) => Math.Clamp(elevation, -1.5, 1.5);

    public static double ClampDistance(double distance) => Math.Clamp(distance, 1, 500);
}
