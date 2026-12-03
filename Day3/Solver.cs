namespace Day3;

public static class Solver
{
    private static int Solve(List<List<char>> map, bool rotate = false)
    {
        int counter = 0;
        for (int i = 0; i < map.Count; i++)
        {
            for (int j = 0; j < map[i].Count; j++)
            {
                if (map[i][j] != '#')
                    continue;

                for (int k = 1; k < map[i].Count - j; k++)
                {
                    for (int l = 0; l <= (rotate ? map.Count - k : 0); l++)
                    {
                        if (CheckSquare(j, i, k, map, l))
                            counter++;
                    }
                }
            }
        }
        return counter;
    }

    public static int SolveFirst(List<List<char>> map)
    {
        return Solve(map);
    }
    
    public static int SolveSecond(List<List<char>> map)
    {
        return Solve(map, true);
    }

    private static bool CheckSquare(int x, int y, int size, List<List<char>> map, int offset = 0)
    {
        if (y + size >= map.Count || x - offset < 0 || y + size + offset >= map.Count || x + size - offset < 0)
            return false;
        return map[y + offset][x + size] == '#' && map[y + size + offset][x + size - offset] == '#' && map[y + size][x - offset] == '#';
    }
}