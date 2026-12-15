using System;
using System.Collections.Generic;
using StardewValley;

namespace JunimoNonogram.Run;

/// <summary>One line of the board of Endless Mode: the place, the name and the score.</summary>
internal readonly record struct BoardRow(int Rank, string Name, int Score);

/// <summary>
/// The board of scores of Endless Mode. It is the board of Junimo Kart (<c>Game1.player.team.junimoKartScores</c>), so the score of a run
/// shows there and the villagers' scores are the ones of the game. The ending of a run also tells the active special orders of Mr. Qi.
/// </summary>
internal static class EndlessBoard
{
    /// <summary>How many lines the title screen shows.</summary>
    public const int Rows = 5;

    /// <summary>The scores the board gets when it is empty: the same villagers and points as in Junimo Kart.</summary>
    public static readonly (string Name, int Score)[] Seeds =
    {
        ("Lewis", 50000),
        ("Shane", 25000),
        ("Sam", 10000),
        ("Abigail", 5000),
        ("Vincent", 250)
    };

    /// <summary>The best lines of a list of scores, highest first: at most <paramref name="count"/> of them, with the places from 1.</summary>
    public static List<BoardRow> TopRows(IEnumerable<KeyValuePair<string, int>> scores, int count)
    {
        var all = new List<KeyValuePair<string, int>>(scores);
        all.Sort((a, b) => b.Value.CompareTo(a.Value));
        var rows = new List<BoardRow>(Math.Min(count, all.Count));
        for (int i = 0; i < all.Count && i < count; i++)
            rows.Add(new BoardRow(i + 1, all[i].Key, all[i].Value));

        return rows;
    }

    /// <summary>True when the score is higher than every score of the list (and the list has one).</summary>
    public static bool IsNewTop(IEnumerable<KeyValuePair<string, int>> scores, int score)
    {
        bool any = false;
        foreach (KeyValuePair<string, int> pair in scores)
        {
            any = true;
            if (pair.Value >= score)
                return false;
        }

        return any;
    }

    /// <summary>Gives the board the villagers' scores if it has none (the game does it when Junimo Kart opens, and Junimo Kart doesn't open any more).</summary>
    public static void EnsureSeeded(Action<string> log)
    {
        try
        {
            var board = Game1.player.team.junimoKartScores;
            foreach (KeyValuePair<string, int> _ in board.GetScores())
                return;

            foreach ((string name, int score) in Seeds)
                board.AddScore(Game1.getCharacterFromName(name)?.displayName ?? name, score);

            log("[test] The board of Junimo Kart was empty, so the villagers' scores were put in.");
        }
        catch (Exception exception)
        {
            log($"The board of scores couldn't be read: {exception.Message}");
        }
    }

    /// <summary>The lines for the title screen (an empty list if the board can't be read).</summary>
    public static List<BoardRow> Load(Action<string> log)
    {
        try
        {
            return TopRows(Game1.player.team.junimoKartScores.GetScores(), Rows);
        }
        catch (Exception exception)
        {
            log($"The board of scores couldn't be read: {exception.Message}");
            return new List<BoardRow>();
        }
    }

    /// <summary>
    /// The end of a run with points: the score goes to the board and every active special order which counts Junimo Kart scores is told, like
    /// Junimo Kart does when the run of Endless Mode ends. Returns true when the score is the new top of the board.
    /// </summary>
    public static bool Register(Farmer player, int score, Action<string> log)
    {
        try
        {
            var board = Game1.player.team.junimoKartScores;
            bool top = IsNewTop(board.GetScores(), score);
            board.AddScore(player.Name, score);

            int told = 0;
            foreach (var order in Game1.player.team.specialOrders)
            {
                if (order.onJKScoreAchieved is null)
                    continue;

                order.onJKScoreAchieved(player, score);
                told++;
            }

            log($"[test] Endless run registered: {score} points, new top of the board: {(top ? "yes" : "no")}, special orders told: {told}.");
            return top;
        }
        catch (Exception exception)
        {
            log($"The score couldn't be put on the board: {exception.Message}");
            return false;
        }
    }
}
