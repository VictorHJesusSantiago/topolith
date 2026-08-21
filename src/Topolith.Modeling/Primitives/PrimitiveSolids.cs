using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Modeling.Features;
using Topolith.Topology;

namespace Topolith.Modeling.Primitives;

/// <summary>The four canonical solid primitives, each built as a thin, honestly-not-special-cased
/// wrapper over <see cref="Extrude"/>/<see cref="Revolve"/> rather than hand-built B-rep — proof
/// that those two features are themselves generally correct, not just correct for the specific
/// sketches a test happens to feed them.</summary>
public static class PrimitiveSolids
{
    /// <summary>An axis-aligned box, one corner at <paramref name="origin"/>, extending
    /// <paramref name="width"/>/<paramref name="depth"/>/<paramref name="height"/> along +X/+Y/+Z.</summary>
    public static Solid Box(double width, double depth, double height, Point3? origin = null)
    {
        if (width <= 0 || depth <= 0 || height <= 0)
        {
            throw new ArgumentException("box dimensions must be positive");
        }
        Point3 o = origin ?? Point3.Origin;
        var plane = new Plane(o, Vector3.UnitZ, Vector3.UnitX);
        Profile2d rectangle = Profile2d.FromClosedLoop([
            new Line2d(new Point2(0, 0), new Point2(width, 0)),
            new Line2d(new Point2(width, 0), new Point2(width, depth)),
            new Line2d(new Point2(width, depth), new Point2(0, depth)),
            new Line2d(new Point2(0, depth), new Point2(0, 0)),
        ]);
        return Extrude.Run(rectangle, plane, height);
    }

    /// <summary>A cylinder standing on <paramref name="origin"/>, axis along +Z.</summary>
    public static Solid Cylinder(double radius, double height, Point3? origin = null)
    {
        if (radius <= 0 || height <= 0)
        {
            throw new ArgumentException("cylinder radius and height must be positive");
        }
        Point3 o = origin ?? Point3.Origin;
        var plane = new Plane(o, Vector3.UnitZ, Vector3.UnitX);
        Profile2d circle = Profile2d.FromCircle(new Circle2d(Point2.Origin, radius));
        return Extrude.Run(circle, plane, height);
    }

    /// <summary>A sphere centered at <paramref name="center"/>, built by revolving a semicircle
    /// profile (both endpoints on the revolve axis) a full 360&#176;.</summary>
    public static Solid Sphere(double radius, Point3? center = null)
    {
        if (radius <= 0)
        {
            throw new ArgumentException("sphere radius must be positive");
        }
        Point3 c = center ?? Point3.Origin;
        // Revolve around Z in the plane's own local frame; the semicircle profile runs from the
        // south pole (0,-r) through the equator (r,0) to the north pole (0,r), all in local (x,z)
        // coordinates of a plane whose own "Y" axis IS world Z (see the xAxisHint/normal choice).
        var plane = new Plane(c, Vector3.UnitY, Vector3.UnitX);
        var profile = Profile2d.FromChain([
            Arc2d.FromThreePoints(new Point2(0, -radius), new Point2(radius, 0), new Point2(0, radius)),
        ]);
        return Revolve.Run(profile, plane, Point2.Origin, Vector2.UnitY);
    }

    /// <summary>A cone (or, with <paramref name="topRadius"/> &gt; 0, a frustum) standing on
    /// <paramref name="origin"/>, axis along +Z, base radius <paramref name="baseRadius"/> at
    /// z=0 tapering to <paramref name="topRadius"/> at z=<paramref name="height"/>.</summary>
    public static Solid Cone(double baseRadius, double height, double topRadius = 0, Point3? origin = null)
    {
        if (baseRadius <= 0 || height <= 0 || topRadius < 0)
        {
            throw new ArgumentException("cone base radius and height must be positive, top radius non-negative");
        }
        Point3 o = origin ?? Point3.Origin;
        var plane = new Plane(o, Vector3.UnitY, Vector3.UnitX);

        // An open chain from one on-axis point to another (see Revolve's docs): axis-bottom (the
        // center of the base cap) -> rim-bottom (via the base cap's own radial line) -> rim-top
        // (via the slant) -> axis-top. For a true cone (topRadius == 0), "rim-top" and "axis-top"
        // are the same point, so that last segment simply degenerates away on its own -- no special
        // casing needed beyond skipping the now-zero-length top-cap segment explicitly.
        var curves = new List<ICurve2d>
        {
            new Line2d(new Point2(0, 0), new Point2(baseRadius, 0)),
            new Line2d(new Point2(baseRadius, 0), new Point2(topRadius, height)),
        };
        if (topRadius > Tolerance.Linear)
        {
            curves.Add(new Line2d(new Point2(topRadius, height), new Point2(0, height)));
        }
        return Revolve.Run(Profile2d.FromChain(curves), plane, Point2.Origin, Vector2.UnitY);
    }
}
