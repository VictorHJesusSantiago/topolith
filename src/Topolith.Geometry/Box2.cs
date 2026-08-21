namespace Topolith.Geometry;

/// <summary>Axis-aligned bounding box in 2D — used by the sketch solver and DXF export for extent
/// queries, and as a cheap reject test before an exact 2D curve-curve intersection.</summary>
public readonly struct Box2
{
    public Point2 Min { get; }
    public Point2 Max { get; }

    public Box2(Point2 min, Point2 max)
    {
        Min = min;
        Max = max;
    }

    public static Box2 Empty { get; } = new(
        new Point2(double.PositiveInfinity, double.PositiveInfinity),
        new Point2(double.NegativeInfinity, double.NegativeInfinity));

    public bool IsEmpty => Min.X > Max.X || Min.Y > Max.Y;

    public Box2 Union(Point2 p) => new(
        new Point2(Math.Min(Min.X, p.X), Math.Min(Min.Y, p.Y)),
        new Point2(Math.Max(Max.X, p.X), Math.Max(Max.Y, p.Y)));

    public Box2 Union(Box2 other) => IsEmpty ? other : other.IsEmpty ? this : new Box2(
        new Point2(Math.Min(Min.X, other.Min.X), Math.Min(Min.Y, other.Min.Y)),
        new Point2(Math.Max(Max.X, other.Max.X), Math.Max(Max.Y, other.Max.Y)));

    public bool Overlaps(Box2 other, double tolerance = Tolerance.Linear) =>
        Min.X <= other.Max.X + tolerance && Max.X >= other.Min.X - tolerance &&
        Min.Y <= other.Max.Y + tolerance && Max.Y >= other.Min.Y - tolerance;

    public bool Contains(Point2 p, double tolerance = Tolerance.Linear) =>
        p.X >= Min.X - tolerance && p.X <= Max.X + tolerance &&
        p.Y >= Min.Y - tolerance && p.Y <= Max.Y + tolerance;
}
