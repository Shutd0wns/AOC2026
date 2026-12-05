namespace Day5;

public class Replace(int find, int substitute) : IOperation
{
    public int Apply(int num)
    {
        string numStr = num.ToString();
        numStr = numStr.Replace((char)('0' + find), (char)('0' + substitute));
        return int.Parse(numStr);
    }
}