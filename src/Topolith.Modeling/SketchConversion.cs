using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Sketch;

namespace Topolith.Modeling;

/// <summary>Snapshots solved <c>Sketch</c> entities into immutable <see cref="Geometry"/> curves —
/// the one-way bridge from the mutable, live constraint-solving layer into this module's
/// immutable modeling layer. A <see cref="SketchArc"/> is always read as sweeping
/// counter-clockwise from <see cref="SketchArc.StartPoint"/> to <see cref="SketchArc.EndPoint"/>,
/// matching <see cref="Arc2d"/>'s own convention — a sketch wanting the other sweep direction
/// should simply have created the arc with its start/end swapped.</summary>
public static class SketchConversion
{
    public static Line2d ToLine2d(this SketchLine line) => new(line.Start.ToPoint2(), line.End.ToPoint2());

    public static Circle2d ToCircle2d(this SketchCircle circle) => new(circle.Center.ToPoint2(), circle.Radius);

    public static Arc2d ToArc2d(this SketchArc arc)
    {
        Point2 center = arc.Center.ToPoint2();
        double a0 = NormalizeAngle(Math.Atan2(arc.StartPoint.Y - center.Y, arc.StartPoint.X - center.X));
        double a1 = NormalizeAngle(Math.Atan2(arc.EndPoint.Y - center.Y, arc.EndPoint.X - center.X));
        double sweep = a1 >= a0 ? a1 - a0 : a1 - a0 + 2 * Math.PI;
        return new Arc2d(center, arc.Radius, a0, a0 + sweep);
    }

    private static double NormalizeAngle(double a)
    {
        while (a < 0) a += 2 * Math.PI;
        while (a >= 2 * Math.PI) a -= 2 * Math.PI;
        return a;
    }

    internal static ICurve3d ToCurve3d(this ICurve2d curve2d, Plane plane) => curve2d switch
    {
        Line2d line => new Line3d(plane.ToWorld(line.P0), plane.ToWorld(line.P1)),
        Circle2d circle => new Circle3d(plane.ToWorld(circle.Center), plane.Normal, circle.Radius, plane.ToWorldDirection(Vector2.UnitX)),
        Arc2d arc => new Arc3d(plane.ToWorld(arc.Center), plane.Normal, arc.Radius, plane.ToWorldDirection(Vector2.UnitX), arc.StartAngle, arc.EndAngle),
        _ => throw new NotSupportedException($"unsupported profile curve type: {curve2d.GetType().Name}"),
    };
}
