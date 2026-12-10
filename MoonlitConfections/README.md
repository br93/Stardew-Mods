# Moonlit Confections

A Stardew Valley mod about chocolate: a mysterious ghost notices your Sweet Gem Berries and invites you to turn
them into extraordinary chocolates. Inspired by the upcoming game Haunted Chocolatier, with its own names, art
and story.

This is an early version. You can already go from the first harvest to making the chocolates of Tier I, II and III;
the rest of the mod (Tier IV and the later steps) is planned feature by feature and doesn't exist yet.

## Status

Version 0.1.0 was built with the .NET 6 SDK and tested in game on Linux by the author (Stardew Valley 1.6.15,
SMAPI 4.5.2). See `TESTING.md` for what was covered and what wasn't (garden pot harvests, berries which must not send
the letter and memory use are still untested). This doesn't cover other systems or every setup.

Back up your saves before installing.

## How it goes

1. Harvest your first Sweet Gem Berry. The next morning, the ghost's invitation arrives.
2. Read it, and the next morning a second letter brings the recipe of the Spirit Roaster.
3. Craft the Spirit Roaster, put a Sweet Gem Berry in it and wait two days for Gem Cocoa.
4. The morning after the first Gem Cocoa reaches your backpack, a third letter tells you to seek the pig in the
   fez and spectacles (the Traveling Cart).
5. Buy the Chocolatier Table recipe (2,000g) or the ready table (6,000g) at the cart.
6. Use the table to make chocolates: Make plays the rhythm minigame, and Quick Craft is the fast way.

## Features

- **Three letters from the ghost.** All come on the same night-toned stationery, once each.
  - *A Sweet Invitation* arrives the morning after your first Sweet Gem Berry harvest after installing the mod.
    Only your own harvests count, on the farm or in other places where you can plant. Garden pots are meant to
    work too, but weren't tested. Buying or receiving a berry doesn't, nor does a harvest by Junimos or a berry you
    already had.
  - *A Question of Warmth* arrives the morning after you read the invitation (or the next morning, if you had
    already read it before updating the mod). It brings the Spirit Roaster recipe.
  - *A Proper Workshop* arrives the morning after the first Gem Cocoa reaches your backpack, once the second
    letter was read. It's short and mysterious, hints at what comes next and tells you to seek the pig in the fez
    and spectacles. It gives nothing.
- **Spirit Roaster.** An iron cauldron with a violet flame. Put in 1 Sweet Gem Berry and it makes 5 Gem Cocoa in
  two days. It works indoors and outdoors, takes one berry at a time and ignores anything else. The berry's
  quality doesn't matter. It's crafted from 10 Hardwood, 5 Iron Bar, 5 Coal and 1 Refined Quartz.
- **Gem Cocoa.** The base ingredient of the chocolates: an orange cocoa pod with a violet stripe, worth 500g and
  not edible. It's made in the Spirit Roaster.
- **Chocolatier Table.** A lilac stone pedestal with a chocolate bar carved on its front, where the chocolates are
  made. It can be placed indoors and outdoors, in any number.
  - **How to get it.** It's crafted from 5 Hardwood, 3 Gold Bar and 3 Gem Cocoa once you know the recipe, or bought
    ready at the Traveling Cart. Both are explained under the Traveling Cart below.
  - **Menu.** Using the table opens the chocolate menu: a grid of icons, one row for each tier, and for the
    selected chocolate its description and ingredients, and how many times you made it ("Made: N"). The effect is only
    in the recipe book. If the description and the ingredients don't fit above the buttons, they scroll (mouse wheel,
    arrows on the right, or the right stick of the gamepad). Ingredients
    show as what you carry over what is needed, in red when missing, and only the backpack counts (not chests). The
    four Tier I chocolates are listed under "Tier I", followed by "?" slots for the recipes of Tier II, Tier III and
    Tier IV, which aren't discovered yet. The two Tier II chocolates take the place of their "?" slots once Tier II
    unlocks (see Progression). It works with mouse, keyboard and gamepad.
  - **Make.** The Make button opens the rhythm minigame of the chocolate. When the song ends, the ingredients are
    taken from your backpack, the time of the tier passes (20 in-game minutes in Tier I and 40 in Tier II; the clock doesn't move during the song) and you get the
    chocolate with the quality and quantity the result earned (Iridium gives two). Each chocolate counts in "Made: N",
    so an Iridium result counts twice. Nothing is spent if you leave before the song starts. It refuses, and spends
    nothing, when something is missing or when the time would reach 2 a.m. The floating truffle shows over the
    table when you close the results.
  - **Practice.** The Practice button plays the same song with no cost and no reward, and works without the
    ingredients. The results say that no chocolate was made.
  - **Quick Craft.** The button of the menu makes one chocolate at a time. It takes the ingredients from your
    backpack and the time of the tier (20 in-game minutes in Tier I and 40 in Tier II), plays a reward sound and gives the chocolate (the game shows its usual "+1"
    item message). If your backpack is full, the chocolate drops at your feet. The table refuses, and spends
    nothing, when something is missing or when the time would reach 2 a.m. A floating chocolate truffle shows
    over the table for 8 seconds when a chocolate is done.
  - **Quality.** Quick Craft always gives one chocolate of normal quality, in every tier, and luck doesn't change
    that. Higher quality (Silver, Gold and Iridium) and two chocolates come only from the minigame.
  - **Progression.** Making chocolates unlocks the next tiers: Tier II needs 3 units of each Tier I recipe, Tier III
    needs 3 of each Tier II recipe and Tier IV needs 2 of each Tier III recipe. Both chocolates of an Iridium result
    and Quick Craft count. When Tier II or Tier III unlocks, its two recipes show in the table menu and in the recipe book in place
    of the "?" slots. The unlock of Tier IV is only kept in your save, with nothing shown on the screen,
    because its recipes don't exist yet. A tier can't unlock while the recipes of the tier below don't exist.
  - **Counters.** The count of each recipe is kept in your save, starts at zero and only counts chocolates made at
    the table.
- **Traveling Cart.** After you have read the third letter, the cart sells two things, at the top of its list: the
  Chocolatier Table recipe for 2,000g and the ready table for 6,000g. Each is a separate offer, sold once: the recipe
  stops showing when you know it, and the table when you buy it. They show on every visit until then.
- **Tier I chocolates.** Four chocolates made at the table. They are Artisan Goods, so the Artisan profession
  raises their price:
  - **Moonlit Bar** (1 Gem Cocoa, 2 Sugar): restores 120 energy and 54 health. Sells for 780g.
  - **Phantom Truffle** (1 Gem Cocoa, 1 milk of any kind): +1 speed for 5 minutes and 30 energy. Sells for 813g.
  - **Honey Wisp** (1 Gem Cocoa, 1 honey of any kind): +2 luck for 6 minutes and 30 energy. Sells for 780g.
  - **Midnight Heart** (1 Gem Cocoa, 1 Sugar, 1 Earth Crystal): can't be eaten, it's meant as a gift. Sells for 780g.

- **Tier II chocolates.** Two chocolates which show once Tier II unlocks. They need a Twilight Spark, which the gentle
  ghosts of the Mines leave. They are Artisan Goods too, and they take 40 in-game minutes to make:
  - **Autumn Ember** (2 Gem Cocoa, 1 Maple Syrup, 3 Hazelnut, 1 Twilight Spark): restores 200 energy and 90 health,
    and gives +3 defense for 7 minutes. Sells for 1600g.
  - **Dawn Mocha** (2 Gem Cocoa, 3 Coffee Bean, 1 Large Milk, 1 Twilight Spark): restores 50 energy and gives +2
    speed and +1 farming for 7 minutes. Sells for 1800g.
  - **Make and Practice.** They open the minigame of each one, with a third button, B (see Rhythm minigame). Make
    takes 40 in-game minutes, and Quick Craft too.

- **Tier III chocolates.** Two chocolates which show once Tier III unlocks. They need an Eclipse Essence, which the
  gentle ghosts of the Mines leave. They are Artisan Goods too, and they take 1 in-game hour to make:
  - **Starlit Praline** (3 Gem Cocoa, 1 Starfruit, 1 Truffle, 1 Diamond, 1 Eclipse Essence): restores 300 energy and
    135 health, and gives +2 luck for 10 minutes. Sells for 3200g.
  - **Ancient Reverie** (3 Gem Cocoa, 1 Ancient Fruit, 1 Large Goat Milk, 3 Void Essence, 1 Eclipse Essence):
    restores 100 energy and gives +1 mining and +1 foraging for 10 minutes. Sells for 3600g.
  - **Make and Practice.** They open the minigame of each one, with a fourth button, Y (see Rhythm minigame). Make
    takes 1 in-game hour, and Quick Craft too.

- **Tier IV: the three fillings and the Moonlit Crown.** They unlock after 2 of each Tier III
  recipe, and a fourth "?" slot is the assembly. Each filling takes 2 hours, and its song plays in 4 lanes (A, X, B and Y).
  - **Memory of Beginnings** (3 Gem Cocoa, 5 Salmonberry, 3 Wild Horseradish, 1 Egg, 1 Honey Wisp): restores 250
    energy and 112 health, and gives +3 luck and +2 foraging for 10 minutes. Sells for 5500g. Its 30 second song takes
    up the themes of Tier I.
  - **Heart of the Journey** (4 Gem Cocoa, 1 Wine, 1 Cheese, 1 Gold Bar, 1 Dawn Mocha): restores 500 energy and 225
    health, and gives +4 defense and +20 maximum energy for 10 minutes. Sells for 6500g. Its 35 second song takes up
    the themes of Tier II and Tier III.
  - **Crown of Mastery** (5 Gem Cocoa, 1 Prismatic Shard, 3 Iridium Bar, 1 Dragon Tooth, 1 Starlit Praline): restores
    375 energy and 168 health, and gives +1 farming, fishing, mining, foraging and luck for 10 minutes. Sells for
    8000g. Its 39 second song opens and closes with a new fanfare, and takes up a theme of each earlier tier between them.
  - **Moonlit Crown** (the assembly, the fourth slot of Tier IV): it shows in place of the "?" once you made the
    three fillings once each. It takes 5 Gem Cocoa, the three fillings and 2 Memory Embers, and
    the three fillings have to be Gold or Iridium quality (the Gold ones are used first).
    It takes 2 hours, has no Quick Craft, and its 40 second song (176 judgements, four lanes, faster than the others)
    opens soft and slow, like lights floating on the water, quotes the three fillings one after the other, grows into a new
    fast theme and ends on a fanfare. It is the only song with chords (two notes at the same moment) and long notes (see Judging). A score under 40% makes nothing: the Gem Cocoa and the 2 Memory Embers are lost, and only the
    three fillings come back. It always gives 1 crown, even with an Iridium result, and its quality
    is the one of the score. It can't be eaten: it is a gift, and sells for 12000g. Its Perfect window is the same as the other songs'.
  - **Protected ingredients.** On a failure, Honey Wisp, Dawn Mocha, Prismatic Shard, Dragon Tooth and Starlit Praline
    come back (see below). The notes 7 and 8 of the ghost come with the first filling and with the three of them.
  - **Rules.**
  - **Minigame only.** There is no Quick Craft for them: the button stays grey and says that this one only comes
    from the song.
  - **Failure.** A score below 40% makes nothing. The common ingredients are lost, the protected ones come back
    (Prismatic Shard, Dragon Tooth and the chocolates or fillings used as components), the time
    passes, and the results say "It crumbled. Nothing was made."
  - **Quality.** The Moonlit Crown assembly accepts only Gold or Iridium ingredients and components, shown as
    a gold star and an iridium star beside the name. Gold is used before Iridium. The three fillings accept any quality.

- **Moonlit Recipe Book.** A purple book with a golden crescent moon and a star, in the ghost's handwriting. It
  can't be sold in the shipping bin, trashed, eaten or given as a gift.
  - **How you get it.** The first time you make a chocolate at the table, a message tells you about a warm shiver
    and says a good night's sleep might help. The next morning, once nothing else is on the screen, the book is in
    your backpack and a message from the ghost says he left it by your pillow. If your backpack is full, it drops at
    your feet. It comes only once.
  - **Opening it.** Hold the book in the toolbar and press the action button, as you would to eat something. If you
    point at something the game uses with the same button (a chest, a machine, a door, the mailbox, a villager or an
    animal), the game does that and the book doesn't open: point at the ground or at nothing. You can also press the "Book"
    button in the top left corner of the Chocolatier Table menu, which closes the table and opens the book (it works
    without carrying the book item).
  - **Pages.** Tabs on top: Tier I, II, III, IV and Ghost's Notes. Each tier tab shows how many recipes you
    discovered ("Discovered: 4 of 4"), a row of icons, and for the selected recipe its name, what it sells for, its
    description, its ingredients with the amount each needs, and its effect. If they don't fit, they scroll (mouse wheel,
    arrows on the right, or the right stick of the gamepad). Recipes of tiers not unlocked yet show a
    "?". It works with mouse, keyboard and gamepad (the shoulder buttons
    change tab).
  - **Ghost's Notes.** The last tab has the ghost's notes, short thoughts in his own words, which he writes as you
    make progress. A small gold star shows on the tab when there is a new note you haven't read, and goes away when
    you open the tab (there's no popup and no sound). Ten notes show so far: the first when you get the book,
    the second when you have made all four Tier I chocolates, the third when you make your first Tier II chocolate,
    the fourth when you have made both, the fifth when you make your first Tier III chocolate, the sixth when you
    have made both, the seventh with your first Tier IV filling the eighth when you have made the three, the ninth when you have, together in the backpack, everything the Moonlit Crown needs (it is remembered, so spending it later doesn't take the note back) and the tenth when you make the Moonlit Crown. A dim "..." after the last note shows the book isn't
    finished, and a message in the corner (one of four lines, chosen at random, such as "The Moonlit Recipe Book feels a little heavier.") tells you when a new note is written (the first note comes with the book, which has its own
    message), and once every note of the mod is there (the ten: the last one is the note 10), it says "The pages end here." instead. If the notes don't fit, arrows and the mouse wheel move the page. Reached notes are kept in your save.

- **Hunt materials and the gentle ghost (in progress).** Three materials which the gentle ghosts of the Mines leave,
  for the chocolates of the higher tiers: Twilight Spark (a violet and gold four-pointed spark), Eclipse Essence (a
  dark moon over a golden sun) and Memory Ember (a rose and amber flame over coals). The names are provisional. They
  can only be kept and used in recipes: they have no price and can't be sold, trashed, shipped or given. The Tier II
  recipes use the Twilight Spark and the Tier III recipes use the Eclipse Essence. No recipe uses the Memory Ember yet.
  - **The gentle ghost.** A small round white-lilac ghost which floats in a place and never attacks. A message on
    the screen says that a gentle ghost is floating nearby. Pressing the action button on it, with the cursor over it
    and standing close (about 2 tiles), makes it bow, play a soft sound, leave 1 material in your backpack (or at
    your feet if it is full) and fade into sparkles. If you leave the place without touching it, it is gone.
  - **The material it leaves.** On a floor of the Mines: Twilight Spark on floors 1 to 39, Eclipse Essence on 40 to
    79 and Memory Ember on 80 to 119.
  - **When they start.** The gentle ghosts only come to the Mines after you have made your first chocolate at the
    table (with Make or Quick Craft). Before that, nothing changes in the Mines.
  - **One ghost a day in each area.** The Mines have three areas: floors 1 to 39, 40 to 79 and 80 to 119. Each
    day, each area you have already reached has one gentle ghost, on a floor of that area drawn for the day (any floor
    of the area). The floor is the same all day and is drawn from the day and your save. When you arrive on that
    floor, the ghost floats a few tiles from where you arrive, with the message on the screen. If you leave the floor
    without touching it, that ghost is lost until the next day. Once you touch it, it doesn't come back that day.
  - **Test commands.** `moonlit_ghost` makes a ghost appear in front of you, and `moonlit_ghost_floors` shows the
    floor of each area today and what happened to its ghost. The ghosts of the book text and the rest of the hunt
    aren't in the mod yet.

- **Rhythm minigame (in progress).** The four Tier I chocolates each have a 20 second song, a music box with an
  original melody: Moonlit Bar (a calm lullaby), Phantom Truffle (playful and a little spooky), Honey Wisp (sweet
  and floating) and Midnight Heart (slow and tender). The two Tier II chocolates have 25 second songs: Autumn Ember
  (warm, with lines falling like leaves) and Dawn Mocha (bright, climbing like a sunrise). The two Tier III
  chocolates have 30 second songs: Starlit Praline (sparkling, high arpeggios in a minor key) and Ancient Reverie
  (slow and low, like a bell far away in the night). The songs are played from the disk, so they don't use memory.
  The table's Make and Practice buttons open it, and `moonlit_minigame` opens it as practice (a test command).
  - **Change keys.** On the instructions screen, the "Change keys" button (or Tab, or Y on a gamepad) opens a
    screen with the lanes of the song. The instructions have two buttons, "Start" and "Change keys", which the D-pad and the mouse can select. Click a lane once, then press the key or the pad button to give it. For a
    mouse button, click a lane and then click, with the left or right button, in the box which shows up. If another
    lane already has that key or button, the two lanes swap. "Reset" goes back to the keys of the game. The choices
    are kept in each save, the notes and lane boxes show the pad button chosen for the lane, and the default is what the game has set (A: action, X: use tool, B: cancel, Y: menu).
  - **How it plays.** Notes come down two lanes in Tier I, "A" and "X", three in Tier II, "A", "X" and "B", and four in
    Tier III, "A", "X", "B" and "Y", and you press the button of a note when it reaches the line. "A" is the action button and "X" is the use tool button,
    as the game has them set (by default the X key and the C key or left click on a keyboard, and the A and X buttons
    on a gamepad). "B" is the cancel button of the game (the B button on a gamepad, and on a keyboard the key the
    game has set for cancel, which is V by default). Esc still doesn't leave during the song.
    "Y" is the open menu button of the game (the Y button on a gamepad, and on a keyboard the key the game has set
    for the menu, which is E by default); during the song it doesn't open the menu. The instructions and the lanes show
    both: the pad button and the keys of the keyboard.
  - **Judging.** A press within 0.075 seconds of a note is a Perfect (100%), within 0.15 seconds is a Good (70%), and
    a note nobody hit is a Miss (0%). A press with no note near it costs nothing. The score is the average.
    Only the Moonlit Crown song has two more kinds of note. A **chord** is two notes at the same moment in two lanes: press
    both, each is judged on its own. A **long note** has a tail and is one judgement: press it at any moment while it lasts (the
    timing of the press doesn't matter) and hold until the end for a Perfect, or let go before the end for a Good. It is a
    Miss only if you never press it. No note starts while a long note is held.
  - **Result.** Iridium and 2 chocolates only when every note is a Perfect (100%); 80% to less than 100% gives Gold; 65%
    to less than 80% gives Silver; less than that is Normal, and these give 1. For now the result is only shown, and
    the chocolate isn't given yet.
  - **Sounds.** Hitting a note makes a soft music box tick (a little softer for a Good, and a quiet thud for a Miss),
    so the song stays the main sound.
  - **Difficulty.** The songs get harder in the order of the recipes: Moonlit Bar has 35 notes, Phantom Truffle 45,
    Honey Wisp 52 and Midnight Heart, the last, 59. Every note of the chart is a note of the melody, and the lane follows the tune: a note higher than the one before goes to lane X, a lower one to lane A, and a repeated note switches lane. In Tier I no lane repeats more than 3 times in a row. In Tier II the lane follows the pitch of the note (the low notes go to A, the middle ones to X and the high ones to B), and no lane repeats more than 2 times in a row. Autumn Ember has 58 notes and Dawn Mocha 76. In Tier III the notes are shared out by pitch in four equal parts, the lowest to A and the highest to Y, and no lane repeats more than 2 times in a row. Starlit Praline has 100 notes and Ancient Reverie 86.
  - **Background music.** While the minigame is open, the music of the place is silenced, so the song is the only
    music. It comes back when the minigame closes.
  - **No pause.** After the start there is a 3 second countdown and the music begins. Once it plays there is no pause
    and no way out.

- **Gifts.** The Moonlit Crown and the Midnight Heart are loved by every villager the game lets you give gifts to (the
  ones with gift tastes, the spouse included; the children and Marlon don't take gifts). The Crown has its own reaction:
  the villager says one of two lines (chosen at random, on birthdays too), and the friendship is the game's own for a
  loved gift, the same as any other loved gift (on birthdays too). The mod remembers that a Crown was given, for the
  final event. The Midnight Heart gets the normal reaction and the normal friendship of a loved gift. The tastes
  of the other chocolates, and the lines for them, come next.

Not in the mod yet: the letter and friendship bonus of the Dance of the Moonlight Jellies, the tastes of the other
chocolates, secret recipes and the final event.

### Planned: the Dance of the Moonlight Jellies

This is a plan, not a feature yet. It is approved and waiting its turn in the list of features.

- **A letter.** On the morning of the 28th of summer, once per save and only if you already have the recipe book, a
  letter from the ghost arrives in the mailbox. It asks you to bring a Midnight Heart to the lights on the beach, and
  not to keep it for later.
- **A Midnight Heart spent.** When you enter the festival (the Dance of the Moonlight Jellies, from 10 pm on the
  beach) with a Midnight Heart in your backpack, of any quality, one is spent and a message says: "You spent a
  Midnight Heart. Tonight, every conversation brings you closer." Without a Midnight Heart, the festival stays as it
  is in the game.
- **More friendship.** During that festival, each villager you talk to gives 40 more friendship points, once per
  villager, on top of what the game gives. It counts even if you had already talked to that villager earlier that day.
  Gifts are not part of it, because the game doesn't allow gifts at festivals. The bonus only works during the
  festival, not in the rest of the 28th.
- **Testing.** A console command, `moonlit_festival`, will put the letter in the mailbox and turn the bonus on
  anywhere, to test without waiting for the day.

### Planned: the final event

This is a plan, not a feature yet, and it will be built last. After you give the Moonlit Crown to a villager of your
choice, the next morning you wake up to a scene on the east side of the Beach. There the ghost is revealed to be the
Old Mariner, the ghost who sometimes visits the Beach in the rain. He tells you who he is and closes his story. The
scene is the same for every villager, and afterwards the Old Mariner goes back to behaving as he normally does in the
game.

### Test commands

The mod has console commands for testing, to run in the SMAPI console with a save loaded. They stay in the mod, in the
final versions too, because they will help to test future updates. The commands from the game and SMAPI used in tests
(`player_add`, `world_setseason`, `debug ...`) are listed in `TESTING.md`.

#### Stage commands: take the save to the end of a stage

Each command takes the save to the **end** of a stage, with all the stages before it, and **clears everything after
it**, so a stage can be repeated and always gives the same save. They only change what the mod itself does at that
point: flags, letters, recipes learned, the recipe book and the counters of the chocolates. They never change the
season, the day, the time, money, the ingredients in the backpack or the gentle ghosts of the day. The letters of
stages 1, 2 and 4 arrive the next morning, so sleep to see them.

| Command | Stage | Action it simulates | What it does to the save | What you see in the game |
|---|---|---|---|---|
| `moonlit_stage_clean` | 0. Clean save | Starting a new game with the mod just installed, before doing anything it asks | Removes every letter of the mod (read, in the mailbox or coming tomorrow), the Spirit Roaster and Chocolatier Table recipes, the "table bought" mark, the recipe book (also from the backpack), the counters of every chocolate, the unlocked tiers, the notes told and seen, and the Moonlit Crown marks | Nothing of the mod is left in the save |
| `moonlit_stage_first_harvest` | 1. First harvest | Harvesting your first Sweet Gem Berry from a crop you planted | Letter 1 (the invitation) is scheduled for tomorrow | After you sleep, the invitation is in the mailbox, unread |
| `moonlit_stage_letter1_read` | 2. Letter 1 read | Opening and reading the invitation (A Sweet Invitation) | The invitation counts as read, and letter 2 is scheduled for tomorrow | After you sleep, the second letter is in the mailbox, unread |
| `moonlit_stage_letter2_read` | 3. Letter 2 read | Opening the second letter (A Question of Warmth), reading it and closing it, which teaches the Spirit Roaster recipe | The second letter counts as read, and the Spirit Roaster recipe is learned | The Spirit Roaster is in the crafting list |
| `moonlit_stage_first_cocoa` | 4. First Gem Cocoa | Making the first Gem Cocoa in the Spirit Roaster and taking it to the backpack | Letter 3 is scheduled for tomorrow | After you sleep, the third letter is in the mailbox, unread |
| `moonlit_stage_letter3_read` | 5. Letter 3 read | Opening and reading the third letter (A Proper Workshop) | The third letter counts as read | The Traveling Cart offers the table recipe and the ready table |
| `moonlit_stage_table_bought` | 6. Table bought | Buying the Chocolatier Table recipe (or the ready table) at the Traveling Cart | The Chocolatier Table recipe is learned and the "table bought" mark is set | The table is in the crafting list, and the cart no longer offers the table |
| `moonlit_stage_tier1_done` | 7. Tier I made | Making each of the four Tier I chocolates 3 times at the table, which unlocks Tier II, and waking up the next morning with the recipe book | The four Tier I chocolates are counted 3 times each, Tier II is unlocked, and the recipe book is received (and put in the backpack) | The book has notes 1 and 2, with a star on each, and the table menu shows the Tier II chocolates |
| `moonlit_stage_tier2_done` | 8. Tier II made | Making each of the two Tier II chocolates 3 times at the table, which unlocks Tier III | The two Tier II chocolates are counted 3 times each, and Tier III is unlocked | The table menu shows the Tier III chocolates, and the book has notes 1 to 4 |
| `moonlit_stage_tier3_done` | 9. Tier III made | Making each of the two Tier III chocolates 2 times at the table, which unlocks Tier IV | The two Tier III chocolates are counted 2 times each, and Tier IV is unlocked | The table menu shows the Tier IV fillings, and the book has notes 1 to 6 |
| `moonlit_stage_fillings_done` | 10. Tier IV fillings made | Making each of the three Tier IV fillings once, in the minigame | The three fillings are counted once each | The table menu shows the Moonlit Crown recipe, and the book has notes 1 to 8 |
| `moonlit_stage_crown_made` | 11. Moonlit Crown made | Making the Moonlit Crown in the minigame | The Moonlit Crown is counted once, and the "ingredients together" mark is set | The Crown shows as made, and the book has notes 1 to 10, ending with "The pages end here." |
| `moonlit_stage_crown_gifted` | 12. Crown given as a gift | Giving the Moonlit Crown to a villager | The mark "the Crown was given to a villager" is set | `moonlit_status` shows it as given |

From stage 7 on, the notes reached count as already told (no message in the corner) and none as seen (a star on each).
The recipe book is the only item a stage gives, because it is the only one the game gives by itself at that point; the
Spirit Roaster and the table still come from crafting or the cart (use `moonlit_give_roaster` and `moonlit_give_table` to skip it).

#### Note commands: take the save to the moment a note is reached

Each command takes the save to the moment one note of the Ghost's Notes is reached: the table is bought, the recipe
book is received (and put in the backpack), and only what that note needs is made. Everything after it is cleared. The
notes before it count as told and seen, so the new note has a star, and **the message of a new note shows in the corner
in a few seconds**. They change the same things as the stage commands, and nothing else.

| Command | Note | Action it simulates | What it does to the save |
|---|---|---|---|
| `moonlit_note1_book_received` | 1 | Waking up the morning after the first chocolate, when the recipe book arrives | The book is received, and no chocolate is made. No message in the corner: the first note comes with the book |
| `moonlit_note2_tier1_made` | 2 | Making the fourth different Tier I chocolate for the first time | The four Tier I chocolates are counted once each |
| `moonlit_note3_first_tier2` | 3 | Making the first Tier II chocolate, after making 3 of each Tier I to unlock Tier II | The four Tier I are counted 3 times each, Tier II is unlocked, and the first Tier II is counted once |
| `moonlit_note4_tier2_made` | 4 | Making the second different Tier II chocolate for the first time | The two Tier II are counted once each |
| `moonlit_note5_first_tier3` | 5 | Making the first Tier III chocolate, after making 3 of each Tier II to unlock Tier III | The two Tier II are counted 3 times each, Tier III is unlocked, and the first Tier III is counted once |
| `moonlit_note6_tier3_made` | 6 | Making the second different Tier III chocolate for the first time | The two Tier III are counted once each |
| `moonlit_note7_first_filling` | 7 | Making the first Tier IV filling, after making 2 of each Tier III to unlock Tier IV | The two Tier III are counted 2 times each, Tier IV is unlocked, and the first filling is counted once |
| `moonlit_note8_fillings_made` | 8 | Making the third different Tier IV filling for the first time | The three fillings are counted once each |
| `moonlit_note9_crown_ingredients` | 9 | Gathering in the backpack everything the Moonlit Crown asks for (the three Gold fillings, 5 Gem Cocoa and 2 Memory Embers) | The "ingredients together" mark of the Moonlit Crown is set |
| `moonlit_note10_crown_made` | 10 | Making the Moonlit Crown in the minigame | The Moonlit Crown is counted once |

#### Status

| Command | What it does |
|---|---|
| `moonlit_status` | Shows in the console the stage the save is in (the last one whose end was reached), the list of the 13 stages with a mark on the current one, where each letter is (read, in the mailbox, coming tomorrow or not yet), the recipes learned, the state of the book, how many times each of the 12 chocolates was made, the notes reached, told and seen, the state of the Moonlit Crown (ingredients together, made, given as a gift) and, for Tier II, III and IV, whether it is unlocked and how many units of each recipe of the tier below are made, out of the units needed. It changes nothing, except that it sets the "ingredients together" mark of the Crown if everything it needs is in the backpack, as the game does |

#### Items

They add the items to the backpack (or drop them at your feet if it is full) and print in the console what was added.

| Command | What it adds |
|---|---|
| `moonlit_give_tier1` | Every ingredient to make each Tier I recipe once (the Gem Cocoa included) |
| `moonlit_give_tier2` | The same for Tier II: the Gem Cocoa, the hunt materials (Twilight Spark) and the other ingredients |
| `moonlit_give_tier3` | The same for Tier III, with the Eclipse Essence |
| `moonlit_give_tier4` | The same for the three Tier IV fillings, with the chocolates of the tiers below they use as components. It does not include the Moonlit Crown |
| `moonlit_give_crown` | Every ingredient of the Moonlit Crown: 5 Gem Cocoa, the three fillings in Gold quality, and 2 Memory Embers |
| `moonlit_give_roaster` | A Spirit Roaster, ready to place (without the crafting recipe or its materials) |
| `moonlit_give_table` | A Chocolatier Table, ready to place (without the crafting recipe or its materials) |

#### Other tools

| Command | What it does |
|---|---|
| `moonlit_minigame <song>` | Opens the rhythm minigame of a song, without the table, as practice (no cost and no reward). At the end the console shows the Perfect, Good and Miss counts, the score, the quality and the quantity. Songs: `moonlit-bar`, `phantom-truffle`, `honey-wisp`, `midnight-heart`, `autumn-ember`, `dawn-mocha`, `starlit-praline`, `ancient-reverie`, `memory-of-beginnings`, `heart-of-the-journey`, `crown-of-mastery` and `moonlit-crown`. With a wrong name, it lists the valid ones |
| `moonlit_ghost [material]` | Makes a gentle ghost appear two tiles in front of you. The material it leaves can be `twilight`, `eclipse` or `memory`. Without it, the material is the one of the Mines floor you are on (Twilight Spark outside the Mines) |
| `moonlit_ghost_floors [reset]` | Shows the Mines floor of the gentle ghost of each of the three areas today, whether you reached the area and whether the ghost is waiting, collected or lost. With `reset`, today's ghosts wait again |
| `moonlit_shop` | Opens the Traveling Cart shop wherever you are, with the list the cart shows |

## Requirements

To play:

- Stardew Valley 1.6 on Linux.
- [SMAPI](https://smapi.io) 4.0.0 or later, as set in `manifest.json`.

To build:

- The game and SMAPI installed.
- The **.NET 6 SDK**. If `build.sh` doesn't find it, it asks before downloading and installing it (see below). That
  needs `curl` or `wget`. Microsoft no longer supports .NET 6; it's used because the project targets it.
- Internet access for the first build (and to install .NET, if needed), to download the
  [build package](https://smapi.io/package) (`Pathoschild.Stardew.ModBuildConfig` 4.4.0) from NuGet.

Content Patcher isn't required.

## Build and install

In this folder, in a terminal:

```sh
bash build.sh
```

The script asks before each important action. Answer `y` or `n`; pressing Enter repeats the question. There's no
option to answer yes automatically, and it doesn't run without a terminal. Ctrl+C or Ctrl+D stops it.

1. **Game folder.** It looks for the game by itself (usual Steam and GOG folders and extra Steam libraries; if it
   isn't there, it searches your home folder, `/mnt`, `/media` and `/run/media`). It doesn't ask before searching,
   but says what it's doing. It asks you to confirm the folder it found. If you say no, or nothing is found, it
   asks which folder to use: choose a listed one, type a path, or `q` to cancel.
2. **.NET.** If there's no .NET 6 SDK, one question covers downloading and installing it. It uses Microsoft's
   [dotnet-install script](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-install-script) over HTTPS
   (its signature isn't checked), installs into `~/.dotnet` for your user only, and doesn't use `sudo` or edit
   your shell profile. It doesn't install system libraries which .NET may need. If you have a newer SDK, you
   choose: install 6, try the newer one (untested), or cancel. If .NET 6 is already in `~/.dotnet`, it's used.
3. **Compile.** One question covers compiling and writing `build.log` (replacing the old one). Compiling
   downloads missing NuGet packages and creates `bin` and `obj`. Nothing goes into `Mods` yet.
4. **Install.** It asks before building again and copying the mod into `Mods`.
5. **Existing mod.** If `Mods/MoonlitConfections` already exists, it asks once more before overwriting. No backup
   is made.

The script also turns off .NET usage data (`DOTNET_CLI_TELEMETRY_OPTOUT=1`) for the commands it runs.

| Command | What it does |
|---|---|
| `bash build.sh --check` | Only builds. Nothing is copied to `Mods`. |
| `bash build.sh --game-path "/path/to/game"` | Optional: suggests this folder (still asks to confirm it). |
| `bash build.sh --no-dotnet-install` | Never offers to download or install .NET. |
| `bash build.sh --help` | Shows the options. |

Detection through extra Steam libraries is untested. To remove an SDK installed by the script, delete
the files it added in `~/.dotnet` (delete the whole folder only if you don't use it for anything else).

With the .NET 6 SDK, the build shows warning `CS9057`: the analyzer in the build package needs a newer compiler,
so its extra code checks aren't expected to run. The mod built and loaded with this warning.

If the build fails, the full output is in `build.log`. It may contain paths with your user name, so review it
before sharing it.

After installing, start the game through SMAPI, check the SMAPI log for errors, and follow `TESTING.md`.

## Configuration

There are no settings yet.

## Uninstall

Remove the `MoonlitConfections` folder from `Mods`. Keep a backup of the save from before you installed the mod.

## Known limitations

- Harvests by Junimos don't unlock the letter, because the mod only uses SMAPI events.
- Tested single-player only. Multiplayer and split-screen are untested.
- Windows, macOS, Steam Deck and Android are untested. `build.sh` is meant for Linux.
- All in-game text is in English.
- Memory use is a goal of the project (the mod must run on a computer with 1 GB of RAM in total), but it hasn't
  been measured yet.

## Credits

- Author: br93.
- The letter stationery was drawn by a script for this mod, without game files or third-party assets.
- The songs are original: a script wrote the melodies and played them with a synthesized music box.
- Stardew Valley is by ConcernedApe. Built for SMAPI, with its build package, by Pathoschild.
