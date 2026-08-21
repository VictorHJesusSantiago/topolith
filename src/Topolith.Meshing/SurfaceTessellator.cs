using Topolith.Geometry;
using Topolith.Geometry.Surfaces;

namespace Topolith.Meshing;

/// <summary>
/// Tessellates a curved <see cref="ISurface"/> over an explicit rectangular (u, v) domain via
/// adaptive recursive quad subdivision — starting from a coarse grid, each cell is split into 4
/// whenever the true surface point at its center deviates from the flat bilinear interpolation of
/// its 4 corners by more than <see cref="Tolerance.MeshChordHeight"/>, down to
/// <see cref="MaxDepth"/> levels. This one algorithm handles every curved surface type uniformly
/// (a cylinder's constant curvature, a cone's radius-varying curvature, a sphere's two-directional
/// curvature) with no per-type special-casing, at the cost of being purely local/greedy rather than
/// globally optimal — a real production tessellator amortizes shared edges between adjacent cells
/// to avoid tiny cracks at a subdivision boundary; this one accepts the (visually negligible, since
/// both sides converge to the same true surface) inconsistency in exchange for a much simpler
/// implementation. See <c>docs/ROADMAP.md</c>.
///
/// <para>Only usable for the two families of curved surface this kernel actually produces
/// (<see cref="CylindricalSurface"/>/<see cref="ConicalSurface"/>/<see cref="SphericalSurface"/>/
/// <see cref="ToroidalSurface"/> primitives, and the general <see cref="LinearExtrusionSurface"/>/
/// <see cref="RevolutionSurface"/> sweeps) — every one of these has a boundary wire that traces
/// exactly its own rectangular parametric domain, which is what makes grid tessellation directly
/// from the surface's own bounds correct without any 2D trimming step. A <see cref="PlaneSurface"/>
/// face's boundary is an arbitrary sketch profile shape instead, so it goes through
/// <see cref="PlanarFaceTessellator"/> instead of this class.</para>
/// </summary>
public static class SurfaceTessellator
{
    private const int MaxDepth = 6;
    private const int BaseDivisions = 4;

    public static Mesh TessellateGrid(ISurface surface, double uStart, double uEnd, double vStart, double vEnd)
    {
        var mesh = new Mesh();
        for (int i = 0; i < BaseDivisions; i++)
        {
            double u0 = Lerp(uStart, uEnd, (double)i / BaseDivisions);
            double u1 = Lerp(uStart, uEnd, (double)(i + 1) / BaseDivisions);
            for (int j = 0; j < BaseDivisions; j++)
            {
                double v0 = Lerp(vStart, vEnd, (double)j / BaseDivisions);
                double v1 = Lerp(vStart, vEnd, (double)(j + 1) / BaseDivisions);
                SubdivideCell(surface, u0, u1, v0, v1, MaxDepth, mesh);
            }
        }
        return mesh;
    }

    private static void SubdivideCell(ISurface s, double u0, double u1, double v0, double v1, int depth, Mesh mesh)
    {
        Point3 p00 = s.Evaluate(u0, v0);
        Point3 p10 = s.Evaluate(u1, v0);
        Point3 p01 = s.Evaluate(u0, v1);
        Point3 p11 = s.Evaluate(u1, v1);

        double um = (u0 + u1) / 2;
        double vm = (v0 + v1) / 2;

        if (depth > 0)
        {
            Point3 trueMid = s.Evaluate(um, vm);
            Point3 bilinearMid = new(
                (p00.X + p10.X + p01.X + p11.X) / 4,
                (p00.Y + p10.Y + p01.Y + p11.Y) / 4,
                (p00.Z + p10.Z + p01.Z + p11.Z) / 4);
            double error = trueMid.DistanceTo(bilinearMid);

            if (error > Tolerance.MeshChordHeight)
            {
                SubdivideCell(s, u0, um, v0, vm, depth - 1, mesh);
                SubdivideCell(s, um, u1, v0, vm, depth - 1, mesh);
                SubdivideCell(s, u0, um, vm, v1, depth - 1, mesh);
                SubdivideCell(s, um, u1, vm, v1, depth - 1, mesh);
                return;
            }
        }

        EmitQuadOrDegenerate(mesh, p00, p10, p11, p01);
    }

    /// <summary>Handles the common case where one whole edge of the (u, v) cell maps to a single
    /// point in space (a cone's apex row, a sphere's pole row): rather than emitting a zero-area
    /// sliver triangle, collapse the quad to the one real triangle that remains, or skip the cell
    /// entirely if it's collapsed to a point on both sides.</summary>
    private static void EmitQuadOrDegenerate(Mesh mesh, Point3 p00, Point3 p10, Point3 p11, Point3 p01)
    {
        bool e0010 = p00.EqualsApprox(p10, 1e-9);
        bool e0001 = p00.EqualsApprox(p01, 1e-9);
        bool e1011 = p10.EqualsApprox(p11, 1e-9);
        bool e0111 = p01.EqualsApprox(p11, 1e-9);

        if (e0010 && e0001)
        {
            return;
        }
        if (e0010)
        {
            mesh.AddTriangle(p00, p11, p01);
            return;
        }
        if (e0001)
        {
            mesh.AddTriangle(p00, p10, p11);
            return;
        }
        if (e1011)
        {
            mesh.AddTriangle(p00, p10, p01);
            return;
        }
        if (e0111)
        {
            mesh.AddTriangle(p00, p10, p11);
            return;
        }
        mesh.AddTriangle(p00, p10, p11);
        mesh.AddTriangle(p00, p11, p01);
    }

    private static double Lerp(double a, double b, double t) => a + (b - a) * t;
}
