using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace MoonlitConfections;

/// <summary>A gentle ghost of the Mines. It floats in one place, doesn't attack, and when the player touches it, it bows,
/// leaves one material and fades into sparkles. It isn't a game character: the mod only draws it and watches the player.</summary>
public class GentleGhost
{
    private enum Stage { Floating, Bowing, Fading }

    /// <summary>The sprite frames in <c>assets/ghost.png</c>: 0 and 1 float, 2 bows, 3 to 5 fade.</summary>
    private const int FloatFrames = 2;
    private const int BowFrame = 2;
    private const int FirstFadeFrame = 3;
    private const int FadeFrames = 3;

    private const int BowTicks = 24;
    private const int TicksPerFadeFrame = 18;

    /// <summary>The sprite is 16 pixels, drawn at the game's zoom, so it covers one tile.</summary>
    private const int SpriteSize = 16;

    private Stage CurrentStage = Stage.Floating;
    private int StageStartTick;

    /// <summary>The place where the ghost is. It only exists there.</summary>
    public GameLocation Location { get; }

    /// <summary>The area of the Mines it is the ghost of the day of (0, 1 or 2), or null for a ghost made by the test command.</summary>
    public int? Area { get; }

    /// <summary>The qualified item ID of the material it leaves.</summary>
    public string MaterialQualifiedId { get; }

    /// <summary>The top left corner of the ghost in the world, in pixels, when it isn't bobbing.</summary>
    public Vector2 Position { get; }

    /// <summary>Whether the ghost already left its material and finished fading.</summary>
    public bool Finished => this.CurrentStage == Stage.Fading && Game1.ticks - this.StageStartTick >= FadeFrames * TicksPerFadeFrame;

    /// <summary>Whether the ghost can still be touched: it left nothing yet.</summary>
    public bool CanBeTouched => this.CurrentStage == Stage.Floating;

    /// <param name="location">The place where the ghost floats.</param>
    /// <param name="tile">The tile where it floats.</param>
    /// <param name="materialQualifiedId">The material it leaves.</param>
    /// <param name="area">The area of the Mines it is the ghost of the day of, or null.</param>
    public GentleGhost(GameLocation location, Vector2 tile, string materialQualifiedId, int? area = null)
    {
        this.Area = area;
        this.Location = location;
        this.Position = tile * Game1.tileSize;
        this.MaterialQualifiedId = materialQualifiedId;
    }

    /// <summary>The area of the ghost in the world, for touching it with the cursor.</summary>
    public Rectangle Bounds => new((int)this.Position.X, (int)this.Position.Y, Game1.tileSize, Game1.tileSize);

    /// <summary>Start the bow. The caller gives the material at the same moment.</summary>
    public void Touch()
    {
        if (!this.CanBeTouched)
            return;

        this.CurrentStage = Stage.Bowing;
        this.StageStartTick = Game1.ticks;
    }

    /// <summary>Move from the bow to the fade when the bow ends.</summary>
    public void Update()
    {
        if (this.CurrentStage == Stage.Bowing && Game1.ticks - this.StageStartTick >= BowTicks)
        {
            this.CurrentStage = Stage.Fading;
            this.StageStartTick = Game1.ticks;
        }
    }

    /// <summary>Draw the ghost over the world.</summary>
    /// <param name="batch">The sprite batch of the world.</param>
    /// <param name="texture">The strip of frames.</param>
    public void Draw(SpriteBatch batch, Texture2D texture)
    {
        int frame;
        float bob = 0;
        switch (this.CurrentStage)
        {
            case Stage.Floating:
                frame = Game1.ticks / 30 % FloatFrames;
                bob = (float)Math.Sin(Game1.ticks * 0.07) * 4f;
                break;

            case Stage.Bowing:
                frame = BowFrame;
                break;

            default:
                frame = FirstFadeFrame + Math.Min(FadeFrames - 1, (Game1.ticks - this.StageStartTick) / TicksPerFadeFrame);
                break;
        }

        Vector2 screen = Game1.GlobalToLocal(Game1.viewport, this.Position + new Vector2(0, bob));
        batch.Draw(
            texture,
            screen,
            new Rectangle(frame * SpriteSize, 0, SpriteSize, SpriteSize),
            Color.White,
            0f,
            Vector2.Zero,
            Game1.pixelZoom,
            SpriteEffects.None,
            1f);
    }
}
