using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData;
using StardewValley.GameData.Objects;
using StardewValley.GameData.Powers;
using StardewValley.GameData.Shops;

namespace StringsOfTheValley;

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod
{
    /*
     * This code has never been compiled or run.
     * "NOT VERIFIED" marks game APIs which weren't confirmed in the documentation.
     */

    private string TextureAssetName = null!;
    private string BrokenHarpId = null!;
    private string RepairedHarpId = null!;
    private string HarpBookId = null!;
    private string LetterId = null!;
    private string HarpDeliveredKey = null!;
    private string LetterSentKey = null!;

    /// <summary>Whether the harp still needs to be delivered to the current player.</summary>
    private bool IsHarpPending;

    /// <summary>Whether the full inventory was already logged today.</summary>
    private bool LoggedFullInventory;

    /// <summary>Whether the player had learned the Harp Mender power at the last check, or null if no save is loaded.</summary>
    private bool? KnewHarpMending;

    private HarpPerformance Performance = null!;

    public override void Entry(IModHelper helper)
    {
        string modId = this.ModManifest.UniqueID;
        this.TextureAssetName = $"Mods/{modId}/Items";
        this.BrokenHarpId = $"{modId}_BrokenHarp";
        this.RepairedHarpId = $"{modId}_RepairedHarp";
        this.HarpBookId = $"{modId}_Book_HarpMender";
        this.LetterId = $"{modId}_JojaApology";
        this.HarpDeliveredKey = $"{modId}/HarpDelivered";
        this.LetterSentKey = $"{modId}/LetterSent";

        this.Performance = new HarpPerformance(modId, helper.DirectoryPath, this.Monitor);

        helper.Events.Player.Warped += this.OnWarped;
        helper.Events.GameLoop.DayEnding += this.OnDayEnding;
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
        helper.Events.GameLoop.DayStarted += this.OnDayStarted;
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        helper.Events.GameLoop.OneSecondUpdateTicked += this.OnOneSecondUpdateTicked;
        helper.Events.GameLoop.ReturnedToTitle += this.OnReturnedToTitle;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo(this.TextureAssetName))
            e.LoadFromModFile<Texture2D>("assets/items.png", AssetLoadPriority.Medium);

        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
        {
            e.Edit(asset =>
            {
                IDictionary<string, ObjectData> data = asset.AsDictionary<string, ObjectData>().Data;
                data[this.BrokenHarpId] = this.CreateHarpData(this.BrokenHarpId, "item.broken-harp", spriteIndex: 0);
                data[this.RepairedHarpId] = this.CreateHarpData(this.RepairedHarpId, "item.repaired-harp", spriteIndex: 1);
                data[this.HarpBookId] = this.CreateHarpBookData();
            });
        }

        else if (e.NameWithoutLocale.IsEquivalentTo("Data/AudioChanges"))
            e.Edit(asset => this.Performance.AddAudioCues(asset.AsDictionary<string, AudioCueData>().Data));

        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
            e.Edit(asset => this.AddBookToShop(asset.AsDictionary<string, ShopData>().Data));

        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Powers"))
            e.Edit(asset => this.AddPower(asset.AsDictionary<string, PowersData>().Data));

        // NameWithoutLocale also matches the translated assets (e.g. Data/Events/Mountain.pt-BR). The edit is
        // late so it also covers keys added or changed by other mods at an earlier priority.
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Events/Mountain"))
            e.Edit(asset => this.RequireHarpForDuet(asset.AsDictionary<string, string>().Data), AssetEditPriority.Late);

        else if (e.NameWithoutLocale.IsEquivalentTo("Data/mail"))
        {
            e.Edit(asset =>
            {
                // format: <letter text>[#]<letter title>, where ^ is a line break and @ is the player name
                asset.AsDictionary<string, string>().Data[this.LetterId] =
                    $"{this.Helper.Translation.Get("mail.joja-apology.text")}[#]{this.Helper.Translation.Get("mail.joja-apology.title")}";
            });
        }
    }

    /// <summary>Make Abigail's 4-heart mountain event also require the Repaired Harp in the inventory.</summary>
    /// <remarks>
    /// This only adds a precondition to the event's key; the scripts and other preconditions are kept as they
    /// are, including changes by other mods. The event ID doesn't change, so players who already saw it aren't
    /// affected. Every conditional key for event 2 is edited, in case another mod changed its preconditions.
    ///
    /// Sources: the "GameStateQuery" precondition
    /// (https://stardewvalleywiki.com/Modding:Migrate_to_Stardew_Valley_1.6) and PLAYER_HAS_ITEM, which counts
    /// items in the inventory and accepts qualified IDs
    /// (https://stardewvalleywiki.com/Modding:Game_state_queries).
    /// NOT VERIFIED: when the game checks preconditions.
    ///
    /// No cache invalidation is needed: the edit never changes during a session, and the query itself is
    /// what checks the inventory.
    /// </remarks>
    private void RequireHarpForDuet(IDictionary<string, string> events)
    {
        string precondition = $"GameStateQuery PLAYER_HAS_ITEM Current (O){this.RepairedHarpId}";

        // "2/..." is event 2 with preconditions; a key without a slash isn't a conditional event
        List<string> keys = events.Keys
            .Where(key => key.StartsWith("2/", StringComparison.Ordinal))
            .ToList();

        if (keys.Count == 0)
        {
            // change nothing: the event may have been removed or replaced by another mod
            this.Monitor.Log("Couldn't find Abigail's mountain event (ID 2), so it won't require the Repaired Harp.", LogLevel.Warn);
            return;
        }

        foreach (string key in keys)
        {
            if (key.Contains(precondition))
                continue;

            string newKey = $"{key.TrimEnd('/')}/{precondition}";
            if (events.ContainsKey(newKey))
            {
                this.Monitor.Log($"Couldn't add the harp requirement to the event '{key}' because the new key already exists.", LogLevel.Warn);
                continue;
            }

            string script = events[key];
            events.Remove(key);
            events.Add(newKey, script);
            this.Monitor.Log($"Added the Repaired Harp requirement to the event '{key}'.", LogLevel.Trace);
        }
    }

    /// <summary>Get the item data for one of the harps.</summary>
    private ObjectData CreateHarpData(string id, string translationPrefix, int spriteIndex)
    {
        return new ObjectData
        {
            Name = id,
            DisplayName = this.Helper.Translation.Get($"{translationPrefix}.name").ToString(),
            Description = this.Helper.Translation.Get($"{translationPrefix}.description").ToString(),
            Type = "Basic",
            Category = 0,
            Price = 0,
            Texture = this.TextureAssetName,
            SpriteIndex = spriteIndex,

            // NOT VERIFIED: property type is assumed to be a list of strings (the tags themselves are documented)
            ContextTags = new List<string> { "not_giftable", "prevent_loss_on_death" },

            // Data/Objects fields documented at https://stardewvalleywiki.com/Modding:Objects
            // (the C# property names are assumed to match the documented field names until the first build).
            // CanBeTrashed also controls shipping, according to that page.
            // It does NOT block selling to shops. NOT VERIFIED: whether any shop would buy the harp,
            // and whether the player can still drop it on the ground.
            CanBeTrashed = false,
            CanBeGivenAsGift = false,
            ExcludeFromRandomSale = true,
            ExcludeFromShippingCollection = true
        };
    }

    /// <summary>Get the item data for the book which teaches the Harp Mender power.</summary>
    private ObjectData CreateHarpBookData()
    {
        /*
         * Set up like the vanilla power books, so the game's own book reading handles it. In the vanilla data
         * (exported from a game install), they use category -102, type "asdf", edibility -300 and the
         * "book_item" tag, and each power's key and PLAYER_STAT condition use the book's item ID.
         *
         * NOT VERIFIED (inference): that the game treats a mod's book the same way and records a stat named
         * after its item ID. The ID contains "_Book_": all vanilla power book IDs start with "Book_", and the
         * book mods which were reviewed (More Books and Button's Extra Books) have "_Book_" in their IDs and
         * use the same category, type and "book_item" tag. That isn't a guarantee, and we don't know whether
         * the game relies on the ID. See the fallback section in TESTING.md.
         *
         * No "book_xp_*" tag is added. NOT VERIFIED: that this means no XP on the first reading.
         */
        return new ObjectData
        {
            Name = this.HarpBookId,
            DisplayName = this.Helper.Translation.Get("item.harp-book.name").ToString(),
            Description = this.Helper.Translation.Get("item.harp-book.description").ToString(),
            Type = "asdf",
            Category = -102,
            Edibility = -300,
            Price = 1000, // base sell value, within the vanilla range; the purchase price is set in the shop entry
            Texture = this.TextureAssetName,
            SpriteIndex = 2,
            ContextTags = new List<string> { "color_cyan", "book_item" },

            // unlike vanilla books: only sold through our shop entry, and doesn't affect Perfection
            ExcludeFromRandomSale = true,
            ExcludeFromShippingCollection = true
        };
    }

    /// <summary>Sell the book at the Bookseller until the current player has read it.</summary>
    private void AddBookToShop(IDictionary<string, ShopData> shops)
    {
        // NOT VERIFIED: that the Bookseller's menu includes every matching entry in this shop on every visit
        if (!shops.TryGetValue("Bookseller", out ShopData? shop))
        {
            this.Monitor.Log("Couldn't find the 'Bookseller' shop, so the harp book won't be sold.", LogLevel.Warn);
            return;
        }

        // NOT VERIFIED: the C# model and enum names (the data fields are documented)
        shop.Items.Add(new ShopItemData
        {
            Id = this.HarpBookId,
            ItemId = $"(O){this.HarpBookId}",
            Price = 5000,
            ApplyProfitMargins = false,      // don't scale with the save's profit margin
            IgnoreShopPriceModifiers = true, // don't apply the shop's price modifiers
            AvailableStock = 1,
            AvailableStockLimit = LimitedStockMode.Player,
            Condition = $"!PLAYER_STAT Current {this.HarpBookId} 1"
        });
    }

    /// <summary>Add the Harp Mender entry to the Powers tab.</summary>
    private void AddPower(IDictionary<string, PowersData> powers)
    {
        // like vanilla power books, the entry's key and stat are the book's item ID
        // NOT VERIFIED: the C# model name and the TexturePosition type (the data fields are documented)
        powers[this.HarpBookId] = new PowersData
        {
            DisplayName = this.Helper.Translation.Get("power.harp-mender.name").ToString(),
            Description = this.Helper.Translation.Get("power.harp-mender.description").ToString(),
            TexturePath = this.TextureAssetName,
            TexturePosition = new Point(48, 0),
            UnlockedCondition = $"PLAYER_STAT Current {this.HarpBookId} 1"
        };
    }

    /// <summary>Whether the current player has read the harp book.</summary>
    private bool HasLearnedHarpMending()
    {
        return Game1.player.stats.Get(this.HarpBookId) > 0;
    }

    /// <summary>Handle the held harp, and stop the game from reading an extra copy of the harp book.</summary>
    /// <remarks>
    /// The first reading is left to the game. Reading a vanilla power book again usually grants XP
    /// (https://stardewvalleywiki.com/Books), but an extra copy of this one must stay unused. So once the power
    /// is learned, the action button is suppressed while the book is held, which also blocks other action button
    /// interactions until the player selects something else. Suppressing stops the game from handling the press:
    /// https://stardewvalleywiki.com/Modding:Modder_Guide/APIs/Input.
    ///
    /// NOT VERIFIED: that the action button is the only way to read a held book, and that IsActionButton()
    /// matches every mouse, keyboard and controller binding which does.
    /// </remarks>
    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        // IsPlayerFree rather than CanPlayerMove: the player can't move while performing
        if (!Context.IsWorldReady || !Context.IsPlayerFree)
            return;

        if (e.Button.IsUseToolButton())
            this.UseHarp(e.Button);

        if (!e.Button.IsActionButton())
            return;

        if (Game1.player.CurrentItem?.QualifiedItemId == $"(O){this.HarpBookId}" && this.HasLearnedHarpMending())
            this.Helper.Input.Suppress(e.Button);
    }

    /// <summary>Handle the use tool button while a harp is selected: repair it, or start or stop a song.</summary>
    /// <remarks>
    /// This is the left mouse button on PC by default, so the action button keeps interacting with the world.
    /// </remarks>
    private void UseHarp(SButton button)
    {
        Farmer player = Game1.player;
        string? heldId = player.CurrentItem?.QualifiedItemId;
        bool isBroken = heldId == $"(O){this.BrokenHarpId}";
        if (!isBroken && heldId != $"(O){this.RepairedHarpId}")
            return;

        // leave clicks on the toolbar and other on-screen menus to the game
        // NOT VERIFIED: onScreenMenus, isWithinBounds and the UI-scaled mouse position
        if (button is SButton.MouseLeft or SButton.MouseRight
            && Game1.onScreenMenus.Any(menu => menu.isWithinBounds(Game1.getMouseX(true), Game1.getMouseY(true))))
            return;

        if (this.Performance.IsActive)
        {
            this.Helper.Input.Suppress(button);
            this.Performance.Stop();
            return;
        }

        // don't interrupt another action, or animate in a pose where the frames don't fit
        // NOT VERIFIED: UsingTool, isRidingHorse, swimming and IsSitting
        if (!Context.CanPlayerMove || player.UsingTool || player.isRidingHorse() || player.swimming.Value || player.IsSitting())
            return;

        this.Helper.Input.Suppress(button);

        if (isBroken)
        {
            if (!this.HasLearnedHarpMending())
            {
                Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("message.cannot-repair").ToString()));
                return;
            }

            // replace the harp in the same inventory slot
            // NOT VERIFIED: CurrentToolIndex is the selected slot
            player.Items[player.CurrentToolIndex] = ItemRegistry.Create($"(O){this.RepairedHarpId}");
            Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("message.repaired").ToString()));
        }

        this.Performance.Start($"(O){this.RepairedHarpId}");
    }

    private void OnWarped(object? sender, WarpedEventArgs e)
    {
        if (e.IsLocalPlayer)
            this.Performance.Stop(keepDirection: false);
    }

    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        this.Performance.Stop();
    }

    /// <summary>Remember whether the power was already learned, so no message is shown for it on load.</summary>
    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        this.KnewHarpMending = this.HasLearnedHarpMending();
    }

    /// <summary>Show a message when the player learns the power during play.</summary>
    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        this.Performance.Update();

        if (this.KnewHarpMending is null || !Context.IsWorldReady || !e.IsMultipleOf(15))
            return;

        bool knowsNow = this.HasLearnedHarpMending();
        if (knowsNow && this.KnewHarpMending == false)
            Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("message.learned").ToString()));

        this.KnewHarpMending = knowsNow;
    }

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        this.SendLetterOnce();

        this.LoggedFullInventory = false;
        this.IsHarpPending = !Game1.player.modData.ContainsKey(this.HarpDeliveredKey);
        this.TryDeliverHarp();
    }

    private void OnOneSecondUpdateTicked(object? sender, OneSecondUpdateTickedEventArgs e)
    {
        // retry after a full inventory, once the player can act again
        if (this.IsHarpPending && Context.IsPlayerFree)
            this.TryDeliverHarp();
    }

    private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
    {
        this.Performance.Reset();
        this.IsHarpPending = false;
        this.KnewHarpMending = null;
    }

    /// <summary>Put the Joja letter in the mailbox, the first time the save is played with this mod.</summary>
    private void SendLetterOnce()
    {
        Farmer player = Game1.player;
        if (player.modData.ContainsKey(this.LetterSentKey))
            return;

        // NOT VERIFIED: adding directly to the mailbox makes the letter available the same day
        if (!player.hasOrWillReceiveMail(this.LetterId))
            player.mailbox.Add(this.LetterId);

        player.modData[this.LetterSentKey] = "true";
    }

    /// <summary>Add the broken harp to the inventory if it's pending and there's room for it.</summary>
    private void TryDeliverHarp()
    {
        if (!this.IsHarpPending || !Context.IsWorldReady)
            return;

        Farmer player = Game1.player;
        bool hasHarp = player.Items.Any(item =>
            item?.QualifiedItemId == $"(O){this.BrokenHarpId}"
            || item?.QualifiedItemId == $"(O){this.RepairedHarpId}"
        );

        if (!hasHarp)
        {
            // NOT VERIFIED: addItemToInventoryBool returns false, without taking the item, if there's no room
            if (!player.addItemToInventoryBool(ItemRegistry.Create($"(O){this.BrokenHarpId}")))
            {
                if (!this.LoggedFullInventory)
                {
                    this.Monitor.Log("Your inventory is full. Free a slot to receive the Broken Harp.", LogLevel.Info);
                    this.LoggedFullInventory = true;
                }
                return;
            }
        }

        // modData and the inventory are written by the same save, so they stay consistent
        player.modData[this.HarpDeliveredKey] = "true";
        this.IsHarpPending = false;
    }
}
