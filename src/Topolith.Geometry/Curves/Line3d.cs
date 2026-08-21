namespace Topolith.Geometry.Curves;

public sealed class Line3d : ICurve3d
{
    public Point3 P0 { get; }
    public Point3 P1 { get; }

    public Line3d(Point3 p0, Point3 p1)
    {
        if (p0.EqualsApprox(p1))
        {
            throw new ArgumentException("a line segment requires two distinct points");
        }
        P0 = p0;
        P1 = p1;
    }

    public double ParamStart => 0;
    public double ParamEnd => P0.DistanceTo(P1);
    public bool IsClosed => false;
    public double Length => ParamEnd;
    public Box3 BoundingBox => Box3.Empty.Union(P0).Union(P1);

    public Vector3 Direction => (P1 - P0).Normalized();

    public Point3 Evaluate(double t) => P0 + Direction * t;

    public Vector3 Tangent(double t) => Direction;
}
