namespace AdventOfCode._2025;

using static Parser;

class Day10 : Solution
{
    record Machine(int[] Lights, int[][] Buttons, int[] Joltages);

    private static readonly Parser<Machine[]> InputParser = (
        from l in "[" + AnyChar(".#", [0, 1]).Many() + "]"
        from btn in ("(" + Int.List(',') + ")").Token().Many()
        from j in "{" + Int.List(',') + "}"
        select new Machine(l, btn, j)).List('\n');

    private long Solve(string input) => (
        from m in InputParser.MustParse(input)
        let result = m.Lights.Reverse().Aggregate(0L, (a, b) => (a << 1) + b)
        let buttons = m.Buttons.Select(btn => btn.Aggregate(0L, (a, b) => a | (1L << b))).ToList()
        select (
            from count in Enumerable.Range(1, buttons.Count - 1)
            where buttons.Combinations(count).Any(c => c.Aggregate((a, b) => a ^ b) == result)
            select count
        ).First()
    ).Sum();

    protected override long? Part1()
    {
        Assert(Solve(Sample()), 7);
        return Solve(Input);
    }

    private static int SolveMachine(Machine m)
    {
        var system = new LinearSystem<int>();
        for (int i = 0; i < m.Joltages.Length; i++)
            system.Add(m.Joltages[i], m.Buttons.Index().Where(b => b.Item.Contains(i)).Select(b => (b.Index, 1.0)));
        var solution = system.Solve();

        var freeButtons = solution.FreeVariables
            .Select(b => (Index: b, MaxClicks: m.Buttons[b].Min(j => m.Joltages[j])))
            .OrderBy(b => b.MaxClicks)
            .ToArray();
        var dependentButtons = Enumerable.Range(0, m.Buttons.Length)
            .Except(solution.FreeVariables)
            .ToArray();

        var freeValues = new Dictionary<int, double>();
        int minResult = int.MaxValue;

        void TryFreeButtons(int freeIdx, int curSum)
        {
            if (freeIdx < freeButtons.Length)
            {
                var (btn, maxClicks) = freeButtons[freeIdx];
                for (int v = 0; v <= maxClicks && curSum + v < minResult; v++)
                {
                    freeValues[btn] = v;
                    TryFreeButtons(freeIdx + 1, curSum + v);
                }
                return;
            }

            // Alle freien Buttons belegt: die übrigen ergeben sich, müssen aber ganzzahlig und ≥ 0 sein
            foreach (var btn in dependentButtons)
            {
                var clicks = solution.Evaluate(btn, freeValues);
                var rounded = Math.Round(clicks);
                if (rounded < 0 || Math.Abs(clicks - rounded) > 1e-6)
                    return;

                curSum += (int)rounded;
                if (curSum >= minResult)
                    return;
            }
            minResult = curSum;
        }

        TryFreeButtons(0, 0);
        return minResult;
    }

    protected override long? Part2()
    {
        static long Solve(string input)
            => InputParser.MustParse(input).AsParallel().Sum(SolveMachine);
        
        Assert(Solve(Sample()), 33);
        return Solve(Input);
    }
}
