namespace Topolith.Geometry.Surfaces;

/// <summary>An unbounded plane, parametrized directly by the <see cref="Geometry.Plane"/>'s own
/// (u, v) — the surface geometry of every flat face (sketch caps, box sides). The actual finite
/// extent of a face comes from its boundary wire, not from this surface's own domain, so
/// <see cref="UStart"/>/<see cref="UEnd"/>/etc. are placeholders wide enough to cover any
/// realistic part; the tessellator always clips to the wire, never to these bounds.</summary>
public sealed class PlaneSurface : ISurface
{
    public Plane Plane { get; }

    public PlaneSurface(Plane plane)
    {
        Plane = plane;
    }

    public double UStart => double.NegativeInfinity;
    public double UEnd => double.PositiveInfinity;
    public double VStart => double.NegativeInfinity;
    public double VEnd => double.PositiveInfinity;
    public bool IsUClosed => false;
    public bool IsVClosed => false;

    public Point3 Evaluate(double u, double v) => Plane.ToWorld(new Point2(u, v));

    public Vector3 Normal(double u, double v) => Plane.Normal;
}
