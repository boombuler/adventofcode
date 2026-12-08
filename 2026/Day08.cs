namespace AdventOfCode._2026;

class Day08 : Solution<string>
{
    private static string Solve(string input, long offset = 0)
    {
        var (seed, (startStr, (lenStr, _))) = input.Lines().Select(l => l.Split(':')[1].Trim());

        var start = int.Parse(startStr);
        var len = int.Parse(lenStr);
        
        long SourceIndex(long index)
        {
            var i = index - seed.Length;
            var k = (long)Math.Ceiling((-1 + Math.Sqrt(1 + 8 * i)) / 2);
            var o = i - ((k - 1) * k / 2);
            return k + k - o;
        }

        char CharAt(long index)
        {
            while (index > seed.Length)
                index = SourceIndex(index);
            return seed[(int)index-1];
        }

        return new string([.. Enumerable.Range(0, len).Select(i => CharAt(i + start + offset))]);
    }

    protected override string Part1()
    {
        Assert(Solve(Sample()), "dceacbed");
        return Solve(Input);
    }
        
    protected override string Part2()
    {
        const long Offset = 100000000000000;
        Assert(Solve(Sample(), Offset), "edebcaac");
        return Solve(Input, Offset);
    }

}
