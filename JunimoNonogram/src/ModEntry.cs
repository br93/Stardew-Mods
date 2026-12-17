using System;
using System.Collections.Generic;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Minigames;
using JunimoNonogram.Patches;
using JunimoNonogram.Pool;
using JunimoNonogram.Puzzle;
using JunimoNonogram.Run;
using JunimoNonogram.Screen;
using JunimoNonogram.Testing;

namespace JunimoNonogram;

/// <summary>Replaces the Junimo Kart minigame with the nonogram.</summary>
internal sealed class ModEntry : Mod
{
    // the modes of Junimo Kart: it is built with 2 for Endless Mode and 3 for Progress Mode
    private const int KartEndlessMode = 2;

    // only the test screens use this one: Free Play (the third mode of the machine comes in step 6c-3)
    private const int FreePlayTestMode = 3;
    private const int KartProgressMode = 3;

    // the name of the game in the texts of the game, with a space and (in the letter and in the strings) without it
    private const string KartName = "Junimo Kart";
    private const string KartNameJoined = "JunimoKart";

    // the text assets which can name Junimo Kart: the "Strings" folder (the machine's question box, the name and the description of the
    // home machine, the Qi order, the jukebox, the message to the players), the letters, the quests, the events, the festivals and the dialogues
    private const string MailAsset = "Data/mail";
    private const string QuestsAsset = "Data/Quests";
    private const string StringsFolder = "Strings";
    private static readonly string[] OtherTextFolders = { "Characters/Dialogue", "Data/Events", "Data/Festivals" };

    // what Junimo Kart does when Progress Mode is beaten: a letter for tomorrow (once) and a message to all players. The same
    // key names both
    private const string KartWinKey = "JunimoKart";

    // the puzzles made from the sprites of the game (read when they are first needed)
    private PuzzlePool? pool;
    private bool poolLoaded;

    // the puzzles of the last run of Progress Mode, so the next run tries other ones (kept only while the game is open)
    private readonly HashSet<string> lastRunSources = new();

    public override void Entry(IModHelper helper)
    {
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        var harmony = new Harmony(this.ModManifest.UniqueID);
        KartPatch.Apply(harmony, this.Monitor, this.CreateGame);
        MachinePatch.Apply(harmony, this.Monitor, this.CreateFreeList, () => helper.Translation.Get("free.title").ToString(), this.CreateKeysScreen, () => helper.Translation.Get("keys.machine").ToString());

        helper.ConsoleCommands.Add(
            "nonogram_open",
            "Opens a test puzzle, without Junimo Kart. Use 'nonogram_open [progress|free] [cross|frame|holes|big|dense|wide] [demo]', 'nonogram_open progress pool [level 1-6]', 'nonogram_open progress run [level 1-6|skip]' for a whole Progress Mode run (skip starts at the last puzzle), 'nonogram_open endless [start score] [number of the first puzzle]' for an Endless Mode run, 'nonogram_open free list' for the list of Free Mode, or 'nonogram_open keys' for the \"Change keys\" screen. It's the mod's own test command.",
            this.OnOpenCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_progress",
            "Shows the saved Progress Mode run of this save. 'nonogram_progress clear' erases it, and 'nonogram_progress break' saves a run which doesn't match the puzzle list, to test that the run then starts from zero. It's the mod's own test command.",
            this.OnProgressCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_endless",
            "Shows the best Endless Mode score of this save. 'nonogram_endless clear' erases it. It's the mod's own test command.",
            this.OnEndlessCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_done",
            "Shows how many puzzles were solved in each mode in this save. 'nonogram_done almost' marks every puzzle but the first of the list of Free Mode (a level 1 puzzle) as solved in Free Mode, to test the achievement; 'nonogram_done reset' erases all the marks and takes the achievement away. It's the mod's own test command.",
            this.OnDoneCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_test",
            "Runs the checks of the nonogram logic (clues, solver, answer check) and writes the results to the log. It's the mod's own test command.",
            (_, _) => LogicSelfTest.Run(this.Monitor)
        );

        helper.ConsoleCommands.Add(
            "nonogram_pool",
            "Shows how many puzzles each level has in assets/puzzles.json. With 'check' it also builds every puzzle from the game's sprites and reports the ones which fail and the ones with nothing to cross (only to fill). It's the mod's own test command.",
            this.OnPoolCommand
        );

        helper.ConsoleCommands.Add(
            "nonogram_scan",
            "Goes through the sprites of the game's items, animals, buildings and characters, finds the ones which make solvable puzzles and writes scan-result.json in the mod folder. It can take a few seconds. It's the mod's own tool.",
            (_, _) => this.OnScanCommand()
        );
    }

    /// <summary>Puts the name of this game in the place of "Junimo Kart" in the game's texts. It runs only when the game loads a text asset.</summary>
    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("Data/Achievements"))
        {
            // the achievement for every puzzle: name, description, shown before it is earned, no prerequisite, no hat
            e.Edit(asset =>
            {
                IDictionary<int, string> achievements = asset.AsDictionary<int, string>().Data;
                achievements[NonogramAchievement.Id] =
                    $"{this.Helper.Translation.Get("achievement.everypuzzle.name")}^{this.Helper.Translation.Get("achievement.everypuzzle.description")}^true^-1^-1";
            });
            return;
        }

        if (e.DataType != typeof(Dictionary<string, string>))
            return;

        IAssetName name = e.NameWithoutLocale;
        bool joinedToo = name.IsEquivalentTo(MailAsset) || name.StartsWith(StringsFolder, allowPartialWord: false);
        if (!joinedToo && !IsOtherText(name))
            return;

        e.Edit(asset => this.RenameKart(asset, joinedToo), AssetEditPriority.Late);
    }

    private static bool IsOtherText(IAssetName name)
    {
        if (name.IsEquivalentTo(QuestsAsset))
            return true;

        foreach (string folder in OtherTextFolders)
        {
            if (name.StartsWith(folder, allowPartialWord: false))
                return true;
        }

        return false;
    }

    private void RenameKart(IAssetData asset, bool joinedToo)
    {
        var data = asset.AsDictionary<string, string>().Data;

        // the keys are collected first and the texts changed after, so the list is only made when something has to change
        List<string>? keys = null;
        foreach (var pair in data)
        {
            if (pair.Value is not null && NamesKart(pair.Value, joinedToo))
                (keys ??= new List<string>()).Add(pair.Key);
        }

        if (keys is null)
            return;

        string gameName = this.Helper.Translation.Get("game.name").ToString();
        foreach (string key in keys)
        {
            data[key] = ReplaceKart(data[key], gameName, joinedToo);
            this.Monitor.Log($"The name of the game was changed in {asset.Name} ({key}).", LogLevel.Debug);
        }
    }

    private static bool NamesKart(string text, bool joinedToo)
    {
        return text.Contains(KartName, StringComparison.Ordinal) || (joinedToo && text.Contains(KartNameJoined, StringComparison.Ordinal));
    }

    private static string ReplaceKart(string text, string gameName, bool joinedToo)
    {
        text = text.Replace(KartName, gameName, StringComparison.Ordinal);
        return joinedToo ? text.Replace(KartNameJoined, gameName, StringComparison.Ordinal) : text;
    }

    /// <summary>The game the machine opens: a Progress Mode run, an Endless Mode run, or (if the run can't start) the test cross.</summary>
    private IMinigame CreateGame(int kartMode)
    {
        if (kartMode == KartProgressMode)
        {
            IMinigame? run = this.CreateRun(0, resume: true);
            if (run is not null)
                return run;
        }
        else if (kartMode == KartEndlessMode)
        {
            IMinigame? endless = this.CreateEndless(0, 1);
            if (endless is not null)
                return endless;
        }

        TestPuzzles.TryCreate("cross", out NonogramPuzzle? puzzle, out string name);
        return this.CreateGame(kartMode, puzzle!, name);
    }

    /// <summary>
    /// The run which the machine and the test command open. With <paramref name="resume"/>, a saved run of this player is used (the player is asked
    /// first whether to continue it or start over); otherwise a new one is drawn and starts at the puzzle with this number (0 to 29, which the test
    /// command uses to skip ahead). Returns null if the pool can't give a puzzle, and the reason goes to the log.
    /// </summary>
    private IMinigame? CreateRun(int startIndex, bool resume)
    {
        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null)
            return null;

        Action<string> warn = message => this.Monitor.Log(message, LogLevel.Warn);

        RunSetup? setup = null;
        bool saved = false;
        if (resume && RunProgressStore.TryLoad(Game1.player, puzzles, warn, out PoolEntry?[] savedEntries, out int nextIndex))
        {
            var savedRun = new ProgressRun(puzzles, savedEntries, new Random(), warn, nextIndex);
            PuzzleImage? savedFirst = savedRun.TryLoadCurrent();
            if (savedFirst is not null)
            {
                setup = new RunSetup(savedRun, savedFirst);
                saved = true;
            }
            else
            {
                RunProgressStore.Clear(Game1.player);
            }
        }

        setup ??= this.CreateFreshRun(puzzles, startIndex);
        if (setup is null)
        {
            this.Monitor.Log("Couldn't build the first puzzle of the run.", LogLevel.Warn);
            return null;
        }

        ITranslationHelper text = this.Helper.Translation;
        var runTexts = new RunTexts(
            text.Get("game.level").ToString(),
            new[]
            {
                text.Get("credits.title").ToString(),
                string.Format(text.Get("credits.solved").ToString(), ProgressRun.Total),
                text.Get("credits.pictures").ToString(),
                text.Get("credits.thanks").ToString(),
                text.Get("credits.author").ToString()
            },
            text.Get("resume.question").ToString(),
            text.Get("resume.continue").ToString(),
            text.Get("resume.startover").ToString());

        this.Monitor.Log($"A Progress Mode run starts at puzzle {setup.Run.Index + 1} of {ProgressRun.Total}{(saved ? " (saved run)" : string.Empty)}.", LogLevel.Info);
        return new NonogramMinigame(
            string.Empty,
            this.CreateTexts(),
            setup.First.Puzzle,
            setup.First.Name,
            message => this.Monitor.Log(message, LogLevel.Info),
            setup.First.Colors,
            setup.Run,
            runTexts,
            this.OnRunSolved,
            saved,
            () => this.CreateFreshRun(puzzles, 0, eraseSaved: true),
            keysTexts: this.CreateKeysTexts());
    }

    /// <summary>
    /// An Endless Mode run, which starts with its title screen. The start score and the number of the first puzzle are 0 and 1 in a normal run;
    /// the test command can start further on, to reach the double puzzles and the bonus music without playing for long. Returns null if the
    /// pool can't give a puzzle, and the reason goes to the log.
    /// </summary>
    private IMinigame? CreateEndless(int startScore, int startNumber)
    {
        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null)
            return null;

        var run = new EndlessRun(puzzles, new Random(), message => this.Monitor.Log(message, LogLevel.Warn), EndlessBestStore.Load(Game1.player), startScore, startNumber);
        PuzzleImage? first = run.TryLoadNext();
        if (first is null)
        {
            this.Monitor.Log("Couldn't build the first puzzle of the Endless Mode run.", LogLevel.Warn);
            return null;
        }

        // the board of Junimo Kart: the villagers' scores are put in if it has none, and its best lines are read once for the title screen
        Action<string> boardLog = message => this.Monitor.Log(message, LogLevel.Info);
        EndlessBoard.EnsureSeeded(boardLog);
        List<BoardRow> board = EndlessBoard.Load(boardLog);

        ITranslationHelper text = this.Helper.Translation;
        var endlessTexts = new EndlessTexts(
            text.Get("endless.title").ToString(),
            text.Get("endless.start").ToString(),
            text.Get("endless.score").ToString(),
            text.Get("endless.best").ToString(),
            text.Get("endless.double").ToString());

        this.Monitor.Log($"An Endless Mode run starts at puzzle {run.Number}, with {run.Score} points (best score of this save: {run.Best}).", LogLevel.Info);
        return new NonogramMinigame(
            string.Empty,
            this.CreateTexts(),
            first.Puzzle,
            first.Name,
            message => this.Monitor.Log(message, LogLevel.Info),
            first.Colors,
            endless: run,
            endlessTexts: endlessTexts,
            onEndlessSolved: this.OnEndlessSolved,
            board: board,
            playerName: Game1.player.Name,
            onEndlessEnded: this.OnEndlessEnded,
            keysTexts: this.CreateKeysTexts());
    }

    /// <summary>The "Change keys" screen alone, over a test puzzle, for the test command. Done leaves.</summary>
    private IMinigame? CreateKeysScreen()
    {
        if (!TestPuzzles.TryCreate("cross", out NonogramPuzzle? puzzle, out string name))
            return null;

        return new NonogramMinigame(string.Empty, this.CreateTexts(), puzzle!, name, message => this.Monitor.Log(message, LogLevel.Info), keysTexts: this.CreateKeysTexts(), keysOnly: true);
    }

    private KeysTexts CreateKeysTexts()
    {
        ITranslationHelper text = this.Helper.Translation;
        return new KeysTexts(
            text.Get("keys.button").ToString(),
            text.Get("keys.title").ToString(),
            text.Get("keys.how").ToString(),
            text.Get("keys.listening").ToString(),
            text.Get("keys.keyboard").ToString(),
            text.Get("keys.gamepad").ToString(),
            new[]
            {
                text.Get("keys.action.contains").ToString(),
                text.Get("keys.action.notcontains").ToString(),
                text.Get("keys.action.finish").ToString(),
                text.Get("keys.action.leave").ToString()
            },
            text.Get("keys.assigned").ToString(),
            text.Get("keys.swapped").ToString(),
            text.Get("keys.keyrefused").ToString(),
            text.Get("keys.padrefused").ToString(),
            text.Get("keys.resetdone").ToString(),
            text.Get("keys.reset").ToString(),
            text.Get("keys.done").ToString(),
            text.Get("keys.help").ToString());
    }

    /// <summary>
    /// The Endless Mode run ended (once per run): with points, the score goes to the board of the game and to the special orders, and a new
    /// top of the board is told to the players, like Junimo Kart does.
    /// </summary>
    private void OnEndlessEnded(EndlessRun run)
    {
        if (run.Score <= 0)
            return;

        bool top = EndlessBoard.Register(Game1.player, run.Score, message => this.Monitor.Log(message, LogLevel.Info));
        if (!top)
            return;

        try
        {
            Multiplayer multiplayer = this.Helper.Reflection.GetField<Multiplayer>(typeof(Game1), "multiplayer").GetValue();
            multiplayer.globalChatInfoMessage("JunimoKartHighScore", Game1.player.Name);
            this.Monitor.Log("[test] The message of the new top score was sent to the players.", LogLevel.Info);
        }
        catch (Exception exception)
        {
            this.Monitor.Log($"The message of the new top score couldn't be sent: {exception.Message}", LogLevel.Warn);
        }
    }

    /// <summary>A puzzle of the Endless Mode run was solved: the best score of the save is kept if the run passed it.</summary>
    private void OnEndlessSolved(EndlessRun run, int gained)
    {
        this.MarkDone(DoneMode.Endless, run.Current);
        EndlessBestStore.Save(Game1.player, run.Best);
        this.Monitor.Log($"[test] Endless Mode: puzzle {run.Number} gave {gained} points, the score is {run.Score} and the best is {run.Best}.", LogLevel.Info);
    }

    /// <summary>Draws the 30 puzzles of a new run and builds the one it starts at. Returns null if that one can't be built.</summary>
    private RunSetup? CreateFreshRun(PuzzlePool puzzles, int startIndex, bool eraseSaved = false)
    {
        var random = new Random();
        PoolEntry?[] entries = puzzles.DrawProgressRun(random, this.lastRunSources);
        this.lastRunSources.Clear();
        foreach (PoolEntry? entry in entries)
        {
            if (entry is not null)
                this.lastRunSources.Add(entry.Source);
        }

        var run = new ProgressRun(puzzles, entries, random, message => this.Monitor.Log(message, LogLevel.Warn), startIndex);
        PuzzleImage? first = run.TryLoadCurrent();
        if (first is null)
            return null;

        if (eraseSaved)
            RunProgressStore.Clear(Game1.player);

        return new RunSetup(run, first);
    }

    /// <summary>A puzzle of the run was solved: it is saved (the next one is where the run goes on), and the last one gives the rewards and erases the save.</summary>
    private void OnRunSolved(ProgressRun run, bool last)
    {
        this.MarkDone(DoneMode.Progress, run.Current);
        if (last)
        {
            RunProgressStore.Clear(Game1.player);
            this.OnRunWon();
            return;
        }

        RunProgressStore.Save(Game1.player, run);
        this.Monitor.Log($"[test] Saved: the run goes on at puzzle {run.Index + 2} of {ProgressRun.Total}.", LogLevel.Info);
    }

    /// <summary>
    /// The rewards of beating Progress Mode, the same as Junimo Kart gives: the letter with the arcade system for tomorrow (only if the player
    /// doesn't have it or isn't going to get it), and the message to the players, every time.
    /// </summary>
    private void OnRunWon()
    {
        try
        {
            Farmer player = Game1.player;
            if (!player.hasOrWillReceiveMail(KartWinKey))
            {
                Game1.addMailForTomorrow(KartWinKey);
                this.Monitor.Log($"[test] The letter '{KartWinKey}' was queued for tomorrow.", LogLevel.Info);
            }
            else
            {
                this.Monitor.Log($"[test] The player already has or will receive the letter '{KartWinKey}', so it wasn't queued again.", LogLevel.Info);
            }

            // Game1.multiplayer isn't public, so it is read with SMAPI's reflection (once per win, not while playing)
            Multiplayer multiplayer = this.Helper.Reflection.GetField<Multiplayer>(typeof(Game1), "multiplayer").GetValue();
            multiplayer.globalChatInfoMessage(KartWinKey, player.Name);
            this.Monitor.Log("[test] The message to the players was sent.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"The rewards of the run couldn't be given: {ex}", LogLevel.Error);
        }
    }

    private GameTexts CreateTexts()
    {
        ITranslationHelper text = this.Helper.Translation;
        return new GameTexts(
            text.Get("test.hint"),
            text.Get("game.finish"),
            text.Get("game.continue"),
            text.Get("game.restart"),
            text.Get("game.message.wrong"),
            text.Get("game.message.solved"),
            text.Get("game.leave.question"),
            text.Get("game.leave.yes"),
            text.Get("game.leave.no"));
    }

    private IMinigame CreateGame(int kartMode, NonogramPuzzle puzzle, string puzzleName, Color[]? colors = null, bool showName = true)
    {
        string modeKey = kartMode == KartProgressMode ? "test.mode.progress" : kartMode == FreePlayTestMode ? "test.mode.free" : "test.mode.unknown";
        ITranslationHelper text = this.Helper.Translation;
        string header = showName ? $"{text.Get("test.title")} - {text.Get(modeKey)} - {puzzleName}" : $"{text.Get("test.title")} - {text.Get(modeKey)}";
        GameTexts texts = this.CreateTexts();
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

    private void OnProgressCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        string action = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;
        if (action == "clear")
        {
            RunProgressStore.Clear(Game1.player);
            this.Monitor.Log("The saved run was erased.", LogLevel.Info);
        }
        else if (action == "break")
        {
            RunProgressStore.SaveBroken(Game1.player);
            this.Monitor.Log("A saved run which doesn't match the puzzle list was saved.", LogLevel.Info);
        }

        this.Monitor.Log(RunProgressStore.Describe(Game1.player), LogLevel.Info);
    }

    /// <summary>The puzzle was solved in a mode: it is marked in the save, and when it was the last one missing, the achievement is given.</summary>
    private void MarkDone(DoneMode mode, PoolEntry? entry)
    {
        if (entry is null || !Context.IsWorldReady)
            return;

        PuzzleDoneStore done = PuzzleDoneStore.Load(Game1.player);
        if (done.Mark(mode, entry.Source))
            this.AfterDone(done);
    }

    /// <summary>Gives the achievement for every puzzle when all the puzzles of the pool were solved, in any of the modes.</summary>
    private void AfterDone(PuzzleDoneStore done)
    {
        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null || NonogramAchievement.Has(Game1.player))
            return;

        if (done.CountDone(puzzles.All) >= puzzles.Count)
            NonogramAchievement.Give(Game1.player, message => this.Monitor.Log(message, LogLevel.Info));
    }

    /// <summary>The list of Free Mode, or null if the puzzles can't be read.</summary>
    private IMinigame? CreateFreeList()
    {
        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null)
            return null;

        ITranslationHelper text = this.Helper.Translation;
        var freeTexts = new FreeTexts(
            text.Get("free.title").ToString(),
            text.Get("free.done").ToString(),
            text.Get("free.progress").ToString(),
            text.Get("free.endless").ToString(),
            text.Get("free.free").ToString(),
            text.Get("game.level").ToString(),
            text.Get("free.tab.all").ToString(),
            text.Get("free.tab.todo").ToString(),
            text.Get("free.alldone").ToString());

        return new FreeListMinigame(puzzles, PuzzleDoneStore.Load(Game1.player), freeTexts, this.CreateTexts(), message => this.Monitor.Log(message, LogLevel.Info), this.AfterDone);
    }

    private void OnDoneCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null)
            return;

        PuzzleDoneStore done = PuzzleDoneStore.Load(Game1.player);
        string option = args.Length > 0 ? args[0] : string.Empty;
        if (option.Equals("reset", StringComparison.OrdinalIgnoreCase))
        {
            done.Clear();
            NonogramAchievement.Take(Game1.player);
            this.Monitor.Log("All the marks were erased and the achievement was taken away.", LogLevel.Info);
        }
        else if (option.Equals("almost", StringComparison.OrdinalIgnoreCase))
        {
            PoolEntry? left = FreeListState.FirstPuzzle(FreeListState.BuildRows(puzzles.All));
            var others = new List<string>();
            foreach (PoolEntry entry in puzzles.All)
            {
                if (entry != left)
                    others.Add(entry.Source);
            }

            done.MarkMany(DoneMode.Free, others);
            this.Monitor.Log($"Every puzzle but one is marked as solved in Free Mode. The one left is the first of the list: {left?.Name} (level {left?.Level}).", LogLevel.Info);
        }

        PuzzleDoneStore now = PuzzleDoneStore.Load(Game1.player);
        int progress = 0;
        int endless = 0;
        int free = 0;
        foreach (PoolEntry entry in puzzles.All)
        {
            if (now.IsDone(DoneMode.Progress, entry.Source))
                progress++;
            if (now.IsDone(DoneMode.Endless, entry.Source))
                endless++;
            if (now.IsDone(DoneMode.Free, entry.Source))
                free++;
        }

        this.Monitor.Log($"Solved in Progress Mode: {progress}, in Endless Mode: {endless}, in Free Mode: {free}; in any mode: {now.CountDone(puzzles.All)} of {puzzles.Count}. Achievement: {NonogramAchievement.Has(Game1.player)}.", LogLevel.Info);
    }

    private void OnEndlessCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        if (args.Length > 0 && args[0].Equals("clear", StringComparison.OrdinalIgnoreCase))
        {
            EndlessBestStore.Clear(Game1.player);
            this.Monitor.Log("The best Endless Mode score was erased.", LogLevel.Info);
        }

        this.Monitor.Log($"The best Endless Mode score of this save is {EndlessScore.Format(EndlessBestStore.Load(Game1.player))}.", LogLevel.Info);
    }

    private void OnPoolCommand(string command, string[] args)
    {
        PuzzlePool? puzzles = this.GetPool();
        if (puzzles is null)
            return;

        this.Monitor.Log($"The pool has {puzzles.Count} puzzles:", LogLevel.Info);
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
        int nothingToCross = 0;
        foreach (PoolEntry entry in puzzles.All)
        {
            PuzzleImage? image = puzzles.Build(entry, message => this.Monitor.Log(message, LogLevel.Warn));
            if (image is null)
            {
                failed++;
            }
            else if (image.Puzzle.HasNothingToCross)
            {
                nothingToCross++;
                this.Monitor.Log($"Nothing to cross, only to fill: {entry.Name} ({entry.Source}).", LogLevel.Warn);
            }
        }

        this.Monitor.Log($"Built {puzzles.Count - failed} of {puzzles.Count} puzzles in {watch.ElapsedMilliseconds} ms ({failed} failed, {nothingToCross} with nothing to cross).", failed == 0 && nothingToCross == 0 ? LogLevel.Info : LogLevel.Warn);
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

        if (Game1.activeClickableMenu != null)
        {
            this.Monitor.Log("Close the menu first (the inventory, the pause menu and so on), then run the command again.", LogLevel.Warn);
            return;
        }

        int mode = KartProgressMode;
        string puzzleName = "cross";
        bool demo = false;
        bool fromPool = false;
        bool fromRun = false;
        bool skip = false;
        bool endless = false;
        bool list = false;
        bool keys = false;
        int level = 0;
        int second = 0;
        bool hasNumber = false;
        foreach (string arg in args)
        {
            if (arg.Equals("progress", StringComparison.OrdinalIgnoreCase))
                mode = KartProgressMode;
            else if (arg.Equals("free", StringComparison.OrdinalIgnoreCase))
                mode = FreePlayTestMode;
            else if (arg.Equals("endless", StringComparison.OrdinalIgnoreCase))
                endless = true;
            else if (arg.Equals("list", StringComparison.OrdinalIgnoreCase))
                list = true;
            else if (arg.Equals("keys", StringComparison.OrdinalIgnoreCase))
                keys = true;
            else if (arg.Equals("demo", StringComparison.OrdinalIgnoreCase))
                demo = true;
            else if (arg.Equals("pool", StringComparison.OrdinalIgnoreCase))
                fromPool = true;
            else if (arg.Equals("run", StringComparison.OrdinalIgnoreCase))
                fromRun = true;
            else if (arg.Equals("skip", StringComparison.OrdinalIgnoreCase))
                skip = true;
            else if (int.TryParse(arg, out int number))
            {
                // the first number is the level (or the start score of an Endless Mode run), the second is the number of its first puzzle
                if (hasNumber)
                    second = number;
                else
                    level = number;

                hasNumber = true;
            }
            else
                puzzleName = arg;
        }

        if (keys)
        {
            IMinigame? keysScreen = this.CreateKeysScreen();
            if (keysScreen is null)
                this.Monitor.Log("The \"Change keys\" screen couldn't open (see the lines above).", LogLevel.Warn);
            else
                Game1.currentMinigame = keysScreen;

            return;
        }

        if (list && mode == FreePlayTestMode)
        {
            IMinigame? freeList = this.CreateFreeList();
            if (freeList is null)
                this.Monitor.Log("The list of Free Mode couldn't open (see the lines above).", LogLevel.Warn);
            else
                Game1.currentMinigame = freeList;

            return;
        }

        if (endless)
        {
            if (level < 0 || (hasNumber && second != 0 && second < 1))
            {
                this.Monitor.Log("The start score is 0 or more, and the number of the first puzzle is 1 or more.", LogLevel.Warn);
                return;
            }

            IMinigame? endlessGame = this.CreateEndless(level, Math.Max(1, second));
            if (endlessGame is null)
                this.Monitor.Log("The Endless Mode run couldn't start (see the lines above).", LogLevel.Warn);
            else
                Game1.currentMinigame = endlessGame;

            return;
        }

        if (fromRun)
        {
            // a whole run; the number is the level to start at, and 'skip' starts at the last puzzle
            if (level < 0 || level > PuzzlePool.Levels)
            {
                this.Monitor.Log($"The level is a number from 1 to {PuzzlePool.Levels}.", LogLevel.Warn);
                return;
            }

            int startIndex = skip ? ProgressRun.Total - 1 : Math.Max(0, level - 1) * PuzzlePool.PuzzlesPerLevel;
            IMinigame? run = this.CreateRun(startIndex, resume: false);
            if (run is null)
                this.Monitor.Log("The run couldn't start (see the lines above).", LogLevel.Warn);
            else
                Game1.currentMinigame = run;

            return;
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
            Game1.currentMinigame = this.CreateGame(mode, image.Puzzle, image.Name, image.Colors, showName: false);
            return;
        }

        this.Monitor.Log("Couldn't build a puzzle after 20 tries.", LogLevel.Warn);
    }
}
