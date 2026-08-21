namespace Topolith.Geometry.Surfaces;

/// <summary>Shared helper for the surface types whose normal has no simple closed form worth
/// hand-deriving (<see cref="ConicalSurface"/>, <see cref="SphericalSurface"/>,
/// <see cref="ToroidalSurface"/>, and the two swept surfaces) — central-difference partial
/// derivatives, crossed and normalized. <see cref="PlaneSurface"/> and <see cref="CylindricalSurface"/>
/// use exact closed-form normals instead since they're genuinely simpler to just write down.</summary>
internal static class SurfaceMath
{
    private const double Step = 1e-6;

    public static Vector3 NumericNormal(Func<double, double, Point3> evaluate, double u, double v)
    {
        Point3 pu0 = evaluate(u - Step, v);
        Point3 pu1 = evaluate(u + Step, v);
        Point3 pv0 = evaluate(u, v - Step);
        Point3 pv1 = evaluate(u, v + Step);
        Vector3 dPdu = (pu1 - pu0) / (2 * Step);
        Vector3 dPdv = (pv1 - pv0) / (2 * Step);
        return dPdu.Cross(dPdv).Normalized();
    }
}
