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
            "Opens the nonogram test screen, without Junimo Kart. Use 'nonogram_open progress' or 'nonogram_open free'. It's the mod's own test command.",
            this.OnOpenCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_test",
            "Runs the checks of the nonogram logic (clues, solver, answer check) and writes the results to the log. It's the mod's own test command.",
            (_, _) => LogicSelfTest.Run(this.Monitor)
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

    private IMinigame CreateGame(int kartMode)
    {
        string modeKey = kartMode == KartProgressMode ? "test.mode.progress" : kartMode == KartEndlessMode ? "test.mode.free" : "test.mode.unknown";
        ITranslationHelper text = this.Helper.Translation;
        return new NonogramMinigame(text.Get("test.title"), text.Get(modeKey), text.Get("test.hint"));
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

        int mode = args.Length > 0 && args[0].Equals("free", StringComparison.OrdinalIgnoreCase) ? KartEndlessMode : KartProgressMode;
        Game1.currentMinigame = this.CreateGame(mode);
    }
}
