using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>The outline screen of one tree held in memory: selection, editing in place and the actions on lines (ADR-041, D-91, D-93 to D-95).</summary>
public sealed class OutlineScreen(TimeProvider time, IIdGenerator ids)
{
    private readonly TreeInMemory tree = new(time, ids);
    private ItemId? selected;
    private EditedLine? edited;

    public ScreenMode Mode => this.edited is null ? ScreenMode.Browsing : ScreenMode.Editing;

    public TitleText Draft => this.edited?.Draft ?? default;

    public IReadOnlyList<OutlineRow> Rows => this.RowsUnder(null);

    public void Tap(RowKey row)
    {
        if (this.IsEdited(row))
        {
            return;
        }

        this.EndEditing();
        var item = new ItemId(row.Value);
        if (this.selected == item)
        {
            var title = new TitleText(this.tree.Tree.Find(item)!.Title.Text);
            this.edited = new ExistingLine(item, title, title);
        }
        else
        {
            this.selected = item;
        }
    }

    public void AddHere()
    {
        this.EndEditing();
        this.edited = new NewLine(this.PlaceForNewLine(), default);
    }

    public void Type(TitleText draft)
    {
        if (this.edited is { } line)
        {
            this.edited = line with { Draft = draft };
        }
    }

    public void Done() => this.EndEditing();

    public void Enter()
    {
        if (this.EndEditing() is { } item)
        {
            this.edited = new NewLine(new Place(this.tree.Tree.Find(item)!.Parent, item), default);
        }
    }

    public void Cancel() => this.edited = null;

    public void Indent() => this.MoveEditedLine((place, self) => place.Indented(this.tree.Tree, self));

    public void Outdent() => this.MoveEditedLine((place, _) => place.Outdented(this.tree.Tree));

    public void MoveUp() => this.MoveEditedLine((place, self) => place.MovedUp(this.tree.Tree, self));

    public void MoveDown() => this.MoveEditedLine((place, self) => place.MovedDown(this.tree.Tree, self));

    private void MoveEditedLine(Func<Place, ItemId?, Place?> move)
    {
        switch (this.edited)
        {
            case NewLine line when move(line.Place, null) is { } place:
                this.edited = line with { Place = place };
                break;
            case ExistingLine { Item: var item } when move(Place.Of(this.tree.Tree, item), item) is { } place:
                this.tree.Move(item, place);
                break;
        }
    }

    /// <summary>Saves the edited line (D-94) unless it is a new line left empty (D-100); returns the item it was.</summary>
    private ItemId? EndEditing()
    {
        var line = this.edited;
        this.edited = null;
        switch (line)
        {
            case NewLine { Draft: var draft } newLine when !draft.IsEmpty():
                this.selected = this.tree.Create(newLine.Place, new Title(draft.Text));
                return this.selected;
            case ExistingLine existing:
                if (existing.Draft != existing.Original)
                {
                    this.tree.Rename(existing.Item, new Title(existing.Draft.Text));
                }

                return existing.Item;
            default:
                return null;
        }
    }

    private bool IsEdited(RowKey row) =>
        row == RowKey.NewLine ? this.edited is NewLine : this.edited is ExistingLine line && line.Item.Value == row.Value;

    private Place PlaceForNewLine()
    {
        var current = this.tree.Tree;
        if (this.selected is not { } item)
        {
            var topLevel = current.TopLevelOrder;
            return new Place(null, topLevel.Count > 0 ? topLevel[^1] : null);
        }

        return current.ChildrenOf(item).Count > 0 ? new Place(item, null) : new Place(current.Find(item)!.Parent, item);
    }

    private List<OutlineRow> RowsUnder(ItemId? parent)
    {
        var current = this.tree.Tree;
        var rows = new List<OutlineRow>();
        this.AddNewLineIfPlacedAt(rows, new Place(parent, null));
        foreach (var child in parent is { } parentId ? current.ChildrenOf(parentId) : current.TopLevelOrder)
        {
            rows.Add(this.RowOf(current.Find(child)!));
            this.AddNewLineIfPlacedAt(rows, new Place(parent, child));
        }

        return rows;
    }

    private OutlineRow RowOf(Item item)
    {
        var key = new RowKey(item.Id.Value);
        var children = this.RowsUnder(item.Id);
        if (this.IsEdited(key))
        {
            return new OutlineRow(key, this.Draft, RowState.Editing, children);
        }

        var state = this.selected == item.Id ? RowState.Selected : RowState.Plain;
        return new OutlineRow(key, new TitleText(item.Title.Text), state, children);
    }

    private void AddNewLineIfPlacedAt(List<OutlineRow> rows, Place place)
    {
        if (this.edited is NewLine line && line.Place == place)
        {
            rows.Add(new OutlineRow(RowKey.NewLine, line.Draft, RowState.Editing, []));
        }
    }

    private abstract record EditedLine(TitleText Draft);

    private sealed record NewLine(Place Place, TitleText Draft) : EditedLine(Draft);

    private sealed record ExistingLine(ItemId Item, TitleText Original, TitleText Draft) : EditedLine(Draft);
}
