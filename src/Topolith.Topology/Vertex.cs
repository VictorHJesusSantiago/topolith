using Topolith.Geometry;

namespace Topolith.Topology;

/// <summary>A single located point in the B-rep — the 0-dimensional building block every
/// <see cref="Edge"/> starts and ends at. Reference-identity matters here (two vertices at the
/// same position are still two distinct topological vertices unless a caller explicitly merges
/// them, e.g. <c>Modeling</c>'s primitive builders reuse the same <see cref="Vertex"/> instance
/// everywhere two edges are meant to meet) — this is what makes "is this shell watertight"
/// answerable by simple edge-sharing checks rather than a position-based fuzzy match.</summary>
public sealed class Vertex
{
    public Point3 Position { get; }

    public Vertex(Point3 position)
    {
        Position = position;
    }
}
