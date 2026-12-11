using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData;
using StardewValley.GameData.Buffs;
using StardewValley.GameData.BigCraftables;
using StardewValley.GameData.Machines;
using StardewValley.GameData.Objects;
using StardewValley.GameData.Shops;
using StardewValley.Delegates;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;

namespace MoonlitConfections;

/// <summary>The mod entry point.</summary>
internal sealed partial class ModEntry : Mod
{
    private const string SweetGemBerryQualifiedId = "(O)417";

    /// <summary>How many ticks after pressing the action button a harvest still counts.</summary>
    private const int HarvestWindowTicks = 30;

    /// <summary>The asset name of the ghost's letter stationery, used by letters as [letterbg &lt;name&gt; 0].</summary>
    private string LetterBackgroundAsset = null!;

    /// <summary>The asset name of the sprite sheet with the mod's items.</summary>
    private string ItemsTextureAsset = null!;

    /// <summary>The item IDs of the Tier I chocolates.</summary>
    private string MoonlitBarId = null!;
    private string PhantomTruffleId = null!;
    private string HoneyWispId = null!;
    private string MidnightHeartId = null!;

    /// <summary>The item ID of the Moonlit Recipe Book, the ghost's book of recipes and notes.</summary>
    private string RecipeBookId = null!;
    private string TwilightSparkId = null!;
    private string EclipseEssenceId = null!;
    private string MemoryEmberId = null!;

    /// <summary>The item IDs of the Tier II chocolates.</summary>
    private string AutumnEmberId = null!;
    private string DawnMochaId = null!;

    /// <summary>The item IDs of the Tier III chocolates.</summary>
    private string StarlitPralineId = null!;
    private string AncientReverieId = null!;

    /// <summary>The item IDs of the Tier IV fillings of the Moonlit Crown.</summary>
    private string MemoryBeginningsId = null!;
    private string HeartJourneyId = null!;
    private string CrownMasteryId = null!;
    private string MoonlitCrownId = null!;

    /// <summary>The Moonlit Crown with its type in front, like <c>(O)br93.MoonlitConfections_MoonlitCrown</c>, built once.</summary>
    private string MoonlitCrownQualifiedId = null!;

    /// <summary>The key in the player's save which says the ingredients of the Moonlit Crown were once all together in the backpack.</summary>
    private string CrownReadyKey = null!;

    /// <summary>The save keys of the tier unlocks, by tier (Tier II to IV), built once.</summary>
    private readonly string[] UnlockKeys = new string[5];

    /// <summary>The save keys of how many times each recipe was made, by item, built the first time each is needed.</summary>
    private readonly Dictionary<string, string> MadeKeys = new();

    /// <summary>The gentle ghost which floats in the current place, if there is one.</summary>
    private GentleGhost? Ghost;
    private Texture2D? GhostTexture;

    /// <summary>The asset name of the sprite sheet with the mod's machines.</summary>
    private string MachinesTextureAsset = null!;

    /// <summary>The item ID of the Spirit Roaster, the machine which roasts Sweet Gem Berries.</summary>
    private string SpiritRoasterId = null!;

    /// <summary>The item ID of the Chocolatier Table, where the chocolates are made.</summary>
    private string ChocolatierTableId = null!;

    /// <summary>The item ID of the Gem Cocoa, made by roasting Sweet Gem Berries.</summary>
    private string GemCocoaId = null!;

    /// <summary>The mail ID of the ghost's invitation letter.</summary>
    private string InvitationLetterId = null!;

    /// <summary>The mail ID of the ghost's second letter, which teaches the Spirit Roaster recipe.</summary>
    private string RoasterLetterId = null!;

    /// <summary>The table showing its floating truffle, and the tick when it stops.</summary>
    private StardewValley.Object? OrbTable;
    private int OrbEndTick;

    /// <summary>The table which shows the floating truffle as soon as the minigame closes.</summary>
    private StardewValley.Object? OrbPending;

    /// <summary>The mail ID of the ghost's third letter, which points the player to the Traveling Cart.</summary>
    private string WorkshopLetterId = null!;

    /// <summary>The shop ID of the Traveling Cart.</summary>
    private const string TravelingCartShopId = "Traveler";

    /// <summary>The game state queries which decide when the Traveling Cart sells the table and its recipe.</summary>
    private string ShowTableQuery = null!;
    private string ShowTableRecipeQuery = null!;

    /// <summary>The location and tile of a ripe Sweet Gem Berry the player just tried to harvest, if any.</summary>
    private (GameLocation Location, Vector2 Tile)? PendingHarvest;

    /// <summary>How long the floating truffle shows over the table after a Quick Craft (8 seconds).</summary>
    private const int OrbDurationTicks = 480;

    /// <summary>How close the player must be to a gentle ghost to touch it, in pixels (2.5 tiles).</summary>
    private const int GhostTouchDistance = 160;

    /// <summary>A Tier IV recipe with a score below this makes nothing (40%).</summary>
    private const double CrownFailScore = 0.40;

    /// <summary>How many in-game minutes making a chocolate takes, by tier (Tier I is the first). Make and Quick Craft take the same time. With the minigame the clock only moves after the song.</summary>
    private static readonly int[] MinutesByTier = { 0, 20, 40, 60, 120 };

    /// <summary>How many in-game minutes making a chocolate of a recipe takes.</summary>
    private static int MinutesFor(ChocolateEntry entry) => MinutesByTier[entry.Tier];

    /// <summary>The songs of the minigame, as the file name (without extension) and the name used in the audio cue ID.</summary>
    private static readonly (string File, string Name)[] Songs =
    {
        ("moonlit-bar", "MoonlitBar"),
        ("phantom-truffle", "PhantomTruffle"),
        ("honey-wisp", "HoneyWisp"),
        ("midnight-heart", "MidnightHeart"),
        ("autumn-ember", "AutumnEmber"),
        ("dawn-mocha", "DawnMocha"),
        ("starlit-praline", "StarlitPraline"),
        ("ancient-reverie", "AncientReverie"),
        ("memory-of-beginnings", "MemoryOfBeginnings"),
        ("heart-of-the-journey", "HeartOfTheJourney"),
        ("crown-of-mastery", "CrownOfMastery"),
        ("moonlit-crown", "MoonlitCrown")
    };

    /// <summary>The audio cue IDs of the soft sounds of the minigame, and the file of each.</summary>
    private (string Cue, string File)[] SoundCues => new[]
    {
        ($"{this.ModManifest.UniqueID}_HitPerfect", "hit-perfect.wav"),
        ($"{this.ModManifest.UniqueID}_HitGood", "hit-good.wav"),
        ($"{this.ModManifest.UniqueID}_Miss", "miss.wav")
    };

    /// <summary>Get the audio cue ID of a song.</summary>
    private string SongCueId(string name) => $"{this.ModManifest.UniqueID}_Song_{name}";

    /// <summary>Whether the inspiration notice of the first chocolate still has to be shown.</summary>
    private bool InspirationPending;

    /// <summary>The tick when the pending harvest was noted.</summary>
    private int PendingHarvestTick;

    public override void Entry(IModHelper helper)
    {
        string modId = this.ModManifest.UniqueID;
        this.LetterBackgroundAsset = $"Mods/{modId}/LetterBackground";
        this.ItemsTextureAsset = $"Mods/{modId}/Items";
        this.GemCocoaId = $"{modId}_GemCocoa";
        this.MoonlitBarId = $"{modId}_MoonlitBar";
        this.PhantomTruffleId = $"{modId}_PhantomTruffle";
        this.HoneyWispId = $"{modId}_HoneyWisp";
        this.MidnightHeartId = $"{modId}_MidnightHeart";
        this.RecipeBookId = $"{modId}_RecipeBook";
        this.TwilightSparkId = $"{modId}_TwilightSpark";
        this.EclipseEssenceId = $"{modId}_EclipseEssence";
        this.MemoryEmberId = $"{modId}_MemoryEmber";
        this.AutumnEmberId = $"{modId}_AutumnEmber";
        this.DawnMochaId = $"{modId}_DawnMocha";
        this.StarlitPralineId = $"{modId}_StarlitPraline";
        this.AncientReverieId = $"{modId}_AncientReverie";
        this.MemoryBeginningsId = $"{modId}_MemoryOfBeginnings";
        this.HeartJourneyId = $"{modId}_HeartOfTheJourney";
        this.CrownMasteryId = $"{modId}_CrownOfMastery";
        this.MoonlitCrownId = $"{modId}_MoonlitCrown";
        this.MoonlitCrownQualifiedId = $"(O){this.MoonlitCrownId}";

        // the keys of the save, built once, since they are read often
        this.CrownGivenKey = $"{modId}/CrownGiven";
        this.CrownReadyKey = $"{modId}/CrownReady";
        this.NotesNotifiedKey = $"{modId}/NotesNotified";
        this.NotesSeenKey = $"{modId}/NotesSeen";
        this.BookPendingKey = $"{modId}/BookPendingDay";
        this.BookReceivedKey = $"{modId}/BookReceived";
        this.TableBoughtKey = $"{modId}/TableBought";
        for (int tier = 0; tier < this.UnlockKeys.Length; tier++)
            this.UnlockKeys[tier] = $"{modId}/Unlocked/{tier}";
        this.MachinesTextureAsset = $"Mods/{modId}/Machines";
        this.SpiritRoasterId = $"{modId}_SpiritRoaster";
        this.ChocolatierTableId = $"{modId}_ChocolatierTable";
        this.InvitationLetterId = $"{modId}_Invitation";
        this.RoasterLetterId = $"{modId}_RoasterLetter";
        this.WorkshopLetterId = $"{modId}_WorkshopLetter";
        this.InitFestival(modId);
        this.InitEnding(modId);
        this.InitHearts(modId);

        this.ShowTableQuery = $"{modId}_ShowTable";
        this.ShowTableRecipeQuery = $"{modId}_ShowTableRecipe";
        GameStateQuery.Register(this.ShowTableQuery, this.CheckShowTable);
        GameStateQuery.Register(this.ShowTableRecipeQuery, this.CheckShowTableRecipe);

        helper.ConsoleCommands.Add("moonlit_ghost", "Makes a gentle ghost appear two tiles in front of you. Optionally say which material it leaves: twilight, eclipse or memory. Without it, the material of the Mines floor you are on.", this.OnGhostCommand);
        helper.ConsoleCommands.Add("moonlit_ghost_floors", "Shows the Mines floor of the gentle ghost of each area today, whether you reached the area and whether the ghost was collected or lost. Say 'reset' to make today's ghosts wait again.", this.OnGhostFloorsCommand);
        helper.ConsoleCommands.Add("moonlit_minigame", "Opens the rhythm minigame of one of the songs: moonlit-bar, phantom-truffle, honey-wisp, midnight-heart, autumn-ember, dawn-mocha, starlit-praline, ancient-reverie, memory-of-beginnings, heart-of-the-journey, crown-of-mastery or moonlit-crown.", this.OnMinigameCommand);
        for (int tier = 1; tier <= 4; tier++)
        {
            int giveTier = tier;
            helper.ConsoleCommands.Add($"moonlit_give_tier{tier}", $"Adds to your backpack every ingredient to make each recipe of Tier {tier} once{(tier == 4 ? " (not the Moonlit Crown, see moonlit_give_crown)" : "")}. It's the mod's own test command.", (command, args) => this.OnGiveCommand(giveTier));
        }
        helper.ConsoleCommands.Add("moonlit_give_crown", "Adds to your backpack every ingredient to make the Moonlit Crown once, with the fillings in Gold quality. It's the mod's own test command.", (command, args) => this.OnGiveCommand(0));
        this.RegisterTestCommands(helper);
        helper.ConsoleCommands.Add("moonlit_festival", "Puts the ghost's letter for the Dance of the Moonlight Jellies in the mailbox and turns on the festival friendship bonus today (40 points from each villager who talks to you, once each), without spending a Midnight Heart. It's the mod's own test command.", this.OnFestivalCommand);
        helper.ConsoleCommands.Add("moonlit_ending", "Takes you to the Beach and plays the final scene with the Old Mariner, whether or not the Moonlit Crown was given. It's the mod's own test command.", this.OnEndingCommand);
        helper.ConsoleCommands.Add("moonlit_hearts_almost", "Marks all the villagers but the first one as having got one of their chocolates, to test the last gift and the achievement Every Heart Given. It's the mod's own test command.", this.OnHeartsAlmostCommand);
        helper.ConsoleCommands.Add("moonlit_hearts_reset", "Clears the villagers marked for Every Heart Given and the bonus given, and takes the achievement away. It's the mod's own test command.", this.OnHeartsResetCommand);
        helper.ConsoleCommands.Add("moonlit_shop", "Opens the Traveling Cart shop wherever you are, to test what it sells.", this.OnShopCommand);

        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.Player.InventoryChanged += this.OnInventoryChanged;
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        helper.Events.GameLoop.DayEnding += this.OnDayEnding;
        helper.Events.GameLoop.DayStarted += (_, _) =>
        {
            this.OnDayStartedFestival();
            this.StartEndingWatch();
            this.StartHeartsDay();
        };
        helper.Events.Display.MenuChanged += this.OnMenuChanged;
        helper.Events.Display.RenderedWorld += this.OnRenderedWorld;
        helper.Events.Player.Warped += this.OnWarped;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => MinigameMenu.RestoreMusicVolume();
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
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/AudioChanges"))
        {
            e.Edit(asset =>
            {
                var cues = asset.AsDictionary<string, AudioCueData>().Data;
                foreach ((string file, string name) in Songs)
                {
                    cues[this.SongCueId(name)] = new AudioCueData
                    {
                        Id = this.SongCueId(name),
                        FilePaths = new List<string> { Path.Combine(this.Helper.DirectoryPath, "assets", "music", $"{file}.ogg") },
                        Category = "Sound", // follows the sound volume, and doesn't depend on the background music
                        StreamedVorbis = true, // read from the disk while playing, so the songs don't take memory
                        Looped = false
                    };
                }

                // the short sounds are small, so they are loaded in memory
                foreach ((string cue, string file) in this.SoundCues)
                {
                    cues[cue] = new AudioCueData
                    {
                        Id = cue,
                        FilePaths = new List<string> { Path.Combine(this.Helper.DirectoryPath, "assets", "sounds", file) },
                        Category = "Sound",
                        StreamedVorbis = false,
                        Looped = false
                    };
                }
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/NPCGiftTastes"))
        {
            // the Moonlit Crown and the Midnight Heart are loved by every villager who has gift tastes, which are the ones the game lets you give gifts to
            e.Edit(asset =>
            {
                var tastes = asset.AsDictionary<string, string>().Data;
                foreach (string name in tastes.Keys.Where(key => !key.StartsWith("Universal_")).ToList())
                {
                    string[] fields = tastes[name].Split('/');
                    if (fields.Length < 2)
                        continue;

                    // the chocolates this villager loves on their own, besides the Crown and the Midnight Heart
                    string own = string.Join(" ", LovedChocolates(name).Select(this.ChocolateIdFor));
                    fields[1] = $"{fields[1].Trim()} {this.MoonlitCrownId} {this.MidnightHeartId} {own}".Trim();
                    tastes[name] = string.Join("/", fields);
                }
            });
        }
        else if (e.NameWithoutLocale.BaseName.StartsWith("Characters/Dialogue/") && this.HasGiftTastes(e.NameWithoutLocale.BaseName.Substring("Characters/Dialogue/".Length)))
        {
            // what a villager says when given the Moonlit Crown: one of two lines, on a birthday too
            e.Edit(asset =>
            {
                var dialogue = asset.AsDictionary<string, string>().Data;
                string line = $"$c 0.5#{this.Helper.Translation.Get("gift.crown.1")}#{this.Helper.Translation.Get("gift.crown.2")}";
                dialogue[$"AcceptGift_(O){this.MoonlitCrownId}"] = line;
                dialogue[$"AcceptBirthdayGift_(O){this.MoonlitCrownId}"] = line;

                // what this villager says when given a chocolate they love: one own line for each, on a birthday too
                string npc = e.NameWithoutLocale.BaseName.Substring("Characters/Dialogue/".Length);
                foreach (string chocolate in LovedChocolates(npc))
                {
                    string own = this.Helper.Translation.Get($"gift.{npc.ToLowerInvariant()}.{chocolate}");
                    string id = this.ChocolateIdFor(chocolate);
                    dialogue[$"AcceptGift_(O){id}"] = own;
                    dialogue[$"AcceptBirthdayGift_(O){id}"] = own;
                }
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
        {
            e.Edit(asset =>
            {
                var objects = asset.AsDictionary<string, ObjectData>().Data;
                objects[this.GemCocoaId] = this.CreateGemCocoaData();
                objects[this.MoonlitBarId] = this.CreateChocolateData(this.MoonlitBarId, "moonlit-bar", price: 780, spriteIndex: 1, edibility: 48);
                objects[this.PhantomTruffleId] = this.CreateChocolateData(this.PhantomTruffleId, "phantom-truffle", price: 813, spriteIndex: 2, edibility: 12,
                    buff: new BuffAttributesData { Speed = 1 }, buffMinutes: 5);
                objects[this.HoneyWispId] = this.CreateChocolateData(this.HoneyWispId, "honey-wisp", price: 780, spriteIndex: 3, edibility: 12,
                    buff: new BuffAttributesData { LuckLevel = 2 }, buffMinutes: 6);
                objects[this.MidnightHeartId] = this.CreateChocolateData(this.MidnightHeartId, "midnight-heart", price: 780, spriteIndex: 4, edibility: -300);
                objects[this.AutumnEmberId] = this.CreateChocolateData(this.AutumnEmberId, "autumn-ember", price: 1600, spriteIndex: 9, edibility: 80,
                    buff: new BuffAttributesData { Defense = 3 }, buffMinutes: 7);
                objects[this.DawnMochaId] = this.CreateChocolateData(this.DawnMochaId, "dawn-mocha", price: 1800, spriteIndex: 10, edibility: 20,
                    buff: new BuffAttributesData { Speed = 2, FarmingLevel = 1 }, buffMinutes: 7);
                objects[this.StarlitPralineId] = this.CreateChocolateData(this.StarlitPralineId, "starlit-praline", price: 3200, spriteIndex: 11, edibility: 120,
                    buff: new BuffAttributesData { LuckLevel = 2 }, buffMinutes: 10);
                objects[this.AncientReverieId] = this.CreateChocolateData(this.AncientReverieId, "ancient-reverie", price: 3600, spriteIndex: 12, edibility: 40,
                    buff: new BuffAttributesData { MiningLevel = 1, ForagingLevel = 1 }, buffMinutes: 10);
                objects[this.MemoryBeginningsId] = this.CreateChocolateData(this.MemoryBeginningsId, "memory-of-beginnings", price: 5500, spriteIndex: 13, edibility: 100,
                    buff: new BuffAttributesData { LuckLevel = 3, ForagingLevel = 2 }, buffMinutes: 10);
                objects[this.HeartJourneyId] = this.CreateChocolateData(this.HeartJourneyId, "heart-of-the-journey", price: 6500, spriteIndex: 14, edibility: 200,
                    buff: new BuffAttributesData { Defense = 4, MaxStamina = 20 }, buffMinutes: 10);
                objects[this.CrownMasteryId] = this.CreateChocolateData(this.CrownMasteryId, "crown-of-mastery", price: 8000, spriteIndex: 15, edibility: 150,
                    buff: new BuffAttributesData { FarmingLevel = 1, FishingLevel = 1, MiningLevel = 1, ForagingLevel = 1, LuckLevel = 1 }, buffMinutes: 10);
                // the Moonlit Crown is only a gift: nobody can eat it (edibility -300), and it is the most valuable thing of the mod
                objects[this.MoonlitCrownId] = this.CreateChocolateData(this.MoonlitCrownId, "moonlit-crown", price: 12000, spriteIndex: 16, edibility: -300);
                objects[this.RecipeBookId] = this.CreateRecipeBookData();
                objects[this.TwilightSparkId] = this.CreateMaterialData(this.TwilightSparkId, "twilight-spark", 6);
                objects[this.EclipseEssenceId] = this.CreateMaterialData(this.EclipseEssenceId, "eclipse-essence", 7);
                objects[this.MemoryEmberId] = this.CreateMaterialData(this.MemoryEmberId, "memory-ember", 8);
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo(this.MachinesTextureAsset))
        {
            e.LoadFromModFile<Texture2D>("assets/machines.png", AssetLoadPriority.Medium);
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/BigCraftables"))
        {
            e.Edit(asset =>
            {
                var craftables = asset.AsDictionary<string, BigCraftableData>().Data;
                craftables[this.SpiritRoasterId] = this.CreateSpiritRoasterData();
                craftables[this.ChocolatierTableId] = this.CreateChocolatierTableData();
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/CraftingRecipes"))
        {
            // format: ingredients (ID and count pairs)/unused/output ID/is big craftable/unlock conditions
            // "none" means it's learned only when something teaches it; it's added after the game's own recipes
            e.Edit(asset =>
            {
                var recipes = asset.AsDictionary<string, string>().Data;
                recipes[this.SpiritRoasterId] = $"709 10 335 5 382 5 338 1/Home/{this.SpiritRoasterId}/true/none";

                // 5 Hardwood, 3 Gold Bar and 3 Gem Cocoa; learned later from the Traveling Cart
                recipes[this.ChocolatierTableId] = $"709 5 336 3 {this.GemCocoaId} 3/Home/{this.ChocolatierTableId}/true/none";
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Machines"))
        {
            e.Edit(asset => asset.AsDictionary<string, MachineData>().Data[$"(BC){this.SpiritRoasterId}"] = this.CreateSpiritRoasterMachine());
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
        {
            // both offers go to the top of the list and show after the third letter was read, until bought
            e.Edit(asset =>
            {
                var shops = asset.AsDictionary<string, ShopData>().Data;
                if (!shops.TryGetValue(TravelingCartShopId, out ShopData? shop))
                    return;

                shop.Items.Insert(0, new ShopItemData
                {
                    Id = $"{this.ModManifest.UniqueID}_TableRecipe",
                    ItemId = $"(BC){this.ChocolatierTableId}",
                    IsRecipe = true,
                    Price = 2000,
                    AvailableStock = 1,
                    IgnoreShopPriceModifiers = true,
                    Condition = this.ShowTableRecipeQuery
                });
                shop.Items.Insert(0, new ShopItemData
                {
                    Id = $"{this.ModManifest.UniqueID}_Table",
                    ItemId = $"(BC){this.ChocolatierTableId}",
                    Price = 6000,
                    AvailableStock = 1,
                    IgnoreShopPriceModifiers = true,
                    Condition = this.ShowTableQuery
                });
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Events/Beach"))
        {
            // the scene needs the letter to be read, and the game plays it once
            e.Edit(asset => asset.AsDictionary<string, string>().Data[$"{this.EndingEventId}/n {this.EndingLetterId}"] = this.BuildEndingScript());
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Portraits/Mariner"))
        {
            // the Old Mariner has no portrait in the game, and the game keeps trying to load one while he speaks in the scene: an empty one stops it (64x64 is 16 KB, loaded once)
            e.LoadFrom(() => new Texture2D(Game1.graphics.GraphicsDevice, 64, 64), AssetLoadPriority.Low);
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/Achievements"))
        {
            // name^description^shown before earned^prerequisite^hat (none). Every Heart Given goes first, so it shows before New Tomorrow
            e.Edit(asset =>
            {
                var achievements = asset.AsDictionary<int, string>().Data;
                achievements[EveryHeartGivenAchievementId] =
                    $"{this.Helper.Translation.Get("achievement.everyheartgiven.name")}^{this.Helper.Translation.Get("achievement.everyheartgiven.description")}^true^-1^-1";

                // "false" makes New Tomorrow a secret one: the game draws a pale star with "???" until it is earned
                achievements[NewTomorrowAchievementId] =
                    $"{this.Helper.Translation.Get("achievement.newtomorrow.name")}^{this.Helper.Translation.Get("achievement.newtomorrow.description")}^false^-1^-1";
            });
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
                mail[this.WorkshopLetterId] = $"{style}{this.Helper.Translation.Get("mail.workshop.text")}[#]{this.Helper.Translation.Get("mail.workshop.title")}";

                mail[this.EndingLetterId] = $"{style}{this.Helper.Translation.Get("mail.ending.text")}[#]{this.Helper.Translation.Get("mail.ending.title")}";

                mail[this.LightsLetterId] = $"{style}{this.Helper.Translation.Get("mail.lights.text")}[#]{this.Helper.Translation.Get("mail.lights.title")}";

                mail[this.RoasterLetterId] = $"{style}{this.Helper.Translation.Get("mail.roaster.text")}%item craftingRecipe {this.SpiritRoasterId} %%[#]{this.Helper.Translation.Get("mail.roaster.title")}";
            });
        }
    }

    /// <summary>Schedule the second letter for the morning after the player has read the invitation.</summary>
    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        this.HideOrb();

        Farmer player = Game1.player;
        if (player.mailReceived.Contains(this.InvitationLetterId) && !player.hasOrWillReceiveMail(this.RoasterLetterId))
            player.mailForTomorrow.Add(this.RoasterLetterId);

        // the ghost's letter for the festival arrives on the morning of the 28th of summer
        this.ScheduleLightsLetter();
        this.ScheduleEndingLetter();
        this.OnDayEndingFestival();

        // the third letter also covers a player who got Gem Cocoa before reading the second letter
        if (player.Items.Any(item => item?.QualifiedItemId == $"(O){this.GemCocoaId}"))
            this.ScheduleWorkshopLetter();
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        this.PendingHarvest = null;
        this.OrbTable = null;
        this.OrbPending = null;
        this.Ghost = null;
        this.InspirationPending = false;
        this.ResetNotesCache();
        this.CrownGivenKnown = false;
        this.HeldCrownLastTick = false;
        this.FestivalWatch = false;
        this.FestivalBonusOn = false;
        this.FestivalMet.Clear();
        this.EndingWatch = false;
        this.EndingPlaying = false;
        this.HeartsWatch = false;
        this.HeartsGiven.Clear();
    }

    /// <summary>Hide the floating truffle of the table a moment after a chocolate was made.</summary>
    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (this.OrbTable != null && Game1.ticks >= this.OrbEndTick)
            this.HideOrb();

        if (this.Ghost != null)
        {
            this.Ghost.Update();
            if (this.Ghost.Finished)
                this.Ghost = null;
        }

        this.CheckCrownGift();
        if (this.FestivalWatch)
            this.CheckFestivalEntry();
        if (this.EndingWatch && Game1.ticks % 10 == 0)
            this.CheckEnding();

        if (!Context.IsWorldReady || !Context.IsPlayerFree)
            return;

        // the inspiration notice waits until the table menu is closed
        if (this.InspirationPending)
        {
            this.InspirationPending = false;
            Game1.drawObjectDialogue(this.Helper.Translation.Get("book.inspiration"));
            return;
        }

        // the book arrives on the next day, once nothing else is on the screen (the game's morning messages come first)
        if (e.IsMultipleOf(30))
            this.TryDeliverBook();

        // a new note in the book is announced with a message, as soon as the player is free (it waits while a menu is open)
        if (this.NotesDirty)
            this.CheckNewNotes();
    }

    /// <summary>Whether a villager has gift tastes, which is what the game needs to let the player give gifts to them.</summary>
    private bool HasGiftTastes(string name)
    {
        return !name.StartsWith("Universal_") && this.Helper.GameContent.Load<Dictionary<string, string>>("Data/NPCGiftTastes").ContainsKey(name);
    }

    /// <summary>The chocolates each villager loves on their own, by text key. Everyone also loves the Moonlit Crown and the Midnight Heart. The rest of the chocolates are liked, as the game likes artisan goods (Sebastian hates them, as in the game).</summary>
    private static readonly Dictionary<string, string[]> OwnLoves = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Abigail"] = new[] { "phantom-truffle", "memory-of-beginnings" },
        ["Sebastian"] = new[] { "moonlit-bar", "ancient-reverie" },
        ["Haley"] = new[] { "honey-wisp", "starlit-praline" },
        ["Emily"] = new[] { "dawn-mocha", "heart-of-the-journey" },
        ["Penny"] = new[] { "autumn-ember", "moonlit-bar" },
        ["Leah"] = new[] { "crown-of-mastery", "honey-wisp" },
        ["Maru"] = new[] { "starlit-praline", "crown-of-mastery" },
        ["Alex"] = new[] { "dawn-mocha", "heart-of-the-journey" },
        ["Shane"] = new[] { "phantom-truffle", "autumn-ember" },
        ["Elliott"] = new[] { "memory-of-beginnings", "ancient-reverie" },
        ["Harvey"] = new[] { "dawn-mocha", "moonlit-bar" },
        ["Sam"] = new[] { "phantom-truffle", "honey-wisp" },
        ["Robin"] = new[] { "crown-of-mastery", "autumn-ember" },
        ["Demetrius"] = new[] { "starlit-praline", "ancient-reverie" },
        ["Caroline"] = new[] { "moonlit-bar", "honey-wisp" },
        ["Pierre"] = new[] { "heart-of-the-journey", "phantom-truffle" },
        ["Lewis"] = new[] { "memory-of-beginnings", "ancient-reverie" },
        ["Marnie"] = new[] { "dawn-mocha", "autumn-ember" },
        ["Jodi"] = new[] { "memory-of-beginnings", "starlit-praline" },
        ["Kent"] = new[] { "heart-of-the-journey", "crown-of-mastery" },
        ["Gus"] = new[] { "crown-of-mastery", "dawn-mocha" },
        ["Pam"] = new[] { "phantom-truffle", "autumn-ember" },
        ["George"] = new[] { "ancient-reverie", "moonlit-bar" },
        ["Evelyn"] = new[] { "honey-wisp", "heart-of-the-journey" },
        ["Clint"] = new[] { "starlit-praline", "memory-of-beginnings" },
        ["Linus"] = new[] { "moonlit-bar", "honey-wisp" },
        ["Willy"] = new[] { "crown-of-mastery", "heart-of-the-journey" },
        ["Sandy"] = new[] { "starlit-praline", "dawn-mocha" },
        ["Leo"] = new[] { "autumn-ember", "memory-of-beginnings" },
        ["Krobus"] = new[] { "ancient-reverie", "phantom-truffle" },
        ["Dwarf"] = new[] { "crown-of-mastery", "ancient-reverie" },
        ["Wizard"] = new[] { "memory-of-beginnings", "starlit-praline" },
        ["Jas"] = new[] { "honey-wisp", "moonlit-bar" },
        ["Vincent"] = new[] { "phantom-truffle", "autumn-ember" }
    };

    private static string[] LovedChocolates(string npc) => OwnLoves.TryGetValue(npc, out string[]? list) ? list : Array.Empty<string>();

    /// <summary>The item ID of a chocolate from its text key.</summary>
    private string ChocolateIdFor(string key) => key switch
    {
        "moonlit-bar" => this.MoonlitBarId,
        "phantom-truffle" => this.PhantomTruffleId,
        "honey-wisp" => this.HoneyWispId,
        "autumn-ember" => this.AutumnEmberId,
        "dawn-mocha" => this.DawnMochaId,
        "starlit-praline" => this.StarlitPralineId,
        "ancient-reverie" => this.AncientReverieId,
        "memory-of-beginnings" => this.MemoryBeginningsId,
        "heart-of-the-journey" => this.HeartJourneyId,
        "crown-of-mastery" => this.CrownMasteryId,
        _ => throw new ArgumentException($"Unknown chocolate '{key}'.", nameof(key))
    };

    private bool HeldCrownLastTick;
    private bool CrownGivenKnown;
    private int GiftsSumLastTick;

    /// <summary>The key in the player's save that says a villager has received the Moonlit Crown as a gift, for the final event. It is one value, written once.</summary>
    private string CrownGivenKey = null!;

    /// <summary>Find out the first time the player gives the Moonlit Crown to a villager: the gifts of the day, added up over all villagers, went up while the Crown was in the player's hands. The game has no event for gifts. Once it happened, it is in the save and nothing is checked again. Before that, the check is one comparison per tick, and the villagers are only read while the Crown is in hand (and in the tick after), with no memory kept besides three fields.</summary>
    private void CheckCrownGift()
    {
        bool held = Context.IsWorldReady && Game1.player.CurrentItem?.ItemId == this.MoonlitCrownId;
        if (!held && !this.HeldCrownLastTick)
            return;

        if (!Context.IsWorldReady)
        {
            this.HeldCrownLastTick = false;
            return;
        }

        // the save is read once each time the Crown comes to the hand, not every tick
        if (!this.HeldCrownLastTick)
            this.CrownGivenKnown = Game1.player.modData.ContainsKey(this.CrownGivenKey);

        if (this.CrownGivenKnown)
        {
            this.HeldCrownLastTick = held;
            return;
        }

        int sum = 0;
        foreach (var pair in Game1.player.friendshipData.Pairs)
            sum += pair.Value.GiftsToday;

        if (this.HeldCrownLastTick && sum > this.GiftsSumLastTick)
        {
            Game1.player.modData[this.CrownGivenKey] = "true";
            this.CrownGivenKnown = true;
            this.EndingWatch = true;
            this.Monitor.Log("The Moonlit Crown was given to a villager.", LogLevel.Debug);
        }

        this.GiftsSumLastTick = sum;
        this.HeldCrownLastTick = held;
    }

    /// <summary>The key in the player's save with the numbers of the notes the player was told about, like <c>1,2</c>.</summary>
    private string NotesNotifiedKey = null!;

    /// <summary>The number of notes of the book, and the mask with all of them (note 1 is the lowest bit).</summary>
    private const int NoteCount = 11;
    private const int AllNotesMask = (1 << NoteCount) - 1;

    /// <summary>The notes the player was told about, as a mask, read from the save once. When all of them were told, the check stops.</summary>
    private int NotesTold;
    private bool NotesToldLoaded;
    private bool NotesAllTold;

    /// <summary>Whether something that can unlock a note happened since the last check: a chocolate made, the book received, the ingredients of the Crown together, a new save or a reset. Only then the notes are looked at.</summary>
    private bool NotesDirty = true;

    /// <summary>Forget what was read from the save about the notes told (a new save, or the book was reset).</summary>
    private void ResetNotesCache()
    {
        this.NotesTold = 0;
        this.NotesToldLoaded = false;
        this.NotesAllTold = false;
        this.NotesDirty = true;
    }

    /// <summary>Tell the player, with a message, when a note they weren't told about shows in the book. The first time it only remembers the notes already there, so a save which already has notes doesn't get a message for each. The first note comes with the book, which has its own message. Once all the notes were told it does nothing, and before that it only looks at the notes still not told. It runs on the first tick the player is free after something that can unlock a note happened, so while a menu is open the message waits, and a note the player already read in the book gets no message.</summary>
    private void CheckNewNotes()
    {
        if (this.NotesAllTold || !this.NotesDirty)
            return;

        this.NotesDirty = false;
        if (!Game1.player.modData.ContainsKey(this.BookReceivedKey))
            return;

        bool first = false;
        if (!this.NotesToldLoaded)
        {
            first = !Game1.player.modData.TryGetValue(this.NotesNotifiedKey, out string? value);
            this.NotesTold = 0;
            if (value != null)
            {
                foreach (string part in value.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(part, out int number) && number >= 1 && number <= NoteCount)
                        this.NotesTold |= 1 << (number - 1);
                }
            }
            this.NotesToldLoaded = true;

            if (this.NotesTold == AllNotesMask)
            {
                this.NotesAllTold = true;
                return;
            }
        }

        // the chocolates are listed once, and only if a note which needs them is still not told
        ChocolateEntry[]? entries = null;
        int unlocked = this.NotesTold;
        for (int number = 1; number <= NoteCount; number++)
        {
            int bit = 1 << (number - 1);
            if ((unlocked & bit) == 0 && this.IsNoteUnlocked(number, ref entries))
                unlocked |= bit;
        }

        if (unlocked == this.NotesTold && !first)
            return;


        // the message is there to send the player to the book, so a note the player already read in it doesn't need one
        bool announce = false;
        int fresh = unlocked & ~this.NotesTold;
        if (!first && fresh != 0)
        {
            HashSet<int> seen = this.GetSeenNotes();
            for (int number = 1; number <= NoteCount; number++)
            {
                if ((fresh & (1 << (number - 1))) != 0 && !seen.Contains(number))
                    announce = true;
            }
        }
        this.NotesTold = unlocked;

        var told = new System.Text.StringBuilder();
        for (int number = 1; number <= NoteCount; number++)
        {
            if ((unlocked & (1 << (number - 1))) != 0)
                told.Append(told.Length > 0 ? "," : "").Append(number);
        }
        Game1.player.modData[this.NotesNotifiedKey] = told.ToString();

        if (announce)
        {
            // the last note has its own message
            string notice = (fresh & (1 << (NoteCount - 1))) != 0 ? "book.notes.notice.last" : $"book.notes.notice.{Game1.random.Next(1, 5)}";
            Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get(notice), HUDMessage.newQuest_type));
        }

        if (unlocked == AllNotesMask)
            this.NotesAllTold = true;
    }

    /// <summary>The key in the player's save with the day the first chocolate was made, while the book is on its way.</summary>
    private string BookPendingKey = null!;

    /// <summary>Put the recipe book in the backpack on the morning after the first chocolate, with the ghost's message.</summary>
    private void TryDeliverBook()
    {
        Farmer player = Game1.player;
        if (!player.modData.TryGetValue(this.BookPendingKey, out string? value) || !int.TryParse(value, out int pendingDay))
            return;

        if (player.modData.ContainsKey(this.BookReceivedKey))
        {
            player.modData.Remove(this.BookPendingKey);
            return;
        }

        if (Game1.Date.TotalDays <= pendingDay)
            return;

        Item book = ItemRegistry.Create($"(O){this.RecipeBookId}");
        if (!player.addItemToInventoryBool(book))
            Game1.createItemDebris(book, player.getStandingPosition(), player.FacingDirection);

        player.modData[this.BookReceivedKey] = "1";
        this.NotesDirty = true;
        player.modData.Remove(this.BookPendingKey);
        Game1.drawObjectDialogue(this.Helper.Translation.Get("book.delivery", new { name = player.Name }));
        this.Monitor.Log("The recipe book was delivered.", LogLevel.Trace);
    }

    private void HideOrb()
    {
        if (this.OrbTable != null)
            this.OrbTable.showNextIndex.Value = false;
        this.OrbTable = null;
    }

    /// <summary>The key in the player's save which tells that the table was bought at the Traveling Cart.</summary>
    private string TableBoughtKey = null!;

    /// <summary>Whether the Traveling Cart offers the ready table: the third letter was read, and the table wasn't bought yet.</summary>
    private bool CheckShowTable(string[] query, GameStateQueryContext context)
    {
        Farmer player = context.Player ?? Game1.player;
        return player.mailReceived.Contains(this.WorkshopLetterId) && !player.modData.ContainsKey(this.TableBoughtKey);
    }

    /// <summary>Whether the Traveling Cart offers the table recipe: the third letter was read, and the recipe isn't known yet.</summary>
    private bool CheckShowTableRecipe(string[] query, GameStateQueryContext context)
    {
        Farmer player = context.Player ?? Game1.player;
        return player.mailReceived.Contains(this.WorkshopLetterId) && !player.craftingRecipes.ContainsKey(this.ChocolatierTableId);
    }

    /// <summary>The console command which opens the minigame of a song, as practice (no cost and no reward).</summary>
    private void OnMinigameCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        string requested = args.Length > 0 ? args[0] : "";
        foreach ((string file, _) in Songs)
        {
            if (file != requested)
                continue;

            this.OpenMinigame(file, practice: true, result =>
                this.Monitor.Log($"Minigame result: {result.Perfect} Perfect, {result.Good} Good, {result.Miss} Miss, score {result.Score:P0}, quality {result.Quality}, quantity {result.Quantity}.", LogLevel.Info));
            return;
        }

        this.Monitor.Log($"Use one of: {string.Join(", ", Songs.Select(song => song.File))}.", LogLevel.Warn);
    }

    /// <summary>The song file of the minigame of a chocolate, or null when it has none yet.</summary>
    private string? SongFileFor(ChocolateEntry entry)
    {
        var chocolates = new Dictionary<string, string>
        {
            [$"(O){this.MoonlitBarId}"] = "moonlit-bar",
            [$"(O){this.PhantomTruffleId}"] = "phantom-truffle",
            [$"(O){this.HoneyWispId}"] = "honey-wisp",
            [$"(O){this.MidnightHeartId}"] = "midnight-heart",
            [$"(O){this.AutumnEmberId}"] = "autumn-ember",
            [$"(O){this.DawnMochaId}"] = "dawn-mocha",
            [$"(O){this.StarlitPralineId}"] = "starlit-praline",
            [$"(O){this.AncientReverieId}"] = "ancient-reverie",
            [$"(O){this.MemoryBeginningsId}"] = "memory-of-beginnings",
            [$"(O){this.HeartJourneyId}"] = "heart-of-the-journey",
            [$"(O){this.CrownMasteryId}"] = "crown-of-mastery",
            [this.MoonlitCrownQualifiedId] = "moonlit-crown"
        };
        return entry.QualifiedItemId != null && chocolates.TryGetValue(entry.QualifiedItemId, out string? file) ? file : null;
    }

    /// <summary>Open the minigame screen of a song.</summary>
    /// <param name="file">The song file name, such as moonlit-bar.</param>
    /// <param name="practice">Whether it is practice, with no reward.</param>
    /// <param name="onFinished">Called once when the results show.</param>
    /// <param name="failBelow">A score below this makes the results say that nothing was made (0 for none).</param>
    private void OpenMinigame(string file, bool practice, Action<MinigameResult> onFinished, double failBelow = 0)
    {
        foreach ((string songFile, string name) in Songs)
        {
            if (songFile != file)
                continue;

            SongChart? chart = this.Helper.Data.ReadJsonFile<SongChart>($"assets/charts/{file}.json");
            if (chart is null)
            {
                this.Monitor.Log($"The notes of {file} couldn't be read.", LogLevel.Error);
                Game1.showRedMessage(this.Helper.Translation.Get("craft.missing"));
                return;
            }

            string chocolateId = songFile switch
            {
                "moonlit-bar" => this.MoonlitBarId,
                "phantom-truffle" => this.PhantomTruffleId,
                "honey-wisp" => this.HoneyWispId,
                "autumn-ember" => this.AutumnEmberId,
                "dawn-mocha" => this.DawnMochaId,
                "starlit-praline" => this.StarlitPralineId,
                "ancient-reverie" => this.AncientReverieId,
                "memory-of-beginnings" => this.MemoryBeginningsId,
                "heart-of-the-journey" => this.HeartJourneyId,
                "crown-of-mastery" => this.CrownMasteryId,
                "moonlit-crown" => this.MoonlitCrownId,
                _ => this.MidnightHeartId
            };
            string title = ItemRegistry.GetDataOrErrorItem($"(O){chocolateId}").DisplayName;
            Game1.activeClickableMenu = new MinigameMenu(this.Helper.Translation, title, chart, this.SongCueId(name),
                new MinigameSounds(this.SoundCues[0].Cue, this.SoundCues[1].Cue, this.SoundCues[2].Cue), onFinished, new LaneBindings(this.ModManifest.UniqueID), practice, failBelow);
            return;
        }
    }

    /// <summary>The Practice button: the song with no cost and no reward. Returns what to run once the table menu closed.</summary>
    private Action? PreparePractice(ChocolateEntry entry)
    {
        string? file = this.SongFileFor(entry);
        if (file is null)
            return null;

        return () => this.OpenMinigame(file, practice: true, _ => { });
    }

    /// <summary>The Make button: checks the ingredients and the hour, and returns what to run once the table menu closed (the minigame, which gives the chocolate at the end). Nothing is spent unless the song is played to the end.</summary>
    private Action? PrepareMake(ChocolateEntry entry, StardewValley.Object table)
    {
        ITranslationHelper t = this.Helper.Translation;
        string? file = this.SongFileFor(entry);
        if (file is null)
            return null;

        if (entry.Ingredients.Any(ingredient => ChocolatierMenu.CountInBackpack(ingredient) < ingredient.Count))
        {
            Game1.playSound("cancel");
            Game1.showRedMessage(t.Get("craft.missing"));
            return null;
        }

        if (AddMinutes(Game1.timeOfDay, MinutesFor(entry)) >= 2600)
        {
            Game1.playSound("cancel");
            Game1.showRedMessage(t.Get("craft.too-late"));
            return null;
        }

        return () => this.OpenMinigame(file, practice: false, result => this.FinishMake(entry, table, result), entry.Crown ? CrownFailScore : 0);
    }

    /// <summary>The song ended: take the ingredients, pass the time and give the chocolates the result earned.</summary>
    private void FinishMake(ChocolateEntry entry, StardewValley.Object table, MinigameResult result)
    {
        // nothing changes while the menu is open, but the ingredients are checked once more before they are taken
        if (entry.Ingredients.Any(ingredient => ChocolatierMenu.CountInBackpack(ingredient) < ingredient.Count))
            return;

        // a Tier IV recipe below the failure score makes nothing: the common ingredients are lost, the protected ones stay, and the time passes
        bool failed = entry.Crown && result.Score < CrownFailScore;
        foreach (ChocolateIngredient ingredient in entry.Ingredients)
        {
            if (!failed || !ingredient.Protected)
                ChocolatierMenu.RemoveFromBackpack(ingredient);
        }

        this.PassTime(MinutesFor(entry));
        if (failed)
        {
            Game1.playSound("cancel");
            Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("craft.crown-failed"), HUDMessage.error_type));
            return;
        }

        // the Moonlit Crown is always one, even from an Iridium result
        int quantity = entry.QualifiedItemId == this.MoonlitCrownQualifiedId ? 1 : result.Quantity;
        this.GiveChocolate(entry, result.Quality, quantity);

        // the floating truffle shows when the player closes the results
        this.OrbPending = table;
    }

    /// <summary>The console commands which add the ingredients of a tier (1 to 4, without the Moonlit Crown) or of the Moonlit Crown (0) to the backpack.</summary>
    private void OnGiveCommand(int tier)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        ChocolateEntry[] recipes = tier == 0
            ? new[] { this.CreateCrownEntry() }
            : this.CreateMenuEntries(revealLocked: true).Where(entry => entry.Tier == tier && entry.QualifiedItemId != null && entry.QualifiedItemId != this.MoonlitCrownQualifiedId).ToArray();

        // the sum of every ingredient, with Gold quality where the recipe asks for it
        var totals = new Dictionary<(string Id, int Quality), int>();
        foreach (ChocolateIngredient ingredient in recipes.SelectMany(recipe => recipe.Ingredients))
        {
            var key = (ingredient.QualifiedItemIds[0], ingredient.MinGold ? StardewValley.Object.highQuality : StardewValley.Object.lowQuality);
            totals[key] = totals.GetValueOrDefault(key) + ingredient.Count;
        }

        foreach (((string id, int quality), int count) in totals)
        {
            Item item = ItemRegistry.Create(id, count, quality);
            if (!Game1.player.addItemToInventoryBool(item))
                Game1.createItemDebris(item, Game1.player.getStandingPosition(), Game1.player.FacingDirection);
            this.Monitor.Log($"Added {count} {item.DisplayName}{(quality > 0 ? " (Gold)" : "")}.", LogLevel.Info);
        }
    }

    /// <summary>The console command which opens the Traveling Cart shop.</summary>
    private void OnShopCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        if (!Utility.TryOpenShopMenu(TravelingCartShopId, (string?)null, true))
            this.Monitor.Log("The Traveling Cart shop couldn't be opened.", LogLevel.Warn);
    }

    /// <summary>Send the third letter tomorrow, once the second letter was read and if it wasn't sent before.</summary>
    private void ScheduleWorkshopLetter()
    {
        Farmer player = Game1.player;
        if (player.mailReceived.Contains(this.RoasterLetterId) && !player.hasOrWillReceiveMail(this.WorkshopLetterId))
        {
            player.mailForTomorrow.Add(this.WorkshopLetterId);
            this.Monitor.Log("First Gem Cocoa collected: the workshop letter arrives tomorrow.", LogLevel.Trace);
        }
    }

    /// <summary>Note the ripe Sweet Gem Berry under the cursor when the player presses the action button.</summary>
    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsPlayerFree || !e.Button.IsActionButton())
            return;

        // touch a gentle ghost: the cursor over it, with the player close enough
        if (this.Ghost is { CanBeTouched: true } ghost
            && ghost.Location == Game1.currentLocation
            && ghost.Bounds.Contains(e.Cursor.AbsolutePixels)
            && Vector2.Distance(Game1.player.getStandingPosition(), ghost.Bounds.Center.ToVector2()) <= GhostTouchDistance)
        {
            this.Helper.Input.Suppress(e.Button);
            this.TouchGhost(ghost);
            return;
        }

        // open the menu of a Chocolatier Table next to the player
        Vector2 tile = e.Cursor.GrabTile;
        if (Game1.currentLocation.objects.TryGetValue(tile, out StardewValley.Object? placed)
            && placed.QualifiedItemId == $"(BC){this.ChocolatierTableId}"
            && Utility.tileWithinRadiusOfPlayer((int)tile.X, (int)tile.Y, 1, Game1.player))
        {
            this.Helper.Input.Suppress(e.Button);
            Game1.playSound("bigSelect");
            Game1.activeClickableMenu = new ChocolatierMenu(this.Helper.Translation, this.CreateMenuEntries(), entry => this.TryQuickCraft(entry, placed), entry => this.PrepareMake(entry, placed), this.PreparePractice, this.GetMadeCount, this.OpenRecipeBook, $"(O){this.RecipeBookId}");
            return;
        }

        // open the Moonlit Recipe Book when the player uses it from the toolbar, unless the game has something to do on that tile (a chest, a door, a villager...)
        if (Game1.player.CurrentItem?.QualifiedItemId == $"(O){this.RecipeBookId}" && !this.HasInteraction(Game1.currentLocation, e.Cursor.GrabTile))
        {
            this.Helper.Input.Suppress(e.Button);
            this.OpenRecipeBook();
            return;
        }

        if (Game1.player.hasOrWillReceiveMail(this.InvitationLetterId))
            return;

        HoeDirt? dirt = this.GetDirt(Game1.currentLocation, e.Cursor.GrabTile);
        if (dirt?.crop is not null && dirt.readyForHarvest() && this.IsSweetGemBerry(dirt.crop))
        {
            this.PendingHarvest = (Game1.currentLocation, e.Cursor.GrabTile);
            this.PendingHarvestTick = Game1.ticks;
        }
    }

    /// <summary>Whether the game does something with the action button on a tile: an object which can be used (a chest, a machine), furniture, a building, a tile with an action (a door, the mailbox, a counter), a villager or an animal.</summary>
    private bool HasInteraction(GameLocation location, Vector2 tile)
    {
        int x = (int)tile.X;
        int y = (int)tile.Y;

        if (location.objects.TryGetValue(tile, out StardewValley.Object? placed) && placed.isActionable(Game1.player))
            return true;
        if (location.GetFurnitureAt(tile) is not null || location.getBuildingAt(tile) is not null)
            return true;
        if (location.doesTileHaveProperty(x, y, "Action", "Buildings") is not null)
            return true;

        var area = new Rectangle(x * 64, y * 64, 64, 64);
        foreach (NPC character in location.characters)
        {
            if (character.GetBoundingBox().Intersects(area))
                return true;
        }
        foreach (FarmAnimal animal in location.animals.Values)
        {
            if (animal.GetBoundingBox().Intersects(area))
                return true;
        }
        return false;
    }

    /// <summary>Give the background music back when the minigame closes, however it closed.</summary>
    private void OnMenuChanged(object? sender, MenuChangedEventArgs e)
    {
        if (this.FestivalBonusOn)
            this.CheckFestivalConversation(e.NewMenu);

        if (e.OldMenu is MinigameMenu && e.NewMenu is not MinigameMenu)
        {
            MinigameMenu.RestoreMusicVolume();
            if (this.OrbPending != null)
                this.ShowOrb(this.OrbPending);
            this.OrbPending = null;
        }
    }

    /// <summary>Get the material the gentle ghosts leave on a Mines floor: Twilight Spark on floors 1 to 39, Eclipse Essence on 40 to 79 and Memory Ember on 80 to 119.</summary>
    private string MaterialForFloor(int floor)
    {
        return floor >= 80 ? $"(O){this.MemoryEmberId}" : floor >= 40 ? $"(O){this.EclipseEssenceId}" : $"(O){this.TwilightSparkId}";
    }

    /// <summary>Make a gentle ghost float at a tile of the current place, and tell the player.</summary>
    private void SpawnGhost(GameLocation location, Vector2 tile, string materialQualifiedId, int? area = null)
    {
        this.Ghost = new GentleGhost(location, tile, materialQualifiedId, area);
        Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("ghost.present"), HUDMessage.newQuest_type));
    }

    /// <summary>The player touched the ghost: it leaves its material and fades.</summary>
    private void TouchGhost(GentleGhost ghost)
    {
        ghost.Touch();
        Game1.playSound("crystal");
        if (ghost.Area is int area)
            this.SetGhostStatus(area, "collected");

        Item material = ItemRegistry.Create(ghost.MaterialQualifiedId, 1);
        if (!Game1.player.addItemToInventoryBool(material))
            Game1.createItemDebris(material, Game1.player.getStandingPosition(), Game1.player.FacingDirection);
    }

    /// <summary>The areas of the Mines which have a gentle ghost each day: the first and last floor of each.</summary>
    private static readonly (int First, int Last)[] GhostAreas = { (1, 39), (40, 79), (80, 119) };

    /// <summary>The key which stores, in the player's save, what happened to the ghost of the day of an area.</summary>
    private string GhostStatusKey(int area) => $"{this.ModManifest.UniqueID}/GhostToday/{area}";

    /// <summary>What happened today to the ghost of an area: "waiting" (nobody touched it yet), "collected" or "lost" (the player left the floor without touching it).</summary>
    private string GetGhostStatus(int area)
    {
        if (Game1.player.modData.TryGetValue(this.GhostStatusKey(area), out string? value))
        {
            string[] parts = value.Split(':');
            if (parts.Length == 2 && parts[0] == Game1.Date.TotalDays.ToString())
                return parts[1];
        }

        return "waiting";
    }

    private void SetGhostStatus(int area, string status)
    {
        Game1.player.modData[this.GhostStatusKey(area)] = $"{Game1.Date.TotalDays}:{status}";
    }

    /// <summary>The Mines floor where the ghost of an area is today. It is drawn from the day and the save, so it is the same all day and can be told in advance.</summary>
    private int GhostFloorToday(int area)
    {
        (int first, int last) = GhostAreas[area];
        Random random = Utility.CreateRandom(Game1.uniqueIDForThisGame, Game1.Date.TotalDays, 7300 + area);
        return random.Next(first, last + 1);
    }

    /// <summary>Whether the player has already made a chocolate at the table. The gentle ghosts only come after the first one.</summary>
    private bool HasMadeAnyChocolate()
    {
        string madePrefix = $"{this.ModManifest.UniqueID}/Made/";
        return Game1.player.modData.Pairs.Any(pair => pair.Key.StartsWith(madePrefix) && int.TryParse(pair.Value, out int count) && count > 0);
    }

    /// <summary>Whether the player has reached an area of the Mines.</summary>
    private bool HasReachedArea(int area) => Game1.player.deepestMineLevel >= GhostAreas[area].First;

    /// <summary>Find a free tile a few tiles from the player, where the ghost can float.</summary>
    private Vector2 FindGhostTile(GameLocation location, Vector2 center)
    {
        var candidates = new List<Vector2>();
        for (int dy = -5; dy <= 5; dy++)
        {
            for (int dx = -5; dx <= 5; dx++)
            {
                int distance = Math.Max(Math.Abs(dx), Math.Abs(dy));
                Vector2 tile = center + new Vector2(dx, dy);
                if (distance >= 2 && location.CanSpawnCharacterHere(tile))
                    candidates.Add(tile);
            }
        }

        return candidates.Count > 0 ? candidates[Game1.random.Next(candidates.Count)] : center;
    }

    /// <summary>The player changed place: a ghost nobody touched is lost for the day, and arriving at the floor of an area's ghost brings it.</summary>
    private void OnWarped(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer)
            return;

        if (this.Ghost is { CanBeTouched: true, Area: int lostArea })
            this.SetGhostStatus(lostArea, "lost");
        this.Ghost = null;

        if (e.NewLocation is not StardewValley.Locations.MineShaft mine || !this.HasMadeAnyChocolate())
            return;

        for (int area = 0; area < GhostAreas.Length; area++)
        {
            bool reached = Math.Max(Game1.player.deepestMineLevel, mine.mineLevel) >= GhostAreas[area].First;
            if (reached && this.GhostFloorToday(area) == mine.mineLevel && this.GetGhostStatus(area) == "waiting")
            {
                this.SpawnGhost(mine, this.FindGhostTile(mine, Game1.player.Tile), this.MaterialForFloor(mine.mineLevel), area);
                return;
            }
        }
    }

    /// <summary>The console command which shows where the ghosts are today.</summary>
    private void OnGhostFloorsCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        if (args.Length > 0 && args[0].ToLowerInvariant() == "reset")
        {
            for (int area = 0; area < GhostAreas.Length; area++)
                Game1.player.modData.Remove(this.GhostStatusKey(area));
            this.Monitor.Log("Today's ghosts are waiting again.", LogLevel.Info);
            return;
        }

        this.Monitor.Log($"Gentle ghosts of day {Game1.Date.TotalDays} ({Game1.Date.SeasonKey} {Game1.Date.DayOfMonth}, year {Game1.Date.Year}):", LogLevel.Info);
        this.Monitor.Log(this.HasMadeAnyChocolate()
            ? "  The ghosts are coming: you have made a chocolate."
            : "  The ghosts don't come yet: you haven't made a chocolate at the table.", LogLevel.Info);
        for (int area = 0; area < GhostAreas.Length; area++)
        {
            (int first, int last) = GhostAreas[area];
            string material = ItemRegistry.GetDataOrErrorItem(this.MaterialForFloor(first)).DisplayName;
            string reached = this.HasReachedArea(area) ? "reached" : $"not reached (deepest floor {Game1.player.deepestMineLevel})";
            this.Monitor.Log($"  Floors {first}-{last} ({material}): floor {this.GhostFloorToday(area)}, {reached}, {this.GetGhostStatus(area)}.", LogLevel.Info);
        }
    }

    /// <summary>Draw the gentle ghost over the world.</summary>
    private void OnRenderedWorld(object? sender, RenderedWorldEventArgs e)
    {
        if (this.Ghost is null || this.Ghost.Location != Game1.currentLocation)
            return;

        this.GhostTexture ??= this.Helper.ModContent.Load<Texture2D>("assets/ghost.png");
        this.Ghost.Draw(e.SpriteBatch, this.GhostTexture);
    }

    /// <summary>The console command which makes a gentle ghost appear in front of the player.</summary>
    private void OnGhostCommand(string command, string[] args)
    {
        if (!Context.IsWorldReady)
        {
            this.Monitor.Log("Load a save first.", LogLevel.Warn);
            return;
        }

        string requested = args.Length > 0 ? args[0].ToLowerInvariant() : "";
        string? material = requested switch
        {
            "twilight" => $"(O){this.TwilightSparkId}",
            "eclipse" => $"(O){this.EclipseEssenceId}",
            "memory" => $"(O){this.MemoryEmberId}",
            "" => Game1.currentLocation is StardewValley.Locations.MineShaft mine ? this.MaterialForFloor(mine.mineLevel) : $"(O){this.TwilightSparkId}",
            _ => null
        };
        if (material is null)
        {
            this.Monitor.Log("Use twilight, eclipse or memory, or nothing to use the material of the Mines floor.", LogLevel.Warn);
            return;
        }

        Vector2 ahead = Game1.player.FacingDirection switch
        {
            0 => new Vector2(0, -2),
            1 => new Vector2(2, 0),
            3 => new Vector2(-2, 0),
            _ => new Vector2(0, 2)
        };
        this.SpawnGhost(Game1.currentLocation, Game1.player.Tile + ahead, material);
    }

    /// <summary>Open the Moonlit Recipe Book, from the item or from the Chocolatier Table menu.</summary>
    private void OpenRecipeBook()
    {
        Game1.playSound("bigSelect");
        Game1.activeClickableMenu = new RecipeBookMenu(this.Helper.Translation, this.CreateMenuEntries(), this.GetBookNotes(), this.MarkNotesSeen);
    }

    /// <summary>The key in the player's save which tells that the player got the recipe book.</summary>
    private string BookReceivedKey = null!;

    /// <summary>The key in the player's save with the numbers of the notes the player has seen, like <c>1,2</c>.</summary>
    private string NotesSeenKey = null!;

    private HashSet<int> GetSeenNotes()
    {
        var seen = new HashSet<int>();
        if (Game1.player.modData.TryGetValue(this.NotesSeenKey, out string? value))
        {
            foreach (string part in value.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part, out int number))
                    seen.Add(number);
            }
        }
        return seen;
    }

    /// <summary>Whether the recipes of a tier were made: all of them, or at least one. Tier IV leaves out the Moonlit Crown itself (only the three fillings count).</summary>
    private bool TierMade(ChocolateEntry[] entries, int tier, bool all)
    {
        bool anyMade = false;
        foreach (ChocolateEntry entry in entries)
        {
            if (entry.Tier != tier)
                continue;
            if (tier == 4 && (entry.QualifiedItemId == null || entry.QualifiedItemId == this.MoonlitCrownQualifiedId))
                continue;

            if (this.GetMadeCount(entry) > 0)
                anyMade = true;
            else if (all)
                return false;
        }
        return all || anyMade;
    }

    /// <summary>The assembly of the Moonlit Crown, made once and kept, since only its ingredients and its counter are needed.</summary>
    private ChocolateEntry? CrownEntryCache;
    private ChocolateEntry CrownEntry => this.CrownEntryCache ??= this.CreateCrownEntry();

    private bool IsCrownMade() => this.GetMadeCount(this.CrownEntry) > 0;

    /// <summary>Whether the player once had every ingredient of the Moonlit Crown together in the backpack (or made it). It is remembered, so spending the ingredients doesn't take it back.</summary>
    private bool IsCrownReady()
    {
        if (Game1.player.modData.ContainsKey(this.CrownReadyKey))
            return true;

        foreach (ChocolateIngredient ingredient in this.CrownEntry.Ingredients)
        {
            if (ChocolatierMenu.CountInBackpack(ingredient) < ingredient.Count)
                return this.IsCrownMade();
        }

        Game1.player.modData[this.CrownReadyKey] = "1";
        this.NotesDirty = true;
        return true;
    }

    /// <summary>Whether a note was reached. The list of chocolates is made the first time a note needs it and kept in <paramref name="entries"/> for the next notes.</summary>
    private bool IsNoteUnlocked(int number, ref ChocolateEntry[]? entries)
    {
        if (number >= 2 && number <= 8)
            entries ??= this.CreateMenuEntries(revealLocked: true);

        switch (number)
        {
            case 1: // when the book is received
                return Game1.player.modData.ContainsKey(this.BookReceivedKey);
            case 2: // the four Tier I chocolates made
                return this.TierMade(entries!, 1, all: true);
            case 3: // the first Tier II chocolate made
                return this.TierMade(entries!, 2, all: false);
            case 4: // the two Tier II chocolates made
                return this.TierMade(entries!, 2, all: true);
            case 5: // the first Tier III chocolate made
                return this.TierMade(entries!, 3, all: false);
            case 6: // the two Tier III chocolates made
                return this.TierMade(entries!, 3, all: true);
            case 7: // the first Tier IV filling made
                return this.TierMade(entries!, 4, all: false);
            case 8: // the three Tier IV fillings made
                return this.TierMade(entries!, 4, all: true);
            case 9: // everything the Moonlit Crown needs in the backpack at once, kept in the save from then on
                return this.IsCrownReady();
            case 10: // the Moonlit Crown made
                return this.IsCrownMade();
            case 11: // the final scene seen
                return this.IsEndingDone();
            default:
                return false;
        }
    }

    /// <summary>Get the notes the book knows about, with whether each one was reached and is new.</summary>
    private BookNote[] GetBookNotes()
    {
        HashSet<int> seen = this.GetSeenNotes();
        var notes = new List<BookNote>(NoteCount);
        ChocolateEntry[]? entries = null;
        for (int number = 1; number <= NoteCount; number++)
        {
            bool unlocked = this.IsNoteUnlocked(number, ref entries);
            notes.Add(new BookNote(number, this.Helper.Translation.Get($"note.{number}"), unlocked, unlocked && !seen.Contains(number)));
        }
        return notes.ToArray();
    }

    /// <summary>Count every note the player reached as seen, which hides the star on the notes tab.</summary>
    private void MarkNotesSeen()
    {
        IEnumerable<int> unlocked = this.GetBookNotes().Where(note => note.Unlocked).Select(note => note.Number);
        Game1.player.modData[this.NotesSeenKey] = string.Join(",", this.GetSeenNotes().Union(unlocked).OrderBy(number => number));
    }

    /// <summary>Send the letter when a Sweet Gem Berry enters the inventory from the crop the player just harvested.</summary>
    private void OnInventoryChanged(object? sender, InventoryChangedEventArgs e)
    {
        if (!e.IsLocalPlayer)
            return;

        this.CheckHeartGifts(e);

        // a table which arrives while a shop is open was bought, and is not offered again
        string tableId = $"(BC){this.ChocolatierTableId}";
        if (Game1.activeClickableMenu is ShopMenu
            && (e.Added.Any(item => item.QualifiedItemId == tableId) || e.QuantityChanged.Any(change => change.Item.QualifiedItemId == tableId && change.NewSize > change.OldSize)))
        {
            Game1.player.modData[this.TableBoughtKey] = "1";
        }

        // the ninth note shows as soon as everything the Moonlit Crown needs is in the backpack
        if (Context.IsWorldReady && this.IsTierUnlocked(4))
            this.IsCrownReady();

        // the first Gem Cocoa in the backpack brings the third letter tomorrow
        string cocoaId = $"(O){this.GemCocoaId}";
        if (e.Added.Any(item => item.QualifiedItemId == cocoaId) || e.QuantityChanged.Any(change => change.Item.QualifiedItemId == cocoaId && change.NewSize > change.OldSize))
            this.ScheduleWorkshopLetter();

        // the first time the book is in the backpack, its first note appears
        string bookId = $"(O){this.RecipeBookId}";
        if (e.Added.Any(item => item.QualifiedItemId == bookId))
        {
            Game1.player.modData[this.BookReceivedKey] = "1";
            this.NotesDirty = true;
        }

        if (this.PendingHarvest is not { } pending)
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

    /// <summary>Get the item data for the Moonlit Recipe Book.</summary>
    /// <summary>Get the item data for a material of the hunt. It can only be kept and used in recipes: it has no price and can't be trashed, shipped or given.</summary>
    /// <param name="id">The item ID.</param>
    /// <param name="key">The name used in the translation keys.</param>
    /// <param name="spriteIndex">The index of the icon in the items sheet.</param>
    private ObjectData CreateMaterialData(string id, string key, int spriteIndex)
    {
        return new ObjectData
        {
            Name = id,
            DisplayName = this.Helper.Translation.Get($"item.{key}.name").ToString(),
            Description = this.Helper.Translation.Get($"item.{key}.description").ToString(),
            Type = "Basic",
            Category = 0,
            Price = 0,
            Edibility = -300, // can't be eaten
            Texture = this.ItemsTextureAsset,
            SpriteIndex = spriteIndex,
            CanBeTrashed = false,
            CanBeGivenAsGift = false,
            ExcludeFromRandomSale = true,
            ExcludeFromShippingCollection = true
        };
    }

    private ObjectData CreateRecipeBookData()
    {
        return new ObjectData
        {
            Name = this.RecipeBookId,
            DisplayName = this.Helper.Translation.Get("item.recipe-book.name").ToString(),
            Description = this.Helper.Translation.Get("item.recipe-book.description").ToString(),
            Type = "Basic",
            Category = 0, // no category: it's a keepsake, not an ingredient or a good
            Price = 0,
            Edibility = -300, // can't be eaten
            Texture = this.ItemsTextureAsset,
            SpriteIndex = 5,

            // the book stays with the player: it can't be trashed or put in the shipping bin, and nobody wants it as a gift
            CanBeTrashed = false,
            CanBeGivenAsGift = false,
            ExcludeFromRandomSale = true,
            ExcludeFromShippingCollection = true
        };
    }

    /// <summary>Get the item data for a Tier I chocolate.</summary>
    /// <param name="id">The item ID.</param>
    /// <param name="textKey">The translation key prefix, like <c>moonlit-bar</c>.</param>
    /// <param name="price">The sell price.</param>
    /// <param name="spriteIndex">The sprite index in the items sheet.</param>
    /// <param name="edibility">The edibility, where 2.5 energy and 1.125 health are restored per point, or -300 if it can't be eaten.</param>
    /// <param name="buff">The buff given when eaten, if any.</param>
    /// <param name="buffMinutes">How many real minutes the buff lasts.</param>
    private ObjectData CreateChocolateData(string id, string textKey, int price, int spriteIndex, int edibility, BuffAttributesData? buff = null, int buffMinutes = 0)
    {
        var data = new ObjectData
        {
            Name = id,
            DisplayName = this.Helper.Translation.Get($"item.{textKey}.name").ToString(),
            Description = this.Helper.Translation.Get($"item.{textKey}.description").ToString(),
            Type = "Basic",
            Category = -26, // artisan goods: the Artisan profession raises the price
            Price = price,
            Edibility = edibility,
            Texture = this.ItemsTextureAsset,
            SpriteIndex = spriteIndex,
            ExcludeFromRandomSale = true,
            ExcludeFromShippingCollection = true
        };

        if (buff is not null)
        {
            data.Buffs = new List<ObjectBuffData>
            {
                new ObjectBuffData
                {
                    Id = "Food",
                    // the duration is in game minutes, and 42 real seconds make one game hour
                    Duration = (int)Math.Round(buffMinutes * 60 / 0.7),
                    CustomAttributes = buff
                }
            };
        }

        return data;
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

    /// <summary>Quick Craft: make one chocolate of normal quality at the table. It takes the ingredients and the time of its tier (20 minutes in Tier I, 40 in Tier II).</summary>
    /// <returns>Whether the chocolate was made.</returns>
    private bool TryQuickCraft(ChocolateEntry entry, StardewValley.Object table)
    {
        ITranslationHelper t = this.Helper.Translation;
        if (entry.QualifiedItemId is null)
            return false;

        // the Tier IV recipes are made only by playing
        if (entry.Crown)
        {
            Game1.playSound("cancel");
            Game1.showRedMessage(t.Get("craft.crown-minigame-only"));
            return false;
        }

        if (entry.Ingredients.Any(ingredient => ChocolatierMenu.CountInBackpack(ingredient) < ingredient.Count))
        {
            Game1.playSound("cancel");
            Game1.showRedMessage(t.Get("craft.missing"));
            return false;
        }

        // 2 a.m. is when the player collapses, so a chocolate which would reach it is refused before anything is spent
        int endTime = AddMinutes(Game1.timeOfDay, MinutesFor(entry));
        if (endTime >= 2600)
        {
            Game1.playSound("cancel");
            Game1.showRedMessage(t.Get("craft.too-late"));
            return false;
        }

        foreach (ChocolateIngredient ingredient in entry.Ingredients)
            ChocolatierMenu.RemoveFromBackpack(ingredient);

        this.PassTime(MinutesFor(entry));

        // Quick Craft is the fast way: always one chocolate, always normal quality
        this.GiveChocolate(entry, StardewValley.Object.lowQuality, 1);

        // the floating truffle shows for a few seconds
        this.ShowOrb(table);

        return true;
    }

    /// <summary>Pass time in ten-minute steps, so lighting, schedules and machines keep up (the game itself moves the clock ten minutes in each call).</summary>
    private void PassTime(int minutes)
    {
        for (int passed = 0; passed < minutes; passed += 10)
            Game1.performTenMinuteClockUpdate();
    }

    /// <summary>Give the player the chocolates of a recipe (or drop them if the backpack is full), count them as made and start the recipe book if it is the first one.</summary>
    private void GiveChocolate(ChocolateEntry entry, int quality, int quantity)
    {
        Item chocolate = ItemRegistry.Create(entry.QualifiedItemId!, quantity, quality);
        if (!Game1.player.addItemToInventoryBool(chocolate))
            Game1.createItemDebris(chocolate, Game1.player.getStandingPosition(), Game1.player.FacingDirection);

        // both chocolates of an Iridium result count
        for (int i = 0; i < quantity; i++)
            this.AddMade(entry);
        this.UpdateUnlocks();
        Game1.playSound("reward");

        // the first chocolate brings the recipe book on the next morning, and an inspiration notice right away
        if (!Game1.player.modData.ContainsKey(this.BookReceivedKey) && !Game1.player.modData.ContainsKey(this.BookPendingKey))
        {
            Game1.player.modData[this.BookPendingKey] = Game1.Date.TotalDays.ToString();
            this.InspirationPending = true;
        }
    }

    /// <summary>Show the floating truffle over the table for a few seconds.</summary>
    private void ShowOrb(StardewValley.Object table)
    {
        this.HideOrb();
        table.showNextIndex.Value = true;
        this.OrbTable = table;
        this.OrbEndTick = Game1.ticks + OrbDurationTicks;
    }

    /// <summary>The key which stores, in the player's save, how many times a recipe was made.</summary>
    private string MadeKey(ChocolateEntry entry) => this.MadeKeyFor(entry.QualifiedItemId ?? "");

    private string MadeKeyFor(string id)
    {
        if (!this.MadeKeys.TryGetValue(id, out string? key))
        {
            key = $"{this.ModManifest.UniqueID}/Made/{id}";
            this.MadeKeys[id] = key;
        }
        return key;
    }

    /// <summary>Get how many times the player made a recipe at the table.</summary>
    private int GetMadeCount(ChocolateEntry entry)
    {
        return entry.QualifiedItemId != null
            && Game1.player.modData.TryGetValue(this.MadeKey(entry), out string? value)
            && int.TryParse(value, out int count)
            ? count
            : 0;
    }

    /// <summary>How many units of each recipe of the tier below must be made to unlock a tier, by the tier to unlock (Tier I is always unlocked).</summary>
    private static readonly int[] UnitsToUnlock = { 0, 0, 3, 3, 2 };

    /// <summary>The key which stores, in the player's save, that a tier was unlocked (the day it happened).</summary>
    private string UnlockKey(int tier) => this.UnlockKeys[tier];

    /// <summary>Whether the player unlocked a tier of chocolates. Tier I is always unlocked.</summary>
    private bool IsTierUnlocked(int tier) => tier <= 1 || Game1.player.modData.ContainsKey(this.UnlockKey(tier));

    /// <summary>Unlock the next tiers whose condition is met: every recipe of the tier below made 3 times (2 times for Tier IV). A tier can't unlock while the recipes of the tier below don't exist yet.</summary>
    private void UpdateUnlocks()
    {
        ChocolateEntry[] entries = this.CreateMenuEntries(revealLocked: true);
        for (int tier = 2; tier <= 4; tier++)
        {
            if (this.IsTierUnlocked(tier))
                continue;

            ChocolateEntry[] below = entries.Where(entry => entry.Tier == tier - 1).ToArray();
            if (below.Length == 0 || below.Any(entry => entry.QualifiedItemId is null || this.GetMadeCount(entry) < UnitsToUnlock[tier]))
                break;

            Game1.player.modData[this.UnlockKey(tier)] = Game1.Date.TotalDays.ToString();
            this.Monitor.Log($"Tier {tier} was unlocked.", LogLevel.Info);
        }
    }

    /// <summary>Show in the console, for Tier II, III and IV, whether it is unlocked and how many units of each recipe of the tier below are made.</summary>
    private void LogTierProgress()
    {
        ChocolateEntry[] entries = this.CreateMenuEntries(revealLocked: true);
        for (int tier = 2; tier <= 4; tier++)
        {
            ChocolateEntry[] below = entries.Where(entry => entry.Tier == tier - 1).ToArray();
            string state = this.IsTierUnlocked(tier) ? "unlocked" : "locked";
            string needs;
            if (below.Any(entry => entry.QualifiedItemId is null))
            {
                needs = $"needs {UnitsToUnlock[tier]} of each recipe of Tier {tier - 1}, which doesn't exist yet";
            }
            else
            {
                needs = $"needs {UnitsToUnlock[tier]} of each recipe of Tier {tier - 1}: " + string.Join(", ", below.Select(entry =>
                    $"{ItemRegistry.GetDataOrErrorItem(entry.QualifiedItemId).DisplayName} {Math.Min(this.GetMadeCount(entry), UnitsToUnlock[tier])}/{UnitsToUnlock[tier]}"));
            }

            this.Monitor.Log($"Tier {tier}: {state}, {needs}.", LogLevel.Info);
        }
    }

    /// <summary>Count one more chocolate of a recipe.</summary>
    private void AddMade(ChocolateEntry entry)
    {
        Game1.player.modData[this.MadeKey(entry)] = (this.GetMadeCount(entry) + 1).ToString();
        this.NotesDirty = true;
    }

    /// <summary>Add minutes to a game time such as 1850.</summary>
    private static int AddMinutes(int time, int minutes)
    {
        int total = time / 100 * 60 + time % 100 + minutes;
        return total / 60 * 100 + total % 60;
    }

    /// <summary>The assembly of the Moonlit Crown. The three fillings must be Gold or better and are given back when it fails; the Gem Cocoa and the two Memory Embers are lost.</summary>
    private ChocolateEntry CreateCrownEntry()
    {
        ChocolateIngredient Gold(string id) => new(new[] { $"(O){id}" }, 1, MinGold: true, Protected: true);
        return new ChocolateEntry(this.MoonlitCrownQualifiedId, 4, new[]
        {
            Gold(this.MemoryBeginningsId), Gold(this.HeartJourneyId), Gold(this.CrownMasteryId),
            new ChocolateIngredient(new[] { $"(O){this.GemCocoaId}" }, 5),
            new ChocolateIngredient(new[] { $"(O){this.MemoryEmberId}" }, 2)
        }, this.Helper.Translation.Get("menu.effect.moonlit-crown"), true);
    }

    /// <summary>Get the slots of the Chocolatier Table menu: the four Tier I chocolates, the two Tier II chocolates once Tier II unlocks, the two Tier III chocolates once Tier III unlocks, then the "?" silhouettes of the future recipes.</summary>
    /// <param name="revealLocked">Whether the recipes of a tier the player didn't unlock yet show as they are, which the unlock and the notes need. The menus show them as "?" silhouettes.</param>
    private ChocolateEntry[] CreateMenuEntries(bool revealLocked = false)
    {
        string cocoa = $"(O){this.GemCocoaId}";
        var milk = new[] { "(O)184", "(O)186", "(O)436", "(O)438" };
        ITranslationHelper t = this.Helper.Translation;

        var entries = new List<ChocolateEntry>
        {
            new($"(O){this.MoonlitBarId}", 1, new[] { new ChocolateIngredient(new[] { cocoa }, 1), new ChocolateIngredient(new[] { "(O)245" }, 2) },
                t.Get("menu.effect.moonlit-bar")),
            new($"(O){this.PhantomTruffleId}", 1, new[] { new ChocolateIngredient(new[] { cocoa }, 1), new ChocolateIngredient(milk, 1, t.Get("menu.any-milk")) },
                t.Get("menu.effect.phantom-truffle")),
            new($"(O){this.HoneyWispId}", 1, new[] { new ChocolateIngredient(new[] { cocoa }, 1), new ChocolateIngredient(new[] { "(O)340" }, 1) },
                t.Get("menu.effect.honey-wisp")),
            new($"(O){this.MidnightHeartId}", 1, new[] { new ChocolateIngredient(new[] { cocoa }, 1), new ChocolateIngredient(new[] { "(O)245" }, 1), new ChocolateIngredient(new[] { "(O)86" }, 1) },
                t.Get("menu.effect.midnight-heart"))
        };

        // Tier II: Maple Syrup, Hazelnut, Coffee Bean and Large Milk, each with a Twilight Spark from the hunt. They show as "?" until the tier unlocks.
        string spark = $"(O){this.TwilightSparkId}";
        if (revealLocked || this.IsTierUnlocked(2))
        {
            entries.Add(new($"(O){this.AutumnEmberId}", 2, new[] { new ChocolateIngredient(new[] { cocoa }, 2), new ChocolateIngredient(new[] { "(O)724" }, 1), new ChocolateIngredient(new[] { "(O)408" }, 3), new ChocolateIngredient(new[] { spark }, 1) },
                t.Get("menu.effect.autumn-ember")));
            entries.Add(new($"(O){this.DawnMochaId}", 2, new[] { new ChocolateIngredient(new[] { cocoa }, 2), new ChocolateIngredient(new[] { "(O)433" }, 3), new ChocolateIngredient(new[] { "(O)186" }, 1), new ChocolateIngredient(new[] { spark }, 1) },
                t.Get("menu.effect.dawn-mocha")));
        }
        else
        {
            entries.Add(new ChocolateEntry(null, 2, Array.Empty<ChocolateIngredient>(), ""));
            entries.Add(new ChocolateEntry(null, 2, Array.Empty<ChocolateIngredient>(), ""));
        }

        // Tier III: Starfruit, Truffle, Diamond, Ancient Fruit, Large Goat Milk and Void Essence, each with an Eclipse Essence from the hunt. They show as "?" until the tier unlocks.
        string eclipse = $"(O){this.EclipseEssenceId}";
        if (revealLocked || this.IsTierUnlocked(3))
        {
            entries.Add(new($"(O){this.StarlitPralineId}", 3, new[] { new ChocolateIngredient(new[] { cocoa }, 3), new ChocolateIngredient(new[] { "(O)268" }, 1), new ChocolateIngredient(new[] { "(O)430" }, 1), new ChocolateIngredient(new[] { "(O)72" }, 1), new ChocolateIngredient(new[] { eclipse }, 1) },
                t.Get("menu.effect.starlit-praline")));
            entries.Add(new($"(O){this.AncientReverieId}", 3, new[] { new ChocolateIngredient(new[] { cocoa }, 3), new ChocolateIngredient(new[] { "(O)454" }, 1), new ChocolateIngredient(new[] { "(O)438" }, 1), new ChocolateIngredient(new[] { "(O)769" }, 3), new ChocolateIngredient(new[] { eclipse }, 1) },
                t.Get("menu.effect.ancient-reverie")));
        }
        else
        {
            entries.Add(new ChocolateEntry(null, 3, Array.Empty<ChocolateIngredient>(), ""));
            entries.Add(new ChocolateEntry(null, 3, Array.Empty<ChocolateIngredient>(), ""));
        }

        // Tier IV: the three fillings of the Moonlit Crown, with the chocolates of the tiers below as protected components. They show as "?" until the tier unlocks.
        var egg = new[] { "(O)176", "(O)180" };
        if (revealLocked || this.IsTierUnlocked(4))
        {
            entries.Add(new($"(O){this.MemoryBeginningsId}", 4, new[] { new ChocolateIngredient(new[] { cocoa }, 3), new ChocolateIngredient(new[] { "(O)296" }, 5), new ChocolateIngredient(new[] { "(O)16" }, 3), new ChocolateIngredient(egg, 1, t.Get("menu.any-egg")), new ChocolateIngredient(new[] { $"(O){this.HoneyWispId}" }, 1, Protected: true) },
                t.Get("menu.effect.memory-of-beginnings"), true));
            entries.Add(new($"(O){this.HeartJourneyId}", 4, new[] { new ChocolateIngredient(new[] { cocoa }, 4), new ChocolateIngredient(new[] { "(O)348" }, 1), new ChocolateIngredient(new[] { "(O)424" }, 1), new ChocolateIngredient(new[] { "(O)336" }, 1), new ChocolateIngredient(new[] { $"(O){this.DawnMochaId}" }, 1, Protected: true) },
                t.Get("menu.effect.heart-of-the-journey"), true));
            entries.Add(new($"(O){this.CrownMasteryId}", 4, new[] { new ChocolateIngredient(new[] { cocoa }, 5), new ChocolateIngredient(new[] { "(O)74" }, 1, Protected: true), new ChocolateIngredient(new[] { "(O)337" }, 3), new ChocolateIngredient(new[] { "(O)852" }, 1, Protected: true), new ChocolateIngredient(new[] { $"(O){this.StarlitPralineId}" }, 1, Protected: true) },
                t.Get("menu.effect.crown-of-mastery"), true));
        }
        else
        {
            for (int i = 0; i < 3; i++)
                entries.Add(new ChocolateEntry(null, 4, Array.Empty<ChocolateIngredient>(), "", true));
        }

        // the assembly of the Moonlit Crown: it shows once the three fillings were made, and until then it stays a "?"
        bool fillingsMade = this.IsTierUnlocked(4) && entries.Where(entry => entry.Tier == 4 && entry.QualifiedItemId != null).All(entry => this.GetMadeCount(entry) > 0);
        if (fillingsMade)
        {
            entries.Add(this.CreateCrownEntry());
        }
        else
        {
            entries.Add(new ChocolateEntry(null, 4, Array.Empty<ChocolateIngredient>(), "", true));
        }

        return entries.ToArray();
    }

    /// <summary>Get the item data for the Chocolatier Table. Its sprites are 2 and 3 of the machines sheet: bare, and with a floating truffle.</summary>
    private BigCraftableData CreateChocolatierTableData()
    {
        return new BigCraftableData
        {
            Name = this.ChocolatierTableId,
            DisplayName = this.Helper.Translation.Get("item.chocolatier-table.name").ToString(),
            Description = this.Helper.Translation.Get("item.chocolatier-table.description").ToString(),
            Price = 0,
            Fragility = 0,
            CanBePlacedIndoors = true,
            CanBePlacedOutdoors = true,
            Texture = this.MachinesTextureAsset,
            SpriteIndex = 2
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
