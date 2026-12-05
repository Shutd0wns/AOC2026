namespace Day5;

public class Solver(List<IOperation> operations, bool partTwo)
{
    public int Solve()
    {
        var solutions = new HashSet<int>();
        solutions.Add(0);
        SolveInner(0,0, solutions);
        return solutions.Sum();
    }

    private void SolveInner(int depth, int number, HashSet<int> solutions)
    {
        if (!partTwo && depth >= 3)
            return;
        foreach (var operation in operations)
        {
            var result = operation.Apply(number);
            if (partTwo && (result > 9999 || solutions.Contains(result)))
                continue;
            solutions.Add(result);
            SolveInner(depth + 1, result, solutions);
        }
    }
}