using Topolith.Geometry.Curves;

namespace Topolith.Geometry.Surfaces;

/// <summary>The side surface swept by translating an arbitrary 3D profile curve along a fixed
/// direction — <c>Modeling.Extrude</c> builds one of these per boundary edge of a sketch profile.
/// <c>u</c> is the wrapped profile curve's own parameter; <c>v</c> is world-space distance along
/// the extrusion direction, from 0 (the original profile) to <see cref="Distance"/> (the far cap).</summary>
public sealed class LinearExtrusionSurface : ISurface
{
    public ICurve3d Profile { get; }
    public Vector3 Direction { get; }
    public double Distance { get; }

    public LinearExtrusionSurface(ICurve3d profile, Vector3 extrusionVector)
    {
        if (Tolerance.IsZero(extrusionVector.Length))
        {
            throw new ArgumentException("extrusion vector must be non-zero", nameof(extrusionVector));
        }
        Profile = profile;
        Distance = extrusionVector.Length;
        Direction = extrusionVector.Normalized();
    }

    public double UStart => Profile.ParamStart;
    public double UEnd => Profile.ParamEnd;
    public double VStart => 0;
    public double VEnd => Distance;
    public bool IsUClosed => Profile.IsClosed;
    public bool IsVClosed => false;

    public Point3 Evaluate(double u, double v) => Profile.Evaluate(u) + Direction * v;

    public Vector3 Normal(double u, double v) => SurfaceMath.NumericNormal(Evaluate, u, v);
}
