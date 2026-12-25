namespace ThoughtTree.Client.App.Diagnostics;

public sealed record LogWritten(LogStorage Storage, LogChoice? Choice)
{
    public static LogWritten NotKept { get; } = new(LogStorage.NotKept, null);
}
