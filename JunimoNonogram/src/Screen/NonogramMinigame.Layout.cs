using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;

namespace JunimoNonogram.Screen;

/// <summary>NonogramMinigame: the sizes and the places of the buttons and the texts.</summary>
internal sealed partial class NonogramMinigame
{
    public void changeScreenSize()
    {
        this.UpdateLayout();
    }

    /// <summary>Works out the sizes and the places again. It runs when the game opens and when the window changes size, never while drawing.</summary>
    private void UpdateLayout()
    {
        Viewport screen = Game1.graphics.GraphicsDevice.Viewport;

        // in a run the marks of the level sit beside the text: they take 4 times the height of the text
        float headerWidth = this.headerSize.X + (this.run is null ? 0f : this.headerSize.Y * 4f);
        this.headerScale = Math.Min(1f, screen.Width * 0.9f / headerWidth);
        int top = (int)(this.headerSize.Y * this.headerScale) + 2 * Margin;

        // Endless Mode keeps a line under the score for "Double points!", so the grid doesn't move between puzzles
        if (this.endless is not null)
            top += Game1.smallFont.LineSpacing;

        // from the bottom up: the hint, the two buttons, the line of the message
        int hintY = screen.Height - (int)this.hintSize.Y - Margin;
        int buttonsY = hintY - Margin - UiButton.NaturalHeight;
        this.messageY = buttonsY - Game1.smallFont.LineSpacing - 4;
        int bottom = screen.Height - this.messageY + 4;
        this.view.Layout(screen.Width, screen.Height, top, bottom);

        int buttonWidth = Math.Max(Math.Max(this.finishButton.NaturalWidth, this.continueButton.NaturalWidth), this.restartButton.NaturalWidth);
        int rowX = (screen.Width - 2 * buttonWidth - ButtonGap) / 2;
        this.finishButton.Place(rowX, buttonsY, buttonWidth);
        this.continueButton.Place(rowX, buttonsY, buttonWidth);
        this.restartButton.Place(rowX + buttonWidth + ButtonGap, buttonsY, buttonWidth);

        if (this.run is not null)
        {
            // the title of the level, big and in the middle
            this.levelTextScale = Math.Min(2f, screen.Width * 0.9f / this.levelTextSize.X);
            this.levelTextX = (screen.Width - this.levelTextSize.X * this.levelTextScale) / 2f;
            this.levelTextY = (screen.Height - this.levelTextSize.Y * this.levelTextScale) / 2f;

            // the question about a saved run, in the middle of the screen
            int resumeAnswerWidth = Math.Max(this.resumeContinueButton!.NaturalWidth, this.resumeStartOverButton!.NaturalWidth);
            int resumeCount = 2;
            if (this.resumeKeysButton is not null)
            {
                resumeAnswerWidth = Math.Max(resumeAnswerWidth, this.resumeKeysButton.NaturalWidth);
                resumeCount = 3;
            }

            int resumeRowWidth = resumeCount * resumeAnswerWidth + (resumeCount - 1) * ButtonGap;
            int resumeContentWidth = Math.Max((int)this.resumeQuestionSize.X, resumeRowWidth);
            int resumeWidth = resumeContentWidth + 2 * DialogPadding;
            int resumeHeight = (int)this.resumeQuestionSize.Y + UiButton.NaturalHeight + 3 * DialogPadding / 2 + DialogPadding;
            this.resumeDialog = new Rectangle((screen.Width - resumeWidth) / 2, (screen.Height - resumeHeight) / 2, resumeWidth, resumeHeight);
            this.resumeQuestionPosition = new Vector2((float)Math.Round(this.resumeDialog.X + (resumeWidth - this.resumeQuestionSize.X) / 2f), this.resumeDialog.Y + DialogPadding);
            int resumeAnswersY = this.resumeDialog.Bottom - DialogPadding - UiButton.NaturalHeight;
            int resumeAnswersX = this.resumeDialog.X + (resumeWidth - resumeRowWidth) / 2;
            this.resumeContinueButton.Place(resumeAnswersX, resumeAnswersY, resumeAnswerWidth);
            this.resumeStartOverButton.Place(resumeAnswersX + resumeAnswerWidth + ButtonGap, resumeAnswersY, resumeAnswerWidth);
            this.resumeKeysButton?.Place(resumeAnswersX + 2 * (resumeAnswerWidth + ButtonGap), resumeAnswersY, resumeAnswerWidth);

            // the credits: the lines one under the other, in the middle of the screen
            float total = 0f;
            for (int i = 0; i < this.creditSizes.Length; i++)
            {
                this.creditScales[i] = Math.Min(1f, screen.Width * 0.9f / this.creditSizes[i].X);
                total += this.creditSizes[i].Y * this.creditScales[i] + (i == 0 ? 2 * CreditsGap : CreditsGap);
            }

            float lineY = (screen.Height - total) / 2f;
            for (int i = 0; i < this.creditSizes.Length; i++)
            {
                this.creditPositions[i] = new Vector2((screen.Width - this.creditSizes[i].X * this.creditScales[i]) / 2f, lineY);
                lineY += this.creditSizes[i].Y * this.creditScales[i] + (i == 0 ? 2 * CreditsGap : CreditsGap);
            }
        }

        if (this.endless is not null)
        {
            // the title screen: the name of the mode, the best score and the Start button, one under the other in the middle
            this.endlessTitleScale = Math.Min(2f, screen.Width * 0.9f / this.endlessTitleSize.X);
            float titleHeight = this.endlessTitleSize.Y * this.endlessTitleScale;
            this.endlessBestScale = Math.Min(1f, screen.Width * 0.9f / this.endlessBestTitleSize.X);
            int rowHeight = Game1.smallFont.LineSpacing + BoardRowGap;
            float boardHeight = this.boardRows.Length * rowHeight;
            float total = titleHeight + EndlessGap + this.endlessBestTitleSize.Y * this.endlessBestScale + EndlessGap
                + (this.boardRows.Length > 0 ? boardHeight + EndlessGap : 0f) + UiButton.NaturalHeight;
            float lineY = (screen.Height - total) / 2f;
            this.endlessTitleX = (screen.Width - this.endlessTitleSize.X * this.endlessTitleScale) / 2f;
            this.endlessTitleY = lineY;
            lineY += titleHeight + EndlessGap;
            this.endlessBestX = (screen.Width - this.endlessBestTitleSize.X * this.endlessBestScale) / 2f;
            this.endlessBestY = lineY;
            lineY += this.endlessBestTitleSize.Y * this.endlessBestScale + EndlessGap;
            if (this.boardRows.Length > 0)
            {
                // one block: the places on the left, the names after them, the scores on the right edge
                float rankWidth = 0f;
                float nameWidth = 0f;
                float scoreWidth = 0f;
                for (int i = 0; i < this.boardRows.Length; i++)
                {
                    rankWidth = Math.Max(rankWidth, this.boardRankSizes[i].X);
                    nameWidth = Math.Max(nameWidth, this.boardNameSizes[i].X);
                    scoreWidth = Math.Max(scoreWidth, this.boardScoreSizes[i].X);
                }

                float blockWidth = rankWidth + BoardColumnGap + nameWidth + 2 * BoardColumnGap + scoreWidth;
                float left = (float)Math.Round((screen.Width - blockWidth) / 2f);
                for (int i = 0; i < this.boardRows.Length; i++)
                {
                    float y = lineY + i * rowHeight;
                    this.boardRankPlaces[i] = new Vector2(left, y);
                    this.boardNamePlaces[i] = new Vector2(left + rankWidth + BoardColumnGap, y);
                    this.boardScorePlaces[i] = new Vector2(left + blockWidth - this.boardScoreSizes[i].X, y);
                }

                lineY += boardHeight + EndlessGap;
            }
            if (this.endlessKeysButton is null)
            {
                this.startButton!.Place((screen.Width - this.startButton.NaturalWidth) / 2, (int)lineY, this.startButton.NaturalWidth);
            }
            else
            {
                // Start and Keys side by side, as wide as the wider of the two
                int titleButtonWidth = Math.Max(this.startButton!.NaturalWidth, this.endlessKeysButton.NaturalWidth);
                int titleButtonsX = (screen.Width - 2 * titleButtonWidth - ButtonGap) / 2;
                this.startButton.Place(titleButtonsX, (int)lineY, titleButtonWidth);
                this.endlessKeysButton.Place(titleButtonsX + titleButtonWidth + ButtonGap, (int)lineY, titleButtonWidth);
            }
        }

        this.keysScreen?.Layout(screen);

        // the question before leaving, in the middle of the screen
        int answerWidth = Math.Max(this.stayButton.NaturalWidth, this.leaveButton.NaturalWidth);
        int contentWidth = Math.Max((int)this.questionSize.X, 2 * answerWidth + ButtonGap);
        int dialogWidth = contentWidth + 2 * DialogPadding;
        int dialogHeight = (int)this.questionSize.Y + UiButton.NaturalHeight + 3 * DialogPadding / 2 + DialogPadding;
        this.dialog = new Rectangle((screen.Width - dialogWidth) / 2, (screen.Height - dialogHeight) / 2, dialogWidth, dialogHeight);
        this.questionPosition = new Vector2((float)Math.Round(this.dialog.X + (dialogWidth - this.questionSize.X) / 2f), this.dialog.Y + DialogPadding);
        int answersY = this.dialog.Bottom - DialogPadding - UiButton.NaturalHeight;
        int answersX = this.dialog.X + (dialogWidth - 2 * answerWidth - ButtonGap) / 2;
        this.stayButton.Place(answersX, answersY, answerWidth);
        this.leaveButton.Place(answersX + answerWidth + ButtonGap, answersY, answerWidth);
    }
}
