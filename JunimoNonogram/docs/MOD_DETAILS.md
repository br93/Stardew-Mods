# Junimo Nonogram: details

This file describes the mod as it is planned for version 1.0.0. Nothing of the game is built yet, and this file will be
checked against the code as each part is built. In-game text is in English.

## Contents

1. [What the mod does](#1-what-the-mod-does)
2. [The machine](#2-the-machine)
3. [The nonogram](#3-the-nonogram)
4. [The puzzles](#4-the-puzzles)
5. [Rewards and marks](#5-rewards-and-marks)
6. [Controls](#6-controls)
7. [What the mod keeps in the save](#7-what-the-mod-keeps-in-the-save)
8. [Planned](#8-planned)

## 1. What the mod does

When you play Junimo Kart in the Stardrop Saloon (or on the portable machine of the farm), a nonogram opens instead.
The rewards and marks of Junimo Kart are the same. Journey of the Prairie King isn't changed.

## 2. The machine

- The Skull Key is still needed, as in Junimo Kart.
- The machine asks for Progress Mode or Free Play, as it asks for Progress Mode or Endless Mode.
- The portable machine opens the nonogram too.
- Game time is paused while the nonogram is open.

## 3. The nonogram

- A grid with number clues for each row and column. Mark each square as "contains" or "does not contain".
- **Finish** checks the grid. Every square must be marked and right. If something is wrong, the game says so and
  suggests resetting the puzzle. It doesn't say where, or how many.
- There is no penalty, no timer and no lives.
- Leaving with Esc (or the cancel button), in any puzzle, restarts the whole sequence.
- The clues of a finished row or column fade, which shows only that the count closed, not that it is right.
- When a puzzle is solved, its squares take the colors of the picture and its name shows.

## 4. The puzzles

30 hand-made pictures (items of the game, Junimos and creatures, things of the town), with colors, each of which can be
solved by logic, without guessing.

**The files.** One JSON file for each puzzle, and the name of the file is its id:

```json
{
  "name": "Parsnip",
  "palette": { "g": "#5fae46", "w": "#f1e3b4", "c": "#d9c48a" },
  "rows": [".g.g.", "..g..", ".www.", ".www.", ".wcw.", "..w..", "..w..", "..c..", "..c..", "..c.."]
}
```

- `rows` has one line of text for each row of the grid. A `.` is an empty square, and any other letter is a filled
  square which takes the color of that letter in `palette` when the puzzle is solved.
- The clues aren't in the file: the mod works them out from the picture when it loads it.
- **Puzzles of the player.** The player can add or change pictures by putting files in a folder of the mod. They show
  only in Free Play; Progress Mode always uses the 30 of the mod.
- **A puzzle is refused** (and the SMAPI log says why) if the file can't be read, the picture is empty or all filled,
  a color isn't in the palette, the line solver can't finish it (it would need guessing), or it is larger than
  25×25. There is no scrolling or zooming.

Six levels of five puzzles: two of the smaller grid and three of the larger. Width × height, up to 25×25.

| Level | Smaller grid (×2) | Larger grid (×3) |
|---|---|---|
| 1 | 5×5 | 5×10 |
| 2 | 8×8 | 10×10 |
| 3 | 10×15 | 12×15 |
| 4 | 15×15 | 15×20 |
| 5 | 20×20 | 20×25 |
| 6 | 22×25 | 25×25 |

## 5. Rewards and marks

- **Progress Mode** (the six levels): the same reward and mark as beating Progress Mode in Junimo Kart (the letter
  `JunimoKart` with the arcade machine, the next day).
- **Free Play** (any puzzle): each solved puzzle gives 4 points for each square of its grid. The points count for
  Mr. Qi's special order "Let's Play A Game" (50,000 points in 7 days).

The names and the checks of the game for these are in the design document, with what isn't verified yet.

## 6. Controls

Mouse, keyboard and gamepad. By default they follow the options of the game.

| Action | Mouse | Keyboard | Gamepad |
|---|---|---|---|
| Contains | Left click | Use tool button (C) | X |
| Does not contain | Right click | Action button (X) | A |
| Move | Mouse | Arrows or WASD | D-pad or stick |
| Leave | | Cancel button (Esc) | B |

A "Change keys" screen lets you choose others. The choices are kept in each save.

## 7. What the mod keeps in the save

All in the save of the player (`modData`), under the key prefix `br93.JunimoNonogram/`. There are no settings files.

## 8. Planned

Everything above. Nothing of the game itself has been built yet.
