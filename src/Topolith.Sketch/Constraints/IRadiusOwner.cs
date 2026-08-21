namespace Topolith.Sketch.Constraints;

/// <summary>Implemented by both <see cref="SketchCircle"/> and <see cref="SketchArc"/> so
/// <see cref="RadiusConstraint"/> and <see cref="EqualRadiusConstraint"/> can target either
/// without a separate constraint type per entity kind.</summary>
public interface IRadiusOwner
{
    double Radius { get; set; }
}
