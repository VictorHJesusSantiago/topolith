using Topolith.Geometry.Surfaces;

namespace Topolith.Topology;

/// <summary>One 2-dimensional boundary patch of a solid: a <see cref="Surface"/> trimmed to the
/// region inside <see cref="OuterLoop"/> and outside every wire in <see cref="InnerLoops"/> (holes).
/// <see cref="Reversed"/> says whether this face's outward normal (the direction material is
/// <em>not</em> on) is the surface's own <c>Normal(u,v)</c> as-is or its negation — see
/// <see cref="ISurface.Normal"/>'s docs for why that decision lives here rather than on the surface
/// itself.</summary>
public sealed class Face
{
    public ISurface Surface { get; }
    public Wire OuterLoop { get; }
    public IReadOnlyList<Wire> InnerLoops { get; }
    public bool Reversed { get; }

    public Face(ISurface surface, Wire outerLoop, bool reversed = false, IReadOnlyList<Wire>? innerLoops = null)
    {
        Surface = surface;
        OuterLoop = outerLoop;
        Reversed = reversed;
        InnerLoops = innerLoops ?? [];
    }

    public IEnumerable<Wire> AllLoops => InnerLoops.Prepend(OuterLoop);

    public IEnumerable<Edge> Edges => AllLoops.SelectMany(w => w.Edges.Select(we => we.Edge));
}
