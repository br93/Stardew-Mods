using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Minigames;
using JunimoNonogram.Puzzle;
using JunimoNonogram.Run;

namespace JunimoNonogram.Screen;

/// <summary>
/// The screen which opens in place of Junimo Kart: the puzzle, the Finish and Restart buttons, and the question which
/// comes before leaving. The input is read from the real devices each tick (see <see cref="NonogramInput"/>).
/// </summary>
internal sealed partial class NonogramMinigame : IMinigame
{
    private static readonly Color BackgroundColor = new(28, 22, 48);
    private static readonly Color HeaderColor = new(214, 170, 90);
    private static readonly Color HintColor = new(240, 230, 210);
    private static readonly Color WrongColor = new(245, 125, 112);
    private static readonly Color SolvedColor = new(150, 230, 150);
    private static readonly Color QuestionColor = new(60, 40, 25);
    private static readonly Color PendingMarkColor = new(80, 70, 112);

    private const int Margin = 12;
    private const int ButtonGap = 24;
    private const int DialogPadding = 32;
    private const int CreditsGap = 20;

    /// <summary>What the cursor is on: the grid, or one of the two buttons under it.</summary>
    private enum Focus
    {
        Grid,
        Finish,
        Restart
    }

    // the texts and their sizes are made once, so drawing doesn't make anything new
    private string header;
    private readonly GameTexts texts;
    private Vector2 headerSize;
    private readonly Vector2 hintSize;
    private readonly Vector2 questionSize;
    private readonly Texture2D pixel;
    private PuzzleView view;
    private PuzzleController controller;
    private NonogramPuzzle puzzle;
    private readonly Action<string> log;
    private string puzzleName;
    private readonly NonogramInput input;
    private readonly MinigameMusic music = new();

    private readonly UiButton finishButton;
    private readonly UiButton continueButton;
    private readonly UiButton restartButton;
    private readonly UiButton stayButton;
    private readonly UiButton leaveButton;

    private float headerScale = 1f;
    private int messageY;
    private Rectangle dialog;
    private Vector2 questionPosition;

    private bool leaving;
    private bool leavingLogged;

    // the question "leave?" is open, and which of its two buttons is selected
    private bool confirming;
    private bool confirmLeaveSelected;

    private Focus focus = Focus.Grid;

    /// <summary>What the screen shows: the puzzle, the title of a level (in a run), the credits (at the end of a run), or the title of Endless Mode.</summary>
    private enum Stage
    {
        Resume,
        EndlessTitle,
        Puzzle,
        LevelTitle,
        Credits,
        Keys
    }

    // the Progress Mode run, if there is one (null for the test puzzles). The level title stays 2 seconds, and any button skips it
    private const double LevelTitleMs = 2000;
    private ProgressRun? run;
    private readonly RunTexts? runTexts;
    private readonly Action<ProgressRun, bool>? onSolved;
    private readonly Func<RunSetup?>? startOver;
    private Stage currentStage = Stage.Puzzle;
    private double levelTitleMs;
    private bool rewardGiven;
    private string levelCue = MinigameMusic.Silence;
    private Vector2 levelTextSize;
    private float levelTextScale = 1f;
    private float levelTextX;
    private float levelTextY;
    // the question which comes first when a saved run exists: continue it or start over
    private UiButton? resumeContinueButton;
    private UiButton? resumeStartOverButton;
    private Vector2 resumeQuestionSize;
    private Vector2 resumeQuestionPosition;
    private Rectangle resumeDialog;
    private int resumeSelected;
    private UiButton? resumeKeysButton;

    // the "Change keys" screen, opened by a button of the question about a saved run and of the title screen of Endless Mode
    private readonly KeysScreen? keysScreen;
    private readonly bool keysOnly;
    private Stage keysReturn = Stage.EndlessTitle;
    private UiButton? endlessKeysButton;
    private bool endlessKeysSelected;
    private readonly Vector2[] creditSizes;
    private readonly Vector2[] creditPositions;
    private readonly float[] creditScales;

    // the Endless Mode run, if there is one: its title screen, and the score and the best score at the top of the puzzle screen
    private const float HeaderGap = 32f;
    private const float EndlessGap = 32f;
    private EndlessRun? endless;
    private readonly EndlessTexts? endlessTexts;
    private readonly Action<EndlessRun, int>? onEndlessSolved;
    private UiButton? startButton;
    private string scoreText = string.Empty;
    private string bestText = string.Empty;
    private Vector2 scoreSize;
    private Vector2 bestSize;
    private Vector2 doubleSize;
    private string endlessBestTitle = string.Empty;
    private Vector2 endlessTitleSize;
    private Vector2 endlessBestTitleSize;
    private float endlessTitleScale = 1f;
    private float endlessBestScale = 1f;
    private float endlessTitleX;
    private float endlessTitleY;
    private float endlessBestX;
    private float endlessBestY;
    private string? endlessCue;
    private bool endlessScored;
    private bool endlessEnded;
    private readonly Action<EndlessRun>? onEndlessEnded;

    // told when the puzzle is solved, in any use of the screen (Free Mode marks the puzzle with it)
    private readonly Action? onPuzzleSolved;

    // the board of scores under the best score of the title screen: up to 5 lines, measured and placed once
    private const int NameWidthLimit = 260;
    private const int BoardColumnGap = 18;
    private const int BoardRowGap = 6;
    private static readonly Color PlayerRowColor = new(255, 214, 102);
    private BoardRow[] boardRows = Array.Empty<BoardRow>();
    private string[] boardRanks = Array.Empty<string>();
    private string[] boardNames = Array.Empty<string>();
    private string[] boardScores = Array.Empty<string>();
    private Vector2[] boardRankPlaces = Array.Empty<Vector2>();
    private Vector2[] boardNamePlaces = Array.Empty<Vector2>();
    private Vector2[] boardScorePlaces = Array.Empty<Vector2>();
    private Vector2[] boardRankSizes = Array.Empty<Vector2>();
    private Vector2[] boardNameSizes = Array.Empty<Vector2>();
    private Vector2[] boardScoreSizes = Array.Empty<Vector2>();
    private string boardPlayerName = string.Empty;

    // the puzzle was solved: the marks are locked, the picture shows (reveal goes from 0 to 1) and Finish becomes Continue
    private const double RevealMs = 500;
    private bool solved;
    private float reveal;

    // the answer of the finish button, until a cell changes (null when there is none)
    private string? message;
    private Vector2 messageSize;
    private bool messageGood;
    private int messageVersion;

    // what was held at the last tick, to find the changes. At the start it is what is held now, so a button which
    // opened the game and is still down does nothing
    private InputSample previous;

    // the mark which the mouse is holding (Empty when none is)
    private CellState mouseMark = CellState.Empty;

    // the mouse position of the last tick, to know when the mouse moved
    private int lastMouseX = int.MinValue;
    private int lastMouseY = int.MinValue;

    // holding a direction repeats the step: first after a pause, then at a steady pace
    private const double RepeatFirstMs = 300;
    private const double RepeatEveryMs = 80;
    private bool repeating;
    private int repeatDx;
    private int repeatDy;
    private double repeatHeldMs;
    private double repeatNextMs;

    public NonogramMinigame(string header, GameTexts texts, NonogramPuzzle puzzle, string puzzleName, Action<string> log, Color[]? colors = null,
        ProgressRun? run = null, RunTexts? runTexts = null, Action<ProgressRun, bool>? onSolved = null, bool askToResume = false, Func<RunSetup?>? startOver = null,
        EndlessRun? endless = null, EndlessTexts? endlessTexts = null, Action<EndlessRun, int>? onEndlessSolved = null,
        IReadOnlyList<BoardRow>? board = null, string playerName = "", Action<EndlessRun>? onEndlessEnded = null, Action? onPuzzleSolved = null,
        KeysTexts? keysTexts = null, bool keysOnly = false)
    {
        this.puzzle = puzzle;
        this.puzzleName = puzzleName;
        this.log = log;
        this.controller = new PuzzleController(puzzle);
        this.input = new NonogramInput();
        this.previous = this.input.Sample();
        this.header = header;
        this.texts = texts;
        this.headerSize = Game1.dialogueFont.MeasureString(header);
        this.hintSize = Game1.smallFont.MeasureString(texts.Hint);
        this.questionSize = Game1.smallFont.MeasureString(texts.LeaveQuestion);

        this.finishButton = new UiButton(texts.Finish);
        this.continueButton = new UiButton(texts.Continue);
        this.restartButton = new UiButton(texts.Restart);
        this.stayButton = new UiButton(texts.LeaveNo);
        this.leaveButton = new UiButton(texts.LeaveYes);

        // one white pixel, painted in every color the screen needs
        this.pixel = new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
        this.pixel.SetData(new[] { Color.White });

        this.view = new PuzzleView(puzzle, this.pixel, colors);

        this.run = run;
        this.runTexts = runTexts;
        this.onSolved = onSolved;
        this.startOver = startOver;
        int creditCount = runTexts?.Credits.Length ?? 0;
        this.creditSizes = new Vector2[creditCount];
        this.creditPositions = new Vector2[creditCount];
        this.creditScales = new float[creditCount];
        if (run is not null && runTexts is not null)
        {
            // a run starts with the title of its first level, and the top of the screen shows the level instead of the test header
            this.currentStage = askToResume ? Stage.Resume : Stage.LevelTitle;
            this.resumeContinueButton = new UiButton(runTexts.ResumeContinue);
            this.resumeStartOverButton = new UiButton(runTexts.ResumeStartOver);
            if (keysTexts is not null)
                this.resumeKeysButton = new UiButton(keysTexts.Button);
            this.resumeQuestionSize = Game1.smallFont.MeasureString(runTexts.ResumeQuestion);
            this.SetLevelText();
            for (int i = 0; i < creditCount; i++)
                this.creditSizes[i] = (i == 0 ? Game1.dialogueFont : Game1.smallFont).MeasureString(runTexts.Credits[i]);
        }

        this.endless = endless;
        this.endlessTexts = endlessTexts;
        this.onEndlessSolved = onEndlessSolved;
        this.onEndlessEnded = onEndlessEnded;
        this.onPuzzleSolved = onPuzzleSolved;
        if (endless is not null && endlessTexts is not null)
        {
            // an Endless Mode run starts with its title screen: the score of the run and the best score replace the test header
            this.currentStage = Stage.EndlessTitle;
            this.startButton = new UiButton(endlessTexts.Start);
            if (keysTexts is not null)
                this.endlessKeysButton = new UiButton(keysTexts.Button);
            this.endlessTitleSize = Game1.dialogueFont.MeasureString(endlessTexts.Title);
            this.endlessBestTitle = string.Format(endlessTexts.Best, EndlessScore.Format(endless.Best));
            this.endlessBestTitleSize = Game1.dialogueFont.MeasureString(this.endlessBestTitle);
            this.doubleSize = Game1.smallFont.MeasureString(endlessTexts.Double);
            this.SetScoreText();
            this.SetBoard(board, playerName);
        }

        this.keysOnly = keysOnly;
        if (keysTexts is not null)
        {
            this.keysScreen = new KeysScreen(this.input.Bindings, keysTexts, this.pixel);
            if (keysOnly)
            {
                // the test command opens the screen alone: Done leaves
                this.currentStage = Stage.Keys;
                this.keysScreen.Open();
            }
        }

        this.UpdateLayout();
        if (keysOnly)
        {
            this.music.Begin(log);
            this.music.Play(MinigameMusic.Silence, log);
        }
        else if (this.run is null && this.endless is null)
        {
            this.music.Start(log);
        }
        else if (this.endless is not null)
        {
            // like the title of Junimo Kart's levels, the title screen has no music; the track starts with the first puzzle
            this.music.Begin(log);
            this.music.Play(MinigameMusic.Silence, log);
        }
        else
        {
            // like the map of Junimo Kart, the title of a level has no music; the track of the level starts when the puzzle shows
            this.music.Begin(log);
            this.music.Play(MinigameMusic.Silence, log);
            this.levelCue = MinigameMusic.CueForLevel(this.run!.Level, Game1.random);
        }
    }

    /// <summary>Called every tick. Returning true ends the minigame.</summary>
    public bool tick(GameTime time)
    {
        InputSample now = this.input.Sample();
        InputSample before = this.previous;
        this.previous = now;

        if (this.currentStage == Stage.Credits)
        {
            // the credits have nothing to ask: any button leaves
            if (AnyPressed(now, before))
                this.leaving = true;
        }
        else if (this.currentStage == Stage.Keys)
        {
            if (this.keysScreen!.Update(now, before))
                this.CloseKeys();
        }
        else if (this.currentStage == Stage.Resume)
        {
            // nothing is at risk yet, so leaving needs no question
            if (now.Leave && !before.Leave)
                this.leaving = true;
            else
                this.ReadResumeQuestion(now, before);
        }
        else if (this.currentStage == Stage.EndlessTitle)
        {
            // nothing is at risk on the title screen, so leaving needs no question
            if (now.Leave && !before.Leave)
                this.leaving = true;
            else
                this.ReadEndlessTitle(now, before);
        }
        else if (now.Leave && !before.Leave)
        {
            this.ToggleLeaveQuestion();
        }
        else if (this.confirming)
        {
            this.ReadLeaveQuestion(now, before);
        }
        else if (this.currentStage == Stage.LevelTitle)
        {
            this.ReadLevelTitle(now, before, time.ElapsedGameTime.TotalMilliseconds);
        }
        else
        {
            this.ReadPlaying(now, before, time.ElapsedGameTime.TotalMilliseconds);
        }

        if (this.solved && this.reveal < 1f)
            this.reveal = (float)Math.Min(1.0, this.reveal + time.ElapsedGameTime.TotalMilliseconds / RevealMs);

        // the answer of the finish button goes away as soon as a cell changes
        if (this.message is not null && this.puzzle.Version != this.messageVersion)
            this.message = null;

        if (this.leaving && !this.leavingLogged)
        {
            // for the tests of the author: what the finish button would answer now
            this.leavingLogged = true;
            this.log($"[test] The puzzle check when leaving says: {this.puzzle.Check()}.");
            this.EndEndlessRun();
        }

        return this.leaving;
    }

    public void unload()
    {
        this.EndEndlessRun();
        this.music.Stop(this.log);
        this.view.Dispose();
        this.pixel.Dispose();
    }

    public bool forceQuit()
    {
        this.EndEndlessRun();
        this.music.Stop(this.log);
        this.leaving = true;
        return true;
    }

    public string minigameId() => "br93.JunimoNonogram";

    // the rest of the interface isn't used
    public bool overrideFreeMouseMovement() => false;

    public bool doMainGameUpdates() => false;
}
