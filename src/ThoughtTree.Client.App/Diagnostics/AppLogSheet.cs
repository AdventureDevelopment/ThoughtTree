namespace ThoughtTree.Client.App.Diagnostics;

public sealed record AppLogSheet(LogText Text, LogNotice Notice, LogKeeping Keeping, LogStorage Storage)
{
    private const char LineEnd = '\n';

    public bool HasLines() => this.Text.Text.Contains(LineEnd);

    internal static AppLogSheet Of(AppLog log, LogNotice notice) => new(log.ToText(), notice, log.Keeping, log.Storage);
}
