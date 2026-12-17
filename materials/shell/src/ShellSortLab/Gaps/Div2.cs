namespace ShellSortLab.Gaps;

public static class Div2
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        long h = n / 2;
        while (h >= 1)
        {
            steps.Add(h);
            h = h / 2;
        }
        return steps;
    }
}
