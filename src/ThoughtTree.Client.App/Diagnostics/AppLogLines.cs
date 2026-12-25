namespace ThoughtTree.Client.App.Diagnostics;

internal static class AppLogLines
{
    public static LogLine Open { get; } = LogLine.Of("log.open");

    public static LogLine SwitchOn { get; } = LogLine.Of("log.switch-on");

    public static LogLine SwitchOff { get; } = LogLine.Of("log.switch-off");

    public static LogLine Clear { get; } = LogLine.Of("log.clear");

    public static LogLine Copy { get; } = LogLine.Of("log.copy");

    private static LogLine Drop { get; } = LogLine.Of("log.drop-lines");

    private static LogLine Device { get; } = LogLine.Of("log.describe-device");

    private static LogLine Build { get; } = LogLine.Of("log.describe-build");

    public static LogLine Dropped(LogCount lines) => Drop.With(LogKeys.Lines, lines);

    public static LogLine Of(PageFacts facts) =>
        Device.With(LogKeys.Platform, facts.Platform).With(LogKeys.Screen, facts.Screen).With(LogKeys.Browser, facts.Browser);

    public static LogLine Of(AppBuild build) =>
        Build.With(LogKeys.Environment, WordOf(build.Place)).With(LogKeys.Build, build.Commit).With(LogKeys.Runs, build.Runs);

    private static LogWord WordOf(AppPlace place) => place switch
    {
        AppPlace.Unknown or AppPlace.Preview => LogWord.OfCase(place),
        AppPlace.TestSite => LogWord.Of("test"),
    };
}
