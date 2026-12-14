using System;
using System.Collections.Generic;
using System.Globalization;
using StardewValley;
using JunimoNonogram.Pool;

namespace JunimoNonogram.Run;

/// <summary>
/// The saved progress of Progress Mode: the 30 puzzles of the run and the number of the next puzzle (the one after the last solved).
/// It is one text in the player's own data (<c>modData</c>, so each save has its own), written only when a puzzle is solved.
/// The format is the version, the next puzzle (1 to 29) and the 30 sources, split by tabs. If anything doesn't match the puzzle list
/// of the mod (a puzzle is gone, or isn't of the level it was), the progress is not used and the run starts from zero.
/// </summary>
internal static class RunProgressStore
{
    private const string Key = "br93.JunimoNonogram/progress";
    private const string FormatVersion = "1";

    public static string Format(IReadOnlyList<string> sources, int nextIndex)
    {
        return FormatVersion + "\t" + nextIndex.ToString(CultureInfo.InvariantCulture) + "\t" + string.Join("\t", sources);
    }

    /// <summary>Reads the text. It refuses another version, a wrong number of sources, an empty source or a next puzzle outside 1 to 29.</summary>
    public static bool TryParse(string text, out string[] sources, out int nextIndex)
    {
        sources = Array.Empty<string>();
        nextIndex = 0;

        string[] parts = text.Split('\t');
        if (parts.Length != 2 + ProgressRun.Total || parts[0] != FormatVersion)
            return false;

        if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out nextIndex) || nextIndex < 1 || nextIndex >= ProgressRun.Total)
            return false;

        var found = new string[ProgressRun.Total];
        for (int i = 0; i < found.Length; i++)
        {
            if (parts[2 + i].Length == 0)
                return false;

            found[i] = parts[2 + i];
        }

        sources = found;
        return true;
    }

    /// <summary>Finds the puzzles of a saved text in the list. False if any is missing or is of another level than its place.</summary>
    public static bool Resolve(string text, PuzzlePool pool, out PoolEntry?[] entries, out int nextIndex)
    {
        entries = Array.Empty<PoolEntry?>();
        if (!TryParse(text, out string[] sources, out nextIndex))
            return false;

        var found = new PoolEntry?[sources.Length];
        for (int i = 0; i < sources.Length; i++)
        {
            if (!pool.TryGetBySource(sources[i], out PoolEntry? entry) || entry is null || entry.Level != ProgressRun.LevelOf(i))
                return false;

            found[i] = entry;
        }

        entries = found;
        return true;
    }

    /// <summary>The saved run of this player, if there is one which still matches the puzzle list. A saved text which doesn't match is erased (and the log says so).</summary>
    public static bool TryLoad(Farmer player, PuzzlePool pool, Action<string> log, out PoolEntry?[] entries, out int nextIndex)
    {
        entries = Array.Empty<PoolEntry?>();
        nextIndex = 0;
        if (!player.modData.TryGetValue(Key, out string? text) || string.IsNullOrEmpty(text))
            return false;

        if (Resolve(text, pool, out entries, out nextIndex))
            return true;

        log("The saved Progress Mode run doesn't match the list of puzzles (it changed), so it was erased and the run starts from zero.");
        Clear(player);
        return false;
    }

    /// <summary>Saves the run: the next puzzle is the one after the current one (which was just solved).</summary>
    public static void Save(Farmer player, ProgressRun run)
    {
        int next = run.Index + 1;
        if (next >= ProgressRun.Total)
        {
            Clear(player);
            return;
        }

        player.modData[Key] = Format(run.SourcesSnapshot(), next);
    }

    public static void Clear(Farmer player)
    {
        player.modData.Remove(Key);
    }

    /// <summary>For the test command: what is saved, in words.</summary>
    public static string Describe(Farmer player)
    {
        if (!player.modData.TryGetValue(Key, out string? text) || string.IsNullOrEmpty(text))
            return "No saved progress.";

        if (!TryParse(text, out _, out int next))
            return "There is a saved text, but it isn't valid (it would be erased when the machine opens).";

        return $"Saved progress: the next puzzle is {next + 1} of {ProgressRun.Total} (level {ProgressRun.LevelOf(next)}, place {ProgressRun.StepOf(next)}).";
    }

    /// <summary>For the test command: saves a text which can't match the puzzle list, to test that the run then starts from zero.</summary>
    public static void SaveBroken(Farmer player)
    {
        var sources = new string[ProgressRun.Total];
        for (int i = 0; i < sources.Length; i++)
            sources[i] = "(O)NoSuchPuzzle" + i.ToString(CultureInfo.InvariantCulture);

        player.modData[Key] = Format(sources, 5);
    }
}
