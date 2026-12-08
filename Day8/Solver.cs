namespace Day8;

using System.Text;

public class Solver
{
    public static string Solve(string seed, long start, long length)
    {
        StringBuilder sb = new();
        for (int i = 0; i < length; i++)
        {
            long index = start + i;
            long n = seed.Length;

            while (index > n)
            {
                // solve index = seed.Length + (n^2 + n)/2
                long det = 1 - 8 * (n - index);
                var solution = (long)Math.Ceiling((-1 + Math.Sqrt(det)) / 2);
                index = solution + (solution * solution + solution) / 2 + n - index;
            }
            sb.Append(seed[(int)(index - 1)]);
        }
        return sb.ToString();
    }
}