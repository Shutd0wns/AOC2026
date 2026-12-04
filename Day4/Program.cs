using System.Diagnostics;
using Day4;
List<string> barcodes = new List<string>();

using (StreamReader file = File.OpenText("input.txt"))
{
    while (!file.EndOfStream)
    {
        string line = file.ReadLine();
        barcodes.Add(line);
    }
}

Console.WriteLine($"Solution to part one: {Solver.SolveFirst(barcodes)}");
Console.WriteLine($"Solution to part two: {Solver.SolveSecond(barcodes)}");
