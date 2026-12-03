
using Day3;
List<List<char>> map = new List<List<char>>();

using (StreamReader file = File.OpenText("input.txt"))
{
    while (!file.EndOfStream)
    {
        string line = file.ReadLine();
        map.Add(line.ToList());
    }
}

Console.WriteLine($"Solution to part one: {Solver.SolveFirst(map)}");
Console.WriteLine($"Solution to part two: {Solver.SolveSecond(map)}");
