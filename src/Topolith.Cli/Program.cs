using Topolith.Geometry;
using Topolith.Meshing;
using Topolith.Modeling.Boolean;
using Topolith.Modeling.Primitives;
using Topolith.Topology;

namespace Topolith.Cli;

/// <summary>The command-line entry point: build a primitive or a boolean combination of two, and
/// export it to STL/DXF/STEP, all from one process invocation (no interactive REPL, no persisted
/// project file format -- a genuine, if minimal, "headless modeling" tool rather than an attempt at
/// a scaled-down version of the Studio GUI's own workflow).</summary>
internal static class Program
{
    internal static int Main(string[] args)
    {
        try
        {
            if (args.Length == 0)
            {
                PrintUsage();
                return 1;
            }

            return args[0] switch
            {
                "box" => RunBox(args),
                "cylinder" => RunCylinder(args),
                "sphere" => RunSphere(args),
                "cone" => RunCone(args),
                "boolean" => RunBoolean(args),
                "help" or "--help" or "-h" => PrintUsageAndSucceed(),
                _ => UnknownCommand(args[0]),
            };
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"error: {e.Message}");
            return 1;
        }
    }

    private static int RunBox(string[] args)
    {
        var opts = Options.Parse(args[1..]);
        double[] p = opts.RequirePositional(3, "box <width> <depth> <height> --out <file>");
        Solid solid = PrimitiveSolids.Box(p[0], p[1], p[2]);
        return ExportAndReport(solid, opts);
    }

    private static int RunCylinder(string[] args)
    {
        var opts = Options.Parse(args[1..]);
        double[] p = opts.RequirePositional(2, "cylinder <radius> <height> --out <file>");
        Solid solid = PrimitiveSolids.Cylinder(p[0], p[1]);
        return ExportAndReport(solid, opts);
    }

    private static int RunSphere(string[] args)
    {
        var opts = Options.Parse(args[1..]);
        double[] p = opts.RequirePositional(1, "sphere <radius> --out <file>");
        Solid solid = PrimitiveSolids.Sphere(p[0]);
        return ExportAndReport(solid, opts);
    }

    private static int RunCone(string[] args)
    {
        var opts = Options.Parse(args[1..]);
        double[] p = opts.Positionals.Count == 3
            ? opts.RequirePositional(3, "cone <baseRadius> <height> <topRadius> --out <file>")
            : opts.RequirePositional(2, "cone <baseRadius> <height> [<topRadius>] --out <file>");
        double topRadius = p.Length == 3 ? p[2] : 0;
        Solid solid = PrimitiveSolids.Cone(p[0], p[1], topRadius);
        return ExportAndReport(solid, opts);
    }

    private static int RunBoolean(string[] args)
    {
        var opts = Options.Parse(args[2..]);
        if (args.Length < 2)
        {
            throw new FormatException("boolean <union|subtract|intersect> <shapeA> <shapeB> --out <file>");
        }
        string op = args[1];
        if (opts.PositionalStrings.Count != 2)
        {
            throw new FormatException("boolean <union|subtract|intersect> <shapeA> <shapeB> --out <file>");
        }
        Solid a = ShapeSpec.Parse(opts.PositionalStrings[0]);
        Solid b = ShapeSpec.Parse(opts.PositionalStrings[1]);
        Mesh meshA = FaceTessellator.TessellateSolid(a);
        Mesh meshB = FaceTessellator.TessellateSolid(b);

        Mesh result = op switch
        {
            "union" => MeshBoolean.Union(meshA, meshB),
            "subtract" => MeshBoolean.Subtract(meshA, meshB),
            "intersect" => MeshBoolean.Intersect(meshA, meshB),
            _ => throw new FormatException($"unknown boolean operation '{op}' (expected union, subtract, or intersect)"),
        };

        Console.WriteLine($"boolean {op}:");
        Exporter.PrintMassProperties(result);
        if (opts.OutputPath is { } path)
        {
            Exporter.ExportMesh(result, path);
            Console.WriteLine($"  exported to:   {path}");
        }
        return 0;
    }

    private static int ExportAndReport(Solid solid, Options opts)
    {
        Console.WriteLine(solid.IsValid ? "solid is valid (watertight)." : "WARNING: solid is not watertight.");
        Mesh mesh = FaceTessellator.TessellateSolid(solid);
        Exporter.PrintMassProperties(mesh);
        if (opts.OutputPath is { } path)
        {
            Exporter.ExportSolid(solid, path);
            Console.WriteLine($"  exported to:   {path}");
        }
        return 0;
    }

    private static int UnknownCommand(string command)
    {
        Console.Error.WriteLine($"unknown command '{command}'");
        PrintUsage();
        return 1;
    }

    private static int PrintUsageAndSucceed()
    {
        PrintUsage();
        return 0;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("""
            Topolith -- a parametric CAD kernel CLI

            Usage:
              topolith box <width> <depth> <height> --out <file.stl|.dxf|.step>
              topolith cylinder <radius> <height> --out <file>
              topolith sphere <radius> --out <file>
              topolith cone <baseRadius> <height> [<topRadius>] --out <file>
              topolith boolean <union|subtract|intersect> <shapeA> <shapeB> --out <file.stl|.dxf>

            Shape specs for 'boolean' (kind:params[@x,y,z]):
              box:2,3,4          cylinder:2,5        sphere:1.5@1,1,1        cone:3,6,1

            Every command prints triangle count, surface area, volume, and bounding box; --out is
            optional (omit it to just report mass properties without writing a file).
            """);
    }
}
