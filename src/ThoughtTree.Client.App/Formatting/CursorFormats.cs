namespace ThoughtTree.Client.App.Formatting;

internal static class CursorFormats
{
    public static IReadOnlySet<FormattingCommand> At(string text, TextRange selection)
    {
        var line = NoteLine.At(text, selection.From);
        var active = new HashSet<FormattingCommand>();
        foreach (var span in line.Spans().Where(span => span.Encloses(selection.From, selection.To)))
        {
            active.UnionWith(CommandFor(span.Style));
        }

        if (MarkdownLines.Quote().IsMatch(line.Text))
        {
            active.Add(FormattingCommand.Quote);
        }

        var unquoted = line.Text[MarkdownLines.Quote().Match(line.Text).Length..];
        if (MarkdownLines.Heading().IsMatch(unquoted))
        {
            active.Add(FormattingCommand.Heading);
        }

        if (MarkdownLines.ListItem().Match(unquoted) is { Success: true } item)
        {
            active.Add(item.Groups[MarkdownLines.Number].Success ? FormattingCommand.NumberedList : FormattingCommand.BulletList);
        }

        return active;
    }

    private static IEnumerable<FormattingCommand> CommandFor(InlineElement style) => style switch
    {
        InlineElement.Strong => [FormattingCommand.Bold],
        InlineElement.Emphasis => [FormattingCommand.Italic],
        InlineElement.Strikethrough => [FormattingCommand.Strikethrough],
        InlineElement.Code => [FormattingCommand.Code],
        InlineElement.Link => [FormattingCommand.WebLink],
        InlineElement.Text or InlineElement.Picture or InlineElement.LineBreak => [],
    };
}
