namespace Topolith.Geometry.Curves;

/// <summary>A full circle in 3D, defined by the same (center, normal, reference-U-direction)
/// convention a <see cref="Plane"/> uses — angle 0 points along <see cref="XAxis"/>, angle π/2
/// along <c>normal × xAxis</c>.</summary>
public sealed class Circle3d : ICurve3d
{
    public Point3 Center { get; }
    public Vector3 Normal { get; }
    public Vector3 XAxis { get; }
    public double Radius { get; }

    private readonly Vector3 _yAxis;

    public Circle3d(Point3 center, Vector3 normal, double radius, Vector3? xAxisHint = null)
    {
        if (radius <= Tolerance.Linear)
        {
            throw new ArgumentException("circle radius must be positive", nameof(radius));
        }
        Center = center;
        Normal = normal.Normalized();
        Vector3 seed = xAxisHint?.Normalized() ?? Normal.ArbitraryPerpendicular();
        Vector3 x = seed - Normal * Normal.Dot(seed);
        XAxis = (Tolerance.IsZero(x.Length) ? Normal.ArbitraryPerpendicular() : x).Normalized();
        _yAxis = Normal.Cross(XAxis).Normalized();
        Radius = radius;
    }

    public double ParamStart => 0;
    public double ParamEnd => 2 * Math.PI;
    public bool IsClosed => true;
    public double Length => 2 * Math.PI * Radius;

    public Box3 BoundingBox
    {
        get
        {
            // Sample the full circle densely for a (slightly conservative) box -- exact analytic
            // extrema exist but this is far simpler and BoundingBox is only used for broad-phase
            // rejection, where a little slack costs nothing.
            var box = Box3.Empty;
            for (int i = 0; i < 32; i++)
            {
                box = box.Union(Evaluate(2 * Math.PI * i / 32));
            }
            return box;
        }
    }

    public Point3 Evaluate(double t) => Center + XAxis * (Radius * Math.Cos(t)) + _yAxis * (Radius * Math.Sin(t));

    public Vector3 Tangent(double t) => (XAxis * -Math.Sin(t) + _yAxis * Math.Cos(t)).Normalized();
}
