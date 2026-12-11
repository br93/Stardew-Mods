# Testing

## Results (version 1.0.0)

Reported by the author on Linux (.NET 6 SDK, Stardew Valley 1.6.15, SMAPI 4.5.2). Results were reported by test
group, so not every row in the tables below was confirmed one by one. The tables remain the checklist for
retesting after changes.

| Area | Result |
|---|---|
| Tier IV rules (failure, no Quick Craft) | Passed |
| Moonlit Crown (item, icon, recipe with the Gold rule, slot, song, notes 9 and 10, the give commands) | Passed |
| Tier IV fillings (items, icons, recipes) | Passed |
| Moonlit Crown song (chords, long notes, counters row, instructions) | Passed |
| Gifts: Moonlit Crown and Midnight Heart (loved by all, Crown lines, normal friendship, the mark of the first Crown given) | Passed (end to end, on a new save) |
| Gifts: loved chocolates and own lines of Abigail, Sebastian, Haley, Emily, Penny and Leah | Passed |
| Gifts: loved chocolates and own lines of Maru, Alex, Shane, Elliott, Harvey and Sam | Passed |
| Gifts: loved chocolates and own lines of Robin, Demetrius, Caroline, Pierre, Lewis and Marnie | Passed |
| Gifts: loved chocolates and own lines of Jodi, Kent, Gus, Pam, George and Evelyn | Passed |
| Gifts: loved chocolates and own lines of Clint, Linus, Willy, Sandy, Leo and Krobus | Passed |
| Gifts: loved chocolates and own lines of Dwarf, Wizard, Jas and Vincent | Passed |
| Stage, note and status commands (refactor of the test commands) | Passed (end to end, on a new save) |
| Message of a new note in the book (four random lines) and "The pages end here." (rewritten to use less memory) | Passed |
| The "..." after the last note when the notes fill the page | Passed |
| Opening chests and other things with the book in hand (mouse and gamepad) | Passed |
| The message of a new note comes as soon as the player is free, and not for a note already read | Passed |
| Ghost's notes 4 to 8 in the new order and with the new texts | Passed |
| Minigame songs of Tier IV | Passed |
| Change keys of the minigame (keyboard, mouse and gamepad, per save, swap, Reset, Done) | Passed |
| Build, install and loading in SMAPI | Passed (with warning `CS9057`) |
| Letter stationery, text and title, delivered with the console command | Passed |
| Letter after harvesting a Sweet Gem Berry | Passed |
| Smaller stationery texture (320x204) | Passed |
| The Dance of the Moonlight Jellies (letter, Midnight Heart spent, +40 friendship per villager) | Passed |
| The final scene with the Old Mariner (letter, scene, note 11, achievement New Tomorrow) | Not tested |
| Every Heart Given (marks and achievement) | Passed |
| Garden pot harvest | Not tested |
| Berries which must not send the letter (bought, received, from a chest) | Passed |
| Gem Cocoa item | Passed |
| Spirit Roaster machine | Passed |
| Spirit Roaster crafting recipe | Passed |
| Second letter and recipe from the letter | Passed |
| Tier I chocolate items | Passed |
| Chocolatier Table item | Passed |
| Chocolatier Table crafting recipe | Passed |
| Chocolatier Table menu (mouse and keyboard) | Passed |
| Chocolatier Table menu with a gamepad | Passed |
| Quick Craft | Passed |
| Quick Craft, always normal quality | Passed |
| Recipe counters | Passed |
| Third letter | Passed |
| Traveling Cart offers | Passed |
| Moonlit Recipe Book item | Passed |
| Recipe book pages (mouse and keyboard) | Passed |
| Recipe book pages with a gamepad | Passed |
| Book button in the table menu | Passed |
| Ghost's Notes in the book | Passed |
| Ghost's Notes tab scrolling with a gamepad (right stick and D-pad) | Passed |
| Recipe book delivery | Passed |
| Minigame songs of Tier I | Passed |
| Minigame screen (keyboard and mouse) | Passed |
| Minigame screen with a gamepad | Passed |
| Make and Practice at the table (keyboard and mouse) | Passed |
| Make and Practice with a gamepad | Passed |
| Progression (tier unlocks) | Passed |
| Hunt materials (items) | Passed |
| Gentle ghost (keyboard and mouse) | Passed |
| Gentle ghost with a gamepad | Passed |
| Gentle ghost, one a day in each area | Passed |
| Tier II chocolates (items, recipes, 40 minutes, notes 3 and 4) | Passed |
| Minigame songs of Tier II and the B lane (keyboard and mouse) | Passed |
| Tier III chocolates (items, recipes, 1 hour, notes 5 and 6) | Passed |
| Minigame songs of Tier III and the Y lane (keyboard and mouse) | Passed |
| Minigame Y lane with a gamepad | Passed |
| Minigame B lane with a gamepad | Passed |
| Memory use | Not measured |

Use a **new save or a copy of a save**. Never test on your only copy.

## Console commands

This is the one place where the test commands are described. All the commands used in the tests below, to run in the SMAPI console with a save loaded. `player_add` and
`world_setseason` come from SMAPI's Console Commands mod, and `debug ...` commands are the game's own. Spaces
inside names need the quotes shown. The `moonlit_...` commands are the mod's own test commands: they stay in the mod
in the final versions too, to help test future updates. The stage and note commands are in their own tables after this one.

| Command | What it does |
|---|---|
| `debug mailForTomorrow br93.MoonlitConfections_Invitation` | Sends the invitation letter the next morning. |
| `debug seenmail br93.MoonlitConfections_Invitation false` | Marks the invitation as not received, so it can be received again. |
| `debug seenmail br93.MoonlitConfections_Invitation` | Marks the invitation as already read, which schedules the second letter for the next morning. |
| `debug seenmail br93.MoonlitConfections_RoasterLetter false` | Marks the second letter as not received, so it can be received again. |
| `debug mailForTomorrow br93.MoonlitConfections_WorkshopLetter` | Sends the third letter tomorrow. |
| `moonlit_give_tier1`, `moonlit_give_tier2`, `moonlit_give_tier3`, `moonlit_give_tier4` | Add to the backpack every ingredient to make each recipe of that tier once (Gem Cocoa, the hunt materials and the chocolates used as components included). Tier IV does not include the Moonlit Crown. They are the mod's own test commands. |
| `moonlit_give_crown` | Adds every ingredient of the Moonlit Crown: 5 Gem Cocoa, the three fillings in Gold quality, and 2 Memory Embers. It is the mod's own test command. |
| `moonlit_give_roaster` | Adds a Spirit Roaster to the backpack, ready to place. It is the mod's own test command. |
| `moonlit_give_table` | Adds a Chocolatier Table to the backpack, ready to place. It is the mod's own test command. |
| `moonlit_shop` | Opens the Traveling Cart shop, wherever you are. It's the mod's own test command. |
| `debug seenmail br93.MoonlitConfections_WorkshopLetter false` | Marks the third letter as not received, so it can be received again. |
| `world_setseason fall` | Sets the season to fall, when Sweet Gem Berries grow. |
| `player_add name "Rare Seed"` | Gives the seed which grows Sweet Gem Berries. |
| `debug growcrops 24` | Grows the crops 24 days, enough for a Sweet Gem Berry. |
| `player_add name "Sweet Gem Berry" 5` | Gives 5 Sweet Gem Berries. |
| `player_add (O)br93.MoonlitConfections_GemCocoa` | Gives a Gem Cocoa. |
| `player_add (BC)br93.MoonlitConfections_SpiritRoaster` | Gives a Spirit Roaster. |
| `player_add (O)br93.MoonlitConfections_TwilightSpark` | Gives a Twilight Spark. The others are `EclipseEssence` and `MemoryEmber`, in the same form. |
| `player_add (BC)br93.MoonlitConfections_ChocolatierTable` | Gives a Chocolatier Table. |
| `world_settime 2540` | Sets the time of the day (here 1:40 a.m.), to test the refusal after 2 a.m. |
| `debug warptocharacter Abigail` | Takes you to the villager, wherever they are. `debug wtc Abigail` is the short form. |
| `player_add (O)br93.MoonlitConfections_MoonlitBar` | Gives a Moonlit Bar. |
| `player_add (O)br93.MoonlitConfections_PhantomTruffle` | Gives a Phantom Truffle. |
| `player_add (O)br93.MoonlitConfections_HoneyWisp` | Gives a Honey Wisp. |
| `player_add (O)br93.MoonlitConfections_MidnightHeart` | Gives a Midnight Heart. |
| `player_add (O)br93.MoonlitConfections_RecipeBook` | Gives a Moonlit Recipe Book. |
| `moonlit_ghost` | Makes a gentle ghost appear two tiles in front of you. You can say which material it leaves (`moonlit_ghost twilight`, `moonlit_ghost eclipse` or `moonlit_ghost memory`). Without it, the material is the one of the Mines floor you are on (Twilight Spark if you are not in the Mines). It's the mod's own test command. |
| `moonlit_ghost_floors` | Shows the Mines floor of the gentle ghost of each of the three areas today, whether you reached the area and whether the ghost is waiting, collected or lost. `moonlit_ghost_floors reset` makes today's ghosts wait again. It's the mod's own test command. |
| `moonlit_festival` | Puts the ghost's letter *Lights on the Water* in the mailbox and turns the festival bonus on, here and now, without spending a Midnight Heart. It's the mod's own test command. |
| `moonlit_ending` | Takes you to the Beach and plays the final scene, whether or not the Crown was given. It's the mod's own test command. |
| `debug festival summer28` | Starts the festival of the Moonlight Jellies (sets season, day and time and warps you). |
| `moonlit_hearts_almost` | Marks all the villagers but Abigail as having got one of their chocolates, to test the last gift and the achievement Every Heart Given. It's the mod's own test command. |
| `moonlit_hearts_reset` | Clears the marks and the achievement Every Heart Given. It's the mod's own test command. |
| `moonlit_status` | Shows the stage the save is in, the list of stages, the letters, recipes, book, the counters of every chocolate, the notes reached, told and seen, the Moonlit Crown, and for Tier II, III and IV whether it is unlocked and how many units of each recipe of the tier below are made, out of the units needed. It's the mod's own test command. |
| `moonlit_minigame <song>` | Opens the rhythm minigame of a song, without the table, as practice (no cost and no reward). At the end the console shows the Perfect, Good and Miss counts, the score, the quality and the quantity. Songs: `moonlit-bar`, `phantom-truffle`, `honey-wisp`, `midnight-heart`, `autumn-ember`, `dawn-mocha`, `starlit-praline`, `ancient-reverie`, `memory-of-beginnings`, `heart-of-the-journey`, `crown-of-mastery` and `moonlit-crown`. With a wrong name, it lists the valid ones. It's the mod's own test command. |
| `debug craftingrecipe br93.MoonlitConfections_SpiritRoaster` | Teaches the Spirit Roaster crafting recipe. |
| `debug craftingrecipe br93.MoonlitConfections_ChocolatierTable` | Teaches the Chocolatier Table crafting recipe. |
| `player_add name "Hardwood" 10` | Gives 10 Hardwood, for the recipe test. |
| `player_add name "Iron Bar" 5` | Gives 5 Iron Bars, for the recipe test. |
| `player_add name "Coal" 5` | Gives 5 Coal, for the recipe test. |
| `player_add name "Refined Quartz" 1` | Gives 1 Refined Quartz, for the recipe test. |
| `player_add name "Parsnip"` | Gives a Parsnip, to test an item the Spirit Roaster must refuse. |

### Stage commands

Each one takes the save to the **end** of a stage, with all the stages before it, and clears what comes after. They
only change flags, letters, recipes learned, the recipe book and the counters: never the season, the day, money or
ingredients (use the `moonlit_give_...` commands for those). The letters of stages 1, 2, 4 and 12 arrive the next morning,
so sleep to see them.

| Command | Stage | Action it simulates | What it leaves in the save | What you see |
|---|---|---|---|---|
| `moonlit_stage_clean` | 0, clean save | Starting a new game with the mod just installed, before doing anything it asks | Nothing of the mod: no flags, letters, recipes, book or counters | No trace of the mod |
| `moonlit_stage_first_harvest` | 1, first harvest | Harvesting your first Sweet Gem Berry from a crop you planted | Letter 1 arrives tomorrow | After sleeping, the invitation is in the mailbox |
| `moonlit_stage_letter1_read` | 2, letter 1 read | Opening and reading the invitation (A Sweet Invitation) | Invitation read, letter 2 arrives tomorrow | After sleeping, the second letter is in the mailbox |
| `moonlit_stage_letter2_read` | 3, letter 2 read | Opening the second letter (A Question of Warmth), reading it and closing it, which teaches the Spirit Roaster recipe | Second letter read, Spirit Roaster recipe learned | The Spirit Roaster is in the crafting list |
| `moonlit_stage_first_cocoa` | 4, first Gem Cocoa | Making the first Gem Cocoa in the Spirit Roaster and taking it to the backpack | Letter 3 arrives tomorrow | After sleeping, the third letter is in the mailbox |
| `moonlit_stage_letter3_read` | 5, letter 3 read | Opening and reading the third letter (A Proper Workshop) | Third letter read | The Traveling Cart offers the table recipe and the ready table |
| `moonlit_stage_table_bought` | 6, table bought | Buying the Chocolatier Table recipe (or the ready table) at the Traveling Cart | Table recipe learned and "table bought" mark | The table is in the crafting list and the cart no longer offers it |
| `moonlit_stage_tier1_done` | 7, Tier I made | Making each of the four Tier I chocolates 3 times at the table, which unlocks Tier II, and waking up the next morning with the recipe book | The four Tier I at 3, Tier II unlocked, recipe book received (and put in the backpack) | Book with notes 1 and 2 (stars on them), and the Tier II chocolates in the table menu |
| `moonlit_stage_tier2_done` | 8, Tier II made | Making each of the two Tier II chocolates 3 times at the table, which unlocks Tier III | The two Tier II at 3, Tier III unlocked | The Tier III chocolates in the table menu, notes 1 to 4 |
| `moonlit_stage_tier3_done` | 9, Tier III made | Making each of the two Tier III chocolates 2 times at the table, which unlocks Tier IV | The two Tier III at 2, Tier IV unlocked | The Tier IV fillings in the table menu, notes 1 to 6 |
| `moonlit_stage_fillings_done` | 10, Tier IV fillings made | Making each of the three Tier IV fillings once, in the minigame | The three fillings at 1 | The Moonlit Crown recipe in the table menu, notes 1 to 8 |
| `moonlit_stage_crown_made` | 11, Moonlit Crown made | Making the Moonlit Crown in the minigame | The Crown at 1 and "ingredients together" | The Crown as made, notes 1 to 10 and "..." after them |
| `moonlit_stage_crown_gifted` | 12, Crown given as a gift | Giving the Moonlit Crown to a villager | The mark "the Crown was given", the ending letter arrives tomorrow | `moonlit_status` shows it given. After sleeping, the letter *The Tide Has Turned* is in the mailbox |
| `moonlit_stage_ending_letter` | 13, ending letter read | Reading the ending letter | The letter read | The scene plays when you enter the Beach |
| `moonlit_stage_ending_seen` | 14, ending scene seen | Watching the scene on the Beach | The mark "scene seen" and the scene counted as seen | Note 11 in the book. The achievement is not given by this command, only by the scene |

From stage 7 on, the notes reached count as already told (no message in the corner) and none as seen (a star on each).

### Note commands

Each one takes the save to the moment a note is reached: the table is bought, the book is received, and only what that
note needs is made. The notes before it count as told and seen, so the note shows with a star and the message of the
corner comes right away.

| Command | Note | Action it simulates | What it leaves in the save |
|---|---|---|---|
| `moonlit_note1_book_received` | 1 | Waking up the morning after the first chocolate, when the recipe book arrives | Book received (and in the backpack), nothing made |
| `moonlit_note2_tier1_made` | 2 | Making the fourth different Tier I chocolate for the first time | The four Tier I made once |
| `moonlit_note3_first_tier2` | 3 | Making the first Tier II chocolate, after making 3 of each Tier I to unlock Tier II | The four Tier I at 3, Tier II unlocked, the first Tier II made once |
| `moonlit_note4_tier2_made` | 4 | Making the second different Tier II chocolate for the first time | The two Tier II made once |
| `moonlit_note5_first_tier3` | 5 | Making the first Tier III chocolate, after making 3 of each Tier II to unlock Tier III | The two Tier II at 3, Tier III unlocked, the first Tier III made once |
| `moonlit_note6_tier3_made` | 6 | Making the second different Tier III chocolate for the first time | The two Tier III made once |
| `moonlit_note7_first_filling` | 7 | Making the first Tier IV filling, after making 2 of each Tier III to unlock Tier IV | The two Tier III at 2, Tier IV unlocked, the first filling made once |
| `moonlit_note8_fillings_made` | 8 | Making the third different Tier IV filling for the first time | The three fillings made once |
| `moonlit_note9_crown_ingredients` | 9 | Gathering in the backpack everything the Moonlit Crown asks for (the three Gold fillings, 5 Gem Cocoa and 2 Memory Embers) | "Ingredients together" mark of the Moonlit Crown |
| `moonlit_note10_crown_made` | 10 | Making the Moonlit Crown in the minigame | The Crown made once |
| `moonlit_note11_ending` | 11 | Watching the final scene on the Beach | The Crown made and given, the scene seen |

## Letter stationery and text

To receive the letter without harvesting, use the SMAPI console commands (with a save loaded):

```
debug seenmail br93.MoonlitConfections_Invitation false
debug mailForTomorrow br93.MoonlitConfections_Invitation
```

The first command allows the letter to be received again. Sleep, then open the mailbox.

| Step | Expected result |
|---|---|
| Open the letter | Purple night paper with a gold frame and a small gold moon at the top right. |
| Read the text | White, readable, inside the paper. Line breaks and the player name display correctly. |
| Check the signature | The dash before "A friend who still remembers the taste" displays correctly. |
| Open the letter collection | The title "A Sweet Invitation" is listed and the letter can be read again. |

## First harvest

To get a ripe berry quickly, use the SMAPI console commands on a copy of the save:

```
world_setseason fall
player_add name "Rare Seed"
debug growcrops 24
```

Plant the seed in tilled soil, water it, then run `debug growcrops 24`. First run
`debug seenmail br93.MoonlitConfections_Invitation false` if the save already got the letter.

| Step | Expected result |
|---|---|
| Harvest the berry with the action button (right-click on PC) | The letter arrives in the mailbox the next morning, once. |
| Harvest another berry later | No second letter. |
| Harvest a berry in a garden pot | The letter arrives. |
| Buy or receive a berry, or take one from a chest, with no letter received | No letter. |
| Let Junimos harvest the berry | No letter (known limitation). |
| Quit and reload after the harvest, before sleeping | The letter still arrives the next morning. |

## Gem Cocoa

To get the item, use the SMAPI console command `player_add (O)br93.MoonlitConfections_GemCocoa`.

| Step | Expected result |
|---|---|
| Check the item in the inventory | An orange cocoa pod with a violet stripe, name "Gem Cocoa" and a description about a roasted Sweet Gem Berry. |
| Try to eat it | It can't be eaten. |
| Sell it in the shipping bin or at a shop | 500g each. With the Artisan profession the price stays 500g. |
| Check the collections tab | It isn't listed in the shipping collection. |
| Store it in a chest, sleep, reload | The item is still there with the same image and text. |

## Tier I chocolates

To get the four chocolates, use the SMAPI console commands for each one (see the commands above).

| Step | Expected result |
|---|---|
| Check the four in the inventory | Moonlit Bar (a bar of 3x3 squares with a moon engraved on one), Phantom Truffle (a plain round truffle with a little violet dust), Honey Wisp (a disc with golden honey) and Midnight Heart (a violet heart). Names and descriptions as in the design. |
| Eat a Moonlit Bar | Restores 120 energy and 54 health, with no buff. Silver, gold and iridium restore more, as with the game's food. |
| Eat a Phantom Truffle | Restores 30 energy and gives +1 speed. The buff tooltip shows about 5 minutes. |
| Eat a Honey Wisp | Restores 30 energy and gives +2 luck. The buff tooltip shows about 6 minutes. |
| Try to eat a Midnight Heart | It can't be eaten. |
| Sell them in the shipping bin or at a shop | 780g, 813g, 780g and 780g. The Artisan profession raises them by 40%. |
| Check the collections tab | None are listed in the shipping collection. |
| Check the category in the tooltip | They show as Artisan Goods. |
| Store them in a chest, sleep, reload | The items are still there, with the same images and text. |

## Spirit Roaster

To get the machine and berries, use the SMAPI console commands
`player_add (BC)br93.MoonlitConfections_SpiritRoaster` and `player_add name "Sweet Gem Berry" 5`.

| Step | Expected result |
|---|---|
| Check the machine in the inventory and place it on the farm | Iron cauldron on a stone base, with a gold moon, and the right name and description. |
| Place another one indoors, in a building | It can be placed indoors too. |
| Put in one Sweet Gem Berry | One berry is used and the cauldron shows the lit frame (violet flame). |
| Put in another item, such as a Parsnip | Nothing happens and nothing is used. |
| Sleep one night | It's still working. |
| Sleep a second night | The cauldron is ready with the item bubble. Collecting gives 5 Gem Cocoa, normal quality, and the cauldron returns to the idle frame. |
| Repeat with silver, gold and iridium berries | Always 5 normal Gem Cocoa. |
| Put in berries with a full inventory | The game's usual full inventory message appears and nothing is lost. |
| Pick up the machine while it works, or sleep, quit and reload | It keeps its state and the right sprite. |

## Second letter

The second letter, *A Question of Warmth*, arrives the morning after the invitation was read, with the Spirit
Roaster recipe attached. Use a save where neither letter was received, or reset them with
`debug seenmail ... false` (see the commands above).

| Step | Expected result |
|---|---|
| Receive the invitation but don't open it, then sleep | No second letter yet. |
| Open the invitation, then sleep | The second letter arrives the next morning, once. |
| Open the second letter | Same purple paper, readable white text, the title "A Question of Warmth" and the Spirit Roaster recipe attached. |
| Close the letter | The recipe is learned and appears in the crafting menu. |
| Sleep again | No third letter. |
| Update the mod on a save that already read the invitation (or use `debug seenmail br93.MoonlitConfections_Invitation`), then sleep | The second letter arrives the next morning. |
| Check the letter collection | The title "A Question of Warmth" is listed and the letter can be read again. |

## Spirit Roaster recipe

The recipe is learned from the second letter (see below). To learn it faster, use the SMAPI console command
`debug craftingrecipe br93.MoonlitConfections_SpiritRoaster`.

| Step | Expected result |
|---|---|
| Open the crafting menu on a new save, before learning the recipe | The Spirit Roaster isn't listed. |
| Learn the recipe with the command, then open the crafting menu | It's listed at the end of the list, with the Spirit Roaster name and its image. |
| Check the ingredients | 10 Hardwood, 5 Iron Bar, 5 Coal and 1 Refined Quartz. |
| Craft it without all the ingredients | It can't be crafted. |
| Craft it with all of them | The materials are used and the machine goes to the inventory. Many can be crafted. |
| Sleep, quit and reload after learning the recipe | The recipe is still known. |

## Chocolatier Table

To get the table, use the SMAPI console command `player_add (BC)br93.MoonlitConfections_ChocolatierTable`. This
version only adds the item: the menu, recipe, letter and shop come in later tasks.

| Step | Expected result |
|---|---|
| Look at the item in the inventory | Name "Chocolatier Table", a stone pedestal with a chocolate bar on its front, and the description "A cool stone table, ready for spoons, patience and moonlight." |
| Place it on the farm, and in the house | It can be placed in both. The sprite is the bare pedestal, with no floating truffle. |
| Pick it up with the pickaxe or axe, and place it again | It returns to the inventory and can be placed again. |
| Place the Spirit Roaster next to it | Both look right, and the Spirit Roaster still shows the lit flame while it works. |
| Click or use an item on the table | Nothing happens and there are no errors in the SMAPI console. |
| Sleep, quit and reload with the table placed | The table is still there, with the same image. |

## Chocolatier Table recipe

Nothing teaches this recipe yet (the Traveling Cart will, in a later version), so learn it with the SMAPI console
command `debug craftingrecipe br93.MoonlitConfections_ChocolatierTable`. To get the materials, use
`player_add name "Hardwood" 5`, `player_add name "Gold Bar" 3` and
`player_add (O)br93.MoonlitConfections_GemCocoa 3`.

| Step | Expected result |
|---|---|
| Open the crafting menu on a new save, before learning the recipe | The Chocolatier Table isn't listed. |
| Learn the recipe with the command, then open the crafting menu | It's listed at the end of the list, with the table name and its image. |
| Check the ingredients | 5 Hardwood, 3 Gold Bar and 3 Gem Cocoa, with the Gem Cocoa name and image. |
| Craft it without all the ingredients | It can't be crafted. |
| Craft it with all of them | The materials are used and the table goes to the inventory. Many can be crafted. |
| Sleep, quit and reload after learning the recipe | The recipe is still known. |

## Chocolatier Table menu

Place a table (`player_add (BC)br93.MoonlitConfections_ChocolatierTable`) and carry some ingredients:
`player_add (O)br93.MoonlitConfections_GemCocoa 2`, `player_add name "Sugar" 2`, `player_add name "Honey"`,
`player_add name "Milk"` and `player_add name "Goat Milk"`.

| Step | Expected result |
|---|---|
| Click the table (action button) standing next to it | The menu opens with the title "Chocolatier Table" and a sound. |
| Click it from far away | The menu doesn't open. |
| Look at the window | The whole title "Chocolatier Table" is inside the frame, and nothing goes past the borders. |
| Look at the grid | One row per tier, each with its label and a line: Tier I has the 4 chocolate icons (Moonlit Bar, Phantom Truffle, Honey Wisp, Midnight Heart), Tier II and Tier III have 2 slots with "?" each, and Tier IV has 4 (the three fillings and the assembly of the Moonlit Crown). |
| Click each chocolate | It's highlighted, and the panel shows its name, description and ingredients, with no effect (it is only in the book). |
| Check the ingredients | Moonlit Bar: Gem Cocoa 1, Sugar 2. Phantom Truffle: Gem Cocoa 1, Milk (any) 1. Honey Wisp: Gem Cocoa 1, Honey 1. Midnight Heart: Gem Cocoa 1, Sugar 1, Earth Crystal 1. |
| Check the amounts | They show what you carry as `have/need`, in red while you carry less than needed. Both Milk and Goat Milk count for Phantom Truffle. |
| Put items in a chest and open the menu | Items in chests aren't counted. |
| Look for the effect in the panel | There is no "Effect" line in the table menu. The effects are in the recipe book. |
| Click a "?" slot | The panel shows "?" and "A recipe you haven't discovered yet." |
| Close with the X button, Esc and the menu button (E) | The menu closes each time. |
| Use a gamepad (or snappy menus) | The cursor snaps to the slots, the directions move between them, A selects, B closes. |
| Open it again with different amounts | The numbers update. |
| Click the Spirit Roaster and other objects near the table | They still work as before. |

## Quick Craft

Have a placed table and ingredients for several chocolates, for example
`player_add (O)br93.MoonlitConfections_GemCocoa 20`, `player_add name "Sugar" 20`, `player_add name "Honey" 5`,
`player_add name "Milk" 5` and `player_add name "Earth Crystal" 3`.

| Step | Expected result |
|---|---|
| Open the menu and select a chocolate | A "Quick Craft" button shows at the bottom of the panel, between "Make" and "Practice" (see Make and Practice at the table). It does nothing on "?" slots. |
| Press it without the ingredients (sell or drop them) | The button is grey. Pressing it plays a sound, shows a red message "The table stays quiet. Something is missing." and spends nothing. |
| Press it with the ingredients | The menu closes, the ingredients are spent from the backpack, and the clock moves 20 minutes. |
| Look at the result | A reward sound plays, the usual "+1" item message shows (with no quality text), and the chocolate is in the backpack. |
| Look at the table afterwards | The floating chocolate truffle shows for about 8 seconds and then goes away. |
| Make each of the four chocolates | Each gives its own item, and takes exactly the ingredients listed in the menu (any milk works for the Phantom Truffle). |
| Make about 20 of each Tier I chocolate | All of them come out with normal quality, with no star. Prices and the Artisan bonus work as before. |
| Make several on different days, with good and bad luck (the luck shows in the fortune teller TV) | Quick Craft still gives only 1 chocolate, always with normal quality. |
| Fill the backpack and make one | The chocolate drops at your feet, and can be picked up. |
| Put the ingredients in a chest only | They aren't used, and the button stays grey. |
| Set the time to 2540 with `world_settime 2540` and press it | A red message "The moon has set. Even ghosts rest. Try again tomorrow." shows, and nothing is spent and the time doesn't move. |
| Set the time to 2500 and press it | It works, and the clock goes to 2520. |
| Make one during the day, with other machines and NPCs around | Lighting, machines and NPCs keep up with the new time, with no errors in the SMAPI console. |
| Sleep, quit and reload after making chocolates | The chocolates are still there and the table has no truffle floating. |

## Tier II chocolates

Place a table, run `moonlit_stage_table_bought` first and carry ingredients for the four Tier I chocolates (see Quick Craft),
plus `player_add (O)br93.MoonlitConfections_GemCocoa 20`, `player_add (O)br93.MoonlitConfections_TwilightSpark 5`,
`player_add name "Maple Syrup" 3`, `player_add name "Hazelnut" 9`, `player_add name "Coffee Bean" 9` and
`player_add name "Large Milk" 3`. `player_add (O)br93.MoonlitConfections_AutumnEmber` and `..._DawnMocha` give the chocolates.
The six icons (four Tier I and two Tier II) are in a new sheet, so look at all of them.

| Step | Expected result |
|---|---|
| Look at the Tier I icons in the menu, the book and the inventory | The Moonlit Bar is a bar of 3x3 squares with no wrapper and the Phantom Truffle is a round truffle with no cup. The Honey Wisp and the Midnight Heart are as before. |
| Open the table menu before unlocking Tier II | Tier II shows its two "?" slots, as before. Run `moonlit_status` to check: Tier II locked. |
| Make 3 of each Tier I chocolate (Quick Craft), then open the menu | The two Tier II slots now show the icons of Autumn Ember (a dark leaf with glowing orange veins) and Dawn Mocha (a pale mocha bonbon with a coffee bean mark and a golden glow). |
| Open the recipe book, Tier II tab | The same two recipes show, with "Discovered: 0 of 2" and, in each, the name, price, description, ingredients and effect. |
| Select Autumn Ember in the table menu | The description and the 4 ingredients (Gem Cocoa 2, Maple Syrup 1, Hazelnut 3, Twilight Spark 1) fit above the buttons, with no overlap and no effect line. |
| Select Autumn Ember in the book | Ingredients: Gem Cocoa x2, Maple Syrup x1, Hazelnut x3, Twilight Spark x1. Sells for 1600g. The effect ("Restores 200 energy and 90 health. +3 Defense for 7 minutes.") is at the bottom, after scrolling. |
| Select Dawn Mocha in the book | Ingredients: Gem Cocoa x2, Coffee Bean x3, Large Milk x1, Twilight Spark x1. Sells for 1800g. The effect is "Restores 50 energy. +2 Speed and +1 Farming for 7 minutes." |
| Scroll the book with the mouse wheel, then with the arrows on the right | The page moves a line or two at a time. The up arrow shows only when you can go up and the down arrow only when you can go down. A row that doesn't fit whole is hidden until you scroll to it, and nothing goes past the window frame. |
| Select another recipe, or change tab | The page goes back to the top. |
| Make the window smaller so the table menu details don't fit above the buttons | The description and ingredients scroll with the wheel and the arrows, and never go over the Make, Quick Craft and Practice buttons. |
| Gamepad: push the right stick up and down in the table menu and in the book | The details scroll. |
| Gamepad: on the Ghost's Notes tab, push the right stick or press the D-pad up and down with more notes than fit the page (7 and 8 do that) | The page of notes moves, with the same "shwip" as the arrows. |
| Check that a Goat Milk or a plain Milk doesn't work for Dawn Mocha | Only the Large Milk counts (a Large Goat Milk doesn't). |
| Press Quick Craft for Autumn Ember | The ingredients are spent and the clock moves 40 minutes. You get 1 Autumn Ember of normal quality, and the menu shows "Made: 1". |
| Press Quick Craft for a Tier I chocolate | It still takes 20 minutes. |
| Set the time to 2520 (`world_settime 2520`) and press Quick Craft for a Tier II chocolate | The red message "The moon has set. Even ghosts rest. Try again tomorrow." shows, and nothing is spent, because 40 minutes would reach 2 a.m. |
| Set the time to 2510 and press it | It works, and the clock goes to 2550. |
| Eat an Autumn Ember | Restores 200 energy and 90 health, and the buff tooltip shows +3 defense for about 7 minutes. |
| Eat a Dawn Mocha | Restores 50 energy, and the buff shows +2 speed and +1 farming for about 7 minutes. |
| Look at their category and price in the shipping bin | Artisan Goods. They sell for 1600g and 1800g, and the Artisan profession raises them by 40%. |
| Press Make or Practice on a Tier II chocolate | Nothing happens: their songs come in the next step. The table menu stays open. |
| Make your first Tier II chocolate, then open the book | The star shows on the Ghost's Notes tab. After opening it, the third note shows: "There were lights on the water that night. I remember how they shone. I do not remember what I meant to say." |
| Make the other Tier II chocolate, then open the book | The star shows again, and the fourth note shows: "A cart came by with strange seeds. I bought them all, and for once I knew exactly who I was buying for." |
| Make 3 of each Tier II chocolate, then run `moonlit_status` | Tier III is unlocked, and it shows the two Tier II chocolates at 3/3. Tier IV is locked. |
| Run `moonlit_stage_table_bought` and open the table menu | The Tier II slots go back to "?" and the notes are gone. |
| Sleep, quit and reload | The chocolates, the counts and the notes are still there. |

## Tier III chocolates

Place a table, run `moonlit_stage_table_bought` first and carry the ingredients of Tier I and Tier II (see Quick Craft and Tier II
chocolates). Use `moonlit_status` to follow the progression. To get to Tier III quickly, make 3 of each Tier I and Tier II
chocolate with Quick Craft. For the Tier III ingredients: `player_add (O)br93.MoonlitConfections_GemCocoa 20`,
`player_add (O)br93.MoonlitConfections_EclipseEssence 5`, `player_add name "Starfruit" 3`, `player_add name "Truffle" 3`,
`player_add name "Diamond" 3`, `player_add name "Ancient Fruit" 3`, `player_add name "Goat Milk" 3` (a Large Goat Milk
is `player_add (O)438 3`), and `player_add name "Void Essence" 9`. The chocolates themselves are
`player_add (O)br93.MoonlitConfections_StarlitPraline` and `..._AncientReverie`.

| Step | Expected result |
|---|---|
| Look at the two new icons | Starlit Praline is a round night-violet praline with a gold star on it and little white sparkles. Ancient Reverie is a dark tablet with a teal rune and a wisp of mist rising from it. |
| Open the table menu before unlocking Tier III | Tier III shows its two "?" slots, as before. `moonlit_status` says Tier III is locked. |
| Make 3 of each Tier II chocolate (Quick Craft) and open the menu | The two Tier III slots show the new icons. The Tier IV slots are still "?". |
| Open the recipe book, Tier III tab | The two recipes show with "Discovered: 0 of 2". |
| Select Starlit Praline in the table menu | The description and the 5 ingredients (Gem Cocoa 3, Starfruit 1, Truffle 1, Diamond 1, Eclipse Essence 1) show with no overlap and no effect line. They scroll if they don't fit. |
| Select Starlit Praline in the book | Ingredients: Gem Cocoa x3, Starfruit x1, Truffle x1, Diamond x1, Eclipse Essence x1. Sells for 3200g. The effect "Restores 300 energy and 135 health. +2 Luck for 10 minutes." is there after scrolling. |
| Select Ancient Reverie in the table menu and in the book | Ingredients: Gem Cocoa 3, Ancient Fruit 1, Large Goat Milk 1, Void Essence 3, Eclipse Essence 1. Sells for 3600g. The effect is "Restores 100 energy. +1 Mining and +1 Foraging for 10 minutes." |
| Check that only a Large Goat Milk works for Ancient Reverie | A plain Goat Milk or a Milk doesn't count. |
| Press Quick Craft for Starlit Praline | The ingredients are spent and the clock moves 1 hour. You get 1 Starlit Praline of normal quality, and "Made: 1" shows. |
| Press Quick Craft for a Tier II chocolate | It still takes 40 minutes, and a Tier I chocolate 20 minutes. |
| Set the time to 2500 and press Quick Craft for a Tier III chocolate | The red message "The moon has set. Even ghosts rest. Try again tomorrow." shows, and nothing is spent, because 1 hour would pass 2 a.m. |
| Eat a Starlit Praline | Restores 300 energy and 135 health, and the buff shows +2 luck for about 10 minutes. |
| Eat an Ancient Reverie | Restores 100 energy, and the buff shows +1 mining and +1 foraging for about 10 minutes. |
| Look at their category and price | Artisan Goods. They sell for 3200g and 3600g, and the Artisan profession raises them by 40%. |
| Press Make or Practice on a Tier III chocolate | Nothing happens: their songs come in the next step. The table menu stays open. |
| Make your first Tier III chocolate, then open the book | The star shows on the Ghost's Notes tab. After opening it, the fifth note shows: "I practiced the words while I stirred. They never came out the same way twice." |
| Make the other Tier III chocolate, then open the book | The star shows again, and the sixth note shows: "I reached the door with everything I had gathered to say. Out loud, it all grew so small that I stood there until the light changed, and went home." |
| Make 2 of each Tier III chocolate, then run `moonlit_status` | Tier IV is unlocked (it needs 2 of each Tier III recipe). The three Tier IV fillings show in the menu, and the fourth slot is still "?". |
| Run `moonlit_stage_table_bought` and open the table menu | The Tier II and Tier III slots go back to "?" and the notes are gone. |
| Sleep, quit and reload | The chocolates, the counts and the notes are still there. |

## Recipe counters

Use a placed table and enough ingredients to make several chocolates (see the commands in Quick Craft).

| Step | Expected result |
|---|---|
| Open the menu on a save where nothing was made | Every chocolate shows "Made: 0" at the right of its name. |
| Make one Moonlit Bar and open the menu | The Moonlit Bar shows "Made: 1", and the other three still show "Made: 0". |
| Make 3 more of the same chocolate | It shows "Made: 4". |
| Make each of the other chocolates | Each counts separately. |
| Press Quick Craft without ingredients or after 2 a.m. | The count doesn't change, since nothing was made. |
| Sleep, quit and reload | The counts are the same. |
| Start another save, or a new farm | It starts at zero and doesn't share the counts. |
| Select a "?" slot | No "Made" line, only the text of the recipe not discovered yet. |
| Look at the name line of a long name, such as "Phantom Truffle" | The name and "Made: N" fit side by side without overlapping. |

## Third letter

Use a save where the second letter was read (see the second letter above), and where the third letter wasn't
received. To get Gem Cocoa, use `player_add (O)br93.MoonlitConfections_GemCocoa 3`. To read the letter without
waiting, use `debug mailForTomorrow br93.MoonlitConfections_WorkshopLetter` and sleep.

| Step | Expected result |
|---|---|
| Get Gem Cocoa on a save where the second letter wasn't read yet, and sleep | No third letter arrives. |
| Get Gem Cocoa after reading the second letter, and sleep | The next morning the mailbox has a letter. |
| Open it | Same purple paper, readable white text, the title "A Proper Workshop" and the ghost's signature. No recipe is attached. |
| Check the text | It's short and mysterious: it mentions the cauldron, cool stone, a spoon and moonlight, and tells the player to seek the pig in the fez and spectacles. It doesn't name the table or explain what to do. |
| Get more Gem Cocoa and sleep | The letter doesn't arrive again. |
| Take the Gem Cocoa from a Spirit Roaster that finished working | Same result as with the console command. |
| Start with Gem Cocoa already in the backpack, with the second letter read, and sleep | The letter arrives the next morning, even without a new collection. |
| Sleep, quit and reload | The letter is in the collection and can be read again. |

## Traveling Cart offers

Use a save where the recipe isn't known: if you learned it with `debug craftingrecipe`, run `moonlit_stage_letter3_read` first (it forgets the table recipe and makes the table offer come back after a purchase). Give yourself gold with
`player_add money 10000`, then open the shop with `moonlit_shop` (the same list the cart shows).

| Step | Expected result |
|---|---|
| Open the shop before reading the third letter | The recipe and the table aren't in the list. |
| Read the third letter (`debug mailForTomorrow br93.MoonlitConfections_WorkshopLetter`, sleep, read it), then open the shop | The first two entries are the Chocolatier Table recipe (2,000g) and the Chocolatier Table (6,000g), before the cart's other items. |
| Check the names, images and prices | Recipe: the table image with "recipe" in the name, 2,000g. Table: its own image, 6,000g. |
| Buy the recipe | 2,000g are spent and the recipe is learned: it shows in the crafting menu. The recipe offer is gone from the list. |
| Buy the table | 6,000g are spent and the table goes to the backpack. It can't be bought a second time in the same visit. |
| Open the shop again, or on the next visit of the real cart | Neither offer shows, since both were bought. |
| Buy only the table first on another copy of the save | The recipe offer still shows until you learn it, and the table offer is gone. |
| Craft a table without ever buying one (the recipe known, shop closed) | The table offer still shows, because crafting doesn't count as buying. |
| Try to buy with too little gold | The game refuses, as with any item. |
| Sleep, quit and reload after buying | The offers stay gone. |
| Go to the cart on a Friday or Sunday | The same offers show, at the cart. |

## Moonlit Recipe Book item

To get the item, use the SMAPI console command `player_add (O)br93.MoonlitConfections_RecipeBook`. At this step the
book is only an item: it has no pages and can't be opened yet.

| Step | Expected result |
|---|---|
| Check the item in the inventory | A purple book with a golden crescent moon and a star, name "Moonlit Recipe Book" and the description "Pages that fill themselves in as you cook. The handwriting isn't yours." |
| Try to eat it | It can't be eaten. |
| Try to drag it to the trash can | The game refuses and the book stays. |
| Put it in the shipping bin | The game refuses and the book stays. |
| Try to sell it at a shop (for example `moonlit_shop`) | Not decided yet: the game doesn't block selling to shops, so write down whether it can be sold, and for how much. |
| Try to give it to a villager as a gift | The game refuses, as for an item nobody wants. |
| Check the collections tab | It isn't listed in the shipping collection. |
| Store it in a chest, sleep, reload | The item is still there with the same image and text. |

## Recipe book pages

Get the book with `player_add (O)br93.MoonlitConfections_RecipeBook`, then select it in the toolbar and press the
action button (right click, as to eat something).

| Step | Expected result |
|---|---|
| Hold the book and press the action button | The book opens with the title "Moonlit Recipe Book" inside the frame. The Tier I tab is open. |
| Look at the tabs | Five tabs in a row under the title: Tier I, Tier II, Tier III, Tier IV and Ghost's Notes. The open one is bright and the others are dimmer. |
| Look at the Tier I tab | "Discovered: 4 of 4", four icons in a row (Moonlit Bar, Phantom Truffle, Honey Wisp, Midnight Heart), the first selected. |
| Look at the details of Moonlit Bar | Its name, "Sells for 780g" on the right of the name, the description, the ingredients with an icon and an amount each (Gem Cocoa x1, Sugar x2) and the effect (it scrolls into view if the window is small). |
| Click each of the other three | Phantom Truffle: Gem Cocoa x1, Milk (any) x1, sells for 813g. Honey Wisp: Gem Cocoa x1, Honey x1. Midnight Heart: Gem Cocoa x1, Sugar x1, Earth Crystal x1, not edible. |
| Check that nothing shows what you carry | The book only lists amounts needed. It has no red numbers and no Quick Craft button. |
| Open the Tier II tab | "Discovered: 0 of 2", two slots with "?", and the text "A recipe you haven't discovered yet." on the right. |
| Open Tier III and Tier IV | Tier III shows 2 slots and Tier IV shows 4, all with "?" ("Discovered: 0 of 4" for Tier IV). |
| Open the Ghost's Notes tab | The text "The pages are blank, for now." |
| Press Esc, the menu key or the X | The book closes. |
| Hold the book and point at a chest, then press the action button (mouse right-click, and the A button of the gamepad facing it) | The chest opens, and the book doesn't. The same with a machine, a door, the mailbox, the shipping bin, a villager and an animal. |
| Hold the book and point at the ground or at nothing, then press the action button | The book opens. |
| With a gamepad, press the shoulder buttons and move between the tabs and the slots | The tabs change with the shoulder buttons and the stick moves between tabs and slots. |
| Make the window smaller (or play at a low resolution) | The frame and the title stay inside the screen and the text doesn't go past the frame. |

## Book button in the table menu

Place a table (`player_add (BC)br93.MoonlitConfections_ChocolatierTable`). You don't need the book item for this test.

| Step | Expected result |
|---|---|
| Open the table menu | A button with the book icon and the text "Book" shows in the top left corner of the window, inside the frame and away from the title. |
| Press the Book button | The table menu closes and the recipe book opens on the Tier I tab, with a sound. |
| Close the book (X, Esc or the menu key) | The game goes back to normal, without the table menu. |
| Try it without the book item in the backpack | It works the same. |
| Open the table, press Quick Craft as usual | The Quick Craft button and the rest of the menu still work. |
| With a gamepad, move up from the first Tier I slot | The cursor goes to the Book button, and A opens the book. |

## Ghost's Notes in the book

Use a save where you haven't received the book, or run `moonlit_stage_table_bought` first (it also takes the book out of the
backpack and clears the counters of the chocolates). To make the four Tier I chocolates quickly, place a table and carry
`player_add (O)br93.MoonlitConfections_GemCocoa 20`, `player_add name "Sugar" 20`, `player_add name "Honey" 5`,
`player_add name "Milk" 5` and `player_add name "Earth Crystal" 3`.

| Step | Expected result |
|---|---|
| Open the Book button of the table menu, with no book in the backpack | The Ghost's Notes tab has no star and shows "The pages are blank, for now." |
| Get the book (`player_add (O)br93.MoonlitConfections_RecipeBook`) and open it | A small gold star shows over the top right corner of the Ghost's Notes tab. No popup and no sound came with the book. |
| Look at the other tabs | The star isn't on any other tab, and the tabs still look as before. |
| Open the Ghost's Notes tab | The star goes away. The first note shows: "There was a smile once, over a table like this one. I kept the smile and lost the one who wore it." Then a dim "...". |
| Close the book and open it again | There is no star. The note is still there. |
| Make three of the four Tier I chocolates, then open the book | No star, and only the first note. |
| Make the fourth Tier I chocolate, then open the book | The star is back on the tab. |
| Open the Ghost's Notes tab | The star goes away. The second note shows after the first: "The heart was always the hardest one. Not to make. To give." Then the dim "...". |
| Sleep, quit and reload, then open the book | No star, and both notes are still there. |
| Run `moonlit_stage_table_bought`, then open the book | No notes (the tab shows the blank page text), and no star. |
| Make the window smaller (or low resolution) so the notes don't fit | Arrows show and the mouse wheel moves the page, with no text outside the frame. |

## Recipe book delivery

Run `moonlit_stage_table_bought` first, so the save counts as not having the book (it takes the book out of the backpack, clears
the "Made" counters and cancels a delivery that was on its way). Place a table
and carry `player_add (O)br93.MoonlitConfections_GemCocoa 5`, `player_add name "Sugar" 5` and `world_settime 1200`.

| Step | Expected result |
|---|---|
| Make the first chocolate with Quick Craft | The usual sound and chocolate. When the menu closes, a message box says: "A warm shiver runs through you. The table hums, as if it remembers something. Perhaps a good night's sleep will help." |
| Make a second chocolate the same day | No second message, and no book in the backpack. |
| Look at the backpack and at the Ghost's Notes tab through the table's Book button | No book yet, and no new note. |
| Sleep | The next morning, after the game's own messages (if any), the book is in the backpack and a message says: "Good morning, <your name>. I took the liberty of leaving a little something by your pillow. Do try to keep it away from the crumbs." and "— A friend who still remembers the taste". |
| Open the book | The Ghost's Notes tab has a star. The first note is there (and the second, if all four Tier I chocolates were made). |
| Make more chocolates, sleep again | The book doesn't come again, and there are no new messages. |
| Fill the backpack, run `moonlit_stage_table_bought`, make a chocolate and sleep | The book drops at your feet when you wake, with the same message. |
| Make the first chocolate, then quit and reload before sleeping, then sleep | The book still arrives the next morning. |
| Make the first chocolate, sleep through a level-up or a letter | The game's own messages show first, then the ghost's message. |
| Start a save which already has the book (from a command), run no reset, make a chocolate | No inspiration message and no new book. |

## Minigame songs of Tier I

Load a save and run `moonlit_minigame moonlit-bar` in the SMAPI console, then start it to hear the song. Repeat for `phantom-truffle`, `honey-wisp` and
`midnight-heart`. The songs are played from `assets/music` through the game's sound volume.

| Step | Expected result |
|---|---|
| Start the game | SMAPI shows no error about audio, and the game doesn't take noticeably longer to load. |
| Run `moonlit_minigame moonlit-bar` and start it | A music box lullaby plays for about 20 seconds. |
| Run the other three songs, one at a time | Phantom Truffle is playful and a little spooky, Honey Wisp is sweet and floating, and Midnight Heart is slow and tender. Each one is different from the others. |
| Run `moonlit_minigame` with a wrong name | The console lists the valid names, and nothing opens. |
| Lower the sound volume in the options, then play a song | It's quieter. The music volume doesn't change it. |
| Play a song while the background music is on | Both are heard, and nothing freezes. |
| Look at the SMAPI log after playing | No errors or warnings about the files. |

## Minigame songs of Tier II and the B lane

Load a save and run `moonlit_minigame autumn-ember` and `moonlit_minigame dawn-mocha` in the SMAPI console. The keyboard needs three keys: the action key (A), the use
tool key (X) and the cancel key of the game, which is V unless you changed it in the options (B).

| Step | Expected result |
|---|---|
| Start `moonlit_minigame autumn-ember` | A warm music box tune, with lines which fall like leaves, plays for about 25 seconds. |
| Start `moonlit_minigame dawn-mocha` | A brighter tune which climbs like a sunrise plays for about 25 seconds. |
| Run `moonlit_minigame autumn-ember` | The window opens with "Autumn Ember" on top. The instructions show three columns side by side, A, X and B, each with its coloured box and "Pad: ..." and "Key: ...". B has a rose box, "Pad: B" and "Key: V" (or the key you set for cancel in the options). Nothing goes past the frame. |
| Open a Tier I song, such as `moonlit_minigame moonlit-bar` | It still has only two lanes, A and X, as before. |
| Start the Autumn Ember minigame | Three lanes show under the countdown and during the song: A (purple), X (gold) and B (rose), centred in the window. |
| Hit the notes of each lane with the keyboard | A with the action key, X with the use tool key and B with V (the cancel key of the game). Esc doesn't close the window while the song plays. |
| Hit the notes of each lane with a gamepad | A, X and B work. Before the song starts, B leaves. |
| Look at the chart of Autumn Ember | 58 notes, with the low notes in lane A, the middle ones in X and the high ones in B, and no lane more than 2 times in a row. |
| Look at the chart of Dawn Mocha | 76 notes, with the low notes in lane A, the middle ones in X and the high ones in B, and no lane more than 2 times in a row. It is harder than Autumn Ember. |
| Play both songs to the end | The result shows as in Tier I (score, Perfect, Good and Miss, quality). The result says "Practice. No chocolate was made." |
| Check the length | Each song lasts 25 seconds, and the result shows about a second after the last note. |

## Minigame songs of Tier III and the Y lane

Load a save and run `moonlit_minigame starlit-praline` and `moonlit_minigame ancient-reverie` in the SMAPI console. The keyboard needs four keys: the action key (A),
the use tool key (X), the cancel key of the game, V by default (B), and the menu key of the game, E by default (Y).

| Step | Expected result |
|---|---|
| Start `moonlit_minigame starlit-praline` | A sparkling tune with high arpeggios in a minor key plays for about 30 seconds. |
| Start `moonlit_minigame ancient-reverie` | A slower, lower tune, like a bell far away in the night, plays for about 30 seconds. |
| Run `moonlit_minigame starlit-praline` | The window opens with "Starlit Praline" on top. The instructions show the four lanes in two rows of two: A, X, B and Y, each with its coloured box and "Pad: ..." and "Key: ...". Y has a green box, "Pad: Y" and "Key: E" (or the key you set for the menu). Nothing goes past the frame or over the other text. |
| Open a Tier II and a Tier I song | They still have three and two lanes, as before. |
| Start the Starlit Praline minigame | Four lanes show, A (purple), X (gold), B (rose) and Y (green), centred and clear of the counters on the left. The keys under the lanes fit inside the window. |
| Hit the notes of each lane with the keyboard | A with the action key, X with the use tool key, B with the cancel key and Y with the menu key (E). During the song E doesn't open the menu and Esc doesn't close the window. |
| Hit the notes of each lane with a gamepad | A, X, B and Y work. Before the song starts, B leaves. |
| Look at the chart of Starlit Praline | 100 notes. The low notes go to A and the high notes to Y, with X and B between, and no lane more than 2 times in a row. |
| Look at the chart of Ancient Reverie | 86 notes, with the same rules. It feels slower than Starlit Praline, but harder than the Tier II songs. |
| Play both songs to the end | The result shows as before (score, Perfect, Good and Miss, quality), and says "Practice. No chocolate was made.". |
| Check the length | Each song lasts 30 seconds, and the result shows about a second after the last note. |

## Minigame screen

Load a save and run `moonlit_minigame moonlit-bar` in the SMAPI console. Run the same command for the other songs
(`phantom-truffle`, `honey-wisp` and `midnight-heart`). The command opens the minigame as practice: the result is only
shown on the screen and written to the SMAPI console, and no chocolate is given. The Make and Practice buttons of the
table are in the next section.

| Step | Expected result |
|---|---|
| Run the command | A window opens with the name of the chocolate on top and the instructions inside the frame. |
| Read the instructions | They explain the lanes, and for each lane (A and X) show the pad button and the keys of the keyboard: "Pad: A" and "Key: X" for A (the action key as set in the game options), "Pad: X" and "Key: C / Left click" for X (the use tool keys as set in the options). |
| Change a key in the game options, then open the minigame again | The instructions show the new key. |
| Press Esc before starting | The window closes and the game goes back to normal. |
| Open it again and press the action key (or click) | A 3, 2, 1 countdown shows, and the lanes already show under it. Esc still closes. |
| After the countdown | The first notes are already coming down before the music starts. The music starts about 1.3 seconds later. |
| Look at the lanes | Two lanes. Under each one, the line and the labels "Pad: ..." and "Key: ...". Notes of lane A are purple with an "A", and notes of lane X are gold with an "X". |
| Hit notes at the line, with the keyboard (action key and C) | The note disappears, a "Perfect" or "Good" shows over the line for a moment, the counters on the left change, and a soft tick plays. It should be quiet and not cover the music. |
| Press a button when no note is near | Nothing happens and nothing is counted. |
| Don't press anything for a while | Each note which passes the line is a "Miss", with a quiet low thud, and the Miss counter goes up. |
| Press Esc and the menu key while the music plays | Nothing happens: there is no way out until the end. |
| Check that the notes follow the music | Every note you hear is a note to hit, and nothing falls that you do not hear. The lane follows the tune (a higher note goes to X, a lower one to A, a repeated note switches lane), and no lane repeats more than 3 times in a row. A little delay is expected, tell me how much. |
| Wait for the end | About one second after the last note the result shows: the score in percent, the number of Perfect, Good and Miss, and the quality with its quantity (for example "Gold, x1"). |
| Hit every note for Perfect | 100% and "Iridium, x2". It's the only way to get Iridium: one Good or one Miss gives Gold at most. |
| Hit most notes a little off, or miss some | The quality goes down: Gold from 80%, Silver from 65%, Normal below that. |
| Compare the difficulty of the four songs | Moonlit Bar is the easiest, then Phantom Truffle, then Honey Wisp, and Midnight Heart is the hardest. |
| Close the result with the action key, Esc or a click | The window closes, and the console shows "Minigame result: ..." with the same numbers. The result line says "Practice. No chocolate was made." |
| Play all four songs | Each one has its own number of notes: Moonlit Bar 35, Phantom Truffle 45, Honey Wisp 52 and Midnight Heart 59. They get harder in that order, and Midnight Heart should be clearly the hardest. |
| With a gamepad: A and X on the lanes, A to start, B to leave before it starts | They work as the instructions say. |
| Look at the background music while the minigame is open | The music of the place is silent from the moment the window opens, including the instructions and the countdown. Only the song plays. |
| Close the minigame (Esc before starting, or after the result) | The music of the place comes back at the volume of the options. |
| Open it with the music volume set low in the options, then close it | The music comes back at that low volume, not at full volume. |
| Open it and go back to the title screen without closing it, then load a save | The music plays normally. |

## Change keys of the minigame

Run `moonlit_minigame honey-wisp` (or any song) and look at the instructions screen.

| Step | Expected result |
|---|---|
| Look under the instructions | A "Change keys" button, with the hint "Tab, or Y on a gamepad". |
| Use the D-pad (or the arrows) to select "Start" or "Change keys", and A (or Enter) to press it. The mouse works too. Press "Change keys" (or Tab, or Y) | The screen shows a card for each lane of the song (2, 3 or 4), with the pad button and the keys. |
| Click the lane A, then press Q | The card of A shows "Key: Q". While it waits, it says "Press a key or a pad button...". |
| Click the lane X, then press Q | X gets Q and A gets the key X had: the two swapped, and a green line says so. |
| Click a lane, then press a pad button (for example RB) | The card shows "Pad: RB". Using a button of another lane swaps the two. |
| Click a lane, then click with the left and then the right mouse button in the box | The card shows "Left click" and "Right click". |
| Press Esc while it waits | It stops waiting and nothing changes. |
| With the keyboard: arrows to choose a lane, Enter to change it | Works. |
| With a gamepad: D-pad moves through the lanes, "Reset" and "Done" (the selected one is tinted), A presses it, B goes back | Works, with no keyboard or mouse. |
| Choose RB for a lane, then look at the notes and the instructions | The notes of that lane, the boxes in the instructions and the cards of the key screen show "RB" instead of the lane letter, so the symbol is the pad button to press. Long names (such as "Right") get a smaller font. |
| Click "Reset" (or R) | The lanes go back to the keys of the game. |
| Click "Done" (or select it and press A or Enter) | The key screen closes and the 3, 2, 1 countdown starts. Esc or B go back to the instructions without starting. |
| Start the song | The instructions and the labels under the lanes show the new keys, and the notes are hit with them. |
| Save, exit, load, and open the minigame again | The keys chosen are still there. In another save they are the keys of the game. |
| Play with a lane on a mouse button | Clicking hits the notes of that lane. |

## Tier IV rules

These rules apply to the three Tier IV fillings (see the next sections for how to get the ingredients). The
Moonlit Crown assembly, which has the quality rule, comes in a later step.

| Step | Expected result |
|---|---|
| Quick Craft on a Tier IV recipe | The button is grey. Pressing it says "This one only comes from the song." and nothing is spent. |
| Make a Tier IV recipe and score under 40% | The results say "It crumbled. Nothing was made." The common ingredients are gone, the protected ones are still in the backpack, no chocolate is given and the time passes (2 hours). |
| Make it with 40% or more | The chocolate is given with the quality and quantity of the score, as in the other tiers. |
| The three fillings with Normal ingredients | They are accepted (the quality rule applies only to the Moonlit Crown assembly, in a later step). |

## Tier IV fillings

Place a table, run `moonlit_stage_table_bought` first and unlock Tier IV: make 3 of each Tier I and Tier II chocolate and 2 of each
Tier III chocolate with Quick Craft (`moonlit_status` shows the progress). For the ingredients:
`player_add (O)br93.MoonlitConfections_GemCocoa 40`, `player_add name "Salmonberry" 10`,
`player_add name "Wild Horseradish" 6`, `player_add name "Egg" 2`, `player_add name "Wine" 2`, `player_add name "Cheese" 2`,
`player_add name "Gold Bar" 2`, `player_add name "Iridium Bar" 6`, `player_add name "Prismatic Shard" 2`,
`player_add name "Dragon Tooth" 2`, and the chocolates `player_add (O)br93.MoonlitConfections_HoneyWisp 3`,
`..._DawnMocha 3` and `..._StarlitPraline 3`. The fillings are `..._MemoryOfBeginnings`, `..._HeartOfTheJourney` and
`..._CrownOfMastery`.

| Step | Expected result |
|---|---|
| Look at the three icons | Memory of Beginnings: a violet truffle with a rose ring, a small ember and a spark floating beside it. Heart of the Journey: a wine-red medallion with a gold compass star. Crown of Mastery: a dark violet dome with a gold crown (four points, centered) and a pink, blue and violet gem. |
| Open the table menu before Tier IV is unlocked | Tier IV shows four "?" slots. |
| Unlock Tier IV (2 of each Tier III), then open the menu | The first three Tier IV slots show the new icons, and the fourth is still "?". |
| Select Memory of Beginnings in the table menu | Description "A truffle that tastes like the first night. It remembers things you have not seen yet." and the ingredients Gem Cocoa 3, Salmonberry 5, Wild Horseradish 3, Egg 1, Honey Wisp 1, with no overlap. |
| Select Heart of the Journey | Ingredients: Gem Cocoa 4, Wine 1, Cheese 1, Gold Bar 1, Dawn Mocha 1. |
| Select Crown of Mastery | Ingredients: Gem Cocoa 5, Prismatic Shard 1, Iridium Bar 3, Dragon Tooth 1, Starlit Praline 1. |
| Look at the effects in the book | Memory: "Restores 250 energy and 112 health. +3 Luck and +2 Foraging for 10 minutes." and 5500g. Heart: "Restores 500 energy and 225 health. +4 Defense and +20 Maximum Energy for 10 minutes." and 6500g. Crown of Mastery: "Restores 375 energy and 168 health. +1 Farming, Fishing, Mining, Foraging and Luck for 10 minutes." and 8000g. |
| Check Egg | A white egg and a brown egg both count. |
| Press Quick Craft on a filling | The button is grey, and pressing it says "This one only comes from the song." Nothing is spent. |
| Press Practice on a filling | The minigame opens in 4 lanes, with no cost and no reward. |
| Press Make on Memory of Beginnings and play it well (80% or more) | After the song, the ingredients are spent, 2 hours pass and you get the chocolate (Gold from 80%, Iridium x2 only with every note Perfect). |
| Make a filling with a score under 40% (let the notes pass) | The results say "It crumbled. Nothing was made." Gem Cocoa and the common ingredients are gone, but Honey Wisp (Memory), Dawn Mocha (Heart), and Prismatic Shard, Dragon Tooth and Starlit Praline (Crown of Mastery) are still in the backpack. The clock moves 2 hours. |
| Set the time to 2400 and press Make on a filling | The red message "The moon has set. Even ghosts rest. Try again tomorrow." shows (2 hours would pass 2 a.m.), and the minigame doesn't open. |
| Eat the three fillings | The energy, health and buffs match the table above, for about 10 minutes. |
| Make your first Tier IV filling, then open the book | The star shows on the Ghost's Notes tab, and the seventh note shows: "I told myself I would try again tomorrow. Then there was another tomorrow, and the words got a little smaller each time." |
| Make the other two fillings, then open the book | The eighth note shows: "There were lights on the water the night I finally set out to say it. The sea had other plans, and the lights drifted away, and then they were gone." It echoes the third note. |
| Run `moonlit_stage_table_bought` | The Tier IV slots go back to "?" and the notes are gone. |
| Sleep, quit and reload | The chocolates, the counts and the notes are still there. |

## Moonlit Crown

Place a table. Use `moonlit_stage_table_bought`, unlock Tier IV and make each filling once (the Tier IV sections above). For the ingredients use `player_add name` with the item IDs (`br93.MoonlitConfections_MemoryOfBeginnings`, `_HeartOfTheJourney`, `_CrownOfMastery`, `_MemoryEmber`) and the Gem Cocoa; to have Gold quality, the quantity and quality go after the name, as in `player_add name br93.MoonlitConfections_CrownOfMastery 1 2`. Or just run `moonlit_give_crown`.

| Step | Expected result |
|---|---|
| Open the menu with only two fillings made | The fourth Tier IV slot is still "?". |
| Make the third filling, then open the menu | The fourth slot shows the crown icon (a violet chocolate crown with three gems). The note 8 shows in the book with the star, and the note 9 doesn't. |
| Get everything the Crown needs in the backpack (Gold fillings, 5 Gem Cocoa, 2 Memory Embers) and open the book | The star shows and the note 9 is there: "Memory, heart, mastery. Three sweets held everything I had. ..." Missing even one ingredient, or having them in normal quality, doesn't show it. |
| Drop the ingredients in a chest and open the book again | The note 9 is still there. |
| Look at the ingredient lines of the three fillings | A gold star and an iridium star show right after the name, with no text in brackets, and the amount stays at the right end without overlapping. |
| Open the table menu and select Memory of Beginnings (a long name) | "Made: 0" shows on its own line under the name, not over it. Short names keep it at the right end of the name line. |
| Open the book on Tier IV and select Memory of Beginnings (a long name) | The "Sells for 5500g" shows on its own line under the name, not over it. Short names keep the price at the right end of the name line. |
| Open the book on Tier IV and select the Moonlit Crown | The same two stars show after the three fillings. |
| Select it | Name "Moonlit Crown", the ingredients: 5 Gem Cocoa, the three fillings (Gold quality or better) and 2 Memory Embers, and "Not edible. A gift for someone who means a great deal to you." |
| Have the fillings in normal or silver quality only | The ingredients show as missing and Make is grey. With Gold or Iridium ones it is not grey. |
| Press Quick Craft | The button is grey: "This one only comes from the song." |
| Press Practice | The song plays with 4 lanes, 40 seconds: a soft, slow opening with long notes, the three fillings quoted, a fast new theme with chords, and a fanfare. Nothing is spent. |
| Press Make and play badly (under 40%) | "It crumbled. Nothing was made." The Gem Cocoa and the 2 Memory Embers are gone, and the three fillings are in the backpack. 2 hours pass. |
| Press Make and play well | One Moonlit Crown, with the quality of the score (also one with Iridium). The ingredients are taken, 2 hours pass. The note 10 shows in the book: "It is finished. I cannot carry it to anyone, so I am asking you. ..." |
| Reach a new note (for instance, make the second Tier I chocolate, or a Tier II one) | A message in the corner says one of four lines, chosen at random: "The Moonlit Recipe Book feels a little heavier.", "The Moonlit Recipe Book hums, just once.", "Something shifted between the pages of the Moonlit Recipe Book." or "The Moonlit Recipe Book feels warm in your pack." One message, even if two notes come at once. It shows a couple of seconds after the note appears, while you can move. |
| Reach the notes 9 (everything the Crown needs together) and 10 (Crown made) | Each shows one of the four messages. Over several notes all four show up, in no fixed order. |
| Load a save which already had notes before this version | No message for the notes already there. Only the next new one gives it. |
| Get the book (the first note) | Only the message of the book itself shows, not this one. |
| Use `moonlit_stage_table_bought` and go through the notes again | The messages come again. |
| Open the Ghost's Notes tab when the notes reached fill the page (for instance with `moonlit_note4_tier2_made`) | The dim "..." shows under the last note, and it is never cut off or hidden by the notes. If a note doesn't fit with it, the tab scrolls one note and the up arrow shows. |
| Open the book on the Ghost's Notes tab with the 11 notes there | After the note 11, a dim "The pages end here." shows instead of "...". With fewer than 11 notes the dim "..." still shows. |
| Reach all 10 notes, then keep playing, and `moonlit_stage_table_bought` and go on from the start | After the note 10 no more messages come. After the reset the book and its messages start again as new, with no message for the notes the save already had. |
| Look at the item | Name "Moonlit Crown", the crown icon, description "A crown of dark chocolate with a gem for what was remembered, what was felt and what was learned. A gift that will mean a great deal to whoever receives it.", it sells for 12000g. |
| Try to eat it | It can't be eaten. |
| `moonlit_minigame moonlit-crown` | The minigame opens and the song plays. |
| The instructions of the Crown | A shorter text of two lines says to hold long notes and let go at the end, and that notes side by side come together. Start and Change keys show fully inside the window, with the hint at their right. The other songs keep their text. |
| Watch a long note come down | A bar in the lane colour follows the note, with a white mark at its end. |
| Press a long note on time and hold it until the end (letting go is not needed) | The note stays at the line, the bar shortens, and a Perfect shows when the end arrives. |
| Press it late, in the middle of the bar, and hold until the end | Still a Perfect: the timing of the press doesn't matter. |
| Press it and let go well before the end | A Good, when you let go. |
| Let go within a split second of the end | A Perfect. |
| Don't press a long note at all | One Miss, when it is too late to start it. |
| Look at the counters while playing (also with 4 lanes and a key such as Right click on a lane) | Perfect, Good and Miss are in one row over the lanes, each in its colour, not over any lane. The song progress bar is a thin line under that row, and nothing covers the keys written under the lanes. |
| Look at a chord coming down | The two notes have a white frame and a white bar joins them, so it is clear that they go together. Normal notes have no frame. |
| Chords | Two notes in two lanes at the same moment: press both (two keys, or a key and a pad button). Each is judged by itself. |
| Test long notes with a pad button and with a mouse button | The release is judged the same way. |
| Count in the results | The total counts every note of a chord, and a long note counts once (176). |
| Play the other songs (for instance Crown of Mastery) | Nothing changed: no long notes, no chords, and no line about long notes in the instructions. |

## Stage, note and status commands

Load a save and open the SMAPI console. Between the commands, `moonlit_status` shows what each one left.

| Step | Expected result |
|---|---|
| Run `moonlit_status` on any save | The console shows the stage the save is in, the list of the 13 stages with a mark on the current one, the letters, recipes, book, the counters of the 12 chocolates, the notes and the Moonlit Crown, then the three tiers. |
| Run `moonlit_give_roaster` and `moonlit_give_table` | A Spirit Roaster and a Chocolatier Table are in the backpack and can be placed. With a full backpack, they drop at your feet. |
| Run `moonlit_stage_clean` | `moonlit_status` says stage 0: no letters, recipes, book, counters or notes, and the book is gone from the backpack. |
| Run `moonlit_stage_first_harvest` and sleep | The invitation is in the mailbox the next morning, and it reads as before. |
| Run `moonlit_stage_letter1_read` and sleep | The second letter is in the mailbox, and the invitation counts as read. |
| Run `moonlit_stage_letter2_read` | `moonlit_status` shows the second letter read and the Spirit Roaster recipe known. The Spirit Roaster is in the crafting list. |
| Run `moonlit_stage_first_cocoa` and sleep | The third letter is in the mailbox the next morning. |
| Run `moonlit_stage_letter3_read` and open the Traveling Cart (`moonlit_shop`) | It offers the table recipe and the ready table. |
| Run `moonlit_stage_table_bought` and open the Traveling Cart | The table recipe and the ready table are no longer offered, and the table recipe is in the crafting list. |
| Run `moonlit_stage_tier1_done` | The book is in the backpack with the notes 1 and 2 (a star on the tab), Tier II shows its chocolates in the table menu, and no message comes in the corner. |
| Run `moonlit_stage_tier2_done`, `moonlit_stage_tier3_done`, `moonlit_stage_fillings_done` | The table menu, the counters and the notes follow the table of the stage commands. |
| Run `moonlit_stage_crown_made` | The Crown shows as made and the notes go to 10, with "..." after them. |
| Run `moonlit_stage_crown_gifted` | `moonlit_status` shows the Crown given as a gift. |
| Run a stage and then an earlier one (for instance 9 and then 6) | The later stage is undone: the counters, the tiers, the book and the notes are gone, and the earlier one is as described. |
| Run `moonlit_note1_book_received` | The book is in the backpack with the note 1 only, and no message in the corner. |
| Run `moonlit_note2_tier1_made`, then the notes 3 to 10 in order | Each one shows the message of a new note right away and a star on the newest note, with only that note new. |
| At the table, make the chocolate which unlocks a note and, with the table menu still open, open the book and read the new note, then close everything | No message comes in the corner for that note, because it was already read. |
| At the table, make the chocolate which unlocks a note and close the menus without opening the book | The message of a new note shows right away when the menus close, without waiting seconds. |
| Run `moonlit_note8_fillings_made` and then `moonlit_note9_crown_ingredients` | Note 9 comes with the message, and the book doesn't show the note 10. |
| Check the console commands: `moonlit_reset_shop`, `moonlit_reset_book`, `moonlit_unlocks`, `moonlit_song` | They don't exist anymore: SMAPI says the command is unknown. |

## Gifts: Moonlit Crown and Midnight Heart

Needs the Console Commands mod: `player_add name br93.MoonlitConfections_MoonlitCrown` gives a Crown, and
`player_add name br93.MoonlitConfections_MidnightHeart` a Midnight Heart. `player_setfriendship Abigail 0` sets the
friendship (in points, 250 a heart, a loved gift gives 80), `world_setseason fall` and `world_setday 13` go to Abigail's birthday, and
`world_setday 14` is a normal day. Look at the SMAPI log for the line "The Moonlit Crown was given to a villager." (it shows only for the first Crown given).

| Step | Expected result |
|---|---|
| Open the Social tab and check a villager's gifts, or give a Midnight Heart to Abigail | She loves it: the normal "loved" line and the love bubble. |
| Give a Crown to Abigail on a normal day, with friendship at 0 | She says one of two lines: "Is this real? A crown?! For *me*?! ..." (happy face) or "Oh, ..., look at me, I'm getting all teary. This is just... wow." Your name shows where the line has `@`. Her friendship goes up by the game's normal amount for a loved gift (80 points, more with a Gold or Iridium Crown). |
| Give a Crown to another villager, such as Sam or Gus | The same two lines, and the normal loved-gift friendship. |
| Give a Crown to a villager on their birthday (Abigail, fall 13), with friendship at 0 | One of the two lines, and the normal birthday friendship of a loved gift (8 times more than on a normal day). |
| Give a Midnight Heart to Sebastian, Jas or Vincent (who hate Artisan Goods) | They love it like the others. If they still hate it, write it down: it is a taste to fix. |
| Give a second gift on the same day, or a third in the week | The game refuses it as always, and the Crown is not spent and nothing is recorded. |
| Give a Crown to Krobus, the Dwarf and the Wizard | They love it too, with the normal loved-gift friendship. |
| Try to give a Crown to Marlon, and to a child | The game doesn't take gifts to them, nothing happens. |
| Give the Crown to your spouse | The same reaction and the normal friendship. |
| Look at the SMAPI log after giving a Crown | The line "The Moonlit Crown was given to a villager." shows once, with the first Crown given, and not again with the next ones. |
| Give a Crown when the friendship is already at the top | Nothing breaks, the game caps the hearts. |
| Check the line of other gifts (a flower, a Midnight Heart) | The villagers answer as they always did. |

## Gifts: loved chocolates of the villagers (groups 1 to 6)

Use `player_add name br93.MoonlitConfections_<Chocolate>` (for example `MoonlitBar`, `PhantomTruffle`, `HoneyWisp`, `AutumnEmber`, `DawnMocha`, `StarlitPraline`, `AncientReverie`, `MemoryOfBeginnings`, `HeartOfTheJourney`, `CrownOfMastery`) and `player_setfriendship <Name> 0`. Use a normal day with no birthday, and one gift per villager per day (`world_setday` changes the day). To reach each villager fast, go to them with `debug warptocharacter <Name>`.

| Villager | Loves | Gets a normal "liked" reaction | Notes |
|---|---|---|---|
| Abigail | Phantom Truffle, Memory of Beginnings | The other chocolates | |
| Sebastian | Moonlit Bar, Ancient Reverie | Hates the others, as in the game | |
| Haley | Honey Wisp, Starlit Praline | The other chocolates | |
| Emily | Dawn Mocha, Heart of the Journey | The other chocolates | |
| Penny | Autumn Ember, Moonlit Bar | The other chocolates | |
| Leah | Crown of Mastery, Honey Wisp | The other chocolates | |
| Maru | Starlit Praline, Crown of Mastery | The other chocolates | |
| Alex | Dawn Mocha, Heart of the Journey | The other chocolates | |
| Shane | Phantom Truffle, Autumn Ember | The other chocolates | |
| Elliott | Memory of Beginnings, Ancient Reverie | The other chocolates | |
| Harvey | Dawn Mocha, Moonlit Bar | The other chocolates | |
| Sam | Phantom Truffle, Honey Wisp | The other chocolates | |
| Robin | Crown of Mastery, Autumn Ember | The other chocolates | |
| Demetrius | Starlit Praline, Ancient Reverie | The other chocolates | |
| Caroline | Moonlit Bar, Honey Wisp | The other chocolates | |
| Pierre | Heart of the Journey, Phantom Truffle | The other chocolates | |
| Lewis | Memory of Beginnings, Ancient Reverie | The other chocolates | |
| Marnie | Dawn Mocha, Autumn Ember | The other chocolates | |
| Jodi | Memory of Beginnings, Starlit Praline | The other chocolates | |
| Kent | Heart of the Journey, Crown of Mastery | The other chocolates | |
| Gus | Crown of Mastery, Dawn Mocha | The other chocolates | |
| Pam | Phantom Truffle, Autumn Ember | The other chocolates | |
| George | Ancient Reverie, Moonlit Bar | The other chocolates | |
| Evelyn | Honey Wisp, Heart of the Journey | The other chocolates | |
| Clint | Starlit Praline, Memory of Beginnings | The other chocolates | |
| Linus | Moonlit Bar, Honey Wisp | The other chocolates | |
| Willy | Crown of Mastery, Heart of the Journey | The other chocolates | |
| Sandy | Starlit Praline, Dawn Mocha | The other chocolates | |
| Leo | Autumn Ember, Memory of Beginnings | The other chocolates | |
| Krobus | Ancient Reverie, Phantom Truffle | The other chocolates | |
| Dwarf | Crown of Mastery, Ancient Reverie | The other chocolates | His lines may need the Dwarvish Translation Guide to read: to check. |
| Wizard | Memory of Beginnings, Starlit Praline | The other chocolates |  |
| Jas | Honey Wisp, Moonlit Bar | Hates the others, as in the game |  |
| Vincent | Phantom Truffle, Autumn Ember | Hates the others, as in the game |  |

| Step | Expected result |
|---|---|
| Give each loved chocolate to its villager (68 gifts, one per day, 12 for each of the first five groups and 8 for the last) | The villager says the own line of that chocolate, with your name where the line has `@`, and the friendship goes up by the normal amount of a loved gift (80 points). |
| Give a loved chocolate of Normal quality, and another of Gold quality | Both are loved. Gold gives more friendship, as with any loved gift. |
| Give a villager of the group a chocolate they don't love, such as Moonlit Bar to Abigail | A normal "liked" reaction of the game (not the line of a loved chocolate). |
| Give Sebastian, Jas or Vincent a chocolate they don't love, such as Honey Wisp to Sebastian or Moonlit Bar to Vincent | They hate it, as in the game, and the friendship goes down. |
| Give a loved chocolate to a villager on their birthday (such as Abigail on fall 13) | The same own line, and the normal birthday friendship of a loved gift. |
| Check the Social tab of each villager after the gift | Write down whether the chocolate appears among the loved gifts, because it may not show until the game records it. |
| Give a Crown or a Midnight Heart to each villager of the group | They still love them, with the usual lines. |
| Check a villager outside the group, such as Sam, with Moonlit Bar | A normal "liked" reaction (artisan goods), as before. |

## The Dance of the Moonlight Jellies

The letter *Lights on the Water* arrives on the morning of the 28th of summer (once per save, only with the recipe
book). Entering the festival with a Midnight Heart spends it and turns on a bonus of +40 friendship from each
villager who talks to you, once each. Useful commands: `moonlit_status` (the last line, "Festival", shows the letter,
the year the heart was spent and the bonus), `moonlit_stage_tier1_done` (gives the recipe book),
`player_add (O)br93.MoonlitConfections_MidnightHeart`, `world_setday 27` / `world_setday 28` with the season in
summer (`world_setseason summer`), `debug wtc <Name>`.

| What to do | What should happen |
|---|---|
| Run `moonlit_festival` | The letter is in the mailbox. `moonlit_status` says bonus "on" |
| Read the letter | Stationery and text as approved, title "Lights on the Water", signed "A friend who still remembers the taste" |
| With the recipe book, on summer 27, sleep | On the morning of the 28th the letter is in the mailbox |
| Without the recipe book, the same | No letter |
| Read the letter, then repeat summer 27 in another year | No second letter |
| On summer 28, with a Midnight Heart, enter the festival | The heart leaves the backpack, a soft sound, and the message "The Midnight Heart glows, then fades into the lights..." |
| With a Midnight Heart of Gold or Iridium quality | It is taken too |
| Enter without a Midnight Heart | Nothing is taken, no message, the festival is as in the game |
| Talk to a villager of the festival after the heart was spent | Friendship goes up by the game's value plus 40, and a heart emote shows. Check with `moonlit_status` or the social tab |
| Talk to the same villager again | No second bonus |
| Give a gift to a villager | Friendship is the usual one, with no bonus (gifts are not part of it) |
| Sleep and wait for the next summer 28 | The bonus is off on the days in between. The next year the heart can be spent again |
| Save and reload on the festival day after the heart was spent | The bonus remains on and the villagers who gave it don't give it again |

**Checked in sources (not yet in the game):**

- Talking in a festival gives the usual +20 friendship, as on any other day (Stardew Valley Wiki, "Festivals" and
  "Friendship"). In the game code of version 1.5.6 (decompiled copy on GitHub, the 1.6.15 code was not read), the
  festival conversation grants that friendship and then opens the dialogue with the villager as speaker, which is what
  the mod looks at. So the +40 adds to the +20.

**Verified in the game:** the bonus is given when the dialogue opens, to the villagers who talk, and the Midnight Heart is spent on entering the festival.

## The final scene with the Old Mariner

After the first Moonlit Crown is given, the letter *The Tide Has Turned* arrives the next morning. After you read it,
the scene plays the first time you enter the Beach. Afterwards, note 11 reaches the book and the achievement New
Tomorrow is given. Useful commands: `moonlit_stage_crown_gifted` and sleep, `moonlit_stage_ending_letter`,
`moonlit_ending` (takes you to the Beach and plays the scene), `moonlit_status` (the "Ending" line),
`moonlit_stage_clean` (clears the scene and the achievement, to repeat the test).

| What to do | What should happen |
|---|---|
| Run `moonlit_stage_crown_gifted` and sleep | The letter *The Tide Has Turned* is in the mailbox, with no signature |
| Read it and go to the Beach, at any hour and in any weather | The scene plays when you enter. Sky, season and bridge don't matter |
| Watch the Old Mariner | He stands on the east side with the sprite he has in the game, you are a few tiles to his left. The music is the one of the festival of the lights |
| Read the lines | Fifteen lines. The tenth asks "Did they smile?" and the box "Your answer" gives three answers. The last line is "Go on, ... The tide is gentle tonight." |
| Pick each answer in a different run | Each gets a different reply, and all lead to the same end |
| Reach the end | The screen fades, he is gone, and you are placed on the west side of the bridge |
| Wait for the message in the corner, after the scene | "The Moonlit Recipe Book hums, for the last time." (not one of the four random lines) |
| Open the recipe book | Note 11 is there with a star on the tab, and the book ends with "The pages end here." |
| Open the Collections tab, Achievements, after the scene | New Tomorrow is there in full color, "Say what you've been saving for tomorrow." |
| Enter the Beach again afterwards | The scene doesn't play again |
| Skip the scene from the menu, in a new run | The same happens at the end: note 11 and the achievement |
| Run `moonlit_ending` | You are taken to the Beach and the scene plays, even without the Crown |
| Do all this with `moonlit_stage_clean` before the letter | Before the scene, the achievement is a pale star in the Collections tab, and hovering shows one "???". No note 11 |
| Rain: enter the Beach on a rainy day before the scene | The Old Mariner appears as in the game (he sells the Mermaid's Pendant) |

**Checked in sources (the decompiled code of version 1.5.6, not the 1.6.15 one):**

- `quickQuestion` splits the replies with `(break)`, picks the one at the answer chosen, and splits its commands with a
  backslash. The mod's use (one `speak` per answer) fits it.
- `addTemporaryActor` reads: name (the sprite), width, height, tile X, tile Y, facing, breather and type (`character`
  in lowercase, which the mod uses).
- `end position <x> <y>` is used by the game itself, in the skip of events.

**To verify in the game (not found in any source):**

- Whether the event starts with the key `n <letter>` as precondition (that the letter has been read).
- Whether the sprite `Characters\Mariner` loads with the name `Mariner`. The log showed that the game has no portrait
  for him and warned thousands of times, so the mod gives an empty one (`Portraits/Mariner`, transparent, 64x64).
  Check that the log has no more warnings and how the dialogue box looks with the empty portrait. If it looks bad, a
  portrait can be made, with your approval of the art.
- Whether `Event.id` (it was a number in 1.5.6) and the constructor of `Event` that the mod uses exist in 1.6.15 with
  those types. If the build says no, send me the error.
- Whether `globalFade`, then `warp` out of the map, then `end position 56 13` leave the player at the left of the
  bridge, and whether that tile is free.
- Whether the positions (him at tile 80,5 and you at 77,5) look good.
- Whether skipping the scene still counts it as seen (note 11 and the achievement).
- Whether the achievement, marked as secret, shows in the Collections tab as a pale star with one "???" in the
  balloon, like the secret ones of the game, and whether it turns into "New Tomorrow" with its description after the
  scene. If the star doesn't show at all before the scene, tell me: the earlier way, with "???" in the text, still works.
- Whether the message of the achievement says "New Tomorrow".
- Whether the Old Mariner of the game still appears in the rain after the scene, and with his dialogue.

## Every Heart Given

The mod keeps which villagers got one of the two chocolates they love, and when all 34 have, the achievement Every Heart Given is given. There is no extra friendship. Useful commands: the stage commands to get chocolates, `moonlit_hearts_almost`, `moonlit_hearts_reset`, `moonlit_status` (the "Hearts" line).

| What to do | What should happen |
|---|---|
| Run `moonlit_hearts_reset` | Status says 0/34 |
| Give Abigail one chocolate she doesn't love (for example a Moonlit Bar) | Nothing is marked |
| Give her Phantom Truffle or Memory of Beginnings | Status says 1/34, no message |
| Run `moonlit_hearts_almost` | Status says 33/34, with the name of the missing villager (Abigail) |
| Give Abigail Phantom Truffle or Memory of Beginnings | The achievement Every Heart Given is given |
| Open the Collections tab, Achievements | Every Heart Given shows before New Tomorrow, with name and description |
| Eat a chocolate, or give Abigail a gift that is not a chocolate, with the status at 33/34 | Nothing is marked and no achievement |
| Give a villager a chocolate which another villager loves, but not this one | Nothing is marked for that villager |

**To verify in the game (not checked before writing the code):**

- Whether a gift is found for the right villager (give a chocolate to one while another got a flower the same day).
- Whether it works for the last chocolate of a stack.
- Whether the achievement shows before New Tomorrow in the tab.
- Whether Krobus, the Dwarf and the Wizard can be found by the mod.

**Verified in the game:** the marks, the last gift and the achievement work, and the achievement shows in the Collections tab before New Tomorrow.

## Minigame songs of Tier IV

Run `moonlit_minigame memory-of-beginnings` (and `heart-of-the-journey`, `crown-of-mastery`), or press Practice at the table.

| Step | Expected result |
|---|---|
| Listen to Memory of Beginnings (30 s) | A music box that remembers the themes of Tier I in order: Moonlit Bar, Phantom Truffle, Honey Wisp, the start of Midnight Heart, and the lullaby of Moonlit Bar again at the end. Long notes get a bright echo an octave higher. 105 notes. |
| Listen to Heart of the Journey (35 s) | The themes of Tier II and III in order: Autumn Ember (G minor), Dawn Mocha (D major), Starlit Praline (B minor) and Ancient Reverie (E minor). 112 notes. |
| Listen to Crown of Mastery (39 s) | A new fanfare in C, then a short part of each theme of Tiers I, II and III, then another, longer fanfare and a closing note. 126 notes. |
| Check the notes | Four lanes (A, X, B, Y, or the buttons you chose). Every note you hear is a note to hit. The same lane can repeat up to 3 times in a row. |
| Compare the difficulty | Memory of Beginnings is the easiest, then Heart of the Journey, and Crown of Mastery is the hardest. |
| Play each one to the end | The results show with the score, Perfect, Good and Miss, and the quality or, under 40% in Make, "It crumbled. Nothing was made." |

## Make and Practice at the table

Use a placed table with the ingredients (see the commands in Quick Craft). In the options, the music volume should not be zero, so you can check that the music comes back.

| Step | Expected result |
|---|---|
| Open the menu and select a chocolate | Three buttons show at the bottom of the panel: "Make", "Quick Craft" and "Practice". They aren't useful on "?" slots, which do nothing. |
| Look at the buttons with and without the ingredients | Make and Quick Craft are grey without the ingredients. Practice is never grey. |
| Press Make without the ingredients | A sound and the red message "The table stays quiet. Something is missing.". The menu stays open and nothing is spent. |
| Set the time to 2540 with `world_settime 2540` and press Make | The red message "The moon has set. Even ghosts rest. Try again tomorrow." and the menu stays open. Nothing is spent. |
| Press Make with the ingredients | The table menu closes and the minigame of that chocolate opens, with its name on top. |
| Press Esc on the instructions screen | The window closes. The ingredients are still in the backpack and the clock didn't move. |
| Press Make again and play the song to the end | At the end the result shows. The ingredients are taken, the clock moved 20 minutes (clock stopped during the song), and the chocolate is in the backpack. |
| Check the quality and quantity | They are the same as on the result screen: Normal, Silver or Gold with 1 chocolate, and Iridium with 2 chocolates in one stack. |
| Close the result | The floating truffle shows over the table for about 8 seconds, and the music of the place comes back. |
| Open the table menu | "Made: N" went up by 1, or by 2 after an Iridium result. |
| Fill the backpack and make one | The chocolates drop at your feet and can be picked up. |
| Make the first chocolate of the save with Make | The inspiration message shows and the book arrives the next morning, as with Quick Craft. |
| Press Practice, with and without the ingredients | The minigame opens. No ingredient is used, the clock doesn't move, no chocolate is given and "Made" doesn't change. The result says "Practice. No chocolate was made.". |
| Press Practice at 2540 | It works, because it spends no time. |
| With a gamepad: move to the buttons and press A | The three buttons can be reached from the slots, and Make and Practice work. |
| Press Quick Craft | It works as before (always Normal in Tier I, 20 minutes, no minigame). |
| Unlock Tier II (3 of each Tier I chocolate), carry its ingredients and press Make on Autumn Ember | The table menu closes and the minigame of Autumn Ember opens, with three lanes. |
| Play the song to the end | The ingredients are taken (2 Gem Cocoa, 1 Maple Syrup, 3 Hazelnut and 1 Twilight Spark), the clock moves 40 minutes, and the chocolate comes with the quality of the result (Iridium gives 2). "Made" goes up by the same number. |
| Do the same with Dawn Mocha | It works the same: 2 Gem Cocoa, 3 Coffee Bean, 1 Large Milk and 1 Twilight Spark, 40 minutes. |
| Press Practice on a Tier II chocolate, with and without the ingredients | The minigame opens as practice, with no cost, no time and no chocolate. |
| Unlock Tier III, carry its ingredients and press Make on Starlit Praline | The table menu closes and the minigame opens, with four lanes. After the song the ingredients are taken, the clock moves 1 hour, and the chocolate comes with the quality of the result (Iridium gives 2). |
| Do the same with Ancient Reverie, and press Practice on both | Make works the same. Practice opens the minigame with no cost, no time and no chocolate. |
| Set the time to 2520 and press Make on a Tier II chocolate | The red message "The moon has set. Even ghosts rest. Try again tomorrow." shows, and nothing is spent. |

## Progression

Use a placed table and enough ingredients. Run `moonlit_stage_table_bought` first, so the counters start at zero. The tiers have
nothing on the screen yet: the unlock is checked with the `moonlit_status` command.

| Step | Expected result |
|---|---|
| Run `moonlit_status` on a save where nothing was made | Tier II is locked and shows each Tier I chocolate at 0/3. Tier III and Tier IV are locked and say that the recipes of the tier below don't exist yet. |
| Make 3 Moonlit Bars and run it again | Moonlit Bar shows 3/3 and the others 0/3. Tier II is still locked. |
| Make 3 of two other chocolates | They show 3/3. Tier II is still locked while one is missing. |
| Make the third unit of the last Tier I chocolate | The SMAPI console shows "Tier 2 was unlocked." and `moonlit_status` says Tier II is unlocked. |
| Make more chocolates | The message doesn't show again. |
| Make an Iridium result in the minigame (2 chocolates) | Both count: the chocolate goes up by 2 in `moonlit_status` and in "Made". |
| Use Quick Craft for some of the units | They count the same. |
| Look at the table menu and the book after Tier II unlocks | Nothing changed on the screen: the "?" slots of Tier II are still there. |
| Sleep, quit and reload | Tier II is still unlocked. |
| Run `moonlit_stage_table_bought` and then `moonlit_status` | Everything is back to zero and Tier II is locked again. |
| Make units with the minigame, but leave before the end | Nothing counts. |
| Practice | Nothing counts. |
| Tier III and Tier IV | They stay locked, because the recipes of Tier II and Tier III don't exist yet. |

## Hunt materials

Load a save and give yourself the three materials with the `player_add` commands (see the commands at the top).

| Step | Expected result |
|---|---|
| Give yourself a Twilight Spark | It appears in the backpack with a violet and gold four-pointed spark, the name "Twilight Spark" and the description "A spark of the hour between day and night. It never quite goes out." |
| Give yourself an Eclipse Essence | A dark moon over a golden sun, the name "Eclipse Essence" and the description "The moment a shadow covers the light, kept whole." |
| Give yourself a Memory Ember | A rose and amber flame over coals, the name "Memory Ember" and the description "A warm ember that remembers who lit it." |
| Look at the old icons (the berry, the chocolates and the book) | They are the same as before, with no change. |
| Try to eat one | It can't be eaten. |
| Try to trash it | It can't be trashed. |
| Put it in the shipping bin | It isn't accepted. |
| Give it as a gift to a villager | It isn't accepted as a gift. |
| Look at the price in the tooltip | There is no price shown for selling. |
| Stack more than one | They stack, as normal items. |
| Sleep, quit and reload | They are still in the backpack. |
| Use one in a recipe | None of the current recipes use it. This is on purpose for now. |

## Gentle ghost

Load a save and run `moonlit_ghost` in the SMAPI console, in the farm first and later in the Mines (use the elevator or
`debug mine 5`, `debug mine 45` and `debug mine 85` to reach floors of the three areas).

| Step | Expected result |
|---|---|
| Run `moonlit_ghost` on the farm | A message "A gentle ghost is floating nearby." shows, and a small round white-lilac ghost floats two tiles in front of you, rising and falling gently, with its wavy hem shifting a little. |
| Look at it for a while | It keeps floating in the same place. It doesn't move toward you and doesn't attack. |
| Walk away and come back | It is still there, drawn in the right place of the map as the screen moves (it doesn't slide with the screen). |
| Press the action button without the cursor over it | Nothing happens to the ghost. |
| Point the cursor at it from far away and press the action button | Nothing happens. You have to be close, about 2 tiles. |
| Stand close, point the cursor at it and press the action button | The ghost bows with its eyes closed in a smile, a soft chime plays, and 1 Twilight Spark goes to the backpack. The usual "+1" item message shows. |
| Look at it right after | It fades into gold and violet sparkles in about one second, and is gone. |
| Run `moonlit_ghost eclipse` and touch it | It leaves 1 Eclipse Essence. |
| Run `moonlit_ghost memory` and touch it | It leaves 1 Memory Ember. |
| Fill the backpack and touch a ghost | The material drops at your feet and can be picked up. |
| Run `moonlit_ghost` and walk to another place (the house, for instance) | The ghost is gone. |
| Go in the Mines on floor 5 and run `moonlit_ghost` | The ghost leaves Twilight Spark. |
| Go to floor 45 and run it | The ghost leaves Eclipse Essence. |
| Go to floor 85 and run it | The ghost leaves Memory Ember. |
| Run it with a wrong name, such as `moonlit_ghost moon` | The console says to use twilight, eclipse or memory. |
| Run `moonlit_ghost` two times in a row | The second ghost replaces the first: there is only one at a time. |
| Change the zoom level of the game and look at the ghost | It stays the size of one tile, in the right place. |
| Sleep, quit and reload | There is no ghost. |
| Menu open (the table, the book) | The ghost can't be touched while a menu is open. |
| With a gamepad: touch the ghost with the action button, close to it | It works the same way. |

## Gentle ghost, one a day in each area

Use `moonlit_ghost_floors` to see where the day's ghosts are, and the Mines floors with the elevator or `debug mine N`.
Use a save where you have made at least one chocolate at the table (the ghosts only come after it) and have reached floor 40 or deeper in the Mines for the full test. To change the day, sleep or use
`world_setday N` (from SMAPI's Console Commands). The ghost of a floor you reach is chosen from the day, so floors
change from one day to the next.

| Step | Expected result |
|---|---|
| Before making any chocolate (run `moonlit_stage_table_bought` first), go to the floor shown for floors 1-39 | There is no ghost, and `moonlit_ghost_floors` says that the ghosts don't come yet because you haven't made a chocolate. |
| Make one chocolate at the table, then go to that floor | The ghost comes. `moonlit_ghost_floors` says that the ghosts are coming. |
| Run `moonlit_ghost_floors` | The console shows the day, and for each area (floors 1-39 with Twilight Spark, 40-79 with Eclipse Essence and 80-119 with Memory Ember) the floor of the ghost today, whether you reached the area and the state "waiting". |
| Run it again, and again after quitting and loading the save | The floors are the same all day. |
| Sleep, or use `world_setday` to change the day, and run it | The floors are different from the day before in most cases. Repeat for 10 or more days: they change, and each is inside its own area (1 to 39, 40 to 79, 80 to 119), with no floor out of its area. |
| Look at the floors over many days | They cover the area (they aren't always near the start or the same few floors). |
| Run the command in a save with a new farm, on the same day | The floors are different, since they depend on the save. |
| Go in the Mines to the floor shown for floors 1-39 | On arrival, the message "A gentle ghost is floating nearby." shows and a gentle ghost floats a few tiles from you (2 to 5 tiles), on free ground. |
| Touch it | It leaves Twilight Spark and fades, as in the other test. `moonlit_ghost_floors` now says "collected" for that area. |
| Leave the floor and come back the same day | There is no ghost. A ghost already collected doesn't come back that day. |
| Go to the floor of another area's ghost, and touch it too | It leaves its own material (Eclipse Essence for floors 40 to 79, Memory Ember for 80 to 119). |
| Run `moonlit_ghost_floors reset`, then go to the floor of an area | The ghost is there again. |
| Arrive at a ghost's floor and leave without touching it | `moonlit_ghost_floors` says "lost" for that area. Coming back the same day brings no ghost. |
| Next day, after losing a ghost | The ghost of the day is waiting on its new floor. |
| Go to floors of the area which aren't the ghost's floor | There is no ghost. |
| Use the elevator and the ladders to reach floors | The ghost appears on arrival no matter how you got there. |
| Go to a floor of an area you haven't reached yet, using `debug mine N` | It counts as reached: the ghost shows if it is on that floor. |
| See `moonlit_ghost_floors` before reaching floor 40 on a new save | The areas 40-79 and 80-119 say "not reached", and their floors don't bring a ghost until you get to floor 40 or 80. |
| Use `moonlit_ghost` (the test command) | It still works, and leaving the floor doesn't change the "lost" state of any area. |
| Look at the HUD message each time a ghost appears | Only one message, no repeats. |

## Memory

The mod must run on a computer with 1 GB of RAM in total. The goal is for the mod to add less than 30 MB of
memory. Measure it for each feature, comparing the game with and without the mod on the same save.

On Linux, with only the terminal:

1. **Without the mod:** move the `MoonlitConfections` folder out of `Mods` and start the game through SMAPI.
2. **Same scenario:** load the same save, go to the same place (for example the farmhouse) and wait 2 minutes.
3. **Measure**, with the game running:

```bash
pid=$(pgrep -f StardewModdingAPI | head -1)
grep -E 'VmRSS|VmHWM' /proc/$pid/status
```

   `VmRSS` is the physical memory in use now and `VmHWM` is the peak since the game started, both in kB.
4. **With the mod:** close the game, put the folder back, start the game again and repeat steps 2 and 3.
5. **Compare:** `VmRSS` with the mod minus `VmRSS` without it. The result should be under 30 MB.
6. **Repeat** each run 3 times and use the average. If two runs of the same setup already differ by 20 or 30 MB,
   the difference is noise and one measurement proves nothing.

To follow the memory while playing, sample it every 5 seconds:

```bash
while sleep 5; do grep VmRSS /proc/$pid/status; done
```

For each new feature, also measure at its heaviest moment. For example, with several Spirit Roasters placed and
working, and, once the minigame exists, during a song.

The absolute numbers include the whole game, so only the difference says something about the mod. Running on a
computer with 1 GB of RAM is the only real proof of the limit.

| Feature | Without the mod (VmRSS) | With the mod (VmRSS) | Difference |
|---|---|---|---|
| Version 1.0.0 | Not measured | Not measured | |
