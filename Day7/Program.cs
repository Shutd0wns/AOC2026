using System.Numerics;
using System.Text.RegularExpressions;
using Day7;

var reg = new Regex("[A-Z]+");

var uniqueIds = reg.Matches(File.ReadAllText("input.txt")).Select(x => x.Value).ToHashSet();
var lookup = new Dictionary<string, int>();
int cnt = 0;
foreach (var id in uniqueIds)
{
    lookup.Add(id, cnt);
    cnt++;
}

var matrixX = new int[cnt,cnt];
var rightX = new int[cnt];
var matrixY = new int[cnt,cnt];
var rightY = new int[cnt];

int row = 0;
using (StreamReader file = File.OpenText("input.txt"))
{
    while (!file.EndOfStream)
    {
        var line = file.ReadLine();
        var split = line.Split(" is ");
        var secondSplit = split[1].Split(" from ");
        if (secondSplit.Length == 1)
        {
            var thirdSplit = secondSplit[0].Split(",");
            if (thirdSplit.Length == 2)
            {
                matrixX[row, lookup[split[0]]] = 1;
                matrixY[row, lookup[split[0]]] = 1;
                rightX[row] = int.Parse(thirdSplit[0].Skip(3).ToArray());
                rightY[row] = int.Parse(thirdSplit[1]);
            }
            else
            {
                var fourthSplit = thirdSplit[0].Substring(8).Split(" and ");
                matrixX[row, lookup[split[0]]] = 2;
                matrixY[row, lookup[split[0]]] = 2;
                matrixX[row, lookup[fourthSplit[0]]] = -1;
                matrixY[row, lookup[fourthSplit[0]]] = -1;
                matrixX[row, lookup[fourthSplit[1]]] = -1;
                matrixY[row, lookup[fourthSplit[1]]] = -1;
            }
        }
        else
        {
            var offset = secondSplit[0].Split(",").ToList();
            matrixX[row, lookup[split[0]]] = 1;
            matrixY[row, lookup[split[0]]] = 1;
            matrixX[row, lookup[secondSplit[1]]] = -1;
            matrixY[row, lookup[secondSplit[1]]] = -1;
            rightX[row] = int.Parse(offset[0]);
            rightY[row] = int.Parse(offset[1]);
        }
        row++;
    }
}

if (IntegerGauss.TrySolve(matrixX, rightX, out var x) && IntegerGauss.TrySolve(matrixY, rightY, out var y))
{
    Console.WriteLine($"Solution to part one: {x[lookup["SHOVEL"]]},{y[lookup["SHOVEL"]]}");
    Console.WriteLine($"Solution to part two: {x[lookup["X"]]},{y[lookup["X"]]}");
}
else
{
    Console.WriteLine("No solution found. THIS SHOULD NOT HAPPEN!");
}