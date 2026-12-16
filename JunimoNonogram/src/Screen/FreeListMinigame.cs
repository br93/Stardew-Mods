using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Minigames;
using JunimoNonogram.Pool;
using JunimoNonogram.Run;

namespace JunimoNonogram.Screen;

/// <summary>
/// Free Mode: the list of every puzzle, by level and name, with a Stardrop in the column of each mode (Progress, Endless, Free) where the puzzle
/// was solved. A puzzle chosen opens in a <see cref="NonogramMinigame"/>, and leaving it or going on with Continue comes back here. The lines
/// are made once; only the ones which show are measured and drawn, and nothing is made new while drawing.
/// </summary>
internal sealed class FreeListMinigame : IMinigame
{
    private static readonly Color BackgroundColor = new(28, 22, 48);
    private static readonly Color SelectedColor = new(52, 42, 84);
    private static readonly Color FocusColor = new(255, 214, 102);
    private static readonly Color HeaderColor = new(214, 170, 90);
    private static readonly Color TextColor = new(240, 230, 210);
    private static readonly Color DimColor = new(170, 160, 150);
    private static readonly Color TrackColor = new(60, 50, 90);

    private const int Margin = 12;
    private const int MaxContentWidth = 900;
    private const int RowHeight = 40;
    private const int IconSize = 32;
    private const int ColumnWidth = 56;
    private const int ScrollWidth = 14;
    private const int ScrollGap = 10;
    private const int TextGap = 16;
    private const int WheelLines = 3;

    // holding up or down repeats the step: first after a pause, then at a steady pace
    private const double RepeatFirstMs = 300;
    private const double RepeatEveryMs = 80;

    private readonly PuzzlePool pool;
    private readonly PuzzleDoneStore done;
    private readonly FreeTexts texts;
    private readonly GameTexts gameTexts;
    private readonly Action<string> log;
    private readonly Action<PuzzleDoneStore> onDone;
    private readonly FreeListState state;
    private readonly NonogramInput input = new();
    private readonly MinigameMusic music = new();
    private readonly Texture2D pixel;
    private readonly Texture2D iconTexture;
    private readonly Rectangle iconSource;

    private readonly string[] levelTitles = new string[PuzzlePool.Levels + 1];
    private readonly string[] shownNames;
    private readonly string?[] sizeTexts;
    private string doneText = string.Empty;
    private Vector2 titleSize;
    private Vector2 doneSize;
    private string sizeSample = string.Empty;

    // the places, worked out when the screen opens and when the window changes size
    private int left;
    private int listWidth;
    private int nameX;
    private int nameMax;
    private int levelX;
    private int[] columnX = new int[3];
    private int listTop;
    private int columnTitleY;
    private int doneY;
    private Rectangle track;

    private InputSample previous;
    private NonogramMinigame? child;
    private bool leaving;
    private int lastMouseX = int.MinValue;
    private int lastMouseY = int.MinValue;
    private int repeatDirection;
    private double repeatHeldMs;
    private double repeatNextMs;
    private bool dragging;
    private int dragOffset;

    public FreeListMinigame(PuzzlePool pool, PuzzleDoneStore done, FreeTexts texts, GameTexts gameTexts, Action<string> log, Action<PuzzleDoneStore> onDone)
    {
        this.pool = pool;
        this.done = done;
        this.texts = texts;
        this.gameTexts = gameTexts;
        this.log = log;
        this.onDone = onDone;
        this.state = new FreeListState(FreeListState.BuildRows(pool.All));
        this.shownNames = new string[this.state.Rows.Length];
        this.sizeTexts = new string?[this.state.Rows.Length];

        for (int level = 1; level <= PuzzlePool.Levels; level++)
            this.levelTitles[level] = string.Format(texts.Level, level);

        this.pixel = new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
        this.pixel.SetData(new[] { Color.White });

        // the Stardrop of the game, read once from its own texture
        ParsedItemData stardrop = ItemRegistry.GetDataOrErrorItem("(O)434");
        this.iconTexture = stardrop.GetTexture();
        this.iconSource = stardrop.GetSourceRect();

        this.titleSize = Game1.dialogueFont.MeasureString(texts.Title);

        // the size column is as wide as the biggest grid of the pool
        int widest = 0;
        int tallest = 0;
        foreach (PoolEntry entry in pool.All)
        {
            widest = Math.Max(widest, entry.Width);
            tallest = Math.Max(tallest, entry.Height);
        }

        this.sizeSample = SizeText(widest, tallest);
        this.SetDoneText();
        this.UpdateLayout();
        this.previous = this.input.Sample();

        // like the title of Endless Mode, the list has no music
        this.music.Begin(log);
        this.music.Play(MinigameMusic.Silence, log);
    }

    /// <summary>The count of the puzzles solved in any mode, written once and again only when one is solved.</summary>
    private void SetDoneText()
    {
        this.doneText = string.Format(this.texts.Done, this.done.CountDone(this.pool.All), this.pool.Count);
        this.doneSize = Game1.smallFont.MeasureString(this.doneText);
    }

    /// <summary>Works out the places and how many lines fit. It runs when the screen opens and when the window changes size, never while drawing.</summary>
    private void UpdateLayout()
    {
        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;
        int contentWidth = Math.Min(screen.Width - 2 * Margin, MaxContentWidth);
        this.left = (screen.Width - contentWidth) / 2;
        this.listWidth = contentWidth - ScrollWidth - ScrollGap;

        this.columnX[2] = this.left + this.listWidth - ColumnWidth;
        this.columnX[1] = this.columnX[2] - ColumnWidth;
        this.columnX[0] = this.columnX[1] - ColumnWidth;

        int levelWidth = (int)Game1.smallFont.MeasureString(this.sizeSample).X;
        this.levelX = this.columnX[0] - TextGap - levelWidth;
        this.nameX = this.left + 14;
        this.nameMax = Math.Max(40, this.levelX - TextGap - this.nameX);
        Array.Clear(this.shownNames, 0, this.shownNames.Length);

        this.doneY = Margin + (int)this.titleSize.Y;
        this.columnTitleY = this.doneY + Game1.smallFont.LineSpacing + 8;
        this.listTop = this.columnTitleY + Game1.smallFont.LineSpacing + 8;
        int listBottom = screen.Height - Margin;
        this.state.SetVisible((listBottom - this.listTop) / RowHeight);
        this.track = new Rectangle(this.left + contentWidth - ScrollWidth, this.listTop, ScrollWidth, this.state.Visible * RowHeight);
    }

    public void changeScreenSize()
    {
        this.child?.changeScreenSize();
        this.UpdateLayout();
    }

    private Rectangle ThumbRect()
    {
        int rows = this.state.Rows.Length;
        if (rows <= this.state.Visible)
            return this.track;

        int height = Math.Max(24, this.track.Height * this.state.Visible / rows);
        int range = this.track.Height - height;
        int y = this.track.Y + (this.state.MaxTop == 0 ? 0 : range * this.state.Top / this.state.MaxTop);
        return new Rectangle(this.track.X, y, this.track.Width, height);
    }

    public bool tick(GameTime time)
    {
        if (this.child is not null)
        {
            // a puzzle is open: it runs by itself, and the list comes back when it ends (Continue or Leave)
            if (!this.child.tick(time))
                return false;

            this.child.unload();
            this.child = null;
            this.previous = this.input.Sample();
            this.lastMouseX = int.MinValue;
            this.repeatDirection = 0;
            this.dragging = false;
            return false;
        }

        InputSample now = this.input.Sample();
        InputSample before = this.previous;
        this.previous = now;

        if (now.Leave && !before.Leave)
        {
            // nothing is at risk in the list, so leaving needs no question
            this.leaving = true;
            return true;
        }

        this.ReadKeys(now, before, time.ElapsedGameTime.TotalMilliseconds);
        this.ReadMouse(now, before);
        return this.leaving;
    }

    private void ReadKeys(InputSample now, InputSample before, double elapsedMs)
    {
        int direction = now.Up && !now.Down ? -1 : now.Down && !now.Up ? 1 : 0;
        if (direction == 0)
        {
            this.repeatDirection = 0;
        }
        else if (direction != this.repeatDirection)
        {
            this.repeatDirection = direction;
            this.repeatHeldMs = 0;
            this.repeatNextMs = RepeatFirstMs;
            this.state.Move(direction);
        }
        else
        {
            this.repeatHeldMs += elapsedMs;
            while (this.repeatHeldMs >= this.repeatNextMs)
            {
                this.state.Move(direction);
                this.repeatNextMs += RepeatEveryMs;
            }
        }

        if (now.PageUp && !before.PageUp)
            this.state.Page(-1);
        else if (now.PageDown && !before.PageDown)
            this.state.Page(1);
        else if (now.Home && !before.Home)
            this.state.Home();
        else if (now.End && !before.End)
            this.state.End();

        bool open = (now.Finish && !before.Finish) || (now.Contains && !before.Contains) || (now.NotContains && !before.NotContains);
        if (open)
            this.OpenSelected();
    }

    private void ReadMouse(InputSample now, InputSample before)
    {
        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();

        int wheel = now.Wheel - before.Wheel;
        if (wheel != 0)
            this.state.Scroll(wheel > 0 ? -WheelLines : WheelLines);

        Rectangle thumb = this.ThumbRect();
        if (now.MouseLeft && !before.MouseLeft)
        {
            if (thumb.Contains(mouseX, mouseY) && this.state.Rows.Length > this.state.Visible)
            {
                this.dragging = true;
                this.dragOffset = mouseY - thumb.Y;
            }
            else if (this.track.Contains(mouseX, mouseY))
            {
                this.state.Scroll(mouseY < thumb.Y ? -this.state.Visible : this.state.Visible);
            }
            else if (this.IsOverList(mouseX, mouseY) && this.state.SelectShown((mouseY - this.listTop) / RowHeight))
            {
                this.OpenSelected();
                return;
            }
        }

        if (this.dragging)
        {
            if (now.MouseLeft)
            {
                int range = this.track.Height - thumb.Height;
                if (range > 0)
                    this.state.SetTopFromFraction((mouseY - this.dragOffset - this.track.Y) / (float)range);
            }
            else
            {
                this.dragging = false;
            }
        }
        else if ((mouseX != this.lastMouseX || mouseY != this.lastMouseY) && this.IsOverList(mouseX, mouseY))
        {
            // the line under the mouse is the chosen one
            this.state.SelectShown((mouseY - this.listTop) / RowHeight);
        }

        this.lastMouseX = mouseX;
        this.lastMouseY = mouseY;
    }

    private bool IsOverList(int x, int y) => x >= this.left && x < this.left + this.listWidth && y >= this.listTop && y < this.listTop + this.state.Visible * RowHeight;

    /// <summary>Opens the chosen puzzle. If its sprite can't be built, the reason goes to the log and the list stays.</summary>
    private void OpenSelected()
    {
        PoolEntry? entry = this.state.Rows[this.state.Selected].Entry;
        if (entry is null)
            return;

        PuzzleImage? image = this.pool.Build(entry, this.log);
        if (image is null)
        {
            this.log($"The puzzle {entry.Name} couldn't be built (see the lines above), so it didn't open.");
            return;
        }

        this.log($"[test] Free Mode: {entry.Name} ({entry.Source}) opened.");
        this.dragging = false;
        this.child = new NonogramMinigame(this.texts.Title, this.gameTexts, image.Puzzle, image.Name, this.log, image.Colors, onPuzzleSolved: () => this.OnSolved(entry));
    }

    private void OnSolved(PoolEntry entry)
    {
        if (!this.done.Mark(DoneMode.Free, entry.Source))
            return;

        this.SetDoneText();
        this.log($"[test] Free Mode: {entry.Name} is marked as solved in Free Mode ({this.done.CountDone(this.pool.All)} of {this.pool.Count} solved in any mode).");
        this.onDone(this.done);
    }

    public void draw(SpriteBatch b)
    {
        if (this.child is not null)
        {
            this.child.draw(b);
            return;
        }

        b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);
        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;
        b.Draw(this.pixel, new Rectangle(0, 0, screen.Width, screen.Height), BackgroundColor);

        b.DrawString(Game1.dialogueFont, this.texts.Title, new Vector2((screen.Width - this.titleSize.X) / 2f, Margin), HeaderColor);
        b.DrawString(Game1.smallFont, this.doneText, new Vector2((screen.Width - this.doneSize.X) / 2f, this.doneY), TextColor);

        this.DrawColumnTitle(b, this.texts.Progress, this.columnX[0]);
        this.DrawColumnTitle(b, this.texts.Endless, this.columnX[1]);
        this.DrawColumnTitle(b, this.texts.Free, this.columnX[2]);

        int last = Math.Min(this.state.Rows.Length, this.state.Top + this.state.Visible);
        for (int index = this.state.Top; index < last; index++)
            this.DrawRow(b, index, this.listTop + (index - this.state.Top) * RowHeight);

        this.DrawScrollBar(b);
        b.End();
    }

    private void DrawColumnTitle(SpriteBatch b, string text, int columnX)
    {
        Vector2 size = Game1.smallFont.MeasureString(text);
        b.DrawString(Game1.smallFont, text, new Vector2(columnX + (ColumnWidth - size.X) / 2f, this.columnTitleY), HeaderColor);
    }

    private void DrawRow(SpriteBatch b, int index, int y)
    {
        FreeRow row = this.state.Rows[index];
        int textY = y + (RowHeight - Game1.smallFont.LineSpacing) / 2;
        if (row.IsHeader)
        {
            b.DrawString(Game1.smallFont, this.levelTitles[row.Level], new Vector2(this.nameX, textY), HeaderColor);
            b.Draw(this.pixel, new Rectangle(this.left, y + RowHeight - 4, this.listWidth, 2), HeaderColor * 0.6f);
            return;
        }

        if (index == this.state.Selected)
        {
            b.Draw(this.pixel, new Rectangle(this.left - 3, y - 1, this.listWidth + 6, RowHeight + 2), FocusColor);
            b.Draw(this.pixel, new Rectangle(this.left, y + 2, this.listWidth, RowHeight - 4), SelectedColor);
        }

        PoolEntry entry = row.Entry!;
        b.DrawString(Game1.smallFont, this.NameOf(index, entry), new Vector2(this.nameX, textY), TextColor);
        b.DrawString(Game1.smallFont, this.SizeOf(index, entry), new Vector2(this.levelX, textY), DimColor);

        for (int mode = 0; mode < 3; mode++)
        {
            if (this.done.IsDone((DoneMode)mode, entry.Source))
                b.Draw(this.iconTexture, new Rectangle(this.columnX[mode] + (ColumnWidth - IconSize) / 2, y + (RowHeight - IconSize) / 2, IconSize, IconSize), this.iconSource, Color.White);
        }
    }

    /// <summary>The name of a puzzle, cut so that it fits its place. It is made the first time the line shows, and kept.</summary>
    private string NameOf(int index, PoolEntry entry)
    {
        string? shown = this.shownNames[index];
        if (shown is not null)
            return shown;

        string name = entry.Name;
        while (name.Length > 1 && Game1.smallFont.MeasureString(name).X > this.nameMax)
            name = name.Substring(0, name.Length - 1);

        this.shownNames[index] = name;
        return name;
    }

    /// <summary>The size of the grid of a puzzle, like "10 x 8". It is made the first time the line shows, and kept.</summary>
    private string SizeOf(int index, PoolEntry entry)
    {
        return this.sizeTexts[index] ??= SizeText(entry.Width, entry.Height);
    }

    private static string SizeText(int width, int height) => width + " x " + height;

    private void DrawScrollBar(SpriteBatch b)
    {
        b.Draw(this.pixel, this.track, TrackColor);
        if (this.state.Rows.Length > this.state.Visible)
            b.Draw(this.pixel, this.ThumbRect(), this.dragging ? FocusColor : HeaderColor);
    }

    public void unload()
    {
        this.child?.unload();
        this.child = null;
        this.music.Stop(this.log);
        this.pixel.Dispose();
    }

    public bool forceQuit()
    {
        this.child?.forceQuit();
        this.child = null;
        this.music.Stop(this.log);
        this.leaving = true;
        return true;
    }

    public string minigameId() => "br93.JunimoNonogram";

    // the rest of the interface isn't used: the real devices are read in tick, like in the puzzle screen
    public bool overrideFreeMouseMovement() => false;

    public bool doMainGameUpdates() => false;

    public void receiveKeyPress(Keys k)
    {
    }

    public void receiveKeyRelease(Keys k)
    {
    }

    public void receiveLeftClick(int x, int y, bool playSound = true)
    {
    }

    public void receiveRightClick(int x, int y, bool playSound = true)
    {
    }

    public void releaseLeftClick(int x, int y)
    {
    }

    public void releaseRightClick(int x, int y)
    {
    }

    public void leftClickHeld(int x, int y)
    {
    }

    public void receiveEventPoke(int data)
    {
    }
}
