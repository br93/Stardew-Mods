

namespace JunimoNonogram.Screen;

/// <summary>The texts of the puzzle screen, taken from the i18n files once when the screen opens.</summary>
internal sealed record GameTexts(
    string Hint,
    string Finish,
    string Continue,
    string Restart,
    string Wrong,
    string Solved,
    string LeaveQuestion,
    string LeaveYes,
    string LeaveNo);

/// <summary>The texts which only a Progress Mode run has: the name of the level, and the lines of the credits.</summary>
internal sealed record RunTexts(
    string Level,
    string[] Credits,
    string ResumeQuestion,
    string ResumeContinue,
    string ResumeStartOver);

/// <summary>The texts which only an Endless Mode run has: the title screen, the score and the double points.</summary>
internal sealed record EndlessTexts(
    string Title,
    string Start,
    string Score,
    string Best,
    string Double);

/// <summary>The texts of the list of Free Mode: the title, the count of puzzles done, the three columns, the name of a level ("Level {0}"), the two tabs and the line of an empty "To do".</summary>
internal sealed record FreeTexts(
    string Title,
    string Done,
    string Progress,
    string Endless,
    string Free,
    string Level,
    string TabAll,
    string TabTodo,
    string AllDone);

/// <summary>The texts of the "Change keys" screen and of the button which opens it. The names of the four actions come in the order of <c>KeyAction</c>.</summary>
internal sealed record KeysTexts(
    string Button,
    string Title,
    string How,
    string Listening,
    string Keyboard,
    string Gamepad,
    string[] Actions,
    string Assigned,
    string Swapped,
    string KeyRefused,
    string PadRefused,
    string ResetDone,
    string Reset,
    string Done,
    string Help);
