namespace Day4;

public class Solver
{
    public static int SolveFirst(List<string> barcodes)
    {
        int sum = 0;
        var valid = false;
        foreach (var code in barcodes)
        {
            for (int i = 1; i < code.Length; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    var cur = code[j];
                    valid = true;
                    for (int k = j + i; k < code.Length; k+=i)
                    {
                        if (code[k] == '?')
                            continue;

                        if (cur == '?')
                            cur = code[k];
                
                        if (code[k] != cur)
                        {
                            valid = false;
                            break;
                        }
                    }
                    if  (!valid)
                        break;
                }
                if (!valid)
                    continue;
                sum += i;
                break;
            }
            if (!valid)
                sum += code.Length;
        }
        return sum;
    }

    public static int SolveSecond(List<string> barcodes)
    {
        var newBar = barcodes.Aggregate((a, b) => a + b);
        var newList = new List<string>() {newBar};
        return SolveFirst(newList);
    }
}