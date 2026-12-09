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
/// <param name="MinGold">Whether only Gold or Iridium quality items count.</param>
/// <param name="Protected">Whether it is given back when a recipe of Tier IV fails.</param>
public record ChocolateIngredient(string[] QualifiedItemIds, int Count, string? DisplayName = null, bool MinGold = false, bool Protected = false);

/// <summary>One slot of the chocolate menu. A slot with no item is the "?" silhouette of a recipe not discovered yet.</summary>
/// <param name="QualifiedItemId">The qualified item ID of the chocolate, or null for a silhouette.</param>
/// <param name="Tier">The tier of the recipe, from 1 to 4.</param>
/// <param name="Ingredients">The ingredients of the chocolate.</param>
/// <param name="Effect">The effect and energy text of the chocolate.</param>
/// <param name="Crown">Whether it is a step of the Moonlit Crown (a Tier IV recipe): only the minigame makes it, and a score below the failure limit makes nothing and gives back the protected ingredients.</param>
public record ChocolateEntry(string? QualifiedItemId, int Tier, ChocolateIngredient[] Ingredients, string Effect, bool Crown = false);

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

    private const int CraftButtonId = 999;
    private const int MakeButtonId = 997;
    private const int PracticeButtonId = 996;
    private const int BookButtonId = 998;

    private readonly ITranslationHelper Translation;
    private readonly ChocolateEntry[] Entries;

    /// <summary>Called when the player presses Quick Craft. Returns whether a chocolate was made, which closes the menu.</summary>
    private readonly Func<ChocolateEntry, bool> QuickCraft;

    /// <summary>Called when the player presses Make or Practice. Returns what to do once this menu closed (open the minigame), or null if it can't start.</summary>
    private readonly Func<ChocolateEntry, Action?> Make;
    private readonly Func<ChocolateEntry, Action?> Practice;

    /// <summary>Gets how many times a recipe was made.</summary>
    private readonly Func<ChocolateEntry, int> MadeCount;
    private readonly Item?[] EntryIcons;
    private readonly Item?[][] IngredientIcons;

    /// <summary>Called when the player presses the Book button, after this menu closed.</summary>
    private readonly Action OpenBook;
    private readonly Item? BookIcon;

    /// <summary>The Book button, in the top left corner. Public so the game finds it for gamepad navigation.</summary>
    public ClickableComponent bookButton = new(Rectangle.Empty, "book");

    /// <summary>The Quick Craft button. Public so the game finds it for gamepad navigation.</summary>
    public ClickableComponent craftButton = new(Rectangle.Empty, "craft");

    /// <summary>The Make button (the minigame). Public so the game finds it for gamepad navigation.</summary>
    public ClickableComponent makeButton = new(Rectangle.Empty, "make");

    /// <summary>The Practice button (the minigame with no cost and no reward). Public so the game finds it for gamepad navigation.</summary>
    public ClickableComponent practiceButton = new(Rectangle.Empty, "practice");

    /// <summary>The clickable slots of the grid. Public so the game finds them for gamepad navigation.</summary>
    public List<ClickableComponent> slots = new();

    /// <summary>The label and separator line of each tier shown in the grid.</summary>
    private List<(string Text, Vector2 Position, Rectangle Line)> TierLabels = new();

    private int SelectedIndex;

    /// <summary>The description and the ingredients, which scroll when they don't fit above the buttons.</summary>
    private readonly DetailRows Details = new();

    public ChocolatierMenu(ITranslationHelper translation, IEnumerable<ChocolateEntry> entries, Func<ChocolateEntry, bool> quickCraft, Func<ChocolateEntry, Action?> make, Func<ChocolateEntry, Action?> practice, Func<ChocolateEntry, int> madeCount, Action openBook, string bookQualifiedItemId)
        : base(0, 0, 940, 640, showUpperRightCloseButton: true)
    {
        this.Translation = translation;
        this.QuickCraft = quickCraft;
        this.Make = make;
        this.Practice = practice;
        this.MadeCount = madeCount;
        this.OpenBook = openBook;
        this.BookIcon = ItemRegistry.Create(bookQualifiedItemId);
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

        if (this.bookButton.containsPoint(x, y))
        {
            // the table closes and the book opens: closing the book goes back to the game
            this.exitThisMenu(false);
            this.OpenBook();
            return;
        }

        if (this.Details.Click(x, y))
            return;

        ChocolateEntry selected = this.Entries[this.SelectedIndex];
        if (selected.QualifiedItemId != null && (this.makeButton.containsPoint(x, y) || this.practiceButton.containsPoint(x, y)))
        {
            // the table closes and then the minigame opens: if it can't start, the table stays open
            Action? start = this.makeButton.containsPoint(x, y) ? this.Make(selected) : this.Practice(selected);
            if (start != null)
            {
                this.exitThisMenu(false);
                start();
            }
            return;
        }

        if (selected.QualifiedItemId != null && this.craftButton.containsPoint(x, y))
        {
            if (this.QuickCraft(selected))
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
                this.Details.Reset();
                return;
            }
        }
    }

    public override void receiveRightClick(int x, int y, bool playSound = true) { }

    public override void receiveScrollWheelAction(int direction)
    {
        this.Details.Scroll(direction);
    }

    public override void update(GameTime time)
    {
        base.update(time);

        // the right stick of the gamepad scrolls the details
        float stick = Game1.input.GetGamePadState().ThumbSticks.Right.Y;
        if (Math.Abs(stick) > 0.5f && Game1.ticks % 8 == 0)
            this.Details.Scroll(stick > 0 ? 1 : -1);
    }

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

        this.DrawBookButton(b);
        this.DrawGrid(b);
        this.DrawDetails(b);

        this.upperRightCloseButton?.draw(b);
        this.drawMouse(b);
    }

    /// <summary>Place the window in the middle of the screen and rebuild the slots, grouped in one row per tier.</summary>
    private void Layout()
    {
        this.width = 940;
        this.height = Math.Min(640, Game1.uiViewport.Height - 40);
        this.xPositionOnScreen = Game1.uiViewport.Width / 2 - this.width / 2;
        this.yPositionOnScreen = Game1.uiViewport.Height / 2 - this.height / 2;
        if (this.upperRightCloseButton != null)
            this.initializeUpperRightCloseButton();

        int originX = this.xPositionOnScreen + 56;
        this.bookButton = new ClickableComponent(new Rectangle(originX, this.yPositionOnScreen + 24, 150, 56), "book")
        {
            myID = BookButtonId,
            downNeighborID = FirstSlotId
        };
        int panelLeft = originX + Columns * SlotSize + (Columns - 1) * SlotGap + 40;
        int buttonsY = this.yPositionOnScreen + this.height - 96;
        this.makeButton = new ClickableComponent(new Rectangle(panelLeft, buttonsY, 150, 56), "make")
        {
            myID = MakeButtonId,
            leftNeighborID = FirstSlotId,
            rightNeighborID = CraftButtonId
        };
        this.craftButton = new ClickableComponent(new Rectangle(panelLeft + 163, buttonsY, 150, 56), "craft")
        {
            myID = CraftButtonId,
            leftNeighborID = MakeButtonId,
            rightNeighborID = PracticeButtonId
        };
        this.practiceButton = new ClickableComponent(new Rectangle(panelLeft + 326, buttonsY, 150, 56), "practice")
        {
            myID = PracticeButtonId,
            leftNeighborID = CraftButtonId
        };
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
                slot.upNeighborID = previousRow.Count > 0 ? FirstSlotId + previousRow[Math.Min(c, previousRow.Count - 1)] : (c == 0 ? BookButtonId : -1);
                if (previousRow.Count > 0)
                {
                    ClickableComponent above = this.slots.First(slot => slot.myID == FirstSlotId + previousRow[Math.Min(c, previousRow.Count - 1)]);
                    if (above.downNeighborID == -1 || c == 0)
                        above.downNeighborID = slot.myID;
                }
            }

            // the last slot of each row leads to the first of the three buttons
            if (row.Count > 0)
                this.slots.First(slot => slot.myID == FirstSlotId + row[^1]).rightNeighborID = MakeButtonId;

            previousRow = row;
            y += SlotSize + TierGap;
        }
    }

    private void DrawBookButton(SpriteBatch b)
    {
        Rectangle button = this.bookButton.bounds;
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), button.X, button.Y, button.Width, button.Height, Color.White, 1f, false);
        this.BookIcon?.drawInMenu(b, new Vector2(button.X + 10, button.Y + 4), 0.75f, 1f, 0.9f, StackDrawType.Hide, Color.White, true);
        string label = this.Translation.Get("menu.book");
        Vector2 labelSize = Game1.smallFont.MeasureString(label);
        Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(button.X + 68, button.Center.Y - labelSize.Y / 2f), Game1.textColor);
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
        int fullWidth = this.xPositionOnScreen + this.width - 56 - left;
        int textWidth = fullWidth - DetailRows.ArrowStrip;
        int y = this.yPositionOnScreen + GridOffsetY;

        if (entry.QualifiedItemId == null)
        {
            this.Details.Hide();
            Utility.drawTextWithShadow(b, "?", Game1.dialogueFont, new Vector2(left, y), Game1.textColor);
            y += 60;
            Utility.drawTextWithShadow(b, Game1.parseText(this.Translation.Get("menu.locked"), Game1.smallFont, fullWidth), Game1.smallFont, new Vector2(left, y), Game1.textColor);
            return;
        }

        ParsedItemData data = ItemRegistry.GetDataOrErrorItem(entry.QualifiedItemId);

        Utility.drawTextWithShadow(b, data.DisplayName, Game1.dialogueFont, new Vector2(left, y), Game1.textColor);

        // how many times the recipe was made, at the right end of the name line
        string made = this.Translation.Get("menu.made", new { count = this.MadeCount(entry) });
        Vector2 madeSize = Game1.smallFont.MeasureString(made);
        if (Game1.dialogueFont.MeasureString(data.DisplayName).X + madeSize.X + 16 <= fullWidth)
        {
            Utility.drawTextWithShadow(b, made, Game1.smallFont, new Vector2(left + fullWidth - madeSize.X, y + 14), Color.SaddleBrown);
        }
        else
        {
            // a long name leaves no room at its right: the count goes on the line below
            Utility.drawTextWithShadow(b, made, Game1.smallFont, new Vector2(left, y + 50), Color.SaddleBrown);
            y += 30;
        }
        y += 56;

        // the description and the ingredients scroll between the name and the buttons (the effect is only in the book)
        this.Details.Begin();
        this.Details.AddLines(Game1.parseText(data.Description, Game1.smallFont, textWidth), Game1.smallFont, left, Game1.textColor);
        this.Details.AddGap(20);
        string ingredientsLabel = this.Translation.Get("menu.ingredients");
        this.Details.Add(36, (sb, yy) => Utility.drawTextWithShadow(sb, ingredientsLabel, Game1.smallFont, new Vector2(left, yy), Color.SaddleBrown));

        for (int i = 0; i < entry.Ingredients.Length; i++)
        {
            ChocolateIngredient ingredient = entry.Ingredients[i];
            int index = i;
            this.Details.Add(48, (sb, yy) =>
            {
                int have = CountInBackpack(ingredient);
                Color color = have >= ingredient.Count ? Game1.textColor : Color.Red;

                this.IngredientIcons[this.SelectedIndex][index]?.drawInMenu(sb, new Vector2(left, yy - 4), 0.75f, 1f, 0.9f, StackDrawType.Hide, Color.White, true);

                string name = ingredient.DisplayName ?? ItemRegistry.GetDataOrErrorItem(ingredient.QualifiedItemIds[0]).DisplayName;
                Utility.drawTextWithShadow(sb, name, Game1.smallFont, new Vector2(left + 56, yy + 6), Game1.textColor);

                // Gold or Iridium only: the two quality stars of the game after the name
                if (ingredient.MinGold)
                {
                    float starX = left + 56 + Game1.smallFont.MeasureString(name).X + 8;
                    sb.Draw(Game1.mouseCursors, new Vector2(starX, yy + 8), new Rectangle(346, 400, 8, 8), Color.White, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0.9f);
                    sb.Draw(Game1.mouseCursors, new Vector2(starX + 22, yy + 8), new Rectangle(346, 392, 8, 8), Color.White, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0.9f);
                }

                string amount = $"{Math.Min(have, 99)}/{ingredient.Count}";
                Vector2 amountSize = Game1.smallFont.MeasureString(amount);
                Utility.drawTextWithShadow(sb, amount, Game1.smallFont, new Vector2(left + textWidth - amountSize.X, yy + 6), color);
            });
        }

        int areaBottom = this.makeButton.bounds.Y - 12;
        this.Details.Draw(b, y, areaBottom - y, left + textWidth + 8);

        // Make and Quick Craft are grey while an ingredient is missing, but can still be pressed to get the explanation.
        // Practice needs nothing.
        bool canCraft = entry.Ingredients.All(ingredient => CountInBackpack(ingredient) >= ingredient.Count);
        this.DrawButton(b, this.makeButton.bounds, this.Translation.Get("menu.make"), canCraft);
        this.DrawButton(b, this.craftButton.bounds, this.Translation.Get("menu.quick-craft"), canCraft && !entry.Crown);
        this.DrawButton(b, this.practiceButton.bounds, this.Translation.Get("menu.practice"), true);
    }

    private void DrawButton(SpriteBatch b, Rectangle button, string label, bool enabled)
    {
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), button.X, button.Y, button.Width, button.Height,
            enabled ? Color.White : Color.Gray * 0.8f, 1f, false);
        Vector2 labelSize = Game1.smallFont.MeasureString(label);
        Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(button.Center.X - labelSize.X / 2f, button.Center.Y - labelSize.Y / 2f), enabled ? Game1.textColor : Color.Gray);
    }

    /// <summary>Count how many of an ingredient the player carries. Chests are not counted.</summary>
    public static int CountInBackpack(ChocolateIngredient ingredient)
    {
        int total = 0;
        foreach (Item? item in Game1.player.Items)
        {
            if (item != null && ingredient.QualifiedItemIds.Contains(item.QualifiedItemId) && Accepts(ingredient, item))
                total += item.Stack;
        }
        return total;
    }

    /// <summary>Whether an item has the quality an ingredient asks for (Gold or Iridium when it must be at least Gold).</summary>
    private static bool Accepts(ChocolateIngredient ingredient, Item item) => !ingredient.MinGold || item.Quality >= StardewValley.Object.highQuality;

    /// <summary>Take the amount an ingredient needs from the backpack, Gold before Iridium when quality is required. The caller must have checked that the player carries enough.</summary>
    public static void RemoveFromBackpack(ChocolateIngredient ingredient)
    {
        int remaining = ingredient.Count;
        IList<Item> items = Game1.player.Items;

        // the lowest accepted quality goes first: Gold, then Iridium
        for (int quality = ingredient.MinGold ? StardewValley.Object.highQuality : StardewValley.Object.lowQuality; quality <= StardewValley.Object.bestQuality && remaining > 0; quality++)
        {
            for (int i = 0; i < items.Count && remaining > 0; i++)
            {
                Item? item = items[i];
                if (item == null || !ingredient.QualifiedItemIds.Contains(item.QualifiedItemId) || item.Quality != quality || !Accepts(ingredient, item))
                    continue;

                int taken = Math.Min(remaining, item.Stack);
                item.Stack -= taken;
                remaining -= taken;
                if (item.Stack <= 0)
                    items[i] = null!;
            }
        }
    }
}
