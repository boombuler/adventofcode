namespace AdventOfCode._2026;

class Day01 : Solution
{
    private static long GetCommonThings(string input, Func<long, long> sort)
        => input.Lines().Select(long.Parse)
            .CountBy(n => n)
            .OrderBy(x => sort(x.Value))
            .Select(x => x.Key)
            .Take(3)
            .Aggregate((a, b) => a * b);

    protected override long? Part1()
    {
        static long Solve(string input) => GetCommonThings(input, x => -x);

        Assert(Solve(Sample()), 186276);
        return Solve(Input);
    }

    protected override long? Part2()
    {
        static long Solve(string input) => GetCommonThings(input, x => x);

        Assert(Solve(Sample()), 193050);
        return Solve(Input);
    }
}
