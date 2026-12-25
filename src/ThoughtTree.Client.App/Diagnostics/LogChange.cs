namespace ThoughtTree.Client.App.Diagnostics;

public sealed record LogChange(EarlierBlocks Earlier, IReadOnlyList<StoredBlock> Written, IReadOnlyList<LogBlockKey> Dropped);
