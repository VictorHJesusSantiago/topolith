using Topolith.Geometry;
using Topolith.Meshing;
using Topolith.Topology;

namespace Topolith.Modeling.Features;

/// <summary>
/// Places a fully-enclosed void inside a solid: a sealed cavity, a casting core, the air inside a
/// closed bottle. The result is the one construction <see cref="Solid.InnerShells"/> exists for —
/// a single solid whose material lies between an outer boundary and one or more inner ones.
///
/// <para>Nothing is intersected or re-trimmed here, and that is the whole point of the
/// precondition below: a void shell is only meaningful when it is <em>strictly inside</em> the
/// material, in which case the two boundaries never interact and the correct answer is simply to
/// record both, with the inner one's orientation flipped. A cavity that pokes through the outer
/// wall is a different operation entirely (that is a boolean subtract, and it produces an opening,
/// not a void) — see <see cref="Boolean.MeshBoolean"/>.</para>
/// </summary>
public static class Hollow
{
    /// <summary>
    /// Returns <paramref name="outer"/> with <paramref name="cavity"/>'s boundary recorded as an
    /// internal void.
    ///
    /// <para>Every cavity face is copied with its <see cref="Face.Reversed"/> flag toggled, so its
    /// normal points into the void rather than out of the cavity-as-a-solid. That flip is what
    /// makes the result's mass properties come out right — a mesh integrator summing the whole
    /// boundary gets <c>+outerVolume - cavityVolume</c> with no special knowledge that one of the
    /// shells is a void — and it matches what STEP's own <c>ORIENTED_CLOSED_SHELL</c> means by a
    /// void shell in a <c>BREP_WITH_VOIDS</c>. The wires themselves are shared unchanged, since
    /// reversing them would break nothing but change nothing either: <see cref="Shell.IsClosed"/>
    /// is a per-shell property and each shell here already closes on its own.</para>
    /// </summary>
    public static Solid Run(Solid outer, Solid cavity)
    {
        if (!outer.IsValid || !cavity.IsValid)
        {
            throw new ArgumentException("both the outer solid and the cavity must be watertight");
        }
        if (cavity.InnerShells.Count > 0)
        {
            throw new ArgumentException("a cavity solid may not itself already contain voids");
        }

        // A bounding-box containment test, not a real point-in-solid test -- stated plainly rather
        // than implied. It catches the mistakes that actually happen (a cavity placed outside the
        // material, or larger than it) and misses the ones that need real geometry to detect (a
        // cavity inside the outer solid's bounding box but poking out through a concave region of
        // its wall). Proper containment needs a robust point-in-solid classification this kernel
        // does not have; see docs/ROADMAP.md.
        Box3 outerBounds = BoundsOf(outer);
        Box3 cavityBounds = BoundsOf(cavity);
        if (!Contains(outerBounds, cavityBounds))
        {
            throw new ArgumentException(
                "the cavity must lie strictly inside the outer solid (checked by bounding box)");
        }

        var voidFaces = cavity.OuterShell.Faces
            .Select(f => new Face(f.Surface, f.OuterLoop, !f.Reversed, f.InnerLoops))
            .ToList();

        return new Solid(outer.OuterShell, [.. outer.InnerShells, new Shell(voidFaces)]);
    }

    private static Box3 BoundsOf(Solid solid) => FaceTessellator.TessellateSolid(solid).BoundingBox();

    private static bool Contains(Box3 outer, Box3 inner) =>
        inner.Min.X > outer.Min.X - Tolerance.Linear && inner.Max.X < outer.Max.X + Tolerance.Linear &&
        inner.Min.Y > outer.Min.Y - Tolerance.Linear && inner.Max.Y < outer.Max.Y + Tolerance.Linear &&
        inner.Min.Z > outer.Min.Z - Tolerance.Linear && inner.Max.Z < outer.Max.Z + Tolerance.Linear &&
        (inner.Size.X < outer.Size.X && inner.Size.Y < outer.Size.Y && inner.Size.Z < outer.Size.Z);
}
