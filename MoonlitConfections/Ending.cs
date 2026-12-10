using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewValley;

namespace MoonlitConfections;

/// <summary>The final event: the morning after the first Moonlit Crown was given, a letter asks the player to go to the Beach, where the Old Mariner closes the story. Afterwards, note 11 reaches the book and the achievement New Tomorrow is given. Everything is event driven: the only thing checked often is a flag, and only from the first Crown given until the scene ends.</summary>
internal sealed partial class ModEntry
{
    /// <summary>The number of the achievement in Data/Achievements. It is high on purpose, so it doesn't meet the numbers of the game.</summary>
    private const int NewTomorrowAchievementId = 930001;

    private string EndingLetterId = null!;
    private string EndingEventId = null!;
    private string EndingDoneKey = null!;

    /// <summary>Whether the mod waits for the scene to be seen: from the first Crown given until the scene ends.</summary>
    private bool EndingWatch;

    /// <summary>Whether the scene was seen playing, to know when it ends.</summary>
    private bool EndingPlaying;

    private void InitEnding(string modId)
    {
        this.EndingLetterId = $"{modId}_EndingLetter";
        this.EndingEventId = $"{modId}_Ending";
        this.EndingDoneKey = $"{modId}/EndingDone";
    }

    private bool IsEndingDone() => Game1.player.modData.ContainsKey(this.EndingDoneKey);

    /// <summary>Whether the first Crown was given and the scene wasn't seen yet.</summary>
    private bool ShouldWatchEnding() => Game1.player.modData.ContainsKey(this.CrownGivenKey) && !this.IsEndingDone();

    /// <summary>At the end of the day: if a Moonlit Crown was given, the letter comes tomorrow, once.</summary>
    private void ScheduleEndingLetter()
    {
        Farmer player = Game1.player;
        if (player.modData.ContainsKey(this.CrownGivenKey) && !player.hasOrWillReceiveMail(this.EndingLetterId))
            player.mailForTomorrow.Add(this.EndingLetterId);
    }

    /// <summary>A day began or a save was loaded: wait for the scene if it is due.</summary>
    private void StartEndingWatch()
    {
        this.EndingPlaying = false;
        this.EndingWatch = this.ShouldWatchEnding();
    }

    /// <summary>While the scene is waited for, twice every 20 ticks at most: see when it plays and when it ends, and then give what comes after it.</summary>
    private void CheckEnding()
    {
        if (!Context.IsWorldReady)
            return;

        if (Game1.eventUp)
        {
            if (!this.EndingPlaying && Game1.currentLocation?.currentEvent?.id == this.EndingEventId)
                this.EndingPlaying = true;
            return;
        }

        if (!this.EndingPlaying)
            return;

        this.EndingPlaying = false;
        this.EndingWatch = false;
        Game1.player.modData[this.EndingDoneKey] = "1";
        this.NotesDirty = true;
        this.GiveNewTomorrow();
    }

    /// <summary>Give the achievement New Tomorrow. If the game refuses an achievement it doesn't know, the mod only says so in the log.</summary>
    private void GiveNewTomorrow()
    {
        try
        {
            Game1.getAchievement(NewTomorrowAchievementId);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Could not give the achievement New Tomorrow: {ex.Message}", LogLevel.Warn);
        }
    }

    /// <summary>The script of the scene, with the lines of the translation. The Old Mariner stands on the east side of the Beach, where the game puts him on rainy days, and the player a few tiles to his left.</summary>
    private string BuildEndingScript()
    {
        string Line(string key) => this.Helper.Translation.Get(key).ToString().Replace('"', '\'');
        string Say(string key) => $"speak Mariner \"{Line(key)}\"";

        // the three answers of the player, and what the Old Mariner says to each
        string question = $"quickQuestion {Line("ending.question")}#{Line("ending.answer.1")}#{Line("ending.answer.2")}#{Line("ending.answer.3")}"
            + $"(break){Say("ending.reply.1")}(break){Say("ending.reply.2")}(break){Say("ending.reply.3")}";

        return string.Join("/", new[]
        {
            "moonlightJellies",
            "76 6",
            "farmer 77 5 1",
            "skippable",
            "addTemporaryActor Mariner 16 32 80 5 3 false character",
            "pause 1500",
            Say("ending.line.1"),
            Say("ending.line.2"),
            Say("ending.line.3"),
            Say("ending.line.4"),
            Say("ending.line.5"),
            Say("ending.line.6"),
            Say("ending.line.7"),
            Say("ending.line.8"),
            Say("ending.line.9"),
            Say("ending.line.10"),
            question,
            Say("ending.line.11"),
            Say("ending.line.12"),
            Say("ending.line.13"),
            Say("ending.line.14"),
            "pause 800",
            "globalFade",
            "warp Mariner -100 -100",
            "pause 1500",
            "end position 56 13"
        });
    }

    /// <summary>The console command which takes the player to the Beach and plays the scene, whether or not the Crown was given.</summary>
    private void OnEndingCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        if (Game1.eventUp)
        {
            this.Monitor.Log("An event is playing now. Try again when it ends.", LogLevel.Warn);
            return;
        }

        if (Game1.currentLocation?.Name == "Beach")
        {
            this.PlayEnding();
            return;
        }

        Game1.warpFarmer("Beach", 70, 10, 1);
        DelayedAction.functionAfterDelay(() =>
        {
            if (Game1.currentLocation?.Name == "Beach" && !Game1.eventUp)
                this.PlayEnding();
        }, 1500);
    }

    /// <summary>Play the scene in the Beach the player is in.</summary>
    private void PlayEnding()
    {
        this.EndingWatch = true;
        this.EndingPlaying = false;
        Game1.currentLocation.startEvent(new Event(this.BuildEndingScript(), "Data/Events/Beach", this.EndingEventId, Game1.player));
    }

    /// <summary>The state of the ending for <c>moonlit_status</c>.</summary>
    private string EndingState()
    {
        Farmer player = Game1.player;
        string letter = player.mailReceived.Contains(this.EndingLetterId) ? "read" : player.mailbox.Contains(this.EndingLetterId) ? "in the mailbox" : player.mailForTomorrow.Contains(this.EndingLetterId) ? "arrives tomorrow" : "not yet";
        return $"The Tide Has Turned letter: {letter}. Scene seen: {this.IsEndingDone()}. Achievement New Tomorrow: {player.achievements.Contains(NewTomorrowAchievementId)}.";
    }
}
