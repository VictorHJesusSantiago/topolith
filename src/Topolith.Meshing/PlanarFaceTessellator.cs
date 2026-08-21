using Topolith.Geometry;
using Topolith.Geometry.Surfaces;
using Topolith.Topology;

namespace Topolith.Meshing;

/// <summary>Tessellates a <see cref="Face"/> whose surface is a <see cref="PlaneSurface"/>: sample
/// every boundary wire into the plane's own 2D (u, v), merge any holes into the outer loop
/// (<see cref="HolePolygonMerger"/>), ear-clip the result (<see cref="EarClipping"/>), then map the
/// resulting 2D triangles back into 3D through the plane. Curved edges within the profile (arcs,
/// full circles) are handled by <see cref="Wire.Sample"/> approximating them as a dense polyline
/// before triangulation — chord-height accuracy for a planar boundary curve, unlike a curved
/// surface's own tessellation, is a 1D problem cheap enough to just oversample rather than
/// adaptively subdivide.</summary>
public static class PlanarFaceTessellator
{
    private const int SamplesPerCurvedEdge = 32;

    public static Mesh Tessellate(Face face)
    {
        if (face.Surface is not PlaneSurface planeSurface)
        {
            throw new ArgumentException("PlanarFaceTessellator only handles PlaneSurface faces", nameof(face));
        }
        Plane plane = planeSurface.Plane;

        List<Point2> outer = SampleLoop(face.OuterLoop, plane);
        // EarClipping requires CCW input, and a face's outer wire can legitimately arrive either
        // way round: Extrude's two cap faces deliberately walk the same physical loop in opposite
        // directions (see that class's docs), so one of them is always CW here. Normalize to CCW
        // and *keep* it that way -- the emitted triangles are always wound CCW with respect to the
        // plane's own normal, and it is FaceTessellator, reading Face.Reversed, that decides
        // whether this face's outward direction is that normal or its opposite.
        //
        // That single-source-of-truth split matters, and getting it wrong was a real bug here: an
        // earlier version *also* flipped the emitted winding back when the wire came in CW, so a
        // reversed-flag face whose wire also ran backward (which is exactly Extrude's bottom cap,
        // and therefore every extruded solid and every box/cylinder/cone primitive) got flipped
        // twice and ended up with an inward-pointing bottom. It was invisible to every volume test
        // in the suite because those all sit the solid's base plane on z = 0, where the bottom
        // cap's own divergence-theorem contribution is identically zero either way -- see
        // docs/ROADMAP.md.
        if (EarClipping.SignedArea(outer) < 0)
        {
            outer.Reverse();
        }
        List<List<Point2>> holes = face.InnerLoops.Select(w => SampleLoop(w, plane)).ToList();

        List<Point2> simple = holes.Count == 0 ? outer : HolePolygonMerger.Merge(outer, holes);
        List<(int A, int B, int C)> triangles = EarClipping.Triangulate(simple);

        var mesh = new Mesh();
        foreach ((int a, int b, int c) in triangles)
        {
            Point3 pa = plane.ToWorld(simple[a]);
            Point3 pb = plane.ToWorld(simple[b]);
            Point3 pc = plane.ToWorld(simple[c]);
            mesh.AddTriangle(pa, pb, pc);
        }
        return mesh;
    }

    private static List<Point2> SampleLoop(Wire wire, Plane plane)
    {
        var points = new List<Point2>();
        foreach (WireEdge we in wire.Edges)
        {
            double t0 = we.Reversed ? we.Edge.ParamEnd : we.Edge.ParamStart;
            double t1 = we.Reversed ? we.Edge.ParamStart : we.Edge.ParamEnd;
            bool isStraight = we.Edge.Curve is Geometry.Curves.Line3d;
            int samples = isStraight ? 1 : SamplesPerCurvedEdge;
            for (int i = 0; i < samples; i++)
            {
                double t = t0 + (t1 - t0) * i / samples;
                points.Add(plane.ToLocal(we.Edge.PointAt(t)));
            }
        }
        return points;
    }
}
