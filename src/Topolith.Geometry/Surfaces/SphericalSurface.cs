namespace Topolith.Geometry.Surfaces;

/// <summary>A sphere: u is longitude around <see cref="Axis"/> (0..2π), v is latitude from the
/// south pole to the north pole (-π/2..π/2, matching the geographic convention).</summary>
public sealed class SphericalSurface : ISurface
{
    public Point3 Center { get; }
    public Vector3 Axis { get; }
    public Vector3 XAxis { get; }
    public double Radius { get; }

    private readonly Vector3 _yAxis;

    public SphericalSurface(Point3 center, double radius, Vector3? axisHint = null, Vector3? xAxisHint = null)
    {
        if (radius <= Tolerance.Linear)
        {
            throw new ArgumentException("sphere radius must be positive", nameof(radius));
        }
        Center = center;
        Radius = radius;
        Axis = (axisHint ?? Vector3.UnitZ).Normalized();
        Vector3 seed = xAxisHint?.Normalized() ?? Axis.ArbitraryPerpendicular();
        Vector3 x = seed - Axis * Axis.Dot(seed);
        XAxis = (Tolerance.IsZero(x.Length) ? Axis.ArbitraryPerpendicular() : x).Normalized();
        _yAxis = Axis.Cross(XAxis).Normalized();
    }

    public double UStart => 0;
    public double UEnd => 2 * Math.PI;
    public double VStart => -Math.PI / 2;
    public double VEnd => Math.PI / 2;
    public bool IsUClosed => true;
    public bool IsVClosed => false;

    public bool IsDegenerateAt(double u, double v) =>
        Tolerance.AreEqual(v, VStart, Tolerance.Angular) || Tolerance.AreEqual(v, VEnd, Tolerance.Angular);

    public Point3 Evaluate(double u, double v)
    {
        double ringRadius = Radius * Math.Cos(v);
        double height = Radius * Math.Sin(v);
        return Center + Axis * height + XAxis * (ringRadius * Math.Cos(u)) + _yAxis * (ringRadius * Math.Sin(u));
    }

    public Vector3 Normal(double u, double v) => (Evaluate(u, v) - Center).Normalized();
}
