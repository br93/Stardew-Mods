# Junimo Nonogram: details

This file describes the mod, version 1.0.0. It was checked against the code in the last step of the work (every file and
name it mentions is in the code). In-game text is in English.

## Contents

1. [What the mod does](#1-what-the-mod-does)
2. [The machine](#2-the-machine)
3. [The nonogram](#3-the-nonogram)
4. [The puzzles](#4-the-puzzles)
5. [Rewards and marks](#5-rewards-and-marks)
6. [Controls](#6-controls)
7. [What the mod keeps in the save](#7-what-the-mod-keeps-in-the-save)
8. [How it was built](#8-how-it-was-built)
9. [Where the code is](#9-where-the-code-is)
10. [Console commands](#10-console-commands)

## 1. What the mod does

When you play Junimo Kart in the Stardrop Saloon (or on the portable machine of the farm), a nonogram opens instead.
The rewards and marks of Junimo Kart are the same. Journey of the Prairie King isn't changed.

## 2. The machine

- The Skull Key is still needed, as in Junimo Kart.
- The question of the machine has five answers: Progress Mode, Endless Mode, Free Mode, Change Keys and Exit (Free Mode and Change Keys sit between Endless Mode and Exit; it shows in the same machines and at the same moment as Endless Mode, that is, in the Saloon once the player has the Skull Key, and in the arcade system of the farm).
- The portable machine opens the nonogram too.
- Game time is paused while the nonogram is open.

## 3. The nonogram

- A grid with number clues for each row and column. Mark each square as "contains" or "does not contain".
- **Finish** checks the grid. Every square must be marked and right. If something is wrong, the game says so and
  suggests resetting the puzzle. It doesn't say where, or how many.
- There is no penalty, no timer and no lives.
- Leaving with Esc (or the cancel button), in any puzzle, restarts the whole sequence.
- The clues of a finished row or column fade, which shows only that the count closed, not that it is right. A single number fades as soon as its block of stars is closed by crosses (or the edge) and the numbers before it are settled too.
- When the stars of a row or column become what its clue says, its empty cells get crosses by themselves (only at that moment, so you can clear them), and lines whose clue is 0 start full of crosses.
- When a puzzle is solved, its squares take the colors of the picture and its name shows.

## 4. The puzzles

The 30 puzzles of the mod come from sprites of the game itself, read while the game runs. Nothing of the game is
copied into the mod. All kinds of assets can be used: objects, tools and weapons, monsters and animals, villagers,
and large items.

- **How a puzzle is made.** The mod takes the outline of a sprite: a square with a visible pixel is "contains", and a
  transparent one is "does not contain". The clues are worked out from that. When the puzzle is solved, its squares
  take the colors of the sprite.
- **Six levels of five puzzles**, ordered by difficulty: level 1 has the simplest outlines, and level 6 the most
  complex ones. The grid has the size of the sprite, up to 25×25. Larger sprites aren't used.
- **Only puzzles which can be solved by logic.** The line solver must finish the grid without guessing. A scan tool
  of the mod (a console command) goes through the assets, checks every outline, and writes to the log the id, the
  size, the number of filled squares and a difficulty note. The list of the 30 (`progress.json`) is made from that
  log.
- **A texture mod** that changes a sprite changes its puzzle. If the puzzle stops being valid, it is left out, and
  Progress Mode says so.

**No puzzles of the player.** The puzzles are only the 828 made from the sprites of the game: there is no folder for other pictures.

## 5. Rewards and marks

- **Progress Mode** (the six levels): the same reward and mark as beating Progress Mode in Junimo Kart (the letter
  `JunimoKart` with the arcade machine, the next day).
- **Endless Mode** (random puzzles of the six levels, none twice in a run): each solved puzzle gives 5 points for each cell of its grid
  (width × height), and the 10th, 20th, 30th... puzzle of the run gives double. The score starts at 0 in each run and shows at the top
  all the time, beside the best score of the save. Reaching 50,000 points is what Mr. Qi's special order "Let's Play A Game" asks
  (the order keeps the highest single run, and the score is told to it when the run ends).
- **Free Mode** (a list of all the 828 puzzles, by level and name): no points and nothing saved from a puzzle left halfway. Each line shows the size of the grid (like "10 x 8"), and a Stardrop
  in the column of each mode where it was solved (P for Progress, E for Endless, F for Free), and the top says how many were solved in any mode.
- **Achievement "Nonogram Master"** ("Solve every puzzle of Junimo Nonogram."): given when every one of the 828 puzzles was solved, in any mode or mixing them. It shows
  in the Collections tab from the start, with its name and description.

The score of an Endless Mode run goes to the board of the game and to the order of Mr. Qi when the run ends (see step 6c-2).

The names and the checks of the game for these are in the design document, with what isn't verified yet.

## 6. Controls

Mouse, keyboard and gamepad. By default they follow the options of the game.

| Action | Mouse | Keyboard | Gamepad |
|---|---|---|---|
| Contains | Left click | Use tool button (C) | X |
| Does not contain | Right click | Action button (X) | A |
| Move | Mouse | Arrows or WASD | D-pad or stick |
| Leave | | Cancel button (Esc) | B |
| List of Free Mode: up or down | Mouse wheel | Arrows or WASD | D-pad or stick |
| List of Free Mode: a page | Scroll bar | Page Up, Page Down | LB, RB |
| List of Free Mode: start or end | | Home, End | LT, RT |
| List of Free Mode: change the tab ("All" or "To do") | Click on the tab | Left, Right | D-pad left, right |
| List of Free Mode: open a puzzle | Click | Enter, or a mark button | Y, A or X |

A "Change Keys" screen lets you choose others for four actions: Contains, Does not contain, Finish and Leave, each with a key and a gamepad button. It opens with the answer "Change Keys" of the question of the machines (between Free Mode and Exit), and with the "Keys" button of the question about a saved Progress Mode run and of the title screen of Endless Mode (choose it with left and right, the mouse, or the mark buttons). Choose an action (up and down, or the mouse; left and right go between "Reset" and "Done"), press Enter, A or click, and then press the key or the gamepad button to give it. If another action already has that key or button, the two swap, and the line under the buttons says so. Esc cancels the waiting; Esc or B go back; "Reset" goes back to the game's keys; "Done" goes back. Esc always leaves, and it can't be given to an action. The keys which move the cursor, Start and the D-pad can't be given either. The mouse is not changed: the left button marks "contains" and the right one "does not contain". The choices are kept in each save.

## 7. What the mod keeps in the save

All in the save of the player (`modData`), under the key prefix `br93.JunimoNonogram/`. There are no settings files. So far it holds up to thirteen texts: the keys the player changed (`br93.JunimoNonogram/keys/contains/key`, `/pad`, and the same for `not-contains`, `finish` and `leave`; an action which was not changed has none), and the others: the puzzles solved in each mode (`br93.JunimoNonogram/done-progress`, `done-endless` and `done-free`, the ids of the puzzles split by tabs), and `br93.JunimoNonogram/progress`, the saved Progress Mode run (the format version, the next puzzle, and the 30 puzzles, split by tabs), and `br93.JunimoNonogram/endless-best`, the best Endless Mode score (one number).

## 8. How it was built

Built so far (step 2, tested; step 3, tested): when Junimo Kart opens, it is replaced with a test screen which shows the
mode and leaves with Esc.

Step 3, the logic (no screen yet): `NonogramPuzzle` keeps the answer, the clues and the player's marks (empty, "contains",
"does not contain"), and checks them (not finished, wrong or correct). `LineSolver` says whether a puzzle can be finished
by line logic alone. Both are allocated once per puzzle and don't allocate while playing. A puzzle is refused if it
is empty, uneven, bigger than 25 x 25, has other characters, or has no filled cell or no empty cell. The console command
`nonogram_test` runs the checks. Step 4a, drawing (tested): `PuzzleView` draws the panel, the grid, the clues, the marks and the highlight under the
cursor ("contains" is the star of the Special Items & Powers tab, cut out of the game's own sprite without the tab around it,
and "does not contain" is the X of the menu close button, also cut out without the button around it, both read from the game's own textures), with a cell size worked out to fit the window (when the screen opens and when the window changes size, never
while drawing). `TestPuzzles` has the plain shapes used by the tests. Step 4b, marking (tested, passed): `PuzzleController` keeps the cursor and does the marking (toggle, replace, drag) with no
code of the game, so it is tested by `nonogram_test`. The mouse, the keyboard and the gamepad all move the same cursor.
Holding a mark button paints the cells passed over. The input is read in `NonogramInput`: each tick it samples what the real keyboard, gamepad and mouse buttons hold (no allocation), and the minigame acts on the changes, because the game also sends keys and clicks for gamepad buttons. Step 4c (tested, passed): the puzzle keeps the number of empty cells and which rows and columns are done (updated only for the row and column of the cell changed), the Finish button is dim until no cell is empty, Restart clears the marks, the clues of done lines fade, and Esc, B or the menu key ask "Leave this puzzle?" first. `UiButton` draws the buttons and `GameTexts` holds the texts. Step 4d (tested, passed): `MinigameMusic` plays one of the four level tracks of Junimo Kart while the screen is open and puts the old track back; solving the puzzle locks the marks, fades them out while the cells of the picture take a color, and turns Finish into Continue. Step 5a and 5b (tested): `SpriteScanner` goes through every item type of the game, and also the farm animals, the buildings and the characters in the world (never anything from mods), cuts each sprite to its opaque pixels, keeps the ones line logic can solve and writes `scan-result.json` (only where each sprite is, never pixels). Console command `nonogram_scan`; it never runs while playing. Step 6a (tested, passed): `assets/puzzles.json` is the list of 841 puzzles (832 since step 6c-3, which took out the 9 of level 0, and 828 since step 6d), by level of difficulty (the numbers in the clues + the cells / 8) (made from the scan result by `tools/make_pool.py`, only where each sprite is); `PuzzlePool` reads one sprite when it is played, makes the grid and keeps the colors for the reveal, and checks that the sprite is still the one the scan saw. Commands `nonogram_pool [check]` and `nonogram_open <mode> pool [level]`. The thick lines of the grid follow `GridGroups`: groups as equal as possible, from 3 to 5 cells, bigger first (16 is 4 4 4 4). The cells of a puzzle come from the detail inside the sprite (`SpriteCut`: the dark pixels are "contains", with a lightness limit per sprite; the light pixels or the silhouette only if that can't be solved); the scan and the game use the same code, and the reveal shows the whole sprite. Step 6b (tested, passed): `ProgressRun` is a run of 30 puzzles (5 for each of 6 levels, drawn by `PuzzlePool.DrawProgressRun`, easiest first in each level, avoiding the last run's puzzles while the game is open); the machine's Progress Mode starts one. The screen shows the title of the level (2 s, any button skips it) and then the puzzle with "Level N" and 5 squares at the top and without the name of the puzzle (the name shows only after solving); Continue goes to the next puzzle; after the 30th, the credits show and any button leaves. The music follows Junimo Kart: silence on the title of a level and in the credits, and one track for each level (the mine, the frozen mine, slime or whale, the ghost ship, mushroom or lava, the sunset). Unlike Junimo Kart, Progress Mode saves the run each time a puzzle is solved (`RunProgressStore`: the 30 puzzles and the next one, in the data of the save): leaving keeps it, the machine asks "Continue your run?" (Continue or Start over) when a saved run exists, a saved run which doesn't match the puzzle list is erased, and solving the 30th erases it. Endless Mode will start from zero each time. The console command `nonogram_progress [clear|break]` shows, erases or breaks the saved run, for testing. The moment the 30th puzzle is solved the letter `JunimoKart` is queued for tomorrow (only if `hasOrWillReceiveMail` is false) and the message to the players is sent (every time), like Junimo Kart does. Everything else above is planned.

Every text of the game which names Junimo Kart says "Junimo Nonogram" instead. The mod does it when the game loads a text asset
(`OnAssetRequested` in `src/ModEntry.cs`, with the late edit priority so the texts added by other mods are changed too): it goes
through the text assets which can name the game: the `Strings` folder (where the machine's question box is, and where the name and the
description of the home machine, the Qi order "Let's Play A Game", the jukebox tracks and the message to the players are expected to be),
`Data/mail` (the letter, its title and its sender), `Data/Quests`, `Data/Events`, `Data/Festivals` and `Characters/Dialogue`, and replaces "Junimo Kart" (and, in `Strings` and
`Data/mail` only, the one-word form "JunimoKart" which the letter uses) with the name from `i18n` (`game.name`). The ids, the mail
flag `JunimoKart`, the names of the items and the names of the music cues don't change, because they aren't texts. A list is made only
when an asset has the name, so the other assets cost one scan when they load, and nothing while playing. Each place changed goes to the
SMAPI log ("The name of the game was changed in ..."), which is the list of where the game names Junimo Kart.

How the replacement works: a single Harmony patch (prefix) on Junimo Kart's own `tick` method. The game calls that method
only while Junimo Kart is open, so the mod does no work at all while the player does anything else (no event on every
tick, no check). On the first call, the patch unloads the kart, puts the nonogram as the current minigame and skips the
kart's tick. If the patch fails, it logs the error and lets the kart run normally. It also covers the portable machine
and the `debug minegame` commands.

Step 6c-1, Endless Mode (tested, passed): `EndlessRun` draws puzzles of levels 1 to 6 (levels 1 to 6) with the same chance each and none twice until all were played, and keeps the number of the puzzle, the score and the best score. `EndlessScore` has the points: 5 for each cell, double for the puzzles 10, 20, 30... of the run. The screen starts with a title ("Endless Mode", "Best: N" and a Start button, no music); then each puzzle shows "Score: N" and "Best: N" at the top (and "Double points!" under them in the double puzzles), the points are added the moment Finish says "Solved!" (the line shows "Solved! - name - +N"), and the best score is saved in the save at that moment if it was passed. Esc asks "Leave this puzzle?" like everywhere, and leaving ends the run: the next run starts from zero. There is no skip button, and a wrong Finish has no penalty. The music follows the 8 levels of Junimo Kart, changing every 5 puzzles (the mine, the frozen mine, the whale, the ghost ship, the slime, the mushroom grotto, the lava track "tribal" and the sunset), and from 40,000 points the track "tribal" plays and from 45,000 points "Upper_Ambient" (the wind of the secret level), until the run ends. Machine mode 2 and `debug minegame infinite` open it; the test command is `nonogram_open endless [start score] [number of the first puzzle]`, and `nonogram_endless [clear]` shows or erases the best score.

Step 6c-2, the board and Mr. Qi's order (tested, passed): `EndlessBoard` is the bridge to the board of Junimo Kart (`Game1.player.team.junimoKartScores`, the team's list of scores). When the Endless Mode run ends with more than 0 points (Leave, the game closing the screen), the score is added to the board under the farmer's name, and every active special order which counts Junimo Kart scores (Mr. Qi's "Let's Play A Game") is told with it (`onJKScoreAchieved`); a score above all the others also sends the game's message "JunimoKartHighScore" to the players. If the board is empty, the five villagers of Junimo Kart (Lewis 50000, Shane 25000, Sam 10000, Abigail 5000, Vincent 250) are put in when the screen opens. The title screen reads the board once and shows its 5 best lines as `#1 Name  50,000` under "Best: N" (first place prismatic, your own line gold, names cut when too long). The "Best" at the top is still your own record, kept in your save.

Step 6c-3, Free Mode and the achievement (tested, passed): `FreeListMinigame` is the list. `FreeListState` has its lines (for each level from 1 to 6, a title and the puzzles by name, ignoring the case) and where the player is (the chosen line, never a title; the first line shown), and is checked by `nonogram_test`. Only the lines which show are measured (a name too wide is cut once) and drawn, and nothing new is made while drawing. The mouse wheel, the arrows, Page Up/Down (LB/RB), Home/End (LT/RT), a click or a drag on the scroll bar, and pointing at a line with the mouse, all work; Enter, Y, A, X or a click opens the chosen puzzle. The puzzle opens in a `NonogramMinigame` which the list holds (the list has no music, the puzzle has the music of the test screens); Continue or Leave comes back to the list on the same line. Esc, or B, in the list leaves it at once. `PuzzleDoneStore` keeps which puzzles were solved in each mode in the data of the save; Progress Mode and Endless Mode mark the puzzle the moment it is solved, and Free Mode marks it when the screen says "Solved!". The Stardrop is read once from the item `(O)434` of the game. `NonogramAchievement` (id 930100, `Data/Achievements`) is given by `Game1.getAchievement` when the number of puzzles solved in any mode reaches the size of the pool. The list has two tabs: "All" and "To do". "To do" is made (a new `FreeListState` over the puzzles not solved in any mode, with its own cut names and sizes) each time the tab is chosen and each time a puzzle of it ends, so a puzzle just solved leaves the list and the chosen line goes to the next one (`FreeListState.Restore`); "All" is kept as it was left. "To do" has no columns of modes, and when empty it shows the line "Everything is done!". The test commands are `nonogram_open free list`, and `nonogram_done [almost|reset]`.

Step 6d, puzzles with nothing to cross (tested, passed): `NonogramPuzzle.HasNothingToCross` is true when every cell which is not filled in the answer is in a row or a column with the clue 0, that is, when the crosses the puzzle starts with already take all of them and what is left is to fill everything. `SpriteScanner` treats such a puzzle like one that line logic can't solve (it tries the next way to cut the sprite, and if none works the sprite is left out, counted as "nothing left to cross"). The pool was made again with `tools/make_pool.py` from the new scan: 828 puzzles (level 1: 38, 2: 82, 3: 116, 4: 150, 5: 202, 6: 240). Six puzzles of the old pool were like that (Outlet, Eye Patch, Cork Bobber, Combined Ring, Art Photo 2, Sandstone); Outlet and Art Photo 2 came back with another cut of the sprite, the other four left. `nonogram_pool check` also reports the puzzles of the pool which are like that.

Step 8, the "Change Keys" screen (tested, passed): `KeyBindings` (in `src/Run/`) keeps the key and the gamepad button of the four actions. It starts from the options of the game (the use tool button, the action button and the menu button, and X, A, Y and B on a gamepad, Enter for Finish), and keeps in the save only what was changed, through `IKeyStore` (the player's `modData`, or memory for the checks). Giving an action a key or a button which another has makes the two swap, as in Moonlit Confections. `NonogramInput` reads the keys of the actions from it each tick (arrays, nothing new is made). `KeysScreen` is drawn by the puzzle screen (the stage `Keys`) and reads the keyboard and the gamepad itself while a key is being chosen; the list of the keys held is made only then. The test command `nonogram_open keys` opens it alone, and so does the answer "Change Keys" of the machines (`MachinePatch` adds it with "Free Mode", and opens the screen for `MinecartGame_Keys`).

Step 6c-4, Free Mode in the machines (tested, passed): `MachinePatch` has two Harmony patches, both on the question of the Junimo Kart machines (in the code of the game: the question with the key `MinecartGame`, made by the tile action `Arcade_Minecart` of the Saloon, which needs the Skull Key, and by the arcade system of the farm). The first runs when a box with answers is made (the constructor of `DialogueBox`) and, if the question being asked has the key `MinecartGame` and has the answer `Endless`, puts the answer `Free` ("Free Mode", from the i18n) before `Exit`. The second runs when an answer is handled (`GameLocation.answerDialogueAction`) and, for `MinecartGame_Free`, opens the list of Free Mode in place of the kart. Nothing else is touched. If one of the two methods is not found at the start, the log warns and the machines keep two options.

## 9. Where the code is

All the code is in `src/`. Each folder is a namespace (`JunimoNonogram.Puzzle`, `JunimoNonogram.Screen` and so on), and the only file
which is not in a subfolder is the entry of the mod. The folders at the root of the mod are `assets/` (the list of puzzles), `i18n/` (the
texts), `docs/`, `tools/` (scripts which are not part of the mod) and `preview/` (drafts, never shipped).

| Folder | What is in it |
|--------|---------------|
| `src/ModEntry.cs` | The entry of the mod: the console commands, the new name of the game in the game's texts, the start of a run and its rewards |
| `src/Patches/` | `KartPatch`: the Harmony patch which takes Junimo Kart's place. `MachinePatch`: the two patches which add "Free Mode" and "Change Keys" to the question of the machines |
| `src/Puzzle/` | The logic of the nonogram, without a screen: `NonogramPuzzle` (cells, clues, check), `LineSolver`, `GridGroups` (the thick lines), `PuzzleController` (cursor and marking) |
| `src/Screen/` | The minigame screen: `NonogramMinigame` (split by subject in `.Input`, `.Actions`, `.Draw` and `.Layout`), `PuzzleView`, `UiButton`, `NonogramInput`, `KeysScreen`, `GameTexts`, `MinigameMusic` |
| `src/Run/` | Free Mode: `FreeListState` (the lines and the chosen line), `PuzzleDoneStore` (what was solved in each mode) and `NonogramAchievement`. Progress Mode: `ProgressRun` (the 30 puzzles and where the player is) and `RunProgressStore` (the saved run). Endless Mode: `EndlessRun` (the draw, the number, the score), `EndlessScore` (the points), `EndlessBestStore` (the best score) and `EndlessBoard` (the board of scores of the game and the special orders) |
| `src/Pool/` | Where the puzzles come from: `PuzzlePool` (the list in `assets/puzzles.json`), `SpriteCut` (a sprite becomes cells), `SpriteScanner` (the tool which makes the list) |
| `src/Testing/` | Only for testing the mod: `LogicSelfTest` (the `nonogram_test` command) and `TestPuzzles` |

## 10. Console commands

The mod adds seven commands to the SMAPI console. Five are for testing the mod and don't change how the game plays; they cost nothing while playing, because they are only registered when the game starts. `nonogram_scan` is the tool which makes the list of puzzles. Every command says how to use it when you type `help <name>`.

| Command | What it does |
|---|---|
| `nonogram_open` | Opens a puzzle, a whole Progress Mode run, Endless Mode, the list of Free Mode or the "Change Keys" screen, without Junimo Kart (`nonogram_open keys`, `nonogram_open free list`, `nonogram_open endless`, `nonogram_open progress run`) |
| `nonogram_progress` | Shows the saved Progress Mode run of this save; `clear` erases it |
| `nonogram_endless` | Shows the best Endless Mode score of this save; `clear` erases it |
| `nonogram_done` | Shows how many puzzles were solved in each mode; `almost` leaves only the first puzzle of the list undone; `reset` erases all the marks and the achievement |
| `nonogram_test` | Runs the checks of the logic (104) and writes the results to the log |
| `nonogram_pool` | Shows how many puzzles each level has; with `check` it builds all of them from the sprites and reports the failures and the puzzles with nothing to cross |
| `nonogram_scan` | Goes through the sprites of the game and writes `scan-result.json` in the mod folder, from which `tools/make_pool.py` makes `assets/puzzles.json` |
