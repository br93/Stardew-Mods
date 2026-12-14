using System;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Minigames;

namespace JunimoNonogram;

/// <summary>Replaces the Junimo Kart minigame with the nonogram.</summary>
internal sealed class ModEntry : Mod
{
    // the modes of Junimo Kart: it is built with 2 for Endless Mode and 3 for Progress Mode
    private const int KartEndlessMode = 2;
    private const int KartProgressMode = 3;

    // the text of the question box of the machine (NOT VERIFIED in version 1.6.15)
    private const string MenuAsset = "Strings/Locations";
    private const string MenuTitleKey = "Saloon_Arcade_Minecart_Menu";
    private const string KartName = "Junimo Kart";

    // the puzzles made from the sprites of the game (read when they are first needed)
    private PuzzlePool? pool;
    private bool poolLoaded;

    public override void Entry(IModHelper helper)
    {
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        KartPatch.Apply(new Harmony(this.ModManifest.UniqueID), this.Monitor, this.CreateGame);

        helper.ConsoleCommands.Add(
            "nonogram_open",
            "Opens a test puzzle, without Junimo Kart. Use 'nonogram_open [progress|free] [cross|frame|holes|big|dense|wide] [demo]'. It's the mod's own test command.",
            this.OnOpenCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_test",
            "Runs the checks of the nonogram logic (clues, solver, answer check) and writes the results to the log. It's the mod's own test command.",
            (_, _) => LogicSelfTest.Run(this.Monitor)
        );

        helper.ConsoleCommands.Add(
            "nonogram_pool",
            "Shows how many puzzles each level has in assets/puzzles.json. With 'check' it also builds every puzzle from the game's sprites and reports the ones which fail. It's the mod's own test command.",
            this.OnPoolCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_scan",
            "Goes through the sprites of the game's items, animals, buildings and characters, finds the ones which make solvable puzzles and writes scan-result.json in the mod folder. It can take a few seconds. It's the mod's own tool.",
            (_, _) => this.OnScanCommand()
        );
    }

    /// <summary>Changes the title of the machine's question box. It runs only when the game loads that text asset.</summary>
    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (!e.NameWithoutLocale.IsEquivalentTo(MenuAsset))
            return;

        e.Edit(asset =>
        {
            var data = asset.AsDictionary<string, string>().Data;
            if (data.TryGetValue(MenuTitleKey, out string? title) && title.Contains(KartName))
                data[MenuTitleKey] = title.Replace(KartName, this.Helper.Translation.Get("game.name").ToString());
            else
                this.Monitor.Log($"The title '{MenuTitleKey}' wasn't found in {MenuAsset}, or it has no '{KartName}', so the machine's menu keeps its name.", LogLevel.Warn);
        });
    }

    /// <summary>The game the machine opens, until the real puzzles come in step 6: the test cross.</summary>
    private IMinigame CreateGame(int kartMode)
    {
        TestPuzzles.TryCreate("cross", out NonogramPuzzle? puzzle, out string name);
        return this.CreateGame(kartMode, puzzle!, name);
    }

    private IMinigame CreateGame(int kartMode, NonogramPuzzle puzzle, string puzzleName, Color[]? colors = null)
    {
        string modeKey = kartMode == KartProgressMode ? "test.mode.progress" : kartMode == KartEndlessMode ? "test.mode.free" : "test.mode.unknown";
        ITranslationHelper text = this.Helper.Translation;
        string header = $"{text.Get("test.title")} - {text.Get(modeKey)} - {puzzleName}";
        var texts = new GameTexts(
            text.Get("test.hint"),
            text.Get("game.finish"),
            text.Get("game.continue"),
            text.Get("game.restart"),
            text.Get("game.message.wrong"),
            text.Get("game.message.solved"),
            text.Get("game.leave.question"),
            text.Get("game.leave.yes"),
            text.Get("game.leave.no"));
        return new NonogramMinigame(header, texts, puzzle, puzzleName, message => this.Monitor.Log(message, LogLevel.Info), colors);
    }

    private PuzzlePool? GetPool()
    {
        if (!this.poolLoaded)
        {
            this.poolLoaded = true;
            this.pool = PuzzlePool.Load(this.Helper, message => this.Monitor.Log(message, LogLevel.Warn));
        }

        return this.pool;
    }

    private void OnPoolCommand(string command, string[] args)
    {
        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null)
            return;

        this.Monitor.Log($"The pool has {puzzles.Count} puzzles:", LogLevel.Info);
        this.Monitor.Log($"  only Free Play: {puzzles.CountForLevel(0)}", LogLevel.Info);
        for (int level = 1; level <= PuzzlePool.Levels; level++)
            this.Monitor.Log($"  level {level}: {puzzles.CountForLevel(level)}", LogLevel.Info);

        if (args.Length == 0 || !args[0].Equals("check", StringComparison.OrdinalIgnoreCase))
            return;

        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first to use 'check'.", LogLevel.Warn);
            return;
        }

        var watch = System.Diagnostics.Stopwatch.StartNew();
        int failed = 0;
        foreach (PoolEntry entry in puzzles.All)
        {
            if (puzzles.Build(entry, message => this.Monitor.Log(message, LogLevel.Warn)) is null)
                failed++;
        }

        this.Monitor.Log($"Built {puzzles.Count - failed} of {puzzles.Count} puzzles in {watch.ElapsedMilliseconds} ms ({failed} failed).", failed == 0 ? LogLevel.Info : LogLevel.Warn);
    }

    private void OnScanCommand()
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        this.Monitor.Log("Scanning the sprites of the game (without the mods' content), this can take a few seconds...", LogLevel.Info);
        ScanFile result = new SpriteScanner().Run(message => this.Monitor.Log(message, LogLevel.Info));
        foreach (var pair in result.Summary)
            this.Monitor.Log($"  {pair.Key}: {pair.Value}", LogLevel.Info);
        foreach (var pair in result.AcceptedByKind)
            this.Monitor.Log($"  accepted from {pair.Key}: {pair.Value}", LogLevel.Info);
        foreach (var pair in result.AcceptedBySize)
            this.Monitor.Log($"  accepted with the biggest side {pair.Key}: {pair.Value}", LogLevel.Info);

        this.Helper.Data.WriteJsonFile("scan-result.json", result);
        this.Monitor.Log("Wrote scan-result.json in the mod folder.", LogLevel.Info);
    }

    private void OnOpenCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        if (Game1.currentMinigame != null)
        {
            this.Monitor.Log("A minigame is already open.", LogLevel.Warn);
            return;
        }

        int mode = KartProgressMode;
        string puzzleName = "cross";
        bool demo = false;
        bool fromPool = false;
        int level = 0;
        foreach (string arg in args)
        {
            if (arg.Equals("progress", StringComparison.OrdinalIgnoreCase))
                mode = KartProgressMode;
            else if (arg.Equals("free", StringComparison.OrdinalIgnoreCase))
                mode = KartEndlessMode;
            else if (arg.Equals("demo", StringComparison.OrdinalIgnoreCase))
                demo = true;
            else if (arg.Equals("pool", StringComparison.OrdinalIgnoreCase))
                fromPool = true;
            else if (int.TryParse(arg, out int number))
                level = number;
            else
                puzzleName = arg;
        }

        if (fromPool)
        {
            this.OpenFromPool(mode, level);
            return;
        }

        if (!TestPuzzles.TryCreate(puzzleName, out NonogramPuzzle? puzzle, out string displayName))
        {
            this.Monitor.Log($"There is no test puzzle called '{puzzleName}'. Use cross, frame, holes, big, dense or wide.", LogLevel.Warn);
            return;
        }

        if (demo)
            TestPuzzles.ApplyDemoMarks(puzzle!);

        Game1.currentMinigame = this.CreateGame(mode, puzzle!, displayName);
    }

    /// <summary>Opens a random puzzle made from a sprite of the game: of one level (1 to 6), or of the whole pool when the level is 0.</summary>
    private void OpenFromPool(int mode, int level)
    {
        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null)
            return;

        if (level < 0 || level > PuzzlePool.Levels)
        {
            this.Monitor.Log($"The level is a number from 1 to {PuzzlePool.Levels}, or no number for any puzzle.", LogLevel.Warn);
            return;
        }

        var random = new Random();
        for (int attempt = 0; attempt < 20; attempt++)
        {
            PoolEntry entry = puzzles.PickRandom(random, level);
            PuzzleImage? image = puzzles.Build(entry, message => this.Monitor.Log(message, LogLevel.Warn));
            if (image is null)
                continue;

            this.Monitor.Log($"Opening {entry.Name} ({entry.Source}), {entry.Width} x {entry.Height}, level {entry.Level}.", LogLevel.Info);
            Game1.currentMinigame = this.CreateGame(mode, image.Puzzle, image.Name, image.Colors);
            return;
        }

        this.Monitor.Log("Couldn't build a puzzle after 20 tries.", LogLevel.Warn);
    }
}
