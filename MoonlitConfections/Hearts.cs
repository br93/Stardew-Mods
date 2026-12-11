using System;
using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace MoonlitConfections;

/// <summary>Every Heart Given: the mod keeps which villagers got one of the two chocolates they love. When all the villagers got one, the achievement Every Heart Given is given. Everything is event driven: a gift is only looked for when the backpack changes.</summary>
internal sealed partial class ModEntry
{
    /// <summary>The number of the achievement in Data/Achievements. It comes just before New Tomorrow, so it shows first in the Collections tab.</summary>
    private const int EveryHeartGivenAchievementId = 930000;

    private string HeartsGivenKey = null!;

    /// <summary>The villagers who got one of their chocolates, at any time. It is what the achievement counts.</summary>
    private readonly HashSet<string> HeartsGiven = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The gifts of today of each villager the last time the backpack changed, to know who just got a gift. It is as long as the list of villagers, and made once.</summary>
    private int[] HeartSeen = Array.Empty<int>();

    /// <summary>The ids of the chocolates the villagers love, made once.</summary>
    private HashSet<string>? HeartChocolateIds;

    /// <summary>Whether the backpack is looked at for gifts. It stops when all the villagers got a chocolate.</summary>
    private bool HeartsWatch;

    private static string[]? heartVillagers;

    /// <summary>The villagers of the list, in a fixed order.</summary>
    private static string[] HeartVillagers => heartVillagers ??= OwnLoves.Keys.ToArray();

    private void InitHearts(string modId)
    {
        this.HeartsGivenKey = $"{modId}/HeartsGiven";
    }

    /// <summary>A day began or a save was loaded: read what the save keeps, and start counting today's gifts from zero.</summary>
    private void StartHeartsDay()
    {
        this.HeartChocolateIds ??= OwnLoves.Values.SelectMany(list => list).Select(this.ChocolateIdFor).ToHashSet();
        if (this.HeartSeen.Length != HeartVillagers.Length)
            this.HeartSeen = new int[HeartVillagers.Length];
        else
            Array.Clear(this.HeartSeen);

        this.ReadNames(this.HeartsGivenKey, this.HeartsGiven);
        this.HeartsWatch = this.HeartsGiven.Count < HeartVillagers.Length;
        this.CheckEveryHeartGiven();
    }

    private void ReadNames(string key, HashSet<string> names)
    {
        names.Clear();
        if (!Game1.player.modData.TryGetValue(key, out string? value) || value.Length == 0)
            return;

        foreach (string name in value.Split(','))
            names.Add(name);
    }

    private void SaveNames(string key, HashSet<string> names) => Game1.player.modData[key] = string.Join(",", names);

    /// <summary>The backpack changed: if one of the chocolates the villagers love left it, and a villager got a gift at the same time, that villager got it.</summary>
    private void CheckHeartGifts(InventoryChangedEventArgs e)
    {
        if (!this.HeartsWatch || !Context.IsWorldReady)
            return;

        string? gone = this.ChocolateLeaving(e);
        string[] villagers = HeartVillagers;
        for (int i = 0; i < villagers.Length; i++)
        {
            int now = Game1.player.friendshipData.TryGetValue(villagers[i], out Friendship? friendship) ? friendship.GiftsToday : 0;
            if (gone != null && now > this.HeartSeen[i])
                this.OnChocolateGiven(villagers[i], gone);
            this.HeartSeen[i] = now;
        }
    }

    /// <summary>The id of the chocolate the villagers love which left the backpack in this change, if any.</summary>
    private string? ChocolateLeaving(InventoryChangedEventArgs e)
    {
        foreach (Item item in e.Removed)
        {
            if (this.HeartChocolateIds!.Contains(item.ItemId))
                return item.ItemId;
        }

        foreach (ItemStackSizeChange change in e.QuantityChanged)
        {
            if (change.NewSize < change.OldSize && this.HeartChocolateIds!.Contains(change.Item.ItemId))
                return change.Item.ItemId;
        }

        return null;
    }

    private void OnChocolateGiven(string name, string itemId)
    {
        if (!LovedChocolates(name).Any(key => this.ChocolateIdFor(key) == itemId))
            return;

        if (this.HeartsGiven.Add(name))
            this.SaveNames(this.HeartsGivenKey, this.HeartsGiven);

        this.CheckEveryHeartGiven();
        this.HeartsWatch = this.HeartsGiven.Count < HeartVillagers.Length;
    }

    /// <summary>Give the achievement when all the villagers got one of their chocolates.</summary>
    private void CheckEveryHeartGiven()
    {
        if (this.HeartsGiven.Count < HeartVillagers.Length || Game1.player.achievements.Contains(EveryHeartGivenAchievementId))
            return;

        try
        {
            Game1.getAchievement(EveryHeartGivenAchievementId);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Could not give the achievement Every Heart Given: {ex.Message}", LogLevel.Warn);
        }
    }

    /// <summary>The console command which marks all the villagers but the first one as having their chocolate, to test the last gift.</summary>
    private void OnHeartsAlmostCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Game1.player.achievements.Remove(EveryHeartGivenAchievementId);
        this.HeartsGiven.Clear();
        foreach (string name in HeartVillagers.Skip(1))
            this.HeartsGiven.Add(name);

        this.SaveNames(this.HeartsGivenKey, this.HeartsGiven);
        this.HeartsWatch = true;
        string last = HeartVillagers[0];
        string loves = string.Join(" or ", LovedChocolates(last));
        this.Monitor.Log($"{this.HeartsGiven.Count} villagers marked. Missing: {last}. Give them {loves} to finish the list.", LogLevel.Info);
    }

    /// <summary>The console command which clears the marks of the villagers and takes the achievement away, to repeat the test.</summary>
    private void OnHeartsResetCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        Game1.player.modData.Remove(this.HeartsGivenKey);
        Game1.player.achievements.Remove(EveryHeartGivenAchievementId);
        this.StartHeartsDay();
        this.Monitor.Log("Every Heart Given was cleared: no villager is marked.", LogLevel.Info);
    }

    /// <summary>The state of Every Heart Given for <c>moonlit_status</c>.</summary>
    private string HeartsState() =>
        $"{this.HeartsGiven.Count}/{HeartVillagers.Length} villagers got one of their chocolates. Achievement Every Heart Given: {Game1.player.achievements.Contains(EveryHeartGivenAchievementId)}.";
}
