namespace JunimoNonogram;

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
