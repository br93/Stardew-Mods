using System;
using StardewValley;
using JunimoNonogram.Run;

namespace JunimoNonogram.Screen;

/// <summary>
/// The music of the puzzle screen. In a Progress Mode run it follows Junimo Kart: each level has its track, the title of a level and
/// the credits have no music, and the track which was playing is put back when the screen closes. Outside a run (the test puzzles) one
/// of the four level tracks of the kart plays.
/// </summary>
internal sealed class MinigameMusic
{
    // the music of the levels of Junimo Kart (not the title menu one, "junimoKart"), for the test puzzles
    private static readonly string[] Tracks =
    {
        "junimoKart_ghostMusic",
        "junimoKart_mushroomMusic",
        "junimoKart_slimeMusic",
        "junimoKart_whaleMusic"
    };

    /// <summary>The cue which means no music.</summary>
    public const string Silence = "none";

    // the last one played, so the next puzzle doesn't start with the same
    private static int lastIndex = -1;

    private string previous = Silence;
    private bool started;

    /// <summary>
    /// The track of a level of a run (1 to 6), as in Junimo Kart: the mine, the frozen mine, then the slime or the whale level (half each),
    /// the ghost ship, the mushroom or the lava level (half each) and the sunset. The kart has more paths (a perfect first level, or a
    /// fast second one), which depend on lives and time, so they aren't here.
    /// </summary>
    public static string CueForLevel(int level, Random random)
    {
        switch (level)
        {
            case 1:
                return "EarthMine";
            case 2:
                return "FrostMine";
            case 3:
                return random.Next(2) == 0 ? "junimoKart_slimeMusic" : "junimoKart_whaleMusic";
            case 4:
                return "junimoKart_ghostMusic";
            case 5:
                return random.Next(2) == 0 ? "junimoKart_mushroomMusic" : "tribal";
            default:
                return "nightTime";
        }
    }

    // the 8 levels of Endless Mode in Junimo Kart, in order: the mine, the frozen mine, the Gem Sea Giant, the Ghastly Galleon, Slomp's Stomp,
    // the Glowshroom Grotto, the Red Hot Rollercoaster and the sunset (which has no music, only the sounds of the night)
    private static readonly string[] EndlessStages =
    {
        "EarthMine",
        "FrostMine",
        "junimoKart_whaleMusic",
        "junimoKart_ghostMusic",
        "junimoKart_slimeMusic",
        "junimoKart_mushroomMusic",
        "tribal",
        "nightTime"
    };

    /// <summary>How many puzzles of an Endless Mode run play each track.</summary>
    public const int EndlessPuzzlesPerStage = 5;

    /// <summary>The cue which plays from the first bonus score: the danger track of the Red Hot Rollercoaster.</summary>
    public const string FirstBonusCue = "tribal";

    /// <summary>The cue which plays from the second bonus score: the wind of the secret level.</summary>
    public const string SecondBonusCue = "Upper_Ambient";

    /// <summary>
    /// The track of a puzzle of an Endless Mode run: one of the 8 levels of the kart, changing every 5 puzzles and starting again after the
    /// eighth. From the bonus scores of <see cref="EndlessScore"/> the bonus tracks play instead, until the run ends.
    /// </summary>
    public static string CueForEndless(int number, int score)
    {
        if (score >= EndlessScore.SecondBonusScore)
            return SecondBonusCue;

        if (score >= EndlessScore.FirstBonusScore)
            return FirstBonusCue;

        return EndlessStages[(Math.Max(1, number) - 1) / EndlessPuzzlesPerStage % EndlessStages.Length];
    }

    /// <summary>Remembers the track which is playing, so it can be put back, and starts one of the kart's level tracks (the test screens).</summary>
    public void Start(Action<string> log)
    {
        int index = Game1.random.Next(Tracks.Length);
        if (index == lastIndex)
            index = (index + 1) % Tracks.Length;

        lastIndex = index;
        this.Begin(log);
        this.Play(Tracks[index], log);
    }

    /// <summary>Remembers the track which is playing, without changing it.</summary>
    public void Begin(Action<string> log)
    {
        try
        {
            this.previous = Game1.getMusicTrackName();
            this.started = true;
        }
        catch (Exception ex)
        {
            log($"[test] The music couldn't be read: {ex.Message}");
        }
    }

    /// <summary>Plays a cue (or silence). It never throws: a problem with the music only goes to the log.</summary>
    public void Play(string cue, Action<string> log)
    {
        try
        {
            Game1.changeMusicTrack(cue);
            log($"[test] Music: {cue} (before the screen: {this.previous}).");
        }
        catch (Exception ex)
        {
            log($"[test] The music couldn't change to '{cue}': {ex.Message}");
        }
    }

    /// <summary>Puts the track from before back. It does nothing if it already ran or never started.</summary>
    public void Stop(Action<string> log)
    {
        if (!this.started)
            return;

        this.started = false;
        try
        {
            Game1.changeMusicTrack(string.IsNullOrEmpty(this.previous) ? Silence : this.previous);
            log($"[test] Music: put back '{this.previous}'.");
        }
        catch (Exception ex)
        {
            log($"[test] The music couldn't be put back: {ex.Message}");
        }
    }
}
