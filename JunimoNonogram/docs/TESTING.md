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

Result: all tests passed (23 passed, 0 failed). Solving the 25 x 25 frame took 0.06 ms. Two checks were added later, in step 4a (dense and wide puzzles), so the command ran 25 checks. Seven more were added in step 4b (the cursor and the marking), ten in step 4c (empty cells and done lines), four for the groups of the thick lines, and four for how a sprite becomes cells, and four for settled clue numbers, and six for the crosses put in by the game, so it now runs 60.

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

Result: all tests passed (mouse, keyboard and gamepad), after the input was rewritten to read the real devices each tick.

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

### Part 4c: the finish button, restart and leaving

Result: all tests passed.

From this part on, **Esc no longer leaves at once**: it asks "Leave this puzzle?" first (see test 11). In the older tests of
4a and 4b, "press Esc" now means "press Esc, then choose Leave".

What is new: a **Finish** button and a **Restart** button under the grid; the clues of a row or column fade when its
stars make exactly its clues; the answer to Finish; and the question before leaving.

| What | Mouse | Keyboard | Gamepad |
|---|---|---|---|
| Select a button | Move over it | Down from the last row, then left and right (up goes back to the grid) | The same with the D-pad |
| Press the selected button | Left click | Enter, or the mark keys | Y, or X or A |
| Finish (from the grid) | Click the button | Enter | Y |
| Leave question | Esc | Esc (or the menu key of the game) | B |

The rules: Finish is dimmed until every cell has a mark, and then it answers "Solved!" or says something is wrong
(without saying where or how many). The answer goes away as soon as a cell changes. Restart clears every mark and works at
any time. A row or column fades its clues when its stars make exactly its clues (the crosses don't count), even if other
cells of the grid are wrong.

Preparation: build and copy the mod, start the game, load a save and run `nonogram_open progress cross`.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error |
| 2 | Run `nonogram_test` in the SMAPI console | 60 passed, 0 failed |
| 3 | Look at the Finish button, then mark all cells but one, then mark the last one | Finish is dimmed at the start and while one cell is empty. It is bright when every cell has a mark. Pressing it while dimmed does nothing |
| 4 | Stars on the 9 cells of the cross (the middle row and the middle column), X on the other 16. Click Finish | A green "Solved!" above the buttons, and the log says "[test] Finish pressed: the puzzle is Correct." Mark or clear any cell: the message goes away |
| 5 | Change one cell to the wrong mark and press Finish | A red text: "Something isn't right yet. Fix it and press Finish again, or restart." and the log says "... is Wrong." It doesn't say where the mistake is. Fix the cell without Restart and press Finish again: "Solved!" |
| 6 | Clear everything (Restart). Put a star at the top of the middle column (cell 3 of the top row) | The clue of the top row (1) fades. The column is not done yet. Fill the 5 cells of the middle column with stars: its clue (5) fades, and the middle row's too. Put a star next to the first one in the top row: the top row's clue stops being faded. Change that star to an X: it fades again |
| 7 | Run `nonogram_open progress wide`. Look at the second row | Its clue (0) is faded from the start, because there is nothing to mark. Put a star in that row: it stops being faded |
| 8 | Keyboard: move the cursor to the last row and press the down arrow once. Then left and right. Then up | The Finish button gets a yellow outline and the grid highlight disappears. Left and right change between Finish and Restart. Up goes back to the grid, on the same cell as before. Holding down at the last row doesn't jump to the buttons: you need a new press |
| 9 | Keyboard, with a button selected: press C, then X, then Enter (on Restart and on Finish, in turn) | Each one presses the selected button. With the grid selected, Enter presses Finish (when all cells are marked) |
| 10 | Mouse: move over the buttons and back over the grid, click Finish and Restart, right click a button | Moving over a button selects it (yellow outline) and moving over the grid goes back to the cells. Left click presses. Right click on a button does nothing. A click on a button never marks a cell |
| 11 | Press Esc | A dark layer and a box "Leave this puzzle?" with Stay and Leave, Stay selected. Marks don't work while it is open. Esc again closes it. Open it again: left and right choose; Enter on Stay stays; with Leave selected Enter leaves, and the log shows the "[test] The puzzle check when leaving says: ..." line. Do it also by clicking Stay and Leave |
| 12 | Gamepad (if you have one): D-pad down from the last row, left, right, up; X or A on a button; Y; B | The same as the keyboard. Y presses Finish (or Restart if it is selected). B opens the question, B again closes it. Choose Leave with the D-pad and X or A |
| 13 | Run `nonogram_open progress big`, `... dense` and `... wide`; make the window small and big | The grid, the message line, the buttons and the hint never overlap and are inside the window. The question box is in the middle. It's still smooth |

#### Not verified before writing the code (part 4c)

- The wording of the new texts (Finish, Restart, the answers, the question before leaving): they are only first drafts.
- Whether the box of the game's menu (the one used for the panel) looks right as a button, and the yellow outline.
- Whether Enter or Y (or the menu key of the game, E by default, which now also opens the leave question) clash with something
  of the game while the screen is open.
- That the mouse position of the game (`Game1.getMouseX/Y`) matches the buttons, like it matched the grid.

### Part 4d: music and the reveal

Result: all tests passed.

What is new: the music of Junimo Kart plays while the puzzle is open; and solving the puzzle shows the picture. No sound
effects were added (you asked for none).

- **Music:** when the screen opens, one of the four level tracks of Junimo Kart plays (`junimoKart_ghostMusic`,
  `junimoKart_mushroomMusic`, `junimoKart_slimeMusic`, `junimoKart_whaleMusic`), never the same as the last puzzle.
  When the screen closes, the track which was playing before comes back. The log says which one was chosen.
- **Solved:** the marks fade out in about half a second and the cells of the picture take a color (one plain green for
  now, because the real colors of the sprites come with the scan tool, step 5). The marks are locked, the message says
  "Solved! - " and the name of the puzzle, and the Finish button becomes **Continue**, which for now only leaves (the
  next puzzle comes in step 6). Restart still works and unlocks the puzzle.

Preparation: build and copy the mod, start the game, load a save and run `nonogram_open progress cross`.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error (the music calls are the part I couldn't verify) |
| 2 | Run `nonogram_test` in the SMAPI console | 60 passed, 0 failed |
| 3 | Run `nonogram_open progress cross` and listen. Check the SMAPI log | One of the Junimo Kart tracks plays. The log shows "[test] Music: junimoKart_... (before: ...)" |
| 4 | Leave (Esc, then Leave) | The music that was playing before comes back (or silence, if there was none), and the log shows "[test] Music: put back ..." |
| 5 | Open and leave five times | The track changes between openings (it never repeats the last one) |
| 6 | Solve the cross (stars on the 9 cells of the cross, X on the others) and press Finish | The marks fade out and the 9 cells of the cross become green, in about half a second. The message says "Solved! - Cross (5 x 5)". The Finish button now reads "Continue". No cell highlight is shown |
| 7 | After solving, try to mark cells with the mouse, the keyboard and the gamepad | Nothing changes. You can still move to the buttons and press them |
| 8 | Press Restart after solving | The grid goes back to empty, the message goes away, the button is Finish again and the marks work |
| 9 | Solve again and press Continue (mouse, then Enter, then the gamepad) | The screen closes and the log shows "[test] Continue pressed." and then the check line. The music comes back |
| 10 | Run `nonogram_open progress frame` and solve it (the clues tell you the frame: the whole top and bottom rows, and the first and last column) | The same reveal on a wider grid: the cells of the frame turn green, the others show no mark, and it is smooth |
| 11 | Open the machine in the Saloon with the Skull Key (see Step 2) and play and leave | Same music behavior as with the command. Back in the Saloon, its music returns |

#### Not verified before writing the code (part 4d)

- The names of the four cues come from the modding wiki, and I couldn't check them in the game files. If one is wrong, the
  game logs an error or plays nothing: tell me which.
- `Game1.changeMusicTrack(name)` and `Game1.getMusicTrackName()`: the one-argument form is the one the game's mine code is quoted
  using on the wiki. The first version used a `MusicContext` parameter and failed to build (the type isn't in the namespaces I
  imported), so I removed it. Whether the music keeps playing without the location taking over, and whether the Saloon's music
  really comes back, are tests 3, 4 and 11.
- That the game calls `unload` when the screen closes (it is also done in `forceQuit`).
- Which track is played in the end isn't final: in step 6 each level of the Progress Mode may use its own track.

## Step 5: sprite scan tool

Step 5 is done in parts, because "all the assets of the game" is a lot. Sprites come from the data of the game (which tells
the texture and the exact cut of each thing), not from guessing cuts in sheets.

### Part 5a: the items

Result: all tests passed. First run: 2468 sprites, 911 accepted (19 of them
from mods, which are now left out), 449 with the same silhouette as another, 783 bigger than 25 x 25, 253 which line logic can't
solve, 49 full rectangles, 23 with nothing opaque, 0 failed.

The command `nonogram_scan` goes through **every item of the game** (objects, big craftables, furniture, weapons, tools, hats,
shirts, pants, boots, wallpapers and floors, and so on), reads each sprite alone, cuts it to its opaque pixels and keeps the
ones which line logic can solve. It writes `scan-result.json` in the mod folder. The file has only where each sprite is
(item id, name, texture, cut and size, fill percentage, number of clues), never pixels. It runs only when you use the
command, never while playing.

How a sprite is judged: a pixel counts as part of the picture when its opacity is 50% or more. The grid is the box around
those pixels. The percentage of filled cells is only written down (it will help to choose the difficulty); it doesn't
refuse anything. What is refused: nothing opaque, bigger than 25 x 25, no empty cell (a full rectangle), and puzzles which
line logic can't solve. Sprites with the same silhouette are listed once, with a count of the others.

Preparation: build and copy the mod, start the game and load a save.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error (the item registry names are the part I couldn't verify) |
| 2 | Run `nonogram_scan` in the SMAPI console and wait | The log says it is scanning, then "Scan finished in ... ms", then a list: sprites, accepted, same silhouette as another, no texture or error item, nothing opaque, bigger than 25 x 25, full rectangle, line logic can't solve, failed to read; then how many were accepted for each size (1-5, 6-8, 9-12, 13-16, 17-20, 21-25), and "Wrote scan-result.json". The game keeps running. Write down how long it took |
| 3 | Look in the mod folder (`Mods/JunimoNonogram/`) | There is a `scan-result.json` (some hundreds of KB). Open it: each entry has Source (like `(O)74`), Name, Texture, the sprite cut, Width, Height, FillPercent, ClueCount |
| 4 | Check three entries you know (for example a gem or a tool) | The name is right and the size looks right for the sprite |
| 5 | Run `nonogram_scan` a second time | The same numbers, and the game doesn't use more and more memory (watch the process once) |
| 6 | Send me the lines of the summary from the SMAPI log and the `scan-result.json` file | I use them to see if each level has enough puzzles (and if some sizes need the bigger sprites of part 5b) |

#### Not verified before writing the code (part 5a)

- The names in the item registry: `ItemRegistry.ItemTypes`, `GetAllIds()`, `GetData(id)`, `IsErrorItem`, `GetTexture()`,
  `GetSourceRect()`, `QualifiedItemId`, `DisplayName`, `TextureName`, and `Game1.version`. The idea comes from the wiki
  (every item type has a data definition with an id like `(O)`), but I couldn't check the C# names. If the build fails
  there, send me the error.
- Whether reading a sprite of the game's texture with `GetData` works for every item type (some sheets may be in another
  format). Items which fail are counted in "failed to read" and the first five are written in the log.
- The 50% opacity limit, and that shadows of sprites don't count as picture.
- The file is written in the mod folder inside `Mods/`, so installing the mod again may delete it: copy it first.

### Part 5b: animals, buildings and characters, and no mods

Result: waiting for a test.

The same command now goes through more than the items:

- **Animals:** the first frame of each farm animal (`Data/FarmAnimals`: texture and sprite size).
- **Buildings:** each building as the game draws it (`Data/Buildings`: texture and source rectangle). Most are bigger than 25 x 25
  and will only be counted as such.
- **Characters:** the characters which are in the locations of the world when you run it, with the frame they are showing. This
  depends on the save: it only takes characters which are in a location at that moment.
- **Left out:** everything whose texture or name starts with `Mods/`, so the file doesn't depend on the mods you have. For a clean
  result, **run the scan with no other mod installed** (only SMAPI and this mod): a mod which changes the vanilla sprites or
  adds items with the game's own textures can't be told apart.
- **Not included:** monsters (their sprite sizes are inside the game code, not in data, so I can't cut them right), crops and
  trees.

Preparation: take the other mods out of the `Mods` folder (leave this one), build and copy the mod, start the game and load a save.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error (the data classes of animals and buildings are the part I couldn't verify) |
| 2 | Run `nonogram_scan` and wait | The same summary as before, with a new line "from mods (left out)" (0 if you have no other mod), then "accepted from item / animal / building / npc: N", then the sizes. If something fails to read, the first 8 are written in the log with the reason |
| 3 | Open `scan-result.json` and search for `animal:`, `building:` and `npc:` | There are entries for each kind (animals and characters should be there; buildings may be few or none). The name is the one the game uses |
| 4 | Look for entries with a Width or Height of 17 to 25 | They exist (animals, characters and furniture). Tell me how many "accepted from" each kind has |
| 5 | Send me the summary lines of the log and the `scan-result.json` file | With them I choose the 30 puzzles of the Progress Mode (step 6) |

#### Not verified before writing the code (part 5b)

- The data classes: `FarmAnimalData` (`Texture`, `SpriteWidth`, `SpriteHeight`) and `BuildingData` (`Texture`, `SourceRect`) from the
  namespaces `StardewValley.GameData.FarmAnimals` and `StardewValley.GameData.Buildings`, and the asset names `Data/FarmAnimals`
  and `Data/Buildings`. The wiki documents these fields for the data files, not the C# names.
- For characters: `Game1.locations`, `location.characters`, `npc.Sprite.textureName.Value`, `npc.Sprite.Texture`, `npc.Sprite.SourceRect`.
- That each animal's first frame is the one which looks down and shows the whole animal.

## Step 6: Progress Mode and Free Play, with the rewards

Step 6 is done in parts: 6a the puzzles from the sprites, 6b the Progress Mode and its rewards, 6c the Free Play (the menu with a
random puzzle and a list, the score, the leaderboard and the Qi order).

### Change to the thick lines (made during 6a)

The thick lines of the grid used to be every 5 cells, which left a lone row or column in a side like 16 (5, 5, 5, 1). They now cut each side
into groups as equal as possible, never above 5 and, from a side of 6, never below 3 (16 is 4, 4, 4, 4; 11 is 4, 4, 3; 9 is 5, 4; 25 is five
groups of 5). The bigger groups come first (top and left). To test: `nonogram_test` shows 60 passed, and `nonogram_open progress pool` on
different sizes shows the thick lines between even groups. Result: waiting for a test.

### Change to how the puzzle is made from a sprite (made during 6a)

The first puzzles were the silhouette of the sprite (opaque is "contains"), which gives long solid runs like "24" and is easy and dull. Now
the cells come from the **detail inside the sprite**: the dark pixels are "contains" (outline, eyes, shadows) and the light pixels are
empty, with a lightness limit worked out for each sprite (the split which separates the two groups the most). The transparent pixels are
always empty. If the dark parts don't make a puzzle which line logic can solve, the light parts are tried, and only if neither works is the
silhouette used. The reveal after solving shows the **whole sprite** in its colors, not only the marked cells. This is for every level and for Free Play.

The scan command does this too, and writes for each puzzle how it was made (`Mode`: 1 dark parts, 2 light parts, 0 silhouette) and the limit. Its
summary has three new lines showing how many puzzles came from each way. The difficulty of each puzzle changes, so the levels have to be set
again from the new scan (the next step with you).

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes |
| 2 | Run `nonogram_test` | 60 passed, 0 failed |
| 3 | Take the other mods out of `Mods`, load a save and run `nonogram_scan` | The summary shows "accepted" and below it "made from the dark parts", "made from the light parts" and "made from the silhouette". Most should come from the dark or light parts |
| 4 | Send me the summary lines and the new `scan-result.json` | With the new data I set the levels again by number of clues, and I make a new `puzzles.json` |

The new scan was done and the new `puzzles.json` is made from it (see the pool below): 1374 puzzles were accepted (647 from the dark parts, 448 from
the light parts, 279 silhouettes). The silhouettes, the clothes, the wallpapers and the floors were left out of the game, as decided.

### Change to the faded clues (made during 6a)

A single number of a clue now fades as soon as the marks settle it, not only when the whole line is finished. A number is settled when a run of
stars of that length is closed at both ends by crosses or by the edge of the grid, and every number before it (counting from the start, or from
the end for the last ones) is settled too. Example from the test: a column with the clues 2 and 3, with crosses above and below a run of 3 stars
at the bottom: the 3 fades and the 2 doesn't. A run which has an empty cell next to it doesn't settle anything yet, because it could still grow.
How to test: `nonogram_test` shows 60 passed; then, on any puzzle, put a run of stars at the end of a row or column, close it with crosses, and
check that the matching last number fades; do the same at the start, and with a run in the middle after the first numbers are settled.
Result: waiting for a test.

### Change to the automatic crosses (made during 6a)

When the stars of a row or column become exactly what its clue says, the game puts a cross in each of its empty cells at that moment. Lines
whose clue is 0 start full of crosses (when the puzzle opens and after Restart). The crosses are ordinary marks: they count as marked cells
for the Finish button, and you can clear them or put a star on them. If you clear one of a finished line, the game doesn't put it back until the
line stops being finished and becomes finished again. A line "finished" only means its stars form the clue; it can still differ from the picture.
Marking only the stars of the right answer now finishes every line, so the puzzle ends up fully marked and Finish says it is solved.
Preparation: build and start the game as in the earlier steps. Commands: `nonogram_test` and `nonogram_open`.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Run `nonogram_test` in the SMAPI console | 60 passed, 0 failed |
| 2 | Run `nonogram_open progress holes` | A 5 x 5 puzzle opens with the middle row and the middle column already full of crosses (9 crosses), and their clue is 0 |
| 3 | Put a star on one of those crosses, then clear it | The cross is replaced by the star and the clue of that line stops being faded; the cross doesn't come back by itself |
| 4 | Press Restart | The 9 crosses are back, everything else is empty |
| 5 | Run `nonogram_open progress cross` and mark one star at the top of the middle column | The top row has the clue 1, so its other 4 cells get crosses at once |
| 6 | Clear one of those 4 crosses | It stays empty |
| 7 | Mark the star at the left end of the middle row | The first column (clue 1) gets crosses in its empty cells, and the star stays |
| 8 | Run `nonogram_open progress wide` and drag with the star mark over the first 11 cells of the top row, then over cells 13 to 23 | After the second drag the top row (clue 11 11) is finished: its 3 empty cells get crosses at once, with no lag |
| 9 | Run `nonogram_open progress cross` and mark only the 9 stars of the cross | Every other cell has a cross by itself and Finish solves the puzzle |

Result: waiting for a test.

### Part 6a: the pool of puzzles and reading the sprites

Result: waiting for a test.

The players never run the scan. The scan command is a tool of the author: its result was turned into `assets/puzzles.json`, which is
part of the mod (the list has only where each sprite is in the game: texture, cut, size, number of clues; never pixels). When a puzzle is
played, the mod reads that one sprite from the game's own texture, makes the grid and takes the colors of the picture for the reveal.
`tools/make_pool.py` makes the list again from a `scan-result.json` when needed; it isn't part of the installed mod.

The pool, as decided: 841 puzzles, all made from the dark or the light parts of a sprite (no silhouettes, no clothes, wallpapers or floors).
The level of a puzzle comes from its **difficulty = the numbers in all its clues + its cells divided by 8**, which grows with the gaps in the
lines and with the size of the grid: level 1 below 36, level 2 from 36, level 3 from 48, level 4 from 60, level 5 from 74 and level 6 from 95.
A puzzle with a side under 5 is only for Free Play. Counts: level 1: 42, level 2: 82, level 3: 116, level 4: 150, level 5: 202, level 6: 240,
only Free Play: 9. When the Progress Mode comes (6b), each run draws 5 puzzles per level from the level's list, easiest first, and avoids the
ones of the last run. Free Play uses the whole list.

At the moment the machine of the Saloon still opens the test cross. The new commands below open puzzles from the pool.

Preparation: build and copy the mod, start the game and load a save.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error |
| 2 | Run `nonogram_pool` | "The pool has 841 puzzles", "only Free Play: 9", and level 1: 42, level 2: 82, level 3: 116, level 4: 150, level 5: 202, level 6: 240 |
| 3 | Run `nonogram_pool check` | It builds every puzzle from the sprites. "Built 841 of 841 puzzles in ... ms (0 failed)". If some fail, the log says which and why: send me those lines. Write down the time |
| 4 | Run `nonogram_open progress pool 1` | A small, easy puzzle (about 6 to 13 cells on its biggest side, with few numbers in the clues). The header has the name of the item. Solve it (the clues are enough) and press Finish |
| 5 | Look at the reveal | The **whole sprite** appears in its colors, in about half a second, not in plain green. It looks like the item (compare it with the item in the game) |
| 6 | Run the same command five times, leaving each time (Esc, then Leave) | Different puzzles appear. They are all small |
| 7 | Run `nonogram_open progress pool 3`, `pool 5` and `pool 6` | Harder and harder: more numbers in each clue line and bigger grids (level 6 is around 16 x 16 with many numbers). Check that the lines now have several gaps and not long solid runs like "24". The level 6 grid fits in the window. Marking is as smooth as before |
| 8 | Run `nonogram_open free pool` a few times | Puzzles of any level, with no clothes and no plain silhouettes |
| 9 | Solve a puzzle of a level 6 sprite (a machine or an animal) | The colors of the reveal are those of the sprite, and the Solved message has the name of the item |

#### Not verified before writing the code (part 6a)

- That the texture of each entry loads by the name written in the list (`Game1.content.Load<Texture2D>`), for items, hats, furniture,
  animals and characters. The `check` command shows which ones fail.
- That the colors are right: the texture keeps them multiplied by the opacity and I divide them again. Test 5 shows it.
- That the sprites of the characters (a frame the scan saw) are still the same frame when read again: a frame which changed is skipped.
- That the game's textures are read fast enough: the `check` time (841 sprites) tells me.

## Step 7: puzzles of the player (`custom-puzzles/`)

Not written yet.

## Step 8: "Change keys" screen

Not written yet.

## Step 9: final docs

Nothing to test.
