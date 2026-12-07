using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record TypedHeading(NoteText NoteAbove, NewThought Thought)
{
    private const string LineBreak = "\n";

    private const string Marker = "## ";

    public static TypedHeading? In(TextChange change)
    {
        if (change.Inserted != LineBreak)
        {
            return null;
        }

        var lineStart = change.Before.LastIndexOf(LineBreak, StringComparison.Ordinal) + 1;
        var line = change.Before[lineStart..];
        if (!line.StartsWith(Marker, StringComparison.Ordinal) || line[Marker.Length..].Trim() is not { Length: > 0 } title)
        {
            return null;
        }

        var noteAbove = change.Before[..lineStart].TrimEnd('\n');
        var noteBelow = change.After.StartsWith(LineBreak, StringComparison.Ordinal) ? change.After[LineBreak.Length..] : change.After;
        return new(new NoteText(noteAbove), new NewThought(0, new TitleText(title), new NoteText(noteBelow)));
    }
}
