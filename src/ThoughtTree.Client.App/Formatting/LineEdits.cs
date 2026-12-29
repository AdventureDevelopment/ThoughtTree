using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Formatting;

internal static class LineEdits
{
    public static EditorChange Apply(string text, TextRange selection, IReadOnlyList<NoteLine> lines, Func<NoteLine, LineEdit> edit) =>
        Apply(text, selection, lines, (line, _) => edit(line));

    public static EditorChange Apply(string text, TextRange selection, IReadOnlyList<NoteLine> lines, Func<NoteLine, int, LineEdit> edit)
    {
        var edits = lines.Select((line, index) => edit(line, index + 1)).OrderByDescending(lineEdit => lineEdit.At).ToList();
        var changed = text;
        var anchor = selection.Anchor.Offset;
        var head = selection.Head.Offset;
        foreach (var lineEdit in edits)
        {
            changed = changed[..lineEdit.At] + lineEdit.Inserted + changed[(lineEdit.At + lineEdit.Removed)..];
            anchor = lineEdit.Map(anchor);
            head = lineEdit.Map(head);
        }

        return EditorChange.Replacing(text, changed, TextRange.Between(anchor, head));
    }
}
