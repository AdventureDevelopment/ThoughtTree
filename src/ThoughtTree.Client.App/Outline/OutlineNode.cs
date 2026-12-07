using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.App.Outline;

public sealed record OutlineNode(NodeKey Key, TitleText Title, NodeState State, ItemCount Inside, Expansion Expansion, IReadOnlyList<OutlineNode> Children)
{
    public NoteText Note { get; init; } = NoteText.Empty;

    public Mark Mark => Marks.Of(this.Inside, this.Expansion);
}
