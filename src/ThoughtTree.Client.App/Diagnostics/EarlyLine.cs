namespace ThoughtTree.Client.App.Diagnostics;

internal sealed record EarlyLine(TimeSpan At, LogActor Actor, LogLine Line, LogCount Times);
