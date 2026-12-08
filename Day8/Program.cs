using Day8;

string seed;
int start, length;
const long galacticNumber = 100000000000000;
using (var file = File.OpenText("input.txt"))
{
    seed = file.ReadLine().Split(": ")[1];
    start = int.Parse(file.ReadLine().Split(": ")[1]);
    length = int.Parse(file.ReadLine().Split(": ")[1]);
}

Console.WriteLine($"Solution to part one: {Solver.Solve(seed, start, length)}");
Console.WriteLine($"Solution to part one: {Solver.Solve(seed, start + galacticNumber, length)}");
