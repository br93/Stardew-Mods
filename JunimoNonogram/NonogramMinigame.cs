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

    private float headerScale = 1f;
    private bool leaving;
    private bool backWasDown = true; // the button which opened the game may still be down

    public NonogramMinigame(string header, string hint, NonogramPuzzle puzzle)
    {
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
        // the B button of a gamepad leaves too, once per press
        bool backDown = Game1.input.GetGamePadState().IsButtonDown(Buttons.B);
        if (backDown && !this.backWasDown)
            this.leaving = true;
        this.backWasDown = backDown;

        return this.leaving;
    }

    public void receiveKeyPress(Keys k)
    {
        if (k == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, k))
            this.leaving = true;
    }

    public void draw(SpriteBatch b)
    {
        // a minigame owns its sprite batch
        b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);

        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;
        b.Draw(this.pixel, new Rectangle(0, 0, screen.Width, screen.Height), BackgroundColor);

        float headerX = (screen.Width - this.headerSize.X * this.headerScale) / 2f;
        b.DrawString(Game1.dialogueFont, this.header, new Vector2(headerX, Margin), HeaderColor, 0f, Vector2.Zero, this.headerScale, SpriteEffects.None, 0f);

        // NOT VERIFIED: that these mouse coordinates are the ones of the screen this minigame draws on
        this.view.Draw(b, Game1.getMouseX(), Game1.getMouseY());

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

    // the rest of the interface isn't used yet
    public bool overrideFreeMouseMovement() => false;

    public bool doMainGameUpdates() => false;

    public void receiveLeftClick(int x, int y, bool playSound = true)
    {
    }

    public void leftClickHeld(int x, int y)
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

    public void receiveKeyRelease(Keys k)
    {
    }

    public void receiveEventPoke(int data)
    {
    }
}
