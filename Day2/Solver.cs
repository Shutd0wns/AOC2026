namespace Day2;

public class Solver
{
    public const string waypoints = "roygbv";
    public const int length = 6;
    
    public static int Solve(IEnumerable<char> input)
    {
        int cur = 0;
        int sum = 0;

        foreach (var dest in input)
        {
            int dist = 1;
            cur = (cur + 1) % length;
            while (dest != waypoints[cur])
            {
                dist++;
                cur = (cur + 1) % length;
            }
            sum += dist;
        }
        
        return sum;
    }

    public static int SolveRearranged(IEnumerable<char> input)
    {
        var cnt = new int[6];
        foreach (var instruction in input)
        {
            cnt[waypoints.IndexOf(instruction)]++;
        }

        var rearranged = Enumerable.Repeat('r', cnt[0]);
        for (int i = 1; i < 6; i++)
        {
            rearranged = rearranged.Concat(Enumerable.Repeat(waypoints[length - i], cnt[i]));
        }
        
        return Solve(rearranged);
    }
}