namespace Topolith.Geometry.Surfaces;

/// <summary>A right circular cone: u is the angle around the axis, v is signed distance along the
/// axis from <see cref="Apex"/> (the radius at parameter v is <c>v * tan(HalfAngle)</c>, so
/// <see cref="Apex"/> itself is the degenerate v = 0 row).</summary>
public sealed class ConicalSurface : ISurface
{
    public Point3 Apex { get; }
    public Vector3 Axis { get; }
    public Vector3 XAxis { get; }
    public double HalfAngle { get; }

    private readonly Vector3 _yAxis;
    private readonly double _tanHalfAngle;

    public ConicalSurface(Point3 apex, Vector3 axis, double halfAngleRadians, Vector3? xAxisHint = null,
        double vEnd = double.PositiveInfinity)
    {
        if (halfAngleRadians <= 0 || halfAngleRadians >= Math.PI / 2)
        {
            throw new ArgumentException("cone half-angle must be in (0, π/2)", nameof(halfAngleRadians));
        }
        Apex = apex;
        Axis = axis.Normalized();
        Vector3 seed = xAxisHint?.Normalized() ?? Axis.ArbitraryPerpendicular();
        Vector3 x = seed - Axis * Axis.Dot(seed);
        XAxis = (Tolerance.IsZero(x.Length) ? Axis.ArbitraryPerpendicular() : x).Normalized();
        _yAxis = Axis.Cross(XAxis).Normalized();
        HalfAngle = halfAngleRadians;
        _tanHalfAngle = Math.Tan(halfAngleRadians);
        VEnd = vEnd;
    }

    public double UStart => 0;
    public double UEnd => 2 * Math.PI;
    public double VStart => 0;
    public double VEnd { get; }
    public bool IsUClosed => true;
    public bool IsVClosed => false;

    public bool IsDegenerateAt(double u, double v) => Tolerance.IsZero(v);

    public Point3 Evaluate(double u, double v)
    {
        double radius = v * _tanHalfAngle;
        return Apex + Axis * v + XAxis * (radius * Math.Cos(u)) + _yAxis * (radius * Math.Sin(u));
    }

    public Vector3 Normal(double u, double v) => SurfaceMath.NumericNormal(Evaluate, u, Math.Max(v, 1e-3));
}
