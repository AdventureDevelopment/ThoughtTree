using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

public sealed record FocusPage(
    NodeKey Key,
    TitleText Title,
    FieldRevision TitleRevision,
    NoteText Note,
    Writing Writing,
    PasteQuestion Paste,
    ItemCount HeadingsInPaste,
    IReadOnlyList<OutlineNode> Branch);
