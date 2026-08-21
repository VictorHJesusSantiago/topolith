using Topolith.Sketch.Constraints;

namespace Topolith.Sketch.Solving;

/// <summary>
/// Drives a <see cref="SketchDocument"/>'s entities to satisfy every constraint, via
/// Levenberg-Marquardt (damped Gauss-Newton) over a <em>numeric</em> (finite-difference) Jacobian.
///
/// <h2>Why a numeric Jacobian, not hand-derived analytic gradients per constraint type</h2>
/// A production geometric constraint solver typically hand-derives (or symbolically
/// differentiates) each constraint's exact partial derivatives for speed. This kernel evaluates the
/// Jacobian by perturbing each unknown and re-running every constraint's own
/// <see cref="IConstraint.ComputeResiduals"/> — asymptotically slower (O(unknowns) extra residual
/// evaluations per iteration instead of O(1) closed-form derivatives), but it means adding a new
/// constraint type is exactly one <see cref="IConstraint"/> implementation with zero calculus to
/// verify, and it is trivially, structurally impossible for a constraint's residual and its
/// gradient to silently disagree (a real, recurring class of bug in hand-differentiated solvers).
/// At realistic sketch sizes (tens to a few hundred unknowns) the performance cost is not
/// observable to an interactive user; a very large sketch is exactly where a real kernel would
/// need to pay for analytic derivatives, which this project's stated scope does not reach (see
/// <c>docs/ROADMAP.md</c>).
///
/// <h2>Why Levenberg-Marquardt, not plain Newton-Raphson</h2>
/// A sketch's constraint system is very often singular or near-singular at some point during
/// convergence (a redundant-but-consistent constraint, or a symmetric configuration with more than
/// one valid solution nearby) — plain Newton-Raphson's linear solve can fail or overshoot wildly in
/// exactly those cases. LM's damping term smoothly interpolates between a full Gauss-Newton step
/// (fast, when the local system is well-conditioned) and a small gradient-descent step (robust,
/// when it isn't), backing off automatically whenever a trial step would make the residual worse.
/// </summary>
public static class NewtonRaphsonSolver
{
    private readonly record struct Unknown(Func<double> Get, Action<double> Set);

    public static SolveResult Solve(SketchDocument document, int maxIterations = 100, double tolerance = 1e-9)
    {
        List<Unknown> unknowns = CollectUnknowns(document);
        int n = unknowns.Count;
        int m = document.TotalResidualCount;
        int degreesOfFreedom = n - m;

        if (m == 0)
        {
            return new SolveResult(true, 0, 0, degreesOfFreedom);
        }

        double[] residuals = new double[m];
        EvaluateResiduals(document, residuals);
        double currentNorm = Norm(residuals);

        if (n == 0)
        {
            // No unknowns to move (every entity is fixed) -- either already satisfied or
            // unsatisfiable; either way there is nothing further this solver can do.
            return new SolveResult(currentNorm < tolerance, 0, currentNorm, degreesOfFreedom);
        }

        double lambda = 1e-3;

        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            if (currentNorm < tolerance)
            {
                return new SolveResult(true, iteration, currentNorm, degreesOfFreedom);
            }

            double[,] jacobian = ComputeJacobian(document, unknowns, residuals);
            double[,] jtj = new double[n, n];
            double[] jtf = new double[n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < m; k++)
                    {
                        sum += jacobian[k, i] * jacobian[k, j];
                    }
                    jtj[i, j] = sum;
                }
                double fSum = 0;
                for (int k = 0; k < m; k++)
                {
                    fSum += jacobian[k, i] * residuals[k];
                }
                jtf[i] = fSum;
            }

            double[] originalX = unknowns.Select(u => u.Get()).ToArray();
            bool improved = false;

            for (int attempt = 0; attempt < 40 && !improved; attempt++)
            {
                var a = new double[n, n];
                var b = new double[n];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        a[i, j] = jtj[i, j];
                    }
                    a[i, i] += lambda * Math.Max(jtj[i, i], 1e-10); // classic Marquardt diagonal scaling
                    b[i] = -jtf[i];
                }

                var delta = new double[n];
                if (!DenseLinearSolver.TrySolve(a, b, delta))
                {
                    lambda *= 10;
                    continue;
                }

                for (int i = 0; i < n; i++)
                {
                    unknowns[i].Set(originalX[i] + delta[i]);
                }
                var trialResiduals = new double[m];
                EvaluateResiduals(document, trialResiduals);
                double trialNorm = Norm(trialResiduals);

                if (trialNorm < currentNorm || double.IsNaN(currentNorm))
                {
                    residuals = trialResiduals;
                    currentNorm = trialNorm;
                    lambda = Math.Max(lambda / 10, 1e-12);
                    improved = true;
                }
                else
                {
                    for (int i = 0; i < n; i++)
                    {
                        unknowns[i].Set(originalX[i]); // revert before the next, more-damped attempt
                    }
                    lambda *= 10;
                }
            }

            if (!improved)
            {
                return new SolveResult(false, iteration, currentNorm, degreesOfFreedom);
            }
        }

        return new SolveResult(currentNorm < tolerance, maxIterations, currentNorm, degreesOfFreedom);
    }

    private static List<Unknown> CollectUnknowns(SketchDocument document)
    {
        var unknowns = new List<Unknown>();
        foreach (SketchPoint p in document.Points)
        {
            if (p.IsFixed) continue;
            unknowns.Add(new Unknown(() => p.X, v => p.X = v));
            unknowns.Add(new Unknown(() => p.Y, v => p.Y = v));
        }
        foreach (SketchCircle c in document.Circles)
        {
            unknowns.Add(new Unknown(() => c.Radius, v => c.Radius = v));
        }
        foreach (SketchArc a in document.Arcs)
        {
            unknowns.Add(new Unknown(() => a.Radius, v => a.Radius = v));
        }
        return unknowns;
    }

    private static void EvaluateResiduals(SketchDocument document, double[] output)
    {
        int offset = 0;
        foreach (IConstraint c in document.Constraints)
        {
            c.ComputeResiduals(output.AsSpan(offset, c.ResidualCount));
            offset += c.ResidualCount;
        }
    }

    private static double[,] ComputeJacobian(SketchDocument document, List<Unknown> unknowns, double[] baseline)
    {
        int m = baseline.Length;
        int n = unknowns.Count;
        var jacobian = new double[m, n];
        var perturbed = new double[m];

        for (int j = 0; j < n; j++)
        {
            double original = unknowns[j].Get();
            double h = Math.Max(Math.Abs(original) * 1e-7, 1e-8);
            unknowns[j].Set(original + h);
            EvaluateResiduals(document, perturbed);
            unknowns[j].Set(original);

            for (int k = 0; k < m; k++)
            {
                jacobian[k, j] = (perturbed[k] - baseline[k]) / h;
            }
        }
        return jacobian;
    }

    private static double Norm(double[] v)
    {
        double sum = 0;
        foreach (double x in v) sum += x * x;
        return Math.Sqrt(sum);
    }
}
