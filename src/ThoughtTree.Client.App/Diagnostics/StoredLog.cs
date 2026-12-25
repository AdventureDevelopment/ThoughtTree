namespace ThoughtTree.Client.App.Diagnostics;

public sealed record StoredLog(IReadOnlyList<StoredPage> Pages, LogChoice Choice, LogStorage Storage)
{
    public static StoredLog NotKept { get; } = new([], LogChoice.Off, LogStorage.NotKept);
}
