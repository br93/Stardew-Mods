using System;
using System.Collections.Generic;
using JunimoNonogram.Pool;
using StardewValley;

namespace JunimoNonogram.Run;

/// <summary>The modes in which a puzzle can be solved. The list of Free Mode shows a mark for each of them.</summary>
internal enum DoneMode
{
    Progress = 0,
    Endless = 1,
    Free = 2
}

/// <summary>
/// Which puzzles the player solved, for each mode, kept in the player's own data (<c>modData</c>, so each save has its own): one text for
/// each mode, with the ids of the puzzles (<see cref="PoolEntry.Source"/>) split by tabs. A puzzle which isn't in the pool any more is simply
/// never asked about. Everything happens when a puzzle is solved or when the list opens, never while drawing.
/// </summary>
internal sealed class PuzzleDoneStore
{
    private const string KeyPrefix = "br93.JunimoNonogram/done-";
    private const string FormatVersion = "1";
    private static readonly string[] ModeNames = { "progress", "endless", "free" };

    private readonly HashSet<string>[] sets = { new(), new(), new() };
    private readonly Farmer? owner;

    /// <param name="owner">The player whose data is written when something changes (null for the checks which run without the game).</param>
    public PuzzleDoneStore(Farmer? owner)
    {
        this.owner = owner;
    }

    /// <summary>Reads the three lists of the player.</summary>
    public static PuzzleDoneStore Load(Farmer player)
    {
        var store = new PuzzleDoneStore(player);
        for (int i = 0; i < store.sets.Length; i++)
        {
            if (player.modData.TryGetValue(KeyPrefix + ModeNames[i], out string? text))
                Parse(text, store.sets[i]);
        }

        return store;
    }

    /// <summary>The text which holds a list of puzzles: the version, then the ids.</summary>
    public static string Serialize(IEnumerable<string> sources) => FormatVersion + "\t" + string.Join("\t", sources);

    /// <summary>Puts the ids of a text made by <see cref="Serialize"/> in the set. A text of another version, or an empty one, gives nothing.</summary>
    public static void Parse(string text, HashSet<string> into)
    {
        string[] parts = text.Split('\t');
        if (parts.Length == 0 || parts[0] != FormatVersion)
            return;

        for (int i = 1; i < parts.Length; i++)
        {
            if (parts[i].Length > 0)
                into.Add(parts[i]);
        }
    }

    public bool IsDone(DoneMode mode, string source) => this.sets[(int)mode].Contains(source);

    /// <summary>True if the puzzle was solved in any mode.</summary>
    public bool IsDoneAny(string source)
    {
        foreach (HashSet<string> set in this.sets)
        {
            if (set.Contains(source))
                return true;
        }

        return false;
    }

    /// <summary>How many of these puzzles were solved in any mode.</summary>
    public int CountDone(IReadOnlyList<PoolEntry> entries)
    {
        int count = 0;
        for (int i = 0; i < entries.Count; i++)
        {
            if (this.IsDoneAny(entries[i].Source))
                count++;
        }

        return count;
    }

    /// <summary>Marks a puzzle as solved in a mode and keeps it in the save. Returns true if it wasn't marked in that mode before.</summary>
    public bool Mark(DoneMode mode, string source)
    {
        if (!this.sets[(int)mode].Add(source))
            return false;

        this.Save(mode);
        return true;
    }

    /// <summary>Marks many puzzles in a mode and keeps the list once (for the test command).</summary>
    public void MarkMany(DoneMode mode, IEnumerable<string> sources)
    {
        foreach (string source in sources)
            this.sets[(int)mode].Add(source);

        this.Save(mode);
    }

    /// <summary>Forgets every puzzle of every mode, and takes the lists out of the save.</summary>
    public void Clear()
    {
        for (int i = 0; i < this.sets.Length; i++)
        {
            this.sets[i].Clear();
            this.owner?.modData.Remove(KeyPrefix + ModeNames[i]);
        }
    }

    private void Save(DoneMode mode)
    {
        if (this.owner is not null)
            this.owner.modData[KeyPrefix + ModeNames[(int)mode]] = Serialize(this.sets[(int)mode]);
    }
}
