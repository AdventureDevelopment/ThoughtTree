namespace ThoughtTree.Client.App.Diagnostics;

public sealed record LogChange(EarlierPages Earlier, IReadOnlyList<StoredPage> Written, IReadOnlyList<LogPageKey> Dropped);
