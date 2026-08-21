using Topolith.Geometry;

namespace Topolith.Meshing;

/// <summary>
/// A plain "triangle soup": every triangle owns its own 3 vertices, with no welding/deduplication
/// of coincident positions across triangles. A real production mesh format usually shares vertices
/// between adjacent triangles (for smaller files and smooth-shading normals); this kernel doesn't
/// need either — STL's own on-disk format is triangle soup already, and every consumer here (STL/DXF
/// export, mesh boolean, mass properties) only ever needs one triangle at a time. Sharing vertices
/// would need a spatial-hash welding pass for zero benefit to any actual consumer, so it's a
/// deliberately skipped optimization, not an oversight.
/// </summary>
public sealed class Mesh
{
    private readonly List<Point3> _vertices = [];
    private readonly List<(int A, int B, int C)> _triangles = [];

    public IReadOnlyList<Point3> Vertices => _vertices;
    public IReadOnlyList<(int A, int B, int C)> Triangles => _triangles;

    public int TriangleCount => _triangles.Count;

    /// <summary>Appends one triangle, skipping it silently if it has (near-)zero area — a
    /// degenerate triangle here is always the harmless byproduct of tessellating a surface
    /// singularity (a cone's apex, a sphere's pole), never a sign of bad input, so there is nothing
    /// useful to report by rejecting it loudly.</summary>
    public void AddTriangle(Point3 p0, Point3 p1, Point3 p2)
    {
        Vector3 cross = (p1 - p0).Cross(p2 - p0);
        // Must be strict enough that anything accepted here can later be safely normalized by
        // FaceNormal (Vector3.Normalized()'s own zero-check uses Tolerance.Linear) -- a looser
        // threshold here than there is exactly the gap a sliver triangle can fall into: accepted
        // as "non-degenerate enough to store" but still too small to normalize, crashing whichever
        // exporter calls FaceNormal on it later instead of at the point the triangle was created.
        if (cross.Length < Tolerance.Linear)
        {
            return;
        }
        int i0 = _vertices.Count;
        _vertices.Add(p0);
        _vertices.Add(p1);
        _vertices.Add(p2);
        _triangles.Add((i0, i0 + 1, i0 + 2));
    }

    /// <summary>Appends every triangle of <paramref name="other"/>, re-indexed into this mesh's own
    /// vertex list — how <c>Modeling</c> assembles one solid's mesh from each of its faces'
    /// independently-tessellated pieces.</summary>
    public void Append(Mesh other)
    {
        int offset = _vertices.Count;
        _vertices.AddRange(other._vertices);
        foreach ((int a, int b, int c) in other._triangles)
        {
            _triangles.Add((a + offset, b + offset, c + offset));
        }
    }

    public (Point3 A, Point3 B, Point3 C) GetTriangle(int index)
    {
        (int a, int b, int c) = _triangles[index];
        return (_vertices[a], _vertices[b], _vertices[c]);
    }

    public Vector3 FaceNormal(int triangleIndex)
    {
        (Point3 a, Point3 b, Point3 c) = GetTriangle(triangleIndex);
        return (b - a).Cross(c - a).Normalized();
    }

    public double SurfaceArea()
    {
        double total = 0;
        for (int i = 0; i < TriangleCount; i++)
        {
            (Point3 a, Point3 b, Point3 c) = GetTriangle(i);
            total += (b - a).Cross(c - a).Length / 2.0;
        }
        return total;
    }

    /// <summary>The enclosed volume of a closed, consistently-outward-oriented mesh, via the
    /// divergence theorem applied per triangle (the signed volume of the tetrahedron from the
    /// origin to each triangle, summed) — the standard technique, correct regardless of the mesh's
    /// position in space and independent of vertex welding, which is exactly why it doesn't need
    /// this class to have one.</summary>
    public double SignedVolume()
    {
        double total = 0;
        for (int i = 0; i < TriangleCount; i++)
        {
            (Point3 a, Point3 b, Point3 c) = GetTriangle(i);
            total += a.ToVector().Dot(b.ToVector().Cross(c.ToVector())) / 6.0;
        }
        return total;
    }

    public Box3 BoundingBox()
    {
        var box = Box3.Empty;
        foreach (Point3 v in _vertices)
        {
            box = box.Union(v);
        }
        return box;
    }
}
