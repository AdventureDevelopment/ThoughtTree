using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public sealed record EditorChange(TextPosition From, TextPosition To, NoteText Inserted, TextRange Selection)
{
    internal static EditorChange Of(string before, TextChange change, TextRange selection) =>
        new(new TextPosition(change.Before.Length), new TextPosition(before.Length - change.After.Length), new NoteText(change.Inserted), selection);

    internal static EditorChange Replacing(string text, string changed, TextRange selection) => Of(text, TextChange.Between(text, changed), selection);
}
