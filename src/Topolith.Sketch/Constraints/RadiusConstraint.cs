namespace Topolith.Sketch.Constraints;

/// <summary>Pins a circle or arc's radius to a fixed value — the constraint behind every radius/
/// diameter dimension in a sketch (a diameter dimension is simply <c>value / 2</c> at the call site).</summary>
public sealed class RadiusConstraint : IConstraint
{
    private readonly IRadiusOwner _owner;
    private readonly double _value;

    public RadiusConstraint(IRadiusOwner owner, double value)
    {
        _owner = owner;
        _value = value;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _owner.Radius - _value;
}
