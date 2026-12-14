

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
