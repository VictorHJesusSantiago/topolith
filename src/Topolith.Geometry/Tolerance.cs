namespace Topolith.Geometry;

/// <summary>
/// The single source of truth for "how close is close enough" throughout the kernel. Every other
/// module (topology, meshing, boolean operations, the constraint solver) compares floating-point
/// quantities against one of these constants rather than inventing its own epsilon — a kernel with
/// a dozen different ad-hoc tolerances is how real CAD systems end up with topology that is "closed"
/// under one check and "has a gap" under another. <see cref="Linear"/> is in the kernel's working
/// units (millimeters, by convention); <see cref="Angular"/> is in radians.
/// </summary>
public static class Tolerance
{
    /// <summary>Two points closer than this are considered coincident. 1e-6 mm — tight enough that
    /// no realistic part geometry produces a false coincidence, loose enough to absorb the rounding
    /// error accumulated by a chain of double-precision transforms.</summary>
    public const double Linear = 1e-6;

    /// <summary>Two directions/angles within this many radians are considered equal (~0.0057 degrees).</summary>
    public const double Angular = 1e-5;

    /// <summary>Used specifically by the mesh chord-height tessellation criterion (see
    /// <c>Meshing.SurfaceTessellator</c>) — the maximum allowed deviation between a triangulated
    /// facet and the true curved surface it approximates. Coarser than <see cref="Linear"/> on
    /// purpose: mesh fidelity is a display/export concern, not a topological-validity one.</summary>
    public const double MeshChordHeight = 0.01;

    public static bool AreEqual(double a, double b, double epsilon = Linear) => Math.Abs(a - b) <= epsilon;

    public static bool IsZero(double a, double epsilon = Linear) => Math.Abs(a) <= epsilon;

    public static int Compare(double a, double b, double epsilon = Linear)
    {
        double delta = a - b;
        if (delta > epsilon) return 1;
        if (delta < -epsilon) return -1;
        return 0;
    }
}
