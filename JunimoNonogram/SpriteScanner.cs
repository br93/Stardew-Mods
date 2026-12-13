using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.ItemTypeDefinitions;

namespace JunimoNonogram;

/// <summary>One sprite the scan accepted. It holds only where to find the sprite, never its pixels.</summary>
internal sealed class ScanEntry
{
    /// <summary>The qualified item id, like (O)74.</summary>
    public string Source { get; set; } = "";

    public string Name { get; set; } = "";

    /// <summary>The asset the sprite is read from.</summary>
    public string Texture { get; set; } = "";

    /// <summary>The sprite in its sheet, as the game gives it.</summary>
    public int SheetX { get; set; }

    public int SheetY { get; set; }
    public int SheetWidth { get; set; }
    public int SheetHeight { get; set; }

    /// <summary>The puzzle: the sprite cut to its opaque pixels (where the cut starts inside the sprite, and the size).</summary>
    public int CutX { get; set; }

    public int CutY { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    /// <summary>How much of the grid is the picture, from 0 to 100. It is for choosing the difficulty, not for refusing sprites.</summary>
    public int FillPercent { get; set; }

    /// <summary>The numbers in all the clues: more numbers is a harder puzzle.</summary>
    public int ClueCount { get; set; }

    /// <summary>How many other sprites have exactly the same silhouette (they are not listed).</summary>
    public int SameSilhouette { get; set; }
}

internal sealed class ScanFile
{
    public string GameVersion { get; set; } = "";
    public Dictionary<string, int> Summary { get; set; } = new();
    public Dictionary<string, int> AcceptedBySize { get; set; } = new();
    public List<ScanEntry> Entries { get; set; } = new();
}

/// <summary>
/// The scan tool: goes through the items of the game (every item type, with the sprite the game itself gives for each), turns
/// the sprite into a grid and keeps the ones which line logic can solve. It runs only when the console command is used,
/// never while playing. Each sprite is read alone, so it never holds a whole sheet as an array.
/// NOT VERIFIED: the names of the item registry members used here (ItemRegistry.ItemTypes, GetAllIds, GetData, ParsedItemData members).
/// </summary>
internal sealed class SpriteScanner
{
    /// <summary>A pixel counts as part of the picture from this alpha on.</summary>
    private const int OpaqueAlpha = 128;

    private static readonly int[] SizeLimits = { 5, 8, 12, 16, 20, NonogramPuzzle.MaxSize };

    private readonly LineSolver solver = new();

    public ScanFile Run(Action<string> log)
    {
        var watch = Stopwatch.StartNew();
        var file = new ScanFile { GameVersion = Game1.version };
        var counts = new Dictionary<string, int>
        {
            ["sprites"] = 0,
            ["accepted"] = 0,
            ["same silhouette as another"] = 0,
            ["no texture or error item"] = 0,
            ["nothing opaque"] = 0,
            ["bigger than 25 x 25"] = 0,
            ["full rectangle"] = 0,
            ["line logic can't solve"] = 0,
            ["failed to read"] = 0
        };
        foreach (int limit in SizeLimits)
            file.AcceptedBySize[SizeName(limit)] = 0;

        var seen = new Dictionary<string, ScanEntry>();
        int errorsLogged = 0;

        foreach (IItemDataDefinition type in ItemRegistry.ItemTypes)
        {
            foreach (string id in type.GetAllIds())
            {
                counts["sprites"]++;
                try
                {
                    this.ScanOne(type, id, file, counts, seen);
                }
                catch (Exception ex)
                {
                    counts["failed to read"]++;
                    if (errorsLogged++ < 5)
                        log($"Couldn't read {type.Identifier}{id}: {ex.Message}");
                }
            }
        }

        file.Summary = counts;
        log($"Scan finished in {watch.ElapsedMilliseconds} ms.");
        return file;
    }

    private void ScanOne(IItemDataDefinition type, string id, ScanFile file, Dictionary<string, int> counts, Dictionary<string, ScanEntry> seen)
    {
        ParsedItemData data = type.GetData(id);
        if (data is null || data.IsErrorItem)
        {
            counts["no texture or error item"]++;
            return;
        }

        Texture2D texture = data.GetTexture();
        Rectangle area = data.GetSourceRect();
        if (texture is null || area.Width <= 0 || area.Height <= 0)
        {
            counts["no texture or error item"]++;
            return;
        }

        var pixels = new Color[area.Width * area.Height];
        texture.GetData(0, area, pixels, 0, pixels.Length);

        // the box around the opaque pixels is the puzzle
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = 0; y < area.Height; y++)
        {
            for (int x = 0; x < area.Width; x++)
            {
                if (pixels[y * area.Width + x].A < OpaqueAlpha)
                    continue;

                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }

        if (maxX < 0)
        {
            counts["nothing opaque"]++;
            return;
        }

        int width = maxX - minX + 1;
        int height = maxY - minY + 1;
        if (width > NonogramPuzzle.MaxSize || height > NonogramPuzzle.MaxSize)
        {
            counts["bigger than 25 x 25"]++;
            return;
        }

        var rows = new string[height];
        var line = new char[width];
        int filled = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool opaque = pixels[(minY + y) * area.Width + minX + x].A >= OpaqueAlpha;
                line[x] = opaque ? '#' : '.';
                if (opaque)
                    filled++;
            }

            rows[y] = new string(line);
        }

        if (!NonogramPuzzle.TryCreate(rows, out NonogramPuzzle? puzzle, out _) || puzzle is null)
        {
            // the only thing it refuses here, after the checks above, is a picture with no empty cell
            counts["full rectangle"]++;
            return;
        }

        if (!this.solver.CanSolve(puzzle))
        {
            counts["line logic can't solve"]++;
            return;
        }

        string key = string.Join("|", rows);
        if (seen.TryGetValue(key, out ScanEntry? first))
        {
            first.SameSilhouette++;
            counts["same silhouette as another"]++;
            return;
        }

        int clues = 0;
        foreach (int[] row in puzzle.RowClues)
            clues += row.Length;
        foreach (int[] column in puzzle.ColumnClues)
            clues += column.Length;

        var entry = new ScanEntry
        {
            Source = data.QualifiedItemId,
            Name = data.DisplayName,
            Texture = data.TextureName,
            SheetX = area.X,
            SheetY = area.Y,
            SheetWidth = area.Width,
            SheetHeight = area.Height,
            CutX = minX,
            CutY = minY,
            Width = width,
            Height = height,
            FillPercent = filled * 100 / (width * height),
            ClueCount = clues
        };
        seen[key] = entry;
        file.Entries.Add(entry);
        counts["accepted"]++;
        file.AcceptedBySize[SizeName(SizeBucket(Math.Max(width, height)))]++;
    }

    private static int SizeBucket(int side)
    {
        foreach (int limit in SizeLimits)
        {
            if (side <= limit)
                return limit;
        }

        return NonogramPuzzle.MaxSize;
    }

    private static string SizeName(int limit)
    {
        int index = Array.IndexOf(SizeLimits, limit);
        int from = index == 0 ? 1 : SizeLimits[index - 1] + 1;
        return $"{from}-{limit}";
    }
}
