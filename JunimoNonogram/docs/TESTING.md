# Testing Junimo Nonogram

This guide is organized by step. A step gets its tests when its code is written.

| What | Result |
|---|---|
| Build | Passed |
| Memory use on the 1 GB device | Not measured |

## Step 1: repository preparation

Nothing to test: it has only the base files of the mod, `build.sh` and the docs.

## Step 2: Junimo Kart is replaced with a test screen

Result: all tests passed.

There is no nonogram yet. This step only checks that the mod takes the place of Junimo Kart. The test screen is a dark
screen with the title, the mode and a line which says to press Esc.

Console commands are typed in the SMAPI console (the window that opens with the game), with a save loaded. The
commands below are from the wiki page "Modding:Console commands", except `nonogram_open`, which is the mod's own.

**Back up the save before testing:** the wiki warns that console commands can change or corrupt a save.

| Command | What it does |
|---|---|
| `nonogram_open progress` | The mod's own: opens the test screen in Progress Mode, without Junimo Kart |
| `nonogram_open free` | The mod's own: opens the test screen in Free Play, without Junimo Kart |
| `debug minegame` | The game's: starts Junimo Kart in Progress Mode. The mod should replace it at once |
| `debug minegame infinite` | The game's: starts Junimo Kart in Endless Mode. The mod should replace it at once |
| `debug skullkey` | The game's: adds the Skull Key to your wallet (use it only for testing) |
| `debug warp Saloon` | The game's: takes you to the Stardrop Saloon. The wiki syntax is `debug warp <locationName> [X] [Y]`. NOT VERIFIED: that the name is exactly `Saloon` and what happens without X and Y |
| `debug time 1400` | The game's: sets the time to 2:00 pm, because the Saloon opens at 12:00 pm |

### Preparation (once)

1. Back up the save, load it, and open the SMAPI console.
2. Build and copy the mod (see `docs/BUILD.md`), then start the game with SMAPI.
3. Load the save. **Do not run `debug skullkey` yet** (test 6 needs a save without the key; if the save already has
   the key, skip test 6).

### The tests

Do them in this order and tell me the number of each one and what happened.

| # | What to do | What should happen |
|---|---|---|
| 1 | Start the game with the mod installed and read the SMAPI console | No red error line from `br93.JunimoNonogram`. A yellow warning about `gameMode` is allowed, tell me if it shows |
| 2 | Run `nonogram_open progress` | The test screen opens and says "Progress Mode". Press Esc: the game goes back to normal with no sound or music left over |
| 3 | Run `nonogram_open free` | The same, and it says "Free Play" |
| 4 | Run `debug minegame` | The Junimo Kart screen doesn't show, or shows only for a moment, and the test screen opens in "Progress Mode". The log says "Junimo Kart was replaced with the nonogram (kart mode 3)". Press Esc to leave |
| 5 | Run `debug minegame infinite` | The test screen opens in "Free Play", and the log says kart mode 2. Press Esc to leave |
| 6 | Without the Skull Key: run `debug time 1400`, then `debug warp Saloon`, walk to the right room with the two arcade machines (Junimo Kart is the one which needs the Skull Key; the other is Journey of the Prairie King) and use the Junimo Kart machine | The game's own message that the machine is inactive. The mod doesn't change it |
| 7 | Run `debug skullkey`, then use the Junimo Kart machine (same place as test 6) and choose Progress Mode | The question box has the title "Junimo Nonogram" (with the same stars as before), and the options "Progress Mode", "Endless Mode" and "Exit" are unchanged. After Progress Mode, the test screen opens in "Progress Mode". Press Esc to leave. Use the machine again and choose Endless Mode: it opens in "Free Play" |
| 8 | Note the time on the in-game clock, run `nonogram_open progress`, wait about 20 seconds with the screen open, then press Esc | The clock shows the same time as before: game time was paused while the screen was open |
| 9 | Connect a gamepad, open the test screen (test 2) and press B | The screen closes and the game goes back to normal |
| 10 | In the same room, use the Journey of the Prairie King machine (the other machine in the same room) | The game works as always. The mod doesn't touch it |

The tests that matter most are 1, 4, 5 and 7: they show whether the replacement works. Tests 6, 8, 9 and 10 only check
that nothing else broke.

### Not verified before writing the code

A build error or a log line may show these:

- The members of the minigame interface in version 1.6.15 (`forceQuit`, `minigameId`, `receiveEventPoke` and the rest).
  If the build says that a member is missing or has another type, send the error.
- The title of the machine's question box: that it is the key `Saloon_Arcade_Minecart_Menu` of `Strings/Locations` and that its
  text has "Junimo Kart" (the key comes from a decompiled copy of unknown version). If not, the log warns and the title
  stays "Junimo Kart".
- The Harmony patch: that `MineCart.tick` exists with this name, takes a `GameTime` and returns `bool`. If not, the SMAPI
  log shows an error on load (or the patch is skipped) and the kart opens as always.
- That the game ends a minigame, and calls `unload`, when `tick` returns true.
- The name of the field with the mode of Junimo Kart (`gameMode`). If it isn't found, the log warns and the mode shows
  as "Unknown mode".
- Whether Junimo Kart starts any music or sound when it opens, which would stay on after the replacement.
- Whether `Game1.fadeToBlackRect`, `Game1.smallFont` and `Game1.options.menuButton` exist with these names.

## Step 3: nonogram logic

Result: all tests passed (23 passed, 0 failed). Solving the 25 x 25 frame took 0.06 ms.

There is still no screen for the nonogram. This step only checks the logic: the clues taken from a drawing, the solver
which says whether a puzzle can be finished without guessing, and the check of the player's marks. The mod's own
command `nonogram_test` runs all the checks on plain test shapes (a cross, a frame and others, not game art) and writes
each result to the SMAPI log. Nothing here changes how the game plays.

### Preparation (once)

1. Build and copy the mod (see `docs/BUILD.md`) and start the game with SMAPI.
2. You don't need a save: the command works from the title screen too.

### The tests

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error |
| 2 | Type `nonogram_test` in the SMAPI console | The log shows 23 lines starting with `[PASS]` and then "Nonogram logic: 23 passed, 0 failed." No line starts with `[FAIL]` |
| 3 | Look at the line "Solving the 25 x 25 frame took ... ms" | It shows a time. Tell me the number (it should be a few milliseconds at most; I don't know the speed of the 1 GB device, so this number is for you to compare) |
| 4 | Type `nonogram_test` a second time | The same 23 passed again, with no error: running it twice doesn't break anything |

If a line starts with `[FAIL]`, send me that line and the ones around it.

### Not verified before writing the code

- Nothing left. The code was built and tested by the author, and the line-solver algorithm was also checked with an
  equal copy written in Python.

## Step 4: interface

Not written yet.

## Step 5: sprite scan tool

Not written yet.

## Step 6: Progress Mode and Free Play, with the rewards

Not written yet.

## Step 7: puzzles of the player (`custom-puzzles/`)

Not written yet.

## Step 8: "Change keys" screen

Not written yet.

## Step 9: final docs

Nothing to test.
