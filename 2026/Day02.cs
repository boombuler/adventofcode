namespace AdventOfCode._2026;

class Day02 : Solution
{
    private const string Alphabet = "roygbv";

    private int WrapMod(int x) => MathExt.Mod(x - 1, Alphabet.Length) + 1;

    private int MoveToColor(int pos, char color)
        => pos + WrapMod((Alphabet.IndexOf(color) - MathExt.Mod(pos, Alphabet.Length)));

    private long MoveByPattern(string input)
        => input.Aggregate(0, (pos, c) => MoveToColor(pos, c));

    private long MoveLongestDistance(string input)
        => input.CountBy(c => c)
            .OrderByDescending(c => WrapMod(Alphabet.IndexOf(c.Key)))
            .Aggregate(0, (pos, c) => MoveToColor(pos, c.Key) + (c.Value - 1) * Alphabet.Length);

    protected override long? Part1()
    {
        Assert(MoveByPattern("obbvb"), 16);
        Assert(MoveByPattern("roygbv"), 11);
        Assert(MoveByPattern("vbgyor"), 30);
        Assert(MoveByPattern("vvvvvv"), 35);

        return MoveByPattern(Input);
    }

    protected override long? Part2()
    {
        Assert(MoveLongestDistance("rybryb"), 32);
        Assert(MoveLongestDistance("vrvbvg"), 33);
        Assert(MoveLongestDistance("groovyyoyo"), 55);
        Assert(MoveLongestDistance("roygbvroygbvroygbv"), 103);

        return MoveLongestDistance(Input);
    }
}
