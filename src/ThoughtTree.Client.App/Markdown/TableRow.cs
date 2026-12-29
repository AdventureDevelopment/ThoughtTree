namespace ThoughtTree.Client.App.Markdown;

public sealed record TableRow(IReadOnlyList<IReadOnlyList<InlineText>> Cells);
