# Moonlit Confections: details of the mod

> **Spoilers.** This file describes everything the mod does, including the parts the player is meant to discover.
> If you only want to know what the mod is and how to install it, read the [README](../README.md).

## Introduction

Moonlit Confections adds one long chain of progress to Stardew Valley. A ghost who remembers the taste of chocolate
teaches you, through letters, to turn Sweet Gem Berries into chocolates. Each step opens the next, and nothing in
the chain can be skipped:

**harvest a berry → letters → Spirit Roaster → Gem Cocoa → Chocolatier Table → chocolates by tier → recipe book and
notes → Moonlit Crown → gift.**

This file describes the mod as it is in version 0.1.0, checked against the code. What is planned but not built is
only in the last section, "Planned". Numbers are the ones in the code. In-game text is in English.

**How the file is organized.**
- Section 1 is the map: the whole chain split into **15 stages (0 to 14)**, and the eleven notes of the book.
- Sections 2 to 12 explain each part of the chain in detail (letters, items, table, cart, chocolates, minigame, book,
  hunt, gifts, festival, final scene). Each stage of section 1 points to the section where it is explained.
- Section 13 lists what the mod keeps in the save, and section 14 what is still to come.

**Stages and test commands.** The stages are the same ones as the stage commands of [`TESTING.md`](TESTING.md)
(`moonlit_stage_...`), which take a save to the end of a stage, and `moonlit_status` shows which one a save is in.
The notes have their own commands (`moonlit_note..._...`).

## Contents

1. [The path through the mod](#1-the-path-through-the-mod)
2. [Letters](#2-letters)
3. [Items and machines](#3-items-and-machines)
4. [Chocolatier Table](#4-chocolatier-table)
5. [Traveling Cart](#5-traveling-cart)
6. [The chocolates](#6-the-chocolates)
7. [Rhythm minigame](#7-rhythm-minigame)
8. [Moonlit Recipe Book and the Ghost's Notes](#8-moonlit-recipe-book-and-the-ghosts-notes)
9. [Hunt materials and the gentle ghosts](#9-hunt-materials-and-the-gentle-ghosts)
10. [Gifts](#10-gifts)
11. [The Dance of the Moonlight Jellies](#11-the-dance-of-the-moonlight-jellies)
12. [The final scene](#12-the-final-scene)
13. [What the mod keeps in the save](#13-what-the-mod-keeps-in-the-save)
14. [Planned](#14-planned)

## 1. The path through the mod

### The story

The ghost was a man who loved someone and never managed to tell them. He made sweets for that person and practiced
what he wanted to say while he stirred, but every time he got to the door he went back home. The night he finally
went to say it, he went out to sea and never came back. Now he is a ghost, and the only thing he still remembers
well is the taste of chocolate.

A Sweet Gem Berry from your farm wakes him up. He can't carry anything to anyone himself, so he teaches you to make
the chocolates. At the end he asks you to give the Moonlit Crown to someone who matters to you, and to tell him if
they smiled.

The story reaches you in two ways:
- **Letters.** There are three in the first stages, which only teach: what to make and where to buy what is missing. Two more come later: one for the festival (section 11) and one for the ending.
- **Notes in the recipe book.** There are eleven. Notes 1 to 10 come with the stages, from the seventh on, and tell what
  happened to him. Note 11 comes after the ending.

The story closes on the Beach, in the scene with the Old Mariner (section 12): after the Crown is given, a letter
calls you there, and he reveals who he is.

### The stages at a glance

A stage is done when its last thing happened. A save is "in" the last stage it completed. The commands are the stage
commands of [`TESTING.md`](TESTING.md): each one takes a save to the end of that stage.

| Stage | Name | Command | Section |
|---|---|---|---|
| 0 | Clean start | `moonlit_stage_clean` | |
| 1 | First harvest | `moonlit_stage_first_harvest` | 2 |
| 2 | Letter 1 read | `moonlit_stage_letter1_read` | 2 |
| 3 | Letter 2 read | `moonlit_stage_letter2_read` | 2, 3 |
| 4 | First Gem Cocoa | `moonlit_stage_first_cocoa` | 3 |
| 5 | Letter 3 read | `moonlit_stage_letter3_read` | 2, 5 |
| 6 | Table bought | `moonlit_stage_table_bought` | 4, 5 |
| 7 | Tier I made | `moonlit_stage_tier1_done` | 4, 6, 8 |
| 8 | Tier II made | `moonlit_stage_tier2_done` | 6, 9 |
| 9 | Tier III made | `moonlit_stage_tier3_done` | 6, 9 |
| 10 | Tier IV fillings made | `moonlit_stage_fillings_done` | 6, 7 |
| 11 | Moonlit Crown made | `moonlit_stage_crown_made` | 6, 7 |
| 12 | Crown given | `moonlit_stage_crown_gifted` | 10 |
| 13 | Ending letter read | `moonlit_stage_ending_letter` | 2, 12 |
| 14 | Ending scene seen | `moonlit_stage_ending_seen` | 8, 12 |

### Each stage

For each stage, "In the story" is how the stage reads inside the story, not a retelling of its texts. These are the
reading of the author's material, and the planned ending may change them.

#### Stage 0: Clean start
**In the story.** Nothing yet. The ghost exists only as a possibility, and the farm is just a farm.

**You do:** nothing yet.

#### Stage 1: First harvest
**In the story.** The berry is what connects you to him. Note 4 says he once bought a whole cart of strange seeds for
the person he loved, so the Sweet Gem Berry was probably his gift before it was yours. When you harvest one, you are
doing, without knowing, the same thing he did. That is why it wakes him.

**You do:** harvest a Sweet Gem Berry from a crop you planted.
**Done when:** letter 1 (A Sweet Invitation) is set to arrive the next morning.

#### Stage 2: Letter 1 read
**In the story.** He is shy. He doesn't give his name, he apologizes, and he doesn't ask for anything: he offers to
teach you. This is how he behaves with the person he loved too, always careful, never directly asking. It also sets up
the idea that the berry is worth more as a gift than as a product.

**You do:** read the invitation.
**Done when:** letter 2 (A Question of Warmth) is set to arrive the next morning.

#### Stage 3: Letter 2 read
**In the story.** The first lesson is about patience. The berry needs time, and he says he learned that the hard way,
which hints at his own mistake: he waited too long to say what he wanted. That he knows what is in your toolbox is
a sign that he is closer than he looks.

**You do:** read letter 2.
**Done when:** you know the Spirit Roaster recipe.

#### Stage 4: First Gem Cocoa
**In the story.** Your first result is his first result in a long time. The cocoa is what he can still recognize, so
it is the first time he is sure that you can really follow him. The two days of waiting repeat the lesson of letter 2.

**You do:** craft the Spirit Roaster, put in a Sweet Gem Berry and wait 2 days for 5 Gem Cocoa.
**Done when:** the first Gem Cocoa is in your backpack, and letter 3 (A Proper Workshop) is set to arrive the next morning.

#### Stage 5: Letter 3 read
**In the story.** The cart is the same one from note 4. He is sending you to the place where he once bought the
seeds, so you are following his steps. The joke about the spoon is the only light moment he allows himself, and it
shows who he was before: someone who had friends in a town and a life with other people.

**You do:** read letter 3.
**Done when:** the Traveling Cart sells the table (section 5).

#### Stage 6: Table bought
**In the story.** The table is where he used to sit with the person he loved ("a table like this one", note 1). It is
no longer his, it is yours, and from here on he stops writing: he is no longer teaching from outside, he is working
beside you.

**You do:** buy the table recipe (2,000g) and craft it, or buy the table ready (6,000g).
**Done when:** you have the table.

#### Stage 7: Tier I made
**In the story.** The first chocolates are the easy ones, and so are the first notes: a memory and an admission. The
memory is that he lost the person along with the smile. The admission is that the heart was hard because the difficult
part was giving it. The Midnight Heart, one of the Tier I chocolates, is the same thing: it is made to be given. He is
telling you the theme of the whole mod early, and you only notice later. The book arriving by your pillow also says
that he has been trusting you for some time already.

**You do:** make each of the four Tier I chocolates 3 times, with Make (minigame) or Quick Craft.
**Done when:** Tier II unlocks, and you have the book. Notes 1 and 2 are reached. The gentle ghosts of the Mines start with the first chocolate.

#### Stage 8: Tier II made
**In the story.** Here the story leaves the table and goes to the sea. The lights on the water (note 3) sound like the
Moonlight Jellies, which makes the beach the place where he meant to speak, though it isn't stated yet. Note 4 closes
the loop with the seed cart. The Mines ghosts also show up: the Twilight Spark is a piece of him you collect, as if
the other ghosts were leaving him pieces of himself.

**You do:** hunt Twilight Sparks (floors 1 to 39) and make each of the two Tier II chocolates 3 times.
**Done when:** Tier III unlocks. Notes 1 to 4 are reached.

#### Stage 9: Tier III made
**In the story.** This is the stage where he admits his fear. The notes aren't about not knowing what to say, but
about not being able to say it out loud: the words were good in his head and small once spoken. The Eclipse Essence,
"a shadow over the light", matches this: he had the light, and then something covered it. Notes 5 and 6 are the
reason the mod is about chocolate and not letters. Sweets could say what he couldn't.

**You do:** hunt Eclipse Essences (floors 40 to 79) and make each of the two Tier III chocolates 2 times.
**Done when:** Tier IV unlocks. Notes 1 to 6 are reached.

#### Stage 10: Tier IV fillings made
**In the story.** He keeps delaying until the delay turns into the ending: the sea. The fillings are named after what
he lacked or lost: the beginning (Memory), the heart (Journey) and mastery. The Moonlit Crown's description says its
gem stands for "what was remembered, what was felt and what was learned". So the three fillings are three things he
wants to hand over, and that is why you have to make all three before you can see the Crown. Notes 7 and 8 explain why
there is no time left.

**You do:** make each filling once, only in the minigame. A score under 40% makes nothing.
**Done when:** the three fillings exist. Notes 1 to 8 are reached, and the Moonlit Crown appears in the table menu.

#### Stage 11: Moonlit Crown made
**In the story.** The Crown is what he couldn't say, made into an object. Note 9 says it doesn't need him to be the
one who gives it, so he lets go of being the one who finishes the story. Note 10 gives you his place: you carry it,
and you watch the face he can't see. The Memory Ember "remembers who lit it", so it makes sense that it is the last
thing you need: it comes from the part of the Mines that is the deepest, like the memory that is the hardest to reach.

**You do:** hunt 2 Memory Embers (floors 80 to 119), gather 5 Gem Cocoa and the three fillings in Gold quality or better, and play the Crown's song.
**Done when:** you have the Moonlit Crown. Notes 1 to 10 are reached (note 9 when you first have everything together).

#### Stage 12: Crown given
**In the story.** You do for someone else what he couldn't do for the person he loved. Which villager you choose is
yours to decide, and the mod doesn't change that: the Crown is loved by everyone. His question is whether they smiled.
The ending is where he gets his answer, and where the sea and the Beach finally explain who he is.

**You do:** give the Crown to any villager.
**Done when:** the mod saves that a Crown was given.

#### Stage 13: Ending letter read
**In the story.** The morning after the Crown is given, a letter with no signature arrives. It is the first time he doesn't sign as the friend who remembers the taste: he is about to say who he is.

**You do:** sleep, and read the letter.
**Done when:** the letter *The Tide Has Turned* is read.

#### Stage 14: Ending scene seen
**In the story.** On the east side of the Beach, the Old Mariner says who he is, asks if they smiled, and says goodbye. It closes what the notes left open.

**You do:** go to the Beach and watch the scene (or skip it).
**Done when:** the scene ends. Note 11 reaches the book and the achievement New Tomorrow is given.

## 2. Letters

All five come on the same night-toned stationery, once each, with the sender signed as "A friend who still
remembers the taste".

| Letter | Title | When it arrives | What it does |
|---|---|---|---|
| 1 | A Sweet Invitation | The morning after your first Sweet Gem Berry harvest after installing the mod | Introduces the ghost's offer. Gives nothing |
| 2 | A Question of Warmth | The morning after you read letter 1 (or the next morning, if you had read it before updating the mod) | Teaches the Spirit Roaster recipe |
| 3 | A Proper Workshop | The morning after the first Gem Cocoa reaches your backpack, once letter 2 was read | Tells you to seek the pig in the fez and spectacles (the Traveling Cart). Gives nothing |
| 4 | Lights on the Water | The morning of the 28th of summer, once per save, if you have the recipe book | Asks you to take a Midnight Heart to the festival and to talk to everyone. See section 11. Gives nothing |
| 5 | The Tide Has Turned | The morning after the first Moonlit Crown is given, once per save | Asks you to go to the Beach today. Not signed. See section 12. Gives nothing |

**What counts as a harvest for letter 1.** Only your own harvests of a Sweet Gem Berry from a crop you planted, on
the farm or in other places where you can plant. A berry you bought, received, took from a chest, or already had
doesn't count, and neither does a harvest by Junimos (the mod only uses events of SMAPI). Garden pots are meant to
work as well.

## 3. Items and machines

| Item | What it is | Notes |
|---|---|---|
| Gem Cocoa | The base ingredient of every chocolate: an orange cocoa pod with a violet stripe | Sells for 500g. Can't be eaten. An ordinary ingredient: the Artisan profession doesn't raise its price |
| Spirit Roaster | An iron cauldron with a violet flame | Machine. See below |
| Chocolatier Table | A lilac stone pedestal with a chocolate bar carved on its front | Machine. See section 4 |
| Twilight Spark, Eclipse Essence, Memory Ember | The materials the gentle ghosts leave | No price. Can't be trashed or given. Can only be kept and used in recipes. See section 9 |
| Moonlit Recipe Book | A purple book with a golden crescent moon and a star | No price. Can't be trashed, sold, eaten or given. See section 8 |
| The chocolates | Twelve items | See section 6. All are Artisan Goods, so the Artisan profession raises their price |

**Spirit Roaster.** It's crafted from 10 Hardwood, 5 Iron Bar, 5 Coal and 1 Refined Quartz, once you know the
recipe (letter 2). It can be placed indoors and outdoors. Put in 1 Sweet Gem Berry and, two days later, it gives 5
Gem Cocoa. It takes one berry at a time and ignores anything else. The berry's quality doesn't matter. The cauldron
shows a lit sprite while it works.

## 4. Chocolatier Table

The table can be placed indoors and outdoors, in any number. It is crafted from 5 Hardwood, 3 Gold Bar and 3 Gem
Cocoa once you know the recipe, or bought ready at the Traveling Cart. Using it (with the action button, standing
next to it) opens the chocolate menu.

### The menu

- **Layout.** A grid of icons, one row for each tier. The Tier I chocolates are shown from the start. The recipes of
  the next tiers show as "?" until the tier unlocks, and Tier IV also has a "?" for the assembly of the Moonlit Crown
  until the three fillings were made once each.
- **The selected recipe.** Its name, description, ingredients and how many times you made it ("Made: N"). The effect
  is only shown in the recipe book. If the description and the ingredients don't fit above the buttons, they scroll
  (mouse wheel, arrows on the right, or the right stick of the gamepad).
- **Ingredients.** Each shows what you carry over what is needed, in red when missing. Only the backpack counts, not
  chests. Ingredients which need Gold or Iridium quality have a gold star and an iridium star beside the name.
- **Buttons.** Make, Practice, Quick Craft and Book. The Book button, at the top left, closes the table and opens the
  recipe book (it works even without carrying the book).
- It works with mouse, keyboard and gamepad.

### Make, Practice and Quick Craft

| Button | What it does |
|---|---|
| **Make** | Opens the rhythm minigame of the chocolate. When the song ends, the ingredients are taken from your backpack, the time of the tier passes (the clock doesn't move during the song) and you get the chocolate, with the quality and the quantity the result earned. Nothing is spent if you leave before the song starts |
| **Practice** | Plays the same song with no cost and no reward. It works without the ingredients. The results say that no chocolate was made |
| **Quick Craft** | Makes one chocolate at a time, right away: takes the ingredients and the time of the tier, plays a reward sound and gives one chocolate of **normal quality**. It is not available for Tier IV (the button is grey and says that recipe only comes from the song) |

- **Refusals.** Make and Quick Craft refuse, and spend nothing, when an ingredient is missing, or when the time would
  reach 2 a.m. (the message says the moon has set).
- **Backpack full.** The chocolate drops at your feet.
- **The truffle.** A floating truffle shows over the table, for a few seconds, when a chocolate is done.
- **Time.** Each tier takes: Tier I 20 in-game minutes, Tier II 40 minutes, Tier III 1 hour, Tier IV 2 hours. Quick
  Craft takes the same time as Make.
- **Quality.** Silver, Gold and Iridium, and two chocolates instead of one, come only from the minigame (see
  section 7). Luck doesn't change anything.

### Progression and counters

- **Unlocks.** Tier II needs 3 units of each Tier I recipe made, Tier III needs 3 of each Tier II recipe, and Tier IV
  needs 2 of each Tier III recipe. Every chocolate made counts, so an Iridium result (two chocolates) counts twice,
  and so does Quick Craft.
- **When a tier unlocks.** Its recipes take the place of the "?" slots in the table menu and in the recipe book.
- **Counters.** The count of each recipe is kept in the save, starts at zero and only counts chocolates made at the
  table.

## 5. Traveling Cart

After letter 3 was read, the cart sells two things, at the top of its list. They show on every visit until they are
gone:

| Offer | Price | Stops showing when |
|---|---|---|
| Chocolatier Table recipe | 2,000g | You know the recipe |
| Chocolatier Table, ready | 6,000g | You buy it at the cart (the "table bought" mark is saved only when the table arrives with the shop open) |

Each is sold once. Someone who buys the recipe and crafts the table keeps seeing the ready table offer.

## 6. The chocolates


Twelve chocolates, in four tiers. The effects are what they give when eaten (energy and health restored, and the buff
for the number of real minutes shown). Buffs are in real minutes.

### Tier I (20 in-game minutes each, 2 lanes)

| Chocolate | Ingredients | Effect | Sells for |
|---|---|---|---|
| Moonlit Bar | 1 Gem Cocoa, 2 Sugar | Restores 120 energy and 54 health | 780g |
| Phantom Truffle | 1 Gem Cocoa, 1 milk of any kind (Milk, Large Milk, Goat Milk or Large Goat Milk) | Restores 30 energy. +1 Speed for 5 minutes | 813g |
| Honey Wisp | 1 Gem Cocoa, 1 Honey | Restores 30 energy. +2 Luck for 6 minutes | 780g |
| Midnight Heart | 1 Gem Cocoa, 1 Sugar, 1 Earth Crystal | Can't be eaten: made to be given | 780g |

### Tier II (40 in-game minutes each, 3 lanes)

Each takes 1 Twilight Spark, which the gentle ghosts of the Mines leave.

| Chocolate | Ingredients | Effect | Sells for |
|---|---|---|---|
| Autumn Ember | 2 Gem Cocoa, 1 Maple Syrup, 3 Hazelnut, 1 Twilight Spark | Restores 200 energy and 90 health. +3 Defense for 7 minutes | 1,600g |
| Dawn Mocha | 2 Gem Cocoa, 3 Coffee Bean, 1 Large Milk, 1 Twilight Spark | Restores 50 energy. +2 Speed and +1 Farming for 7 minutes | 1,800g |

### Tier III (1 in-game hour each, 4 lanes)

Each takes 1 Eclipse Essence, which the gentle ghosts of the Mines leave.

| Chocolate | Ingredients | Effect | Sells for |
|---|---|---|---|
| Starlit Praline | 3 Gem Cocoa, 1 Starfruit, 1 Truffle, 1 Diamond, 1 Eclipse Essence | Restores 300 energy and 135 health. +2 Luck for 10 minutes | 3,200g |
| Ancient Reverie | 3 Gem Cocoa, 1 Ancient Fruit, 1 Large Goat Milk, 3 Void Essence, 1 Eclipse Essence | Restores 100 energy. +1 Mining and +1 Foraging for 10 minutes | 3,600g |

### Tier IV: the three fillings (2 in-game hours each, 4 lanes)

Only from the minigame. A component marked "protected" comes back if the song fails (see below).

| Filling | Ingredients | Effect | Sells for |
|---|---|---|---|
| Memory of Beginnings | 3 Gem Cocoa, 5 Salmonberry, 3 Wild Horseradish, 1 Egg (white or brown), 1 Honey Wisp (protected) | Restores 250 energy and 112 health. +3 Luck and +2 Foraging for 10 minutes | 5,500g |
| Heart of the Journey | 4 Gem Cocoa, 1 Wine, 1 Cheese, 1 Gold Bar, 1 Dawn Mocha (protected) | Restores 500 energy and 225 health. +4 Defense and +20 Maximum Energy for 10 minutes | 6,500g |
| Crown of Mastery | 5 Gem Cocoa, 1 Prismatic Shard (protected), 3 Iridium Bar, 1 Dragon Tooth (protected), 1 Starlit Praline (protected) | Restores 375 energy and 168 health. +1 Farming, Fishing, Mining, Foraging and Luck for 10 minutes | 8,000g |

### Tier IV: the Moonlit Crown


- **Assembly.** It shows in place of the fourth "?" of Tier IV once you made each of the three fillings once. It takes
  5 Gem Cocoa, the three fillings (Memory of Beginnings, Heart of the Journey and Crown of Mastery, each of Gold
  quality or better) and 2 Memory Embers.
- **Time and make.** 2 hours, only from the minigame (no Quick Craft).
- **Result.** Always 1 crown, even with an Iridium result, with the quality the score earned.
- **What it is.** It can't be eaten. It's a gift, and sells for 12,000g.
- **Gift.** See section 10.

### Failure in Tier IV

A score below 40% in a Tier IV recipe makes nothing. The time passes, and the results say "It crumbled. Nothing was
made."

- **Fillings.** The common ingredients (Gem Cocoa and the rest) are lost. The ingredients marked protected come back.
- **Moonlit Crown.** The 5 Gem Cocoa and the 2 Memory Embers are lost. The three fillings come back.

## 7. Rhythm minigame

Opened by the Make and Practice buttons of the table, and by the test command `moonlit_minigame`.

### How it plays


- **Start.** An instructions screen, with the buttons "Start" and "Change keys" (the D-pad, the mouse and Tab or Y
  select them). After Start there is a 3 second countdown, and then the music. Once it plays there is no pause and no
  way out (Esc doesn't leave).
- **Lanes.** Notes come down the lanes and you press the button of a note when it reaches the line.
  - Tier I songs use 2 lanes: **A** and **X**.
  - Tier II songs use 3 lanes: **A**, **X** and **B**.
  - Tier III, Tier IV and the Moonlit Crown use 4 lanes: **A**, **X**, **B** and **Y**.
- **Buttons of each lane.** They follow the game's own settings. **A** is the action button and **X** is the use
  tool button (by default the X key and the C key or left click on a keyboard, and the A and X buttons on a gamepad).
  **B** is the cancel button (the B button on a gamepad, and V by default on a keyboard). **Y** is the open menu
  button (the Y button on a gamepad, and E by default on a keyboard), and it doesn't open the menu during the song.
  The screens show the pad button and the keys of the keyboard.
- **Change keys.** The "Change keys" button (or Tab, or Y on a gamepad) opens a screen with the lanes. Click a lane
  once, then press the key or the pad button to give it. For a mouse button, click a lane and then click, with the
  left or right button, in the box which shows up. If another lane already has that key or button, the two lanes swap.
  "Reset" goes back to the game's keys. The choices are kept in each save.

### Judging

| Press | Judgement | Counts as |
|---|---|---|
| Within 0.075 seconds of a note | Perfect | 100% |
| Within 0.15 seconds of a note | Good | 70% |
| A note nobody hit | Miss | 0% |

A press with no note near it costs nothing. The score is the average of all notes.

The Moonlit Crown song adds two more kinds of note:
- **Chord.** Two notes at the same moment in two lanes. Press both, and each is judged on its own. They are drawn with
  a white frame and a bar between them.
- **Long note.** A note with a tail, judged once. Press it at any moment while it lasts (the timing of the press
  doesn't matter) and hold until the end for a Perfect, or let go before the end for a Good. It is a Miss only if
  you never press it. No note starts while a long note is held.

### Result

| Score | Quality |
|---|---|
| Every note a Perfect (100%) | Iridium, and **2 chocolates** |
| 80% up to 100% | Gold, 1 chocolate |
| 65% up to 80% | Silver, 1 chocolate |
| Under 65% | Normal, 1 chocolate |

The Moonlit Crown is always 1, and a Tier IV recipe under 40% fails (see section 6).

### Sounds

Hitting a note makes a soft music box tick (a little softer for a Good, and a quiet thud for a Miss), so the song
stays the main sound. While the minigame is open, the music of the place is silenced, and it comes back when the
minigame closes. The songs are played from the disk, so they don't use memory.

### The songs

| Chocolate | Length | Notes | Lanes |
|---|---|---|---|
| Moonlit Bar | 20 s | 35 | 2 |
| Phantom Truffle | 20 s | 45 | 2 |
| Honey Wisp | 20 s | 52 | 2 |
| Midnight Heart | 20 s | 59 | 2 |
| Autumn Ember | 25 s | 58 | 3 |
| Dawn Mocha | 25 s | 76 | 3 |
| Starlit Praline | 30 s | 100 | 4 |
| Ancient Reverie | 30 s | 86 | 4 |
| Memory of Beginnings | 30 s | 105 | 4 |
| Heart of the Journey | 35 s | 112 | 4 |
| Crown of Mastery | 38 s | 126 | 4 |
| Moonlit Crown | 40 s | 176 (17 chords, 7 long notes) | 4 |


## 8. Moonlit Recipe Book and the Ghost's Notes

### The book


- **How you get it.** The first time you make a chocolate at the table, a message tells you about a warm shiver and
  says a good night's sleep might help. The next morning, once nothing else is on the screen, the book is in your
  backpack, and a message says the ghost left it by your pillow. If the backpack is full, it drops at your feet. It
  comes only once.
- **Opening it.** Hold the book in the toolbar and press the action button (right click, or A on a gamepad). If you
  point at something the game uses with the same button (a chest, a machine, a door, the mailbox, a villager or an
  animal), the game does that and the book doesn't open: point at the ground or at nothing. You can also open it
  with the "Book" button of the table menu.
- **Pages.** Tabs on top: Tier I, II, III, IV and Ghost's Notes. Each tier tab shows how many recipes you discovered
  ("Discovered: 4 of 4"), a row of icons, and, for the selected recipe, its name, price, description, ingredients
  with the amount each needs, and effect. If they don't fit, they scroll. Recipes of tiers not unlocked yet show a
  "?". It works with mouse, keyboard and gamepad (the shoulder buttons change tab).

### The notes


The last tab has the ghost's notes: short thoughts in his own words, which he writes as you progress. Eleven notes:

| Note | Reached when |
|---|---|
| 1 | You get the book |
| 2 | You have made all four Tier I chocolates |
| 3 | You make your first Tier II chocolate |
| 4 | You have made both Tier II chocolates |
| 5 | You make your first Tier III chocolate |
| 6 | You have made both Tier III chocolates |
| 7 | You make your first Tier IV filling |
| 8 | You have made the three fillings |
| 9 | You have, together in the backpack, everything the Moonlit Crown needs (remembered, so spending it later doesn't take the note back) |
| 10 | You make the Moonlit Crown |
| 11 | You see the final scene on the Beach. It is the last note of the book |

- **Reading.** Reached notes are kept in the save and show in order. If they don't fit, arrows and the mouse wheel
  move the page.
- **A new note.** A small gold star shows on the tab until you open it. A message in the corner (one of four lines,
  chosen at random, such as "The Moonlit Recipe Book feels a little heavier.") tells you a new note was written. Note 11 has its own message: "The Moonlit Recipe Book hums, for the last time."
  It shows as soon as you are free, so it waits while a menu is open, and it doesn't show for a note you already read
  in the book. The first note comes with the book, which has its own message.
- **The end of the book.** A dim "..." after the last note shows there are more notes to come. After the eleventh note,
  it says "The pages end here." instead.

## 9. Hunt materials and the gentle ghosts

Three materials, for the recipes of the higher tiers:

| Material | Look | Left on floors of the Mines | Used by |
|---|---|---|---|
| Twilight Spark | A violet and gold four-pointed spark | 1 to 39 | Tier II recipes |
| Eclipse Essence | A dark moon over a golden sun | 40 to 79 | Tier III recipes |
| Memory Ember | A rose and amber flame over coals | 80 to 119 | The Moonlit Crown (2 of them) |

**The gentle ghost.** A small round white-lilac ghost which floats in a place and never attacks. A message on the
screen says that a gentle ghost is floating nearby. Pressing the action button on it, with the cursor over it and
standing close (about 2 tiles), makes it bow, play a soft sound, leave 1 material in your backpack (or at your feet if
it is full) and fade into sparkles. If you leave the place without touching it, it is gone.

**When they start.** Only after you have made your first chocolate at the table. Before that, nothing changes in the
Mines.

**One a day in each area.** The Mines have three areas: floors 1 to 39, 40 to 79 and 80 to 119. Each day, each area
you have already reached has one gentle ghost, on a floor of that area drawn from the day and your save (the same all
day). When you arrive on that floor, the ghost floats a few tiles from where you arrive. If you leave the floor
without touching it, that ghost is lost until the next day. Once you touch it, it doesn't come back that day.

## 10. Gifts

- **Moonlit Crown and Midnight Heart.** Loved by every villager the game lets you give gifts to (the ones the game gives gift
  tastes to). The friendship is the game's own for a loved
  gift, the same as any other loved gift, on birthdays too. The mod adds nothing to it.
- **Reaction to the Crown.** The villager says one of two lines, chosen at random, also on birthdays. The Midnight
  Heart gets the normal reaction of the game.
- **The first Crown given.** The mod saves a mark that a Crown was given to someone, without saying to whom, for the
  final event (section 12). While the mark isn't saved, the mod checks it once per tick only while a Crown is in your hands. After
  the mark, it checks nothing.
- **Chocolates loved by their own villagers.** Some villagers love two more chocolates, picked from what they like in
  the game and from the text of the chocolate. They love them in any quality, with the normal friendship of a loved
  gift, and each gets an own line, on birthdays too:

  | Villager | Loves |
  |---|---|
  | Abigail | Phantom Truffle, Memory of Beginnings |
  | Sebastian | Moonlit Bar, Ancient Reverie |
  | Haley | Honey Wisp, Starlit Praline |
  | Emily | Dawn Mocha, Heart of the Journey |
  | Penny | Autumn Ember, Moonlit Bar |
  | Leah | Crown of Mastery, Honey Wisp |
  | Maru | Starlit Praline, Crown of Mastery |
  | Alex | Dawn Mocha, Heart of the Journey |
  | Shane | Phantom Truffle, Autumn Ember |
  | Elliott | Memory of Beginnings, Ancient Reverie |
  | Harvey | Dawn Mocha, Moonlit Bar |
  | Sam | Phantom Truffle, Honey Wisp |
  | Robin | Crown of Mastery, Autumn Ember |
  | Demetrius | Starlit Praline, Ancient Reverie |
  | Caroline | Moonlit Bar, Honey Wisp |
  | Pierre | Heart of the Journey, Phantom Truffle |
  | Lewis | Memory of Beginnings, Ancient Reverie |
  | Marnie | Dawn Mocha, Autumn Ember |
  | Jodi | Memory of Beginnings, Starlit Praline |
  | Kent | Heart of the Journey, Crown of Mastery |
  | Gus | Crown of Mastery, Dawn Mocha |
  | Pam | Phantom Truffle, Autumn Ember |
  | George | Ancient Reverie, Moonlit Bar |
  | Evelyn | Honey Wisp, Heart of the Journey |
  | Clint | Starlit Praline, Memory of Beginnings |
  | Linus | Moonlit Bar, Honey Wisp |
  | Willy | Crown of Mastery, Heart of the Journey |
  | Sandy | Starlit Praline, Dawn Mocha |
  | Leo | Autumn Ember, Memory of Beginnings |
  | Krobus | Ancient Reverie, Phantom Truffle |
  | Dwarf | Crown of Mastery, Ancient Reverie |
  | Wizard | Memory of Beginnings, Starlit Praline |
  | Jas | Honey Wisp, Moonlit Bar |
  | Vincent | Phantom Truffle, Autumn Ember |

- **The other chocolates.** The game already makes artisan goods a liked gift for villagers, so every other chocolate
  is liked. The exceptions are Sebastian, Jas and Vincent, who hate artisan goods in the game: they hate the
  chocolates they don't love, and that was kept on purpose. All 34 villagers who take gifts are in the table above.

### Every Heart Given

A collection goal: give every villager one of the two chocolates that villager loves.

- **The marks.** The mod keeps, in silence and at any time, which villagers got one of the two chocolates they love
  (the tables above). The Midnight Heart and the Crown don't count (they are loved by everybody). A gift is found when
  the backpack changes and a villager got a gift at the same time.
- **The achievement.** When all the **34** villagers of the list have got one of their chocolates, the achievement
  **Every Heart Given** is given ("Give every villager a chocolate they love."). It shows in the Collections tab, with
  name and description, before New Tomorrow. It doesn't need the final scene. Leo, Kent, Krobus, the Wizard and the
  Dwarf are all needed.
- **Limitation.** Gifts given before this was added left no record and don't count.
- **How it is checked.** Only with events: when the backpack changes, 34 numbers are compared, and the check stops when
  all the villagers are marked.

## 11. The Dance of the Moonlight Jellies

The 28th of summer is the night of the lights on the water. In the story, it is the night the ghost remembers best:
the one in which he set out to say what he never said (notes 3 and 8). The mod uses it to let the player do what he
could not: carry a Midnight Heart, "made to be given", into the lights and talk to everyone.

It is not a stage of the path. It is an optional moment which comes back every year, and it doesn't block anything,
including the Moonlit Crown.

- **The letter.** Letter 4 (Lights on the Water) arrives on the morning of the 28th of summer, once per save, and
  only if you have the recipe book by the night of the 27th. A player who gets the book later waits for the next
  summer.
- **Entering the festival with a Midnight Heart.** If you enter the festival with a Midnight Heart in the backpack
  (any quality), it is spent, a soft sound plays, and a message in the corner says that every word shared tonight will
  bring you closer. Once per year: if you spent it that summer, no other one is taken.
- **The bonus.** Until the end of that day, each villager who talks to you in a dialogue gives **40 more friendship
  points**, once per villager, on top of what the game gives. Gifts don't count, because the game doesn't allow gifts in
  events.
- **Without a Midnight Heart,** the festival is as it is in the game.
- **How it is checked.** Only with events. The mod waits for the festival only on the 28th of summer, and checks twice
  a second at most until the heart is spent. After that, it only looks at the dialogues which open, and only until the
  end of the day.

## 12. The final scene

The story closes on the east side of the Beach, with the Old Mariner. In the game he is a ghost who sometimes visits
the Beach in the rain and sells the Mermaid's Pendant. In the mod, he is the ghost of the letters, and the scene is
where he says so.

- **The letter.** The morning after the first Moonlit Crown is given, letter 5 (*The Tide Has Turned*) arrives, once
  per save. It has no signature, and it asks you to go to the Beach today.
- **The scene.** After you read the letter, it plays the first time you enter the Beach, at any hour, in any weather
  and in any season, even if the bridge is broken. He stands where he does on rainy days, with his own sprite, and the
  music is the one of the festival of the lights. He says who he is, tells that he was a chocolatier who never gave the one chocolate he made to give, tells a little of
  the night the sea had other plans, and asks if the one who got the Crown smiled. You choose between three answers, one of them bittersweet, and he
  answers each one in a different way. All of them lead to the same end. The scene is the same for every villager.
- **The end of the scene.** He thanks you and fades away in the light, and you are taken to the west side of the
  bridge. The scene can be skipped from the game's menu, and it counts the same.
- **After the scene.** Note 11 reaches the book, and the achievement **New Tomorrow** is given ("Say what you've been
  saving for tomorrow."). It is a secret achievement, like the secret ones of the game: until the scene is seen, the Collections tab shows a pale star with "???", and it has no hat. The Old Mariner goes
  back to behaving as he does in the game, and the mod keeps working as before.
- **How it is checked.** Only with events. The mod waits for the scene from the first Crown given until the scene
  ends, looking at a flag ten times a second at most, and then stops.

## 13. What the mod keeps in the save

All in the save of the player (`modData`), under the key prefix `br93.MoonlitConfections/`. There are no settings
files.

| Key | What it holds |
|---|---|
| `Made/<item>` | How many times each chocolate was made |
| `Unlocked/<tier>` | The day Tier II, III or IV unlocked |
| `BookPendingDay`, `BookReceived` | The recipe book is on its way, or was received |
| `NotesSeen`, `NotesNotified` | The notes the player read, and the notes the player was told about |
| `TableBought` | The ready table was bought at the cart |
| `CrownReady` | The ingredients of the Moonlit Crown were once all in the backpack |
| `CrownGiven` | A Moonlit Crown was given to a villager |
| `FestivalYear`, `FestivalDay`, `FestivalMet` | The year the Midnight Heart was spent at the festival, the day the bonus is on, and the villagers who gave it |
| `EndingDone` | The final scene was seen |
| `HeartsGiven` | The villagers who got one of the two chocolates they love, at any time |
| `GhostToday/<area>` | What happened today to the gentle ghost of an area (waiting, collected or lost) |
| `Bind/<lane>/Key`, `Bind/<lane>/Pad` | The keys and pad buttons chosen in the minigame |

The letters read, and the recipes learned, are kept by the game itself (the mail received and the crafting recipes).

## 14. Planned

Not in the mod yet. They are approved or being thought out, and come one feature at a time.

- **Secret recipes.** Four, without notes in the book.
- **Settings.** A way to turn modules (such as the gifts) on and off.
