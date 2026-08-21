using Topolith.Geometry;

namespace Topolith.Sketch;

public sealed class SketchLine
{
    public SketchPoint Start { get; }
    public SketchPoint End { get; }

    public SketchLine(SketchPoint start, SketchPoint end)
    {
        Start = start;
        End = end;
    }

    /// <summary>The live (unnormalized) direction vector, read directly from the current point
    /// positions — deliberately not cached, since the whole point of this type is to stay valid
    /// while the solver mutates <see cref="Start"/>/<see cref="End"/> underneath it.</summary>
    public Vector2 Direction => End.ToPoint2() - Start.ToPoint2();

    public double Length => Start.ToPoint2().DistanceTo(End.ToPoint2());
}
