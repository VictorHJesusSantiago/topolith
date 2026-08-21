using System.Globalization;
using Topolith.Geometry;
using Topolith.Modeling.Primitives;
using Topolith.Topology;

namespace Topolith.Cli;

/// <summary>Parses the small shape-spec mini-language the <c>boolean</c> command's two operand
/// arguments use: <c>kind:param,param,...[@x,y,z]</c> — e.g. <c>box:2,3,4</c>,
/// <c>sphere:1.5@1,1,1</c> (a sphere of radius 1.5 centered at (1,1,1)), <c>cylinder:2,5</c>,
/// <c>cone:3,6,1</c> (base radius, height, optional top radius for a frustum).</summary>
internal static class ShapeSpec
{
    public static Solid Parse(string spec)
    {
        int colon = spec.IndexOf(':');
        if (colon < 0)
        {
            throw new FormatException($"invalid shape spec '{spec}': expected kind:params[@x,y,z]");
        }
        string kind = spec[..colon];
        string rest = spec[(colon + 1)..];

        Point3? origin = null;
        int at = rest.IndexOf('@');
        if (at >= 0)
        {
            double[] o = ParseNumbers(rest[(at + 1)..]);
            if (o.Length != 3)
            {
                throw new FormatException($"invalid origin in shape spec '{spec}': expected @x,y,z");
            }
            origin = new Point3(o[0], o[1], o[2]);
            rest = rest[..at];
        }

        double[] p = ParseNumbers(rest);
        return kind switch
        {
            "box" when p.Length == 3 => PrimitiveSolids.Box(p[0], p[1], p[2], origin),
            "cylinder" when p.Length == 2 => PrimitiveSolids.Cylinder(p[0], p[1], origin),
            "sphere" when p.Length == 1 => PrimitiveSolids.Sphere(p[0], origin),
            "cone" when p.Length == 2 => PrimitiveSolids.Cone(p[0], p[1], 0, origin),
            "cone" when p.Length == 3 => PrimitiveSolids.Cone(p[0], p[1], p[2], origin),
            _ => throw new FormatException($"invalid shape spec '{spec}': unknown kind or wrong parameter count"),
        };
    }

    private static double[] ParseNumbers(string s) =>
        [.. s.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => double.Parse(x, CultureInfo.InvariantCulture))];
}
