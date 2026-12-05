using Day5;

List<IOperation> operations = new List<IOperation>();

using (StreamReader file = File.OpenText("input.txt"))
{
    string line = file.ReadLine();
    var buttons = line.Split(' ');

    foreach (var button in buttons.Select(x => x[1..^1]))
    {
        switch (button[0])
        {
            case '*':
                operations.Add(new Multiply(int.Parse(button[1..])));
                break;
            case '/':
                operations.Add(new Divide(int.Parse(button[1..])));
                break;
            case 'b':
                operations.Add(new Backspace());
                break;
            case 'o':
                operations.Add(new Octal());
                break;
            default:
                switch (button.Length)
                {
                    case 1:
                        operations.Add(new Append(int.Parse(button)));
                        break;
                    default:
                        operations.Add(new Replace(int.Parse(button[..1]), int.Parse(button[^1..])));
                        break;
                }
                break;
        }
    }
}

var firstSolver = new Solver(operations, false);
var secondSolver = new Solver(operations, true);
Console.WriteLine(firstSolver.Solve());
Console.WriteLine(secondSolver.Solve());


