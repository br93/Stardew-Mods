using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Minigames;

namespace JunimoNonogram;

/// <summary>The screen which opens in place of Junimo Kart. For now it only shows a puzzle and leaves with Esc: marking the cells comes in the next parts of step 4.</summary>
internal sealed class NonogramMinigame : IMinigame
{
    private static readonly Color BackgroundColor = new(28, 22, 48);
    private static readonly Color HeaderColor = new(214, 170, 90);
    private static readonly Color HintColor = new(240, 230, 210);

    private const int Margin = 12;

    // the texts and their sizes are made once, so drawing doesn't make anything new
    private readonly string header;
    private readonly string hint;
    private readonly Vector2 headerSize;
    private readonly Vector2 hintSize;
    private readonly Texture2D pixel;
    private readonly PuzzleView view;
    private readonly PuzzleController controller;
    private readonly NonogramPuzzle puzzle;
    private readonly Action<string> log;

    private readonly NonogramInput input;

    private float headerScale = 1f;
    private bool leaving;
    private bool leavingLogged;

    // what was held at the last tick, to find the changes. At the start it is what is held now, so a button which
    // opened the game and is still down does nothing
    private InputSample previous;

    // the mark which the mouse is holding (Empty when none is)
    private CellState mouseMark = CellState.Empty;

    // the mouse position of the last tick, to know when the mouse moved
    private int lastMouseX = int.MinValue;
    private int lastMouseY = int.MinValue;

    // holding a direction repeats the step: first after a pause, then at a steady pace
    private const double RepeatFirstMs = 300;
    private const double RepeatEveryMs = 80;
    private bool repeating;
    private int repeatDx;
    private int repeatDy;
    private double repeatHeldMs;
    private double repeatNextMs;

    public NonogramMinigame(string header, string hint, NonogramPuzzle puzzle, Action<string> log)
    {
        this.puzzle = puzzle;
        this.log = log;
        this.controller = new PuzzleController(puzzle);
        this.input = new NonogramInput();
        this.previous = this.input.Sample();
        this.header = header;
        this.hint = hint;
        this.headerSize = Game1.dialogueFont.MeasureString(header);
        this.hintSize = Game1.smallFont.MeasureString(hint);

        // one white pixel, painted in every color the screen needs
        this.pixel = new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
        this.pixel.SetData(new[] { Color.White });

        this.view = new PuzzleView(puzzle, this.pixel);
        this.UpdateLayout();
    }

    /// <summary>Called every tick. Returning true ends the minigame.</summary>
    public bool tick(GameTime time)
    {
        InputSample now = this.input.Sample();
        InputSample before = this.previous;
        this.previous = now;

        if (now.Back && !before.Back)
            this.leaving = true;

        this.ReadMouseButtons(now, before);
        this.ReadMarkButtons(now, before);
        this.ReadDirections(now, before, time.ElapsedGameTime.TotalMilliseconds);
        this.FollowMouse();

        if (this.leaving && !this.leavingLogged)
        {
            // for the tests of the author: what the finish button would answer now
            this.leavingLogged = true;
            this.log($"[test] The puzzle check when leaving says: {this.puzzle.Check()}.");
        }

        return this.leaving;
    }

    /// <summary>The left mouse button marks "contains" and the right one marks "does not contain", on the cell under the mouse.</summary>
    private void ReadMouseButtons(InputSample now, InputSample before)
    {
        this.ReadMouseButton(now.MouseLeft, before.MouseLeft, CellState.Filled);
        this.ReadMouseButton(now.MouseRight, before.MouseRight, CellState.Crossed);
    }

    private void ReadMouseButton(bool down, bool wasDown, CellState mark)
    {
        if (down && !wasDown)
        {
            // NOT VERIFIED: that the mouse of the game is in the same coordinates as the grid (the highlight test showed it is)
            if (this.view.TryGetCellAt(Game1.getMouseX(), Game1.getMouseY(), out int x, out int y))
            {
                this.controller.MoveCursorTo(x, y);
                this.controller.BeginMark(mark);
                this.mouseMark = mark;
            }
        }
        else if (!down && wasDown && this.mouseMark == mark)
        {
            this.controller.EndMark(mark);
            this.mouseMark = CellState.Empty;
        }
    }

    /// <summary>The keyboard and the gamepad: the use tool key and X mark "contains", the action key and A mark "does not contain".</summary>
    private void ReadMarkButtons(InputSample now, InputSample before)
    {
        if (now.Contains && !before.Contains)
            this.controller.BeginMark(CellState.Filled);
        else if (!now.Contains && before.Contains && this.mouseMark != CellState.Filled)
            this.controller.EndMark(CellState.Filled);

        if (now.NotContains && !before.NotContains)
            this.controller.BeginMark(CellState.Crossed);
        else if (!now.NotContains && before.NotContains && this.mouseMark != CellState.Crossed)
            this.controller.EndMark(CellState.Crossed);
    }

    /// <summary>Moves one step when a direction is pressed, and repeats it while it is held.</summary>
    private void ReadDirections(InputSample now, InputSample before, double elapsedMs)
    {
        if (now.Up && !before.Up)
            this.StartMove(0, -1);
        else if (now.Down && !before.Down)
            this.StartMove(0, 1);
        else if (now.Left && !before.Left)
            this.StartMove(-1, 0);
        else if (now.Right && !before.Right)
            this.StartMove(1, 0);

        if (!this.repeating)
            return;

        bool stillHeld = this.repeatDy < 0 ? now.Up : this.repeatDy > 0 ? now.Down : this.repeatDx < 0 ? now.Left : now.Right;
        if (!stillHeld)
        {
            this.repeating = false;
            return;
        }

        this.repeatHeldMs += elapsedMs;
        while (this.repeatHeldMs >= this.repeatNextMs)
        {
            this.controller.MoveCursorBy(this.repeatDx, this.repeatDy);
            this.repeatNextMs += RepeatEveryMs;
        }
    }

    private void StartMove(int dx, int dy)
    {
        this.controller.MoveCursorBy(dx, dy);

        this.repeating = true;
        this.repeatDx = dx;
        this.repeatDy = dy;
        this.repeatHeldMs = 0;
        this.repeatNextMs = RepeatFirstMs;
    }

    /// <summary>The cursor goes to the cell under the mouse when the mouse moves.</summary>
    private void FollowMouse()
    {
        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        if (mouseX == this.lastMouseX && mouseY == this.lastMouseY)
            return;

        this.lastMouseX = mouseX;
        this.lastMouseY = mouseY;
        if (this.view.TryGetCellAt(mouseX, mouseY, out int x, out int y))
            this.controller.MoveCursorTo(x, y);
    }

    /// <summary>Only leaving is taken from the events of the game. Everything else is read from the real devices in <see cref="tick"/>.</summary>
    public void receiveKeyPress(Keys k)
    {
        if (k == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, k))
            this.leaving = true;
    }

    // the clicks and the keys of the game are not used: a gamepad button can come as a key or a click, so the real devices are read in tick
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

    public void draw(SpriteBatch b)
    {
        // a minigame owns its sprite batch
        b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);

        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;
        b.Draw(this.pixel, new Rectangle(0, 0, screen.Width, screen.Height), BackgroundColor);

        float headerX = (screen.Width - this.headerSize.X * this.headerScale) / 2f;
        b.DrawString(Game1.dialogueFont, this.header, new Vector2(headerX, Margin), HeaderColor, 0f, Vector2.Zero, this.headerScale, SpriteEffects.None, 0f);

        this.view.Draw(b, this.controller.CursorX, this.controller.CursorY);

        float hintX = (screen.Width - this.hintSize.X) / 2f;
        b.DrawString(Game1.smallFont, this.hint, new Vector2(hintX, screen.Height - this.hintSize.Y - Margin), HintColor);

        b.End();
    }

    public void changeScreenSize()
    {
        this.UpdateLayout();
    }

    /// <summary>Works out the sizes again. It runs when the game opens and when the window changes size, never while drawing.</summary>
    private void UpdateLayout()
    {
        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;

        this.headerScale = Math.Min(1f, screen.Width * 0.9f / this.headerSize.X);
        int top = (int)(this.headerSize.Y * this.headerScale) + 2 * Margin;
        int bottom = (int)this.hintSize.Y + 2 * Margin;
        this.view.Layout(screen.Width, screen.Height, top, bottom);
    }

    public void unload()
    {
        this.view.Dispose();
        this.pixel.Dispose();
    }

    public bool forceQuit()
    {
        this.leaving = true;
        return true;
    }

    public string minigameId() => "br93.JunimoNonogram";

    // the rest of the interface isn't used
    public bool overrideFreeMouseMovement() => false;

    public bool doMainGameUpdates() => false;

    public void leftClickHeld(int x, int y)
    {
    }

    public void receiveEventPoke(int data)
    {
    }
}
