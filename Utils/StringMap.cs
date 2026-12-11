namespace AdventOfCode.Utils;

using System.Collections;

class StringMap<T> : IEnumerable<(Point2D<int> Index, T Value)>
{
    private readonly T[,] fValues;

    public int Width { get; }
    public int Height { get; }
    public Point2D<int> Size => (Width, Height);

    public T this[Point2D<int> idx]
    {
        get => fValues[idx.X, idx.Y];
        set => fValues[idx.X, idx.Y] = value;
    }

    public bool Contains(Point2D<int> idx)
        => idx.X >= 0 && idx.Y >= 0 && idx.X < Width && idx.Y < Height;

    public StringMap(string input, Func<char, T> selector)
    {
        var lines = input.Lines().ToArray();
        int lineLen = lines[0].Length;
        fValues = new T[lineLen, lines.Length];
        for (int y = 0; y < lines.Length; y++)
        {
            var line = lines[y];
            for (int x = 0; x < lineLen; x++)
                fValues[x, y] = selector(line[x]);
        }
        Height = fValues.GetLength(1);
        Width = fValues.GetLength(0);
    }

    public StringMap(StringMap<T> baseMap)
        : this((T[,])baseMap.fValues.Clone(), baseMap.Height, baseMap.Width)
    {   
    }

    private StringMap(T[,] values, int height, int width)
    {
        fValues = values;
        Height = height;
        Width = width;
    }

    public StringMap<T> Skirt(T value)
    {
        T[,] values = new T[Width + 2, Height + 2];
        for (int x = 0; x < Width + 2; x++)
        {
            values[x, 0] = value;
            values[x, Height + 1] = value;
        }
        for (int y = 0; y < Height + 2; y++)
        {
            values[0, y] = value;
            values[Width + 1, y] = value;
        }

        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                values[x + 1, y + 1] = fValues[x, y];

        return new StringMap<T>(values, Height + 2, Width + 2);
    }

    public T? GetValueOrDefault(Point2D<int> idx)
        => GetValueOrDefault(idx, default);

    public T? GetValueOrDefault(Point2D<int> idx, T? defaultValue)
    {
        if (Contains(idx))
            return this[idx];
        return defaultValue;
    }

    public Point2D<int>? Find(T value)
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (Equals(fValues[x, y], value))
                    return (x, y);
            }
        }
        return null;
    }

    public StringMap<TResult> Map<TResult>(Func<T, Point2D<int>, TResult> selector)
    {
        TResult[,] m = new TResult[Width, Height];
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                m[x, y] = selector(fValues[x, y], (x,y));
        return new StringMap<TResult>(m, Height, Width);
    }

    public bool TryGetValue(Point2D<int> idx, out T? value)
    {
        if (Contains(idx))
        {
            value = this[idx];
            return true;
        }
        value = default;
        return false;
    }

    public IEnumerable<IEnumerable<T>> Rows()
        => Enumerable.Range(0, Height)
            .Select(y => Enumerable.Range(0, Width).Select(x => fValues[x, y]));
    public IEnumerable<IEnumerable<T>> Columns()
        => Enumerable.Range(0, Width)
            .Select(x => Enumerable.Range(0, Height).Select(y => fValues[x, y]));

    private IEnumerable<(Point2D<int> Index, T Value)> GetIndexedValues()
    {
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                yield return ((x, y), fValues[x, y]);
    }

    public IEnumerator<(Point2D<int> Index, T Value)> GetEnumerator() => GetIndexedValues().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetIndexedValues().GetEnumerator();
}