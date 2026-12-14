using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public sealed record EditorChange(TextPosition From, TextPosition To, NoteText Inserted, TextRange Selection)
{
    internal static EditorChange Of(string before, TextChange change, TextRange selection) =>
        new(new TextPosition(change.Before.Length), new TextPosition(before.Length - change.After.Length), new NoteText(change.Inserted), selection);
}
