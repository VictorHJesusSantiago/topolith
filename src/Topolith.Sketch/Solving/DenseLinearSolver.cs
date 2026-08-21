namespace Topolith.Sketch.Solving;

/// <summary>Gaussian elimination with partial pivoting for a square dense linear system — the one
/// piece of numerical linear algebra <see cref="NewtonRaphsonSolver"/> needs to solve the damped
/// normal equations at every iteration. Sketch-sized systems (tens to a few hundred unknowns) are
/// far too small to justify a sparse or iterative solver; dense elimination is both simpler and
/// fast enough.</summary>
internal static class DenseLinearSolver
{
    /// <summary>Solves <c>A x = b</c> in place (both <paramref name="a"/> and <paramref name="b"/>
    /// are overwritten as scratch space). Returns <see langword="false"/> if the system is
    /// numerically singular (a pivot too close to zero even after row swapping) — the caller
    /// (Levenberg-Marquardt) is expected to respond by increasing its damping factor and retrying
    /// rather than treating this as a hard failure.</summary>
    public static bool TrySolve(double[,] a, double[] b, double[] x)
    {
        int n = b.Length;
        for (int col = 0; col < n; col++)
        {
            int pivotRow = col;
            double pivotMagnitude = Math.Abs(a[col, col]);
            for (int row = col + 1; row < n; row++)
            {
                double magnitude = Math.Abs(a[row, col]);
                if (magnitude > pivotMagnitude)
                {
                    pivotMagnitude = magnitude;
                    pivotRow = row;
                }
            }
            if (pivotMagnitude < 1e-14)
            {
                return false;
            }
            if (pivotRow != col)
            {
                for (int k = 0; k < n; k++)
                {
                    (a[col, k], a[pivotRow, k]) = (a[pivotRow, k], a[col, k]);
                }
                (b[col], b[pivotRow]) = (b[pivotRow], b[col]);
            }

            double pivot = a[col, col];
            for (int row = col + 1; row < n; row++)
            {
                double factor = a[row, col] / pivot;
                if (factor == 0) continue;
                for (int k = col; k < n; k++)
                {
                    a[row, k] -= factor * a[col, k];
                }
                b[row] -= factor * b[col];
            }
        }

        for (int row = n - 1; row >= 0; row--)
        {
            double sum = b[row];
            for (int k = row + 1; k < n; k++)
            {
                sum -= a[row, k] * x[k];
            }
            x[row] = sum / a[row, row];
        }
        return true;
    }
}
