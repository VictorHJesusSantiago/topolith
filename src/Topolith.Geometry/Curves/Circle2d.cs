namespace Topolith.Geometry.Curves;

/// <summary>A full circle, parametrized by angle in radians over [0, 2π), counter-clockwise from
/// the +U axis of whatever plane it's embedded in.</summary>
public sealed class Circle2d : ICurve2d
{
    public Point2 Center { get; }
    public double Radius { get; }

    public Circle2d(Point2 center, double radius)
    {
        if (radius <= Tolerance.Linear)
        {
            throw new ArgumentException("circle radius must be positive", nameof(radius));
        }
        Center = center;
        Radius = radius;
    }

    public double ParamStart => 0;
    public double ParamEnd => 2 * Math.PI;
    public bool IsClosed => true;
    public double Length => 2 * Math.PI * Radius;
    public Box2 BoundingBox => new(
        new Point2(Center.X - Radius, Center.Y - Radius),
        new Point2(Center.X + Radius, Center.Y + Radius));

    public Point2 Evaluate(double t) => new(Center.X + Radius * Math.Cos(t), Center.Y + Radius * Math.Sin(t));

    public Vector2 Tangent(double t) => new(-Math.Sin(t), Math.Cos(t));

    public double SignedDistanceTo(Point2 point) => Center.DistanceTo(point) - Radius;

    /// <summary>The angle (in [0, 2π)) at which <paramref name="point"/>'s radial projection lands
    /// on this circle.</summary>
    public double AngleOf(Point2 point)
    {
        double a = Math.Atan2(point.Y - Center.Y, point.X - Center.X);
        return a < 0 ? a + 2 * Math.PI : a;
    }
}
