using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using JunimoNonogram.Patches;
using JunimoNonogram.Pool;
using JunimoNonogram.Puzzle;
using JunimoNonogram.Run;
using JunimoNonogram.Screen;

namespace JunimoNonogram.Testing;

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

        // 9d. the 30 puzzles of a Progress Mode run
        RunProgressRunChecks(results);

        RunEndlessChecks(results);
        RunFreeModeChecks(results);

        // 10. how a sprite becomes cells
        RunSpriteCutChecks(results);

        // 11. the question of the machines
        RunMachineChecks(results);

        // 12. the keys of the player
        RunKeyChecks(results);

        // 13. puzzles with nothing to cross
        RunNothingToCrossChecks(results);

        results.Finish();
    }

    private static void RunKeyChecks(Results results)
    {
        var defaults = new[] { new[] { Keys.C }, new[] { Keys.X }, new[] { Keys.Enter }, new[] { Keys.E } };
        var reserved = new[] { Keys.W, Keys.A, Keys.S, Keys.D, Keys.Up, Keys.Down, Keys.Left, Keys.Right };
        var store = new MemoryKeyStore();
        var bindings = new KeyBindings(store, defaults, reserved);
        bool startsAsTheGame = bindings.KeysFor(KeyAction.Contains)[0] == Keys.C && bindings.PadFor(KeyAction.Contains) == Buttons.X
            && bindings.PadFor(KeyAction.NotContains) == Buttons.A && bindings.PadFor(KeyAction.Finish) == Buttons.Y && bindings.PadFor(KeyAction.Leave) == Buttons.B
            && store.Values.Count == 0;

        KeyAction? free = bindings.AssignKey(KeyAction.Contains, Keys.Q);
        KeyAction? swapped = bindings.AssignKey(KeyAction.NotContains, Keys.Q);
        results.Expect("Keys: they start as the game's, a key nobody has is given, and a key which another action has makes the two swap",
            startsAsTheGame && free is null && swapped == KeyAction.Contains && bindings.KeysFor(KeyAction.NotContains)[0] == Keys.Q
            && bindings.KeysFor(KeyAction.Contains)[0] == Keys.X);

        KeyAction? padSwapped = bindings.AssignPad(KeyAction.Contains, Buttons.A);
        bool padOk = padSwapped == KeyAction.NotContains && bindings.PadFor(KeyAction.Contains) == Buttons.A && bindings.PadFor(KeyAction.NotContains) == Buttons.X;
        bool allowedOk = !bindings.IsKeyAllowed(Keys.Escape) && !bindings.IsKeyAllowed(Keys.W) && !bindings.IsKeyAllowed(Keys.None) && bindings.IsKeyAllowed(Keys.F)
            && !KeyBindings.IsPadAllowed(Buttons.Start) && !KeyBindings.IsPadAllowed(Buttons.DPadUp) && KeyBindings.IsPadAllowed(Buttons.LeftShoulder);
        bindings.Reset();
        results.Expect("Keys: a gamepad button swaps the same way, Esc, the movement keys, Start and the D-pad are refused, and Reset goes back to the game's keys and keeps nothing",
            padOk && allowedOk && bindings.KeysFor(KeyAction.Contains)[0] == Keys.C && bindings.PadFor(KeyAction.Contains) == Buttons.X && store.Values.Count == 0);

        bindings.AssignKey(KeyAction.Finish, Keys.F);
        store.Set("br93.JunimoNonogram/keys/leave/key", "Escape");
        store.Set("br93.JunimoNonogram/keys/contains/pad", "Start");
        store.Set("br93.JunimoNonogram/keys/not-contains/key", "banana");
        var again = new KeyBindings(store, defaults, reserved);
        results.Expect("Keys: a choice is read again from the save, and a text which is not a key or a button which can't be used is ignored",
            again.KeysFor(KeyAction.Finish)[0] == Keys.F && again.KeysFor(KeyAction.Leave)[0] == Keys.E && again.PadFor(KeyAction.Contains) == Buttons.X
            && again.KeysFor(KeyAction.NotContains)[0] == Keys.X);
    }

    private static void RunMachineChecks(Results results)
    {
        var machine = new[] { new StardewValley.Response("Progress", "P"), new StardewValley.Response("Endless", "E"), new StardewValley.Response("Exit", "X") };
        StardewValley.Response[] withFree = MachinePatch.WithExtras(machine, "Free Mode", "Change Keys");
        results.Expect("Machine: the question gets \"Free Mode\" and \"Change Keys\" between Endless Mode and Exit (Progress, Endless, Free, Keys, Exit)",
            withFree.Length == 5 && withFree[0].responseKey == "Progress" && withFree[1].responseKey == "Endless" && withFree[2].responseKey == "Free"
            && withFree[2].responseText == "Free Mode" && withFree[3].responseKey == "Keys" && withFree[3].responseText == "Change Keys"
            && withFree[4].responseKey == "Exit" && machine.Length == 3);

        var other = new[] { new StardewValley.Response("Yes", "Y"), new StardewValley.Response("No", "N") };
        StardewValley.Response[] again = MachinePatch.WithExtras(withFree, "Free Mode", "Change Keys");
        results.Expect("Machine: other questions are left alone, and a question which already has Free Mode doesn't get a second one",
            ReferenceEquals(MachinePatch.WithExtras(other, "Free Mode", "Change Keys"), other) && ReferenceEquals(again, withFree));
    }

    private static void RunNothingToCrossChecks(Results results)
    {
        NonogramPuzzle? holes = Create(TestPuzzles.Holes);
        NonogramPuzzle? cross = Create(TestPuzzles.Cross);
        NonogramPuzzle? frame = Create(TestPuzzles.Frame);
        NonogramPuzzle? dots = Create(new[] { "#.#", "...", "#.#" });
        results.Expect("Nothing to cross: puzzles where the lines of zeros take every unfilled cell (the holes, and four dots) are found, the cross and the frame are not",
            holes is not null && holes.HasNothingToCross && dots is not null && dots.HasNothingToCross
            && cross is not null && !cross.HasNothingToCross && frame is not null && !frame.HasNothingToCross);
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

    private static List<PoolEntry> MakeEntries(int perLevel)
    {
        var list = new List<PoolEntry>();
        for (int level = 1; level <= PuzzlePool.Levels; level++)
        {
            for (int i = 0; i < perLevel; i++)
            {
                // different clue counts inside a level, in no order
                list.Add(new PoolEntry { Source = $"s{level}_{i}", Level = level, ClueCount = (i * 7) % 8 + level });
            }
        }

        return list;
    }

    private static void RunFreeModeChecks(Results results)
    {
        // levels 1 to 3 with three puzzles each, in no order, plus a puzzle of level 0 and one of level 7 which the list leaves out
        var entries = new List<PoolEntry>();
        string[] names = { "banana", "Apple", "cherry" };
        for (int level = 3; level >= 1; level--)
        {
            for (int i = 0; i < names.Length; i++)
                entries.Add(new PoolEntry { Source = $"f{level}_{i}", Name = names[i], Level = level });
        }

        entries.Add(new PoolEntry { Source = "f_zero", Name = "Zero", Level = 0 });
        entries.Add(new PoolEntry { Source = "f_seven", Name = "Seven", Level = 7 });

        FreeRow[] rows = FreeListState.BuildRows(entries);
        results.Expect("Free Mode: the list has the title of each level and its puzzles by name, ignoring the case, and leaves out other levels",
            rows.Length == 12 && rows[0].IsHeader && rows[0].Level == 1 && rows[1].Entry!.Name == "Apple" && rows[2].Entry!.Name == "banana"
            && rows[3].Entry!.Name == "cherry" && rows[4].IsHeader && rows[4].Level == 2 && rows[8].IsHeader && rows[8].Level == 3
            && FreeListState.FirstPuzzle(rows)!.Source == "f1_1");

        var state = new FreeListState(rows);
        state.SetVisible(4);
        bool startsOnPuzzle = state.Selected == 1 && state.Top == 0;
        state.Move(1);
        state.Move(1);
        bool skipsTitle = state.Selected == 3;
        state.Move(1);
        results.Expect("Free Mode: up and down skip the titles of the levels, and the chosen line starts on the first puzzle",
            startsOnPuzzle && skipsTitle && state.Selected == 5 && !new FreeListState(rows).Move(-1));

        state.End();
        int endSelected = state.Selected;
        int endTop = state.Top;
        state.Home();
        results.Expect("Free Mode: End goes to the last puzzle with it in view, and Home goes back to the first",
            endSelected == rows.Length - 1 && endTop == rows.Length - 4 && state.Selected == 1 && state.Top == 0);

        state.Page(1);
        results.Expect("Free Mode: a page down moves by the lines shown and never rests on a title", state.Selected == 5 && !rows[state.Selected].IsHeader && state.Selected >= state.Top && state.Selected < state.Top + 4);

        state.Scroll(5);
        bool inside = state.Selected >= state.Top && state.Selected < state.Top + state.Visible && !rows[state.Selected].IsHeader;
        state.SetTopFromFraction(1f);
        bool atEnd = state.Top == state.MaxTop;
        state.SetTopFromFraction(0f);
        results.Expect("Free Mode: scrolling keeps the chosen line in view, and the scroll bar goes from the start to the end",
            inside && atEnd && state.Top == 0 && state.Selected >= state.Top && state.Selected < state.Top + state.Visible);

        results.Expect("Free Mode: pointing at a title or at an empty place chooses nothing, and pointing at a puzzle chooses it",
            !state.SelectShown(0) && state.SelectShown(2) && state.Selected == state.Top + 2 && !state.SelectShown(4) && !state.SelectShown(-1));

        var store = new PuzzleDoneStore(null);
        bool first = store.Mark(DoneMode.Free, "f1_0");
        bool again = store.Mark(DoneMode.Free, "f1_0");
        store.Mark(DoneMode.Progress, "f1_1");
        results.Expect("Free Mode: a puzzle is marked once for each mode, and the marks are not mixed between modes",
            first && !again && store.IsDone(DoneMode.Free, "f1_0") && !store.IsDone(DoneMode.Endless, "f1_0")
            && store.IsDone(DoneMode.Progress, "f1_1") && !store.IsDone(DoneMode.Free, "f1_1"));

        var back = new HashSet<string>();
        PuzzleDoneStore.Parse(PuzzleDoneStore.Serialize(new[] { "(O)114", "(T)Lantern", "f1_0" }), back);
        var other = new HashSet<string>();
        PuzzleDoneStore.Parse("9\tf1_0", other);
        var empty = new HashSet<string>();
        PuzzleDoneStore.Parse(PuzzleDoneStore.Serialize(Array.Empty<string>()), empty);
        results.Expect("Free Mode: the saved list of a mode is read back as it was, and a list of another version or an empty one gives nothing",
            back.Count == 3 && back.Contains("(T)Lantern") && other.Count == 0 && empty.Count == 0);

        var pool = new List<PoolEntry>(entries.GetRange(0, 9));
        var all = new PuzzleDoneStore(null);
        for (int i = 0; i < pool.Count; i++)
            all.Mark((DoneMode)(i % 3), pool[i].Source);

        int partial = all.CountDone(pool);
        var missing = new PuzzleDoneStore(null);
        for (int i = 0; i < pool.Count - 1; i++)
            missing.Mark(DoneMode.Free, pool[i].Source);

        results.Expect("Free Mode: the puzzles solved in any mode are counted together, and the achievement needs all of them",
            partial == 9 && all.CountDone(pool) >= pool.Count && missing.CountDone(pool) == 8 && missing.CountDone(pool) < pool.Count);

        // the tab "To do": level 1 solved in the three modes, and "Apple" of level 2 solved in Free Mode
        var tabStore = new PuzzleDoneStore(null);
        tabStore.Mark(DoneMode.Progress, "f1_0");
        tabStore.Mark(DoneMode.Endless, "f1_1");
        tabStore.Mark(DoneMode.Free, "f1_2");
        tabStore.Mark(DoneMode.Free, "f2_1");
        var pending = new List<PoolEntry>();
        foreach (PoolEntry entry in pool)
        {
            if (!tabStore.IsDoneAny(entry.Source))
                pending.Add(entry);
        }

        FreeRow[] todoRows = FreeListState.BuildRows(pending);
        results.Expect("Free Mode, tab To do: only what was not solved in any mode is listed, and a level with nothing left has no title",
            todoRows.Length == 7 && todoRows[0].IsHeader && todoRows[0].Level == 2 && todoRows[1].Entry!.Name == "banana"
            && todoRows[3].IsHeader && todoRows[3].Level == 3 && FreeListState.BuildRows(new List<PoolEntry>()).Length == 0);

        var todo = new FreeListState(todoRows);
        todo.SetVisible(4);
        todo.Restore(new PoolEntry { Source = "f2_1", Name = "Apple", Level = 2 }, 2);
        bool nextOne = todo.Selected == 1 && todo.Top == 0;
        todo.Restore(todoRows[6].Entry!, 2);
        bool stays = todo.Selected == 6 && todo.Top <= todo.Selected && todo.Selected < todo.Top + 4;
        todo.Restore(new PoolEntry { Source = "f9", Name = "zzz", Level = 3 }, 0);
        results.Expect("Free Mode, tab To do: after a puzzle leaves the list the chosen line is the next puzzle (or the last one), and one which stays is kept, in view",
            nextOne && stays && todo.Selected == 6 && todo.Selected >= todo.Top && todo.Selected < todo.Top + 4);

        var nothing = new FreeListState(FreeListState.BuildRows(new List<PoolEntry>()));
        nothing.SetVisible(4);
        nothing.Page(1);
        nothing.Home();
        nothing.End();
        nothing.Restore(new PoolEntry { Source = "x", Name = "x", Level = 1 }, 1);
        results.Expect("Free Mode, tab To do: an empty list (everything solved) has no puzzle and the keys do nothing wrong",
            !nothing.HasPuzzles && nothing.Rows.Length == 0 && !nothing.Move(1) && !nothing.SelectShown(0) && nothing.Top == 0);
    }

    private static void RunEndlessChecks(Results results)
    {
        results.Expect("Endless: 5 points for each cell, double on the puzzles 10, 20 and 30 (a 10 x 10 puzzle gives 500, or 1,000 as the 10th)",
            EndlessScore.PointsFor(100, 1) == 500 && EndlessScore.PointsFor(100, 9) == 500 && EndlessScore.PointsFor(100, 10) == 1000
            && EndlessScore.PointsFor(100, 11) == 500 && EndlessScore.PointsFor(25, 20) == 250 && EndlessScore.PointsFor(25, 30) == 250);
        results.Expect("Endless: only the numbers 10, 20, 30... are double",
            !EndlessScore.IsDouble(0) && !EndlessScore.IsDouble(1) && !EndlessScore.IsDouble(9) && EndlessScore.IsDouble(10)
            && !EndlessScore.IsDouble(15) && EndlessScore.IsDouble(20) && EndlessScore.IsDouble(100));
        results.Expect("Endless: the score is written with the thousands apart (1,240)", EndlessScore.Format(1240) == "1,240" && EndlessScore.Format(0) == "0");
        results.Expect("Endless: the track changes every 5 puzzles, in the order of the kart, and starts again after the 8th",
            MinigameMusic.CueForEndless(1, 0) == "EarthMine" && MinigameMusic.CueForEndless(5, 0) == "EarthMine"
            && MinigameMusic.CueForEndless(6, 0) == "FrostMine" && MinigameMusic.CueForEndless(11, 0) == "junimoKart_whaleMusic"
            && MinigameMusic.CueForEndless(31, 0) == "tribal" && MinigameMusic.CueForEndless(35, 0) == "tribal"
            && MinigameMusic.CueForEndless(36, 0) == "nightTime" && MinigameMusic.CueForEndless(40, 0) == "nightTime"
            && MinigameMusic.CueForEndless(41, 0) == "EarthMine");
        results.Expect("Endless: from 40,000 points the bonus track plays, and from 45,000 the second one",
            MinigameMusic.CueForEndless(3, 39999) == "EarthMine" && MinigameMusic.CueForEndless(3, 40000) == "tribal"
            && MinigameMusic.CueForEndless(3, 44999) == "tribal" && MinigameMusic.CueForEndless(3, 45000) == "Upper_Ambient");

        var entries = MakeEntries(8);
        entries.Add(new PoolEntry { Source = "free_only", Level = 0, ClueCount = 3 });
        PuzzlePool pool = PuzzlePool.FromEntries(entries);
        var run = new EndlessRun(pool, new Random(11), _ => { }, 0);
        var seen = new HashSet<string>();
        bool repeated = false;
        bool freeOnly = false;
        int total = PuzzlePool.Levels * 8;
        for (int i = 0; i < total; i++)
        {
            PoolEntry? entry = run.PickNext();
            if (entry is null || !seen.Add(entry.Source))
                repeated = true;
            else if (entry.Level == 0)
                freeOnly = true;
        }

        results.Expect("Endless: the draw gives each puzzle once before any repeats", !repeated && seen.Count == total);
        results.Expect("Endless: puzzles of level 0, if a list has any, are never drawn", !freeOnly && !seen.Contains("free_only"));
        PoolEntry? again = run.PickNext();
        results.Expect("Endless: when all were drawn a new round starts", again is not null && seen.Contains(again.Source));

        var scores = new List<KeyValuePair<string, int>>
        {
            new("Vincent", 250), new("Lewis", 50000), new("Sam", 10000), new("Abigail", 5000), new("Shane", 25000), new("You", 7000)
        };
        List<BoardRow> top = EndlessBoard.TopRows(scores, EndlessBoard.Rows);
        results.Expect("Board: the 5 best lines come highest first, with the places from 1 (Lewis 50000, Shane 25000, Sam 10000, You 7000, Abigail 5000)",
            top.Count == 5 && top[0] == new BoardRow(1, "Lewis", 50000) && top[1].Name == "Shane" && top[2].Name == "Sam"
            && top[3] == new BoardRow(4, "You", 7000) && top[4] == new BoardRow(5, "Abigail", 5000));
        results.Expect("Board: a score is a new top only if it is higher than all the others (and the board isn't empty)",
            EndlessBoard.IsNewTop(scores, 50001) && !EndlessBoard.IsNewTop(scores, 50000) && !EndlessBoard.IsNewTop(scores, 100)
            && !EndlessBoard.IsNewTop(new List<KeyValuePair<string, int>>(), 100));
        results.Expect("Board: the villagers' scores for an empty board are the ones of Junimo Kart",
            EndlessBoard.Seeds.Length == 5 && EndlessBoard.Seeds[0] == ("Lewis", 50000) && EndlessBoard.Seeds[4] == ("Vincent", 250));

        var scoring = new EndlessRun(pool, new Random(3), _ => { }, 700, 0, 9);
        scoring.NextNumber();
        int gainedNine = scoring.AddSolved(100);
        scoring.NextNumber();
        int gainedTen = scoring.AddSolved(100);
        results.Expect("Endless: the score follows the solved puzzles (from the 9th: +500, then the 10th: +1,000) and the best score rises with it",
            scoring.Number == 10 && gainedNine == 500 && gainedTen == 1000 && scoring.Score == 1500 && scoring.Best == 1500 && scoring.Solved == 2);

        var behind = new EndlessRun(pool, new Random(5), _ => { }, 5000);
        behind.NextNumber();
        behind.AddSolved(100);
        results.Expect("Endless: a run below the best score leaves the best as it was", behind.Score == 500 && behind.Best == 5000);
    }

    private static void RunProgressRunChecks(Results results)
    {
        results.Expect("Run: the puzzles 0, 4, 5 and 29 are level 1 place 1, level 1 place 5, level 2 place 1 and level 6 place 5",
            ProgressRun.LevelOf(0) == 1 && ProgressRun.StepOf(0) == 1 && ProgressRun.LevelOf(4) == 1 && ProgressRun.StepOf(4) == 5
            && ProgressRun.LevelOf(5) == 2 && ProgressRun.StepOf(5) == 1 && ProgressRun.LevelOf(29) == 6 && ProgressRun.StepOf(29) == 5);

        PuzzlePool pool = PuzzlePool.FromEntries(MakeEntries(8));
        var random = new Random(7);
        PoolEntry?[] drawn = pool.DrawProgressRun(random, null);

        bool shape = drawn.Length == ProgressRun.Total;
        var sources = new HashSet<string>();
        bool sorted = true;
        for (int i = 0; i < drawn.Length && shape; i++)
        {
            PoolEntry? entry = drawn[i];
            if (entry is null || entry.Level != ProgressRun.LevelOf(i))
            {
                shape = false;
                break;
            }

            sources.Add(entry.Source);
            if (i % PuzzlePool.PuzzlesPerLevel != 0 && drawn[i - 1]!.ClueCount > entry.ClueCount)
                sorted = false;
        }

        results.Expect("Run: the draw gives 30 puzzles, and the 5 of each place belong to that level", shape);
        results.Expect("Run: the 30 puzzles of a draw are all different", sources.Count == ProgressRun.Total);
        results.Expect("Run: inside each level the 5 puzzles go from the fewest clues to the most", sorted);

        var avoid = new HashSet<string>();
        for (int level = 1; level <= PuzzlePool.Levels; level++)
        {
            for (int i = 0; i < 3; i++)
                avoid.Add($"s{level}_{i}");
        }

        PoolEntry?[] other = pool.DrawProgressRun(random, avoid);
        bool noneAvoided = true;
        foreach (PoolEntry? entry in other)
            noneAvoided &= entry is not null && !avoid.Contains(entry.Source);
        results.Expect("Run: puzzles of the last run are left out when each level has 5 others", noneAvoided);

        PuzzlePool smallPool = PuzzlePool.FromEntries(MakeEntries(6));
        PoolEntry?[] forced = smallPool.DrawProgressRun(random, avoid);
        var forcedSources = new HashSet<string>();
        bool complete = true;
        foreach (PoolEntry? entry in forced)
        {
            complete &= entry is not null;
            if (entry is not null)
                forcedSources.Add(entry.Source);
        }

        results.Expect("Run: when a level has fewer than 5 others, puzzles of the last run are used again and the run is still 30 different puzzles", complete && forcedSources.Count == ProgressRun.Total);

        bool fixedLevels = MinigameMusic.CueForLevel(1, random) == "EarthMine" && MinigameMusic.CueForLevel(2, random) == "FrostMine"
            && MinigameMusic.CueForLevel(4, random) == "junimoKart_ghostMusic" && MinigameMusic.CueForLevel(6, random) == "nightTime";
        results.Expect("Music: levels 1, 2, 4 and 6 always have the track of the kart (mine, frozen mine, ghost ship, sunset)", fixedLevels);

        bool slime = false;
        bool whale = false;
        bool mushroom = false;
        bool lava = false;
        bool onlyThose = true;
        for (int i = 0; i < 60; i++)
        {
            string three = MinigameMusic.CueForLevel(3, random);
            string five = MinigameMusic.CueForLevel(5, random);
            slime |= three == "junimoKart_slimeMusic";
            whale |= three == "junimoKart_whaleMusic";
            mushroom |= five == "junimoKart_mushroomMusic";
            lava |= five == "tribal";
            onlyThose &= (three == "junimoKart_slimeMusic" || three == "junimoKart_whaleMusic") && (five == "junimoKart_mushroomMusic" || five == "tribal");
        }

        results.Expect("Music: level 3 is the slime or the whale track and level 5 the mushroom or the lava one, and 60 draws gave both of each", slime && whale && mushroom && lava && onlyThose);

        var run = new ProgressRun(pool, drawn, random, _ => { }, 0);
        int advanced = 0;
        while (run.Advance())
            advanced++;
        results.Expect("Run: it advances 29 times and then stops at level 6 place 5, the last puzzle", advanced == 29 && run.IsLast && run.Level == 6 && run.Step == 5 && !run.Advance());

        // the saved run
        string saved = RunProgressStore.Format(new ProgressRun(pool, drawn, random, _ => { }, 0).SourcesSnapshot(), 7);
        bool parsed = RunProgressStore.TryParse(saved, out string[] savedSources, out int savedNext);
        results.Expect("Saved run: the text keeps the next puzzle (7) and the 30 sources, and reads back the same",
            parsed && savedNext == 7 && savedSources.Length == ProgressRun.Total && savedSources[0] == drawn[0]!.Source && savedSources[29] == drawn[29]!.Source);

        string[] parts = saved.Split('\t');
        string wrongVersion = "2" + saved.Substring(1);
        string noNext = RunProgressStore.Format(new ProgressRun(pool, drawn, random, _ => { }, 0).SourcesSnapshot(), 0);
        string tooShort = string.Join("\t", parts, 0, parts.Length - 1);
        results.Expect("Saved run: another version, a next puzzle of 0, or 29 sources are refused",
            !RunProgressStore.TryParse(wrongVersion, out _, out _) && !RunProgressStore.TryParse(noNext, out _, out _) && !RunProgressStore.TryParse(tooShort, out _, out _));

        bool resolved = RunProgressStore.Resolve(saved, pool, out PoolEntry?[] savedEntries, out int resolvedNext);
        results.Expect("Saved run: with the same list of puzzles it finds all 30 and the next puzzle", resolved && resolvedNext == 7 && savedEntries.Length == ProgressRun.Total && savedEntries[12] == drawn[12]);

        PuzzlePool changedPool = PuzzlePool.FromEntries(MakeEntries(2));
        parts[2 + 20] = "s1_0";
        results.Expect("Saved run: a puzzle which is gone from the list, or is of another level than its place, makes it refuse the whole run",
            !RunProgressStore.Resolve(saved, changedPool, out _, out _) && !RunProgressStore.Resolve(string.Join("\t", parts), pool, out _, out _));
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
