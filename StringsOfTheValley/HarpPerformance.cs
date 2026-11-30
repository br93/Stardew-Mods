using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Audio;
using StardewModdingAPI;
using StardewValley;
using StardewValley.GameData;

namespace StringsOfTheValley;

/// <summary>Plays a song with the farmer's harp animation, and restores everything afterwards.</summary>
/// <remarks>
/// The intro and animation follow the player's part in Abigail's 4-heart mountain event: the "dwop" sound,
/// frame 98 for 500ms, then frames 99 98 98 99 100 100 at 308ms each in a loop. The frames come from the
/// farmer sprite at runtime; https://wiki.stardewvalley.net/Modding:Farmer_sprite lists 98-100 as the harp
/// frames. NOT VERIFIED: whether a harp is visible in those frames.
///
/// NOT VERIFIED: the game APIs used here (FarmerSprite, movement, music and ICue members). The ICue members
/// are assumed to work like MonoGame's Cue (https://docs.monogame.net/api/Microsoft.Xna.Framework.Audio.Cue.html).
/// </remarks>
internal sealed class HarpPerformance
{
    private const int IntroFrame = 98;
    private const int IntroMilliseconds = 500;
    private const int FrameMilliseconds = 308;
    private static readonly int[] LoopFrames = { 99, 98, 98, 99, 100, 100 };

    /// <summary>The game's silent music cue (https://stardewvalleywiki.com/Modding:Migrate_to_Stardew_Valley_1.6).</summary>
    private const string SilentTrack = "silence";

    /// <summary>The songs, with the length of each audio file in milliseconds.</summary>
    private static readonly (string Name, string File, double Length)[] Songs =
    {
        ("HarpCalm", "harp_calm.ogg", 20000),
        ("HarpFolk", "harp_folk.ogg", 19200),
        ("HarpMystic", "harp_mystic.ogg", 24000)
    };

    private readonly string ModId;
    private readonly string ModPath;
    private readonly IMonitor Monitor;
    private readonly Random Random = new();

    private int LastSong = -1;
    private int Song;
    private ICue? Cue;
    private double Elapsed;
    private bool IsIntro;
    private string? PreviousTrack;
    private int PreviousDirection;
    private int PreviousHealth;
    private GameLocation? Location;
    private string HarpItemId = "";

    /// <summary>Whether a performance is in progress, including its intro.</summary>
    public bool IsActive { get; private set; }

    public HarpPerformance(string modId, string modPath, IMonitor monitor)
    {
        this.ModId = modId;
        this.ModPath = modPath;
        this.Monitor = monitor;
    }

    /// <summary>Add the songs to <c>Data/AudioChanges</c>.</summary>
    public void AddAudioCues(IDictionary<string, AudioCueData> cues)
    {
        foreach ((string name, string file, double _) in Songs)
        {
            string id = this.GetCueId(name);

            // NOT VERIFIED: the C# property names (the data fields are documented at
            // https://stardewvalleywiki.com/Modding:Audio, which requires absolute file paths)
            cues[id] = new AudioCueData
            {
                Id = id,
                Category = "Music", // NOT VERIFIED: that the music volume applies when the cue is played directly
                FilePaths = new List<string> { Path.Combine(this.ModPath, "assets", "audio", file) },
                Looped = false,
                StreamedVorbis = false
            };
        }
    }

    /// <summary>Start performing a random song which isn't the previous one.</summary>
    /// <param name="harpItemId">The qualified item ID which must stay selected.</param>
    public void Start(string harpItemId)
    {
        if (this.IsActive)
            return;

        int song = this.LastSong < 0
            ? this.Random.Next(Songs.Length)
            : (this.LastSong + 1 + this.Random.Next(Songs.Length - 1)) % Songs.Length;

        string cueId = this.GetCueId(Songs[song].Name);
        if (!Game1.soundBank.Exists(cueId))
        {
            this.Monitor.Log($"Couldn't find the audio cue '{cueId}', so the harp can't be played.", LogLevel.Warn);
            return;
        }

        Farmer player = Game1.player;
        this.Song = this.LastSong = song;
        this.HarpItemId = harpItemId;
        this.PreviousTrack = Game1.getMusicTrackName();
        this.PreviousDirection = player.FacingDirection;
        this.PreviousHealth = player.health;
        this.Location = player.currentLocation;
        this.Elapsed = 0;
        this.IsIntro = true;
        this.IsActive = true;

        Game1.changeMusicTrack(SilentTrack);
        player.Halt();
        player.faceDirection(2); // down
        Game1.playSound("dwop");
        this.Animate(new[] { new FarmerSprite.AnimationFrame(IntroFrame, IntroMilliseconds) });
        player.CanMove = false;
    }

    /// <summary>Advance the performance. This must be called on every update tick.</summary>
    public void Update()
    {
        if (!this.IsActive)
            return;

        Farmer player = Game1.player;

        // something else took over
        if (Game1.eventUp || Game1.dialogueUp || Game1.activeClickableMenu != null)
        {
            this.Stop();
            return;
        }
        if (!object.ReferenceEquals(player.currentLocation, this.Location))
        {
            this.Stop(keepDirection: false);
            return;
        }
        if (player.CurrentItem?.QualifiedItemId != this.HarpItemId || player.health < this.PreviousHealth)
        {
            this.Stop();
            return;
        }

        player.CanMove = false;
        this.Elapsed += Game1.currentGameTime.ElapsedGameTime.TotalMilliseconds;

        if (this.IsIntro)
        {
            if (this.Elapsed < IntroMilliseconds)
                return;

            this.IsIntro = false;
            this.Elapsed = 0;
            this.Cue = Game1.soundBank.GetCue(this.GetCueId(Songs[this.Song].Name));
            this.Cue.Play();

            FarmerSprite.AnimationFrame[] frames = new FarmerSprite.AnimationFrame[LoopFrames.Length];
            for (int i = 0; i < frames.Length; i++)
                frames[i] = new FarmerSprite.AnimationFrame(LoopFrames[i], FrameMilliseconds);
            this.Animate(frames);
            player.CanMove = false;
        }
        else
        {
            // the song ended: the cue reports it, with the file length as a fallback in case it doesn't
            bool cueEnded = this.Elapsed > 500 && this.Cue?.IsStopped == true;
            if (cueEnded || this.Elapsed > Songs[this.Song].Length + 1000)
                this.Stop();
        }
    }

    /// <summary>Stop the current performance (if any), and restore the movement, animation and music.</summary>
    /// <param name="keepDirection">Whether to face the same direction as before the performance.</param>
    public void Stop(bool keepDirection = true)
    {
        if (!this.IsActive)
            return;

        this.StopAudio();

        Farmer player = Game1.player;
        player.completelyStopAnimatingOrDoingAction();
        if (!Game1.eventUp) // an event controls the farmer itself
        {
            if (keepDirection)
                player.faceDirection(this.PreviousDirection);
            player.CanMove = true;
        }

        // only restore the music if nothing else changed it in the meantime (e.g. an event or a new location)
        if (Game1.getMusicTrackName() == SilentTrack)
            Game1.changeMusicTrack(this.PreviousTrack ?? "none");
    }

    /// <summary>Clean up after returning to the title screen, where there's no farmer to restore.</summary>
    public void Reset()
    {
        if (!this.IsActive)
            return;

        this.StopAudio();
        if (Game1.getMusicTrackName() == SilentTrack)
            Game1.changeMusicTrack("none");
    }

    private void StopAudio()
    {
        this.IsActive = false;
        this.Cue?.Stop(AudioStopOptions.Immediate);
        this.Cue = null;
        this.Location = null;
    }

    private void Animate(FarmerSprite.AnimationFrame[] frames)
    {
        FarmerSprite sprite = Game1.player.FarmerSprite;
        sprite.setCurrentAnimation(frames);
        sprite.loop = true;
        sprite.PauseForSingleAnimation = true;
    }

    private string GetCueId(string name)
    {
        return $"{this.ModId}_{name}";
    }
}
