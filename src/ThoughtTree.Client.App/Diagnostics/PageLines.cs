namespace ThoughtTree.Client.App.Diagnostics;

internal static class PageLines
{
    public static LogLine Leave { get; } = LogLine.Of("page.leave");

    public static LogLine Return { get; } = LogLine.Of("page.return");

    public static LogLine Close { get; } = LogLine.Of("page.close");

    public static LogLine Finish { get; } = LogLine.Of("page.finish");

    public static LogLine TapWithoutEffect { get; } = LogLine.Of("page.tap-without-effect");

    private static LogLine Open { get; } = LogLine.Of("page.open");

    private static LogLine Draw { get; } = LogLine.Of("page.draw");

    private static LogLine Rotate { get; } = LogLine.Of("page.rotate");

    private static LogLine Error { get; } = LogLine.Of("page.error");

    private static LogLine StandStill { get; } = LogLine.Of("page.stand-still");

    private static LogLine Write { get; } = LogLine.Of("page.write");

    private static LogLine Scroll { get; } = LogLine.Of("page.scroll");

    public static LogLine Opened(LogWord previous) => Open.With(LogKeys.Previous, previous);

    public static LogLine Drawn(LogCount rows) => Draw.With(LogKeys.Rows, rows);

    public static LogLine Turned(ScreenTurn turn) => Rotate.With(LogKeys.To, LogWord.OfCase(turn));

    public static LogLine Failed(LogWord type) => Error.With(LogKeys.Type, type);

    public static LogLine StoodStill(TimeSpan lasted) => StandStill.With(LogKeys.Lasted, lasted);

    public static LogLine Written(InputKind by, LogWord part, TimeSpan lasted, TimeSpan? slowest)
    {
        var line = Write.With(LogKeys.By, LogWord.OfCase(by)).With(LogKeys.On, part).With(LogKeys.Lasted, lasted);
        return slowest is { } answer ? line.With(LogKeys.Slowest, answer) : line;
    }

    public static LogLine Scrolled(InputKind by, LogWord part, TimeSpan lasted, TimeSpan stutter) =>
        Scroll.With(LogKeys.By, LogWord.OfCase(by)).With(LogKeys.On, part).With(LogKeys.Lasted, lasted).With(LogKeys.Stutter, stutter);
}
