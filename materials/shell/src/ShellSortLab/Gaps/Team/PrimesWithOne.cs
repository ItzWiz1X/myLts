namespace ShellSortLab.Gaps;

public static class PrimesWithOne
{
    public static List<long> Generate(int n)
    {
        List<long> steps = new List<long>();
        if (n > 1)
        {
            steps.Add(1);
        }
        for (int p = 2; p < n; p++)
        {
            if (IsPrime(p))
            {
                steps.Add(p);
            }
        }
        return steps;
    }

    private static bool IsPrime(int x)
    {
        if (x < 2) return false;
        if (x == 2) return true;
        if (x % 2 == 0) return false;
        for (int d = 3; d * d <= x; d += 2)
        {
            if (x % d == 0) return false;
        }
        return true;
    }
}
