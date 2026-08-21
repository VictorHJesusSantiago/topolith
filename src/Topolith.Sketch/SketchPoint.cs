using Topolith.Geometry;

namespace Topolith.Sketch;

/// <summary>
/// One 2D unknown position in a sketch. Deliberately mutable (unlike <see cref="Point2"/>) — the
/// solver drives a sketch to a solution by repeatedly nudging every non-fixed point's
/// <see cref="X"/>/<see cref="Y"/> directly and re-evaluating every constraint's residual against
/// the live values, rather than threading an immutable parameter vector through opaque constraint
/// objects. See <c>Solving/NewtonRaphsonSolver</c>'s own docs for why that's the simpler, and
/// entirely standard, way to implement this.
/// </summary>
public sealed class SketchPoint
{
    public double X { get; set; }
    public double Y { get; set; }

    /// <summary>A fixed point contributes no unknowns to the solve — used for the sketch origin
    /// and for any point the user has explicitly pinned in place.</summary>
    public bool IsFixed { get; set; }

    public SketchPoint(double x, double y, bool isFixed = false)
    {
        X = x;
        Y = y;
        IsFixed = isFixed;
    }

    public Point2 ToPoint2() => new(X, Y);

    public void Set(Point2 p)
    {
        X = p.X;
        Y = p.Y;
    }
}
