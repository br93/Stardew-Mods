# Testing

## Results (version 0.1.0)

Reported by the author on Linux (.NET 6 SDK, Stardew Valley 1.6.15, SMAPI 4.5.2). Results were reported by test
group, so not every row in the tables below was confirmed one by one. The tables remain the checklist for
retesting after changes.

| Area | Result |
|---|---|
| Build, install and loading in SMAPI | Passed (with warning `CS9057`) |
| Harp delivery, Joja letter (new and existing save, full inventory) | Passed; one letter only (an unread one stays in the mailbox) |
| Book reading, Harp Mender power, message, no XP, reload and save switching | Passed |
| Extra copy of the book | Passed |
| Repair, playing, animation with harp, music, stopping | Passed |
| Three songs, interruptions, cases where the harp must not play | Passed |
| Harp protection: trash, shipping bin, gifting, selling, dropping, mine defeat, chest | Passed |
| Bookseller stock and price, including a real visit | Passed |
| Abigail's event: blocked and allowed cases, and extra cases | Passed |
| Appearance, keyboard and controller | Passed |
| Other mods which edit Abigail's event | Passed (mod names and versions not recorded) |

Use a **new save or a copy of a save**. Never test on your only copy.

## Delivery and letter

| Step | Expected result |
|---|---|
| Start a new game with the mod | The Broken Harp is in the inventory and the Joja letter is in the mailbox on the first day. |
| Check the letter | Line breaks, player name and the title "Joja Apology" display correctly. |
| Load a copy of an existing save | The harp and the letter are delivered once. |
| Sleep, then quit and reload | No second harp or letter. |
| Load a save with a full inventory, then free a slot | A message appears in the SMAPI console only; the harp arrives after a slot is free. |

## Harp protection

To get the Repaired Harp without repairing the broken one, use the SMAPI console command
`player_add (O)br93.StringsOfTheValley_RepairedHarp`.

Repeat every step with **both** harps.

| Step | Expected result |
|---|---|
| Drag the harp to the trash can | Not allowed. |
| Put it in the shipping bin, including with the inventory shortcut | Not allowed. |
| Offer it to an NPC | Not accepted as a gift. |
| Try to sell it at several shops (e.g. Pierre, Willy, Clint, Marnie, Robin, the Adventurer's Guild, the Bookseller) | No shop buys it. |
| Drag it outside the inventory menu to drop it | It can't be dropped, or can be picked up again. |
| Store it in a chest, sleep, reload, and take it out | It's still there, and no new harp is delivered. |
| Pass out or die in the mines | The harp isn't lost. |

Record which shops or actions allow losing the harp. The mod doesn't replace a lost harp.

## Harp book and Harp Mender power

The book is set up like a vanilla power book, so the **game** reads it. The mod only blocks extra copies and shows
its message.

To get the book without waiting for the Bookseller, use the SMAPI console command
`player_add (O)br93.StringsOfTheValley_Book_HarpMender`.
Test the shop too: visit the Bookseller on the days the in-game calendar shows him.

Before the first reading, **write down the level and XP of every skill** (or compare with a copy of the save).

### First reading

| Step | Expected result |
|---|---|
| Open the Powers tab before reading | Harp Mender is shown as locked. |
| Visit the Bookseller before reading | The Art of Harp Mending is listed, with a stock of 1 and the correct icon and text. |
| Check the price with a normal save and with a reduced profit margin | Exactly 5,000g in both. |
| If you have the Bookseller's discounted or premium stock tiers, check again | Still exactly 5,000g. |
| Buy it but don't read it, then come back on the next visit | It's sold again. |
| Hold the book and use it like any vanilla book (right-click on PC) | The game reads it and one copy is used up. |
| Compare the animation and sound with a vanilla Bookseller power book | The same. |
| **Check for a duplicate message** | "You learned how to mend a harp!" appears once. Record every other message or dialogue the game shows, with its exact text. A second "learned" style message is a problem to report. |
| **Check XP on the first reading** | No skill gains XP. Record any gain, with the skill and amount. |
| Open the Powers tab again | Harp Mender is unlocked, with the correct icon, name and description. |
| Reopen the shop, then check on a later visit | The book is no longer listed. |
| Sleep, quit and reload | The power is still unlocked, the book isn't sold, and **no** "learned" message appears. |
| Return to the title, then load a save which hasn't read the book | No message on load. Reading the book there shows it once. |

### Extra copy (after learning)

Add a second copy with the console command. After **each** row, check the copy is still in the inventory,
no XP was gained, and no message or animation appeared. Test with the book in different toolbar slots.

| Input | Expected result |
|---|---|
| Mouse: right-click on the ground, on a chest, on a door and on an NPC | Nothing happens. Other interactions are blocked too (known behaviour). |
| Mouse: click and hold the right button; click repeatedly | Nothing happens. |
| Keyboard: every key bound to the action button, tapped and held | Nothing happens. |
| Keyboard: every other key bound in the options, especially "use tool" | The copy isn't read. |
| Mouse: left-click, tapped and held | The copy isn't read. |
| Controller: A, tapped and held | Nothing happens. |
| Controller: X and every other button | The copy isn't read. |
| Select another item, then right-click a chest | The chest opens normally. |
| After sleeping and reloading, repeat the right-click | Nothing happens. |

If any input reads or uses up the extra copy, report the input: the protection only covers the action button.

### Fallback: the game doesn't recognise the book

Signs include: nothing happens when using it; it's eaten like food; it's used up but Harp Mender stays locked
and the book is still sold; the game shows an error; or the reading gives unwanted XP or messages.

1. Stop testing on that save, and don't keep the result by sleeping.
2. Save the SMAPI log, and write down the input used and what happened (item count, XP, messages, Powers tab,
   shop).
3. Report it before changing the code. A possible cause is that the game records another stat, or treats vanilla
   book IDs (which start with `Book_`) differently.
4. Possible fallback, which needs approval first: go back to the mod's own reading. On the action button,
   suppress the press, increment the stat named after the book's item ID, use up one copy and show the message.
   This keeps the shop and power conditions, but doesn't give the vanilla animation or interaction.
   It wouldn't help if the problem is in the power or shop data.

Check the SMAPI log for errors when the game loads `Data/Objects`, `Data/Shops` and `Data/Powers`.

## Playing the harp

Select the harp in the toolbar and press the **use tool** button (left-click on PC).
Test the volume with the music slider and the sound slider at different levels.

| Step | Expected result |
|---|---|
| Use the Broken Harp without the power | "The harp is broken. You don't know how to fix it yet." Nothing else happens. |
| Learn the power, then use the Broken Harp once | It becomes the Repaired Harp in the same slot, "You carefully repaired the harp." appears, and it starts playing. |
| Watch the start | The farmer faces down and can't move; "dwop" plays with frame 98 for about half a second. |
| Watch the rest | The song starts and the farmer loops frames 99, 98, 98, 99, 100, 100. **Record whether a harp is visible** and take a screenshot. |
| Compare with Abigail's 4-heart event (on a save copy) | Same pose and rhythm. |
| Check different clothes, hats, hair and both farmer genders | No visual glitches. |
| Check the background music | It's silent during the song, and only the harp song plays. Test also outdoors during rain and at night. |
| Let each song finish | It plays once (listen for odd sounds at the start or a sharp cut at the end), then movement, pose, facing direction and previous music come back right away. |
| Play at least 10 times | All three songs appear, and the same one never plays twice in a row (the memory resets when the game is restarted). |
| Left-click during the intro, and during the song | It stops right away, everything is restored, and no sound starts later. |
| Click rapidly many times | No overlapping songs, stuck pose or stuck movement. |
| Click a toolbar slot or on-screen button | The click isn't captured; choosing another item stops the song. |
| Change items with number keys, mouse wheel or controller shoulder buttons | It stops and everything is restored. |
| Open the game menu, inventory or map | It stops and everything is restored after closing. |
| Right-click an NPC, chest or door | Note what happens; if a menu, dialogue or new location appears, it stops. |
| Console-warp away while playing | It stops, and the new place has correct music and facing direction. |
| Trigger an event while playing | It stops without breaking the event or its music. |
| Take damage from a monster | It stops. |
| Reach 2:00 am while playing | It stops; passing out and the next day work normally. |
| Return to the title while playing, if possible | No harp song or silence is left on the title screen. |
| Switch to another window and back | The song and animation don't get stuck or cut off early. |
| Try while riding, swimming, sitting or using a tool | The harp doesn't start. |
| Repeat with keyboard (use tool key) and controller (normally X) | Same behaviour. |

If movement stays locked, sleep isn't possible: close the game without saving, and report it with the SMAPI log.

## Abigail's 4-heart event (duet)

The event should now need the Repaired Harp **in the inventory**, besides its usual conditions: Abigail at
1,000 friendship points (4 hearts) or more, a rainy day, 12:00pm to 7:00pm, not in winter, and entering the
mountain area. Use **copies of a save** from before the event was seen, and restore the copy between rows.

Don't force the event with a console or debug command: that may skip the preconditions being tested.
Meet all the other conditions in every row.

| Setup | Expected result |
|---|---|
| No harp at all | The event doesn't play. |
| Only the Broken Harp in the inventory | The event doesn't play. |
| Repaired Harp in the inventory, but not selected (try a slot outside the toolbar too) | The event plays. |
| Repaired Harp selected | The event plays normally. |
| Repaired Harp only in a chest (including a chest on the mountain or farm) | The event doesn't play. |
| Repaired Harp only in another container, or dropped (if possible) | The event doesn't play. |
| After one of the blocked rows, take the harp, leave the mountain and enter again within the time window | The event plays, without restarting the game. |
| Remove the harp again before entering | The event doesn't play. |
| Meet the harp requirement, but not one other condition (hearts, rain, time, season) | The event doesn't play. |
| A save which already saw the event, with and without the harp | It doesn't play again, and nothing else changes. |
| Without the mod's harp, wait several days, then meet all conditions | It can still be unlocked later. |
| Play in another game language | Same results (the mod's own text stays in English). |
| Change the language during a session, then repeat a blocked and an allowed row | Same results. |
| With other mods which edit Abigail's events or `Data/Events/Mountain` | Their script is kept, and the harp is still required. |

### During and after the event

| Step | Expected result |
|---|---|
| Watch the farmer's harp part | The script runs as usual: "dwop", frame 98, then the looping animation during the duet. |
| Time the duet and watch the repeating animation | Same length and rhythm as without the mod; the loop continues while the camera pans and ends with the event. |
| After the event | The farmer isn't stuck in the harp pose, can move, and the normal music returns. |
| Check the inventory | The Repaired Harp is still there, in the same slot. |
| Use the Repaired Harp right after the event, then stop it | The mod's own animation starts, loops, stops and restores everything normally. |
| Skip the event | Same checks as after watching it. |
| Check the SMAPI log (trace messages) | "Added the Repaired Harp requirement" appears and there's no warning about event 2. |

`patch export Data/Events/Mountain` (Content Patcher) can be used to check that the event 2 key
ends with `GameStateQuery PLAYER_HAS_ITEM Current (O)br93.StringsOfTheValley_RepairedHarp`.

## Installed files

Build with `bash build.sh` and answer its questions; after installing, it checks them. There should be no
`preview` folder.

After the first build, check that the installed mod folder contains `manifest.json`, the DLL,
`i18n/default.json`, `assets/items.png` and the three files in `assets/audio`.
