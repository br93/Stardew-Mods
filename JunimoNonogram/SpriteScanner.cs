using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.GameData.Buildings;
using StardewValley.GameData.FarmAnimals;
using StardewValley.ItemTypeDefinitions;

namespace JunimoNonogram;

/// <summary>One sprite the scan accepted. It holds only where to find the sprite, never its pixels.</summary>
internal sealed class ScanEntry
{
    /// <summary>Where the sprite comes from: a qualified item id like (O)74, or animal:, building: and npc: followed by the name the game uses.</summary>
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
    public Dictionary<string, int> AcceptedByKind { get; set; } = new();
    public List<ScanEntry> Entries { get; set; } = new();
}

/// <summary>
/// The scan tool: goes through the items, the farm animals, the buildings and the characters of the game (always with the
/// sprite the game itself gives for each), turns the sprite into a grid and keeps the ones which line logic can solve.
/// Sprites from mods are left out, so that the result is the same for every player: run it with no other mod installed. It runs only when the console command is used,
/// never while playing. Each sprite is read alone, so it never holds a whole sheet as an array.
/// The item registry names were checked by the first run. NOT VERIFIED: the data classes of animals and buildings, and the
/// sprite members of a character.
/// </summary>
internal sealed class SpriteScanner
{
    /// <summary>A pixel counts as part of the picture from this alpha on.</summary>
    private const int OpaqueAlpha = 128;

    /// <summary>Sprites with more pixels than this are not read.</summary>
    private const int MaxReadArea = 128 * 128;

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
            ["from mods (left out)"] = 0,
            ["no texture or error item"] = 0,
            ["nothing opaque"] = 0,
            ["bigger than 25 x 25"] = 0,
            ["full rectangle"] = 0,
            ["line logic can't solve"] = 0,
            ["failed to read"] = 0
        };
        foreach (int limit in SizeLimits)
            file.AcceptedBySize[SizeName(limit)] = 0;
        foreach (string kind in new[] { "item", "animal", "building", "npc" })
            file.AcceptedByKind[kind] = 0;

        var scan = new ScanState(file, counts, new Dictionary<string, ScanEntry>(), log);

        foreach (IItemDataDefinition type in ItemRegistry.ItemTypes)
        {
            foreach (string id in type.GetAllIds())
                scan.Try($"{type.Identifier}{id}", () => this.ScanItem(type, id, scan));
        }

        scan.Try("animals", () => this.ScanAnimals(scan));
        scan.Try("buildings", () => this.ScanBuildings(scan));
        scan.Try("characters", () => this.ScanCharacters(scan));

        file.Summary = counts;
        log($"Scan finished in {watch.ElapsedMilliseconds} ms.");
        return file;
    }

    private void ScanItem(IItemDataDefinition type, string id, ScanState scan)
    {
        scan.Counts["sprites"]++;
        ParsedItemData data = type.GetData(id);
        if (data is null || data.IsErrorItem)
        {
            scan.Counts["no texture or error item"]++;
            return;
        }

        if (IsFromMods(data.TextureName))
        {
            scan.Counts["from mods (left out)"]++;
            return;
        }

        this.Process(scan, "item", data.QualifiedItemId, data.DisplayName, data.TextureName, data.GetTexture(), data.GetSourceRect());
    }

    /// <summary>The first frame of each farm animal: the one which looks down.</summary>
    private void ScanAnimals(ScanState scan)
    {
        var animals = Game1.content.Load<Dictionary<string, FarmAnimalData>>("Data\\FarmAnimals");
        foreach (KeyValuePair<string, FarmAnimalData> pair in animals)
        {
            scan.Counts["sprites"]++;
            FarmAnimalData animal = pair.Value;
            if (IsFromMods(animal.Texture) || IsFromMods(pair.Key))
            {
                scan.Counts["from mods (left out)"]++;
                continue;
            }

            scan.Try($"animal {pair.Key}", () => this.Process(scan, "animal", "animal:" + pair.Key, pair.Key, animal.Texture, Game1.content.Load<Texture2D>(animal.Texture), new Rectangle(0, 0, animal.SpriteWidth, animal.SpriteHeight)));
        }
    }

    /// <summary>Each building as the game draws it (most are bigger than 25 x 25 and are counted as such).</summary>
    private void ScanBuildings(ScanState scan)
    {
        var buildings = Game1.content.Load<Dictionary<string, BuildingData>>("Data\\Buildings");
        foreach (KeyValuePair<string, BuildingData> pair in buildings)
        {
            scan.Counts["sprites"]++;
            BuildingData building = pair.Value;
            if (IsFromMods(building.Texture) || IsFromMods(pair.Key))
            {
                scan.Counts["from mods (left out)"]++;
                continue;
            }

            scan.Try($"building {pair.Key}", () =>
            {
                Texture2D texture = Game1.content.Load<Texture2D>(building.Texture);
                Rectangle area = building.SourceRect.IsEmpty ? new Rectangle(0, 0, texture.Width, texture.Height) : building.SourceRect;
                this.Process(scan, "building", "building:" + pair.Key, pair.Key, building.Texture, texture, area);
            });
        }
    }

    /// <summary>The characters which are in the locations of the world (the villagers, and others), with the frame they are showing.</summary>
    private void ScanCharacters(ScanState scan)
    {
        var done = new HashSet<string>();
        foreach (GameLocation location in Game1.locations)
        {
            foreach (NPC npc in location.characters)
            {
                if (npc.Sprite is null || !done.Add(npc.Name))
                    continue;

                scan.Counts["sprites"]++;
                string textureName = npc.Sprite.textureName.Value ?? "";
                if (IsFromMods(textureName) || IsFromMods(npc.Name))
                {
                    scan.Counts["from mods (left out)"]++;
                    continue;
                }

                NPC current = npc;
                scan.Try($"npc {npc.Name}", () => this.Process(scan, "npc", "npc:" + current.Name, current.Name, textureName, current.Sprite.Texture, current.Sprite.SourceRect));
            }
        }
    }

    /// <summary>Turns one sprite into a puzzle and keeps it if it is good.</summary>
    private void Process(ScanState scan, string kind, string source, string name, string textureName, Texture2D texture, Rectangle area)
    {
        Dictionary<string, int> counts = scan.Counts;
        if (texture is null || area.Width <= 0 || area.Height <= 0)
        {
            counts["no texture or error item"]++;
            return;
        }

        // a sprite this big can't shrink to 25 x 25 by taking away its transparent edges, so it isn't even read
        if (area.Width * area.Height > MaxReadArea)
        {
            counts["bigger than 25 x 25"]++;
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
        if (scan.Seen.TryGetValue(key, out ScanEntry? first))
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
            Source = source,
            Name = name,
            Texture = textureName,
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
        scan.Seen[key] = entry;
        scan.File.Entries.Add(entry);
        counts["accepted"]++;
        scan.File.AcceptedBySize[SizeName(SizeBucket(Math.Max(width, height)))]++;
        scan.File.AcceptedByKind[kind]++;
    }

    /// <summary>Textures which mods add start with "Mods/" (or "Mods\\"), and so do the ids of their content.</summary>
    private static bool IsFromMods(string? name)
    {
        return name is not null && name.Length > 5 && name.StartsWith("Mods", StringComparison.OrdinalIgnoreCase) && (name[4] == '/' || name[4] == '\\');
    }

    /// <summary>What a scan keeps while it runs.</summary>
    private sealed class ScanState
    {
        private readonly Action<string> log;
        private int errorsLogged;

        public ScanState(ScanFile file, Dictionary<string, int> counts, Dictionary<string, ScanEntry> seen, Action<string> log)
        {
            this.File = file;
            this.Counts = counts;
            this.Seen = seen;
            this.log = log;
        }

        public ScanFile File { get; }
        public Dictionary<string, int> Counts { get; }
        public Dictionary<string, ScanEntry> Seen { get; }

        /// <summary>Runs one piece of the scan. A failure is counted and the first few are written to the log, and the scan goes on.</summary>
        public void Try(string what, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                this.Counts["failed to read"]++;
                if (this.errorsLogged++ < 8)
                    this.log($"Couldn't read {what}: {ex.Message}");
            }
        }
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
