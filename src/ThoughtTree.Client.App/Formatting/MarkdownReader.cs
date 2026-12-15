using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

internal static class MarkdownReader
{
    public static IReadOnlyList<NoteBlock> Blocks(NoteText note) => BlockReader.Read(NoteLines.Of(note.Text).ToList());
}
