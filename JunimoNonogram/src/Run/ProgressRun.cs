using System;
using System.Collections.Generic;
using JunimoNonogram.Pool;

namespace JunimoNonogram.Run;

/// <summary>
/// One run of Progress Mode: 30 puzzles (5 for each of the 6 levels), drawn when the run starts. It only knows where the player is
/// in the run, and builds the puzzle when it is needed. Nothing of it is saved: leaving the run ends it, and the next one is drawn again.
/// </summary>
internal sealed class ProgressRun
{
    public const int Total = PuzzlePool.Levels * PuzzlePool.PuzzlesPerLevel;

    /// <summary>How many puzzles each level has (the marks next to the level).</summary>
    public const int PuzzlesPerLevelCount = PuzzlePool.PuzzlesPerLevel;

    // how many other puzzles of the level are tried when one of the drawn ones can't be built
    private const int ReplacementTries = 20;

    private readonly PuzzlePool pool;
    private readonly PoolEntry?[] entries;
    private readonly Random random;
    private readonly Action<string> log;
    private readonly HashSet<string> used = new();

    public ProgressRun(PuzzlePool pool, PoolEntry?[] entries, Random random, Action<string> log, int startIndex)
    {
        this.pool = pool;
        this.entries = entries;
        this.random = random;
        this.log = log;
        this.Index = Math.Max(0, Math.Min(Total - 1, startIndex));
        foreach (PoolEntry? entry in entries)
        {
            if (entry is not null)
                this.used.Add(entry.Source);
        }
    }

    /// <summary>The sources of the 30 puzzles of the run, in order (an empty text where a place has no puzzle). It makes a new array, so it is only for saving.</summary>
    public string[] SourcesSnapshot()
    {
        var sources = new string[this.entries.Length];
        for (int i = 0; i < sources.Length; i++)
            sources[i] = this.entries[i]?.Source ?? string.Empty;

        return sources;
    }

    /// <summary>Where the player is in the run, from 0 to 29.</summary>
    public int Index { get; private set; }

    public static int LevelOf(int index) => index / PuzzlePool.PuzzlesPerLevel + 1;

    public static int StepOf(int index) => index % PuzzlePool.PuzzlesPerLevel + 1;

    /// <summary>The current puzzle (null if the place has none).</summary>
    public PoolEntry? Current => this.entries[this.Index];

    /// <summary>The level of the current puzzle, from 1 to 6.</summary>
    public int Level => LevelOf(this.Index);

    /// <summary>The place of the current puzzle in its level, from 1 to 5.</summary>
    public int Step => StepOf(this.Index);

    public bool IsLast => this.Index == Total - 1;

    /// <summary>Goes to the next puzzle. Returns false when the current one is the last.</summary>
    public bool Advance()
    {
        if (this.IsLast)
            return false;

        this.Index++;
        return true;
    }

    /// <summary>
    /// Builds the current puzzle from its sprite. If that fails (the sprite changed, for example), another puzzle of the same level
    /// which isn't in the run takes its place. Returns null if none can be built.
    /// </summary>
    public PuzzleImage? TryLoadCurrent()
    {
        PoolEntry? entry = this.entries[this.Index];
        if (entry is not null)
        {
            PuzzleImage? image = this.pool.Build(entry, this.log);
            if (image is not null)
                return image;
        }

        for (int attempt = 0; attempt < ReplacementTries; attempt++)
        {
            PoolEntry? other = this.pool.PickOther(this.random, this.Level, this.used);
            if (other is null)
                break;

            this.used.Add(other.Source);
            PuzzleImage? image = this.pool.Build(other, this.log);
            if (image is not null)
            {
                this.entries[this.Index] = other;
                return image;
            }
        }

        return null;
    }
}

/// <summary>A run ready to play: the run, and its current puzzle already built.</summary>
internal sealed record RunSetup(ProgressRun Run, PuzzleImage First);
