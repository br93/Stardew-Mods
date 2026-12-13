using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace JunimoNonogram;

/// <summary>A button of the puzzle screen. The text is measured once, and drawing makes nothing new.</summary>
internal sealed class UiButton
{
    private const int PaddingX = 28;
    private const int PaddingY = 12;
    private const int OutlineThickness = 3;

    private static readonly Color TextColor = new(60, 40, 25);
    private static readonly Color DisabledTextColor = new(140, 120, 100);
    private static readonly Color FocusColor = new(255, 214, 102);

    private readonly string text;
    private readonly Vector2 textSize;

    public Rectangle Bounds { get; private set; }

    public UiButton(string text)
    {
        this.text = text;
        this.textSize = Game1.smallFont.MeasureString(text);
    }

    public int NaturalWidth => (int)this.textSize.X + 2 * PaddingX;

    public static int NaturalHeight => Game1.smallFont.LineSpacing + 2 * PaddingY;

    public void Place(int x, int y, int width)
    {
        this.Bounds = new Rectangle(x, y, width, NaturalHeight);
    }

    public bool Contains(int x, int y) => this.Bounds.Contains(x, y);

    public void Draw(SpriteBatch b, Texture2D pixel, bool enabled, bool focused)
    {
        Rectangle area = this.Bounds;
        if (focused)
            b.Draw(pixel, new Rectangle(area.X - OutlineThickness, area.Y - OutlineThickness, area.Width + 2 * OutlineThickness, area.Height + 2 * OutlineThickness), FocusColor);

        // NOT VERIFIED: this overload and the source rectangle of the standard menu box (the same ones the puzzle panel uses)
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), area.X, area.Y, area.Width, area.Height, enabled ? Color.White : Color.Gray * 0.7f, 1f, false);

        float textX = area.X + (area.Width - this.textSize.X) / 2f;
        float textY = area.Y + (area.Height - this.textSize.Y) / 2f;
        b.DrawString(Game1.smallFont, this.text, new Vector2((float)System.Math.Round(textX), (float)System.Math.Round(textY)), enabled ? TextColor : DisabledTextColor);
    }
}
