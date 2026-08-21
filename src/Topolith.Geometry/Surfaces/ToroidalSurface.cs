namespace Topolith.Geometry.Surfaces;

/// <summary>A torus: u sweeps around the main axis (the "donut" direction), v sweeps around the
/// tube cross-section.</summary>
public sealed class ToroidalSurface : ISurface
{
    public Point3 Center { get; }
    public Vector3 Axis { get; }
    public Vector3 XAxis { get; }
    public double MajorRadius { get; }
    public double MinorRadius { get; }

    private readonly Vector3 _yAxis;

    public ToroidalSurface(Point3 center, Vector3 axis, double majorRadius, double minorRadius, Vector3? xAxisHint = null)
    {
        if (minorRadius <= Tolerance.Linear || majorRadius <= minorRadius)
        {
            throw new ArgumentException("require 0 < minorRadius < majorRadius");
        }
        Center = center;
        Axis = axis.Normalized();
        Vector3 seed = xAxisHint?.Normalized() ?? Axis.ArbitraryPerpendicular();
        Vector3 x = seed - Axis * Axis.Dot(seed);
        XAxis = (Tolerance.IsZero(x.Length) ? Axis.ArbitraryPerpendicular() : x).Normalized();
        _yAxis = Axis.Cross(XAxis).Normalized();
        MajorRadius = majorRadius;
        MinorRadius = minorRadius;
    }

    public double UStart => 0;
    public double UEnd => 2 * Math.PI;
    public double VStart => 0;
    public double VEnd => 2 * Math.PI;
    public bool IsUClosed => true;
    public bool IsVClosed => true;

    public Point3 Evaluate(double u, double v)
    {
        double ringRadius = MajorRadius + MinorRadius * Math.Cos(v);
        Point3 ringCenter = Center + XAxis * (ringRadius * Math.Cos(u)) + _yAxis * (ringRadius * Math.Sin(u));
        return ringCenter + Axis * (MinorRadius * Math.Sin(v));
    }

    public Vector3 Normal(double u, double v) => SurfaceMath.NumericNormal(Evaluate, u, v);
}
