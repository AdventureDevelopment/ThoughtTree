namespace ThoughtTree.Client.App.Diagnostics;

internal static class PreviousLoading
{
    private static readonly LogWord None = LogWord.Of(nameof(None));

    private static readonly LogWord Closed = LogWord.Of(nameof(Closed));

    private static readonly LogWord NotClosed = LogWord.Of(nameof(NotClosed));

    private static readonly LogWord SwitchedOff = LogWord.Of(nameof(SwitchedOff));

    public static LogWord EndOf(string? lastLine)
    {
        if (lastLine is null)
        {
            return None;
        }

        if (Names(lastLine, PageLines.Close))
        {
            return Closed;
        }

        return Names(lastLine, AppLogLines.SwitchOff) ? SwitchedOff : NotClosed;
    }

    private static bool Names(string stored, LogLine line) =>
        stored.Split(' ') is [_, var name, ..] && name.EndsWith($".{line}", StringComparison.Ordinal);
}
