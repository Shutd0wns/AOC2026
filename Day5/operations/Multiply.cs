namespace Day5;

public class Multiply(int number) : IOperation
{
    public int Apply(int num)
    {
        return num * number;
    }
}