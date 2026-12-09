using ThoughtTree.Client.App.Capture;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class OutlineNodes(Tree tree, CollapsedItems collapsed, EditedLine? edited, ItemId? selected, CaptureSession? capture)
{
    private readonly Tree tree = tree;
    private readonly CollapsedItems collapsed = collapsed;
    private readonly EditedLine? edited = edited;
    private readonly ItemId? selected = selected;
    private readonly CaptureSession? capture = capture;

    private enum Sheet
    {
        Outline,
        Capture,
    }

    public IReadOnlyList<OutlineNode> Under(ItemId? parent, ShownNotes notes) => this.NodesUnder(parent, notes, Sheet.Outline);

    public IReadOnlyList<OutlineNode> CapturedUnder(ItemId parent) => this.NodesUnder(parent, ShownNotes.FirstLine, Sheet.Capture);

    private static NoteText NoteOf(Item item, ShownNotes notes) => notes switch
    {
        ShownNotes.FirstLine => NoteText.From(item.Note).FirstLine(),
        ShownNotes.Full => NoteText.From(item.Note),
    };

    private List<OutlineNode> NodesUnder(ItemId? parent, ShownNotes notes, Sheet sheet)
    {
        var nodes = new List<OutlineNode>();
        this.AddNewLineIfPlacedAt(nodes, new Place(parent, null), notes, sheet);
        foreach (var child in this.tree.ChildrenOf(parent).Where(child => this.Shows(child, sheet)))
        {
            nodes.Add(this.NodeOf(this.tree.Get(child), notes, sheet));
            this.AddNewLineIfPlacedAt(nodes, new Place(parent, child), notes, sheet);
        }

        return nodes;
    }

    private OutlineNode NodeOf(Item item, ShownNotes notes, Sheet sheet)
    {
        var inside = new ItemCount(this.tree.ChildrenOf(item.Id).Count);
        var expansion = this.collapsed.ExpansionOf(item.Id);
        IReadOnlyList<OutlineNode> children = Marks.Of(inside, expansion) switch
        {
            Mark.Collapsed => [],
            Mark.Dot or Mark.Expanded => this.NodesUnder(item.Id, notes, sheet),
        };
        var (key, title, state) = this.edited is ExistingLine line && line.Item == item.Id
            ? (line.Key, line.Draft, NodeState.Editing)
            : (NodeKey.Of(item.Id), TitleText.From(item.Title), this.selected == item.Id ? NodeState.Selected : NodeState.Plain);
        return new OutlineNode(key, title, NoteOf(item, notes), notes, state, inside, expansion, children);
    }

    private void AddNewLineIfPlacedAt(List<OutlineNode> nodes, Place place, ShownNotes notes, Sheet sheet)
    {
        if (this.edited is NewLine line && line.Place == place && this.ShowsNewLine(sheet))
        {
            nodes.Add(new OutlineNode(line.Key, line.Draft, NoteText.Empty, notes, NodeState.Editing, ItemCount.None, Expansion.Expanded, []));
        }
    }

    private bool Shows(ItemId item, Sheet sheet) => sheet switch
    {
        Sheet.Outline => true,
        Sheet.Capture => this.capture is { } session && session.Holds(item),
    };

    private bool ShowsNewLine(Sheet sheet) => sheet switch
    {
        Sheet.Outline => this.capture is null,
        Sheet.Capture => true,
    };
}
