using System;
using HarmonyLib;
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

    public override void Entry(IModHelper helper)
    {
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        KartPatch.Apply(new Harmony(this.ModManifest.UniqueID), this.Monitor, this.CreateGame);

        helper.ConsoleCommands.Add(
            "nonogram_open",
            "Opens a test puzzle, without Junimo Kart. Use 'nonogram_open [progress|free] [cross|frame|big|dense|wide] [demo]'. It's the mod's own test command.",
            this.OnOpenCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_test",
            "Runs the checks of the nonogram logic (clues, solver, answer check) and writes the results to the log. It's the mod's own test command.",
            (_, _) => LogicSelfTest.Run(this.Monitor)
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

    private IMinigame CreateGame(int kartMode, NonogramPuzzle puzzle, string puzzleName)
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
        return new NonogramMinigame(header, texts, puzzle, puzzleName, message => this.Monitor.Log(message, LogLevel.Info));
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
        foreach (string arg in args)
        {
            if (arg.Equals("progress", StringComparison.OrdinalIgnoreCase))
                mode = KartProgressMode;
            else if (arg.Equals("free", StringComparison.OrdinalIgnoreCase))
                mode = KartEndlessMode;
            else if (arg.Equals("demo", StringComparison.OrdinalIgnoreCase))
                demo = true;
            else
                puzzleName = arg;
        }

        if (!TestPuzzles.TryCreate(puzzleName, out NonogramPuzzle? puzzle, out string displayName))
        {
            this.Monitor.Log($"There is no test puzzle called '{puzzleName}'. Use cross, frame, big, dense or wide.", LogLevel.Warn);
            return;
        }

        if (demo)
            TestPuzzles.ApplyDemoMarks(puzzle!);

        Game1.currentMinigame = this.CreateGame(mode, puzzle!, displayName);
    }
}
