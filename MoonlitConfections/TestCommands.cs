using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using StardewModdingAPI;
using StardewValley;

namespace MoonlitConfections;

/// <summary>The test commands which take the save to the end of a stage of the mod, or to the moment a note of the book is reached, and the command which shows the state of the save. They only touch what the mod itself would have done at that point: flags, letters, recipes learned, the recipe book and the counters. They never touch the season, the day, money or ingredients.</summary>
internal sealed partial class ModEntry
{
    /// <summary>The stages of the mod, in order, with the command which takes the save to the end of each.</summary>
    private static readonly (string Command, string Name)[] StageList =
    {
        ("moonlit_stage_clean", "Clean save"),
        ("moonlit_stage_first_harvest", "First harvest (letter 1 arrives tomorrow)"),
        ("moonlit_stage_letter1_read", "Letter 1 read (letter 2 arrives tomorrow)"),
        ("moonlit_stage_letter2_read", "Letter 2 read (Spirit Roaster recipe)"),
        ("moonlit_stage_first_cocoa", "First Gem Cocoa (letter 3 arrives tomorrow)"),
        ("moonlit_stage_letter3_read", "Letter 3 read (the cart offers the table)"),
        ("moonlit_stage_table_bought", "Table bought"),
        ("moonlit_stage_tier1_done", "Tier I made (Tier II unlocked, recipe book received)"),
        ("moonlit_stage_tier2_done", "Tier II made (Tier III unlocked)"),
        ("moonlit_stage_tier3_done", "Tier III made (Tier IV unlocked)"),
        ("moonlit_stage_fillings_done", "Tier IV fillings made"),
        ("moonlit_stage_crown_made", "Moonlit Crown made"),
        ("moonlit_stage_crown_gifted", "Moonlit Crown given as a gift (the ending letter arrives tomorrow)"),
        ("moonlit_stage_ending_letter", "Ending letter read (the scene waits on the Beach)"),
        ("moonlit_stage_ending_seen", "Ending scene seen (note 11)")
    };

    /// <summary>The commands which take the save to the moment each note of the book is reached (note 1 is the first).</summary>
    private static readonly (string Command, string Name)[] NoteCommandList =
    {
        ("moonlit_note1_book_received", "the recipe book is received"),
        ("moonlit_note2_tier1_made", "the four Tier I chocolates are made"),
        ("moonlit_note3_first_tier2", "the first Tier II chocolate is made"),
        ("moonlit_note4_tier2_made", "the two Tier II chocolates are made"),
        ("moonlit_note5_first_tier3", "the first Tier III chocolate is made"),
        ("moonlit_note6_tier3_made", "the two Tier III chocolates are made"),
        ("moonlit_note7_first_filling", "the first Tier IV filling is made"),
        ("moonlit_note8_fillings_made", "the three Tier IV fillings are made"),
        ("moonlit_note9_crown_ingredients", "everything the Moonlit Crown needs is in the backpack"),
        ("moonlit_note10_crown_made", "the Moonlit Crown is made"),
        ("moonlit_note11_ending", "the final scene is seen")
    };

    /// <summary>The recipes which have a counter, in order: the four of Tier I (0 to 3), the two of Tier II (4 and 5), the two of Tier III (6 and 7), the three fillings of Tier IV (8 to 10) and the Moonlit Crown (11).</summary>
    private const int RecipeCount = 12;

    /// <summary>What a stage or a note leaves in the save.</summary>
    private sealed class Progress
    {
        public bool InvitationScheduled;
        public bool InvitationRead;
        public bool RoasterScheduled;
        public bool RoasterRead;
        public bool WorkshopScheduled;
        public bool WorkshopRead;
        public bool TableBought;
        public bool BookReceived;
        public bool CrownReady;
        public bool CrownGiven;
        public bool EndingLetterScheduled;
        public bool EndingLetterRead;
        public bool EndingDone;

        /// <summary>The highest tier unlocked (1 means only Tier I).</summary>
        public int UnlockedUpTo = 1;

        /// <summary>How many times each recipe was made.</summary>
        public readonly int[] Made = new int[RecipeCount];

        /// <summary>Set the counter of some recipes in a row.</summary>
        public void Fill(int first, int count, int times)
        {
            for (int i = first; i < first + count; i++)
                this.Made[i] = times;
        }
    }

    /// <summary>The save at the end of a stage, which includes all the stages before it.</summary>
    private static Progress ProgressOfStage(int stage)
    {
        var p = new Progress();
        if (stage >= 1)
            p.InvitationScheduled = true;
        if (stage >= 2)
        {
            p.InvitationScheduled = false;
            p.InvitationRead = true;
            p.RoasterScheduled = true;
        }
        if (stage >= 3)
        {
            p.RoasterScheduled = false;
            p.RoasterRead = true;
        }
        if (stage >= 4)
            p.WorkshopScheduled = true;
        if (stage >= 5)
        {
            p.WorkshopScheduled = false;
            p.WorkshopRead = true;
        }
        if (stage >= 6)
            p.TableBought = true;
        if (stage >= 7)
        {
            p.Fill(0, 4, 3);
            p.UnlockedUpTo = 2;
            p.BookReceived = true;
        }
        if (stage >= 8)
        {
            p.Fill(4, 2, 3);
            p.UnlockedUpTo = 3;
        }
        if (stage >= 9)
        {
            p.Fill(6, 2, 2);
            p.UnlockedUpTo = 4;
        }
        if (stage >= 10)
            p.Fill(8, 3, 1);
        if (stage >= 11)
        {
            p.Made[11] = 1;
            p.CrownReady = true;
        }
        if (stage >= 12)
        {
            p.CrownGiven = true;
            p.EndingLetterScheduled = true;
        }
        if (stage >= 13)
        {
            p.EndingLetterScheduled = false;
            p.EndingLetterRead = true;
        }
        if (stage >= 14)
            p.EndingDone = true;
        return p;
    }

    /// <summary>The save at the moment a note is reached: the table is bought and the book is received, and only what that note needs is made.</summary>
    private static Progress ProgressOfNote(int note)
    {
        Progress p = ProgressOfStage(6);
        p.BookReceived = true;
        if (note >= 2)
            p.Fill(0, 4, 1);
        if (note >= 3)
        {
            p.Fill(0, 4, 3);
            p.UnlockedUpTo = 2;
            p.Made[4] = 1;
        }
        if (note >= 4)
            p.Fill(4, 2, 1);
        if (note >= 5)
        {
            p.Fill(4, 2, 3);
            p.UnlockedUpTo = 3;
            p.Made[6] = 1;
        }
        if (note >= 6)
            p.Fill(6, 2, 1);
        if (note >= 7)
        {
            p.Fill(6, 2, 2);
            p.UnlockedUpTo = 4;
            p.Made[8] = 1;
        }
        if (note >= 8)
            p.Fill(8, 3, 1);
        if (note >= 9)
            p.CrownReady = true;
        if (note >= 10)
            p.Made[11] = 1;
        if (note >= 11)
        {
            p.CrownGiven = true;
            p.EndingLetterRead = true;
            p.EndingDone = true;
        }
        return p;
    }

    /// <summary>The IDs of the recipes with a counter, in the order of <see cref="RecipeCount"/>.</summary>
    private string[] RecipeIds => new[]
    {
        this.MoonlitBarId, this.PhantomTruffleId, this.HoneyWispId, this.MidnightHeartId,
        this.AutumnEmberId, this.DawnMochaId,
        this.StarlitPralineId, this.AncientReverieId,
        this.MemoryBeginningsId, this.HeartJourneyId, this.CrownMasteryId,
        this.MoonlitCrownId
    };

    private void RegisterTestCommands(IModHelper helper)
    {
        for (int i = 0; i < StageList.Length; i++)
        {
            int stage = i;
            helper.ConsoleCommands.Add(StageList[i].Command, $"Takes the save to the end of the stage \"{StageList[i].Name}\", with all the stages before it. It only changes flags, letters, recipes, the recipe book and counters.", (command, args) => this.OnStageCommand(stage));
        }

        for (int i = 0; i < NoteCommandList.Length; i++)
        {
            int note = i + 1;
            helper.ConsoleCommands.Add(NoteCommandList[i].Command, $"Takes the save to the moment note {note} of the book is reached ({NoteCommandList[i].Name}). The message of the new note shows in a few seconds.", (command, args) => this.OnNoteCommand(note));
        }

        helper.ConsoleCommands.Add("moonlit_give_roaster", "Adds a Spirit Roaster to your backpack, ready to place. It's the mod's own test command.", (command, args) => this.OnGiveMachineCommand($"(BC){this.SpiritRoasterId}"));
        helper.ConsoleCommands.Add("moonlit_give_table", "Adds a Chocolatier Table to your backpack, ready to place. It's the mod's own test command.", (command, args) => this.OnGiveMachineCommand($"(BC){this.ChocolatierTableId}"));
        helper.ConsoleCommands.Add("moonlit_status", "Shows in which stage the save is, the list of stages, the letters, recipes, book, tiers, counters, notes and the Moonlit Crown.", this.OnStatusCommand);
    }

    /// <summary>Add a machine (a big craftable) to the backpack, or drop it at the player's feet if the backpack is full.</summary>
    private void OnGiveMachineCommand(string qualifiedId)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Item machine = ItemRegistry.Create(qualifiedId);
        if (!Game1.player.addItemToInventoryBool(machine))
            Game1.createItemDebris(machine, Game1.player.getStandingPosition(), Game1.player.FacingDirection);
        this.Monitor.Log($"Added {machine.DisplayName}.", LogLevel.Info);
    }

    private void OnStageCommand(int stage)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        this.ApplyProgress(ProgressOfStage(stage), notesBefore: null);

        string hint = stage is 1 or 2 or 4 or 12 ? " Sleep to get the letter." : stage == 13 ? " Go to the Beach to see the scene." : "";
        this.Monitor.Log($"Stage {stage} is done: {StageList[stage].Name}.{hint}", LogLevel.Info);
    }

    private void OnNoteCommand(int note)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        this.ApplyProgress(ProgressOfNote(note), notesBefore: note);
        this.Monitor.Log($"Note {note} was just reached ({NoteCommandList[note - 1].Name}).", LogLevel.Info);
    }

    /// <summary>Clear everything the mod keeps in the save and the player's letters, recipes and book, then put in what the progress says.</summary>
    /// <param name="notesBefore">The note just reached, or null for a stage. For a note, the notes before it count as told and seen. For a stage, every note reached counts as told (no message) and none as seen.</param>
    private void ApplyProgress(Progress p, int? notesBefore)
    {
        Farmer player = Game1.player;
        string modId = this.ModManifest.UniqueID;

        // clear: the flags and counters of the mod (the ghosts of the hunt are not touched)
        string madePrefix = $"{modId}/Made/";
        string unlockedPrefix = $"{modId}/Unlocked/";
        foreach (string key in player.modData.Keys.Where(k => k.StartsWith(madePrefix) || k.StartsWith(unlockedPrefix)
            || k == this.BookReceivedKey || k == this.BookPendingKey || k == this.NotesSeenKey || k == this.NotesNotifiedKey
            || k == this.CrownReadyKey || k == this.CrownGivenKey || k == this.TableBoughtKey
            || k == this.HeartsGivenKey || k == this.EndingDoneKey || k == this.FestivalYearKey || k == this.FestivalDayKey || k == this.FestivalMetKey).ToList())
        {
            player.modData.Remove(key);
        }

        // clear: the letters of the mod, wherever they are, and the recipes the letters and the cart give
        foreach (string letter in new[] { this.InvitationLetterId, this.RoasterLetterId, this.WorkshopLetterId, this.LightsLetterId, this.EndingLetterId })
        {
            player.mailReceived.Remove(letter);
            while (player.mailForTomorrow.Remove(letter)) { }
            while (player.mailbox.Remove(letter)) { }
        }
        this.OnDayEndingFestival();
        this.EndingWatch = false;
        this.EndingPlaying = false;
        player.eventsSeen.Remove(this.EndingEventId);
        player.achievements.Remove(NewTomorrowAchievementId);
        player.achievements.Remove(EveryHeartGivenAchievementId);
        player.craftingRecipes.Remove(this.SpiritRoasterId);
        player.craftingRecipes.Remove(this.ChocolatierTableId);

        // clear: the recipe book, wherever it is in the backpack
        string bookId = $"(O){this.RecipeBookId}";
        IList<Item> items = player.Items;
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i]?.QualifiedItemId == bookId)
                items[i] = null!;
        }

        // the letters
        if (p.InvitationRead)
            player.mailReceived.Add(this.InvitationLetterId);
        if (p.InvitationScheduled)
            player.mailForTomorrow.Add(this.InvitationLetterId);
        if (p.RoasterRead)
        {
            player.mailReceived.Add(this.RoasterLetterId);
            if (!player.craftingRecipes.ContainsKey(this.SpiritRoasterId))
                player.craftingRecipes.Add(this.SpiritRoasterId, 0);
        }
        if (p.RoasterScheduled)
            player.mailForTomorrow.Add(this.RoasterLetterId);
        if (p.WorkshopRead)
            player.mailReceived.Add(this.WorkshopLetterId);
        if (p.WorkshopScheduled)
            player.mailForTomorrow.Add(this.WorkshopLetterId);
        if (p.EndingLetterRead)
            player.mailReceived.Add(this.EndingLetterId);
        if (p.EndingLetterScheduled)
            player.mailForTomorrow.Add(this.EndingLetterId);

        // the table
        if (p.TableBought)
        {
            if (!player.craftingRecipes.ContainsKey(this.ChocolatierTableId))
                player.craftingRecipes.Add(this.ChocolatierTableId, 0);
            player.modData[this.TableBoughtKey] = "1";
        }

        // the counters, the tiers and the Crown
        string[] ids = this.RecipeIds;
        for (int i = 0; i < ids.Length; i++)
        {
            if (p.Made[i] > 0)
                player.modData[this.MadeKeyFor($"(O){ids[i]}")] = p.Made[i].ToString();
        }
        for (int tier = 2; tier <= p.UnlockedUpTo; tier++)
            player.modData[this.UnlockKey(tier)] = Game1.Date.TotalDays.ToString();
        if (p.CrownReady)
            player.modData[this.CrownReadyKey] = "1";
        if (p.CrownGiven)
            player.modData[this.CrownGivenKey] = "true";
        if (p.EndingDone)
        {
            player.modData[this.EndingDoneKey] = "1";
            player.eventsSeen.Add(this.EndingEventId);
        }

        // the book comes into the backpack, the way it does in the game
        if (p.BookReceived)
        {
            player.modData[this.BookReceivedKey] = "1";
            Item book = ItemRegistry.Create(bookId);
            if (!player.addItemToInventoryBool(book))
                Game1.createItemDebris(book, player.getStandingPosition(), player.FacingDirection);
        }

        // the notes told and seen
        var told = new StringBuilder();
        if (notesBefore is int note)
        {
            // the first note comes with the book, so it counts as told
            int toldUpTo = Math.Max(1, note - 1);
            for (int number = 1; number <= toldUpTo; number++)
                told.Append(told.Length > 0 ? "," : "").Append(number);
            if (note > 1)
                player.modData[this.NotesSeenKey] = told.ToString();
        }
        else if (p.BookReceived)
        {
            ChocolateEntry[]? entries = null;
            for (int number = 1; number <= NoteCount; number++)
            {
                if (this.IsNoteUnlocked(number, ref entries))
                    told.Append(told.Length > 0 ? "," : "").Append(number);
            }
        }
        if (told.Length > 0)
            player.modData[this.NotesNotifiedKey] = told.ToString();

        this.ResetNotesCache();
        this.CrownGivenKnown = false;
        this.StartEndingWatch();
        this.StartHeartsDay();
    }

    /// <summary>The stage the save is in: the last one whose end was reached.</summary>
    private int CurrentStage()
    {
        Farmer player = Game1.player;
        if (this.IsEndingDone())
            return 14;
        if (player.mailReceived.Contains(this.EndingLetterId))
            return 13;
        if (player.modData.ContainsKey(this.CrownGivenKey))
            return 12;
        if (this.IsCrownMade())
            return 11;

        ChocolateEntry[] entries = this.CreateMenuEntries(revealLocked: true);
        if (this.IsTierUnlocked(4))
            return this.TierMade(entries, 4, all: true) ? 10 : 9;
        if (this.IsTierUnlocked(3))
            return 8;
        if (this.IsTierUnlocked(2))
            return 7;
        if (player.modData.ContainsKey(this.TableBoughtKey) || player.craftingRecipes.ContainsKey(this.ChocolatierTableId))
            return 6;
        if (player.mailReceived.Contains(this.WorkshopLetterId))
            return 5;
        if (player.hasOrWillReceiveMail(this.WorkshopLetterId))
            return 4;
        if (player.mailReceived.Contains(this.RoasterLetterId))
            return 3;
        if (player.mailReceived.Contains(this.InvitationLetterId))
            return 2;
        return player.hasOrWillReceiveMail(this.InvitationLetterId) ? 1 : 0;
    }

    /// <summary>Where a letter is: read, in the mailbox, coming tomorrow or not yet.</summary>
    private string LetterState(string letterId)
    {
        Farmer player = Game1.player;
        if (player.mailReceived.Contains(letterId))
            return "read";
        if (player.mailbox.Contains(letterId))
            return "in the mailbox";
        return player.mailForTomorrow.Contains(letterId) ? "arrives tomorrow" : "not yet";
    }

    private void OnStatusCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Farmer player = Game1.player;
        int current = this.CurrentStage();
        var text = new StringBuilder();
        text.AppendLine($"Stage: {current}, {StageList[current].Name}.");
        for (int i = 0; i < StageList.Length; i++)
            text.AppendLine($"  {(i == current ? ">" : " ")} {i,2}  {StageList[i].Command}: {StageList[i].Name}");

        text.AppendLine($"Letters: invitation {this.LetterState(this.InvitationLetterId)}, second {this.LetterState(this.RoasterLetterId)}, third {this.LetterState(this.WorkshopLetterId)}.");
        text.AppendLine($"Recipes: Spirit Roaster {player.craftingRecipes.ContainsKey(this.SpiritRoasterId)}, Chocolatier Table {player.craftingRecipes.ContainsKey(this.ChocolatierTableId)}, table bought {player.modData.ContainsKey(this.TableBoughtKey)}.");

        string bookId = $"(O){this.RecipeBookId}";
        text.AppendLine($"Book: received {player.modData.ContainsKey(this.BookReceivedKey)}, on the way {player.modData.ContainsKey(this.BookPendingKey)}, in the backpack {player.Items.Any(item => item?.QualifiedItemId == bookId)}.");

        string[] ids = this.RecipeIds;
        var made = new StringBuilder();
        for (int i = 0; i < ids.Length; i++)
        {
            string key = this.MadeKeyFor($"(O){ids[i]}");
            string name = ItemRegistry.GetDataOrErrorItem($"(O){ids[i]}").DisplayName;
            made.Append(made.Length > 0 ? ", " : "").Append(name).Append(' ').Append(player.modData.TryGetValue(key, out string? value) ? value : "0");
        }
        text.AppendLine($"Made: {made}.");

        player.modData.TryGetValue(this.NotesNotifiedKey, out string? told);
        player.modData.TryGetValue(this.NotesSeenKey, out string? seen);
        ChocolateEntry[]? entries = null;
        var reached = new StringBuilder();
        for (int number = 1; number <= NoteCount; number++)
        {
            if (this.IsNoteUnlocked(number, ref entries))
                reached.Append(reached.Length > 0 ? "," : "").Append(number);
        }
        text.AppendLine($"Notes: reached {(reached.Length > 0 ? reached.ToString() : "none")}, told {told ?? "none"}, seen {seen ?? "none"}.");
        text.AppendLine($"Moonlit Crown: ingredients together {player.modData.ContainsKey(this.CrownReadyKey)}, made {this.IsCrownMade()}, given as a gift {player.modData.ContainsKey(this.CrownGivenKey)}.");
        text.AppendLine($"Festival: {this.FestivalState()}");
        text.AppendLine($"Ending: {this.EndingState()}");
        text.AppendLine($"Hearts: {this.HeartsState()}");
        this.Monitor.Log(text.ToString().TrimEnd(), LogLevel.Info);

        this.LogTierProgress();
    }
}
