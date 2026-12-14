

namespace JunimoNonogram.Puzzle;

/// <summary>
/// Tells whether a puzzle can be finished by line logic alone, which means with no guessing. It looks at one row or
/// column at a time and marks the cells which every valid arrangement agrees on, until nothing else changes.
/// It keeps its buffers, so one instance can check many puzzles with no new allocation.
/// </summary>
internal sealed class LineSolver
{
    private const byte Unknown = 0;
    private const byte Filled = 1;
    private const byte Empty = 2;

    // a line of 25 cells has at most 13 clues, and the tables need one more column
    private const int MaxClues = (NonogramPuzzle.MaxSize + 1) / 2;
    private const int Stride = MaxClues + 1;

    private readonly bool[] forward = new bool[(NonogramPuzzle.MaxSize + 1) * Stride];
    private readonly bool[] backward = new bool[(NonogramPuzzle.MaxSize + 1) * Stride];
    private readonly bool[] canFill = new bool[NonogramPuzzle.MaxSize];
    private readonly bool[] canEmpty = new bool[NonogramPuzzle.MaxSize];
    private readonly byte[] line = new byte[NonogramPuzzle.MaxSize];
    private readonly byte[] grid = new byte[NonogramPuzzle.MaxSize * NonogramPuzzle.MaxSize];

    /// <summary>True if line logic finishes the whole grid and the result is the puzzle's answer.</summary>
    public bool CanSolve(NonogramPuzzle puzzle)
    {
        int width = puzzle.Width;
        int height = puzzle.Height;
        System.Array.Clear(this.grid, 0, width * height);

        bool progress = true;
        while (progress)
        {
            progress = false;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                    this.line[x] = this.grid[y * width + x];

                int changed = this.SolveLine(puzzle.RowClues[y], width);
                if (changed < 0)
                    return false;

                if (changed > 0)
                {
                    progress = true;
                    for (int x = 0; x < width; x++)
                        this.grid[y * width + x] = this.line[x];
                }
            }

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                    this.line[y] = this.grid[y * width + x];

                int changed = this.SolveLine(puzzle.ColumnClues[x], height);
                if (changed < 0)
                    return false;

                if (changed > 0)
                {
                    progress = true;
                    for (int y = 0; y < height; y++)
                        this.grid[y * width + x] = this.line[y];
                }
            }
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                byte cell = this.grid[y * width + x];
                if (cell == Unknown)
                    return false;

                if ((cell == Filled) != puzzle.IsSolutionFilled(x, y))
                    return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Works on <see cref="line"/>. Returns -1 if no arrangement fits the clues, or how many cells it newly decided.
    /// </summary>
    private int SolveLine(int[] clues, int n)
    {
        int k = clues.Length == 1 && clues[0] == 0 ? 0 : clues.Length;

        System.Array.Clear(this.forward, 0, (n + 1) * Stride);
        System.Array.Clear(this.backward, 0, (n + 1) * Stride);

        // forward[i, j]: the first i cells can hold the first j clues, with the cell before i empty (or i = 0)
        this.forward[0] = true;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j <= k; j++)
            {
                if (!this.forward[i * Stride + j])
                    continue;

                if (this.line[i] != Filled)
                    this.forward[(i + 1) * Stride + j] = true;

                if (j < k && this.TryBlock(i, clues[j], n, out int next))
                    this.forward[next * Stride + j + 1] = true;
            }
        }

        // backward[i, j]: from here, the cells i..n can hold the clues from j on
        this.backward[n * Stride + k] = true;
        for (int i = n - 1; i >= 0; i--)
        {
            for (int j = 0; j <= k; j++)
            {
                bool ok = this.line[i] != Filled && this.backward[(i + 1) * Stride + j];
                if (!ok && j < k && this.TryBlock(i, clues[j], n, out int next))
                    ok = this.backward[next * Stride + j + 1];

                this.backward[i * Stride + j] = ok;
            }
        }

        if (!this.backward[0])
            return -1;

        System.Array.Clear(this.canFill, 0, n);
        System.Array.Clear(this.canEmpty, 0, n);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j <= k; j++)
            {
                if (!this.forward[i * Stride + j])
                    continue;

                if (this.line[i] != Filled && this.backward[(i + 1) * Stride + j])
                    this.canEmpty[i] = true;

                if (j < k && this.TryBlock(i, clues[j], n, out int next) && this.backward[next * Stride + j + 1])
                {
                    int length = clues[j];
                    for (int t = i; t < i + length; t++)
                        this.canFill[t] = true;

                    if (i + length < n)
                        this.canEmpty[i + length] = true;
                }
            }
        }

        int changed = 0;
        for (int c = 0; c < n; c++)
        {
            if (!this.canFill[c] && !this.canEmpty[c])
                return -1;

            if (this.line[c] != Unknown)
                continue;

            if (this.canFill[c] && !this.canEmpty[c])
            {
                this.line[c] = Filled;
                changed++;
            }
            else if (this.canEmpty[c] && !this.canFill[c])
            {
                this.line[c] = Empty;
                changed++;
            }
        }

        return changed;
    }

    /// <summary>
    /// Whether a block of this length can start at cell i. If it can, <paramref name="next"/> is where the next
    /// block may start: after the block and one empty cell, or at the end of the line.
    /// </summary>
    private bool TryBlock(int i, int length, int n, out int next)
    {
        next = 0;
        if (i + length > n)
            return false;

        for (int t = i; t < i + length; t++)
        {
            if (this.line[t] == Empty)
                return false;
        }

        if (i + length == n)
        {
            next = n;
            return true;
        }

        if (this.line[i + length] == Filled)
            return false;

        next = i + length + 1;
        return true;
    }
}
