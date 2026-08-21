namespace Topolith.Geometry.Curves;

/// <summary>A circular arc from <see cref="StartAngle"/> to <see cref="EndAngle"/> (radians),
/// always sweeping counter-clockwise from start to end — a clockwise-looking arc is represented by
/// an end angle greater than <c>2π</c> past the start rather than a negative sweep, so
/// <see cref="ParamEnd"/> &gt; <see cref="ParamStart"/> always holds and every consumer can assume
/// a monotonically increasing parameter.</summary>
public sealed class Arc2d : ICurve2d
{
    public Point2 Center { get; }
    public double Radius { get; }
    public double StartAngle { get; }
    public double EndAngle { get; }

    public Arc2d(Point2 center, double radius, double startAngle, double endAngle)
    {
        if (radius <= Tolerance.Linear)
        {
            throw new ArgumentException("arc radius must be positive", nameof(radius));
        }
        if (endAngle <= startAngle)
        {
            throw new ArgumentException("endAngle must sweep counter-clockwise past startAngle");
        }
        Center = center;
        Radius = radius;
        StartAngle = startAngle;
        EndAngle = endAngle;
    }

    public static Arc2d FromThreePoints(Point2 start, Point2 mid, Point2 end)
    {
        // Circumcenter of the three points via the perpendicular-bisector intersection, solved
        // directly rather than via two Line2d intersections to avoid the degenerate-direction edge
        // case when a bisector happens to be axis-aligned.
        double ax = start.X, ay = start.Y;
        double bx = mid.X, by = mid.Y;
        double cx = end.X, cy = end.Y;
        double d = 2 * (ax * (by - cy) + bx * (cy - ay) + cx * (ay - by));
        if (Tolerance.IsZero(d))
        {
            throw new ArgumentException("the three points are collinear; no arc passes through them");
        }
        double ux = ((ax * ax + ay * ay) * (by - cy) + (bx * bx + by * by) * (cy - ay) + (cx * cx + cy * cy) * (ay - by)) / d;
        double uy = ((ax * ax + ay * ay) * (cx - bx) + (bx * bx + by * by) * (ax - cx) + (cx * cx + cy * cy) * (bx - ax)) / d;
        var center = new Point2(ux, uy);
        double radius = center.DistanceTo(start);

        double a0 = NormalizeAngle(Math.Atan2(start.Y - uy, start.X - ux));
        double aMid = NormalizeAngle(Math.Atan2(mid.Y - uy, mid.X - ux));
        double a1 = NormalizeAngle(Math.Atan2(end.Y - uy, end.X - ux));

        // Choose the sweep direction (CCW from a0) that actually passes through aMid.
        double sweepToEnd = a1 >= a0 ? a1 - a0 : a1 - a0 + 2 * Math.PI;
        double sweepToMid = aMid >= a0 ? aMid - a0 : aMid - a0 + 2 * Math.PI;
        if (sweepToMid > sweepToEnd)
        {
            // The short way around doesn't pass through mid -- go the long way instead.
            sweepToEnd += 2 * Math.PI;
        }
        return new Arc2d(center, radius, a0, a0 + sweepToEnd);
    }

    private static double NormalizeAngle(double a)
    {
        while (a < 0) a += 2 * Math.PI;
        while (a >= 2 * Math.PI) a -= 2 * Math.PI;
        return a;
    }

    public double ParamStart => StartAngle;
    public double ParamEnd => EndAngle;
    public bool IsClosed => false;
    public double Length => Radius * (EndAngle - StartAngle);

    public Box2 BoundingBox
    {
        get
        {
            var box = Box2.Empty.Union(Evaluate(StartAngle)).Union(Evaluate(EndAngle));
            // The extreme points of the full circle (angle = 0, π/2, π, 3π/2) only bound the arc's
            // box if the arc actually sweeps past them.
            for (int k = 0; k < 4; k++)
            {
                double a = k * Math.PI / 2;
                double normalized = a;
                while (normalized < StartAngle) normalized += 2 * Math.PI;
                if (normalized <= EndAngle)
                {
                    box = box.Union(Evaluate(normalized));
                }
            }
            return box;
        }
    }

    public Point2 Evaluate(double t) => new(Center.X + Radius * Math.Cos(t), Center.Y + Radius * Math.Sin(t));

    public Vector2 Tangent(double t) => new(-Math.Sin(t), Math.Cos(t));

    public double SignedDistanceTo(Point2 point) => Center.DistanceTo(point) - Radius;

    public double MidAngle => (StartAngle + EndAngle) / 2;
}
