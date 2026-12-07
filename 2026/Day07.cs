namespace AdventOfCode._2026;

using Point = Point2D<int>;

class Day07 : Solution<Point>
{
    record Equation(Point Const, params (string Variable, double Coeff)[] Terms);

    private Parser<string> Name => Parser.Letter.Many().Token().Text();

    private Parser<Equation> Exact => // A is at 10606,13707
        from name in Name
        from isAt in Parser.Str("is at ")
        from pt in Parser.IntPoint2D
        select new Equation(pt, (name, 1));

    private Parser<Equation> Relative => // A is +17,-161 from B
        from name in Name
        from isTx in Parser.Str("is ")
        from offset in Parser.IntPoint2D.Token() + "from"
        from target in Name
        select new Equation(offset, (name, 1), (target, -1));

    private Parser<Equation> HalfWay => // E is between F and C
        from name in Name
        from isBt in Parser.Str("is between ")
        from a in Name + "and"
        from b in Name
        select new Equation((0, 0), (name, 2), (a, -1), (b, -1));

    private Parser<Equation> LocationParser => Exact | Relative | HalfWay;
    
    private Point Solve(string input, string search ="SHOVEL")
    {
        var equations = input.Lines().Select(LocationParser.MustParse).ToList();
        var system = new LinearSystem<string>(2);
        foreach(var e in equations)
            system.Add([e.Const.X, e.Const.Y], e.Terms);
        var result = system.Solve();
        return ((int)Math.Round(result[search, 0]), (int)Math.Round(result[search, 1]));
    }

    protected override Point Part1()
    {
        Assert(Solve(Sample()), new Point(10185, 13797));
        return Solve(Input);
    }

    protected override Point Part2()
        => Solve(Input, "X");
}
