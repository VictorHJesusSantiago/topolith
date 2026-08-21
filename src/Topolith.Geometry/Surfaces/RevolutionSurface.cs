using Topolith.Geometry.Curves;

namespace Topolith.Geometry.Surfaces;

/// <summary>The surface swept by revolving an arbitrary 3D profile curve around an axis —
/// <c>Modeling.Revolve</c> builds one of these per boundary edge of a sketch profile. <c>u</c> is
/// the wrapped profile curve's own parameter; <c>v</c> is the sweep angle in radians, from
/// <see cref="AngleStart"/> to <see cref="AngleEnd"/>.</summary>
public sealed class RevolutionSurface : ISurface
{
    public ICurve3d Profile { get; }
    public Point3 AxisOrigin { get; }
    public Vector3 AxisDirection { get; }
    public double AngleStart { get; }
    public double AngleEnd { get; }

    public RevolutionSurface(ICurve3d profile, Point3 axisOrigin, Vector3 axisDirection, double angleStart, double angleEnd)
    {
        if (angleEnd <= angleStart)
        {
            throw new ArgumentException("angleEnd must be greater than angleStart");
        }
        Profile = profile;
        AxisOrigin = axisOrigin;
        AxisDirection = axisDirection.Normalized();
        AngleStart = angleStart;
        AngleEnd = angleEnd;
    }

    public double UStart => Profile.ParamStart;
    public double UEnd => Profile.ParamEnd;
    public double VStart => AngleStart;
    public double VEnd => AngleEnd;
    public bool IsUClosed => Profile.IsClosed;
    public bool IsVClosed => Tolerance.AreEqual(AngleEnd - AngleStart, 2 * Math.PI, Tolerance.Angular);

    public bool IsDegenerateAt(double u, double v)
    {
        Point3 p = Profile.Evaluate(u);
        Vector3 radial = (p - AxisOrigin) - AxisDirection * AxisDirection.Dot(p - AxisOrigin);
        return Tolerance.IsZero(radial.Length);
    }

    public Point3 Evaluate(double u, double v)
    {
        Point3 profilePoint = Profile.Evaluate(u);
        Matrix4 rotation = Matrix4.Translation(Point3.Origin - AxisOrigin)
            .Then(Matrix4.Rotation(AxisDirection, v))
            .Then(Matrix4.Translation(AxisOrigin - Point3.Origin));
        return rotation.Transform(profilePoint);
    }

    public Vector3 Normal(double u, double v) => SurfaceMath.NumericNormal(Evaluate, u, v);
}
