namespace ThoughtTree.Client.App.Diagnostics;

public sealed record LogChange(IReadOnlyList<StoredPage> Written, IReadOnlyList<LogPageKey> Dropped, LogKeeping Keeping);
