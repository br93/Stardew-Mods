using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Menus;

namespace MoonlitConfections;

/// <summary>One ingredient of a chocolate. Any of the listed items counts (for example, any kind of milk).</summary>
/// <param name="QualifiedItemIds">The qualified item IDs which are accepted.</param>
/// <param name="Count">How many are needed.</param>
/// <param name="DisplayName">The name to show, or null to use the name of the first item.</param>
public record ChocolateIngredient(string[] QualifiedItemIds, int Count, string? DisplayName = null);

/// <summary>One slot of the chocolate menu. A slot with no item is the "?" silhouette of a recipe not discovered yet.</summary>
/// <param name="QualifiedItemId">The qualified item ID of the chocolate, or null for a silhouette.</param>
/// <param name="Tier">The tier of the recipe, from 1 to 4.</param>
/// <param name="Ingredients">The ingredients of the chocolate.</param>
/// <param name="Effect">The effect and energy text of the chocolate.</param>
public record ChocolateEntry(string? QualifiedItemId, int Tier, ChocolateIngredient[] Ingredients, string Effect);

/// <summary>The menu of the Chocolatier Table: a grid of chocolate icons and a panel with the details of the selected one.</summary>
public class ChocolatierMenu : IClickableMenu
{
    private const int Columns = 4;
    private const int SlotSize = 72;
    private const int SlotGap = 8;
    private const int TierLabelHeight = 26;
    private const int TierGap = 10;
    private const int GridOffsetY = 100;
    private const int FirstSlotId = 1000;

    private readonly ITranslationHelper Translation;
    private readonly ChocolateEntry[] Entries;
    private readonly Item?[] EntryIcons;
    private readonly Item?[][] IngredientIcons;

    /// <summary>The clickable slots of the grid. Public so the game finds them for gamepad navigation.</summary>
    public List<ClickableComponent> slots = new();

    /// <summary>The label and separator line of each tier shown in the grid.</summary>
    private List<(string Text, Vector2 Position, Rectangle Line)> TierLabels = new();

    private int SelectedIndex;

    public ChocolatierMenu(ITranslationHelper translation, IEnumerable<ChocolateEntry> entries)
        : base(0, 0, 940, 600, showUpperRightCloseButton: true)
    {
        this.Translation = translation;
        this.Entries = entries.ToArray();
        this.EntryIcons = this.Entries.Select(entry => entry.QualifiedItemId != null ? ItemRegistry.Create(entry.QualifiedItemId) : null).ToArray();
        this.IngredientIcons = this.Entries
            .Select(entry => entry.Ingredients.Select(ingredient => (Item?)ItemRegistry.Create(ingredient.QualifiedItemIds[0])).ToArray())
            .ToArray();

        this.Layout();

        if (Game1.options.SnappyMenus)
        {
            this.populateClickableComponentList();
            this.snapToDefaultClickableComponent();
        }
    }

    public override void snapToDefaultClickableComponent()
    {
        this.currentlySnappedComponent = this.getComponentWithID(FirstSlotId + this.SelectedIndex);
        this.snapCursorToCurrentSnappedComponent();
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        base.gameWindowSizeChanged(oldBounds, newBounds);
        this.Layout();
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (this.upperRightCloseButton != null && this.readyToClose() && this.upperRightCloseButton.containsPoint(x, y))
        {
            if (playSound)
                Game1.playSound("bigDeSelect");
            this.exitThisMenu();
            return;
        }

        foreach (ClickableComponent slot in this.slots)
        {
            if (slot.containsPoint(x, y))
            {
                int index = slot.myID - FirstSlotId;
                if (index != this.SelectedIndex && playSound)
                    Game1.playSound("smallSelect");
                this.SelectedIndex = index;
                return;
            }
        }
    }

    public override void receiveRightClick(int x, int y, bool playSound = true) { }

    public override void receiveKeyPress(Keys key)
    {
        if (key == Keys.Escape || Game1.options.doesInputListContain(Game1.options.menuButton, key))
        {
            this.exitThisMenu();
            return;
        }

        base.receiveKeyPress(key);
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.6f);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, Color.White, 1f, true);

        SpriteText.drawStringHorizontallyCenteredAt(b, this.Translation.Get("menu.title"), this.xPositionOnScreen + this.width / 2, this.yPositionOnScreen + 36);

        this.DrawGrid(b);
        this.DrawDetails(b);

        this.upperRightCloseButton?.draw(b);
        this.drawMouse(b);
    }

    /// <summary>Place the window in the middle of the screen and rebuild the slots, grouped in one row per tier.</summary>
    private void Layout()
    {
        this.width = 940;
        this.height = Math.Min(600, Game1.uiViewport.Height - 40);
        this.xPositionOnScreen = Game1.uiViewport.Width / 2 - this.width / 2;
        this.yPositionOnScreen = Game1.uiViewport.Height / 2 - this.height / 2;
        if (this.upperRightCloseButton != null)
            this.initializeUpperRightCloseButton();

        int originX = this.xPositionOnScreen + 56;
        int gridWidth = Columns * SlotSize + (Columns - 1) * SlotGap;
        int y = this.yPositionOnScreen + GridOffsetY;

        this.slots = new List<ClickableComponent>();
        this.TierLabels = new List<(string, Vector2, Rectangle)>();

        int[] tiers = this.Entries.Select(entry => entry.Tier).Distinct().OrderBy(tier => tier).ToArray();
        var previousRow = new List<int>();
        foreach (int tier in tiers)
        {
            string text = this.Translation.Get("menu.tier", new { number = new[] { "", "I", "II", "III", "IV" }[Math.Min(tier, 4)] });
            Vector2 textSize = Game1.smallFont.MeasureString(text);
            this.TierLabels.Add((text, new Vector2(originX, y), new Rectangle(originX + (int)textSize.X + 12, y + (int)textSize.Y / 2, gridWidth - (int)textSize.X - 12, 2)));
            y += TierLabelHeight;

            var row = new List<int>();
            int column = 0;
            for (int i = 0; i < this.Entries.Length; i++)
            {
                if (this.Entries[i].Tier != tier)
                    continue;

                this.slots.Add(new ClickableComponent(new Rectangle(originX + column * (SlotSize + SlotGap), y, SlotSize, SlotSize), $"slot{i}") { myID = FirstSlotId + i });
                row.Add(i);
                column++;
            }

            // gamepad neighbours: sideways inside the row, and the closest slot of the rows above and below
            for (int c = 0; c < row.Count; c++)
            {
                ClickableComponent slot = this.slots.First(slot => slot.myID == FirstSlotId + row[c]);
                slot.leftNeighborID = c > 0 ? FirstSlotId + row[c - 1] : -1;
                slot.rightNeighborID = c < row.Count - 1 ? FirstSlotId + row[c + 1] : -1;
                slot.upNeighborID = previousRow.Count > 0 ? FirstSlotId + previousRow[Math.Min(c, previousRow.Count - 1)] : -1;
                if (previousRow.Count > 0)
                {
                    ClickableComponent above = this.slots.First(slot => slot.myID == FirstSlotId + previousRow[Math.Min(c, previousRow.Count - 1)]);
                    if (above.downNeighborID == -1 || c == 0)
                        above.downNeighborID = slot.myID;
                }
            }

            previousRow = row;
            y += SlotSize + TierGap;
        }
    }

    private void DrawGrid(SpriteBatch b)
    {
        foreach ((string text, Vector2 position, Rectangle line) in this.TierLabels)
        {
            Utility.drawTextWithShadow(b, text, Game1.smallFont, position, Color.SaddleBrown);
            b.Draw(Game1.staminaRect, line, Color.SaddleBrown * 0.6f);
        }

        foreach (ClickableComponent slot in this.slots)
        {
            int index = slot.myID - FirstSlotId;
            Rectangle bounds = slot.bounds;
            bool selected = index == this.SelectedIndex;

            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), bounds.X, bounds.Y, bounds.Width, bounds.Height, selected ? Color.Plum : Color.White, 1f, false);

            Item? icon = this.EntryIcons[index];
            if (icon != null)
            {
                icon.drawInMenu(b, new Vector2(bounds.X + (SlotSize - 64) / 2f, bounds.Y + (SlotSize - 64) / 2f), 1f, 1f, 0.9f, StackDrawType.Hide, Color.White, true);
            }
            else
            {
                // silhouette of a recipe not discovered yet
                Vector2 size = Game1.dialogueFont.MeasureString("?");
                Utility.drawTextWithShadow(b, "?", Game1.dialogueFont, new Vector2(bounds.Center.X - size.X / 2f, bounds.Center.Y - size.Y / 2f), Color.Gray);
            }
        }
    }

    private void DrawDetails(SpriteBatch b)
    {
        ChocolateEntry entry = this.Entries[this.SelectedIndex];
        int left = this.xPositionOnScreen + 56 + Columns * SlotSize + (Columns - 1) * SlotGap + 40;
        int textWidth = this.xPositionOnScreen + this.width - 56 - left;
        int y = this.yPositionOnScreen + GridOffsetY;

        if (entry.QualifiedItemId == null)
        {
            Utility.drawTextWithShadow(b, "?", Game1.dialogueFont, new Vector2(left, y), Game1.textColor);
            y += 60;
            Utility.drawTextWithShadow(b, Game1.parseText(this.Translation.Get("menu.locked"), Game1.smallFont, textWidth), Game1.smallFont, new Vector2(left, y), Game1.textColor);
            return;
        }

        ParsedItemData data = ItemRegistry.GetDataOrErrorItem(entry.QualifiedItemId);

        Utility.drawTextWithShadow(b, data.DisplayName, Game1.dialogueFont, new Vector2(left, y), Game1.textColor);
        y += 56;

        string description = Game1.parseText(data.Description, Game1.smallFont, textWidth);
        Utility.drawTextWithShadow(b, description, Game1.smallFont, new Vector2(left, y), Game1.textColor);
        y += (int)Game1.smallFont.MeasureString(description).Y + 20;

        Utility.drawTextWithShadow(b, this.Translation.Get("menu.ingredients"), Game1.smallFont, new Vector2(left, y), Color.SaddleBrown);
        y += 36;

        for (int i = 0; i < entry.Ingredients.Length; i++)
        {
            ChocolateIngredient ingredient = entry.Ingredients[i];
            int have = this.CountInBackpack(ingredient);
            Color color = have >= ingredient.Count ? Game1.textColor : Color.Red;

            this.IngredientIcons[this.SelectedIndex][i]?.drawInMenu(b, new Vector2(left, y - 4), 0.75f, 1f, 0.9f, StackDrawType.Hide, Color.White, true);

            string name = ingredient.DisplayName ?? ItemRegistry.GetDataOrErrorItem(ingredient.QualifiedItemIds[0]).DisplayName;
            Utility.drawTextWithShadow(b, name, Game1.smallFont, new Vector2(left + 56, y + 6), Game1.textColor);

            string amount = $"{Math.Min(have, 99)}/{ingredient.Count}";
            Vector2 amountSize = Game1.smallFont.MeasureString(amount);
            Utility.drawTextWithShadow(b, amount, Game1.smallFont, new Vector2(left + textWidth - amountSize.X, y + 6), color);

            y += 48;
        }

        y += 6;
        Utility.drawTextWithShadow(b, this.Translation.Get("menu.effect"), Game1.smallFont, new Vector2(left, y), Color.SaddleBrown);
        y += 36;
        Utility.drawTextWithShadow(b, Game1.parseText(entry.Effect, Game1.smallFont, textWidth), Game1.smallFont, new Vector2(left, y), Game1.textColor);
    }

    /// <summary>Count how many of an ingredient the player carries. Chests are not counted.</summary>
    private int CountInBackpack(ChocolateIngredient ingredient)
    {
        int total = 0;
        foreach (Item? item in Game1.player.Items)
        {
            if (item != null && ingredient.QualifiedItemIds.Contains(item.QualifiedItemId))
                total += item.Stack;
        }
        return total;
    }
}
