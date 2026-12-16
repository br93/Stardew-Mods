using System;
using System.Collections.Generic;
using JunimoNonogram.Pool;

namespace JunimoNonogram.Run;

/// <summary>
/// One run of Endless Mode: puzzles of any level, all with the same chance, and none twice until all of them were played. It keeps the
/// number of the current puzzle, the score of the run and the best score of the save. Nothing of the run is saved: leaving ends it,
/// and the next run starts from zero.
/// </summary>
internal sealed class EndlessRun
{
    private readonly PuzzlePool pool;
    private readonly Random random;
    private readonly Action<string> log;

    // the puzzles of levels 1 to 6; the first <drawn> places hold the ones already drawn in this round
    private readonly List<PoolEntry> order;
    private int drawn;

    /// <param name="best">The best score kept in the save.</param>
    /// <param name="startScore">The score the run starts with (only the test command uses more than 0).</param>
    /// <param name="startNumber">The number of the first puzzle (1 in a normal run).</param>
    public EndlessRun(PuzzlePool pool, Random random, Action<string> log, int best, int startScore = 0, int startNumber = 1)
    {
        this.pool = pool;
        this.random = random;
        this.log = log;
        this.order = new List<PoolEntry>(pool.Count);
        foreach (PoolEntry entry in pool.All)
        {
            if (entry.Level >= 1)
                this.order.Add(entry);
        }

        this.Number = Math.Max(1, startNumber) - 1;
        this.Score = Math.Max(0, startScore);
        this.Best = Math.Max(best, this.Score);
    }

    /// <summary>The current puzzle: the last one which was built (null before the first one is loaded).</summary>
    public PoolEntry? Current { get; private set; }

    /// <summary>The number of the current puzzle in the run, from 1 (0 before the first one is loaded).</summary>
    public int Number { get; private set; }

    /// <summary>The points of the run.</summary>
    public int Score { get; private set; }

    /// <summary>The best score: the one kept in the save, or the score of this run if it is higher.</summary>
    public int Best { get; private set; }

    /// <summary>How many puzzles of the run were solved.</summary>
    public int Solved { get; private set; }

    /// <summary>True when the current puzzle is worth double.</summary>
    public bool IsDouble => EndlessScore.IsDouble(this.Number);

    /// <summary>Counts a puzzle: the number goes up by one.</summary>
    public void NextNumber() => this.Number++;

    /// <summary>
    /// The next puzzle of the draw, or null if the list has none. It is a partial shuffle: each draw swaps a random puzzle which wasn't drawn
    /// to the next place. When all were drawn, a new round starts.
    /// </summary>
    public PoolEntry? PickNext()
    {
        if (this.order.Count == 0)
            return null;

        if (this.drawn >= this.order.Count)
            this.drawn = 0;

        int j = this.random.Next(this.drawn, this.order.Count);
        (this.order[this.drawn], this.order[j]) = (this.order[j], this.order[this.drawn]);
        return this.order[this.drawn++];
    }

    /// <summary>
    /// Goes to the next puzzle and builds it from its sprite. A puzzle which can't be built is skipped, and the next one is tried.
    /// Returns null if none of them can be built.
    /// </summary>
    public PuzzleImage? TryLoadNext()
    {
        this.NextNumber();
        for (int attempt = 0; attempt < this.order.Count; attempt++)
        {
            PoolEntry? entry = this.PickNext();
            if (entry is null)
                break;

            PuzzleImage? image = this.pool.Build(entry, this.log);
            if (image is not null)
            {
                this.Current = entry;
                return image;
            }
        }

        return null;
    }

    /// <summary>Adds the points of the current puzzle, solved now, and returns them.</summary>
    public int AddSolved(int cells)
    {
        int gained = EndlessScore.PointsFor(cells, this.Number);
        this.Score += gained;
        this.Solved++;
        if (this.Score > this.Best)
            this.Best = this.Score;

        return gained;
    }
}
