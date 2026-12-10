using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;

namespace MoonlitConfections;

/// <summary>The Dance of the Moonlight Jellies (28th of summer): the ghost's letter, the Midnight Heart spent on entering, and the friendship bonus for each villager the player talks to during that festival. Everything is event driven: the only thing checked often is a flag, and only on the festival day.</summary>
internal sealed partial class ModEntry
{
    /// <summary>The friendship points each villager gives once during the festival, besides what the game gives.</summary>
    private const int FestivalFriendshipBonus = 40;

    private string LightsLetterId = null!;
    private string FestivalYearKey = null!;
    private string FestivalDayKey = null!;
    private string FestivalMetKey = null!;

    /// <summary>Whether the mod waits for the player to enter the festival with a Midnight Heart. It is on only on the festival day, until the heart is spent.</summary>
    private bool FestivalWatch;

    /// <summary>Whether the bonus is on today, and the villagers who already gave it.</summary>
    private bool FestivalBonusOn;
    private readonly HashSet<string> FestivalMet = new();

    private void InitFestival(string modId)
    {
        this.LightsLetterId = $"{modId}_LightsLetter";
        this.FestivalYearKey = $"{modId}/FestivalYear";
        this.FestivalDayKey = $"{modId}/FestivalDay";
        this.FestivalMetKey = $"{modId}/FestivalMet";
    }

    private static bool IsFestivalDay() => Game1.currentSeason == "summer" && Game1.dayOfMonth == 28;

    private bool HasRecipeBook() => Game1.player.modData.ContainsKey(this.BookReceivedKey);

    private ChocolateIngredient MidnightHeartIngredient() => new(new[] { $"(O){this.MidnightHeartId}" }, 1);

    /// <summary>The day before the festival ends: the letter arrives the next morning, once per save, to a player who has the recipe book.</summary>
    private void ScheduleLightsLetter()
    {
        Farmer player = Game1.player;
        if (Game1.currentSeason != "summer" || Game1.dayOfMonth != 27)
            return;

        if (this.HasRecipeBook() && !player.hasOrWillReceiveMail(this.LightsLetterId))
            player.mailForTomorrow.Add(this.LightsLetterId);
    }

    /// <summary>A day began: on the festival day, wait for the player to enter it, unless the heart was already spent this year. A bonus already on (a reloaded save, or the test command) is picked up again.</summary>
    private void OnDayStartedFestival()
    {
        this.FestivalWatch = false;
        this.FestivalBonusOn = false;
        this.FestivalMet.Clear();

        Farmer player = Game1.player;
        if (player.modData.TryGetValue(this.FestivalDayKey, out string? day) && day == Game1.Date.TotalDays.ToString())
        {
            this.FestivalBonusOn = true;
            if (player.modData.TryGetValue(this.FestivalMetKey, out string? met) && met.Length > 0)
            {
                foreach (string name in met.Split(','))
                    this.FestivalMet.Add(name);
            }
            return;
        }

        bool spentThisYear = player.modData.TryGetValue(this.FestivalYearKey, out string? year) && year == Game1.year.ToString();
        this.FestivalWatch = IsFestivalDay() && !spentThisYear;
    }

    /// <summary>The festival day is over: nothing is waited for and the bonus is off.</summary>
    private void OnDayEndingFestival()
    {
        this.FestivalWatch = false;
        this.FestivalBonusOn = false;
        this.FestivalMet.Clear();
    }

    /// <summary>While the heart is waited for: once the player is inside the festival with a Midnight Heart in the backpack (any quality), it is spent and the bonus turns on. It runs twice a second at most, and only on the festival day.</summary>
    private void CheckFestivalEntry()
    {
        if (!Context.IsWorldReady || Game1.ticks % 30 != 0 || Game1.currentLocation?.currentEvent?.isFestival != true)
            return;

        ChocolateIngredient heart = this.MidnightHeartIngredient();
        if (ChocolatierMenu.CountInBackpack(heart) < 1)
            return;

        ChocolatierMenu.RemoveFromBackpack(heart);
        Game1.player.modData[this.FestivalYearKey] = Game1.year.ToString();
        this.TurnFestivalBonusOn();
        Game1.playSound("crystal");
        Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("festival.heart"), HUDMessage.newQuest_type));
    }

    /// <summary>Turn the bonus on for today, with nobody having given it yet.</summary>
    private void TurnFestivalBonusOn()
    {
        this.FestivalWatch = false;
        this.FestivalBonusOn = true;
        this.FestivalMet.Clear();
        Game1.player.modData[this.FestivalDayKey] = Game1.Date.TotalDays.ToString();
        Game1.player.modData[this.FestivalMetKey] = "";
    }

    /// <summary>A menu opened with the bonus on: if a villager talks to the player and didn't give the bonus yet, they do.</summary>
    private void CheckFestivalConversation(IClickableMenu? menu)
    {
        if (menu is not DialogueBox box || box.characterDialogue?.speaker is not NPC npc)
            return;

        if (this.FestivalMet.Contains(npc.Name) || !Game1.player.friendshipData.ContainsKey(npc.Name))
            return;

        this.FestivalMet.Add(npc.Name);
        Game1.player.modData[this.FestivalMetKey] = string.Join(",", this.FestivalMet);
        Game1.player.changeFriendship(FestivalFriendshipBonus, npc);
        npc.doEmote(20);
    }

    /// <summary>The console command which puts the ghost's letter in the mailbox and turns the festival bonus on here and now, without spending a Midnight Heart, to test.</summary>
    private void OnFestivalCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Farmer player = Game1.player;
        player.mailReceived.Remove(this.LightsLetterId);
        while (player.mailForTomorrow.Remove(this.LightsLetterId)) { }
        while (player.mailbox.Remove(this.LightsLetterId)) { }
        player.mailbox.Add(this.LightsLetterId);
        this.TurnFestivalBonusOn();
        this.Monitor.Log("The ghost's letter is in the mailbox, and every villager who talks to you today gives 40 friendship points, once each.", LogLevel.Info);
    }

    /// <summary>The state of the festival for <c>moonlit_status</c>.</summary>
    private string FestivalState()
    {
        Farmer player = Game1.player;
        string letter = player.mailReceived.Contains(this.LightsLetterId) ? "read" : player.mailbox.Contains(this.LightsLetterId) ? "in the mailbox" : player.mailForTomorrow.Contains(this.LightsLetterId) ? "coming tomorrow" : "not yet";
        string year = player.modData.TryGetValue(this.FestivalYearKey, out string? value) ? $"heart spent in year {value}" : "no heart spent yet";
        return $"Lights on the Water letter: {letter}. {year}. Bonus today: {(this.FestivalBonusOn ? $"on, given by {this.FestivalMet.Count} villager(s)" : "off")}.";
    }
}
