namespace Topolith.Geometry.Surfaces;

/// <summary>
/// A parametric surface over (u, v) — every B-rep <c>Face</c>'s geometry is one of these. The
/// kernel supports exactly the analytic primitive surfaces (<see cref="PlaneSurface"/>,
/// <see cref="CylindricalSurface"/>, <see cref="ConicalSurface"/>, <see cref="SphericalSurface"/>,
/// <see cref="ToroidalSurface"/>) plus two general-purpose <em>swept</em> surfaces
/// (<see cref="LinearExtrusionSurface"/>, <see cref="RevolutionSurface"/>) that wrap an arbitrary
/// profile curve — which is what lets <c>Modeling.Extrude</c>/<c>Modeling.Revolve</c> produce a
/// correct side-face surface for a sketch profile made of lines and arcs without needing a full
/// NURBS surface representation. A profile built from anything other than lines/arcs/circles is
/// out of this kernel's stated scope (see <c>docs/ROADMAP.md</c>).
/// </summary>
public interface ISurface
{
    double UStart { get; }
    double UEnd { get; }
    double VStart { get; }
    double VEnd { get; }
    bool IsUClosed { get; }
    bool IsVClosed { get; }

    Point3 Evaluate(double u, double v);

    /// <summary>Unit normal at (u, v), in the fixed direction <c>&#8706;P/&#8706;u &#215; &#8706;P/&#8706;v</c>
    /// gives for this surface's own parametrization — <em>not</em> necessarily outward for any
    /// particular solid a face built on this surface happens to bound. Establishing "outward for
    /// this usage" is the B-rep <c>Face</c> wrapper's job (its <c>Orientation</c> flag says whether
    /// to use this normal as-is or reversed), the same separation of concerns real B-rep kernels
    /// draw between a surface's intrinsic geometry and how a particular face uses it.</summary>
    Vector3 Normal(double u, double v);

    /// <summary>True if every point at this <paramref name="u"/>/<paramref name="v"/> value is
    /// truly flat/degenerate to a single point (e.g. a cone's apex, u=UStart on any swept surface
    /// whose profile starts on the axis) — the tessellator collapses such a row to avoid emitting
    /// zero-area triangles.</summary>
    bool IsDegenerateAt(double u, double v) => false;
}
