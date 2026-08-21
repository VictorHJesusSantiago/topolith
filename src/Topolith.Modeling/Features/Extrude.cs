using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Geometry.Surfaces;
using Topolith.Topology;

namespace Topolith.Modeling.Features;

/// <summary>
/// Builds a prism (a linearly-extruded solid) from a closed <see cref="Profile2d"/> lying on a
/// <see cref="Plane"/>, optionally with through-holes. One bottom cap face, one top cap face (both
/// planar, each carrying one inner loop per hole), and one <see cref="LinearExtrusionSurface"/>
/// side face per profile curve of every loop — a straight profile edge produces a geometrically
/// flat side face this way too (a <see cref="LinearExtrusionSurface"/> of a <see cref="Line3d"/>
/// profile happens to be planar), which is a deliberate simplification: a dedicated
/// <see cref="PlaneSurface"/> would be a nicer/smaller representation for that common case, but
/// tessellation and every other consumer treat the two identically, so there is nothing to
/// actually gain from special-casing it.
/// </summary>
public static class Extrude
{
    public static Solid Run(Profile2d profile, Plane plane, double distance) =>
        Run(profile, [], plane, distance);

    /// <summary>
    /// Extrudes <paramref name="outer"/> into a prism with one through-hole per profile in
    /// <paramref name="holes"/> — a plate with bolt holes, the canonical use for
    /// <see cref="Face.InnerLoops"/>.
    ///
    /// <para>Hole winding does not matter to the caller. A hole's side faces must have their
    /// normals pointing <em>into</em> the hole (that is where the absence of material is), which
    /// is the opposite sense from the outer wall, and a hole's cap loops must run opposite to the
    /// cap's outer loop for the shell to close at all. Rather than making that the caller's
    /// problem, each loop's traversal sense is derived here from its own
    /// <see cref="Profile2d.SignedArea"/> relative to the outer profile's, so drawing a hole the
    /// same way round as the boundary (the natural thing to do) and drawing it the other way round
    /// both produce the same, correct solid.</para>
    ///
    /// <para><b>Not checked</b>: that the holes actually lie inside the outer profile, and that
    /// they do not overlap each other. Both are real preconditions — a "hole" placed outside the
    /// boundary produces a structurally valid but geometrically nonsensical solid — and checking
    /// them properly means point-in-polygon and polygon-overlap tests this kernel does not have.
    /// </para>
    /// </summary>
    public static Solid Run(Profile2d outer, IReadOnlyList<Profile2d> holes, Plane plane, double distance)
    {
        if (!outer.IsClosed)
        {
            throw new ArgumentException("Extrude requires a closed profile");
        }
        if (holes.Any(h => !h.IsClosed))
        {
            throw new ArgumentException("every hole profile must be closed");
        }
        if (Tolerance.IsZero(distance))
        {
            throw new ArgumentException("extrusion distance must be non-zero");
        }

        Vector3 direction = plane.Normal * distance;
        Plane topPlane = plane.Translated(direction);
        double outerWinding = Math.Sign(outer.SignedArea());

        var sideFaces = new List<Face>();
        Loop outerLoop = BuildLoop(outer, plane, topPlane, direction, isHole: false, sideFaces);

        var bottomInner = new List<Wire>();
        var topInner = new List<Wire>();
        foreach (Profile2d hole in holes)
        {
            // A hole drawn the same way round as the boundary must be walked backward; one drawn
            // the other way round is already backward. Either way, what the rest of this method
            // needs is "opposite to the outer loop", not "clockwise".
            bool alreadyOpposed = Math.Sign(hole.SignedArea()) != outerWinding;
            Loop holeLoop = BuildLoop(hole, plane, topPlane, direction, isHole: !alreadyOpposed, sideFaces);
            bottomInner.Add(holeLoop.BottomWire);
            topInner.Add(holeLoop.TopWire);
        }

        var bottomFace = new Face(new PlaneSurface(plane), outerLoop.BottomWire, reversed: true, bottomInner);
        var topFace = new Face(new PlaneSurface(topPlane), outerLoop.TopWire, reversed: false, topInner);

        var shell = new Shell([bottomFace, topFace, .. sideFaces]);
        return new Solid(shell);
    }

    private readonly record struct Loop(Wire BottomWire, Wire TopWire);

    /// <summary>
    /// Builds one closed loop's worth of the prism: its shared vertices and edges, its side faces
    /// (appended to <paramref name="sideFaces"/>), and the bottom/top cap wires that loop
    /// contributes. Every edge created here is referenced from exactly two of the wires this
    /// method hands out, in opposite directions, so <see cref="Shell.IsClosed"/> holds by
    /// construction rather than by luck.
    ///
    /// <para><paramref name="isHole"/> mirrors every one of those directions. That single flip is
    /// what turns an outer wall into a hole wall: the side faces' normals reverse (pointing into
    /// the hole instead of out of the boundary), and both cap wires reverse with them, which is
    /// exactly what an inner loop of a cap face has to do for its edges to cancel against the
    /// outer loop's.</para>
    /// </summary>
    private static Loop BuildLoop(Profile2d profile, Plane plane, Plane topPlane, Vector3 direction,
        bool isHole, List<Face> sideFaces)
    {
        int n = profile.Curves.Count;

        var bottomVertices = new Vertex[n];
        var topVertices = new Vertex[n];
        for (int i = 0; i < n; i++)
        {
            Point3 bottomPos = plane.ToWorld(profile.Curves[i].Start);
            bottomVertices[i] = new Vertex(bottomPos);
            topVertices[i] = new Vertex(bottomPos + direction);
        }

        var bottomEdges = new Edge[n];
        var topEdges = new Edge[n];
        var verticalEdges = new Edge[n];
        for (int i = 0; i < n; i++)
        {
            int next = (i + 1) % n;
            bottomEdges[i] = new Edge(profile.Curves[i].ToCurve3d(plane), bottomVertices[i], bottomVertices[next]);
            topEdges[i] = new Edge(profile.Curves[i].ToCurve3d(topPlane), topVertices[i], topVertices[next]);
            verticalEdges[i] = new Edge(new Line3d(bottomVertices[i].Position, topVertices[i].Position),
                bottomVertices[i], topVertices[i]);
        }

        for (int i = 0; i < n; i++)
        {
            int next = (i + 1) % n;
            WireEdge[] edges = isHole
                ?
                [
                    new WireEdge(verticalEdges[i], false),
                    new WireEdge(topEdges[i], false),
                    new WireEdge(verticalEdges[next], true),
                    new WireEdge(bottomEdges[i], true),
                ]
                :
                [
                    new WireEdge(bottomEdges[i], false),
                    new WireEdge(verticalEdges[next], false),
                    new WireEdge(topEdges[i], true),
                    new WireEdge(verticalEdges[i], true),
                ];
            var surface = new LinearExtrusionSurface(bottomEdges[i].Curve, direction);
            sideFaces.Add(new Face(surface, new Wire(edges), reversed: isHole));
        }

        // Every side face above borrows bottomEdges[i] in one direction, so for the shell to be
        // watertight (each edge used once forward and once backward across the whole shell -- see
        // Shell.IsClosed) the bottom cap must walk the same physical loop the other way: the edges
        // in reverse array order, each itself traversed in its own reverse direction. The top cap
        // then walks forward, and a hole mirrors both.
        Wire bottomWire = isHole
            ? new Wire([.. bottomEdges.Select(e => new WireEdge(e, false))])
            : new Wire([.. bottomEdges.Reverse().Select(e => new WireEdge(e, true))]);
        Wire topWire = isHole
            ? new Wire([.. topEdges.Reverse().Select(e => new WireEdge(e, true))])
            : new Wire([.. topEdges.Select(e => new WireEdge(e, false))]);

        return new Loop(bottomWire, topWire);
    }
}
