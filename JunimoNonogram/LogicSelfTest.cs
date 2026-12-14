using System.Diagnostics;
using System.Text;
using Microsoft.Xna.Framework;
using StardewModdingAPI;

namespace JunimoNonogram;

/// <summary>
/// The checks of the nonogram logic, run by the console command <c>nonogram_test</c>. It uses plain test shapes
/// and writes each result to the SMAPI log. It is only for testing the mod, and it isn't used while playing.
/// </summary>
internal static class LogicSelfTest
{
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
        NonogramPuzzle cross = Create(TestPuzzles.Cross)!;
        results.Expect("Cross: row clues are 1 | 1 | 5 | 1 | 1", FormatClues(cross.RowClues) == "1 | 1 | 5 | 1 | 1");
        results.Expect("Cross: column clues are 1 | 1 | 5 | 1 | 1", FormatClues(cross.ColumnClues) == "1 | 1 | 5 | 1 | 1");

        NonogramPuzzle frame = Create(TestPuzzles.Frame)!;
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

        // marking only the "contains" cells finishes every line, and the game crosses out the rest
        for (int y = 0; y < cross.Height; y++)
        {
            for (int x = 0; x < cross.Width; x++)
            {
                if (cross.IsSolutionFilled(x, y))
                    cross.SetCell(x, y, CellState.Filled);
            }
        }

        results.Expect("Check: only the 'contains' cells marked is Correct, because the finished lines get their crosses by themselves", cross.Check() == CheckResult.Correct);

        // 4. what is refused
        results.Expect("Refused: more than 25 cells wide", !NonogramPuzzle.TryCreate(new[] { new string('#', 25) + "." }, out _, out _));
        results.Expect("Refused: more than 25 rows", !NonogramPuzzle.TryCreate(MakeRows(26, 1), out _, out _));
        results.Expect("Refused: uneven rows", !NonogramPuzzle.TryCreate(new[] { "#.", "#" }, out _, out _));
        results.Expect("Refused: a character which isn't '#' or '.'", !NonogramPuzzle.TryCreate(new[] { "#x", ".#" }, out _, out _));
        results.Expect("Refused: all cells filled", !NonogramPuzzle.TryCreate(new[] { "##", "##" }, out _, out _));
        results.Expect("Refused: no cell filled", !NonogramPuzzle.TryCreate(new[] { "..", ".." }, out _, out _));
        results.Expect("Refused: no rows", !NonogramPuzzle.TryCreate(System.Array.Empty<string>(), out _, out _));

        // 5. the biggest size
        string[] big = TestPuzzles.MakeFrame(25, 25);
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

        // 6. the most clues a line can have, and numbers with two digits
        NonogramPuzzle? dense = Create(TestPuzzles.MakeCheckerboard(25, 25));
        results.Expect("Dense: the first row of the 25 x 25 checkerboard has 13 clues", dense != null && dense.RowClues[0].Length == 13 && dense.ColumnClues[0].Length == 13);

        NonogramPuzzle? wide = Create(TestPuzzles.MakeWideNumbers());
        results.Expect("Wide: the first row has clues 11 11, the second has 0, and the first column has 13 clues",
            wide != null && FormatClues(new[] { wide.RowClues[0], wide.RowClues[1] }) == "11 11 | 0" && wide.ColumnClues[0].Length == 13);

        // 7. the cursor and the marking (the part of the controls which doesn't need the game)
        RunControllerChecks(results);

        // 8. what the finish button and the faded clues need
        RunProgressChecks(results);

        // 9. the groups of the thick lines
        RunGroupChecks(results);

        // 9b. single numbers of a clue that are already settled
        RunClueNumberChecks(results);

        // 9c. crosses put in by the game
        RunAutoCrossChecks(results);

        // 10. how a sprite becomes cells
        RunSpriteCutChecks(results);

        results.Finish();
    }

    private static void RunAutoCrossChecks(Results results)
    {
        NonogramPuzzle? holes = Create(TestPuzzles.Holes);
        NonogramPuzzle? cross = Create(TestPuzzles.Cross);
        if (holes is null || cross is null)
        {
            results.Expect("Auto crosses: the test puzzles could be made", false);
            return;
        }

        bool zeroLinesCrossed = true;
        for (int i = 0; i < 5; i++)
            zeroLinesCrossed &= holes.GetCell(i, 2) == CellState.Crossed && holes.GetCell(2, i) == CellState.Crossed;
        results.Expect("Auto crosses: the row and the column with the clue 0 start full of crosses (9 cells), and the other cells are untouched",
            zeroLinesCrossed && holes.EmptyCount == 16 && holes.GetCell(0, 0) == CellState.Empty);

        cross.SetCell(2, 0, CellState.Filled);
        results.Expect("Auto crosses: a star in the top row of the cross finishes the row (clue 1), so its 4 other cells get crosses",
            cross.RowDone[0] && cross.GetCell(0, 0) == CellState.Crossed && cross.GetCell(4, 0) == CellState.Crossed
            && cross.GetCell(0, 1) == CellState.Empty && cross.EmptyCount == 20);

        cross.SetCell(0, 0, CellState.Empty);
        results.Expect("Auto crosses: clearing one of those crosses is respected, it isn't crossed again", cross.GetCell(0, 0) == CellState.Empty);

        cross.SetCell(0, 2, CellState.Filled);
        results.Expect("Auto crosses: a star in the first column finishes it (clue 1), so it crosses the empty cells above and below, and the star stays",
            cross.ColumnDone[0] && cross.GetCell(0, 0) == CellState.Crossed && cross.GetCell(0, 3) == CellState.Crossed
            && cross.GetCell(0, 2) == CellState.Filled && cross.GetCell(1, 2) == CellState.Empty);

        cross.Reset();
        results.Expect("Auto crosses: Reset clears everything the player marked", cross.EmptyCount == 25);
        holes.SetCell(0, 0, CellState.Filled);
        holes.Reset();
        results.Expect("Auto crosses: Reset brings back the crosses of the lines with the clue 0 and clears the rest",
            holes.EmptyCount == 16 && holes.GetCell(2, 2) == CellState.Crossed && holes.GetCell(0, 0) == CellState.Empty);
    }

    private static void RunClueNumberChecks(Results results)
    {
        // column 0 is # # . # # # (clues 2 3), and column 1 has the other cells
        NonogramPuzzle? puzzle = Create(new[] { "#.", "#.", ".#", "##", "##", "##" });
        if (puzzle is null)
        {
            results.Expect("Clue numbers: the test puzzle could be made", false);
            return;
        }

        puzzle.SetCell(0, 2, CellState.Crossed);
        puzzle.SetCell(0, 3, CellState.Filled);
        puzzle.SetCell(0, 4, CellState.Filled);
        puzzle.SetCell(0, 5, CellState.Filled);
        results.Expect("Clue numbers: a run of 3 stars closed by a cross and the edge settles the last number (3) and not the first (2)",
            !puzzle.ColumnClueDone[0][0] && puzzle.ColumnClueDone[0][1] && !puzzle.ColumnDone[0]);

        puzzle.SetCell(0, 2, CellState.Empty);
        results.Expect("Clue numbers: the same run with an empty cell above it settles nothing (it is not closed)", !puzzle.ColumnClueDone[0][0] && !puzzle.ColumnClueDone[0][1]);

        puzzle.SetCell(0, 2, CellState.Crossed);
        puzzle.SetCell(0, 0, CellState.Filled);
        puzzle.SetCell(0, 1, CellState.Filled);
        results.Expect("Clue numbers: with the first run marked too, both numbers and the column are settled",
            puzzle.ColumnClueDone[0][0] && puzzle.ColumnClueDone[0][1] && puzzle.ColumnDone[0]);

        puzzle.SetCell(0, 1, CellState.Crossed);
        results.Expect("Clue numbers: a run of 1 star where the first number is 2 doesn't settle it", !puzzle.ColumnClueDone[0][0] && puzzle.ColumnClueDone[0][1]);
    }

    private static void RunSpriteCutChecks(Results results)
    {
        // a sprite of 4 x 1: black, white, black, transparent
        Color[] sprite = { new Color(0, 0, 0, 255), new Color(255, 255, 255, 255), new Color(0, 0, 0, 255), Color.Transparent };
        int threshold = SpriteCut.FindThreshold(sprite);
        string dark = SpriteCut.MakeRows(sprite, 4, 1, SpriteMode.Dark, threshold, out int darkCount)[0];
        string light = SpriteCut.MakeRows(sprite, 4, 1, SpriteMode.Light, threshold, out _)[0];
        string silhouette = SpriteCut.MakeRows(sprite, 4, 1, SpriteMode.Silhouette, 0, out _)[0];
        results.Expect("Sprite cut: the dark parts of black, white, black, transparent are #.#. and the light parts are .#..", dark == "#.#." && light == ".#.." && darkCount == 2);
        results.Expect("Sprite cut: the silhouette of the same sprite is ###. (the transparent pixel is always empty)", silhouette == "###.");

        Color[] plain = { new Color(90, 90, 90, 255), new Color(90, 90, 90, 255), Color.Transparent };
        results.Expect("Sprite cut: pixels all of the same lightness have no threshold (nothing to split)", SpriteCut.FindThreshold(plain) == -1);

        Color[] colors = SpriteCut.MakeColors(sprite);
        results.Expect("Sprite cut: the colors for the reveal keep the whole sprite and leave the transparent pixel transparent",
            colors[1] == new Color(255, 255, 255, 255) && colors[3].A == 0);
    }

    private static void RunGroupChecks(Results results)
    {
        results.Expect("Groups: 16 is 4 4 4 4 (not 5 5 5 1)", string.Join(" ", GridGroups.Sizes(16)) == "4 4 4 4");
        results.Expect("Groups: 11 is 4 4 3, 9 is 5 4, 25 is 5 5 5 5 5 and 5 is a single group of 5",
            string.Join(" ", GridGroups.Sizes(11)) == "4 4 3" && string.Join(" ", GridGroups.Sizes(9)) == "5 4"
            && string.Join(" ", GridGroups.Sizes(25)) == "5 5 5 5 5" && string.Join(" ", GridGroups.Sizes(5)) == "5");
        results.Expect("Groups: the thick lines of 11 are at 0, 4, 8 and 11", string.Join(" ", GridGroups.Lines(11)) == "0 4 8 11");

        bool fine = true;
        for (int side = 1; side <= NonogramPuzzle.MaxSize; side++)
        {
            int total = 0;
            foreach (int size in GridGroups.Sizes(side))
            {
                total += size;
                if (size > 5 || (side >= 6 && size < 3))
                    fine = false;
            }

            if (total != side)
                fine = false;
        }

        results.Expect("Groups: for every side from 1 to 25 the groups add up, none is above 5, and from 6 on none is below 3", fine);
    }

    private static void RunProgressChecks(Results results)
    {
        NonogramPuzzle puzzle = Create(TestPuzzles.Cross)!;
        results.Expect("Progress: a new puzzle has 25 empty cells", puzzle.EmptyCount == 25);

        // the middle cell: its row and column have the clue 5, so one star doesn't finish a line
        int version = puzzle.Version;
        puzzle.SetCell(2, 2, CellState.Filled);
        results.Expect("Progress: marking a cell takes one from the empty count and changes the version", puzzle.EmptyCount == 24 && puzzle.Version == version + 1);

        puzzle.SetCell(2, 2, CellState.Filled);
        results.Expect("Progress: marking a cell with the mark it already has changes nothing", puzzle.EmptyCount == 24 && puzzle.Version == version + 1);

        puzzle.SetCell(2, 2, CellState.Crossed);
        results.Expect("Progress: changing one mark to the other doesn't change the empty count", puzzle.EmptyCount == 24);

        puzzle.SetCell(2, 0, CellState.Filled);
        results.Expect("Done lines: one star in the top row fades its clue, and the column is not done yet", puzzle.RowDone[0] && !puzzle.ColumnDone[2]);

        for (int y = 1; y < 5; y++)
            puzzle.SetCell(2, y, CellState.Filled);
        results.Expect("Done lines: five stars in the middle column fade its clue (5)", puzzle.ColumnDone[2] && puzzle.RowDone[1]);

        puzzle.SetCell(3, 0, CellState.Filled);
        results.Expect("Done lines: a row with a run of 2 where the clue is 1 is not done", !puzzle.RowDone[0]);

        puzzle.SetCell(3, 0, CellState.Crossed);
        results.Expect("Done lines: a cross next to the star doesn't change a done row", puzzle.RowDone[0]);

        puzzle.Reset();
        results.Expect("Progress: Reset makes every cell empty again and no line done", puzzle.EmptyCount == 25 && !puzzle.RowDone[0] && !puzzle.ColumnDone[2]);

        NonogramPuzzle? wide = Create(TestPuzzles.MakeWideNumbers());
        results.Expect("Done lines: a line whose clue is 0 starts done, and stops being done with a star",
            wide != null && wide.RowDone[1] && Mark(wide, 0, 1) && !wide.RowDone[1]);
    }

    private static bool Mark(NonogramPuzzle puzzle, int x, int y)
    {
        puzzle.SetCell(x, y, CellState.Filled);
        return true;
    }

    private static void RunControllerChecks(Results results)
    {
        // every clue is 4 or 5, so the few marks of these tests never finish a line (finished lines get crosses by themselves)
        NonogramPuzzle puzzle = Create(new[] { "#####", "#####", "#####", "#####", "####." })!;
        var controller = new PuzzleController(puzzle);

        controller.BeginMark(CellState.Filled);
        controller.EndMark(CellState.Filled);
        results.Expect("Marks: 'contains' on an empty cell fills it", puzzle.GetCell(0, 0) == CellState.Filled);

        controller.BeginMark(CellState.Filled);
        controller.EndMark(CellState.Filled);
        results.Expect("Marks: 'contains' again on the same cell clears it", puzzle.GetCell(0, 0) == CellState.Empty);

        controller.BeginMark(CellState.Filled);
        controller.EndMark(CellState.Filled);
        controller.BeginMark(CellState.Crossed);
        controller.EndMark(CellState.Crossed);
        results.Expect("Marks: 'does not contain' on a 'contains' cell replaces it", puzzle.GetCell(0, 0) == CellState.Crossed);

        // dragging with 'contains' from (0, 1) to (3, 1)
        puzzle.Reset();
        controller.MoveCursorTo(0, 1);
        controller.BeginMark(CellState.Filled);
        controller.MoveCursorBy(1, 0);
        controller.MoveCursorBy(1, 0);
        controller.MoveCursorBy(1, 0);
        controller.EndMark(CellState.Filled);
        controller.MoveCursorBy(1, 0);
        results.Expect("Drag: 'contains' marks every cell passed over, and stops when the button is released",
            puzzle.GetCell(0, 1) == CellState.Filled && puzzle.GetCell(1, 1) == CellState.Filled && puzzle.GetCell(2, 1) == CellState.Filled
            && puzzle.GetCell(3, 1) == CellState.Filled && puzzle.GetCell(4, 1) == CellState.Empty);

        // dragging from a marked cell clears only the cells with the same mark
        puzzle.Reset();
        puzzle.SetCell(0, 2, CellState.Filled);
        puzzle.SetCell(1, 2, CellState.Filled);
        puzzle.SetCell(2, 2, CellState.Crossed);
        puzzle.SetCell(3, 2, CellState.Filled);
        controller.MoveCursorTo(0, 2);
        controller.BeginMark(CellState.Filled);
        controller.MoveCursorBy(1, 0);
        controller.MoveCursorBy(1, 0);
        controller.MoveCursorBy(1, 0);
        controller.EndMark(CellState.Filled);
        results.Expect("Drag: starting on a marked cell clears the cells with the same mark and leaves the other mark",
            puzzle.GetCell(0, 2) == CellState.Empty && puzzle.GetCell(1, 2) == CellState.Empty
            && puzzle.GetCell(2, 2) == CellState.Crossed && puzzle.GetCell(3, 2) == CellState.Empty);

        // dragging over the other mark replaces it
        puzzle.Reset();
        puzzle.SetCell(1, 3, CellState.Crossed);
        controller.MoveCursorTo(0, 3);
        controller.BeginMark(CellState.Filled);
        controller.MoveCursorBy(1, 0);
        controller.EndMark(CellState.Filled);
        results.Expect("Drag: 'contains' over a 'does not contain' cell replaces it", puzzle.GetCell(1, 3) == CellState.Filled);

        // the cursor stops at the edges
        controller.MoveCursorTo(0, 0);
        bool movedLeft = controller.MoveCursorBy(-1, 0);
        bool movedUp = controller.MoveCursorBy(0, -1);
        controller.MoveCursorTo(puzzle.Width - 1, puzzle.Height - 1);
        bool movedRight = controller.MoveCursorBy(1, 0);
        bool movedDown = controller.MoveCursorBy(0, 1);
        results.Expect("Cursor: it stops at the four edges and doesn't wrap",
            !movedLeft && !movedUp && !movedRight && !movedDown && controller.CursorX == puzzle.Width - 1 && controller.CursorY == puzzle.Height - 1);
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
