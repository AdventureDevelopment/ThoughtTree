using ThoughtTree.Contracts.Formatting;

namespace ThoughtTree.Client.App.Formatting;

internal static class ListIndent
{
    public static LineEdit Indent(string text, NoteLine line)
    {
        if (!line.IsListLine())
        {
            return LineEdit.None(line);
        }

        var sibling = Above(text, line, candidate => candidate.Indent <= line.Indent);
        var width = sibling is { } found && found.Indent == line.Indent
            ? found.ListItem.Length - found.Indent
            : line.ListItem.Length - line.Indent;
        return new LineEdit(line.Start, 0, new string(' ', width));
    }

    public static LineEdit Outdent(string text, NoteLine line)
    {
        if (!line.IsListLine() || line.Indent == 0)
        {
            return LineEdit.None(line);
        }

        var parentIndent = Above(text, line, candidate => candidate.Indent < line.Indent)?.Indent ?? 0;
        return new LineEdit(line.Start, line.Indent - parentIndent, "");
    }

    private static NoteLine? Above(string text, NoteLine line, Func<NoteLine, bool> accept)
    {
        foreach (var candidate in NoteLine.Of(text).Where(earlier => earlier.Start < line.Start).Reverse())
        {
            if (candidate.IsListLine() && accept(candidate))
            {
                return candidate;
            }

            if (!candidate.IsListLine() && !MarkdownLines.IsBlank(candidate.Text) && candidate.Indent == 0)
            {
                return null;
            }
        }

        return null;
    }
}
