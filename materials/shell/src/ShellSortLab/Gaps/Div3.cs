namespace ShellSortLab.Gaps;

public static class Div3
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        long h = n / 3;
        while (h >= 1)
        {
            steps.Add(h);
            h = h / 3;
        }
        // Явно добавляем завершающий шаг 1, иначе массив не отсортируется.
        if (steps.Count == 0 || steps[^1] != 1)
        {
            steps.Add(1);
        }
        return steps;
    }
}
