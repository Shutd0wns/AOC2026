using System.Text;

namespace Day5;

public class Octal : IOperation
{
    public int Apply(int num)
    {
        var sb = new StringBuilder();
        var r = 0;
        while (num != 0)
        {
            r = num % 8;
            num /= 8;
            sb.Append(r);
        }

        if (sb.Length == 0)
            return 0;
        
        var s = new string(sb.ToString().Reverse().ToArray());
        return int.Parse(s);
    }
}