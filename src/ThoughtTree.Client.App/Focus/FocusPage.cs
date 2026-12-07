using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

public sealed record FocusPage(
    NodeKey Key,
    TitleText Heading,
    FieldRevision HeadingRevision,
    NoteText Note,
    Writing Writing,
    PasteQuestion Paste,
    ItemCount HeadingsInPaste,
    IReadOnlyList<OutlineNode> Branch);
