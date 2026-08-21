namespace Topolith.Geometry.Curves;

/// <summary>A circular arc in 3D — see <see cref="Circle3d"/> for the (center, normal, xAxis)
/// convention, and <see cref="Arc2d"/> for why the sweep is always counter-clockwise from
/// <see cref="StartAngle"/> to <see cref="EndAngle"/> with <c>EndAngle &gt; StartAngle</c>.</summary>
public sealed class Arc3d : ICurve3d
{
    public Point3 Center { get; }
    public Vector3 Normal { get; }
    public Vector3 XAxis { get; }
    public double Radius { get; }
    public double StartAngle { get; }
    public double EndAngle { get; }

    private readonly Vector3 _yAxis;

    public Arc3d(Point3 center, Vector3 normal, double radius, Vector3 xAxisHint, double startAngle, double endAngle)
    {
        if (radius <= Tolerance.Linear)
        {
            throw new ArgumentException("arc radius must be positive", nameof(radius));
        }
        if (endAngle <= startAngle)
        {
            throw new ArgumentException("endAngle must sweep counter-clockwise past startAngle");
        }
        Center = center;
        Normal = normal.Normalized();
        Vector3 x = xAxisHint - Normal * Normal.Dot(xAxisHint);
        XAxis = (Tolerance.IsZero(x.Length) ? Normal.ArbitraryPerpendicular() : x).Normalized();
        _yAxis = Normal.Cross(XAxis).Normalized();
        Radius = radius;
        StartAngle = startAngle;
        EndAngle = endAngle;
    }

    public double ParamStart => StartAngle;
    public double ParamEnd => EndAngle;
    public bool IsClosed => false;
    public double Length => Radius * (EndAngle - StartAngle);

    public Box3 BoundingBox
    {
        get
        {
            var box = Box3.Empty.Union(Evaluate(StartAngle)).Union(Evaluate(EndAngle));
            int samples = Math.Max(4, (int)Math.Ceiling((EndAngle - StartAngle) / (Math.PI / 8)));
            for (int i = 0; i <= samples; i++)
            {
                box = box.Union(Evaluate(StartAngle + (EndAngle - StartAngle) * i / samples));
            }
            return box;
        }
    }

    public Point3 Evaluate(double t) => Center + XAxis * (Radius * Math.Cos(t)) + _yAxis * (Radius * Math.Sin(t));

    public Vector3 Tangent(double t) => (XAxis * -Math.Sin(t) + _yAxis * Math.Cos(t)).Normalized();
}
