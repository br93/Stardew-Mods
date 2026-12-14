using System.Globalization;

namespace JunimoNonogram.Run;

/// <summary>The points of Endless Mode: 5 for each cell of a solved puzzle, and double for the 10th puzzle of the run, the 20th and so on.</summary>
internal static class EndlessScore
{
    public const int PointsPerCell = 5;

    /// <summary>Every this many puzzles of a run, the puzzle is worth double.</summary>
    public const int DoubleEvery = 10;

    /// <summary>From this score the music of the run changes to the first bonus track (80% of the 50,000 points of Mr. Qi's order).</summary>
    public const int FirstBonusScore = 40000;

    /// <summary>From this score the music of the run changes to the second bonus track.</summary>
    public const int SecondBonusScore = 45000;

    /// <summary>True for the puzzles of a run which are worth double. The numbers go from 1.</summary>
    public static bool IsDouble(int number) => number > 0 && number % DoubleEvery == 0;

    /// <summary>The points of a solved puzzle: its cells (width x height), the number of the puzzle in the run.</summary>
    public static int PointsFor(int cells, int number) => cells * PointsPerCell * (IsDouble(number) ? 2 : 1);

    /// <summary>A number with the thousands apart, like 1,240.</summary>
    public static string Format(int value) => value.ToString("N0", CultureInfo.InvariantCulture);
}
