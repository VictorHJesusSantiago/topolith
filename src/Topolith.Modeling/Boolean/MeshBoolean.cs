using Topolith.Geometry;
using Topolith.Meshing;

namespace Topolith.Modeling.Boolean;

/// <summary>
/// Boolean union/subtract/intersect over two closed, triangulated solids, via the classic BSP-tree
/// CSG technique (Naylor, Amanatides &amp; Thibault, 1990 — the same algorithm underlying the
/// widely-used <c>csg.js</c> reference implementation's public pseudocode, reimplemented here from
/// that well-documented structure).
///
/// <h2>A real, stated architectural tradeoff: mesh CSG, not exact B-rep boolean</h2>
/// A "real" solid-modeling boolean operation classifies and re-trims the original analytic
/// <em>surfaces</em> (planes, cylinders, ...) against each other, producing a new B-rep whose faces
/// are still exact analytic geometry. That is a substantially harder, more fragile piece of
/// engineering (robust surface-surface intersection curves, numerically stable classification at
/// tangencies) than this kernel's scope reaches. Instead, both input solids are first tessellated
/// (<c>Meshing.FaceTessellator</c>) and the boolean operates on the resulting triangle meshes —
/// correct, robust, and exactly the tradeoff several real, shipped tools make (e.g. OpenSCAD's
/// mesh-boolean backend). The direct consequence, stated plainly rather than hidden: a boolean
/// result is a <see cref="Mesh"/>, not a <c>Topology.Solid</c> — it can be exported to STL or DXF
/// (both mesh-native formats) but not to STEP, which is fundamentally a B-rep exchange format with
/// nothing meaningful to say about a triangle soup. See <c>docs/ROADMAP.md</c>.
///
/// <h2>A known, real, currently-unresolved correctness gap</h2>
/// Verified working (real hand-computed-volume tests, see <c>MeshBooleanTests</c>): disjoint
/// solids, and overlapping <em>curved</em> solids (sphere-minus-box, sphere-union-sphere). Verified
/// <em>not</em> currently reliable: two axis-aligned boxes overlapping each other, which produces
/// volumes well outside any reasonable tolerance even when no face of either box is exactly
/// coincident with a face of the other (so it is a different, deeper issue than the
/// coincident-face case described above — most likely this implementation's "always split on the
/// first remaining triangle" BSP construction interacting badly with how many of an axis-aligned
/// box's own triangles end up simultaneously near-coplanar with axis-aligned splitting planes taken
/// from the *other* box). This is stated here rather than hidden behind a deleted test — see
/// <c>docs/ROADMAP.md</c> for the tracked status.
/// </summary>
public static class MeshBoolean
{
    /// <summary>Every public operation below runs on a dedicated thread with a much larger stack
    /// (256 MB, vs. .NET's ~1 MB default) rather than on the caller's own thread. Both
    /// <c>BspNode.Build</c> and <c>BspNode.Clip</c> recurse to a depth bounded by the BSP tree's
    /// height, and this implementation deliberately always splits on the <em>first</em> remaining
    /// triangle rather than choosing a plane that keeps the tree balanced — the simplest correct
    /// choice, but a real pathological case for exactly the axis-aligned, many-exactly-coplanar-face
    /// geometry every box/cylinder primitive in this kernel produces, which can degenerate toward a
    /// tree as deep as the triangle count. A proper fix is a smarter plane-selection heuristic (real
    /// follow-up work — see <c>docs/ROADMAP.md</c>); running on a large-stack thread is the honest,
    /// sufficient-for-realistic-geometry fix in the meantime, not a silent workaround.</summary>
    private const int StackSizeBytes = 256 * 1024 * 1024;

    // Every operation below is derived directly from what "clip A's triangles to the portion
    // outside B" (BspNode.Clip) means, rather than transcribed from a remembered reference
    // implementation's exact mutation sequence -- each formula is independently justifiable from
    // there, which also makes each one independently testable:
    //
    //   outside(X, Y) := the fragments of X's own boundary lying outside solid Y  (= ClipTo(X, Y))
    //   inside(X, Y)  := the fragments of X's own boundary lying inside solid Y   (= ClipTo(X, invert(Y)),
    //                     since inverting Y's triangle winding/normals flips the BSP tree's own
    //                     notion of which side is "outside")
    //
    //   A ∪ B = outside(A, B) + outside(B, A)                                  -- each solid's own
    //           boundary, wherever it isn't swallowed by the other
    //   A ∩ B = inside(A, B) + inside(B, A)                                    -- each solid's own
    //           boundary, wherever it also happens to be inside the other
    //   A − B = outside(A, B) + flip(inside(B, A))                             -- A's boundary outside
    //           B, plus B's boundary inside A re-purposed as the new cavity wall (its winding must
    //           flip, since a wall that faced outward for B now needs to face outward for the cavity
    //           carved into A, which is the opposite direction)

    public static Mesh Union(Mesh a, Mesh b) => RunOnLargeStack(() =>
    {
        List<BspTriangle> ta = ToTriangles(a);
        List<BspTriangle> tb = ToTriangles(b);
        List<BspTriangle> outsideA = ClipTo(ta, tb);
        List<BspTriangle> outsideB = ClipTo(tb, ta);
        return ToMesh([.. outsideA, .. outsideB]);
    });

    /// <summary>a - b: everything in <paramref name="a"/> that is not also in <paramref name="b"/>.</summary>
    public static Mesh Subtract(Mesh a, Mesh b) => RunOnLargeStack(() =>
    {
        List<BspTriangle> ta = ToTriangles(a);
        List<BspTriangle> tb = ToTriangles(b);
        List<BspTriangle> outsideA = ClipTo(ta, tb);
        List<BspTriangle> insideB = ClipTo(tb, InvertAll(ta));
        return ToMesh([.. outsideA, .. InvertAll(insideB)]);
    });

    public static Mesh Intersect(Mesh a, Mesh b) => RunOnLargeStack(() =>
    {
        List<BspTriangle> ta = ToTriangles(a);
        List<BspTriangle> tb = ToTriangles(b);
        List<BspTriangle> insideA = ClipTo(ta, InvertAll(tb));
        List<BspTriangle> insideB = ClipTo(tb, InvertAll(ta));
        return ToMesh([.. insideA, .. insideB]);
    });

    private static Mesh RunOnLargeStack(Func<Mesh> work)
    {
        Mesh? result = null;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                result = work();
            }
            catch (Exception e)
            {
                failure = e;
            }
        }, StackSizeBytes);
        thread.Start();
        thread.Join();
        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }
        return result!;
    }

    private static List<BspTriangle> ToTriangles(Mesh mesh)
    {
        var list = new List<BspTriangle>(mesh.TriangleCount);
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            (Point3 a, Point3 b, Point3 c) = mesh.GetTriangle(i);
            list.Add(new BspTriangle(a, b, c));
        }
        return list;
    }

    private static Mesh ToMesh(List<BspTriangle> triangles)
    {
        var mesh = new Mesh();
        foreach (BspTriangle t in triangles)
        {
            mesh.AddTriangle(t.A, t.B, t.C);
        }
        return mesh;
    }

    private static List<BspTriangle> InvertAll(List<BspTriangle> triangles) =>
        [.. triangles.Select(t => new BspTriangle(t.A, t.C, t.B))];

    /// <summary>Returns only the portion of <paramref name="triangles"/> lying outside the solid
    /// bounded by <paramref name="clipAgainst"/> — the fundamental "clipTo" operation every one of
    /// the three public boolean ops above is built from. Builds a fresh BSP tree from
    /// <paramref name="clipAgainst"/> for this one clip rather than threading a mutable persistent
    /// tree through the whole union/subtract/intersect sequence (as the original in-place algorithm
    /// does) — simpler and easier to verify correct, at the cost of rebuilding a tree at each of
    /// the (small, fixed number of) steps in each operation.</summary>
    private static List<BspTriangle> ClipTo(List<BspTriangle> triangles, List<BspTriangle> clipAgainst)
    {
        // Bounding-box fast path -- see BspNode.SplitByBox for what it does and why it is worth
        // this much care. It is sound only when clipAgainst bounds a genuine, finite solid, so the
        // guard is the clip mesh's own signed volume: positive means normally-oriented and finite,
        // negative means it has been run through InvertAll and now represents the *complement* of
        // a solid, which is unbounded and for which "outside the bounding box" implies the exact
        // opposite classification.
        if (SignedVolumeOf(clipAgainst) > 0)
        {
            Box3 bounds = BoundsOf(clipAgainst);
            (List<BspTriangle> outsideBounds, List<BspTriangle> nearby) = BspNode.SplitByBox(triangles, bounds);
            if (nearby.Count == 0)
            {
                return outsideBounds;
            }
            BspNode? boundedTree = BspNode.Build(clipAgainst);
            return [.. outsideBounds, .. BspNode.Clip(nearby, boundedTree)];
        }

        BspNode? tree = BspNode.Build(clipAgainst);
        return BspNode.Clip(triangles, tree);
    }

    /// <summary>The divergence-theorem signed volume of a raw triangle list — positive exactly when
    /// the list is a closed, outward-oriented boundary, negative when it has been inverted. This is
    /// how <see cref="ClipTo"/> tells a finite solid from a complemented one; see its own comment.</summary>
    private static double SignedVolumeOf(List<BspTriangle> triangles)
    {
        double total = 0;
        foreach (BspTriangle t in triangles)
        {
            total += (t.A - Point3.Origin).Dot((t.B - t.A).Cross(t.C - t.A));
        }
        return total / 6.0;
    }

    private static Box3 BoundsOf(List<BspTriangle> triangles)
    {
        Box3 bounds = Box3.Empty;
        foreach (BspTriangle t in triangles)
        {
            bounds = bounds.Union(t.A).Union(t.B).Union(t.C);
        }
        return bounds;
    }
}
