using Topolith.Sketch.Constraints;

namespace Topolith.Sketch;

public sealed class SketchCircle : IRadiusOwner
{
    public SketchPoint Center { get; }
    public double Radius { get; set; }

    public SketchCircle(SketchPoint center, double radius)
    {
        Center = center;
        Radius = radius;
    }
}
