using System;
using System.Text;
using JunimoNonogram.Puzzle;

namespace JunimoNonogram.Testing;

/// <summary>
/// Plain shapes used to test the mod (the logic checks and the test screens). They are not game art and they aren't
/// part of the puzzles of the game.
/// </summary>
internal static class TestPuzzles
{
    public static readonly string[] Cross =
    {
        "..#..",
        "..#..",
        "#####",
        "..#..",
        "..#.."
    };

    public static readonly string[] Frame =
    {
        "##########",
        "#........#",
        "#.######.#",
        "#........#",
        "##########"
    };

    /// <summary>A border around an empty grid.</summary>
    public static string[] MakeFrame(int width, int height)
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

    /// <summary>A checkerboard: every line has the most clues a line can have (13 in a line of 25).</summary>
    public static string[] MakeCheckerboard(int width, int height)
    {
        var rows = new string[height];
        for (int y = 0; y < height; y++)
        {
            var row = new StringBuilder(width);
            for (int x = 0; x < width; x++)
                row.Append((x + y) % 2 == 0 ? '#' : '.');

            rows[y] = row.ToString();
        }

        return rows;
    }

    /// <summary>
    /// Two numbers with two digits in every other row ("11 11"), many clues in the columns (13 each), and lines with
    /// nothing (clue 0).
    /// </summary>
    public static string[] MakeWideNumbers()
    {
        var rows = new string[NonogramPuzzle.MaxSize];
        for (int y = 0; y < rows.Length; y++)
            rows[y] = y % 2 == 0 ? "###########.###########.." : new string('.', NonogramPuzzle.MaxSize);

        return rows;
    }

    /// <summary>A small puzzle whose middle row and middle column have the clue 0.</summary>
    public static readonly string[] Holes = { "##.##", "##.##", ".....", "##.##", "##.##" };

    /// <summary>Builds the test puzzle with this name: "cross", "frame", "holes", "big", "dense" or "wide". The display name is only for tests.</summary>
    public static bool TryCreate(string name, out NonogramPuzzle? puzzle, out string displayName)
    {
        string[] rows;
        switch (name.ToLowerInvariant())
        {
            case "cross":
                rows = Cross;
                displayName = "Cross (5 x 5)";
                break;

            case "frame":
                rows = Frame;
                displayName = "Frame (10 x 5)";
                break;

            case "big":
                rows = MakeFrame(NonogramPuzzle.MaxSize, NonogramPuzzle.MaxSize);
                displayName = "Frame (25 x 25)";
                break;

            case "dense":
                rows = MakeCheckerboard(NonogramPuzzle.MaxSize, NonogramPuzzle.MaxSize);
                displayName = "Checkerboard (25 x 25, 13 clues per line)";
                break;

            case "holes":
                rows = Holes;
                displayName = "Holes (5 x 5, an empty row and an empty column)";
                break;

            case "wide":
                rows = MakeWideNumbers();
                displayName = "Wide numbers (25 x 25)";
                break;

            default:
                puzzle = null;
                displayName = string.Empty;
                return false;
        }

        return NonogramPuzzle.TryCreate(rows, out puzzle, out _);
    }

    /// <summary>Marks some cells of the first two rows, only to see how the marks are drawn. They aren't the answer.</summary>
    public static void ApplyDemoMarks(NonogramPuzzle puzzle)
    {
        for (int y = 0; y < Math.Min(2, puzzle.Height); y++)
        {
            for (int x = 0; x < puzzle.Width; x++)
            {
                bool filled = (x + y) % 2 == 0;
                puzzle.SetCell(x, y, filled ? CellState.Filled : CellState.Crossed);
            }
        }
    }
}
