namespace Topolith.Topology;

/// <summary>A connected set of faces forming (ideally) a watertight boundary — the outer boundary
/// of a <see cref="Solid"/>, or one of its inner void boundaries. <see cref="IsClosed"/> is the
/// kernel's basic 2-manifold sanity check: a genuinely watertight shell uses every one of its
/// edges from exactly two face-loop traversals (the two faces meeting at that edge), each in
/// opposite directions along it. Any modeling operation that could produce an open shell (a bug in
/// an <c>Extrude</c>/<c>Revolve</c>/Boolean implementation, not a normal outcome) is expected to be
/// caught by this check in the corresponding module's own tests, not silently exported anyway.</summary>
public sealed class Shell
{
    public IReadOnlyList<Face> Faces { get; }

    public Shell(IReadOnlyList<Face> faces)
    {
        if (faces.Count == 0)
        {
            throw new ArgumentException("a shell must contain at least one face");
        }
        Faces = faces;
    }

    public bool IsClosed
    {
        get
        {
            var forward = new Dictionary<Edge, int>();
            var backward = new Dictionary<Edge, int>();
            foreach (Face face in Faces)
            {
                foreach (Wire loop in face.AllLoops)
                {
                    foreach (WireEdge we in loop.Edges)
                    {
                        var counts = we.Reversed ? backward : forward;
                        counts[we.Edge] = counts.GetValueOrDefault(we.Edge) + 1;
                    }
                }
            }
            var allEdges = forward.Keys.Union(backward.Keys);
            return allEdges.All(e => forward.GetValueOrDefault(e) == 1 && backward.GetValueOrDefault(e) == 1);
        }
    }

    public IEnumerable<Edge> Edges => Faces.SelectMany(f => f.Edges).Distinct();
}
