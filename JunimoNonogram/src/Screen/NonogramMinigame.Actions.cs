using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;
using JunimoNonogram.Pool;
using JunimoNonogram.Puzzle;
using JunimoNonogram.Run;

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
            this.ShowMessage(this.SolvedMessage(), true);
            this.log("[test] Finish pressed: the puzzle is Correct.");
            this.onPuzzleSolved?.Invoke();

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

    /// <summary>
    /// The line shown when the puzzle is solved: "Solved! - name". In Endless Mode the points of the puzzle are added first (once for each
    /// puzzle, even if Restart is used and the puzzle is solved again) and the line has them too: "Solved! - name - +900".
    /// </summary>
    private string SolvedMessage()
    {
        if (this.endless is null || this.endlessScored)
            return $"{this.texts.Solved} - {this.puzzleName}";

        this.endlessScored = true;
        int gained = this.endless.AddSolved(this.puzzle.Width * this.puzzle.Height);
        this.onEndlessSolved?.Invoke(this.endless, gained);
        this.SetScoreText();
        this.UpdateLayout();
        return $"{this.texts.Solved} - {this.puzzleName} - +{EndlessScore.Format(gained)}";
    }

    /// <summary>The Continue button: the next puzzle of the run (with the title of the level when it changes), the credits after the last one, or just leaving for a single puzzle.</summary>
    private void Continue()
    {
        this.log("[test] Continue pressed.");
        if (this.endless is not null)
        {
            // Endless Mode has no last puzzle: the next one is drawn, and the music follows the puzzle and the score
            PuzzleImage? following = this.endless.TryLoadNext();
            if (following is null)
            {
                this.log("[test] The next puzzle of the Endless Mode run couldn't be built, so the run ends here.");
                this.leaving = true;
                return;
            }

            this.LoadPuzzle(following);
            this.PlayEndlessCue();
            return;
        }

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
        this.endlessScored = false;
        this.reveal = 0f;
        this.message = null;
        this.focus = Focus.Grid;
        this.mouseMark = CellState.Empty;
        this.repeating = false;
        this.UpdateLayout();
    }

    /// <summary>The texts "Score: N" and "Best: N" for the top of the screen, made again only when the score changes.</summary>
    private void SetScoreText()
    {
        this.scoreText = string.Format(this.endlessTexts!.Score, EndlessScore.Format(this.endless!.Score));
        this.bestText = string.Format(this.endlessTexts.Best, EndlessScore.Format(this.endless.Best));
        this.scoreSize = Game1.dialogueFont.MeasureString(this.scoreText);
        this.bestSize = Game1.smallFont.MeasureString(this.bestText);
        this.headerSize = new Vector2(this.scoreSize.X + HeaderGap + this.bestSize.X, this.scoreSize.Y);
    }

    /// <summary>
    /// Measures the lines of the board once: "#1", the name (cut if it is too long) and the score with the thousands apart.
    /// The board is read when the screen opens, so nothing is made again while drawing.
    /// </summary>
    private void SetBoard(IReadOnlyList<BoardRow>? board, string playerName)
    {
        this.boardPlayerName = playerName;
        int count = board?.Count ?? 0;
        this.boardRows = new BoardRow[count];
        this.boardRanks = new string[count];
        this.boardNames = new string[count];
        this.boardScores = new string[count];
        this.boardRankSizes = new Vector2[count];
        this.boardNameSizes = new Vector2[count];
        this.boardScoreSizes = new Vector2[count];
        this.boardRankPlaces = new Vector2[count];
        this.boardNamePlaces = new Vector2[count];
        this.boardScorePlaces = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            BoardRow row = board![i];
            this.boardRows[i] = row;
            this.boardRanks[i] = "#" + row.Rank;
            this.boardNames[i] = CutName(row.Name);
            this.boardScores[i] = EndlessScore.Format(row.Score);
            this.boardRankSizes[i] = Game1.smallFont.MeasureString(this.boardRanks[i]);
            this.boardNameSizes[i] = Game1.smallFont.MeasureString(this.boardNames[i]);
            this.boardScoreSizes[i] = Game1.smallFont.MeasureString(this.boardScores[i]);
        }
    }

    /// <summary>A name which is too wide for the board loses letters from the end (only when the screen opens).</summary>
    private static string CutName(string name)
    {
        while (name.Length > 1 && Game1.smallFont.MeasureString(name).X > NameWidthLimit)
            name = name.Substring(0, name.Length - 1);

        return name;
    }

    /// <summary>
    /// The end of the Endless Mode run, once: the score of the run goes to the board of the game, and the log says how it ended.
    /// It runs when the screen is left in any way (Leave, the game closing or the screen unloading).
    /// </summary>
    private void EndEndlessRun()
    {
        if (this.endless is null || this.endlessEnded)
            return;

        this.endlessEnded = true;
        this.log($"[test] The Endless Mode run ended: score {this.endless.Score}, {this.endless.Solved} puzzles solved.");
        this.onEndlessEnded?.Invoke(this.endless);
    }

    /// <summary>Plays the track of the current puzzle of the Endless Mode run. It only asks the game when the track changes.</summary>
    private void PlayEndlessCue()
    {
        string cue = MinigameMusic.CueForEndless(this.endless!.Number, this.endless.Score);
        if (cue == this.endlessCue)
            return;

        this.endlessCue = cue;
        this.music.Play(cue, this.log);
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
