namespace ThoughtTree.Client.App.Diagnostics;

internal static class PreviousLoading
{
    private static readonly LogWord None = LogWord.Of(nameof(None));

    private static readonly LogWord Closed = LogWord.Of(nameof(Closed));

    private static readonly LogWord NotClosed = LogWord.Of(nameof(NotClosed));

    private static readonly LogWord SwitchedOff = LogWord.Of(nameof(SwitchedOff));

    public static LogWord EndOf(string? lastLine) => lastLine?.Split(' ')[1] switch
    {
        null => None,
        PageLog.ClosedName => Closed,
        AppLog.SwitchedOffName => SwitchedOff,
        _ => NotClosed,
    };
}
