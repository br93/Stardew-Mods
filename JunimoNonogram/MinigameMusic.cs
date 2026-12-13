using System;
using StardewValley;

namespace JunimoNonogram;

/// <summary>
/// The music of the puzzle screen: one of the level tracks of Junimo Kart (the cue names are from the modding wiki,
/// page Modding:Audio). The track which was playing is put back when the screen closes.
/// NOT VERIFIED: that <c>Game1.changeMusicTrack(name)</c> (the form the game's own mine code uses) keeps playing in a minigame
/// without the location music taking over, and that putting the old track back brings back the music of the Saloon.
/// </summary>
internal sealed class MinigameMusic
{
    // the music of the levels of Junimo Kart (not the title menu one, "junimoKart")
    private static readonly string[] Tracks =
    {
        "junimoKart_ghostMusic",
        "junimoKart_mushroomMusic",
        "junimoKart_slimeMusic",
        "junimoKart_whaleMusic"
    };

    // the last one played, so the next puzzle doesn't start with the same
    private static int lastIndex = -1;

    private string previous = "none";
    private bool started;

    /// <summary>Starts a track. It never throws: a problem with the music only goes to the log.</summary>
    public void Start(Action<string> log)
    {
        try
        {
            int index = Game1.random.Next(Tracks.Length);
            if (index == lastIndex)
                index = (index + 1) % Tracks.Length;

            lastIndex = index;
            this.previous = Game1.getMusicTrackName();
            Game1.changeMusicTrack(Tracks[index]);
            this.started = true;
            log($"[test] Music: {Tracks[index]} (before: {this.previous}).");
        }
        catch (Exception ex)
        {
            log($"[test] The music couldn't start: {ex.Message}");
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
            Game1.changeMusicTrack(string.IsNullOrEmpty(this.previous) ? "none" : this.previous);
            log($"[test] Music: put back '{this.previous}'.");
        }
        catch (Exception ex)
        {
            log($"[test] The music couldn't be put back: {ex.Message}");
        }
    }
}
