using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.BigCraftables;
using StardewValley.GameData.Machines;
using StardewValley.GameData.Objects;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;

namespace MoonlitConfections;

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod
{
    private const string SweetGemBerryQualifiedId = "(O)417";

    /// <summary>How many ticks after pressing the action button a harvest still counts.</summary>
    private const int HarvestWindowTicks = 30;

    /// <summary>The asset name of the ghost's letter stationery, used by letters as [letterbg &lt;name&gt; 0].</summary>
    private string LetterBackgroundAsset = null!;

    /// <summary>The asset name of the sprite sheet with the mod's items.</summary>
    private string ItemsTextureAsset = null!;

    /// <summary>The asset name of the sprite sheet with the mod's machines.</summary>
    private string MachinesTextureAsset = null!;

    /// <summary>The item ID of the Spirit Roaster, the machine which roasts Sweet Gem Berries.</summary>
    private string SpiritRoasterId = null!;

    /// <summary>The item ID of the Gem Cocoa, made by roasting Sweet Gem Berries.</summary>
    private string GemCocoaId = null!;

    /// <summary>The mail ID of the ghost's invitation letter.</summary>
    private string InvitationLetterId = null!;

    /// <summary>The mail ID of the ghost's second letter, which teaches the Spirit Roaster recipe.</summary>
    private string RoasterLetterId = null!;

    /// <summary>The location and tile of a ripe Sweet Gem Berry the player just tried to harvest, if any.</summary>
    private (GameLocation Location, Vector2 Tile)? PendingHarvest;

    /// <summary>The tick when the pending harvest was noted.</summary>
    private int PendingHarvestTick;

    public override void Entry(IModHelper helper)
    {
        string modId = this.ModManifest.UniqueID;
        this.LetterBackgroundAsset = $"Mods/{modId}/LetterBackground";
        this.ItemsTextureAsset = $"Mods/{modId}/Items";
        this.GemCocoaId = $"{modId}_GemCocoa";
        this.MachinesTextureAsset = $"Mods/{modId}/Machines";
        this.SpiritRoasterId = $"{modId}_SpiritRoaster";
        this.InvitationLetterId = $"{modId}_Invitation";
        this.RoasterLetterId = $"{modId}_RoasterLetter";

        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.Player.InventoryChanged += this.OnInventoryChanged;
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
        helper.Events.GameLoop.DayEnding += this.OnDayEnding;
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo(this.LetterBackgroundAsset))
        {
            e.LoadFromModFile<Texture2D>("assets/letter-bg.png", AssetLoadPriority.Medium);
        }
        else if (e.NameWithoutLocale.IsEquivalentTo(this.ItemsTextureAsset))
        {
            e.LoadFromModFile<Texture2D>("assets/items.png", AssetLoadPriority.Medium);
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
        {
            e.Edit(asset => asset.AsDictionary<string, ObjectData>().Data[this.GemCocoaId] = this.CreateGemCocoaData());
        }
        else if (e.NameWithoutLocale.IsEquivalentTo(this.MachinesTextureAsset))
        {
            e.LoadFromModFile<Texture2D>("assets/roaster.png", AssetLoadPriority.Medium);
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/BigCraftables"))
        {
            e.Edit(asset => asset.AsDictionary<string, BigCraftableData>().Data[this.SpiritRoasterId] = this.CreateSpiritRoasterData());
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/CraftingRecipes"))
        {
            // format: ingredients (ID and count pairs)/unused/output ID/is big craftable/unlock conditions
            // "none" means it's learned only when something teaches it; it's added after the game's own recipes
            e.Edit(asset => asset.AsDictionary<string, string>().Data[this.SpiritRoasterId] =
                $"709 10 335 5 382 5 338 1/Home/{this.SpiritRoasterId}/true/none");
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Machines"))
        {
            e.Edit(asset => asset.AsDictionary<string, MachineData>().Data[$"(BC){this.SpiritRoasterId}"] = this.CreateSpiritRoasterMachine());
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/mail"))
        {
            e.Edit(asset =>
            {
                // format: <letter text>[#]<letter title>, where ^ is a line break and @ is the player name
                var mail = asset.AsDictionary<string, string>().Data;
                string style = $"[letterbg {this.LetterBackgroundAsset} 0][textcolor white]";

                mail[this.InvitationLetterId] = $"{style}{this.Helper.Translation.Get("mail.invitation.text")}[#]{this.Helper.Translation.Get("mail.invitation.title")}";

                // %item craftingRecipe attaches the recipe, which the player learns when closing the letter
                mail[this.RoasterLetterId] = $"{style}{this.Helper.Translation.Get("mail.roaster.text")}%item craftingRecipe {this.SpiritRoasterId} %%[#]{this.Helper.Translation.Get("mail.roaster.title")}";
            });
        }
    }

    /// <summary>Schedule the second letter for the morning after the player has read the invitation.</summary>
    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        Farmer player = Game1.player;
        if (player.mailReceived.Contains(this.InvitationLetterId) && !player.hasOrWillReceiveMail(this.RoasterLetterId))
            player.mailForTomorrow.Add(this.RoasterLetterId);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        this.PendingHarvest = null;
    }

    /// <summary>Note the ripe Sweet Gem Berry under the cursor when the player presses the action button.</summary>
    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsPlayerFree || !e.Button.IsActionButton())
            return;

        if (Game1.player.hasOrWillReceiveMail(this.InvitationLetterId))
            return;

        HoeDirt? dirt = this.GetDirt(Game1.currentLocation, e.Cursor.GrabTile);
        if (dirt?.crop is not null && dirt.readyForHarvest() && this.IsSweetGemBerry(dirt.crop))
        {
            this.PendingHarvest = (Game1.currentLocation, e.Cursor.GrabTile);
            this.PendingHarvestTick = Game1.ticks;
        }
    }

    /// <summary>Send the letter when a Sweet Gem Berry enters the inventory from the crop the player just harvested.</summary>
    private void OnInventoryChanged(object? sender, InventoryChangedEventArgs e)
    {
        if (!e.IsLocalPlayer || this.PendingHarvest is not { } pending)
            return;

        if (Game1.ticks - this.PendingHarvestTick > HarvestWindowTicks)
        {
            this.PendingHarvest = null;
            return;
        }

        bool gotBerry = e.Added.Any(item => item.QualifiedItemId == SweetGemBerryQualifiedId)
            || e.QuantityChanged.Any(change => change.Item.QualifiedItemId == SweetGemBerryQualifiedId && change.NewSize > change.OldSize);
        if (!gotBerry)
            return;

        // the crop must be gone or no longer ripe, which tells a harvest from a berry found elsewhere
        HoeDirt? dirt = this.GetDirt(pending.Location, pending.Tile);
        if (dirt?.crop is not null && dirt.readyForHarvest())
            return;

        this.PendingHarvest = null;
        Farmer player = Game1.player;
        if (!player.hasOrWillReceiveMail(this.InvitationLetterId))
        {
            player.mailForTomorrow.Add(this.InvitationLetterId);
            this.Monitor.Log("First Sweet Gem Berry harvest: the invitation letter arrives tomorrow.", LogLevel.Trace);
        }
    }

    /// <summary>Get the item data for the Gem Cocoa.</summary>
    private ObjectData CreateGemCocoaData()
    {
        return new ObjectData
        {
            Name = this.GemCocoaId,
            DisplayName = this.Helper.Translation.Get("item.gem-cocoa.name").ToString(),
            Description = this.Helper.Translation.Get("item.gem-cocoa.description").ToString(),
            Type = "Basic",
            Category = -25, // an ordinary ingredient: the Artisan profession doesn't raise its price
            Price = 500,
            Edibility = -300, // can't be eaten
            Texture = this.ItemsTextureAsset,
            SpriteIndex = 0,

            // keeps it out of random shops and out of the Perfection shipping list
            ExcludeFromRandomSale = true,
            ExcludeFromShippingCollection = true
        };
    }

    /// <summary>Get the item data for the Spirit Roaster.</summary>
    private BigCraftableData CreateSpiritRoasterData()
    {
        return new BigCraftableData
        {
            Name = this.SpiritRoasterId,
            DisplayName = this.Helper.Translation.Get("item.spirit-roaster.name").ToString(),
            Description = this.Helper.Translation.Get("item.spirit-roaster.description").ToString(),
            Price = 0,
            Fragility = 0,
            CanBePlacedIndoors = true,
            CanBePlacedOutdoors = true,
            Texture = this.MachinesTextureAsset,
            SpriteIndex = 0
        };
    }

    /// <summary>Get the machine rules for the Spirit Roaster: 1 Sweet Gem Berry becomes 5 Gem Cocoa in 2 days.</summary>
    private MachineData CreateSpiritRoasterMachine()
    {
        return new MachineData
        {
            // the second sprite shows the cauldron lit while it works
            ShowNextIndexWhileWorking = true,
            OutputRules = new List<MachineOutputRule>
            {
                new MachineOutputRule
                {
                    Id = "RoastSweetGemBerry",
                    DaysUntilReady = 2,
                    Triggers = new List<MachineOutputTriggerRule>
                    {
                        new MachineOutputTriggerRule
                        {
                            Id = "SweetGemBerry",
                            RequiredItemId = SweetGemBerryQualifiedId,
                            RequiredCount = 1
                        }
                    },
                    OutputItem = new List<MachineItemOutput>
                    {
                        new MachineItemOutput
                        {
                            Id = "GemCocoa",
                            ItemId = $"(O){this.GemCocoaId}",
                            MinStack = 5,
                            MaxStack = 5,
                            Quality = 0 // the quality of the berry has no effect
                        }
                    }
                }
            }
        };
    }

    private bool IsSweetGemBerry(Crop crop)
    {
        return ItemRegistry.QualifyItemId(crop.indexOfHarvest.Value) == SweetGemBerryQualifiedId;
    }

    /// <summary>The tilled soil at a tile, in the ground or in a garden pot.</summary>
    private HoeDirt? GetDirt(GameLocation location, Vector2 tile)
    {
        if (location.terrainFeatures.TryGetValue(tile, out TerrainFeature? feature) && feature is HoeDirt dirt)
            return dirt;
        if (location.objects.TryGetValue(tile, out StardewValley.Object? obj) && obj is IndoorPot pot)
            return pot.hoeDirt.Value;
        return null;
    }
}
