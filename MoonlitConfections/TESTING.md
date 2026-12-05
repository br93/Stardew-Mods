# Testing

## Results (version 0.1.0)

Reported by the author on Linux (.NET 6 SDK, Stardew Valley 1.6.15, SMAPI 4.5.2). Results were reported by test
group, so not every row in the tables below was confirmed one by one. The tables remain the checklist for
retesting after changes.

| Area | Result |
|---|---|
| Build, install and loading in SMAPI | Passed (with warning `CS9057`) |
| Letter stationery, text and title, delivered with the console command | Passed |
| Letter after harvesting a Sweet Gem Berry | Passed |
| Smaller stationery texture (320x204) | Passed |
| Garden pot harvest | Not tested |
| Berries which must not send the letter (bought, received, from a chest) | Not tested |
| Gem Cocoa item | Passed |
| Spirit Roaster machine | Passed |
| Spirit Roaster crafting recipe | Passed |
| Second letter and recipe from the letter | Not tested |
| Memory use | Not measured |

Use a **new save or a copy of a save**. Never test on your only copy.

## Console commands

All the commands used in the tests below, to run in the SMAPI console with a save loaded. `player_add` and
`world_setseason` come from SMAPI's Console Commands mod, and `debug ...` commands are the game's own. Spaces
inside names need the quotes shown.

| Command | What it does |
|---|---|
| `debug mailForTomorrow br93.MoonlitConfections_Invitation` | Sends the invitation letter the next morning. |
| `debug seenmail br93.MoonlitConfections_Invitation false` | Marks the invitation as not received, so it can be received again. |
| `debug seenmail br93.MoonlitConfections_Invitation` | Marks the invitation as already read, which schedules the second letter for the next morning. |
| `debug seenmail br93.MoonlitConfections_RoasterLetter false` | Marks the second letter as not received, so it can be received again. |
| `world_setseason fall` | Sets the season to fall, when Sweet Gem Berries grow. |
| `player_add name "Rare Seed"` | Gives the seed which grows Sweet Gem Berries. |
| `debug growcrops 24` | Grows the crops 24 days, enough for a Sweet Gem Berry. |
| `player_add name "Sweet Gem Berry" 5` | Gives 5 Sweet Gem Berries. |
| `player_add (O)br93.MoonlitConfections_GemCocoa` | Gives a Gem Cocoa. |
| `player_add (BC)br93.MoonlitConfections_SpiritRoaster` | Gives a Spirit Roaster. |
| `debug craftingrecipe br93.MoonlitConfections_SpiritRoaster` | Teaches the Spirit Roaster crafting recipe. |
| `player_add name "Hardwood" 10` | Gives 10 Hardwood, for the recipe test. |
| `player_add name "Iron Bar" 5` | Gives 5 Iron Bars, for the recipe test. |
| `player_add name "Coal" 5` | Gives 5 Coal, for the recipe test. |
| `player_add name "Refined Quartz" 1` | Gives 1 Refined Quartz, for the recipe test. |
| `player_add name "Parsnip"` | Gives a Parsnip, to test an item the Spirit Roaster must refuse. |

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

## Memory

The mod must run on a computer with 1 GB of RAM in total. For each feature, compare the memory used by the game
with and without the mod, and record both numbers here.
