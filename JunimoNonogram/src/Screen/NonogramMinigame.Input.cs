using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;
using JunimoNonogram.Puzzle;
using JunimoNonogram.Run;

namespace JunimoNonogram.Screen;

/// <summary>NonogramMinigame: reading what the player presses, and the events of the game which are not used.</summary>
internal sealed partial class NonogramMinigame
{
    /// <summary>The question about a saved run: left and right choose, a mark button, Enter, Y or a click answers.</summary>
    private void ReadResumeQuestion(InputSample now, InputSample before)
    {
        if (now.Left && !before.Left)
            this.resumeStartOverSelected = false;
        else if (now.Right && !before.Right)
            this.resumeStartOverSelected = true;

        bool answered = (now.Finish && !before.Finish) || (now.Contains && !before.Contains) || (now.NotContains && !before.NotContains);

        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        if (mouseX != this.lastMouseX || mouseY != this.lastMouseY)
        {
            this.lastMouseX = mouseX;
            this.lastMouseY = mouseY;
            if (this.resumeContinueButton!.Contains(mouseX, mouseY))
                this.resumeStartOverSelected = false;
            else if (this.resumeStartOverButton!.Contains(mouseX, mouseY))
                this.resumeStartOverSelected = true;
        }

        if (now.MouseLeft && !before.MouseLeft)
        {
            if (this.resumeContinueButton!.Contains(mouseX, mouseY))
            {
                this.resumeStartOverSelected = false;
                answered = true;
            }
            else if (this.resumeStartOverButton!.Contains(mouseX, mouseY))
            {
                this.resumeStartOverSelected = true;
                answered = true;
            }
        }

        if (!answered)
            return;

        if (this.resumeStartOverSelected)
        {
            RunSetup? fresh = this.startOver?.Invoke();
            if (fresh is null)
            {
                this.log("[test] A new run couldn't be built, so the saved run goes on.");
            }
            else
            {
                this.run = fresh.Run;
                this.LoadPuzzle(fresh.First);
                this.SetLevelText();
                this.UpdateLayout();
                this.levelCue = MinigameMusic.CueForLevel(this.run.Level, Game1.random);
            }
        }

        this.currentStage = Stage.LevelTitle;
        this.levelTitleMs = 0;
    }

    /// <summary>The title screen of Endless Mode: a mark button, Enter, Y or a click on Start begins the run.</summary>
    private void ReadEndlessTitle(InputSample now, InputSample before)
    {
        bool start = (now.Finish && !before.Finish) || (now.Contains && !before.Contains) || (now.NotContains && !before.NotContains);
        if (!start && now.MouseLeft && !before.MouseLeft)
            start = this.startButton!.Contains(Game1.getMouseX(), Game1.getMouseY());

        if (!start)
            return;

        this.currentStage = Stage.Puzzle;
        this.PlayEndlessCue();
    }

    private static bool AnyPressed(InputSample now, InputSample before)
    {
        return (now.Contains && !before.Contains) || (now.NotContains && !before.NotContains) || (now.Finish && !before.Finish)
            || (now.Leave && !before.Leave) || (now.MouseLeft && !before.MouseLeft) || (now.MouseRight && !before.MouseRight);
    }

    /// <summary>The title of the level: it goes away after 2 seconds, or when a button is pressed (the time stops while the leave question is open).</summary>
    private void ReadLevelTitle(InputSample now, InputSample before, double elapsedMs)
    {
        this.levelTitleMs += elapsedMs;
        if (this.levelTitleMs >= LevelTitleMs || AnyPressed(now, before))
        {
            this.currentStage = Stage.Puzzle;
            this.music.Play(this.levelCue, this.log);
        }
    }

    private void ReadPlaying(InputSample now, InputSample before, double elapsedMs)
    {
        this.ReadMouseButton(now.MouseLeft, before.MouseLeft, CellState.Filled);
        this.ReadMouseButton(now.MouseRight, before.MouseRight, CellState.Crossed);
        this.ReadMarkButtons(now, before);

        // Enter and Y: the button which is selected, or Finish when the grid is selected
        if (now.Finish && !before.Finish)
        {
            if (this.focus == Focus.Restart)
                this.Restart();
            else
                this.Finish();
        }

        this.ReadDirections(now, before, elapsedMs);
        this.FollowMouse();
    }

    /// <summary>The left mouse button marks "contains" and the right one marks "does not contain", on the cell under the mouse. A click on a button presses it.</summary>
    private void ReadMouseButton(bool down, bool wasDown, CellState mark)
    {
        if (down && !wasDown)
        {
            int mouseX = Game1.getMouseX();
            int mouseY = Game1.getMouseY();
            if (this.finishButton.Contains(mouseX, mouseY))
            {
                if (mark == CellState.Filled)
                    this.Finish();
            }
            else if (this.restartButton.Contains(mouseX, mouseY))
            {
                if (mark == CellState.Filled)
                    this.Restart();
            }
            else if (!this.solved && this.view.TryGetCellAt(mouseX, mouseY, out int x, out int y))
            {
                this.focus = Focus.Grid;
                this.controller.MoveCursorTo(x, y);
                this.controller.BeginMark(mark);
                this.mouseMark = mark;
            }
        }
        else if (!down && wasDown && this.mouseMark == mark)
        {
            this.controller.EndMark(mark);
            this.mouseMark = CellState.Empty;
        }
    }

    /// <summary>The keyboard and the gamepad: the use tool key and X mark "contains", the action key and A mark "does not contain". On a button, they press it.</summary>
    private void ReadMarkButtons(InputSample now, InputSample before)
    {
        bool containsPressed = now.Contains && !before.Contains;
        bool notContainsPressed = now.NotContains && !before.NotContains;

        if (this.focus != Focus.Grid)
        {
            if (containsPressed || notContainsPressed)
            {
                if (this.focus == Focus.Finish)
                    this.Finish();
                else
                    this.Restart();
            }

            return;
        }

        if (this.solved)
            return;

        if (containsPressed)
            this.controller.BeginMark(CellState.Filled);
        else if (!now.Contains && before.Contains && this.mouseMark != CellState.Filled)
            this.controller.EndMark(CellState.Filled);

        if (notContainsPressed)
            this.controller.BeginMark(CellState.Crossed);
        else if (!now.NotContains && before.NotContains && this.mouseMark != CellState.Crossed)
            this.controller.EndMark(CellState.Crossed);
    }

    /// <summary>Moves one step when a direction is pressed, and repeats it while it is held (on the grid only).</summary>
    private void ReadDirections(InputSample now, InputSample before, double elapsedMs)
    {
        if (now.Up && !before.Up)
            this.OnDirection(0, -1);
        else if (now.Down && !before.Down)
            this.OnDirection(0, 1);
        else if (now.Left && !before.Left)
            this.OnDirection(-1, 0);
        else if (now.Right && !before.Right)
            this.OnDirection(1, 0);

        if (!this.repeating)
            return;

        bool stillHeld = this.repeatDy < 0 ? now.Up : this.repeatDy > 0 ? now.Down : this.repeatDx < 0 ? now.Left : now.Right;
        if (!stillHeld || this.focus != Focus.Grid)
        {
            this.repeating = false;
            return;
        }

        this.repeatHeldMs += elapsedMs;
        while (this.repeatHeldMs >= this.repeatNextMs)
        {
            this.controller.MoveCursorBy(this.repeatDx, this.repeatDy);
            this.repeatNextMs += RepeatEveryMs;
        }
    }

    private void OnDirection(int dx, int dy)
    {
        if (this.focus != Focus.Grid)
        {
            // on the buttons: up goes back to the grid, left and right change button
            this.repeating = false;
            if (dy < 0)
                this.focus = Focus.Grid;
            else if (dx < 0)
                this.focus = Focus.Finish;
            else if (dx > 0)
                this.focus = Focus.Restart;

            return;
        }

        bool moved = this.controller.MoveCursorBy(dx, dy);
        if (!moved && dy > 0 && this.controller.CursorY == this.puzzle.Height - 1)
        {
            // down from the last row goes to the buttons, and stops any painting
            this.controller.EndMark(CellState.Filled);
            this.controller.EndMark(CellState.Crossed);
            this.focus = Focus.Finish;
            this.repeating = false;
            return;
        }

        this.repeating = true;
        this.repeatDx = dx;
        this.repeatDy = dy;
        this.repeatHeldMs = 0;
        this.repeatNextMs = RepeatFirstMs;
    }

    /// <summary>The selection goes to what is under the mouse when the mouse moves.</summary>
    private void FollowMouse()
    {
        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        if (mouseX == this.lastMouseX && mouseY == this.lastMouseY)
            return;

        this.lastMouseX = mouseX;
        this.lastMouseY = mouseY;
        if (this.finishButton.Contains(mouseX, mouseY))
        {
            this.focus = Focus.Finish;
        }
        else if (this.restartButton.Contains(mouseX, mouseY))
        {
            this.focus = Focus.Restart;
        }
        else if (this.view.TryGetCellAt(mouseX, mouseY, out int x, out int y))
        {
            this.focus = Focus.Grid;
            this.controller.MoveCursorTo(x, y);
        }
    }

    private void ToggleLeaveQuestion()
    {
        this.confirming = !this.confirming;
        if (!this.confirming)
            return;

        // opening it stops everything which was going on, and the safe answer is the one selected
        this.controller.EndMark(CellState.Filled);
        this.controller.EndMark(CellState.Crossed);
        this.repeating = false;
        this.confirmLeaveSelected = false;
    }

    /// <summary>The question before leaving: left and right choose, a mark button, Enter, Y or a click answers, Esc or B closes it.</summary>
    private void ReadLeaveQuestion(InputSample now, InputSample before)
    {
        if (now.Left && !before.Left)
            this.confirmLeaveSelected = false;
        else if (now.Right && !before.Right)
            this.confirmLeaveSelected = true;

        bool answered = (now.Finish && !before.Finish) || (now.Contains && !before.Contains) || (now.NotContains && !before.NotContains);

        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        if (mouseX != this.lastMouseX || mouseY != this.lastMouseY)
        {
            this.lastMouseX = mouseX;
            this.lastMouseY = mouseY;
            if (this.stayButton.Contains(mouseX, mouseY))
                this.confirmLeaveSelected = false;
            else if (this.leaveButton.Contains(mouseX, mouseY))
                this.confirmLeaveSelected = true;
        }

        if (now.MouseLeft && !before.MouseLeft)
        {
            if (this.stayButton.Contains(mouseX, mouseY))
            {
                this.confirmLeaveSelected = false;
                answered = true;
            }
            else if (this.leaveButton.Contains(mouseX, mouseY))
            {
                this.confirmLeaveSelected = true;
                answered = true;
            }
        }

        if (!answered)
            return;

        if (this.confirmLeaveSelected)
            this.leaving = true;
        else
            this.confirming = false;
    }

    // the events of the keys and the clicks of the game are not used: a gamepad button can come as a key or a click,
    // so the real devices are read in tick
    public void receiveKeyPress(Keys k)
    {
    }

    public void receiveKeyRelease(Keys k)
    {
    }

    public void receiveLeftClick(int x, int y, bool playSound = true)
    {
    }

    public void receiveRightClick(int x, int y, bool playSound = true)
    {
    }

    public void releaseLeftClick(int x, int y)
    {
    }

    public void releaseRightClick(int x, int y)
    {
    }

    public void leftClickHeld(int x, int y)
    {
    }

    public void receiveEventPoke(int data)
    {
    }
}
