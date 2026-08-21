namespace Topolith.Geometry.Curves;

/// <summary>
/// A parametric curve in the sketch plane, evaluable over its own natural parameter domain
/// (<see cref="ParamStart"/>..<see cref="ParamEnd"/>) — arc-length for <see cref="Line2d"/>, angle
/// in radians for <see cref="Circle2d"/>/<see cref="Arc2d"/>. Every sketch entity and every 2D edge
/// (DXF export, sketch constraint geometry) implements this one interface, so the constraint
/// solver and exporters never need to switch on concrete curve type to ask "where is this at
/// parameter t" or "which way is it pointing there."
/// </summary>
public interface ICurve2d
{
    double ParamStart { get; }
    double ParamEnd { get; }
    bool IsClosed { get; }
    double Length { get; }
    Box2 BoundingBox { get; }

    Point2 Evaluate(double t);

    /// <summary>Unit tangent at parameter <paramref name="t"/>, in the direction of increasing t.</summary>
    Vector2 Tangent(double t);

    Point2 Start => Evaluate(ParamStart);
    Point2 End => IsClosed ? Evaluate(ParamStart) : Evaluate(ParamEnd);

    /// <summary>The signed perpendicular distance from <paramref name="point"/> to the closest
    /// point on this curve, positive on the side <see cref="Tangent"/> rotated +90&#176; points
    /// toward — used by the constraint solver's point-on-curve and tangency residuals.</summary>
    double SignedDistanceTo(Point2 point);
}
