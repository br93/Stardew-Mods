using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;

namespace JunimoNonogram;

/// <summary>One puzzle of the pool: where its sprite is. It never holds pixels.</summary>
internal sealed class PoolEntry
{
    public string Source { get; set; } = "";
    public string Name { get; set; } = "";
    public string Texture { get; set; } = "";
    public int SheetX { get; set; }
    public int SheetY { get; set; }
    public int SheetWidth { get; set; }
    public int SheetHeight { get; set; }
    public int CutX { get; set; }
    public int CutY { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int FillPercent { get; set; }
    public int ClueCount { get; set; }

    /// <summary>The level of the Progress Mode (1 to 6), or 0 when the puzzle is only for Free Play.</summary>
    public int Level { get; set; }
}

internal sealed class PoolFile
{
    public int Version { get; set; }
    public string GameVersion { get; set; } = "";
    public List<PoolEntry> Entries { get; set; } = new();
}

/// <summary>A puzzle ready to play, with the colors of its picture (null for the cells which are empty in the picture).</summary>
internal sealed class PuzzleImage
{
    public PuzzleImage(NonogramPuzzle puzzle, string name, Color[] colors)
    {
        this.Puzzle = puzzle;
        this.Name = name;
        this.Colors = colors;
    }

    public NonogramPuzzle Puzzle { get; }
    public string Name { get; }

    /// <summary>One color per cell, row by row. Only the cells of the picture are used.</summary>
    public Color[] Colors { get; }
}

/// <summary>
/// The puzzles of the game: the list in assets/puzzles.json (made by tools/make_pool.py from the result of the scan command),
/// and the reading of a sprite when a puzzle is played. Nothing of the game's art is stored: the sprite is read from the
/// game's own texture when it is needed, one at a time.
/// </summary>
internal sealed class PuzzlePool
{
    public const int Levels = 6;
    public const int PuzzlesPerLevel = 5;

    private const int OpaqueAlpha = 128;

    private readonly List<PoolEntry> all;
    private readonly List<PoolEntry>[] byLevel = new List<PoolEntry>[Levels + 1];
    private readonly LineSolver solver = new();

    private PuzzlePool(List<PoolEntry> entries)
    {
        this.all = entries;
        for (int i = 0; i < this.byLevel.Length; i++)
            this.byLevel[i] = new List<PoolEntry>();
        foreach (PoolEntry entry in entries)
        {
            if (entry.Level >= 0 && entry.Level <= Levels)
                this.byLevel[entry.Level].Add(entry);
        }
    }

    public int Count => this.all.Count;

    public IReadOnlyList<PoolEntry> All => this.all;

    public int CountForLevel(int level) => this.byLevel[level].Count;

    /// <summary>Reads the list from the mod folder. Returns null (and says why in the log) if it can't.</summary>
    public static PuzzlePool? Load(IModHelper helper, Action<string> log)
    {
        PoolFile? file = helper.Data.ReadJsonFile<PoolFile>("assets/puzzles.json");
        if (file is null || file.Entries.Count == 0)
        {
            log("assets/puzzles.json is missing or empty, so there are no puzzles from the game's sprites.");
            return null;
        }

        return new PuzzlePool(file.Entries);
    }

    /// <summary>
    /// The 30 puzzles of a Progress Mode run: 5 for each level, drawn from the puzzles of that level, easiest first (by number of clues).
    /// The puzzles in <paramref name="avoid"/> (the ones of the last run) are only used if a level has too few others.
    /// </summary>
    public PoolEntry[] DrawProgressRun(Random random, ICollection<string>? avoid)
    {
        var run = new PoolEntry[Levels * PuzzlesPerLevel];
        for (int level = 1; level <= Levels; level++)
        {
            var candidates = new List<PoolEntry>(this.byLevel[level].Count);
            foreach (PoolEntry entry in this.byLevel[level])
            {
                if (avoid is null || !avoid.Contains(entry.Source))
                    candidates.Add(entry);
            }

            if (candidates.Count < PuzzlesPerLevel)
                candidates = new List<PoolEntry>(this.byLevel[level]);

            // a partial shuffle: the first 5 places get random puzzles which are all different
            int picks = Math.Min(PuzzlesPerLevel, candidates.Count);
            for (int i = 0; i < picks; i++)
            {
                int j = random.Next(i, candidates.Count);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            }

            var chosen = candidates.GetRange(0, picks);
            chosen.Sort((a, b) => a.ClueCount.CompareTo(b.ClueCount));
            for (int i = 0; i < picks; i++)
                run[(level - 1) * PuzzlesPerLevel + i] = chosen[i];
        }

        return run;
    }

    /// <summary>A random puzzle of one level (1 to 6), or of the whole pool when the level is 0.</summary>
    public PoolEntry PickRandom(Random random, int level)
    {
        List<PoolEntry> list = level == 0 ? this.all : this.byLevel[level];
        return list[random.Next(list.Count)];
    }

    /// <summary>
    /// Reads the sprite of an entry from the game's texture and makes the puzzle. It checks that the sprite is still what the scan saw
    /// (same size, same amount of picture) and that line logic still solves it, and returns null (saying why) if not.
    /// </summary>
    public PuzzleImage? Build(PoolEntry entry, Action<string> log)
    {
        try
        {
            Texture2D texture = Game1.content.Load<Texture2D>(entry.Texture);
            var cut = new Rectangle(entry.SheetX + entry.CutX, entry.SheetY + entry.CutY, entry.Width, entry.Height);
            if (cut.Right > texture.Width || cut.Bottom > texture.Height)
            {
                log($"{entry.Source} ({entry.Name}): the sprite is outside its texture now, so it was skipped.");
                return null;
            }

            var pixels = new Color[entry.Width * entry.Height];
            texture.GetData(0, cut, pixels, 0, pixels.Length);

            var rows = new string[entry.Height];
            var line = new char[entry.Width];
            var colors = new Color[pixels.Length];
            int filled = 0;
            for (int y = 0; y < entry.Height; y++)
            {
                for (int x = 0; x < entry.Width; x++)
                {
                    Color pixel = pixels[y * entry.Width + x];
                    bool opaque = pixel.A >= OpaqueAlpha;
                    line[x] = opaque ? '#' : '.';
                    if (opaque)
                    {
                        filled++;

                        // the texture keeps the colors multiplied by the opacity, so they are divided again
                        colors[y * entry.Width + x] = new Color(Math.Min(255, pixel.R * 255 / pixel.A), Math.Min(255, pixel.G * 255 / pixel.A), Math.Min(255, pixel.B * 255 / pixel.A));
                    }
                }

                rows[y] = new string(line);
            }

            if (filled * 100 / (entry.Width * entry.Height) != entry.FillPercent)
            {
                log($"{entry.Source} ({entry.Name}): the sprite isn't the one the scan saw (the picture changed), so it was skipped.");
                return null;
            }

            if (!NonogramPuzzle.TryCreate(rows, out NonogramPuzzle? puzzle, out string error) || puzzle is null)
            {
                log($"{entry.Source} ({entry.Name}): {error}");
                return null;
            }

            if (!this.solver.CanSolve(puzzle))
            {
                log($"{entry.Source} ({entry.Name}): line logic can't solve it now, so it was skipped.");
                return null;
            }

            return new PuzzleImage(puzzle, entry.Name, colors);
        }
        catch (Exception ex)
        {
            log($"{entry.Source} ({entry.Name}): couldn't read the sprite: {ex.Message}");
            return null;
        }
    }
}
