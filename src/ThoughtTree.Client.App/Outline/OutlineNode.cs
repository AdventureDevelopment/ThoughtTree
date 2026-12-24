using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public sealed record OutlineNode
{
    private readonly NoteText note;

    internal OutlineNode(NodeKey key, TitleText title, NoteText note, ShownNotes notes, NodeState state, NodeKeyboard keyboard, ItemMenu menu, ItemCount inside, Expansion expansion, IReadOnlyList<OutlineNode> children)
    {
        this.Key = key;
        this.Title = title;
        this.note = note;
        this.Notes = notes;
        this.State = state;
        this.Keyboard = keyboard;
        this.Menu = menu;
        this.Inside = inside;
        this.Expansion = expansion;
        this.Children = children;
    }

    public NodeKey Key { get; }

    public TitleText Title { get; }

    public IReadOnlyList<InlineText> FormattedTitle => field ??= MarkdownReader.TitleParts(this.Title);

    public IReadOnlyList<NoteBlock> FormattedNote => field ??= this.Notes switch
    {
        ShownNotes.FirstLine => MarkdownReader.RowLine(this.note),
        ShownNotes.Full => MarkdownReader.Blocks(this.note),
    };

    public ShownNotes Notes { get; }

    public NodeState State { get; }

    public NodeKeyboard Keyboard { get; }

    public ItemMenu Menu { get; }

    public ItemCount Inside { get; }

    public Expansion Expansion { get; }

    public IReadOnlyList<OutlineNode> Children { get; private init; }

    public Mark Mark => Marks.Of(this.Inside, this.Expansion);

    public bool IsEdited() => this.State is NodeState.Editing;

    internal OutlineNode With(IReadOnlyList<OutlineNode> children) => this with { Children = children };

    internal bool ReadsTheSameAs(OutlineNode other) =>
        this.Key == other.Key
        && this.Title == other.Title
        && this.note == other.note
        && this.Notes == other.Notes
        && this.State == other.State
        && this.Keyboard == other.Keyboard
        && this.Menu == other.Menu
        && this.Inside == other.Inside
        && this.Expansion == other.Expansion;
}
