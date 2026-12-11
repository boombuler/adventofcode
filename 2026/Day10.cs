namespace AdventOfCode._2026;

using System.Runtime.InteropServices;

class Day10 : Solution
{
    private readonly struct Location(Point2D<int>[] items)
    {
        public readonly Point2D<int>[] Items = items;

        public override bool Equals(object? obj)
        {
            if (obj is Location l)
                return l.Items.SequenceEqual(Items);
            return false;
        }
        public override int GetHashCode() => Items.GetCollectionHashCode();
    }

    private class PathFinder : AStar<Location>
    {
        private readonly Dictionary<Point2D<int>, long>[] fDistances;
        private readonly StringMap<int> fPaths; 

        public PathFinder(StringMap<char> map, Dictionary<Point2D<int>, long>[] distances, Location src) 
            : base(src)
        {
            fDistances = distances;
            fPaths = MarkPaths(map);
        }

        private static StringMap<int> MarkPaths(StringMap<char> map)
        {
            bool IsFree(Point2D<int> p) => map.GetValueOrDefault(p, '#') != '#';

            return map.Map((_, i) => (IsFree(i + Point2D<int>.Up) ? 1 : 0)
                                | (IsFree(i + Point2D<int>.Left) ? 2 : 0)
                                | (IsFree(i + Point2D<int>.Down) ? 4 : 0)
                                | (IsFree(i + Point2D<int>.Right) ? 8 : 0));
        }

        protected override long GuessDistance(Location from, Location to)
            => from.Items.Select((p, i) => fDistances[i][p]).Max();

        protected override long Distance(Location from, Location to) => 1;

        protected override IEnumerable<Location> NeighboursOf(Location node)
        {
            var valid = node.Items.Select((p, i) => fPaths[p]).Aggregate((a, b) => (byte)(a | b));
            return Enumerable.Range(0, 4).Select(n => (1 << n)).Where(n => (valid & n) == n).Select(b =>
            {
                return new Location([.. node.Items.Select(p => p + (b & fPaths[p]) switch
                {
                    1 => Point2D<int>.Up,
                    2 => Point2D<int>.Left,
                    4 => Point2D<int>.Down,
                    8 => Point2D<int>.Right,
                    _ => Point2D<int>.Origin,
                })]);
            });
        }
    }

    private static IEnumerable<KeyValuePair<Point2D<int>, long>> Distances(StringMap<char> map, Point2D<int> start)
    {
        var open = new Queue<(Point2D<int> Location, long Distance)>();
        var seen = new HashSet<Point2D<int>>([start]);
        yield return new KeyValuePair<Point2D<int>, long>(start, 0);
        open.Enqueue((start, 1));
        while (open.Count > 0)
        {
            var (l, dist) = open.Dequeue();
            foreach (var d in l.Neighbours())
            {
                if (!(map[d] is '@' or 'S' or '.'))
                    continue;
                if (seen.Add(d))
                {
                    yield return new KeyValuePair<Point2D<int>, long>(d, dist);
                    open.Enqueue((d, dist + 1));
                }
            }
        }
    }

    private static long Singlecast(string input)
    {
        var map = input.AsMap();
        long NearestShelter(Point2D<int> pos)
            => Distances(map, pos).First(d => map[d.Key] == 'S').Value;

        return map.Where(p => p.Value == '@').Sum(r => NearestShelter(r.Index));
    }

    private static long Broadcast(string input)
    {
        var map = input.AsMap();
        var tasks = (
            from rob in map.Where(x => x.Value == '@').Select(x => x.Index)
            let shelter = Distances(map, rob).First(d => map[d.Key] == 'S').Key
            select new
            {
                Robot = rob,
                Shelter = shelter,
                Distances = Distances(map, shelter).ToDictionary()
            }).ToList();
        var start = new Location(tasks.Select(t => t.Robot).ToArray());
        var dest = new Location(tasks.Select(t => t.Shelter).ToArray());

        return new PathFinder(map, tasks.Select(t => t.Distances).ToArray(), start)
            .ShortestPath(dest).Cost;
    }

    private static long HandleRegions(string input, Func<string, long> regionHandler) 
        => input.Split("\n\n").Aggregate(1L, (res, reg) => regionHandler(reg) * res);

    protected override long? Part1()
    {
        long Solve(string input) => HandleRegions(input, Singlecast);

        Assert(Solve(Sample()), 48384);
        return Solve(Input);
    }

    protected override long? Part2()
    {
        long Solve(string input) => HandleRegions(input, Broadcast);

        Assert(Solve(Sample()), 21*16*34);
        return Solve(Input);
    }
}
