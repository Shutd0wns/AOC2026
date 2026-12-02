using Day2;
string program;

using (StreamReader file = File.OpenText("input.txt"))
{
    program = file.ReadLine();
}

Console.WriteLine($"Solution for part one: {Solver.Solve(program)}");

Console.WriteLine($"Solution for part two: {Solver.SolveRearranged(program)}");