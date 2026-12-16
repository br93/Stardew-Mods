using System;
using StardewValley;

namespace JunimoNonogram.Run;

/// <summary>The achievement for solving every puzzle, in any of the modes. It shows in the Collections tab from the start.</summary>
internal static class NonogramAchievement
{
    /// <summary>The number in Data/Achievements. It is high on purpose, so it doesn't meet the numbers of the game (or of Moonlit Confections).</summary>
    public const int Id = 930100;

    public static bool Has(Farmer player) => player.achievements.Contains(Id);

    /// <summary>Gives the achievement, once. If the game refuses it, the mod only says so in the log.</summary>
    public static bool Give(Farmer player, Action<string> log)
    {
        if (Has(player))
            return false;

        try
        {
            Game1.getAchievement(Id);
            log("[test] The achievement for every puzzle was given.");
            return true;
        }
        catch (Exception exception)
        {
            log($"Could not give the achievement for every puzzle: {exception.Message}");
            return false;
        }
    }

    public static void Take(Farmer player) => player.achievements.Remove(Id);
}
