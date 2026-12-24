using ThoughtTree.Client.App.Capture;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class OutlineNodes(Tree tree, CollapsedItems collapsed, ScreenState state, NodeKey? tabStop)
{
    private readonly Tree tree = tree;
    private readonly CollapsedItems collapsed = collapsed;
    private readonly ScreenState state = state;
    private readonly NodeKey? tabStop = tabStop;

    private enum Listing
    {
        Outline,
        CaptureSheet,
    }

    public IReadOnlyList<OutlineNode> Under(ItemId? parent, ShownNotes notes) => this.NodesUnder(parent, notes, Listing.Outline);

    public IReadOnlyList<OutlineNode> CapturedUnder(ItemId parent) => this.NodesUnder(parent, ShownNotes.FirstLine, Listing.CaptureSheet);

    private List<OutlineNode> NodesUnder(ItemId? parent, ShownNotes notes, Listing listing)
    {
        var nodes = new List<OutlineNode>();
        this.AddNewLineIfPlacedAt(nodes, new Place(parent, null), notes, listing);
        foreach (var child in this.tree.ChildrenOf(parent).Where(child => this.Shows(child, listing)))
        {
            nodes.Add(this.NodeOf(this.tree.Get(child), notes, listing));
            this.AddNewLineIfPlacedAt(nodes, new Place(parent, child), notes, listing);
        }

        return nodes;
    }

    private OutlineNode NodeOf(Item item, ShownNotes notes, Listing listing)
    {
        var inside = new ItemCount(this.tree.ChildrenOf(item.Id).Count);
        var expansion = this.collapsed.ExpansionOf(item.Id);
        IReadOnlyList<OutlineNode> children = Marks.Of(inside, expansion) switch
        {
            Mark.Collapsed => [],
            Mark.Dot or Mark.Expanded => this.NodesUnder(item.Id, notes, listing),
        };
        var note = NoteText.From(item.Note);
        return this.state.Line is { } line && line.ExistingItem == item.Id
            ? new OutlineNode(line.Key, line.Draft, note, notes, NodeState.Editing, this.KeyboardOn(line.Key), this.MenuOf(NodeState.Editing), inside, expansion, children)
            : this.StoredNode(item, note, notes, this.state.StateOf(item.Id), inside, expansion, children);
    }

    private OutlineNode StoredNode(Item item, NoteText note, ShownNotes notes, NodeState nodeState, ItemCount inside, Expansion expansion, IReadOnlyList<OutlineNode> children)
    {
        var key = NodeKey.Of(item.Id);
        return new OutlineNode(key, TitleText.From(item.Title), note, notes, nodeState, this.KeyboardOn(key), this.MenuOf(nodeState), inside, expansion, children);
    }

    private NodeKeyboard KeyboardOn(NodeKey key)
    {
        if (this.state.KeyboardNode == key)
        {
            return this.state.KeyboardTarget switch
            {
                KeyboardTarget.Line => NodeKeyboard.Line,
                KeyboardTarget.Title => NodeKeyboard.Title,
                KeyboardTarget.ItemMenu or KeyboardTarget.Sheet => NodeKeyboard.TabStop,
            };
        }

        return this.tabStop == key ? NodeKeyboard.TabStop : NodeKeyboard.Elsewhere;
    }

    private ItemMenu MenuOf(NodeState nodeState) => nodeState is NodeState.Selected ? this.state.ItemMenu : ItemMenu.Closed;

    private void AddNewLineIfPlacedAt(List<OutlineNode> nodes, Place place, ShownNotes notes, Listing listing)
    {
        if (this.state.Line is { } line && line.NewPlace == place && this.ShowsNewLine(listing))
        {
            nodes.Add(new OutlineNode(line.Key, line.Draft, NoteText.Empty, notes, NodeState.Editing, this.KeyboardOn(line.Key), this.MenuOf(NodeState.Editing), ItemCount.None, Expansion.Expanded, []));
        }
    }

    private bool Shows(ItemId item, Listing listing) => listing switch
    {
        Listing.Outline => true,
        Listing.CaptureSheet => this.state.Capture is { } session && session.Holds(item),
    };

    private bool ShowsNewLine(Listing listing) => listing switch
    {
        Listing.Outline => this.state.Capture is null,
        Listing.CaptureSheet => true,
    };
}
