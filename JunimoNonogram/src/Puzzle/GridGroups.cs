

namespace JunimoNonogram.Puzzle;

/// <summary>
/// How a side of the grid is cut into groups by the thick lines. The groups are as equal as possible, never bigger than 5,
/// and, from a side of 6, never smaller than 3 (a side of 16 is 4, 4, 4, 4 and not 5, 5, 5, 1). The bigger groups come first.
/// </summary>
internal static class GridGroups
{
    private const int MaxGroup = 5;

    /// <summary>The sizes of the groups of a side with this many cells.</summary>
    public static int[] Sizes(int cells)
    {
        int groups = (cells + MaxGroup - 1) / MaxGroup;
        int baseSize = cells / groups;
        int bigger = cells % groups;

        var sizes = new int[groups];
        for (int i = 0; i < groups; i++)
            sizes[i] = i < bigger ? baseSize + 1 : baseSize;

        return sizes;
    }

    /// <summary>The cell numbers where the thick lines are: 0, where each group ends, and so the number of cells at the end.</summary>
    public static int[] Lines(int cells)
    {
        int[] sizes = Sizes(cells);
        var lines = new int[sizes.Length + 1];
        for (int i = 0; i < sizes.Length; i++)
            lines[i + 1] = lines[i] + sizes[i];

        return lines;
    }
}
