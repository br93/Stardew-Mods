using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Minigames;

namespace JunimoNonogram;

/// <summary>The test screen which opens in place of Junimo Kart. It only shows the mode and waits for the player to leave. The nonogram itself comes in the next steps.</summary>
internal sealed class NonogramMinigame : IMinigame
{
    private static readonly Color BackgroundColor = new(28, 22, 48);
    private static readonly Color TitleColor = new(214, 170, 90);
    private static readonly Color TextColor = new(240, 230, 210);

    // the texts and their sizes are made once, so drawing doesn't make anything new
    private readonly string Title;
    private readonly string ModeText;
    private readonly string HintText;
    private readonly Vector2 TitleSize;
    private readonly Vector2 ModeSize;
    private readonly Vector2 HintSize;

    private bool Leaving;
    private bool BackWasDown = true; // the button which opened the game may still be down

    public NonogramMinigame(string title, string modeText, string hintText)
    {
        this.Title = title;
        this.ModeText = modeText;
        this.HintText = hintText;
        this.TitleSize = Game1.dialogueFont.MeasureString(title);
        this.ModeSize = Game1.dialogueFont.MeasureString(modeText);
        this.HintSize = Game1.smallFont.MeasureString(hintText);
    }

    /// <summary>Called every tick. Returning true ends the minigame.</summary>
    public bool tick(GameTime time)
    {
        // the B button of a gamepad leaves too, once per press
        bool backDown = Game1.input.GetGamePadState().IsButtonDown(Buttons.B);
        if (backDown && !this.BackWasDown)
            this.Leaving = true;
        this.BackWasDown = backDown;

        return this.Leaving;
    }

    public void receiveKeyPress(Keys k)
    {
        if (k == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, k))
            this.Leaving = true;
    }

    public void draw(SpriteBatch b)
    {
        // a minigame owns its sprite batch
        b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);

        Viewport view = Game1.graphics.GraphicsDevice.Viewport;
        b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, view.Width, view.Height), BackgroundColor);

        float middle = view.Width / 2f;
        float top = view.Height / 2f - 90f;
        b.DrawString(Game1.dialogueFont, this.Title, new Vector2(middle - this.TitleSize.X / 2f, top), TitleColor);
        b.DrawString(Game1.dialogueFont, this.ModeText, new Vector2(middle - this.ModeSize.X / 2f, top + 70f), TextColor);
        b.DrawString(Game1.smallFont, this.HintText, new Vector2(middle - this.HintSize.X / 2f, top + 140f), TextColor);

        b.End();
    }

    public void unload()
    {
    }

    public bool forceQuit()
    {
        this.Leaving = true;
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

    public void changeScreenSize()
    {
    }

    public void receiveEventPoke(int data)
    {
    }
}
