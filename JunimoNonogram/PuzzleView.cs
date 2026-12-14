using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace JunimoNonogram;

/// <summary>
/// Draws a puzzle: the panel, the grid, the clues, the marks (icons of the game) and the highlight under the cursor. The size of the
/// cells is worked out when the layout changes (when it opens and when the window changes size), never while drawing.
/// Drawing makes no new object: the texts are made once, in the constructor.
/// </summary>
internal sealed class PuzzleView : IDisposable
{
    private const int MinCell = 8;
    private const int MaxCell = 56;
    private const int Margin = 24;
    private const int Padding = 16;

    private static readonly Color LineColor = new(92, 60, 34);
    private static readonly Color CellColor = new(214, 186, 138);
    private static readonly Color HoverLineColor = new(236, 212, 160);
    private static readonly Color HoverCellColor = new(255, 236, 180);
    private static readonly Color ClueColor = new(60, 40, 25);
    // the color the cells of the picture take when the puzzle is solved and the puzzle has no colors of its own (the test puzzles)
    private static readonly Color RevealColor = new(110, 190, 110);
    private static readonly Color FadedClueColor = ClueColor * 0.3f;

    // the marks are icons the game already has, read from its own textures when the screen opens:
    // "contains" is only the star of the Special Items & Powers tab (the tab around it is left out), taken from
    // Cursors_1_6, and "does not contain" is only the X of the menu close button (the button around it is left out),
    // taken from Cursors. NOT VERIFIED: the position of the star sprite comes from a modding wiki, and the 12 x 12
    // sprite of the X is the one the game uses for the close button
    private static readonly Rectangle StarSheetArea = new(216, 494, 16, 16);
    private static readonly Rectangle CrossSheetArea = new(337, 494, 12, 12);

    // how much of the free space of the cell each mark fills (the X is smaller, because its diagonals reach the corners)
    private const float StarFill = 0.9f;
    private const float CrossFill = 0.7f;

    private readonly NonogramPuzzle puzzle;
    private readonly Texture2D pixel;

    // the colors of the picture, one per cell, for the reveal (null: every cell takes one plain color)
    private readonly Color[]? revealColors;
    // where the thick lines are, made once
    private readonly int[] columnLines;
    private readonly int[] rowLines;
    private readonly int rowSlots;
    private readonly int columnSlots;

    // the numbers 0 to 25 as texts and their widths at scale 1, made once
    private readonly string[] numberText = new string[NonogramPuzzle.MaxSize + 1];
    private readonly float[] numberWidth = new float[NonogramPuzzle.MaxSize + 1];
    private readonly float lineHeight;

    // the star and the X alone, cut from the game's sprites once (null if they couldn't be found)
    private readonly Texture2D? starSymbol;
    private readonly int starWidth;
    private readonly int starHeight;
    private readonly Texture2D? crossSymbol;
    private readonly int crossWidth;
    private readonly int crossHeight;

    private int cell;
    private int lineThickness;
    private float textScale;
    private int originX;
    private int originY;
    private int gridX;
    private int gridY;
    private Rectangle panel;

    public PuzzleView(NonogramPuzzle puzzle, Texture2D pixel, Color[]? revealColors)
    {
        this.puzzle = puzzle;
        this.revealColors = revealColors;
        this.columnLines = GridGroups.Lines(puzzle.Width);
        this.rowLines = GridGroups.Lines(puzzle.Height);
        this.pixel = pixel;

        this.lineHeight = Game1.smallFont.LineSpacing;
        for (int i = 0; i < this.numberText.Length; i++)
        {
            this.numberText[i] = i.ToString();
            this.numberWidth[i] = Game1.smallFont.MeasureString(this.numberText[i]).X;
        }

        this.starSymbol = ExtractSymbol(Game1.mouseCursors_1_6, StarSheetArea, IsStarPixel, out this.starWidth, out this.starHeight);
        this.crossSymbol = ExtractSymbol(Game1.mouseCursors, CrossSheetArea, IsCrossPixel, out this.crossWidth, out this.crossHeight);

        // how many numbers the widest row and the tallest column need
        foreach (int[] clues in puzzle.RowClues)
            this.rowSlots = Math.Max(this.rowSlots, clues.Length);
        foreach (int[] clues in puzzle.ColumnClues)
            this.columnSlots = Math.Max(this.columnSlots, clues.Length);
    }

    /// <summary>Fits the puzzle in the window, in the space between the reserved top and bottom.</summary>
    public void Layout(int viewWidth, int viewHeight, int topReserved, int bottomReserved)
    {
        int unitsWide = this.rowSlots + this.puzzle.Width;
        int unitsHigh = this.columnSlots + this.puzzle.Height;

        int availableWidth = viewWidth - 2 * Margin - 2 * Padding;
        int availableHeight = viewHeight - topReserved - bottomReserved - 2 * Padding;

        int fit = Math.Min(availableWidth / unitsWide, availableHeight / unitsHigh);
        this.cell = Math.Max(MinCell, Math.Min(MaxCell, fit));
        this.lineThickness = Math.Max(2, this.cell / 8);
        this.textScale = Math.Min(1f, this.cell * 0.7f / this.lineHeight);

        int totalWidth = unitsWide * this.cell;
        int totalHeight = unitsHigh * this.cell;
        this.originX = (viewWidth - totalWidth) / 2;
        this.originY = topReserved + (viewHeight - topReserved - bottomReserved - totalHeight) / 2;
        this.gridX = this.originX + this.rowSlots * this.cell;
        this.gridY = this.originY + this.columnSlots * this.cell;
        this.panel = new Rectangle(this.originX - Padding, this.originY - Padding, totalWidth + 2 * Padding, totalHeight + 2 * Padding);
    }

    /// <summary>The cell under a point of the screen, if the point is on the grid.</summary>
    public bool TryGetCellAt(int screenX, int screenY, out int x, out int y)
    {
        x = (screenX - this.gridX) / this.cell;
        y = (screenY - this.gridY) / this.cell;
        return screenX >= this.gridX && screenY >= this.gridY && x < this.puzzle.Width && y < this.puzzle.Height;
    }

    /// <summary>Draws everything. The row and column of the cursor are highlighted (nothing is highlighted when showCursor is false, which is when the buttons are selected). The clues of the lines which are done are faded. When the puzzle is solved, reveal goes from 0 to 1: the marks fade out and the cells of the picture take its color.</summary>
    public void Draw(SpriteBatch b, int cursorX, int cursorY, bool showCursor, float reveal)
    {
        int cell = this.cell;
        int width = this.puzzle.Width;
        int height = this.puzzle.Height;
        Color markTint = Color.White * (1f - reveal);

        // NOT VERIFIED: this overload and the source rectangle of the standard menu box
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.panel.X, this.panel.Y, this.panel.Width, this.panel.Height, Color.White, 1f, false);

        // the grid lines are the background, and the cells are drawn inside them
        b.Draw(this.pixel, new Rectangle(this.gridX, this.gridY, width * cell + 1, height * cell + 1), LineColor);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool inRow = showCursor && y == cursorY;
                bool inColumn = showCursor && x == cursorX;
                Color color = inRow && inColumn ? HoverCellColor : inRow || inColumn ? HoverLineColor : CellColor;
                if (reveal > 0f)
                {
                    // with the colors of a sprite, every pixel of the sprite shows; without them, only the cells of the answer, in one color
                    if (this.revealColors is null)
                    {
                        if (this.puzzle.IsSolutionFilled(x, y))
                            color = Color.Lerp(color, RevealColor, reveal);
                    }
                    else if (this.revealColors[y * width + x].A > 0)
                    {
                        color = Color.Lerp(color, this.revealColors[y * width + x], reveal);
                    }
                }

                int left = this.gridX + x * cell + 1;
                int top = this.gridY + y * cell + 1;
                b.Draw(this.pixel, new Rectangle(left, top, cell - 1, cell - 1), color);

                CellState state = this.puzzle.GetCell(x, y);
                if (state == CellState.Filled)
                    this.DrawStar(b, left, top, markTint);
                else if (state == CellState.Crossed)
                    this.DrawCross(b, left, top, markTint);
            }
        }

        // a thicker line at the border and between the groups (see GridGroups)
        foreach (int x in this.columnLines)
            b.Draw(this.pixel, new Rectangle(this.gridX + x * cell - this.lineThickness / 2, this.gridY - this.lineThickness / 2, this.lineThickness, height * cell + this.lineThickness), LineColor);
        foreach (int y in this.rowLines)
            b.Draw(this.pixel, new Rectangle(this.gridX - this.lineThickness / 2, this.gridY + y * cell - this.lineThickness / 2, width * cell + this.lineThickness, this.lineThickness), LineColor);

        this.DrawClues(b);
    }

    private void DrawClues(SpriteBatch b)
    {
        float textHeight = this.lineHeight * this.textScale;

        // rows: the numbers touch the grid and go to the left
        for (int y = 0; y < this.puzzle.Height; y++)
        {
            int[] clues = this.puzzle.RowClues[y];
            bool[] done = this.puzzle.RowClueDone[y];
            float textY = this.gridY + y * this.cell + (this.cell - textHeight) / 2f;
            for (int j = 0; j < clues.Length; j++)
            {
                Color clueColor = done[j] ? FadedClueColor : ClueColor;
                int slot = this.rowSlots - clues.Length + j;
                float textX = this.originX + slot * this.cell + (this.cell - this.numberWidth[clues[j]] * this.textScale) / 2f;
                b.DrawString(Game1.smallFont, this.numberText[clues[j]], new Vector2((float)Math.Round(textX), (float)Math.Round(textY)), clueColor, 0f, Vector2.Zero, this.textScale, SpriteEffects.None, 0f);
            }
        }

        // columns: the numbers touch the grid and go up
        for (int x = 0; x < this.puzzle.Width; x++)
        {
            int[] clues = this.puzzle.ColumnClues[x];
            bool[] done = this.puzzle.ColumnClueDone[x];
            for (int j = 0; j < clues.Length; j++)
            {
                Color clueColor = done[j] ? FadedClueColor : ClueColor;
                int slot = this.columnSlots - clues.Length + j;
                float textX = this.gridX + x * this.cell + (this.cell - this.numberWidth[clues[j]] * this.textScale) / 2f;
                float textY = this.originY + slot * this.cell + (this.cell - textHeight) / 2f;
                b.DrawString(Game1.smallFont, this.numberText[clues[j]], new Vector2((float)Math.Round(textX), (float)Math.Round(textY)), clueColor, 0f, Vector2.Zero, this.textScale, SpriteEffects.None, 0f);
            }
        }
    }

    /// <summary>The star ("contains"), centered in the cell whose top left corner is given.</summary>
    private void DrawStar(SpriteBatch b, int left, int top, Color tint)
    {
        this.DrawSymbol(b, left, top, this.starSymbol, this.starWidth, this.starHeight, StarFill, Game1.mouseCursors_1_6, StarSheetArea, tint);
    }

    /// <summary>The X ("does not contain"), centered in the cell whose top left corner is given.</summary>
    private void DrawCross(SpriteBatch b, int left, int top, Color tint)
    {
        this.DrawSymbol(b, left, top, this.crossSymbol, this.crossWidth, this.crossHeight, CrossFill, Game1.mouseCursors, CrossSheetArea, tint);
    }

    private void DrawSymbol(SpriteBatch b, int left, int top, Texture2D? symbol, int symbolWidth, int symbolHeight, float fill, Texture2D fallbackSheet, Rectangle fallbackArea, Color tint)
    {
        int free = this.cell - 1;
        if (symbol is null)
        {
            // the symbol couldn't be cut out, so the whole sprite is drawn
            int inset = Math.Max(1, this.cell / 10);
            b.Draw(fallbackSheet, new Rectangle(left + inset, top + inset, free - 2 * inset, free - 2 * inset), fallbackArea, tint);
            return;
        }

        float scale = free * fill / Math.Max(symbolWidth, symbolHeight);
        int width = Math.Max(1, (int)(symbolWidth * scale));
        int height = Math.Max(1, (int)(symbolHeight * scale));
        b.Draw(symbol, new Rectangle(left + (free - width) / 2, top + (free - height) / 2, width, height), tint);
    }

    /// <summary>
    /// Cuts the symbol out of a sprite: the pixels which pass the test are kept and everything else becomes
    /// transparent, then the picture is trimmed to the symbol. It reads the game's texture, so nothing of the game's art
    /// is stored in the mod. Returns null if no pixel passes the test.
    /// </summary>
    private static Texture2D? ExtractSymbol(Texture2D sheet, Rectangle area, Func<Color, bool> isSymbol, out int width, out int height)
    {
        width = 0;
        height = 0;

        var data = new Color[area.Width * area.Height];
        sheet.GetData(0, area, data, 0, data.Length);

        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = 0; y < area.Height; y++)
        {
            for (int x = 0; x < area.Width; x++)
            {
                if (!isSymbol(data[y * area.Width + x]))
                    continue;

                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }

        if (maxX < 0)
            return null;

        width = maxX - minX + 1;
        height = maxY - minY + 1;
        var symbol = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color pixel = data[(minY + y) * area.Width + minX + x];
                symbol[y * width + x] = isSymbol(pixel) ? pixel : Color.Transparent;
            }
        }

        var texture = new Texture2D(sheet.GraphicsDevice, width, height);
        texture.SetData(symbol);
        return texture;
    }

    /// <summary>The purple of the star: bluer than green. The tab around it is yellow and orange.</summary>
    private static bool IsStarPixel(Color c)
    {
        return c.A > 0 && c.B > c.G + 20;
    }

    /// <summary>
    /// The strong red of the X, which is much redder than green. The lighter shading inside and around the strokes is
    /// left out on purpose, because it made the X look blurred and swollen. The button around it is beige, yellow and brown.
    /// </summary>
    private static bool IsCrossPixel(Color c)
    {
        return c.A > 0 && c.R > c.G + 120;
    }

    public void Dispose()
    {
        this.starSymbol?.Dispose();
        this.crossSymbol?.Dispose();
    }
}
