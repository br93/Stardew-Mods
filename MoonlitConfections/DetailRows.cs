using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace MoonlitConfections;

/// <summary>The details of a recipe as rows which scroll inside an area, so a long recipe never goes past the window or over the buttons. A row shows only when it fits whole in the area. Used by the table menu and the recipe book.</summary>
public class DetailRows
{
    /// <summary>How many pixels one step of the wheel, of an arrow or of the stick scrolls.</summary>
    private const int Step = 44;

    /// <summary>The width reserved at the right of the text for the arrows.</summary>
    public const int ArrowStrip = 52;

    private readonly List<(int Height, Action<SpriteBatch, int> Draw)> Rows = new();
    private int Offset;
    private int AreaHeight;
    private Rectangle UpArrow;
    private Rectangle DownArrow;

    /// <summary>Start a new list of rows.</summary>
    public void Begin() => this.Rows.Clear();

    /// <summary>Go back to the top, for when another recipe is selected.</summary>
    public void Reset() => this.Offset = 0;

    /// <summary>Hide the arrows, for when nothing scrolls on the screen.</summary>
    public void Hide()
    {
        this.UpArrow = Rectangle.Empty;
        this.DownArrow = Rectangle.Empty;
    }

    /// <summary>Add a row.</summary>
    /// <param name="height">The height of the row.</param>
    /// <param name="draw">Draws the row, given the sprite batch and the y of its top.</param>
    public void Add(int height, Action<SpriteBatch, int> draw) => this.Rows.Add((height, draw));

    /// <summary>Add empty space.</summary>
    public void AddGap(int height) => this.Rows.Add((height, (_, _) => { }));

    /// <summary>Add a text already broken into lines, one row for each line.</summary>
    public void AddLines(string text, SpriteFont font, int x, Color color)
    {
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.TrimEnd('\r');
            this.Rows.Add((font.LineSpacing, (b, y) => Utility.drawTextWithShadow(b, line, font, new Vector2(x, y), color)));
        }
    }

    /// <summary>Draw the rows which fit in the area, and the arrows when some are out of it.</summary>
    /// <param name="areaTop">The y of the top of the area.</param>
    /// <param name="areaHeight">The height of the area.</param>
    /// <param name="arrowX">The x of the arrows.</param>
    public void Draw(SpriteBatch b, int areaTop, int areaHeight, int arrowX)
    {
        this.AreaHeight = areaHeight;
        int total = 0;
        foreach ((int height, _) in this.Rows)
            total += height;
        int max = Math.Max(0, total - areaHeight);
        this.Offset = Math.Clamp(this.Offset, 0, max);

        int top = 0;
        foreach ((int height, Action<SpriteBatch, int> draw) in this.Rows)
        {
            int y = top - this.Offset;
            if (y >= 0 && y + height <= areaHeight)
                draw(b, areaTop + y);
            top += height;
        }

        this.Hide();
        if (this.Offset > 0)
        {
            this.UpArrow = new Rectangle(arrowX, areaTop, 44, 48);
            b.Draw(Game1.mouseCursors, this.UpArrow, new Rectangle(421, 459, 11, 12), Color.White);
        }
        if (this.Offset < max)
        {
            this.DownArrow = new Rectangle(arrowX, areaTop + areaHeight - 48, 44, 48);
            b.Draw(Game1.mouseCursors, this.DownArrow, new Rectangle(421, 472, 11, 12), Color.White);
        }
    }

    /// <summary>Scroll by a step: positive goes up, negative goes down. The wheel and the stick use this.</summary>
    public void Scroll(int direction)
    {
        int before = this.Offset;
        this.Offset = Math.Max(0, this.Offset - Math.Sign(direction) * Step);
        // the end is clamped at the next draw
        if (this.Offset != before)
            Game1.playSound("shwip");
    }

    /// <summary>Handle a click on an arrow. Returns whether it was one.</summary>
    public bool Click(int x, int y)
    {
        if (this.UpArrow.Contains(x, y))
        {
            this.Scroll(1);
            return true;
        }
        if (this.DownArrow.Contains(x, y))
        {
            this.Scroll(-1);
            return true;
        }
        return false;
    }
}
