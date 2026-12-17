using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.GameData.Buildings;
using StardewValley.GameData.FarmAnimals;
using StardewValley.ItemTypeDefinitions;
using JunimoNonogram.Puzzle;

namespace JunimoNonogram.Pool;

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

    /// <summary>How the cells are taken from the sprite: 0 silhouette, 1 the dark pixels, 2 the light pixels (see SpriteMode).</summary>
    public int Mode { get; set; }

    /// <summary>The lightness which splits dark from light, for modes 1 and 2.</summary>
    public int Threshold { get; set; }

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
/// </summary>
internal sealed class SpriteScanner
{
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
            ["  made from the dark parts"] = 0,
            ["  made from the light parts"] = 0,
            ["  made from the silhouette"] = 0,
            ["line logic can't solve"] = 0,
            ["nothing left to cross"] = 0,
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

        var sheetPixels = new Color[area.Width * area.Height];
        texture.GetData(0, area, sheetPixels, 0, sheetPixels.Length);

        // the box around the opaque pixels is the puzzle
        if (!SpriteCut.TryGetBounds(sheetPixels, area.Width, area.Height, out Rectangle box))
        {
            counts["nothing opaque"]++;
            return;
        }

        if (box.Width > NonogramPuzzle.MaxSize || box.Height > NonogramPuzzle.MaxSize)
        {
            counts["bigger than 25 x 25"]++;
            return;
        }

        var pixels = new Color[box.Width * box.Height];
        for (int y = 0; y < box.Height; y++)
            Array.Copy(sheetPixels, (box.Y + y) * area.Width + box.X, pixels, y * box.Width, box.Width);

        // the way to make the cells: the dark parts of the sprite, then the light parts, and the silhouette only if neither works
        string[] silhouette = SpriteCut.MakeRows(pixels, box.Width, box.Height, SpriteMode.Silhouette, 0, out _);
        int threshold = SpriteCut.FindThreshold(pixels);
        string[]? rows = null;
        NonogramPuzzle? puzzle = null;
        int mode = SpriteMode.Silhouette;
        int filled = 0;
        bool anyCreated = false;
        bool anyNothingToCross = false;
        foreach (int tryMode in new[] { SpriteMode.Dark, SpriteMode.Light, SpriteMode.Silhouette })
        {
            if (tryMode != SpriteMode.Silhouette && threshold < 0)
                continue;

            string[] candidate = SpriteCut.MakeRows(pixels, box.Width, box.Height, tryMode, threshold, out int candidateFilled);

            // a split which gives the same as the silhouette is the silhouette
            if (tryMode != SpriteMode.Silhouette && string.Join("|", candidate) == string.Join("|", silhouette))
                continue;

            if (!NonogramPuzzle.TryCreate(candidate, out NonogramPuzzle? created, out _) || created is null)
                continue;

            anyCreated = true;

            // a puzzle where the lines of zeros already take every cell which isn't filled is only "fill all that is left": not a puzzle
            if (created.HasNothingToCross)
            {
                anyNothingToCross = true;
                continue;
            }

            if (!this.solver.CanSolve(created))
                continue;

            rows = candidate;
            puzzle = created;
            mode = tryMode;
            filled = candidateFilled;
            break;
        }

        if (rows is null || puzzle is null)
        {
            counts[anyNothingToCross ? "nothing left to cross" : anyCreated ? "line logic can't solve" : "full rectangle"]++;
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
            CutX = box.X,
            CutY = box.Y,
            Width = box.Width,
            Height = box.Height,
            FillPercent = filled * 100 / (box.Width * box.Height),
            ClueCount = clues,
            Mode = mode,
            Threshold = mode == SpriteMode.Silhouette ? 0 : threshold
        };
        scan.Seen[key] = entry;
        scan.File.Entries.Add(entry);
        counts["accepted"]++;
        counts[mode == SpriteMode.Dark ? "  made from the dark parts" : mode == SpriteMode.Light ? "  made from the light parts" : "  made from the silhouette"]++;
        scan.File.AcceptedBySize[SizeName(SizeBucket(Math.Max(box.Width, box.Height)))]++;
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
