using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Outline;

public sealed class OutlineNode
{
    private readonly NodeReading reading;
    private ItemCount? rows;

    internal OutlineNode(NodeReading reading, IReadOnlyList<OutlineNode> children)
    {
        this.reading = reading;
        this.Children = children;
    }

    public NodeKey Key => this.reading.Key;

    public TitleText Title => this.reading.Title;

    public IReadOnlyList<InlineText> FormattedTitle => field ??= MarkdownReader.TitleParts(this.Title);

    public IReadOnlyList<NoteBlock> FormattedNote => field ??= this.Notes switch
    {
        ShownNotes.FirstLine => MarkdownReader.RowLine(this.reading.Note),
        ShownNotes.Full => MarkdownReader.Blocks(this.reading.Note),
    };

    public ShownNotes Notes => this.reading.Notes;

    public NodeState State => this.reading.State;

    public NodeKeyboard Keyboard => this.reading.Keyboard;

    public ItemMenu Menu => this.reading.Menu;

    public ItemCount Inside => this.reading.Inside;

    public Expansion Expansion => this.reading.Expansion;

    public IReadOnlyList<OutlineNode> Children { get; }

    public Mark Mark => Marks.Of(this.Inside, this.Expansion);

    internal ItemCount Rows => this.rows ??= new ItemCount(1 + this.Children.Sum(child => child.Rows.Value));

    public bool IsEdited() => this.State is NodeState.Editing;

    public override string ToString() => this.reading.ToString();

    internal OutlineNode With(IReadOnlyList<OutlineNode> children) => new(this.reading, children);

    internal bool ReadsTheSameAs(OutlineNode other) => this.reading == other.reading;
}
