using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

public sealed record FocusView(
    NodeKey Key,
    TitleText Title,
    FieldRevision TitleRevision,
    NoteText Note,
    Writing Writing,
    PasteQuestion Paste,
    ItemCount HeadingsInPaste,
    IReadOnlyList<OutlineNode> Branch)
{
    public IReadOnlyList<InlineText> FormattedTitle => MarkdownReader.TitleParts(this.Title);

    public IReadOnlyList<NoteBlock> FormattedNote => MarkdownReader.Blocks(this.Note);
}
