using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using JunimoNonogram.Run;

namespace JunimoNonogram.Screen;

/// <summary>
/// The "Change keys" screen, drawn by the puzzle screen. One line for each of the four actions, with its key and its gamepad button; a line is chosen
/// (arrows, mouse), then the next key or gamepad button pressed is given to it. Esc cancels the waiting, and Esc or B go back. Like the keys screen of
/// Moonlit Confections, giving a key or button which another action has makes the two swap. It reads the keyboard and the gamepad itself, because while
/// the keys change the flags of <see cref="InputSample"/> (which follow them) can't be trusted. Texts and sizes are made when it opens or changes.
/// </summary>
internal sealed class KeysScreen
{
    private const int RowHeight = 52;
    private const int Margin = 12;
    private const int MaxWidth = 880;
    private const int ButtonGap = 24;
    private const int Rows = 4;
    private const int ResetItem = 4;
    private const int DoneItem = 5;
    private const int ItemCount = 6;
    private const long OpenGuardMs = 500;
    private const long ListenGuardMs = 350;

    private static readonly Color TextColor = new(240, 230, 210);
    private static readonly Color HeaderColor = new(214, 170, 90);
    private static readonly Color GoodColor = new(150, 230, 150);
    private static readonly Color WrongColor = new(245, 125, 112);
    private static readonly Color SelectedColor = new(54, 44, 92);
    private static readonly Color FocusColor = new(255, 214, 102);

    // every gamepad button which can be pressed, so a refused one can be told
    private static readonly Buttons[] PadButtons =
    {
        Buttons.A, Buttons.B, Buttons.X, Buttons.Y, Buttons.LeftShoulder, Buttons.RightShoulder, Buttons.LeftTrigger, Buttons.RightTrigger,
        Buttons.LeftStick, Buttons.RightStick, Buttons.Back, Buttons.Start, Buttons.DPadUp, Buttons.DPadDown, Buttons.DPadLeft, Buttons.DPadRight
    };

    private readonly KeyBindings bindings;
    private readonly KeysTexts texts;
    private readonly Texture2D pixel;
    private readonly UiButton resetButton;
    private readonly UiButton doneButton;
    private readonly string[] keyTexts = new string[Rows];
    private readonly string[] padTexts = new string[Rows];
    private readonly Vector2 titleSize;
    private readonly Vector2 helpSize;

    private int selected;
    private bool listening;
    private long lockedUntil;
    private string notice = string.Empty;
    private bool noticeBad;
    private Vector2 noticeSize;
    private KeyboardState previousKeys;
    private GamePadState previousPad;
    private int lastMouseX = int.MinValue;
    private int lastMouseY = int.MinValue;

    // the places, worked out in Layout
    private int left;
    private int width;
    private float titleScale = 1f;
    private float titleX;
    private string howText = string.Empty;
    private Vector2 howPosition;
    private float columnTitleY;
    private int rowsTop;
    private int nameX;
    private int keyX;
    private int padX;
    private float noticeY;
    private float helpX;
    private float helpY;

    public KeysScreen(KeyBindings bindings, KeysTexts texts, Texture2D pixel)
    {
        this.bindings = bindings;
        this.texts = texts;
        this.pixel = pixel;
        this.resetButton = new UiButton(texts.Reset);
        this.doneButton = new UiButton(texts.Done);
        this.titleSize = Game1.dialogueFont.MeasureString(texts.Title);
        this.helpSize = Game1.smallFont.MeasureString(texts.Help);
        this.RefreshTexts();
    }

    /// <summary>Starts the screen over: the first line is chosen, and what is held down at this moment does nothing for a short time.</summary>
    public void Open()
    {
        this.selected = 0;
        this.listening = false;
        this.lockedUntil = Environment.TickCount64 + OpenGuardMs;
        this.SetNotice(string.Empty, false);
        this.previousKeys = Game1.input.GetKeyboardState();
        this.previousPad = Game1.input.GetGamePadState();
        this.lastMouseX = int.MinValue;
        this.RefreshTexts();
    }

    /// <summary>Reads the keyboard, the gamepad and the mouse. Returns true when the player is done and the screen should close.</summary>
    public bool Update(InputSample now, InputSample before)
    {
        KeyboardState keys = Game1.input.GetKeyboardState();
        GamePadState pad = Game1.input.GetGamePadState();
        KeyboardState previousKeyboard = this.previousKeys;
        GamePadState previousGamepad = this.previousPad;
        this.previousKeys = keys;
        this.previousPad = pad;

        long tick = Environment.TickCount64;
        if (tick < this.lockedUntil)
            return false;

        if (this.listening)
        {
            this.ReadWaiting(keys, previousKeyboard, pad, previousGamepad, tick);
            return false;
        }

        if ((keys.IsKeyDown(Keys.Escape) && !previousKeyboard.IsKeyDown(Keys.Escape)) || (pad.IsButtonDown(Buttons.B) && !previousGamepad.IsButtonDown(Buttons.B)))
            return true;

        // the four lines are one under the other, and Reset and Done are side by side under them
        if (now.Up && !before.Up)
            this.selected = this.selected >= ResetItem ? Rows - 1 : this.selected == 0 ? ResetItem : this.selected - 1;
        else if (now.Down && !before.Down)
            this.selected = this.selected >= ResetItem ? 0 : this.selected == Rows - 1 ? ResetItem : this.selected + 1;
        else if (now.Left && !before.Left && this.selected == DoneItem)
            this.selected = ResetItem;
        else if (now.Right && !before.Right && this.selected == ResetItem)
            this.selected = DoneItem;

        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        if (mouseX != this.lastMouseX || mouseY != this.lastMouseY)
        {
            this.lastMouseX = mouseX;
            this.lastMouseY = mouseY;
            int over = this.ItemAt(mouseX, mouseY);
            if (over >= 0)
                this.selected = over;
        }

        bool activate = (keys.IsKeyDown(Keys.Enter) && !previousKeyboard.IsKeyDown(Keys.Enter)) || (pad.IsButtonDown(Buttons.A) && !previousGamepad.IsButtonDown(Buttons.A));
        if (now.MouseLeft && !before.MouseLeft)
        {
            int hit = this.ItemAt(mouseX, mouseY);
            if (hit >= 0)
            {
                this.selected = hit;
                activate = true;
            }
        }

        if (!activate)
            return false;

        if (this.selected < Rows)
        {
            this.listening = true;
            this.lockedUntil = tick + ListenGuardMs;
            this.SetNotice(string.Empty, false);
            Game1.playSound("smallSelect");
            return false;
        }

        if (this.selected == ResetItem)
        {
            this.bindings.Reset();
            this.RefreshTexts();
            this.SetNotice(this.texts.ResetDone, false);
            Game1.playSound("trashcan");
            return false;
        }

        return true;
    }

    /// <summary>Waiting for a key or a gamepad button for the chosen line. The list of the keys held is made only here, while the player is choosing.</summary>
    private void ReadWaiting(KeyboardState keys, KeyboardState previousKeyboard, GamePadState pad, GamePadState previousGamepad, long tick)
    {
        if (keys.IsKeyDown(Keys.Escape) && !previousKeyboard.IsKeyDown(Keys.Escape))
        {
            this.listening = false;
            return;
        }

        foreach (Keys key in keys.GetPressedKeys())
        {
            if (previousKeyboard.IsKeyDown(key))
                continue;

            if (this.bindings.IsKeyAllowed(key))
                this.Assigned(this.bindings.AssignKey((KeyAction)this.selected, key), key.ToString(), tick);
            else
                this.SetNotice(this.texts.KeyRefused, true);

            return;
        }

        foreach (Buttons button in PadButtons)
        {
            if (!pad.IsButtonDown(button) || previousGamepad.IsButtonDown(button))
                continue;

            if (KeyBindings.IsPadAllowed(button))
                this.Assigned(this.bindings.AssignPad((KeyAction)this.selected, button), KeyBindings.PadName(button), tick);
            else
                this.SetNotice(this.texts.PadRefused, true);

            return;
        }
    }

    private void Assigned(KeyAction? swappedWith, string input, long tick)
    {
        var action = (KeyAction)this.selected;
        this.listening = false;
        this.lockedUntil = tick + ListenGuardMs;
        this.RefreshTexts();
        this.SetNotice(
            swappedWith is null
                ? string.Format(this.texts.Assigned, this.texts.Actions[(int)action], input)
                : string.Format(this.texts.Swapped, this.texts.Actions[(int)action], this.texts.Actions[(int)swappedWith.Value]),
            false);
        Game1.playSound("coin");
    }

    private void RefreshTexts()
    {
        for (int i = 0; i < Rows; i++)
        {
            this.keyTexts[i] = this.bindings.KeysFor((KeyAction)i)[0].ToString();
            this.padTexts[i] = KeyBindings.PadName(this.bindings.PadFor((KeyAction)i));
        }
    }

    private void SetNotice(string text, bool bad)
    {
        this.notice = text;
        this.noticeBad = bad;
        this.noticeSize = text.Length == 0 ? Vector2.Zero : Game1.smallFont.MeasureString(text);
    }

    /// <summary>The line or button under a point: 0 to 3 the actions, 4 Reset, 5 Done, or -1.</summary>
    private int ItemAt(int x, int y)
    {
        if (x >= this.left && x < this.left + this.width && y >= this.rowsTop && y < this.rowsTop + Rows * RowHeight)
            return (y - this.rowsTop) / RowHeight;

        if (this.resetButton.Contains(x, y))
            return ResetItem;

        return this.doneButton.Contains(x, y) ? DoneItem : -1;
    }

    /// <summary>Works out the places again. It runs when the screen is made and when the window changes size.</summary>
    public void Layout(Viewport screen)
    {
        this.width = Math.Min(screen.Width - 2 * Margin, MaxWidth);
        this.left = (screen.Width - this.width) / 2;
        this.titleScale = Math.Min(1f, screen.Width * 0.9f / this.titleSize.X);
        this.titleX = (screen.Width - this.titleSize.X * this.titleScale) / 2f;

        float y = Margin + this.titleSize.Y * this.titleScale + 8f;
        this.howText = Game1.parseText(this.texts.How, Game1.smallFont, this.width);
        this.howPosition = new Vector2(this.left, y);
        y += Game1.smallFont.MeasureString(this.howText).Y + 14f;

        this.columnTitleY = y;
        y += Game1.smallFont.LineSpacing + 6f;
        this.rowsTop = (int)y;
        y += Rows * RowHeight + 14f;

        this.nameX = this.left + 16;
        this.keyX = this.left + (int)(this.width * 0.40f);
        this.padX = this.left + (int)(this.width * 0.72f);

        int buttonWidth = Math.Max(this.resetButton.NaturalWidth, this.doneButton.NaturalWidth);
        int buttonsX = (screen.Width - 2 * buttonWidth - ButtonGap) / 2;
        this.resetButton.Place(buttonsX, (int)y, buttonWidth);
        this.doneButton.Place(buttonsX + buttonWidth + ButtonGap, (int)y, buttonWidth);
        this.noticeY = y + UiButton.NaturalHeight + 12f;

        this.helpX = (screen.Width - this.helpSize.X) / 2f;
        this.helpY = screen.Height - this.helpSize.Y - Margin;
    }

    public void Draw(SpriteBatch b, Viewport screen)
    {
        b.DrawString(Game1.dialogueFont, this.texts.Title, new Vector2(this.titleX, Margin), HeaderColor, 0f, Vector2.Zero, this.titleScale, SpriteEffects.None, 0f);
        b.DrawString(Game1.smallFont, this.howText, this.howPosition, TextColor);
        b.DrawString(Game1.smallFont, this.texts.Keyboard, new Vector2(this.keyX, this.columnTitleY), HeaderColor);
        b.DrawString(Game1.smallFont, this.texts.Gamepad, new Vector2(this.padX, this.columnTitleY), HeaderColor);

        int textOffset = (RowHeight - 4 - Game1.smallFont.LineSpacing) / 2;
        for (int i = 0; i < Rows; i++)
        {
            int rowY = this.rowsTop + i * RowHeight;
            if (i == this.selected)
            {
                b.Draw(this.pixel, new Rectangle(this.left, rowY, this.width, RowHeight - 4), FocusColor);
                b.Draw(this.pixel, new Rectangle(this.left + 2, rowY + 2, this.width - 4, RowHeight - 8), SelectedColor);
            }

            b.DrawString(Game1.smallFont, this.texts.Actions[i], new Vector2(this.nameX, rowY + textOffset), TextColor);
            if (i == this.selected && this.listening)
            {
                b.DrawString(Game1.smallFont, this.texts.Listening, new Vector2(this.keyX, rowY + textOffset), GoodColor);
            }
            else
            {
                b.DrawString(Game1.smallFont, this.keyTexts[i], new Vector2(this.keyX, rowY + textOffset), TextColor);
                b.DrawString(Game1.smallFont, this.padTexts[i], new Vector2(this.padX, rowY + textOffset), TextColor);
            }
        }

        this.resetButton.Draw(b, this.pixel, true, this.selected == ResetItem);
        this.doneButton.Draw(b, this.pixel, true, this.selected == DoneItem);

        if (this.notice.Length > 0)
            b.DrawString(Game1.smallFont, this.notice, new Vector2((screen.Width - this.noticeSize.X) / 2f, this.noticeY), this.noticeBad ? WrongColor : GoodColor);

        b.DrawString(Game1.smallFont, this.texts.Help, new Vector2(this.helpX, this.helpY), TextColor);
    }
}
