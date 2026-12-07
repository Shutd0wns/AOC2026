namespace Day7;

using System.Numerics;

public static class IntegerGauss
{
    /// <summary>
    ///     This function was created through AI and simplified by me, because I don't have the time or motivation to implement classic GEM.
    /// </summary>
    public static bool TrySolve(
        int[,] A, int[] b,
        out int[] x)
    {
        int m = A.GetLength(0), n = A.GetLength(1);

        // Augmented matrix [A | b]
        var M = new int[m, n + 1];
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++) M[i, j] = A[i, j];
            M[i, n] = b[i];
        }

        var pivotCols = new List<int>();
        int row = 0;

        for (int col = 0; col < n && row < m; col++)
        {
            // Pick the nonzero entry with the smallest magnitude (limits coefficient growth)
            int pivot = -1;
            for (int r = row; r < m; r++)
            {
                if (M[r, col] == 0) continue;
                if (pivot < 0 || int.Abs(M[r, col]) < int.Abs(M[pivot, col]))
                    pivot = r;
            }
            if (pivot < 0) continue;   // no pivot in this column -> free variable

            if (pivot != row) SwapRows(M, pivot, row, n + 1);

            // Eliminate this column from every other row (Gauss-Jordan)
            int p = M[row, col];
            for (int r = 0; r < m; r++)
            {
                if (r == row || M[r, col] == 0) continue;

                int f = M[r, col];
                int g = Gcd(p, f);
                int a = p / g, c = f / g;   // row_r = a*row_r - c*row_pivot

                for (int j = 0; j <= n; j++)
                    M[r, j] = a * M[r, j] - c * M[row, j];
            }

            pivotCols.Add(col);
            row++;
        }

        // Rows below the rank are all-zero on the left: they must be zero on the right too
        for (int r = row; r < m; r++)
        {
            if (M[r, n] != 0)
            {
                x = Array.Empty<int>();
                return false;   // 0 = nonzero -> inconsistent
            }
        }

        // Read off the solution: free variables = 0, pivot variables = rhs / pivot
        x = new int[n];
        for (int j = 0; j < n; j++) x[j] = 0;

        for (int i = 0; i < pivotCols.Count; i++)
        {
            int col = pivotCols[i];
            int num = M[i, n] / M[i, col];
            x[col] = num;
        }

        return true;
    }

    private static void SwapRows(int[,] M, int r1, int r2, int cols)
    {
        for (int j = 0; j < cols; j++)
            (M[r1, j], M[r2, j]) = (M[r2, j], M[r1, j]);
    }

    private static int Gcd(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        if (a < b)
            (a, b) = (b, a);
        return InnerGcd(a, b);
    }
    
    private static int InnerGcd(int a, int b)
    {
        if (b == 0) return a;
        int remainder = a % b;
        return InnerGcd(b, remainder);
    }
}