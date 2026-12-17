# Testing Junimo Nonogram

This guide is organized by step. A step gets its tests when its code is written.

| What | Result |
|---|---|
| Build | Passed |
| Memory use on the 1 GB device | Not measured |

## Before every test which opens a puzzle

Close every menu first (the inventory, the pause menu, the map and so on) and only then type the command. Commands such as `nonogram_open`
and `debug minegame` open the puzzle behind an open menu, and while a minigame is open the game sends the mouse and the keyboard to the
minigame, not to the menu, so the menu stops answering and the game has to be closed by force. `nonogram_open` refuses to start with a menu
open (the console says "Close the menu first"), but `debug minegame` is a command of the game and doesn't check this.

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
- Where the game names Junimo Kart: the mod changes every text with "Junimo Kart" in `Data/mail`, `Data/Quests`, `Data/Events`,
  `Data/Festivals`, `Characters/Dialogue` and the `Strings` folder (the machine's question box, the home machine, the Qi order and the
  jukebox are expected to be there). That every one of them is in those assets is checked by test 29: the SMAPI log lists each place
  changed, and a place which still says "Junimo Kart" in the game is a place the mod doesn't look at.
- The Harmony patch: that `MineCart.tick` exists with this name, takes a `GameTime` and returns `bool`. If not, the SMAPI
  log shows an error on load (or the patch is skipped) and the kart opens as always.
- That the game ends a minigame, and calls `unload`, when `tick` returns true.
- The name of the field with the mode of Junimo Kart (`gameMode`). If it isn't found, the log warns and the mode shows
  as "Unknown mode".
- Whether Junimo Kart starts any music or sound when it opens, which would stay on after the replacement.
- Whether `Game1.fadeToBlackRect`, `Game1.smallFont` and `Game1.options.menuButton` exist with these names.

## Step 3: nonogram logic

Result: all tests passed (23 passed, 0 failed). Solving the 25 x 25 frame took 0.06 ms. Two checks were added later, in step 4a (dense and wide puzzles), so the command ran 25 checks. Seven more were added in step 4b (the cursor and the marking), ten in step 4c (empty cells and done lines), four for the groups of the thick lines, and four for how a sprite becomes cells, and four for settled clue numbers, and six for the crosses put in by the game, and seven for the run of 30 puzzles, and two for the music of the levels, and four for the saved run, so it now runs 73.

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

Preparation: build and copy the mod (see `docs/BUILD.md`), start the game and load a save. Close every menu (the inventory too) before typing a command which opens a puzzle.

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

Preparation: build and copy the mod, start the game, load a save and run `nonogram_open progress cross`. Close every menu (the inventory too) before typing a command which opens a puzzle.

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

Preparation: build and copy the mod, start the game, load a save and run `nonogram_open progress cross`. Close every menu (the inventory too) before typing a command which opens a puzzle.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error |
| 2 | Run `nonogram_test` in the SMAPI console | 73 passed, 0 failed |
| 3 | Look at the Finish button, then mark all cells but one, then mark the last one | Finish is dimmed at the start and while one cell is empty. It is bright when every cell has a mark. Pressing it while dimmed does nothing |
| 4 | Stars on the 9 cells of the cross (the middle row and the middle column), X on the other 16. Click Finish | A green "Solved!" above the buttons, and the log says "[test] Finish pressed: the puzzle is Correct." Mark or clear any cell: the message goes away |
| 5 | Change one cell to the wrong mark and press Finish | A red text: "Not quite right yet. Fix it and press Finish again, or restart." and the log says "... is Wrong." It doesn't say where the mistake is. Fix the cell without Restart and press Finish again: "Solved!" |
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
  "Solved! - " and the name of the puzzle, and the Finish button becomes **Continue**, which in a Progress Mode run goes on to the next puzzle (before step 6b it only left). Restart still works and unlocks the puzzle.

Preparation: build and copy the mod, start the game, load a save and run `nonogram_open progress cross`. Close every menu (the inventory too) before typing a command which opens a puzzle.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error (the music calls are the part I couldn't verify) |
| 2 | Run `nonogram_test` in the SMAPI console | 73 passed, 0 failed |
| 3 | Run `nonogram_open progress cross` and listen. Check the SMAPI log | One of the Junimo Kart tracks plays. The log shows "[test] Music: junimoKart_... (before: ...)" |
| 4 | Leave (Esc, then Leave) | The music that was playing before comes back (or silence, if there was none), and the log shows "[test] Music: put back ..." |
| 5 | Open and leave five times | The track changes between openings (it never repeats the last one) |
| 6 | Solve the cross (stars on the 9 cells of the cross, X on the others) and press Finish | The marks fade out and the 9 cells of the cross become green, in about half a second. The message says "Solved! - Cross (5 x 5)". The Finish button now reads "Continue". No cell highlight is shown |
| 7 | After solving, try to mark cells with the mouse, the keyboard and the gamepad | Nothing changes. You can still move to the buttons and press them |
| 8 | Press Restart after solving | The grid goes back to empty, the message goes away, the button is Finish again and the marks work |
| 9 | Solve again and press Continue (mouse, then Enter, then the gamepad) | The screen closes and the log shows "[test] Continue pressed." and then the check line. The music comes back |
| 10 | Run `nonogram_open progress frame` and solve it (the clues tell you the frame: the whole top and bottom rows, and the first and last column) | The same reveal on a wider grid: the cells of the frame turn green, the others show no mark, and it is smooth |
| 11 | Run `debug skullkey`, `debug time 1400` and `debug warp Saloon`, walk to the Junimo Kart machine (the one in the room with two arcade machines; its question box is titled "Junimo Nonogram"), use it, choose Progress Mode, play a little and leave with Esc then Leave | Same music behavior as with the command. Back in the Saloon, its music returns |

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

Preparation: build and copy the mod, start the game and load a save. Close every menu (the inventory too) before typing a command which opens a puzzle.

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

Result: tested, passed.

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

Preparation: take the other mods out of the `Mods` folder (leave this one), build and copy the mod, start the game and load a save. Close every menu (the inventory too) before typing a command which opens a puzzle.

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

Step 6 is done in parts: 6a the puzzles from the sprites, 6b the Progress Mode and its rewards, 6c the Endless Mode, the Free Mode and the machine (6c-1 Endless Mode, 6c-2 the board and the Qi order,
6c-3 the list of Free Mode and the achievement, 6c-4 the third option of the machine).

### Change to the thick lines (made during 6a)

The thick lines of the grid used to be every 5 cells, which left a lone row or column in a side like 16 (5, 5, 5, 1). They now cut each side
into groups as equal as possible, never above 5 and, from a side of 6, never below 3 (16 is 4, 4, 4, 4; 11 is 4, 4, 3; 9 is 5, 4; 25 is five
groups of 5). The bigger groups come first (top and left). To test: `nonogram_test` shows 73 passed, and `nonogram_open progress pool` on
different sizes shows the thick lines between even groups. Result: tested, passed.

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
| 2 | Run `nonogram_test` | 73 passed, 0 failed |
| 3 | Take the other mods out of `Mods`, load a save and run `nonogram_scan` | The summary shows "accepted" and below it "made from the dark parts", "made from the light parts" and "made from the silhouette". Most should come from the dark or light parts |
| 4 | Send me the summary lines and the new `scan-result.json` | With the new data I set the levels again by number of clues, and I make a new `puzzles.json` |

The new scan was done and the new `puzzles.json` is made from it (see the pool below): 1374 puzzles were accepted (647 from the dark parts, 448 from
the light parts, 279 silhouettes). The silhouettes, the clothes, the wallpapers and the floors were left out of the game, as decided.

### Change to the faded clues (made during 6a)

A single number of a clue now fades as soon as the marks settle it, not only when the whole line is finished. A number is settled when a run of
stars of that length is closed at both ends by crosses or by the edge of the grid, and every number before it (counting from the start, or from
the end for the last ones) is settled too. Example from the test: a column with the clues 2 and 3, with crosses above and below a run of 3 stars
at the bottom: the 3 fades and the 2 doesn't. A run which has an empty cell next to it doesn't settle anything yet, because it could still grow.
How to test: `nonogram_test` shows 73 passed; then, on any puzzle, put a run of stars at the end of a row or column, close it with crosses, and
check that the matching last number fades; do the same at the start, and with a run in the middle after the first numbers are settled.
Result: tested, passed.

### Change to the automatic crosses (made during 6a)

When the stars of a row or column become exactly what its clue says, the game puts a cross in each of its empty cells at that moment. Lines
whose clue is 0 start full of crosses (when the puzzle opens and after Restart). The crosses are ordinary marks: they count as marked cells
for the Finish button, and you can clear them or put a star on them. If you clear one of a finished line, the game doesn't put it back until the
line stops being finished and becomes finished again. A line "finished" only means its stars form the clue; it can still differ from the picture.
Marking only the stars of the right answer now finishes every line, so the puzzle ends up fully marked and Finish says it is solved.
Preparation: build and start the game as in the earlier steps. Commands: `nonogram_test` and `nonogram_open`.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Run `nonogram_test` in the SMAPI console | 73 passed, 0 failed |
| 2 | Run `nonogram_open progress holes` | A 5 x 5 puzzle opens with the middle row and the middle column already full of crosses (9 crosses), and their clue is 0 |
| 3 | Put a star on one of those crosses, then clear it | The cross is replaced by the star and the clue of that line stops being faded; the cross doesn't come back by itself |
| 4 | Press Restart | The 9 crosses are back, everything else is empty |
| 5 | Run `nonogram_open progress cross` and mark one star at the top of the middle column | The top row has the clue 1, so its other 4 cells get crosses at once |
| 6 | Clear one of those 4 crosses | It stays empty |
| 7 | Mark the star at the left end of the middle row | The first column (clue 1) gets crosses in its empty cells, and the star stays |
| 8 | Run `nonogram_open progress wide` and drag with the star mark over the first 11 cells of the top row, then over cells 13 to 23 | After the second drag the top row (clue 11 11) is finished: its 3 empty cells get crosses at once, with no lag |
| 9 | Run `nonogram_open progress cross` and mark only the 9 stars of the cross | Every other cell has a cross by itself and Finish solves the puzzle |

Result: tested, passed.

### Part 6a: the pool of puzzles and reading the sprites

Result: tested, passed.

The players never run the scan. The scan command is a tool of the author: its result was turned into `assets/puzzles.json`, which is
part of the mod (the list has only where each sprite is in the game: texture, cut, size, number of clues; never pixels). When a puzzle is
played, the mod reads that one sprite from the game's own texture, makes the grid and takes the colors of the picture for the reveal.
`tools/make_pool.py` makes the list again from a `scan-result.json` when needed; it isn't part of the installed mod.

The pool, as decided (changed in 6c-3: the 9 puzzles of level 0 were taken out; changed in 6d: the puzzles with nothing to cross were taken out, so it has 828): 828 puzzles, all made from the dark or the light parts of a sprite (no silhouettes, no clothes, wallpapers or floors).
The level of a puzzle comes from its **difficulty = the numbers in all its clues + its cells divided by 8**, which grows with the gaps in the
lines and with the size of the grid: level 1 below 36, level 2 from 36, level 3 from 48, level 4 from 60, level 5 from 74 and level 6 from 95.
A puzzle with a side under 5 is only for Free Play. Counts: level 1: 38, level 2: 82, level 3: 116, level 4: 150, level 5: 202, level 6: 240,
only Free Play: 9. When the Progress Mode comes (6b), each run draws 5 puzzles per level from the level's list, easiest first, and avoids the
ones of the last run. Free Play uses the whole list.

At the moment the machine of the Saloon still opens the test cross. The new commands below open puzzles from the pool.

Preparation: build and copy the mod, start the game and load a save. Close every menu (the inventory too) before typing a command which opens a puzzle.

| # | What to do | What should happen |
|---|---|---|
| 1 | Build the mod | The build passes. If it fails, send me the error |
| 2 | Run `nonogram_pool` | "The pool has 828 puzzles" (from 6d; 832 before), no line "only Free Play", and level 1: 38, level 2: 82, level 3: 116, level 4: 150, level 5: 202, level 6: 240 |
| 3 | Run `nonogram_pool check` | It builds every puzzle from the sprites. "Built 828 of 828 puzzles in ... ms (0 failed, 0 with nothing to cross)" (832 before 6d). If some fail, the log says which and why: send me those lines. Write down the time |
| 4 | Run `nonogram_open progress pool 1` | A small, easy puzzle (about 6 to 13 cells on its biggest side, with few numbers in the clues). The header does NOT have the name of the item (the name only shows after solving). Solve it (the clues are enough) and press Finish |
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
- That the game's textures are read fast enough: the `check` time (828 sprites) tells me.

## Step 6b: the Progress Mode run

What it does, taken from Junimo Kart (read in an old decompiled copy of its code, NOT checked in 1.6.15, see the end of this part):
a run is 30 puzzles, 5 for each of the 6 levels, drawn when the run starts, easiest first inside each level (the puzzles of the last run are
avoided while the game stays open). The top of the screen shows "Level N" and 5 small squares, one for each puzzle of the level (green done,
gold the current, dim the ones to come), and **not** the name of the puzzle: the name shows only in the "Solved!" line. Each time the level
changes, a "Level N" title shows for 2 seconds (any button skips it). Continue goes to the next puzzle. After the 30th, the credits show and any
button leaves them. This is a choice of the mod, not something Junimo Kart does: Progress Mode **saves** the run each time a puzzle is solved (the 30 puzzles and the next one, in the data of the save). Leaving (Esc, Leave) keeps it, and the next time the machine opens Progress Mode, a question asks "Continue your run?" with the buttons "Continue" (the puzzle after the last solved one, with the marks of an unfinished puzzle gone) and "Start over" (a new run from level 1, which erases the saved one). If the list of puzzles of the mod changed, so that the saved run doesn't match it, the saved run is erased and the run starts from zero without asking. The 30th puzzle erases the save. The test commands `nonogram_open progress run`, `run N` and `run skip` always start a new run, and solving their puzzles saves over the real one.
The rewards are given the moment the 30th puzzle is solved (before the credits): the letter "JunimoKart" for tomorrow, only if the player
doesn't have it or isn't going to get it, and the message to the players, every time (like Junimo Kart does). The machine in the Saloon starts
a run in Progress Mode; Endless Mode opens the test cross until step 6c-1.
Preparation: build the mod and start a save. Start the tests of saved runs (19 onwards) with `nonogram_progress clear`. The commands are typed in the SMAPI console. The tests 13 to 16 use the command `debug seenmail JunimoKart false` to take the letter flag out of the save first, so you don't need a save which never beat Junimo Kart. Close every menu (the inventory too) before typing a command which opens a puzzle.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 73 passed, 0 failed |
| 2 | Run `nonogram_open progress run` | A dark screen with "Level 1" big in the middle, for about 2 seconds, then the puzzle |
| 3 | On the puzzle, look at the top | "Level 1" and 5 squares to its right: the first gold, the other four dim. The header has no puzzle name, and no "Progress Mode" text |
| 4 | Close with Esc then Leave, and run the command again. Press any key while "Level 1" shows | The title goes away at once and the puzzle shows |
| 5 | Run it again. While "Level 1" shows, press Esc | The question "Leave this puzzle?" shows over the title, and the title does not go away while it is open (wait 5 seconds). Choose Stay: the title goes on for the rest of its 2 seconds |
| 6 | Solve the first puzzle and press Finish | "Solved! - " and the name of the puzzle (the name is shown only now), the picture appears in color, the first square turns green |
| 7 | Press Restart after solving, then solve again | The marks clear and you can solve it again, the squares don't change |
| 8 | Press Continue | A new, different puzzle (no "Level" title this time). The first square is green, the second is gold |
| 9 | Solve the 5 puzzles of level 1 | After the 5th Continue, the title "Level 2" shows for 2 seconds, then puzzle 6 with the first square gold and the other four dim. The puzzles of level 2 have bigger grids or more numbers than those of level 1 |
| 10 | Esc, Leave. Run `nonogram_open progress run` again | It starts at "Level 1" again, with different puzzles than before (most of them): this command always starts a new run |
| 11 | Run `nonogram_open progress run 4` | It starts with "Level 4" and a harder puzzle, with 5 squares: the first one gold |
| 12 | Run `nonogram_open progress run skip` | It starts with "Level 6", and the fifth square is the gold one (the last puzzle of the run) |
| 13 | Before solving, in the SMAPI console run `debug seenmail JunimoKart false` (it removes the "JunimoKart" flag from the save, if it had it). Then solve the puzzle of test 12 and press Finish | In the SMAPI console: "[test] The letter 'JunimoKart' was queued for tomorrow." and "[test] The message to the players was sent." A message may show in the chat, and it names "Junimo Nonogram": tell me what it says |
| 14 | Press Continue | The credits: five lines in the middle of a dark screen: "Junimo Nonogram", "You solved all 30 puzzles!", "Every picture came from Stardew Valley itself.", "Thank you for playing.", "A mod by br93". Any button leaves (also try Esc, and the mouse, in other runs): the game goes back to the world |
| 15 | After the credits, run `debug sleep` (it ends the day at once) and, in the morning, open the mailbox next to the farmhouse door. Read the letter and hold the mouse over the item attached to it | A letter from the "Junimo Nonogram Development Team" which says "You beat all the levels in 'Junimo Nonogram'..." and "Your prize: a home version of Junimo Nonogram!", with the "Junimo Nonogram Arcade System" attached, and its description "Play 'Junimo Nonogram' at home!". The title of the letter is "Junimo Nonogram Success!" |
| 16 | Run `nonogram_open progress run skip` again, solve the puzzle, press Finish, and read the SMAPI console | "[test] The player already has or will receive the letter 'JunimoKart', so it wasn't queued again." and the message to the players is sent again. Then run `debug sleep`: no second letter in the mailbox the next morning |
| 17 | Run `debug skullkey`, `debug time 1400` and `debug warp Saloon`, walk to the Junimo Kart machine (the one in the room with two arcade machines; its question box is titled "Junimo Nonogram"), use it and choose Progress Mode. Then leave (Esc, Leave) and run `debug minegame` and `debug minegame infinite` | The machine and `debug minegame` start a run like in test 2 ("Level 1" first). `debug minegame infinite` (Endless Mode) still opens the test cross until step 6c |
| 17b | Listen during a whole run (use `nonogram_open progress run 1` and then `run 2` to `run 6`, or play on and on). The SMAPI log has a "[test] Music: ..." line each time the music changes | Like Junimo Kart: silence on the "Level N" title; level 1 plays EarthMine; level 2 FrostMine; level 3 the slime (junimoKart_slimeMusic) or the whale (junimoKart_whaleMusic) one, at random; level 4 junimoKart_ghostMusic; level 5 junimoKart_mushroomMusic or tribal, at random; level 6 nightTime. The music keeps going between the puzzles of a level and changes only with the level. The credits have no music. When you leave, the music from before comes back |
| 18 | Open a run on the biggest puzzles (`nonogram_open progress run 6`) and play two puzzles | Marking, the faded clues and the crosses work as before, and moving to the next puzzle doesn't make the game slow |
| 19 | Run `nonogram_progress clear` | The log says "The saved run was erased." and "No saved progress." |
| 20 | Run `nonogram_open progress run`, solve the first puzzle (Finish, then Continue), solve the second one, then press Esc and Leave. Then run `nonogram_progress` | The log has "[test] Saved: the run goes on at puzzle 2 of 30." after the first and "... puzzle 3 of 30." after the second. The command says "Saved progress: the next puzzle is 3 of 30 (level 1, place 3)." |
| 21 | Run `debug minegame` | A dark screen with the box "Continue your run?" and two buttons, "Continue" (selected) and "Start over". The log says "A Progress Mode run starts at puzzle 3 of 30 (saved run)." Press Esc: the screen closes at once, without a question |
| 22 | Run `debug minegame` again, press the right arrow, then the left arrow, then Enter | The selection goes to "Start over" and back to "Continue", and Enter chooses "Continue": the title "Level 1" shows for 2 seconds, then the third puzzle of the run: the first two squares are green, the third is gold, and the grid has no marks |
| 23 | Mark some cells of that puzzle without finishing it, press Esc and Leave. Run `debug minegame` and choose Continue (mouse click this time) | The same puzzle comes back with no marks (it is the next one after the last solved) |
| 24 | Leave, run `debug minegame` and choose "Start over" (right arrow, Enter), then Esc and Leave, then run `nonogram_progress` | "Level 1" shows, the first square is gold, the puzzles are a new draw. `nonogram_progress` says "No saved progress." |
| 25 | Run `nonogram_progress break` and then `debug minegame` | The question doesn't show. The log says "The saved Progress Mode run doesn't match the list of puzzles (it changed), so it was erased and the run starts from zero.", and the run starts at "Level 1". `nonogram_progress` then says "No saved progress." |
| 26 | Run `nonogram_open progress run 2`, solve one puzzle, leave, then run `nonogram_progress` | "Saved progress: the next puzzle is 7 of 30 (level 2, place 2)." |
| 27 | Run `nonogram_open progress run skip`, solve the puzzle, then run `nonogram_progress` | The rewards are given as in test 13 and `nonogram_progress` says "No saved progress." (the last puzzle erases it) |
| 28 | Run `nonogram_open progress run`, solve one puzzle, leave, run `debug sleep`, wait for the new day, go to the title screen of the game and load the same save, then run `nonogram_progress` | It still says "Saved progress: the next puzzle is 2 of 30 (level 1, place 2)." |
| 29 | Close the game, start it again with SMAPI and load the save. Wait for the farm to show. Then run `debug seenmail JunimoKart false`, `nonogram_open progress run skip`, solve the puzzle and press Finish. Go to the Stardrop Saloon (`debug warp Saloon`, after `debug time 1400`) and use the machine to see its question box. Place the Junimo Nonogram Arcade System from test 15 on the farm and use it. Read the SMAPI console and the log file | The console has lines "The name of the game was changed in <asset> (<key>)": at least `Strings/Locations (Saloon_Arcade_Minecart_Menu)` and `Data/mail (JunimoKart)`, and more for the home machine's name and description, the chat message and, only when they are first shown by the game, the Qi order and the jukebox. Send me all of those lines. No text of the game you saw says "Junimo Kart" any more. The home machine opens the nonogram: tell me what happens |

Result: all tests passed (1 to 29, including 17b).

#### Not verified before writing the code (part 6b)

- That Junimo Kart in version 1.6.15 does what the old copy of its code does: the letter only if `hasOrWillReceiveMail("JunimoKart")` is
  false, and the message to the players every time. The code I read is from before 1.6.
- `Game1.multiplayer.globalChatInfoMessage("JunimoKart", playerName)`: that the name and the arguments are those of 1.6.15 (the arguments I
  read were cut). If the build fails here, send me the error.
- The order of the tracks: it comes from an old copy of the kart's code (level 1 EarthMine, 2 FrostMine, 3 slime or whale, 4 ghost, 5 mushroom or tribal, 6 nightTime, silence on the map and in the ending). The kart has two more paths (a perfect first level goes to "Upper_Ambient", a second level done in 60 seconds or less skips to the ghost ship) which depend on lives and time, so they aren't in the mod: a run always has 6 levels. That "none" is silence for `changeMusicTrack`.
- The credits have no "press any button" line, because that text was not approved. Tell me if it is needed.

## Step 6c-1: Endless Mode

What it does: Endless Mode is a run of random puzzles of the levels 1 to 6 (all with the same chance, none twice in a run, the name hidden until
the puzzle is solved). Each solved puzzle gives 5 points for each cell (width x height), and the 10th, 20th, 30th... puzzle of the run gives double.
The score starts at 0 in each run, and the best score of the save is kept. A title screen ("Endless Mode", "Best: N", Start) comes first. Esc
asks "Leave this puzzle?"; leaving ends the run. The music is the one of the 8 levels of Junimo Kart, changing every 5 puzzles, with bonus
tracks from 40,000 and 45,000 points. The machine's Endless Mode and `debug minegame infinite` open it.
Preparation: build the mod, start a save and close every menu. The commands are typed in the SMAPI console. Start with `nonogram_endless clear`.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 83 passed, 0 failed |
| 2 | Run `nonogram_endless clear` | The log says "The best Endless Mode score was erased." and "The best Endless Mode score of this save is 0." |
| 3 | Run `nonogram_open endless` | A dark screen with "Endless Mode" big in the middle, "Best: 0" under it and a "Start" button with a gold outline. No music. The log says "An Endless Mode run starts at puzzle 1, with 0 points (best score of this save: 0)." |
| 4 | Press Esc | The screen closes at once, with no question. Run the command again |
| 5 | Click Start with the mouse (other runs: Enter, the mark buttons) | The puzzle shows. The top says "Score: 0" with "Best: 0" to its right, in smaller letters, and no name of the puzzle. The music of the first level (EarthMine) plays. The log has a line "[test] Music: ..." |
| 6 | Solve the puzzle and press Finish | The line says "Solved! - <name> - +N". N is 5 times the cells: for a 10 x 10 puzzle it is 500. The top changes to "Score: N" and "Best: N". The log says "[test] Endless Mode: puzzle 1 gave N points, the score is N and the best is N." |
| 7 | Press Restart and solve the same puzzle again | The marks clear, and the score does not change (the puzzle counts once) |
| 8 | Press Continue | A different puzzle (no title between the puzzles). The score stays at the top |
| 9 | Press Esc, Leave. Then run `nonogram_endless` | The log says "The best Endless Mode score of this save is N." (the same N) and the log has "[test] The Endless Mode run ended: score N, 1 puzzles solved." |
| 10 | Run `nonogram_open endless` again | The title says "Best: N". Click Start: the top says "Score: 0" (a new run) and "Best: N" |
| 11 | Run `nonogram_open endless 0 9` and click Start. Solve the puzzle (it is number 9), Continue, and look at the top of the next puzzle (number 10) | At number 10 the top has "Double points!" in green under the score. After you solve it the line says "Solved! - <name> - +M" with M 10 times the cells (the double of 5 per cell). In number 9 and in number 11 there is no "Double points!" |
| 12 | Run `nonogram_open endless 39800 1`, click Start, then solve the puzzle (any puzzle of 40 cells or more brings the score to 40,000 or more; if it is smaller, Continue and solve the next one) | Before the solve the music is EarthMine; after it the score is 40,000 or more and, at the next puzzle (Continue), the track changes to "tribal" (the log has "[test] Music: ..." with it) |
| 13 | Run `nonogram_open endless 44800 1` and solve one puzzle of 40 cells or more, then Continue | The track changes to "Upper_Ambient" (the wind) |
| 14 | Run `nonogram_open endless 0 6` and click Start | The first puzzle is the 6th of the run and plays FrostMine. Then run `nonogram_open endless 0 15`: puzzle 15 plays junimoKart_whaleMusic; solve it and press Continue: puzzle 16 plays junimoKart_ghostMusic |
| 15 | Run `nonogram_endless clear` and check `nonogram_endless` | The best score is 0 again |
| 16 | Run `debug skullkey`, `debug time 1400`, `debug warp Saloon`, go to the machine, use it and choose Endless Mode (the second option) | The title screen of Endless Mode shows. Esc leaves |
| 17 | Run `debug minegame infinite` | The same title screen |
| 18 | Play 12 puzzles one after the other (use `nonogram_open endless` and solve them), and watch that no puzzle comes twice | Different puzzles each time, and the game stays smooth. The sizes vary from level 1 to level 6 |
| 19 | Press Esc during a puzzle and choose Stay, then Leave | Stay goes back to the puzzle with the score unchanged; Leave ends the run (the log has the "Endless Mode run ended" line) |
| 20 | Close the game from the window while a puzzle is open (or use `debug`/Alt+F4) and load again, then run `nonogram_endless` | The best score is the one kept at the last solved puzzle |

Result: all tests passed (1 to 20).

#### Not verified before writing the code (part 6c-1)

- That the cues `Upper_Ambient`, `tribal` and `nightTime` play in the game's own music list (the log shows what `changeMusicTrack` was asked); `Upper_Ambient` is the one from the old copy of the kart's code, with the wiki's description "wind and dripping water".
- That Mr. Qi's order counts the score of this mode: this comes in step 6c-2.

## Step 6c-2: the board of scores and Mr. Qi's order

What it does: when an Endless Mode run ends (Esc then Leave, or the game closing the screen) with more than 0 points, the score goes to the board
of Junimo Kart (the team's list of scores, the one the villagers are on) and every active special order which counts Junimo Kart scores is
told (Mr. Qi's "Let's Play A Game": 50,000 points; the order keeps the highest single run, it does not add runs). If the score is higher than every
score on the board, the game's message "JunimoKartHighScore" is sent to the players. If the board is empty the villagers' scores are put in first
(Lewis 50000, Shane 25000, Sam 10000, Abigail 5000, Vincent 250, as Junimo Kart does). The title screen of Endless Mode shows "Endless Mode", "Best: N"
and then the 5 best lines as `#1 Name  50,000` (the first place in the prismatic color, your own line gold), then Start.
Preparation: build the mod, start a save and close every menu. Back up the save: tests 9 to 12 use debug commands which change the save.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 86 passed, 0 failed |
| 2 | Run `nonogram_open endless` | The title screen shows "Endless Mode", "Best: N", then five lines: `#1 Lewis ... 50,000`, `#2 Shane ... 25,000`, `#3 Sam ... 10,000`, `#4 Abigail ... 5,000`, `#5 Vincent ... 250`, then Start. The first line changes color all the time (prismatic). If the board was empty, the log says "The board of Junimo Kart was empty, so the villagers' scores were put in." |
| 3 | Press Esc at the title | The screen closes, and the log has no "Endless run registered" line (the run had 0 points) |
| 4 | Run `nonogram_open endless`, Start, solve one puzzle, Esc, Leave | The log says "The Endless Mode run ended: score N, 1 puzzles solved." and "Endless run registered: N points, new top of the board: no, special orders told: 0." (N is 5 times the cells) |
| 5 | Run `nonogram_open endless` again | Your line is on the board with your farmer's name (if N is more than 250 it is among the five), gold, in its place by score |
| 6 | Run `nonogram_open endless 60000 1`, Start, solve one puzzle, Esc, Leave | The log says "... new top of the board: yes ...", and "The message of the new top score was sent to the players." A message about a new high score of Junimo Nonogram may show in the chat: tell me what it says |
| 7 | Run `nonogram_open endless` | Your line is #1 and it is prismatic (the first place color wins over gold), with the number above 60,000, and Lewis is #2 |
| 8 | Name test: look at a line whose name is long (if you have a farmer name of 15 letters or more, your line) | The name is cut so that the lines stay in the block and the numbers on the right keep aligned |
| 9 | Run `debug walnut 100` and then `debug specialorder QiChallenge3` | The log of the game says the order was added (if it doesn't, tell me what it says). `debug qiboard` shows "Let's Play A Game" among the Qi challenges: close it |
| 10 | Run `nonogram_open endless 49900 1`, Start, solve one puzzle (it gives at least 100 points when it has 20 cells or more, if it has fewer, Continue and solve the next one), then Esc and Leave | The log says "... special orders told: 1." (the order is active) |
| 11 | Open the journal (`F`, the quest log) and look at the order "Let's Play A Game", or run `debug qiboard` | The progress is at least 49,900 of 50,000 (it has not reached 50,000 yet if the points of the puzzle were less than 100) |
| 12 | Run `nonogram_open endless 49000 1`, Start, solve puzzles until the score goes over 50,000, then Esc and Leave. Then `debug qiboard` | The order says it is complete (or ready to collect: the reward is 20 Qi Gems, which you take at the board of the Walnut Room). Tell me what the screen shows |
| 13 | Close a puzzle of Endless Mode by closing the game window with a score above 0, then start again and run `nonogram_open endless` | The board has the score of that run (the score is registered when the game closes the screen) |
| 14 | Use the Saloon machine (Endless Mode, as in 6c-1 test 16) | The same title screen, with the same board |

Result: all tests passed (1 to 14).

#### Not verified before writing the code (part 6c-2)

- The names `Game1.player.team.junimoKartScores` (with `GetScores()` and `AddScore(name, score)`) and `onJKScoreAchieved` of the special orders are from a copy of the game from before 1.6. If the build fails here, send me the error. If the board or the order doesn't change in the log of tests 4 and 10, send me the log.
- That `GetScores()` gives the scores in any order (the mod sorts them itself), and that the board keeps more than 5 scores (the game's way of cutting is not known).
- That the message "JunimoKartHighScore" exists in 1.6.15 with the same name.

## Step 6c-3: Free Mode and the achievement (tested, passed)

What it does: Free Mode is a list of all the 828 puzzles. For each level from 1 to 6 there is a title ("Level 1"...) and under it the puzzles by name. Each line has the name, the size of the grid (width x height) and
three columns P, E and F (Progress, Endless, Free): a Stardrop shows in the column of each mode where that puzzle was solved. The top has "Free Mode" and "Done: N / 828"
(the puzzles solved in any mode). A puzzle chosen opens; Continue or Leave comes back to the list. The list has no score and nothing of a puzzle left halfway is kept. The
achievement "Nonogram Master" is given when all 828 puzzles were solved, in any mode. The list has two tabs, "All" (the whole list) and "To do" (only the puzzles not solved in any mode, with no columns P E F), chosen with Left and Right, or a click. (The third option of the machine, "Free Mode", is step 6c-4; the list also opens by the command.)
Preparation: build the mod, start a save and close every menu. Back up the save: tests 15 to 19 change the marks and the achievement. The commands are typed in the SMAPI console.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 98 passed, 0 failed |
| 2 | Run `nonogram_done reset` | "All the marks were erased and the achievement was taken away." and "... in any mode: 0 of 828. Achievement: False." |
| 3 | Run `nonogram_open free list` | A dark screen: "Free Mode" at the top, "Done: 0 / 828" under it, the letters P, E and F over three columns, two tabs on the left of that line ("All", chosen, with a gold border, and "To do" in dim letters), and the list below. The first line is "Level 1" (gold, with a line under it), then the puzzles of level 1 by name (Explosive Ammo, Light Switch...), each with the size of its grid in dim letters (like "10 x 8", width x height) and no Stardrop. The first puzzle has a gold border. A scroll bar is on the right. No music |
| 4 | Press the down and up arrows (or W and S) once each; then hold down for 3 seconds | The border moves one puzzle at a time, and it jumps over the title "Level 2" when it passes the end of level 1. Held, it moves after a short pause and then at a steady pace. The list moves when the border reaches the edge, and the title of a level comes into view with its first puzzle |
| 5 | Press Page Down, Page Up, End and Home (the gamepad: LB, RB, LT and RT) | A page moves the border by as many lines as the screen shows. End goes to the last puzzle of the list (level 6, the last name) and shows the end of the list. Home goes back to the first. The scroll bar's thumb follows |
| 6 | Turn the mouse wheel up and down over the list | The list scrolls three lines for each notch, and the border stays inside the lines shown |
| 7 | Move the mouse over the lines, then drag the scroll bar's thumb, then click on the empty part of the bar above and below the thumb | The line under the mouse gets the border (a title doesn't). Dragging moves the list. A click above or below the thumb moves one page |
| 8 | Choose a puzzle with the arrows and press Enter (also try Y, A or X on a gamepad) | The puzzle opens in the usual screen, with "Free Mode" at the top and music of the test screens. No name before it is solved |
| 9 | Press Esc, then Leave | The list comes back, on the same line, silent. The top still says "Done: 0 / 828" |
| 10 | Open a puzzle with a click, solve it and press Finish | "Solved! - name". The log says "Free Mode: name is marked as solved in Free Mode (1 of 828 solved in any mode)." |
| 11 | Press Continue | The list comes back on the same line, with a Stardrop in the column F of that puzzle only, and the top says "Done: 1 / 828" |
| 12 | Press Esc in the list | The list closes at once, with no question |
| 13 | Run `nonogram_open endless`, click Start, solve one puzzle (note its name from the line "Solved! - name"), Esc, Leave. Run `nonogram_open free list` and look for that name | The puzzle has a Stardrop in the column E. The top counts it in "Done: N / 828". (Repeat in Progress Mode with `nonogram_open progress run`: the first puzzle gets the Stardrop in column P) |
| 14 | A puzzle with a long name | The name is cut so that it doesn't touch the size column. Open two puzzles and check that the size on the list is the size of the grid of the puzzle (count the columns and rows) |
| 15 | Run `nonogram_done almost` | The log says the one left is the first of the list (level 1). `nonogram_open free list`: "Done: 827 / 828" and every puzzle but the first has a Stardrop in the column F. The log of the command: "Solved in Free Mode: 827" |
| 16 | In the list the first puzzle is already chosen (the only one without a Stardrop). Open it, solve it and press Finish | The achievement window of the game shows "Nonogram Master". The log says "[test] The achievement for every puzzle was given." The top: "Done: 832 / 828" |
| 17 | Open the Collections tab of the menu, and look at the achievements (the Achievements tab) | "Nonogram Master" is there with the description "Solve every puzzle of Junimo Nonogram." (and before test 16 it showed with the pale star) |
| 18 | Solve the same puzzle again, and run `nonogram_done` | The achievement does not show again. "Achievement: True" |
| 19 | Run `nonogram_done reset`, then `nonogram_open free list` | "Done: 0 / 828" and no Stardrop. `nonogram_done` says "Achievement: False" |
| 20 | Resize the window while the list is open (or switch to the window mode and back) | The list is placed again and no line is lost; the chosen line stays in view |
| 21 | With the gamepad: D-pad, LB/RB, LT/RT, A/X/Y and B in the list and in the puzzle | They work as in the table of controls (MOD_DETAILS, section 6) |
| 22 | Run `nonogram_done reset`, then `nonogram_open free list`. Press the right arrow (the gamepad: D-pad right) | The tab "To do" gets the gold border, the letters P E F go away, and the list shows all 828 puzzles with "Level 1".. titles; the name has more room and the sizes are at the right edge. The top says "Done: 0 / 828" in both tabs. Press the left arrow: back to "All" with P E F |
| 23 | Click on "To do" and then on "All" with the mouse | Each click changes the tab. Going back to "All" shows the list where you left it (same line, same place) |
| 24 | In "All" solve a puzzle (open it, Finish, Continue), then press the right arrow | The puzzle you solved is not in "To do" and its level title is still there (the other puzzles of the level remain). "Done: 1 / 828" |
| 25 | In "To do" choose a puzzle in the middle of the screen, open it, solve it and press Continue | The list comes back without that puzzle, and the chosen line is the next puzzle, at the same height of the screen. If you press Esc, then Leave, instead (without solving), the puzzle is still there and still chosen |
| 26 | Run `nonogram_done almost`, then `nonogram_open free list` and go to "To do" | The tab shows one puzzle only: the first of the list, with the title "Level 1", and nothing else. The Stardrops in "All" are as before |
| 27 | Solve that puzzle from "To do" and press Continue | The achievement window shows (as in test 16). The list comes back to the tab "To do" with no lines and the text "Everything is done!" in the middle; the arrows, Page Up/Down, Home and End do nothing wrong (no error in the log) and Esc leaves |
| 28 | Run `nonogram_done reset`; open the list, press the right arrow, and scroll with the wheel, the bar and Page Down | The tab "To do" scrolls like "All" (same controls). Resize the window with the tab "To do" on: it is placed again with no lost line |

Result: all tests passed (1 to 28).

#### Not verified before writing the code (part 6c-3)

- That the Stardrop is the object `(O)434` of the game and that `ItemRegistry.GetDataOrErrorItem` gives its texture and rectangle: the ID is from two lists of items of the game; the drawing is the one thing to look at in test 11.
- That `Data/Achievements` takes the text "name^description^true^-1^-1" in 1.6.15 as it did before, and that `Game1.getAchievement(930100)` works for it: the same way Moonlit Confections does it.
- That the list is fast with its 838 lines (only the ones shown are drawn). Tell me if scrolling stutters.

## Step 6c-4: Free Mode in the machines (tested, passed)

What it does: the question of the Junimo Kart machines gets a third answer, "Free Mode", between "Endless Mode" and "Exit". It shows in the same machines and at the same time as Endless Mode: in the Saloon once you have the Skull Key (the question is the same one the Kart had, with the title "Junimo Nonogram"), and in the arcade system of the farm. Choosing it opens the list of Free Mode; Esc in the list goes back to the game.
Preparation: build the mod and start a save. The commands are typed in the SMAPI console. Use `nonogram_done reset` first if you want an empty list.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 100 passed, 0 failed. At the start of the game the log has no warning about "the question of the Junimo Kart machines" |
| 2 | Run `debug skullkey`, `debug time 1400` and `debug warp Saloon`, walk to the machine and use it | The box "Junimo Nonogram" has five answers in this order: Progress Mode, Endless Mode, Free Mode, Change Keys (added in step 8), Exit. "Free Mode" is written like the list's title |
| 3 | Choose Free Mode | The list of Free Mode opens (title "Free Mode", "Done: N / 828", the tabs "All" and "To do", no music). The log has no line "Junimo Kart was replaced with the nonogram" |
| 4 | Press Esc in the list | You are back in the Saloon, you can walk. Use the machine again: the same five answers |
| 5 | Choose Progress Mode (or the resume question), leave it with Esc and Leave; then Endless Mode: the title screen, Esc | Both work as before. Choose Exit: the box closes and nothing else happens |
| 6 | Choose Free Mode, open a puzzle, solve it, press Finish and Continue, then Esc and use the machine again, Free Mode | The puzzle you solved has the Stardrop in the column F, and the count on the top went up by one |
| 7 | With the gamepad choose Free Mode with the A button; with the keyboard with Enter (and with a click) | The three ways open the list |
| 8 | Use the Journey of the Prairie King machine of the Saloon | Its question has only its own answers (Continue / New Game / Exit, or it just starts). "Free Mode" does not show there |
| 9 | If the save has the arcade system of the farm (the prize letter of Progress Mode, tests 13 to 15 of step 6b), put it down and use it | The same five answers, and Free Mode opens the list |
| 10 | (If the save has no Skull Key) use the machine before `debug skullkey` | The game's own message that the machine is out of order. No question and no Free Mode |

Result: all tests passed (1 to 10).

#### Not verified before writing the code (part 6c-4)

- That the Saloon of 1.6.15 and the arcade system of the farm make their question the way the 1.6 code I read does (the code is from a decompiled 1.6 of the game, not from 1.6.15 itself). Tests 2 and 9 show it.
- That the box with answers is made by the constructor `DialogueBox(string, Response[], int)` for this question: if the question shows with only three answers, tell me and send the log.

## Step 8: "Change Keys" screen (tested, passed)

What it does: the player can choose the key and the gamepad button of four actions: Contains, Does not contain, Finish and Leave. The screen opens with the button "Keys" of the question about a saved Progress Mode run, and of the title screen of Endless Mode. If another action already has the key or button, the two swap. The choices are kept in each save, and only what was changed.
Preparation: build the mod and start a save. `nonogram_open keys` opens the screen alone (over a dark screen, with no music); Done leaves. By default the keys are the game's: C (use tool) for Contains, X (action) for Does not contain, Enter for Finish and E (menu) for Leave; on the gamepad X, A, Y and B.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 104 passed, 0 failed (it was 103 before step 6d) |
| 2 | Run `nonogram_open keys` | The screen "Change Keys" with a text of how to use it, the columns "Keyboard" and "Gamepad", four lines (Contains, Does not contain, Finish, Leave) with the keys of the game and X, A, Y, B, and the buttons "Reset" and "Done". The first line has a gold border. The help line at the bottom says "Esc or B: back." |
| 3 | Press down four times, then right, then left, then up. Do the same with the D-pad of the gamepad | Down goes through the four lines and then to "Reset", and from there it wraps to the first line. Right on "Reset" goes to "Done", and left goes back. Up on "Reset" or "Done" goes to the last line, and up on the first line goes to "Reset". The mouse over a line or a button chooses it too |
| 4 | Choose "Contains" and press Enter. Wait a moment | The line says "Press a key or a gamepad button... Esc cancels." in green, in place of the key and the button. Press Esc: the line shows its key again and nothing changed |
| 5 | Choose "Contains", press Enter, then press the Q key | The line shows Q, and under the buttons: "Contains is now Q." in green. Do the same with the gamepad (A on a line, then press LB): the column Gamepad shows LB |
| 6 | Choose "Does not contain", Enter, then press Q (the key Contains has now) | "Does not contain and Contains swapped keys." The line of Does not contain shows Q and the one of Contains shows the key Does not contain had (X). Do the same with a gamepad button which another line has: the two swap |
| 7 | Choose a line, Enter, then press Esc, W (or the key which moves up), the D-pad, and Start | Esc cancels. The others are refused with "That key can't be used." or "That button can't be used.", the line keeps waiting, and nothing is given |
| 8 | Click a line with the mouse, then press a key | The click starts the waiting and the key is given, as with Enter. The click which started it is not taken as the key |
| 9 | Press Reset | All lines go back to the keys of the game (C, X, Enter, E and X, A, Y, B) and the text says "Back to the game's own keys." Press Done: the screen closes (the test command leaves the game) |
| 10 | Run `nonogram_open keys`, give Contains the key Q and Leave the key P, press Done. Open a puzzle with `nonogram_open progress` | In the puzzle, Q marks "contains" and C does nothing. P opens the question "leave?" and Esc opens it too |
| 11 | Quit to the title and load the same save again. Run `nonogram_open keys` | Contains is still Q and Leave is still P: the choices are in the save. Another save of yours has the game's keys |
| 12 | Run `nonogram_progress clear`, then `nonogram_open progress run`, solve the first puzzle (Finish, then Continue), press Esc and Leave. Run `nonogram_open progress run` once more | The question "Continue your run?" has three buttons: Continue, Start over and Keys. Left and right choose them, and so does the mouse |
| 13 | Choose "Keys" (Enter or a click) | The screen "Change Keys" opens. Change something and press Done: the question about the run is back with "Keys" chosen, and Continue still works |
| 14 | Run `nonogram_open endless` | The title screen has the buttons "Start" and "Keys" side by side, under the board. Left and right choose; Keys opens the screen, and Done goes back to the title screen. Start begins the run |
| 15 | On both, press Esc on the question or the title | The question and the title still leave with Esc as before. Esc in the screen of the keys goes back to it, not out of the game |
| 16 | With the gamepad: choose a line with up and down, A to wait, then press a button; B goes back | It works as with the keyboard. The A which chose the line is not taken as the button |
| 17 | Resize the window (or change the size in the options of the game) with the screen open | The text, the lines and the buttons are placed again with no overlap |

| 18 | `debug skullkey`, `debug warp Saloon`, use the machine | The question has five answers: Progress Mode, Endless Mode, Free Mode, Change Keys, Exit |
| 19 | Choose "Change Keys" | The screen "Change Keys" opens by itself, with no puzzle behind it and no music. The log has no line "Junimo Kart was replaced with the nonogram" |
| 20 | Change a key, press Done (or Esc, or B on the gamepad) | You are back in the Saloon and can walk. Use the machine again: the same five answers, and the key you changed is still changed (open a puzzle to see it) |
| 21 | If the save has the arcade system of the farm, use it | The same five answers, and "Change Keys" opens the screen |
| 22 | Choose Free Mode, Progress Mode and Exit | They work as before (Free Mode opens the list, Exit only closes the box) |

Result: all tests passed (1 to 22).

#### Not verified before writing the code (step 8)

- That `Farmer.modData` accepts the keys of `ModDataKeyStore` like the other stores of the mod (the same calls are used), and that a swapped key is seen at once by the puzzle (tests 6 and 10).
- That a gamepad button pressed while waiting is not also seen as a key (the game can send a key for a button): test 16.

## Step 6d: no puzzle with nothing to cross (tested, passed)

What it does: the scan of the sprites leaves out a puzzle where the lines with the clue 0 (which start crossed out) already take every cell which is not filled in the answer, so all that is left is to fill every empty cell, with no logic. It is done in two parts: the scan now makes the check, and the pool (`assets/puzzles.json`) is made again from a new scan. `nonogram_pool check` tells if any puzzle of the pool is still like that.
Preparation: build the mod and load a save.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 104 passed, 0 failed |
| 2 | Run `nonogram_pool check` with the pool you have now | The log says how many puzzles were built and how many have "nothing to cross", with a line for each (name and id). Send me the list |
| 3 | Run `nonogram_scan` | The summary has a new line "nothing left to cross: N" (N is how many sprites are left out for this), and the line "accepted" is lower than in the last scan by about that much. The file `scan-result.json` is written in the mod folder. Send it to me |
| 4 | (With the new `assets/puzzles.json`, 828 puzzles: level 1: 38, 2: 82, 3: 116, 4: 150, 5: 202, 6: 240) Run `nonogram_pool` and then `nonogram_pool check` | "The pool has 828 puzzles" with those counts, and the last line says "Built 828 of 828 puzzles in ... ms (0 failed, 0 with nothing to cross)" |
| 5 | Run `nonogram_open free list` | "Done: 0 / 828", and none of these is in the list with the old cut: Eye Patch, Cork Bobber, Combined Ring, Sandstone (Outlet is in level 1 and Art Photo 2 is in level 2, each cut in another way) |
| 6 | Run `nonogram_open progress run` and `nonogram_open endless` and solve a puzzle in each | Both start and play as before |
| 7 | If you had a saved Progress Mode run with a puzzle which left the pool, open the Progress Mode of the machine | The run starts from zero (the log says the saved run doesn't match the pool) |

Result: all tests passed (1 to 7).

## Step 9: final docs and texts (finished, not tested)

What it does: the texts of the game were read phrase by phrase and three were changed (the message of a wrong puzzle, the line of the credits about the pictures, and three lines of the "Change Keys" screen); the README, the docs, the manifest (it needs SMAPI 4.5.2) and the license (MIT) were finished. The tests below only look at what changed. The author decided not to run them and closed the step as finished.
Preparation: build the mod and load a save.

| # | Do this | Expected |
|---|---------|----------|
| 1 | Build the mod and run `nonogram_test` | The build passes and the log says 104 passed, 0 failed |
| 2 | Look at the SMAPI lines when the game starts | "Junimo Nonogram 1.0.0 by br93" is in the list of mods, with no warning about the version of SMAPI |
| 3 | Run `nonogram_open progress cross`, mark one cell with the wrong mark and press Finish | A red text: "Not quite right yet. Fix it and press Finish again, or restart." |
| 4 | Run `nonogram_open progress run skip`, solve the puzzle (the last of the run) and press Finish, then Continue | The credits show "Every picture came from Stardew Valley itself." between "You solved all 30 puzzles!" and "Thank you for playing." |
| 5 | Run `nonogram_open keys` | The title of the screen is "Change Keys" |
| 6 | Choose "Does not contain", Enter, then press the key Contains has now | The text says "Does not contain and Contains swapped keys." |
| 7 | Press Reset | The text says "Back to the game's own keys." |

Not tested by me, only read: the README, the `LICENSE` and `docs/MOD_DETAILS.md` against the code (every file and name in it exists; the last section lists the console commands).

Result: not tested. The author closed the step, and with it the whole work, as finished.
