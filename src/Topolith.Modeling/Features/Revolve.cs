using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Geometry.Surfaces;
using Topolith.Topology;

namespace Topolith.Modeling.Features;

/// <summary>
/// Builds a solid of revolution by sweeping a <see cref="Profile2d"/> a full 360&#176; around an
/// axis lying in the same <see cref="Plane"/>. <b>Stated scope limit</b>: only a full revolution is
/// supported — a partial-angle revolve (which needs two flat end-cap faces, structurally similar to
/// <see cref="Extrude"/>'s caps) is real, common, and genuine follow-up work, not implemented here;
/// see <c>docs/ROADMAP.md</c>.
///
/// <para>A profile whose two open ends aren't already connected (i.e. it isn't a closed loop, like
/// <see cref="Extrude"/> requires) must instead have both open ends lying <em>on</em> the axis — a
/// semicircle from one point on the axis to another (the standard way to build a sphere) or a
/// two-segment "L" from an off-axis rim point down to an on-axis point and up along the axis to
/// another off-axis point (a cone/frustum) are exactly this shape. An on-axis endpoint sweeps to a
/// single point (a pole) rather than a circle, which is what closes the resulting surface there
/// with no separate cap needed — the same role a closed profile's own loop closure plays when it
/// never touches the axis at all (e.g. revolving an off-axis closed circle into a torus).</para>
/// </summary>
public static class Revolve
{
    public static Solid Run(Profile2d profile, Plane plane, Point2 axisPoint, Vector2 axisDirection)
    {
        Vector2 axisDirNormalized = axisDirection.Normalized();
        Point3 axisOrigin3d = plane.ToWorld(axisPoint);
        Vector3 axisDir3d = plane.ToWorldDirection(axisDirNormalized).Normalized();

        double DistanceFromAxis(Point2 p) => Math.Abs(axisDirNormalized.Cross(p - axisPoint));

        var points = new List<Point2> { profile.Curves[0].Start };
        foreach (ICurve2d c in profile.Curves)
        {
            points.Add(c.End);
        }
        if (profile.IsClosed)
        {
            points.RemoveAt(points.Count - 1); // last point duplicates the first
        }
        else
        {
            if (DistanceFromAxis(points[0]) > Tolerance.Linear || DistanceFromAxis(points[^1]) > Tolerance.Linear)
            {
                throw new ArgumentException("an open revolve profile must touch the axis at both of its unconnected ends");
            }
        }

        int n = profile.Curves.Count;
        var vertices = points.Select(p => new Vertex(plane.ToWorld(p))).ToArray();

        var profileEdges = new Edge[n];
        for (int i = 0; i < n; i++)
        {
            int endIdx = profile.IsClosed ? (i + 1) % n : i + 1;
            profileEdges[i] = new Edge(profile.Curves[i].ToCurve3d(plane), vertices[i], vertices[endIdx]);
        }

        var seams = new Edge?[points.Count];
        for (int k = 0; k < points.Count; k++)
        {
            double r = DistanceFromAxis(points[k]);
            if (r <= Tolerance.Linear)
            {
                continue; // on-axis: a pole, not a seam
            }
            Point3 vertexPos = vertices[k].Position;
            Point3 centerOnAxis = axisOrigin3d + axisDir3d * axisDir3d.Dot(vertexPos - axisOrigin3d);
            Vector3 xAxisHint = (vertexPos - centerOnAxis).Normalized();
            var circle = new Circle3d(centerOnAxis, axisDir3d, r, xAxisHint);
            seams[k] = new Edge(circle, vertices[k], vertices[k]);
        }

        var sideFaces = new Face[n];
        for (int i = 0; i < n; i++)
        {
            int startIdx = i;
            int endIdx = profile.IsClosed ? (i + 1) % n : i + 1;

            var wireEdges = new List<WireEdge> { new(profileEdges[i], false) };
            if (seams[endIdx] is { } endSeam)
            {
                wireEdges.Add(new WireEdge(endSeam, false));
            }
            wireEdges.Add(new WireEdge(profileEdges[i], true));
            if (seams[startIdx] is { } startSeam)
            {
                wireEdges.Add(new WireEdge(startSeam, true));
            }

            var surface = new RevolutionSurface(profileEdges[i].Curve, axisOrigin3d, axisDir3d, 0, 2 * Math.PI);
            sideFaces[i] = new Face(surface, new Wire(wireEdges), reversed: true);
        }

        return new Solid(new Shell(sideFaces));
    }
}
