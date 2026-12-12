using System;
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Minigames;

namespace JunimoNonogram;

/// <summary>The only patch of the mod: it takes Junimo Kart's place the first time the game ticks it.</summary>
internal static class KartPatch
{
    private static IMonitor monitor = null!;
    private static Func<int, IMinigame> createGame = null!;
    private static FieldInfo? modeField;

    public static void Apply(Harmony harmony, IMonitor log, Func<int, IMinigame> create)
    {
        monitor = log;
        createGame = create;

        // NOT VERIFIED: the name of this field, and that tick takes a GameTime and returns bool, in version 1.6.15
        modeField = AccessTools.Field(typeof(MineCart), "gameMode");
        if (modeField is null)
            monitor.Log("The field 'gameMode' of Junimo Kart wasn't found, so the kart mode will be unknown.", LogLevel.Warn);

        MethodInfo? tick = AccessTools.Method(typeof(MineCart), nameof(MineCart.tick));
        if (tick is null)
        {
            monitor.Log("Junimo Kart's tick method wasn't found, so the nonogram can't replace it.", LogLevel.Error);
            return;
        }

        harmony.Patch(original: tick, prefix: new HarmonyMethod(typeof(KartPatch), nameof(TickPrefix)));
    }

    /// <summary>Runs only while Junimo Kart is the open minigame. It replaces the kart and skips the kart's own tick.</summary>
    private static bool TickPrefix(MineCart __instance, ref bool __result)
    {
        try
        {
            int mode = modeField?.GetValue(__instance) is int value ? value : -1;

            try
            {
                __instance.unload();
            }
            catch (Exception ex)
            {
                monitor.Log($"Junimo Kart didn't unload cleanly: {ex.Message}", LogLevel.Warn);
            }

            Game1.currentMinigame = createGame(mode);
            monitor.Log($"Junimo Kart was replaced with the nonogram (kart mode {mode}).", LogLevel.Debug);

            __result = false; // false = the minigame goes on, now the nonogram
            return false;     // skips the kart's own tick
        }
        catch (Exception ex)
        {
            monitor.Log($"Failed to replace Junimo Kart, so the kart runs normally: {ex}", LogLevel.Error);
            return true;
        }
    }
}
