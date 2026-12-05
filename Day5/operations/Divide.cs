namespace Day5;

public class Divide(int number) : IOperation
{
    public int Apply(int num)
    {
        return num / number;
    }
}