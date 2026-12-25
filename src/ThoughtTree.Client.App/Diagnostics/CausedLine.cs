namespace ThoughtTree.Client.App.Diagnostics;

internal sealed record CausedLine(LogActor Actor, LogLine Line)
{
    public static CausedLine By(UserInput? cause, LogLine action) =>
        cause is null ? new CausedLine(LogActor.App, action) : new CausedLine(LogActor.User, cause.DescribeIn(action));
}
