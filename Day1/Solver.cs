namespace AOC2026;

public class Solver
{
    public static int SolveFirst(int[] occurrences)
    {
        return Solve(occurrences, Comparer<int>.Create((a, b) => a.CompareTo(b)), 0);
    }
    
    public static int SolveSecond(int[] occurrences)
    {
        return Solve(occurrences, Comparer<int>.Create((a, b) => b.CompareTo(a)), int.MaxValue);
    }

    private static int Solve(int[] occurrences, Comparer<int> comparer, int boundary)
    {
        HashSet<int> found = new HashSet<int>();
        int acc = 1;
        for (int i = 0; i < 3; i++)
        {
            int innerBound = boundary;
            int candidate = 0;
            for (int j = 0; j < occurrences.Length; j++)
            {
                if (found.Contains(j) || occurrences[j] == 0)
                    continue;
                if (comparer.Compare(occurrences[j], innerBound) > 0)
                {
                    innerBound = occurrences[j];
                    candidate = j;
                }
            }
            found.Add(candidate);
            acc *= candidate;
        }
        return acc;
    }
}