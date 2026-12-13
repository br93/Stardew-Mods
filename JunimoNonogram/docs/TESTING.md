# Testing Junimo Nonogram

This guide is organized by step. A step gets its tests when its code is written.

| What | Result |
|---|---|
| Build | Passed |
| Memory use on the 1 GB device | Not measured |

## Step 1: repository preparation

Nothing to test: it has only the base files of the mod, `build.sh` and the docs.

## Step 2: Junimo Kart is replaced with a test screen

Result: all tests passed. (From step 4a on, the screen shows a test puzzle instead of the text of this step.)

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

Result: all tests passed (23 passed, 0 failed). Solving the 25 x 25 frame took 0.06 ms. Two checks were added later, in step 4a (dense and wide puzzles), so the command ran 25 checks. Seven more were added in step 4b (the cursor and the marking), so it now runs 32.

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
| 2 | Type `nonogram_test` in the SMAPI console | The log shows 32 lines starting with `[PASS]` and then "Nonogram logic: 32 passed, 0 failed." No line starts with `[FAIL]` |
| 3 | Look at the line "Solving the 25 x 25 frame took ... ms" | It shows a time. Tell me the number (it should be a few milliseconds at most; I don't know the speed of the 1 GB device, so this number is for you to compare) |
| 4 | Type `nonogram_test` a second time | The same 32 passed again, with no error: running it twice doesn't break anything |

If a line starts with `[FAIL]`, send me that line and the ones around it.

### Not verified before writing the code

- Nothing left. The code was built and tested by the author, and the line-solver algorithm was also checked with an
  equal copy written in Python.

## Step 4: interface

The interface is built in parts (4a to 4d), and each part has its own tests.

### Part 4a: drawing the puzzle

Result: all tests passed.

The test screen now shows a puzzle: the panel, the grid with a thicker line at every 5 cells, the clues, the marks (icons of the game) and
the highlight under the cursor. You can't mark cells yet (that is part 4b). The puzzles are plain test shapes, not game
art, and the names on the screen ("Cross (5 x 5)" and so on) are only for testing.

Command (a save must be loaded): `nonogram_open [progress|free] [cross|frame|big|dense|wide] [demo]`

- `cross`: a 5 x 5 cross (the default). `frame`: a 10 x 5 frame. `big`: a 25 x 25 frame, the biggest size, but with few clues.
- `dense`: a 25 x 25 checkerboard. Every line has 13 clues, which is the most a line can have, so the clue area is as big as it gets and the cells are as small as they get.
- `wide`: 25 x 25 with two-digit numbers (11 11) in the rows, 13 clues in the columns and some lines with clue 0.
- `demo`: starts with the first two rows marked ("contains" and "does not contain"), only to see how they are drawn.
  They are not the answer.
- `debug minegame` and the machine open the cross until step 6.

Preparation: build and copy the mod (see `docs/BUILD.md`), start the game and load a save.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error |
| 2 | Run `nonogram_open progress cross` | A dark screen with a header on top ("Junimo Nonogram - Progress Mode - Cross (5 x 5)"), a beige panel in the middle with a 5 x 5 grid, the hint at the bottom. Clues: rows 1, 1, 5, 1, 1 on the left; columns 1, 1, 5, 1, 1 on top. Everything is inside the window. Press Esc to leave |
| 3 | Run `nonogram_open free frame` | A 10 x 5 grid. Row clues: 10 / 1 1 / 1 6 1 / 1 1 / 10. Column clues: 5 / 1 1 / 1 1 1 (six times) / 1 1 / 5. A thicker line at the border and between the 5th and 6th columns, and the same between rows only at the border (there are 5 rows). The header says "Free Play" |
| 4 | Run `nonogram_open progress cross demo` | The first two rows have marks, alternating: the purple star alone, with no border or tab around it ("contains"), and the red X alone ("does not contain"), also with no button or border around it. Both are inside their cells, centered, and easy to tell apart. Tell me if any of them still has a border or a color around it, or if the X is cut or has parts missing |
| 5 | Run `nonogram_open progress big` | The 25 x 25 grid and all its clues fit in the window, nothing is cut. Tell me if the clue numbers are readable and how big your window is |
| 5b | Run `nonogram_open progress dense` | The grid shrinks to make room for 13 numbers on each side. Everything is still inside the window and the panel, no number is cut or over the grid. Tell me if the numbers are readable |
| 5c | Run `nonogram_open progress wide` | The row clues "11 11" (two digits) fit in their cells without touching the grid or each other. The empty rows and columns show a 0 |
| 6 | Open any of them and move the mouse over the grid | The row and the column under the cursor get a lighter color, and the cell under the cursor an even lighter one. The highlight is on the cell where the cursor really is. If it is shifted, tell me by how much and your UI scale option |
| 7 | Move the mouse outside the grid | (Changed in part 4b: the highlight now stays on the last cell, because the keyboard and the gamepad use the same cursor.) |
| 8 | Run `debug minegame` | The screen opens with the cross, header "Progress Mode - Cross (5 x 5)". Esc leaves |
| 9 | If you play in a window: open one of them and drag the window edge to resize it | The puzzle fits the new size. If you play in full screen, skip this test |
| 10 | Leave with Esc, and with B on a gamepad | The game goes back to normal |

### Not verified before writing the code (part 4a)

- `IClickableMenu.drawTextureBox` with `Game1.menuTexture` and the source rectangle (0, 256, 60, 60) for the panel. If the
  build fails there, or the panel looks wrong, send me the error or tell me how it looks.
- The marks: that the star sprite is at (216, 494) of `Game1.mouseCursors_1_6`, 16 x 16 (the position comes from a modding
  wiki), and that `Game1.mouseCursors_1_6` exists with this name. The mod cuts the star out of it when the screen opens,
  keeping only the pixels which are bluer than green. If the star shows wrong or doesn't show, tell me. The X is the
  12 x 12 sprite at (337, 494) of `Game1.mouseCursors`, which is the size the menu close button has (measured on your
  screenshot, not confirmed in the game's code). The mod cuts the X out of it too, keeping only the strong red pixels (much redder than green, the lighter
  shading is left out) and drawing it smaller than the star. If the X looks too thin, too small or incomplete, tell me.
- That `Game1.getMouseX()` and `Game1.getMouseY()` are the coordinates of the screen this minigame draws on (test 6).
- That the game calls `changeScreenSize` when the window changes size (test 9).
- That the game calls `unload` when the screen closes, which frees the one-pixel texture. If not, nothing breaks, it
  only keeps a texture of one pixel for each time the screen was opened.

### Part 4b: marking the cells

Result: mouse (left button) and keyboard tested and working. The right button was fixed and tested. The gamepad skipped cells and its buttons didn't mark, so the input was rewritten (see below); it needs a new test of everything, because all the devices now go through the same code.

You can now mark cells. There is still no finish button (that is 4c), so nothing says whether you solved the puzzle,
except one line in the log when you leave. The mouse, the keyboard and the gamepad share one cursor (the highlighted
cell). Controls, as the game has them set in its options:

| What | Mouse | Keyboard | Gamepad |
|---|---|---|---|
| Move the cursor | Move the mouse | Arrows or WASD (the move keys of the game) | D-pad or left stick |
| "Contains" (the star) | Left click | The use tool key (C by default) | X |
| "Does not contain" (the X) | Right click | The action key (X by default) | A |
| Leave | | Esc | B |

The rules: marking a cell with the mark it already has clears it; the other mark replaces it. Holding a mark button
and moving paints every cell passed over (a button held from a cell which already had that mark clears the cells
with the same mark instead). The cursor stops at the edges. Holding a direction repeats the step after 0.3 seconds,
and then every 0.08 seconds. The keys can't be changed yet (that is step 8, but they follow the game's own options).

Preparation: build and copy the mod, start the game, load a save and run `nonogram_open progress cross`.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error |
| 2 | Run `nonogram_test` in the SMAPI console | 32 passed, 0 failed |
| 3 | With the mouse: left click an empty cell, then the same cell again; right click an empty cell, then the same cell again; left click a cell with an X | The first click puts a star and the second clears it. Right click puts an X and the second clears it. Left click over an X replaces it with a star |
| 4 | Hold the left button and drag over several cells (also in a diagonal), then release and keep moving | Every cell passed over gets a star. After releasing, moving paints nothing. Do the same with the right button: X |
| 5 | Make a row of stars, then hold the left button starting on one of the stars and drag along the row. Put an X in the middle of the path first | The stars are cleared. The X stays |
| 6 | Click outside the grid (on the clues, on the panel, on the dark background) | Nothing changes |
| 7 | Keyboard: press the arrows and WASD | The highlighted cursor moves one cell for each press and stops at the edges. Hold one: it waits a moment and then moves steadily. Release: it stops at once. Hold one direction and press another |
| 8 | Keyboard: press the use tool key and the action key (C and X by default, or what you set in the game) | Star and X, with the same toggle rules as the mouse. Hold C and move with the arrows: stars are painted along the path |
| 9 | Move the mouse over a cell after using the keyboard, then use the arrows | The cursor goes to the cell under the mouse, and the arrows continue from there |
| 10 | Gamepad (if you have one): press the D-pad once, then each of A, X, and B. Then hold X and move with the D-pad. Then push the left stick once | One D-pad press moves exactly one cell (no skipping). Holding it repeats like the keyboard. X puts a star and A puts an X, on the cell where the cursor is, and the cursor doesn't jump. Pressing the same button again clears. Hold X and move: paints. B leaves. One push of the left stick moves one cell, and the cursor doesn't move by itself. Pressing A or X to open the game marks nothing |
| 11 | Mark every cell of the cross right: stars on the 9 cells of the cross, X on all the others. Press Esc | The SMAPI log shows "[test] The puzzle check when leaving says: Correct." |
| 12 | Open it again and press Esc at once. Then mark all cells but change one to the wrong mark and press Esc. Then leave one cell empty | The log says Incomplete (nothing marked). Then Wrong. Then Incomplete |
| 13 | Run `nonogram_open progress dense` and `nonogram_open progress big`, mark and drag a few cells | It works the same way in the biggest grids, with no delay |

#### Not verified before writing the code (part 4b)

- The names of the key options of the game (`moveUpButton`, `moveDownButton`, `moveLeftButton`, `moveRightButton`,
  `useToolButton`, `actionButton`) and that `doesInputListContain` works with them. If the build fails there, send me
  the error.
- The game also sends a key press (and a click) to a minigame for a gamepad button; that was my guess for the skipped cells.
  I no longer use those events to move or mark. Each tick the mod reads what is really held (the keyboard, the gamepad
  and the mouse buttons) and looks for the changes, like the Moonlit Confections minigame does with its pad. Only leaving
  (Esc, the menu key) still uses the event of the game. If the cursor still skips or the marks still fail, tell me which
  device and which button.
- Whether the left stick moves the game's own mouse pointer: then the cursor would follow that pointer too. Test 10.
- The gamepad: `Buttons.LeftThumbstick*`, `Buttons.DPad*`, and that A and X are the buttons I think. Test 10.
- Whether a button down when the screen opens (the machine is opened with the use button) marks a cell. I start those
  as "down", so it shouldn't.

### Parts 4c and 4d

Not written yet: 4c the finish button and the warnings; 4d sounds, music and the reveal of the picture.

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
