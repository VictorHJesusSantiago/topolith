namespace Topolith.Geometry.Surfaces;

/// <summary>A circular cylinder: u is the angle (radians) around the axis, v is signed distance
/// along the axis from <see cref="Origin"/>. Unbounded in v by default (a pure infinite-cylinder
/// primitive is a legitimate thing to construct and test in isolation), but <c>Modeling</c> always
/// passes an explicit, finite <paramref name="vStart"/>/<paramref name="vEnd"/> for any surface
/// that actually becomes a B-rep face — see <see cref="ISurface.VStart"/>/<see cref="VEnd"/>'s use
/// by <c>Meshing.SurfaceTessellator</c>, which needs a genuinely finite domain to grid over.</summary>
public sealed class CylindricalSurface : ISurface
{
    public Point3 Origin { get; }
    public Vector3 Axis { get; }
    public Vector3 XAxis { get; }
    public double Radius { get; }

    private readonly Vector3 _yAxis;

    public CylindricalSurface(Point3 origin, Vector3 axis, double radius, Vector3? xAxisHint = null,
        double vStart = double.NegativeInfinity, double vEnd = double.PositiveInfinity)
    {
        if (radius <= Tolerance.Linear)
        {
            throw new ArgumentException("cylinder radius must be positive", nameof(radius));
        }
        Origin = origin;
        Axis = axis.Normalized();
        Vector3 seed = xAxisHint?.Normalized() ?? Axis.ArbitraryPerpendicular();
        Vector3 x = seed - Axis * Axis.Dot(seed);
        XAxis = (Tolerance.IsZero(x.Length) ? Axis.ArbitraryPerpendicular() : x).Normalized();
        _yAxis = Axis.Cross(XAxis).Normalized();
        Radius = radius;
        VStart = vStart;
        VEnd = vEnd;
    }

    public double UStart => 0;
    public double UEnd => 2 * Math.PI;
    public double VStart { get; }
    public double VEnd { get; }
    public bool IsUClosed => true;
    public bool IsVClosed => false;

    public Point3 Evaluate(double u, double v) =>
        Origin + Axis * v + XAxis * (Radius * Math.Cos(u)) + _yAxis * (Radius * Math.Sin(u));

    public Vector3 Normal(double u, double v) => (XAxis * Math.Cos(u) + _yAxis * Math.Sin(u)).Normalized();
}
