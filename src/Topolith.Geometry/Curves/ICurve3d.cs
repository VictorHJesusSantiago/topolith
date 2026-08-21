namespace Topolith.Geometry.Curves;

/// <summary>The 3D counterpart to <see cref="ICurve2d"/> — every B-rep <c>Edge</c>'s geometry is
/// one of these. A 3D edge is most often produced by mapping a 2D sketch curve through a
/// <see cref="Plane"/> (<see cref="Line2d"/> -&gt; <see cref="Line3d"/>, etc.), but solid
/// primitives (a cylinder's circular edges) construct these directly.</summary>
public interface ICurve3d
{
    double ParamStart { get; }
    double ParamEnd { get; }
    bool IsClosed { get; }
    double Length { get; }
    Box3 BoundingBox { get; }

    Point3 Evaluate(double t);

    Vector3 Tangent(double t);

    Point3 Start => Evaluate(ParamStart);
    Point3 End => IsClosed ? Evaluate(ParamStart) : Evaluate(ParamEnd);
}
