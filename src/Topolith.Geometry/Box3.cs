namespace Topolith.Geometry;

/// <summary>Axis-aligned bounding box in 3D — used by meshing and the mesh-boolean BSP build as a
/// cheap broad-phase reject before any exact triangle-triangle test.</summary>
public readonly struct Box3
{
    public Point3 Min { get; }
    public Point3 Max { get; }

    public Box3(Point3 min, Point3 max)
    {
        Min = min;
        Max = max;
    }

    public static Box3 Empty { get; } = new(
        new Point3(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity),
        new Point3(double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity));

    public bool IsEmpty => Min.X > Max.X || Min.Y > Max.Y || Min.Z > Max.Z;

    public Point3 Center => new((Min.X + Max.X) / 2, (Min.Y + Max.Y) / 2, (Min.Z + Max.Z) / 2);

    public Vector3 Size => Max - Min;

    public Box3 Union(Point3 p) => new(
        new Point3(Math.Min(Min.X, p.X), Math.Min(Min.Y, p.Y), Math.Min(Min.Z, p.Z)),
        new Point3(Math.Max(Max.X, p.X), Math.Max(Max.Y, p.Y), Math.Max(Max.Z, p.Z)));

    public Box3 Union(Box3 other) => IsEmpty ? other : other.IsEmpty ? this : new Box3(
        new Point3(Math.Min(Min.X, other.Min.X), Math.Min(Min.Y, other.Min.Y), Math.Min(Min.Z, other.Min.Z)),
        new Point3(Math.Max(Max.X, other.Max.X), Math.Max(Max.Y, other.Max.Y), Math.Max(Max.Z, other.Max.Z)));

    public bool Overlaps(Box3 other, double tolerance = Tolerance.Linear) =>
        Min.X <= other.Max.X + tolerance && Max.X >= other.Min.X - tolerance &&
        Min.Y <= other.Max.Y + tolerance && Max.Y >= other.Min.Y - tolerance &&
        Min.Z <= other.Max.Z + tolerance && Max.Z >= other.Min.Z - tolerance;
}
