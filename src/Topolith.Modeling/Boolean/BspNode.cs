using Topolith.Geometry;

namespace Topolith.Modeling.Boolean;

/// <summary>One node of a binary space partition: a splitting plane (taken from one of the
/// triangles assigned to this node — <see cref="ChoosePivot"/> picks which), that triangle plus
/// every other triangle exactly coplanar with it, and a front/back child subtree for everything
/// else. See <see cref="MeshBoolean"/>'s own docs for the overall CSG algorithm this is the data
/// structure for.</summary>
internal sealed class BspNode
{
    private const double Epsilon = 1e-8;

    public Point3 PlaneOrigin;
    public Vector3 PlaneNormal;
    public readonly List<BspTriangle> Coplanar = [];
    public BspNode? Front;
    public BspNode? Back;

    public static BspNode? Build(List<BspTriangle> triangles)
    {
        if (triangles.Count == 0)
        {
            return null;
        }

        int pivot = ChoosePivot(triangles);
        var node = new BspNode
        {
            PlaneOrigin = triangles[pivot].A,
            PlaneNormal = triangles[pivot].Normal,
        };
        node.Coplanar.Add(triangles[pivot]);

        var front = new List<BspTriangle>();
        var back = new List<BspTriangle>();
        for (int i = 0; i < triangles.Count; i++)
        {
            if (i == pivot)
            {
                continue;
            }
            Split(triangles[i], node.PlaneOrigin, node.PlaneNormal, node.Coplanar, node.Coplanar, front, back);
        }

        node.Front = Build(front);
        node.Back = Build(back);
        return node;
    }

    /// <summary>How many candidate splitting planes <see cref="ChoosePivot"/> scores before
    /// committing. Scoring <em>every</em> triangle would make tree construction quadratic in the
    /// triangle count, which for the ~6,000-triangle meshes this kernel's tessellator routinely
    /// produces costs far more than the better plane is worth; scoring a fixed-size sample keeps
    /// construction linear per level while still, in practice, reliably avoiding the pathological
    /// choice. The sample is spread evenly across the node's whole triangle list rather than taken
    /// from its front, because that list arrives grouped face-by-face straight out of the
    /// tessellator — the first N triangles are typically all coplanar with each other and would
    /// make a sample of the front no better than a sample of size one.</summary>
    private const int PivotCandidates = 16;

    /// <summary>Cost of one straddling triangle relative to one unit of front/back imbalance. A
    /// split triangle is strictly worse than an unbalanced one — it becomes two or three new
    /// triangles that both subtrees below must then carry, permanently, so it grows the output
    /// mesh rather than merely deepening the tree. Weighting it well above imbalance is the
    /// standard choice and is what actually collapses the output triangle count here.</summary>
    private const double SplitCost = 8.0;

    /// <summary>Picks which triangle's plane to split this node on, by scoring a sample of
    /// candidates on <c>SplitCost * straddling + |front - back|</c> and taking the cheapest.
    ///
    /// <para>The obvious alternative — always split on the first remaining triangle — is what this
    /// class did originally, and it is a genuine pathology rather than a theoretical one for
    /// exactly the geometry a CAD kernel produces. A box's own triangles are all parallel to one
    /// of three planes; picking blindly repeatedly chooses a plane that separates almost nothing,
    /// giving a tree nearly as deep as the triangle count and re-splitting the same triangles at
    /// every level. Measured on this repo's own CLI (subtracting a radius-3 sphere from a 10-unit
    /// box, ~5,800 + 12 input triangles), blind selection produced <b>434,604</b> output triangles
    /// — geometrically correct, but roughly 75x more than the shape needs.</para></summary>
    private static int ChoosePivot(List<BspTriangle> triangles)
    {
        if (triangles.Count <= 2)
        {
            return 0;
        }

        int step = Math.Max(1, triangles.Count / PivotCandidates);
        int best = 0;
        double bestCost = double.PositiveInfinity;

        for (int candidate = 0; candidate < triangles.Count; candidate += step)
        {
            Point3 origin = triangles[candidate].A;
            Vector3 normal = triangles[candidate].Normal;
            int front = 0, back = 0, straddling = 0;

            for (int i = 0; i < triangles.Count; i += step)
            {
                if (i == candidate)
                {
                    continue;
                }
                switch (Classify(triangles[i], origin, normal))
                {
                    case 1: front++; break;
                    case 2: back++; break;
                    case 3: straddling++; break;
                    // 0 (coplanar) is free: it lands in this node itself, splitting nothing.
                }
            }

            double cost = SplitCost * straddling + Math.Abs(front - back);
            if (cost < bestCost)
            {
                bestCost = cost;
                best = candidate;
            }
        }
        return best;
    }

    /// <summary>Cheap classification of a whole triangle against a plane — 0 coplanar, 1 wholly in
    /// front, 2 wholly behind, 3 straddling — sharing <see cref="Split"/>'s exact
    /// <see cref="Epsilon"/> so a triangle <see cref="ChoosePivot"/> counts as non-straddling can
    /// never turn out to straddle once <see cref="Split"/> actually runs on it.</summary>
    private static int Classify(BspTriangle t, Point3 planeOrigin, Vector3 planeNormal)
    {
        int mask = 0;
        Span<Point3> verts = [t.A, t.B, t.C];
        for (int i = 0; i < 3; i++)
        {
            double d = (verts[i] - planeOrigin).Dot(planeNormal);
            mask |= d > Epsilon ? 1 : d < -Epsilon ? 2 : 0;
        }
        return mask;
    }

    /// <summary>
    /// Splits <paramref name="triangles"/> into the portions lying outside an axis-aligned box and
    /// the portions lying inside it, cutting straddling triangles along the box's own six planes
    /// so neither part is approximated.
    ///
    /// <para>This exists purely as a performance guard for <see cref="Clip"/>, and it is the single
    /// biggest one available. A BSP built from a finely tessellated solid has one splitting plane
    /// per distinct triangle plane — thousands, for a sphere — and <see cref="Clip"/> descends a
    /// triangle through all of them, splitting it at each. A CAD boolean's inputs are routinely
    /// wildly asymmetric in triangle count (a 12-triangle box minus a 5,800-triangle sphere), and
    /// the cost lands entirely on the coarse side: each of those 12 large triangles gets shredded
    /// by thousands of planes, nearly all of which cut nowhere near it. Since a solid is entirely
    /// contained in its own bounding box, every fragment outside that box is trivially outside the
    /// solid and can be kept whole with no descent at all, leaving only the genuinely nearby
    /// fragments to pay the full price.</para>
    ///
    /// <para><b>Caller's obligation</b>: this is only sound when the tree being clipped against
    /// bounds a solid actually contained in <paramref name="box"/>. It is specifically <em>not</em>
    /// valid for an inverted (complemented) clip mesh, whose "solid" is the unbounded region
    /// outside it — there, being outside the bounding box means being firmly <em>inside</em> the
    /// complement, the exact opposite conclusion. <see cref="MeshBoolean"/> decides this by the
    /// sign of the clip mesh's own volume; see its <c>ClipTo</c>.</para>
    /// </summary>
    public static (List<BspTriangle> Outside, List<BspTriangle> Inside) SplitByBox(List<BspTriangle> triangles, Box3 box)
    {
        var outside = new List<BspTriangle>();
        List<BspTriangle> remaining = triangles;

        // Six half-space cuts, each with its normal pointing out of the box: whatever lands in
        // front of any one of them is outside the box, and only what survives all six is inside.
        Span<(Point3 Origin, Vector3 Normal)> planes =
        [
            (box.Min, -Vector3.UnitX), (box.Max, Vector3.UnitX),
            (box.Min, -Vector3.UnitY), (box.Max, Vector3.UnitY),
            (box.Min, -Vector3.UnitZ), (box.Max, Vector3.UnitZ),
        ];

        foreach ((Point3 origin, Vector3 normal) in planes)
        {
            var front = new List<BspTriangle>();
            var back = new List<BspTriangle>();
            foreach (BspTriangle t in remaining)
            {
                // A triangle exactly on a box plane is on the boundary, not outside it: route it
                // inward (both coplanar lists go to `back`) so it still gets properly classified
                // against the real solid rather than being kept unconditionally.
                Split(t, origin, normal, back, back, front, back);
            }
            outside.AddRange(front);
            remaining = back;
        }

        return (outside, remaining);
    }

    /// <summary>Returns only the portions of <paramref name="triangles"/> lying outside the solid
    /// <paramref name="node"/> bounds — triangles that end up on the back side of every splitting
    /// plane down some path, with no further node there to keep clipping against, are exactly the
    /// portions <em>inside</em> that solid, and are dropped.</summary>
    public static List<BspTriangle> Clip(List<BspTriangle> triangles, BspNode? node)
    {
        if (node is null)
        {
            return triangles;
        }

        var front = new List<BspTriangle>();
        var back = new List<BspTriangle>();
        foreach (BspTriangle t in triangles)
        {
            Split(t, node.PlaneOrigin, node.PlaneNormal, front, back, front, back);
        }

        front = node.Front is not null ? Clip(front, node.Front) : front;
        back = node.Back is not null ? Clip(back, node.Back) : [];
        return [.. front, .. back];
    }

    /// <summary>Classifies and (if necessary) clips one triangle against one plane, routing the
    /// result into whichever of the four output lists applies: <paramref name="coplanarFront"/>/
    /// <paramref name="coplanarBack"/> for a triangle exactly on the plane (split by whether its own
    /// normal agrees with the plane's), or <paramref name="front"/>/<paramref name="back"/> —
    /// straddling triangles are cut into a front polygon and a back polygon (each 3 or 4 vertices,
    /// fan-triangulated) via linear interpolation along the two edges that cross the plane.</summary>
    private static void Split(BspTriangle t, Point3 planeOrigin, Vector3 planeNormal,
        List<BspTriangle> coplanarFront, List<BspTriangle> coplanarBack, List<BspTriangle> front, List<BspTriangle> back)
    {
        Span<Point3> verts = [t.A, t.B, t.C];
        Span<double> dist = stackalloc double[3];
        Span<int> type = stackalloc int[3]; // 0 = coplanar, 1 = front, 2 = back
        int polyMask = 0;

        for (int i = 0; i < 3; i++)
        {
            dist[i] = (verts[i] - planeOrigin).Dot(planeNormal);
            type[i] = dist[i] > Epsilon ? 1 : dist[i] < -Epsilon ? 2 : 0;
            polyMask |= type[i] == 1 ? 1 : type[i] == 2 ? 2 : 0;
        }

        switch (polyMask)
        {
            case 0: // entirely coplanar
                (t.Normal.Dot(planeNormal) > 0 ? coplanarFront : coplanarBack).Add(t);
                return;
            case 1: // entirely front (or front+coplanar)
                front.Add(t);
                return;
            case 2: // entirely back (or back+coplanar)
                back.Add(t);
                return;
            default: // straddles the plane
                var frontPoly = new List<Point3>();
                var backPoly = new List<Point3>();
                for (int i = 0; i < 3; i++)
                {
                    int j = (i + 1) % 3;
                    int ti = type[i], tj = type[j];
                    if (ti != 2) frontPoly.Add(verts[i]);
                    if (ti != 1) backPoly.Add(verts[i]);
                    if ((ti == 1 && tj == 2) || (ti == 2 && tj == 1))
                    {
                        double s = dist[i] / (dist[i] - dist[j]);
                        Point3 intersection = Point3.Lerp(verts[i], verts[j], s);
                        frontPoly.Add(intersection);
                        backPoly.Add(intersection);
                    }
                }
                FanTriangulate(frontPoly, front);
                FanTriangulate(backPoly, back);
                return;
        }
    }

    /// <summary>Skips any fan triangle with (near-)zero area -- a clipped fragment landing exactly
    /// on a plane's boundary routinely produces one, and a zero-area triangle has no well-defined
    /// normal (see <see cref="BspTriangle.Normal"/>), which would otherwise crash the very next
    /// <see cref="Split"/> call that happens to test it against another plane.</summary>
    private static void FanTriangulate(List<Point3> polygon, List<BspTriangle> output)
    {
        for (int i = 1; i < polygon.Count - 1; i++)
        {
            Point3 a = polygon[0], b = polygon[i], c = polygon[i + 1];
            if ((b - a).Cross(c - a).Length > 1e-12)
            {
                output.Add(new BspTriangle(a, b, c));
            }
        }
    }
}
