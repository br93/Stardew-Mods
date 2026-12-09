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

/// <summary>One of the ghost's notes in the book.</summary>
/// <param name="Number">The number of the note, which sets its order.</param>
/// <param name="Text">The text of the note.</param>
/// <param name="Unlocked">Whether the player reached the note.</param>
/// <param name="IsNew">Whether the note was unlocked and the player hasn't opened the notes tab since.</param>
public record BookNote(int Number, string Text, bool Unlocked, bool IsNew);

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
    private readonly BookNote[] Notes;

    /// <summary>Called when the player opens the notes tab, so the notes count as seen.</summary>
    private readonly Action MarkNotesSeen;

    /// <summary>Whether the player opened the notes tab in this visit, which hides the star.</summary>
    private bool NotesOpened;

    /// <summary>The index in the unlocked notes of the first one shown on the page.</summary>
    private int NotesFirst;

    private Rectangle NotesUpArrow;
    private Rectangle NotesDownArrow;

    /// <summary>The tabs. Public so the game finds them for gamepad navigation.</summary>
    public List<ClickableComponent> tabs = new();

    /// <summary>The slots of the recipes of the open tier. Public so the game finds them for gamepad navigation.</summary>
    public List<ClickableComponent> slots = new();

    private int SelectedTab;

    /// <summary>The index in the entries of the selected recipe, or -1 if the tab has none (the notes tab).</summary>
    private int SelectedEntry = -1;

    /// <summary>The description, ingredients and effect, which scroll when they don't fit in the window.</summary>
    private readonly DetailRows Details = new();

    public RecipeBookMenu(ITranslationHelper translation, IEnumerable<ChocolateEntry> entries, IEnumerable<BookNote> notes, Action markNotesSeen)
        : base(0, 0, 940, 640, showUpperRightCloseButton: true)
    {
        this.Translation = translation;
        this.Entries = entries.ToArray();
        this.Notes = notes.OrderBy(note => note.Number).ToArray();
        this.MarkNotesSeen = markNotesSeen;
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

        if (this.SelectedTab != NotesTab && this.Details.Click(x, y))
            return;

        if (this.SelectedTab == NotesTab)
        {
            if (this.NotesUpArrow.Contains(x, y) && this.NotesFirst > 0)
            {
                this.NotesFirst--;
                Game1.playSound("shwip");
                return;
            }
            if (this.NotesDownArrow.Contains(x, y) && this.NotesFirst < this.UnlockedNotes().Length - 1 && !this.AllNotesFit(this.NotesFirst))
            {
                this.NotesFirst++;
                Game1.playSound("shwip");
                return;
            }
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
                this.Details.Reset();
                return;
            }
        }
    }

    public override void receiveRightClick(int x, int y, bool playSound = true) { }

    public override void receiveScrollWheelAction(int direction)
    {
        if (this.SelectedTab != NotesTab)
        {
            this.Details.Scroll(direction);
            return;
        }

        this.ScrollNotes(direction);
    }

    /// <summary>Move the page of notes: a positive direction goes up (to earlier notes) and a negative one goes down.</summary>
    private void ScrollNotes(int direction)
    {
        if (direction > 0 && this.NotesFirst > 0)
        {
            this.NotesFirst--;
            Game1.playSound("shwip");
        }
        else if (direction < 0 && this.NotesFirst < this.UnlockedNotes().Length - 1 && !this.AllNotesFit(this.NotesFirst))
        {
            this.NotesFirst++;
            Game1.playSound("shwip");
        }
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

    public override void receiveGamePadButton(Buttons b)
    {
        // the shoulder buttons flip through the tabs, as in the game's own menus
        if (b == Buttons.RightShoulder && this.SelectedTab < TabCount - 1)
            this.SelectTab(this.SelectedTab + 1, true);
        else if (b == Buttons.LeftShoulder && this.SelectedTab > 0)
            this.SelectTab(this.SelectedTab - 1, true);
        else if (this.SelectedTab == NotesTab && (b == Buttons.DPadUp || b == Buttons.DPadDown))
            this.ScrollNotes(b == Buttons.DPadUp ? 1 : -1);
        else
            base.receiveGamePadButton(b);
    }

    public override void update(GameTime time)
    {
        base.update(time);

        // the right stick of the gamepad scrolls the details
        float stick = Game1.input.GetGamePadState().ThumbSticks.Right.Y;
        if (Math.Abs(stick) > 0.5f && Game1.ticks % 8 == 0)
        {
            if (this.SelectedTab != NotesTab)
                this.Details.Scroll(stick > 0 ? 1 : -1);
            else
                this.ScrollNotes(stick > 0 ? 1 : -1);
        }
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.6f);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.xPositionOnScreen, this.yPositionOnScreen, this.width, this.height, Color.White, 1f, true);

        SpriteText.drawStringHorizontallyCenteredAt(b, this.Translation.Get("item.recipe-book.name"), this.xPositionOnScreen + this.width / 2, this.yPositionOnScreen + 36);

        this.DrawTabs(b);
        this.DrawNewNotesStar(b);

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
        if (tab == NotesTab)
        {
            this.NotesOpened = true;
            this.MarkNotesSeen();
            this.NotesFirst = this.FirstNoteToShow();
        }
        this.SelectedEntry = -1;
        this.Details.Reset();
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
        {
            this.Details.Hide();
            return;
        }

        ChocolateEntry entry = this.Entries[this.SelectedEntry];
        int left = this.xPositionOnScreen + 56 + Columns * SlotSize + (Columns - 1) * SlotGap + 40;
        int fullWidth = this.xPositionOnScreen + this.width - 56 - left;
        int textWidth = fullWidth - DetailRows.ArrowStrip;
        int y = this.yPositionOnScreen + ContentOffsetY;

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

        // the selling price, at the right end of the name line
        int price = this.EntryIcons[this.SelectedEntry] is StardewValley.Object item ? item.Price : 0;
        if (price > 0)
        {
            string sells = this.Translation.Get("book.price", new { price });
            Vector2 sellsSize = Game1.smallFont.MeasureString(sells);
            float nameWidth = Game1.dialogueFont.MeasureString(data.DisplayName).X;
            if (nameWidth + sellsSize.X + 16 <= fullWidth)
            {
                Utility.drawTextWithShadow(b, sells, Game1.smallFont, new Vector2(left + fullWidth - sellsSize.X, y + 14), Color.SaddleBrown);
            }
            else
            {
                // a long name leaves no room at its right: the price goes on the line below
                Utility.drawTextWithShadow(b, sells, Game1.smallFont, new Vector2(left, y + 50), Color.SaddleBrown);
                y += 30;
            }
        }
        y += 56;

        // the description, the ingredients and the effect scroll below the name
        this.Details.Begin();
        this.Details.AddLines(Game1.parseText(data.Description, Game1.smallFont, textWidth), Game1.smallFont, left, Game1.textColor);
        this.Details.AddGap(16);
        string ingredientsLabel = this.Translation.Get("menu.ingredients");
        this.Details.Add(34, (sb, yy) => Utility.drawTextWithShadow(sb, ingredientsLabel, Game1.smallFont, new Vector2(left, yy), Color.SaddleBrown));

        for (int i = 0; i < entry.Ingredients.Length; i++)
        {
            ChocolateIngredient ingredient = entry.Ingredients[i];
            int index = i;
            this.Details.Add(44, (sb, yy) =>
            {
                this.IngredientIcons[this.SelectedEntry][index]?.drawInMenu(sb, new Vector2(left, yy - 4), 0.75f, 1f, 0.9f, StackDrawType.Hide, Color.White, true);

                string name = ingredient.DisplayName ?? ItemRegistry.GetDataOrErrorItem(ingredient.QualifiedItemIds[0]).DisplayName;
                Utility.drawTextWithShadow(sb, name, Game1.smallFont, new Vector2(left + 56, yy + 6), Game1.textColor);

                // Gold or Iridium only: the two quality stars of the game after the name
                if (ingredient.MinGold)
                {
                    float starX = left + 56 + Game1.smallFont.MeasureString(name).X + 8;
                    sb.Draw(Game1.mouseCursors, new Vector2(starX, yy + 8), new Rectangle(346, 400, 8, 8), Color.White, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0.9f);
                    sb.Draw(Game1.mouseCursors, new Vector2(starX + 22, yy + 8), new Rectangle(346, 392, 8, 8), Color.White, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0.9f);
                }

                // how many the recipe needs (the book doesn't show what the player carries, the table does)
                string amount = $"x{ingredient.Count}";
                Vector2 amountSize = Game1.smallFont.MeasureString(amount);
                Utility.drawTextWithShadow(sb, amount, Game1.smallFont, new Vector2(left + textWidth - amountSize.X, yy + 6), Game1.textColor);
            });
        }

        this.Details.AddGap(22);
        string effectLabel = this.Translation.Get("menu.effect");
        this.Details.Add(34, (sb, yy) => Utility.drawTextWithShadow(sb, effectLabel, Game1.smallFont, new Vector2(left, yy), Color.SaddleBrown));
        this.Details.AddLines(Game1.parseText(entry.Effect, Game1.smallFont, textWidth), Game1.smallFont, left, Game1.textColor);

        int areaBottom = this.yPositionOnScreen + this.height - 56;
        this.Details.Draw(b, y, areaBottom - y, left + textWidth + 8);
    }

    /// <summary>The notes the player reached, in order.</summary>
    private BookNote[] UnlockedNotes() => this.Notes.Where(note => note.Unlocked).ToArray();

    /// <summary>The height of a note on the page, with the space after it.</summary>
    private int NoteHeight(string text, int textWidth)
    {
        return (int)Game1.smallFont.MeasureString(Game1.parseText(text, Game1.smallFont, textWidth)).Y + 30;
    }

    private int NotesTextWidth => this.width - 112 - 70;

    private int NotesPageHeight => this.height - ContentOffsetY - 56;

    /// <summary>The height kept after the last note for the dim line (the dots, or the end of the book).</summary>
    private const int NotesFooterHeight = 40;

    /// <summary>Whether the notes from this index on all fit on the page, with the dim line after the last one.</summary>
    private bool AllNotesFit(int first)
    {
        BookNote[] notes = this.UnlockedNotes();
        int used = 0;
        for (int i = first; i < notes.Length; i++)
            used += this.NoteHeight(notes[i].Text, this.NotesTextWidth);
        return used + NotesFooterHeight <= this.NotesPageHeight;
    }

    /// <summary>The first note to show when the tab opens: the page ends with the newest note.</summary>
    private int FirstNoteToShow()
    {
        BookNote[] notes = this.UnlockedNotes();
        int first = 0;
        while (first < notes.Length - 1 && !this.AllNotesFit(first))
            first++;
        return first;
    }

    /// <summary>Draw a little gold star on the notes tab when a new note appeared since the player last opened it.</summary>
    private void DrawNewNotesStar(SpriteBatch b)
    {
        if (this.NotesOpened || !this.Notes.Any(note => note.IsNew) || this.tabs.Count <= NotesTab)
            return;

        // 8x8 pixels, drawn at 3x, over the top right corner of the tab
        string[] star =
        {
            "...GG...",
            "...GG...",
            "GGGYYGGG",
            ".GGYYGG.",
            "..GGGG..",
            ".GGGGGG.",
            ".GG..GG.",
            "GG....GG"
        };
        Rectangle tab = this.tabs[NotesTab].bounds;
        int scale = 3;
        int left = tab.Right - 8 * scale - 4;
        int top = tab.Y - 8;
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                char ch = star[row][col];
                if (ch == '.')
                    continue;
                Color color = ch == 'Y' ? new Color(255, 232, 150) : new Color(232, 176, 72);
                b.Draw(Game1.staminaRect, new Rectangle(left + col * scale, top + row * scale, scale, scale), color);
            }
        }
    }

    /// <summary>Draw the ghost's notes tab: the notes the player reached, and a dim line for the next one.</summary>
    private void DrawNotes(SpriteBatch b)
    {
        int left = this.xPositionOnScreen + 56;
        int top = this.yPositionOnScreen + ContentOffsetY;
        int textWidth = this.NotesTextWidth;
        BookNote[] notes = this.UnlockedNotes();

        this.NotesUpArrow = Rectangle.Empty;
        this.NotesDownArrow = Rectangle.Empty;

        if (notes.Length == 0)
        {
            Utility.drawTextWithShadow(b, Game1.parseText(this.Translation.Get("book.notes.empty"), Game1.smallFont, textWidth), Game1.smallFont, new Vector2(left, top), Color.Gray);
            return;
        }

        int y = top;
        int bottom = top + this.NotesPageHeight;
        int last = this.NotesFirst - 1;
        for (int i = this.NotesFirst; i < notes.Length; i++)
        {
            int height = this.NoteHeight(notes[i].Text, textWidth);
            if (y + height > bottom && i > this.NotesFirst)
                break;

            string text = Game1.parseText(notes[i].Text, Game1.smallFont, textWidth);
            Utility.drawTextWithShadow(b, text, Game1.smallFont, new Vector2(left, y), Game1.textColor);
            y += height;
            b.Draw(Game1.staminaRect, new Rectangle(left, y - 16, textWidth, 2), Color.SaddleBrown * 0.35f);
            last = i;
        }

        // a dim line after the newest note: dots when more notes will come, or the end of the book when every note is there
        if (last == notes.Length - 1 && y + NotesFooterHeight <= bottom)
        {
            bool allNotes = notes.Length == this.Notes.Length;
            Utility.drawTextWithShadow(b, this.Translation.Get(allNotes ? "book.notes.end" : "book.notes.next"), Game1.smallFont, new Vector2(left, y), Color.Gray * 0.7f);
        }

        // arrows when the notes don't all fit
        int arrowX = this.xPositionOnScreen + this.width - 56 - 44;
        if (this.NotesFirst > 0)
        {
            this.NotesUpArrow = new Rectangle(arrowX, top, 44, 48);
            b.Draw(Game1.mouseCursors, this.NotesUpArrow, new Rectangle(421, 459, 11, 12), Color.White);
        }
        if (last < notes.Length - 1)
        {
            this.NotesDownArrow = new Rectangle(arrowX, bottom - 48, 44, 48);
            b.Draw(Game1.mouseCursors, this.NotesDownArrow, new Rectangle(421, 472, 11, 12), Color.White);
        }
    }
}
