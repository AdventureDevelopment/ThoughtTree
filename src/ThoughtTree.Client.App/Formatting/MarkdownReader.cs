using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

internal static class MarkdownReader
{
    public static IReadOnlyList<NoteBlock> Blocks(NoteText note) => BlockReader.Read(NoteLines.Of(note.Text).ToList());

    public static IReadOnlySet<FormattingCommand> FormatsAt(string text, TextRange selection)
    {
        var line = NoteLine.At(text, selection.From);
        var active = new HashSet<FormattingCommand>();
        foreach (var span in line.Spans().Where(span => span.Encloses(selection.From, selection.To)))
        {
            active.UnionWith(CommandFor(span.Style));
        }

        if (line.QuoteMark.Success)
        {
            active.Add(FormattingCommand.Quote);
        }

        if (line.HeadingMark.Success)
        {
            active.Add(FormattingCommand.Heading);
        }

        if (line.ListMark is { Success: true } item)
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
