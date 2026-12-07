namespace AdventOfCode.Utils;

class LinearSystem<TVar>(int dimensions = 1) 
    where TVar : notnull
{
    public class Solution
    {
        internal record struct Pivot(int RhsOffset, (TVar Variable, double Coeff)[] Dependencies);

        private readonly double[] fValues;
        private readonly int fDimensions;
        private readonly IReadOnlyDictionary<TVar, Pivot> fPivots;

        internal Solution(double[] values, int dimensions, IReadOnlyDictionary<TVar, Pivot> pivots, IReadOnlyCollection<TVar> freeVariables)
        {
            fValues = values;
            fDimensions = dimensions;
            fPivots = pivots;
            FreeVariables = freeVariables;
        }

        private double Rhs(Pivot p, int dimension)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(dimension);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(dimension, fDimensions);
            return fValues[p.RhsOffset + dimension];
        }

        public IReadOnlyCollection<TVar> FreeVariables { get; }

        public double this[TVar v] => this[v, 0];
        public double this[TVar v, int d]
            => TryGet(v, d, out var result) ? result
             : throw new InvalidOperationException($"'{v}' is not uniquely determined.");

        public bool IsDetermined(TVar v)
            => fPivots.TryGetValue(v, out var p) && p.Dependencies.Length == 0;

        public bool TryGet(TVar v, out double result) => TryGet(v, 0, out result);

        public bool TryGet(TVar v, int dimension, out double result)
        {
            if (IsDetermined(v))
            {
                result = Rhs(fPivots[v], dimension);
                return true;
            }
            result = default;
            return false;
        }

        /// <summary>
        /// Calculates the value of <paramref name="variable"/> for the given values of the free variables.
        /// <paramref name="freeValues"/> must contain every free variable <paramref name="variable"/> depends on.
        /// </summary>
        public double Evaluate(TVar variable, IReadOnlyDictionary<TVar, double> freeValues, int dimension = 0)
        {
            if (!fPivots.TryGetValue(variable, out var p))
                return freeValues[variable];

            var value = Rhs(p, dimension);
            foreach (var (free, coeff) in p.Dependencies)
                value -= coeff * freeValues[free];
            return value;
        }
    }

    private readonly List<double[]> fConsts = [];
    private readonly List<(TVar Variable, double Coeff)[]> fCoeffs = [];
    private readonly Dictionary<TVar, int> fVars = [];

    public int Count => fConsts.Count;

    private void EnsureVars(IEnumerable<(TVar Variable, double Coeff)> terms)
    {
        foreach (var v in terms)
            fVars.TryAdd(v.Variable, fVars.Count);
    }

    public void Add(double rhs, params IEnumerable<(TVar Variable, double Coeff)> terms)
    {
        Span<double> values = stackalloc double[dimensions];
        values.Fill(rhs);
        Add(values, terms);
    }

    public void Add(ReadOnlySpan<double> rhs, params IEnumerable<(TVar Variable, double Coeff)> terms)
    {
        if (rhs.Length != dimensions)
            throw new ArgumentException("Dimensions missmatch!");

        fConsts.Add(rhs.ToArray());
        var t = terms.ToArray();
        fCoeffs.Add(t);
        EnsureVars(t);
    }

    public Solution Solve()
    {
        if (Count == 0)
            throw new InvalidOperationException("Can't solve empty systems");

        int rows = Count;
        int cols = fVars.Count;
        int width = cols + dimensions;

        var names = new TVar[cols];
        foreach (var (name, col) in fVars)
            names[col] = name;

        var matrix = new double[rows * width];
        for (int i = 0; i < rows; i++)
        {
            var row = matrix.AsSpan(i * width, width);
            foreach (var (v, c) in fCoeffs[i])
                row[fVars[v]] += c;
            fConsts[i].CopyTo(row[cols..]);
        }

        var order = new int[rows];
        for (int i = 0; i < rows; i++)
            order[i] = i;

        var pivotCols = new int[Math.Min(rows, cols)];
        int rank = GaussJordan(matrix, order, cols, width, pivotCols);

        for (int r = rank; r < rows; r++)
        {
            foreach (var value in matrix.AsSpan(order[r] * width + cols, dimensions))
            {
                if (!IsZero(value))
                    throw new InvalidOperationException("The system has no solution (contradicting equations).");
            }
        }

        var isPivot = new bool[cols];
        for (int r = 0; r < rank; r++)
            isPivot[pivotCols[r]] = true;

        var free = new TVar[cols - rank];
        for (int c = 0, f = 0; c < cols; c++)
        {
            if (!isPivot[c])
                free[f++] = names[c];
        }

        var pivots = new Dictionary<TVar, Solution.Pivot>(rank);
        for (int r = 0; r < rank; r++)
        {
            int start = order[r] * width;
            var row = matrix.AsSpan(start, cols);

            int count = 0;
            for (int c = 0; c < cols; c++)
            {
                if (!isPivot[c] && !IsZero(row[c]))
                    count++;
            }

            var deps = count == 0 ? [] : new (TVar Variable, double Coeff)[count];
            for (int c = 0, d = 0; c < cols; c++)
            {
                if (!isPivot[c] && !IsZero(row[c]))
                    deps[d++] = (names[c], row[c]);
            }

            pivots[names[pivotCols[r]]] = new(start + cols, deps);
        }

        return new Solution(matrix, dimensions, pivots, free);
    }

    private static int GaussJordan(double[] matrix, int[] order, int cols, int width, Span<int> pivotCols)
    {
        int rows = order.Length;
        int rank = 0;

        Span<double> Row(int r) => matrix.AsSpan(order[r] * width, width);

        for (int col = 0; col < cols && rank < rows; col++)
        {
            int best = rank;
            for (int r = rank + 1; r < rows; r++)
            {
                if (Math.Abs(Row(r)[col]) > Math.Abs(Row(best)[col]))
                    best = r;
            }

            if (IsZero(Row(best)[col]))
                continue;

            (order[best], order[rank]) = (order[rank], order[best]);
            var pivotRow = Row(rank);

            var pivot = pivotRow[col];
            for (int c = col; c < width; c++)
                pivotRow[c] /= pivot;
            pivotRow[col] = 1;

            for (int r = 0; r < rows; r++)
            {
                if (r == rank)
                    continue;

                var row = Row(r);
                var factor = row[col];
                if (!IsZero(factor))
                {
                    for (int c = col; c < width; c++)
                        row[c] -= factor * pivotRow[c];
                }
                row[col] = 0;
            }

            pivotCols[rank++] = col;
        }

        return rank;
    }

    const double Epsilon = 1e-9;
    static bool IsZero(double x) => Math.Abs(x) < Epsilon;
}
