using System.Globalization;
using Topolith.Geometry;
using Topolith.Geometry.Curves;
using Topolith.Geometry.Surfaces;
using Topolith.Topology;

namespace Topolith.Io.Step;

/// <summary>
/// Writes a <see cref="Topology.Solid"/> as a real (if scoped) ISO-10303-21 (STEP) file, AP214
/// entity subset: <c>MANIFOLD_SOLID_BREP</c> built from <c>ADVANCED_FACE</c>s, each with genuine
/// analytic surface geometry (<c>PLANE</c>, <c>SURFACE_OF_LINEAR_EXTRUSION</c>,
/// <c>SURFACE_OF_REVOLUTION</c> — matching exactly the surface types <see cref="Modeling"/>'s
/// features actually produce, see <see cref="Extrude"/>/<see cref="Revolve"/>) and real edge curves
/// (<c>LINE</c>, <c>CIRCLE</c>). Every B-rep <see cref="Vertex"/>/<see cref="Edge"/> shared between
/// multiple faces is written exactly once and referenced by entity id everywhere else it's used —
/// the same sharing the in-memory B-rep already has, preserved on disk rather than flattened into
/// a triangle soup the way STL/DXF necessarily are.
///
/// <para><b>Stated scope limit</b>: no NURBS/B-spline surfaces or curves — this kernel never
/// produces any (see <c>docs/ROADMAP.md</c> on the analytic-and-swept-surfaces-only design), so
/// there is nothing to map for them. A boolean-operation result (a <c>Meshing.Mesh</c>, not a
/// <c>Solid</c> — see <c>Modeling.Boolean.MeshBoolean</c>'s own docs) cannot be exported to STEP at
/// all; only solids built directly by primitives/<c>Extrude</c>/<c>Revolve</c> can.</para>
/// </summary>
public sealed class StepWriter
{
    private readonly List<string> _lines = [];
    private int _nextId = 1;

    private readonly Dictionary<Vertex, int> _vertexPoints = [];
    private readonly Dictionary<Edge, int> _edgeCurves = [];

    public static void Write(Solid solid, TextWriter output, string fileName = "topolith-export.step")
    {
        var writer = new StepWriter();
        int brepId = writer.WriteBody(solid);
        writer.WriteFile(output, fileName, [brepId]);
    }

    /// <summary>Writes a multi-body <see cref="Compound"/> as several independent solid models
    /// inside one <c>SHAPE_REPRESENTATION</c> — which is exactly what the schema's list-valued
    /// <c>items</c> is for, and how a real CAD assembly file holds more than one body. Vertices
    /// and edges are still shared and written once each across the whole file, so two bodies that
    /// happen to reference the same <see cref="Edge"/> object do not duplicate it.</summary>
    public static void Write(Compound compound, TextWriter output, string fileName = "topolith-export.step")
    {
        if (compound.Solids.Count == 0)
        {
            throw new ArgumentException("cannot export an empty compound", nameof(compound));
        }
        var writer = new StepWriter();
        List<int> brepIds = [.. compound.Solids.Select(writer.WriteBody)];
        writer.WriteFile(output, fileName, brepIds);
    }

    /// <summary>One solid body. A solid with no voids is a plain <c>MANIFOLD_SOLID_BREP</c>; one
    /// carrying <see cref="Solid.InnerShells"/> (see <c>Modeling.Features.Hollow</c>) is a
    /// <c>BREP_WITH_VOIDS</c>, whose voids the schema requires as <c>ORIENTED_CLOSED_SHELL</c>s
    /// rather than bare shells. Each is emitted with <c>.F.</c> orientation, the STEP-level
    /// statement of the same thing this kernel records as a flipped <see cref="Face.Reversed"/> on
    /// every void face: the shell's normals point into the void, away from the material.</summary>
    private int WriteBody(Solid solid)
    {
        int outerShellId = WriteShell(solid.OuterShell);
        if (solid.InnerShells.Count == 0)
        {
            return Emit($"MANIFOLD_SOLID_BREP('Topolith Solid',#{outerShellId})");
        }

        var voidIds = new List<int>();
        foreach (Shell inner in solid.InnerShells)
        {
            int shellId = WriteShell(inner);
            voidIds.Add(Emit($"ORIENTED_CLOSED_SHELL('',*,#{shellId},.F.)"));
        }
        return Emit($"BREP_WITH_VOIDS('Topolith Solid',#{outerShellId},({string.Join(",", voidIds.Select(id => $"#{id}"))}))");
    }

    private int Emit(string content)
    {
        int id = _nextId++;
        _lines.Add($"#{id} = {content};");
        return id;
    }

    private void WriteFile(TextWriter output, string fileName, IReadOnlyList<int> brepIds)
    {
        output.WriteLine("ISO-10303-21;");
        output.WriteLine("HEADER;");
        output.WriteLine("FILE_DESCRIPTION((''),'2;1');");
        output.WriteLine($"FILE_NAME('{fileName}','{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss}',(''),(''),'Topolith','Topolith','');");
        output.WriteLine("FILE_SCHEMA(('AUTOMOTIVE_DESIGN'));");
        output.WriteLine("ENDSEC;");
        output.WriteLine("DATA;");
        foreach (string line in _lines)
        {
            output.WriteLine(line);
        }
        string items = string.Join(",", brepIds.Select(id => $"#{id}"));
        output.WriteLine($"#{_nextId} = SHAPE_REPRESENTATION('Topolith Export',({items}),$);");
        output.WriteLine("ENDSEC;");
        output.WriteLine("END-ISO-10303-21;");
    }

    private int WriteShell(Shell shell)
    {
        var faceIds = shell.Faces.Select(WriteFace).ToList();
        return Emit($"CLOSED_SHELL('',({string.Join(",", faceIds.Select(id => $"#{id}"))}))");
    }

    private int WriteFace(Face face)
    {
        int surfaceId = WriteSurface(face.Surface);
        var boundIds = new List<int>();
        int outerLoopId = WriteEdgeLoop(face.OuterLoop);
        boundIds.Add(Emit($"FACE_OUTER_BOUND('',#{outerLoopId},.T.)"));
        foreach (Wire inner in face.InnerLoops)
        {
            int innerLoopId = WriteEdgeLoop(inner);
            boundIds.Add(Emit($"FACE_BOUND('',#{innerLoopId},.T.)"));
        }
        string sameSense = face.Reversed ? ".F." : ".T.";
        return Emit($"ADVANCED_FACE('',({string.Join(",", boundIds.Select(id => $"#{id}"))}),#{surfaceId},{sameSense})");
    }

    private int WriteEdgeLoop(Wire wire)
    {
        var orientedEdgeIds = wire.Edges.Select(we =>
        {
            int edgeCurveId = WriteEdgeCurve(we.Edge);
            string orientation = we.Reversed ? ".F." : ".T.";
            return Emit($"ORIENTED_EDGE('',*,*,#{edgeCurveId},{orientation})");
        }).ToList();
        return Emit($"EDGE_LOOP('',({string.Join(",", orientedEdgeIds.Select(id => $"#{id}"))}))");
    }

    private int WriteEdgeCurve(Edge edge)
    {
        if (_edgeCurves.TryGetValue(edge, out int existing))
        {
            return existing;
        }
        int startId = WriteVertexPoint(edge.Start);
        int endId = WriteVertexPoint(edge.End);
        int curveId = WriteCurve(edge.Curve);
        int id = Emit($"EDGE_CURVE('',#{startId},#{endId},#{curveId},.T.)");
        _edgeCurves[edge] = id;
        return id;
    }

    private int WriteVertexPoint(Vertex vertex)
    {
        if (_vertexPoints.TryGetValue(vertex, out int existing))
        {
            return existing;
        }
        int pointId = WritePoint(vertex.Position);
        int id = Emit($"VERTEX_POINT('',#{pointId})");
        _vertexPoints[vertex] = id;
        return id;
    }

    private int WriteCurve(ICurve3d curve) => curve switch
    {
        Line3d line => WriteLine(line),
        Circle3d circle => WriteCircle(circle.Center, circle.Normal, circle.XAxis, circle.Radius),
        Arc3d arc => WriteCircle(arc.Center, arc.Normal, arc.XAxis, arc.Radius),
        _ => throw new NotSupportedException($"STEP export does not support curve type {curve.GetType().Name}"),
    };

    private int WriteLine(Line3d line)
    {
        int pointId = WritePoint(line.P0);
        Vector3 dir = line.Direction;
        int vectorDirId = WriteDirection(dir);
        int vectorId = Emit($"VECTOR('',#{vectorDirId},1.0)");
        return Emit($"LINE('',#{pointId},#{vectorId})");
    }

    private int WriteCircle(Point3 center, Vector3 normal, Vector3 xAxis, double radius)
    {
        int placementId = WriteAxis2Placement(center, normal, xAxis);
        return Emit($"CIRCLE('',#{placementId},{F(radius)})");
    }

    private int WriteSurface(ISurface surface) => surface switch
    {
        PlaneSurface plane => WritePlane(plane.Plane),
        CylindricalSurface cyl => WriteCylinder(cyl),
        ConicalSurface cone => WriteCone(cone),
        SphericalSurface sphere => WriteSphere(sphere),
        ToroidalSurface torus => WriteTorus(torus),
        LinearExtrusionSurface extrusion => WriteLinearExtrusion(extrusion),
        RevolutionSurface revolution => WriteRevolution(revolution),
        _ => throw new NotSupportedException($"STEP export does not support surface type {surface.GetType().Name}"),
    };

    private int WritePlane(Plane plane)
    {
        int placementId = WriteAxis2Placement(plane.Origin, plane.Normal, plane.U);
        return Emit($"PLANE('',#{placementId})");
    }

    private int WriteCylinder(CylindricalSurface cyl)
    {
        int placementId = WriteAxis2Placement(cyl.Origin, cyl.Axis, cyl.XAxis);
        return Emit($"CYLINDRICAL_SURFACE('',#{placementId},{F(cyl.Radius)})");
    }

    private int WriteCone(ConicalSurface cone)
    {
        int placementId = WriteAxis2Placement(cone.Apex, cone.Axis, cone.XAxis);
        return Emit($"CONICAL_SURFACE('',#{placementId},0.0,{F(cone.HalfAngle)})");
    }

    private int WriteSphere(SphericalSurface sphere)
    {
        int placementId = WriteAxis2Placement(sphere.Center, sphere.Axis, sphere.XAxis);
        return Emit($"SPHERICAL_SURFACE('',#{placementId},{F(sphere.Radius)})");
    }

    private int WriteTorus(ToroidalSurface torus)
    {
        int placementId = WriteAxis2Placement(torus.Center, torus.Axis, torus.XAxis);
        return Emit($"TOROIDAL_SURFACE('',#{placementId},{F(torus.MajorRadius)},{F(torus.MinorRadius)})");
    }

    private int WriteLinearExtrusion(LinearExtrusionSurface extrusion)
    {
        int profileCurveId = WriteCurve(extrusion.Profile);
        Vector3 dir = extrusion.Direction * extrusion.Distance;
        int vectorDirId = WriteDirection(dir.Normalized());
        int vectorId = Emit($"VECTOR('',#{vectorDirId},{F(dir.Length)})");
        return Emit($"SURFACE_OF_LINEAR_EXTRUSION('',#{profileCurveId},#{vectorId})");
    }

    private int WriteRevolution(RevolutionSurface revolution)
    {
        int profileCurveId = WriteCurve(revolution.Profile);
        int placementId = WriteAxis2Placement(revolution.AxisOrigin, revolution.AxisDirection, revolution.AxisDirection.ArbitraryPerpendicular());
        return Emit($"SURFACE_OF_REVOLUTION('',#{profileCurveId},#{placementId})");
    }

    private int WritePoint(Point3 p) => Emit($"CARTESIAN_POINT('',({F(p.X)},{F(p.Y)},{F(p.Z)}))");

    private int WriteDirection(Vector3 v) => Emit($"DIRECTION('',({F(v.X)},{F(v.Y)},{F(v.Z)}))");

    private int WriteAxis2Placement(Point3 origin, Vector3 axis, Vector3 refDirection)
    {
        int originId = WritePoint(origin);
        int axisId = WriteDirection(axis.Normalized());
        // The reference direction must be exactly perpendicular to the axis for a valid
        // AXIS2_PLACEMENT_3D -- re-orthogonalize rather than trust the caller's raw vector, the
        // same Gram-Schmidt step Plane's own constructor performs for the same reason.
        Vector3 n = axis.Normalized();
        Vector3 r = refDirection - n * n.Dot(refDirection);
        Vector3 refDir = (Tolerance.IsZero(r.Length) ? n.ArbitraryPerpendicular() : r).Normalized();
        int refId = WriteDirection(refDir);
        return Emit($"AXIS2_PLACEMENT_3D('',#{originId},#{axisId},#{refId})");
    }

    /// <summary>Formats a real number the way STEP's own EXPRESS grammar requires: always with a
    /// decimal point (a bare "2" parses as an INTEGER, not a REAL, in a STEP file -- <c>"2."</c> is
    /// the correct, if unusual-looking, way to write the real number two).</summary>
    private static string F(double v)
    {
        string s = v.ToString("G7", CultureInfo.InvariantCulture);
        return s.Contains('.') || s.Contains('E') || s.Contains('e') ? s : s + ".";
    }
}
