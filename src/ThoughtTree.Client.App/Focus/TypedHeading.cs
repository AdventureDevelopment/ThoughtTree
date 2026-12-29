using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record TypedHeading(NoteText NoteAbove, ReadableItem Item)
{
    public static TypedHeading? In(TextChange change)
    {
        if (change.Inserted is not [NoteLines.Break])
        {
            return null;
        }

        var lineStart = change.Before.LastIndexOf(NoteLines.Break) + 1;
        var line = change.Before[lineStart..];
        if (!line.StartsWith(MarkdownHeading.TypedMarker, StringComparison.Ordinal) || line[MarkdownHeading.TypedMarker.Length..].Trim() is not { Length: > 0 } title)
        {
            return null;
        }

        var noteAbove = change.Before[..lineStart].TrimEnd(NoteLines.Break);
        var noteBelow = change.After.StartsWith(NoteLines.Break) ? change.After[1..] : change.After;
        return new(new NoteText(noteAbove), new ReadableItem(0, title, noteBelow));
    }
}
