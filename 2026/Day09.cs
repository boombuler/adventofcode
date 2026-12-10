namespace AdventOfCode._2026;

using Point = Point2D<int>;

class Day09 : Solution
{
    private static readonly FrozenDictionary<char, long> TraceCosts = new Dictionary<char, long>() {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13
    }.ToFrozenDictionary();

    private long GetCosts(Point p, char trace)
        => TraceCosts.TryGetValue(trace, out var tc) ? tc * (1 + p.Y-1 + ((p.X-1) * 1000)) : 0;

    private IEnumerable<char> ValidValues(StringMap<char> map, Point p)
    {
        var tc = map[p + Point.Up];
        var lc = map[p + Point.Left];
        var bc = map[p + Point.Down];
        var rc = map[p + Point.Right];

        var t = tc == '.' ? (bool?)null : tc is '|' or 'F' or '7';
        var l = lc == '.' ? (bool?)null : lc is '-' or 'F' or 'L';
        var b = bc == '.' ? (bool?)null : bc is '|' or 'L' or 'J';
        var r = rc == '.' ? (bool?)null : rc is '-' or 'J' or '7';

        if ((t, l, b, r) is (not false, not true, not false, not true))
            yield return '|';
        if ((t, l, b, r) is (not true, not false, not true, not false))
            yield return '-';
        if ((t, l, b, r) is (not true, not true, not false, not false))
            yield return 'F';
        if ((t, l, b, r) is (not true, not false, not false, not true))
            yield return '7';
        if ((t, l, b, r) is (not false, not true, not true, not false))
            yield return 'L';
        if ((t, l, b, r) is (not false, not false, not true, not true))
            yield return 'J';
    }

    private long DeductIncompleteBoard(string input)
    {
        var map = new StringMap<char>(input, c => c).Skirt('#');
        bool found = true;
        while (found)
        {
            found = false;
            foreach (var (p, c) in map)
            {
                if (c != '.')
                    continue;

                var n = ValidValues(map, p).OnlyOrDefault('.');
                if (n != c)
                {
                    map[p] = n;
                    found = true;
                }
            }
        }
        return map.Sum(x => GetCosts(x.Index, x.Value));
    }

    private int LoopLength(StringMap<char> map, Point start)
    {
        var p = start;
        int l = 1;
        var d = map[p] switch
        {
            '-' or 'F' or 'L' => Point.Right,
            '|' or '7' => Point.Down,
            _ => Point.Up
        };
        do
        {
            p = p + d;
            d = (map[p], d) switch
            {
                ('|', _) => d,
                ('-', _) => d,
                ('F', (0, -1)) => Point.Right,
                ('F', _) => Point.Down,
                ('7', (0, -1)) => Point.Left,
                ('7', _) => Point.Down,
                ('L', (0, 1)) => Point.Right,
                ('L', _) => Point.Up,
                ('J', (0, 1)) => Point.Left,
                ('J', _) => Point.Up,
                _ => Point.Origin
            };
            if (d == Point.Origin)
                return 0;
            l++;
        } while (p != start);
        return l-1;
    }

    private long DeductSingleLoopBoard(string input)
    {
        var map = new StringMap<char>(input, c => c).Skirt('#');
        int completeLoopLength = map.Count(x => x.Value != '#');

        var open = new Stack<StringMap<char>>([map]);

    dfs:  while (open.TryPop(out map))
        {
            char[] options = Array.Empty<char>();
            Point loc = Point.Origin;
            foreach (var (idx, val) in map)
            {
                if (val != '.')
                    continue;
                var candidates = ValidValues(map, idx).ToArray();
                if (candidates.Length == 0)
                    continue dfs;
                if (candidates.Length == 1)
                {
                    map[idx] = candidates[0];
                    var ll = LoopLength(map, idx);
                    if (ll == completeLoopLength)
                        return map.Sum(x => GetCosts(x.Index, x.Value));
                    if (ll != 0)
                        continue dfs;
                }
                else if (candidates.Length < options.Length || options.Length == 0)
                {
                    options = candidates;
                    loc = idx;
                }
            }

            foreach (var l in options)
            {
                var newMap = new StringMap<char>(map);
                newMap[loc] = l;

                var ll = LoopLength(newMap, loc);
                if (ll == 0)
                    open.Push(newMap);
                else if (ll == completeLoopLength)
                    return newMap.Sum(x => GetCosts(x.Index, x.Value));
            }
        }
        throw new InvalidInputException();
    }

    protected override long? Part1()
    {
        Assert(DeductIncompleteBoard(Sample("1")), 290521);
        Assert(DeductIncompleteBoard(Sample("2")), 50104);
        Assert(DeductIncompleteBoard(Sample("3")), 1853455);
        return DeductIncompleteBoard(Input);
    }

    protected override long? Part2()
    {
        Assert(DeductSingleLoopBoard(Sample("1")), 662985);
        Assert(DeductSingleLoopBoard(Sample("3")), 2663193);
        return DeductSingleLoopBoard(Input);
    }
}
