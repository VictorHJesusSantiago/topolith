namespace Topolith.Sketch.Constraints;

public sealed class EqualRadiusConstraint : IConstraint
{
    private readonly IRadiusOwner _a;
    private readonly IRadiusOwner _b;

    public EqualRadiusConstraint(IRadiusOwner a, IRadiusOwner b)
    {
        _a = a;
        _b = b;
    }

    public int ResidualCount => 1;

    public void ComputeResiduals(Span<double> output) => output[0] = _a.Radius - _b.Radius;
}
