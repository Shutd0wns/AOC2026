namespace Day5;

public class Append(int number) : IOperation
{
    public int Apply(int num)
    {
        return num * 10 + number;
    }
}