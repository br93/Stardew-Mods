using System;
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;

namespace JunimoNonogram.Patches;

/// <summary>
/// Puts two more answers, Free Mode and Change Keys, in the question of the Junimo Kart machines (the one of the Saloon and the one for the farm). Two patches,
/// and both only act on that question: one adds the answers "Free" and "Keys" before "Exit" when the box of the question is made (the box, not the small method which makes the question:
/// that one can be copied into the code that calls it, where a patch is not seen), and the other opens the list of Free Mode
/// when "Free" is chosen, and the screen "Change keys" when "Keys" is.
/// </summary>
internal static class MachinePatch
{
    // the key of the question of the machines, and the answers the game puts in it
    private const string QuestionKey = "MinecartGame";
    private const string EndlessAnswer = "Endless";
    private const string ExitAnswer = "Exit";
    private const string FreeAnswer = "Free";
    private const string KeysAnswer = "Keys";
    private const string FreeQuestionAndAnswer = QuestionKey + "_" + FreeAnswer;
    private const string KeysQuestionAndAnswer = QuestionKey + "_" + KeysAnswer;

    private static IMonitor monitor = null!;
    private static Func<IMinigame?> createFreeList = null!;
    private static Func<string> freeLabel = null!;
    private static Func<IMinigame?> createKeysScreen = null!;
    private static Func<string> keysLabel = null!;

    public static void Apply(Harmony harmony, IMonitor log, Func<IMinigame?> createList, Func<string> label, Func<IMinigame?> createKeys, Func<string> keysAnswerLabel)
    {
        monitor = log;
        createFreeList = createList;
        freeLabel = label;
        createKeysScreen = createKeys;
        keysLabel = keysAnswerLabel;

        ConstructorInfo? question = AccessTools.Constructor(typeof(DialogueBox), new[] { typeof(string), typeof(Response[]), typeof(int) });
        MethodInfo? answer = AccessTools.Method(typeof(GameLocation), nameof(GameLocation.answerDialogueAction), new[] { typeof(string), typeof(string[]) });
        if (question is null || answer is null)
        {
            monitor.Log("The question of the Junimo Kart machines wasn't found, so the machines keep Progress Mode and Endless Mode only (Free Mode and Change Keys are not added).", LogLevel.Warn);
            return;
        }

        harmony.Patch(original: question, prefix: new HarmonyMethod(typeof(MachinePatch), nameof(QuestionPrefix)));
        harmony.Patch(original: answer, prefix: new HarmonyMethod(typeof(MachinePatch), nameof(AnswerPrefix)));
    }

    /// <summary>
    /// The answers with "Free" and "Keys" before "Exit". Anything which is not the question of the machines (no "Endless" in it) or already has "Free"
    /// is returned as it was.
    /// </summary>
    internal static Response[] WithExtras(Response[] choices, string freeText, string keysText)
    {
        int exit = -1;
        bool endless = false;
        for (int i = 0; i < choices.Length; i++)
        {
            string key = choices[i].responseKey;
            if (key == FreeAnswer)
                return choices;

            if (key == EndlessAnswer)
                endless = true;
            else if (key == ExitAnswer)
                exit = i;
        }

        if (!endless)
            return choices;

        int at = exit >= 0 ? exit : choices.Length;
        var result = new Response[choices.Length + 2];
        Array.Copy(choices, 0, result, 0, at);
        result[at] = new Response(FreeAnswer, freeText);
        result[at + 1] = new Response(KeysAnswer, keysText);
        Array.Copy(choices, at, result, at + 2, choices.Length - at);
        return result;
    }

    // runs each time a box with answers is made, and does nothing unless the question being asked is the one of the machines
    private static void QuestionPrefix(ref Response[] responses)
    {
        if (responses is null || Game1.currentLocation?.lastQuestionKey != QuestionKey)
            return;

        try
        {
            responses = WithExtras(responses, freeLabel(), keysLabel());
        }
        catch (Exception ex)
        {
            monitor.Log($"Free Mode and Change Keys weren't added to the question of the machine: {ex.Message}", LogLevel.Warn);
        }
    }

    // runs each time any answer of the game is handled, and does nothing unless it is "Free" or "Keys" of the machines
    private static bool AnswerPrefix(string questionAndAnswer, ref bool __result)
    {
        bool free = questionAndAnswer == FreeQuestionAndAnswer;
        if (!free && questionAndAnswer != KeysQuestionAndAnswer)
            return true;

        try
        {
            IMinigame? screen = free ? createFreeList() : createKeysScreen();
            if (screen is not null)
                Game1.currentMinigame = screen;

            __result = true;
            return false;
        }
        catch (Exception ex)
        {
            monitor.Log($"The screen chosen on the machine didn't open: {ex}", LogLevel.Error);
            __result = true;
            return false;
        }
    }
}
