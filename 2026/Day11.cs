namespace AdventOfCode._2026;

class Day11 : Solution
{
    record Range(long? Min, long? Max, long Count)
    {
        public bool Contains(long num)
            => !((Min is long min && min > num) || (Max is long max && max < num));
    }

    enum OpType { Add, Subtract };
    record Op(OpType Type, long Value)
    {
        public long Apply(long acc) => (Type == OpType.Add) ? (acc + Value) : (Value - acc);
    }

    enum ConditionType { GreaterThen, LessThen };
    record Condition(ConditionType Type, long Value)
    {
        public bool Matches(long acc)
            => Type == ConditionType.GreaterThen ? (acc > Value) : (acc < Value);
    }

    record Statement(Op Operation, Condition? Condition)
    {
        public long Apply(long acc)
            => (Condition?.Matches(acc) ?? true) ? Operation.Apply(acc) : acc;
    }

    private Parser<Op> SubParser => ("acc = " + Parser.Long + " - acc")
        .Select(n => new Op(OpType.Subtract, n));
    private Parser<Op> AddParser => ("acc = acc + " + Parser.Long)
        .Select(n => new Op(OpType.Add, n));
    private Parser<Condition?> GtParser => (" if acc > " + Parser.Long)
        .Select<Condition?>(n => new Condition(ConditionType.GreaterThen, n));
    private Parser<Condition?> LtParser => (" if acc < " + Parser.Long)
        .Select<Condition?>(n => new Condition(ConditionType.LessThen, n));
    private Parser<Statement> StatementParser =>
        from op in (SubParser | AddParser)
        from cond in (GtParser | LtParser).Opt(null)
        select new Statement(op, cond);

    private long GetLocationIdCount(string input)
    {
        IEnumerable<Range> ranges = new List<Range>([new (null, null, 1)]);
        
        Range Apply(Range r, Op op)
        {
            if (op.Type == OpType.Subtract)
                return new(op.Value - r.Max, op.Value - r.Min, r.Count);
            return new(r.Min + op.Value, r.Max + op.Value, r.Count);
        }

        foreach(var s in input.Lines().Select(StatementParser.MustParse))
        {
            if (s.Condition is { } cond)
            {
                var affected = cond.Type == ConditionType.LessThen ?
                    new Func<Range, bool>(n => (n.Max ?? cond.Value + 1) < cond.Value) :
                    new Func<Range, bool>(n => (n.Min ?? cond.Value) > cond.Value);

                var cutAt = cond.Type == ConditionType.LessThen ? cond.Value - 1 : cond.Value;

                ranges = ranges.SelectMany(r => r.Contains(cutAt) switch
                    {
                        true when r.Max != cutAt => [new(r.Min, cutAt, r.Count), new(cutAt + 1, r.Max, r.Count)],
                        true => [new(r.Min, cutAt, r.Count)],
                        _ => new Range[] { r }
                    })
                    .Select(r => affected(r) ? Apply(r, s.Operation) : r)
                    .SelectMany<Range, (long? at, long d)>(r => new (long?, long)[] { (r.Min, +r.Count), (r.Max + 1, -r.Count) })
                    .GroupBy(e => e.at ?? (e.d > 0 ? long.MinValue : long.MaxValue))
                    .OrderBy(e => e.Key).Select(e => new { e.First().at, d = e.Sum(ee => ee.d) })
                    .Scan((at: (long?)null, d: 0L), (prev, ev) => (ev.at, ev.d + prev.d))
                    .Skip(1).Pairwise((a, b) => new Range(a.at, b.at - 1, a.d));
            }
            else
                ranges = ranges.Select(r => Apply(r, s.Operation));
        }

        return ranges.First(r => r.Contains(2026)).Count;
    }

    protected override long? Part1()
    {
        long Solve(string input)
            => input.Lines().Select(StatementParser.MustParse).Aggregate(2026L, (acc, s) => s.Apply(acc));
        Assert(Solve(Sample()), 3545);
        return Solve(Input);
    }

    protected override long? Part2()
    {
        Assert(GetLocationIdCount(Sample()), 40);
        return GetLocationIdCount(Input);
    }
}
