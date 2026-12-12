namespace AdventOfCode._2026;

class Day12 : Solution
{
    private readonly Parser<char> RoomNameParser = "Room \"" + Parser.Any + "\":";
    record Way(Point2D<long> Start, Point2D<long> End, long Lenght);

    private IEnumerable<Way> GetWaysFromMundaneMap(StringMap<char> map)
    {
        IEnumerable<Way> GetWaysFromStartPt(Point2D<int> start)
        {
            var seen = new HashSet<Point2D<int>>([start]);
            var open = new Queue<(Point2D<int> Pt, long Len)>([(start, 1)]);
            
            while (open.Count > 0)
            {
                var (pt, len) = open.Dequeue();
                len++;

                foreach(var n in pt.Neighbours())
                {
                    if (!seen.Add(n))
                        continue;
                    if (map.GetValueOrDefault(n) != '.')
                        continue;

                    if (n.X == 0 || n.Y == 0 || n.X == map.Width - 1 || n.Y == map.Height - 1)
                    {
                        var end = n + (n - pt);
                        yield return new Way((start.X, start.Y), (end.X, end.Y), len);
                    }
                    open.Enqueue((n, len));
                }
            }
        }

        var midPt = map.Width / 2;
        return new Point2D<int>[]
        {
            (midPt, 0), (midPt, map.Width-1),
            (0, midPt), (map.Width-1, midPt),
        }.SelectMany(GetWaysFromStartPt).ToList();
    }

    private IEnumerable<Way> GetWaysFromRecursiveMap(long mapSize, IEnumerable<Point2D<long>> starts, ILookup<Point2D<long>, Way> edges)
    { 
        IEnumerable<Way> FromStart(Point2D<long> start)
        {
            var seen = new HashSet<Point2D<long>>();
            var open = new PriorityQueue<(Point2D<long> Pt, long len), long>(edges.Count);
            open.Enqueue((start, 0), 0);

            while (open.Count > 0)
            {
                var (p, l) = open.Dequeue();

                if (!seen.Add(p))
                    continue;

                if (p.X < 0 || p.Y < 0 || p.X == mapSize || p.Y == mapSize)
                {
                    yield return new Way(start, p, l);
                    continue;
                }

                foreach (var edge in edges[p])
                {
                    var len = l + edge.Lenght;
                    open.Enqueue((edge.End, len), len);
                }
            }
        }

        return starts.SelectMany(FromStart);
    }

    private Way[] BuildLayer(int i, StringMap<char> map, Dictionary<char, Way[]> layer)
    {
        long factor = Enumerable.Range(0, i).Aggregate((long)map.Width, (wx, _) => wx * map.Width);
        var edges = new List<Way>();
        foreach(var (idx, c) in map)
        {
            var idxOff = new Point2D<long>(idx.X, idx.Y) * factor;
            edges.AddRange(layer[c].Select(w => new Way(
                w.Start + idxOff,
                w.End + idxOff,
                w.Lenght
            )));
        }
        var edgeLookup = edges.ToLookup(e => e.Start);
        var mapSize = (factor * map.Width)-1;
        var startingPoints = edgeLookup.Where(e =>
            e.Key.X == 0 || e.Key.Y == 0 || e.Key.X == mapSize || e.Key.Y == mapSize
        ).Select(e => e.Key).ToList();

        return GetWaysFromRecursiveMap((factor * map.Width), startingPoints, edgeLookup).ToArray();
    }

    private long Solve(string input, int levels = 8)
    {
        var rooms = input.Split("\n\n\n").Select(r =>
        {
            var (nameStr, (rStr, (mStr, _))) = r.Split("\n\n");
            return new { 
                Name = RoomNameParser.MustParse(nameStr), 
                Recursive = rStr.AsMap(), 
                Mundane = GetWaysFromMundaneMap(mStr.AsMap()).ToArray() 
            };
        }).ToList();
        var ways = rooms.ToDictionary(r => r.Name, r => r.Mundane);
        var maps = rooms.ToDictionary(r => r.Name, r => r.Recursive);

        for (int lvl = 0; lvl <= levels; lvl++)
            ways = ways.ToDictionary(kvp => kvp.Key, kvp => BuildLayer(lvl, maps[kvp.Key], ways));

        return ways['T'].Where(w => w.Start.X == 0).Single().Lenght - 1;
    }

    protected override long? Part1()
    {
        Assert(Solve(Sample(), 0), 40);
        Assert(Solve(Sample()), 19472200);
        return Solve(Input);
    }
}
