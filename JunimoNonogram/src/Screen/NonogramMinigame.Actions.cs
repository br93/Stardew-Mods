using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;
using JunimoNonogram.Pool;
using JunimoNonogram.Puzzle;

namespace JunimoNonogram.Screen;

/// <summary>NonogramMinigame: what the buttons do (finish, restart, continue) and the change from one puzzle to the next.</summary>
internal sealed partial class NonogramMinigame
{
    /// <summary>The answer to the finish button. It does nothing while a cell is empty (the button is dimmed then).</summary>
    private void Finish()
    {
        if (this.solved)
        {
            this.Continue();
            return;
        }

        if (this.puzzle.EmptyCount > 0)
            return;

        // the end of the marking painting, if a mark button is still held
        this.controller.EndMark(CellState.Filled);
        this.controller.EndMark(CellState.Crossed);

        CheckResult result = this.puzzle.Check();
        if (result == CheckResult.Correct)
        {
            this.solved = true;
            this.reveal = 0f;
            this.ShowMessage($"{this.texts.Solved} - {this.puzzleName}", true);
            this.log("[test] Finish pressed: the puzzle is Correct.");

            // the run is told at once, so leaving early loses nothing: a puzzle is saved as solved, and the last one gives the rewards
            if (this.run is not null)
            {
                bool last = this.run.IsLast;
                if (!last || !this.rewardGiven)
                {
                    this.rewardGiven |= last;
                    this.onSolved?.Invoke(this.run, last);
                }
            }
        }
        else
        {
            this.ShowMessage(this.texts.Wrong, false);
            this.log("[test] Finish pressed: the puzzle is Wrong.");
        }
    }

    /// <summary>The Continue button: the next puzzle of the run (with the title of the level when it changes), the credits after the last one, or just leaving for a single puzzle.</summary>
    private void Continue()
    {
        this.log("[test] Continue pressed.");
        if (this.run is null)
        {
            this.leaving = true;
            return;
        }

        if (this.run.IsLast)
        {
            // the end of the kart has no music either
            this.currentStage = Stage.Credits;
            this.music.Play(MinigameMusic.Silence, this.log);
            return;
        }

        this.run.Advance();
        PuzzleImage? next = this.run.TryLoadCurrent();
        if (next is null)
        {
            this.log("[test] The next puzzle of the run couldn't be built, so the run ends here.");
            this.leaving = true;
            return;
        }

        this.LoadPuzzle(next);
        if (this.run.Step == 1)
        {
            this.SetLevelText();
            this.currentStage = Stage.LevelTitle;
            this.levelTitleMs = 0;
            this.levelCue = MinigameMusic.CueForLevel(this.run.Level, Game1.random);
            this.music.Play(MinigameMusic.Silence, this.log);
            this.UpdateLayout();
        }
    }

    /// <summary>Puts a new puzzle in the place of the old one.</summary>
    private void LoadPuzzle(PuzzleImage image)
    {
        this.view.Dispose();
        this.puzzle = image.Puzzle;
        this.puzzleName = image.Name;
        this.controller = new PuzzleController(image.Puzzle);
        this.view = new PuzzleView(image.Puzzle, this.pixel, image.Colors);
        this.solved = false;
        this.reveal = 0f;
        this.message = null;
        this.focus = Focus.Grid;
        this.mouseMark = CellState.Empty;
        this.repeating = false;
        this.UpdateLayout();
    }

    /// <summary>The text "Level N" for the top of the screen, made again only when the level changes.</summary>
    private void SetLevelText()
    {
        this.header = string.Format(this.runTexts!.Level, this.run!.Level);
        this.headerSize = Game1.dialogueFont.MeasureString(this.header);
        this.levelTextSize = this.headerSize;
    }

    private void ShowMessage(string text, bool good)
    {
        this.message = text;
        this.messageSize = Game1.smallFont.MeasureString(text);
        this.messageGood = good;
        this.messageVersion = this.puzzle.Version;
    }

    /// <summary>Clears all the marks.</summary>
    private void Restart()
    {
        this.controller.EndMark(CellState.Filled);
        this.controller.EndMark(CellState.Crossed);
        this.puzzle.Reset();
        this.message = null;
        this.solved = false;
        this.reveal = 0f;
    }
}
