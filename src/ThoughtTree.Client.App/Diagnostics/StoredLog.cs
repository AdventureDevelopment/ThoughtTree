namespace ThoughtTree.Client.App.Diagnostics;

public sealed record StoredLog(IReadOnlyList<StoredPage> Pages, LogKeeping Keeping, LogStorage Storage)
{
    public static StoredLog NotKept { get; } = new([], LogKeeping.Off, LogStorage.NotKept);
}
