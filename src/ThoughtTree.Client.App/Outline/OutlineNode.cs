using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public sealed record OutlineNode(
    NodeKey Key,
    TitleText Title,
    IReadOnlyList<InlineText> FormattedTitle,
    NoteText Note,
    IReadOnlyList<NoteBlock> FormattedNote,
    ShownNotes Notes,
    NodeState State,
    ItemCount Inside,
    Expansion Expansion,
    IReadOnlyList<OutlineNode> Children)
{
    public Mark Mark => Marks.Of(this.Inside, this.Expansion);

    public bool IsEdited() => this.State is NodeState.Editing;
}
