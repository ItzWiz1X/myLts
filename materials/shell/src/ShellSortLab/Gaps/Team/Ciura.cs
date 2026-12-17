namespace ShellSortLab.Gaps;

public static class Ciura
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        long[] fixedSeq = { 1, 4, 10, 23, 57, 132, 301, 701, 1750 };
        foreach (long h in fixedSeq)
        {
            if (h < n)
            {
                steps.Add(h);
            }
        }
        // Продолжаем правило h = ⌊2,25 · h⌋ = h * 9 / 4, пока шаг меньше n.
        long next = 1750;
        while (true)
        {
            next = next * 9 / 4;
            if (next >= n)
            {
                break;
            }
            steps.Add(next);
        }
        return steps;
    }
}
