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

    public List<OutlineNode> Under(ItemId? parent, ShownNotes notes)
    {
        var nodes = new List<OutlineNode>();
        this.AddOutlineLineIfPlacedAt(nodes, new Place(parent, null), notes);
        foreach (var child in this.tree.ChildrenOf(parent))
        {
            nodes.Add(this.NodeOf(this.tree.Get(child), notes));
            this.AddOutlineLineIfPlacedAt(nodes, new Place(parent, child), notes);
        }

        return nodes;
    }

    public List<OutlineNode> CapturedUnder(ItemId parent, CaptureSession session)
    {
        var nodes = new List<OutlineNode>();
        this.AddNewLineIfPlacedAt(nodes, new Place(parent, null), ShownNotes.FirstLine);
        foreach (var child in this.tree.ChildrenOf(parent).Where(session.Holds))
        {
            var title = TitleText.From(this.tree.Get(child).Title);
            var inside = new ItemCount(this.tree.ChildrenOf(child).Count);
            nodes.Add(new OutlineNode(NodeKey.Of(child), title, NoteText.Empty, ShownNotes.FirstLine, NodeState.Plain, inside, Expansion.Expanded, this.CapturedUnder(child, session)));
            this.AddNewLineIfPlacedAt(nodes, new Place(parent, child), ShownNotes.FirstLine);
        }

        return nodes;
    }

    private static NoteText NoteOf(Item item, ShownNotes notes) => notes switch
    {
        ShownNotes.FirstLine => NoteText.From(item.Note).FirstLine(),
        ShownNotes.Full => NoteText.From(item.Note),
    };

    private OutlineNode NodeOf(Item item, ShownNotes notes)
    {
        var inside = new ItemCount(this.tree.ChildrenOf(item.Id).Count);
        var expansion = this.collapsed.ExpansionOf(item.Id);
        IReadOnlyList<OutlineNode> children = Marks.Of(inside, expansion) switch
        {
            Mark.Collapsed => [],
            Mark.Dot or Mark.Expanded => this.Under(item.Id, notes),
        };
        var (key, title, state) = this.edited is ExistingLine line && line.Item == item.Id
            ? (line.Key, line.Draft, NodeState.Editing)
            : (NodeKey.Of(item.Id), TitleText.From(item.Title), this.selected == item.Id ? NodeState.Selected : NodeState.Plain);
        return new OutlineNode(key, title, NoteOf(item, notes), notes, state, inside, expansion, children);
    }

    private void AddOutlineLineIfPlacedAt(List<OutlineNode> nodes, Place place, ShownNotes notes)
    {
        if (this.capture is null)
        {
            this.AddNewLineIfPlacedAt(nodes, place, notes);
        }
    }

    private void AddNewLineIfPlacedAt(List<OutlineNode> nodes, Place place, ShownNotes notes)
    {
        if (this.edited is NewLine line && line.Place == place)
        {
            nodes.Add(new OutlineNode(line.Key, line.Draft, NoteText.Empty, notes, NodeState.Editing, ItemCount.None, Expansion.Expanded, []));
        }
    }
}
