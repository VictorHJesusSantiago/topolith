using Topolith.Geometry;

namespace Topolith.Modeling.Boolean;

/// <summary>One triangle as the BSP algorithm works with it: three raw points, no mesh-index
/// bookkeeping (that only matters once triangles are collected back into a <c>Meshing.Mesh</c> at
/// the very end).</summary>
internal readonly record struct BspTriangle(Point3 A, Point3 B, Point3 C)
{
    public Vector3 Normal => (B - A).Cross(C - A).Normalized();
}
