namespace ShellSortLab.Gaps;

public static class Custom
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        // Собственная последовательность команды H: geometric-подобная, делим на 2 и добавляем 1.
        long h = n / 2;
        while (h >= 1)
        {
            steps.Add(h);
            h = h / 2;
        }
        if (steps.Count == 0 || steps[^1] != 1)
        {
            steps.Add(1);
        }
        return steps;
    }
}
