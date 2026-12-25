namespace ThoughtTree.Client.App.Diagnostics;

public sealed record StoredLog(IReadOnlyList<StoredBlock> Blocks, LogChoice Choice, LogStorage Storage)
{
    public static StoredLog NotKept { get; } = new([], LogChoice.Off, LogStorage.NotKept);
}
