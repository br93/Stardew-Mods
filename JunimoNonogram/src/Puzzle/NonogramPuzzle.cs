using System;

namespace JunimoNonogram.Puzzle;

/// <summary>What the player marked on a cell.</summary>
internal enum CellState : byte
{
    /// <summary>Not marked yet. It never counts as correct.</summary>
    Empty = 0,

    /// <summary>Marked "contains".</summary>
    Filled = 1,

    /// <summary>Marked "does not contain".</summary>
    Crossed = 2
}

/// <summary>The answer when the player presses the finish button.</summary>
internal enum CheckResult
{
    /// <summary>At least one cell isn't marked.</summary>
    Incomplete,

    /// <summary>Every cell is marked, but at least one is wrong.</summary>
    Wrong,

    /// <summary>Every cell is marked and correct.</summary>
    Correct
}

/// <summary>
/// One puzzle: the answer, the clues taken from it and what the player marked. Everything is allocated once, when the
/// puzzle is created. Playing it (setting cells, checking) allocates nothing.
/// </summary>
internal sealed class NonogramPuzzle
{
    /// <summary>The biggest side of a grid, like the official limit.</summary>
    public const int MaxSize = 25;

    private readonly bool[] solution;
    private readonly CellState[] cells;

    public int Width { get; }
    public int Height { get; }

    /// <summary>The clues of each row, from left to right. A row with nothing has a single 0.</summary>
    public int[][] RowClues { get; }

    /// <summary>The clues of each column, from top to bottom. A column with nothing has a single 0.</summary>
    public int[][] ColumnClues { get; }

    /// <summary>How many cells have no mark. The finish button only works when this is 0.</summary>
    public int EmptyCount { get; private set; }

    /// <summary>Goes up each time a cell changes, so the screen can tell when to forget a message.</summary>
    public int Version { get; private set; }

    /// <summary>For each row, whether the cells marked "contains" make exactly the clues of the row. The clues of such a row are faded.</summary>
    public bool[] RowDone { get; }

    /// <summary>The same for the columns.</summary>
    public bool[] ColumnDone { get; }

    /// <summary>
    /// For each clue number of each row, whether the marks already settle it: a run of "contains" cells of the right length, closed at both
    /// ends by "does not contain" cells or the edge of the grid, with everything before it (from the start, or from the end) settled too.
    /// Such a number is faded, even if the rest of the line isn't finished.
    /// </summary>
    public bool[][] RowClueDone { get; }

    /// <summary>The same for the columns.</summary>
    public bool[][] ColumnClueDone { get; }

    private NonogramPuzzle(int width, int height, bool[] solution)
    {
        this.Width = width;
        this.Height = height;
        this.solution = solution;
        this.cells = new CellState[solution.Length];
        this.EmptyCount = solution.Length;
        this.RowDone = new bool[height];
        this.ColumnDone = new bool[width];

        this.RowClues = new int[height][];
        for (int y = 0; y < height; y++)
            this.RowClues[y] = ComputeClues(solution, y * width, 1, width);

        this.ColumnClues = new int[width][];
        for (int x = 0; x < width; x++)
            this.ColumnClues[x] = ComputeClues(solution, x, width, height);

        this.RowClueDone = new bool[height][];
        for (int y = 0; y < height; y++)
            this.RowClueDone[y] = new bool[this.RowClues[y].Length];
        this.ColumnClueDone = new bool[width][];
        for (int x = 0; x < width; x++)
            this.ColumnClueDone[x] = new bool[this.ColumnClues[x].Length];

        this.RefreshAllLines();
        this.CrossOutDoneLines();
    }

    /// <summary>
    /// Builds a puzzle from rows of text, where '#' is a filled cell and '.' is an empty one.
    /// It refuses a grid which is empty, has uneven rows, is bigger than 25 x 25, has other characters, has no filled
    /// cell or has no empty cell.
    /// </summary>
    public static bool TryCreate(string[]? rows, out NonogramPuzzle? puzzle, out string error)
    {
        puzzle = null;

        if (rows is null || rows.Length == 0)
        {
            error = "The puzzle has no rows.";
            return false;
        }

        int height = rows.Length;
        int width = rows[0]?.Length ?? 0;
        if (width == 0)
        {
            error = "The puzzle has an empty row.";
            return false;
        }

        if (width > MaxSize || height > MaxSize)
        {
            error = $"The puzzle is {width} x {height}, and the biggest size is {MaxSize} x {MaxSize}.";
            return false;
        }

        var grid = new bool[width * height];
        int filled = 0;
        for (int y = 0; y < height; y++)
        {
            string? row = rows[y];
            if (row is null || row.Length != width)
            {
                error = $"Row {y + 1} doesn't have {width} cells like the first one.";
                return false;
            }

            for (int x = 0; x < width; x++)
            {
                char c = row[x];
                if (c == '#')
                {
                    grid[y * width + x] = true;
                    filled++;
                }
                else if (c != '.')
                {
                    error = $"Row {y + 1} has the character '{c}', and only '#' and '.' are allowed.";
                    return false;
                }
            }
        }

        if (filled == 0)
        {
            error = "The puzzle has no filled cell.";
            return false;
        }

        if (filled == grid.Length)
        {
            error = "The puzzle has no empty cell.";
            return false;
        }

        puzzle = new NonogramPuzzle(width, height, grid);
        error = string.Empty;
        return true;
    }

    public CellState GetCell(int x, int y)
    {
        return this.cells[y * this.Width + x];
    }

    public void SetCell(int x, int y, CellState state)
    {
        int index = y * this.Width + x;
        CellState old = this.cells[index];
        if (old == state)
            return;

        this.cells[index] = state;
        this.Version++;
        if (old == CellState.Empty)
            this.EmptyCount--;
        else if (state == CellState.Empty)
            this.EmptyCount++;

        // only the row and the column of the cell can change
        bool rowWasDone = this.RowDone[y];
        bool columnWasDone = this.ColumnDone[x];
        this.RefreshRow(y);
        this.RefreshColumn(x);

        // a line which has just become done gets a cross in each of its empty cells (only on that moment: the player can clear them later)
        if (this.RowDone[y] && !rowWasDone)
            this.CrossOutRow(y);
        if (this.ColumnDone[x] && !columnWasDone)
            this.CrossOutColumn(x);
    }

    /// <summary>
    /// True when the lines with the clue 0, which start crossed out, already take every cell which is not filled in the answer: all that is left to do
    /// is to fill every empty cell, with no logic at all. Such a puzzle is left out of the pool.
    /// </summary>
    public bool HasNothingToCross
    {
        get
        {
            for (int y = 0; y < this.Height; y++)
            {
                for (int x = 0; x < this.Width; x++)
                {
                    if (!this.solution[y * this.Width + x] && this.RowClues[y][0] != 0 && this.ColumnClues[x][0] != 0)
                        return false;
                }
            }

            return true;
        }
    }

    /// <summary>Whether this cell is filled in the answer. The solver uses it, and the game shouldn't show it.</summary>
    public bool IsSolutionFilled(int x, int y)
    {
        return this.solution[y * this.Width + x];
    }

    /// <summary>Clears everything the player marked.</summary>
    public void Reset()
    {
        Array.Clear(this.cells, 0, this.cells.Length);
        this.EmptyCount = this.cells.Length;
        this.Version++;
        this.RefreshAllLines();
        this.CrossOutDoneLines();
    }

    /// <summary>Puts crosses in the empty cells of every done line. At the start that is only the lines whose clue is 0.</summary>
    private void CrossOutDoneLines()
    {
        for (int y = 0; y < this.Height; y++)
        {
            if (this.RowDone[y])
                this.CrossOutRow(y);
        }

        for (int x = 0; x < this.Width; x++)
        {
            if (this.ColumnDone[x])
                this.CrossOutColumn(x);
        }
    }

    // The stars don't change, so no line becomes done by this. The crossing lines only need their clue numbers worked out again.
    private void CrossOutRow(int y)
    {
        for (int x = 0; x < this.Width; x++)
        {
            int index = y * this.Width + x;
            if (this.cells[index] != CellState.Empty)
                continue;

            this.cells[index] = CellState.Crossed;
            this.EmptyCount--;
            this.Version++;
            this.RefreshColumn(x);
        }
    }

    private void CrossOutColumn(int x)
    {
        for (int y = 0; y < this.Height; y++)
        {
            int index = y * this.Width + x;
            if (this.cells[index] != CellState.Empty)
                continue;

            this.cells[index] = CellState.Crossed;
            this.EmptyCount--;
            this.Version++;
            this.RefreshRow(y);
        }
    }

    private void RefreshAllLines()
    {
        for (int y = 0; y < this.Height; y++)
            this.RefreshRow(y);
        for (int x = 0; x < this.Width; x++)
            this.RefreshColumn(x);
    }

    private void RefreshRow(int y)
    {
        this.RowDone[y] = this.LineMatches(y * this.Width, 1, this.Width, this.RowClues[y]);
        this.RefreshClues(y * this.Width, 1, this.Width, this.RowClues[y], this.RowClueDone[y], this.RowDone[y]);
    }

    private void RefreshColumn(int x)
    {
        this.ColumnDone[x] = this.LineMatches(x, this.Width, this.Height, this.ColumnClues[x]);
        this.RefreshClues(x, this.Width, this.Height, this.ColumnClues[x], this.ColumnClueDone[x], this.ColumnDone[x]);
    }

    /// <summary>
    /// Works out which numbers of a line are settled. From the start of the line: skip the "does not contain" cells, and if a run of
    /// "contains" cells comes next which is closed on its far side and as long as the next clue, that clue is settled; go on until something
    /// isn't sure (an empty cell, or a run of another length). Then the same from the end of the line for the clues still open.
    /// </summary>
    private void RefreshClues(int start, int step, int count, int[] clues, bool[] done, bool lineDone)
    {
        Array.Clear(done, 0, done.Length);
        if (lineDone)
        {
            // every star is where the clues say, so all the numbers are settled (this is also the line with the single clue 0)
            Array.Fill(done, true);
            return;
        }

        if (clues[0] == 0)
            return;

        int first = 0;
        int p = 0;
        while (first < clues.Length)
        {
            while (p < count && this.cells[start + p * step] == CellState.Crossed)
                p++;

            if (p >= count || this.cells[start + p * step] != CellState.Filled)
                break;

            int q = p;
            while (q < count && this.cells[start + q * step] == CellState.Filled)
                q++;

            if ((q < count && this.cells[start + q * step] != CellState.Crossed) || q - p != clues[first])
                break;

            done[first] = true;
            first++;
            p = q;
        }

        int last = clues.Length - 1;
        int r = count - 1;
        while (last >= first)
        {
            while (r >= 0 && this.cells[start + r * step] == CellState.Crossed)
                r--;

            if (r < 0 || this.cells[start + r * step] != CellState.Filled)
                break;

            int q = r;
            while (q >= 0 && this.cells[start + q * step] == CellState.Filled)
                q--;

            if ((q >= 0 && this.cells[start + q * step] != CellState.Crossed) || r - q != clues[last])
                break;

            done[last] = true;
            last--;
            r = q;
        }
    }

    /// <summary>Whether the runs of cells marked "contains" in a line are exactly its clues. A line with the single clue 0 matches when it has none.</summary>
    private bool LineMatches(int start, int step, int count, int[] clues)
    {
        int found = 0;
        int run = 0;
        for (int i = 0; i <= count; i++)
        {
            bool filled = i < count && this.cells[start + i * step] == CellState.Filled;
            if (filled)
            {
                run++;
            }
            else if (run > 0)
            {
                if (found >= clues.Length || clues[found] != run)
                    return false;

                found++;
                run = 0;
            }
        }

        int expected = clues[0] == 0 ? 0 : clues.Length;
        return found == expected;
    }

    /// <summary>
    /// What the finish button answers. A cell not marked never counts as correct, so one empty cell is always
    /// <see cref="CheckResult.Incomplete"/>, even if another one is wrong.
    /// </summary>
    public CheckResult Check()
    {
        bool wrong = false;
        for (int i = 0; i < this.cells.Length; i++)
        {
            CellState state = this.cells[i];
            if (state == CellState.Empty)
                return CheckResult.Incomplete;

            if ((state == CellState.Filled) != this.solution[i])
                wrong = true;
        }

        return wrong ? CheckResult.Wrong : CheckResult.Correct;
    }

    /// <summary>The runs of filled cells of a line, or a single 0 if there is none.</summary>
    private static int[] ComputeClues(bool[] grid, int start, int step, int count)
    {
        int runs = 0;
        bool inRun = false;
        for (int i = 0; i < count; i++)
        {
            bool filled = grid[start + i * step];
            if (filled && !inRun)
                runs++;
            inRun = filled;
        }

        if (runs == 0)
            return new[] { 0 };

        var clues = new int[runs];
        int index = -1;
        inRun = false;
        for (int i = 0; i < count; i++)
        {
            bool filled = grid[start + i * step];
            if (filled)
            {
                if (!inRun)
                    index++;
                clues[index]++;
            }

            inRun = filled;
        }

        return clues;
    }
}
