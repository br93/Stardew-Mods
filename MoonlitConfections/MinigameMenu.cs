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

    /// <summary>The button of the note: "A" (the action button) or "X" (the use tool button).</summary>
    public string Button { get; set; } = "A";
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

/// <summary>The rhythm minigame: the notes of a song come down two lanes and the player hits each one when it reaches the line.</summary>
public class MinigameMenu : IClickableMenu
{
    private enum Phase { Instructions, Countdown, Playing, Results }

    /// <summary>How long a note takes to come down to the line, in seconds. The first notes are on the screen before the music starts.</summary>
    private const double TravelSeconds = 1.3;

    /// <summary>The distance from the note time which counts as Perfect, and as Good, in seconds.</summary>
    private const double PerfectWindow = 0.075;
    private const double GoodWindow = 0.15;

    private const double CountdownSeconds = 3.0;

    /// <summary>How long after the last note the results appear, in seconds.</summary>
    private const double EndPadding = 1.2;

    private const int NoteSize = 56;
    private const int LaneWidth = 170;
    private const int LaneGap = 30;

    private enum Judgement { Pending, Perfect, Good, Miss }

    private readonly ITranslationHelper Translation;
    private readonly SongChart Chart;
    private readonly string CueId;
    private readonly MinigameSounds Sounds;
    private readonly string Title;
    private readonly Action<MinigameResult> OnFinished;
    private readonly bool Practice;
    private readonly Judgement[] Judged;

    /// <summary>The time of the current phase. In the playing phase the music starts when it reaches the travel time.</summary>
    private readonly Stopwatch Clock = new();

    private Phase CurrentPhase = Phase.Instructions;
    private bool AudioStarted;
    private int PerfectCount;
    private int GoodCount;
    private int MissCount;
    private MinigameResult? Result;

    /// <summary>The last judgement of each lane (0 for A, 1 for X) and the song time when it happened, for the little text over the line.</summary>
    private readonly (Judgement Value, double Time)[] LastJudgement = new (Judgement, double)[2];

    /// <param name="translation">The translation helper.</param>
    /// <param name="title">The name shown at the top, such as the name of the chocolate.</param>
    /// <param name="chart">The notes of the song.</param>
    /// <param name="cueId">The audio cue of the song.</param>
    /// <param name="sounds">The audio cues of the sounds of the judgements.</param>
    /// <param name="onFinished">Called once, when the results show.</param>
    /// <param name="practice">Whether this is practice: the results say that no chocolate was made.</param>
    public MinigameMenu(ITranslationHelper translation, string title, SongChart chart, string cueId, MinigameSounds sounds, Action<MinigameResult> onFinished, bool practice = false)
        : base(0, 0, 900, 640, showUpperRightCloseButton: false)
    {
        this.Translation = translation;
        this.Title = title;
        this.Chart = chart;
        this.CueId = cueId;
        this.Sounds = sounds;
        this.OnFinished = onFinished;
        this.Practice = practice;
        this.Judged = new Judgement[chart.Notes.Count];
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

    public override void update(GameTime time)
    {
        base.update(time);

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
            if (this.Judged[i] == Judgement.Pending && songTime > this.Chart.Notes[i].Time + GoodWindow)
                this.SetJudgement(i, Judgement.Miss, songTime);
        }

        if (songTime > this.Chart.Length + EndPadding)
            this.ShowResults();
    }

    public override void receiveKeyPress(Keys key)
    {
        switch (this.CurrentPhase)
        {
            case Phase.Instructions:
                if (this.IsConfirmKey(key))
                    this.StartCountdown();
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
                if (b == Buttons.A)
                    this.StartCountdown();
                else if (b == Buttons.B)
                    this.exitThisMenu();
                break;

            case Phase.Countdown:
                if (b == Buttons.B)
                    this.exitThisMenu();
                break;

            case Phase.Playing:
                if (b == Buttons.A)
                    this.Hit("A");
                else if (b == Buttons.X)
                    this.Hit("X");
                break;

            case Phase.Results:
                if (b == Buttons.A || b == Buttons.B)
                    this.exitThisMenu();
                break;
        }
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        // the use tool button is the left mouse button in the default settings, so a click can hit an X note
        bool leftClickIsUseTool = Game1.options.useToolButton.Any(button => button.mouseLeft);
        switch (this.CurrentPhase)
        {
            case Phase.Instructions:
                this.StartCountdown();
                break;

            case Phase.Playing:
                if (leftClickIsUseTool)
                    this.Hit("X");
                break;

            case Phase.Results:
                this.exitThisMenu();
                break;
        }
    }

    public override void receiveRightClick(int x, int y, bool playSound = true)
    {
        if (this.CurrentPhase == Phase.Playing && Game1.options.actionButton.Any(button => button.mouseRight))
            this.Hit("A");
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.75f);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, Color.White, 1f, true);
        SpriteText.drawStringHorizontallyCenteredAt(b, this.Title, this.xPositionOnScreen + this.width / 2, this.yPositionOnScreen + 36);

        switch (this.CurrentPhase)
        {
            case Phase.Instructions:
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

    /// <summary>Judge the press of a lane button: the closest note of that lane which hasn't been judged and is near enough.</summary>
    private void Hit(string button)
    {
        double songTime = this.SongTime();
        int best = -1;
        double bestDistance = double.MaxValue;
        for (int i = 0; i < this.Judged.Length; i++)
        {
            if (this.Judged[i] != Judgement.Pending || this.Chart.Notes[i].Button != button)
                continue;

            double distance = Math.Abs(this.Chart.Notes[i].Time - songTime);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }

        // a press with no note near it does nothing, so a stray press doesn't cost anything
        if (best < 0 || bestDistance > GoodWindow)
            return;

        this.SetJudgement(best, bestDistance <= PerfectWindow ? Judgement.Perfect : Judgement.Good, songTime);
    }

    private void SetJudgement(int index, Judgement judgement, double songTime)
    {
        this.Judged[index] = judgement;
        switch (judgement)
        {
            case Judgement.Perfect: this.PerfectCount++; break;
            case Judgement.Good: this.GoodCount++; break;
            default: this.MissCount++; break;
        }

        int lane = this.Chart.Notes[index].Button == "A" ? 0 : 1;
        this.LastJudgement[lane] = (judgement, songTime);

        // quiet sounds, so they don't cover the music
        Game1.playSound(judgement == Judgement.Perfect ? this.Sounds.Perfect : judgement == Judgement.Good ? this.Sounds.Good : this.Sounds.Miss);
    }

    // ----- input mapping -----

    private bool IsConfirmKey(Keys key) => Game1.options.doesInputListContain(Game1.options.actionButton, key) || key == Keys.Enter;

    private bool IsLeaveKey(Keys key) => key == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, key);

    /// <summary>Get the lane of a key: "A" for the action button and "X" for the use tool button, as the game has them set.</summary>
    private string? LaneForKey(Keys key)
    {
        if (Game1.options.doesInputListContain(Game1.options.actionButton, key))
            return "A";
        if (Game1.options.doesInputListContain(Game1.options.useToolButton, key))
            return "X";
        return null;
    }

    /// <summary>Describe the keys and mouse buttons of an action, as the game has them set.</summary>
    private static string DescribeInput(InputButton[] buttons)
    {
        return string.Join(" / ", buttons.Select(button => button.mouseLeft ? "Left click" : button.mouseRight ? "Right click" : button.key.ToString()));
    }

    private string KeysOf(string lane) => DescribeInput(lane == "A" ? Game1.options.actionButton : Game1.options.useToolButton);

    // ----- layout and drawing -----

    private int LineY => this.yPositionOnScreen + this.height - 150;

    private int TopY => this.yPositionOnScreen + 130;

    private int LaneLeft(int lane)
    {
        int total = 2 * LaneWidth + LaneGap;
        return this.xPositionOnScreen + this.width / 2 - total / 2 + lane * (LaneWidth + LaneGap);
    }

    private void Layout()
    {
        this.width = 900;
        this.height = Math.Min(640, Game1.uiViewport.Height - 40);
        this.xPositionOnScreen = Game1.uiViewport.Width / 2 - this.width / 2;
        this.yPositionOnScreen = Game1.uiViewport.Height / 2 - this.height / 2;
    }

    private static Color LaneColor(string lane) => lane == "A" ? new Color(150, 100, 220) : new Color(240, 190, 80);

    /// <summary>Draw the two lanes, the line, the buttons under it and the notes on their way down.</summary>
    private void DrawLanes(SpriteBatch b, double songTime)
    {
        for (int lane = 0; lane < 2; lane++)
        {
            string name = lane == 0 ? "A" : "X";
            int left = this.LaneLeft(lane);
            b.Draw(Game1.staminaRect, new Rectangle(left, this.TopY, LaneWidth, this.LineY - this.TopY + NoteSize), Color.Black * 0.35f);

            // the line, and the two ways to press the lane: the pad button and the keys
            b.Draw(Game1.staminaRect, new Rectangle(left, this.LineY + NoteSize / 2 - 2, LaneWidth, 4), LaneColor(name));
            string pad = this.Translation.Get("minigame.pad", new { button = name });
            string keys = this.Translation.Get("minigame.key", new { keys = this.KeysOf(name) });
            int textY = this.LineY + NoteSize + 14;
            Utility.drawTextWithShadow(b, Game1.parseText(pad, Game1.smallFont, LaneWidth), Game1.smallFont, new Vector2(left, textY), Game1.textColor);
            Utility.drawTextWithShadow(b, Game1.parseText(keys, Game1.smallFont, LaneWidth), Game1.smallFont, new Vector2(left, textY + 32), Game1.textColor);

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
            if (this.Judged[i] != Judgement.Pending)
                continue;

            ChartNote note = this.Chart.Notes[i];
            double progress = 1 - (note.Time - songTime) / TravelSeconds;
            if (progress < 0 || progress > 1.15)
                continue;

            int lane = note.Button == "A" ? 0 : 1;
            int x = this.LaneLeft(lane) + LaneWidth / 2 - NoteSize / 2;
            int y = this.TopY + (int)((this.LineY - this.TopY) * progress);
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x, y, NoteSize, NoteSize, LaneColor(note.Button), 1f, false);
            Vector2 size = Game1.dialogueFont.MeasureString(note.Button);
            Utility.drawTextWithShadow(b, note.Button, Game1.dialogueFont, new Vector2(x + NoteSize / 2 - size.X / 2, y + NoteSize / 2 - size.Y / 2), Game1.textColor);
        }
    }

    private void DrawStats(SpriteBatch b)
    {
        int left = this.xPositionOnScreen + 56;
        int top = this.TopY;
        Utility.drawTextWithShadow(b, this.Translation.Get("minigame.perfect") + ": " + this.PerfectCount, Game1.smallFont, new Vector2(left, top), Color.Goldenrod);
        Utility.drawTextWithShadow(b, this.Translation.Get("minigame.good") + ": " + this.GoodCount, Game1.smallFont, new Vector2(left, top + 36), Color.ForestGreen);
        Utility.drawTextWithShadow(b, this.Translation.Get("minigame.miss") + ": " + this.MissCount, Game1.smallFont, new Vector2(left, top + 72), Color.IndianRed);

        // how far the song is
        int barWidth = this.width - 112;
        double progress = Math.Clamp(this.SongTime() / (this.Chart.Length + EndPadding), 0, 1);
        int barY = this.yPositionOnScreen + this.height - 56;
        b.Draw(Game1.staminaRect, new Rectangle(this.xPositionOnScreen + 56, barY, barWidth, 8), Color.Black * 0.4f);
        b.Draw(Game1.staminaRect, new Rectangle(this.xPositionOnScreen + 56, barY, (int)(barWidth * progress), 8), new Color(150, 100, 220));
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

        // for each lane, the button of the pad and the keys of the keyboard
        foreach (string lane in new[] { "A", "X" })
        {
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), left, y, NoteSize, NoteSize, LaneColor(lane), 1f, false);
            Vector2 size = Game1.dialogueFont.MeasureString(lane);
            Utility.drawTextWithShadow(b, lane, Game1.dialogueFont, new Vector2(left + NoteSize / 2 - size.X / 2, y + NoteSize / 2 - size.Y / 2), Game1.textColor);

            string pad = this.Translation.Get("minigame.pad", new { button = lane });
            string keys = this.Translation.Get("minigame.key", new { keys = this.KeysOf(lane) });
            Utility.drawTextWithShadow(b, pad, Game1.smallFont, new Vector2(left + NoteSize + 24, y + 2), Game1.textColor);
            Utility.drawTextWithShadow(b, keys, Game1.smallFont, new Vector2(left + NoteSize + 24, y + 32), Game1.textColor);
            y += NoteSize + 20;
        }

        y += 6;
        string rules = Game1.parseText(this.Translation.Get("minigame.rules"), Game1.smallFont, width);
        Utility.drawTextWithShadow(b, rules, Game1.smallFont, new Vector2(left, y), Game1.textColor);
        y += (int)Game1.smallFont.MeasureString(rules).Y + 24;

        string start = Game1.parseText(this.Translation.Get("minigame.start", new { keys = DescribeInput(Game1.options.actionButton) }), Game1.smallFont, width);
        Utility.drawTextWithShadow(b, start, Game1.smallFont, new Vector2(left, y), Color.SaddleBrown);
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
            : this.Translation.Get("minigame.reward", new { quality, count = result.Quantity });
        Vector2 rewardSize = Game1.dialogueFont.MeasureString(reward);
        Utility.drawTextWithShadow(b, reward, Game1.dialogueFont, new Vector2(centerX - rewardSize.X / 2, y), Game1.textColor);

        string close = this.Translation.Get("minigame.close", new { keys = DescribeInput(Game1.options.actionButton) });
        Vector2 closeSize = Game1.smallFont.MeasureString(close);
        Utility.drawTextWithShadow(b, close, Game1.smallFont, new Vector2(centerX - closeSize.X / 2, this.yPositionOnScreen + this.height - 80), Color.SaddleBrown);
    }
}
