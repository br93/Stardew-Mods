using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;

namespace JunimoNonogram;

/// <summary>
/// The screen which opens in place of Junimo Kart: the puzzle, the Finish and Restart buttons, and the question which
/// comes before leaving. The input is read from the real devices each tick (see <see cref="NonogramInput"/>).
/// </summary>
internal sealed class NonogramMinigame : IMinigame
{
    private static readonly Color BackgroundColor = new(28, 22, 48);
    private static readonly Color HeaderColor = new(214, 170, 90);
    private static readonly Color HintColor = new(240, 230, 210);
    private static readonly Color WrongColor = new(245, 125, 112);
    private static readonly Color SolvedColor = new(150, 230, 150);
    private static readonly Color QuestionColor = new(60, 40, 25);

    private const int Margin = 12;
    private const int ButtonGap = 24;
    private const int DialogPadding = 32;

    /// <summary>What the cursor is on: the grid, or one of the two buttons under it.</summary>
    private enum Focus
    {
        Grid,
        Finish,
        Restart
    }

    // the texts and their sizes are made once, so drawing doesn't make anything new
    private readonly string header;
    private readonly GameTexts texts;
    private readonly Vector2 headerSize;
    private readonly Vector2 hintSize;
    private readonly Vector2 questionSize;
    private readonly Texture2D pixel;
    private readonly PuzzleView view;
    private readonly PuzzleController controller;
    private readonly NonogramPuzzle puzzle;
    private readonly Action<string> log;
    private readonly string puzzleName;
    private readonly NonogramInput input;
    private readonly MinigameMusic music = new();

    private readonly UiButton finishButton;
    private readonly UiButton continueButton;
    private readonly UiButton restartButton;
    private readonly UiButton stayButton;
    private readonly UiButton leaveButton;

    private float headerScale = 1f;
    private int messageY;
    private Rectangle dialog;
    private Vector2 questionPosition;

    private bool leaving;
    private bool leavingLogged;

    // the question "leave?" is open, and which of its two buttons is selected
    private bool confirming;
    private bool confirmLeaveSelected;

    private Focus focus = Focus.Grid;

    // the puzzle was solved: the marks are locked, the picture shows (reveal goes from 0 to 1) and Finish becomes Continue
    private const double RevealMs = 500;
    private bool solved;
    private float reveal;

    // the answer of the finish button, until a cell changes (null when there is none)
    private string? message;
    private Vector2 messageSize;
    private bool messageGood;
    private int messageVersion;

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

    public NonogramMinigame(string header, GameTexts texts, NonogramPuzzle puzzle, string puzzleName, Action<string> log, Color[]? colors = null)
    {
        this.puzzle = puzzle;
        this.puzzleName = puzzleName;
        this.log = log;
        this.controller = new PuzzleController(puzzle);
        this.input = new NonogramInput();
        this.previous = this.input.Sample();
        this.header = header;
        this.texts = texts;
        this.headerSize = Game1.dialogueFont.MeasureString(header);
        this.hintSize = Game1.smallFont.MeasureString(texts.Hint);
        this.questionSize = Game1.smallFont.MeasureString(texts.LeaveQuestion);

        this.finishButton = new UiButton(texts.Finish);
        this.continueButton = new UiButton(texts.Continue);
        this.restartButton = new UiButton(texts.Restart);
        this.stayButton = new UiButton(texts.LeaveNo);
        this.leaveButton = new UiButton(texts.LeaveYes);

        // one white pixel, painted in every color the screen needs
        this.pixel = new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
        this.pixel.SetData(new[] { Color.White });

        this.view = new PuzzleView(puzzle, this.pixel, colors);
        this.UpdateLayout();
        this.music.Start(log);
    }

    /// <summary>Called every tick. Returning true ends the minigame.</summary>
    public bool tick(GameTime time)
    {
        InputSample now = this.input.Sample();
        InputSample before = this.previous;
        this.previous = now;

        if (now.Leave && !before.Leave)
            this.ToggleLeaveQuestion();
        else if (this.confirming)
            this.ReadLeaveQuestion(now, before);
        else
            this.ReadPlaying(now, before, time.ElapsedGameTime.TotalMilliseconds);

        if (this.solved && this.reveal < 1f)
            this.reveal = (float)Math.Min(1.0, this.reveal + time.ElapsedGameTime.TotalMilliseconds / RevealMs);

        // the answer of the finish button goes away as soon as a cell changes
        if (this.message is not null && this.puzzle.Version != this.messageVersion)
            this.message = null;

        if (this.leaving && !this.leavingLogged)
        {
            // for the tests of the author: what the finish button would answer now
            this.leavingLogged = true;
            this.log($"[test] The puzzle check when leaving says: {this.puzzle.Check()}.");
        }

        return this.leaving;
    }

    private void ReadPlaying(InputSample now, InputSample before, double elapsedMs)
    {
        this.ReadMouseButton(now.MouseLeft, before.MouseLeft, CellState.Filled);
        this.ReadMouseButton(now.MouseRight, before.MouseRight, CellState.Crossed);
        this.ReadMarkButtons(now, before);

        // Enter and Y: the button which is selected, or Finish when the grid is selected
        if (now.Finish && !before.Finish)
        {
            if (this.focus == Focus.Restart)
                this.Restart();
            else
                this.Finish();
        }

        this.ReadDirections(now, before, elapsedMs);
        this.FollowMouse();
    }

    /// <summary>The left mouse button marks "contains" and the right one marks "does not contain", on the cell under the mouse. A click on a button presses it.</summary>
    private void ReadMouseButton(bool down, bool wasDown, CellState mark)
    {
        if (down && !wasDown)
        {
            int mouseX = Game1.getMouseX();
            int mouseY = Game1.getMouseY();
            if (this.finishButton.Contains(mouseX, mouseY))
            {
                if (mark == CellState.Filled)
                    this.Finish();
            }
            else if (this.restartButton.Contains(mouseX, mouseY))
            {
                if (mark == CellState.Filled)
                    this.Restart();
            }
            else if (!this.solved && this.view.TryGetCellAt(mouseX, mouseY, out int x, out int y))
            {
                this.focus = Focus.Grid;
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

    /// <summary>The keyboard and the gamepad: the use tool key and X mark "contains", the action key and A mark "does not contain". On a button, they press it.</summary>
    private void ReadMarkButtons(InputSample now, InputSample before)
    {
        bool containsPressed = now.Contains && !before.Contains;
        bool notContainsPressed = now.NotContains && !before.NotContains;

        if (this.focus != Focus.Grid)
        {
            if (containsPressed || notContainsPressed)
            {
                if (this.focus == Focus.Finish)
                    this.Finish();
                else
                    this.Restart();
            }

            return;
        }

        if (this.solved)
            return;

        if (containsPressed)
            this.controller.BeginMark(CellState.Filled);
        else if (!now.Contains && before.Contains && this.mouseMark != CellState.Filled)
            this.controller.EndMark(CellState.Filled);

        if (notContainsPressed)
            this.controller.BeginMark(CellState.Crossed);
        else if (!now.NotContains && before.NotContains && this.mouseMark != CellState.Crossed)
            this.controller.EndMark(CellState.Crossed);
    }

    /// <summary>Moves one step when a direction is pressed, and repeats it while it is held (on the grid only).</summary>
    private void ReadDirections(InputSample now, InputSample before, double elapsedMs)
    {
        if (now.Up && !before.Up)
            this.OnDirection(0, -1);
        else if (now.Down && !before.Down)
            this.OnDirection(0, 1);
        else if (now.Left && !before.Left)
            this.OnDirection(-1, 0);
        else if (now.Right && !before.Right)
            this.OnDirection(1, 0);

        if (!this.repeating)
            return;

        bool stillHeld = this.repeatDy < 0 ? now.Up : this.repeatDy > 0 ? now.Down : this.repeatDx < 0 ? now.Left : now.Right;
        if (!stillHeld || this.focus != Focus.Grid)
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

    private void OnDirection(int dx, int dy)
    {
        if (this.focus != Focus.Grid)
        {
            // on the buttons: up goes back to the grid, left and right change button
            this.repeating = false;
            if (dy < 0)
                this.focus = Focus.Grid;
            else if (dx < 0)
                this.focus = Focus.Finish;
            else if (dx > 0)
                this.focus = Focus.Restart;

            return;
        }

        bool moved = this.controller.MoveCursorBy(dx, dy);
        if (!moved && dy > 0 && this.controller.CursorY == this.puzzle.Height - 1)
        {
            // down from the last row goes to the buttons, and stops any painting
            this.controller.EndMark(CellState.Filled);
            this.controller.EndMark(CellState.Crossed);
            this.focus = Focus.Finish;
            this.repeating = false;
            return;
        }

        this.repeating = true;
        this.repeatDx = dx;
        this.repeatDy = dy;
        this.repeatHeldMs = 0;
        this.repeatNextMs = RepeatFirstMs;
    }

    /// <summary>The selection goes to what is under the mouse when the mouse moves.</summary>
    private void FollowMouse()
    {
        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        if (mouseX == this.lastMouseX && mouseY == this.lastMouseY)
            return;

        this.lastMouseX = mouseX;
        this.lastMouseY = mouseY;
        if (this.finishButton.Contains(mouseX, mouseY))
        {
            this.focus = Focus.Finish;
        }
        else if (this.restartButton.Contains(mouseX, mouseY))
        {
            this.focus = Focus.Restart;
        }
        else if (this.view.TryGetCellAt(mouseX, mouseY, out int x, out int y))
        {
            this.focus = Focus.Grid;
            this.controller.MoveCursorTo(x, y);
        }
    }

    /// <summary>The answer to the finish button. It does nothing while a cell is empty (the button is dimmed then).</summary>
    private void Finish()
    {
        if (this.solved)
        {
            // Continue: for now it only leaves (the next puzzle comes with the modes, step 6)
            this.log("[test] Continue pressed.");
            this.leaving = true;
            return;
        }

        if (this.puzzle.EmptyCount > 0)
            return;

        // the end of the marking painting, if a mark button is still held
        this.controller.EndMark(CellState.Filled);
        this.controller.EndMark(CellState.Crossed);

        CheckResult result = this.puzzle.Check();
        if (result == CheckResult.Correct)
        {
            this.solved = true;
            this.reveal = 0f;
            this.ShowMessage($"{this.texts.Solved} - {this.puzzleName}", true);
            this.log("[test] Finish pressed: the puzzle is Correct.");
        }
        else
        {
            this.ShowMessage(this.texts.Wrong, false);
            this.log("[test] Finish pressed: the puzzle is Wrong.");
        }
    }

    private void ShowMessage(string text, bool good)
    {
        this.message = text;
        this.messageSize = Game1.smallFont.MeasureString(text);
        this.messageGood = good;
        this.messageVersion = this.puzzle.Version;
    }

    /// <summary>Clears all the marks.</summary>
    private void Restart()
    {
        this.controller.EndMark(CellState.Filled);
        this.controller.EndMark(CellState.Crossed);
        this.puzzle.Reset();
        this.message = null;
        this.solved = false;
        this.reveal = 0f;
    }

    private void ToggleLeaveQuestion()
    {
        this.confirming = !this.confirming;
        if (!this.confirming)
            return;

        // opening it stops everything which was going on, and the safe answer is the one selected
        this.controller.EndMark(CellState.Filled);
        this.controller.EndMark(CellState.Crossed);
        this.repeating = false;
        this.confirmLeaveSelected = false;
    }

    /// <summary>The question before leaving: left and right choose, a mark button, Enter, Y or a click answers, Esc or B closes it.</summary>
    private void ReadLeaveQuestion(InputSample now, InputSample before)
    {
        if (now.Left && !before.Left)
            this.confirmLeaveSelected = false;
        else if (now.Right && !before.Right)
            this.confirmLeaveSelected = true;

        bool answered = (now.Finish && !before.Finish) || (now.Contains && !before.Contains) || (now.NotContains && !before.NotContains);

        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        if (mouseX != this.lastMouseX || mouseY != this.lastMouseY)
        {
            this.lastMouseX = mouseX;
            this.lastMouseY = mouseY;
            if (this.stayButton.Contains(mouseX, mouseY))
                this.confirmLeaveSelected = false;
            else if (this.leaveButton.Contains(mouseX, mouseY))
                this.confirmLeaveSelected = true;
        }

        if (now.MouseLeft && !before.MouseLeft)
        {
            if (this.stayButton.Contains(mouseX, mouseY))
            {
                this.confirmLeaveSelected = false;
                answered = true;
            }
            else if (this.leaveButton.Contains(mouseX, mouseY))
            {
                this.confirmLeaveSelected = true;
                answered = true;
            }
        }

        if (!answered)
            return;

        if (this.confirmLeaveSelected)
            this.leaving = true;
        else
            this.confirming = false;
    }

    // the events of the keys and the clicks of the game are not used: a gamepad button can come as a key or a click,
    // so the real devices are read in tick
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

    public void draw(SpriteBatch b)
    {
        // a minigame owns its sprite batch
        b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);

        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;
        b.Draw(this.pixel, new Rectangle(0, 0, screen.Width, screen.Height), BackgroundColor);

        float headerX = (screen.Width - this.headerSize.X * this.headerScale) / 2f;
        b.DrawString(Game1.dialogueFont, this.header, new Vector2(headerX, Margin), HeaderColor, 0f, Vector2.Zero, this.headerScale, SpriteEffects.None, 0f);

        bool onGrid = (this.focus == Focus.Grid || this.confirming) && !this.solved;
        this.view.Draw(b, this.controller.CursorX, this.controller.CursorY, onGrid, this.reveal);

        if (this.message is not null)
        {
            float scale = Math.Min(1f, screen.Width * 0.95f / this.messageSize.X);
            float messageX = (screen.Width - this.messageSize.X * scale) / 2f;
            b.DrawString(Game1.smallFont, this.message, new Vector2(messageX, this.messageY), this.messageGood ? SolvedColor : WrongColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        bool buttonsActive = !this.confirming;
        UiButton mainButton = this.solved ? this.continueButton : this.finishButton;
        mainButton.Draw(b, this.pixel, this.solved || this.puzzle.EmptyCount == 0, buttonsActive && this.focus == Focus.Finish);
        this.restartButton.Draw(b, this.pixel, true, buttonsActive && this.focus == Focus.Restart);

        float hintX = (screen.Width - this.hintSize.X) / 2f;
        b.DrawString(Game1.smallFont, this.texts.Hint, new Vector2(hintX, screen.Height - this.hintSize.Y - Margin), HintColor);

        if (this.confirming)
        {
            b.Draw(this.pixel, new Rectangle(0, 0, screen.Width, screen.Height), Color.Black * 0.6f);
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.dialog.X, this.dialog.Y, this.dialog.Width, this.dialog.Height, Color.White, 1f, false);
            b.DrawString(Game1.smallFont, this.texts.LeaveQuestion, this.questionPosition, QuestionColor);
            this.stayButton.Draw(b, this.pixel, true, !this.confirmLeaveSelected);
            this.leaveButton.Draw(b, this.pixel, true, this.confirmLeaveSelected);
        }

        b.End();
    }

    public void changeScreenSize()
    {
        this.UpdateLayout();
    }

    /// <summary>Works out the sizes and the places again. It runs when the game opens and when the window changes size, never while drawing.</summary>
    private void UpdateLayout()
    {
        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;

        this.headerScale = Math.Min(1f, screen.Width * 0.9f / this.headerSize.X);
        int top = (int)(this.headerSize.Y * this.headerScale) + 2 * Margin;

        // from the bottom up: the hint, the two buttons, the line of the message
        int hintY = screen.Height - (int)this.hintSize.Y - Margin;
        int buttonsY = hintY - Margin - UiButton.NaturalHeight;
        this.messageY = buttonsY - Game1.smallFont.LineSpacing - 4;
        int bottom = screen.Height - this.messageY + 4;
        this.view.Layout(screen.Width, screen.Height, top, bottom);

        int buttonWidth = Math.Max(Math.Max(this.finishButton.NaturalWidth, this.continueButton.NaturalWidth), this.restartButton.NaturalWidth);
        int rowX = (screen.Width - 2 * buttonWidth - ButtonGap) / 2;
        this.finishButton.Place(rowX, buttonsY, buttonWidth);
        this.continueButton.Place(rowX, buttonsY, buttonWidth);
        this.restartButton.Place(rowX + buttonWidth + ButtonGap, buttonsY, buttonWidth);

        // the question before leaving, in the middle of the screen
        int answerWidth = Math.Max(this.stayButton.NaturalWidth, this.leaveButton.NaturalWidth);
        int contentWidth = Math.Max((int)this.questionSize.X, 2 * answerWidth + ButtonGap);
        int dialogWidth = contentWidth + 2 * DialogPadding;
        int dialogHeight = (int)this.questionSize.Y + UiButton.NaturalHeight + 3 * DialogPadding / 2 + DialogPadding;
        this.dialog = new Rectangle((screen.Width - dialogWidth) / 2, (screen.Height - dialogHeight) / 2, dialogWidth, dialogHeight);
        this.questionPosition = new Vector2((float)Math.Round(this.dialog.X + (dialogWidth - this.questionSize.X) / 2f), this.dialog.Y + DialogPadding);
        int answersY = this.dialog.Bottom - DialogPadding - UiButton.NaturalHeight;
        int answersX = this.dialog.X + (dialogWidth - 2 * answerWidth - ButtonGap) / 2;
        this.stayButton.Place(answersX, answersY, answerWidth);
        this.leaveButton.Place(answersX + answerWidth + ButtonGap, answersY, answerWidth);
    }

    public void unload()
    {
        this.music.Stop(this.log);
        this.view.Dispose();
        this.pixel.Dispose();
    }

    public bool forceQuit()
    {
        this.music.Stop(this.log);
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
