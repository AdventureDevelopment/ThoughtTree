namespace ThoughtTree.Client.App.Outline;

/// <summary>One line of the outline with the lines nested below it.</summary>
public sealed record OutlineRow(RowKey Key, TitleText Title, RowState State, IReadOnlyList<OutlineRow> Children);
