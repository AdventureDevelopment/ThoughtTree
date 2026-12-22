using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public sealed record OutlineNode
{
    internal OutlineNode(NodeKey key, TitleText title, NoteText note, ShownNotes notes, NodeState state, ItemCount inside, Expansion expansion, IReadOnlyList<OutlineNode> children)
    {
        this.Key = key;
        this.Title = title;
        this.FormattedTitle = MarkdownReader.TitleParts(title);
        this.FormattedNote = notes switch
        {
            ShownNotes.FirstLine => MarkdownReader.RowLine(note),
            ShownNotes.Full => MarkdownReader.Blocks(note),
        };
        this.Notes = notes;
        this.State = state;
        this.Inside = inside;
        this.Expansion = expansion;
        this.Children = children;
    }

    public NodeKey Key { get; }

    public TitleText Title { get; }

    public IReadOnlyList<InlineText> FormattedTitle { get; }

    public IReadOnlyList<NoteBlock> FormattedNote { get; }

    public ShownNotes Notes { get; }

    public NodeState State { get; }

    public ItemCount Inside { get; }

    public Expansion Expansion { get; }

    public IReadOnlyList<OutlineNode> Children { get; }

    public Mark Mark => Marks.Of(this.Inside, this.Expansion);

    public bool IsEdited() => this.State is NodeState.Editing;
}
