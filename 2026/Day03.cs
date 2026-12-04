namespace AdventOfCode._2026;

class Day03 : Solution
{
    private static IEnumerable<(Point2D<int> A, Point2D<int> B)> GetSquares(string input)
        => GetSquares(input.AsMap(c => c == '#'));

    private static IEnumerable<(Point2D<int> A, Point2D<int> B)> GetSquares(StringMap<bool> treeMap) 
        => from pair in treeMap.Where(x => x.Value).Select(p => p.Index).CombinationPairs()
           let edge = pair.B - pair.A
           where edge.X > 0 && edge.Y >= 0 // Prevent Counting the same square twice
           let offset = edge.RotateCW()
           where treeMap.TryGetValue(pair.A + offset, out var c) && c
           where treeMap.TryGetValue(pair.B + offset, out var d) && d
           select pair;
    
    protected override long? Part1()
    {
        static int CountSquares(string input)
            => GetSquares(input).Count(p => p.A.X == p.B.X || p.A.Y == p.B.Y);

        Assert(CountSquares(Sample("1")), 2);
        return CountSquares(Input);
    }

    protected override long? Part2()
    {
        static int CountSquares(string input)
            => GetSquares(input).Count();

        Assert(CountSquares(Sample("2")), 5);
        return CountSquares(Input);
    }
}
