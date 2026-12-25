namespace ThoughtTree.Client.App.Diagnostics;

public sealed record AppLogSheet(LogText Text, LogKeeping Keeping, LogStorage Storage)
{
    private const char LineEnd = '\n';

    public SheetAnswer Answer { get; init; } = SheetAnswer.None;

    public bool HasLines() => this.Text.Text.Contains(LineEnd);

    internal static AppLogSheet Of(AppLog log) => new(log.ToText(), log.Keeping, log.Storage);
}
