namespace AdventOfCode._2026;

class Day04 : Solution
{
    private static bool IsValid(string barcode, int length)
        => barcode.Select((c, i) => (c, i)).Where(x => x.c != '?')
            .GroupBy(x => x.i % length, x => x.c)
            .All(g => !g.Distinct().Skip(1).Any());

    private static int ShortestBarcode(string barcode)
        => Enumerable.Range(1, barcode.Length).First(l => IsValid(barcode, l));

    protected override long? Part1()
    {
        long Solve(string input) => input.Lines().Sum(ShortestBarcode);

        Assert(Solve(Sample()), 16);
        return Solve(Input);
    }

    protected override long? Part2()
    {
        long Solve(string input) => ShortestBarcode(input.ReplaceLineEndings(string.Empty));

        Assert(Solve(Sample("2")), 16);
        return Solve(Input);
    }
}
