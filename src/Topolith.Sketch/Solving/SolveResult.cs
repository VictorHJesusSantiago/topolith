namespace Topolith.Sketch.Solving;

/// <summary><see cref="DegreesOfFreedom"/> is <c>unknowns - residual equations</c>: positive means
/// the sketch is under-constrained (a genuine, common, and valid state mid-design — it just means
/// some entities can still move), zero means exactly constrained, negative means over-constrained
/// (more equations than unknowns; solvable only if the extra equations happen to be consistent
/// with the rest, which <see cref="Converged"/> reports either way).</summary>
public sealed record SolveResult(bool Converged, int Iterations, double FinalResidualNorm, int DegreesOfFreedom);
