namespace ThoughtTree.Client.Trial.App.Outline;

public sealed record OutlineShown(RowTitle TreeName, IReadOnlyList<RowShown> Rows);
