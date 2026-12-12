using System.Diagnostics;
using System.Text;
using StardewModdingAPI;

namespace JunimoNonogram;

/// <summary>
/// The checks of the nonogram logic, run by the console command <c>nonogram_test</c>. It uses plain test shapes
/// and writes each result to the SMAPI log. It is only for testing the mod, and it isn't used while playing.
/// </summary>
internal static class LogicSelfTest
{
    private static readonly string[] Cross =
    {
        "..#..",
        "..#..",
        "#####",
        "..#..",
        "..#.."
    };

    private static readonly string[] Frame =
    {
        "##########",
        "#........#",
        "#.######.#",
        "#........#",
        "##########"
    };

    // the classic case which line logic can't finish: two answers fit the same clues
    private static readonly string[] Ambiguous =
    {
        "#.",
        ".#"
    };

    public static void Run(IMonitor monitor)
    {
        var results = new Results(monitor);
        var solver = new LineSolver();

        // 1. clues
        NonogramPuzzle cross = Create(Cross)!;
        results.Expect("Cross: row clues are 1 | 1 | 5 | 1 | 1", FormatClues(cross.RowClues) == "1 | 1 | 5 | 1 | 1");
        results.Expect("Cross: column clues are 1 | 1 | 5 | 1 | 1", FormatClues(cross.ColumnClues) == "1 | 1 | 5 | 1 | 1");

        NonogramPuzzle frame = Create(Frame)!;
        results.Expect("Frame (10 x 5): row clues are 10 | 1 1 | 1 6 1 | 1 1 | 10", FormatClues(frame.RowClues) == "10 | 1 1 | 1 6 1 | 1 1 | 10");
        results.Expect("Frame (10 x 5): column clues are 5 | 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 | 5",
            FormatClues(frame.ColumnClues) == "5 | 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 1 | 1 1 | 5");

        // 2. the solver
        results.Expect("Solver: the cross can be solved", solver.CanSolve(cross));
        results.Expect("Solver: the frame can be solved", solver.CanSolve(frame));
        results.Expect("Solver: the ambiguous 2 x 2 can NOT be solved", !solver.CanSolve(Create(Ambiguous)!));

        // 3. checking the player's marks
        cross.Reset();
        results.Expect("Check: nothing marked is Incomplete", cross.Check() == CheckResult.Incomplete);

        MarkSolution(cross, skipLastCell: true);
        results.Expect("Check: one cell left empty is Incomplete", cross.Check() == CheckResult.Incomplete);

        MarkSolution(cross, skipLastCell: false);
        results.Expect("Check: every cell marked and right is Correct", cross.Check() == CheckResult.Correct);

        cross.SetCell(0, 0, CellState.Filled);
        results.Expect("Check: every cell marked with one wrong is Wrong", cross.Check() == CheckResult.Wrong);

        cross.SetCell(4, 4, CellState.Empty);
        results.Expect("Check: a wrong cell plus an empty cell is Incomplete", cross.Check() == CheckResult.Incomplete);

        MarkSolution(cross, skipLastCell: false);
        cross.Reset();
        results.Expect("Check: Reset clears the marks", cross.Check() == CheckResult.Incomplete && cross.GetCell(2, 2) == CellState.Empty);

        // only "contains" marked is not enough: the others must be marked "does not contain"
        for (int y = 0; y < cross.Height; y++)
        {
            for (int x = 0; x < cross.Width; x++)
            {
                if (cross.IsSolutionFilled(x, y))
                    cross.SetCell(x, y, CellState.Filled);
            }
        }

        results.Expect("Check: only the 'contains' cells marked is Incomplete", cross.Check() == CheckResult.Incomplete);

        // 4. what is refused
        results.Expect("Refused: more than 25 cells wide", !NonogramPuzzle.TryCreate(new[] { new string('#', 25) + "." }, out _, out _));
        results.Expect("Refused: more than 25 rows", !NonogramPuzzle.TryCreate(MakeRows(26, 1), out _, out _));
        results.Expect("Refused: uneven rows", !NonogramPuzzle.TryCreate(new[] { "#.", "#" }, out _, out _));
        results.Expect("Refused: a character which isn't '#' or '.'", !NonogramPuzzle.TryCreate(new[] { "#x", ".#" }, out _, out _));
        results.Expect("Refused: all cells filled", !NonogramPuzzle.TryCreate(new[] { "##", "##" }, out _, out _));
        results.Expect("Refused: no cell filled", !NonogramPuzzle.TryCreate(new[] { "..", ".." }, out _, out _));
        results.Expect("Refused: no rows", !NonogramPuzzle.TryCreate(System.Array.Empty<string>(), out _, out _));

        // 5. the biggest size
        string[] big = MakeFrame(25, 25);
        bool created = NonogramPuzzle.TryCreate(big, out NonogramPuzzle? bigPuzzle, out _);
        results.Expect("Biggest size: a 25 x 25 frame is accepted", created);
        if (created)
        {
            var watch = Stopwatch.StartNew();
            bool solved = solver.CanSolve(bigPuzzle!);
            watch.Stop();
            results.Expect("Biggest size: the 25 x 25 frame can be solved", solved);
            monitor.Log($"Solving the 25 x 25 frame took {watch.Elapsed.TotalMilliseconds:0.00} ms.", LogLevel.Info);
        }

        results.Finish();
    }

    private static NonogramPuzzle? Create(string[] rows)
    {
        NonogramPuzzle.TryCreate(rows, out NonogramPuzzle? puzzle, out _);
        return puzzle;
    }

    /// <summary>Marks every cell like the answer: 'contains' where it is filled and 'does not contain' elsewhere.</summary>
    private static void MarkSolution(NonogramPuzzle puzzle, bool skipLastCell)
    {
        for (int y = 0; y < puzzle.Height; y++)
        {
            for (int x = 0; x < puzzle.Width; x++)
            {
                if (skipLastCell && x == puzzle.Width - 1 && y == puzzle.Height - 1)
                {
                    puzzle.SetCell(x, y, CellState.Empty);
                    continue;
                }

                puzzle.SetCell(x, y, puzzle.IsSolutionFilled(x, y) ? CellState.Filled : CellState.Crossed);
            }
        }
    }

    private static string[] MakeRows(int count, int width)
    {
        var rows = new string[count];
        for (int i = 0; i < count; i++)
            rows[i] = i == 0 ? new string('#', width) : new string('.', width);

        return rows;
    }

    private static string[] MakeFrame(int width, int height)
    {
        var rows = new string[height];
        for (int y = 0; y < height; y++)
        {
            if (y == 0 || y == height - 1)
            {
                rows[y] = new string('#', width);
                continue;
            }

            var row = new StringBuilder(new string('.', width));
            row[0] = '#';
            row[width - 1] = '#';
            rows[y] = row.ToString();
        }

        return rows;
    }

    private static string FormatClues(int[][] lines)
    {
        var text = new StringBuilder();
        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 0)
                text.Append(" | ");

            for (int j = 0; j < lines[i].Length; j++)
            {
                if (j > 0)
                    text.Append(' ');

                text.Append(lines[i][j]);
            }
        }

        return text.ToString();
    }

    private sealed class Results
    {
        private readonly IMonitor monitor;
        private int passed;
        private int failed;

        public Results(IMonitor monitor)
        {
            this.monitor = monitor;
        }

        public void Expect(string name, bool ok)
        {
            if (ok)
            {
                this.passed++;
                this.monitor.Log($"[PASS] {name}", LogLevel.Info);
            }
            else
            {
                this.failed++;
                this.monitor.Log($"[FAIL] {name}", LogLevel.Error);
            }
        }

        public void Finish()
        {
            this.monitor.Log($"Nonogram logic: {this.passed} passed, {this.failed} failed.", this.failed == 0 ? LogLevel.Info : LogLevel.Error);
        }
    }
}
