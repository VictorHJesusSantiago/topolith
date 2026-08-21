namespace Topolith.Sketch.Constraints;

/// <summary>
/// One geometric relationship to be satisfied — a residual function of the sketch's current,
/// live entity state that the solver drives toward zero. Every implementation reads directly from
/// the <see cref="SketchPoint"/>/<see cref="SketchLine"/>/etc. objects it was built with (never a
/// cached snapshot), which is what lets <c>Solving.NewtonRaphsonSolver</c> perturb one coordinate,
/// re-evaluate every constraint, and see the effect immediately — see that class's own docs for why
/// this numeric-Jacobian approach was chosen over hand-deriving an analytic gradient per constraint
/// type.
/// </summary>
public interface IConstraint
{
    /// <summary>How many scalar equations this constraint contributes (a coincidence constraint is
    /// 2 — matching X and matching Y — most others are 1).</summary>
    int ResidualCount { get; }

    /// <summary>Writes this constraint's current residual value(s) into <paramref name="output"/>
    /// (exactly <see cref="ResidualCount"/> entries). A satisfied constraint writes all zeros.</summary>
    void ComputeResiduals(Span<double> output);
}
