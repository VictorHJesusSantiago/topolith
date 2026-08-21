namespace Topolith.Geometry;

/// <summary>
/// A located plane in 3D space: an origin plus an orthonormal (U, V, Normal) frame. This is what
/// every <c>Sketch</c> is drawn on — sketch coordinates are always the plane's own (u, v), and
/// <see cref="ToWorld(Point2)"/>/<see cref="ToLocal(Point3)"/> are the two directions of the
/// mapping every downstream feature (extrude, revolve) needs to place 2D sketch geometry into the
/// 3D model.
/// </summary>
public readonly struct Plane
{
    public Point3 Origin { get; }
    public Vector3 U { get; }
    public Vector3 V { get; }
    public Vector3 Normal { get; }

    public Plane(Point3 origin, Vector3 normal, Vector3? uHint = null)
    {
        Origin = origin;
        Normal = normal.Normalized();
        Vector3 seed = uHint?.Normalized() ?? Normal.ArbitraryPerpendicular();
        // Gram-Schmidt: project the seed U direction to be exactly orthogonal to the normal, in
        // case the caller's hint wasn't already perpendicular.
        Vector3 u = (seed - Normal * Normal.Dot(seed));
        if (Tolerance.IsZero(u.Length))
        {
            u = Normal.ArbitraryPerpendicular();
        }
        U = u.Normalized();
        V = Normal.Cross(U).Normalized();
    }

    public static readonly Plane XY = new(Point3.Origin, Vector3.UnitZ, Vector3.UnitX);
    public static readonly Plane XZ = new(Point3.Origin, -Vector3.UnitY, Vector3.UnitX);
    public static readonly Plane YZ = new(Point3.Origin, Vector3.UnitX, Vector3.UnitY);

    public Matrix4 ToWorldTransform() => Matrix4.FromFrame(Origin, U, V, Normal);

    public Point3 ToWorld(Point2 local) => Origin + U * local.X + V * local.Y;

    public Vector3 ToWorldDirection(Vector2 localDirection) => U * localDirection.X + V * localDirection.Y;

    /// <summary>Projects a 3D point onto this plane and returns its (u, v) coordinates — the
    /// projection, not an exact inverse, so a point already off the plane silently snaps onto it
    /// rather than throwing. Callers that need to know whether a point actually lies on the plane
    /// should check <see cref="SignedDistanceTo"/> first.</summary>
    public Point2 ToLocal(Point3 world)
    {
        Vector3 d = world - Origin;
        return new Point2(d.Dot(U), d.Dot(V));
    }

    public double SignedDistanceTo(Point3 world) => (world - Origin).Dot(Normal);

    public bool Contains(Point3 world, double epsilon = Tolerance.Linear) =>
        Tolerance.IsZero(SignedDistanceTo(world), epsilon);

    public Plane Translated(Vector3 offset) => new(Origin + offset, Normal, U);

    public Plane Flipped() => new(Origin, -Normal, U);
}
