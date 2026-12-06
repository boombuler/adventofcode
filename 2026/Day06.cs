namespace AdventOfCode._2026;

class Day06 : Solution<long, Point2D<int>>
{
    private static readonly Parser<KeyValuePair<int, HashSet<int>>> LightParser =
        from id in Parser.Int + "-"
        from conn in Parser.Int.List(',')
        select new KeyValuePair<int, HashSet<int>>(id, conn.ToHashSet());

    private static (Dictionary<int, Point2D<int>> Positions, int Edge) MapLightsToGrid(string input)
    {
        var graph = input.Lines().Select(LightParser.MustParse).ToDictionary();
        foreach (var (id, connections) in graph.ToList())
        {
            foreach (var c in connections)
                graph.GetOrAdd(c, () => []).Add(id);
        }

        var edge = (int)Math.Sqrt(graph.Count) - 1;
        var corners = graph.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();
        var distA = DistancesToPt(graph, corners[0]);
        var distB = DistancesToPt(graph, corners.First(c => distA[c] == edge));

        var positions = distA.Keys.ToDictionary(id => id, 
            id => new Point2D<int>((distA[id] - distB[id] + edge) / 2, (distA[id] + distB[id] - edge) / 2));
        return (positions, edge);
    }

    private static Dictionary<int, int> DistancesToPt(Dictionary<int, HashSet<int>> graph, int start)
    {
        var result = new Dictionary<int, int> { [start] = 0 };
        var open = new Queue<(int id, int dist)>();
        open.Enqueue((start, 1));
        while (open.Count > 0)
        {
            var (id, dist) = open.Dequeue();
            foreach (var c in graph[id])
            {
                if (result.TryAdd(c, dist))
                    open.Enqueue((c, dist + 1));
            }
        }
        return result;
    }

    private static long FindCenterId(string input)
    {
        var (positions, edgeLength) = MapLightsToGrid(input);
        return positions.Single(p => p.Value == (edgeLength / 2, edgeLength / 2)).Key;
    }

    private static Point2D<int> LocateInGrid(string input, int search, Point2D<int> p1, Point2D<int> p2, Point2D<int> p3)
    {
        var (positions, edgeLength)= MapLightsToGrid(input);
        
        Func<Point2D<int>, Point2D<int>>[] symmetries = [
            p => new(p.X, p.Y),  p => new(-p.Y, p.X), p => new(-p.X, -p.Y), p => new(p.Y, -p.X),
            p => new(p.Y, p.X),  p => new(-p.X, p.Y), p => new(-p.Y, -p.X), p => new(p.X, -p.Y)
        ];

        return (
            from s in symmetries
            let offset = p1 - s(positions[1])
            where s(positions[2]) + offset == p2
            where s(positions[3]) + offset == p3
            select s(positions[search]) + offset
        ).First();
    }

    protected override long Part1()
    {
        Assert(FindCenterId(Sample()), 6);
        return FindCenterId(Input);
    }

    protected override Point2D<int>? Part2()
    {
        Assert<Point2D<int>>(LocateInGrid(Sample(), 7, (11, 20), (10, 22), (12, 20)), (12, 22));
        return LocateInGrid(Input, 2026, (47, 30), (29, 59), (56, 35));
    }
}
