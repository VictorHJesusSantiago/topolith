using Topolith.Geometry;

namespace Topolith.Topology;

/// <summary>One directed use of an <see cref="Topology.Edge"/> within a <see cref="Wire"/> —
/// <see cref="Reversed"/> is true when the wire traverses the edge from its
/// <see cref="Topology.Edge.End"/> to its <see cref="Topology.Edge.Start"/>, which is what lets
/// the same physical edge appear correctly oriented in two different wires that share it (an
/// interior edge shared by two adjacent faces is walked in opposite directions by each face's
/// boundary wire — the standard B-rep half-edge convention).</summary>
public readonly record struct WireEdge(Edge Edge, bool Reversed)
{
    public Vertex StartVertex => Reversed ? Edge.End : Edge.Start;
    public Vertex EndVertex => Reversed ? Edge.Start : Edge.End;
}

/// <summary>A closed loop of edges bounding a <see cref="Face"/> — either the face's single outer
/// boundary or one of its inner boundaries (a hole). Validated at construction to actually close
/// (each edge's end vertex is the next edge's start vertex, reference-identity, and the loop
/// returns to its own start) — an open "wire" is a contradiction in terms for what this type is
/// used for, so it is rejected immediately rather than producing a face with a silently invalid
/// boundary later.</summary>
public sealed class Wire
{
    public IReadOnlyList<WireEdge> Edges { get; }

    public Wire(IReadOnlyList<WireEdge> edges)
    {
        if (edges.Count == 0)
        {
            throw new ArgumentException("a wire must contain at least one edge");
        }
        for (int i = 0; i < edges.Count; i++)
        {
            Vertex end = edges[i].EndVertex;
            Vertex nextStart = edges[(i + 1) % edges.Count].StartVertex;
            if (!ReferenceEquals(end, nextStart))
            {
                throw new ArgumentException(
                    $"wire is not closed: edge {i}'s end vertex is not edge {(i + 1) % edges.Count}'s start vertex");
            }
        }
        Edges = edges;
    }

    public IEnumerable<Vertex> Vertices => Edges.Select(e => e.StartVertex);

    /// <summary>Every point along the wire, in traversal order, sampled at <paramref name="samplesPerEdge"/>
    /// points per edge (plus each edge's own start) — used both by the sketch-profile-to-wire
    /// mapping's validation and by the 2D triangulation of planar faces.</summary>
    public IEnumerable<Point3> Sample(int samplesPerEdge = 16)
    {
        foreach (WireEdge we in Edges)
        {
            double t0 = we.Reversed ? we.Edge.ParamEnd : we.Edge.ParamStart;
            double t1 = we.Reversed ? we.Edge.ParamStart : we.Edge.ParamEnd;
            for (int i = 0; i < samplesPerEdge; i++)
            {
                double t = t0 + (t1 - t0) * i / samplesPerEdge;
                yield return we.Edge.PointAt(t);
            }
        }
    }
}
