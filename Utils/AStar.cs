namespace AdventOfCode.Utils;

public abstract class AStar<T>(T src) where T : notnull
{
    protected abstract long Distance(T from, T to);
    protected virtual long GuessDistance(T from, T to)
        => Distance(from, to);

    protected abstract IEnumerable<T> NeighboursOf(T node);

    protected virtual bool AreEqual(T one, T another)
        => EqualityComparer<T>.Default.Equals(one, another);

    public (long Cost, Lazy<IEnumerable<T>> Path) ShortestPath(T dest)
    {
        // Priority: (F, H) – on equal F prefer smaller H, i.e. the node that got further already.
        var open = new PriorityQueue<T, (long F, long H)>();
        open.Enqueue(src, (0, 0));
        var costs = new Dictionary<T, long>() { [src] = 0 };
        var paths = new Dictionary<T, T> { [src] = src };

        while (open.TryDequeue(out var current, out var prio))
        {
            var curCost = costs[current];
            if (prio.F - prio.H > curCost)
                continue; // stale entry, node was found cheaper in the meantime
            if (AreEqual(current, dest))
                return (curCost, new Lazy<IEnumerable<T>>(() => BuildPath(dest, paths)));

            foreach (var next in NeighboursOf(current))
            {
                var newCost = curCost + Distance(current, next);
                if (!costs.TryGetValue(next, out var oldCost) || newCost < oldCost)
                {
                    costs[next] = newCost;
                    var guess = GuessDistance(next, dest);
                    open.Enqueue(next, (newCost + guess, guess));
                    paths[next] = current;
                }
            }
        }
        return (-1, new Lazy<IEnumerable<T>>(Enumerable.Empty<T>));
    }

    private IEnumerable<T> BuildPath(T dest, Dictionary<T, T> shortestPath)
    {
        dest = shortestPath.Keys.First(k => AreEqual(k, dest));
        var s = new Stack<T>();
        do
        {
            s.Push(dest);
            dest = shortestPath[dest];
        } while (!AreEqual(dest, src));
        return s;
    }
}
