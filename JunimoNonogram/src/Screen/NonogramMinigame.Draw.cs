using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;
using JunimoNonogram.Run;

namespace JunimoNonogram.Screen;

/// <summary>NonogramMinigame: drawing the screens.</summary>
internal sealed partial class NonogramMinigame
{
    public void draw(SpriteBatch b)
    {
        // a minigame owns its sprite batch
        b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);

        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;
        b.Draw(this.pixel, new Rectangle(0, 0, screen.Width, screen.Height), BackgroundColor);

        if (this.currentStage == Stage.Credits)
        {
            this.DrawCredits(b);
            b.End();
            return;
        }

        if (this.currentStage == Stage.Resume)
        {
            this.DrawResumeQuestion(b);
            b.End();
            return;
        }

        if (this.currentStage == Stage.LevelTitle)
        {
            b.DrawString(Game1.dialogueFont, this.header, new Vector2(this.levelTextX, this.levelTextY), HeaderColor, 0f, Vector2.Zero, this.levelTextScale, SpriteEffects.None, 0f);
        }
        else
        {
            this.DrawPuzzleScreen(b, screen);
        }

        if (this.confirming)
        {
            b.Draw(this.pixel, new Rectangle(0, 0, screen.Width, screen.Height), Color.Black * 0.6f);
            IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.dialog.X, this.dialog.Y, this.dialog.Width, this.dialog.Height, Color.White, 1f, false);
            b.DrawString(Game1.smallFont, this.texts.LeaveQuestion, this.questionPosition, QuestionColor);
            this.stayButton.Draw(b, this.pixel, true, !this.confirmLeaveSelected);
            this.leaveButton.Draw(b, this.pixel, true, this.confirmLeaveSelected);
        }

        b.End();
    }

    private void DrawPuzzleScreen(SpriteBatch b, Viewport screen)
    {
        float headerWidth = this.headerSize.X * this.headerScale;
        float headerX = (screen.Width - headerWidth) / 2f;
        if (this.run is not null)
        {
            // the level, and one mark for each of the 5 puzzles of it, to the right of the text
            float markSize = this.headerSize.Y * this.headerScale * 0.5f;
            float gap = markSize / 2f;
            float marksWidth = 5 * markSize + 4 * gap;
            headerX = (screen.Width - (headerWidth + 2 * gap + marksWidth)) / 2f;
            float markX = headerX + headerWidth + 2 * gap;
            float markY = Margin + (this.headerSize.Y * this.headerScale - markSize) / 2f;
            int step = this.run.Step;
            for (int i = 1; i <= ProgressRun.PuzzlesPerLevelCount; i++)
            {
                Color markColor = i < step || (i == step && this.solved) ? SolvedColor : i == step ? HeaderColor : PendingMarkColor;
                b.Draw(this.pixel, new Rectangle((int)markX, (int)markY, (int)markSize, (int)markSize), markColor);
                markX += markSize + gap;
            }
        }

        b.DrawString(Game1.dialogueFont, this.header, new Vector2(headerX, Margin), HeaderColor, 0f, Vector2.Zero, this.headerScale, SpriteEffects.None, 0f);

        bool onGrid = (this.focus == Focus.Grid || this.confirming) && !this.solved;
        this.view.Draw(b, this.controller.CursorX, this.controller.CursorY, onGrid, this.reveal);

        if (this.message is not null)
        {
            float scale = Math.Min(1f, screen.Width * 0.95f / this.messageSize.X);
            float messageX = (screen.Width - this.messageSize.X * scale) / 2f;
            b.DrawString(Game1.smallFont, this.message, new Vector2(messageX, this.messageY), this.messageGood ? SolvedColor : WrongColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        bool buttonsActive = !this.confirming;
        UiButton mainButton = this.solved ? this.continueButton : this.finishButton;
        mainButton.Draw(b, this.pixel, this.solved || this.puzzle.EmptyCount == 0, buttonsActive && this.focus == Focus.Finish);
        this.restartButton.Draw(b, this.pixel, true, buttonsActive && this.focus == Focus.Restart);

        float hintX = (screen.Width - this.hintSize.X) / 2f;
        b.DrawString(Game1.smallFont, this.texts.Hint, new Vector2(hintX, screen.Height - this.hintSize.Y - Margin), HintColor);
    }

    private void DrawResumeQuestion(SpriteBatch b)
    {
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.resumeDialog.X, this.resumeDialog.Y, this.resumeDialog.Width, this.resumeDialog.Height, Color.White, 1f, false);
        b.DrawString(Game1.smallFont, this.runTexts!.ResumeQuestion, this.resumeQuestionPosition, QuestionColor);
        this.resumeContinueButton!.Draw(b, this.pixel, true, !this.resumeStartOverSelected);
        this.resumeStartOverButton!.Draw(b, this.pixel, true, this.resumeStartOverSelected);
    }

    private void DrawCredits(SpriteBatch b)
    {
        for (int i = 0; i < this.creditPositions.Length; i++)
        {
            SpriteFont font = i == 0 ? Game1.dialogueFont : Game1.smallFont;
            Color color = i == 0 ? HeaderColor : HintColor;
            b.DrawString(font, this.runTexts!.Credits[i], this.creditPositions[i], color, 0f, Vector2.Zero, this.creditScales[i], SpriteEffects.None, 0f);
        }
    }
}
