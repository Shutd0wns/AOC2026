using AOC2026;
var occurrences = new int[1000];

using (StreamReader file = File.OpenText("input.txt"))
{
    while (!file.EndOfStream)
    {
        string line = file.ReadLine();
        int number = int.Parse(line);
        occurrences[number]++;
    }
}

Console.WriteLine($"Solution for first part: {Solver.SolveFirst(occurrences)}");
Console.WriteLine($"Solution for second part: {Solver.SolveSecond(occurrences)}");
