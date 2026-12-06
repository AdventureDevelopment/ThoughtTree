namespace ThoughtTree.Client.App.Outline;

public sealed record OutlineRow(RowKey Key, TitleText Title, RowState State, IReadOnlyList<OutlineRow> Children);
