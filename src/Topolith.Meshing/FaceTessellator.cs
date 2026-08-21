using Topolith.Geometry.Surfaces;
using Topolith.Topology;

namespace Topolith.Meshing;

/// <summary>Tessellates any <see cref="Face"/>, dispatching to <see cref="PlanarFaceTessellator"/>
/// for a flat face (whose boundary is an arbitrary sketch-profile shape) or
/// <see cref="SurfaceTessellator"/> for a curved one (whose boundary always traces exactly its
/// surface's own rectangular parametric domain — see that class's docs for why). Reverses the
/// resulting triangles' winding when <see cref="Face.Reversed"/> is set, so the emitted mesh's
/// facet normals always point the face's actual outward direction regardless of which way its
/// underlying surface's own <c>&#8706;P/&#8706;u &#215; &#8706;P/&#8706;v</c> happens to point.</summary>
public static class FaceTessellator
{
    public static Mesh Tessellate(Face face)
    {
        Mesh mesh = face.Surface is PlaneSurface
            ? PlanarFaceTessellator.Tessellate(face)
            : SurfaceTessellator.TessellateGrid(face.Surface, face.Surface.UStart, face.Surface.UEnd, face.Surface.VStart, face.Surface.VEnd);

        return face.Reversed ? Reverse(mesh) : mesh;
    }

    public static Mesh TessellateShell(Shell shell)
    {
        var mesh = new Mesh();
        foreach (Face face in shell.Faces)
        {
            mesh.Append(Tessellate(face));
        }
        return mesh;
    }

    public static Mesh TessellateSolid(Solid solid)
    {
        var mesh = new Mesh();
        foreach (Shell shell in solid.AllShells)
        {
            mesh.Append(TessellateShell(shell));
        }
        return mesh;
    }

    /// <summary>Every body of a multi-body <see cref="Compound"/>, appended into one mesh. The
    /// result is a triangle soup of several disconnected closed surfaces, which every consumer
    /// here (STL, DXF, mass properties, the BSP boolean) handles natively — <c>Mesh</c> never
    /// assumed connectivity in the first place, so a compound needs no special treatment beyond
    /// this.</summary>
    public static Mesh TessellateCompound(Compound compound)
    {
        var mesh = new Mesh();
        foreach (Solid solid in compound.Solids)
        {
            mesh.Append(TessellateSolid(solid));
        }
        return mesh;
    }

    private static Mesh Reverse(Mesh mesh)
    {
        var reversed = new Mesh();
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (var a, var b, var c) = mesh.GetTriangle(i);
            reversed.AddTriangle(a, c, b);
        }
        return reversed;
    }
}
