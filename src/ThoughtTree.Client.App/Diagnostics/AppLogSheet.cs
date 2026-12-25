namespace ThoughtTree.Client.App.Diagnostics;

public sealed record AppLogSheet(LogText Text, LogClearing Clearing, LogKeeping Keeping, LogStorage Storage)
{
    private const char LineEnd = '\n';

    public CopyOutcome? LastCopy { get; init; }

    public bool HasLines() => this.Text.Text.Contains(LineEnd);

    internal static AppLogSheet Of(AppLog log) => new(log.ToText(), log.Clearable, log.Keeping, log.Storage);
}
