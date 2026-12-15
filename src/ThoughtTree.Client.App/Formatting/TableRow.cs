namespace ThoughtTree.Client.App.Formatting;

public sealed record TableRow(IReadOnlyList<IReadOnlyList<InlineText>> Cells);
