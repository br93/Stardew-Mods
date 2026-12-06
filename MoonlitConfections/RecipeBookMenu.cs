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

/// <summary>The Moonlit Recipe Book: one tab for each tier of recipes, and a tab for the ghost's notes.</summary>
public class RecipeBookMenu : IClickableMenu
{
    /// <summary>The number of tabs: the four tiers and the ghost's notes.</summary>
    private const int TabCount = 5;

    /// <summary>The index of the ghost's notes tab, after the four tier tabs.</summary>
    private const int NotesTab = 4;

    private const int Columns = 4;
    private const int SlotSize = 72;
    private const int SlotGap = 8;
    private const int TabHeight = 52;
    private const int TierTabWidth = 130;
    private const int NotesTabWidth = 210;
    private const int TabGap = 8;
    private const int TabOffsetY = 96;
    private const int ContentOffsetY = 170;
    private const int FirstTabId = 100;
    private const int FirstSlotId = 1000;

    private readonly ITranslationHelper Translation;
    private readonly ChocolateEntry[] Entries;
    private readonly Item?[] EntryIcons;
    private readonly Item?[][] IngredientIcons;

    /// <summary>The tabs. Public so the game finds them for gamepad navigation.</summary>
    public List<ClickableComponent> tabs = new();

    /// <summary>The slots of the recipes of the open tier. Public so the game finds them for gamepad navigation.</summary>
    public List<ClickableComponent> slots = new();

    private int SelectedTab;

    /// <summary>The index in the entries of the selected recipe, or -1 if the tab has none (the notes tab).</summary>
    private int SelectedEntry = -1;

    public RecipeBookMenu(ITranslationHelper translation, IEnumerable<ChocolateEntry> entries)
        : base(0, 0, 940, 640, showUpperRightCloseButton: true)
    {
        this.Translation = translation;
        this.Entries = entries.ToArray();
        this.EntryIcons = this.Entries.Select(entry => entry.QualifiedItemId != null ? ItemRegistry.Create(entry.QualifiedItemId) : null).ToArray();
        this.IngredientIcons = this.Entries
            .Select(entry => entry.Ingredients.Select(ingredient => (Item?)ItemRegistry.Create(ingredient.QualifiedItemIds[0])).ToArray())
            .ToArray();

        this.SelectTab(0, playSound: false);
    }

    public override void snapToDefaultClickableComponent()
    {
        this.currentlySnappedComponent = this.getComponentWithID(FirstTabId + this.SelectedTab);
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

        foreach (ClickableComponent tab in this.tabs)
        {
            if (tab.containsPoint(x, y))
            {
                int index = tab.myID - FirstTabId;
                if (index != this.SelectedTab)
                    this.SelectTab(index, playSound);
                return;
            }
        }

        foreach (ClickableComponent slot in this.slots)
        {
            if (slot.containsPoint(x, y))
            {
                int index = slot.myID - FirstSlotId;
                if (index != this.SelectedEntry && playSound)
                    Game1.playSound("smallSelect");
                this.SelectedEntry = index;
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

    public override void receiveGamePadButton(Buttons b)
    {
        // the shoulder buttons flip through the tabs, as in the game's own menus
        if (b == Buttons.RightShoulder && this.SelectedTab < TabCount - 1)
            this.SelectTab(this.SelectedTab + 1, true);
        else if (b == Buttons.LeftShoulder && this.SelectedTab > 0)
            this.SelectTab(this.SelectedTab - 1, true);
        else
            base.receiveGamePadButton(b);
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.6f);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, Color.White, 1f, true);

        SpriteText.drawStringHorizontallyCenteredAt(b, this.Translation.Get("item.recipe-book.name"), this.xPositionOnScreen + this.width / 2, this.yPositionOnScreen + 36);

        this.DrawTabs(b);

        if (this.SelectedTab == NotesTab)
            this.DrawNotes(b);
        else
        {
            this.DrawGrid(b);
            this.DrawDetails(b);
        }

        this.upperRightCloseButton?.draw(b);
        this.drawMouse(b);
    }

    /// <summary>Open a tab: select its first recipe and rebuild the slots.</summary>
    private void SelectTab(int tab, bool playSound)
    {
        if (playSound)
            Game1.playSound("smallSelect");

        this.SelectedTab = tab;
        this.SelectedEntry = -1;
        for (int i = 0; i < this.Entries.Length && tab != NotesTab; i++)
        {
            if (this.Entries[i].Tier == tab + 1)
            {
                this.SelectedEntry = i;
                break;
            }
        }
        this.Layout();
    }

    /// <summary>Place the window in the middle of the screen, then rebuild the tabs and the slots of the open tier.</summary>
    private void Layout()
    {
        this.width = 940;
        this.height = Math.Min(640, Game1.uiViewport.Height - 40);
        this.xPositionOnScreen = Game1.uiViewport.Width / 2 - this.width / 2;
        this.yPositionOnScreen = Game1.uiViewport.Height / 2 - this.height / 2;
        if (this.upperRightCloseButton != null)
            this.initializeUpperRightCloseButton();

        int originX = this.xPositionOnScreen + 56;

        // tabs, side by side under the title
        this.tabs = new List<ClickableComponent>();
        int tabX = originX;
        for (int i = 0; i < TabCount; i++)
        {
            int tabWidth = i == NotesTab ? NotesTabWidth : TierTabWidth;
            var tab = new ClickableComponent(new Rectangle(tabX, this.yPositionOnScreen + TabOffsetY, tabWidth, TabHeight), $"tab{i}")
            {
                myID = FirstTabId + i,
                leftNeighborID = i > 0 ? FirstTabId + i - 1 : -1,
                rightNeighborID = i < TabCount - 1 ? FirstTabId + i + 1 : -1,
                downNeighborID = -1
            };
            this.tabs.Add(tab);
            tabX += tabWidth + TabGap;
        }

        // slots of the open tier, in one row
        this.slots = new List<ClickableComponent>();
        if (this.SelectedTab != NotesTab)
        {
            int y = this.yPositionOnScreen + ContentOffsetY + 36;
            int column = 0;
            int previous = -1;
            for (int i = 0; i < this.Entries.Length; i++)
            {
                if (this.Entries[i].Tier != this.SelectedTab + 1)
                    continue;

                var slot = new ClickableComponent(new Rectangle(originX + column * (SlotSize + SlotGap), y, SlotSize, SlotSize), $"slot{i}")
                {
                    myID = FirstSlotId + i,
                    leftNeighborID = previous,
                    rightNeighborID = -1,
                    upNeighborID = FirstTabId + this.SelectedTab
                };
                if (previous != -1)
                    this.slots.First(other => other.myID == previous).rightNeighborID = slot.myID;
                this.slots.Add(slot);
                previous = slot.myID;
                column++;
            }

            if (this.slots.Count > 0)
                this.tabs[this.SelectedTab].downNeighborID = this.slots[0].myID;
        }

        if (Game1.options.SnappyMenus)
        {
            this.populateClickableComponentList();
            this.snapToDefaultClickableComponent();
        }
    }

    private void DrawTabs(SpriteBatch b)
    {
        foreach (ClickableComponent tab in this.tabs)
        {
            int index = tab.myID - FirstTabId;
            bool selected = index == this.SelectedTab;
            Rectangle bounds = tab.bounds;

            // the open tab is bright and a little taller, so it looks joined to the page
            int lift = selected ? 0 : 6;
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), bounds.X, bounds.Y + lift, bounds.Width, bounds.Height - lift,
                selected ? Color.White : new Color(190, 170, 200) * 0.9f, 1f, false);

            string label = index == NotesTab
                ? this.Translation.Get("book.tab.notes")
                : this.Translation.Get("menu.tier", new { number = new[] { "", "I", "II", "III", "IV" }[index + 1] });
            Vector2 size = Game1.smallFont.MeasureString(label);
            Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(bounds.Center.X - size.X / 2f, bounds.Center.Y + lift / 2f - size.Y / 2f),
                selected ? Game1.textColor : Color.SaddleBrown);
        }
    }

    private void DrawGrid(SpriteBatch b)
    {
        int tier = this.SelectedTab + 1;
        int total = this.Entries.Count(entry => entry.Tier == tier);
        int found = this.Entries.Count(entry => entry.Tier == tier && entry.QualifiedItemId != null);
        string progress = this.Translation.Get("book.progress", new { found, total });
        Utility.drawTextWithShadow(b, progress, Game1.smallFont, new Vector2(this.xPositionOnScreen + 56, this.yPositionOnScreen + ContentOffsetY), Color.SaddleBrown);

        foreach (ClickableComponent slot in this.slots)
        {
            int index = slot.myID - FirstSlotId;
            Rectangle bounds = slot.bounds;
            bool selected = index == this.SelectedEntry;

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
        if (this.SelectedEntry < 0)
            return;

        ChocolateEntry entry = this.Entries[this.SelectedEntry];
        int left = this.xPositionOnScreen + 56 + Columns * SlotSize + (Columns - 1) * SlotGap + 40;
        int textWidth = this.xPositionOnScreen + this.width - 56 - left;
        int y = this.yPositionOnScreen + ContentOffsetY;

        if (entry.QualifiedItemId == null)
        {
            Utility.drawTextWithShadow(b, "?", Game1.dialogueFont, new Vector2(left, y), Game1.textColor);
            y += 60;
            Utility.drawTextWithShadow(b, Game1.parseText(this.Translation.Get("menu.locked"), Game1.smallFont, textWidth), Game1.smallFont, new Vector2(left, y), Game1.textColor);
            return;
        }

        ParsedItemData data = ItemRegistry.GetDataOrErrorItem(entry.QualifiedItemId);

        Utility.drawTextWithShadow(b, data.DisplayName, Game1.dialogueFont, new Vector2(left, y), Game1.textColor);

        // the selling price, at the right end of the name line
        int price = this.EntryIcons[this.SelectedEntry] is StardewValley.Object item ? item.Price : 0;
        if (price > 0)
        {
            string sells = this.Translation.Get("book.price", new { price });
            Vector2 sellsSize = Game1.smallFont.MeasureString(sells);
            Utility.drawTextWithShadow(b, sells, Game1.smallFont, new Vector2(left + textWidth - sellsSize.X, y + 14), Color.SaddleBrown);
        }
        y += 56;

        string description = Game1.parseText(data.Description, Game1.smallFont, textWidth);
        Utility.drawTextWithShadow(b, description, Game1.smallFont, new Vector2(left, y), Game1.textColor);
        y += (int)Game1.smallFont.MeasureString(description).Y + 16;

        Utility.drawTextWithShadow(b, this.Translation.Get("menu.ingredients"), Game1.smallFont, new Vector2(left, y), Color.SaddleBrown);
        y += 34;

        for (int i = 0; i < entry.Ingredients.Length; i++)
        {
            ChocolateIngredient ingredient = entry.Ingredients[i];
            this.IngredientIcons[this.SelectedEntry][i]?.drawInMenu(b, new Vector2(left, y - 4), 0.75f, 1f, 0.9f, StackDrawType.Hide, Color.White, true);

            string name = ingredient.DisplayName ?? ItemRegistry.GetDataOrErrorItem(ingredient.QualifiedItemIds[0]).DisplayName;
            Utility.drawTextWithShadow(b, name, Game1.smallFont, new Vector2(left + 56, y + 6), Game1.textColor);

            // how many the recipe needs (the book doesn't show what the player carries, the table does)
            string amount = $"x{ingredient.Count}";
            Vector2 amountSize = Game1.smallFont.MeasureString(amount);
            Utility.drawTextWithShadow(b, amount, Game1.smallFont, new Vector2(left + textWidth - amountSize.X, y + 6), Game1.textColor);

            y += 44;
        }

        y += 22;
        Utility.drawTextWithShadow(b, this.Translation.Get("menu.effect"), Game1.smallFont, new Vector2(left, y), Color.SaddleBrown);
        y += 34;
        Utility.drawTextWithShadow(b, Game1.parseText(entry.Effect, Game1.smallFont, textWidth), Game1.smallFont, new Vector2(left, y), Game1.textColor);
    }

    /// <summary>Draw the ghost's notes tab. For now the pages are blank.</summary>
    private void DrawNotes(SpriteBatch b)
    {
        int left = this.xPositionOnScreen + 56;
        int textWidth = this.width - 112;
        Utility.drawTextWithShadow(b, Game1.parseText(this.Translation.Get("book.notes.empty"), Game1.smallFont, textWidth), Game1.smallFont, new Vector2(left, this.yPositionOnScreen + ContentOffsetY), Game1.textColor);
    }
}
