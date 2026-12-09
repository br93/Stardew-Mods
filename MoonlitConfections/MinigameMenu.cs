using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;

namespace MoonlitConfections;

/// <summary>One note of a song: when it must be hit, in seconds from the start of the music, and which button.</summary>
public class ChartNote
{
    public double Time { get; set; }

    /// <summary>The button of the note: "A" (the action button), "X" (the use tool button) or "B" (the cancel button, Tier II and above) or "Y" (the open menu button, Tier III and above).</summary>
    public string Button { get; set; } = "A";

    /// <summary>How long the button must be held, in seconds. 0 is a normal note. A long note is judged twice: when the button goes down and when it is let go, at the end.</summary>
    public double Hold { get; set; }
}

/// <summary>The notes of a song, read from <c>assets/charts</c>.</summary>
public class SongChart
{
    public string Song { get; set; } = "";

    /// <summary>The length of the music in seconds.</summary>
    public double Length { get; set; }

    public List<ChartNote> Notes { get; set; } = new();
}

/// <summary>How a game of the minigame went.</summary>
/// <param name="Perfect">The notes hit right on time.</param>
/// <param name="Good">The notes hit a little off.</param>
/// <param name="Miss">The notes not hit.</param>
/// <param name="Score">The average of the notes, from 0 to 1, where a Perfect is 100%, a Good is 70% and a Miss is 0%.</param>
public record MinigameResult(int Perfect, int Good, int Miss, double Score)
{
    /// <summary>The quality of the chocolate for this score: 4 (iridium) only when every note is a Perfect, 2 (gold) from 80%, 1 (silver) from 65%, else 0 (normal).</summary>
    public int Quality => this.Perfect > 0 && this.Good == 0 && this.Miss == 0 ? 4 : this.Score >= 0.80 ? 2 : this.Score >= 0.65 ? 1 : 0;

    /// <summary>How many chocolates this score gives: 2 in iridium, 1 otherwise.</summary>
    public int Quantity => this.Quality == 4 ? 2 : 1;
}

/// <summary>The audio cues of the sounds the minigame makes when a note is judged.</summary>
/// <param name="Perfect">The soft tick of a Perfect.</param>
/// <param name="Good">The softer tick of a Good.</param>
/// <param name="Miss">The quiet thud of a Miss.</param>
public record MinigameSounds(string Perfect, string Good, string Miss);

/// <summary>The rhythm minigame: the notes of a song come down two lanes (A and X), three from Tier II (A, X and B) or four from Tier III (A, X, B and Y), and the player hits each one when it reaches the line.</summary>
public class MinigameMenu : IClickableMenu
{
    private enum Phase { Instructions, Countdown, Playing, Results }

    /// <summary>How long a note takes to come down to the line, in seconds. The first notes are on the screen before the music starts.</summary>
    private const double TravelSeconds = 1.3;

    /// <summary>The distance from the note time which counts as Perfect, and as Good, in seconds.</summary>
    private const double PerfectWindow = 0.075;
    private const double GoodWindow = 0.15;

    /// <summary>A long note can still be started until this many seconds before its end.</summary>
    private const double LongNoteLastStart = 0.1;

    private const double CountdownSeconds = 3.0;

    /// <summary>How long after the last note the results appear, in seconds.</summary>
    private const double EndPadding = 1.2;

    private const int NoteSize = 56;
    private const int WideLaneWidth = 170;
    private const int WideLaneGap = 30;
    private const int NarrowLaneWidth = 140;
    private const int NarrowLaneGap = 24;

    private enum Judgement { Pending, Perfect, Good, Miss }

    private readonly ITranslationHelper Translation;
    private readonly SongChart Chart;
    private readonly string CueId;
    private readonly MinigameSounds Sounds;
    private readonly string Title;
    private readonly Action<MinigameResult> OnFinished;
    private readonly bool Practice;
    private readonly double FailBelow;
    private readonly LaneBindings Bindings;
    private readonly Judgement[] Judged;

    /// <summary>Whether the button of each long note is down: the note started and is being held.</summary>
    private readonly bool[] Holding;

    /// <summary>For each note, the index of the other note of its chord (two notes at the same moment in two lanes), or -1.</summary>
    private readonly int[] ChordPartner;
    private MouseState PreviousMouse = Mouse.GetState();

    /// <summary>The time of the current phase. In the playing phase the music starts when it reaches the travel time.</summary>
    private readonly Stopwatch Clock = new();

    private Phase CurrentPhase = Phase.Instructions;
    private bool AudioStarted;
    private int PerfectCount;
    private int GoodCount;
    private int MissCount;
    private MinigameResult? Result;

    /// <summary>Whether the screen to choose the keys is open (it replaces the instructions).</summary>
    private bool Editing;

    /// <summary>The index in the lanes of the lane being changed.</summary>
    private int EditLane;

    /// <summary>Whether the screen waits for the player to press the key or button of the lane being changed.</summary>
    private bool Listening;

    /// <summary>When the screen started to wait for a key (the game's clock, in milliseconds). The press which started it, which a gamepad can send twice (as the A button and as a click), must not be taken as the key.</summary>
    private long ListenStartedAt;

    /// <summary>Until this time, the key screen ignores the keys, buttons and clicks of the menu. A gamepad button can come twice (read by PollPad, and sent by the game as a button or a click), and the second one must not select the lane again.</summary>
    private long EditLockedUntil;

    /// <summary>After a choice, the screen doesn't wait for another key until every pad button is released.</summary>
    private bool AwaitRelease;

    private bool EditLocked => Environment.TickCount64 < this.EditLockedUntil;

    private bool JustStartedListening => Environment.TickCount64 - this.ListenStartedAt < 350;

    /// <summary>The line under the lanes of the screen to choose the keys, such as which lanes swapped.</summary>
    private string Notice = "";

    private Rectangle[] LaneCards = Array.Empty<Rectangle>();
    private Rectangle ChangeButton;
    private Rectangle StartButton;

    /// <summary>The selected button of the instructions: 0 is Start and 1 is Change keys.</summary>
    private int InstructionsFocus;
    private Rectangle ResetButton;
    private Rectangle DoneButton;
    private Rectangle MouseZone;

    /// <summary>The lanes of the song: A and X, plus B (Tier II) and Y (Tier III) when the song has notes for them.</summary>
    private readonly string[] Lanes;

    /// <summary>The last judgement of each lane (in the order of the lanes) and the song time when it happened, for the little text over the line.</summary>
    private readonly (Judgement Value, double Time)[] LastJudgement;

    /// <param name="translation">The translation helper.</param>
    /// <param name="title">The name shown at the top, such as the name of the chocolate.</param>
    /// <param name="chart">The notes of the song.</param>
    /// <param name="cueId">The audio cue of the song.</param>
    /// <param name="sounds">The audio cues of the sounds of the judgements.</param>
    /// <param name="onFinished">Called once, when the results show.</param>
    /// <param name="bindings">The keys and pad buttons of the lanes.</param>
    /// <param name="practice">Whether this is practice: the results say that no chocolate was made.</param>
    public MinigameMenu(ITranslationHelper translation, string title, SongChart chart, string cueId, MinigameSounds sounds, Action<MinigameResult> onFinished, LaneBindings bindings, bool practice = false, double failBelow = 0)
        : base(0, 0, 900, 640, showUpperRightCloseButton: false)
    {
        this.Translation = translation;
        this.Title = title;
        this.Chart = chart;
        this.CueId = cueId;
        this.Sounds = sounds;
        this.OnFinished = onFinished;
        this.Practice = practice;
        this.FailBelow = failBelow;
        this.Bindings = bindings;
        this.Judged = new Judgement[chart.Notes.Count];
        this.Holding = new bool[chart.Notes.Count];
        this.ChordPartner = Enumerable.Range(0, chart.Notes.Count)
            .Select(i => chart.Notes.FindIndex(other => other != chart.Notes[i] && Math.Abs(other.Time - chart.Notes[i].Time) < 0.001 && other.Button != chart.Notes[i].Button))
            .ToArray();
        this.Lanes = chart.Notes.Any(note => note.Button == "Y") ? new[] { "A", "X", "B", "Y" } : chart.Notes.Any(note => note.Button == "B") ? new[] { "A", "X", "B" } : new[] { "A", "X" };
        this.LastJudgement = new (Judgement, double)[this.Lanes.Length];
        this.Layout();

        // the music of the place would cover the song, so it is silenced until the minigame closes
        Game1.musicCategory.SetVolume(0f);
    }

    /// <summary>Bring the background music back to the volume set in the options.</summary>
    public static void RestoreMusicVolume()
    {
        Game1.musicCategory.SetVolume(Game1.options.musicVolumeLevel);
    }

    /// <summary>The player can't leave while the music plays: there is no pause and no way out.</summary>
    public override bool readyToClose() => this.CurrentPhase != Phase.Playing;

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        base.gameWindowSizeChanged(oldBounds, newBounds);
        this.Layout();
    }

    private static readonly Buttons[] AllPadButtons = ((Buttons[])Enum.GetValues(typeof(Buttons))).Where(button => button != Buttons.BigButton).Distinct().ToArray();

    private KeyboardState PreviousKeys = Game1.input.GetKeyboardState();


    private GamePadState PreviousPad = Game1.input.GetGamePadState();

    /// <summary>Read the pad directly, so that every button works as a key of a lane. The game sends only some of them to a menu.</summary>
    private void PollPad()
    {
        KeyboardState keysNow = Game1.input.GetKeyboardState();
        Keys[] newKeys = keysNow.GetPressedKeys().Where(key => !this.PreviousKeys.IsKeyDown(key)).ToArray();
        Keys[] releasedKeys = this.PreviousKeys.GetPressedKeys().Where(key => !keysNow.IsKeyDown(key)).ToArray();
        this.PreviousKeys = keysNow;
        if (this.CurrentPhase == Phase.Playing)
        {
            // the ends of the long notes: a key, a pad button or a mouse button let go
            foreach (Keys key in releasedKeys)
            {
                string? lane = this.LaneForKey(key);
                if (lane != null)
                    this.Release(lane);
            }

            MouseState mouse = Mouse.GetState();
            if (this.PreviousMouse.LeftButton == ButtonState.Pressed && mouse.LeftButton == ButtonState.Released && this.LaneForMouse(left: true) is string leftLane)
                this.Release(leftLane);
            if (this.PreviousMouse.RightButton == ButtonState.Pressed && mouse.RightButton == ButtonState.Released && this.LaneForMouse(left: false) is string rightLane)
                this.Release(rightLane);
            this.PreviousMouse = mouse;
        }
        if (this.CurrentPhase == Phase.Instructions && this.Editing && this.Listening && !this.JustStartedListening && newKeys.Length > 0 && newKeys[0] != Keys.Escape)
        {
            this.AssignKey(newKeys[0].ToString());
            return;
        }

        GamePadState now = Game1.input.GetGamePadState();
        GamePadState before = this.PreviousPad;
        this.PreviousPad = now;

        if (this.AwaitRelease && !this.EditLocked && !AllPadButtons.Any(button => now.IsButtonDown(button)))
            this.AwaitRelease = false;

        if (this.CurrentPhase == Phase.Playing)
        {
            foreach (string lane in this.Lanes)
            {
                Buttons padButton = this.Bindings.Pad(lane);
                if (before.IsButtonDown(padButton) && now.IsButtonUp(padButton))
                    this.Release(lane);
            }
        }

        var pressed = AllPadButtons.Where(button => now.IsButtonDown(button) && before.IsButtonUp(button)).ToList();
        if (pressed.Count == 0)
            return;

        if (this.CurrentPhase == Phase.Instructions && this.Editing && this.Listening)
        {
            if (!this.JustStartedListening)
            {
                this.AssignPad(pressed[0]);
            }
        }
        else if (this.CurrentPhase == Phase.Playing)
        {
            foreach (string lane in this.Lanes)
            {
                if (pressed.Contains(this.Bindings.Pad(lane)))
                    this.Hit(lane);
            }
        }
    }

    public override void update(GameTime time)
    {
        base.update(time);
        this.PollPad();

        if (this.CurrentPhase == Phase.Countdown && this.Clock.Elapsed.TotalSeconds >= CountdownSeconds)
        {
            this.CurrentPhase = Phase.Playing;
            this.Clock.Restart();
        }

        if (this.CurrentPhase != Phase.Playing)
            return;

        double songTime = this.SongTime();
        if (!this.AudioStarted && songTime >= 0)
        {
            this.AudioStarted = true;
            Game1.playSound(this.CueId);
        }

        // a note nobody hit is a Miss once it is too late for a Good
        for (int i = 0; i < this.Judged.Length; i++)
        {
            ChartNote note = this.Chart.Notes[i];
            if (this.Judged[i] != Judgement.Pending)
                continue;

            if (note.Hold > 0)
            {
                // a long note held until its end is a Perfect, with no need to let go; one nobody started is a Miss
                if (this.Holding[i] && songTime >= note.Time + note.Hold)
                {
                    this.Holding[i] = false;
                    this.SetJudgement(i, Judgement.Perfect, songTime);
                }
                else if (!this.Holding[i] && songTime > note.Time + note.Hold - LongNoteLastStart)
                {
                    this.SetJudgement(i, Judgement.Miss, songTime);
                }
            }
            else if (songTime > note.Time + GoodWindow)
            {
                this.SetJudgement(i, Judgement.Miss, songTime);
            }
        }

        if (songTime > this.Chart.Length + EndPadding)
            this.ShowResults();
    }

    public override void receiveKeyPress(Keys key)
    {
        switch (this.CurrentPhase)
        {
            case Phase.Instructions:
                if (this.Editing)
                    this.EditKeyPress(key);
                else if (key == Keys.Tab)
                    this.OpenEditor();
                else if (key == Keys.Left || key == Keys.Right || key == Keys.Up || key == Keys.Down)
                    this.InstructionsFocus = 1 - this.InstructionsFocus;
                else if (this.IsConfirmKey(key))
                    this.ActivateInstructions();
                else if (this.IsLeaveKey(key))
                    this.exitThisMenu();
                break;

            case Phase.Countdown:
                if (this.IsLeaveKey(key))
                    this.exitThisMenu();
                break;

            case Phase.Playing:
                string? lane = this.LaneForKey(key);
                if (lane != null)
                    this.Hit(lane);
                break;

            case Phase.Results:
                if (this.IsConfirmKey(key) || this.IsLeaveKey(key))
                    this.exitThisMenu();
                break;
        }
    }

    public override void receiveGamePadButton(Buttons b)
    {
        switch (this.CurrentPhase)
        {
            case Phase.Instructions:
                if (this.Editing)
                    this.EditPad(b);
                else if (b == Buttons.Y)
                    this.OpenEditor();
                else if (b == Buttons.DPadLeft || b == Buttons.DPadRight || b == Buttons.DPadUp || b == Buttons.DPadDown)
                {
                    this.InstructionsFocus = 1 - this.InstructionsFocus;
                    Game1.playSound("shiny4");
                }
                else if (b == Buttons.A)
                    this.ActivateInstructions();
                else if (b == Buttons.B)
                    this.exitThisMenu();
                break;

            case Phase.Countdown:
                if (b == Buttons.B)
                    this.exitThisMenu();
                break;

            case Phase.Playing:
                // the lanes read the pad in PollPad, which sees every button
                break;

            case Phase.Results:
                if (b == Buttons.A || b == Buttons.B)
                    this.exitThisMenu();
                break;
        }
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        switch (this.CurrentPhase)
        {
            case Phase.Instructions:
                if (this.Editing)
                    this.EditClick(x, y, left: true);
                else if (this.ChangeButton.Contains(x, y))
                    this.OpenEditor();
                else if (this.StartButton.Contains(x, y))
                    this.StartCountdown();
                break;

            case Phase.Playing:
                string? lane = this.LaneForMouse(left: true);
                if (lane != null)
                    this.Hit(lane);
                break;

            case Phase.Results:
                this.exitThisMenu();
                break;
        }
    }

    public override void receiveRightClick(int x, int y, bool playSound = true)
    {
        if (this.CurrentPhase == Phase.Instructions && this.Editing)
        {
            this.EditClick(x, y, left: false);
            return;
        }

        if (this.CurrentPhase != Phase.Playing)
            return;

        string? lane = this.LaneForMouse(left: false);
        if (lane != null)
            this.Hit(lane);
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.75f);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, Color.White, 1f, true);
        SpriteText.drawStringHorizontallyCenteredAt(b, this.Title, this.xPositionOnScreen + this.width / 2, this.yPositionOnScreen + 36);

        switch (this.CurrentPhase)
        {
            case Phase.Instructions:
                if (this.Editing)
                    this.DrawEditor(b);
                else
                    this.DrawInstructions(b);
                break;

            case Phase.Countdown:
                this.DrawLanes(b, -TravelSeconds);
                this.DrawCountdown(b);
                break;

            case Phase.Playing:
                this.DrawLanes(b, this.SongTime());
                this.DrawStats(b);
                break;

            case Phase.Results:
                this.DrawResults(b);
                break;
        }

        this.drawMouse(b);
    }

    // ----- game flow -----

    private void StartCountdown()
    {
        this.CurrentPhase = Phase.Countdown;
        this.Clock.Restart();
        Game1.playSound("bigSelect");
    }

    /// <summary>The time in the song, in seconds. It is negative while the first notes come down before the music starts.</summary>
    private double SongTime() => this.Clock.Elapsed.TotalSeconds - TravelSeconds;

    private void ShowResults()
    {
        int total = this.Judged.Length;
        double score = total == 0 ? 0 : (this.PerfectCount * 1.0 + this.GoodCount * 0.7) / total;
        this.Result = new MinigameResult(this.PerfectCount, this.GoodCount, this.MissCount, score);
        this.CurrentPhase = Phase.Results;
        this.Clock.Stop();
        this.OnFinished(this.Result);
    }

    /// <summary>Judge the press of a lane button: the closest note of that lane which hasn't been judged and is near enough. A long note can be started at any moment while it lasts, so the timing of the press doesn't matter for it.</summary>
    private void Hit(string button)
    {
        double songTime = this.SongTime();
        int best = -1;
        double bestDistance = double.MaxValue;
        for (int i = 0; i < this.Judged.Length; i++)
        {
            ChartNote note = this.Chart.Notes[i];
            if (this.Judged[i] != Judgement.Pending || this.Holding[i] || note.Button != button)
                continue;

            double distance = Math.Abs(note.Time - songTime);
            if (note.Hold > 0 && songTime >= note.Time && songTime <= note.Time + note.Hold - LongNoteLastStart)
                distance = 0;

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }

        // a press with no note near it does nothing, so a stray press doesn't cost anything
        if (best < 0 || bestDistance > GoodWindow)
            return;

        // a long note is judged at its end; a normal note, now
        if (this.Chart.Notes[best].Hold > 0)
            this.Holding[best] = true;
        else
            this.SetJudgement(best, bestDistance <= PerfectWindow ? Judgement.Perfect : Judgement.Good, songTime);
    }

    /// <summary>A button let go: the long note held in that lane is a Perfect if it was held until the end (or nearly), and a Good if it was let go before.</summary>
    private void Release(string button)
    {
        double songTime = this.SongTime();
        for (int i = 0; i < this.Judged.Length; i++)
        {
            ChartNote note = this.Chart.Notes[i];
            if (!this.Holding[i] || note.Button != button)
                continue;

            this.Holding[i] = false;
            this.SetJudgement(i, songTime >= note.Time + note.Hold - GoodWindow ? Judgement.Perfect : Judgement.Good, songTime);
        }
    }

    private void SetJudgement(int index, Judgement judgement, double songTime)
    {
        this.Judged[index] = judgement;
        this.Count(index, judgement, songTime);
    }

    private void Count(int index, Judgement judgement, double songTime)
    {
        switch (judgement)
        {
            case Judgement.Perfect: this.PerfectCount++; break;
            case Judgement.Good: this.GoodCount++; break;
            default: this.MissCount++; break;
        }

        int lane = Math.Max(0, Array.IndexOf(this.Lanes, this.Chart.Notes[index].Button));
        this.LastJudgement[lane] = (judgement, songTime);

        // quiet sounds, so they don't cover the music
        Game1.playSound(judgement == Judgement.Perfect ? this.Sounds.Perfect : judgement == Judgement.Good ? this.Sounds.Good : this.Sounds.Miss);
    }

    // ----- input mapping -----

    private bool IsConfirmKey(Keys key) => Game1.options.doesInputListContain(Game1.options.actionButton, key) || key == Keys.Enter;

    private bool IsLeaveKey(Keys key) => key == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, key);

    /// <summary>Get the lane of a key, as the keys of the lanes are set.</summary>
    private string? LaneForKey(Keys key) => this.Lanes.FirstOrDefault(name => this.Bindings.MatchesKey(name, key));

    /// <summary>Get the lane of a mouse button, if a lane has it.</summary>
    private string? LaneForMouse(bool left) => this.Lanes.FirstOrDefault(name => this.Bindings.MatchesMouse(name, left));

    /// <summary>Describe the keys and mouse buttons of an action, as the game has them set.</summary>
    private static string DescribeInput(InputButton[] buttons)
    {
        return string.Join(" / ", buttons.Select(button => button.mouseLeft ? "Left click" : button.mouseRight ? "Right click" : button.key.ToString()));
    }

    private string KeysOf(string lane) => this.Bindings.DescribeKeys(lane);

    // ----- choosing the keys -----

    private void ActivateInstructions()
    {
        if (this.InstructionsFocus == 1)
            this.OpenEditor();
        else
            this.StartCountdown();
    }

    /// <summary>The number of things to select in the key screen: the lanes, then Reset and Done.</summary>
    private int EditItems => this.Lanes.Length + 2;

    private void EditMove(int delta)
    {
        this.EditLane = (this.EditLane + delta + this.EditItems) % this.EditItems;
        Game1.playSound("shiny4");
    }

    private void EditActivate()
    {
        if (this.EditLane < this.Lanes.Length)
            this.StartListening();
        else if (this.EditLane == this.Lanes.Length)
            this.ResetBindings();
        else
            this.FinishEditing();
    }

    private void OpenEditor()
    {
        this.Editing = true;
        this.EditLane = 0;
        this.Listening = false;
        this.EditLockedUntil = Environment.TickCount64 + 500;
        this.AwaitRelease = true;
        this.Notice = "";
        Game1.playSound("bigSelect");
    }

    /// <summary>Done: close the key screen and start the song.</summary>
    private void FinishEditing()
    {
        this.Editing = false;
        this.Listening = false;
        this.StartCountdown();
    }

    private void CloseEditor()
    {
        this.Editing = false;
        this.Listening = false;
        Game1.playSound("bigDeSelect");
    }

    private void ResetBindings()
    {
        this.Bindings.Reset();
        this.Listening = false;
        this.Notice = this.Translation.Get("minigame.keys-reset-done").ToString();
        Game1.playSound("trashcan");
    }

    private void StartListening()
    {
        if (this.Listening || this.AwaitRelease || this.EditLocked)
            return;

        this.Listening = true;
        this.ListenStartedAt = Environment.TickCount64;
        this.Notice = "";
        Game1.playSound("smallSelect");
    }

    /// <summary>Give the lane being changed a key or a mouse button.</summary>
    private static string DescribeToken(string token) => token == "MouseLeft" ? "Left click" : token == "MouseRight" ? "Right click" : token;

    private void AssignKey(string token)
    {
        string lane = this.Lanes[this.EditLane];
        string? other = this.Bindings.AssignKey(lane, token, this.Lanes);
        this.Listening = false;
        this.EditLockedUntil = Environment.TickCount64 + 500;
        this.AwaitRelease = true;
        this.Notice = other == null ? this.Translation.Get("minigame.keys-assigned", new { lane, input = DescribeToken(token) }).ToString() : this.Translation.Get("minigame.keys-swapped", new { a = lane, b = other }).ToString();
        Game1.playSound("coin");
    }

    /// <summary>Give the lane being changed a pad button.</summary>
    private void AssignPad(Buttons button)
    {
        string lane = this.Lanes[this.EditLane];
        string? other = this.Bindings.AssignPad(lane, button, this.Lanes);
        this.Listening = false;
        this.EditLockedUntil = Environment.TickCount64 + 500;
        this.AwaitRelease = true;
        this.Notice = other == null ? this.Translation.Get("minigame.keys-assigned", new { lane, input = LaneBindings.PadName(button) }).ToString() : this.Translation.Get("minigame.keys-swapped", new { a = lane, b = other }).ToString();
        Game1.playSound("coin");
    }

    private void EditKeyPress(Keys key)
    {
        if (this.EditLocked)
            return;

        if (this.Listening)
        {
            if (this.JustStartedListening)
                return;
            // the keys are read in PollPad from the real keyboard, because the game can send a key to a menu for a gamepad button
            if (key == Keys.Escape)
                this.Listening = false;
            return;
        }

        if (key == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, key))
            this.CloseEditor();
        else if (key == Keys.R)
            this.ResetBindings();
        else if (key == Keys.Enter || Game1.options.doesInputListContain(Game1.options.actionButton, key))
            this.EditActivate();
        else if (key == Keys.Up || key == Keys.Left)
            this.EditMove(-1);
        else if (key == Keys.Down || key == Keys.Right)
            this.EditMove(1);
    }

    private void EditPad(Buttons button)
    {
        if (this.EditLocked)
            return;

        // while it waits for a button, PollPad takes it
        if (this.Listening)
            return;

        switch (button)
        {
            case Buttons.DPadUp:
            case Buttons.DPadLeft:
                this.EditMove(-1);
                break;
            case Buttons.DPadDown:
            case Buttons.DPadRight:
                this.EditMove(1);
                break;
            case Buttons.A:
                this.EditActivate();
                break;
            case Buttons.B:
                this.CloseEditor();
                break;
            case Buttons.Y:
                this.ResetBindings();
                break;
        }
    }

    private void EditClick(int x, int y, bool left)
    {
        if (this.EditLocked)
            return;

        // while it waits for a key, the box accepts the mouse buttons
        if (this.Listening && this.MouseZone.Contains(x, y))
        {
            if (this.JustStartedListening)
                return;
            this.AssignKey(left ? "MouseLeft" : "MouseRight");
            return;
        }

        if (!left)
            return;

        if (this.DoneButton.Contains(x, y))
        {
            this.FinishEditing();
            return;
        }

        if (this.ResetButton.Contains(x, y))
        {
            this.ResetBindings();
            return;
        }

        // one click on a lane chooses it, and then the next key or button pressed is its
        for (int i = 0; i < this.LaneCards.Length; i++)
        {
            if (this.LaneCards[i].Contains(x, y))
            {
                this.EditLane = i;
                this.StartListening();
                return;
            }
        }
    }

    // ----- layout and drawing -----

    /// <summary>With four lanes they are a little narrower, so they stay clear of the counters, and the line is higher, so the keys fit under it.</summary>
    private bool FourLanes => this.Lanes.Length > 3;

    private int LaneWidth => this.FourLanes ? NarrowLaneWidth : WideLaneWidth;

    private int LaneGap => this.FourLanes ? NarrowLaneGap : WideLaneGap;

    private int LineY => this.yPositionOnScreen + this.height - (this.FourLanes ? 190 : 150);

    private int TopY => this.yPositionOnScreen + 130;

    private int LaneLeft(int lane)
    {
        int total = this.Lanes.Length * LaneWidth + (this.Lanes.Length - 1) * LaneGap;
        return this.xPositionOnScreen + this.width / 2 - total / 2 + lane * (LaneWidth + LaneGap);
    }

    private void Layout()
    {
        this.width = 900;
        this.height = Math.Min(640, Game1.uiViewport.Height - 40);
        this.xPositionOnScreen = Game1.uiViewport.Width / 2 - this.width / 2;
        this.yPositionOnScreen = Game1.uiViewport.Height / 2 - this.height / 2;
    }

    private static Color LaneColor(string lane) => lane == "A" ? new Color(150, 100, 220) : lane == "X" ? new Color(240, 190, 80) : lane == "B" ? new Color(230, 120, 150) : new Color(110, 200, 160);

    /// <summary>Draw the lanes, the line, the buttons under it and the notes on their way down.</summary>
    private void DrawLanes(SpriteBatch b, double songTime)
    {
        for (int lane = 0; lane < this.Lanes.Length; lane++)
        {
            string name = this.Lanes[lane];
            int left = this.LaneLeft(lane);
            b.Draw(Game1.staminaRect, new Rectangle(left, this.TopY, LaneWidth, this.LineY - this.TopY + NoteSize), Color.Black * 0.35f);

            // the line, and the two ways to press the lane: the pad button and the keys
            b.Draw(Game1.staminaRect, new Rectangle(left, this.LineY + NoteSize / 2 - 2, LaneWidth, 4), LaneColor(name));
            string pad = this.Translation.Get("minigame.pad", new { button = this.Bindings.DescribePad(name) });
            string keys = this.Translation.Get("minigame.key", new { keys = this.KeysOf(name) });
            int textY = this.LineY + NoteSize + 14;
            Utility.drawTextWithShadow(b, Game1.parseText(pad, Game1.smallFont, LaneWidth), Game1.smallFont, new Vector2(left, textY), Game1.textColor);
            Utility.drawTextWithShadow(b, Game1.parseText(keys, Game1.smallFont, LaneWidth), Game1.smallFont, new Vector2(left, textY + (this.FourLanes ? 28 : 32)), Game1.textColor);

            // what the last note of the lane scored, for a moment
            (Judgement value, double time) = this.LastJudgement[lane];
            if (value != Judgement.Pending && songTime - time < 0.6)
            {
                string text = this.Translation.Get($"minigame.{value.ToString().ToLowerInvariant()}");
                Vector2 size = Game1.smallFont.MeasureString(text);
                Color color = value == Judgement.Perfect ? Color.Gold : value == Judgement.Good ? Color.LightGreen : Color.IndianRed;
                float fade = (float)Math.Clamp(1 - (songTime - time) / 0.6, 0, 1);
                Utility.drawTextWithShadow(b, text, Game1.smallFont, new Vector2(left + LaneWidth / 2 - size.X / 2, this.LineY - 40 - (float)(songTime - time) * 30), color * fade);
            }
        }

        for (int i = 0; i < this.Chart.Notes.Count; i++)
        {
            ChartNote note = this.Chart.Notes[i];
            int lane = Math.Max(0, Array.IndexOf(this.Lanes, note.Button));
            int x = this.LaneLeft(lane) + LaneWidth / 2 - NoteSize / 2;
            double progress = 1 - (note.Time - songTime) / TravelSeconds;
            bool headPending = this.Judged[i] == Judgement.Pending;
            bool held = this.Holding[i];

            // the body of a long note: from its start (or the line, once it is held) up to its end
            if (note.Hold > 0 && headPending)
            {
                double tailProgress = 1 - (note.Time + note.Hold - songTime) / TravelSeconds;
                int tailY = this.TopY + (int)((this.LineY - this.TopY) * tailProgress);
                int headY = held || progress > 1 ? this.LineY : this.TopY + (int)((this.LineY - this.TopY) * progress);
                int top = Math.Max(this.TopY, tailY) + NoteSize / 2;
                int bottom = Math.Min(this.LineY + NoteSize / 2, headY + NoteSize / 2);
                if (bottom > top)
                    b.Draw(Game1.staminaRect, new Rectangle(x + NoteSize / 4, top, NoteSize / 2, bottom - top), LaneColor(note.Button) * (held ? 0.9f : 0.6f));
                if (tailProgress >= 0 && tailProgress <= 1.15)
                    b.Draw(Game1.staminaRect, new Rectangle(x + NoteSize / 8, tailY + NoteSize / 2 - 4, NoteSize * 3 / 4, 8), Color.White * 0.9f);
            }

            if (!headPending || (!held && (progress < 0 || progress > 1.15)))
                continue;

            int y = held ? this.LineY : this.TopY + (int)((this.LineY - this.TopY) * Math.Min(progress, 1.15));

            // a chord: a white bar joins its two notes and each has a white frame, so it is clear that both go down together
            int partner = this.ChordPartner[i];
            if (partner >= 0)
            {
                if (partner > i && this.Judged[partner] == Judgement.Pending)
                {
                    int partnerX = this.LaneLeft(Math.Max(0, Array.IndexOf(this.Lanes, this.Chart.Notes[partner].Button))) + LaneWidth / 2;
                    int fromX = Math.Min(x + NoteSize / 2, partnerX);
                    int toX = Math.Max(x + NoteSize / 2, partnerX);
                    b.Draw(Game1.staminaRect, new Rectangle(fromX, y + NoteSize / 2 - 6, toX - fromX, 12), Color.White * 0.95f);
                }

                IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x - 6, y - 6, NoteSize + 12, NoteSize + 12, Color.White, 1f, false);
            }

            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x, y, NoteSize, NoteSize, LaneColor(note.Button), 1f, false);
            this.DrawSymbol(b, note.Button, x + NoteSize / 2, y + NoteSize / 2);
        }
    }

    private void DrawStats(SpriteBatch b)
    {
        // the counters in one row over the lanes, and under them how far the song is, so nothing covers the lanes or their keys
        int laneArea = this.Lanes.Length * this.LaneWidth + (this.Lanes.Length - 1) * this.LaneGap;
        int left = this.LaneLeft(0);
        int rowY = this.yPositionOnScreen + 84;
        (string key, int count, Color color)[] stats =
        {
            ("minigame.perfect", this.PerfectCount, Color.Goldenrod),
            ("minigame.good", this.GoodCount, Color.ForestGreen),
            ("minigame.miss", this.MissCount, Color.IndianRed)
        };
        for (int i = 0; i < stats.Length; i++)
        {
            string text = this.Translation.Get(stats[i].key) + ": " + stats[i].count;
            Vector2 size = Game1.smallFont.MeasureString(text);
            int center = left + laneArea * (2 * i + 1) / (2 * stats.Length);
            Utility.drawTextWithShadow(b, text, Game1.smallFont, new Vector2(center - size.X / 2, rowY), stats[i].color);
        }

        double progress = Math.Clamp(this.SongTime() / (this.Chart.Length + EndPadding), 0, 1);
        int barY = this.yPositionOnScreen + 118;
        b.Draw(Game1.staminaRect, new Rectangle(left, barY, laneArea, 8), Color.Black * 0.4f);
        b.Draw(Game1.staminaRect, new Rectangle(left, barY, (int)(laneArea * progress), 8), new Color(150, 100, 220));
    }

    private void DrawCountdown(SpriteBatch b)
    {
        int remaining = (int)Math.Ceiling(CountdownSeconds - this.Clock.Elapsed.TotalSeconds);
        string text = Math.Max(1, remaining).ToString();
        Vector2 size = Game1.dialogueFont.MeasureString(text);
        Utility.drawTextWithShadow(b, text, Game1.dialogueFont, new Vector2(this.xPositionOnScreen + this.width / 2 - size.X / 2, this.yPositionOnScreen + this.height / 2 - size.Y / 2), Color.White);
    }

    private void DrawInstructions(SpriteBatch b)
    {
        int left = this.xPositionOnScreen + 56;
        int width = this.width - 112;
        int y = this.yPositionOnScreen + 110;

        string how = Game1.parseText(this.Translation.Get("minigame.how"), Game1.smallFont, width);
        Utility.drawTextWithShadow(b, how, Game1.smallFont, new Vector2(left, y), Game1.textColor);
        y += (int)Game1.smallFont.MeasureString(how).Y + 24;

        // for each lane: the button of the pad and the keys of the keyboard, in a row (two rows of two for four lanes)
        int perRow = this.FourLanes ? 2 : this.Lanes.Length;
        int columnWidth = width / perRow;
        int rowHeight = NoteSize + 40;
        for (int i = 0; i < this.Lanes.Length; i++)
        {
            string lane = this.Lanes[i];
            int x = left + i % perRow * columnWidth;
            int rowY = y + i / perRow * rowHeight;
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x, rowY, NoteSize, NoteSize, LaneColor(lane), 1f, false);
            this.DrawSymbol(b, lane, x + NoteSize / 2, rowY + NoteSize / 2);

            string pad = this.Translation.Get("minigame.pad", new { button = this.Bindings.DescribePad(lane) });
            string keys = Game1.parseText(this.Translation.Get("minigame.key", new { keys = this.KeysOf(lane) }), Game1.smallFont, columnWidth - NoteSize - 40);
            Utility.drawTextWithShadow(b, pad, Game1.smallFont, new Vector2(x + NoteSize + 20, rowY + 2), Game1.textColor);
            Utility.drawTextWithShadow(b, keys, Game1.smallFont, new Vector2(x + NoteSize + 20, rowY + 32), Game1.textColor);
        }
        y += (this.Lanes.Length + perRow - 1) / perRow * rowHeight + 10;

        y += 6;
        // a song with long notes has a shorter text of its own, so the buttons still fit under it
        string rulesText = this.Translation.Get(this.Chart.Notes.Any(note => note.Hold > 0) ? "minigame.rules-hold" : "minigame.rules");
        string rules = Game1.parseText(rulesText, Game1.smallFont, width);
        Utility.drawTextWithShadow(b, rules, Game1.smallFont, new Vector2(left, y), Game1.textColor);
        y += (int)Game1.smallFont.MeasureString(rules).Y + 24;

        string start = Game1.parseText(this.Translation.Get("minigame.start", new { keys = DescribeInput(Game1.options.actionButton) }), Game1.smallFont, width);
        Utility.drawTextWithShadow(b, start, Game1.smallFont, new Vector2(left, y), Color.SaddleBrown);
        y += (int)Game1.smallFont.MeasureString(start).Y + 16;

        // the buttons: start the song, or open the screen to choose the keys
        this.StartButton = new Rectangle(left, y, 200, 56);
        this.ChangeButton = new Rectangle(left + 220, y, 260, 56);
        this.DrawButton(b, this.StartButton, this.Translation.Get("minigame.start-button").ToString(), this.InstructionsFocus == 0);
        this.DrawButton(b, this.ChangeButton, this.Translation.Get("minigame.change-keys").ToString(), this.InstructionsFocus == 1);
        Utility.drawTextWithShadow(b, this.Translation.Get("minigame.change-hint"), Game1.smallFont, new Vector2(this.ChangeButton.Right + 20, this.ChangeButton.Center.Y - 14), Color.SaddleBrown);
    }

    /// <summary>Write the pad button of a lane, centered, so the notes show the button to press on the gamepad. A long name gets the small font.</summary>
    private void DrawSymbol(SpriteBatch b, string lane, int centerX, int centerY)
    {
        string symbol = this.Bindings.Symbol(lane);
        SpriteFont font = Game1.dialogueFont.MeasureString(symbol).X <= NoteSize - 12 ? Game1.dialogueFont : Game1.smallFont;
        Vector2 size = font.MeasureString(symbol);
        Utility.drawTextWithShadow(b, symbol, font, new Vector2(centerX - size.X / 2, centerY - size.Y / 2), Game1.textColor);
    }

    /// <summary>Draw a button with its label. The selected one is tinted.</summary>
    private void DrawButton(SpriteBatch b, Rectangle button, string label, bool selected)
    {
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), button.X, button.Y, button.Width, button.Height, selected ? Color.Plum : Color.White, 1f, false);
        Vector2 size = Game1.smallFont.MeasureString(label);
        Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(button.Center.X - size.X / 2f, button.Center.Y - size.Y / 2f), Game1.textColor);
    }

    /// <summary>The screen to choose the key and the pad button of each lane.</summary>
    private void DrawEditor(SpriteBatch b)
    {
        this.ChangeButton = Rectangle.Empty;
        this.StartButton = Rectangle.Empty;
        int left = this.xPositionOnScreen + 56;
        int width = this.width - 112;
        int y = this.yPositionOnScreen + 110;

        string how = Game1.parseText(this.Translation.Get("minigame.keys-how"), Game1.smallFont, width);
        Utility.drawTextWithShadow(b, how, Game1.smallFont, new Vector2(left, y), Game1.textColor);
        y += (int)Game1.smallFont.MeasureString(how).Y + 20;

        // a card for each lane, two in a row
        int columnWidth = width / 2;
        int rowHeight = NoteSize + 40;
        this.LaneCards = new Rectangle[this.Lanes.Length];
        for (int i = 0; i < this.Lanes.Length; i++)
        {
            string lane = this.Lanes[i];
            var card = new Rectangle(left + i % 2 * columnWidth, y + i / 2 * rowHeight, columnWidth - 16, rowHeight - 10);
            this.LaneCards[i] = card;
            bool selected = i == this.EditLane;
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), card.X, card.Y, card.Width, card.Height, selected ? Color.Plum : Color.White, 1f, false);

            int boxX = card.X + 16;
            int boxY = card.Y + (card.Height - NoteSize) / 2;
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), boxX, boxY, NoteSize, NoteSize, LaneColor(lane), 1f, false);
            this.DrawSymbol(b, lane, boxX + NoteSize / 2, boxY + NoteSize / 2);

            int textX = boxX + NoteSize + 20;
            if (selected && this.Listening)
            {
                string waiting = Game1.parseText(this.Translation.Get("minigame.keys-listening"), Game1.smallFont, card.Right - textX - 12);
                Utility.drawTextWithShadow(b, waiting, Game1.smallFont, new Vector2(textX, card.Y + 14), Color.DarkRed);
            }
            else
            {
                string pad = this.Translation.Get("minigame.pad", new { button = this.Bindings.DescribePad(lane) });
                string keys = Game1.parseText(this.Translation.Get("minigame.key", new { keys = this.KeysOf(lane) }), Game1.smallFont, card.Right - textX - 12);
                Utility.drawTextWithShadow(b, pad, Game1.smallFont, new Vector2(textX, card.Y + 10), Game1.textColor);
                Utility.drawTextWithShadow(b, keys, Game1.smallFont, new Vector2(textX, card.Y + 38), Game1.textColor);
            }
        }
        y += (this.Lanes.Length + 1) / 2 * rowHeight + 4;

        // the box for the mouse buttons shows only while the screen waits for a key
        this.MouseZone = Rectangle.Empty;
        if (this.Listening)
        {
            this.MouseZone = new Rectangle(left, y, width - 16, 56);
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.MouseZone.X, this.MouseZone.Y, this.MouseZone.Width, this.MouseZone.Height, Color.LightGray, 1f, false);
            string mouse = this.Translation.Get("minigame.keys-mouse");
            Vector2 mouseSize = Game1.smallFont.MeasureString(mouse);
            Utility.drawTextWithShadow(b, mouse, Game1.smallFont, new Vector2(this.MouseZone.Center.X - mouseSize.X / 2f, this.MouseZone.Center.Y - mouseSize.Y / 2f), Game1.textColor);
        }
        else if (this.Notice.Length > 0)
        {
            Utility.drawTextWithShadow(b, this.Notice, Game1.smallFont, new Vector2(left, y + 14), Color.ForestGreen);
        }

        // Reset and Done, at the bottom
        int buttonsY = this.yPositionOnScreen + this.height - 100;
        this.ResetButton = new Rectangle(left, buttonsY, 160, 56);
        this.DoneButton = new Rectangle(left + 180, buttonsY, 160, 56);
        this.DrawButton(b, this.ResetButton, this.Translation.Get("minigame.keys-reset").ToString(), this.EditLane == this.Lanes.Length);
        this.DrawButton(b, this.DoneButton, this.Translation.Get("minigame.keys-done").ToString(), this.EditLane == this.Lanes.Length + 1);
        Utility.drawTextWithShadow(b, this.Translation.Get("minigame.keys-help"), Game1.smallFont, new Vector2(this.DoneButton.Right + 24, buttonsY + 12), Color.SaddleBrown);
    }

    private void DrawResults(SpriteBatch b)
    {
        if (this.Result is not { } result)
            return;

        int centerX = this.xPositionOnScreen + this.width / 2;
        int y = this.yPositionOnScreen + 120;

        string score = this.Translation.Get("minigame.score", new { percent = (int)Math.Round(result.Score * 100) });
        Vector2 scoreSize = Game1.dialogueFont.MeasureString(score);
        Utility.drawTextWithShadow(b, score, Game1.dialogueFont, new Vector2(centerX - scoreSize.X / 2, y), Game1.textColor);
        y += 80;

        foreach ((string key, int count, Color color) in new[]
        {
            ("minigame.perfect", result.Perfect, Color.Goldenrod),
            ("minigame.good", result.Good, Color.ForestGreen),
            ("minigame.miss", result.Miss, Color.IndianRed)
        })
        {
            string line = this.Translation.Get(key) + ": " + count;
            Vector2 size = Game1.smallFont.MeasureString(line);
            Utility.drawTextWithShadow(b, line, Game1.smallFont, new Vector2(centerX - size.X / 2, y), color);
            y += 40;
        }

        y += 30;
        string quality = this.Translation.Get($"minigame.quality.{result.Quality}");
        string reward = this.Practice
            ? this.Translation.Get("minigame.practice-result").ToString()
            : this.FailBelow > 0 && result.Score < this.FailBelow
                ? this.Translation.Get("minigame.failed").ToString()
                : this.Translation.Get("minigame.reward", new { quality, count = result.Quantity });
        Vector2 rewardSize = Game1.dialogueFont.MeasureString(reward);
        Utility.drawTextWithShadow(b, reward, Game1.dialogueFont, new Vector2(centerX - rewardSize.X / 2, y), Game1.textColor);

        string close = this.Translation.Get("minigame.close", new { keys = DescribeInput(Game1.options.actionButton) });
        Vector2 closeSize = Game1.smallFont.MeasureString(close);
        Utility.drawTextWithShadow(b, close, Game1.smallFont, new Vector2(centerX - closeSize.X / 2, this.yPositionOnScreen + this.height - 80), Color.SaddleBrown);
    }
}
