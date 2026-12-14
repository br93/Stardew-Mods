using System.Globalization;
using StardewValley;

namespace JunimoNonogram.Run;

/// <summary>The best score of Endless Mode, kept as one number in the player's own data (<c>modData</c>, so each save has its own).</summary>
internal static class EndlessBestStore
{
    private const string Key = "br93.JunimoNonogram/endless-best";

    /// <summary>The best score of this player, or 0 when there is none (or the text isn't a number).</summary>
    public static int Load(Farmer player)
    {
        if (player.modData.TryGetValue(Key, out string? text) && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int best))
            return best;

        return 0;
    }

    public static void Save(Farmer player, int best)
    {
        player.modData[Key] = best.ToString(CultureInfo.InvariantCulture);
    }

    public static void Clear(Farmer player)
    {
        player.modData.Remove(Key);
    }
}
